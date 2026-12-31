using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere;

/// <summary>Etwas, womit der Spieler seine Zeit verbringt.</summary>
/// <param name="Was">Der Name, unter dem ein Thema es angemeldet hat, zum Beispiel training.</param>
/// <param name="Angabe">Was genau, zum Beispiel die Fähigkeit. Leer, wenn es nichts zu wählen gibt.</param>
public sealed record Tat(string Was, string Angabe = "");

/// <summary>
/// Was an einem Tag dran ist (P77). An einem Arbeitstag ist <see cref="Erste"/> der Abend und <see cref="Zweite"/> zählt nicht. An einem freien Tag gehört der ganze Tag
/// der ersten Sache, mit einer zweiten zählt jede halb.
/// </summary>
public sealed record Tagesplan(Tat Erste, Tat? Zweite = null);

/// <summary>So viel Zeit steckt heute in einer Sache.</summary>
/// <param name="Anteil">1 für einen ganzen freien Tag, 0,5 für einen halben, sonst der Wert eines Abends im Beruf.</param>
public readonly record struct Tagesanteil(int Wer, DateOnly Tag, double Anteil, bool Abend, string Angabe);

/// <summary>Ein Termin des Spielers. An seinem Morgen hält das Spiel immer an.</summary>
public sealed record Termin(long Nr, DateOnly Tag, string Von, TextRef Text);

/// <summary>Warum das Spiel beim Vorspulen anhält (P77). Termine, Fragen, der Berg und der eigene Tod halten immer, den Rest darf man abschalten.</summary>
public enum Anhaltegrund : byte { Termin, Frage, AmBerg, Gestorben, Einladung, UnfallBeiFreunden, GeldAus, VerletzungVerheilt }

/// <param name="Wer">Um wen es geht, 0 bei niemand Bestimmtem.</param>
public sealed record Halt(Anhaltegrund Grund, int Wer = 0, TextRef? Text = null);

/// <summary>Wie weit vorgespult wurde und warum das Spiel dort anhält. Ohne Grund ist das gewünschte Datum erreicht.</summary>
public sealed record Vorlauf(DateOnly Von, DateOnly Bis, IReadOnlyList<Halt> Halte);

/// <summary>Der Kalender des Spielers: Wochenplan, einzelne Tage, Termine und wann das Spiel anhält (P77).</summary>
public sealed class Kalender
{
    private readonly Karrierewelt _k;
    private readonly Dictionary<string, Action<Tagesanteil>> _taten = new(StringComparer.Ordinal);
    private readonly Tagesplan[] _woche;
    private readonly SortedDictionary<DateOnly, Tagesplan> _tage = new();
    private readonly SortedDictionary<long, Termin> _termine = new();
    private readonly HashSet<Anhaltegrund> _aus = new();
    internal const string TerminArt = "geruest/termin";

    /// <summary>Diese Gründe lassen sich nicht abschalten.</summary>
    public static readonly IReadOnlySet<Anhaltegrund> Immer = new HashSet<Anhaltegrund> { Anhaltegrund.Termin, Anhaltegrund.Frage, Anhaltegrund.AmBerg, Anhaltegrund.Gestorben };

    internal Kalender(Karrierewelt k) { _k = k; _woche = k.Regeln.Wochenplan.ToArray(); }

    // ---- Womit man seine Zeit verbringt -------------------------------------------------------------------------------------

    /// <summary>Ein Thema sagt, was der Spieler tun kann und was dann passiert. Gehört in <see cref="Thema.Verbinde()"/>.</summary>
    public void Biete(string was, Action<Tagesanteil> tun)
    {
        if (!_taten.TryAdd(was, tun)) throw new InvalidOperationException("Das bietet schon ein anderes Thema an: " + was);
    }

    /// <summary>Alles, was sich in den Wochenplan legen lässt.</summary>
    public IReadOnlyCollection<string> Angebot => _taten.Keys;

    /// <summary>Der Wochenplan von Montag bis Sonntag. Er läuft weiter, bis man ihn ändert.</summary>
    public IReadOnlyList<Tagesplan> Woche => _woche;

