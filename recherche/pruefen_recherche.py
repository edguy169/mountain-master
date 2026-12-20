"""Prüft Recherchedateien. python3 recherche/pruefen_recherche.py recherche/massiv_01/OBJ_....json [weitere]. Ohne Fehler steht am Ende ok"""
import json,sys,os
W=os.path.dirname(os.path.dirname(os.path.abspath(__file__)));R=json.load(open(W+'/daten/routen.json',encoding='utf8'))
BAU=set('Weg und Geröll|Flacher Gletscher|Gletscherbruch|Randkluft|Firnhang|Firngrat|Eiswand|Rinne|Steiles und dünnes Eis|Raueis und Eispilz|Leichter Fels|Felsgrat|Platte|Riss|Kamin|Verschneidung|Steile Wand|Dach und Überhang|Quergang|Fels mit Schnee und Eis'.split('|'))
schlecht=0
for f in sys.argv[1:]:
    F=[];d=json.load(open(f,encoding='utf8'));z=d['ziel'];L=d['routen'];ids=[r['id'] for r in L]
    if z!=os.path.basename(f)[:-5]:F.append('Dateiname passt nicht zum Ziel')
    F+=[f'fehlt: {e["id"]}' for e in R.get(z,[]) if e['id'] not in ids]+[f'doppelt: {i}' for i in set(ids) if ids.count(i)>1]
    for w in('LEICHTESTER_WEG','ABSTIEG'):
        if not any(w in i for i in ids):F.append('fehlt: '+w)
    for r in L:
        n=r['id'][-40:];p=r.get('wegpunkte') or [];a=r.get('abschnitte') or [];h=[q['z'] for q in p]
        if len(p)<3:F.append(n+': weniger als 3 Wegpunkte')
        if any(y<x for x,y in zip(h,h[1:])) and 'runter' not in (r.get('offen') or ''):F.append(n+': Wegpunkt tiefer als der vorige')
        if any(not(-90<=q['lat']<=90 and -180<=q['lon']<=180) for q in p):F.append(n+': Lage ungültig')
        if not a:F.append(n+': keine Abschnitte')
        F+=[f'{n}: Lücke zwischen {x["name"]} und {y["name"]}' for x,y in zip(a,a[1:]) if x['bis_z']!=y['von_z']]
        F+=[f'{n}: Baustein {x["baustein"]}' for x in a if x['baustein'] not in BAU]
        for x in a:
            if not(0<=(x['fels'] or 0)<=9 and 0<=(x['eis'] or 0)<=9):F.append(n+': Wert über 9')
            if (x['fels'] or 0)>=6 and not x.get('haken') and not x.get('abseilen') and x.get('haken')!=0:F.append(n+': haken fehlt')
        k=[x for x in a if not x.get('abseilen')]
        for w,s in(('wert_fels','fels'),('wert_eis','eis')):
            if k and r.get(w) is not None and max(x[s] or 0 for x in k)!=r[w]:F.append(f'{n}: {w} {r[w]}, schwerster Abschnitt {max(x[s] or 0 for x in k)}')
        if not r.get('quellen'):F.append(n+': keine Quelle')
        if r.get('stufe') not in('A','B','C'):F.append(n+': Stufe fehlt')
        if 'vor_1963' not in r:F.append(n+': vor_1963 fehlt')
        elif r.get('jahr') and r['vor_1963']!=(r['jahr']<1963):F.append(n+': vor_1963 passt nicht zum Jahr')
        if r.get('jahr') and r['jahr']>=1963 and r.get('rang_bis_1962'):F.append(n+': Rang bis 1962, aber erst später begangen')
    print(os.path.basename(f),len(L),'Routen,',len(F),'Fehler');[print('  ',x) for x in F];schlecht+=len(F)
print('ok' if not schlecht else f'{schlecht} Fehler')
