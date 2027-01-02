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

    /// <summary>Fund 12: Auch ein Team weit weg findet auf seiner Route einen Verschollenen.</summary>
    [Pruefung]
    public static void Auch_ferne_Teams_finden_Verschollene()
    {
        int gefunden = 0, oben = 0;
        for (int i = 0; i < 12; i++)
        {
            var k = TeamHilfe.Kern(1975, 20 + i); using var _ = k; var tag = TeamHilfe.GuterTag(k, new DateOnly(1975, 7, 1)); var x = k.BeginneMitAnderen(tag, false); x.WeitWeg = _ => true;
            var route = k.Gelaende!.Route(TeamHilfe.Westflanke)!; int feld = route.Felder[route.Felder.Length / 2];
            k.Verschollene.Dazu(new Kern.Notfall.ToterAmBerg { Nummer = 9000 + i, Gegend = k.Gelaende.Ordner, Linie = TeamHilfe.Westflanke, Feld = feld, Tag = new DateOnly(1970, 7, 1), Ursache = Todesursache.Kaelte, ZuletztFeld = feld, ZuletztTag = new DateOnly(1970, 7, 1), HoechsterGesehenM = 3000, HoechsterWirklichM = 3500, AufRoute = true });
            var team = k.LegeTeamAn(TeamHilfe.Leute(k, 2, 7), TeamHilfe.Westflanke, tag); k.Gemeinschaft!.LaufeBis(tag.AddDays(6).ToDateTime(TimeOnly.MinValue));
            if (team.Ergebnisse.Any(e => e.Was == Etappenausgang.Gipfel)) oben++; if (k.Verschollene.Alle.Any(t => t.GefundenAm is not null)) gefunden++;
        }
        Console.WriteLine($"       {oben} mal oben, {gefunden} mal gefunden"); Ist.Wahr(oben >= 6, "sie kommen meist hinauf"); Ist.Wahr(gefunden > 0, "und finden ihn manchmal");
    }

    /// <summary>Fund 8: Nach einer bewölkten Nacht friert es schlecht, dann ist der Firn schon morgens weich. Nach einer klaren Frostnacht ist er hart.</summary>
    [Pruefung]
    public static void Nach_bewoelkter_Nacht_bleibt_der_Firn_weich()
    {
        var k = TeamHilfe.Kern(1975, 9); using var _ = k; int bewoelkt = 0, weich = 0, klar = 0, hart = 0;
        for (int stufe = 9; stufe <= 13; stufe++)
            for (var tag = new DateOnly(1975, 5, 1); tag < new DateOnly(1975, 10, 1); tag = tag.AddDays(1))
            {
                double hoehe = stufe * 300 + 150; var gestern = k.Welt!.Wetter.Tag(k.Welt.Zone, hoehe, tag.AddDays(-1)); var heute = k.Welt.Wetter.Tag(k.Welt.Zone, hoehe, tag);
                if (gestern[1].Grad <= 1) continue;                                                // gestern war es warm genug
                bool grau(Wetterschritt w) => w.Bewoelkt || w.Nebel || w.SchneeCm > 0 || w.RegenMm > 0; if (heute[0].Grad >= 0) continue;
                bool ist = k.Welt.Schnee.Weich(stufe, 2, Wetter.TagNr(tag), 7);
                if (grau(heute[0])) { bewoelkt++; if (ist) weich++; } else if (!grau(gestern[2])) { klar++; if (!ist) hart++; }
            }
        Console.WriteLine($"       bewölkte Frostnächte {bewoelkt}, davon morgens weich {weich}; klare {klar}, davon hart {hart}");
        Ist.Wahr(bewoelkt > 0 && klar > 0, "beides kommt vor"); Ist.Gleich(klar, hart, "nach klarer Frostnacht hart"); Ist.Wahr(weich * 2 > bewoelkt, "nach bewölkter Nacht meist weich");
    }
}
