import sys,re;sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
from wm import *
async def jetzt(fe,n):
    z=await fe.sehen();await fe.foto(f'{R}/p83_{n}.jpg')
    print(n,z['seite'],(await fe.g.evaluate('document.body.innerText')).split('Planning')[-1].replace('\n',' | ')[:420],flush=True)
async def tun(fe):
    await fe.laden('x_neu');s0=await fe.speicher();await fe.weg(WEGE['tour_berg']);await fe.klick('kplanen')
    await jetzt(fe,'geplant')
    await fe.fragen_zu();await jetzt(fe,'seite')
    for i in range(6):
        try:await fe.klick('bis')
        except Exception as e:print('grau');break
        await jetzt(fe,f'bis{i}')
        s=await fe.speicher() if not await fe.ueber() else None
        await fe.fragen_zu()
        s=await fe.speicher()
        f=s and [x[:9] for x in s['stand']['karriere']['fahrten']['liste'] if 1 in x[6]]
        print('  Tag',s and s['angaben'].get('tag'),'Fahrten',f and [(x[0],x[1],x[3][-14:],x[7],x[8]) for x in f],flush=True)
        if s and s['angaben'].get('tag')>'1963-05-05':break
    for n in ['zuhause','tagebuch','vorhaben']:
        await fe.weg(WEGE[n]);await jetzt(fe,n)
asyncio.run(mit_browser(tun))
