using System.Text.Json.Nodes;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Szenen;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Leute;

/// <summary>Was nach einem Schritt auf einer festen Tour zu sehen ist.</summary>
public enum Lehrstand : byte { Lektion, Szene, Fertig }

/// <summary>
/// Eine feste Tour der Kindheit, während sie läuft (WM-KIND). Die Tour selbst rechnet wie jede andere, hier steht nur, wann sie anhält, was man dann macht und was der Mentor dazu sagt.
/// </summary>
public sealed class Lehrtour
{
    private readonly Spielkern _k; private readonly Kindheit _kind;
    public Lehrplantour Plan { get; }
    /// <summary>Das wievielte Ziel, auf der großen Tour gibt es zwei.</summary>
    public int Teil { get; private set; }
    private int _nr; private bool _offen; private readonly SortedSet<string> _marken = new(StringComparer.Ordinal), _weg = new(StringComparer.Ordinal); private DateTime? _gewitter;
    /// <summary>Was aus dem letzten Knopf geworden ist, ein Textschlüssel oder leer.</summary>
    public string Folge { get; private set; } = "";
    /// <summary>Leute, die es nur für diese Tour gibt, zum Beispiel der Opa.</summary>
    public SortedDictionary<string, int> Gaeste { get; } = new(StringComparer.Ordinal);

    internal Lehrtour(Spielkern k, Kindheit kind, Lehrplantour plan, int teil = 0) => (_k, _kind, Plan, Teil) = (k, kind, plan, teil);

    /// <summary>Die Lektion, die gerade dran ist, sonst nichts.</summary>
    public Lektion? Jetzt => _offen && _nr < Plan.Lektionen.Length ? Plan.Lektionen[_nr] : null;
    public bool Hat(string marke) => _marken.Contains(marke);
    private bool Gilt(string wenn) => wenn.Length == 0 || (wenn[0] == '!' ? !_marken.Contains(wenn[1..]) : _marken.Contains(wenn));
    /// <summary>Die Knöpfe, die man gerade hat.</summary>
    public IReadOnlyList<Lehrknopf> Knoepfe => Jetzt?.Knoepfe.Where(x => Gilt(x.Wenn) && !_weg.Contains(x.Id)).ToArray() ?? Array.Empty<Lehrknopf>();
    /// <summary>Muss man vorher noch etwas anderes tun, etwa die Karte drehen?</summary>
    public bool Wartet => Jetzt is { Zeigt: "ansicht", Lernt: not null } && !_marken.Contains("gedreht");

    public string Text(string mehr) => Plan.Texte + mehr;

    private Berggruppe? Gruppe => _k.Bergtour?.Gruppen.FirstOrDefault(g => g.Leute.Any(l => l.Nummer == _kind.Spieler));
    public int Wer(string wer) => wer switch { "mentor" => _kind.Mentor, "freund" => _kind.Freund, "ich" => _kind.Spieler, _ => Gaeste.GetValueOrDefault(wer) };

    // ---- Ablauf --------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Hängt sich an die Tour und das Wetter. Nach dem Laden genauso.</summary>
    internal void Haenge()
    {
        if (_k.Welt is { } w) w.Wetter.Regie = Wetter; if (_k.Bergtour is not { } t) return; t.Regie = new Kinderregie(Plan.Selbst, Plan.Alter >= 11); if (!Plan.Selbst) t.Spielweise = Spielweise.Ueberspringen;
        foreach (var g in t.Gruppen) t.Regie.Danach(g); if (_k.Szenen is { } s) s.Halt = Dran;
    }
    internal void HaengeWetter() { if (_k.Welt is { } w) w.Wetter.Regie = Wetter; }
    internal void Loese() { if (_k.Welt is { } w) w.Wetter.Regie = null; if (_k.Bergtour is { } t) t.Regie = null; if (_k.Szenen is { } s) s.Halt = null; }

