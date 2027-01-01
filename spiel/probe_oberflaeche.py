"""Probe der Oberfläche mit dem echten Kern, ohne Windows: Chrome statt WebView2, der Kern läuft über stdin und stdout.
Klickt jede Seite durch, prüft Überlauf, Überlappung und Fehler und macht die Bildschirmfotos in spiel/fotos/.
Vorbereiten: dotnet build spiel/kern.tests -c Release, dazu pip install playwright und ein Chrome.
Aufruf: python3 spiel/probe_oberflaeche.py [--nur TEIL,TEIL] [--fotos ORDNER]     (--nur filtert nach Namen der Abschnitte)"""
import traceback,sys,os,json,asyncio,shutil,tempfile,time,subprocess,functools
from playwright.async_api import async_playwright
os.environ.setdefault('MM_DEUTSCH','1')      # geprüft wird in beiden Sprachen, auch solange das Spiel Deutsch nicht anbietet
SPIEL=os.path.dirname(os.path.abspath(__file__));REPO=os.path.dirname(SPIEL)
arg=lambda n,s=None:sys.argv[sys.argv.index(n)+1] if n in sys.argv else s
NUR=arg('--nur');NUR=NUR.split(',') if NUR else None
FOTOS=arg('--fotos',SPIEL+'/fotos');os.makedirs(FOTOS,exist_ok=True)
KARTEN=os.path.realpath(os.environ.get('MM_KARTEN') or REPO+'/../mountain-master-maps')      # das Kartenprojekt daneben
DLL=os.environ.get('MM_DLL',SPIEL+'/kern.tests/bin/Release/net10.0/MountainMaster.Tests.dll')
SAAT=arg('--saat','1')      # dieselbe Startzahl gibt dieselben Leute und dieselben Touren
CHROME=os.environ.get('CHROME','/usr/bin/google-chrome')
rot=[];zeiten=[]
def ok(b,text):
    print(('ok   ' if b else 'ROT  ')+text,flush=True)
    if not b:rot.append(text)

class Kern:
    """Der echte Kern in einem eigenen Prozess, jede Zeile ist eine Nachricht."""
    async def start(s,ordner):
        s.p=await asyncio.create_subprocess_exec('dotnet',DLL,'bruecke-stdio','--repo',REPO,'--einstellungen',ordner,'--saat',SAAT,stdin=asyncio.subprocess.PIPE,stdout=asyncio.subprocess.PIPE,limit=1<<26);s.seiten=[]
        s.lauf=asyncio.create_task(s.lies())
    async def lies(s):
        while z:=await s.p.stdout.readline():
            for g in s.seiten:
                try:await g.evaluate('n=>window.__vomKern(n)',json.loads(z))
                except Exception as e:
                    if 'closed' not in str(e):print('!!',e,z[:600])
    def an(s,n):
        s.p.stdin.write((n+'\n').encode())
    async def ende(s):s.p.stdin.close();await s.p.wait();s.lauf.cancel()

