"""Abschluss einer Karte: python3 fertig.py SCHLUESSEL KARTENPROJEKT
Beide Prüfungen laufen noch einmal und müssen ja sagen, offen.md wird geschrieben, die Nebengipfel kommen in daten/massivliste.json,
die Karte wird samt Eintrag in index.json in das Kartenprojekt kopiert."""
import sys,os,json,shutil,subprocess,glob,re,numpy as np
H=os.path.dirname(os.path.abspath(__file__));R=os.path.join(H,'..','..','..')
from laden import konfig,arbeit
sys.path.append(os.path.join(H,'..','..'))
from pruefen import Daten
nr,ZIEL=sys.argv[1:3];K=konfig(nr);A=arbeit(nr);O=os.path.join(R,'massive',K['ordner'])
z=lambda v,n=0:format(v,',.%df'%n).replace(',','X').replace('.',',').replace('X','.')
P=subprocess.run([sys.executable,'pruefen.py',nr],cwd=os.path.join(R,'verfahren'),capture_output=True,text=True);open(O+'/pruefung.txt','w').write(P.stdout);W=subprocess.run([sys.executable,'widerspruch.py',nr],cwd=os.path.join(R,'verfahren'),capture_output=True,text=True)
if P.returncode or W.returncode:print(P.stdout[-1500:],W.stdout[-3000:],P.stderr,W.stderr);sys.exit('Prüfung sagt nein')
selbst=subprocess.run([sys.executable,'widerspruch.py',nr,'--selbst'],cwd=os.path.join(R,'verfahren'),capture_output=True,text=True).stdout.strip()
D=Daten(int(nr));F=D.F;k=D.kopf;S=k['stueck'];L=[r for r in D.routen if r['felder']];V=[r for r in D.routen if r.get('folgt')];ZN={g['id']:g['name'] for g in K['gipfel']};B=json.load(open(A+'routen_bericht.json'));G=k['pyramide']['gelaende_stufen']['anteil'];ng=[o for o in D.orte if o.get('nebengipfel_von')]
listekm=next(s for g in json.load(open(R+'/daten/karten.json'))['gebiete'] for s in g['stuecke'] if s['nr']==K['stueck'])['km2']
kor=[r for r in L if 'Wegpunkten lagen nicht' in (r.get('offen') or '')];fort=[r for r in L if 'davon fielen weg' in (r.get('offen') or '')];weich=[r for r in L if 'passt nicht zum Gelände' in (r.get('offen') or '')]
T=['# Offen und geschätzt: Stück %s, %s'%(K['stueck'],K['name']),'','Stand 24.12.2026, erster Bau (Auftrag G4). Beide Prüfungen sagen ja (`FERTIG: ja`, `WIDERSPRUCHSFREI: ja`). %s'%selbst,'','## Zahlen','','| Was | Wert |','|---|---|',
 '| Fläche des Stücks | %s km² (Kartenliste %s km², geschätzt) |'%(z(S['flaeche_km2']),z(listekm)),'| Felder | %s, davon %s im Gelände und %s in %s Wandnetzen |'%(z(D.n),z(k['felder_gelaende']),z(D.n-k['felder_gelaende']),z(len(k['wandnetze']))),
 '| Routen | %d echte Routen an %d Bergen, dazu %d Verweise (leichtester Weg und Abstieg), keine ohne Felder |'%(len(L),len({r['ziel'] for r in L}),len(V)),'| Datenmenge | %s MB, %s MB je km² |'%(z(D.mb,1),z(D.mb/S['flaeche_km2'],3)),
 '| Gelände in Stufen | %s %% fein (5 m), %s %% mittel (10 m), %s %% grob (20 m) |'%tuple(z(100*G[q],1) for q in ('fein','mittel','grob')),'| Bauzeit | %d Minuten Rechenzeit in %d Einheiten |'%(round(k['bau']['sekunden']/60),S['einheiten']),'| Nebengipfel | %d, davon %d mit Namen |'%(len(ng),sum(not o['name'].startswith('Punkt ') for o in ng)),
 '| Randfelder | %s |'%z(len(np.fromfile(O+'/rand.bin','u1'))//12),'','## Routen je Berg','','| Berg | Routen |','|---|---|']
for i,n in ZN.items():T.append('| %s | %d |'%(n,sum(r['ziel']==i for r in L)))
T+=['','%s'%('Keine Route fiel aus der Karte.' if not B['raus'] else 'Aus der Karte gefallen: '+'; '.join('%s (%s)'%(q[1],q[3]) for q in B['raus']))]
if B['verschoben']:T+=['','Eigene Linie daneben, weil der Verlauf nur geschätzt ist und zwei Routen sonst auf denselben Feldern lägen (P336):','']+['- %s, %s: %s'%(ZN.get(q[2],q[2]),q[1],q[3]) for q in B['verschoben']]
gs=lambda n:' / '.join(z(100*v,1)+' %' for v in np.bincount(F[n],minlength=4)[:4]/D.n)
T+=['','## Gefahren','','| Anteil der Felder mit Stufe 0 / 1 / 2 / 3 | |','|---|---|','| Lawinen | %s |'%gs('gefahr_law'),'| Steinschlag | %s |'%gs('gefahr_stein'),'| Eisschlag | %s |'%gs('gefahr_serac'),'| Spalten | %s |'%gs('spalten'),'']+K.get('offen_gefahren',[])
T+=['','## Geschätzt oder vereinfacht','','- **Wegpunkte.** %d Orte und Wegpunkte liegen auf ihrer wahren Stelle (Hütten, Scharten und Gipfel aus OpenStreetMap, der Rest nach Höhe und Laserscan), mit Grund in der Konfig. Bei %d Routen lagen Wegpunkte mehr als 40 m neben ihrer Höhe und sind an die nächste Stelle mit dieser Höhe gerückt%s. Das Gelände ist dabei nie geändert worden.'%(len(K['wegpunkte_korrektur']),len(kor),', bei %d Routen fielen einzelne weg (%s)'%(len(fort),', '.join(r['name'] for r in fort)) if fort else '')]
if weich:T.append('- **Linie nach dem Gelände.** Bei diesen Routen passte die gerade Linie zwischen den Wegpunkten nicht zum Gelände, sie folgen dem leichtesten Weg von Wegpunkt zu Wegpunkt: %s.'%', '.join(r['name'] for r in weich))
if K.get('leichteste_frei'):T.append('- **Wandwerte aus echten Routen.** Bei %d der Wände gilt der Wert einer echten Route statt der Schätzung nach der Steilheit, mit Grund in der Konfig.'%len(K['leichteste_frei']))
T+=['- **Flaches Gelände in schweren Abschnitten.** Wo eine Route am Anfang oder Ende über flaches Gelände führt, steht ein eigener kurzer Abschnitt ohne Schwierigkeit.','- **Griffe und Schwierigkeit abseits der Routen** kommen aus Steilheit und Gestein, wie bei allen Karten.']+K.get('offen_punkte',[])
open(O+'/offen.md','w',encoding='utf8').write('\n'.join(T)+'\n')
ab=[f for f in glob.glob(O+'/**',recursive=True) if os.path.isfile(f) and os.path.getsize(f)>50e6];assert not ab,ab
import nachtrag;nachtrag.liste(K['nr'],K['stueck'],json.load(open(A+'nebengipfel.json')))
Z=os.path.join(ZIEL,K['ordner']);shutil.rmtree(Z,ignore_errors=True);shutil.copytree(O,Z);ix=ZIEL+'/index.json';I=[e for e in json.load(open(ix)) if e['ordner']!=K['ordner']];I.append(next(e for e in json.load(open(R+'/massive/index.json')) if e['ordner']==K['ordner']));I.sort(key=lambda e:e['nr']);json.dump(I,open(ix,'w'),ensure_ascii=False,indent=1)
print('fertig',K['ordner'],round(D.mb,1),'MB')
