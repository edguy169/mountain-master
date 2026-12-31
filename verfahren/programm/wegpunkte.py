"""Legt die Routen der Recherche auf das wirkliche Gelände. Bedienung: python3 lagen.py KARTE rechnen
Viele Wegpunkte sind in der Recherche nur zwischen Hütte und Gipfel auf einer geraden Linie geschätzt. Ein Grat ist aber krumm, der Punkt läge dann neben dem Grat in der Flanke.
1. Benannte Hütten, Scharten und Gipfel bekommen ihre Lage aus OpenStreetMap (gleicher Name, höchstens 2,5 km weit, Höhe passt auf 60 m).
2. Zwischen diesen festen Punkten sucht sich jede Route ihren Weg auf dem Gelände: in Gratabschnitten auf dem Grat, in Rinnen in der Rinne, auf Gletschern und Wegen flach, in Wänden gerade und nah an der
   Linie der Recherche. Welche Art gilt, sagt der Abschnitt der Recherche für diese Höhe.
3. Die übrigen Wegpunkte rücken auf diesem Weg an die Stelle mit ihrer Höhe. Punkte des Wegs dazwischen kommen als Zwischenpunkte dazu (zwischen: true), damit die Linie dem Grat folgt.
Die Recherche bleibt, wie sie ist. Das Ergebnis liegt in konfig/wegpunkte_SCHLUESSEL.json, recherche.py liest es.
Punkte von Hand in der Konfig: wegpunkte_korrektur (Name, z, lat, lon, grund), wegpunkte_richtung (ziel, name, richtung in Grad, art grat oder wand, route, grund), wegpunkte_einfuegen, wegpunkte_genau (Ziele, die bleiben)."""
import sys,os,json,math,re,unicodedata,numpy as np,cv2
from scipy import ndimage as ndi
from skimage.graph import MCP_Geometric
from laden import konfig,arbeit
from recherche import dateien,einfuegen,schreibdatei
from pyproj import Transformer
LEICHT=('Leichtester Weg','Üblicher Abstieg','Leichteste Route','Abstieg ')
GRAT=('Felsgrat','Firngrat');RINNE=('Rinne','Kamin');FLACH=('Weg und Geröll','Flacher Gletscher','Gletscherbruch','Firnhang','Randkluft')
FUELL=set('von vom zur zum der die das des den dem am im an auf bei und mit unter über gipfel beginn ende fuß einstieg ausstieg hütte cabane rifugio refuge bivouac biwak bivacco capanna de la le du di del della l d ca'.split())
def norm(s):
    s=re.sub(r'\(.*?\)','',s);s=unicodedata.normalize('NFKD',s.replace('ß','ss')).encode('ascii','ignore').decode().lower();return re.findall(r'[a-z0-9]+',s)
def schluessel(s):return [w for w in norm(s) if w not in FUELL]
class Gelaende:
    def __init__(s,nr):
        s.K=konfig(nr);A=arbeit(nr);g=json.load(open(A+'gitter.json'));Z=np.load(A+'z.npy',mmap_mode='r');s.T=Transformer.from_crs(4326,s.K['epsg'],always_xy=True);s.TI=Transformer.from_crs(s.K['epsg'],4326,always_xy=True)
        f=max(1,int(round(10/s.K['res'])));h,w=Z.shape[0]//f,Z.shape[1]//f;z=np.empty((h,w),'f4')
        for r in range(0,h,1000):q=np.asarray(Z[f*r:f*min(r+1000,h),:f*w]);z[r:r+1000]=q.reshape(-1,f,w,f).mean((1,3))
        s.z=z;s.x0,s.y1,s.r=g['ziel'][2],g['ziel'][5],float(f*s.K['res'])
    def ij(s,la,lo):x,y=s.T.transform(lo,la);return int((s.y1-y)/s.r),int((x-s.x0)/s.r)
    def ll(s,i,j):lo,la=s.TI.transform(s.x0+(j+.5)*s.r,s.y1-(i+.5)*s.r);return round(la,6),round(lo,6)
