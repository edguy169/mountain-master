using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;

namespace MountainMaster.Tests.Karriere.Fix10;

/// <summary>Drei Welten mit 1.000 Leuten von 1963 bis Ende 1985, gezählt wie in RED3-K. Dauert Minuten, deshalb nur mit MM_DREIWELTEN=1, 2 oder 3 (die dritte mit Spieler).</summary>
public static class DreiWelten
{
    private sealed class Ohr : Thema { public override string Kennung => "ohr"; public readonly SortedDictionary<string, int> Zahl = new(StringComparer.Ordinal); protected override void Verbinde() => Auf<Meldung>(Zaehle); private void Zaehle(Meldung m) { string n = m.GetType().Name; Dazu(n); foreach (var p in m.GetType().GetProperties()) if (p.PropertyType.IsEnum) Dazu(n + "/" + p.GetValue(m)); if (m is Gestorben g) Dazu("Gestorben/" + g.Art); } private void Dazu(string n) => Zahl[n] = Zahl.GetValueOrDefault(n) + 1; }

    [Pruefung]
    public static void Was_in_dreiundzwanzig_Jahren_vorkommt()
    {
        if (Environment.GetEnvironmentVariable("MM_DREIWELTEN") is not { } s) throw new PruefungFaelltAus("nur mit MM_DREIWELTEN=1, 2 oder 3"); int nr = int.Parse(s); Ohr? o = null; var k = Weltprobe.Neu(1000, nr, Themenwahl.Echt.Und(() => o = new Ohr()), nr == 3); double sek = 0, laengste = 0; var doppelt = 0;
        while (k.Heute < new DateOnly(1986, 1, 1)) { double w = Weltprobe.Laufe(k, k.Heute.AddDays(7)); sek += w; laengste = Math.Max(laengste, w); if (k.Heute.Day <= 7) foreach (var p in k.Bestand.Lebende) if (k.Fahrten.Von(p.Nummer).Count(f => f.Laeuft) > 1) doppelt++; }
        Console.WriteLine(FormattableString.Invariant($"  Welt {nr}: {sek:0} s, längste Woche {laengste:0.00} s, doppelt unterwegs {doppelt}, am Ende leben {k.Bestand.Lebende.Count()}, Stand {Weltprobe.Stand(k).Length / 1024} KB")); foreach (var (n, z) in o!.Zahl) Console.WriteLine($"  {n} {z}");
        var l = k.Bestand.Lebende.Where(p => p.Art == Personenart.Kletterer && p.Nummer != k.Spieler).Select(p => p.Kletterer).ToArray(); for (int f = 0; f < Begriffe.AnzahlFaehigkeiten; f++) Console.WriteLine(FormattableString.Invariant($"  Schnitt {(Faehigkeit)f} {l.Average(x => x[(Faehigkeit)f]):0.00}"));
        Ist.Gleich(0, doppelt, "niemand ist auf zwei Fahrten gleichzeitig");
    }
}
