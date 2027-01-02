using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Seiten.Spiel;

/// <summary>Ein Team vor der Tour. Die Leute stehen in der Kartei, hier nur ihre Nummern.</summary>
public sealed class TeamStand
{
    public List<int> Leute { get; set; } = new();
    /// <summary>Wer gerade nicht mitkäme, weil man Solo eingestellt hat. Blättert man zurück, sind sie wieder da, erst mit dem Losgehen sind sie weg (FIX-13, Fund 43).</summary>
    public List<int> Geparkt { get; set; } = new();
    /// <summary>Wohin ein weiteres Team geht (P328). Beim eigenen leer, dort gilt die Auswahl der Tour.</summary>
    public string Berg { get; set; } = "";
    public string Route { get; set; } = "";
}

/// <summary>Ein Teil in einem Rucksack. Ohne Modell ist es Material, Essen oder Gas.</summary>
public sealed class Packstueck
{
    /// <summary>Kennung wie in daten/ausruestung.json, dazu fixseil, abseilhaken und essen.</summary>
    public string Teil { get; set; } = "";
    public string Modell { get; set; } = "";
    /// <summary>Beim Essen die Tagesrationen, sonst die Stückzahl.</summary>
    public double Menge { get; set; } = 1;
    public double Kg { get; set; }
    /// <summary>In der Karriere: wem es gehört, 0 sonst.</summary>
    public int Wessen { get; set; }
}

/// <summary>Was jemand beim Erstellen eines Kletterers gerade eingestellt hat.</summary>
public sealed class Entwurfstand
{
    public string Land { get; set; } = ""; public string Heimat { get; set; } = ""; public int Alter { get; set; } public bool Sherpa { get; set; } public bool Frau { get; set; }
    public string Vorname { get; set; } = ""; public string Nachname { get; set; } = ""; public AussehenWahl Aussehen { get; set; } = new();
    public Talentstufe Talent { get; set; } public Schwerpunkt Schwerpunkt { get; set; } public int Punkte { get; set; } public byte[] Werte { get; set; } = Array.Empty<byte>(); public List<string> Eigenschaften { get; set; } = new();
    /// <summary>Wen man ändert, 0 bei einem neuen.</summary>
    public int Nummer { get; set; }
    /// <summary>Der Name ist selbst geschrieben.</summary>
    public bool NameSelbst { get; set; }
    /// <summary>Kommt er aus einer Vorlage, zählen keine Punkte. 0 ohne Vorlage.</summary>
    public int Stufe { get; set; }
    /// <summary>Womit sein Verschleiß gewürfelt ist, 0 ohne, leer noch gar nicht.</summary>
    public long? Verschleiss { get; set; }
    /// <summary>Wer geändert wird, wie er vorher war. Ohne Änderung bleibt er genau derselbe (FIX-13, Fund 90).</summary>
    public string Vorher { get; set; } = ""; public DateOnly? Geburtstag { get; set; } public string Liste { get; set; } = ""; public bool EigenesGesicht { get; set; }
}

/// <summary>Was man bei einem Berg eingestellt hatte. Blättert man weg und wieder hin, steht es noch da.</summary>
public sealed class Bergwahlstand { public string Route { get; set; } = ""; public Planlinie? Linie { get; set; } public bool ErstAnsehen { get; set; } public string Abstieg { get; set; } = ""; }

/// <summary>Eine fertige Packliste und wofür sie gilt.</summary>
public sealed class Packstand { public List<List<Packstueck>>? Liste { get; set; } public string Fuer { get; set; } = ""; public int Naechte { get; set; } public int? Tragtiere { get; set; } public bool OhneLinieVon { get; set; } }

