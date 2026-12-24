"""Probe für neue Linien (P136): sucht für einen Berg Linien aus den Feldern, je nach Können, Wissen und Charakter des Kletterers verschiedene.
    python3 verfahren/linien_suchen.py NN            alle Ziele mit echten Routen (Probe)
    python3 verfahren/linien_suchen.py NN blind      alle Ziele ohne Routen (Blindprobe), schreibt recherche/massiv_NN/blindprobe.json
    python3 verfahren/linien_suchen.py NN "Eiger"    ein Berg
Liest das Massiv nur über das gespeicherte Format. Verglichen wird nur mit den Routen, die im Massiv stehen.

So wird gesucht. Rund um den Gipfel liegen zwölf Richtungen. In jeder sucht der Kletterer vom Fuß des Bergs (dem großen zusammenhängenden
Gehgelände) den Weg zum Gipfel, der ihn am wenigsten Zeit und Gefahr kostet, und zwar mit dem, was er über die Felder weiß oder glaubt:
  Wissen 1, Karte      Steilheit und wo Eis liegt. Die Schwierigkeit schätzt er aus der Steilheit, Gefahren kennt er nicht.
  Wissen 2, Fernglas   dazu Eis, Schnee und wo etwas herunterkommt. Griffe sieht er nicht, der Fels bleibt geschätzt.
  Wissen 3, Berichte   dazu die echten Werte der Felder, über die eine bekannte Route führt.
  Wissen 4             alles (zum Vergleich).
Können: Felder über seinem Können in Fels oder Eis geht er nicht an (der Waghalsige einen Punkt darüber), nahe am Können ist er langsam.
Charakter: der Vorsichtige wiegt Gefahr zweieinhalbmal so schwer, der Waghalsige nur zu einem Drittel.
Danach wird die Linie mit den echten Werten der Felder beurteilt. Neu ist sie ab 30 % neuen Feldern (gegen jede echte Route und jede schon
gefundene Linie). Realistisch ist sie nach den vier Punkten im Konzept: logische Form, Biwakplätze wo nötig, nicht leichter als die
leichteste echte Route, nicht ohne Grund unter Seracs oder durch Steinschlag."""
import sys,os,json,math,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
from pruefen import Daten
from scipy.sparse import csr_matrix
from scipy.sparse.csgraph import dijkstra,connected_components
from scipy import ndimage as ndi
KLETTERER=[dict(name='Vorsichtige Bergsteigerin',fels=3,eis=3,wissen=3,charakter='vorsichtig'),
           dict(name='Solider Alpinist',fels=5,eis=4,wissen=3,charakter='normal'),
           dict(name='Eisgeher',fels=4,eis=6,wissen=2,charakter='normal'),
           dict(name='Felskletterer',fels=7,eis=3,wissen=2,charakter='normal'),
           dict(name='Waghalsiger Neuling am Berg',fels=6,eis=5,wissen=1,charakter='waghalsig'),
           dict(name='Spitzenkletterer',fels=8,eis=7,wissen=2,charakter='waghalsig')]
RADIUS=3500.;SEKTOREN=12;KEIL=50.;NAH=250.;TIEFER=300.;NEU=.30;TAG=11.      # Stunden Klettern an einem Tag
GEFAHR={'vorsichtig':2.5,'normal':1.,'waghalsig':.35};STUFE=np.array([0.,.05,.2,.6])      # Stunden-Gegenwert je 100 m in einer Gefahr der Stufe 0 bis 3
TEMPO=np.array([3000,250,250,180,140,100,70,50,35,25,18.])      # Meter Linie je Stunde bei Schwierigkeit 0 (Gehen) bis 10
RICHTUNG=['Nord','Nordnordost','Ostnordost','Ost','Ostsüdost','Südsüdost','Süd','Südsüdwest','Westsüdwest','West','Westnordwest','Nordnordwest']
def schaetz(steil):
    return np.select([steil<=35,steil<=45,steil<=60,steil<68,steil<=75,steil<83,steil<=89.5],[1,2,3,4,5,6,7],8)
def rausch(n,saat):
    i=np.arange(n,dtype=np.float64);return (np.sin(i*12.9898+saat*78.233)*43758.5453)%1
