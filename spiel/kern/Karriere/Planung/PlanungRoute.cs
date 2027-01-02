using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Planung;

/// <summary>Eine Route, so wie man sie beim Planen kennt.</summary>
/// <param name="Stufe">Schwerste Stelle, dazu Höhe und bei neuen Linien die Gefahr, so weit man sie von unten einschätzt (P127).</param>
/// <param name="Mag">Welche Vorlieben sie trifft, <paramref name="Reiz"/> welche Eigenschaften (P219).</param>
internal sealed record Routenblick(Fernroute Route, int Stufe, bool Leichtester, bool Bigwall, UInt128 Mag, UInt128 Reiz);

/// <summary>Was jemand kann, einmal nachgesehen für die Dauer einer Entscheidung.</summary>
internal readonly record struct Kraft(double Fels, double Eis, double Hoehe, double FelsLeicht, double EisLeicht)
{
    /// <summary>Alter und bleibende Schäden zählen erst ab Wert 5 (§ 10.6).</summary>
    private const int Steil = 5; public const double Leicht = Steil - 1;
    public double FelsFuer(int schwer) => schwer < Steil ? FelsLeicht : Fels;
    public double EisFuer(int schwer) => schwer < Steil ? EisLeicht : Eis;
}

/// <summary>Eine Route, die für ihn infrage kommt.</summary>
internal sealed record Routenwahl(Bergblick Berg, Routenblick Blick, double Luft, double Gefahr, double Gefallen, double Unbekannt, int Schritte, Zielgroesse Groesse, bool Winter, bool Allein) { public string Route => Blick.Route.Id; }

// Route aussuchen und vorbereiten (WM3.3: P183, P219, P221 bis P227, P231, P285, P286)
public sealed partial class Planungsthema
{
    private readonly Dictionary<string, Routenblick[]> _routen = new(StringComparer.Ordinal); private Bergblick[]? _mitBlatt;
    /// <summary>Alle Berge, deren Routen man kennt.</summary>
    private Bergblick[] MitBlatt => _mitBlatt ??= R.Berge.Where(b => !b.Abenteuer && K.Fern.HatBlatt(b.Id)).ToArray();

    private void VerbindeRoute() { Auf<KonkurrenzAmBerg>(m => { if (!m.Zusammen) foreach (var f in new[] { m.A, m.B }) if (f.Leute.Contains(K.Spieler) && SelbstDran(K.Spieler)) MeldeKonkurrenz(f, f == m.A ? m.B : m.A); }); Auf<WarSchonJemandOben>(m => ZielWeg(m.Fahrt, m.Erste)); }

    /// <summary>Was es an diesem Berg gibt, einmal eingeschätzt. Eine neue Route in der Welt räumt es wieder weg.</summary>
    private Routenblick[] Routen(string ziel)
    {
        if (_routen.TryGetValue(ziel, out var l)) return l; var b = R.Berg(ziel); if (b.Abenteuer || !K.Fern.HatBlatt(ziel)) return _routen[ziel] = Array.Empty<Routenblick>(); var alle = K.Fern.Routen(ziel); var r = K.Kern.Wertregeln;
        int leicht = alle.Where(x => x.Bekannt && !x.InDerWand).Select(x => Math.Max(x.Fels, x.Eis)).DefaultIfEmpty(-1).Min(); UInt128 berg = Berglust(b);
        return _routen[ziel] = alle.Where(x => !x.InDerWand).Select(x =>
        {
            bool wand = x.Fels >= 6 && x.Hoehenmeter >= 500; var mag = berg; if (!x.Bekannt) mag |= R.Wort("mag neue routen"); if (wand) mag |= R.Wort("mag bigwall"); if (!b.Expedition && b.Hoehe >= 3000 && x.Hoehenmeter >= 800) mag |= R.Wort("mag alpinstil");
            UInt128 reiz = 0; if (b.Wert >= 100) reiz |= R.Wort("ehrgeizig") | R.Wort("wetteifernd") | R.Wort("stolz"); if (!x.Bekannt) reiz |= R.Wort("abenteuerlustig") | R.Wort("visionär"); return new Routenblick(x, Math.Max(x.Fels, x.Eis) + r.HoeheStufen(b.Hoehe, true) + (x.Bekannt ? 0 : r.GeschaetzteGefahrStufen(x.Gefahr)), x.Bekannt && Math.Max(x.Fels, x.Eis) == leicht, wand, mag, reiz);
        }).ToArray();
    }
    private readonly Dictionary<string, Routenblick[]> _bekannte = new(StringComparer.Ordinal);
    /// <summary>Was für ihn dort infrage kommt: die bekannten Routen und die eigenen Ideen von seiner Merkliste.</summary>
    private Routenblick[] Machbar(Denkstand k, string ziel)
    {
        if (!_bekannte.TryGetValue(ziel, out var l)) _bekannte[ziel] = l = Routen(ziel).Where(r => r.Route.Bekannt).ToArray(); foreach (var m in k.Merkliste) if (m.Ziel == ziel) return Routen(ziel).Where(r => r.Route.Bekannt || k.Merkliste.Any(x => x.Route == r.Route.Id)).ToArray(); return l;
    }
    /// <summary>War dort noch niemand oben, kommt das dazu. Das ändert sich, während die Welt läuft, deshalb steht es nicht bei der Route.</summary>
    private UInt128 Mag(Bergblick b, Routenblick? r) => (r?.Mag ?? Berglust(b)) | (K.Ruhm.SchonGeschafft(b.Id) ? 0 : R.Wort("mag erstbesteigungen"));
    private UInt128 Berglust(Bergblick b)
    {
        UInt128 m = 0; if (b.Wert >= 100) m |= R.Wort("mag berühmte ziele"); if (b.Wert >= 50) m |= R.Wort("mag angesehene ziele"); if (b.Hoehe >= 6000) m |= R.Wort("mag große höhe"); if (b.Alpen) m |= R.Wort("mag alpen"); if (b.Himalaya) m |= R.Wort("mag himalaya"); if (b.Patagonien) m |= R.Wort("mag patagonien"); if (b.Westkueste) m |= R.Wort("mag westküste der usa"); if (b.Expedition) m |= R.Wort("mag belagerung"); return m;
    }
    private Routenblick? Route(string ziel, string route) => route.Length == 0 ? null : Routen(ziel).FirstOrDefault(r => r.Route.Id == route);
    private Routenblick? LeichtesteRoute(string ziel) => Routen(ziel).FirstOrDefault(r => r.Leichtester);

