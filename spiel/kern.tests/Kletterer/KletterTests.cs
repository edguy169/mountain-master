using System.Text.Json.Nodes;
using MountainMaster.Kern;

namespace MountainMaster.Tests;

public static class KletterTests
{
    [Pruefung]
    public static void Es_gibt_66_Eigenschaften_und_jede_Vorliebe_hat_eine_Kennung()
    {
        var e = KletterHilfe.Kern.Eigenschaften;
        Ist.Gleich(66, e.Alle.Count(x => x.Art is EigenschaftArt.Koerper or EigenschaftArt.Charakter), "Eigenschaften (Körper und Charakter)");
        Ist.Gleich(e.Alle.Count, e.Alle.Select(x => x.Code).Distinct().Count(), "keine Kennung doppelt");
        var daten = KletterHilfe.Kern.Daten!;
        foreach (string datei in new[] { "figuren_alt", "figuren_neu" })
            foreach (var f in daten[datei].GetProperty("figuren").EnumerateArray())
                foreach (string feld in new[] { "personality_trait_ids", "physical_trait_ids", "positive_preference_ids", "region_interest_ids", "hard_aversions_or_constraints" })
                    if (f.TryGetProperty(feld, out var liste))
                        foreach (var c in liste.EnumerateArray()) Ist.Wahr(e.Finde(c.GetString()!) is not null, $"{datei}: unbekannt {c}");
    }

    [Pruefung]
    public static void Jeder_Name_einer_Eigenschaft_Faehigkeit_und_Stufe_hat_einen_Text()
    {
        var kern = KletterHilfe.Kern;
        foreach (var x in kern.Eigenschaften.Alle) Ist.Wahr(Bezeichnungen.Nach.ContainsKey(x.Code), "ohne Text: " + x.Code);
        foreach (var f in Enum.GetValues<Faehigkeit>()) Ist.Wahr(Bezeichnungen.Schluessel(f).StartsWith("kletterer."), f.ToString());
        foreach (var t in Enum.GetValues<Talentstufe>()) Ist.Wahr(Bezeichnungen.Schluessel(t).StartsWith("kletterer."), t.ToString());
        foreach (var s in Enum.GetValues<Schwerpunkt>()) Ist.Wahr(Bezeichnungen.Schluessel(s).StartsWith("kletterer."), s.ToString());
    }

    [Pruefung]
    public static void Beim_Wuerfeln_kommen_nie_Gegensaetze_zusammen()
    {
        var e = KletterHilfe.Kern.Eigenschaften;
        var r = new Zufall(7);
        var regionen = e.Regionen.ToList();
        for (int i = 0; i < 20000; i++)
        {
            var s = (Schwerpunkt)(i % 7);
            var hat = e.Wuerfle(r, regionen[i % regionen.Count], s).Select(n => e[n]).ToList();
            foreach (var a in hat)
            {
                Ist.Wahr(s == Schwerpunkt.FelsBigWall || !e.NurMitFelstalent(a), a.Code + " ohne Felstalent");
                foreach (var b in hat) Ist.Wahr(!e.Gegensatz(a, b), $"Gegensatz {a.Code} und {b.Code}");
            }
            Ist.Gleich(hat.Count, hat.Distinct().Count(), "nichts doppelt");
        }
    }

    [Pruefung]
    public static void Hoechstwerte_wie_in_der_Tabelle()
    {
        foreach (var s in Enum.GetValues<Schwerpunkt>())
            foreach (var f in Enum.GetValues<Faehigkeit>())
                foreach (var t in new[] { Talentstufe.Niedrig, Talentstufe.Normal, Talentstufe.Gut })
                    Ist.Gleich(8, Hoechstwerte.Fuer(t, s, f), "bis Gut geht alles bis 8");
        foreach (var s in Enum.GetValues<Schwerpunkt>())
        {
            int neun = Enum.GetValues<Faehigkeit>().Count(f => Hoechstwerte.Fuer(Talentstufe.Elite, s, f) == 9);
            Ist.Gleich(s == Schwerpunkt.Allrounder ? 8 : Hoechstwerte.Hauptfeld(s).Count, neun, "Elite " + s);
            int zehn = Enum.GetValues<Faehigkeit>().Count(f => Hoechstwerte.Fuer(Talentstufe.Aussergewoehnlich, s, f) == 10);
            Ist.Gleich(s == Schwerpunkt.Allrounder ? 0 : 2, zehn, "außergewöhnlich " + s);
        }
        var vier = new byte[] { 9, 9, 9, 8, 8, 9, 8, 8, 8, 8 };
        Ist.Wahr(Hoechstwerte.Passt(Talentstufe.Elite, Schwerpunkt.Allrounder, vier), "vier Neunen sind erlaubt");
        vier[6] = 9;
        Ist.Wahr(!Hoechstwerte.Passt(Talentstufe.Elite, Schwerpunkt.Allrounder, vier), "fünf Neunen nicht");
    }

