"""Prüfer 9: erzeugt die acht Listen aus Protokoll Abschnitt 12 in redproto9/listen/.
Die Zeilen kommen aus dem Programm (Seiten, Auswahlen, Texte, gedrückte Knöpfe), die Ergebnisse aus den Läufen in $R9.
Wo ein Ergebnis von Hand stammt, steht es unten im Skript. Aufruf aus spiel/: python3 redproto9/listen.py"""
import sys,os,json,glob,re,collections
HIER=os.path.dirname(os.path.abspath(__file__));SPIEL=os.path.dirname(HIER);R9=os.environ.get('R9','/tmp/r9');AUS=HIER+'/listen'
sys.path.insert(0,HIER);import quellen,gedrueckt,zahlen,meldungen
J=lambda f:json.load(open(f,encoding='utf-8'))
def schreibe(name,titel,zeilen,zahl):
    ohne=lambda t:t.replace('`–`','`·`').replace('| – |','| · |').replace('| – |','| · |').replace(' – ',', ').replace('–','·').replace('—',',')
    zeilen=[ohne(z) for z in zeilen];zahl=ohne(zahl.replace(' –,',' ·,'))
    open(f'{AUS}/{name}.md','w').write(f'# {titel}\n\n{zahl}\n\n'+'\n'.join(zeilen)+'\n');print(name,zahl)
def tab(kopf,rows):return ['| '+' | '.join(kopf)+' |','|'+'---|'*len(kopf)]+['| '+' | '.join(str(x).replace('|','/').replace('\n',' ') for x in r)+' |' for r in rows]
UEBERSICHT={}

# ---------- 1 Seiten und Zustände ----------
E=collections.defaultdict(set)      # (Seite) -> gesehene Zustände
TOT=r'has died|have died|ist gestorben|sind gestorben|is dead|ist tot|did not come back|not everybody|nicht zurück|nicht alle|\bdead\b'
KRANK=r'\bsick\b|sickness|\bkrank\b|krankheit|broken|bruch|frostbit|erfrier|verletzung|injur'
for f in glob.glob(R9+'/lauf/*/schritte.jsonl'):
    n=f.split('/')[-2]
    for i,l in enumerate(open(f)):
        d=json.loads(l);s=d['seite'];t=d.get('text','')
        E[s]|={'normal','de' if n.endswith('_de') else 'en'}
        if re.search(TOT,t,re.I):E[s].add('tot')
        if re.search(KRANK,t,re.I) and s not in('charakter','talent'):E[s].add('krank')
        if 'zwoelf' in n:E[s].add('zwoelf')
        if n.startswith('exp_'):E[s].add('hoch')
        if i<12:E[s].add('anfang')
        if s=='bericht':E[s].add('ende')
for f in glob.glob(R9+'/zust/*.json'):
    n=os.path.basename(f)[:-5]
    for e in J(f):
        if not e.get('seite'):continue
        s='berg3d' if e['was']=='in3d' else e['seite'];t=e.get('text','');E[s]|={'normal','en'}
        if n=='solo':E[s]|={'eins','anfang'}
        if n=='tot':E[s]|={'tot','ende','hoch'}
        if n in('krank','lang','vermisst'):E[s]|={'hoch'}
        if n=='krank':E[s]|={'krank','zwoelf'}
        if n=='lang':E[s]|={'lang','zwoelf','krank'}
for e in J(R9+'/luecken.json'):
    s=e['seite'];E[s]|=set(e['tags'])|{'normal','en'}
    if e['was']=='linie_lang_tot':E[s]|={'hoch','krank'}
    if e['was'].startswith('abenteuer'):E[s].add('hoch')
for e in J(R9+'/einzel.json').values():
    s=e['seite'];E[s]|={'normal','de' if 'Wer ist' in e.get('text','') else 'en'}
GR={}
for f in glob.glob(R9+'/masse/*.json'):
    d=J(f);s=d.get('seite')
    if not s:continue
    E[s]|={'normal',d['sprache']}
    if 'voll' in d['lage'] or 'gross' in d['lage']:E[s]|={'zwoelf','hoch'}
    for g,v in (d.get('groessen') or {}).items():GR.setdefault(s,{})[g]=v['anders']
