namespace MountainMaster.Kern.Karriere;

public enum Zahlgrund : byte { Reise, Ausruestung, Genehmigung, Traeger, Essen, Wohnen, Rettung, Familie, Umzug, Lernen, Sonstiges, Fahrzeug, Kreditrate, Versicherung, Wetter, Nachschub }
public enum Einnahme : byte { Lohn, Verein, Firma, Stiftung, Foerderer, Buch, Vortrag, Film, Fuehren, Verkauf, Sonstiges, Presse, Werbung, Kredit, Familie, Zurueck, Erbe }
/// <summary>Woher Geld für eine Fahrt kommt (P142 bis P157).</summary>
public enum Geberart : byte { Firma, Stiftung, Foerderer, Verein, Staat, Verlag, Sender }

/// <summary>Warum jemand einen Beruf nicht anfangen kann (P228, P300).</summary>
public enum Berufshindernis : byte { Keins, ZuJung, KannZuWenig, GibtEsHierNicht, KeinAbitur, KannNichtDavonLeben, Staatskader, NochNichtAnerkannt }
public enum Berufsgrund : byte { VomKletternLeben, Bergfuehrer, MehrFreieTage, GeldReichtNicht }
/// <param name="Beruf">Kennung des Berufs, den er nähme.</param>
public sealed record Berufsrat(string Beruf, Berufsgrund Grund);

/// <summary>Eine geführte Tour (P90).</summary>
/// <param name="Von">Der erste Tag.</param>
/// <param name="Ziel">Kennung des Bergs, leer beim Skikurs.</param>
/// <param name="Stufe">Schwerste Stelle.</param>
/// <param name="Kunden">Ihre Namen. Sie stehen nur im Eintrag der Tour und in keinem Bekanntenkreis.</param>
/// <param name="KundenKoennen">Ihr Können bei dem, was die Tour verlangt.</param>
public sealed record Fuehrung(DateOnly Von, int Tage, string Ziel, int Stufe, IReadOnlyList<string> Kunden, int KundenKoennen) { public bool Skikurs => Ziel.Length == 0; }

/// <param name="Was">Name des Grundes, aus <see cref="Zahlgrund"/> oder <see cref="Einnahme"/>.</param>
/// <param name="Betrag">Unter null ist ausgegeben.</param>
public sealed record Buchung(DateOnly Tag, string Was, int Betrag);

/// <summary>Was unangekündigtes Fehlen nach sich zieht (P79).</summary>
public enum Fehlfolge : byte { NurDerLohn, Spruch, Verwarnung, Kuendigung }

public enum Wohnung : byte { Camping, Klein, Gross, Haus }
/// <summary>Food and Lifestyle (P137).</summary>
public enum Lebensart : byte { Sparsam, Normal, Gut }

/// <summary>Wie jemand wohnt und lebt und was es im Monat kostet (P137, P202).</summary>
/// <param name="Lebensart">Wie er gerade wirklich lebt. Mit Schulden immer sparsam.</param>
/// <param name="Erholung">0,05 heißt, zuhause erholt er sich 5 % besser als normal.</param>
/// <param name="VerfassungArbeitstag">Was ein Arbeitstag zuhause der Verfassung bringt, <paramref name="VerfassungFrei"/> ein freier Tag.</param>
/// <param name="Raten">Alle Kreditraten im Monat.</param>
/// <param name="Kreditrest">Was von allen Krediten noch offen ist.</param>
public sealed record Haushaltslage(Wohnung Wohnung, bool Eigen, Lebensart Lebensart, Fahrzeug Fahrzeug, double Erholung, int VerfassungArbeitstag, int VerfassungFrei, int Wohnkosten, int Leben, int Auto, int Raten, int Kreditrest, bool Schulden);

/// <summary>Was die Bank für diese Laufzeit höchstens leiht (P138).</summary>
public sealed record Kreditangebot(int Jahre, double Zins, int LohnTeil, int BesitzTeil) { public int Hoechstens => LohnTeil + BesitzTeil; }

public enum Versicherungsnein : byte { Keins, ZuGefaehrlich, OhneSeil, Kriegsgebiet, NiemandKommt, ZuVieleRettungen }
/// <param name="ImMonat">M je Person und Monat (P151).</param>
public sealed record Versicherungsauskunft(Versicherungsnein Nein, int ImMonat, double Risiko);

/// <summary>Etwas, das man kaufen kann (P139, P141).</summary>
/// <param name="Teil">Kennung des Teils, etwa seil.</param>
/// <param name="Modell">Kennung des Modells wie in daten/ausruestung.json.</param>
/// <param name="Gebraucht">Angeschlagen, lässt sich weder flicken noch verkaufen.</param>
/// <param name="Fracht">M für die Fracht, wenn es bestellt werden muss.</param>
/// <param name="Tage">So lange ist es unterwegs.</param>
/// <summary>Was „alles kaufen“ jetzt nimmt, was es kostet und was dabei offen bleibt.</summary>
public sealed record Einkauf(int Summe, IReadOnlyList<Marktangebot> Kauft, IReadOnlyList<string> Offen);

public sealed record Marktangebot(string Teil, string Modell, int Preis, bool Gebraucht, int Fracht = 0, int Tage = 0) { public int Zusammen => Preis + Fracht; }

/// <summary>Ein Stück, das jemandem gehört. Dasselbe Stück bleibt dasselbe Stück (P31).</summary>
/// <param name="ZuAlt">Es ist zu alt oder gebraucht gekauft und lässt sich nicht mehr flicken.</param>
/// <param name="Verkaufswert">0, wenn es niemand nimmt.</param>
public sealed record Ausruestungsstueck(string Teil, string Modell, Bewegung.Geraetezustand Zustand, int GekauftJahr, bool ZuAlt, int Verkaufswert);

/// <summary>Was jemand antwortet, den man nach einem Bild fragt (P223).</summary>
public enum Bildantwort : byte { Ja, HatKeins, MagNicht, HatSelbstEtwasVor }

/// <summary>Wer die Reise eines Teilnehmers zahlt.</summary>
public enum Reisezahler : byte { Selbst, Expedition, Firma, Staat }

/// <summary>Wer mitfährt, zahlt eine von fünf Arten (P149).</summary>
public enum Beitragsart : byte
{
    /// <summary>Die Gesamtkosten durch alle geteilt.</summary>
    Geteilt,
    /// <summary>Nichts.</summary>
    Eingeladen,
    /// <summary>Nur, was er extra kostet.</summary>
    Selbstkosten,
    /// <summary>Selbstkosten und dazu, was in der Kasse fehlt.</summary>
    Gast,
    /// <summary>Zahlt nichts und bekommt Geld.</summary>
    Pro,
}