/// <summary>Alles, was man vor der Tour gewählt hat. Steht so im Spielstand.</summary>
public sealed class Zustand
{
    /// <summary>Es geht gegen die Uhr (SPIELTEST-2, Punkt 18). Dazu die besten eigenen Zeiten, sie bleiben über die Touren hinweg.</summary>
    public bool AufZeit { get; set; } public Dictionary<string, Eigenzeit> Bestzeiten { get; set; } = new();
    /// <summary>neu oder weiter, solange man die eigene Figur für die Karriere baut, sonst leer. Dazu ihr Beruf, leer heißt, wie es kommt (P186).</summary>
    public string Karriere { get; set; } = ""; public string Startberuf { get; set; } = "";
    /// <summary>klettern oder abenteuer (S8.2).</summary>
    public string Art { get; set; } = "klettern";
    public Abenteuerauswahl? Abenteuer { get; set; }
    /// <summary>Ordner der Karte, Kennung des Bergs und der Route.</summary>
    public string Gebiet { get; set; } = ""; public string Berg { get; set; } = ""; public string Route { get; set; } = "";
    public int Jahr { get; set; } = 1963; public int Monat { get; set; } = 6;
    public Expeditionsart Stil { get; set; } = Expeditionsart.Alpinstil;
    /// <summary>Wie er zuletzt im Alpinstil gehen wollte: mit Partnern, allein oder allein ohne Seil.</summary>
    public Expeditionsart AlpinWar { get; set; } = Expeditionsart.Alpinstil;
    /// <summary>Niemand zieht sich an einem Haken hoch (P126).</summary>
    public bool Frei { get; set; }
    /// <summary>Statt einer Route: erst ansehen. Die Tour beginnt dann am Ausgangspunkt ohne Linie.</summary>
    public bool ErstAnsehen { get; set; }
    /// <summary>Der Berg steht noch nicht fest, nur der Ausgangspunkt (Merkliste 10). <see cref="Anweg"/>: so viele Tage geht man von dort zum gewählten Berg.</summary>
    public bool BergOffen { get; set; }
    public int Ausgang { get; set; }
    public int Anweg { get; set; }
    /// <summary>Wie viele Hochträger mitgehen, 0 wo es keine gibt oder der Stil keine hat.</summary>
    public int Hochtraeger { get; set; }
    /// <summary>Wer hier als zahlender Gast einer Firma mitgeht.</summary>
    public List<int> Gaeste { get; set; } = new();
    /// <summary>Die gewählte Zahl je Stil, was bei „frei“ stand, bevor man ohne Seil einstellte, und der Stil, den es an einem Berg ohne Hochträger nicht gab. So geht beim Blättern nichts verloren.</summary>
    public Dictionary<Expeditionsart, int> HochtraegerJe { get; set; } = new(); public bool FreiVorher { get; set; } public Expeditionsart? Stilwunsch { get; set; }
    public Dictionary<string, Bergwahlstand> JeBerg { get; set; } = new();
    /// <summary>Berg und Route, die es in dem Jahr nicht gibt, durch das man gerade blättert. Leer, wenn alles gilt, was dasteht.</summary>
    public string Bergwunsch { get; set; } = ""; public string Routenwunsch { get; set; } = "";
    /// <summary>Vom Spieler gewählte Zahl der Tragtiere, null nimmt den Vorschlag des Leiters (P349).</summary>
    public int? Tragtiere { get; set; }
    /// <summary>Geht die eigene Figur oben mit Flasche? Die anderen entscheiden selbst (EICHEN-P).</summary>
    public bool Flaschen { get; set; }
    /// <summary>Wem der Spieler als Leiter gesagt hat, dass er eine nehmen soll.</summary>
    public List<int> Flaschenpflicht { get; set; } = new();
    public bool Funk { get; set; }
    public bool Radio { get; set; }
    /// <summary>Jemand weiß, wohin sie gehen und wann sie zurück sein wollen (RETTUNG Punkt 1).</summary>
    public bool Bescheid { get; set; } = true;
    /// <summary>Worum es ihm geht (P183): 0 Gipfel, 1 Route, 2 beides, 3 egal.</summary>
    public int Worum { get; set; }
    /// <summary>Die Route für den Weg hinunter, leer, wenn die Figur selbst wählt (Punkt 8).</summary>
    public string Abstieg { get; set; } = "";
    /// <summary>Das Spiel speichert von selbst, freies Laden gibt es nicht (P22).</summary>
    public bool EndgueltigerTod { get; set; } = true;
    public List<TeamStand> Teams { get; set; } = new();
    public int GezeigtesTeam { get; set; }
    /// <summary>Welche Stufe der Vorlagen gezeigt wird, von 0 (Amateur) bis 4 (Elite).</summary>
    public int Vorlage { get; set; } = 2;
    /// <summary>Beim Würfeln die gewählte Stufe nehmen statt einer, die zur Route passt (FIX-15 B, Fund 7).</summary>
    public bool StufeFest { get; set; }
    /// <summary>Woher jemand kommt, 0 selbst erstellt, sonst seine Stufe, negativ wenn sie gewürfelt ist.</summary>
    public Dictionary<int, int> Woher { get; set; } = new();
    /// <summary>Wer die Expedition leitet, als Nummer der Person. 0 oder jemand, der nicht mehr im Team ist, heißt man selbst (SPIELTEST-2, Punkt 5).</summary>
    public int Leitet { get; set; }
    public Entwurfstand? Neu { get; set; }
    public int Profil { get; set; }
    /// <summary>Die Leute haben schon eine Tour hinter sich und bleiben, auch wenn sie einmal gewürfelt waren.</summary>
    public bool Bewaehrt { get; set; }
    /// <summary>War er schon auf der Seite Team?</summary>
    public bool TeamGesehen { get; set; }
    /// <summary>Je Person ein Rucksack, zuletzt was am Ausgangspunkt bleibt. Null, solange noch keiner gepackt hat.</summary>
    public List<List<Packstueck>>? Packliste { get; set; }
    /// <summary>Wofür gepackt ist. Ändert sich etwas davon, packt die Figur neu.</summary>
    public string GepacktFuer { get; set; } = "";
    /// <summary>Was für eine andere Route, Zeit oder Gruppe schon gepackt war. Blättert man zurück, liegt es wieder so da (FIX-13, Fund 24).</summary>
    public Dictionary<string, Packstand> Gepackt { get; set; } = new();
    /// <summary>Wann die Flaschen aufgesetzt werden, wenn jeder seine eigenen trägt (P176).</summary>
    public Entscheiden.Flaschenplan Flaschenplan { get; set; } = Entscheiden.Flaschenplan.AmGipfeltag;
    /// <summary>Um diese Stunde gehen sie los, null wann die Figur es für richtig hält.</summary>
    public int? Losgehzeit { get; set; }
    /// <summary>Nach einer gescheiterten Tour gewählt: vor dem Losgehen erst die Route ansehen.</summary>
    public bool ErstErkunden { get; set; }
    /// <summary>Der Kletterer aus der durchgespielten Kindheit, er darf in Einzeltouren mit (Rest aus FIX-15 A).</summary>
    public int Kindkletterer { get; set; }
    /// <summary>Wann spätestens umgekehrt wird, null heißt wie bisher (FIX-15, F16).</summary>
    public int? Umkehrstunde { get; set; }
    /// <summary>So viele Nächte rechnet der Planer.</summary>
    public int Naechte { get; set; }
    /// <summary>Eigene Linien und die Route, wenn sie in der 3D-Ansicht gewählt ist.</summary>
    public Linienvorrat Linien { get; set; } = new();
    /// <summary>Startzahl der Welt, aus dem Würfel abgelesen, ohne zu würfeln.</summary>
    public long Weltsaat { get; set; } = 1;
    /// <summary>Ganz oder Gleich18, solange man den Jungen für die Kindheit baut, sonst leer (WM-KIND).</summary>
    public string Kindheit { get; set; } = ""; public string Kindheitsregion { get; set; } = ""; public string Kindheitsort { get; set; } = "";
    /// <summary>Eine Tour aus der Kindheit, dazu der Name des Ziels, wenn es keiner der Berge aus der Liste ist.</summary>
    public bool Kindertour { get; set; } public string Kinderberg { get; set; } = "";
    /// <summary>Eine eigene Tour von 15 bis 17, und mit wem: freund, allein oder ohne_seil.</summary>
    public bool Eigene { get; set; } public string Mit { get; set; } = "";
    /// <summary>In der Karriere die Nummer der Fahrt, zu der das alles gehört, minus 1, wenn man zuhause nur einen Berg ansieht, 0 bei einer einzelnen Tour (WM-SEITEN).</summary>
    public int Fahrt { get; set; }
    /// <summary>Der erste Tag der Führung, die man gerade selbst spielt.</summary>
    public DateOnly Fuehrung { get; set; } public int Fuehrungstage { get; set; }
    /// <summary>Der Name für die neue Route und was oben herauskam, solange man noch auf dem Rückmarsch ist.</summary>
    public string Taufname { get; set; } = ""; public Zwischenergebnis? Ergebnis { get; set; }
    /// <summary>Für wen die Rucksäcke gepackt sind, in derselben Reihenfolge.</summary>
    public List<int> Gepackte { get; set; } = new();
    /// <summary>Der Wochenplan der Kindheit ist aufgeschlagen.</summary>
    public bool Kinderplan { get; set; }
    /// <summary>Der Mentor hat gewarnt und wartet auf die Antwort (FIX-15, F05).</summary>
    public bool Kinderwarnung { get; set; }
    /// <summary>Man war schon auf einer Expedition, die Runden zum Anpassen muss niemand mehr erklären (P173, FIX-15 F20).</summary>
    public bool ExpeditionGemacht { get; set; }
    /// <summary>Die Kindheit kam über den Knopf der Startseite (FIX-15). Solange der World Mode zu ist, endet sie dort.</summary>
    public bool OhneWelt { get; set; }
}

