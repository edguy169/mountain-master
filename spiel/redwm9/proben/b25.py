import sys;sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
from wm import *
async def tun(fe):
    await fe.laden('leben_1985');z=await fe.sehen();await fe.foto(R+'/b25_0.jpg')
    print(0,z['seite'],z['text'].replace('\n',' | ')[60:900],flush=True)
    for i in (1,2):
        fe.post.clear();await fe.klick('woche',zu=False);await fe.g.wait_for_timeout(2000);z=await fe.sehen();await fe.foto(f'{R}/b25_{i}.jpg')
        print(i,z['seite'],z['ueber'],[(p['art'],p['daten']) for p in fe.post if p['art']!='start_fragen'],z['text'].replace('\n',' | ')[60:900],flush=True)
asyncio.run(mit_browser(tun))
