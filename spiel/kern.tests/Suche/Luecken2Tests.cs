using System.Reflection;
using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.AndereTeams;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Szenen;
using MountainMaster.Kern.Welt;
using MountainMaster.Kern.Wert;
using MountainMaster.Tests.AndereTeams;
using MountainMaster.Tests.Leiten;
using MountainMaster.Tests.Notfall;
using MountainMaster.Tests.Szenen;
using MountainMaster.Tests.Welt;
using Bergereignis = MountainMaster.Kern.Entscheiden.Bergereignis;
using Linie = MountainMaster.Kern.Linien.Linie;

namespace MountainMaster.Tests.Suchlauf;

/// <summary>FIX-7: Die zwölf Regeln, deren Verdrehen nach FIX-6 noch keiner Prüfung auffiel, dazu die beiden Vermutungen und Bhutan. Die Nummern sind die aus BERICHT_RED2_C.</summary>
public static class Luecken2Tests
{
    private const BindingFlags Alles = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
    private static void Setze(object o, string name, object? wert) { var t = o.GetType(); if (t.GetProperty(name, Alles) is { } p) p.SetValue(o, wert); else (t.GetField(name, Alles) ?? throw new PruefungFehlt(name + " gibt es nicht")).SetValue(o, wert); }
    private static object? Hole(object o, string name) => o.GetType().GetProperty(name, Alles) is { } p ? p.GetValue(o) : (o.GetType().GetField(name, Alles) ?? throw new PruefungFehlt(name + " gibt es nicht")).GetValue(o);
    private static object? Rufe(object o, string name, params object?[] a) => (o.GetType().GetMethod(name, Alles) ?? throw new PruefungFehlt(name + " gibt es nicht")).Invoke(o, a);

    // ---- Expedition ----------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>12: Wer hoch oben mit Flasche geht, verbraucht sie unterwegs, und je länger der Weg, desto mehr.</summary>
    [Pruefung]
    public static void L12_Flaschen_unterwegs()
    {
        double Weg(double teil, bool luft)
        {
            var e = ExpeditionTests.Neu(1, 12, 20, gefahr: 0); int von = e.Letztes - 1; foreach (var l in e.Lager) Setze(l, "Steht", true); Ist.Wahr(e.Lager[e.Letztes].Hoehe > 7500, "das letzte Lager liegt hoch genug"); var t = e.Leute.Where(x => !x.Hochtraeger).Take(2).ToList(); foreach (var x in t) Setze(x, "Wo", von); Setze(e.Lager[von], "Flaschen", luft ? 40.0 : 0);
            var oben = (List<Expeditionsteilnehmer>)Rufe(e, "Gang", t, von, e.Letztes, .3, false, teil, false)!; Ist.Gleich(2, oben.Count, "beide kommen an"); Ist.Wahr(t.All(x => x.M.Koerper.Sauerstoff.Summe < 1e-9), "danach hat keiner eine am Körper"); return (luft ? 40 : 0) - e.Lager[von].Flaschen;
        }
        double ganz = Weg(1, true), halb = Weg(.5, true); Console.WriteLine($"       zu zweit ins letzte Lager {ganz:0.00} Flaschen, halber Weg {halb:0.00}"); Ist.Wahr(ganz > .5, "Flaschen gehen zur Neige"); Ist.Wahr(Math.Abs(ganz - 2 * halb) < 1e-6, "halber Weg, halb so viele"); Ist.Gleich(0.0, Weg(1, false), "wo keine sind, gehen sie ohne");
    }

    /// <summary>14: Trifft es ein Lager, bleibt von den Vorräten nur ein Rest: vom Material ein Fünftel, vom Essen drei Zehntel, von den Flaschen die Hälfte.</summary>
    [Pruefung]
    public static void L14_Ein_zerstoertes_Lager_verliert_fast_alles()
    {
        var (e, berg, _) = ExpeditionTests.Baue(1, 12, 20, gefahr: 0); int z = Math.Min(3, e.Letztes); var l = e.Lager[z]; Setze(l, "Steht", true); Setze(l, "MaterialKg", 100.0); Setze(l, "Rationen", 50.0); Setze(l, "Flaschen", 20.0); berg.Weg = e.Heute.DayNumber - e.Beginn.DayNumber;
        Rufe(e, "Abend", new Dictionary<int, Tagesauftrag>()); Ist.Wahr(!l.Steht && e.Ereignisse.Any(x => x.Kennung == "berg.lager_weg"), "das Lager ist weg"); Ist.Wahr(Math.Abs(l.MaterialKg - 20) < 1e-9, $"Material {l.MaterialKg}"); Ist.Wahr(Math.Abs(l.Rationen - 15) < 1e-9, $"Essen {l.Rationen}"); Ist.Wahr(Math.Abs(l.Flaschen - 10) < 1e-9, $"Flaschen {l.Flaschen}");
    }

