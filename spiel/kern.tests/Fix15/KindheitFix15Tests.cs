using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere.Leute;
using MountainMaster.Kern.Seiten;

namespace MountainMaster.Tests.Fix15;

/// <summary>FIX-15 A, die Punkte zur Kindheit, über die echten Seiten gespielt.</summary>
public static class KindheitFix15Tests
{
    private static int Antworten(GanzeKindheit g) => g.Werte["antworten"]!.AsArray().Count;
    private static void Antwort(GanzeKindheit g, int nr) => g.Klick("antwort", ("nr", nr));

    /// <summary>F04: Der selbst gesetzte Plan gilt schon für das Jahr von 13 auf 14.</summary>
    [Pruefung] public static void Der_eigene_Trainingsplan_zaehlt_sofort()
    {
        (double Fels, double Eis) Nach(string zeile)
        {
            using var g = new GanzeKindheit(1, true, null, "de"); g.Spiele("Bayern", touren: false, bis: "wochenplan"); var k = g.Kern.Kindheit!;
            for (int i = 0; i < 12; i++) g.Klick("zeile_aendern", ("zeile", zeile), ("richtung", 1));
            Antwort(g, 0); Ist.Gleich(14, k.Alter, "ein Jahr weiter"); Ist.Gleich(12.0, k.Training.Sum(), "der Plan bleibt stehen");
            return (k.Koennen(Faehigkeit.Fels), k.Koennen(Faehigkeit.Eis));
        }
        var fels = Nach("fels"); var eis = Nach("eis");
        Ist.Wahr(fels.Fels > eis.Fels && eis.Eis > fels.Eis, $"mit 14 ist es egal, was man trainiert hat: nur Fels {fels.Fels:0.00}/{fels.Eis:0.00}, nur Eis {eis.Fels:0.00}/{eis.Eis:0.00}");
    }

    /// <summary>F05: Vor „jeden freien Tag, das Schwerste, allein“ warnt der Mentor und fragt noch einmal. Alles andere geht wie vorher.</summary>
    [Pruefung] public static void Vor_der_gefaehrlichsten_Wahl_warnt_der_Mentor()
    {
        foreach (var (nochmal, sprache) in new[] { (false, "de"), (true, "en") })
        {
            using var g = new GanzeKindheit(1, true, null, sprache); g.Spiele("Bayern", touren: false, bis: "wie_oft_15"); var k = g.Kern.Kindheit!; Ist.Wahr(k.Freund != 0, "der Freund lebt");
            Antwort(g, 2); Antwort(g, 2); Ist.Gleich("mit_wem_15", k.Jetzt!.Kennung, "vor der letzten Frage");
            Antwort(g, 1); Ist.Gleich(15, k.Alter, "noch ist nichts geschehen"); Ist.Gleich("mit_wem_15", k.Jetzt!.Kennung, "er fragt noch einmal");
            string text = g.Werte["text"]!.ToJsonString(); Ist.Wahr(text.Contains(g.Kern.Kartei[k.Mentor].Vorname, StringComparison.Ordinal), "der Mentor warnt: " + text); Ist.Gleich(2, Antworten(g), "trotzdem oder neu");
            if (nochmal) { Antwort(g, 1); Ist.Gleich("wie_oft_15", k.Jetzt!.Kennung, "zurück zur ersten Frage"); Ist.Gleich(3, Antworten(g), "wie oft"); }
            else { Antwort(g, 0); Ist.Wahr(k.Stand == Kindheitsstand.Gestorben || k.Alter == 16, "er bleibt dabei"); }
        }
        // Wer anders wählt, wird nicht gefragt
        foreach (var (oft, schwer, wem) in new[] { (2, 2, 0), (2, 1, 1), (1, 2, 1) })
        {
            using var g = new GanzeKindheit(1, true, null, "de"); g.Spiele("Bayern", touren: false, bis: "wie_oft_15"); var k = g.Kern.Kindheit!;
            Antwort(g, oft); Antwort(g, schwer); Antwort(g, wem); Ist.Wahr(k.Stand == Kindheitsstand.Gestorben || k.Jetzt!.Kennung != "mit_wem_15", $"ohne Warnung weiter bei {oft} {schwer} {wem}");
        }
    }

