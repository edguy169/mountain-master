using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Bewegung;

/// <summary>Zustand eines Teils (P10).</summary>
public enum Geraetezustand : byte { Gut, Angeschlagen, Kaputt }

/// <summary>Ein Stück Ausrüstung am Berg: das Modell und wie gut es noch ist.</summary>
public sealed class Geraet
{
    public Modell Modell { get; }
    public Geraetezustand Zustand { get; set; }
    /// <summary>In welchem Jahr es gekauft wurde, null wenn das niemand weiß. Nach der Lebensdauer ist es angeschlagen (P139).</summary>
    public int? Gekauft { get; set; }
    /// <summary>Tag des letzten Einsatzes seit Weltbeginn. Schlechter wird es höchstens einmal am Tag, siehe <see cref="Abnutzung"/>.</summary>
    internal int BenutztAm { get; set; } = -1;
    /// <summary>Ein Seil, von dem sie ein Stück abschneiden mussten (P125).</summary>
    public bool Halb { get; set; }
    /// <summary>Zahlen des Modells, einmal ausgelesen.</summary>
    public Geraetewerte Werte { get; }
    public Geraet(Modell modell, Geraetezustand zustand = Geraetezustand.Gut) { Modell = modell; Zustand = zustand; Werte = new Geraetewerte(modell); }
    public bool Angeschlagen => Zustand == Geraetezustand.Angeschlagen;
}

/// <summary>Was die Modelle in daten/ausruestung.json an Zahlen mitbringen, so weit es das Klettern angeht. Was ein Modell nicht hat, bleibt leer.</summary>
public sealed class Geraetewerte
{
    /// <summary>Gehaltener Sturz: nichts, leicht, schwer, tot.</summary>
    public readonly double[] Sturz = Array.Empty<double>();
    /// <summary>Wie oft ein Teil hält, in guten, dünnen und kaum Rissen.</summary>
    public readonly double[] Haelt = Array.Empty<double>();
    public readonly double Minuten, HakenDauer = 1, HakenVerlust, EisHaelt, EisZeit = 1, Ohne, Zeit = 1;
    private readonly double[] _eisAbzug = { 0, 0, 0 };

    public Geraetewerte(Modell m)
    {
        var w = m.Werte;
        double Z(string n, double sonst) => w.TryGetProperty(n, out var v) && v.ValueKind == System.Text.Json.JsonValueKind.Number ? v.GetDouble() : sonst;
        double[] L(string n) => w.TryGetProperty(n, out var v) && v.ValueKind == System.Text.Json.JsonValueKind.Array ? v.EnumerateArray().Select(x => x.GetDouble() / 100).ToArray() : Array.Empty<double>();
        Sturz = L("sturz"); Haelt = L("haelt"); Minuten = Z("minuten", 0); HakenDauer = Z("haken_dauer", 1); HakenVerlust = Z("haken_verlust_je_100m", 0); EisHaelt = Z("eis_haelt", 0) / 100; Ohne = Z("ohne", 0);
        if (w.TryGetProperty("abzug", out var a)) { _eisAbzug = new[] { a.GetProperty("5").GetDouble(), a.GetProperty("6").GetDouble(), a.GetProperty("7").GetDouble() }; EisZeit = Z("zeit", 1); }
        else Zeit = Z("zeit", 1);
    }
    /// <summary>Punkte weniger mit diesen Eisgeräten, ab Eiswert 5.</summary>
    public double EisAbzug(int wert) => wert < 5 ? 0 : _eisAbzug[Math.Min(wert, 7) - 5];
}

/// <summary>Wie gut jemand eine Route kennt (P71).</summary>
/// <param name="Tage">So viele Tage war er wirklich regelmäßig daran. Drei Monate Üben sind 91.</param>
/// <param name="Geklettert">Schon einmal ganz geklettert.</param>
/// <param name="VonAnderen">Er weiß von anderen, wie es geht. Dann ist der erste Versuch ein Flash.</param>
public readonly record struct Einuebung(double Tage, bool Geklettert = false, bool VonAnderen = false);

/// <summary>Kennungen der Teile aus <see cref="Welt.Ausruestung"/>, die beim Klettern zählen.</summary>
public static class Teil
{
    public const string Seil = "seil", Steigeisen = "steigeisen", Pickel = "pickel", Eisgeraete = "eisgeraete", Helm = "helm", Felssicherung = "felssicherung", Steigklemmen = "steigklemmen", Nachzug = "nachzug", Trittleitern = "trittleitern", Suchgeraet = "suchgeraet";
    /// <summary>Keine Teile vom Markt, sie können nur herunterfallen (P125).</summary>
    public const string Hammer = "hammer", Handschuh = "handschuh", Brille = "brille";
}

/// <summary>Was jemand dabeihat, je Teil ein Stück.</summary>
public sealed class Ausstattung
{
    private readonly Dictionary<string, Geraet> _teile = new(StringComparer.Ordinal);

    /// <summary>Das Teil, wenn man es noch benutzen kann. Kaputtes zählt wie nicht dabei.</summary>
    public Geraet? this[string teil]
    {
        get => _teile.TryGetValue(teil, out var g) && g.Zustand != Geraetezustand.Kaputt ? g : null;
        set { if (value is null) _teile.Remove(teil); else _teile[teil] = value; }
    }
    public bool Hat(string teil) => this[teil] is not null;
    /// <summary>Alles, auch Kaputtes, für den Spielstand.</summary>
    public IEnumerable<(string Teil, Geraet Geraet)> Alle => _teile.OrderBy(t => t.Key, StringComparer.Ordinal).Select(t => (t.Key, t.Value));

