using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.Leiten;

/// <summary>Bleiben oder hinunter (EICHEN-Q): Auch im Zelt und auf dem Abstieg fragt sich jeder, wie gefährlich es ist.</summary>
public static class LagergefahrTests
{
    private static (Expedition E, ExpeditionTests.Testberg Berg) Unterwegs(int nr)
    {
        var (e, berg, _) = ExpeditionTests.Baue(nr, 8, 6); while (e.Stand == Expeditionsstand.Laeuft && (e.TagNr < 15 || e.Da.Count(x => x.Wo > 0) < 3 || e.Angriff is not null || berg.Wetter(e.Heute) != Phase.Gut)) e.Tag(); return (e, berg);
    }

    [Pruefung]
    public static void Liegt_ein_Lager_in_der_Bahn_gehen_sie_hinunter()
    {
        int geprueft = 0;
        for (int nr = 1; nr <= 6; nr++)
        {
            var (e, berg) = Unterwegs(nr); if (e.Stand != Expeditionsstand.Laeuft) continue; var oben = e.Da.Where(x => x.Wo > 0 && x.Erkundet is null).Select(x => x.Nummer).ToHashSet(); berg.Lagergefahr = (_, _) => .2;
            var a = e.Vorschlag(); foreach (var q in a.Where(q => oben.Contains(q.Wer))) { geprueft++; Ist.Wahr(Expedition.Schlaeft(q) < q.Von, $"Expedition {nr}: {q.Was} von {q.Von} nach {q.Nach}"); }
            Ist.Wahr(a.Where(q => q.Von == 0 && q.Nach > 0).All(q => Expedition.Schlaeft(q) == 0), "und niemand geht zum Schlafen hinauf");
        }
        Ist.Wahr(geprueft >= 9, $"{geprueft} geprüft");
    }

    [Pruefung]
    public static void Kommt_viel_Schnee_raeumen_sie_ein_gefaehrliches_Lager_vorher()
    {
        int vorher = 0, ohne = 0;
        for (int nr = 1; nr <= 12; nr++)
        {
            var (e, berg) = Unterwegs(nr); while (e.Stand == Expeditionsstand.Laeuft && (berg.Vorhersage(e.Heute, 3, 6).Skip(1).All(p => p == Phase.Gut) || e.Da.Count(x => x.Wo > 0) < 2)) e.Tag(); if (e.Stand != Expeditionsstand.Laeuft) continue;
            ohne += e.Vorschlag().Count(q => q.Von > 0 && Expedition.Schlaeft(q) < q.Von); berg.SchlechtBringtCm = 20; berg.Lagergefahr = (_, cm) => cm >= 15 ? .2 : 0; vorher += e.Vorschlag().Count(q => q.Von > 0 && Expedition.Schlaeft(q) < q.Von);
        }
        Ist.Wahr(vorher > ohne + 5, $"mit angesagtem Schnee gehen {vorher} hinunter, sonst {ohne}");
    }

    [Pruefung]
    public static void Ist_der_Weg_hinunter_zu_gefaehrlich_warten_sie_oben()
    {
        int warten = 0;
        for (int nr = 1; nr <= 6; nr++)
        {
            var (sicher, _) = Unterwegs(nr); if (sicher.Stand != Expeditionsstand.Laeuft) continue; var (e, berg) = Unterwegs(nr); berg.Gefaehrlich = 200;
            var davor = sicher.Vorschlag().Where(q => q.Was == Tagwerk.Hinunter).Select(q => q.Wer).ToHashSet(); var a = e.Vorschlag(); warten += a.Count(q => davor.Contains(q.Wer) && q.Was == Tagwerk.Ruhen);
            foreach (var q in a.Where(q => q.Was == Tagwerk.Hinunter)) { var x = e.Von(q.Wer); Ist.Wahr(x.M.Koerper.Hoehenkrankheit > 0 || x.M.Koerper.Energie < 60 || e.Lager[q.Von].Rationen < 2 * e.Da.Count(o => o.Wo == q.Von), $"Expedition {nr}: {x.Nummer} geht trotz der Gefahr"); }
        }
        Ist.Wahr(warten > 0, "keiner wartete");
    }
}
