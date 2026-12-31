using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;

namespace MountainMaster.Tests.Karriere.Expeditionen;

/// <summary>Die Probe aus dem Auftrag: 50 Jahre ohne Spieler, je Jahrzehnt gezählt. Dauert lange, deshalb nur mit MM_EXPZAHLEN=Saat,Jahr. Dreht nichts.</summary>
public static class Expeditionszahlen
{
    private sealed class Zeile { public int Fahrten, Leute, Traeger, MitTraeger, Flaschen, MitFlaschen, KostenN, Geld, Genehmigung, Andere, Gipfel, Tote, Beben, Stark, BebenTeams, BebenTote, AlleToten, Neue; public double Kosten; public readonly SortedDictionary<string, int> Art = new(StringComparer.Ordinal), Zahlt = new(StringComparer.Ordinal); }

    [Pruefung]
    public static void Fuenfzig_Jahre_Expeditionen()
    {
        if (Environment.GetEnvironmentVariable("MM_EXPZAHLEN") is not { } s) throw new PruefungFaelltAus("nur mit MM_EXPZAHLEN=Saat,Jahr"); var t = s.Split(','); var k = Weltprobe.Neu(1000, int.Parse(t[0])); int bis = int.Parse(t[1]); var alle = new SortedDictionary<int, Zeile>(); Zeile Z() { int j = k.Heute.Year < 1970 ? 1963 : k.Heute.Year / 10 * 10; if (!alle.TryGetValue(j, out var z)) alle[j] = z = new(); return z; }
        double Hoch(string ziel) => k.Regeln.Berge.Finde(ziel)?.Hoehe ?? 0; bool Zaehlt(Fahrt f) => f.Art == Fahrtart.Expedition && Hoch(f.Ziel) >= 6000; void Eins(SortedDictionary<string, int> d, string w) => d[w] = d.GetValueOrDefault(w) + 1; var amBerg = new HashSet<int>(); var beendet = new HashSet<int>();
        k.Verteiler.Hoere<Meldung>("pruefung", m =>
        {
            var z = Z(); switch (m)
            {
                case FahrtBeginnt { Fahrt: var f } when Zaehlt(f):
                    z.Fahrten++; z.Leute += f.Leute.Count; var p = k.Expeditionen.Von(f.Nr); Eins(z.Art, p is null ? "ohne" : p.Art.ToString()); if (p is not null) { if (p.HochtraegerZahl > 0) { z.MitTraeger++; z.Traeger += p.HochtraegerZahl; } if (p.Flaschen > 0) { z.MitFlaschen++; z.Flaschen += p.Flaschen; } z.Kosten += k.Geld.Kosten(f.Leiter, f.Ziel, f.Art, f.Leute.Count, f.Abreise, f.Rueckkehr.DayNumber - f.Abreise.DayNumber, p).Summe; z.KostenN++; }
                    Eins(z.Zahlt, k.Expeditionen.Firmenfahrt(f.Nr) ? "Firma" : k.Expeditionen.GeberVon(f.Nr) is { Length: > 0 } geber ? k.Expeditionen.Vereine.Any(v => v.Kennung == geber) ? "Verein oder Staat" : "anderer Geber" : "selbst"); break;
                case FahrtGeplatzt { Fahrt: var f } e when Zaehlt(f): if (e.Grund == Platzgrund.KeinGeld) z.Geld++; else if (e.Grund == Platzgrund.KeineGenehmigung) z.Genehmigung++; else z.Andere++; break;
                case VomBergZurueck v: if (Zaehlt(v.Fahrt) && v.Ergebnis.Oben.Count > 0) z.Gipfel++; break;
                case Gestorben g: z.AlleToten++; if (Hoch(g.Ziel) >= 6000) z.Tote++; break;
                case HochtraegerAufgestiegen: z.Neue++; break;
                case BebenInDerGegend b: z.Beben++; if (b.Stark) z.Stark++; z.BebenTote += b.Tote.Count + b.Vermisste.Count; z.BebenTeams += k.Fahrten.Alle.Count(f => k.Zeit.Wetterlage(f.Ziel) == b.Lage && f.Stand == Fahrtstand.AmBerg); break;
            }
        });
        void Zeige(int j, Zeile z)
        {
            int n = Math.Max(1, z.Fahrten); Console.WriteLine($"  {j}: {z.Fahrten} Expeditionen ab 6.000 m, im Schnitt {z.Leute / (double)n:0.0} Leute. Art {string.Join(", ", z.Art.Select(x => x.Key + " " + x.Value))}. Mit Hochträgern {z.MitTraeger}, im Schnitt {z.Traeger / (double)Math.Max(1, z.MitTraeger):0.0}. Mit Flaschen {z.MitFlaschen}, im Schnitt {z.Flaschen / (double)Math.Max(1, z.MitFlaschen):0.0}. Kosten je Kopf {z.Kosten / Math.Max(1, z.Leute):0} M. Zahlt: {string.Join(", ", z.Zahlt.Select(x => x.Key + " " + x.Value))}");
            Console.WriteLine($"        gescheitert am Geld {z.Geld}, an der Genehmigung {z.Genehmigung}, anders {z.Andere}. Mit Gipfel {z.Gipfel}, Tote ab 6.000 m {z.Tote}, Hochträger aufgestiegen {z.Neue}. Beben {z.Beben}, davon stark {z.Stark}, Teams am Berg {z.BebenTeams}, Tote dadurch {z.BebenTote} von {z.AlleToten} Toten der Welt");
        }
        // Jedes Jahrzehnt sofort ausgeben, der ganze Lauf dauert fast eine Stunde
        double sek = 0; int gezeigt = 0; for (int j = 1963; j <= bis; j++) { sek += Weltprobe.Laufe(k, new DateOnly(j + 1, 1, 1)); if (j % 10 != 9 && j != bis) continue; Console.WriteLine($"  bis {j}: {sek:0} s, {k.Bestand.Lebende.Count} leben, {GC.GetTotalMemory(true) / 1e6:0} MB"); var (nr, z) = alle.Where(x => x.Key <= j).Last(); if (nr != gezeigt) Zeige(gezeigt = nr, z); }
    }
}