    /// <summary>15: Stirbt der Leiter und gibt es keinen Stellvertreter, führt der Kletterer, der es am besten kann. Ein Hochträger führt erst, wenn kein Kletterer mehr da ist.</summary>
    [Pruefung]
    public static void L15_Nach_dem_Leiter_fuehrt_ein_Kletterer()
    {
        for (int nr = 1; nr <= 4; nr++)
        {
            var e = ExpeditionTests.Neu(nr, 8, 12, gefahr: 0); foreach (var x in e.Leute) x.M.Wer[Faehigkeit.Fuehrung] = (byte)(x.Hochtraeger ? 10 : 2 + x.Nummer % 3); void Stirb(Expeditionsteilnehmer x) { Setze(x.M.Koerper, "Ursache", Todesursache.Steinschlag); Ist.Wahr(!x.M.Lebt, "er ist tot"); }
            Stirb(e.Von(e.Leiter)); if (e.Rolle(Teamrolle.Stellvertreter) is int s && s != e.Leiter && e.Von(s).M.Lebt) Stirb(e.Von(s)); Rufe(e, "NeuerLeiter"); var neu = e.Von(e.Leiter); Ist.Wahr(neu.Da && !neu.Hochtraeger, "ein Kletterer führt, auch wenn ein Hochträger es besser könnte"); Ist.Gleich(e.Da.Where(x => !x.Hochtraeger).Max(x => x.M.Koerper.Koennen(Faehigkeit.Fuehrung)), neu.M.Koerper.Koennen(Faehigkeit.Fuehrung), "und zwar der beste");
            foreach (var x in e.Da.Where(x => !x.Hochtraeger).ToArray()) Stirb(x); Rufe(e, "NeuerLeiter"); Ist.Wahr(e.Von(e.Leiter) is { Da: true, Hochtraeger: true }, "ist kein Kletterer mehr da, führt ein Hochträger");
        }
    }

    /// <summary>49: Gehen sie morgens doch nicht zum Gipfel, liegen alle Flaschen wieder im Lager.</summary>
    [Pruefung]
    public static void L49_Abgesagter_Gipfelgang_kostet_keine_Flaschen()
    {
        int n = 0; for (int nr = 1; nr <= 6; nr++)
        {
            var e = ExpeditionTests.Neu(nr, 12, 20, gefahr: 0); foreach (var l in e.Lager) Setze(l, "Steht", true); Setze(e.Lager[e.Letztes], "Flaschen", 30.0); Setze(e.Lager[e.Letztes], "Rationen", 40.0); var t = e.Leute.Where(x => !x.Hochtraeger).Take(4).ToList(); foreach (var x in t) { Setze(x, "Wo", e.Letztes); Setze(x.M.Koerper, "Energie", 12.0); }          // zu müde, sie bleiben im Lager
            Setze(e, "Angriff", new Gipfelangriff { Leute = t.Select(x => x.Nummer).ToArray(), Helfer = Array.Empty<int>(), Weg = Array.Empty<int>() }); Rufe(e, "Gipfelgang", t); if (e.Ereignisse.Any(x => x.Kennung == "berg.gipfel") || t.Any(x => x.M.Koerper.Energie < 11.9)) continue; n++;
            Ist.Wahr(Math.Abs(e.Lager[e.Letztes].Flaschen - 30) < 1e-9, $"alle 30 Flaschen sind noch da, nicht {e.Lager[e.Letztes].Flaschen:0.0}"); Ist.Wahr(t.All(x => x.M.Koerper.Sauerstoff.Summe < 1e-9 && !x.M.Koerper.Flasche), "und keiner hat sie noch auf");
        }
        Ist.Wahr(n >= 3, $"abgesagt wird, {n} mal");
    }

