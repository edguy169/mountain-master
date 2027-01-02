using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Seiten;

namespace MountainMaster.Tests;

/// <summary>
/// Spielt eine Tour so nach, wie sie der Auftraggeber gespielt hat (SPIELTEST-1): Er liest „Was jetzt?“, drückt den ersten Knopf, und steht dort keiner, lässt er einen Tag vergehen.
/// Mehr weiß er nicht. Kommt er so nicht bis zum Bericht oder steht irgendwo nicht, was dran ist, stimmt etwas nicht.
/// </summary>
public static class Spieltest
{
    /// <summary>Allein, frei und mit einem Können, das reicht: The Nose vom ersten Tag bis zum Bericht, immer steht da, was dran ist.</summary>
    [Pruefung] public static void The_Nose_allein_bis_zum_Bericht() => Pruefe("nose", "Very");
    /// <summary>Mit Fels 4 und 5 kommt man nicht hinauf. Das steht gleich am ersten Tag da.</summary>
    [Pruefung] public static void The_Nose_mit_zu_wenig_Koennen() { using var t = new GanzeTour(3); Streng = true; Stufe = "4"; try { StelleEin(t, Plaene["nose"]); t.Klick("los"); if ((t.Drueber ?? t.Seite) == Seitennamen.Frage) t.Klick("antwort", ("nr", 0)); Ist.Wahr(Jetzt(t).Contains("climbing 8", StringComparison.Ordinal), Jetzt(t)); Ist.Wahr(t.Werte["berg"]!["wand"] is not null, "das Bild zeigt keine Wand"); Ist.Wahr(t.Werte["berg"]!["wand"]!["plaetze"]!.AsArray().Any(x => S(x!["name"]).EndsWith("El Cap Tower", StringComparison.Ordinal)), "El Cap Tower fehlt"); t.Klick("aendern", ("gruppe", 0)); Ist.Gleich(Seitennamen.Morgen, t.Drueber ?? t.Seite, "und man kann es selbst einteilen"); } finally { Streng = false; Stufe = null; } }
    [Pruefung] public static void The_Nose_zu_zweit_bis_zum_Bericht() => Pruefe("nose2", "Elite");
    [Pruefung] public static void Everest_bis_zum_Bericht() => Pruefe("everest", "Elite");
    /// <summary>Erst ansehen, dann eine Route nehmen, packen und los (Punkt 4). Danach noch im Basislager auf eine andere wechseln (Punkt 5).</summary>
    [Pruefung] public static void Ohne_Route_anfangen_und_wechseln()
    {
        foreach (string stil in new[] { "Camps and fixed ropes", "Alpine style" })
        {
            using var t = new GanzeTour(5); var p = Plaene["nose2"] with { Stil = stil, Stufe = "Elite" }; Stufe = null; StelleEin(t, p with { Route = "Look at it first" }, false); Ist.Gleich(Seitennamen.Expedition, t.Seite, "nach dem Team stehen sie am Ausgangspunkt"); Ist.Wahr(Jetzt(t).Contains("haven't chosen a route", StringComparison.Ordinal), Jetzt(t)); Ist.Gleich(0, t.Werte["berg"]!["wand"]!["offen"]!.AsArray().Count, "ohne Route ist keine Linie da");
            string tag = S(t.Werte["leiste"]!["datum"]); t.Klick("vorspulen", ("wie", "tag")); Ist.Wahr(tag != S(t.Werte["leiste"]!["datum"]), "warten geht auch ohne Route"); Nimm(t, "Nose"); Ist.Gleich(Seitennamen.Packliste, t.Seite, "mit der Route wird gepackt"); Ist.Wahr(S(t.Werte["gepackt"]).Contains("Nose", StringComparison.Ordinal), S(t.Werte["gepackt"])); t.Klick("los"); Ist.Gleich(Seitennamen.Expedition, t.Seite, "und dann geht es los"); Ist.Wahr(S(t.Werte["berg"]!["titel"]).Contains("Nose", StringComparison.Ordinal), "die Route gilt");
            // Wechseln: Abbrechen lässt alles, wie es war
            Nimm(t, "Salvard"); t.Klick("zurueck"); Ist.Wahr(S(t.Werte["berg"]!["titel"]).Contains("Nose", StringComparison.Ordinal), "nach Back gilt die alte Route"); Nimm(t, "Salvard"); t.Klick("los"); Ist.Wahr(S(t.Werte["berg"]!["titel"]).Contains("Salvard", StringComparison.Ordinal), "die neue Route gilt: " + S(t.Werte["berg"]!["titel"])); Ist.Wahr(Jetzt(t).Length > 20, "und es steht da, was dran ist");
        }
    }
    /// <summary>Frei heißt an der Nose außen herum, und auf einer Wand ohne Umgehung steht vorher da, dass es nicht frei geht (Punkt 6).</summary>
    [Pruefung] public static void Frei_ohne_Pendel()
    {
        using var t = new GanzeTour(4); Stufe = "Elite"; try { StelleEin(t, Plaene["nose2"] with { Stil = "Alpine style", Jahr = 1994, Monat = 6 }); } finally { Stufe = null; }
        t.Klick("los"); var g = t.Kern.Bergtour!.Gruppen[0]; Ist.Wahr(g.Frei, "sie klettern frei"); Ist.Wahr(!g.Auf.HatPendel, "der Weg pendelt nicht"); Ist.Wahr(S(t.Werte["berg"]!["titel"]).Contains("The Nose, free", StringComparison.Ordinal), S(t.Werte["berg"]!["titel"])); Ist.Gleich("ROUTE_EL_CAPITAN_THE_NOSE", t.Kern.Bergtour.Verlauf.Ziellinie, "es zählt als The Nose");
    }
    /// <summary>Steht neben dem Pendel nichts Kletterbares, geht es nicht frei. Sonst führt die Umgehung über Nachbarfelder und ohne Pendel hinüber.</summary>
    [Pruefung] public static void Umgehung_suchen()
    {
        var g = MountainMaster.Tests.Welt.Probenhilfe.Gelaende(Ort.Yosemite); var nose = g.Route("ROUTE_EL_CAPITAN_THE_NOSE")!; var pendel = nose.Pendel.Select(x => x.Glied).ToArray(); var keine = Array.Empty<MountainMaster.Kern.Route>();
        Ist.Wahr(MountainMaster.Kern.Linien.Umgehung.Suche(g, nose.Felder, pendel, keine, _ => false) is null, "ringsum glatt, dann geht es nicht"); var frei = MountainMaster.Kern.Linien.Umgehung.Suche(g, nose.Felder, pendel, keine)!; Ist.Gleich(0, MountainMaster.Kern.Linien.Umgehung.Pendel(g, frei).Length, "kein Pendel mehr"); Ist.Gleich(nose.Felder[^1], frei[^1], "oben dasselbe Ende"); Ist.Wahr(frei.Except(nose.Felder).Count() >= pendel.Length, "an jedem Pendel ein neues Stück"); Ist.Gleich(frei.Length, frei.Distinct().Count(), "kein Feld zweimal");
    }
    /// <summary>FIX-12, Nebenfund aus RED-E: Erst ansehen, dann eine Route nehmen und packen. Nach dem Laden hat jeder die neuen Sachen und nicht die von der Ankunft.</summary>
    [Pruefung] public static void Neu_gepackt_bleibt_nach_dem_Laden()
    {
        using var t = new GanzeTour(5); StelleEin(t, Plaene["nose_haken"] with { Leute = 4, Route = "Look at it first" }, false); t.Klick("vorspulen", ("wie", "tag")); Nimm(t, "Nose"); t.Klick("los"); if ((t.Drueber ?? t.Seite) == Seitennamen.Frage) t.Klick("antwort", ("nr", 0));
        string Sachen() => string.Join("; ", t.Kern.Expedition!.Leute.Select(l => $"{l.Nummer}: {l.M.Geher.LastKg:0.0} kg, " + string.Join(",", l.M.Geher.Ausstattung.Alle.Select(a => $"{a.Teil} {a.Geraet.Zustand}").Order())));
        string vorher = Sachen(); t.Lade(); Ist.Gleich(vorher, Sachen(), "nach dem Laden");
    }
    /// <summary>FIX-12, Punkt 8, über die Knöpfe: Ohne Seil den Freerider hinauf steht der Preis für die Wand im Bericht, über die East Ledges nicht.</summary>
    [Pruefung] public static void Wand_ohne_Seil_im_Bericht()
    {
        foreach (string plan in new[] { "ostleiste_solo", "freerider_solo" }) for (int nr = 0; ; nr++) { Ist.Wahr(nr < 6, plan + ": sechsmal nicht hinaufgekommen"); string b = OhneSeil(plan, nr); if (!b.Contains("You were on top and came back", StringComparison.Ordinal) && !b.Contains("You climbed the route and are back down", StringComparison.Ordinal)) continue;          // diese Routen enden unter dem Gipfel, es zählt die Route (FIX-13, Fund 14)
            Ist.Gleich(plan == "freerider_solo", b.Contains(Preiszeile, StringComparison.Ordinal), plan + ": " + b); break; }
    }
    private const string Preiszeile = "One of the great firsts in climbing";
    /// <summary>Mit Können 10, bei trockenem Fels und ohne umzukehren.</summary>
    public static string OhneSeil(string plan, int nr)
    {
        using var t = new GanzeTour(nr); var p = Plaene[plan]; StelleEin(t, p); var k = t.Kern.Kartei.Finde(t.Kern.Werte.Stand()["vorher"]!["Teams"]![0]!["Leute"]![0]!.GetValue<int>())!; k.Koennen = k.Koennen.Select(_ => (byte)10).ToArray(); return Spiele(t, p, null, true);
    }
    internal static void Nimm(GanzeTour t, string route) { int n = t.Werte["jetzt"]!.AsArray()[0]!["knoepfe"]!.AsArray().Select(S).ToList().FindIndex(x => x is "Choose a route" or "Change the route"); if (n >= 0) t.Klick("jetzt", ("nr", 0), ("knopf", n)); else { t.Klick("plan"); t.Klick("aendern", ("id", "route")); } Ist.Gleich(Seitennamen.Route, t.Seite, "die Seite mit den Routen"); var r = t.Werte["routen"]!.AsArray().First(x => S(x!["name"]).Contains(route, StringComparison.Ordinal))!; if (!r["an"]!.GetValue<bool>()) t.Klick("waehlen", ("id", S(r["id"]))); t.Klick("planen"); }
    private static void Pruefe(string plan, string stufe) { using var t = new GanzeTour(2); Streng = true; Stufe = stufe; try { StelleEin(t, Plaene[plan]); string b = Spiele(t, Plaene[plan]); if (plan != "everest") Ist.Wahr(b.Contains("Summit:", StringComparison.Ordinal), "so kommt er nicht hinauf: " + b); } finally { Streng = false; Stufe = null; } }

