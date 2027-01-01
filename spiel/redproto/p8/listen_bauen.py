import re,csv,collections
R='/home/claude/redproto/spiel/redproto/p8/listen/'
def zeilen(f): return [l.rstrip('\n').split('\t') for l in open(f,encoding='utf-8')]
stat={}
def schreib(name,kopf,rows,key):
    with open(R+name,'w',encoding='utf-8') as o:
        o.write(kopf+'\n')
        for r in rows: o.write('\t'.join(r)+'\n')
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
hand=[(208,212),(214,222),(1216,1216),(1325,1330),(1332,1333),(1853,1860),(1862,1862),(1879,1880),(1882,1884),(1887,1889),(1893,1903),(1905,1909),(1912,1917),(1083,1087),(1097,1100),(1107,1107),(1198,1206),(1208,1208)]
eich=[(1077,1081),(1103,1106)]
aus={'Die anderen Kletterer','Damit es schnell bleibt (P117)','Am Berg und fürs Leben','Wie die anderen entscheiden','Mehrere Teams am selben Berg (P116)','Am Ende gleich viele Finger (P122)'}
mess={'Probe an echten Bergen','Die 20 Vergleichsrouten','Probetour auf Papier','Ergebnis der Probe','Reicht das für alle Berge?','Wie lange 100 Meter dauern','Wer kommt hoch'}
rows=[]
for p in zeilen('/tmp/p8abgl.tsv'):
    nr=int(p[0]); sec=p[2]
    if any(a<=nr<=b for a,b in hand): erg='stimmt (von Hand gegen daten/ oder Programm)'
    elif any(a<=nr<=b for a,b in eich): erg='weicht ab, im Eichbericht vermerkt, Konzept nicht nachgezogen'
    elif sec in aus: erg='nicht Teil (Karriere, Welt, Figuren)'
    elif sec in mess: erg='Messwert oder Beispiel, keine Regel'
    elif p[3]=='ohne': erg='ohne Zahl nach Abzug der Verweise'
    elif p[3]=='fehlt': erg='nicht einzeln geprueft, Zahl '+p[4]+' nirgends gefunden'
    else: erg='nicht einzeln geprueft (Zahlen kommen in daten/ oder Programm vor)'
    rows.append([p[0],p[1],sec,erg])
for p in zeilen('/tmp/p8zk.tsv'):
    nr=int(p[0])
    erg='stimmt (Alterstabelle gegen daten/koerper.json)' if 235<=nr<=243 else 'nicht einzeln geprueft'
    rows.append(['K'+p[0],p[1],p[3],erg])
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
