"""Das Werkzeug für die Lagen: Wegpunkte, Hütten und Gipfel ansehen, setzen und prüfen. KARTE ist Schlüssel, Ordner oder Stücknummer, die Höhen müssen geladen sein (karte.py KARTE bis laden).
  python3 lagen.py KARTE liste [BERG]                 je Wegpunkt Höhe der Recherche, Höhe im Gelände und wie weit die nächste passende Stelle weg ist
  python3 lagen.py KARTE karte BERG [fertig|bild]     Karte eines Bergs mit den Wegpunkten (fertig: mit den gebauten Linien, bild: Satellitenbild statt Schatten)
  python3 lagen.py KARTE karte SÜD WEST NORD OST      dasselbe für einen Kasten, Raster in Grad am Rand
  python3 lagen.py KARTE wand NAME [leer]             eine Wand von vorn (Wände stehen in konfig/lage_SCHLUESSEL.json)
  python3 lagen.py KARTE gipfel [setzen]              liegt jeder Gipfel auf dem höchsten Punkt? setzen rückt ihn dorthin
  python3 lagen.py KARTE rechnen                      alle Routen selbst auf Grate, Rinnen und Wege legen (wegpunkte.py)
  python3 lagen.py KARTE wege DATEI                   Routen auf Wege aus der Landkarte legen: {"KENNUNG":{"p":[[Nummer des Wegpunkts oder null,Breite,Länge],...],"frei":0}}
  python3 lagen.py KARTE zustiege                     Zustiege der Wandrouten auf Wegen bis zum Wandfuß
  python3 lagen.py KARTE setzen DATEI                 Punkte von Hand in die Konfig schreiben, siehe setzen()
  python3 lagen.py KARTE pruefen                      Himmelsrichtung im Namen gegen die Seite, Hütten gegen die Landkarte (fertig gebaute Karte)
Bilder liegen in ~/mm_arbeit/SCHLUESSEL/lage/. Die Recherche selbst wird nie geändert."""
import sys,os,json,math,unicodedata,numpy as np,cv2
from scipy import ndimage as ndi
from pyproj import Transformer
import laden,recherche as RC
FARBEN=[(40,40,255),(30,170,30),(255,80,40),(0,200,255),(255,0,255),(170,170,0),(0,120,255),(180,0,120),(0,0,120),(120,200,120)]
class Lagen:
    def __init__(s,karte):
        s.nr=laden.schluessel(karte);s.K=K=laden.konfig(s.nr);s.A=laden.arbeit(s.nr);s.res=K['res'];s.z=np.load(s.A+'z.npy',mmap_mode='r');s.a=json.load(open(s.A+'gitter.json'))['ziel'];s.T=Transformer.from_crs(4326,K['epsg'],always_xy=True);s.TI=Transformer.from_crs(K['epsg'],4326,always_xy=True);s.ny,s.nx=s.z.shape
        f=s.A+'dom.npy';s.dom=np.load(f,mmap_mode='r') if os.path.exists(f) else None
    def rc(s,la,lo):x,y=s.T.transform(lo,la);return (s.a[5]-y)/s.res-.5,(x-s.a[2])/s.res-.5
    def ll(s,i,j):lo,la=s.TI.transform(s.a[2]+(j+.5)*s.res,s.a[5]-(i+.5)*s.res);return round(la,6),round(lo,6)
    def hoehe(s,la,lo):i,j=s.rc(la,lo);return float(ndi.map_coordinates(np.asarray(s.z[max(int(i)-3,0):int(i)+5,max(int(j)-3,0):int(j)+5]),[[i-max(int(i)-3,0)],[j-max(int(j)-3,0)]],order=1,mode='nearest')[0])
    def osm(s):f=s.A+'osm.json';return json.load(open(f)) if os.path.exists(f) else dict(punkte=[],wege=[])
    def liste(s,berg=None,still=False):
        aus=[];n=int(1000/s.res)
        for D in RC.recherche(s.K):
            if berg and berg not in D['name'] and berg!=D['ziel']:continue
            if not still:print('==',D['name'],D['hoehe'])
            L=[]
            for o in D.get('orte',[]):
                i,j=(int(round(v)) for v in s.rc(o['lat'],o['lon']))
                if 0<=i<s.ny and 0<=j<s.nx and abs(s.z[i,j]-o['z'])>40 and not still:print('   Ort',o['name'][:50],o['z'],'im Gelände',int(s.z[i,j]))
            for r in D['routen']:
                if r.get('folgt') or r.get('gleich_wie'):continue
                t=[];P=[]
                for p in r['wegpunkte']:
                    fi,fj=s.rc(p['lat'],p['lon']);i,j=int(round(fi)),int(round(fj));P.append((fi,fj,str(int(p['z'])) if not p.get('zwischen') else ''))
                    if p.get('zwischen'):continue
                    if not(0<=i<s.ny and 0<=j<s.nx):t.append('%d AUSSEN'%p['z']);continue
                    h=float(s.z[i,j])
                    if abs(h-p['z'])<=40:t.append('%d'%p['z']);continue
                    u,v=max(i-n,0),max(j-n,0);e=np.argwhere(np.abs(np.asarray(s.z[u:i+n+1,v:j+n+1])-p['z'])<8);t.append('%d:%d(%s)'%(p['z'],h,'%dm'%(np.hypot(e[:,0]+u-i,e[:,1]+v-j).min()*s.res) if len(e) else 'nichts'))
                L.append((r['id'],r['name'],P))
                if not still:print('  ',len(L),r['id'].replace('ROUTE_','')[-40:],'|',r['name'][:45],'|',' '.join(t),'|',';'.join('%s/%s'%(q.get('fels'),q.get('eis')) for q in r['abschnitte']))
            aus.append((D,L))
        return aus
    def zeichnen(s,i0,i1,j0,j1,L,fn,bild=False,px=1700):
        """L: Liste aus (Name, [(Zeile, Spalte, Text)])"""
        i0,i1,j0,j1=max(int(i0),0),min(int(i1),s.ny),max(int(j0),0),min(int(j1),s.nx);z=np.asarray(s.z[i0:i1,j0:j1]);f=px/max(z.shape);W,Hh=int(z.shape[1]*f),int(z.shape[0]*f);gy,gx=np.gradient(z,s.res);st=np.degrees(np.arctan(np.hypot(gx,gy)));nz=1/np.sqrt(1+gx*gx+gy*gy);g=lambda p,q,c:np.clip((gx*p+gy*q+c)*nz,0,1)
        if bild and os.path.exists(s.A+'ortho.npy'):im=np.asarray(np.load(s.A+'ortho.npy',mmap_mode='r')[i0:i1,j0:j1])[...,::-1].copy()
        elif bild and os.path.exists(s.A+'bild.npy'):      # vor dem Bau gibt es nur das rohe Bild
            kb=max(1,int(round(s.K.get('bild_res',s.res)/s.res)));b=np.load(s.A+'bild.npy',mmap_mode='r');hell=float(np.percentile(np.nan_to_num(b[::9,::9]),99.5)) or 1.;t=np.nan_to_num(np.asarray(b[i0//kb:max(i0//kb+1,-(-i1//kb)),j0//kb:max(j0//kb+1,-(-j1//kb))]).astype('f4'));im=cv2.resize((np.clip(t/hell,0,1)**.7*255).astype('u1')[...,::-1],(z.shape[1],z.shape[0]),interpolation=cv2.INTER_LINEAR)
        else:im=np.repeat((50+200*(.6*g(.55,.55,.6)+.4*g(-.55,.3,.75))).astype('u1')[...,None],3,2);m=st>60;im[m]=(im[m]*.7+np.array([0,90,255])*.3).astype('u1')
        im=cv2.resize(im,(W,Hh),interpolation=cv2.INTER_CUBIC);sb=cv2.resize(cv2.GaussianBlur(z,(3,3),0),(W,Hh));dh=50 if z.max()-z.min()<1200 else 100
        for lv in range(int(z.min()//dh+1)*dh,int(z.max())+1,dh):
            c=cv2.findContours((sb>lv).astype('u1'),cv2.RETR_LIST,cv2.CHAIN_APPROX_NONE)[0];cv2.drawContours(im,c,-1,(0,0,200) if lv%500==0 else (170,130,40),1)
            if lv%(5*dh)==0:
                for q in sorted(c,key=len,reverse=True)[:3]:
                    if len(q)>200:p=q[len(q)//3][0];cv2.putText(im,str(lv),(int(p[0]),int(p[1])),0,.45,(0,0,120),1,cv2.LINE_AA)
        def text(t,p,c,g=.42):
            t=unicodedata.normalize('NFKD',t.replace('ä','ae').replace('ö','oe').replace('ü','ue').replace('ß','ss')).encode('ascii','ignore').decode()
            for u in((-1,0),(1,0),(0,-1),(0,1),(1,1)):cv2.putText(im,t,(p[0]+u[0],p[1]+u[1]),0,g,(255,255,255),1,cv2.LINE_AA)
            cv2.putText(im,t,p,0,g,c,1,cv2.LINE_AA)
        for u in range(0,W,170):cv2.line(im,(u,0),(u,8),(0,0,0),1);text('%.4f'%s.ll(i0,j0+u/f)[1],(u+2,12),(0,0,0),.38)
        for v in range(170,Hh,170):cv2.line(im,(0,v),(8,v),(0,0,0),1);text('%.4f'%s.ll(i0+v/f,j0)[0],(2,v-3),(0,0,0),.38)
        n=0
        for na,P in L:
            q=[(int((p[1]-j0)*f),int((p[0]-i0)*f)) for p in P];c=FARBEN[n%10] if na else (0,0,0)
            if not q:continue
            if len(q)>1:cv2.polylines(im,[np.array(q,np.int32)],False,c,2,cv2.LINE_AA)
            for v,p in zip(q,P):
                if p[2]:cv2.circle(im,v,4,c,-1);text(p[2],(v[0]+5,v[1]-3),c)
            if na:n+=1;text('%d %s'%(n,na[:52]),(8,Hh-8-17*n),c,.47);text(str(n),(q[len(q)//2][0]-14,q[len(q)//2][1]),c,.55)
        if s.dom is not None:c=cv2.findContours(cv2.resize((np.asarray(s.dom[i0:i1,j0:j1])==1).astype('u1'),(W,Hh),interpolation=cv2.INTER_NEAREST),cv2.RETR_LIST,cv2.CHAIN_APPROX_NONE)[0];cv2.drawContours(im,c,-1,(0,0,0),2)      # Grenze des Stücks
        os.makedirs(os.path.dirname(fn),exist_ok=True);cv2.imwrite(fn,im,[cv2.IMWRITE_JPEG_QUALITY,84]);print(fn)
    def karte(s,x,fertig=False,bild=False):
        namen=[('',[(*s.rc(p['la'],p['lo']),(p.get('name:de') or p['name'])+' '+str(p.get('ele') or ''))]) for p in s.osm()['punkte'] if p.get('name') and (p.get('natural') in('peak','saddle') or p.get('tourism') in('alpine_hut','wilderness_hut'))]
        kasten=[float(v) for v in x] if len(x)>=4 else None;L=s.liste(None if kasten else x[0],True)
        if not kasten and not L:raise SystemExit('Kein Berg „%s“'%x[0])
        if fertig:R={r['id']:r for r in json.load(open(os.path.join(laden.MASSIVE,s.K['ordner'],'routen.json'),encoding='utf8'))};L=[(D,[(i,n,[(y/s.res,x_/s.res,'') for x_,y,_ in R[i]['linie']]) for i,n,P in q if i in R]) for D,q in L]
        if kasten:i0,j0=s.rc(kasten[2],kasten[1]);i1,j1=s.rc(kasten[0],kasten[3]);fn='kasten_%.3f_%.3f'%(kasten[0],kasten[1])
        else:
            D,q=L[0];I=np.array([p[:2] for _,_,P in q for p in P]);g=s.rc(D['lat'],D['lon']);I=I[np.hypot(I[:,0]-g[0],I[:,1]-g[1])*s.res<7000];r=300/s.res;i0,i1,j0,j1=I[:,0].min()-r,I[:,0].max()+r,I[:,1].min()-r,I[:,1].max()+r;fn=D['name'].split(' (')[0].replace(' ','_').replace('/','_')
        R=[(n,P) for _,q in L for _,n,P in q if any(i0<=p[0]<=i1 and j0<=p[1]<=j1 for p in P)];s.zeichnen(i0,i1,j0,j1,R+[n for n in namen if i0<n[1][0][0]<i1 and j0<n[1][0][1]<j1],s.A+'lage/%s%s.jpg'%(fn,'_fertig' if fertig else ''),bild)
    def konfig_aendern(s,tun):
        """schreibt nur in die Konfig der Karte, ohne die Vorgaben der Landschaft"""
        f=laden.konfigdatei(s.nr);c=json.load(open(f,encoding='utf8'));tun(c);open(f+'.neu','w',encoding='utf8').write(json.dumps(c,ensure_ascii=False,indent=1));os.replace(f+'.neu',f)
    def gipfel(s,setzen=False):
        f=s.A+'z_sauber.npy';z=np.load(f,mmap_mode='r') if os.path.exists(f) else s.z;osm=[p for p in s.osm()['punkte'] if p.get('natural')=='peak' and p.get('name')];neu={};n=int(1500/s.res)
        for g in s.K['gipfel']:
            i,j=(int(round(v)) for v in s.rc(g['lat'],g['lon']))
            if not(0<=i<s.ny and 0<=j<s.nx):print('!!',g['name'],'liegt außerhalb');continue
            i0,j0=max(i-n,0),max(j-n,0);q=np.asarray(z[i0:i+n+1,j0:j+n+1]);m=q==ndi.maximum_filter(q,int(200/s.res)|1);p=np.argwhere(m);p=p[np.argsort(-q[m])][:60];L=[(float(q[tuple(u)]),float(np.hypot(u[0]+i0-i,u[1]+j0-j)*s.res),*s.ll(u[0]+i0,u[1]+j0)) for u in p];b=min(L,key=lambda u:abs(u[0]-g['z'])+u[1]*.08+(0 if u[0]>g['z']-250 else 500))
            nah=sorted((float(np.hypot(*(np.array(s.rc(u['la'],u['lo']))-(i,j)))*s.res),u['name'],str(u.get('ele') or '')) for u in osm);print('%-34s %5d  am Punkt %5d  beste Spitze %5d in %4d m  Landkarte: %s'%(g['name'][:34],g['z'],z[i,j],b[0],b[1],' ; '.join('%s %s %dm'%(x[1],x[2] or '',x[0]) for x in nah[:3] if x[0]<1500)))
            if abs(b[0]-g['z'])<60 and b[1]>15:neu[g['name']]=dict(lat=b[2],lon=b[3],lage='auf die höchste Stelle der gemessenen Höhen gerückt, %d m neben der Kartenliste'%b[1])
        if setzen:s.konfig_aendern(lambda c:[g.update(neu[g['name']]) for g in c['gipfel'] if g['name'] in neu]);print('gerückt',list(neu))
    # ---------- Punkte von Hand ----------
    def stelle(s,q,soll=None,umkreis=400):
        """[Breite, Länge] oder [Breite, Länge, Höhe]: mit Höhe die nächste Stelle, die so hoch ist. "grat" an dritter Stelle: die höchste Stelle im Umkreis von 60 m"""
        i,j=(int(round(v)) for v in s.rc(*q[:2]));w=q[2] if len(q)>2 else soll
        if w=='grat':n=int(60/s.res);u,v=max(i-n,0),max(j-n,0);a=np.asarray(s.z[u:i+n+1,v:j+n+1]);k=np.unravel_index(a.argmax(),a.shape);i,j=u+int(k[0]),v+int(k[1])
        elif w is not None and abs(float(s.z[i,j])-w)>15:
            n=int(umkreis/s.res);u,v=max(i-n,0),max(j-n,0);e=np.argwhere(np.abs(np.asarray(s.z[u:i+n+1,v:j+n+1])-w)<8)
            if len(e):k=e[np.hypot(e[:,0]+u-i,e[:,1]+v-j).argmin()];i,j=u+int(k[0]),v+int(k[1])
        else:return round(q[0],6),round(q[1],6),int(round(s.hoehe(*q[:2])))
        return (*s.ll(i,j),int(round(float(s.z[i,j]))))
    def strahl(s,gipfel,grad,z,weit=2500):
        """vom Gipfel aus in eine Himmelsrichtung hinunter, bis die Höhe erreicht ist"""
        i,j=s.rc(*gipfel);d=np.arange(0,weit/s.res,.5);P=np.stack([i-d*math.cos(math.radians(grad)),j+d*math.sin(math.radians(grad))]);h=ndi.map_coordinates(s.z,P,order=1,mode='nearest');t=np.flatnonzero(h<=z);x=int(t[0]) if len(t) else int(h.argmin());return (*s.ll(P[0,x],P[1,x]),int(round(float(h[x]))))
    def setzen(s,datei):
        """DATEI, alles wahlfrei, je Eintrag kann hinten eine Höhe oder "grat" stehen:
        {"grund":"...",
         "punkte":{"Name":[Breite,Länge], "Berg|Name":[...], "KENNUNG|Name":[Breite,Länge,Höhe]},     ein Wegpunkt oder Ort für alle Routen, für einen Berg oder für eine Route
         "orte":{"Name der Hütte":[Breite,Länge]},                                     nur der Ort, nicht der Wegpunkt gleichen Namens
         "routen":{"KENNUNG":{"punkte":[["Name",Breite,Länge],...],"enden":[Nummer des Punkts, an dem Abschnitt 1, 2 ... endet]}},   ganze Linie neu
         "richtung":{"KENNUNG":[Himmelsrichtung in Grad je Wegpunkt oder null]}}        vom Gipfel aus hinunter bis zur Höhe des Wegpunkts
        KENNUNG darf auch nur das Ende der Kennung sein, wenn es eindeutig ist. Ein zweiter Lauf mit derselben Datei ergibt dasselbe."""
        J=json.load(open(datei,encoding='utf8'));R=RC.recherche(s.K,True);alle={r['id']:(D,r) for D in R for r in D['routen']};soll={p['name']:p['z'] for D in R for p in (D.get('orte') or [])+[p for r in D['routen'] for p in r['wegpunkte']]}
        def id_(k):
            if k in alle:return k
            c=[i for i in alle if i.endswith(k) and not(alle[i][1].get('folgt') or alle[i][1].get('gleich_wie'))]
            if not c and any(i.endswith(k) for i in alle):raise SystemExit('Kennung %s ist nur ein Verweis auf eine andere Route (folgt), sie braucht keine Punkte. Zeile löschen, oder mit folgt_route {"KENNUNG": null} in der Konfig den Verweis aufheben'%k)
            if len(c)!=1:raise SystemExit('Kennung %s passt auf %s'%(k,c or 'keine Route'))
            return c[0]
        wo={}      # Name: {Berg: (Breite, Länge, Höhe)}
        for D in R:
            for p in (D.get('orte') or [])+[p for r in D['routen'] for p in r['wegpunkte']]:wo.setdefault(p['name'],{}).setdefault(D['name'],(p['lat'],p['lon'],p['z']))
        def bergweise(n,q):
            """Schlüssel und Höhe für einen Namen ohne Kennung. „Lager 1“ gibt es oft an mehreren Bergen: liegen sie in der Recherche über 5 km auseinander, gilt die Lage nur für den Berg, der am nächsten liegt"""
            if '|' in n:b,m=n.split('|',1);return [(n,wo[m][b][2])] if b in wo.get(m,{}) else []
            W=wo.get(n,{});e={b:float(np.hypot((v[0]-q[0])*111320,(v[1]-q[1])*111320*np.cos(np.radians(q[0])))) for b,v in W.items()}
            if len(W)<2 or max(np.hypot((v[0]-u[0])*111320,(v[1]-u[1])*111320*np.cos(np.radians(u[0]))) for v in W.values() for u in W.values())<=5000:return [(n,soll[n])] if n in soll else []
            k=min(e.values());L=[b for b in W if e[b]<=k+2000];print('   ',n[:60],'gibt es an',len(W),'Bergen, gesetzt nur für',', '.join(L),'(sonst „Berg|Name“ schreiben)');return [(b+'|'+n,W[b][2]) for b in L]
        B={};O={};N={}
        for n,q in J.get('punkte',{}).items():
            if '|' in n and n.split('|',1)[0] not in wo.get(n.split('|',1)[1],{}):k,m=n.split('|',1);k=id_(k);z=next((p['z'] for p in alle[k][1]['wegpunkte'] if p['name']==m),None);S=[(k+'|'+m,z)] if z is not None else []
            else:S=bergweise(n,q)
            if not S:raise SystemExit('Diesen Wegpunkt gibt es nicht: '+n)
            for n,z in S:x=s.stelle(q,z);B[n]=[x[0],x[1],z if abs(x[2]-z)<=20 else x[2]];print('  ',n[:70],'Soll',z,'gesetzt',x)
        for n,q in J.get('orte',{}).items():
            S=bergweise(n,q)
            if not S:raise SystemExit('Diesen Ort gibt es nicht: '+n)
            for n,z in S:x=s.stelle(q,None);O[n]=dict(lat=x[0],lon=x[1],z=x[2]);print('  Ort',n[:60],'Soll',z,'gesetzt',x)
        for k,G in J.get('richtung',{}).items():
            k=id_(k);D,r=alle[k];g=next((g for g in s.K['gipfel'] if g.get('id')==D['ziel']),D);t=[]
            for p,w in zip(r['wegpunkte'],G):
                if w is None:continue
                x=s.strahl((g['lat'],g['lon']),w,p['z']);B[k+'|'+p['name']]=[x[0],x[1],p['z'] if abs(x[2]-p['z'])<60 else x[2]];t.append('%d:%d'%(p['z'],x[2]))
            print('  ',r['name'][:50],' '.join(t))
        for k,e in J.get('routen',{}).items():
            k=id_(k);ab=alle[k][1]['abschnitte'];P=[]
            for n,*q in e['punkte']:x=s.stelle(q);P.append([n or 'Punkt auf %d m'%x[2],*x])
            en=[P[i][3] for i in e.get('enden',[])]
            if en and len(en) not in(len(ab)-1,len(ab)):raise SystemExit('%s: %d Enden bei %d Abschnitten %s'%(k,len(en),len(ab),[a['name'] for a in ab]))
            if not en:      # keine Enden angegeben: die alten Höhen der Abschnitte zwischen den gleichnamigen Punkten umrechnen
                alt={w['name']:w['z'] for w in alle[k][1]['wegpunkte']};pa=[(alt[p[0]],p[3]) for p in P if p[0] in alt]
                if len(pa)<2 or any(b[0]<=a[0] for a,b in zip(pa,pa[1:])):raise SystemExit('%s: ohne "enden" müssen mindestens zwei Punkte heißen wie in der Recherche und steigen'%k)
                en=[int(round(v)) for v in np.interp([a['bis_z'] for a in ab],[v[0] for v in pa],[v[1] for v in pa])]
            N[k]=dict(punkte=P,enden=en[:len(ab)-1]);print('  ',alle[k][1]['name'][:50],[p[3] for p in P],'Enden',en)
        def tun(c):
            for n,v in (('wegpunkte_berichtigt',B),('orte_korrektur',O),('wegpunkte_neu',N)):
                if v:c.setdefault(n,{}).update(v)
            if J.get('grund'):c['wegpunkte_grund']=J['grund']
        s.konfig_aendern(tun)
    # ---------- Wege aus der Landkarte ----------
    def weg(s,P,frei=False):
        """günstigster Weg durch die Punkte: Wege der Landkarte sind am billigsten, steiles Gelände ist teuer"""
        from skimage.graph import MCP_Geometric
        from skimage.draw import line
        if not hasattr(s,'_w'):s._w=[np.array([s.rc(*v) for v in w['linie']]) for w in s.osm()['wege'] if w.get('art') in('path','via_ferrata','track','bridleway','steps','footway','service','unclassified')]
        p=np.array([s.rc(*q) for q in P]);r=800/s.res;a=np.maximum(np.floor(p.min(0)-r),0).astype(int);b=np.minimum(np.ceil(p.max(0)+r),s.z.shape).astype(int);Z=np.array(s.z[a[0]:b[0],a[1]:b[1]]);gy,gx=np.gradient(Z,float(s.res));C=4+22*np.clip(np.hypot(gx,gy)-.5,0,None)**2
        for l in [] if frei else s._w:
            if (l.max(0)<a).any() or (l.min(0)>b).any():continue
            for u,v in zip(l[:-1],l[1:]):y,x=line(*np.rint(u-a).astype(int),*np.rint(v-a).astype(int));m=(y>=0)&(x>=0)&(y<Z.shape[0])&(x<Z.shape[1]);C[y[m],x[m]]=1
        out=[]
        for u,v in zip(p[:-1],p[1:]):u,v=(tuple(np.clip(np.rint(q-a).astype(int),0,np.array(Z.shape)-1)) for q in (u,v));M=MCP_Geometric(C);M.find_costs([u],[v]);w=M.traceback(v);out+=w if not out else w[1:]
        w=np.array(out);return w+a,Z[w[:,0],w[:,1]]
    def _teile(s,w,h,x,y,drin,eng,hoch):
        """Zwischenpunkte, wo der Weg mehr als eng Meter neben der geraden Linie liegt oder die Höhe nicht passt"""
        if y-x<2:return
        u,v=w[x].astype(float),w[y].astype(float);d=v-u;ll=np.hypot(*d)+1e-9;q=w[x+1:y]-u;t=s._s;g=np.abs(q[:,0]*d[1]-q[:,1]*d[0])/ll*s.res/eng+np.abs(h[x+1:y]-np.interp(t[x+1:y],[t[x],t[y]],[h[x],h[y]]))/hoch
        if g.max()>1:k=x+1+int(np.argmax(g));drin.setdefault(k,None);s._teile(w,h,x,k,drin,eng,hoch);s._teile(w,h,k,y,drin,eng,hoch)
    def _lagedatei(s):
        f=RC.lagedatei(s.K);J=dict(waende={},gipfel={},orte={},punkte={},routen={})
        if os.path.exists(f):J.update(json.load(open(f,encoding='utf8')))
        ziel=RC.schreibdatei(s.K,'lage');return J,lambda:open(ziel,'w',encoding='utf8').write(json.dumps(J,ensure_ascii=False,indent=0,separators=(',',':')))
    def wege(s,datei):
        J,ab=s._lagedatei();V={r['id']:r['wegpunkte'] for D in RC.recherche(s.K,True) for r in D['routen']}
        for n,e in json.load(open(datei,encoding='utf8')).items():
            W=V[n];P=e['p'];w,h=s.weg([q[1:3] for q in P],e.get('frei'));s._s=np.r_[0,np.cumsum(np.hypot(*np.diff(w,axis=0).T))*s.res];pos={};k=0
            for q in P:
                k=k+int(np.argmin(((w[k:]-np.array(s.rc(*q[1:3])))**2).sum(1)))
                if q[0] is not None:pos[q[0]]=k
            if 0 not in pos or len(W)-1 not in pos:raise SystemExit('%s: der erste und der letzte Wegpunkt (0 und %d) brauchen eine Lage'%(n,len(W)-1))
            fest=sorted(pos)
            for i in range(len(W)):      # Wegpunkte ohne bekannte Lage kommen dorthin, wo der Weg ihre Höhe erreicht
                if i in pos:continue
                u=max(q for q in pos if q<i);v=min(q for q in fest if q>i);a,b=pos[u],pos[v];m=np.arange(a+1,b);soll=a+(b-a)*(i-u)/(v-u);pos[i]=int(m[np.argmin(np.abs(h[m]-W[i]['z'])+np.abs(m-soll)*.02)])
            Q=[(pos[i],i) for i in sorted(pos)];assert all(x[0]<y[0] for x,y in zip(Q,Q[1:])),(n,Q);drin={a:i for a,i in Q}
            for x,y in zip(Q,Q[1:]):s._teile(w,h,x[0],y[0],drin,e.get('eng',18),45)
            J['routen'][n]=dict(punkte=[[drin[k],*s.ll(*w[k])] for k in sorted(drin)],grund=e.get('grund','Der Weg folgt den Wegen aus OpenStreetMap und dem günstigsten Gelände.'))
            for q in e.get('auch',[]):J['routen'][q]=J['routen'][n]
            print(n,'Punkte',len(drin),'Länge',round(s._s[-1]),'Höhen',[(W[i]['z'],round(float(h[a]))) for a,i in Q])
        ab()
    def zustiege(s):
        """Zustieg jeder Wandroute vom letzten Punkt davor bis zum Wandfuß, höchstens 40 m neben dem gefundenen Weg"""
        J,ab=s._lagedatei();[e.pop('zustieg',None) for e in J['routen'].values()];ab();fertig={}
        for D in RC.recherche(s.K):
            for r in D['routen']:
                e=J['routen'].get(r['id'])
                if not e or 'wand' not in e or not e.get('fuss',1):continue
                f=e.get('fuss',1);a,b=[(r['wegpunkte'][q]['lat'],r['wegpunkte'][q]['lon']) for q in (f-1,f)]
                if (a,b) not in fertig:w,h=s.weg([a]+[tuple(q) for q in e.get('ueber',[])]+[b]);s._s=np.r_[0,np.cumsum(np.hypot(*np.diff(w,axis=0).T))*s.res];d={};s._teile(w,h,0,len(w)-1,d,40,60);fertig[a,b]=[list(s.ll(*w[m])) for m in sorted(d)];print(r['name'][:60],'Zustieg',round(s._s[-1]),'m')
                e['zustieg']=fertig[a,b]
        ab()
if __name__=='__main__':
    print('ACHTUNG: Keine Webseiten öffnen (kein WebFetch, WebSearch, Browser), jede müsste der Auftraggeber von Hand erlauben. Unklares mit OpenStreetMap und Gelände klären, als geschätzt kennzeichnen, weiterbauen.',file=sys.stderr,flush=True)
    if len(sys.argv)<3:raise SystemExit(__doc__)
    k,was,x=sys.argv[1],sys.argv[2],sys.argv[3:];o=[v for v in x if v in('fertig','bild','setzen','leer')];x=[v for v in x if v not in o]
    if was=='rechnen':import wegpunkte;wegpunkte.rechnen(laden.schluessel(k))
    elif was=='pruefen':import subprocess;K=laden.konfig(k);sys.exit(subprocess.call([sys.executable,os.path.join(os.path.dirname(os.path.abspath(__file__)),'lagepruefung.py'),os.path.join(laden.MASSIVE,K['ordner'])]))
    elif was=='wand':import wandblick;s=laden.arbeit(k)+'lage/';os.makedirs(s,exist_ok=True);wandblick.pruefbild(k,x[0],s+x[0]+'.png','leer' in o);print(s+x[0]+'.png')
    else:
        s=Lagen(k)
        if was=='liste':s.liste(x[0] if x else None)
        elif was=='karte':s.karte(x,'fertig' in o,'bild' in o)
        elif was=='gipfel':s.gipfel('setzen' in o)
        elif was=='wege':s.wege(x[0])
        elif was=='zustiege':s.zustiege()
        elif was=='setzen':s.setzen(x[0])
        else:raise SystemExit(__doc__)