    private Kraft Kraefte(int wer) => new(K.Leute.Koennen(wer, Faehigkeit.Fels), K.Leute.Koennen(wer, Faehigkeit.Eis), K.Leute.Koennen(wer, Faehigkeit.Hoehe), K.Leute.Koennen(wer, Faehigkeit.Fels, Kraft.Leicht), K.Leute.Koennen(wer, Faehigkeit.Eis, Kraft.Leicht));
    private static double Luft(in Kraft k, Fernroute r) { double l = 6; if (r.Fels > 0) l = Math.Min(l, k.FelsFuer(r.Fels) - r.Fels); if (r.Eis > 0) l = Math.Min(l, k.EisFuer(r.Eis) - r.Eis); return l; }
    private double Luft(int wer, Fernroute r) => Luft(Kraefte(wer), r);
    /// <summary>Auf hohen Bergen zählt auch, ob er die Höhe verträgt.</summary>
    private double Luft(in Kraft k, Bergblick b, Fernroute r) => b.Hoehe >= 6000 ? Math.Min(Luft(k, r), Hoehenluft(k, b)) : Luft(k, r);
    /// <summary>Was ihm an Höhe fehlt, zählt mit Flasche nur halb.</summary>
    private double Hoehenluft(in Kraft k, Bergblick b) { double l = k.Hoehe - R.HoeheBraucht(b.Hoehe); return l < 0 && R.MitFlasche(b.Hoehe) ? l / 2 : l; }
    private bool Mutig(UInt128 w) => R.Hat(w, "waghalsig") || R.Hat(w, "furchtlos");

    /// <summary>
    /// Gefällt ihm diese Route, und geht sie überhaupt (P219)? Alles, was passt, wird malgenommen, gewürfelt wird nicht. Nichts, wenn sie wegfällt.
    /// </summary>
    /// <param name="alsWeg">Es bringt ihn seinem Lebenstraum näher, dann ist es nicht fremd (P350).</param>
    private Routenwahl? Bewerte(Blick s, Bergblick b, Routenblick r, Zielgewicht gewicht, bool winter, bool allein, double luftAb, double unbekannt = 0, bool alsWeg = false)
    {
        double luft = Luft(s.Kraft, b, r.Route); if (luft < luftAb || r.Bigwall && s.NieBigwall || winter && s.NieWinter || allein && s.NieAllein) return null; bool neu = !r.Route.Bekannt;
        double gefahr = R.Gefahr(luft, b.Hoehe, s.Kraft.Hoehe, neu, neu ? r.Route.Gefahr * s.SiehtGefahr : r.Route.Gefahr, winter, allein, false); ref double grenze = ref s.Grenzen[(int)gewicht * 2 + (neu ? 1 : 0)]; if (double.IsNaN(grenze)) grenze = Grenze(s.Wer, s.W, gewicht, neu); if (gefahr > grenze) return null; double pause = 1; if (!s.Alles && gewicht != Zielgewicht.Traum && s.Zuletzt.TryGetValue(r.Route.Id, out var war)) { if (!war.Oben && war.Mal >= 2) return null; if (war.Oben) pause = R.Passt(9); } bool frei = !K.Ruhm.SchonGeschafft(b.Id); var (n, g) = WieGross(s.K, b, r, winter, allein, frei, alsWeg ? s.Arten | Kletterart.Hoehe : s.Arten);
        // Etwas Großes in einer fremden Art plant keiner von sich aus. Normale Touren schon, aber was er sonst mag, zählt dort nicht (P350)
        double passt = alsWeg || gewicht == Zielgewicht.Traum ? 1 : PasstZuIhm(s.K, s.Arten, b, r); if (passt <= 0) { if (!s.Alles && (gewicht >= Zielgewicht.Gross || g >= Zielgroesse.Gross || b.Expedition)) return null; double y = Schwer(s, b, r, luft, gewicht) * R.MalFremd * pause; if (K.Leute.Eingeuebt(s.Wer, r.Route.Id).Geklettert) y *= R.SchonGemacht; else if (s.K.Oben.Contains(b.Id)) y *= Math.Sqrt(R.SchonGemacht); return new Routenwahl(b, r, luft, gefahr, y, unbekannt, n, g, winter, allein); }
        double x = passt * Schwer(s, b, r, luft, gewicht) * Math.Pow(R.MalVorliebe, Planungsregeln.Zahl((frei ? r.Mag | s.MagErstes : r.Mag) & s.W) + (winter && s.MagWinter ? 1 : 0) + (allein && s.MagAllein ? 1 : 0)) * Math.Pow(R.MalEigenschaft, Planungsregeln.Zahl((frei ? r.Reiz | s.ReizErstes : r.Reiz) & s.W)); if (neu || frei) x *= R.MalErstes;
        if (neu && s.MagNeu) x *= R.MalIdee; if (K.Leute.Eingeuebt(s.Wer, r.Route.Id).Geklettert) x *= R.SchonGemacht; else if (s.K.Oben.Contains(b.Id)) x *= Math.Sqrt(R.SchonGemacht); return new Routenwahl(b, r, luft, gefahr, x * pause, unbekannt, n, g, winter, allein);
    }
    /// <summary>
    /// Wie gut die Schwere zu ihm passt (P217). An einem Berg, auf dem er noch nie oben war, nimmt er zuerst den bekannten Weg, wenn er den kann (WM-FUNDE, V F7).
    /// ANNAHME: Ein Weg über seinem Können zählt dort höchstens halb so viel wie der leichteste. Für den Lebenstraum gilt das nicht.
    /// </summary>
    private double Schwer(Blick s, Bergblick b, Routenblick r, double luft, Zielgewicht gewicht)
    {
        double x = R.Passt(luft); if (s.Alles || luft >= 0 || r.Leichtester || !r.Route.Bekannt || gewicht == Zielgewicht.Traum || s.K.Oben.Contains(b.Id) || s.K.Merkliste.Any(m => m.Route == r.Route.Id) || LeichtesteRoute(b.Id) is not { } leicht || Luft(s.Kraft, b, leicht.Route) is var l && l <= luft) return x; return Math.Min(x, R.Passt(l) / 2);
    }
    /// <summary>Wie oft er im letzten halben Jahr auf einer Route war und ob er oben stand. Danach braucht ein Ziel eine Pause (WM-FUNDE, V F8): nach dem Erfolg, und nach zwei Fehlschlägen hintereinander kommt es gar nicht infrage. ANNAHME: so lange wie zwischen zwei Mal Nachdenken.</summary>
    private Dictionary<string, (int Mal, bool Oben)> Zuletzt(int wer)
    {
        var aus = new Dictionary<string, (int, bool)>(StringComparer.Ordinal); var l = K.Ruhm.TourenVon(wer); var ab = K.Heute.AddDays(-R.NeuNachdenken); for (int i = l.Count - 1; i >= 0 && l[i].Tag >= ab; i--) { var t = l[i]; if (t.Route.Length == 0) continue; bool oben = t.Oben.Contains(wer); var (mal, schon) = aus.GetValueOrDefault(t.Route); aus[t.Route] = (mal + (oben || schon ? 0 : 1), schon || oben); } return aus;
    }
    /// <summary>Was sich an jemandem während einer Entscheidung nicht ändert. Bei tausend Bergen lohnt es sich, nur einmal nachzusehen.</summary>
    private sealed class Blick { public required int Wer; public required Denkstand K; public required UInt128 W, MagErstes, ReizErstes; public required Kraft Kraft; public required bool NieBigwall, NieWinter, NieAllein, MagWinter, MagAllein, MagNeu; public required Kletterart Arten; public required Dictionary<string, (int Mal, bool Oben)> Zuletzt; public required double SiehtGefahr; public bool Alles; public readonly double[] Grenzen = { double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN }; }
    private Blick Sieht(int wer, Denkstand k, UInt128 w, in Kraft kraft) => new() { Wer = wer, K = k, W = w, Kraft = kraft, MagErstes = R.Wort("mag erstbesteigungen"), ReizErstes = R.Wort("abenteuerlustig") | R.Wort("visionär"), NieBigwall = R.Hat(w, "nie bigwall"), NieWinter = R.Hat(w, "nie winter"), NieAllein = R.Hat(w, "nie allein"), MagWinter = R.Hat(w, "mag winter"), MagAllein = R.Hat(w, "mag allein"), MagNeu = R.Hat(w, "mag neue routen"), Arten = Arten(wer, k), Zuletzt = Zuletzt(wer), SiehtGefahr = Wissen.Erkennt(K.Leute.Koennen(wer, Faehigkeit.Risiko)) };
    private Wissensregeln? _wissen;
    /// <summary>Was er an einer Linie nicht bemerkt hat, fehlt in seiner Schätzung, und er hält sie für sicherer, als sie ist (P222).</summary>
    private Wissensregeln Wissen => _wissen ??= new Wissensregeln(K.Regeln.Daten["wissen_und_wege"], K.Regeln.Daten["wissen_lernen"]);

