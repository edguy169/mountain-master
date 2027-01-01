"""Stellen am Berg, die nach Menschen heißen (KARTEN-S 7, Merkliste 54). Quelle ist verfahren/stellen/menschen.txt, die Felder stehen in FORMAT.md.
    python3 verfahren/menschenstellen.py richte ORDNER [--probe]     schreibt die Felder in orte.json und routen.json einer Karte, beliebig oft
    python3 verfahren/menschenstellen.py pruefe [ORDNER ...]          prüft alle Karten, Rückgabe 1 bei Fehlern
    python3 verfahren/menschenstellen.py liste                        alle Stellen als Tabelle
Klettergärten bleiben außen vor. Namen, Nummern und Lagen der Orte ändert das Programm nie."""
import sys,os,re,json,glob
H=os.path.dirname(os.path.abspath(__file__));KP=os.environ.get('MM_FERTIG',os.path.join(H,'..','..','mountain-master-maps'))
FELDER=('name_ab','name_ab_unsicher','name_lage','name_lage_en','name_art','an_stelle')
GRENZE=1963
ART=[('Couloir','Couloir'),('Rinne','Gully'),('Riss','Crack'),('Kamin','Chimney'),('Quergang','Traverse'),('Verschneidung','Corner'),('Platten','Slabs'),('Platte','Slab'),('Rampe','Ramp'),('Band','Ledge'),('Pfeiler','Pillar'),('Sporn','Spur'),('Rippe','Rib'),('Felsriegel','Rock Band'),('Stufe','Step'),('Überhang','Overhang'),('Dach','Roof'),('Turm','Tower'),('Gendarm','Gendarme'),('Schulter','Shoulder'),('Eisfeld','Ice Field'),('Schneefeld','Snowfield'),('Eiswand','Ice Wall'),('Kopfwand','Headwall'),('Terrasse','Terrace')]
# Bestimmungswörter, mit denen eine Stelle nur beschrieben ist. Alles andere davor gilt als eigener Name
VOR='(?:Eis|Schnee|Fels|Firn|Steil|Wand|Grat|Nord|Ost|Süd|West|Nordwest|Nordost|Südwest|Südost)?'
WIE=r'(?:(?:Nieder|Breit|Schmal|Eng|Groß|Gross|Klein|Steil|Flach|Lang|Kurz|Brüchig|Lose|Glatt|Senkrecht|Überhängend|Ausgesetzt|Luftig|Auffällig|Markant|Deutlich|Dünn|Tief|Offen|Nass|Eisig|Vereist|Verschneit|Schräg|Dreieckig|Hängend|Ober|Unter|Link|Recht|Mittler|Gerad|Heikl|Bewachsen|Schwer|Niedrig|Waagrecht|Diagonal|Gemischt|Geneigt|Stumpf|Harte?|Riesig|Gelb|Grau|Schwarz|Rot|Weiß|niedrig|steil|eng|breit|lang|groß|klein|schmal|kurz|waagrecht|senkrecht|überhängend|brüchig|glatt|luftig|dünn|tief)(?:er|es|en|e|re|rer|res)?\s+)*'
BESCHRIEBEN=re.compile(r'^'+WIE+'('+VOR+r'(?:'+'|'.join(a for a,_ in ART)+r'|rinne|riss|kamin|verschneidung|rampe|band|sporn|rippe|stufe|turm|schulter|feld|wand|terrasse))(?= |$)(.*)$')
REST=re.compile(r'^( (am|an|im|in|unter|über|links|rechts|neben|der|des|mit|nach|auf|zum|zur|zwischen|vor|hinter)\b.*)?$')
NICHT=re.compile(r'\d{4}|Punkt|Gipfel$|Lager|höchst|Crux|[,;:()/]| und | oder |Umkehr|Zustieg|Fixseil|[IV]{2,}|\bM\d|WI\d|\d[abc+]')
STADT=re.compile(r'\b[A-Z][\w\'’]*(-| )(Route|Linie|Führe|Weg)\b')
def karte_passt(kurz,ordner):
    k=os.path.basename(ordner.rstrip('/'))
    return k.startswith('massiv_'+kurz) if '_' in kurz else k.split('_')[1]==kurz
