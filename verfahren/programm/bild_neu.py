"""Nur das Satellitenbild einer fertigen Karte neu, ohne Neubau: python3 bild_neu.py ORDNER MONATE [KARTENPROJEKT=…] [ohne_schnee] [vorbild=x0,y0,x1,y1] [nur=x0,y0,x1,y1] [nur_wolken] [meer] [roh=0.5] [weiss=1.0] [satt=1] [tage=6] [nehmen=TAG,TAG] [wieder] [schreiben]
Sucht über alle Jahre die Tage, an denen die Karte am freiesten ist (Wolkenmaske von Sentinel-2), nimmt je Punkt den Median der klaren Tage und gleicht die Farben an das alte Bild an.
MONATE wie 8,9,10. ohne_schnee: Tage mit wenig Schnee zuerst. vorbild: Ausschnitt (Anteile 0 bis 1) des alten Bilds, dessen Farben gelten. nur: nur dieser Ausschnitt wird ersetzt, mit weichem Rand.
nur_wolken: ersetzt nur weiße Flecken neben Firn und Eis samt Schatten. Ohne schreiben entsteht nur der Vergleich /tmp/bn_ORDNER.jpg (oben alt, unten neu)"""
import sys,os,glob,json,cv2,numpy as np,requests,rasterio
from rasterio.vrt import WarpedVRT
from rasterio.transform import from_origin
from rasterio.warp import Resampling,transform_bounds
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'));import packung as PK
os.environ.update(GDAL_DISABLE_READDIR_ON_OPEN='EMPTY_DIR',GDAL_HTTP_MAX_RETRY='4',GDAL_HTTP_RETRY_DELAY='2',GDAL_CACHEMAX='200')
A=sys.argv;o=A[1];MO=[int(v) for v in A[2].split(',')];opt=dict(a.split('=',1) for a in A[3:] if '=' in a);X=opt.get('KARTENPROJEKT',os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','..','mountain-master-maps'));D=os.path.join(X,o)+'/'
M=json.load(open(D+'massiv.json'));ST=M['pyramide']['stufen'];L=glob.glob(D+'gelaende/*.jpg');lage=lambda f:tuple(int(t) for t in os.path.basename(f)[:-4].split('_'));top=max(lage(f)[0] for f in L);res=ST[top]['res'];nx,ny=ST[top]['nx'],ST[top]['ny'];u=M['ursprung'];km=(nx*res,ny*res)
R=max(res,10. if max(km)>3000 else res);W,H=int(np.ceil(km[0]/R)),int(np.ceil(km[1]/R));T=from_origin(u[0],u[1],R,R);crs='EPSG:%d'%M['epsg']
# altes Bild, feine Stufe wo vorhanden, sonst die nächstgröbere
alt=np.zeros((H,W,3),'u1');da=np.zeros((H,W),bool)
for f in sorted(L,key=lambda f:lage(f)[0]):
    s,x,y=lage(f);g=512*ST[s]['res'];a,b,c,d=[int(round(v)) for v in (y*g/R,(y+1)*g/R,x*g/R,(x+1)*g/R)]
    if a>=H or c>=W:continue
    k=cv2.resize(cv2.imread(f),(d-c,b-a),interpolation=cv2.INTER_AREA);alt[a:b,c:d]=k[:H-a,:W-c];da[a:b,c:d]=True
MERK='/tmp/bn_%s.npy'%o      # Median der klaren Tage, damit das Schreiben nach dem Ansehen nicht neu lädt
if ('schreiben' in A or 'wieder' in A) and os.path.exists(MERK):neu=np.load(MERK)
else:
    bb=transform_bounds(crs,'EPSG:4326',u[0],u[1]-km[1],u[0]+km[0],u[1]);F=[]
    for j in range(2017,2027):
        for m in MO:
            q=dict(collections=['sentinel-2-l2a'],bbox=list(bb),datetime='%d-%02d-01T00:00:00Z/%d-%02d-%02dT23:59:59Z'%(j,m,j,m,30 if m!=2 else 28),limit=100,query={'eo:cloud_cover':{'lt':float(opt.get('wolken',60))}})
            for _ in range(3):
                try:F+=requests.post('https://earth-search.aws.element84.com/v1/search',json=q,timeout=90).json().get('features',[]);break
                except Exception as e:print('Suche',e)
    TAG={}
    for f in F:
        if all(k in f['assets'] for k in('red','green','blue','scl')):TAG.setdefault(f['properties']['datetime'][:10],{})[f['id'].rsplit('_',2)[0]]=f      # je Kachel eine Fassung
    def lesen(t,was,r,art):
        w,h=int(np.ceil(km[0]/r)),int(np.ceil(km[1]/r));e=np.zeros((h,w),'f4')
        for f in TAG[t].values():
            try:
                with rasterio.open('/vsicurl/'+f['assets'][was]['href']) as s,WarpedVRT(s,crs=crs,transform=from_origin(u[0],u[1],r,r),width=w,height=h,resampling=art) as v:a=v.read(1)
                e=np.where(e==0,a,e)
            except Exception as x:print('  fehlt',t,was,str(x)[:80])
        return e
    G=[];rg=max(60,max(km)/400);ei=cv2.resize(da.astype('u1'),(int(np.ceil(km[0]/rg)),int(np.ceil(km[1]/rg))),interpolation=cv2.INTER_NEAREST)>0
    from concurrent.futures import ThreadPoolExecutor
    def note(t):
        c=lesen(t,'scl',rg,Resampling.nearest)[ei];sch=float((c==11).mean());return (float(np.isin(c,[0,1,3,8,9,10]).mean())+(sch if 'ohne_schnee' in A else 0),t,sch)
    K=sorted(TAG,key=lambda t:np.mean([f['properties']['eo:cloud_cover'] for f in TAG[t].values()]))[:int(opt.get('pruefen',60))]
    if 'nehmen' in opt:K=[]
    with ThreadPoolExecutor(6) as p:G=sorted(p.map(note,K))
    N=int(opt.get('tage',6));print(len(F),'Aufnahmen',len(TAG),'Tage, beste',[(q[1],round(q[0],3),round(q[2],2)) for q in G[:N]],flush=True)
    if 'nehmen' in opt:G=[(0,t,0) for t in opt['nehmen'].split(',')]
    B=[];C=[]
    for q in G[:N]:
        c=lesen(q[1],'scl',R,Resampling.nearest);b=np.stack([lesen(q[1],k,R,Resampling.bilinear) for k in('blue','green','red')],-1)/10000;leer=b.max(2)<=0;b[leer]=np.nan;s=np.isin(c,[1,3,8,9,10]).astype('u1');s=cv2.dilate(cv2.morphologyEx(s,cv2.MORPH_OPEN,np.ones((3,3),'u1')),np.ones((9,9),'u1'))>0;B.append(b.astype('f4'));C.append(s|leer)
    B=np.stack(B);C=np.stack(C);neu=np.zeros((H,W,3),'f4')
    import warnings;warnings.simplefilter('ignore')
    for r in range(0,H,512):
        b=B[:,r:r+512];k=np.where(C[:,r:r+512,:,None],np.nan,b);m=np.nanmedian(k,0);m2=np.nanpercentile(b,25,axis=0);neu[r:r+512]=np.where(np.isfinite(m),m,m2)
    print('ohne klaren Tag %.2f %%'%(100*(C.all(0)&da).sum()/da.sum()));del B
    np.save(MERK,neu.astype('f2'))
neu=neu.astype('f4')
neu=np.sqrt(np.clip(np.nan_to_num(neu),0,1))*255
roh=neu.copy()
def fenster(t):a=[float(v) for v in t.split(',')];z=np.zeros((H,W),bool);z[int(a[1]*H):int(a[3]*H),int(a[0]*W):int(a[2]*W)]=True;return z
# weiße Flecken neben Firn und Eis im alten Bild
fj=json.load(open(D+'felder.json'));eis=np.isin(PK.felder(D)['boden'],[i for i,b in enumerate(fj['verzeichnis']['boden']) if b in('Firn','Eis')]);g0=ST[0]['res'];e=np.zeros((ST[0]['ny']+512,ST[0]['nx']+512),bool)
for f in glob.glob(D+'gelaende/0_*.mmk'):
    _,x,y=lage(f);i=PK.kachel_lesen(open(f,'rb').read())[3][:512,:512];j=i<len(eis);z=np.zeros(i.shape,bool);z[j]=eis[i[j]];q=e[y*512:y*512+512,x*512:x*512+512];q[:]=z[:q.shape[0],:q.shape[1]]
e=cv2.resize(e[:ST[0]['ny'],:ST[0]['nx']].astype('u1'),(W,H),interpolation=cv2.INTER_NEAREST);e=cv2.dilate(e,np.ones((int(60/R)*2+1,)*2,'u1'))>0
ws=((alt.min(2)>150)&(alt.max(2).astype(int)-alt.min(2)<50)&~e).astype('u1');ws=cv2.morphologyEx(ws,cv2.MORPH_OPEN,np.ones((3,3),'u1'))
ref=da&(alt.max(2)>6)&~(cv2.dilate(ws,np.ones((15,15),'u1'))>0)&(neu.max(2)>0)
if 'vorbild' in opt:ref&=fenster(opt['vorbild'])
P=np.r_[np.arange(0,99,2),99,99.7]
for c in range(3):
    p,q=np.percentile(neu[...,c][ref],P),np.percentile(alt[...,c][ref],P);p=np.maximum.accumulate(p+np.arange(len(P))*1e-3);s=np.clip((q[-1]-q[-8])/max(p[-1]-p[-8],1e-3),.3,2);v=neu[...,c];neu[...,c]=np.where(v>p[-1],q[-1]+(v-p[-1])*s,np.interp(v,p,q))
neu=np.clip(neu,0,255)
if 'roh' in opt:      # altes Bild taugt nicht als Vorbild (Winter): die gemessenen Farben, Zahl = Kontrast
    y=(roh/255)**2;neu=255*np.clip(y/float(opt.get('weiss',1.)),0,1)**float(opt['roh'])
    neu=neu*float(opt.get('satt',1))+neu.mean(2,keepdims=True)*(1-float(opt.get('satt',1)))
if 'meer' in A:      # kleine Insel: ruhiges dunkles Meer ohne Wellenmuster und Streifenkanten, das Land aus den rohen Werten
    was=np.isin(PK.felder(D)['boden'],[i for i,b in enumerate(fj['verzeichnis']['boden']) if b=='Wasser']);e=np.ones((ST[0]['ny']+512,ST[0]['nx']+512),'u1')
    for f in glob.glob(D+'gelaende/0_*.mmk'):
        _,x,y=lage(f);i=PK.kachel_lesen(open(f,'rb').read())[3][:512,:512];z=np.ones(i.shape,'u1');z[i<len(was)]=was[i[i<len(was)]];q=e[y*512:y*512+512,x*512:x*512+512];q[:]=z[:q.shape[0],:q.shape[1]]
    e=cv2.resize(e[:ST[0]['ny'],:ST[0]['nx']],(W,H),interpolation=cv2.INTER_NEAREST);nah=cv2.GaussianBlur((e==0).astype('f4'),(0,0),4)[...,None]*1.6;hell=(roh.min(2)>np.percentile(roh[e==1],99.5))[...,None]*(cv2.dilate((e==0).astype('u1'),np.ones((61,61),'u1'))>0)[...,None];l=np.clip(roh*(float(opt.get('hell',190))/np.percentile(roh[e==0],92)),0,255);k=np.clip(np.maximum(nah,cv2.GaussianBlur(hell.astype('f4'),(0,0),1)[...,None]),0,1);ton=np.array([82,48,30],'f4')*(1+.04*cv2.GaussianBlur(np.random.default_rng(1).normal(size=(H,W)).astype('f4'),(0,0),3)[...,None]*8);neu=l*k+ton*(1-k)
if 'nur_wolken' in A or 'nur' in opt:
    g=np.zeros((H,W),bool)
    if 'nur' in opt:g|=fenster(opt['nur'])
    if 'nur_wolken' in A:
        w=cv2.dilate(ws,np.ones((int(250/R)*2+1,)*2,'u1'))>0;du=(alt.max(2).astype('f4')<.7*neu.max(2))&(cv2.dilate(ws,np.ones((int(900/R)*2+1,)*2,'u1'))>0);g|=w|(cv2.morphologyEx(du.astype('u1'),cv2.MORPH_OPEN,np.ones((5,5),'u1'))>0)
    g=cv2.GaussianBlur(cv2.dilate(g.astype('u1'),np.ones((9,9),'u1')).astype('f4'),(0,0),float(opt.get('weich',5)))[...,None]
else:g=np.ones((H,W,1),'f4')
neu=np.where(da[...,None],alt*(1-g)+neu*g,0).astype('u1');s=min(1,1000/max(W,H));z=lambda b:cv2.resize(b,None,fx=s,fy=s,interpolation=cv2.INTER_AREA);cv2.imwrite('/tmp/bn_%s.jpg'%o,(cv2.hconcat if H>W*.8 else cv2.vconcat)([z(alt),z(neu)]),[1,88])
if 'schreiben' in A:
    for f in L:
        s,x,y=lage(f);v=cv2.imread(f);n=v.shape[0];r=512*ST[s]['res']/n;mx,my=[np.arange(n,dtype='f4')*(r/R)+k*512*ST[s]['res']/R+.5*r/R-.5 for k in(x,y)]
        q=cv2.GaussianBlur(neu,(0,0),.45*r/R) if r>1.5*R else neu;a0,a1,c0,c1=max(0,int(my[0])-2),min(H,int(my[-1])+4),max(0,int(mx[0])-2),min(W,int(mx[-1])+4)
        if a0>=a1 or c0>=c1:continue
        k=cv2.remap(q[a0:a1,c0:c1],*np.meshgrid(mx-c0,my-a0),cv2.INTER_LINEAR if r>=R else cv2.INTER_CUBIC,borderMode=cv2.BORDER_REPLICATE);m=cv2.remap(g[a0:a1,c0:c1,0],*np.meshgrid(mx-c0,my-a0),cv2.INTER_LINEAR,borderMode=cv2.BORDER_REPLICATE)
        if (m>.02).any():cv2.imwrite(f,np.where((m>.02)[...,None],k,v),[cv2.IMWRITE_JPEG_QUALITY,88])
    print('geschrieben');os.path.exists(MERK) and os.remove(MERK)
