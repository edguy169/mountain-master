import json,re,collections
exec(open('klass.py').read())
# Funde
fund={'Spielkern._tourtag':'F1','Koerper.RastStunden':'F3','Berggruppe.Leiter':'F7','NeuerKletterer._liste':'F6','Erzaehler._eig':'F5','Erzaehler._luecke':'F5','Ablauf.Offen':'F2','Ablauf.Seite':'F2'}
verdacht={
 'Geher.NurFrei':'Merker "nur freies Klettern" bleibt nach einer Etappe stehen und ist nach dem Laden weg; ob die Tagesrechnung ihn benutzt, nicht gemessen',
 'Zusammenhalt._woche':'geht verloren, wenn sonst nichts zu speichern ist; dann beginnt die Zaehlwoche neu (nur gelesen)',
 'Fixseilstueck.Woche':'nach dem Laden werden alte Wochen neu gewuerfelt; mit gleichen Wuerfeln, aber anderem Jahr waere ein anderes Ergebnis moeglich (nur gelesen)',
}
ansicht=('Bergansicht.','Bergbild.','Spielwerte','Kopfangaben','Packergebnis','Packzeile','Beobachter','Szene','Szenenfolge','Bergnamen','Einstellungen','Etappenblick','Wegblick','Zustand.','Formate','Gesichter')
speicher=('Wetter','Schnee','Verhaeltnisse','Vorausschau','Wegsuche','Weg.','Wechten','Gefahrenlage','Zufall','Lazy','JsonDocument','Tourwertung','Rekordbuch','Geraetewerte','EigeneKarte','Steckend','ValueTuple','Lagerbuch','Bergangabe','Gemeinschaft','Spuren','Vorhersage','Route.','Linie.','Planlinie','Notlage','Gipfelangriff','Firmenteam','Tourstueck','Tourgefahr','Expeditionsplan','Expeditionskarte','Beziehungen','Geraet.','Kletterer.Geburtstag','Bisher')
tag=('Expedition._abgaenge','Expedition._gaenge','Expedition._schon','Expedition._angekommen','Expedition.WegGeschafft','Expeditionsteilnehmer.Unterwegs','Expedition._geredet','Expedition._andere','Expedition._eisroute','Expedition._wegflaschen')
queue=('Ereignisse','Meldungen','Notmeldungen')
res={}
for k,p in F.items():
    st=m[k][0]; inn=k in nat
    if k in fund: r=('Fund',fund[k])
    elif k in verdacht: r=('Verdacht',verdacht[k])
    elif inn:
        if k in tag: r=('stimmt','gilt nur innerhalb eines Tages, wird vor der naechsten Benutzung neu gesetzt (gelesen; ganze Spiele ohne Unterschied)')
        elif k.split('.')[-1] in queue: r=('stimmt','Warteschlange, beim Speichern schon ausgegeben (ganze Spiele ohne Unterschied)')
        elif k=='Expedition._tote': r=('stimmt','nur nach dem Ende gefuellt (tote 40)')
        elif k in ('Expedition.AndereDa','Expedition.BesucheAndere'): r=('stimmt','Anschluss, wird von MitNachbarn neu gesetzt (gelesen)')
        elif k.startswith(ansicht): r=('stimmt','Anzeige oder Rechenergebnis fuer die Anzeige, wird neu gebaut (ganze Spiele ohne Unterschied in Zahlen und Knoepfen)')
        elif k.startswith(speicher) or k.startswith('Spielkern.'): r=('stimmt','Zwischenspeicher oder aus Daten neu gebaut (ganze Spiele ohne Unterschied in Zahlen und Knoepfen)')
        elif k in ('Berggruppe.Anlass','Berggruppe.Schlafplatz','Berggruppe.NachtAn','Berggruppe.NachtBringt','Berggruppe.NachtFuer','Berggruppe.NachtWeg','Berggruppe.VermisstStand','Berggruppe.Auf','Berggruppe.Ab','Berggruppe.Weg','Bergtour.LetzterBeschluss','Bergtour.WeilSichWerWeigert','Bergtour._toteGeklaert','Bergtour.SchautErst','Bergtour._amAusgangspunkt','Bergtour._rueckwege','Bergtour._schneeTag','Moeglichkeit.KrankOben'):
            r=('stimmt','wird vor der Benutzung neu gesetzt oder nie gelesen (gelesen; ganze Spiele ohne Unterschied in Zahlen)')
        else: r=('offen',st)
    elif st=='erhalten': r=('stimmt','auf ungewoehnlichen Wert gesetzt, gespeichert, geladen, gleich')
    elif st=='nie gesehen': r=('Verdacht','in keinem Lauf erreicht, nicht geprueft')
    elif not spielschreib(p): r=('stimmt','wird im Spiel nach dem Anlegen nie geaendert; in gespielten Staenden nach dem Laden gleich')
    else: r=('stimmt','wird im Spiel geaendert; in gespielten Staenden nach dem Laden gleich (schwacher Nachweis)')
    res[k]=r
    if k=='Ablauf.VorDenEinstellungen': res[k]=('stimmt','merkt sich nur, wohin die Einstellungen zurueckfuehren; nach dem Laden sind sie zu (gelesen)')
with open('/home/claude/mountain-master/spiel/red5/f/liste1/felder_ergebnis.tsv','w') as o:
    o.write('Feld\tErgebnis\tGrund\tVerstellprobe\tStelle\n')
    for k,(a,b) in res.items(): o.write(f'{k}\t{a}\t{b}\t{m[k][0]}\t{F[k][3] if len(F[k])>3 else ""}\n')
c=collections.Counter((a, b if a=='stimmt' else '') for a,b in res.values())
for x,n in sorted(c.items(),key=lambda x:-x[1]): print(n,x)
print(collections.Counter(a for a,b in res.values()))
print([k for k,v in res.items() if v[0]=='offen'])
