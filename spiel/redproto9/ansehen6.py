"""Prüfer 9, Liste 3: Rollen, Bericht, Profil auf der Tour. Öffnen, zurück, Text vergleichen. Ergebnis $R9/ansehen6.json"""
import sys,os,json,asyncio,subprocess,re
HIER=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,HIER);sys.path.insert(0,os.path.dirname(HIER));sys.argv=[sys.argv[0]]
import knoepfe as K,probe_oberflaeche as P,probe_ablauf as A
from playwright.async_api import async_playwright
async def _rollen(s):
    await A.losgehen(s,2,5,9,frei=True);await s.klick(merk='navplanung',nach='planung')
aus=[]
async def main():
    sv=subprocess.Popen(['dotnet',P.DLL,'dateien','--repo',P.REPO],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True);adr=sv.stdout.readline().strip()
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path=P.CHROME,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--no-sandbox','--enable-webgl'])
        fe=K.Fenster(b,adr)
        async def pruefe(name,lage,sel,zur):
            try:
                s=await fe.neu('1');await lage(s);await fe.ruhe();v=await fe.sehen()
                if not await fe.g.locator(sel).count():aus.append(dict(name=name,ergebnis='Knopf nicht da'));print(name,'Knopf nicht da',[k['merk'] for k in v['knoepfe']],flush=True);return
                await fe.g.locator(sel).first.click(timeout=8000);await fe.ruhe();o=await fe.sehen()
                await fe.g.locator(zur).first.click(timeout=8000);await fe.ruhe();n=await fe.sehen()
                e=dict(name=name,nach=o['seite']+('+Fenster' if o['ueber'] else ''),gleich=n['seite']==v['seite'] and n['text']==v['text'],weg=[l for l in v['text'].split('\n') if l not in n['text'].split('\n')][:4])
                aus.append(e);print(e,flush=True)
            except Exception as ex:aus.append(dict(name=name,ergebnis=str(ex)[:150]));print(name,'FEHLER',str(ex)[:200],flush=True)
        await pruefe('Planung, Rollen und wieder zu',_rollen,'[data-merk=rollen]','#ueber .kreuz')
        await pruefe('Bericht, ganze Tour und zurück',K.VOR['heim'],'#seite button:has-text("Whole trip"), #seite [data-merk=All]','#ueber .kreuz')
        await pruefe('Bericht, Menü und zurück',K.VOR['heim'],'[data-merk=menue]','#ueber .kreuz')
        await pruefe('Abbruchfrage schließen',K.VOR['frage'],'#ueber .kreuz','[data-merk=absagen]')
        await fe.zu();await b.close()
    json.dump(aus,open(K.R9+'/ansehen6.json','w'),ensure_ascii=False)
asyncio.run(main())
