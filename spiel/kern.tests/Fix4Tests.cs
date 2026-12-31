using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Bewegung;
using MountainMaster.Tests.Welt;
using static MountainMaster.Tests.Bewegung.BewegungHilfe;

namespace MountainMaster.Tests;

/// <summary>
/// FIX-4: Stellen, an denen RED-C einen Fehler einbauen konnte, ohne dass es jemand merkte. Die Zahl im Namen ist die Nummer in der Liste (BERICHT_RED_C.md, Punkt 9).
/// Die Zahlen stehen hier so, wie sie im Konzept stehen, und kommen nie aus daten/.
/// </summary>
public static class Fix4Tests
{
    private static Geher[] Leute(int zahl, int koennen, Weltjahr j) => Enumerable.Range(0, zahl).Select(_ => Mensch(koennen, j)).ToArray();
    private static bool Ruhig(Wetterlage w) => !w.SchlechteSicht && !w.Gewitter && w.Nass == 0 && !w.Vereist && w.Grad is > 0 and < 15;

    /// <summary>Dieselbe Welt mit geänderten Zahlen, damit Seltenes oft genug vorkommt.</summary>
    private static Unterwegs Mit(WeltAmBerg welt, Action<JsonNode>? gefahren = null, Action<JsonNode>? bewegung = null)
    {
        JsonElement Neu(string name, Action<JsonNode>? tun) { var o = JsonNode.Parse(JahrTests.Daten[name].GetRawText())!; tun?.Invoke(o); return JsonSerializer.SerializeToElement(o); }
        var r = new Bewegungsregeln(Neu("bewegung", bewegung), JahrTests.Daten["entscheiden_am_berg"]); var s = new Stellenrechnung(r, new Verhaeltnisse(welt, r));
        return new Unterwegs(new Gefahrenlage(s, new Gefahrenregeln(Neu("gefahren", gefahren))), s, JahrTests.Daten["entscheiden_am_berg"]);
    }

    /// <summary>Abweichung, die beim Würfeln noch Zufall sein kann.</summary>
    private static double Streut(double p, int n) => 4.5 * Math.Sqrt(p * (1 - p) / n);

    // ---- Bewegung ---------------------------------------------------------------------------------------------------------------------------

    [Pruefung("gegend")]
    public static void N16_Der_Stand_haengt_an_zwei_Teilen()
    {
        // P124: Er versagt nur, wenn beide ausreißen. 1963 hält ein Haken in guten Rissen zu 70 %, in dünnen zu 45 %
        var u = OhneHaken(Ort.Yosemite, 1963); var g = u.Rechnung.G; var l = Leute(2, 6, u.Welt.Jahr); var tag = new DateOnly(1963, 10, 1);
        foreach (var (riss, haelt) in new[] { (1, .70), (2, .45) })
            foreach (bool mitHaken in new[] { false, true })
            {
                int f = Feld(g, i => g.Fels[i] is >= 5 and <= 8 && g.Eis[i] == 0 && g.Haken[i] == riss && g.Fest[i] == 0);
                var z = u.Sicherung.Legt(l, l[0], new Punktstand(1, f, 1, double.NaN), tag, 10, Gangart.Normal, null, mitHaken);
                Nahe(haelt, z.Haelt, 1e-9, "ein Teil"); Nahe(1 - (1 - haelt) * (1 - haelt), z.StandHaelt, 1e-9, $"der Stand, Risse {riss}, mit Haken {mitHaken}");
            }
    }

    [Pruefung("gegend")]
    public static void N18_Nachts_verirrt_man_sich_1_42_mal_so_oft()
    {
        // Orientierung 5 an 5 % der Stellen, je Punkt weniger ein Drittel öfter, je Punkt mehr ein Viertel seltener, nachts 1,42-mal, schnell 1,22-mal
        var u = BewegungHilfe.Unterwegs(Ort.Yosemite, 1963); var tag = Wetterlage.Schoen; var nacht = tag with { Dunkel = true };
        double P(int orientierung, Wetterlage w, Gangart gang = Gangart.Normal) { var l = Leute(2, orientierung, u.Welt.Jahr); foreach (var x in l) x.KenntWeg = false; return u.VerfehltChance(l, w, gang); }
        Nahe(.05, P(5, tag), 1e-9, "bei Tag"); Nahe(.071, P(5, nacht), 1e-9, "nachts"); Nahe(.061, P(5, tag, Gangart.Schnell), 1e-9, "schnell"); Nahe(.05 * 4 / 3, P(4, tag), .0005, "mit 4"); Nahe(.0375, P(6, tag), 1e-9, "mit 6"); Nahe(.05 * 1.42 * 1.22, P(5, nacht, Gangart.Schnell), 1e-9, "nachts und schnell");
    }

    [Pruefung("gegend")]
    public static void N20_Einzeln_trifft_eine_Lawine_von_oben_nur_einen()
    {
        // P101: Einzeln queren dauert länger, dafür erwischt es höchstens einen, und der andere kann graben. Die Chance ist zu zweit also weniger als halb so groß
        var u = Mit(BewegungHilfe.Welt(Ort.Eiger, 1966, 1), o => { o["lawine"]!["von_selbst_je_tag"] = new JsonArray(.01, .01, .01, .01); o["lawine"]!["schnee_ab_cm"] = 0; }); var g = u.Rechnung.G;
        int f = Feld(g, i => g.LawinenRichtung[i] != 0 && g.LawinenWand[i] == 0 && g.Lawinen[0][i] > 0 && Math.Max(g.Fels[i], g.Eis[i]) <= 2); var st = An(g, f, 100, 0); var l = Leute(2, 5, u.Welt.Jahr); var tag = new DateOnly(1966, 2, 10);
        double Je(bool einzeln) => u.Droht(l, st, new Vorgehen { Abstand = einzeln ? Abstand.Einzeln : Abstand.Zusammen }, tag, 10, 1)[0].Lawine; double zusammen = Je(false); Ist.Wahr(zusammen > 0, "dort gehen Lawinen ab"); Ist.Wahr(Je(true) / zusammen is > .3 and < .5, $"einzeln weniger als halb so oft ({Je(true) / zusammen:0.00})");
    }

