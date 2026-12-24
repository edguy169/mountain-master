"""Nachtrag vom 24.12.2026, Punkt 1: liegt jede Route auf der Bergseite, die ihr Name nennt, und steht jede Hütte an ihrem Platz?  python3 lagepruefung.py NN
Gemessen wird an der Linie aus wegpunkte_NN.json (sonst Recherche): Richtung vom Gipfel zur Route im Teil 80 bis 700 m vom Gipfel, bei Wänden dazu die Hangrichtung des Geländes unter der Linie (über 60 m geglättet).
Dieselbe Rechnung mit den Lagen der Recherche zeigt, wie viele vorher falsch lagen. Hütten gegen OpenStreetMap."""
import sys,os,json,math,re,numpy as np
from scipy import ndimage as ndi
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
from laden import recherche_dateien,konfig
import wegpunkte as WP
RI=['nord','nordnordost','nordost','ostnordost','ost','ostsüdost','südost','südsüdost','süd','südsüdwest','südwest','westsüdwest','west','westnordwest','nordwest','nordnordwest']
def richtung(name):
    n=name.lower()
    for r in sorted(RI,key=len,reverse=True):
        if re.search(r'(^|[^a-zäöü])%s(lich\w* )?(wand|flanke|grat|pfeiler|kante|sporn|rinne|couloir|rippe|seite|verschneidung|wandrippe|wandpfeiler|wandrinne)'%r,n):return RI.index(r)*22.5
    return None
ab=lambda a,b:abs((a-b+180)%360-180)
def rechnen(nr):
    G=WP.Gelaende(nr);K=konfig(nr);W=json.load(open(os.path.join(H,'wegpunkte_%02d.json'%nr),encoding='utf8'));gip={g['id']:g for g in K['gipfel']};z=ndi.gaussian_filter(G.z,3);gy,gx=np.gradient(z,G.r);asp=np.degrees(np.arctan2(-gx,gy))%360;osm=json.load(open(WP.arbeit(nr)+'osm.json'));out=[];n=0;vor=0;nach=0;ohne=[]
    def messen(P,g,grat=False):
        gi,gj=G.ij(g['lat'],g['lon']);L=[G.ij(p['lat'],p['lon']) for p in P];Q=[]
        for a,b in zip(L,L[1:]):
            m=max(1,int(math.hypot(a[0]-b[0],a[1]-b[1])));Q+=[(a[0]+(b[0]-a[0])*q/m,a[1]+(b[1]-a[1])*q/m) for q in range(m)]
        Q=np.array(Q+[L[-1]],float);d=np.hypot(Q[:,0]-gi,Q[:,1]-gj)*G.r;m=(d>40)&(d<300) if grat else (d>80)&(d<700)
        if m.sum()<3:return None,None
        r=np.radians(np.degrees(np.arctan2(Q[m,1]-gj,-(Q[m,0]-gi))));lage=math.degrees(math.atan2(np.sin(r).mean(),np.cos(r).mean()))%360
        a=np.radians(asp[Q[m,0].astype(int),Q[m,1].astype(int)]);return lage,math.degrees(math.atan2(np.sin(a).mean(),np.cos(a).mean()))%360
    for f in recherche_dateien(nr):
        D=json.load(open(f,encoding='utf8'));g=gip[D['ziel']]
        for r in D['routen']:
            if str(r['name']).startswith(WP.LEICHT):continue
            s=richtung(r['name']);n+=1
            if s is None:ohne.append((D['name'],r['name'],[round(v) if v is not None else None for v in messen(W['routen'].get(r['id'],r['wegpunkte']),g)],r.get('linie_art')));continue
            wand=bool(re.search(r'wand|flanke|rinne|couloir|seite|verschneidung',r['name'].lower()));e=[]
            for P in (r['wegpunkte'],W['routen'].get(r['id'],r['wegpunkte'])):
                l,a=messen(P,g,not wand);e.append(None if l is None else (min(ab(l,s),ab(a,s)) if wand else ab(l,s),round(l),round(a)))
            schlecht=[x is not None and x[0]>50 for x in e];vor+=schlecht[0];nach+=schlecht[1]
            if schlecht[0] or schlecht[1]:print('JETZT FALSCH' if schlecht[1] else 'war falsch  ',D['name'],'|',r['name'],'| soll',s,'Recherche',e[0],'jetzt',e[1])
    print('Routen',n,'mit Himmelsrichtung im Namen',n-len(ohne),'vorher auf der falschen Seite',vor,'jetzt',nach);print('ohne Richtung im Namen (Lage vom Gipfel, Hangrichtung):')
    for o in ohne:print('  ',o)
    L=WP.benannt(G,osm);seh=set()
    for f in recherche_dateien(nr):
        D=json.load(open(f,encoding='utf8'))
        kw={q['name']:q for q in K.get('wegpunkte_korrektur',[]) if q.get('z') is None}
        for p in D.get('orte',[])+[p for r in D['routen'] for p in r['wegpunkte']]:
            if not re.search(r'hütte|rifugio|biwak|bivacco|capanna|chamanna|haus|hotel|malga|berghaus|diavolezza',p['name'].lower()) or re.search(r'unter|über |nach |wechsel|abzweig|oberhalb',p['name'].lower()) or (p['name'],p['z']) in seh:continue
            seh.add((p['name'],p['z']));w=set(WP.schluessel(p['name']));k=[(len(q&w)/len(q|w),art,la,lo,nm) for q,art,la,lo,nm in L if q&w and art in('huette','ort')];k=(1,'',kw[p['name']]['lat'],kw[p['name']]['lon'],p['name']) if p['name'] in kw else max([x for x in k if x[0]>=.5],default=None,key=lambda x:x[0]);i,j=G.ij(p['lat'],p['lon']);ist=next((x for R in W['routen'].values() for x in R if x.get('name')==p['name'] and x['z']==p['z']),None) or ({'lat':W['orte']['%s|%s'%(p['name'],p['z'])][0],'lon':W['orte']['%s|%s'%(p['name'],p['z'])][1]} if '%s|%s'%(p['name'],p['z']) in W['orte'] else p)
            a=G.ij(ist['lat'],ist['lon']);q=lambda u,v:round(math.hypot(u[0]-v[0],u[1]-v[1])*G.r)
            print('Hütte %-45s %5d m'%(p['name'][:45],p['z']),'Gelände jetzt',round(float(G.z[a])),*(('| Landkarte',k[4],'daneben: Recherche',q((i,j),G.ij(k[2],k[3])),'m, jetzt',q(a,G.ij(k[2],k[3])),'m') if k else ('| nicht in der Landkarte gefunden',)))
if __name__=='__main__':rechnen(int(sys.argv[1]))
