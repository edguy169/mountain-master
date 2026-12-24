"""Setzt die geschätzten Wegpunkte der Recherche auf das Gelände. Die Recherche kannte nur grobe Höhen, viele Lagen lagen 100 bis 1.000 m daneben, oft auf dem falschen Turm.
Die Dateien der Recherche bleiben, wie sie sind, alles steht in konfig/lage_SCHLUESSEL.json:
  waende   Blick von vorn: zwei Punkte VOR der Wand, von vorn gesehen links und rechts, dazu wie tief in den Berg geschaut wird (lagen.py KARTE wand NAME zeigt das Bild)
  gipfel   richtige Lage der Gipfel je Name in der Recherche [Breite, Länge]
  orte     richtige Lage der übrigen Orte [Breite, Länge] oder [Breite, Länge, Höhe]
  routen   Kennung: {"wand":..., "s":[[Anteil der Höhe 0 bis 1, Meter entlang der Wand], ...], "ziel": Name des Endpunkts, "fuss": Nummer des Wegpunkts am Wandfuß}
           oder {"punkte":[[Nummer des alten Wegpunkts oder null, Breite, Länge], ...]} für Wege über das Gelände
Höhen: Fuß und Gipfel kommen aus dem Gelände, dazwischen werden Wegpunkte und Abschnitte im selben Verhältnis gestreckt."""
import os,re,json,copy,numpy as np
from scipy import ndimage as ndi
from pyproj import Transformer
from wandblick import Wand
H=os.path.dirname(os.path.abspath(__file__));HINWEIS=' Lage und Höhen sind auf das genaue Gelände gesetzt , der Verlauf in der Wand bleibt geschätzt.'
def setzen(K,L,J):
    J=dict(dict(waende={},gipfel={},orte={},punkte={},routen={}),**J)
    from laden import arbeit
    A=arbeit(K['_schluessel']);da=os.path.exists(A+'z.npy');kg={g.get('id'):g for g in K['gipfel']}
    if da:z=np.load(A+'z.npy',mmap_mode='r');G=json.load(open(A+'gitter.json'))['ziel'];W={};TT=Transformer.from_crs(4326,K['epsg'],always_xy=True)
    ny,nx=z.shape if da else (0,0)
    for D in L:
        g=kg.get(D['ziel'])
        if g:D['lat'],D['lon']=g['lat'],g['lon']
        ort={}
        for o in D['orte']:
            q=J['gipfel'].get(o['name']) or J['orte'].get(o['name'])
            if q:
                o['lat'],o['lon']=q[0],q[1];o['genau']='belegt' if o['name'] in J['gipfel'] else o['genau']
                if len(q)>2:o['z']=q[2]
            ort[o['name']]=o
        for r in D['routen']:
            r['wegpunkte']=[dict(p) for p in r['wegpunkte']];r['offen']=r.get('offen') or '';alt=copy.deepcopy(r['wegpunkte'])
            for p in r['wegpunkte']:      # Punkte mit dem Namen eines berichtigten Orts wandern mit
<<<<<<< Updated upstream
                if not p['name']:continue      # Zwischenpunkte haben keinen Namen
                q=J['punkte'].get(p['name']) or next((o for n,o in ort.items() if n and (n==p['name'] or n.split(' (')[0]==p['name'].split(' (')[0])),None)
=======
                if not p.get('name'):continue      # Zwischenpunkte aus wege haben keinen Namen
                q=J['punkte'].get(p['name']) or next((o for n,o in ort.items() if n==p['name'] or n.split(' (')[0]==p['name'].split(' (')[0]),None)
