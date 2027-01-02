namespace MountainMaster.Kern.Karriere;

/// <summary>Eine Reise vom Wohnort zum ersten Tag des Anmarschs und wieder zurück (P73, P131).</summary>
/// <param name="TageHin">0, wenn man noch am selben Tag am Berg ist.</param>
/// <param name="Kosten">M für eine Person, hin und zurück, ohne Leben am Berg.</param>
/// <param name="Gehtage">Gehtage vom Ende der Straße bis zum Basislager, in eine Richtung (P74). Sie zählen schon als Tage am Berg.</param>
public sealed record Reiseweg(int TageHin, int TageZurueck, int Kosten, double Gehtage);

/// <summary>Womit man reist (P73).</summary>
public enum Reiseart : byte { Trampen, Motorrad, Auto, Bahn, Bus, Ueberlandbus, Schiff, Flugzeug }
public enum Fahrzeug : byte { Keins, Motorrad, KleinesAuto, GrossesAuto }

/// <summary>Eine Art, einmal von einem Ort zum anderen zu kommen (P73).</summary>
/// <param name="Preis">M für eine Person, einfache Strecke.</param>
/// <param name="Tage">In halben Reisetagen.</param>
/// <param name="Hafen">Bei einer Schiffsreise, wo man an Bord geht, sonst leer.</param>
public sealed record Reiseangebot(Reiseart Art, int Preis, double Tage, string Von, string Nach, string Hafen = "", string Zielhafen = "");

/// <summary>Was ein Kilo Fracht kostet und wie viele Tage sie unterwegs ist. Luftfracht kommt mit der Gruppe an.</summary>
public sealed record Frachtauskunft(double JeKg, int TageVon, int TageBis);

/// <summary>Der Weg vom Ende der Straße oder vom Flugplatz zum Basislager in diesem Jahr (P74).</summary>
/// <param name="Basislager">Leer, wenn der Berg in höchstens einem Tag von der Straße erreichbar ist.</param>
/// <param name="Gehtage">Reine Gehtage mit Trägern, in eine Richtung.</param>
/// <param name="Ruhetage">Pausen für die Höhe, wie ein gewöhnlicher Leiter sie plant (P171).</param>
/// <param name="Flug">Preis des ganzen Flugs dorthin, 0 zu Fuß. In eine Maschine passen vier Leute.</param>
/// <param name="Hubschrauber">Der Flug endet erst im Basislager.</param>
/// <param name="Tier">Welche Tragtiere man dort mieten kann (P349), nie, wenn der Weg über einen Gletscher führt.</param>
public sealed record Anmarschauskunft(string Basislager, string Start, double StartHoehe, double Hoehe, double Gehtage, int Ruhetage, int Flug = 0, bool Hubschrauber = false, Leiten.Tragtier Tier = Leiten.Tragtier.Keins);

/// <summary>Wie sicher eine Gegend gerade ist (P76).</summary>
public enum Unsicherheit : byte { Sicher, Schutzgeld, Unsicher, Krieg }
/// <summary>Was in einer unsicheren Gegend passieren kann (P76).</summary>
public enum Zwischenfallart : byte { Raub, Festgehalten, Entfuehrt, Ueberfall }

/// <summary>Die einfache Fahrt zu einem Berg, in Tagen und M.</summary>
public readonly record struct Wegangabe(double Tage, int Preis);
/// <summary>Der Weg zu einem Berg vom jetzigen und von einem neuen Wohnort aus.</summary>
public sealed record Umzugsweg(string Ziel, bool Naeher, Wegangabe Vorher, Wegangabe Nachher);

/// <summary>Ein Team, das gerade im Gebiet des Spielers ist (P116, P312).</summary>
/// <param name="AufDerKarte">Es klettert im selben Stück und wird mit derselben Uhr gerechnet wie er. Nein in einem Nachbarstück oder solange es noch unten wartet.</param>
/// <param name="Hilfsweg">So viele Stunden braucht es über den Übergang bis in sein Stück, 0 im selben Stück.</param>
public sealed record TeamInDerNaehe(Fahrt Fahrt, bool AufDerKarte, double Hilfsweg);

