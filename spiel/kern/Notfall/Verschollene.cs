using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Notfall;

/// <summary>
/// Was über Tote am Berg gilt (P308, Vorlage verschollen.py, Zahlen in daten/verschollen.json): wo sie liegen, wer sie findet und was man dann erfährt.
/// </summary>
public sealed class Verschollenregeln
{
    private readonly double _abgestuerzt, _sonst, _aufRoute, _daneben, _wieWeit; private readonly (double M, double Chance)[] _gut, _schlecht; private readonly int _gletscherVon, _gletscherBis;

    public Verschollenregeln(JsonElement d)
    {
        var f = d.GetProperty("spaeter_gefunden"); var w = f.GetProperty("weit_weg_liegt_auf_der_route"); _abgestuerzt = w.GetProperty("abgestürzt").GetDouble(); _sonst = w.GetProperty("erschöpft, erfroren oder krank").GetDouble();
        w = f.GetProperty("gruppen_weit_weg_auf_derselben_route"); _aufRoute = w.GetProperty("liegt auf der Route").GetDouble(); _daneben = w.GetProperty("liegt daneben").GetDouble(); _gletscherVon = f.GetProperty("gletscher_jahre")[0].GetInt32(); _gletscherBis = f.GetProperty("gletscher_jahre")[1].GetInt32();
        static (double, double)[] T(JsonElement e) => e.EnumerateObject().Select(p => (double.Parse(p.Name, System.Globalization.CultureInfo.InvariantCulture), p.Value.GetDouble())).OrderBy(p => p.Item1).ToArray();
        w = f.GetProperty("in_der_naehe"); _gut = T(w.GetProperty("gute_sicht_m")); _schlecht = T(w.GetProperty("nacht_nebel_sturm_m")); _wieWeit = d.GetProperty("dann_klaert_sich").GetProperty("wie_weit_er_war").GetDouble();
    }

    /// <summary>Liegt er unter einer Lawine oder in einer Spalte?</summary>
    public static bool Begraben(Todesursache u) => u is Todesursache.Lawine or Todesursache.Spalte;
    /// <summary>In diesem Jahr gibt ihn der Gletscher frei.</summary>
    public int FreiAb(int jahr, Zufall w) => jahr + (int)w.RandInt(_gletscherVon, _gletscherBis);
    /// <summary>Weit weg vom Spieler wird beim Tod gewürfelt, ob er auf der Route liegt.</summary>
    public double LiegtAufRoute(Todesursache u) => Begraben(u) ? 0 : u == Todesursache.Sturz ? _abgestuerzt : _sonst;
    /// <summary>Chance, dass jemand ihn sieht, der so weit an ihm vorbeigeht.</summary>
    /// <param name="zugedeckt">Unter Neuschnee oder hinter einer Kante sieht ihn niemand.</param>
    public double SiehtIhn(double meter, bool schlechteSicht, bool zugedeckt = false) { if (!zugedeckt) foreach (var (m, c) in schlechteSicht ? _schlecht : _gut) if (meter <= m) return c; return 0; }
    /// <summary>Chance für eine Gruppe weit weg auf derselben Route.</summary>
    public double FindetFern(bool aufRoute) => aufRoute ? _aufRoute : _daneben;
    /// <summary>Wie oft man auch erfährt, wie weit er gekommen ist.</summary>
    public double WieWeit => _wieWeit;
}

/// <summary>
/// Einer, der am Berg geblieben ist. Das Spiel weiß immer, was wirklich war. Was die Leute wissen, sagt <see cref="Bekannt"/>, und nur das darf in Chronik, News und Profil stehen (P308).
/// </summary>
public sealed class ToterAmBerg
{
    public required int Nummer { get; init; }
    /// <summary>Ordner der Gegend.</summary>
    public required string Gegend { get; init; }
    /// <summary>Route oder Linie, auf der er unterwegs war, null ohne.</summary>
    public string? Linie { get; init; }
    public required int Feld { get; init; }
    public required DateOnly Tag { get; init; }
    public required Todesursache Ursache { get; init; }
    /// <summary>Wer unter Schnee oder Eis liegt, den findet bis zu diesem Jahr niemand.</summary>
    public int? BegrabenBis { get; init; }
    public bool AufRoute { get; init; }
    /// <summary>Weiß man, was ihm passiert ist und wo er liegt? Sonst ist er verschwunden.</summary>
    public bool Bekannt { get; internal set; }
    /// <summary>Hat man ihn ins Tal gebracht?</summary>
    public bool Geborgen { get; internal set; }
    /// <summary>Wo man ihn zuletzt gesehen hat. Für Verschwundene zählt nur der höchste Punkt bis dahin (P190).</summary>
    public required int ZuletztFeld { get; init; }
    public required DateOnly ZuletztTag { get; init; }
    public required double HoechsterGesehenM { get; init; }
    public required double HoechsterWirklichM { get; init; }
    /// <summary>War er wirklich am Ziel, ohne dass es jemand sah? Bekannt wird es erst mit <see cref="WieWeitGeklaert"/>.</summary>
    public bool WarOben { get; init; }
    public DateOnly? GefundenAm { get; internal set; }
    public bool WieWeitGeklaert { get; internal set; }

    public bool Offen(int jahr) => !Geborgen && (BegrabenBis is not { } b || jahr >= b);
    /// <summary>Schlüssel der Todesart, so wie sie überall stehen darf.</summary>
    public string Todesart => Bekannt ? Koerpertexte.Schluessel(Ursache) : "notfall.tod_verschwunden";
    /// <summary>Bis so weit hinauf zählt seine Tour, null solange offen ist, ob er oben war.</summary>
    public double HoechsterPunkt => WieWeitGeklaert ? HoechsterWirklichM : HoechsterGesehenM;

