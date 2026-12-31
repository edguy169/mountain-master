# Die eigene Karte (P168, P179). Niemand rechnet mit dem echten Berg, jeder nur mit dem, was er weiß.
# Berg = Wahrheit. Wissen = was einer davon kennt, dazu der letzte Stand von allem, was sich ändert (Lager, Seile, Leute).
import json,os,zlib
import numpy as np
from scipy.sparse import csr_matrix
from scipy.sparse.csgraph import dijkstra
import sys as _s,os as _o;_s.path.insert(0,_o.path.join(_o.path.dirname(_o.path.abspath(__file__)),'..'));import packung as PK      # gepackte Kartendateien (Schritt 4c)
import krise as KR, entscheiden as E
from zufall import Zufall
W=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../daten/wissen_und_wege.json'),encoding='utf8'))

class Berg:
    """von, nach, stunden: alle Schritte von Feld zu Feld. schwer 1 bis 10, gefahr 0 bis 8, hoehe in m, platz = guter Lagerplatz."""
    def __init__(s,von,nach,stunden,schwer,gefahr,hoehe,platz,laenge=None):
        s.laenge=laenge
        s.von=von;s.nach=nach;s.stunden=stunden;s.schwer=schwer.astype(float);s.gefahr=gefahr.astype(float);s.hoehe=hoehe;s.platz=platz;s.n=len(schwer)

def berg_aus_massiv(ordner):
    """Liest ein fertiges Massiv (FORMAT.md). Gefahr 0 bis 8 ist hier nur grob aus den drei Anzeigestufen, im Spiel rechnen P102 bis P104."""
    F=json.load(open(os.path.join(ordner,'felder.json'),encoding='utf8'));roh=PK.felder_roh(ordner);n=F['n']
    sp={c['name']:np.frombuffer(roh,'<'+c['typ'],n,c['von']) for c in F['spalten']}
    N=PK.nachbarn(ordner)
    von=np.r_[N['a'],N['b']].astype(int);nach=np.r_[N['b'],N['a']].astype(int);l=np.r_[N['l'],N['l']].astype(float);dz=np.r_[N['dz'],-N['dz']].astype(float)
    sch=np.maximum(1,np.maximum(sp['fels'],sp['eis']));sch=np.where(sp['art']==3,10,sch)
    gef=np.minimum(8,2.*sp['gefahr_law']+1.5*sp['gefahr_stein']+2.5*sp['gefahr_serac'])
    return Berg(von,nach,l/3500+np.maximum(dz,0)/350+np.maximum(-dz,0)/900,sch,gef,sp['z'].astype(float),sp['lager']>=2,np.maximum(1,l)),sp

class Wissen:
    def __init__(s,berg,name=''):
        s.b=berg;s.name=name;s.s=np.zeros(berg.n,'u1');s.g=np.zeros(berg.n,'u1');s.stand={};s.warnung={};s.abgesucht=set()   # warnung: Feld -> (Zuschlag, gilt bis Tag)
        # stand: Ding -> (Zustand, Tag, von wem)
        r=Zufall(zlib.crc32(name.encode()));s.irr=-1.+2.*np.array(r.zahlen(2*berg.n)).reshape(2,berg.n)            # sein Irrtum je Feld bleibt gleich
    def lerne(s,felder,stufe,gefahr=None):
        s.s[felder]=np.maximum(s.s[felder],stufe);s.g[felder]=np.maximum(s.g[felder],stufe if gefahr is None else gefahr)
    def geklettert(s,felder):                        # selbst gegangen: bekannt. Wie oft etwas kommt, weiß man davon noch nicht
        s.lerne(felder,3,2)
    def erfaehrt(s,ding,zustand,tag,von='selbst'):    # nur Neueres zählt
        if ding not in s.stand or s.stand[ding][1]<tag:s.stand[ding]=(zustand,tag,von);return True
        return False
    def passiert(s,felder,tag,art):
        """Hier ist etwas abgegangen, und er weiß es. Danach hält er die Stelle für gefährlicher."""
        z,d=W['nach_abgang'][art]
        for f in felder:s.warnung[int(f)]=(z,tag+d)
        s.lerne(np.array(sorted(felder)),0,2)
    def erzaehlt_von(s,o,anteil=1.,dinge=None,zufall=None):
        """o erzählt: alles eine Stufe schlechter. anteil und dinge bestimmt der Erzähler (P145)."""
        m=np.ones(s.b.n,bool) if anteil>=1 else np.array(zufall.zahlen(s.b.n))<anteil
        for a,q in((s.s,o.s),(s.g,o.g)):a[m]=np.maximum(a[m],np.maximum(q[m].astype(int)-1,0))
        s.warnung.update({f:v for f,v in o.warnung.items() if m[f] and v[1]>s.warnung.get(f,(0,-1))[1]})
        for d,(z,t,_) in o.stand.items():
            if dinge is None or d in dinge:s.erfaehrt(d,z,t,o.name)
    def schaetzt(s,p,tag=0):
        """Schwierigkeit und Gefahr, wie p sie sich vorstellt."""
        v=.5 if 'pessimistisch' in p.eig else -.5 if 'optimistisch' in p.eig else 0;R=[]
        for i,(wahr,st,sp,ann) in enumerate(((s.b.schwer,s.s,W['spanne_schwierigkeit'],W['grau_annahme']['schwer']),(s.b.gefahr,s.g,W['spanne_gefahr'],W['grau_annahme']['gefahr']))):
            f=np.array([sp[str(k)] for k in range(4)])[st];R.append(np.where(st>0,np.clip(wahr+f*(s.irr[i]+v),1 if i==0 else 0,10),ann))
        for f,(z,bis) in s.warnung.items():
            if tag<=bis:R[1][f]=min(10,R[1][f]+z)
        return R

