"""Wissen nebenbei und die schnelle Rechnung für alle weit weg (P221, P222).
Genau: Feld für Feld mit festen Würfeln (Kletterer, Feld, Tour). Schnell: ein Prozentwert je Linie aus der Chronik.
Aufruf: python3 wissen_lernen.py   vergleicht beides am fertigen Massiv Yosemite."""
import json,gzip,struct,os,time
import numpy as np
from zufall import Zufall
HIER=os.path.dirname(os.path.abspath(__file__));W=json.load(open(os.path.join(HIER,'../../daten/wissen_lernen.json'),encoding='utf8'))
def zwischen(tab,x):
    k=sorted((float(a),b) for a,b in tab.items() if a!='_');return float(np.interp(x,[a for a,_ in k],[b for _,b in k]))

class Sicht:
    """Einmal beim Bauen: was man von jeder Route aus sieht. Fünf Punkte je Route stehen für ihre Abschnitte."""
    PUNKTE=(0,.25,.5,.75,1)
    def __init__(s,ordner,stufe=2):
        D=ordner+'/';M=json.load(open(D+'massiv.json'));st=M['pyramide']['stufen'][stufe];res=st['res'];H=np.zeros((st['ny']+600,st['nx']+600),'f4')
        for f in os.listdir(D+'gelaende'):
            if f.startswith('%d_'%stufe) and f.endswith('.mmk'):
                X,Y=map(int,f[:-4].split('_')[1:]);b=gzip.open(D+'gelaende/'+f).read();n,_,z0,dz=struct.unpack('<HHff',b[4:16])
                e=np.frombuffer(b,'<u2',n*n,16).reshape(n,n).astype('u4');e[:,0]=np.cumsum(e[:,0]);z=z0+np.cumsum(e,1)%65536*dz;H[Y*512:Y*512+n,X*512:X*512+n]=z[:H.shape[0]-Y*512,:H.shape[1]-X*512]
        F=json.load(open(D+'felder.json'));roh=open(D+'felder.bin','rb').read();N=F['n'];sp={c['name']:np.frombuffer(roh,'<'+c['typ'],N,c['von']) for c in F['spalten']}
        R=json.load(open(D+'routen.json'));ZF=s.felder=np.unique(np.concatenate([r['felder'] for r in R]));s.namen=[r['name'] for r in R]
        a=np.radians(sp['richtung'][ZF]*2.);fl=sp['richtung'][ZF]==255;b=np.radians(sp['steil'][ZF].astype(float))
        nor=np.c_[np.sin(a)*np.sin(b),-np.cos(a)*np.sin(b),np.cos(b)];nor[fl]=(0,0,1);T=np.c_[sp['x'],sp['y'],sp['z']][ZF].astype(float)+nor*8
        s.zahl=np.zeros((len(R),len(ZF)),int)                      # von wie vielen Abschnitten der Route man das Feld sieht
        for k,r in enumerate(R):
            l=np.array(r['linie'])
            for q in s.PUNKTE:
                p=l[int(q*(len(l)-1))]+[0,0,2];d=T-p;e=np.linalg.norm(d,axis=1);i=np.nonzero((-(d*nor).sum(1)>.05*e)&(e<W['sicht_hoechstens_m']))[0]
                if not len(i):continue
                t=np.linspace(0,1,260)[None];x,y,z=(p[c]+d[i,c][:,None]*t for c in range(3));dd=e[i][:,None]*t
                g=H[np.clip((y/res).round().astype(int),0,H.shape[0]-1),np.clip((x/res).round().astype(int),0,H.shape[1]-1)]
                s.zahl[k,i[~((g>z+6)&(dd>50)&(dd<e[i][:,None]-50)).any(1)]]+=1
        s.sieht=s.zahl>0;nb=np.fromfile(D+'nachbarn.bin',np.dtype([('a','<u4'),('b','<u4'),('l','<u2'),('dz','<i2')]));s.neben=np.zeros_like(s.sieht)
        for k,r in enumerate(R):                                   # auf der Route oder direkt daneben
            m=np.zeros(N,bool);m[r['felder']]=True;w=m.copy();w[nb['b'][m[nb['a']]]]=True;w[nb['a'][m[nb['b']]]]=True;s.neben[k]=w[ZF]
        pos=-np.ones(N,int);pos[ZF]=np.arange(len(ZF));s.linien=[np.unique(pos[r['felder']]) for r in R];s.stein=sp['gefahr_stein'][ZF]>=2
        # Bergseite = nächster Gipfel und Himmelsrichtung (Nord, Ost, Süd, West). Ein Bild zeigt die ganze Seite, so weit man sie vom besten Platz sieht
        G=np.array([(o['x'],o['y']) for o in json.load(open(D+'orte.json')) if o['art']=='gipfel']);xy=np.c_[sp['x'],sp['y']][ZF]
        s.seite=np.argmin(((xy[:,None]-G[None])**2).sum(2),1)*4+(((sp['richtung'][ZF].astype(int)*2+45)%360)//90).astype(int);s.bilder={}
        for q in np.unique(s.seite):
            m=s.seite==q;k=int(s.sieht[:,m].sum(1).argmax());s.bilder[int(q)]=(s.sieht[:,m].mean(),s.sieht[k]&m)
        s.reihe=sorted(s.bilder,key=lambda q:-s.bilder[q][0])           # gut sichtbare Seiten gibt es zuerst zu kaufen
    def gibt_bild(s,anteil):return s.reihe[:int(round(anteil*len(s.reihe)))]
    def foto(s,anteil):
        w=np.zeros(len(s.felder),bool)
        for q in s.gibt_bild(anteil):w|=s.bilder[q][1]
        return w

class Vorrat:
    """Zahlen je Route und Linie, einmal beim Bauen gespeichert. Danach braucht das Spiel für andere keine Felder mehr."""
    def __init__(s,si,foto_anteil):
        P=si.foto(foto_anteil);n=len(si.linien);s.offen=np.zeros(n);s.daneben=np.zeros((n,n));s.sichtbar=np.zeros((n,n))
        for j,l in enumerate(si.linien):
            u=l[~P[l]];s.offen[j]=len(u)/len(l)
            if len(u):s.daneben[:,j]=si.neben[:,u].mean(1);s.sichtbar[:,j]=(si.sieht[:,u]&~si.neben[:,u]).mean(1)
    def unbekannt(s,linie,chronik,art,freie_sicht=None,bild=True,freunde=(),erzaehlt=()):
        """chronik: {Route: wie oft}. freie_sicht: {Route: wie viele dieser Touren gute Sicht hatten}. bild: hat sich das gekaufte Bild besorgt. freunde: Routen, von denen ihm Freunde Bilder geben. erzaehlt: [(Anteil, den er erzählt, sein Unbekannt)]"""
        a=W['nebenbei_schwierigkeit'][art];g=s.offen[linie] if bild else 1.
        for o,n in chronik.items():
            if o not in freunde:g*=1-s.daneben[o,linie]-s.sichtbar[o,linie]*(1-(1-a)**(n if freie_sicht is None else freie_sicht[o]))
        for o in set(freunde):g*=1-s.daneben[o,linie]-s.sichtbar[o,linie]
        for an,fremd in erzaehlt:g*=1-an*(1-fremd)
        return g
def gefahr_chance(risiko,fernglas=False,nah=False):return W['nebenbei_gefahr']['nah_bis_300_m' if nah else 'mit_fernglas' if fernglas else 'ohne_fernglas']*zwischen(W['risikoeinschaetzung'],risiko)
def gibt_bilder_her(sympathie,eigenschaften=(),will_selbst=False):
    """Antwort auf die Frage nach Bildern (P223)"""
    F=W['nach_bildern_fragen']
    if will_selbst:return False
    return sympathie>=F['enge_freunde_ab' if set(F['nur_enge_freunde'])&set(eigenschaften) else 'sympathie_ab']
def weiss_von_tour(sympathie,zusammen=False,in_news=False):return zusammen or in_news or sympathie>=W['nach_bildern_fragen']['enge_freunde_ab']
def spanne(stufe,orientierung):return W['spanne_schwierigkeit'][str(stufe)]*zwischen(W['orientierung_spanne_mal'],orientierung)
def spanne_gefahr(stufe,risiko):return W['spanne_gefahr'][str(stufe)]*zwischen(W['risiko_spanne_mal'],risiko)
def vom_bild(orientierung,risiko):
    """Was man aus einem Bild lernt: Spanne der Schwierigkeit, Anteil der erkannten Gefahrenstellen, Spanne bei der Häufigkeit (P221)"""
    return spanne(1,orientierung),W['bild']['gefahr_erkennen']*zwischen(W['risikoeinschaetzung'],risiko),spanne_gefahr(1,risiko)
def sieht_griffe(form,haken,woher):
    """woher: bild, fernglas oder daneben"""
    G=W['griffe'];return woher=='daneben' or(form in G['formen'] and 0<haken<=G['sichtbar_bis_haken'][woher])
def schaetzt_schwere(wert,steil,form,haken,woher):
    """Mitte der Schätzung. Leichtes und Sichtbares: um den wahren Wert herum. Schweres ohne sichtbaren Riss: nur nach Steilheit und Form (P224)"""
    G=W['griffe']
    if wert<G['ab_wert'] or sieht_griffe(form,haken,woher):return float(wert)
    return min(10.,zwischen(G['nach_steilheit'],steil)+G['ohne_sichtbaren_riss'].get(form,G['ohne_sichtbaren_riss']['sonst']))
def zuschauen(tage):return [b for a,b in sorted((int(k),v) for k,v in W['zuschauen_tage'].items() if k!='_') if tage>=a][-1]
def genau(si,foto_anteil,chronik_liste,art,wurf,freunde=()):
    """Feld für Feld. wurf muss aus (Kletterer, Feld, Tour) kommen, dann ergibt dieselbe Chronik immer dieselben Felder."""
    w=si.foto(foto_anteil).copy();a=W['nebenbei_schwierigkeit'][art]
    for k in chronik_liste:w|=si.neben[k]|(si.sieht[k]&(np.array(wurf.zahlen(len(w)))<a))
    for k in freunde:w|=si.neben[k]|si.sieht[k]
    return w

if __name__=='__main__':
    t=time.time();si=Sicht(os.path.join(HIER,'../../massive/massiv_09_yosemite'));print('Sicht für %d Routen beim Bauen %.1f s'%(len(si.linien),time.time()-t))
    r=Zufall(5);nR=len(si.linien)
    for fa,nm in((.8,'Fotos wie Alpen 1963, 80 %'),(.4,'wie Himalaya 1963, 40 %'),(.2,'wie überall sonst 1963, 20 %')):
        V=Vorrat(si,fa);X={k:[] for k in W['nebenbei_schwierigkeit'] if k!='_'}
        for i in range(4500):
            art=list(X)[i%3];geh=np.array(r.ganze(0,nR-1,r.randint(0,8)),int);ch=dict(zip(*map(list,np.unique(geh,return_counts=True))));gr=r.choice([.05,.15,.15,.15,.3]);fr=r.ganze(0,nR-1,r.choice([0,0,0,1,2]));w=genau(si,fa,geh,art,Zufall(i),fr)
            for j in r.ganze(0,nR-1,6):
                if j not in geh and j not in fr:X[art].append((1-w[si.linien[j]].mean(),V.unbekannt(j,ch,art,freunde=fr),gr))
        for art,x in X.items():
            x=np.array(x);g,s=(x[:,0]<=x[:,2]+1e-9).mean(),(x[:,1]<=x[:,2]+1e-9).mean();print('%-30s %-16s traut sich genau %.1f %%, schnell %.1f %%, unbekannt %.1f und %.1f %%'%(nm,art,100*g,100*s,100*x[:,0].mean(),100*x[:,1].mean()));assert abs(g-s)<=.05*g
    for fa in(.8,.4,.2):
        g=si.gibt_bild(fa);P=si.foto(fa);m=np.isin(si.seite,g);print('Bilder gibt es von %d von %d Bergseiten, ein Bild zeigt im Schnitt %.0f %% der Seite'%(len(g),len(si.reihe),100*np.mean([si.bilder[q][1].sum()/(si.seite==q).sum() for q in g])))
    print('Seiten je Linie im Schnitt %.1f'%np.mean([len(np.unique(si.seite[l])) for l in si.linien]))
    assert gibt_bilder_her(50) and not gibt_bilder_her(49) and not gibt_bilder_her(60,('egoistisch',)) and gibt_bilder_her(68,('wetteifernd',)) and not gibt_bilder_her(90,will_selbst=True) and weiss_von_tour(68) and not weiss_von_tour(60)
    # Gefahren: wie viele Steinschlagstellen auf der Linie er nach seinen Touren kennt
    st=np.nonzero(si.stein)[0];print('Steinschlagfelder auf Routen',len(st))
    for ri in(3,5,8):
        a=gefahr_chance(ri);G=[];S=[]
        for i in range(1500):
            geh=np.array(r.ganze(0,nR-1,r.randint(0,8)),int);k=si.zahl[geh][:,st].sum(0) if len(geh) else np.zeros(len(st),int);G.append((np.array(r.zahlen(len(st)*max(1,k.max()))).reshape(len(st),max(1,k.max()))<a)[np.arange(len(st))[:,None],np.arange(max(1,k.max()))[None]][:, :].__and__(np.arange(max(1,k.max()))[None]<k[:,None]).any(1).mean());S.append((1-(1-a)**k).mean())
        print('Risikoeinschätzung',ri,'Chance je Abschnitt %.0f %%, erkannt genau %.1f %%, schnell %.1f %%'%(100*a,100*np.mean(G),100*np.mean(S)));assert abs(np.mean(G)-np.mean(S))<=.05*np.mean(G)
    # Beispiel: eine Linie und der beste Ort, um sie zu sehen
    V=Vorrat(si,.4);j=int(np.argmax([V.offen[j]*V.sichtbar[:,j].max() for j in range(nR)]));o=int(V.sichtbar[:,j].argmax());print('Beispiel',si.namen[j],'gesehen von',si.namen[o],'sichtbar %.0f %%'%(100*V.sichtbar[o,j]))
    for art in X:print('  ',art,[round(100*V.unbekannt(j,{o:n},art)) for n in range(5)])
    t=time.time();n=0
    for _ in range(20000):V.unbekannt(r.randint(0,nR-1),{1:2,5:1,9:3,20:1},'sucher');n+=1
    print('Eine Linie kostet %.1f Millionstel Sekunden'%((time.time()-t)/n*1e6));print('Spanne Foto bei Orientierung 1, 5, 10',[round(spanne(1,x),2) for x in(1,5,10)],'Zuschauen nach 0, 2, 14 Tagen',[zuschauen(x) for x in(0,2,14)])
    for x in(3,5,8,10):print('Bild bei Können',x,'Schwierigkeit bis zu %.1f daneben, %.0f %% der Gefahrenstellen, Häufigkeit bis zu %.1f Stufen daneben'%(vom_bild(x,x)[0],100*vom_bild(x,x)[1],vom_bild(x,x)[2]))
    # Griffe und Risse an den schweren Feldern der echten Routen
    O=os.path.join(HIER,'../../massive/massiv_09_yosemite/');F=json.load(open(O+'felder.json'));roh=open(O+'felder.bin','rb').read();c={x['name']:np.frombuffer(roh,'<'+x['typ'],F['n'],x['von']) for x in F['spalten']};fo=F['verzeichnis']['baustein']
    k=[i for i in si.felder if c['art'][i]==2 and c['fels'][i]>=6]
    for lo,hi in((6,7),(8,10)):
        q=[i for i in k if lo<=c['fels'][i]<=hi]
        for wo in('bild','fernglas'):
            v=np.array([sieht_griffe(fo[c['baustein'][i]],int(c['haken'][i]),wo) for i in q]);e=np.array([int(c['fels'][i])-schaetzt_schwere(int(c['fels'][i]),float(c['steil'][i]),fo[c['baustein'][i]],int(c['haken'][i]),wo) for i in q])[~v]
            print('Wert %d bis %d, %-8s Risslinie zu sehen an %.0f %% der Stellen. Beim Rest im Schnitt %.1f zu leicht, 80 %% zwischen %.1f und %.1f'%(lo,hi,wo,100*v.mean(),e.mean(),*np.percentile(e,[10,90])))
