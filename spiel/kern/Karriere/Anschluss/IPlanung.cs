namespace MountainMaster.Kern.Karriere;

/// <summary>Wie wichtig jemandem das Klettern ist (P267).</summary>
public enum Bedeutung : byte { Hobby, SehrWichtig, Lebensinhalt }

/// <summary>Ein Lebenstraum oder Ziel aus daten/ziele.json.</summary>
/// <param name="Nr">Nummer in daten/ziele.json.</param>
/// <param name="Berg">Kennung des Bergs, leer wenn es um keinen bestimmten geht.</param>
/// <param name="Route">Kennung der Route, wenn es um eine bestimmte geht, etwa die Eiger-Nordwand (FIX-9). Dann ist nur sie am Berg ein großes Projekt oder der Lebenstraum. Leer heißt jede Route auf diesen Berg.</param>
public sealed record Vorsatz(int Nr, string Berg, string Route = "");

/// <param name="Gruppe">Nummer der Gruppe in daten/ziele.json, ab 1.</param>
public sealed record Zielwahl(int Gruppe, Vorsatz Ziel, bool Geht)
{
    /// <summary>Warum es nicht geht, der Textschlüssel dazu, leer wenn es geht.</summary>
    public string Grund { get; init; } = "";
}

/// <summary>Warum jemand nicht mitkommt (P149, P235, P247).</summary>
public enum Neingrund : byte { Keiner, KeineZeit, KeinGeld, ZuSchwer, ZuLeicht, MagIhnNicht, Familie, Verletzt, AnderePlaene, KeineLust, ZuGefaehrlich, Kriegsgebiet, MachtErNie, KeineRechte, DarfNicht, NimmtKeineFrau, Aufgehoert, Babypause }
/// <summary>Warum jemand mitkommt (P298). Zählt mehreres, steht hier, wofür er am meisten in Kauf nimmt.</summary>
public enum Jagrund : byte { Keiner, Training, Freund, Mag, Ziel }

/// <param name="Grund">Bei einem Ja immer Keiner.</param>
public sealed record Zusage(bool Ja, Neingrund Grund);

/// <summary>Wie groß ein Ziel für jemanden ist (P216).</summary>
public enum Zielgroesse : byte { Locker, Normal, Gross, Traum }
/// <summary>Was er sich vorgenommen hat (P217).</summary>
public enum Vorhabenart : byte { Wochenende, Tour, Erkundung, Projekt, Traum }

/// <summary>Etwas, das in seinem Plan für die nächsten Jahre steht (P217).</summary>
/// <param name="Route">Leer, solange sie offen ist.</param>
/// <param name="Tage">Tage am Berg mit Reserve für das Wetter.</param>
/// <param name="FahrtNr">0, solange noch niemand gefragt ist.</param>
public sealed record Vorhaben(Vorhabenart Art, string Ziel, string Route, DateOnly Ab, int Tage, int FahrtNr);

/// <summary>Was eine Fahrt einen Teilnehmer kostet: sein Teil der Kasse, seine Reise, was ihm an Ausrüstung fehlt und der Lohn, der ihm entgeht (P218).</summary>
public sealed record Tourkosten(int Kasse, int Reise, int Ausruestung, int Lohn) { public int Summe => Kasse + Reise + Ausruestung + Lohn; }

/// <summary>Was ihm noch fehlt, bevor es losgehen kann (P217).</summary>
[Flags]
public enum Fehlt : ushort { Nichts = 0, Koennen = 1, Geld = 2, Zeit = 4, Leute = 8, Genehmigung = 16, Fuehrung = 32, Wissen = 64, Gesundheit = 128, Sicherheit = 256, Glaube = 512, Jahreszeit = 1024 }
/// <summary>Selbst planen, mitgehen oder sich erst in Position bringen (P241).</summary>
public enum Zielweg : byte { Selbst, Mitgehen, InPosition }