def lesen():
    S,E,V=[],[],{}
    for nr,z in enumerate(open(os.path.join(H,'stellen','menschen.txt'),encoding='utf8'),1):
        z=z.rstrip('\n')
        if not z.strip() or z[0]=='#':continue
        t=z.split('|')
        if t[1]=='=':t+=['']*(7-len(t));E.append(dict(karte=t[0],ort=t[2],ab=int(t[3]),sicher=t[4]=='s',lage=t[5],lage_en=t[6],zeile=nr))
        elif t[1]=='~':t+=['']*(7-len(t));V[(t[0],t[2])]=t[3:7]
        else:
            if len(t)!=10:raise SystemExit('menschen.txt Zeile %d hat %d Teile statt 10'%(nr,len(t)))
            S.append(dict(karte=t[0],namen=t[1].split('/'),ab=int(t[2]),sicher=t[3]=='s',lage=t[4],schwach=t[5],lage_en=t[6],de=t[7],en=t[8],grund=t[9],zeile=nr))
            if int(t[2])>=GRENZE and not all(t[4:9]):raise SystemExit('menschen.txt Zeile %d: ab %d fehlt der Name nach der Lage'%(nr,GRENZE))
    return S,E,V
def rx(s):return re.compile(r'(?<![\w-])(?:'+'|'.join(re.escape(n) for n in sorted(s['namen'],key=len,reverse=True))+r')(?P<beug>e?s)?(?![\w])')
def vorher(name,s,m):
    """Der Name eines Abschnitts oder Orts für die Zeit, bevor die Stelle nach jemandem hieß"""
    vor=name[:m.start()];beug=bool(m.group('beug')) or vor.endswith('des ')
    if re.search(r'(^|[,(:;] ?|\bund )$',vor) and not beug:w=s['lage']
    else:
        w=s['schwach']
        if beug:w=re.sub(r'([A-ZÄÖÜ][\wäöüß]*)',lambda q:q.group(1)+('' if q.group(1).endswith('s') else 's'),w,count=1)
    return vor+w+name[m.end():]
def text(name,m):return name[:m.start()]+'{Stelle}'+(m.group('beug') or '')+name[m.end():]
def eigen(s,d):
    d['name_ab']=s['ab']
    if not s['sicher']:d['name_ab_unsicher']=True
    if s['ab']>=GRENZE:d['name_lage']=s['lage'];d['name_lage_en']=s['lage_en'];d['name_art']={'de':s['de'],'en':s['en']}
