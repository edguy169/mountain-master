namespace MountainMaster.Kern.Karriere;

public enum Genehmigungsstand : byte
{
    /// <summary>Hier braucht man keine.</summary>
    Unnoetig,
    /// <summary>Man braucht eine und kann sie beantragen.</summary>
    Noetig,
    /// <summary>Das Land ist in dieser Zeit zu.</summary>
    Gesperrt,
    /// <summary>Man braucht eine, aber den Platz hat zu dieser Zeit schon ein anderes Team (P288).</summary>
    Vergeben,
}

/// <summary>Was mit einer erteilten Genehmigung passiert, wenn die Fahrt an einem anderen Tag losgeht (P247).</summary>
/// <param name="Geht">Sie lässt sich umbuchen. Sonst verfällt sie, und er muss neu beantragen.</param>
/// <param name="Kosten">M für das Umbuchen, oder die Gebühr, die weg ist.</param>
public sealed record Umbuchung(bool Geht, int Kosten);
/// <summary>Was es braucht, die Genehmigung vor Ort auf einen anderen Berg umschreiben zu lassen (P185).</summary>
public sealed record Umschreibung(bool Geht, int Tage, int Aufpreis);
/// <summary>Wie jemand gleich an den Nachbarberg darf (P185, P281).</summary>
public enum Weiterweg : byte { Nein, Frei, Umschreiben, Heimlich }

/// <param name="VorlaufMonate">So früh muss der Antrag da sein (P12, P185).</param>
/// <param name="Preis">M für die ganze Gruppe.</param>
public sealed record Genehmigungsauskunft(Genehmigungsstand Stand, int VorlaufMonate = 0, int Preis = 0, string Land = "", int Wochen = 0);

/// <summary>Die sechs Arten einer Expedition aus der Planung (P243).</summary>
public enum Expeditionsart : byte { Allein, AlleinOhneSeil, Alpinstil, Selbststaendig, Unterstuetzt, Belagerung }

/// <summary>Wie eine Expedition aufgestellt ist (P243).</summary>
/// <param name="Kletterer">So viele will der Leiter dabeihaben, bei einer Belagerung mit Reserve.</param>
/// <param name="Gebraucht">So viele braucht er mindestens, damit es nicht viel länger dauert.</param>
/// <param name="Posten">Leute, die zusätzlich ins Basislager kommen und nicht klettern.</param>
/// <param name="Hochtraeger">Einfache, solide, sehr gute und Spitzenleute.</param>
public sealed record Aufstellung(Expeditionsart Art, int Kletterer, int Gebraucht, int Posten, IReadOnlyList<int> Hochtraeger, int Flaschen)
{
    public int HochtraegerZahl => Hochtraeger.Sum();
    /// <summary>Was der Leiter für den Weg und das Wetter bestellt hat, null wie vorgeschlagen (P80, P171, P349).</summary>
    public int? Tiere { get; init; }
    public int? Ruhetage { get; init; }
    public Welt.Wetterquelle? Wetter { get; init; }
}

/// <summary>Der Plan für den Anmarsch, den der Leiter zuhause macht (P171, P349).</summary>
/// <param name="Vorgeschlagen">So viele Ruhetage plant er nach seinem Charakter.</param>
/// <param name="Hoechstens">Mehr Tiere haben nichts zu tragen.</param>
/// <param name="AmTag">Was Träger und Tiere am Tag kosten, in M.</param>
public sealed record Anmarschplan(double Gehtage, int Ruhetage, int Vorgeschlagen, Leiten.Tragtier Tier, int Tiere, int Hoechstens, int Traeger, double AmTag);

/// <summary>Was jemand auf einer Expedition macht (P234, P243).</summary>
public enum Aufgabe : byte { Klettern, Stellvertreter, Arzt, Funk, Beobachter, Kamera, Gast }
/// <summary>Wie hoch er darf. Offen heißt, der Leiter entscheidet am Berg (P234).</summary>
public enum Hoehengrenze : byte { Offen, NurBasislager, Gipfelteam }

/// <summary>Was vor der Abreise ausgemacht ist (P234).</summary>
/// <param name="Betrag">Beim Pro, was er bekommt, beim Gast, was er höchstens über seine Selbstkosten zahlt.</param>
/// <param name="EigenesTeam">Er ist mit eigenem Ziel dabei und hilft nur mit Geld oder Seilen (P235).</param>
public sealed record Absprache(Beitragsart Geld, int Betrag = 0, Aufgabe Aufgabe = Aufgabe.Klettern, Hoehengrenze Hoehe = Hoehengrenze.Offen, bool EigenesTeam = false);

