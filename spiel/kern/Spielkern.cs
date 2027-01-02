using System.Security.Cryptography;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

/// <summary>
/// Der Rechenkern (P313): hält den Würfel, die geladenen Daten und die Brücke zur Oberfläche. Alle Regeln kommen später hierher, die Oberfläche rechnet nichts.
/// </summary>
public sealed partial class Spielkern : IDisposable
{
    /// <summary>Name und Stand, den der Kern der Oberfläche meldet.</summary>
    public const string Name = "MountainMaster.Kern.S0";

    public string Wurzel { get; }
    public Bruecke Bruecke { get; } = new();
    public Zufall Wuerfel { get; private set; }
    public Datenbestand? Daten { get; private set; }
    public Massiv? Massiv { get; private set; }
    /// <summary>Die Gegenden, die man auswählen kann (massive/index.json).</summary>
    public IReadOnlyList<Gegend> Gegenden { get; private set; } = Array.Empty<Gegend>();
    /// <summary>Das Gelände der betretenen Gegend, null solange keine ausgewählt ist (S1.1).</summary>
    public Gelaende? Gelaende { get; private set; }
    public LadeBericht Bericht { get; private set; } = new();
    public Texte Texte { get; private set; } = new();
    public Einstellungen Einstellungen { get; private set; } = Einstellungen.Lade(null, new LadeBericht());

    /// <param name="wurzel">Ordner mit daten/ und massive/ (das Repo, später der Ordner des Spiels).</param>
    /// <param name="texteOrdner">Ordner mit en.json und de.json, ohne Angabe spiel/texte unter der Wurzel.</param>
    /// <param name="einstellungenOrdner">Ordner, in dem Einstellungen, Spielstand und gezeichnete Köpfe liegen, ohne Angabe wird nichts gespeichert.</param>
    /// <param name="startzahl">Startzahl des Würfels. Ohne Angabe wird sie ausgewürfelt (neues Spiel).</param>
    public Spielkern(string wurzel, long? startzahl = null, string? texteOrdner = null, string? einstellungenOrdner = null)
    {
        Wurzel = wurzel;
        _texteOrdner = texteOrdner ?? Path.Combine(wurzel, "spiel", "texte");
        _einstellungenOrdner = einstellungenOrdner;
        Wuerfel = new Zufall(startzahl ?? NeueStartzahl());
        BaueSeiten();
        Bruecke.Satz = () => Texte.Gibt("meldung.innen") ? Texte.Hole("meldung.innen") : "";
    }

    private readonly string _texteOrdner;
    private readonly string? _einstellungenOrdner;

    private static long NeueStartzahl() => RandomNumberGenerator.GetInt32(int.MaxValue) * 2147483648L + RandomNumberGenerator.GetInt32(int.MaxValue);

    /// <summary>
    /// Liest daten/ und die Liste der Gegenden, dazu die Gegend, wenn eine ausgewählt ist (Ordner aus <see cref="Gegenden"/>).
    /// Fehler stehen im <see cref="Bericht"/>, der Kern läuft trotzdem und meldet sie der Oberfläche.
    /// </summary>
    public LadeBericht Starte(string? gegend = null)
    {
        Daten?.Dispose();
        Verlasse();
        (Daten, _, Bericht) = DatenLader.LadeGegend(Wurzel);
        Gegenden = DatenLader.LadeGegenden(Wurzel, Bericht); foreach (string datei in Karriere.Fern.Blattregal.Von(this).Kaputt) Bericht.Warnung("etappen/" + datei, "laden.karte_kaputt");
        if (gegend is not null) Bericht.Sekunden += Betrete(gegend, Bericht);
        Texte = Texte.Lade(_texteOrdner, Bericht); Texte.InFuss = () => Einstellungen.Einheiten == Einstellungen.EinheitenFuss; Texte.IstFrau = IstFrau;
        if (Daten.Hat("namen_am_berg") && Daten["namen_am_berg"].TryGetProperty("berge", out var berge)) Texte.Bergenglisch = berge.EnumerateObject().ToDictionary(x => x.Name, x => x.Value.GetString()!, StringComparer.Ordinal);
        Einstellungen = Einstellungen.Lade(_einstellungenOrdner, Bericht);
        Texte.WaehleSprache(Einstellungen.Sprache);
        StarteSeiten();
        return Bericht;
    }

