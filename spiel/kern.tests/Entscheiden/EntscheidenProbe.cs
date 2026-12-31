using System.Globalization;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Tests.Welt;

namespace MountainMaster.Tests.Entscheiden;

/// <summary>1.500 gewürfelte Gruppen und Lagen wie in verfahren/spiel/entscheiden.py (S4.1): Gefahr, Grenze, Wunsch, Stimme, Plan, wer mitgeht, helfen, teilen und zusammenschließen.</summary>
public sealed class EntscheidenProbe : IProbe
{
    public string Name => "entscheiden";
    public string Grenze => "test";
    public string PythonSkript => "spiel/kern.tests/Entscheiden/entscheiden_vergleich.py";
    public string Referenz => "entscheiden_referenz.json";
    public bool NurReferenz => true;

    internal static readonly Lazy<Entscheidung> Regeln = new(() => new Entscheidung(new Entscheidungsregeln(JahrTests.Daten["entscheiden_am_berg"])));
    private static readonly string[] Eig = "waghalsig vorsichtig stur ungeduldig wetteifernd unabhaengig teamspieler egoistisch geborener_anfuehrer konfliktscheu treu optimistisch pessimistisch selbstsicher unsicher starr mitfuehlend gefuehlskalt verantwortungsbewusst verantwortungslos ehrgeizig ohne_ehrgeiz stolz bescheiden entschlossen unentschlossen kontrollierend gelassen gesellig misstrauisch aufopfernd abenteuerlustig".Split(' ');
    private static readonly Was[] Arten = { Was.Weiter, Was.Umweg, Was.Haken, Was.Warten, Was.Umkehren, Was.Allein };
    private static readonly Lagenart[] Lagen = { Lagenart.NeueStelle, Lagenart.GefahrVoraus, Lagenart.Wetter, Lagenart.Koerper, Lagenart.Ausruestung, Lagenart.Verirrt, Lagenart.Not, Lagenart.Planen, Lagenart.Gipfel };
    private static readonly double[] Chancen = { 0, .0004, .0006, .002, .004, .012, .03, .06 };
    private static string Z(double x) => (x == 0 ? 0 : x).ToString("F6", CultureInfo.InvariantCulture);

    private static Person Mensch(Zufall r, int n)
    {
        var w = Wesen.Keines; foreach (string e in Eig) if (r.Random() < .12) w |= Wesenszuege.NachName(e);
        var k = Enumerable.Range(0, 10).Select(_ => (double)r.RandInt(1, 10)).ToArray();
        double en = r.RandInt(0, 100), ve = r.RandInt(0, 100); int vl = r.Choice(new[] { 0, 0, 0, 0, 1, 1, 2, 3, 4 }), ka = r.Choice(new[] { 0, 0, 0, 1, 2, 3 }), ho = r.Choice(new[] { 0, 0, 0, 1, 2, 3 });
        var v = Enumerable.Range(0, 6).Select(_ => (double)r.RandInt(0, 100)).ToArray();
        return new Person(k) { Nummer = n, Wesen = w, Energie = en, Verfassung = ve, Verletzt = vl, Kalt = ka, Hoehenkrank = ho, Vertraut = i => v[i] };
    }

