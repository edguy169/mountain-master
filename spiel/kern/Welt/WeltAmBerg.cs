using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Welt;

/// <summary>
/// Die Welt einer Tour (S1): Gelände, Jahr, Wetter und die eigene Karte jedes Kletterers. Einmal gebaut, danach liest und schreibt sie keine Datei.
/// Gespeichert werden nur Gegend, Jahr, Saat was jemand über das Wissen der Szene hinaus weiß, Spuren und abgegangene Hänge, alles andere ergibt sich daraus.
/// </summary>
public sealed class WeltAmBerg
{
    public const string ImStand = "welt";

    public Gelaende Gelaende { get; }
    public Weltjahr Jahr { get; }
    public Ausruestung Ausruestung { get; }
    public Wetter Wetter { get; }
    public Vorhersage Vorhersage { get; }
    /// <summary>Wetterzone der Gegend.</summary>
    public string Zone { get; }
    /// <summary>Wie viel Schnee wo liegt, wie weich er ist und was davon für Lawinen zählt (S1.5).</summary>
    public Schnee Schnee { get; }
    public Talwind Talwind { get; }
    /// <summary>Das Wetter an einem Feld, tief im Tal mit weniger Wind. Ohne Höhe gilt die des Felds.</summary>
    public Wetterschritt WetterAn(int feld, DateOnly tag, double stunde, double? hoehe = null) => Wetter.Weniger(Wetter.Um(Zone, hoehe ?? Gelaende.Z[feld], tag, stunde), Talwind.Mal(Gelaende, feld));
    /// <summary>Stürmt es an dem Tag auf diesem Gipfel, morgens um sechs?</summary>
    public bool Gipfelsturm(int feld, DateOnly tag) => WetterAn(feld, tag, 6).Wind >= Windstufe.Sturm;
    /// <summary>Die Vorhersage für einen, der auf diesen Gipfel will: Ab dem Tag, an dem er oben wäre, ist ein Tag mit angesagtem Sturm am Gipfel kein guter, auch wenn der Himmel klar ist (EICHEN-N Punkt 6).</summary>
    public Phase[] VorhersageFuerGipfel(int gipfel, DateOnly heute, int tage, int gipfeltag, Wetterquelle quelle, double risiko)
    {
        var v = Vorhersage.Fuer(Zone, heute, tage, quelle, risiko); for (int d = Math.Max(0, gipfeltag); d < v.Length; d++) if (v[d] == Phase.Gut && Vorhersage.GipfelsturmAngesagt(Zone, heute, d, quelle, risiko, t => Gipfelsturm(gipfel, t))) v[d] = Phase.Schlecht; return v;
    }
    /// <summary>Was an diesem Feld auf den Körper wirkt.</summary>
    public Umgebung Luft(int feld, DateOnly tag, double stunde, double? hoehe = null, bool nass = false) => Umgebung.Von(Wetter, WetterAn(feld, tag, stunde, hoehe), Zone, hoehe ?? Gelaende.Z[feld], tag, stunde, nass);
    public Spuren Spuren { get; }
    public Wissensregeln Regeln { get; }
    public Szenewissen Szene { get; }
    public Feldschaetzung Feldschaetzung { get; }
    public Sicht Sicht { get; }
    public Lernen Lernen { get; }
    /// <summary>Was man von den Routen aus sieht und welche Bilder es gibt. Wird erst gerechnet, wenn jemand danach fragt.</summary>
    public Routensicht Routensicht => _routensicht.Value;
    /// <summary>Die Wegsuche für den laufenden Rechengang.</summary>
    public Wegsuche Wegsuche { get; }

    private readonly Lazy<Routensicht> _routensicht;
    /// <summary>Was man auf den Bildern sieht, hängt nur am Gelände. Eine neue Welt für ein anderes Jahr rechnet es nicht noch einmal (Klickzeit, P324).</summary>
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Gelaende, Routensicht> Fotos = new();
    private readonly Dictionary<int, EigeneKarte> _karten = new();

    /// <summary>Nur für das Werkzeug, das Etappenblätter schreibt (WM-E): Fehlt einer neuen Karte noch die Gegend in daten/wetter.json, nimmt es irgendeine, denn auf dem Blatt steht kein Wetter. Im Spiel bleibt das leer, dort ist eine fehlende Gegend ein Fehler.</summary>
    internal static string? Notzone { get; set; }

