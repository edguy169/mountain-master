import asyncio,sys,json
sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
from wm import *
async def tun(fe):
    for st,de in (('x_tot',False),('x_tot',True)):
        try:
            await fe.laden(st,zu=False,w=(1280 if de else 1600),h=(720 if de else 900),deutsch=de)
            z=await fe.sehen();await fe.foto(f'{R}/auf/{st}{"_de" if de else ""}.jpg');print(st,de,z['seite'],z['ueber'],'|',z['text'].replace('\n',' | ')[:500])
            print('   KNOEPFE',[(k['merk'],k['text'][:30],k['aus']) for k in z['knoepfe'] if not k['merk'].startswith('nav')][:14],'Fehler',fe.fehler[:3],flush=True)
        except Exception as e:print(st,de,'FEHLER',str(e)[:300],flush=True)
asyncio.run(mit_browser(tun))
