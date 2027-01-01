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
    private int _nr; private bool _offen; private readonly SortedSet<string> _marken = new(StringComparer.Ordinal), _weg = new(StringComparer.Ordinal); private DateTime? _gewitter, _nebel;
    /// <summary>Diese Felder gibt es nicht mehr, dort ist der Fels weggebrochen. Eine neue Linie darf nicht darüber.</summary>
    public IReadOnlySet<int> Gesperrt => _gesperrt;
    private readonly HashSet<int> _gesperrt = new();
    internal void Marke(string was) => _marken.Add(was);
    /// <summary>Was aus dem letzten Knopf geworden ist, ein Textschlüssel oder leer.</summary>
    public string Folge { get; private set; } = "";
    /// <summary>Was man auf dieser Tour schon gemacht hat, für das Tagebuch: wann, welche Lektion und was daraus wurde.</summary>
    public List<(DateTime Wann, string Id, string Folge)> Erlebt { get; } = new();
    private void Merke(Lektion l) { if (_k.Bergtour is not null && Gruppe is { } g) Erlebt.Add((g.Jetzt, l.Id, Folge)); }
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
    public int Wer(string wer) => wer switch { "fuehrer" => Gaeste.GetValueOrDefault("zweiter", _kind.Mentor), "mentor" => _kind.Mentor, "freund" => _kind.Freund, "ich" => _kind.Spieler, _ => Gaeste.GetValueOrDefault(wer) };

    // ---- Ablauf --------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Hängt sich an die Tour und das Wetter. Nach dem Laden genauso.</summary>
    internal void Haenge()
    {
        if (Plan.Frei) { if (_k.Szenen is { } f) f.Halt = Dran; return; } if (_k.Welt is { } w) w.Wetter.Regie = Wetter; if (_k.Bergtour is not { } t) return; t.Regie = new Kinderregie(Plan.Selbst, Plan.Alter >= 11); if (!Plan.Selbst) t.Spielweise = Spielweise.Ueberspringen;
        foreach (var g in t.Gruppen) t.Regie.Danach(g); if (_k.Szenen is { } s) s.Halt = Dran;
    }
    internal void HaengeWetter() { if (!Plan.Frei && _k.Welt is { } w) w.Wetter.Regie = Wetter; }
    internal void Loese() { if (_k.Welt is { } w) w.Wetter.Regie = null; if (_k.Bergtour is { } t) t.Regie = null; _gesperrt.Clear(); if (_k.Szenen is { } s) s.Halt = null; }

    /// <summary>Sind sie von selbst umgekehrt, gibt es alles, was weiter oben kommt, heute nicht mehr. Den Gipfeltext gibt es auch auf geführten Touren nur, wenn sie oben waren (EICHEN-F).</summary>
    private bool AufEis(Bewegung.Stelle st) => st.Glieder.Any(x => _k.Gelaende!.Gletscher[x.Feld] != 0 || _k.Gelaende.Eis[x.Feld] > 0);
    private void Ueberspringe() { if (Plan.Frei && Gruppe is { } gr && gr.Lebende.Count() < gr.Leute.Count) { _nr = Plan.Lektionen.Length; return; } bool zurueck = Hat("umgekehrt") || (Plan.Selbst || Plan.Frei) && Gruppe is { Umgekehrt: true }; while (_nr < Plan.Lektionen.Length && (!Gilt(Plan.Lektionen[_nr].Wenn) || zurueck && Plan.Lektionen[_nr].Wo is (Lektionsort.Hinauf or Lektionsort.Fels or Lektionsort.Eis or Lektionsort.Oben) || Plan.Lektionen[_nr].Wo == Lektionsort.Oben && Gruppe is { Umgekehrt: true, WarOben: false })) _nr++; }
    /// <summary>Ist die nächste Lektion hier dran?</summary>
    private bool Dran(Berggruppe g) { Ueberspringe(); return _nr < Plan.Lektionen.Length && Plan.Lektionen[_nr].Seite.Length == 0 && Da(Plan.Lektionen[_nr], g); }
    private bool Da(Lektion l, Berggruppe g) => g.Stand != Gruppenstand.Unterwegs || l.Wo switch
    {
        Lektionsort.Unten => true, Lektionsort.Hinauf => g.Abwaerts || g.Geschafft >= l.Anteil, Lektionsort.Fels => g.Abwaerts || g.Geschafft >= l.Anteil && g.Naechste.Klettern || g.Geschafft >= l.Spaetestens || g.Stelle >= g.Weg.Stellen.Count - 1,
        Lektionsort.Eis => g.Abwaerts || g.Geschafft >= Math.Max(l.Anteil, .85) || AufEis(g.Naechste) && (g.Geschafft >= l.Anteil || !g.Weg.Stellen.Skip(g.Stelle + 1).Any(AufEis)),        // spätestens auf dem letzten Stück Eis, danach kommt nur noch Fels
        Lektionsort.Schwerste => g.Abwaerts || g.Stelle >= g.Weg.Stellen.Count - 1 || g.Geschafft >= l.Anteil && g.Naechste.Wert >= g.Weg.Stellen.Where((_, i) => i > g.Weg.Stellen.Count * l.Anteil).Max(x => x.Wert), Lektionsort.Oben => g.Abwaerts, Lektionsort.Hinunter => g.Abwaerts && g.Stelle >= l.Anteil * g.Weg.Stellen.Count, _ => false,
    };

    /// <summary>Weiter, bis eine Lektion oder eine Szene dran ist oder die Tour zu Ende ist.</summary>
    internal Lehrstand Weiter()
    {
        _offen = false; Ueberspringe(); if (_k.Szenen is not { } s) { if (_nr >= Plan.Lektionen.Length) return Lehrstand.Fertig; Oeffne(); return Lehrstand.Lektion; }
        if (_nr < Plan.Lektionen.Length && Plan.Lektionen[_nr].Seite.Length > 0) { Oeffne(); return Lehrstand.Lektion; } if (s.Halt is null) s.Halt = Dran; if (!s.ZuEnde && s.Weiter() is not null) return Lehrstand.Szene; Ueberspringe();
        if (_nr >= Plan.Lektionen.Length) { if (s.ZuEnde) return Lehrstand.Fertig; s.Halt = null; return s.Weiter() is not null ? Lehrstand.Szene : Lehrstand.Fertig; }
        Oeffne(); return Lehrstand.Lektion;
    }
    /// <summary>Auf einer festen Tour wird niemand ernst verletzt. Dazu gehört auch, dass eine kleine Wunde in der zweiten Nacht nicht schlimmer wird, der Mentor passt darauf auf (FIX-14 E).</summary>
    private void PasstAuf() { if (!Plan.Frei && Gruppe is { } g) foreach (var l in g.Leute) foreach (var x in l.Koerper.Leiden) if (x.Art == Zustandsart.OffeneWunde && x.Stufe > Stufe.Leicht) x.Stufe = Stufe.Leicht; }
    private void Oeffne() { PasstAuf(); _offen = true; _weg.Clear(); if (Plan.Lektionen[_nr].Vorher is { Length: > 0 } v) Tu(v); }

    /// <summary>Man drückt einen Knopf der Lektion. Ja, wenn es damit weitergeht.</summary>
    internal bool Waehle(int nr)
    {
        if (Jetzt is not { } l || Wartet) return false; var knoepfe = Knoepfe; if (nr < 0 || nr >= knoepfe.Count) return false; var k = knoepfe[nr];
        string folge = Text(l.Id + "_" + k.Id + "_folge"); Folge = _k.Texte.Gibt(folge) ? folge : ""; if (!k.Bleibt) Merke(l); _marken.Add(l.Id + "_" + k.Id); if (k.Tut.StartsWith("seite:", StringComparison.Ordinal)) return true; if (k.Tut == "versuch" && !Versuche(l)) return false; if (k.Tut.Length > 0) Tu(k.Tut); if (k.Bleibt) { _weg.Add(k.Id); return false; }
        foreach (string x in l.Lernt ?? Array.Empty<string>()) _kind.Lerne(x); _offen = false; _nr++; return true;
    }
    private int _versuche;
    /// <summary>Ein Versuch an der schwersten Stelle, gewürfelt wie immer. Ja, wenn es damit entschieden ist: Er kommt hinüber, er tut sich weh, oder es war der letzte Versuch.</summary>
    private bool Versuche(Lektion l)
    {
        _versuche++; Tu("kraft:-6 zeit:0.3 marke:probiert"); bool? wie = _kind.EinVersuch(_versuche); Folge = Text(l.Id + (wie is null ? "_daneben_folge" : wie == true ? "_drueber_folge" : _versuche >= _kind.Hoechstversuche ? "_genug_folge" : "_verletzt_folge")); if (wie is null) return false;
        _marken.Add("geprueft"); if (wie == true) { _marken.Add("geschafft"); _marken.Add("gestiegen"); } else if (_versuche < _kind.Hoechstversuche && Gruppe is { } g) { var ko = g.Leute.First(x => x.Nummer == _kind.Spieler).Koerper; _k.Koerperregeln.Verletze(ko, Zustandsart.OffeneWunde, Stufe.Leicht); ko.Leiden.First(x => x.Art == Zustandsart.OffeneWunde).Verbunden = true; /* der Mentor verbindet sie gleich, sonst entzündet sie sich auf einer langen Tour (FIX-14 E) */ } return true;
    }
    /// <summary>Dasselbe auf einer anderen Seite als der am Berg.</summary>
    internal void Nimm(Lehrknopf k) { if (Jetzt is null) return; int nr = Knoepfe.ToList().IndexOf(k); if (nr >= 0) Waehle(nr); }
    /// <summary>Auf einer Seite wurde getan, worauf die Lektion wartet.</summary>
    internal void Getan(string was) { if (was == "gedreht") { _marken.Add(was); return; } if (Jetzt is { } l && l.Id == was) { foreach (string x in l.Lernt ?? Array.Empty<string>()) _kind.Lerne(x); Folge = ""; if (l.Seite.Length == 0) Merke(l); _offen = false; _nr++; Ueberspringe(); if (_nr < Plan.Lektionen.Length && Plan.Lektionen[_nr].Seite.Length > 0) Oeffne(); } }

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
                case "gewitter": _gewitter ??= g.Jetzt.AddHours(zahl); if (_gewitter > g.Jetzt.AddHours(zahl)) _gewitter = g.Jetzt.AddHours(zahl); NeuesWetter(); break;
                case "nebel": _nebel ??= g.Jetzt.AddHours(zahl); NeuesWetter(); break;
                case "saecke": g.Nachziehen = true; _k.Vorausschau.Vergiss(); break;
                // Ist es noch früh, suchen sie sich in Ruhe einen Platz
                case "abend": if (unterwegs && g.Jetzt.Hour is >= Frueh and < Abends) tour.RegieZeit(g, (g.Jetzt.Date.AddHours(Abends) - g.Jetzt).TotalHours); break;
                // Beide haben Kopfweh, den Freund trifft es schlimmer. Mehr passiert auf dieser Tour nicht (P188)
                case "kopfweh": ich.Hoehenkrankheit = Kopfweh; if (Freundkoerper(g) is { } fk) fk.Hoehenkrankheit = Kopfweh * 1.5; break;
                case "schlimmer": if (Freundkoerper(g) is { } fs) { fs.Hoehenkrankheit = Kopfweh * 2; fs.Energie = Math.Min(fs.Energie, 22); } break;
                case "ruhetag": if (unterwegs) { tour.RegieRuhe(g, (g.Jetzt.Date.AddDays(1).AddHours(Frueh) - g.Jetzt).TotalHours, true); foreach (var l in g.Lebende) l.Koerper.Hoehenkrankheit = 0; } break;
                case "nacht": if (unterwegs) Schlafe(tour, g); break;
                case "wunde": if (Freundkoerper(g) is { } arm) _k.Koerperregeln.Verletze(arm, Zustandsart.OffeneWunde, Stufe.Leicht); break;
                // Kann man es selbst noch nicht gut genug, führt einem der Mentor die Hand
                case "verbinden": if (Freundkoerper(g) is { } f) foreach (int w in new[] { _kind.Spieler, _kind.Mentor }) if (g.Leute.FirstOrDefault(l => l.Nummer == w) is { } h && _k.Koerperregeln.Versorge(Behandlung.Verbinden, h.Koerper, f, g.Jetzt.Year, 99).Geht) break; break;
                case "band": if (unterwegs) foreach (int x in _k.Ansicht.SucheAbbruch()) _gesperrt.Add(x); if (_gesperrt.Count > 0) _marken.Add("band"); break;
                case "umkehren": if (unterwegs) { tour.RegieUmkehren(g); if (Plan.Id == "15") foreach (var l in g.Lebende) l.Koerper.Hoehenkrankheit = 0; } break;
            }
        }
    }

    /// <summary>Erzählter Nebel und erzähltes Gewitter gelten sofort, auch beim Klettern und beim Entscheiden, und nicht erst, wenn nach dem Laden alles neu gerechnet wird (FIX-14 E, Fund 6).</summary>
    private void NeuesWetter() { _k.Welt?.Wetter.GeschichteGeaendert(); _k.Vorausschau.Vergiss(); }
    private Koerper? Freundkoerper(Berggruppe g) => g.Leute.FirstOrDefault(l => l.Nummer == _kind.Freund)?.Koerper;
    private const int Abends = 19, Frueh = 5; private const double Kopfweh = 20;
    /// <summary>Sie bleiben über Nacht.</summary>
    private static void Schlafe(Bergtour tour, Berggruppe g)
    {
        var morgen = g.Jetzt.Date.AddHours(Frueh); if (morgen <= g.Jetzt.AddHours(3)) morgen = morgen.AddDays(1); tour.RegieRuhe(g, (morgen - g.Jetzt).TotalHours, true);
    }

    /// <summary>Auf den festen Touren ist das Wetter gut, außer die Geschichte will es anders.</summary>
    private Wetterschritt Wetter(DateOnly tag, double stunde, double hoehe, Wetterschritt w)
    {
        var gut = w with { RegenMm = 0, SchneeCm = 0, Gewitter = false, Nebel = false, Phase = Phase.Gut, WindKmh = Math.Min(w.WindKmh, 12), Wind = w.Wind > Windstufe.Leicht ? Windstufe.Leicht : w.Wind, Gefuehlt = Math.Max(w.Gefuehlt, w.Grad - 3), NassVon = 0, NassBis = 8 };
        if (_gewitter is { } ab && tag.ToDateTime(TimeOnly.MinValue).AddHours(stunde) is var jetzt && jetzt >= ab && jetzt < ab.AddHours(4)) return gut with { Gewitter = true, RegenMm = 12, Phase = Phase.Schlecht, Wind = Windstufe.Kraeftig, WindKmh = 45 };
        if (_nebel is { } bis && tag.ToDateTime(TimeOnly.MinValue).AddHours(stunde) is var da && da < bis && da > bis.AddHours(-12)) return gut with { Nebel = true, Phase = Phase.Schlecht };
        return gut;
    }

    // ---- Spielstand ------------------------------------------------------------------------------------------------------------------------------------------

    internal JsonObject Speichern()
    {
        var o = new JsonObject { ["id"] = Plan.Id, ["teil"] = Teil, ["nr"] = _nr, ["von"] = Plan.Lektionen.Length, ["versuche"] = _versuche, ["offen"] = _offen, ["folge"] = Folge, ["marken"] = new JsonArray(_marken.Select(x => (JsonNode?)x).ToArray()), ["weg"] = new JsonArray(_weg.Select(x => (JsonNode?)x).ToArray()), ["gaeste"] = new JsonObject(Gaeste.Select(x => KeyValuePair.Create(x.Key, (JsonNode?)x.Value))) };
        if (Erlebt.Count > 0) o["erlebt"] = new JsonArray(Erlebt.Select(e => (JsonNode?)new JsonArray(e.Wann, e.Id, e.Folge)).ToArray()); if (_gewitter is { } g) o["gewitter"] = g; if (_nebel is { } n) o["nebel"] = n; if (_gesperrt.Count > 0) o["gesperrt"] = new JsonArray(_gesperrt.Order().Select(x => (JsonNode?)x).ToArray()); return o;
    }
    internal static Lehrtour Laden(Spielkern k, Kindheit kind, JsonObject o)
    {
        var t = new Lehrtour(k, kind, Lehrplan.Hole(o["id"]!.GetValue<string>()) ?? throw new FormatException("lehrtour"), o["teil"]!.GetValue<int>()) { _nr = o["nr"]!.GetValue<int>(), _versuche = o["versuche"]?.GetValue<int>() ?? 0, _offen = o["offen"]!.GetValue<bool>(), Folge = o["folge"]!.GetValue<string>(), _gewitter = o["gewitter"]?.GetValue<DateTime>(), _nebel = o["nebel"]?.GetValue<DateTime>() }; if (o["erlebt"] is JsonArray er) foreach (var x in er) t.Erlebt.Add((x![0]!.GetValue<DateTime>(), x[1]!.GetValue<string>(), x[2]!.GetValue<string>())); if (o["gesperrt"] is JsonArray weg) foreach (var x in weg) t._gesperrt.Add(x!.GetValue<int>());
        if (o["von"] is null && t._nr > Array.FindIndex(t.Plan.Lektionen, l => l.Id == "band") && t.Plan.Lektionen.Any(l => l.Id == "band_haelt")) t._nr++;      // ältere Spielstände kennen diese Lektion nicht
        foreach (var x in o["marken"]!.AsArray()) t._marken.Add(x!.GetValue<string>()); foreach (var x in o["weg"]!.AsArray()) t._weg.Add(x!.GetValue<string>()); foreach (var (n, x) in o["gaeste"]!.AsObject()) t.Gaeste[n] = x!.GetValue<int>(); return t;
    }
}