    public void SetzeWochentag(DayOfWeek tag, Tagesplan b) { Pruefe(b); _woche[Stelle(tag)] = b; }

    /// <summary>Belegt einen einzelnen Tag anders. Ohne Angabe gilt wieder der Wochenplan.</summary>
    public void SetzeTag(DateOnly tag, Tagesplan? b)
    {
        if (tag < _k.Heute) throw new ArgumentException("Dieser Tag ist schon vorbei", nameof(tag));
        if (b is null) { _tage.Remove(tag); return; }
        Pruefe(b);
        _tage[tag] = b;
    }

    public Tagesplan Am(DateOnly tag) => _tage.TryGetValue(tag, out var b) ? b : _woche[Stelle(tag.DayOfWeek)];
    public bool Einzeln(DateOnly tag) => _tage.ContainsKey(tag);

    private void Pruefe(Tagesplan b)
    {
        foreach (var t in new[] { b.Erste, b.Zweite })
            if (t is not null && !_taten.ContainsKey(t.Was)) throw new ArgumentException("Das bietet niemand an: " + t.Was);
        if (b.Zweite == b.Erste) throw new ArgumentException("Zweimal dieselbe Sache ist ein ganzer Tag");
    }

    private static int Stelle(DayOfWeek t) => ((int)t + 6) % 7;

    /// <summary>Der Spieler lebt den heutigen Tag zuhause.</summary>
    internal void LebeTag()
    {
        int ich = _k.Spieler;
        var b = Am(_k.Heute);
        bool arbeitet = _k.Geld.Arbeitet(ich, _k.Heute);
        if (arbeitet) Tu(b.Erste, _k.Regeln.Beruf(_k.Geld.Beruf(ich)).Abend, true);
        else if (b.Zweite is null) Tu(b.Erste, 1, false);
        else { Tu(b.Erste, _k.Regeln.GeteilterTag, false); Tu(b.Zweite, _k.Regeln.GeteilterTag, false); }
        // Wozu nichts mehr angeboten wird, das ist freie Zeit
        double Ruhe(Tat t) => t.Was == "erholung" || !_taten.ContainsKey(t.Was) ? 1 : 0;
        _k.Leute.LebteTag(ich, arbeitet, b.Zweite is { } z ? (Ruhe(b.Erste) + Ruhe(z)) / 2 : Ruhe(b.Erste));

        void Tu(Tat t, double anteil, bool abend)
        {
            // Bietet eine neue Version etwas nicht mehr an, bleibt der Tag leer, bis der Spieler ihn neu belegt
            if (_taten.TryGetValue(t.Was, out var tun)) tun(new Tagesanteil(ich, _k.Heute, anteil, abend, t.Angabe));
        }
    }

    /// <summary>Wochenplan, einzelne Tage und Termine gehörten dem alten Spieler. Woran das Spiel anhält, ist eine Einstellung und bleibt.</summary>
    internal void NeuerSpieler()
    {
        _k.Regeln.Wochenplan.ToArray().CopyTo(_woche, 0); _tage.Clear();
        foreach (long nr in _termine.Keys.ToArray()) Streiche(nr);
    }

    internal void Aufraeumen() { while (_tage.Count > 0 && _tage.First().Key is var t && t < _k.Heute) _tage.Remove(t); }

    // ---- Termine --------------------------------------------------------------------------------------------------------------

    /// <summary>Was als Nächstes ansteht, das Früheste zuerst.</summary>
    public IEnumerable<Termin> Termine => _termine.Values.OrderBy(t => t.Tag).ThenBy(t => t.Nr);

    /// <summary>Trägt dem Spieler einen Termin ein, zum Beispiel eine Frist oder den Zahltag. An seinem Morgen hält das Spiel an.</summary>
    /// <returns>Die Nummer, mit der man ihn wieder streichen kann.</returns>
    public long Trage(DateOnly tag, string von, TextRef text)
    {
        long nr = _k.Vormerkliste.Merke(tag, TerminArt, _k.Spieler);
        _termine[nr] = new Termin(nr, tag, von, text);
        return nr;
    }

