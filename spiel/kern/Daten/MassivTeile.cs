namespace MountainMaster.Kern;

/// <summary>Ein Abschnitt einer Route. Seine Felder sind die Glieder <see cref="FelderVon"/> bis <see cref="FelderBis"/> der Kette (-1 heißt, er hat kein eigenes).</summary>
public sealed record Abschnitt(string Name, double Von, double Bis, string Baustein, int Fels, int Eis, int Haken, bool Markant, int FelderVon, int FelderBis, bool Abseilen, double HoeheM, bool Fixseile = false);

/// <summary>Ein Pendel in einer Route (P346): vom Feld an der Stelle <paramref name="Glied"/> der Kette zum nächsten, auch wenn sich die beiden nicht berühren.</summary>
/// <param name="Name">Eigener Name wie "King Swing", sonst null.</param>
public sealed record Routenpendel(int Glied, string? Name, double SeitlichM, double TieferM)
{
    public Bewegung.Pendel Als(Route r) => new(r.Felder[Glied], r.Felder[Glied + 1], SeitlichM, TieferM, Name);
}

/// <summary>Eine echte Route oder ein Versuch aus routen.json, so weit das Spiel sie braucht. Quellen und Bemerkungen bleiben in der Datei.</summary>
public sealed class Route
{
    public required int Nr { get; init; }
    public required string Id { get; init; }
    public required string Ziel { get; init; }
    public required string Name { get; init; }
    /// <summary>Jahr der ersten Begehung, null wenn die Recherche keins hat.</summary>
    public required int? Jahr { get; init; }
    /// <summary>Gab es sie schon vor 1963? null heißt, die Karte sagt nichts dazu.</summary>
    public required bool? Vor1963 { get; init; }
    public required string? Erstbegeher { get; init; }
    public required bool Versuch { get; init; }
    /// <summary>Leichtester Weg oder üblicher Abstieg. Den kennt jeder, sobald der Berg bestiegen ist (P335).</summary>
    public required bool LeichtesterWeg { get; init; }
    /// <summary>Ein reiner Abstieg, zum Abseilen oder Hinuntergehen. Hinauf klettert ihn niemand, zur Wahl steht er nur als Weg hinunter (WM-FUNDE 3, V F1).</summary>
    public bool NurHinunter => Id.Contains("_ABSTIEG", StringComparison.Ordinal);
    public required string? Grad { get; init; }
    public required int WertFels { get; init; }
    public required int WertEis { get; init; }
    public required string Stufe { get; init; }
    public required string? Wand { get; init; }
    public required double LaengeM { get; init; }
    public required double Hoehenmeter { get; init; }
    /// <summary>Nur der Name ist belegt, einen Verlauf gibt es nicht.</summary>
    public required bool OhneLinie { get; init; }
    /// <summary>Kennung der Route, deren Felder dieser Eintrag teilt.</summary>
    public required string? GleichWie { get; init; }
    /// <summary>Bekanntheit A bis C.</summary>
    public string Wichtig { get; init; } = "C";
    /// <summary>Leichtester Weg oder üblicher Abstieg, der einer Route folgt: deren Kennung. Er ist keine eigene Route und bringt keine eigenen Rekorde (P336).</summary>
    public required string? Folgt { get; init; }
    public required int? RangBis1962 { get; init; }
    public required bool? FreiBis1962 { get; init; }
    /// <summary>Die Kette der Felder vom Einstieg bis zum Ende.</summary>
    public required int[] Felder { get; init; }
    public required Abschnitt[] Abschnitte { get; init; }
    /// <summary>Die Pendel, von unten nach oben. Karten ohne diese Angabe haben keine.</summary>
    public Routenpendel[] Pendel { get; internal set; } = Array.Empty<Routenpendel>();
    /// <summary>Wie sie in echt verläuft, weiß niemand, die Linie der Karte ist nur ein Platzhalter. Klettern kann man sie, als Direttissima zählt sie nicht (KARTEN-S 5). Karten ohne diese Angabe: nein.</summary>
    public bool VerlaufUnbekannt { get; init; }
    /// <summary>Der genaue Weg, je Punkt x, y, z in Metern.</summary>
    public required (double X, double Y, double Z)[] Linie { get; init; }