    /// <summary>Für die Texte, die für Frauen und Männer verschieden sind (TEXTE 3). Namen kommen unter Lebenden nie doppelt vor, nach einem Vornamen wird unter allen gesucht, die so heißen.</summary>
    private bool IstFrau(string was, bool name)
    {
        if (name) { bool? frau = null; foreach (var k in Kartei.Alle) if (k.Name == was) return k.Frau; else if (k.Vorname == was) frau ??= k.Frau; return frau == true; }
        if (was == "leiter") return Expedition is { } x && Kartei.Finde(x.Leiter)?.Frau == true;
        return Karrierewelt is { Spieler: not 0 } w ? Kartei.Finde(w.Spieler)?.Frau == true : Werte.IchBinFrau;
    }

    /// <summary>Betritt die ausgewählte Gegend: Hier, und nur hier, werden ihre Dateien gelesen. Gibt den Bericht über das Laden.</summary>
    public LadeBericht Betrete(string gegend)
    {
        var b = new LadeBericht();
        b.Sekunden = Betrete(gegend, b);
        return b;
    }

    private double Betrete(string gegend, LadeBericht bericht)
    {
        var uhr = System.Diagnostics.Stopwatch.StartNew();
        Verlasse();
        Massiv = DatenLader.LadeMassiv(Wurzel, gegend, bericht);
        if (Massiv is not null && bericht.Ok) Gelaende = new Gelaende(Massiv);
        return uhr.Elapsed.TotalSeconds;
    }

    private void Verlasse()
    {
        if (!_laedt) Massiv?.Dispose();
        Massiv = null;
        Gelaende = null;
        Welt = null;
    }

    /// <summary>Spielstand aus dem Kern: Würfel und, was die späteren Pakete dazulegen.</summary>
    public Spielstand Speicherstand()
    {
        var stand = new System.Text.Json.Nodes.JsonObject();
        SpeichereKletterer(stand);
        SpeichereKoerper(stand);
        _vorausschau?.Vergiss();        // was sie sich beim Überlegen gemerkt haben, steht nicht im Stand. Mit und ohne Laden muss es gleich weitergehen
        SpeichereWelt(stand);
        SpeichereBewegung(stand);
        SpeichereLager(stand);
        SpeichereLinien(stand);
        SpeichereSzenen(stand);         // vor der Tour, denn sie holen dort noch ab, was gerade passiert ist
        SpeichereTour(stand);
        SpeichereExpedition(stand);
        SpeichereMarsch(stand);
        SpeichereAbenteuer(stand);
        SpeichereHeimkehr(stand);
        SpeichereBeziehungen(stand);
        SpeichereNotfall(stand);
        SpeichereTeams(stand);
        SpeichereKarriere(stand);
        SpeichereKindheit(stand);
        SpeichereRekorde(stand);
        SpeichereSeiten(stand);
        // Zuletzt, was alles drinsteht. Fehlt beim Laden etwas davon, ist die Datei beschädigt
        stand[TeileListe] = new System.Text.Json.Nodes.JsonArray(stand.Select(p => (System.Text.Json.Nodes.JsonNode?)p.Key).ToArray());
        var s = Spielstand.Von(Wuerfel, stand);
        (s.Art, s.Angaben) = (Art, Angaben(stand));
        return s;
    }