    /// <summary>Die Route an einem bestimmten Berg, die ihm für dieses Ziel am besten gefällt.</summary>
    /// <param name="ziel">Muss sie zu einem Ziel von seiner Liste passen, etwa durch die Nordwand führen?</param>
    private Routenwahl? BesteRoute(int wer, string berg, Zielgewicht gewicht, Zielangabe? ziel = null, int eigeneArt = 0, bool auchUnbekannt = false)
    {
        if (_kopf.GetValueOrDefault(wer) is not { } k) return null; var w = Wesen(wer); var kraft = Kraefte(wer); var b = R.Berg(berg); var s = ziel?.Suche; Routenwahl? best = null; bool neu = eigeneArt == 1 || s is not null && (s.Wie & Zielart.Neu) != 0, winter = eigeneArt == 2 || s is not null && (s.Wie & (Zielart.Winter | Zielart.ErsteImWinter)) != 0, allein = s is not null && (s.Wie & (Zielart.Allein | Zielart.OhneSeil)) != 0;
        var sinn = Sieht(wer, k, w, kraft); double ab = R.ProjektLuftAb;      // Ein Punkt über dem eigenen Können geht, die Gefahr begrenzt den Rest (P217)
        foreach (var r in neu ? Routen(berg) : Machbar(k, berg))
        {
            if (neu && r.Route.Bekannt) continue; if (s is not null && (r.Stufe < s.StufeAb || r.Stufe > s.StufeBis || r.Route.Fels < s.FelsAb || r.Route.Hoehenmeter < s.HmAb || s.AndererWeg && r.Leichtester || s.Wand.Length > 0 && !s.Wand.Any(x => r.Route.Id.Contains(x, StringComparison.Ordinal)))) continue;
            if (Bewerte(sinn, b, r, gewicht, winter, allein, ab) is not { } x || best is not null && x.Gefallen <= best.Gefallen) continue; double offen = r.Route.Bekannt ? 0 : Unbekannt(wer, w, b, r.Route); if (offen > R.Grau(w) && !auchUnbekannt) continue; best = x with { Unbekannt = offen };
        }
        // An einem Berg, auf dem noch niemand war, gibt es keine bekannte Route. Dann nimmt er die leichteste Linie, die man von unten sieht
        if (best is null && !neu && !K.Ruhm.SchonGeschafft(berg) && Routen(berg).All(r => !r.Route.Bekannt)) foreach (var r in Routen(berg).OrderBy(r => r.Stufe).Take(5)) if (Bewerte(sinn, b, r, gewicht, winter, allein, ab) is { } x && (best is null || x.Gefallen > best.Gefallen)) best = x with { Unbekannt = Unbekannt(wer, w, b, r.Route) };
        return best;
    }
    /// <summary>Einen Plan B hat, wer am selben Berg eine Route gut genug kennt (P225). Wo noch niemand oben war, ist das nur eine Linie, über die er genug weiß.</summary>
    private Routenwahl? PlanB(int wer, string berg, UInt128 w) => BesteRoute(wer, berg, Zielgewicht.Normal) is { } x && x.Unbekannt <= R.Grau(w) ? x : null;

    public IReadOnlyList<string> Routen(int wer, string ziel)
    {
        if (_kopf.GetValueOrDefault(wer) is not { } k || R.Finde(ziel) is not { } b) return Array.Empty<string>(); var sinn = Sieht(wer, k, Wesen(wer), Kraefte(wer)); sinn.Alles = true; return Machbar(k, ziel).Select(r => Bewerte(sinn, b, r, Gewicht(wer, ziel, r.Route.Id), false, false, -2)).OfType<Routenwahl>().OrderByDescending(x => x.Gefallen).ThenBy(x => x.Route, StringComparer.Ordinal).Select(x => x.Route).ToArray();
    }

