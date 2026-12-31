using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.AndereTeams;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;
using static MountainMaster.Tests.AndereTeams.TeamHilfe;

namespace MountainMaster.Tests.AndereTeams;

/// <summary>Andere Teams auf Routen, die in der Wand enden (P340): Sie suchen sie sich selbst, seilen am Ende ab und kommen auch nach dem Laden wieder unten an.</summary>
public static class KurzeRoutenAndererTests
{
    private const string Pfeiler = "ROUTE_MIDDLE_CATHEDRAL_ROCK_CENTRAL_PILLAR_OF_FRENZY", Nose = "ROUTE_EL_CAPITAN_THE_NOSE";

    [Pruefung]
    public static void Ein_anderes_Team_klettert_eine_kurze_Route_und_kommt_nach_dem_Laden_wieder_herunter()
    {
        foreach (var (route, fels, einTag, neu) in new[] { (Pfeiler, 8, false, false), (Nose, 7, true, true) })
        {
            int versuche = 0; bool fertig = false;
            for (int i = 0; i < 12 && !fertig; i++)
            {
                using var k = TeamHilfe.Kern(1975, 4 + i, Ort.Yosemite); versuche++; var g = k.Gelaende!; string ziel = g.Route(route)!.Ziel; int wand = k.Linienplaner.WandVon(ziel); var tag = GuterTag(k, new DateOnly(1975, 6, 10), 2000); var x = k.BeginneMitAnderen(tag, false);
                var leute = Enumerable.Range(0, 2).Select(_ => { var p = k.NeuerKletterer(new Vorlage(Schwerpunkt.FelsBigWall, Vorlagenstufe.SehrGut), 1975).Fertig(k.Kartei, k.Wuerfel); p[Faehigkeit.Fels] = fels; p.Eigenschaften.Clear(); k.Welt!.Karte(p.Nummer).Lerne(g.Wandnetze[wand].FeldJePunkt.Where(f => f >= 0).Distinct(), 3); return p.Nummer; }).ToArray();
                var t = k.LegeTeamAnDerWandAn(leute, ziel, tag, einTag, beginn: Um(tag, 6)); Ist.Wahr(t is not null, "an dieser Wand finden sie etwas Kurzes"); var auf = t!.Tour!.Gruppen[0].Auf; Ist.Wahr(Wandende.Von(g, auf.Stellen[^1].FeldBis, k.Linienplaner.Regeln) == Linienende.InDerWand, "sie endet in der Wand"); Ist.Gleich(neu, auf.Route is null, neu ? "eine neue Linie" : "eine bekannte Route"); if (neu) Ist.Wahr(k.Linienbuch.Finde(t.Route) is not null, "die neue Linie steht im Linienbuch");
                // Mitten in der Tour gespeichert, in einem neuen Kern geladen und dort zu Ende geklettert, einmal im Aufstieg und einmal beim Abseilen
                Bis(k, Um(tag, 24 * 6), () => t.Tour.Gruppen[0].Stelle >= Math.Max(1, auf.Stellen.Count / 2) || t.Tour.Gruppen[0].Abwaerts); if (t.Tour.Gruppen[0].Abwaerts || !t.AmBerg) continue; using var b = Geladen(k); var u = b.Gemeinschaft!.Teams.Single();
                Bis(b, Um(tag, 24 * 8), () => u.Tour!.Gruppen[0].WarOben || !u.AmBerg); if (u.Tour!.Gruppen.Count != 1 || !u.Tour.Gruppen[0].WarOben || u.Leute.Any(l => !l.Lebt)) continue; using var c = Geladen(b); u = c.Gemeinschaft!.Teams.Single(); Bis(c, Um(tag, 24 * 10), () => !u.AmBerg);
                var gr = u.Tour!.Gruppen.Single(); var v = u.Tour.Verlauf; if (u.Leute.Any(l => !l.Lebt)) continue; Ist.Gleich(Gruppenstand.Unten, gr.Stand, "sie sind wieder unten"); var ab = v.Stuecke.Where(s => s.Abwaerts).ToArray(); Ist.Wahr(ab.Length > 0 && ab.All(s => s.Art == Fortbewegung.Abseilen), "hinunter wird nur abgeseilt"); Ist.Gleich(auf.Stellen[0].FeldVon, ab[^1].Felder[^1], "bis zum Einstieg"); Ist.Gleich(0, v.Gipfel.Count, "einen Gipfel gibt es dafür nicht"); Ist.Gleich(t.Route, v.Ziellinie, "das geplante Ende steht im Verlauf"); fertig = true;
                Console.WriteLine($"       {(neu ? "neue Linie an El Capitan" : "Central Pillar of Frenzy")}: {auf.Stellen.Count} Stellen, {ab.Length} mal abgeseilt, unten nach {(gr.Jetzt - gr.Beginn).TotalHours:0} Stunden, beim {versuche}. Versuch");
            }
            Ist.Wahr(fertig, $"in {versuche} Versuchen kommt einmal jemand oben und wieder unten an");
        }
    }
    /// <summary>Bohrhaken, die jemand für sein Bett in der Wand gesetzt hat, helfen allen danach, auch nach dem Laden (Anfrage 93).</summary>
    [Pruefung]
    public static void Bohrhaken_am_Bett_bleiben_nach_dem_Laden()
    {
        static HashSet<int> Stecken(Spielkern k) => (HashSet<int>)typeof(Kern.Entscheiden.Vorausschau).GetProperty("Staende", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(k.Vorausschau)!;
        using var k = TeamHilfe.Kern(); int f = k.Gelaende!.Route(TeamHilfe.Nordwand)!.Felder[20]; Stecken(k).Add(f); using var neu = KletterHilfe.Neu(1); neu.Uebernehme(JsonSerializer.Deserialize<Spielstand>(JsonSerializer.Serialize(k.Speicherstand()))!); Ist.Wahr(Stecken(neu).SetEquals(new[] { f }), "sie stecken noch");
    }

    private static Spielkern Geladen(Spielkern k) { var stand = JsonSerializer.Serialize(k.Speicherstand()); var b = KletterHilfe.Neu(1); b.Uebernehme(JsonSerializer.Deserialize<Spielstand>(stand)!); Ist.Wahr(b.Gemeinschaft is { Teams.Count: 1 }, "das Team ist nach dem Laden noch da"); return b; }

    [Pruefung]
    public static void Wer_die_ganze_Wand_schafft_und_Zeit_hat_sucht_nichts_Kurzes()
    {
        using var k = TeamHilfe.Kern(1975, 4, Ort.Yosemite); var g = k.Gelaende!; string ziel = g.Route(Nose)!.Ziel; int wand = k.Linienplaner.WandVon(ziel); var tag = new DateOnly(1975, 6, 10); k.BeginneMitAnderen(tag, false); var p = k.NeuerKletterer(new Vorlage(Schwerpunkt.FelsBigWall, Vorlagenstufe.SehrGut), 1975).Fertig(k.Kartei, k.Wuerfel); p[Faehigkeit.Fels] = 9; p.Eigenschaften.Clear(); k.Welt!.Karte(p.Nummer).Lerne(g.Wandnetze[wand].FeldJePunkt.Where(f => f >= 0).Distinct(), 3);
        Ist.Wahr(k.LegeTeamAnDerWandAn(new[] { p.Nummer }, ziel, tag) is null, "er nimmt eine ganze Route"); Ist.Wahr(k.Gemeinschaft!.Teams.Count == 0, "und es ist noch kein Team am Berg");
    }
}
