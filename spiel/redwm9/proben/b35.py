"""Am Berg: losgehen und bis zum Bericht durchspielen, jede neue Ansicht als Bild."""
import sys;sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
from wm import *
os.makedirs(R+'/amberg_k',exist_ok=True)
async def tun(fe):
    st=sys.argv[1];kw={}
    if len(sys.argv)>2 and sys.argv[2]=='de':kw=dict(deutsch=True,w=1280,h=720,fuss='fuss')
    await fe.laden(st,**kw);await fe.weg(['?navkarriere_reise'])
    n=0;t0=time.time();gesehen=set();log=[];alt=None;gl=0
    while n<90 and time.time()-t0<450:
        await fe.ruhe();z=await fe.sehen();n+=1
        key=(z['seite'],tuple(sorted(k['merk'] for k in z['knoepfe'])))
        if key not in gesehen:
            gesehen.add(key);i=len(gesehen);await fe.foto(f'{R}/amberg_k/{st}_{i:02d}_{z["seite"]}.jpg',berg=True)
            json.dump(z,open(f'{R}/amberg_k/{st}_{i:02d}.json','w'),ensure_ascii=False)
            pr=await fe.g.evaluate(P.PRUEF)
            if pr:print(st,i,z['seite'],'pruef',pr[:3])
        K=[k for k in z['knoepfe'] if not k['aus'] and not k['merk'].startswith(('navkarriere','navplanung','navexpedition','menue','ich','nav'))]
        def rang(k):
            m=k['merk']
            for j,w in enumerate(['kzum_berg','Start climb','Losgehen','jetzt0_0','antwort0','wahl0','plan_ab','weiter','kweiter']):
                if m==w:return j
            if 'haupt' in k['kl'] and m not in('ereignis','tag','woche','bis'):return 20
            if m in('ereignis','bis'):return 30
            return 99
        K.sort(key=rang)
        if not K or rang(K[0])==99:
            log.append(('ohne Weg',z['seite'],[(k['merk'],k['text'][:20]) for k in z['knoepfe']][:14]));break
        sig=(z['seite'],z['text']);gl=gl+1 if sig==alt else 0;alt=sig
        if gl>3:log.append(('steht',z['seite'],[(k['merk'],k['text'][:20]) for k in K][:10]));break
        k=K[min(gl,len(K)-1)];log.append((z['seite'],k['merk'],k['text'][:24]))
        try:await fe.klick(k['merk'] if k['merk'] else 'css:button:has-text("'+k['text'][:20]+'")',zu=False)
        except Exception as e:log.append(('klick',str(e)[:150]));break
    json.dump(log,open(f'{R}/amberg_k/{st}.json','w'),ensure_ascii=False)
    print(st,n,'Schritte',len(gesehen),'Ansichten',round(time.time()-t0),'s; Fehler',fe.fehler[:3]);
    for x in log[-6:]:print('  ',x)
asyncio.run(mit_browser(tun))
