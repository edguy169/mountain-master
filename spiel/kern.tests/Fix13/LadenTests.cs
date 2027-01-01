using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Seiten;

namespace MountainMaster.Tests;

/// <summary>FIX-13 Teil C, Laden und Speichern: 17, 18, 42, 43, 44, 90, 114, 116, 129.</summary>
public static class LadenTests
{
    private static string S(JsonNode? n) => n?.GetValue<string>() ?? "";
    private static string Hier(GanzeTour t) => t.Drueber ?? t.Seite;
    private static void Zeile(GanzeTour t, string id, int richtung) => t.Klick("zeile_aendern", ("zeile", id), ("richtung", richtung));
    private static List<int> Team(GanzeTour t) => t.Kern.Werte.Stand()["vorher"]!["Teams"]![0]!["Leute"]!.AsArray().Select(n => n!.GetValue<int>()).ToList();
    private static Spieltest.Plan Eiger(int leute, string stil = "Alpine style") => new("massiv_06_eiger_moench_jungfrau", "OBJ_ALPS_BERNESE_ALPS_EIGER", "", 1985, 7, stil, false, leute);

    [Pruefung] public static void F17_Nach_dem_Laden_geht_der_Routenwechsel()
    {
        using var t = new GanzeTour(5); Spieltest.StelleEin(t, Eiger(2)); t.Klick("los"); for (int i = 0; i < 3 && Hier(t) == Seitennamen.Frage; i++) t.Klick("antwort", ("nr", 0)); var tag = t.Kern.Bergtour!.Verlauf.Beginn; t.Lade();
        t.Klick("plan"); t.Klick("aendern", ("id", "route")); var r = t.Werte["routen"]!.AsArray(); string erste = S(t.Werte["titel"]); t.Klick("zurueck"); Spieltest.Nimm(t, S(r[^1]!["name"])); t.Klick("los"); for (int i = 0; i < 3 && Hier(t) == Seitennamen.Frage; i++) t.Klick("antwort", ("nr", 0));
        Ist.Gleich(tag, t.Kern.Bergtour!.Verlauf.Beginn, "der Tag der Tour bleibt " + erste);
    }

    [Pruefung] public static void F18_Die_offene_Frage_steht_im_Spielstand()
    {
        int gesehen = 0; for (int nr = 1; nr < 12 && gesehen < 3; nr++)
        {
            using var t = new GanzeTour(nr); t.Klick("neue_tour"); Zeile(t, "art", 1); t.Klick("weiter"); t.Klick("team_wuerfeln"); t.Klick("weiter"); t.Klick("los");
            for (int i = 0; i < 40 && t.Kern.Abenteuer is { Fertig: false, Frage: null }; i++) { if (ZwillingTests.Naechster(t, new Random(i)) is not { } k) break; t.Klick(k.Art, k.Daten); }
            if (t.Kern.Abenteuer?.Frage is not { } f) continue; gesehen++; var stand = t.Kern.Speicherstand(); Ist.Wahr(stand.Stand["abenteuer"]!["lauf"]!["frage"] is JsonObject, "die Frage steht im Stand"); string vorher = Bild(f); t.Lade(); Ist.Gleich(vorher, Bild(t.Kern.Abenteuer!.Frage!), "und kommt genauso wieder");
        }
        Ist.Wahr(gesehen > 0, "es gab eine Frage"); static string Bild(Kern.Abenteuer.Abenteuerfrage f) => $"{f.Gruppe} {f.Anlass} {f.Wer} {f.Rat} {f.Worum} " + string.Join("|", f.Wahlen.Select(w => $"{w.Tat} {w.Gefahr:R} {Math.Min(w.Tage, 1e9):R} {w.Meinung}"));
    }

    [Pruefung] public static void F42_Offene_Meldungen_kommen_mit()
    {
        using var t = new GanzeTour(2); Spieltest.StelleEin(t, Eiger(2)); t.Klick("los"); for (int i = 0; i < 3 && Hier(t) == Seitennamen.Frage; i++) t.Klick("antwort", ("nr", 0)); var b = t.Kern.Bergtour!;
        b.Ereignisse.Clear(); foreach (object wert in new object[] { 3, 4.0, "halb" }) b.Ereignisse.Add(Bergereignis.Neu("berg.teil_kaputt", new DateOnly(1985, 7, 3), 6.25, 1234, new[] { 1 }, new[] { wert }, new[] { 7 }, null)); string Alle() => string.Join("|", t.Kern.Bergtour!.Ereignisse.Select(e => e.Speichern().ToJsonString())); string vorher = Alle();
        var s = t.Kern.Speicherstand(); t.Kern.Uebernehme(s); Ist.Gleich(3, t.Kern.Bergtour!.Ereignisse.Count, "die Meldungen sind noch da"); Ist.Gleich(vorher, Alle(), "und sagen dasselbe"); var w = t.Kern.Bergtour.Ereignisse.Select(e => e.Werte[0]).ToArray(); Ist.Wahr(w[0] is int && w[1] is double && w[2] is string, "ganze Zahlen bleiben ganze Zahlen");
    }

