"""Prüfer 9, Listen 3 und 6: vor der Tour jede Seite aus ihrer Elternseite öffnen, zurück, und den Text der Elternseite vergleichen.
Die Öffner kommen aus den Ergebnissen von knoepfe.py. Aufruf: python3 ansehen5.py LAGE [LAGE ...]   Ergebnis $R9/ansehen5_ERSTE.json"""
import sys,os,json,asyncio,subprocess,re
HIER=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,HIER);sys.path.insert(0,os.path.dirname(HIER))
LAGEN=sys.argv[1:];sys.argv=[sys.argv[0]]
if any(a in('karriere','kindheit','start') for a in LAGEN):os.environ['MM_KARRIERE']='1'
import knoepfe as K,probe_oberflaeche as P
from playwright.async_api import async_playwright
BINDEND=re.compile(r'^(Start climb|Set off|Done|Random climb|eintrag|massiv_|antwort|planen$|merken$|kindheit$|achtzehn$|Edit$|OK$)')
async def main():
    sv=subprocess.Popen(['dotnet',P.DLL,'dateien','--repo',P.REPO],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True);adr=sv.stdout.readline().strip()
    aus=[]
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path=P.CHROME,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--no-sandbox','--enable-webgl'])
        fe=K.Fenster(b,adr)
        for lage in LAGEN:
            d=json.load(open(f'{K.R9}/kn/{lage}.json'))
            oeffner=[z for z in d['knoepfe'] if 'aendert' in z and (z.get('seite_danach')!=d.get('seite') or 'ueber' in z['aendert'] or 'klappe' in z['aendert']) and not BINDEND.match(z['merk'] or z['text']) and not (z['merk']=='' and z['text']=='Close') and (z['text']=='Back')==bool(os.environ.get('HINHER'))]
            for z in oeffner:
                try:
                    await K.herstellen(fe,lage,None,'1');vor=await fe.sehen()
                    k=[x for x in vor['knoepfe'] if (x['merk'] or '')==z['merk'] and (x['text'] or x['name'])==z['text']]
                    if not k:aus.append(dict(lage=lage,knopf=z['text'][:30],ergebnis='Knopf nicht wiedergefunden'));continue
                    x,y=await fe.g.evaluate(K.KNOPF,k[0]['i']);await fe.g.mouse.click(x,y);await fe.ruhe()
                    offen=await fe.sehen();wie=None
                    if offen['seite']==vor['seite'] and offen['ueber']==vor['ueber'] and offen['klappe']!=vor['klappe']:
                        await fe.g.keyboard.press('Escape');await fe.ruhe();n=await fe.sehen();wie='Escape'
                        if n['klappe']!=vor['klappe']:
                            x,y=await fe.g.evaluate(K.KNOPF,[q for q in n['knoepfe'] if q['merk']==z['merk']][0]['i']);await fe.g.mouse.click(x,y);await fe.ruhe();wie='nochmal auf den Knopf'
                    elif os.environ.get('HINHER'):
                        c=fe.g.locator('#seite .fuss .haupt');wie='Next'
                        if await c.count():await c.first.click(timeout=8000);await fe.ruhe()
                    else:
                        if offen['ueber']:
                            c=fe.g.locator('#ueber button',has_text=re.compile('^(Cancel|Back|Close)$'))
                            if await c.count():wie=(await c.first.inner_text()).strip()
                            else:c=fe.g.locator('#ueber .kreuz');wie='Kreuz'
                        else:
                            c=fe.g.locator('#seite [data-merk=zurueck], #seite [data-merk=Back], #seite .seil .weiter');wie='Back'
                            if not await c.count():c=fe.g.locator('#seite button',has_text=re.compile('^Back$'))
                        if await c.count():await c.first.click(timeout=8000);await fe.ruhe()
                        else:wie='KEIN WEG ZURÜCK'
                    n=await fe.sehen()
                    va=vor['text'].split('\n');na=n['text'].split('\n')
                    gleich=n['seite']==vor['seite'] and n['text']==vor['text'] and n['klappe']==vor['klappe']
                    e=dict(lage=lage,von=vor['seite'],knopf=z['text'][:30],nach=offen['seite']+('+Fenster' if offen['ueber'] else ''),zurueck=wie,seite_zurueck=n['seite'],gleich=gleich,weg=[l for l in va if l not in na][:5],neu=[l for l in na if l not in va][:5])
                    aus.append(e)
                    if not gleich:print(lage,e['knopf'],'->',e['nach'],wie,'jetzt',n['seite'],'weg',e['weg'],'neu',e['neu'],flush=True)
                except Exception as ex:aus.append(dict(lage=lage,knopf=z['text'][:30],ergebnis=f'{type(ex).__name__}: {str(ex)[:120]}'));print(lage,z['text'][:30],'FEHLER',str(ex)[:150],flush=True)
                json.dump(aus,open(f'{K.R9}/ansehen5_{LAGEN[0]}{os.environ.get("HINHER","")}.json','w'),ensure_ascii=False)
        await fe.zu();await b.close()
    print('geprüft',len(aus),'gleich',sum(1 for e in aus if e.get('gleich')))
asyncio.run(main())
