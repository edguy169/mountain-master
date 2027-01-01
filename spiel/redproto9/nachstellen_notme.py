"""Prüfer 9: stellt den Satz „you say to <eigener Name>“ nach (The Nose, 1968, Juni, Lager und Fixseile, Startzahl 1). Jeder Tag wird protokolliert."""
import sys,os,json,asyncio,subprocess
HIER=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,os.path.dirname(HIER));sys.path.insert(0,HIER)
import probe_oberflaeche as P,probe_spieltest as S
from knoepfe import Fenster,F
from playwright.async_api import async_playwright
async def main():
    sv=subprocess.Popen(['dotnet',P.DLL,'dateien','--repo',P.REPO],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True);adr=sv.stdout.readline().strip()
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path=P.CHROME,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--no-sandbox','--enable-webgl'])
        fe=Fenster(b,adr);s=await fe.neu('1');g=s.g
        await S.zum_ziel(s,'El Capitan','Nose',1968,'June','Camps and fixed ropes','No');await s.klick(css=F,nach='team')
        while await g.locator('[data-merk=weg1]').count():await s.klick(merk='weg1')
        for _ in range(9):
            if 'Elite' in await s.text('[data-merk=aus_vorlage]'):break
            await s.klick(merk='vorlage1')
        await s.klick(merk='aus_vorlage');await s.klick(css=F,nach='packliste');await s.klick(css=F,nach='expedition')
        for tag in range(9):
            wo=await g.evaluate('document.body.getAttribute("data-steht")')
            if wo!='expedition':print('steht',wo);break
            t=await s.text('.jetzt');knoepfe=await g.locator('.jetzt .tinte').all_inner_texts()
            ich=(await g.locator('[data-merk=ich]').inner_text()).strip()
            print(f'--- Tag {tag}, ich = {ich}, Knöpfe {knoepfe}\n',t.replace('\n',' | '))
            if 'Not me' in t:
                await s.malen(True);await s.foto_(f'') if False else await g.screenshot(path=os.path.join(HIER,'bilder','F28_not_me.jpg'),type='jpeg',quality=80);break
            vorher=await g.locator('#buehne').inner_text()
            await s.klick(merk='tag');await fe.ruhe();print('    gedrückt: 1 day')
        await fe.zu();await b.close()
asyncio.run(main())