/// <summary>
/// Anschluss von Thema 1, Zeit (WM0.2 bis WM0.4). Es weiß, wie man wohin kommt und wann es dort gut ist, und rechnet, was am Berg geschieht, wenn der Spieler nicht dabei ist.
/// </summary>
public interface IZeit
{
    // ---- Fragen ----
    /// <summary>Der Weg dieser Person zu einem Ziel, mit den Preisen des Tages (P73, P74).</summary>
    Reiseweg Reise(int wer, string ziel, DateOnly tag);
    /// <summary>Die Monate mit gutem Wetter an diesem Ziel, von 1 bis 12 (P244).</summary>
    IReadOnlyList<int> GuteMonate(string ziel);
    /// <summary>So viele Tage braucht ein Team dort voraussichtlich, mit Anmarsch, Eingewöhnen, Reserve und Rückmarsch.</summary>
    int Bergtage(string ziel, Fahrtart art);
    /// <summary>Alle, die gerade an diesem Ziel sind.</summary>
    IReadOnlyList<Fahrt> WerIstAm(string ziel);

    /// <summary>Alle Arten, wie diese Person von zuhause dorthin kommt, das Billigste zuerst (P73). Gezählt wird bis zum ersten Tag des Anmarschs.</summary>
    /// <param name="leute">So viele fahren im selben Auto.</param>
    /// <summary>Die Großwetterlage, zu der dieser Berg gehört. Danach richten sich auch die Erdbeben.</summary>
    string Wetterlage(string ziel) => "";
    /// <summary>Diese Fahrt bricht heute am Berg ab und geht heim. Was bis heute geschah, gilt.</summary>
    void BrichAb(Fahrt f) { }
    IReadOnlyList<Reiseangebot> Reisearten(int wer, string ziel, DateOnly tag, Fahrzeug fahrzeug = Fahrzeug.Keins, int leute = 1);
    /// <summary>Was eine Person für die einfache Fahrt von einem Wohnort zum anderen zahlt, mit dem Zug und über See mit dem Flugzeug (P205). 0, wenn man es nicht weiß.</summary>
    int Fahrpreis(string von, string nach, DateOnly tag) => 0;
    /// <summary>Von einem Berg gleich zum nächsten, ohne heimzufahren (P226).</summary>
    IReadOnlyList<Reiseangebot> Weiterreise(string von, string nach, DateOnly tag);
    /// <summary>Was Fracht dorthin kostet und wann sie da ist (P73, P139).</summary>
    Frachtauskunft Fracht(int wer, string ziel, DateOnly tag, bool perSchiff);
    /// <summary>So viele kg darf jeder ohne Aufpreis mitnehmen (P132). Bei Trampen, Bahn und Bus ist es, was er tragen kann.</summary>
    double Freigepaeck(Reiseart art, double kannTragen, Fahrzeug fahrzeug = Fahrzeug.Keins, int leute = 1);
    /// <summary>Der Anmarsch in diesem Jahr (P74).</summary>
    /// <param name="fliegen">Bis zum Flugplatz oder Basislager fliegen, wenn es das dort schon gibt.</param>
    Anmarschauskunft Anmarsch(string ziel, int jahr, bool fliegen = false);
    /// <summary>Liegt dieses Ziel höchstens 250 km Fahrweg vom Wohnort (P73)?</summary>
    bool IstHausberg(int wer, string ziel);
    /// <summary>Alle Ziele in der Nähe des Wohnorts, die nächsten zuerst.</summary>
    IReadOnlyList<string> Hausberge(int wer);
    /// <summary>Wohnen die beiden höchstens 250 km auseinander? Dann lernen sie sich doppelt so leicht kennen.</summary>
    bool WohnenNah(int a, int b);
    /// <summary>Wie gut jeder Monat dort ist, Januar zuerst, der beste hat 100 (P244).</summary>
    IReadOnlyList<int> Monatswerte(string ziel);
    /// <summary>Wie sicher es dort an diesem Tag ist (P76). Träger kosten in einer unsicheren Gegend mit Krieg das Doppelte, und Hilfe kommt keine.</summary>
    Unsicherheit Sicherheit(string ziel, DateOnly tag);
    /// <summary>So viel Schutzgeld zahlt dort jeder, wenn er am Berg ankommt, sonst 0 (WM-LÜCKEN F24).</summary>
    int SchutzgeldDort(string ziel, DateOnly tag) => 0;
    /// <summary>Ist die Fahrt gerade in der Hand von Entführern (P131)?</summary>
    bool Entfuehrt(int fahrtNr);
    /// <summary>Alle Teams im Gebiet, in dem der Spieler gerade am Berg ist, auch die in den Nachbarstücken (P116, P312).</summary>
    IReadOnlyList<TeamInDerNaehe> InDerNaehe();

