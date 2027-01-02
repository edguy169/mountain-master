using MountainMaster.Kern.Welt;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Entscheiden;

/// <summary>Wie es um eine Gruppe steht.</summary>
public enum Gruppenstand : byte
{
    Unterwegs,
    /// <summary>Wieder unten.</summary>
    Unten,
    /// <summary>Einer kommt nicht mehr weiter, die anderen können ihn nicht hinunterbringen. So endet eine Tour nur ohne <see cref="Bergtour.Rettung"/>, im Spiel also nie.</summary>
    BrauchtHilfe,
    AlleTot,
    /// <summary>In diesem Gelände geht es für sie weder vor noch zurück.</summary>
    SitztFest,
    /// <summary>Am Ende der Etappe, dort schlafen sie heute (P98).</summary>
    AmZiel,
    /// <summary>Von Rettern oder einem Hubschrauber geholt und in Sicherheit (S4.4).</summary>
    Gerettet,
    /// <summary>Gerade mit einem anderen Team unterwegs, am selben Seil oder als Helfer (S4.6). Danach geht es für sie hier weiter.</summary>
    BeiAnderen,
}

/// <summary>Leute an einem Seil und wie weit sie an der Stelle sind, an der die Gruppe gerade ist.</summary>
public sealed class Seilschaft
{
    public List<Mitglied> Leute { get; } = new();
    public Stellenlauf Lauf { get; internal set; } = new();
    /// <summary>Sie sind über diese Stelle schon hinweg und warten auf die anderen.</summary>
    public bool Drueber { get; internal set; }
    /// <summary>Fehlversuche an dieser Stelle, seit sie es so versuchen.</summary>
    public int Fehlversuche { get; internal set; }
    /// <summary>Wer an diesem Seil zuletzt vorstieg.</summary>
    internal int? Vorn;
}

/// <summary>Alles, was zusammen unterwegs ist (P170, Aufteilen). Sie kann aus mehreren Seilschaften bestehen.</summary>
public sealed class Berggruppe
{
    public int Nr { get; internal set; }
    public List<Mitglied> Leute { get; } = new();
    /// <summary>Wer führt, null in einer Gruppe ohne Chef.</summary>
    public Mitglied? Fuehrer { get; set; }
    /// <summary>Ist ein Führer von dort mit seinen Helfern dabei, wie er am Kilimandscharo seit 1991 vorgeschrieben ist? Er steht nicht in der Gruppe, aber einer von ihnen bringt Kranke hinunter (FIX-16).</summary>
    public bool Ortsfuehrer { get; set; }
    internal Kleinfrage? Klein;
    /// <summary>Wer unter Freunden deutlich vorne liegt (P182). Er hat nicht das letzte Wort, sein Wort zählt nur mehr.</summary>
    public Mitglied? Anfuehrer { get; set; }
    public Gruppenart Art { get; init; }
    /// <summary>Sind sie im Auftrag einer Expedition unterwegs?</summary>
    public bool Auftrag { get; init; }
    /// <summary>Leitet jemand, der nicht dabei ist? Nach ihm richtet sich, wer sich an Absprachen hält (P177).</summary>
    public Person? Leiter { get; internal set; }

    public required Weg Auf { get; set; }
    /// <summary>Der geplante Abstieg vom Ziel. Hört der Aufstieg mitten in der Wand auf, setzt ihn die Tour beim Losgehen selbst: Dann wird auf derselben Linie abgeseilt (P340).</summary>
    public required Weg Ab { get; set; }
    internal bool SeiltAb => ReferenceEquals(Ab, Auf.Abgeseilt());
    /// <summary>Der Weg, auf dem sie gerade sind, und die Stelle, vor der sie stehen.</summary>
    public Weg Weg { get; internal set; } = null!;
    public int Stelle { get; internal set; }
    /// <summary>Vor welchen Stellen sie auf dem Weg hinauf schlafen wollen und wie viele Nächte noch. 0 heißt, sie sind gerade aufgewacht, -1, sie haben wegen Kopfweh schon eine Nacht gewartet.</summary>
    internal SortedDictionary<int, int> Nachtplan { get; } = new();
    /// <summary>Wie oft sie wegen Kopfweh schon ein Stück hinuntergegangen sind, um tiefer zu schlafen.</summary>
    internal int Hinuntergegangen { get; set; }
    public bool Abwaerts { get; internal set; }
    /// <summary>Sind sie auf dem Hinweg umgekehrt?</summary>
    public bool Umgekehrt { get; internal set; }
    /// <summary>Eine Erkundungstour: Am Ziel schauen sie einen Tag mit dem Fernglas, bevor sie zurückgehen (P171).</summary>
    public bool SchautOben { get; init; }
    /// <summary>Waren sie am Ziel?</summary>
    public bool WarOben => ObenUm is not null;
    public DateTime? ObenUm { get; internal set; }

