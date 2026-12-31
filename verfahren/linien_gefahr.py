"""Linien auf einem Sporn, einer Rippe, einem Pfeiler oder Grat laufen auf der Rippe und nicht in der Rinne daneben (KARTEN-S 2, 31.12.2026).
    python3 verfahren/linien_gefahr.py ORDNER [--projekt DIR] [--probe] [--nur TEXT]
Der Bau legt eine Linie zwischen zwei Wegpunkten auf den kürzesten Weg. An einer Rippe ist das oft die Rinne, durch die Eis und Steine fallen. Hier sucht jedes solche Stück den Weg mit den wenigsten Treffern
(Eisschlag und Steine der Karte, jeweils mal der Chance zu sterben, mal Länge), höchstens ein Viertel länger als der kürzeste (wie in routen_glatt.py), nie schwerer und nie steiler als das Stück vorher. Rinnen, Couloirs, Quergänge, Kamine und Gletscher bleiben.
Lager mit geschätzter Lage dürfen auf ein Feld daneben, höchstens 150 m weit (geschätzte Lagen waren bis 1,6 km falsch) und nicht mehr als 30 m neben seiner Höhe, wenn es dort weniger trifft und nicht steiler ist. Nur Stücke, auf denen Eis oder Steine die zweite Stufe von drei erreichen. Felder, Nachbarn und Gefahren bleiben."""
import sys,os,json,heapq,copy,re,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
import routen_nachtragen as RN,karten_eichen as KE,pendel as PE
RIPPE=re.compile(r'sporn|rippe|pfeiler|grat|spur|ridge|pillar|rib\b',re.I);RINNE=re.compile(r'rinne|couloir|flaschenhals|querung|quergang|schlucht|eisbruch|gletscher|weg und|flache|kamin|corridor|korridor',re.I)
VIERTEL=1.25;WEIT=150.;HOCH=30.
def lauf(o,projekt,probe=False,nur=None,ohne=frozenset(),J=None):
    d=os.path.join(os.path.abspath(projekt),o)+'/';J=J or RN.bau_recherche(o);S=RN.Karte(None,d,J);F=S.F;X=np.stack([F[k].astype(float) for k in 'xyz'],1);g=F['serac'].astype(float)*100/24*np.select([F['steil']<30,F['steil']<=40],[.63,.76],.92)+F['stein']*.4;F0={k:v.copy() for k,v in F.items()}      # Tote je Stunde in Prozent, beides nach dem Konzept (P102, P103)
    vor={r['id'] for r in S.routen if r.get('felder') and not S.hat_wert(r)};alt=S.pruefe([],set());ab=lambda a,b:float(np.linalg.norm(X[a]-X[b]));melde=[];ber=[]
    le=lambda p:sum(ab(a,b) for a,b in zip(p,p[1:]));tr=lambda p:sum(ab(a,b)*(g[a]+g[b])/2 for a,b in zip(p,p[1:]))
    def suche(a,b,lam,ok,zu,grenze):
        D={a:0.};V={};q=[(0.,a)];fertig=set()
        while q:
            _,f=heapq.heappop(q)
            if f==b:break
            if f in fertig:continue
            fertig.add(f)
            for n in S.nb(f):
                if n!=b and (n in zu or not ok(n)) or ab(a,n)+ab(n,b)>grenze:continue
                e=D[f]+ab(f,n)*(1+lam*(g[f]+g[n])/2)
                if e<D.get(n,1e18):D[n]=e;V[n]=f;heapq.heappush(q,(e,n))
        if b not in V:return None
        p=[b]
        while p[-1]!=a:p.append(V[p[-1]])
        return p[::-1]
    def weg(A,E,alt_,s,zu,stufen):
        """der Weg mit den wenigsten Treffern, höchstens ein Viertel länger als der kürzeste, nicht schwerer und nicht steiler als der alte. Ein Wandfeld ohne Route hat seinen Wert nur aus der Steilheit, es bekommt den des Abschnitts"""
        ma=[max(int(F[c][alt_].max()),int(s.get(c) or 0)) for c in('fels','eis')]+[int(F['steil'][alt_].max())];hart=max(int(s.get('fels') or 0),int(s.get('eis') or 0))>=3;best=None
        ok=lambda f:F['steil'][f]<=ma[2] and (not hart or F['art'][f]==2) and (F['art'][f]==2 and F['routen'][f]==0 or F['fels'][f]<=ma[0] and F['eis'][f]<=ma[1])
        kurz=suche(A,E,0.,ok,zu,1e18)
        if not kurz:return None
        gr=VIERTEL*le(kurz);best=kurz
        for lam in stufen:
            c=suche(A,E,lam,ok,zu,gr)
            if c and le(c)<=gr and tr(c)<tr(best)-1e-9:best=c
        return best
    def stuecke(r):
        """Stücke zwischen zwei Wegpunkten: (Anfang, Ende, Abschnitt, auf der Rippe)"""
        k=r['felder'];w=[];j=0
        for p in r['wegpunkte']:
            if p.get('zwischen'):continue
            i=j+int(np.linalg.norm(X[k[j:]]-[p['x'],p['y'],p['z']],axis=1).argmin());
            if np.hypot(X[k[i]][0]-p['x'],X[k[i]][1]-p['y'])>WEIT:continue
            if not w or i>w[-1][0]:w.append((i,p));j=i
        aus=[]
        for (a,p),(b,q) in zip(w,w[1:]):
            m=(a+b+1)//2;x=next((n for n,s in enumerate(r['abschnitte']) if s['felder_von']<=m<=s['felder_bis']),None)
            if x is None:continue
            s=r['abschnitte'][x];t=s['name'].split(', ',1)[-1] if s['name'].startswith('Von ') else s['name'];pe=any(a<=y<b for y in PE.spruenge(r))
            aus.append((a,b,p,q,x,bool(RIPPE.search(r['name']+' '+t)) and not RINNE.search(t+' '+str(s['baustein'])) and not s.get('abseilen') and not pe))
        return aus
    routen=[r for r in S.routen if r.get('felder') and r['id'] not in ohne and (not nur or nur in r['id'] or nur in r['name'])];punkt={};fertig_={};ort={(w['name'],w['z']):int(w['feld']) for w in json.load(open(d+'orte.json',encoding='utf8')) if w['art'] in('lager','markant')}
    for r in routen:      # 1. Lager mit geschätzter Lage
        for a,b,p,q,x,rip in stuecke(r):
            for i,w in ((a,p),(b,q)):
                f=r['felder'][i];s=(w['name'],w['z'])
                if not rip or s in punkt or max(F['gefahr_serac'][r['felder'][a:b+1]].max(),F['gefahr_stein'][r['felder'][a:b+1]].max())<2 or w.get('genau')!='geschätzt' or i in(0,len(r['felder'])-1) or not str(w['name']).startswith(('Lager','Biwak')):continue
                n=set(S.nb(f));
                for _ in range(4):n|={y for z in list(n) for y in S.nb(z)}
                of=ort.get(s,f);of=of if np.hypot(*(X[of]-X[f])[:2])<=WEIT else f;st_=max(F['steil'][f],F['steil'][of]);hz=max(HOCH,abs(X[f][2]-w['z']));n=[y for y in n if np.hypot(*(X[y]-X[f])[:2])<=WEIT and abs(X[y][2]-w['z'])<=hz and F['steil'][y]<=st_ and F['fels'][y]<=max(F['fels'][f],3) and F['eis'][y]<=max(F['eis'][f],3)]
                punkt[s]=[f]+[of]*(of!=f)+[y for y in sorted(n,key=lambda y:(round(g[y],3),ab(y,f))) if y not in(f,of) and g[y]<=g[f]][:5]      # bis zu fünf andere Plätze, gewählt wird unten nach den Wegen dorthin
    for r in sorted(routen,key=lambda r:r['id'].startswith(('MM_NEU','ATTEMPT'))):      # 2. die Stücke, bekannte Routen zuerst
        st=stuecke(r);k=list(r['felder']);sek=[-1]*len(k)
        for n,s in enumerate(r['abschnitte']):
            for q in range(s['felder_von'],s['felder_bis']+1):sek[q]=n
        blk=[]
        for q in st:
            if q[5]:
                if blk and blk[-1][-1][1]==q[0]:blk[-1].append(q)
                else:blk.append([q])
        for B in blk[::-1]:
            zu_=set(k[:B[0][0]])|set(k[B[-1][1]+1:]);kette=[[(0.,None,k[B[0][0]])]]
            for n,(a,b,p,q,x,_) in enumerate(B):      # die Plätze der Lager so, dass alle Wege zusammen am wenigsten treffen
                s=(q['name'],q['z']);L=[k[b]] if n==len(B)-1 or s not in punkt else punkt[s] if isinstance(punkt[s],list) else [punkt[s]];Z=[]
                if s in punkt and k[b] not in L and n==len(B)-1:L=[k[b]]
                for E in L:
                    c=[]
                    for m,(w,_,A) in enumerate(kette[-1]):
                        if A!=E and E not in zu_:v=weg(A,E,k[a:b+1],r['abschnitte'][x],zu_,(1.,32.,512.));c.append((w+(tr(v) if v else 1e9),m,E))
                    if c:Z.append(min(c))
                kette.append(Z or [(kette[-1][0][0]+1e9,0,k[b])])
            m=min(range(len(kette[-1])),key=lambda m:kette[-1][m][0])
            for n in range(len(B)-1,-1,-1):
                w,v,E=kette[n+1][m];s=(B[n][3]['name'],B[n][3]['z'])
                if n<len(B)-1 and isinstance(punkt.get(s),list):
                    if E!=punkt[s][0]:melde.append('%s: Feld %d statt %d, Treffer %.2f statt %.2f'%(s[0][:60],E,punkt[s][0],g[E],g[punkt[s][0]]))
                    punkt[s]=E
                m=v
            i,j=B[0][0],B[-1][1];ap=punkt.get;neu=[k[i]];nsek=[sek[i]];an=[];rest=set(k[:i])|set(k[j+1:])
            for n,(a,b,p,q,x,_) in enumerate(B):
                A=neu[-1];E=k[b] if n==len(B)-1 else ap((q['name'],q['z']),k[b])
                if isinstance(E,list):E=k[b]
                if E in rest or E in neu:E=k[b]
                alt_=k[a:b+1];zu=rest|set(neu[:-1]);best=weg(A,E,alt_,r['abschnitte'][x],zu,[0.]+[2.**y for y in range(-3,13)]) if E!=k[b] or A!=alt_[0] or max(F['gefahr_serac'][alt_].max(),F['gefahr_stein'][alt_].max())>=2 else None      # nur wo Eis oder Steine die zweite Stufe erreichen, alles andere bleibt, wie es ist
                sch=((p['name'],p['z']),(q['name'],q['z']),A,E);c=fertig_.get(sch)      # dasselbe Stück auf einer anderen Route am selben Sporn
                if c and not set(c[1:])&zu and (best is None or tr(c)<=tr(best)):best=c
                gleich=A==alt_[0] and E==alt_[-1] and not set(alt_)&zu
                if gleich and (best is None or tr(alt_)<=tr(best)*VIERTEL):best=alt_      # nur wenn es deutlich weniger trifft
                if best is None:an=None;break
                if sch not in fertig_ or tr(best)<tr(fertig_[sch]):fertig_[sch]=best
                neu+=best[1:];nsek+=sek[a+1:b+1] if best==alt_ else [x]*(len(best)-2)+[sek[b] if E==k[b] and sek[b]>=x else x]
                if E!=k[b]:an.append((q['name'],q['z'],E))
            if an is None or neu==k[i:j+1] or tr(neu)>=tr(k[i:j+1]):continue
            nsek[0]=sek[i];nsek[-1]=sek[j];vs=[]
            for y in range(1,len(nsek)):nsek[y]=max(nsek[y],nsek[y-1])
            for na,zz,f in an:
                lo,la=S.T.transform(S.K['ursprung'][0]+X[f][0],S.K['ursprung'][1]-X[f][1],direction='INVERSE');vs.append(dict(name=na,z=zz,x=round(X[f][0],1),y=round(X[f][1],1),lat=round(la,6),lon=round(lo,6)))
            v=k[i:j+1];ber.append(dict(id=r['id'],name=r['name'],von=int(X[v[0]][2]),bis=int(X[v[-1]][2]),laenge=(round(le(v)),round(le(neu))),eis=(round(float(F['serac'][v].sum()),3),round(float(F['serac'][neu].sum()),3)),stein=(round(float(F['stein'][v].sum()),2),round(float(F['stein'][neu].sum()),2))))
            KE.verlegen(S,r,dict(alt=v,felder=[int(f) for f in neu],abschnitte=nsek,verschoben=vs,stelle='Rippe',hinweis='Nachtrag 31.12.2026 (KARTEN-S 2): Die Linie läuft jetzt auf der Rippe statt in der Rinne daneben, Lage geschätzt.'),melde)
    if ber:
        KE.ausgleichen(S,vor);gg=np.zeros(S.n,bool)
        for c in('fels','eis','griffe','haken','baustein','art','routen'):gg|=F[c]!=F0[c]
        waende={int(w)-1 for w in np.unique(F['wand'][gg]) if w};S.sperren(waende,melde);Fe=[x for x in S.pruefe([],waende) if x not in alt]
        for b in ber:print('  %s | %d bis %d m | Länge %d statt %d m | Eis %.3f statt %.3f | Steine %.2f statt %.2f'%(b['name'][:50],b['von'],b['bis'],b['laenge'][1],b['laenge'][0],b['eis'][1],b['eis'][0],b['stein'][1],b['stein'][0]))
        for m in melde:print('   ',m[:200])
        if Fe:      # die Routen, an denen es liegt, bleiben, wie sie waren
            nr={int(q) for f in Fe for q in re.findall(r'\d+',str(f))};dr={r['id'] for r in S.routen if r['id'] in {b['id'] for b in ber} and (nr&set(r['felder']) or any(r['name'] in str(f) for f in Fe))}-ohne;print('Bleiben wie bisher',sorted(dr),str(Fe)[:300])
            return lauf(o,projekt,probe,nur,ohne|dr,J) if dr else 1
        if not probe:
            of=d+'orte.json';O=json.load(open(of,encoding='utf8'));n=0;alt_f=set()
            for w in O:
                f=punkt.get((w['name'],w['z'])) if w['art'] in('lager','markant') else None
                if f is None or isinstance(f,list) or f==w['feld']:continue
                a_=w['feld'];F['lager'][f]=max(F['lager'][f],F['lager'][a_]);F['h_lager'][f]=1;alt_f.add(a_);w.update(feld=int(f),x=round(float(X[f][0]),1),y=round(float(X[f][1]),1),hoehe_modell=round(float(X[f][2])));n+=1      # der Lagerplatz zieht mit um
            for a_ in alt_f-{w['feld'] for w in O}:F['lager'][a_]=min(F['lager'][a_],1)
            ix=os.path.join(os.path.abspath(projekt),'index.json');vorher={f:open(f,'rb').read() for f in(ix,d+'massiv.json') if os.path.exists(f)};S.schreibe(None)
            for f,b in vorher.items():open(f,'wb').write(b)
            if n:json.dump(O,open(of,'w',encoding='utf8'),ensure_ascii=False,indent=0)
    print('%s: %d Stücke auf %d Routen berichtigt'%(o,len(ber),len({b['id'] for b in ber})),flush=True);return 0
if __name__=='__main__':
    a=sys.argv[1:]
    if not a:raise SystemExit(__doc__)
    w=lambda n,s=None:a[a.index(n)+1] if n in a else s
    sys.exit(lauf(a[0],w('--projekt',os.path.join(H,'..','..','mountain-master-maps')),'--probe' in a,w('--nur')))