/// <summary>Was die Seiten über die laufende Tour wissen müssen und nicht schon im Kern steht.</summary>
public sealed class Tourstand
{
    /// <summary>Das Tempo, das er für seine Seilschaft will: 0 wie gewohnt, 1 vorsichtig, 2 schnell (FIX-15, F10).</summary>
    public int Tempo { get; set; }
    public bool Laeuft { get; set; }
    /// <summary>Die Szenen laufen. Vorher und dazwischen sind sie am Ausgangspunkt oder in einem Lager.</summary>
    public bool Unterwegs { get; set; }
    public bool Expedition { get; set; }
    /// <summary>Null, wenn geklettert wird.</summary>
    public Abenteuerstandseite? Abenteuer { get; set; }
    /// <summary>Gerade läuft nur eine Erkundung, die eigentliche Tour kommt danach.</summary>
    public bool Erkundet { get; set; }
    /// <summary>Was der letzte Tag am Berg gebracht hat, in ganzen Sätzen, und bis wohin die Seile vorher hingen (SPIELTEST-2, Punkt 14).</summary>
    public List<string> Abend { get; set; } = new();
    /// <summary>Diese Leute wollte der Spieler losschicken, obwohl er damit sein Wort bricht. Er wird noch einmal gefragt (P235).</summary>
    public int[]? Wortbruch { get; set; }
    /// <summary>Zurück am Ausgangspunkt, was noch kommt, ist offen (SPIELTEST-2, Punkt 6).</summary>
    public string Ruf { get; set; } = "";
    public string Gruppenfrage { get; set; } = ""; public List<string> Gruppengruende { get; set; } = new();
    /// <summary>Der Weg, den ein Begleiter statt der Idee des Spielers vorschlägt, und sein Knopf dazu (P182). Ohne Gegenvorschlag leer.</summary>
    public Planlinie? Gegenweg { get; set; } public string Gegenknopf { get; set; } = "";
    public List<int> Ohne { get; set; } = new();
    public bool Zurueck { get; set; }
    /// <summary>Wer vom Team nicht mehr dabei ist und warum (FIX-14, Punkte 1 bis 3).</summary>
    public List<Fehlender> Fehlen { get; set; } = new();
    /// <summary>Die Lawinen, die jemanden von ihnen erfasst haben, für den Bericht.</summary>
    public List<Leiten.Tourlawine> Lawinen { get; set; } = new();
    /// <summary>Was auf den eigenen Etappen einer Expedition geschah, für den Bericht. Den Tod hält die Expedition selbst fest.</summary>
    public List<Leiten.Tourvorfall> Vorfaelle { get; set; } = new();
    /// <summary>Unfälle und Rettungen, die im Lager gemeldet wurden. Der Abend leert die Meldungen, der Bericht kommt erst am Ende.</summary>
    public List<Lagervorfall> ImLager { get; set; } = new();
    /// <summary>Was bei den früheren Zielen dieser Tour herauskam, je Zeile Name, Wert und Art.</summary>
    public List<List<string[]>> Ziele { get; set; } = new();
    public Tourbericht? Letzter { get; set; }
    public bool NurGemerkt { get; set; }
    /// <summary>Für ein neues Ziel wird gerade gewählt und gepackt, das Alte gilt noch.</summary>
    public bool NeuesZiel { get; set; }
    public bool Umbesetzen { get; set; }
    public string BergVorher { get; set; } = "";
    public string RouteVorher { get; set; } = "";
    public Planlinie? LinieVorher { get; set; }
    public Planlinie? LinieVon { get; set; }
    public List<int> TeamVorher { get; set; } = new();
    /// <summary>Der Spieler setzt gerade die Lager in der Bergzeichnung.</summary>
    public bool Lagerwahl { get; set; }
    public int SeileVorher { get; set; } = -1;
    /// <summary>So viele Tage haben sie diese Route am Seil eingeübt (P71).</summary>
    public int Geuebt { get; set; }
    public string GeuebtRoute { get; set; } = "";
    /// <summary>Sie sehen sich den Berg erst an und haben noch keine Route.</summary>
    public bool OhneRoute { get; set; }
    /// <summary>Unten wird gerade für diese neue Linie gepackt. Sie gilt erst, wenn das fertig ist.</summary>
    public bool Packt { get; set; }
    /// <summary>Auf Zeit: So lange glaubt die Figur hinauf zu brauchen.</summary>
    public double ZeitErwartet { get; set; }
    public Planlinie? NeueLinie { get; set; }
    /// <summary>Was gepackt war, bevor man sich eine neue Linie ansah. Mit Back gilt es wieder (FIX-13, Fund 24).</summary>
    public Packstand? PackVorher { get; set; }
    /// <summary>So viele Tage vergingen vor der Erkundung unten und mit ihr, für den Bericht.</summary>
    public int TageGewartet { get; set; }
    public int TageErkundet { get; set; }
    /// <summary>Die Nummer der eigenen Figur auf dieser Tour.</summary>
    public int Ich { get; set; }
    public List<int> Leute { get; set; } = new();
    public DateOnly Beginn { get; set; }
    public Tourbericht? Bericht { get; set; }
    public Eigenergebnis? Ergebnis { get; set; }
    /// <summary>Der Bericht, festgeschrieben, als die Tour zu Ende war: je Zeile Name, Wert und Art. Was danach noch geschieht, ändert ihn nicht mehr (FIX-14, Punkt 5). Null bei älteren Spielständen.</summary>
    public List<string[]>? Zeilen { get; set; }
    /// <summary>„What happened after“, je Zeile Tag und Satz, null, solange es niemand sehen wollte. Und ob es gerade zu sehen ist.</summary>
    public List<string[]>? Danach { get; set; }
    public bool ZeigtDanach { get; set; }
    /// <summary>Was beim Warten unten eben passiert ist, je ein Satz. Steht im Fenster, bis der Spieler es gelesen hat.</summary>
    public List<string> Unglueck { get; set; } = new();
    public List<Verlust> Verluste { get; set; } = new();
    // Was gerade über der Seite liegt
    public string Frage { get; set; } = "";
    public string Blatt { get; set; } = "";
    public string Taufhinweis { get; set; } = "";
    public int ProfilVon { get; set; }
    public int MorgenGruppe { get; set; }
    public List<int> MorgenLeute { get; set; } = new();
    public string MorgenAufgabe { get; set; } = "";
    public bool MorgenRuhig { get; set; }
    /// <summary>Von Hand eingeteilt, sonst gilt der Vorschlag des Leiters.</summary>
    public List<HandAuftrag> VonHand { get; set; } = new();
    /// <summary>Die Aufträge des Tages, an dem man gerade selbst unterwegs ist. Gerechnet wird der Tag erst danach.</summary>
    public List<HandAuftrag> Heute { get; set; } = new();
    /// <summary>Wie der Spieler Etappen spielen will, sobald er es einmal gesagt hat. Vorher gilt die Voreinstellung (P36).</summary>
    public Entscheiden.Spielweise? Weise { get; set; }
    /// <summary>So viele Tagesmeldungen gab es vor dem letzten Tag. Nur was danach kam, ist neu.</summary>
    public int Gemeldet { get; set; }
    /// <summary>Die Hochträger einer Tour im Alpinstil, höchstens zwei (P29).</summary>
    public List<int> Traeger { get; set; } = new();
    /// <summary>Warum es zuletzt anhielt.</summary>
    public List<Haltegrund> Gruende { get; set; } = new();
    /// <summary>Und um wen und welches Lager es dabei ging.</summary>
    public Dictionary<Haltegrund, Haltangabe> Haltangaben { get; set; } = new();
    /// <summary>Was vom Ausgangspunkt aus und auf früheren Etappen passiert ist. Die Szenen der laufenden Tour stehen im Tagebuch des Kerns.</summary>
    public List<Tagebucheintrag> Tagebuch { get; set; } = new();
}
/// <param name="Ruhig">Gilt an jedem ruhigen Tag, bis man es ändert.</param>
/// <param name="Gerettet">Gerettet, sonst ein schwerer Unfall.</param>
public sealed record Lagervorfall(int Wer, DateOnly Tag, bool Gerettet);
public sealed record HandAuftrag(int Wer, Tagwerk Was, int Von, int Nach, int Gruppe, bool Leicht = false, int Mit = 0, bool Frei = false, bool Ruhig = false)
{
    public Tagesauftrag Auftrag => new(Wer, Was, Von, Nach, Gruppe, Leicht, Mit, Frei);
    public static HandAuftrag Aus(Tagesauftrag a, bool ruhig = false) => new(a.Wer, a.Was, a.Von, a.Nach, a.Gruppe, a.Leicht, a.Mit, a.Frei, ruhig);
}
public sealed record Tagebucheintrag(DateOnly Tag, int Uhr, string Text);
/// <summary>Die Tour ist zu Ende. Was im Bericht steht, sagt der Kern, hier steht nur, was die 3D-Ansicht dazu zeigt.</summary>
public sealed class Tourbericht
{
    public DateOnly Tag { get; set; }
    /// <summary>Die Route, die sie gegangen sind, vom Ausgangspunkt hinauf.</summary>
    public Planlinie? Linie { get; set; }
    /// <summary>Bis zu diesem Glied sind sie gekommen.</summary>
    public int Glied { get; set; }
    /// <summary>Der Weg hinunter, auf dem Bild nur schwach zu sehen (SPIELTEST-2, Punkt 29).</summary>
    public int[] Ab { get; set; } = Array.Empty<int>();
    /// <summary>Die eigene Linie war neu, und man ist sie als Erster ganz geklettert. Dann darf man ihr einen Namen geben (SPIELTEST-2, Punkt 16).</summary>
    public bool Erste { get; set; }
    /// <summary>Die Namen, die gerade zur Wahl stehen, und wie oft gewürfelt wurde.</summary>
    public List<string> Vorschlaege { get; set; } = new(); public int Wurf { get; set; }
    /// <summary>Auf Zeit: Stunden vom Losgehen bis oben, und die beste, die man vorher kannte. 0 heißt keine.</summary>
    public double Zeit { get; set; } public double BesteVorher { get; set; }
    /// <summary>Nach einer gescheiterten Tour: was man ändern kann, in der Reihenfolge aus P183, und die frühere Stunde zum Losgehen.</summary>
    public List<Kern.Leiten.Planaenderung> Nochmal { get; set; } = new(); public int? Frueher { get; set; }
}

/// <summary>Einer vom Team, der nicht mehr mitgeht.</summary>
/// <summary>Jemand, der beim Warten am Fuß des Bergs gestorben ist. Die Tour danach kennt ihn nicht mehr, der Bericht schon (WM-FUNDE, O F17).</summary>
public sealed class Verlust { public int Wer { get; set; } public DateOnly Tag { get; set; } public string Satz { get; set; } = ""; }
public sealed class Fehlender { public int Wer { get; set; } public Kern.Notfall.Verbleib Was { get; set; } public Zustandsart? Leiden { get; set; } }
