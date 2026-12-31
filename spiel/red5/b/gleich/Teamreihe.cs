using MountainMaster.Kern;
using MountainMaster.Kern.AndereTeams;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Tests;
using MountainMaster.Tests.AndereTeams;

// Dieselben Teams, nur in anderer Reihenfolge angelegt: wer zuerst in der Liste steht, darf dadurch nicht besser oder schlechter abschneiden.
static class TeamReihe
{
    // Wie lange steht eine Gruppe höchstens an derselben Stelle (nur an engen Stellen zählt das Warten)?
    private sealed class Warte { public Dictionary<Berggruppe, (int Stelle, Weg Weg, DateTime Seit)> Seit = new(); public Dictionary<Berggruppe, int> Mal = new(); public Dictionary<Berggruppe, double> Laengstens = new(); }
    private static Warte Haenge(Gemeinschaft x)
    {
        var w = new Warte(); int vor = 0;
        x.NachSchritt = (t, g) =>
        {
            bool gewartet = x.Gewartet > vor; vor = x.Gewartet;
            if (!w.Seit.TryGetValue(g, out var v) || v.Stelle != g.Stelle || !ReferenceEquals(v.Weg, g.Weg)) { w.Seit[g] = (g.Stelle, g.Weg, g.Jetzt); w.Mal[g] = 0; return; }
            if (gewartet) w.Mal[g] = w.Mal.GetValueOrDefault(g) + 1;
            if (w.Mal.GetValueOrDefault(g) >= 3) w.Laengstens[g] = Math.Max(w.Laengstens.GetValueOrDefault(g), (g.Jetzt - v.Seit).TotalHours);
        };
        return w;
    }

    public static void Zahl(int saaten, string route, int stufe)
    {
        var r = route == "Nordwand" ? TeamHilfe.Nordwand : route == "Mittellegi" ? TeamHilfe.Mittellegi : TeamHilfe.Westflanke;
        foreach (var abstand in new[] { 0.0, 0.33, 1.0 })
            for (int n = 1; n <= 4; n++)
            {
                int gruppen = 0, oben = 0, haengt = 0;
                for (int i = 0; i < saaten; i++)
                {
                    using var k = TeamHilfe.Kern(1966, 9 + i); var tag = TeamHilfe.GuterTag(k, new DateOnly(1966, 7, 1).AddDays(i % 40)); var x = k.BeginneMitAnderen(tag, false); var w = Haenge(x);
                    var teams = Enumerable.Range(0, n).Select(t => k.LegeTeamAn(TeamHilfe.Leute(k, 2, stufe, TeamHilfe.Neutral), r, tag, beginn: TeamHilfe.Um(tag, 3 + t * abstand))).ToArray();
                    TeamHilfe.Bis(k, TeamHilfe.Um(tag, 96));
                    foreach (var t in teams) { gruppen++; if (t.Tour.Gruppen.Any(g => g.WarOben)) oben++; if (t.Tour.Gruppen.Any(g => w.Laengstens.GetValueOrDefault(g) >= 6)) haengt++; }
                    k.BeendeMitAnderen();
                }
                Console.WriteLine($"{route}, Abstand {abstand * 60:0} min, {n} Teams: {gruppen} Gruppen, oben {oben}, mehr als 6 Stunden auf derselben Stelle gewartet {haengt}");
            }
    }

    // So wie das Spiel die anderen selbst hinschickt
    public static void Spiel(int saaten, string gegend, int jahr, int monat)
    {
        int gruppen = 0, haengt = 0, tage = 0, mitStau = 0; double max = 0;
        for (int i = 0; i < saaten; i++)
        {
            using var k = TeamHilfe.Kern(jahr, 9 + i, gegend); var tag = new DateOnly(jahr, monat, 1); var x = k.BeginneMitAnderen(tag); var w = Haenge(x);
            for (int d = 0; d < 20; d++) { TeamHilfe.Bis(k, TeamHilfe.Um(x.Heute, 24)); k.NeuerTagAmBerg(x.Heute.AddDays(1)); }
            gruppen += w.Seit.Count; int h = w.Laengstens.Count(p => p.Value >= 6); haengt += h; if (h > 0) mitStau++; if (w.Laengstens.Count > 0) max = Math.Max(max, w.Laengstens.Values.Max());
            k.BeendeMitAnderen();
        }
        Console.WriteLine($"{gegend} {jahr} Monat {monat}: {saaten} Welten je 20 Tage, {gruppen} Gruppen unterwegs, davon mehr als 6 Stunden auf derselben Stelle gewartet {haengt}, Welten mit so einem Stau {mitStau}, längstes Warten {max:0.0} Stunden");
    }

