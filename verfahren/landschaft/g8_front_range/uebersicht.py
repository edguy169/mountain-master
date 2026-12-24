"""Alle Routen einer Karte mit Werten und Gefahr als Liste, zum Durchsehen: python3 uebersicht.py SCHLUESSEL"""
import sys,os,json
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),"..",".."))
from pruefen import Daten
import numpy as np
D=Daten(int(sys.argv[1]));F=D.F
for r in D.routen:
    if not r['felder']:print('Verweis',r['name'],'folgt',r['folgt']);continue
    k=np.array(r['felder']);z=lambda n:''.join(str(int(x)) for x in np.bincount(F[n][k],minlength=4)[:4]) if 0 else np.bincount(F[n][k],minlength=4).tolist()
    print(r['name'][:40],'|',r['grad_original'],'| F',r['wert_fels'],'E',r['wert_eis'],r['stufe'],'Felder',len(k),'Länge',r['laenge_m'],'Höhe',int(F['z'][k[0]]),int(F['z'][k[-1]]),'Wand',round(float((F['wand'][k]>0).mean()),2),'Stein',z('gefahr_stein'),'Law',z('gefahr_law'),'Spalten',int((F['spalten'][k]>0).sum()),'Fels',''.join('%x'%v for v in F['fels'][k]),'Eis',''.join('%x'%v for v in F['eis'][k]))
