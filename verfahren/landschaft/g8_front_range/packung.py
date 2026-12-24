"""Gepackte Kartendateien (Schritt 4c). Beschrieben in FORMAT.md am Ende.
Ein Modul für Verfahren, Prüfung und das Spiel in Python. Packen und Entpacken stehen nebeneinander, damit beides gleich bleibt.

felder.mmf    Spalten der Felder in Byteebenen, gzip. Entpackt genau die Bytes des alten felder.bin.
nachbarn.mmn  Paare als Differenzen in Byteebenen, gzip. Entpackt genau die Bytes des alten nachbarn.bin.
*.mmw (MMW3)  Wandnetze, Punkte als Differenzen in Byteebenen, gzip. Entpackt genau den alten Inhalt (MMW2).
*.mmk (MMK2)  Kacheln in Stufen: jede Stufe speichert nur, was sie zur Stufe darüber an Höhe dazugibt.
              Im groben Gelände ist das 0, dort zeigt die Ansicht die Höhe der groben Stufe. Feldnummern bleiben je Punkt wie bisher."""
import gzip,json,struct,math,os,numpy as np
KACHEL=512;LEER=0xFFFFFFFF

# ---------- Grundbausteine ----------
def ebenen(a):
    """Byteebenen: erst die niedrigsten Bytes aller Werte, dann die nächsten (packt viel besser als Wert für Wert)"""
    a=np.ascontiguousarray(a);k=a.dtype.itemsize;return np.ascontiguousarray(a.view('u1').reshape(-1,k).T).tobytes()
def aus_ebenen(b,n,typ,o=0):
    t=np.dtype(typ);k=t.itemsize;return np.frombuffer(b,'u1',n*k,o).reshape(k,n).T.copy().view(t).ravel()
def zz(d):
    """ganze Zahl mit Vorzeichen als kleine Zahl ohne Vorzeichen (0,-1,1,-2 ... wird 0,1,2,3 ...)"""
    d=np.asarray(d,np.int64);return (d<<1)^(d>>63)
def unzz(u):
    u=np.asarray(u,np.int64);return (u>>1)^-(u&1)
def d32(a,achse):
    """Differenz der 32-Bit-Muster entlang einer Achse, mit Überlauf wie in 32 Bit (verlustfrei auch für Kommazahlen)"""
    a=np.asarray(a).view(np.uint32).astype(np.int64);d=np.diff(a,axis=achse,prepend=0);return ((d+2**31)%2**32)-2**31
def s32(d,achse):
    return (np.cumsum(np.asarray(d,np.int64),axis=achse)%2**32).astype(np.uint32)

# ---------- Felder ----------
def felder_packen(roh,spalten,n):
    """roh: Bytes wie das alte felder.bin, spalten wie in felder.json. Rückgabe gzip-Bytes für felder.mmf"""
    T={'f4':'<u4','u1':'u1','u2':'<u2','u4':'<u4','i2':'<u2'};t=[b'MMF1'+struct.pack('<I',n)]
    for s in spalten:t.append(ebenen(np.frombuffer(roh,T[s['typ']],n,s['von'])))
    return gzip.compress(b''.join(t),9)
def felder_roh(ordner):
    """Bytes in der Reihenfolge von felder.json (wie das alte felder.bin), egal ob gepackt oder nicht"""
    if os.path.exists(os.path.join(ordner,'felder.mmf')):
        d=gzip.decompress(open(os.path.join(ordner,'felder.mmf'),'rb').read());assert d[:4]==b'MMF1';n=struct.unpack('<I',d[4:8])[0]
        fj=json.load(open(os.path.join(ordner,'felder.json'),encoding='utf8'));T={'f4':'<u4','u1':'u1','u2':'<u2','u4':'<u4','i2':'<u2'};o=8;out=bytearray(sum(n*int(s['typ'][1]) for s in fj['spalten']))
        for s in fj['spalten']:
            k=int(s['typ'][1]);a=aus_ebenen(d,n,T[s['typ']],o);out[s['von']:s['von']+n*k]=a.tobytes();o+=n*k
        return bytes(out)
    return open(os.path.join(ordner,'felder.bin'),'rb').read()
