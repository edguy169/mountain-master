import sys;sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
from wm import *
async def tun(fe):
    for zwei in (False,True):
        await fe.laden('heim');await fe.fragen_zu()
        P={}
        for m in ('bis','tag'):
            bx=await fe.g.locator(f'[data-merk="{m}"]').first.bounding_box();P[m]=(bx['x']+bx['width']/2,bx['y']+bx['height']/2)
        await fe.g.mouse.click(*P['bis'])
        if zwei:
            await fe.g.wait_for_timeout(60);await fe.g.mouse.click(*P['tag'])
        await fe.g.wait_for_timeout(4000);await fe.ruhe()
        await fe.foto(f'{R}/b26_{int(zwei)}.jpg');z=await fe.sehen();print('zwei',zwei,z['seite'],z['text'].replace('\n',' | ')[:150])
        await fe.fragen_zu();z=await fe.sehen();print('  Datum danach:',z['text'].replace('\n',' | ')[:120],flush=True)
asyncio.run(mit_browser(tun))