    /// <summary>
    /// Übernimmt einen Spielstand ganz oder gar nicht. Geht ein Teil nicht, läuft das alte Spiel unverändert weiter,
    /// und es kommt immer eine <see cref="SpielstandException"/> mit einem Satz für den Spieler, egal was an der Datei kaputt ist.
    /// </summary>
    public void Uebernehme(Spielstand s)
    {
        var vorher = Abzug.Von(this, Werte);
        var altesMassiv = Massiv;
        _laedt = true;
        try
        {
            var wuerfel = s.WuerfelWiederherstellen();
            PruefeTeile(s.Stand);
            PruefeArt(s); if (!s.Heil) throw new SpielstandException("spielstand.unvollstaendig");
            // Fehlen darf sonst ein Teil, ältere Spielstände haben ihn noch nicht. Steht da aber etwas anderes, ist die Datei beschädigt
            foreach (string teil in TeileImStand)
                if (s.Stand[teil] is not (null or System.Text.Json.Nodes.JsonObject)) throw new FormatException(teil);
            LadeWelt(s.Stand);
            LadeBewegung(s.Stand);
            LadeLager(s.Stand);
            LadeLinien(s.Stand);
            LadeKletterer(s.Stand);
            LadeKindheit(s.Stand);          // gleich danach, denn auf ihren Touren gehört das Wetter zur Geschichte
            LadeKoerper(s.Stand);
            LadeBeziehungen(s.Stand);
            LadeTour(s.Stand, wuerfel);
            LadeExpedition(s.Stand, wuerfel);
            LadeMarsch(s.Stand, wuerfel);
            LadeAbenteuer(s.Stand, wuerfel);
            LadeHeimkehr(s.Stand);
            LadeNotfall(s.Stand);
            LadeTeams(s.Stand, wuerfel);
            LadeSzenen(s.Stand);
            LadeKarriere(s.Stand);
            LadeRekorde(s.Stand);
            LadeSeiten(s.Stand);
            OeffneModus();
            Wuerfel = wuerfel; Bergtour?.StelleFrageWieder();
        }
        catch (Exception e) when (e is not OutOfMemoryException)
        {
            var neuesMassiv = Massiv;
            vorher.Zurueck();
            if (!ReferenceEquals(neuesMassiv, altesMassiv)) neuesMassiv?.Dispose();
            if (e is SpielstandException) throw;
            throw new SpielstandException(e, "spielstand.kaputt", ("grund", e.Message));
        }
        _laedt = false;
        if (!ReferenceEquals(altesMassiv, Massiv)) altesMassiv?.Dispose();
    }
    private static readonly string[] TeileImStand = { RekordeImStand, WeltAmBerg.ImStand, BewegungImStand, LagerImStand, LinienImStand, Kartei.ImStand, KoerperImStand, BergtourImStand, SzenenImStand, LagerszenenImStand, ExpeditionImStand, MarschImStand, HeimkehrImStand, BeziehungenImStand, NotfallImStand, TeamsImStand, AbenteuerImStand, "werte", KarriereImStand };

    /// <summary>Unter diesem Namen steht im Spielstand, welche Teile er hat.</summary>
    public const string TeileListe = "teile";

    /// <summary>Neue Spielstände zählen ihre Teile auf. Fehlt einer davon, sagt der Kern es, statt ohne ihn weiterzumachen. Ältere haben keine Liste, dort gilt ein fehlender Teil weiter als leer.</summary>
    private static void PruefeTeile(System.Text.Json.Nodes.JsonObject stand)
    {
        if (stand[TeileListe] is not { } liste) return;
        foreach (var x in liste.AsArray())
        {
            string teil = x!.GetValue<string>();
            if (stand[teil] is not null) continue;
            string satz = teil switch
            {
                WeltAmBerg.ImStand => "spielstand.ohne_welt",
                BewegungImStand => "spielstand.ohne_bewegung",
                LagerImStand => "spielstand.ohne_lager",
                LinienImStand => "spielstand.ohne_linien",
                Kartei.ImStand => "spielstand.ohne_kletterer",
                KoerperImStand => "spielstand.ohne_koerper",
                BergtourImStand => "spielstand.ohne_tour",
                _ => "spielstand.ohne_teil",
            };
            throw satz == "spielstand.ohne_teil" ? new SpielstandException(satz, ("teil", teil)) : new SpielstandException(satz);
        }
    }

    /// <summary>Solange geladen wird, bleibt die alte Gegend offen. Vielleicht wird sie noch gebraucht.</summary>
    private bool _laedt;

    public void Dispose()
    {
        Daten?.Dispose();
        Massiv?.Dispose();
    }
}