    public const string ElCap = "OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_EL_CAPITAN", Everest = "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST";
    /// <param name="Route">Ein Stück vom Namen, leer für die, die dasteht.</param>
    public sealed record Plan(string Karte, string Berg, string Route, int Jahr, int Monat, string Stil, bool Frei, int Leute, string Stufe = "Elite");
    public const string Freisolo = "Free solo";
    public static readonly Dictionary<string, Plan> Plaene = new()
    {
        ["nose"] = new("massiv_09_yosemite", ElCap, "Nose", 1968, 11, "Camps and fixed ropes", true, 1),
        ["nose2"] = new("massiv_09_yosemite", ElCap, "Nose", 1968, 11, "Camps and fixed ropes", true, 2),
        ["nose_haken"] = new("massiv_09_yosemite", ElCap, "Nose", 1968, 6, "Camps and fixed ropes", false, 2),
        ["freerider_solo"] = new("massiv_09_yosemite", ElCap, "Freerider", 2016, 6, Freisolo, true, 1),
        ["ostleiste_solo"] = new("massiv_09_yosemite", ElCap, "East Ledges", 2016, 6, Freisolo, true, 1),
        ["everest"] = new("massiv_01_everest", Everest, "South Col", 1975, 4, "Siege", false, 6),
    };

