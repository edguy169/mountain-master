using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests;
using MountainMaster.Tests.Karriere.Fern;
using MountainMaster.Tests.Eichen;
namespace Pruef;

// Dieselben Leute, verschiedene Routen, in der fernen Rechnung (so wie die anderen Kletterer im World Mode) und nah auf der Karte.
public static class Fernp
{
    public static void Lauf()
    {
        string gegend = Start.Opt("--gegend", "massiv_07_matterhorn"); int zahl = Start.Zahl("--zahl", 300); int jahr = Start.Zahl("--jahr", 1966); int monat = Start.Zahl("--monat", 8);
        using var haupt = Vergleich.Karte(gegend); var blatt = MountainMaster.Kern.Karriere.Fern.Etappenblaetter.Baue(haupt);
        if (Start.A.Contains("--werte")) { foreach (var r in blatt.Routen.Where(r => r.Felder.Length > 1)) Console.WriteLine($"WERT {r.Id} fels {r.WertFels} eis {r.WertEis}"); return; }
        foreach (var stufe in Start.Opt("--stufen", "6,8").Split(',').Select(int.Parse))
        foreach (var rid in Start.Opt("--routen", "ROUTE_MATTERHORN_H_RNLI_RIDGE,ROUTE_MATTERHORN_NORTH_FACE_SCHMID_ROUTE,ROUTE_MATTERHORN_ZMUTT_RIDGE,ROUTE_MATTERHORN_FURGGEN_RIDGE").Split(','))
        {
            var gruende = new Dictionary<string, int>(); int oben = 0, tote = 0; double std = 0, hoch = 0; var k = haupt; var enden = new Dictionary<string, int>();
            for (int i = 0; i < zahl; i++)
            {
                if (i % 10 == 0) { k = Vergleich.FuerBlatt(haupt, blatt, jahr, 5000 + i / 10); _ = k.Vorausschau; }
                k.VergissKoerper(); var route = k.Gelaende!.Route(rid)!;
                var w = new Zufall(Start.A.Contains("--gleich") ? $"p5|{i}" : $"p5|{stufe}|{i}"); var kartei = new Kartei(); var l = new Kletterer[2];
                for (int j = 0; j < 2; j++) { l[j] = NeuerKletterer.AusVorlage(haupt.Anlage, kartei, w, new Vorlage(Schwerpunkt.Allrounder, (Vorlagenstufe)stufe), jahr).Fertig(kartei, w); l[j].Nummer = 1_000_000 + i * 10 + j; }
                var tour = Vergleich.BeginneFern(k, l, route, new DateOnly(jahr, monat, 1 + (i % 28)), MountainMaster.Kern.Entscheiden.Zielgewicht.Normal, w); tour.Laufe(); var a = Vergleich.Werte(tour);
                if (a.Oben) oben++; else { var u = tour.Ereignisse.LastOrDefault(e => e.Kennung is "berg.umkehr" or "berg.umkehrzeit"); string g = u is null ? "ohne umkehr" : u.Kennung + " " + (u.Angaben is { } an && an.TryGetValue("grund", out var gr) ? gr.ToString() : ""); gruende[g] = gruende.GetValueOrDefault(g) + 1; } tote += a.Tote; std += a.Stunden; hoch += tour.Verlauf.Stuecke.Select(s => (double)s.HoechsterPunkt).DefaultIfEmpty(0).Max();
                Vergleich.BeendeFern(k, l);
            }
            Console.WriteLine($"FERN {rid,-45} stufe {stufe} {monat}/{jahr}: oben {100.0 * oben / zahl:0.0} %, Tote {100.0 * tote / (2 * zahl):0.00} %, Stunden {std / zahl:0.0}, hoechster {hoch / zahl:0}; nicht oben: {string.Join(", ", gruende.OrderByDescending(x => x.Value).Take(5).Select(x => x.Key + " " + x.Value))}");
        }
    }
}
