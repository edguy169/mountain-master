"""Schreibt offen.md der Karte: was geschätzt ist, was berichtigt wurde. python3 offen.py NN   Eigene Sätze stehen in der Konfig unter offen_text"""
import sys,os,json
from laden import konfig,arbeit,H
import bau
nr=int(sys.argv[1]);K=konfig(nr);A=arbeit(nr);O=os.path.join(H,'..','..','..','massive',K['ordner'])+'/';R=json.load(open(O+'routen.json'));M=json.load(open(O+'massiv.json'));B=json.load(open(A+'routen_bericht.json'));import numpy as np
l=np.load(A+'loch.npy',mmap_mode='r');d=np.load(A+'dom.npy',mmap_mode='r');lo=float((l[::3,::3]&(d[::3,::3]==1)).sum()/(d[::3,::3]==1).sum()*100);n=len({p['name'] for D in bau.recherche(K) for r in D['routen'] for p in r['wegpunkte'] if p.get('_neu')})
T=['# Offen und geschätzt, %s'%K['name'],'','- **Höhen.** NASA 8 m, gerechnet auf 10 m. %.0f Prozent der Karte misst die NASA nicht, dort gilt Copernicus mit 30 m, schroffe Wände und Kanten sind da zu weich.'%lo]
g=[q for q in K['gipfel'] if 'neben der Kartenliste' in str(q.get('lage')) or 'daneben' in str(q.get('lage')) or 'vertauscht' in str(q.get('lage')) or 'OpenStreetMap' in str(q.get('lage'))]
if g:T.append('- **Gipfel gerückt.** '+' '.join('%s (%s).'%(q['name'],q['lage']) for q in g))
if K.get('gipfel_dazu'):T.append('- **Nebengipfel angehoben**, weil sie in den Höhen fehlten: '+', '.join('%s %d m'%(q['name'],q['z']) for q in K['gipfel_dazu'])+'.')
if K.get('tuerme'):T.append('- **Türme nachgeformt**, weil sie in den Höhen fehlen: '+', '.join('%s %d m'%(q['name'],q['z']) for q in K['tuerme'])+'. Umriss und Neigung der Wände sind geschätzt.')
T+=['- **Wegpunkte.** %d Punkte der Recherche sind am Gelände neu gesetzt, sie lagen geschätzt daneben. Die Recherche selbst ist unverändert.'%n,'- **Routen.** %d Einträge, davon %d Verweise auf eine andere Route. Stufe A %d, B %d, C %d.'%(len(R),sum(1 for r in R if r.get('folgt')),*[sum(1 for r in R if r.get('stufe')==s and not r.get('folgt')) for s in 'ABC']),'- **Gestein** als Kreise und Höhen geschätzt, keine geologische Karte.','- **Lawinen.** Die Anzeige zählt mit dem Faktor %s. %s'%(str(K.get('lawine_faktor',1)).replace('.',','),K.get('lawine_faktor_grund',''))]
if B['verschoben']:T.append('- **Eigene Linie daneben**, weil sie im Modell auf einer anderen Route lag: '+', '.join(q[1] for q in B['verschoben'])+'.')
if B['raus']:T.append('- **Ohne eigene Linie:** '+', '.join('%s (%s)'%(q[1],q[3]) for q in B['raus'])+'.')
T+=['- '+t for t in K.get('offen_text',[])];open(O+'offen.md','w',encoding='utf8').write('\n'.join(T)+'\n');print('\n'.join(T)[:1500])
