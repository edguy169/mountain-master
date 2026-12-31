using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.Welt;

/// <summary>Der Kalender der Erdbeben (LAWINEN, L1).</summary>
public static class ErdbebenTests
{
    private static Erdbeben Neu(long saat) => Erdbeben.Aus(JahrTests.Daten, saat);
    private static readonly DateOnly Von = new(1963, 1, 1), Bis = new(2062, 12, 31);

    [Pruefung]
    public static void Gleiche_Saat_gleiche_Beben_egal_wonach_man_zuerst_fragt()
    {
        var a = Neu(7); var b = Neu(7); var ganz = a.Zwischen("HIMALAYA_CENTRAL_E", Von, Bis); var stueck = new List<Beben>(); for (var t = Bis; t >= Von; t = t.AddDays(-1)) stueck.InsertRange(0, b.Zwischen("HIMALAYA_CENTRAL_E", t, t));
        Ist.Gleich(string.Join(";", ganz), string.Join(";", stueck), "am Stück und Tag für Tag rückwärts"); Ist.Wahr(ganz.Count > 3, "in hundert Jahren bebt es öfter"); Ist.Wahr(string.Join(";", Neu(8).Zwischen("HIMALAYA_CENTRAL_E", Von, Bis)) != string.Join(";", ganz), "eine andere Welt hat andere"); Ist.Wahr(string.Join(";", a.Zwischen("HIMALAYA_WEST", Von, Bis).Select(x => x.Tag)) != string.Join(";", ganz.Select(x => x.Tag)), "eine andere Gegend auch");
    }

    [Pruefung]
    public static void So_oft_wie_in_den_Daten()
    {
        // Je Gruppe viele Welten, zusammen weit über 5.000 Jahre, damit auch die seltenen starken auf ein Zehntel stimmen
        foreach (var (gruppe, stark, mittel, welten) in new[] { ("hoch", 60.0, 12.0, 15), ("mittel", 200.0, 40.0, 50) })
        {
            double jahre = 0, s = 0, m = 0; var nach = new List<double>(); var stunden = new int[24]; var monate = new int[13]; for (int saat = 1; saat <= welten; saat++) { var e = Neu(saat); foreach (string l in e.Lagen.Where(l => e.GruppeVon(l) == gruppe)) { jahre += 100; Beben? letztes = null; foreach (var x in e.Zwischen(l, Von, Bis)) { if (x.Nachbeben) { Ist.Gleich(Bebenstaerke.Mittel, x.Staerke, "Nachbeben sind mittel"); if (letztes is { } v) nach.Add(x.Tag.DayNumber + x.Uhr / 24 - v.Tag.DayNumber - v.Uhr / 24); } else { stunden[(int)x.Uhr]++; monate[x.Tag.Month]++; if (x.Staerke == Bebenstaerke.Stark) { s++; letztes = x; } else m++; } } } }
            Ist.Wahr(Math.Abs(jahre / s / stark - 1) < .1, $"{gruppe}: stark alle {jahre / s:0} Jahre"); Ist.Wahr(Math.Abs(jahre / m / mittel - 1) < .1, $"{gruppe}: mittel alle {jahre / m:0.0} Jahre"); Ist.Wahr(Math.Abs(nach.Count / s - 3) < .1, $"drei Nachbeben, {nach.Count / s:0.00}"); Ist.Wahr(nach.All(x => x is > 0 and <= 17.0001) && nach.Max() > 15 && nach.Min() < 2, "in den 17 Tagen danach"); Ist.Wahr(stunden.All(x => x > 0) && monate.Skip(1).All(x => x > 0), "zu jeder Stunde, auch nachts, und in jedem Monat");
        }
    }

    [Pruefung]
    public static void In_ruhigen_Gegenden_nie_und_jede_Gegend_hat_ihre_Gruppe()
    {
        var w = new Wetter(JahrTests.Daten["wetter"], 1); var lagen = w.Zonen.Select(z => w.Zone(z).Lage).Distinct().Order(StringComparer.Ordinal).ToArray(); var e = Neu(3); Ist.Gleich(string.Join(",", lagen), string.Join(",", e.Lagen.Order(StringComparer.Ordinal)), "jede Großwetterlage genau einmal");
        foreach (string l in lagen.Where(l => e.GruppeVon(l) == "keine")) Ist.Gleich(0, e.Zwischen(l, Von, new DateOnly(6962, 12, 31)).Count, l); Ist.Gleich("keine", e.GruppeVon("ALPS_CENTRAL"), "die übrigen Alpen"); Ist.Gleich("mittel", e.GruppeVon("ALPS_SOUTHEAST"), "Südostalpen"); Ist.Gleich("hoch", e.GruppeVon("KARAKORAM_CENTRAL"), "Karakorum");
    }

    [Pruefung]
    public static void Nachbeben_reichen_ins_neue_Jahr()
    {
        for (int saat = 1; saat < 4000; saat++) { var e = Neu(saat); foreach (var x in e.Zwischen("JAPAN", new(1963, 12, 20), new(1963, 12, 31))) if (x.Staerke == Bebenstaerke.Stark && e.Zwischen("JAPAN", new(1964, 1, 1), new(1964, 1, 17)).Any(n => n.Nachbeben)) { Ist.Gleich(3, e.Zwischen("JAPAN", x.Tag, x.Tag.AddDays(18)).Count(n => n.Nachbeben), "alle drei"); return; } }
        throw new PruefungFehlt("kein starkes Beben Ende Dezember gefunden");
    }
}
