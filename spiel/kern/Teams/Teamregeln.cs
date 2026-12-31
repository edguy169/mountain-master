using System.Globalization;
using System.Text.Json;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.AndereTeams;

/// <summary>Alle Zahlen für andere Teams am Berg, einmal gelesen (S4.6): Hobbyleute (P91), wie viel los ist (P80), Konkurrenten (P285), Firmen (P166).</summary>
public sealed class Teamregeln
{
    // Hobbyleute
    public int LeuteVon { get; } public int LeuteBis { get; }
    internal readonly int[] Niveau; internal readonly double[] NiveauAnteil; internal readonly double Genau, Darunter, EineFuenf, ZweiFuenf, EineSechs; internal readonly int Hoechstens, StaerkeAb;
    // Andrang
    private readonly SortedDictionary<int, double> _schwere = new(); private readonly (double Bis, double Mal)[] _zustieg; private readonly double _zustiegWeiter; private readonly double _bestes, _maessig, _schlecht, _sturm;
    public double HoechstensM { get; }
    private readonly Dictionary<string, (int Ab, double Gruppen, int Hoechstens)[]> _los = new(StringComparer.Ordinal); private readonly int[] _jahre; private readonly double[] _malJeJahr;
    private readonly Dictionary<string, int[]> _guteMonate = new(StringComparer.Ordinal), _vonHand = new(StringComparer.Ordinal);
    // Begegnen
    public double RufweiteM { get; } public double VorlassenUnter { get; }
    /// <summary>So weit auseinander stehen Basislager, deren Leute sich besuchen.</summary>
    public double BesuchM { get; }
    /// <summary>So weit vom Spieler wird nur noch in ganzen Etappen gerechnet.</summary>
    public double FernAbM { get; }
    /// <summary>So gern muss ein Stolzer jemanden haben, damit er einen Fehler zugibt (P297).</summary>
    public double StolzGibtZuAb { get; }
    public Konkurrenz Konkurrenz { get; }
    public Firmenregeln Firmen { get; }

    public Teamregeln(Datenbestand daten)
    {
        var d = daten["andere_teams"]; static double Z(JsonElement e, string n) => e.GetProperty(n).GetDouble();
        var h = d.GetProperty("hobbyleute"); var l = h.GetProperty("leute_je_gruppe"); (LeuteVon, LeuteBis) = (l[0].GetInt32(), l[1].GetInt32());
        var n = h.GetProperty("grundniveau_prozent").EnumerateObject().ToArray(); Niveau = n.Select(p => int.Parse(p.Name, CultureInfo.InvariantCulture)).ToArray(); NiveauAnteil = n.Select(p => p.Value.GetDouble()).ToArray();
        Genau = Z(h, "genau"); Darunter = Z(h, "darunter"); Hoechstens = h.GetProperty("hoechstens").GetInt32(); StaerkeAb = h.GetProperty("staerke_ab_grundniveau").GetInt32(); EineFuenf = Z(h, "eine_auf_5"); ZweiFuenf = Z(h, "zwei_auf_5"); EineSechs = Z(h, "eine_auf_6");
        var a = d.GetProperty("andrang"); foreach (var p in a.GetProperty("schwere").EnumerateObject()) _schwere[int.Parse(p.Name, CultureInfo.InvariantCulture)] = p.Value.GetDouble();
        _zustieg = a.GetProperty("zustieg_bis_stunden").EnumerateArray().Select(x => (x[0].GetDouble(), x[1].GetDouble())).ToArray(); _zustiegWeiter = Z(a, "zustieg_weiter"); HoechstensM = Z(a, "hoechstens_m");
        var w = a.GetProperty("wetter"); _bestes = Z(w, "bestes"); _maessig = Z(w, "maessig"); _schlecht = Z(w, "schlecht"); _sturm = Z(w, "sturm");
        var los = daten["wie_viel_los"]; var stufen = los.GetProperty("stufen").EnumerateObject().ToDictionary(p => p.Name, p => (Z(p.Value, "gruppen_an_einem_schoenen_tag_1963"), p.Value.GetProperty("hoechstens").GetInt32()), StringComparer.Ordinal);
        foreach (var p in los.GetProperty("ziele").EnumerateObject())
        {
            // Die meisten Berge haben eine Stufe für alle Jahre, einzelne steigen auf
            (int, double, int) Eine(int ab, JsonElement v) { var (g, hoechst) = stufen[v.GetString()!]; return (ab, g, hoechst); }
            _los[p.Name] = p.Value.ValueKind == JsonValueKind.String ? new[] { Eine(0, p.Value) } : p.Value.EnumerateObject().Select(j => Eine(int.Parse(j.Name, CultureInfo.InvariantCulture), j.Value)).OrderBy(j => j.Item1).ToArray();
        }
        (_jahre, _malJeJahr) = Jahreswerte.Tabelle(los.GetProperty("mal_je_jahr"));
        foreach (var k in daten["reisezeit"].GetProperty("von_hand").GetProperty("zonen").EnumerateObject()) _vonHand[k.Name] = k.Value.EnumerateArray().Select(x => x.GetInt32()).ToArray();
        foreach (var k in daten["reisezeit"].GetProperty("klima").EnumerateObject()) { var m = k.Value.GetProperty("gute_monate").EnumerateArray().Select(x => x.GetInt32()).ToArray(); foreach (var z in k.Value.GetProperty("zonen").EnumerateArray()) _guteMonate[z.GetString()!] = m; }
        var b = d.GetProperty("begegnen"); RufweiteM = Z(b, "rufweite_m"); VorlassenUnter = Z(b, "vorlassen_unter_tempo"); BesuchM = Z(b, "besuch_m"); FernAbM = Z(d.GetProperty("fern"), "ab_m"); StolzGibtZuAb = Z(d.GetProperty("steine"), "stolz_gibt_zu_ab_sympathie");
        Konkurrenz = new Konkurrenz(daten["am_selben_berg"]); Firmen = new Firmenregeln(daten["firmen_am_berg"], d.GetProperty("firmen"), daten["jahreszeiten"]);
    }