    public DateTime Jetzt { get; internal set; }
    public DateTime Beginn { get; init; }
    /// <summary>Wann sie wirklich losgegangen sind. Warten sie vorher auf Wetter, zählt das nicht mit, wenn man sie vermisst (RETTUNG Punkt 7).</summary>
    public DateTime? LosUm { get; internal set; }
    /// <summary>Ab da zählt alles, was mit der Dauer der Tour zu tun hat.</summary>
    public DateTime LosAb => LosUm ?? Beginn;
    /// <summary>Haben sie jemandem gesagt, wohin sie gehen (RETTUNG Punkt 1)? Der Spieler entscheidet das vor dem Losgehen. Bleibt es leer, entscheiden sie nach ihrer Art.</summary>
    public bool? Bescheid { get; set; }
    /// <summary>Eine Etappe von Lager zu Lager: Oben ist Schluss, sie gehen nicht gleich wieder hinunter.</summary>
    public bool NurHin { get; init; }
    /// <summary>Eine Etappe hinunter: Sie beginnt oben, und <see cref="Ab"/> ist der ganze Weg.</summary>
    public bool NurHinunter { get; init; }
    /// <summary>So viele Stunden Arbeit passen am Ziel der Etappe noch in den Tag, 0 wenn keine (SPIELTEST-2, Punkt 34).</summary>
    public double MehrStunden { get; set; }
    /// <summary>Sie haben oben weitergearbeitet.</summary>
    /// <summary>Am Ziel der Etappe steht schon ein Lager, dort kann man über Nacht bleiben.</summary>
    public bool KannBleiben { get; set; }
    public bool BleibtOben { get; internal set; }
    public bool Mehrarbeit { get; internal set; }
    /// <summary>Eine Etappe mit Arbeit, nach der es zurückgeht. Ihr Ziel ist kein Gipfel.</summary>
    public bool Werktag => Art == Gruppenart.Expedition && !Gipfeltag && !NurHin && !NurHinunter;
    /// <summary>Haben sie ein Zelt dabei?</summary>
    public bool Zelt { get => ZeltDabei; init => ZeltDabei = value; }
    internal bool ZeltDabei;
    /// <summary>Sie packen noch, und so viel wiegt ein Zelt für jeden (EICHEN-O Punkt 4). null, wenn schon feststeht, was dabei ist, wie beim Spieler.</summary>
    internal double? PacktNochZelt;
    /// <summary>Wollen sie die Route frei klettern (P126)? Dann sind Haken zum Hochziehen nur eine Notlösung.</summary>
    /// <remarks>Wer sich einmal hochzieht, für den ist frei für den Rest der Tour vorbei, eine zweite Frage gibt es nicht (P126).</remarks>
    public bool Frei { get => _frei && !Hochgezogen; init => _frei = value; }
    private readonly bool _frei; private bool _hochgezogen;
    /// <summary>Haben sie sich einmal hochgezogen oder gependelt, ist frei vorbei, und jeder darf wieder an die Haken (EICHEN-H).</summary>
    internal bool Hochgezogen { get => _hochgezogen; set { _hochgezogen = value; if (value) foreach (var l in Leute) l.Geher.NurFrei = false; } }
    /// <summary>War hier noch nie jemand?</summary>
    public bool Neuland { get; init; }
    /// <summary>Ziehen sie ihre Säcke nach?</summary>
    public bool Nachziehen { get; set; }
    /// <summary>Wann sie spätestens umkehren wollen, null wenn nichts ausgemacht ist.</summary>
    public DateTime? Umkehrzeit { get; internal set; }

    /// <summary>So gehen sie gerade.</summary>
    public Technik Technik { get; internal set; }
    /// <summary>Es geht gegen die Uhr (Codingplan S7.4): Hinauf gehen sie von sich aus schnell und rasten nur, wenn es sein muss.</summary>
    public bool AufZeit { get; internal set; }
    public List<Seilschaft> Seile { get; } = new();
    public Gruppenstand Stand { get; internal set; }

