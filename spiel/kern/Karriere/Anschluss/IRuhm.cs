namespace MountainMaster.Kern.Karriere;

/// <summary>In welchem Abschnitt seiner Karriere jemand ist (P289 bis P291).</summary>
public enum Karrierestand : byte { Aktiv, Halbrente, Rente }

/// <summary>Was in der Chronik steht (P211).</summary>
public enum Chronikart : byte { Erstbesteigung, NeueRoute, ErsteImWinter, ErsterAllein, ErsteOhneFlasche, ErsteFrau, ErsterAusDemLand, Schnellste, Ueberschreitung, Direttissima, ErsteFrei, ErsterAlpinstil, Sammelziel, HoechsterPunkt, Juengster, Aeltester }

/// <summary>Eine Tour, die es noch nicht gibt: Was wäre sie wert?</summary>
/// <param name="NeueLinie">Eine Linie, die noch niemand gegangen ist.</param>
/// <param name="Weitere">Andere Gipfel auf derselben Linie.</param>
/// <param name="Gerade">Sie geht gerade durch die Wand.</param>
public sealed record Tourfrage(string Ziel, string Route, DateOnly Gipfeltag, int Leute, bool Expedition = false, int Hochtraeger = 0, bool Flaschen = false, Kletterstil Stil = Kletterstil.Ueblich, bool NeueLinie = false, IReadOnlyList<string>? Weitere = null, bool Gerade = false, int Fels = 0, int Eis = 0, double Hoehenmeter = 0);
/// <summary>Was eine Tour ungefähr bringt, wenn sie gelingt (P193, P316).</summary>
/// <param name="Erste">Womit sie die Ersten wären.</param>
/// <param name="SchonGemacht">Er hat diese Route schon, dann zählt sie nur mit einem neuen Rekord noch einmal.</param>
/// <param name="WandOffen">Durch diese Wand führt noch keine gerade Linie.</param>
public sealed record Tourwert(double Ansehen, double Ruhm, IReadOnlyList<Chronikart> Erste, bool SchonGemacht, bool WandOffen);

/// <param name="Wer">Alle Beteiligten nach Nummer. Leer bei allem vor 1963 von Leuten, die nicht im Bestand stehen, dann steht der Name in <paramref name="Name"/>.</param>
public sealed record Chronikeintrag(DateOnly Tag, Chronikart Art, string Ziel, string Route, IReadOnlyList<int> Wer, string Name = "")
{
    /// <summary>Das Jahr ist nur ungefähr bekannt, dann heißt es um 1910 (P211).</summary>
    public bool Ungefaehr { get; init; }
    /// <summary>Von allem vor 1963 steht nur das Jahr fest.</summary>
    public bool NurJahr => Tag.Year < Startregeln.ErstesJahr;
}

/// <summary>Wie eine Tour ausging, so wie es die Leute wissen (P32, P308).</summary>
public enum Tourausgang : byte { Oben, Umgekehrt, Verschwunden }

