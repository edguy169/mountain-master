using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Tests.Bewegung;
using MountainMaster.Tests.Karriere.Fern;

namespace MountainMaster.Tests.Entscheiden;

/// <summary>FIX-13 Teil A, die kleineren Funde am Berg.</summary>
public static class Fix13KleineTests
{
    private static object? Rufe(object o, string was, params object?[] w) => Karriere.Fix11.Innen.Rufe(o, was, w);
    private static Spielkern Karte(string karte, int jahr, string? ziel = null) { var k = KletterHilfe.Neu(1); Ist.Wahr(k.Betrete(karte).Ok, karte); k.BaueWelt(jahr, 1, ziel); return k; }

    private static void Muede(Mitglied l) => typeof(Kern.Koerper).GetProperty("Energie")!.GetSetMethod(true)!.Invoke(l.Koerper, new object[] { .5 });

    /// <summary>Fund 23: Bricht einer zusammen, wird der Spieler vor jeder acht Stunden langen Pause gefragt.</summary>
    [Pruefung("test")]
    public static void Vor_langen_Pausen_wird_gefragt()
    {
        using var k = BergtourTests.Kern(31, 2, 7, BergtourTests.Westflanke, Spielweise.Selbst); var t = k.Bergtour!; for (int n = 0; n < 40 && t.Gruppen[0].Stelle < 3; n++) { if (t.Frage is { } f) t.Antworte(f.Rat.Nr); else if (t.Notfrage is { } q) t.AntworteNotfall(q.Rat); else t.Schritt(); }
        if (t.Frage is { } alt) t.Antworte(alt.Rat.Nr); var g = t.Gruppen[0]; int gefragt = 0; double laengste = 0; for (int n = 0; n < 6; n++)
        {
            foreach (var l in g.Lebende) Muede(l); var da = g.Jetzt; int schritte = 0; while (t.Frage is null && t.Notfrage is null && !t.Fertig && schritte++ < 50) { foreach (var l in g.Lebende) if (l.Koerper.Energie > .5) Muede(l); t.Schritt(); }
            laengste = Math.Max(laengste, (g.Jetzt - da).TotalHours); if (t.Frage is not { } f) break; gefragt++; t.Antworte(f.Rat.Nr);
        }
        Ist.Wahr(gefragt >= 2 && laengste <= 12, $"{gefragt} mal gefragt, längste Zeit ohne Frage {laengste:0.0} Stunden");
    }

    /// <summary>Fund 25: Allein ohne Seil geht es los, wenn es dämmert, nicht um Mitternacht.</summary>
    [Pruefung("test")]
    public static void Allein_ohne_Seil_beginnt_bei_Daemmerung()
    {
        using var k = BergtourTests.Kern(41, 1, 8, BergtourTests.Nordwand); var g = k.Bergtour!.Gruppen[0]; var tag = new DateOnly(1966, 7, 20); double hell = k.Vorausschau.Hell(tag.ToDateTime(TimeOnly.MinValue)).Von.TimeOfDay.TotalHours; IReadOnlyList<Mitglied> ich = g.Leute;
        Ist.Wahr(Math.Abs((double)Rufe(k, "Aufbruch", ich, g.Auf, tag, true)! - hell) < .01, "mit Seil im Rucksack, aber ohne es zu benutzen"); ich[0].Geher.Ausstattung[Teil.Seil] = null; Ist.Wahr(Math.Abs((double)Rufe(k, "Aufbruch", ich, g.Auf, tag, false)! - hell) < .01, "ganz ohne Seil"); Ist.Wahr(hell is > 3 and < 7, $"es dämmert um {hell:0.0}");
    }