/// <summary>Was bis wann erledigt sein muss (P92).</summary>
public enum Fristart : byte { Genehmigung, Leute, Material, Geld, Abreise, Anmarsch }
/// <param name="Erledigt">Ist es geschafft, oder fehlt noch etwas?</param>
public sealed record Frist(Fristart Art, DateOnly Bis, bool Erledigt);

/// <summary>Material, das jemand irgendwo liegen hat (P245).</summary>
/// <param name="Bei">Der Berg, in dessen Startort es liegt.</param>
/// <param name="ImMonat">Miete in M.</param>
public sealed record Lagergut(string Bei, double Kg, double ImMonat, DateOnly BezahltBis)
{
    /// <summary>Einzelne eigene Teile, die dort liegen, Kennungen der Modelle (Merkliste 58).</summary>
    public IReadOnlyList<string> Teile { get; init; } = Array.Empty<string>();
}
/// <summary>Was es kostet, Eingelagertes ein Jahr länger liegen zu lassen oder heimzuschicken, in M.</summary>
public sealed record Lagerpreis(int EinJahr, int Heim);
/// <summary>Zelte, Seile und Kocher einer Expedition in kg: was sie braucht, was dort liegt und was zuhause steht.</summary>
public sealed record Materialstand(double Braucht, double Dort, double Daheim) { public double Fehlt => Math.Max(0, Braucht - Dort - Daheim); }
/// <summary>Wie viele Teams zur selben Zeit dürfen.</summary>
public enum Platzregel : byte { Frei, EinTeamJeSaison, EinTeamJeGruppe, EinTeamZugleich, Abstand }
/// <summary>Eine Zeit, für die man an einem Berg eine Genehmigung bekommen könnte (Anfrage 109).</summary>
/// <param name="Saison">fruehjahr, sommer, herbst oder winter.</param>
/// <param name="AntragBis">Der letzte Tag für den Antrag.</param>
/// <param name="WerHat">Der Leiter, der den Platz schon hat, sonst 0.</param>
public sealed record Genehmigungszeit(string Saison, int Jahr, DateOnly Ab, Genehmigungsstand Stand, DateOnly AntragBis, bool ZuSpaet, int WerHat, int SeineFahrt);
/// <summary>Was es bedeutet, ohne Genehmigung zu gehen (P281 bis P284).</summary>
/// <param name="Prozent">So wahrscheinlich wird man erwischt.</param>
/// <param name="AmtProzent">Erzählt man danach davon, greift so oft das Amt durch.</param>
/// <param name="Nicht">Wer aus dem Team da nicht mitmacht.</param>
/// <param name="FuerVerein">Im Auftrag eines Vereins macht es niemand.</param>
public sealed record Heimlichauskunft(int Prozent, int Strafe, int SperreJahre, int AmtProzent, IReadOnlyList<int> Nicht, bool FuerVerein);
/// <param name="Offen">Was er noch zahlen muss, bevor er wieder darf.</param>
public sealed record Landsperre(string Land, DateOnly Bis, int Offen);
/// <summary>Was ein Verein von seinem Leiter hält (P275).</summary>
public enum Vereinsmeinung : byte { NochNichts, Zufrieden, Unzufrieden, WillNeuen }

/// <summary>Ein Platz auf fremder Genehmigung, der zugesagt ist. Grund wie bei <see cref="IExpeditionen.MitlaufHindernis"/>, leer, wenn alles passt.</summary>
public sealed record Zusageauskunft(int Dach, int Leiter, DateOnly Ab, int Anteil, string Grund);

