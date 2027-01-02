using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Bewegung;

namespace MountainMaster.Tests.Welt;

/// <summary>WETTER Punkt 1: Der Wind, der beim Kletterer ankommt, macht Klettern schwerer und Gehen langsamer, und der Orkan wirft ihn am Grat um.</summary>
public static class WindAmKoerperTests
{
    /// <summary>Ein Wetter, in dem nur der Wind anders ist.</summary>
    private static void Blase(WeltAmBerg w, int kmh, bool gewitter = false) => w.Wetter.Regie = (_, _, _, s) => w.Wetter.Weniger(s with { Grad = -2, WindKmh = 2 * kmh, RegenMm = 0, SchneeCm = 0, Gewitter = gewitter, Nebel = false }, .5);

    [Pruefung]
    public static void Je_staerker_der_Wind_desto_schwerer_und_langsamer()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1985); var g = u.Welt.Gelaende; var r = u.Rechnung; var t = u.Welt.Talwind; var tag = new DateOnly(1985, 8, 5); var l = BewegungHilfe.Mensch(6, u.Welt.Jahr);
        int fels = BewegungHilfe.Feld(g, f => g.Fels[f] == 4 && g.Eis[f] == 0 && t.AmKletterer(g, f) == 1), weg = BewegungHilfe.Feld(g, f => Math.Max(g.Fels[f], g.Eis[f]) < 3 && t.AmKletterer(g, f) == 1), lee = BewegungHilfe.Feld(g, f => g.Fels[f] == 4 && g.Eis[f] == 0 && t.Seite(g, f) < 0 && !t.ImTal(g, f));
        var klettern = BewegungHilfe.An(g, fels); var gehen = BewegungHilfe.An(g, weg, 500, 0); (double Summe, double Geht, double Klettert, double Seil, double SeilGehen) Bei(int kmh) { Blase(u.Welt, kmh); var s = r.Summe(l, fels, tag, 12); return (s.Summe, r.GehStunden(l, gehen, tag, 12), r.KletterStunden(l, klettern, s, Seilart.Gesichert, tag, 12), r.FixseilStunden(l, klettern, tag, 12, false), r.FixseilStunden(l, gehen, tag, 12, true)); }
        var still = Bei(5); foreach (var (kmh, punkte, mal) in new[] { (20, 0.0, 1.0), (45, -.5, 1.15), (80, -1.5, 1.5), (120, -3.0, 2.0) })
        {
            var x = Bei(kmh); BewegungHilfe.Nahe(punkte, x.Summe - still.Summe, 1e-9, $"Klettern bei {kmh} km/h"); BewegungHilfe.Nahe(mal, x.Geht / still.Geht, 1e-9, $"Gehen bei {kmh} km/h"); BewegungHilfe.Nahe(mal, x.SeilGehen / still.SeilGehen, 1e-9, $"Gehen am Fixseil bei {kmh} km/h");
            Ist.Wahr(punkte == 0 ? x.Klettert == still.Klettert : x.Klettert > still.Klettert && x.Seil > still.Seil, $"Klettern dauert bei {kmh} km/h {(punkte == 0 ? "gleich" : "länger")}");
        }
        // Gewitter bleibt, wie es war, und zählt nicht zum Wind dazu
        double ruhig = r.Summe(l, fels, tag, 12).Summe; Blase(u.Welt, 5, true); BewegungHilfe.Nahe(still.Summe - 1.5, r.Summe(l, fels, tag, 12).Summe, 1e-9, "Gewitter"); Blase(u.Welt, 80, true); BewegungHilfe.Nahe(still.Summe - 1.5, r.Summe(l, fels, tag, 12).Summe, 1e-9, "Gewitter im Sturm");
        // Auf der geschützten Seite kommt halb so viel an: Aus dem Sturm wird kräftiger Wind
        Blase(u.Welt, 5); double a = r.Summe(l, lee, tag, 12).Summe; Blase(u.Welt, 80); BewegungHilfe.Nahe(-.5, r.Summe(l, lee, tag, 12).Summe - a, 1e-9, "Sturm auf der geschützten Seite"); Ist.Gleich(Windstufe.Sturm, r.V.Um(lee, tag, 12).Wind, "für alles andere bleibt es Sturm");
    }

    [Pruefung]
    public static void Der_Orkan_wirft_am_Grat_um()
    {
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1985); var g = u.Welt.Gelaende; var tag = new DateOnly(1985, 8, 5); var zwei = new[] { BewegungHilfe.Mensch(5, u.Welt.Jahr), BewegungHilfe.Mensch(5, u.Welt.Jahr) };
        int grat = BewegungHilfe.Feld(g, f => g.Grat[f] != 0 && u.Welt.Talwind.AmKletterer(g, f) == 1 && g.Fels[f] == 2 && g.Eis[f] < 3 && g.Spalten[f] == 0), flach = BewegungHilfe.Feld(g, f => g.Grat[f] == 0 && g.Steil[f] < 15 && Math.Max(g.Fels[f], g.Eis[f]) < 3);
        var st = BewegungHilfe.An(g, grat, 1000, 0); var eben = BewegungHilfe.An(g, flach, 1000, 0); var ohne = new Vorgehen { Seil = Seilart.OhneSeil }; double Sturz(Stelle s, int kmh, Vorgehen wie) { Blase(u.Welt, kmh); return u.Frage(zwei, s, wie, tag, 12).JeKletterer[0].Sturz; }
        Ist.Gleich(0.0, Sturz(st, 90, ohne), "im Sturm wirft es keinen um"); Ist.Gleich(0.0, Sturz(eben, 130, ohne), "auf flachem Boden fällt keiner hinunter"); double p = Sturz(st, 130, ohne), seil = Sturz(st, 130, new Vorgehen()); Ist.Wahr(p > 0 && p < .2 && seil > 0, $"am Grat schon ({p}, am Seil {seil})");
        // Gewürfelt kommt dasselbe heraus, wie man vorher sieht
        Blase(u.Welt, 130); var w = new Zufall("orkan"); int n = 30000, faellt = 0; bool grund = true; for (int i = 0; i < n; i++) { var e = u.Versuche(zwei, st, ohne, tag, 12, w); var un = e.Stuecke.Where(s => s.Kletterer == zwei[0].Wer.Nummer).SelectMany(s => s.Unfaelle).Where(x => x.Folge >= Unfallfolge.Schwer && x.Ursache == Unfallursache.Sturz).ToArray(); if (un.Length > 0) { faellt++; grund &= un.All(x => x.Grund == Sturzgrund.Ausgerutscht); } }
        double oft = (double)faellt / n; Ist.Wahr(grund, "als Ausrutscher"); BewegungHilfe.Nahe(p, oft, 5 * Math.Sqrt(p / n) + p * .1, "so oft wie vorhergesehen");
    }
}
