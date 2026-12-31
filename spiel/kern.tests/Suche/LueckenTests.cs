using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.AndereTeams;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using MountainMaster.Kern.Wert;
using MountainMaster.Tests.AndereTeams;
using MountainMaster.Tests.Entscheiden;
using MountainMaster.Tests.Leiten;
using MountainMaster.Tests.Notfall;
using MountainMaster.Tests.Wert;

namespace MountainMaster.Tests.Suchlauf;

/// <summary>FIX-6: Regeln, deren Verdrehen in RED-C Runde 2 keiner Prüfung auffiel. Die Nummern sind die aus der Liste dort.</summary>
public static class LueckenTests
{
    private const BindingFlags Alles = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
    private static void Setze(object o, string name, object? wert) { var t = o.GetType(); if (t.GetProperty(name, Alles) is { } p) p.SetValue(o, wert); else (t.GetField(name, Alles) ?? throw new PruefungFehlt(name + " gibt es nicht")).SetValue(o, wert); }
    private static object? Rufe(object o, string name, params object?[] a) => (o.GetType().GetMethod(name, Alles) ?? throw new PruefungFehlt(name + " gibt es nicht")).Invoke(o, a);
    private static Entscheidung E => EntscheidenProbe.Regeln.Value;

    /// <summary>1 und 4: Allein geht er nur mit Sicherheitsabstand weiter, und ein Auftrag zählt für Verantwortungsbewusste doppelt.</summary>
    [Pruefung]
    public static void L1_L4_Allein_mit_Abstand_und_der_Auftrag()
    {
        var ich = new Person { Nummer = 1, Wesen = Wesen.Verantwortungsbewusst }; var egal = new Person { Nummer = 3 }; var chef = new Person { Nummer = 2 }; double Z(Person p, bool auftrag) => E.Zuschlag(p, new[] { chef }, chef, auftrag); double ein = Z(egal, true) - Z(egal, false); Ist.Wahr(ein > 0, "ein Auftrag zählt"); Ist.Wahr(Math.Abs(Z(ich, true) - Z(ich, false) - 2 * ein) < 1e-9, "für ihn doppelt");
        var wer = new Person { Nummer = 4 }; var anderer = new Person { Nummer = 5 }; var weiter = new Moeglichkeit(Was.Weiter) { Stunden = 2, Chance = .001 }; var um = new Moeglichkeit(Was.Umkehren) { Stunden = 1, ZumZiel = false }; var allein = new Moeglichkeit(Was.Allein) { Stunden = 2, Chance = .001, Allein = true };
        Haltung Geht(double abstand)
        {
            double g = E.Gefahr(wer, allein); var b = E.Einigen(new[] { wer, anderer }, new IReadOnlyList<Moeglichkeit>[] { new[] { weiter, um, allein }, new[] { weiter with { Chance = .5 }, um, allein with { Chance = .5 } } }, new[] { g + abstand, 5.0 }, Lagenart.NeueStelle, anderer); Ist.Gleich(1, b.Plan, "die Gruppe kehrt um"); return b.Haltungen[0];
        }
        double zieht = Math.Max(0, E.Zuschlag(wer, new[] { anderer }, anderer)), ab = E.R.AbstandNormal; Ist.Gleich(Haltung.GehtAlleinWeiter, Geht(zieht + ab + 1), "mit genug Abstand geht er allein"); Ist.Gleich(Haltung.KehrtMitUm, Geht(zieht + ab - 1), "ohne nicht");
    }