    // ---- Was er über eine Linie weiß (P221 bis P224) ------------------------------------------------------------------------------------------------

    /// <summary>Von welcher Seite man eine Linie sieht. Das weiß die Karte. ANNAHME: Weiß sie es nicht, sagt es der Name der Route, sonst gehört sie fest zu einer der vier Seiten.</summary>
    private string Seite(string ziel, string route) => K.Fern.SeiteVon(ziel, route) is { Length: > 0 } s ? s : route.Contains("NORTH", StringComparison.Ordinal) ? "nord" : route.Contains("SOUTH", StringComparison.Ordinal) ? "sued" : route.Contains("EAST", StringComparison.Ordinal) ? "ost" : route.Contains("WEST", StringComparison.Ordinal) ? "west" : new[] { "nord", "ost", "sued", "west" }[(int)(Fest("seite/" + route) * 4)];

    /// <summary>
    /// Der Teil der Linie, den er nicht kennt, 0 bis 1 (P222). Bilder und Freunde zählen mit, und alles, was er auf eigenen Touren in der Gegend gesehen hat. Fragt nur, kauft nichts.
    /// </summary>
    private double Unbekannt(int wer, UInt128 w, Bergblick b, Fernroute r)
    {
        if (r.Bekannt) return 0; string seite = Seite(b.Id, r.Id); double offen = K.Geld.HatBild(wer, b.Id, seite) ? R.BildVerdeckt : 1; if (K.Geld.HatBuch(wer, b.Id)) offen *= .9; if (_kopf[wer].Angesehen.Contains(r.Id)) offen *= R.BildVerdeckt; /* ANNAHME: Vom Fuß der Wand bleibt so viel verdeckt wie auf einem Bild */ int gefragt = 0;
        foreach (int f in K.Beziehungen.Bekannte(wer).OrderByDescending(x => K.Beziehungen.Sympathie(x, wer)).ThenBy(x => x)) { if (++gefragt > 6 || K.Beziehungen.Sympathie(f, wer) < R.BildSympathie) break; if (_kopf.TryGetValue(f, out var kf) && kf.Oben.Contains(b.Id) && K.Geld.FragtNachBild(wer, f, b.Id, seite) == Bildantwort.Ja) { offen *= R.FreundVerdeckt; break; } }
        // Nur wer in der Gegend war, hat etwas davon gesehen. Alle anderen kennen höchstens Bilder
        return _kopf[wer].Oben.Any(o => R.Finde(o) is { } x && x.Info.Gebiet == b.Info.Gebiet) ? K.Fern.Unbekannt(wer, b.Id, r.Id, offen) : offen;
    }

    /// <summary>
    /// Ein Sucher schaut sich bei jeder Planung nach drei neuen Linien um, wer neue Routen mag, nach einer, alle anderen nur an ihrem Traumberg (P219). Er besorgt sich ein Bild, wenn es eins gibt, und fragt seine Freunde. Weiß er genug, kommt die Linie auf seine Merkliste.
    /// </summary>
    private void SucheLinien(int wer, Denkstand k, UInt128 w, in Kraft kraft)
    {
        var n = R.Neugierig(w); var berge = new List<Bergblick>(); if (k.Traum is { Berg.Length: > 0 } t && !R.Berg(t.Berg).Abenteuer) berge.Add(R.Berg(t.Berg)); if (n != Neugier.Andere) { foreach (string o in k.Oben.AsEnumerable().Reverse().Take(4)) berge.Add(R.Berg(o)); if (n == Neugier.Sucher) berge.AddRange(K.Zeit.Hausberge(wer).Select(R.Berg).Where(b => b.Wert >= 25 && !b.Abenteuer).OrderByDescending(b => b.Wert).Take(3)); }
        var sinn = Sieht(wer, k, w, kraft); var ideen = new List<Routenwahl>(); foreach (var b in berge.DistinctBy(b => b.Id)) foreach (var r in Routen(b.Id)) if (!r.Route.Bekannt && !k.Merkliste.Any(m => m.Route == r.Route.Id) && Bewerte(sinn, b, r, Zielgewicht.Gross, false, false, 0) is { } x) ideen.Add(x);
        foreach (var x in ideen.OrderByDescending(x => x.Gefallen).ThenBy(x => x.Route, StringComparer.Ordinal).Take(R.Ideen(n)))
        {
            string seite = Seite(x.Berg.Id, x.Route); if (!K.Geld.HatBild(wer, x.Berg.Id, seite) && K.Geld.GibtBild(x.Berg.Id, seite) && K.Geld.Konto(wer) > 20 * R.BildPreis) K.Geld.BestelleBild(wer, x.Berg.Id, seite); if (Unbekannt(wer, w, x.Berg, x.Blick.Route) > R.Grau(w)) continue;
            // Wer schon einmal dort war, kann ihn warnen. Wer fragt, verrät aber, was er vorhat (P238)
            if (K.Beziehungen.Bekannte(wer).Where(f => _kopf.TryGetValue(f, out var kf) && kf.Oben.Contains(x.Berg.Id)).OrderByDescending(f => K.Beziehungen.Sympathie(f, wer)).ThenBy(f => f).FirstOrDefault() is > 0 and var kenner && K.Beziehungen.FragtNachBerg(wer, kenner, x.Berg.Id, x.Route) is { Lebensgefaehrlich: true } && !Mutig(w)) continue;
            Merkliste(wer, k, x.Berg.Id, x.Route, false);
        }
    }

    public IReadOnlyList<Merklinie> Merkliste(int wer) => _kopf.GetValueOrDefault(wer)?.Merkliste.Select(m => new Merklinie(m.Ziel, m.Route, m.Gescheitert)).ToArray() ?? Array.Empty<Merklinie>();
    public void MerkeLinie(int wer, string ziel, string route, bool streichen = false) { if (!_kopf.TryGetValue(wer, out var k) || Route(ziel, route) is null) return; if (streichen) { k.Merkliste.RemoveAll(m => m.Route == route); Streiche(_gemerkt, route, wer); } else Merkliste(wer, k, ziel, route, false); }
    /// <summary>Höchstens zehn. Was am längsten draufsteht, fällt zuerst weg.</summary>
    private void Merkliste(int wer, Denkstand k, string ziel, string route, bool gescheitert)
    {
        if (route.Length == 0) return; int i = k.Merkliste.FindIndex(m => m.Route == route), mal = i >= 0 ? k.Merkliste[i].Gescheitert : 0; if (i >= 0) k.Merkliste.RemoveAt(i); k.Merkliste.Add((ziel, route, mal + (gescheitert ? 1 : 0))); Trage(_gemerkt, route, wer); if (k.Merkliste.Count > R.MerklisteHoechstens) { Streiche(_gemerkt, k.Merkliste[0].Route, wer); k.Merkliste.RemoveAt(0); }
    }

