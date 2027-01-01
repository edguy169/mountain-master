using System.Text.Json.Nodes;
using MountainMaster.Tests.Rettung;
using static MountainMaster.Tests.Fix14.Notprobe14;

namespace MountainMaster.Tests.Fix14;

/// <summary>FIX-14 B, Punkte 1 bis 4: Wer nach Rettung, Abbruch oder Tod wieder am Ausgangspunkt ist und gehen kann.</summary>
public static class Zurueck14Tests
{
    public const string Eiger = "OBJ_ALPS_BERNESE_ALPS_EIGER", EigerKarte = "massiv_06_eiger_moench_jungfrau";
    internal static Spieltest.Plan West(int leute = 4, string stufe = "Strong", int jahr = 1985) => new(EigerKarte, Eiger, "West", jahr, 7, "Alpine style", false, leute, stufe);

    /// <summary>Spielt, bis sie nach dem Unglück wieder am Ausgangspunkt stehen.</summary>
    private static void BisZurueck(GanzeTour t, string not, bool abbrechen, Action<string>? sag = null, int wann = 4)
    {
        Spieltest.StelleEin(t, West()); t.Klick("los"); int n = 0;
        Spiele(t, Hilft, x => { if (Hier(x) == "expedition") return n > wann; if (Hier(x) != "berg") return false; if (n++ == wann) { string wer = Notprobe.Tu(x.Kern, not); sag?.Invoke("NOT " + not + " " + wer); } if (abbrechen && n > wann + 3 && Hier(x) == "berg" && x.Werte["abbrechen"]?.GetValue<bool>() == true) { sag?.Invoke("ABBRUCH " + Lage(x)); x.Klick("einsatz_abbrechen"); } return false; }, sag);
    }
    private static string Jetzt(GanzeTour t) => string.Join(" ", t.Werte["jetzt"]!.AsArray().Select(j => S(j!["titel"]) + " " + S(j["grund"])));
    private static void Druecke(GanzeTour t, string knopf) { foreach (var j in t.Werte["jetzt"]!.AsArray()) { int k = j!["knoepfe"]!.AsArray().Select(S).ToList().IndexOf(knopf); if (k >= 0) { t.Klick("jetzt", ("nr", j["nr"]!.DeepClone()), ("knopf", k)); return; } } throw new PruefungFehlt("Kein Knopf " + knopf); }

    /// <summary>Punkte 1 bis 3: Geholt, tot oder schwer verletzt heißt nicht wieder im Team, und das Spiel sagt, was aus ihm wurde. Auch nicht, wenn man danach ein neues Team sucht und es doch lässt.</summary>
    [Pruefung] public static void Nur_wer_unten_ist_und_gehen_kann_steht_im_Team()
    {
        int gefehlt = 0; foreach (var (not, ab) in new[] { ("partner", true), ("voraus", true), ("voraus", false), ("verschuettet", false) }) foreach (int nr in new[] { 1, 2 })
        {
            using var t = new GanzeTour(nr); BisZurueck(t, not, ab); Console.WriteLine($"     {not} {nr} {ab}: {Hier(t)} {Lage(Davor)}"); if (Hier(t) != "expedition") continue; var davor = Davor!; var g = t.Kern.Bergtour!.Gruppen[0]; string satz = Jetzt(t);
            foreach (var d in davor.Gruppen) foreach (var l in d.Leute.Where(l => !l.Spieler))
            {
                bool darf = l.Lebt && d.Stand == MountainMaster.Kern.Entscheiden.Gruppenstand.Unten && l.Koerper.Gehen.Kann == MountainMaster.Kern.Kann.Selbst && !MountainMaster.Kern.Notfall.Rueckkehr.Schont(l.Koerper); bool da = g.Leute.Any(x => x.Nummer == l.Nummer);
                Ist.Gleich(darf, da, $"{not} {nr}: {l.Wer.Name} war {d.Stand}, {Lage(davor)}"); if (!darf) { gefehlt++; Ist.Wahr(satz.Contains(l.Wer.Name, StringComparison.Ordinal), $"{not} {nr}: kein Satz zu {l.Wer.Name}: {satz}"); }
            }
            int n = g.Leute.Count; Druecke(t, "With other people"); t.Klick("zurueck"); Ist.Gleich(n, t.Kern.Werte.Stand()["vorher"]!["Teams"]![0]!["Leute"]!.AsArray().Count, "nach dem Umplanen kommt keiner wieder");
            if (Hier(t) != "expedition") t.Zeig("expedition"); Druecke(t, "Set out"); Ist.Gleich("berg", Hier(t), "los"); Ist.Gleich(n, t.Kern.Bergtour!.Gruppen.Sum(x => x.Leute.Count), "so viele gehen los");
        }
        Ist.Wahr(gefehlt >= 4, $"nur {gefehlt} blieben zurück, die Probe taugt nicht");
    }
    /// <summary>Punkt 3: Wer sich unten verletzt oder krank wird, den nennt das Spiel, bevor es losgeht. Kann die eigene Figur nicht gehen, gibt es keinen Knopf zum Losgehen.</summary>
    [Pruefung] public static void Verletzte_bleiben_beim_Aufbruch_da()
    {
        using var t = new GanzeTour(3); Spieltest.StelleEin(t, West()); t.Klick("los"); if (Hier(t) == "frage") t.Klick("antwort", ("nr", 0)); string wer = Notprobe.Tu(t.Kern, "partner"); Druecke(t, "Set out");
        Ist.Gleich("expedition", Hier(t), "erst wird gesagt, wer nicht mitkommt"); Ist.Wahr(Jetzt(t).Contains(wer, StringComparison.Ordinal), Jetzt(t)); Ist.Gleich(3, t.Kern.Bergtour!.Gruppen[0].Leute.Count, "zu dritt");
        Notprobe.Tu(t.Kern, "ich"); t.Zeig("expedition"); Ist.Wahr(!t.Werte["jetzt"]!.ToJsonString().Contains("Set out", StringComparison.Ordinal), "mit gebrochenem Bein geht man nicht los"); Ist.Wahr(Jetzt(t).Contains("cannot walk", StringComparison.Ordinal), Jetzt(t));
    }
    /// <summary>Punkt 4: Kommt niemand über eine Stelle der Route, sagt es das Spiel beim Aufbruch, mit Lagern und ohne. Ein starkes Team wird nicht gefragt.</summary>
    [Pruefung] public static void Beim_Aufbruch_steht_ob_jemand_vorsteigen_kann()
    {
        foreach (var (plan, stufe, soll) in new[] { ("nose", "4", true), ("nose_haken", "Elite", false) }) foreach (string stil in new[] { "Camps and fixed ropes", "Alpine style" })
        {
            if (plan == "nose" && stil == "Alpine style") continue; using var t = new GanzeTour(3); Spieltest.Stufe = stufe; try { Spieltest.StelleEin(t, Spieltest.Plaene[plan] with { Stil = stil }); } finally { Spieltest.Stufe = null; } t.Klick("los");
            string text = Hier(t) == "frage" ? S(t.Werte["titel"]) : ""; Console.WriteLine($"     {plan} {stil} {stufe}: {Hier(t)} {text}"); Ist.Gleich(soll, text.Contains("needed", StringComparison.Ordinal) || text.Contains("lead", StringComparison.Ordinal) || text.Contains("nobody", StringComparison.OrdinalIgnoreCase), $"{plan} {stil}: {text}");
            if (soll) { t.Klick("antwort", ("nr", 0)); Ist.Gleich("expedition", Hier(t), "trotzdem hier bleiben"); }
        }
    }