/// <summary>Eine Tour in der Chronik (P32). Jede steht darin, auch die, bei denen es nicht bis oben ging.</summary>
/// <param name="Tag">Der Gipfeltag, sonst der letzte Tag am Berg.</param>
/// <param name="Art">Rang der Expedition von 1 Belagerung bis 6 allein ohne Seil (P126).</param>
/// <param name="Oben">Wer ganz oben war oder die Route bis zu ihrem Ende geklettert ist.</param>
/// <param name="Dabei">Wer sonst noch im Team war.</param>
/// <param name="Tote">Wer von ihnen dort starb oder verschwand.</param>
/// <param name="Hoechster">Höchster Punkt in Metern, 0 wenn man ihn nicht weiß.</param>
/// <param name="Stunden">Stunden hinauf, 0 wenn man es nicht weiß.</param>
/// <param name="Wert">Was sie für das Ansehen wert war, vor dem Aufteilen im Team.</param>
public sealed record Toureintrag(DateOnly Tag, string Ziel, string Route, int Leiter, IReadOnlyList<int> Oben, IReadOnlyList<int> Dabei, IReadOnlyList<int> Tote, Tourausgang Ausgang, int Art, bool Expedition, bool Winter, bool Flaschen, bool Frei, bool Drama, double Hoechster, double Stunden, double Wert)
{
    /// <summary>Wer mit zum höchsten Punkt ging, auch wenn es nicht bis oben reichte.</summary>
    public IReadOnlyList<int> Gipfelteam { get; init; } = Array.Empty<int>();
    /// <summary>Wer von ihnen als Hochträger dabei war.</summary>
    public IReadOnlyList<int> Hochtraeger { get; init; } = Array.Empty<int>();
    /// <summary>So viele Bohrhaken haben sie gesetzt, bei fernen Expeditionen weiß man es nicht, dann 0.</summary>
    public double Bohrhaken { get; init; }
    /// <summary>War es eine Überschreitung (P316)? Die anderen Gipfel stehen in <see cref="Weitere"/>, bei einem einzelnen Berg ist die Liste leer.</summary>
    public bool Ueberschreitung { get; init; }
    public IReadOnlyList<string> Weitere { get; init; } = Array.Empty<string>();
    /// <summary>Wer gerettet werden musste, und wer ihm half.</summary>
    public IReadOnlyList<int> Gerettet { get; init; } = Array.Empty<int>();
    public IReadOnlyList<int> Retter { get; init; } = Array.Empty<int>();
    /// <summary>Welche Rollen jemand auf dieser Tour hatte (P32).</summary>
    public IReadOnlyList<Chronikrolle> Rollen(int wer)
    {
        var l = new List<Chronikrolle>(); if (!Oben.Contains(wer) && !Dabei.Contains(wer)) { if (Retter.Contains(wer)) l.Add(Chronikrolle.Retter); return l; }
        if (Leiter == wer) l.Add(Chronikrolle.Leiter); if (Gipfelteam.Contains(wer)) l.Add(Chronikrolle.Gipfelteam); if (Hochtraeger.Contains(wer)) l.Add(Chronikrolle.Hochtraeger); if (Retter.Contains(wer)) l.Add(Chronikrolle.Retter); if (l.Count == 0) l.Add(Chronikrolle.Team); return l;
    }
}
/// <summary>Als was jemand in der Chronik steht (P32).</summary>
public enum Chronikrolle : byte { Leiter, Gipfelteam, Hochtraeger, Team, Retter }

/// <summary>Eine Leistung, von der sein Ansehen kommt (P86).</summary>
/// <param name="Ansehen">Sein Anteil am Wert der Tour.</param>
/// <param name="Ruhm">Was die Öffentlichkeit davon hat, mit dem, was er daraus gemacht hat.</param>
/// <param name="FahrtNr">0 bei allem vor 1963.</param>
/// <param name="Route">Kennung der Route, bei einem Sammelziel die der Liste, bei etwas von vor 1963, das in keiner Routenliste steht, der Name der Tour.</param>
public sealed record Leistungseintrag(int Jahr, string Ziel, string Route, double Ansehen, double Ruhm, int FahrtNr, Leistungsart Art = Leistungsart.Tour);
/// <summary>Was für eine Leistung es war.</summary>
public enum Leistungsart : byte { Tour, NurImTeam, Versuch, Sammelziel, Frueher, Drama, Ehrung }

/// <summary>Eine Liste von Bergen, die jemand vollmacht (P127).</summary>
/// <param name="Id">Kennung wie in daten/ruhm.json, etwa achttausender.</param>
/// <param name="Fehlt">Was ihm noch fehlt, Kennungen der Berge.</param>
public sealed record Sammelstand(string Id, int Geschafft, int Alle, IReadOnlyList<string> Fehlt);

/// <summary>Wie bekannt er ist (P191).</summary>
public enum Bekanntheit : byte { Unbekannt, ImOrt, ImLand, Weltweit, Legende }

/// <summary>Wo jemand in der Szene steht (P34). Das ist nur eine Beschreibung vom Ansehen und hat keine eigenen Punkte.</summary>
public enum Szenestufe : byte { Unbekannt, Amateur, Angesehen, Star, Weltspitze, Legende }

