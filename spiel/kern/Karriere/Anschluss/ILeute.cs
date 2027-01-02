namespace MountainMaster.Kern.Karriere;

/// <summary>Wie jemand gestorben ist. Was genau am Berg geschah, sagt <see cref="Todesursache"/> aus dem Körper des Kletterers.</summary>
public enum Todesart : byte { AmBerg, Verschollen, Krankheit, Alter, Unfall }

/// <summary>Was jemand in der Welt ist (P152, P209, P295). Legenden standen schon 1963 in der Hall of Fame und klettern nichts Großes mehr.</summary>
public enum Leuterolle : byte { Kletterer, Organisator, Gast, Legende }

/// <summary>Eine Tour aus der Zeit, bevor jemand in die Welt kam, von der nur Jahr und Schwierigkeit bekannt sind (P212).</summary>
public readonly record struct FruehereTour(int Jahr, int Stufe);

/// <summary>Eine große Fahrt, die am 1. Januar 1963 schon feststand (P230).</summary>
/// <param name="Team">Land des Teams auf Deutsch.</param>
/// <param name="Stand">am_berg, bezahlt oder erkundung, wie in daten/expeditionen_zum_start.json.</param>
/// <param name="Nummer">Stelle in der Datei, dort steht alles Weitere.</param>
public sealed record Startexpedition(int FahrtNr, string Team, string Stand, int Hochtraeger, string Fortschritt, int Nummer);

/// <summary>Was ein Umzug bedeutet (P205). Bezahlt wird er über Thema 6.</summary>
/// <param name="Geht">Nein, wenn er dorthin nicht darf. Dann steht in <paramref name="Grund"/> ein Textschlüssel.</param>
/// <param name="Umzug">M für Möbel und Kisten.</param>
/// <param name="Fahrt">M für die Fahrt aller, die mitkommen.</param>
/// <param name="FruehestensAm">Der erste Monatsanfang, an dem es geht.</param>
/// <param name="MonateOhneLohn">So lange hat er am neuen Ort noch keine Stelle.</param>
/// <param name="MonateHilfsarbeit">So lange wird sein Abschluss im neuen Land noch nicht anerkannt.</param>
public sealed record Umzugsauskunft(bool Geht, string Grund, bool Ausland, int Umzug, int Fahrt, int Packtage, DateOnly FruehestensAm, int MonateOhneLohn, int MonateHilfsarbeit, bool StelleBleibt)
{
    public int Zusammen => Umzug + Fahrt;
}

/// <summary>Nimmt ein Leiter eine Frau mit (P274)?</summary>
public enum Frauenantwort : byte { Ja, NurBasislager, Nein }

/// <summary>Was man über ein Kind weiß, dem man das Klettern beibringt (P200).</summary>
/// <param name="Stufen">So viele der fünf Stufen haben sie schon zusammen gemacht.</param>
/// <param name="Will">Hat es gerade Lust? Wer es trotzdem mitnimmt, zwingt es.</param>
public sealed record Kindauskunft(int Nummer, int Alter, int Stufen, int WeitereTouren, bool HatSpass, bool Will, int NaechsteStufeAb)
{
    /// <summary>Der Vorname, sobald die Eltern ihn ausgesucht haben.</summary>
    public string Name { get; init; } = "";
    public bool Tochter { get; init; }
}

