using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Ruhm;

/// <summary>Eine Leistung, die beim Lebenswerk zählt.</summary>
internal sealed class Tat
{
    /// <summary>Nummer in der Namensliste: die Route, eine Sammelliste oder ein Versuch. 0, wenn es nur eine übliche Tour war.</summary>
    public int Was; public int Ziel, Jahr, Fahrt;
    public double Wert;
    /// <summary>Was er aus dieser Tour schon gemacht hat, eine Stelle je Art der Vermarktung.</summary>
    public int Gemacht;
    /// <summary>Ruhm ohne Vermarktung (P191), und was er bisher daraus gemacht hat.</summary>
    public double Basis, Vermarktung;
    public double Ruhm => Basis * Vermarktung;
}

/// <summary>Seine beste Tour auf einen Berg, der in einer Sammelliste steht (P127).</summary>
/// <param name="Stil">1 ohne Flasche, 2 im Winter, 4 allein, 8 im Alpinstil.</param>
internal readonly record struct Sammeltour(double Wert, int Stil, int Tag);

/// <summary>Ansehen, Ruhm und Lebenswerk eines Menschen.</summary>
internal sealed class Name
{
    public double Ansehen, Ruhm, Lebenswerk, Ruhmeswerk;
    /// <summary>Bis zu diesem Jahr ist der Rückgang gerechnet.</summary>
    public int Jahr;
    public List<Tat> Taten { get; } = new();
    /// <summary>Übliche Touren von früher: was sie wert waren und wie viele es sind.</summary>
    public List<(double Wert, int Zahl)> Alt { get; } = new();
    /// <summary>Je Liste und Berg, Schlüssel ist beides zusammen aus der Namensliste.</summary>
    public SortedDictionary<int, Sammeltour> Sammelt { get; } = new();
    /// <summary>Listen, die er voll hat, mit dem Stil als eigene Stelle.</summary>
    public SortedSet<int> Voll { get; } = new();

    // Karriereende und Ehrungen (P289 bis P292)
    public Karrierestand Stand; public bool Ruhiger, GehtBald, WillHalb; public int ToteFreunde, Gescheitert, Traumberg, Ehrung, EhrungJahr, Stufe;
    private int[] Karriere { get => new[] { (int)Stand, Ruhiger ? 1 : 0, GehtBald ? 1 : 0, ToteFreunde, Gescheitert, Traumberg, Ehrung, EhrungJahr, Stufe, WillHalb ? 1 : 0 }; set => (WillHalb, Stand, Ruhiger, GehtBald, ToteFreunde, Gescheitert, Traumberg, Ehrung, EhrungJahr, Stufe) = (value.Length > 9 && value[9] != 0, (Karrierestand)value[0], value[1] != 0, value[2] != 0, value[3], value[4], value[5], value[6], value[7], value[8]); }

    public JsonNode Schreibe()
    {
        var o = new JsonObject { ["w"] = new JsonArray(Ansehen, Ruhm, Lebenswerk, Ruhmeswerk, Jahr) };
        if (Taten.Count > 0) o["t"] = new JsonArray(Taten.Select(t => (JsonNode?)(t.Gemacht == 0 ? new JsonArray(t.Was, t.Ziel, t.Jahr, t.Fahrt, t.Wert, t.Basis, t.Vermarktung) : new JsonArray(t.Was, t.Ziel, t.Jahr, t.Fahrt, t.Wert, t.Basis, t.Vermarktung, t.Gemacht))).ToArray());
        if (Alt.Count > 0) o["a"] = new JsonArray(Alt.SelectMany(a => new JsonNode?[] { a.Wert, a.Zahl }).ToArray());
        if (Sammelt.Count > 0) o["s"] = new JsonArray(Sammelt.SelectMany(s => new JsonNode?[] { s.Key, s.Value.Wert, s.Value.Stil, s.Value.Tag }).ToArray());
        if (Voll.Count > 0) o["v"] = new JsonArray(Voll.Select(v => (JsonNode?)v).ToArray());
        if (Karriere.Any(x => x != 0)) o["k"] = new JsonArray(Karriere.Select(x => (JsonNode?)x).ToArray());
        return o;
    }
    public static Name Lies(JsonNode n)
    {
        var w = n["w"]!.AsArray(); static double D(JsonNode? x) => x!.GetValue<double>(); static int I(JsonNode? x) => x!.GetValue<int>();
        var a = new Name { Ansehen = D(w[0]), Ruhm = D(w[1]), Lebenswerk = D(w[2]), Ruhmeswerk = D(w[3]), Jahr = I(w[4]) };
        foreach (var t in n["t"]?.AsArray() ?? new JsonArray()) a.Taten.Add(new Tat { Was = I(t![0]), Ziel = I(t[1]), Jahr = I(t[2]), Fahrt = I(t[3]), Wert = D(t[4]), Basis = D(t[5]), Vermarktung = D(t[6]), Gemacht = t.AsArray().Count > 7 ? I(t[7]) : 0 });
        if (n["a"] is JsonArray l) for (int i = 0; i < l.Count; i += 2) a.Alt.Add((D(l[i]), I(l[i + 1])));
        if (n["s"] is JsonArray s) for (int i = 0; i < s.Count; i += 4) a.Sammelt[I(s[i])] = new Sammeltour(D(s[i + 1]), I(s[i + 2]), I(s[i + 3]));
        if (n["v"] is JsonArray v) foreach (var x in v) a.Voll.Add(I(x));
        if (n["k"] is JsonArray k) a.Karriere = k.Select(x => x!.GetValue<int>()).ToArray();
        return a;
    }
}