/// <summary>Wer die Geschichte einer Tour vermarkten darf (P53, P294).</summary>
public enum Rechtestufe : byte { JederAlles, ErstDerLeiter, AllesDemLeiter }

/// <param name="Betrag">M für das ganze Team.</param>
public sealed record Kostenposten(Zahlgrund Was, int Betrag);
/// <summary>Was eine Fahrt kostet, ohne die Reise jedes Einzelnen, die rechnet Thema 1.</summary>
/// <param name="Selbstkosten">Was ein Teilnehmer extra kostet, also Essen, Verbrauchsmaterial und Fracht, ohne Anteil an Trägern und Seilen (P149).</param>
public sealed record Fahrtkosten(IReadOnlyList<Kostenposten> Posten, int Selbstkosten) { public int Summe => Posten.Sum(p => p.Betrag); }

/// <summary>Wie das Geld einer Expedition aufgeteilt wird (P149).</summary>
/// <param name="JeZahler">Das zahlt jeder, der weder eingeladen noch Pro ist.</param>
/// <param name="Gaeste">So viele Gäste braucht es, höchstens zwei.</param>
/// <param name="JeGast">Das zahlt ein Gast über seine Selbstkosten hinaus.</param>
public sealed record Aufteilung(int JeZahler, int Gaeste, int JeGast);

/// <summary>Warum er so nicht wohnen kann.</summary>
public enum Wohnhindernis : byte { Keins, MitDerStelle, MitKindern, ZuTeuer }
/// <param name="Umzug">Was der Umzug am selben Ort kostet.</param>
/// <param name="Kredit">So viel gäbe die Bank höchstens dafür.</param>
/// <param name="KannKaufen">Reicht, was er hat, zusammen mit dem Kredit?</param>
/// <summary>Was ein Kauf mit diesem Kredit bedeutet, bevor er ihn abschließt (WM-LÜCKEN F15). Hoechstens ist, was die Bank leiht, Bleibt steht nach dem Kauf auf dem Konto.</summary>
public sealed record Kaufvorschau(int Preis, int Umzug, int Hoechstens, int Kredit, int Rate, int Jahre, int ImMonatUebrig, int Bleibt);

public sealed record Wohnangebot(Wohnung Wohnung, int ImMonat, Wohnhindernis Nein, int Umzug, int Kaufpreis, int Kredit, bool KannKaufen);
/// <param name="Name">Leer, wenn der Geber keinen Namen hat.</param>
public sealed record Geldquelle(string Name, int Betrag);
/// <summary>Das Geld für eine Fahrt auf einen Blick.</summary>
/// <param name="Teile">Was jeder in die Kasse zahlt, ohne seine eigene Reise.</param>
/// <param name="Fehlt">So viel kann das Team gerade nicht aufbringen.</param>
/// <param name="Antrag">Bei dieser Stiftung liegt ein Antrag, leer ohne.</param>
public sealed record Fahrtgeld(IReadOnlyList<Kostenposten> Posten, int Summe, IReadOnlyList<Geldquelle> Geber, IReadOnlyDictionary<int, int> Teile, int Fehlt, string Antrag);

/// <summary>Was ein Geldgeber fördert (P146). Mehrere zugleich gehen.</summary>
[Flags]
public enum Foerderziel : byte { Keins = 0, Talente = 1, Alpen = 2, Hoehe = 4, GrosseWaende = 8, Neues = 16, SaubererStil = 32, Frauen = 64 }

/// <summary>Ein Geldgeber der Welt (P154 bis P157).</summary>
/// <param name="Kennung">Etwa verein_05, sie ändert sich nie.</param>
/// <param name="Land">Auf Deutsch, leer bei Firmen, denen ist es egal.</param>
/// <param name="Gross">Bei Vereinen groß oder klein.</param>
public sealed record Geldgeber(string Kennung, Geberart Art, string Name, string Land, bool Gross, Foerderziel Ziele);

/// <summary>Ein Vertrag mit einem Förderer, einem Ministerium oder einer Firma (P148).</summary>
/// <param name="Fixum">M im Jahr, privat, kommt jeden Monat.</param>
/// <param name="Beitrag">M im Jahr, nur für passende Expeditionen.</param>
/// <param name="BeitragRest">Was davon in diesem Jahr noch da ist.</param>
/// <param name="Bis">Nichts bei Förderern, die bleiben, solange es passt.</param>
/// <param name="TageImJahr">So viele Tage im Jahr will die Firma ihn für Vorträge, Fotos und Werbung (P253).</param>
/// <param name="TageGemacht">Davon schon gemacht, nur beim Spieler.</param>
public sealed record Vertragsangabe(int Nr, string Geber, string Name, Geberart Art, int Fixum, int Beitrag, int BeitragRest, DateOnly Von, DateOnly? Bis, int TageImJahr, double TageGemacht);

/// <summary>Warum eine Stiftung Nein sagt (P252).</summary>
public enum Stiftungsnein : byte { Keins, NiemandAusDemLand, PasstNicht, SchonBezahlt, ZuWeitWeg, AbgesagtOhneGrund, ZuSpaet, SchonGefragt, PlanNichtFertig }

/// <summary>Was man an Verlag, Zeitung oder Sender verkaufen kann (P142, P143).</summary>
public enum Medium : byte { Buch, Exklusivrechte, Film }
public enum Medienvertragsart : byte
{
    /// <summary>Was die Tour nicht braucht, geht zurück.</summary>
    NurFuerDieTour,
    /// <summary>Erst die Tour, der Rest gehört ihm.</summary>
    ErstDieTour,
    /// <summary>Alles gehört sofort ihm.</summary>
    Frei,
}
/// <param name="Erwartet">Damit rechnet der Verlag, wenn das Ziel gelingt.</param>
/// <param name="Vorschuss">Das zahlt er jetzt.</param>
public sealed record Medienangebot(Medium Was, Medienvertragsart Art, int Erwartet, int Vorschuss);

/// <summary>Ein offener Vertrag mit Verlag, Zeitung oder Sender (P142).</summary>
/// <param name="FahrtNr">Von dieser Fahrt soll es handeln, geplant oder schon vorbei.</param>
/// <param name="Frist">Bis dahin muss es fertig sein, sonst zahlt er alles zurück.</param>
/// <param name="Aufschub">Um das eine Jahr mehr hat er schon gebeten.</param>
public sealed record Medienvertragsangabe(int Nr, int FahrtNr, Medium Was, Medienvertragsart Art, int Vorschuss, int Erwartet, DateOnly Frist, bool Aufschub);

