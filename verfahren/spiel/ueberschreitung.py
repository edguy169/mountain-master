"""Überschreitungen (P316). Es gibt keine Liste möglicher Überschreitungen. Gemerkt wird nur, was schon gemacht wurde:
je Verbindung von Gipfel zu Gipfel (ohne Richtung und ohne Route) und je einzelnem Berg, wie oft."""
import json,os,collections
W=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten')
U=json.load(open(os.path.join(W,'ueberschreitungen_1963.json'),encoding='utf8'))
SZENE=json.load(open(os.path.join(W,'startansehen_1963.json'),encoding='utf8'))['ansehen_statt_bergwert']
def szene(b):
    """b ist der Bergwert, '8000' steht für einen der 14 Hauptgipfel (draußen 50, bei Everest, K2, Nanga Parbat und Annapurna '8000b' mit 100), '8000n' für einen Nebengipfel ab 8.000 m, '7000' für jeden Siebentausender ohne höheren Wert"""
    return SZENE['hauptgipfel_8000'] if b in('8000','8000b') else 70 if b=='8000n' else SZENE['7000er'] if b=='7000' else SZENE[str(b)]
rb=lambda b:{'8000':50,'8000b':100,'8000n':25,'7000':25}.get(b,b)
STUFE={5:.5,6:1,7:2,8:3,9:5,10:7,11:10,12:15,13:23}
mal=lambda s:.2 if s<=4 else STUFE[s] if s<=13 else 23*1.5**(s-13)
class Buch:
    """Merkt sich, was es schon gab"""
    def __init__(s):s.n=collections.Counter()
    @staticmethod
    def teile(gipfel):return [frozenset(p) for p in zip(gipfel,gipfel[1:])] if len(gipfel)>1 else [gipfel[0]]
    def zuschlag(s,gipfel):
        t=set(s.teile(gipfel));Z=U['zuschlag'];a=U['neu_ab_anteil']*len(t)
        if sum(s.n[x]==0 for x in t)>=a:return Z['erster']
        return Z['erste_wiederholung'] if sum(s.n[x]<=1 for x in t)>=a else Z['danach']
    def eintragen(s,gipfel):
        for x in set(s.teile(gipfel)):s.n[x]+=1
def ist_eine(gipfel,hoehe=0,andere_seite_hinunter=False,ins_basislager=False):
    """gipfel in der Reihenfolge, wie sie erreicht wurden"""
    if ins_basislager:return False
    return len(set(gipfel))>=2 or (andere_seite_hinunter and hoehe>=U['ein_berg_ab_m'])
def wert(stuecke,zuschlag=1,rang=1,preise=0):
    """stuecke: je Gipfel (Bergwert, Stufe des Stücks dorthin, eigene Rekorde). Jeder Gipfel zählt nur einmal"""
    return sum(szene(b)*mal(s)*r for b,s,r in stuecke)*zuschlag*rang+preise
def ruhm(stuecke,zuschlag):
    """Draußen zählt die Schwierigkeit nicht. Ohne Rekord kein Ruhm"""
    r=[(rb(b),k) for b,_,k in stuecke]
    return sum(b*k for b,k in r)*zuschlag if zuschlag>=1.5 else sum(b*k for b,k in r if k>1)
if __name__=='__main__':
    b=Buch();L=['Lhotse','Lhotse Mitte','Lhotse Shar'];st=[('8000',7,2),('8000n',8,5),('8000n',7,5)];P=U['preis_erster_achttausender_ueberhaupt']  # Lhotse 1963 erst 2 oben, also erste Wiederholung
    z=b.zuschlag(L);print('Lhotse mit Sauerstoff, als Erster',wert(st,z,preise=P),'Ruhm',ruhm(st,z));assert z==2 and round(wert(st,z,preise=P))==9300 and ruhm(st,z)==700
    o=[('8000',9,4),('8000n',9,10),('8000n',8,10)];print('Ohne Sauerstoff, dazu die Preise',wert(o,z,preise=1500+P));assert round(wert(o,z,preise=1500+P))==21700
    b.eintragen(L);assert b.zuschlag(L[::-1])==1.5                       # andere Richtung ist dieselbe Überschreitung
    assert b.zuschlag(['Lhotse','Lhotse Mitte'])==1.5                      # ein Teil davon ist nicht neu
    assert b.zuschlag(['Zacken']+L)==1.5 and b.zuschlag(['Nuptse']+L[:2])==2 # ein Zacken mehr reicht nicht, die Hälfte neu schon
    b.eintragen(L);assert b.zuschlag(L)==1.1
    e=Buch();assert e.zuschlag(['Everest'])==2;e.eintragen(['Everest']);assert e.zuschlag(['Everest'])==1.5 and e.zuschlag(['Nanga Parbat'])==2
    assert ist_eine(['Everest'],8849,True) and not ist_eine(['Eiger'],3967,True) and ist_eine(['Eiger','Mönch']) and not ist_eine(['Eiger','Mönch'],ins_basislager=True)
    print('Everest über den Westgrat und hinunter zum Südsattel, 1963',wert([('8000b',8,3)],2,1.05,U['preis_erster_achttausender_ueberhaupt']));print('ok')
