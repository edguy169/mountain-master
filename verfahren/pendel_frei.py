"""Freie Route neben einer Route mit Pendel (Nachtrag zu KARTEN-E, 26.12.2026): dieselben Felder wie das Vorbild, nur an den Umgehungen andere. Kein Neubau, kein Feld wird geteilt.
    python3 verfahren/pendel_frei.py KARTE [--probe]
Die Konfig der Karte nennt unter pendel_frei je Route: route (Kennung in der Recherche), vorbild, umgehung (Liste aus statt und felder, beide mit dem Feld davor und danach), abschnitte (Platz des Abschnitts im Vorbild je neuem Abschnitt), lage, grund.
Werte bekommen nur Felder, die vorher keine Route hatte."""
import sys,os,json,math,copy,subprocess,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
import routen_nachtragen as RN,karten_eichen as KE
def lauf(o,probe=False):
    d=os.path.join(os.path.abspath(KE.KP),o)+'/';J=RN.bau_recherche(o);S=RN.Karte(None,d,J);F=S.F;K=S.kfg;ist={r['id']:r for r in S.routen};sf=d+'recherche_stand.json';stand=json.load(open(sf)) if os.path.exists(sf) else None;melde=[];waende=set();neu=[]
    X=lambda f:[round(float(F[k][f]),1) for k in ('x','y','z')]
    for q in K.get('pendel_frei',[]):
        if q['route'] in ist:print('schon da',q['route']);continue
        D,r=next((D,r) for D in J['R'] for r in D['routen'] if r['id']==q['route']);v=ist[q['vorbild']];k=list(v['felder']);se=[-1]*len(k)
        for x,b in enumerate(v['abschnitte']):
            for t in range(b['felder_von'],b['felder_bis']+1):se[t]=x
        L=[list(p) for p in v['linie']]
        for u in q['umgehung']:
            i=k.index(u['statt'][0]);assert k[i:i+len(u['statt'])]==u['statt'],(u,k[i:i+len(u['statt'])]);j=i+len(u['statt'])
            A=np.array(L);t0=int(np.linalg.norm(A-X(u['statt'][0]),axis=1).argmin());t1=t0+int(np.linalg.norm(A[t0:]-X(u['statt'][-1]),axis=1).argmin());L[t0:t1+1]=[X(f) for f in u['felder']]
            k[i:j]=u['felder'];se[i:j]=u['abschnitt']
        for a,b in zip(k,k[1:]):assert b in S.nb(a),('keine Nachbarn',a,b)
        ab=[]
        for x,a in enumerate(r['abschnitte']):      # Grenzen: jedes Feld gehört zu dem neuen Abschnitt, der zum alten Platz passt
            h=[t for t,s in enumerate(se) if (s if isinstance(s,str) else q['abschnitte'][s])==(x if not isinstance(se[t],str) else str(x))];ab.append(dict(name=a['name'],von=a['von_z'],bis=a['bis_z'],baustein=a['baustein'],fels=a['fels'],eis=a.get('eis',0),haken=a.get('haken',0),markant=a.get('markant',False),felder_von=h[0],felder_bis=h[-1]))
        assert ab[0]['felder_von']==0 and all(a['felder_bis']+1==b['felder_von'] for a,b in zip(ab,ab[1:])) and ab[-1]['felder_bis']==len(k)-1,[(a['felder_von'],a['felder_bis']) for a in ab]
        wp=[]
        for p in r['wegpunkte']:x,y=S.T.transform(p['lon'],p['lat']);wp.append(dict(name=p['name'],x=round(x-S.K['ursprung'][0],1),y=round(S.K['ursprung'][1]-y,1),z=p['z'],lat=p['lat'],lon=p['lon'],genau=p.get('genau')))
        e=S.kopf(D,r);nz=S.netz(int(np.bincount(F['wand'][k])[1:].argmax()))
        def mitte(f):z_,c=np.nonzero(nz['feld']==f);return [round(float(nz['s0']+c.mean()*nz['ds']),1),X(f)[2]] if len(z_) else None
        e.update(wand=v['wand'],laenge_m=int(sum(math.dist(a,b) for a,b in zip(L,L[1:]))),hoehenmeter=int(L[-1][2]-L[0][2]),felder=[int(f) for f in k],wegpunkte=wp,abschnitte=ab,linie=L,linie_wand=[m for m in map(mitte,k) if m]);e.pop('pendel',None)
        for x,a in enumerate(r['abschnitte']):
            for f in k[ab[x]['felder_von']:ab[x]['felder_bis']+1]:
                if F['routen'][f]==0:S.setze(f,a,int(a['fels']),int(a.get('eis') or 0));melde.append('Feld %d hat jetzt Fels %d, Abschnitt %s'%(f,a['fels'],a['name'][:60]))
        S.routen.insert(S.routen.index(v)+1,e);neu.append(e['id'])
        for f in set(k):F['routen'][f]+=1
        waende|={int(w)-1 for w in np.unique(F['wand'][k]) if w}
        if stand is not None:stand[e['id']]=RN.kennzahlen(next(y for D_ in J['roh'] for y in D_['routen'] if y['id']==e['id']))
        print(e['name'],len(k),'Felder, gemeinsam mit dem Vorbild',len(set(k)&set(v['felder'])),'eigene',sorted(set(k)-set(v['felder'])))
    S.sperren(waende,melde);Fe=S.pruefe(neu,waende)
    for m in melde:print('  ',m)
    if Fe:print('NEIN',Fe[:8]);return 1
    if not probe and neu:print('geändert',S.schreibe(stand))
    print('JA');return 0
if __name__=='__main__':sys.exit(lauf(sys.argv[1],'--probe' in sys.argv))