/// <summary>Was ihm das Klettern noch wert ist (P289). Danach richtet sich, welche Ziele er sich aussucht.</summary>
public enum Einstellung : byte
{
    /// <summary>Er behält seinen Traum oder sucht sich einen neuen großen.</summary>
    VollDabei,
    /// <summary>Seine Ziele sind höchstens so gefährlich wie ein großes Projekt.</summary>
    Ruhiger,
    /// <summary>Am Berg nur noch so viel Gefahr wie beim Training. Was er noch vorhat, sagt <see cref="IRuhm.ZielInHalbrente"/>.</summary>
    Halbrente,
    Rente,
}
/// <summary>Was man für ein Lebenswerk bekommt (P212, P292).</summary>
public enum Ehrenart : byte { Keine, Preis, HallOfFame }
/// <summary>Jemand, der in der Hall of Fame steht (P211).</summary>
/// <param name="Nummer">0 bei den Toten von vor 1963, sie haben ein eigenes Profil unter ihrem Namen (<see cref="IRuhm.Altprofil"/>).</param>
/// <param name="Seit">Das Jahr, 1962 bei allen, die am Anfang schon drin waren.</param>
public sealed record Ehrenplatz(int Nummer, string Name, int Geboren, int? Gestorben, string Land, int Seit, double Lebenswerk);
/// <summary>Die Seite eines Toten aus der Zeit vor 1963, mit den Werten aus seiner besten Zeit (P211, P308).</summary>
/// <param name="Land">Kürzel wie am Kletterer, etwa GERMAN.</param>
/// <param name="Koennen">In der Reihenfolge der Fähigkeiten.</param>
/// <param name="Eigenschaften">Kürzel wie in daten/kuerzel.json.</param>
/// <param name="Tod">Woran und wo er starb, so weit man es weiß.</param>
public sealed record Altprofil(string Name, int Geboren, int Gestorben, string Land, string Heimat, Talentstufe Talent, Schwerpunkt Schwerpunkt, IReadOnlyList<int> Koennen, IReadOnlyList<string> Eigenschaften, TextRef Tod, double Lebenswerk, double Ruhm, IReadOnlyList<Chronikeintrag> Geschichte, IReadOnlyList<Leistungseintrag> Groesste);
/// <summary>Was nach einer Legende heißt (P191).</summary>
public enum Benanntes : byte { Schule, Strasse, Huette }

/// <summary>Der Rückblick auf eine ganze Karriere (P22, P280). Er zeigt nur, was wirklich passiert ist.</summary>
/// <param name="Groesste">Die größten Leistungen, höchstens zehn.</param>
/// <param name="Rekorde">Alles, was er als Erster gemacht hat.</param>
/// <param name="Partner">Mit wem er am meisten unterwegs war, das Häufigste zuerst, mit der Zahl der Touren.</param>
/// <param name="Rivalen">Gegen wen er etwas gutzumachen hatte.</param>
/// <param name="Mentoren">Wer ihm das Klettern beigebracht oder ihn gefördert hat (P273).</param>
/// <param name="Platz">Sein Platz in der Geschichte nach dem Lebenswerk, 1 ist der Größte. Alle zählen, auch die Toten von früher.</param>
/// <param name="Routennamen">Routen, die er als Erster kletterte, mit ihrem Namen.</param>
public sealed record Karriererueckblick(int Wer, DateOnly Von, DateOnly Bis, int Touren, int Gipfel, IReadOnlyList<Leistungseintrag> Groesste, IReadOnlyList<Chronikeintrag> Rekorde, IReadOnlyList<(int Wer, int Touren)> Partner, IReadOnlyList<int> Rivalen, int Gerettet, int Geholfen, int SchwerVerletzt,
    double Ansehen, double Ruhm, double Lebenswerk, Ehrenart Ehrung, int Platz, IReadOnlyList<string> Routennamen, IReadOnlyList<Benanntes> NachIhm, IReadOnlyList<int> Mentoren);
/// <summary>Ein Kind des Spielers, mit dem man weiterspielen kann (P199).</summary>
/// <param name="Wer">Seine Nummer in der Welt, 0 wenn es noch nicht klettert.</param>
/// <param name="Nummer">Das wievielte Kind es ist.</param>
public sealed record Nachfolger(int Nummer, int Wer, int Alter, bool Tochter);