    /// <summary>Gehört dieser Berg zur Welt einer Karriere? Auf der Karte des Spielers sagt es ihre Geschichte, ein Kern für ferne Touren bekommt es gesagt.</summary>
    public bool InDerKarriere { get => _inDerKarriere || Gelaende.Geschichte is not null; internal set => _inDerKarriere = value; }
    private bool _inDerKarriere;
    private readonly Datenbestand _daten; private Erdbeben? _erdbeben;
    /// <summary>Wann es in dieser Welt bebt (LAWINEN, L1). Die Großwetterlage hier steht in der Wetterzone.</summary>
    public Erdbeben Erdbeben => _erdbeben ??= Erdbeben.Aus(_daten, Wetter.Saat);

    /// <param name="ziel">Der Berg, zu dem es geht. Auf gemeinsamen Karten gilt das Wetter seiner Gegend und nicht das der Nachbarn (FIX-13, Fund 109).</param>
    /// <param name="zone">Die Wetterzone aus dem Spielstand.</param>
    public WeltAmBerg(Datenbestand daten, Gelaende gelaende, int jahr, long saat, string? ziel = null, string? zone = null)
    {
        Gelaende = gelaende;
        Ausruestung = daten.Einmal(() => new Ausruestung(daten["ausruestung"]));
        Jahr = new Weltjahr(daten, Ausruestung, gelaende, jahr);
        Wetter = Wetter.Aus(daten, saat);
        Vorhersage = new Vorhersage(Wetter, daten["werte_nach_jahr"]);
        _daten = daten; Zone = zone ?? ZoneFuer(Wetter, gelaende, ziel) ?? Notzone ?? throw new InvalidDataException($"Keine Wetterzone für {gelaende.Ordner}");
        Schnee = new Schnee(gelaende, Wetter, Zone, daten["schnee"]);
        Beben = daten.Einmal(() => new Bebenregeln(daten)); Talwind = new Talwind(daten["lager"]); Spuren = new Spuren(Schnee);
        Regeln = daten.Einmal(() => new Wissensregeln(daten["wissen_und_wege"], daten["wissen_lernen"], daten["erzaehlen"]));
        Szene = new Szenewissen(gelaende, Jahr);
        Feldschaetzung = new Feldschaetzung(gelaende, Regeln);
        Sicht = new Sicht(gelaende, Regeln);
        Lernen = new Lernen(gelaende, Sicht, Regeln);
        Wegsuche = NeueWegsuche();
        _routensicht = new Lazy<Routensicht>(() => { var sicht = Sicht; return Fotos.GetValue(Gelaende, g => new Routensicht(g, sicht)); });
    }

    /// <summary>Die Wetterzone für diesen Berg, ohne Angabe die, zu der die meisten Berge der Karte gehören.</summary>
    public static string? ZoneFuer(Wetter w, Gelaende g, string? ziel) => (string.IsNullOrEmpty(ziel) ? null : w.ZoneAmBerg(ziel)) ?? w.ZoneVon(g);

    /// <summary>Eine eigene Wegsuche für einen zweiten Rechengang nebenher.</summary>
    public Wegsuche NeueWegsuche() => new(Gelaende, Feldschaetzung, Regeln);

    /// <summary>Die eigene Karte eines Kletterers, nach seiner Nummer in der Kartei. Wer noch keine hat, fängt mit dem Wissen der Szene an.</summary>
    public EigeneKarte Karte(int kletterer)
    {
        if (!_karten.TryGetValue(kletterer, out var k)) _karten[kletterer] = k = new EigeneKarte(Gelaende.Berg, $"{Wetter.Saat}|{kletterer}", Szene);
        k.Schneefelder ??= f => Gelaende.StufeLawine[f] > 0 && Gelaende.StufeStein[f] == 0 && Gelaende.StufeSerac[f] == 0; k.Wetterwechsel ??= GeschneitOderGestuermt;
        return k;
    }