    [Pruefung("gegend")]
    public static void N22_Eine_grosse_Wechte_reisst_in_einem_Drittel_beide_mit()
    {
        // P114: ohne Seil Absturz. Mit Seil hält der Partner in 60 %, eine große reißt in einem Drittel gleich beide mit
        var u = Mit(BewegungHilfe.Welt(Ort.Eiger, 1966, 1), o =>
        {
            o["stein"]!["karte_mal"] = 0; o["lawine"]!["ausgeloest_je_querung"] = new JsonArray(0, 0, 0, 0); o["lawine"]!["von_selbst_je_tag"] = new JsonArray(0, 0, 0, 0); o["spalten"]!["je_100_m"] = new JsonArray(0, 0, 0);
            o["wechten"]!["je_100_m"] = new JsonArray(1, 1, 1); o["wechten"]!["zustand_mal"] = new JsonArray(1, 1, 1, 1); o["wechten"]!["erkannt_oder_spur_mal"] = 1; o["wechten"]!["von_selbst_je_tag"] = new JsonArray(0, 0, 0, 0);
        });
        var g = u.Rechnung.G; var tag = new DateOnly(1966, 2, 10); var wurf = new Zufall("wechte"); const int n = 6000;
        foreach (var (groesse, beide) in new[] { (3, 1 / 3.0), (2, 0.0) })
        {
            int f = Feld(g, i => g.Wechte[i] == groesse && Math.Max(g.Fels[i], g.Eis[i]) <= 2 && g.Serac[i] == 0); var st = An(g, f, 100, 0); int zwei = 0, einer = 0, haelt = 0;
            for (int i = 0; i < n; i++)
            {
                var l = Leute(2, 5, u.Welt.Jahr); u.Gefahren.Wechten.Laden(new JsonArray()); var e = u.Versuche(l, st, new Vorgehen(), tag, 10, wurf);
                int tot = e.Stuecke.Count(s => s.Unfaelle.Any(x => x.Ursache == Unfallursache.Sturz && x.Folge == Unfallfolge.Tot)); if (tot == 2) zwei++; else if (tot == 1) einer++; else if (e.Stuecke.Any(s => s.Unfaelle.Any(x => x.Gehalten))) haelt++;
            }
            Ist.Gleich(n, zwei + einer + haelt, "sie bricht jedes Mal"); Nahe(beide, zwei / (double)n, Streut(1 / 3.0, n), $"Größe {groesse}, beide"); Nahe((1 - beide) * .6, haelt / (double)n, Streut(.5, n), $"Größe {groesse}, der Partner hält");
            var allein = Leute(2, 5, u.Welt.Jahr); u.Gefahren.Wechten.Laden(new JsonArray()); var ohne = u.Versuche(allein, st, new Vorgehen { Seil = Seilart.OhneSeil }, tag, 10, wurf); Ist.Gleich(1, ohne.Stuecke.Count(s => s.Unfaelle.Any(x => x.Folge == Unfallfolge.Tot)), "ohne Seil stürzt der Vordere ab, der andere nicht");
        }
    }

    [Pruefung("gegend")]
    public static void N23_Beim_Blitz_ist_jede_Stufe_gleich_wahrscheinlich()
    {
        // P125: 20 % sterben, sonst ist jede der vier Stufen gleich wahrscheinlich. Leicht und mittel sind keine schwere Verletzung
        var u = Mit(BewegungHilfe.Welt(Ort.Eiger, 1966, 1), bewegung: o => o["blitz"]!["je_stunde"] = 1); var g = u.Rechnung.G;
        int f = Feld(g, i => g.Grat[i] != 0 && g.Stein[i] == 0 && g.Serac[i] == 0 && g.LawinenRichtung[i] == 0 && g.WechteMittel[i] == 0 && g.WechteGross[i] == 0); var (tag, uhr) = Zeit(u.Rechnung.V, f, w => w.Gewitter, 1966, 6, 9);
        var l = Leute(10, 5, u.Welt.Jahr); var wurf = new Zufall("blitz"); int n = 0, tot = 0; var stufe = new int[5];
        for (int i = 0; i < 3000; i++)
            foreach (var x in u.Warte(l, f, tag, uhr, 1, wurf).Stuecke.SelectMany(s => s.Unfaelle).Where(x => x.Ursache == Unfallursache.Blitz))
            {
                n++; if (x.Folge == Unfallfolge.Tot) { tot++; continue; }
                stufe[x.Stufe!.Value]++; Ist.Gleich(x.Stufe >= 3 ? Unfallfolge.Schwer : Unfallfolge.Leicht, x.Folge, $"Stufe {x.Stufe}");
            }
        Ist.Wahr(n > 10000, "genug Treffer, " + n); Nahe(.2, tot / (double)n, Streut(.2, n), "tot"); for (int i = 1; i <= 4; i++) Nahe(.2, stufe[i] / (double)n, Streut(.2, n), $"Stufe {i}");
    }

    [Pruefung("gegend")]
    public static void N24_Abseilen_dauert_mit_mehr_Leuten_laenger()
    {
        // P125: eine Seillänge zu zweit 20 Minuten. Jeder Weitere 10 Minuten ist eine Annahme, das Konzept nennt dafür keine Zahl
        var u = OhneHaken(Ort.Eiger, 1963); var g = u.Rechnung.G; int f = Feld(g, i => g.Fels[i] == 5 && g.Eis[i] == 0 && g.Fest[i] == 0); var st = An(g, f, 300);
        double Minuten(int zahl) => u.FrageAbseilen(Leute(zahl, 5, u.Welt.Jahr), st, new DateOnly(1963, 9, 1), 12).Stunden * 60 / 6;
        Nahe(20, Minuten(2), 1e-9, "zu zweit"); Nahe(30, Minuten(3), 1e-9, "zu dritt"); Nahe(50, Minuten(5), 1e-9, "zu fünft");
    }

