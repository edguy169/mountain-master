using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere;

/// <summary>Wie eine neue Welt anfängt.</summary>
/// <param name="Leute">So viele Kletterer gibt es am Anfang (A46: 1.000, gern bis 2.000).</param>
/// <param name="Spieler">Die Nummer der eigenen Figur in der Kartei, 0 für eine Welt ohne Spieler.</param>
/// <param name="Saat">Startzahl der Welt, ohne Angabe aus dem Würfel des Kerns.</param>
/// <param name="Themen">Welche Themen echt sind und welche Platzhalter, ohne Angabe alle echten.</param>
public sealed record Karriereangaben(int Leute = 1000, int Spieler = 0, long? Saat = null, Themenwahl? Themen = null)
{
    /// <summary>Das Spiel beginnt am 1. Januar 1963.</summary>
    public static readonly DateOnly Beginn = new(Startregeln.ErstesJahr, 1, 1);
}

/// <summary>
/// Der World Mode: der Kalender läuft Tag für Tag, und die Themen füllen ihn. Diese Klasse hält das Gerüst und die acht Anschlüsse zusammen. Wie alles zusammenspielt, steht in spiel/WM_GERUEST.md.
/// </summary>
public sealed class Karrierewelt
{
    public Spielkern Kern { get; }
    public Karriereregeln Regeln { get; }
    /// <summary>Startzahl der Welt, aus ihr kommen die Würfel aller Themen.</summary>
    public long Saat { get; }
    /// <summary>Der Tag, dessen Morgen gerade ist.</summary>
    public DateOnly Heute { get; private set; }

    public Kalender Kalender { get; }
    public Vormerkliste Vormerkliste { get; }
    public Verteiler Verteiler { get; }
    public Bestand Bestand { get; }
    public Fahrten Fahrten { get; }
    public Fragen Fragen { get; }
    public Rueckblick Rueckblick { get; }
    public Messung Messung { get; } = new();

    // Die acht Anschlüsse und die fernen Touren
    public IZeit Zeit { get; }
    /// <summary>Ferne Touren ohne Karte (WM-E), gerufen vor allem von Thema 1.</summary>
    public IFern Fern { get; }
    public ILeute Leute { get; }
    public IBeziehungen Beziehungen { get; }
    public IPlanung Planung { get; }
    public IExpeditionen Expeditionen { get; }
    public IGeld Geld { get; }
    public IRuhm Ruhm { get; }
    public ISeiten Seiten { get; }

    /// <summary>Alle Themen in der Reihenfolge, in der sie anfangen und Meldungen hören. Leute zuerst, denn ohne sie gibt es nichts anzuhängen.</summary>
    public IReadOnlyList<Thema> Themen { get; }

    /// <summary>Die Nummer der eigenen Figur oder 0.</summary>
    public int Spieler { get; }
    public bool SpielerLebt => Spieler != 0 && Bestand.Lebt(Spieler);
    /// <summary>Wo die eigene Figur gerade ist.</summary>
    public Lebenslage Lage => SpielerLebt ? Fahrten.Lage(Spieler) : Lebenslage.Zuhause;

    /// <summary>Die Fahrt, auf der die eigene Figur gerade am Berg ist. Auch noch, wenn sie dort gestorben ist, bis die Tour zu Ende ist.</summary>
    public Fahrt? SpielerAmBerg => Spieler != 0 && Fahrten.Laufende(Spieler) is { Stand: Fahrtstand.AmBerg } f ? f : null;

    /// <summary>Welche Themen echt sind. Spielt jemand anderes weiter, bleibt es dabei.</summary>
    internal Themenwahl Wahl { get; }

    private readonly List<Halt> _halte = new();
    private bool _laeuft;

