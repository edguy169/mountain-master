using System.Reflection;
using MountainMaster.Kern.Leiten;
using MountainMaster.Tests.Seiten;

namespace MountainMaster.Tests.Leiten;

/// <summary>FIX-17: weniger unnötige Wege am Achttausender.</summary>
public static class Fix17Tests
{
    private static int Naechte(Expeditionsteilnehmer x) => (int)typeof(Expeditionsteilnehmer).GetField("RundeNaechte", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(x)!;

    private static int Ziel(Expeditionsteilnehmer x) => (int)typeof(Expeditionsteilnehmer).GetField("RundeZiel", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(x)!;

    /// <summary>Wer seine Nächte zum Eingewöhnen hat, geht zum Erholen hinunter (P173) und bleibt nicht wochenlang im Lager sitzen.</summary>
    [Pruefung]
    public static void Eingewoehnung_endet_und_keiner_sitzt_wochenlang_im_Lager()
    {
        int laengste = 0, runden = 0;
        for (int i = 0; i < 12; i++)
        {
            var (e, _, _) = ExpeditionTests.Baue(i, 8, 4, basis: 4200, gipfel: 8100);
            while (e.Stand == Expeditionsstand.Laeuft) { e.Tag(); foreach (var x in e.Da) laengste = Math.Max(laengste, Naechte(x)); }
            runden += e.Ereignisse.Count(q => q.Kennung == "berg.angepasst");
        }
        Console.WriteLine($"       {runden} Runden beendet, längste Runde oben {laengste} Nächte");
        Ist.Wahr(runden > 20, "Runden werden gegangen und beendet");
        Ist.Wahr(laengste <= 12, $"keiner sitzt wochenlang in seiner Runde, längste {laengste} Nächte");
    }

    /// <summary>Wer beim Arbeiten höher gestiegen ist als sein Ziel zum Eingewöhnen, hängt nicht an der alten Runde fest.</summary>
    [Pruefung]
    public static void Eine_ueberholte_Runde_haelt_keinen_im_Lager_fest()
    {
        int laengste = 0;
        foreach (var (unten, oben) in new[] { (4200.0, 8100.0), (5300, 8850) })
            for (int i = 0; i < 12; i++)
            {
                var (e, _, _) = ExpeditionTests.Baue(i, 8, 4, basis: unten, gipfel: oben);
                var seit = new Dictionary<int, int>();
                while (e.Stand == Expeditionsstand.Laeuft) { e.Tag(); foreach (var x in e.Da) { seit[x.Nummer] = Ziel(x) > 0 && x.Wo > Ziel(x) ? seit.GetValueOrDefault(x.Nummer) + 1 : 0; laengste = Math.Max(laengste, seit[x.Nummer]); } }
            }
        Console.WriteLine($"       längstens {laengste} Tage über dem alten Ziel");
        Ist.Wahr(laengste <= 3, $"nach spätestens drei Tagen ist die alte Runde erledigt, längstens {laengste}");
    }

    /// <summary>In ein Lager, aus dem ihn dieselbe Vorhersage morgen wieder wegschickt, zieht keiner zum Schlafen hinauf.</summary>
    [Pruefung]
    public static void Keiner_zieht_in_ein_Lager_aus_dem_er_gleich_wieder_weg_muesste()
    {
        var schlecht = typeof(Expedition).GetMethod("SchlechtHier", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int hinauf = 0, dorthin = 0;
        for (int i = 0; i < 12; i++)
        {
            var (e, _, _) = ExpeditionTests.Baue(i, 8, 4, basis: 5300, gipfel: 8850);
            while (e.Stand == Expeditionsstand.Laeuft)
            {
                var v = e.Vorschlag();
                foreach (var a in v.Where(a => a.Was == Tagwerk.ZumLager && a.Nach > a.Von && e.Angriff?.Leute.Contains(a.Wer) != true && e.Angriff?.Helfer.Contains(a.Wer) != true)) { hinauf++; if ((bool)schlecht.Invoke(e, new object[] { a.Nach })!) dorthin++; }
                e.Tag(v);
            }
        }
        Console.WriteLine($"       {hinauf} Umzüge hinauf, {dorthin} in ein Lager mit schlechter Aussicht");
        Ist.Wahr(hinauf > 100, "es wird hinaufgezogen");
        Ist.Wahr(dorthin == 0, $"keiner zieht in ein Lager mit schlechter Aussicht, waren {dorthin}");
    }
}
