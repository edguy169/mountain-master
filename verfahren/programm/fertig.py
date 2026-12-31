"""Abschluss einer Karte: python3 fertig.py KARTE [KARTENPROJEKT]      (Kartenprojekt sonst ../mountain-master-maps neben diesem Projekt)
Prüft noch einmal, schreibt offen.md und pruefung.txt in die Karte und legt sie samt Eintrag in index.json in das Kartenprojekt. Es ändert dort nur den eigenen Ordner und den eigenen Eintrag. Hochladen von Hand:
vorher git pull --rebase, danach nur den eigenen Ordner und index.json. Kommt dabei ein Konflikt in index.json, die fremde Fassung nehmen und fertig.py index KARTE noch einmal laufen lassen.
Eigene Sätze für offen.md stehen in der Konfig unter offen_punkte (Liste)."""
import sys,os,json,shutil,subprocess,glob,time,numpy as np
import laden,recherche
H=os.path.dirname(os.path.abspath(__file__));zahl=lambda v,n=0:format(v,',.%df'%n).replace(',','X').replace('.',',').replace('X','.')
def lauf(k,was):
    """Lief die Prüfung nach dem letzten Schreiben der Karte schon (karte.py), gilt ihr Protokoll, sonst läuft sie jetzt. Bei großen Karten spart das bis zu 20 Minuten"""
    f=laden.arbeit(k)+was+'.log';O=os.path.join(laden.MASSIVE,laden.konfig(k)['ordner'])+'/'
    if os.path.exists(f):
        t=open(f,encoding='utf8',errors='replace').read();neu=max(os.path.getmtime(q) for q in glob.glob(O+'**',recursive=True) if os.path.isfile(q) and os.path.basename(q) not in ('offen.md','pruefung.txt','widerspruch.txt'))
        if os.path.getmtime(f)>neu and {'pruefen':'FERTIG: ja','widerspruch':'WIDERSPRUCHSFREI: ja','selbst':'Selbsttest:'}[was] in t:return True,t
    r=subprocess.run([sys.executable,os.path.join(H,'pruefen_karte.py'),k,was],capture_output=True,text=True);return r.returncode==0,r.stdout
def offen(k,K,O,selbst):
    import packung as PK
    A=laden.arbeit(k);M=json.load(open(O+'massiv.json',encoding='utf8'));R=json.load(open(O+'routen.json',encoding='utf8'));fj=json.load(open(O+'felder.json'));b=PK.felder_roh(O);n=fj['n'];F={c['name']:np.frombuffer(b,'<'+c['typ'],n,c['von']) for c in fj['spalten']};L=[r for r in R if r['felder']];gl=F['gletscher']>0
    an=lambda q,m=None:' / '.join(zahl(100*v,1)+' %' for v in (np.bincount(F[q][m] if m is not None else F[q],minlength=4)[:4]/max(1,(m.sum() if m is not None else n))));lies=lambda f:json.load(open(A+f,encoding='utf8')) if os.path.exists(A+f) else None
    mb=sum(os.path.getsize(f) for f in glob.glob(O+'**',recursive=True) if os.path.isfile(f))/1e6;D=recherche.recherche(K);neu=len({p['name'] for d in D for r in d['routen'] for p in r['wegpunkte'] if p.get('_neu')});S=M.get('stueck') or {}
    T=['# Offen und geschätzt: Stück %s, %s'%(K.get('stueck'),K['name']),'','Stand %s. Beide Prüfungen sagen ja (`FERTIG: ja`, `WIDERSPRUCHSFREI: ja`). %s'%(time.strftime('%d.%m.%Y'),selbst),'','| Was | Wert |','|---|---|','| Fläche | %s km² |'%zahl(S.get('flaeche_km2',0),1),'| Felder | %s, davon %s im Gelände |'%(zahl(n),zahl(M['felder_gelaende'])),'| Routen | %d mit eigener Linie, dazu %d Verweise |'%(len(L),len(R)-len(L)),'| Nebengipfel | %s |'%S.get('nebengipfel',0),'| Datenmenge | %s MB |'%zahl(mb,1),
       '','## Routen je Berg','','| Berg | Routen |','|---|---|']
    for d in D:
        c=sum(r['ziel']==d['ziel'] for r in L)
        if c:T.append('| %s | %d |'%(d['name'],c))
    T+=['','## Gefahren, Anteil der Felder mit Stufe 0 / 1 / 2 / 3','','| | |','|---|---|']+['| %s | %s |'%(a,an(q)) for a,q in (('Lawinen','gefahr_law'),('Steinschlag','gefahr_stein'),('Eisschlag','gefahr_serac')) if q in F]+(['| Spalten auf Gletscher | %s |'%an('spalten',gl)] if gl.any() else [])+['','## Geschätzt oder vereinfacht','']
    h=lies('hoehen_bericht.json')
    if h:T.append('- **Höhen.** '+', '.join('%s %s %%'%(q['name'],zahl(q.get('anteil_prozent',0))) for q in h if q.get('anteil_prozent',0)>0)+'.')
    if K.get('zu_pruefen'):T.append('- **Nur geschätzt:** '+', '.join(K['zu_pruefen'])+'.')
    g=[q for q in K['gipfel'] if q.get('lage')]
    if g:T.append('- **Gipfel gerückt.** '+' '.join('%s (%s).'%(q['name'],q['lage']) for q in g))
    if K.get('gipfel_dazu'):T.append('- **Nebengipfel angehoben**, weil sie in den Höhen fehlten: '+', '.join('%s %d m'%(q['name'],q['z']) for q in K['gipfel_dazu'])+'.')
    if K.get('tuerme'):T.append('- **Türme nachgeformt**, weil sie in den Höhen fehlen: '+', '.join('%s %d m'%(q['name'],q['z']) for q in K['tuerme'])+'. Umriss und Wände sind geschätzt.')
    if not neu and os.path.exists(os.path.join(laden.V,'konfig','lage_%s.json'%k)):T.append('- **Wegpunkte.** Die Linien sind von Hand auf Wege der Landkarte und das Gelände gelegt (konfig/lage_%s.json). Die Recherche selbst ist unverändert.'%k)
    else:T.append('- **Wegpunkte.** %d Punkte der Recherche sind am Gelände neu gesetzt, sie lagen geschätzt daneben. Die Recherche selbst ist unverändert.'%neu)
    if K.get('lawine_faktor'):T.append('- **Lawinen.** Die Anzeige zählt mit dem Faktor %s. %s'%(str(K['lawine_faktor']).replace('.',','),K.get('lawine_faktor_grund','')))
    B=lies('routen_bericht.json') or {}
    if B.get('verschoben'):T.append('- **Eigene Linie daneben**, weil sie im Modell auf einer anderen Route lag: '+', '.join(q[1] for q in B['verschoben'])+'.')
    if B.get('raus'):T.append('- **Ohne eigene Linie:** '+', '.join('%s (%s)'%(q[1],q[3]) for q in B['raus'])+'.')
    J=lies('lagepruefung.json')
    for e in J or []:
        q=[x['route'] for x in e['routen'] if x['urteil']=='FALSCH']+['%s (%d m)'%(x['ort'],x['daneben']) for x in e['orte'] if x['urteil']=='FALSCH']
        if q:T.append('- **Bergseite oder Platz noch falsch:** '+', '.join(q)+'.')
    T+=[t if t.startswith(('-','#','|')) or not t else '- '+t for t in list(K.get('offen_punkte',[]))+list(K.get('offen_text',[]))];open(O+'offen.md','w',encoding='utf8').write('\n'.join(T)+'\n')