    private Karrierewelt(Spielkern kern, Karriereregeln regeln, long saat, int spieler, DateOnly heute, Themenwahl wahl)
    {
        (Kern, Regeln, Saat, Spieler, Heute) = (kern, regeln, saat, spieler, heute);
        Verteiler = new(this); Vormerkliste = new(this); Bestand = new(this); Fahrten = new(this); Fragen = new(this); Rueckblick = new(this); Kalender = new(this);
        Wahl = wahl; var t = wahl.Baue();
        Leute = t.Hole<ILeute>(); Beziehungen = t.Hole<IBeziehungen>(); Geld = t.Hole<IGeld>(); Ruhm = t.Hole<IRuhm>(); Planung = t.Hole<IPlanung>(); Expeditionen = t.Hole<IExpeditionen>(); Zeit = t.Hole<IZeit>(); Fern = t.Hole<IFern>(); Seiten = t.Hole<ISeiten>();
        Themen = t.Alle;

        const string g = "geruest";
        Vormerkliste.Tue(g, Bestand.GeburtstagArt, Bestand.HatGeburtstag);
        Vormerkliste.Tue(g, Fahrten.WeiterArt, Fahrten.Weiter);
        Vormerkliste.Tue(g, Kalender.TerminArt, Kalender.TerminIstDa);
        Vormerkliste.Tue(g, Fragen.LetzterTagArt, Fragen.LetzterTag);
        Vormerkliste.Tue(g, Fragen.FristVorbeiArt, Fragen.FristVorbei);
        Vormerkliste.Tue(g, MonatArt, NeuerMonat);
        // Zuerst das Gerüst, damit ein Toter auf keiner Fahrt mehr steht, wenn die Themen davon hören
        Verteiler.Hoere<Gestorben>(g, m =>
        {
            Fahrten.IstGestorben(m.Wer);
            Fragen.FragtNichtMehr(m.Wer);
            if (m.Wer != Spieler) return;
            Fragen.SpielerIstTot();
            _halte.Add(new Halt(Anhaltegrund.Gestorben, m.Wer));
        });
        Verteiler.Hoere<KarriereGeaendert>(g, m => { if (m.Neu == Karrierestand.Rente) Fragen.FragtNichtMehr(m.Wer, true); });
        foreach (var x in Themen) x.Verbinde(this);
    }

    /// <summary>Eine neue Welt am 1. Januar 1963.</summary>
    public static Karrierewelt Neu(Spielkern kern, Karriereangaben a)
    {
        if (a.Spieler != 0 && kern.Kartei.Finde(a.Spieler) is null) throw new ArgumentException("Die eigene Figur steht nicht in der Kartei");
        var k = new Karrierewelt(kern, kern.Karriereregeln, a.Saat ?? kern.Wuerfel.RandRange(1L << 31), a.Spieler, Karriereangaben.Beginn, a.Themen ?? Themenwahl.Echt);
        k.Verteiler.Schritt(() =>
        {
            if (a.Spieler != 0) k.Bestand.Nimm(kern.Kartei[a.Spieler]);
            k.Leute.FuelleWelt(a.Leute);
            foreach (var x in k.Themen) { x.BeginneNeu(); foreach (var p in k.Bestand.Lebende) x.NimmAuf(p); }
            k.Vormerkliste.Merke(k.Heute.AddMonths(1), MonatArt);
            k._laeuft = true;
        });
        return k;
    }

    internal void NimmAuf(Mensch p)
    {
        if (!_laeuft) return;       // beim Bauen der Welt kommt jeder gleich noch dran
        foreach (var x in Themen) x.NimmAuf(p);
        Verteiler.Melde(new PersonDazu(p.Nummer));
    }

    /// <summary>Jemand anderes spielt weiter. Er kommt erst jetzt in die Welt, damit ihn alle Themen von Anfang an als Spieler sehen und ihm niemand ein Leben auswürfelt (P198).</summary>
    internal void SpielerWechselt(int alt)
    {
        Kalender.NeuerSpieler();
        Verteiler.Schritt(() => { bool da = Bestand.Finde(Spieler) is not null; if (!da) Bestand.Nimm(Kern.Kartei[Spieler]); foreach (var x in Themen) x.Uebernimmt(alt, da); });
    }

    // ---- Die Zeit vergeht (P77) -----------------------------------------------------------------------------------------------

    public Vorlauf Weiter(int tage = 1) => BisZu(Heute.AddDays(tage));

    /// <summary>Spult vor, bis etwas passiert, höchstens so viele Tage.</summary>
    public Vorlauf BisEtwasPassiert(int hoechstens = 366) => BisZu(Heute.AddDays(hoechstens));

