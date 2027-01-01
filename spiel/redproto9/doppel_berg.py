"""Prüfer 9: Doppelklick auf Weitergehen am Berg (zwei Entscheidungen?) und Neu packen nach eigenem Umpacken."""
import sys,os,asyncio,subprocess
HIER=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,HIER);sys.path.insert(0,os.path.dirname(HIER))
sys.argv=[sys.argv[0]]
import knoepfe as K,probe_oberflaeche as P
from playwright.async_api import async_playwright
OUT=K.R9+'/dp';os.makedirs(OUT,exist_ok=True)
async def main():
    sv=subprocess.Popen(['dotnet',P.DLL,'dateien','--repo',P.REPO],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True);adr=sv.stdout.readline().strip()
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path=P.CHROME,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--no-sandbox','--enable-webgl'])
        fe=K.Fenster(b,adr)
        for art in ('einmal','zweimal'):
            s=await fe.neu('1');await K.TOUR['berg'](s);await fe.ruhe()
            await fe.g.screenshot(path=f'{OUT}/{art}_vor.jpg',type='jpeg',quality=80)
            k=fe.g.locator('[data-merk=wahl0]');x=await k.bounding_box();fe.post.clear()
            m=(x['x']+x['width']/2,x['y']+x['height']/2)
            await fe.g.mouse.click(*m)
            if art=='zweimal':await fe.g.mouse.click(*m)
            await fe.ruhe();await fe.g.wait_for_timeout(500);await fe.ruhe()
            t=(await fe.sehen())['text']
            print(art,[p_.get('art') for p_ in fe.post],t[:700].replace('\n',' / '))
            await fe.g.screenshot(path=f'{OUT}/{art}_nach.jpg',type='jpeg',quality=80)
        s=await fe.neu('1');await K.VOR['packliste'](s);await fe.ruhe()
        a=(await fe.sehen())['text']
        t=fe.g.locator('.pack .teil').first;await t.click();await fe.ruhe()
        ziel=fe.g.locator('.pack').last;await ziel.click(position=dict(x=100,y=300));await fe.ruhe()
        u=(await fe.sehen())['text'];await fe.g.screenshot(path=f'{OUT}/pack_um.jpg',type='jpeg',quality=80)
        await s.klick('Pack again');await fe.ruhe();n=(await fe.sehen())['text']
        print('umgepackt anders',a!=u,'| nach Neu packen wie am Anfang',a.split()[-40:]==n.split()[-40:],len(a),len(u),len(n))
        await fe.zu();await b.close()
asyncio.run(main())
