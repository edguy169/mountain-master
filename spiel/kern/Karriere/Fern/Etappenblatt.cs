using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Fern;

/// <summary>Eine mögliche neue Linie (P222), die noch niemand kennt.</summary>
/// <param name="Felder">Kette der Blattfelder von unten nach oben.</param>
/// <param name="Schwer">Der schwerste Wert im Fels und im Eis.</param>
/// <param name="Gefahr">Höchste Stufe der Anzeige, 0 bis 3.</param>
/// <param name="Stunden">Grobe Kletterzeit für einen mit 5, danach werden nur Linien verglichen.</param>
/// <param name="InDerWand">Hört sie mitten in der Wand auf (P340)?</param>
/// <param name="Von">Verbindet sie zwei Gipfel, stehen hier ihre Nummern in der Reihe der Berge, sonst -1.</param>
public sealed record Blattlinie(string Id, string Ziel, int[] Felder, int Fels, int Eis, int Gefahr, double LaengeM, double Hoehenmeter, double Stunden, bool InDerWand, int Von = -1, int Nach = -1);

/// <summary>Was man von einer Linie weiß, wenn man eine Route geht: welcher Teil direkt daneben liegt und welchen man von dort sieht, 0 bis 1 (P222). Ab der Zahl der Routen im Blatt sind bei Route die Linien gemeint.</summary>
public readonly record struct Einblick(int Route, int Linie, float Direkt, float Sichtbar);

/// <summary>
/// Das Etappenblatt einer Karte (WM-E, P345): jedes Stück Wand, durch das eine Route oder eine mögliche neue Linie geht, mit allem, was Zeit und Chance dort bestimmt. Mehr braucht eine ferne Tour nicht.
/// Ein Feld liegt genau einmal darin, auch wenn mehrere Routen darüber gehen. Routen sind Listen von Feldern, in Stücke von rund 100 m und in Etappen teilt sie dieselbe Rechnung wie auf der Karte (<see cref="Bewegung.Weg"/>).
/// </summary>
public sealed partial class Etappenblatt
{
    /// <summary>Ändert sich das Format, werden alle Blätter neu geschrieben.</summary>
    public const int Format = 2;

    /// <summary>Ordner der Karte, zu der es gehört, und deren Stand.</summary>
    public required string Ordner { get; init; }
    public required string Name { get; init; }
    public required string Stueck { get; init; }
    public required int Nr { get; init; }
    public required int Kartenversion { get; init; }
    public required int KartenN { get; init; }
    /// <summary>Kurze Prüfzahl über Felder, Nachbarn, Routen und Orte der Karte. Ist sie anders, muss das Blatt neu geschrieben werden. Leer bei einem Blatt, das im Spiel entstanden ist.</summary>
    public string Kartenstand { get; init; } = "";
    public required bool Suedhalbkugel { get; init; }
    public required double HauptwindGrad { get; init; }
    public required double Baumgrenze { get; init; }
    public required double Schneegrenze { get; init; }
    /// <summary>Felder auf Routen und Linien. Dahinter steht je Lawinenhang ein Feld mit seiner mittleren Höhe und Richtung, über das niemand geht.</summary>
    public required int N { get; init; }
    public required int Hangfelder { get; init; }
    /// <summary>Nummer jedes Felds auf der Karte, -1 bei den Hängen. Steigend sortiert.</summary>
    public required int[] AufKarte { get; init; }
    /// <summary>Die Angaben je Feld, dieselben Spalten wie in der Karte (<see cref="Massiv.Pflichtspalten"/>).</summary>
    public required IReadOnlyDictionary<string, Array> Spalten { get; init; }
    public required byte[] Schutz { get; init; }
    /// <summary>Felder, an denen eine Route mitten in der Wand aufhört.</summary>
    public required int[] WandEnden { get; init; }
    public required IReadOnlyDictionary<string, string[]> Verzeichnis { get; init; }
    public required NachbarPaar[] Nachbarn { get; init; }
    public required Route[] Routen { get; init; }
    public required Bergort[] Orte { get; init; }
    public required Blattlinie[] Linien { get; init; }
    public Einblick[] Einblicke => _einblicke ??= Blickquelle();
    private Einblick[]? _einblicke;
    /// <summary>Die Einblicke sind groß und nur beim Planen wichtig. Ausgepackt werden sie erst, wenn jemand danach fragt.</summary>
    public required Func<Einblick[]> Blickquelle { get; init; }

    /// <summary>Zu jeder Route und Linie, wie es von ihrem Ende auf den Gipfel geht (FIX-13). Null steht bei denen, die weit darunter oder in der Wand enden. Was hier fehlt, wird auf dem Blatt gesucht.</summary>
    public IReadOnlyDictionary<string, Bewegung.Gipfelstueck?> Obenauf { get; init; } = new Dictionary<string, Bewegung.Gipfelstueck?>(StringComparer.Ordinal);
    /// <summary>Endet diese Route weit unter dem Gipfel?</summary>
    public bool OhneGipfel(string route) => Obenauf.TryGetValue(route, out var s) && s is null;

    /// <summary>Das Gelände für den Rechenkern. Es enthält nur, was im Blatt steht, gerechnet wird darauf wie auf jeder Karte.</summary>
    public Gelaende Gelaende => _gelaende ??= Grundblatt?.Gelaende.MitRouten(Routen) ?? new Gelaende(Massiv.Aus(this)) { Schutz = Schutz, VonKarte = (AufKarte, KartenN) };
    /// <summary>Hat es dieselben Felder wie ein anderes und nur andere Routen, teilen sich beide das Gelände (FIX-9).</summary>
    internal Etappenblatt? Grundblatt { get; private set; }
    private Gelaende? _gelaende;

    private Dictionary<string, Route>? _nachId;
    /// <summary>Eine Route oder Linie nach ihrer Kennung. Dafür muss kein Gelände gebaut werden.</summary>
    public Route? Route(string id) { if (_nachId is null) { var d = new Dictionary<string, Route>(Routen.Length, StringComparer.Ordinal); foreach (var r in Routen) d.TryAdd(r.Id, r); _nachId = d; } return _nachId.GetValueOrDefault(id); }
    /// <summary>Höhe eines Felds in Metern.</summary>
    public double Hoehe(int feld) => ((float[])Spalten["z"])[feld];

    private ILookup<int, Einblick>? _blicke;
    /// <summary>Von wo aus man diese Linie sieht. Die Linien zählen zuerst, danach die Routen.</summary>
    public IEnumerable<Einblick> Blicke(int linie) => (_blicke ??= Einblicke.ToLookup(e => e.Linie))[linie];

    public bool EndetInDerWand(int feld) => Array.BinarySearch(WandEnden, feld) >= 0;

    /// <summary>Nummer im Blatt zu einer Feldnummer der Karte, -1 wenn es nicht darin liegt.</summary>
    public int ImBlatt(int karte) { int i = Array.BinarySearch(AufKarte, 0, N - Hangfelder, karte); return i < 0 ? -1 : i; }
}
