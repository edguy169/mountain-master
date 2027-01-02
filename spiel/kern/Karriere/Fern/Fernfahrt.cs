using System.Text.Json.Nodes;
using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Karriere.Fern;

internal enum Fernart : byte { Tot, Verschollen, Verletzt }
/// <summary>Etwas, das an diesem Tag geschehen ist und das die Welt dann erfährt.</summary>
/// <param name="Zahl">Bei Toten die Ursache, bei Verletzten die Art mal zehn plus die Stufe.</param>
/// <param name="Tage">So lange fällt ein Verletzter aus.</param>
internal sealed record Fernereignis(DateOnly Tag, int Wer, Fernart Art, int Zahl, int Tage = 0);

/// <summary>Was bei einer fernen Fahrt herauskam. Es steht fest, sobald sie am Berg ankommen, und wird Tag für Tag bekannt.</summary>
internal sealed class Fernausgang
{
    public List<Fernereignis> Ereignisse { get; } = new();
    public int[] Oben = Array.Empty<int>(); public DateOnly? Gipfeltag;
    /// <summary>An diesem Tag sind alle wieder unten oder tot.</summary>
    public DateOnly Ende; public bool Flaschen; public int Versuche; /// <summary>Wer ohne ging, obwohl das Team Flaschen hatte.</summary>
    public int[] Ohne = Array.Empty<int>();
    /// <summary>Warum eine Expedition beim letzten Versuch umgekehrt ist.</summary>
    public Leiten.Umkehrgrund Grund;
    /// <summary>Die Route wurde bis zu ihrem Ende geklettert, bei einer kurzen in der Wand zählt ihr letzter Stand.</summary>
    public bool Geschafft; public int[] Durch = Array.Empty<int>(); public double Stunden, Hoechster; public int Hochtraegertote;
    public List<(int Wer, Lernstoff[] Was)> Gelernt { get; } = new();
    /// <summary>Wie sich Vertrauen und Sympathie geändert haben, je in eine Richtung.</summary>
    public List<(int Wer, int Zu, double Vertrauen, double Sympathie)> Folgen { get; } = new();
    /// <summary>Wer an einem klaren Tag oben unterwegs war und die Wände ringsum gesehen hat (P222).</summary>
    public int[] SahAlles = Array.Empty<int>();
    /// <summary>Haken und Seile einer Expedition, mit Feldnummern der Karte. Andere Touren lassen sie gleich am Berg.</summary>
    /// <summary>Was die Rettung gekostet hat und für wen sie kam (P151).</summary>
    public List<(int Kosten, int[] Fuer)> Rettung { get; } = new();
    public JsonObject? Haken, Seile; public JsonArray? Lager;
    /// <summary>Was eine große Expedition an welchem Tag stehen hatte, damit ein Team auf ihrer Genehmigung es mitbenutzen kann (P235). Nur die Tage, an denen sich etwas geändert hat.</summary>
    public List<(DateOnly Tag, Leiten.Nebenan Was)> Stand { get; } = new();
    /// <summary>Wie es mit der Abmachung des eigenen Teams ausging: 1 gehalten, 2 gebrochen, 0 keines von beidem.</summary>
    public int Wort;
    /// <summary>So viele Kamele haben ein Abenteuer überlebt.</summary>
    public int Kamele;
    /// <summary>So viele Tagesrationen haben sie auf einem Abenteuer mehr gekauft als geplant, mit Minus weniger.</summary>
    public double EssenMehr;
    /// <summary>Auf der Tour hatten sie ein Zelt dabei (EICHEN-P).</summary>
    public bool Zelt;
    private static JsonArray Zeile((DateOnly Tag, Leiten.Nebenan Was) x) => Z(new[] { x.Tag.DayNumber, x.Was.Vorbei ? 1 : 0, x.Was.Versucht ? 1 : 0, (int)Math.Ceiling(Math.Min(999, x.Was.Rest)) }.Concat(x.Was.Lager.SelectMany(l => new[] { l.Feld, (l.Steht ? 1 : 0) + (l.WegFertig ? 2 : 0), l.Plaetze })));
    private static (DateOnly, Leiten.Nebenan) Zeile(int[] z) => (DateOnly.FromDayNumber(z[0]), new(z.Skip(4).Chunk(3).Select(l => new Leiten.Nebenlager(l[0], (l[1] & 1) != 0, (l[1] & 2) != 0, l[2])).ToArray(), z[1] != 0, z[2] != 0, z[3]));
    /// <summary>Was an diesem Tag stand, null wenn die Expedition keine Lager hatte. Vor ihrem ersten Tag steht noch nichts.</summary>
    public Leiten.Nebenan? StandAm(DateOnly tag) { if (Stand.Count == 0) return null; int i = Stand.FindLastIndex(x => x.Tag <= tag); return i >= 0 ? Stand[i].Was : Stand[0].Was with { Lager = Stand[0].Was.Lager.Select(l => l with { Steht = false, WegFertig = false, Plaetze = 0 }).ToArray(), Vorbei = false, Versucht = false }; }
    /// <summary>Wie geklettert wurde, nichts ohne Gipfel, und was zwischen ihnen geschah (Anfragen 57 und 67).</summary>
    public Tourstil? Stil; public List<Notfall.Berganlass> Anlaesse { get; } = new(); /// <summary>Lawinen, die jemanden erfasst haben (LAWINEN L5 Punkt 8).</summary>
    public List<Leiten.Tourlawine> Lawinen { get; } = new();

