"""Prüfer 9: drückt auf jeder Ausgangslage jeden Knopf, einmal und zweimal schnell, und prüft, ob Ansehen und Zurück den Stand ändert.
Aufruf: python3 spiel/redproto9/knoepfe.py LAGE [LAGE ...]     Ergebnis je Lage in $R9/kn/LAGE.json"""
import sys,os,json,asyncio,subprocess,tempfile,time,re,shutil,glob
HIER=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,os.path.dirname(HIER));sys.path.insert(0,HIER)
R9=os.environ.get('R9','/tmp/r9')
if any(a.startswith(('karriere','kindheit','lehre','start')) for a in sys.argv[1:]):os.environ['MM_KARRIERE']='1'
import probe_oberflaeche as P
import probe_ablauf as A
from probe_touren import VORAB
from playwright.async_api import async_playwright
F='.fuss .haupt'
KN=R9+'/kn';os.makedirs(KN,exist_ok=True)

SEHEN=r'''()=>{const U=document.getElementById('ueber'),W=U.hidden?document.getElementById('seite'):U;
 const sicht=e=>{const r=e.getBoundingClientRect(),c=getComputedStyle(e);return r.width>0&&r.height>0&&c.visibility!=='hidden'};
 const K=[...W.querySelectorAll('button'),...document.querySelectorAll('.klappliste button, .lehrblatt:not([hidden]) button')].filter(sicht);
 const zustand=[...W.querySelectorAll('[aria-pressed],[aria-checked],input')].map(e=>(e.getAttribute('aria-pressed')||e.getAttribute('aria-checked')||'')+(e.value||'')).join('|');
 const scroll=[...W.querySelectorAll('*')].map(e=>e.scrollTop).filter(x=>x>0).join(',');
 return {seite:document.body.getAttribute('data-steht'),ueber:!U.hidden,klappe:!!document.querySelector('.klappliste'),text:W.innerText,zustand,scroll,
   knoepfe:K.map((e,i)=>({i,merk:e.getAttribute('data-merk')||'',kl:e.className,text:(e.textContent||'').trim().replace(/\s+/g,' ').slice(0,80),name:e.getAttribute('aria-label')||'',aus:!!e.disabled}))}}'''
KNOPF=r'''i=>{const U=document.getElementById('ueber'),W=U.hidden?document.getElementById('seite'):U;
 const sicht=e=>{const r=e.getBoundingClientRect(),c=getComputedStyle(e);return r.width>0&&r.height>0&&c.visibility!=='hidden'};
 const K=[...W.querySelectorAll('button'),...document.querySelectorAll('.klappliste button, .lehrblatt:not([hidden]) button')].filter(sicht);
 const e=K[i];document.querySelectorAll('[data-r9]').forEach(x=>x.removeAttribute('data-r9'));e.setAttribute('data-r9','1');e.scrollIntoView({block:'nearest'});const r=e.getBoundingClientRect();return [r.left+r.width/2,r.top+r.height/2]}'''