    /// <summary>47: Was auf dem Anmarsch verloren geht, fehlt im Basislager.</summary>
    [Pruefung("test")]
    public static void L47_Verlorene_Lasten_fehlen()
    {
        (double Kg, double Rationen) Lager(double verloren)
        {
            const string guggi = "ROUTE_JUNGFRAU_GUGGI_ROUTE"; using var k = KletterHilfe.Neu(3); Ist.Wahr(k.Betrete(Ort.Eiger).Ok, "Gegend"); k.BaueWelt(1966, 3); var tag = new DateOnly(1966, 7, 1); var nr = k.Zufallsteam(guggi, 6, 1966, Vorlagenstufe.SehrGut).Select(x => x.Nummer).ToArray();
            var l = nr.Select(n => { var m = k.Mitglied(n, Ausstattung.Neueste(k.Welt!.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack"), 6); m.Ziel = Zielgewicht.Gross; return m; }).ToArray();
            var v = k.PlaneExpedition(l[0].Nummer, l, new HashSet<int>(), Linie.Aus(k.Gelaende!.Route(guggi)!), tag) ?? throw new PruefungFehlt("kein Plan"); var a = k.BeginneAnmarsch(new Marschweg("Guggi", "Dorf", 1000, 2300, 2), l, l[0].Nummer, tag, 10, 100);
            Setze(a, "Angekommen", true); Setze(a, "Verloren", verloren); var x = k.BeginneNachAnmarsch(v, Array.Empty<Mitglied>(), 40, 2); return (x.Lager[0].MaterialKg, x.Lager[0].Rationen);
        }
        var ganz = Lager(0); double rk = KletterHilfe.Kern.Lagerregeln.RationKg, kg = ganz.Kg + ganz.Rationen * rk; var teil = Lager(kg / 4); Ist.Wahr(kg > 0, "es liegt etwas da"); Ist.Wahr(Math.Abs(teil.Kg + teil.Rationen * rk - .75 * kg) < 1e-6, $"ein Viertel fehlt: {teil.Kg + teil.Rationen * rk:0} von {kg:0} kg"); Ist.Wahr(Lager(9 * kg) == (0, 0), "mehr als alles kann nicht fehlen");
    }

    // ---- Lager ---------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>19: Je 50 cm Schnee auf einem verlassenen Zelt drücken es um eine Stufe ein. Flachgelegt nicht.</summary>
    [Pruefung]
    public static void L19_Schneelast_drueckt_Zelte_ein()
    {
        var w = new WeltAmBerg(JahrTests.Daten, Probenhilfe.Gelaende(Ort.Eiger), 1966, 5); var r = KletterHilfe.Kern.Lagerregeln; var g = w.Gelaende; var tag = new DateOnly(1966, 1, 5); var b = new Lagerbuch(w, r, .04); int stufen = 0;
        foreach (int f in Enumerable.Range(0, g.N).Where(f => g.Lager[f] >= 2 && g.Z[f] > 3000 && b.Schutz(f) == Windschutz.Geschuetzt).Take(6).ToArray())
        {
            var steht = b.Baue(f, 1, tag, 12); var flach = b.Baue(f, 1, tag, 12); Setze(flach, "Flachgelegt", true); double je = (double)Hole(r, "SchneeStufe")!;
            for (int d = 1; d <= 90; d++)
            {
                double vor = steht.SchneeCm; var alt = steht.Zelte.Select(z => (int)z).ToArray(); b.HoleNach(steht, tag.AddDays(d)); int last = (int)Math.Floor(steht.SchneeCm / je) - (int)Math.Floor(vor / je); if (last <= 0 || alt.All(z => z == 2)) continue;
                stufen++; Ist.Wahr(steht.Zelte.Select((z, i) => (int)z >= Math.Min(2, alt[i] + last)).All(x => x), $"von {vor:0} auf {steht.SchneeCm:0} cm: jedes Zelt ist mindestens {last} Stufen schlechter");
            }
            b.HoleNach(flach, tag.AddDays(90)); Ist.Wahr(flach.Zelte.Count(z => z == Geraetezustand.Gut) >= steht.Zelte.Count(z => z == Geraetezustand.Gut), "flachgelegt hält es mindestens so gut");
        }
        Console.WriteLine($"       {stufen} mal brach die Last ein Lager ein"); Ist.Wahr(stufen > 0, "im Winter kommt genug Schnee");
    }

    // ---- Notfall und andere Teams --------------------------------------------------------------------------------------------------------------------------

    /// <summary>31: Auch den Rettern kann etwas passieren. Dann bringen sie zuerst ihren eigenen Mann hinunter und kommen Tage später.</summary>
    [Pruefung("test")]
    public static void L31_Auch_Rettern_passiert_etwas()
    {
        int n = 0; for (int s = 1; s <= 24 && n < 3; s++)
        {
            using var l = NotfalltourTests.Eiger(s, 2, auf: s % 2 == 0 ? NotfalltourTests.Nordwand : TeamHilfe.Mittellegi, stelle: .2 + .05 * (s % 6)); var g = l.Gruppe; if (l.Tour.Fertig || g.Abwaerts) continue; Setze(g, "Jetzt", g.Jetzt.Date.AddHours(9)); NotfalltourTests.Bricht(l, 1); Rufe(l.Tour, "BeginneNot", g, g.Leute[1], Notart.Liegt); var not = g.Not!;
            void Bereit() { Setze(not, "Trupp", new[] { 100, 100 }); Setze(not, "AmFussAb", (DateTime?)g.Jetzt.AddHours(-30)); Setze(not, "TruppWieder", DateTime.MinValue); Setze(not, "TruppOben", null); Setze(not, "TruppWartet", false); } long Saat(bool klein) => Enumerable.Range(1, 4000000).Select(x => (long)x).First(x => new Zufall(x).Random() is var z && (klein ? z < 1e-5 : z > .9999));   // das Unglück ist hier seltener als 1 in 10 000 (STABIL)
            Bereit(); l.Kern.Wuerfel.Seed(Saat(false)); Rufe(l.Tour, "TruppKommt", g, not); if (not.TruppOben is null) { Console.WriteLine($"       {s}: {string.Join(" ", l.Tour.Notmeldungen.Select(e => e.Schluessel))} Retter {not.Retter}"); continue; } Ist.Gleich(0, not.RetterVerletzt, "mit Glück passiert nichts"); n++;
            Bereit(); l.Kern.Wuerfel.Seed(Saat(true)); Rufe(l.Tour, "TruppKommt", g, not); Ist.Gleich(1, not.RetterVerletzt, "mit Pech verunglückt einer"); Ist.Wahr(not.TruppOben is null && (DateTime)Hole(not, "TruppWieder")! >= g.Jetzt.AddDays(1), "und heute kommt niemand mehr"); Ist.Gleich(1, l.Hat("notfall.trupp_verunglueckt"), "das wird gemeldet");
        }
        Ist.Wahr(n > 0, "der Trupp steigt auf");
    }

    /// <summary>34: Weitererzählt wird alles eine Stufe ungenauer, und wer schon mehr weiß, verliert dabei nichts.</summary>
    [Pruefung("test")]
    public static void L34_Weitererzaehltes_ist_ungenauer()
    {
        using var k = TeamHilfe.Kern(); var x = k.BeginneMitAnderen(new DateOnly(1966, 7, 1), false); var l = TeamHilfe.Leute(k, 3, 6, TeamHilfe.Neutral).Select(nr => k.Mitglied(nr, Ausstattung.Neueste(k.Welt!.Jahr, Teil.Seil), 6).Karte!).ToArray(); var (von, an, weiter) = (l[0], l[1], l[2]); int n = 0;
        var felder = Enumerable.Range(0, k.Gelaende!.N).Where(f => l.All(q => q.Schwierigkeit(f) == 0 && q.Gefahr(f) == 0)).Take(40).ToArray(); Ist.Wahr(felder.Length == 40, "hier weiß noch keiner etwas"); von.Lerne(felder, 3); var vorher = felder.Select(f => (S: (int)von.Schwierigkeit(f), G: (int)von.Gefahr(f))).ToArray();
        Ist.Wahr((bool)Rufe(x, "Erzaehle", von, an, felder, Erzaehlt.Alles)!, "das ist neu"); for (int i = 0; i < felder.Length; i++) { Ist.Gleich(Math.Max(0, vorher[i].S - 1), (int)an.Schwierigkeit(felder[i]), "eine Stufe ungenauer"); Ist.Gleich(Math.Max(0, vorher[i].G - 1), (int)an.Gefahr(felder[i]), "auch die Gefahr"); n += vorher[i].S; }
        Ist.Wahr(n > 40, "er wusste etwas"); Rufe(x, "Erzaehle", an, weiter, felder, Erzaehlt.Alles); for (int i = 0; i < felder.Length; i++) Ist.Gleich(Math.Max(0, vorher[i].S - 2), (int)weiter.Schwierigkeit(felder[i]), "über zwei Ecken zwei Stufen"); Ist.Wahr(!(bool)Rufe(x, "Erzaehle", an, von, felder, Erzaehlt.Alles)! && (int)von.Schwierigkeit(felder[0]) == vorher[0].S, "zurückerzählt lernt er nichts");
    }

    /// <summary>Einer liegt mit gebrochenem Bein in der Westflanke, ein anderes Team steht nicht weit weg.</summary>
    private static bool Not(Spielkern k, int i, out Gemeinschaft x, out Team a, out Berggruppe g, string? spieler = null)
    {
        k.Wuerfel.Seed($"not|{i}"); k.BaueWelt(1966, 9 + i); var tag = TeamHilfe.GuterTag(k, new DateOnly(1966, 7, 1).AddDays(i * 2)); var nr = TeamHilfe.Leute(k, 2, 7, TeamHilfe.Neutral); if (spieler is not null) TeamHilfe.Spieler(k, TeamHilfe.Westflanke, tag, 4.4, 7, Spielweise.BeiGefahr, spieler);
        x = k.BeginneMitAnderen(tag, false); a = k.LegeTeamAn(nr, TeamHilfe.Westflanke, tag, beginn: TeamHilfe.Um(tag, 4)); if (spieler is null) k.LegeTeamAn(TeamHilfe.Leute(k, 4, 7, ""), TeamHilfe.Westflanke, tag, beginn: TeamHilfe.Um(tag, 4.4)); TeamHilfe.Bis(k, TeamHilfe.Um(tag, 9)); g = a.Tour!.Gruppen[0]; if (g.Stand != Gruppenstand.Unterwegs || g.Not is not null || a.Tour.Frage is not null || x.Frage is not null) return false;
        k.Koerperregeln.Verletze(g.Leute[0].Koerper, Zustandsart.Beinbruch, Stufe.Schwer); Rufe(a.Tour, "BeginneNot", g, g.Leute[0], Notart.Liegt); return true;
    }

    /// <summary>38: Wer zu einem Verletzten hinaufsteigt, kommt mit weniger Kraft an, genau um das, was der Weg kostet.</summary>
    [Pruefung("test")]
    public static void L38_Der_Weg_zum_Verletzten_kostet_Kraft()
    {
        using var k = TeamHilfe.Kern(); int n = 0; for (int i = 0; i < 16 && n < 3; i++)
        {
            if (Not(k, i, out var x, out var a, out var g)) { var rufe = (HashSet<(int, int)>)Hole(x, "_gerufen")!; rufe.Clear(); var h = ((IEnumerable<Gemeinschaft.Helfer>)Rufe(x, "WerKoennteHelfen", a, g, false)!).FirstOrDefault(q => q.Woher != Gemeinschaft.Woher.Dabei); rufe.Clear(); if (h is not null) { var vor = h.Leute.ToDictionary(m => m.Nummer, m => m.Koerper.Energie); Ist.Wahr(h.Kraft > 0, "der Weg kostet etwas"); Rufe(x, "PruefeNot", a, g); if (x.Geholfen > 0) { n++; foreach (var m in x.Zusammen.Where(v => v.Hilft).SelectMany(v => (List<Mitglied>)Hole(v, "Gaeste")!)) Ist.Wahr(Math.Abs(Math.Max(1, vor[m.Nummer] - h.Kraft) - m.Koerper.Energie) < 1e-9, $"Nr. {m.Nummer}: {vor[m.Nummer]:0.0} vorher, {m.Koerper.Energie:0.0} danach, der Weg kostet {h.Kraft:0.0}"); } } }
            k.BeendeMitAnderen();
        }
        Console.WriteLine($"       {n} mal unterwegs zum Verletzten"); Ist.Wahr(n > 0, "sie gehen hin");
    }

    // ---- Szenen --------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>39: An gleich schweren Stellen geht es ohne Frage weiter. Nach dem ersten und danach nach jedem dritten Fehlversuch wird aber wieder gefragt.</summary>
    [Pruefung("test")]
    public static void L39_Nach_Fehlversuchen_wird_wieder_gefragt()
    {
        int n = 0; for (int i = 0; i < 4 && n < 5; i++)
        {
            using var k = Szenentouren.Kern(Szenentouren.Alle[0], 300 + i, Spielweise.Selbst); var f = k.Szenen!; int szenen = 0;
            while (n < 5 && f.Weiter() is { } s && ++szenen < 60)
            {
                if (s.Wahlen.Count == 0) continue; if (k.Bergtour!.Frage is { Lage: Lagenart.NeueStelle } q && q.Gruppe.Seile.Count > 0 && !q.Gruppe.Abwaerts && q.Gruppe.Naechste.Klettern && q.Moeglich.Any(m => m.Art == Was.Weiter))
                {
                    var war = Hole(f, "_wahl"); var seil = q.Gruppe.Seile[0]; int alt = seil.Fehlversuche; Setze(f, "_wahl", ((Was, double, int, bool)?)(Was.Weiter, 999.0, 99, false)); foreach (var andere in q.Gruppe.Seile) Setze(andere, "Fehlversuche", 0);
                    bool Fragt(int fehl) { Setze(seil, "Fehlversuche", fehl); return Rufe(f, "Nebensache", q) is null; } var m = q.Moeglich[q.Rat.Nr]; bool leicht = !Fragt(1);          // was leicht ist und alle wollen, wird nie gefragt
                    if (!leicht && !Fragt(0)) { n++; Ist.Folge(new[] { false, true, false, true, false, false, true }, new[] { 0, 1, 2, 3, 4, 5, 6 }.Select(Fragt).ToArray(), "gefragt wird nach dem 1., 3. und 6. Fehlversuch"); } Setze(seil, "Fehlversuche", alt); Setze(f, "_wahl", war);
                }
                f.Waehle(Szenentouren.Rat(s));
            }
        }
        Console.WriteLine($"       an {n} Stellen nachgesehen"); Ist.Wahr(n > 0, "irgendwo wird nach dem ersten Fehlversuch wieder gefragt");
    }

    /// <summary>42: Wer nicht zurückkommt, steht mit Namen und Ursache im Bericht, und der Ausgang sagt es auch.</summary>
    [Pruefung("test")]
    public static void L42_Der_Bericht_nennt_die_Toten()
    {
        using var k = Szenentouren.Kern(Szenentouren.Alle[2], 4, Spielweise.Selbst, 3); var f = k.Szenen!; Szenentouren.Lauf(k); var v = k.Bergtour!.Verlauf; int tote = v.Tote.Count(); Berichtszeile[] Tot() => f.Bericht().Where(z => z.Art == "tot").ToArray(); Ist.Gleich(tote > 0 ? 1 : 0, Tot().Length, "vorher");
        var zwei = v.Teilnehmer.Select(t => t.Kletterer).Where(n => n != f.Erzaehler.Spieler && !v.Tote.Contains(n)).ToArray(); var (tag, uhr) = (v.Stuecke[^1].Tag, v.Stuecke[^1].Uhr); foreach (int n in zwei) v.Vorfaelle.Add(new Tourvorfall(n, Vorfallart.Tot, v.Ausgangspunkt, tag, uhr, Todesursache.Steinschlag));
        var z = Tot(); Ist.Gleich(1, z.Length, "alle Toten in einer Zeile (FIX-14, Fund 47)"); Ist.Gleich(tote + zwei.Length, k.Texte.Hole(z[0].Wert).Split("; ").Length, "jeder Tote steht da"); foreach (int n in zwei) Ist.Wahr(z.Any(q => k.Texte.Hole(q.Wert).Contains(f.Erzaehler.Name(n), StringComparison.Ordinal) && k.Texte.Hole(q.Wert).Contains(k.Texte.Hole(Koerpertexte.Schluessel(Todesursache.Steinschlag)), StringComparison.Ordinal)), "mit Namen und Ursache"); Ist.Wahr(f.Bericht().First(q => q.Art == "ausgang").Wert.Schluessel.EndsWith("_ohne", StringComparison.Ordinal), "der Ausgang sagt, dass nicht alle zurück sind");
    }

    /// <summary>43: Was im Lager jeden Tag gleich ist, steht nicht jeden Tag da, erst nach drei Tagen wieder.</summary>
    [Pruefung("test")]
    public static void L43_Im_Lager_steht_nicht_jeden_Tag_dasselbe()
    {
        using var k = (Spielkern)typeof(Fix6Tests).GetMethod("Jungfrau", Alles)!.Invoke(null, new object?[] { 3L, 6, null, 1, 1966, 40 })!; var x = k.Expedition!; int ich = x.Leute.First(l => l.M.Spieler).Nummer; var z = k.BeginneLagerszenen(ich); const string was = "berg.ruhetag"; var r = (Szenenregeln)Hole(z, "_r")!; Ist.Wahr(!r.IstSzene(was), "nichts Wichtiges"); x.Ereignisse.Clear(); var da = new List<int>();
        for (int tag = 0; tag < 9; tag++) { x.Ereignisse.Add(Bergereignis.Neu(was, x.Heute.AddDays(tag), 9, x.Lager[0].Feld, null, null, new[] { ich })); if (z.Tag()?.Saetze.Any(s => s.Kennung == was) == true) da.Add(tag); }
        Console.WriteLine("       erzählt an Tag " + string.Join(", ", da)); Ist.Wahr(da.Count >= 2, "nach einer Weile wieder"); Ist.Wahr(da.Zip(da.Skip(1)).All(p => p.Second - p.First >= 3), "dazwischen mindestens drei Tage");
    }

    // ---- Vermutungen und Bhutan ----------------------------------------------------------------------------------------------------------------------------

    /// <summary>Vermutung 1: Heim geht es erst, wenn alle unten sind.</summary>
    [Pruefung("test")]
    public static void V1_Heim_erst_wenn_alle_unten_sind()
    {
        var weg = new Marschweg("Guggi", "Dorf", 1000, 2300, 2); int n = 0; for (long s = 1; s <= 8 && n < 2; s++)
        {
            using var k = (Spielkern)typeof(Fix6Tests).GetMethod("Jungfrau", Alles)!.Invoke(null, new object?[] { s, 10, null, -1, 1966, 40 })!; var x = k.Expedition!; Ist.Wirft<InvalidOperationException>(() => k.BeginneRueckmarsch(weg), "solange sie läuft, geht keiner heim");
            for (int i = 0; i < 20 && x.Stand == Expeditionsstand.Laeuft && x.Da.Count(l => l.Wo > 0) < 2; i++) k.RechneTag(); if (x.Stand != Expeditionsstand.Laeuft || x.Da.All(l => l.Wo == 0)) continue; n++; x.BrichAb(); var oben = x.Da.Where(l => l.Wo > 0).Select(l => l.Nummer).ToArray(); string vorher = JsonSerializer.Serialize(k.Speicherstand());
            Ist.Wahr(oben.Length > 0, "nach dem Abbrechen sind noch welche oben"); Ist.Wirft<InvalidOperationException>(() => k.BeginneRueckmarsch(weg), "noch sind nicht alle unten"); Ist.Gleich(vorher, JsonSerializer.Serialize(k.Speicherstand()), "und es ändert sich nichts"); for (int i = 0; i < 60 && x.Stand == Expeditionsstand.Laeuft; i++) k.RechneTag(); if (x.Leute.Any(l => l.Da)) Ist.Wahr(k.BeginneRueckmarsch(weg).Leute.Count > 0, "danach schon");
        }
        Ist.Wahr(n > 0, "kommt vor");
    }

    /// <summary>Vermutung 4: Steht eine Frage offen und der Spieler überspringt ab da, wägt sein Kletterer ab wie jeder andere Leiter. Er sagt nicht immer Ja.</summary>
    [Pruefung("test")]
    public static void V4_Beim_Ueberspringen_entscheidet_der_Kletterer()
    {
        using var k = TeamHilfe.Kern(); int ja = 0, nein = 0; for (int i = 0; i < 16; i++)
        {
            foreach (string wer in new[] { "", "SELFISH" })          // Egoisten helfen Fremden kaum
            {
                if (Not(k, i, out var x, out var a, out var g, wer) && k.Bergtour is { } t)
                {
                    var ich = t.Gruppen[0]; if (ich.Stand == Gruppenstand.Unterwegs && t.Frage is null && t.Notfrage is null) { Rufe(x, "PruefeNot", a, g); if (x.Frage is { Art: Teamfragenart.Helfen } f) { var leute = ich.Lebende.ToArray(); bool wie = Rufe(a.Tour!, "RuftAndere", g, leute, f.Da, false) is not null; ((List<(DateTime, int[], double)>)Hole(g.Not!, "Kommen")!).Clear(); int vor = x.Geholfen; k.BeginneSzenen(); k.Szenen!.Spielweise = Spielweise.Ueberspringen; while (k.Szenen.Weiter() is not null) { } Ist.Gleich(wie, x.Geholfen > vor, "er entscheidet wie jeder andere"); Ist.Wahr(x.Frage is null, "die Frage ist weg"); if (wie) ja++; else nein++; } }
                }
                k.BeendeTour(); k.BeendeMitAnderen();
            }
        }
        Console.WriteLine($"       {ja} mal ja, {nein} mal nein"); Ist.Wahr(ja > 0 && nein > 0, "mal so, mal so");
    }

    /// <summary>Weigert sich einer, und es gibt hier gerade kein Zurück, bleiben sie zusammen und nehmen das Ungefährlichste. Vorher stürzte das Spiel dabei ab.</summary>
    [Pruefung]
    public static void Einer_weigert_sich_und_es_gibt_kein_Zurueck()
    {
        var e = MountainMaster.Tests.Entscheiden.EntscheidenProbe.Regeln.Value; var leute = Enumerable.Range(1, 3).Select(i => new Person { Nummer = i }).ToArray(); var wahl = new[] { new Moeglichkeit(Was.Weiter) { Stunden = 1, Chance = .001 }, new Moeglichkeit(Was.Schnell) { Stunden = 1, Chance = .2 } }; IReadOnlyList<IReadOnlyList<Moeglichkeit>> ms = leute.Select(_ => (IReadOnlyList<Moeglichkeit>)wahl).ToArray();
        var b = e.Einigen(leute, ms, new[] { 20.0, 99, 99 }, Lagenart.Gescheitert, leute[1]); foreach (int plan in new[] { 0, 1 }) { var c = b with { Plan = plan, Haltungen = new[] { Haltung.WeigertSich, Haltung.Dafuer, Haltung.Dafuer } }; var (art, nr, _, _, _) = e.Aufloesen(leute, c, ms, (wer, weiter) => new Entscheidung.Gruppenteil(wer.Select(i => leute[i]).ToArray(), AlleinGefahr: 100, Grenze: 0)); Ist.Gleich(Entscheidung.Trennung.ZusammenDasUngefaehrlichste, art, "zusammen"); Ist.Gleich(0, nr, "das Ungefährlichste"); }
    }

    /// <summary>Auch in Bhutan gibt es Hochträger. ANNAHME (Frage): Sie kommen aus Nepal.</summary>
    [Pruefung]
    public static void Hochtraeger_in_Bhutan()
    {
        const string berg = "OBJ_HIMALAYA_BHUTAN_HIMALAYA_JOMOLHARI"; using var k = KletterHilfe.Neu(5); Ist.Wahr(k.Betrete(Ort.Eiger).Ok, "Gegend"); k.BaueWelt(1985, 5); Ist.Gleich("Bhutan", k.Hochtraegerregeln.LandAm(berg), "das Land des Bergs"); var l = k.HeureHochtraeger(berg, Spielkern.Hochtraegerwunsch(20)); Ist.Gleich(20, l.Count, "alle kommen"); Ist.Wahr(l.All(h => h.Land == "NEPALESE" && h.Hochtraeger is not null && h.Name.Length > 0), "aus Nepal, mit Namen");
        // Kein Berg der Liste bricht mehr ab. Nur am Roraima (Guyana, Venezuela, Brasilien) kommt niemand, dort weiß das Spiel nicht, woher
        var ohne = new SortedSet<string>(StringComparer.Ordinal);         foreach (var m in JahrTests.Daten["massivliste"].EnumerateArray()) if (m.TryGetProperty("ziele", out var ziele)) foreach (var z in ziele.EnumerateArray()) if (z.TryGetProperty("id", out var id) && id.GetString() is { } nr && k.Welt!.Jahr.Hochtraeger(nr) is not null) { var h = k.HeureHochtraeger(nr, new[] { 1, 0, 0, 0 }); if (h.Count == 0) ohne.Add(k.Hochtraegerregeln.LandAm(nr)); foreach (var z1 in h) Rufe(k.Kartei, "Entferne", z1); }
        Ist.Gleich("Guyana", string.Join(", ", ohne), "nur dort gibt es keine");
    }
}