/// <summary>Anschluss von Thema 5, Expeditionen (WM4.1 bis WM4.4): Einladungen, große Teams, Genehmigungen, Vereine, Staaten, Firmen und Hochträger.</summary>
public interface IExpeditionen
{
    // ---- Fragen ----
    /// <summary>Braucht man für dieses Ziel an diesem Tag eine Genehmigung, und bekäme man sie (P185)?</summary>
    Genehmigungsauskunft Genehmigung(string ziel, DateOnly tag, int leute);
    /// <summary>Dasselbe für einen bestimmten Leiter: Es zählt, woher er kommt, ob er dort gesperrt ist und ob der Platz noch frei ist.</summary>
    Genehmigungsauskunft Genehmigung(int wer, string ziel, DateOnly tag, int leute, int hochtraeger = 0) => Genehmigung(ziel, tag, leute);
    /// <summary>Ginge er dorthin auch ohne Genehmigung (P281)?</summary>
    bool WuerdeHeimlich(int wer, string ziel, DateOnly tag) => false;
    /// <summary>War oder ist das eine Tour ohne Genehmigung, von der noch keiner weiß?</summary>
    bool IstHeimlich(int fahrtNr) => false;
    /// <summary>Wer auf dieser Tour dabei war, solange sie geheim ist, auch wenn sie schon vorbei ist. Sonst nichts.</summary>
    IReadOnlyCollection<int>? WarHeimlichDabei(int fahrtNr) => null;
    /// <summary>Wie er von dieser Fahrt aus gleich an diesen Berg darf.</summary>
    Weiterweg VonHierAus(int fahrtNr, int wer, string ziel, DateOnly ab) => Weiterweg.Frei;
    /// <summary>Lässt sich die Genehmigung vor Ort umschreiben, wie lange dauert es und was kostet es mehr (P185)?</summary>
    Umschreibung Umschreiben(int fahrtNr, string ziel) => new(false, 0, 0);
    /// <summary>Weiß die Welt von dieser Tour noch nichts, weil sie ohne Genehmigung war und keiner davon erzählt (P283)?</summary>
    bool Schweigt(int fahrtNr) => false;
    /// <summary>Hat diese Fahrt ihre Genehmigung oder braucht sie keine?</summary>
    bool DarfLos(int fahrtNr);
    /// <summary>Der Alpenverein oder der Kader, zu dem er gehört, leer ohne (P275, P279).</summary>
    string Verein(int wer);
    /// <summary>Leitet er gerade eine Expedition oder bereitet er eine vor?</summary>
    bool Organisiert(int wer);
    /// <summary>Material, das jemand an diesem Ziel zurückgelassen hat, in kg (P241).</summary>
    double Eingelagert(int wer, string ziel);

    /// <summary>
    /// Wie dieser Leiter dorthin ginge (P243): die Art, die er mag und für möglich hält, die er organisieren und in drei Jahren bezahlen kann. Nichts, wenn keine passt.
    /// </summary>
    /// <param name="jeKopf">So viel M bringt jeder höchstens auf, ohne Reise und eigene Ausrüstung.</param>
    Aufstellung? WieGehtEr(int leiter, string ziel, DateOnly ab, int tage, double jeKopf) => null;
    /// <summary>Diese Art in ihrer üblichen Größe an diesem Berg, für ein Team mit so vielen Kletterern, 0 für so viele wie nötig.</summary>
    Aufstellung? Stelle(Expeditionsart art, int leiter, string ziel, DateOnly ab, int kletterer = 0) => null;
    /// <summary>Wie eine geplante oder laufende Expedition aufgestellt ist.</summary>
    Aufstellung? Von(int fahrtNr) => null;
    /// <summary>Was mit ihm ausgemacht ist (P234), nichts, wenn er nicht dabei ist.</summary>
    Absprache? Abgemacht(int fahrtNr, int wer) => null;
    /// <summary>Wer im Basislager einen Posten hat und nicht mitklettert (P243).</summary>
    IReadOnlyList<(int Wer, Aufgabe Posten)> ImBasislager(int fahrtNr) => Array.Empty<(int, Aufgabe)>();
    /// <summary>Welchen freien Posten im Basislager er dort haben könnte, ohne zu klettern, nichts, wenn keiner zu ihm passt.</summary>
    Aufgabe? PostenFuer(int fahrtNr, int wer) => null;
    /// <summary>
    /// Er hat Nein gesagt. Bekäme ihn der Leiter mit einem besseren Angebot (P233, P234)? Umsonst mit, wenn er ihn unbedingt will, oder gegen Lohn, wenn es ohne ihn nicht geht.
    /// </summary>
    Absprache? BesseresAngebot(int leiter, int wer, string ziel, string route, DateOnly ab, DateOnly bis, Neingrund nein, bool gehtNichtOhne) => null;
    /// <summary>Die Liste zum Vorbereiten (P92), das Nächste zuerst.</summary>
    /// <summary>Wie man geht, solange niemand etwas anderes gesagt hat. Damit rechnet schon der Plan, bevor es die Fahrt gibt.</summary>
    Aufstellung? Ueblich(int leute) => null;
    /// <summary>Der Antrag ist gestellt, die Antwort kommt am Ende des Monats.</summary>
    bool AntragLaeuft(int fahrtNr) => false;
    /// <summary>Bis wann der Antrag für diese Fahrt gestellt sein soll. Eine Zahl für alle Seiten. Nichts, wenn sie keine Genehmigung braucht.</summary>
    DateOnly? AntragBis(int fahrtNr) => null;
    IReadOnlyList<Frist> Fristen(int fahrtNr) => Array.Empty<Frist>();
    /// <summary>Was er wo liegen hat (P245).</summary>
    IReadOnlyList<Lagergut> Eingelagertes(int wer) => Array.Empty<Lagergut>();
    /// <summary>Welcher Teil des Materials für diese Expedition schon da ist, 0 bis 1, und was es kostet, ihn dorthin zu bringen (P245).</summary>
    (double Anteil, int Fracht) MaterialDa(int leiter, string ziel, Aufstellung plan) => (0, 0);

