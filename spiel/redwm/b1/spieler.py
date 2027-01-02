"""Werkzeug für Prüfer 1: Die echte Oberfläche in Chrome mit dem echten Kern (über redwm/b1/wirt), bedient über die echten Knöpfe.
Start: python3 spiel/redwm/b1/spieler.py PORT SAAT ORDNER   (Umgebung MM_KARTEN, MM_WIRT = Pfad zu Wirt.dll)
Danach je Befehl: python3 spiel/redwm/b1/tu.py PORT 'Python-Zeilen'  (Hilfen: sicht(), k(merk), t(text), stand(), neu_seit(), foto(name))"""
import asyncio,sys,os,json,io,contextlib,traceback,time
from playwright.async_api import async_playwright
HIER=os.path.dirname(os.path.abspath(__file__));SPIEL=os.path.dirname(os.path.dirname(HIER));REPO=os.path.dirname(SPIEL)
PORT=int(sys.argv[1]);SAAT=sys.argv[2];ORDNER=os.path.abspath(sys.argv[3]);os.makedirs(ORDNER+'/fotos',exist_ok=True);os.makedirs(ORDNER+'/stand',exist_ok=True)
DLL=os.environ.get('MM_DLL',SPIEL+'/kern.tests/bin/Release/net10.0/MountainMaster.Tests.dll');WIRT=os.environ['MM_WIRT']
os.environ['MM_KARRIERE']='1';os.environ.setdefault('MM_DEUTSCH','1')
RUHE="""()=>new Promise(f=>{const k='ruhe'+Math.random(),h=e=>{if(e.data&&e.data.seite==='gesicht'&&e.data.daten.schluessel===k){window.__h.splice(window.__h.indexOf(h),1);f()}};window.__h.push(h);Bruecke.senden('gesicht','holen',{schluessel:k})})"""
SICHT=r"""()=>{
 const u=document.getElementById('ueber'),oben=!u.hidden&&u.firstElementChild,w=oben?u:document.getElementById('seite');
 const sicht=e=>{const r=e.getBoundingClientRect(),c=getComputedStyle(e);return r.width>0&&r.height>0&&c.visibility!=='hidden'&&c.display!=='none'};
 const kn=[];for(const e of w.querySelectorAll('[data-merk],button,input,[role=button]')){if(!sicht(e))continue;kn.push({m:e.getAttribute('data-merk')||'',t:(e.innerText||e.value||e.getAttribute('aria-label')||'').trim().replace(/\s+/g,' ').slice(0,70),aus:!!e.disabled||e.classList.contains('aus')||e.getAttribute('aria-disabled')==='true',an:e.classList.contains('an')})}
 return {steht:document.body.getAttribute('data-steht'),oben:!!oben,text:(w.innerText||'').replace(/\n{2,}/g,'\n').replace(/[ \t]+/g,' '),knoepfe:kn}}"""

class Kern:
    async def start(s):
        s.p=await asyncio.create_subprocess_exec('dotnet',WIRT,'--repo',REPO,'--einstellungen',ORDNER+'/spiel','--saat',SAAT,stdin=asyncio.subprocess.PIPE,stdout=asyncio.subprocess.PIPE,stderr=open(ORDNER+'/kern_fehler.txt','a'),limit=1<<28)
        s.g=None;s.stand=None;s.log=open(ORDNER+'/nachrichten.jsonl','a');s.lauf=asyncio.create_task(s.lies())
    async def lies(s):
        while z:=await s.p.stdout.readline():
            try:n=json.loads(z)
            except Exception:s.log.write('!'+z.decode(errors='replace'));continue
            if 'b1stand' in n:s.stand.set_result(n['b1stand']);continue
            if n.get('seite') not in('gesicht','berg3d') and n.get('art')!='texte':s.log.write(z.decode());s.log.flush()
            if os.environ.get('MM_OHNE3D') and n.get('seite')=='berg3d':continue
            try:await s.g.evaluate('n=>window.__vomKern(n)',n)
            except Exception as e:print('!!',e,z[:300])
        print('DER KERN IST WEG, siehe kern_fehler.txt',flush=True)
    def an(s,n):s.p.stdin.write((n+'\n').encode())

H={}
async def warte():
    g=H['g']
    await asyncio.wait_for(g.evaluate(RUHE),600);await g.wait_for_timeout(25);await asyncio.wait_for(g.evaluate(RUHE),600);await g.wait_for_timeout(25)
    await g.wait_for_function("document.getElementById('seite').firstElementChild!==null",timeout=600000)
async def roh():return await H['g'].evaluate(SICHT)
async def sicht(knoepfe=True,zeichen=6000):
    x=await roh();print(f"== {x['steht']}{' (darüber)' if x['oben'] else ''}");print(x['text'][:zeichen].replace('\n',' · '))
    if knoepfe:print('   Knöpfe: '+' ; '.join(f"{k['m'] or '?'}={k['t']}{' [AUS]' if k['aus'] else ''}{' [an]' if k['an'] else ''}" for k in x['knoepfe']))
