# Liste 1: Meldungen. Drei Sorten Zeilen, alle aus dem Programm erzeugt:
#  A jede Meldungsart (record : Meldung), B jede beobachtete Änderung aus den Spielläufen (lesen.sh),
#  C jeder Text (stellen.tsv): in den Läufen gezeigt oder durch welchen Weg ausgelöst.
# Aufruf im Wurzelordner: python3 spiel/redwm/g/liste1.py [Ordner mit les_*.json]
import glob, json, re, sys, collections
lauf = sys.argv[1] if len(sys.argv) > 1 else "/tmp/redwm_lauf"
kern = "spiel/kern/Karriere"
cs = {f: open(f, encoding="utf-8-sig").read() for f in glob.glob(kern + "/**/*.cs", recursive=True) if "Beispiel" not in f}
echt = {f: s for f, s in cs.items() if "Platzhalter" not in f}
aus = []

# ---- A: Meldungsarten -------------------------------------------------------------------------------------------------
URTEIL_A = {
    "FahrtGeplatzt": "Fund F19", "NichtDabei": "Fund F20", "HerzOderSchlag": "Fund F22",
    "Zugesagt": "Fund F21 (Einladung zur Tour), sonst Text bei Expedition (kommt_mit)", "Abgesagt": "Fund F21 (Einladung zur Tour), sonst Text bei Expedition (kommt_nicht)",
    "Freigekommen": "Verdacht V3", "Verspaetung": "Verdacht V3", "ZiehtWeiter": "Verdacht V3", "BekannterGeworden": "Verdacht V3", "ZielErreicht": "Verdacht V3",
    "AbspracheGebrochen": "Text beim Senden (wort_gebrochen)", "RivaleGeworden": "Text beim Senden (dein_rivale)", "MentorGefunden": "Text beim Senden (hast_mentor)",
    "MentorZuEnde": "Text beim Senden (mentor_eingeholt)", "VertragBeendet": "Text beim Senden (VertragVorbei)", "FreundschaftGeaendert": "Text davor (SchreibeFreundschaft)",
    "Zerstritten": "Text davor (SchreibeFreundschaft)", "Ausgemacht": "Spieler wählt selbst", "PostDa": "Zeichen für die Oberfläche", "ZeitungDa": "Zeichen für die Oberfläche",
    "KarriereVorbei": "eigene Seite der Oberfläche (nicht gebaut)", "Kennengelernt": "Bekanntschaft, keine eigene Meldung nötig", "Gefuehrt": "Lohn kommt über die Monatsabrechnung",
    "KoennenGestiegen": "Figurenblatt (Oberfläche nicht gebaut)", "TraumInFrage": "Frage folgt (FrageNachTraum)",
}
typen = sorted({m.group(1) for s in echt.values() for m in re.finditer(r"record (\w+)\s*(?:\([^)]*\))?\s*:\s*Meldung", s)})
for t in typen:
    gesendet = any(re.search(r"new " + t + r"\s*[\({]", s) for s in cs.values())
    hoerer = sorted({f.split("/")[-1][:-3] for f, s in echt.items() if re.search(r"(?:Auf|Hoere)<" + t + r">\(", s)})
    ergebnis = URTEIL_A.get(t) or ("Hörer vorhanden, Folgen bei den Änderungen unten geprüft" if hoerer else "OFFEN")
    aus.append(("A", t, ("gesendet" if gesendet else "nie gesendet") + "; Hörer: " + (",".join(hoerer) or "keiner"), ergebnis))

