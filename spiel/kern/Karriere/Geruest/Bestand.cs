using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere;

public enum Personenart : byte
{
    Kletterer,
    /// <summary>Klettert nicht mehr oder nie, stellt aber Expeditionen auf die Beine (P209).</summary>
    Organisator,
    /// <summary>Ein Hochträger, der dauerhaft in der Welt bleibt (P163).</summary>
    Hochtraeger,
    /// <summary>Gehört zur Familie eines anderen und klettert nicht.</summary>
    Angehoeriger,
    /// <summary>Ein reicher Gast, der sich auf Berge führen lässt (P152).</summary>
    Gast,
    /// <summary>Eine Legende von früher. Sie zieht nicht mehr selbst los, berät und nimmt Schützlinge.</summary>
    Legende,
}

/// <summary>Jemand in der Welt. Name, Können und Charakter stehen am Kletterer, alles andere hängen die Themen an.</summary>
public sealed class Mensch
{
    public Kletterer Kletterer { get; }
    public int Nummer => Kletterer.Nummer;
    public string Name => Kletterer.Name;
    public Personenart Art { get; internal set; }
    /// <summary>Seit wann es ihn in dieser Welt gibt.</summary>
    public DateOnly Seit { get; }
    public DateOnly? Todestag { get; internal set; }
    public bool Lebt => Todestag is null;

    internal Mensch(Kletterer k, Personenart art, DateOnly seit) => (Kletterer, Art, Seit) = (k, art, seit);
}

/// <summary>
/// Der gemeinsame Bestand an Leuten, aufgebaut auf der <see cref="Kartei"/> des Kerns. Wer stirbt, bleibt mit seinem Namen stehen, zählt aber nicht mehr zu den Lebenden.
/// In der Kartei können auch andere stehen, etwa Hobbyleute für eine einzige Tour. Zur Welt gehört nur, wer hier aufgenommen ist.
/// </summary>
public sealed class Bestand
{
    private readonly Karrierewelt _k;
    private readonly Dictionary<int, Mensch> _nachNummer = new();
    private readonly List<Mensch> _lebende = new();
    internal const string GeburtstagArt = "geruest/geburtstag";

    internal Bestand(Karrierewelt k) => _k = k;

    /// <summary>Alle Lebenden nach ihrer Nummer. Nicht jeden Tag durchgehen, dafür gibt es Vormerkungen und <see cref="Geburtstag"/>.</summary>
    public IReadOnlyList<Mensch> Lebende { get { Durchgaenge++; return _lebende; } }
    /// <summary>Wie viele leben, ohne sie durchzugehen.</summary>
    public int AnzahlLebende => _lebende.Count;
    /// <summary>Alle, die es je gab.</summary>
    public int Anzahl => _nachNummer.Count;
    /// <summary>Alle, auch die Toten, nach ihrer Nummer. Nur für Seiten, die jemanden suchen.</summary>
    public IEnumerable<Mensch> Alle { get { Durchgaenge++; return _nachNummer.Values.OrderBy(p => p.Nummer); } }
    /// <summary>Wie oft jemand die ganze Liste haben wollte. Eine Prüfung achtet darauf, dass es selten bleibt.</summary>
    public long Durchgaenge { get; private set; }

    public Mensch this[int nummer] => _nachNummer.TryGetValue(nummer, out var p) ? p : throw new KeyNotFoundException($"Person {nummer} gehört nicht zur Welt");
    public Mensch? Finde(int nummer) => _nachNummer.GetValueOrDefault(nummer);
    public bool Lebt(int nummer) => Finde(nummer) is { Lebt: true };
    public int Alter(int nummer) { var p = this[nummer]; return p.Kletterer.Alter(p.Todestag ?? _k.Heute); }

