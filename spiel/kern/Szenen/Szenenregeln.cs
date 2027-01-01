using System.Text.Json;
using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Szenen;

/// <summary>Wann eine Szene kommt und wann ein Satz reicht, aus daten/szenen.json (Kapitel 4, P36, P39, P167, P325).</summary>
public sealed class Szenenregeln
{
    private readonly Dictionary<string, int> _rang = new(StringComparer.Ordinal); private readonly HashSet<string> _szene = new(StringComparer.Ordinal), _notfall, _einmal; private readonly Dictionary<string, double> _pause = new(StringComparer.Ordinal);
    private readonly double _pauseSzene, _pauseSatz;
    public int Saetze { get; } public int SaetzeVomWeg { get; } public int Wiederholung { get; } public int WiederholungMindestens { get; } public int GefahrAb { get; } public int GruendeHoechstens { get; }
    public double LeichtAb { get; } public double WiederFragenAb { get; } public double SteilOhneSeil { get; } public double GipfelNahM { get; } public double KaelteUnter { get; } public double HitzeAb { get; } public double EisHartUnter { get; }
    /// <summary>So lange steht ein wörtlicher Satz noch über der Auswahl.</summary>
    public double RedeGiltStunden { get; } public double MuedeUnter { get; } public double AlleinAb { get; } public double AbstiegLangAb { get; } public double LastAb { get; } public double MomentChance { get; }

    public Szenenregeln(JsonElement d)
    {
        foreach (string liste in new[] { "szene", "satz" }) foreach (var x in d.GetProperty(liste).EnumerateArray()) { string k = x.GetString()!; if (!k.StartsWith("notfall.", StringComparison.Ordinal)) k = Bergereignisse.Hole(k).Kennung; if (_rang.TryAdd(k, _rang.Count) && liste == "szene") _szene.Add(k); }
        HashSet<string> Menge(string n) => d.GetProperty(n).EnumerateArray().Select(x => Bergereignisse.Hole(x.GetString()!).Kennung).ToHashSet(StringComparer.Ordinal); _notfall = Menge("notfall"); _einmal = Menge("einmal"); _heiter = Menge("heiter"); _nichtInNot = Menge("nicht_in_not");
        double Z(string n) => d.GetProperty(n).GetDouble(); var p = d.GetProperty("pause_stunden"); _pauseSzene = p.GetProperty("szene").GetDouble(); _pauseSatz = p.GetProperty("satz").GetDouble(); foreach (var x in p.GetProperty("einzeln").EnumerateObject()) _pause[Bergereignisse.Hole(x.Name).Kennung] = x.Value.GetDouble();
        Saetze = (int)Z("saetze"); SaetzeVomWeg = (int)Z("saetze_vom_weg"); Wiederholung = (int)Z("wiederholung_saetze"); WiederholungMindestens = (int)Z("wiederholung_mindestens"); GefahrAb = (int)Z("gefahr_erkannt_ab_stufe"); GruendeHoechstens = (int)Z("gruende_hoechstens");
        LeichtAb = Z("leicht_ab_punkten"); WiederFragenAb = Z("wieder_fragen_ab_gefahr"); SteilOhneSeil = Z("steil_ohne_seil"); GipfelNahM = Z("gipfel_nah_m"); KaelteUnter = Z("kaelte_unter"); HitzeAb = Z("hitze_ab"); EisHartUnter = Z("eis_hart_unter");
        MuedeUnter = Z("muede_unter"); RedeGiltStunden = Z("rede_gilt_stunden"); AlleinAb = Z("allein_ab_stunden"); AbstiegLangAb = Z("abstieg_lang_ab_stunden"); LastAb = Z("last_zu_schwer_ab"); MomentChance = Z("moment_chance");
    }

    /// <summary>Kommt dafür eine eigene Szene? Sonst reicht ein Satz in der nächsten. Not am Berg ist auch dann eine, wenn sie noch nicht in der Liste steht.</summary>
    public bool IstSzene(string kennung) => _szene.Contains(kennung) || !_rang.ContainsKey(kennung) && Bergereignisse.Alle.Any(a => a.Kennung == kennung && a.Gruppe == Ereignisgruppe.Not);
    /// <summary>Not am Berg: Die Szene bekommt den roten Streifen (Konzept Oberfläche).</summary>
    public bool IstNotfall(string kennung) => _notfall.Contains(kennung);
    /// <summary>Heitere und ruhige Augenblicke. Nach einem Verlust gibt es sie auf dieser Tour nicht mehr (FIX-14, Fund 37).</summary>
    public bool Heiter(string kennung) => _heiter.Contains(kennung); private readonly HashSet<string> _heiter, _nichtInNot;
    /// <summary>Das gehört nicht neben eine Notlage.</summary>
    public bool NichtInNot(string kennung) => _nichtInNot.Contains(kennung);
    /// <summary>Höchstens einmal je Tour.</summary>
    public bool Einmal(string kennung) => _einmal.Contains(kennung);
    /// <summary>Je kleiner, desto wichtiger. Was ein anderes Paket neu dazutut und noch nicht in der Liste steht, ist am unwichtigsten.</summary>
    public int Rang(string kennung) => _rang.GetValueOrDefault(kennung, 9999);
    public bool Kennt(string kennung) => _rang.ContainsKey(kennung);
    /// <summary>So viele Stunden lang wird dasselbe nicht noch einmal erzählt.</summary>
    public double Pause(string kennung) => _pause.TryGetValue(kennung, out double p) ? p : IstSzene(kennung) ? _pauseSzene : _pauseSatz;
}
