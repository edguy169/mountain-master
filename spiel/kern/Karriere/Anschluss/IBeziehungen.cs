namespace MountainMaster.Kern.Karriere;

/// <summary>Wo sich zwei kennengelernt haben (P198, P305).</summary>
public enum Kennenlernort : byte { VonFrueher, Klettergarten, Huette, Verein, Tour, UeberFreunde, Beruf }

/// <summary>Was der Partner zu einer Fahrt sagt (P255, P257).</summary>
public enum Familienantwort : byte { KeinPartner, Einverstanden, Ungern, Streit }

/// <summary>Was zwei füreinander sind (P130). Es zählt der Schnitt aus beiden Richtungen und was sie zusammen erlebt haben.</summary>
public enum Freundschaft : byte { Fremd, Bekannter, Freund, EngerFreund, BesterFreund }

/// <summary>Was die Leute über jemanden als Partner am Berg sagen (P130). Ein schlechter Ruf schlägt jeden guten.</summary>
public enum Partnerruf : byte { Keiner, Zuverlaessig, GuterLeiter, Egoistisch, Ruecksichtslos, LaesstLeuteZurueck }

/// <summary>Wie jemand einen Platz, Gipfel oder Rekord verloren hat (P130).</summary>
public enum Verlorenart : byte { Fair, Umstritten, Unfair }

/// <summary>Alles, was zwei verbindet, in einem.</summary>
/// <param name="Rivale">Der andere ist sein Rivale, aus seiner Sicht.</param>
/// <param name="Touren">So viele Fahrten haben sie zusammen gemacht.</param>
public sealed record Verhaeltnis(Freundschaft Stufe, bool Familie, bool FesterSeilpartner, bool Teamkollege, bool Rivale, bool Paar, bool Mentor, bool Schuetzling, int Touren);

public enum Familienstand : byte { Allein, Zusammen, Verheiratet, Getrennt }

/// <summary>Was der Partner arbeitet und welchen Teil davon er gerade bekommt (P272). Klettert er selbst, führt Thema 6 seinen Lohn schon, dann ist der Beruf leer.</summary>
public sealed record Partnerarbeit(string Beruf, double Anteil);

/// <summary>Etwas, das 1963 kaum jemand für möglich hält (P195, P242).</summary>
public enum Wagnis : byte { OhneFlasche, Alpinstil, FreiKlettern, AchttausenderImWinter }

/// <summary>Für wen man offen ist (P198).</summary>
public enum Offen : byte { Niemand, Frauen, Maenner, Beide }

/// <summary>Was man mit seinem Partner klären kann (P201, P260, P261, P263, P265).</summary>
public enum Privatfrage : byte { Zusammenziehen, Heiraten, WirWollenEinKind, DochKeinKind, MutterArbeitetWieder, VaterBleibtZuhause, MutterBleibtZuhause, Trennen }

/// <summary>Was der Spieler von jemandem will, für die Frage, ob es gerade geht.</summary>
public enum Bitte : byte { Reden, Mentor, Treffen, Entschuldigen, Lehren }

/// <summary>Was dabei herauskam. Nein heißt, der andere will nicht, GehtNicht, dass es gerade gar nicht in Frage kommt.</summary>
public enum Privatantwort : byte { Ja, Nein, GehtNicht }

/// <summary>Woher das Geld für den Berg kommt (P259).</summary>
public enum Geldstufe : byte { HalbesErspartes = 1, GanzesErspartes, GeldFuersHaus, Kredit, KreditAufsHaus }

/// <summary>Was der Spieler über seinen Partner weiß.</summary>
/// <param name="Seit">Seit wann sie ein Paar sind.</param>
/// <param name="Wuensche">Was er sich wünscht, in Worten.</param>
public sealed record Partnerlage(int Nummer, DateOnly Seit, bool WohntMit, DateOnly? Verheiratet, bool WillKind, DateOnly? KindErwartet, IReadOnlyList<DateOnly> Kinder, bool Aussprache, IReadOnlyList<TextRef> Wuensche);

