"""Welche Routen das Spiel als Direttissima zählt (dieselbe Messung wie spiel/kern/Linien/Direttissima.cs, ohne Bohrhaken). KARTEN-S 3, Punkt 8.
    python3 verfahren/direttissima_liste.py [KARTE ...]     schreibt verfahren/DIRETTISSIMA.md (ohne Angabe alle Karten)"""
import sys,os,json,glob,math,re,collections,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
import packung as PK,linien_verlauf as LV
VM={i:v['art'] for d in LV.lesen().values() for i,v in d.items()};UB=lambda m:VM.get(m['id'])=='unbekannt'
KP=os.path.join(H,'..','..','mountain-master-maps');NAME=re.compile(r'direttissim|direkt|\bdirect|\bdirecta|\bdiretta',re.I)
def regeln():
    for f in glob.glob(os.path.join(H,'..','daten','*.json')):
        t=open(f,encoding='utf8').read()
        if '"abweichung_anteil"' in t:
            def such(d):
                if isinstance(d,dict):
                    if 'abweichung_anteil' in d:return d
                    for v in d.values():
                        e=such(v)
                        if e:return e
            return such(json.loads(t))
def am_grat(F,d):
    """je Feld: liegt es auf dem Grat oder gleich daneben"""
    N=PK.nachbarn(d);G=F['grat']>0;n=G.copy();np.logical_or.at(n,N['a'],G[N['b']]);np.logical_or.at(n,N['b'],G[N['a']]);return n
def miss(F,k,gi,R):
    kl=[f for f in k if F['art'][f]==2]
    if not kl:return None
    i=k.index(kl[0]);f=np.array(kl);w=F['wand'][f];w=w[w>0]
    a=F['richtung'][f].astype(float);a=a[a!=255]*np.pi/90;sx,sy=np.sin(a).sum(),-np.cos(a).sum();L=math.hypot(sx,sy);hoch=float(F['z'][gi]-F['z'][k[i]])
    if not len(w) or L<1e-9:return None
    c=collections.Counter(w.tolist());m=max(c.values());netz=min(x for x in c if c[x]==m)-1;t=np.array(k[i:]);d=np.abs((F['x'][t].astype(float)-F['x'][gi])*-sy+(F['y'][t].astype(float)-F['y'][gi])*sx)/L
    e=k[-1];oben=gi in k or math.hypot(float(F['x'][e])-float(F['x'][gi]),float(F['y'][e])-float(F['y'][gi]))<=R['gipfel_nah_m'] and F['z'][gi]-F['z'][e]<=R['gipfel_nah_tiefer_m'];gr=float(F['_am'][f].mean());return dict(am_grat=gr,sonst=bool(hoch>=R['wand_ab_m'] and oben and d.max()<=R['abweichung_anteil']*hoch),wand=netz,hoch=hoch,weit=float(d.max()),oben=bool(oben),anteil=float(d.max())/max(hoch,1),gerade=bool(hoch>=R['wand_ab_m'] and oben and d.max()<=R['abweichung_anteil']*hoch and gr<=.5))
def karte(k,R):
    d=os.path.join(KP,k)+'/';F=PK.felder(d);F['_am']=am_grat(F,d);O=json.load(open(d+'orte.json',encoding='utf8'));RT=json.load(open(d+'routen.json',encoding='utf8'));gi={}
    K=json.load(open(d+'massiv.json',encoding='utf8'));aus=[];G=[o['feld'] for o in O if o['art']=='gipfel' and 0<=o['feld']<len(F['z'])]
    if not G:return []
    for r in RT:
        if len(r.get('felder') or [])<2:continue
        e=r['felder'][-1];z=r['id'];in_=[g for g in G if g in r['felder']]      # der Gipfel, auf dem sie endet, sonst der nächste
        gi[z]=in_[-1] if in_ else min(G,key=lambda g:math.hypot(float(F['x'][g])-float(F['x'][e]),float(F['y'][g])-float(F['y'][e])))
        m=miss(F,r['felder'],gi[z],R)
        if m:m.update(id=r['id'],name=r['name'],jahr=r.get('jahr'),ziel=r['ziel'],karte=k,versuch=r.get('art')=='ATTEMPT',gipfel=next(o['name'] for o in O if o['feld']==gi[z] and o['art']=='gipfel'));aus.append(m)
    return aus