    /// <summary>2: Ein Kranker wird nie ohne einen Gesunden weggeschickt, außer er bleibt im Lager.</summary>
    [Pruefung]
    public static void L2_Kranke_nicht_allein()
    {
        var krank = new Person { Verletzt = 2 }; var gesund = new Person(); Entscheidung.Gruppenteil T(bool sicher, params Person[] p) => new(p, Grenze: 99, Sicher: sicher);
        Ist.Gleich(Entscheidung.Teilengrund.KrankerOhneHilfe, E.DarfTeilen(new[] { T(false, krank, new Person { Hoehenkrank = 2 }), T(false, gesund, gesund) }).Grund, "zwei Kranke zusammen"); Ist.Wahr(E.DarfTeilen(new[] { T(false, krank, gesund), T(false, gesund, gesund) }).Ja, "mit Begleitung ja"); Ist.Wahr(E.DarfTeilen(new[] { T(true, krank), T(false, gesund, gesund) }).Ja, "im Lager bleiben darf er");
    }

    /// <summary>5: Ist die ausgemachte Zeit da, wird geredet, nicht erst Stunden später.</summary>
    [Pruefung("test")]
    public static void L5_Umkehrzeit_gilt_sofort()
    {
        int n = 0; for (int s = 1; s <= 8 && n < 3; s++)
        {
            using var l = NotfalltourTests.Eiger(s, 2, stelle: .3); var g = l.Gruppe; if (l.Tour.Fertig || g.Abwaerts) continue; n++; Setze(g, "NeuEntscheiden", false); Setze(g, "UmkehrGefragt", false); Setze(g, "LetztesWetter", Vorausschau.Grob(l.Tour.V.Lage(g.Weg.Stellen[g.Stelle].FeldVon, g.Jetzt))); Setze(g, "LetzterKoerper", 99); Setze(g, "DunkelGefragt", g.Jetzt); Setze(g, "GefragtAn", g.Stelle);
            Setze(g, "Umkehrzeit", (DateTime?)g.Jetzt.AddMinutes(10)); Ist.Wahr(Rufe(l.Tour, "Anlass", g, g.Lebende.ToList()) is not Lagenart.Umkehrzeit, "vorher nicht"); Setze(g, "NeuEntscheiden", false); Setze(g, "Umkehrzeit", (DateTime?)g.Jetzt); Ist.Wahr(Rufe(l.Tour, "Anlass", g, g.Lebende.ToList()) is Lagenart.Umkehrzeit, "genau dann");
        }
        Ist.Wahr(n > 0, "sie sind am Berg");
    }

    /// <summary>6 und 9: Ohne Essen wird man hungrig, und Schlaf bringt mehr als Rasten.</summary>
    [Pruefung("test")]
    public static void L6_L9_Essen_und_Schlaf()
    {
        double Hunger(double rationen) { using var l = NotfalltourTests.Eiger(4, 2); foreach (var m in l.Gruppe.Leute) m.Rationen = rationen; Rufe(l.Tour, "Ruhe", l.Gruppe, 60.0, true, false); return (double)l.Gruppe.Leute.Max(m => (int)m.Koerper.Wie(Zustandsart.Hunger)); }
        Ist.Wahr(Hunger(0) > Hunger(9), "ohne Essen hungrig");
        double Kraft(bool lager) { using var l = NotfalltourTests.Eiger(4, 2, zelt: true); var g = l.Gruppe; Setze(g, "Jetzt", g.Jetzt.Date.AddHours(22)); Setze(g, "Gebaut", true); foreach (var m in g.Leute) Setze(m.Koerper, "Energie", 30.0); Rufe(l.Tour, "Ruhe", g, 8.0, lager, false); return g.Leute[0].Koerper.Energie; }
        double schlaf = Kraft(true), rast = Kraft(false); Ist.Wahr(schlaf > 30 && rast > 30, $"eine Nacht Schlaf bringt mehr als eine Nacht Rasten ({schlaf:0} und {rast:0})");
    }