async def klick(sel,nr=-1,still=False):
    g=H['g'];e=g.locator(sel)
    n=await e.count()
    if not n:print('KEIN KNOPF '+sel);return False
    e=e.nth(nr if nr>=0 else n-1)
    rest=.32-(time.time()-H.get('zuletzt',0))
    if rest>0:await asyncio.sleep(rest)
    H['zuletzt']=time.time()
    try:await e.click(timeout=15000)
    except Exception as f:print('GEHT NICHT '+sel+': '+str(f)[:300]);return False
    await warte();return True
async def k(merk,nr=-1):
    """Knopf mit data-merk, in der obersten Ebene zuerst."""
    g=H['g'];w='#ueber ' if (await roh())['oben'] else ''
    return await klick(f'{w}[data-merk="{merk}"]:visible',nr)
async def t(text,nr=0,genau=False):
    """Knopf nach Aufschrift."""
    g=H['g'];w='#ueber ' if (await roh())['oben'] else ''
    return await klick(f'{w}button:visible:text-is("{text}")' if genau else f'{w}button:visible:has-text("{text}")',nr)
async def stand():
    K=H['kern'];K.stand=asyncio.get_running_loop().create_future();K.an('!stand');return await asyncio.wait_for(K.stand,600)
async def neu_seit(leise=False):
    """Was sich am Zustand der eigenen Figur seit dem letzten Aufruf geändert hat."""
    n=await stand();a=H.get('alt',{});H['alt']=n;aus=[]
    for s in n:
        if s=='heute' or a.get(s)==n[s]:continue
        x,y=a.get(s),n[s]
        if isinstance(y,list):
            x=x or [];w=[i for i in x if i not in y];d=[i for i in y if i not in x]
            if s in('buchungen',):w=[]
            if w or d:aus.append(f"{s}:"+''.join(f"\n      - {i}" for i in w)+''.join(f"\n      + {i}" for i in d))
        else:aus.append(f"{s}: {x} -> {y}")
    with open(ORDNER+'/stand/verlauf.txt','a') as f:f.write(f"## {n.get('heute')}\n"+'\n'.join(aus)+'\n')
    if not leise:print(f"-- Zustand {n.get('heute')}, Alter {n.get('alter')}, Konto {n.get('konto')}\n   "+'\n   '.join(aus))
    return n,aus
async def foto(name):
    await H['g'].wait_for_timeout(150);await H['g'].evaluate('document.fonts.ready');await H['g'].screenshot(path=f'{ORDNER}/fotos/{name}.jpg',type='jpeg',quality=70);print('Foto '+f'{ORDNER}/fotos/{name}.jpg')

async def bediene(r,w):
    n=int((await r.readline()).decode());code=(await r.readexactly(n)).decode();aus=io.StringIO()
    async with H['schloss']:
        with contextlib.redirect_stdout(aus):
            try:
                ns=H['ns'];src='async def __f():\n'+''.join('    '+z+'\n' for z in code.split('\n'))+'    return locals()\n'
                exec(src,ns);ns.update({k_:v for k_,v in (await asyncio.wait_for(ns['__f'](),int(os.environ.get('MM_GRENZE','420')))).items()})
            except Exception:traceback.print_exc(limit=4,file=aus)
    w.write(aus.getvalue().encode());await w.drain();w.close()

async def main():
    sv=await asyncio.create_subprocess_exec('dotnet',DLL,'dateien','--repo',REPO,stdin=asyncio.subprocess.PIPE,stdout=asyncio.subprocess.PIPE);ADR=(await sv.stdout.readline()).decode().strip()
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path=os.environ.get('CHROME','/usr/bin/google-chrome'),args=(['--no-sandbox','--disable-gpu','--disable-3d-apis'] if os.environ.get('MM_OHNE3D') else ['--use-angle=swiftshader','--enable-unsafe-swiftshader','--ignore-gpu-blocklist','--no-sandbox','--enable-webgl']))
        kern=Kern();await kern.start();g=await b.new_page(viewport=dict(width=1600,height=900));H.update(g=g,kern=kern,schloss=asyncio.Lock())
        g.on('pageerror',lambda e:open(ORDNER+'/seitenfehler.txt','a').write(str(e)+'\n'));g.on('console',lambda m:m.type=='error' and open(ORDNER+'/seitenfehler.txt','a').write(m.text+'\n'))
        await g.expose_function('__anKern',lambda n:kern.an(n))
        await g.add_init_script('window.__h=[];window.__vomKern=n=>window.__h.forEach(f=>f({data:n}));window.chrome=window.chrome||{};window.chrome.webview={postMessage:n=>window.__anKern(JSON.stringify(n)),addEventListener:(t,f)=>window.__h.push(f)};')
        kern.g=g;await g.goto(ADR+'spiel/oberflaeche/index.html?bildpunkte=.35');await g.wait_for_function('document.body.getAttribute("data-steht")',timeout=120000)
        H['ns']=dict(H=H,g=g,sicht=sicht,k=k,t=t,klick=klick,stand=stand,neu_seit=neu_seit,foto=foto,warte=warte,roh=roh,asyncio=asyncio,json=json,ORDNER=ORDNER,os=os)
        srv=await asyncio.start_server(bediene,'127.0.0.1',PORT);print('bereit',flush=True)
        async with srv:await srv.serve_forever()
asyncio.run(main())
