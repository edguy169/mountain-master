"""RED World Mode gegen das Konzept, Prüfer K1. Hält Spiel (echter Kern) und Chrome offen und führt Befehle aus, die kl.py schickt.
Start:  MM_KARTEN=<Karten> python3 spiel/redwm/k1/treiber.py <Arbeitsordner>
Jedes Spiel hat eigene Startzahl und eigenes Protokoll (<Arbeitsordner>/<spiel>/klicks.log, kern.jsonl, Bilder)."""
import sys,os,io,json,asyncio,contextlib,traceback,subprocess,time,textwrap,shutil,re
ARBEIT=os.path.abspath(sys.argv[1]);os.makedirs(ARBEIT,exist_ok=True)
HIER=os.path.dirname(os.path.abspath(__file__));SPIEL=os.path.dirname(os.path.dirname(HIER))
sys.path.insert(0,SPIEL);sys.argv=[sys.argv[0],'--fotos',ARBEIT+'/fotos']
import probe_oberflaeche as P
from probe_touren import OHNE_MALEN
from playwright.async_api import async_playwright
G={}

class Kern(P.Kern):
    def __init__(s,saat,ordner):s.saat=saat;s.verz=ordner
    async def start(s,ordner):
        s.p=await asyncio.create_subprocess_exec('dotnet',P.DLL,'bruecke-stdio','--repo',P.REPO,'--einstellungen',ordner,'--saat',str(s.saat),stdin=asyncio.subprocess.PIPE,stdout=asyncio.subprocess.PIPE,stderr=open(s.verz+'/kern.err','a'),limit=1<<26);s.seiten=[];s.lauf=asyncio.create_task(s.lies())
    async def lies(s):
        while z:=await s.p.stdout.readline():
            if not z.startswith(b'{'):
                open(s.verz+'/klicks.log','a').write('KERN '+z.decode()[:600]);print('KERN SAGT:',z.decode()[:300]);continue
            n=json.loads(z)
            if n.get('art') not in('texte','wissen','schnee','bild'):open(s.verz+'/kern.jsonl','a').write(z.decode())
            for g in s.seiten:
                try:await g.evaluate('n=>window.__vomKern(n)',n)
                except Exception as e:
                    if 'closed' not in str(e):print('!!',e)
    def an(s,n):
        open(s.verz+'/klicks.log','a').write('AN '+n[:300]+'\n');s.p.stdin.write((n+'\n').encode())

def log(t):
    open(G['verz']+'/klicks.log','a').write(t+'\n')

async def seite_neu():
    g=await G['b'].new_page(viewport=dict(width=G['w'],height=G['h']));fehler=[]
    g.on('pageerror',lambda e:fehler.append(str(e)));g.on('console',lambda m:fehler.append(m.text) if m.type=='error' else None)
    g.on('response',lambda r:fehler.append(f'{r.status} {r.url}') if r.status==404 else None)
    kern=G['kern']
    await g.expose_function('__anKern',lambda n:G['kern'].an(n))
    await g.add_init_script('window.__h=[];window.__vomKern=n=>window.__h.forEach(f=>f({data:n}));window.chrome=window.chrome||{};window.chrome.webview={postMessage:n=>window.__anKern(JSON.stringify(n)),addEventListener:(t,f)=>window.__h.push(f)};')
    kern.seiten=[g];await g.goto(G['adresse']+'spiel/oberflaeche/index.html?bildpunkte=.35');s=P.Seite(g,kern);s.fehler=fehler;await s.steht('start')
    G['s']=s;G['g']=g;await malen(False)

async def malen(an):
    try:
        await G['g'].wait_for_function('!!window.Berg3D',timeout=60000)
        await G['g'].evaluate('an=>{const R=Berg3D.ansicht.R;if(!R.__malt)R.__malt=R.render;R.render=an?R.__malt:()=>{}}',an)
    except Exception as e:print('malen',e)