    public static string Zeile(GanzeTour t, string id) => t.Werte["zeilen"]!.AsArray().First(z => z!["id"]!.GetValue<string>() == id)!["wert"]!.GetValue<string>();
    private static void Bis(GanzeTour t, string id, Func<string, bool> gut, int richtung = 1) { for (int i = 0; i < 80 && !gut(Zeile(t, id)); i++) t.Klick("zeile_aendern", ("zeile", id), ("richtung", richtung)); Ist.Wahr(gut(Zeile(t, id)), $"{id} lässt sich nicht einstellen, es steht {Zeile(t, id)}"); }

    private static void Stil(GanzeTour t, Plan p) { if (p.Stil != Freisolo) { Bis(t, "stil", w => w == p.Stil); return; } Bis(t, "stil", w => w is "One push" or "Alpine style"); Bis(t, "solo", w => w == "Solo"); Bis(t, "freisolo", w => w == "Yes"); }
    /// <summary>Vom Start bis zur Packliste.</summary>
    public static void StelleEin(GanzeTour t, Plan p, bool packt = true)
    {
        t.Klick("neue_tour"); t.Klick("gegend"); t.Klick("nehmen", ("gegend", p.Karte), ("berg", p.Berg)); Bis(t, "jahr", w => w == p.Jahr.ToString()); string monat = new DateTime(2000, p.Monat, 1).ToString("MMMM", System.Globalization.CultureInfo.InvariantCulture); Bis(t, "monat", w => w == monat);
        Bis(t, "route", w => w.Contains(p.Route, StringComparison.OrdinalIgnoreCase)); Stil(t, p); if (t.Werte["zeilen"]!.AsArray().Any(z => S(z!["id"]) == "frei")) Bis(t, "frei", w => w == (p.Frei ? "Yes" : "No")); t.Klick("weiter");
        for (int i = 0; i < 9 && !t.Werte["vorlage"]!.GetValue<string>().Contains(Stufe ?? p.Stufe, StringComparison.Ordinal); i++) t.Klick("vorlage_aendern", ("richtung", 1));
        // Sich selbst kann man nicht austauschen, die eigene Figur bekommt deshalb das Können der Vorlage
        List<int> Team() => t.Kern.Werte.Stand()["vorher"]!["Teams"]![0]!["Leute"]!.AsArray().Select(n => n!.GetValue<int>()).ToList();
        while (Team().Count > 1) t.Klick("weg", ("nr", 1)); t.Klick("aus_vorlage"); var kartei = t.Kern.Kartei; var team = Team(); kartei.Finde(team[0])!.Koennen = kartei.Finde(team[^1])!.Koennen.ToArray(); t.Klick("weg", ("nr", team.Count - 1));
        for (int i = 1; i < p.Leute; i++) t.Klick("aus_vorlage"); if (p.Stil == Freisolo) { t.Klick("zurueck"); Stil(t, p); t.Klick("weiter"); } t.Klick("weiter");       // der Zweite von eben hat „allein“ aufgehoben
    }

