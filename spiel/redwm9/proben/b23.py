import sys;sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
from wm import *
async def tun(fe):
    for merk in ['kberuf_PART_TIME_5','kkuendigen']:
        await fe.laden('heim');await fe.klick('kzu_arbeit');await fe.klick(merk);t=(await fe.sehen())['text'].replace('\n',' | ');await fe.foto(f'{R}/b23_{merk}.jpg')
        print(merk,t[150:1500],flush=True)
asyncio.run(mit_browser(tun))
