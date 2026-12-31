using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Karriere.Fix11;
using static MountainMaster.Tests.Karriere.Expeditionen.Expeditionsprobe;

namespace MountainMaster.Tests.Karriere.Expeditionen;

/// <summary>Was ein Erdbeben mit Expeditionen macht (AUFTRAG_LAWINEN, Teil 2).</summary>
public static class BebenTests
{
    private static Erdbeben? _k; private static long _s;
    private static Erdbeben Kalender(long saat) { if (_k is null || _s != saat) (_k, _s) = (Erdbeben.Aus(KletterHilfe.Neu(1).Daten!, saat), saat); return _k; }
    /// <summary>Eine Welt, in der am Everest zwischen April 1963 und Dezember 1964 die Erde bebt, das erste Mal stark oder mittel.</summary>
    private static (Karrierewelt K, int Ich, int Leiter, int[] Freunde, DateOnly Tag, string Lage) Welt(bool stark, int ab = 100, int bis = 330, string ziel = Everest)
    {
        string lage = ""; { var p = Weltprobe.Neu(80, 3, WeiterspielenTests.MitFragen, true); lage = p.Zeit.Wetterlage(ziel); }
        var von = new DateOnly(1963, 1, 1); for (long s = 100; s < 3000; s++)
        {
            var l = Kalender(s).Zwischen(lage, von, new DateOnly(1964, 12, 31)); if (l.Count == 0 || (l[0].Staerke == Bebenstaerke.Stark) != stark || l[0].Tag.DayNumber - von.DayNumber < ab || l[0].Tag.DayNumber - von.DayNumber > bis) continue;
            var (k, ich, leiter, f) = Lage(saat: s); return (k, ich, leiter, f, l[0].Tag, lage);
        }
        throw new PruefungFehlt("keine Saat mit so einem Beben");
    }
    /// <summary>Eine Fahrt mit fertiger Genehmigung, die an diesem Tag am Berg ankommt.</summary>
    private static Fahrt Los(Karrierewelt k, int leiter, int[] leute, DateOnly bergAb, int tage, string ziel = Everest) { Fahrt? f = null; k.Verteiler.Schritt(() => { int hin = k.Zeit.Reise(leiter, ziel, bergAb).TageHin; f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Expedition, ziel, "", leiter, leute, bergAb.AddDays(-hin), tage)).Fahrt ?? throw new PruefungFehlt("die Fahrt ging nicht"); }); var a = Innen.Feld<System.Collections.IDictionary>(k.Expeditionen, "_antrag"); var neu = Activator.CreateInstance(a.GetType().GetGenericArguments()[1], true)!; foreach (var (n, x) in new (string, object)[] { ("Fahrt", f!.Nr), ("Ziel", f.Ziel), ("Land", "Nepal"), ("Erteilt", true), ("Preis", 3000) }) Innen.Setze(neu, n, x); a[f!.Nr] = neu; return f!; }

    [Pruefung]
    public static void Ein_starkes_Beben_toetet_oft_mehrere_und_zwei_von_drei_brechen_ab()
    {
        // Viele Teams zugleich, immer dasselbe Beben: Wer es übersteht, sieht man erst danach
        var (k, _, _, _, tag, lage) = Welt(true); int teams = 0, ab = 0, tot = 0, leute = 0, mehrere = 0, getroffen = 0; var fahrten = new List<Fahrt>(); BebenInDerGegend? b = null; k.Verteiler.Hoere<BebenInDerGegend>("pruefung", m => { if (m.Lage == lage) b ??= m; }); var amBerg = new Dictionary<int, int[]>();
        for (int i = 0; i < 45; i++) { var t = Enumerable.Range(0, 5).Select(_ => Mensch(k)).ToArray(); fahrten.Add(Los(k, t[0], t, tag.AddDays(-32), 70)); }
        while (k.Heute < tag.AddDays(-1)) { k.Weiter(1); Raeume(k); } foreach (var f in fahrten.Where(f => f.Stand == Fahrtstand.AmBerg)) amBerg[f.Nr] = f.Leute.Where(k.Bestand.Lebt).ToArray(); while (k.Heute < tag) { k.Weiter(1); Raeume(k); }
        foreach (var f in fahrten.Where(f => amBerg.ContainsKey(f.Nr))) { teams++; int t = amBerg[f.Nr].Count(w => !k.Bestand.Lebt(w)); leute += amBerg[f.Nr].Length; tot += t; if (t > 0) { getroffen++; Ist.Wahr(f.Stand != Fahrtstand.AmBerg, "wen es trifft, der bricht ab"); } if (t > 1) mehrere++; if (f.Stand != Fahrtstand.AmBerg) ab++; }
        Console.WriteLine($"  {teams} Teams, {leute} Leute, {tot} Tote in {getroffen} Teams, {mehrere} mal mehrere, {ab} brechen ab"); Ist.Wahr(teams >= 30, "genug Teams am Berg: " + teams); Ist.Wahr(b is { Stark: true } && b.Bergsteiger >= leute, "gemeldet mit allen, die dort waren"); Ist.Gleich(tot, b!.Tote.Count + b.Vermisste.Count, "jeder Tote steht in der Meldung"); Ist.Wahr(ab > teams * .5 && ab < teams * .85, "ungefähr zwei von drei"); Ist.Wahr(tot < leute * .08, "die meisten überstehen es");
        // Wie oft es den Einzelnen trifft, über viele Tage gezählt. Die Hälfte ist oben, im Basislager gilt ein Viertel
        foreach (bool stark in new[] { true, false }) { int wen = 0, alle = 0, treffer = 0, zusammen = 0; foreach (var f in fahrten.Where(f => amBerg.ContainsKey(f.Nr))) for (var t = tag.AddDays(-10); t <= f.BergBis; t = t.AddDays(1)) { var w = (int[])Innen.Rufe(k.Expeditionen, "Trifft", f, t, stark)!; wen += w.Length; alle += f.Leute.Count(k.Bestand.Lebt); if (w.Length > 0) treffer++; if (w.Length > 1) zusammen++; } double anteil = wen / (double)alle; Console.WriteLine($"  {(stark ? "stark" : "mittel")}: {anteil:0.0000} je Person, {zusammen} von {treffer} mal mehrere"); if (stark) { Ist.Wahr(anteil is > .008 and < .021, "stark bis zu 2 von 100"); Ist.Wahr(zusammen > treffer * .5, "meistens mehrere zugleich"); } else Ist.Wahr(anteil is > .0002 and < .0035, "mittel ein Zehntel davon"); }
    }

    [Pruefung]
    public static void Danach_faehrt_vier_Wochen_niemand_Neues_und_der_Weg_ist_acht_Wochen_doppelt_so_lang()
    {
        var (k, ich, leiter, f, tag, lage) = Welt(true); int vor = k.Zeit.Reise(leiter, Everest, tag.AddDays(5)).TageHin; double weg = k.Zeit.Reise(leiter, Everest, tag.AddDays(5)).Gehtage; Ist.Wahr(!k.Expeditionen.BebenSperre(Everest, tag.AddDays(5)), "vorher weiß es niemand");
        var bald = Los(k, leiter, new[] { leiter, f[0], f[1] }, tag.AddDays(30), 40); var spaeter = Los(k, f[2], new[] { f[2], f[3] }, tag.AddDays(100), 40); int abreise = (bald.Abreise.DayNumber - tag.DayNumber); while (k.Heute < tag) { k.Weiter(1); Raeume(k); }
        Ist.Wahr(k.Expeditionen.BebenSperre(Everest, tag.AddDays(5)) && k.Expeditionen.BebenSperre(Everest, tag.AddDays(28)) && !k.Expeditionen.BebenSperre(Everest, tag.AddDays(29)), "vier Wochen"); Ist.Wahr(k.Expeditionen.AnmarschMal(Everest, tag.AddDays(56)) == 2 && k.Expeditionen.AnmarschMal(Everest, tag.AddDays(57)) == 1, "acht Wochen"); Ist.Wahr(k.Expeditionen.HubschrauberMal(Everest, tag.AddDays(10)) == .25 && k.Expeditionen.HubschrauberMal(Everest, tag.AddDays(11)) == 1, "zehn Tage"); var neu = k.Zeit.Reise(leiter, Everest, tag.AddDays(5)); Ist.Gleich(2 * weg, neu.Gehtage, "doppelt so lang"); Ist.Gleich(vor, neu.TageHin, "die Reise bis dorthin bleibt gleich");
        Ist.Wahr(!k.Expeditionen.BebenSperre("OBJ_ALPS_BERNESE_ALPS_EIGER", tag.AddDays(5)), "in den Alpen nicht"); Ist.Wahr(abreise <= 28 && (bald.Stand == Fahrtstand.Geplatzt || bald.Abreise > tag.AddDays(200)), $"die baldige Fahrt geht nicht los: {bald.Stand} {bald.Abreise}"); Ist.Gleich(Fahrtstand.Geplant, spaeter.Stand, "die späte bleibt");
    }

    [Pruefung]
    public static void Der_Spieler_zuhause_entscheidet_ob_er_faehrt_verschiebt_oder_etwas_anderes_sucht()
    {
        foreach (var wahl in new[] { "beben_fahren", "beben_verschieben", "beben_anders" })
        {
            var (k, ich, leiter, f, tag, _) = Welt(true); var x = Los(k, ich, new[] { ich, f[0], f[1] }, tag.AddDays(45), 40); while (k.Heute < tag) { k.Weiter(1); foreach (var o in k.Fragen.Offen.Where(o => o.Art != "expeditionen/beben").ToArray()) k.Fragen.NimmZurueck(o.Nr); } var q = Offen(k, "beben"); if (wahl == "beben_fahren") Console.WriteLine("  " + Satz(k, q)); var alt = x.Abreise; var berg = x.BergAb; Antworte(k, q, wahl);
            if (wahl == "beben_fahren") { Ist.Gleich(alt, x.Abreise, "er fährt zur selben Zeit los"); Ist.Wahr(x.Stand == Fahrtstand.Geplant && x.BergAb >= berg, "und braucht länger"); } else if (wahl == "beben_verschieben") Ist.Wahr(x.Stand == Fahrtstand.Geplatzt || x.Abreise > alt.AddDays(200), "ein Jahr später: " + x.Stand + " " + x.Abreise); else Ist.Gleich(Fahrtstand.Geplatzt, x.Stand, "abgesagt");
        }
    }

    [Pruefung]
    public static void Wer_mitfaehrt_erfaehrt_es_und_darf_zuhause_bleiben()
    {
        var (k, ich, leiter, f, tag, _) = Welt(true, 5, 40); var x = Los(k, leiter, new[] { leiter, ich, f[0], f[1] }, tag.AddDays(40 + k.Zeit.Reise(leiter, Everest, tag).TageHin), 40); while (k.Heute < tag) { k.Weiter(1); foreach (var o in k.Fragen.Offen.Where(o => o.Art != "expeditionen/beben").ToArray()) k.Fragen.NimmZurueck(o.Nr); } Ist.Gleich(leiter, x.Leiter, "der Leiter ist noch derselbe"); var q = Offen(k, "beben"); Console.WriteLine("  " + Satz(k, q)); Antworte(k, q, "beben_absagen"); Ist.Wahr(!x.Leute.Contains(ich), "er bleibt zuhause"); Ist.Gleich(Fahrtstand.Geplant, x.Stand, "die anderen fahren");
    }

    [Pruefung]
    public static void Wer_abbricht_bekommt_die_Genehmigung_im_naechsten_Jahr_zur_halben_Gebuehr()
    {
        const string Rakaposhi = "OBJ_KARAKORAM_RAKAPOSHI_HARAMOSH_MOUNTAINS_RAKAPOSHI"; var (k, ich, leiter, f, tag, _) = Welt(true, ziel: Rakaposhi); var x = Los(k, ich, new[] { ich, f[0], f[1], f[2] }, tag.AddDays(-32), 70, Rakaposhi); int voll = k.Expeditionen.Genehmigung(ich, Rakaposhi, new DateOnly(tag.Year + 1, 5, 1), 4).Preis; Console.WriteLine($"  {tag} {voll} M"); while (k.Heute < tag) { k.Weiter(1); foreach (var o in k.Fragen.Offen.Where(o => o.Art != "expeditionen/beben").ToArray()) k.Fragen.NimmZurueck(o.Nr); }
        if (x.Stand == Fahrtstand.AmBerg) { var q = Offen(k, "beben"); Console.WriteLine("  " + Satz(k, q)); Antworte(k, q, "beben_abbrechen"); } Ist.Wahr(x.Stand != Fahrtstand.AmBerg, "sie gehen heim"); Ist.Wahr(voll > 0, "dort kostet es etwas"); Ist.Gleich((int)Math.Round(voll / 2.0), k.Expeditionen.Genehmigung(ich, Rakaposhi, new DateOnly(tag.Year + 1, 5, 1), 4).Preis, "die Hälfte im nächsten Jahr"); Ist.Gleich(voll, k.Expeditionen.Genehmigung(leiter, Rakaposhi, new DateOnly(tag.Year + 1, 5, 1), 4).Preis, "für andere der ganze Preis");
        var h = Weltprobe.NachDemLaden(k); Ist.Gleich((int)Math.Round(voll / 2.0), h.Expeditionen.Genehmigung(ich, Rakaposhi, new DateOnly(tag.Year + 1, 5, 1), 4).Preis, "auch nach dem Laden");
    }

    [Pruefung]
    public static void Trotz_Beben_gefahren_oder_geblieben_und_heil_wieder_heim()
    {
        foreach (bool dort in new[] { false, true })
        {
            var (k, ich, leiter, f, tag, _) = Welt(true, dort ? 60 : 20, 330); var x = Los(k, ich, new[] { ich, f[0], f[1], f[2] }, dort ? tag.AddDays(-20) : tag.AddDays(35 + k.Zeit.Reise(ich, Everest, tag).TageHin), 60); var l = new List<string>(); while (k.Heute < tag) { k.Weiter(1); foreach (var o in k.Fragen.Offen.Where(o => o.Art != "expeditionen/beben").ToArray()) k.Fragen.NimmZurueck(o.Nr); }
            Antworte(k, Offen(k, "beben"), dort ? "beben_bleiben" : "beben_fahren"); if (dort) Ist.Gleich(Fahrtstand.AmBerg, x.Stand, "sie bleiben"); l = BisHeim(k, x); Ist.Gleich(Fahrtstand.Vorbei, x.Stand, "bis zur Heimkehr"); Console.WriteLine($"  {(dort ? "geblieben" : "gefahren")}: {string.Join(" | ", l.Where(t => !t.Contains('/')).Distinct().TakeLast(3))}");
        }
    }

    [Pruefung]
    public static void Ein_mittleres_Beben_haelt_niemanden_auf_und_kommt_nur_mit_Toten_in_die_Zeitung()
    {
        var (k, _, leiter, f, tag, lage) = Welt(false); int beben = 0; BebenInDerGegend? b = null; k.Verteiler.Hoere<BebenInDerGegend>("pruefung", m => { if (m.Lage == lage) { beben++; b = m; } }); while (k.Heute < tag) { k.Weiter(1); Raeume(k); } Ist.Gleich(1, beben, "genau einmal"); Ist.Wahr(b is { Stark: false }, "ein mittleres"); Ist.Wahr(!k.Expeditionen.BebenSperre(Everest, tag.AddDays(3)) && k.Expeditionen.AnmarschMal(Everest, tag.AddDays(3)) == 1, "niemand bleibt weg");
    }
}
