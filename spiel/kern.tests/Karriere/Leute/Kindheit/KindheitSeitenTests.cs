using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Karriere.Leute;
using MountainMaster.Kern.Seiten;

namespace MountainMaster.Tests.Karriere.Leute;

/// <summary>Die Kindheit als Tutorial, ganz über die Oberfläche gespielt (WM-KIND). Alles geht über dieselben Nachrichten, die auch die echten Seiten schicken.</summary>
public static class KindheitSeitenTests
{
    private static readonly string[] Regionen = { "Bayern", "Österreich", "Schweiz", "Norditalien", "Französische Alpen", "Rockies", "Kalifornien" };

    /// <summary>Die Spalte „Was man danach einmal gemacht hat" (P188) und der Knopf, mit dem man es wirklich gemacht hat: Seite, Tour, Lektion, Antwort.</summary>
    private static readonly (string Was, string[] Knoepfe)[] Einmal =
    {
        ("Karte drehen", new[] { "berg/gedreht" }), ("losgehen", new[] { "berg/7_karte_los" }), ("Tempo wählen", new[] { "berg/7_tempo_langsam" }), ("Pause machen", new[] { "berg/7_muede_pause" }), ("essen", new[] { "berg/7_essen_essen" }), ("trinken", new[] { "berg/7_trinken_trinken" }),
        ("anseilen", new[] { "berg/9_knoten_achter" }), ("sichern", new[] { "berg/9_sichern_festhalten" }), ("klettern", new[] { "berg/9_klettern_los" }), ("ins Seil fallen", new[] { "berg/9_sturz_loslassen" }), ("abseilen", new[] { "berg/9_oben_abseilen" }),
        ("Wetter lesen und Aufbruchszeit wählen", new[] { "expedition/11_wetter_um5" }), ("vor dem Gewitter umkehren", new[] { "berg/11_wolken_umkehren" }),
        ("dieselbe Stelle frei", new[] { "berg/12_frei_versuchen" }), ("und mit Haken", new[] { "berg/12_haken_leiter" }), ("Standplatz bauen", new[] { "berg/12_stand_zwei" }), ("Steinschlag ausweichen", new[] { "berg/12_steine_wand" }), ("durch Abseilen zurück", new[] { "berg/12_oben_abseilen" }),
        ("Steigeisen und Pickel", new[] { "berg/13_steigeisen_anziehen" }), ("am Seil über den Gletscher", new[] { "berg/13_seil_abstand" }), ("jemanden aus der Spalte holen", new[] { "berg/13_spalte_halten", "berg/13_rettung_flaschenzug" }), ("Lawinenhang erkennen", new[] { "berg/13_lawine_umgehen" }), ("Wochenplan", new[] { "kindheit/wochenplan" }),
        ("Berg und Route aussuchen", new[] { "ziel/route" }), ("Packliste", new[] { "packliste/verschieben", "packliste/los" }), ("vorsteigen", new[] { "berg/14_vorstieg_ich" }), ("Nebel", new[] { "berg/14_nebel_karte" }), ("Verletzten versorgen", new[] { "berg/14_hand_verbinden" }),
        ("den Weg neu zeichnen", new[] { "berg/14_band_zeichnen", "linie/loeschen", "linie/gezeichnet", "linie/neue Linie" }),
        ("Schlafhöhe wählen", new[] { "expedition/15_schlafen_unten" }), ("Kopfweh erkennen", new[] { "berg/15_kopfweh_hoehe" }), ("warten und trinken", new[] { "berg/15_warten_warten" }), ("absteigen", new[] { "berg/15_oben_hinunter" }),
    };
    private static readonly string[] NurAlpen = { "berg/14_nacht_biwak" }, NurKalifornien = { "berg/14_saecke_nachziehen", "berg/14_wandnacht_anbinden" };

