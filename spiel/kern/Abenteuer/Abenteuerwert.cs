using System.Text.Json.Nodes;
using MountainMaster.Kern.Wert;

namespace MountainMaster.Kern.Abenteuer;

/// <summary>Was auf einem Abenteuer schon geschafft wurde: bis Ende 1962 aus daten/abenteuer.json, danach zählt nur, was in diesem Spiel passiert ist (P339).</summary>
public sealed class Abenteuerbuch
{
    /// <param name="BesteTage">Die schnellste Zeit, null wenn keine bekannt ist.</param>
    public sealed record Stand(int Begangen, int Allein, int Winter, double? BesteTage);
    private readonly Abenteuerregeln _r; private readonly SortedDictionary<string, Stand> _neu = new(StringComparer.Ordinal);
    public Abenteuerbuch(Abenteuerregeln r) { _r = r; }
    public Stand Von(string ziel) => _neu.TryGetValue(ziel, out var s) ? s : _r.Angabe(ziel) is var a ? new(a.Begangen, a.Allein, a.Winter, a.BesteTage) : throw new InvalidOperationException();
    public void Trage(string ziel, bool allein, bool winter, double tage) { var s = Von(ziel); _neu[ziel] = new(s.Begangen + 1, s.Allein + (allein ? 1 : 0), s.Winter + (winter ? 1 : 0), Math.Min(tage, s.BesteTage ?? double.MaxValue)); }
    public JsonObject Speichern() => new(_neu.Select(x => KeyValuePair.Create(x.Key, (JsonNode?)new JsonArray(x.Value.Begangen, x.Value.Allein, x.Value.Winter, x.Value.BesteTage))));
    public static Abenteuerbuch Laden(JsonObject? o, Abenteuerregeln r) { var b = new Abenteuerbuch(r); if (o is not null) foreach (var (k, x) in o) if (r.Gibt(k)) b._neu[k] = new(x![0]!.GetValue<int>(), x[1]!.GetValue<int>(), x[2]!.GetValue<int>(), x[3]?.GetValue<double>()); return b; }
}

/// <summary>Der Wert eines Abenteuers (P344): fester Bergwert mal feste Stufe mal Rekorde. Gerechnet wird mit <see cref="Leistung"/>, wie bei jeder Tour.</summary>
public static class Abenteuerwert
{
    /// <summary>Bergwert 100 zählt für den Ruhm 100 und fürs Ansehen 70, wie bei den Bergen (P127).</summary>
    public static Bergangabe Angabe(Abenteuerkarte k, Abenteuerangabe a, Wertregeln r) => new(k.Ziel, k.Name, k.Hoehe(k.LaengeKm), a.Berg, r.Szene(a.Berg), false, false, a.Begangen >= 50, k.Breite);

    /// <param name="tage">So viele Tage haben sie gebraucht.</param>
    public static Leistung Rechne(Abenteuerkarte k, Abenteuerangabe a, Abenteuerbuch.Stand vorher, Wertregeln r, bool allein, bool winter, double tage)
    {
        static Rekordstufe S(int n) => n <= 0 ? Rekordstufe.Erster : n == 1 ? Rekordstufe.Wiederholung : Rekordstufe.Danach; var l = new List<Rekord>(); void Dazu(Rekordart art, Rekordstufe s, double mal) { if (mal != 1) l.Add(new(art, s, mal)); }
        var erst = S(vorher.Begangen); Dazu(Rekordart.Berg, erst, r.Berg[(int)erst]); if (winter) { var s = S(vorher.Winter); Dazu(Rekordart.Winter, s, r.WinterMal[(int)s]); } if (allein) { var s = S(vorher.Allein); Dazu(Rekordart.RangBerg, s, r.RangBerg[(int)s]); }
        if (vorher.BesteTage is { } alt && tage <= alt * r.ZeitHoechstens) Dazu(Rekordart.Zeit, Rekordstufe.Erster, r.Zeit);
        return new(new[] { new Gipfelleistung(Angabe(k, a, r), -1, k.Ziel, false, true, new Stufenrechnung(a.Stufe, 0, 0, 0, 0, 0, 0), l) }, allein ? 5 : 4, 1, 1, null, Array.Empty<Preis>(), tage * 24);
    }

    /// <summary>Was das Abenteuer jedem bringt, der am Ziel ist. Unter Freunden bekommt jeder den ganzen Wert (P189). ANNAHME: Winter zählt, wenn Anfang und Ende im Winter liegen, allein, wer allein losging.</summary>
    public static IReadOnlyList<Personenwert> Alle(Abenteuer t, Abenteuerbuch buch, Wertregeln r)
    {
        var aus = new List<Personenwert>(); if (t.AmZiel.Count == 0) return aus; var vorher = buch.Von(t.Karte.Ziel);
        foreach (var (wer, tag) in t.AmZiel) { bool allein = t.Losgegangen == 1, winter = r.IstWinter(t.Beginn, t.Karte.Breite) && r.IstWinter(tag, t.Karte.Breite); var l = Rechne(t.Karte, t.Angabe, vorher, r, allein, winter, tag.DayNumber - t.Beginn.DayNumber + 1); bool chef = t.Gruppen.Any(g => g.Leiter == wer); aus.Add(new(wer, chef ? Rolle.LeiterUndChef : Rolle.OhneChefOben, 1, new[] { l }, l.Wert(r), l.RuhmPunkte(r))); } return aus;
    }
    public static void Trage(Abenteuer t, Abenteuerbuch buch, Wertregeln r) { if (t.AmZiel.Count == 0) return; var tag = t.AmZiel.Values.Min(); buch.Trage(t.Karte.Ziel, t.Losgegangen == 1, r.IstWinter(t.Beginn, t.Karte.Breite) && r.IstWinter(tag, t.Karte.Breite), tag.DayNumber - t.Beginn.DayNumber + 1); }
}
