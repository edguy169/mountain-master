import sys;sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
from wm import *
os.makedirs(R+'/ende',exist_ok=True)
async def tun(fe):
    await fe.laden(sys.argv[1] if len(sys.argv)>1 else 'leben_2005');await fe.weg(WEGE['person'])
    z=await fe.sehen();print([(k['merk'],k['text'][:25]) for k in z['knoepfe'] if 'Stop' in k['text'] or 'Private' in k['text']])
    p=[k for k in z['knoepfe'] if k['text']=='Private life']
    if p:await fe.klick(p[0]['merk'] or 'css:button:has-text("Private life")',zu=False)
    z=await fe.sehen();s=[k for k in z['knoepfe'] if 'Stop climbing' in k['text']];print('stop',[(k['merk'],k['text'],k['aus']) for k in s]);await fe.foto(R+'/ende/0.jpg')
    if not s:return
    await fe.klick(s[0]['merk'] or 'css:button:has-text("Stop climbing")',zu=False)
    for i in range(1,8):
        await fe.ruhe();z=await fe.sehen();print(i,z['seite'],z['ueber'],z['text'].replace('\n',' | ')[:500]);print('   ',[(k['merk'],k['text'][:20]) for k in z['knoepfe']][:16],flush=True);await fe.foto(f'{R}/ende/{i}.jpg')
        y=[k for k in z['knoepfe'] if k['text']=='Yes']
        if y:
            await fe.klick(y[0]['merk'] or 'css:button:has-text("Yes")',zu=False);continue
        K={k['merk']:k for k in z['knoepfe'] if not k['aus']}
        m=next((x for x in ['tu_ja','ja','tu_aufhoeren_ja','antwort0','Next','weiter','kweiter'] if x in K),None)
        if not m:break
        await fe.klick(m,zu=False)
    async def zeig(t):
        z=await fe.sehen();print(t,z['seite'],z['ueber'],[(k['merk'],k['text'][:22]) for k in z['knoepfe'] if not k['aus']][6:30],'|',z['text'].replace('\n',' | ')[:700],flush=True);await fe.foto(f'{R}/ende/x_{t}.jpg');return z
    if z['seite']=='karriere_ende':
        await fe.klick('navkarriere_vorhaben',zu=False);await fe.klick('kidee0',zu=False);z=await zeig('plan')
        for i in range(2):
            K=[k['merk'] for k in z['knoepfe'] if not k['aus']]
            m=next((x for x in ['kkaufen','kplanen'] if x in K),None)
            h=[k['merk'] for k in z['knoepfe'] if not k['aus'] and 'haupt' in k['kl'] and not k['merk'].startswith('nav') and k['merk']!='kzum_berg']
            m=m or (h[0] if h else None)
            if not m:break
            print('klick',m);await fe.klick(m,zu=False);z=await zeig('plan%d'%i)
            if z['seite']!='karriere_tour':break
        await fe.klick('navkarriere_zuhause',zu=False);z=await zeig('heim')
    print('Fehler',fe.fehler[:3])
asyncio.run(mit_browser(tun))
