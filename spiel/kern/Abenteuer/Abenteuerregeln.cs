using System.Globalization;
using System.Text.Json;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Abenteuer;

/// <summary>Die fünf Arten aus P46. Danach richten sich Wasser, Kamele und Vorräte.</summary>
public enum Abenteuerart : byte { Pole, Gletscher, Wueste, Dschungel, Schlucht }
/// <summary>Wo man unterwegs in einem Dorf Essen bekommt (P344).</summary>
public enum Doerfer : byte { Keine, JedeWoche, NurOrte }

/// <summary>Wie ein Boden der Karte zählt.</summary>
/// <param name="Eis">Schnee oder Eis: Man zieht Schlitten, geht auf Ski, schmilzt Schnee und findet nichts zu essen.</param>
public readonly record struct Bodenart(Untergrund Boden, Schneestufe Schnee, bool Eis);

/// <summary>Was für ein Abenteuer in daten/abenteuer.json steht.</summary>
/// <param name="Berg">Bergwert für den Ruhm (P344).</param>
/// <param name="Begangen">So oft war es Ende 1962 schon gemacht, ohne Fahrten mit Motor (P339).</param>
/// <param name="EndeKm">Die Tour hört vor dem Ende der Karte auf.</param>
public sealed record Abenteuerangabe(string Ziel, string Kurz, Abenteuerart Art, double Berg, int Stufe, int LosMonat, int LosTag, double BrunnenKm, Doerfer Doerfer, IReadOnlyList<string> Orte, double? EndeKm, int Begangen, int Allein, int Winter, double? BesteTage, IReadOnlyDictionary<string, string> Boden, int VergleichJahr, (double Von, double Bis)? VergleichTage)
{
    /// <summary>Wer es vor 1963 zuerst geschafft hat und wann, null wenn es niemand war oder niemand mehr weiß.</summary>
    public (int Jahr, IReadOnlyList<string> Wer)? Erste { get; init; }
}

/// <summary>Zahlen und Regeln der Abenteuer aus daten/abenteuer.json (P344). Ohne eigenen Stand. Alles, was es am Berg schon gibt, steht nicht hier, sondern kommt aus <see cref="Abenteuerumfeld"/>.</summary>
public sealed class Abenteuerregeln
{
    public double GehenStunden { get; } public int PauseAlle { get; } public double SchlittenMal { get; } public double WasserKg { get; } public double KamelKg { get; } public double KamelKauf { get; } public double KamelZurueck { get; } public int DorfAlle { get; } public double SkiSpalten { get; }
    /// <summary>ANNAHME: So viele Tage mit schlechter Sicht zählen beim Verirren wie eine Stelle am Berg.</summary>
    public double VerfehltJeTag { get; }
    /// <summary>ANNAHME: Unter diese Energie geht niemand freiwillig, darunter ist man völlig erschöpft.</summary>
    public double EnergieMindestens { get; }
    /// <summary>ANNAHME: So viele Tage Vorrat nehmen sie mindestens mehr mit als nötig.</summary>
    public double ReserveTage { get; }
    public double LosUm { get; } public double HeissLosUm { get; } public double HeissAb { get; } public int MedizinJePerson { get; } public int KlimaJahre { get; }
    /// <summary>Die elf Gefahren ohne Zahlen im Konzept (S8.1b).</summary>
    public Gefahrregeln Gefahr { get; }
    /// <summary>Wörter, die nur am Berg stimmen.</summary>
    public System.Text.RegularExpressions.Regex Bergwort { get; }
    private readonly Dictionary<string, Bodenart> _boden = new(StringComparer.Ordinal); private readonly Dictionary<string, Abenteuerangabe> _alle = new(StringComparer.Ordinal); private readonly Dictionary<string, string?> _gefahren = new(StringComparer.Ordinal); private readonly HashSet<string> _gestrichen;
    private readonly double _verfehlt, _weniger, _mehr, _nachts;

    public IReadOnlyCollection<Abenteuerangabe> Alle => _alle.Values;
    public IReadOnlyCollection<string> Gestrichen => _gestrichen;
    public bool Gibt(string ziel) => _alle.ContainsKey(ziel);
    public Abenteuerangabe Angabe(string ziel) => _alle.TryGetValue(ziel, out var a) ? a : throw new ArgumentException("Dieses Abenteuer gibt es nicht: " + ziel, nameof(ziel));

