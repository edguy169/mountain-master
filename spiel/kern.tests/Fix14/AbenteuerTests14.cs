using MountainMaster.Kern;
using MountainMaster.Kern.Abenteuer;
using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Tests.Fix14;

/// <summary>FIX-14 B, die Punkte zum Abenteuer.</summary>
public static class Abenteuer14Tests
{
    /// <summary>Punkte 36 und 54: Sand gibt es nur in der Wüste, den Schlitten nur, wo einer dabei ist, und ein Wegstück steht nie im Satz wie ein Ort.</summary>
    [Pruefung] public static void Saetze_passen_zu_Gegend_Schlitten_und_Ort()
    {
        using var k = KletterHilfe.Neu(5); Tests.Abenteuer.Abenteuerlauf.BrauchtKarten(k); int saetze = 0, orte = 0, wege = 0; foreach (var a in k.Abenteuerregeln.Alle) for (int i = 0; i < 4; i++)
        {
            var t = Tests.Abenteuer.Abenteuerlauf.Starte(k, a.Ziel, 3 + i, i, i % 2 == 0 ? 1963 : null, 1 + i); var erz = new Abenteuererzaehler(k, t, t.Gruppen[0].Leute[0].Nummer); wege += t.Karte.Orte.Count(o => Abenteuererzaehler.IstWeg(o.Name));
            while (!t.Fertig)
            {
                t.Tag(); foreach (var e in t.Ereignisse)
                {
                    if (erz.Waehle(e) is not { } s) continue; saetze++; string text = Abenteuererzaehler.Lies(k, t.Karte, s); string gegend = Abenteuererzaehler.Gegend(a, t.Boden(t.Karte.AbschnittBei(e.Km)));
                    if (gegend != "wueste" && e.Kennung != "abenteuer.tag_eis" && !text.Contains("eyes are full of sand")) Ist.Wahr(!text.Contains(" sand", StringComparison.OrdinalIgnoreCase), $"{a.Ziel}, {gegend}: {text}"); if (gegend is not ("eis" or "packeis")) Ist.Wahr(!System.Text.RegularExpressions.Regex.IsMatch(text, "\\bsled"), $"{a.Ziel}, {gegend}: {text}");
                    if (s.Werte.TryGetValue("ort", out var nr)) { orte++; string name = t.Karte.Orte[int.Parse(nr)].Name; Ist.Wahr(!System.Text.RegularExpressions.Regex.IsMatch(name, "^(Anstieg|Aufstieg|Abstieg|Querung)"), $"{a.Ziel}: „{name}“ steht wie ein Ort im Satz"); }
                }
                t.Ereignisse.Clear();
            }
        }
        Console.WriteLine($"     {saetze} Sätze, {orte} mit Ort, {wege} Wegstücke unter den Orten"); Ist.Wahr(saetze > 500 && orte > 20, "zu wenig gelesen");
    }
    /// <summary>Punkt 24: Will der Spieler weiter und die anderen nicht, steht da, wer warum umkehren will, und er kann allein weitergehen. Aufgegeben wird nicht über seinen Kopf hinweg.</summary>
    [Pruefung] public static void Ueberstimmt_wird_nicht_ohne_Frage()
    {
        using var k = KletterHilfe.Neu(6); Tests.Abenteuer.Abenteuerlauf.BrauchtKarten(k); int gefragt = 0, mit = 0, allein = 0; foreach (var a in k.Abenteuerregeln.Alle) for (int i = 0; i < 6; i++)
        {
            var t = Tests.Abenteuer.Abenteuerlauf.Starte(k, a.Ziel, 3, 40 + i, null, 2 + i % 3, true); Rettung.Wand.Setze(t.Gruppen[0], "Rationen", t.Gruppen[0].Rationen * .45); var ich = t.Gruppen[0].Leute.First(l => l.Spieler);
            for (int n = 0; n < 400 && !t.Fertig && ich.Lebt; n++)
            {
                var g = t.Gruppen.First(x => x.Leute.Contains(ich)); if (!g.Aktiv) break; bool vorher = g.GibtAuf;
                if (t.Frage is { } f)
                {
                    int nr = f.Wahlen.ToList().FindIndex(w => w.Tat == Abenteuertat.Weiter);
                    if (f.Anlass == Lagenart.Uneinig) { gefragt++; Ist.Wahr(f.Wer != ich.Nummer && f.Worum is { } w && k.Texte.Gibt(w), "es steht da, wer und warum"); nr = i % 2; if (nr == 0) mit++; else allein++; t.Antworte(nr); g = t.Gruppen.First(x => x.Leute.Contains(ich)); if (t.Frage is null) Ist.Gleich(nr == 0, g.GibtAuf, "danach geschieht, was er gewählt hat"); continue; }
                    if (nr < 0) { t.Antworte(f.Rat); continue; } t.Antworte(nr); g = t.Gruppen.First(x => x.Leute.Contains(ich)); Ist.Wahr(vorher || !g.GibtAuf || t.Frage is not null, $"{a.Ziel} {i}: weiter gewählt und doch aufgegeben"); continue;
                }
                t.Tag();
            }
        }
        Console.WriteLine($"     {gefragt} Mal überstimmt, {mit} Mal mitgegangen, {allein} Mal allein weiter"); Ist.Wahr(mit > 0 && allein > 0, "kam nicht vor");
    }
}
