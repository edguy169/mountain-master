namespace MountainMaster.Kern.Karriere;

public enum Zahlgrund : byte { Reise, Ausruestung, Genehmigung, Traeger, Essen, Wohnen, Rettung, Familie, Umzug, Lernen, Sonstiges, Fahrzeug, Kreditrate, Versicherung }
public enum Einnahme : byte { Lohn, Verein, Firma, Stiftung, Foerderer, Buch, Vortrag, Film, Fuehren, Verkauf, Sonstiges, Presse, Werbung, Kredit, Familie, Zurueck }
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
public enum Fahrzeug : byte { Keins, Motorrad, KleinesAuto, GrossesAuto }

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

/// <summary>Bekommt jemand in dieser Zeit frei, und was kostet es ihn (P79)?</summary>
/// <param name="VerlorenerLohn">M für die Tage, die nicht bezahlt sind.</param>
/// <param name="Kuendigung">Er bekommt nur frei, wenn er kündigt.</param>
public sealed record Urlaubsauskunft(bool Geht, int VerlorenerLohn, bool Kuendigung);

/// <summary>Anschluss von Thema 6, Geld (WM5.1 bis WM5.4): Konto, Beruf, Urlaub, Wohnung, Ausrüstung und Geldgeber.</summary>
public interface IGeld
{
    // ---- Fragen ----
    /// <summary>Kennung des Berufs wie in daten/karriere.json, zum Beispiel TEACHER.</summary>
    string Beruf(int wer);
    /// <summary>Arbeitet er an diesem Tag? Nein am Wochenende, im Urlaub, außerhalb der Saison oder krank.</summary>
    bool Arbeitet(int wer, DateOnly tag);
    /// <summary>M im Monat, mit dem Lohn seines Landes (P160). Saisonarbeit und Führen sind gleichmäßig aufs Jahr verteilt.</summary>
    int Lohn(int wer);
    /// <summary>Der Kontostand heute. Bei anderen wird erst hier nachgerechnet, was seit dem letzten Mal dazukam (P145). Unter null sind es Schulden.</summary>
    int Konto(int wer);
    /// <summary>Was im Monat übrig bleibt, kann auch weniger als nichts sein.</summary>
    int Ueberschuss(int wer);
    Urlaubsauskunft Urlaub(int wer, DateOnly von, DateOnly bis);
    /// <summary>Hat er dieses Teil, heil und passend? Kennung wie in daten/ausruestung.json.</summary>
    bool Hat(int wer, string teil);
    /// <summary>Was ihm für diese Art von Fahrt an Ausrüstung fehlt, in M.</summary>
    int FehlendeAusruestung(int wer, string ziel, Fahrtart art);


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
    /// <summary>So viel Kredit auf fünf Jahre traut er sich für ein großes Projekt oder seinen Lebenstraum (P220). Mit Partner entscheidet er das nicht allein, das fragt man bei Thema 3 (P259).</summary>
    int TrautSichKredit(int wer, bool traum) => 0;
    /// <summary>Wie viele Stufen dem Partner am gemeinsamen Leben fehlen, 0 wenn er zufrieden ist. Jede kostet im halben Jahr 5 Sympathie (P264).</summary>
    /// <param name="zuege">Eigenschaften des Partners, die deutschen Namen in kleinen Buchstaben.</param>
    int FehltAmLeben(int wer, IReadOnlyCollection<string> zuege, double sympathie) => 0;
    /// <summary>Die größte Wohnung, für die Anzahlung und Bank heute reichen, nichts wenn es für keine reicht (P264).</summary>
    Wohnung? KannKaufen(int wer) => null;
    /// <summary>Was eine Versicherung für diese Tour kosten würde (P151).</summary>
    Versicherungsauskunft Versicherung(int wer, string ziel, int schwersteStelle, bool allein, bool winter, DateOnly tag, bool ohneSeil = false) => new(Versicherungsnein.Keins, 10, 1);

    // ---- Bitten ----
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
    /// <summary>Nach einer Trennung: So viele Kinder leben beim anderen, für jedes zahlt er bis zu diesem Tag Unterhalt (P202).</summary>
    void SetzeUnterhalt(int wer, int kinder, DateOnly bis) { }
    void SetzeAlpenverein(int wer, bool mitglied) { }
    /// <summary>Versichert ihn für diese Fahrt. Was er dabei angibt, gilt. Klettert er etwas anderes, zahlt sie nichts.</summary>
    bool Versichere(int wer, int fahrtNr, int schwersteStelle, bool allein, bool winter) => false;
    /// <summary>Die Rechnung nach einem Einsatz (P151). Alle Geretteten teilen sie sich. Wer abgesichert ist, zahlt nichts, bei allen anderen geht sie sofort vom Konto ab, auch in die Schulden.</summary>
    /// <param name="geschwindelt">Sie sind etwas anderes geklettert als angegeben.</param>
    void BezahleRettung(IReadOnlyList<int> gerettet, string ziel, int kosten, bool geschwindelt = false) { }
    /// <summary>Die eigene Figur beim Erstellen: Beruf und Startgeld sind frei wählbar (P186).</summary>
    void BeginneMit(int wer, string beruf, int geld) { }
    /// <summary>Er fängt diesen Beruf an, oder die Ausbildung dazu, wenn er sie noch braucht. Gibt nein, wenn er es nicht darf.</summary>
    bool WechsleBeruf(int wer, string beruf) => false;
    void Kuendige(int wer) { }
    /// <summary>Sein Beruf verbaut ihm eine geplante Tour (P228), weil ihm die Zeit oder das Geld fehlt. Andere wechseln dann, wenn es ihnen das Klettern wert ist. Gibt ja, wenn er gewechselt hat.</summary>
    bool BerufVerbautTour(int wer, bool fehltZeit) => false;
    /// <summary>Er kommt zu spät von dieser Fahrt, weil er gerettet wurde oder jemandem in Not geholfen hat. Dann fehlt nur der Lohn (P79). Muss vor <see cref="FahrtVorbei"/> kommen.</summary>
    void Entschuldige(int wer, int fahrtNr) { }
    /// <summary>Er muss bezahlen, auch wenn er es nicht hat. Was fehlt, bleibt als Schuld stehen (P79).</summary>
    void Muss(int wer, int betrag, Zahlgrund wofuer) { if (!Zahle(wer, betrag, wofuer)) Zahle(wer, Math.Max(0, Konto(wer)), wofuer); }
    /// <summary>Bezahlt etwas. Gibt nein und bucht nichts, wenn das Geld nicht reicht.</summary>
    bool Zahle(int wer, int betrag, Zahlgrund wofuer);
    void Bekomme(int wer, int betrag, Einnahme woher);
    /// <summary>Nimmt Urlaub oder kündigt, so wie es <see cref="Urlaub"/> gesagt hat. Gibt nein, wenn es nicht geht.</summary>
    bool NimmFrei(int wer, DateOnly von, DateOnly bis);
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
