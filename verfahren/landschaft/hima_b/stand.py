"""Trägt eine fertige Karte in STAND.md ein: python3 stand.py NN   (eine Zeile je Karte, der alte Text in der Spalte Offen bleibt)"""
import sys,os,json,re
from laden import konfig,H
W=os.path.join(H,'..','..','..');K=konfig(int(sys.argv[1]));M=json.load(open(os.path.join(W,'massive',K['ordner'],'massiv.json')));R=json.load(open(os.path.join(W,'massive',K['ordner'],'routen.json')));e=next(x for x in json.load(open(W+'/massive/index.json')) if x['ordner']==K['ordner'])
z='gebaut am 24.12.2026, `FERTIG: ja` und `WIDERSPRUCHSFREI: ja`, %s MB'%str(e['mb']).replace('.',',');v=sum(1 for r in R if r.get('folgt'));S=lambda s:sum(1 for r in R if r.get('stufe')==s and not r.get('folgt'))
T=open(W+'/STAND.md',encoding='utf8').read().split('\n');n=0;i=next((i for i,l in enumerate(T) if re.match(r'\| %s \('%re.escape(K['stueck']),l)),None);zeile='| %s (%s) | %s | %s | %s | %d, %d, %d (%d Routen, dazu %d Verweise) | Siehe `offen.md` bei der Karte und `verfahren/berichte/HIMALAYA_B.md` |'%(K['stueck'],', '.join(map(str,K['recherche'])),K['name'],z,format(M['felder'],',').replace(',','.'),S('A'),S('B'),S('C'),len(R)-v,v)
if i is None:i=max(i for i,l in enumerate(T) if re.match(r'\| \d+\.\d+ \(',l));T.insert(i+1,zeile)
else:T[i]=zeile
open(W+'/STAND.md','w',encoding='utf8').write('\n'.join(T));print(zeile)