    // ---- Tage am Berg (P92, Anfrage 11) ----------------------------------------------------------------------------------------------------------

    private Fern.Fernregeln? _fernregeln; private Fern.Fernregeln FernR => _fernregeln ??= new Fern.Fernregeln(K.Regeln.Daten["fern"]);
    /// <summary>Anmarsch, Eingewöhnen, die Route selbst, so viele Reservetage, dass in acht von zehn Fällen ein gutes Fenster dabei ist, und der Rückmarsch.</summary>
    public int Bergtage(string ziel, string route)
    {
        var b = R.Berg(ziel); if (b.Abenteuer) return K.Zeit.Bergtage(ziel, Fahrtart.Abenteuer); if (Route(ziel, route) is not { } r) return K.Zeit.Bergtage(ziel, K.Regeln.Fahrtart(ziel)); var weg = Z.Anmarsch(ziel, K.Heute.Year, false, K.Kern.Marschregeln).Weg; bool gross = b.Expedition && b.Hoehe >= FernR.ExpeditionAb;
        return (int)Math.Ceiling(weg.Gehtage) + (int)Math.Ceiling(weg.Gehtage * FernR.RueckmarschMal) + weg.Ruhetage + Z.TageAmBerg(ziel, gross, gross ? 0 : r.Route.Hoehenmeter);
    }
    /// <summary>So lange dauert die Tour selbst, ohne Reserve.</summary>
    private int Tourtage(string ziel, Fernroute r) => _tourtage.TryGetValue(r.Id, out int t) ? t : _tourtage[r.Id] = RechneTourtage(ziel, r);
    private readonly Dictionary<string, int> _tourtage = new(StringComparer.Ordinal);
    private int RechneTourtage(string ziel, Fernroute r) { double hm = r.Hoehenmeter > 0 ? r.Hoehenmeter : 800; int tage = Z.TageAmBerg(ziel, false, hm); return Math.Max(1, tage - Z.Reserve(ziel, Math.Clamp((int)Math.Ceiling(hm * 1.5 / 250 / 10), 1, 14))); }

    // ---- Versuche (P225) -------------------------------------------------------------------------------------------------------------------------

    public Versuchsantwort NochEinVersuch(int wer, string ziel, string route, int tageUebrig, int tageVersuch, int tageHeim)
    {
        var koerper = K.Leute.KoerperFuerTour(wer); double luft = Route(ziel, route) is { } r ? Luft(Kraefte(wer), R.Berg(ziel), r.Route) : 0; int verletzt = koerper.Leiden.Select(l => (int)l.Stufe).DefaultIfEmpty(0).Max(); return R.NochEinVersuch(K.Leute.Verfassung(wer), koerper.Obergrenze, verletzt, Math.Max(0, -luft), tageUebrig, tageVersuch, tageHeim, Gewicht(wer, ziel, route));
    }

    // ---- Weiterziehen und was sonst hier geht (P226, P286) --------------------------------------------------------------------------------------------

    /// <summary>
    /// Ein anderer war zuerst oben. Sein Ziel vor Ort ist weg, also überlegt er, was hier sonst noch geht (P286): dasselbe anders, ein anderes eigenes Ziel in der Nähe, das eines Freundes, etwas Kleines zum Spaß oder heim.
    /// Die Tour selbst läuft am Berg zu Ende, umgeplant wird, sobald sie unten sind.
    /// </summary>
    private void ZielWeg(Fahrt f, Fahrt erste) { foreach (int w in f.Leute) if (K.Bestand.Lebt(w) && _kopf.TryGetValue(w, out var k) && f.Leiter == w) k.Dort = f.Ziel; if (f.Leute.Contains(K.Spieler) && SelbstDran(K.Spieler)) MeldeSchnellere(f, erste); }

