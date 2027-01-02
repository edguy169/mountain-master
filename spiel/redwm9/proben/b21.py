import sys;sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
from wm import *
async def tun(fe):
    await fe.laden(sys.argv[1],zu=False)
    for m in [None,'navkarriere_vorhaben','kidee0','navkarriere_zuhause','kzu_arbeit']:
        if m:
            try:await fe.klick(m,zu=False)
            except Exception as e:print(m,'geht nicht');continue
        z=await fe.sehen();print(m,'->',z['seite'],[(k['merk'],k['text'][:16]) for k in z['knoepfe'] if not k['aus']][4:22],'|',z['text'].replace('\n',' | ')[60:400],flush=True)
asyncio.run(mit_browser(tun))