    public static bool Streng; public static string? Stufe;
    private static string S(JsonNode? n) => n!.GetValue<string>();
    /// <summary>Was unter „Was jetzt?“ steht, in einer Zeile.</summary>
    public static string Jetzt(GanzeTour t) => string.Join(" || ", t.Werte["jetzt"]!.AsArray().Select(j => S(j!["titel"]) + (j["grund"] is { } g && S(g).Length > 0 ? " (" + S(g) + ")" : "") + " [" + string.Join("|", j["knoepfe"]!.AsArray().Select(S)) + "]"));

    /// <summary>Spielt bis zum Bericht. Gibt die Zeilen des Berichts.</summary>
    public static string Spiele(GanzeTour t, Plan p, TextWriter? aus = null, bool wartetBesser = false)
    {
        t.Klick("los"); if ((t.Drueber ?? t.Seite) == Seitennamen.Frage) { aus?.WriteLine("Frage: " + t.Werte.ToJsonString()); t.Klick("antwort", ("nr", 0)); } string vorher = ""; int gewartet = 0; var umgekehrt = new Dictionary<string, int>(); if (aus is not null) Etappen(t, aus);
        for (int n = 0; ; n++)
        {
            aus?.Flush(); Ist.Wahr(n < 6000, "hört nicht auf"); string hier = t.Drueber ?? t.Seite;
            if (hier == Seitennamen.Bericht) break;
            if (hier == Seitennamen.Frage) { aus?.WriteLine($"   FRAGE {t.Werte["titel"]} {t.Werte["antworten"]!.ToJsonString()}"); t.Klick("antwort", ("nr", 0)); continue; }
            if (hier == Seitennamen.AmBerg)
            {
                var w = t.Werte["wahl"]!.AsArray().Where(x => x!["geht"]!.GetValue<bool>()).ToList(); Ist.Wahr(w.Count > 0, "Sackgasse am Berg"); if (w.Count > 1) aus?.WriteLine($"      {S(t.Werte["leiste"]!["uhr"])} {S(t.Werte["titel"])}: {string.Join(" / ", w.Select(x => S(x!["name"]) + (S(x["art"]).Length > 0 ? " <" + S(x["meinung"]) + ">" : "")))}");
                // Was die Figur für zu gefährlich hält, lässt er sein. Mag sie es nur nicht, macht er es, und ist er dort schon einmal umgekehrt, versucht er es doch
                if (w.Count > 1 && S(w[0]!["art"]).Length > 0) umgekehrt[S(t.Werte["titel"])] = umgekehrt.GetValueOrDefault(S(t.Werte["titel"])) + 1;
                if (wartetBesser && w.FirstOrDefault(x => S(x!["name"]) == "Go on") is { } hin) { t.Klick("wahl", ("nr", hin["nr"]!.DeepClone())); continue; } t.Klick("wahl", ("nr", (w.FirstOrDefault(x => S(x!["art"]).Length == 0 || S(x["meinung"]).Contains("might work") || umgekehrt.GetValueOrDefault(S(t.Werte["titel"])) >= 2) ?? w[0])!["nr"]!.DeepClone())); continue;
            }
            Ist.Gleich(Seitennamen.Expedition, hier, "unerwartete Seite"); var j = t.Werte["jetzt"]!.AsArray();
            // Ohne Lager fragt das Spiel nach dem Abstieg, was noch kommt. Die Prüfung geht dann heim
            if (j.FirstOrDefault(x => x!["knoepfe"]!.AsArray().Any(k => S(k) == "With other people") && !S(x["knoepfe"]![0]).Contains("again")) is { } zurueck) { t.Klick("jetzt", ("nr", zurueck["nr"]!.DeepClone()), ("knopf", zurueck["knoepfe"]!.AsArray().Select(S).ToList().IndexOf("Go home"))); continue; } string jetzt = Jetzt(t), plan = string.Join("; ", t.Werte["plan"]!.AsArray().Select(x => S(x!["name"]) + " " + S(x["wert"])));
            if (aus is not null && jetzt != vorher) aus.WriteLine($"{S(t.Werte["leiste"]!["datum"])} {S(t.Werte["leiste"]!["ort"])} | {jetzt} | {plan}"); vorher = jetzt;
            if (Streng) Ist.Wahr(j.Count > 0 && j.Any(x => S(x!["grund"]).Length > 0 || x["knoepfe"]!.AsArray().Count > 1), "unter „Was jetzt?“ steht nicht, warum: " + jetzt); var erster = j.FirstOrDefault(x => x!["knoepfe"]!.AsArray() is { Count: > 0 } k && !S(k[0]).Contains("back") && S(k[0]) != "Open the plan");
            bool wartet = erster is not null && S(erster["knoepfe"]![0]).Contains("anyway"); gewartet = wartet ? gewartet + 1 : 0;          // zehn Tage wartet er auf gutes Wetter, dann geht er trotzdem los
            if (wartetBesser && jetzt.Contains("Better wait", StringComparison.Ordinal) && n < 200) { t.Klick("vorspulen", ("wie", "tag")); continue; } if (erster is null || wartet && gewartet < 10) t.Klick("vorspulen", ("wie", t.Werte["abstieg"]!.GetValue<bool>() ? "ereignis" : "tag")); else t.Klick("jetzt", ("nr", erster["nr"]!.DeepClone()), ("knopf", 0));
        }
        return string.Join("; ", t.Werte["zeilen"]!.AsArray().Select(z => $"{z!["name"]}: {z["wert"]}"));
    }