    /// <summary>F06: In Kalifornien kommt mit 13 zuerst die Tour mit Haken, dann die Eistour (P188). Anderswo gibt es nur die Eistour.</summary>
    [Pruefung] public static void In_Kalifornien_gibt_es_mit_13_die_Hakentour()
    {
        foreach (string region in new[] { "Kalifornien", "Bayern" })
        {
            using var g = new GanzeKindheit(2, true, null, region == "Bayern" ? "de" : "en") { Nur = "13", Stark = true }; var touren = new List<string>();
            g.Gesehen = x => { if (x.Kern.Kindheit?.Lehrtour is { Plan.Id: var id } && (touren.Count == 0 || touren[^1] != id)) touren.Add(id); };
            g.Spiele(region, bis: "wochenplan");
            Ist.Gleich(region == "Kalifornien" ? "13h 13" : "13", string.Join(' ', touren), region);
            if (region != "Kalifornien") continue;
            foreach (string knopf in new[] { "berg/13h_haken_klang", "berg/13h_leiter_steigen", "berg/13h_heraus_mit", "berg/13_steigeisen_anziehen" }) Ist.Wahr(g.Gemacht.Contains(knopf), "nicht gemacht: " + knopf + " | " + string.Join(", ", g.Gemacht.Where(m => m.StartsWith("berg/13"))));
            Ist.Wahr(g.Kern.Kindheit!.Gelernt.Contains("haken_schlagen"), "einen Haken geschlagen");
        }
    }

    /// <summary>F07: Auf der ersten Tour kann man sagen, dass man heim will.</summary>
    [Pruefung] public static void Mit_sieben_kann_man_umkehren()
    {
        using var g = new GanzeKindheit(1, true, null, "de") { Nur = "7" }; g.Will.Add("7_muede_heim"); g.Spiele("Bayern", bis: "wald");
        Ist.Wahr(g.Gemacht.Contains("berg/7_muede_heim"), "der Knopf fehlt"); Ist.Wahr(g.Gemacht.Contains("berg/7_umgedreht_ende"), "danach: " + string.Join(", ", g.Gemacht.Where(m => m.StartsWith("berg/7"))));
        Ist.Wahr(!g.Gemacht.Any(m => m.StartsWith("berg/7_oben")), "umgekehrt und trotzdem oben");
    }

    /// <summary>F08: Wer ihn mit einer großen Route überrascht, hört es beim Treffen.</summary>
    [Pruefung] public static void Beim_Treffen_sagt_er_dass_er_staunt()
    {
        foreach (bool gross in new[] { true, false })
        {
            using var g = new GanzeKindheit(2, true, null, "de") { Stark = true }; g.Spiele("Bayern", touren: false, bis: "wie_oft_15"); var k = g.Kern.Kindheit!;
            if (gross) k.EigeneTour(Array.Empty<MountainMaster.Kern.Karriere.Fern.Lernstoff>(), 0, 0, 200);
            for (int i = 0; i < 12 && k.Jetzt is { } s && !s.Kennung.StartsWith("treffen"); i++) k.Antworte(s.Vorschlag);
            Ist.Wahr(k.Jetzt!.Kennung.StartsWith("treffen"), "beim Treffen angekommen"); Ist.Gleich(gross, k.Jetzt.Text.Any(t => t.Schluessel == "karriere_leute.treffen_staunt"), "er staunt");
        }
    }

    /// <summary>F09: Der Freund steht im Wochenplan, und eingetragen lernt er mehr.</summary>
    [Pruefung] public static void Der_Freund_trainiert_mit_wenn_man_ihn_eintraegt()
    {
        double Nach(bool mit)
        {
            using var g = new GanzeKindheit(1, true, null, "de"); g.Spiele("Bayern", touren: false, bis: "wochenplan"); var k = g.Kern.Kindheit!; Ist.Wahr(k.Freund != 0, "der Freund lebt");
            Ist.Wahr(g.Werte["plan"]!.AsArray().Any(z => z!["id"]!.GetValue<string>() == "freund"), "keine Zeile für den Freund");
            if (mit) g.Klick("zeile_aendern", ("zeile", "freund"), ("richtung", 1));
            for (int i = 0; i < k.FreieTageImMonat; i++) g.Klick("zeile_aendern", ("zeile", "fels"), ("richtung", 1));
            for (int i = 0; i < 8 && k.Jetzt is { } s; i++) { if (i == 0) Antwort(g, 0); else k.Antworte(s.Vorschlag); }
            return k.KoennenFreund(Faehigkeit.Fels);
        }
        double ohne = Nach(false), dabei = Nach(true); Ist.Wahr(dabei > ohne + .05, $"der Freund lernt gleich viel: {ohne:0.00} und {dabei:0.00}");
    }