    /// <summary>Spult bis zum Morgen dieses Tages vor. Hält vorher an, wenn es einen Grund gibt. Es wird kein Tag übersprungen.</summary>
    public Vorlauf BisZu(DateOnly ziel)
    {
        var von = Heute;
        while (_halte.Count == 0 && Heute < ziel)
        {
            if (Lage == Lebenslage.Berg && Seiten.SpieltAmBerg) { Halte(Anhaltegrund.AmBerg); break; }
            EinTag(true);
        }
        var h = _halte.ToArray();
        _halte.Clear();
        return new Vorlauf(von, Heute, h);
    }

    /// <summary>
    /// Der Spieler ist am Berg und dort ist es schon dieser Tag. Die Welt zieht nach, ohne anzuhalten. Was inzwischen passiert ist, erfährt er, sobald zuhause die Zeit wieder läuft.
    /// </summary>
    public void FolgeDemBerg(DateOnly tag)
    {
        if (SpielerAmBerg is null) throw new InvalidOperationException("Der Spieler ist nicht am Berg");
        while (Heute < tag) EinTag(false);
    }

    private void EinTag(bool zuhause)
    {
        if (zuhause && SpielerLebt && Lage == Lebenslage.Zuhause) Verteiler.Schritt(Kalender.LebeTag);
        Vormerkliste.TagIstDa();        // was im Lauf des Tages noch auf heute gelegt wurde
        Heute = Heute.AddDays(1);
        Kalender.Aufraeumen();
        Vormerkliste.TagIstDa();
    }

    private const string MonatArt = "geruest/monat";
    private void NeuerMonat(Vormerkung v)
    {
        Vormerkliste.Merke(Heute.AddMonths(1), MonatArt);
        var vorher = Heute.AddMonths(-1);
        Verteiler.Melde(new MonatVorbei(vorher.Year, vorher.Month));
        if (Heute.Month == 1) Verteiler.Melde(new JahrBeginnt(Heute.Year));
    }

