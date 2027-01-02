namespace MountainMaster.Kern.Karriere;

/// <summary>Eine Route oder mögliche Linie an einem Ziel, wie man sie ohne Karte kennt (P222).</summary>
/// <param name="Name">Leer, solange sie niemand geklettert ist. Den Namen gibt ihr der Erste.</param>
/// <param name="Bekannt">Nein bei einer möglichen Linie, die noch niemand geklettert ist.</param>
/// <param name="Jahr">Jahr der ersten Begehung, 0 wenn unbekannt.</param>
/// <param name="Fels">Schwerste Stelle im Fels, 0 bis 10.</param>
/// <param name="Eis">Schwerste Stelle in Eis und Firn, 0 bis 10.</param>
/// <param name="Hoehenmeter">Höhenmeter hinauf, 0 wenn unbekannt.</param>
/// <param name="Stunden">So lange braucht ein gewöhnliches Team hinauf, nur bei möglichen Linien, sonst 0.</param>
/// <param name="InDerWand">Sie endet mitten in der Wand, danach wird abgeseilt (P340).</param>
/// <param name="Gefahr">Schlimmste Gefahr auf ihr in Stufen, nur bei möglichen Linien, sonst 0.</param>
public sealed record Fernroute(string Id, string Name, bool Bekannt, int Jahr, int Fels = 0, int Eis = 0, double Hoehenmeter = 0, double Stunden = 0, bool InDerWand = false, int Gefahr = 0, bool OhneGipfel = false);

/// <summary>
/// Anschluss für ferne Touren (WM-E, P345): rechnet eine Fahrt ohne Karte, ein Wurf je Etappe, und hält, was sich an den Routen der Welt geändert hat. Fragt und benutzt es vor allem Thema 1.
/// </summary>
public interface IFern
{
    // ---- Fragen ----
    /// <summary>Gibt es für dieses Ziel schon ein Etappenblatt?</summary>
    bool HatBlatt(string ziel);
    /// <summary>Was es an diesem Ziel heute gibt, bekannte Routen zuerst.</summary>
    IReadOnlyList<Fernroute> Routen(string ziel);
    /// <summary>Welcher Teil dieser Linie ihm noch unbekannt ist, von 0 bis 1 (P222). Eine Route, die jeder kennt, hat 0.</summary>
    /// <param name="amAnfang">Ohne eigene Touren in der Gegend. 1 ohne Bild, mit einem gekauften Bild der Anteil, der darauf verdeckt ist.</param>
    double Unbekannt(int wer, string ziel, string route, double amAnfang = 1);

    /// <summary>Alle Routen dieser Karte, die in dieser Welt seit 1963 zum ersten Mal jemand geklettert ist, mit ihren Feldern, wenn die Karte sie nicht schon als Route kennt.</summary>
    IReadOnlyList<Welt.Neuroute> Eroeffnet(Welt.Gelaende karte);

    /// <summary>Die vier Bergseiten nord, ost, sued und west, die man von den bekannten Routen am besten sieht zuerst (P223). Leer, wenn es kein Etappenblatt gibt.</summary>
    IReadOnlyList<string> SeitenNachSicht(string ziel);
    /// <summary>Die Größe der Welt steht beim Start fest (P312): Gab es die Karte dieses Bergs da schon? Was später dazukommt, gibt es erst in einer neuen Karriere.</summary>
    bool InDerWelt(string ziel) => true;
    /// <summary>Geht diese Route durch eine Wand, wie hoch die Wand ist, sonst 0. Und ab welcher Höhe eine gerade Linie darin als Direttissima zählt (P193).</summary>
    double Wandhoehe(string ziel, string route) => 0;
    double DirektAb => double.PositiveInfinity;
    /// <summary>In welcher Bergseite diese Route oder mögliche Linie liegt, leer, wenn man es nicht weiß.</summary>
    string SeiteVon(string ziel, string route);
    /// <summary>Sieht man diese Bergseite von der Route aus? Nichts, wenn man es nicht weiß.</summary>
    bool? SiehtSeite(string ziel, string route, string seite);
    /// <summary>Was man für diese Route einpackt, dieselbe Packliste wie am Berg (P140), für zwei mit diesem Können. null, wenn die Route auf keinem Etappenblatt steht. Material wie Fixseile und Schlingen ist nicht dabei.</summary>
    IReadOnlyList<string>? Packt(string ziel, string route, int fels, int eis, DateOnly tag);

