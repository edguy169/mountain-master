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
def holzschnitt(p,S=1024,per=9.0,lo=.30,hi=.70,seed=0,ton=1):
    h,al=lies(p,S);t=kurve(h,al)**.8;t=t*ton;t=g(t,1.6);y,x=np.mgrid[:S,:S];tief=g(t,14)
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
def blatt(p,farbe,S=1024,per=9.5,seed=0,ton=1):
    """Zwei Farben: Tinte und eine Farbe im Hintergrund. Ein dünner Rand hält helle Gesichter vom Grund weg"""
    b,al=holzschnitt(p,S,per,seed=seed,ton=ton);A=g((al>.5).astype(float),1.5);rand=np.clip(g((al>.5).astype(float),4)*1.0-.0,0,1);kante=(A>.5)&(rand<.86);b=np.where(kante,np.minimum(b,.0),b)
    hg=np.array(FARBE[farbe],float)*(1+(korn(S,3,seed+5)-.5)*.10+(korn(S,40,seed+6)-.5)*.10)[...,None];fig=TIN+(PAP-TIN)*b[...,None];x=hg*(1-A[...,None])+fig*A[...,None]
    return Image.fromarray(np.clip(x,0,255).astype('uint8'))
def liesfarb(p,S=1024):
    a=np.asarray(Image.open(p).convert('RGBA').resize((S,S),Image.LANCZOS)).astype(float)/255;rgb,al=a[...,:3],a[...,3];L=rgb@np.array([.3,.59,.11]);lo,hi=np.percentile(L[al>.5],[1.5,98.5]);return np.clip((rgb-lo)/(hi-lo),0,1),al
def verlauf(S,o,u):t=np.linspace(0,1,S)[:,None,None];return np.broadcast_to(np.array(o,float)/255*(1-t)+np.array(u,float)/255*t,(S,S,3)).copy()
def mische(rgb,al,hg,rand=0):
    A=g(al,1.0)[...,None];return hg*(1-A)+rgb*A
def saett(x,f):l=(x@np.array([.3,.59,.11]))[...,None];return np.clip(l+(x-l)*f,0,1)
def cmyk(x,per,versatz=0,hart=6,papier=(.96,.94,.88),seed=0,stark=.95):
    """echter Vierfarbdruck: jede Farbe hat ihr eigenes Punktraster, leicht verrutscht"""
    S=x.shape[0];K=1-x.max(-1);K=np.clip((K-.25)/.75,0,1)**1.1;C=[np.clip(1-x[...,i]-K*.75,0,1) for i in range(3)]+[K];W=[15,75,0,45];T=np.array([[0,.62,.86],[.86,.10,.48],[.98,.86,.05],[.10,.09,.09]]);y0,x0=np.mgrid[:S,:S];o=np.ones((S,S,3))*np.array(papier)
    for i,(c,w,t) in enumerate(zip(C,W,T)):
        dx,dy=[(1,0),(-.6,.8),(.3,-1),(0,0)][i];c=np.roll(np.roll(c,int(dx*versatz),1),int(dy*versatz),0);a=np.radians(w);u=(x0*np.cos(a)+y0*np.sin(a))*2*np.pi/per;v=(-x0*np.sin(a)+y0*np.cos(a))*2*np.pi/per;m=(np.sin(u)+np.sin(v))/4+.5;d=g(np.clip((g(c,1.2)*1.06-m)*hart+.5,0,1),.6)[...,None]*stark;o=o*(1-d+d*t)
    return o