    /// <summary>
    /// Nach der Tour fragt sich der Leiter, ob sie gleich weiterziehen (P226). Heim fährt, wer arbeiten muss, zur Familie will, kein Geld mehr hat oder fertig ist.
    /// ANNAHME: Bis sie am nächsten Berg sind, vergehen so viele Tage, wie die Heimreise dauern würde, dafür sparen sie sich die Rückfahrt und die nächste Anreise. Gelebt wird sparsam im Zimmer.
    /// </summary>
    private void ZiehtWeiter(Fahrt f, Bergergebnis e)
    {
        int wer = f.Leiter; if (f.Art is Fahrtart.Klettergarten or Fahrtart.Abenteuer) return; if (f.Leute.Contains(K.Spieler) && SelbstDran(K.Spieler) && K.SpielerLebt && f.Leiter != K.Spieler) { var vor = K.Fahrten.Von(wer).Select(x => x.Nr).ToHashSet(); LeiterZiehtWeiter(f, e); FragtMitgeher(f, e, K.Fahrten.Von(wer).FirstOrDefault(x => !vor.Contains(x.Nr))); } else LeiterZiehtWeiter(f, e); WerBleibtDort(f);
    }
    /// <summary>Am Ende jeder Tour wird auch gefragt, wer nur mitgegangen ist (P226): Zieht der Leiter weiter, kann er mit, sonst überlegt er für sich selbst.</summary>
    private void FragtMitgeher(Fahrt f, Bergergebnis e, Fahrt? weiter)
    {
        int ich = K.Spieler; if (weiter is { Stand: Fahrtstand.Geplant } neu && !neu.Leute.Contains(ich)) { FrageObMitWeiter(f, neu); return; }
        if (_kopf.TryGetValue(ich, out var k) && !K.Zeit.IstHausberg(ich, f.Ziel)) FrageWeiter(f, NaechstesDort(ich, k, f, e.Oben.Count == 0));
    }
    private void LeiterZiehtWeiter(Fahrt f, Bergergebnis e)
    {
        int wer = f.Leiter; if (!K.Bestand.Lebt(wer) || !_kopf.TryGetValue(wer, out var k) || K.Zeit.IstHausberg(wer, f.Ziel)) { return; } bool anders = k.Dort == f.Ziel; k.Dort = ""; var naechstes = NaechstesDort(wer, k, f, anders || e.Oben.Count == 0); if (SelbstDran(wer)) { if (_danach.Remove(f.Nr, out var d)) { if (BesteWahl(wer, d.Ziel, d.Route) is { } da && Weiter(f, da, f.Rueckkehr, Bergtage(d.Ziel, d.Route)) is not null) return; K.Beziehungen.Notiere(0, TextRef.Von("karriere_planung.danach_nichts", ("ziel", K.Regeln.Berge[d.Ziel].Name))); } FrageWeiter(f, naechstes); return; } if (naechstes is not { } x) return; if (Weiter(f, x.Wahl, x.Ab, x.Tage) is null) return;
    }
    /// <summary>
    /// Wer nicht gleich weiterzieht, überlegt wie der Spieler, ob er noch dort bleibt (P226). Heim fährt, wer arbeiten muss, zur Familie will, kein Geld mehr hat oder fertig ist.
    /// ANNAHME (angenommen in FIX-11, Frage 4): Es bleiben nur Leute ohne Familie und ohne feste Stelle, und nur in einem fremden Land.
    /// </summary>
    private void WerBleibtDort(Fahrt f) { foreach (int w in f.Leute) if (w != K.Spieler && !f.Geblieben.Contains(w) && _kopf.TryGetValue(w, out var k) && BleibtGern(w, k, f.Ziel)) Bleibe(f, w); }
    private bool BleibtGern(int wer, Denkstand k, string ziel)
    {
        if (!K.Bestand.Lebt(wer) || R.HeimMitVerfassung(K.Leute.Verfassung(wer)) || !K.Leute.KannKlettern(wer) || K.Ruhm.Stand(wer) != Karrierestand.Aktiv || !K.Ruhm.PlantNochNeues(wer) || ImKader(wer) || K.Beziehungen.HatPartner(wer) || K.Beziehungen.Kinder(wer) > 0 || !Karriere.Geld.Berufe.OhneDienst(K.Geld.Beruf(wer)) || Bedeutung(wer) == Karriere.Bedeutung.Hobby) return false;
        var hier = R.Berg(ziel).Info; if (hier.Laender.Contains(Landname(wer))) return false;
        // Ohne ein Ziel in der Gegend gibt es dort nichts zu tun, und das Geld muss für einen Monat und die Heimreise reichen
        double leben = R.UnterwegsImMonat(hier.Laender[0], K.Heute.Year); if (K.Geld.Konto(wer) - Zurueckgelegt(wer) < leben + K.Zeit.Reise(wer, ziel, K.Heute).Kosten / 2.0) return false;
        // Hat er zuhause bald etwas vor, lohnt es sich nicht
        if (K.Fahrten.Von(wer).Where(x => x.Stand == Fahrtstand.Geplant).OrderBy(x => x.Abreise).FirstOrDefault() is { } bald) return K.Regeln.Berge[bald.Ziel].Gebiet == hier.Gebiet;
        return MitBlatt.Any(b => b.Info.Gebiet == hier.Gebiet && b.Id != ziel && Darf(wer, b, K.Heute) && K.Zeit.GuteMonate(b.Id).Contains(K.Heute.AddMonths(1).Month) && (k.Traum?.Berg == b.Id || k.Kleine.Any(z => z.Berg == b.Id) || k.Merkliste.Any(m => m.Ziel == b.Id) || Machbar(k, b.Id).Any()));
    }

    private (Routenwahl Wahl, DateOnly Ab, int Tage, int Kosten)? NaechstesDort(int wer, Denkstand k, Fahrt f, bool gescheitert)
    {
        double v = K.Leute.Verfassung(wer); if (R.HeimMitVerfassung(v) || !K.Leute.KannKlettern(wer) || !K.Ruhm.PlantNochNeues(wer) || K.Beziehungen.Kinder(wer) > 0 && Bedeutung(wer) != Karriere.Bedeutung.Lebensinhalt) return null; var w = Wesen(wer); var kraft = Kraefte(wer); var sinn = Sieht(wer, k, w, kraft); var hier = R.Berg(f.Ziel); var ab = f.Rueckkehr; Routenwahl? best = null;
        // Hat es nicht geklappt, überlegt er zuerst, ob er es an derselben Linie noch einmal versucht (P225). Ob die Tage reichen, sagt unten der Kalender
        bool nochmal = gescheitert && Route(f.Ziel, f.Route) is { } alt && NochEinVersuch(wer, f.Ziel, f.Route, 99, Tourtage(f.Ziel, alt.Route), 1) == Versuchsantwort.Ja; var gewicht = v >= 60 ? Zielgewicht.Normal : Zielgewicht.Gross;
        foreach (var b in MitBlatt)
        {
            if (b.Expedition && (b.Id == f.Ziel || DiesesJahrDort(wer, b.Id, ab.Year))) continue;      // war die Zeit um, fahren sie heim und kommen frühestens im nächsten Jahr wieder (BERICHT_WM_EXPEDITIONEN Frage 4)
            if (b.Info.Gebiet != hier.Info.Gebiet || K.Expeditionen.DarfSelbstPlanen(wer, b.Id) is not null || b.Expedition && f.Leute.Count < 2 || !(Darf(wer, b, ab) || K.Expeditionen.WuerdeHeimlich(wer, b.Id, ab)) || !K.Zeit.GuteMonate(b.Id).Contains(ab.Month) || K.Zeit.Sicherheit(b.Id, ab) == Unsicherheit.Krieg && !Mutig(w)) continue; bool eigenes = k.Traum?.Berg == b.Id || k.Kleine.Any(z => z.Berg == b.Id) || k.Merkliste.Any(m => m.Ziel == b.Id);
            if (!eigenes && v < 60 || b.Id == f.Ziel && !gescheitert) continue; foreach (var r in Machbar(k, b.Id)) if ((nochmal || !(b.Id == f.Ziel && r.Route.Id == f.Route)) && Bewerte(sinn, b, r, eigenes ? Zielgewicht.Gross : gewicht, false, false, R.ProjektLuftAb) is { } x) { x = x with { Gefallen = x.Gefallen * (eigenes ? 4 : 1) }; if (best is null || x.Gefallen > best.Gefallen) best = x; }
        }
        if (best is null || best.Gefallen < 1) return null; if (!SelbstDran(wer) && K.Expeditionen.VonHierAus(f.Nr, wer, best.Berg.Id, ab) == Weiterweg.Nein) return null; int tage = Bergtage(best.Berg.Id, best.Route); var reise = K.Zeit.Reise(wer, best.Berg.Id, ab); var bis = ab.AddDays(tage + reise.TageZurueck + reise.TageHin); if (!Kalenderfrei(wer, k, ab, bis, 0) || !DarfFehlen(wer, ab, bis, best.Groesse >= Zielgroesse.Gross ? Zielgewicht.Gross : Zielgewicht.Normal)) return null;
        // Muss er die Genehmigung umschreiben lassen, wartet er, bis das Amt geantwortet hat (P185, REDWM 55)
        if (K.Expeditionen.VonHierAus(f.Nr, wer, best.Berg.Id, ab) == Weiterweg.Umschreiben && K.Heute.AddDays(K.Expeditionen.Umschreiben(f.Nr, best.Berg.Id).Tage) is var darf && darf > ab) { ab = darf; if (!Kalenderfrei(wer, k, ab, ab.AddDays(tage + reise.TageZurueck + reise.TageHin), 0)) return null; }
        double monate = (Tag(ab) - HeuteNr + tage) / 30.4; int kosten = Math.Max(0, (int)(K.Geld.Kosten(wer, best.Berg.Id, Art(best.Berg), f.Leute.Count, ab, tage).Summe / (double)Math.Max(1, f.Leute.Count) + R.UnterwegsImMonat(best.Berg.Info.Laender[0], ab.Year) * monate)); return K.Geld.Konto(wer) - Zurueckgelegt(wer) < kosten * 1.3 + reise.Kosten / 2.0 ? null : (best, ab, tage, kosten);
    }

