using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

/// <summary>Was der Rechenkern über Bewegung und Gefahren hält (S3a).</summary>
public sealed partial class Spielkern
{
    private const string BewegungImStand = "bewegung";
    private Unterwegs? _unterwegs;

    /// <summary>Gehen, Klettern, Sichern und Gefahren in der Welt der laufenden Tour. Wird beim ersten Zugriff gebaut und gehört zu genau dieser Welt.</summary>
    public Unterwegs Unterwegs
    {
        get
        {
            var welt = Welt ?? throw new InvalidOperationException("Erst eine Welt bauen");
            if (_unterwegs is null || !ReferenceEquals(_unterwegs.Welt, welt)) { _unterwegs = Bewegung.Unterwegs.Baue(Daten!, welt); _unterwegs.Lager = () => ReferenceEquals(Welt, welt) ? Lagerbuch : null; }
            return _unterwegs;
        }
    }

    /// <summary>Jemand aus der Kartei, bereit für den Berg, mit seinem Körper, seinem Charakter und dem, was er dabeihat.</summary>
    public Geher Geher(int nummer, Ausstattung ausstattung, double lastKg = 0)
    {
        var k = Kartei[nummer];
        var g = new Geher(k, Koerper(nummer), ausstattung) { LastKg = lastKg }.NachCharakter(Blick.Von(k, Eigenschaften).Zuege, Unterwegs.Regeln); foreach (var (route, wie) in GeuebtVon?.Invoke(nummer) ?? GeuebtInDerWelt(nummer)) g.Geuebt[route] = wie; return g;
    }
    /// <summary>Was jemand auf welcher Route schon eingeübt hat, bei einer fernen Tour. Auf der Karte des Spielers sagt es die Welt selbst.</summary>
    internal Func<int, IEnumerable<(string Route, Einuebung Wie)>>? GeuebtVon { get; set; }
    /// <summary>Wer in der Karriere eine Route schon geklettert ist, geht sie leichter (P71). Ohne Karriere niemand.</summary>
    private IEnumerable<(string, Einuebung)> GeuebtInDerWelt(int wer)
    {
        if (Karrierewelt is not { } k || Blatt is not null || Gelaende is null || !k.Bestand.Lebt(wer)) yield break; foreach (var r in Gelaende.Routen) if (k.Leute.Eingeuebt(wer, r.Id) is { Geklettert: true } e) yield return (r.Id, e);
    }

    // Fixseile, losgetretene Wechten und die Haken der echten Touren gehören zum Berg. Alles andere ergibt sich aus Welt und Wetter.
    private void SpeichereBewegung(JsonObject stand)
    {
        if (Welt is null || _unterwegs is null || !ReferenceEquals(_unterwegs.Welt, Welt)) return;
        stand[BewegungImStand] = new JsonObject { ["fixseile"] = _unterwegs.Fixseile.Speichern(), ["wechten"] = _unterwegs.Gefahren.Wechten.Speichern(), ["haken"] = _unterwegs.Rechnung.Stecken!.Speichern(), ["klettern"] = _unterwegs.Gefahren.Kletternde.Speichern(), ["staende"] = Vorausschau.Staende.Count == 0 ? null : new JsonArray(Vorausschau.Staende.Order().Select(f => (JsonNode?)f).ToArray()) };
    }

    private void LadeBewegung(JsonObject stand)
    {
        _unterwegs = null;
        if (Welt is null || stand[BewegungImStand] is not JsonObject o) return;      // ältere Spielstände haben noch nichts davon
        try { Unterwegs.Fixseile.Laden(o["fixseile"]!.AsObject()); Unterwegs.Gefahren.Wechten.Laden(o["wechten"]!.AsArray()); if (o["haken"] is JsonObject h) Unterwegs.Rechnung.Stecken!.Laden(h); if (o["klettern"] is JsonArray l) Unterwegs.Gefahren.Kletternde.Laden(l); if (o["staende"] is JsonArray st) Vorausschau.Staende.UnionWith(st.Select(x => x!.GetValue<int>()).Where(f => f >= 0 && f < Welt.Gelaende.N)); }
        catch (Exception e) when (e is NullReferenceException or InvalidOperationException or FormatException or InvalidDataException or ArgumentException or KeyNotFoundException or IndexOutOfRangeException)
        { throw new SpielstandException(e, "spielstand.kaputt", ("grund", e.Message)); }
    }
}