/// <summary>Etwas, das man aus einer Tour noch machen kann (P191, P293, P294).</summary>
/// <param name="Erlaubt">Nein, wenn die Rechte beim Leiter liegen. Dann geht es nur gegen die Absprache, oder nach einem Jahr, wenn <paramref name="Rechte"/> erst der Leiter heißt.</param>
/// <param name="Tage">So viele Tage oder Abende kostet es, beim Film keine.</param>
/// <param name="Geld">Damit kann man ungefähr rechnen.</param>
/// <param name="Vorschuss">Das zahlt der Verlag oder Sender sofort.</param>
/// <param name="Ruhm">So viel Ruhm kommt dazu, wenn es normal läuft.</param>
public sealed record Vermarktungsweg(int FahrtNr, string Ziel, string Route, DateOnly Tag, Vermarktung Was, bool Erlaubt, Rechtestufe Rechte, double Tage, int Geld, int Vorschuss, double Ruhm);
/// <summary>Woran jemand gerade arbeitet.</summary>
/// <param name="Bis">An diesem Tag ist es fertig, nichts, wenn es am Spieler liegt.</param>
/// <param name="Fertig">Von 0 bis 1.</param>
/// <param name="VertragNr">Der Vertrag bei Verlag, Zeitung oder Sender, 0 ohne.</param>
/// <param name="Resttage">So viele Tage fehlen noch.</param>
public sealed record Vermarktungsarbeit(long Nr, int FahrtNr, string Ziel, Vermarktung Was, DateOnly Seit, DateOnly? Bis, double Fertig, int VertragNr, double Resttage)
{
    /// <summary>So viele Tage oder Abende steckt er insgesamt hinein, beim Film keine.</summary>
    public double Tage { get; init; }
}
/// <summary>Ein Buch oder ein Film über eine Tour in dieser Welt.</summary>
/// <param name="Ankommen">0,7 schlecht, 1 normal, 1,5 sehr gut, 3 ein Bestseller (P143).</param>
public sealed record Buchangabe(int Wer, int FahrtNr, string Ziel, DateOnly Tag, bool Film, TextRef Titel, double Ankommen, int Einnahmen);
/// <summary>Lesungen oder Vorführungen, die der Verlag noch verlangt (P254).</summary>
public sealed record Lesepflicht(int FahrtNr, string Ziel, bool Film, int Soll, int Gemacht, DateOnly Bis);

/// <summary>Worum es in einer Meldung geht (P194, P327).</summary>
public enum Newsart : byte { Rekord, Expedition, Tour, Vermisst, Unglueck, Gestorben, Aufgehoert, Comeback, Neuling, Gefunden, Ehrung, Land, Ausruestung, Medizin, Berichtigung, Buch, Privat, Streit }

/// <summary>Eine Meldung in der Zeitung der Szene (P194).</summary>
/// <param name="Text">Für den fertigen Satz <c>Ruhmtexte.Satz</c> nehmen, denn ein Name darin kann selbst ein Text sein.</param>
/// <param name="Wer">Zum Anklicken.</param>
/// <param name="Gross">Steht oben als Meldung, sonst darunter als Schlagzeile.</param>
public sealed record Zeitungsmeldung(DateOnly Tag, Newsart Art, TextRef Text, string Ziel, IReadOnlyList<int> Wer, bool Gross)
{
    /// <summary>Geht es in einer Zeile um mehrere Berge, stehen sie hier, sonst ist die Liste leer.</summary>
    public IReadOnlyList<string> Ziele { get; init; } = Array.Empty<string>();
}
/// <summary>Die Zeitungsseite eines Monats, das Wichtigste zuerst.</summary>
public sealed record Zeitungsausgabe(int Jahr, int Monat, IReadOnlyList<Zeitungsmeldung> Meldungen);

/// <summary>Wie eine Nachricht kommt (P194).</summary>
public enum Postweg : byte { Brief, Telegramm, Anruf, EMail }
public enum Postart : byte { Gestorben, Verletzt, Glueckwunsch, Geruecht, VonEinerTour, Sorge, Verlag, Privat, Streit }
/// <summary>Eine persönliche Nachricht an den Spieler. Zu entscheiden gibt es hier nichts, Einladungen und Angebote kommen als Fragen.</summary>
/// <param name="VonWem">0 bei der Familie.</param>
/// <param name="Ueber">Um wen es geht, sonst 0.</param>
/// <param name="Ziel">Um welchen Berg es geht, sonst leer. Bei einem Gerücht kann man von dort aus gleich selbst planen.</param>
public sealed record Nachricht(long Nr, DateOnly Tag, Postart Art, Postweg Weg, int VonWem, int Ueber, string Ziel, TextRef Text, bool Gelesen);