    public bool Streiche(long nr) => _termine.Remove(nr) && _k.Vormerkliste.Streiche(nr);

    internal void TerminIstDa(Vormerkung v)
    {
        if (_termine.Remove(v.Nr, out var t)) _k.Halte(Anhaltegrund.Termin, 0, t.Text);
    }

    // ---- Anhalten -------------------------------------------------------------------------------------------------------------

    public bool HaeltBei(Anhaltegrund g) => !_aus.Contains(g);

    public void SetzeHalt(Anhaltegrund g, bool an)
    {
        if (Immer.Contains(g)) throw new ArgumentException("Das lässt sich nicht abschalten: " + g);
        if (an) _aus.Remove(g); else _aus.Add(g);
    }

    // ---- Spielstand -----------------------------------------------------------------------------------------------------------

    internal JsonObject Speichern()
    {
        var o = new JsonObject { ["woche"] = new JsonArray(_woche.Select(b => (JsonNode?)Schreibe(b)).ToArray()) };
        if (_tage.Count > 0) o["tage"] = new JsonArray(_tage.Select(t => (JsonNode?)new JsonArray(t.Key.DayNumber, Schreibe(t.Value))).ToArray());
        if (_termine.Count > 0) o["termine"] = new JsonArray(_termine.Values.Select(t => (JsonNode?)new JsonArray(t.Nr, t.Tag.DayNumber, t.Von, Textstand.Schreibe(t.Text))).ToArray());
        if (_aus.Count > 0) o["aus"] = new JsonArray(_aus.OrderBy(g => g).Select(g => (JsonNode?)g.ToString()).ToArray());
        return o;
    }

    internal void Laden(JsonObject o)
    {
        var w = o["woche"]!.AsArray();
        for (int i = 0; i < 7; i++) _woche[i] = Lies(w[i]!);
        foreach (var n in o["tage"]?.AsArray() ?? new JsonArray()) _tage[DateOnly.FromDayNumber(n![0]!.GetValue<int>())] = Lies(n[1]!);
        foreach (var n in o["termine"]?.AsArray() ?? new JsonArray())
            _termine[n![0]!.GetValue<long>()] = new Termin(n[0]!.GetValue<long>(), DateOnly.FromDayNumber(n[1]!.GetValue<int>()), n[2]!.GetValue<string>(), Textstand.Lies(n[3]!.AsArray()));
        foreach (var n in o["aus"]?.AsArray() ?? new JsonArray()) if (Enum.TryParse<Anhaltegrund>(n!.GetValue<string>(), out var g)) _aus.Add(g);
    }

    private static JsonArray Schreibe(Tagesplan b) => b.Zweite is { } z ? new JsonArray(b.Erste.Was, b.Erste.Angabe, z.Was, z.Angabe) : new JsonArray(b.Erste.Was, b.Erste.Angabe);
    private static Tagesplan Lies(JsonNode n)
    {
        var a = n.AsArray();
        return new Tagesplan(new Tat(a[0]!.GetValue<string>(), a[1]!.GetValue<string>()), a.Count > 2 ? new Tat(a[2]!.GetValue<string>(), a[3]!.GetValue<string>()) : null);
    }
}

/// <summary>Ein Text mit seinen Lücken im Spielstand, als Schlüssel, damit er nach einem Sprachwechsel stimmt.</summary>
internal static class Textstand
{
    public static JsonArray Schreibe(TextRef t)
    {
        var a = new JsonArray(t.Schluessel);
        foreach (var (k, w) in t.Werte.OrderBy(x => x.Key, StringComparer.Ordinal)) { a.Add(k); a.Add(w); }
        return a;
    }

    public static TextRef Lies(JsonArray a)
    {
        var w = new Dictionary<string, string>();
        for (int i = 1; i + 1 < a.Count; i += 2) w[a[i]!.GetValue<string>()] = a[i + 1]!.GetValue<string>();
        return new TextRef(a[0]!.GetValue<string>(), w);
    }
}
