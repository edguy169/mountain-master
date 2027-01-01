namespace MountainMaster.Kern;

/// <summary>Was einem Kletterer fehlen kann (Kapitel "Die Zustände und was sie kosten", dazu die Krankheiten aus P65). Die Namen stehen auch in daten/koerper.json.</summary>
public enum Zustandsart : byte
{
    Knoechel, Beinbruch, Knie, Handgelenk, Hand, Schulter, Rippen, Ruecken, Gehirnerschuetterung, Gesicht, InnereVerletzung, Quetschung, OffeneWunde, Prellung,
    Blitz, ErfroreneFinger, ErfroreneZehen, Unterkuehlung, Durst, Hitze, Schneeblindheit, Lungenoedem, Hirnoedem, Panik, Vergiftung,
    Hoehenkrankheit, Hunger,
    Durchfall, Hoehenhusten, Lungenentzuendung, Schlaganfall, Herzinfarkt,
}

/// <summary>Wie schlimm. Keine heißt, der Zustand ist nicht da.</summary>
public enum Stufe : byte { Keine, Leicht, Mittel, Schwer, SehrSchwer }

/// <summary>Ob einer noch gehen oder klettern kann (P322).</summary>
public enum Kann : byte { Selbst, NurGestuetzt, GehtNicht }

/// <summary>
/// Antwort auf die Frage, ob er noch gehen oder klettern kann, und wievielmal so lang er dafür braucht (1 heißt normal).
/// Dass beim Stützen beide doppelt so lang brauchen, steckt nicht in <paramref name="Zeit"/>.
/// </summary>
public readonly record struct Fortkommen(Kann Kann, double Zeit);

/// <summary>Woran jemand gestorben ist.</summary>
public enum Todesursache : byte { Keine, Sturz, Steinschlag, Eisschlag, Lawine, Spalte, Blitz, Kaelte, Oedem, Hunger, Durst, Lungenentzuendung, Verletzung, Ertrunken, Angriff }

/// <summary>
/// Eine Verletzung oder Krankheit, die heilen muss. Was sie kostet, wird jeden Tag gleichmäßig weniger (P121).
/// </summary>
public sealed class Leiden
{
    public Zustandsart Art { get; internal init; }
    public Stufe Stufe { get; internal set; }
    /// <summary>So viel ist noch nicht verheilt, 1 bis 0.</summary>
    public double Rest { get; internal set; } = 1;
    /// <summary>So viele Tage dauert die ganze Heilung.</summary>
    public double Heiltage { get; internal set; }
    /// <summary>Tage, seit es da ist oder schlimmer wurde.</summary>
    public double Tage { get; internal set; }
    /// <summary>Geschient, zählt fürs Gehen und Klettern eine Stufe leichter (P326).</summary>
    public bool Geschient { get; internal set; }
    /// <summary>Verbunden, entzündet sich seltener (P326).</summary>
    public bool Verbunden { get; internal set; }
    public bool Entzuendet { get; internal set; }
    /// <summary>Überleben des Besten, der ihn behandelt hat, 0 wenn niemand. Weniger Dauerschäden (P120).</summary>
    public double Behandler { get; internal set; }
    /// <summary>Tage im Krankenhaus.</summary>
    public int Krankenhaustage { get; set; }
    /// <summary>Ob sich die Wunde entzündet, wird einmal gewürfelt.</summary>
    internal bool Geprueft { get; set; }
}

/// <summary>Was nach der Heilung für immer bleibt (P121).</summary>
public readonly record struct Dauerschaden(Zustandsart Art, Stufe Stufe);

/// <summary>Was der Körper meldet. Die Texte stehen unter koerper. in den Sprachdateien, siehe <see cref="Koerpermeldung.Text"/>.</summary>
public enum Koerperereignis : byte { Verletzt, Taub, Erfroren, Unterkuehlt, Hoehenkrank, Oedem, OedemVorbei, Krank, Schlimmer, Geheilt, Dauerschaden, Erschoepft, Zusammengebrochen, FlascheLeer, Tot, Durchnaesst }

