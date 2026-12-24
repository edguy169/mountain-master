"""Ruft die gemeinsame, unveränderte Prüfung aus verfahren/ für eine Karte, die sich die Nummer 14 mit anderen teilt.
python3 pruefen.py SCHLUESSEL [widerspruch] [--selbst|--stichprobe]   Gesucht wird nach dem Ordnernamen, nicht nach der Nummer"""
import sys,os,json
H=os.path.dirname(os.path.abspath(__file__));V=os.path.join(H,'..','..');sys.path.insert(0,V)
sys.path=[p for p in sys.path if os.path.abspath(p or '.')!=H]
def starten(schluessel):
    import importlib;P=importlib.import_module('pruefen');K=json.load(open(os.path.join(V,'konfig','massiv_%s.json'%schluessel),encoding='utf8'));w=os.path.join(V,'konfig','massiv_%s_wege.json'%schluessel);K.update(json.load(open(w,encoding='utf8')) if os.path.exists(w) else {})
    class J:
        def __getattr__(s,n):return getattr(json,n)
        def load(s,f,*a,**k):
            d=json.load(f,*a,**k);n=getattr(f,'name','')
            return [e for e in d if e['ordner']==K['ordner']] if str(n).endswith('index.json') else d
    P.json=J();D=P.Daten
    class Daten(D):      # leichteste_frei steht in der Konfig mit dem Schlüssel, nicht mit der Nummer
        def __init__(s,nr):D.__init__(s,nr);s._lf=K.get('leichteste_frei',{})
    P.Daten=Daten;return P,K
if __name__=='__main__':
    sys.modules.pop('pruefen',None);s=sys.argv[1];P,K=starten(s)
    if 'widerspruch' in sys.argv:
        import widerspruch as W
        r=(W.selbsttest if '--selbst' in sys.argv else W.stichprobe if '--stichprobe' in sys.argv else W.pruefen)(K['nr'])
    else:r=P.pruefen(K['nr'])
    sys.exit(0 if r else 1)
