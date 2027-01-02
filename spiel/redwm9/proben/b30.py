import asyncio,sys
sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
from wm import *
async def tun(fe):
    await fe.laden('x_frist_ohne');await fe.weg(WEGE['genehmigung']);await fe.foto(f'{R}/f30a.jpg')
    z=await fe.sehen();k=[x for x in z['knoepfe'] if x['text']=='Apply' and not x['aus']]
    await fe.klick(k[0]['merk'],zu=False);await fe.foto(f'{R}/f30b.jpg');z=await fe.sehen();print(z['ueber'],z['text'].replace('\n',' | ')[-300:])
asyncio.run(mit_browser(tun))
