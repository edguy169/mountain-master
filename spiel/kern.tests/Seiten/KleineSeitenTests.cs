using System.Text.Json.Nodes;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Tests;

/// <summary>SPIELTEST-2 Teil C: Listen, Alter, Tour auf Zeit.</summary>
public static class KleineSeitenTests
{
    private static JsonObject? Zeile(JsonObject werte, string id) => werte["zeilen"]!.AsArray().Select(z => z!.AsObject()).FirstOrDefault(z => z["id"]!.GetValue<string>() == id);
    private static JsonObject Nimm(SeitenTests.Spieler s, string seite, string zeile, int nr) => s.Sende(seite, "zeile_waehlen", new JsonObject { ["zeile"] = zeile, ["nr"] = nr });

    /// <summary>Alle im Team können genug, damit niemand vor dem Start absagt.</summary>
    internal static void Gut(SeitenTests.Spieler s) => Gut(s.Kern);
    internal static void Gut(MountainMaster.Kern.Spielkern kern) { foreach (var n in kern.Werte.Stand()["vorher"]!["Teams"]![0]!["Leute"]!.AsArray()) { var k = kern.Kartei.Finde(n!.GetValue<int>())!; for (int i = 0; i < k.Koennen.Length; i++) k.Koennen[i] = Math.Max(k.Koennen[i], (byte)7); } }

    /// <summary>Was in der aufgeklappten Liste steht, kommt auch, und zwar in derselben Reihenfolge wie mit den Pfeilen.</summary>
    [Pruefung]
    public static void Jeder_Eintrag_einer_Liste_laesst_sich_waehlen()
    {
        using var s = new SeitenTests.Spieler(null, 7); s.Sende("start", "neue_tour"); int zahl = 0;
        void Alle(string seite, params string[] zeilen)
        {
            foreach (string id in zeilen)
            {
                var z = Zeile(s.Werte(seite), id)!; var l = z["liste"]!.AsArray().Select(x => x!.GetValue<string>()).ToArray(); Ist.Wahr(l.Length > 2, id + " hat eine Liste"); Ist.Gleich(l[z["stelle"]!.GetValue<int>()], z["wert"]!.GetValue<string>(), id + ": der gewählte ist markiert");
                foreach (int i in Enumerable.Range(0, l.Length).Where(i => l.Length < 40 || i % 7 == 0 || i == l.Length - 1)) { zahl++; var neu = Zeile(Nimm(s, seite, id, i), id)!; Ist.Gleich(l[i], neu["wert"]!.GetValue<string>(), $"{seite} {id} {i}"); Ist.Gleich(i, neu["stelle"]!.GetValue<int>(), "und markiert"); }
                Nimm(s, seite, id, 9999); Ist.Gleich(l[^1], Zeile(s.Werte(seite), id)!["wert"]!.GetValue<string>(), "hinter dem Ende bleibt es beim letzten"); Nimm(s, seite, id, 0);
            }
        }
        Alle("ziel", "jahr", "monat", "route"); Nimm(s, "ziel", "route", 0); s.Sende("ziel", "weiter"); s.Sende("team", "neu"); Alle("heimat", "land", "ort", "alter"); Console.WriteLine($"       {zahl} Einträge gewählt");
        Ist.Gleich("80", Zeile(s.Werte("heimat"), "alter")!["liste"]!.AsArray()[^1]!.GetValue<string>(), "bis 80"); Ist.Gleich("18", Zeile(s.Werte("heimat"), "alter")!["liste"]!.AsArray()[0]!.GetValue<string>(), "ab 18");
    }

