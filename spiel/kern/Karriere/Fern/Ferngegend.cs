using System.Text.Json.Nodes;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Fern;

/// <summary>Eine Karte, auf der in dieser Welt ferne Touren laufen: ihr Zustand und, solange man ihn braucht, der Rechenkern auf ihrem Blatt.</summary>
internal sealed class Ferngegend
{
    public string Karte { get; } public Bergzustand Zustand { get; }
    private Etappenblatt? _blatt; private Spielkern? _kern; private int _jahr; public long Zuletzt { get; set; }

    public Ferngegend(string karte, Bergzustand z) => (Karte, Zustand) = (karte, z);

    /// <summary>Das Blatt mit allen Routen, die in dieser Welt dazukamen, die möglichen Linien als Routen dahinter.</summary>
    public Etappenblatt Blatt(Blattregal regal) => _blatt ??= Baue(regal).ZumRechnen(id => Zustand.Begangen.TryGetValue(id, out var b) ? (b.Tag.Year, b.Name, b.Wer) : null);
    /// <summary>Das Blatt der Karte mit den Stücken, die in dieser Welt dazukamen.</summary>
    public Etappenblatt Grundblatt(Blattregal regal) => Baue(regal);
    private Etappenblatt Baue(Blattregal regal)
    {
        var b = regal.Hole(Karte);
        // Hat die Karte inzwischen andere Felder, passt das Stück nicht mehr. Die Route steht weiter in der Chronik, nur klettern kann sie fern niemand. ANNAHME
        foreach (byte[] s in Zustand.Stuecke) try { b = b.Vereint(Blattdatei.Lies(s)); } catch (InvalidDataException) { } return b;
    }
    /// <summary>Der Rechenkern für dieses Jahr. In einem neuen Jahr kennt die Szene die Routen des alten (P168).</summary>
    /// <param name="ziel">Der Berg, zu dem es geht. Liegt er in einer anderen Wetterzone als der vorige, wird der Kern neu gebaut (FIX-13, Fund 109).</param>
    public Spielkern Kern(Karrierewelt k, Blattregal regal, string? ziel = null)
    {
        int jahr = Math.Clamp(k.Heute.Year, Startregeln.ErstesJahr, 2020); bool anders = _kern is { Welt: { } da } && ziel is not null && da.Zone != WeltAmBerg.ZoneFuer(da.Wetter, da.Gelaende, ziel); if (_kern is not null && _jahr == jahr && !anders) return _kern; Sichere(); if (_jahr != jahr) _blatt = null; _kern = null; var b = Blatt(regal); _kern = Neu(k.Kern, b, jahr, k.Saat, ziel); _jahr = jahr; return _kern;
    }
    /// <summary>Ein eigener Kern mit demselben Zustand, für eine Expedition, die nebenher gerechnet wird.</summary>
    public Spielkern Eigener(Karrierewelt k, Blattregal regal, string? ziel = null) { Sichere(); var b = Blatt(regal); return Neu(k.Kern, b, Math.Clamp(k.Heute.Year, Startregeln.ErstesJahr, 2020), k.Saat, ziel); }

    private Spielkern Neu(Spielkern haupt, Etappenblatt b, int jahr, long saat, string? ziel)
    {
        var k = haupt.FuerBlatt(b, jahr, saat, ziel); k.Welt!.InDerKarriere = true; Setze(k, b, Zustand.Haken, Zustand.Seile, Zustand.Spur); k.Vorausschau.Staende.UnionWith(Zustand.Staende.Select(b.ImBlatt).Where(f => f >= 0)); return k;
    }
    internal static void Setze(Spielkern k, Etappenblatt b, JsonObject? haken, JsonObject? seile, IEnumerable<(int Feld, int Minute)> spur)
    {
        if (Bergzustand.HakenUm(haken, b.ImBlatt) is { } h) { foreach (var (id, _) in h["linien"]!.AsObject().ToArray()) if (k.Gelaende!.Route(id) is null && h["neu"]?[id] is null) h["linien"]!.AsObject().Remove(id); k.Unterwegs.Rechnung.Stecken!.Laden(h); }
        if (Bergzustand.SeileUm(seile, b.ImBlatt) is { } s) k.Unterwegs.Fixseile.Laden(s); k.Welt!.Spuren.Setze(spur.Select(x => (b.ImBlatt(x.Feld), x.Minute)).Where(x => x.Item1 >= 0));
    }

