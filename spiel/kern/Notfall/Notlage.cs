using System.Text.Json.Nodes;
using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Notfall;

/// <summary>Wer zuhause wartet, wenn man niemandem gesagt hat, wohin man geht (RETTUNG Punkt 1).</summary>
public enum Zuhause : byte { LebtZusammen, Freunde, Allein }

public enum Notart : byte
{
    /// <summary>Er kommt nicht mehr selbst von der Stelle.</summary>
    Liegt,
    /// <summary>Er steckt in einer Spalte und kommt nicht heraus.</summary>
    InDerSpalte,
    /// <summary>Die ganze Gruppe kommt weder vor noch zurück.</summary>
    SitzenFest,
    /// <summary>Er kann gehen, kommt hier aber weder kletternd noch am Seil weiter.</summary>
    Haengt,
    /// <summary>Er ist tot, und die anderen bringen ihn hinunter.</summary>
    Toter,
}

/// <summary>Was jemand in einem Notfall tun kann, das Wirksamste zuerst (P170).</summary>
public enum Nothandlung : byte
{
    /// <summary>Ihn mit den anderen hinunterbringen, bis in Sicherheit oder bis dorthin, wo ihn jemand holen kann.</summary>
    Hinunterbringen,
    /// <summary>Bei ihm bleiben und ihn versorgen, bis Hilfe kommt oder er tot ist.</summary>
    Dableiben,
    /// <summary>Hinuntergehen und Hilfe holen.</summary>
    HilfeHolen,
    /// <summary>Gehen, ohne dass noch Hilfe möglich ist.</summary>
    Weggehen,
    /// <summary>Ihm eine eigene Flasche geben. Danach entscheidet er weiter, was er tut.</summary>
    SauerstoffGeben,
    /// <summary>Der Hilfe braucht, bleibt, wo er ist, ruft und gibt Zeichen (RETTUNG Punkt 1).</summary>
    Signale,
    /// <summary>Er schützt sich, so gut es geht, und wartet.</summary>
    Schutz,
    /// <summary>Er sitzt fest und wagt es hinauf.</summary>
    Riskieren,
    /// <summary>Er geht oder schleppt sich selbst hinunter.</summary>
    Zurueck,
    /// <summary>Nach einer Lawine: sofort suchen und graben (RETTUNG Punkt 5).</summary>
    Graben,
    /// <summary>Erst nachsehen, ob noch etwas nachkommt, dann graben.</summary>
    ErstSchauen,
    /// <summary>Um Hilfe rufen und dabei anfangen.</summary>
    HilfeRufen,
    /// <summary>Sich selbst in Sicherheit bringen.</summary>
    InSicherheit,
    /// <summary>Ihn aus der Spalte ziehen.</summary>
    Herausziehen,
    /// <summary>Zu ihm hinuntersteigen und nachsehen.</summary>
    ZuIhm,
    /// <summary>Die Schritte, bevor sie aufbrechen (RETTUNG Punkt 4): hingehen oder nicht, die Nachricht weitergeben, wer geht und womit.</summary>
    Hingehen, NichtHelfen, MeldeWeiter, AlleGehen, ZuZweit, MitAllem, Leicht,
    /// <summary>Ihn zuerst verbinden, schienen und ihm Medizin geben, oder gleich weitermachen.</summary>
    Versorgen, OhneVersorgen,
    /// <summary>Den Einsatz abbrechen.</summary>
    Abbrechen,
}

/// <summary>Eine Möglichkeit mit der Einschätzung des eigenen Kletterers.</summary>
/// <param name="Gefahr">Wie gefährlich sie ihm vorkommt, 0 bis 100.</param>
/// <param name="Grenze">Wie viel er für diesen Menschen in Kauf nimmt.</param>
/// <param name="Stunden">Wie lange es ungefähr dauert.</param>
/// <param name="Helfer">Wie viele es dafür braucht.</param>
public readonly record struct Notwahl(Nothandlung Was, double Gefahr, double Grenze, double Stunden, int Helfer);

