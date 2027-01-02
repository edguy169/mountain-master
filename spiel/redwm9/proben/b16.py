"""Neue Karriere: jede Seite als Bild, Knöpfe mit Text."""
import sys;sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
from wm import *
os.makedirs(R+'/neu',exist_ok=True)
async def tun(fe):
    await fe.neu(None)
    for i,m in enumerate(sys.argv[1:]):
        if m!='-':
            await fe.klick(m,zu=False)
        await fe.ruhe();z=await fe.sehen()
        print(i,m,'->',z['seite'],z['ueber'],[(k['merk'],k['text'][:18],'AUS' if k['aus'] else '') for k in z['knoepfe']][:40],flush=True)
        await fe.foto(f'{R}/neu/{i:02d}_{z["seite"]}.jpg')
    print('Fehler',fe.fehler[:3])
asyncio.run(mit_browser(tun))