    [Pruefung] public static void F43_Blaettern_auf_Wo_und_wann_aendert_nichts()
    {
        using var t = new GanzeTour(3); Spieltest.StelleEin(t, Spieltest.Plaene["everest"]); t.Klick("zurueck"); t.Klick("zurueck"); Ist.Gleich(Seitennamen.Ziel, t.Seite, "Wo und wann"); Zeile(t, "traeger", 1); Zeile(t, "traeger", 1); var team = Team(t); string vorher = t.Werte.ToJsonString();
        foreach (string id in t.Werte["zeilen"]!.AsArray().Select(z => (Id: S(z!["id"]), Frei: z["frei"]!.GetValue<bool>())).Where(z => z.Frei && z.Id.Length > 0 && z.Id is not ("art" or "worum" or "tod")).Select(z => z.Id).ToArray())
            foreach (int weit in new[] { 1, 2, 3 })
            {
                for (int i = 0; i < weit; i++) Zeile(t, id, 1); for (int i = 0; i < weit; i++) Zeile(t, id, -1);
                string jetzt = t.Werte.ToJsonString(); int a = 0; while (a < Math.Min(vorher.Length, jetzt.Length) && vorher[a] == jetzt[a]) a++; Ist.Wahr(vorher == jetzt, $"{id}, {weit} vor und zurück: {vorher[Math.Max(0, a - 60)..Math.Min(vorher.Length, a + 60)]} statt {jetzt[Math.Max(0, a - 60)..Math.Min(jetzt.Length, a + 60)]}"); Ist.Folge(team, Team(t), id + ", die Gruppe bleibt");
            }
        // Solo und zurück, auch mit Free solo dazwischen
        for (int i = 0; i < 9 && Spieltest.Zeile(t, "stil") != "Alpine style"; i++) Zeile(t, "stil", 1); Ist.Gleich("No", Spieltest.Zeile(t, "frei"), "mit Haken"); Zeile(t, "solo", 1); Ist.Gleich(1, Team(t).Count, "allein"); Zeile(t, "freisolo", 1); Zeile(t, "freisolo", 1); Ist.Gleich("No", Spieltest.Zeile(t, "frei"), "danach wieder wie vorher"); Zeile(t, "solo", 1); Ist.Folge(team, Team(t), "alle sind wieder da");
        // Auch das Alter bleibt, wenn man bei Solo das Jahr wechselt
        int[] alter = team.Select(n => t.Kern.Kartei[n].Alter(new DateOnly(1975, 4, 1))).ToArray(); Zeile(t, "solo", 1); Zeile(t, "jahr", 1); Zeile(t, "solo", 1); Zeile(t, "jahr", -1); Ist.Folge(alter, team.Select(n => t.Kern.Kartei[n].Alter(new DateOnly(1975, 4, 1))).ToArray(), "das Alter bleibt");
        // Wer wirklich solo losgeht, ist allein
        Zeile(t, "solo", 1); t.Klick("weiter"); t.Klick("weiter"); t.Klick("los"); for (int i = 0; i < 3 && Hier(t) == Seitennamen.Frage; i++) t.Klick("antwort", ("nr", 0)); if (t.Kern.Werte.TourLaeuft) Ist.Wahr(team.Skip(1).All(n => t.Kern.Kartei.Finde(n) is null), "die anderen sind zu Hause");
    }

    [Pruefung] public static void F44_Eine_neue_Tour_ist_eine_neue_Welt()
    {
        using var t = new GanzeTour(4); Spieltest.StelleEin(t, Eiger(3)); t.Klick("los"); for (int i = 0; i < 3 && Hier(t) == Seitennamen.Frage; i++) t.Klick("antwort", ("nr", 0)); var k = t.Kern; var team = Team(t); k.Beziehungen.Setze(team[0], team[1], 90, 90); k.Beziehungen.Setze(team[1], 99, 90, 90); k.Einsaetze.Add(null!); k.LandDerSeite = "X"; _ = k.Koerper(team[0]);
        k.Werte.NeueTour(); foreach (int a in Enumerable.Range(1, 12)) foreach (int b in Enumerable.Range(1, 12)) Ist.Wahr(!k.Beziehungen.Kennt(a, b), $"{a} kennt {b} noch nicht"); Ist.Gleich(0, k.Einsaetze.Count, "kein alter Einsatz"); Ist.Wahr(k.LandDerSeite is null, "und kein altes Land");
    }

