"""Trägt abschnitte_berichtigt aus der Konfig in schon gebaute Einheiten ein, ohne sie neu zu bauen: python3 wert_nachtragen.py NN   (danach stueck.py NN zusammen). Felder und Nummern bleiben gleich.
Ein Neubau mit derselben Konfig setzt dieselben Werte (bau.py, recherche)"""
import sys,os,json,pickle
from laden import konfig,arbeit
nr=int(sys.argv[1]);K=konfig(nr);A=arbeit(nr);import bau
for e in range(1,len(json.load(open(A+'einheiten.json')))+1):
    f=A+'einheit_%02d.pkl'%e;E=pickle.load(open(f,'rb'));F=E['F'];n=set()
    for r in E['routen']:
        for a in r['abschnitte']:
            for q in K.get('abschnitte_berichtigt',[]):
                if r['ziel']!=q['ziel'] or q['name'] not in a['name'] or (a['von'],a['bis'])!=(q['von_z'],q['bis_z']):continue
                alt={w:int(a.get(w) or 0) for w in ('fels','eis')}
                for w in ('fels','eis'):
                    if w not in q:continue
                    a[w]=q[w];r['wert_'+w]=max(int(r['wert_'+w] or 0),q[w])
                    for x in r['felder'][a['felder_von']:a['felder_bis']+1]:
                        if int(F[w][x])==alt[w] or int(F[w][x])==q[w]:
                            F[w][x]=q[w];n.add(int(x))
                            if w=='fels' and 'griffe' in q:F['griffe'][x]=q['griffe']
                if q['grund'] not in (r.get('offen') or ''):r['offen']=((r.get('offen') or '')+' '+q['grund']).strip()
    for r in E['routen']:      # leichtester Weg und Abstieg haben die Werte der Route, der sie folgen
        z=next((x for x in E['routen'] if x['id']==r.get('folgt') and x['felder']),None)
        if n and z is not None:r['wert_fels'],r['wert_eis']=z['wert_fels'],z['wert_eis']
    for r in E['routen']:      # läuft eine leichtere Route über so ein Feld, zählt dort ihr Wert (wie beim Bauen)
        for w in ('fels','eis'):
            g=[x for x in r['felder'] if x in n and int(F[w][x])>int(r['wert_'+w] or 0)]
            for x in g:F[w][x]=int(r['wert_'+w]);print('  Feld',x,'bleibt bei',w,int(r['wert_'+w]),'wegen',r['name'][:50])
    if n:pickle.dump(E,open(f,'wb'),protocol=4);print('Einheit',e,'Felder geändert',sorted(n),[(r['name'][:30],r['wert_fels'],r['wert_eis']) for r in E['routen'] if 'K2' in r['ziel']])
