"""Prüfung für Abenteuerkarten (FORMAT.md, Abschnitt Abenteuer). Die beiden Bergprüfungen passen hier nicht.
   python3 pruefen_karte.py KURZ [--ordner PFAD]     prüft den Ordner abenteuer_KURZ im Kartenprojekt und schreibt pruefung.txt
   python3 pruefen_karte.py KURZ --selbst            baut Fehler ein und sieht nach, ob jeder gefunden wird
Am Ende steht FERTIG: ja oder FERTIG: nein mit der Liste der Fehler."""
import sys,os,json,copy,numpy as np
from pyproj import Transformer,Geod
H=os.path.dirname(os.path.abspath(__file__));sys.path[:0]=[H];import format as F
W=os.path.abspath(os.path.join(H,'..','..','..'));GEOD=Geod(ellps='WGS84')
def lade(ordner):
    k=json.load(open(ordner+'/karte.json',encoding='utf8'));r=json.load(open(ordner+'/'+k['route'],encoding='utf8'));g=F.Gelaende(ordner+'/'+k['gelaende']['datei']);n=k['raster'];kach={i:tuple(a.copy() for a in g.kachel(*i)) for i in g.ix};g.m=kach;g.d=b''
    q=json.load(open(f"{W}/recherche/abenteuer/{k['ziel']}.json",encoding='utf8'));I=json.load(open(os.path.dirname(ordner)+'/index.json',encoding='utf8'));return dict(k=k,r=r,g=g,q=q,i=I,mb=sum(os.path.getsize(ordner+'/'+f) for f in(k['gelaende']['datei'],'karte.json',k['route']))/1e6)