def felder(ordner):
    """alle Spalten als Zahlenreihen"""
    fj=json.load(open(os.path.join(ordner,'felder.json'),encoding='utf8'));b=felder_roh(ordner);n=fj['n']
    return {c['name']:np.frombuffer(b,'<'+c['typ'],n,c['von']) for c in fj['spalten']}

# ---------- Nachbarn ----------
SATZ=np.dtype([('a','<u4'),('b','<u4'),('l','<u2'),('dz','<i2')])
def nachbarn_packen(rec):
    """rec: Paare wie im alten nachbarn.bin (nach a, dann b sortiert). Rückgabe gzip-Bytes für nachbarn.mmn"""
    a=rec['a'].astype(np.int64);da=np.diff(a,prepend=0);assert (da>=0).all()
    t=[b'MMN1'+struct.pack('<I',len(rec)),ebenen(da.astype('<u4')),ebenen((rec['b'].astype(np.int64)-a).astype('<u4')),ebenen(rec['l'].astype('<u2')),ebenen(zz(rec['dz']).astype('<u2'))]
    return gzip.compress(b''.join(t),9)
def nachbarn(ordner):
    if os.path.exists(os.path.join(ordner,'nachbarn.mmn')):
        d=gzip.decompress(open(os.path.join(ordner,'nachbarn.mmn'),'rb').read());assert d[:4]==b'MMN1';m=struct.unpack('<I',d[4:8])[0];o=8
        da=aus_ebenen(d,m,'<u4',o);o+=4*m;db=aus_ebenen(d,m,'<u4',o);o+=4*m;l=aus_ebenen(d,m,'<u2',o);o+=2*m;dz=aus_ebenen(d,m,'<u2',o)
        r=np.zeros(m,SATZ);a=np.cumsum(da.astype(np.int64));r['a']=a;r['b']=a+db;r['l']=l;r['dz']=unzz(dz);return r
    return np.fromfile(os.path.join(ordner,'nachbarn.bin'),SATZ)
def nachbarn_roh(ordner):return nachbarn(ordner).tobytes()

# ---------- Wandnetze ----------
def mmw_packen(kopf,bloecke):
    """kopf: Liste der Netze wie in MMW2 (von zählt in den ungepackten Blöcken), bloecke: je Netz X, Y, gültig, Feld, Steilheit.
    X und Y als Differenz der Bitmuster zur Zeile darunter (erste Zeile zum linken Nachbarn), Feld zum linken Nachbarn. Verlustfrei."""
    P=[[] for _ in range(5)]
    for k,(X,Y,g,fe,st) in zip(kopf,bloecke):
        sh=(k['nv'],k['nu'])
        for i,a in ((0,X),(1,Y)):
            a=np.asarray(a,'<f4').reshape(sh);d=d32(a,0);d[0]=d32(a[0],0);P[i].append(zz(d).astype('<u4').ravel())
        P[2].append(np.asarray(g,'u1').ravel());P[3].append(zz(d32(np.asarray(fe,'<u4').reshape(sh),1)).astype('<u4').ravel());P[4].append(np.asarray(st,'u1').ravel())
    kj=json.dumps(kopf,ensure_ascii=False).encode()
    return gzip.compress(b'MMW3'+struct.pack('<I',len(kj))+kj+b''.join(ebenen(np.concatenate(p)) if p else b'' for p in P),9)
def mmw_roh(d):
    """entpackte Bytes einer Wandnetzdatei (MMW2 oder MMW3) als MMW2"""
    if d[:2]==b'\x1f\x8b':d=gzip.decompress(d)
    if d[:4]==b'MMW2':return d
    assert d[:4]==b'MMW3';l=struct.unpack('<I',d[4:8])[0];K=json.loads(d[8:8+l]);N=[k['nu']*k['nv'] for k in K];n=sum(N);o=8+l
    X=aus_ebenen(d,n,'<u4',o);o+=4*n;Y=aus_ebenen(d,n,'<u4',o);o+=4*n;G=np.frombuffer(d,'u1',n,o);o+=n;FE=aus_ebenen(d,n,'<u4',o);o+=4*n;ST=np.frombuffer(d,'u1',n,o)
    out=[d[:8+l].replace(b'MMW3',b'MMW2',1)];p=0
    for k,m in zip(K,N):
        sh=(k['nv'],k['nu']);dx=unzz(X[p:p+m]).reshape(sh);dy=unzz(Y[p:p+m]).reshape(sh)
        xa=np.empty(sh,np.uint32);ya=np.empty(sh,np.uint32)
        for a,dd in ((xa,dx),(ya,dy)):
            r0=s32(dd[0],0).astype(np.int64);dd=dd.copy();dd[0]=r0;a[:]=s32(dd,0)
        fe=s32(unzz(FE[p:p+m]).reshape(sh),1)
        out.append(xa.astype('<u4').tobytes()+ya.astype('<u4').tobytes()+G[p:p+m].tobytes()+fe.astype('<u4').tobytes()+ST[p:p+m].tobytes());p+=m
    return b''.join(out)