/// <summary>Anschluss von Thema 7, Ruhm (WM6.1 bis WM6.5): Ansehen in der Szene, Ruhm in der Öffentlichkeit, Chronik, News und Karriereende.</summary>
public interface IRuhm
{
    // ---- Fragen ----
    /// <summary>Was die Szene von ihm hält, die letzten Jahre zählen mehr (P32, P316).</summary>
    /// <summary>Was ihm diese Tour ungefähr bringt, nach dem, was man über den Berg weiß. Ändert nichts.</summary>
    Tourwert? WasWaereEsWert(int wer, Tourfrage t) => null;
    double Ansehen(int wer);
    /// <summary>Wie bekannt er in der Öffentlichkeit ist (P33).</summary>
    double Ruhm(int wer);
    /// <summary>Alles zusammen, was er je geleistet hat, ohne Rückgang.</summary>
    double Lebenswerk(int wer);
    Karrierestand Stand(int wer);
    /// <summary>So viele Tage dauert es, bis der Spieler von ihm hört: von engen Freunden mit Telegramm oder Anruf, von anderen mit einem Brief, ab 1996 noch am selben Tag (P194).</summary>
    int Nachrichtentage(int wer) => 0;
    /// <summary>Stand hier schon jemand oben? Ohne Route zählt der Gipfel, egal wie.</summary>
    bool SchonGeschafft(string ziel, string route = "");
    /// <summary>Bitte vom Thema Expeditionen: Eine Tour, die bisher keiner kannte, ist jetzt bekannt und zählt wie jede andere (P283).</summary>
    void TraegtNach(Fahrt f, Bergergebnis e) { }
    /// <summary>Die Geschichte eines Bergs, das Älteste zuerst.</summary>
    IReadOnlyList<Chronikeintrag> ChronikAm(string ziel);
    /// <summary>Die Rekorde einer Person, das Älteste zuerst.</summary>
    IReadOnlyList<Chronikeintrag> ChronikVon(int wer);
    /// <summary>Wie viele Einträge die Chronik hat. Der Spielstand darf nur mit ihr und den Leuten wachsen.</summary>
    int ChronikAnzahl { get; }
    /// <summary>Alle Touren seit 1963, die jemand gemacht hat, das Älteste zuerst (P32).</summary>
    /// <summary>Wo man einen Verschwundenen zuletzt gesehen hat (P308): Tag, Ziel, Route und Höhe, 0 wenn sie keiner weiß. Nichts, wenn er gefunden oder nie verschwunden ist.</summary>
    (DateOnly Tag, string Ziel, string Route, double Hoehe)? ZuletztGesehen(int wer) => null;
    IReadOnlyList<Toureintrag> TourenVon(int wer) => Array.Empty<Toureintrag>();
    /// <summary>Hat der Spieler von dieser Tour in der Zeitung gelesen (P194)? Danach richtet sich, was in der Geschichte eines anderen steht.</summary>
    bool KamInDieNews(Toureintrag t) => true;
    /// <summary>Alle Touren seit 1963 an diesem Berg, das Älteste zuerst.</summary>
    IReadOnlyList<Toureintrag> TourenAm(string ziel) => Array.Empty<Toureintrag>();
    /// <summary>Wie viele Seilschaften seit 1963 auf dieser Route waren. Danach richtet sich, was dort steckt (P337).</summary>
    int Begehungen(string ziel, string route) => 0;
    /// <summary>Wie viele Menschen an diesem Berg gestorben sind, auch vor 1963 (P257). 0, wenn man es nicht weiß.</summary>
    int ToteAm(string ziel) => 0;
    /// <summary>Wie eine Route in dieser Welt heißt (P211), leer wenn sie noch keinen Namen hat.</summary>
    string Routenname(string ziel, string route) => "";
    /// <summary>Nach wem eine Stelle am Berg in dieser Welt heißt (Merkliste 54), nur der Nachname, leer, solange sie nach ihrer Lage heißt.</summary>
    string Stellenname(string karte, int ort) => "";
    /// <summary>War der Spieler dort der Erste? Dann darf er ihr einen Namen geben, auch später noch.</summary>
    bool DarfBenennen(string ziel, string route) => false;
    /// <summary>Bitte: Die Route des Spielers heißt ab jetzt so. Gibt nein, wenn er nicht darf oder der Name leer oder zu lang ist.</summary>
    bool NenneRoute(string ziel, string route, string name) => false;
    /// <summary>Wovon sein Ansehen kommt, das Größte zuerst (P86).</summary>
    IReadOnlyList<Leistungseintrag> Leistungen(int wer) => Array.Empty<Leistungseintrag>();
    /// <summary>Wie weit er bei jeder Liste ist, bei der er etwas hat (P127).</summary>
    IReadOnlyList<Sammelstand> Sammlungen(int wer) => Array.Empty<Sammelstand>();
    Bekanntheit Bekannt(int wer) => Bekanntheit.Unbekannt;
    /// <summary>Wie viel die Leute auf ihn hören (P84): sein Ansehen, mit einer Ehrung mindestens das, was sie fürs Leben bringt (P292).</summary>
    double Gehoer(int wer) => Ansehen(wer);
    /// <summary>Was dort als Erstes auf dem Gipfel, auf der Route oder in diesem Stil noch niemand geschafft hat. Leer, wenn alles gemacht ist.</summary>
    IReadOnlyList<Chronikart> NochOffen(string ziel, string route = "") => Array.Empty<Chronikart>();