/// <summary>Was seine Figur über einen Berg und eine Route sagt, wenn er dorthin wollte.</summary>
/// <param name="Schritte">So weit über dem, was er schon geschafft hat (P216).</param>
/// <param name="Luft">Sein Können minus schwerste Stelle.</param>
/// <param name="Unbekannt">Teil der Linie, den er nicht kennt, 0 bis 1 (P222).</param>
/// <param name="Gefahr">Wie gefährlich es ihm vorkommt, <paramref name="Grenze"/> ist, was er dafür in Kauf nimmt (P170).</param>
/// <param name="Bergtage">Mit Reserve für das Wetter.</param>
/// <param name="Kosten">M für ihn allein, mit Reise, fehlender Ausrüstung und verlorenem Lohn.</param>
/// <param name="HatDafuer">So viel bringt er bis dahin auf.</param>
/// <param name="JahreSelbst">So lange braucht er noch, wenn er es selbst plant, <paramref name="JahreMit"/>, wenn er mitgeht. 99 heißt gar nicht.</param>
public sealed record Tourauskunft(string Ziel, string Route, int Schritte, Zielgroesse Groesse, double Luft, double Unbekannt, double Gefahr, double Grenze, int Bergtage, int Kosten, int HatDafuer, Fehlt Fehlt, Zielweg Weg, double JahreSelbst, double JahreMit);

/// <summary>Eine Tour, die seine Figur vorschlägt (P217, P219).</summary>
/// <param name="Mit">Wer mitkäme.</param>
public sealed record Tourvorschlag(Vorhabenart Art, string Ziel, string Route, DateOnly Ab, int Tage, int Kosten, IReadOnlyList<int> Mit);
/// <summary>Was jemand antworten würde, und warum.</summary>
public sealed record Mitkommer(int Wer, bool Ja, Neingrund Nein, Jagrund Grund);
/// <summary>Eine Linie auf der Merkliste (P219).</summary>
public sealed record Merklinie(string Ziel, string Route, int Gescheitert);
/// <summary>Wie weit er mit einem Ziel ist, etwa 3 von 14.</summary>
public sealed record Zielstand(Vorsatz Ziel, int Geschafft, int Von, int Schritte, int Gescheitert);

/// <summary>Was man 1963 für unmöglich hielt (P195, P242).</summary>
public enum Kopfblock : byte { OhneFlasche, Alpinstil, AchttausenderImWinter }
/// <summary>Was jemand darüber denkt (P59).</summary>
public enum Ansicht : byte { GehtNicht, ZuRiskant, WillEs }

/// <summary>Was aus dem Traum wird, wenn ein anderer schneller war (P280).</summary>
public enum Traumweg : byte { NichtsAendertSich, NaechsterFreierBerg, Bleibt, BleibtEigeneArt, GrossesProjekt, GrossesProjektEigeneArt, NurNochNormal, LaesstEs }
/// <summary>Noch ein Versuch (P225)?</summary>
public enum Versuchsantwort : byte { Ja, KeineZeit, WillNichtMehr, KannNichtMehr, ZuSchwer }
/// <summary>Was er mit einem besseren Angebot macht (P227).</summary>
public enum Angebotsantwort : byte { Beides, BleibtNichtGroesser, BleibtZuTeuer, BleibtWortGegeben, Wechselt }

/// <summary>Anschluss von Thema 4, Planung (WM3.1 bis WM3.4): was jemand will, was er wann vorhat und mit wem er geht.</summary>
/// <summary>Was ein Leiter davon hat, wenn ein eigenes Team mitläuft (P235): Ihm fehlt Geld, ihm fehlt jemand für die schwerste Stelle, oder er mag den, der fragt.</summary>
public sealed record Mitlaufnutzen(bool Geld, bool Koennen, bool Mag);

public interface IPlanung
{
    // ---- Fragen ----
    Bedeutung Bedeutung(int wer);
    /// <summary>Der Spieler fragt, ob der andere jede Woche mitkommt (P85). Die Antwort steht im Tagebuch.</summary>
    bool FragtSeilpartner(int x);
    /// <summary>Sein Lebenstraum (P216), nichts, wenn er keinen hat oder ihn aufgegeben hat.</summary>
    Vorsatz? Lebenstraum(int wer);
    /// <summary>Woran er gerade arbeitet, das Wichtigste zuerst (P217).</summary>
    IReadOnlyList<Vorsatz> Ziele(int wer);
    /// <summary>
    /// Würde er bei dieser Fahrt mitkommen, wenn <paramref name="fragt"/> ihn fragt (P233)? Eine reine Frage: Wer ihn wirklich fragt, ruft <see cref="Frage"/>.
    /// </summary>
    /// <summary>Bis zu diesem Tag kann man für eine solche Fahrt noch jemanden fragen (P84).</summary>
    DateOnly FragenBis(string ziel, DateOnly von, DateOnly bis) => von;
    /// <summary>Er ist gefragt und antwortet an diesem Tag, null wenn er schon geantwortet hat.</summary>
    DateOnly? AntwortAm(int fahrtNr, int wer) => null;
    /// <summary>Kann einer von ihnen die schwerste Stelle dieser Route vorsteigen? Ohne bekannte Route ja.</summary>
    bool KannVor(IEnumerable<int> leute, string ziel, string route) => true;
    /// <summary>Alle Ziele, die ein Lebenstraum sein können, nach Gruppen (P216), und ob er gerade davon träumen kann.</summary>
    IReadOnlyList<Zielwahl> AlleTraeume(int wer) => Array.Empty<Zielwahl>();
    Zusage KaemeMit(int wer, int fragt, string ziel, DateOnly von, DateOnly bis);

