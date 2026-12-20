import sys,threading,http.server,io,json
from playwright.sync_api import sync_playwright
from PIL import Image
class Q(http.server.SimpleHTTPRequestHandler):
    def __init__(s,*a,**k):super().__init__(*a,directory='/home/claude/kopf_js/live',**k)
    def log_message(s,*a):pass
sv=http.server.ThreadingHTTPServer(('127.0.0.1',8796),Q);threading.Thread(target=sv.serve_forever,daemon=True).start()
L=json.loads(sys.argv[1]);J=[int(x) for x in sys.argv[2].split(',')];B=Image.new('RGB',(340*len(J),340*len(L)))
with sync_playwright() as p:
    b=p.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader','--ignore-gpu-blocklist']);g=b.new_page(viewport={'width':1600,'height':964});g.on('pageerror',lambda e:print(e))
    g.goto('http://127.0.0.1:8796/index.html');g.wait_for_function('document.querySelector("#zeit").innerHTML',timeout=60000)
    for i,q in enumerate(L):
        for k,j in enumerate(J):
            x=g.evaluate('([q,j])=>{Object.assign(Z,{frau:0,typ:0,ges:0,haar:0,farbe:1,bart:0,brille:0,kopf:0},q,{jahr:1943+j});mal([3,9]);return grenz.map(x=>x.toFixed(2)).join(" ")}',[q,j]);print(i,j,x);B.paste(Image.open(io.BytesIO(g.locator('#bild').screenshot())).convert('RGB').resize((338,338)),(k*340,i*340))
B.save(sys.argv[3])
