using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;

namespace MountainMaster.Tests.Karriere.Ruhm;

/// <summary>Die Probe am Ende des Auftrags: 50 Jahre ohne Spieler. Läuft nur, wenn man sie ausdrücklich will, und prüft nichts, sie zeigt nur.</summary>
public static class FuenfzigJahre
{
    [Pruefung]
    public static void Fuenfzig_Jahre_ohne_Spieler()
    {
        if (Environment.GetEnvironmentVariable("MM_RUHMPROBE") is not { } s) throw new PruefungFaelltAus("nur mit MM_RUHMPROBE=1, die Zahl ist die Welt"); var k = Weltprobe.Neu(1000, int.Parse(s)); var i = System.Globalization.CultureInfo.InvariantCulture;
        var halb = new List<int>(); var rente = new List<int>(); int comeback = 0, preis = 0, halle = 0, bruch = 0; k.Verteiler.Hoere("probe", (KarriereGeaendert m) => { if (m.Neu == Karrierestand.Aktiv) comeback++; else (m.Neu == Karrierestand.Halbrente ? halb : rente).Add(k.Bestand.Alter(m.Wer)); });
        k.Verteiler.Hoere("probe", (Geehrt m) => { if (m.Ehrung == "preis") preis++; else halle++; }); k.Verteiler.Hoere("probe", (GegenRechteVeroeffentlicht _) => bruch++); string Name(int w) => k.Bestand.Finde(w)?.Name ?? "?"; string Berg(string z) => k.Regeln.Berge.Finde(z)?.Name ?? z; var arten = new Dictionary<Chronikart, int>(); int tote = 0; k.Verteiler.Hoere("probe", (Gestorben m) => { if (m.Art is Todesart.AmBerg or Todesart.Verschollen) tote++; });
        k.Verteiler.Hoere("probe", (RekordGeschafft m) =>
        {
            var e = m.Eintrag; arten[e.Art] = arten.GetValueOrDefault(e.Art) + 1; var b = k.Regeln.Berge.Finde(e.Ziel); bool gross = e.Art == Chronikart.Sammelziel || e.Art is not (Chronikart.HoechsterPunkt or Chronikart.Schnellste or Chronikart.NeueRoute) && (b?.Hoehe >= 8000 || b?.Name is "Eiger" or "Matterhorn" or "Grandes Jorasses" or "Cerro Torre");
            if (gross) Console.WriteLine($"  {e.Tag:yyyy}: {(e.Art == Chronikart.Sammelziel ? e.Route : e.Art + " " + Berg(e.Ziel))}, {string.Join(", ", e.Wer.Take(4).Select(Name))}{(e.Wer.Count > 4 ? " +" + (e.Wer.Count - 4) : "")}");
        });
        foreach (int jahr in new[] { 1973, 1983, 1993, 2003, 2013 })
        {
            Weltprobe.Laufe(k, new DateOnly(jahr, 1, 1)); var l = k.Bestand.Lebende.Select(m => m.Nummer).ToArray(); var alle = k.Ruhm.Buecher();
            Console.WriteLine($"== {jahr}: {l.Length} leben, {tote} am Berg gestorben. Vorn in der Szene: " + string.Join("; ", l.OrderByDescending(k.Ruhm.Ansehen).Take(5).Select(w => $"{Name(w)} ({k.Bestand.Alter(w)}) {k.Ruhm.Ansehen(w):0}")));
            Console.WriteLine("   Berühmt: " + string.Join("; ", l.OrderByDescending(k.Ruhm.Ruhm).Take(5).Select(w => $"{Name(w)} {k.Ruhm.Ruhm(w):0}")) + $". Ab Ruhm 300: {l.Count(w => k.Ruhm.Ruhm(w) >= 300)}, ab 2.000: {l.Count(w => k.Ruhm.Ruhm(w) >= 2000)}");
            Console.WriteLine($"   Bücher {alle.Count(b => !b.Film)}, Filme {alle.Count(b => b.Film)}, Bestseller {alle.Count(b => b.Ankommen >= 3)}, im Schnitt {(alle.Count > 0 ? alle.Average(b => b.Einnahmen) : 0).ToString("0", i)} M. Gegen die Absprache {bruch}. Profis {l.Count(w => k.Geld.Beruf(w) == Berufe.Profi)}");
            Console.WriteLine($"   Halbrente {l.Count(w => k.Ruhm.Stand(w) == Karrierestand.Halbrente)}, Rente {l.Count(w => k.Ruhm.Stand(w) == Karrierestand.Rente)}, ruhiger {l.Count(w => k.Ruhm.Einstellung(w) == Einstellung.Ruhiger)}. In diesem Jahrzehnt: Halbrente {halb.Count} (Mitte {Mitte(halb)}), Rente {rente.Count} (Mitte {Mitte(rente)}), Comeback {comeback}. Hall of Fame {halle}, Preis {preis}"); halb.Clear(); rente.Clear(); comeback = 0;
        }
        Console.WriteLine("  Einträge: " + string.Join(", ", arten.OrderByDescending(a => a.Value).Select(a => $"{a.Key} {a.Value}")) + $", Touren und Rekorde in der Chronik {k.Ruhm.ChronikAnzahl}");
    }
    private static int Mitte(List<int> l) => l.Count == 0 ? 0 : l.Order().ElementAt(l.Count / 2);
}