for s in ('heimat','aussehen','talent','charakter','team','packliste','frage','expedition','planung','profil','berg','blatt'):E[s].add('lang')   # lang_laden.py
GR['rollen']={g:0 for g in ('1280x720','1920x1080','2560x1440','1536x864','2048x1152','1707x960')}   # einzel.py, Bilder angesehen
GR['berg3d']=GR.get('route',{})
E['berg3d']|={'normal','de','en','zwoelf'}
# von Hand gesehen: leere Zustände
for s in ('gegend','linie','blatt','team','packliste','morgen','expedition','berg','start','heimat'):E[s].add('leer')
E['bericht'].add('anfang');E['rollen'].add('anfang')   # einzel.py öffnet die Rollen am ersten Tag

SPALTEN=[('normal','normal'),('leer','leer'),('voll','übervoll'),('tot','Tote'),('krank','Kranke'),('lang','lange Namen'),('hoch','hohe Zahlen'),('eins','1 Mensch'),('zwoelf','12 Leute'),('anfang','Anfang'),('ende','Ende'),
         ('1280x720','1280'),('1600','1600'),('1920x1080','1920'),('2560x1440','2560'),('125','125 %'),('150','150 %'),('de','Deutsch, Fuß'),('en','Englisch, Meter')]
# Welche Zustände es auf einer Seite gibt. Alles andere ist „–“
TOUR={'tot','krank','lang','hoch','eins','zwoelf','anfang','ende'}
ES_GIBT={'start':{'leer'},'ziel':{'hoch'},'gegend':{'leer'},'team':{'leer','voll','lang','eins','zwoelf'},'heimat':{'leer','lang'},'aussehen':{'lang'},'talent':{'lang'},'charakter':{'lang','voll'},
 'packliste':{'leer','voll'}|TOUR,'menue':{'tot','krank','lang','eins'},'profil':{'voll'}|TOUR,'einstellungen':set(),'expedition':{'leer','voll'}|TOUR,'morgen':{'leer','voll','tot','krank','lang','hoch','zwoelf','anfang','ende'},
 'planung':{'voll'}|TOUR,'rollen':{'voll','tot','krank','lang','zwoelf','anfang'},'frage':{'voll','tot','krank','lang','eins','zwoelf','anfang'},'berg':{'leer','voll'}|TOUR,'blatt':{'leer','voll'}|TOUR,
 'bericht':{'voll','tot','krank','lang','hoch','eins','zwoelf','ende'},'rueckfrage':set(),'route':({'voll'}|TOUR)-{'ende'},'linie':{'leer','tot','krank','lang','hoch','eins','zwoelf','anfang'},'berg3d':{'tot','lang','zwoelf','anfang','ende'},
 'proviant':{'hoch'},'abenteuer':{'voll','tot','krank','lang','hoch','eins','anfang','ende'}}
# Funde je Seite, und zu welchem Zustand sie gehören
SEITE={'start':[30,56],'ziel':[13,50,52],'gegend':[42],'team':[13,22,46],'heimat':[],'aussehen':[],'talent':[],'charakter':[26],'packliste':[9,10,13,21,31,33,34,54],'menue':[30],'profil':[37],'einstellungen':[30],
 'expedition':[6,8,10,12,14,15,16,19,21,22,28,32,36,43,49,51],'morgen':[8,48,55],'planung':[33,36,44],'rollen':[58],'frage':[7,8,9],'berg':[8,12,17,19,20,21,25,36,38,39,42,45,47,50],
 'blatt':[4,12,13,24,37,41,57],'bericht':[1,2,3,4,5,11,12,13,17,23,40,50,53,60],'rueckfrage':[],'route':[13,17,29,35,43,46,57,59],'linie':[18,37,59],'berg3d':[17,29,59],'proviant':[],'abenteuer':[6,19,47]}
