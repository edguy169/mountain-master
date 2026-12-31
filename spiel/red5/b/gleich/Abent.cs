using MountainMaster.Kern;
using Kern = MountainMaster.Kern;
using MountainMaster.Kern.Abenteuer;
using MountainMaster.Tests.Abenteuer;

// Dasselbe Abenteuer mit derselben Saat: erste Figur einmal als Spieler (Antwort immer der Rat), einmal als anderer
static class AbGleich
{
    public record Erg(int Am, int Tot, int Gerettet, int Tage, bool IchAm, bool IchTot, int Fragen, string Spur);
    public static Erg Eine(Spielkern k, string ziel, int koennen, int nr, int leute, bool spieler)
    {
        var t = Abenteuerlauf.Starte(k, ziel, koennen, nr, null, leute, spieler); int fragen = 0, ich = t.Gruppen[0].Leute[0].Nummer; var spur = new List<string>();
        while (!t.Fertig && t.TagNr < 3000) { if (t.Frage is { } f) { fragen++; t.Antworte(f.Rat); } else t.Tag(); if (t.Frage is null && t.Tage.Count > 0) { var g = t.Tage[^1]; spur.Add($"{t.TagNr}:{g.Tat}:{g.BisKm:0.0}"); } t.Ereignisse.Clear(); }
        var alle = t.Gruppen.SelectMany(g => g.Leute).ToArray(); var m = alle.First(l => l.Nummer == ich);
        var r = new Erg(t.AmZiel.Count, alle.Count(l => !l.Lebt), t.Gruppen.Where(g => g.Stand == Abenteuerstand.Gerettet).Sum(g => g.Lebende.Count()), t.TagNr, t.AmZiel.ContainsKey(ich), !m.Lebt, fragen, string.Join(" ", spur.Distinct()));
        k.BeendeAbenteuer(); return r;
    }
    public static void Spur(string kurz, int koennen, int nr, int leute)
    {
        var e = new Erg[2]; for (int i = 0; i < 2; i++) { using var k = MountainMaster.Tests.KletterHilfe.Neu(7); e[i] = Eine(k, k.Abenteuerregeln.Alle.First(a => a.Kurz == kurz).Ziel, koennen, nr, leute, i == 1); }
        var x = e[0].Spur.Split(' '); var y = e[1].Spur.Split(' '); int d = 0; while (d < Math.Min(x.Length, y.Length) && x[d] == y[d]) d++;
        Console.WriteLine($"erster Unterschied ohne: {string.Join(" ", x.Skip(d).Take(4))} | mit: {string.Join(" ", y.Skip(d).Take(4))}\nohne: am Ziel {e[0].Am} tot {e[0].Tot} gerettet {e[0].Gerettet} Tage {e[0].Tage}\nmit: am Ziel {e[1].Am} tot {e[1].Tot} gerettet {e[1].Gerettet} Tage {e[1].Tage}");
    }
    public static void Brille(int seeds)
    {
        int n = 0, leute = 0, brille = 0, hand = 0, blind = 0, tage = 0;
        using var k0 = MountainMaster.Tests.KletterHilfe.Neu(7); foreach (var a in k0.Abenteuerregeln.Alle) foreach (int p in new[] { 5, 8 }) for (int nr = 0; nr < seeds; nr++)
        {
            using var k = MountainMaster.Tests.KletterHilfe.Neu(7); var t = Abenteuerlauf.Starte(k, a.Ziel, p, nr, null, 4, false); var schon = new HashSet<(int, int)>();
            while (!t.Fertig && t.TagNr < 3000) { if (t.Frage is { } f) t.Antworte(f.Rat); else t.Tag(); t.Ereignisse.Clear(); foreach (var l in t.Gruppen.SelectMany(g => g.Leute)) { if (l.Koerper.BrilleWeg) schon.Add((l.Nummer, 0)); if (l.Koerper.HandschuhWeg) schon.Add((l.Nummer, 1)); if (l.Koerper.Leiden.Any(x => x.Art == MountainMaster.Kern.Zustandsart.Schneeblindheit)) schon.Add((l.Nummer, 2)); } }
            n++; leute += 4; tage += t.TagNr - 1; brille += schon.Count(x => x.Item2 == 0); hand += schon.Count(x => x.Item2 == 1); blind += schon.Count(x => x.Item2 == 2); k.BeendeAbenteuer();
        }
        Console.WriteLine($"Abenteuer {n}, Leute {leute}, Gruppentage {tage}: Brille weg {brille}, Handschuh weg {hand}, schneeblind {blind}");
    }
    // Angezeigte Tage bei "Weiter" gegen die Tage bis zum Ziel, wenn man danach immer dem Rat folgt
    public static void Zeiten(int seeds, int leute)
    {
        using var k0 = MountainMaster.Tests.KletterHilfe.Neu(7); var alle = new List<double>(); var heraus = new List<double>();
        foreach (var a in k0.Abenteuerregeln.Alle)
        {
            var q = new List<double>(); var roh = new List<(double, int)>();
            foreach (int p in new[] { 5, 8 }) for (int nr = 0; nr < seeds; nr++)
            {
                using var k = MountainMaster.Tests.KletterHilfe.Neu(7); var t = Abenteuerlauf.Starte(k, a.Ziel, p, nr, null, leute, true); int ich = t.Gruppen[0].Leute[0].Nummer; (double Tage, int Tag)? erst = null;
                while (!t.Fertig && t.TagNr < 3000) { if (t.Frage is { } f) { var w = f.Wahlen.FirstOrDefault(x => x.Tat == Abenteuertat.Weiter); if (w != null && erst is null) erst = (w.Tage, t.TagNr); t.Antworte(f.Rat); } else t.Tag(); t.Ereignisse.Clear(); }
                if (erst is { } e && t.AmZiel.ContainsKey(ich)) { double echt = t.TagNr - e.Tag; q.Add(echt / e.Tage); alle.Add(echt / e.Tage); roh.Add((e.Tage, (int)echt)); }
                k.BeendeAbenteuer();
            }
            q.Sort(); if (q.Count > 0) Console.WriteLine($"{a.Kurz}: n {q.Count}, echt/angezeigt Mitte {q[q.Count / 2]:0.00}, von {q[0]:0.00} bis {q[^1]:0.00}; Beispiel angezeigt {roh[0].Item1:0} echt {roh[0].Item2}");
        }
        alle.Sort(); Console.WriteLine($"GESAMT Leute {leute}: {alle.Count} Vergleiche, Mitte {alle[alle.Count / 2]:0.00}, ein Zehntel unter {alle[alle.Count / 10]:0.00}, ein Zehntel über {alle[alle.Count * 9 / 10]:0.00}, mehr als 20 % länger: {alle.Count(x => x > 1.2)}");
    }
    public static void Reihe(int seeds, int leute)
    {
        var s = new double[2, 4]; int n = 0, gleich = 0;
        using var k0 = MountainMaster.Tests.KletterHilfe.Neu(7); foreach (var a in k0.Abenteuerregeln.Alle) foreach (int p in new[] { 5, 8 }) for (int nr = 0; nr < seeds; nr++)
        {
            var spur = new string[2];
            for (int i = 0; i < 2; i++)
            {
                using var k = MountainMaster.Tests.KletterHilfe.Neu(7); int j = a.VergleichJahr; var team = Abenteuerlauf.Team(k, p, leute, j, false); if (i == 1) team = team.Reverse().ToArray();
                var t = k.BeginneAbenteuer(a.Ziel, Kern.Abenteuer.Abenteuerregeln.Los(a, j).AddDays(nr % 11 - 5), team, saat: 1000 + nr);
                var sb = new System.Text.StringBuilder(); while (!t.Fertig && t.TagNr < 3000) { t.Tag(); if (t.Tage.Count > 0) sb.Append($"{t.Tage[^1].Tat}{t.Tage[^1].BisKm:0} "); t.Ereignisse.Clear(); }
                var alle = t.Gruppen.SelectMany(g => g.Leute).ToArray(); s[i, 0] += t.AmZiel.Count; s[i, 1] += alle.Count(l => !l.Lebt); s[i, 2] += t.Gruppen.Where(g => g.Stand == Kern.Abenteuer.Abenteuerstand.Gerettet).Sum(g => g.Lebende.Count()); s[i, 3] += t.TagNr; spur[i] = sb.ToString(); k.BeendeAbenteuer();
            }
            n++; if (spur[0] == spur[1]) gleich++;
        }
        Console.WriteLine($"Abenteuer {n} Paare, {leute} Leute: am Ziel {s[0, 0]}/{s[1, 0]}, Tote {s[0, 1]}/{s[1, 1]}, gerettet {s[0, 2]}/{s[1, 2]}, Tage {s[0, 3]}/{s[1, 3]}, gleicher Weg {gleich}");
    }
    public static void Lauf(int seeds, int leute, string nur)
    {
        int n = 0, anders = 0, fragen = 0, fehler = 0; var s = new int[2, 6];
        using var k0 = MountainMaster.Tests.KletterHilfe.Neu(7); var ziele = k0.Abenteuerregeln.Alle.Where(a => a.Kurz.Contains(nur)).Select(a => (a.Ziel, a.Kurz)).ToArray();
        foreach (var (ziel, kurz) in ziele)
        {
            int da = 0, d = 0; var z = new int[2, 3]; var beispiele = new List<int>();
            foreach (int p in new[] { 5, 8 }) for (int nr = 0; nr < seeds; nr++)
            {
                try
                {
                    var e = new Erg[2]; for (int i = 0; i < 2; i++) { using var k = MountainMaster.Tests.KletterHilfe.Neu(7); e[i] = Eine(k, ziel, p, nr, leute, i == 1); }
                    n++; da++; fragen += e[1].Fragen; if (e[0].Spur != e[1].Spur || e[0].Tot != e[1].Tot) { anders++; d++; if (beispiele.Count < 3) beispiele.Add(p * 1000 + nr); }
                    for (int i = 0; i < 2; i++) { var x = e[i]; s[i, 0] += x.Am; s[i, 1] += x.Tot; s[i, 2] += x.Gerettet; s[i, 3] += x.Tage; s[i, 4] += x.IchAm ? 1 : 0; s[i, 5] += x.IchTot ? 1 : 0; z[i, 0] += x.Am; z[i, 1] += x.Tot; z[i, 2] += x.IchTot ? 1 : 0; }
                }
                catch (Exception ex) { fehler++; Console.WriteLine($"FEHLER {kurz} {p} {nr}: {ex.GetType().Name} {ex.Message}"); }
            }
            Console.WriteLine($"{kurz}: Paare {da}, verschieden {d}, am Ziel ohne/mit {z[0, 0]}/{z[1, 0]}, Tote {z[0, 1]}/{z[1, 1]}, Figur 1 tot {z[0, 2]}/{z[1, 2]} {string.Join(",", beispiele)}"); Console.Out.Flush();
        }
        Console.WriteLine($"GESAMT Leute {leute}: Paare {n}, verschieden {anders}, Fragen {fragen}, Fehler {fehler}");
        for (int i = 0; i < 2; i++) Console.WriteLine($"  {(i == 0 ? "ohne Spieler" : "mit Spieler ")}: am Ziel {s[i, 0]}, Tote {s[i, 1]}, gerettet {s[i, 2]}, Tage {s[i, 3]}, Figur 1 am Ziel {s[i, 4]}, Figur 1 tot {s[i, 5]}");
    }
}
