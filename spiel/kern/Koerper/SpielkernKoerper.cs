using System.Globalization;
using System.Text.Json.Nodes;

namespace MountainMaster.Kern;

/// <summary>Was der Rechenkern über die Körper hält (S3b). Im Spielstand steht je Kletterer nur, was vom gesunden Körper abweicht.</summary>
public sealed partial class Spielkern
{
    public const string KoerperImStand = "koerper";

    private readonly Dictionary<int, Koerper> _koerper = new();
    private Koerperregeln? _koerperregeln;
    private Datenbestand? _koerperregelnAus;

    /// <summary>Alle Regeln für den Körper, einmal aus den geladenen Daten gebaut.</summary>
    public Koerperregeln Koerperregeln
    {
        get
        {
            var daten = Daten ?? throw new InvalidOperationException("Der Kern ist noch nicht gestartet");
            if (_koerperregeln is null || !ReferenceEquals(daten, _koerperregelnAus)) (_koerperregeln, _koerperregelnAus) = (new Koerperregeln(daten, Eigenschaften), daten);
            return _koerperregeln;
        }
    }

    /// <summary>Der Körper eines Kletterers aus der Kartei. Wer noch keinen hat, ist gesund und ausgeruht.</summary>
    public Koerper Koerper(int nummer)
    {
        if (!_koerper.TryGetValue(nummer, out var k)) _koerper[nummer] = k = new Koerper(Kartei[nummer], Koerperregeln);
        return k;
    }

    /// <summary>Alle wieder gesund und ausgeruht, für eine neue einzelne Tour mit denselben Leuten.</summary>
    /// <summary>In der Karriere behalten alle, die gerade mit dem Spieler am Berg sind, ihren Körper aus der Welt, denn dort steht, was sie mitgebracht haben (Anfrage 30).</summary>
    public void VergissKoerper()
    {
        var da = Karrierewelt?.SpielerAmBerg?.Leute.Where(_koerper.ContainsKey).Select(w => (Wer: w, Koerper: _koerper[w])).ToArray();
        _koerper.Clear();
        if (da is not null) foreach (var (wer, k) in da) _koerper[wer] = k;
    }

    /// <summary>Alle stehen am Ausgangspunkt, die Tour beginnt (P323): Glück der Tour, trocken, und angepasst wie nach einem normalen Anmarsch dorthin.</summary>
    /// <param name="ausgangspunkt">Feld von Basislager, Hütte oder Zeltplatz.</param>
    public void BeginneTour(IEnumerable<int> leute, int ausgangspunkt, DateOnly tag)
    {
        double hoehe = (Gelaende ?? throw new InvalidOperationException("Keine Gegend betreten")).Z[ausgangspunkt];
        _tourtag = tag; foreach (int nr in leute) Koerperregeln.BeginneTour(Koerper(nr), Wuerfel, tag, hoehe);
    }
    /// <summary>Der Tag, an dem zuletzt jemand eine Tour begonnen hat.</summary>
    private DateOnly _tourtag;

    /// <summary>
    /// Trägt das Ergebnis einer Bewegung in die Körper ein: Energie, Kälte, Flasche und Verletzungen. Die Ausrüstung im Einsatz nutzt sich dabei ab (P139). Temperatur und Wind kommen aus dem Wetter der Welt, für die Mitte des Stücks.
    /// </summary>
    /// <param name="leute">Dieselben wie bei der Bewegung, für den Helm.</param>
    public List<Koerpermeldung> TrageEin(Bewegung.Ergebnis ergebnis, IReadOnlyList<Bewegung.Geher> leute)
    {
        var welt = Welt ?? throw new InvalidOperationException("Erst eine Welt bauen");
        var m = new List<Koerpermeldung>();
        foreach (var s in ergebnis.Stuecke)
        {
            Bewegung.Geher? g = null;
            foreach (var x in leute) if (x.Wer.Nummer == s.Kletterer) g = x;
            var (tag, uhr) = MountainMaster.Kern.Bewegung.Verhaeltnisse.Zeit(s.Tag, s.Uhr + s.Stunden / 2);
            var helm = g?.Ausstattung[Bewegung.Teil.Helm];
            Koerperregeln.Bewege(g?.Koerper ?? Koerper(s.Kletterer), s, welt.Luft(s.FeldVon, tag, uhr, (s.HoeheVon + s.HoeheBis) / 2), Wuerfel, m, helm is not null, helm?.Angeschlagen ?? false);
            if (g is not null) NutzeAb(g, leute, s);
        }
        return m;
    }

    private void SpeichereKoerper(JsonObject stand)
    {
        var o = new JsonObject();
        foreach (var (nr, k) in _koerper.OrderBy(p => p.Key))
            if (k.Speichern() is { Count: > 0 } x) o[nr.ToString(CultureInfo.InvariantCulture)] = x;
        if (o.Count > 0) stand[KoerperImStand] = o;
    }

    /// <summary>Nach den Kletterern laden. Ältere Spielstände haben den Eintrag nicht, dann sind alle gesund.</summary>
    private void LadeKoerper(JsonObject stand)
    {
        var neu = new Dictionary<int, Koerper>();
        if (stand[KoerperImStand] is JsonObject o)
        {
            try
            {
                foreach (var (nr, x) in o)
                {
                    int n = int.Parse(nr, CultureInfo.InvariantCulture);
                    neu[n] = MountainMaster.Kern.Koerper.Laden(x!.AsObject(), Kartei.Finde(n) ?? throw new FormatException("koerper " + nr), Koerperregeln);
                }
            }
            catch (Exception e) when (e is FormatException or InvalidOperationException or NullReferenceException or ArgumentException) { throw new SpielstandException(e, "spielstand.kaputt", ("grund", e.Message)); }
        }
        _koerper.Clear();
        foreach (var (n, k) in neu) _koerper[n] = k;
    }
}
