"""Probe zur Direttissima (P193). Eine Linie ist eine Liste von Feldern mit seitlichem Abstand zur Falllinie des Gipfels in Metern."""
from ansehen_probe import MAL
def ist_direttissima(abstaende,wandhoehe,bohrhaken_unterwegs,schon_eine=False):
    """bohrhaken_unterwegs ohne die an den Ständen."""
    return (not schon_eine and wandhoehe>=300 and max(map(abs,abstaende))<=wandhoehe*.1
            and bohrhaken_unterwegs<=wandhoehe/100*3)
if __name__=='__main__':
    neu,d,winter=3,1.5,1.5                        # neue Route, Direttissima, im Winter auf der Route neu
    eiger=70*MAL[8]                              # Ansehen in der Szene (P317)
    print('Eiger neue Route %d, Direttissima %d, im Winter %d'%(eiger*neu,eiger*neu*d,eiger*neu*d*winter))
    assert ist_direttissima([0,90,-150,60,0],1800,20) and not ist_direttissima([0,90,-260,60,0],1800,20)
    for n,h,b in(('Salathé 1961',1000,13),('Nose 1958',900,125),('Cerro Torre 1970, Kompressor',900,400)):
        print('%-30s %5.1f Bohrhaken je 100 m, %s'%(n,b/h*100,'in Ordnung' if b<=h/100*3 else 'zu viel'))
