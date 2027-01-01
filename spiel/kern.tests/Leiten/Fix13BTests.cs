using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using MountainMaster.Kern.AndereTeams;
using static MountainMaster.Tests.AndereTeams.TeamHilfe;

namespace MountainMaster.Tests.Leiten;

/// <summary>FIX-13 Teil B: was in der Expedition verschwand oder falsch zählte, und was der Spieler dort darf. Die Nummern sind die aus RED5_FUNDE.md.</summary>
public static class Fix13BTests
{
    private const BindingFlags Alles = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
    private static void Setze(object o, string was, object wert) => o.GetType().GetProperty(was, Alles)!.SetValue(o, wert);
    private static object? Ruf(object o, string was, params object?[] mit) => o.GetType().GetMethods(Alles).First(m => m.Name == was && m.GetParameters().Length == mit.Length).Invoke(o, mit);
    private static (double M, double R, double F) Alle(Expedition e, bool mitUnten = true) { double m = 0, r = 0, f = 0; foreach (var l in e.Lager.Skip(mitUnten ? 0 : 1).Concat(e.Abseits)) { m += l.MaterialKg + l.Depot.MaterialKg; r += l.Rationen + l.Depot.Rationen; f += l.Flaschen + l.Depot.Flaschen; } return (m, r, f); }
    private static void Gleichviel((double M, double R, double F) a, (double M, double R, double F) b, string was) { Ist.Wahr(Math.Abs(a.M - b.M) < .01 && Math.Abs(a.R - b.R) < .01 && Math.Abs(a.F - b.F) < .01, $"{was}: {a} und {b}"); }
    private static Routenplan Ohne(Expedition e, int lager, IExpeditionsberg berg)
    {
        var p = e.Plan; int n = lager - 1; T[] O<T>(IEnumerable<T> l) => l.Where((_, i) => i != n).ToArray(); var felder = O(e.Lager.Skip(1).Select(l => l.Feld)); int i = 0;
        return new(p with { Lager = O(p.Lager), Hoehen = O(p.Hoehen), Bedarf = O(p.Bedarf) }, berg, _ => felder[i++], 0, 0);
    }

    /// <summary>8: Wer die Route wechselt, verliert kein Lager. Was nicht auf der neuen Linie liegt, steht noch da und ist beim Zurückwechseln wieder dabei.</summary>
    [Pruefung]
    public static void Fund_8_Routenwechsel_loescht_nichts()
    {
        int mit = 0; for (int nr = 1; nr <= 12; nr++)
        {
            var (e, berg, _) = ExpeditionTests.Baue(nr, 12, 20); while (e.Stand == Expeditionsstand.Laeuft && e.NaechstesLager <= 3) e.Tag(); if (e.Stand != Expeditionsstand.Laeuft || e.Angriff is not null) continue;
            var vor = Alle(e); var alt = e.Plan; var felder = e.Lager.Skip(1).Select(l => l.Feld).ToArray(); var hohe = e.Lager.Select(l => l.Hoehe).ToArray(); var steht = e.Lager.Skip(1).Where(l => l.Steht).Select(l => l.Feld).ToArray(); var inhalt = e.Lager.Skip(1).ToDictionary(l => l.Feld, l => (l.MaterialKg, l.Rationen, l.Flaschen)); int oben = e.Da.Count(x => x.Wo >= 2);
            int i = 0; e.Umstellen(Ohne(e, 2, berg)); mit++; Gleichviel(vor, Alle(e), $"Lauf {nr}: nach dem Wechsel ist noch alles da"); Ist.Wahr(e.Abseits.Any(l => l.Feld == felder[1]), "das alte Lager steht noch"); Ist.Wahr(e.Da.All(x => x.Wo == 0 || e.Lager[x.Wo].Steht), "jeder ist in einem Lager, das steht");
            e.Umstellen(new(alt, berg, _ => felder[i++], 0, 0)); Ist.Gleich(0, e.Abseits.Count, "zurück auf der alten Linie"); foreach (var l in e.Lager.Skip(1)) Ist.Wahr(Math.Abs(inhalt[l.Feld].MaterialKg - l.MaterialKg) < .01 && Math.Abs(inhalt[l.Feld].Rationen - l.Rationen) < .01 && Math.Abs(inhalt[l.Feld].Flaschen - l.Flaschen) < .01, "mit demselben Inhalt"); Ist.Folge(steht, e.Lager.Skip(1).Where(l => l.Steht).Select(l => l.Feld).ToArray(), "dieselben Lager stehen");
        }
        Console.WriteLine($"       {mit} Wechsel"); Ist.Wahr(mit >= 6, "oft genug gewechselt");
    }