def pruefe(D):
    F_=[];Z=[];k,r,g,q=D['k'],D['r'],D['g'],D['q'];res=k['raster']['res'];V=k['verzeichnis'];f=lambda ok,t:None if ok else F_.append(t)
    # 1 Kopf und Liste
    f(k['format']==1 and k['art']=='Abenteuer','Kopf: Format oder Art falsch');e=[x for x in D['i'] if x['ordner']==k['ordner']];f(len(e)==1 and e[0]['laenge_km']==k['laenge_km'] and e[0]['ordner']==k['ordner'] and e[0]['art']=='Abenteuer','Liste index.json passt nicht zur Karte');f(k['ziel']==q['ziel']==r['ziel'],'Ziel passt nicht zur Recherche');f(bool(k['quellen']),'keine Quellen der Daten');f(D['mb']<=50,'Karte zu groß')
    # 2 Gelände
    K=g.k['kachel'];Q=g.ix;f(len(Q)==k['gelaende']['kacheln'],'Zahl der Kacheln stimmt nicht');naht=0;steil=0;lo,hi=1e9,-1e9;eis=0;sp=np.zeros(4,int);n=0
    for (c,rr),(z,b,s,h) in g.m.items():
        lo,hi=min(lo,z.min()),max(hi,z.max());f(0<=c and 0<=rr and (c+1)*K<k['raster']['nx'] and (rr+1)*K<k['raster']['ny'],f'Kachel {c},{rr} außerhalb');f(b.max()<len(V['boden']),f'Kachel {c},{rr}: Boden unbekannt');f(s.max()<=3 and h.max()<=3,f'Kachel {c},{rr}: Spalten unbekannt')
        eis+=int(((h==0)&(s>0)).sum());sp+=np.bincount(np.minimum(s[:-1,:-1],3).ravel(),minlength=4);n+=K*K;gy,gx=np.gradient(z,res);steil=max(steil,float(np.degrees(np.arctan(np.hypot(gx,gy).max()))))
        for d,a,o in(((1,0),np.s_[:,-1],np.s_[:,0]),((0,1),np.s_[-1,:],np.s_[0,:])):
            t=g.m.get((c+d[0],rr+d[1]))
            if t:naht+=sum(int((u[a]!=w[o]).sum()) for u,w in zip((z,b,s,h),t))
    f(naht==0,f'{naht} Punkte passen am Rand zweier Kacheln nicht zusammen');f(eis==0,f'{eis} Punkte mit Spalten, wo kein Eis ist');f(abs(lo-k['zmin'])<.11 and abs(hi-k['zmax'])<.11,'zmin oder zmax stimmt nicht');f(-450<lo and hi<8900,'Höhen unmöglich');f(steil<(75 if res>=250 else 85),f'Zacke im Gelände, {steil:.0f} Grad')
    Z.append(f'Gelände: {len(Q)} Kacheln, {n} Zellen zu {res:.0f} m, {lo:.0f} bis {hi:.0f} m hoch, steilste Stelle {steil:.0f} Grad, Spalten keine/wenige/viele/sehr viele '+'/'.join(str(x) for x in sp))
    # 3 Linie
    p=r['punkte'];P={a:np.array(p[a],float) for a in('x','y','z','km','lat','lon','spalten','spalten_quelle')};N=p['n'];f(all(len(a)==N for a in P.values()),'Linie: Spalten verschieden lang');L=k['laenge_km']
    f(P['km'][0]==0 and abs(P['km'][-1]-L)<.01,'Linie: Kilometer gehen nicht von 0 bis zum Ende');f((np.diff(P['km'])>0).all(),'Linie: Kilometer laufen rückwärts');T=Transformer.from_crs(k['netz']['proj4'],4326,always_xy=True);a,b=T.transform(k['ursprung'][0]+P['x'],k['ursprung'][1]-P['y']);d=np.abs(GEOD.inv(a,b,P['lon'],P['lat'])[2]);f(d.max()<5,f'Linie: Lage und Koordinaten weichen bis {d.max():.0f} m ab')
    s=np.hypot(np.diff(P['x']),np.diff(P['y']));f(s.max()<=1.1*res,f'Linie: Lücke von {s.max():.0f} m');weg=0;dz=0;fels=0;falsch=0
    for i in range(N):
        try:h,bo,sa,qu=g.punkt(P['x'][i],P['y'][i],res)
        except KeyError:weg+=1;continue
        dz=max(dz,abs(h-P['z'][i]));fels+=V['boden'][bo]=='Fels' if bo<len(V['boden']) else 0;falsch+=sa!=P['spalten'][i]
    f(weg==0,f'Linie: {weg} Punkte außerhalb der Karte');f(dz<.2,f'Linie: Höhe weicht {dz:.1f} m vom Gelände ab');f(falsch==0,f'Linie: Spalten an {falsch} Punkten anders als im Gelände')
    if not any(x['boden'] in('Fels','Geröll') for x in q['abschnitte']):f(fels<=.02*N,f'Linie: {fels} Punkte auf Fels, obwohl kein Abschnitt darüber führt')
    ste=np.degrees(np.arctan(np.abs(np.diff(P['z']))/np.maximum(s,1)));Z.append(f'Linie: {N} Punkte, {L:.0f} km, steilste Stelle {ste.max():.1f} Grad, {r["aufstieg_m"]} m hinauf, {r["abstieg_m"]} m hinunter, Spalten an {int((P["spalten"]>0).sum())} Punkten')
    # 4 Wegpunkte
    f(len(r['wegpunkte'])==len(q['wegpunkte']),'Wegpunkte fehlen');mx=0
    for w,o in zip(r['wegpunkte'],q['wegpunkte']):
        i=w['punkt'];f(w['name']==o['name'],'Wegpunkt heißt anders als in der Recherche: '+w['name'])
        if not 0<=i<N:f(False,w['name']+': kein Punkt der Linie');continue
        f(np.hypot(w['x']-P['x'][i],w['y']-P['y'][i])<=res and abs(P['km'][i]-w['km'])<.6*res/1000+.01,w['name']+': liegt nicht auf der Linie')
        if not w.get('berichtigt'):f(abs(GEOD.inv(w['lon'],w['lat'],o['lon'],o['lat'])[2])<50 and (w['km']==o['km'] or k['bau'].get('km_nach_linie')),w['name']+': andere Lage als in der Recherche, ohne Grund')
        if not w.get('berichtigt') and o.get('z') is not None:u=abs(w['z']-o['z']);mx=max(mx,u);f(u<=max(30,.3*res/5 if res<250 else 30),f'{w["name"]}: Gelände {w["z"]:.0f} m, Recherche {o["z"]:.0f} m')
    f(r['wegpunkte'][0]['art']=='start' and r['wegpunkte'][-1]['art']=='ziel','Start oder Ziel fehlt');Z.append(f'Wegpunkte: {len(r["wegpunkte"])}, größter Höhenunterschied zur Recherche {mx:.0f} m, berichtigt {sum(bool(w.get("berichtigt")) for w in r["wegpunkte"])}')
    for w,v in zip(r['wegpunkte'],r['wegpunkte'][1:]):
        i,j=w['punkt'],v['punkt'];l=float(np.abs(GEOD.inv(P['lon'][i:j],P['lat'][i:j],P['lon'][i+1:j+1],P['lat'][i+1:j+1])[2]).sum())/1000;u=(v['km']-w['km'])/max(l,1e-6);f(.93<=u<=3,f'{w["name"]} bis {v["name"]}: Recherche {v["km"]-w["km"]:.0f} km, Linie {l:.0f} km')
    # 5 Abschnitte und Gefahren
    A=r['abschnitte'];f(len(A)==len(q['abschnitte']) and A[0]['punkt_von']==0 and A[-1]['punkt_bis']==N-1,'Abschnitte decken die Route nicht ab')
    for x,y in zip(A,A[1:]):f(x['punkt_bis']==y['punkt_von'] and x['bis_km']==y['von_km'],f'Lücke zwischen {x["name"]} und {y["name"]}')
    for x,o in zip(A,q['abschnitte']):
        v,b=x['punkt_von'],x['punkt_bis'];f(v<b,x['name']+': leer');G={t['art']:t['stufe'] for t in x['gefahren']};f(all(t in V['gefahren'] and s in(1,2,3) for t,s in G.items()),x['name']+': Gefahr unbekannt');f(bool(G) or not o['gefahren'],x['name']+': Gefahren fehlen');f(x['boden']==o['boden'],x['name']+': Boden anders als in der Recherche')
        f(abs(x['hoehe_von']-P['z'][v])<.2 and abs(x['hoehe_bis']-P['z'][b])<.2,x['name']+': Höhe passt nicht');s=P['spalten'][v:b+1];eisig=(P['spalten_quelle'][v:b+1]>0).mean()>.3
        if 'spalten' in G and eisig:f((s>0).any(),x['name']+': Spalten genannt, aber an der Linie keine')
        if 'spalten' not in G and 'eisbruch' not in G:f((s>1).mean()<.1,x['name']+': viele Spalten an der Linie, aber nicht genannt')
        f((s>1).mean()<.5 or G.get('spalten',0)==3 or 'eisbruch' in G,x['name']+': übliche Route führt überwiegend durch viele Spalten')
    for t in r['stellen']:f(t['art'] in V['gefahren'] and 0<=t['punkt_von']<t['punkt_bis']<N and t['stufe'] in(1,2,3) and t.get('quelle'),'Stelle falsch: '+t['name'])
    Z.append('Gefahren: '+', '.join(f'{V["gefahren"][a]} in {c}' for a,c in sorted(((a,sum(a in [t["art"] for t in x["gefahren"]] for x in A)) for a in V['gefahren']),key=lambda v:-v[1]) if c)+f' von {len(A)} Abschnitten')
    # 6 Stationen, Orte, Rekorde
    f(len(r['stationen'])==len(q['stationen']),'Stationen fehlen')
    for s in r['stationen']:
        f(isinstance(s['baujahr'],int),s['name']+': Baujahr fehlt');f(not s['abriss'] or s['abriss']>(s['baujahr'] or 0),s['name']+': abgebaut vor dem Bau')
        try:h=g.punkt(s['x'],s['y'],res)[0];f(abs(h-s['z'])<.2,s['name']+': Höhe passt nicht')
        except KeyError:f(False,s['name']+': liegt nicht auf der Karte')
    for o in r['orte']:
        try:g.punkt(o['x'],o['y'],res)
        except KeyError:f(False,o['name']+': liegt nicht auf der Karte')
    f(bool(r['rekorde']) and all(x['jahr'] is None or 1500<x['jahr']<2100 for x in r['rekorde']) and all(x['quelle'] for x in r['rekorde']),'Rekorde mit falschem Jahr oder ohne Quelle');f(bool(r['erste'] and r['erste'].get('jahr')) or bool(r.get('erste_vermerk')),'Erste Begehung fehlt, und kein Vermerk warum');f(all(r.get(x) for x in('jahreszeit','stand_1963','anreise','quellen')),'Jahreszeit, Stand 1963, Anreise oder Quellen fehlen')
    o=sum(x['jahr'] is None for x in r['rekorde'])
    if o:Z.append(f'HINWEIS {o} Rekorde ohne bekanntes Jahr')
    w=[x['abstand_km'] for x in k['bau']['spur']['punkte']]
    if w:f(max(w)<=15,f'Linie {max(w):.0f} km neben den Vergleichspunkten');Z.append(f'Vergleich mit {k["bau"]["spur"]["was"]}: {len(w)} Punkte, im Mittel {np.mean(w):.1f} km und höchstens {max(w):.1f} km neben der Linie')
    Z.append(f'Stationen {len(r["stationen"])}, Orte {len(r["orte"])}, Rekorde {len(r["rekorde"])}, {D["mb"]:.2f} MB');return F_,Z
