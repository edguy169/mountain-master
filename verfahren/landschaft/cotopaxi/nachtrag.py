"""Nachtrag für ein schon gebautes Massiv, ohne es neu zu bauen: Nebengipfel (P215) und Randlinie (P312). python3 verfahren/nachtrag.py NN
Geändert werden nur orte.json (neue Gipfel), massiv.json (Eintrag stueck), dazu kommen rand.json und rand.bin. Felder, Routen und Gelände bleiben, wie sie sind.
Auch: python3 verfahren/nachtrag.py NN liste   trägt nur die Nebengipfel des Massivs in daten/massivliste.json ein."""
import sys,os,json,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H);sys.path.insert(0,os.path.join(H,'..','..','..','werkzeug'))
from laden import konfig,arbeit
import packung,form,grenze,nebengipfel      # die eigenen zuerst, die Prüfung selbst ist die gemeinsame in verfahren/
sys.path.append(os.path.join(H,'..','..'))
from pruefen import Daten
def liste(nr,stueck,NG):
    """Nebengipfel als Ziele in daten/massivliste.json (P215), frühere Einträge dieses Stücks werden ersetzt"""
    import re
    p=os.path.join(H,'..','..','..','daten','massivliste.json');M=json.load(open(p,encoding='utf8'));m=next(x for x in M if x['nr']==nr);m['ziele']=[z for z in m['ziele'] if not (z.get('nebengipfel_von') and z.get('stueck')==stueck)]
    for g in NG:
        slug=re.sub(r'[^A-Z0-9]+','_',g['name'].upper().replace('Ä','AE').replace('Ö','OE').replace('Ü','UE').replace('É','E').replace('È','E')).strip('_')
        m['ziele'].append(dict(id='NEBEN_%s_%s_%d'%(stueck.replace('.','_'),slug,g['hoehe']),name=g['name'],hoehe=float(g['hoehe']),wichtig='C',routen=0,lat=g['lat'],lon=g['lon'],koord='gut',neu=True,nebengipfel_von=g['nebengipfel_von'],schartenhoehe=g['schartenhoehe'],benannt=g['benannt'],stueck=stueck))
    open(p,'w',encoding='utf8').write(json.dumps(M,ensure_ascii=False,indent=0)+'\n')      # dieselbe Form wie bisher, damit sich nur die neuen Zeilen aendern;print('Massivliste: Nr.',nr,'hat jetzt',len(m['ziele']),'Ziele, davon Nebengipfel',sum(1 for z in m['ziele'] if z.get('nebengipfel_von')))
