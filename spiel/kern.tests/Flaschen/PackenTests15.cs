using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Seiten.Spiel;

namespace MountainMaster.Tests;

/// <summary>EICHEN-P: Was beim Packen steht, gilt auch am Berg (FIX-14, Funde 64, 66 und 85, zuerst von S4e behoben), und auf der Packliste steht, wer mit Flasche geht.</summary>
public static class Packen15Tests
{
    private static string S(JsonNode? n) => n!.GetValue<string>();
    private static readonly Spieltest.Plan Everest = Spieltest.Plaene["everest"];
    private static void Flaschen(GanzeTour t, bool ja) { t.Klick("zurueck"); t.Klick("zurueck"); string Steht() => S(t.Werte["zeilen"]!.AsArray().First(z => S(z!["id"]) == "flaschen")!["wert"]); if (Steht() == "Yes" != ja) t.Klick("zeile_aendern", ("zeile", "flaschen"), ("richtung", 1)); Ist.Gleich(ja ? "Yes" : "No", Steht(), "die Wahl"); t.Klick("weiter"); t.Klick("weiter"); }
    private static string[] Lager(GanzeTour t) => t.Werte["lager"]!.AsArray().Select(l => S(l!["name"]) + ": " + S(l["was"])).ToArray();

    /// <summary>Die Wahl, auch hin und zurück, kommt beim Packen an, und die Zahl der Lager ist dieselbe wie danach am Berg. Vorher blieb nach dem Umstellen der alte Plan stehen.</summary>
    [Pruefung("test")]
    public static void F66_F85_Beim_Packen_steht_dieselbe_Planung_wie_im_Basislager()
    {
        foreach (var (jahr, stufe) in new[] { (1975, "Strong"), (1985, "Elite"), (2015, "Strong") }) foreach (bool mit in new[] { true, false })
        {
            using var t = new GanzeTour(3); Stelle(t, stufe, Everest with { Jahr = jahr }); Flaschen(t, !mit); _ = Lager(t); Flaschen(t, mit); var pack = Lager(t); var zeilen = Zeilen(t); t.Klick("los"); for (int i = 0; i < 4 && t.Kern.Expedition is null; i++) t.Klick("antwort", ("nr", 0)); var x = t.Kern.Expedition!;
            Console.WriteLine($"       {jahr} {(mit ? "mit" : "ohne")}: {pack.Length} Lager, {string.Join(" | ", zeilen.Select(z => z.Wer + " " + z.Wert))}"); Ist.Gleich(x.Letztes, pack.Length, "gleich viele Lager"); 
            for (int i = 0; i < pack.Length; i++) { var b = x.Plan.Bedarf[i]; Ist.Gleich(b.Flaschen >= 1, pack[i].Contains("oxygen", StringComparison.Ordinal), $"Flaschen in Lager {i + 1}: {pack[i]}"); if (b.Flaschen >= 1) Ist.Wahr(pack[i].Contains(Math.Round(b.Flaschen) + (x.Plan.Flaschen ? " oxygen" : " emergency"), StringComparison.Ordinal), pack[i] + " statt " + b.Flaschen); }
            foreach (var l in x.Leute.Where(l => !l.Hochtraeger)) Ist.Gleich(x.MitFlasche(l) ? "With bottles" : "Without", zeilen.First(z => z.Nr == l.Nummer).Wert, l.M.Wer.Name); Ist.Gleich(mit, x.MitFlasche(x.Leute.First(l => l.M.Spieler)), "für den Spieler gilt seine Wahl");
        }
    }
    private sealed record Flaschenzeile(int Nr, string Wer, string Wert, bool Frei);
    private static Flaschenzeile[] Zeilen(GanzeTour t) => t.Werte["zeilen"]!.AsArray().Where(z => S(z!["id"]).StartsWith("flasche_", StringComparison.Ordinal)).Select(z => new Flaschenzeile(int.Parse(S(z!["id"])[8..]), S(z["name"]), S(z["wert"]), z["frei"]!.GetValue<bool>())).ToArray();
    private static void Stelle(GanzeTour t, string stufe, Spieltest.Plan plan) { Spieltest.Stufe = stufe; try { Spieltest.StelleEin(t, plan); } finally { Spieltest.Stufe = null; } }

