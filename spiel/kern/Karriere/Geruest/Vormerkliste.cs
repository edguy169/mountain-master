using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere;

/// <summary>Etwas, das an einem bestimmten Tag dran ist.</summary>
/// <param name="Art">Was zu tun ist, das Thema und ein eigener Name, zum Beispiel geld/lohn.</param>
/// <param name="Wer">Die Nummer der Person oder 0. Ist sie bis dahin gestorben, fällt die Vormerkung weg, außer <paramref name="AuchTot"/> ist ja.</param>
/// <param name="Zahl">Eine eigene Zahl, zum Beispiel die Nummer der Fahrt.</param>
/// <param name="Angabe">Ein eigener kurzer Text.</param>
public sealed record Vormerkung(long Nr, DateOnly Tag, string Art, int Wer, long Zahl, string Angabe, bool AuchTot);

/// <summary>
/// Die Vormerkliste: Jeder legt etwas auf einen Tag, und ein Tag kostet nur, was an ihm fällig ist. Am selben Tag gilt die Reihenfolge, in der vorgemerkt wurde.
/// </summary>
public sealed class Vormerkliste
{
    private readonly Karrierewelt _k;
    private readonly SortedDictionary<int, List<Vormerkung>> _tage = new();
    private readonly Dictionary<long, Vormerkung> _nachNr = new();
    private readonly Dictionary<string, (string Von, Action<Vormerkung> Tun)> _tun = new(StringComparer.Ordinal);
    private long _naechste = 1;

    /// <summary>So viel darf an einem einzigen Tag fällig sein. Mehr heißt, dass sich etwas selbst immer wieder auf heute legt.</summary>
    private const int HoechstensAmTag = 200_000;

    internal Vormerkliste(Karrierewelt k) => _k = k;

    public int Anzahl => _nachNr.Count;

    internal void Tue(string von, string art, Action<Vormerkung> tun)
    {
        if (!art.StartsWith(von + "/", StringComparison.Ordinal)) throw new ArgumentException($"Eine Vormerkung von {von} heißt {von}/ und dann ein eigener Name, nicht {art}");
        if (!_tun.TryAdd(art, (von, tun))) throw new InvalidOperationException("Diese Art gibt es schon: " + art);
    }

    /// <summary>Legt etwas auf einen Tag. Heute geht auch, dann kommt es noch am selben Morgen dran.</summary>
    /// <returns>Die Nummer, mit der man es wieder streichen kann.</returns>
    public long Merke(DateOnly tag, string art, int wer = 0, long zahl = 0, string angabe = "", bool auchTot = false)
    {
        if (tag < _k.Heute) throw new ArgumentException($"{art} soll auf den {tag:yyyy-MM-dd}, aber heute ist schon der {_k.Heute:yyyy-MM-dd}");
        if (!_tun.ContainsKey(art)) throw new ArgumentException("Niemand weiß, was hier zu tun ist: " + art);
        var v = new Vormerkung(_naechste++, tag, art, wer, zahl, angabe, auchTot);
        Trage(v);
        return v.Nr;
    }

    private void Trage(Vormerkung v)
    {
        if (!_tage.TryGetValue(v.Tag.DayNumber, out var l)) _tage[v.Tag.DayNumber] = l = new();
        l.Add(v);
        _nachNr.Add(v.Nr, v);
    }

    /// <summary>Nimmt etwas wieder heraus. Gibt nein, wenn es schon dran war oder gestrichen ist.</summary>
    public bool Streiche(long nr)
    {
        if (!_nachNr.Remove(nr, out var v)) return false;
        var l = _tage[v.Tag.DayNumber];
        // Der laufende Tag wird gerade abgearbeitet, dort bleibt die Stelle stehen und wird übergangen
        if (v.Tag.DayNumber == _dran) return true;
        l.Remove(v);
        if (l.Count == 0) _tage.Remove(v.Tag.DayNumber);
        return true;
    }

    /// <summary>Nimmt alles dieser Art heraus, mit einer Person nur, was für sie vorgemerkt ist.</summary>
    internal void StreicheAlle(string art, int wer = 0) { foreach (var v in _nachNr.Values.Where(v => v.Art == art && (wer == 0 || v.Wer == wer)).ToArray()) Streiche(v.Nr); }

    /// <summary>Nimmt heraus, was dieser Art zu dieser einen Sache vorgemerkt ist, etwa zu einer Fahrt, die es jetzt an einem anderen Tag gibt.</summary>
    internal void StreicheZu(string art, long zahl) { foreach (var v in _nachNr.Values.Where(v => v.Zahl == zahl && v.Art == art).ToArray()) Streiche(v.Nr); }