    private readonly Dictionary<int, bool> _wetterTage = new();
    private double? _gipfelHoehe;
    /// <summary>Gab es nach dem Tag „von“ bis zum Tag „bis“ oben am Berg Neuschnee oder Sturm?</summary>
    // ANNAHME: Gemessen wird am höchsten Punkt der Gegend
    public bool GeschneitOderGestuermt(int von, int bis)
    {
        double hoehe = _gipfelHoehe ??= Gelaende.Z.Max();
        for (int d = Math.Max(von + 1, bis - 60); d <= bis; d++)
        {
            if (!_wetterTage.TryGetValue(d, out bool ja))
            {
                var tag = MountainMaster.Kern.Welt.Wetter.Weltbeginn.AddDays(d);
                for (int s = 0; s < 3 && !ja; s++) { var x = Wetter.Schritt(Zone, hoehe, tag, s); ja = x.SchneeCm > 0 || x.Wind >= Windstufe.Sturm; }
                _wetterTage[d] = ja;
            }
            if (ja) return true;
        }
        return false;
    }

    /// <summary>Wer nicht mehr hier unterwegs ist, braucht keine Karte im Speicher.</summary>
    public void Vergiss(int kletterer) => _karten.Remove(kletterer);
    public int Karten => _karten.Count;

    /// <summary>Die letzten Beben an diesem Berg und was sie ausgelöst haben. Nach ein paar Tagen braucht es niemand mehr.</summary>
    public List<Bebenstand> Bebenstaende { get; } = new();
    /// <summary>Die Regeln für ein Beben am Berg.</summary>
    public Bebenregeln Beben { get; }

    public JsonObject Speichern() => new()
    {
        ["beben"] = Bebenstaende.Count == 0 ? null : new JsonArray(Bebenstaende.Select(b => (JsonNode?)b.Speichern()).ToArray()),
        ["spuren"] = Spuren.Speichern(), ["abgegangen"] = new JsonObject(Schnee.AbgegangeneHaenge.OrderBy(p => p.Key).Select(p => KeyValuePair.Create(p.Key.ToString(System.Globalization.CultureInfo.InvariantCulture), (JsonNode?)p.Value))),
        ["gegend"] = Gelaende.Ordner, ["felder"] = Gelaende.N, ["jahr"] = Jahr.Jahr, ["saat"] = Wetter.Saat, ["zone"] = Zone == Wetter.ZoneVon(Gelaende) ? null : Zone,
        ["karten"] = new JsonObject(_karten.OrderBy(p => p.Key).Select(p => KeyValuePair.Create(p.Key.ToString(System.Globalization.CultureInfo.InvariantCulture), (JsonNode?)p.Value.Speichern()))),
    };

    /// <summary>Baut die gespeicherte Welt wieder auf. Das Gelände muss das der gespeicherten Gegend sein.</summary>
    public static WeltAmBerg Laden(JsonObject o, Datenbestand daten, Gelaende gelaende)
    {
        // Hat die Karte nach einem Update andere Felder, passen die gespeicherten Nummern nicht mehr
        if (o["gegend"]!.GetValue<string>() != gelaende.Ordner || o["felder"]!.GetValue<int>() != gelaende.N) throw new SpielstandException("welt.karte_passt_nicht", ("gegend", gelaende.Name));
        var w = new WeltAmBerg(daten, gelaende, o["jahr"]!.GetValue<int>(), o["saat"]!.GetValue<long>(), null, o["zone"]?.GetValue<string>());
        foreach (var (nr, k) in o["karten"]!.AsObject())
            w._karten[int.Parse(nr, System.Globalization.CultureInfo.InvariantCulture)] = EigeneKarte.Laden(k!.AsObject(), gelaende.Berg, w.Szene);
        // Spielstände von vor S1.5 haben noch keine Spuren
        if (o["spuren"] is JsonValue s) w.Spuren.Laden(s.GetValue<string>());
        if (o["abgegangen"] is JsonObject a) foreach (var (hang, m) in a) w.Schnee.SetzeAbgegangen(uint.Parse(hang, System.Globalization.CultureInfo.InvariantCulture), m!.GetValue<int>());
        foreach (var b in o["beben"]?.AsArray() ?? new JsonArray()) w.Bebenstaende.Add(Bebenstand.Laden(b!.AsObject()));
        return w;
    }
}
