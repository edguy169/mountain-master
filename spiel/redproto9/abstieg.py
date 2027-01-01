"""Prüfer 9: Spielstand auf dem Abstieg nach einem Abbruch (vom Spiel selbst erspielt: ganze --halt "The way down"),
was sagt die Seite, was passiert bei „Go“, und was zeigt sie danach?"""
import sys,os,asyncio,subprocess,tempfile,shutil
HIER=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,HIER);sys.path.insert(0,os.path.dirname(HIER))
sys.argv=[sys.argv[0]]
import knoepfe as K,probe_oberflaeche as P
from playwright.async_api import async_playwright
AUS=K.R9+'/abst';os.makedirs(AUS,exist_ok=True)
async def main():
    sv=subprocess.Popen(['dotnet',P.DLL,'dateien','--repo',P.REPO],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True);adr=sv.stdout.readline().strip()
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path=P.CHROME,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--no-sandbox','--enable-webgl'])
        fe=K.Fenster(b,adr)
        d=tempfile.mkdtemp(prefix='r9a_');shutil.copy('/tmp/mm_stellen/abstieg.json',d+'/spielstand.json')
        await fe.neu('1',ordner=d);await fe.g.locator('[data-merk=laden]').click();await fe.ruhe();await fe.g.wait_for_timeout(600)
        async def zeig(n):
            x=await fe.sehen();await fe.g.screenshot(path=f'{AUS}/{n}.jpg',type='jpeg',quality=75);print('==',n,x['seite'],x['ueber']);print(x['text'][:1500].replace('\n',' / '),flush=True)
        await zeig('a_davor')
        k=fe.g.locator('#seite button:has-text("Go")').filter(has_text='Go')
        k=fe.g.get_by_role('button',name='Go',exact=True)
        if await k.count():await k.first.click();await fe.ruhe();await fe.g.wait_for_timeout(800);await zeig('b_go')
        for i in range(3):
            e=fe.g.locator('[data-merk=ereignis]')
            if not await e.count():break
            await e.first.click();await fe.ruhe();await fe.g.wait_for_timeout(600);await zeig(f'c_weiter{i}')
        await fe.zu();await b.close()
asyncio.run(main())
