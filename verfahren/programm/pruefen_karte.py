"""Ruft die beiden gemeinsamen, unveränderten Prüfungen aus verfahren/ für eine Karte: python3 pruefen_karte.py KARTE [pruefen|widerspruch|selbst|stichprobe] [ORDNER]
Gesucht wird nach dem Ordnernamen, nie nach der Nummer, denn mehrere Karten teilen sich alte Nummern. ORDNER: ein anderer Platz der Karte, zum Beispiel im Kartenprojekt."""
import sys,os,json,io
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
from laden import konfig,MASSIVE,V
def starten(karte,ordner=None):
    import importlib.util
    K=konfig(karte);O=os.path.abspath(ordner or os.path.join(MASSIVE,K['ordner']));kern=os.path.join(V,'kern.so')
    if not os.path.exists(kern):import subprocess;subprocess.run(['gcc','-O3','-march=native','-fopenmp','-shared','-fPIC','-o',kern,os.path.join(V,'kern.c'),'-lm'],check=True)
    alt=[p for p in sys.path if os.path.abspath(p or '.')!=H];sys.path[:]=[os.path.abspath(V)]+alt
    for m in ('bau','form','packung','laden','pruefen','widerspruch'):sys.modules.pop(m,None)      # die Prüfung nimmt ihre eigenen Programme aus verfahren/
    P=importlib.import_module('pruefen');P.open=lambda f,*a,**k:io.StringIO(json.dumps([dict(nr=K['nr'],ordner=O)])) if str(f).endswith('index.json') else open(f,*a,**k);D=P.Daten
    class Daten(D):      # leichteste_frei steht in der Konfig mit dem Schlüssel, nicht mit der Nummer
        def __init__(s,nr):D.__init__(s,nr);s._lf=K.get('leichteste_frei',{})
    P.Daten=Daten;return P,K
if __name__=='__main__':
    was=sys.argv[2] if len(sys.argv)>2 else 'pruefen';P,K=starten(sys.argv[1],sys.argv[3] if len(sys.argv)>3 else None)
    if was=='pruefen':r=P.pruefen(K['nr'])
    else:
        import widerspruch as W
        W.Daten=P.Daten;r=dict(widerspruch=W.pruefen,selbst=W.selbsttest,stichprobe=W.stichprobe)[was](K['nr'])
    sys.exit(0 if r else 1)