def index(K,Z):
    import stueck
    M=laden.MASSIVE;e=dict(next(x for x in json.load(open(os.path.join(M,'index.json'),encoding='utf8')) if x['ordner']==K['ordner']),nr=K.get('nummer',K['nr']));stueck.index_eintragen(Z,e);print('Eintrag',e)
def fertig(karte,Z):
    k=laden.schluessel(karte);K=laden.konfig(k)
    if laden.probe():raise SystemExit('Eine Probe wird nicht veröffentlicht')
    O=os.path.join(laden.MASSIVE,K['ordner'])+'/';a,P=lauf(k,'pruefen');b,W=lauf(k,'widerspruch')
    if not(a and b and 'FERTIG: ja' in P and 'WIDERSPRUCHSFREI: ja' in W):print(P[-1500:],W[-2500:]);raise SystemExit('Die Prüfung sagt nein, nichts kopiert')
    subprocess.run([sys.executable,os.path.join(H,'lagepruefung.py'),k,'--json',laden.arbeit(k)+'lagepruefung.json'],capture_output=True);s=lauf(k,'selbst')[1].strip().splitlines();offen(k,K,O,next((x for x in s if x.startswith('Selbsttest')),''));open(O+'pruefung.txt','w',encoding='utf8').write(P)
    gross=[f for f in glob.glob(O+'**',recursive=True) if os.path.isfile(f) and os.path.getsize(f)>50e6]
    if gross:raise SystemExit('Dateien über 50 MB: %s'%gross)
    z=os.path.join(Z,K['ordner']);shutil.rmtree(z,ignore_errors=True);shutil.copytree(O,z)
    if K.get('nummer') not in (None,K['nr']):M=json.load(open(z+'/massiv.json',encoding='utf8'));M['nr']=K['nummer'];json.dump(M,open(z+'/massiv.json','w',encoding='utf8'),ensure_ascii=False)
    index(K,Z);print('Fertig:',K['ordner'],'liegt im Kartenprojekt')
if __name__=='__main__':
    a=sys.argv[1:]
    if not a:raise SystemExit(__doc__)
    if a[0]=='index':index(laden.konfig(a[1]),os.path.abspath(a[2] if len(a)>2 else laden.FERTIG))
    else:fertig(a[0],os.path.abspath(a[1] if len(a)>1 else laden.FERTIG))