/// <summary>Der Spieler ist dabei, wenn jemand in Not ist, und entscheidet selbst, was er tut (P170).</summary>
/// <param name="Rat">Nummer der Wahl, die sein Kletterer von sich aus träfe.</param>
public sealed record Notfallfrage(Berggruppe Gruppe, Mitglied Wer, Mitglied Opfer, HilfeAussicht Aussicht, IReadOnlyList<Notwahl> Moeglich, int Rat)
{
    /// <summary>Um welchen Schritt des Einsatzes es geht, null bei allem anderen.</summary>
    public Einsatzschritt? Schritt { get; init; }
}

/// <summary>Etwas aus dem Notfall, wofür es in der Liste der Ereignisse kein eigenes gibt. Der Text steht unter diesem Schlüssel in en.json und de.json.</summary>
/// <param name="Wer">Nummern in der Kartei, in der Reihenfolge der Lücken wer und wen.</param>
/// <param name="Draussen">Das wissen nur die anderen. Wer hier in Not ist, hat weder Funk noch Telefon und erfährt es nicht (Merkliste 43).</param>
public sealed record Notfallmeldung(string Schluessel, DateOnly Tag, double Uhr, int Feld, IReadOnlyList<int> Wer, bool Draussen = false);

/// <summary>Leute, die von sich aus helfen könnten: aus einem anderen Lager oder aus einem anderen Team. Sie kommen als echte Kletterer dazu.</summary>
/// <param name="Da">Wann sie bei der Gruppe wären, wenn sie gleich losgehen.</param>
public sealed record Nothelfer(IReadOnlyList<Mitglied> Leute, DateTime Da);

/// <summary>
/// Wer sonst noch am Berg ist und helfen oder suchen kann. Die Lager der eigenen Expedition stehen in <see cref="Lagerhelfer"/>, andere Teams füllt S4d (kern/Teams). Solange es keine gibt, ist die Liste leer.
/// </summary>
public interface INotfallhelfer
{
    /// <summary>Hört dort jemand einen Funkspruch? Dafür braucht es ein Handgerät oder eine Station (P13, P72).</summary>
    bool HatFunk { get; }
    /// <summary>Wer von hier aus zu diesem Feld kommen könnte. Ob sie es sich trauen, rechnet der Notfall.</summary>
    /// <param name="ausserDieser">Diese Gruppe ist selbst in Not oder schon dort.</param>
    IEnumerable<Nothelfer> Helfer(Bergtour tour, Berggruppe ausserDieser, DateTime jetzt);
    /// <summary>Findet jemanden wieder, der schon unterwegs war, als gespeichert wurde.</summary>
    Mitglied? Finde(int nummer);
}

/// <summary>Ein Einsatz der Rettung. Bezahlt wird er hinterher, auch wenn er vergeblich war (P151).</summary>
public sealed record Rettungseinsatz(DateOnly Tag, string Region, Rettungsstufe Stufe, int Fluege, double KostenM, IReadOnlyList<int> Fuer, bool Gerettet, int RetterVerletzt);

/// <summary>Was zwischen zwei Leuten am Berg geschah und in der Welt mehr heißt als eine Zahl (Anfrage 57).</summary>
public enum Berganlassart : byte { Gerettet, Zurueckgelassen, PlatzFair, PlatzUnfair, AbspracheGebrochen }
/// <param name="Wem">Der Gerettete, der Zurückgelassene, wer keinen Platz bekam oder wem etwas versprochen war.</param>
/// <param name="Von">Der Retter, wer ging, wer den Platz bekam oder sein Wort brach.</param>
public readonly record struct Berganlass(int Wem, int Von, Berganlassart Art);