def benannt(G,osm):
    L=[]
    for p in osm['punkte']:
        if not p.get('name'):continue
        art='gipfel' if p.get('natural')=='peak' else 'scharte' if p.get('natural')=='saddle' or p.get('mountain_pass')=='yes' else 'huette' if p.get('tourism') in('alpine_hut','wilderness_hut','hotel','guest_house') else 'ort' if p.get('place') else None
        if art:
            for n in re.split(r' ?[/;–] ?| - ',p['name'])+([p['name:de']] if p.get('name:de') else [])+([p['alt_name']] if p.get('alt_name') else []):L.append((set(schluessel(n)),art,p['la'],p['lo'],n))
    return [l for l in L if l[0]]
def finde(G,L,name,la,lo,z):
    """OSM-Punkt gleichen Namens. Alle Wörter des OSM-Namens stehen im Namen des Wegpunkts, und der Wegpunkt sagt nicht „unter“, „Fuß“ oder „Mitte“"""
    w=set(schluessel(name));low=name.lower();typ=None
    if not w or re.search(r'fuß|unter |mitte|beginn|über |nach |vor |gletscher|zum |richtung|schulter|wand|flanke|höhe|grat[ ,]|grat$|kurz|ausstieg|einstieg|querung|südlich|nördlich|östlich|westlich|sattel am|bergstation|couloir|rinne|sporn|rippe|pfeiler|randkluft',low):return None
    if re.search(r'hütte|cabane|rifugio|refuge|biwak|bivacco|bivouac|capanna|hotel|haus',low):typ=('huette',)
    elif re.search(r'joch|col|pass|sattel|scharte|colle|lücke|gabel|fenêtre|bocchetta',low):typ=('scharte',)
    best=None
    for q,art,a,o,n in L:
        if typ and art not in typ:continue
        if not (q<=w and (len(q)>=len(w)*.5)):continue
        if typ!=('huette',) and typ is None and art=='huette':continue
        i,j=G.ij(a,o)
        if not(5<i<G.z.shape[0]-5 and 5<j<G.z.shape[1]-5):continue
        i0,j0=G.ij(la,lo);d=math.hypot(i-i0,j-j0)*G.r;dz=abs(float(G.z[i-2:i+3,j-2:j+3].max() if art=='gipfel' else G.z[i,j])-z)
        if d>(6000 if typ==('huette',) and q==w else 2500) or dz>60:continue      # eine Hütte mit genau diesem Namen gilt auch, wenn die Lage in der Recherche weit daneben liegt
        k=d+dz*8-len(q)*200
        if best is None or k<best[0]:best=(k,a,o,n,d,dz)
    return best