    // Karriereende (P22, P199, P289 bis P296)
    /// <summary>Nimmt er sich noch Neues vor? Nein, wenn er aufgehört hat oder es beschlossen hat und nur noch zu Ende bringt, was schon geplant ist (P291).</summary>
    bool PlantNochNeues(int wer) => Stand(wer) != Karrierestand.Rente;
    Einstellung Einstellung(int wer) => Stand(wer) switch { Karrierestand.Rente => Karriere.Einstellung.Rente, Karrierestand.Halbrente => Karriere.Einstellung.Halbrente, _ => Karriere.Einstellung.VollDabei };
    /// <summary>Vom Amateur bis zur Weltspitze.</summary>
    Szenestufe InDerSzene(int wer) => Szenestufe.Unbekannt;
    /// <summary>Die Punkte, nach denen er sich entscheidet, ob er noch will (P289). 0 und mehr heißt voll dabei.</summary>
    int Lust(int wer) => 0;
    /// <summary>Was er in Halbrente als Nächstes vorhat (P290), Nummer in daten/ziele.json. Nichts, wenn er nicht in Halbrente ist.</summary>
    /// <param name="schon">Wie viele solche Ziele er schon hinter sich hat, danach kommt das nächste.</param>
    int? ZielInHalbrente(int wer, int schon = 0) => null;
    Ehrenart Ehrung(int wer) => Ehrenart.Keine;
    /// <summary>Alle in der Hall of Fame, die Größten zuerst (P211).</summary>
    IReadOnlyList<Ehrenplatz> HallOfFame => Array.Empty<Ehrenplatz>();
    /// <summary>Das Profil eines Toten von vor 1963 nach seinem Namen, nichts wenn er keines hat.</summary>
    Altprofil? Altprofil(string name) => null;
    /// <summary>Was nach ihm benannt ist.</summary>
    IReadOnlyList<Benanntes> NachIhmBenannt(int wer) => Array.Empty<Benanntes>();
    /// <summary>Der Rückblick auf seine Karriere, jederzeit, auch nach dem Tod.</summary>
    Karriererueckblick? Rueckblick(int wer) => null;
    /// <summary>Die Kinder des Spielers ab 18, mit denen man weiterspielen kann, wenn er tot ist oder aufgehört hat.</summary>
    IReadOnlyList<Nachfolger> Nachfolger => Array.Empty<Nachfolger>();
    /// <summary>Bitte: Der Spieler hört auf. Danach geht es mit <c>Weiterspielen</c> weiter. Gibt nein, wenn er noch unterwegs ist.</summary>
    bool HoereAuf() => false;
    /// <summary>Mit Kindern findet er keinen Traum mehr, der ihm nicht zu gefährlich ist. Dann geht er in Halbrente (P269).</summary>
    void FindetKeinenTraum(int wer) { }

    // News und Post (P194)
    /// <summary>Alle Ausgaben der Zeitung, die der Spieler schon bekommen hat, die neueste zuletzt.</summary>
    IReadOnlyList<Zeitungsausgabe> Zeitung => Array.Empty<Zeitungsausgabe>();
    /// <summary>Alles, was die Zeitung je über diesen Berg gebracht hat, das Neueste zuletzt.</summary>
    IReadOnlyList<Zeitungsmeldung> NewsUeber(string ziel) => Array.Empty<Zeitungsmeldung>();
    /// <summary>Die persönliche Post des Spielers, das Neueste zuletzt.</summary>
    IReadOnlyList<Nachricht> Post => Array.Empty<Nachricht>();
    /// <summary>Bitte: Der Spieler hat diese Nachricht gelesen.</summary>
    void Gelesen(long postNr) { }