/// <summary>
/// Alles, was eine Tour für Notfälle braucht. Hängt sie an <see cref="Bergtour.Rettung"/>, endet keine Tour mehr damit, dass jemand Hilfe braucht.
/// </summary>
public sealed class Notfalldienst
{
    public Notfallregeln Regeln { get; }
    public Rettungsdienst Dienst { get; }
    public List<INotfallhelfer> Andere { get; } = new();
    /// <summary>Ein Einsatz ist vorbei, die Rechnung kommt.</summary>
    public Action<Rettungseinsatz>? Bezahlt { get; init; }
    /// <summary>Jemand bleibt am Berg.</summary>
    public Action<ToterAmBerg>? Bleibt { get; init; }
    /// <summary>Was einer danach vom anderen hält: wer, von wem, Vertrauen, Sympathie (P130).</summary>
    public Action<int, int, double, double>? Denkt { get; init; }
    /// <summary>Er hat den anderen gerettet oder zurückgelassen. Die Zahlen dazu sind da schon eingetragen.</summary>
    public Action<Berganlass>? Merkt { get; init; }
    /// <summary>Eine Lawine hat jemanden erfasst.</summary>
    public Action<Leiten.Tourlawine>? Lawine { get; init; }
    /// <summary>Wen eine Gruppe auf diesen Feldern findet.</summary>
    public Func<Berggruppe, IReadOnlyList<int>, IReadOnlyList<ToterAmBerg>>? Vorbei { get; init; }
    /// <summary>Gruppen anderer Teams, die in der Nähe sein könnten. Wie weit sie weg sind, prüft die Tour.</summary>
    public Func<Berggruppe, IEnumerable<Berggruppe>>? Nachbarn { get; set; }
    /// <summary>Wer zuhause auf jemanden wartet, nach Nummer in der Kartei. Der World Mode liefert es. null heißt, es gibt kein Zuhause, wie bei einer einzelnen Tour (RETTUNG Punkt 1).</summary>
    public Func<int, Zuhause?>? WerWartet { get; init; }
    /// <summary>Nummer der Karte in der Massivliste, danach richtet sich, von wo die Rettung kommt.</summary>
    public int Karte { get; init; }
    /// <summary>Ein Bote braucht vom Ende des Wegs so viele Gehtage bis zum nächsten Telefon. Auf einer normalen Tour ist es dort, wo sie losgingen.</summary>
    public double GehtageBisTelefon { get; init; }
    public Notfalldienst(Notfallregeln regeln, Rettungsdienst dienst) { Regeln = regeln; Dienst = dienst; }
}

