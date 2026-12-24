using System.Globalization;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Tests.Welt;

namespace MountainMaster.Tests;

/// <summary>Packliste wie in verfahren/spiel/packliste.py, dazu wer plant, wer was macht und wer führt wie in verfahren/spiel/leiten.py (S3.6).</summary>
public sealed class LagerProbe : IProbe
{
    public string Name => "lager";
    public string Grenze => "test";
    public string PythonSkript => "spiel/kern.tests/Lager/lager_probe.py";
    public string Referenz => "lager_referenz.json";
    public bool BrauchtNumpy => true;

    private static string Z(double x) => x.ToString("F1", CultureInfo.InvariantCulture);

    /// <summary>In der Vorlage heißen Fixseil und Abseilhaken wie die Teile selbst.</summary>
    private static JsonArray Kurz(Packergebnis p) => new((int)Math.Round(p.Stunden, MidpointRounding.ToEven), p.Naechte, Z(p.Preis), Z(p.Kg),
        Probenhilfe.Liste(p.Zeilen.Select(z => $"{z.Modell?.Id ?? z.Teil}|{z.Menge}|{Z(z.Preis)}|{Z(z.Kg)}|{(z.Reserve ? "True" : "False")}").OrderBy(x => x, StringComparer.Ordinal)));

    private static Packfeld Feld(Zufall r)
    {
        int fels = r.Random() < .5 ? (int)r.RandInt(1, 10) : 0, eis = r.Random() < .4 ? (int)r.RandInt(1, 8) : 0, steil = (int)r.RandInt(0, 90);
        double hoehe = r.RandInt(8, 120);
        int haken = fels > 0 ? (int)r.RandInt(0, 4) : 0, lager = (int)r.RandInt(0, 3), spalten = r.Random() < .2 ? (int)r.RandInt(0, 3) : 0;
        double stein = r.Random() < .3 ? .001 : 0; bool law = r.Random() < .2, schnee = r.Random() < .4;
        return new Packfeld(steil, hoehe, fels, eis, haken, lager, spalten, stein, law, schnee);
    }

    internal static Packfeld[] Kette(Kern.Welt.Gelaende g, Route route)
    {
        double vor = (double)g.Z[route.Felder[0]] - 15;
        return route.Felder.Select(f => { double h = Math.Max(8, g.Z[f] - vor); vor = g.Z[f]; return new Packfeld(g.Steil[f], h, g.Fels[f], g.Eis[f], g.Haken[f], g.Lager[f], g.Spalten[f], g.Stein[f]); }).ToArray();
    }

    public JsonObject Lauf(bool voll)
    {
        var packen = KletterHilfe.Kern.Lagerplaner.Packliste;
        var e = new JsonObject(); var r = new Zufall(3); var l = new JsonArray();
        for (int i = 0; i < 1500; i++)
        {
            int na = (int)r.RandInt(1, 25); var auf = new Packfeld[na]; for (int j = 0; j < na; j++) auf[j] = Feld(r);
            int nb = (int)r.RandInt(1, 15); var ab = new Packfeld[nb]; for (int j = 0; j < nb; j++) ab[j] = Feld(r);
            int art = (int)r.RandInt(0, 5), n = art < 2 ? 1 : (int)r.RandInt(2, 12);
            var k = new (double, double)[n]; for (int j = 0; j < n; j++) k[j] = (r.RandInt(1, 10), r.RandInt(1, 10));
            int jahr = (int)r.RandInt(1963, 2020); bool frei = r.Random() < .3, steckt = r.Random() < .2, lager = r.Random() < .2;
            l.Add((JsonNode)Kurz(packen.Baue(auf, ab, k, jahr, (Stil)art, frei, steckt, lager)));
        }
        e["packliste"] = l;
        var g = Probenhilfe.Gelaende(Ort.Yosemite);
        Packfeld[] Weg(string name) => Kette(g, g.Routen.First(x => x.Name == name));
        (double, double)[] Leute(int n, double fels) => Enumerable.Repeat((fels, 4.0), n).ToArray();
        var nose = Weg("The Nose"); var runter = Weg("East Ledges");
        e["the_nose"] = new JsonArray(Kurz(packen.Baue(nose, runter, Leute(2, 7), 1963)), Kurz(packen.Baue(nose, runter, Leute(4, 7), 1963, Stil.Selbststaendig)), Kurz(packen.Baue(nose, runter, Leute(2, 10), 2000, frei: true)), Kurz(packen.Baue(Weg("Freerider"), runter, Leute(1, 10), 2017, Stil.AlleinOhneSeil)));

        r = new Zufall(4); l = new JsonArray();
        for (int i = 0; i < 500; i++)
        {
            int n = (int)r.RandInt(2, 7); var gr = new Kletterer[n]; var schlecht = new bool[n];
            for (int q = 0; q < n; q++)
            {
                schlecht[q] = r.Random() < .2;
                gr[q] = new Kletterer { [Faehigkeit.Fuehrung] = (int)r.RandInt(1, 10), [Faehigkeit.Orientierung] = (int)r.RandInt(1, 10), [Faehigkeit.Risiko] = (int)r.RandInt(1, 10), [Faehigkeit.Ueberleben] = (int)r.RandInt(1, 10) };
            }
            var v = new double[n, n]; for (int a = 0; a < n; a++) for (int b = 0; b < n; b++) v[a, b] = r.RandInt(20, 100);
            bool lust = r.Random() < .8; int an = Lagerplaner.Anfuehrer(gr, (a, b) => v[a, b]);
            l.Add((JsonNode)new JsonArray(Lagerplaner.WerPlant(gr, 0, lust, schlecht[0]).ToString(CultureInfo.InvariantCulture), an < 0 ? "-" : an.ToString(CultureInfo.InvariantCulture), Lagerplaner.Aufgaben(gr) is var (x, y, z) ? $"{x}{y}{z}" : "-"));
        }
        e["ohne_chef"] = l;
        return e;
    }
}
