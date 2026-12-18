"""Probe zur Verteilung des Ansehens im Team (P189), der Herrligkoffer-Test.
Wert = Berg mal Stufe mal Rekorde (P127). Die Stufen sind geschätzt, bis die Berge gebaut sind."""
MAL={5:.5,6:1,7:2,8:3,9:5,10:7,11:10,12:15,13:23}
ANTEIL={'chef_von_beidem':1,'chef_gipfelteam':.8,'teilnehmer_oben':.6,'leiter_unten':.25,'team_unten':.10,'ohne_chef_oben':1}
def summe(l):return sum(x*.95**i for i,x in enumerate(sorted(l,reverse=True)))
# Nanga Parbat: Stelle + Höhe ohne Flasche + Gefahr + oft gescheitert
N53=100*MAL[4+2+2+1]*5*2            # Erstbesteigung, erster ohne Sauerstoff
N62=100*MAL[5+2+2]*3*1.75           # neue Route Diamir, erste Wiederholung ohne Sauerstoff
N70=100*MAL[6+2+2+1]*3*1.5          # neue Route Rupal
if __name__=='__main__':
    print('Werte 1953, 1962, 1970:',N53,N62,N70)
    for a in(.5,.25):print('Leiter unten %d %%: Anfang 1963 %d, nach 1970 %d'%(a*100,summe([N53*a,N62*a]),summe([N53*a,N62*a,N70*a])))
    print('Buhl 1953',N53*ANTEIL['chef_gipfelteam'],'| Kinshofer 1962',N62*.8,'| Teilnehmer oben 1962',N62*.6)
    print('Nur dabei 1953: bisher',N53*.25,'neu',N53*ANTEIL['team_unten'])
    h=summe([N53*.25,N62*.25]);assert 1000<=h<3000 and h<N53*.8
