"""Macht eine Kopie von spiel/ nach /tmp/redwmbau, setzt Zählmarken an jeden Text und legt die Prüfprogramme aus spiel/redwm/g/cs dazu. Am Spiel selbst wird nichts geändert."""
import os, shutil, subprocess, sys, glob, re
hier = os.path.dirname(os.path.abspath(__file__))
wurzel = os.path.abspath(os.path.join(hier, "..", "..", ".."))
ziel = os.environ.get("RED_ZIEL", "/tmp/redwmbau")
os.makedirs(ziel + "/spiel", exist_ok=True)
for teil in ("kern", "kern.tests", "fenster"):
    shutil.rmtree(f"{ziel}/spiel/{teil}", ignore_errors=True)
    shutil.copytree(f"{wurzel}/spiel/{teil}", f"{ziel}/spiel/{teil}", ignore=shutil.ignore_patterns("bin", "obj"))
os.makedirs(ziel + "/spiel/kern.tests/RedWM", exist_ok=True)
for f in glob.glob(hier + "/cs/*.cs"):
    shutil.copy(f, ziel + "/spiel/kern.tests/RedWM/")

def ersetze(datei, alt, neu):
    p = f"{ziel}/spiel/{datei}"
    s = open(p, encoding="utf-8-sig").read()
    assert alt in s, (datei, alt)
    open(p, "w", encoding="utf-8").write(s.replace(alt, neu, 1))

# Zählmarke: jeder Text, der gebaut oder geholt wird
ersetze("kern/Texte.cs", "public sealed record TextRef(string Schluessel, IReadOnlyDictionary<string, string> Werte)\n{",
    "public sealed record TextRef(string Schluessel, IReadOnlyDictionary<string, string> Werte)\n{\n    private readonly bool _red = RedMarke.Gebaut(Schluessel, Werte);")
ersetze("kern/Texte.cs", "/// <summary>\n/// Alle Texte, die man im Spiel sieht",
    "public static class RedMarke\n{\n    public static Action<string, IReadOnlyDictionary<string, string>>? Hoert;\n    public static bool Gebaut(string s, IReadOnlyDictionary<string, string> w) { Hoert?.Invoke(s, w); return true; }\n}\n\n/// <summary>\n/// Alle Texte, die man im Spiel sieht")
ersetze("kern.tests/Program.cs", 'case "tests": return Tests(Option("--filter"));',
    'case "tests": return Tests(Option("--filter"));\n        case "red": return MountainMaster.Tests.RedWM.Red.Lauf(args);')
# Haken an den Stellen, an denen der Spieler etwas zu sehen bekommt
ersetze("kern/Texte.cs", "public static Action<string, IReadOnlyDictionary<string, string>>? Hoert;",
    "public static Action<string, IReadOnlyDictionary<string, string>>? Hoert;\n    public static Action<string, TextRef>? Zeig;")
ersetze("kern/Karriere/Geruest/Fragen.cs", "_offen[f.Nr] = f;\n        if (!_k.Seiten.FragtSpieler)",
    "_offen[f.Nr] = f;\n        RedMarke.Zeig?.Invoke(\"frage\", text); foreach (var a in antworten) RedMarke.Zeig?.Invoke(\"antwort:\" + text.Schluessel, a);\n        if (!_k.Seiten.FragtSpieler)")
ersetze("kern/Karriere/Geruest/Karrierewelt.cs", "if (SpielerLebt && Kalender.HaeltBei(grund)) _halte.Add",
    "if (text is not null) RedMarke.Zeig?.Invoke(\"halt\", text);\n        if (SpielerLebt && Kalender.HaeltBei(grund)) _halte.Add")
ersetze("kern/Karriere/Geruest/Rueckblick.cs", "_zeilen.Add((_k.Heute, teil, text)); }", "{ _zeilen.Add((_k.Heute, teil, text)); RedMarke.Zeig?.Invoke(\"rueckblick\", text); } }")
ersetze("kern/Karriere/Beziehungen/Streit.cs", "_tagebuch.Add(new Tagebuchzeile(K.Heute, wer, MitNaehe(text, wer))); }",
    "_tagebuch.Add(new Tagebuchzeile(K.Heute, wer, MitNaehe(text, wer))); RedMarke.Zeig?.Invoke(\"tagebuch\", MitNaehe(text, wer)); }")

# Nur Mitschrift für Prüfbücher: welcher Vertrag beim Erscheinen noch da ist
ersetze("kern/Karriere/Ruhm/RuhmVermarktung.cs", "Mehr(wer, a.Fahrt, a.Was, V.Ankommen(mal) * halb); if (nr > 0)",
    "if (wer == K.Spieler && Environment.GetEnvironmentVariable(\"RED_MIT\") is not null) Console.WriteLine($\"MITBUCH {K.Heute:dd.MM.yyyy} fahrt {a.Fahrt} {a.Was} arbeit {a.Nr} seit {a.Seit:dd.MM.yyyy} vertragDerArbeit {a.Vertrag} nr {nr} geld {geld} offeneVertraege [{string.Join(\", \", K.Geld.Medienvertraege(wer).Select(m => $\"{m.Nr}:Fahrt{m.FahrtNr}:{m.Was}:{m.Vorschuss}M:bis{m.Frist:dd.MM.yyyy}\"))}] angebot {(K.Geld.BietetDanach(wer, Punkte(wer, a.Fahrt), film ? Medium.Film : Medium.Buch, MalWert(a.Fahrt, film)) is { } an ? an.Vorschuss : -1)}\");\n        Mehr(wer, a.Fahrt, a.Was, V.Ankommen(mal) * halb); if (nr > 0)")

r = subprocess.run(["dotnet", "build", "-c", "Release", ziel + "/spiel/kern.tests"], capture_output=True, text=True)
print("\n".join(l for l in r.stdout.splitlines() if "error" in l or "Warn" in l or "Error" in l)[-4000:])
sys.exit(r.returncode)
