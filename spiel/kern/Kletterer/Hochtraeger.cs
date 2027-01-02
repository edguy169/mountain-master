using System.Text.Json;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

/// <summary>Die vier Stufen der Hochträger (P163). Die Stufe sagt nur, wie gut jemand wahrscheinlich ist, entscheidend ist sein echtes Können.</summary>
public enum Hochtraegerstufe : byte { Einfach, Solide, SehrGut, Spitze }

public sealed partial class Kletterer
{
    /// <summary>Ist er als Hochträger angeheuert, seine Stufe, sonst null. Am Berg gilt für ihn alles wie für jeden anderen, nur zum Gipfel geht er nie (P163).</summary>
    public Hochtraegerstufe? Hochtraeger { get; internal set; }
    public bool DarfZumGipfel => Hochtraeger is null;
}

/// <summary>Was in daten/hochtraeger.json steht: wer als Hochträger kommt, was er kann, woher er stammt und was er kostet (P163 bis P165). Ohne eigenen Stand.</summary>
public sealed class Hochtraegerregeln
{
    private sealed record Stufe(double AmTag, double Familie, int[] Punkte, double[] PunkteGewicht, int Hoehe, int Kraft, int Ausdauer, string[] Profile, double[] ProfileGewicht);

    /// <summary>Was jeder für die Expedition bekommt und danach behält (P140), zusammen rund 200 M.</summary>
    public static readonly IReadOnlyList<string> Ausruestung = new[] { Bewegung.Teil.Steigeisen, Bewegung.Teil.Pickel, Bewegung.Teil.Helm, Bewegung.Teil.Steigklemmen, Packliste.Biwaksack };

    // ANNAHME: Das Alter nennt das Konzept nicht. Genommen ist die Spanne der Leute aus Vorlagen (P334).
    internal const int AlterVon = Startregeln.VorlageAlterVon, AlterBis = Startregeln.VorlageAlterBis;

    private static readonly Dictionary<string, (string Profil, Schwerpunkt Schwerpunkt)> Profile = new(StringComparer.Ordinal)
    {
        ["hoehe"] = ("HIGH_ALTITUDE", Schwerpunkt.Hoehe), ["ausdauer"] = ("ENDURANCE_SPEED", Schwerpunkt.AusdauerTempo), ["ueberleben"] = ("SURVIVAL_EXPLORER", Schwerpunkt.UeberlebenEntdecken),
        ["eis"] = ("ICE_MIXED", Schwerpunkt.EisMixed), ["allrounder"] = ("ALL_ROUNDER", Schwerpunkt.Allrounder), ["leitung"] = ("EXPEDITION_LEADER", Schwerpunkt.Expeditionsleitung),
    };

    /// <summary>Länder der Karte, in denen es Hochträger gibt, und wie sie bei den Kletterern heißen.</summary>
    private static readonly Dictionary<string, string> Herkunft = new(StringComparer.Ordinal)
    {
        ["Nepal"] = "NEPALESE", ["Indien"] = "INDIAN", ["Pakistan"] = "PAKISTANI", ["China"] = "CHINESE", ["Peru"] = "PERUVIAN", ["Bolivien"] = "BOLIVIAN", ["Ecuador"] = "ECUADORIAN", ["Kolumbien"] = "COLOMBIAN", ["Argentinien"] = "ARGENTINIAN", ["Chile"] = "CHILEAN",
        // ANNAHME (FIX-7, Frage): Bhutanische Kletterer kennt das Spiel nicht, auch keine Namen. Dorthin kommen alle Hochträger aus Nepal, so wie die Spitzenleute im ganzen Himalaya
        ["Bhutan"] = "NEPALESE",
    };

    private readonly Stufe[] _stufen;
    private readonly int _fuehrtAb;
    private readonly Dictionary<string, string> _land = new(StringComparer.Ordinal);

