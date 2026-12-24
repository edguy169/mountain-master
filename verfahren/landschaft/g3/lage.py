"""Passen die Wegpunkte der Recherche zum Gelaende? python3 lage.py NN [bild]
Je Wegpunkt: Hoehe im Gelaende und wie weit die naechste Stelle mit der gewuenschten Hoehe weg ist. Mit bild: Karte je Berg nach /tmp/lage/"""
import sys,os,json,numpy as np,cv2
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
from laden import konfig,arbeit,recherche
from pyproj import Transformer
def lauf(nr,bild=False,nur=None):
    K=konfig(nr);A=arbeit(nr);g=json.load(open(A+'gitter.json'));z=np.load(A+'z.npy',mmap_mode='r');T=Transformer.from_crs(4326,K['epsg'],always_xy=True);TI=Transformer.from_crs(K['epsg'],4326,always_xy=True);res=K['res'];a=g['ziel'];os.makedirs('/tmp/lage',exist_ok=True)
    rc=lambda la,lo:(lambda x,y:(int((a[5]-y)/res),int((x-a[2])/res)))(*T.transform(lo,la))
    for D in recherche(nr):
        if nur and nur not in D['name']:continue
        i,j=rc(D['lat'],D['lon']);s=np.asarray(z[i-60:i+61,j-60:j+61]);q=np.unravel_index(s.argmax(),s.shape);la,lo=TI.transform(a[2]+(j-60+q[1]+.5)*res,a[5]-(i-60+q[0]+.5)*res)[::-1];print('==',D['name'],D['hoehe'],'Modell am Punkt',round(float(z[i,j])),'höchster im Umkreis 300 m',round(float(s.max())),'bei',round(la,5),round(lo,5));pk=[]
        for o in D.get('orte',[]):
            i,j=rc(o['lat'],o['lon'])
            if 0<=i<z.shape[0] and 0<=j<z.shape[1] and abs(z[i,j]-o['z'])>25:print('   Ort',o['name'],o['z'],'Modell',round(float(z[i,j])),o['genau'])
        for r in D['routen']:
            if r.get('folgt') or r.get('gleich_wie'):continue
            t=[]
            for p in r['wegpunkte']:
                i,j=rc(p['lat'],p['lon']);pk.append((i,j,r,p))
                if not(0<=i<z.shape[0] and 0<=j<z.shape[1]):t.append('%d AUSSEN'%p['z']);continue
                s=np.abs(np.asarray(z[max(i-160,0):i+161,max(j-160,0):j+161])-p['z'])<8;e=np.argwhere(s);d=np.hypot(e[:,0]-min(i,160),e[:,1]-min(j,160)).min()*res if len(e) else 9999;t.append('%d:%d%s'%(p['z'],z[i,j],'' if abs(z[i,j]-p['z'])<=40 else ' (%dm)'%d))
            print('  ',r['id'][-34:],'|',r['name'][:40],'|',' '.join(t))
        if bild:
            I=np.array([[p[0],p[1]] for p in pk]);i0,j0=np.maximum(I.min(0)-80,0);i1,j1=I.max(0)+80;s=np.asarray(z[i0:i1,j0:j1]);gy,gx=np.gradient(s,res);nz=1/np.sqrt(1+gx*gx+gy*gy);im=np.repeat((60+180*np.clip((gx*.5+gy*.6+.62)*nz,0,1)).astype('u1')[...,None],3,2);f=max(1.,1500/max(im.shape[:2]));im=cv2.resize(im,None,fx=f,fy=f)
            for lv in range(1000,4200,100):cv2.drawContours(im,cv2.findContours(cv2.resize((s>lv).astype('u1'),(im.shape[1],im.shape[0]),interpolation=cv2.INTER_LINEAR),cv2.RETR_LIST,cv2.CHAIN_APPROX_NONE)[0],-1,(150,120,60) if lv%500 else (60,40,200),1)
            F=[(40,40,255),(40,200,40),(255,80,40),(0,200,255),(255,0,255),(200,200,0),(0,120,255),(180,0,120)];n=0
            for r in D['routen']:
                q=[(int((x[1]-j0)*f),int((x[0]-i0)*f)) for x in pk if x[2] is r]
                if not q:continue
                c=F[n%8];n+=1;cv2.polylines(im,[np.array(q)],False,c,2,cv2.LINE_AA)
                for v,p in zip(q,r['wegpunkte']):cv2.circle(im,v,4,c,-1)
                cv2.putText(im,'%d %s'%(n,r['name'][:46].encode('ascii','replace').decode()),(8,18*n),0,.5,(0,0,0),3);cv2.putText(im,'%d %s'%(n,r['name'][:46].encode('ascii','replace').decode()),(8,18*n),0,.5,c,1);cv2.putText(im,str(n),(q[len(q)//2][0]+6,q[len(q)//2][1]),0,.6,c,2)
            cv2.imwrite('/tmp/lage/%s.jpg'%D['name'].replace(' ','_'),im,[cv2.IMWRITE_JPEG_QUALITY,80])
if __name__=='__main__':lauf(int(sys.argv[1]),'bild' in sys.argv,sys.argv[3] if len(sys.argv)>3 else None)
