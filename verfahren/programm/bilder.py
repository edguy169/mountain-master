"""Bilder einer gebauten Karte aus den gespeicherten Daten:
  python3 bilder.py KARTE uebersicht aus.jpg
  python3 bilder.py KARTE wand aus.jpg "BERG" GRAD [ENTFERNUNG] [BREITE]      Wand von vorn in Feldfarben. GRAD ist die Himmelsrichtung, in die die Wand schaut (0 Nordwand), Entfernung und Breite in Metern
  python3 bilder.py KARTE berg aus.jpg "BERG" GRAD [ENTFERNUNG] [BREITE]      dasselbe als Landschaft mit Boden und Routen
  python3 bilder.py KARTE 3d|vorn aus.jpg zielx ziely zielz blick_grad entfernung breite_m [hoehe_ueber]      frei (Meter im Gitter)"""
import sys,os,ctypes,subprocess,numpy as np,cv2
from scipy.spatial import cKDTree
from PIL import Image,ImageDraw,ImageFont
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
import pruefen_karte
PR,K_=pruefen_karte.starten(sys.argv[1]);Daten=PR.Daten;NR=K_['nr']
WERT=np.array([[190,190,190],[60,170,60],[70,200,90],[160,215,60],[230,220,40],[250,170,40],[245,110,40],[225,60,50],[160,30,60],[90,20,70],[30,0,20]],'f4')
BODEN={0:(128,118,108),1:(170,160,145),2:(105,140,70),3:(60,95,55),4:(246,248,252),5:(205,225,238),6:(160,148,125),7:(80,125,165),8:(165,155,140),9:(214,170,120)}
ROUTE=[(230,40,40),(20,90,220),(250,150,0),(150,40,190),(0,140,130),(230,60,150),(120,80,20),(40,40,40)]
def schrift(g,fett=True):
    for p in ('/usr/share/fonts/truetype/dejavu/DejaVuSans%s.ttf'%('-Bold' if fett else ''),):
        if os.path.exists(p):return ImageFont.truetype(p,g)
    import matplotlib;return ImageFont.truetype(os.path.join(matplotlib.get_data_path(),'fonts/ttf/DejaVuSans%s.ttf'%('-Bold' if fett else '')),g)
def text(d,xy,t,g=15,f=(20,20,20),fett=True):d.text(xy,t,font=schrift(g,fett),fill=f,stroke_width=2,stroke_fill=(255,255,255))
def echte(D):return [r for r in D.routen if r.get('felder') and not (r.get('gleich_wie') or r.get('folgt'))]
def farbe(D):
    F=D.F;c=np.full((D.n+1,3),200,'f4')
    for k,v in BODEN.items():c[:-1][F['boden']==k]=v
    return c
