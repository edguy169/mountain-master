import re,csv,collections
R='/home/claude/redproto/spiel/redproto/p8/listen/'
def zeilen(f): return [l.rstrip('\n').split('\t') for l in open(f,encoding='utf-8')]
stat={}
def schreib(name,kopf,rows,key):
    with open(R+name,'w',encoding='utf-8') as o:
        o.write(kopf+'\n')
        for r in rows: o.write('\t'.join(map(str,r))+'\n')
    stat[name]=collections.Counter(r[key] for r in rows)
# Saetze
fund={'Fund P8-1':['Only that one rise','mountain comes to an end','Alone you find your own speed','It goes easily','Good weather at last','Did you really come up','wish yourself good morning','go behind a rock','Nobody answers','could almost walk it','making time','Nobody to explain it to'],
 'Fund P8-3':['sun has reached the wall','Everything is frozen in','rain is washing','It is clearing up','valley is already dark','valley already dark'],
 'Fund P8-4':['The wind has gone','The wind drops','Blue from one end','bright and cold and quiet'],
 'Fund P8-5':['neat row in the sand','Rations in the sand','kiss the ground','goggles were on the sledge','searches the sledge'],
 'Fund P8-14':['thousand feet of air'],
}
verd={494:'kein Gletscher verlangt',2353:'auch in der Wand auf die Knie',2114:'Steine auch wenn die Leiche fort ist',2073:'Richtung nicht geprueft',2298:'Sturz nicht geprueft',2375:'zwei Leute bei jeder Gruppengroesse',1254:'Bruder nicht geprueft',1609:'feste Uhrzeit',1615:'Wetter draussen nicht geprueft',354:'Sonne ohne klares Wetter',837:'Schnee nicht geprueft',304:'Essen bei leerem Vorrat nicht ausgeschlossen'}
rows=[]
for p in zeilen('/tmp/p8saetze.tsv'):
    nr,datei,sl,var,bed,text=(p+['']*6)[:6]
    erg='stimmt (gelesen, Text gegen Bedingungen)'
    for k,l in fund.items():
        if any(s in text for s in l): erg=k
    if int(nr) in (2358,2361,2736,2796): erg='Fund P8-6'
    if int(nr)==2957: erg='Fund P8-19'
    if erg.startswith('stimmt') and int(nr) in verd: erg='Verdacht: '+verd[int(nr)]
    rows.append([nr,datei,sl,var,erg])
for p in zeilen('/tmp/p8kind.tsv'):
    erg='Fund P8-6' if re.search(r'\b(metres?|Meter[n]?)\b',p[-1]) else 'stimmt (gelesen)'
    rows.append(['K-'+p[0] if not p[0].isdigit() else 'K'+p[0],'karriere_kindheit',p[0],'',erg])
for r in rows:
    if any('berg.panik_rennt' in str(x) for x in r): r[-1]='Fund P8-20'
schreib('liste_saetze.tsv','nr\tdatei\tschluessel\tvariante\tergebnis',rows,4)
# Meldungen
rows=[]
for p in zeilen('/tmp/p8ereig.tsv'):
    erg='stimmt (im Lauf gesehen)' if p[2]!='0' else 'nicht erreicht (Text und Ausloeser vorhanden)'
    rows.append([p[0],p[1],p[-1],erg])
schreib('liste_meldungen.tsv','kennung\tim_lauf\tausloeser\tergebnis',rows,3)
rows=[]
for p in zeilen('/tmp/p8ohne.tsv'):
    if 'marsch' in p[2] or 'wahl_' in p[2]: erg='Fund P8-17'
    else: erg='stimmt (wird ueber eine Liste im Programm abgerufen)'
    rows.append([p[2],p[1],erg])
schreib('liste_texte_ohne_direkten_abruf.tsv','schluessel\tquelle\tergebnis',rows,2)
# Konzept
G='stimmt (gelesen und gegen daten/ oder Programm verglichen, nicht im Spiel ausgeloest)'
gepr=[(1,410),(413,413),(415,800),(842,1137),(1154,1343),(1483,1502),(1759,1926),(2067,2081)]
eich=[(1077,1081),(1103,1106)]
rows=[]
for p in zeilen('/tmp/p8abgl.tsv'):
    nr=int(p[0]); sec=p[2]
    if nr==1069: erg='Fund P8-20'
    elif nr==94: erg='weicht ab, als offene Frage im Eichbericht Everest vermerkt'
    elif any(a<=nr<=b for a,b in eich): erg='weicht ab, im Eichbericht vermerkt, Konzept nicht nachgezogen'
    elif 801<=nr<=841 or 1138<=nr<=1153 or nr in (411,412) or 2082<=nr<=2093: erg='Messwert, Eichziel oder Beispiel, keine Spielregel'
    elif nr==414 or 1344<=nr<=1482 or 1503<=nr<=1758: erg='nicht Teil (Geld, Ruhm, Karriere, Welt, Figuren)'
    elif 1927<=nr<=2003: erg='nicht Teil (Kartenbau, beim Spielen nicht pruefbar)'
    elif 2004<=nr<=2066: erg='gelesen, ueberwiegend Kartenbau; Spielregeln darin (Eisschrauben, Wert 9 und 10) stimmen'
    elif any(a<=nr<=b for a,b in gepr): erg=G
    else: erg='offen'
    rows.append([p[0],p[1],sec,erg])