    [Pruefung]
    public static void Alle_sieben_Regionen_von_4_bis_18_mit_jeder_festen_Tour_und_jedem_Knopf()
    {
        var ohne = new List<string>();
        for (int i = 0; i < Regionen.Length; i++) for (int versuch = 0; ; versuch++)
        {
            Ist.Wahr(versuch < 6, Regionen[i] + ": auf eigenen Touren immer gestorben");
            // Er übt viel und hat Talent, sonst gibt es mit 16 keine Prüfung und mit 17 keine große Tour
            using var g = new GanzeKindheit(i + 7 * versuch, true, null, i % 2 == 0 ? "de" : "en") { Stark = true, EigeneHoechstens = 2 }; try { g.Spiele(Regionen[i]); } catch (PruefungFaelltAus e) { ohne.Add(e.Message); break; } var k = g.Kern.Kindheit!; if (k.Stand == Kindheitsstand.Gestorben) { Console.WriteLine("  " + Regionen[i] + ": auf einer eigenen Tour gestorben, noch einmal"); continue; }
            foreach (var (was, knoepfe) in Einmal) foreach (string knopf in knoepfe) Ist.Wahr(g.Gemacht.Contains(knopf), $"{Regionen[i]}: {was} wurde nicht mit dem echten Knopf gemacht ({knopf})");
            foreach (string knopf in Regionen[i] == "Kalifornien" ? NurKalifornien : NurAlpen) Ist.Wahr(g.Gemacht.Contains(knopf), $"{Regionen[i]}: {knopf}"); Ist.Wahr(k.SeilGeschenkt, "das Seil vom Mentor"); Ist.Gleich(2, g.Eigene, "eigene Touren");
            Ist.Wahr(g.Gemacht.Contains("berg/16_stelle_versuchen"), Regionen[i] + ": die Prüfung mit 16"); if (k.PruefungGeschafft) Ist.Wahr(g.Gemacht.Contains("berg/17b_schwer_sichern") || !g.Gemacht.Any(x => x.Contains("17", StringComparison.Ordinal)), "die große Tour bis zum Ende"); Ist.Wahr(g.Gemacht.Contains("linie/erste neue Route"), Regionen[i] + ": mit 18 die neue Route"); Ist.Gleich(2, k.NeueRoute, "sie ist gegangen");
            Console.WriteLine($"  {Regionen[i]}: {g.Klicks} Klicks, {g.Touren} feste Touren, eigene oben {g.EigeneOben} von {g.Eigene}, zweiter Mentor {(k.PruefungGeschafft ? "ja" : "nein")}, neue Route {k.NeueRouteAusgang}"); break;
        }
        if (ohne.Count > 0) throw new PruefungFaelltAus(string.Join(". ", ohne));
    }

    /// <summary>Zwei je Region. Fünfzig auf einmal gibt es in der Testkonsole, ganze-kindheit --wild --laden 12 --zahl 50, das dauert rund zehn Minuten.</summary>
    [Pruefung]
    public static void Zufaellige_Klicks_jede_zweite_mit_Laden_mittendrin()
    {
        int geladen = 0, tot = 0; for (int i = 0; i < 14; i++)
        {
            using var g = new GanzeKindheit(1000 + i, false, null, i % 4 < 2 ? "de" : "en") { Stark = i % 3 == 0, EigeneHoechstens = i % 3 }; try { g.Spiele(Regionen[i % 7], i % 2 == 0 ? 12 : 0, true, "", i / 7 % 2); } catch (PruefungFaelltAus) { continue; } catch (Exception e) { throw new PruefungFehlt($"Nummer {i}, {Regionen[i % 7]}: {e.Message} {e.StackTrace} nach {g.Weg[Math.Max(0, g.Weg.Length - 300)..]}"); } geladen += g.Geladen; if (g.Kern.Kindheit!.Stand == Kindheitsstand.Gestorben) tot++;
        }
        Console.WriteLine($"  {geladen} mal geladen, {tot} auf einer eigenen Tour gestorben"); Ist.Wahr(geladen > 30, "geladen wurde oft genug");
    }