def rechnen(nr):
    G=Gelaende(nr);osm=json.load(open(arbeit(nr)+'osm.json'));L=benannt(G,osm);RE=[D for _,D in dateien(G.K)[0]];aus={};bericht=[];gip={}
    kg={g['id']:g for g in G.K['gipfel']};korr={(q['name'],q.get('z')):q for q in G.K.get('wegpunkte_korrektur',[])}
    einfuegen(G.K,RE,True);korr.update({(q['name'],q['z']):q for q in G.K.get('wegpunkte_einfuegen',[]) if q.get('anker')})
    def gipfelpunkt(la,lo,z,weit=45):
        i,j=G.ij(la,lo);a=G.z[i-weit:i+weit+1,j-weit:j+weit+1];yy,xx=np.indices(a.shape);d=np.hypot(yy-weit,xx-weit)*G.r;k=np.where(np.abs(a-z)<=25,d+np.maximum(z-a,0)*12,1e9);
        if k.min()>=1e9:return i,j
        q=np.unravel_index(k.argmin(),k.shape);return i-weit+int(q[0]),j-weit+int(q[1])
    fest={}      # (Name, Höhe) -> Zelle, für alle Dateien des Stücks
    for D in RE:
        zg=kg[D['ziel']]
        for r in D['routen']:
            if not r['wegpunkte']:continue      # Route ohne Linie
            p=r['wegpunkte'][-1]
            if abs(p['z']-D['hoehe'])<=12 and min(abs(p['lat']-D['lat'])+abs(p['lon']-D['lon']),abs(p['lat']-zg['lat'])+abs(p['lon']-zg['lon']))<5e-3:fest[(p['name'],p['z'])]=gipfelpunkt(zg['lat'],zg['lon'],zg['z'],12)
    # Himmelsrichtung (Konfig wegpunkte_richtung, mit Grund): der Punkt kommt auf die Seite, die der Name der Route nennt. wand: vom Gipfel aus in dieser Richtung bis zur Höhe des Punkts. grat: dort auf den ausgeprägtesten Grat
    seite={};hand=set(G.K.get('wegpunkte_neu',{}))
    def richtung(zg,z,az,grat):
        i,j=gipfelpunkt(zg['lat'],zg['lon'],zg['z'],12);w=300;a=G.z[i-w-6:i+w+7,j-w-6:j+w+7];t=(a-cv2.blur(a,(13,13)))[6:-6,6:-6];a=a[6:-6,6:-6];yy,xx=np.indices(a.shape);dy,dx=w-yy,xx-w;d=np.hypot(dx,dy)*G.r;ab=np.abs((np.degrees(np.arctan2(dx,dy))-az+180)%360-180)
        if grat:k=np.abs(a-z)*6-np.clip(t,-5,25)*14+d*.12+ab*3+np.where((ab>28)|(d<25),1e6,0)
        else:k=np.maximum(np.abs(a-z)-6,0)*20+d*.25+ab*4+np.where((ab>25)|(d<15),1e6,0)
        q=np.unravel_index(k.argmin(),k.shape);return i-w+int(q[0]),j-w+int(q[1])
    for q in G.K.get('wegpunkte_richtung',[]):
        for D in RE:
            if not D['ziel'].endswith(q['ziel']):continue
            for r in D['routen']:
                for p in r['wegpunkte']:
                    if p['name']==q['name'] and q.get('route','') in r['name']:seite[(r['id'],p['name'],p['z'])]=richtung(kg[D['ziel']],p['z'],q['richtung'],q['art']=='grat')
    # Dasselbe von selbst (seit 25.12.2026): Nennt der Name der Route eine einzige Himmelsrichtung und liegt ein Wegpunkt unter dem Gipfel auf einer anderen Seite, rückt er dorthin. Abschalten mit "richtung_selbst": false
    selbst=[]
    if G.K.get('richtung_selbst',True) and not os.environ.get('MM_OHNE_RICHTUNG'):
        from lagepruefung import richtungen,diff
        for D in RE:
            zg=kg.get(D['ziel'])
            if not zg or D['ziel'] in G.K.get('wegpunkte_genau',[]):continue
            gi,gj=gipfelpunkt(zg['lat'],zg['lon'],zg['z'],12)
            for r in D['routen']:
                wp=r['wegpunkte'];Li=richtungen(r['name'])
                if len(wp)<3 or len(Li)!=1 or r['id'] in hand or (wp[-1]['name'],wp[-1]['z']) not in fest:continue
                az,art,_=Li[0]
                for p in wp[:-1]:
                    if p.get('zwischen') or (r['id'],p['name'],p['z']) in seite or p.get('genau')=='belegt':continue
                    i,j=G.ij(p['lat'],p['lon']);w=math.hypot(i-gi,j-gj)*G.r;tief=zg['z']-p['z']
                    if not 25<tief<=900 or w>2600 or tief/max(w,1)<.35:continue      # nur die Wand selbst, nicht der Zustieg
                    if diff(math.degrees(math.atan2(j-gj,gi-i)),az)<=60:continue
                    try:c=richtung(zg,p['z'],az,art=='grat')
                    except (ValueError,IndexError):continue
                    if abs(float(G.z[c])-p['z'])<=40:seite[(r['id'],p['name'],p['z'])]=c;selbst.append((D['name'],r['name'][:50],p['name'],p['z'],az))
    print('auf die Seite gerückt, die der Name nennt: %d Punkte in %d Routen'%(len(selbst),len({q[1] for q in selbst})))
    fehlt=[(q['ziel'],q['name']) for q in G.K.get('wegpunkte_richtung',[]) if not any(k[1]==q['name'] for k in seite)]
    if fehlt:print('ohne Treffer in der Recherche',fehlt)
    for D in RE:
        for p in [p for r in D['routen'] for p in r['wegpunkte']]+(D.get('orte') or []):
            k=(p['name'],p['z'])
            if k in fest:continue
            b=G.K.get('wegpunkte_berichtigt',{});b=b.get(D['name']+'|'+p['name']) or b.get(p['name'])      # von Hand berichtigte Hütte oder Scharte gilt auch als Start der Routen (seit 25.12.2026)
            if b:
                c=G.ij(b[0],b[1])
                if 5<c[0]<G.z.shape[0]-5 and 5<c[1]<G.z.shape[1]-5:fest[k]=c;continue
            if (p['name'],p['z']) in korr or (p['name'],None) in korr:q=korr.get(k) or korr[(p['name'],None)];fest[k]=G.ij(q['lat'],q['lon']);continue
            f=finde(G,L,p['name'],p['lat'],p['lon'],p['z'])
            if f:fest[k]=G.ij(f[1],f[2]);bericht.append((D['name'],p['name'],p['z'],'OSM '+f[3],round(f[4]),round(f[5])));continue
            i,j=G.ij(p['lat'],p['lon'])
            if p.get('genau')=='belegt' and 0<=i<G.z.shape[0] and 0<=j<G.z.shape[1] and abs(float(G.z[i,j])-p['z'])<=40:fest[k]=(i,j)
    gesetzt=dict(fest);n_alt=0;schlecht=[]
    def holen(p):      # gleicher Name und gleiche Höhe heißt nur derselbe Punkt, wenn auch die Lage der Recherche in der Nähe liegt („Wandmitte“ gibt es an mehreren Wänden)
        c=gesetzt.get((p['name'],p['z']))
        if c is None or (p['name'],p['z']) in fest:return c
        i,j=G.ij(p['lat'],p['lon']);return c if math.hypot(i-c[0],j-c[1])*G.r<=450 else None
    ordn=sorted([(({'A':0,'B':1,'C':2}[r['stufe']],0 if r.get('linie_art')=='grat' else 1),D,r) for D in RE for r in D['routen'] if r['wegpunkte']],key=lambda q:q[0])
    for _,D,r in ordn:
        if D['ziel'] in G.K.get('wegpunkte_genau',[]):continue      # Recherche liegt schon auf wenige Meter genau auf dem Gelände (Campanile Basso)
        if not r['wegpunkte']:continue      # Route ohne Lage in der Recherche
        weg_=[p['name'] for p in r['wegpunkte'] for c_ in [G.ij(p['lat'],p['lon'])] if not(0<=c_[0]<G.z.shape[0] and 0<=c_[1]<G.z.shape[1]) and (p['name'],p['z']) not in fest]
        if weg_:print('bleibt wie in der Recherche, Punkte außerhalb der Karte:',D['name'],r['name'],weg_[:4]);continue      # Anmarsch von weit her (Sankaber am Ras Dashen), sonst Abbruch
        wp=r['wegpunkte'];zs=[p['z'] for p in wp];n=len(wp);cells=[seite.get((r['id'],p['name'],p['z'])) or holen(p) for p in wp]
        # Wendepunkte (zwischendurch mehr als 40 m bergab) brauchen einen Platz, sonst findet der Weg sie nicht: nächste Stelle mit ihrer Höhe, auf Graten auf dem Grat
        def nahe(p,grat,weit=80):
            i0_,j0_=G.ij(p['lat'],p['lon']);i=min(max(i0_,weit+10),G.z.shape[0]-weit-11);j=min(max(j0_,weit+10),G.z.shape[1]-weit-11);a=G.z[i-weit-10:i+weit+11,j-weit-10:j+weit+11];t=(a-cv2.blur(a,(11,11)))[10:-10,10:-10];a=a[10:-10,10:-10];yy,xx=np.indices(a.shape);d=np.hypot(yy-weit+i-i0_,xx-weit+j-j0_)*G.r;k=d+np.maximum(np.abs(a-p['z'])-6,0)*15-(np.clip(t,0,12)*25 if grat else 0);q=np.unravel_index(k.argmin(),k.shape);return i-weit+int(q[0]),j-weit+int(q[1])
        gratroute=r.get('linie_art')=='grat'
        def umweg(c,i):      # der Punkt auf dem Grat darf kein Umweg zwischen seinen Nachbarn sein, sonst ist es ein anderer Grat
            v=G.ij(wp[i-1]['lat'],wp[i-1]['lon']) if cells[i-1] is None else cells[i-1];h=G.ij(wp[i+1]['lat'],wp[i+1]['lon']) if cells[i+1] is None else cells[i+1];q=lambda a,b:math.hypot(a[0]-b[0],a[1]-b[1])*G.r
            return q(v,c)+q(c,h)<=1.25*q(v,h)+100
        for i in range(n):
            wende=0<i<n-1 and ((zs[i]-zs[i-1]>40 and zs[i]-zs[i+1]>40) or (zs[i-1]-zs[i]>40 and zs[i+1]-zs[i]>40))
            if cells[i] is None and (i in(0,n-1) or wende):cells[i]=nahe(wp[i],i>0 and gratroute)
            # passt die Höhe an der Stelle der Recherche schon (außer auf Graten und in Wänden, dort zählt die Form), bleibt der Punkt, wo er ist. Sonst sucht sich ein Weg über einen Gletscher bis zu 4 km daneben eine flachere Linie
            if cells[i] is None and r.get('linie_art') not in('grat','wand','pfeiler','rinne'):
                c=G.ij(wp[i]['lat'],wp[i]['lon'])
                if 0<=c[0]<G.z.shape[0] and 0<=c[1]<G.z.shape[1] and abs(float(G.z[c])-zs[i])<=25:cells[i]=c;gesetzt.setdefault((wp[i]['name'],wp[i]['z']),c)
            # Einstieg einer Wandroute: bleibt auf der Seite des Berges, die die Recherche nennt (höchstens 250 m daneben), sonst läuft der Weg von der Hütte geradewegs durch die falsche Wand
            if cells[i] is None and 0<i<n-1 and not gratroute and r.get('linie_art') in('wand','pfeiler','rinne') and not any(cells[q] is not None for q in range(1,i)) and any(max(ab['fels'] or 0,ab.get('eis') or 0)>=3 and abs(ab['von_z']-zs[i])<=70 for ab in r['abschnitte']):
                c=nahe(wp[i],False,25)
                if abs(float(G.z[c])-zs[i])<=30:cells[i]=c;gesetzt.setdefault((wp[i]['name'],wp[i]['z']),c)
            # Wo ein Abschnitt auf dem Grat beginnt oder endet, liegt der Punkt auf dem Grat (höchstens 200 m neben der Recherche), sonst läuft der Zustieg im flachen Gelände daneben hoch und quert erst oben hinüber
            if cells[i] is None and gratroute and any(ab['baustein'] in GRAT and min(abs(ab['von_z']-zs[i]),abs(ab['bis_z']-zs[i]))<=70 for ab in r['abschnitte']):
                c=nahe(wp[i],True,20)
                if abs(float(G.z[c])-zs[i])<=25 and float(G.z[c])-float(G.z[c[0]-5:c[0]+6,c[1]-5:c[1]+6].mean())>=4 and umweg(c,i):cells[i]=c;gesetzt.setdefault((wp[i]['name'],wp[i]['z']),c)
        anker=[i for i in range(n) if cells[i] is not None];weg_ges=[]
        for a,b in zip(anker,anker[1:]):
            P=[G.ij(wp[q]['lat'],wp[q]['lon']) for q in range(a+1,b)];Q=[cells[a]]+P+[cells[b]];rd=110 if b-a>1 or gratroute else 60
            i0,i1,j0,j1=min(q[0] for q in Q)-rd,max(q[0] for q in Q)+rd+1,min(q[1] for q in Q)-rd,max(q[1] for q in Q)+rd+1;i0,j0=max(i0,8),max(j0,8);i1,j1=min(i1,G.z.shape[0]-8),min(j1,G.z.shape[1]-8);z=G.z[i0-8:i1+8,j0-8:j1+8]
            gy,gx=np.gradient(z,G.r);st=np.degrees(np.arctan(np.hypot(gx,gy)));t=z-cv2.blur(z,(11,11));z,st,t=[v[8:-8,8:-8] for v in (z,st,t)]
            m=np.zeros(z.shape,'u1');cv2.polylines(m,[np.array([[q[1]-j0,q[0]-i0] for q in Q],np.int32).reshape(-1,1,2)],False,1,1);d=ndi.distance_transform_edt(m==0)*G.r
            zl,zh=min(zs[a],zs[b]),max(zs[a],zs[b]);auf=zs[b]>=zs[a];k=np.ones(z.shape,'f4');nahw=np.zeros(z.shape,bool)
            for ab in r['abschnitte']:      # Kosten je Höhe nach dem Abschnitt der Recherche
                bs=ab['baustein'];lo_,hi_=sorted((ab['von_z'],ab['bis_z']));m_=(z>=lo_-5)&(z<hi_+5);schwer=max(ab['fels'] or 0,ab.get('eis') or 0)>=3
                if bs in GRAT or (gratroute and bs not in FLACH and bs not in RINNE):c=1+7*np.exp(-np.clip(t,-4,30)/4)*(1 if bs in GRAT else .6)
                elif bs in RINNE:c=1+4*np.exp(np.clip(t,-30,4)/4)
                elif bs in FLACH and not schwer:c=1+(st/28)**3
                else:c=1+np.clip(35-st,0,35)/20
                k[m_]=c[m_]
                if schwer and r.get('linie_art') in('wand','pfeiler') and bs not in GRAT:nahw[m_]=True      # in einer Wand liegen viele Routen nah nebeneinander: nah an der Linie der Recherche bleiben, sonst laufen alle in derselben günstigsten Spur zusammen
            breit=450. if gratroute else 170. if r.get('linie_art') in('wand','pfeiler','rinne') else 300.
            k+=np.minimum((d/np.where(nahw,40.,breit))**2,30)+np.clip(np.maximum(zl-15-z,z-zh-15),0,200)/6
            m_=MCP_Geometric(k.astype('f8'));m_.find_costs([(cells[a][0]-i0,cells[a][1]-j0)],[(cells[b][0]-i0,cells[b][1]-j0)]);w=[(p[0]+i0,p[1]+j0) for p in m_.traceback((cells[b][0]-i0,cells[b][1]-j0))]
            zw=np.array([float(G.z[p]) for p in w]);q0=0;idx=[]
            for q in range(a+1,b):      # Wegpunkte dazwischen an die Stelle ihrer Höhe
                s=zw[q0:]-zs[q];x=np.flatnonzero(s[:-1]*s[1:]<=0);i_,j_=G.ij(wp[q]['lat'],wp[q]['lon']);u=q0+int(min(x,key=lambda o:math.hypot(w[q0+o][0]-i_,w[q0+o][1]-j_))) if len(x) else q0+int(np.argmin(np.abs(s)));idx.append(u);q0=u;cells[q]=w[u];nm=(wp[q]['name'],wp[q]['z']);gesetzt.setdefault(nm,w[u]);i_,j_=G.ij(wp[q]['lat'],wp[q]['lon']);bericht.append((D['name'],wp[q]['name'],wp[q]['z'],r['name'][:40],round(math.hypot(i_-w[u][0],j_-w[u][1])*G.r),round(abs(zw[u]-zs[q]))))
            ecken=[0]+idx+[len(w)-1]
            for e,(u,v) in enumerate(zip(ecken,ecken[1:])):
                q=a+e;weg_ges.append((q,None));l=np.array(w[u:v+1])
                if len(l)>4:      # vereinfachen auf 12 m, höchstens 150 m auseinander
                    s=cv2.approxPolyDP(l.reshape(-1,1,2).astype(np.int32)[:,:,::-1],1.2,False).reshape(-1,2)[:,::-1];pos=[int(np.flatnonzero((l==p).all(1))[0]) for p in s];pos=sorted(set(pos)|{0,len(l)-1});voll=[]
                    for x,y in zip(pos,pos[1:]):
                        voll.append(x);n_=int((y-x)//15);voll+=[x+(y-x)*g//(n_+1) for g in range(1,n_+1)]
                    for x in sorted(set(voll)-{0}):
                        if x*G.r>=25 and (len(l)-1-x)*G.r>=25:weg_ges.append((q,tuple(int(o) for o in l[x])))
        weg_ges.append((n-1,None));P=[];zmin_=None
        for q,c in weg_ges:
            if c is None:la,lo=G.ll(*cells[q]);P.append(dict(wp[q],lat=la,lon=lo))
            else:la,lo=G.ll(*c);P.append(dict(name=None,lat=la,lon=lo,z=round(float(G.z[c])),genau='geschätzt',zwischen=True))
        # höher als der nächste benannte Punkt oder tiefer als der letzte darf ein Zwischenpunkt nicht heißen, sonst wechselt der Abschnitt zu früh
        for x in range(len(P)):
            if P[x].get('zwischen'):
                v=next(P[y]['z'] for y in range(x,-1,-1) if not P[y].get('zwischen'));h=next(P[y]['z'] for y in range(x,len(P)) if not P[y].get('zwischen'));lo_,hi_=min(v,h),max(v,h);P[x]['z']=int(min(max(P[x]['z'],lo_),hi_)) if lo_-60<=P[x]['z']<=hi_+60 else P[x]['z']
        aus[r['id']]=P;dz=[abs(float(G.z[cells[q]])-zs[q]) for q in range(n)]
        if max(dz)>40:schlecht.append((D['name'],r['name'][:45],[(wp[q]['name'],zs[q],round(float(G.z[cells[q]]))) for q in range(n) if dz[q]>40]))
    orte={'%s|%s'%(k[0],k[1]):G.ll(*c) for k,c in gesetzt.items() if any(k==(o['name'],o['z']) for D in RE for o in D.get('orte',[]))}
    json.dump(dict(stand='gerechnet von lagen.py rechnen',routen=aus,orte=orte),open(schreibdatei(G.K,'wegpunkte'),'w',encoding='utf8'),ensure_ascii=False,separators=(',',':'))
    d=np.array([b[4] for b in bericht if not b[3].startswith('OSM')]);d=d if len(d) else np.zeros(1);print('Routen',len(aus),'Punkte aus OSM',sum(b[3].startswith('OSM') for b in bericht),'auf dem Weg gesetzt',len(d),'verschoben im Mittel %d m, 90 %% unter %d m'%(d.mean(),np.percentile(d,90)))
    print('Höhe passt nicht:');[print('  ',s) for s in schlecht];json.dump(bericht,open(arbeit(nr)+'wegpunkte_bericht.json','w'),ensure_ascii=False)
