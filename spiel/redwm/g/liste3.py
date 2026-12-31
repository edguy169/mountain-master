#!/usr/bin/env python3
# Liste 3 (Anzeigen): jeder Satz mit einer Zahl, ein Ergebnis je Zeile. Liest stellen.tsv, die Texte beider Sprachen und die Spielläufe aus /tmp/redwm_lauf.
import collections, glob, json, os, re
hier = os.path.dirname(os.path.abspath(__file__)); spiel = os.path.join(hier, "..", "..")
rows = [l.rstrip("\n").split("\t") for l in open(os.path.join(hier, "stellen.tsv"), encoding="utf-8")]
ZAHL = set("m geld tage jahre monate prozent reise kosten zahl alter leute traeger posten gaeste da braucht fixum beitrag betrag rate fehlt hoechstens mal kinder hoehe lohn preis jahr wert kg ein aus stand offen fertig km vorschuss vermisst vorher tote nummer tag am wann erlaubt bis frei eis fels tag".split())

def flach(d, p=""):
    for k, v in d.items():
        if isinstance(v, dict): yield from flach(v, p + k + ".")
        else: yield p + k, v
texte = {s: {} for s in ("de", "en")}
for s in texte:
    for f in glob.glob(os.path.join(spiel, "texte", "karriere_*.%s.json" % s)):
        d = json.load(open(f, encoding="utf-8"))
        for k, v in flach(d):
            thema = os.path.basename(f).split(".")[0]
            texte[s][k if k.startswith("karriere_") else thema + "." + k] = v
gezeigt = collections.Counter()
for f in glob.glob("/tmp/redwm_lauf/les_*.json"):
    for key, v in json.load(open(f, encoding="utf-8"))["texte"].items():
        key = key.lstrip("@"); gezeigt[key if "." in key else "karriere_" + key] += v["zahl"]

ergebnis = {}
def setze(thema, namen, art, text):
    for n in namen.split(): ergebnis["karriere_%s.%s" % (thema, n)] = (art, text)
# F1 Einzahl
setze("beziehungen", "frage_hingehalten", "Fund F1", "Mit 1 steht da 'seit 1 Jahren'")
setze("rueckblick", "reise reise_oben", "Fund F1", "Mit 1 steht da '1 Tage' und 'for 1 days' (im Spiellauf gesehen)")
setze("geld", "fehlt_spruch fehlt_nurderlohn fehlt_verwarnung", "Fund F1", "'1 Arbeitstage', 'missed 1 days'")
setze("ruhm", "frage_lesung_buch", "Fund F1", "'noch 1 Lesungen' (im Spiellauf gesehen)")
setze("ruhm", "frage_lesung_film", "Fund F1", "gleicher Aufbau wie beim Buch, '1 Abende'")
# F9 Datum
setze("beziehungen", "du_schwanger partner_schwanger probetour_geplant reise_geplant tour_ausgemacht", "Fund F9", "Datum steht als 1977-07-24 da")
setze("geld", "frage_geld_fehlt frage_buch_knapp", "Fund F9", "Datum steht als 1977-07-24 da")
# F11 bis F17
setze("geld", "er_bank_nein_lohn", "Fund F11", "nennt fest 0 M als Höchstbetrag, obwohl die Bank vorher mehr angeboten hat")
setze("expeditionen", "ohne_gehen", "Fund F12", "nennt 5 Jahre Sperre, wer schon einmal erwischt wurde bekommt 10")
setze("expeditionen", "mit_schiff mit_flugzeug frage_material", "Fund F13", "Preise und Kilo passen nicht zu dem, was danach abgebucht wird")
setze("expeditionen", "biete_haelfte", "Fund F14", "'0 M anbieten'")
setze("beziehungen", "antwort_weniger_nehmen", "Fund F14", "'Höchstens 0 M nehmen'")
setze("ruhm", "buch_da_bestseller buch_da_gut buch_da_normal buch_da_schlecht film_da_bestseller film_da_gut film_da_normal film_da_schlecht", "Fund F15", "das Urteil über den Verkauf wird gewürfelt, unabhängig vom Betrag, so entsteht 'verkauft sich ordentlich, 0 M'")
setze("geld", "er_buch_nicht_geliefert", "Fund F16", "kommt auch bei Exklusivvertrag und Film, spricht immer vom Buch")
setze("expeditionen", "frag_ihn", "Fund F17", "deutsch 'Fels etwa 1.5' mit Punkt")
# Verdacht und Vermerke
setze("geld", "er_bank_nein_raten", "Verdacht V2", "nennt nur die rückständigen Raten, liest sich wie die ganze Restschuld")
setze("beziehungen", "gekauft", "wohl", "nennt die Summe aller Raten, auch die eines früheren Kredits")
setze("expeditionen", "art_2 art_3 art_4 art_5", "wohl", "'für jeden' ist der Teamanteil, eigene Reise und Ausrüstung kommen dazu")
setze("expeditionen", "traeger_mehr", "wohl", "nennt die Summe des Teams und sagt das auch, der Anteil wird nicht genannt")
setze("expeditionen", "antrag_ja frage_antrag umgebucht", "wohl", "kann 0 M und 0 Monate nennen, die Zahl stimmt, der Satz wirkt leer")

setze("rueckblick", "geld schulden", "stimmt", "an 143 Monaten nachgerechnet: Kontoänderung gleich eingenommen minus ausgegeben")

n = collections.Counter(); ungleich = []
with open(os.path.join(hier, "liste3.tsv"), "w", encoding="utf-8") as f:
    f.write("Schlüssel\tStelle\tbeim Spielen gezeigt\tZahlfelder\tErgebnis\tVermerk\tSatz deutsch\tSatz englisch\n")
    for r in rows:
        k = r[0]; ph = set(re.findall(r"\{([a-z_0-9]+)\}", r[3]))
        if not ph & ZAHL: continue
        de, en = texte["de"].get(k, r[3]), texte["en"].get(k, "")
        a, b = set(re.findall(r"\{([a-z_0-9]+)\}", de)), set(re.findall(r"\{([a-z_0-9]+)\}", en))
        if a != b: ungleich.append((k, a, b))
        art, text = ergebnis.get(k, ("stimmt", "Zahl mit der Rechnung im Programm verglichen"))
        n[art.split()[0]] += 1; n["alle"] += 1; n["gezeigt"] += 1 if gezeigt[k] else 0
        f.write("\t".join([k, r[2].split(";")[0].split("/")[-1], str(gezeigt[k]), ",".join(sorted(ph & ZAHL)), art, text, de, en]) + "\n")
fehlt = [k for k in ergebnis if k not in {r[0] for r in rows}]
print(dict(n)); print("Zahlfelder ungleich deutsch und englisch:", len(ungleich))
for x in ungleich: print("  ", x)
print("Vermerke ohne Satz:", fehlt)