/// <summary>Was man aus einer Tour machen kann (P294).</summary>
public enum Vermarktung : byte { Interviews, Vortraege, Buch, Film }

/// <summary>Bekommt jemand in dieser Zeit frei, und was kostet es ihn (P79)?</summary>
/// <param name="VerlorenerLohn">M für die Tage, die nicht bezahlt sind.</param>
/// <param name="Kuendigung">Er bekommt nur frei, wenn er kündigt.</param>
/// <param name="SchuleWieder">Ein Lehrer, der in der Schulzeit fehlt, fängt erst an diesem Tag wieder an (P218).</param>
/// <param name="StudiumWeiter">Fehlt ein Student an Studientagen, geht es erst an diesem Tag weiter.</param>
/// <param name="LehrjahrWeg">Wer in der Lehre länger fehlt, verliert das Jahr (P300).</param>
public sealed record Urlaubsauskunft(bool Geht, int VerlorenerLohn, bool Kuendigung, DateOnly? SchuleWieder = null, DateOnly? StudiumWeiter = null, bool LehrjahrWeg = false);

/// <summary>Anschluss von Thema 6, Geld (WM5.1 bis WM5.4): Konto, Beruf, Urlaub, Wohnung, Ausrüstung und Geldgeber.</summary>
public interface IGeld
{
    // ---- Fragen ----
    /// <summary>Kennung des Berufs wie in daten/karriere.json, zum Beispiel TEACHER.</summary>
    string Beruf(int wer);
    /// <summary>Arbeitet er an diesem Tag? Nein am Wochenende, im Urlaub, außerhalb der Saison oder krank.</summary>
    bool Arbeitet(int wer, DateOnly tag);
    /// <summary>In welchem Beruf er an diesem Tag etwas lernt, leer, wenn er nicht arbeitet. An den Studientagen auf Lehramt heißt es LEHRAMT (P56).</summary>
    string LerntBei(int wer, DateOnly tag) => Arbeitet(wer, tag) ? Beruf(wer) : "";
    /// <summary>M im Monat, mit dem Lohn seines Landes (P160). Saisonarbeit und Führen sind gleichmäßig aufs Jahr verteilt.</summary>
    int Lohn(int wer);
    /// <summary>Der Kontostand heute. Bei anderen wird erst hier nachgerechnet, was seit dem letzten Mal dazukam (P145). Unter null sind es Schulden.</summary>
    int Konto(int wer);
    /// <summary>Was im Monat übrig bleibt, kann auch weniger als nichts sein.</summary>
    int Ueberschuss(int wer);
    Urlaubsauskunft Urlaub(int wer, DateOnly von, DateOnly bis);
    /// <summary>Was ihm an Lohn für diese Fahrt entgeht, für die er schon freigenommen hat.</summary>
    int LohnFuer(int fahrtNr, int wer) => 0;
    /// <summary>Hat er dieses Teil, heil und passend? Kennung wie in daten/ausruestung.json.</summary>
    bool Hat(int wer, string teil, string ziel = "");
    /// <summary>An diesem Tag muss das ganze Geld für eine Fahrt da sein (P247).</summary>
    DateOnly Zahltag(Fahrt f) => f.Abreise;
    /// <summary>Ist alles bezahlt?</summary>
    bool IstBezahlt(int fahrtNr) => false;
    /// <summary>Muss er seine Reise nicht selbst zahlen, weil er eingeladen ist oder bezahlt wird (P149)?</summary>
    bool ReiseFrei(int fahrtNr, int wer) => false;
    /// <summary>Wer die Reise zahlt, entscheidet, womit gefahren wird (WM-LÜCKEN B).</summary>
    Reisezahler WerZahltReise(int fahrtNr, int wer) => ReiseFrei(fahrtNr, wer) ? Reisezahler.Expedition : Reisezahler.Selbst;
    /// <summary>Was die Kasse einer schon bezahlten Fahrt für Reisen und Fracht ausgegeben hat, sonst 0.</summary>
    int AusDerKasse(int fahrtNr) => 0;
    /// <summary>Der Leiter hat anders gebucht, als die Kasse schon bezahlt hat. Mehr kommt aus dem Topf und dann von ihm, weniger geht an die zurück, die eingezahlt haben.</summary>
    void KasseBuchtUm(int fahrtNr, int mehr) { }
    /// <summary>Lebenskosten eines Landes gegenüber Deutschland (P160).</summary>
    double Lebenskosten(string land, int jahr) => 1;
    /// <summary>Was Material, Träger, Essen, Fracht und Genehmigung für diese Gruppe zusammen kosten.</summary>
    Fahrtkosten Kosten(int leiter, string ziel, Fahrtart art, int leute, DateOnly abreise, int bergtage, Aufstellung? plan = null) => new(Array.Empty<Kostenposten>(), 0);
    /// <summary>Könnte er diese Fahrt bezahlen, mit Reise, fehlender Ausrüstung und dem Kredit, den er sich dafür traut (P217, P220)?</summary>
    bool KannBezahlen(int wer, string ziel, Fahrtart art, int leute, DateOnly abreise, int bergtage, Aufstellung? plan = null) => true;
    /// <summary>Was ihm für diese Art von Fahrt an Ausrüstung fehlt, in M.</summary>
    int FehlendeAusruestung(int wer, string ziel, Fahrtart art);
    /// <summary>Dasselbe für genau diese Route und mit den Preisen, die der Kaufknopf nennt (WM-NACHFIX N4).</summary>
    int FehlendeAusruestung(int wer, string ziel, Fahrtart art, string route) => FehlendeAusruestung(wer, ziel, art);


    // Beruf (WM5.1)
    /// <summary>Bezahlte Urlaubstage, die ihm in diesem Jahr noch bleiben (P79).</summary>
    int Urlaubsrest(int wer, int jahr) => 0;
    /// <summary>Dürfte er diesen Beruf anfangen, und wenn nicht, was fehlt (P228)?</summary>
    Berufshindernis DarfBeruf(int wer, string beruf) => Berufshindernis.Keins;
    /// <summary>Was er mit seinem Beruf jetzt am liebsten täte (P268, P271, P320). Nichts, wenn es so passt. Beim Spieler ist das die Meinung seiner Figur, entscheiden tut er selbst.</summary>
    Berufsrat? Rat(int wer) => null;
    /// <summary>Wen und wohin dieser Bergführer an diesem Tag führt (P90), nichts, wenn er gerade nicht führt oder keiner ist.</summary>
    Fuehrung? Fuehrt(int wer, DateOnly tag) => null;
    /// <summary>Was er in den letzten zwölf Monaten privat mit dem Klettern verdient hat, also Bücher, Vorträge, Presse, Film, Werbung und das Fixum (P271). Expeditionsgeld nie.</summary>
    int Klettergeld(int wer) => 0;
    /// <summary>Alle Buchungen des Spielers aus den letzten zwei Jahren, die neueste zuletzt (P145). Bei anderen leer.</summary>
    IReadOnlyList<Buchung> Buchungen(int wer) => Array.Empty<Buchung>();