    private void Ueberspringe() { while (_nr < Plan.Lektionen.Length && !Gilt(Plan.Lektionen[_nr].Wenn)) _nr++; }
    /// <summary>Ist die nächste Lektion hier dran?</summary>
    private bool Dran(Berggruppe g) { Ueberspringe(); return _nr < Plan.Lektionen.Length && Plan.Lektionen[_nr].Seite.Length == 0 && Da(Plan.Lektionen[_nr], g); }
    private bool Da(Lektion l, Berggruppe g) => g.Stand != Gruppenstand.Unterwegs || l.Wo switch
    {
        Lektionsort.Unten => true, Lektionsort.Hinauf => g.Abwaerts || g.Geschafft >= l.Anteil, Lektionsort.Fels => g.Abwaerts || g.Geschafft >= l.Anteil && g.Naechste.Klettern || g.Stelle >= g.Weg.Stellen.Count - 1,
        Lektionsort.Eis => g.Abwaerts || g.Geschafft >= Math.Max(l.Anteil, .85) || g.Geschafft >= l.Anteil && g.Naechste.Glieder.Any(x => _k.Gelaende!.Gletscher[x.Feld] != 0 || _k.Gelaende.Eis[x.Feld] > 0),
        Lektionsort.Oben => g.Abwaerts, Lektionsort.Hinunter => g.Abwaerts && g.Stelle >= l.Anteil * g.Weg.Stellen.Count, _ => false,
    };

    /// <summary>Weiter, bis eine Lektion oder eine Szene dran ist oder die Tour zu Ende ist.</summary>
    internal Lehrstand Weiter()
    {
        _offen = false; Ueberspringe(); if (_k.Szenen is not { } s) { if (_nr >= Plan.Lektionen.Length) return Lehrstand.Fertig; Oeffne(); return Lehrstand.Lektion; }
        if (s.Halt is null) s.Halt = Dran; if (!s.ZuEnde && s.Weiter() is not null) return Lehrstand.Szene; Ueberspringe();
        if (_nr >= Plan.Lektionen.Length) { if (s.ZuEnde) return Lehrstand.Fertig; s.Halt = null; return s.Weiter() is not null ? Lehrstand.Szene : Lehrstand.Fertig; }
        Oeffne(); return Lehrstand.Lektion;
    }
    private void Oeffne() { _offen = true; _weg.Clear(); if (Plan.Lektionen[_nr].Vorher is { Length: > 0 } v) Tu(v); }

    /// <summary>Man drückt einen Knopf der Lektion. Ja, wenn es damit weitergeht.</summary>
    internal bool Waehle(int nr)
    {
        if (Jetzt is not { } l || Wartet) return false; var knoepfe = Knoepfe; if (nr < 0 || nr >= knoepfe.Count) return false; var k = knoepfe[nr];
        string folge = Text(l.Id + "_" + k.Id + "_folge"); Folge = _k.Texte.Gibt(folge) ? folge : ""; _marken.Add(l.Id + "_" + k.Id); if (k.Tut.Length > 0) Tu(k.Tut); if (k.Bleibt) { _weg.Add(k.Id); return false; }
        foreach (string x in l.Lernt ?? Array.Empty<string>()) _kind.Lerne(x); _offen = false; _nr++; return true;
    }
    /// <summary>Dasselbe auf einer anderen Seite als der am Berg.</summary>
    internal void Nimm(Lehrknopf k) { if (Jetzt is null) return; int nr = Knoepfe.ToList().IndexOf(k); if (nr >= 0) Waehle(nr); }
    /// <summary>Auf einer Seite wurde getan, worauf die Lektion wartet.</summary>
    internal void Getan(string was) { if (was == "gedreht") { _marken.Add(was); return; } if (Jetzt is { } l && l.Id == was) { foreach (string x in l.Lernt ?? Array.Empty<string>()) _kind.Lerne(x); Folge = ""; _offen = false; _nr++; Ueberspringe(); if (_nr < Plan.Lektionen.Length && Plan.Lektionen[_nr].Seite.Length > 0) Oeffne(); } }

    // ---- Was auf der Tour passiert ----------------------------------------------------------------------------------------------------------------------

