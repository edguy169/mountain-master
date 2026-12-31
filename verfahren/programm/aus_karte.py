"""Eine schon fertige Karte neu bauen, ohne ihre Höhenquellen noch einmal zu laden (KARTEN-S, 31.12.2026).
Die fertige Karte trägt ihre Höhen im vollen Raster bei sich, schon gesäubert und mit allen nachgeformten Graten, Türmen und Gipfeln. Neu gebaut wird mit genau diesen Höhen, demselben Gitter und derselben Grenze.
Das braucht keinen Schlüssel und keine Rohdaten. Nur flaches Land (Talboden, flacher Gletscher) steht in der Karte etwas gröber, höchstens 1 bis 2 m daneben (packung.stufen_bedarf).
Gilt von selbst, wenn die Karte Höhen der NASA hat, der Schlüssel fehlt und es die fertige Karte gibt. Erzwingen mit "hoehen_aus_karte": true in der Konfig oder MM_AUS_KARTE=1, abschalten mit false."""
import os,json,numpy as np
from laden import FERTIG,MASSIVE,probe
def ordner(K):
    """Ordner der fertigen Karte, aus der gebaut wird, sonst None"""
    import quellen
    w=True if os.environ.get('MM_AUS_KARTE') else K.get('hoehen_aus_karte')
    if w is False or K.get('felsen'):return None
    if not w and not ('nasa_hma' in quellen.liste(K) and not quellen.modul('nasa_hma').da_ist()):return None
    for M in (FERTIG,MASSIVE):
        p=os.path.join(M,K['ordner']);f=os.path.join(p,'massiv.json')
        if os.path.exists(f) and json.load(open(f,encoding='utf8')).get('raster',{}).get('res')==K['res']:return p+'/'
    return None
def gitter(K):
    """(Ursprung links, oben, Zeilen, Spalten) der fertigen Karte oder None"""
    p=ordner(K)
    if not p:return None
    M=json.load(open(p+'massiv.json',encoding='utf8'));r=K['res'];return M['ursprung'][0]-r/2,M['ursprung'][1]+r/2,(M['raster']['ny'],M['raster']['nx'])
def grenze(K,A):
    """Grenze der fertigen Karte: Randlinie (grenze.json) und das Stück im groben Raster (stueck.npy). Falsch, wenn die Karte ein volles Rechteck ist"""
    import cv2
    p=ordner(K)
    if not p:return False
    M=json.load(open(p+'massiv.json',encoding='utf8'));g=M['stueck'].get('gebiet')
    if not g:return False
    b=cv2.imread(p+g,0)>127;G=json.load(open(A+'grob.json'));x0,y1,rg=G['ziel'][2],G['ziel'][5],G['ziel'][0];h,w=G['form'];r=K['res'];xa,yb=M['ursprung'][0]-r/2,M['ursprung'][1]+r/2
    i=np.floor((yb-(y1-(np.arange(h)+.5)*rg))/r).astype(int);j=np.floor((x0+(np.arange(w)+.5)*rg-xa)/r).astype(int);oi=(i>=0)&(i<b.shape[0]);oj=(j>=0)&(j<b.shape[1]);st=np.zeros((h,w),bool);st[np.ix_(oi,oj)]=b[np.ix_(i[oi],j[oj])]
    R=json.load(open(p+'rand.json',encoding='utf8'));np.save(A+'stueck.npy',st);json.dump(dict(stueck=K['stueck'],km2=R['flaeche_km2'],regel=R['regel'],linie=R['linie']),open(A+'grenze.json','w'));print('Grenze aus der fertigen Karte übernommen',R['flaeche_km2'],'km²',flush=True);return True
def rechteck_grenze(K,A):
    """Karte ohne Grenze im Tal: das ganze Rechteck ist das Stück (stueck.npy, grenze.json)"""
    p=ordner(K);R=json.load(open(p+'rand.json',encoding='utf8'));G=json.load(open(A+'grob.json'));xa,yb,(ny,nx)=gitter(K);x0,y1,rg=G['ziel'][2],G['ziel'][5],G['ziel'][0];h,w=G['form'];X=x0+(np.arange(w)+.5)*rg;Y=y1-(np.arange(h)+.5)*rg;st=np.zeros((h,w),bool)
    st[np.ix_((Y<yb)&(Y>yb-ny*K['res']),(X>xa)&(X<xa+nx*K['res']))]=True;np.save(A+'stueck.npy',st);json.dump(dict(stueck=K['stueck'],km2=R['flaeche_km2'],regel=R['regel'],linie=R['linie']),open(A+'grenze.json','w'))
def gebiet(K,form):
    """1 eigenes Stück, sonst 0, genau wie in der fertigen Karte. None, wenn sie ein volles Rechteck ist"""
    import cv2
    p=ordner(K)
    if not p:return None
    g=json.load(open(p+'massiv.json',encoding='utf8'))['stueck'].get('gebiet')
    if not g:return None
    b=cv2.imread(p+g,0)>127;return b.astype('u1') if b.shape==tuple(form) else None
def hoehen(K,A,G):
    """Höhen aus den feinsten Kacheln. Wo die Karte keine hat (außerhalb), gilt Copernicus, am Übergang angeglichen. None, wenn es keine fertige Karte gibt"""
    import packung as PK,quellen
    from rasterio.transform import Affine
    p=ordner(K)
    if not p:return None
    M=json.load(open(p+'massiv.json',encoding='utf8'));form=tuple(G['form']);r=K['res']
    if (M['raster']['ny'],M['raster']['nx'])!=form or abs(M['ursprung'][0]-r/2-G['ziel'][2])>1e-6 or abs(M['ursprung'][1]+r/2-G['ziel'][5])>1e-6:print('Die fertige Karte hat ein anderes Gitter, ihre Höhen gelten nicht',flush=True);return None
    py=M['pyramide'];st=py['stufen'][-1]['stufe'];KL=PK.Kacheln(p,M);z=np.full(form,np.nan,'f4');ny,nx=form
    for X,Y in py['vorhanden'][str(st)] if 'vorhanden' in py else [(x,y) for y in range((ny+511)//512) for x in range((nx+511)//512)]:
        q,_=KL(st,X,Y);h=min(513,ny-Y*512);w=min(513,nx-X*512);z[Y*512:Y*512+h,X*512:X*512+w]=q[:h,:w]
    n=float(np.isfinite(z).mean())*100
    if np.isnan(z).any():c=quellen.modul('copernicus').hoehen(G['B'],K['epsg'],Affine(*G['ziel']),form,r);z,_=quellen.zusammen(z,c,r)
    json.dump([dict(quelle='fertige_karte',name=K.get('hoehen_name') or 'fertige Karte',lizenz='wie in der fertigen Karte',deckt_prozent=round(n,1),naht={},anteil_prozent=round(n,1))],open(A+'hoehen_bericht.json','w',encoding='utf8'),ensure_ascii=False)
    print('Höhen aus der fertigen Karte %s, decken %.1f %%, kein Schlüssel und keine Rohdaten nötig'%(p,n),flush=True);return z