for p in zeilen('/tmp/p8zk.tsv'):
    nr=int(p[0])
    if nr<=24: erg='stimmt (gelesen, Hoechstwerte gegen Programm)'
    elif nr<=46 or 49<=nr<=50 or 55<=nr<=74: erg='stimmt (gegen daten/fern.json und daten/leute.json)'
    elif nr<=88: erg='Messwert oder Beispiel'
    elif nr<=97: erg='nicht Teil (Beruf)'
    elif nr<=106: erg='stimmt (gegen daten/koerper.json und Programm)'
    elif nr==107: erg='gelesen (Einleitung)'
    elif nr<=144: erg='nicht Teil (wie Figuren entstehen)'
    elif nr<=243: erg='stimmt (gegen daten/ und Programm)'
    elif nr<=246: erg='stimmt (gelesen, gesperrte Berge 20 gezaehlt)'
    elif 283<=nr<=302: erg='stimmt (gegen daten/anmarsch.json und expedition.json)'
    elif 310<=nr<=314: erg='stimmt (Preise gegen daten/geld.json)'
    else: erg='nicht Teil (Reisen zwischen Wohnort und Gebirge, Karriere)'
    rows.append(['K'+p[0],p[1],p[3],erg])
# Eigenschaften am Berg (ohne Zahl, fehlten in der Liste) und Kindheit (fehlte ganz)
L=open('/home/claude/redproto/konzept/Konzept_v455.txt',encoding='utf-8').read().split('\n')
def bloecke(a,b):
    akt=[]; start=a
    for i in range(a,b+1):
        t=L[i-1].strip()
        if (not t or t.startswith('•')) and akt:
            yield start,' '.join(akt); akt=[]
        if t and not t.endswith('/ 379'):
            if not akt: start=i
            akt.append(t)
    if akt: yield start,' '.join(akt)
for n,(z,t) in enumerate(bloecke(475,553),1):
    rows.append(['E%d'%n,z,'Wo man jede Eigenschaft merkt','gelesen, Eigenschaft wird im Programm benutzt (anpassungsfaehig ist der Normalfall)' ])
for n,(z,t) in enumerate(bloecke(2383,2858),1):
    u=' '.join(t.split())
    erg='stimmt (gelesen, gegen daten/kindheit.json oder Programm)'
    if any(w in u for w in ('Bekannte mit 18','Chronik. Routen','Schule oder Lehre','Echte Einladungen','Wer zwischen 15 und 17','Was dabei herauskommt','Talent Wenig')) or 2512>z>=2495: erg='gelesen, nicht eigens nachgeprueft (Ergebnis mit 18 oder Karriere danach)'
    if 'schenkt' in u: erg='Verdacht: geschenktes Seil wird nur gemerkt'
    elif 'wenn man ihn eintr' in u: erg='weicht ab, noch nicht gebaut (BERICHT_WM_KIND Frage 7)'
    elif 'schätzt er sie ein' in u: erg='Verdacht: Rat kommt nur aus vier festen Gruenden'
    elif any(w in u for w in ('Jenner','Schwarzhorn','Royal Arches','Andrews Glacier')): erg='weicht ab, ersetzte Ziele in BERICHT_WM_KIND vermerkt und abgenommen'
    rows.append(['H%d'%n,z,'Kindheit und Jugend',erg])
schreib('liste_konzept.tsv','absatz\tzeile\tabschnitt\tergebnis',rows,3)
# Kommentare
rows=[[p[0],p[1],'gelesen, kein Widerspruch aufgefallen'] for p in zeilen('/tmp/p8komm.tsv')]
for r in rows:
    if r[0] in ('144','19','37'): r[2]='stimmt (gegen Programm nachgesehen)'
schreib('liste_kommentare.tsv','nr\tstelle\tergebnis',rows,2)
# Fehlerwege
getestet={'23':'stimmt (notfall.json halb)','33':'stimmt (einstellungen.json halb)','57':'stimmt (Spielstand kaputt)','65':'stimmt (Spielstand halb und leer)','73':'stimmt (en.json halb)'}
rows=[]
for p in zeilen('/tmp/p8catch.tsv'):
    erg=getestet.get(p[0],'nur gelesen, Spieler oder Protokoll erfaehrt es oder der Ersatz ist harmlos')
    if p[0] in ('48',): erg='Verdacht: faengt jeden Fehler ohne Eintrag ins Protokoll'
    rows.append([p[0],p[1],erg])
schreib('liste_fehlerwege.tsv','nr\tstelle\tergebnis',rows,2)
for k,v in stat.items():
    print(k,sum(v.values()))
    for a,b in sorted(v.items(),key=lambda x:-x[1])[:12]: print('   ',b,a[:90])
