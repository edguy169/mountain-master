"""P257 und P307: Bis zu welcher Stufe bleibt der Partner ruhig, und wie wächst sein Vertrauen?"""
import json,os
G=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','partner.json'),encoding='utf8'))['gefahr'];V=G['vertrauen']
def charakter(eig):return G['ruhig_bis']+sum(e in G['plus'] for e in eig)-sum(e in G['minus'] for e in eig)
def stufe(hoehe=0,wochen=1,grosse_wand=False,tote=0,winter=False,allein=False,ohne_seil=False,wand_m=0,fels=0):
    """Wie gefährlich eine Tour klingt, 1 bis 4"""
    gross=hoehe>=6000 or wochen>4 or grosse_wand;gef=hoehe>=8000 or tote>=10 or(gross and(winter or allein))
    x=4 if(hoehe>=8000 or tote>=10)and(winter or allein) else 3 if gef else 2 if gross else 1
    if ohne_seil and fels>=G['ohne_seil']['gilt_ab_fels']:x=4 if wand_m>=G['ohne_seil']['gross_ab_m'] else min(4,x+1)
    return x
def bekannt_als(touren):
    """touren der letzten zwei Jahre: Liste aus (Stufe, Schwere). Was man einem anderen ehrlich über sich erzählt"""
    for s in(4,3,2):
        if sum(a>=s for a,_ in touren)>=V['bekannt_als']['touren_mindestens'] or any(a>=s and b>=7 for a,b in touren):return s
    return 1
class Grenze:
    def __init__(s,eig=(),vorher=1):
        """vorher: wofür man bekannt war, als man ein Paar wurde (bekannt_als)"""
        s.start=charakter(eig);s.oben=min(4,V['hoechstens']['normal']+s.start-G['ruhig_bis']);s.wert=max(s.start,min(vorher,s.oben));s.gut=0;s.letzter={}
    def ruhig(s,kind=False):return s.wert-(G['minus_kind_unter_6'] if kind else 0)
    def aerger(s,stufe,kind=False,monat=None):
        """monat: laufender Monat. Dieselbe oder eine kleinere Stufe regt ihn höchstens einmal in zwölf Monaten auf"""
        d=max(0,stufe-s.ruhig(kind))
        if not d:return 0
        if monat is not None:
            if any(k>=stufe and monat-m<G['dieselbe_stufe_hoechstens_einmal_in_monaten'] for k,m in s.letzter.items()):return 0
            s.letzter[stufe]=monat
        return G['darueber_sympathie'][min(d,3)-1]
    def heimgekommen(s,stufe,ehrlich=True,gesund=True,alle_leben=True,aufgeflogen=False,kind=False):
        if aufgeflogen or not gesund or not alle_leben:s.wert=s.start;s.gut=0;return
        if ehrlich and stufe>s.ruhig(kind):
            s.gut+=1
            if s.gut>=V['je_touren'] and s.wert<s.oben:s.wert+=V['dann_mehr'];s.gut=0
def vor_dem_paar(eig,stufe,antwort='Wahrheit',ruhm=0,klettert=False,sympathie=68):
    """Er fragt, was man da oben macht. Gibt Sympathie danach, was er weiß, und wie es weitergeht"""
    c=charakter(eig)
    if stufe<=c:return sympathie,stufe,'Paar'
    if klettert or ruhm>=G['ruhm_ganzes_land']:antwort='Wahrheit'
    weiss={'Wahrheit':stufe,'herunterspielen':stufe-1,'ausweichen':1}[antwort];d=max(0,weiss-c)
    x=sympathie-(G['darueber_sympathie'][min(d,3)-1] if d else 0)
    return x,weiss,'Paar' if x>=68 else 'weitere Treffen' if x>=45 else 'nichts daraus'
def leben(eig,vorher,stufe,je_jahr,jahre=10):
    """Sympathie nach jedem Jahr, wenn man je_jahr Touren dieser Stufe macht"""
    g=Grenze(eig,vorher);x=75;L=[]
    for m in range(jahre*12):
        x=min(80,x+1)
        if m%12<je_jahr:x-=g.aerger(stufe,monat=m);g.heimgekommen(stufe)
        if m%12==11:L.append(x)
        if x<45:return L+['denkt ans Gehen']
    return L
if __name__=='__main__':
    for n,e in(('normal',()),('ängstlich',('ängstlich',)),('abenteuerlustig',('abenteuerlustig',))):
        for v in(1,4):
            print('%-16s kannte einen mit Stufe %d, sechsmal im Jahr ohne Seil:'%(n,v),leben(e,v,4,6))
    assert 'denkt ans Gehen' not in leben((),4,4,6) and 'denkt ans Gehen' in leben(('ängstlich',),1,4,6)
    g=Grenze((),3);assert g.aerger(3)==0 and g.aerger(3,True)==5 and g.aerger(4)==5
    g.heimgekommen(3,gesund=False);assert g.aerger(3)==5
    assert Grenze(('abenteuerlustig',),4).aerger(4)==0 and Grenze(('waghalsig','furchtlos'),1).aerger(4)==0
    for n,e in(('abenteuerlustig',('abenteuerlustig',)),('normal',()),('ängstlich',('ängstlich',))):
        print('%-16s ab Sympathie 68:'%n,{k:{a:vor_dem_paar(e,k,a)[0::2] for a in('Wahrheit','herunterspielen','ausweichen')} for k in(3,4)})
    assert vor_dem_paar(('ängstlich',),4)[2]=='nichts daraus' and vor_dem_paar((),4)[2]=='weitere Treffen' and vor_dem_paar((),2)[2]=='Paar'
    B={'einmal kleine Tour ohne Seil':[(stufe(ohne_seil=True,wand_m=100,fels=5),3)],'einmal große Wand ohne Seil, mittelschwer':[(stufe(ohne_seil=True,wand_m=500,fels=5),5)],'dreimal große Wand ohne Seil':[(stufe(ohne_seil=True,wand_m=500,fels=5),5)]*3,'El Capitan ohne Seil':[(stufe(ohne_seil=True,wand_m=900,fels=8),9)],'Achttausender im Winter, mit Seil':[(stufe(8100,12,winter=True),8)],'drei normale Achttausender':[(stufe(8100,12),6)]*3,'Alpen mit Seil':[(stufe(4000),4)]*10}
    R={k:bekannt_als(x) for k,x in B.items()};print(R);assert list(R.values())==[1,1,4,4,4,3,1]
    print('ok')