    [Pruefung]
    public static void Dasselbe_Gesicht_wird_mit_jedem_Jahr_aelter()
    {
        var bilder = Kinderprobe.Koepfe(1, 7, 8, 9, 11, 13, 15, 17, 18, 21).Select(b => b!["angaben"]!["form"]!.AsObject()).ToList(); double Wie(int i, string was) => bilder[i].Where(x => x.Key.StartsWith("macrodetails/caucasian", StringComparison.Ordinal) && x.Key.EndsWith(was, StringComparison.Ordinal)).Sum(x => x.Value!.GetValue<double>());
        Ist.Gleich(0.0, Wie(0, "-young"), "mit 7 noch gar nicht erwachsen"); for (int i = 1; i < 8; i++) Ist.Wahr(Wie(i, "-young") > Wie(i - 1, "-young") || Wie(i, "-baby") < Wie(i - 1, "-baby"), "jedes Mal etwas älter, Bild " + i); Ist.Gleich(1.0, Wie(7, "-young"), "mit 18 das gewählte Gesicht"); Ist.Gleich(bilder[7].ToJsonString(), bilder[8].ToJsonString(), "danach bleibt es");
    }

    [Pruefung]
    public static void Wer_alles_ueberspringt_kommt_auch_ans_Ende_und_gleich_mit_18_geht_auch()
    {
        using var g = new GanzeKindheit(3, true); g.Spiele("Bayern", 0, false); Ist.Gleich(0, g.Touren, "keine Tour gegangen"); Ist.Gleich(18, g.Kern.Kindheit!.Alter, "18 Jahre"); Ist.Wahr(g.Kern.Kindheit.Gelernt.Count >= 25, "alles gilt als gemacht");
        using var b = new GanzeKindheit(4, true); b.Klick("karriere"); b.Klick("achtzehn"); while (b.Seite != Seitennamen.Kindheit) b.Klick(b.Werte["kann_weiter"]!.GetValue<bool>() ? "weiter" : "wuerfeln"); Ist.Gleich(18, b.Kern.Kindheit!.Alter, "gleich mit 18");
    }

    [Pruefung]
    public static void Wer_mit_15_weiter_zur_Schule_geht_hat_mit_18_das_Abitur()
    {
        foreach (int wahl in new[] { 0, 1, 2 })
        {
            var kern = KletterHilfe.Neu(40 + wahl); var n = KletterHilfe.Neu(7); var probe = n.NeuerKletterer().Fertig(n.Kartei, n.Wuerfel); string region = Kern.Karriere.Leute.Kindheit.Regionen(kern).Keys.First();
            var k = kern.BeginneKindheit(new(region, Kern.Karriere.Leute.Kindheit.Regionen(kern)[region][0], "Max", "Muster", KletterHilfe.Neu(7).NeuerKletterer().Aussehen, Talentstufe.Gut, Schwerpunkt.FelsBigWall, probe.Eigenschaften.Select(e => kern.Eigenschaften[e].Code).ToArray(), 3));
            while (k.Jetzt is { } s) k.Antworte(s.Kennung == "beruf" ? wahl : s.Kennung.StartsWith("wie_", StringComparison.Ordinal) ? 0 : s.Vorschlag); if (k.Stand == Kindheitsstand.Gestorben) continue; int ich = k.Spieler; Ist.Gleich(wahl == 0, k.Abitur, "Abitur nur mit Schule");
            var w = kern.KarriereNachKindheit(new Karriereangaben(240, 0, 4, Themenwahl.Nur("leute", "geld"))); string beruf = w.Geld.Beruf(ich);
            if (wahl == 0) Ist.Wahr(beruf is Berufe.Student or "", "nach der Schule studiert er oder ist ohne Beruf, nicht " + beruf); else Ist.Wahr(beruf != Berufe.Student, "nach der Lehre hat er seinen Beruf: " + beruf); Ist.Gleich(wahl != 0, w.Geld.DarfBeruf(ich, Berufe.Arzt) == Kern.Karriere.Berufshindernis.KeinAbitur, "studieren kann nur, wer das Abitur hat");
        }
    }
}