    /// <summary>7: Wie viele Haken sie noch haben, steht im Spielstand.</summary>
    [Pruefung("test")]
    public static void L7_Haken_im_Spielstand()
    {
        using var l = NotfalltourTests.Eiger(2, 2); Setze(l.Gruppe, "Haken", 7.5); var neu = KletterHilfe.Neu(1); using (neu) { neu.Uebernehme(JsonSerializer.Deserialize<Spielstand>(JsonSerializer.Serialize(l.Kern.Speicherstand()))!); Ist.Gleich(7.5, neu.Bergtour!.Gruppen[0].Haken, "gleich viele"); }
    }

    /// <summary>10 und 11: Enge Freunde trauern länger, und gehen zu viele Hochträger, hören alle auf.</summary>
    [Pruefung]
    public static void L10_L11_Nach_dem_Unglueck()
    {
        var k = ExpeditionTests.Neu(1, 4, 0).L.Krise; Ist.Wahr(k.Pause(1, true) > k.Pause(1), "enge Freunde brauchen länger"); Ist.Wahr(k.Pause(2) > k.Pause(1), "beim zweiten Mal auch"); Ist.Wahr(k.HochtraegerMachenWeiter(10, 0), "geht keiner, geht es weiter"); Ist.Wahr(!k.HochtraegerMachenWeiter(10, 10), "gehen alle, ist Schluss");
    }

    /// <summary>16: Auch auf dem Anmarsch wird gegessen, eine Ration je Kopf und Tag.</summary>
    [Pruefung("test")]
    public static void L16_Anmarsch_kostet_Essen()
    {
        using var k = TeamHilfe.Kern(); var l = TeamHilfe.Leute(k, 4, 6, TeamHilfe.Neutral).Select(nr => k.Mitglied(nr, Ausstattung.Neueste(k.Welt!.Jahr, Teil.Seil), 6)).ToArray(); var m = k.BeginneAnmarsch(new Marschweg("Lager", "Dorf", 1000, 2300, 6), l, l[0].Nummer, new DateOnly(1966, 6, 1), 10, 100); double vorher = m.Rationen; k.MarschTag(); Ist.Wahr(Math.Abs(vorher - m.Rationen - l.Count(x => x.Lebt)) < 1e-9, "vier essen vier");
    }

    /// <summary>17: Was die Gruppe des Spielers an Medizin nicht braucht, liegt danach wieder im Lager.</summary>
    [Pruefung("test")]
    public static void L17_Medizin_kommt_zurueck()
    {
        int n = 0; for (int s = 1; s <= 6 && n < 2; s++)
        {
            using var k = (Spielkern)typeof(Fix6Tests).GetMethod("Jungfrau", Alles)!.Invoke(null, new object?[] { (long)s, 8, null, 0, 1966, 40 })!; var x = k.Expedition!;
            for (int i = 0; i < 15 && x.Stand == Expeditionsstand.Laeuft; i++) { int vorher = x.Lager[0].Medizin; if (k.BeginneEtappe() is not { } t) { k.RechneTag(); continue; } t.Spielweise = Spielweise.Ueberspringen; while (t.Schritt()) { } int uebrig = t.Gruppen.Sum(g => g.Medizin), nahm = vorher - x.Lager[0].Medizin; Ist.Wahr(nahm > 0, "sie nehmen welche mit"); int unten = x.Lager[0].Medizin; k.RechneTag(); if (uebrig == 0) continue; n++; Ist.Wahr(x.Lager[0].Medizin > unten, $"{uebrig} kommen zurück"); break; }
        }
        Ist.Wahr(n > 0, "es kam vor");
    }

