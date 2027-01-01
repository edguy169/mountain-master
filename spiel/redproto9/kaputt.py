"""Prüfer 9, Liste 7: kaputte Spielstände und Einstellungen, dann Laden drücken und lesen, was dasteht.
Ergebnis $R9/kaputt.json und Bilder $R9/kaputt/"""
import sys,os,json,asyncio,subprocess,tempfile,shutil
HIER=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,HIER);sys.path.insert(0,os.path.dirname(HIER));sys.argv=[sys.argv[0]]
import knoepfe as K,probe_oberflaeche as P
from playwright.async_api import async_playwright
AUS=K.R9+'/kaputt';os.makedirs(AUS,exist_ok=True)
G=open(K.R9+'/halt/2.json',encoding='utf-8').read();J=json.loads(G)
def ohne(k):x=dict(J);x.pop(k,None);return json.dumps(x)
def mit(k,v):x=dict(J);x[k]=v;return json.dumps(x)
def stand_ohne(k):
    x=json.loads(G);x.get('stand',{}).pop(k,None);return json.dumps(x)
FAELLE={'leer':'','muell':'hallo','halb':G[:len(G)//2],'liste':'[1,2]','nur_klammern':'{}','ohne_version':ohne('version'),'zu_neu':mit('version',999),'version_text':mit('version','x')}
for k in list(J.keys()):
    if k!='version':FAELLE['ohne_'+k]=ohne(k)
for k in list(J.get('stand',{}).keys()):FAELLE['stand_ohne_'+k]=stand_ohne(k)
async def main():
    print('Teile',list(J.keys()),list(J.get('stand',{}).keys()),flush=True)
    sv=subprocess.Popen(['dotnet',P.DLL,'dateien','--repo',P.REPO],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True);adr=sv.stdout.readline().strip()
    aus={}
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path=P.CHROME,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--no-sandbox','--enable-webgl'])
        fe=K.Fenster(b,adr)
        for name,inhalt in FAELLE.items():
            try:
                d=tempfile.mkdtemp(prefix='r9q_');open(d+'/spielstand.json','w').write(inhalt);await fe.neu('1',ordner=d)
                k=fe.g.locator('[data-merk=laden]:not([disabled])')
                if await k.count():await k.click(timeout=8000);await fe.ruhe();await fe.g.wait_for_timeout(400)
                x=await fe.sehen();aus[name]=dict(seite=x['seite'],ueber=x['ueber'],laden=await fe.g.locator('[data-merk=laden]').count(),text=x['text'][:900])
                await fe.g.screenshot(path=f'{AUS}/{name}.jpg',type='jpeg',quality=70)
            except Exception as e:aus[name]=dict(fehler=str(e)[:200])
            t=aus[name].get('text','').replace('\n',' / ')
            print(name,aus[name].get('seite'),aus[name].get('ueber'),t[:260] if t else aus[name],flush=True)
            json.dump(aus,open(K.R9+'/kaputt.json','w'),ensure_ascii=False)
        for name,inhalt in {'einst_muell':'hallo','einst_leer':'','einst_wert':'{"version":1,"sprache":"xx","einheiten":"ellen","anzeige":"x"}'}.items():
            d=tempfile.mkdtemp(prefix='r9q_');open(d+'/einstellungen.json','w').write(inhalt)
            try:
                await fe.neu('1',ordner=d);x=await fe.sehen();aus[name]=dict(seite=x['seite'],ueber=x['ueber'],text=x['text'][:900]);await fe.g.screenshot(path=f'{AUS}/{name}.jpg',type='jpeg',quality=70)
            except Exception as e:aus[name]=dict(fehler=str(e)[:200])
            print(name,str(aus[name])[:300],flush=True)
        json.dump(aus,open(K.R9+'/kaputt.json','w'),ensure_ascii=False)
        await fe.zu();await b.close()
asyncio.run(main())