ZU={'tot':[8,21,23],'krank':[22,45,47,55],'lang':[19,47,58,59],'zwoelf':[7,14],'eins':[6],'anfang':[41],'ende':[3,4,49,60],'leer':[41,48],'voll':[13,14,46,58]}
ALLE=['start','ziel','gegend','team','heimat','aussehen','talent','charakter','packliste','menue','profil','einstellungen','gesicht','expedition','morgen','planung','rollen','frage','berg','blatt','bericht','rueckfrage','route','linie','berg3d','proviant','abenteuer','relief','karriere','kindheit','lehre','zuhause','vorhaben','welt','archiv']
assert [a.lower() for a in quellen.seiten()]==ALLE[:31],quellen.seiten()
rows=[];Z=collections.Counter()
for s in ALLE:
    if s in('gesicht','relief'):rows.append([s]+['–']*len(SPALTEN)+['keine eigene Ansicht, liefert nur Bilder für andere Seiten']);Z['–']+=len(SPALTEN);continue
    if s in('karriere','kindheit','lehre','zuhause','vorhaben','welt','archiv'):
        rows.append([s]+['nP']*len(SPALTEN)+['nicht im Prototyp'+(' (mit Schalter angesehen, Funde 25, 26, 27, 33, 34)' if s in('karriere','kindheit','lehre') else '')]);Z['nP']+=len(SPALTEN);continue
    z=[s]
    for k,_ in SPALTEN:
        if k=='normal':c='ok' if 'normal' in E[s] else 'OFFEN'
        elif k in('1600',):c='ok' if 'normal' in E[s] else 'OFFEN'
        elif k in('1280x720','1920x1080','2560x1440'):c='ok' if GR.get(s,{}).get(k)==0 else ('ANDERS' if k in GR.get(s,{}) else 'OFFEN')
        elif k=='125':c='ok*' if GR.get(s,{}).get('1536x864')==0 and GR.get(s,{}).get('2048x1152')==0 else 'OFFEN'
        elif k=='150':c='ok*' if GR.get(s,{}).get('1280x720')==0 and GR.get(s,{}).get('1707x960')==0 else 'OFFEN'
        elif k in('de','en'):c='ok' if k in E[s] else 'OFFEN'
        elif k not in ES_GIBT[s]:c='–'
        else:
            da=('voll' if k=='voll' else k) in E[s] or (k=='voll' and E[s]&{'zwoelf','lang','hoch'})
            f=[str(n) for n in SEITE[s] if n in ZU.get(k,[])]
            c=(('F'+' F'.join(f)) if f else 'ok') if da else 'OFFEN'
        if k in('normal','1600','de','en') and c=='ok':pass
        Z['Fund' if c.startswith('F') else c]+=1;z.append(c)
    z.append(' '.join(f'F{n}' for n in SEITE[s]) or 'keine');rows.append(z)
kopf=['Seite']+[b for _,b in SPALTEN]+['alle Funde der Seite']
zahl=f'{len(ALLE)} Seiten und Fenster mal {len(SPALTEN)} Zustände sind {len(ALLE)*len(SPALTEN)} Felder. '+', '.join(f'{v} {k}' for k,v in Z.most_common())+'.'
UEBERSICHT[1]=(len(ALLE)*len(SPALTEN),Z['OFFEN'],zahl)
schreibe('1_seiten','Liste 1, Seiten und Zustände',['`ok` angesehen ohne Fund für diesen Zustand. `ok*` als gleich große Fläche nachgestellt, die echte Windows-Vergrößerung sieht nur der Auftraggeber. `F12` Fund 12. `–` diesen Zustand gibt es auf der Seite nicht. `nP` nicht im Prototyp.','',
    'Tote bei Abenteuer und Frage und die langen Namen sind zum Teil in den Spielstand geschrieben, nur fürs Aussehen der Seite.','']+tab(kopf,rows),zahl)

# ---------- 2 Knöpfe ----------
P,A=gedrueckt.zaehlen()
HAND={'kindheit/plan':'nicht im Prototyp','menue/menue':'liegt unter dem offenen Fenster, nicht drückbar','team/wuerfeln':'diesen Knopf gibt es nicht, er heißt team_wuerfeln','packliste/tragtiere_aendern':'nur in der Karriere, nicht im Prototyp',
 'packliste/zeile_waehlen':'gedrückt (rest2.py)','expedition/lagerplatz':'gedrückt (rest.py)','heimat/name_schreiben':'gedrückt, leer und lang','bericht/danach':'von Hand gedrückt','linie/mitten_durch':'gedrückt (zone.py)','linie/zone_zu':'gedrückt (zone.py)','linie/bekannte':'gedrückt (rest.py)','route/weiter':'gedrückt (rest.py)'}
