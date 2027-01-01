using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Karriere;

namespace MountainMaster.Tests;

/// <summary>Messung zum Auftrag ALTER: drei Berge mit 30, 55, 70 und 80, und wer in einer Welt über 50 Jahre im Alter noch klettert.</summary>
internal static class Altersprobe
{
    private static readonly (string Name, string Karte, string Route, string Ab, int Hoehe)[] Berge =
    {
        ("Eiger-Nordwand", "massiv_06_eiger_moench_jungfrau", "ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE", "MM_NEU_EIGER_ABSTIEG", 3900), ("Matterhorn, Hörnligrat", "massiv_07_matterhorn", "MM_NEU_MATTERHORN_LEICHTESTER_WEG", "MM_NEU_MATTERHORN_ABSTIEG", 4400), ("Mont Blanc, Goûter", "massiv_05_mont_blanc", "MM_NEU_MONT_BLANC_LEICHTESTER_WEG", "MM_NEU_MONT_BLANC_ABSTIEG", 4700),
    };

    public static void Lauf(int touren, int jahre, long saat, bool verschleiss, TextWriter aus) { if (jahre > 0) Welt(jahre, saat, aus); else Touren(touren, verschleiss, aus); }

    private static void Touren(int touren, bool verschleiss, TextWriter aus)
    {
        foreach (var (name, karte, route, ab, hoehe) in Berge) foreach (int wert in new[] { 5, 7, 9 }) foreach (int alter in new[] { 30, 55, 70, 74, 80 })
        {
            if (alter == 74 && (wert != 9 || karte != Berge[0].Karte)) continue; int oben = 0, tot = 0, um = 0; double h = 0;
            for (int i = 0; i < touren; i++)
            {
                using var k = KletterHilfe.Neu(i + 1); Ist.Wahr(k.Betrete(karte).Ok, "Gegend"); k.BaueWelt(1966, i + 1); var g = k.Gelaende!; var tag = new DateTime(1966, 7, 20); for (int t0 = 0; t0 < 60 && !Wetter.GuterTag(k.Welt!.Wetter.Tag(k.Welt.Zone, hoehe, DateOnly.FromDateTime(tag))); t0++) tag = tag.AddDays(1);
                var auf = Weg.Auf(g, g.Route(route)!, k.Unterwegs.Regeln, false, k.Welt!.Jahr.Steht); var gr = new Berggruppe { Auf = auf, Ab = Weg.Auf(g, g.Route(ab)!, k.Unterwegs.Regeln, true, k.Welt.Jahr.Steht), Beginn = tag.AddHours(4) };
                var team = Enumerable.Range(0, 2).Select(_ => k.NeuerKletterer(new Vorlage(Schwerpunkt.EisMixed, (Vorlagenstufe)8), 1966).Fertig(k.Kartei, k.Wuerfel)).ToArray(); foreach (var p in team) { for (int f = 0; f < 10; f++) p.Koennen[f] = (byte)wert; p.Geburtstag = new DateOnly(1966 - alter, 1, 1); if (verschleiss) p.Verschleiss = k.Anlage.Verschleiss.FuerNeue(i * 2 + p.Nummer, alter); }
                k.BeginneTour(team.Select(p => p.Nummer), auf.Stellen[0].FeldVon, DateOnly.FromDateTime(tag)); var t = k.NeueTour(new Tourverlauf { Gegend = karte, Beginn = DateOnly.FromDateTime(tag), BeginnUhr = 4, Ausgangspunkt = auf.Stellen[0].FeldVon });
                foreach (var p in team) { var m = k.Mitglied(p.Nummer, Ausstattung.Neueste(k.Welt.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack"), 7.5); m.Ziel = Zielgewicht.Gross; m.Rationen = 4; gr.Leute.Add(m); }
                t.Beginne(gr); t.Laufe(); int tote = t.Verlauf.Tote.Count(n => team.Any(p => p.Nummer == n)); tot += tote; if (t.Gruppen.Any(x => x.WarOben)) { oben++; h += t.Verlauf.Stuecke.Sum(x => x.Stunden) / 2; } else um++;
            }
            aus.WriteLine($"{name}|{wert}|{alter}|{oben * 100.0 / touren:0}|{(oben > 0 ? (h / oben).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) : "")}|{tot * 50.0 / touren:0.0}"); aus.Flush();
        }
    }

    /// <summary>Eine Welt über so viele Jahre: wer mit 60, 70 und 80 noch geht, was er schafft und welchen Verschleiß die Leute haben.</summary>
    private static void Welt(int jahre, long saat, TextWriter aus)
    {
        var k = Weltprobe.Neu(400, saat); var touren = new SortedDictionary<int, (int Touren, int Oben, int Tot, HashSet<int> Wer, List<double> Schwer)>(); string Topf(int a) => a < 50 ? "unter 50" : a < 60 ? "50 bis 59" : a < 70 ? "60 bis 69" : a < 80 ? "70 bis 79" : "ab 80";
        k.Verteiler.Hoere<VomBergZurueck>("altersprobe", m =>
        {
            foreach (int w in m.Fahrt.Leute) { if (k.Bestand.Finde(w) is not { } p) continue; int a = p.Kletterer.Alter(k.Heute) / 10 * 10; if (!touren.TryGetValue(a, out var x)) x = (0, 0, 0, new(), new()); bool oben = m.Ergebnis.Oben.Contains(w); x.Touren++; if (oben) { x.Oben++; x.Schwer.Add(k.Fern.Routen(m.Fahrt.Ziel).FirstOrDefault(r => r.Id == m.Fahrt.Route) is { } r ? Math.Max(r.Fels, r.Eis) : 0); } if (!k.Bestand.Lebt(w)) x.Tot++; x.Wer.Add(w); touren[a] = x; }
        });
        for (int jahr = 1964; jahr <= 1963 + jahre; jahr++)
        {
            Weltprobe.Laufe(k, new DateOnly(jahr, 1, 2)); if ((jahr - 1963) % 10 != 0) continue; aus.WriteLine($"== {jahr}, Alter je Jahrzehnt: Leute, noch aktiv, mit Verschleiß");
            foreach (var g in k.Bestand.Lebende.GroupBy(p => Topf(p.Kletterer.Alter(k.Heute))).OrderBy(g => g.Min(p => p.Kletterer.Alter(k.Heute)))) { var v = g.SelectMany(p => p.Kletterer.Verschleiss).GroupBy(d => d.Art + " " + d.Stufe).OrderBy(d => d.Key, StringComparer.Ordinal); aus.WriteLine($"{g.Key}|{g.Count()}|{g.Count(p => k.Leute.KannKlettern(p.Nummer) && k.Ruhm.Stand(p.Nummer) != Karrierestand.Rente)}|{g.Count(p => p.Kletterer.Verschleiss.Count > 0)}|{string.Join(", ", v.Select(d => d.Key + " " + d.Count()))}"); } aus.Flush();
        }
        aus.WriteLine("== Touren nach Alter: Teilnahmen, oben, tot, verschiedene Leute, schwerste geschaffte Stelle"); foreach (var (a, x) in touren) aus.WriteLine($"{a}|{x.Touren}|{x.Oben}|{x.Tot}|{x.Wer.Count}|{(x.Schwer.Count == 0 ? 0 : x.Schwer.Max())}|im Mittel {(x.Schwer.Count == 0 ? 0 : x.Schwer.Average()):0.0}");
    }
}
