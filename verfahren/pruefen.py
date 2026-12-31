"""Schritt 6: liest ein Massiv nur ueber das gespeicherte Format und prueft es nach Abschnitt 8 der Regeln. python3 verfahren/pruefen.py NN"""
import sys,os,json,gzip,struct,glob,numpy as np
import pendel as PE
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
import packung as PK
class Daten:
    def __init__(s,nr):
        I=json.load(open(os.path.join(H,'..','massive','index.json')));e=[x for x in I if x['nr']==nr][0];s.O=os.path.join(H,'..','massive',e['ordner'])+'/'
        s.kopf=json.load(open(s.O+'massiv.json'));fj=json.load(open(s.O+'felder.json'));s.n=fj['n'];s.fj=fj;b=PK.felder_roh(s.O);s.F={c['name']:np.frombuffer(b,'<'+c['typ'],s.n,c['von']) for c in fj['spalten']}
        nj=json.load(open(s.O+'nachbarn.json'));s.N=PK.nachbarn(s.O)[:nj['n']]
        s.routen=json.load(open(s.O+'routen.json'));s.orte=json.load(open(s.O+'orte.json'));s.mb=sum(os.path.getsize(f) for f in glob.glob(s.O+'**',recursive=True) if os.path.isfile(f))/1e6
    def kachel(s,st,X,Y):      # MMK1 oder MMK2 (Stufen, braucht die Elternkacheln, packung.Kacheln merkt sie sich)
        if not hasattr(s,'_kl'):s._kl=PK.Kacheln(s.O,s.kopf)
        return s._kl(st,X,Y)
    def wand(s,kurz):
        if not hasattr(s,'_wk'):      # alle Wandnetze stehen in einer Datei (MMW2), bei einem grossen Stueck in einer je Einheit
            s._wk={};s._wdat=[]
            for fn in (s.kopf.get('wandnetze_dateien') or [s.kopf.get('wandnetze_datei','waende/netze.mmw')]):
                d=PK.mmw_roh(open(s.O+fn,'rb').read());assert d[:4]==b'MMW2';l=struct.unpack('<I',d[4:8])[0]
                for k in json.loads(d[8:8+l]):k['_d']=len(s._wdat);k['_o']=8+l;s._wk[k['kurz']]=k
                s._wdat.append(d)
        k=dict(s._wk[kurz]);d=s._wdat[k['_d']];n=k['nu']*k['nv'];o=k['_o']+k['von'];sh=(k['nv'],k['nu'])
        k['X']=np.frombuffer(d,'<f4',n,o).reshape(sh);k['Y']=np.frombuffer(d,'<f4',n,o+4*n).reshape(sh);k['g']=np.frombuffer(d,'u1',n,o+8*n).reshape(sh)>0;k['feld']=np.frombuffer(d,'<u4',n,o+9*n).reshape(sh);k['steil']=np.frombuffer(d,'u1',n,o+13*n).reshape(sh);return k
    def fenster(s,st,x0,y0,x1,y1):
        """Hoehen und Feldnummern eines Ausschnitts (Meter im Massiv) aus den Kacheln einer Stufe. Zurueck: z, Felder, Aufloesung, linke obere Ecke in Punkten"""
        py=s.kopf['pyramide'];S=py['stufen'][st];r=S['res'];j0=max(0,int(x0/r));j1=min(S['nx'],int(x1/r)+1);i0=max(0,int(y0/r));i1=min(S['ny'],int(y1/r)+1);Z=np.zeros((i1-i0,j1-j0),'f4');Fd=np.full((i1-i0,j1-j0),0xFFFFFFFF,np.uint32);vh={tuple(v) for v in py['vorhanden'][str(S['stufe'])]}
        for Y in range(i0//512,(i1-1)//512+1):
            for X in range(j0//512,(j1-1)//512+1):
                if (X,Y) not in vh:continue
                z,f=s.kachel(S['stufe'],X,Y);a0,a1=max(i0,Y*512),min(i1,Y*512+512);b0,b1=max(j0,X*512),min(j1,X*512+512);Z[a0-i0:a1-i0,b0-j0:b1-j0]=z[a0-Y*512:a1-Y*512,b0-X*512:b1-X*512];Fd[a0-i0:a1-i0,b0-j0:b1-j0]=f[a0-Y*512:a1-Y*512,b0-X*512:b1-X*512]
        return Z,Fd,r,(i0,j0)
    def gebiet(s):
        """wo das Stueck liegt (P312). Ohne Angabe ist es das ganze Raster."""
        if not hasattr(s,'_geb'):
            import cv2;g=(s.kopf.get('stueck') or {}).get('gebiet');s._geb=cv2.imread(s.O+g,0)>127 if g else None
        return s._geb
def pruefen(nr):
    D=Daten(nr);K=D.kopf;Mliste=[];py=K['pyramide'];gesehen=np.zeros(D.n,bool);ohne=0;risse=0;punkte=0;fein=py['stufen'][-1]['stufe'];raender={}
    geb=D.gebiet();aussen=0
    for st,L in py['vorhanden'].items():
        gs=geb[::2**(fein-int(st)),::2**(fein-int(st))] if geb is not None else None
        for X,Y in L:
            z,f=D.kachel(int(st),X,Y);punkte+=f.size
            if gs is None:ohne+=int((f==0xFFFFFFFF).sum())+int((f>=D.n).sum())
            else:      # ein Stueck mit Nachbarn: ausserhalb der Grenze gibt es Hoehen, aber keine Felder
                b=gs[Y*512:Y*512+513,X*512:X*512+513];gk=np.pad(b,((0,513-b.shape[0]),(0,513-b.shape[1])),mode='edge');ohne+=int(((f>=D.n)&gk).sum());aussen+=int(((f<D.n)&~gk).sum())
            if int(st)==fein:gesehen[np.unique(f[f<D.n])]=True
            raender[(int(st),X,Y)]=(z[:,0].copy(),z[:,-1].copy(),z[0].copy(),z[-1].copy(),f[:,0].copy(),f[:,-1].copy(),f[0].copy(),f[-1].copy())
    for (st,X,Y),r in raender.items():
        a=raender.get((st,X+1,Y))
        if a is not None:risse+=int((np.abs(r[1]-a[0])>.05).sum())+int((r[5]!=a[4]).sum())
        a=raender.get((st,X,Y+1))
        if a is not None:risse+=int((np.abs(r[3]-a[2])>.05).sum())+int((r[7]!=a[6]).sum())
    wp=0;naht=0
    zf={}
    for k in K.get('wandnetze',[]):
        W=D.wand(k);g=W['g'];wp+=int(g.sum());ohne+=int((W['feld'][g]>=D.n).sum());gesehen[np.unique(W['feld'][g])]=True
        # Naht: jeder Randpunkt des Wandnetzes muss auf der Gelaendeflaeche liegen (Hoehe zwischen den vier Gitterpunkten ringsum, 3 m Spiel)
        res=K['raster']['res'];rd=g.copy();rd[1:-1,1:-1]&=~(g[:-2,1:-1]&g[2:,1:-1]&g[1:-1,:-2]&g[1:-1,2:]);vv,uu=np.nonzero(rd);hz=W['h0']+vv*W['dh']
        for x,y,h in zip(W['X'][vv,uu],W['Y'][vv,uu],hz):
            i,j=int(y/res),int(x/res);key=(i//512,j//512)
            if key not in zf:zf[key]=D.kachel(fein,key[1],key[0])[0]
            q=zf[key][i%512:i%512+2,j%512:j%512+2]
            if not(q.min()-W['dh']-3<=h<=q.max()+W['dh']+3):naht+=1
    nie=int((~gesehen).sum())
    a,b=D.N['a'].astype(np.int64),D.N['b'].astype(np.int64);grad=np.bincount(np.r_[a,b],minlength=D.n);allein=int((grad==0).sum())
    from scipy.sparse import coo_matrix;from scipy.sparse.csgraph import connected_components
    nc=connected_components(coo_matrix((np.ones(len(a)),(a,b)),shape=(D.n,D.n)),directed=False)[0]
    print('1. Felder %d, Punkte im Gelände %d, Punkte in Wandnetzen %d'%(D.n,punkte,wp))
    if geb is not None:print('   Stück %s mit Nachbarn: Punkte mit Feld außerhalb der Grenze: %d'%(K['stueck']['nr'],aussen));ohne+=aussen
    print('   Punkte ohne Feld: %d | Felder, die nirgends vorkommen: %d | Felder ohne Nachbarn: %d | Stücke: %d | Risse an Kachelrändern: %d | Randpunkte der Wandnetze neben der Geländefläche: %d'%(ohne,nie,allein,nc,risse,naht))
    if ohne or nie or allein or nc!=1 or risse or naht:Mliste.append('Felder oder Nähte')
    g_ok=True
    for o in D.orte:
        if o['art']=='gipfel':
            d=abs(o['hoehe_modell']-o['hoehe_echt']);g_ok&=d<=30
            if d>30 or not o.get('nebengipfel_von'):print('2. Gipfel %-24s echt %5.0f Modell %5.0f %s'%(o['name'],o['hoehe_echt'],o['hoehe_modell'],'' if d<=30 else 'ZU WEIT'))      # Nebengipfel (P215) stehen nur hier, wenn sie zu weit daneben liegen
    if not g_ok:Mliste.append('Gipfelhöhen')
    nb=set(zip(a.tolist(),b.tolist()));bad=0;st={'A':0,'B':0,'C':0}
    for r in D.routen:
        if r.get('folgt'):      # leichtester Weg oder Abstieg, der einer Route folgt (P336): nur ein Verweis
            st['folgt']=st.get('folgt',0)+1
            if r['felder'] or not any(q['id']==r['folgt'] and q['felder'] for q in D.routen):bad+=1;print('   Route %s: der Verweis auf %s passt nicht'%(r['name'],r['folgt']))
            continue
        if r.get('ohne_linie'):      # nur der Name ist belegt oder die Linie ist geraten: im Datensatz, aber ohne Felder und ohne Werte in den Feldern
            st['ohne']=st.get('ohne',0)+1
            if r['felder'] or r.get('linie'):bad+=1;print('   Route %s: ohne belegte Linie, hat aber Felder'%r['name'])
            continue
        k=r['felder'];sp_=PE.spruenge(r);br=sum(1 for i_,(x,y) in enumerate(zip(k,k[1:])) if (min(x,y),max(x,y)) not in nb and i_ not in sp_);pf=PE.fehler(r,D.F);[print('  ',t) for t in pf];br+=len(pf);ohne=np.ones(len(k),bool);[ohne.__setitem__(slice(a_['felder_von'],a_['felder_bis']+1),False) for a_ in r['abschnitte'] if a_.get('abseilen') and a_.get('felder_bis',-1)>=a_.get('felder_von',0)];mx=int(D.F['fels'][np.array(k)[ohne]].max()) if ohne.any() else 0;st[r.get('stufe','C')]=st.get(r.get('stufe','C'),0)+1
        me=int(D.F['eis'][np.array(k)[ohne]].max()) if ohne.any() else 0
        if br or mx!=r['wert_fels'] or me!=(r.get('wert_eis') or 0):bad+=1;print('   Route %s: Lücken in der Kette %d, schwerstes Feld %d, Grad %s, im Eis %d, Grad %s'%(r['name'],br,mx,r['wert_fels'],me,r.get('wert_eis') or 0))
    print('3. Routen %d (belegt %d, teilweise %d, geschätzt %d, davon ohne belegte Linie und deshalb ohne Felder %d), dazu Verweise auf eine Route (leichtester Weg, Abstieg) %d, davon fehlerhaft %d'%(len(D.routen)-st.get('folgt',0),st['A'],st['B'],st['C'],st.get('ohne',0),st.get('folgt',0),bad))
    if bad:Mliste.append('Routen')
    lg=[o for o in D.orte if isinstance(o.get('lager'),(int,float)) and o['lager']>=2];lb=[o['name'] for o in lg if D.F['lager'][o['feld']]<2];print('4. Bekannte Lagerplätze %d, davon im Feld zu klein eingetragen %d %s'%(len(lg),len(lb),lb[:5]))
    if lb:Mliste.append('Lagerplätze')
    import stellen;lf=stellen.lager_fehlt(D.F,D.orte)      # KARTEN-S 2: ein Lagerplatz, an dem man nach den Werten nicht lagern kann
    if lf:print('   Lagerplätze ohne Güte',lf[:8]);Mliste.append('Lagerplätze ohne Güte')
    # Formregeln (form.py, Konzept P105): keine Felder in Feldern, keine schmalen Streifen, keine fehlenden Saeulen
    import form,cv2;from scipy import ndimage as ndi
    res=K['raster']['res'];nx,ny=K['raster']['nx'],K['raster']['ny'];mk=cv2.imread(D.O+K['maske'],0)>127 if K.get('maske') else np.zeros((ny,nx),bool)
    S=np.zeros((D.n,11));lo=np.full(D.n,1e9);hi=np.full(D.n,-1e9);rand=np.zeros(D.n,bool);F=D.F
    def dazu(l,x,y,z,ar):
        nonlocal S,lo,hi
        if not len(l):return
        o_=int(l.min());e_=int(l.max())+1;s_,a_,b_=form.summen(l.astype(np.int64)-o_,x,y,z,ar,e_-o_);S[o_:e_]+=s_;lo[o_:e_]=np.minimum(lo[o_:e_],a_);hi[o_:e_]=np.maximum(hi[o_:e_],b_)      # nur die Nummern, die hier vorkommen: dasselbe Ergebnis, bei tausenden Wänden zehnmal schneller
    for X,Y in py['vorhanden'][str(fein)]:
        z,f=D.kachel(fein,X,Y);i0,j0=Y*512,X*512;hh=min(512,ny-i0);ww=min(512,nx-j0);gy,gx=np.gradient(z,res);ar=res*res*np.sqrt(1+gx*gx+gy*gy);sel=~mk[i0:i0+hh,j0:j0+ww]
        ok=f<D.n;sel&=ok[:hh,:ww];rf_=lambda v:rand.__setitem__(v[v<D.n],True);inn=ok.copy();inn[1:]&=ok[:-1];inn[:-1]&=ok[1:];inn[:,1:]&=ok[:,:-1];inn[:,:-1]&=ok[:,1:];rf_(f[ok&~inn])      # Felder an der Grenze des Stuecks zaehlen wie Felder am Rand des Rasters
        xx,yy=np.meshgrid((j0+np.arange(ww))*res,(i0+np.arange(hh))*res);dazu(f[:hh,:ww][sel],xx[sel],yy[sel],z[:hh,:ww][sel],ar[:hh,:ww][sel])
        if i0==0:rf_(f[0,:ww])
        if j0==0:rf_(f[:hh,0])
        if i0+513>=ny:rf_(f[ny-1-i0,:min(513,nx-j0)])
        if j0+513>=nx:rf_(f[:min(513,ny-i0),nx-1-j0])
    fehl=0;stuecke=0;schl=[0,0];loch=[0,0]
    for k in K.get('wandnetze',[]):
        W=D.wand(k);g=W['g'];Z=(W['h0']+np.arange(W['nv'])*W['dh'])[:,None]+0*W['X'];Xn=np.where(g,W['X'],np.nan);Yn=np.where(g,W['Y'],np.nan)
        dux=np.gradient(Xn,axis=1);duy=np.gradient(Yn,axis=1);dvx=np.gradient(Xn,axis=0);dvy=np.gradient(Yn,axis=0);dh=W['dh'];ar=np.sqrt((duy*dh)**2+(dux*dh)**2+(dux*dvy-duy*dvx)**2);ar=np.where(np.isfinite(ar),np.clip(ar,4,400),W['ds']*dh)
        ar=form.wandflaeche(W['X'],W['Y'],g,W['ds'],W['dh'])
        dazu(W['feld'][g],W['X'][g],W['Y'][g],Z[g],ar[g]);hat=g.any(0);c=np.flatnonzero(hat);fehl+=int((~hat[c[0]:c[-1]+1]).sum());stuecke+=ndi.label(g)[1]-1
        # Schlitze: Luecken in einer Zeile bis 3 Punkte breit, die ueber mindestens 4 Zeilen reichen. Loecher: mitten in der Wand fehlt etwas
        lu=np.zeros(g.shape,bool)
        for q in (1,2,3):
            for r in range(1,q+1):lu[:,r:g.shape[1]-q-1+r]|=g[:,:-q-1]&g[:,q+1:]&~g[:,r:g.shape[1]-q-1+r]
        cl,nc=ndi.label(lu,np.ones((3,3)));e=int(bool(W.get('selbst')))
        if nc:schl[e]+=int(sum(1 for o in ndi.find_objects(cl) if o[0].stop-o[0].start>=4))
        loch[e]+=int(ndi.label(ndi.binary_fill_holes(g)&~g)[1])
    M=form.masse(S,lo,hi);M['H']=np.where(M['N']>0,F['zmax'].astype('f8')-F['zmin'],0)      # Hoehe von der tiefsten bis zur hoechsten Kante, wie gespeichert
    ortf=[o['feld'] for o in D.orte if o['art']!='gipfel'];frei=(F['grat']==1)|(F['art']==3)|(F['art']==0);frei[ortf]=True;freih=F['art']==3;freih[ortf]=True;eng,hoch=form.verstoss(M,frei,freih)      # Gratfelder und Wege sind nur von Breite und Laenge ausgenommen
    wa=F['art']==3;wn=np.zeros(D.n,bool);mw=wa[a]&wa[b];wn[a[mw]]=True;wn[b[mw]]=True;fr2=wa&((F['flaeche']>=400)|wn);fr2[ortf]=True      # ein Wasserfleck unter 400 m2 ohne Wasser daneben ist keine Ausnahme
    zu=form.umschlossen(np.stack([a,b],1),D.n,rand,fr2)>=0;um=int(zu.sum());uw=int((zu&wa).sum());gw=int(((F['grat']==1)&(F['wand']>0)).sum());gh=int((hoch&(F['grat']==1)).sum());hw=int((hoch&(F['wand']>0)).sum());hg=int((hoch&(F['wand']==0)).sum());ne=int(eng.sum())
    if os.environ.get('MM_DUMP'):np.savez(os.environ['MM_DUMP'],eng=eng,hoch=hoch,N=M['N'],W=M['W'],L=M['L'],H=M['H'],zu=zu,frei=frei)      # zum Nachsehen, welche Felder gemeint sind
    print('7. Felder in Feldern: %d (Ausnahmen Wasser und Orte zählen nicht) | zu schmal oder zu lang: %d (davon im Wandnetz %d) | höher als %d m: im Wandnetz %d, im Gelände von oben %d (dort lässt es das Gitter nicht feiner zu)'%(um,ne,int((eng&(F['wand']>0)).sum()),form.HOCH,hw,hg))
    print('   davon kleine Wasserflecken in einem anderen Feld: %d | Gratfelder im Wandnetz: %d | Gratfelder höher als %d m: %d'%(uw,gw,form.HOCH,gh))
    print('   Fehlende Säulen in Wandnetzen: %d | abgerissene Stücke: %d | Schlitze: %d in Wänden von Hand, %d in selbst gefundenen | Löcher: %d und %d'%(fehl,stuecke,schl[0],schl[1],loch[0],loch[1]))
    if um or ne or hw or fehl or stuecke or gw or gh or schl[0] or loch[0]:Mliste.append('Formregeln')
    # Bilder von vorn fuer selbst gefundene Waende: jede gelistete Wand hat eins, ohne Loecher mitten im Bild und ohne falsche Felder
    adat=K.get('ansichten_dateien') or ([K['ansichten_datei']] if K.get('ansichten_datei') else [])
    if adat:
        al=0;af=0;fremd=[];nb_=0
        for fn in adat:
            d=gzip.decompress(open(D.O+fn,'rb').read());assert d[:4]==b'MMA1';l=struct.unpack('<I',d[4:8])[0];AL=json.loads(d[8:8+l]);nb_+=len(AL)
            for k in AL:
                n=k['nu']*k['nv'];fe=np.frombuffer(d,'<u4',n,8+l+k['von']).reshape(k['nv'],k['nu']);da=(fe<D.n)|(fe==0xFFFFFFFE);af+=int(((fe>=D.n)&(fe<0xFFFFFFFE)).sum())      # 4294967294 ist Gelaende jenseits der Grenze des Stuecks: im Bild zu sehen, aber ohne Feld;al+=int(ndi.label(ndi.binary_fill_holes(da)&~da)[1])
                wn_=K['wandnetze'].index(k['wand'])+1;eig_=np.zeros(da.shape,bool);ok_=fe<D.n;eig_[ok_]=D.F['wand'][fe[ok_]]==wn_;fremd.append(1-float(eig_[da].mean()))
        ohne=sum(1 for a_ in K['waende'] if D._wk[a_['wand']].get('selbst') and a_.get('bild') is None)
        print('   Bilder von vorn für selbst gefundene Wände: %d, ohne Bild: %d | Löcher mitten im Bild: %d | Punkte mit falscher Feldnummer: %d | Anteil Nachbarnetze und Gelände im Bild im Mittel %d %%'%(nb_,ohne,al,af,round(100*np.mean(fremd)) if fremd else 0))
        if ohne or al or af:Mliste.append('Bilder von vorn')
    if 'weitab' in F:
        wt=F['weitab']==1;print('8. Weitab große Felder: %d, im Mittel %d m² (alle anderen Felder im Gelände von oben: %d, im Mittel %d m²)'%(wt.sum(),F['flaeche'][wt].mean() if wt.any() else 0,((F['wand']==0)&~wt).sum(),F['flaeche'][(F['wand']==0)&~wt].mean()))
    # Rand des Stuecks und Nebengipfel (P312, P215)
    if K.get('stueck'):
        S_=K['stueck'];RJ=json.load(open(D.O+S_['rand']));R=np.frombuffer(open(D.O+S_['rand_felder'],'rb').read(),[('feld','<u4'),('stueck','<u2'),('frei','<u2'),('nachbarfeld','<u4')]);soll=np.flatnonzero(rand);ist=np.sort(R['feld'].astype(np.int64))
        fehlt=len(np.setdiff1d(soll,ist));zuviel=len(np.setdiff1d(ist,soll));dop=len(ist)-len(np.unique(ist));nbs=RJ.get('nachbarn',[]);geb_=np.array([False]+[bool(n_.get('gebaut')) for n_ in nbs]);fs=int((R['stueck']>len(nbs)).sum())
        sk=np.minimum(R['stueck'],len(nbs));leer=R['nachbarfeld']==0xFFFFFFFF;fn_=int((geb_[sk]&leer).sum())+int((~geb_[sk]&~leer).sum());L_=RJ.get('linie') or [];zu_=len(L_)>=4 and abs(L_[0][0]-L_[-1][0])<.002 and abs(L_[0][1]-L_[-1][1])<.003
        print('9. Rand des Stücks %s: Randlinie mit %d Punkten, geschlossen %s | Randfelder %d, fehlen %d, zu viel %d, doppelt %d | Nachbarstücke %s | Nachbarfeld falsch (fehlt bei gebautem oder steht bei nicht gebautem Nachbarn): %d'%(S_['nr'],len(L_),'ja' if zu_ else 'nein',len(R),fehlt,zuviel,dop,', '.join('%s (%s, %d Felder)'%(n_['stueck'],'gebaut' if n_.get('gebaut') else 'noch nicht gebaut',n_.get('felder',0)) for n_ in nbs) or 'keine',fn_+fs))
        if not zu_ or fehlt or zuviel or dop or fn_ or fs:Mliste.append('Rand des Stücks')
        ng=[o for o in D.orte if o['art']=='gipfel' and o.get('nebengipfel_von')];hz_=[o for o in D.orte if o['art']=='gipfel' and not o.get('nebengipfel_von')];ids_=set(q_.get('ziel') for q_ in hz_)|set(S_.get('ziele',[]));kl=[o['name'] for o in ng if o.get('schartenhoehe',0)<(30 if not o['name'].startswith('Punkt ') else 100)];nf_=[o['name'] for o in ng if not(0<=o['feld']<D.n)]
        print('   Nebengipfel %d (mit Namen %d, nach der Höhe benannt %d) | Schartenhöhe zu klein: %d | ohne Feld: %d'%(len(ng),sum(1 for o in ng if not o['name'].startswith('Punkt ')),sum(1 for o in ng if o['name'].startswith('Punkt ')),len(kl),len(nf_)))
        if kl or nf_:Mliste.append('Nebengipfel')
    print('6. Datenmenge %.1f MB'%D.mb);print('FERTIG: ja' if not Mliste else 'FERTIG: nein, offen: '+', '.join(Mliste));return not Mliste
if __name__=='__main__':sys.exit(0 if pruefen(int(sys.argv[1])) else 1)