    /// <summary>Hobbygruppen an einem schönen Tag in der Saison an diesem Berg und wie viele es höchstens sind (P80).</summary>
    public (double Gruppen, int Hoechstens) Los(string ziel, int jahr) => _los.TryGetValue(ziel, out var l) && l.LastOrDefault(x => x.Ab <= jahr) is { Hoechstens: > 0 } x ? (x.Gruppen * MalJeJahr(jahr), x.Hoechstens) : (0, 0);
    public double MalJeJahr(int jahr) => Jahreswerte.Gleitend(_jahre, _malJeJahr, jahr);
    /// <summary>Wie gern eine Route dieser Schwere gegangen wird. Über Stufe 6 geht dort keine Hobbygruppe.</summary>
    public double Schwere(int stufe) { foreach (var (bis, mal) in _schwere) if (stufe <= bis) return mal; return 0; }
    public double Zustieg(double stunden) { foreach (var (bis, mal) in _zustieg) if (stunden <= bis) return mal; return _zustiegWeiter; }
    /// <summary>Ist in diesem Monat Saison? Es zählen die guten Monate der Gegend (P244).</summary>
    /// <param name="inDerKarriere">In heißen Felsgebieten gelten dort die Monate von Hand, wie bei der Planung und auf der Weltkarte (FIX-9). Eine einzelne Tour rechnet wie bisher.</param>
    public bool Saison(string zone, int monat, bool inDerKarriere = false) => inDerKarriere && _vonHand.TryGetValue(zone, out var h) ? Array.IndexOf(h, monat) >= 0 : _guteMonate.TryGetValue(zone, out var m) && Array.IndexOf(m, monat) >= 0;

    /// <summary>
    /// Das Wetter zur Startzeit ändert die Menge. Bestes Wetter ist ein guter Tag, mäßig ist die gute Lage mit Wind, Nebel oder etwas Niederschlag (ANNAHME, das Konzept nennt nur die Namen).
    /// </summary>
    public double Wetter(IReadOnlyList<Wetterschritt> tag, double startUhr)
    {
        var s = tag[startUhr < 8 ? 0 : startUhr < 16 ? 1 : 2]; if (s.Phase == Phase.Sturm || s.Wind >= Windstufe.Sturm) return _sturm;
        return s.Phase == Phase.Schlecht ? _schlecht : Welt.Wetter.GuterTag(tag) ? _bestes : _maessig;
    }
}