def merkmal(p,tab):return tab[next((n for n in tab if n!='normal' and n in p.eig),'normal')]

def wege(p,w,start,ziel,feld='eis',meiden=(),wieviele=3,spur=(),grau_egal=False,tag=0):
    """Bis zu drei verschiedene Linien auf der Karte von p. Jede mit Stunden, Gefahr, schwerster Stelle, Anteil Grau und den Lücken."""
    b=w.b;sch,gef=w.schaetzt(p,tag);zu=sch-p.k[feld]>=W['zu_schwer_ab'];zu[list(meiden)]=True;ok=~zu[b.nach]&(~zu[b.von]|(b.von==start))   # durch zu Schweres führt kein Weg
    mal=1+.25*np.maximum(0,sch-1)+merkmal(p,W['gewicht_gefahr'])*gef
    if len(spur):mal[list(spur)]*=W['spur_stunden_mal']
    grau=w.s==0;erl=merkmal(p,W['grau_hoechstens']);auf=np.ones(b.n);out=[];gesehen=[]
    for _ in range(wieviele*2):
        best=None
        for extra in((0,) if grau_egal else (0,1,3,10,40)):           # so lange Umwege um das Graue suchen, bis es wenig genug ist
            k=mal*auf*(1+extra*grau);c=b.stunden*(k[b.von]+k[b.nach])/2
            d,v=dijkstra(csr_matrix((c[ok],(b.von[ok],b.nach[ok])),shape=(b.n,b.n)),indices=start,return_predecessors=True)
            if not np.isfinite(d[ziel]):break
            l=[ziel]
            while l[-1]!=start:l.append(v[l[-1]])
            l=np.array(l[::-1]);a=float(grau[l].mean())
            if best is None or a<best['grau']-.001:best=dict(felder=l,grau=a)
            if a<=erl:break
        if best is None:break
        l=best['felder'];auf[l]*=W['andere_linie_aufschlag']
        if any(len(np.intersect1d(l,o))>.7*len(l) for o in gesehen):continue
        gesehen.append(l);lu=[];i=0
        g=grau[l]
        while i<len(l):                                                # zusammenhängende graue Stücke
            if g[i]:
                j=i
                while j+1<len(l) and g[j+1]:j+=1
                lu.append(l[i:j+1]);i=j
            i+=1
        best.update(stunden=stunden(b,l,sch),gefahr=linie_gefahr(gef,l),schwerste=float(sch[l].max()),luecken=lu,geht=best['grau']<=erl);out.append(best)
        if len(out)==wieviele:break
    return out
def linie_gefahr(gef,l):return float(np.clip(gef[l].mean()*6+gef[l].max()*4,0,100))   # im Spiel kommt die Chance je Feld aus P102 bis P104
def stunden(b,l,sch):
    z=b.hoehe[l];dz=np.diff(z);return float(np.sum((np.maximum(dz,0)/350+np.maximum(-dz,0)/900+60/3500)*(1+.25*np.maximum(0,(sch[l][1:]+sch[l][:-1])/2-1))))

