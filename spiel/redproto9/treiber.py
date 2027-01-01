"""Prüfer 9: hält das Spiel offen und nimmt Befehle an (POST auf 127.0.0.1:8931, Python-Zeilen mit await).
Start: python3 spiel/redproto9/treiber.py [--saat N]   Voraussetzung wie bei probe_oberflaeche.py."""
import sys,os,json,asyncio,subprocess,tempfile,io,traceback,contextlib,time
HIER=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,os.path.dirname(HIER))
import probe_oberflaeche as P
from playwright.async_api import async_playwright
BILDER=os.environ.get('R9_BILDER','/tmp/r9/bilder');os.makedirs(BILDER,exist_ok=True)
G={'P':P,'os':os,'json':json,'asyncio':asyncio,'time':time,'BILDER':BILDER}
async def main():
    sv=subprocess.Popen(['dotnet',P.DLL,'dateien','--repo',P.REPO],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True);ADR=sv.stdout.readline().strip()
    p=await async_playwright().start()
    b=await p.chromium.launch(executable_path=P.CHROME,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--ignore-gpu-blocklist','--no-sandbox','--enable-webgl'])
    async def neu(w=1600,h=900,ordner=None,saat=None,zoom=1,punkte=.35):
        kern=P.Kern()
        if saat is not None:P.SAAT=str(saat)
        ordner=ordner or tempfile.mkdtemp(prefix='r9_');await kern.start(ordner)
        g=await b.new_page(viewport=dict(width=round(w/zoom),height=round(h/zoom)),device_scale_factor=zoom);fehler=[]
        g.on('pageerror',lambda e:fehler.append(str(e)));g.on('console',lambda m:fehler.append(m.text) if m.type=='error' else None)
        g.on('response',lambda r:fehler.append(f'{r.status} {r.url}') if r.status==404 else None)
        await g.expose_function('__anKern',lambda n:(G.get('LOG') is not None and G['LOG'].append(json.loads(n)),kern.an(n))[-1])
        await g.add_init_script('window.__h=[];window.__vomKern=n=>window.__h.forEach(f=>f({data:n}));window.chrome=window.chrome||{};window.chrome.webview={postMessage:n=>window.__anKern(JSON.stringify(n)),addEventListener:(t,f)=>window.__h.push(f)};')
        kern.seiten=[g];await g.goto(ADR+'spiel/oberflaeche/index.html'+(f'?bildpunkte={punkte}' if punkte else ''))
        s=P.Seite(g,kern);s.fehler=fehler;s.ordner=ordner;await s.steht('start');return s
    async def foto(s,name,berg=True):
        try:await s.koepfe()
        except Exception as e:print('Gesichter fehlen:',str(e)[:80])
        if berg:await s.berg()
        await s.g.mouse.move(2,2);await s.g.wait_for_timeout(150);f=f'{BILDER}/{name}.jpg';await s.g.screenshot(path=f,type='jpeg',quality=80);print('Bild',f,'Seite',await s.g.evaluate('document.body.getAttribute("data-steht")'))
    async def knoepfe(s):
        for z in await s.g.evaluate('''()=>{const w=document.getElementById('ueber').hidden?document.body:document.getElementById('ueber');return [...w.querySelectorAll('button,[data-merk],input,select')].filter(e=>e.getBoundingClientRect().width>0&&getComputedStyle(e).visibility!=='hidden').map(e=>(e.getAttribute('data-merk')||'-')+' | '+(e.disabled||e.classList.contains('aus')?'GRAU ':'')+(e.textContent||e.value||e.getAttribute('aria-label')||'').trim().replace(/\\s+/g,' ').slice(0,90))}'''):print(z)
    async def text(s):print(await s.g.evaluate('()=>(document.getElementById("ueber").hidden?document.getElementById("buehne"):document.getElementById("ueber")).innerText'))
    async def k(s,merk=None,text=None,css=None,n=0):
        e=s.g.locator(css) if css else s.g.locator(f'[data-merk="{merk}"]') if merk else s.g.locator('button:visible',has_text=text)
        await e.nth(n).click(timeout=8000);await s.g.wait_for_timeout(120)
        try:await s.g.wait_for_function('document.body.getAttribute("data-steht")',timeout=120000);await s.g.evaluate(P.RUHE)
        except Exception as ex:print('steht nicht',str(ex)[:100])
        await s.g.wait_for_timeout(80)
        G['KLICKS']+=1
    G.update(neu=neu,foto=foto,knoepfe=knoepfe,text=text,k=k,KLICKS=0,LOG=None)
    async def bedient(r,w):
        kopf=await r.readuntil(b'\r\n\r\n');n=int([z for z in kopf.decode().split('\r\n') if z.lower().startswith('content-length')][0].split(':')[1]);code=(await r.readexactly(n)).decode()
        aus=io.StringIO()
        with contextlib.redirect_stdout(aus):
            try:
                exec('async def __f():\n'+''.join('    '+z+'\n' for z in code.split('\n'))+'    G.update({k:v for k,v in locals().items()})',dict(G,G=G),l:={})
                await asyncio.wait_for(l['__f'](),1100)
            except Exception:print(traceback.format_exc()[-1500:])
        a=aus.getvalue().encode();w.write(b'HTTP/1.1 200 OK\r\nContent-Length: %d\r\nConnection: close\r\n\r\n'%len(a)+a);await w.drain();w.close()
    async with await asyncio.start_server(bedient,'127.0.0.1',8931) as srv:
        print('bereit',flush=True);await srv.serve_forever()
asyncio.run(main())
