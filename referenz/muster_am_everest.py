from playwright.sync_api import sync_playwright as P
import http.server,threading,functools,cv2,numpy as np
class H(http.server.SimpleHTTPRequestHandler):
    def log_message(s,*a):pass
S=http.server.ThreadingHTTPServer(('127.0.0.1',8792),functools.partial(H,directory='.'));threading.Thread(target=S.serve_forever,daemon=True).start()
V={'fern':([150,760,4200],[660,440,-300]),'nah':([520,600,1150],[735,400,-250])}
with P() as p:
    b=p.chromium.launch(args=['--use-gl=swiftshader','--enable-webgl','--ignore-gpu-blocklist','--enable-unsafe-swiftshader']);g=b.new_page(viewport=dict(width=1200,height=800));g.on('pageerror',lambda e:print(e));g.goto('http://127.0.0.1:8792/r2.html')
    for v in V:
        for t in('t_schwer.jpg','t_gefahr.jpg','t_code.png'):g.evaluate('([a,b,c])=>los(a,b,c)',[t,*V[v]]);g.screenshot(path=f'x_{t[:-4]}_{v}.png',timeout=120000)
S.shutdown()
def muster(im,c,k=1.):
    h,w=im.shape[:2];y,x=np.mgrid[:h,:w];la=np.round(c[...,2]/80).astype(int);ei=np.round(c[...,1]/80).astype(int);o=im.astype(float)
    M=np.zeros((h,w))
    for l,a in((1,26),(2,16),(3,9)):
        a=a*k;d=np.abs(((x+y)/1.414)%(a)-a/2);M=np.maximum(M,np.clip(1.5-d,0,1)*(la==l))
        a*=1.3;u,v=x%a-a/2,y%a-a/2;M=np.maximum(M,((v>-4)&(v<4)&(np.abs(u)<(4-v)/2)).astype(float)*(ei==l))
    M=cv2.GaussianBlur(M,(0,0),.5)[...,None]*.85;return (o*(1-M)+np.array([28,22,20.])*M).astype('u1')
for v in V:
    c=cv2.imread(f'x_t_code_{v}.png');cv2.imwrite(f'y_{v}.png',muster(cv2.imread(f'x_t_schwer_{v}.png'),c))
from PIL import Image,ImageDraw,ImageFont
F=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf',32) if __import__('os').path.exists('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf') else ImageFont.truetype([x for x in __import__('glob').glob('/usr/share/fonts/**/*Bold*.ttf',recursive=True) if 'LiberationSans-Bold.' in x][0],32)
o=Image.new('RGB',(2410,1610),'white')
for i,(n,t) in enumerate((('y_fern','Von weitem, Farbe und Muster'),('x_t_gefahr_fern','Von weitem, auf Gefahr umgeschaltet'),('y_nah','Nah dran, Farbe und Muster'),('x_t_gefahr_nah','Nah dran, auf Gefahr umgeschaltet'))):
    im=Image.open(n+'.png').convert('RGB');d=ImageDraw.Draw(im);d.rectangle((0,0,d.textlength(t,F)+36,56),fill='white');d.text((18,9),t,'black',F);o.paste(im,(i%2*1210,i//2*810))
o.save('Everest_Farbe_und_Muster_v1.png')