    // Vermarktung (P191, P253, P254, P293, P294)
    /// <summary>Was ein bekannter Name im Monat von allein bringt, also Werbung und Vorträge ohne neue Geschichte. Beim Spieler 0, er bucht selbst.</summary>
    double NameImMonat(int wer) => 0;
    /// <summary>Was er aus seinen Touren noch machen kann, die neueste Tour zuerst.</summary>
    IReadOnlyList<Vermarktungsweg> Vermarktungswege(int wer) => Array.Empty<Vermarktungsweg>();
    /// <summary>Woran er gerade arbeitet. In dieser Zeit fehlen ihm die Tage für Training und Touren.</summary>
    IReadOnlyList<Vermarktungsarbeit> Vermarktungsarbeiten(int wer) => Array.Empty<Vermarktungsarbeit>();
    /// <summary>Alle Bücher und Filme dieser Welt, oder nur seine.</summary>
    IReadOnlyList<Buchangabe> Buecher(int wer = 0) => Array.Empty<Buchangabe>();
    IReadOnlyList<Lesepflicht> Lesungen(int wer) => Array.Empty<Lesepflicht>();
    /// <summary>So viele Vorträge gehen in diesem Jahr noch.</summary>
    int AbendeFrei(int wer) => 0;
    /// <summary>Bitte des Spielers: Er fängt damit an. Die Tage legt er danach in den Kalender: interviews, vortrag, schreiben, lesung und firma. Gibt nein, wenn es nicht geht oder nicht erlaubt ist.</summary>
    bool BeginneVermarktung(int fahrtNr, Vermarktung was, bool gegenDieAbsprache = false) => false;
}

// Was Thema 7 meldet
public sealed record RekordGeschafft(Chronikeintrag Eintrag) : Meldung;
/// <param name="Ehrung">hall_of_fame oder preis.</param>
public sealed record Geehrt(int Wer, string Ehrung) : Meldung;
/// <summary>So bekannt war er noch nie (P191).</summary>
public sealed record BekannterGeworden(int Wer, Bekanntheit Stufe) : Meldung;
/// <summary>Der Spieler hat aufgehört oder ist tot, der Rückblick auf seine Karriere liegt bereit (P22).</summary>
public sealed record KarriereVorbei(int Wer) : Meldung;
public sealed record KarriereGeaendert(int Wer, Karrierestand Alt, Karrierestand Neu) : Meldung;
/// <summary>Er hat beschlossen aufzuhören. Was schon geplant ist, macht er noch mit, seine Ämter gibt er gleich ab (P291).</summary>
public sealed record WillAufhoeren(int Wer) : Meldung;
/// <summary>Eine Arbeit ist fertig, so viele Tage oder Abende hat sie gekostet.</summary>
public sealed record VermarktungFertig(int Wer, Vermarktung Was, double Tage) : Meldung;
/// <param name="Kennung">buch oder film, dahinter die Nummer der Fahrt.</param>
public sealed record BuchErschienen(int Wer, string Kennung) : Meldung;
/// <summary>Jemand, der verschwunden war, ist gefunden worden (P308).</summary>
/// <param name="Wer">0 bei jemandem, der schon vor 1963 verschwand, dann zählt der Name.</param>
/// <param name="VonWem">Wer ihn gefunden hat.</param>
/// <param name="WarOben">Man weiß jetzt, dass er oben war.</param>
/// <param name="WarErster">Damit war er der Erste, die Chronik ist berichtigt.</param>
public sealed record Gefunden(int Wer, string Name, string Ziel, int VonWem, DateOnly VermisstSeit, bool WarOben, bool WarErster) : Meldung;
/// <summary>Der Spieler hat Post bekommen (P194).</summary>
public sealed record PostDa(int VonWem, long Nr) : Meldung;
/// <summary>Eine neue Ausgabe der Zeitung liegt da (P194). Ist der Spieler unterwegs, kommt sie, wenn er wieder zuhause ist.</summary>
public sealed record ZeitungDa(int Jahr, int Monat) : Meldung;
