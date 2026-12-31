using System.Text.Json.Nodes;
using MountainMaster.Kern.Leiten;
using Bergereignis = MountainMaster.Kern.Entscheiden.Bergereignis;

namespace MountainMaster.Kern.Szenen;

/// <summary>
/// Wer an einem Tag der Expedition bei etwas dabei war (FIX-5c). Die Expedition nennt bei vielem die Beteiligten, dann zählen nur sie. Sonst zählt, wer zu dieser Uhrzeit in dem Lager war:
/// früh, wo er aufgewacht ist, am Abend und in der Nacht, wo er schläft, dazwischen nur, wohin er heute kam oder wo er den Tag über blieb. Die Nacht eines Tages ist die danach. Dazu kommt, was am neuen Morgen schon gemeldet ist.
/// </summary>
internal sealed class Miterlebt
{
    private const double Frueh = 6, Los = 10, Zurueck = 16;
    private static readonly HashSet<Tagwerk> Unterwegs = new() { Tagwerk.WegVorbereiten, Tagwerk.LastenTragen, Tagwerk.Runde, Tagwerk.ZumLager, Tagwerk.Gipfelgang, Tagwerk.Hinunter, Tagwerk.SeilePruefen, Tagwerk.Suchen, Tagwerk.Abbauen, Tagwerk.AufEigeneFaust, Tagwerk.KleineTour, Tagwerk.Besuchen, Tagwerk.Erkunden };
    // Was dem passiert, der gerade geht, sehen nur die, die mit ihm gehen
    private static readonly HashSet<string> Unfall = new(StringComparer.Ordinal) { "berg.tot", "berg.verletzt_schwer", "berg.erschoepft" };
    // Das entscheidet die Gipfelgruppe am Berg, gemeldet wird es am obersten Lager
    private static readonly HashSet<string> Gipfelgruppe = new(StringComparer.Ordinal) { "berg.umkehrzeit", "berg.umkehrzeit_gebrochen", "berg.freie_hand", "berg.leiter_sagt_ja", "berg.leiter_sagt_nein" };
    /// <summary>Das sagt der Leiter allen, wer Funk hat, hört es auch.</summary>
    private static readonly HashSet<string> Ansage = new(StringComparer.Ordinal) { "berg.abbruch", "berg.plan_geaendert" };

    private readonly Expedition _x; private readonly IReadOnlyList<Bergereignis> _tag; private readonly IReadOnlyDictionary<int, int> _morgens; private readonly Dictionary<int, HashSet<int>> _war = new();

    /// <param name="ereignisse">Alles, was seit dem letzten Mal gemeldet wurde.</param>
    /// <param name="morgens">In welchem Lager jeder aufgewacht ist.</param>
    public Miterlebt(Expedition x, IReadOnlyList<Bergereignis> ereignisse, IReadOnlyDictionary<int, int> morgens)
    {
        (_x, _tag, _morgens) = (x, ereignisse, morgens);
        foreach (var e in ereignisse) if (e.Dazu is { Count: > 0 } d && Lager(e) is { } l) foreach (int p in d) { if (!_war.TryGetValue(p, out var h)) _war[p] = h = new(); h.Add(l); }
    }

    public int? Lager(Bergereignis e) { int i = _x.Lager.FindIndex(l => l.Feld == e.Feld); return i < 0 ? null : i; }
    private int Morgens(Expeditionsteilnehmer p) => _morgens.TryGetValue(p.Nummer, out int m) ? m : p.Wo;
    private bool Bleibt(Expeditionsteilnehmer p) => !Unterwegs.Contains(p.Heute) && Morgens(p) == p.Wo;

    public bool War(int nummer, Bergereignis e)
    {
        if (e.Beteiligte.Contains(nummer) || e.Dazu?.Contains(nummer) == true || e.Bemerkt?.Contains(nummer) == true) return true;
        if (e.Dazu is { Count: > 0 } || e.Bemerkt is { Count: > 0 } || _x.Leute.FirstOrDefault(l => l.Nummer == nummer) is not { Heim: false, Vermisst: null, Erkundet: null, KommtAm: null } p) return false;
        if (Ansage.Contains(e.Kennung) && HoertFunk(p)) return true; if (Lager(e) is not { } wo) return false;
        if (Gipfelgruppe.Contains(e.Kennung)) return _tag.Any(o => o.Tag == e.Tag && o.Dazu is { } d && o.Kennung is "berg.umkehrzeit_ausgemacht" or "berg.gipfel" or "berg.umkehr" && d.Contains(nummer) && (e.Beteiligte.Count == 0 || d.Contains(e.Beteiligte[0]) || _tag.All(y => y.Dazu?.Contains(e.Beteiligte[0]) != true)));
        // Am neuen Morgen sind alle noch da, wo sie aufgewacht sind
        if (e.Tag >= _x.Heute && e.Kennung != "berg.lager_weg") return p.Wo == wo;
        // Das Lager ging in der Nacht verloren, und wer darin schlief, steht jetzt schon eins tiefer
        if (e.Kennung == "berg.lager_weg") return p.Wo == wo || p.Wo == wo - 1 && (Morgens(p) == wo && Bliebe(p) || _war.TryGetValue(nummer, out var h0) && h0.Contains(wo) && p.Heute is Tagwerk.ZumLager or Tagwerk.Runde or Tagwerk.Gipfelgang);
        if (Unfall.Contains(e.Kennung) && _x.Leute.FirstOrDefault(l => l.Nummer == e.Beteiligte[0]) is { } o && Unterwegs.Contains(o.Heute)) return p.Heute == o.Heute && Morgens(p) == Morgens(o) && p.Trupp == o.Trupp;
        if (e.Uhr < Frueh) return p.Wo == wo; if (e.Uhr < Los) return Morgens(p) == wo; if (e.Uhr >= Zurueck) return p.Wo == wo;
        return Bleibt(p) ? p.Wo == wo : _war.TryGetValue(nummer, out var h) && h.Contains(wo);
    }
    private static bool Bliebe(Expeditionsteilnehmer p) => !Unterwegs.Contains(p.Heute);

