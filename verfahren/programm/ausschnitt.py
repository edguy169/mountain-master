"""Probe: ein kleiner Ausschnitt einer Karte, eigens geladen und gebaut, ohne die Karte anzufassen: python3 ausschnitt.py KARTE KUERZEL SÜD WEST NORD OST [schalter=wert ...]
Legt ~/mm_arbeit/SCHLUESSELKUERZEL/ mit einer eigenen Kopie der Konfig an und baut sie ganz (karte.py). Außen herum gehören 400 m nur zum Rand. Das Ergebnis liegt in massive/probe_SCHLUESSEL_KUERZEL/.
Danach dasselbe noch einmal von Hand: MM_PROBE=KUERZEL python3 karte.py KARTE ab bau. Zum Vergleich mit der fertigen Karte: vergleich.py"""
import sys,os,json,subprocess
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
if __name__=='__main__':
    k,ku=sys.argv[1:3];b=[float(v) for v in sys.argv[3:7]];os.environ['MM_PROBE']=ku
    from laden import konfigdatei
    p=konfigdatei(k);K=json.load(open(p,encoding='utf8'));K['ausschnitt']=b;[K.pop(q,None) for q in ('leichteste_frei','leichteste_frei_grund','leichteste_frei_netz')]      # gelten für die Nummern der ganzen Karte
    for q in sys.argv[7:]:
        n,v=q.split('=',1)
        try:K[n]=json.loads(v)
        except ValueError:K[n]=v
    json.dump(K,open(p,'w',encoding='utf8'),ensure_ascii=False,indent=1);sys.exit(subprocess.run([sys.executable,os.path.join(H,'karte.py'),k]).returncode)