    /// <summary>Funde 51, 68, 79 und 113: Was wann angeboten wird.</summary>
    [Pruefung("test")]
    public static void Angeboten_wird_nur_was_passt()
    {
        int fragen = 0, biwak = 0, haken = 0, gleich = 0, start = 0; var falsch = new List<string>(); for (int s = 0; s < 12; s++)
        {
            using var k = BergtourTests.Kern(700 + s, 1 + s % 3, 5 + s % 4, s % 2 == 0 ? BergtourTests.Nordwand : BergtourTests.Westflanke, Spielweise.Selbst); var t = k.Bergtour!; int n = 0; while (!t.Fertig && n++ < 1200)
            {
                foreach (var e in t.Ereignisse) if (e.Kennung == "berg.platz_erreicht" && e.Werte[0] is int o and >= 0 && k.Gelaende!.Orte[o].Feld == t.Verlauf.Ausgangspunkt && !t.Gruppen.Any(x => x.Abwaerts)) start++; t.Ereignisse.Clear();
                if (t.Notfrage is { } q) { t.AntworteNotfall(q.Rat); continue; } if (t.Frage is not { } f) { t.Schritt(); continue; }
                fragen++; var g = f.Gruppe; var (hell, dunkel) = k.Vorausschau.Hell(g.Jetzt); bool tag = g.Jetzt >= hell && g.Jetzt < dunkel; double min = g.Lebende.Min(l => l.Koerper.Energie); var arten = f.Moeglich.Select(m => m.Art).ToArray();
                if (arten.Contains(Was.Biwak)) { biwak++; if (tag && g.Jetzt.Hour < 12 && min >= 30 && g.Jetzt.AddHours(5) < dunkel && arten.Any(a => a is Was.Weiter or Was.Abstieg)) falsch.Add($"Saat {s}, {g.Jetzt:HH:mm}, Energie {min:0}: Biwak am Vormittag, {string.Join(" ", arten)}"); }
                if (arten.Contains(Was.Haken)) haken++; if (arten.Count(a => a == Was.Bleiben) > 1) gleich++; t.Antworte(f.Rat.Nr);
            }
        }
        Console.WriteLine($"  {fragen} Fragen, {biwak} mal Biwak, {haken} mal Haken, {gleich} mal zweimal bleiben"); Ist.Gleich(0, start, "der Ausgangspunkt gilt nicht als erreicht"); Ist.Wahr(fragen > 100, "genug Fragen"); Ist.Wahr(falsch.Count == 0, string.Join("; ", falsch.Take(4)));
    }

    /// <summary>Fund 68: Sich hochzuziehen gibt es nur, wo es frei wirklich schwer ist.</summary>
    [Pruefung("test")]
    public static void Haken_nur_wo_es_frei_schwer_ist()
    {
        using var k = BergtourTests.Kern(51, 2, 7, BergtourTests.Nordwand); var t = k.Bergtour!; var g = t.Gruppen[0]; IReadOnlyList<Mitglied> leute = g.Leute; int ja = 0, nein = 0; var r = k.Unterwegs.Rechnung; var wann = new DateTime(1966, 7, 20, 10, 0, 0);
        for (int i = 0; i < g.Auf.Stellen.Count; i++)
        {
            bool darf = (bool)Rufe(t, "HakenErlaubt", leute, g.Auf, i, wann)!; var naechste = g.Auf.Stellen.Skip(i).Take(3).Where(s => s.Klettern && s.Pendel is null).Select(s => leute.Select(l => r.Summe(l.Geher, s, DateOnly.FromDateTime(wann), 10)).MaxBy(p => p.Summe)).ToArray();
            if (darf) { ja++; Ist.Wahr(naechste.Any(p => r.HakenErlaubt(p)), $"Stelle {i}"); } else nein++;
        }
        Ist.Wahr(nein > 0, $"{ja} mal erlaubt, {nein} mal nicht");
    }

    /// <summary>Fund 85: Halbe Rationen gibt es nur, solange noch etwas da ist.</summary>
    [Pruefung("test")]
    public static void Halbe_Rationen_nur_wenn_etwas_da_ist()
    {
        int Halbe(double rationen) { using var k = BergtourTests.Kern(61, 2, 6, BergtourTests.Nordwand); var t = k.Bergtour!; var g = t.Gruppen[0]; foreach (var l in g.Leute) l.Rationen = rationen; int zahl = 0; for (int n = 0; n < 400 && t.Schritt(); n++) { zahl += t.Ereignisse.Count(e => e.Kennung == "berg.halbe_rationen"); t.Ereignisse.Clear(); if ((g.Jetzt - g.Beginn).TotalHours > 60) break; } return zahl; }
        Ist.Gleich(0, Halbe(0), "nichts mehr da"); Ist.Gleich(0, Halbe(.05), "ein paar Krümel"); Ist.Wahr(new[] { .9, 1.4, 1.9, 2.4 }.Any(r => Halbe(r) > 0), "es wird knapp");
    }

    // ---- Kleinkram (Fund 47) ----