    /// <summary>Kam heute ein Funkspruch zwischen seinem Lager und unten durch?</summary>
    public bool HoertFunk(Expeditionsteilnehmer p) => _x.Funk && (p.Wo == 0 || _x.Lager[Math.Min(p.Wo, _x.Lager.Count - 1)].Gemeldet.Tag >= Tagnummer(Gestern));
    /// <summary>Der Tag, der eben gerechnet wurde. Die Expedition steht schon am Morgen danach.</summary>
    public DateOnly Gestern => _x.Heute.AddDays(-1);
    /// <summary>So zählt die Expedition ihre Tage.</summary>
    public int Tagnummer(DateOnly tag) => tag.DayNumber - _x.Beginn.DayNumber;
}

/// <summary>
/// Etwas, das andere erlebt haben und das der Kletterer des Spielers erst erfährt, wenn es ihn erreicht: über Funk, weil es ihm jemand erzählt, der dabei war, oder weil er es durch das Fernglas sieht. Erzählt wird es mit eigenen Sätzen in der dritten Person.
/// </summary>
/// <param name="Wer">Um wen es geht.</param>
/// <param name="Zeugen">Wer dabei war und es erzählen kann.</param>
internal sealed record Nachricht(string Kennung, DateOnly Tag, double Uhr, int Lager, int[] Wer, int? Ort, int[] Zeugen)
{
    /// <summary>Was so wichtig ist, dass es auch Tage später noch jemand erzählt. Alles andere ist am nächsten Tag keine Nachricht mehr.</summary>
    private static readonly HashSet<string> Wartet = new(StringComparer.Ordinal) { "berg.gipfel", "berg.tot", "berg.verletzt_schwer", "berg.vermisst", "berg.gefunden_lebend", "berg.gefunden_tot", "berg.lager_weg" };
    private static readonly HashSet<string> Kurz = new(StringComparer.Ordinal) { "berg.umkehr", "berg.lager_steht" };
    public bool Bleibt => Wartet.Contains(Kennung);

    public static Nachricht? Aus(Bergereignis e, int lager, IEnumerable<int> zeugen)
    {
        if (!Wartet.Contains(e.Kennung) && !Kurz.Contains(e.Kennung)) return null; int? ort = null; for (int i = 0; i < e.Art.Werte.Count; i++) if (e.Art.Werte[i] == "ort") ort = Convert.ToInt32(e.Werte[i], System.Globalization.CultureInfo.InvariantCulture);
        // Bei Fund und Suche nennt das Ereignis zuerst den, der sucht
        int[] wer = e.Beteiligte.Count > 0 ? new[] { e.Beteiligte[^1] } : e.Dazu?.ToArray() ?? Array.Empty<int>(); return new(e.Kennung, e.Tag, e.Kennung == "berg.gipfel" ? Convert.ToDouble(e.Werte[1], System.Globalization.CultureInfo.InvariantCulture) : e.Uhr, lager, wer, ort, zeugen.Where(z => e.Beteiligte.Count == 0 || z != wer[0]).ToArray());
    }

    internal JsonArray Speichern() => new(Kennung, Tag.DayNumber, Uhr, Lager, new JsonArray(Wer.Select(x => (JsonNode?)x).ToArray()), Ort, new JsonArray(Zeugen.Select(x => (JsonNode?)x).ToArray()));
    internal static Nachricht Laden(JsonNode n) { static int[] L(JsonNode? x) => x!.AsArray().Select(y => y!.GetValue<int>()).ToArray(); return new(n[0]!.GetValue<string>(), DateOnly.FromDayNumber(n[1]!.GetValue<int>()), n[2]!.GetValue<double>(), n[3]!.GetValue<int>(), L(n[4]), n[5]?.GetValue<int>(), L(n[6])); }
}
