using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Seiten;

/// <summary>
/// Woher die Seiten ihre Werte haben. Die Seiten kennen nur diese Liste, dahinter steht der Kern (<see cref="Spiel.Spielwerte"/>).
/// Jede Funktion ohne Rückgabe ist eine Auswahl des Spielers.
/// </summary>
public interface ISeitenwerte
{
    /// <summary>Läuft gerade eine geführte Übungstour der Kindheit, und wohin geht sie?</summary>
    bool Uebungstour => false; string Uebungsziel => "";
    /// <summary>Ist die eigene Figur eine Frau? Außerhalb einer Karriere (TEXTE 3).</summary>
    bool IchBinFrau => false;
    /// <summary>Einmal beim Start, wenn die Daten gelesen sind. Danach wird nichts mehr nachgeladen.</summary>
    void Bereite();
    /// <summary>Nein, wenn beim Start Dateien fehlten. Dann lässt sich keine Tour anfangen.</summary>
    bool Bereit { get; }
    /// <summary>Betritt die gewählte Gegend, wenn man noch nicht dort ist. Alles, was mit dem Gelände rechnet, geht danach sofort.</summary>
    void Vorbereiten();

    /// <summary>Alles, was im Spielstand stehen muss, und zurück.</summary>
    JsonObject Stand();
    void Uebernehme(JsonObject stand);
    /// <summary>Eine neue Tour beginnt, die alte Auswahl ist weg.</summary>
    void NeueTour();
    /// <summary>Ja vom Losgehen bis zum Bericht. Dann speichert das Spiel beim Beenden.</summary>
    /// <summary>Beim Start ging etwas schief, es gibt nichts zu spielen.</summary>
    void NichtBereit();
    bool TourLaeuft { get; }
    /// <summary>Vor der Tour gewählt (P22). Ja heißt, das Spiel speichert von selbst, und freies Laden gibt es nicht. Nein heißt, man speichert und lädt, wann man will.</summary>
    bool EndgueltigerTod { get; }

    // Wo und wann
    JsonObject Ziel();
    /// <summary>Alles, was vor der Tour gewählt ist, und dasselbe wieder einsetzen, wenn ein Klick schiefging.</summary>
    object Gewaehltes();
    void Zurueck(object vorher);
    void ZielAendern(string zeile, int richtung);
    /// <summary>Es ist etwas gefragt, auch wenn noch keine Tour läuft.</summary>
    bool FrageOffen { get; } bool FrageNachEigenemTag { get; } DateOnly? Todestag(int wer);
    void ZielWuerfeln();
    JsonObject Gegend();
    void GegendNehmen(string karte, string berg);

    // Team
    JsonObject Team();
    void TeamZeigen(int team);
    void TeamDazu();
    void TeamWeg();
    void TeamWuerfeln();
    /// <summary>Vom Ziel zum Team: Wer am Anfang dabei war und sich die gewählte Route nicht zutraut, wird ausgetauscht (P334).</summary>
    void TeamZurRoute();
    void TeamZielAendern(string zeile, int richtung);
    void VorlageAendern(int richtung);
    void StufeUmschalten();
    void AusVorlage();
    void GewuerfeltDazu();
    void PersonWeg(int nr);

    // Neuer Kletterer
    void NeuBeginnen();
    void NeuBearbeiten();
    void NeuFertig();
    JsonObject Heimat();
    void HeimatAendern(string zeile, int richtung);
    void HeimatWuerfeln();
    JsonObject Aussehen();
    void AussehenAendern(string zeile, int richtung);
    void AussehenWuerfeln();
    void GeschlechtWaehlen(bool frau);
    void NameSchreiben(string vorname, string nachname);
    void NameWuerfeln();
    JsonObject Talent();
    void TalentAendern(string zeile, int richtung);
    void TalentWuerfeln();
    void FaehigkeitAendern(string id, int richtung);
    JsonObject Charakter();
    void EigenschaftUmschalten(string id);
    void CharakterWuerfeln();

    // Packliste
    JsonObject Packliste();
    void Verschieben(int von, int teil, int nach);
    void NeuPacken();
    /// <summary>Ein Tragtier mehr oder weniger auf dem Anmarsch (P349).</summary>
    void TragtiereAendern(int richtung);
    void PackenAendern(string zeile, int richtung);

    // Profil
    JsonObject Profil();
    /// <summary>Welche Person das Profil zeigt.</summary>
    void ProfilWaehlen(int nr);

    // ---- Auf Tour (S6.2). Wer eine Seite zurückgibt, sagt damit, was danach zu sehen ist
    string TourStarten();
    /// <summary>Expedition oder Am Berg, je nachdem, wo die eigene Gruppe gerade ist.</summary>
    string TourSeite { get; }
    void EigenesProfil();