    /// <summary>Wer diese Expedition auf die Beine gestellt hat, wenn es nicht der ist, der am Berg führt (P147). Sonst 0.</summary>
    int Organisator(int fahrtNr) => 0;
    /// <summary>Welcher Verein oder Staat diese Expedition macht, leer ohne.</summary>
    string GeberVon(int fahrtNr) => "";
    /// <summary>Wem diese Fahrt gehört. Daran hängt, was nach dem ersten Gipfel geschieht (EICHEN-N).</summary>
    /// <summary>Der letzte Tag, an dem die Genehmigung dieser Fahrt gilt, null, wenn sie kein Ende hat.</summary>
    DateOnly? GiltBis(int fahrtNr) => null;
    Leiten.Traegerschaft GehoertWem(int fahrtNr) => Firmenfahrt(fahrtNr) ? Leiten.Traegerschaft.Firma : GeberVon(fahrtNr).Length > 0 ? Leiten.Traegerschaft.Auftraggeber : Leiten.Traegerschaft.Freunde;
    /// <summary>Nähme dieses Team Flaschen (P59, P195)?</summary>
    bool NimmtFlaschen(int leiter, IReadOnlyCollection<int> leute, string ziel) => false;
    /// <summary>Wer von ihnen ohne Flasche zum Gipfel geht. Jeder entscheidet für sich, der Leiter redet mit (EICHEN-P).</summary>
    /// <param name="spieler">Was der Spieler gewählt hat: will er ohne? Ohne Angabe entscheidet seine Figur wie jede andere.</param>
    /// <param name="muessen">Wem der Spieler als Leiter gesagt hat, dass er eine nehmen soll.</param>
    IReadOnlyList<int> WerOhneGeht(int leiter, IReadOnlyCollection<int> leute, string ziel, bool? spieler = null, IReadOnlyCollection<int>? muessen = null) => leute.ToArray();
    /// <summary>Was der Leiter dem sagt, der ohne gehen will.</summary>
    Leiten.Flaschenwort ZuFlasche(int leiter, int wer, string ziel) => Leiten.Flaschenwort.Laesst;
    /// <summary>Wem ein Platz im Gipfelteam versprochen ist (P234).</summary>
    IReadOnlySet<int> MitGipfelplatz(Fahrt f) => f.Leute.Where(w => Abgemacht(f.Nr, w)?.Hoehe == Hoehengrenze.Gipfelteam).ToHashSet();
    /// <summary>Die Bilanz eines Leiters aus seinen letzten drei Touren (P275), 0 ohne.</summary>
    int Bilanz(int wer) => 0;
    /// <summary>Welchen Teil Förderer, Firmen und Verlage einem Leiter mit dieser Bilanz noch geben: alles, die Hälfte oder nichts (P278).</summary>
    double Zutrauen(int wer) => 1;
    /// <summary>Ist er in Halbrente, der Typ dafür und führt gut genug, um ein großer Leiter zu werden (P278)?</summary>
    bool WirdGrosserLeiter(int wer) => false;
    /// <summary>Alle Vereine und Staaten, was sie vorhaben und wer sie leitet (P147, P250).</summary>
    IReadOnlyList<Vereinslage> Vereine => Array.Empty<Vereinslage>();
    /// <summary>Leitet er einen Verein, den er abgeben kann? Beim Staat entscheidet der Staat.</summary>
    bool KannAmtAbgeben(int wer) => false;
    /// <summary>Bitte: Er gibt die Leitung seines Vereins ab. Der Verein sucht in einem Monat jemand anderen und fragt ihn dabei nicht noch einmal.</summary>
    bool GibAmtAb(int wer) => false;
    /// <summary>Lässt ihn sein Land hinaus, wenn ihn dieser Mensch einlädt oder er selbst fahren will (P83)? Nur bis 1989 und nur im Ostblock kann das Nein sein.</summary>
    bool PassKlappt(int wer, int fragt, string ziel, DateOnly von) => true;
    /// <summary>Führt er auf dieser Fahrt ein Team für eine Firma (P166)? Die rechnet das Spiel im Hintergrund.</summary>
    bool Firmenfahrt(int fahrtNr) => false;
    /// <summary>Ohne guten Grund hat es Folgen, einer Firma doch noch abzusagen.</summary>
    bool FirmaAbsagenKostet(int wer) => false;
    /// <summary>Ein Verein oder der Staat schickt diese Gruppe nur zum Erkunden hin.</summary>
    bool IstErkundung(int fahrtNr) => false;
    /// <summary>Rechnet das Spiel diese Firmenfahrt von selbst? Führt der Spieler und gibt es die Karte, kann er sie selbst spielen (Anfrage 85).</summary>
    bool FirmaVonSelbst(Fahrt f) => Firmenfahrt(f.Nr);
    /// <summary>Nur vom Thema Zeit bei der Ankunft: Gibt ja, wenn es eine Firmenfahrt ist, dann rechnet Thema 5 sie zu Ende.</summary>
    bool RechneFirma(Fahrt f) => false;
    /// <summary>Von welchem Land aus sie an den Berg gehen, so wie es in der Genehmigung steht. Von dort kommen auch ihre Hochträger (P165).</summary>
    string SeiteVon(Fahrt f) => "";
    /// <summary>Nur vom Thema Zeit, wenn der Spieler vom Berg kommt und bevor die Hochträger entlassen werden: Vielleicht fällt dem Leiter einer auf (P18).</summary>
    void HochtraegerAmBerg(Fahrt f, IReadOnlyList<Kletterer> traeger) { }
    /// <summary>Hat dort gerade die Erde stark gebebt, sodass niemand Neues hinfährt?</summary>
    bool BebenSperre(string ziel, DateOnly tag) => false;
    /// <summary>Wie viel länger der Anmarsch nach einem starken Beben dauert, sonst 1.</summary>
    double AnmarschMal(string ziel, DateOnly tag) => 1;
    /// <summary>Wie oft ein Hubschrauber dort gegenüber sonst frei ist, sonst 1. Nach einem starken Beben wird in den Tälern gerettet.</summary>
    double HubschrauberMal(string ziel, DateOnly tag) => 1;
    /// <summary>Nur vom Thema Zeit bei der Ankunft: der Tag, an dem dieses Team wegen eines Bebens abbricht.</summary>
    DateOnly? Bebenschluss(Fahrt f) => null;
    /// <summary>Nur vom Thema Zeit: Heute bricht es deswegen ab.</summary>
    void BebenBeendet(Fahrt f) { }
    /// <summary>Setzt der Staat seine großen Touren an (P83, P187)?</summary>
    /// <summary>Gibt es dort gutes Material, Medizin und Sauerstoff zu kaufen? Essen gibt es überall.</summary>
    bool MaterialVorOrt(string ziel) => false;
    /// <summary>Wie die Gruppe dieser Expedition zum Basislager geht, null ohne Anmarsch.</summary>
    /// <summary>Das Gepäck fliegen oder tragen lassen (P158). null, wo das nicht geht.</summary>
    Materialflug? Materialflug(int fahrtNr) => null;
    Anmarschplan? Anmarsch(int fahrtNr) => null;
    /// <summary>Der Leiter plant Ruhetage oder Tragtiere anders. Mit mehr Ruhetagen sind alle länger weg. Gibt nein, wenn jemand so lange nicht kann.</summary>
    bool SetzeAnmarsch(int fahrtNr, int? ruhetage = null, int? tiere = null) => false;
    /// <summary>Woher diese Expedition weiß, wie das Wetter wird, und was das am Tag kostet (P80).</summary>
    Welt.Wetterquelle Wetterquelle(int fahrtNr) => Welt.Wetterquelle.NurHimmel;
    void SetzeWetterquelle(int fahrtNr, Welt.Wetterquelle quelle) { }
    /// <summary>Was ein Leiter dafür nimmt, wenn er nichts anderes sagt.</summary>
    Welt.Wetterquelle Wettervorschlag(int leiter, int leute, Expeditionsart art) => Welt.Wetterquelle.NurHimmel;
    double Wetterkosten(Welt.Wetterquelle quelle, int jahr) => 0;
    bool StaatPlant(int wer) => false;
    /// <summary>Alle Themen sind geladen. Offene Fragen bekommen den Stand von heute.</summary>
    void NachDemLaden() { }
    /// <summary>Warum er diese Fahrt nicht selbst planen darf, null, wenn er darf. Im Staatskader setzt der Staat alles an, was kein Hausberg ist (P83, P187). Mitkommen, wenn man eingeladen ist, geht trotzdem.</summary>
    TextRef? DarfSelbstPlanen(int wer, string ziel) => null;