def zeit(p,jahr,S=1024,seed=0,farbe='blau',ton=1):
    if jahr<1970:return blatt(p,farbe,seed=seed,ton=ton)
    x,al=liesfarb(p,S);x=x*(.5+.5*ton);L=x@np.array([.3,.59,.11])
    if jahr<1980:   # Plakat: wenige flache Farben, grobe Punkte in den Schatten
        pal=np.array([[46,26,20],[126,50,26],[206,98,38],[232,170,84],[243,223,178]])/255;t=g(L**.72,2.2)+(korn(S,3,seed)-.5)*.05;y0,x0=np.mgrid[:S,:S];a=np.pi/4;per=13;m=(np.sin((x0+y0)*.7071*2*np.pi/per)+np.sin((y0-x0)*.7071*2*np.pi/per))/4
        q=np.clip(t*4.6-.25+m*.75,0,4);f=pal[np.round(q).astype(int)];y,xx=np.mgrid[:S,:S];hg=np.where((((np.arctan2(y-S*.55,xx-S*.5)/np.pi*12)%2)<1)[...,None],np.array([214,120,44])/255,np.array([226,146,62])/255)
        o=mische(f,al,hg);A=g((al>.5).astype(float),3);k=(al>.5)&(A<.86);o[k]=pal[0]
    elif jahr<1990:
        hg=verlauf(S,(58,120,190),(238,150,150));o=cmyk(saett(mische(x**.80,al,hg),1.45),11,5,6,seed=seed)
    elif jahr<2000:   # Kletterheft: harte Fotokopie, zwei Farben leicht verrutscht
        t=g(L**.72,1.3);ko=(korn(S,2,seed)-.5)*.42+(korn(S,5,seed+1)-.5)*.16+(korn(S,60,seed+2)-.5)*.10;sw=g(np.clip((t+ko-.40)*9+.5,0,1),.7);f2=g(np.clip((np.roll(np.roll(t,14,1),9,0)+ko*.6-.70)*6+.5,0,1),1.0);A=g(al,1.0);A2=np.roll(np.roll(A,14,1),9,0);A2[:9]=0;A2[:,:14]=A[:,:14]
        pap=np.array([236,232,220])/255;lila=np.array([104,74,150])/255;tk=np.array([60,168,158])/255;ti=np.array([28,24,34])/255
        hg=np.ones((S,S,3))*tk;st=((korn(S,2,seed+7)+korn(S,24,seed+8)*.5)>1.16)[...,None];hg=np.where(st,pap*.6+tk*.4,hg);o=hg*(1-A2[...,None])+(lila*(1-f2[...,None])+pap*f2[...,None])*A2[...,None];m=(A*(1-sw))[...,None];o=o*(1-m)+ti*m
    elif jahr<2010:   # klare flache Flächen ohne Raster
        t=g(L**.70,3.2);t=g(t,3.2)*.55+t*.45;pal=np.array([[24,40,58],[46,86,116],[120,158,178],[198,214,220],[246,246,242]])/255;gr=[.20,.40,.60,.80];q=sum(g((t>k).astype(float),1.1) for k in gr);u=np.clip(np.floor(q),0,3).astype(int);r_=(q-u)[...,None];f=pal[u]*(1-r_)+pal[u+1]*r_
        y,xx=np.mgrid[:S,:S];hg=np.ones((S,S,3))*np.array([214,178,74])/255;hg[(y+xx*.35)>S*.78]=np.array([196,156,56])/255;o=mische(f,al,hg)
    else:   # heute: zwei Farben wie bei Outdoor-Marken
        t=np.clip(g(L**.75,1.5)+(korn(S,2,seed)-.5)*.16,0,1);du,he=np.array([22,44,58])/255,np.array([240,236,226])/255;t3=np.clip((t-.06)/.86,0,1)[...,None];f=du*(1-t3)+he*t3;hg=np.ones((S,S,3))*np.array([226,98,62])/255*(1+(korn(S,2,seed+2)-.5)[...,None]*.08);o=mische(f,al,hg)
    return Image.fromarray((np.clip(o,0,1)*255).astype('uint8'))
if __name__=='__main__':
    import sys
    N=sys.argv[1:];G=Image.new('RGB',(1560,520*len(N)+130))
    for r,n in enumerate(N):
        for c,b in enumerate(satz(n+'.png',None)):
            G.paste(b.resize((510,510),Image.LANCZOS),(c*520+5,r*520+5))
            for k,s in enumerate((104,52,36)):G.paste(b.resize((s,s),Image.LANCZOS),(c*520+10+r*250+[0,112,172][k],520*len(N)+10))
    G.save('/tmp/d.png')