    /// <summary>Bergführer, die heute mit Kunden im selben Gebiet unterwegs sind wie der Spieler, auch in den Nachbarstücken (P90, Anfrage 37).</summary>
    IReadOnlyList<(int Wer, Fuehrung Tour)> FuehrerInDerNaehe() => Array.Empty<(int, Fuehrung)>();

    // ---- Bitten ----
    /// <summary>Diese Leute wurden auf der Fahrt gerettet oder haben anderen in Not geholfen. Sie sind bei der Arbeit entschuldigt, und was der Einsatz kostet, teilen sich die Geretteten (P79, P151).</summary>
    void Gerettet(Fahrt f, IReadOnlyList<int> leute, int kosten) { }
    /// <summary>Was auf dieser Fahrt zwischen den Leuten geschah: gerettet, zurückgelassen, um den Platz im Gipfelteam gebracht (Anfrage 57). 0 steht für jemanden, der nicht zur Fahrt gehört.</summary>
    void Anlaesse(Fahrt f, IReadOnlyList<Notfall.Berganlass> anlaesse) { }
    /// <summary>Bitte: Auf dieser Fahrt haben Lawinen jemanden erfasst, fern oder auf der Karte (REDWM 48). Gemeldet wird jede als <see cref="LawineAmBerg"/>. Muss vor <see cref="BeendeBerg"/> kommen.</summary>
    void Lawinen(Fahrt f, IReadOnlyList<Leiten.Tourlawine> fern) { }
    /// <summary>Der Berg, bei dem er gerade wohnt, weil er nach einer Tour nicht heimgefahren ist (P226), sonst leer. Alle Wege rechnen von dort.</summary>
    string WohntBei(int wer) => "";
    /// <summary>Bis wann er dort im Krankenhaus liegt (P192), null wenn er es nicht tut.</summary>
    DateOnly? ImKrankenhaus(int wer) => null;
    /// <summary>Er war dort geblieben und ist schon auf dem Heimweg: an diesem Tag ist er zuhause.</summary>
    DateOnly? HeimAm(int wer) => null;
    /// <summary>Bei welchem Verletzten er dort bleibt, 0 wenn bei niemandem.</summary>
    int WachtBei(int wer) => 0;
    void VerlasstKrankenhaus(int wer) { }
    /// <summary>Was ihn die Fahrt nach Hause kostet, nur hin, und wie lange sie dauert. Reicht sein Geld nicht, trampt er, wo das geht.</summary>
    (int Tage, int Kosten) Heimweg(int wer) => (0, 0);
    /// <summary>Er bleibt nach der Tour dort.</summary>
    void BleibeBei(int wer, string ziel) { }
    /// <summary>Er macht sich auf den Heimweg. Bis er da ist, zählt noch der alte Ort. Bezahlt ist die Fahrt da schon.</summary>
    void FahrHeim(int wer) { }
    /// <summary>
    /// Der Spieler betritt den Berg seiner laufenden Fahrt: Lädt die Karte, baut ihre Welt mit der Saat der Karriere und holt dazu, was andere dort zurückgelassen haben und wer gerade unterwegs ist (P115, P116).
    /// Noch einmal gerufen stellt es nur die Teams wieder dazu, etwa nachdem die Seite mit <see cref="Spielkern.BeginneMitAnderen"/> neu angefangen hat. Gibt nein, wenn die Karte auf diesem Rechner fehlt. Dann läuft die Fahrt wie bei allen anderen fern (P329).
    /// </summary>
    bool BetrittBerg();
    /// <summary>Der Spieler ist fertig: Alle auf der Karte klettern zu Ende, und was dort hängt, steht und an Spur liegt, bleibt in der Welt.</summary>
    void VerlaesstBerg();
    /// <summary>Der Spieler ist heil unten, hat es nicht geschafft und bleibt für einen neuen Versuch (WM-SEITEN). Was sie dabei gelernt haben, geht jetzt in die Welt.</summary>
    void NachVersuch() { }
    /// <summary>Zuhause einen Berg ansehen, um etwas zu planen (WM-SEITEN): lädt seine Karte mit den Routen dieser Welt, ohne dort zu sein. Nein, wenn es sie hier nicht gibt. Danach <see cref="Spielkern.VerlasseBerg"/>.</summary>
    bool ZeigeBerg(string ziel) => false;
    /// <summary>Liegt die Karte dieses Bergs auf diesem Rechner?</summary>
    bool HatKarte(string ziel) => false;
    /// <summary>Der Ordner seiner Karte, leer, wenn es keine gibt.</summary>
    string KarteVon(string ziel) => "";

