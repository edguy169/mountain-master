using MountainMaster.Kern.Karriere.Platzhalter;

namespace MountainMaster.Kern.Karriere;

/// <summary>Welche Themen in einer Welt stecken. Im Spiel immer alle echten. In Prüfungen darf nur das eigene echt sein, dann stören die Fehler der anderen nicht.</summary>
public sealed class Themenwahl
{
    // Leute zuerst, danach wer nur Angaben an sie hängt, zuletzt wer damit etwas unternimmt
    private static readonly (string Kennung, Func<Thema> Echt, Func<Thema> Platz)[] Feste =
    {
        ("leute", () => new Leute.Leutethema(), () => new LeutePlatzhalter()),
        ("beziehungen", () => new Beziehungen.Beziehungsthema(), () => new BeziehungenPlatzhalter()),
        ("geld", () => new Geld.Geldthema(), () => new GeldPlatzhalter()),
        ("ruhm", () => new Ruhm.Ruhmthema(), () => new RuhmPlatzhalter()),
        ("planung", () => new Planung.Planungsthema(), () => new PlanungPlatzhalter()),
        ("expeditionen", () => new Expeditionen.Expeditionsthema(), () => new ExpeditionenPlatzhalter()),
        ("zeit", () => new Zeit.Zeitthema(), () => new ZeitPlatzhalter()),
        ("fern", () => new Fern.Fernthema(), () => new FernPlatzhalter()),
        ("seiten", () => new Kern.Seiten.Karriere.Seitenthema(), () => new SeitenPlatzhalter()),
    };

    private readonly Func<string, bool> _echt;
    private readonly IReadOnlyList<Func<Thema>> _dazu;
    private readonly IReadOnlyDictionary<string, Func<Thema>> _statt;

    private Themenwahl(Func<string, bool> echt, IReadOnlyList<Func<Thema>>? dazu = null, IReadOnlyDictionary<string, Func<Thema>>? statt = null) =>
        (_echt, _dazu, _statt) = (echt, dazu ?? Array.Empty<Func<Thema>>(), statt ?? new Dictionary<string, Func<Thema>>());

    public static IReadOnlyList<string> Kennungen { get; } = Feste.Select(a => a.Kennung).ToArray();

    /// <summary>So läuft das Spiel.</summary>
    public static readonly Themenwahl Echt = new(_ => true);
    public static readonly Themenwahl NurPlatzhalter = new(_ => false);
    /// <summary>Nur diese Themen sind echt, zum Beispiel "geld".</summary>
    public static Themenwahl Nur(params string[] kennungen)
    {
        foreach (string k in kennungen) if (!Kennungen.Contains(k)) throw new ArgumentException("Dieses Thema gibt es nicht: " + k);
        return new(kennungen.Contains);
    }
    /// <summary>Legt ein weiteres Thema dazu, in Prüfungen etwa eines, das nur mitschreibt.</summary>
    public Themenwahl Und(Func<Thema> thema) => new(_echt, _dazu.Append(thema).ToArray(), _statt);
    /// <summary>Tauscht eines davon gegen ein eigenes aus, zum Beispiel gegen einen Platzhalter mit anderen Antworten.</summary>
    public Themenwahl Statt(string kennung, Func<Thema> thema) => new(_echt, _dazu, new Dictionary<string, Func<Thema>>(_statt) { [kennung] = thema });

    internal Satz Baue()
    {
        var alle = Feste.Select(a => _statt.TryGetValue(a.Kennung, out var s) ? s() : _echt(a.Kennung) ? a.Echt() : a.Platz()).Concat(_dazu.Select(d => d())).ToList();
        if (alle.Select(t => t.Kennung).Distinct().Count() != alle.Count) throw new InvalidOperationException("Zwei Themen haben dieselbe Kennung");
        for (int i = 0; i < Feste.Length; i++) if (alle[i].Kennung != Feste[i].Kennung) throw new InvalidOperationException($"Das Thema {Feste[i].Kennung} nennt sich {alle[i].Kennung}");
        return new Satz(alle);
    }

    internal sealed record Satz(IReadOnlyList<Thema> Alle)
    {
        public T Hole<T>() where T : class => Alle.OfType<T>().First();
    }
}
