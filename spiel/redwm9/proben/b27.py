import sys;sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
from wm import *
async def tun(fe):
    await fe.laden('x_leiter');await fe.weg(WEGE['fahrt']);z=await fe.sehen()
    k=[k for k in z['knoepfe'] if 'Apply' in k['text']];print(k[:2])
    for i in (1,2):
        k=[x for x in (await fe.sehen())['knoepfe'] if 'Apply' in x['text'] and not x['aus']]
        if not k:print('kein Apply mehr');break
        await fe.klick(k[0]['merk'],zu=False);z=await fe.sehen();await fe.foto(f'{R}/b27_{i}.jpg');t=z['text'].replace('\n',' | ');print(i,z['seite'],z['ueber'],t[60:700],flush=True)
    for f in [x for x in os.listdir(fe.ordner)]:print(f)
    await fe.weg(WEGE['genehmigung']);z=await fe.sehen();print(z['text'].replace('\n',' | ')[60:700])
asyncio.run(mit_browser(tun))