    /// <summary>Derselbe Eintrag mit Feldern, Linie und Werten der Route, der er folgt.</summary>
    internal Route WieRoute(Route q) => new()
    {
        Nr = Nr, Id = Id, Ziel = Ziel, Name = Name, Jahr = Jahr, Vor1963 = Vor1963, Erstbegeher = Erstbegeher, Versuch = Versuch, LeichtesterWeg = LeichtesterWeg, Grad = Grad, Stufe = Stufe,
        GleichWie = GleichWie, Folgt = Folgt, Wichtig = Wichtig, RangBis1962 = RangBis1962, FreiBis1962 = FreiBis1962,
        WertFels = q.WertFels, WertEis = q.WertEis, Wand = q.Wand, LaengeM = q.LaengeM, Hoehenmeter = q.Hoehenmeter, OhneLinie = q.OhneLinie, Felder = q.Felder, Abschnitte = q.Abschnitte, VerlaufUnbekannt = q.VerlaufUnbekannt, Pendel = q.Pendel, Linie = q.Linie,
    };

    /// <summary>Derselbe Eintrag im Etappenblatt (WM-E): mit den Feldnummern des Blatts und ohne die genaue Linie, die nur die Ansicht braucht.</summary>
    internal Route ImBlatt(int[] felder) => new()
    {
        Nr = Nr, Id = Id, Ziel = Ziel, Name = Name, Jahr = Jahr, Vor1963 = Vor1963, Erstbegeher = Erstbegeher, Versuch = Versuch, LeichtesterWeg = LeichtesterWeg, Grad = Grad, Stufe = Stufe,
        GleichWie = GleichWie, Folgt = Folgt, Wichtig = Wichtig, RangBis1962 = RangBis1962, FreiBis1962 = FreiBis1962,
        WertFels = WertFels, WertEis = WertEis, Wand = Wand, LaengeM = LaengeM, Hoehenmeter = Hoehenmeter, OhneLinie = OhneLinie, Felder = felder, Abschnitte = Abschnitte, Pendel = Pendel, Linie = Array.Empty<(double, double, double)>(), NurHier = NurHier, NieBegangen = NieBegangen,
    };

    /// <summary>Am 1. Januar 1963 hat sie noch niemand geklettert. Ab da ist die Welt frei, also ist sie nur eine mögliche Linie (P6).</summary>
    internal bool OffenAmAnfang => Vor1963 != true && Jahr is >= Startregeln.ErstesJahr;
    /// <summary>In dieser Welt war jemand früher da als in der Geschichte.</summary>
    /// <param name="name">So heißt sie hier. Ohne Angabe bleibt der Name der Karte.</param>
    internal Route Begangen(int jahr, string wer, string? name = null) => Mit(jahr, wer, name);
    /// <summary>In dieser Welt noch nicht geklettert. Ein Versuch bleibt ein Versuch, er endet unter dem Gipfel und wird nie eine Route (REDWM 1).</summary>
    internal Route NochOffen() => Mit(null, null, null);
    /// <summary>Sie gibt es auf keiner Karte, nur in dieser Welt, oder sie ist hier zum ersten Mal geklettert worden. Dann gilt ihr Name von hier und nicht der aus den Büchern (FIX-9).</summary>
    public bool NurHier { get; internal init; }
    /// <summary>In Wirklichkeit gibt es sie, in dieser Welt ist sie noch niemand gegangen.</summary>
    public bool NieBegangen { get; internal init; }
    private Route Mit(int? jahr, string? wer, string? name) => new()
    {
        NurHier = name is not null, NieBegangen = jahr is null, Nr = Nr, Id = Id, Ziel = Ziel, Name = name ?? Name, Jahr = jahr, Vor1963 = false, Erstbegeher = wer, Versuch = Versuch, LeichtesterWeg = LeichtesterWeg, Grad = Grad, Stufe = Stufe, GleichWie = GleichWie, Folgt = Folgt, Wichtig = Wichtig, RangBis1962 = RangBis1962, FreiBis1962 = FreiBis1962,
        WertFels = WertFels, WertEis = WertEis, Wand = Wand, LaengeM = LaengeM, Hoehenmeter = Hoehenmeter, OhneLinie = OhneLinie, Felder = Felder, Abschnitte = Abschnitte, Pendel = Pendel, Linie = Linie,
    };

