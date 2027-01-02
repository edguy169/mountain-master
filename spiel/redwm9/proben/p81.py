import sys,re;sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
from wm import *
async def tun(fe):
    await fe.neu();z=await fe.sehen()
    b=[k for k in z['knoepfe'] if 'career' in k['text'].lower()];await fe.klick(b[0]['merk'],zu=False)
    for i in range(16):
        z=await fe.sehen();print(i,z['seite'],z['ueber'],z['text'].replace('\n',' | ')[:150],[(k['merk'],k['text'][:18]) for k in z['knoepfe'] if not k['aus']][-6:],flush=True)
        if z['seite'] in('karriere_zuhause','karriere_frage') or z['ueber']:break
        w=[k for k in z['knoepfe'] if not k['aus'] and (re.search('adult|grown',k['text'],re.I))] or [k for k in z['knoepfe'] if not k['aus'] and re.search(r'^(Next|Start|Begin|Continue|Go|Done|Start your career|Start climbing)',k['text'],re.I)]
        if not w:break
        await fe.klick(w[-1]['merk'],zu=False)
    await fe.fragen_zu();s=await fe.speicher()
    if s:json.dump(s,open(R+'/st/x_neu.json','w'),ensure_ascii=False);print('gespeichert',s['angaben'].get('tag'))
    else:print('nicht speicherbar')
asyncio.run(mit_browser(tun))