    // Haushalt (WM5.2)
    Haushaltslage Haushalt(int wer) => new(Wohnung.Klein, false, Lebensart.Normal, Fahrzeug.Keins, 0, 1, 3, 60, 280, 0, 0, 0, false);
    /// <summary>Was die Bank ihm heute leihen würde, je Laufzeit (P138).</summary>
    IReadOnlyList<Kreditangebot> Kreditrahmen(int wer) => Array.Empty<Kreditangebot>();
    /// <summary>Haftet für diesen Kredit das Haus, und unterschreibt der Partner dann mit (WM-LÜCKEN B12)?</summary>
    (bool Haftet, bool PartnerSagtNein) KreditAufsHaus(int wer, int betrag, int jahre) => (false, false);
    /// <summary>So viel Kredit auf fünf Jahre traut er sich für ein großes Projekt oder seinen Lebenstraum (P220). Mit Partner entscheidet er das nicht allein, das fragt man bei Thema 3 (P259).</summary>
    int TrautSichKredit(int wer, bool traum) => 0;
    /// <summary>Wie viele Stufen dem Partner am gemeinsamen Leben fehlen, 0 wenn er zufrieden ist. Jede kostet im halben Jahr 5 Sympathie (P264).</summary>
    /// <param name="zuege">Eigenschaften des Partners, die deutschen Namen in kleinen Buchstaben.</param>
    int FehltAmLeben(int wer, IReadOnlyCollection<string> zuege, double sympathie, bool fuersHaus = false) => 0;
    /// <summary>Die größte Wohnung, für die Anzahlung und Bank heute reichen, nichts wenn es für keine reicht (P264).</summary>
    Wohnung? KannKaufen(int wer) => null;
    /// <summary>Ob es mit <paramref name="dazu"/> M mehr auf dem Konto reichen würde.</summary>
    Wohnung? KannKaufen(int wer, int dazu) => null;
    int Kaufpreis(int wer, Wohnung w) => 0;
    /// <summary>So viel Kredit gäbe es dafür höchstens.</summary>
    int Kaufkredit(int wer, Wohnung w) => 0;
    /// <summary>Um wie viel Prozent man sich in dieser Wohnung oder mit diesem Essen besser (oder, unter null, schlechter) erholt (WM-LÜCKEN F18).</summary>
    int ErholtInDerWohnung(Wohnung w) => 0;
    int ErholtMitDemEssen(Lebensart a) => 0;
    /// <summary>Preis, Rate, was im Monat und auf dem Konto bleibt, wenn er mit diesem Kredit kauft (WM-LÜCKEN F15).</summary>
    Kaufvorschau KaufVorschau(int wer, Wohnung w, int kredit) => new(0, 0, 0, 0, 0, 25, 0, 0);
    /// <summary>Reichen seine Punkte, um mit ins Zelt zu ziehen (P264)?</summary>
    bool ZeltPunkte(IReadOnlyCollection<string> zuege, double sympathie) => true;
    /// <summary>Was eine Versicherung für diese Tour kosten würde (P151).</summary>
    Versicherungsauskunft Versicherung(int wer, string ziel, int schwersteStelle, bool allein, bool winter, DateOnly tag, bool ohneSeil = false) => new(Versicherungsnein.Keins, 10, 1);

    // Ausrüstung (WM5.3)
    /// <summary>Alles, was er hat.</summary>
    IReadOnlyList<Ausruestungsstueck> Ausruestung(int wer) => Array.Empty<Ausruestungsstueck>();
    /// <summary>Was es bei ihm zuhause zu kaufen gibt (P141), oder in dem Land, in dem er gerade ist.</summary>
    IReadOnlyList<Marktangebot> Markt(int wer, string? land = null) => Array.Empty<Marktangebot>();
    /// <summary>Was er aus dem nächsten Markt mit aktuellen Sachen bestellen kann.</summary>
    IReadOnlyList<Marktangebot> Bestellbar(int wer, bool perSchiff) => Array.Empty<Marktangebot>();
    /// <summary>Welche Teile man für diese Route braucht, so weit man das ohne Karte weiß. Ohne Route zählt der leichteste bekannte Weg.</summary>
    IReadOnlyList<string> Braucht(int wer, string ziel, string route, Fahrtart art) => Array.Empty<string>();
    /// <summary>Seine Sachen für den Berg (Anfrage 6), jedes Stück mit Zustand und Alter. Geliehenes vom Team kommt dazu, wenn jemand ein altes Teil übrig hat.</summary>
    Bewegung.Ausstattung FuerDenBerg(int wer, IReadOnlyList<int>? team = null) => new();
    /// <summary>Gibt es von dieser Bergseite ein Bild zu kaufen (P223)? Seiten sind nord, ost, sued und west.</summary>
    bool GibtBild(string ziel, string seite) => false;
    bool HatBild(int wer, string ziel, string seite) => false;
    /// <summary>Hat er ein Buch über diesen Berg?</summary>
    bool HatBuch(int wer, string ziel) => false;
    /// <summary>Was dieser Mensch antworten würde, wenn man ihn nach einem Bild fragt.</summary>
    Bildantwort FragtNachBild(int wer, int gefragt, string ziel, string seite) => Bildantwort.HatKeins;

