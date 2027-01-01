using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Seiten.Karriere;

namespace MountainMaster.Tests.Karriere;

/// <summary>Die Schnittstellen der Seiten im World Mode: Jede antwortet genau mit dem, was in ihrer Liste steht, und jede Auswahl kommt an.</summary>
public static class KarriereseitenTests
{
    private static (Karrierewelt K, Func<string, string, JsonObject, List<JsonNode>> Klick) Neu()
    {
        var k = Weltprobe.Neu(200, 1, Themenwahl.NurPlatzhalter, mitSpieler: true);
        var antworten = new List<JsonNode>();
        k.Kern.Bruecke.AnOberflaeche += t => antworten.Add(JsonNode.Parse(t)!);
        return (k, (seite, art, daten) =>
        {
            antworten.Clear();
            k.Kern.Bruecke.VonOberflaeche(Bruecke.Nachricht(seite, art, daten));
            foreach (var a in antworten) Ist.Wahr(a["art"]!.GetValue<string>() != "fehler", $"{seite}/{art}: {a["daten"]?["grund"]}");
            return antworten.ToList();
        });
    }

    private static JsonNode Werte(List<JsonNode> a) => a.Single(x => x["art"]!.GetValue<string>() == "werte")["daten"]!;

    [Pruefung]
    public static void Seiten_im_World_Mode_gibt_es_erst_mit_einer_Karriere()
    {
        var kern = KletterHilfe.Neu(1);
        Ist.Wahr(!kern.Bruecke.Seiten.Any(s => s.Name.StartsWith("karriere_")), "im Prototyp gibt es sie nicht");
        kern.BeginneKarriere(new Karriereangaben(160)); kern.BeginneKarriere(new Karriereangaben(160));
        Ist.Folge(Karriereseiten.Alle(kern).Select(s => s.Name).Order().ToArray(), kern.Bruecke.Seiten.Select(s => s.Name).Where(n => n.StartsWith("karriere_")).Order().ToList(), "einmal angemeldet");
    }