    /// <summary>Die beste Zeit hinauf in dieser Welt, in Stunden, 0 ohne. Eine Expedition hat keine.</summary>
    double Bestzeit(string route);
    /// <summary>Bis zu welchem Tag schon nachgeholt ist, was Lawinen und Steine auf dieser Karte von den Fixseilen weggerissen haben, damit derselbe Stein nicht zweimal fällt.</summary>
    DateOnly SeileBis(string karte);

    /// <summary>Die Felder einer Route oder möglichen Linie auf der Karte, von unten nach oben, leer, wenn sie niemand kennt (WM-SEITEN).</summary>
    IReadOnlyList<int> Felder(string ziel, string route) => Array.Empty<int>();

    /// <summary>Wie hoch diese Route Feld für Feld ist, von unten nach oben, für ihren Umriss ohne Karte. Leer, wenn sie niemand kennt (WM-SEITEN).</summary>
    IReadOnlyList<double> Hoehen(string ziel, string route) => Array.Empty<double>();

    /// <summary>Alle Routen dieser Karte, die schon jemand geklettert ist, vor 1963 oder in dieser Welt seitdem (Merkliste 54).</summary>
    IReadOnlyList<(string Route, bool VonFrueher)> Begangene(string karte) => Array.Empty<(string, bool)>();
    /// <summary>Geht diese Route durch dieses Feld der Karte, und wie schwer ist es dort? Nichts, wenn sie dort nicht vorbeikommt oder das Etappenblatt das Feld nicht kennt.</summary>
    int? SchwereAn(string karte, string route, int feld) => null;

    /// <summary>
    /// So viele Tage am Berg rechnet der Leiter zuhause aus, ohne den Weg zum Basislager (P98, P172). 0 heißt, er findet keinen Plan, nichts heißt, hier plant niemand mit Lagern.
    /// </summary>
    int? TageNachPlan(Fahrt f) => null;

    // ---- Bitten ----
    /// <summary>Rechnet diese Fahrt, die heute am Berg ankommt, bis zum Ende des Rückmarschs. Ist sie fertig, ruft es <see cref="IZeit.BeendeBerg"/>, an dem Tag, an dem es so weit ist.</summary>
    void Rechne(Fahrt f);
    /// <summary>Dasselbe, aber am Morgen dieses Tages ist Schluss, egal wie weit sie sind. Wer sie wegholt, ruft an diesem Tag <see cref="BrichAb"/>. Sind sie vorher fertig, ist es wie sonst.</summary>
    void RechneBis(Fahrt f, DateOnly schluss);
    /// <summary>Diese Fahrt hört heute auf. Was bis heute geschah, gilt: Gipfel, Tote, Verletzungen, was sie gelernt haben und was am Berg blieb. Danach ist sie über <see cref="IZeit.BeendeBerg"/> vom Berg zurück. Nein, wenn sie hier niemand rechnet, dann ist nichts geschehen.</summary>
    bool BrichAb(Fahrt f);

    /// <summary>So lange hat jemand hinauf gebraucht. Behalten wird nur die beste Zeit.</summary>
    void MerkeZeit(string route, double stunden);