async def neu(name,saat,w=1600,h=900):
    """Ein neues Spiel: eigener Spielerordner, eigener Kern, neue Seite."""
    if 's' in G:
        try:await G['g'].close();await G['kern'].ende()
        except Exception as e:print('altes Spiel:',e)
    v=f'{ARBEIT}/{name}';shutil.rmtree(v,ignore_errors=True);os.makedirs(v+'/spieler')
    G.update(verz=v,saat=saat,w=w,h=h,name=name,bildnr=0)
    G['kern']=Kern(saat,v);await G['kern'].start(v+'/spieler')
    log(f'SPIEL {name} saat {saat} {w}x{h}')
    await seite_neu();print('Spiel',name,'Startzahl',saat)

async def ruhe():
    await G['g'].evaluate(P.RUHE);await G['g'].wait_for_timeout(60)

LAGE='''()=>{const U=document.getElementById('ueber'),W=U.hidden?document.getElementById('seite'):U;
 const b=[...W.querySelectorAll('.berg3d, .berg3d-wartet')];b.forEach(e=>e.style.display='none');const text=W.innerText;b.forEach(e=>e.style.display='');
 const k=[...W.querySelectorAll('button,[data-merk],input,.gegend,.region')].filter(e=>e.getClientRects().length>0).map(e=>({m:e.getAttribute('data-merk')||'',t:(e.textContent||e.value||'').trim().replace(/\\s+/g,' ').slice(0,90),aus:!!e.disabled,c:e.className&&String(e.className).slice(0,40),title:e.title||e.getAttribute('aria-label')||''}));
 return {seite:document.body.getAttribute('data-steht'),ueber:!U.hidden,text,k}}'''

async def sieh(knoepfe=True,text=True):
    g=G['g'];await ruhe();x=await g.evaluate(LAGE)
    print(f"== Seite {x['seite']}{' (darüber)' if x['ueber'] else ''}")
    if text:print(re.sub(r'\n{2,}','\n',x['text']))
    if knoepfe:
        aus=[]
        for k in x['k']:
            if re.match(r'^nav|^$',k['m']) and k['m'].startswith('nav'):pass
            n=k['m'] or '~'+k['t'][:40]
            aus.append(n+('' if not k['m'] or not k['t'] else f"[{k['t'][:60]}]")+(' (grau)' if k['aus'] else ''))
        print('KNÖPFE: '+' | '.join(aus))
    if G['s'].fehler:print('FEHLER DER SEITE:',G['s'].fehler[:5]);G['s'].fehler.clear()
    l=re.search(r'.{0,30}(\{[a-z_]+\}|\[[a-z0-9]+\.[a-z_0-9.]+\]|undefined|NaN).{0,30}',x['text'])
    if l:print('LÜCKE IM TEXT:',l.group(0))
    return x

async def c(m,n=0,zeig=False,css=None):
    """Klick auf data-merk (oder css=, oder text mit ~)."""
    g=G['g'];await ruhe()
    U=await g.evaluate('!document.getElementById("ueber").hidden');wurzel='#ueber' if U else '#seite'
    if css:e=g.locator(f'{wurzel} {css}')
    elif m.startswith('~'):e=g.locator(f'{wurzel} button:visible',has_text=m[1:])
    else:e=g.locator(f'{wurzel} [data-merk="{m}"]')
    if await e.count()==0:e=g.locator(css or (f'button:visible:has-text("{m[1:]}")' if m.startswith('~') else f'[data-merk="{m}"]'))
    if await e.count()==0:print('KEIN KNOPF',m or css);return False
    e=e.nth(n)
    t=(await e.text_content() or '').strip().replace('\n',' ')[:60]
    if await e.is_disabled():print('GRAU:',m or css,t);return False
    log(f'KLICK {m or css} #{n} "{t}"')
    await g.evaluate('document.body.removeAttribute("data-steht")')
    await e.click(timeout=30000)
    try:await g.wait_for_function('document.body.getAttribute("data-steht")',timeout=2500)
    except Exception:
        await g.evaluate(P.RUHE);await g.evaluate('()=>{const U=document.getElementById("ueber");if(!document.body.getAttribute("data-steht"))document.body.setAttribute("data-steht","(gleich)")}')
    await ruhe()
    if zeig:await sieh()
    return True

