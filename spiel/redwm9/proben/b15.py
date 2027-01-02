"""Am Berg: losgehen und bis zum Bericht durchspielen, jede neue Ansicht als Bild."""
import sys;sys.path.insert(0,'/home/claude/mm-redwm/spiel/redwm9')
from wm import *
import glob
os.makedirs(R+'/amberg',exist_ok=True)
ABSCHNITT=r'''(t)=>{const b=[...document.querySelectorAll('button')].find(e=>e.textContent.trim()===t);if(!b)return null;const aus=[];let e=b.parentElement;const r=b.getBoundingClientRect();while(e&&e!==document.body){const c=getComputedStyle(e);if(e.scrollHeight>e.clientHeight+2&&c.overflowY!=='visible'){const q=e.getBoundingClientRect();aus.push({kl:e.className,ov:c.overflowY,sh:e.scrollHeight,ch:e.clientHeight,knopfUnten:Math.round(r.bottom),kastenUnten:Math.round(q.bottom),maske:c.maskImage.slice(0,40),leiste:e.offsetWidth-e.clientWidth})}e=e.parentElement}return aus}'''
BANNER=r'''()=>{const e=[...document.querySelectorAll('*')].filter(e=>e.children.length===0&&e.textContent.startsWith('Something has happened'));return e.map(x=>({tag:x.tagName,kl:x.className,eltern:x.parentElement.className,merk:x.getAttribute('data-merk')||x.parentElement.getAttribute('data-merk'),cur:getComputedStyle(x).cursor}))}'''
ROLL=r'''()=>[...document.querySelectorAll('#seite *')].filter(e=>e.scrollHeight>e.clientHeight+6&&e.clientHeight>20&&getComputedStyle(e).overflowY!=='visible').map(e=>[e.className,getComputedStyle(e).overflowY,e.scrollHeight,e.clientHeight,e.innerText.slice(0,30)])'''
async def tun(fe):
    st=sys.argv[1];kw={}
    if len(sys.argv)>2 and sys.argv[2]=='de':kw=dict(deutsch=True)
    await fe.laden(st,**kw);await fe.weg(['?navkarriere_reise'])
    n=0;t0=time.time();gesehen=set();log=[];alt=None;gl=0
    while n<90 and time.time()-t0<450:
        await fe.ruhe();z=await fe.sehen();n+=1
        key=(z['seite'],tuple(sorted(k['merk'] for k in z['knoepfe'])))
        if key not in gesehen:
            gesehen.add(key);i=len(gesehen);await fe.foto(f'{R}/amberg/{st}_{i:02d}_{z["seite"]}.jpg',berg=True)
            json.dump(z,open(f'{R}/amberg/{st}_{i:02d}.json','w'),ensure_ascii=False)
            pr=await fe.g.evaluate(P.PRUEF)
            if pr:print(st,i,z['seite'],'pruef',pr[:3])
        if 'Back where you started' in z['text'] and not getattr(fe,'m1',0):
            fe.m1=1;print('KARTE',await fe.g.evaluate(ABSCHNITT,'Change the route'),flush=True)
        if z['seite']=='karriere_zuhause' and 'Something has happened' in z['text']:
            t=(await fe.g.evaluate('document.body.innerText'));print('WAS',[l for l in t.split(chr(10)) if 'Haas' in l or 'Wojciech' in l],flush=True)
            for nav in ['navkarriere_person']:
                await fe.klick(nav,zu=False);t=await fe.g.evaluate('document.body.innerText')
                print('NAV',nav,await fe.seite(),[l for l in t.split(chr(10)) if 'Haas' in l or 'Wojciech' in l or 'happened' in l],flush=True)
                await fe.foto(f'{R}/amberg/banner_{nav}.jpg')
                if nav=='navkarriere_person':
                    await fe.g.locator('#seite').get_by_text('Fritz Haas').first.click(timeout=20000);await fe.ruhe();t=await fe.g.evaluate('document.getElementById("seite").innerText');print('HAAS',t.replace(chr(10),' | ')[:900],flush=True);await fe.foto(f'{R}/amberg/banner_haas.jpg')
            print('BANNER',await fe.g.evaluate(BANNER),flush=True);break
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
    json.dump(log,open(f'{R}/amberg/{st}.json','w'),ensure_ascii=False)
    print(st,n,'Schritte',len(gesehen),'Ansichten',round(time.time()-t0),'s; Fehler',fe.fehler[:3]);
    for x in log[-6:]:print('  ',x)
asyncio.run(mit_browser(tun))