if __name__=='__main__':
    R=regeln();a=sys.argv[1:] or sorted(os.path.basename(x) for x in glob.glob(os.path.join(KP,'massiv_*')) if os.path.exists(x+'/felder.mmf'));A=[]
    for k in a:A+=karte(k,R)
    json.dump(A,open('/tmp/direttissima.json','w'),ensure_ascii=False);fast=[m for m in A if m['gerade'] and not m['versuch']];ge=[m for m in fast if not UB(m)];ub=[m for m in fast if UB(m)];gr=[m for m in A if m['sonst'] and not m['gerade'] and not m['versuch']]
    W=collections.OrderedDict()
    for m in ge:W.setdefault((m['karte'],m['gipfel'],m['wand']),[]).append(m)
    na=[m for m in A if NAME.search(m['name']) and not m['versuch']]
    if not sys.argv[1:]:
        with open(os.path.join(H,'DIRETTISSIMA.md'),'w',encoding='utf8') as f:
            f.write('# Welche Routen das Spiel als Direttissima zählt\n\nGeschrieben von `verfahren/direttissima_liste.py`, gemessen wie in `spiel/kern/Linien/Direttissima.cs`: Wand ab %g m, die Route endet am Gipfel, und sie weicht nirgends mehr als %g %% der Wandhöhe von der Senkrechten unter dem Gipfel ab. %d Routen an %d Wänden auf %d Karten.\n\nNicht dabei sind Routen, die vor allem am Grat laufen, und Routen, deren Verlauf niemand kennt. Beide stehen darunter.\n\n## Je Wand, die älteste zuerst\n\n| Karte | Berg | Routen (Jahr, größte Abweichung) |\n|---|---|---|\n'%(R['wand_ab_m'],R['abweichung_anteil']*100,len(ge),len(W),len({m['karte'] for m in ge})))
            for (k,g,_),l in W.items():f.write('| %s | %s | %s |\n'%(k[7:],g,', '.join('%s (%s, %d m)'%(m['name'],m['jahr'] or 'ohne Jahr',m['weit']) for m in sorted(l,key=lambda m:m['jahr'] or 9999))))
            f.write('\n## Gerade, aber am Grat\n\nMehr als die Hälfte der Kletterfelder liegt auf dem Grat oder gleich daneben. Das zählt nicht als Direttissima.\n\n| Karte | Berg | Route | Jahr | am Grat |\n|---|---|---|---|---|\n')
            for m in gr:f.write('| %s | %s | %s | %s | %d %% |\n'%(m['karte'][7:],m['gipfel'],m['name'],m['jahr'] or '',round(100*m['am_grat'])))
            f.write('\n## Gerade, aber Verlauf unbekannt\n\nDie Linie der Karte ist nur ein Platzhalter (`"verlauf":"unbekannt"` in der Karte). Solche Routen sperren keine Wand, klettern kann man sie.\n\n| Karte | Berg | Route | Jahr |\n|---|---|---|---|\n')
            for m in ub:f.write('| %s | %s | %s | %s |\n'%(m['karte'][7:],m['gipfel'],m['name'],m['jahr'] or ''))
            f.write('\n## Routen mit „Direttissima“ oder „Direct“ im Namen\n\n| Karte | Route | Jahr | Wandhöhe | Abweichung | zählt |\n|---|---|---|---|---|---|\n')
            for m in sorted(na,key=lambda m:(not m['gerade'],m['karte'],m['name'])):f.write('| %s | %s | %s | %d m | %d m (%d %%) | %s |\n'%(m['karte'][7:],m['name'],m['jahr'] or '',m['hoch'],m['weit'],round(m['anteil']*100),'nein, Verlauf unbekannt' if m['gerade'] and UB(m) else 'ja' if m['gerade'] else 'nein, '+('Wand zu niedrig' if m['hoch']<R['wand_ab_m'] else 'endet nicht am Gipfel' if not m['oben'] else 'läuft am Grat' if m['sonst'] else 'zu weit daneben')))
    print(R,len(A),'Routen',len(ge),'gelten',len(W),'Wände',len(na),'mit Namen, davon',sum(m['gerade'] and not UB(m) for m in na),'| am Grat',len(gr),'unbekannt',len(ub))