/// <summary>Der Stand eines Notfalls in einer Gruppe.</summary>
public sealed class Notlage
{
    /// <summary>Um wen es geht.</summary>
    public required int Wer { get; set; }
    public Notart Art { get; internal set; }
    public required DateTime Seit { get; init; }
    public bool Versorgt { get; internal set; }
    /// <summary>Sie bringen ihn gerade hinunter.</summary>
    public bool Unterwegs { get; internal set; }
    /// <summary>Weiß jemand außerhalb der Gruppe davon und wo sie sind?</summary>
    public DateTime? Gemeldet { get; internal set; }
    /// <summary>Ab dann kann ein Hubschrauber fliegen, wenn das Wetter passt.</summary>
    public DateTime? HubschrauberAb { get; internal set; }
    /// <summary>Ab dann steht der Trupp oder stehen Freiwillige am Fuß der Route.</summary>
    public DateTime? AmFussAb { get; internal set; }
    /// <summary>Der Trupp steigt auf und ist dann oben.</summary>
    public DateTime? TruppOben { get; internal set; }
    /// <summary>So viele Retter sind bei ihnen.</summary>
    public int Retter { get; internal set; }
    public int Fluege { get; internal set; }
    public int RetterVerletzt { get; internal set; }
    /// <summary>Gruppen, die hinuntergehen und Hilfe holen.</summary>
    internal List<int> Boten { get; } = new();
    /// <summary>Ein Bote hat von einer Hütte aus angerufen, um diese Zeit.</summary>
    internal DateTime? Angerufen { get; set; }
    /// <summary>Wer außer ihm noch in der Spalte steckt und nicht helfen kann.</summary>
    internal List<int> AuchDrin { get; } = new();
    /// <summary>Wer aus anderen Lagern oder Teams unterwegs ist, um zu helfen.</summary>
    internal List<(DateTime Da, int[] Wer, double Gefahr)> Kommen { get; } = new();
    /// <summary>So lange können sie hier ohne Seil noch stehen, und seit wann sie stehen (RETTUNG Punkt 2). null heißt, sie hängen im Seil oder haben Platz.</summary>
    public DateTime? StehtBis { get; internal set; }
    internal DateTime? StandAb;
    /// <summary>Was der Spieler gerade tut, der selbst Hilfe braucht.</summary>
    public Nothandlung? Tat { get; internal set; }
    /// <summary>Sie wagen es: 0 hinunter, 1 hinauf, 2 was weniger gefährlich ist.</summary>
    internal int? Wagt;
    /// <summary>Er schleppt sich allein hinunter.</summary>
    internal bool Selbst;
    internal bool Schwach;
    /// <summary>Der Spieler in einer anderen Gruppe hat es schon gehört und sich entschieden.</summary>
    internal bool SpielerWeiss;
    /// <summary>Seit wann sie ihn ohne neue Frage tragen, und will der Spieler ihn zuerst versorgen?</summary>
    internal DateTime TraegtSeit; internal bool? Versorgt1;
    /// <summary>Ein Suchtrupp der Rettung hat sie gefunden und ist schon hier draußen.</summary>
    internal bool TruppDraussen;
    internal bool Entschieden, Einsatz; internal DateTime Wieder; internal double Irrtum; internal int BisStelle = int.MaxValue, Stelle = -1; internal double TiefeM; internal bool Probiert; internal DateTime TruppWieder; internal Nothandlung? Wahl; internal bool Geholfen, TruppWartet, FlugWartet;
    internal int[] Trupp = Array.Empty<int>();