    /// <summary>Wie weit er mit seinem Traum und seinen anderen Zielen ist, der Traum zuerst.</summary>
    IReadOnlyList<Zielstand> Zielstaende(int wer) => Array.Empty<Zielstand>();
    /// <summary>Fünf Lebensträume, die zu ihm passen, der passendste zuerst (P216).</summary>
    IReadOnlyList<Vorsatz> Traumvorschlaege(int wer) => Array.Empty<Vorsatz>();
    /// <summary>Wie viele Schritte dieser Berg über dem liegt, was er schon geschafft hat, und wie groß das für ihn ist (P216).</summary>
    (int Schritte, Zielgroesse Groesse) WieGross(int wer, string ziel, string route = "") => (0, Zielgroesse.Normal);
    /// <summary>Wie wichtig ihm der Gipfel und wie wichtig ihm die Route ist (P183). Am Berg zählt das Höhere.</summary>
    (Entscheiden.Zielgewicht Gipfel, Entscheiden.Zielgewicht Route) WieWichtig(int wer, string ziel, string route = "") => (Entscheiden.Zielgewicht.Normal, Entscheiden.Zielgewicht.Training);
    /// <summary>Was er für die nächsten Jahre vorhat, das Nächste zuerst (P217).</summary>
    IReadOnlyList<Vorhaben> Jahresplan(int wer) => Array.Empty<Vorhaben>();
    /// <summary>Alles, was seine Figur zu einem Berg und einer Route sagt. Ohne Route zählt die, die ihr am besten gefällt.</summary>
    /// <param name="bergtage">So viele Tage plant er am Berg, 0 für so viele, wie man dort sonst nimmt.</param>
    Tourauskunft? Auskunft(int wer, string ziel, string route, DateOnly ab, int leute = 2, int bergtage = 0) => null;
    /// <summary>Was diese Fahrt ihn kostet, mit derselben Rechnung wie beim Planen (P218).</summary>
    Tourkosten WasKostetEs(int wer, Fahrt f) => new(0, 0, 0, 0);
    /// <summary>Die Routen an diesem Berg, die ihm am besten gefallen, zuerst (P219). Was nicht geht, fehlt.</summary>
    IReadOnlyList<string> Routen(int wer, string ziel) => Array.Empty<string>();
    /// <summary>Was er als Nächstes tun könnte (P217). Beim Spieler ist das die Meinung seiner Figur.</summary>
    IReadOnlyList<Tourvorschlag> Vorschlaege(int wer, int hoechstens = 3) => Array.Empty<Tourvorschlag>();
    /// <summary>Linien, über die er genug weiß, um sich zu trauen (P219, P222).</summary>
    IReadOnlyList<Merklinie> Merkliste(int wer) => Array.Empty<Merklinie>();
    /// <summary>Alle, die er fragen kann, und was sie sagen würden, wer Ja sagt zuerst (P298).</summary>
    IReadOnlyList<Mitkommer> WerKaemeMit(int wer, string ziel, string route, DateOnly von, DateOnly bis) => Array.Empty<Mitkommer>();
    /// <summary>Ziele fürs Wochenende mit den Klettertagen, die dort bleiben, 2 oder 1 (P85). Freitagabend und Sonntagabend zählen je als halber Reisetag.</summary>
    IReadOnlyList<(string Ziel, int Klettertage)> Wochenendziele(int wer) => Array.Empty<(string, int)>();
    /// <summary>Die Route, die ihm dort am besten gefällt und in so viele Klettertage passt, leer, wenn es keine gibt (WM-NACHFIX, 5E N8).</summary>
    string Wochenendroute(int wer, string ziel, int klettertage) => "";
    /// <summary>So viele Tage braucht man an dieser Route, mit Reserve für das Wetter (Anfrage 11).</summary>
    int Bergtage(string ziel, string route) => 10;
    /// <summary>Hält er das für möglich, und ist es ihm das wert (P59, P195)? Wer einem Visionär ab 60 vertraut, glaubt es ihm.</summary>
    /// <param name="hoehe">Höhe des Gipfels.</param>
    Ansicht WasDenktEr(int wer, Kopfblock block, double hoehe, int leiter = 0) => Ansicht.GehtNicht;
    /// <summary>Was er als Pro verlangen würde, nichts, wenn er es für kein Geld macht (P233).</summary>
    int? VerlangtAlsPro(int wer, string ziel, string route, DateOnly von, DateOnly bis) => null;
    /// <summary>Was er wirklich braucht, um mitzukommen. Verlangen tut er oft mehr, denn beim Geld wird gepokert (P234).</summary>
    int? EchterPreis(int wer, string ziel, string route, DateOnly von, DateOnly bis) => null;
    /// <summary>Was er zu einer Einladung sagt, wenn er so viel in die Kasse zahlen müsste. Unter 0 heißt, geteilt wird wie üblich.</summary>
    Mitkommer WasSagtEr(int wer, int fragt, string ziel, string route, DateOnly von, DateOnly bis, int zahlt = -1) => new(wer, false, Neingrund.KeineLust, Jagrund.Keiner);
    /// <summary>Wen ein Leiter fragen kann und wer gut genug ist, der Liebste zuerst (P84). Würfelt, also nur, wenn er wirklich fragt.</summary>
    IReadOnlyList<int> WenFragen(int leiter, string ziel, string route, DateOnly von, DateOnly bis, int hoechstens = 30) => Array.Empty<int>();
    /// <summary>Nimmt dieser Leiter jemanden mit einem eigenen Team auf seine Genehmigung (P235)?</summary>
    Mitlaufnutzen WasBringtEigenesTeam(int fahrtNr, int fragt, IReadOnlyList<int> leute) => new(false, false, false);
    /// <summary>Ein besseres Angebot, obwohl schon etwas geplant ist (P227).</summary>
    Angebotsantwort BesseresAngebot(int wer, Fahrt alt, string ziel, string route, int kosten, DateOnly? bisNeu = null) => Angebotsantwort.BleibtNichtGroesser;
    /// <summary>Noch ein Versuch, wenn es heute nicht geklappt hat (P225)?</summary>
    Versuchsantwort NochEinVersuch(int wer, string ziel, string route, int tageUebrig, int tageVersuch, int tageHeim) => Versuchsantwort.Ja;
    /// <summary>Wohin er gern ziehen würde (P268), nichts, wenn es so passt.</summary>
    string? WillUmziehen(int wer) => null;
    /// <summary>So viel M braucht er noch für das, was schon in seinem Plan steht.</summary>
    int Zurueckgelegt(int wer) => 0;