    public JsonObject Lauf(bool voll)
    {
        var E = Regeln.Value; var r = new Zufall("entscheiden"); var aus = new JsonArray();
        for (int t = 0; t < 1500; t++)
        {
            int n = (int)r.RandInt(1, 5); var g = Enumerable.Range(0, n).Select(i => Mensch(r, i)).ToArray();
            var s = new List<(Was A, double H, Bergwetter W, bool N, bool V, bool G)>(); int m = (int)r.RandInt(2, 6);
            for (int i = 0; i < m; i++) { var a = r.Random() < .7 ? Arten[i] : r.Choice(Arten); double h = r.RandInt(1, 20) / 2.0; var w = (Bergwetter)(int)r.RandRange(7); s.Add((a, h, w, r.Random() < .2, r.Random() < .1, r.Random() < .1)); }
            if (s.All(x => x.A != Was.Umkehren)) s.Add((Was.Umkehren, 3, Bergwetter.Gut, false, false, false));
            var ms = g.Select(_ => (IReadOnlyList<Moeglichkeit>)s.Select(x =>
            {
                double c = r.Choice(Chancen); double? su = r.Random() < .4 ? null : r.RandInt(-8, 6) / 2.0; int f = r.Choice(new[] { 0, 0, 0, 1, 2, 3 }); double rw = r.RandInt(16, 48) / 20.0;
                return new Moeglichkeit(x.A) { Stunden = x.H, Chance = c, Summe = su, Fehlversuche = f, Wetter = x.W, Rueckweg = rw, Nacht = x.N, VorratKnapp = x.V, WegWeit = x.G, ZumZiel = x.A != Was.Umkehren, Allein = x.A == Was.Allein, Stilbruch = x.A == Was.Haken && x.N };
            }).ToArray()).ToArray();
            var gz = g.Select(p => { var zi = (Zielgewicht)(int)r.RandRange(4); bool a = r.Random() < .3, b = r.Random() < .3, c = r.Random() < .3, d = r.Random() < .3; double fa = r.Choice(new[] { 1, .85 }); return E.Grenze(p, new Zielumstand(zi, a, b, c, d, fa, r.Random() < .3)); }).ToArray();
            var fu = r.Random() < .6 ? g[0] : null; var art = r.Choice(new[] { Gruppenart.Freunde, Gruppenart.Expedition }); var lage = r.Choice(Lagen); var rolle = r.Random() < .3 ? r.Choice(g) : null;
            bool ab = r.Random() < .2, eis = r.Choice(new[] { false, true }), auf = r.Random() < .5; var wi = g.Select(_ => r.Random()).ToArray();
            if (!ab && Enumerable.Range(0, n).Any(i => ms[i].All(x => x.Allein || E.Verboten(g[i], x)))) { aus.Add("nichts"); continue; }
            var e = E.Einigen(g, ms, gz, lage, fu, art, rolle, wi, auf, eis, ab);
            var x = new List<string> { string.Join("|", gz.Select(Z)), string.Join("|", Enumerable.Range(0, n).SelectMany(i => ms[i].Select(y => Z(E.Gefahr(g[i], y, g))))), e.Plan.ToString(), string.Join("|", e.Wuensche.Select(y => y.Nr)), string.Join("|", e.Haltungen), string.Join("|", Enumerable.Range(0, n).Select(i => Z(E.Stimme(g[i], g, lage, fu, art, ReferenceEquals(rolle, g[i]), wi[i], eis)))) };
            var ziel = (Zielgewicht)(int)r.RandRange(4); var nah = (Naehe)(int)r.RandRange(5); var au = r.Choice(new[] { HilfeAussicht.Gut, HilfeAussicht.Gering });
            int hilft = E.Hilft(g[0], nah, ziel, ms[0], au, g); x.Add(hilft < 0 ? "ruft Hilfe" : hilft.ToString()); x.Add(Z(E.GrenzeRettung(g[0], nah, ziel, au))); x.Add(E.BleibtBeiIhm(g[0], nah, ziel, ms[0][0], g) ? "bleibt, bis er tot ist" : "geht");
            if (n > 1)
            {
                var a = Enumerable.Range(0, 4).Select(_ => (double)r.RandInt(0, 100)).ToArray(); double tempo = r.Choice(new[] { .6, 1, 1.6 }); double schwach = r.Choice(new[] { -3, 0 }); bool rivalen = r.Random() < .2;
                var (wa, wb) = E.Zusammen(g[0], g[1], new(a[0], a[1], 55, tempo, schwach, nah, ziel), new(a[2], a[3], 55, 1 / tempo, schwach, nah, ziel), rivalen); x.Add(wa && wb ? "True" : "False");
                var wege = Enumerable.Range(0, 2).Select(_ => { double sb = r.RandInt(-1, 3), ag = r.RandInt(0, 80); return (sb, ag, sicher: r.Random() < .2); }).ToArray(); bool sachen = r.Random() < .8;
                var auf2 = E.Aufloesen(g, e, ms, (wer, weiter) => { var q = wege[weiter ? 0 : 1]; return new(wer.Select(i => g[i]).ToArray(), q.sb, q.ag, 55, q.sicher); }, sachen, ab);
                x.Add(auf2.Art == Entscheidung.Trennung.ZusammenDasUngefaehrlichste ? $"{auf2.Art} {auf2.Plan}" : auf2.Art.ToString());
            }
            aus.Add(string.Join(" ", x));
        }
        var R = E.R; var su2 = new JsonArray(); var wetter = Enum.GetValues<Bergwetter>();
        foreach (double o in new[] { 1, 5, 9 }) foreach (double b in new[] { 0, 5 }) foreach (double h in new[] { 1, 4 }) foreach (var w in wetter) foreach (bool nacht in new[] { false, true }) su2.Add(Z(R.FindetWeg(o, b, h, w, nacht)));
        foreach (double o in new[] { 1, 5, 9 }) foreach (double k in new[] { 0, .4, 1 }) foreach (double h in new[] { 1, 6 }) foreach (var w in wetter) su2.Add(Z(R.FindetVermissten(o, 5, k, h, w)));
        return new JsonObject { ["lagen"] = aus, ["suchen"] = su2 };
    }
}