    // Geldgeber (WM5.4)
    /// <summary>Alle, die es in diesem Jahr gibt.</summary>
    IReadOnlyList<Geldgeber> AlleGeber(int jahr) => Array.Empty<Geldgeber>();
    IReadOnlyList<Vertragsangabe> Vertraege(int wer) => Array.Empty<Vertragsangabe>();
    /// <summary>Was ein Verein oder Staat gerade gespart hat (P146). Vereine planen damit im Januar, das macht Thema 5.</summary>
    int Geberkasse(string kennung) => 0;
    /// <summary>Was dieser Verein oder Staat jedes Jahr dazubekommt.</summary>
    int Jahresgeld(string kennung) => 0;
    /// <summary>Was er als Bergführer am Tag verdienen würde (P89).</summary>
    double Fuehrerlohn(int wer) => 0;
    /// <summary>Was ein Bergführer aus diesem Land für so viele Tage kostet, wo man ohne keinen Zutritt hat.</summary>
    int FuehrerVorOrt(string ziel, DateOnly tag, int tage) => 0;
    /// <summary>Das Land sperrt seine Berge und gibt die Gebühr zurück, an die, die sie bezahlt haben. Die für das Umbuchen hat der Leiter bezahlt.</summary>
    void GebuehrZurueck(int fahrtNr, int gebuehr, int umgebucht) { }
    /// <summary>Nimmt dieser Verein ihn mit? Eigenes Land und Ansehen ab 100, bei großen Vereinen für den Himalaya ab 600.</summary>
    bool VereinNimmt(string kennung, int wer, bool himalaya) => true;
    /// <summary>Passt er zu diesem Schwerpunkt (P150)? Beim Spieler zählt nur, was er schon gemacht hat.</summary>
    bool Passt(int wer, Foerderziel ziel) => false;
    /// <summary>Welche Schwerpunkte eine Fahrt zu diesem Ziel trifft (P146).</summary>
    Foerderziel Trifft(string ziel, string route, Fahrtart art, IReadOnlyList<int> leute) => Foerderziel.Keins;
    /// <summary>Würde diese Stiftung die Fahrt fördern, und wenn nicht, warum (P252)?</summary>
    Stiftungsnein WasSagtDieStiftung(string kennung, int fahrtNr) => Stiftungsnein.PasstNicht;
    /// <summary>Was ein Verlag, eine Zeitung oder ein Sender ihm vor dieser Fahrt bieten würde (P142). Nichts, wenn es sich für sie nicht lohnt.</summary>
    Medienangebot? Bietet(int wer, int fahrtNr, Medium was) => null;
    /// <summary>Was ein Verlag oder Sender ihm nach der Tour für die Geschichte bietet. Der Vorschuss gehört dann ganz ihm (P142).</summary>
    /// <param name="geschichte">Punkte der Geschichte (P143), die kennt Thema 7.</param>
    /// <param name="malWert">Ein Teil vom vollen Wert, etwa ein halb beim zweiten Buch über dieselbe Tour, beim Film so weit, wie gefilmt wurde.</param>
    Medienangebot? BietetDanach(int wer, double geschichte, Medium was, double malWert = 1) => null;
    /// <summary>Alle offenen Verträge mit Verlag, Zeitung und Sender.</summary>
    IReadOnlyList<Medienvertragsangabe> Medienvertraege(int wer) => Array.Empty<Medienvertragsangabe>();
    /// <summary>Unterschreibt er bei jemandem, der dafür etwas will (P253)?</summary>
    bool Unterschreibt(int wer, Geberart art) => true;
    /// <summary>Wie die Rechte an der Geschichte auf dieser Fahrt verteilt sind (P294). Ohne Festlegung so, wie es der Leiter normalerweise nimmt.</summary>
    Rechtestufe Rechte(int fahrtNr) => Rechtestufe.JederAlles;
    /// <summary>Darf er aus dieser Fahrt, auch aus einer vergangenen, heute Interviews, Vorträge, Buch oder Film machen?</summary>
    bool DarfVermarkten(int wer, int fahrtNr, Vermarktung was) => true;
    /// <summary>Würde er es trotzdem veröffentlichen, obwohl er nicht darf? Gerechnet wie jede gebrochene Absprache (P240, P294).</summary>
    bool VeroeffentlichtTrotzdem(int wer, int leiter, bool lebenstraum, bool warObenOderDrama) => false;
    /// <summary>Was bei den Rechten herauskommt, wenn der Eingeladene nachverhandelt: die Stufe, auf die sie sich einigen, oder nichts, dann sagt er ab.</summary>
    /// <summary>Sind ihm die Rechte wichtig, und gehört ihm hier nicht alles, was er will (P294)? Dann verhandelt er einmal nach.</summary>
    bool WillMehrRechte(int fahrtNr, int wer) => false;
    /// <summary>Der Leiter hat die Geschichte schon verkauft und kann nicht mehr nachgeben.</summary>
    bool RechteVerkauft(int fahrtNr) => false;
    Rechtestufe? VerhandeltRechte(int fahrtNr, int eingeladen, bool brauchtIhn, bool lebenstraum) => Rechtestufe.JederAlles;

    // Nur für die Seiten
    /// <summary>Was er in einem anderen Beruf im Monat bekäme, aufs Jahr verteilt (Anfrage 102).</summary>
    int LohnAls(int wer, string beruf) => 0;
    /// <summary>Alle vier Arten zu wohnen mit Preis und warum es nicht geht.</summary>
    IReadOnlyList<Wohnangebot> Wohnungen(int wer) => Array.Empty<Wohnangebot>();
    /// <summary>Was er für seine eigene Wohnung bekäme, ohne den Kredit abzuziehen, 0 ohne eigene.</summary>
    int VerkaufWohnung(int wer) => 0;
    /// <summary>Food and Lifestyle im Monat für ihn und wer mit ihm wohnt.</summary>
    int LebenKostet(int wer, Lebensart a) => 0;
    (int Preis, int ImMonat, int Verkauf) FahrzeugKostet(Fahrzeug f) => (0, 0, 0);
    /// <summary>So viele Jahre müsste er dafür erst lernen oder studieren.</summary>
    int Lernjahre(int wer, string beruf) => 0;
    /// <summary>Bis dahin kann er von einer Teilzeitstelle nicht in eine andere wechseln (P79).</summary>
    DateOnly? GebundenBis(int wer) => null;
    /// <summary>Die Rate im Monat für diesen Kredit.</summary>
    int Kreditrate(int betrag, int jahre) => 0;
    /// <summary>Was diese Teile zusammen kosten, wenn er sie jetzt alle kauft. Was es hier nicht gibt, zählt nicht.</summary>
    int Preis(int wer, IReadOnlyList<string> teile, bool billig = false) => 0;
    /// <summary>Genau das, was <see cref="KaufeFehlendes"/> jetzt kaufen würde.</summary>
    Einkauf Einkaufszettel(int wer, IReadOnlyList<string> teile, string ziel = "", bool billig = false) => new(0, Array.Empty<Marktangebot>(), Array.Empty<string>());
    /// <summary>Ein solches Teil ist bestellt und noch nicht da.</summary>
    bool Bestellt(int wer, string teil) => false;
    /// <summary>Klettert er für den Staat, der ihm alles stellt (P141)?</summary>
    bool ImKader(int wer) => false;
    /// <summary>Was der Wochenplan einem Bergführer im Monat bringt, denn bezahlt wird nur der geführte Tag. Sonst null.</summary>
    int? Fuehrlohn(int wer) => null;
    /// <summary>Was er für den nächsten Monat gewählt hat, wenn es anders ist als jetzt.</summary>
    Lebensart? LebensartBald(int wer) => null;
    /// <summary>Woher das Geld für eine Fahrt kommt und was noch fehlt (Anfrage 110).</summary>
    Fahrtgeld? GeldFuer(int fahrtNr) => null;