    /// <summary>Kommt das heute noch dran?</summary>
    internal bool KommtHeute(string art) => _tage.TryGetValue(_k.Heute.DayNumber, out var l) && l.Any(v => v.Art == art && _nachNr.ContainsKey(v.Nr));
    /// <summary>Ist für diese Person schon etwas dieser Art vorgemerkt.</summary>
    internal bool Steht(string art, int wer) => _nachNr.Values.Any(v => v.Wer == wer && v.Art == art);

    public Vormerkung? Finde(long nr) => _nachNr.GetValueOrDefault(nr);

    /// <summary>Alles für eine Person, das Nächste zuerst. Sucht durch die ganze Liste, deshalb nur für Seiten und Prüfungen.</summary>
    public IEnumerable<Vormerkung> Fuer(int wer) => _tage.Values.SelectMany(l => l).Where(v => v.Wer == wer && _nachNr.ContainsKey(v.Nr));

    private int _dran = -1;

    /// <summary>Was heute fällig ist, der Reihe nach. Was dabei noch auf heute gelegt wird, kommt hinten dran.</summary>
    internal void TagIstDa()
    {
        int tag = _k.Heute.DayNumber;
        if (!_tage.TryGetValue(tag, out var l)) return;
        _dran = tag;
        try
        {
            for (int i = 0; i < l.Count; i++)
            {
                if (i > HoechstensAmTag) throw new InvalidOperationException("An einem Tag ist zu viel fällig, zuletzt " + l[i].Art);
                var v = l[i];
                if (!_nachNr.Remove(v.Nr)) continue;
                if (v.Wer != 0 && !v.AuchTot && _k.Bestand.Finde(v.Wer) is not { Lebt: true }) continue;
                var (von, tun) = _tun[v.Art];
                _k.Verteiler.Schritt(() => _k.Messung.Miss(von, v.Art, () => tun(v)));
            }
        }
        finally { _dran = -1; _tage.Remove(tag); }
    }

    /// <summary>Nimmt alles heraus, was ein Thema vorgemerkt hat. Braucht das Gerüst, wenn ein Thema in einem alten Spielstand neu anfängt.</summary>
    internal void Vergiss(string thema)
    {
        foreach (var v in _nachNr.Values.Where(v => v.Art.StartsWith(thema + "/", StringComparison.Ordinal)).ToList()) Streiche(v.Nr);
    }

    // ---- Spielstand ------------------------------------------------------------------------------------------------------------

    internal JsonObject Speichern()
    {
        // Je Art eine Liste, so steht ihr Name nur einmal da. Vorgemerktes für Tote fällt gleich weg, es käme doch nie dran
        var arten = new JsonObject();
        foreach (var g in _nachNr.Values.Where(v => v.Wer == 0 || v.AuchTot || _k.Bestand.Finde(v.Wer) is { Lebt: true }).GroupBy(v => v.Art).OrderBy(g => g.Key, StringComparer.Ordinal))
            arten[g.Key] = new JsonArray(g.OrderBy(v => v.Nr).Select(v =>
            {
                var a = new JsonArray(v.Nr, v.Tag.DayNumber, v.Wer);
                if (v.Zahl != 0 || v.Angabe.Length > 0 || v.AuchTot) a.Add(v.Zahl);
                if (v.Angabe.Length > 0 || v.AuchTot) a.Add(v.Angabe);
                if (v.AuchTot) a.Add(true);
                return (JsonNode?)a;
            }).ToArray());
        return new JsonObject { ["naechste"] = _naechste, ["arten"] = arten };
    }

    internal void Laden(JsonObject o)
    {
        _naechste = o["naechste"]!.GetValue<long>();
        var alle = new List<Vormerkung>();
        foreach (var (art, liste) in o["arten"]!.AsObject())
        {
            if (!_tun.ContainsKey(art)) continue;       // ein Thema braucht diese Art nicht mehr
            foreach (var n in liste!.AsArray())
            {
                var a = n!.AsArray();
                var v = new Vormerkung(a[0]!.GetValue<long>(), DateOnly.FromDayNumber(a[1]!.GetValue<int>()), art, a[2]!.GetValue<int>(),
                    a.Count > 3 ? a[3]!.GetValue<long>() : 0, a.Count > 4 ? a[4]!.GetValue<string>() : "", a.Count > 5);
                if (v.Nr >= _naechste || v.Tag < _k.Heute) throw new FormatException("Vormerkung " + v.Nr);
                alle.Add(v);
            }
        }
        foreach (var v in alle.OrderBy(v => v.Nr)) Trage(v);
    }
}
