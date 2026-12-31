using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere.Fix11;
using static MountainMaster.Tests.Karriere.Expeditionen.Expeditionsprobe;

namespace MountainMaster.Tests.Karriere.Expeditionen;

/// <summary>Vereine, Staaten, Firmen und große Leiter in einer ganzen Welt (WM4.3).</summary>
public static class VereineTests
{
    [Pruefung]
    public static void Fuenf_Jahre_Vereine_und_Staaten()
    {
        var k = Weltprobe.Neu(1000, 5); k.Kern.Texte.WaehleSprache("de"); var vom = new Dictionary<int, string>(); var ende = new SortedDictionary<string, int>(StringComparer.Ordinal); int wechsel = 0, blieben = 0, jung = 0, frei = 0, oben = 0, hoch = 0;
        k.Verteiler.Hoere<NeuerVereinsleiter>("pruefung", _ => wechsel++); k.Verteiler.Hoere<ImWestenGeblieben>("pruefung", m => blieben++); k.Verteiler.Hoere<FahrtBeginnt>("pruefung", m => vom[m.Fahrt.Nr] = k.Expeditionen.GeberVon(m.Fahrt.Nr) is { Length: > 0 } g ? g : k.Expeditionen.Organisator(m.Fahrt.Nr) > 0 ? "frei" : "");
        k.Verteiler.Hoere<VomBergZurueck>("pruefung", m => { if (vom.GetValueOrDefault(m.Fahrt.Nr) is not { Length: > 0 } g) return; ende[g] = ende.GetValueOrDefault(g) + 1; if (g == "frei") frei++; if (g == "verein_22" || g == "verein_08") jung++; if (m.Ergebnis.Oben.Count > 0) oben++; if (k.Regeln.Berge[m.Fahrt.Ziel].Hoehe >= 7000) hoch++; }); Weltprobe.Laufe(k, new DateOnly(1968, 1, 31));
        Console.WriteLine($"  fünf Jahre: {ende.Values.Sum()} Fahrten von {ende.Count} Vereinen und Staaten, {hoch} ab 7.000 m, {oben} mit Gipfel, {jung} für den Nachwuchs, {frei} von freien Leitern, {wechsel} neue Leiter, {blieben} blieben im Westen"); Ist.Wahr(ende.Count > 25, "fast alle Vereine sind unterwegs"); Ist.Wahr(jung >= 3, "der Nachwuchs fährt jedes Jahr"); Ist.Wahr(hoch >= 5, "auch an die hohen Berge"); Ist.Wahr(k.Expeditionen.Vereine.All(v => v.Organisator > 0 && k.Bestand.Lebt(v.Organisator)), "jeder Verein hat einen lebenden Leiter"); Ist.Wahr(k.Expeditionen.Vereine.All(v => k.Geld.Geberkasse(v.Kennung) >= 0), "keiner macht Schulden"); Ist.Wahr(k.Expeditionen.Vereine.Any(v => v.Ansehen > 0), "mancher hat Ansehen");
        var h = Weltprobe.NachDemLaden(k); Weltprobe.Laufe(k, new DateOnly(1968, 3, 15)); Weltprobe.Laufe(h, new DateOnly(1968, 3, 15)); Ist.Gleich(Weltprobe.Stand(k), Weltprobe.Stand(h), "nach dem Laden geht es genau gleich weiter");
    }
}