    public AndereTeams.Zielart WasWillTeam(Fahrt f)
    {
        if (R.Finde(f.Ziel) is not { } b) return AndereTeams.Zielart.Hinauf; var wie = Zielart.Egal; if (_kopf.TryGetValue(f.Leiter, out var k)) foreach (var v in k.Kleine.Append(k.Traum).OfType<Vorsatzstand>()) { var s = R.Ziel(v.Nr).Suche; if (s.AmBerg && (v.Berg.Length > 0 ? v.Berg == f.Ziel : PasstBerg(f.Leiter, s, b))) wie |= s.Wie; }
        if ((wie & (Zielart.Allein | Zielart.OhneSeil)) != 0 && f.Leute.Count == 1 || (wie & Zielart.Tempo) != 0) return AndereTeams.Zielart.AlleinOderSchneller; if (!K.Ruhm.SchonGeschafft(f.Ziel) || Route(f.Ziel, f.Route) is { Route.Bekannt: false }) return AndereTeams.Zielart.AlsErster; string land = Wer(f.Leiter).Land;
        return (wie & Zielart.ErsterAusDemLand) != 0 && !K.Ruhm.ChronikAm(f.Ziel).Any(e => e.Wer.Any(w => K.Bestand.Finde(w)?.Kletterer.Land == land)) ? AndereTeams.Zielart.ErsterDesLandes : AndereTeams.Zielart.Hinauf;
    }

    /// <summary>Wohin der Spieler nach dieser Fahrt gleich weiterwill (P286, P342).</summary>
    private readonly SortedDictionary<int, (string Ziel, string Route)> _danach = new();
    public void NimmDanach(int fahrtNr, Tourvorschlag v) => _danach[fahrtNr] = (v.Ziel, v.Route);
    /// <summary>ANNAHME: höchstens fünf zur Auswahl. Ohne eigenes Ziel und ohne das eines Freundes geht man nur ab Verfassung 60, unter 40 fährt man heim (P286).</summary>
    public IReadOnlyList<Tourvorschlag> KleinereZiele(int fahrtNr, DateOnly ab)
    {
        int wer = K.Spieler; if (!K.SpielerLebt || K.Fahrten.Finde(fahrtNr) is not { } f || !_kopf.TryGetValue(wer, out var k)) return Array.Empty<Tourvorschlag>(); double v = K.Leute.Verfassung(wer); if (R.HeimMitVerfassung(v)) return Array.Empty<Tourvorschlag>(); var hier = R.Berg(f.Ziel); var sinn = Sieht(wer, k, Wesen(wer), Kraefte(wer)); sinn.Alles = true; var l = new List<(Tourvorschlag V, double Wert)>();
        bool Will(int w, string berg) => _kopf.TryGetValue(w, out var x) && (x.Traum?.Berg == berg || x.Kleine.Any(z => z.Berg == berg) || x.Merkliste.Any(m => m.Ziel == berg));
        foreach (var b in MitBlatt)
        {
            if (b.Id == f.Ziel || b.Info.Gebiet != hier.Info.Gebiet || b.Hoehe >= hier.Hoehe || !K.Zeit.GuteMonate(b.Id).Contains(ab.Month) || K.Expeditionen.VonHierAus(f.Nr, wer, b.Id, ab) == Weiterweg.Nein) continue; bool meins = Will(wer, b.Id), freund = f.Leute.Any(w => w != wer && K.Bestand.Lebt(w) && K.Beziehungen.Sympathie(wer, w) >= R.FreundAb && Will(w, b.Id)); if (!meins && !freund && v < 60) continue;
            Routenwahl? best = null; foreach (var r in Machbar(k, b.Id)) if (Bewerte(sinn, b, r, Zielgewicht.Gross, false, false, R.ProjektLuftAb) is { } x && (best is null || x.Gefallen > best.Gefallen)) best = x; if (best is null) continue; int tage = Bergtage(b.Id, best.Route); var reise = K.Zeit.Reise(wer, b.Id, ab); if (!K.Fahrten.Frei(wer, ab, ab.AddDays(tage + reise.TageZurueck), f)) continue;
            int kosten = Math.Max(0, (int)(K.Geld.Kosten(wer, b.Id, Art(b), f.Leute.Count, ab, tage).Summe / (double)Math.Max(1, f.Leute.Count) + R.UnterwegsImMonat(b.Info.Laender[0], ab.Year) * tage / 30.4)); if (K.Geld.Konto(wer) - Zurueckgelegt(wer) < kosten) continue; l.Add((new Tourvorschlag(Vorhabenart.Tour, b.Id, best.Route, ab, tage, kosten, Array.Empty<int>()), best.Gefallen + (meins ? 200 : freund ? 100 : 0)));
        }
        return l.OrderByDescending(x => x.Wert).ThenBy(x => x.V.Ziel, StringComparer.Ordinal).Take(5).Select(x => x.V).ToArray();
    }