    [Pruefung("gegend")]
    public static void N25_Im_Gletscherbruch_altern_Fixseile_dreimal_so_schnell()
    {
        // P69: 1963 je Woche 4 %, im Gletscherbruch dreimal so viel, in einer geschützten Felswand halb so viel
        var u = OhneHaken(Ort.Eiger, 1963); var g = u.Rechnung.G; var tag = new DateOnly(1963, 7, 1); bool Bruch(int i) => g.Bausteine[g.Baustein[i]] == "Gletscherbruch";
        foreach (var (wo, so, jeWoche) in new (string, Func<int, bool>, double)[] { ("Gletscherbruch", Bruch, .12), ("Felswand", i => g.Fels[i] > 4 && g.Eis[i] == 0 && g.Steil[i] >= 75 && !Bruch(i), .02), ("überall sonst", i => g.Fels[i] is 4 or 5 && g.Eis[i] == 0 && g.Steil[i] < 65 && !Bruch(i), .04) })
        {
            var felder = Enumerable.Range(0, g.N).Where(so).Take(3000).ToArray(); Ist.Wahr(felder.Length > 500, "genug Felder, " + wo); foreach (int f in felder) u.Fixseile.Lege(An(g, f, 50), tag);
            double soll = 1 - Math.Pow(1 - jeWoche, 10); Nahe(soll, felder.Count(f => u.Fixseile.An(An(g, f, 50), tag.AddDays(70))[0].Zustand != Geraetezustand.Gut) / (double)felder.Length, Streut(soll, felder.Length), wo + ", nach zehn Wochen nicht mehr gut");
        }
    }

    [Pruefung("gegend")]
    public static void N57_Zu_zweit_steht_jeder_die_halbe_Zeit()
    {
        // Einer klettert, einer sichert. Wer steht, dem wird kälter. Die Anteile folgen daraus, eine Zahl nennt das Konzept nicht
        var u = Mit(BewegungHilfe.Welt(Ort.Eiger, 1966, 1), o => { o["stein"]!["karte_mal"] = 0; o["lawine"]!["von_selbst_je_tag"] = new JsonArray(0, 0, 0, 0); }); var g = u.Rechnung.G; int f = Feld(g, i => g.Fels[i] == 4 && g.Eis[i] == 0 && g.Fest[i] == 0 && g.Serac[i] == 0 && g.Wechte[i] == 0); var st = An(g, f); var (tag, uhr) = Zeit(u.Rechnung.V, f, Ruhig, 1966, 6, 10);
        foreach (var (zahl, anteil) in new[] { (2, 1 / 2.0), (3, 2 / 3.0) })
        {
            var e = u.Versuche(Leute(zahl, 9, u.Welt.Jahr), st, new Vorgehen(), tag, uhr, new Zufall(1)); Ist.Gleich(Ausgang.Geschafft, e.Ausgang, "sie kommen hinauf"); foreach (var s in e.Stuecke) Nahe(anteil, s.StehtStunden / s.Stunden, .0001, $"zu {zahl}");
            foreach (var s in u.Versuche(Leute(zahl, 9, u.Welt.Jahr), st, new Vorgehen { Seil = Seilart.Gleichzeitig }, tag, uhr, new Zufall(1)).Stuecke) Nahe(0, s.StehtStunden, 0, "gleichzeitig am Seil steht niemand");
        }
    }

    [Pruefung("gegend")]
    public static void N59_Bruechiger_Fels_ist_einen_halben_Punkt_schwerer()
    {
        var u = OhneHaken(Ort.Eiger, 1966); var s = u.Rechnung; var g = s.G; var wer = Mensch(6, u.Welt.Jahr);
        foreach (var (fest, soll) in new[] { (0, 1.0), (2, .5) })
        {
            int f = Feld(g, i => g.Fels[i] == 5 && g.Eis[i] == 0 && g.Fest[i] == fest); var (tag, uhr) = Zeit(s.V, f, Ruhig, 1966, fest == 0 ? 9 : 2, 10); if (fest == 0) Ist.Wahr(s.Festigkeit(f, tag) < 2, "wirklich fest");
            Nahe(soll, s.Summe(wer, f, tag, uhr).Summe, 1e-9, $"6 gegen 5, Festigkeit {fest}");
        }
    }

    // ---- Gefahren ---------------------------------------------------------------------------------------------------------------------------

