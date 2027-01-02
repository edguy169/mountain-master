using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Gefahren;

namespace MountainMaster.Tests;

/// <summary>SPIELTEST-2 Teil D, Punkt 2 (LAWINEN L7): Was der Spieler von Lawinen und Beben sieht und wählen kann.</summary>
public static class LawinenSeitenTests
{
    private const string MontBlanc = "massiv_05_mont_blanc";
    private static string S(JsonNode? n) => n?.GetValue<string>() ?? "";
    private static string Hier(GanzeTour t) => t.Drueber ?? t.Seite;
    /// <summary>Mit MM_STAENDE bleibt der Spielstand liegen, damit die Probe im Browser genau dort weitermacht.</summary>
    private static void Lege(GanzeTour t, string name)
    {
        if (Environment.GetEnvironmentVariable("MM_STAENDE") is not { Length: > 0 } ziel) return; Ist.Wahr(t.Kern.Speichere(), "gespeichert"); string neu = Directory.GetFiles(t.Ordner, "*.json", SearchOption.AllDirectories).Where(f => Path.GetFileName(f) != "einstellungen.json").OrderByDescending(File.GetLastWriteTimeUtc).First();
        Directory.CreateDirectory(ziel); File.Copy(neu, Path.Combine(ziel, name + ".json"), true);
    }
    private static void Setze(GanzeTour t, DateTime um, Bebenstaerke s = Bebenstaerke.Stark) { BebenTests.Setze(t.Kern.Welt!, um, s); typeof(Unterwegs).GetField("_bebenAb", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.SetValue(t.Kern.Unterwegs, DateTime.MaxValue); }
    private static void Geh(GanzeTour t)
    {
        if (Hier(t) == Seitennamen.AmBerg) t.Klick("wahl", ("nr", t.Werte["wahl"]!.AsArray().First(w => w!["geht"]!.GetValue<bool>())!["nr"]!.GetValue<int>())); else if (Hier(t) == Seitennamen.Frage) t.Klick("antwort", ("nr", 0)); else if (Hier(t) == Seitennamen.Expedition) t.Klick("jetzt", ("nr", 0), ("knopf", 0));
    }
    private static GanzeTour Los(int nr, int monat, int leute = 3, int jahr = 1985)
    {
        if (Ort.Karte(MontBlanc) is null) throw new PruefungFaelltAus(MontBlanc + " ist hier nicht da"); var t = new GanzeTour(nr); Spieltest.StelleEin(t, new Spieltest.Plan(MontBlanc, "MONT_BLANC", "", jahr, monat, "Alpine style", false, leute)); t.Klick("los"); for (int i = 0; i < 4 && Hier(t) != Seitennamen.AmBerg; i++) Geh(t); return t;
    }

    /// <summary>Vor einem erkannten Lawinenhang wählt man zusammen, mit Abstand oder einzeln. Die Zeit ändert sich gleich, und nach dem Laden steht dasselbe da.</summary>
    [Pruefung("test")]
    public static void Mit_Abstand_durch_den_Lawinenhang()
    {
        int gefunden = 0; 
        for (int nr = 1; nr <= 24 && gefunden < 2; nr++)
        {
            using var t = Los(nr, new[] { 3, 4, 5, 6 }[nr % 4]); bool da = false;
            for (int n = 0; n < 80 && Hier(t) == Seitennamen.AmBerg; n++)
            {
                if (!da && t.Werte["abstand"]!.AsArray() is { Count: 3 } a)
                {
                    da = true; gefunden++; Lege(t, "lawinenhang"); int vorher = a.ToList().FindIndex(x => x!["an"]!.GetValue<bool>()); Ist.Wahr(vorher > 0, "vorgeschlagen ist mit Abstand oder einzeln"); var g = t.Kern.Bergtour!.Gruppen[0]; var zeiten = new List<string>();
                    foreach (int i in new[] { 0, 1, 2 }) { if (i != Array.FindIndex(t.Werte["abstand"]!.AsArray().ToArray(), x => x!["an"]!.GetValue<bool>())) t.Klick("abstand", ("nr", i)); Ist.Gleich(i, Array.FindIndex(t.Werte["abstand"]!.AsArray().ToArray(), x => x!["an"]!.GetValue<bool>()), "gewählt"); zeiten.Add(string.Join(" / ", t.Werte["wahl"]!.AsArray().Select(w => S(w!["name"]) + " " + S(w["zeit"]) + " " + S(w["meinung"])))); }
                    foreach (var z in zeiten) Console.WriteLine("       " + z); t.Klick("abstand", ("nr", 1)); t.Lade(); Ist.Wahr(t.Werte["abstand"]!.AsArray()[1]!["an"]!.GetValue<bool>(), "auch nach dem Laden");
                }
                Geh(t);
            }
        }
        Console.WriteLine($"       {gefunden} Hänge"); Ist.Wahr(gefunden > 0, "es gibt solche Hänge");
    }

    /// <summary>Kleine Lawinen in der Nähe stehen in der Szene, gesehen oder gehört.</summary>
    [Pruefung("test")]
    public static void Kleine_Lawinen_stehen_in_der_Szene()
    {
        var saetze = new SortedDictionary<string, int>(); int tage = 0, alle = 0, touren = 0;
        for (int nr = 1; nr <= 30 && saetze.Count < 1; nr++)
        {
            using var t = new GanzeTour(nr); Spieltest.StelleEin(t, new Spieltest.Plan("massiv_06_eiger_moench_jungfrau", "OBJ_ALPS_BERNESE_ALPS_EIGER", nr % 2 == 0 ? "1938" : "West", 1985, 6 + nr % 3, "Alpine style", false, 2)); t.Klick("los"); for (int i = 0; i < 4 && Hier(t) != Seitennamen.AmBerg; i++) Geh(t); if (Hier(t) != Seitennamen.AmBerg) continue; touren++; t.Klick("spielweise", ("nr", 0));
            var ab = DateOnly.FromDateTime(t.Kern.Bergtour!.Gruppen[0].Jetzt); for (int d = 0; d < 3; d++) { tage++; alle += t.Kern.Unterwegs.Gefahren.Kleine!.Tag(ab.AddDays(d)).Count(); }
            for (int n = 0; n < 80 && Hier(t) == Seitennamen.AmBerg; n++)
            {
                if (t.Kern.Szenen is { Offen: { } offen }) foreach (var x in offen.Ergebnis.Concat(offen.Jetzt).Where(x => x.Kennung.StartsWith("berg.kleine_lawine", StringComparison.Ordinal))) { saetze[x.Kennung] = saetze.GetValueOrDefault(x.Kennung) + 1; Ist.Wahr(S(t.Werte["text"]).Contains(t.Kern.Szenen.Text(x), StringComparison.Ordinal), "steht auf der Seite"); if (saetze[x.Kennung] == 1) Lege(t, x.Kennung[5..]); }
                Geh(t);
            }
        }
        Console.WriteLine($"       {touren} Touren, {alle} kleine Lawinen an {tage} Tagen, Sätze: {string.Join(", ", saetze.Select(x => x.Key + " " + x.Value))}"); Ist.Wahr(saetze.Count > 0, "mindestens eine steht da");
    }

    /// <summary>Ein starkes Beben, während sie unterwegs sind: Es steht in der Szene, und danach wird gefragt.</summary>
    [Pruefung("test")]
    public static void Beben_unterwegs()
    {
        foreach (var staerke in new[] { Bebenstaerke.Mittel, Bebenstaerke.Stark })
        {
            int nr = 1; var t = Los(nr, 7); while (Hier(t) != Seitennamen.AmBerg) { t.Dispose(); Ist.Wahr(++nr < 12, "keiner geht los"); t = Los(nr, 7); }
            using var _ = t; Setze(t, t.Kern.Bergtour!.Gruppen[0].Jetzt.AddMinutes(20), staerke); bool gebebt = false; var saetze = Enumerable.Range(1, 3).Select(i => t.Kern.Texte.Hole((staerke == Bebenstaerke.Stark ? "berg.beben_stark_" : "berg.beben_") + i)).ToArray();
            for (int n = 0; n < 10 && Hier(t) == Seitennamen.AmBerg && !gebebt; n++) { Geh(t); gebebt = S(t.Werte.TryGetPropertyValue("text", out var x) ? x : null)is { Length: > 0 } da && saetze.Any(da.Contains); } if (Hier(t) == Seitennamen.AmBerg) Console.WriteLine("       " + S(t.Werte["text"]) + " -> " + string.Join(" / ", t.Werte["wahl"]!.AsArray().Select(w => S(w!["name"]))));
            Ist.Wahr(gebebt, staerke + ": es steht da"); Ist.Wahr(t.Werte["wahl"]!.AsArray().Count > 1, "und man kann wählen"); if (staerke == Bebenstaerke.Stark) Lege(t, "beben_tour"); t.Lade();
        }
    }

    /// <summary>Als Leiter einer Expedition wird man nach einem starken Beben gefragt: weitermachen, abwarten oder alle hinunter.</summary>
    [Pruefung("test")]
    public static void Beben_auf_der_Expedition()
    {
        using var t = new GanzeTour(4); Spieltest.StelleEin(t, Spieltest.Plaene["everest"]); t.Klick("los"); for (int i = 0; i < 3 && Hier(t) == Seitennamen.Frage; i++) t.Klick("antwort", ("nr", 0));
        foreach (int antwort in new[] { 1, 0, 2 })
        {
            var x = t.Kern.Expedition!; Setze(t, x.Heute.ToDateTime(new TimeOnly(10, 30))); for (int n = 0; n < 12 && x.Bebenfrage is null; n++) { if (Hier(t) == Seitennamen.Frage) t.Klick("antwort", ("nr", 0)); else t.Klick("vorspulen", ("wie", "tag")); }
            Ist.Wahr(x.Bebenfrage is not null, "gefragt"); for (int n = 0; n < 3 && t.Werte["antworten"]?.AsArray().Count == 2; n++) t.Klick("antwort", ("nr", 0)); /* am selben Tag kann noch eine andere Frage davor stehen, etwa ob er krank weitermacht */ Ist.Gleich(Seitennamen.Frage, Hier(t), "als Blatt"); Console.WriteLine($"       {S(t.Werte["titel"])} {t.Werte["antworten"]!.ToJsonString()}"); Ist.Gleich(3, t.Werte["antworten"]!.AsArray().Count, "drei Antworten"); if (antwort == 1) { Lege(t, "beben_expedition"); t.Lade(); x = t.Kern.Expedition!; }
            t.Klick("antwort", ("nr", antwort)); Ist.Wahr(x.Bebenfrage is null, "beantwortet"); if (antwort == 1) Console.WriteLine("       heute: " + S(t.Werte["heute"])); if (antwort != 2) { t.Lade(); x = t.Kern.Expedition!; } if (antwort == 2) Ist.Wahr(x.NachBebenHeim, "sie fahren heim"); else Ist.Gleich(Expeditionsstand.Laeuft, x.Stand, "es geht weiter");
        }
    }

    /// <summary>Im Bericht steht je Lawine ein Satz mit allem, was man danach darüber weiß.</summary>
    [Pruefung("test")]
    public static void Lawinen_im_Bericht()
    {
        using var t = Los(5, 7, 4); var l = t.Kern.Bergtour!.Gruppen[0].Leute.Select(m => m.Nummer).ToArray(); var tag = DateOnly.FromDateTime(t.Kern.Bergtour.Gruppen[0].Jetzt); string Vor(int i) => t.Kern.Kartei.Finde(l[i])!.Vorname;
        void Dazu(Lawinenstufe s, int vorn, int loest, int[] weg, int[] da, Abstand gang, bool seil, int[] warnt, DateOnly wann) => t.Kern.Berglawinen.Add(new Tourlawine(wann, 9, new Lawinenhergang(s, 1, 0, vorn, loest, weg, da, gang, seil), warnt));
        Dazu(Lawinenstufe.Gross, l[0], l[1], new[] { l[0], l[1] }, new[] { l[2], l[3] }, Abstand.MitAbstand, false, new[] { l[2] }, tag); Dazu(Lawinenstufe.Ruhig, -1, -1, new[] { l[3] }, Array.Empty<int>(), Abstand.Zusammen, false, Array.Empty<int>(), tag); Dazu(Lawinenstufe.Gross, 9999, 9999, new[] { 9999 }, Array.Empty<int>(), Abstand.Zusammen, false, Array.Empty<int>(), tag); Dazu(Lawinenstufe.Gross, l[0], l[0], l, Array.Empty<int>(), Abstand.Zusammen, true, Array.Empty<int>(), tag.AddDays(-400));
        Lege(t, "vor_bericht"); t.Klick("spielweise", ("nr", 2)); for (int n = 0; n < 60 && Hier(t) != Seitennamen.Bericht; n++) { if (Hier(t) == Seitennamen.Expedition) { var j = t.Werte["jetzt"]!.AsArray(); int k = j[0]!["knoepfe"]!.AsArray().Count - 1; t.Klick("jetzt", ("nr", 0), ("knopf", k)); } else Geh(t); }
        Ist.Gleich(Seitennamen.Bericht, Hier(t), "Bericht"); var z = t.Werte["zeilen"]!.AsArray().Where(x => S(x!["name"]) == "Avalanche").Select(x => S(x!["wert"])).ToArray(); foreach (string x in z) Console.WriteLine("       " + x); Ist.Wahr(z.Length >= 2 && z.Any(x => x.Contains(Vor(1) + " set it off") && x.Contains(Vor(2) + " had warned")) && !z.Any(x => x.Contains("roped")), "nur die eigenen, mit allen Angaben"); t.Lade();
    }
}
