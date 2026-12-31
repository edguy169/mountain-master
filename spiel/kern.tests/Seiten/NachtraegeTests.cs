using System.Text.Json.Nodes;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Seiten.Spiel;
using static MountainMaster.Tests.SeitenTests;

namespace MountainMaster.Tests;

/// <summary>Nachträge zu S6 aus FIX-5 und FIX-6: Rollen, Frage im Sturm, Abstieg, dazu die Auswahl der Gegend und die englischen Titel.</summary>
public static class NachtraegeTests
{
    private static JsonObject D(params (string, JsonNode)[] w) { var o = new JsonObject(); foreach (var (k, v) in w) o[k] = v; return o; }

    [Pruefung]
    public static void Der_Leiter_gibt_die_Rollen_weiter()
    {
        using var s = new Spieler(); SpielstandSeitenTests.GeheLos(s, 2); var x = s.Kern.Expedition!; Ist.Wahr(x.Rollen.Count > 0, "ab vier Leuten gibt es Rollen");
        s.Sende("expedition", "seite", D(("id", "planung"))); Ist.Wahr(s.Werte("planung")["zeilen"]!.AsArray().Any(z => z!["id"]!.GetValue<string>() == "rollen"), "sie stehen in der Planung"); Ist.Gleich("rollen", s.Sende("planung", "aendern", D(("id", "rollen")))["seite"]!.GetValue<string>(), "Ändern öffnet sie");
        var beste = x.Rollen.ToDictionary(r => r.Key, r => r.Value); var w = s.Werte("rollen"); Ist.Gleich(x.Rollen.Count, w["zeilen"]!.AsArray().Count, "jede Rolle eine Zeile"); Ist.Wahr(w["kann_aendern"]!.GetValue<bool>(), "der Leiter darf");
        foreach (var r in beste.Keys)
        {
            int vorher = x.Rollen[r]; s.Sende("rollen", "zeile_aendern", D(("zeile", ((int)r).ToString()), ("richtung", 1))); Ist.Wahr(x.Rollen[r] != vorher && x.Leute.Any(l => l.Nummer == x.Rollen[r] && !l.Hochtraeger), $"{r} hat jetzt jemand anderes aus dem Team"); Ist.Wahr(r != Teamrolle.Stellvertreter || x.Rollen[r] != x.Leiter, "der Leiter vertritt sich nicht selbst");
        }
        s.Sende("rollen", "vorschlagen"); foreach (var (r, wer) in beste) Ist.Gleich(wer, x.Rollen[r], $"Vorschlag für {r}"); s.Sende("rollen", "zeile_aendern", D(("zeile", "99"), ("richtung", 1))); Ist.Gleich("planung", s.Sende("rollen", "schliessen")["seite"]!.GetValue<string>(), "zurück zur Planung");
    }

    [Pruefung]
    public static void Nach_dem_Absagen_steigen_sie_ab_bis_zum_Bericht()
    {
        int sturm = 0, abstieg = 0;
        for (int nr = 1; nr <= 12 && abstieg == 0; nr++)
        {
            using var s = new Spieler(null, nr); string Los(string v, string art, JsonObject? d = null) => s.Sende(v, art, d)["seite"]?.GetValue<string>() ?? v; string seite = SpielstandSeitenTests.GeheLos(s, 2); bool ab = false; int klicks = 0;
            for (int i = 0; i < 400 && seite != Seitennamen.Bericht; i++)
            {
                if (s.Kern.Expedition is not { } x) break;                                                  // auf dieser Route gibt es keinen Platz für Lager
                if (seite == Seitennamen.Frage)
                {
                    bool imSturm = x.Sturmfrage is not null && x.LagerFrage is null && !x.AlleinFrage; if (imSturm) { sturm++; Ist.Gleich(2, s.Werte("frage")["antworten"]!.AsArray().Count, "hinausgehen oder abwarten"); }
                    seite = Los(seite, "antwort", D(("nr", 0))); if (imSturm) Ist.Wahr(x.Sturmfrage is null, "die Frage ist beantwortet"); continue;
                }
                if (seite == Seitennamen.AmBerg) { seite = Los(seite, "spielweise", D(("nr", 2))); continue; }
                if (!ab && abstieg == 0 && x.Leute.Any(l => l.Wo > 0 && l.M.Lebt))
                {
                    Los("expedition", "seite", D(("id", "planung"))); Los("planung", "absagen"); seite = Los("frage", "antwort", D(("nr", 0))); if (seite == Seitennamen.Bericht) break; if (seite == Seitennamen.Planung) seite = Los("planung", "zurueck"); if (seite != Seitennamen.Expedition) continue;
                    if (!x.ZiehtAb) continue; ab = true; abstieg++; Ist.Wahr(s.Werte("expedition")["abstieg"]!.GetValue<bool>(), "die Seite weiß, dass es hinuntergeht"); Ist.Wahr(!s.Werte("planung")["kann_absagen"]!.GetValue<bool>(), "zweimal absagen geht nicht"); continue;
                }
                seite = Los("expedition", "vorspulen", D(("wie", ab ? "ereignis" : "tag"))); if (ab) klicks++;
            }
            if (ab) { Ist.Gleich(Seitennamen.Bericht, seite, "unten steht der Bericht"); Ist.Wahr(klicks <= 12, $"„Weiter“ läuft von selbst bis unten durch, hier waren es {klicks} Klicks"); }
        }
        Ist.Wahr(abstieg > 0, "einmal abgesagt, während jemand oben war");      // die Frage im Sturm ist selten, dort klickt sie die Probe (probe_nachtraege.py)
    }