    // Nur für die Seiten
    /// <summary>Der Ort, an dem der Anmarsch zu diesem Berg beginnt. Dort wird eingelagert.</summary>
    string Startort(string ziel) => "";
    Lagerpreis Lagerpreise(int wer, string bei) => new(0, 0);
    /// <summary>Ist er gerade in einem Ort, an dem ein Anmarsch beginnt, der Berg dazu, sonst leer. Dort kann er jederzeit etwas einlagern (Merkliste 58).</summary>
    string LagertBei(int wer) => "";
    /// <summary>Was es ein Jahr lang kostet, dieses eigene Teil dort zu lassen, wo er gerade ist.</summary>
    int Teilmiete(int wer, string modell) => 0;
    /// <summary>Bitte: Dieses eigene Teil bleibt hier, die Miete für ein Jahr zahlt er gleich. Nein, wenn er nirgends ist, wo das geht, es nicht hat oder es nicht zahlen kann.</summary>
    bool LagereTeilEin(int wer, string modell) => false;
    /// <summary>Bitte: Alles, was dort liegt, kommt per Schiff heim. Nein, wenn das Geld nicht reicht.</summary>
    bool HoleHeim(int wer, string bei) => false;
    /// <summary>Bitte: Alles, was dort liegt, wird verschenkt.</summary>
    void Verschenke(int wer, string bei) { }
    /// <summary>So viel kg Material steht bei ihm zuhause.</summary>
    double Zuhause(int wer) => 0;
    Materialstand Material(int fahrtNr) => new(0, 0, 0);
    /// <summary>Die nächsten Zeiten, in denen man dort hinaufgeht. Leer, wenn man keine Genehmigung braucht.</summary>
    /// <param name="eigen">Wann er selbst losfahren will. In dieser Saison zählt dann sein Tag und nicht der Erste des Monats.</param>
    IReadOnlyList<Genehmigungszeit> Genehmigungszeiten(int wer, string ziel, int leute, int hoechstens, DateOnly? eigen = null) => Array.Empty<Genehmigungszeit>();
    Platzregel Platz(string ziel, DateOnly tag) => Platzregel.Frei;
    Heimlichauskunft OhneGenehmigung(int wer, string ziel, DateOnly tag, IReadOnlyList<int> leute, int fahrtNr) => new(0, 0, 0, 0, Array.Empty<int>(), false);
    /// <summary>Wo er gerade keine Genehmigung bekommt, weil man ihn erwischt hat.</summary>
    IReadOnlyList<Landsperre> Sperren(int wer) => Array.Empty<Landsperre>();
    /// <summary>Länder, die im Augenblick niemanden von dort hereinlassen, deutsche Namen.</summary>
    IReadOnlyList<string> GeschlosseneLaender(int wer) => Array.Empty<string>();
    Vereinsmeinung WieZufrieden(int wer) => Vereinsmeinung.NochNichts;