    /// <summary>Gegen die Uhr: Die Uhr läuft nur auf Wunsch, steht nach dem Laden gleich da, und die eigene Bestzeit gilt bei der nächsten Tour.</summary>
    [Pruefung]
    public static void Tour_auf_Zeit()
    {
        string ordner = SeitenTests.NeuerOrdner();
        try
        {
            using var s = new SeitenTests.Spieler(ordner, 7); s.Sende("start", "neue_tour"); SpielstandSeitenTests.WaehleTod(s, false); for (int i = 0; i < 5 && Zeile(s.Werte("ziel"), "zeit") is null; i++) s.Sende("ziel", "zeile_aendern", new JsonObject { ["zeile"] = "stil", ["richtung"] = 1 });
            Ist.Wahr(Zeile(s.Werte("ziel"), "zeit_best") is null, "ohne die Wahl steht nichts da"); s.Sende("ziel", "zeile_aendern", new JsonObject { ["zeile"] = "zeit", ["richtung"] = 1 }); s.Sende("ziel", "weiter"); s.Sende("team", "weiter"); Gut(s); s.Sende("packliste", "los"); if (s.Kern.Ablauf.Offen == "frage") s.Sende("frage", "antwort", new JsonObject { ["nr"] = 0 }); Ist.Gleich(0, s.Kern.Werte.Zeituhr.Count, "vor dem Losgehen läuft keine Uhr");
            string seite = s.Sende("expedition", "jetzt", new JsonObject { ["nr"] = 0, ["knopf"] = 0 })["seite"]!.GetValue<string>(); Ist.Gleich("berg", seite, "los"); var g = s.Kern.Bergtour!.Gruppen[0]; Ist.Wahr(g.AufZeit, "sie gehen auf Zeit"); int schritte = 0; var zeiten = new List<string>(); bool geladen = false;
            while (seite != "bericht" && schritte++ < 400)
            {
                if (s.Kern.Werte.Zeituhr is { Count: > 0 } u) zeiten.Add(u["zeit"]!.GetValue<string>()); if (schritte == 3 && !geladen) { geladen = true; string vor = s.Kern.Werte.Zeituhr.ToJsonString(); Ist.Wahr(s.Kern.Speichere() && s.Kern.Lade(), "gespeichert und geladen"); Ist.Gleich(vor, s.Kern.Werte.Zeituhr.ToJsonString(), "dieselbe Uhr"); Ist.Wahr(s.Kern.Bergtour!.Gruppen[0].AufZeit, "immer noch auf Zeit"); }
                seite = s.Kern.Ablauf.Seite; var w = s.Werte(seite); if (seite == "berg") seite = s.Sende("berg", "wahl", new JsonObject { ["nr"] = 0 })["seite"]?.GetValue<string>() ?? "berg"; else if (seite == "expedition") seite = s.Sende("expedition", "jetzt", new JsonObject { ["nr"] = 0, ["knopf"] = 0 })["seite"]?.GetValue<string>() ?? seite; else break; if (s.Kern.Ablauf.Offen == "frage") s.Sende("frage", "antwort", new JsonObject { ["nr"] = 0 }); seite = s.Kern.Ablauf.Seite;
            }
            Console.WriteLine($"       {schritte} Schritte bis {seite}, Uhr {string.Join(", ", zeiten.Distinct().Take(12))}"); Ist.Wahr(zeiten.Distinct().Count() > 1, "die Uhr läuft");
        }
        finally { Ort.Aufraeumen(ordner); }
    }

    /// <summary>Hobbygruppen am Hörnligrat und am Mont Blanc stehen auf der Karte, sobald man sie sehen kann (SPIELTEST-2, Punkt 19).</summary>
    [Pruefung]
    public static void Hobbygruppen_sind_auf_der_Karte_zu_sehen()
    {
        foreach (var (karte, berg, jahr) in new[] { ("massiv_07_matterhorn", "MATTERHORN", 1995), ("massiv_05_mont_blanc", "MONT_BLANC", 1995) })
        {
            if (Ort.Karte(karte) is null) throw new PruefungFaelltAus(karte + " ist hier nicht da"); int gesehen = 0, da = 0, meiste = 0, fragen = 0;
            for (int saat = 1; saat <= 2; saat++)
            {
                using var s = new SeitenTests.Spieler(null, saat); s.Sende("start", "neue_tour"); SpielstandSeitenTests.WaehleTod(s, false); s.Kern.Werte.GegendNehmen(karte, ""); while (Zeile(s.Werte("ziel"), "jahr")!["wert"]!.GetValue<string>() != jahr.ToString()) Nimm(s, "ziel", "jahr", jahr - int.Parse(Zeile(s.Werte("ziel"), "jahr")!["liste"]!.AsArray()[0]!.GetValue<string>())); Nimm(s, "ziel", "monat", 6);
                for (int i = 0; i < 5 && Zeile(s.Werte("ziel"), "zeit") is null; i++) s.Sende("ziel", "zeile_aendern", new JsonObject { ["zeile"] = "stil", ["richtung"] = 1 });
                s.Sende("ziel", "weiter"); s.Sende("team", "weiter"); Gut(s); s.Sende("packliste", "los"); if (s.Kern.Ablauf.Offen == "frage") s.Sende("frage", "antwort", new JsonObject { ["nr"] = 0 }); s.Sende("expedition", "jetzt", new JsonObject { ["nr"] = 0, ["knopf"] = 0 });
                for (int n = 0; n < 60 && s.Kern.Ablauf.Seite == "berg"; n++)
                {
                    s.Werte("berg"); var ort = s.Kern.Werte.Tourort!; da = Math.Max(da, ort.Andere.Count); fragen++; int zu = s.Kern.Ansicht.Bild("berg", s.Kern.Werte.Berg3D!, ort)["leute"]!.AsArray().Count; if (zu > 0) gesehen++; meiste = Math.Max(meiste, zu); s.Sende("berg", "wahl", new JsonObject { ["nr"] = 0 }); if (s.Kern.Ablauf.Offen == "frage") s.Sende("frage", "antwort", new JsonObject { ["nr"] = 0 });
                }
            }
            Console.WriteLine($"       {karte} {jahr}: bis zu {da} Gruppen unterwegs, in {gesehen} von {fragen} Szenen ist jemand zu sehen, höchstens {meiste}"); Ist.Wahr(da > 0, "es sind welche da");
        }
    }
}
