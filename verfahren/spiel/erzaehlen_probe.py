"""Probe zu P238 und P239: Wie viel bringt es, herumzufragen, und wer lügt?"""
import json, os, random
from tricks_probe import macht
D=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','erzaehlen.json')))
HALB={1:1.5,2:.5,3:0.}                  # halbe Spanne je Wissensstufe (wissen_lernen.json)
def neu(eigene,seine,vertrauen=60):
    """eigene und seine Spanne (unten, oben). eigene None heißt grau. Gibt die neue Spanne"""
    if eigene is None:return seine
    a,b=max(eigene[0],seine[0]),min(eigene[1],seine[1])
    if a>b:return seine if vertrauen>=50 else eigene
    if b-a<1:m=(a+b)/2;a,b=m-.5,m+.5    # vom Hörensagen nie enger als ziemlich sicher
    return a,b
def antwort(sympathie,charakter=(),selbst_vor=False,ziel='gross'):
    """Wer lügt, entscheidet tricks_probe.macht (P240)"""
    if selbst_vor:
        if macht('falsches erzählen',charakter,sympathie,ziel):return 'lügt'
        return 'nichts' if 'gefühlskalt' in charakter else 'nur tödliche Gefahren, Rest im Tausch'
    return 'alles' if sympathie>=(68 if any(c in charakter for c in('egoistisch','wetteifernd')) else 50) else 'nur tödliche Gefahren'
if __name__=='__main__':
    assert neu((4,7),(5,8))==(5,7) and neu((4,7),(6,8))==(6,7) and neu((3,5),(7,8),60)==(7,8) and neu((3,5),(7,8),40)==(3,5)
    r=random.Random(1)
    def sp(w,st):h=HALB[st];m=w+r.uniform(-1.2*h,1.2*h);return m-h,m+h        # jeder Sechste liegt daneben
    for nm,st in(('nur Fotos gesehen',1),('Fernglas',1),('selbst geklettert',2)):      # schon eine Stufe schlechter
        for n in(0,1,2,4):
            b=t=0
            for _ in range(20000):
                w=r.uniform(3,9);s=sp(w,1)
                for _ in range(n):s=neu(s,sp(w,st))
                b+=s[1]-s[0];t+=s[0]-.01<=w<=s[1]+.01
            print('%-18s %d gefragt: Spanne %.1f, stimmt in %d %%'%(nm,n,b/20000,100*t/20000))
    for a in((80,(),True),(30,('egoistisch','ehrgeizig'),True,'traum'),(30,('egoistisch','treu'),True,'traum'),(55,('wetteifernd',),False),(70,('wetteifernd',),False),(20,(),False)):print(a,antwort(*a))