/// <summary>Kurze Nummern für lange Kennungen, damit der Spielstand klein bleibt. 0 ist leer.</summary>
internal sealed class Kennungen
{
    private readonly List<string> _namen = new() { "" }; private readonly Dictionary<string, int> _nummer = new(StringComparer.Ordinal) { [""] = 0 };
    public int this[string name] { get { if (!_nummer.TryGetValue(name, out int n)) { _nummer[name] = n = _namen.Count; _namen.Add(name); } return n; } }
    /// <summary>Nur nachsehen, -1 wenn es die Kennung noch nicht gibt.</summary>
    public int Finde(string name) => _nummer.GetValueOrDefault(name, -1);
    public string this[int nr] => _namen[nr];
    public JsonArray Speichern() => new(_namen.Skip(1).Select(n => (JsonNode?)n).ToArray());
    public void Laden(JsonArray l) { _namen.RemoveRange(1, _namen.Count - 1); _nummer.Clear(); _nummer[""] = 0; foreach (var n in l) { string s = n!.GetValue<string>(); _nummer[s] = _namen.Count; _namen.Add(s); } }
}

/// <summary>Was es an einem Berg oder auf einer Route in dieser Welt schon gab. Zwei heißt zweimal oder öfter.</summary>
internal sealed class Bisherstand
{
    public int Begangen, Frei, Winter, OhneFlasche, Rang, MitRang, Versuche, Menschen;
    public bool ErstMitHaken;
    public double? BesteZeit;
    /// <summary>Höchster Punkt, den ein Gescheiterter erreichte, und wer das war. Davor ist der alte Wert, den nur die eigenen Leute überboten haben.</summary>
    public Hochpunkt Hoch = new(), HochWinter = new(), HochOhne = new();

    public void Dazu(bool frei, bool winter, bool flaschen, int rang, double stunden, int menschen)
    {
        if (Begangen == 0 && !frei) ErstMitHaken = true;
        Begangen = Math.Min(2, Begangen + 1); if (frei) Frei = Math.Min(2, Frei + 1); if (winter) Winter = Math.Min(2, Winter + 1); if (!flaschen) OhneFlasche = Math.Min(2, OhneFlasche + 1);
        if (rang > Rang) (Rang, MitRang) = (rang, 1); else if (rang == Rang) MitRang = Math.Min(2, MitRang + 1);
        if (stunden > 0) BesteZeit = Math.Min(BesteZeit ?? double.PositiveInfinity, stunden); Menschen += menschen;
    }
}
internal sealed class Hochpunkt
{
    public double? Meter, Davor; public int[] Wer = Array.Empty<int>();
    /// <summary>Wie hoch schon jemand anderes war als er.</summary>
    public double? Andere(int wer) => Array.IndexOf(Wer, wer) >= 0 ? Davor : Meter;
    public void Dazu(double meter, int[] wer) { if (Meter is double alt && meter <= alt) return; if (!wer.Any(w => Array.IndexOf(Wer, w) >= 0)) Davor = Meter; (Meter, Wer) = (meter, wer); }
}