    /// <summary>Allein vor der Dämmerung fragt das Spiel nach. Wer wartet, geht im Hellen los. Zu zweit oder bei Tag kommt keine Frage.</summary>
    [Pruefung] public static void Allein_im_Dunkeln_wird_nachgefragt()
    {
        foreach (var (leute, antwort) in new[] { (1, 0), (1, 1), (1, 2), (2, -1) })
        {
            using var t = new GanzeTour(2); Spieltest.StelleEin(t, West(leute)); for (int i = 0; i < 4 && Hier(t) != "expedition"; i++) t.Klick(Hier(t) == "frage" ? "antwort" : "los", Hier(t) == "frage" ? new (string, JsonNode)[] { ("nr", 0) } : Array.Empty<(string, JsonNode)>());
            var g = t.Kern.Bergtour!.Gruppen[0]; Wand.Setze(g, "Jetzt", g.Jetzt.Date.AddHours(1)); Druecke(t, "Set out"); bool gefragt = Hier(t) == "frage"; Ist.Gleich(leute == 1, gefragt, $"zu {leute}t"); if (!gefragt) continue;
            Ist.Wahr(S(t.Werte["titel"]).Contains("dark", StringComparison.Ordinal), S(t.Werte["titel"])); t.Klick("antwort", ("nr", antwort)); Ist.Gleich(antwort == 2 ? "expedition" : "berg", Hier(t), "danach"); if (antwort == 1) Ist.Wahr(t.Kern.Bergtour!.Verlauf.Aufbruch is { Item2: >= 4 and <= 8 }, "erst im Hellen los, " + t.Kern.Bergtour.Verlauf.Aufbruch);
        }
    }
    /// <summary>Spielt mit eigener Reihenfolge der Knöpfe. Umgebung: N14W die Knöpfe mit Komma, N14L wie viele Leute, N14J das Jahr, N14P ein Plan aus Spieltest, N14T nach wie vielen Karten die Notlage kommt, N14K wie viele Karten.</summary>
    public static void Lauf(int nr, string not, Action<string> sag, bool abbrechen)
    {
        string? U(string n) => Environment.GetEnvironmentVariable(n); if (U("N14W") is null && U("N14P") is null && U("N14L") is null) { using var t = new GanzeTour(nr); BisZurueck(t, not, abbrechen, sag); sag($"ENDE {Hier(t)}: {Lage(t)}\n  DAVOR {Lage(Davor)}"); return; }
        using var x = new GanzeTour(nr); var plan = U("N14P") is { } pl ? Spieltest.Plaene[pl] : West(int.Parse(U("N14L") ?? "4"), "Strong", int.Parse(U("N14J") ?? "1985")); Spieltest.StelleEin(x, plan); x.Klick("los"); int n = 0, wann = int.Parse(U("N14T") ?? "4"), karten = int.Parse(U("N14K") ?? "40");
        string h = Spiele(x, (U("N14W") ?? "Go on,Keep going down").Split(','), y => { if (Hier(y) == "expedition") return n > wann; if (Hier(y) != "berg") return false; if (n++ == wann && not != "nichts") sag("NOT " + Notprobe.Tu(y.Kern, not)); return n > karten; }, sag); sag($"ENDE {h}: {Lage(x)}");
    }
    /// <summary>Zum Nachstellen von Hand: N14 die Notlagen, N14N wie viele Startzahlen, N14A=1 bricht jede Rettung ab. Ohne N14 tut sie nichts.</summary>
    [Pruefung] public static void Probe_nachstellen() { foreach (string not in (Environment.GetEnvironmentVariable("N14") ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries)) for (int i = 1; i <= int.Parse(Environment.GetEnvironmentVariable("N14N") ?? "1"); i++) { Console.WriteLine($"=== {not} {i}"); Lauf(i, not, Console.WriteLine, Environment.GetEnvironmentVariable("N14A") == "1"); } }
}
