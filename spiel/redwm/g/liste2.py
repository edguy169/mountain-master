"""Liste 2, Sätze (Art 29, 20, 9): eine Zeile je Satz aus den Textdateien, mit Stelle im Programm, ob er beim Durchspielen kam, und Ergebnis.
Ergebnis "stimmt" heißt: Satz neben seiner Bedingung im Programm gelesen und dabei nichts gefunden. Nur die Funde sind nachgestellt (red ziel).
Aufruf: python3 liste2.py [Ordner mit les_*.json]   (schreibt liste2.tsv)"""
import glob, json, os, sys, collections
hier = os.path.dirname(os.path.abspath(__file__)); lauf = sys.argv[1] if len(sys.argv) > 1 else "/tmp/redwm_lauf"
rows = [l.rstrip("\n").split("\t") for l in open(os.path.join(hier, "stellen.tsv"), encoding="utf-8")]
def k(s): return s if "." in s else "karriere_" + s
gezeigt = collections.Counter(); laeufe = 0
for f in sorted(glob.glob(os.path.join(lauf, "les_*.json"))):
    laeufe += 1
    for key, v in json.load(open(f, encoding="utf-8"))["texte"].items(): gezeigt[k(key.lstrip("@"))] += v["zahl"]
def alle(thema, namen): return ["karriere_%s.%s" % (thema, n) for n in namen.split()]
# Schlüssel -> Ergebnis. "nachgestellt" steht nur bei Sätzen, die im Lauf so erschienen sind, sonst "wohl auch" (gleiche Bauart, nicht nachgestellt).
E = {}
def setze(keys, text):
    for x in keys: E[x] = text
setze(alle("beziehungen", "frage_hochzeit hochzeit_gross frage_hingehalten"), "Fund F1 (Einzahl), nachgestellt")
setze(alle("geld", "fehlt_verwarnung"), "Fund F1 (Einzahl), nachgestellt")
setze(alle("geld", "fehlt_nurderlohn fehlt_spruch frage_arbeit frage_geldsorgen frage_auftritt") + alle("expeditionen", "frage_fehlt frage_antrag leer_spaet leer_leute ohne_gehen amt_hoert erwischt") + alle("ruhm", "news_beben news_beben_tote news_beben_vermisst news_beben_beides frage_lesung_buch"), "Verdacht F1 (kann bei 1 falsch klingen, nicht nachgestellt)")
setze(alle("beziehungen", "bekannte_profi"), "Fund F2, nachgestellt")
setze(alle("expeditionen", "frage_strafe"), "Fund F3, nachgestellt")
setze(alle("beziehungen", "frage_mitkommen_berg"), "Fund F4, nachgestellt")
setze(alle("beziehungen", "wort_gebrochen"), "Fund F5 (Er bei Frauen), nachgestellt")
setze(alle("beziehungen", "traut_2") + alle("expeditionen", "will_geld_blufft hat_kein_geld leiter_nein_koennen frage_anschreiben eigenes_team eigenes_team_nein macht_nicht_heimlich"), "wohl auch F5 (Er bei Frauen), aus Satz und Programm, nicht nachgestellt")
setze(alle("expeditionen", "leiter_nein_geld"), "Fund F6, nachgestellt")
setze(alle("kindheit", "eigene_nicht"), "Fund F7, nachgestellt")
setze(alle("expeditionen", "satz einladung sagt_ab_weil frage_art"), "Fund F8 (bleibt in der alten Sprache), nachgestellt")
setze(alle("expeditionen", "mit_dabei"), "Fund F1 (Einzahl), nachgestellt auf Englisch")
setze(alle("expeditionen", "platz_verloren platz_verloren_grund"), "Verdacht F1 (ein Name, Satz in Mehrzahl)")
setze(alle("expeditionen", "neue_sperre"), "Verdacht V1 (Gebühr kommt laut Programm nicht zurück)")
unbekannt = [x for x in E if x not in {r[0] for r in rows}]
assert not unbekannt, unbekannt
with open(os.path.join(hier, "liste2.tsv"), "w", encoding="utf-8") as f:
    f.write("Schlüssel\tStelle\tbeim Spielen gezeigt\tErgebnis\tSatz\n")
    for r in rows: f.write("%s\t%s\t%d\t%s\t%s\n" % (r[0], r[2].split(";")[0], gezeigt[r[0]], E.get(r[0], "stimmt"), r[3]))
z = collections.Counter(v.split()[0] for v in (E.get(r[0], "stimmt") for r in rows))
print(len(rows), "Sätze;", dict(z), ";", sum(1 for r in rows if gezeigt[r[0]]), "beim Spielen gezeigt in", laeufe, "Läufen")