    /// <summary>Was der Plan an jeder Etappe verlangt und was jeder kann, zum Nachsehen.</summary>
    public static void Etappen(GanzeTour t, TextWriter aus)
    {
        if (t.Kern.Expedition is not { } x) return; aus.WriteLine($"  Plan {x.Plan.Tage:0} Tage, Frist {x.Frist}, Leute " + string.Join(", ", x.Leute.Select(l => $"{l.M.Wer.Vorname} Fels {l.M.Wer[MountainMaster.Kern.Faehigkeit.Fels]} Eis {l.M.Wer[MountainMaster.Kern.Faehigkeit.Eis]}")));
        for (int i = 0; i <= x.Letztes; i++) { var b = x.Berg.Etappe(i, x.Heute, false); string bedarf = i < x.Letztes ? $", Bedarf {x.Plan.Bedarf[i].MaterialKg:0} kg, {x.Plan.Bedarf[i].Rationen:0} Rationen" : ""; aus.WriteLine($"  Etappe {i + 1}: von {x.Lager[i].Hoehe:0} m, schwerste {b.Schwerste}, {b.Stunden:0.0} h hinauf, {b.StundenHinunter:0.0} h hinunter, Wegtage {x.P.Aufbau.Wegtage(b):0.0}{bedarf}"); }
    }