    JsonObject Expedition();
    string JetztErledigen(int nr, int knopf);
    void LagerplatzTu(int feld); void LeiterWaehlen(int nr); bool Umbesetzt { get; } string UmbesetztWeiter(); string UmbesetzenAbbrechen();
    string Vorspulen(string wie);
    void SelbstEinteilen();
    bool MorgenOeffnen(int gruppe);
    JsonObject Morgen();
    void MorgenPerson(string id);
    void MorgenAufgabe(string id);
    void MorgenRuhig();
    void MorgenFertig();
    /// <summary>Die Einteilung geht so nicht, der Grund steht an der Aufgabe. Die Auswahl bleibt offen.</summary>
    bool MorgenGesperrt { get; }

    JsonObject Planung();
    string PlanAendern(string id);
    string AbsagenFragen();
    JsonObject Rollen();
    void RolleAendern(string id, int richtung);
    void RollenVorschlagen();

    JsonObject Frage();
    string Antworte(int nr);

    JsonObject AmBerg();
    string Waehle(int nr);
    string SpielweiseWaehlen(int nr);
    string AbstandWaehlen(int nr);
    string VorsteigenLassen(int nr);
    string SichernSo(int nr);
    string NochEinmal(int nr);
    string EinsatzAbbrechen();
    /// <summary>Schmerztablette oder Aufputschmittel, Antwort ist die Seite danach (FIX-15).</summary>
    string TabletteNehmen(string id);
    /// <summary>Das Tempo, das er für seine Seilschaft will, null heißt wie gewohnt, und die Wahl am Berg (FIX-15).</summary>
    Bewegung.Gangart? Spielertempo => null;
    string TempoWaehlen(int nr);
    int? Spielerumkehr => null;
    /// <summary>Jahr und Namen der Erstbegeher, leer wenn man es nicht weiß (FIX-15, F11).</summary>
    string Erstbegehung(Route r, int jahr) => "";

    void BlattWaehlen(string was);
    JsonObject Blatt();

    JsonObject Bericht();

    // ---- Abenteuer ohne Klettern (S8.2)
    /// <summary>Ja, wenn statt einer Klettertour ein Abenteuer gewählt ist.</summary>
    bool IstAbenteuer { get; }
    JsonObject Proviant();
    void ProviantAendern(string zeile, int richtung);
    void NachschubUmschalten(int ort);
    void ProviantNeu();
    JsonObject Abenteuerseite();
    string AbenteuerWeiter(string wie);
    string AbenteuerTun(string was);
    string AbenteuerWahl(int nr);
    void AbenteuerZeile(string id, int richtung);
    void AbenteuerKarte(bool nah);
    /// <summary>Eine Reliefkarte als Bild, leer wenn es die Kennung nicht gibt.</summary>
    (string Bild, string Rand) Reliefdaten(string schluessel);

    // ---- Kindheit und Jugend (WM-KIND)
    /// <summary>Ja, solange man die Kindheit spielt oder den Jungen dafür baut.</summary>
    bool InKindheit { get; }
    string KindheitBeginnen(bool ganz);
    string KindheitVomStart() => KindheitBeginnen(true);
    /// <summary>Die Karriere ohne Kindheit, oder in derselben Welt mit jemand Neuem weiter (P22, P186). Danach baut man die eigene Figur.</summary>
    string KarriereBeginnen(bool weiter);
    /// <summary>Back auf der ersten Seite von New climber.</summary>
    string NeuAbbrechen();
    /// <summary>Ist der Tod in der Karriere endgültig (P22)? Gewählt wird es auf der Seite New career.</summary>
    bool KarriereEndgueltig { get; set; }
    JsonObject Kindheitsseite();
    string KindheitAntwort(int nr);
    /// <summary>Nein für einen Knopf, der auf einer festen Tour noch nicht dran war. Ohne Kindheit immer ja.</summary>
    bool Freigabe(string seite, string art);
    /// <summary>Ein Pfeil im Wochenplan der Kindheit.</summary>
    void PlanAendern(string zeile, int richtung);
    void PlanOeffnen();
    /// <summary>Von 15 bis 17 plant man eine Tour selbst.</summary>
    string EigeneTour();
    /// <summary>Sucht man mit 14 selbst aus, stehen nur leichte Ziele zur Wahl. Sonst immer ja.</summary>
    bool DarfWaehlen(string karte, string route);
    /// <summary>Welche Seite nach dem Laden kommt, wenn in der Kindheit gerade keine Tour läuft.</summary>
    string KinderNachLaden(string gespeichert);
    /// <summary>Wohin Back und Next auf den Seiten vor der Tour führen, null wie sonst.</summary>
    string? KinderSeite(string von, bool weiter);
    /// <summary>Dasselbe in der Karriere, null, wenn die Seite zu keiner Karriere gehört.</summary>
    string? KarriereSeite(string von, bool weiter) => null;
    /// <summary>Nach jedem Klick am Berg: Die Welt zieht nach. Gibt die Seite, die jetzt kommen muss, sonst nichts.</summary>
    string? KarriereSchritt() => null;
    /// <summary>Wo es nach dem Laden einer Karriere weitergeht, wenn keine Tour läuft.</summary>
    string KarriereNachLaden(string gespeichert) => Seitennamen.Start;
    /// <summary>Was der Mentor auf dieser Seite zeigt, null ohne feste Tour.</summary>
    JsonObject? Lehrblatt(string seite);
    void KarteGedreht();
    string LehreUeberspringen();
    /// <summary>Die Seite nach dem letzten Schritt beim neuen Kletterer.</summary>
    string NachNeu();
    /// <summary>Was nach dem Bericht kommt: die nächste Tour oder die Geschichte der Kindheit.</summary>
    /// <summary>Bei einer Tour auf Zeit die laufende Uhr: zeit, best, stand, art und steht. Sonst leer.</summary>
    JsonObject Zeituhr { get; }
    /// <summary>Wer spielt und wo, für den Namen der Datei.</summary>
    (string Name, string Ort) Standtitel { get; }
    /// <summary>Der Name eines Bergs für die Liste der Spielstände, leer, wenn es ihn nicht mehr gibt.</summary>
    string Bergname(string gebiet, string berg);
    /// <summary>„What happened after“, auf und wieder zu.</summary>
    void ZeigeDanach();
    string NachBericht();
    /// <summary>Der neuen Route einen Namen geben, und drei andere Vorschläge.</summary>
    void TaufeRoute(string name); void WuerfleRoutennamen();

