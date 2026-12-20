# Wenn auf einer Expedition etwas schiefgeht (P178). Baut auf entscheiden.py (P170) auf.
# Jede Krise läuft gleich: Auswege sammeln, der Reihe nach prüfen (geht es sich aus, ist es ihm nicht zu gefährlich), dann fragt man das Team.
import json,math,os
import entscheiden as E
K=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../daten/wenn_es_schiefgeht.json'),encoding='utf8'))

class Stand:
    """Was noch da ist. tage: bis Saisonende, Genehmigung oder das Essen vorbei ist, das Kürzeste zählt."""
    def __init__(s,tage,leute,traeger=0,flaschen=0,geld=0,essen_tage=999):
        s.tage=min(tage,essen_tage);s.leute=leute;s.traeger=traeger;s.flaschen=flaschen;s.geld=geld
class Ausweg:
    """Was es kostet. Der Planer (P98) füllt die Zahlen. bringt_tage: Nachschub verlängert die Zeit."""
    def __init__(s,name,tage,gefahr,leute=2,traeger=0,flaschen=0,geld=0,bringt_tage=0,andere_route=False):
        s.__dict__.update({k:v for k,v in locals().items() if k!='s'})

def zwischen(tab,x):
    k=sorted(int(i) for i in tab)
    if x<=k[0]:return tab[str(k[0])]
    for a,b in zip(k,k[1:]):
        if x<=b:return tab[str(a)]+(tab[str(b)]-tab[str(a)])*(x-a)/(b-a)
    return tab[str(k[-1])]

def reserve(p):
    r=K['reserve'][next((n for n in('waghalsig','vorsichtig') if n in p.eig),'normal')]
    return r*(K['stur_rechnet_mit_reserve_mal'] if 'stur' in p.eig else 1)

STUFE=['training','normal','gross','traum']
def route_wechseln(gipfel,route):
    """Das Ziel hat zwei Teile, Gipfel und Route, jeder mit eigenem Gewicht (P183). Gibt gern, notfalls oder zuletzt. Verboten ist nichts,
    es zählt dann nur noch, wie wichtig ihm der Gipfel ohne seine Route ist."""
    if gipfel==route=='training':return 'gern'
    d=STUFE.index(gipfel)-STUFE.index(route);return 'gern' if d>=2 else 'notfalls' if d==1 else 'zuletzt'
def wichtiger(gipfel,route):return max(gipfel,route,key=STUFE.index)

def leiter_waehlt(leiter,stand,wege,ziel,zufall,halb=True,route=None):
    """wege: vom ehrgeizigsten zum kleinsten Ausweg. Er nimmt den ersten, der sich ausgeht und unter seiner Grenze liegt.
    ziel ist das Gewicht des Gipfels, route das der Route. Ohne route zählt nur ziel.
    zufall: eine Zahl aus der Normalverteilung, einmal je Krise gezogen. Gibt (Ausweg oder None, Gründe)."""
    irr=math.exp(zufall*zwischen(K['irrtum_fuehrung'],leiter.k['fuehrung']));f=irr*(1+reserve(leiter));nein=[]
    w_=route_wechseln(ziel,route) if route else 'gern';gz=wichtiger(ziel,route) if route else ziel
    if w_!='gern':wege=[x for x in wege if not x.andere_route]+[x for x in wege if x.andere_route]
    for w in wege:
        gr=E.grenze(leiter,ziel if w.andere_route else gz,halb=halb)
        if w.andere_route and 'starr' in leiter.eig:nein.append((w.name,'zu starr'));continue
        if w.tage*f>stand.tage+w.bringt_tage:nein.append((w.name,'Zeit'));continue
        if w.leute>stand.leute or w.traeger>stand.traeger:nein.append((w.name,'Leute'));continue
        if w.flaschen*(1+reserve(leiter))>stand.flaschen:nein.append((w.name,'Sauerstoff'));continue
        if w.geld>stand.geld:nein.append((w.name,'Geld'));continue
        if w.gefahr>gr:nein.append((w.name,'zu gefährlich'));continue
        return w,nein
    return None,nein

def geld_knapp(leiter,fehlt,erspartes,ziel,traeger,lohn_am_tag,tage):
    """Reihenfolge: selbst zahlen, wenn ihm das Ziel das wert ist, sonst Hochträger heimschicken, sonst Schluss."""
    anteil={'training':0,'normal':.1,'gross':.4,'traum':.8}[ziel]
    if fehlt<=erspartes*anteil:return 'zahlt selbst',0
    weg=math.ceil(fehlt/max(1,lohn_am_tag*tage))
    return ('schickt Hochträger heim',weg) if weg<=traeger else ('Schluss',traeger)

