using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.Rettung;

/// <summary>RETTUNG Punkt 2: Festsitzen, mit und ohne Seil, für den Spieler und alle anderen.</summary>
public static class FestsitzenTests
{
    private const string Frei = "Freerider";
    /// <summary>Mitten in der Wand, die nächste Stelle ist schwer. Auf einem Absatz oder an kleinen Griffen.</summary>
    internal static int Wo(Gelaende g, Weg w, bool band) { for (int i = w.Stellen.Count / 3; i < w.Stellen.Count; i++) if (w.Stellen[i].Klettern && w.Stellen[i].Wert >= 7 && (band ? w.Stellen[i - 1].Ort >= 0 && g.Steil[w.Stellen[i].FeldVon] >= 35 && (g.Lager[w.Stellen[i].FeldVon] < 1 || g.Steil[w.Stellen[i].FeldVon] >= 60) : w.Stellen[i - 1].Ort < 0 && g.Steil[w.Stellen[i].FeldVon] >= 70)) return i; throw new InvalidOperationException("keine Stelle " + band); }

    [Pruefung("test")]
    public static void Auf_einem_Band_steht_man_Stunden_an_kleinen_Griffen_Minuten()
    {
        foreach (bool band in new[] { true, false })
        {
            int gerettet = 0, tot = 0, selbst = 0; double steht = 0; const int N = 12;
            for (int s = 0; s < N; s++)
            {
                using var l = Wand.Stelle(Ort.Yosemite, Frei, 2010, 300 + s, 1, false, (g, w) => Wo(g, w, band), koennen: 5, weise: Spielweise.Selbst); var ich = l.Gruppe.Leute[0];
                // Er ruft um Hilfe, sobald er kann, und bleibt dabei, bis jemand kommt oder er nicht mehr stehen kann
                bool gerufen = false; l.Laufe(q => q.Moeglich.ToList().FindIndex(m => m.Was == Nothandlung.Signale), f => { int i = f.Moeglich.ToList().FindIndex(m => m.Art == Was.Rufen); if (i >= 0) gerufen = true; return i >= 0 ? i : f.Rat.Nr; }, bis: () => l.Gruppe.Not?.StehtBis is not null);
                if (l.Gruppe.Not is not { StehtBis: { } bis }) { Console.WriteLine("       " + l.Kurz); continue; } steht += (bis - l.Gruppe.Jetzt).TotalHours; Ist.Wahr(gerufen || l.Gruppe.Not.Art == Notart.Haengt, "er hat gerufen"); l.Laufe(q => q.Moeglich.ToList().FindIndex(m => m.Was == Nothandlung.Signale), f => Math.Max(0, f.Moeglich.ToList().FindIndex(m => m.Art == Was.Rufen)));
                if (!ich.Lebt) tot++; else if (l.Hat("berg.gerettet") > 0) gerettet++; else selbst++; if (s < 2) Console.WriteLine("       " + l.Kurz);
            }
            Ist.Wahr(band ? steht / N is > 5 and < 20 : steht / N is > .1 and < .7, "wie lange er steht"); Ist.Wahr(band ? gerettet >= N * .7 : tot >= N * .7, "auf dem Band kommt der Hubschrauber rechtzeitig, an kleinen Griffen nicht");
            Console.WriteLine($"       {(band ? "Band" : "kleine Griffe")}: steht im Mittel {steht / N:0.00} h, geholt {gerettet}, abgestürzt {tot}, selbst weg {selbst} von {N}");
        }
    }

    /// <summary>Alle anderen haben dieselbe Lage. Sie wagen es, wenn niemand rechtzeitig kommt, und warten sonst.</summary>
    [Pruefung("test")]
    public static void Andere_entscheiden_mit_denselben_Zahlen()
    {
        foreach (var (band, jahr) in new[] { (true, 2010), (false, 2010), (true, 1965), (false, 1965) })
        {
            int geholt = 0, tot = 0, oben = 0, unten = 0, fest = 0; const int N = 12;
            for (int s = 0; s < N; s++)
            {
                using var l = Wand.Stelle(Ort.Yosemite, Frei, jahr, 300 + s, 1, false, (g, w) => Wo(g, w, band), koennen: 5); var er = l.Gruppe.Leute[0]; l.Laufe(); if (l.Hat("berg.sitzt_fest") > 0) fest++;
                if (!er.Lebt) tot++; else if (l.Hat("berg.gerettet") > 0) geholt++; else if (l.Gruppe.WarOben) oben++; else unten++; if (s == 0) Console.WriteLine("       " + l.Kurz);
            }
            Ist.Gleich(N, fest, "sie sitzen fest"); if (band && jahr == 2010) Ist.Wahr(geholt >= N * .7, "er wartet auf den Hubschrauber"); else Ist.Gleich(0, geholt, "dort kommt keiner rechtzeitig");
            Console.WriteLine($"       {(band ? "Band" : "kleine Griffe")} {jahr}: festgesessen {fest}, geholt {geholt}, abgestürzt {tot}, oben {oben}, unten {unten} von {N}");
        }
    }
}