    [Pruefung]
    public static void Jede_Seite_im_World_Mode_schickt_ihre_Werte_und_nimmt_ihre_Auswahlen()
    {
        var (k, klick) = Neu();
        foreach (string s in Karriereseitennamen.Menue)
        {
            var a = klick(s, "start_fragen", new());
            Ist.Folge(new[] { "texte", "werte" }, a.Select(x => x["art"]!.GetValue<string>()).ToList(), s);
        }
        const string h = Karriereseitennamen.Zuhause;
        var w = Werte(klick(h, "start_fragen", new()));
        Ist.Gleich(7, w["woche"]!.AsArray().Count, "sieben Tage"); Ist.Gleich(-1, w["woche"]![0]!["abstand"]!.GetValue<int>(), "die Woche beginnt am Montag, heute ist Dienstag");
        w = Werte(klick(h, "tag_setzen", new() { ["tag"] = 3, ["erste"] = "training", ["erste_angabe"] = "strength", ["zweite"] = "", ["zweite_angabe"] = "" }));
        Ist.Wahr(w["woche"]![4]!["einzeln"]!.GetValue<bool>() && w["woche"]![4]!["erste"]!["angabe"]!.GetValue<string>() == "strength", "der Freitag ist anders belegt");
        w = Werte(klick(h, "weiter", new() { ["tage"] = 7 }));
        Ist.Gleich(new DateOnly(1963, 1, 8), k.Heute, "eine Woche weiter");
        Ist.Wahr(w["kopf"]!["name"]!.GetValue<string>() == k.Bestand[k.Spieler].Name && w["kopf"]!["gesicht"]!["angaben"] is not null, "Name und Gesicht in der Leiste");
        klick(h, "halt_setzen", new() { ["grund"] = "geldaus", ["an"] = false }); klick(h, "halt_setzen", new() { ["grund"] = "termin", ["an"] = false });
        Ist.Wahr(!k.Kalender.HaeltBei(Anhaltegrund.GeldAus) && k.Kalender.HaeltBei(Anhaltegrund.Termin), "Geld abgeschaltet, Termine nicht");
        var weiter = klick(h, "seite", new() { ["id"] = Karriereseitennamen.Welt });
        Ist.Gleich(Karriereseitennamen.Welt, weiter.Single()["daten"]!["seite"]!.GetValue<string>(), "das Menü führt zur Welt");

        w = Werte(klick(Karriereseitennamen.Welt, "suchen", new() { ["text"] = "matterhorn" }));
        Ist.Wahr(w["gefunden"]!.AsArray().Any(b => b!["name"]!.GetValue<string>() == "Matterhorn"), "gefunden");
        int gegend = w["gefunden"]![0]!["gegend"]!.GetValue<int>();
        w = Werte(klick(Karriereseitennamen.Welt, "gegend", new() { ["nr"] = gegend }));
        Ist.Wahr(w["gegend"]!["berge"]!.AsArray().Any(b => b!["name"]!.GetValue<string>() == "Matterhorn"), "in der Gegend steht das Matterhorn");

        klick(Karriereseitennamen.Welt, "suchen", new() { ["text"] = "eiger" }); Ist.Gleich(Karriereseitennamen.Berg, klick(Karriereseitennamen.Welt, "knopf", new() { ["id"] = "berg_OBJ_ALPS_BERNESE_ALPS_EIGER" }).Single(x => x["art"]!.GetValue<string>() == "zeige")["daten"]!["seite"]!.GetValue<string>(), "ein Klick auf einen Berg zeigt seine Geschichte");

        const string alle = Karriereseitennamen.Alle; w = Werte(klick(alle, "start_fragen", new()));
        Ist.Gleich("Tsering Norbu", w["leute"]![0]!["name"]!.GetValue<string>(), "der mit dem größten Lebenswerk steht oben, wie im Entwurf");
        string id = w["leute"]![0]!["id"]!.GetValue<string>(); Ist.Gleich(Karriereseitennamen.Leute, klick(alle, "person", new() { ["id"] = id }).Single()["daten"]!["seite"]!.GetValue<string>(), "ein Klick führt zu ihm");
        w = Werte(klick(Karriereseitennamen.Leute, "start_fragen", new())); Ist.Gleich("Tsering Norbu", w["person"]!["name"]!.GetValue<string>(), "sein Profil");
        w = Werte(klick(alle, "filtern", new() { ["nur"] = "tot" })); Ist.Wahr(w["leute"]!.AsArray().All(x => x!["stern"]!.GetValue<bool>()), "am Anfang sind nur die Toten der Hall of Fame tot");

        // Eine eigene Fahrt absagen
        var f = k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, "OBJ_ALPS_BERNESE_ALPS_EIGER", "", k.Spieler, new[] { k.Spieler }, k.Heute.AddDays(30), 3)).Fahrt;
        if (f is null) { k.Fahrten.SageAb(k.Fahrten.Naechste(k.Spieler)!, Platzgrund.Abgesagt); f = k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, "OBJ_ALPS_BERNESE_ALPS_EIGER", "", k.Spieler, new[] { k.Spieler }, k.Heute.AddDays(30), 3)).Fahrt!; }
        w = Werte(klick(Karriereseitennamen.Vorhaben, "start_fragen", new()));
        Ist.Wahr(w["fahrten"]!.AsArray().Any(x => x!["nr"]!.GetValue<int>() == f.Nr && x["ziel"]!.GetValue<string>() == "Eiger" && x["ab_tag"]!.GetValue<int>() == 30), "steht in den Vorhaben");
        klick(Karriereseitennamen.Vorhaben, "absagen", new() { ["nr"] = f.Nr });
        Ist.Gleich(Fahrtstand.Geplatzt, f.Stand, "abgesagt");
        Ist.Wahr(klick(h, "bis_etwas_passiert", new()).Count > 0, "vorspulen, bis etwas passiert");
    }

    [Pruefung]
    public static void Eine_Seite_mit_tausend_Leuten_ist_in_einem_Klick_da()
    {
        var k = Weltprobe.Neu(1000, 1, Themenwahl.NurPlatzhalter, mitSpieler: true);
        foreach (string s in Karriereseitennamen.Menue.Append(Karriereseitennamen.Alle))
        {
            var uhr = System.Diagnostics.Stopwatch.StartNew();
            k.Kern.Bruecke.VonOberflaeche(Bruecke.Nachricht(s, "start_fragen", new()));
            Ist.Wahr(uhr.Elapsed.TotalSeconds <= .2, $"{s} braucht {uhr.ElapsedMilliseconds} ms, ein Klick darf 200 dauern");
        }
    }
}