    // ---- Womit der Spieler fährt (WM-BEHEBEN D) ----
    /// <summary>Was er für diese Fahrt wählen kann. null, wenn es nichts mehr zu wählen gibt. Ändert nichts.</summary>
    Reiseauskunft? Reisewege(Fahrt f) => null;
    /// <summary>Dasselbe für eine Fahrt, die erst geplant wird.</summary>
    Reiseauskunft? Reisewege(Reiseentwurf e) => null;
    /// <summary>Was er für diese Fahrt gewählt hat.</summary>
    Reisewahl Reisewahl(Fahrt f) => new();
    /// <summary>Er entscheidet sich um. Vor der Abreise geht alles, danach nur noch die Heimfahrt, bis sie beginnt. Leitet er, verschieben sich Ankunft und Heimkehr für alle.</summary>
    void WaehleReise(Fahrt f, Reisewahl wahl) { }
    /// <summary>Solange das gilt, rechnet <see cref="Reise"/> für den Spieler mit diesem Entwurf, und eine Fahrt, die jetzt geplant wird, übernimmt seine Wahl. Gespeichert wird es nicht.</summary>
    IDisposable? Entwirf(Reiseentwurf entwurf) => null;
    /// <summary>Was im Entwurf für dieses Ziel über den Nachschub steht, null ohne Entwurf oder ohne Angabe.</summary>
    bool? NachschubImEntwurf(string ziel) => null;
    /// <summary>Was ein Flug mit dem Kleinflugzeug in diesem Jahr kostet.</summary>
    int Kleinflugzeug(int jahr) => 0;
    /// <summary>Hat er die Reisetage gerade selbst geändert? Dann muss ihm das niemand melden.</summary>
    bool WaehltGerade => false;
    /// <summary>Wer nach einer Tour dort geblieben ist: womit er heimfahren kann. Leer, wenn er nicht dort ist oder schon fährt.</summary>
    IReadOnlyList<Reisezeile> Heimwege() => Array.Empty<Reisezeile>();
    void WaehleHeimweg(string id) { }
    /// <summary>Der Spieler zieht von einer Fahrt gleich zur nächsten weiter. Gibt, was er für die alte Heimfahrt schon bezahlt hat, null, wenn man es nicht weiß.</summary>
    int? ZiehtWeiter(int neu, int alt) => null;
    /// <summary>Der Spieler hat gesagt, dass er nach dieser Tour heimfährt, und weder bleibt noch weiterzieht.</summary>
    void WillHeim(Fahrt f) { }
    /// <summary>So viel mehr oder weniger als sonst kostet das übrige Gepäck des Spielers auf dieser Expedition, je nachdem, womit er fährt (P132, P139).</summary>
    int GepaeckMehr(int leiter, string ziel, DateOnly tag, double sonst, int leute = 1) => 0;
    /// <summary>Was es kostet, das Gepäck zum Berg fliegen zu lassen, und ob sie es tun (P158). null, wo das nicht geht.</summary>
    /// <param name="traeger">Was die Träger für den ganzen Weg kosten.</param>
    Materialflug? Materialflug(int leiter, string ziel, DateOnly tag, double kg, int traeger) => null;
    /// <summary>Womit jemand gleich von einem Berg zum nächsten fährt, wenn er es nicht anders will: nach Preis und Zeit, wie von zuhause.</summary>
    Reiseangebot? Weiterweg(int wer, string von, string nach, DateOnly tag) => Weiterreise(von, nach, tag).MinBy(a => a.Preis);
    /// <summary>Was die Reise eines Teilnehmers auf genau dieser Fahrt kostet, auch wenn er eben erst abgesprungen ist.</summary>
    int Reisekosten(Fahrt f, int wer) => Reise(wer, f.Ziel, f.Abreise).Kosten;
    /// <summary>Was er für die Heimfahrt schon gezahlt hat und zurückbekommt, wenn er dort bleibt. Nichts, wenn andere sie bezahlt haben.</summary>
    int HeimfahrtGezahlt(Fahrt f, int wer) => Heimweg(wer).Kosten;
    /// <summary>So viele Tage dauert dieser Weg zum Berg und zurück mit Pausen. Sie zählen schon zur Zeit am Berg.</summary>
    int Wegtage(Bergwegzeile b) => 0;
    /// <summary>Ist das Team des Spielers bis ins Basislager geflogen? Dann ist noch niemand an die Höhe gewöhnt.</summary>
    bool InsLagerGeflogen(Fahrt f) => false;
    /// <summary>Fliegt diese Gruppe ein Stück zum Berg? So hat es der Leiter gewählt.</summary>
    bool FliegtZumBerg(Fahrt f) => false;

