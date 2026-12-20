"""Kontaktbogen: 30 Gesichter je Gruppe, ohne Bart und Mütze, Jahr 1975"""
import sys,threading,http.server,io,time
from playwright.sync_api import sync_playwright
from PIL import Image,ImageDraw
class Q(http.server.SimpleHTTPRequestHandler):
    def __init__(s,*a,**k):super().__init__(*a,directory='/home/claude/kopf_js/live',**k)
    def log_message(s,*a):pass
sv=http.server.ThreadingHTTPServer(('127.0.0.1',8797),Q);threading.Thread(target=sv.serve_forever,daemon=True).start()
G=[(int(x[0]),int(x[1])) for x in sys.argv[1].split(',')]  # typ,frau
with sync_playwright() as p:
    b=p.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader','--ignore-gpu-blocklist']);g=b.new_page(viewport={'width':1600,'height':964});g.on('pageerror',lambda e:print(e))
    g.goto('http://127.0.0.1:8797/index.html');g.wait_for_function('document.querySelector("#zeit").innerHTML',timeout=90000)
    for ty,fr in G:
        B=Image.new('RGB',(6*230,5*250),'#1d2327');d=ImageDraw.Draw(B);t0=time.time()
        for k in range(30):
            g.evaluate('([ty,fr,k])=>{Object.assign(Z,{frau:fr,typ:ty,ges:k,haar:0,farbe:1,bart:0,brille:0,kopf:0,jahr:1975});mal([3,9])}',[ty,fr,k])
            B.paste(Image.open(io.BytesIO(g.locator('#bild').screenshot())).convert('RGB').resize((220,220)),((k%6)*230+5,(k//6)*250+5));d.text(((k%6)*230+8,(k//6)*250+228),str(k),fill='white')
        B.save(f'/home/claude/werk/gesichter/b_{ty}{fr}.jpg',quality=82);print(ty,fr,round(time.time()-t0,1),flush=True)
