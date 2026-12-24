"""Abschluss einer Karte: python3 fertig.py SCHLUESSEL KARTENPROJEKT
Beide Prüfungen laufen noch einmal und müssen ja sagen, offen.md wird geschrieben, die Karte kommt samt Eintrag in index.json (nach dem Ordner) in das Kartenprojekt."""
import sys,os,json,shutil,subprocess,glob,re,numpy as np
H=os.path.dirname(os.path.abspath(__file__));R=os.path.abspath(os.path.join(H,'..','..','..'));nr,ZIEL=sys.argv[1:3]
ruf=lambda *a:subprocess.run([sys.executable,H+'/pruefen.py',nr,*a],cwd=R,capture_output=True,text=True)
sys.path.insert(0,H);import pruefen as Q;sys.modules.pop('pruefen');PR,K=Q.starten(nr);O=os.path.join(R,'massive',K['ordner'])
z=lambda v,n=0:format(v,',.%df'%n).replace(',','X').replace('.',',').replace('X','.')
P=ruf();W=ruf('widerspruch');open(O+'/pruefung.txt','w').write(P.stdout)
if P.returncode or W.returncode or 'FERTIG: ja' not in P.stdout or 'WIDERSPRUCHSFREI: ja' not in W.stdout:print(P.stdout[-1500:],W.stdout[-3000:],P.stderr[-800:],W.stderr[-800:]);sys.exit('Prüfung sagt nein')
selbst=ruf('widerspruch','--selbst').stdout.strip().splitlines()[-1]
D=PR.Daten(K['nr']);F=D.F;k=D.kopf;S=k['stueck'];L=[r for r in D.routen if r['felder']];V=[r for r in D.routen if not r['felder']];gl=F['gletscher']>0;n=len(gl)
ZN={os.path.basename(f)[:-5]:json.load(open(f))['name'] for f in glob.glob(R+'/recherche/massiv_14/*ALASKA_RANGE*.json')}
mb=sum(os.path.getsize(f) for f in glob.glob(O+'/**',recursive=True) if os.path.isfile(f))/1e6
kor=sum('Wegpunkten lagen nicht' in (r.get('offen') or '') for r in L);neu=len(K.get('wegpunkte_berichtigt',{}));weich=[r['name'] for r in L if 'passt nicht zum Gelände' in (r.get('offen') or '')]
an=lambda q,m=None:' / '.join(z(100*v,1)+' %' for v in np.bincount(F[q][m] if m is not None else F[q],minlength=4)[:4]/(m.sum() if m is not None else n))
T=['# Offen und geschätzt: Stück %s, %s'%(K['stueck'],K['name']),'','Stand 24.12.2026, erster Bau (Auftrag G9). Beide Prüfungen sagen ja (`FERTIG: ja`, `WIDERSPRUCHSFREI: ja`). %s'%selbst,'','| Was | Wert |','|---|---|','| Fläche | %s km² |'%z(S['flaeche_km2']),'| Felder | %s, davon %s in %s Wandnetzen |'%(z(n),z(n-k['felder_gelaende']),z(len(k['wandnetze']))),
 '| Routen | %d mit eigener Linie, dazu %d Verweise (leichtester Weg, Abstieg, zweiter Name) |'%(len(L),len(V)),'| Datenmenge | %s MB |'%z(mb,1),'| Bauzeit | %d Minuten in %d Einheiten |'%(max(1,round(k['bau']['sekunden']/60)),S['einheiten']),'| Nebengipfel | %d |'%S['nebengipfel'],'','## Routen je Berg','','| Berg | Routen |','|---|---|']
for i,nm in sorted(ZN.items(),key=lambda q:q[1]):
    c=sum(r['ziel']==i for r in L)
    if c:T.append('| %s | %d |'%(nm,c))
T+=['','## Gefahren, Anteil der Felder mit Stufe 0 / 1 / 2 / 3','','| | |','|---|---|','| Lawinen | %s |'%an('gefahr_law'),'| Steinschlag | %s |'%an('gefahr_stein'),'| Eisschlag | %s |'%an('gefahr_serac'),'| Spalten auf Gletscher | %s |'%an('spalten',gl),'','## Geschätzt oder vereinfacht','',
 '- **Wegpunkte.** Fast alle Lagen der Recherche sind aus einem groben Höhengitter geschätzt. %d Punkte sind am Gelände und am Satellitenbild von Hand neu gesetzt. Bei %d Routen sind weitere Punkte an die nächste Stelle mit der richtigen Höhe gerückt.'%(neu,kor)]
if weich:T.append('- **Linie nach dem Gelände.** Bei %d Routen lief die gerade Linie zwischen den Punkten durch falsches Gelände, sie folgen dem leichtesten Weg von Punkt zu Punkt: %s.'%(len(weich),', '.join(weich)))
T+=K.get('offen_punkte',[])
open(O+'/offen.md','w',encoding='utf8').write('\n'.join(T)+'\n')
gross=[f for f in glob.glob(O+'/**',recursive=True) if os.path.isfile(f) and os.path.getsize(f)>50e6];assert not gross,gross
Z=os.path.join(ZIEL,K['ordner']);shutil.rmtree(Z,ignore_errors=True);shutil.copytree(O,Z);ix=ZIEL+'/index.json';I=[e for e in json.load(open(ix)) if e['ordner']!=K['ordner']];I.append(next(e for e in json.load(open(R+'/massive/index.json')) if e['ordner']==K['ordner']));I.sort(key=lambda e:(e['nr'],e['ordner']));json.dump(I,open(ix,'w'),ensure_ascii=False,indent=1)
print('fertig',K['ordner'],round(mb,1),'MB',selbst)