    /// <summary>Schreibt zurück, was am Berg geblieben ist. Vor dem Speichern, vor einem neuen Jahr und bevor der Kern weggelegt wird.</summary>
    public void Sichere()
    {
        if (_kern is not { } k || _blatt is not { } b) return; int Um(int f) => b.AufKarte[f]; var st = k.Unterwegs.Rechnung.Stecken!; st.VergissEigene(); var h = st.Speichern(); Zustand.Haken = h["linien"]!.AsObject().Count == 0 ? null : Bergzustand.HakenUm(h, Um);
        Zustand.Seile = k.Unterwegs.Fixseile.Anzahl == 0 ? null : Bergzustand.SeileUm(k.Unterwegs.Fixseile.Speichern(), Um); Zustand.Spur = k.Welt!.Spuren.Abzug().Select(s => (Um(s.Feld), s.Minute)).ToArray(); Zustand.Staende = k.Vorausschau.Staende.Select(Um).Order().ToArray();
    }
    /// <summary>Lawinen und Eis reißen Fixseile weg, Steine einzelne Stücke, mit denselben festen Würfen wie auf der Karte des Spielers (FIX-9). Die Lager holt dieselbe Rechnung nach, sobald jemand die Karte betritt, bis dahin sieht sie niemand.</summary>
    /// <remarks>Es wird immer hier nachgeholt und gemerkt, bevor jemand einen eigenen Kern für die Gegend bekommt. So wird kein Tag zweimal gerechnet (Anfrage 68).</remarks>
    public void HoleSeileNach(Karrierewelt w, Blattregal regal)
    {
        int heute = w.Heute.DayNumber; if (Zustand.SeileBis >= heute || !Offen && Zustand.Seile is null) return; var k = Kern(w, regal); var seile = k.Unterwegs.Fixseile;
        if (seile.Anzahl > 0) { var frueh = w.Heute.AddDays(-365); var von = Zustand.SeileBis > frueh.DayNumber ? DateOnly.FromDayNumber(Zustand.SeileBis) : frueh; k.HoleBergNach(von, w.Heute, von); }
        // Ohne Seile gibt es nichts zu merken. Der Tag stünde auch nicht im Spielstand, und nach dem Laden wäre etwas anders
        Zustand.SeileBis = seile.Anzahl > 0 ? heute : 0;
    }
    /// <summary>Alte Spuren sind verweht und zugeschneit. Einmal am Tag, bevor dort jemand losgeht.</summary>
    public static void RaeumeAuf(Spielkern k, DateOnly tag) { if (k.Welt!.Spuren.Anzahl > 0) k.Welt.Spuren.RaeumeAuf(tag, 0); }

    /// <summary>Der Zustand hat sich von außen geändert, etwa durch die Karte des Spielers. Der Kern wird beim nächsten Mal neu gebaut.</summary>
    public void Neu() { _blatt = null; _kern = null; }
    /// <summary>Den Kern weglegen, um Speicher zu sparen.</summary>
    public void Schliesse() { Sichere(); Neu(); }
    public bool Offen => _kern is not null;
    /// <summary>So viele Felder hält diese Gegend gerade im Speicher, mit Rechenkern rund ein halbes Kilobyte je Feld, ohne ein Fünftel davon.</summary>
    public int Felder => _blatt is null ? 0 : _kern is null ? _blatt.N / 5 : _blatt.N;

    /// <summary>Die Routen je Ziel, einmal zusammengestellt. Beim Planen fragt jeder danach, deshalb muss das Blatt dafür nicht jedes Mal aufgeschlagen werden.</summary>
    public Dictionary<string, Fernroute[]> Liste { get; } = new(StringComparer.Ordinal);
}