    internal Route MitWerten(int fels, int eis, double lang, double hoch) => new()
    {
        Nr = Nr, Id = Id, Ziel = Ziel, Name = Name, Jahr = Jahr, Vor1963 = Vor1963, Erstbegeher = Erstbegeher, Versuch = Versuch, LeichtesterWeg = LeichtesterWeg, Grad = Grad, Stufe = Stufe, GleichWie = GleichWie, Folgt = Folgt, Wichtig = Wichtig, RangBis1962 = RangBis1962, FreiBis1962 = FreiBis1962,
        WertFels = fels, WertEis = eis, Wand = Wand, LaengeM = lang, Hoehenmeter = hoch, OhneLinie = OhneLinie, Felder = Felder, Abschnitte = Abschnitte, Pendel = Pendel, Linie = Linie, NurHier = NurHier, NieBegangen = NieBegangen,
    };

    /// <summary>
    /// Woran man den leichtesten Weg und den üblichen Abstieg erkennt (P335): am Namen, oder, wo er einen eigenen Namen hat ("East Ledges"), an dem Satz,
    /// mit dem die Recherche ihn so nennt. "Leichteste Route der Südwand" ist nicht gemeint.
    /// </summary>
    private static readonly System.Text.RegularExpressions.Regex LeichtImNamen = new(@"Normalweg|[Ll]eichteste[rn]? (Weg|Route)|[Üü]bliche[rn]? Abstieg", System.Text.RegularExpressions.RegexOptions.CultureInvariant);
    private static readonly System.Text.RegularExpressions.Regex LeichtInDerBemerkung = new(@"(^|\. )(Leichteste Route|Leichtester Weg|Üblicher Abstieg)(?! (der|des|in|durch) )", System.Text.RegularExpressions.RegexOptions.CultureInvariant);
    internal static bool IstLeichtesterWeg(string? art, string? name, string? bemerkung) => art == "ROUTE" && (LeichtImNamen.IsMatch(name ?? "") || LeichtInDerBemerkung.IsMatch(bemerkung ?? ""));
}

/// <summary>
/// Gipfel, Scharte, Hütte, Lagerplatz, markante Stelle oder anderer Ort aus orte.json. Eine berühmte Stelle (KARTEN-S) hat dazu <c>Stelle</c> (was sie ist, zum Beispiel Band, Rinne, Eisabbruch),
/// <c>Folge</c> (was sie für die Route bedeutet), bei Bändern die Breite und bei Engstellen <c>Engpass</c>. Ihre Werte stehen wie immer am Feld.
/// <c>Lage</c> sagt bei Lagerplätzen, wo er ist, so dass es hinter „Lager 2“ passt, zum Beispiel „unter dem House-Kamin“ (Merkliste 53).
/// <c>Expedition</c> heißt, dass den Lagerplatz nur bestimmte Expeditionen benutzt haben (jeder Name im Feld <c>geschichte</c> hat ein Jahr, KARTEN-S 6). Art <c>verweis</c> ist ein früher doppelter Eintrag mit dem Namen des richtigen, nur damit die Nummern bleiben. Am Feld und in der Nähe wird er nicht gefunden.
/// </summary>
public sealed record Bergort(int Nr, string Art, string Name, double X, double Y, double Z, int Feld, int? Baujahr, int? Lager, string? Dienst, string? Unterkunft, string? NebengipfelVon, int? Abriss = null,
    string? Stelle = null, string? Folge = null, double? BreiteM = null, bool Engpass = false, bool Expedition = false, string? Lage = null, string? LageEnglisch = null)
{
    /// <summary>Eine Biwakschachtel ohne Wirt, erkannt am Namen.</summary>
    public bool Schachtel => Name.Contains("biwak", StringComparison.OrdinalIgnoreCase) || Name.Contains("bivacco", StringComparison.OrdinalIgnoreCase) || Name.Contains("bivouac", StringComparison.OrdinalIgnoreCase);
    /// <summary>Steht er in diesem Jahr? Ab dem Baujahr, und bis zum Jahr des Abrisses, denn abgerissen wird erst nach der Saison (P169). Ohne Baujahr steht er schon immer.</summary>
    public bool StehtIm(int jahr) => (Baujahr is not int b || b <= jahr) && (Abriss is not int a || jahr <= a);
}