ENGLISCH={'Hornbein-Couloir':r'Hornbein Couloir','House-Kamin':r"House['’]s Chimney|House Chimney",'Lauper-Rippe':r'Lauper Rib','Lipkin-Felsen':r'Lipkin Rocks'}
# Namen von Routen vor einem Doppelpunkt („Myslowski: Wandfuß“), aber keine Lagen und Völker
MARKE=re.compile(r"^(?!Ostgrat|Westgrat|Südgrat|Nordgrat|Südostwand|Dreieck|Franzosenrippe|Briten|Österreicher|Lipkin|Armee|I+:|VII:)([A-ZČŠŽ][a-zäöüß]+): (.+)$")
W_EN=[('unter dem Grat','below the ridge'),('unter dem Band','below the band'),('auf dem Nordwestgrat','on the northwest ridge'),('über den Steilstufen','above the steep steps'),('im Kamin','in the chimney'),('am Stalin-Gletscher','by the Stalin glacier'),('Ausstieg auf den Kamm','Exit onto the crest'),('Ausstieg auf den Hauptkamm','Exit onto the main crest'),('Ostgrat erreicht','East ridge reached'),('Kante zur Nordostwand','Edge of the northeast face'),('Ende der Mittelwand','Top of the middle face'),('Ende der Felsrinne','Top of the rock gully'),('Kopf der Bastion','Top of the bastion'),('Fuß der Kante','Foot of the arête'),('Kante Mitte','Middle of the arête'),('Kante oben','Upper arête'),('Nase über dem Bergschrund','Nose above the bergschrund'),('Felsband Fernseher','Rock band called the Television'),('weißes Quarzband','White quartz band'),('Quarzband','Quartz band'),('Innenwinkel und Schneedach','Corner and snow roof'),('Marmorgürtel','Marble band'),('Gürtel im oberen Wandteil','Band in the upper face'),('erste schwarze Wand','First black wall'),('zweite schwarze Wand','Second black wall'),('oberer Wandteil','Upper face'),('unterer Pfeiler','Lower pillar'),('Sporn Fuß','Foot of the spur'),('Sporn Mitte','Middle of the spur'),('Sporn Kopf','Top of the spur'),('Sporn oben','Upper spur'),('Südwestkante unten','Lower southwest arête'),('Südwestkante oben','Upper southwest arête'),('Südwestgrat','Southwest ridge'),('Südgrat','South ridge'),('Nordgrat','North ridge'),('Nordrippe','North rib'),('Wandfuß','Foot of the face'),('Wandmitte','Middle of the face'),('Wandbiwaks','Bivouacs in the face'),('Wandbeginn','Start of the face'),('Wandende','Top of the face'),('Wand','Face'),('Pfeilerfuß','Foot of the pillar'),('Pfeilermitte','Middle of the pillar'),('Pfeilerkopf','Top of the pillar'),('Pfeiler','Pillar'),('Kamineinstieg','Start of the chimney'),('Kaminausstieg','Top of the chimney'),('Kamin','Chimney'),('Eisflanken','Ice flanks'),('Eishang','Ice slope'),('Firngrat','Firn ridge'),('Felsgürtel','Rock band'),('Felsturm','Rock tower'),('Bergschrund','Bergschrund'),('Dreieckspitze','Top of the triangle'),('Dreieck','Triangle'),('Bastion','Bastion'),('Schulter','Shoulder'),('Ausstieg','Exit'),('Einstieg','Start'),('Hangfuß','Foot of the slope'),('Gratfuß','Foot of the ridge'),('Platten','Slabs'),('Vorbau','Lower buttress'),('Dach','Roof'),('Umkehr','Turning point'),('Lager','Camp'),('Sporn','Spur'),('Mitte','Middle'),('oben','Upper part')]
def marke(o,R):
    m=MARKE.match(o['name'])
    if not m:return None
    j=[r['jahr'] for r in R if r.get('jahr') and (any(w.get('name')==o['name'] for w in r.get('wegpunkte',[])) or re.search(r'\b'+m.group(1),r['name']))]
    if not j:return None
    rest=re.sub(r' \d{4}$','',m.group(2));en=next((e for d,e in W_EN if d==rest),None)
    if en is None:raise SystemExit('ohne Englisch: '+o['name'])
    h=int(round(o['hoehe_echt']));z='{:,}'.format(h);gross=rest[0].upper()+rest[1:]
    return dict(ab=min(j),sicher=True,lage='%s, %s m'%(gross,z.replace(',','.')),lage_en='%s, %s m'%(en[0].upper()+en[1:],z))
def muster(name):
    """Muster für einen neuen Namen, wenn die Stelle nur beschrieben ist, sonst None"""
    if NICHT.search(name) or STADT.search(name):return None
    m=BESCHRIEBEN.match(name)
    if not m or not REST.match(m.group(2)):return None
    w=m.group(1)
    for d,e in ART:
        if w.lower().endswith(d.lower()):return {'de':'{Name}-'+d,'en':'{Name} '+e}
    return None
