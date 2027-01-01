using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace MountainMaster.Kern;

/// <summary>Ein gewürfelter oder geschriebener Name. Sherpas haben oft nur Vornamen, dann ist der Nachname leer.</summary>
/// <summary>Alle Namen einer Liste sind vergeben (die Vorlage namen.py bricht hier genauso ab).</summary>
public sealed class NamenAusgegangen : InvalidOperationException
{
    public NamenAusgegangen(string liste) : base("kein freier Name in der Liste " + liste) { }
}

public readonly record struct Name(string Vorname, string Nachname)
{
    public string Ganz => (Vorname + " " + Nachname).Trim();
}

/// <summary>
/// Wie heißt jemand (P310)? Die Heimat bestimmt die Namensliste, die Liste den Namen. Gegenstück zu verfahren/spiel/namen.py,
/// Würfel und Reihenfolge sind gleich. Alles aus daten/namen.json, einmal gelesen.
/// </summary>
public sealed class Namen
{
    public const string Sherpa = "SHERPA";

    private sealed record Liste(string[] Maenner, string[] Frauen, string[][] Nachnamen);

    private readonly Dictionary<string, Liste> _listen = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Dictionary<string, List<(string Liste, double Anteil)>>> _heimat = new(StringComparer.Ordinal);
    private readonly Dictionary<string, List<(int Jahr, List<(string Liste, double Anteil)> Anteile)>> _mitDerZeit = new(StringComparer.Ordinal);
    private readonly Dictionary<string, (int Von, int Bis)> _vornamenZeit = new(StringComparer.Ordinal);
    private readonly HashSet<string> _vornameEnglisch;
    private readonly HashSet<string> _gesperrt;
    private readonly Dictionary<string, string> _typ = new(StringComparer.Ordinal);

    public Namen(JsonElement daten)
    {
        foreach (var p in daten.GetProperty("listen").EnumerateObject())
            _listen[p.Name] = new Liste(Texte(p.Value.GetProperty("m")), Texte(p.Value.GetProperty("w")),
                p.Value.GetProperty("n").EnumerateArray().Select(n => n.ValueKind == JsonValueKind.Array ? Texte(n) : new[] { n.GetString()! }).ToArray());
        foreach (var land in daten.GetProperty("heimat").EnumerateObject())
            _heimat[land.Name] = land.Value.EnumerateObject().ToDictionary(o => o.Name, o => Anteilsliste(o.Value), StringComparer.Ordinal);
        foreach (var land in daten.GetProperty("mit_der_zeit").EnumerateObject())
            _mitDerZeit[land.Name] = land.Value.EnumerateObject()
                .Select(j => (int.Parse(j.Name, CultureInfo.InvariantCulture), Anteilsliste(j.Value))).OrderBy(x => x.Item1).ToList();
        foreach (var p in daten.GetProperty("vornamen_zeit").EnumerateObject())
            _vornamenZeit[p.Name] = (p.Value.TryGetProperty("von", out var v) ? v.GetInt32() : 0, p.Value.TryGetProperty("bis", out var b) ? b.GetInt32() : 9999);
        _vornameEnglisch = Texte(daten.GetProperty("vorname_englisch")).ToHashSet(StringComparer.Ordinal);
        _gesperrt = Texte(daten.GetProperty("gesperrt")).ToHashSet(StringComparer.Ordinal);
        foreach (var p in daten.GetProperty("typ").EnumerateObject()) _typ[p.Name] = p.Value.GetString()!;
    }

    private static string[] Texte(JsonElement a) => a.EnumerateArray().Select(x => x.GetString()!).ToArray();
    private static List<(string, double)> Anteilsliste(JsonElement o) => o.EnumerateObject().Select(p => (p.Name, p.Value.GetDouble())).ToList();

    /// <summary>Ist das ein Vorname, den nur Frauen tragen? Für die Toten von früher, von denen nur der Name bekannt ist.</summary>
    public bool NurFrauen(string vorname) => _listen.Values.Any(l => l.Frauen.Contains(vorname)) && !_listen.Values.Any(l => l.Maenner.Contains(vorname));
    public IEnumerable<string> Listen => _listen.Keys;
    public IEnumerable<string> Laender => _heimat.Keys;
    /// <summary>Alle Städte und Bergregionen eines Landes, in der Reihenfolge der Datei.</summary>
    public IEnumerable<string> Orte(string land) => _heimat.TryGetValue(land, out var o) ? o.Keys : Enumerable.Empty<string>();
    public bool GibtOrt(string land, string ort) => _heimat.TryGetValue(land, out var o) && o.ContainsKey(ort);
    /// <summary>Welches Aussehen die Namensliste vorschlägt (europa, ostasien, ...).</summary>
    public string Typ(string liste) => _typ[liste];