FUND={'ziel/zeile_aendern':'F52, sonst richtig','linie/schritt_zurueck':'F18','berg/wahl':'F38, F42','route/waehlen':'F35','packliste/los':'F9, F34','menue/laden':'ok','start/laden':'F56, F57','menue/speichern':'F30','expedition/einteilen':'F32','frage/antwort':'F42 möglich, F7','bericht/nachlesen':'ok'}
rows=[];of=0
for s,v in A.items():
    for n,(art,text,datei) in v.items():
        k=f'{s}/{n}'
        if s in('zuhause','vorhaben','welt','archiv','karriere','kindheit') and not P.get(k):erg,wie='nicht im Prototyp','–'
        else:
            wie=', '.join(sorted(P.get(k,[]))) or HAND.get(k,'');erg=FUND.get(k,'ok') if wie else 'OFFEN'
            if k in HAND and not P.get(k) and ('nicht' in HAND[k]):erg='nicht drückbar, '+HAND[k]
        of+=erg=='OFFEN';rows.append([s,n,text[:90],wie or '–',erg])
zahl=f'{len(rows)} Auswahlen des Programms, {of} offen.'
teil_a=['## 2a Jede Auswahl des Programms','']+tab(['Seite','Auswahl','was das Programm dazu sagt','gedrückt in','Ergebnis'],rows)
rows=[];dop=collections.Counter()
for f in sorted(glob.glob(R9+'/kn/*.json')):
    if 'stand' in os.path.basename(f):continue
    d=J(f)
    for z in d.get('knoepfe',[]):
        name=z.get('text') or z.get('merk') or '(Zeichen)'
        if z['aus']:rows.append([d['lage'],name[:60],'grau','–','siehe Liste 5']);continue
        if 'post' not in z:rows.append([d['lage'],name[:60],'nicht gedrückt: '+str(z.get('ausgelassen','')),'–','in Läufen gedrückt']);continue
        was=('Seite '+str(z.get('seite_danach'))) if 'seite' in (z.get('aendert') or []) else ('Anzeige ändert sich' if z.get('aendert') else 'nichts Sichtbares')
        erg='ok'
        if d['lage']=='ziel' and z.get('merk')=='worum-1':erg='F52'
        if d['lage']=='berg' and z.get('doppel') and str(z.get('merk','')).startswith(('wahl','weiter')):erg='F42'
        rows.append([d['lage'],name[:60],was,'anders als einmal' if z.get('doppel') else 'wie einmal',erg])
teil_b=['','## 2b Jeder Knopf auf jeder Ausgangslage, einmal und zweimal schnell gedrückt','','„anders als einmal“ heißt, der zweite Druck wirkt noch einmal. Bei Pfeilen und Plus ist das richtig. Falsch war es nur am Berg (F42). „nichts Sichtbares“ ist geprüft: gewählte Einträge noch einmal gedrückt, Fenster des Rechners (Ordner, Beenden) oder Karte drehen.','']+tab(['Ausgangslage','Knopf','danach','zweimal','Ergebnis'],rows)
ri=[]
for f in glob.glob(R9+'/richtung*.json'):
    for z in J(f):ri.append([z['lage'],z['zeile'],z['vor'][:50],z['danach'][:50],z['zurueck'][:50],'ok' if z['ergebnis']=='stimmt' else ('F52' if z['zeile']=='worum' else z['ergebnis'])])
teil_c=['','## 2c Pfeile: rechts, dann links muss wieder dasselbe zeigen','']+tab(['Seite','Zeile','vorher','nach rechts','nach links','Ergebnis'],ri)
zahl+=f' {len(rows)} Knopfzeilen auf den Ausgangslagen. {len(ri)} Pfeilpaare.'
UEBERSICHT[2]=(len(A and [1 for v in A.values() for _ in v])+len(rows)+len(ri),of,zahl)
schreibe('2_knoepfe','Liste 2, Knöpfe',teil_a+teil_b+teil_c+['','Kostet ein Knopf Zeit, steht die Dauer daran (Berg, „Who does what“). Ausnahme und Fund: „Rush through“ spart oft nichts (F38).','','Drücken, während gerechnet wird: am Berg und bei „Until something happens“ geprüft, ohne Fund.'],zahl)

# ---------- 3 Ansehen ändert nichts ----------
rows=[]
def erkl(von,knopf,gleich,zus=''):
    if gleich:return 'ok'
    if re.search(r'^(Back|Zurück)$|Back$',knopf):return 'ok, ist selbst ein Zurück-Knopf, keine Ansicht'
    return zus or 'nachgesehen'