# ---------- Gelände in Stufen ----------
def hoch(P):
    """ganzzahlig bilinear auf das doppelt so feine Gitter: (m,n) wird (2m-1,2n-1). Die Ansicht rechnet genauso (app.js, hoch)"""
    P=P.astype(np.int64);m,n=P.shape;U=np.empty((2*m-1,2*n-1),np.int64);U[::2,::2]=P;U[::2,1::2]=(P[:,:-1]+P[:,1:]+1)>>1;U[1::2,::2]=(P[:-1]+P[1:]+1)>>1
    U[1::2,1::2]=(P[:-1,:-1]+P[:-1,1:]+P[1:,:-1]+P[1:,1:]+2)>>2;return U
def ausschnitt(a,X,Y,K=KACHEL):
    b=a[Y*K:Y*K+K+1,X*K:X*K+K+1];return np.pad(b,((0,K+1-b.shape[0]),(0,K+1-b.shape[1]))+((0,0),)*(a.ndim-2),mode='edge')
def mmk2(q,ids,z0,zs,eltern=None,X=0,Y=0):
    """eine Kachel. q: ganzzahlige Höhen der Kachel (513 mal 513, schon mit null gesetzten Stellen verrechnet, siehe stufen_schreiben),
    eltern: rekonstruierte Höhen der Elternkachel oder None für Stufe 0. Feldnummern wie bisher (u4 je Punkt, das packt gzip am besten)."""
    n=q.shape[0];fi=np.ascontiguousarray(ids,'<u4').tobytes()
    if eltern is None:
        d=q.astype(np.int64).copy();d[:,1:]=q[:,1:]-q[:,:-1];d[1:,0]=q[1:,0]-q[:-1,0];h=ebenen((d%65536).astype('<u2'));art=0
    else:
        h0=(X&1)*256;v0=(Y&1)*256;pr=hoch(eltern[v0:v0+257,h0:h0+257]);r=q.astype(np.int64)-pr;assert np.abs(r).max()<32768;h=ebenen(zz(r).astype('<u2'));art=1
    return gzip.compress(b'MMK2'+struct.pack('<HHff',n,art,z0,zs)+h+fi,6)
def kachel_lesen(d,eltern=None):
    """Bytes einer Kachel (MMK1 oder MMK2) zu ganzzahligen Höhen (513 mal 513), z0, zschritt, Feldnummern.
    Für MMK2 ab Stufe 1 braucht es die rekonstruierten Höhen der Elternkachel und die Lage (X, Y) in eltern=(q, X, Y)."""
    if d[:2]==b'\x1f\x8b':d=gzip.decompress(d)
    n,art,z0,zs=struct.unpack('<HHff',d[4:16])
    if d[:4]==b'MMK1':
        q=np.frombuffer(d,'<u2',n*n,16).reshape(n,n).astype(np.int64);q[:,0]=np.cumsum(q[:,0])%65536;q=np.cumsum(q,1)%65536
        return q,z0,zs,np.frombuffer(d,'<u4',n*n,16+2*n*n).reshape(n,n)
    assert d[:4]==b'MMK2';ids=np.frombuffer(d,'<u4',n*n,16+2*n*n).reshape(n,n)
    if art==0:
        q=aus_ebenen(d,n*n,'<u2',16).reshape(n,n).astype(np.int64);q[:,0]=np.cumsum(q[:,0])%65536;q=np.cumsum(q,1)%65536
    else:
        e,X,Y=eltern;h0=(X&1)*256;v0=(Y&1)*256;q=hoch(e[v0:v0+257,h0:h0+257])+unzz(aus_ebenen(d,n*n,'<u2',16)).reshape(n,n)
    return q,z0,zs,ids