def ueberfaellig(mit_funk,verpasst=0,tage_danach=0.):
    U=K['ueberfaellig'];return verpasst>=U['mit_funk_verpasste_meldungen'] if mit_funk else tage_danach>=U['ohne_funk_tage_nach_verabredung']

def haelt_durch(hoehe,schutz,essen_tage=0,verletzt=0,oedem=False):
    """verletzt: 0 bis 4 wie bei den Verletzungen"""
    if oedem:return min(2,haelt_durch(hoehe,schutz,essen_tage,verletzt))
    if verletzt>=4:schutz='nichts'
    elif verletzt==3 and schutz=='zelt':schutz='biwak'
    t=next(v for h,v in K['haelt_durch_tage'][schutz] if hoehe<=h)
    return t+(essen_tage if schutz=='zelt' and hoehe<=K['zelt_zaehlt_essen_bis_m'] else 0)

def aussicht(hoehe,schutz,tage_vermisst,tage_hin,essen_tage=0,tage_zurueck=None,verletzt=0,oedem=False):
    """Wie in P170: reicht die Zeit, ist sie gut, reicht sie halb, gering, sonst keine. Es zählen Hinweg und Rückweg bis ins nächste Lager, der Rückweg dauert sonst halb so lang."""
    rest=haelt_durch(hoehe,schutz,essen_tage,verletzt,oedem)-tage_vermisst;weg=tage_hin+(tage_hin/2 if tage_zurueck is None else tage_zurueck)
    return 'gut' if rest>=weg else 'gering' if rest>=weg/2 and rest>0 else 'keine'

def suchtrupp(gruppe,naehe,ziel,gefahr,auss):
    """Wer geht heute suchen? Ohne Aussicht keiner mehr, außer den Engsten, und die nur bei halber Grenze."""
    R=[]
    for p in gruppe:
        n=naehe.get(p.name,'team')
        gr=E.grenze_rettung(p,n,ziel,auss if auss!='keine' else 'gut')
        if auss=='keine':gr=gr*E.W['dableiben_anteil_der_grenze'] if n in('eng','freund') else -1
        if gefahr<=gr:R.append(p)
    if auss=='keine':                                    # nur die Engsten, ein Freund höchstens als Begleiter
        E_=[p for p in R if naehe.get(p.name)=='eng'];R=E_ if len(E_)!=1 else E_+[p for p in R if p not in E_][:1]
    return R if len(R)>=2 else []                        # allein sucht niemand

def von_aussen(zustand,gelaende,hoehe,helfer_da,tage_runter,haelt_tage,hilft_mit=False):
    """Braucht es Hilfe von außen? zustand: 'geht' oder 'liegt'."""
    H=K['rettung_helfer'];n=H['gehen'] if zustand=='geht' else H[gelaende]+(H['ueber_7000_mehr'] if hoehe>7000 else 0)
    if zustand=='liegt' and hoehe>8000 and not hilft_mit:return True,n,'über 8.000 m bekommt ihn keiner herunter'
    if helfer_da<n:return True,n,'zu wenig Leute'
    if tage_runter>haelt_tage:return True,n,'dauert zu lange'
    return False,n,'schaffen es selbst'
def meldung_tage(funk,gehtage_bis_telefon):return 0 if funk else gehtage_bis_telefon/K['bote_tempo_mal']

def nach_tod(p,ziel,naehe,ursache,tote,gefahr,fuer,leiter=None,auftrag=True,hochtraeger=False,mehr_lohn=False,unglueck=1):
    """Macht p nach der Pause weiter? Dieselbe Rechnung wie beim Mitgehen in P170, dazu Schreck und Trauer."""
    T=K['tod'];m=1.
    for n,f in T['eigenschaft'].items():
        if n in p.eig:m*=f
    ab=T['je_weiteres_unglueck']*(unglueck-1)+T['ursache'][ursache]+min(T['mehr_tote_hoechstens'],T['je_weiterer_toter']*(tote-1))+T['naehe'][naehe]*m
    a=E.grenze(p,ziel)-gefahr-ab+E.zuschlag(p,fuer,leiter,auftrag)+hochtraeger*T['hochtraeger_braucht_den_lohn']+mehr_lohn*T['mehr_lohn']
    return ('macht weiter' if a>=T['macht_weiter_ab'] else 'bleibt unten' if a>=T['bleibt_unten_ab'] else 'geht heim'),a
def pause(unglueck=1,eng=False):T=K['tod'];return (T['pause_enge_tage'] if eng else T['pause_tage'])+T['pause_je_weiteres_unglueck']*(unglueck-1)
def hochtraeger_machen_weiter(antworten):
    return sum(x!='macht weiter' for x in antworten)<=K['tod']['hochtraeger_hoeren_auf_wenn_anteil_weg']*len(antworten)