/// <summary>Anschluss von Thema 2, Leute (WM1.1 bis WM1.5): wer in der Welt ist, was er kann, wie es ihm geht und wann er stirbt.</summary>
public interface ILeute
{
    // ---- Fragen ----
    /// <summary>Was jemand heute wirklich kann, mit Form und Alter (P62, P121). Kann eine Kommazahl sein.</summary>
    double Koennen(int wer, Faehigkeit f);
    /// <summary>Dasselbe an einer Stelle, die so schwer ist. Unter 5 zählen Alter und bleibende Schäden bei Fels und Eis nicht (§ 10.6).</summary>
    double Koennen(int wer, Faehigkeit f, double schwer) => Koennen(wer, f);
    /// <summary>Was jemand gelernt hat, mit dem, was Alter und Verschleiß übrig lassen, ohne Verletzung und Form. Danach schätzen ihn die anderen ein.</summary>
    double MitAlter(int wer, Faehigkeit f) => Koennen(wer, f);
    /// <summary>Wie viele Punkte ihm durch fehlende Form gerade fehlen, 0 bei voller Form (P62).</summary>
    double FehltForm(int wer, Faehigkeit f);
    /// <summary>Bis zu diesem Tag kann er wegen einer Verletzung oder Krankheit nicht klettern, sonst nichts.</summary>
    DateOnly? KrankBis(int wer);
    /// <summary>Lebt er, ist er gesund und klettert er noch?</summary>
    bool KannKlettern(int wer);
    /// <summary>Kann er an diesem Tag aufbrechen, auch noch nicht ganz gesund? Das Krankenhaus ist bis dahin vielleicht vorbei (WM-NACHFIX N6).</summary>
    bool KannLos(int wer, DateOnly tag) => KannKlettern(wer) || KrankBis(wer) is { } bis && bis <= tag;
    /// <summary>Ist er Kletterer, Organisator, Gast mit Geld oder eine Legende?</summary>
    Leuterolle Rolle(int wer) => Leuterolle.Kletterer;
    /// <summary>Wo ein Organisator am Anfang steht: verein, frei, zusaetzlich oder staat, sonst leer (P161).</summary>
    string Stelle(int wer) => "";
    /// <summary>Den Beruf hat jemand schon, wenn er in die Welt kommt, Kennung wie in daten/karriere.json, bei Gästen WEALTHY. Leer heißt, Thema 6 würfelt.</summary>
    string Berufsvorgabe(int wer) => "";
    /// <summary>In welchem Abschnitt seiner Karriere er schon war, als er in die Welt kam (P295).</summary>
    Karrierestand StandAmAnfang(int wer) => Karrierestand.Aktiv;
    /// <summary>Was er vorher schon geklettert ist, für Ansehen und Lebenswerk am Anfang (P212). Nur sinnvoll in dem Augenblick, in dem er in die Welt kommt.</summary>
    IReadOnlyList<FruehereTour> Vorgeschichte(int wer) => Array.Empty<FruehereTour>();
    /// <summary>Sein fester Kletterpartner aus der Zeit, als er in die Welt kam, 0 ohne (P204).</summary>
    int PartnerAmAnfang(int wer) => 0;
    /// <summary>Die Mentoren aus der Kindheit des Spielers, der erste zuerst, leer ohne Kindheit (P188). Danach führt sie Thema 3.</summary>
    IReadOnlyList<int> MentorenAmAnfang(int wer) => Array.Empty<int>();
    /// <summary>Der beste Freund aus der Kindheit hört nicht mit dem Klettern auf, solange der Spieler klettert (P188).</summary>
    bool HoertNichtAuf(int wer) => false;
    /// <summary>Der Elternteil, der auch klettert, 0 wenn es keinen gibt (P197).</summary>
    int Elternteil(int wer) => 0;
    /// <summary>Beide kletternden Eltern, oder der eine.</summary>
    IReadOnlyList<int> Eltern(int wer) => Elternteil(wer) is > 0 and var e ? new[] { e } : Array.Empty<int>();
    /// <summary>Er ist das Kind von diesem. Für ein Kind, das erst jetzt anfängt zu klettern (P199).</summary>
    void IstKindVon(int wer, int elternteil) { }
    /// <summary>Seine Kinder gab es nie (P198). Nur für jemanden, der ab jetzt der Spieler ist.</summary>
    void VergissKinder(int wer) { }
    /// <summary>War diese Fahrt schon vor dem Start geplant (P230)?</summary>
    Startexpedition? Startexpedition(int fahrtNr) => null;
    /// <summary>
    /// Sein Körper zu Beginn einer Tour, aus Form, Alter, Verletzungen und Verfassung (P62, P121). Jedes Mal ein neuer, wer ihn ändert, ändert an der Welt nichts. Danach gibt ihn
    /// <see cref="VomBerg"/> zurück. Er lässt sich mit Koerper.Speichern und Koerper.Laden in einen anderen Kern tragen.
    /// </summary>
    Koerper KoerperFuerTour(int wer) => throw new NotSupportedException();
    /// <summary>Dasselbe für jeden, der gerade losgeht, aber null, wenn er ganz gesund, unter 33 und in Form ist. Dann beginnt er wie ein frischer Körper (FIX-9).</summary>
    Koerper? KoerperAmBerg(int wer) => null;
    /// <summary>Seelische Verfassung von 0 bis 100 (P54).</summary>
    double Verfassung(int wer) => 100;
    /// <summary>Wie sehr er um jemanden trauert, 0 bis 80 (P54).</summary>
    double Trauer(int wer) => 0;
    IReadOnlyList<Dauerschaden> Dauerschaeden(int wer) => Array.Empty<Dauerschaden>();
    /// <summary>Hatte er schon einen Schlaganfall? Dann ist Höhe für immer gefährlich (P210).</summary>
    bool HatteSchlaganfall(int wer) => false;
    /// <summary>Wie gut er eine Route eingeübt hat (P71), so wie der Geher am Berg es braucht.</summary>
    Bewegung.Einuebung Eingeuebt(int wer, string route) => default;
    /// <summary>In welchem Land er wohnt. Das Land am Kletterer selbst ist seine Herkunft und ändert sich nie.</summary>
    string Wohnland(int wer) => "";
    /// <summary>Wie gut zwei Charaktere zusammenpassen (P94, P204): 1 je passendem Paar von Eigenschaften, -2 je Gegensatz.</summary>
    double Charakterpunkte(int a, int b) => 0;
    /// <summary>Er war zu zweit im Urlaub. Geselligen hilft das gegen die Trauer wie eine Tour mit einem Freund (P54, P265).</summary>
    void UrlaubZuZweit(int wer) { }
    /// <summary>Seit wann er an seinem Ort wohnt. Nach zwölf Monaten kennt er die Hausberge dort wie alle anderen (P205).</summary>
    DateOnly WohntDortSeit(int wer) => DateOnly.MinValue;
    /// <summary>Was ein Umzug kosten würde und ob er geht (P205).</summary>
    /// <param name="wohnung">Die alte Wohnung: camping, klein, gross oder haus.</param>
    Umzugsauskunft Umzug(int wer, string heimat, string wohnung = "klein", int personen = 1, bool ersterAuszug = false) => throw new NotSupportedException();
    /// <summary>Alle Orte, an denen man wohnen kann (P81, P82).</summary>
    IReadOnlyList<string> Wohnorte => Array.Empty<string>();
    /// <summary>Nimmt dieser Leiter sie mit (P274)? Nur ob er eine Frau mitnimmt, ob sie gut genug ist, fragt Thema 4.</summary>
    Frauenantwort NimmtFrauMit(int leiter, int frau, bool grosseExpedition, bool feministImTeam = false) => Frauenantwort.Ja;
    /// <summary>Möchte diese Kletterin eine Expedition nur mit Frauen auf die Beine stellen, weil sie abgelehnt wurde (P274)? Der eigene Traum kommt aus Thema 4.</summary>
    bool WillFrauenexpedition(int wer) => false;
    /// <summary>Wie weit ein Kind ist, dem er das Klettern beibringt, null wenn es dieses Kind nicht gibt (P200).</summary>
    Kindauskunft? Kind(int elternteil, int nummer) => null;

