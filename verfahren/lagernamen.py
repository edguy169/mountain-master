"""Lagerplätze heißen nach dem Ort, nicht nach Nummer, Nation und Jahr (KARTEN-S 6, 31.12.2026). Schreibt in orte.json, baut nichts neu, Nummern und Lage der Orte bleiben.
    python3 verfahren/lagernamen.py [KARTE ...] [--projekt DIR] [--probe] [--liste DATEI]      ohne Karte alle
Je Lagerplatz (art lager): name, name_en, lage ("unter dem House-Kamin", die Wendung hinter "Lager 2"), lage_en und geschichte (die alten Namen, also wer wann dort war, getrennt mit |, wird nirgends gezeigt).
1. Steht der Platz in lagernamen/von_hand.txt, gilt der Name dort.
2. Sonst die Beschreibung aus dem alten Namen ohne Nummer, Nation, Jahr, Höhe und Klammer.
3. Bleibt nichts übrig: Gelände der Karte an der Stelle und Grat oder Wand der Route, zu der er gehört. Ohne Route: unterhalb des nächsten höheren Gipfels.
Gleiche Namen auf einer Karte bekommen die Höhe dazu, auf 50 m gerundet, reicht das nicht, genau. Englisch und Wendung macht lagersprache.py, geprüft wird mit ortsnamen_pruefen.py."""
import sys,os,re,json,glob,math,collections
import numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
import packung,karten_angaben,lagersprache as S
HAND=os.path.join(H,'lagernamen','von_hand.txt')
JAHR=r'(?:1[89]\d\d|20[0-4]\d)'
NATION=r'(?:Tschechen|Tschechoslowaken|Italiener|Niederländer|Holländer|Amerikaner|Briten|Britischen?(?: Südwandexpedition)?|Sowjets|Russen|Österreicher|Japaner(?:innen)?|Chinesen|Australier|Jugoslawen|Polen|Kanadier|Neuseeländer|Franzosen|Spanier|Slowenen|Slowaken|Koreaner(?:innen)?|Ukrainer|Schweizer|Deutschen?|Inder|Argentinier|Chilenen|Mexikaner|Norweger|Schweden|Dänen|Ungarn|Rumänen|Bulgaren|Schotten|Iren|Belgier|Katalanen|Basken|Iraner|Erstbesteiger|CAAI|Moskau|[A-Z][a-z]+-Gruppe|Harvard-Route|Grand Voyage)'
LEITER=r'^(?:Borissjonok|Kustowski|Nepomnjaschtschi|Troschtschinenko|Petrow|Tschotschia|Dangadse|Seliwanow|Olcha|Kawunenko|Arkin|Penjajew|ZSKA|Juschin|Lebedew|Kondakow|Saidler|Staroselz|Studenin|Chazkewitsch|1934|Lager 1957): '
KOPF=re.compile(r'^((?:(?:Vorgeschobenes|Hohes|Oberes|Unteres|Erstes|Zweites|Drittes|Viertes|Fünftes|Letztes|letztes|Höchstes|Oberstes|oberstes|oberes|Offenes|Gutes) )?(?:Lager und Biwak|Biwak und Depot|Lager|Biwak|Hochlager|Basislager|Hauptbasislager|Hochbasislager|Zwischenlager|Hochbiwak|Sturmlager|Zelt|Zeltlager|Wandlager|Wandbiwak|Schneehöhle|Zweite Schneehöhle|Gletscherlager|Gratlager|Depotlager|Depot|Biwaklager|Grotte|Erstes Gletscherbiwak|Windschutzlager|Anmarschlager|Beobachterlager|Ausgangslager))(?: (?:\d[\d,]*|[IVX]+a?)(?![\w.]))?(?=$|[ ,])[ ,]*')
FORM=re.compile(r'\b((?:Nord|Süd|Ost|West|Zentral|Mittel)(?:nord|süd|ost|west)*(?:grat|wand|pfeiler|sporn|flanke|rippe|couloir|kante))(?:e?s)?\b')
def rest(n):
    s=re.sub(LEITER,'',n);s=re.sub(r'\([^)]*\)|„[^“]*“','',s);s=re.sub(r',? ?\bvom \d+\. \w+ \d{4}','',s)
    s=re.sub(r'(?<!an )\b(?:der|von) (?:West|Ost)wand '+JAHR,'',s)
    s=re.sub(r'(?:\b(?:der|den) )?\b'+NATION+r'\b(?: '+JAHR+r'(?:(?:/| und )'+JAHR+')?)?','',s)
    s=re.sub(r'\b(?:Messner|Česens|von Simpson|von Steck|von Kurtyka|britische Expedition)\b','',s)
    s=re.sub(r'\b(?:von |vom )?'+JAHR+r'(?:(?:/| und )'+JAHR+r')?\b','',s)
    s=re.sub(r'\b(?:auf |bei |von |um |rund |etwa |nach |über )*\d[\d.  ]*(?: bis \d[\d. ]*)? ?(?:m\b|Fuß|ft|Meter)(?: Höhe)?','',s)
    s=re.sub(r' ?, am \d+\. [A-Z]\w+.*$','',s);s=re.sub(r'\b(Imja|Barun|Branscomb|Sanu|Shuangqiao|Kedar|Vasudhara) (Gletschers?|Tals?)\b',r'\1-\2',s)
    return re.sub(r'\s+',' ',s).strip(' ,;:')
