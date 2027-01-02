using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Seiten;

namespace MountainMaster.Tests;

/// <summary>FIX-13 Teil C, Planen und Packen: 24, 40, 86, 97, 99, 112, 124. Regel für alle Seiten: Blättern, Ansehen und Zurück ändern nie etwas, erst Bestätigen.</summary>
public static class PlanenTests
{
    private static string S(JsonNode? n) => n?.GetValue<string>() ?? "";
    private static string Hier(GanzeTour t) => t.Drueber ?? t.Seite;
    private static string Zeilenwert(JsonArray l, string id) => S(l.FirstOrDefault(z => S(z!["id"]) == id)?["wert"]);
    private static void Los(GanzeTour t) { t.Klick("los"); for (int i = 0; i < 3 && Hier(t) == Seitennamen.Frage; i++) t.Klick("antwort", ("nr", 0)); }
    private static Spieltest.Plan Eiger(int leute) => new("massiv_06_eiger_moench_jungfrau", "OBJ_ALPS_BERNESE_ALPS_EIGER", "", 1985, 7, "Alpine style", false, leute);
    /// <summary>Alles, was gewählt, gepackt und gewürfelt ist.</summary>
    private static string Alles(GanzeTour t) { var w = t.Kern.Werte.Stand(); foreach (string x in new[] { "Gepackt", "Profil", "GezeigtesTeam", "JeBerg" }) w["vorher"]!.AsObject().Remove(x); foreach (string x in new[] { "Blatt", "ProfilVon", "MorgenGruppe", "MorgenLeute", "MorgenAufgabe", "MorgenRuhig" }) w["tour"]!.AsObject().Remove(x); return w.ToJsonString() + t.Kern.Wuerfel.Zustand.Pos + string.Join(",", t.Kern.Wuerfel.Zustand.Z.Take(5)); }
    private static void Gleich(string vorher, GanzeTour t, string was) { string jetzt = Alles(t); int a = 0; while (a < Math.Min(vorher.Length, jetzt.Length) && vorher[a] == jetzt[a]) a++; Ist.Wahr(vorher == jetzt, $"{was}: {vorher[Math.Max(0, a - 90)..Math.Min(vorher.Length, a + 90)]} statt {jetzt[Math.Max(0, a - 90)..Math.Min(jetzt.Length, a + 90)]}"); }

    [Pruefung] public static void F24_Eine_Route_ansehen_und_zurueck_aendert_nichts()
    {
        using var t = new GanzeTour(5); Spieltest.StelleEin(t, Spieltest.Plaene["nose2"] with { Stil = "Alpine style", Monat = 6, Frei = false }); t.Klick("verschieben", ("von", 0), ("teil", 0), ("nach", 1)); string pack = t.Werte["spalten"]!.ToJsonString();
        // Vor der Tour: durch andere Routen blättern, auch mit der Packliste dazwischen, und zurück
        t.Klick("zurueck"); t.Klick("zurueck"); string route = Spieltest.Zeile(t, "route"); t.Klick("zeile_aendern", ("zeile", "route"), ("richtung", 1)); t.Klick("weiter"); t.Klick("weiter"); Ist.Wahr(pack != t.Werte["spalten"]!.ToJsonString(), "für die andere Route ist anders gepackt"); t.Klick("zurueck"); t.Klick("zurueck"); t.Klick("zeile_aendern", ("zeile", "route"), ("richtung", -1)); Ist.Gleich(route, Spieltest.Zeile(t, "route"), "die Route"); t.Klick("weiter"); t.Klick("weiter"); Ist.Gleich(pack, t.Werte["spalten"]!.ToJsonString(), "was umgepackt war, liegt noch so");
        // Am Ausgangspunkt: eine andere Route ansehen, packen, Back
        Los(t); string vorher = Alles(t), seite = t.Werte.ToJsonString(); Spieltest.Nimm(t, "Salvard"); Ist.Gleich(Seitennamen.Packliste, t.Seite, "gepackt wird für die neue"); t.Klick("zurueck"); Gleich(vorher, t, "Back beim Packen"); Ist.Gleich(seite, t.Werte.ToJsonString(), "die Seite steht wieder wie vorher da");
    }