    private static JsonArray Z(IEnumerable<int> x) => Bergzustand.Zahlen(x);
    private static int[] Z(JsonNode? a) => a!.AsArray().Select(x => x!.GetValue<int>()).ToArray();
    public JsonObject Speichern()
    {
        var o = new JsonObject { ["ende"] = Ende.DayNumber, ["werte"] = new JsonArray(Gipfeltag?.DayNumber ?? 0, Flaschen ? 1 : 0, Versuche, Geschafft ? 1 : 0, Hochtraegertote), ["zeit"] = new JsonArray(Stunden, Hoechster), ["oben"] = Z(Oben), ["durch"] = Z(Durch) };
        if (Ereignisse.Count > 0) o["was"] = new JsonArray(Ereignisse.Select(e => (JsonNode?)Z(new[] { e.Tag.DayNumber, e.Wer, (int)e.Art, e.Zahl, e.Tage })).ToArray()); if (SahAlles.Length > 0) o["sah"] = Z(SahAlles); if (Rettung.Count > 0) o["rettung"] = new JsonArray(Rettung.Select(x => (JsonNode?)new JsonArray(x.Kosten, Z(x.Fuer))).ToArray());
        if (Gelernt.Count > 0) o["gelernt"] = new JsonArray(Gelernt.Select(g => (JsonNode?)new JsonArray(g.Wer, new JsonArray(g.Was.Select(l => (JsonNode?)new JsonArray((int)l.Faehigkeit, l.Punkte, l.Schwere, l.Hoechstens)).ToArray()))).ToArray());
        if (Folgen.Count > 0) o["folgen"] = new JsonArray(Folgen.Select(f => (JsonNode?)new JsonArray(f.Wer, f.Zu, f.Vertrauen, f.Sympathie)).ToArray()); if (Haken is not null) o["haken"] = Haken.DeepClone(); if (Seile is not null) o["seile"] = Seile.DeepClone(); if (Lager is not null) o["lager"] = Lager.DeepClone(); if (Stil is { } st) o["stil"] = new JsonArray(st.Frei ? 1 : 0, st.OhneSeil ? 1 : 0, st.Bohrhaken, st.Verbindung, st.AndereSeite ? 1 : 0, st.Gerade ? 1 : 0, new JsonArray(st.Weitere.Select(s => (JsonNode?)s).ToArray()));
        if (Stand.Count > 0) o["stand"] = new JsonArray(Stand.Select(x => (JsonNode?)Zeile(x)).ToArray()); if (Wort != 0) o["wort"] = Wort; if (Grund != 0) o["grund"] = (int)Grund; if (Ohne.Length > 0) o["ohne"] = Z(Ohne); if (Kamele > 0) o["kamele"] = Kamele; if (Zelt) o["zelt"] = true; if (EssenMehr != 0) o["essen_mehr"] = EssenMehr;
        if (Lawinen.Count > 0) o["lawinen"] = System.Text.Json.JsonSerializer.SerializeToNode(Lawinen);
        if (Anlaesse.Count > 0) o["anlaesse"] = Z(Anlaesse.SelectMany(x => new[] { x.Wem, x.Von, (int)x.Art })); return o;
    }
    public static Fernausgang Laden(JsonObject o)
    {
        var w = Z(o["werte"]); var a = new Fernausgang { Ende = DateOnly.FromDayNumber(o["ende"]!.GetValue<int>()), Gipfeltag = w[0] == 0 ? null : DateOnly.FromDayNumber(w[0]), Flaschen = w[1] != 0, Versuche = w[2], Geschafft = w[3] != 0, Hochtraegertote = w[4], Stunden = o["zeit"]![0]!.GetValue<double>(), Hoechster = o["zeit"]![1]!.GetValue<double>(), Oben = Z(o["oben"]), Durch = Z(o["durch"]), Haken = o["haken"]?.DeepClone().AsObject(), Seile = o["seile"]?.DeepClone().AsObject(), Lager = o["lager"]?.DeepClone().AsArray() };
        foreach (var e in o["was"]?.AsArray() ?? new JsonArray()) { var z = Z(e); a.Ereignisse.Add(new(DateOnly.FromDayNumber(z[0]), z[1], (Fernart)z[2], z[3], z[4])); } if (o["sah"] is { } s) a.SahAlles = Z(s); foreach (var x in o["rettung"]?.AsArray() ?? new JsonArray()) a.Rettung.Add((x![0]!.GetValue<int>(), Z(x[1])));
        if (o["stil"] is JsonArray st) a.Stil = new Tourstil(st[0]!.GetValue<int>() == 1, st[1]!.GetValue<int>() == 1, st[2]!.GetValue<double>(), st[6]!.AsArray().Select(x => x!.GetValue<string>()).ToArray(), st[3]!.GetValue<int>(), st[4]!.GetValue<int>() == 1, st[5]!.GetValue<int>() == 1);
        if (o["ohne"] is { } oh) a.Ohne = Z(oh); a.Grund = (Leiten.Umkehrgrund)(o["grund"]?.GetValue<int>() ?? 0); a.Wort = o["wort"]?.GetValue<int>() ?? 0; a.Kamele = o["kamele"]?.GetValue<int>() ?? 0; a.Zelt = o["zelt"] is not null; a.EssenMehr = o["essen_mehr"]?.GetValue<double>() ?? 0; foreach (var x in o["stand"]?.AsArray() ?? new JsonArray()) a.Stand.Add(Zeile(Z(x)));
        if (o["lawinen"] is { } la) a.Lawinen.AddRange(System.Text.Json.JsonSerializer.Deserialize<List<Leiten.Tourlawine>>(la)!);
        if (o["anlaesse"] is { } an) foreach (var x in Z(an).Chunk(3)) a.Anlaesse.Add(new(x[0], x[1], (Notfall.Berganlassart)x[2]));
        foreach (var g in o["gelernt"]?.AsArray() ?? new JsonArray()) a.Gelernt.Add((g![0]!.GetValue<int>(), g[1]!.AsArray().Select(l => new Lernstoff((Faehigkeit)l![0]!.GetValue<int>(), l[1]!.GetValue<double>(), l[2]!.GetValue<double>(), l[3]!.GetValue<int>())).ToArray()));
        foreach (var f in o["folgen"]?.AsArray() ?? new JsonArray()) a.Folgen.Add((f![0]!.GetValue<int>(), f[1]!.GetValue<int>(), f[2]!.GetValue<double>(), f[3]!.GetValue<double>())); return a;
    }
}