    /// <summary>Für die Konsole.</summary>
    public static int Lauf(string plan, int ab, int zahl, TextWriter aus)
    {
        if (plan == "umgehung") { var k = KletterHilfe.Neu(1); k.Betrete(Ort.Karte("massiv_09_yosemite")!); var g = k.Gelaende!; foreach (var r in g.Routen.Where(r => r.Pendel.Length > 0)) foreach (int jahr in new[] { 1970, 2015 }) { var f = MountainMaster.Kern.Linien.Umgehung.Suche(g, r.Felder, r.Pendel.Select(p => p.Glied).ToArray(), g.Routen.Where(x => x.Ziel == r.Ziel && !x.OhneLinie && x.Felder.Length > 1 && (x.Jahr ?? 0) <= jahr)); aus.WriteLine($"{r.Name} {jahr}: vorher {r.Felder.Length} Felder, schwerste {r.Felder.Max(x => g.Fels[x])}, Pendel {string.Join(",", r.Pendel.Select(p => p.Glied))}, frei " + (f is null ? "nein" : $"{f.Length} Felder, schwerste {f.Max(x => g.Fels[x])}, neu {string.Join(" ", f.Except(r.Felder).Select(x => $"{g.Z[x]:0}m/{g.Fels[x]}"))}")); } return 0; }
        if (plan.EndsWith("_10", StringComparison.Ordinal)) { for (int i = ab; i < ab + zahl; i++) aus.WriteLine($"{plan} {i}: {OhneSeil(plan[..^3], i)}"); return 0; }
        int rot = 0; for (int i = ab; i < ab + zahl; i++) { using var t = new GanzeTour(i); try { var p = Plaene[plan]; StelleEin(t, p); aus.WriteLine($"== {plan} {i}"); aus.WriteLine("BERICHT " + Spiele(t, p, aus) + $" | {t.Klicks} Klicks"); } catch (Exception e) { rot++; aus.WriteLine("ROT " + (e is PruefungFehlt ? e.Message : e.ToString()) + "\n  Weg:" + t.Weg[Math.Max(0, t.Weg.Length - 700)..]); } aus.Flush(); }
        return rot;
    }
}