def boden(F,V,f):
    if f<0:return '',0
    return V['boden'][F['boden'][f]] if F['boden'][f]<len(V['boden']) else '',int(F['steil'][f])
def platz(b,s):
    n={'Firn':('Firnfläche','Firnabsatz'),'Eis':('Eisfläche','Eisabsatz'),'Fels':('Felsterrasse','Felsabsatz'),'Geröll':('Geröllfläche','Geröllabsatz'),'Weg':('Geröllfläche','Geröllabsatz'),'Moräne':('Moränenfläche','Moränenabsatz'),'Wiese':('Wiese','Wiese'),'Wald':('Waldplatz','Waldplatz')}.get(b,('Platz','Platz'))
    return n[0 if s<(20 if b=='Fels' else 15) else 1]
def an(form,b,s,basis=False):
    """in der Nordwand, am Westgrat, davor unter der Nordwand, am Fuß des Westgrats"""
    w=re.search('(wand|flanke)$',form);f=re.search('(rippe|kante)$',form)
    if basis or b in('Geröll','Weg','Moräne','Wiese','Wald','Wasser') or b in('Firn','Eis') and s<10 and w:return ('unter der ' if w else 'am Fuß der ' if f else 'am Fuß des ')+form+('' if w or f else 's')
    return ('in der ' if w else 'an der ' if f else 'im ' if form.endswith('couloir') else 'am ')+form
def form_von(routen,o,alt):
    L=[]
    for r in routen:
        t=3 if any(w.get('name')==alt for w in r.get('wegpunkte') or []) else 2 if o['feld'] in (r.get('felder') or []) else 0
        m=FORM.search(r['name'] or '')
        if t and m:L.append((-t,m.group(1)))
    return min(L,key=lambda x:x[0])[1] if L else None