>>>>>>> Stashed changes
                if isinstance(q,dict):p['lat'],p['lon'],p['z']=q['lat'],q['lon'],q['z']
                elif q:p['lat'],p['lon']=q[0],q[1];p['z']=q[2] if len(q)>2 else p['z']
            e=J['routen'].get(r['id'])
            if not e or not da:continue
            def h(la,lo):
                X,Y=TT.transform(lo,la);return float(ndi.map_coordinates(z,[[(Y-G[5])/G[4]-.5],[(X-G[2])/G[0]-.5]],order=1,mode='nearest')[0])
            neu=[];mitz=[];balt=[a_['bis_z'] for a_ in r['abschnitte']]
            for i_,p in enumerate(r['wegpunkte']):p['_alt']=i_
            for p in r['wegpunkte'][-1:]:p['z']=round(min(p['z'],max(h(p['lat']+a/111000,p['lon']+b/76000) for a in (-6,0,6) for b in (-6,0,6))+3)) if p['name'] in J['punkte'] else p['z']      # schmale Gipfel sind im Gelände etwas niedriger, die Route endet auf dem Gelände
            if e.get('abschnitte'):      # Änderungen an Abschnitten, je mit Grund: {"Nummer": {...}}
                for i,c in e['abschnitte'].items():r['abschnitte'][int(i)].update(c)
            if 'wand' in e:
                w=W.setdefault(e['wand'],Wand(z,G,K['epsg'],J['waende'][e['wand']]));f=e.get('fuss',1);zu=alt[f]['z'];zo=alt[-1]['z'];S=np.array(e['s'],float);ziel=e.get('ziel');en=r['wegpunkte'][-1] if ziel is None else None
                if ziel:q=J['gipfel'].get(ziel) or J['punkte'].get(ziel) or (ort[ziel]['lat'],ort[ziel]['lon'],ort[ziel]['z']);en=dict(r['wegpunkte'][-1],lat=q[0],lon=q[1],z=round(h(q[0],q[1])))
                a,b,X,Y,Z=w.fuss_kante(S[0,1],e.get('fuss_grad',52.));hf=float(Z[a]) if e.get('fuss_z') is None else e['fuss_z'];ho=float(en['z'])
                if e.get('ende')=='kante':la,lo,ho=w.punkt(S[-1,1],1e9);en=dict(en,lat=round(la,6),lon=round(lo,6),z=round(ho))      # hört an der Oberkante der Wand auf
                if e.get('oben_z'):ho=float(e['oben_z']);la,lo,_=w.punkt(S[-1,1],ho);en=dict(en,lat=round(la,6),lon=round(lo,6),z=round(ho))
                if e.get('ende')=='wand':ho=hf+zo-zu;la,lo,_=w.punkt(S[-1,1],ho);en=dict(en,lat=round(la,6),lon=round(lo,6),z=round(ho))      # hört mitten in der Wand auf
                for p,al in zip(r['wegpunkte'][:f],alt[:f]):neu.append(p);mitz.append((al['z'],p['z']))
                neu+=[dict(name='Zwischenpunkt',genau='geschätzt',lat=q[0],lon=q[1],z=round(h(q[0],q[1]))) for q in e.get('zustieg',[])] if f else []      # Zustieg auf den Wegen aus OpenStreetMap (lagen.py KARTE zustiege)
                P=[((al['z']-zu)/max(zo-zu,1),p) for p,al in zip(r['wegpunkte'][f:-1],alt[f:-1])]
                T=sorted([(t,p) for t,p in P]+[(t,None) for t in np.linspace(0,1,max(2,int((ho-hf)/45)+1))[1:-1] if min(abs(t-q[0]) for q in P)>.04],key=lambda q:q[0])
                for t,p in T:
                    zz=hf+t*(ho-hf);la,lo,_=w.punkt(float(np.interp(t,S[:,0],S[:,1])),zz,0 if t>0 else a);q=dict(p) if p else dict(name='Zwischenpunkt',genau='geschätzt');q.update(lat=round(la,6),lon=round(lo,6),z=round(min(zz,_) if t>0 else hf));neu.append(q)
                    if p:mitz.append((zu+t*(zo-zu),q['z']))
                neu.append(en);mitz.append((zo,en['z']))
            else:
                for i,la,lo in e['punkte']:
                    q=dict(r['wegpunkte'][i]) if i is not None else dict(name='Zwischenpunkt',genau='geschätzt');q.update(lat=la,lon=lo,z=round(h(la,lo)));neu.append(q)
                    if i is not None:mitz.append((alt[i]['z'],q['z']))
            stelle={p.pop('_alt'):i_ for i_,p in enumerate(neu) if '_alt' in p};t_=0      # wo ein Abschnitt an einem Wegpunkt der Recherche endet, endet er genau dort, auch wenn der Zustieg vorher schon einmal auf dieser Höhe war
            for a_,b_ in zip(r['abschnitte'],balt):
                i_=next((i_ for i_ in range(t_+1,len(alt)) if i_ in stelle and abs(alt[i_]['z']-b_)<=5),None)
                if i_ is not None:a_['ende_wp']=stelle[i_];t_=i_
            if e.get('zustieg') and re.match('Zustieg|Zugang|Weg ',r['abschnitte'][0]['name']) and int(r['abschnitte'][0].get('fels') or 0)>2 and r['abschnitte'][0].get('ende_wp')==stelle.get(e.get('fuss',1)):
                r['abschnitte'][0]['fels']=2;r['offen']+=' Der Zustieg führt im Gelände über Wege und leichte Hänge, deshalb steht dort 2 statt 3.'
            r['wegpunkte']=neu;m=np.array(sorted(mitz),float);m[:,1]=np.maximum.accumulate(m[:,1]);u,ix=np.unique(m[:,0],return_index=True);v=np.array([m[m[:,0]==q,1].max() for q in u])
            for a_ in r['abschnitte']:
                for k in ('von_z','bis_z'):a_[k]=int(round(float(np.interp(a_[k],u,v))))
            r['offen']+=HINWEIS+(' '+e['grund'] if e.get('grund') else '')
    return L