    /// <summary>Würfelt einen Kletterer mit allen Angaben, nur zum Prüfen des Speicherns.</summary>
    internal static Kletterer Irgendeiner(Zufall r, Eigenschaften e)
    {
        var regionen = e.Regionen.ToList();
        var s = (Schwerpunkt)r.RandRange(7);
        var k = new Kletterer
        {
            Vorname = "Vorname" + r.RandRange(1000), Nachname = r.Random() < 0.1 ? "" : "Nachname" + r.RandRange(1000), Frau = r.Random() < 0.5,
            Geburtstag = DateOnly.FromDayNumber((int)r.RandRange(700000, 735000)), Land = "GERMAN", Heimat = "München", Namensliste = "DEUTSCH",
            Talent = (Talentstufe)r.RandRange(5), Schwerpunkt = s, Eigenschaften = e.Wuerfle(r, regionen[(int)r.RandRange(regionen.Count)], s),
        };
        foreach (var f in Enum.GetValues<Faehigkeit>()) k[f] = (int)r.RandInt(1, 10);
        k.Zahl = r.RandRange(1L << 31);
        k.Miene = r.Choice(new[] { "laechelt", "grimmig", "skeptisch", "ruhig" });
        k.Entstanden = (int)r.RandInt(1963, 2020);
        if (r.Random() < .5) k.Wahl = new AussehenWahl { Typ = "anden", Gesicht = (int)r.RandRange(30), Frisur = "Long", Haarfarbe = "RED", Bart = "vollbart", Brille = true, Kopf = "helm" };
        return k;
    }

    [Pruefung("spielstand")]
    public static void Speichern_und_Laden_bringt_genau_denselben_Kletterer()
    {
        var kern = KletterHilfe.Neu(11);
        var r = new Zufall(5);
        for (int i = 0; i < 1000; i++) kern.Kartei.Nimm(Irgendeiner(r, kern.Eigenschaften));
        string ordner = Directory.CreateTempSubdirectory("mm_kletterer_").FullName;
        try
        {
            string pfad = Path.Combine(ordner, "stand.json");
            SpielstandDatei.Speichern(pfad, kern.Speicherstand());
            var neu = KletterHilfe.Neu(99);
            neu.Uebernehme(SpielstandDatei.Laden(pfad).Spielstand);
            Ist.Gleich(kern.Kartei.Anzahl, neu.Kartei.Anzahl, "Anzahl");
            foreach (var k in kern.Kartei.Alle) KletterHilfe.Gleich(k, neu.Kartei[k.Nummer]);
            Ist.Gleich(1001, neu.Kartei.Nimm(Irgendeiner(r, neu.Eigenschaften)).Nummer, "die Nummern gehen weiter");
            Ist.Gleich(kern.Wuerfel.Random(), neu.Wuerfel.Random(), "der Würfel macht weiter");
        }
        finally { Directory.Delete(ordner, true); }
    }

    [Pruefung]
    public static void Kaputte_Kletterer_im_Spielstand_werden_gemeldet_und_nichts_geht_verloren()
    {
        var kern = KletterHilfe.Neu(12);
        var r = new Zufall(6);
        kern.Kartei.Nimm(Irgendeiner(r, kern.Eigenschaften));
        var stand = kern.Speicherstand();
        var liste = stand.Stand[Kartei.ImStand]!["liste"]!.AsArray();
        foreach (var (feld, wert) in new (string, JsonNode)[] { ("talent", "GIGANTISCH"), ("werte", new JsonArray(1, 2)), ("eig", new JsonArray("FLIEGT")), ("geb", "morgen"), ("nr", 77) })
        {
            var kopie = liste[0]!.DeepClone();
            kopie[feld] = wert;
            var s = kern.Speicherstand();
            s.Stand[Kartei.ImStand]!["liste"] = new JsonArray(kopie);
            var f = Ist.Wirft<SpielstandException>(() => kern.Uebernehme(s), "kaputtes Feld " + feld);
            Ist.Gleich("kletterer.spielstand_kaputt", f.Schluessel, "Meldung");
            Ist.Gleich(1, kern.Kartei.Anzahl, "der alte Inhalt bleibt");
        }
    }
}
