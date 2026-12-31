using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests;

/// <summary>SPIELTEST-2 Teil D, Punkt 1: Alter bis 80 bei einer einzelnen Tour.</summary>
public static class AlterTests
{
    /// <summary>Wählen kann man bis 80, in jedem Land und mit jeder Vorlage. Gewürfelt wird niemand über 40, die Karriere bleibt bei 18 bis 23.</summary>
    [Pruefung]
    public static void Waehlen_bis_80_wuerfeln_bis_40()
    {
        foreach (int jahr in new[] { 1963, 1990, 2020 })
        {
            using var k = KletterHilfe.Neu(jahr);
            foreach (string land in k.Anlage.Laender.Where(l => Startregeln.Aufnahme(l, jahr)))
                foreach (int alter in new[] { 41, 60, 80 })
                {
                    var n = k.NeuerKletterer(jahr); n.Einzeltour = true; n.Altersgrenze = k.Koerperregeln.Altersgrenze; n.SetzeHeimat(land, k.Anlage.Namen.Orte(land).First()); n.Alter = alter; Ist.Wahr(n.AlterWahl.Contains(alter), "zur Wahl"); Ist.Wahr(n.WuerfleName(k.Wuerfel), land + ": ein Name"); n.WuerfleAussehen(k.Wuerfel); n.WuerfleTalent(k.Wuerfel); n.WuerfleCharakter(k.Wuerfel);
                    Ist.Gleich(0, n.Pruefe().Count, $"{land} {alter} {jahr}: {n.Pruefe().FirstOrDefault()?.Text.Schluessel}"); Ist.Gleich(alter, n.Fertig(k.Kartei, k.Wuerfel).Alter(new DateOnly(jahr, 1, 1)), "so alt wie gewählt");
                }
            for (int i = 0; i < 600; i++)
            {
                var n = k.NeuerKletterer(jahr); Ist.Wahr(n.Alter is >= 18 and <= 23 && n.AlterWahl[^1] == 23, "ohne einzelne Tour bis 23"); n.Einzeltour = true; n.WuerfleHeimat(k.Wuerfel); Ist.Wahr(n.Alter <= 40, "gewürfelt bis 40");
                var v = k.NeuerKletterer(new Vorlage(Schwerpunkt.EisMixed, (Vorlagenstufe)(5 + i % 4)), jahr); Ist.Wahr(v.Alter <= 40 && v.AlterWahl[^1] == 80, "Vorlage gewürfelt bis 40, zur Wahl bis 80");
            }
        }
    }

    /// <summary>Dieselbe Figur mit 30, 60 und 80 in der Eiger Nordwand: gleiches Können, gleiches Wetter, gleicher Partner.</summary>
    [Pruefung("test")]
    public static void Mit_60_und_80_geht_am_Eiger_weniger_als_mit_30()
    {
        const int Touren = 40; var oben = new List<int>(); var stunden = new List<double>(); var kraft = new List<double>(); var tote = new List<int>();
        foreach (int alter in new[] { 30, 60, 80 })
        {
            int gipfel = 0, tot = 0; double h = 0;
            for (int i = 0; i < Touren; i++)
            {
                using var k = KletterHilfe.Neu(i + 1); Ist.Wahr(k.Betrete(Ort.Eiger).Ok, "Gegend"); k.BaueWelt(1966, i + 1); var g = k.Gelaende!; var tag = new DateTime(1966, 7, 20); while (!Wetter.GuterTag(k.Welt!.Wetter.Tag(k.Welt.Zone, 3900, DateOnly.FromDateTime(tag)))) tag = tag.AddDays(1);
                var auf = Weg.Auf(g, g.Route("ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE")!, k.Unterwegs.Regeln, false, k.Welt.Jahr.Steht); var gr = new Berggruppe { Auf = auf, Ab = Weg.Auf(g, g.Route("MM_NEU_EIGER_ABSTIEG")!, k.Unterwegs.Regeln, true, k.Welt.Jahr.Steht), Beginn = tag.AddHours(4) };
                var team = Enumerable.Range(0, 2).Select(_ => k.NeuerKletterer(new Vorlage(Schwerpunkt.EisMixed, (Vorlagenstufe)8), 1966).Fertig(k.Kartei, k.Wuerfel)).ToArray();
                foreach (var p in team) for (int f = 0; f < 10; f++) p.Koennen[f] = 9;
                team[0].Geburtstag = new DateOnly(1966 - alter, 1, 1); k.BeginneTour(team.Select(p => p.Nummer), auf.Stellen[0].FeldVon, DateOnly.FromDateTime(tag));
                var t = k.NeueTour(new Tourverlauf { Gegend = Ort.Eiger, Beginn = DateOnly.FromDateTime(tag), BeginnUhr = 4, Ausgangspunkt = auf.Stellen[0].FeldVon });
                foreach (var p in team) { var m = k.Mitglied(p.Nummer, Ausstattung.Neueste(k.Welt.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack"), 7.5); m.Ziel = Zielgewicht.Gross; m.Rationen = 4; gr.Leute.Add(m); }
                if (i == 0) { var b = k.Koerper(team[0].Nummer); kraft.Add(b.Koennen(Faehigkeit.Kraft)); Ist.Gleich(Math.Round(Math.Min(9, k.Koerperregeln.Altersgrenze(Faehigkeit.Kraft, alter) ?? 9), 6), Math.Round(b.Koennen(Faehigkeit.Kraft), 6), "vom ersten Schritt an"); }
                t.Beginne(gr); t.Laufe(); if (t.Gruppen.Any(x => x.WarOben)) { gipfel++; h += t.Verlauf.Stuecke.Sum(x => x.Stunden); } if (t.Verlauf.Tote.Contains(team[0].Nummer)) tot++;
            }
            oben.Add(gipfel); tote.Add(tot); stunden.Add(gipfel > 0 ? h / gipfel : 0); Console.WriteLine($"       mit {alter}: Kraft {kraft[^1]:0.0}, oben {gipfel} von {Touren}, im Mittel {stunden[^1]:0.0} Stunden unterwegs, tot {tot}");
        }
        Ist.Wahr(stunden[2] > stunden[0] * 1.03, "mit 80 dauert dieselbe Tour länger als mit 30"); Ist.Wahr(kraft[0] == 9 && kraft[2] < 8, "und die Kraft ist kleiner");
    }
}