    /// <summary>Bucht das nächste Ziel gleich von hier aus. Wer nicht mehr will oder kann, fährt heim.</summary>
    /// <param name="wer">Wer es vorschlägt, sonst der Leiter.</param>
    private Fahrt? Weiter(Fahrt f, Routenwahl x, DateOnly ab, int tage, int wer = 0)
    {
        if (wer == 0) wer = f.Leiter; string ziel = x.Berg.Id; var reise = K.Zeit.Reise(wer, ziel, ab); var team = f.Leute.Where(l => l == wer || K.Bestand.Lebt(l) && !SelbstDran(l) && K.Fahrten.Frei(l, ab, ab.AddDays(tage + 2 * reise.TageHin + 2)) && !R.HeimMitVerfassung(K.Leute.Verfassung(l)) && WasSagtEr(l, wer, ziel, x.Route, ab, ab.AddDays(tage + reise.TageZurueck), Art(x.Berg), f.Leute.Count, false).Ja).ToList();
        if (team.Count < 2 && !x.Allein) return null; if (K.Fahrten.Plane(new Fahrtplan(Kennung, Art(x.Berg), ziel, x.Route, wer, team, ab, tage), schonDort: true).Fahrt is not { } neu) return null; if (K.Expeditionen.VonHierAus(f.Nr, wer, ziel, ab) is var wie && wie != Weiterweg.Nein) K.Expeditionen.GehtWeiter(f.Nr, neu.Nr, wie); if (neu.Stand != Fahrtstand.Geplant) return null; Notiere(neu, 0, x.Groesse >= Zielgroesse.Gross ? Vorhabenart.Projekt : Vorhabenart.Tour);
        // Jeder hat die Rückfahrt schon bezahlt und zahlt beim nächsten Aufbruch wieder hin und zurück. Beides fällt weg, dafür kommt die kurze Strecke dazu
        foreach (int l in team) SpartDieHeimreise(l, f, neu.Nr, ziel, ab); Melde(new ZiehtWeiter(f, neu)); return neu;
    }
    private void SpartDieHeimreise(int wer, Fahrt von, int neu, string ziel, DateOnly ab)
    {
        // Der Spieler wählt selbst, womit er weiterfährt. Er zahlt die neue Strecke, wenn es losgeht, und bekommt die alte Heimfahrt zurück
        if (wer == K.Spieler && K.Zeit.ZiehtWeiter(neu, von.Nr) is { } schon) { K.Geld.SpartHeimreise(neu, wer, schon); K.Geld.Zahle(wer, (int)(R.UnterwegsImMonat(R.Berg(ziel).Info.Laender[0], ab.Year) * (Tag(ab) - HeuteNr) / 30.4), Zahlgrund.Wohnen); return; }
        // Was andere bezahlt haben, spart er nicht. Ab jetzt zahlt er selbst
        int preis = K.Zeit.Weiterweg(wer, von.Ziel, ziel, K.Heute)?.Preis ?? 0, gespart = (K.Geld.WerZahltReise(von.Nr, wer) == Reisezahler.Selbst ? K.Zeit.Reise(wer, von.Ziel, von.Abreise).Kosten / 2 : 0) + (K.Geld.ReiseFrei(neu, wer) ? 0 : K.Zeit.Reise(wer, ziel, ab).Kosten / 2 - preis); if (gespart > 0) K.Geld.SpartHeimreise(neu, wer, gespart); K.Geld.Zahle(wer, (int)(R.UnterwegsImMonat(R.Berg(ziel).Info.Laender[0], ab.Year) * (Tag(ab) - HeuteNr) / 30.4), Zahlgrund.Wohnen);
    }

    /// <summary>Geht beides, verschiebt er das Kleinere (P227). Das geht nur mit einer Tour, die er selbst leitet und für die er keine Genehmigung braucht, und nur, wenn bald danach alle können. Gibt den neuen Tag.</summary>
    private DateOnly? GehtBeides(int wer, Fahrt alt, DateOnly? bisNeu)
    {
        if (bisNeu is not { } bis || alt.Leiter != wer || alt.Stand != Fahrtstand.Geplant || alt.Art != Fahrtart.Tour || K.Expeditionen.Genehmigung(wer, alt.Ziel, alt.Abreise, alt.Leute.Count).Stand != Genehmigungsstand.Unnoetig) return null; int dauer = Tag(alt.Rueckkehr) - Tag(alt.Abreise); var gut = K.Zeit.GuteMonate(alt.Ziel);
        for (int d = 7; d <= R.NeuNachdenken; d += 7) { var ab = bis.AddDays(d); if (!gut.Contains(ab.Month) || !alt.Leute.All(l => K.Fahrten.Frei(l, ab, ab.AddDays(dauer), alt)) || !DarfFehlen(wer, ab, ab.AddDays(dauer - 1), Zielgewicht.Normal)) continue; return ab; } return null;
    }

    // ---- Besseres Angebot (P227) ------------------------------------------------------------------------------------------------------------------

    public Angebotsantwort BesseresAngebot(int wer, Fahrt alt, string ziel, string route, int kosten, DateOnly? bisNeu = null)
    {
        var a = Gewicht(wer, alt.Ziel, alt.Route); var n = Gewicht(wer, ziel, route); bool bezahlt = Tag(alt.Abreise) - HeuteNr <= (alt.Art == Fahrtart.Expedition ? R.FristExpedition : R.FristTour); double verlust = bezahlt ? K.Geld.Kosten(wer, alt.Ziel, alt.Art, alt.Leute.Count, alt.Abreise, Tag(alt.BergBis) - Tag(alt.BergAb) + 1).Posten.Where(p => p.Was is Zahlgrund.Traeger or Zahlgrund.Reise or Zahlgrund.Genehmigung or Zahlgrund.Nachschub).Sum(p => p.Betrag) / (double)Math.Max(1, alt.Leute.Count) : 0; double da = Math.Max(0, K.Geld.Konto(wer));
        return R.Angebot(a, n, n >= a && GehtBeides(wer, alt, bisNeu) is not null, verlust, da, kosten, da - verlust + (n >= Zielgewicht.Gross ? K.Geld.TrautSichKredit(wer, n == Zielgewicht.Traum) : 0), alt.Leiter != wer, Wesen(wer), alt.Leiter != wer && K.Beziehungen.Sympathie(wer, alt.Leiter) >= R.FreundAb);
    }
}
