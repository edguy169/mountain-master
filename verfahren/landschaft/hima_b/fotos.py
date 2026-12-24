"""Bilder einer Karte aus der gemeinsamen Ansicht: python3 fotos.py SCHLUESSEL ZIELORDNER BILDER.json
BILDER: Liste aus name und js (Befehle der Ansicht, window.MM). Die Ansicht sucht Karten nach der Nummer, zwei Karten haben die 38.
Deshalb läuft hier ein eigener kleiner Server, dessen Liste nur diese eine Karte nennt."""
import sys,os,json,asyncio,threading,http.server
from playwright.async_api import async_playwright
H=os.path.dirname(os.path.abspath(__file__));R=os.path.join(H,'..','..','..')
K=json.load(open(os.path.join(H,'..','..','konfig','massiv_%02d.json'%int(sys.argv[1]))));I=[e for e in json.load(open(R+'/massive/index.json')) if e['ordner']==K['ordner']]
class S(http.server.SimpleHTTPRequestHandler):
    def do_GET(s):
        if s.path.split('?')[0]=='/massive/index.json':
            b=json.dumps(I).encode();s.send_response(200);s.send_header('Content-Length',str(len(b)));s.end_headers();s.wfile.write(b)
        else:super().do_GET()
    def translate_path(s,p):p=p.split('?')[0].split('#')[0];return os.path.join(R,p.lstrip('/')) if p.startswith('/massive/') else os.path.join(R,'ansicht',p.lstrip('/'))
    def log_message(s,*a):pass
async def main():
    os.makedirs(sys.argv[2],exist_ok=True)
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path='/usr/bin/google-chrome',headless=True,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader','--ignore-gpu-blocklist','--no-sandbox','--disable-dev-shm-usage','--enable-webgl'])
        pg=await b.new_page(viewport=dict(width=1400,height=860));log=[];pg.on('console',lambda m:log.append(m.text) if m.type in('error','warning') else None);pg.on('pageerror',lambda e:log.append('FEHLER '+str(e)))
        await pg.goto('http://127.0.0.1:8871/index.html?foto=1&massiv=%d'%K['nr']);await pg.wait_for_function('window.MM&&MM.S.bereit',timeout=300000)
        for B in json.load(open(sys.argv[3])):
            await pg.evaluate('document.getElementById("wand").style.display="none"');await pg.evaluate(B['js']);r=await pg.evaluate('MM.bild()');await pg.screenshot(path=os.path.join(sys.argv[2],B['name']+'.jpg'),type='jpeg',quality=85);print(B['name'],r,log[:5],flush=True);log.clear()
        await b.close()
s=http.server.ThreadingHTTPServer(('127.0.0.1',8871),S);threading.Thread(target=s.serve_forever,daemon=True).start();asyncio.run(main())
