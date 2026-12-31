using MountainMaster.Kern;
using MountainMaster.Tests;

int Zahl(string n, int d) { int i = Array.IndexOf(args, "--" + n); return i >= 0 ? int.Parse(args[i + 1]) : d; }
Ort.Wurzel(".");
// wo noch zu P1-41: im Abenteuer "Umkehren" gewaehlt, gilt es?

    int gewaehlt = 0, ignoriert = 0, abenteuer = 0; var bsp = new List<string>();
    using var haupt = MountainMaster.Tests.KletterHilfe.Neu(7); var ziele = haupt.Abenteuerregeln.Alle.ToArray();
    for (int nr = Zahl("ab", 1); nr < Zahl("ab", 1) + Zahl("zahl", 60); nr++)
    {
        var a = ziele[nr % ziele.Length]; using var k = MountainMaster.Tests.KletterHilfe.Neu(nr);
        var t = MountainMaster.Tests.Abenteuer.Abenteuerlauf.Starte(k, a.Ziel, 2 + nr % 6, nr, leute: 3 + nr % 4, spieler: true); abenteuer++;
        while (!t.Fertig && t.TagNr < 400)
        {
            if (t.Frage is { } f)
            {
                int u = -1; for (int i = 0; i < f.Wahlen.Count; i++) if (f.Wahlen[i].Tat == MountainMaster.Kern.Abenteuer.Abenteuertat.Umkehren) u = i;
                var g = t.Gruppen[f.Gruppe]; bool schon = g.GibtAuf; if (u >= 0 && !schon) { gewaehlt++; t.Antworte(u); var meine = t.Gruppen.First(x => x.Leute.Any(l => l.Spieler)); if (!meine.GibtAuf) { ignoriert++; if (bsp.Count < 5) bsp.Add($"{a.Kurz} Saat {nr} Tag {t.TagNr}"); } } else t.Antworte(f.Rat);
            }
            else { int v = t.TagNr; t.Tag(); if (t.TagNr == v && t.Frage is null) break; }
        }
    }
    Console.WriteLine($"{abenteuer} Abenteuer: Umkehren gewaehlt {gewaehlt}, danach gibt meine Gruppe nicht auf {ignoriert}. {string.Join(" | ", bsp)}");