    /// <summary>Wie viele Leute in diesem Ort in diesem Jahr welche Namensliste haben.</summary>
    public Dictionary<string, double> Anteile(string land, string ort, int jahr)
    {
        var a = _heimat[land][ort].ToDictionary(x => x.Liste, x => x.Anteil, StringComparer.Ordinal);
        if (!_mitDerZeit.TryGetValue(land, out var zeit)) return a;
        var von = zeit.LastOrDefault(z => z.Jahr <= jahr); if (von.Anteile is null) von = zeit[0];
        var bis = zeit.FirstOrDefault(z => z.Jahr >= jahr); if (bis.Anteile is null) bis = zeit[^1];
        double w = bis.Jahr > von.Jahr ? (double)(jahr - von.Jahr) / (bis.Jahr - von.Jahr) : 0;
        var zusatz = new Dictionary<string, double>(StringComparer.Ordinal);
        foreach (var (k, _) in von.Anteile.Concat(bis.Anteile))
        {
            double x = von.Anteile.FirstOrDefault(y => y.Liste == k).Anteil, y_ = bis.Anteile.FirstOrDefault(y => y.Liste == k).Anteil;
            zusatz[k] = x * (1 - w) + y_ * w;
        }
        double rest = 1 - zusatz.Values.Sum() / 100;
        foreach (var k in a.Keys.ToList()) a[k] *= rest;
        foreach (var (k, v) in zusatz) a[k] = a.GetValueOrDefault(k) + v;
        return a;
    }

    /// <summary>Die Namensliste eines Menschen. Sie richtet sich nach dem Jahr, in dem er 18 wird.</summary>
    public string Kultur(long zahl, string land, string ort, int geboren, Func<string, bool>? nur = null)
    {
        var a = Anteile(land, ort, Math.Max(1963, geboren + 18));
        var k = a.Keys.Where(x => nur is null || nur(x)).OrderBy(x => x, StringComparer.Ordinal).ToList();
        return new Zufall(zahl * 6151 + 3).Choices(k, k.Select(x => a[x]).ToList())[0];
    }

    /// <summary>Gehört der Name einem echten Bergsteiger (nur als Prüfzahl gespeichert)?</summary>
    public bool Echt(string name) => _gesperrt.Contains(Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(name.ToLowerInvariant())))[..12]);

    private bool Passt(string vorname, int geboren) => !_vornamenZeit.TryGetValue(vorname, out var z) || (z.Von <= geboren && geboren <= z.Bis);

    /// <summary>Würfelt einen Namen. Nie einen vergebenen und nie den eines echten Bergsteigers.</summary>
    public Name Wuerfle(long zahl, string liste, bool frau = false, int geboren = 1940, string? land = null, Func<string, bool>? vergeben = null, string? nachname = null)
    {
        var r = new Zufall(zahl * 9277 + 11);
        var l = _listen[liste];
        var v = land is not null && _vornameEnglisch.Contains(land) && liste is not ("ENGLISCH" or "FRANZOESISCH") && r.Random() < .8 ? _listen["ENGLISCH"] : l;
        var vor = (frau ? v.Frauen : v.Maenner).Where(x => Passt(x, geboren)).ToList();
        string[]? zweite = null;
        for (int versuch = 0; versuch < 400; versuch++)
        {
            string vorn = r.Choice(vor);
            string hinten = nachname ?? Form(r.Choice(l.Nachnamen), frau);
            if (liste == Sherpa && nachname is null && r.Random() < .2) hinten = "";
            if (hinten.Length == 0 && !vorn.Contains(' '))
            {
                zweite ??= (frau ? l.Frauen : l.Maenner).Where(x => !x.Contains(' ')).ToArray();
                vorn = vorn + " " + r.Choice(zweite.Where(x => x != vorn).ToList());
            }
            if (versuch > 250 && ReferenceEquals(v, l) && !vorn.Contains(' '))
                vorn = vorn + " " + r.Choice(vor.Where(x => x != vorn && !x.Contains(' ')).ToList());
            var n = new Name(vorn, hinten);
            string ganz = n.Ganz;
            if (vorn != hinten && vergeben?.Invoke(ganz) != true && !Echt(ganz)) return n;
        }
        throw new NamenAusgegangen(liste);
    }

    private static string Form(string[] n, bool frau) => n.Length == 1 ? n[0] : n[frau ? 1 : 0];
}