    // Der Spieler geht zusammen mit anderen los
    public static void Spieler(int saaten, string route, double spaeter = 0)
    {
        var r = route == "Nordwand" ? TeamHilfe.Nordwand : route == "Mittellegi" ? TeamHilfe.Mittellegi : TeamHilfe.Westflanke;
        for (int n = 0; n <= 3; n++)
        {
            int oben = 0, haengt = 0;
            for (int i = 0; i < saaten; i++)
            {
                using var k = TeamHilfe.Kern(1966, 9 + i); var tag = TeamHilfe.GuterTag(k, new DateOnly(1966, 7, 1).AddDays(i % 40)); var sp = TeamHilfe.Spieler(k, r, tag, 3 + spaeter); var x = k.BeginneMitAnderen(tag, false); var w = Haenge(x);
                for (int t = 0; t < n; t++) k.LegeTeamAn(TeamHilfe.Leute(k, 2, 7, TeamHilfe.Neutral), r, tag, beginn: TeamHilfe.Um(tag, 3));
                TeamHilfe.Bis(k, TeamHilfe.Um(tag, 96));
                if (sp.Gruppen.Any(g => g.WarOben)) oben++; if (sp.Gruppen.Any(g => w.Laengstens.GetValueOrDefault(g) >= 6)) haengt++;
                k.BeendeMitAnderen();
            }
            Console.WriteLine($"{route}: Spieler und {n} andere Teams, Spieler {spaeter * 60:0} Minuten nach ihnen, {saaten} Tage: Spieler oben {oben}, Spieler mehr als 6 Stunden auf derselben Stelle gewartet {haengt}");
        }
    }

    // Der Weg aus dem Spiel (SpielwerteTour.cs:44): BeginneMitAnderen, dann LegeTeamAn ohne Startzeit
    public static void Menue(int saaten, string route)
    {
        var r = route == "Nordwand" ? TeamHilfe.Nordwand : route == "Mittellegi" ? TeamHilfe.Mittellegi : TeamHilfe.Westflanke;
        foreach (var stufen in new[] { new[] { 7, 7 }, new[] { 7, 7, 7 }, new[] { 5, 6, 7 }, new[] { 6, 7, 8 } })
        {
            int gruppen = 0, oben = 0, haengt = 0; var zeiten = "";
            for (int i = 0; i < saaten; i++)
            {
                using var k = TeamHilfe.Kern(1966, 9 + i); var tag = TeamHilfe.GuterTag(k, new DateOnly(1966, 7, 1).AddDays(i % 40)); var x = k.BeginneMitAnderen(tag, false); var w = Haenge(x);
                var teams = stufen.Select(st => k.LegeTeamAn(TeamHilfe.Leute(k, 2, st, TeamHilfe.Neutral), r, tag)).ToArray();
                if (i == 0) zeiten = string.Join(", ", teams.Select(t => t.Tour.Gruppen[0].Beginn.ToString("HH:mm")));
                TeamHilfe.Bis(k, TeamHilfe.Um(tag, 96));
                foreach (var t in teams) { gruppen++; if (t.Tour.Gruppen.Any(g => g.WarOben)) oben++; if (t.Tour.Gruppen.Any(g => w.Laengstens.GetValueOrDefault(g) >= 6)) haengt++; }
                k.BeendeMitAnderen();
            }
            Console.WriteLine($"{route}, Stärke {string.Join("/", stufen)}, Start wie im Spiel (Tag 1: {zeiten}): {gruppen} Gruppen, oben {oben}, mehr als 6 Stunden auf derselben Stelle gewartet {haengt}");
        }
    }