    private readonly HashSet<string> _verloren = new(StringComparer.Ordinal);
    /// <summary>Es ist heruntergefallen und fehlt für den Rest der Tour (P125).</summary>
    public void Verliere(string teil) { if (_teile.Remove(teil)) _verloren.Add(teil); }
    /// <summary>Aus dem Spielstand: Das war schon verloren.</summary>
    internal void MerkeVerloren(string teil) => _verloren.Add(teil);
    /// <summary>Es hat einem anderen gehört, dem fehlt es jetzt.</summary>
    internal void Vergiss(string teil) => _verloren.Remove(teil);
    /// <summary>Ändert sich, sobald etwas dazukommt, fehlt oder schlechter wird.</summary>
    internal int Stempel { get { int h = _verloren.Count * 7919; foreach (var (t, g) in _teile) h += t.GetHashCode(StringComparison.Ordinal) * ((int)g.Zustand + 1 + (g.Halb ? 7 : 0)); return h; } }
    /// <summary>Was unterwegs verloren ging.</summary>
    public IReadOnlyCollection<string> Verloren => _verloren;
    /// <summary>Hatte er es dabei, und es ist kaputt oder verloren?</summary>
    public bool Kaputt(string teil) => _teile.TryGetValue(teil, out var g) && g.Zustand == Geraetezustand.Kaputt;

    /// <summary>Das neueste Modell dieses Jahres von jedem genannten Teil. Was es noch nicht gibt, fehlt.</summary>
    public static Ausstattung Neueste(Weltjahr jahr, params string[] teile)
    {
        var a = new Ausstattung();
        foreach (string t in teile) if (jahr.Neuestes(t) is { } m) a[t] = new Geraet(m) { Gekauft = jahr.Jahr };
        return a;
    }

    /// <summary>Bei Seil, Felssicherung, Nachzugsystem und Trittleitern zählt das beste Modell, das jemand mitbringt (P139): das neueste, bei Gleichstand das weniger benutzte.</summary>
    public static Geraet? Beste(IReadOnlyList<Geher> leute, string teil)
    {
        Geraet? b = null;
        foreach (var l in leute) if (l.Ausstattung[teil] is { } g && (b is null || g.Modell.KaufbarAb > b.Modell.KaufbarAb || (g.Modell.KaufbarAb == b.Modell.KaufbarAb && g.Zustand < b.Zustand))) b = g;
        return b;
    }
}

/// <summary>Jemand, der am Berg unterwegs ist, mit allem, was fürs Gehen und Klettern zählt. Spieler und alle anderen sind gleich.</summary>
public sealed class Geher
{
    public Kletterer Wer { get; }
    public Koerper Koerper { get; }
    public Ausstattung Ausstattung { get; }
    /// <summary>Last im Rucksack in kg, ohne was am Körper ist.</summary>
    public double LastKg { get; set; }
    /// <summary>Der Schalter Frei ist an: Sie ziehen sich an keinem Haken hoch, auch wenn jemand Leitern dabeihat.</summary>
    public bool NurFrei { get; set; }
    /// <summary>Er hat sich für allein ohne Seil entschieden. Das Seil, das er fürs Abseilen dabeihat, benutzt er beim Klettern nicht (P140).</summary>
    public bool NurOhneSeil { get; set; }
    /// <summary>„Nie frei allein“ (F25): Allein klettert er nicht ohne Seil, außer er hat diesen Stil selbst gewählt.</summary>
    public bool NieFreiAllein { get; set; }
    /// <summary>Wie gut er diese Route eingeübt hat, 0 bis 2,5 Punkte (P71).</summary>
    public double Eingeuebt { get; set; }
    /// <summary>Was er an einzelnen Routen eingeübt hat, nach Kennung der Route. Die Punkte gelten nur dort, mit und ohne Seil (P71).</summary>
    public Dictionary<string, Einuebung> Geuebt { get; } = new(StringComparer.Ordinal);
    /// <summary>Kennt er diesen Weg? Dann zählt die Dunkelheit nur halb.</summary>
    public bool KenntWeg { get; set; }
    /// <summary>
    /// Wie viel Gefahr er gerade in Kauf nimmt, 1 ist normal, waghalsig 1,4 und vorsichtig 0,77 (P124). Dadurch wird die Zeit fürs Sichern geteilt.
    /// Ehrgeizig, abenteuerlustig und stur gelten nicht immer, deshalb setzt sie das Entscheiden am Berg (S4.1).
    /// </summary>
    public double Wagemut { get; set; } = 1;
    /// <summary>Was in dieser Lage dazukommt: Ehrgeiz, Abenteuerlust und Sturheit (FIX-15 B, Fund 31). Das Entscheiden am Berg setzt es.</summary>
    public double WagemutLage { get; set; } = 1;
    /// <summary>Damit wird die Zeit zum Sichern geteilt.</summary>
    public double Sicherungsmut => Wagemut * WagemutLage;

    /// <summary>So sind sie zuletzt geklettert. Wer die Sicherung wechselt, verliert 5 Minuten.</summary>
    public Seilart? Zuletzt { get; set; }

    public Geher(Kletterer wer, Koerper koerper, Ausstattung? ausstattung = null) { Wer = wer; Koerper = koerper; Ausstattung = ausstattung ?? new Ausstattung(); }

    /// <summary>Setzt den Wagemut nach dem Charakter, der immer gilt.</summary>
    public Geher NachCharakter(Zug zuege, Bewegungsregeln r)
    {
        Wagemut = ((zuege & Zug.Waghalsig) != 0 ? r.Waghalsig : 1) * ((zuege & Zug.Vorsichtig) != 0 ? r.VorsichtigCharakter : 1);
        return this;
    }

    public double Koennen(Faehigkeit f, double feldwert = 10) => Koerper.Koennen(f, feldwert);
    public bool Tot => Koerper.Tot;
}
