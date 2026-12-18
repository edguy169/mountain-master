"""Probe zum Heimweg allein (P192): kommt ein Totgeglaubter vom leeren Basislager bis zum ersten Dorf?
Gehtage sind die einer Expedition mit Trägern (P74). Gezählt werden fehlende Tagesrationen (P65)."""
TEMPO={'gesund':4/3,'kann gehen':2/3,'kriecht':1/5}        # kleine Gruppe ein Drittel schneller, verletzt halb so viel langsamer (P184)
TOD=20
def findet(ueberleben,winter=False):return 0 if winter else max(0,ueberleben-2)*.1
def heimweg(tage,zustand,ueberleben,rationen=0,anteil_unter_4000=.5,winter=False):
    d=tage/TEMPO[zustand];oben=d*(1-anteil_unter_4000);fehlt=max(0,d-rationen-(d-oben)*findet(ueberleben,winter))
    return d,fehlt,fehlt<TOD
if __name__=='__main__':
    for ort,t in(('Nanga Parbat',1),('Everest 1963',3),('K2 1963',7)):
        for z in TEMPO:
            print('%-13s %-11s '%(ort,z)+' | '.join('Überleben %d: %4.1f Tage, %4.1f fehlen, %s'%(u,*heimweg(t,z,u)[:2],'lebt' if heimweg(t,z,u)[2] else 'tot') for u in(2,5,8)))
    assert heimweg(7,'gesund',2)[2] and heimweg(3,'kriecht',2)[2] and not heimweg(7,'kriecht',2)[2]