    public static void Spur(int i, string route, int stufe, int zahl)
    {
        var r = route == "Nordwand" ? TeamHilfe.Nordwand : route == "Mittellegi" ? TeamHilfe.Mittellegi : TeamHilfe.Westflanke;
        using var k = TeamHilfe.Kern(1966, 9 + i); var tag = TeamHilfe.GuterTag(k, new DateOnly(1966, 7, 1).AddDays(i % 40)); var x = k.BeginneMitAnderen(tag, false);
        var leute = Enumerable.Range(0, 4).Select(_ => TeamHilfe.Leute(k, 2, stufe, TeamHilfe.Neutral)).ToArray();
        var teams = Enumerable.Range(0, zahl).Select(t => k.LegeTeamAn(leute[t], r, tag, beginn: TeamHilfe.Um(tag, 3))).ToArray();
        var war = new Dictionary<Berggruppe, (bool Ab, int Stelle, DateTime Um)>();
        if (Environment.GetEnvironmentVariable("SCHRITTE") is { } nur) x.NachSchritt = (t, g) =>
        {
            war.TryGetValue(g, out var v);
            if (t.Nr == int.Parse(nur) && (g.Abwaerts != v.Ab || g.Stelle != v.Stelle || g.Jetzt != v.Um)) Console.WriteLine($"  {g.Jetzt:dd.MM. HH:mm} Stelle {v.Stelle}->{g.Stelle} {(g.Abwaerts ? "ab" : "auf")} von {g.Weg.Stellen.Count} Stand {g.Stand} Zelt {g.Zelt} Umkehrzeit {g.Umkehrzeit:dd.MM. HH:mm} Kraft {string.Join("/", g.Leute.Select(l => $"{l.Koerper.Energie:0}"))} Hütte {g.Naechste?.Klettern}");
            war[g] = (g.Abwaerts, g.Stelle, g.Jetzt);
        };
        TeamHilfe.Bis(k, TeamHilfe.Um(tag, 96));
        Console.WriteLine($"Tag {tag}, gewartet {x.Gewartet}, vorgelassen {x.Vorgelassen}");
        foreach (var t in teams) foreach (var g in t.Tour.Gruppen)
            Console.WriteLine($"Team {t.Nr}: oben {g.WarOben} {g.ObenUm:dd.MM. HH:mm} Stand {g.Stand} Ende {g.Jetzt:dd.MM. HH:mm} Stelle {g.Stelle}: " + string.Join(", ", t.Tour.Ereignisse.Select(e => $"{e.Uhr:0.0} {e.Kennung.Replace("berg.", "")}").Take(14)));
    }
    public static void Lauf(int zahl, string route, int stufe)
    {
        var r = route == "Nordwand" ? TeamHilfe.Nordwand : route == "Mittellegi" ? TeamHilfe.Mittellegi : TeamHilfe.Westflanke;
        const int N = 4; var platz = new double[N, 3]; var team = new double[2, N, 3]; int n = 0, anders = 0;
        for (int i = 0; i < zahl; i++)
        {
            var erg = new (bool Oben, int Tote, double Std)[2][];
            for (int reihe = 0; reihe < 2; reihe++)
            {
                using var k = TeamHilfe.Kern(1966, 9 + i); var tag = TeamHilfe.GuterTag(k, new DateOnly(1966, 7, 1).AddDays(i % 40)); var x = k.BeginneMitAnderen(tag, false);
                var leute = Enumerable.Range(0, N).Select(_ => TeamHilfe.Leute(k, 2, stufe, TeamHilfe.Neutral)).ToArray();
                var teams = new Team[N]; foreach (int t in reihe == 0 ? Enumerable.Range(0, N) : Enumerable.Range(0, N).Reverse()) teams[t] = k.LegeTeamAn(leute[t], r, tag, beginn: TeamHilfe.Um(tag, 3));
                TeamHilfe.Bis(k, TeamHilfe.Um(tag, 96));
                erg[reihe] = teams.Select(t => { var gr = t.Tour!.Gruppen; return (gr.Any(g => g.WarOben), t.Leute.Count(l => !l.Lebt), (gr.Max(g => g.Jetzt) - TeamHilfe.Um(tag, 3)).TotalHours); }).ToArray();
                for (int t = 0; t < N; t++) { int p = reihe == 0 ? t : N - 1 - t; platz[p, 0] += erg[reihe][t].Oben ? 1 : 0; platz[p, 1] += erg[reihe][t].Tote; platz[p, 2] += erg[reihe][t].Std; }
                k.BeendeMitAnderen();
            }
            n++; if (!erg[0].SequenceEqual(erg[1])) anders++;
        }
        Console.WriteLine($"{route} Stufe {stufe}: {n} Tage mit {N} Teams zweimal, anderes Ergebnis an {anders} Tagen. Nach Platz in der Liste (Gipfel/Tote/Stunden im Mittel): " + string.Join(" | ", Enumerable.Range(0, N).Select(p => $"{p + 1}. {platz[p, 0]}/{platz[p, 1]}/{platz[p, 2] / (2 * n):0.0}")));
    }
}