    /// <summary>Nimmt jemanden in die Welt auf. Er muss schon in der Kartei stehen. Läuft die Welt, legen alle Themen gleich ihre Angaben an.</summary>
    public Mensch Nimm(Kletterer k, Personenart art = Personenart.Kletterer)
    {
        if (_k.Kern.Kartei.Finde(k.Nummer) != k) throw new ArgumentException($"{k.Name} steht nicht in der Kartei");
        var p = new Mensch(k, art, _k.Heute);
        Trage(p);
        MerkeGeburtstag(p);
        _k.NimmAuf(p);
        return p;
    }

    /// <summary>Aus einem Hochträger wird ein Bergsteiger (P165), aus einem Kletterer ein Organisator (P277).</summary>
    public void Wechsle(int nummer, Personenart art) => this[nummer].Art = art;

    private void Trage(Mensch p)
    {
        _nachNummer.Add(p.Nummer, p);
        if (!p.Lebt) return;
        // Neue haben immer die höchste Nummer. Nur wer schon lange in der Kartei steht, kommt dazwischen
        int i = _lebende.Count;
        while (i > 0 && _lebende[i - 1].Nummer > p.Nummer) i--;
        _lebende.Insert(i, p);
    }

    /// <summary>Nur für Thema 2, alle anderen rufen <see cref="ILeute.Stirbt"/>. Gibt nein, wenn er schon tot ist.</summary>
    internal bool IstGestorben(int nummer, DateOnly? am = null)
    {
        var p = this[nummer];
        if (!p.Lebt) return false;
        p.Todestag = am is { } tag && tag < _k.Heute ? tag : _k.Heute;
        _lebende.Remove(p);
        return true;
    }

    // ---- Geburtstage (P343) ----------------------------------------------------------------------------------------------------

    private void MerkeGeburtstag(Mensch p) => _k.Vormerkliste.Merke(NaechsterGeburtstag(p.Kletterer.Geburtstag, _k.Heute), GeburtstagArt, p.Nummer);

    /// <summary>Der nächste Geburtstag ab diesem Tag, der Tag selbst zählt mit. Wer am 29. Februar geboren ist, feiert sonst am 1. März.</summary>
    public static DateOnly NaechsterGeburtstag(DateOnly geboren, DateOnly ab)
    {
        for (int jahr = ab.Year; ; jahr++)
        {
            var t = geboren is { Month: 2, Day: 29 } && !DateTime.IsLeapYear(jahr) ? new DateOnly(jahr, 3, 1) : new DateOnly(jahr, geboren.Month, geboren.Day);
            if (t >= ab) return t;
        }
    }

    internal void HatGeburtstag(Vormerkung v)
    {
        var p = this[v.Wer];
        _k.Vormerkliste.Merke(NaechsterGeburtstag(p.Kletterer.Geburtstag, _k.Heute.AddDays(1)), GeburtstagArt, p.Nummer);
        _k.Verteiler.Melde(new Geburtstag(p.Nummer, p.Kletterer.Alter(_k.Heute)));
    }

    // ---- Spielstand ------------------------------------------------------------------------------------------------------------

    internal JsonArray Speichern()
    {
        var l = new JsonArray();
        foreach (var p in _nachNummer.Values.OrderBy(p => p.Nummer))
        {
            var a = new JsonArray(p.Nummer, (int)p.Art, p.Seit.DayNumber);
            if (p.Todestag is { } t) a.Add(t.DayNumber);
            l.Add((JsonNode)a);
        }
        return l;
    }

    internal void Laden(JsonArray l)
    {
        foreach (var n in l)
        {
            var a = n!.AsArray();
            int nr = a[0]!.GetValue<int>();
            Trage(new Mensch(_k.Kern.Kartei.Finde(nr) ?? throw new FormatException("Person " + nr), (Personenart)a[1]!.GetValue<int>(), DateOnly.FromDayNumber(a[2]!.GetValue<int>()))
            { Todestag = a.Count > 3 ? DateOnly.FromDayNumber(a[3]!.GetValue<int>()) : null });
        }
    }
}
