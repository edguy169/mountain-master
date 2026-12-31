using System.Globalization;
using System.Text.Json.Nodes;

namespace MountainMaster.Kern;

/// <summary>Alle Kletterer eines Spiels. Nachschlagen geht über die Nummer. Steht im Spielstand unter "kletterer".</summary>
public sealed partial class Kartei
{
    public const string ImStand = "kletterer";

    private readonly Dictionary<int, Kletterer> _nachNummer = new();
    private readonly List<Kletterer> _alle = new();
    private int _naechste = 1;

    public IReadOnlyList<Kletterer> Alle => _alle;
    public int Anzahl => _alle.Count;
    public Kletterer this[int nummer] => _nachNummer[nummer];
    public Kletterer? Finde(int nummer) => _nachNummer.GetValueOrDefault(nummer);

    /// <summary>Nimmt einen neuen Kletterer auf und gibt ihm seine Nummer.</summary>
    public Kletterer Nimm(Kletterer k)
    {
        k.Nummer = _naechste++;
        Trage(k);
        return k;
    }

    /// <summary>Nimmt jemanden heraus, der nicht mehr gebraucht wird. Seine Nummer bekommt niemand mehr, sein Name ist wieder frei.</summary>
    internal void Entferne(Kletterer k)
    {
        if (Bleibt?.Invoke(k.Nummer) == true) return;
        if (!_nachNummer.Remove(k.Nummer)) return;
        _alle.Remove(k);
        _namen.Remove(k.Name);
    }

    /// <summary>Wer zur Welt einer laufenden Karriere gehört, geht nicht verloren, wenn eine Tour aufräumt oder eine neue beginnt (WM-G). Ohne Karriere leer.</summary>
    internal Func<int, bool>? Bleibt { get; set; }

    /// <summary>Gab es je jemanden? Auch in einer leeren Kartei zählt die Nummer weiter.</summary>
    internal bool GabEsWelche => _naechste > 1;

    private void Trage(Kletterer k)
    {
        _nachNummer.Add(k.Nummer, k);
        _alle.Add(k);
        Gemerkt(k);
    }

    private void Gemerkt(Kletterer k) => _namen.Add(k.Name);
    private void Vergessen() => _namen.Clear();

    private readonly HashSet<string> _namen = new(StringComparer.Ordinal);
    /// <summary>Alle vergebenen Namen. Kein Name kommt unter Lebenden zweimal vor (P310).</summary>
    public IReadOnlySet<string> Namen => _namen;

    public void Leeren()
    {
        if (Bleibt is not null && _alle.Any(k => Bleibt(k.Nummer))) { foreach (var k in _alle.ToArray()) Entferne(k); return; }
        LeereGanz();
    }

    /// <summary>Wirklich alles, auch die Leute einer Karriere. Nur beim Laden.</summary>
    internal void LeereGanz()
    {
        _nachNummer.Clear();
        _alle.Clear();
        _naechste = 1;
        Vergessen();
    }

    public JsonObject Speichern(Eigenschaften e)
    {
        var liste = new JsonArray();
        foreach (var k in _alle) liste.Add((JsonNode)Schreibe(k, e));
        return new JsonObject { ["naechste"] = _naechste, ["liste"] = liste };
    }

    /// <summary>Ersetzt den Inhalt durch den gespeicherten. Ohne Eintrag (alter Stand) bleibt die Kartei leer. Bei einem Fehler bleibt alles, wie es war.</summary>
    public void Laden(JsonObject? gespeichert, Eigenschaften e)
    {
        var gelesen = new List<Kletterer>();
        int naechste = 1;
        if (gespeichert is not null)
        {
            try
            {
                naechste = gespeichert["naechste"]!.GetValue<int>();
                var nummern = new HashSet<int>();
                foreach (var n in gespeichert["liste"]!.AsArray())
                {
                    var k = Lies(n!.AsObject(), e);
                    if (!nummern.Add(k.Nummer) || k.Nummer >= naechste) throw new FormatException("Nummer " + k.Nummer);
                    gelesen.Add(k);
                }
            }
            catch (Exception x) when (x is FormatException or InvalidOperationException or NullReferenceException or ArgumentException)
            {
                throw new SpielstandException(x, "kletterer.spielstand_kaputt", ("grund", x.Message));
            }
        }
        LeereGanz();
        foreach (var k in gelesen) Trage(k);
        _naechste = naechste;
    }


    private static JsonObject Schreibe(Kletterer k, Eigenschaften e)
    {
        var o = new JsonObject
        {
            ["nr"] = k.Nummer, ["vor"] = k.Vorname, ["nach"] = k.Nachname, ["frau"] = k.Frau,
            ["geb"] = k.Geburtstag.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["land"] = k.Land, ["heimat"] = k.Heimat, ["liste"] = k.Namensliste,
            ["talent"] = k.Talent.Code(), ["feld"] = k.Schwerpunkt.Code(),
        };
        var werte = new JsonArray();
        foreach (byte w in k.Koennen) werte.Add((JsonNode)(int)w);
        o["werte"] = werte;
        // Eine Liste in der Reihenfolge, in der sie dazukamen. So kommt beim Laden genau derselbe Kletterer heraus.
        var codes = new JsonArray();
        foreach (byte nr in k.Eigenschaften) codes.Add((JsonNode)e[nr].Code);
        o["eig"] = codes;
        SchreibeMehr(k, o);
        return o;
    }

    private static Kletterer Lies(JsonObject o, Eigenschaften e)
    {
        var werte = o["werte"]!.AsArray();
        if (werte.Count != Begriffe.AnzahlFaehigkeiten) throw new FormatException("werte");
        var k = new Kletterer
        {
            Nummer = o["nr"]!.GetValue<int>(),
            Vorname = o["vor"]!.GetValue<string>(),
            Nachname = o["nach"]!.GetValue<string>(),
            Frau = o["frau"]!.GetValue<bool>(),
            Geburtstag = DateOnly.ParseExact(o["geb"]!.GetValue<string>(), "yyyy-MM-dd", CultureInfo.InvariantCulture),
            Land = o["land"]!.GetValue<string>(),
            Heimat = o["heimat"]!.GetValue<string>(),
            Namensliste = o["liste"]!.GetValue<string>(),
            Talent = Begriffe.Talent(o["talent"]!.GetValue<string>()) ?? throw new FormatException("talent"),
            Schwerpunkt = Begriffe.SchwerpunktVon(o["feld"]!.GetValue<string>()) ?? throw new FormatException("feld"),
        };
        for (int i = 0; i < werte.Count; i++) k[(Faehigkeit)i] = werte[i]!.GetValue<int>();
        foreach (var n in o["eig"]!.AsArray())
        {
            string code = n!.GetValue<string>();
            k.Eigenschaften.Add((e.Finde(code) ?? throw new FormatException(code)).Nr);
        }
        LiesMehr(o, k);
        return k;
    }

    static partial void SchreibeMehr(Kletterer k, JsonObject o);
    static partial void LiesMehr(JsonObject o, Kletterer k);
}
