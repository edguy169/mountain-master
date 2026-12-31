# Probe zur Kartenliste (P312): jedes Ziel genau einmal, Gebiete wirklich getrennt, Stuecke nicht zu gross, Nachbarn gegenseitig
import json,os,math
P=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','');K=json.load(open(P+'karten.json'));D=json.load(open(P+'massivliste.json'))
def km(a,b):
    p=math.radians;x=math.sin(p(b[0]-a[0])/2)**2+math.cos(p(a[0]))*math.cos(p(b[0]))*math.sin(p(b[1]-a[1])/2)**2
    return 12742*math.asin(min(1,x**.5))
Z={z['id']:z for x in D for z in x['ziele']};soll={z['id'] for x in D if x['art']!='Durchquerung' for z in x['ziele'] if not z.get('doppelt_von') and not z['id'].startswith('NEBEN_')}
ist=[(q,g['nr'],s['nr']) for g in K['gebiete'] for s in g['stuecke'] for q in s['ziele']];F=[]
if sorted(q for q,_,_ in ist)!=sorted(soll):F.append('Ziele fehlen oder stehen doppelt')
# Bewusst getrennte Gebiete stehen mit Grund in karten.json. Stimmt eine Ausnahme nicht mehr, muss sie weg
A=K['ausnahmen'];TR={tuple(sorted(x)) for x in A['getrennt']};OU=set(A['ohne_uebergang']);gebraucht=set()
L=[(Z[q]['lat'],Z[q]['lon'],g,s) for q,g,s in ist]
for i,a in enumerate(L):
    for b in L[:i]:
        if a[2]!=b[2] and abs(a[0]-b[0])<.3 and km(a,b)<=30:
            if tuple(sorted((a[2],b[2]))) in TR:gebraucht.add(tuple(sorted((a[2],b[2]))))
            else:F.append(f'Gebiet {a[2]} und {b[2]} liegen unter 30 km')
for g in K['gebiete']:
    S={s['nr']:s for s in g['stuecke']}
    for s in S.values():
        if (s['km2'] or 0)>1600:F.append(s['nr']+' zu groß')
        for n in s['nachbarn']:
            if n['stueck'] not in S or s['nr'] not in [m['stueck'] for m in S[n['stueck']]['nachbarn']]:F.append(s['nr']+' Nachbar nicht gegenseitig')
    # alles im Gebiet haengt ueber Nachbarn zusammen
    o={g['stuecke'][0]['nr']};w=list(o)
    while w:
        for n in S[w.pop()]['nachbarn']:
            if n['stueck'] not in o:o.add(n['stueck']);w.append(n['stueck'])
    if len(o)!=len(S):
        if g['nr'] in OU:gebraucht.add(g['nr'])
        else:F.append(f"Gebiet {g['nr']} hängt nicht zusammen")
for x in (TR|OU)-gebraucht:F.append(f'Ausnahme {x} braucht es nicht mehr')
print(len(K['gebiete']),'Gebiete',sum(len(g['stuecke']) for g in K['gebiete']),'Stücke',len(ist),'Ziele');print(*sorted(set(F)),sep='\n') if F else print('ok')