def name_bauen(o,alt,F,V,routen):
    """(Name, woher)"""
    b,s=boden(F,V,o['feld']);r=rest(alt);m=KOPF.match(r);k=m.group(1) if m else None;t=r[m.end():].strip(' ,;:') if m else r;t=re.sub(r'(?<!Punkts )\b\d{4}\b','',t);t=re.sub(r'\s+',' ',t).strip(' ,;:')
    t='' if t in('auf','um','an','in') else t;t='Am '+t if t.startswith('Fuß ') else t;t=re.sub(r'\b(an|An) der (\w*wand)\b',lambda m:('in' if m.group(1)=='an' else 'In')+' der '+m.group(2) if FORM.fullmatch(m.group(2)) else m.group(0),t)
    if t and FORM.fullmatch(t) and not(k and 'asislager' in k):return platz(b,s)+' '+an(t,b,s),'alt und Gelände'
    if re.fullmatch(r'(?:Nord|Süd|Ost|West)(?:ost|west)?seite',t) and not(k and 'asislager' in k):return 'Auf der '+t,'alt'
    basis=bool(k and 'asislager' in k);kopf='Vorgeschobenes Basislager ' if basis and k.startswith('Vor') else 'Basislager ' if basis else ''
    if t and basis:
        if not S.VORAN.match(t):
            if re.search(r'(Gletscher|gletscher)$',t) and ' ' not in t:t='am '+t
            elif re.search(r'(-Tal| Tal)$',t):t='im '+t
            elif re.fullmatch(r'(?:der )?(?:(?:Nord|Süd|Ost|West)\w*seite|[A-Z][\w-]*-Seite)',t):t='auf der '+t.replace('der ','')
        return kopf+t,'alt'
    if t and S.VORAN.match(t):
        q=re.fullmatch(r'(?:oben |unten )?(am|auf dem|an der|in der|im) (?:oberen |unteren )?(\w+)',t)
        if q and FORM.fullmatch(q.group(2)) and len(q.group(2))>4:
            x=re.sub('^(oben |unten )?auf dem ','\\1am ',t);return platz(b,s)+' '+(x if not re.match('^(oben|unten)',x) else re.sub('^(oben|unten) am ','am '+{'oben':'oberen ','unten':'unteren '}[x.split()[0]],x)),'alt und Gelände'
        return S.gross(t),'alt'
    if t:return t,'Eigenname'
    f=form_von(routen,o,alt)
    if basis:return kopf+(an(f,b,s,True) if f else '???'),'Route'
    if f:return platz(b,s)+' '+an(f,b,s),'Gelände'
    return '???','offen'
def am_eis(F,V,o,m=120):
    """liegt im Umkreis Eis oder Firn? Sonst steht man am Gletscher und nicht darauf"""
    e=[i for i,b in enumerate(V['boden']) if b in('Firn','Eis')];d=(F['x']-o['x'])**2+(F['y']-o['y'])**2<m*m
    return bool(np.isin(F['boden'][d],e).any())
def gletscher(n,eis):
    if eis or not re.search('[Gg]letscher',n):return n
    return re.sub(r'(^|Basislager )(auf|Auf) dem (?=(?:[a-zäöü]+ )*[A-ZÄÖÜ][\w-]*[Gg]letscher)',lambda m:m.group(1)+('am ' if m.group(2)=='auf' else 'Am '),n)
def hand():
    D=collections.defaultdict(dict);k=None
    if os.path.exists(HAND):
        for z in open(HAND,encoding='utf8'):
            z=z.rstrip('\n')
            if not z or z[0]=='#':continue
            if z.startswith('massiv_'):k=z;continue
            a=z.split(' => ');h,alt=a[0].split(' ',1);D[k].setdefault((alt,int(h)),[]).append([x.strip() for x in a[1].split('|')])      # zwei gleiche Plätze: der Reihe nach
    return D
def m50(z):return int(round(z/50.)*50)
def zahl(z):return f'{int(round(z)):,}'.replace(',','.')
def eindeutig(L,andere):
    """L: Liste [Name, Höhe], andere: Namen der übrigen Orte. Gleiche bekommen die Höhe"""
    aus=[a[0] for a in L];G=collections.defaultdict(list)
    for i,(n,z) in enumerate(L):G[n].append(i)
    for n,I in G.items():
        if len(I)<2 and n not in andere:continue
        R=[m50(L[i][1]) for i in I]
        for i,r in zip(I,R):aus[i]='%s, %s m'%(n,zahl(r if R.count(r)==1 else L[i][1]))
    return aus