/// <summary>Die unfairen Tricks (P239).</summary>
public enum Trick : byte { PlanVerheimlichen, FalschesErzaehlen, GegenDieAbsprache, OpferBeschuldigen }

/// <summary>Was jemand über einen Berg gesagt hat (P238). Ob es stimmt, sagt das Spiel nicht.</summary>
/// <param name="Weiss">Weiß er überhaupt etwas?</param>
/// <param name="Von">So schwer soll die Linie mindestens sein, 0 ohne Angabe.</param>
/// <param name="Lebensgefaehrlich">Er warnt vor einer tödlichen Gefahr.</param>
/// <param name="WarSelbstDort">Dann gibt es eine Bergseite, von der er ein Bild haben könnte.</param>
public sealed record Bergerzaehlung(int Wer, bool Weiss, Leiten.Erzaehlt WieViel, double Von, double Bis, bool Lebensgefaehrlich, bool WarSelbstDort);

/// <summary>Was jemand sagt, wenn man ihn nach seinen Plänen fragt (P240). Ohne Ziel ist er ausgewichen.</summary>
public sealed record Planauskunft(bool SagtEtwas, string Ziel);

/// <summary>Was jemand von einer Fähigkeit eines anderen weiß (P305). Der echte Wert liegt fast immer dazwischen.</summary>
public readonly record struct Einschaetzung(int Von, int Bis) { public double Mitte => (Von + Bis) / 2.0; public bool Genau => Von == Bis; }

/// <summary>Eine Zeile aus dem Leben des Spielers mit anderen: wen er kennengelernt hat, wer sauer ist, wer heiratet.</summary>
public sealed record Tagebuchzeile(DateOnly Tag, int Wer, TextRef Text);

/// <summary>Warum man nicht zusammen wegfahren kann.</summary>
public enum Wegfahrtnein : byte { Keins, Allein, SchonVerplant, DuHastTour, PartnerHatTour, KeinUrlaub, ZuTeuer }
/// <param name="Urlaubstage">So viele Arbeitstage fallen hinein.</param>
public sealed record Wegfahrt(Wegfahrtnein Nein, int Kosten, int Urlaubstage);

