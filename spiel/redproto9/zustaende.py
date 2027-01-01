"""Prüfer 9, Liste 1: Spielstände, die das Spiel selbst erspielt hat (ganze --halt ... --nach), laden und jede Seite der Tour ansehen.
Aufruf: python3 zustaende.py NAME=DATEI [NAME=DATEI ...]   Ergebnis $R9/zust/"""
import sys,os,json,asyncio,subprocess,tempfile,shutil,re
HIER=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,HIER);sys.path.insert(0,os.path.dirname(HIER))
ARG=sys.argv[1:];sys.argv=[sys.argv[0]]
import knoepfe as K,probe_oberflaeche as P
from playwright.async_api import async_playwright
AUS=K.R9+'/zust';os.makedirs(AUS,exist_ok=True)
async def main():
    sv=subprocess.Popen(['dotnet',P.DLL,'dateien','--repo',P.REPO],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True);adr=sv.stdout.readline().strip()
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path=P.CHROME,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--no-sandbox','--enable-webgl'])
        fe=K.Fenster(b,adr)
        for a in ARG:
            name,datei=a.split('=');erg=[]
            async def laden():
                d=tempfile.mkdtemp(prefix='r9z_');shutil.copy(datei,d+'/spielstand.json');await fe.neu('1',ordner=d);await fe.g.locator('[data-merk=laden]').click(timeout=15000);await fe.ruhe();await fe.g.wait_for_timeout(500)
            async def sieh(was):
                x=await fe.sehen();pr=await fe.g.evaluate(P.PRUEF);await fe.g.screenshot(path=f'{AUS}/{name}_{was}.jpg',type='jpeg',quality=70)
                erg.append(dict(was=was,seite=x['seite'],ueber=x['ueber'],text=x['text'],pruef=pr));print(name,was,x['seite'],x['ueber'],pr[:3],flush=True)
            async def gehe(was,*sels):
                try:
                    await laden()
                    for q in sels:
                        l=fe.g.locator(q)
                        if not await l.count():return
                        await l.first.click(timeout=8000);await fe.ruhe()
                    await fe.g.wait_for_timeout(300);await sieh(was)
                except Exception as e:print(name,was,'nicht erreicht',str(e)[:150],flush=True)
            await gehe('haupt')
            await gehe('planung','[data-merk=navplanung]')
            await gehe('rollen','[data-merk=navplanung]','[data-merk=rollen]')
            await gehe('route','[data-merk=navplanung]','[data-merk=route]')
            await gehe('rucksaecke','[data-merk=navplanung]','[data-merk=ausruestung]')
            await gehe('abbruchfrage','[data-merk=navplanung]','[data-merk=absagen]')
            await gehe('berg','[data-merk=navberg], [data-merk=jetzt0_0]')
            await gehe('ganze_tour','[data-merk=navberg], [data-merk=jetzt0_0]','#seite button:has-text("Whole trip")')
            await gehe('morgen','[data-merk=gruppe0]')
            await gehe('vorraete','#seite [data-merk=All]')
            await gehe('menue','[data-merk=menue]')
            await gehe('in3d','[data-merk=in_3d]')
            await laden()
            n=await fe.g.locator('[data-merk=ich], #seite .mitglied, #seite [data-merk^=profil], #seite [data-merk^=person]').count()
            merks=[k['merk'] for k in (await fe.sehen())['knoepfe']]
            await gehe('profil','[data-merk=ich]')
            # andere Profile: die Namen in der Teamleiste
            for i in range(12):
                try:
                    await laden();l=fe.g.locator('#seite [data-merk^=wer], #seite [data-merk^=profil], #seite [data-merk^=mann], #seite [data-merk^=kopf]')
                    if i>=await l.count():break
                    await l.nth(i).click(timeout=8000);await fe.ruhe();await sieh(f'profil{i}')
                except Exception as e:break
            print(name,'merks',merks,flush=True)
            json.dump(erg,open(f'{AUS}/{name}.json','w'),ensure_ascii=False)
        await fe.zu();await b.close()
asyncio.run(main())
