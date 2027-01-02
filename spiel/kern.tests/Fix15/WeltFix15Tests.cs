using MountainMaster.Kern;
using MountainMaster.Kern.AndereTeams;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.AndereTeams;

namespace MountainMaster.Tests.Fix15;

/// <summary>FIX-15 Teil B, andere Teams und Welt (Funde 28, 12, 8, 31 und 7).</summary>
public static class WeltFix15Tests
{
    /// <summary>Fund 28: Wem die ganze Wand zu schwer ist, der klettert ein kurzes Stück und seilt ab. Wer sie kann, geht die ganze Route.</summary>
    [Pruefung]
    public static void Schwache_Teams_nehmen_in_der_Wand_eine_kurze_Route()
    {
        int kurze = 0;
        foreach (int stufe in new[] { 4, 5, 6, 7, 8 })
        {
            var k = TeamHilfe.Kern(1975, 4, Ort.Yosemite); using var _ = k; var tag = TeamHilfe.GuterTag(k, new DateOnly(1975, 6, 10), 2000); k.BeginneMitAnderen(tag, false);
            var team = k.LegeAnderesTeamAn(TeamHilfe.Leute(k, 2, stufe), "ROUTE_EL_CAPITAN_THE_NOSE", tag);
            var ganz = k.Gelaende!.Route("ROUTE_EL_CAPITAN_THE_NOSE")!; double oben = k.Gelaende.Z[team.Tour!.Gruppen[0].Auf.Stellen[^1].FeldBis], ziel = k.Gelaende.Z[ganz.Felder[^1]];
            bool kurz = oben < ziel - 100; if (kurz) kurze++; Console.WriteLine($"       Stufe {stufe}: bis {oben:0} m von {ziel:0} m");
            if (stufe == 8) Ist.Wahr(!kurz, "wer sie kann, geht ganz");
        }
        Ist.Wahr(kurze > 0, "schwache Teams enden in der Wand");
    }
}