class Berg:
    def __init__(s,D,ort):
        s.D=D;F=D.F;K=D.kopf;s.ort=ort;g=ort['feld'];s.gipfel=g;x0,y0=float(F['x'][g]),float(F['y'][g]);s.x0,s.y0=x0,y0
        d=np.hypot(F['x']-x0,F['y']-y0);s.sel=np.flatnonzero(d<=RADIUS);s.n=len(s.sel);s.lok=np.full(D.n,-1,np.int64);s.lok[s.sel]=np.arange(s.n);s.d=d[s.sel]
        s.F={k:np.array(v[s.sel]) for k,v in F.items()};s.g=int(s.lok[g]);s.win=(np.degrees(np.arctan2(s.F['x']-x0,-(s.F['y']-y0)))%360)      # Kompassrichtung vom Gipfel aus, y zeigt nach Sueden
        a=s.lok[D.N['a'].astype(np.int64)];b=s.lok[D.N['b'].astype(np.int64)];m=(a>=0)&(b>=0);s.a=a[m];s.b=b[m];s.l=D.N['l'][m].astype('f8');s.dz=D.N['dz'][m].astype('f8')
        V=D.fj['verzeichnis']['baustein'];bs=s.F['baustein'];ix=lambda *nm:[V.index(q) for q in nm if q in V]
        s.tpi=s.gelaendeform();geh=s.F['art']!=2
        s.form=np.where(np.isin(bs,ix('Firngrat','Felsgrat'))|(s.F['grat']>0),1,np.where(np.isin(bs,ix('Riss','Verschneidung','Kamin')),4,np.where(np.isin(bs,ix('Rinne'))|((s.tpi<-6)&(s.F['steil']>=35)),2,np.where((s.tpi>6)&(s.F['steil']>=40),3,0))))      # 1 Grat, 2 Rinne, 3 Pfeiler oder Rippe, 4 Risssystem, 0 Wand oder Flanke
        # Fuss des Bergs: das groesste zusammenhaengende Gehgelaende im Umkreis
        mg=geh[s.a]&geh[s.b];nc,lab=connected_components(csr_matrix((np.ones(mg.sum()),(s.a[mg],s.b[mg])),shape=(s.n,s.n)),directed=False);gr=np.bincount(lab[geh],minlength=nc);s.fuss=geh&(lab==int(np.argmax(gr)))&(s.F['z']<=s.F['z'][s.g]-TIEFER)
        s.routen=[r for r in D.routen if r.get('ziel')==ort.get('ziel') and r.get('felder')] if ort.get('ziel') else []
    def gelaendeform(s):
        """wie weit ein Feld ueber (Rippe, Pfeiler) oder unter (Rinne) dem Gelaende im Umkreis von 50 m liegt, aus den Hoehen auf 10 m"""
        D=s.D;py=D.kopf['pyramide'];st=py['stufen'][-2] if len(py['stufen'])>1 else py['stufen'][-1];r=st['res'];j0=max(0,int((s.x0-RADIUS)/r)-8);j1=min(st['nx'],int((s.x0+RADIUS)/r)+8);i0=max(0,int((s.y0-RADIUS)/r)-8);i1=min(st['ny'],int((s.y0+RADIUS)/r)+8);Z=np.zeros((i1-i0,j1-j0),'f4');vh={tuple(v) for v in py['vorhanden'][str(st['stufe'])]}
        for Y in range(i0//512,(i1-1)//512+1):
            for X in range(j0//512,(j1-1)//512+1):
                if (X,Y) not in vh:continue
                z=D.kachel(st['stufe'],X,Y)[0];a0,a1=max(i0,Y*512),min(i1,Y*512+512);b0,b1=max(j0,X*512),min(j1,X*512+512);Z[a0-i0:a1-i0,b0-j0:b1-j0]=z[a0-Y*512:a1-Y*512,b0-X*512:b1-X*512]
        k=int(round(50/r));yy,xx=np.ogrid[-k:k+1,-k:k+1];kern=((xx*xx+yy*yy)<=k*k).astype('f4');T=Z-ndi.convolve(Z,kern/kern.sum(),mode='nearest')
        return T[np.clip((s.F['y']/r).astype(int)-i0,0,Z.shape[0]-1),np.clip((s.F['x']/r).astype(int)-j0,0,Z.shape[1]-1)]
    def sicht(s,K):
        """was der Kletterer ueber die Felder weiss oder glaubt: Fels, Eis, Gefahr je 100 m in Stunden"""
        F=s.F;kl=F['art']==2;w=K['wissen'];saat=sum(map(ord,K['name']));r=rausch(s.n,saat);ab=np.where(r<.25,-1,np.where(r>.75,1,0))
        gesch=np.where(kl,np.clip(schaetz(F['steil'].astype(float))+ab,1,10),0);eisfl=(F['eis']>0)
        if w>=4:pf,pe=F['fels'].astype(int),F['eis'].astype(int)
        else:
            pf=np.where(kl&((F['fels']>0)|~eisfl),gesch,0);pe=np.where(eisfl,np.clip(schaetz(F['steil'].astype(float)*1.0)-1+ab,1,9),0) if w<2 else F['eis'].astype(int)
            if w>=3:
                bek=F['routen']>0;pf=np.where(bek,F['fels'],pf);pe=np.where(bek,F['eis'],pe)
        gf=np.zeros(s.n)
        if w>=2:gf=STUFE[np.minimum(F['gefahr_law'],3)]+STUFE[np.minimum(F['gefahr_stein'],3)]+1.5*STUFE[np.minimum(F['gefahr_serac'],3)]+.5*STUFE[np.minimum(F['spalten'],3)]+.5*STUFE[np.minimum(F['wechte'],3)]+.3*F['randkluft']
        return pf.astype(int),pe.astype(int),gf*GEFAHR[K['charakter']]
    def kosten(s,K,pf,pe,gf,faktor=None):
        """Stunden je Meter in jedem Feld und welche Felder er angeht"""
        F=s.F;tol=1 if K['charakter']=='waghalsig' else 0;geht=(pf<=K['fels']+tol)&(pe<=K['eis']+tol)&(F['art']!=3);w=np.maximum(pf,pe);luft=np.minimum(np.where(pf>0,K['fels']-pf,9),np.where(pe>0,K['eis']-pe,9))
        t=1/TEMPO[np.clip(w,0,10)]*np.select([luft>=2,luft==1,luft==0],[1.,1.3,1.8],3.);t=t*np.where(s.form==1,.85,1.)+gf/100.
        if faktor is not None:t=t*faktor
        return t,geht
    def suche(s,K,sektor,t,geht,mitte=None):
        """bester Weg vom Fuss zum Gipfel in einem Keil um die Richtung des Sektors. Zurueck: Felder (Nummern im Umkreis) ab dem Einstieg, Stunden"""
        ax=(sektor+.5)*360/SEKTOREN if mitte is None else mitte;dw=np.abs((s.win-ax+180)%360-180);ok=geht&((dw<=KEIL)|(s.d<=NAH));ok[s.g]=True
        m=ok[s.a]&ok[s.b];a,b,l,dz=s.a[m],s.b[m],s.l[m],s.dz[m];geh_a=s.F['art'][a]!=2;geh_b=s.F['art'][b]!=2
        c_ab=l*(t[a]+t[b])/2+np.where(geh_b,np.maximum(dz,0)/400+np.maximum(-dz,0)/800,0);c_ba=l*(t[a]+t[b])/2+np.where(geh_a,np.maximum(-dz,0)/400+np.maximum(dz,0)/800,0)
        M=csr_matrix((np.r_[c_ab,c_ba],(np.r_[b,a],np.r_[a,b])),shape=(s.n,s.n));dist,vor=dijkstra(M,indices=s.g,return_predecessors=True)      # umgedreht: Kosten von jedem Feld zum Gipfel
        kand=np.flatnonzero(s.fuss&ok&np.isfinite(dist)&(dw<=360/SEKTOREN/2+1e-9))
        if not len(kand):return None
        f=int(kand[np.argmin(dist[kand])]);ket=[f]
        while f!=s.g:
            f=int(vor[f]);ket.append(f)
            if len(ket)>5000:return None
        i=0
        while i<len(ket)-2 and s.F['art'][ket[i+1]]!=2 and s.F['z'][ket[i+1]]<s.F['z'][s.g]-TIEFER:i+=1      # der Anmarsch ueber Gehgelaende gehoert nicht zur Linie
        return ket[i:],float(dist[ket[i]])
    def urteil(s,K,ket,sektor):
        """beurteilt eine Linie mit den echten Werten der Felder"""
        F=s.F;k=np.array(ket);kl=F['art'][k]==2;fe=F['fels'][k].astype(int);ei=F['eis'][k].astype(int);V=s.D.fj['verzeichnis'];n=len(k)
        fo=s.form[k][kl] if kl.any() else np.zeros(0,int);anteil=[float((fo==q).mean()) if len(fo) else 0. for q in range(5)];q=int(np.argmax(anteil[1:]))+1;art=['Wand','Grat','Rinne','Pfeiler','Risssystem'][q] if anteil[q]>=.4 else 'Wand'
        pts=np.stack([F['x'][k],F['y'][k],F['z'][k]],1).astype('f8');seg=np.linalg.norm(np.diff(pts,axis=0),axis=1);lang=float(seg.sum());gerade=float(np.linalg.norm(pts[-1]-pts[0]));umweg=lang/max(gerade,1)
        # Zeit mit den echten Werten und seinem Koennen
        w=np.maximum(fe,ei);luft=np.minimum(np.where(fe>0,K['fels']-fe,9),np.where(ei>0,K['eis']-ei,9));tm=1/TEMPO[np.clip(w,0,10)]*np.select([luft>=2,luft==1,luft==0],[1.,1.3,1.8],3.);lf=np.r_[seg,seg[-1:]] if n>1 else np.ones(1);std=np.cumsum(lf*tm);stunden=float(std[-1])
        tage=max(1,math.ceil(stunden/TAG));biwak=[];bok=True
        for d_ in range(1,tage):      # am Ende jedes Tages braucht es einen Platz (ab eng), gesucht im letzten Drittel des Tages
            fen=np.flatnonzero((std>=TAG*(d_-.33))&(std<=TAG*d_+1.))
            pl=[int(i_) for i_ in fen if F['lager'][k[i_]]>=1]
            if pl:
                b_=max(pl,key=lambda i_:(int(F['lager'][k[i_]]),i_));biwak.append(dict(z=round(float(F['z'][k[b_]])),platz=int(F['lager'][k[b_]])))
            else:bok=False;biwak.append(dict(z=round(float(F['z'][k[fen[-1]]])) if len(fen) else None,platz=0))
        zu_schwer=bool((fe>K['fels']+1).any() or (ei>K['eis']+1).any())
        ser=float((F['gefahr_serac'][k]>=2).mean());stn=float((F['gefahr_stein'][k]>=3).mean());law=float((F['gefahr_law'][k]>=3).mean());spa=float((F['spalten'][k]>=2).mean());wec=float((F['wechte'][k]>=2).mean())
        gl=[('Eisschlag',ser*1.5),('Steinschlag',stn),('Lawinen',law),('Spalten',spa*.6),('Wechten',wec*.6)];gg=max(gl,key=lambda x:x[1])
        i_f=int(np.argmax(fe));i_e=int(np.argmax(ei));schritt=max(1,n//10);wpi=sorted(set(list(range(0,n,schritt))+[n-1,i_f,i_e]))
        return dict(kletterer=K['name'],koennen_fels=K['fels'],koennen_eis=K['eis'],wissen=K['wissen'],charakter=K['charakter'],richtung=RICHTUNG[sektor],art=art,anteil_form=round(anteil[q],2),umweg=round(umweg,2),
            laenge_m=round(lang),hoehenmeter=round(float(F['z'][k[-1]]-F['z'][k[0]])),einstieg_z=round(float(F['z'][k[0]])),stunden=round(stunden,1),tage=tage,biwak=biwak,biwak_ok=bok,
            schwerste_fels=int(fe.max()),schwerste_fels_z=round(float(F['z'][k[i_f]])),schwerste_eis=int(ei.max()),schwerste_eis_z=round(float(F['z'][k[i_e]])),zu_schwer_fuer_ihn=zu_schwer,
            gefahr=dict(eisschlag=round(ser,2),steinschlag=round(stn,2),lawinen=round(law,2),spalten=round(spa,2),wechten=round(wec,2)),groesste_gefahr=gg[0] if gg[1]>.03 else 'keine besondere',
            felder=[int(s.sel[f]) for f in ket],wegpunkte=[dict(z=round(float(F['z'][k[i_]])),x=round(float(F['x'][k[i_]]),1),y=round(float(F['y'][k[i_]]),1),feld=int(s.sel[k[i_]])) for i_ in wpi])
    def linien(s,kletterer=KLETTERER,hoechstens=8):
        echte=[(r,set(r['felder'])) for r in s.routen];leicht=min((max(r.get('wert_fels') or 0,r.get('wert_eis') or 0) for r,_ in echte),default=None);aus=[]
        for K in kletterer:
            pf,pe,gf=s.sicht(K);t,geht=s.kosten(K,pf,pe,gf);gef=[]
            for sk in range(SEKTOREN):
                r=s.suche(K,sk,t,geht)
                if r:gef.append((r[1],sk,r[0]))
            for kost,sk,ket in sorted(gef):
                U=s.urteil(K,ket,sk);fs=set(U['felder']);U['kosten']=round(kost,2)
                if any(len(fs&set(o['felder']))/len(fs)>1-NEU for o in aus):continue      # dieselbe Linie hat schon jemand gefunden
                tr=[(r['name'],len(fs&rs)/len(fs),len(fs&rs)/max(len(rs),1)) for r,rs in echte];U['echte_route']=None
                if tr:
                    b=max(tr,key=lambda x:x[1]);U['naechste_echte']=dict(name=b[0],gleiche_felder=round(b[1],2),anteil_der_echten=round(b[2],2))
                    if b[1]>1-NEU:U['echte_route']=b[0]
                U['neu']=U['echte_route'] is None
                # ohne Grund in der Gefahr: derselbe Kletterer findet in derselben Richtung mit doppelt gewogener Gefahr eine Linie, die hoechstens einen Punkt schwerer ist
                U['gefahr_ohne_grund']=False
                if U['gefahr']['eisschlag']>.1 or U['gefahr']['steinschlag']>.3:
                    K2=dict(K,charakter='vorsichtig',wissen=4);p2=s.sicht(K2);t2,g2=s.kosten(K2,*p2);r2=s.suche(K2,sk,t2,g2)
                    if r2:
                        U2=s.urteil(K2,r2[0],sk);U['gefahr_ohne_grund']=bool(U2['gefahr']['eisschlag']<=.1 and U2['gefahr']['steinschlag']<=.3 and max(U2['schwerste_fels'],U2['schwerste_eis'])<=max(U['schwerste_fels'],U['schwerste_eis'])+1)
                logisch=U['art']!='Wand' or U['umweg']<=1.4;zl=leicht is not None and max(U['schwerste_fels'],U['schwerste_eis'])<leicht
                U['pruefung']=dict(logische_form=bool(logisch),biwakplaetze=bool(U['biwak_ok']),nicht_zu_leicht=not zl,nicht_ohne_grund_in_gefahr=not U['gefahr_ohne_grund'],fuer_ihn_machbar=not U['zu_schwer_fuer_ihn'])
                U['realistisch']=bool(logisch and U['biwak_ok'] and not zl and not U['gefahr_ohne_grund'] and not U['zu_schwer_fuer_ihn']);aus.append(U)
        return aus
def welt(D):
    from pyproj import Transformer
    K=D.kopf;T=Transformer.from_crs(K['epsg'],4326,always_xy=True);u=K['ursprung'];return lambda x,y:T.transform(u[0]+x,u[1]-y)[::-1]
def auswahl(L,hoechstens=8,mindestens=3):
    """je Berg 3 bis 8 Linien: die leichteste, dann je Richtung und Art die beste, realistische zuerst"""
    if not L:return []
    sw=lambda u:(max(u['schwerste_fels'],u['schwerste_eis']),u['stunden']);rest=sorted(L,key=sw);aus=[rest.pop(0)]
    rest.sort(key=lambda u:(not u['realistisch'],u['kosten']))
    for u in rest:
        if len(aus)>=hoechstens:break
        if u['realistisch'] or len(aus)<mindestens:aus.append(u)
    return aus
def lauf(nr,was=None):
    D=Daten(nr);W=welt(D);ziele={}
    for o in D.orte:
        if o['art']=='gipfel' and not o.get('nebengipfel_von'):ziele[o['name']]=o
    rz={r.get('ziel') for r in D.routen if r.get('felder')};K=json.load(open(os.path.join(H,'konfig','massiv_%02d.json'%nr)));zid={g['name']:g.get('id') for g in K.get('gipfel',[])}
    for nm,o in ziele.items():o['ziel']=zid.get(nm)
    blind=was=='blind';namen=[nm for nm,o in ziele.items() if (was not in(None,'blind') and nm==was) or (was is None and o['ziel'] in rz) or (blind and o['ziel'] not in rz)];E={}
    for nm in namen:
        B=Berg(D,ziele[nm]);L=B.linien();A=auswahl(L) if blind else L
        for u in A:
            for p in u['wegpunkte']:
                la,lo=W(p['x'],p['y']);p['lat']=round(float(la),5);p['lon']=round(float(lo),5)
        E[nm]=A;neu=[u for u in A if u.get('neu')];print('%-22s Linien %2d, neu %2d, davon realistisch %2d | echte gefunden: %s'%(nm,len(A),len(neu),sum(u['realistisch'] for u in neu),sorted({u['echte_route'] for u in A if u.get('echte_route')}) or '-'),flush=True)
        for u in A:print('     %-28s %-13s %-10s Fels %d Eis %d  %4d Hm %5.1f h %d Tage  Gefahr %-16s %s%s'%(u['kletterer'],u['richtung'],u['art'],u['schwerste_fels'],u['schwerste_eis'],u['hoehenmeter'],u['stunden'],u['tage'],u['groesste_gefahr'],'realistisch' if u['realistisch'] else 'nicht realistisch: '+', '.join(k for k,v in u['pruefung'].items() if not v),(' | ist '+u['echte_route']) if u.get('echte_route') else ''),flush=True)
    return D,E
if __name__=='__main__':
    nr=int(sys.argv[1]);was=sys.argv[2] if len(sys.argv)>2 else None;D,E=lauf(nr,was);O=os.path.join(H,'..','..','..','recherche','massiv_%02d'%nr)+'/'
    if was=='blind':
        aus=dict(stand='Blindprobe nach P136, gesucht von verfahren/linien_suchen.py, ohne die echten Routen dieser Berge zu kennen',regel='Gefunden gilt eine echte Route, wenn weniger als 30 % der Felder anders sind',massiv=nr,berge=[dict(berg=nm,linien=[dict(berg=nm,nr=i+1,art=u['art'],richtung=u['richtung'],felder=u['felder'],wegpunkte=[dict(lat=p['lat'],lon=p['lon'],z=p['z'],feld=p['feld']) for p in u['wegpunkte']],
            schwerste_stelle_fels=u['schwerste_fels'],schwerste_stelle_fels_z=u['schwerste_fels_z'],schwerste_stelle_eis=u['schwerste_eis'],schwerste_stelle_eis_z=u['schwerste_eis_z'],groesste_gefahr=u['groesste_gefahr'],gefahr=u['gefahr'],leichteste=i==0,einstieg_z=u['einstieg_z'],hoehenmeter=u['hoehenmeter'],laenge_m=u['laenge_m'],stunden=u['stunden'],tage=u['tage'],biwak=u['biwak'],kletterer=u['kletterer'],realistisch=u['realistisch'],pruefung=u['pruefung']) for i,u in enumerate(L)]) for nm,L in E.items()])
        json.dump(aus,open(O+'blindprobe.json','w'),ensure_ascii=False,indent=0);print('geschrieben',O+'blindprobe.json',sum(len(b['linien']) for b in aus['berge']),'Linien an',len(aus['berge']),'Bergen')
    else:
        json.dump(dict(stand='Probe für neue Linien nach P136',massiv=nr,berge=E),open(O+'neue_linien.json','w'),ensure_ascii=False,indent=0);print('geschrieben',O+'neue_linien.json')