def uebersicht(nr,aus,breite=1800):
    D=Daten(nr);R=D.kopf['raster'];res=R['res'];bw,bh=R['nx']*res,R['ny']*res;st=max(0,len(D.kopf['pyramide']['stufen'])-3);Z,Fd,r_,_=D.fenster(st,0,0,bw,bh);g=D.gebiet()
    g=cv2.resize(g.astype('u1'),(Z.shape[1],Z.shape[0]),interpolation=cv2.INTER_NEAREST)>0 if g is not None else np.ones(Z.shape,bool);g&=np.isfinite(Z)&(Z>D.kopf["pyramide"]["z0"]+1 if D.gebiet() is None else True)
    gy,gx=np.gradient(np.where(g,Z,0),r_);n=1/np.sqrt(1+gx*gx+gy*gy);s=np.clip((gx*.5+gy*.5+.75)*n,0,1.15);c=farbe(D);id_=np.where(Fd<D.n,Fd,D.n).astype(np.int64);a=c[id_]
    if (Fd>=D.n).any():a[(Fd>=D.n)]=BODEN[0]
    a=(a*(.35+.75*s[...,None])).clip(0,255);a[~g]=250;ii,jj=np.nonzero(g);i0,i1,j0,j1=max(0,ii.min()-15),ii.max()+15,max(0,jj.min()-15),jj.max()+15;f=breite/(j1-j0);a=a[i0:i1,j0:j1].astype('u1');a=cv2.resize(a,None,fx=f,fy=f,interpolation=cv2.INTER_AREA if f<1 else cv2.INTER_CUBIC)
    P=lambda x,y:((x/r_-j0)*f,(y/r_-i0)*f);im=Image.fromarray(a);d=ImageDraw.Draw(im)
    for r in echte(D):d.line([P(p[0],p[1]) for p in r['linie']],fill=(215,30,30),width=3)
    belegt=[]
    def frei(k):return not any(k[0]<b[2] and b[0]<k[2] and k[1]<b[3] and b[1]<k[3] for b in belegt)
    hg={q['name'] for q in K_['gipfel']};ziele=[(o,0) for o in D.orte if o['art']=='gipfel' and o['name'] in hg]+[(o,1) for o in sorted(D.orte,key=lambda o:-(o.get('z') or 0)) if o['art']=='huette']+[(o,2) for o in sorted(D.orte,key=lambda o:-(o.get('z') or 0)) if o['art']=='gipfel' and o['name'] not in hg]
    for o,h in ziele:
        x,y=P(o['x'],o['y']);g_=22 if not h else 13;t=o['name']+('' if h else ' %s m'%('{:,}'.format(round(o['z'])).replace(',','.')));w=d.textlength(t,font=schrift(g_));q=None
        for dx,dy in ((9,-g_/2),(-w-9,-g_/2),(-w/2,-g_-9),(-w/2,8)):
            k=(x+dx,y+dy,x+dx+w,y+dy+g_+3)
            if frei(k) and k[0]>2 and k[2]<im.width-2 and k[1]>2 and k[3]<im.height-2:q=k;break
        if h and q is None:continue
        q=q or (x+9,y-g_/2,x+9+w,y+g_/2)
        if h==2:d.polygon([(x,y-5),(x-4,y+3),(x+4,y+3)],fill=(60,60,60),outline=(255,255,255))
        elif h:d.rectangle((x-4,y-4,x+4,y+4),fill=(30,60,160),outline=(255,255,255))
        else:d.polygon([(x,y-9),(x-8,y+6),(x+8,y+6)],fill=(0,0,0),outline=(255,255,255))
        belegt.append(q);belegt.append((x-8,y-8,x+8,y+8));text(d,(q[0],q[1]),t,g_,(20,40,120) if h==1 else (0,0,0),h!=2)
    km=5000/r_*f;d.rectangle((20,im.height-24,20+km,im.height-18),fill=(0,0,0));text(d,(24,im.height-48),'5 km',16);text(d,(20,14),D.kopf['name'],28);text(d,(20,50),'rot: Routen, Dreieck: Gipfel, blau: Hütte. Norden ist oben',15,fett=False);im.save(aus,quality=88);print(aus,im.size)