    /// <summary>41: Was unterwegs liegen blieb, ist beim Holen noch dasselbe: Essen bleibt Essen, Flaschen bleiben Flaschen.</summary>
    [Pruefung]
    public static void Fund_41_Das_Depot_behaelt_die_Sorten()
    {
        int liegt = 0; for (int nr = 1; nr <= 8; nr++)
        {
            var (e, _, _) = ExpeditionTests.Baue(nr, 12, 20); while (e.Stand == Expeditionsstand.Laeuft && e.NaechstesLager <= 2) e.Tag(); if (e.Stand != Expeditionsstand.Laeuft) continue; var l = e.Lager[2]; if (!l.Steht) continue;
            Setze(l, "Depot", (30.0, 40.0, 5.0)); var vor = Alle(e); double kg = (double)Ruf(e, "Kg", (30.0, 40.0, 5.0))!; Ruf(e, "Bringe", 2, kg, 1, kg); Gleichviel(vor, Alle(e), "beim Holen wird nichts zu etwas anderem"); Ist.Wahr(l.Depot == default, "das Depot ist leer"); liegt++;
            // Und was nicht ankommt, liegt nach Sorten da
            vor = Alle(e); Ruf(e, "Bringe", 2, 0.0, 1, 60.0); Gleichviel(vor, Alle(e), "was nicht ankommt, ist noch dasselbe");
        }
        Ist.Wahr(liegt >= 5, "oft genug geprüft");
    }

    /// <summary>57: Ein Lager weniger heißt nicht, dass alles darin weg ist.</summary>
    [Pruefung]
    public static void Fund_57_Ein_Lager_weniger_nimmt_nichts_mit()
    {
        int geprueft = 0; for (int nr = 1; nr <= 20 && geprueft < 5; nr++)
        {
            var (s, b, _) = ExpeditionTests.Baue(nr, 12, 20, spieler: 1); b.Weg = 25; while (s.Stand == Expeditionsstand.Laeuft && s.LagerFrage is null && s.TagNr < 40) s.Tag();
            if (s.LagerFrage is not { } f || f.Wege.FirstOrDefault(w => w.Art == MountainMaster.Kern.Leiten.Auswegart.WenigerLager) is not { } weg) continue; Setze(s.Lager[f.Lager], "Rationen", 50.0); Setze(s.Lager[f.Lager], "Flaschen", 5.0); Setze(s.Lager[f.Lager], "Depot", (20.0, 3.0, 1.0));
            var vor = Alle(s); s.Waehle(f.Lager, weg); Gleichviel(vor, Alle(s), "alles liegt jetzt im Lager darunter"); geprueft++;
        }
        Ist.Wahr(geprueft > 0, "es gab ein gestrichenes Lager");
    }

    /// <summary>5: Im Bericht steht die höchste Stelle, an der wirklich jemand war, nicht das höchste geplante oder aufgebaute Lager.</summary>
    [Pruefung]
    public static void Fund_5_Der_hoechste_Punkt_ist_betreten()
    {
        int ohneGipfel = 0, unterLager = 0; for (int nr = 1; nr <= 40; nr++)
        {
            var (e, _, _) = ExpeditionTests.Baue(nr, 8, 6, koennen: 5); var wirklich = e.Lager[0].Hoehe; while (e.Stand == Expeditionsstand.Laeuft && e.TagNr < (nr % 2 == 0 ? 75 : 30)) { e.Tag(); foreach (var x in e.Leute) wirklich = Math.Max(wirklich, x.WarOben ? e.Gipfelhoehe : e.Lager[Math.Min(x.Wo, e.Letztes)].Hoehe); }
            double h = e.Hoechstes.Hoehe; Ist.Wahr(h >= wirklich - 1, $"Lauf {nr}: geschlafen hat jemand auf {wirklich:0}, gezeigt wird {h:0}"); if (e.Gipfel.Count == 0) { ohneGipfel++; Ist.Wahr(h < e.Gipfelhoehe, "ohne Gipfel steht nicht die Gipfelhöhe da"); if (h < e.Lager[^1].Hoehe - 1) unterLager++; } else Ist.Wahr(h >= e.Gipfelhoehe - 1, "wer oben war, war oben");
        }
        Console.WriteLine($"       {ohneGipfel} ohne Gipfel, {unterLager} davon unter dem obersten Lager"); Ist.Wahr(ohneGipfel > 10 && unterLager > 0, "beides kommt vor");
    }

