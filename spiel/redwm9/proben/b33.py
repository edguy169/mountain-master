import asyncio,sys,json
sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
from wm import *
async def tun(fe):
    await fe.laden('x_tot',zu=False);await fe.klick('fragen',zu=False);await fe.foto(f'{R}/auf/f33a.jpg')
    for i in range(3):
        z=await fe.sehen()
        if not z['ueber']:break
        print('Frage',z['text'].replace('\n',' | ')[-500:])
        await fe.klick('antwort0',zu=False)
    z=await fe.sehen();print(z['seite'],z['ueber'],z['text'].replace('\n',' | ')[:500]);await fe.foto(f'{R}/auf/f33b.jpg')
    await fe.klick('navkarriere_vorhaben',zu=False);z=await fe.sehen();print(z['seite'],z['text'].replace('\n',' | ')[:500]);await fe.foto(f'{R}/auf/f33c.jpg')
    d=await fe.speicher()
    if d:print('Fahrten',[x[:12] for x in d['stand']['karriere']['fahrten']['liste'] if 1 in x[6]])
asyncio.run(mit_browser(tun))
