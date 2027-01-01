using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MountainMaster.Kern;

/// <summary>Art einer Angabe in einer Nachricht (alles ist JSON).</summary>
public enum Typ { Text, Zahl, Wahrheit, Liste, Objekt }

/// <summary>Eine Angabe in den Daten einer Nachricht, mit Namen und Art.</summary>
public sealed record Angabe(string Name, Typ Typ, string Text);

/// <summary>Eine Nachrichtenart einer Seite mit ihren Angaben. Die Liste je Seite steht in spiel/BRUECKE.md.</summary>
public sealed record NachrichtenArt(string Art, string Text, IReadOnlyList<Angabe> Angaben)
{
    public NachrichtenArt(string art, string text, params Angabe[] angaben) : this(art, text, (IReadOnlyList<Angabe>)angaben) { }
}

/// <summary>
/// Eine Seite der Oberfläche aus Sicht des Kerns. Je Seite gibt es eine feste Liste, was der Kern liefert (<see cref="Liefert"/>)
/// und welche Auswahlen die Seite schicken darf (<see cref="Auswahlen"/>). Alles andere weist die Brücke ab (P325).
/// </summary>
public abstract class Seite
{
    public abstract string Name { get; }
    public abstract IReadOnlyList<NachrichtenArt> Liefert { get; }
    public abstract IReadOnlyList<NachrichtenArt> Auswahlen { get; }
    /// <summary>Eine Auswahl ist angekommen und geprüft. Antworten gehen über <paramref name="bruecke"/>.</summary>
    public abstract void BeiAuswahl(string art, JsonObject daten, Bruecke bruecke);
    /// <summary>Eine Auswahl ging schief. Die Seite zeigt noch einmal, was gilt.</summary>
    internal virtual void NachFehler(Bruecke bruecke) { }
}

/// <summary>
/// Die Brücke zwischen Kern und Oberfläche. Beide reden nur über Nachrichten in JSON der Form
/// {"seite":"...","art":"...","daten":{...}}. Die Oberfläche rechnet nichts selbst, ihre Klicks kommen nur als Auswahl an.
/// Der Kern schickt fertige Werte zurück. Die Brücke prüft jede Nachricht gegen die Liste der Seite.
/// </summary>
public sealed class Bruecke
{
    public const int MaxNachrichtBytes = 1_000_000;
    public const string FehlerSeite = "bruecke";

    private readonly Dictionary<string, Seite> _seiten = new();
    private readonly Seite _fehler = new FehlerSeiteImpl();

    /// <summary>Fertiger JSON-Text einer Nachricht an die Oberfläche (das Fenster reicht ihn an WebView2 weiter).</summary>
    public event Action<string>? AnOberflaeche;

    public Bruecke() => _seiten[FehlerSeite] = _fehler;

    public IReadOnlyCollection<Seite> Seiten => _seiten.Values;

    public void Registriere(Seite seite)
    {
        if (!_seiten.TryAdd(seite.Name, seite))
            throw new InvalidOperationException($"Seite '{seite.Name}' ist schon angemeldet");
        foreach (var a in seite.Liefert.Concat(seite.Auswahlen))
            if (string.IsNullOrWhiteSpace(a.Art)) throw new InvalidOperationException($"Seite '{seite.Name}' hat eine Nachrichtenart ohne Namen");
        var doppelt = seite.Liefert.GroupBy(a => a.Art).Concat(seite.Auswahlen.GroupBy(a => a.Art)).FirstOrDefault(g => g.Count() > 1);
        if (doppelt is not null) throw new InvalidOperationException($"Seite '{seite.Name}': Nachrichtenart '{doppelt.Key}' kommt doppelt vor");
    }

    // ---- Kern -> Oberfläche ---------------------------------------------------------------------------------------------