/// <summary>Anschluss von Thema 3, Beziehungen (WM2.1, WM2.2, WM5.5, WM5.6, WM4.5): wer wen kennt und mag, Familie und Mentor.</summary>
public interface IBeziehungen
{
    // ---- Fragen ----
    /// <summary>Wie sehr <paramref name="wer"/> dem anderen vertraut, 0 bis 100. Bei Fremden der Grundwert 50 (P48).</summary>
    double Vertrauen(int wer, int zu);
    double Sympathie(int wer, int zu);
    bool Kennt(int wer, int zu);
    /// <summary>Hat er Partner oder Kinder, die nur als Name da sind? Spielt man mit ihm weiter, fallen sie weg, und das erfährt man vorher.</summary>
    bool FaengtPrivatNeuAn(int wer) => false;
    /// <summary>Alle Lebenden, die er kennt, nach Nummer.</summary>
    IReadOnlyList<int> Bekannte(int wer);
    /// <summary>Lebt er mit jemandem zusammen oder ist er verheiratet? Der Partner muss nicht klettern.</summary>
    bool HatPartner(int wer);
    /// <summary>Kinder, die noch zuhause leben.</summary>
    int Kinder(int wer);
    /// <summary>Was die Familie dazu sagt, wenn er in dieser Zeit weg ist (P255). Eine reine Frage, gestritten wird erst, wenn er wirklich fährt. Ohne Ziel geht es nur ums Wegsein.</summary>
    Familienantwort WasSagtDieFamilie(int wer, string ziel, DateOnly von, DateOnly bis);
    /// <summary>Die Nummer seines Mentors oder nichts (P273).</summary>
    int? Mentor(int wer);
    /// <summary>Allein, fest zusammen, verheiratet oder getrennt (P196). Fest zusammen heißt nicht, dass sie zusammenwohnen, das sagt <see cref="HatPartner"/>.</summary>
    Familienstand Stand(int wer) => HatPartner(wer) ? Familienstand.Verheiratet : Familienstand.Allein;
    /// <summary>Die Nummer des Partners, 0 ohne oder wenn er nur ein Name ist.</summary>
    int PartnerNummer(int wer) => 0;
    /// <summary>Was der Partner zum gemeinsamen Konto beiträgt (P272), nichts ohne gemeinsamen Haushalt.</summary>
    Partnerarbeit? Partnerarbeit(int wer) => null;
    /// <summary>Bei wem das gemeinsame Konto geführt wird, 0 wenn er sein eigenes hat. Nur wer nicht klettert, hat keines (P201).</summary>
    int KontoBei(int wer) => 0;
    /// <summary>Bleibt er gerade bei den Kindern oder ist sie in der Babypause? Dann gibt es keinen Lohn (P201, P263).</summary>
    bool BleibtZuhause(int wer) => false;
    /// <summary>Wann seine Kinder geboren sind, auch wenn sie nach einer Trennung beim anderen leben.</summary>
    IReadOnlyList<DateOnly> KinderVon(int wer) => Array.Empty<DateOnly>();
    /// <summary>Bis zu diesem Tag macht sie Pause, weil sie ein Kind bekommt oder gerade bekommen hat (P201).</summary>
    DateOnly? Babypause(int wer) => null;
    /// <summary>In der Babypause geht erst ab drei Monaten nach der Geburt wieder Leichtes, Klettergarten und Ausdauer.</summary>
    bool DarfUeben(int wer, bool leicht) => true;
    /// <summary>Alles, was der Spieler über seinen Partner weiß, nichts ohne Partner.</summary>
    Partnerlage? Partner => null;
    /// <summary>Käme der Partner mit, wenn er in diesen Ort zieht (P266)? Ohne Partner immer ja.</summary>
    bool ZiehtMit(int wer, string ort) => true;
    /// <summary>Bis zu welcher Stufe der Partner beim gemeinsamen Geld mitmacht, 5 ohne gemeinsames Konto (P259).</summary>
    int GeldGrenze(int wer, bool lebenstraum) => 5;
    /// <summary>Hält er das für machbar (P195, P242)? Der Leiter muss visionär sein, die anderen müssen ihm vertrauen. Der Spieler zählt immer als visionär.</summary>
    /// <param name="wert">Höhe in Metern, beim freien Klettern der Schwierigkeitswert.</param>
    bool HaeltFuerMoeglich(int wer, int leiter, Wagnis was, double wert) => true;
    /// <summary>Alle seine Mentoren. Aus der Kindheit können es mehrere sein (P188).</summary>
    IReadOnlyList<int> Mentoren(int wer) => Mentor(wer) is { } m ? new[] { m } : Array.Empty<int>();
    IReadOnlyList<int> Schuetzlinge(int mentor) => Array.Empty<int>();
    /// <summary>Würde der eine Mentor des anderen, ist er der Typ dafür, hat er Zeit und kann er genug (P273)?</summary>
    bool WuerdeMentor(int mentor, int schueler) => false;
    /// <summary>Würde er das tun (P240)? Gerechnet, nicht gewürfelt: die Versuchung gegen seinen Anstand und die Schwere des Tricks.</summary>
    /// <param name="gross">Es geht um ein großes Projekt von ihm. Bei kleineren Touren lohnt es sich kaum.</param>
    bool WuerdeTricksen(int wer, Trick was, int gegen, bool lebenstraum, bool anderer = true, bool gross = true) => false;
    /// <summary>Was die beiden füreinander sind (P130).</summary>
    Verhaeltnis WieStehen(int wer, int zu) => new(Kennt(wer, zu) ? Freundschaft.Bekannter : Freundschaft.Fremd, false, false, false, false, false, false, false, 0);
    /// <summary>Alle, mit denen er mindestens so gut befreundet ist, nach Nummer.</summary>
    IReadOnlyList<int> Freunde(int wer, Freundschaft ab = Freundschaft.Freund) => Array.Empty<int>();
    /// <summary>Gegen wen er etwas gutzumachen hat, weil er schon oft genug gegen ihn verloren hat (P130).</summary>
    IReadOnlyList<int> Rivalen(int wer) => Array.Empty<int>();
    /// <summary>Was man über ihn als Partner sagt. Kennen tut es nur, wer <see cref="KenntRuf"/> sagt.</summary>
    Partnerruf Ruf(int wer) => Partnerruf.Keiner;
    /// <summary>Hat er gehört, was man über den anderen als Partner sagt? Ab Ansehen 300 weiß es die ganze Szene.</summary>
    bool KenntRuf(int wer, int ueber) => false;
    /// <summary>Wie gut er den anderen einschätzt (P305), aus gemeinsamen Touren und bekannten Taten. Wer Leute einlädt oder Rollen vergibt, rechnet mit der Mitte und kann sich also irren.</summary>
    Einschaetzung Schaetzt(int wer, int wen, Faehigkeit f) => new(1, 10);
    /// <summary>Die Eigenschaften und Vorlieben, die er vom anderen kennt, bei ihren Kennungen (P305).</summary>
    IReadOnlyList<string> KenntZuege(int wer, int wen) => Array.Empty<string>();
    /// <summary>Was der Spieler von jemandem hält und umgekehrt, in Worten statt Zahlen (P48).</summary>
    IReadOnlyList<TextRef> InWorten(int wer, int zu) => Array.Empty<TextRef>();
    /// <summary>Sie sind ohne Gipfel zurück. War es das Wetter, schweißt das ein wenig zusammen. War zu spät oder zu knapp geplant, nehmen sie es dem Leiter übel (P94).</summary>
    /// <summary>Bitte: Auf einer Führung sind Kunden gestorben (Anfrage 115). Ein Bergführer entscheidet allein, deshalb zählt es für seinen Ruf wie schlechte Führung.</summary>
    void KundenTot(int fuehrer, int tote, string ziel) { }
    /// <summary>Der Leiter hat einen Hochträger entdeckt, und der ist ihm dankbar.</summary>
    void HatEntdeckt(int leiter, int wer) { }
    /// <summary>Was sich beim Spieler mit anderen Leuten getan hat, das Neueste zuletzt.</summary>
    IReadOnlyList<Tagebuchzeile> Tagebuch => Array.Empty<Tagebuchzeile>();
    /// <summary>Wie nah einer dem Spieler steht, in einem Wort für die Bedingungen der Texte: partner, rivale, mentor, schuetzling, familie, bester, eng, freund, bekannt oder fremd. Leer ohne Spieler.</summary>
    string Naehe(int wer) => "";
    /// <summary>So viel vom gemeinsamen Konto darf der Spieler für diese Fahrt nehmen, nichts ohne Abmachung (P259).</summary>
    int? FuerDieFahrt(int wer, int fahrtNr) => null;
    /// <summary>Lässt er sich vom Spieler etwas sagen? Dafür muss er ihm so vertrauen wie ein Leiter dem Mentor, der ein Wort einlegt (P273).</summary>
    bool HoertAufDenSpieler(int wer) => false;
    /// <summary>Ein gutes Gespräch zwischen dem Spieler und ihm, es zählt für beide wie eins am Berg.</summary>
    void Redet(int wer) { }
    /// <summary>Er nimmt dem anderen etwas übel, so viel wie einen Platz, den er ihm weggenommen hat.</summary>
    void NimmtEsUebel(int wer, int wem) { }
    /// <summary>Zöge der Partner mit in ein Zelt (P264)? Beim Spieler steht die Antwort danach im Tagebuch.</summary>
    bool KommtInsZelt(int wer) => true;