    /// <summary>9: Stehen mehrere an derselben Stelle an, kommt einer nach dem anderen dran. Vorher warteten ab zweien alle aufeinander.</summary>
    [Pruefung]
    public static void Fund_9_Die_Schlange_kommt_voran()
    {
        double laengste = 0; int wartende = 0, oben = 0, teams = 0; using var k = MountainMaster.Tests.AndereTeams.TeamHilfe.Kern();
        for (int i = 0; i < 8; i++)
        {
            k.Wuerfel.Seed($"schlange|{i}"); k.BaueWelt(1966, 9 + i); var tag = GuterTag(k, new DateOnly(1966, 7, 1).AddDays(i)); var x = k.BeginneMitAnderen(tag, false); var l = Enumerable.Range(0, 4).Select(n => k.LegeTeamAn(Leute(k, 2, 7, Neutral), Mittellegi, tag, will: Zielart.AlsErster, beginn: Um(tag, 3 + n * .05))).ToArray(); teams += 4;
            var seit = new Dictionary<Berggruppe, (int Stelle, DateTime Wann)>(); x.NachSchritt = (t, g) => { if (seit.TryGetValue(g, out var s) && s.Stelle == g.Stelle && !g.Abwaerts) laengste = Math.Max(laengste, (g.Jetzt - s.Wann).TotalHours); else seit[g] = (g.Stelle, g.Jetzt); };
            Bis(k, Um(tag, 30)); wartende += x.Gewartet; oben += l.Count(t => t.Tour!.Verlauf.Gipfel.Count > 0); k.BeendeMitAnderen();
        }
        Console.WriteLine($"       {wartende} mal gewartet, am längsten {laengste:0.0} h an einer Stelle, oben {oben} von {teams}"); Ist.Wahr(oben >= teams * .7, "die meisten kommen hinauf");
    }

    /// <summary>26 und 27: „Bis etwas passiert“ hält an, wenn jemand oben war, und weiß bei jedem Halt, um wen und um welches Lager es geht.</summary>
    [Pruefung]
    public static void Fund_26_Der_Gipfel_haelt_an()
    {
        int oben = 0, halte = 0, tote = 0, lager = 0; for (int nr = 1; nr <= 30; nr++)
        {
            var (e, _, _) = ExpeditionTests.Baue(nr, 12, 20, spieler: 2, gefahr: 2); var gesagt = new HashSet<int>(); while (e.Stand == Expeditionsstand.Laeuft)
            {
                var (g, tage) = e.Weiter(true); if (e.MitmachFrage is not null) e.AntworteMitmachen(Mitmachen.MachtMit); else if (tage == 0 && e.LagerFrage is null) { e.Tag(); foreach (var x in e.Leute.Where(x => x.WarOben)) gesagt.Add(x.Nummer); } if (e.LagerFrage is { } f) e.Waehle(f.Lager, f.Wege[0]); foreach (var w in g.Where(w => w is Haltegrund.Gipfel or Haltegrund.Todesfall or Haltegrund.JemandKrank or Haltegrund.GruppeZurueck)) Ist.Wahr(e.Haltangaben.TryGetValue(w, out var a) && a.Wer.Length > 0, $"{w} nennt, wen es betrifft"); if (g.Contains(Haltegrund.LagerWeg)) { lager++; Ist.Wahr(e.Haltangaben[Haltegrund.LagerWeg].Lager > 0, "und welches Lager"); }
                if (g.Contains(Haltegrund.Todesfall)) tote++; if (g.Contains(Haltegrund.Gipfel)) { halte++; gesagt.UnionWith(e.Haltangaben[Haltegrund.Gipfel].Wer); } if (e.Stand == Expeditionsstand.Laeuft && e.Funk) Ist.Wahr(e.Leute.Where(x => x.WarOben && !x.M.Spieler).All(x => gesagt.Contains(x.Nummer)), $"Lauf {nr}: über einen Gipfel wird nicht hinweggespult");
            }
            oben += e.Leute.Count(x => x.WarOben);
        }
        Console.WriteLine($"       {oben} oben, {halte} mal angehalten, {tote} Todesfälle, {lager} Lager weg"); Ist.Wahr(halte > 5 && tote > 0 && lager > 0, "alles kommt vor");
    }
}