    /// <summary>F20: Wozu die Runden zum Anpassen gut sind, steht beim Plan nur bis zur ersten Expedition.</summary>
    [Pruefung] public static void Die_Runden_werden_einmal_erklaert()
    {
        using var t = new GanzeTour(3); Spieltest.Stufe = "Elite"; try { Spieltest.StelleEin(t, Spieltest.Plaene["everest"] with { Monat = 4, Leute = 4, Stil = "Siege" }); } finally { Spieltest.Stufe = null; }
        t.Klick("los"); for (int i = 0; i < 5 && (t.Drueber ?? t.Seite) == Seitennamen.Frage; i++) t.Klick("antwort", ("nr", 0));
        bool Steht() { t.Zeig(Seitennamen.Planung); return t.Werte["zeilen"]!.AsArray().Any(z => z!["id"]!.GetValue<string>() == "runden"); }
        Ist.Wahr(Steht(), "vor der ersten Expedition fehlt die Erklärung");
        object werte = t.Kern.Werte; var z = werte.GetType().GetField("_z", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(werte)!; z.GetType().GetProperty("ExpeditionGemacht")!.SetValue(z, true);
        Ist.Wahr(!Steht(), "wer schon einmal dort war, liest sie noch");
    }

    /// <summary>F21: Bei eigenen Touren warnt der Mentor beim Packen auch vor Lawinen, Eisschlag und Steinschlag.</summary>
    [Pruefung] public static void Der_Mentor_warnt_vor_Lawine_und_Steinschlag()
    {
        var gehoert = new List<string>();
        foreach (string region in new[] { "Schweiz", "Französische Alpen" })
        {
            using var g = new GanzeKindheit(1, true, null, "de"); g.Spiele(region, touren: false, bis: "wie_oft_15"); g.Klick("eigene");
            var warnungen = new[] { "lawine", "eis", "stein" }.Select(x => g.Kern.Texte.Hole("karriere_kindheit.rat_" + x)).ToArray();
            for (int i = 0; i < 12 && gehoert.Count == 0; i++)
            {
                g.Klick("zeile_aendern", ("zeile", "berg"), ("richtung", 1)); g.Klick("weiter"); string text = g.Lehre?["text"]?.GetValue<string>() ?? "";
                if (warnungen.Contains(text)) gehoert.Add(text); g.Klick("zurueck");
            }
            if (gehoert.Count > 0) break;
        }
        Ist.Wahr(gehoert.Count > 0, "bei keinem Berg ein Wort zu Lawine, Eis oder Stein");
    }

    /// <summary>Der Knopf auf der Startseite: Die Kindheit geht ohne World Mode und endet dann wieder auf der Startseite.</summary>
    [Pruefung] public static void Die_Kindheit_hat_einen_eigenen_Knopf()
    {
        using var g = new GanzeKindheit(1, true, null, "de"); Ist.Gleich(false, g.Werte["karriere"]!.GetValue<bool>(), "der World Mode bleibt zu");
        g.Klick("kindheit"); Ist.Gleich(Seitennamen.Heimat, g.Seite, "man baut den Jungen"); g.Klick("zurueck"); Ist.Gleich(Seitennamen.Start, g.Seite, "Back führt zum Start");
        g.Klick("kindheit"); while (g.Seite != Seitennamen.Kindheit) g.Klick("weiter");
        for (int i = 0; i < 400 && g.Seite == Seitennamen.Kindheit; i++) { if (g.Werte["geht"]?.GetValue<bool>() == false && g.Werte["plan"]!.AsArray().Count > 0) g.Klick("zeile_aendern", ("zeile", "fels"), ("richtung", 1)); Antwort(g, g.Werte["tour"]?.GetValue<bool>() == true ? Antworten(g) - 1 : 0); }
        Ist.Gleich(Seitennamen.Start, g.Seite, "nach dem letzten Blatt ist man wieder am Start "); Ist.Wahr(g.Kern.Karrierewelt is null && g.Kern.Kindheit is null, "keine Welt, keine offene Kindheit");
    }
}