    /// <summary>Der Kern schickt fertige Werte. Seite, Art und Angaben müssen in der Liste der Seite stehen, sonst ist es ein Fehler im Kern.</summary>
    public void Senden(string seite, string art, JsonObject daten)
    {
        if (!_seiten.TryGetValue(seite, out var s)) throw new InvalidOperationException($"Seite '{seite}' ist nicht angemeldet");
        var na = s.Liefert.FirstOrDefault(a => a.Art == art)
                 ?? throw new InvalidOperationException($"Seite '{seite}' liefert keine Nachricht '{art}' (nicht in der Liste)");
        var problem = Pruefe(na, daten);
        if (problem is not null) throw new InvalidOperationException($"Nachricht {seite}/{art} passt nicht zur Liste: {problem}");
        AnOberflaeche?.Invoke(Nachricht(seite, art, daten));
    }

    public static string Nachricht(string seite, string art, JsonObject daten)
    {
        var n = new JsonObject { ["seite"] = seite, ["art"] = art, ["daten"] = daten.DeepClone() };
        return n.ToJsonString();
    }

    // ---- Oberfläche -> Kern ---------------------------------------------------------------------------------------------

    /// <summary>Eine Nachricht von der Oberfläche. Was nicht stimmt, wird mit einer Fehlernachricht beantwortet und nie ausgeführt.</summary>
    public void VonOberflaeche(string json)
    {
        string seite = "", art = "";
        try
        {
            if (Encoding.UTF8.GetByteCount(json) > MaxNachrichtBytes) { Fehler("Nachricht zu groß", seite, art); return; }
            JsonNode? wurzel;
            try { wurzel = JsonNode.Parse(json); }
            catch (JsonException e) { Fehler("Kein gültiges JSON: " + e.Message, seite, art); return; }
            if (wurzel is not JsonObject o) { Fehler("Eine Nachricht muss ein JSON-Objekt sein", seite, art); return; }
            foreach (var k in o)
                if (k.Key is not ("seite" or "art" or "daten")) { Fehler($"Unbekanntes Feld '{k.Key}', erlaubt sind nur seite, art und daten", seite, art); return; }
            seite = TextVon(o["seite"]) ?? "";
            art = TextVon(o["art"]) ?? "";
            if (seite.Length == 0 || art.Length == 0) { Fehler("seite und art müssen Text sein und dürfen nicht leer sein", seite, art); return; }
            if (o["daten"] is not JsonObject daten) { Fehler("daten muss ein JSON-Objekt sein", seite, art); return; }
            if (!_seiten.TryGetValue(seite, out var s) || seite == FehlerSeite) { Fehler($"Seite '{seite}' gibt es nicht", seite, art); return; }
            var na = s.Auswahlen.FirstOrDefault(a => a.Art == art);
            if (na is null) { Fehler($"Seite '{seite}' nimmt keine Auswahl '{art}' an", seite, art); return; }
            var problem = Pruefe(na, daten);
            if (problem is not null) { Fehler(problem, seite, art); return; }
            s.BeiAuswahl(art, daten, this);
        }
        catch (Exception e) when (e is not OutOfMemoryException)
        {
            Fehler("Im Kern ist etwas schiefgegangen: " + e.Message + " " + e.GetType().Name + (e.StackTrace is { } st ? " " + string.Join(" < ", st.Split('\n').Take(4).Select(z => z.Trim())) : ""), seite, art);
            // Auf der Seite steht wieder, was wirklich gilt, nicht die Wahl, die nicht ging
            if (_seiten.TryGetValue(seite, out var s) && art != "start_fragen") try { s.NachFehler(this); } catch (Exception x) when (x is not OutOfMemoryException) { }
        }
    }

    private static string? TextVon(JsonNode? n) => n is JsonValue v && v.GetValueKind() == JsonValueKind.String ? v.GetValue<string>() : null;

    /// <summary>Was der Spieler liest, wenn innen etwas schiefgeht. Der Grund steht nur im Protokoll (FIX-13, Fund 73).</summary>
    internal Func<string>? Satz { get; set; }
    private void Fehler(string grund, string seite, string art)
    {
        var daten = new JsonObject { ["grund"] = grund, ["seite"] = seite, ["art"] = art, ["text"] = Satz?.Invoke() ?? "" };
        AnOberflaeche?.Invoke(Nachricht(FehlerSeite, "fehler", daten));
    }

