"""Passen die Wegpunkte der Recherche zum Gelände? python3 lage.py NN [bild] [Name des Bergs] [fertig]
Je Wegpunkt Soll:Modell und wie weit die nächste Stelle mit der gewünschten Höhe weg ist. bild: Karte je Berg nach ~/mm_arbeit/NN/lage/ (Schatten, Höhenlinien je 100 m, steil orange, Wegpunkte)
fertig: statt der Wegpunkte die gebauten Linien der fertigen Karte"""
import sys,os,json,numpy as np,cv2
from laden import konfig,arbeit,H
import bau
from pyproj import Transformer
F=[(40,40,255),(30,170,30),(255,80,40),(0,200,255),(255,0,255),(170,170,0),(0,120,255),(180,0,120),(0,0,120),(120,200,120)]
DOM=None
def karte(z,a,res,i0,i1,j0,j1,L,fn,px=1700,TI=None):
    """L: Liste aus (Name, [(i,j,text)])"""
    ny,nx=z.shape;i0,i1,j0,j1=max(int(i0),0),min(int(i1),ny),max(int(j0),0),min(int(j1),nx);s=np.asarray(z[i0:i1,j0:j1]);f=px/max(s.shape);gy,gx=np.gradient(s,res);st=np.degrees(np.arctan(np.hypot(gx,gy)));nz=1/np.sqrt(1+gx*gx+gy*gy);g=lambda p,q,c:np.clip((gx*p+gy*q+c)*nz,0,1);im=np.repeat((50+200*(.6*g(.55,.55,.6)+.4*g(-.55,.3,.75))).astype('u1')[...,None],3,2);m=st>60;im[m]=(im[m]*.7+np.array([0,90,255])*.3).astype('u1')
    W,Hh=int(s.shape[1]*f),int(s.shape[0]*f);im=cv2.resize(im,(W,Hh),interpolation=cv2.INTER_CUBIC);sb=cv2.resize(cv2.GaussianBlur(s,(3,3),0),(W,Hh))
    for lv in range(int(s.min()//100+1)*100,int(s.max())+1,100):
        c=cv2.findContours((sb>lv).astype('u1'),cv2.RETR_LIST,cv2.CHAIN_APPROX_NONE)[0];cv2.drawContours(im,c,-1,(0,0,200) if lv%500==0 else (170,130,40),1)
        if lv%500==0:
            for q in sorted(c,key=len,reverse=True)[:3]:
                if len(q)>200:p=q[len(q)//3][0];cv2.putText(im,str(lv),(int(p[0]),int(p[1])),0,.45,(0,0,120),1,cv2.LINE_AA)
    for u in range(0,W,170):
        X=a[2]+(j0+u/f+.5)*res;Y=a[5]-(i0+.5)*res;lo,la=TI.transform(X,Y);cv2.line(im,(u,0),(u,8),(0,0,0),1);cv2.putText(im,'%.4f'%lo,(u+2,12),0,.38,(0,0,0),1,cv2.LINE_AA)
    for v in range(170,Hh,170):
        lo,la=TI.transform(a[2]+(j0+.5)*res,a[5]-(i0+v/f+.5)*res);cv2.line(im,(0,v),(8,v),(0,0,0),1);cv2.putText(im,'%.4f'%la,(2,v-3),0,.38,(0,0,0),1,cv2.LINE_AA)
    for v in range(60,Hh,85):      # Höhen an festen Punkten, die Linien allein verwechselt man leicht
        for u in range(60,W,85):cv2.putText(im,str(int(sb[v,u])),(u-14,v+4),0,.36,(255,255,255),3,cv2.LINE_AA);cv2.putText(im,str(int(sb[v,u])),(u-14,v+4),0,.36,(90,0,60),1,cv2.LINE_AA)
    for n,(na,P) in enumerate(L):
        c=F[n%10];q=[(int((p[1]-j0)*f),int((p[0]-i0)*f)) for p in P]
        if not q:continue
        cv2.polylines(im,[np.array(q,np.int32)],False,c,2,cv2.LINE_AA)
        for v,p in zip(q,P):
            if p[2]:cv2.circle(im,v,4,c,-1);cv2.putText(im,p[2],(v[0]+5,v[1]-3),0,.4,(255,255,255),3,cv2.LINE_AA);cv2.putText(im,p[2],(v[0]+5,v[1]-3),0,.4,c,1,cv2.LINE_AA)
        if not na or (len(P)==1):continue
        t='%d %s'%(n+1,na.encode('ascii','replace').decode()[:52]);cv2.putText(im,t,(8,Hh-8-17*n),0,.47,(255,255,255),3,cv2.LINE_AA);cv2.putText(im,t,(8,Hh-8-17*n),0,.47,c,1,cv2.LINE_AA)
    if DOM is not None:
        c=cv2.findContours(cv2.resize((np.asarray(DOM[i0:i1,j0:j1])==1).astype('u1'),(W,Hh),interpolation=cv2.INTER_NEAREST),cv2.RETR_LIST,cv2.CHAIN_APPROX_NONE)[0];cv2.drawContours(im,c,-1,(0,0,0),3)      # Grenze des Stücks
    os.makedirs(os.path.dirname(fn),exist_ok=True);cv2.imwrite(fn,im,[cv2.IMWRITE_JPEG_QUALITY,84])
def lauf(nr,bild=False,nur=None,fertig=False,still=False):
    global DOM;K=konfig(nr);A=arbeit(nr);DOM=np.load(A+'dom.npy',mmap_mode='r');z=np.load(A+'z.npy',mmap_mode='r');a=json.load(open(A+'gitter.json'))['ziel'];res=K['res'];T=Transformer.from_crs(4326,K['epsg'],always_xy=True);TI=Transformer.from_crs(K['epsg'],4326,always_xy=True);dom=np.load(A+'dom.npy',mmap_mode='r');rc=lambda la,lo:(lambda x,y:((a[5]-y)/res-.5,(x-a[2])/res-.5))(*T.transform(lo,la));R=[]
    if fertig:R=json.load(open(os.path.join(H,'..','..','..','massive',K['ordner'],'routen.json')))
    for D in bau.recherche(K):
        if nur and nur not in D['name']:continue
        print('==',D['name'],D['hoehe']);L=[]
        for o in D.get('orte',[]):
            i,j=(int(round(v)) for v in rc(o['lat'],o['lon']))
            if 0<=i<z.shape[0] and 0<=j<z.shape[1]:
                if abs(z[i,j]-o['z'])>60 and not still:print('   Ort',o['name'][:50],o['z'],'Modell',int(z[i,j]))
        for r in D['routen']:
            if r.get('folgt') or r.get('gleich_wie'):continue
            t=[];P=[]
            for p in r['wegpunkte']:
                fi,fj=rc(p['lat'],p['lon']);i,j=int(round(fi)),int(round(fj));P.append((fi,fj,str(int(p['z']))))
                if not(0<=i<z.shape[0] and 0<=j<z.shape[1]):t.append('%d AUSSEN'%p['z']);continue
                s=np.abs(np.asarray(z[max(i-100,0):i+101,max(j-100,0):j+101])-p['z'])<8;e=np.argwhere(s);d=np.hypot(e[:,0]-min(i,100),e[:,1]-min(j,100)).min()*res if len(e) else 9999;t.append('%d%s%s'%(p['z'],'' if abs(z[i,j]-p['z'])<=40 else ':%d(%dm)'%(z[i,j],d),'' if dom[i,j]==1 else '*'))
            if fertig:q=[x for x in R if x['id']==r['id']];P=[(y/res,x/res,'') for x,y,_ in q[0]['linie']] if q else []
            L.append((r['name'],P))
            if not still:print('  ',len(L),r['id'].replace('ROUTE_','')[-40:],'|',r['name'][:45],'|',' '.join(t),'|',';'.join('%s/%s'%(q_.get('fels'),q_.get('eis')) for q_ in r['abschnitte']))
        if bild:
            I=np.array([p[:2] for _,P in L for p in P]);g=rc(D['lat'],D['lon']);d=np.hypot(I[:,0]-g[0],I[:,1]-g[1]);I=I[d<700];karte(z,a,res,I[:,0].min()-30,I[:,0].max()+31,I[:,1].min()-30,I[:,1].max()+31,L,A+'lage/%s%s.jpg'%(D['name'].replace(' ','_').replace('/','_'),'_fertig' if fertig else ''),TI=TI)
def kasten(nr,la0,lo0,la1,lo1,nur=None,wp=True):
    """freier Ausschnitt mit den Wegpunkten eines Bergs und den Gipfelnamen aus OpenStreetMap"""
    global DOM;K=konfig(nr);A=arbeit(nr);DOM=np.load(A+'dom.npy',mmap_mode='r');z=np.load(A+'z.npy',mmap_mode='r');a=json.load(open(A+'gitter.json'))['ziel'];res=K['res'];T=Transformer.from_crs(4326,K['epsg'],always_xy=True);TI=Transformer.from_crs(K['epsg'],4326,always_xy=True);rc=lambda la,lo:(lambda x,y:((a[5]-y)/res-.5,(x-a[2])/res-.5))(*T.transform(lo,la));L=[]
    for D in bau.recherche(K) if wp else []:
        if nur and nur not in D['name']:continue
        for r in D['routen']:
            if not(r.get('folgt') or r.get('gleich_wie')):L.append((r['name'],[(*rc(p['lat'],p['lon']),str(int(p['z']))) for p in r['wegpunkte']]))
    for g in K['gipfel']:L.append((g['name'],[(*rc(g['lat'],g['lon']),g['name'])]))
    for p in json.load(open(A+'osm.json'))['punkte']:
        if p.get('natural')=='peak' and p.get('name') and la0<p['la']<la1 and lo0<p['lo']<lo1:L.append(('',[(*rc(p['la'],p['lo']),(p.get('name:en') or p['name']).encode('ascii','ignore').decode()+' '+str(p.get('ele') or ''))]))
    i0,j0=rc(la1,lo0);i1,j1=rc(la0,lo1);karte(z,a,res,i0,i1,j0,j1,[x for x in L if x[0]]+[x for x in L if not x[0]],A+'lage/kasten.jpg',TI=TI)
if __name__=='__main__' and 'kasten' in sys.argv:kasten(int(sys.argv[1]),*[float(v) for v in sys.argv[3:7]],nur=sys.argv[7] if len(sys.argv)>7 else None)
elif __name__=='__main__':
    x=[v for v in sys.argv[2:] if v not in('bild','fertig','still')];lauf(int(sys.argv[1]),'bild' in sys.argv,x[0] if x else None,'fertig' in sys.argv,'still' in sys.argv)
