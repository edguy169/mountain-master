"""Aus dem belichteten Kopf wird ein Druck"""
import numpy as np
from PIL import Image
from scipy.ndimage import gaussian_filter as g,zoom
def lies(p,S=1024,grund=.80,ecke=0):
    a=np.asarray(Image.open(p).convert('RGBA').resize((S,S),Image.LANCZOS)).astype(float)/255;h,al=a[...,0],a[...,3];return h,al
def kurve(h,al,lo=2,hi=98):
    m=al>.5;a,b=np.percentile(h[m],[lo,hi]);return np.clip((h-a)/(b-a),0,1)
def korn(S,f,seed=0):
    r=np.random.default_rng(seed).random((S//f+2,S//f+2));return g(zoom(r,f,order=1)[:S,:S],f*.4)
PAP=np.array([224,215,195.]);TIN=np.array([35,33,28.])
def faerbe(x,pap=PAP,tin=TIN):return Image.fromarray(np.clip(tin+(pap-tin)*x[...,None],0,255).astype('uint8'))
def holzschnitt(p,S=1024,per=9.0,lo=.30,hi=.70,seed=0):
    h,al=lies(p,S);t=kurve(h,al)**.8;t=g(t,1.6);y,x=np.mgrid[:S,:S];tief=g(t,14)
    ph=(y*np.cos(.35)+x*np.sin(.35)+tief*70+g(korn(S,64,seed),6)*26)*2*np.pi/per
    w=.5+.5*np.sin(ph);s=np.clip((t-lo)/(hi-lo),0,1);d=s-w*.96-.02;d=np.where(t<lo,-1,np.where(t>hi,1,d))
    d=d+(korn(S,3,seed+1)-.5)*.22;b=g((d>0).astype(float),.9);b=np.clip((b-.5)*5+.5,0,1);return b,al
def raster(p,S=1024,per=8.0,seed=0):
    h,al=lies(p,S);t=kurve(h,al)**.75;t=g(t,1.2);y,x=np.mgrid[:S,:S];a=np.pi/4;u=(x*np.cos(a)+y*np.sin(a))*2*np.pi/per;v=(-x*np.sin(a)+y*np.cos(a))*2*np.pi/per
    m=(np.sin(u)+np.sin(v))/4+.5;b=np.clip((t+(korn(S,2,seed)-.5)*.16-m*.86-.05)*7+.5,0,1);return g(b,.7),al
def foto(p,S=1024,seed=0):
    h,al=lies(p,S);t=kurve(h,al)**.8;t=g(t,2.0)*.86+.06;t=t+(korn(S,2,seed)-.5)*.22+(korn(S,5,seed+3)-.5)*.10;return np.clip(t,0,1),al
def satz(n,raus):
    L=[]
    for f,gr in((holzschnitt,1.0),(raster,.62),(foto,.50)):
        b,al=f(n);hg=np.full_like(b,gr)
        if f is not holzschnitt:hg=np.clip(gr+(korn(1024,3,9)-.5)*.2+np.linspace(.12,-.12,1024)[:,None],0,1)
        if f is raster:
            y,x=np.mgrid[:1024,:1024];a=np.pi/4;u=(x*np.cos(a)+y*np.sin(a))*2*np.pi/8;v=(-x*np.sin(a)+y*np.cos(a))*2*np.pi/8;hg=g(np.clip((hg-((np.sin(u)+np.sin(v))/4+.5)*.86-.05)*7+.5,0,1),.7)
        L.append(faerbe(hg*(1-al)+b*al))
    return L
FARBE=dict(blau=(111,133,142),ocker=(196,150,84),rost=(176,102,76),moos=(132,140,104),sand=(205,192,163))
def blatt(p,farbe,S=1024,per=9.5,seed=0):
    """Zwei Farben: Tinte und eine Farbe im Hintergrund. Ein dünner Rand hält helle Gesichter vom Grund weg"""
    b,al=holzschnitt(p,S,per,seed=seed);A=g((al>.5).astype(float),1.5);rand=np.clip(g((al>.5).astype(float),4)*1.0-.0,0,1);kante=(A>.5)&(rand<.86);b=np.where(kante,np.minimum(b,.0),b)
    hg=np.array(FARBE[farbe],float)*(1+(korn(S,3,seed+5)-.5)*.10+(korn(S,40,seed+6)-.5)*.10)[...,None];fig=TIN+(PAP-TIN)*b[...,None];x=hg*(1-A[...,None])+fig*A[...,None]
    return Image.fromarray(np.clip(x,0,255).astype('uint8'))
if __name__=='__main__':
    import sys
    N=sys.argv[1:];G=Image.new('RGB',(1560,520*len(N)+130))
    for r,n in enumerate(N):
        for c,b in enumerate(satz(n+'.png',None)):
            G.paste(b.resize((510,510),Image.LANCZOS),(c*520+5,r*520+5))
            for k,s in enumerate((104,52,36)):G.paste(b.resize((s,s),Image.LANCZOS),(c*520+10+r*250+[0,112,172][k],520*len(N)+10))
    G.save('/tmp/d.png')
