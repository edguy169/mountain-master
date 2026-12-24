"""Jede Route mit Werten, Steilheit und Höhe je Feld zum Durchlesen: python3 routenliste.py 128"""
import sys,numpy as np
from pruefen import Daten
D=Daten(int(sys.argv[1]));F=D.F
for r in D.routen:
    k=np.array(r['felder'],int)
    if not len(k):print(r['name'],'folgt',r.get('folgt'));continue
    w=np.array([[p[0],p[1],p[2]] for p in r['linie']]);print('%s | Wert %s | %d Felder | %d m | %d bis %d m'%(r['name'],r['wert_fels'],len(k),r['laenge_m'],w[0,2],w[-1,2]))
    print('   Fels ',' '.join('%2d'%v for v in F['fels'][k]));print('   Steil',' '.join('%2d'%v for v in F['steil'][k]));print('   Stein',' '.join('%2d'%v for v in F['gefahr_stein'][k]))