# ---- B: Änderungen in den Spielläufen ---------------------------------------------------------------------------------
JA = "folgt auf das eigene Ja zur Frage (in Lauf 11 bis 1965 nachgesehen), kein Fund"
ZUSTAND = "Lauf der Fahrt (Hinweg, Berg, Rückweg, Ende), kein Fund"
KNOPF = "stumme Fälle folgen auf einen Knopf des Spielers, kein Fund"
ZIEL = "Zielliste der eigenen Figur, gehört ins Figurenblatt (nicht gebaut)"
URTEIL_B = {
    "fahrt neu": JA, "fahrtab neu": JA, "fahrtleiter neu": JA, "fahrtleute neu": JA, "fahrtziel neu": JA, "darflos neu": JA,
    "fahrt anders": ZUSTAND, "darflos weg": ZUSTAND, "fahrtab weg": ZUSTAND, "fahrtziel weg": "Ende der Fahrt; geplatzt ohne Wort: Fund F19",
    "fahrt weg": "Ende der Fahrt; geplatzt ohne Wort: Fund F19", "fahrtleiter weg": "Ende der Fahrt; geplatzt ohne Wort: Fund F19", "fahrtleute weg": "Ende der Fahrt; geplatzt ohne Wort: Fund F19",
    "fahrtleute sinkt": "Fund F20", "fahrtleiter sinkt": "Fund F20", "fahrtleiter steigt": "Fund F20", "fahrtleute steigt": "Fund F21 (Zusage ohne Wort)",
    "beruf anders": KNOPF, "lohn sinkt": KNOPF, "lohn steigt": KNOPF, "wohnung anders": KNOPF, "fahrzeug anders": KNOPF, "wohnkosten sinkt": KNOPF, "wohnkosten steigt": KNOPF,
    "medienvertrag neu": "Rest des Vertrags ändert sich (Zähler), kein neuer Vertrag ohne Frage", "medienvertrag weg": "erfüllt, abgelaufen oder mit der Fahrt geplatzt (dann ohne Wort, F19)",
    "vertrag neu": "Rest des Vertrags ändert sich (Zähler), kein Fund", "vertrag weg": "Rest des Vertrags ändert sich (Zähler), kein Fund",
    "lesung neu": "Zähler ändert sich durch eigenes Tun, kein Fund", "lesung weg": "Zähler ändert sich oder Frist mit Brief (post_lesungen), kein Fund",
    "ausruestung weg": "Seil nach der Tour weg, Verdacht V4", "krank neu": "am Berg (nicht Teil der Prüfung); zu Hause siehe F22",
    "koennen sinkt": "Alter und Pause, Figurenblatt (nicht gebaut)", "koennen steigt": "Übung, Figurenblatt (nicht gebaut)",
    "lebensart anders": "folgt auf eine Antwort, gilt erst ab dem nächsten Monat (Programm gelesen)",
    "engerfreund weg": "Stufenwechsel schreibt immer ins Tagebuch (Programm gelesen); sonst Tod", "engerfreund neu": "Stufenwechsel schreibt immer ins Tagebuch (Programm gelesen)",
    "kontoMinus neu": "ein Fall ohne Wort, die Monatsabrechnung im Rückblick nennt Schulden", "kontoMinus weg": "gute Nachricht ohne eigene Meldung, kein Fund",
    "ruhm steigt": "Zahl im Figurenblatt (nicht gebaut)", "ziel neu": ZIEL, "ziel weg": ZIEL,
}
g = {}
for f in sorted(glob.glob(lauf + "/les_*.json")):
    for k, v in json.load(open(f))["aenderungen"].items():
        e = g.setdefault(k, [0, 0]); e[0] += v["zahl"]; e[1] += v["ohne"]
for k, (zahl, ohne) in sorted(g.items()):
    ergebnis = URTEIL_B.get(k) or ("immer mit Text am selben oder vorigen Tag" if ohne == 0 else "OFFEN")
    aus.append(("B", k, f"{zahl} mal, {ohne} ohne Text", ergebnis))

# ---- C: Texte ---------------------------------------------------------------------------------------------------------
gezeigt = set()
for f in glob.glob(lauf + "/les_*.json") + glob.glob(lauf + "/deck_*.json") + glob.glob(lauf + "/buch_*.json") + glob.glob(lauf + "/probe.json"):
    d = json.load(open(f)); gezeigt |= set(d.get("texte", d).keys())
for zeile in open("spiel/redwm/g/stellen.tsv", encoding="utf-8"):
    k, wie, stelle = zeile.rstrip("\n").split("\t")[:3]
    if k in gezeigt: wo, erg = "in Spielläufen gezeigt", "wird ausgelöst"
    elif k.startswith("karriere_kindheit"): wo, erg = stelle, "Kindheit, wird vom Spieler gespielt; Auslöser nicht durchgespielt"
    elif wie == "wörtlich": wo, erg = stelle, "Auslöser steht im Programm, in den Läufen nicht gesehen"
    else: wo, erg = stelle, "zusammengesetzter Schlüssel, Endung im Programm oder in den Daten, nicht gesehen"
    aus.append(("C", k, wo, erg))

with open("spiel/redwm/g/liste1.tsv", "w", encoding="utf-8") as f:
    f.write("Teil\tZeile\tBefund\tErgebnis\n")
    for z in aus: f.write("\t".join(z) + "\n")
for teil in "ABC":
    z = [x for x in aus if x[0] == teil]
    print(teil, len(z), "offen:", [x[1] for x in z if x[3] == "OFFEN"])
    if teil == "C": print(collections.Counter(x[3] for x in z))
    else: print(sum(1 for x in z if x[3].startswith("Fund")), "mit Fund")
