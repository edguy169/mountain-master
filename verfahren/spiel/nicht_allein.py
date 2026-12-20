"""P309: Wer darf am Berg zusammen oder allein los, und wie teilt man Seilschaften ein?"""
import json,os
N=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','leiten.json'),encoding='utf8'))['nicht_allein']
def darf_los(leute,spalten=False,weg_suchen=False,bekannt=True,fixseile=False,tag=True,gute_sicht=True,gesund=True,spieler_selbst=False,stil_allein=False):
    """Antwort und Grund"""
    if leute>=2 or stil_allein:return True,''
    if weg_suchen:g='niemand sucht allein den Weg'
    elif not gesund:g='krank oder verletzt'
    elif not(tag and gute_sicht):g='Nacht oder schlechte Sicht'
    elif not fixseile and(spalten or not bekannt):g='Spalten' if spalten else 'Weg unbekannt'
    else:return True,''
    return spieler_selbst,g
def seilschaften(n,gelaende,jetzt=None):
    """So teilt sich ein Trupp von n Leuten auf Seile auf. Das Gelände entscheidet, unterwegs wird neu gemischt.
    gletscher: 3 bis 6 an einem Seil. fels: zu zweit, bei ungerader Zahl einmal zu dritt. firn: bleibt wie es ist (2 bis 4)"""
    if n<2:return [n] if n else []
    if gelaende=='firn' and jetzt and sum(jetzt)==n and all(2<=x<=4 for x in jetzt):return jetzt
    k=max(1,n//(3 if gelaende=='gletscher' else 2));return [n//k+(i<n%k) for i in range(k)]
LAST=((0,1),(.25,1.05),(.5,1.17),(.75,1.36),(1,1.65),(4/3,2.2))   # Tabelle zur Last in Kapitel 2
def zeit_mal(anteil):
    for (a,x),(b,y) in zip(LAST,LAST[1:]):
        if anteil<=b+1e-9:return x+(y-x)*(anteil-a)/(b-a)
def seile_legen(leute,meter,kraft=6,hoehe=.76,jahr_kg=4.0):
    """Zwei gehen vorn, alle weiteren kommen am fertigen Seil nach und tragen. Wie viel langsamer die vorn durch die Last sind. None heißt, es passt nicht auf einmal"""
    kann=(9+4.5*kraft)*hoehe*.72;kg=meter/50*jahr_kg;vorn=max(0,kg-(leute-2)*kann)/2/kann
    return None if vorn>4/3 else zeit_mal(vorn)
if __name__=='__main__':
    for n in(2,3,4):print('500 m Fixseil, steiles Eis, 6.500 m, Kraft 6,',n,'Leute, vorn dauert es',round(seile_legen(n,500),2),'mal so lang')
    for n in range(1,13):print(n,'Leute | Gletscher',seilschaften(n,'gletscher'),'| Fels und steiles Eis',seilschaften(n,'fels'))
    for n in range(2,41):
        g,f=seilschaften(n,'gletscher'),seilschaften(n,'fels')
        assert sum(g)==n==sum(f) and max(g)<=6 and (n<3 or min(g)>=3) and set(f)<={2,3} and f.count(3)==n%2
    assert seilschaften(4,'firn',[4])==[4] and seilschaften(4,'firn',[2,2])==[2,2]
    assert darf_los(1,spalten=True)==(False,'Spalten') and darf_los(1,fixseile=True)[0] and not darf_los(1,weg_suchen=True,fixseile=True)[0] and darf_los(1,spalten=True,spieler_selbst=True)==(True,'Spalten') and darf_los(2,spalten=True)[0]
    print('ok')