def lauf(k,projekt,probe=False,HD=None):
    d=os.path.join(projekt,k);p=os.path.join(d,'orte.json');text=open(p,encoding='utf8').read();A,O=json.loads(text),json.loads(text);I=[i for i,o in enumerate(O) if o['art']=='lager']
    if not I:
        for o in O:
            if o['art']=='verweis':o['name']=O[o['verweis']]['name']
        if O!=A and not probe:karten_angaben.schreib(p,(A,O),text)
        return []
    F=packung.felder(d);V=json.load(open(os.path.join(d,'felder.json'),encoding='utf8'))['verzeichnis'];R=json.load(open(os.path.join(d,'routen.json'),encoding='utf8'));HD=(HD if HD is not None else hand()).get(k,{});L=[];W=[];E={}
    for i in I:
        o=O[i];alt=(o.get('geschichte') or o['name']).split(' | ')[0];h=HD.get((alt,int(round(o['z']))));q=(alt,int(round(o['z'])));h=h[min(E.get(q,0),len(h)-1)] if h else None;E[q]=E.get(q,0)+1
        if h is None and not o.get('geschichte') and o.get('name_en'):h=[o['name'],o['name_en'],o['lage'],o['lage_en']]      # schon benannt, der Name war von Anfang an gut
        if h:n,w=h[0],'von Hand'
        else:n,w=name_bauen(o,alt,F,V,R)
        eis=am_eis(F,V,o) if re.search('[Gg]letscher',n) else True;n=gletscher(n,eis);E[i]=eis
        if '???' in n:      # keine Route und kein Wort übrig: unter dem nächsten höheren Gipfel
            g=[(math.hypot(q['x']-o['x'],q['y']-o['y']),q['name']) for q in O if q['art']=='gipfel' and q['z']>o['z']+100 and not q['name'].startswith('Punkt ')]
            if g:b_=boden(F,V,o['feld']);n=(n.replace('???','') if 'asislager' in n else platz(*b_)+' ')+'unterhalb von '+re.sub(r' \([^)]*\)','',min(g)[1]);w='Gipfel'
        L.append([n,o['z']]);W.append((w,alt,h))
    N=eindeutig(L,{o['name'] for o in O if o['art'] not in('lager','verweis')});aus=[]
    for i,n,(w,alt,h) in zip(I,N,W):
        o=O[i];en,wd,we=S.beides(n)
        if not E[i]:en,we=(re.sub(r'\b([Oo])n (?=the (?:(?!of )[\w-]+ )*?[Gg]lacier)',lambda m:'By ' if m.group(1)=='O' else 'by ',x,count=1) for x in(en,we))
        if h and len(h)>1:
            z=re.search(r', ([\d.]+) m$',n) if n!=h[0] else None;q=z.group(1) if z else ''
            en=h[1]+(', '+q.replace('.',',')+' m' if z else '') if h[1] else en
            if len(h)>2:wd=h[2]+(' auf '+q+' m' if z else '');we=h[3]+(' at '+q.replace('.',',')+' m' if z else '')
        o['name']=n;o['name_en']=en;o['lage']=wd;o['lage_en']=we
        g=[] if n==alt else [alt];g+=[x for x in (o.get('geschichte') or '').split(' | ')[1:]+(o.pop('auch',None) or []) if x not in g]
        if g:o['geschichte']=' | '.join(g if g[0]==alt else [alt]+g)
        elif 'geschichte' in o:del o['geschichte']
        aus.append(dict(k=k,nr=i,z=o['z'],alt=alt,n=n,en=en,wd=wd,we=we,w=w,b=boden(F,V,o['feld'])))
    for o in O:
        if o['art']=='verweis':o['name']=O[o['verweis']]['name']
    if O!=A and not probe:karten_angaben.schreib(p,(A,O),text)
    return aus
if __name__=='__main__':
    a=sys.argv[1:];P=a[a.index('--projekt')+1] if '--projekt' in a else os.path.join(H,'..','..','mountain-master-maps');K=[os.path.basename(x.rstrip('/')) for x in a if os.path.basename(x.rstrip('/')).startswith('massiv_')] or sorted(os.path.basename(x) for x in glob.glob(os.path.join(P,'massiv_*')) if os.path.exists(x+'/routen.json'))
    HD=hand();E=[]
    for k in K:E+=lauf(k,P,'--probe' in a,HD)
    if '--liste' in a:json.dump(E,open(a[a.index('--liste')+1],'w',encoding='utf8'),ensure_ascii=False)
    print(len(E),'Lagerplätze,',dict(collections.Counter(e['w'] for e in E)))
    for e in E:
        if '???' in e['n']:print('  OFFEN',e['k'],e['nr'],round(e['z']),e['alt'],'>',e['n'])