/// <summary>
/// Ein Wandnetz, also eine steile Wand als Raster von vorn. Zeile 0 ist unten, Säule 0 links. Im Speicher bleibt die Feldnummer je Punkt
/// (-1 heißt, dort ist keine Wand). Lage und Steilheit je Punkt braucht nur die Ansicht, die sie selbst aus der Datei liest.
/// </summary>
public sealed class Wandnetz
{
    public required int Nr { get; init; }
    public required string Kurz { get; init; }
    public required string Name { get; init; }
    public required int Saeulen { get; init; }
    public required int Zeilen { get; init; }
    /// <summary>Abstand der Säulen entlang des Wandfußes in Metern.</summary>
    public required double SchrittS { get; init; }
    /// <summary>Abstand der Zeilen in Metern Höhe.</summary>
    public required double SchrittH { get; init; }
    public required double H0 { get; init; }
    public required double S0 { get; init; }
    public required int FelderVon { get; init; }
    public required int Felder { get; init; }
    /// <summary>Hat das Verfahren die Wand selbst gefunden (sonst ist sie von Hand mit Fußlinie gesetzt)?</summary>
    public required bool Selbst { get; init; }
    public required int[] FeldJePunkt { get; init; }

    /// <summary>Feld an der Stelle s (Meter entlang des Wandfußes) und h (Höhe über dem Meer), -1 wenn dort keine Wand ist.</summary>
    public int FeldAn(double s, double h)
    {
        int i = (int)Math.Round((s - S0) / SchrittS), j = (int)Math.Round((h - H0) / SchrittH);
        return i < 0 || j < 0 || i >= Saeulen || j >= Zeilen ? -1 : FeldJePunkt[j * Saeulen + i];
    }
}

/// <summary>
/// Höhen des Geländes als Gitter, für die Frage, was man von wo sieht (P104). Dafür reicht die gröbste Stufe der Karte mit höchstens 20 m je Punkt, in einem Klettergarten braucht es die feinste (S4.5c).
/// Punkt (i, j) liegt bei x = i mal Res, y = j mal Res. Außerhalb ist die Höhe 0, dort verdeckt also nichts.
/// Die feinste Stufe gibt es nur, wo es auf Einzelheiten ankommt. Dort liegt sie in Kacheln, und wo eine fehlt, gilt die nächstgröbere Stufe.
/// </summary>
public sealed class Hoehengitter
{
    public double Res { get; }
    public int Nx { get; }
    public int Ny { get; }
    public float[] Z { get; }

    public Hoehengitter(double res, int nx, int ny, float[] z) { Res = res; Nx = nx; Ny = ny; Z = z; }

    private readonly float[]?[]? _kacheln; private readonly int _kachel, _spalten, _zeilen; private readonly Hoehengitter? _grob;
    /// <summary>Nur einzelne Kacheln, je kachel mal kachel Zellen mit einem Punkt mehr am Rand.</summary>
    /// <param name="grob">Gilt, wo eine Kachel fehlt.</param>
    public Hoehengitter(double res, int kachel, int spalten, float[]?[] kacheln, Hoehengitter? grob)
    {
        Res = res; Z = Array.Empty<float>(); _kachel = kachel; _spalten = spalten; _zeilen = kacheln.Length / Math.Max(1, spalten); _kacheln = kacheln; _grob = grob;
        int Weit(int kachelnHier, int? n) => Math.Max(kachelnHier * kachel, n is int x ? (int)Math.Round((x - 1) * grob!.Res / res) : 0) + 1; Nx = Weit(_spalten, grob?.Nx); Ny = Weit(_zeilen, grob?.Ny);
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public float An(double x, double y)
    {
        double a = Math.Round(x / Res), b = Math.Round(y / Res);     // halbe Schritte zur geraden Zahl, wie numpy
        int i = a <= 0 ? 0 : a >= int.MaxValue ? int.MaxValue : (int)a, j = b <= 0 ? 0 : b >= int.MaxValue ? int.MaxValue : (int)b;
        if (_kacheln is not null)
        {
            // Der letzte Punkt einer Kachel gehört auch der nächsten, am Rand gilt die davor
            int kx = i / _kachel, ky = j / _kachel; if (kx == _spalten && i == kx * _kachel) kx--; if (ky == _zeilen && j == ky * _kachel) ky--;
            return kx < _spalten && ky < _zeilen && _kacheln[ky * _spalten + kx] is { } k ? k[(j - ky * _kachel) * (_kachel + 1) + i - kx * _kachel] : _grob?.An(x, y) ?? 0f;
        }
        return i >= Nx || j >= Ny ? 0f : Z[j * Nx + i];
    }
}