class Fenster:
    def __init__(s,b,adr):s.b=b;s.adr=adr;s.s=None
    async def neu(s,saat='1',w=1600,h=900,ordner=None):
        await s.zu()
        s.ordner=ordner or tempfile.mkdtemp(prefix='r9k_');P.SAAT=str(saat);s.kern=P.Kern();await s.kern.start(s.ordner);s.post=[]
        g=await s.b.new_page(viewport=dict(width=w,height=h));s.fehler=[]
        g.on('pageerror',lambda e:s.fehler.append(str(e)));g.on('console',lambda m:s.fehler.append(m.text) if m.type=='error' else None)
        def an(n):
            if '"gesicht"' not in n[:60]:s.post.append(json.loads(n))
            s.kern.an(n)
        await g.expose_function('__anKern',an)
        await g.add_init_script('window.__h=[];window.__vomKern=n=>window.__h.forEach(f=>f({data:n}));window.chrome=window.chrome||{};window.chrome.webview={postMessage:n=>window.__anKern(JSON.stringify(n)),addEventListener:(t,f)=>window.__h.push(f)};')
        await g.add_init_script(VORAB)
        s.kern.seiten=[g];await g.goto(s.adr+'spiel/oberflaeche/index.html?bildpunkte=.5');s.s=P.Seite(g,s.kern);s.g=g;await s.s.steht('start');await s.s.malen(False)
        return s.s
    async def zu(s):
        if s.s:
            try:await s.g.close();await asyncio.wait_for(s.kern.ende(),20)
            except Exception:
                try:s.kern.p.kill()
                except Exception:pass
            s.s=None
    async def ruhe(s):
        for _ in range(3):
            try:await s.g.wait_for_function('document.body.getAttribute("data-steht")',timeout=60000);await s.g.evaluate(P.RUHE)
            except Exception:pass
            await s.g.wait_for_timeout(60)
    async def sehen(s):return await s.g.evaluate(SEHEN)
    async def speicher(s):
        """Speichert über das Menü und gibt die Datei zurück, oder nichts, wenn die Tour von selbst speichert."""
        g=s.g
        if await g.evaluate('!document.getElementById("ueber").hidden'):return None
        m=g.locator('[data-merk=menue]')
        if not await m.count():return None
        await m.first.click(timeout=8000);await s.ruhe()
        k=g.locator('#ueber [data-merk=speichern]:not([disabled])')
        if not await k.count():
            await g.locator('#ueber .kreuz').first.click(timeout=8000);await s.ruhe();return None
        await k.click(timeout=8000);await s.ruhe()
        for _ in range(3):
            if await g.evaluate('document.getElementById("ueber").hidden'):break
            x=g.locator('#ueber .kreuz')
            if await x.count():await x.first.click(timeout=8000);await s.ruhe()
            else:break
        f=A.stand(s.ordner)
        return open(f,encoding='utf-8').read() if os.path.exists(f) else None

def gleich(a,b):
    try:x=json.loads(a);y=json.loads(b)
    except Exception:return [] if a==b else ['(kein JSON) verschieden']
    aus=[]
    def g(x,y,p):
        if len(aus)>12:return
        if type(x)!=type(y):aus.append(f'{p}: {str(x)[:60]} > {str(y)[:60]}')
        elif isinstance(x,dict):
            for k in set(x)|set(y):g(x.get(k),y.get(k),p+'.'+k)
        elif isinstance(x,list):
            if len(x)!=len(y):aus.append(f'{p}: Länge {len(x)} > {len(y)}')
            for i,(u,v) in enumerate(zip(x,y)):g(u,v,f'{p}[{i}]')
        elif x!=y:aus.append(f'{p}: {str(x)[:60]} > {str(y)[:60]}')
    g(x,y,'');return aus

# ---------- Ausgangslagen ----------
async def zu_ziel(s,art=0):
    await s.klick(css='[data-merk=neue_tour]',nach='ziel')
    for _ in range(art):await s.klick(merk='art1')
async def zu_team(s):await zu_ziel(s);await s.klick(css=F,nach='team')
async def zu_heimat(s):await zu_team(s);await s.klick('Create new',nach='heimat')
async def weiter(s,*n):
    for x in n:await s.klick(css=F,nach=x)
async def _start(s):pass
async def _einst(s):await s.klick(css='[data-merk=einstellungen]',nach='einstellungen')
async def _ziel(s):await zu_ziel(s)
async def _gegend(s):await zu_ziel(s);await s.klick(merk='gebiet_liste',nach='gegend')
async def _liste(s):await zu_ziel(s);await s.klick(merk='jahr_liste')
async def _menue(s):await zu_ziel(s);await s.klick(merk='menue',nach='menue')
async def _team(s):await zu_team(s)
async def _team_voll(s):
    await zu_team(s)
    for _ in range(12):
        if await s.g.locator('.dazu .gross >> nth=1').count():await s.klick(css='.dazu .gross >> nth=1')
async def _team_zwei(s):await zu_team(s);await s.klick('Add another team')
async def _profil(s):await zu_team(s);await s.klick(merk='profil0',nach='profil')
async def _heimat(s):await zu_heimat(s)
async def _aussehen(s):await zu_heimat(s);await weiter(s,'aussehen')
async def _talent(s):await zu_heimat(s);await weiter(s,'aussehen','talent')
async def _charakter(s):await zu_heimat(s);await weiter(s,'aussehen','talent','charakter')
async def _packliste(s):await zu_team(s);await weiter(s,'packliste')
async def _abenteuerziel(s):await zu_ziel(s,1)
async def _proviant(s):
    await zu_ziel(s,1);await weiter(s,'team','proviant')