    [Pruefung] public static void Ansehen_aendert_nirgends_etwas()
    {
        foreach (string plan in new[] { "everest", "nose2" })
        {
            using var t = new GanzeTour(6); Spieltest.StelleEin(t, Spieltest.Plaene[plan]); string vor = Alles(t); t.Klick("zurueck"); for (int i = 0; i < 2; i++) { t.Klick("profil", ("nr", i)); t.Klick("schliessen"); } t.Klick("zurueck"); t.Klick("gegend"); t.Klick("schliessen"); t.Klick("weiter"); t.Klick("weiter"); Gleich(vor, t, plan + ", vor der Tour");
            Los(t); string vorher = Alles(t); void Zu(string was) { for (int i = 0; i < 4 && Hier(t) != Seitennamen.Expedition; i++) t.Klick(t.Drueber is not null ? "schliessen" : t.Seite is Seitennamen.Planung ? "nav" : "zurueck", t.Drueber is null && t.Seite is Seitennamen.Planung ? new (string, JsonNode)[] { ("id", Seitennamen.Expedition) } : Array.Empty<(string, JsonNode)>()); Ist.Gleich(Seitennamen.Expedition, Hier(t), was); Gleich(vorher, t, plan + ", " + was); }
            foreach (string was in new[] { "rucksaecke", "ich", "vorraete", "ganze_tour", "rollen", "morgen", "menue" }) { try { t.Klick(was); } catch (PruefungFehlt e) when (e.Message.Contains("nimmt keine Auswahl", StringComparison.Ordinal)) { continue; } Zu(was); }
            t.Klick("plan"); foreach (string id in t.Werte["zeilen"] is JsonArray z ? z.Select(x => S(x!["id"])).Where(x => x is "route" or "rollen").ToArray() : Array.Empty<string>()) { t.Klick("aendern", ("id", id)); break; } Zu("Plan");
        }
    }

    [Pruefung] public static void F40_Wann_die_Flasche_aufgesetzt_wird()
    {
        foreach (var (wort, plan) in new[] { ("On summit day", Flaschenplan.AmGipfeltag), ("Above ", Flaschenplan.AbHoehe), ("Only in an emergency", Flaschenplan.NurImNotfall) })
        {
            using var t = new GanzeTour(3); Spieltest.StelleEin(t, Spieltest.Plaene["everest"] with { Stil = "Alpine style", Leute = 1 }); Ist.Folge(new[] { "flasche_1" }, t.Werte["zeilen"]!.AsArray().Select(z => z!["id"]!.GetValue<string>()).ToArray(), "ohne Flaschen steht nur die eigene Wahl da (EICHEN-P)"); t.Klick("zurueck"); t.Klick("zurueck"); t.Klick("zeile_aendern", ("zeile", "flaschen"), ("richtung", 1)); t.Klick("weiter"); t.Klick("weiter");
            for (int i = 0; i < 3 && !Zeilenwert(t.Werte["zeilen"]!.AsArray(), "flaschenplan").StartsWith(wort, StringComparison.Ordinal); i++) t.Klick("zeile_aendern", ("zeile", "flaschenplan"), ("richtung", 1)); Ist.Wahr(Zeilenwert(t.Werte["zeilen"]!.AsArray(), "flaschenplan").StartsWith(wort, StringComparison.Ordinal), wort); Los(t); Ist.Wahr(t.Kern.Bergtour is not null, Hier(t) + t.Werte.ToJsonString()); t.Lade(); Ist.Wahr(t.Kern.Bergtour!.Gruppen[0].Leute.All(l => l.Flaschenplan == plan && l.HatLuft), $"{wort} gilt am Berg");
        }
    }

    [Pruefung] public static void F86_In_den_Rucksaecken_steht_unterwegs_alles()
    {
        using var t = new GanzeTour(5); Spieltest.StelleEin(t, Spieltest.Plaene["nose2"] with { Stil = "Alpine style", Monat = 6, Frei = false }); t.Klick("zurueck"); t.Klick("zurueck"); t.Klick("zeile_aendern", ("zeile", "funk"), ("richtung", 1)); t.Klick("weiter"); t.Klick("weiter"); var vorher = t.Werte["spalten"]!.AsArray().Take(2).SelectMany(x => x!["teile"]!.AsArray()).Select(x => S(x!["name"])).ToList(); Los(t); t.Klick("jetzt", ("nr", 0), ("knopf", 0)); for (int i = 0; i < 9 && Hier(t) != Seitennamen.AmBerg; i++) t.Klick("vorspulen", ("wie", "ereignis")); t.Klick("rucksaecke"); var da = t.Werte["spalten"]!.AsArray().SelectMany(x => x!["teile"]!.AsArray()).Select(x => S(x!["name"])).ToList();
        foreach (string x in vorher) Ist.Wahr(da.Contains(x), $"„{x}“ ist unterwegs noch da: {string.Join(", ", da)}"); Ist.Wahr(da.Contains("Radios"), "und das Funkgerät: " + string.Join(", ", da));
        var g = t.Kern.Bergtour!.Gruppen[0]; for (int i = 0; i < 2; i++) { double kg = g.Leute[i].Geher.LastKg; Ist.Gleich(t.Kern.Formate.Gewicht(kg), S(t.Werte["spalten"]![i]!["gewicht"]), "die Summe ist, was er wirklich trägt"); }
    }