    // Was sie zuletzt wussten. Ändert sich etwas davon, wird neu entschieden
    internal bool NeuEntscheiden = true;
    internal Lagenart Anlass = Lagenart.NeueStelle;
    internal Bergwetter LetztesWetter;
    internal int LetzterKoerper;
    internal int GefragtAn = -1;                 // Stelle, vor der sie wegen ihrer Schwere schon geredet haben
    internal DateTime DunkelGefragt;
    internal DateOnly TagFertig;                 // dieser Tag ist abgerechnet
    internal int Warten;                         // so oft hintereinander gewartet
    internal bool UmkehrGefragt;
    /// <summary>Das Beben, nach dem sie noch nicht beschlossen haben, wie es weitergeht (LAWINEN L6).</summary>
    public Beben? Beben { get; internal set; }
    /// <summary>Wer vor diesem Stück wegen eines Lawinenhangs lieber gewartet hätte oder umgekehrt wäre (LAWINEN L5 Punkt 8).</summary>
    public int[] Gewarnt { get; internal set; } = Array.Empty<int>();
    /// <summary>Wievielmal so lang wie das reine Klettern sie beim Losgehen bis oben gerechnet haben, mit Rasten und Nächten. 0 heißt, es gibt keinen Plan.</summary>
    internal double PlanMal; internal bool ZuLangsam, WetterGewarnt;
    internal bool KollapsGefragt;               // ist er schon gefragt worden, bevor sie acht Stunden liegen bleiben (FIX-13, Fund 23)
    internal int Zusammengebrochen;              // so oft hintereinander ging gar nichts mehr
    internal int OhneFortschritt;                // Entscheidungen, seit es das letzte Mal weiterging
    /// <summary>Wer Hilfe braucht, wenn die Gruppe nicht mehr weiterkommt.</summary>
    public int? Hilflos { get; internal set; }
    internal DateTime Gut;                       // so rechnen sie, wenn sie mit gutem Wetter planen
    internal readonly Dictionary<(Weg, int), bool> Schlafplatz = new();
    /// <summary>Plätze auf Wegen, die sie nur einmal überlegt und nicht genommen haben, vergessen sie. Sonst weiß die Gruppe nach dem Laden etwas anderes als ohne Laden.</summary>
    /// <summary>Was eine Nacht vor einer Stelle jedem bringt, nur für die laufende Beratung.</summary>
    internal readonly Dictionary<(Weg, int), double[]> NachtAn = new();
    internal void VergissPlaetze() { NachtAn.Clear(); foreach (var x in Schlafplatz.Keys.Where(x => !ReferenceEquals(x.Item1, Auf) && !ReferenceEquals(x.Item1, Ab) && !ReferenceEquals(x.Item1, _planZurueck?.Weg)).ToArray()) Schlafplatz.Remove(x); }
    internal (Weg, int) GewartetAn;              // vor dieser Stelle standen sie schon Schlange
    internal bool Kletterten, Gebaut;
    /// <summary>Haken, die sie bisher stecken ließen.</summary>
    public double Haken { get; internal set; }
    internal double[] NachtBringt = Array.Empty<double>(); internal int NachtFuer = -1; internal Weg? NachtWeg;
    internal Streckenplan? PlanAuf, PlanAb;
    /// <summary>Den Rückweg planen ferne Gruppen erst, wenn es darauf ankommt (WM-E).</summary>
    internal Streckenplan? PlanZurueck { get { if (_planZurueck is null && ZurueckSpaeter is { } s) { ZurueckSpaeter = null; _planZurueck = s(); } return _planZurueck; } set { _planZurueck = value; ZurueckSpaeter = null; } }
    private Streckenplan? _planZurueck; internal Func<Streckenplan>? ZurueckSpaeter;

