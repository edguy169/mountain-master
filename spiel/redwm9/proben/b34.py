import asyncio,sys,json
sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
from wm import *
async def tun(fe):
    await fe.neu()
    n=0
    async def zeig():
        nonlocal n
        z=await fe.sehen();await fe.foto(f'{R}/auf/k{n}.jpg');n+=1
        print(n-1,z['seite'],z['ueber'],'|',z['text'].replace('\n',' | ')[:350]);print('   ',[(k['merk'],k['text'][:40],k['aus']) for k in z['knoepfe'] if k['merk']] if z['seite'] in ('berg','bericht','karriere_zuhause','karriere_reise') else '',flush=True);return z
    z=await zeig()
    b=[k for k in z['knoepfe'] if 'career' in k['text'].lower()]
    await fe.klick(b[0]['merk'],zu=False);z=await zeig()
    for i in range(34):
        k=[x for x in z['knoepfe'] if 'child' in x['text'].lower() and not x['aus']]
        if k and i<3: await fe.klick(k[0]['merk'],zu=False)
        else:
            w=[x for x in z['knoepfe'] if x['merk'] in ('weiter','Next','next','los','Start','start','Done','gelesen') or x['text'] in ('Next','Start','Begin','Continue','Start career','Go on')]
            if z['ueber'] or z['seite']=='kindheit': w=[x for x in z['knoepfe'] if x['merk']=='antwort0'] or [x for x in z['knoepfe'] if x['merk'] in ('Done','weiter')] or w
            if not w: w=[x for x in z['knoepfe'] if x['merk'] and x['merk']!='menue' and not x['aus']]
            if z['seite'] in('karriere_zuhause',):break
            if z['seite']=='berg':
                w=[x for x in z['knoepfe'] if x['merk'].startswith('wahl') and not x['aus']][:1] or [x for x in z['knoepfe'] if x['merk'] in ('hinunter','abbrechen') and not x['aus']]
                if not w:
                    await fe.g.mouse.move(600,450);await fe.g.mouse.down()
                    for j in range(12): await fe.g.mouse.move(600+30*j,450);await fe.g.wait_for_timeout(120)
                    await fe.g.mouse.up();await fe.g.wait_for_timeout(2500);await fe.ruhe();z=await zeig();continue
            if z['seite']=='bericht': w=[x for x in z['knoepfe'] if x['merk']=='neue_tour'] or w
            if not w: break
            await fe.klick(w[-1]['merk'],zu=False)
        z=await zeig()
    print('Fehler',fe.fehler[:3])
asyncio.run(mit_browser(tun))
