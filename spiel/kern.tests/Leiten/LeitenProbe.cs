using System.Globalization;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Entscheiden;
using Vorrat = MountainMaster.Kern.Leiten.Vorrat;
using Auswegart = MountainMaster.Kern.Leiten.Auswegart;

namespace MountainMaster.Tests.Leiten;

/// <summary>1.200 gewürfelte Teams und Lagen wie in verfahren/spiel/leiten.py und krise.py (S4.2): Kranke, Reden, Gruppenführer, Aufbruch, Hochträger, Gipfelstart, Umkehrzeit, Absprachen, Auswege, Suche und wie es nach einem Todesfall weitergeht.</summary>
public sealed class LeitenProbe : IProbe
{
    public string Name => "leiten";
    public string Grenze => "test";
    public string PythonSkript => "spiel/kern.tests/Leiten/leiten_vergleich.py";
    public string Referenz => "leiten_referenz.json";
    public bool NurReferenz => true;

    private static readonly string[] Eig = "waghalsig vorsichtig stur ungeduldig geduldig wetteifernd unabhaengig teamspieler egoistisch geborener_anfuehrer konfliktscheu treu starr mitfuehlend gefuehlskalt abgebrueht verantwortungsbewusst verantwortungslos ehrgeizig ohne_ehrgeiz stolz bescheiden kontrollierend gelassen gesellig verschlossen misstrauisch aengstlich diszipliniert undiszipliniert".Split(' ');
    private static readonly Bergwetter[] Wetter4 = { Bergwetter.Gut, Bergwetter.Wind, Bergwetter.Schnee, Bergwetter.Sturm };
    private static string Z(double? x) => x is double d ? (d == 0 ? 0 : d).ToString("F6", CultureInfo.InvariantCulture) : "-";
    private static string B(bool x) => x ? "1" : "0";
    private static string N(IEnumerable<Person> p) => string.Join("+", p.Select(x => x.Nummer));

    private static Person Mensch(Zufall r, int n)
    {
        var w = Wesen.Keines; foreach (string e in Eig) if (r.Random() < .12) w |= Wesenszuege.NachName(e);
        var k = Enumerable.Range(0, 10).Select(_ => (double)r.RandInt(1, 10)).ToArray(); double en = r.RandInt(0, 100), ve = r.RandInt(0, 100); int vl = r.Choice(new[] { 0, 0, 0, 0, 1, 2, 3 }); var v = Enumerable.Range(0, 6).Select(_ => (double)r.RandInt(0, 100)).ToArray();
        return new Person(k) { Nummer = n, Wesen = w, Energie = en, Verfassung = ve, Verletzt = vl, Vertraut = i => v[i] };
    }
    private static Moeglichkeit Moegl(Zufall r, bool allein = false)
    {
        double h = r.RandInt(2, 20) / 2.0, c = r.Choice(new[] { 0, .0006, .004, .012 }), s = r.RandInt(-4, 6) / 2.0; var w = r.Choice(Wetter4); return new Moeglichkeit(Was.Weiter) { Stunden = h, Chance = c, Summe = s, Wetter = w, Rueckweg = r.RandInt(18, 40) / 20.0, Allein = allein };
    }