    /// <summary>Ist das der Gipfelgang einer Expedition? Dann nehmen die ihre Flasche, die es so geplant haben.</summary>
    public bool Gipfeltag { get; init; }
    /// <summary>Sie sind nicht mehr auf der Linie. Ob sie es schon gemerkt haben, steht daneben (P170, Den Weg wiederfinden).</summary>
    internal bool Verirrt, VerirrtGemerkt, HalbeRationen; internal DateTime? VerirrtSeit;          // nur zum Erzählen, wie viel Zeit es gekostet hat
    /// <summary>Sind die Nächte geplant? Entscheidet der Spieler selbst, erst wenn er sie seiner Figur überlässt (FIX-13, Fund 10). Über die Gründe aus <see cref="Bergtour"/>.Aus wird er einmal gefragt (Fund 38).</summary>
    internal bool NaechteGeplant, AusGefragt;
    /// <summary>Beim Speichern war eine Frage offen. Nach dem Laden kommt genau sie wieder, ohne dass vorher noch einmal gewürfelt wird.</summary>
    internal bool FrageOffen, NotfrageOffen;
    /// <summary>Wissen sie, dass sie sich verirrt haben?</summary>
    public bool WeissVerirrt => Verirrt && VerirrtGemerkt;

    // ---- Notfall (S4.4), geführt wird das in kern/Notfall ----
    /// <summary>Haben sie ein Handgerät dabei (P13)? Hören kann sie nur, wer auch eines oder eine Station hat.</summary>
    public bool Funk { get; set; }
    /// <summary>Sie haben ein Radio für den Wetterbericht dabei, weil der Spieler es so wollte (P176).</summary>
    public bool Radio { get; set; }
    /// <summary>Einheiten Medizin, die sie dabeihaben (P326).</summary>
    public int Medizin { get; set; }
    /// <summary>Der Notfall, in dem sie gerade stecken, null wenn alles gut ist.</summary>
    public Kern.Notfall.Notlage? Not { get; internal set; }
    /// <summary>Sie sind auf dem Weg zu jemandem in Not oder überlegen es gerade (RETTUNG Punkt 4).</summary>
    public Hilfsgang? Hilfsgang { get; internal set; }
    /// <summary>Sie werden vermisst, und niemand weiß, wo sie sind, bis jemand sie findet.</summary>
    internal bool Versteckt;
    /// <summary>Sie sind bei denen, denen sie helfen, und gehören gleich zu ihnen.</summary>
    public bool Dort { get; internal set; }
    /// <summary>Einem von ihnen ist gerade etwas passiert, und noch hat keiner etwas getan (RETTUNG Punkt 5).</summary>
    public Unglueck? Unglueck { get; internal set; }
    /// <summary>Sind sie überfällig, steht hier, wer sie sucht und wie weit das ist.</summary>
    public Kern.Notfall.Suche? Suche { get; internal set; }
    /// <summary>Wo und wann sie jemand außerhalb der Gruppe zuletzt gesehen oder gehört hat.</summary>
    internal (int Gruppen, DateTime Ab) VermisstStand;           // nur auf fernen Touren gemerkt
    /// <summary>Wie schlimm es beim letzten Mal um sie stand, soweit es jemand sah oder hörte: die schwerste Verletzung (1 bis 4) und ob einer ein Ödem hatte (RED5, Fund 61).</summary>
    internal int GesehenVerletzt; internal bool GesehenOedem;
    /// <summary>Der Spieler hat um Hilfe gerufen und kommt jetzt doch wieder auf die Beine. Ob er weitergeht oder wartet, entscheidet er selbst (FIX-14, Punkt 21).</summary>
    internal bool NachRuf;
    /// <summary>Wer gerade in Panik losgerannt ist, sonst 0 (P129).</summary>
    internal int Rennt;
    /// <summary>Hat man schon gelesen, dass er rennt? Erst wenn er es wirklich tut, steht es da.</summary>
    internal bool RenntSchon;
    /// <summary>Was die letzte Panik ausgelöst hat, und um wen es ging.</summary>
    internal Erlebnis PanikWarum; internal int? PanikUm;
    internal int GesehenFeld = -1; internal DateTime GesehenUm; internal int ToteBesprochen; internal readonly List<int> Geborgen = new();
    /// <summary>Für sie wurde schon einmal gerufen, ohne dass jemand kommen musste (WM-FUNDE V F3).</summary>
    internal readonly List<int> UmsonstGerufen = new();

    /// <summary>Gehen sie anders als angesagt, etwa außen herum, stehen hier die Felder des angesagten Wegs, denn dort sucht man sie (P179). Sonst null.</summary>
    internal int[]? Angesagt;
    internal IEnumerable<int> Linie => Auf.Stellen.Concat(ReferenceEquals(Ab, Auf) ? Enumerable.Empty<Stelle>() : Ab.Stellen).SelectMany(s => s.Glieder).Select(x => x.Feld);