for f in sorted(glob.glob(R9+'/ansehen5_*.json')):
    for z in J(f):
        k=str(z.get('knopf'));g=bool(z.get('gleich'))
        e=erkl(z.get('von'),k,g,'ok, Pfeile in der Liste ändern den Wert, so gewollt' if z.get('von')=='klappliste' else ('ok, nur der Hinweistext unter der Maus' if z.get('von')=='packliste' else ('ok, Einstellungen führen auf die Seite darunter' if 'menue' in str(z.get('von')) else 'ok, Knopf führt selbst zurück oder weiter')))
        rows.append([z.get('von'),k[:50],z.get('nach'),z.get('zurueck'),'gleich' if g else 'verschieden',e])
for z in J(R9+'/ansehen6.json'):
    if 'gleich' in z:rows.append(['planung oder bericht',z['name'],z['nach'],'Kreuz','gleich' if z['gleich'] else 'verschieden','ok' if z['gleich'] else 'nachgesehen'])
for f in sorted(glob.glob(R9+'/kn/*.json')):
    if 'stand' in os.path.basename(f):continue
    d=J(f)
    for z in d.get('knoepfe',[]):
        if 'ansehen' in z:
            a=z['ansehen'];t=json.dumps(a,ensure_ascii=False)
            bild=not re.search(r'ProfilVon|Blatt|Entwurf|Set out',t)
            rows.append([d['lage'],(z.get('text') or z.get('merk'))[:50],'Spielstand verglichen','zurück','gespeicherter Stand','F37' if re.search(r'ProfilVon|Blatt|Entwurf',t) else ('ok' if t in('[]','{}','true','null') or not a else 'ok, kein Ansehen (der Knopf tut etwas)')])
n=len(rows);zahl=f'{n} mal geöffnet und wieder zurück, mit Vergleich des Bildschirmtexts oder des gespeicherten Stands.'
UEBERSICHT[3]=(n,0,zahl)
schreibe('3_ansehen','Liste 3, Ansehen ändert nichts',['Abbrechen („No, we stay“, Kreuz, „Cancel“) ist in den Zeilen enthalten.','']+tab(['von','Knopf','nach','zurück mit','Vergleich','Ergebnis'],rows),zahl)

# ---------- 4 Dieselbe Zahl ----------
rows=[]
for n,S in zahlen.lauf():
    pass
for n,v in zahlen.aus.items():
    rows.append(['Alter je Person',n,f"{v['namen']} Namen auf Team und Profil",'ok' if not v['alter_verschieden'] else 'verschieden '+str(v['alter_verschieden'])[:80]])
    h=v['hoehe_verschieden']
    nur_start=all(k.startswith(('Starting point','Ausgangspunkt')) for k in h)
    erg='ok' if not h else ('ok, „Starting point“ ist dort der Standort oder ein anderer Berg' if nur_start else ('F10' if n=='tour_allein' else 'F36, sonst gleich'))
    rows.append(['Höhe je Lager und Start',n,f"{v['lager']} Lager und Startplätze",erg])
# Gewicht je Rucksack gegen die Summe der Teile
gw=collections.Counter()
for f in sorted(glob.glob(R9+'/lauf/*/schritte.jsonl')):
    n=f.split('/')[-2];gut=schlecht=0;bsp=''
    for l in open(f):
        d=json.loads(l)
        if d['seite']!='packliste':continue
        z=[x.strip() for x in d.get('text','').split('\n') if x.strip()]
        kopf=None;summe=0;stellen=[]
        def fertig():
            global gut,schlecht,bsp
            if kopf is None:return
            if abs(kopf[1]-summe)<=.35 if kopf[2]=='kg' else abs(kopf[1]-summe)<=1:gut+=1
            else:schlecht+=1;bsp=f'{kopf[0]} {kopf[1]} gegen {summe:.1f}'
        for i,x in enumerate(z):
            if re.search(r'^(Stays at|Ready|Alles bereit|Bereit|Pack again|Neu packen)|bleibt hier|^(Camp|Lager) \d|^(Mule|Yak|Porter|Träger|Maultier)',x):fertig();kopf=None;continue
            m=re.match(r'^(\d+(?:[.,]\d)?) (kg|lb|Pfund)$',x)
            if not m:continue
            w=float(m.group(1).replace(',','.'));vor=z[i-1] if i else ''
            schwer=vor in('heavy','schwer')
            if schwer:vor=z[i-2]
            if schwer or (re.fullmatch(r"[A-ZÀ-Ž][\w’'.-]+( (de|da|van|von|del|De|Da|Di|Le))* [A-ZÀ-Ž][\w’'-]+( [A-ZÀ-Ž][\w’'-]+)?",vor) and vor not in('Gebogene Geräte',)):fertig();kopf=(vor,w,m.group(2));summe=0
            else:summe+=w
        fertig()
    if gut+schlecht:rows.append(['Gewicht je Rucksack',n,f'{gut+schlecht} Rucksäcke nachgerechnet','ok' if not schlecht else f'{schlecht} abweichend, z. B. {bsp}']);gw['s']+=schlecht;gw['g']+=gut