/// <summary>Eine Fahrt, die weit weg am Berg ist.</summary>
internal sealed class Fernfahrt
{
    public required int Nr { get; init; } public required string Karte { get; init; } public required string Route { get; init; } public required string Ziel { get; init; } public required int Leiter { get; init; } public required int[] Leute { get; init; }
    /// <summary>Am Morgen dieses Tages sind sie am Fuß des Bergs, und bis zu jenem wollen sie wieder dort sein.</summary>
    public required DateOnly Ab { get; init; } public required DateOnly Bis { get; init; }
    public required int Rueckweg { get; init; } public required bool Expedition { get; init; }
    /// <summary>Auf einem Abenteuer lassen sie nichts einfliegen. Gebraucht wird es nur beim Losgehen.</summary>
    public bool OhneNachschub { get; init; }
    public Fernausgang? Aus; public Task<Fernausgang>? Rechnet { get; set; }
    /// <summary>Wie es ihnen ging, als sie ankamen: Verletzungen, bleibende Schäden, Alter, Form und Verfassung. Wer fehlt, ist gesund und in Form. Jeder Versuch beginnt damit (FIX-9).</summary>
    public SortedDictionary<int, JsonObject> Koerper { get; init; } = new();
    /// <summary>Wer die Route schon geklettert ist, und wie viele Tage er sie geübt hat.</summary>
    public SortedDictionary<int, double> Geuebt { get; init; } = new();
    /// <summary>Wie wichtig sie jedem ist, null, wenn es allen eine normale Tour ist.</summary>
    public Zielgewicht[]? Gewicht { get; init; }
    /// <summary>Hatte er diese Verletzung schon, und ist sie nicht schlimmer geworden?</summary>
    public bool WarSchon(int wer, Leiden l) => Koerper.TryGetValue(wer, out var o) && o["leiden"] is JsonArray a && a.Any(x => x![0]!.GetValue<string>() == l.Art.ToString() && x[1]!.GetValue<int>() >= (int)l.Stufe);
    /// <summary>An diesem Morgen ist für sie Schluss, egal wie weit sie sind: entführt, überfallen oder heimgeschickt (FIX-9). null, wenn nichts dazwischenkommt.</summary>
    public DateOnly? Schluss { get; init; }
    /// <summary>Wie sie klettern wollen (Anfrage 67).</summary>
    public Kletterstil Stil { get; init; }
    /// <summary>Wem die Fahrt gehört und wem ein Gipfelplatz versprochen ist (EICHEN-N).</summary>
    /// <summary>Was der Leiter fürs Wetter bestellt hat, null, was solche Gruppen immer nehmen.</summary>
    public Welt.Wetterquelle? Wetter { get; init; }
    public Leiten.Traegerschaft Gehoert { get; init; } public int[] Versprochen { get; init; } = Array.Empty<int>();
    /// <summary>In ihrer Gegend ist Krieg, dann holt sie niemand (REDWM 51).</summary>
    public bool Krieg { get; init; }
    /// <summary>Haben sie Flaschen dabei? Das steht fest, bevor sie losfahren.</summary>
    public bool Flaschen { get; init; }
    /// <summary>Wer trotzdem ohne geht, jeder hat das für sich entschieden (EICHEN-P).</summary>
    public int[] Ohne { get; init; } = Array.Empty<int>();
    /// <summary>Auf wessen Genehmigung sie gehen, 0 wenn auf der eigenen, was ausgemacht ist, und ob der Leiter dort darauf besteht, zuerst zu gehen (P235).</summary>
    public int Dach { get; init; } public Leiten.Mitlaufabsprache? Ausgemacht { get; init; } public bool LeiterZuerst { get; init; }
    /// <summary>Läuft bei ihnen ein eigenes Team mit? Dann wird aufgeschrieben, was wann steht.</summary>
    public bool HatTeam { get; init; }
    /// <summary>So viele Ereignisse kennt die Welt schon.</summary>
    public int Bekannt;
    /// <summary>Der Spieler ist dort, das Team klettert gerade auf der Karte.</summary>
    public bool AufKarte;
    /// <summary>Ein Abenteuer ohne Klettern hat keine Bergkarte (P46).</summary>
    public bool Abenteuer => Karte.Length == 0;
    public DateOnly Daheim => Aus!.Ende.AddDays(Rueckweg);