    // ---- Bitten ----
    /// <summary>Er hat trainiert (P77). <paramref name="tage"/> in ganzen freien Tagen, ein Abend zählt nur zum Teil.</summary>
    void Trainiert(int wer, Faehigkeit f, double tage);
    /// <summary>Er hat sich zuhause erholt.</summary>
    void Erholt(int wer, double tage);
    /// <summary>Etwas nimmt ihn mit, das nicht am Berg geschah. Kostet so viele Punkte Verfassung (P240).</summary>
    void Belastet(int wer, double punkte) { }
    /// <summary>Er war im Klettergarten oder am gefrorenen Wasserfall. Dort geht es auch über das hinaus, was man zuhause lernt (P56).</summary>
    void Klettergarten(int wer, Faehigkeit f, double tage) => Trainiert(wer, f, tage);
    /// <summary>Er hat so viele Tage gearbeitet. Passende Arbeit bringt Lernpunkte und hält die Form (P56, P62).</summary>
    void HatGearbeitet(int wer, string beruf, double tage) { }
    /// <summary>Der Spieler hat den heutigen Tag zuhause verbracht. <paramref name="ruhe"/> ist der Teil des freien Tages, an dem er sich ausgeruht hat (P134).</summary>
    void LebteTag(int wer, bool arbeitet, double ruhe) { }
    /// <summary>Er hat sich verletzt oder ist krank und fällt bis zu diesem Tag aus. Liegt er schon länger, gilt das spätere Datum.</summary>
    void Verletze(int wer, DateOnly bis, int schwere);
    /// <summary>Der eine Weg, auf dem jemand stirbt, egal wo und woran. Meldet <see cref="Gestorben"/>. Ist er schon tot, passiert nichts.</summary>
    /// <param name="ziel">Kennung des Bergs, leer wenn es nicht am Berg war.</param>
    /// <param name="am">An welchem Tag es war, wenn man es erst später erfährt, etwa nach der Tour. Ohne Angabe heute.</param>
    void Stirbt(int wer, Todesart art, string ziel = "", Todesursache ursache = Todesursache.Keine, DateOnly? am = null);
    /// <summary>Er zieht um (P205). Wohnung und Kosten sind Sache von Thema 6.</summary>
    void ZiehtUm(int wer, string heimat);
    /// <summary>Er hat etwas gelernt, etwa im Klettergarten. Passung, Talent und Bremse rechnet Thema 2 dazu (P55, P56).</summary>
    void Lernt(int wer, IReadOnlyList<Fern.Lernstoff> was) { }
    /// <summary>Er hat diese Verletzung oder Krankheit, zum Beispiel nach einem Unfall zuhause. Den Ausfall trägt Thema 2 selbst ein.</summary>
    void Erkrankt(int wer, Zustandsart art, Stufe stufe) { }
    /// <summary>Er kommt mit diesem Körper von einer genau gerechneten Tour zurück: Verletzungen, bleibende Schäden und Verfassung gelten ab jetzt in der Welt, ein Toter stirbt.</summary>
    void VomBerg(int wer, Koerper koerper, string ziel = "", double trauer = 0) { }
    /// <summary>Er war so viele Tage an dieser Route, 0 heißt, er ist sie einmal geklettert (P71).</summary>
    void Uebt(int wer, string route, int tage) { }
    /// <summary>Er hat beschlossen umzuziehen. Es passiert am ersten Monatsanfang, an dem es geht. Gibt nein, wenn er nicht darf.</summary>
    bool PlaneUmzug(int wer, string heimat) => false;
    /// <summary>Ein Leiter hat eine Frau abgelehnt. Sie und die Feministen im Team nehmen es ihm übel (P274).</summary>
    void FrauAbgelehnt(int leiter, int frau, IReadOnlyList<int> team) { }
    /// <summary>Ein Verein oder der Staat braucht einen neuen Organisator und findet niemanden (P161). Gibt seine Nummer.</summary>
    int NeuerOrganisator(string land, string stelle) => 0;
    /// <summary>
    /// Er hat jetzt diese Stelle: verein, staat, frei oder zusaetzlich, das heißt ohne Verein und ohne Nachfolger (P147, P276). Ein Kletterer wird damit Organisator (P277). War er einer der freien seines Landes, kommt für ihn ein neuer nach (P161).
    /// </summary>
    void GibStelle(int wer, string stelle) { }
    /// <summary>Er fährt nicht mehr heim, wohnt ab heute in diesem Land und gehört dazu (P187). Gibt nein, wenn es dort keinen Wohnort gibt.</summary>
    /// <param name="land">Kennung wie GERMAN.</param>
    bool ZiehtInsLand(int wer, string land) => false;
    /// <summary>Er hat ein Kind, das an diesem Tag geboren ist. Mit 18 klettert es vielleicht selbst (P197). Für Kinder, die im Spiel geboren werden, reicht <see cref="KindGeboren"/>.</summary>
    /// <param name="anderer">Der andere Elternteil, wenn er auch in der Welt steht.</param>
    void MerkeKind(int elternteil, int nummer, DateOnly geboren, int anderer = 0) { }
    /// <summary>Drei Namen, die für dieses Kind infrage kommen. Ohne Angaben leer.</summary>
    IReadOnlyList<string> Kindernamen(int elternteil, int nummer) => Array.Empty<string>();
    void NenneKind(int elternteil, int nummer, string vorname) { }
    /// <summary>Der beschlossene Umzug fällt aus.</summary>
    void SageUmzugAb(int wer) { }
    /// <summary>So viele Kinder kann er auf die Tour mitnehmen, die für diese Kinder dran ist (P200).</summary>
    int KinderJeErwachsenem(int elternteil, IReadOnlyList<int> nummern) => 3;
    /// <summary>Er nimmt sein Kind mit und bringt ihm die nächste Stufe bei, oder übt mit ihm. Gibt nein, wenn es dafür noch zu jung ist (P200).</summary>
    bool KindMitnehmen(int elternteil, int nummer, bool gezwungen = false) => false;