VOR={'start':_start,'einstellungen':_einst,'ziel':_ziel,'gegend':_gegend,'klappliste':_liste,'menue':_menue,'team':_team,'team_voll':_team_voll,'team_zwei':_team_zwei,'profil':_profil,
     'heimat':_heimat,'aussehen':_aussehen,'talent':_talent,'charakter':_charakter,'packliste':_packliste,'abenteuerziel':_abenteuerziel,'proviant':_proviant}

# Auf der Tour: einmal hinspielen, speichern, danach jedes Mal laden
async def _expedition(s):await A.losgehen(s,frei=True)
async def _expedition_gross(s):
    await s.klick(css='[data-merk=neue_tour]',nach='ziel');await s.klick(merk='gebiet1');await s.klick(merk='gebiet1');await A.art(s,4);await s.klick(merk='tod1');await s.klick(css=F,nach='team')
    for n in range(6):
        if await s.g.locator('.mitglied').count()<6:await s.klick(css='.dazu .gross >> nth=1')
    await weiter(s,'packliste');await s.klick(css=F);await s.g.wait_for_function('["expedition","frage"].includes(document.body.getAttribute("data-steht"))',timeout=180000)
    for _ in range(4):
        if await s.g.evaluate('document.body.getAttribute("data-steht")')=='frage':await s.irgendwohin(merk='antwort0')
async def _planung(s):await A.losgehen(s,frei=True);await s.klick(merk='navplanung',nach='planung')
async def _berg(s):await A.losgehen(s,frei=True);await s.klick(merk='jetzt0_0',nach='berg')
async def _frage(s):await A.losgehen(s,frei=True);await s.klick(merk='navplanung',nach='planung');await s.klick(merk='absagen',nach='frage')
async def _abenteuer(s):
    await zu_ziel(s,1);await s.klick(merk='tod1');await weiter(s,'team','proviant');await s.klick(css=F);await s.g.wait_for_function('["abenteuer","frage"].includes(document.body.getAttribute("data-steht"))',timeout=180000)
    for _ in range(3):
        if await s.g.evaluate('document.body.getAttribute("data-steht")')=='frage':await s.irgendwohin(merk='antwort0')
TOUR={'expedition':_expedition,'expedition_gross':_expedition_gross,'planung':_planung,'berg':_berg,'abenteuer':_abenteuer}

# Seiten, zu denen man etwas spielen muss
async def _route(s):await zu_ziel(s);await s.klick(merk='in_3d',nach='route');await s.berg(60)
async def _linie(s):await _route(s);await s.klick(merk='vorschlagen',nach='linie')
async def _einsatz(s):
    await A.losgehen(s,2,5,9,frei=True);await s.klick(merk='gruppe0',nach='morgen')
async def _selbst(s):await A.losgehen(s,2,5,9,frei=True);await s.klick(merk='einteilen',nach='expedition')
async def _berg3d(s):await A.losgehen(s,frei=True);await s.klick(merk='in_3d',nach='route');await s.berg(60)
async def _blatt(s):await _berg(s);await s.klick(css='.heute .weiter',nach='blatt')
async def _bericht(s):
    await A.losgehen(s,frei=True)
    for _ in range(120):
        w=await s.g.evaluate('document.body.getAttribute("data-steht")')
        if w=='bericht':return
        c={'expedition':'[data-merk=jetzt0_0], [data-merk=ereignis]','berg':'[data-merk=spiel2], [data-merk^=wahl]:not([disabled])','frage':'[data-merk=antwort0]'}.get(w)
        await s.irgendwohin(css=c)