    // ---- Bitten ----
    /// <summary>Der Spieler sucht sich seinen Lebenstraum aus oder spielt ohne (P216). Einen kleineren zu nehmen heißt den alten aufgeben.</summary>
    void SetzeTraum(int wer, Vorsatz? traum) { }
    /// <summary>Was dieses Team dort will (P285): nur hinauf, als Erstes hinauf oder auf einer neuen Route, allein oder schneller als alle, oder als Erstes aus seinem Land.</summary>
    AndereTeams.Zielart WasWillTeam(Fahrt f) => AndereTeams.Zielart.Hinauf;
    /// <summary>Kleinere Ziele in der Nähe, zu denen der Spieler von hier aus noch kann (P286): eigene zuerst, dann die seiner Leute, dann was ihm gefällt.</summary>
    IReadOnlyList<Tourvorschlag> KleinereZiele(int fahrtNr, DateOnly ab) => Array.Empty<Tourvorschlag>();
    /// <summary>Ist diese Fahrt zu Ende, ziehen sie gleich dorthin weiter.</summary>
    void NimmDanach(int fahrtNr, Tourvorschlag v) { }
    /// <summary>Der Spieler fragt, ob er auf eine Tour mitkann, von der er gehört hat (P194).</summary>
    bool FragtObErMitkann(int fahrtNr) => false;
    /// <summary>Eine Linie kommt auf die Merkliste oder wird gestrichen, höchstens zehn (P219).</summary>
    void MerkeLinie(int wer, string ziel, string route, bool streichen = false) { }
    /// <summary>Plant eine Tour so wie vorgeschlagen und fragt die Leute. Der Spieler darf alles planen, auch wovon seine Figur abrät. Gibt die Fahrt oder nichts, wenn schon er selbst nicht kann.</summary>
    /// <param name="ohneHeimreise">Danach bleibt er erst einmal dort (P226).</param>
    Fahrt? Plane(int wer, Tourvorschlag t, bool ohneHeimreise = false) => null;
    /// <summary>Warum seine Figur gerade das vorschlägt, in einem kurzen Satz.</summary>
    TextRef WarumVorschlag(int wer, Tourvorschlag v) => TextRef.Von("karriere_planung.warum_passt");
    /// <summary>Was Zimmer, Essen und Leben bei diesem Berg im Monat kosten (P226).</summary>
    int LebenDort(string ziel) => 0;
    /// <summary>Bitte: Wer nach einer Tour dort geblieben ist, fährt jetzt heim.</summary>
    void FahrHeim(int wer) { }
    /// <summary>
    /// Fragt ihn wirklich. Die Antwort kommt über <paramref name="antwort"/>, bei anderen sofort, beim Spieler erst, wenn er entschieden hat. Sagt er zu, muss der Fragende ihn
    /// noch selbst auf die Fahrt setzen.
    /// </summary>
    /// <param name="antwort">Kennung einer eigenen Vormerkung des Fragenden. Sie kommt mit Wer = der Gefragte, Zahl = <paramref name="zahl"/> und Angabe = ja oder nein.</param>
    void Frage(int wer, int fragt, string ziel, DateOnly von, DateOnly bis, string antwort, long zahl);
    /// <summary>Der Spieler hat etwas anderem zugesagt. Was er in dieser Zeit vorhatte, sagt er ab.</summary>
    void MachtFrei(DateOnly von, DateOnly bis) { }
    /// <summary>Ein großes Vorhaben rückt ein Jahr nach hinten, einmal (P247). Gibt nein, wenn das nicht geht.</summary>
    /// <summary>Verschiebt eine geplante Fahrt auf diesen Tag, wenn dann alle können. Geht nur einmal (P247, P288).</summary>
    bool VerschiebeAuf(int fahrtNr, DateOnly ab) => false;
    /// <summary>Hat er in diesem Jahr dort schon eine Expedition geleitet, bei der niemand hinaufkam?</summary>
    bool DiesesJahrDort(int wer, string ziel, int jahr) => false;
    /// <summary>Hätte er so lange Zeit, und ließe ihn die Familie für Lohn oder eine normale Tour weg?</summary>
    bool HaetteZeit(int wer, DateOnly von, DateOnly bis) => true;
    /// <summary>Er hat in dieser Zeit schon etwas vor. Ließe er es hierfür fallen (P227)? Nichts, wenn er dabei bleibt.</summary>
    Fahrt? LiesseFallen(int wer, int fragt, string ziel, string route, DateOnly von, DateOnly bis, int leute) => null;
    /// <summary>Er sagt das Alte ab.</summary>
    void LaesstFallen(int wer, Fahrt alt) { }
    /// <summary>Weiß er über diese Route genug, um gleich mit allem hinzufahren (P222, P231)?</summary>
    /// <summary>So viele Tage braucht man am Berg, um eine Linie nur anzusehen (P225, P231).</summary>
    int NachsehenTage(string ziel) => 14;
    bool KenntGenug(int wer, string ziel, string route) => true;
    bool VerschiebeUmEinJahr(int fahrtNr) => false;
    /// <summary>Ginge das, und können dann alle? Ändert nichts.</summary>
    bool GehtEinJahrSpaeter(int fahrtNr) => true;
    /// <summary>Etwas hat seine Pläne umgeworfen, er denkt in den nächsten Tagen neu nach (P343).</summary>
    void PlaneNeu(int wer);
    /// <summary>Er gibt seinen Lebenstraum auf und sucht sich nach einer Weile etwas anderes, etwa weil ihm ein guter Freund abgeraten hat.</summary>
    void GibTraumAuf(int wer) { }
    /// <summary>Bei seiner nächsten Tour fragt er zuerst diesen hier.</summary>
    void FragtZuerst(int wer, int wen) { }
    /// <summary>Alle Lebenden aus diesem Land, das deutsche Wort, so wie es heute heißt. Die Sowjetunion hat alle ihre Republiken.</summary>
    IReadOnlyList<int> Landsleute(string land) => Array.Empty<int>();
    /// <summary>Wer von diesen Leuten für diesen Berg gut genug ist, gesund und in der Zeit frei, der Beste zuerst (P147).</summary>
    IReadOnlyList<int> GutGenugFuer(IEnumerable<int> leute, string ziel, string route, DateOnly von, DateOnly bis, int fehltHoechstens = 2, bool auchVergebene = false) => Array.Empty<int>();
    /// <summary>Die Berge, um die es bei seinem Lebenstraum geht und auf die er darf, der liebste zuerst. Leer, wenn der Traum nichts mit einem Berg zu tun hat.</summary>
    IReadOnlyList<string> Traumberge(int wer) => Array.Empty<string>();
    /// <summary>Wie schwer die schwerste Tour in seinem Tourenbuch war.</summary>
    int SchwersteTour(int wer) => 0;
    /// <summary>Etwas ist erreicht, das nicht am Berg entschieden wird, etwa verein, wenn sein Verein der beste im Land ist (P216).</summary>
    void Erreicht(int wer, string was) { }
    /// <summary>Was der Spieler absagen müsste, um in dieser Zeit mitzukommen. Nichts heißt, es geht gar nicht, weil er da schon unterwegs ist.</summary>
    IReadOnlyList<Fahrt>? WasFaelltWeg(DateOnly von, DateOnly bis) => Array.Empty<Fahrt>();
    /// <summary>Er ist jetzt aus einem anderen Land.</summary>
    void NeuesLand(int wer, string vorher) { }
    /// <summary>Seine Figur schlägt dem Spieler jetzt gleich eine Tour vor.</summary>
    void SchlagVor(int wer) { }