    /// <summary>Warum der Spieler ihn darum gerade nicht bitten kann, sonst nichts. Ob er Ja sagt, steht hier nicht (WM-SEITEN Teil C).</summary>
    TextRef? Hindernis(Bitte was, int wen) => null;
    /// <summary>Dasselbe für das, was er mit seinem Partner klärt.</summary>
    TextRef? Hindernis(Privatfrage was) => null;
    /// <summary>Warum er mit dem Partner in dieser Zeit nicht wegfahren kann, sonst nichts.</summary>
    TextRef? HindernisUrlaub(DateOnly von, int tage, bool mitKindern) => null;
    /// <summary>So viel M kostet das Wegfahren ohne Berg.</summary>
    int Urlaubskosten(int tage, bool mitKindern) => 0;
    // Nur für die Seiten
    /// <summary>Mit wem der Spieler sich gerade trifft, 0 ohne, und was man dabei machen kann.</summary>
    int Schwarm => 0;
    IReadOnlyCollection<string> Unternehmungen => Array.Empty<string>();
    /// <summary>Was es kostet, mit dem Partner wegzufahren, und warum es nicht geht (Anfrage 104). Danach <see cref="FahrtZusammenWeg"/>.</summary>
    Wegfahrt Wegfahren(DateOnly von, int tage, bool mitKindern, string ziel) => new(Wegfahrtnein.Allein, 0, 0);
    /// <summary>Seit wann einer der Mentor des anderen ist, nichts, wenn es niemand mehr genau weiß (Anfrage 105).</summary>
    DateOnly? MentorSeit(int mentor, int schueler) => null;