async def _heim(s):
    # losgehen, umkehren, heimfahren: der kurze Weg zum Bericht
    await A.losgehen(s,frei=True);await s.klick(merk='jetzt0_0',nach='berg')
    for _ in range(60):
        w=await s.g.evaluate('document.body.getAttribute("data-steht")')
        if w=='bericht':return
        k=s.g.locator('[data-merk^=wahl]:not([disabled])',has_text=re.compile('Turn back|Umkehren|Climb down|Abseil|Go down'))
        if w=='berg' and await k.count():await k.first.click();await s.g.wait_for_timeout(300);continue
        h=s.g.locator('#seite button',has_text=re.compile('^(Go home|Heimfahren)$'))
        if w=='expedition' and await h.count():await h.first.click();await s.g.wait_for_timeout(500);continue
        await s.irgendwohin(css={'berg':'[data-merk=spiel2], [data-merk^=wahl]:not([disabled])','frage':'[data-merk=antwort0]'}.get(w,'[data-merk=ereignis], [data-merk=jetzt0_0]'))
async def _frage_beenden(s):await A.losgehen(s,frei=True);await s.klick(merk='menue',nach='menue');await s.klick('Quit',nach='rueckfrage')
async def _karriere(s):await s.klick(merk='karriere',nach='karriere')
async def _kindheit(s):
    await _karriere(s);await s.klick(merk='kindheit',nach='heimat')
    for _ in range(4):await s.irgendwohin(css='.fuss .haupt')
    await s.g.wait_for_function('document.body.getAttribute("data-steht")=="kindheit"',timeout=60000)
VOR.update({'heim':_heim,'frage':_frage,'selbst':_selbst,'route':_route,'linie':_linie,'morgen':_einsatz,'berg3d':_berg3d,'blatt':_blatt,'bericht':_bericht,'rueckfrage':_frage_beenden,'karriere':_karriere,'kindheit':_kindheit})
async def herstellen(fe,lage,stand,saat):
    if lage in VOR:
        s=await fe.neu(saat);await VOR[lage](s)
    else:
        d=tempfile.mkdtemp(prefix='r9k_');shutil.copy(stand,d+'/'+os.path.basename(stand))   # vor dem Start des Kerns
        s=await fe.neu(saat,ordner=d)
        await s.klick(css='[data-merk=laden]');await fe.ruhe()
    await fe.ruhe();return s

def stamm(m):return re.sub(r'\d+|-','',m.split('_ROUTE')[0])

