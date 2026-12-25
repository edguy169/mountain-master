using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;

namespace MountainMaster.Tests.Karriere.Fix10;

/// <summary>Punkt 1 aus FIX-10 (RED3-C, A1 und A2): Speichern, Laden und Nachfragen ändern nichts, und am Tag der Rückkehr darf man wieder los.</summary>
public static class GleicheWeltTests
{
    private static DateOnly T(int j, int m, int t) => new(j, m, t);

    /// <summary>Der erste Tag, an dem zwei Welten auseinandergehen, und wo.</summary>
    internal static string Anders(string a, string b)
    {
        if (a == b) return "";
        int i = 0;
        while (i < a.Length && i < b.Length && a[i] == b[i]) i++;
        return $"an Stelle {i}: ...{a[Math.Max(0, i - 160)..Math.Min(a.Length, i + 80)]} gegen ...{b[Math.Max(0, i - 20)..Math.Min(b.Length, i + 80)]}";
    }

    /// <summary>Der Fall aus dem Bericht: Eine Route wurde 1963 eröffnet, und das offene Blatt wusste 1964 noch nichts davon.</summary>
    [Pruefung]
    public static void Nach_dem_Laden_kennen_ferne_Teams_dieselben_Routen()
    {
        var k = Weltprobe.Neu(300, 1, Themenwahl.Echt);
        Weltprobe.Laufe(k, T(1964, 7, 2));
        var neu = Weltprobe.NachDemLaden(k);
        while (k.Heute < T(1964, 10, 1))
        {
            Weltprobe.Laufe(k, k.Heute.AddDays(7)); Weltprobe.Laufe(neu, k.Heute);
            Ist.Gleich("", Anders(Weltprobe.Stand(k), Weltprobe.Stand(neu)), $"am {k.Heute}");
        }
    }

    [Pruefung]
    public static void Am_Tag_der_Rueckkehr_darf_man_gleich_wieder_los()
    {
        foreach (int bergtage in new[] { 1, 2, 3 })
        {
            var k = Weltprobe.Neu(200, 1, Themenwahl.Echt);
            var w = k.Bestand.Lebende.Where(p => k.Leute.KannKlettern(p.Nummer) && k.Fahrten.Von(p.Nummer).Count == 0).Select(p => p.Nummer).Take(2).ToArray();
            string ziel = k.Regeln.Berge.Alle.First(b => k.Zeit.IstHausberg(w[0], b.Id)).Id;
            var eins = k.Fahrten.Plane(new Fahrtplan("geruest", Fahrtart.Tour, ziel, "", w[0], w, k.Heute.AddDays(3), bergtage)).Fahrt!;
            var zwei = k.Fahrten.Plane(new Fahrtplan("geruest", Fahrtart.Tour, ziel, "", w[0], w, eins.Rueckkehr, 2)).Fahrt!;
            var was = new List<string>();
            k.Verteiler.Hoere<FahrtVorbei>("pruefung", m => { if (m.Fahrt == eins) was.Add("vorbei"); });
            k.Verteiler.Hoere<FahrtBeginnt>("pruefung", m => { if (m.Fahrt == zwei) was.Add("beginnt"); });
            k.Verteiler.Hoere<NichtDabei>("pruefung", m => { if (m.Fahrt == zwei) was.Add("fehlt " + m.Grund); });
            Weltprobe.Laufe(k, zwei.Abreise.AddDays(1));
            Ist.Gleich("vorbei, beginnt", string.Join(", ", was), $"nach {bergtage} Tagen am Berg");
        }
    }

    /// <summary>Zwanzig Welten bis 1970, mit und ohne Speichern, Laden und Nachfragen. Dauert lange, deshalb nur mit MM_FIX10=1.</summary>
    [Pruefung]
    public static void Zwanzig_Welten_bleiben_gleich()
    {
        if (Environment.GetEnvironmentVariable("MM_FIX10") is not { } von) throw new PruefungFaelltAus("nur mit MM_FIX10, etwa 1-10");
        int ab = int.Parse(von.Split('-')[0]), bis = int.Parse(von.Split('-')[^1]), anders = 0;
        long laden = 0, fragen = 0;
        for (int saat = ab; saat <= bis; saat++)
        {
            var still = Weltprobe.Neu(300, saat, Themenwahl.Echt); var oft = Weltprobe.Neu(300, saat, Themenwahl.Echt);
            var w = new Random(saat); string was = "";
            while (was.Length == 0 && still.Heute < T(1970, 1, 1))
            {
                var tag = still.Heute.AddDays(w.Next(3, 45));
                Weltprobe.Laufe(still, tag); Weltprobe.Laufe(oft, tag);
                if (w.Next(2) == 0) { oft = Weltprobe.NachDemLaden(oft); laden++; }
                if (w.Next(2) == 0) { for (int i = 0; i < 400; i++) { var z = oft.Regeln.Berge.Alle[w.Next(oft.Regeln.Berge.Alle.Count)].Id; _ = oft.Fern.Routen(z); fragen++; } if (w.Next(3) == 0) WeltTests.FrageAlles(oft); }
                was = Anders(Weltprobe.Stand(still), Weltprobe.Stand(oft));
            }
            if (was.Length > 0) anders++;
            Console.WriteLine($"  Saat {saat} bis {still.Heute:yyyy-MM-dd}: {(was.Length == 0 ? "gleich" : was)}");
        }
        Console.WriteLine($"  {laden} mal gespeichert und geladen, {fragen} mal nachgeschlagen");
        Ist.Gleich(0, anders, "Welten, die auseinandergehen");
    }
}
