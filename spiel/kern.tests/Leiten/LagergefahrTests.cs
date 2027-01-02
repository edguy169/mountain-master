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

    /// <summary>Hat ein Sturm ein Lager zerlegt, zählt für die Auswege der Weg am nächsten guten Tag, nicht der im Sturm (WETTER).</summary>
    [Pruefung]
    public static void Nach_dem_Sturm_zaehlt_der_Weg_am_naechsten_guten_Tag()
    {
        const System.Reflection.BindingFlags innen = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance; int geprueft = 0;
        for (int nr = 1; nr <= 4; nr++)
        {
            var (e, b, _) = ExpeditionTests.Baue(nr, 12, 20, spieler: 1); b.Weg = 25; b.Gefaehrlich = 5; while (e.Stand == Expeditionsstand.Laeuft && e.LagerFrage is null && e.TagNr < 40) e.Tag(); if (e.LagerFrage is not { } frage) continue;
            var wetter = (Phase[])typeof(ExpeditionTests.Testberg).GetField("_wetter", innen)!.GetValue(b)!; var weg = (ICollection<int>)typeof(Expedition).GetField("_zerstoert", innen)!.GetValue(e)!; int heute = e.Heute.DayNumber - new DateOnly(1963, 3, 21).DayNumber;
            double Gefahr(Phase h, Phase spaeter) { wetter[heute] = h; for (int i = 1; i <= 10; i++) wetter[heute + i] = spaeter; weg.Add(frage.Lager); typeof(Expedition).GetMethod("LagerWeg", innen)!.Invoke(e, null); return e.LagerFrage!.Value.Wege.First(w => w.Art == Kern.Leiten.Auswegart.Reparieren).Gefahr; }
            double gut = Gefahr(Phase.Gut, Phase.Gut), sturm = Gefahr(Phase.Sturm, Phase.Gut), immer = Gefahr(Phase.Sturm, Phase.Sturm); geprueft++;
            Ist.Wahr(Math.Abs(gut - sturm) < 1e-9, $"Expedition {nr}: am Sturmtag {sturm:0.0} statt {gut:0.0}"); Ist.Wahr(immer > gut, $"Expedition {nr}: ohne guten Tag in Sicht zählt der Sturm, {immer:0.0} und {gut:0.0}");
        }
        Ist.Wahr(geprueft >= 2, $"{geprueft} geprüft");
    }
}