    // ---- Nur für die Seiten ----
    /// <summary>Liegt zwischen diesem Berg und seinem Zuhause Meer, was die billigste Heimreise des Spielers kostet, sonst null. Dann kann er nicht trampen (P226).</summary>
    int? HeimUebersMeer(string ziel) => null;
    /// <summary>Die kleine Szene zu einer Reise des Spielers (P73, P158): womit und wie lange, was er unterwegs erlebt, und was sie aufhält. Leer, wenn er nicht unterwegs ist.</summary>
    IReadOnlyList<TextRef> Reiseszene(Fahrt f) => Array.Empty<TextRef>();
    /// <summary>Kann man am Ende der Straße zu diesem Berg auch Material, Medizin und Sauerstoff kaufen (P139)?</summary>
    bool GibtEsAllesZuKaufen(string ziel, int jahr) => false;
    /// <summary>Wo ein Wohnort auf der Karte liegt, nichts, wenn ihn die Liste nicht kennt.</summary>
    (double Breite, double Laenge)? Ortslage(string ort) => null;
    /// <summary>Was näher und was ferner rückt, wenn er dorthin zieht (Anfrage 103): zuerst die eigenen Ziele, danach die Berge mit den meisten Routen, je Richtung höchstens so viele.</summary>
    IReadOnlyList<Umzugsweg> WegeNachUmzug(int wer, string ort, IReadOnlyList<string> eigene, int hoechstens) => Array.Empty<Umzugsweg>();

    // ---- Bitten, nur vom Gerüst ----
    /// <summary>
    /// Diese Fahrt ist ab heute am Berg, rechne sie. Wie genau, entscheidet Thema 1 (fern nur je Etappe ein Wurf, P117). Wenn sie fertig ist, kommt <see cref="BeendeBerg"/>,
    /// heute oder an einem späteren Tag.
    /// </summary>
    void RechneBerg(Fahrt f);
    /// <summary>Der Spieler lässt seine Fahrt rechnen. Wer auf derselben Genehmigung auf ihn gewartet hat, wird jetzt auch gerechnet (P235).</summary>
    void RechneWartende() { }
    /// <summary>Der Rückmarsch ist vorbei. Meldet die Gipfel und gibt die Fahrt mit <see cref="Fahrten.VomBerg"/> ans Gerüst zurück. Für andere ruft es Thema 1 selbst, für den Spieler der Kern.</summary>
    void BeendeBerg(Fahrt f, Bergergebnis ergebnis);
}