    // ---- Für die 3D-Ansicht (S6.3)
    /// <summary>Ort, Zeit und Figur für die 3D-Ansicht, null wenn es von diesem Berg noch keine Karte gibt.</summary>
    Bergfrage? Berg3D { get; }
    /// <summary>Wo man am Berg gerade ist, null vor der Tour.</summary>
    Tourort? Tourort { get; }
    Linienvorrat Linien { get; }
    /// <summary>Welche Route der Karte gerade geplant ist, leer bei einer eigenen Linie.</summary>
    string GeplanteRoute { get; }
    /// <summary>Diese Route oder Linie wird geplant, am Berg ist es der neue Weg.</summary>
    void RouteNehmen(Planlinie linie);
    /// <summary>Ja, solange man am Berg den Weg noch ändern kann.</summary>
    bool KannUmplanen { get; }
    bool KannAbstieg { get; }
    string AbstiegFragen();
    /// <summary>Was „frei“ auf dieser Route mit Pendeln heißt, sonst leer (P346).</summary>
    string Freihinweis(string route);
    /// <summary>So viele Nächte rechnet das eigene Team auf dieser Route, überall dieselbe Zahl (FIX-13, Fund 75). Nichts, wenn es Lager gibt: Dann zählt der Plan der Expedition.</summary>
    int? Naechteplan(string route);
    bool GehtFrei(string route);
    bool PruefeFrei();
    /// <summary>Basislager oder Ausgangspunkt der laufenden Tour mit seinem Namen. Feld minus 1 heißt, das steht noch nicht fest.</summary>
    (int Feld, string Name) Ausgang => (-1, "");
    /// <summary>Was die eigene Expedition gerade am Berg hat, für die 3D-Ansicht: Lager und Lasten. Leer ohne Expedition.</summary>
    IReadOnlyList<Lagerplatz> Lagerplaetze => Array.Empty<Lagerplatz>();
    /// <summary>Die Felder, über denen schon Fixseile der Expedition hängen, vom Lager hinauf.</summary>
    IReadOnlyList<int> Seilfelder => Array.Empty<int>();
    /// <summary>Unten am Ausgangspunkt kann man die Route noch wechseln (P323).</summary>
    bool KannWechseln { get; }
    /// <summary>Es ist noch keine Route gewählt, man sieht sich den Berg erst an.</summary>
    bool OhneRoute { get; }
    /// <summary>Unten wird gerade für eine neue Route gepackt.</summary>
    bool Packt { get; }
    string NachRoute { get; }
    /// <summary>Die Seite mit den bekannten Routen öffnen.</summary>
    string RouteSuchen();
    string PackenAbbrechen();
    string FertigGepackt();
    /// <summary>Wie eine Route in der gewählten Sprache heißt, null wenn nur die Karte einen Namen hat. Steht sie auf mehreren Karten, gilt die genannte, sonst die gewählte.</summary>
    string? Routenname(string id, string karte = "");
    /// <summary>Datum, Ort, Wetter und Menü links für Seiten, die es auch auf Tour gibt. Leer, solange keine Tour läuft.</summary>
    JsonObject Leiste(string seite);
    JsonObject EigenerKopf();
}