    // ---- Bitten ----
    /// <summary>Stellt für eine geplante Fahrt einen Antrag bei einer Stiftung. Entschieden wird am 31. Januar oder 30. September mit <see cref="StiftungEntschieden"/>.</summary>
    Stiftungsnein StelleAntrag(int fahrtNr, string kennung) => Stiftungsnein.PasstNicht;
    /// <summary>Verkauft die Geschichte vor der Tour. Damit gehören alle Rechte dem Leiter. Gibt die Nummer des Medienvertrags, 0 wenn es nicht ging.</summary>
    int VerkaufeVorab(int wer, int fahrtNr, Medium was) => 0;
    /// <summary>Verkauft die Geschichte nach der Tour, wie in <see cref="BietetDanach"/>. Gibt die Nummer des Medienvertrags, 0 wenn niemand sie will.</summary>
    int VerkaufeDanach(int wer, int fahrtNr, double geschichte, Medium was, double malWert = 1) => 0;
    /// <summary>Er hat die Lesungen aus dem Vertrag nicht gehalten. Der nächste Vertrag ist eine Stufe schlechter (P254).</summary>
    void LesungenAusgelassen(int wer) { }
    /// <summary>Er bittet den Verlag um ein Jahr mehr Zeit. Geht nur einmal je Vertrag (P142).</summary>
    bool BitteUmAufschub(int vertragNr) => false;
    /// <summary>Buch oder Film sind fertig und erschienen. Bezahlt den Rest, rechnet Erfolg oder Flop und bestimmt, was der nächste Vertrag wert ist (P142). Ruft Thema 7.</summary>
    void MedienFertig(int vertragNr, int einnahmen) { }
    void SetzeRechte(int fahrtNr, Rechtestufe stufe) { }
    /// <summary>Er hat etwas veröffentlicht, das er nicht durfte. Was er damit verdient hat, geht an den Leiter (P294).</summary>
    void GegenDieRechte(int wer, int fahrtNr, int verdient) { }
    /// <summary>Ein Verein oder Staat zahlt so viel für diese Fahrt aus seiner Kasse. Was übrig bleibt, geht zurück. Gibt nein, wenn die Kasse nicht reicht.</summary>
    /// <summary>Wie viel von den Kosten dieser Fahrt Förderer, Firmen, Stiftungen, Verlage und Sender zahlen, 0 bis 1.</summary>
    double AnteilDerGeber(int fahrtNr) => 0;
    bool GeberZahlt(string kennung, int fahrtNr, int betrag) => false;
    /// <summary>Ein Verein oder Staat zahlt etwas sofort, das nicht in der Kasse der Fahrt steht, etwa das Geld für die Familie eines toten Hochträgers.</summary>
    bool GeberGibt(string kennung, int betrag) => false;
    /// <summary>Jemand, der nicht auf der Liste der Fahrt steht, gibt so viel in ihre Kasse: ein zahlender Gast oder ein Leiter, der im Basislager bleibt (P149, P278). Gibt nein, wenn er es nicht hat.</summary>
    bool GibtDazu(int fahrtNr, int wer, int betrag) => false;
    /// <summary>Er hat so viele Tage für seine Firmen gearbeitet, mit Vorträgen, Fotos oder Werbung (P253). Zählt zuerst für die Firma, der noch am meisten fehlt.</summary>
    void FuerDieFirma(int wer, double tage) { }
    /// <summary>Er macht mit einer Firma oder einem Förderer Schluss.</summary>
    void KuendigeVertrag(int nr) { }
    /// <summary>Kauft oder bestellt ein Stück. Mit <paramref name="altesVerkaufen"/> geht das alte gleich weg. Gibt nein, wenn das Geld fehlt.</summary>
    bool Kaufe(int wer, Marktangebot a, bool altesVerkaufen = false) => false;
    /// <summary>Kauft das neueste Modell von allem, was von dieser Liste fehlt oder kaputt ist. Was es zuhause nicht gibt, wird bestellt. Gibt, was er nicht bezahlen konnte.</summary>
    IReadOnlyList<string> KaufeFehlendes(int wer, IReadOnlyList<string> teile, string ziel = "", bool billig = false) => Array.Empty<string>();
    /// <summary>Eigene Teile, die an diesem Ort eingelagert sind (Merkliste 58).</summary>
    IReadOnlyList<Ausruestungsstueck> TeileBei(int wer, string ort) => Array.Empty<Ausruestungsstueck>();
    double Teilegewicht(int wer, string ort) => 0;
    /// <summary>Ein Teil bleibt an diesem Ort. Die Miete rechnet und nimmt Thema 5.</summary>
    bool LegeTeilHin(int wer, string modell, string ort) => false;
    /// <summary>Was dort liegt, hat er wieder bei sich, oder es ist weg.</summary>
    void TeileZurueck(int wer, string ort, bool weg) { }
    bool Verkaufe(int wer, string teil) => false;
    /// <summary>Aus angeschlagen wird wieder gut (P139).</summary>
    bool Flicke(int wer, string teil) => false;
    /// <summary>So kommen seine Sachen vom Berg zurück: Zustand übernehmen, Verlorenes und Kaputtes ist weg.</summary>
    void NachDerTour(int wer, Bewegung.Ausstattung a) { }
    /// <summary>Das Bild oder Buch kommt nach einer Woche mit der Post und meldet sich mit <see cref="PostVomBerg"/>.</summary>
    bool BestelleBild(int wer, string ziel, string seite) => false;
    bool BestelleBuch(int wer, string ziel) => false;
    /// <summary>Was ein Bild und ein Führer kosten und wie lange die Post braucht (P223).</summary>
    (int Bild, int Buch, int Tage) Bildpreise => default;
    /// <summary>Schon bestellt und noch nicht da. Beim Führer ist die Seite leer.</summary>
    bool BildUnterwegs(int wer, string ziel, string seite) => false;
    /// <summary>Schreibt jemandem und bittet um ein Bild. Sagt er ja, kommt es nach einer Woche.</summary>
    Bildantwort BitteUmBild(int wer, int gefragt, string ziel, string seite) => Bildantwort.HatKeins;
    /// <summary>Auf dieser Fahrt zahlt er so und nicht wie üblich geteilt (P149). Beim Pro ist <paramref name="betrag"/> sein Lohn, beim Gast, was er höchstens dazugibt.</summary>
    void SetzeBeitrag(int fahrtNr, int wer, Beitragsart art, int betrag = 0) { }
    /// <summary>Zusätzliche Kosten, die Thema 5 kennt, etwa Hochträger und Sauerstoff. Ersetzt, was für diesen Grund angenommen war.</summary>
    void SetzeKosten(int fahrtNr, Zahlgrund was, int betrag) { }
    /// <summary>Zieht am selben Ort in eine andere Mietwohnung. Gibt nein, wenn es nicht geht, etwa ins Zelt mit Kindern oder fester Stelle.</summary>
    bool MieteWohnung(int wer, Wohnung w) => false;
    /// <summary>Kauft eine Wohnung oder ein Haus, höchstens 80 % davon auf Kredit über 25 Jahre (P138).</summary>
    bool KaufeWohnung(int wer, Wohnung w, int kredit) => false;
    /// <summary>Verkauft das Eigene für 95 % und zieht in die kleinste passende Mietwohnung.</summary>
    bool VerkaufeWohnung(int wer) => false;
    void SetzeLebensart(int wer, Lebensart a) { }
    bool KaufeFahrzeug(int wer, Fahrzeug f) => false;
    bool VerkaufeFahrzeug(int wer) => false;
    bool NimmKredit(int wer, int betrag, int jahre) => false;
    /// <summary>Der Spieler fragt die Bank nach einem Kredit. Bei Ja kommt der Vertrag als Frage, bei Nein steht der Grund im Tagebuch.</summary>
    bool FragtBank(int betrag, int jahre) => false;
    /// <summary>Nach einer Trennung: So viele Kinder leben beim anderen, für jedes zahlt er bis zu diesem Tag Unterhalt (P202).</summary>
    void SetzeUnterhalt(int wer, int kinder, DateOnly bis) { }
    void SetzeAlpenverein(int wer, bool mitglied) { }
    (bool Mitglied, int Beitrag) Alpenverein(int wer) => (false, 0);
    /// <summary>Er zieht gleich zur nächsten Fahrt weiter und spart sich die Heimreise. Fällt diese Fahrt aus, geht die Gutschrift wieder ab.</summary>
    void SpartHeimreise(int fahrtNr, int wer, int betrag) => Bekomme(wer, betrag, Einnahme.Zurueck);
    /// <summary>Versichert ihn für diese Fahrt. Was er dabei angibt, gilt. Klettert er etwas anderes, zahlt sie nichts.</summary>
    bool Versichere(int wer, int fahrtNr, int schwersteStelle, bool allein, bool winter) => false;
    /// <summary>Die Rechnung nach einem Einsatz (P151). Alle Geretteten teilen sie sich. Wer abgesichert ist, zahlt nichts, bei allen anderen geht sie sofort vom Konto ab, auch in die Schulden.</summary>
    /// <param name="geschwindelt">Sie sind etwas anderes geklettert als angegeben.</param>
    string Kreditnein(int wer) => "lohn";
    /// <summary>Tage Nebenjob im Monat, nur beim Studium.</summary>
    int Nebenjob(int wer) => 0;
    void SetzeNebenjob(int wer, int tage) { }
    int Kreditmonate(int betrag, int jahre) => 12 * jahre;
    int Hauskredit(int wer) => 0;
    /// <summary>Zahlt die Versicherung dieser Fahrt für ihn? Ehrlich angegeben und nicht im Krieg (P151, P192).</summary>
    bool Versichert(int wer, int fahrtNr) => false;
    /// <summary>Zahlt daheim die Kasse, der Staat oder der Arbeitgeber (P192)?</summary>
    bool ZahltZuhause(int wer, string land, bool europa) => europa;
    /// <summary>Krankenhaus und Heimflug (P192).</summary>
    void BezahleKrankenhaus(int wer, int kosten, int tage, int flug, bool versichert) { }
    void BezahleRettung(IReadOnlyList<int> gerettet, string ziel, int kosten, bool geschwindelt = false) { }
    /// <summary>Die eigene Figur beim Erstellen: der Beruf ist frei wählbar, das Geld wird gewürfelt (P158, P186).</summary>
    void BeginneMit(int wer, string beruf, int geld) { }
    /// <summary>Er fängt mit diesem Beruf an. Sein Erspartes wird gewürfelt wie bei allen anderen, nach Beruf und Alter (P158).</summary>
    void BeginneMit(int wer, string beruf) { }
    /// <summary>Er ist das Kind, das an diesem Tag geboren ist. Was der tote Elternteil ihm hinterlassen hat, bekommt er jetzt.</summary>
    void NimmErbe(int kind, int elternteil, DateOnly geboren) { }
    /// <summary>Er fängt diesen Beruf an, oder die Ausbildung dazu, wenn er sie noch braucht. Gibt nein, wenn er es nicht darf.</summary>
    bool WechsleBeruf(int wer, string beruf) => false;
    void Kuendige(int wer) { }
    /// <summary>Sein Beruf verbaut ihm eine geplante Tour (P228), weil ihm die Zeit oder das Geld fehlt. Andere wechseln dann, wenn es ihnen das Klettern wert ist. Gibt ja, wenn er gewechselt hat.</summary>
    bool BerufVerbautTour(int wer, bool fehltZeit) => false;
    /// <summary>Hängt die Familie daran, dass er vom Klettern lebt (P270)? Nein, wenn er einen anderen Beruf hat, allein lebt oder der Partner genug verdient.</summary>
    bool FamilieLebtVomKlettern(int wer) => false;
    /// <summary>Er will ruhiger leben und sucht eine Stelle, am liebsten als Bergführer. Nach einem Monat hat er sie, dann kommt <see cref="BerufGewechselt"/> (P79, P270).</summary>
    void SuchtStelle(int wer) { }
    /// <summary>Er kommt zu spät von dieser Fahrt, weil er gerettet wurde oder jemandem in Not geholfen hat. Dann fehlt nur der Lohn (P79). Muss vor <see cref="FahrtVorbei"/> kommen.</summary>
    void Entschuldige(int wer, int fahrtNr) { }
    /// <summary>Bitte: Dieser Bergführer bekommt in diesem Monat keine Kunden mehr (Anfrage 115).</summary>
    void KeineKunden(int fuehrer) { }
    /// <summary>Er muss bezahlen, auch wenn er es nicht hat. Was fehlt, bleibt als Schuld stehen (P79).</summary>
    void Muss(int wer, int betrag, Zahlgrund wofuer) { if (!Zahle(wer, betrag, wofuer)) Zahle(wer, Math.Max(0, Konto(wer)), wofuer); }
    /// <summary>Auf einer Tour ohne Lager war ein Zelt dabei. Es kostet jeden so viel wie ein Schlafplatz im Lager (EICHEN-P, Frage 4, angenommen am 02.01.2027).</summary>
    void ZahlenZelt(Fahrt f) { }
    /// <summary>Was ein Zelt jeden kostet.</summary>
    int Zeltpreis => 0;
    /// <summary>Ein Flug mit dem Kleinflugzeug, der Nachschub an einen Ort bringt, und Essen für einen Menschen und einen Tag (NACHSCHUB).</summary>
    int Flugpreis => 0;
    int EssenAmTag => 0;
    /// <summary>So viele Flüge mit Nachschub hat die Kasse bezahlt. Null, wenn es niemand weiß, etwa in einem alten Spielstand.</summary>
    int? BezahlteFluege(int fahrtNr) => null;
    /// <summary>So viel weniger zahlt jeder, wenn sie den Nachschub weglassen. 0, wenn es nicht geht oder der Spieler darüber entscheidet.</summary>
    int NachschubVerzichtbar(string ziel, DateOnly abreise, int leute) => 0;
    /// <summary>Alle teilen sich, was unterwegs dazukommt oder mit Minus zurückkommt. Wer auf der Fahrt nichts zahlt, zahlt auch hier nicht und bekommt nichts.</summary>
    void TeileUnterwegs(IReadOnlyList<int> wer, double betrag, Zahlgrund wofuer, Einnahme woher) { }
    /// <summary>Bezahlt etwas. Gibt nein und bucht nichts, wenn das Geld nicht reicht.</summary>
    bool Zahle(int wer, int betrag, Zahlgrund wofuer);
    void Bekomme(int wer, int betrag, Einnahme woher);
    /// <summary>Nimmt Urlaub oder kündigt, so wie es <see cref="Urlaub"/> gesagt hat. Gibt nein, wenn es nicht geht.</summary>
    bool NimmFrei(int wer, DateOnly von, DateOnly bis);
    /// <summary>Hat er sich genau diesen einen Tag freigenommen (P79)? Dann kann er ihn auch zurückgeben.</summary>
    bool FreierTag(int wer, DateOnly tag) => false;
    void DochArbeiten(int wer, DateOnly tag) { }
}

