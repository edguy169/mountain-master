namespace MountainMaster.Kern;

/// <summary>
/// Was man beim neuen Kletterer am Aussehen selbst wählt (P311). Die Wahl geht dem Würfel vor (P325). Alles andere am
/// Aussehen kommt aus <see cref="Kletterer.Zahl"/>.
/// </summary>
public sealed record AussehenWahl
{
    /// <summary>Herkunft des Gesichts (europa, ostasien, ...), Schlüssel in daten/gesichter.json "typen".</summary>
    public string Typ { get; init; } = "europa";
    /// <summary>Eines der 30 fertigen Gesichter, 0 bis 29.</summary>
    public int Gesicht { get; init; }
    public string Frisur { get; init; } = "";
    public string Haarfarbe { get; init; } = "";
    /// <summary>"" ist glatt rasiert.</summary>
    public string Bart { get; init; } = "";
    public bool Brille { get; init; }
    public string Kopf { get; init; } = "nichts";

    /// <summary>Die sechs Reihen aus P311, die erste ist glatt.</summary>
    public static readonly IReadOnlyList<string> Baerte = new[] { "", "stoppeln", "schnauz_schmal", "schnauz_normal", "schnauz_fett", "vollbart" };
    /// <summary>Nichts, Mütze, Hut, Stirnband, Gletscherbrille, Helm, Kapuze ohne und mit Fell.</summary>
    public static readonly IReadOnlyList<string> Koepfe = new[] { "nichts", "muetze", "hut", "stirnband", "stirn", "helm", "kapuze", "kapuze_fell" };
    public const int Gesichter = 30;
}

public sealed partial class Kletterer
{
    /// <summary>Die Zahl, die jeder beim Entstehen bekommt. Aus ihr kommt das Gesicht.</summary>
    public long Zahl { get; set; }
    /// <summary>Nur beim Spieler: was er selbst gewählt hat.</summary>
    public AussehenWahl? Wahl { get; set; }
    /// <summary>Die Miene aus dem Charakter, einmal beim Entstehen festgelegt (P325).</summary>
    public string Miene { get; set; } = "ruhig";
    /// <summary>Das Jahr, in dem er im Spiel entstanden ist. Von da an gibt es Bilder.</summary>
    public int Entstanden { get; set; } = Startregeln.ErstesJahr;
}

public sealed partial class Kartei
{
    static partial void SchreibeMehr(Kletterer k, System.Text.Json.Nodes.JsonObject o)
    {
        o["zahl"] = k.Zahl;
        o["miene"] = k.Miene;
        o["seit"] = k.Entstanden;
        if (k.Hochtraeger is { } h) o["hochtraeger"] = (int)h;
        if (k.Verschleiss.Count > 0) o["verschleiss"] = new System.Text.Json.Nodes.JsonArray(k.Verschleiss.Select(d => (System.Text.Json.Nodes.JsonNode?)new System.Text.Json.Nodes.JsonArray(d.Art.ToString(), (int)d.Stufe)).ToArray());
        if (k.WarSchwer != 0) o["war_schwer"] = (int)k.WarSchwer;
        if (k.Verschleisswurf is { } vw) o["verschleisswurf"] = vw;
        if (k.Wahl is { } w)
            o["wahl"] = new System.Text.Json.Nodes.JsonObject
            {
                ["typ"] = w.Typ, ["gesicht"] = w.Gesicht, ["frisur"] = w.Frisur, ["haarfarbe"] = w.Haarfarbe,
                ["bart"] = w.Bart, ["brille"] = w.Brille, ["kopf"] = w.Kopf,
            };
    }

    static partial void LiesMehr(System.Text.Json.Nodes.JsonObject o, Kletterer k)
    {
        k.Zahl = o["zahl"]!.GetValue<long>();
        k.Miene = o["miene"]!.GetValue<string>();
        k.Entstanden = o["seit"]!.GetValue<int>();
        if (o["hochtraeger"] is { } h) k.Hochtraeger = h.GetValue<int>() is var s && s >= 0 && s <= (int)Hochtraegerstufe.Spitze ? (Hochtraegerstufe)s : throw new FormatException("hochtraeger");
        if (o["verschleiss"] is System.Text.Json.Nodes.JsonArray v) k.Verschleiss = v.Select(d => new Dauerschaden(Enum.Parse<Zustandsart>(d![0]!.GetValue<string>()), d[1]!.GetValue<int>() is var s and (1 or 2) ? (Stufe)s : throw new FormatException("verschleiss"))).ToArray();
        k.WarSchwer = (byte)(o["war_schwer"]?.GetValue<int>() ?? 0); k.Verschleisswurf = o["verschleisswurf"]?.GetValue<long>();
        if (o["wahl"] is System.Text.Json.Nodes.JsonObject w)
            k.Wahl = new AussehenWahl
            {
                Typ = w["typ"]!.GetValue<string>(), Gesicht = w["gesicht"]!.GetValue<int>(), Frisur = w["frisur"]!.GetValue<string>(),
                Haarfarbe = w["haarfarbe"]!.GetValue<string>(), Bart = w["bart"]!.GetValue<string>(), Brille = w["brille"]!.GetValue<bool>(),
                Kopf = w["kopf"]!.GetValue<string>(),
            };
    }
}
