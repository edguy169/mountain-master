using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;

namespace MountainMaster.Tests.Karriere.Fix11;

/// <summary>Zählt über viele Jahre, was in der Welt vorkommt: Tote, Verschwundene, wie schwer die Touren sind, Angebote, Rekorde. Dauert Minuten, deshalb nur mit MM_WELTZAHLEN=Saat,Jahr.</summary>
public static class Weltzahlen
{
    [Pruefung]
    public static void Was_in_der_Welt_passiert()
    {
        if (Environment.GetEnvironmentVariable("MM_WELTZAHLEN") is not { } s) throw new PruefungFaelltAus("nur mit MM_WELTZAHLEN=Saat,Jahr"); var t = s.Split(','); int saat = int.Parse(t[0]), bis = int.Parse(t[1]);
        var k = Weltprobe.Neu(1000, saat); var zahl = new SortedDictionary<string, int>(StringComparer.Ordinal); void Plus(string w, int n = 1) => zahl[w] = zahl.GetValueOrDefault(w) + n; var kennt = k.Regeln.Berge; var luft = new int[9]; var liste = new List<string>(); int fahrten = 0, amBerg = 0;
        k.Verteiler.Hoere<Meldung>("pruefung", m =>
        {
            Plus("Meldung " + m.GetType().Name);
            if (m is Gestorben g) { Plus("Tod " + g.Art); if (g.Art is Todesart.AmBerg or Todesart.Verschollen) { amBerg++; double h = kennt.Finde(g.Ziel)?.Hoehe ?? 0; var fa = k.Fahrten.Alle.FirstOrDefault(f => f.Leute.Contains(g.Wer) && f.Ziel == g.Ziel && f.Laeuft); if (g.Art == Todesart.Verschollen) liste.Add($"{k.Heute:yyyy-MM} {kennt.Finde(g.Ziel)?.Name} {h:0} m, {fa?.Route}, {fa?.Art} mit {fa?.Leute.Count}, {g.Ursache}"); Plus((h >= 6000 ? "hoch " : "tief ") + g.Art); Plus($"Ursache {g.Ursache}{(g.Art == Todesart.Verschollen ? " verschollen" : "")}"); } }
            if (m is Abgesagt a) Plus("Nein " + a.Grund); if (m is WortGebrochen w && w.Mal > 0) Plus("Wort gebrochen");
            if (m is RekordGeschafft r) Plus("Rekord " + r.Eintrag.Art);
            if (m is FahrtBeginnt { Fahrt: { Art: Fahrtart.Tour or Fahrtart.Expedition } f })
            {
                fahrten++; Plus("Fahrten " + f.Art + (f.Leute.Count == 1 ? " allein" : "")); if (f.Route.Length > 0 && k.Fern.Routen(f.Ziel).FirstOrDefault(x => x.Id == f.Route) is { } x) { var l = k.Bestand[f.Leiter].Kletterer; int d = Math.Min(x.Fels > 0 ? l[Faehigkeit.Fels] - x.Fels : 9, x.Eis > 0 ? l[Faehigkeit.Eis] - x.Eis : 9); luft[Math.Clamp(d, -4, 4) + 4]++; }
                double tage = f.Abreise.DayNumber - k.Heute.DayNumber;
            }
        });
        double sek = 0; Exception? fehler = null; for (int j = 1963; j <= bis; j++) { try { sek += Weltprobe.Laufe(k, new DateOnly(j + 1, 1, 1)); } catch (Exception e) { fehler = e; Console.WriteLine($"  Absturz am {k.Heute}: " + e.GetBaseException()); break; } if ((j - 1962) % 5 == 0) Console.WriteLine($"  Ende {j}: {sek:0} s, {k.Bestand.AnzahlLebende} leben, {fahrten} Fahrten, {amBerg} am Berg geblieben"); }
        foreach (var b in kennt.Alle) foreach (var x in k.Ruhm.TourenAm(b.Id)) if (x.Ueberschreitung) Plus("Überschreitung" + (x.Weitere.Count > 0 ? "" : " an einem Berg")); Console.WriteLine($"  Können des Leiters minus schwerste Stelle, -4 bis 4: {string.Join(", ", luft)}"); foreach (var x in liste) Console.WriteLine("  verschwunden: " + x); foreach (var (w, n) in zahl) Console.WriteLine($"  {w}: {n}");
        Console.WriteLine($"  Tote am Berg je 1.000 Fahrten: {1000.0 * amBerg / Math.Max(1, fahrten):0.0}, davon verschwunden {100.0 * zahl.GetValueOrDefault("Tod Verschollen") / Math.Max(1, amBerg):0} %"); if (fehler is not null) throw fehler;
    }
}