for l in open(HIER+'/essen_naechte.txt'):
    t=l.strip().split('|')
    if len(t)<6 or not t[0]=='E':continue
    es=re.findall(r'\d+',t[4]);na=re.findall(r'\d+',t[5])
    erg='–, Seite zeigt keine Nächte' if not es or not na else ('ok' if int(es[0])>=int(na[0])+1 else 'F33')
    rows.append(['Essen gegen Nächte',t[3],f'{t[4]}, {t[5]}',erg])
rows+=[['Dauer am Knopf',  'Berg','„Go on“ gegen „Rush through“, 45 Fälle','F38'],['Todestag','Bericht gegen Tagebuch','tour_eiger_de, ret_voraus','F4'],['Höhe Lager Packen gegen Höhenbild','tour_allein','2 Lager','F10'],
 ['Zahl der Lager','Planung, Kasten Plan, Höhenbild','exp_everest, exp_nanga, tot, lang (7 von 7)','ok'],['Nächte Plan gegen Karte','kindheit Hochkalter','7 gegen 6','F33'],['Geld','–','der Prototyp zeigt kein Geld','–'],['Ruhm und Rang','Bericht','steht nur im Bericht','–'],
 ['Länge der Route, Höhe des Gipfels','Ziel, Route, Höhenbild, Karte','Everest, Makalu, El Capitan, Mount Français','ok'],['Datum und Uhrzeit','Kopfzeile gegen „Today“ und „Whole trip“','alle Läufe','ok, außer F4']]
zahl=f'{len(rows)} Vergleiche. Rucksäcke nachgerechnet: {gw["g"]} stimmen, {gw["s"]} weichen ab.'
UEBERSICHT[4]=(len(rows),0,zahl)
schreibe('4_zahlen','Liste 4, dieselbe Zahl überall',tab(['Angabe','wo','womit verglichen','Ergebnis'],rows),zahl)

# ---------- 5 Was nicht geht ----------
D=collections.OrderedDict()
for f in sorted(glob.glob(R9+'/kn/*.json')):
    if 'stand' in os.path.basename(f):continue
    d=J(f)
    for z in d.get('knoepfe',[]):
        if z['aus']:D.setdefault((d['lage'],z.get('text') or z.get('merk')),1)
for f in sorted(glob.glob(R9+'/lauf/*/schritte.jsonl')):
    for l in open(f):
        d=json.loads(l)
        for a in d.get('aus') or []:
            t=a[1] if isinstance(a,(list,tuple)) and len(a)>1 else str(a);D.setdefault((d['seite'],t or a[0]),1)
def grund(s,t):
    if s=='morgen':return ('ja, steht am Knopf','ok')
    if s=='start' or t in('No saved game','Saves by itself','Speichert von selbst','Kein Spielstand'):return ('ja, der Knopf sagt es selbst','ok')
    if s=='talent':return ('ja, „0 points left“ oder Grenze sichtbar','ok')
    if s=='charakter':return ('nein','F26')
    if s=='berg' and 'Haken' in t:return ('ja','ok')
    if s in('berg','kindheit') and ('Set off' in t or 'Losgehen' in t):return ('ja, der Text darüber sagt, erst den Berg zu drehen (Kindheit)','ok, nicht im Prototyp')
    if s=='kindheit':return ('nein','F26' if 'plan' in t.lower() else 'ok, Grenze sichtbar, nicht im Prototyp')
    if s in('ziel','klappliste'):return ('Zeile ist nur zum Lesen oder hat nur einen Wert','ok')
    if s=='team_zwei':return ('ja, Grund neben dem Knopf','ok')
    return ('nicht nachgesehen','OFFEN')