    /// <summary>EICHEN-P Punkt 1 auf der Packliste: Man stellt sich selbst um, sieht, was die anderen vorhaben, und sagt als Leiter einem, der ohne will, dass er eine nehmen soll. Ohne losschicken kann man niemanden, der eine will.</summary>
    [Pruefung("test")]
    public static void Auf_der_Packliste_steht_wer_mit_Flasche_geht()
    {
        using var t = new GanzeTour(3); Stelle(t, "Elite", Everest with { Jahr = 1995 }); foreach (int n in t.Kern.Werte.Stand()["vorher"]!["Teams"]![0]!["Leute"]!.AsArray().Select(n => n!.GetValue<int>())) { var k = t.Kern.Kartei.Finde(n)!; k.Koennen[(int)Faehigkeit.Hoehe] = k.Koennen[(int)Faehigkeit.Ausdauer] = (byte)(n % 2 == 0 ? 10 : 6); } Flaschen(t, true); Flaschen(t, false);
        var z = Zeilen(t); Ist.Gleich(6, z.Length, "für jeden eine Zeile"); Ist.Gleich("Without", z[0].Wert, "ich ohne"); t.Klick("zeile_aendern", ("zeile", "flasche_" + z[0].Nr), ("richtung", 1)); Ist.Gleich("With bottles", Zeilen(t)[0].Wert, "umgestellt"); Console.WriteLine("       " + string.Join(" | ", z.Select(x => x.Wer + " " + x.Wert + (x.Frei ? "" : " fest"))));
        var braucht = z.Skip(1).First(x => t.Kern.Kartei.Finde(x.Nr)!.Koennen[(int)Faehigkeit.Hoehe] == 6); Ist.Wahr(braucht is { Wert: "With bottles", Frei: false }, "wer sie braucht, nimmt sie"); t.Klick("zeile_aendern", ("zeile", "flasche_" + braucht.Nr), ("richtung", 1)); Ist.Gleich("With bottles", Zeilen(t).First(x => x.Nr == braucht.Nr).Wert, "ohne losschicken geht nicht");
        var will = z.Skip(1).FirstOrDefault(x => x.Wert == "Without") ?? throw new PruefungFehlt("einer will ohne"); t.Klick("zeile_aendern", ("zeile", "flasche_" + will.Nr), ("richtung", 1)); Ist.Gleich("With bottles", Zeilen(t).First(x => x.Nr == will.Nr).Wert, "der Leiter sagt, er soll"); t.Klick("los"); for (int i = 0; i < 4 && t.Kern.Expedition is null; i++) t.Klick("antwort", ("nr", 0)); var e = t.Kern.Expedition!; Ist.Wahr(e.MitFlasche(e.Von(will.Nr)) && e.Plan.Flaschen, "und so gehen sie los"); t.Lade(); Ist.Wahr(t.Kern.Expedition!.Plan.Ohne.SequenceEqual(e.Plan.Ohne), "auch nach dem Laden");
    }

    /// <summary>Wer den Gipfeltag selbst geht, nimmt aus dem Lager dieselben Flaschen mit wie bei der groben Rechnung. Vorher ging er immer ohne, auch wenn welche für ihn da lagen.</summary>
    [Pruefung("test")]
    public static void Selbst_gegangen_gibt_es_die_Flaschen_auch()
    {
        using var t = new GanzeTour(3); Stelle(t, "Elite", Everest with { Jahr = 2015 }); Flaschen(t, true); t.Klick("los"); for (int i = 0; i < 4 && t.Kern.Expedition is null; i++) t.Klick("antwort", ("nr", 0)); var x = t.Kern.Expedition!; void Setze(object von, string name, object wert) => von.GetType().GetProperty(name)!.SetValue(von, wert);
        for (int i = 1; i <= x.Letztes; i++) { Setze(x.Lager[i], "Steht", true); Setze(x.Lager[i], "MaterialKg", 200.0); Setze(x.Lager[i], "Rationen", 60.0); Setze(x.Lager[i], "Flaschen", 12.0); } var ich = x.Leute.First(l => l.M.Spieler); var mit = x.Leute.First(l => !l.M.Spieler && !l.Hochtraeger); foreach (var l in new[] { ich, mit }) { Setze(l, "Wo", x.Letztes); Setze(l.M.Koerper, "Anpassung", 7000.0); }
        var a = new[] { ich, mit }.Select(l => new Kern.Leiten.Tagesauftrag(l.Nummer, Kern.Leiten.Tagwerk.Gipfelgang, x.Letztes, x.Letztes + 1, 1)).ToArray(); var tour = t.Kern.BeginneEtappe(a) ?? throw new PruefungFehlt("keine Etappe"); double soll = x.Leute.Count(l => l.Wo == x.Letztes && x.MitFlasche(l)) * 2;
        Ist.Gleich(2, ich.M.Koerper.Sauerstoff.Teile.Count, "zwei Flaschen für mich"); Ist.Gleich(12 - soll, x.Lager[x.Letztes].Flaschen, "sie fehlen im Lager"); Ist.Wahr(ich.M.Koerper.Flasche, "und am Gipfeltag ist sie auf");
    }

    [Pruefung("test")]
    public static void F64_Essen_reicht_fuer_die_angesagten_Naechte()
    {
        foreach (string stufe in new[] { "Strong", "Elite" })
        {
            using var t = new GanzeTour(3); Stelle(t, stufe, Everest with { Stil = "Alpine style", Leute = 3 }); int naechte = t.Kern.Werte.Stand()["vorher"]!["Naechte"]!.GetValue<int>(); var essen = t.Werte["spalten"]!.AsArray().SelectMany(s => s!["teile"]!.AsArray()).Select(x => S(x!["name"])).Where(n => n.StartsWith("Food", StringComparison.Ordinal)).Select(n => int.Parse(new string(n.Where(char.IsDigit).ToArray()))).ToArray(); string gepackt = S(t.Werte["gepackt"]);
            Console.WriteLine($"       {stufe}: {naechte} Nächte, {string.Join(", ", essen)} Tage Essen, {gepackt}"); Ist.Gleich(3, essen.Length, "jeder hat Essen"); Ist.Wahr(naechte < 30 ? essen.Min() > naechte : gepackt.Contains(essen[0] + " days", StringComparison.Ordinal), "es reicht, oder das Spiel warnt");
        }
    }
}