// Was Thema 6 meldet
public sealed record BerufGewechselt(int Wer, string Alt, string Neu) : Meldung;
/// <summary>Das Konto ist leer. Beim Spieler hält das Spiel an.</summary>
public sealed record GeldAus(int Wer) : Meldung;
/// <param name="FahrtNr">Die Fahrt, für die das Geld ist, 0 wenn es um keine bestimmte geht.</param>
public sealed record VertragGeschlossen(int Wer, Geberart Geber, string Name, int Betrag, int FahrtNr) : Meldung;
public sealed record VertragBeendet(int Wer, Geberart Geber, string Name) : Meldung;
/// <summary>Jemand ist zu spät zurückgekommen und hat Arbeitstage verpasst (P79).</summary>
public sealed record Fehltage(int Wer, int Tage, Fehlfolge Folge) : Meldung;
/// <summary>Der Spieler hat eine Führung übersprungen, sie ist vorbei (P90).</summary>
public sealed record Gefuehrt(int Wer, Fuehrung Fuehrung) : Meldung;
/// <summary>Jemand wohnt jetzt anders, weil er wollte, musste oder konnte.</summary>
public sealed record WohnungGewechselt(int Wer, Wohnung Alt, Wohnung Neu, bool Eigen, bool WegenSchulden) : Meldung;
/// <summary>Seit heute gibt es ein neues Modell zu kaufen. Kommt immer in die News (P139, P327).</summary>
public sealed record NeuesModell(string Teil, string Modell) : Meldung;
/// <summary>Ein bestelltes Stück ist da.</summary>
public sealed record PaketDa(int Wer, string Modell) : Meldung;
/// <summary>Ein Bild oder Buch über einen Berg ist angekommen (P223).</summary>
/// <param name="Seite">Leer bei einem Buch.</param>
public sealed record PostVomBerg(int Wer, string Ziel, string Seite, int VonWem) : Meldung;
/// <summary>Das Geld für eine geplante Fahrt reicht ihm nicht. Der Spieler hat bis zum Tag vor der Abreise Zeit, dann fährt er nicht mit.</summary>
public sealed record GeldFehlt(int Wer, Fahrt Fahrt, int Betrag) : Meldung;
/// <summary>Eine Stiftung hat über einen Antrag entschieden (P252).</summary>
/// <param name="Betrag">0 bei einem Nein.</param>
public sealed record StiftungEntschieden(int FahrtNr, string Kennung, int Betrag, Stiftungsnein Nein) : Meldung;
/// <summary>Jemand hat gegen die Absprache veröffentlicht (P294). Für die Beziehung zählt es wie ein gebrochenes Wort, das trägt Thema 3 ein.</summary>
public sealed record GegenRechteVeroeffentlicht(int Wer, int Leiter, int FahrtNr, int Betrag) : Meldung;
/// <param name="Mal">Einnahmen im Verhältnis zum Vorschuss, unter 1 ist es ein Flop, ab 2 ein Erfolg, ab 3 ein Riesenerfolg.</param>
public sealed record MedienErschienen(int Wer, Medium Was, int Einnahmen, double Mal) : Meldung;

/// <summary>Jemand ist gestorben, und sein Geld ist verteilt: Da ist immer Schulden plus Leute plus Wartet plus Draussen plus Verfallen.</summary>
/// <param name="Da">Was auf dem Konto war, dazu der Erlös, wenn die Wohnung verkauft werden musste.</param>
/// <param name="Schulden">Was davon die Schulden bezahlt hat.</param>
/// <param name="Leute">Was Menschen dieser Welt bekommen haben.</param>
/// <param name="Wartet">Was für Kinder aufgehoben ist.</param>
/// <param name="Draussen">Was Partner und erwachsene Kinder bekommen haben, die nur ein Name sind.</param>
/// <param name="Verfallen">Es gibt niemanden.</param>
public sealed record Nachlass(int Wer, int Da, int Schulden, int Leute, int Wartet, int Draussen, int Verfallen) : Meldung;
/// <summary>Jemand hat geerbt.</summary>
public sealed record Geerbt(int Wer, int Von, int Geld, bool Wohnung, int Sachen) : Meldung;