    // ---- Bitten ----
    /// <summary>Dieser Expedition fehlt so viel Geld. Vielleicht findet der Leiter Gäste, die mitzahlen (P149, P251).</summary>
    void SuchtGaeste(int fahrtNr, int fehlt) { }
    /// <summary>Die Fahrt ist geplant und so aufgestellt. Mit wem nichts Besonderes ausgemacht ist, bekommt das übliche Angebot.</summary>
    void Stelle(int fahrtNr, Aufstellung plan, IReadOnlyDictionary<int, Absprache>? abgemacht = null) { }
    /// <summary>Das Geld oder die Leute reichen nicht: Sie gehen eine Art kleiner (P243, P247). Gibt nein, wenn das nicht geht.</summary>
    bool MachKleiner(int fahrtNr) => false;
    /// <summary>Gibt es eine kleinere Art, die mit den Leuten geht, die schon dabei sind? Ändert nichts.</summary>
    bool GehtKleiner(int fahrtNr) => false;
    /// <summary>Der Spieler fragt den Leiter einer genehmigten Expedition, ob er mitkann (P235).</summary>
    void SchreibeAn(int fahrtNr, Absprache wunsch) { }
    /// <summary>Der Spieler fragt, ob er mit eigenem Team und eigenem Plan mitkann, und macht aus, was jeder dafür gibt (P235). Nein, wenn es gerade nicht geht, warum, sagt <see cref="MitlaufHindernis"/>.</summary>
    bool FrageEigenesTeam(int dachNr, int eigene) => false;
    string MitlaufHindernis(int dachNr, int wer, int eigene) => "keine";
    /// <summary>Die eigene geplante Fahrt des Spielers, die zu dieser großen Expedition passt und noch keine Genehmigung hat, sonst 0.</summary>
    int EigeneFahrt(int dachNr) => 0;
    /// <summary>Alle, die für diesen Berg eine Genehmigung haben und noch nicht dort sind (P235).</summary>
    IReadOnlyList<Fahrt> Genehmigte(string ziel) => Array.Empty<Fahrt>();
    /// <summary>Auf wessen Genehmigung diese Fahrt geht und was ausgemacht ist, null bei allen anderen.</summary>
    (int Dach, Leiten.Mitlaufabsprache Was)? Mitlauf(int fahrtNr) => null;
    /// <summary>Was dem Spieler an diesem Berg zugesagt ist, solange er dafür noch keine Fahrt geplant hat.</summary>
    (int Dach, Leiten.Mitlaufabsprache Was)? Zugesagt(string ziel) => null;
    /// <summary>Was eine Zusage für einen Plan heißt, der noch keine Fahrt ist: auf wessen Genehmigung er geht, was er dafür zahlt und was noch nicht passt. null, wenn ihm dort für diese Zeit niemand zugesagt hat (WM-NACHFIX N26).</summary>
    Zusageauskunft? Zusage(int wer, string ziel, string route, DateOnly ab, int leute, int bergtage) => null;
    /// <summary>Bis wann der Leiter auf die Frage nach einem eigenen Team antwortet, null, wenn keine unterwegs ist (WM-NACHFIX N27).</summary>
    DateOnly? MitlaufAntwortBis(int dachNr) => null;
    /// <summary>Das eigene Team, das bei dieser Expedition mitläuft, 0 wenn keines.</summary>
    int TeamBei(int dachNr) => 0;
    /// <summary>Darf ein Team auf fremder Genehmigung auf dieser Route gehen?</summary>
    bool RouteErlaubt(int fahrtNr, string route) => true;
    bool BestehtAufErsten(int dachNr) => false;
    IReadOnlyList<string> Mitlaufzeilen(int dachNr, int teamleute, Leiten.Mitlaufabsprache a, bool sie) => Array.Empty<string>();
    /// <summary>Was am Berg aus der Abmachung wurde.</summary>
    void MitlaufErgebnis(int fahrtNr, bool erfuellt, bool teamBrach, bool grosseBrach) { }
    /// <summary>Gibt jemandem, der nicht klettert, einen Posten im Basislager (P243, P256). Gibt nein, wenn keiner frei ist oder keiner zu ihm passt.</summary>
    bool GibPosten(int fahrtNr, int wer) => false;
    /// <summary>Stellt den Antrag für eine geplante Fahrt. Die Antwort kommt später mit <see cref="GenehmigungEntschieden"/>.</summary>
    void Beantrage(int fahrtNr);
    /// <summary>Was das Verschieben auf diesen Tag mit der Genehmigung macht, nichts, wenn sie einfach weiter gilt oder noch keine da ist.</summary>
    Umbuchung? WennVerschoben(int fahrtNr, DateOnly ab) => null;
    bool PlatzImTeam(Fahrt f) => true;
    int HoechstensLeute(int leiter, string ziel, DateOnly tag) => int.MaxValue;
    bool FuehrerFehlt(string ziel, DateOnly tag, IEnumerable<int> leute) => false;
    /// <summary>Diese Fahrt versucht es ohne Genehmigung (P281).</summary>
    void GehHeimlich(int fahrtNr) { }
    /// <summary>Lässt die Genehmigung auf diesen Berg umschreiben. Gibt nein, wenn das nicht geht.</summary>
    bool SchreibeUm(int fahrtNr, string ziel) => false;
    /// <summary>Er zieht mit einer neuen Fahrt gleich weiter, auf diesem Weg.</summary>
    void GehtWeiter(int alt, int neu, Weiterweg wie) { }
    /// <summary>Er erzählt doch von einer Tour ohne Genehmigung (P283).</summary>
    void Erzaehle(int fahrtNr) { }
    /// <summary>Nur vom Thema Zeit bei der Ankunft: der Tag, an dem sie ohne Genehmigung erwischt werden (P282).</summary>
    DateOnly? FliegtAuf(Fahrt f) => null;
    /// <summary>Lädt jemanden auf eine geplante Fahrt ein (P232). Er antwortet später mit <see cref="Zugesagt"/> oder <see cref="Abgesagt"/>.</summary>
    void LadeEin(int fahrtNr, int wer);
    /// <summary>Dasselbe mit Bedingungen, die der Leiter vorher festlegt (P234): Geld, Aufgabe und wie hoch er darf.</summary>
    void LadeEin(int fahrtNr, int wer, Absprache angebot) => LadeEin(fahrtNr, wer);
    /// <summary>Was bei ihm üblich wäre (P149). Damit ist das Blatt beim Einladen vorausgefüllt.</summary>
    Absprache Uebliches(int fahrtNr, int wer) => new(Beitragsart.Geteilt);
    /// <summary>In diesen Schritten bietet man einem Pro Lohn an, so viel verlangt er mindestens, so viel ist höchstens üblich, und so viel zahlt ein Gast über die Selbstkosten hinaus.</summary>
    int Proschritt => 0; int Prohoechstens => 0; int Gastbetrag => 0;
    /// <summary>So viel müsste er nach dieser Abmachung in die Kasse zahlen, ohne seine Reise.</summary>
    int Anteil(int fahrtNr, Absprache a) => 0;
    /// <summary>Warum so ein Angebot gerade nicht geht, null, wenn es geht.</summary>
    TextRef? HindernisAngebot(int fahrtNr, Absprache a) => null;
    /// <summary>Warum sich nicht mehr ändern lässt, wem die Geschichte der Tour gehört (P294), null, solange es geht.</summary>
    TextRef? RechteFest(int fahrtNr) => null;
}

