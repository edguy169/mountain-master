"""Prüfer 9: Einzelfälle. Rollenfenster in allen Größen und Sprachen, Gegend suchen ohne Treffer, Zufallsteam nach selbst angelegter Figur."""
import sys,os,json,asyncio,subprocess,tempfile
HIER=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,HIER);sys.path.insert(0,os.path.dirname(HIER));sys.argv=[sys.argv[0],'en']
import knoepfe as K,probe_oberflaeche as P,probe_ablauf as A,masse as M
from playwright.async_api import async_playwright
AUS=K.R9+'/einzel';os.makedirs(AUS,exist_ok=True)
async def main():
    sv=subprocess.Popen(['dotnet',P.DLL,'dateien','--repo',P.REPO],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True);adr=sv.stdout.readline().strip()
    aus={}
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path=P.CHROME,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--no-sandbox','--enable-webgl'])
        fe=K.Fenster(b,adr)
        async def bild(n):
            await fe.ruhe();x=await fe.sehen();l=await fe.g.evaluate(M.LAUF);aus[n]=dict(seite=x['seite'],text=x['text'][:700],lauf=l['aus'][:8]);await fe.g.screenshot(path=f'{AUS}/{n}.jpg',type='jpeg',quality=75)
            print(n,x['seite'],l['aus'][:5],flush=True);return x
        for spr in ('en','de'):
            try:
                d=tempfile.mkdtemp(prefix='r9e_')
                if spr=='de':json.dump({'version':1,'sprache':'de','einheiten':'fuss','anzeige':'vollbild'},open(d+'/einstellungen.json','w'))
                s=await fe.neu('5',ordner=d)
                if spr=='de':
                    en=json.load(open(P.REPO+'/spiel/texte/en.json'));de=json.load(open(P.REPO+'/spiel/texte/de.json'));M.um={v:de.get(k,v) for k,v in en.items() if isinstance(v,str)}
                await A.losgehen(s,2,5,9,frei=True);await s.klick(merk='navplanung',nach='planung');await s.klick(merk='rollen',nach='rollen');await bild('rollen_'+spr)
                for w,h in ((1280,720),(2560,1440),(1536,864),(1280,576)):
                    await fe.g.set_viewport_size(dict(width=w,height=h));await fe.g.wait_for_timeout(300);await fe.g.screenshot(path=f'{AUS}/rollen_{spr}_{w}x{h}.jpg',type='jpeg',quality=70)
            except Exception as e:aus['rollen_'+spr]=dict(fehler=str(e)[:300]);print('rollen',spr,e,flush=True)
        try:
            s=await fe.neu('6');await s.klick(merk='neue_tour',nach='ziel');await s.klick(merk='gebiet_liste',nach='gegend');f=fe.g.locator('[data-merk="suche"]');await f.fill('xyz');await fe.g.wait_for_timeout(200);await bild('gegend_nichts')
            await f.fill('ä');await fe.g.wait_for_timeout(200);await bild('gegend_ae')
        except Exception as e:print('gegend',e,flush=True)
        json.dump(aus,open(K.R9+'/einzel.json','w'),ensure_ascii=False)
        await fe.zu();await b.close()
asyncio.run(main())
