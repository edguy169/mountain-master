"""Schritt 5: schreibt ein gebautes Massiv nach FORMAT.md in massive/massiv_NN_name/."""
import sys,os,json,gzip,struct,shutil,math,numpy as np,cv2
from scipy import ndimage as ndi
import bau,packung as PK
H=os.path.dirname(os.path.abspath(__file__));sys.path.append(os.path.join(H,'..','..'));KACHEL=512
def mmk(hz,ids,z0,zs):
    n=hz.shape[0];q=np.round((hz-z0)/zs).astype(np.int64);d=q.copy();d[:,1:]=q[:,1:]-q[:,:-1];d[1:,0]=q[1:,0]-q[:-1,0]
    return gzip.compress(b'MMK1'+struct.pack('<HHff',n,0,z0,zs)+(d%65536).astype('<u2').tobytes()+ids.astype('<u4').tobytes(),6)
def kacheln(a,X,Y):
    b=a[Y*KACHEL:Y*KACHEL+KACHEL+1,X*KACHEL:X*KACHEL+KACHEL+1];return np.pad(b,((0,KACHEL+1-b.shape[0]),(0,KACHEL+1-b.shape[1]))+((0,0),)*(a.ndim-2),mode='edge')
def schreiben(M):
    K=M.K;res=M.res;O=os.path.join(H,'..','..','..','massive',K['ordner'])+'/'
    for d in ('gelaende','waende'):
        shutil.rmtree(O+d,ignore_errors=True);os.makedirs(O+d)
    ids=np.where(M.maske,M.masken_feld,M.lab).astype(np.uint32);z=M.z;ny,nx=z.shape;z0=float(math.floor(z.min()/10)*10-10);zs=.1
    f0=1
    while math.ceil((nx-1)/f0/KACHEL)>2 or math.ceil((ny-1)/f0/KACHEL)>2:f0*=2
    nst=int(math.log2(f0))+1;stufen=[];vorh={}
    img=None
    if M.bild is not None:
        b=M.bild.astype('f4');sonne=np.array([.25,.45,.86]);sch=np.clip(M.n[0]*sonne[0]+M.n[1]*sonne[1]+M.n[2]*sonne[2],0,1);b=b/(.45+.55*ndi.gaussian_filter(sch,2))[...,None]
        b=b/np.percentile(b,99.5)*.97;img=(np.clip(b,0,1)**.8*255).astype('u1')[...,::-1]
    bis=max(nst-2,0);mb=0;felsfarbe=None
    if img is not None and M.maske.any():      # Grundfarbe fuer steilen Fels: heller Fels im Bild rund um die Waende, nicht die verzogenen Bildpunkte in der Wand selbst
        um=(cv2.dilate(M.maske.astype('u1'),np.ones((75,75),'u1'))>0)&~(cv2.dilate(M.maske.astype('u1'),np.ones((9,9),'u1'))>0)&(M.boden==0)&(M.steil>15)&(M.steil<45)
        if um.sum()>500:
            c=img[um][:,::-1].astype('f4')/255;h=c.mean(1);c=c[h>=np.percentile(h,50)];felsfarbe=[round(float(v),3) for v in np.clip(c.mean(0)**.92*1.08,0,1)]
    # Gelaende in Stufen (Schritt 4c): fein an Routen, Wegen, Orten, Waenden und im Steilen, sonst grober, Feldnummern je Punkt wie bisher
    linien=[r['linie'] for r in M.routen_out if r.get('linie')];punkte=[(o['x'],o['y']) for o in M.orte if o.get('art') in ('huette','lager','gipfel','scharte','markant','ort')]
    stufen,vorh,z0,zs,mb_,zahl,anteil=PK.gelaende(O,z,ids,res,F=M.F,maske=M.maske_bild,punkte=punkte,linien=linien,bild=img,bild_bis=bis,bild_kb=1);mb+=mb_
    cv2.imwrite(O+'gelaende/maske.png',M.maske_bild)
    F=M.F;wl=[];wk=[];wb=[];wv=0;ak=[];ab=[];av=0
    from scipy.spatial import cKDTree
    if M.W:      # fuer die Ansichten von vorn: alle Wandpunkte mit Feld und Steilheit
        alle=np.concatenate([np.stack([w['X'][w['g']],w['Y'][w['g']],w['Z'][w['g']]],1) for w in M.W]);aid=np.concatenate([(w['lab'][w['g']]+w['off']) for w in M.W]).astype(np.uint32);ast=np.concatenate([np.clip(w['steil'][w['g']],0,90) for w in M.W]).astype('u1');baum=cKDTree(alle)
    for w in M.W:
        g=w['g'];kopf=dict(name=w['name'],kurz=w['kurz'],nu=w['nu'],nv=w['nv'],ds=w['ds'],dh=w['dh'],h0=w['h0'],s0=w['s0'],felder_von=int(w['off']),felder=int(w['n']),von=wv,selbst=bool(w['W'].get('selbst')))
        fe=np.where(g,w['lab']+w['off'],-1).astype(np.int64)%(2**32)
        b=(np.nan_to_num(w['X']).astype('<f4'),np.nan_to_num(w['Y']).astype('<f4'),g.astype('u1'),fe.astype('<u4'),np.clip(w['steil'],0,90).astype('u1'));wk.append(kopf);wb.append(b);wv+=14*g.size
        for a in w['W'].get('ansichten',[{'name':w['name'],'blick_grad':0,'s':[-1e9,1e9]}]):
            m=g&(w['sm']>=a['s'][0])&(w['sm']<=a['s'][1])
            if m.any():wl.append(dict(name=a['name'],wand=w['kurz'],mitte=[round(float(w['X'][m].mean()),1),round(float(w['Y'][m].mean()),1),round(float(w['Z'][m].mean()),1)],blick_grad=a['blick_grad'],breite=round(float(a['s'][1]-a['s'][0]) if abs(a['s'][0])<1e8 else w['nu']*w['ds']),hoehe=round(float(w['Z'][m].max()-w['Z'][m].min())),s=a['s']))
            if m.any() and w['W'].get('selbst'):      # selbst gefundene Wand: Bild von vorn mit Nachbarnetzen und Gelaende
                B=M.ansicht_bild(w,baum,aid,ast,ids);wl[-1]['bild']=len(ak);b=B['feld'].astype('<u4').tobytes()+B['steil'].tobytes();ak.append(dict(name=a['name'],wand=w['kurz'],nu=B['nu'],nv=B['nv'],ds=B['ds'],dh=B['dh'],h0=B['h0'],s0=B['s0'],von=av));ab.append(b);av+=len(b)
    d=PK.mmw_packen(wk,wb);open(O+'waende/netze.mmw','wb').write(d);mb+=len(d)      # alle Wandnetze in einer Datei, es koennen Hunderte sein (MMW3, gepackt)
    if ak:
        kj=json.dumps(ak,ensure_ascii=False).encode();d=gzip.compress(b'MMA1'+struct.pack('<I',len(kj))+kj+b''.join(ab),6);open(O+'waende/ansichten.mmw','wb').write(d);mb+=len(d)
    sp=[];von=0;bl=[]
    for k,a in F.items():
        t={'float32':'f4','uint8':'u1','uint16':'u2','uint32':'u4','int16':'i2'}[str(a.dtype)];sp.append(dict(name=k,typ=t,von=von));b=a.astype('<'+t).tobytes();bl.append(b);von+=len(b)
    for f_ in ('felder.bin','nachbarn.bin','felder.mmf','nachbarn.mmn'):
        if os.path.exists(O+f_):os.remove(O+f_)
    d=PK.felder_packen(b''.join(bl),sp,int(M.nf));open(O+'felder.mmf','wb').write(d);mb+=len(d)      # gepackt (Schritt 4c), entpackt genau wie das alte felder.bin
    gest=[K['gestein']['standard']]+([K['gestein']['linie']['nord']] if K['gestein'].get('linie') else [])+[f['gestein'] for f in K['gestein'].get('flaechen',[])]
    json.dump(dict(n=int(M.nf),datei='felder.mmf',spalten=sp,verzeichnis=dict(art=bau.ART,baustein=bau.BAUSTEIN,boden=bau.BODEN,gestein=gest,fest=bau.FEST,herkunft=bau.HERK),huetten={}),open(O+'felder.json','w'),ensure_ascii=False)
    o=np.lexsort((M.P[:,1],M.P[:,0]));rec=np.zeros(len(o),dtype=[('a','<u4'),('b','<u4'),('l','<u2'),('dz','<i2')]);rec['a']=M.P[o,0];rec['b']=M.P[o,1];rec['l']=M.Pl[o];rec['dz']=M.Pdz[o]
    d=PK.nachbarn_packen(rec);open(O+'nachbarn.mmn','wb').write(d);json.dump(dict(n=len(o),satz=12,datei='nachbarn.mmn'),open(O+'nachbarn.json','w'));mb+=len(d)
    json.dump(M.routen_out,open(O+'routen.json','w'),ensure_ascii=False);import routen_nachtragen;routen_nachtragen.festhalten(M.nr if hasattr(M,'nr') else M.K['nr'],O,M.routen_out);json.dump(M.orte,open(O+'orte.json','w'),ensure_ascii=False,indent=0)
    lat0,lon0=M.welt(0,0);a=M.aff;bi=json.load(open(M.A+'bild.json')) if os.path.exists(M.A+'bild.json') else {}
    kopf=dict(format=1,nr=K['nr'],name=K['name'],ordner=K['ordner'],art=K.get('art','Massiv'),version=1,epsg=K['epsg'],ursprung=[a[2]+.5*a[0],a[5]+.5*a[4]],groesse=[(nx-1)*res,(ny-1)*res],zmin=float(z.min()),zmax=float(z.max()),
        halbkugel=K.get('halbkugel','N'),hauptwind_grad=K.get('hauptwind_grad'),baumgrenze=K.get('baumgrenze'),schneegrenze=K.get('schneegrenze'),raster=dict(res=res,nx=nx,ny=ny),
        pyramide=dict(kachel=KACHEL,format='MMK2',z0=z0,zschritt=zs,stufen=stufen,vorhanden=vorh,gelaende_stufen=dict(anteil=anteil,je_stufe=zahl)),bild=dict(res=10.0,bis_stufe=bis,quelle='Sentinel-2 L2A',datum=str(bi.get('datum',bi.get('zeit','')))[:80]) if img is not None else None,
        maske='gelaende/maske.png',felsfarbe=felsfarbe,wandnetze=[w['kurz'] for w in M.W],wandnetze_datei='waende/netze.mmw',ansichten_datei='waende/ansichten.mmw' if ak else None,waende=wl,felder=int(M.nf),felder_gelaende=int(M.n0),routen=len(M.routen_out),
        quellen=[dict(was='Höhen',name=K.get('hoehen_name','')),dict(was='Bild',name='Sentinel-2 L2A (Copernicus)'),dict(was='Wege und Wasser',name='OpenStreetMap')],
        hinweise=K['hoehen_hinweise']+['Bild: enthält veränderte Copernicus-Sentinel-Daten','Wege, Wasser, Namen: © OpenStreetMap-Mitwirkende'])
    json.dump(kopf,open(O+'massiv.json','w'),ensure_ascii=False,indent=1)
    ix=os.path.join(H,'..','..','..','massive','index.json');I=json.load(open(ix)) if os.path.exists(ix) else [];I=[e for e in I if e['nr']!=K['nr']]
    I.append(dict(nr=K['nr'],ordner=K['ordner'],name=K['name'],art=K.get('art','Massiv'),welle=K.get('welle',1),felder=int(M.nf),routen=len(M.routen_out),mb=round(mb/1e6,1),version=1));I.sort(key=lambda e:e['nr']);json.dump(I,open(ix,'w'),ensure_ascii=False,indent=1)
    print('geschrieben',O,'MB',round(mb/1e6,1),'Felder',M.nf,'Paare',len(o),'Reste angehaengt',M.reste,flush=True)
