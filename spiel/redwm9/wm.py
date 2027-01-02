"""Prüfer 9, World Mode: gemeinsame Werkzeuge. Ein Fenster mit echtem Kern, Spielstand laden, über die echten Knöpfe zu jeder Seite."""
import sys,os,json,asyncio,subprocess,tempfile,time,re,shutil
os.environ['MM_KARRIERE']='1';os.environ.setdefault('MM_DEUTSCH','1')
HIER=os.path.dirname(os.path.abspath(__file__));SPIEL=os.path.dirname(HIER);sys.path.insert(0,SPIEL)
R=os.environ.get('R9','/tmp/r9wm');ST=R+'/st'
import probe_oberflaeche as P
from probe_touren import VORAB
from playwright.async_api import async_playwright
ARGS=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--ignore-gpu-blocklist','--no-sandbox','--enable-webgl']

SEHEN=r'''()=>{const U=document.getElementById('ueber'),W=U.hidden?document.getElementById('seite'):U;
 const sicht=e=>{const r=e.getBoundingClientRect(),c=getComputedStyle(e);return r.width>0&&r.height>0&&c.visibility!=='hidden'};
 const K=[...W.querySelectorAll('button,a.wort,input'),...document.querySelectorAll('.klappliste button')].filter(sicht);
 return {seite:document.body.getAttribute('data-steht'),ueber:!U.hidden,text:W.innerText,
  knoepfe:K.map(e=>{const g=e.closest('.gesperrt');return {merk:e.getAttribute('data-merk')||'',kl:e.className&&e.className.baseVal===undefined?e.className:'',text:(e.textContent||e.value||'').trim().replace(/\s+/g,' ').slice(0,80),name:e.getAttribute('aria-label')||'',aus:!!e.disabled,grund:g?(g.querySelector('.grund')||{}).textContent||'':'',an:e.getAttribute('aria-pressed')||''}})}}'''
NUR_DA=r'''(m)=>{const U=document.getElementById('ueber'),W=U.hidden?document.getElementById('seite'):U;
 return [...W.querySelectorAll('[data-merk="'+m+'"]')].filter(e=>!e.disabled&&e.getBoundingClientRect().width>0).length}'''

class F:
    def __init__(f,b,adr):f.b=b;f.adr=adr;f.g=None;f.kern=None
    async def zu(f):
        if f.g:
            try:await f.g.close()
            except Exception:pass
            f.g=None
        if f.kern:
            try:await asyncio.wait_for(f.kern.ende(),20)
            except Exception:
                try:f.kern.p.kill()
                except Exception:pass
            f.kern=None
    async def neu(f,stand=None,w=1600,h=900,saat='1',deutsch=False,fuss=None,ordner=None,punkte=.35):
        await f.zu();f.ordner=ordner or tempfile.mkdtemp(prefix='o_',dir=R)
        if stand:shutil.copy(stand if '/' in stand else f'{ST}/{stand}.json',f.ordner+'/spielstand.json')
        if deutsch or fuss:json.dump(dict(version=1,sprache='de' if deutsch else 'en',einheiten=fuss or 'meter',anzeige='vollbild'),open(f.ordner+'/einstellungen.json','w'))
        P.SAAT=saat;f.kern=P.Kern();await f.kern.start(f.ordner);f.post=[];f.von=[];f.fehler=[]
        g=await f.b.new_page(viewport=dict(width=w,height=h));f.g=g
        g.on('pageerror',lambda e:f.fehler.append(str(e)));g.on('console',lambda m:f.fehler.append(m.text) if m.type=='error' else None)
        g.on('response',lambda r:f.fehler.append(f'{r.status} {r.url}') if r.status==404 else None)
        kern=f.kern
        def an(n):
            if '"gesicht"' not in n[:60]:f.post.append(json.loads(n))
            kern.an(n)
        await g.expose_function('__anKern',an)
        await g.add_init_script('window.__h=[];window.__vomKern=n=>window.__h.forEach(f=>f({data:n}));window.chrome=window.chrome||{};window.chrome.webview={postMessage:n=>window.__anKern(JSON.stringify(n)),addEventListener:(a,f)=>window.__h.push(f)};')
        if not os.environ.get('ECHT'):await g.add_init_script(VORAB)
        f.kern.seiten=[g];await g.goto(f.adr+'spiel/oberflaeche/index.html'+(f'?bildpunkte={punkte}' if punkte else ''));f.s=P.Seite(g,f.kern);f.s.fehler=f.fehler
        await f.s.steht('start');return f
    async def ruhe(f):
        for _ in range(2):
            try:
                await f.g.wait_for_function('document.body.getAttribute("data-steht")',timeout=180000);await f.g.evaluate(P.RUHE)
            except Exception:pass
            await f.g.wait_for_timeout(45)
    async def seite(f):return await f.g.evaluate('document.body.getAttribute("data-steht")')
    async def sehen(f):return await f.g.evaluate(SEHEN)
    async def ueber(f):return await f.g.evaluate('!document.getElementById("ueber").hidden')
    async def fragen_zu(f):
        """Fragen, die aufgehen, liegen lassen (oder, wenn das nicht geht, die erste Antwort)."""
        for _ in range(25):
            if not await f.g.evaluate('!!document.querySelector("#ueber:not([hidden]) .karrierefrage")'):return
            c=f.g.locator('#ueber [data-merk=schliessen]')
            if not await c.count():c=f.g.locator('#ueber [data-merk=antwort0]')
            await c.first.click();await f.ruhe()
    async def klick(f,merk,zu=True):
        """Drückt den Knopf mit dieser Kennung (oder einen Selektor mit css:)."""
        if zu:await f.fragen_zu()
        css=merk[4:] if merk.startswith('css:') else f'[data-merk="{merk}"]'
        U='#ueber:not([hidden]) ' if await f.ueber() else ''
        e=f.g.locator(', '.join(U+c for c in css.split(', '))).first
        await f.s.einzeln();await e.click(timeout=15000);await f.ruhe()
    async def laden(f,stand,zu=True,**kw):
        await f.neu(stand,**kw);await f.klick('laden',zu=False)
        if await f.g.evaluate('!!document.querySelector(".rueckfrage")'):await f.klick('antwort0',zu=False)
        await f.g.wait_for_function('document.body.getAttribute("data-steht")!=="start"',timeout=180000);await f.ruhe()
        if zu:await f.fragen_zu()
        return f
    async def weg(f,pfad):
        for m in pfad:
            if m.startswith('?'):      # nur wenn da
                if not await f.g.evaluate(NUR_DA,m[1:]):continue
                m=m[1:]
            if m.startswith('such:'):
                await f.g.locator('[data-merk=suche]').first.fill(m[5:]);await f.g.wait_for_timeout(700);await f.ruhe();continue
            await f.klick(m)
        await f.fragen_zu()
    async def foto(f,datei,berg=False):
        try:await f.s.koepfe()
        except Exception:pass
        if berg and await f.g.evaluate('!!document.querySelector(".foto")'):
            try:await f.g.wait_for_function('[...document.querySelectorAll(".foto")].every(x=>x.querySelector("img"))',timeout=40000)
            except Exception:pass
        await f.g.mouse.move(2,2);await f.g.wait_for_timeout(100);await f.g.screenshot(path=datei,type='jpeg',quality=80)
    async def speicher(f):
        """Speichert über das Menü und gibt den Stand zurück."""
        g=f.g
        await f.fragen_zu()
        if await f.ueber():return None
        if not await g.locator('[data-merk=menue]').count():return None
        await f.klick('menue')
        k=g.locator('#ueber [data-merk=speichern]:not([disabled])')
        if not await k.count():
            await g.locator('#ueber .kreuz').first.click();await f.ruhe();return None
        await k.click();await f.ruhe()
        for _ in range(3):
            if not await f.ueber():break
            x=g.locator('#ueber .kreuz')
            if await x.count():await x.first.click();await f.ruhe()
            else:break
        l=[f.ordner+'/'+x for x in os.listdir(f.ordner) if x.endswith('.json') and x not in('einstellungen.json','koepfe.json')]
        return json.load(open(max(l,key=os.path.getmtime),encoding='utf-8')) if l else None

