import sys,re;sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
from wm import *
async def jetzt(fe):
    z=await fe.sehen();return z['seite'],z['text'].split('Until something happens')[-1].replace('\n',' | ')[:420]
async def tun(fe):
    await fe.laden('x_krank');await fe.weg(WEGE['tour_berg']);await fe.klick('kplanen');print('nach Plan:',await jetzt(fe),flush=True);await fe.foto(R+'/p75_1.jpg')
    for i in range(3):
        await fe.klick('tag')
        print('Tag',i+1,await fe.ueber(),(await fe.g.evaluate('(document.querySelector(".kopfzeile")||document.body).innerText')).split('\n')[:6],await jetzt(fe),flush=True);await fe.foto(f'{R}/p75_{i+2}.jpg')
        if await fe.ueber():break
    await fe.fragen_zu();await fe.weg(WEGE['reise']);print('Reise',await jetzt(fe));await fe.foto(R+'/p75_r.jpg')
    z=await fe.sehen();print([(k['merk'],k['text'],k['aus'],k['grund']) for k in z['knoepfe'] if not k['merk'].startswith('nav')])
asyncio.run(mit_browser(tun))