async def bild(name=None,malt=True):
    g=G['g'];G['bildnr']+=1;p=f"{G['verz']}/{G['bildnr']:02d}_{name or await g.evaluate('document.body.getAttribute(\"data-steht\")')}.jpg"
    if malt:await malen(True)
    try:
        await g.wait_for_function('[...document.querySelectorAll(".gesicht")].every(e=>e.querySelector("img"))',timeout=60000)
        if malt:await G['s'].berg(120)
    except Exception as e:print('bild wartet:',str(e)[:100])
    await g.mouse.move(2,2);await g.wait_for_timeout(150);await g.screenshot(path=p,type='jpeg',quality=80)
    if malt:await malen(False)
    print('BILD',p);return p

async def laden_neu():
    """Spiel ganz zu, neu auf, Load. Vorher/nachher vergleichen."""
    g=G['g'];vor=await g.evaluate(LAGE)
    await g.close();await G['kern'].ende()
    G['kern']=Kern(G['saat'],G['verz']);await G['kern'].start(G['verz']+'/spieler')
    log('NEU GESTARTET');await seite_neu();await c('laden')
    nach=await G['g'].evaluate(LAGE)
    if vor['text']!=nach['text']:
        a,b=vor['text'].split('\n'),nach['text'].split('\n')
        import difflib
        print('UNTERSCHIED nach Laden (vorher seite %s, jetzt %s):'%(vor['seite'],nach['seite']));print('\n'.join(list(difflib.unified_diff(a,b,lineterm='',n=0))[:60]))
    else:print('nach dem Laden gleich, Seite',nach['seite'])

async def oeffne(name,saat,w=1600,h=900):
    """Ein schon angefangenes Spiel wieder aufmachen (Spielstand bleibt)."""
    v=f'{ARBEIT}/{name}';G.update(verz=v,saat=saat,w=w,h=h,name=name,bildnr=50)
    G['kern']=Kern(saat,v);await G['kern'].start(v+'/spieler');await seite_neu()

async def probe(was):
    """!karriere WAS an den Kern (heim, tour, expedition, fuehrer, klein, leben JAHR, seite NAME)."""
    await G['g'].evaluate('document.body.removeAttribute("data-steht")')
    G['kern'].an('!karriere '+was)
    try:await G['g'].wait_for_function('document.body.getAttribute("data-steht")',timeout=900000)
    except Exception as e:print('probe',e)
    await ruhe()
async def w(feld=None):
    """Letzte Werte, die der Kern an die Seite geschickt hat."""
    z=open(G['verz']+'/kern.jsonl').read().strip().split('\n')
    for l in reversed(z):
        n=json.loads(l)
        if n.get('art')=='werte' and (feld is None or feld==n.get('seite')):return n
G.update(probe=probe,w=w,oeffne=oeffne,seite_neu=seite_neu,neu=neu,c=c,sieh=sieh,bild=bild,laden_neu=laden_neu,malen=malen,ruhe=ruhe,asyncio=asyncio,re=re,json=json,log=log,G=G,LAGE=LAGE)

async def bediene(r,w):
    code=(await r.read()).decode();puf=io.StringIO()
    try:
        with contextlib.redirect_stdout(puf):
            exec('async def __f():\n'+textwrap.indent(code,'    '),G)
            await asyncio.wait_for(G['__f'](),1150)
    except Exception:puf.write(traceback.format_exc()[-2500:])
    w.write(puf.getvalue().encode());await w.drain();w.close()

async def main():
    sv=subprocess.Popen(['dotnet',P.DLL,'dateien','--repo',P.REPO],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True);G['adresse']=sv.stdout.readline().strip()
    async with async_playwright() as p:
        G['b']=await p.chromium.launch(executable_path=P.CHROME,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--ignore-gpu-blocklist','--no-sandbox','--enable-webgl'])
        s=await asyncio.start_unix_server(bediene,ARBEIT+'/sock')
        print('bereit',flush=True)
        async with s:await s.serve_forever()
asyncio.run(main())