    // ---- Nur vom Gerüst ----
    /// <summary>Einer ist ausgefallen. Fahren die anderen trotzdem? Gibt den Leiter, der alte oder ein neuer aus der Gruppe, oder nichts, dann platzt die Fahrt.</summary>
    int? FaehrtTrotzdem(Fahrt f, int ausgefallen);
}

// Was Thema 4 meldet
public sealed record ZielGesetzt(int Wer, Vorsatz Ziel) : Meldung;
/// <param name="Neu">Nichts, wenn er ihn aufgibt.</param>
public sealed record TraumGeaendert(int Wer, Vorsatz? Alt, Vorsatz? Neu) : Meldung;
public sealed record TraumErfuellt(int Wer, Vorsatz Traum) : Meldung;
public sealed record Zugesagt(int Wer, int Fragt, string Ziel) : Meldung;
public sealed record Abgesagt(int Wer, int Fragt, string Ziel, Neingrund Grund) : Meldung;
/// <summary>Ein kleineres Ziel oder ein großes Projekt ist geschafft (P216).</summary>
public sealed record ZielErreicht(int Wer, Vorsatz Ziel) : Meldung;
/// <summary>Etwas ist passiert, nach dem er sich fragt, ob er noch will (P248, P289).</summary>
public sealed record TraumInFrage(int Wer, Vorsatz Traum) : Meldung;
/// <summary>Ein anderer war an seinem Ziel schneller (P280).</summary>
public sealed record AndererWarSchneller(int Wer, Vorsatz Traum, Traumweg Weg) : Meldung;
/// <summary>Eine geplante Fahrt geht erst später los (P247).</summary>
public sealed record FahrtVerschoben(Fahrt Fahrt, DateOnly Alt) : Meldung;
/// <summary>Er hat zugesagt und springt doch ab, weil er etwas Größeres vorhat (P84, P227).</summary>
/// <param name="Mal">1, oder 0,5 mehr als drei Monate vorher.</param>
public sealed record WortGebrochen(int Wer, int Gegen, int FahrtNr, double Mal) : Meldung;
/// <summary>Sie fahren nicht heim, sondern gleich weiter (P226).</summary>
public sealed record ZiehtWeiter(Fahrt Von, Fahrt Nach) : Meldung;
