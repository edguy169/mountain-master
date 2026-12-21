"""Prüft Abenteuerdateien. python3 recherche/pruefen_abenteuer.py recherche/abenteuer/ADV_....json [weitere]. Ohne Fehler steht am Ende ok.
ok heißt nur, dass die Form stimmt. Ob die Angaben stimmen, muss man selbst gegen die Quelle prüfen"""
import json,sys,os
PFLICHT='ziel name start ende laenge_km wegpunkte abschnitte jahreszeit rekorde stand_1963 anreise stationen quellen'.split()
schlecht=0
for f in sys.argv[1:]:
    F=[];d=json.load(open(f,encoding='utf8'))
    F+=['fehlt: '+k for k in PFLICHT if k not in d]
    if d.get('ziel')!=os.path.basename(f)[:-5]:F.append('Dateiname passt nicht zum Ziel')
    p=d.get('wegpunkte') or [];a=d.get('abschnitte') or [];L=d.get('laenge_km') or 0
    if len(p)<3:F.append('weniger als 3 Wegpunkte')
    if any(not(-90<=q['lat']<=90 and -180<=q['lon']<=180) for q in p):F.append('Lage ungültig')
    if not a:F.append('keine Abschnitte')
    else:
        if a[0]['von_km']!=0:F.append('erster Abschnitt beginnt nicht bei km 0')
        if abs(a[-1]['bis_km']-L)>0.5:F.append('letzter Abschnitt endet nicht bei laenge_km')
        F+=[f'Lücke zwischen {x["name"]} und {y["name"]}' for x,y in zip(a,a[1:]) if x['bis_km']!=y['von_km']]
        F+=[f'{x["name"]}: boden fehlt' for x in a if not x.get('boden')]
    if not d.get('rekorde'):F.append('keine Rekorde')
    if not d.get('quellen'):F.append('keine Quelle')
    print(os.path.basename(f),len(F),'Fehler');[print('  ',x) for x in F];schlecht+=bool(F)
print('ok' if not schlecht else f'{schlecht} Dateien mit Fehlern')