    internal JsonObject Speichern()
    {
        static JsonNode? Z(DateTime? t) => t is { } x ? JsonValue.Create(x) : null;
        return new()
        {
            ["wer"] = Wer, ["art"] = (int)Art, ["seit"] = Seit, ["ja"] = new JsonArray(Versorgt, Unterwegs, Entschieden, Einsatz, Probiert, Geholfen, TruppWartet, FlugWartet, TruppDraussen, Selbst, Schwach, SpielerWeiss), ["zeiten"] = new JsonArray(Z(Gemeldet), Z(HubschrauberAb), Z(AmFussAb), Z(TruppOben), Wieder, TruppWieder, Z(Angerufen), Z(StehtBis), Z(StandAb)), ["tat"] = Tat is { } ta ? (int)ta : null, ["wagt"] = Wagt, ["traegt"] = TraegtSeit, ["zahlen"] = new JsonArray(Retter, Fluege, RetterVerletzt, BisStelle, Stelle, Wahl is { } wa ? (int)wa : -1), ["irrtum"] = Irrtum, ["tiefe"] = TiefeM, ["versorgt1"] = Versorgt1,
            ["trupp"] = new JsonArray(Trupp.Select(x => (JsonNode?)x).ToArray()), ["drin"] = new JsonArray(AuchDrin.Select(x => (JsonNode?)x).ToArray()), ["boten"] = new JsonArray(Boten.Select(x => (JsonNode?)x).ToArray()), ["kommen"] = new JsonArray(Kommen.Select(k => (JsonNode?)new JsonObject { ["da"] = k.Da, ["gefahr"] = k.Gefahr, ["wer"] = new JsonArray(k.Wer.Select(x => (JsonNode?)x).ToArray()) }).ToArray()),
        };
    }
    internal static Notlage Laden(JsonObject o)
    {
        var j = o["ja"]!.AsArray().Select(x => x!.GetValue<bool>()).ToArray(); var t = o["zeiten"]!.AsArray().Select(x => x?.GetValue<DateTime>()).ToArray(); var z = o["zahlen"]!.AsArray().Select(x => x!.GetValue<int>()).ToArray(); static int[] L(JsonNode? n) => n!.AsArray().Select(x => x!.GetValue<int>()).ToArray();
        var r = new Notlage { Wer = o["wer"]!.GetValue<int>(), Art = (Notart)o["art"]!.GetValue<int>(), Seit = o["seit"]!.GetValue<DateTime>(), Versorgt = j[0], Unterwegs = j[1], Entschieden = j[2], Einsatz = j[3], Probiert = j[4], Geholfen = j[5], TruppWartet = j[6], FlugWartet = j.Length > 7 && j[7], TruppDraussen = j.Length > 8 && j[8], Selbst = j.Length > 9 && j[9], Schwach = j.Length > 10 && j[10], SpielerWeiss = j.Length > 11 && j[11], StehtBis = t.Length > 7 ? t[7] : null, StandAb = t.Length > 8 ? t[8] : null, Tat = (Nothandlung?)o["tat"]?.GetValue<int>(), Wagt = o["wagt"]?.GetValue<int>(), TraegtSeit = o["traegt"]?.GetValue<DateTime>() ?? default, Versorgt1 = o["versorgt1"]?.GetValue<bool>(), Gemeldet = t[0], HubschrauberAb = t[1], AmFussAb = t[2], TruppOben = t[3], Wieder = t[4]!.Value, TruppWieder = t[5]!.Value, Angerufen = t.Length > 6 ? t[6] : null, Retter = z[0], Fluege = z[1], RetterVerletzt = z[2], BisStelle = z[3], Stelle = z[4], Wahl = z[5] < 0 ? null : (Nothandlung)z[5], Irrtum = o["irrtum"]!.GetValue<double>(), TiefeM = o["tiefe"]!.GetValue<double>(), Trupp = L(o["trupp"]) };
        r.Boten.AddRange(L(o["boten"])); r.AuchDrin.AddRange(L(o["drin"])); foreach (var k in o["kommen"]!.AsArray()) r.Kommen.Add((k!["da"]!.GetValue<DateTime>(), L(k["wer"]), k["gefahr"]?.GetValue<double>() ?? 0)); return r;
    }
}

/// <summary>Eine Gruppe ist überfällig, und jemand sucht sie (P178).</summary>
public sealed class Suche
{
    /// <summary>Seit wann sie als vermisst gelten.</summary>
    public required DateTime Vermisst { get; init; }
    public DateTime Naechste { get; internal set; }
    public int Runden { get; internal set; }
    public bool Gefunden { get; internal set; }
    /// <summary>Alle haben aufgegeben. Ab dann hält man sie für tot.</summary>
    public DateTime? Aufgegeben { get; internal set; }
    public bool Laeuft => !Gefunden && Aufgegeben is null;
    /// <summary>Wer sie gefunden hat, wenn es jemand vom Berg war und nicht die Rettung.</summary>
    internal int[] Finder = Array.Empty<int>();

    internal JsonObject Speichern() { var o = new JsonObject { ["seit"] = Vermisst, ["naechste"] = Naechste, ["runden"] = Runden, ["gefunden"] = Gefunden, ["finder"] = new JsonArray(Finder.Select(x => (JsonNode?)x).ToArray()) }; if (Aufgegeben is { } a) o["aus"] = a; return o; }
    internal static Suche Laden(JsonObject o) => new() { Vermisst = o["seit"]!.GetValue<DateTime>(), Naechste = o["naechste"]!.GetValue<DateTime>(), Runden = o["runden"]!.GetValue<int>(), Gefunden = o["gefunden"]!.GetValue<bool>(), Aufgegeben = o["aus"]?.GetValue<DateTime>(), Finder = o["finder"]?.AsArray().Select(x => x!.GetValue<int>()).ToArray() ?? Array.Empty<int>() };
}
