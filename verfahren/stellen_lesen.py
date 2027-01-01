"""Berühmte Stellen (KARTEN-S, 31.12.2026). Quelle sind verfahren/stellen/beruehmt_*.txt, eine Zeile je Stelle:
    Berg|Route|Stelle|Höhe|s oder g|Art|Was sie ist|Was sie für die Route bedeutet|Suchwort[|setze={...}]
Berg, Route und Suchwort sind Suchmuster (Regex, * heißt jede Route), s heißt Lage sicher, g geschätzt. setze sagt, was auf dem Feld stimmen muss (stellen.py).
    python3 verfahren/stellen_lesen.py liste      schreibt verfahren/BERUEHMTE_STELLEN.md mit dem Stand jeder Stelle"""
import sys,os,re,json,glob
H=os.path.dirname(os.path.abspath(__file__));P=os.path.join(H,'..');KP=os.environ.get('MM_FERTIG',os.path.join(P,'..','mountain-master-maps'))
def lesen():
    o=[]
    for f in sorted(glob.glob(os.path.join(H,'stellen','beruehmt_*.txt'))):
        for nr,z in enumerate(open(f,encoding='utf8'),1):
            z=z.rstrip('\n')
            if not z.strip() or z[0]=='#':continue
            z,_,s=z.partition('|setze=');t=z.split('|',8)
            if len(t)<9:raise SystemExit('%s Zeile %d hat zu wenig Teile'%(f,nr))
            o.append(dict(berg=t[0],route=t[1],name=t[2],z=int(t[3]),sicher=t[4]=='s',art=t[5],was=t[6],folge=t[7],such=t[8],setze=json.loads(s) if s else {}))
    return o
def karten():
    """Ziel (Kennung des Bergs) zu Ordner der fertigen Karten, dazu der Name des Bergs aus der Recherche"""
    ziel={}
    for f in glob.glob(os.path.join(P,'recherche','massiv_*','OBJ*.json')):
        D=json.load(open(f,encoding='utf8'));ziel.setdefault(D['ziel'],D)
    return ziel
def berg(s,namen):
    """Kennung des Bergs, der zu einer Zeile passt: genau dieser Name zuerst, dann der kürzeste, der so beginnt. namen: Kennung zu Name"""
    m=[(not re.search('^(%s)$'%s['berg'],n),not re.search('^(%s)'%s['berg'],n),len(n),k) for k,n in namen.items() if re.search(s['berg'],n)];return min(m)[3] if m else None
def liste():
    S=lesen();Z=karten();NA={k:D['name'] for k,D in Z.items()};wo={}
    for f in glob.glob(os.path.join(KP,'massiv_*','routen.json')):
        for r in json.load(open(f,encoding='utf8')):wo.setdefault(r['ziel'],os.path.basename(os.path.dirname(f)))
    orte={};out=[];n={'fertig':0,'nur Name':0,'fehlt':0,'Berg fehlt':0}
    for s in S:
        m=berg(s,NA);stand='Berg fehlt';karte=None;name=s['berg']
        if m:
            k,D=m,Z[m];name=D['name'];karte=wo.get(k);w=re.compile(s['such'],re.I);stand='fehlt'
            RT=[r for r in D['routen'] if s['route']=='*' or re.search(s['route'],r['name'],re.I) or re.search(s['route'],r['id'],re.I)] or D['routen'];nah=lambda a,b:a-250<=s['z']<=b+250      # Name und Höhe müssen passen, sonst fände „Couloir“ jede Rinne am Berg
            if any(w.search(p['name']) and nah(p['z'],p['z']) for r in RT for p in r.get('wegpunkte',[])) or any(w.search(a['name']) and nah(min(a['von_z'],a['bis_z']),max(a['von_z'],a['bis_z'])) for r in RT for a in r.get('abschnitte',[])) or any(w.search(o['name']) and nah(o['z'],o['z']) for o in D.get('orte',[])):stand='nur Name'
            if karte:
                if karte not in orte:orte[karte]=json.load(open(os.path.join(KP,karte,'orte.json'),encoding='utf8'))
                if any(o.get('stelle') and (o['name']==s['name'] or o.get('stelle_name')==s['name'] or o['name'].startswith(s['name']+' (')) for o in orte[karte]):stand='fertig'
        n[stand]+=1;out.append(dict(s,berg_name=name,karte=karte,stand=stand))
    T=['# Berühmte Stellen','','Geschrieben von `verfahren/stellen_lesen.py liste` aus `verfahren/stellen/beruehmt_*.txt` (dort ändern, nicht hier). Höhen mit * sind geschätzt oder die genaue Lage ist unsicher.','',
       '**Stand:** *fertig* heißt, die Stelle ist auf der Karte mit Namen markiert und die Werte des Felds sind geprüft. *nur Name* heißt, sie kommt in den Routen als Punkt oder Abschnitt vor, ist aber nicht markiert. *fehlt* heißt, sie steht noch nirgends. *Berg fehlt* heißt, der Berg ist nicht im Spiel.','',
       '| Stand | Stellen |','|---|---|']+['| %s | %d |'%(k,v) for k,v in n.items()]+['| zusammen | %d |'%len(S),'','| Berg | Route | Stelle | heißt so seit | Höhe | Was sie ist | Was sie für die Route bedeutet | Stand |','|---|---|---|---|---|---|---|---|']
    sauber=lambda t:re.sub(r'\.(?=[a-z])','ü',t) if False else t
    ROUTE=json.load(open(os.path.join(H,'stellen','routennamen.json'),encoding='utf8'))
    from menschenstellen import lesen as menschen,karte_passt,rx
    ME,EE,_=menschen()
    def seit(s):
        for m in ME:
            if s['karte'] and karte_passt(m['karte'],s['karte']) and rx(m).search(s['name']):return '%d%s'%(m['ab'],'' if m['sicher'] else ' (unsicher)')+(', davor „%s“'%m['lage'] if m['lage'] else '')
        for e in EE:
            if e['ort']==s['name'] and s['karte'] and karte_passt(e['karte'],s['karte']):return str(e['ab'])
        return ''
    for s in out:T.append('| %s | %s | %s | %s | %d%s | %s. %s | %s | %s |'%(s['berg_name'],ROUTE.get(s['route'],s['route']),s['name'],seit(s),s['z'],'' if s['sicher'] else '*',s['art'],s['was'],s['folge'],s['stand']))
    open(os.path.join(H,'BERUEHMTE_STELLEN.md'),'w',encoding='utf8').write('\n'.join(T)+'\n');print(n);return out
if __name__=='__main__':
    for s in liste():
        if s['stand']=='Berg fehlt' or '--alle' in sys.argv:print(s['stand'],'|',s['berg'],'|',s['berg_name'],'|',s['name'],'|',s['karte'])