    /// <summary>Hält das Spiel an diesem Morgen an, wenn der Spieler das nicht abgeschaltet hat (P77). In einer Welt ohne Spieler passiert nichts.</summary>
    /// <remarks>Ein Satz dazu steht immer auch im Tagebuch. Wer das Anhalten abschaltet, erfährt es trotzdem (REDWM 23).</remarks>
    public void Halte(Anhaltegrund grund, int wer = 0, TextRef? text = null)
    {
        if (SpielerLebt && text is not null && grund is Anhaltegrund.Einladung or Anhaltegrund.GeldAus) Beziehungen.Notiere(wer == Spieler ? 0 : wer, text);
        // Auch was abgeschaltet ist, soll er erfahren
        if (SpielerLebt && text is null && !Kalender.HaeltBei(grund) && grund is Anhaltegrund.UnfallBeiFreunden or Anhaltegrund.VerletzungVerheilt)
            Beziehungen.Notiere(wer == Spieler ? 0 : wer, Haltsatz(grund, wer));
        HalteNur(grund, wer, text);
    }
    /// <summary>Der Satz zum Anhalten. Bei einem Freund steht darin, was war: tot, verletzt und bis wann, oder nur, dass etwas ist (WM-FUNDE, O F23).</summary>
    public TextRef Haltsatz(Anhaltegrund grund, int wer)
    {
        if (grund == Anhaltegrund.AmBerg && Fahrten.Laufende(Spieler) is { } f && Karriereregeln.IstAbenteuer(f.Ziel)) return TextRef.Von("karriere_zuhause.halt_amziel"); string name = Bestand.Finde(wer)?.Name ?? ""; if (grund != Anhaltegrund.UnfallBeiFreunden || wer == 0 || wer == Spieler) return TextRef.Von("karriere_zuhause.halt_" + grund.ToString().ToLowerInvariant(), ("name", name));
        if (!Bestand.Lebt(wer)) return TextRef.Von("karriere_zuhause.halt_gestorben", ("name", name));
        return Leute.KrankBis(wer) is { } bis ? TextRef.Von("karriere_zuhause.halt_freund_verletzt", ("name", name), ("bis", bis.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture))) : TextRef.Von("karriere_zuhause.halt_unfallbeifreunden", ("name", name));
    }
    internal void HalteNur(Anhaltegrund grund, int wer = 0, TextRef? text = null)
    {
        if (SpielerLebt && Kalender.HaeltBei(grund)) _halte.Add(new Halt(grund, wer, text));
    }

    // ---- Spielstand -----------------------------------------------------------------------------------------------------------

    /// <summary>Die Version des Gerüsts im Spielstand. Jedes Thema hat dazu seine eigene.</summary>
    public const int Version = 1;

    public JsonObject Speichern()
    {
        var themen = new JsonObject();
        foreach (var x in Themen) themen[x.Kennung] = x.Speichern();
        var o = new JsonObject
        {
            ["v"] = Version, ["saat"] = Saat, ["spieler"] = Spieler, ["heute"] = Heute.DayNumber, ["bestand"] = Bestand.Speichern(), ["fahrten"] = Fahrten.Speichern(), ["vormerkungen"] = Vormerkliste.Speichern(),
            ["kalender"] = Kalender.Speichern(), ["fragen"] = Fragen.Speichern(), ["rueckblick"] = Rueckblick.Speichern(), ["themen"] = themen,
        };
        if (_halte.Count > 0) o["halte"] = new JsonArray(_halte.Select(h => { var a = new JsonArray((int)h.Grund, h.Wer); if (h.Text is { } t) a.Add((JsonNode)Textstand.Schreibe(t)); return (JsonNode?)a; }).ToArray());
        return o;
    }

    /// <summary>Baut die Welt aus einem Spielstand. Die Kartei des Kerns muss schon geladen sein. Kennt der Stand ein Thema noch nicht, fängt es für die laufende Welt neu an.</summary>
    public static Karrierewelt Laden(Spielkern kern, JsonObject o, Themenwahl? themen = null)
    {
        int v = o["v"]!.GetValue<int>();
        if (v > Version) throw new SpielstandException("spielstand.zu_neu", ("version", v), ("ziel", Version));
        var k = new Karrierewelt(kern, kern.Karriereregeln, o["saat"]!.GetValue<long>(), o["spieler"]!.GetValue<int>(), DateOnly.FromDayNumber(o["heute"]!.GetValue<int>()), themen ?? Themenwahl.Echt);
        k.Bestand.Laden(o["bestand"]!.AsArray());
        k.Vormerkliste.Laden(o["vormerkungen"]!.AsObject());
        k.Fahrten.Laden(o["fahrten"]!.AsObject());
        k.Kalender.Laden(o["kalender"]!.AsObject());
        k.Fragen.Laden(o["fragen"]!.AsObject());
        k.Rueckblick.Laden(o["rueckblick"]!.AsArray());
        foreach (var n in o["halte"]?.AsArray() ?? new JsonArray()) k._halte.Add(new Halt((Anhaltegrund)n![0]!.GetValue<int>(), n[1]!.GetValue<int>(), n.AsArray().Count > 2 ? Textstand.Lies(n[2]!.AsArray()) : null));
        k._laeuft = true;
        var teile = o["themen"]!.AsObject();
        // Ein Thema, das neu anfängt, darf die anderen schon fragen. Deshalb kommen erst alle, die ihren Teil haben
        k.Verteiler.Schritt(() =>
        {
            foreach (var x in k.Themen.OrderBy(x => teile[x.Kennung] is JsonObject t && (t["v"]!.GetValue<int>() > 0 || x.Version == 0) ? 0 : 1)) x.Laden(teile[x.Kennung] as JsonObject);
            if (k.SpielerHoertAuf) k.Fragen.SpielerIstTot(); else if (k.SpielerLebt) k.Expeditionen.NachDemLaden();
        });
        return k;
    }
    /// <summary>Der Spieler lebt, klettert aber nicht mehr. Für ihn vergeht keine Zeit mehr, bis jemand anderes weiterspielt.</summary>
    internal bool SpielerHoertAuf => SpielerLebt && Ruhm.Stand(Spieler) == Karrierestand.Rente;
}