def auswege(leiter,w,basis,gipfel,linie,lager,seile,kaputt,tag,seilgefahr=0,feld='eis'):
    """Baut die Auswege für krise.leiter_waehlt nur aus dem, was der Leiter weiß.
    linie: geplante Felder. lager: Felder der Lager. kaputt: was er für zerstört hält, Felder. Gibt (Auswege, Linien dazu)."""
    sch,gef=w.schaetzt(leiter,tag);b=w.b;L=np.asarray(linie);pos={int(f):i for i,f in enumerate(L)};steht=[f for f in lager if w.stand.get(('lager',int(f)),('weg',0,''))[0]=='steht']
    def tage(li,lg,neu_ab):                             # Wegbau, Lasten, Gipfelgang (P98), nur für das, was noch fehlt
        fe=len([f for f in lg if f not in steht]);return max(1,stunden(b,li[neu_ab:],sch)*W['wegbau_tage_je_stunde'])+fe*W['lasten_tage_je_lager']+len(lg)+W['gipfelgang_tage_extra']
    def gf(li):return linie_gefahr(gef,li)
    k=[pos[f] for f in kaputt if f in pos];ab=min(k) if k else len(L)-1
    A=[KR.Ausweg('reparieren und weiter wie geplant',tage(L,lager,ab),gf(L),4,4)];Z=[L]
    wen=[f for i,f in enumerate(lager) if i%2==1 or i==len(lager)-1]
    A.append(KR.Ausweg('weniger Lager',tage(L,wen,ab),min(100,gf(L)+7),4,2));Z.append(L)
    for r in wege(leiter,w,basis,gipfel,feld,meiden=[int(f) for f in kaputt],spur=L[:ab],tag=tag):
        l=r['felder'];gem=0
        while gem<min(len(l),len(L)) and l[gem]==L[gem]:gem+=1
        t=tage(l,[l[int(len(l)*x)] for x in(.3,.5,.7,.85)] if gem<5 else [f for f in lager if f in set(l[:gem])]+[l[int(gem+(len(l)-gem)*x)] for x in(.4,.8)],gem)
        if r['geht']:A.append(KR.Ausweg('andere Route',t,gf(l),4,4,andere_route=True));Z.append(l)
        else:A.append(KR.Ausweg('erst erkunden, dann andere Route',t+W['erkunden_tage'],gf(l),4,4,andere_route=True));Z.append(l)
    return A,Z

def weiss_ort(w,gruppe,linie,tag):
    """Wie genau weiß der Suchende, wo die Vermissten sind? Gibt (Felder zum Absuchen, Wert für entscheiden.findet_vermissten)."""
    V=W['vermisst_ort'];s=w.stand.get(('gruppe',gruppe))
    if s and s[1]>=tag and s[0][0]=='gesehen':return [s[0][1]],V['gesehen_heute']
    if linie is not None and s:                         # Plan bekannt: ab der letzten Meldung die Linie hinauf
        i=int(np.argmin(np.abs(np.asarray(linie)-s[0][1])));return list(linie[i:]),V['plan_bekannt']
    if s:                                               # nur die Richtung: alles im Umkreis, der mit jedem Tag größer wird
        x=s[0][1];b=w.b;r=W['suche_umkreis_m_je_tag']*max(1,tag-s[1]);d=dijkstra(csr_matrix((b.laenge,(b.von,b.nach)),shape=(b.n,b.n)),indices=x,limit=r);return [int(i) for i in np.argsort(d) if d[i]<=r],V['nur_richtung']
    return list(range(w.b.n)),V['nichts']

def findet(p,w,felder,ort,std,wetter='gut'):
    """Chance, sie heute zu finden. Je mehr Felder in Frage kommen, desto weniger schafft man davon. Abgesuchtes merkt er sich."""
    f=[x for x in felder if x not in w.abgesucht]
    if not f:return 0.,[]
    n=int(W['suche_felder_je_stunde']*W['suche_sicht'][wetter]*std);w.abgesucht|=set(f[:n])
    return E.findet_vermissten(p.k['orientierung'],p.k['ueberleben'],ort,std,wetter)*min(1,n/len(f)),f[:n]

def unterwegs(p,w,hier,gipfel,lager,linie,chance,wetter='gut',tag=0,tageslicht=8,feld='eis',flasche=None):
    """Die Möglichkeiten am Berg für entscheiden.wunsch, aus der eigenen Karte: weiter wie geplant, Umweg, zurück.
    chance(feld): wie wahrscheinlich dort etwas kommt, aus Sicht von p."""
    sch,gef=w.schaetzt(p,tag);R=[]
    def m(art,l,ziel):
        t=stunden(w.b,l,sch);c=1-np.prod([1-chance(gef[f]) for f in l]);R.append((E.Moeglichkeit(art,t,chance=float(c),summe=float(p.k[feld]-sch[l].max()),wetter=wetter,rueckweg=E.stunden_bis_leer(p,flasche)/max(.5,t*(1.6 if ziel else 1)),nacht=t>tageslicht,zum_ziel=ziel),l))
    if linie is not None and len(linie)>1:m('weiter',np.asarray(linie),True)
    for r in wege(p,w,hier,gipfel,feld,meiden=list(w.warnung) if w.warnung and hier not in w.warnung else (),wieviele=1,tag=tag):
        if r['geht']:m('umweg',r['felder'],True)
    for r in wege(p,w,hier,lager,feld,wieviele=1,grau_egal=True,tag=tag):m('zurück',r['felder'],False)
    return R

def sieht(b,von,feld,breite):
    """Freie Sicht zwischen zwei Feldern im Testgelände (Raster). Im Spiel kommt das aus P104."""
    y0,x0=divmod(von,breite);y1,x1=divmod(feld,breite);n=max(abs(y1-y0),abs(x1-x0))
    if n<2:return True
    t=np.linspace(0,1,n+1)[1:-1];y=np.rint(y0+(y1-y0)*t).astype(int);x=np.rint(x0+(x1-x0)*t).astype(int)
    return bool(np.all(b.hoehe[y*breite+x]<=b.hoehe[von]+12+(b.hoehe[feld]-b.hoehe[von])*t))