    // ---- Nur vom Gerüst ----
    /// <summary>Füllt eine neue Welt, zuerst mit den vorgefertigten Figuren, dann mit gewürfelten, bis so viele da sind. Der Spieler steht schon im Bestand und zählt mit.</summary>
    void FuelleWelt(int zahl);
}

// Was Thema 2 meldet
public sealed record Gestorben(int Wer, Todesart Art, string Ziel, Todesursache Ursache) : Meldung;
/// <param name="Schwere">1 leicht, 2 mittel, 3 schwer, 4 lebensgefährlich, wie die Stufen im Körper des Kletterers.</param>
public sealed record Verletzt(int Wer, DateOnly Bis, int Schwere) : Meldung;
public sealed record Genesen(int Wer) : Meldung;
/// <param name="NichtsDabei">Er ist von einer Reise einfach nicht heimgefahren.</param>
public sealed record Umgezogen(int Wer, string Von, string Nach, bool NichtsDabei = false) : Meldung;
public sealed record KoennenGestiegen(int Wer, Faehigkeit Faehigkeit, int Wert) : Meldung;
/// <summary>Von einer Verletzung oder Krankheit bleibt für immer etwas (P121). Ein Anlass, über das Klettern nachzudenken (P289).</summary>
public sealed record SchadenGeblieben(int Wer, Zustandsart Art, Stufe Stufe) : Meldung;
/// <summary>Jemand hatte einen Herzinfarkt oder Schlaganfall (P65).</summary>
public sealed record HerzOderSchlag(int Wer, Zustandsart Art) : Meldung;
/// <summary>Alle, die am 1. Januar 1963 da sind, stehen in der Welt, und jedes Thema hat seine Angaben angelegt. Kommt einmal, noch vor dem ersten Tag.</summary>
public sealed record WeltSteht : Meldung;
/// <summary>Ein Kind aus einer Kletterfamilie klettert jetzt selbst (P197).</summary>
public sealed record KindKlettert(int Wer, int Elternteil) : Meldung;
/// <summary>Er hat beschlossen umzuziehen (P205).</summary>
public sealed record UmzugBeschlossen(int Wer, string Nach, DateOnly Am) : Meldung;
