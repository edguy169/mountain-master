"""Köpfe für die Entwürfe mit dem Zeichner aus dem Spiel. Aufruf: python3 wm_koepfe.py "Norman Dyer=moos" (moos, ocker, rost oder grau, der Grund zeigt den Zustand, Merkliste 56)"""
import os
R=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))+'/'
import json,subprocess,base64,sys,time,io
from playwright.sync_api import sync_playwright
from PIL import Image
K=json.load(open(__file__.replace('.py','.json')));W=dict(a.split('=') for a in sys.argv[1:])
srv=subprocess.Popen([sys.executable,'-m','http.server','8377','--bind','127.0.0.1','--directory',''+R+'spiel/oberflaeche'],stdout=subprocess.DEVNULL,stderr=subprocess.DEVNULL);time.sleep(1)
try:
  with sync_playwright() as p:
    b=p.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader','--no-sandbox']);s=b.new_page();s.on('pageerror',lambda e:print('FEHLER',e));s.goto('http://127.0.0.1:8377/gesicht/licht.js')
    s.goto('http://127.0.0.1:8377/stil.css')
    for n,f in W.items():
        q=next(k for k in K if k.startswith(n));t=time.time()
        u=s.evaluate("""async([g,f])=>{const K=await import('/gesicht/kopf.js'),L=await import('/gesicht/licht.js');L.FARBE.grau=[126,128,126];await K.lade('/gesicht/kopf.bin.gz');const b=L.zeichne(K.baue(g.angaben),{sonne:6,himmel:18,ton:g.ton,farbe:f});const c=document.createElement('canvas');c.width=c.height=512;c.getContext('2d').drawImage(b,40,0,984,984,0,0,512,512);return c.toDataURL('image/png')}""",[K[q],f])
        im=Image.open(io.BytesIO(base64.b64decode(u.split(',')[1]))).convert('RGB');z=''+R+'oberflaeche/bild/p_'+n.split()[-1].lower().replace('ü','ue').replace('ä','ae').replace('ö','oe')+'.webp';im.save(z,quality=90);print(q,round(time.time()-t,1),z.split('/')[-1],flush=True)
finally:srv.terminate()
