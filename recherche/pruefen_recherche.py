"""Prüft Recherchedateien. python3 recherche/pruefen_recherche.py recherche/massiv_01/OBJ_....json [weitere]. Ohne Fehler steht am Ende ok.
okay heißt nur, dass die Form stimmt. Ob die Angaben stimmen, muss man selbst gegen die Quelle prüfen"""
import json,sys,os,re
W=os.path.dirname(os.path.dirname(os.path.abspath(__file__)));R=json.load(open(W+'/daten/routen.json',encoding='utf8'))
BAU=set('Weg und Geröll|Flacher Gletscher|Gletscherbruch|Randkluft|Firnhang|Firngrat|Eiswand|Rinne|Steiles und dünnes Eis|Raueis und Eispilz|Leichter Fels|Felsgrat|Platte|Riss|Kamin|Verschneidung|Steile Wand|Dach und Überhang|Quergang|Fels mit Schnee und Eis'.split('|'))
schlecht=0;STRENG='--streng' in sys.argv      # --streng: ab Block M7, kopierte Suchlisten und gleiche Linien zaehlen als Fehler
for f in [x for x in sys.argv[1:] if not x.startswith('--')]:
    F=[];d=json.load(open(f,encoding='utf8'));z=d['ziel'];L=d['routen'];ids=[r['id'] for r in L]
    if re.sub(r'[<>:"\\|?*]','_',z)!=os.path.basename(f)[:-5]:F.append('Dateiname passt nicht zum Ziel')
    F+=[f'fehlt: {e["id"]}' for e in R.get(z,[]) if e['id'] not in ids]+[f'doppelt: {i}' for i in set(ids) if ids.count(i)>1]
    for w in('LEICHTESTER_WEG','ABSTIEG'):
        if not any(w in i for i in ids):F.append('fehlt: '+w)
    for r in L:
        n=r['id'][-40:];p=r.get('wegpunkte') or [];a=r.get('abschnitte') or [];h=[q['z'] for q in p]
        # Vorgabe des Auftraggebers 24.12.2026: ein Eintrag, der nicht gebaut wird, darf ohne Linie bleiben (nur Stufe C)
        if r.get('ohne_linie'):
            if p or a or r.get('stufe')!='C' or not r.get('offen'):F.append(n+': ohne_linie braucht Stufe C, offen und keine Linie')
        elif len(p)<3:F.append(n+': weniger als 3 Wegpunkte')
        if any(y<x for x,y in zip(h,h[1:])) and 'runter' not in (r.get('offen') or ''):F.append(n+': Wegpunkt tiefer als der vorige')
        if any(not(-90<=q['lat']<=90 and -180<=q['lon']<=180) for q in p):F.append(n+': Lage ungültig')
        if not a and not r.get('ohne_linie'):F.append(n+': keine Abschnitte')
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
    # Verschärft am 20.12.2026: kein Schema, echte Suche, Punkte richtig benannt
    N={};mus={};alt='massiv_06' in os.path.abspath(f) or 'massiv_09' in os.path.abspath(f)
    for r in [] if alt else L:
        n=r['id'][-40:];p=r.get('wegpunkte') or [];a=r.get('abschnitte') or []
        for q in p:N.setdefault(q['name'].strip().lower(),set()).add(q['z'])
        if any('(Abschnitt' in x['name'] for x in a):F.append(n+': Abschnitte nur durchnummeriert statt beschrieben')
        if p and any(q['name'].lower().startswith('gipfel') for q in p[:-1]):F.append(n+': Gipfel steht nicht als letzter Wegpunkt')
        if p and r.get('art')!='ATTEMPT' and not r.get('endet_unter_gipfel') and d.get('hoehe') and abs(p[-1]['z']-d['hoehe'])>60:F.append(n+': letzter Wegpunkt liegt nicht auf Gipfelhöhe')
        if not r.get('gleich_wie') and a:mus.setdefault(tuple((x['baustein'],x['fels'],x['eis']) for x in a),[]).append(n)
        if not r['id'].startswith('MM_NEU') and len(r.get('gesucht') or [])<3:F.append(n+': gesucht fehlt (mindestens 3 Suchanfragen)')
        if not r['id'].startswith('MM_NEU') and len({q.split('/')[2] for q in r.get('quellen') or [] if '://' in q})<2 and len(r.get('gesucht') or [])<5:F.append(n+': nur eine Internetseite, dann mindestens 5 Suchanfragen')
    F+=[f'{k}: dieselbe Stelle mit verschiedenen Höhen {sorted(v)}' for k,v in N.items() if max(v)-min(v)>40]
    F+=[f'gleiche Abschnitte bei {len(v)} Routen: {", ".join(v)}' for v in mus.values() if len(v)>=3]
    H=[];g={};li={};echt=[r for r in L if not any(w in r['name'].lower() for w in('leichtest','abstieg','abseil','ablassen'))]
    for r in echt:
        if r.get('gesucht') and r.get('wichtig') in('A','B'):g.setdefault(json.dumps(r['gesucht'],ensure_ascii=False),[]).append(r['name'])
        if r.get('wegpunkte'):li.setdefault(tuple((q['lat'],q['lon'],q['z']) for q in r['wegpunkte']),[]).append(r['name'])
        if r.get('wichtig') in('A','B') and not r.get('gesucht'):H.append(r['name']+': keine eigene Suche eingetragen')
    PAU=re.compile(r'(Unter|Mittler|Ober|Einstieg|Schwer|Gipfel)\w* ?(Teil|Wandteil|Wand|Stelle|Hälfte|Drittel)?$')
    H+=[r['name']+': Abschnitte nur unten, Mitte, oben, das ist geschätzt und braucht Stufe C' for r in echt if r.get('wichtig') in('A','B') and r.get('stufe')!='C' and r.get('abschnitte') and all(PAU.match(x['name']) for x in r['abschnitte'])]
    H+=[r['name']+': nur der Name ist belegt, das braucht Stufe C' for r in echt if r.get('stufe')!='C' and re.search(r'[Nn]ur (der )?Name\b[^.]*belegt',r.get('offen') or '')]
    H+=[f'dieselbe Suchliste bei {len(v)} Routen: {", ".join(v)}' for v in g.values() if len(v)>1]
    H+=[f'genau dieselbe Linie bei {len(v)} Routen (P336): {", ".join(v)}' for v in li.values() if len(v)>1]
    if STRENG:F+=H;H=[]
    print(os.path.basename(f),len(L),'Routen,',len(F),'Fehler');[print('  ',x) for x in F];schlecht+=len(F)
    [print('   Hinweis:',x) for x in H]
print('ok' if not schlecht else f'{schlecht} Fehler')