class Kacheln:
    """liest Kacheln eines gespeicherten Massivs, die Elternkacheln werden dabei gemerkt"""
    def __init__(s,ordner,kopf=None):
        s.O=ordner;s.kopf=kopf or json.load(open(os.path.join(ordner,'massiv.json'),encoding='utf8'));s.q={}
    def roh(s,st,X,Y):
        k=(st,X,Y)
        if k in s.q:return s.q[k]
        d=gzip.decompress(open(os.path.join(s.O,'gelaende','%d_%d_%d.mmk'%k),'rb').read())
        el=None
        if d[:4]==b'MMK2' and struct.unpack('<H',d[6:8])[0]==1:el=(s.roh(st-1,X//2,Y//2)[0],X,Y)
        r=kachel_lesen(d,el)
        if st<len(s.kopf['pyramide']['stufen'])-1:s.q[k]=r      # die feinste Stufe ist niemandes Eltern
        return r
    def __call__(s,st,X,Y):
        q,z0,zs,ids=s.roh(st,X,Y);return z0+q*zs,ids

def stufen_zahl(nx,ny,KA=KACHEL):
    """Zahl der Stufen der Pyramide: Stufe 0 passt in höchstens 2 mal 2 Kacheln"""
    f0=1
    while math.ceil((nx-1)/f0/KA)>2 or math.ceil((ny-1)/f0/KA)>2:f0*=2
    return int(math.log2(f0))+1
UEBERGANG=float(os.environ.get("MM_UEBERGANG",100))      # Meter Übergang in der mittleren Stufe um alles Feine
GROB=2      # die grobe Stufe ist 2 hoch GROB mal gröber als das feinste Gitter (20 m bei 5 m), die mittlere doppelt so grob
def gelaende(O,z,ids,res,F=None,maske=None,dom=None,punkte=(),linien=(),da=None,bild=None,bild_bis=-1,bild_kb=1,immer=None):
    """Gelände in Stufen schreiben (Regeln in stufen_masken, Abweichung in stufen_bedarf). Rückgabe wie stufen_schreiben, dazu Anteile fein, mittel, grob"""
    ny,nx=z.shape;nst=stufen_zahl(nx,ny);fein,mittel=stufen_masken(z,res,ids,F,maske,dom,punkte,linien);
    if immer is not None:fein|=immer      # G6: der Rand zur Nachbarkarte steht immer in voller Höhe
    need=stufen_bedarf(z,res,nst,GROB,fein,mittel);del fein,mittel
    m=(ids!=LEER) if dom is None else (dom==1);n=max(int(m.sum()),1)
    anteil=dict(fein=round(float(((need==nst-1)&m).sum())/n,3),mittel=round(float(((need==nst-2)&m).sum())/n,3),grob=round(float(((need<=nst-1-GROB)&m).sum())/n,3));del m
    print('Gelände in Stufen: Anteil fein, mittel, grob',anteil,flush=True)
    r=stufen_schreiben(O,z,ids,need,res,da=da,bild=bild,bild_bis=bild_bis,bild_kb=bild_kb);return r+(anteil,)
def stufen_bedarf(z,res,nst,grob,fein,mittel,toleranz=(1.0,2.0)):
    """Welche Stufe jeder Punkt des feinsten Gitters mindestens braucht (nst-1 fein, nst-2 mittel, nst-1-grob grob).
    fein, mittel: Masken aus den Regeln (stufen_masken). Dazu wird geprüft, wie weit die grobe Höhe von der echten abweicht:
    mehr als toleranz[1] m im groben Gelände macht es mittel, mehr als toleranz[0] m im mittleren macht es fein."""
    import cv2
    from scipy import ndimage as ndi
    ny,nx=z.shape;need=np.full(z.shape,nst-1-grob,'u1');need[mittel]=nst-2;need[fein]=nst-1
    for k,tol,ziel in ((grob,toleranz[1],nst-2),(1,toleranz[0],nst-1)):
        f=2**k;zf=cv2.blur(z,(f,f),borderType=cv2.BORDER_REPLICATE) if f>1 else z;c=zf[::f,::f]      # wie die Pyramide: Mittel über f mal f, jeder f-te Punkt
        # bilinear zurück auf das feine Gitter, Punkt (i,j) liegt bei (i/f, j/f)
        yi=np.arange(ny)/f;xi=np.arange(nx)/f;y0=np.minimum(yi.astype(int),c.shape[0]-1);x0=np.minimum(xi.astype(int),c.shape[1]-1);y1=np.minimum(y0+1,c.shape[0]-1);x1=np.minimum(x0+1,c.shape[1]-1);wy=(yi-y0)[:,None].astype('f4');wx=(xi-x0)[None].astype('f4')
        for r0 in range(0,ny,1024):
            sl=slice(r0,min(ny,r0+1024));a=c[y0[sl]];b=c[y1[sl]];w_=wy[sl]
            up=(a[:,x0]*(1-wx)+a[:,x1]*wx)*(1-w_)+(b[:,x0]*(1-wx)+b[:,x1]*wx)*w_
            m=(np.abs(up-z[sl])>tol)&(need[sl]<ziel);need[sl][m]=ziel
    return need
def stufen_masken(z,res,ids=None,F=None,maske=None,dom=None,punkte=(),linien=(),gletscher=None):
    """Regeln für das Gelände in Stufen (AUFTRAG_SPEICHER.md Punkt 2).
    fein: steiler als 30 Grad, Wände und Wandfuß, Wege, Kletterfelder, Felder mit echten Routen, Routen, Hütten, Lager und Gipfel.
    mittel: 100 m Übergang um alles Feine und Gletscher. Alles andere grob (Talboden, Wald, Almen, Rand).
    Außerhalb des Stücks (Streifen der Nachbarn, dom 2) ist Steiles nur mittel, sonst grob."""
    import cv2
    from scipy import ndimage as ndi
    def dehnen(m,meter):
        k=2*max(1,int(round(meter/res)))+1;return cv2.dilate(m.astype('u1'),cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(k,k)))>0
    zs=cv2.blur(z,(3,3));steil=np.zeros(z.shape,bool)      # G6: in Streifen gerechnet, sonst reicht der Speicher bei 200 Millionen Punkten nicht
    for r0 in range(0,len(z),1000):
        a_=max(r0-1,0);b_=min(r0+1001,len(z));gy,gx=np.gradient(zs[a_:b_],res);steil[r0:r0+1000]=(np.degrees(np.arctan(np.hypot(gx,gy)))>30)[r0-a_:r0-a_+1000]
    del gx,gy,zs
    fein=steil.copy()
    if maske is not None:fein|=dehnen(maske>=128,40)      # Wand und Wandfuß
    if ids is not None and F is not None:
        gut=np.r_[(F['art']==0)|(F['art']==2)|(F['routen']>0),False];gl=np.r_[F['gletscher']>0,False] if gletscher is None and 'gletscher' in F else None;f=np.zeros(z.shape,bool)
        if gl is not None:gletscher=np.zeros(z.shape,bool)
        for r0 in range(0,len(z),1000):
            ii=np.minimum(ids[r0:r0+1000],len(gut)-1);f[r0:r0+1000]=gut[ii]      # ohne Feld (LEER) landet auf dem letzten Eintrag, der ist falsch
            if gl is not None:gletscher[r0:r0+1000]=gl[ii]
        fein|=dehnen(f,10);del f,ii
    p=np.zeros(z.shape,'u1')
    for x,y in punkte:
        i,j=int(round(y/res)),int(round(x/res))
        if 0<=i<z.shape[0] and 0<=j<z.shape[1]:p[i,j]=1
    fein|=dehnen(p,150)
    l=np.zeros(z.shape,'u1')
    for L in linien:
        if len(L)>1:cv2.polylines(l,[np.round(np.asarray(L)[:,:2]/res).astype(np.int32).reshape(-1,1,2)],False,1,1)
    fein|=dehnen(l,50)
    fein=dehnen(fein,10)
    if dom is not None:
        aussen=dom!=1;fein&=~aussen
    mittel=dehnen(fein,UEBERGANG)
    if gletscher is not None:mittel|=gletscher
    if dom is not None:mittel=(mittel&~aussen)|(aussen&steil)
    return fein,mittel
def stufen_schreiben(O,z,ids,need,res,KA=KACHEL,da=None,bild=None,bild_bis=-1,bild_kb=1):
    """schreibt die Pyramide nach O/gelaende/ (MMK2). need: Stufe je Punkt aus stufen_bedarf (u1).
    da: Maske des feinsten Gitters, wo es Kacheln geben soll (None überall). Eine Kachel gibt es, wenn da irgendwo unter ihr liegt,
    damit hat jede Kachel auch ihre Elternkachel. bild: Satellitenbild (BGR), bild_kb Gitterpunkte je Bildpunkt, Bilder bis Stufe bild_bis wie bisher.
    Rückgabe stufen, vorhanden, z0, zschritt, Bytes, Zahlen je Stufe"""
    import cv2
    ny,nx=z.shape;z0=float(math.floor(float(np.nanmin(z))/10)*10-10);zs=.1;f0=1
    while math.ceil((nx-1)/f0/KA)>2 or math.ceil((ny-1)/f0/KA)>2:f0*=2
    nst=int(math.log2(f0))+1;stufen=[];vorh={};mb=0;zahl=[];eltern={}
    for s_ in range(nst):
        f=2**(nst-1-s_);hz=(cv2.blur(z,(f,f),borderType=cv2.BORDER_REPLICATE) if f>1 else z)[::f,::f]      # wie bisher: Mittel über f mal f, jeder f-te Punkt
        idf=ids[::f,::f];n_y,n_x=hz.shape;stufen.append(dict(stufe=s_,res=res*f,nx=n_x,ny=n_y));vorh[str(s_)]=[]
        nd=need if f==1 else cv2.dilate(need,np.ones((2*f+1,2*f+1),'u1'))[::f,::f]      # ein Punkt der Stufe wirkt bis zum nächsten Punkt seiner Stufe
        im=None
        if bild is not None and s_<=bild_bis:im=cv2.resize(bild,(math.ceil(nx/f),math.ceil(ny/f)),interpolation=cv2.INTER_AREA if f>bild_kb else cv2.INTER_LINEAR)
        neu={};n0=0;nn=0
        for Y in range(math.ceil((n_y-1)/KA)):
            for X in range(math.ceil((n_x-1)/KA)):
                if da is not None and not da[Y*KA*f:(Y*KA+KA)*f+1,X*KA*f:(X*KA+KA)*f+1].any():continue
                qt=np.round((ausschnitt(hz,X,Y,KA).astype('f8')-z0)/zs).astype(np.int64);it=ausschnitt(idf,X,Y,KA);assert qt.min()>=0 and qt.max()<65536
                if s_==0:rek=qt;d=mmk2(qt,it,z0,zs)
                else:
                    e=eltern[(X//2,Y//2)];h0=(X&1)*256;v0=(Y&1)*256;pr=hoch(e[v0:v0+257,h0:h0+257]);nt=ausschnitt(nd,X,Y,KA)
                    r=qt-pr;r[nt<s_]=0;rek=pr+r;d=mmk2(rek,it,z0,zs,e,X,Y);n0+=int((nt<s_).sum());nn+=r.size
                if s_<nst-1:neu[(X,Y)]=rek
                open(O+'gelaende/%d_%d_%d.mmk'%(s_,X,Y),'wb').write(d);mb+=len(d);vorh[str(s_)].append([X,Y])
                if im is not None:
                    fn=O+'gelaende/%d_%d_%d.jpg'%(s_,X,Y);cv2.imwrite(fn,ausschnitt(im,X,Y,KA)[:KA,:KA],[cv2.IMWRITE_JPEG_QUALITY,84]);mb+=os.path.getsize(fn)
        eltern=neu;zahl.append(dict(stufe=s_,kacheln=len(vorh[str(s_)]),ohne_eigene_hoehe=round(n0/max(nn,1),3)));del hz,nd
        print('Stufe',s_,'Kacheln',len(vorh[str(s_)]),'davon Punkte ohne eigene Höhe %.0f%%'%(100*n0/max(nn,1)),flush=True)
    return stufen,vorh,z0,zs,mb,zahl