def blick(nr,art,aus,zx,zy,zz,grad,weit,breite,hoch=None,W=1600,HB=1100):
    D=Daten(nr);st=len(D.kopf['pyramide']['stufen'])-1;b=np.radians(grad);v=np.array([np.sin(b),-np.cos(b)]);hoch=(0 if art=='vorn' else .25*weit) if hoch is None else hoch
    o=np.array([zx-v[0]*weit,zy-v[1]*weit,zz+hoch]);z=np.array([zx,zy,zz],'f8');m=z-o;ent=np.linalg.norm(m);m/=ent;re=np.array([-v[1],v[0],0.]);up=np.cross(re,m);up*=np.sign(up[2]);fern=ent+breite*(1. if art=='vorn' else 5)
    ra=max(breite*1.0,1500);x0,x1=min(o[0],zx)-ra,max(o[0],zx)+ra;y0,y1=min(o[1],zy)-ra,max(o[1],zy)+ra
    if art!='vorn':x0,x1,y0,y1=min(x0,zx+v[0]*fern*.7-ra),max(x1,zx+v[0]*fern*.7+ra),min(y0,zy+v[1]*fern*.7-ra),max(y1,zy+v[1]*fern*.7+ra)
    else:x0,x1,y0,y1=zx-ra*1.3,zx+ra*1.3,zy-ra*1.3,zy+ra*1.3
    R=D.kopf['raster'];x0,y0=max(0,x0),max(0,y0);x1,y1=min(R['nx']*R['res'],x1),min(R['ny']*R['res'],y1);Z,Fd,res,(i0,j0)=D.fenster(st,x0,y0,x1,y1);Z=np.where(np.isfinite(Z)&(Z>0),Z,-500).astype('f4')
    if art=='vorn':      # steht der Betrachter in einem Berg davor oder verdeckt der die Wand, hebt er sich, sonst wird das Bild leer und grau
        for _ in range(int(weit*1.2/50)):
            t=np.linspace(max(20,ent-ra*1.3),ent*.8,60);p_=o+m*t[:,None];i_=((p_[:,1])/res-i0).astype(int);j_=((p_[:,0])/res-j0).astype(int);g_=(i_>=0)&(j_>=0)&(i_<Z.shape[0])&(j_<Z.shape[1])
            if not (Z[i_[g_],j_[g_]]>p_[g_,2]-20).any():break
            o[2]+=50;m=z-o;ent=np.linalg.norm(m);m/=ent;up=np.cross(re,m);up*=np.sign(up[2]);fern=ent+breite
    so='/tmp/strahl.so'
    if not os.path.exists(so):subprocess.check_call(['gcc','-O3','-march=native','-ffast-math','-fno-finite-math-only','-fopenmp','-shared','-fPIC',os.path.join(H,'strahl.c'),'-o',so,'-lm'])
    L=ctypes.CDLL(so);off=np.array([j0*res,i0*res,0.]);A=np.zeros((HB,W,4),'f4');f8=lambda a:np.ascontiguousarray(a,'f8').ctypes.data_as(ctypes.c_void_p);fx=breite/ent/W;Z=np.ascontiguousarray(Z)
    L.strahl(Z.ctypes.data_as(ctypes.c_void_p),Z.shape[0],Z.shape[1],ctypes.c_float(res),f8(o-off),f8(m),f8(re),f8(up),W,HB,ctypes.c_double(fx),ctypes.c_double(max(20,ent-ra*1.3) if art=='vorn' else 20),ctypes.c_double(fern),A.ctypes.data_as(ctypes.c_void_p))
    A[...,0]+=off[0];A[...,1]+=off[1];ok=np.isfinite(A[...,3])&(A[...,2]>-100);P=[];Q=[]
    mx0,mx1,my0,my1=[float(q) for q in (A[...,0][ok].min(),A[...,0][ok].max(),A[...,1][ok].min(),A[...,1][ok].max())]
    for e in D.kopf.get('wandnetze_liste',[]):
        if not(mx0-900<e['ort'][0]<mx1+900 and my0-900<e['ort'][1]<my1+900):continue
        n=D.wand(e['kurz']);g=n['g'];h=np.broadcast_to((n['h0']+np.arange(n['nv'])*n['dh'])[:,None],g.shape);P.append(np.stack([n['X'][g],n['Y'][g],h[g]],1));Q.append(n['feld'][g])
    ii,jj=np.nonzero(Fd<D.n);P.append(np.stack([(jj+j0+.5)*res,(ii+i0+.5)*res,Z[ii,jj]],1));Q.append(Fd[ii,jj]);P=np.concatenate(P);Q=np.concatenate(Q);id_=np.full((HB,W),D.n,np.int64);dd,k=cKDTree(P).query(A[ok][:,:3],workers=2);id_[ok]=np.where(dd<40,Q[k],D.n)
    gy,gx=np.gradient(Z,res);n=1/np.sqrt(1+gx*gx+gy*gy);J=np.clip((A[...,0]-j0*res)/res,0,Z.shape[1]-1);I=np.clip((A[...,1]-i0*res)/res,0,Z.shape[0]-1);J,I=[np.nan_to_num(q).astype(int) for q in (J,I)]
    li=np.array([re[0]*-.55-v[0]*.45,re[1]*-.55-v[1]*.45]);s=np.clip((-gx*li[0]-gy*li[1]+.55)*n,.0,1.)[I,J]
    if art=='vorn':
        F=D.F;c=np.concatenate([WERT[np.clip(np.maximum(F['fels'],F['eis']),0,10)],[[200,200,200]]]).astype('f4')
    else:c=farbe(D)
    img=c[id_]*(.42+.75*s[...,None]);ed=((id_!=np.roll(id_,1,0))|(id_!=np.roll(id_,1,1)))&(A[...,3]<ent+breite);img[ed]*=.72 if art=='vorn' else .9
    if art!='vorn':
        du=np.clip((np.nan_to_num(A[...,3])-ent)/(fern-ent),0,1)[...,None]*.6;img=img*(1-du)+np.array([195,212,232])*du
    hi=np.linspace(0,1,HB)[:,None,None]*np.array([60,40,20])+np.array([150,185,225]);img=np.where(ok[...,None],img,hi).clip(0,255).astype('u1');im=Image.fromarray(img);d=ImageDraw.Draw(im)
    def proj(p):
        q=np.asarray(p,'f8')-o;t=q@m;return (q@re)/t/fx+W/2,HB/2-(q@up)/t/fx,np.linalg.norm(q,axis=-1)
    belegt=[];zahl=0
    for r in sorted(echte(D),key=lambda r:r['name']):
        p=np.array(r['linie']);p=p[(p[:,0]>mx0-50)&(p[:,0]<mx1+50)&(p[:,1]>my0-50)&(p[:,1]<my1+50)]
        if len(p)<3:continue
        x,y,t=proj(p+[0,0,2]);inn=(x>1)&(x<W-2)&(y>1)&(y<HB-2);xi,yi=np.clip(x,0,W-1).astype(int),np.clip(y,0,HB-1).astype(int)
        inn&=t<ent+breite*(.9 if art!='vorn' else 2);u=np.min([np.nan_to_num(-A[np.clip(yi+a,0,HB-1),np.clip(xi+b_,0,W-1),3],nan=-1e9) for a in(-3,0,3) for b_ in(-3,0,3)],0);inn&=(t<-u+max(25,ent*.006))
        if inn.sum()<3:continue
        f_=ROUTE[zahl%len(ROUTE)];zahl+=1
        for w_,c_ in ((5,(255,255,255)),(3,f_)):
            for a in range(len(p)-1):
                if inn[a] and inn[a+1]:d.line((x[a],y[a],x[a+1],y[a+1]),fill=c_,width=w_)
        k=np.flatnonzero(inn);g_=13;tx=str(zahl);belegt.append((tx,r['name'],f_,x,y,k))
    lab=[]
    for tx,name,f_,x,y,k in belegt:      # Nummer an der Linie, Namen in der Liste
        for q in k[np.linspace(0,len(k)-1,24).astype(int)][np.argsort(-np.abs(np.arange(24)%12-6))]:
            if not any(abs(x[q]-a)<24 and abs(y[q]-b_)<20 for a,b_ in lab):break
        lab.append((x[q],y[q]));d.ellipse((x[q]-11,y[q]-11,x[q]+11,y[q]+11),fill=f_,outline=(255,255,255),width=2);w=d.textlength(tx,font=schrift(12));d.text((x[q]-w/2,y[q]-7),tx,font=schrift(12),fill=(255,255,255))
    namen=[]
    for q in sorted(D.orte,key=lambda q:-(q.get('z') or 0)):
        if q['art'] not in ('gipfel','huette'):continue
        x,y,t=proj(np.array([[q['x'],q['y'],q['z']+5]]))
        if (np.array([q['x'],q['y'],q['z']])-o)@m<=0 or not(20<x[0]<W-20 and 20<y[0]<HB-20):continue
        s_=A[max(0,int(y[0])-4):int(y[0])+5,max(0,int(x[0])-4):int(x[0])+5,3];s_=s_[np.isfinite(s_)]
        if len(s_) and t[0]>s_.max()+80:continue
        w=d.textlength(q['name'],font=schrift(16));k=(x[0]-w/2,max(4,y[0]-28),x[0]+w/2,max(4,y[0]-28)+20)
        if any(k[0]<b_[2] and b_[0]<k[2] and k[1]<b_[3] and b_[1]<k[3] for b_ in namen):continue
        namen.append(k);text(d,(x[0]-w/2,max(4,y[0]-28)),q['name'],16)
    sp=max(1,int(np.ceil(len(belegt)/14)));leg=Image.new('RGB',(W,46+22*int(np.ceil(len(belegt)/max(1,min(3,sp))))),(250,250,250));e=ImageDraw.Draw(leg);sp=min(3,sp);ze=int(np.ceil(len(belegt)/sp)) if belegt else 0
    ti=D.kopf['name']+(', Schwierigkeit der Felder von grau und grün (leicht) über gelb bis dunkelrot (schwer), dünne Linien sind Felder' if art=='vorn' else ', aus den gespeicherten Daten gezeichnet');e.text((14,10),ti,font=schrift(15),fill=(20,20,20))
    for i,(tx,name,f_,*_) in enumerate(belegt):x=14+(i//ze)*(W//sp);y=40+22*(i%ze);e.text((x,y),tx+'  '+name,font=schrift(14,False),fill=f_)
    g=Image.new('RGB',(W,HB+leg.height));g.paste(im,(0,0));g.paste(leg,(0,HB));g.save(aus,quality=88);print(aus,g.size,'Routen',zahl)
if __name__=='__main__':
    a=sys.argv[2:]
    if a[0]=='uebersicht':uebersicht(NR,a[1])
    elif a[0] in('wand','berg'):
        D_=Daten(NR);o=next((o for g in (True,False) for o in D_.orte if (o['art']=='gipfel')==g and a[2].lower() in o['name'].lower()),None) or next((dict(x=p['x'],y=p['y'],z=p['z']) for r in D_.routen for p in r['wegpunkte'] if a[2].lower() in p['name'].lower() and p.get('x') is not None),None)      # erst Gipfel, dann Hütten und Orte, dann Wegpunkte der Routen
        if o is None:raise SystemExit('Kein Gipfel, Ort oder Wegpunkt „%s“'%a[2])
        w=float(a[3]);e=float(a[4]) if len(a)>4 else 3500.;br=float(a[5]) if len(a)>5 else 2600.;r=np.radians(w);blick(NR,'vorn' if a[0]=='wand' else '3d',a[1],o['x']+np.sin(r)*250,o['y']-np.cos(r)*250,o['z']-br*.28,(w+180)%360,e,br)
    else:blick(NR,a[0],a[1],*map(float,a[2:]))