    /// <summary>23: Einen Zeitrekord gibt es nur, wenn man deutlich schneller war als der Schnellste davor.</summary>
    [Pruefung("test")]
    public static void L23_Zeitrekord_nur_wenn_schneller()
    {
        const string route = NotfalltourTests.Nordwand; var b = new TourwertungTests.Buehne(Ort.Eiger, 1966); int[] zwei = { 1, 2 };
        bool Rekord(double stunden) { var v = new TourwertungTests.Schreiber(b, new(1966, 7, 20), false, "Eiger", route, (1, Tourrolle.Teilnehmer), (2, Tourrolle.Teilnehmer)).Route(route, zwei, stunden: stunden).Oben("Eiger", zwei).V; var w = b.W.Rechne(v).Leute[0]; b.W.Merke(v); return w.Leistungen.Any(l => l.Gipfel.Any(g => g.Rekorde.Any(r => r.Art == Rekordart.Zeit))); }
        Rekord(.4); Ist.Wahr(!Rekord(.4), "gleich schnell ist kein Rekord"); Ist.Wahr(!Rekord(.6), "langsamer schon gar nicht"); Ist.Wahr(Rekord(.1), "viel schneller schon");
    }

    /// <summary>35: Je mehr Leute eine Firmengruppe hat, desto öfter trifft es einen.</summary>
    [Pruefung]
    public static void L35_Grosse_Firmengruppen_trifft_es_oefter()
    {
        int Unfaelle(int leute)
        {
            var w = new Zufall("firma|" + leute); var von = new DateOnly(2005, 4, 10); int n = 0; for (int i = 0; i < 60; i++)
            { var e = ExpeditionTests.Baue(1 + i % 5, 4, 0, gefahr: 3); var t = new Firmenteam { Nr = i, Groesse = new(1, leute - 1, 0, 0), Hoehen = new[] { 5300.0, 6060, 6400, 7250, 8000 }, Beginn = von, Bis = von.AddDays(50) }; for (var d = von; d < von.AddDays(70) && t.Tag(d, e.Berg, KletterHilfe.Kern.Expeditionsplaner.Hoehe, _ => 0, w); d = d.AddDays(1)) { } n += t.Unfaelle.Count; }
            return n;
        }
        int klein = Unfaelle(2), gross = Unfaelle(20); Console.WriteLine($"       zu zweit {klein}, zu zwanzig {gross} Unfälle"); Ist.Wahr(gross > 3 * Math.Max(1, klein), "zehnmal so viele Leute, viel mehr Unfälle");
    }

    /// <summary>45 und 46: Fehlt im Spielstand ein Teil, der darin stehen sollte, sagt es das Spiel, und danach steht alles da wie vor dem Laden.</summary>
    [Pruefung("test")]
    public static void L45_L46_Missgluecktes_Laden_aendert_nichts()
    {
        using var k = NotfalltourTests.Eiger(3, 2).Kern; string vorher = JsonSerializer.Serialize(k.Speicherstand()); using var anderer = TeamHilfe.Kern(1975, 5); var tag = TeamHilfe.GuterTag(anderer, new DateOnly(1975, 7, 1)); TeamHilfe.Spieler(anderer, TeamHilfe.Mittellegi, tag, 4, 7, Spielweise.Selbst, TeamHilfe.Neutral); string gut = JsonSerializer.Serialize(anderer.Speicherstand());
        var ganz = JsonNode.Parse(gut)!.AsObject(); JsonObject Stand(JsonObject o) => o.First(p => p.Value is JsonObject q && q.ContainsKey("bergtour")).Value!.AsObject();
        foreach (bool fehlt in new[] { true, false })
        {
            var kaputt = JsonNode.Parse(gut)!.AsObject(); if (fehlt) Stand(kaputt).Remove("bergtour"); else Stand(kaputt)["bergtour"]!.AsObject().Remove("gruppen"); bool rot = false; try { k.Uebernehme(JsonSerializer.Deserialize<Spielstand>(kaputt.ToJsonString())!); } catch (SpielstandException) { rot = true; }
            Ist.Wahr(rot, fehlt ? "der fehlende Teil fällt auf" : "der kaputte Teil fällt auf"); Ist.Gleich(vorher, JsonSerializer.Serialize(k.Speicherstand()), "danach ist alles wie vorher");
        }
        Ist.Wahr(ganz.Count > 0, "der Stand hat Inhalt");
    }
}