public readonly record struct Koerpermeldung(int Kletterer, Koerperereignis Was, Zustandsart? Zustand = null, Stufe Stufe = Stufe.Keine)
{
    /// <summary>Schlüssel in den Sprachdateien.</summary>
    public string Text => Koerpertexte.Schluessel(Was);
    internal System.Text.Json.Nodes.JsonArray Speichern() => new(Kletterer, (int)Was, Zustand is { } z ? (int)z : null, (int)Stufe);
    internal static Koerpermeldung Laden(System.Text.Json.Nodes.JsonNode n) => new(n[0]!.GetValue<int>(), (Koerperereignis)n[1]!.GetValue<int>(), n[2] is { } z ? (Zustandsart)z.GetValue<int>() : null, (Stufe)n[3]!.GetValue<int>());
}

/// <summary>Schlüssel der Texte zu Zuständen, Stufen und Meldungen, jeweils in der Reihenfolge der Aufzählung.</summary>
public static class Koerpertexte
{
    private static readonly string[] Zustaende =
    {
        "koerper.zustand_knoechel", "koerper.zustand_beinbruch", "koerper.zustand_knie", "koerper.zustand_handgelenk", "koerper.zustand_hand", "koerper.zustand_schulter",
        "koerper.zustand_rippen", "koerper.zustand_ruecken", "koerper.zustand_gehirnerschuetterung", "koerper.zustand_gesicht", "koerper.zustand_innere_verletzung", "koerper.zustand_quetschung",
        "koerper.zustand_offene_wunde", "koerper.zustand_prellung", "koerper.zustand_blitz", "koerper.zustand_erfrorene_finger", "koerper.zustand_erfrorene_zehen", "koerper.zustand_unterkuehlung",
        "koerper.zustand_durst", "koerper.zustand_hitze", "koerper.zustand_schneeblindheit", "koerper.zustand_lungenoedem", "koerper.zustand_hirnoedem", "koerper.zustand_panik",
        "koerper.zustand_vergiftung", "koerper.zustand_hoehenkrankheit", "koerper.zustand_hunger", "koerper.zustand_durchfall", "koerper.zustand_hoehenhusten", "koerper.zustand_lungenentzuendung",
        "koerper.zustand_schlaganfall", "koerper.zustand_herzinfarkt",
    };
    private static readonly string[] Stufen = { "koerper.stufe_keine", "koerper.stufe_leicht", "koerper.stufe_mittel", "koerper.stufe_schwer", "koerper.stufe_sehr_schwer" };
    private static readonly string[] Tode =
    {
        "koerper.tod_keine", "koerper.tod_sturz", "koerper.tod_steinschlag", "koerper.tod_eisschlag", "koerper.tod_lawine", "koerper.tod_spalte",
        "koerper.tod_blitz", "koerper.tod_kaelte", "koerper.tod_oedem", "koerper.tod_hunger", "koerper.tod_durst", "koerper.tod_lungenentzuendung",
        "koerper.tod_verletzung", "koerper.tod_ertrunken", "koerper.tod_angriff",
    };
    private static readonly string[] Ereignisse =
    {
        "koerper.verletzt", "koerper.taub", "koerper.erfroren", "koerper.unterkuehlt", "koerper.hoehenkrank", "koerper.oedem",
        "koerper.oedem_vorbei", "koerper.krank", "koerper.schlimmer", "koerper.geheilt", "koerper.dauerschaden", "koerper.erschoepft",
        "koerper.zusammengebrochen", "koerper.flasche_leer", "koerper.tot", "koerper.durchnaesst",
    };

    public static string Schluessel(Zustandsart z) => Zustaende[(int)z];
    public static string Schluessel(Stufe s) => Stufen[(int)s];
    public static string Schluessel(Todesursache t) => Tode[(int)t];
    public static string Schluessel(Koerperereignis e) => Ereignisse[(int)e];
}
