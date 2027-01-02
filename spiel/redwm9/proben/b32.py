import asyncio,sys,json
sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
from wm import *
async def tun(fe):
    for m in ['fragen','navkarriere_zuhause','navkarriere_welt','navkarriere_person','navkarriere_vorhaben','ich','menue']:
        await fe.laden('x_tot',zu=False);z=await fe.sehen();merk=[k['merk'] for k in z['knoepfe']]
        cand=[x for x in merk if x==m]
        if not cand:print(m,'nicht da',[x for x in merk if x.startswith('nav')]);cand=None
        if not cand:continue
        await fe.klick(m,zu=False);z=await fe.sehen();await fe.foto(f'{R}/auf/tot_{m}.jpg');print('==',m,z['seite'],z['ueber'],'|',z['text'].replace('\n',' | ')[100:500])
        print('   ',[(k['merk'],k['text'][:25],k['aus']) for k in z['knoepfe']][:16],flush=True)
asyncio.run(mit_browser(tun))