PRUEF='''()=>{
 const s=document.getElementById('buehne').getBoundingClientRect(),f=s.width/1600,aus=[],name=e=>(e.className&&e.className.baseVal===undefined?'.'+e.className:e.tagName)+' "'+(e.textContent||'').trim().slice(0,40)+'"';
 const sicht=e=>{const r=e.getBoundingClientRect(),c=getComputedStyle(e);return r.width>0&&r.height>0&&c.visibility!=='hidden'};
 const wurzel=document.getElementById('ueber').hidden?document.getElementById('seite'):document.getElementById('ueber');
 // 1. Text, der breiter oder höher ist als sein Kasten, oder über die Seite hinausragt
 const rollt=e=>{for(let p=e;p&&p!==wurzel;p=p.parentElement){const o=getComputedStyle(p);if(/auto|scroll/.test(o.overflowX+o.overflowY))return true}return false};
 for(const e of wurzel.querySelectorAll('*')){if(!sicht(e)||e.closest('svg'))continue;const c=getComputedStyle(e),r=e.getBoundingClientRect(),rl=rollt(e);
  if(!/auto|scroll/.test(c.overflowX+c.overflowY)&&c.display!=='inline'&&e.tagName!=='INPUT'&&(e.scrollWidth>e.clientWidth+1&&e.clientWidth>0||!rl&&e.scrollHeight>e.clientHeight+2&&e.clientHeight>0)&&!e.hasAttribute('data-frei'))aus.push('läuft über '+name(e)+' '+[e.scrollWidth,e.clientWidth,e.scrollHeight,e.clientHeight]);
  if(!rl&&(r.left<s.left-1||r.right>s.right+1||r.top<s.top-1||r.bottom>s.bottom+1)&&!e.closest('[data-frei]'))aus.push('ragt hinaus '+name(e))}
 // 2. Texte und Knöpfe, die übereinander liegen
 const T=[];const w=document.createTreeWalker(wurzel,NodeFilter.SHOW_TEXT);let n;while(n=w.nextNode()){if(!n.nodeValue.trim()||!sicht(n.parentElement)||n.parentElement.closest('[data-frei]'))continue;const q=document.createRange();q.selectNodeContents(n);let k=null;for(let p=n.parentElement;p&&p!==wurzel;p=p.parentElement)if(/auto|scroll/.test(getComputedStyle(p).overflowY)){const b=p.getBoundingClientRect();k=k?{top:Math.max(k.top,b.top),bottom:Math.min(k.bottom,b.bottom)}:b}for(const r of q.getClientRects())if(!k||r.top>=k.top-2&&r.bottom<=k.bottom+2)T.push([r,n.parentElement])}
 for(let i=0;i<T.length;i++)for(let j=i+1;j<T.length;j++){const[a,x]=T[i],[b,y]=T[j];if(x===y)continue;const u=Math.min(a.right,b.right)-Math.max(a.left,b.left),v=Math.min(a.bottom,b.bottom)-Math.max(a.top,b.top);if(u>2*f&&v>5*f)aus.push('übereinander '+name(x)+' und '+name(y))}
 // 3. Leere Beschriftungen und Lücken, die niemand gefüllt hat
 for(const e of wurzel.querySelectorAll('button,h1,h2')){if(sicht(e)&&!e.textContent.trim()&&!e.getAttribute('aria-label'))aus.push('ohne Text '+e.outerHTML.slice(0,80))}
 if(/\\{[a-z_]+\\}|\\[[a-z]+\\.[a-z_]+\\]|undefined|NaN/.test(wurzel.innerText))aus.push('Lücke im Text '+wurzel.innerText.match(/.{0,20}(\\{[a-z_]+\\}|\\[[a-z]+\\.[a-z_]+\\]|undefined|NaN).{0,20}/)[0]);
 for(const e of wurzel.querySelectorAll('*')){if(e.children.length||!e.textContent.trim()||!sicht(e))continue;const g=parseFloat(getComputedStyle(e).fontSize);if(g<14)aus.push('Schrift unter 14 '+name(e))}
 return aus}'''

# Der Kern antwortet der Reihe nach. Kommt die Antwort auf diese Frage, ist alles davor erledigt
RUHE="""()=>new Promise(f=>{const k='ruhe'+Math.random(),h=e=>{if(e.data&&e.data.seite==='gesicht'&&e.data.daten.schluessel===k){window.__h.splice(window.__h.indexOf(h),1);f()}};window.__h.push(h);Bruecke.senden('gesicht','holen',{schluessel:k})})"""