    private static double Z(string s) => double.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
    private void Tu(string was)
    {
        foreach (string eins in was.Split(' '))
        {
            var t = eins.Split(':'); double zahl = t.Length > 1 && double.TryParse(t[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double z) ? z : 0;
            if (t[0] == "marke") { _marken.Add(t[1]); continue; } if (_k.Bergtour is not { } tour || Gruppe is not { } g) continue; bool unterwegs = g.Stand == Gruppenstand.Unterwegs; var ich = g.Leute.First(l => l.Nummer == _kind.Spieler).Koerper;
            switch (t[0])
            {
                case "tempo": _marken.Add(t[1]); if (unterwegs) tour.RegieTempo(g, t[1] == "schnell" ? Technik.Schnell : Technik.Ueblich); break;
                // Ein Kind läuft gern zu schnell los. Wie müde es hier ist, liegt am Tempo, das es gewählt hat
                case "muede": double soll = Hat("schnell") ? 24 : Hat("langsam") ? 48 : 38; if (ich.Energie > soll) ich.Energie = soll; break;
                case "kraft": ich.Energie = Math.Clamp(ich.Energie + zahl, 10, ich.Obergrenze); break;
                case "rast": if (unterwegs) { double vorher = ich.Energie; tour.RegieRuhe(g, zahl, false); ich.Energie = Math.Min(ich.Obergrenze, Math.Max(ich.Energie, vorher + 15)); } break;
                case "zeit": if (unterwegs) tour.RegieZeit(g, zahl); break;
                // Das Gewitter kommt in so vielen Stunden und bleibt vier
                case "gewitter": _gewitter ??= g.Jetzt.AddHours(zahl); if (_gewitter > g.Jetzt.AddHours(zahl)) _gewitter = g.Jetzt.AddHours(zahl); _k.Vorausschau.Vergiss(); break;
                case "umkehren": if (unterwegs) tour.RegieUmkehren(g); break;
            }
        }
    }

    /// <summary>Auf den festen Touren ist das Wetter gut, außer die Geschichte will es anders.</summary>
    private Wetterschritt Wetter(DateOnly tag, double stunde, double hoehe, Wetterschritt w)
    {
        var gut = w with { RegenMm = 0, SchneeCm = 0, Gewitter = false, Nebel = false, Phase = Phase.Gut, WindKmh = Math.Min(w.WindKmh, 12), Wind = w.Wind > Windstufe.Leicht ? Windstufe.Leicht : w.Wind, Gefuehlt = Math.Max(w.Gefuehlt, w.Grad - 3), NassVon = 0, NassBis = 8 };
        if (_gewitter is { } ab && tag.ToDateTime(TimeOnly.MinValue).AddHours(stunde) is var jetzt && jetzt >= ab && jetzt < ab.AddHours(4)) return gut with { Gewitter = true, RegenMm = 12, Phase = Phase.Schlecht, Wind = Windstufe.Kraeftig, WindKmh = 45 };
        return gut;
    }

    // ---- Spielstand ------------------------------------------------------------------------------------------------------------------------------------------

    internal JsonObject Speichern()
    {
        var o = new JsonObject { ["id"] = Plan.Id, ["teil"] = Teil, ["nr"] = _nr, ["offen"] = _offen, ["folge"] = Folge, ["marken"] = new JsonArray(_marken.Select(x => (JsonNode?)x).ToArray()), ["weg"] = new JsonArray(_weg.Select(x => (JsonNode?)x).ToArray()), ["gaeste"] = new JsonObject(Gaeste.Select(x => KeyValuePair.Create(x.Key, (JsonNode?)x.Value))) };
        if (_gewitter is { } g) o["gewitter"] = g; return o;
    }
    internal static Lehrtour Laden(Spielkern k, Kindheit kind, JsonObject o)
    {
        var t = new Lehrtour(k, kind, Lehrplan.Hole(o["id"]!.GetValue<string>()) ?? throw new FormatException("lehrtour"), o["teil"]!.GetValue<int>()) { _nr = o["nr"]!.GetValue<int>(), _offen = o["offen"]!.GetValue<bool>(), Folge = o["folge"]!.GetValue<string>(), _gewitter = o["gewitter"]?.GetValue<DateTime>() };
        foreach (var x in o["marken"]!.AsArray()) t._marken.Add(x!.GetValue<string>()); foreach (var x in o["weg"]!.AsArray()) t._weg.Add(x!.GetValue<string>()); foreach (var (n, x) in o["gaeste"]!.AsObject()) t.Gaeste[n] = x!.GetValue<int>(); return t;
    }
}