    [Pruefung] public static void F90_Ein_Profil_ansehen_aendert_niemanden()
    {
        using var t = new GanzeTour(6); t.Klick("neue_tour"); t.Klick("weiter"); t.Klick("team_wuerfeln"); foreach (int nr in new[] { 0, 1 })
        {
            int wer = Team(t)[nr]; var k = t.Kern.Kartei[wer]; var (tag, zahl, name, liste) = (k.Geburtstag, k.Zahl, k.Name, k.Namensliste); string wuerfel = string.Join(",", t.Kern.Wuerfel.Zustand.Z.Take(5)) + t.Kern.Wuerfel.Zustand.Pos; string seite = t.Werte.ToJsonString();
            t.Klick("profil", ("nr", nr)); t.Klick("aendern"); t.Lade(); for (int i = 0; i < 6 && t.Seite != Seitennamen.Team; i++) t.Klick("weiter"); Ist.Gleich(Seitennamen.Team, t.Seite, "durch alle Schritte"); Ist.Gleich(wer, Team(t)[nr], "es ist derselbe"); k = t.Kern.Kartei[wer]; Ist.Wahr((tag, zahl, name, liste) == (k.Geburtstag, k.Zahl, k.Name, k.Namensliste), "genau derselbe"); Ist.Gleich(wuerfel, string.Join(",", t.Kern.Wuerfel.Zustand.Z.Take(5)) + t.Kern.Wuerfel.Zustand.Pos, "und gewürfelt wurde nichts"); Ist.Gleich(seite, t.Werte.ToJsonString(), "auf der Seite steht dasselbe");
            // Nur der Name ist neu, dann bleiben Geburtstag und Gesicht
            t.Klick("profil", ("nr", nr)); t.Klick("aendern"); t.Kern.Werte.NameSchreiben("Otto", "Neumann" + (char)('a' + nr)); for (int i = 0; i < 6 && t.Seite != Seitennamen.Team; i++) t.Klick("weiter"); k = t.Kern.Kartei[Team(t)[nr]]; Ist.Gleich("Otto", k.Vorname, "der Name ist neu"); Ist.Wahr(tag == k.Geburtstag && zahl == k.Zahl, "sonst nichts");
        }
    }

    [Pruefung] public static void F114_Eine_Frage_vor_der_Tour_bleibt_offen()
    {
        using var t = new GanzeTour(7); t.Klick("neue_tour"); t.Klick("gegend"); t.Klick("nehmen", ("gegend", "massiv_06_eiger_moench_jungfrau"), ("berg", "")); for (int i = 0; i < 30 && !t.Werte["zeilen"]!.AsArray().Any(z => S(z!["id"]) == "ausgang"); i++) Zeile(t, "berg", 1); t.Klick("weiter"); t.Klick("weiter"); t.Klick("los"); Ist.Gleich(Seitennamen.Frage, Hier(t), "zu welchem Berg?"); string frage = t.Werte.ToJsonString(); t.Lade(); Ist.Gleich(Seitennamen.Frage, t.Kern.Ablauf.Offen ?? "", "die Frage steht wieder da"); Ist.Gleich(frage, t.Werte.ToJsonString(), "dieselbe");
    }

    [Pruefung] public static void F129_Ein_halber_Spielstand_gilt_nicht_als_heil()
    {
        string ordner = Path.Combine(Path.GetTempPath(), "mm_f129_" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(ordner); string pfad = Path.Combine(ordner, "stand.json");
        try
        {
            using var t = new GanzeTour(8); Spieltest.StelleEin(t, Eiger(2)); t.Klick("los"); for (int i = 0; i < 3 && Hier(t) == Seitennamen.Frage; i++) t.Klick("antwort", ("nr", 0)); for (int i = 0; i < 6 && ZwillingTests.Naechster(t, new Random(i)) is { } k; i++) t.Klick(k.Art, k.Daten);
            SpielstandDatei.Speichern(pfad, t.Kern.Speicherstand()); string heil = File.ReadAllText(pfad); Ist.Wahr(SpielstandDatei.Laden(pfad).Spielstand.Heil, "der heile Stand ist heil"); int n = 0;
            foreach (string teil in JsonNode.Parse(heil)!["stand"]!.AsObject().Select(x => x.Key).ToArray()) if (JsonNode.Parse(heil)!["stand"]![teil] is JsonObject da) foreach (string was in da.Select(x => x.Key).ToArray())
            {
                var o = JsonNode.Parse(heil)!.AsObject(); o["stand"]![teil]!.AsObject().Remove(was); File.WriteAllText(pfad, o.ToJsonString()); string satz = ""; var tour = t.Kern.Bergtour; try { t.Kern.Uebernehme(SpielstandDatei.Laden(pfad).Spielstand); } catch (SpielstandException e) { satz = e.Text.Schluessel; } n++; Ist.Wahr(satz.StartsWith("spielstand.", StringComparison.Ordinal) || satz.Length > 0, $"{teil}/{was} fehlt und niemand merkt es"); Ist.Wahr(ReferenceEquals(tour, t.Kern.Bergtour), "das Spiel läuft weiter");
            }
            Ist.Wahr(n > 20, "viele Teile geprüft"); var alt = JsonNode.Parse(heil)!.AsObject(); alt.Remove("summe"); File.WriteAllText(pfad, alt.ToJsonString()); t.Kern.Uebernehme(SpielstandDatei.Laden(pfad).Spielstand);          // ältere Stände haben keine Summe und laden weiter
        }
        finally { Directory.Delete(ordner, true); }
    }
}