    public Hochtraegerregeln(JsonElement d, JsonElement massivliste)
    {
        static (string[] Was, double[] Wie) Liste(JsonElement o) { var l = o.EnumerateObject().ToArray(); return (l.Select(p => p.Name).ToArray(), l.Select(p => p.Value.GetDouble()).ToArray()); }
        _stufen = new[] { "einfach", "solide", "sehr_gut", "spitze" }.Select(n =>
        {
            var s = d.GetProperty("stufen").GetProperty(n); var (p, pg) = Liste(s.GetProperty("punkte_prozent")); var (profil, g) = Liste(s.GetProperty("profile_prozent"));
            foreach (string x in profil) if (!Profile.ContainsKey(x)) throw new InvalidDataException("Profil " + x);
            return new Stufe(s.GetProperty("m_am_tag").GetDouble(), s.GetProperty("familie_m").GetDouble(), p.Select(x => int.Parse(x, System.Globalization.CultureInfo.InvariantCulture)).ToArray(), pg, s.GetProperty("hoehe_mindestens").GetInt32(), s.GetProperty("kraft_mindestens").GetInt32(), s.GetProperty("ausdauer_mindestens").GetInt32(), profil, g);
        }).ToArray();
        _fuehrtAb = d.GetProperty("trupp_fuehren_ab_fuehrung").GetInt32();
        foreach (var m in massivliste.EnumerateArray())
            if (m.TryGetProperty("land", out var land) && land.ValueKind == JsonValueKind.String && m.TryGetProperty("ziele", out var zl))
                foreach (var z in zl.EnumerateArray()) if (z.TryGetProperty("id", out var id) && id.ValueKind == JsonValueKind.String) _land.TryAdd(id.GetString()!, land.GetString()!.Split(';')[0].Trim());
    }

    /// <summary>Weiß das Spiel, woher die Hochträger dieses Landes kommen?</summary>
    public static bool Kennt(string land) => Herkunft.ContainsKey(land);
    /// <summary>Lohn am Tag in M.</summary>
    public double AmTag(Hochtraegerstufe s) => _stufen[(int)s].AmTag;
    /// <summary>Geld für die Familie, wenn er stirbt.</summary>
    public double FuerDieFamilie(Hochtraegerstufe s) => _stufen[(int)s].Familie;

    /// <summary>Kann er einen Trupp von Lager zu Lager führen? Das gilt für Kletterer genauso (P163).</summary>
    public bool FuehrtTrupp(Koerper k) => k.Koennen(Faehigkeit.Fuehrung) >= _fuehrtAb;

    /// <summary>Land, von dem aus man diesen Berg angeht, ohne Angabe das erste der Karte.</summary>
    public string LandAm(string ziel, string? landDerSeite = null) => landDerSeite ?? _land.GetValueOrDefault(ziel) ?? "";

    /// <summary>
    /// Wen man bekommt. Einfache und solide gibt es immer genug. Fehlen gute, kommt die nächste Stufe darunter, "wer spät fragt, bekommt nur noch einfache und solide" (P164).
    /// </summary>
    /// <param name="vergeben">So viele sehr gute und Spitzenleute haben andere Expeditionen in dieser Saison schon.</param>
    public static int[] Bekommt(Hochtraegerstand stand, IReadOnlyList<int> wunsch, (int SehrGut, int Spitze) vergeben = default)
    {
        var r = wunsch.ToArray();
        int spitze = Math.Min(r[3], Math.Max(0, stand.Spitze - vergeben.Spitze)); r[2] += r[3] - spitze; r[3] = spitze;
        int gut = Math.Min(r[2], Math.Max(0, stand.SehrGute - vergeben.SehrGut)); r[1] += r[2] - gut; r[2] = gut;
        return r;
    }

    /// <summary>Würfelt einen Hochträger und nimmt ihn in die Kartei auf. Er kommt aus dem Land der Bergseite, Spitzenleute im Himalaya sind immer Sherpas aus Nepal (P165).</summary>
    /// <param name="region">Wie in <see cref="Hochtraegerstand.Region"/>.</param>
    /// <param name="land">Land der Bergseite wie auf der Karte, etwa Nepal.</param>
    /// <param name="feste">So viele Punkte hat er genau, 0 würfelt sie nach seiner Stufe.</param>
    public Kletterer Wuerfle(Anlage anlage, Kartei kartei, Zufall r, Hochtraegerstufe stufe, string region, string land, int jahr, int feste = 0)
    {
        var s = _stufen[(int)stufe];
        bool sherpa = stufe == Hochtraegerstufe.Spitze && region == "Himalaya";
        string herkunft = sherpa ? "NEPALESE" : Herkunft.GetValueOrDefault(land) ?? throw new ArgumentException("Hier gibt es keine Hochträger: " + land, nameof(land));
        int punkte = feste > 0 ? feste : r.Choices(s.Punkte, s.PunkteGewicht)[0];
        var (profil, schwerpunkt) = Profile[r.Choices(s.Profile, s.ProfileGewicht)[0]];
        return NeuerKletterer.AlsHochtraeger(anlage, kartei, r, stufe, herkunft, sherpa, punkte, profil, schwerpunkt, s.Hoehe, s.Kraft, s.Ausdauer, jahr);
    }
}

