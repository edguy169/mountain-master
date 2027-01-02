import sys,re;sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
from wm import *
async def jetzt(fe):
    z=await fe.sehen();return z['text'].split('Until something happens')[-1].replace('\n',' | ')[:900]
async def tun(fe):
    await fe.laden('x_krank');await fe.weg(WEGE['tour_berg']);await fe.klick('kplanen')
    await fe.klick('antwort1',zu=False);print('nach Antwort:',(await jetzt(fe))[:300],flush=True)
    await fe.fragen_zu();s0=await fe.speicher()
    for i in range(3):
        await fe.klick('tag')
        if await fe.ueber():print('Frage',await jetzt(fe));await fe.fragen_zu()
    for s in ['zuhause','tagebuch','post','vorhaben','kalender','arbeit']:
        await fe.weg(WEGE[s]);print(s,':',await jetzt(fe),flush=True);await fe.foto(f'{R}/p76_{s}.jpg')
    s1=await fe.speicher()
    for x in [s0,s1]:
        print([f[:8]+f[-6:] for f in x['stand']['karriere']['fahrten']['liste'] if 1 in f[6]])
asyncio.run(mit_browser(tun))