    public JsonObject Lauf(bool voll)
    {
        var L = Umkehrtouren.L.Value; var K = L.Krise; var r = new Zufall("leiten"); var aus = new JsonArray(); var ziele = Enum.GetValues<Zielgewicht>(); var nah = Enum.GetValues<Naehe>(); int I(int a, int b) => (int)r.RandInt(a, b); bool W(double c) => r.Random() < c;
        for (int t = 0; t < 1200; t++)
        {
            int n = I(2, 6); var g = Enumerable.Range(0, n).Select(i => Mensch(r, i)).ToArray(); Person f = g[0], p = g[1]; var x = new List<string>(); int kr = I(0, 100); var ziel = r.Choice(ziele); var na = r.Choice(nah);
            { double? vor = W(.5) ? I(0, 100) : null; bool oe = W(.1); x.Add(((int)L.Kranker(f, kr, vor, oe, W(.5) ? p : null)).ToString()); }
            x.Add(B(L.Verschweigt(p, kr, ziel, f, W(.8)))); { var a = W(.5) ? p : null; var b = W(.5) ? g[^1] : null; x.Add(((int)L.FaelltAuf(kr, a, b, na, r)).ToString()); }
            var sym = new List<(Person, Person, double)>(); for (int i = 0; i < n; i++) for (int j = i + 1; j < n; j++) sym.Add((g[i], g[j], I(0, 100))); var zu = new Dictionary<int, int>(); foreach (var q in g) if (W(.5)) zu[q.Nummer] = I(0, 20);
            x.Add(string.Join(",", L.MitWemReden(f, g[1..], sym, i => zu.TryGetValue(i, out int d) ? d : null, 20, r).Select(q => $"{(int)q.Art}{q.Wer}{(q.Mit is int m ? "+" + m : "")}")));
            { int schwer = I(1, 10); bool eis = r.Choice(new[] { true, false }); bool st = n > 2 && W(.3); x.Add(L.Gruppenfuehrer(g[1..], schwer, f, eis, (a, b) => st && a != b && (a == g[1] || a == g[^1]) && (b == g[1] || b == g[^1])).Nummer.ToString()); }
            { double h = I(2, 30) / 2.0; x.Add(Z(L.Aufbruch(f, h, W(.5) ? I(1, 10) / 2.0 : 0))); } { double a = I(1, 12), b = I(1, 8), c = I(1, 12); x.Add(B(L.Depot(p, a, b, c, W(.1)))); } { double a = I(0, 10); bool s1 = W(.1), s2 = W(.1); double cm = I(0, 50); x.Add(B(L.SeilePruefen(a, s1, s2, cm, W(.1)))); }
            { var m = Moegl(r); int za = I(0, 2); var an = Enumerable.Range(0, za).Select(_ => Moegl(r)).ToArray(); var (w, weg) = L.Weigern(g[1..], f, m, an, W(.5)); x.Add(w + (weg >= 0 ? weg.ToString() : "")); }
            { var (s, a, li) = L.Abgeben(f, I(0, 14), g[1..]); x.Add($"{s}/{N(a)}/{li}"); } x.Add(L.Flaschen(f, Enumerable.Range(0, 3).Select(_ => { double s = I(0, 30); return (s, (double)I(0, 3)); }).ToArray()).ToString());
            { int l = I(1, 9); var vh = Enumerable.Range(0, l).Select(_ => r.Choice(new[] { Phase.Gut, Phase.Gut, Phase.Schlecht, Phase.Sturm })).ToArray(); int hin = I(1, 6), uebrig = I(2, 20); x.Add(L.Start(f, vh, hin, uebrig, I(4, 10)).ToString()); }
            { bool ge = W(.1); double h = I(4000, 8800), es = I(0, 10); x.Add(Z(L.WieLangeWarten(h, es, I(0, 3), ge))); } { double d = I(34, 42) / 2.0; x.Add(Z(L.Umkehrzeit(f, d, I(1, 12) / 2.0))); }
            Vorrat stand; { double ta = I(2, 40); int le = I(1, 10), tr = I(0, 20); double fl = I(0, 30); stand = new Vorrat(ta, le, tr, fl, I(0, 3000)); }
            { var leu = g.Select(q => (q, (double)I(40, 100))).ToArray(); double re = I(2, 12), fl = I(0, 10); x.Add(N(L.ZweiterVersuch(f, stand, re, fl, leu, W(.3)))); }
            x.Add(B(L.FreieHand(f, p))); { bool freund = W(.3); var le = W(.7) ? f : null; double h = I(0, 8) / 2.0; x.Add(B(L.HaeltAbsprache(p, le, ziel, h, W(.2), freund))); }
            { var m = Moegl(r, true); double k = I(0, 40); bool en = W(.5); x.Add(B(L.Alleingang(p, new Zielumstand(ziel), m, f, k, en, r.Choice(new[] { Leiterregeln.Vorne.Niemand, Leiterregeln.Vorne.Freund, Leiterregeln.Vorne.Rivale, Leiterregeln.Vorne.Eng })))); }
            { double s = I(0, 100); var an = Angebot.Nichts; foreach (var a in new[] { Angebot.HilftSeileLegen, Angebot.Material, Angebot.Geld, Angebot.Wissen }) if (W(.3)) an |= a; bool ri = W(.2); x.Add(B(L.DarfMitbenutzen(f, s, an, ri, W(.1)))); }
            x.Add(string.Join("+", Leiterregeln.WerZuerst(Enumerable.Range(0, 4).Select(i => { double u = I(1, 5); return (i, u, (double)I(0, 3)); }).ToArray()))); { var a = r.Choice(ziele); var b = r.Choice(ziele); bool ro = W(.5); var (c, d) = Leiterregeln.ErsteVerloren(a, b, ro, W(.5)); x.Add($"{(int)c}+{(int)d}"); }
            { double ta = I(1, 30), ko = I(0, 3000); bool ge = W(.8); x.Add(B(L.ZweitesZiel(f, stand, ta, ko, ge, g.Select(_ => { double o = I(40, 100); return (o, W(.8)); }).ToArray()))); } x.Add(((int)L.MachtNochMit(p, f)).ToString());
            { double ge = I(1, 6); bool be = W(.3); double es = I(0, 10), gl = I(0, 2000), re = I(0, 2000); x.Add(((int)L.KannHeim(p, ge, be, es, gl, re, I(0, 40)).Grund).ToString()); }
            { var la = Enumerable.Range(0, 3).Select(i => { double kg = I(5, 80), ge = I(5, 60); return new Leiterregeln.Abbaulager(i, kg, ge, I(1, 4)); }).ToArray(); var (ho, bl) = L.Abbauen(f, la, I(1, 10), g); x.Add(string.Join(" ", ho.Select(q => $"{q.Lager}:{(int)q.Kg}")) + "/" + string.Join(" ", bl.Select(q => $"{q.Lager}:{(int)q.Kg}"))); }
            { double ge = I(3, 22), kg = I(0, 900); int a = I(0, 2), b = I(0, 1); double c = I(0, 12); var (tr, wa, gt) = L.Rueckmarsch(ge, kg, a, b, c, W(.5)); x.Add($"{tr}/{wa}/{gt}"); }
            { var pl = Enumerable.Range(0, 3).Select(_ => Moegl(r)).Append(new Moeglichkeit(Was.Umkehren) { Stunden = 4, ZumZiel = false }).ToArray(); var gz = g.Select(q => L.E.Grenze(q, new Zielumstand(r.Choice(ziele)))).ToArray(); var (plan, ko, ab, _) = L.PlanEinigen(g, g.Select(_ => (IReadOnlyList<Moeglichkeit>)pl).ToArray(), f, gz); x.Add($"{plan}/{N(ko)}/{N(ab)}"); }
            {
                var wege = Enumerable.Range(0, 4).Select(i => { double ta = I(2, 30), ge = I(10, 80); int le = I(1, 8), tr = I(0, 15); double fl = I(0, 20), gl = I(0, 2000), br = r.Choice(new[] { 0, 0, 10 }); return new Ausweg((Auswegart)i, ta, ge, le, tr, fl, gl, br, W(.3)); }).ToArray(); Zielgewicht? route = W(.6) ? r.Choice(ziele) : null;
                double zu2 = I(-20, 20) / 10.0; var (w, nein) = K.Waehle(f, stand, wege, ziel, zu2, W(.5), route); x.Add((w is null ? "-" : ((int)w.Art).ToString()) + "/" + string.Join("+", nein.Select(q => $"{(int)q.Weg.Art}{q.Warum}")));
            }
            { double fe = I(0, 5000), er = I(0, 8000); int tr = I(0, 20); double lo = I(1, 20); var (w, z) = Krisenregeln.GeldKnapp(fe, er, ziel, tr, lo, I(1, 40)); x.Add($"{(int)w}{z}"); }
            double ho2 = I(4000, 8800); var sc = r.Choice(new[] { Schutz.Zelt, Schutz.Biwak, Schutz.Nichts }); int vl = I(0, 4); bool oed = W(.2); double ess = I(0, 5); x.Add(Z(K.HaeltDurch(ho2, sc, ess, vl, oed)));
            HilfeAussicht au; { double ve = I(0, 6), hi = I(1, 4); au = K.Aussicht(ho2, sc, ve, hi, ess, W(.5) ? I(0, 4) : null, vl, oed); x.Add(au.ToString().ToLowerInvariant()); }
            { var wie = g.Select(_ => r.Choice(nah)).ToArray(); x.Add(N(K.Suchtrupp(g, q => wie[q.Nummer], ziel, I(5, 90), au))); }
            { bool geht = r.Choice(new[] { true, false }); var wo = r.Choice(Enum.GetValues<Bergegelaende>()); int da = I(0, 8); double ru = I(1, 5), ha = I(1, 6); var (gr, he) = K.HilfeVonAussen(geht, wo, ho2, da, ru, ha, W(.3)); x.Add($"{(int)gr}{he}"); }
            { var ur = r.Choice(Enum.GetValues<Todesgrund>()); int to = I(1, 6); double ge = I(10, 50); bool au2 = W(.5), hoch = W(.3), me = W(.3); var (w, a) = K.NachTod(p, ziel, na, ur, to, ge, new[] { f }, f, au2, hoch, me, I(1, 2)); x.Add($"{(int)w}{Z(a)}"); }
            aus.Add(string.Join(" ", x));
        }
        return new JsonObject { ["lagen"] = aus };
    }
}