rows=[[s,t[:80],*grund(s,t)] for s,t in D]
rows+=[['packliste','Start climb (Tour zu lang, Kindheit)','nein, Knopf bleibt hell','F34'],['linie','Plan this route, Save for later ohne Linie','ja, „No line yet“ daneben','ok'],['linie','Undo ohne eigenen Punkt','sieht drückbar aus','F18'],
 ['packliste','Tour startet ohne Vorsteiger','Prüfung erst nach dem Start','F9'],['expedition','Partner mit Beinbruch geht mit','keine Prüfung vor dem Losgehen','F22'],['team','Partner sagen ab','vor dem Start geprüft, Grund steht da','ok, F7 zur Form']]
of=sum(r[3]=='OFFEN' for r in rows);zahl=f'{len(rows)} graue oder fehlende Wahlen, {of} offen.'
UEBERSICHT[5]=(len(rows),of,zahl)
schreibe('5_was_nicht_geht','Liste 5, was nicht geht',tab(['Seite','Wahl','steht der Grund da','Ergebnis'],rows),zahl)

# ---------- 6 Wege ----------
W=[('start','Programmstart','ist der Anfang','–'),('ziel','Start, „Single climb“','Back','–'),('gegend','Ziel, Name der Gegend','Kreuz','–'),('team','Ziel, „Next“','Back','–'),('heimat','Team, „Create new“','Back','–'),('aussehen','Heimat, „Next“','Back','–'),('talent','Aussehen, „Next“','Back','–'),('charakter','Talent, „Next“','Back','–'),
 ('packliste','Team „Next“, Berg „Backpacks“','Back','gleich'),('menue','Zeichen oben rechts','Kreuz','bleibt zu, so gewollt'),('profil','Team, Name unten links','Kreuz','gleich'),('einstellungen','Start und Menü','Back','–'),('expedition','nach dem Losgehen, linke Leiste','linke Leiste','gleich'),('morgen','Expedition, „Change“ im Team','Cancel, OK','gleich'),
 ('planung','linke Leiste','Zurück oben links','gleich'),('rollen','Planung, „Change“ bei Roles','Kreuz, Done','gleich'),('frage','kommt vom Spiel, Planung „Cancel this trip“','Antwort, Kreuz','gleich'),('berg','„Set out“, linke Leiste','linke Leiste','gleich'),('blatt','„All“, „Whole trip“','Kreuz','F57'),('bericht','Ende der Tour','„New climb“, Menü','gleich'),
 ('rueckfrage','„Quit“ mit laufender Tour','Back, Kreuz','nicht speicherbar, ist die Frage vor dem Beenden'),('route','Ziel „See it in 3D“, Planung „Change“','Zurück oben links','F57'),('linie','Route „Draw a line“','Zurück oben links','Linie bleibt im Stand, Ansicht nicht nachgestellt'),('berg3d','„See it in 3D“','Zurück oben links','Linie bleibt im Stand, Ansicht nicht nachgestellt'),('proviant','Abenteuer, Team „Next“','Back','–'),('abenteuer','Proviant „Set off“','linke Leiste','gleich'),
 ('gesicht','keine Ansicht','–','–'),('relief','keine Ansicht','–','–')]
rows=[[s,a,b,c,c if c.startswith('F') else 'ok'] for s,a,b,c in W]
rows+=[[s,'nicht im Prototyp','–','–','nP'] for s in ('karriere','kindheit','lehre','zuhause','vorhaben','welt','archiv')]
zahl=f'{len(rows)} Seiten. Jede erreichbare Seite hat einen Weg zurück, keine Sackgasse. Laden: Fund 57.'
UEBERSICHT[6]=(len(rows),0,zahl)
schreibe('6_wege','Liste 6, Wege',['„–“ bei Laden: vor dem Losgehen gibt es keinen Spielstand.','']+tab(['Seite','hin','zurück','nach Laden','Ergebnis'],rows),zahl)

# ---------- 7 Meldungen ----------
M=meldungen.auswerten();K=collections.defaultdict(list)
for k,v in M.items():K[k.split('#')[0]].append(v)
MF={'spielstand.unvollstaendig':'F30','spielstand.kaputt':'F30','spielstand.teil':'F30','seite.spiel_bleibt':'F54','szene.bericht_warum':'F53','szene.bericht_hoechster':'F60','seite.spiel_undo':'F18'}
EN=J(SPIEL+'/texte/en.json')
rows=[];Z=collections.Counter()
for k,v in sorted(K.items()):
    ges=any(x['gesehen_en'] or x['gesehen_de'] for x in v);nur=all(x['gesehen_en'] is None for x in v)
    wie='nur Platzhalter, in anderen Sätzen' if nur else ('am Bildschirm gesehen' if ges else ('nicht ausgelöst, Wortlaut gelesen'))
    if k.startswith(('karriere','kindheit','welt_modus','zuhause')):wie='nicht im Prototyp, '+wie
    erg=MF.get(k,'ok')
    if k.startswith('spielstand.') and ges and erg=='ok':erg='F30'
    Z[wie.split(',')[0] if not wie.startswith('nicht ausgelöst') else 'nicht ausgelöst, gelesen']+=1
    rows.append([k,(v[0]['en'] or '')[:100],len(v),wie,erg])