    internal JsonObject Speichern()
    {
        var o = new JsonObject { ["nr"] = Nummer, ["gegend"] = Gegend, ["feld"] = Feld, ["tag"] = Tag.DayNumber, ["ursache"] = (int)Ursache, ["zuletzt"] = new JsonArray(ZuletztFeld, ZuletztTag.DayNumber), ["hoch"] = new JsonArray(HoechsterGesehenM, HoechsterWirklichM), ["ja"] = new JsonArray(AufRoute, Bekannt, Geborgen, WarOben, WieWeitGeklaert) };
        if (Linie is not null) o["linie"] = Linie; if (BegrabenBis is { } b) o["bis"] = b; if (GefundenAm is { } g) o["gefunden"] = g.DayNumber; return o;
    }
    internal static ToterAmBerg Laden(JsonObject o)
    {
        var j = o["ja"]!.AsArray().Select(x => x!.GetValue<bool>()).ToArray();
        return new() { Nummer = o["nr"]!.GetValue<int>(), Gegend = o["gegend"]!.GetValue<string>(), Linie = o["linie"]?.GetValue<string>(), Feld = o["feld"]!.GetValue<int>(), Tag = DateOnly.FromDayNumber(o["tag"]!.GetValue<int>()), Ursache = (Todesursache)o["ursache"]!.GetValue<int>(), BegrabenBis = o["bis"]?.GetValue<int>(), ZuletztFeld = o["zuletzt"]![0]!.GetValue<int>(), ZuletztTag = DateOnly.FromDayNumber(o["zuletzt"]![1]!.GetValue<int>()), HoechsterGesehenM = o["hoch"]![0]!.GetValue<double>(), HoechsterWirklichM = o["hoch"]![1]!.GetValue<double>(), AufRoute = j[0], Bekannt = j[1], Geborgen = j[2], WarOben = j[3], WieWeitGeklaert = j[4], GefundenAm = o["gefunden"] is { } g ? DateOnly.FromDayNumber(g.GetValue<int>()) : null };
    }
}

/// <summary>Alle, die am Berg geblieben sind, in allen Gegenden. Steht im Spielstand.</summary>
public sealed class Verschollene
{
    private readonly List<ToterAmBerg> _alle = new();
    public IReadOnlyList<ToterAmBerg> Alle => _alle;
    public IEnumerable<ToterAmBerg> Verschwunden => _alle.Where(t => !t.Bekannt);
    public void Dazu(ToterAmBerg t) { _alle.RemoveAll(x => x.Nummer == t.Nummer); _alle.Add(t); }

    /// <summary>
    /// Jemand kommt vorbei. Gibt, wen er dabei findet und noch niemand gefunden hat. Gemessen wird bis zur Mitte des Felds, in dem er liegt.
    /// ANNAHME: Hinter dem Nachbarfeld ist immer Gelände dazwischen, und auf demselben Feld geht man im Schnitt ein Viertel der Breite an ihm vorbei.
    /// </summary>
    /// <param name="wer">Nummer dessen, der vorne geht. Gewürfelt wird je Toter, Finder und Tag einmal, egal wie viele Felder er dort quert.</param>
    public List<ToterAmBerg> Vorbei(Verschollenregeln r, Gelaende g, IReadOnlyList<int> felder, int wer, DateOnly tag, bool schlechteSicht, Func<int, bool> neuschnee)
    {
        var l = new List<ToterAmBerg>(); if (_alle.Count == 0) return l;
        foreach (var t in _alle)
        {
            if (t.Gegend != g.Ordner || !t.Offen(tag.Year) || t.GefundenAm is not null || t.Bekannt) continue; double m = double.MaxValue;
            foreach (int f in felder)
                if (f == t.Feld) m = Math.Min(m, Math.Sqrt(g.Flaeche[f]) / 4); else if (g.SindNachbarn(f, t.Feld)) { double x = (double)g.X[f] - g.X[t.Feld], y = (double)g.Y[f] - g.Y[t.Feld], z = (double)g.Z[f] - g.Z[t.Feld]; m = Math.Min(m, Math.Sqrt(x * x + y * y + z * z)); }
            double c = m == double.MaxValue ? 0 : r.SiehtIhn(m, schlechteSicht, neuschnee(t.Feld)); if (c > 0 && Wurf[((long)t.Nummer * 7919 + wer) * 65536 + tag.DayNumber % 65536] < c) l.Add(t);
        }
        return l;
    }
    private static readonly FesterWurf Wurf = new("notfall|vorbei");

    /// <summary>Eine Gruppe weit weg vom Spieler geht diese Route. Gibt, wen sie findet.</summary>
    public List<ToterAmBerg> FernVorbei(Verschollenregeln r, string linie, int jahr, Zufall w) => _alle.Where(t => t.Linie == linie && t.Offen(jahr) && t.GefundenAm is null && !t.Bekannt && w.Random() < r.FindetFern(t.AufRoute)).ToList();

    /// <summary>Er ist gefunden: Die Ursache steht fest, und in der Hälfte der Fälle weiß man auch, wie weit er kam.</summary>
    public static void Gefunden(Verschollenregeln r, ToterAmBerg t, DateOnly tag, Zufall w) { t.GefundenAm = tag; t.Bekannt = true; t.WieWeitGeklaert = w.Random() < r.WieWeit; }

    public JsonArray Speichern() => new(_alle.Select(t => (JsonNode?)t.Speichern()).ToArray());
    public static Verschollene Laden(JsonArray? a) { var v = new Verschollene(); if (a is not null) foreach (var x in a) v._alle.Add(ToterAmBerg.Laden(x!.AsObject())); return v; }
}