class Seite:
    """Ein Fenster in einer Größe. Alle Klicks gehen an den Kern."""
    def __init__(s,g,kern):s.g=g;s.kern=kern
    async def steht(s,name,wer='#buehne'):await s.g.wait_for_function('n=>document.body.getAttribute("data-steht")===n',arg=name,timeout=180000)
    async def klick(s,text=None,nach=None,merk=None,css=None):
        """Klickt auf einen Knopf (Text oder data-merk). nach ist die Seite, die danach stehen soll."""
        e=s.g.locator(css) if css else s.g.locator(f'[data-merk="{merk}"]') if merk else s.g.locator('button',has_text=text)
        e=e.last;await s.einzeln()
        if nach:await s.g.evaluate('document.body.removeAttribute("data-steht")')
        await e.click(timeout=60000);s.zuletzt=time.time()
        if nach=='expedition':      # Kann niemand vorsteigen, fragt das Spiel vorher. Hier bleibt man trotzdem (FIX-14, Punkt 4)
            await s.g.wait_for_function('["expedition","frage"].includes(document.body.getAttribute("data-steht"))',timeout=180000)
            if await s.g.evaluate('document.body.getAttribute("data-steht")')=='frage':print('     Frage: '+(await s.text('#ueber')).replace('\n',' | '));await s.g.evaluate('document.body.removeAttribute("data-steht")');await s.g.locator('[data-merk="antwort0"]').click(timeout=60000)
        if nach:await s.steht(nach)
        else:await s.g.evaluate(RUHE);await s.g.wait_for_timeout(40)
    async def einzeln(s):
        """Zwei Klicks auf dieselbe Stelle in weniger als 0,3 s zählen als Doppelklick, der zweite gilt dann nicht (FIX-14). So schnell klickt hier keiner."""
        rest=.32-(time.time()-getattr(s,'zuletzt',0))
        if rest>0:await asyncio.sleep(rest)
        s.zuletzt=time.time()
    async def irgendwohin(s,css=None,merk=None):
        """Klickt und wartet, bis wieder eine Seite steht, egal welche."""
        await s.einzeln();await s.g.evaluate('document.body.removeAttribute("data-steht")');await s.g.locator(css or f'[data-merk="{merk}"]').first.click(timeout=60000);s.zuletzt=time.time();await s.g.wait_for_function('document.body.getAttribute("data-steht")',timeout=180000)
    async def waehle(s,karte):
        """Auf der Seite Ort und Zeit eine Gegend nehmen, über das Blatt mit allen Gegenden."""
        await s.klick(merk='gebiet_liste',nach='gegend')
        for r in await s.g.locator('.region').all():
            await r.click()
            if await s.g.locator(f'[data-merk="{karte}"]').count():break
        await s.klick(merk=karte,nach='ziel')
    async def berg(s,sekunden=240):
        """Steht auf der Seite die 3D-Ansicht, wartet er, bis sie fertig gezeichnet ist."""
        if not await s.g.evaluate('!!document.querySelector("#seite .berg3d")'):return
        await s.g.wait_for_function('document.body.getAttribute("data-berg")!==null&&!!window.Berg3D',timeout=sekunden*1000);await s.g.evaluate('window.Berg3D.ansicht.fertig(400)')
    async def malen(s,an):
        """Ohne Grafikkarte dauert jedes Bild vom Berg Sekunden. Zwischen den Fotos wird deshalb nicht gemalt."""
        await s.g.wait_for_function('!!window.Berg3D',timeout=60000);await s.g.evaluate('an=>{const R=Berg3D.ansicht.R;if(!R.__malt)R.__malt=R.render;R.render=an?R.__malt:()=>{}}',an)
    async def miss(s,css,nach):
        """Zeit vom Klick, bis die nächste Seite steht, in der Seite selbst gemessen (P324, 0,2 s)."""
        await s.berg();await s.g.evaluate(RUHE)      # das Betreten einer Gegend hat seine eigene Grenze
        ms=await s.g.evaluate("""([c,n])=>new Promise((f,r)=>{const b=[...document.querySelectorAll(c)].pop(),a=performance.now();setTimeout(()=>r(new Error('nach '+c+' kommt nicht '+n+', sondern '+document.body.getAttribute('data-steht'))),40000);document.body.removeAttribute('data-steht');const o=new MutationObserver(()=>{if(document.body.getAttribute('data-steht')===n){o.disconnect();document.body.offsetHeight;f(performance.now()-a)}});o.observe(document.body,{attributes:true});b.click()})""",[css,nach])
        zeiten.append((ms/1000,nach,css))
    async def koepfe(s):await s.g.wait_for_function('[...document.querySelectorAll(".gesicht:not(.wartet)")].every(e=>e.querySelector("img"))',timeout=120000)
    async def text(s,css):return (await s.g.locator(css).first.inner_text()).strip()
    async def pruefe(s,was):
        a=await s.g.evaluate(PRUEF);ok(not a,f'{was}, nichts abgeschnitten oder übereinander'+(''.join('\n       '+x for x in a[:12]) if a else ''))
    async def foto(s,name):
        await s.koepfe();await s.berg();await s.g.mouse.move(2,2);await s.g.evaluate('document.fonts.ready');await s.g.wait_for_timeout(80);await s.g.screenshot(path=f'{FOTOS}/{name}',type='jpeg',quality=88)