def selbst(D):
    """je Prüfung ein eingebauter Fehler"""
    kk=next(iter(D['g'].m));m=len(D['r']['punkte']['x'])//2;S=lambda o,p,v:exec('o%s=v'%p,{'o':o,'v':v})
    def eisfrei(d):
        for z,b,s,h in d['g'].m.values():
            j=np.argwhere((h==0))
            if len(j):s[tuple(j[0])]=1;return
        h[0,0]=0;s[0,0]=2
    T={'Kopf':lambda d:S(d['k'],"['art']",'Massiv'),'Liste':lambda d:d['i'].clear(),'Kachel fehlt':lambda d:(d['g'].ix.pop(kk),d['g'].m.pop(kk)),'Naht':lambda d:[t[0].__setitem__(np.s_[:,-1],t[0][:,-1]+1) for t in d['g'].m.values()],'Spalten ohne Eis':eisfrei,'Zacke':lambda d:d['g'].m[kk][0].__setitem__((9,9),8000),'Boden unbekannt':lambda d:d['g'].m[kk][1].__setitem__((9,9),200),
       'Kilometer rückwärts':lambda d:S(d['r'],f"['punkte']['km'][{m}]",0),'Lage falsch':lambda d:S(d['r'],f"['punkte']['lat'][{m}]",0),'Lücke':lambda d:S(d['r'],f"['punkte']['x'][{m}]",d['r']['punkte']['x'][m]+3*d['k']['raster']['res']),'Höhe falsch':lambda d:S(d['r'],f"['punkte']['z'][{m}]",9999),'Punkt draußen':lambda d:S(d['r'],f"['punkte']['x'][{m}]",-9e6),'Spalten der Linie':lambda d:S(d['r'],f"['punkte']['spalten'][{m}]",3-d['r']['punkte']['spalten'][m]),
       'Wegpunkt verschoben':lambda d:S(d['r'],"['wegpunkte'][2]['x']",0),'Wegpunkt zu hoch':lambda d:[w.update(z=w['z']+99,berichtigt=None) for w in d['r']['wegpunkte']],'Abschnitt fehlt':lambda d:d['r']['abschnitte'].pop(1),'Lücke im Abschnitt':lambda d:S(d['r'],"['abschnitte'][1]['punkt_von']",d['r']['abschnitte'][1]['punkt_von']+3),'Gefahr unbekannt':lambda d:S(d['r'],"['abschnitte'][0]['gefahren'][0]['art']",'drachen'),'Gefahren fehlen':lambda d:d['r']['abschnitte'][0]['gefahren'].clear(),
       'Station ohne Baujahr':lambda d:S(d['r'],"['stationen'][0]['baujahr']",None),'Station draußen':lambda d:S(d['r'],"['stationen'][0]['x']",-9e6),'Rekord ohne Quelle':lambda d:S(d['r'],"['rekorde'][0]['quelle']",''),'Erste fehlt':lambda d:(S(d['r'],"['erste']",None),d['r'].pop('erste_vermerk',None))}
    if not D['r']['stationen']:T={n:t for n,t in T.items() if not n.startswith('Station')}      # ohne Stationen gibt es daran nichts zu prüfen
    alt=set(pruefe(D)[0]);gut=0
    for n,t in T.items():
        d={a:(copy.deepcopy(v) if a!='g' else v) for a,v in D.items()};g=copy.copy(D['g']);g.ix=dict(g.ix);g.m={i:tuple(a.copy() for a in v) for i,v in g.m.items()};d['g']=g;t(d)
        try:neu=set(pruefe(d)[0])-alt
        except Exception as e:neu={'bricht ab: '+repr(e)}
        ok=bool(neu) and not any('bricht ab' in x for x in neu);gut+=ok;print(('gefunden   ' if ok else 'ÜBERSEHEN  ')+n+': '+(sorted(neu)[0] if neu else ''))
    print(f'SELBSTPRÜFUNG: {gut} von {len(T)} gefunden');return gut==len(T)
if __name__=='__main__':
    kurz=sys.argv[1];o=sys.argv[sys.argv.index('--ordner')+1] if '--ordner' in sys.argv else F.karten();D=lade(o+'/abenteuer_'+kurz)
    if '--selbst' in sys.argv:sys.exit(0 if selbst(D) else 1)
    f,z=pruefe(D);t='\n'.join([f'Prüfung Abenteuer {kurz}, Version {D["k"]["version"]}']+z+['FEHLER '+x for x in f]+['FERTIG: '+('ja' if not f else f'nein, {len(f)} Fehler')])+'\n';print(t,end='');open(o+'/abenteuer_'+kurz+'/pruefung.txt','w',encoding='utf8').write(t);sys.exit(1 if f else 0)