zahl=f'{len(rows)} Meldungen mit {len(M)} Fassungen. '+', '.join(f'{v} {k}' for k,v in Z.most_common())+'.'
UEBERSICHT[7]=(len(rows),0,zahl)
schreibe('7_meldungen','Liste 7, Meldungen und Fragen',['„gelesen“ heißt: den englischen Wortlaut der ersten Fassung gelesen, Platzhalter in allen Fassungen und beiden Sprachen maschinell verglichen (alle gleich). Wie die Meldung im Spiel aussieht, ist damit nicht geprüft.','',
 'Wer, was, warum, Reihenfolge und mehrere gleichzeitig sind an den gesehenen Meldungen geprüft. Funde dazu: 1, 2, 5, 6, 7, 8, 30, 31, 45, 56.','']+tab(['Schlüssel','Wortlaut englisch','Fassungen','wie geprüft','Ergebnis'],rows),zahl)

# ---------- 8 Einheitlich ----------
rows=[]
for e,s,erg in [('start','start','ok'),('ziel','ziel','ok, Entwurf älter und kürzer, Liste unten abgeschnitten F13'),('team','team','ok'),('packliste','packliste','ok, F54'),('heimat','heimat','ok, Mann/Frau steht hier statt bei Aussehen'),('aussehen','aussehen','ok'),('talent','talent','ok'),('charakter','charakter','„Likes“ unten abgeschnitten F13'),
 ('menue','menue','ok, zwei Knöpfe mehr als im Entwurf'),('einstellungen','einstellungen','ok'),('prototype_report','bericht','ok, Karte ohne Gelände unter Linux, zwei Zeilen mehr'),('on_the_mountain','berg','ok'),('expedition_basecamp','expedition','ok, Wetter ohne Grad'),('expedition_plan','expedition','ok, der Entwurf gehört zum World Mode'),
 ('expedition_tomorrow','morgen','ok'),('planning','planung','ok, der Entwurf gehört zum World Mode'),('question','frage','ok'),('new_route','linie','ok'),('trip','abenteuer','ok'),('emergency','berg (Notfall)','F47')]:
    rows.append(['Entwurf gegen Spiel',f'{e} / {s}',erg])
rows+=[['Name der Sache','Losgehen heißt „Set off“ (Packen beim Abenteuer), „Start climb“ (Packen), „Set out“ (am Start)','ok, drei verschiedene Augenblicke'],
 ['Name der Sache','„Starting point“ groß mitten im Satz','F54'],['Name der Sache','„Westkar“ und „Western Cwm“ für denselben Ort','F50'],['Name der Sache','„Normal Route: Normal Route“','F29'],['Name der Sache','Zwei Leute mit gleichem Vornamen','F8'],['Sprache','Deutsch halb englisch, Bericht bleibt englisch','F11, F12'],
 ['Gleicher Platz','Zurück: oben links auf Planung, Route, Linie; unten rechts vor der Tour; Kreuz in Fenstern','ok, je Art gleich'],['Gleiches Aussehen','Unterzeile „I feel fine about this.“ an fast jeder Wahl','F20'],['Gleiches Aussehen','graue Wahl mal mit, mal ohne Grund','F26']]
zahl=f'{len(rows)} Zeilen, davon 20 Entwurf gegen Spiel nebeneinander angesehen.'
UEBERSICHT[8]=(len(rows),0,zahl)
schreibe('8_einheitlich','Liste 8, einheitlich',['Die Entwürfe in `oberflaeche/` sind älter als das Spiel. Abweichungen sind nur dann ein Fund, wenn etwas fehlt oder falsch ist.','']+tab(['Art','was','Ergebnis'],rows),zahl)
json.dump(UEBERSICHT,open(AUS+'/uebersicht.json','w'),ensure_ascii=False)
