"""Sucht Zacken in den Routen fertiger Karten, ändert nichts: python3 zacken_suchen.py ERGEBNIS.json KARTENPROJEKT [ORDNER ...]
Verglichen wird die Linie zwischen zwei Wegpunkten mit dem kürzesten Weg auf der Oberfläche (routen_glatt.py). Umwege, die als Wegpunkt oder Zwischenpunkt in der Recherche stehen, zählen deshalb nicht, und Zacken dicht an einem Wegpunkt fallen auf."""
import sys,os,json,glob,contextlib,io
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
import routen_glatt as RG
if __name__=='__main__':
    if len(sys.argv)<3:raise SystemExit(__doc__)
    e,Z=sys.argv[1:3];O=sys.argv[3:] or sorted(os.path.basename(os.path.dirname(p)) for p in glob.glob(os.path.join(Z,'massiv_*','routen.json')));A={}
    for o in O:
        try:
            with contextlib.redirect_stdout(io.StringIO()):g=RG.lauf(o,Z,suchen=True)[1]
            A[o]=[dict(id=x['id'],route=x['name'],z=x['z']) for x in g];print('%4d  %s'%(sum(len(x['z']) for x in g),o),flush=True)
        except Exception as f:print('  geht nicht:',o,str(f)[-150:],flush=True)
    json.dump(A,open(e,'w'),ensure_ascii=False)