    // ---- Fürs Erzählen (S4.4b) ----
    /// <summary>Siehe <see cref="Bergtour.Gedacht"/>.</summary>
    internal int[]? Gedacht; internal int GedachtAn = -1, SackgasseAn = -1; internal bool KeinZurueck, SpurWeg; internal int KleineTag, KleineZahl;          // so viele kleine Lawinen haben sie an diesem Tag schon bemerkt (LAWINEN L4)
    /// <summary>Wieder am Ausgangspunkt, dann steht hier dessen Feld, sonst -1.</summary>
    internal int Daheim = -1;
    /// <summary>Hier steht ihre Schneehöhle, und hier hat es mit einer nicht geklappt, sonst -1.</summary>
    internal int Hoehle = -1, HoehleMisslang = -1;
    /// <summary>Sie kommen zurück, nachdem man die Suche aufgegeben hatte, und zwar in diesem Augenblick.</summary>
    internal DateTime? GlaubtenSeit;

    /// <summary>Hat das Wissen von jemandem zugenommen, muss neu geschätzt werden.</summary>
    internal bool KartenNeu;

    public IEnumerable<Mitglied> Lebende => Leute.Where(l => l.Lebt);
    public Stelle Naechste => Weg.Stellen[Math.Min(Stelle, Weg.Stellen.Count - 1)];
    public int Feld => Daheim >= 0 ? Daheim : Stelle < Weg.Stellen.Count ? Weg.Stellen[Stelle].FeldVon : Weg.Stellen[^1].FeldBis;
    /// <summary>So viele Stunden rechnen sie für hinauf und denselben Weg zurück, bei gutem Wetter.</summary>
    public double GeplanteStunden => (PlanAuf?.Stunden ?? 0) + (PlanZurueck?.Stunden ?? 0);
    public Streckenplan Plan => !Abwaerts ? PlanAuf! : Umgekehrt ? PlanZurueck! : PlanAb!;
    /// <summary>Anteil der geplanten Zeit bis zum Ziel, der schon hinter ihnen liegt.</summary>
    public double Geschafft => Abwaerts ? 1 : PlanAuf is null || PlanAuf.Stunden <= 0 ? 0 : 1 - PlanAuf.StundenAb[Stelle] / PlanAuf.Stunden;
}

/// <summary>Wie der Spieler die Tour spielen will (P36).</summary>
public enum Spielweise : byte
{
    /// <summary>Er trifft alle Entscheidungen.</summary>
    Selbst,
    /// <summary>Der Kletterer macht allein und hält an, sobald er sich nicht mehr wohlfühlt.</summary>
    BeiGefahr,
    Ueberspringen,
}

/// <summary>Was der Spieler entscheiden soll, mit der Einschätzung seines Kletterers. Er sagt ihm dasselbe, wonach auch alle anderen gehen.</summary>
/// <param name="Gefahr">Je Möglichkeit, wie gefährlich sie seinem Kletterer vorkommt.</param>
/// <param name="Grenze">So viel nimmt sein Kletterer für dieses Ziel in Kauf.</param>
/// <param name="Rat">Was sein Kletterer von sich aus täte.</param>
/// <param name="Wuensche">Was die anderen wollen, je Person ihrer Reihe nach.</param>
public sealed record Spielerfrage(Berggruppe Gruppe, Lagenart Lage, Mitglied Wer, IReadOnlyList<Moeglichkeit> Moeglich, IReadOnlyList<double> Gefahr, double Grenze, Wunsch Rat, IReadOnlyList<(Mitglied Wer, Wunsch Will)> Wuensche);

/// <summary>Eine kleine Frage mitten im Tun, die noch offen ist: das Seil klemmt (Seil) oder Schneehöhle graben (FIX-15, F14 und F15). Rat ist, was sie von selbst täten.</summary>
internal sealed record Kleinfrage(bool Seil, int Helfer, int Rat, double Stunden);

/// <summary>Eine Beratung am Berg: wer dabei war, was jeder für möglich hielt und was herauskam.</summary>
public sealed record Beratung(Berggruppe Gruppe, Lagenart Lage, IReadOnlyList<Person> Leute, IReadOnlyList<IReadOnlyList<Moeglichkeit>> Moeglich, IReadOnlyList<double> Grenzen, Beschluss Beschluss);