def eigenname(rest):return bool(re.search(r"['’]s\b|[A-Z]\w*-[A-Z]",rest))
def rechne(d,S=None):
    """Orte und Routen mit allen Feldern. Zurück: orte, routen und die Zeilen der Liste, die hier vorkommen"""
    S,E,V=S or lesen();O=json.load(open(os.path.join(d,'orte.json'),encoding='utf8'));R=json.load(open(os.path.join(d,'routen.json'),encoding='utf8'));garten=json.load(open(os.path.join(d,'massiv.json'),encoding='utf8')).get('art')=='Klettergarten'
    for o in O+[a for r in R for k in('abschnitte','wegpunkte') for a in r.get(k) or []]:
        for f in FELDER:o.pop(f,None)
    Z=[]
    if garten:return O,R,Z
    for s in (s for s in S if karte_passt(s['karte'],d)):
        p=rx(s);haupt=None;n=0
        for i,o in enumerate(O):
            m=o['art'] not in('gipfel','pass','huette','verweis','gletscher') and p.match(o['name'])
            if m and not m.group('beug') and re.match(r'^( \([^)]*\)| auf [\d.]+ Fuß)?$',o['name'][m.end():]) and (haupt is None or len(o['name'])<len(O[haupt]['name'])):haupt=i
        for i,o in enumerate(O):
            m=p.search(o['name'])
            if not m or o['art'] in('gipfel','pass','huette','verweis','gletscher'):continue
            n+=1
            if i==haupt:eigen(s,o);continue
            a=o['an_stelle']={'ort':haupt,'stelle':s['namen'][0],'text':text(o['name'],m)}
            if haupt is None:eigen(s,a)
            en=ENGLISCH.get(s['namen'][0])
            for f,z in(('name_en','text_en'),('lage','lage'),('lage_en','lage_en')):
                if o.get(f):
                    q=re.search(en,o[f]) if f!='lage' and en else p.search(o[f]) if f=='lage' else None
                    if q:a[z]=o[f][:q.start()]+'{Stelle}'+((q.group('beug') or '') if f=='lage' else '')+o[f][q.end():]
            if s['ab']>=GRENZE:
                v=V.get((s['karte'],o['name']));BENUTZT.add((s['karte'],o['name']))
                if not v:raise SystemExit('%s: für %s fehlt die Zeile mit ~ in menschen.txt'%(d,o['name']))
                o['name_ab']=s['ab'];o['name_lage'],o['name_lage_en']=v[:2]
                if v[2]:a['vorher_lage'],a['vorher_lage_en']=v[2:4]
        for r in R:
            for k in('abschnitte','wegpunkte'):
                for a in r.get(k) or []:
                    m=a.get('name') and p.search(a['name'])
                    if not m:continue
                    n+=1;b=a.get('an_stelle')
                    if b is None:b=a['an_stelle']={'ort':haupt,'stelle':s['namen'][0],'text':text(a['name'],m)};z=b
                    elif 'zweite' in b:continue
                    else:z=b['zweite']={'ort':haupt,'stelle':s['namen'][0]};b['text']=p.sub(lambda q:'{Stelle2}'+(q.group('beug') or ''),b['text'],count=1)
                    if haupt is None:eigen(s,z)
                    if s['ab']>=GRENZE:v=b.get('vorher',a['name']);f=V.get((s['karte'],a['name']));BENUTZT.add((s['karte'],a['name']));b['vorher']=f[0] if f else vorher(v,s,p.search(v))
        if n:Z.append(dict(s,ort=haupt,zahl=n,ordner=os.path.basename(d.rstrip('/'))))
    for e in (e for e in E if karte_passt(e['karte'],d)):
        T=[o for o in O if o['name']==e['ort']]
        if T:Z.append(dict(e,ordner=os.path.basename(d.rstrip('/'))))
        for o in T:
            if 'an_stelle' in o:continue
            o['name_ab']=e['ab']
            if not e['sicher']:o['name_ab_unsicher']=True
            if e['ab']>=GRENZE:o['name_lage']=e['lage'];o['name_lage_en']=e['lage_en']
    for o in O:
        if o['art']!='markant' or 'name_ab' in o or 'an_stelle' in o:continue
        m=marke(o,R)
        if m:
            o['name_ab']=m['ab']
            if m['ab']>=GRENZE:o['name_lage']=m['lage'];o['name_lage_en']=m['lage_en']
        elif not o.get('stelle') and not eigenname(o['name']) and muster(o['name']):o['name_art']=muster(o['name'])
    for r in R:
        for a in r.get('abschnitte') or []:
            if a.get('markant') and 'an_stelle' not in a and a.get('name') and len(a['name'])<48 and not eigenname(a['name']) and muster(a['name']):a['name_art']=muster(a['name'])
    return O,R,Z
def schreibe(p,neu):
    alt=open(p,encoding='utf8').read();kurz=json.dumps(json.loads(alt),ensure_ascii=False,separators=(',',':'))==alt.rstrip('\n')
    t=json.dumps(neu,ensure_ascii=False,separators=(',',':')) if kurz else json.dumps(neu,ensure_ascii=False)
    t+='\n' if alt.endswith('\n') else ''
    if t==alt:return False
    open(p,'w',encoding='utf8').write(t);return True
def richte(d,probe=False,S=None):
    O,R,Z=rechne(d,S)
    return ([] if probe else [n for n,x in(('orte.json',O),('routen.json',R)) if schreibe(os.path.join(d,n),x)]),Z