async def lage(fe,name,saat='1'):
    erg=dict(lage=name,knoepfe=[]);stand=None;a=time.time()
    if name in TOUR:
        s=await fe.neu(saat);await TOUR[name](s);await fe.ruhe();vorher=await fe.sehen()
        t=await fe.speicher()
        if t is None:print(name,'speichert nicht von Hand');return erg
        d=f'{KN}/{name}_stand';os.makedirs(d,exist_ok=True);stand=d+'/'+os.path.basename(A.stand(fe.ordner));open(stand,'w').write(t)
        await herstellen(fe,name,stand,saat);nachher=await fe.sehen();erg['laden']=dict(vorher=(vorher['seite'],vorher['ueber']),nachher=(nachher['seite'],nachher['ueber']),text_gleich=vorher['text']==nachher['text'],vorher_text=vorher['text'],nachher_text=nachher['text'])
    await herstellen(fe,name,stand,saat);basis=await fe.sehen();erg['seite']=basis['seite'];erg['text']=basis['text']
    ursprung=None
    if name in TOUR:ursprung=await fe.speicher()
    je={}
    for k in basis['knoepfe']:
        st=stamm(k['merk']) or k['kl']
        je[st]=je.get(st,0)+1
        z=dict(merk=k['merk'],text=k['text'] or k['name'],kl=k['kl'],aus=k['aus'])
        erg['knoepfe'].append(z)
        if k['aus']:continue
        if je[st]>(2 if st in('eintrag','region_','massiv_','taufe') or len(basis['knoepfe'])>40 else 6):z['ausgelassen']='gleiche Sorte';continue
        if k['text'] in('Quit','Beenden'):z['ausgelassen']='beendet das Programm, eigene Prüfung';continue
        try:
            await herstellen(fe,name,stand,saat);vor=await fe.sehen()
            if len(vor['knoepfe'])<=k['i']:z['fehler']='Lage nicht gleich';continue
            x,y=await fe.g.evaluate(KNOPF,k['i']);fe.post.clear()
            await fe.g.mouse.click(x,y);await fe.ruhe();eins=await fe.sehen()
            z['post']=[f"{p.get('seite')}/{p.get('art')}" for p in fe.post if p.get('art')!='start_fragen'][:4]
            z['seite_danach']=eins['seite'];z['aendert']=[n for n in('seite','ueber','klappe','text','zustand','scroll') if vor[n]!=eins[n]]
            if fe.fehler:z['konsole']=fe.fehler[:3]
            if 'text' in z['aendert'] and eins['seite']==vor['seite']:
                va=vor['text'].split('\n');ei=eins['text'].split('\n');z['neu']=[l for l in ei if l not in va][:5];z['weg']=[l for l in va if l not in ei][:5]
            else:z['nach_text']=eins['text'][:300]
            # Ansehen und zurück: der Stand muss derselbe sein
            if ursprung is not None and (eins['seite']!=vor['seite'] or eins['ueber']) and not any(p.startswith(('expedition/vor','frage/','berg/wahl','abenteuer/weiter')) for p in z['post']):
                zur=None
                for _ in range(3):
                    n=await fe.sehen()
                    if n['seite']==vor['seite'] and not n['ueber']:break
                    c=fe.g.locator('#ueber:not([hidden]) .kreuz')
                    if not await c.count():c=fe.g.locator('[data-merk=zurueck], .seil .weiter, [data-merk=nav'+{'planung':'planung','berg':'berg'}.get(vor['seite'],'expedition')+']')
                    if not await c.count():break
                    zur=await c.first.get_attribute('data-merk');await c.first.click(timeout=8000);await fe.ruhe()
                n=await fe.sehen()
                if n['seite']==vor['seite'] and not n['ueber']:
                    t2=await fe.speicher()
                    if t2 is not None:z['ansehen']=dict(zurueck_mit=zur,stand=gleich(ursprung,t2),text_gleich=n['text']==vor['text'])
            # zweimal schnell
            await herstellen(fe,name,stand,saat)
            x,y=await fe.g.evaluate(KNOPF,k['i']);fe.post.clear()
            await fe.g.mouse.click(x,y);await fe.g.mouse.click(x,y);await fe.ruhe();await fe.g.wait_for_timeout(200);await fe.ruhe();zwei=await fe.sehen()
            z['doppel']=dict(gesendet=len([p for p in fe.post if p.get('art')!='start_fragen']),wie_einmal=zwei['text']==eins['text'] and zwei['seite']==eins['seite'],seite=zwei['seite'],post=[f"{p.get('seite')}/{p.get('art')}" for p in fe.post if p.get('art')!='start_fragen'][:4])
            if not z['doppel']['wie_einmal']:
                ei=eins['text'].split('\n');zw=zwei['text'].split('\n');z['doppel']['nur_einmal']=[l for l in ei if l not in zw][:4];z['doppel']['nur_zweimal']=[l for l in zw if l not in ei][:4]
            if fe.fehler:z['konsole']=fe.fehler[:3]
        except Exception as e:z['fehler']=f'{type(e).__name__}: {str(e)[:200]}'
        json.dump(erg,open(f'{KN}/{name}.json','w'),ensure_ascii=False,indent=0)
        if time.time()-a>1000:erg['abgebrochen']='Zeit';break
    json.dump(erg,open(f'{KN}/{name}.json','w'),ensure_ascii=False,indent=0)
    print(f"{name}: {len(erg['knoepfe'])} Knöpfe, {time.time()-a:.0f} s",flush=True);return erg

async def main():
    sv=subprocess.Popen(['dotnet',P.DLL,'dateien','--repo',P.REPO],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True);adr=sv.stdout.readline().strip()
    async with async_playwright() as p:
        for name in sys.argv[1:]:
            b=await p.chromium.launch(executable_path=P.CHROME,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--ignore-gpu-blocklist','--no-sandbox','--enable-webgl'])
            fe=Fenster(b,adr)
            try:await asyncio.wait_for(lage(fe,name),1150)
            except Exception as e:
                import traceback;print(name,'ABBRUCH',type(e).__name__,str(e)[:300]);traceback.print_exc(limit=-4)
            await fe.zu();await b.close()
if __name__=="__main__":asyncio.run(main())