def nachtrag(nr):
    import nebengipfel as NG,grenze
    from pyproj import Transformer
    D=Daten(nr);K=D.kopf;KF=konfig(nr);A=arbeit(nr);res=K['raster']['res'];fein=K['pyramide']['stufen'][-1]['stufe'];st=grenze.KARTE[nr];KA=json.load(open(os.path.join(H,'..','..','..','daten','karten.json')));SK={s['nr']:s for g in KA['gebiete'] for s in g['stuecke']}
    T=Transformer.from_crs(4326,K['epsg'],always_xy=True);TI=Transformer.from_crs(K['epsg'],4326,always_xy=True);u=K['ursprung'];lok=lambda la,lo:(lambda X,Y:(X-u[0],u[1]-Y))(*T.transform(lo,la));welt=lambda x,y:TI.transform(u[0]+x,u[1]-y)[::-1]
    Z,Fd,_,_=D.fenster(fein,0,0,K['groesse'][0],K['groesse'][1]);ny,nx=Z.shape
    if os.path.exists(A+'z.npy'):      # die echten Hoehen, nicht die der Ansicht (die ist seit Schritt 4c im flachen Land groeber)
        z0=np.load(A+'z.npy')
        if z0.shape==Z.shape:Z=z0.astype('f4')
    # Nebengipfel: nicht naeher als 300 m am Rand des gebauten Gelaendes, dort ist die Scharte nicht zu sehen
    osm=json.load(open(A+'osm.json'));nam=[(*lok(p['la'],p['lo']),p['name'],p.get('ele')) for p in osm['punkte'] if p.get('natural')=='peak' and p.get('name')]
    alt=[o for o in D.orte if not o.get('nebengipfel_von')];hp=[(float(o['x']),float(o['y']),o['name'],o['name']) for o in alt if o['art']=='gipfel'];zid={g['name']:g.get('id') for g in KF.get('gipfel',[])}
    ML=json.load(open(os.path.join(H,'..','..','..','daten','massivliste.json'),encoding='utf8'));zid.update({z['name']:z['id'] for z in next(x for x in ML if x['nr']==nr)['ziele'] if not z.get('nebengipfel_von')})
    rd=int(300/res);geb=np.zeros((ny,nx),bool);geb[rd:-rd,rd:-rd]=True;geb&=Fd<D.n;R=NG.finden(Z,res,geb,nam,hp);orte=list(alt);aus=[]
    for r in R:
        f=int(Fd[r['i'],r['j']]);la,lo=welt(r['x'],r['y']);von=zid.get(r['von']) or r['von']
        orte.append(dict(art='gipfel',name=r['name'],x=round(r['x'],1),y=round(r['y'],1),z=round(r['z']),feld=f,hoehe_echt=round(r['z']),hoehe_modell=round(float(D.F['zmax'][f])),baujahr=None,lager=None,quelle='Höhengitter, Name OpenStreetMap' if r['benannt'] else 'Höhengitter',herkunft='belegt',nebengipfel_von=von,schartenhoehe=r['schartenhoehe'],hoehe_karte=r['hoehe_karte']))
        aus.append(dict(name=r['name'],hoehe=round(r['z']),lat=round(float(la),6),lon=round(float(lo),6),nebengipfel_von=von,schartenhoehe=r['schartenhoehe'],benannt=r['benannt'],feld=f))
    json.dump(orte,open(D.O+'orte.json','w'),ensure_ascii=False,indent=0);json.dump(aus,open(A+'nebengipfel.json','w'),ensure_ascii=False);print('Nebengipfel',len(R),'davon mit Namen',sum(r['benannt'] for r in R),[(r['name'],round(r['z']),r['schartenhoehe']) for r in R])
    # Randlinie (P312). Dieses Massiv ist ein Rechteck aus der Zeit vor der Regel fuer Stuecke: die Randlinie ist der Rand des gebauten Gelaendes,
    # alle 200 m ein Punkt mit Hoehe. Dort schliesst spaeter das Nachbarstueck an.
    sch=max(1,int(200/res));rd_=[(0,j) for j in range(0,nx-1,sch)]+[(i,nx-1) for i in range(0,ny-1,sch)]+[(ny-1,j) for j in range(nx-1,0,-sch)]+[(i,0) for i in range(ny-1,0,-sch)];rd_.append(rd_[0])
    L=[[round(float(v),5) for v in welt(j*res,i*res)]+[int(round(float(Z[i,j])))] for i,j in rd_];gr=dict(regel='Rand des gebauten Rechtecks. Das Massiv wurde vor der Regel für Stücke (P312) gebaut, eine Grenze im Tal gibt es bei einem Tal als Ziel nicht.',km2=round(nx*ny*res*res/1e6,1))
    # Randfelder: alle Felder am Rand des gebauten Gelaendes. Das Nachbarstueck ist das, in dessen Kasten (daten/karten.json) der Randpunkt liegt
    rf={}
    for ii,jj in ((np.zeros(nx,int),np.arange(nx)),(np.full(nx,ny-1),np.arange(nx)),(np.arange(ny),np.zeros(ny,int)),(np.arange(ny),np.full(ny,nx-1))):
        for f,i,j in zip(Fd[ii,jj].tolist(),ii.tolist(),jj.tolist()):
            if f<D.n:rf.setdefault(f,(i,j))
    fl=np.array(sorted(rf));pos=np.array([rf[f] for f in fl]);la,lo=welt(pos[:,1]*res,pos[:,0]*res);nb=[n_['stueck'] for n_ in SK[st].get('nachbarn',[])];wer=np.zeros(len(fl),np.int64);best=np.full(len(fl),np.inf)
    for k,sn in enumerate(nb):
        g_=SK[sn]['grenzen'];inn=(la>=g_[0])&(la<=g_[2])&(lo>=g_[1])&(lo<=g_[3]);dd=(la-(g_[0]+g_[2])/2)**2+((lo-(g_[1]+g_[3])/2)*.75)**2;s_=inn&(dd<best);wer[s_]=k+1;best[s_]=dd[s_]
    rec=np.zeros(len(fl),dtype=[('feld','<u4'),('stueck','<u2'),('frei','<u2'),('nachbarfeld','<u4')]);rec['feld']=fl;rec['stueck']=wer;rec['nachbarfeld']=0xFFFFFFFF;open(D.O+'rand.bin','wb').write(rec.tobytes())
    gebaut=nx*ny*res*res/1e6;innen=gebaut
    json.dump(dict(stueck=st,regel=gr.get('regel'),flaeche_km2=gr.get('km2'),flaeche_liste_km2=SK[st].get('km2'),streifen_km=0,linie=L,nachbarn=[dict(stueck=sn,name=SK[sn]['name'],gebaut=False,felder=int((wer==k_+1).sum())) for k_,sn in enumerate(nb)],felder_ohne_nachbarstueck=int((wer==0).sum()),felder=len(fl),satz=12,
        hinweis='Die Randlinie ist der Rand des gebauten Rechtecks (%.0f km²), in der Kartenliste ist das Stück auf %s km² geschätzt. Randfelder sind die Felder an diesem Rand. Solange ein Nachbarstück nicht gebaut ist, steht als Nachbarfeld 4294967295.'%(gebaut,SK[st].get('km2'))),open(D.O+'rand.json','w'),ensure_ascii=False)
    kp=json.load(open(D.O+'massiv.json'));kp['stueck']=dict(nr=st,gebiet=None,rand='rand.json',rand_felder='rand.bin',flaeche_km2=gr.get('km2'),flaeche_im_gebauten_km2=round(innen,1),einheiten=1,nebengipfel=len(R));json.dump(kp,open(D.O+'massiv.json','w'),ensure_ascii=False,indent=1)
    print('Randlinie',len(L),'Punkte, Stück',gr.get('km2'),'km², davon im gebauten Rechteck',round(innen,1),'von',round(gebaut,1),'km² | Randfelder',len(fl),'je Nachbarstück',np.bincount(wer,minlength=len(nb)+1).tolist());liste(nr,st,aus)
if __name__=='__main__':
    nr=int(sys.argv[1])
    if 'liste' in sys.argv:
        import grenze;liste(nr,grenze.KARTE[nr],json.load(open(arbeit(nr)+'nebengipfel.json')))
    else:nachtrag(nr)