def pruefe(d,S=None):
    """Steht auf der Karte genau das, was die Liste verlangt, und hat jede Stelle mit Menschennamen ihr Jahr?"""
    O,R,Z=rechne(d,S);F=[];GEFUNDEN.update(x['zeile'] for x in Z)
    for n,x in(('orte.json',O),('routen.json',R)):
        if json.load(open(os.path.join(d,n),encoding='utf8'))!=x:F.append(n+' passt nicht zur Liste, menschenstellen.py richte laufen lassen')
    if json.load(open(os.path.join(d,'massiv.json'),encoding='utf8')).get('art')=='Klettergarten':return F
    namen=menschen(d,R)
    for o in O:
        if o.get('name_ab',0)>=GRENZE and not(o.get('name_lage') and o.get('name_lage_en')):F.append('ohne Namen nach der Lage: '+o['name'])
        if o['art'] in('markant','lager') and 'name_ab' not in o and 'an_stelle' not in o:
            m=VERDACHT.search(o['name'])
            if m and m.group(1) in namen and m.group(0) not in EIGEN:F.append('heißt nach einem Menschen, steht nicht in menschen.txt: '+o['name'])
    for r in R:
        for a in (r.get('abschnitte') or [])+(r.get('wegpunkte') or []):
            m=a.get('name') and 'an_stelle' not in a and VERDACHT.search(a['name'])
            if m and m.group(1) in namen and m.group(0) not in EIGEN and not re.search(re.escape(m.group(0)),r['name'],re.I):F.append('Abschnitt heißt nach einem Menschen, steht nicht in menschen.txt: '+a['name'])
    return sorted(set(F))
VERDACHT=re.compile(r"\b([A-ZÄÖÜČŠŽ][\wéèôáíóúăčšžřńłćśź]{3,})(?:['’]s |-| )(?:Couloir|Kuloir|Rinne|Riss|Kamin|Quergang|Traverse|Stufe|Step|Pfeiler|Band|Ausstieg|Verschneidung|Platte|Platten|Überhang|Dach|Sporn|Turm|Rippe|Rampe|Schulter|Nische|Biwak|Chimney|Crack|Gully|Spur|Rib|Ledge|Buttress|Headwall|Eisfeld|Wand)(?:e?s|n)?\b")
# Sehen aus wie Namen von Menschen, sind aber Orte, Wörter oder Gipfel
EIGEN=set(l.strip() for l in open(os.path.join(H,'stellen','keine_menschen.txt'),encoding='utf8') if l.strip() and l[0]!='#') if os.path.exists(os.path.join(H,'stellen','keine_menschen.txt')) else set()
_M=None;GEFUNDEN=set();BENUTZT=set()
def menschen(d,R):
    """Nachnamen aller Erstbegeher auf allen Karten"""
    global _M
    if _M is None:
        _M=set()
        for p in glob.glob(os.path.join(KP,'massiv_*','routen.json')):
            for r in json.load(open(p,encoding='utf8')):
                e=r.get('erstbegeher');_M|=set(re.findall(r'[A-ZÄÖÜČŠŽ][\wéèôáíóúăčšžřńłćśź]{3,}',' '.join(e) if isinstance(e,list) else e or ''))
    return _M
def karten(a):return [x if os.path.isdir(x) else os.path.join(KP,x) for x in a if not x.startswith('--')] or sorted(os.path.dirname(x) for x in glob.glob(os.path.join(KP,'massiv_*','massiv.json')))
if __name__=='__main__':
    was=sys.argv[1] if len(sys.argv)>1 else '';L=lesen()
    if was=='richte':
        for d in karten(sys.argv[2:]):
            g,Z=richte(d,'--probe' in sys.argv,L)
            if g or Z:print(os.path.basename(d.rstrip('/')),', '.join(g) or 'nichts geschrieben','| Stellen',len(Z))
    elif was=='pruefe':
        n=0;K=karten(sys.argv[2:])
        for d in K:
            for z in pruefe(d,L):print(os.path.basename(d.rstrip('/')),z);n+=1
        if len(K)>300:
            for x in L[0]+L[1]:
                if x['zeile'] not in GEFUNDEN:print('menschen.txt Zeile %d steht auf keiner Karte'%x['zeile']);n+=1
            for k in L[2]:
                if k not in BENUTZT:print('menschen.txt, Zeile mit ~ ohne Ort:',*k);n+=1
        print('%d Karten, %d Fehler'%(len(K),n));sys.exit(1 if n else 0)
    elif was=='liste':
        print('| Karte | Stelle | heißt so seit | davor | Muster | Woher |\n|---|---|---|---|---|---|')
        for s in L[0]:print('| %s | %s | %d%s | %s | %s | %s |'%(s['karte'],s['namen'][0],s['ab'],'' if s['sicher'] else ' (unsicher)',s['lage'],s['de'],s['grund']))
    else:print(__doc__)