    [Pruefung]
    public static void Verloren_wird_ueberall_nach_derselben_Regel()
    {
        using var k = BergtourTests.Kern(71, 2, 6, BergtourTests.Nordwand); var g = k.Bergtour!.Gruppen[0].Leute[0].Geher; var r = k.Unterwegs.Regeln; var w = new Zufall("kleinkram"); int weg = 0, brille = 0; const int Mal = 20000;
        for (int i = 0; i < Mal; i++) { g.Koerper.HandschuhWeg = g.Koerper.BrilleWeg = false; if (Kleinkram.Verliert(g, r, () => true, false, false, w) is { } x) { weg++; if (x == Teil.Brille) brille++; } }
        Ist.Wahr(Math.Abs(weg / (double)Mal - r.Verliert) < .005, $"{weg} von {Mal}"); Ist.Wahr(brille > weg / 3 && brille < weg * 2 / 3, $"{brille} mal die Brille"); g.Koerper.BrilleWeg = true; Kleinkram.Blendet(k.Koerperregeln, g.Koerper, true, true, 12, w, null); Ist.Wahr(g.Koerper.Leiden.Any(l => l.Art == Zustandsart.Schneeblindheit), "ohne Brille in der Sonne auf Schnee");
    }

    [Pruefung]
    public static void Auch_am_Pol_geht_etwas_verloren()
    {
        using var k = KletterHilfe.Neu(3); Abenteuer.Abenteuerlauf.BrauchtKarten(k); int weg = 0, touren = 0, tage = 0; for (int nr = 0; nr < 25; nr++) { var a = Abenteuer.Abenteuerlauf.Starte(k, "ADV_ANTARCTICA_SOUTH_POLE_SKI_TO_THE_SOUTH_POLE", 6, nr); touren++; for (int t = 0; t < 200 && !a.Fertig; t++) { tage++; a.Tag(); } weg += a.Ereignisse.Count(e => e.Kennung is "abenteuer.brille_weg" or "abenteuer.handschuh_weg"); } Ist.Wahr(weg > 0, $"{weg} mal in {touren} Touren mit {tage} Tagen");
    }

    // ---- Wetter und Rettung nach dem Zielberg ----

    /// <summary>Fund 109: Auf der gemeinsamen Karte hat der Shishapangma das Wetter Tibets und der Langtang Lirung sein eigenes, auch nach dem Laden.</summary>
    [Pruefung]
    public static void Das_Wetter_gehoert_zum_Zielberg()
    {
        string? karte = Karten.Ordner(Ort.Wurzel()).SelectMany(Directory.GetDirectories).Select(x => Path.GetFileName(x)!).FirstOrDefault(x => x.StartsWith("massiv_107_")); if (karte is null) throw new PruefungFaelltAus("die Karte 107 liegt nicht daneben"); using var k = Karte(karte, 1990); var g = k.Gelaende!; var w = k.Welt!.Wetter; string sonst = k.Welt.Zone; int andere = 0;
        foreach (string ziel in g.Routen.Select(r => r.Ziel).Distinct()) if (w.ZoneAmBerg(ziel) is { } zone) { k.BaueWelt(1990, 1, ziel); Ist.Gleich(zone, k.Welt!.Zone, ziel); if (zone == sonst) continue; if (andere++ > 0) continue; using var b = KletterHilfe.Neu(2); b.Betrete(karte); b.Uebernehme(System.Text.Json.JsonSerializer.Deserialize<Spielstand>(System.Text.Json.JsonSerializer.Serialize(k.Speicherstand()))!); Ist.Gleich(zone, b.Welt!.Zone, "nach dem Laden"); }
        Ist.Wahr(andere > 0, "zwei Zonen auf einer Karte");
    }

    /// <summary>Fund 103: Wer am Everest von Norden kommt, hat die Rettung von dort.</summary>
    [Pruefung]
    public static void Die_Rettung_kommt_von_der_richtigen_Seite()
    {
        if (Leiten.EverestKarte.Kern() is not { } k) throw new PruefungFaelltAus("die Karte des Everest liegt nicht daneben"); using var _ = k; k.BaueWelt(2010, 1); var g = k.Gelaende!; int nord = 0, sued = 0;
        foreach (var r in g.Routen.Where(r => r.Felder.Length > 1 && r.Ziel.EndsWith("MOUNT_EVEREST"))) { var land = (string?)Rufe(k, "Seitenland", r.Ziel, r.Felder[0], r.Felder[^1]); if (land is null) { sued++; continue; } nord++; k.LandDerSeite = land; Ist.Wahr(k.Rettungsdienst.Region.Length > 0, land); } k.LandDerSeite = null;
        Ist.Wahr(nord > 0 && sued > 0, $"{nord} von Norden, {sued} von Süden");
    }
}
