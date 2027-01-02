import sys,re;sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
from wm import *
async def tun(fe):
    async def lauf(wie):
        await fe.neu(w=1280,h=720,deutsch=True,fuss='fuss')
        async def zeig(n):
            z=await fe.sehen();await fe.foto(f'{R}/klein_n/{wie}_{n:02d}_{z["seite"]}.jpg');pr=await fe.g.evaluate(P.PRUEF);print(wie,n,z['seite'],z['ueber'],pr[:3],flush=True);return z
        z=await zeig(0);b=[k for k in z['knoepfe'] if 'karriere' in k['text'].lower()];await fe.klick(b[0]['merk'],zu=False);z=await zeig(1)
        k=[k for k in z['knoepfe'] if k['merk']==wie];await fe.klick(k[0]['merk'],zu=False);z=await zeig(2)
        for n in range(3,9):
            w=[k for k in z['knoepfe'] if not k['aus'] and k['merk'] in('Next','Done','weiter','antwort0','Weiter','Fertig')] or [k for k in z['knoepfe'] if not k['aus'] and k['text'] in('Weiter','Fertig','Los')]
            if z['seite']=='karriere_zuhause' or not w:break
            await fe.klick(w[-1]['merk'],zu=False);z=await zeig(n)
    await lauf('erwachsen');await lauf('kindheit')
    await fe.laden('leben_1973',w=1280,h=720,deutsch=True,fuss='fuss');await fe.weg(WEGE['person_reden']);await fe.klick('tu_aufhoeren');await fe.foto(R+'/klein_n/ende_1.jpg');print('ende',await fe.g.evaluate(P.PRUEF),(await fe.sehen())['seite'])
    await fe.klick('nein',zu=False)
    await fe.weg(WEGE['berg']);await fe.klick('kin_3d');await fe.g.wait_for_timeout(5000);await fe.foto(R+'/klein_n/route3d.jpg');print('3d',await fe.g.evaluate(P.PRUEF),(await fe.sehen())['seite'])
asyncio.run(mit_browser(tun))