    [Pruefung]
    public static void Der_Rueckweg_ueber_ein_Pendel_laesst_sich_zeigen()
    {
        using var s = new Spieler(); s.Kern.Betrete("massiv_09_yosemite"); var g = s.Kern.Gelaende!; s.Kern.BaueWelt(1975, 1); var nose = g.Routen.First(r => r.Name == "The Nose"); var auf = MountainMaster.Kern.Bewegung.Weg.Auf(g, nose, s.Kern.Unterwegs.Regeln); Ist.Wahr(auf.HatPendel, "die Nose hat ein Pendel");
        var hin = nose.Felder; var zurueck = hin.Reverse().ToArray(); Ist.Wahr(Enumerable.Range(1, hin.Length - 1).Any(i => !g.SindNachbarn(hin[i - 1], hin[i]) && g.PendelVon(hin[i - 1], hin[i]) is not null), "zwei Felder hängen nur am Pendel zusammen");
        Ist.Gleich(zurueck.Length, MountainMaster.Kern.Linien.Linie.Neu(g, "x", MountainMaster.Kern.Linien.Linienart.Gezeichnet, zurueck, auchZurueck: true).Anzahl, "zurück am hängenden Seil"); bool ging = true; try { MountainMaster.Kern.Linien.Linie.Neu(g, "x", MountainMaster.Kern.Linien.Linienart.Gezeichnet, zurueck); } catch (ArgumentException) { ging = false; } Ist.Wahr(!ging, "geplant wird ein Pendel nur in seine Richtung");
    }

    [Pruefung]
    public static void Eine_Gegend_vom_Blatt_nimmt_Berg_und_Jahr_mit()
    {
        using var s = new Spieler(); s.Sende("start", "neue_tour"); s.Sende("ziel", "gegend"); var alle = s.Werte("gegend")["gegenden"]!.AsArray(); string T(JsonNode? n, string k) => n![k]!.GetValue<string>();
        var regionen = s.Werte("gegend")["regionen"]!.AsArray().Select(r => T(r, "id")).ToHashSet(); foreach (var g in alle) Ist.Wahr(regionen.Contains(T(g, "region")) && g!["berge"]!.AsArray().Count > 0, T(g, "id") + " hat eine Region und Berge");
        int spaeter = 0; int vorher; do { vorher = s.Kern.Werte.Berg3D?.Jahr ?? int.MaxValue; s.Sende("ziel", "zeile_aendern", D(("zeile", "jahr"), ("richtung", -1))); } while (s.Kern.Werte.Berg3D!.Jahr < vorher); s.Sende("ziel", "zeile_aendern", D(("zeile", "jahr"), ("richtung", 1)));      // bis zum ersten Jahr der Gegend, da fehlt anderswo noch manches
        foreach (var g in s.Werte("gegend")["gegenden"]!.AsArray())
        {
            string jahr = s.Kern.Werte.Berg3D!.Jahr.ToString(), berg = T(g!["berge"]!.AsArray()[^1], "id"); var heute = s.Werte("gegend")["gegenden"]!.AsArray().Single(x => T(x, "id") == T(g, "id")); s.Sende("gegend", "nehmen", D(("gegend", T(g, "id")), ("berg", berg)));
            Ist.Gleich(T(g, "id"), s.Kern.Werte.Berg3D!.Gegend, "Gegend"); if (T(heute, "ab").Length > 0) { spaeter++; Ist.Wahr(T(heute, "ab").EndsWith(s.Kern.Werte.Berg3D.Jahr.ToString(), StringComparison.Ordinal), "das Jahr springt dahin, wo es losgeht"); } else { Ist.Gleich(jahr, s.Kern.Werte.Berg3D.Jahr.ToString(), "sonst bleibt es"); if (heute!["berge"]!.AsArray().Any(b => T(b, "id") == berg)) Ist.Gleich(berg, s.Kern.Werte.Berg3D.Ziel, "der Berg"); }
        }
        s.Sende("ziel", "zeile_aendern", D(("zeile", "jahr"), ("richtung", -1))); string da = s.Kern.Werte.Berg3D!.Gegend; s.Sende("gegend", "nehmen", D(("gegend", "mond"), ("berg", ""))); Ist.Gleich(da, s.Kern.Werte.Berg3D!.Gegend, "eine Gegend, die es nicht gibt, ändert nichts"); Ist.Wahr(spaeter > 0, "manche Gegend gibt es erst später");
    }

    [Pruefung]
    public static void Deutsche_Routennamen_bekommen_englische_Titel()
    {
        foreach (var (de, en) in new[]
        {
            ("Nordostgrat über den Nordsattel", "Northeast Ridge via the North Col"), ("Abruzzi-Sporn bis zum Gipfel", "Abruzzi Spur to the Summit"), ("Normalweg", "Normal Route"), ("Erstbesteigung 1966 über Sattel und Eisbruch am Mount Shinn", "1966 First Ascent via Col and Icefall on Mount Shinn"),
            ("Slowenische Route durch die Südsüdostwand", "Slovenian Route through the South-Southeast Face"), ("Arête de la Table", "Arête de la Table"), ("Cassin", "Cassin"), ("Schusterweg", "Schusterweg"),
        }) Ist.Gleich(en, Titel.Englisch(de), de);
        Ist.Gleich("Großer Priel", Titel.Englisch("Großer Priel", true), "Berge behalten ihren Namen"); Ist.Gleich("Liskamm West Summit", Titel.Englisch("Liskamm Westgipfel", true), "Himmelsrichtungen nicht");
    }
}