    // ---- Der Spieler kommt auf eine Karte oder geht wieder ----
    /// <summary>
    /// Die Karte dieses Gebiets ist im Kern geladen und ihre Welt gebaut. Haken, Fixseile und Spuren der fernen Touren kommen auf sie, und jedes Team, das dort gerade unterwegs ist, steht danach als laufende Tour auf der Karte (P116).
    /// Was bis heute geschah, gilt, der Rest ist wieder offen. Wer noch nicht losgegangen ist oder gerade ausruht, bleibt fern.
    /// </summary>
    IReadOnlyList<(Fahrt Fahrt, Entscheiden.Bergtour Tour)> AufDieKarte();
    /// <summary>Der Spieler verlässt die Karte. Was dort steckt, hängt und an Spur liegt, gilt ab jetzt auch für die fernen Touren.</summary>
    void VonDerKarte();
    /// <summary>Ein Team, das mit <see cref="AufDieKarte"/> kam, ist noch unterwegs, aber der Spieler geht. Es klettert gleich auf der Karte zu Ende, und die Welt erfährt es an den richtigen Tagen. Muss vor <see cref="VonDerKarte"/> kommen.</summary>
    /// <param name="tour">Hört die Fahrt vorher auf, klettern sie nur bis dahin.</param>
    void RechneZuEnde(Fahrt f, Entscheiden.Bergtour tour);
    /// <summary>Auf der geladenen Karte ist jemand eine Route als Erster geklettert. Ihr Blatt entsteht sofort und steht im Spielstand (P345).</summary>
    /// <param name="name">Leer heißt, sie bekommt wie bei den fernen Touren einen Namen nach dem Ersten.</param>
    /// <param name="felder">Die Felder auf der Karte, von unten nach oben.</param>
    void NeueRoute(string id, string ziel, string name, IReadOnlyList<int> felder, IReadOnlyList<int> leute, DateOnly tag);
}

// Was die fernen Touren melden
/// <summary>Er hat am Berg etwas gelernt (P95). Die Punkte sind noch ohne Passung, Talent, Schwerpunkt und Bremse, die rechnet Thema 2 für alle gleich.</summary>
public sealed record AmBergGelernt(int Wer, IReadOnlyList<Fern.Lernstoff> Was) : Meldung;
/// <summary>Womit jemand vom Berg kommt, jede Verletzung und Krankheit einzeln. Für den ganzen Ausfall hat <see cref="ILeute.Verletze"/> schon das späteste Datum.</summary>
public sealed record AmBergVerletzt(int Wer, Zustandsart Art, Stufe Stufe, int Tage) : Meldung;
/// <summary>Diese Route ist in dieser Welt zum ersten Mal geklettert worden.</summary>
public sealed record RouteEroeffnet(string Ziel, string Route, string Name, IReadOnlyList<int> Leute, DateOnly Am) : Meldung;
/// <summary>Eine ferne Fahrt ist vom Berg zurück. Kommt kurz vor <see cref="VomBergZurueck"/> und sagt, was dort nicht steht.</summary>
/// <param name="Hoechster">Höchster Punkt in Metern.</param>
/// <param name="Stunden">Stunden hinauf, 0 ohne Gipfel und bei Expeditionen.</param>
/// <param name="HochtraegerTot">Tote Hochträger, die sonst nicht zur Welt gehören.</param>
public sealed record FerneTourVorbei(Fahrt Fahrt, double Hoechster, double Stunden, int Versuche, bool Expedition, int HochtraegerTot, Tourstil? Stil = null) : Meldung;

/// <summary>Wie eine ferne Tour geklettert wurde (Anfrage 67, P32, P193, P316). Gilt für die, die oben waren.</summary>
/// <param name="Frei">Niemand hat sich an einem Haken hochgezogen.</param>
/// <param name="OhneSeil">Allein und ohne Seil.</param>
/// <param name="Bohrhaken">So viele haben sie gesetzt.</param>
/// <param name="Weitere">Andere Gipfel im selben Zug, Kennungen der Berge in der Reihenfolge, in der sie dort waren.</param>
/// <param name="Verbindung">Schwerste Stelle zwischen den Gipfeln.</param>
/// <param name="AndereSeite">Der Abstieg ging über eine andere Seite.</param>
/// <param name="Gerade">Die Linie geht gerade durch die Wand und hat wenig Bohrhaken, also eine Direttissima, wenn es dort noch keine gibt.</param>
public sealed record Tourstil(bool Frei, bool OhneSeil, double Bohrhaken, IReadOnlyList<string> Weitere, int Verbindung, bool AndereSeite, bool Gerade);
/// <summary>Am Berg wurde jemand gerettet (P32, P194). Kommt, bevor die Tour in der Chronik steht.</summary>
/// <param name="Gerettet">Wer Hilfe brauchte und heil herunterkam.</param>
/// <param name="Retter">Wer ihn holte, bei ihm blieb oder Hilfe holte. Leer, wenn nur die Bergrettung kam.</param>
public sealed record RettungAmBerg(Fahrt Fahrt, IReadOnlyList<int> Gerettet, IReadOnlyList<int> Retter) : Meldung;