/// <summary>Was ein Verein oder Staat gerade vorhat.</summary>
/// <param name="Ziel">Sein Ziel, leer, wenn er gerade keins hat.</param>
/// <param name="Versuche">So oft hat er es schon versucht.</param>
/// <param name="FahrtNr">Die Expedition dorthin, 0 solange noch gespart oder geplant wird.</param>
/// <param name="Ansehen">Alles zusammen, was seine Touren gebracht haben (P278).</param>
public sealed record Vereinslage(string Kennung, int Organisator, string Ziel, bool NeueLinie, int Versuche, int FahrtNr, double Ansehen);

// Was Thema 5 meldet
/// <summary>Jemand leitet jetzt diesen Verein (P147, P276, P277), statt dem anderen. 0 heißt, es war niemand da.</summary>
public sealed record NeuerVereinsleiter(string Verein, int Wer, int Vorher, bool MussteGehen) : Meldung;
/// <summary>Die Erde hat gebebt, wo Berge stehen (AUFTRAG_LAWINEN).</summary>
/// <param name="Lage">Großwetterlage wie in daten/wetter.json.</param>
/// <param name="Bergsteiger">So viele waren gerade dort am Berg.</param>
public sealed record BebenInDerGegend(string Lage, bool Stark, int Bergsteiger, IReadOnlyList<int> Tote, IReadOnlyList<int> Vermisste) : Meldung;
/// <summary>Er ist nach einer Reise nicht in den Ostblock heimgefahren (P187).</summary>
public sealed record ImWestenGeblieben(int Wer, string Land) : Meldung;
public sealed record Eingeladen(int Wer, int VonWem, int FahrtNr) : Meldung;
/// <summary>Beim Verhandeln wurde etwas ausgemacht (P234).</summary>
public sealed record Ausgemacht(int FahrtNr, int Wer, Absprache Was) : Meldung;
/// <summary>Eine große Fahrt steht fest und spricht sich herum.</summary>
public sealed record ExpeditionAngekuendigt(int FahrtNr, string Geber) : Meldung;
public sealed record GenehmigungEntschieden(int FahrtNr, bool Erteilt) : Meldung;
/// <summary>Ein Hochträger ist jetzt ein eigener Bergsteiger (P165).</summary>
public sealed record HochtraegerAufgestiegen(int Wer) : Meldung;