    [Pruefung] public static void F97_Ein_Gipfel_hat_eine_Hoehe()
    {
        using var s = new SeitenTests.Spieler(); int n = 0; foreach (string karte in new[] { Ort.Yosemite, "massiv_06_eiger_moench_jungfrau" }) { var g = MountainMaster.Tests.Welt.Probenhilfe.Gelaende(karte); foreach (var o in g.Orte.Where(o => o.Art == "gipfel" && o.Feld >= 0 && o.Z > 0)) { n++; Ist.Wahr(g.OrteAmFeld(o.Feld).Any(i => g.Orte[i].Art == "gipfel" && g.Orte[i].Z == g.Hoehenangabe(o.Feld)), $"{o.Name}: {o.Z} und {g.Hoehenangabe(o.Feld)}"); } } Ist.Wahr(n > 10, "genug Gipfel");
    }

    [Pruefung] public static void F112_Der_Spieler_packt_Essen_wie_alle_anderen()
    {
        foreach (string plan in new[] { "nose2", "everest" })
        {
            using var t = new GanzeTour(5); Spieltest.StelleEin(t, Spieltest.Plaene[plan] with { Stil = "Alpine style", Frei = false, Leute = plan == "everest" ? 1 : 2, Monat = 6 }); var essen = t.Kern.Werte.Stand()["vorher"]!["Packliste"]!.AsArray().Take(1).Select(p => p!.AsArray().First(x => S(x!["Teil"]) == "essen")!["Menge"]!.GetValue<double>()).ToArray(); int naechte = t.Kern.Werte.Stand()["vorher"]!["Naechte"]!.GetValue<int>(); Los(t); Ist.Wahr(t.Kern.Bergtour is not null, Hier(t) + t.Werte.ToJsonString()); var g = t.Kern.Bergtour!.Gruppen[0];
            var team = t.Kern.LegeTeamAn(g.Leute.Select(l => l.Nummer).ToArray(), t.Kern.Bergtour.Verlauf.Ziellinie!, t.Kern.Bergtour.Verlauf.Beginn); /* Wie alle anderen, aber mindestens für die Nächte, die beim Packen dastehen, und einen Tag dazu (FIX-13 C, RED Prototyp 64); ab 30 Nächten reicht die Kraft nicht und die Zahl sagt nichts mehr */ double soll = Math.Max(team.Tour!.Gruppen[0].Leute[0].Rationen, naechte < 30 ? naechte + 1 : 0); /* Die Nächte rechnet das Spiel seit F75 mit dem wirklich Gepackten. Der zusätzliche Tag Essen wiegt selbst und kann die Zahl noch um eine Nacht verschieben, deshalb darf ein Tag übrig sein (STABIL) */ Ist.Wahr(essen[0] >= soll && essen[0] <= soll + 1, plan + ": gleich viele Tage Essen, erwartet " + soll + ", gefunden " + essen[0]);
        }
    }

    [Pruefung] public static void F99_Zu_wenig_Essen_steht_schon_beim_Packen_da()
    {
        string[] ziele; using (var s = new SeitenTests.Spieler()) ziele = s.Kern.Abenteuerliste.Select(x => x.Ziel).ToArray(); int knapp = 0;
        foreach (string ziel in ziele)
        {
            using var t = new GanzeTour(4); t.Klick("neue_tour"); t.Klick("zeile_aendern", ("zeile", "art"), ("richtung", 1)); t.Klick("gegend"); t.Klick("nehmen", ("gegend", ziel), ("berg", "")); t.Klick("weiter"); t.Klick("team_wuerfeln"); t.Klick("weiter"); string Reicht() => S(t.Werte["angaben"]!.AsArray().FirstOrDefault(a => S(a!["name"]) == "Enough to get there?")?["wert"]);
            for (int i = 0; i < 200 && Reicht().Length == 0; i++) t.Klick("zeile_aendern", ("zeile", "essen"), ("richtung", -1)); if (Reicht().Length == 0) continue; knapp++; string wort = Reicht(); t.Klick("los"); var g = t.Kern.Abenteuer!.Gruppen[0]; Ist.Wahr(t.Kern.Abenteuer.ReichtNicht(g) > 0, $"{ziel}: gesagt „{wort}“, unterwegs genauso");
        }
        Ist.Wahr(knapp > ziele.Length / 2, $"{knapp} von {ziele.Length}");
    }

    [Pruefung] public static void Losgehzeit_gilt_fuer_jede_Tour()
    {
        foreach (string stil in new[] { "Alpine style", Spieltest.Freisolo }) { using var t = new GanzeTour(5); Spieltest.StelleEin(t, Spieltest.Plaene["ostleiste_solo"] with { Stil = stil }); t.Klick("zurueck"); t.Klick("zurueck"); t.Klick("zeile_waehlen", ("zeile", "los"), ("nr", 10)); string wort = Spieltest.Zeile(t, "los"); t.Klick("weiter"); t.Klick("weiter"); Los(t); Ist.Gleich(9, t.Kern.Bergtour!.Gruppen[0].Beginn.Hour, $"{stil}: {wort}"); }
    }
}
