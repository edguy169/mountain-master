"""Mehrere Versuche an einer Linie und wie lange man unten zuschaut (P225)."""
import json,os
H=os.path.dirname(os.path.abspath(__file__));V=json.load(open(os.path.join(H,'../../daten/versuche.json')));GR=json.load(open(os.path.join(H,'../../daten/wissen_und_wege.json')))['grau_hoechstens']
def nach_versuch(weiter_als_vorher,zu_schwer,grund,vergeblich,charakter=()):
    """vergeblich: wie oft er vorher hintereinander nicht weiter kam. Gibt (was er macht, neuer Zähler)"""
    if grund in V['zaehlt_nicht']:return 'wieder versuchen',vergeblich
    if weiter_als_vorher:vergeblich=0
    else:vergeblich+=1
    if zu_schwer>=V['zu_schwer_ab']:return 'auf die Merkliste, bis er besser ist',vergeblich
    n=V['gibt_auf_nach'][next((c for c in charakter if c in V['gibt_auf_nach']),'normal')]
    if n is not None and vergeblich>=n:return 'gibt auf',vergeblich
    return ('wieder versuchen' if weiter_als_vorher else 'üben, Umweg oder Haken'),vergeblich
def unten_bleiben(grau_bis_naechstes_lager,gefahr_passt,tage_zugeschaut,charakter='normal'):
    """Nur die Strecke bis zum nächsten Lagerplatz zählt. gefahr_passt: unter seiner Grenze aus P170"""
    if grau_bis_naechstes_lager<=GR[charakter] and gefahr_passt:return 'hochgehen und Lager bauen'
    if tage_zugeschaut>=V['zuschauen_hoechstens_tage']:return 'andere Linie oder kleineres Ziel'
    return 'zuschauen' if grau_bis_naechstes_lager<=GR[charakter] else 'ans Fernglas oder zum Aussichtsplatz'
if __name__=='__main__':
    for c in((),('leicht entmutigt',),('widerstandsfähig',)):
        z=0;L=[]
        for weiter,schwer in((1,1),(0,1),(0,2),(0,1),(0,1)):
            a,z=nach_versuch(weiter,schwer,'',z,c);L.append(a)
            if a=='gibt auf':break
        print(c or 'normal',L)
    assert nach_versuch(0,1,'Wetter',2)==('wieder versuchen',2) and nach_versuch(1,3,'',0)[0].startswith('auf die Merkliste')
    assert nach_versuch(0,1,'',2)[0]=='gibt auf' and nach_versuch(0,1,'',9,('widerstandsfähig',))[0]!='gibt auf' and nach_versuch(0,1,'',0,('leicht entmutigt',))[0]=='gibt auf'
    for x in((.1,True,1),(.4,True,1),(.1,False,3),(.1,False,14)):print(x,unten_bleiben(*x))
    assert unten_bleiben(.1,True,0)=='hochgehen und Lager bauen'