def gleich(x,y,aus=('seite','ueber','teile','summe','koepfe')):
    """Unterschiede zweier Spielstände."""
    d=[]
    def g(x,y,p):
        if len(d)>12:return
        if type(x)!=type(y):d.append(f'{p}: {str(x)[:80]} > {str(y)[:80]}')
        elif isinstance(x,dict):
            for k in sorted(set(x)|set(y)):
                if k not in aus and not re.fullmatch('[0-9A-F]{16}',k):g(x.get(k),y.get(k),p+'.'+k)
        elif isinstance(x,list):
            if len(x)!=len(y):d.append(f'{p}: Länge {len(x)} > {len(y)}')
            for i,(u,v) in enumerate(zip(x,y)):g(u,v,f'{p}[{i}]')
        elif x!=y:d.append(f'{p}: {str(x)[:80]} > {str(y)[:80]}')
    g(x,y,'');return d

# Wege vom Menü aus zu jeder Seite. ?x heißt nur wenn da
Z=['navkarriere_zuhause'];V=['navkarriere_vorhaben'];W=['navkarriere_welt'];I=['ich']
WEGE={'zuhause':Z,'woche':Z+['kzu_woche'],'kalender':Z+['kzu_kalender'],'post':Z+['kzu_post'],'tagebuch':Z+['kzu_tagebuch'],'ausruestung':Z+['kzu_ausruestung'],'wohnung':Z+['kzu_wohnung'],
 'arbeit':Z+['kzu_arbeit'],'kredit':Z+['kzu_arbeit','kkredit'],'buecher':Z+['kzu_arbeit','kbuecher'],'familie':Z+['css:.b-familie .kopfweg'],
 'welt':W,'zeitung':W+['kzur_zeitung'],'berg':W+['such:Eiger','css:.b-gegend .hin'],
 'person':I,'alle':I+['alle'],'halle':I+['halle'],'mentor':I+['mentor'],'person_geschichte':I+['reiter_geschichte'],'person_reden':I+['reiter_reden'],
 'vorhaben':V,'genehmigung':V+['kgenehmigung'],'verein':V+['kverein'],'tour':V+['kneu'],'tour_berg':V+['kneu','such:Matterhorn','kberg0'],
 'fahrt':V+['css:.b-geplant .reihe .klein'],'leiten':V+['css:.b-geplant .reihe .klein','kleiten'],'reise':['navkarriere_reise'],'menue':['menue'],'staende':['menue','css:button:has-text("Load"), button:has-text("Laden")'],'einstellungen':['menue','css:[data-merk="Settings"], [data-merk="Einstellungen"]']}
async def mit_browser(tun):
    sv=subprocess.Popen(['dotnet',P.DLL,'dateien','--repo',P.REPO],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True);adr=sv.stdout.readline().strip()
    try:
        async with async_playwright() as p:
            b=await p.chromium.launch(executable_path=P.CHROME,args=ARGS);fe=F(b,adr)
            try:await tun(fe)
            finally:await fe.zu();await b.close()
    finally:sv.kill()
