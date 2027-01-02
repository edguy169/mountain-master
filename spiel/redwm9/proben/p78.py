import sys,re;sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
from wm import *
async def tun(fe):
    await fe.laden('leben_1985');await fe.weg(WEGE['tour_berg']);await fe.klick('kplanen');await fe.klick('antwort1',zu=False);await fe.fragen_zu()
    [None for _ in range(0)]
    for i in range(3):
        try:await fe.klick('tag')
        except Exception as e:print('Knopf grau an Tag',i)
        await fe.fragen_zu();z=await fe.sehen();print(i,z['seite'],z['text'].replace('\n',' | ')[:420],flush=True)
    await fe.foto(R+'/p78.jpg')
asyncio.run(mit_browser(tun))