import probe_ablauf
probe_ablauf.RUHE=RUHE
from probe_ablauf import ABLAUF    # was geklickt wird, je Abschnitt eine Funktion

async def main():
    tmp=tempfile.mkdtemp()
    # derselbe Dateiserver wie im Fenster (spiel/kern/Daten/Dateiserver.cs), damit die Probe die Dateien auf dem gleichen Weg bekommt wie der Spieler
    sv=subprocess.Popen(['dotnet',DLL,'dateien','--repo',REPO],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True);ADRESSE=sv.stdout.readline().strip()
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path=CHROME,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--ignore-gpu-blocklist','--no-sandbox','--enable-webgl'])
        fremd=[]
        async def neu(kern,w,h_,punkte=.35):      # ohne Grafikkarte zeichnet die 3D-Ansicht grob, für Fotos punkte=0
            g=await b.new_page(viewport=dict(width=w,height=h_));fehler=[]
            g.on('pageerror',lambda e:fehler.append(str(e)));g.on('console',lambda m:fehler.append(m.text) if m.type=='error' else None)
            g.on('response',lambda r:fehler.append(f'{r.status} {r.url}') if r.status==404 else None)
            g.on('request',lambda r:fremd.append(r.url) if not r.url.startswith(('http://127.0.0.1','data:','blob:')) else None)
            await g.expose_function('__anKern',lambda n:kern.an(n))
            await g.add_init_script('window.__h=[];window.__vomKern=n=>window.__h.forEach(f=>f({data:n}));window.chrome=window.chrome||{};window.chrome.webview={postMessage:n=>window.__anKern(JSON.stringify(n)),addEventListener:(t,f)=>window.__h.push(f)};')
            kern.seiten=[g];await g.goto(ADRESSE+'spiel/oberflaeche/index.html'+(f'?bildpunkte={punkte}' if punkte else ''));s=Seite(g,kern);s.fehler=fehler;await s.steht('start');return s
        for name,f in ABLAUF:
            if (not any(n in name for n in NUR) if NUR else name.startswith(('touren_','abenteuer_','karriere_','wm_'))):continue      # die ganzen Touren laufen nur für sich, sonst wäre die Probe zu lang
            print('\n== '+name,flush=True);ordner=os.path.join(tmp,name);kern=Kern();await kern.start(ordner);a=time.time()
            try:await f(functools.partial(neu,kern),ok,ordner)
            except Exception as e:
                for g in kern.seiten[-1:]:
                    try:await g.screenshot(path=os.path.join(tempfile.gettempdir(),f'abbruch_{name}.jpg'),type='jpeg')      # so sieht man, wo er stand
                    except Exception:pass
                traceback.print_exc();ok(False,f"{name} bricht ab, {type(e).__name__}: {str(e)[:600]}")
            await kern.ende();print(f'     {time.time()-a:.1f} s')
            for g in list(b.contexts):await g.close()
        ok(not fremd,'nichts kommt aus dem Internet '+' '.join(fremd[:3]));await b.close()
    shutil.rmtree(tmp,ignore_errors=True)
    if zeiten:
        l=max(zeiten);ok(l[0]<.2,f'{len(zeiten)} Seitenwechsel gemessen, Mitte {sorted(zeiten)[len(zeiten)//2][0]*1000:.0f} ms, längster {l[0]*1000:.0f} ms, Grenze 200 ms, die drei langsamsten '+', '.join(f'{z[1]} nach {z[2]} {z[0]*1000:.0f}' for z in sorted(zeiten)[:-4:-1]))
    print(f'\n{"ALLES IN ORDNUNG" if not rot else str(len(rot))+" ROT"}');sys.exit(1 if rot else 0)
if __name__=='__main__':asyncio.run(main())