    // ---- Bitten ----
    /// <summary>Etwas, das der Spieler wissen soll und das nicht in der Zeitung oder Post steht, kommt ins Tagebuch. Ohne Person ist <paramref name="wer"/> 0.</summary>
    void Notiere(int wer, TextRef text) { }
    /// <summary>Etwas, das schon vorher war, etwa der Tod am Berg. Es steht an seinem Tag.</summary>
    void NotiereAm(DateOnly tag, int wer, TextRef text) => Notiere(wer, text);
    /// <summary>Der Spieler plant eine Expedition, die so viel vom gemeinsamen Geld braucht. Macht der Partner da nicht mit, fragt er vorher (P259).</summary>
    void WillGemeinsamesGeld(int fahrtNr, int kosten, Geldstufe stufe, bool lebenstraum) { }
    /// <summary>Zwei lernen sich kennen, auf beiden Seiten. Kennen sie sich schon, passiert nichts.</summary>
    void LerntKennen(int a, int b, Kennenlernort wo);
    /// <summary>Etwas zwischen zweien hat sich geändert, so wie es <paramref name="wer"/> sieht. Für die andere Richtung noch einmal rufen.</summary>
    void Aendere(int wer, int zu, double vertrauen, double sympathie);
    /// <summary>Er hat Zeit mit seiner Familie oder mit Freunden verbracht, in ganzen freien Tagen.</summary>
    void ZeitZusammen(int wer, double tage);
    /// <summary>Er entschuldigt sich beim anderen (P119). Ab Vertrauen 40 nimmt der es an, sonst geht es erst nach einer Woche wieder.</summary>
    bool Entschuldige(int wer, int bei) => false;
    /// <summary>Für wen der Spieler offen ist (P198). Kann er jederzeit ändern.</summary>
    Offen OffenFuer { get => Offen.Niemand; set { } }
    /// <summary>Der Spieler fragt einen befreundeten Kletterer nach einem Treffen (P198). Nein kostet nichts, danach geht es erst nach einem Jahr wieder.</summary>
    Privatantwort FragtNachTreffen(int wen) => Privatantwort.GehtNicht;
    /// <summary>Der Spieler klärt etwas mit seinem Partner.</summary>
    Privatantwort Frage(Privatfrage was) => Privatantwort.GehtNicht;
    /// <summary>Er fährt mit dem Partner oder der ganzen Familie weg, ohne zu klettern (P306). Gibt nein, wenn Zeit, Urlaub oder Geld fehlen.</summary>
    /// <param name="ziel">Wohin, wenn es ein Berg der Welt ist. Dann kommen die Kosten der Reise dazu.</param>
    bool FahrtZusammenWeg(DateOnly von, int tage, bool mitKindern = true, string ziel = "") => false;
    /// <summary>Er nimmt gemeinsames Geld für den Berg (P259). Heimlich fällt es am Monatsende auf. Gibt nein, wenn der Partner für das Haus nicht unterschreibt.</summary>
    bool NimmtGemeinsamesGeld(int wer, Geldstufe stufe, bool lebenstraum, bool heimlich = false) => true;
    /// <summary>Der Spieler fragt jemanden, ob er sein Mentor wird (P273). Bei Ja planen sie gleich eine Probetour, und wenn sie klappt, ist er es.</summary>
    Privatantwort FragtMentor(int wen) => Privatantwort.GehtNicht;
    /// <summary>Der Spieler bietet jemandem an, sein Mentor zu werden. Das geht nach einer gemeinsamen Tour (P273).</summary>
    Privatantwort BietetMentor(int wen) => Privatantwort.GehtNicht;
    /// <summary>Darf er ihn fragen (P84)? Man kennt sich, ein gemeinsamer Bekannter vertraut ihm, oder sein Ansehen reicht.</summary>
    bool DarfFragen(int wer, int wen) => Kennt(wer, wen);
    /// <summary>Wer jemanden nach einem Berg oder einem Bild fragt, verrät, dass er dort etwas vorhat (P223).</summary>
    void VerraetPlan(int wer, int wessen, string ziel) { }
    /// <summary>Die eigene Figur würde so etwas nie tun (P240). Tut der Spieler es trotzdem, kostet es sie Verfassung.</summary>
    bool NieMeineArt(Trick was, int gegen, string ziel = "") => false;
    /// <summary>Er redet sofort, wenn er von etwas Unfairem oder Verbotenem weiß (P239).</summary>
    bool RedetSofort(int wer) => false;
    /// <summary>Er hat am Berg gegen die Absprache gehandelt (P239). Der andere war dabei und weiß es: Er stellt ihn zur Rede.</summary>
    void BrichtAbsprache(int wer, int gegen, int fahrtNr, double mal = 1) => HaeltWort(wer, gegen, false, fahrtNr, mal);
    /// <summary>Er legt beim Leiter dieser Fahrt ein Wort für seinen Schützling ein. Gibt ja, wenn der ihn mitnimmt.</summary>
    bool LegtWortEin(int mentor, int schueler, int fahrtNr) => false;
    /// <summary>Er hört auf, jemandes Mentor oder Schützling zu sein.</summary>
    void BeendeMentor(int mentor, int schueler) { }
    /// <summary>Er fragt jemanden nach einer Linie an einem Berg (P238). Damit verrät er, dass er dort etwas vorhat.</summary>
    /// <param name="imTausch">Er nimmt ihn mit oder erzählt ihm dafür etwas über ein anderes Ziel.</param>
    Bergerzaehlung FragtNachBerg(int wer, int gefragt, string ziel, string linie, bool imTausch = false) => new(gefragt, false, Leiten.Erzaehlt.Nichts, 0, 0, false, false);
    Planauskunft FragtNachPlan(int wer, int gefragt) => new(false, "");
    /// <summary>Er erzählt jemandem etwas Schlechtes über einen Dritten, wahr oder erfunden (P240).</summary>
    void ErzaehltUeber(int wer, int an, int ueber, bool wahr) { }
    /// <summary>Er hat getrickst, und außer ihm wissen es nur diese Leute (P239). Irgendwann kommt es heraus.</summary>
    void MerkeTrick(int wer, int gegen, Trick was, IReadOnlyList<int> mitwisser, int fahrtNr = 0, bool fastGestorben = false) { }
    /// <summary>Er hat ihm gegenüber sein Wort gehalten oder gebrochen (P130). Hat der andere etwas davon gehabt oder ist es gut gegangen, sagt man es mit <paramref name="mal"/>.</summary>
    void HaeltWort(int wer, int gegen, bool gehalten, int fahrtNr = 0, double mal = 1) { }
    /// <summary>Er hat einen Platz, Gipfel oder Rekord an den anderen verloren (P130). Nach vier fairen oder zwei unfairen Niederlagen ist der sein Rivale.</summary>
    void VerliertGegen(int wer, int gegen, Verlorenart wie, bool wichtig = true) { }
    /// <summary>Die beiden sind verwandt (P203).</summary>
    void SindVerwandt(int a, int b) { }
}

