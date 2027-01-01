#!/usr/bin/env python3
"""Liste 1: je Zeile ein Ergebnis.
Aufruf: liste1_ergebnis.py abdeckung.tsv texte.tsv gezeigte_saetze_en.txt <Ausgabeordner>
Die Urteile zu einzelnen Stellen stehen hier oben, sie sind nach dem Lesen der Zeile eingetragen."""
import sys,re,collections
abd,tz,saetze,out=sys.argv[1:5]
# Stellen mit Fund (Datei:Zeile)
FUND={'Seiten/Spiel/SpielwerteExpedition.cs:323':('F2','Höchster Punkt ist das höchste Lager',{'Fmt.Meter'}),
 'Szenen/Erzaehler.cs:175':('F3','{uhr} bekommt an zwei Stellen die jetzige statt der abgesprochenen Zeit',None),
 'Seiten/Spiel/SpielwerteGrund.cs:23':('F6','„1 hours“',None),
 'Seiten/Spiel/SpielwerteGrund.cs:54':('F6','„0 of 1 camps“',{'Text mit zahl','Text mit nr'}),
 'Seiten/Spiel/SpielwertePacken.cs:51':('F6','„1 rolls“',{'Text mit zahl'}),
 'Seiten/Spiel/SpielwerteExpedition.cs:196':('F6','„1 daily rations“',{'Text mit zahl'}),
 'Seiten/Spiel/SpielwertePackgrund.cs:33':('F6','Flaschen ohne Einzahl (im Spiel nicht gesehen)',{'Text mit zahl'}),
 'Seiten/Berg/Bergansicht.cs:246':('F5','Höhe in Ortsnamen folgt der Einheit nicht',{'Text mit hoehe'})}
# nie gelaufen: Grund
NIE={'Seiten/Berg/Bergansicht.cs:251':'V2 Lagerschild trägt eine laufende Nummer der ganzen Gegend, im Spiel nicht erreicht',
 'Seiten/Berg/Bergansicht.cs:290':'V1 „zuletzt gesehen“ wird nie gefüllt (nur gelesen)',
 'Seiten/Berg/BergansichtLinien.cs:449':'toter Code, kein Aufruf im Programm, keine Anzeige',
 'Szenen/Szenenfolge.cs:256':'V3 Knöpfe im Notfall nicht erreicht, Dauer läuft über dieselbe Funktion wie die geprüften Knöpfe',
 'Szenen/Tourende.cs:13':'nur von Prüfungen aufgerufen, keine Anzeige im Spiel',
 'Teams/Tage.cs:36':'keine angezeigte Zahl (Fehltreffer des Suchskripts)'}
rows=[l.rstrip('\n').split('\t') for l in open(abd,encoding='utf-8')]
zaehl=collections.Counter()
with open(out+'/liste1_teil_a.tsv','w',encoding='utf-8') as w:
    w.write('Stelle\tArt des Aufbaus\tlief im Spiel\tErgebnis\tGrund\n')
    for k,stand,art,*_ in rows:
        ort=k.split(':'); ort=ort[0]+':'+ort[1]
        f=FUND.get(ort)
        if f and (f[2] is None or art in f[2]): erg,grund='Fund '+f[0],f[1]
        elif stand!='gelaufen':
            grund=NIE.get(ort,'nicht erreicht'); erg='Verdacht' if grund.startswith('V') or grund=='nicht erreicht' else 'entfällt'
        elif art=='Zahl ohne Format' and re.search(r'Bergansicht\.cs:(43|84|107|338)|BergansichtLinien\.cs:192|Kopfangaben|SpielwerteFrei\.cs:13|SpielwerteGrund\.cs:(9|10)$|SpielwerteExpedition\.cs:210|SpielwerteWand\.cs:80',ort):
            erg,grund='entfällt','innerer Schlüssel oder Bildmaß, keine angezeigte Zahl'
        else: erg,grund='stimmt','gelaufen, Zahl passt zur Beschriftung, Umrechnung im Vergleich'
        zaehl[erg.split()[0]]+=1
        w.write(f'{k}\t{art}\t{stand}\t{erg}\t{grund}\n')
print('Teil A',len(rows),dict(zaehl))
S=open(saetze,encoding='utf-8').read().split('\n'); blob='\n'.join(S)
zaehl=collections.Counter()
F4=lambda key,en: key.startswith('abenteuer.') and '{km}' in en or key in('berg.king_swing.1','abenteuer.tier.59')
with open(out+'/liste1_teil_b.tsv','w',encoding='utf-8') as w:
    w.write('Text\tgezeigt\tErgebnis\tGrund\ten\n')
    for l in open(tz,encoding='utf-8'):
        key,gruende,en,*rest=l.rstrip('\n').split('\t')
        teile=[t for t in re.split(r'\{[a-z_]+\}',en)]
        fest=''.join(teile).strip()
        gez=None
        if len(fest)>=8:
            lang=max(teile,key=len)
            pat=re.compile('.*?'.join(re.escape(t) for t in teile),re.I)
            gez=lang in blob and pat.search(blob) is not None
        if key in('berg.king_swing.1','abenteuer.tier.59'): erg,grund='Verdacht','V4 feste Einheit im Text, rechnet nicht mit um, Satz kam in keinem Probespiel'
        elif key.startswith('abenteuer.') and '{km}' in en: erg,grund='Fund F4','{km} km steht fest im Satz'
        elif key in('seite.grund_gipfeltag','seite.grund_gipfeltag_lang','seite.ablauf_von_lagern','seite.pack_flaschen','seite.spiel_rationen','seite.spiel_teil_fixseil'): erg,grund='Fund F6','keine Einzahl'
        elif gez: erg,grund='stimmt','im Probespiel gezeigt'
        elif gez is None: erg,grund='stimmt' if key.startswith(('seite.','szene.','wert.')) else 'Verdacht','fast nur Zahl, über die Stellen in Teil A geprüft' if key.startswith(('seite.','szene.','wert.')) else 'zu kurz zum Wiederfinden'
        else: erg,grund='Verdacht','V5 in keinem Probespiel gezeigt, nur gelesen'
        zaehl[erg.split()[0]]+=1
        w.write(f"{key}\t{'ja' if gez else 'nein' if gez is False else '?'}\t{erg}\t{grund}\t{en}\n")
print('Teil B',dict(zaehl))