    public JsonObject Speichern()
    {
        if (Aus is null && Rechnet is not null) Aus = Rechnet.GetAwaiter().GetResult();
        var o = new JsonObject { ["nr"] = Nr, ["karte"] = Karte, ["route"] = Route, ["ziel"] = Ziel, ["leute"] = Bergzustand.Zahlen(Leute.Prepend(Leiter)), ["zahlen"] = Bergzustand.Zahlen(new[] { Ab.DayNumber, Bis.DayNumber, Rueckweg, Expedition ? 1 : 0, Bekannt, AufKarte ? 1 : 0 }.Concat(Schluss is { } sch ? new[] { sch.DayNumber } : Array.Empty<int>())), ["aus"] = Aus?.Speichern() };
        if (Dach > 0) o["dach"] = Bergzustand.Zahlen(new[] { Dach, LeiterZuerst ? 1 : 0 }.Concat(Ausgemacht!.Zahlen)); if (HatTeam) o["team"] = true;
        if (Gehoert != Leiten.Traegerschaft.Freunde) o["gehoert"] = (int)Gehoert; if (Flaschen) o["flaschen"] = true; if (Wetter is { } wq) o["wetter"] = (int)wq; if (Ohne.Length > 0) o["ohne"] = Bergzustand.Zahlen(Ohne); if (Krieg) o["krieg"] = true; if (Stil != default) o["kletterstil"] = (int)Stil; if (Versprochen.Length > 0) o["versprochen"] = Bergzustand.Zahlen(Versprochen);
        if (Koerper.Count > 0) o["koerper"] = new JsonObject(Koerper.Select(k => KeyValuePair.Create(k.Key.ToString(System.Globalization.CultureInfo.InvariantCulture), (JsonNode?)k.Value.DeepClone()))); if (Geuebt.Count > 0) o["geuebt"] = new JsonArray(Geuebt.Select(g => (JsonNode?)new JsonArray(g.Key, g.Value)).ToArray()); if (Gewicht is { } gw) o["gewicht"] = Bergzustand.Zahlen(gw.Select(g => (int)g)); return o;
    }
    internal static SortedDictionary<int, JsonObject> KoerperAus(JsonNode? o) { var l = new SortedDictionary<int, JsonObject>(); foreach (var (nr, k) in o?.AsObject() ?? new()) l[int.Parse(nr, System.Globalization.CultureInfo.InvariantCulture)] = k!.DeepClone().AsObject(); return l; }
    public static Fernfahrt Laden(JsonObject o)
    {
        var l = o["leute"]!.AsArray().Select(x => x!.GetValue<int>()).ToArray(); var z = o["zahlen"]!.AsArray().Select(x => x!.GetValue<int>()).ToArray();
        var d = o["dach"]?.AsArray().Select(x => x!.GetValue<int>()).ToArray();
        return new Fernfahrt { Dach = d?[0] ?? 0, LeiterZuerst = d?[1] == 1, Ausgemacht = d is null ? null : Leiten.Mitlaufabsprache.Aus(d[2..]), HatTeam = o["team"] is not null, Nr = o["nr"]!.GetValue<int>(), Karte = o["karte"]!.GetValue<string>(), Route = o["route"]!.GetValue<string>(), Ziel = o["ziel"]!.GetValue<string>(), Leiter = l[0], Leute = l[1..], Ab = DateOnly.FromDayNumber(z[0]), Bis = DateOnly.FromDayNumber(z[1]), Rueckweg = z[2], Expedition = z[3] != 0, Bekannt = z[4], AufKarte = z[5] != 0, Schluss = z.Length > 6 ? DateOnly.FromDayNumber(z[6]) : null, Aus = o["aus"] is JsonObject a ? Fernausgang.Laden(a) : null,
            Flaschen = o["flaschen"]?.GetValue<bool>() ?? false, Wetter = (Welt.Wetterquelle?)o["wetter"]?.GetValue<int>(), Ohne = o["ohne"]?.AsArray().Select(v => v!.GetValue<int>()).ToArray() ?? Array.Empty<int>(), Krieg = o["krieg"]?.GetValue<bool>() ?? false, Stil = (Kletterstil)(o["kletterstil"]?.GetValue<int>() ?? 0), Gehoert = (Leiten.Traegerschaft)(o["gehoert"]?.GetValue<int>() ?? 0), Versprochen = o["versprochen"]?.AsArray().Select(v => v!.GetValue<int>()).ToArray() ?? Array.Empty<int>(), Koerper = KoerperAus(o["koerper"]), Geuebt = new(o["geuebt"]?.AsArray().ToDictionary(g => g![0]!.GetValue<int>(), g => g![1]!.GetValue<double>()) ?? new()), Gewicht = o["gewicht"]?.AsArray().Select(g => (Zielgewicht)g!.GetValue<int>()).ToArray() };
    }
}