// Was Thema 3 meldet
public sealed record Kennengelernt(int A, int B, Kennenlernort Wo) : Meldung;
/// <summary>Eine Freundschaft ist zu Ende, oder einer kann den anderen nicht mehr sehen.</summary>
public sealed record Zerstritten(int A, int B) : Meldung;
/// <summary>Aus Bekannten sind Freunde geworden, aus Freunden enge und so weiter, oder umgekehrt (P130).</summary>
public sealed record FreundschaftGeaendert(int A, int B, Freundschaft Alt, Freundschaft Neu) : Meldung;
/// <summary>Er hat jetzt so oft gegen den anderen verloren, dass der sein Rivale ist (P130).</summary>
public sealed record RivaleGeworden(int Wer, int Gegen) : Meldung;
/// <param name="Partner">Nummer des Partners, 0 wenn er nicht klettert und nicht im Bestand steht.</param>
public sealed record Zusammengekommen(int Wer, int Partner) : Meldung;
/// <summary>Sie wohnen jetzt ohne Trauschein zusammen und haben ein gemeinsames Konto (P260).</summary>
public sealed record Zusammengezogen(int Wer, int Partner) : Meldung;
/// <summary>Wer arbeitet und wer bei den Kindern bleibt, hat sich geändert (P263).</summary>
public sealed record HaushaltGeaendert(int Wer) : Meldung;
public sealed record Geheiratet(int Wer, int Partner) : Meldung;
/// <param name="Nummer">Das wievielte Kind es ist.</param>
/// <param name="Anderer">Der andere Elternteil, wenn er auch in der Welt steht.</param>
/// <param name="Zweiter">Beide Eltern klettern, und das hier ist die Meldung für den anderen. Es ist dasselbe Kind.</param>
public sealed record KindGeboren(int Elternteil, int Nummer, bool Zweiter = false, int Anderer = 0) : Meldung;
public sealed record Getrennt(int Wer, int Partner) : Meldung;
/// <summary>Er ist wieder allein, egal wie: getrennt, geschieden oder verwitwet. Kommt für jeden der beiden, der in der Welt steht. Alles, was nur wegen des Partners da war, endet hier.</summary>
/// <param name="Partner">0, wenn der Partner nur ein Name war.</param>
/// <param name="Tot">Der Partner ist gestorben.</param>
/// <param name="Fahrten">Geplante Fahrten, auf die der Partner nur als Begleitung mitgekommen wäre.</param>
public sealed record PartnerWeg(int Wer, int Partner, bool Tot, IReadOnlyList<int> Fahrten) : Meldung;
/// <summary>Er weiß jetzt, dass der andere dort etwas vorhat (P238).</summary>
public sealed record PlanVerraten(int Wer, int An, string Ziel) : Meldung;
/// <summary>Ein Trick ist herausgekommen (P239).</summary>
public sealed record TrickAufgeflogen(int Wer, int Gegen, Trick Was, int FahrtNr) : Meldung;
public sealed record MentorZuEnde(int Schueler, int Mentor) : Meldung;
public sealed record MentorGefunden(int Schueler, int Mentor) : Meldung;
/// <summary>Jemand hat eine Absprache gebrochen (P238).</summary>
public sealed record AbspracheGebrochen(int Wer, int Gegen, int FahrtNr) : Meldung;