public sealed partial class Spielkern
{
    private Hochtraegerregeln? _hochtraegerregeln;
    private Datenbestand? _hochtraegerregelnAus;

    public Hochtraegerregeln Hochtraegerregeln
    {
        get
        {
            var daten = Daten ?? throw new InvalidOperationException("Der Kern ist noch nicht gestartet");
            if (_hochtraegerregeln is null || !ReferenceEquals(daten, _hochtraegerregelnAus)) (_hochtraegerregeln, _hochtraegerregelnAus) = (new Hochtraegerregeln(daten["hochtraeger"], daten["massivliste"]), daten);
            return _hochtraegerregeln;
        }
    }

    /// <summary>
    /// Heuert Hochträger für die Tour an diesem Berg an, im Jahr der Welt. Fehlen gute, kommen welche der Stufe darunter. Leer, wo es keine gibt.
    /// Es sind Leute wie alle anderen: Können, Charakter, Körper und Name stehen in Kartei und Körpern, nach der Tour verschwinden sie mit <see cref="EntlasseHochtraeger"/>.
    /// </summary>
    /// <param name="wunsch">Wie viele je Stufe, einfach zuerst.</param>
    public List<Kletterer> HeureHochtraeger(string ziel, IReadOnlyList<int> wunsch, string? landDerSeite = null)
    {
        var jahr = (Welt ?? throw new InvalidOperationException("Erst eine Welt bauen")).Jahr;
        if (wunsch.Count != 4 || wunsch.Any(n => n < 0)) throw new ArgumentException("vier Zahlen, einfach zuerst", nameof(wunsch));
        var l = new List<Kletterer>();
        if (jahr.Hochtraeger(ziel, landDerSeite) is not { } stand) return l;
        string land = Hochtraegerregeln.LandAm(ziel, landDerSeite); if (!MountainMaster.Kern.Hochtraegerregeln.Kennt(land)) return l;          // ANNAHME: am Roraima, sonst ist jedes Land bekannt
        // Wer aus dieser Saison schon dabei ist, zählt mit
        int Schon(Hochtraegerstufe s) => Kartei.Alle.Count(k => k.Hochtraeger == s);
        var zahl = MountainMaster.Kern.Hochtraegerregeln.Bekommt(stand, wunsch, (Schon(Hochtraegerstufe.SehrGut), Schon(Hochtraegerstufe.Spitze)));
        for (int s = 0; s < 4; s++) for (int i = 0; i < zahl[s]; i++) l.Add(Hochtraegerregeln.Wuerfle(Anlage, Kartei, Wuerfel, (Hochtraegerstufe)s, stand.Region, land, jahr.Jahr));
        return l;
    }

    /// <summary>Die nepalesischen Führer einer Firma (P166). Sie bringt ihre eigenen Leute mit, auch nach Tibet und in den Karakorum, deshalb zählt nicht, wen es dort gibt (FIX-18).</summary>
    public List<Kletterer> HeureFirmenfuehrer(string ziel, int zahl) => HeureHochtraeger(ziel, new[] { 0, 0, zahl, 0 }, "Nepal");

    /// <summary>Die Expedition ist vorbei: Hochträger werden nicht behalten (P164).</summary>
    /// <param name="nur">Nur diese. Wer bloß zur Probe plant, schickt nur die eigenen wieder fort, die auf der Expedition bleiben.</param>
    public void EntlasseHochtraeger(IReadOnlySet<int>? nur = null)
    {
        foreach (var k in Kartei.Alle.Where(k => k.Hochtraeger is not null && nur?.Contains(k.Nummer) != false).ToArray()) { Kartei.Entferne(k); _koerper.Remove(k.Nummer); }
    }
}