    [Pruefung("gegend")]
    public static void N26_Steinschlag_ist_nur_am_Nachmittag_doppelt()
    {
        // Die Grundgefahr bleibt. Gefroren kommt ein Fünftel, nachts ohne Frost die Grundmenge, mit Nachmittag und Sonne bis doppelt (EICHEN-K Punkt 6)
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966); var g = u.Rechnung.G; var v = u.Rechnung.V; int f = Feld(g, i => g.Stein[i] is > .05f and < 5 && g.Z[i] is > 2000 and < 3000);
        double Je(DateOnly t, double uhr) => u.Gefahren.Echt(f, t, uhr).Stein / u.Gefahren.R.SteinKarte / g.Stein[f]; int warm = 0, kalt = 0;
        for (var t = new DateOnly(1966, 1, 1); t.Year == 1966; t = t.AddDays(3))
            foreach (var uhr in new[] { 3.0, 9, 11.9, 12, 15, 17.9, 18, 23 })
            {
                double je = Je(t, uhr); bool nacht = uhr is 3 or 23, mittag = uhr is >= 12 and < 18;
                if (Math.Abs(je - .2) < 1e-6) { kalt++; continue; }
                warm++; Ist.Wahr(je >= (mittag ? 1.5 : 1) - 1e-6 && je <= 2 + 1e-6, $"um {uhr}: {je}"); if (nacht) Nahe(1, je, 1e-6, "nachts ohne Frost die Grundmenge"); Ist.Wahr(nacht == false || v.Um(f, t, uhr).Grad > 0, "nachts taut es nur bei Plusgraden");
            }
        Ist.Wahr(warm > 100 && kalt > 100, "beides kommt vor");
    }

    [Pruefung]
    public static void N28_Es_zaehlt_das_schlechtere_Suchgeraet()
    {
        // Beide brauchen eins. Flach verschüttet und zwei graben: 1980 in 15 Minuten 70 %, ab 2000 in 10 Minuten 91 %, mit Stangen 40 Minuten
        var welt = BewegungHilfe.Welt(Ort.Yosemite, 2004, 1); var alt = welt.Ausruestung.Teil(Teil.Suchgeraet).Modelle[0]; var neu = welt.Ausruestung.Teil(Teil.Suchgeraet).Modelle[^1]; Ist.Gleich(1980, alt.KaufbarAb, "das erste"); Ist.Gleich(2000, neu.KaufbarAb, "das gute");
        var t = new Treffer(BewegungHilfe.Gefahren); Geher G(Modell? m) { var x = Mensch(5, welt.Jahr); x.Ausstattung[Teil.Suchgeraet] = m is null ? null : new Geraet(m); return x; }
        double Lebt(Modell? er, params Modell?[] helfer) => t.Ueberlebt(Verschuettung.Flach, 2, t.Suchgeraet(G(er), helfer.Select(G), null));
        Nahe(.91, Lebt(neu, neu, neu), 1e-9, "alle ein gutes"); Nahe(.70, Lebt(alt, neu, neu), 1e-9, "er hat nur ein altes"); Nahe(.70, Lebt(neu, alt, alt), 1e-9, "die Helfer haben nur alte"); Nahe(.70, Lebt(alt, alt, alt), 1e-9, "alle alte");
        double stangen = t.Ueberlebt(Verschuettung.Flach, 2, null); Ist.Wahr(stangen is > .2 and < .31, $"40 Minuten mit Stangen, zwischen 30 und 60 ({stangen:0.00})"); Nahe(stangen, Lebt(null, neu, neu), 1e-9, "er hat keins"); Nahe(stangen, Lebt(neu, null, null), 1e-9, "die Helfer haben keins");
    }

    [Pruefung("gegend")]
    public static void N29_Eine_Wechte_bleibt_am_Tag_nach_dem_Sturm_frisch()
    {
        // P114: frisch gewachsen im Sturm und am Tag danach. Ein Tag hat drei Wetterschritte
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966); var g = u.Rechnung.G; var v = u.Rechnung.V; int f = Feld(g, i => g.Wechte[i] == 3), stufe = u.Welt.Schnee.Hoehenstufe(g.Z[f]), gesehen = 0;
        int von = Wetter.TagNr(new DateOnly(1966, 1, 5)) * 3; bool Sturm(int s) => v.Schritt(stufe, s).Wind >= Windstufe.Sturm;
        Wechtenzustand Z(int s) => u.Gefahren.Wechten.Zustand(f, Wetter.Weltbeginn.AddDays(s / 3), new[] { 4.0, 12, 20 }[s % 3]);
        for (int s = von; s < von + 6000; s++)
        {
            if (!Sturm(s) || Enumerable.Range(1, 5).Any(i => Sturm(s + i))) continue;
            gesehen++; for (int i = 0; i <= 3; i++) Ist.Gleich(Wechtenzustand.Frisch, Z(s + i), $"{i * 8} Stunden nach dem Sturm"); for (int i = 4; i <= 5; i++) Ist.Wahr(Z(s + i) != Wechtenzustand.Frisch, $"{i * 8} Stunden danach nicht mehr");
        }
        Ist.Wahr(gesehen > 5, "genug Stürme, " + gesehen);
    }

    // ---- Körper -----------------------------------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void N32_Ohne_Essen_erholt_man_sich_schlechter()
    {
        // § 3.4.6: Rasten hilft dann nur weniger. Die Hälfte ist eine Annahme. Eine Nacht im Zelt bringt 40, die erste Stunde Pause 8
        var r = KoerperHilfe.Regeln; var satt = KoerperHilfe.Neu(5); var leer = KoerperHilfe.Neu(5); var luft = KoerperHilfe.Luft(3000); var w = new Zufall(1);
        r.Tagesende(satt, new Tageslage(KoerperHilfe.Mai1963, 3000), w); r.Tagesende(leer, new Tageslage(KoerperHilfe.Mai1963, 3000, Rationen: 0), w); Ist.Wahr(!satt.OhneEssen && leer.OhneEssen, "wer nichts isst, wird gemerkt");
        KoerperHilfe.Nah(40, r.NachtBringt(satt, 8, KoerperHilfe.ImZelt, luft, false), 1e-9, "Nacht"); KoerperHilfe.Nah(20, r.NachtBringt(leer, 8, KoerperHilfe.ImZelt, luft, false), 1e-9, "Nacht ohne Essen"); KoerperHilfe.Nah(8, r.PauseBringt(satt, 1, luft, false), 1e-9, "Pause"); KoerperHilfe.Nah(4, r.PauseBringt(leer, 1, luft, false), 1e-9, "Pause ohne Essen");
        r.Tagesende(leer, new Tageslage(KoerperHilfe.Mai1963, 3000), w); KoerperHilfe.Nah(40, r.NachtBringt(leer, 8, KoerperHilfe.ImZelt, luft, false), 1e-9, "nach dem Essen wieder ganz");
    }

    [Pruefung]
    public static void N35_Nur_am_Tag_oben_zaehlt_knapp_die_Haelfte()
    {
        // P64: Mit Höhe 5 holt man je Woche 71 % der Lücke auf, je Tag 1 minus (1 minus Wochenanteil) hoch ein Siebtel. Wer unten schläft, bekommt knapp die Hälfte
        var r = KoerperHilfe.Regeln; var k = KoerperHilfe.Neu(5, ("angepasst", 4000)); double nacht = r.AnpassungNach(k, 5000, 5000) - 4000, tag = r.AnpassungNach(k, 4000, 5000) - 4000;
        KoerperHilfe.Nah(1000 * (1 - Math.Pow(.29, 1 / 7.0)), nacht, .01, "oben geschlafen"); Ist.Wahr(tag / nacht is > .4 and < .5, $"nur am Tag oben bringt knapp die Hälfte ({tag / nacht:0.00})");
        KoerperHilfe.Nah(4000, r.AnpassungNach(k, 4000, 4000), 1e-9, "wer bleibt, wo er angepasst ist, ändert nichts");
    }

    [Pruefung]
    public static void N37_N58_Herzinfarkt_ueber_8000_m_dreimal_so_oft()
    {
        // Mit 65 rund 0,18 % im Jahr, beim Klettern 2,25-mal, über 8.000 m noch einmal 3-mal so oft
        var r = KoerperHilfe.Regeln; var tag = KoerperHilfe.Mai1963; Koerper Alt() => KoerperHilfe.Neu(KoerperHilfe.Mensch(8, alter: 65)); double grund = .0018 / 365;
        double Nach(Action<Koerper, Zufall> tun) { var k = Alt(); tun(k, new Zufall(1)); return r.InfarktHeute(k, tag) / grund; }
        void Gehe(Koerper k, Zufall w, double stunden, double hoehe, Stueckart art = Stueckart.Gehen) => r.Bewege(k, KoerperHilfe.Gang(stunden, hoehe, art), KoerperHilfe.Luft(hoehe), w);
        KoerperHilfe.Nah(1, Nach((k, w) => Gehe(k, w, 24, 7900)), 1e-9, "unter 8.000 m"); KoerperHilfe.Nah(3, Nach((k, w) => Gehe(k, w, 24, 8100)), 1e-9, "den ganzen Tag über 8.000 m"); KoerperHilfe.Nah(2, Nach((k, w) => Gehe(k, w, 12, 8100)), 1e-9, "den halben Tag");
        KoerperHilfe.Nah(2.25, Nach((k, w) => Gehe(k, w, 24, 3000, Stueckart.Klettern)), 1e-9, "beim Klettern"); KoerperHilfe.Nah(6.75, Nach((k, w) => Gehe(k, w, 24, 8100, Stueckart.Klettern)), 1e-9, "beides zusammen");
        // Oben ist man auch beim Rasten, Schlafen und Festsitzen
        KoerperHilfe.Nah(1 + 2 * 6 / 24.0, Nach((k, w) => r.Raste(k, 6, KoerperHilfe.ImZelt, KoerperHilfe.Luft(8300), w)), 1e-9, "sechs Stunden Rast"); KoerperHilfe.Nah(1 + 2 * 8 / 24.0, Nach((k, w) => r.Schlafe(k, 8, KoerperHilfe.ImZelt, KoerperHilfe.Luft(8300), w)), 1e-9, "eine Nacht"); KoerperHilfe.Nah(3, Nach((k, w) => r.SitzeFest(k, KoerperHilfe.ImZelt, KoerperHilfe.Luft(8300), w)), 1e-9, "ein Tag im Sturm");
        KoerperHilfe.Nah(1, Nach((k, w) => { Gehe(k, w, 24, 8100); r.Tagesende(k, new Tageslage(tag, 3000), w); }), 1e-9, "am nächsten Tag zählt es neu");
        // Und so kommt es wirklich, mit einer Grundchance von 10 % je Tag, damit man zählen kann
        var oft = JsonNode.Parse(JahrTests.Daten["koerper"].GetRawText())!; oft["krankheiten"]!["herzinfarkt"]!["je_jahr"]!["65"] = 36.5; var daten = JsonSerializer.SerializeToElement(oft);
        var q = new Koerperregeln(n => n == "koerper" ? daten : JahrTests.Daten[n], c => KletterHilfe.Kern.Eigenschaften.Finde(c)!.Nr); var wurf = new Zufall("infarkt"); const int zahl = 6000;
        foreach (var (hoehe, art, soll) in new[] { (3000.0, Stueckart.Gehen, .1), (8300, Stueckart.Gehen, .3), (3000, Stueckart.Klettern, .225) })
        {
            int krank = 0; for (int i = 0; i < zahl; i++) { var k = Alt(); q.Bewege(k, KoerperHilfe.Gang(24, hoehe, art), KoerperHilfe.Luft(hoehe, 5), wurf); q.Tagesende(k, new Tageslage(tag, 3000), wurf); if (k.Wie(Zustandsart.Herzinfarkt) != Stufe.Keine) krank++; }
            Nahe(soll, krank / (double)zahl, Streut(soll, zahl), $"{art} auf {hoehe} m");
        }
    }

    private static (Spielkern Kern, int Feld) MitWelt() { var kern = KletterHilfe.Neu(4); kern.Betrete(Ort.Eiger); kern.BaueWelt(1966, 5); Teams.Mitkletterer(kern.Anlage, kern.Kartei, kern.Wuerfel, 3); return (kern, 0); }

    [Pruefung("gegend")]
    public static void N54_Der_Helm_schuetzt_auch_im_Spiel()
    {
        // Gehirnerschütterung durch Sturz oder Steinschlag mit Helm halb so oft (Kapitel Ausrüstung)
        var (kern, _) = MitWelt(); int nr = kern.Kartei.Alle.First().Nummer; var j = kern.Welt!.Jahr; const int n = 6000;
        int Kopf(bool helm)
        {
            int kopf = 0;
            for (int i = 0; i < n; i++)
            {
                kern.VergissKoerper(); var a = Ausstattung.Neueste(j, helm ? new[] { Teil.Helm } : Array.Empty<string>()); var g = kern.Geher(nr, a);
                var s = KoerperHilfe.Gang(1) with { Kletterer = nr, Tag = new DateOnly(1966, 7, 1), Unfaelle = new[] { new Unfall(Unfallursache.Steinschlag, Unfallfolge.Schwer, 0, false, 0, 3) } };
                kern.TrageEin(new Ergebnis(Ausgang.Unfall, Hindernis.Keins, 1, new[] { s }), new[] { g }); if (kern.Koerper(nr).Wie(Zustandsart.Gehirnerschuetterung) != Stufe.Keine) kopf++;
            }
            return kopf;
        }
        double ohne = Kopf(false) / (double)n, mit = Kopf(true) / (double)n; Ist.Wahr(ohne > .15, $"ohne Helm trifft es oft den Kopf ({ohne:0.000})"); Nahe(.5, mit / ohne, .08, "mit Helm halb so oft");
    }

    [Pruefung("gegend")]
    public static void N55_Das_Wetter_kommt_aus_der_Hoehe_in_der_man_ist()
    {
        // Von 2.000 auf 4.000 m gilt das Wetter in der Mitte, also auf 3.000 m
        var (kern, _) = MitWelt(); int nr = kern.Kartei.Alle.First().Nummer; var welt = kern.Welt!; var tag = new DateOnly(1966, 1, 1); while (Um(3000).Gefuehlt > -30) tag = tag.AddDays(1);
        Wetterschritt Um(double hoehe) => welt.Wetter.Um(welt.Zone, hoehe, tag, 10); Ist.Wahr(Um(4000).Grad < Um(3000).Grad && Um(3000).Grad < Um(2000).Grad, "oben ist es kälter");
        var stueck = KoerperHilfe.Gang(4) with { Kletterer = nr, Tag = tag, Uhr = 8, HoeheVon = 2000, HoeheBis = 4000, FeldVon = Enumerable.Range(0, welt.Gelaende.N).First(f => !welt.Talwind.ImTal(welt.Gelaende, f)) };
        string Direkt(double hoehe) { var k = new Koerper(kern.Kartei[nr], kern.Koerperregeln); kern.Koerperregeln.Bewege(k, stueck, new Umgebung(tag, hoehe, Um(hoehe).Grad, Um(hoehe).Gefuehlt), new Zufall(1)); return Lies(k); }
        static string Lies(Koerper k) => $"{k.Energie:0.000000} {k.Unterkuehlung:0.000000} {string.Join(" ", k.Speichern().Select(p => p.Key + "=" + p.Value!.ToJsonString()))}";
        kern.VergissKoerper(); kern.TrageEin(new Ergebnis(Ausgang.Geschafft, Hindernis.Keins, 4, new[] { stueck }), new[] { kern.Geher(nr, new Ausstattung()) }); string ist = Lies(kern.Koerper(nr));
        Ist.Gleich(Direkt(3000), ist, "wie auf 3.000 m"); Ist.Wahr(Direkt(6000) != ist && Direkt(2000) != ist, "auf 2.000 oder 6.000 m käme etwas anderes heraus");
    }

    // ---- Lager und Ausrüstung ---------------------------------------------------------------------------------------------------------------

    [Pruefung("gegend")]
    public static void N42_N43_Abgedeckt_weht_ein_Fuenftel_davon_und_Seile_altern_halb_so_schnell()
    {
        // Je Sturmtag 1, 2 und 4 %, abgedeckt ein Fünftel. Seile im Lager werden halb so schnell schlechter wie ein Fixseil, 1963 also 2 % je Woche
        var (kern, _) = MitWelt(); var welt = kern.Welt!; var g = welt.Gelaende; var buch = kern.Lagerbuch; var tag = new DateOnly(1966, 9, 1);
        foreach (var (schutz, weht) in new[] { (Windschutz.Geschuetzt, .01), (Windschutz.Normal, .02), (Windschutz.Ausgesetzt, .04) })
        {
            int f = Feld(g, i => g.Lager[i] >= 2 && g.Z[i] is > 3300 and < 3900 && g.Gletscher[i] == 0 && buch.Schutz(i) == schutz); Lager offen, zu; int monat = 0;
            do
            {
                var ab = new DateOnly(1966, 1, 1).AddMonths(monat++); offen = buch.Baue(f, 1, ab, 0); zu = buch.Baue(f, 1, ab, 0); zu.Abgedeckt = true;
                foreach (var l in new[] { offen, zu }) { buch.LegeAb(l, new Vorraete { Material = 1000 }, ab); buch.HoleNach(l, ab.AddDays(30)); }
            }
            while (offen.Vorrat.Material > 999.9 && monat < 36);
            double tage = Math.Log(offen.Vorrat.Material / 1000) / Math.Log(1 - weht); int n = (int)Math.Round(tage); Nahe(n, tage, 1e-6, $"{schutz}, ganze Sturmtage"); Ist.Wahr(n >= 1, $"{schutz}, es gab Sturm");
            Nahe(1000 * Math.Pow(1 - weht / 5, n), zu.Vorrat.Material, 1e-6, $"{schutz}, abgedeckt nach {n} Sturmtagen");
        }
        int platz = Feld(g, i => g.Lager[i] >= 2 && g.Z[i] > 3300 && g.Gletscher[i] == 0); var alt = new Lagerbuch(welt, kern.Lagerregeln, .04); int schlecht = 0; const int lager = 40, stueck = 100;
        for (int i = 0; i < lager; i++) { var l = alt.Baue(platz, 1, tag, 0); alt.LegeAb(l, new Vorraete { Fixseile = stueck }, tag); alt.ZiehEin(l, tag, new[] { kern.Koerper(kern.Kartei.Alle.First().Nummer) }); alt.HoleNach(l, tag.AddDays(70)); Nahe(stueck, l.Vorrat.Fixseile, 1e-9, "bewohnt weht nichts davon"); schlecht += (int)Math.Round(l.Vorrat.FixseileAngeschlagen); }
        double soll = 1 - Math.Pow(.98, 10); Nahe(soll, schlecht / (double)(lager * stueck), Streut(soll, lager * stueck), "nach zehn Wochen nicht mehr gut");
    }

    [Pruefung]
    public static void N46_Der_Auslaufpreis_gilt()
    {
        // Kostet der Nachfolger gleich viel, wird das alte Modell 30 % billiger und verschwindet nach fünf Jahren. Ist er teurer, bleibt der alte Preis
        var a = new Ausruestung(JahrTests.Daten["ausruestung"]); Modell M(string teil, int ab) => a.Teil(teil).Modelle.First(m => m.KaufbarAb == ab);
        foreach (var (m, neu, voll, billig) in new[] { (M(Teil.Seil, 1963), 1980, 90, 63), (M(Teil.Seil, 1980), 2000, 90, 63), (M(Teil.Felssicherung, 1963), 1970, 70, 49), (M(Teil.Felssicherung, 1980), 2000, 220, 154), (M(Teil.Suchgeraet, 1980), 2000, 100, 70) })
        {
            Nahe(voll, Packliste.Preis(m, neu - 1), 1e-9, m.Id + " vorher"); Nahe(billig, Packliste.Preis(m, neu), 1e-9, m.Id + " sobald der Nachfolger da ist"); Nahe(billig, Packliste.Preis(m, neu + 4), 1e-9, m.Id + " bis zuletzt"); Ist.Wahr(m.GibtEs(neu + 4) && !m.GibtEs(neu + 5), m.Id + " fünf Jahre lang");
        }
        Nahe(70, Packliste.Preis(M(Teil.Eisgeraete, 1963), 1972), 1e-9, "gerade Eisgeräte bleiben beim alten Preis"); Nahe(70, Packliste.Preis(M(Teil.Felssicherung, 1970), 1990), 1e-9, "Klemmkeile auch");
    }

    // ---- Kletterer und Anzeige --------------------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void N48_Den_Staatskader_gibt_es_in_der_Sowjetunion_bis_1989()
    {
        // Bis 1989 sind dort Niedrig und Normal gesperrt, in China immer. Wer dort startet, ist 20 bis 23 und hat 30 bis 50 Punkte
        foreach (var (land, jahr, kader) in new[] { ("RUSSIAN", 1963, true), ("RUSSIAN", 1988, true), ("RUSSIAN", 1989, true), ("RUSSIAN", 1990, false), ("RUSSIAN", 1991, false), ("GEORGIAN", 1989, true), ("GEORGIAN", 1990, false), ("CHINESE", 1963, true), ("CHINESE", 1990, true), ("CHINESE", 2026, true), ("POLISH", 1980, false) })
        {
            string wo = $"{land} {jahr}"; Ist.Gleich(!kader, Startregeln.TalentErlaubt(land, jahr, Talentstufe.Niedrig), wo + ", niedrig"); Ist.Gleich(!kader, Startregeln.TalentErlaubt(land, jahr, Talentstufe.Normal), wo + ", normal"); Ist.Wahr(Startregeln.TalentErlaubt(land, jahr, Talentstufe.Gut), wo + ", gut"); Ist.Gleich(kader, Startregeln.Staatskader(land, jahr), wo);
        }
    }

    [Pruefung]
    public static void N51_Mittag_ist_zwoelf_Uhr()
    {
        var kern = KletterHilfe.Neu(); var f = new Formate(kern); kern.Texte.WaehleSprache("en"); Ist.Folge(new[] { "12 am", "1 am", "11 am", "12 pm", "1 pm", "11 pm" }, new[] { 0, 1, 11, 12, 13, 23 }.Select(f.Uhr).ToArray(), "englisch");
        kern.Texte.WaehleSprache("de"); Ist.Folge(new[] { "0 Uhr", "1 Uhr", "11 Uhr", "12 Uhr", "13 Uhr", "23 Uhr" }, new[] { 0, 1, 11, 12, 13, 23 }.Select(f.Uhr).ToArray(), "deutsch");
    }

    [Pruefung]
    public static void N60_Anteil_der_Frauen_wie_in_der_Tabelle()
    {
        foreach (var (jahr, soll) in new[] { (1963, .05), (1970, .05), (1979, .05), (1980, .10), (1989, .10), (1990, .15), (2000, .15), (2010, .15), (2019, .15), (2020, .20), (2026, .20) }) Nahe(soll, Teams.Frauenanteil(jahr), 1e-12, jahr.ToString());
    }

    // ---- Spielstand -------------------------------------------------------------------------------------------------------------------------

    [Pruefung("gegend")]
    public static void Fehlt_ein_ganzer_Teil_gibt_es_eine_klare_Meldung()
    {
        var (kern, _) = MitWelt(); var g = kern.Gelaende!; var tag = new DateOnly(1966, 7, 1); int platz = Feld(g, i => g.Lager[i] >= 2 && g.Z[i] > 3000), wand = Feld(g, i => g.Fels[i] == 5 && g.Eis[i] == 0), nr = kern.Kartei.Alle.First().Nummer;
        kern.Lagerbuch.Baue(platz, nr, tag, 2); kern.Unterwegs.Fixseile.Lege(An(g, wand, 200), tag); kern.Koerperregeln.Raste(kern.Koerper(nr), 1, KoerperHilfe.Draussen, KoerperHilfe.Luft(3000, -20, tag), new Zufall(1)); kern.Koerperregeln.Bewege(kern.Koerper(nr), KoerperHilfe.Gang(3), KoerperHilfe.Luft(3000), new Zufall(1));
        JsonObject Stand() => JsonNode.Parse(kern.Speicherstand().Stand.ToJsonString())!.AsObject(); var teile = Stand()[Spielkern.TeileListe]!.AsArray().Select(x => x!.GetValue<string>()).ToArray();
        foreach (string t in new[] { "welt", "bewegung", "lager", "kletterer", "koerper", "werte" }) Ist.Wahr(teile.Contains(t), t + " steht in der Liste"); Ist.Folge(Stand().Select(p => p.Key).Where(k => k != Spielkern.TeileListe).ToArray(), teile, "die Liste nennt genau, was da ist");
        var neu = KletterHilfe.Neu(1); neu.Uebernehme(Spielstand.Von(kern.Wuerfel, Stand())); Ist.Gleich(kern.Speicherstand().Stand.ToJsonString(), neu.Speicherstand().Stand.ToJsonString(), "ganz geladen kommt dasselbe heraus"); string vorher = neu.Speicherstand().Stand.ToJsonString();
        foreach (string t in teile)
            foreach (bool leer in new[] { false, true })
            {
                var s = Stand(); if (leer) s[t] = null; else s.Remove(t); var e = Ist.Wirft<SpielstandException>(() => neu.Uebernehme(Spielstand.Von(kern.Wuerfel, s)), $"ohne {t} kommt eine Meldung"); Ist.Gleich(t switch { "welt" or "bewegung" or "lager" or "linien" or "kletterer" or "koerper" => "spielstand.ohne_" + t, "bergtour" => "spielstand.ohne_tour", _ => "spielstand.ohne_teil" }, e.Schluessel, "die Meldung sagt, was fehlt");
                Ist.Gleich(vorher, neu.Speicherstand().Stand.ToJsonString(), $"ohne {t} läuft das alte Spiel unverändert weiter");
            }
        foreach (string sprache in Texte.Sprachen) { neu.Texte.WaehleSprache(sprache); foreach (string t in new[] { "welt", "bewegung", "lager", "linien", "kletterer", "koerper", "tour", "teil" }) Ist.Wahr(neu.Texte.Gibt("spielstand.ohne_" + t), $"Text für {t}, {sprache}"); }
        // Ältere Spielstände haben keine Liste. Dort gilt ein fehlender Teil weiter als leer
        foreach (string t in new[] { "bewegung", "lager", "koerper" }) { var s = Stand(); s.Remove(Spielkern.TeileListe); s.Remove(t); neu.Uebernehme(Spielstand.Von(kern.Wuerfel, s)); Ist.Wahr(neu.Welt is not null && neu.Kartei.Alle.Count() == kern.Kartei.Alle.Count(), $"ein alter Stand ohne {t} lädt"); }
        var uralt = new JsonObject(); neu.Uebernehme(Spielstand.Von(kern.Wuerfel, uralt)); Ist.Wahr(neu.Welt is null, "ein leerer alter Stand lädt auch");
    }

    // ---- Sand -------------------------------------------------------------------------------------------------------------------------------

    private static readonly string[] Neun = { "Fels", "Geröll", "Wiese", "Wald", "Firn", "Eis", "Moräne", "Wasser", "Weg" };

    [Pruefung("gegend")]
    public static void Sand_ist_der_zehnte_Boden()
    {
        // Entscheidung vom 24.12.2026: 6 Energie je Stunde und 1,5-mal so lang wie ein guter Weg
        var r = KoerperHilfe.Regeln; const double fuenf = 6.05 / 6; double Kosten(Untergrund b) => r.Kosten(KoerperHilfe.Neu(5), KoerperHilfe.Gang(1, 1000) with { Boden = b }) / fuenf;      // Ausdauer 5 liegt in der Mitte von 6,7 und 5,4
        KoerperHilfe.Nah(6, Kosten(Untergrund.Sand), 1e-9, "Sand"); KoerperHilfe.Nah(4, Kosten(Untergrund.Fest), 1e-9, "guter Weg");
        double Mal(Untergrund b, Schneestufe s = Schneestufe.Keiner) => Regeln.BodenMal(0, b, s, false); Nahe(1.5, Mal(Untergrund.Sand) / Mal(Untergrund.Fest), 1e-9, "Zeit im Sand"); Nahe(Mal(Untergrund.Fest, Schneestufe.Knietief), Mal(Untergrund.Sand, Schneestufe.Knietief), 1e-9, "unter tiefem Schnee zählt der Schnee");
        // Eine Karte mit Sand: dieselbe wie Yosemite, die Liste ist einen Eintrag länger, und ein Feld bekommt Sand
        string ort = Ort.Kopie(Ort.Wurzel());
        try
        {
            string datei = Path.Combine(ort, "massive", Ort.Yosemite, "felder.json"); var o = JsonNode.Parse(File.ReadAllText(datei))!; var liste = o["verzeichnis"]!["boden"]!.AsArray(); while (liste.Count > 9) liste.RemoveAt(9); liste.Add("Sand"); File.WriteAllText(datei, o.ToJsonString());
            var b = new LadeBericht(); var g = new Gelaende(DatenLader.LadeMassiv(ort, Ort.Yosemite, b)!); Ist.Wahr(b.Ok, "sie lädt: " + b); Ist.Folge(Neun.Append("Sand").ToArray(), g.Boeden.ToArray(), "zehn Böden");
            Ist.Wahr(g.Boden.AsSpan().SequenceEqual(Probenhilfe.Gelaende(Ort.Yosemite).Boden), "alle alten Felder behalten ihren Boden");
            int f = Feld(g, i => g.Boeden[g.Boden[i]] == "Weg" && g.Steil[i] < 10 && Math.Max(g.Fels[i], g.Eis[i]) == 0 && g.Gletscher[i] == 0); var u = BewegungHilfe_Unterwegs(g); var st = An(g, f, 500, 0); var tag = new DateOnly(1963, 8, 1); var l = Leute(1, 5, u.Welt.Jahr);
            var weg = u.Versuche(l, st, new Vorgehen(), tag, 10, new Zufall(1)); g.Boden[f] = 9; var sand = u.Versuche(l, st, new Vorgehen(), tag, 10, new Zufall(1));
            Ist.Gleich(Untergrund.Fest, weg.Stuecke[0].Boden, "der Weg"); Ist.Gleich(Untergrund.Sand, sand.Stuecke[0].Boden, "der Sand"); Nahe(1.5, sand.Stunden / weg.Stunden, 1e-9, "im Sand dauert es 1,5-mal so lang"); Nahe(1.5 * 1.5, r.Kosten(KoerperHilfe.Neu(5), sand.Stuecke[0]) / r.Kosten(KoerperHilfe.Neu(5), weg.Stuecke[0]), 1e-9, "und kostet je Stunde 6 statt 4");
        }
        finally { Ort.Aufraeumen(ort); }
    }
    private static Unterwegs BewegungHilfe_Unterwegs(Gelaende g) => Kern.Bewegung.Unterwegs.Baue(JahrTests.Daten, new WeltAmBerg(JahrTests.Daten, g, 1963, 1));

    [Pruefung("gegend")]
    public static void Karten_ohne_Sand_bleiben_wie_sie_sind()
    {
        foreach (string ort in new[] { Ort.Yosemite, Ort.Eiger })
        {
            var g = Probenhilfe.Gelaende(ort); Ist.Folge(Neun, g.Boeden.Take(9).ToArray(), ort + ", die ersten neun Böden"); if (g.Boeden.Count > 9) { Ist.Gleich("Sand", g.Boeden[9], ort + ", der zehnte"); continue; }
            var s = BewegungHilfe_Unterwegs(g).Rechnung; var tag = new DateOnly(1963, 8, 1); for (int f = 0; f < g.N; f += 7) Ist.Wahr(g.Boden[f] < 9 && s.Boden(f, tag, 10) != Untergrund.Sand, $"{ort}, Feld {f} ist kein Sand");
        }
    }
}