    public Abenteuerregeln(JsonElement d, JsonElement entscheiden)
    {
        static double Z(JsonElement e, string n) => e.GetProperty(n).GetDouble(); static int G(JsonElement e, string n, int sonst) => e.TryGetProperty(n, out var v) ? v.GetInt32() : sonst;
        var t = d.GetProperty("tag"); GehenStunden = Z(t, "gehen_stunden"); PauseAlle = (int)Z(t, "pause_alle_tage"); SchlittenMal = Z(d, "schlitten_mal"); var w = d.GetProperty("wasser"); WasserKg = Z(w, "kg_je_tag"); double brunnen = Z(w, "brunnen_km"); KamelKg = Z(d, "kamel_kg"); KamelKauf = Z(d, "kamel_kauf"); KamelZurueck = Z(d, "kamel_zurueck"); DorfAlle = (int)Z(d, "dorf_alle_tage"); SkiSpalten = Z(d, "ski_spalten_mal");
        var a = d.GetProperty("annahmen"); VerfehltJeTag = Z(a, "verfehlt_je_tag"); EnergieMindestens = Z(a, "energie_mindestens"); LosUm = Z(a, "los_um"); ReserveTage = Z(a, "reserve_tage"); HeissLosUm = Z(a, "heiss_los_um"); HeissAb = Z(a, "heiss_ab_grad"); MedizinJePerson = (int)Z(a, "medizin_je_person"); KlimaJahre = (int)Z(a, "klima_jahre");
        foreach (var b in d.GetProperty("boden").EnumerateObject()) if (b.Value.ValueKind == JsonValueKind.Object) _boden[b.Name] = new(Enum.Parse<Untergrund>(b.Value.GetProperty("boden").GetString()!), b.Value.TryGetProperty("schnee", out var s) ? Enum.Parse<Schneestufe>(s.GetString()!) : Schneestufe.Keiner, b.Value.TryGetProperty("eis", out var e) && e.GetBoolean());
        foreach (var g in d.GetProperty("gefahren").EnumerateObject()) if (g.Name != "_") _gefahren[g.Name] = g.Value.ValueKind == JsonValueKind.Null ? null : g.Value.GetString();
        Bergwort = new(@"\b(" + string.Join("|", d.GetProperty("bergwoerter").EnumerateArray().Select(x => x.GetString())) + @")\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.Compiled);
        Gefahr = new(d.GetProperty("gefahr_regeln")); _gestrichen = d.GetProperty("gestrichen").EnumerateArray().Select(x => x.GetString()!).ToHashSet(StringComparer.Ordinal);
        foreach (var x in d.GetProperty("abenteuer").GetProperty("liste").EnumerateArray())
        {
            string ziel = x.GetProperty("ziel").GetString()!; if (_gestrichen.Contains(ziel)) continue; var los = DateOnly.ParseExact("2001-" + x.GetProperty("los").GetString(), "yyyy-MM-dd", CultureInfo.InvariantCulture); int beg = G(x, "begangen_1963", 0); bool oft = beg >= 50; var v = x.GetProperty("vergleich");
            // Was schon oft gemacht wurde, hat auch schon jemand allein und im Winter gemacht, wie auf den Gipfeln in erschlossenen Gebirgen (P215)
            _alle.Add(ziel, new(ziel, x.GetProperty("kurz").GetString()!, x.GetProperty("art").GetString() switch { "pole" => Abenteuerart.Pole, "gletscher" => Abenteuerart.Gletscher, "wueste" => Abenteuerart.Wueste, "dschungel" => Abenteuerart.Dschungel, "schlucht" => Abenteuerart.Schlucht, var o => throw new InvalidDataException("Abenteuerart " + o) }, Z(x, "berg"), (int)Z(x, "stufe"), los.Month, los.Day,
                x.TryGetProperty("brunnen_km", out var bk) ? bk.GetDouble() : brunnen, x.TryGetProperty("doerfer", out var df) ? df.GetString() switch { "woche" => Doerfer.JedeWoche, "orte" => Doerfer.NurOrte, var o => throw new InvalidDataException("Dörfer " + o) } : Doerfer.Keine, x.TryGetProperty("orte", out var or) ? or.EnumerateArray().Select(y => y.GetString()!).ToArray() : Array.Empty<string>(),
                x.TryGetProperty("ende_km", out var en) ? en.GetDouble() : null, beg, G(x, "allein_1963", oft ? 2 : 0), G(x, "winter_1963", oft ? 2 : 0), x.TryGetProperty("beste_tage_1963", out var bt) ? bt.GetDouble() : null, x.TryGetProperty("boden", out var bo) ? bo.EnumerateObject().ToDictionary(y => y.Name, y => y.Value.GetString()!, StringComparer.Ordinal) : new Dictionary<string, string>(),
                G(v, "jahr", 1963), v.TryGetProperty("tage", out var vt) ? (vt[0].GetDouble(), vt[1].GetDouble()) : null) { Erste = x.TryGetProperty("erste_1963", out var er) ? (er[0].GetInt32(), er.EnumerateArray().Skip(1).Select(y => y.GetString()!).ToArray()) : null });
        }
        var ve = entscheiden.GetProperty("verirren"); _verfehlt = Z(ve, "je_stelle_bei_orientierung_5"); _weniger = Z(ve, "je_punkt_weniger_mal"); _mehr = Z(ve, "je_punkt_mehr_mal"); _nachts = Z(ve, "nachts_mal");
    }

    public Bodenart Boden(Abenteuerangabe a, string wort) => _boden.TryGetValue(a.Boden.GetValueOrDefault(wort, wort), out var b) ? b : throw new InvalidDataException("Boden " + wort);
    /// <summary>Welche Regel für diese Gefahr gilt, null heißt, das Konzept hat noch keine.</summary>
    public string? RegelFuer(string gefahr) => _gefahren.TryGetValue(gefahr, out var r) ? r : throw new InvalidDataException("Gefahr " + gefahr);
    public IEnumerable<string> OhneRegel => _gefahren.Where(g => g.Value is null).Select(g => g.Key);

    /// <summary>Chance, an einem Tag mit schlechter Sicht die Richtung zu verlieren (P170, Verirren).</summary>
    public double Verfehlt(double orientierung, bool nachts) => Math.Min(1, VerfehltJeTag * _verfehlt * Math.Pow(orientierung < 5 ? _weniger : _mehr, Math.Abs(orientierung - 5)) * (nachts ? _nachts : 1));
    /// <summary>Der übliche erste Tag in diesem Jahr.</summary>
    public static DateOnly Los(Abenteuerangabe a, int jahr) => new(jahr, a.LosMonat, a.LosTag);
}
