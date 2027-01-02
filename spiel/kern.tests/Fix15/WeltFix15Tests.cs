using System.Linq;
using System;
using System.Text.Json.Nodes;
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

    /// <summary>Fund 31: Ehrgeizige, Abenteuerlustige und Sture sichern knapper, mit denselben Werten wie bei der Gefahrengrenze, und nur in ihrer Lage.</summary>
    [Pruefung]
    public static void Ehrgeizige_Abenteuerlustige_und_Sture_sichern_knapper()
    {
        foreach (var (wesen, neuland, ueber) in new[] { ("AMBITIOUS", false, 1.28), ("ADVENTUROUS", false, 1.0), ("STUBBORN", false, 1.25), ("", false, 1.0) })
        {
            var k = TeamHilfe.Kern(1975, 9); using var _ = k; var tag = TeamHilfe.GuterTag(k, new DateOnly(1975, 7, 1)); var t = TeamHilfe.Spieler(k, TeamHilfe.Westflanke, tag, 5, 7, Kern.Entscheiden.Spielweise.Ueberspringen, wesen);
            var g = t.Gruppen[0]; g.Leute[0].Ziel = Kern.Entscheiden.Zielgewicht.Gross; double unten = 1, oben = 1, grund = g.Leute[0].Geher.Wagemut;
            for (int i = 0; i < 20000 && t.Schritt(); i++) { if (g.Abwaerts) break; double m = g.Leute[0].Geher.Sicherungsmut / grund; if (g.Geschafft > .6) oben = Math.Max(oben, m); else if (g.Geschafft < .4) unten = Math.Max(unten, m); }
            Console.WriteLine($"       {(wesen.Length > 0 ? wesen : "ohne")}: unten {unten:0.00}, oben {oben:0.00}");
            Ist.Wahr(Math.Abs(oben - ueber) < .01, $"{wesen}: oben {oben:0.00}");
            if (wesen == "STUBBORN") Ist.Wahr(Math.Abs(unten - 1) < .01, "stur erst nach der Hälfte");
        }
    }

    /// <summary>Fund 7: Mit "Stufe fest" kommen beim Würfeln nur Leute der eingestellten Stufe, ohne bleibt es wie bisher.</summary>
    [Pruefung]
    public static void Feste_Stufe_gilt_beim_Wuerfeln()
    {
        using var g = new GanzeTour(3); g.Klick("neue_tour"); g.Klick("weiter");
        JsonArray Leute() => g.Werte["leute"]!.AsArray();
        string vorlage = (string)g.Werte["vorlage"]!;
        Ist.Wahr(((string)g.Werte["stufenwahl"]!).Length > 0, "die Zeile steht da");
        g.Klick("stufe_fest"); Ist.Wahr(((string)g.Werte["stufenwahl"]!).Contains(vorlage), "mit der Stufe");
        for (int i = 0; i < 2; i++) g.Klick("vorlage_aendern", ("richtung", 1));
        string elite = (string)g.Werte["vorlage"]!;
        for (int wurf = 0; wurf < 3; wurf++)
        {
            g.Klick("team_wuerfeln");
            foreach (var l in Leute().Where(x => !(bool)x!["ich"]!)) Ist.Wahr(((string)l!["woher"]!).Contains(elite, StringComparison.OrdinalIgnoreCase), $"{l["name"]}: {l["woher"]}, gewünscht {elite}");
        }
    }
}
