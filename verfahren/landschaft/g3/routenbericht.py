"""Uebersicht je Route aus dem gespeicherten Datensatz: python3 routenbericht.py NN   Felder, Laenge, Werte, Gefahr entlang der Kette (Anteil je Stufe), was verschoben oder entfernt wurde"""
import sys,os,json,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.append(os.path.join(H,'..','..'))
from pruefen import Daten
nr=int(sys.argv[1]);D=Daten(nr);F=D.F
for r in sorted(D.routen,key=lambda r:r['ziel']):
    if r.get('folgt'):continue
    k=np.array(r['felder']);s=lambda n:'%d/%d'%((F['gefahr_'+n][k]>=2).sum(),(F['gefahr_'+n][k]==3).sum())
    print('%-22s %-44s %s F%s E%s | %3d Felder %5d m %4d hm | Laer %s Stein %s (%.3f) Eis %s Spalten %d Kluft %d'%(r['ziel'][-22:],r['name'][:44],r['stufe'],r['wert_fels'],r.get('wert_eis') or 0,len(k),r['laenge_m'],r['hoehenmeter'],s('law'),s('stein'),float(F['stein'][k].max()),s('serac'),(F['spalten'][k]>0).sum(),F['randkluft'][k].sum()))
b=json.load(open(os.path.expanduser('~/mm_arbeit/%02d/routen_bericht.json'%nr)));print('verschoben',b['verschoben']);print('raus',b['raus'])
for n in('law','stein','serac'):print(n,np.round(np.bincount(F['gefahr_'+n],minlength=4)/D.n,3).tolist())
print('Wechten',np.bincount(F['wechte'],minlength=4).tolist(),'Spalten',np.bincount(F['spalten'],minlength=4).tolist(),'Seracfelder',int((F['serac']>0).sum()))