// Was Thema 1 meldet
/// <summary>Wer nach einer Tour dort geblieben ist, ist wieder zuhause (P226).</summary>
public sealed record WiederDaheim(int Wer) : Meldung;
/// <summary>Was zwischen den Leuten dieser Fahrt am Berg geschah (Anfrage 57). Kommt vor <see cref="VomBergZurueck"/>. Vertrauen und Sympathie sind da schon eingetragen.</summary>
public sealed record AnlaesseAmBerg(Fahrt Fahrt, IReadOnlyList<Notfall.Berganlass> Alle) : Meldung;
/// <summary>Eine Lawine hat auf dieser Fahrt jemanden erfasst (AUFTRAG_LAWINEN, L5 Punkt 8). Muss vor <see cref="VomBergZurueck"/> kommen. PLATZHALTER: Meldet es noch niemand, nimmt Beziehungen an, dass der Leiter vorn ging.</summary>
/// <param name="Vorn">Wer vorn ging.</param>
/// <param name="Ausgeloest">Wer sie auslöste, 0 wenn sie von selbst oder von anderen kam.</param>
/// <param name="Gewarnt">Wer vorher gewarnt hat.</param>
/// <param name="Gang">Wie sie gingen: zusammen, seil, abstand oder einzeln.</param>
public sealed record LawineAmBerg(Fahrt Fahrt, DateOnly Am, int Stufe, int Vorn, int Ausgeloest, IReadOnlyList<int> Erfasst, IReadOnlyList<int> Darueber, IReadOnlyList<int> Gewarnt, string Gang = "") : Meldung;
/// <summary>Was der Spieler auf der Expedition in seiner freien Zeit im Basislager gemacht hat, in ganzen Tagen wie zuhause (P119, P254, Anfrage 54). Kommt vor <see cref="VomBergZurueck"/>.</summary>
public sealed record ImBasislager(Fahrt Fahrt, int Wer, double Geschrieben, double Trainiert) : Meldung;
/// <summary>Jemand war auf einem Gipfel. Kommt nach dem Rückmarsch, der Tag am Gipfel steht im Ergebnis.</summary>
public sealed record Gipfel(Fahrt Fahrt, Bergergebnis Ergebnis) : Meldung { public IReadOnlyList<int> Oben => Ergebnis.Oben; }
/// <summary>Eine andere Karte ist geladen (P312).</summary>
public sealed record KarteGewechselt(string Ordner) : Meldung;
/// <summary>Auf der Reise ist etwas dazwischengekommen, sie kommen einen halben Tag später an (P158). Nur für den Satz in der Reiseszene.</summary>
public sealed record Verspaetung(Fahrt Fahrt) : Meldung;
/// <summary>In einer unsicheren Gegend ist ihnen etwas passiert (P76).</summary>
/// <param name="Tote">Wer dabei gestorben ist.</param>
public sealed record Zwischenfall(Fahrt Fahrt, Zwischenfallart Art, IReadOnlyList<int> Tote) : Meldung;
/// <summary>Die Entführten sind frei und reisen heim (P131). Leer, wenn niemand überlebt hat.</summary>
public sealed record Freigekommen(Fahrt Fahrt, IReadOnlyList<int> Wer) : Meldung;
/// <summary>Zwei Teams wollen dasselbe als Erste (P285). Bei zusammen teilen sie es sich.</summary>
public sealed record KonkurrenzAmBerg(Fahrt A, Fahrt B, bool Zusammen) : Meldung;
/// <summary>Ein Team ist vorher oben gewesen, das andere wollte als Erstes hinauf (P116, P286).</summary>
public sealed record WarSchonJemandOben(Fahrt Fahrt, Fahrt Erste) : Meldung;
