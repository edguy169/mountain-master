using System.Diagnostics;
using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.AndereTeams;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using static MountainMaster.Tests.AndereTeams.TeamHilfe;

namespace MountainMaster.Tests.AndereTeams;

/// <summary>FIX-15 C, F24: Führt der Spieler, wird er gefragt, ob andere an seine Seile und Zelte dürfen.</summary>
public static class Fix15LeihenTests
{
    private const string Sued = "ROUTE_MOUNT_EVEREST_SOUTHEAST_RIDGE_SOUTH_COL";
    private static Spielkern Everest(int jahr, long saat = 3) { var k = KletterHilfe.Neu(saat); if (Ort.Karte(Ort.Everest) is not { } p) throw new PruefungFaelltAus("die Karte massiv_01_everest liegt nur in mountain-master-maps und ist hier nicht da"); Ist.Wahr(k.Betrete(p).Ok, "Everest lädt"); k.BaueWelt(jahr, saat); return k; }
    private static Mitglied[] Bergleute(Spielkern k, int zahl, int stufe, DateOnly tag, params string[] charakter)
    {
        double basis = k.Gelaende!.Z[k.Gelaende.Route(Sued)!.Felder[0]]; return Leute(k, zahl, stufe, charakter).Select(nr => { k.Koerperregeln.BeginneTour(k.Koerper(nr), k.Wuerfel, tag, basis); var m = k.Mitglied(nr, Ausstattung.Neueste(k.Welt!.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, Teil.Steigklemmen, "biwaksack", "schlafsack"), 6); m.Ziel = Zielgewicht.Gross; return m; }).ToArray();
    }

    [Pruefung]
    public static void Der_Leiter_wird_gefragt_ob_andere_an_die_Seile_duerfen()
    {
        using var k = Everest(1978); var g = k.Gelaende!; var tag = new DateOnly(1978, 4, 5); var x = k.BeginneMitAnderen(tag, false); var ihre = Bergleute(k, 8, 7, tag, Neutral); var traeger = k.StelleHochtraeger(g.Route(Sued)!.Ziel, Spielkern.Hochtraegerwunsch(6), g.Z[g.Route(Sued)!.Felder[0]], tag, "Nepal"); var alle = ihre.Concat(traeger).ToArray();
        typeof(Mitglied).GetProperty("Spieler")!.SetValue(ihre[0], true);
        var ex = k.LegeExpeditionAn(ihre[0].Nummer, alle, traeger.Select(t => t.Nummer).ToHashSet(), Sued, tag, 60, flaschen: true); Ist.Wahr(ex is { Expedition: not null, AmBerg: true }, "auf der Normalroute ist Platz für Lager"); int tage = 0; while (tage++ < 45 && ex!.AmBerg && (k.Unterwegs.Fixseile.Anzahl == 0 || ex.Expedition!.Lager.Count(l => l.Steht) < 2)) k.NeuerTagAmBerg(x.Heute.AddDays(1));
        var weg = Weg.Auf(g, g.Route(Sued)!, k.Unterwegs.Regeln, false, k.Welt!.Jahr.Steht); var seil = weg.Stellen.First(s => s.Klettern && k.Unterwegs.Fixseile.Liegt(s));
        var a = Leute(k, 2, 7, Neutral); foreach (int nr in a) { k.Beziehungen.Setze(ihre[0].Nummer, nr, 5, 5); k.Beziehungen.Setze(nr, ihre[0].Nummer, 50, 50); } var team = k.LegeTeamAn(a, Sued, x.Heute); var wir = team.Leute.ToArray();
        bool vorher = k.Vorausschau.DarfAnsSeil!(wir, seil); var f = x.Leihfrage ?? throw new PruefungFehlt("der Leiter wird nicht gefragt");
        Ist.Wahr(f.Von == ex && f.Wer == team && f.Darf == vorher, "bis zur Antwort gilt, was die Figur sagt");
        x.AntworteLeihen(!vorher); Ist.Gleich(!vorher, k.Vorausschau.DarfAnsSeil!(wir, seil), "sein Wort gilt"); Ist.Wahr(x.Leihfrage is null, "einmal je Team");
    }
}