    // ---- Prüfung --------------------------------------------------------------------------------------------------------

    /// <summary>Null, wenn die Daten genau die Angaben der Nachrichtenart haben (keine fehlt, keine ist übrig, alle von der richtigen Art).</summary>
    public static string? Pruefe(NachrichtenArt na, JsonObject daten)
    {
        foreach (var a in na.Angaben)
        {
            if (!daten.TryGetPropertyValue(a.Name, out var wert) || wert is null) return $"Angabe '{a.Name}' fehlt";
            if (!PasstZu(a.Typ, wert)) return $"Angabe '{a.Name}' muss {a.Typ} sein";
        }
        foreach (var k in daten)
            if (!na.Angaben.Any(a => a.Name == k.Key)) return $"Angabe '{k.Key}' ist nicht vorgesehen";
        return null;
    }

    private static bool PasstZu(Typ typ, JsonNode wert) => typ switch
    {
        Typ.Text => wert.GetValueKind() == JsonValueKind.String,
        Typ.Zahl => wert.GetValueKind() == JsonValueKind.Number,
        Typ.Wahrheit => wert.GetValueKind() is JsonValueKind.True or JsonValueKind.False,
        Typ.Liste => wert is JsonArray,
        Typ.Objekt => wert is JsonObject,
        _ => false,
    };

    // ---- Beschreibung für spiel/BRUECKE.md ------------------------------------------------------------------------------------

    /// <summary>Die Listen aller Seiten als Markdown, wie sie in spiel/BRUECKE.md stehen müssen (ein Test vergleicht beides).</summary>
    public string Beschreibung()
    {
        var sb = new StringBuilder();
        foreach (var s in _seiten.Values.OrderBy(x => x.Name == FehlerSeite ? 1 : 0).ThenBy(x => x.Name, StringComparer.Ordinal))
        {
            sb.AppendLine($"### Seite `{s.Name}`");
            sb.AppendLine();
            sb.AppendLine("Der Kern liefert");
            sb.AppendLine();
            Tabelle(sb, s.Liefert);
            if (s.Auswahlen.Count > 0)
            {
                sb.AppendLine("Die Seite schickt als Auswahl");
                sb.AppendLine();
                Tabelle(sb, s.Auswahlen);
            }
        }
        return sb.ToString();
    }

    private static void Tabelle(StringBuilder sb, IReadOnlyList<NachrichtenArt> arten)
    {
        sb.AppendLine("| Art | Was es ist | Angaben |");
        sb.AppendLine("|---|---|---|");
        foreach (var a in arten)
        {
            string angaben = a.Angaben.Count == 0 ? "keine" : string.Join(", ", a.Angaben.Select(x => $"`{x.Name}` ({x.Typ.ToString().ToLowerInvariant()}, {x.Text})"));
            sb.AppendLine($"| `{a.Art}` | {a.Text} | {angaben} |");
        }
        sb.AppendLine();
    }

    private sealed class FehlerSeiteImpl : Seite
    {
        public override string Name => FehlerSeite;
        public override IReadOnlyList<NachrichtenArt> Liefert { get; } = new[]
        {
            new NachrichtenArt("fehler", "Eine Nachricht der Oberfläche war falsch und wurde nicht ausgeführt",
                new Angabe("grund", Typ.Text, "was nicht stimmt"), new Angabe("seite", Typ.Text, "Seite der Nachricht, kann leer sein"), new Angabe("art", Typ.Text, "Art der Nachricht, kann leer sein"), new Angabe("text", Typ.Text, "fertiger Satz für den Spieler")),
        };
        public override IReadOnlyList<NachrichtenArt> Auswahlen { get; } = Array.Empty<NachrichtenArt>();
        public override void BeiAuswahl(string art, JsonObject daten, Bruecke bruecke) { }
    }
}
