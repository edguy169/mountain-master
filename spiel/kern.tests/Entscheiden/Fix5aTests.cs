using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.AndereTeams;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.AndereTeams;
using MountainMaster.Tests.Bewegung;
using MountainMaster.Tests.Notfall;
using MountainMaster.Tests.Welt;

namespace MountainMaster.Tests.Entscheiden;

/// <summary>FIX-5a: Funde aus RED-K Runde 2 am Berg. Jede Prüfung war am Stand davor rot. Sie benutzt nur, was es damals schon gab, oder sucht es über den Namen, damit sich das nachweisen lässt.</summary>
public static class Fix5aTests
{
    private const BindingFlags Alles = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
    private static void Setze(object o, string name, object? wert) { var t = o.GetType(); if (t.GetProperty(name, Alles) is { } p) p.SetValue(o, wert); else t.GetField(name, Alles)!.SetValue(o, wert); }
    private static object? Hole(object o, string name) => o.GetType().GetProperty(name, Alles) is { } p ? p.GetValue(o) : (o.GetType().GetField(name, Alles) ?? throw new PruefungFehlt(name + " gibt es nicht")).GetValue(o);
    private static object? Rufe(object o, string name, params object?[] a) => (o.GetType().GetMethod(name, Alles) ?? throw new PruefungFehlt(name + " gibt es nicht")).Invoke(o, a);
    private static bool Hinauf(Was w) => w is not (Was.Warten or Was.Biwak or Was.Pause or Was.Umkehren);
    private static void Panik(Berggruppe g, Mitglied m, double stunden, Stufe wie = Stufe.Schwer) { Setze(m.Gemuet, nameof(Gemuet.Panik), wie); Setze(m.Gemuet, nameof(Gemuet.PanikBis), (DateTime?)g.Jetzt.AddHours(stunden)); Neu(g, Lagenart.Koerper); }
    private static void Neu(Berggruppe g, Lagenart lage) { Setze(g, "NeuEntscheiden", true); Setze(g, "Anlass", lage); }
    private static void Tausche(NotfalltourTests.Lage l, int wer, Wesen wesen, bool spieler = false, Naehe naehe = Naehe.Team) { var a = l.Gruppe.Leute[wer]; l.Gruppe.Leute[wer] = new Mitglied(a.Geher, wesen) { Karte = a.Karte, Blick = a.Blick, Rationen = 6, Ziel = a.Ziel, Spieler = spieler, Steht = _ => naehe }; l.Gruppe.Seile.Clear(); }

    // ---- Schwere B ----------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>B1: Ein Umweg wird so lang geschätzt wie jeder andere Weg, mit den Nächten und dem Rückweg.</summary>
    [Pruefung("test")]
    public static void B1_Der_Umweg_wird_ehrlich_geschaetzt()
    {
        int n = 0, kurz = 0, danach = 0, mehr = 0;
        for (int s = 1; s <= 40 && n < 70; s++)
        {
            using var l = NotfalltourTests.Eiger(s, 2, auf: NotfalltourTests.Nordwand, stelle: .02, koennen: 7, weise: Spielweise.Selbst, schoen: false); double? gesagt = null;
            for (int i = 0; i < 400 && n < 70; i++)
            {
                if (l.Tour.Frage is not { } f) { if (!l.Tour.Schritt() && l.Tour.Frage is null && l.Tour.Notfrage is null) break; if (l.Tour.Notfrage is { } not) l.Tour.AntworteNotfall(not.Rat); continue; }
                var weiter = f.Moeglich.FirstOrDefault(m => m.Art is Was.Weiter or Was.Haken); if (gesagt is { } h && weiter is not null) { danach++; if (weiter.Stunden > 1.5 * h + 2) mehr++; } gesagt = null;
                int um = f.Gruppe.Abwaerts ? -1 : f.Moeglich.ToList().FindIndex(m => m.Art == Was.Umweg); if (um >= 0 && weiter is not null) { n++; if (f.Moeglich[um].Stunden < weiter.Stunden / 2) kurz++; gesagt = f.Moeglich[um].Stunden; l.Tour.Antworte(um); } else l.Tour.Antworte(f.Rat.Nr);
            }
        }
        Console.WriteLine($"       {n} Umwege, {kurz} mit weniger als der halben Zeit, danach {mehr} von {danach} Mal viel mehr als gesagt"); Ist.Wahr(n >= 8, "es gibt Umwege"); Ist.Wahr(kurz * 5 <= n, "der Umweg sieht nicht viel kürzer aus"); Ist.Wahr(mehr * 4 <= danach, "danach steht ungefähr dasselbe da");
    }

    /// <summary>B2: In Panik gibt es auch für den Spieler kein Weiter nach oben. Allein kommt er nicht einmal hinunter, bevor sie vorbei ist.</summary>
    [Pruefung("test")]
    public static void B2_In_Panik_geht_es_nicht_hinauf()
    {
        int gefragt = 0; for (int s = 1; s <= 10; s++)
        {
            int leute = 1 + s % 2; using var l = NotfalltourTests.Eiger(50 + s, leute, weise: Spielweise.Selbst); if (l.Gruppe.Abwaerts || l.Tour.Fertig) continue; var g = l.Gruppe; if (l.Tour.Frage is { } alt) l.Tour.Antworte(alt.Rat.Nr); if (g.Abwaerts) continue; Panik(g, g.Leute[0], 3); var bis = g.Leute[0].Gemuet.PanikBis!.Value; int stelle = g.Stelle;
            for (int i = 0; i < 40 && g.Jetzt < bis && !g.Abwaerts && l.Tour.Notfrage is null; i++)
            {
                if (l.Tour.Frage is { } f) { if (f.Wer.Gemuet.InPanik(g.Jetzt) != Stufe.Keine) { gefragt++; Ist.Wahr(leute > 1, "allein fragt ihn niemand, er hält sich fest"); Ist.Wahr(f.Moeglich.All(m => !Hinauf(m.Art)), "kein Weg nach oben: " + string.Join(", ", f.Moeglich.Select(m => m.Art))); Ist.Wahr(f.Moeglich.Any(m => m.Art is Was.Warten or Was.Biwak or Was.Pause), "festhalten geht immer"); } int bleibt = f.Moeglich.ToList().FindIndex(m => m.Art == Was.Pause); l.Tour.Antworte(bleibt >= 0 ? bleibt : f.Rat.Nr); } else l.Tour.Schritt();
                Ist.Wahr(g.Stelle <= stelle || g.Jetzt >= bis || g.Abwaerts, "er steigt in Panik nicht höher"); if (leute == 1) Ist.Wahr(!g.Abwaerts || g.Jetzt >= bis, "allein nicht hinunter");
            }
        }
        Ist.Wahr(gefragt >= 3, "gefragt " + gefragt);
    }

    /// <summary>B3: Wer sich einmal hochzieht, für den ist frei vorbei. Haken sind danach kein Stilbruch mehr, und gemeldet wird es nur einmal.</summary>
    [Pruefung("test")]
    public static void B3_Nach_dem_Hochziehen_ist_frei_vorbei()
    {
        int gezogen = 0, danach = 0;
        for (int nr = 1; nr <= 6; nr++)
        {
            var (tour, gr) = Nose(nr, true, 7); int umgestellt = 0;
            tour.Nachgesehen = b => { if (umgestellt > 0) { danach++; Ist.Wahr(b.Moeglich[0].All(m => !m.Stilbruch), "kein Stilbruch mehr"); Ist.Wahr(gr.Leute.All(l => !l.Geher.NurFrei), "wieder an die Haken"); } }; tour.Beginne(gr); int n = 0;
            while (tour.Schritt() && ++n < 3000) umgestellt = Math.Max(tour.Ereignisse.Count(e => e.Kennung == "berg.umgestellt_auf_haken"), tour.Ereignisse.Any(e => e.Kennung == "berg.pendel_klappt") ? 1 : 0); Ist.Wahr(umgestellt <= 1, umgestellt + " Mal umgestellt"); gezogen += umgestellt;      // ein Pendel zählt genauso (P346)
            if (umgestellt > 0) Ist.Wahr(tour.Gruppen.All(x => !x.Frei), "der Schalter ist aus"); Ist.Wahr(tour.Verlauf.FreiGeplant, "geplant war es frei");
        }
        Console.WriteLine($"       {gezogen} von 6 zogen sich hoch oder pendelten, danach {danach} Mal entschieden"); Ist.Wahr(gezogen >= 3 && danach > 0, "das kommt vor");
    }
    /// <summary>Zwei Leute vor The Nose 1963, noch nicht losgegangen.</summary>
    private static (Bergtour, Berggruppe) Nose(int nr, bool frei, int stufe)
    {
        var fall = Umkehrtouren.Alle[0]; var r = BewegungHilfe.Regeln; var t = fall.Tour; var welt = BewegungHilfe.Welt(t.Gegend, t.Jahr, 7000 + nr); var w = new Zufall("frei|" + nr); var g = welt.Gelaende; var u = Unterwegs.Baue(JahrTests.Daten, welt); var tag = new DateOnly(t.Jahr, 6, 3 + nr); while (!Wetter.GuterTag(welt.Wetter.Tag(welt.Zone, 2300, tag))) tag = tag.AddDays(1);
        var v = new Vorausschau(u, KoerperHilfe.Regeln, new Kern.Lagerregeln(JahrTests.Daten["lager"]), Umkehrtouren.E.Value.R); var tour = new Bergtour(v, Umkehrtouren.E.Value, Umkehrtouren.G.Value, Umkehrtouren.L.Value, new Tourverlauf { Gegend = t.Gegend, Beginn = tag, BeginnUhr = t.Start, Ausgangspunkt = g.Route(t.Auf)!.Felder[0], FreiGeplant = frei }, w) { Rettung = NotfallHilfe.Dienst(g, t.Jahr) };
        var gr = new Berggruppe { Auf = Weg.Auf(g, g.Route(t.Auf)!, r, false, welt.Jahr.Steht), Ab = Weg.Auf(g, g.Route(t.Ab)!, r, true, welt.Jahr.Steht), Beginn = tag.ToDateTime(TimeOnly.MinValue).AddHours(t.Start), Nachziehen = true, Frei = frei }; gr.Leute.AddRange(Umkehrtouren.Leute(fall, welt, stufe, w)); return (tour, gr);
    }

    /// <summary>B4: Der Tag vor der Tour wird nicht abgerechnet.</summary>
    [Pruefung("test")]
    public static void B4_Wer_nachts_losgeht_hat_um_sechs_keinen_Hunger()
    {
        foreach (double start in new[] { 3.0, 7 })
        {
            using var l = NotfalltourTests.Eiger(4, 2, stelle: 0); var g = l.Gruppe; var a = g.Leute; var tag = g.Beginn.Date.AddHours(start); var t = l.Kern.NeueTour(new Tourverlauf { Gegend = Ort.Eiger, Beginn = DateOnly.FromDateTime(tag), BeginnUhr = start, Ausgangspunkt = g.Auf.Stellen[0].FeldVon }); var gr = new Berggruppe { Auf = g.Auf, Ab = g.Ab, Beginn = tag }; gr.Leute.AddRange(a); foreach (var m in a) m.Rationen = 4; t.Beginne(gr);
            int n = 0; while (gr.Jetzt < tag.Date.AddHours(start + 4) && t.Schritt() && ++n < 500) { } Ist.Wahr(gr.Jetzt >= tag.Date.AddHours(6.1), "nach sechs"); Ist.Wahr(gr.Jetzt < tag.Date.AddDays(1).AddHours(6), "am selben Tag"); foreach (var m in a) { Ist.Gleich(4.0, m.Rationen, $"Start {start}: nichts gegessen"); Ist.Gleich(0.0, m.Koerper.Hunger, "kein Hunger"); } Ist.Wahr(t.Ereignisse.All(e => e.Kennung != "berg.halbe_rationen"), "keine halben Rationen");
        }
    }

    /// <summary>B6: Wetteifernde bei einem Rivalen am Berg oder einem Rekord, Stolze und Bescheidene vor anderen, Unsichere nach einer gescheiterten Tour.</summary>
    [Pruefung("test")]
    public static void B6_Rivale_Rekord_Zuschauer_und_Scheitern()
    {
        // Zwei Teams, die beide die Ersten sein wollen. Danach dasselbe ohne die anderen
        (double Grenze, double Ohne)[] Mit(Wesen wesen, bool andere, Zielart will)
        {
            using var k = TeamHilfe.Kern(1966, 9); var tag = TeamHilfe.GuterTag(k, new DateOnly(1966, 7, 1)); k.BeginneMitAnderen(tag, false); var a = k.LegeTeamAn(TeamHilfe.Leute(k, 2, 7), TeamHilfe.Westflanke, tag, will: will); if (andere) k.LegeTeamAn(TeamHilfe.Leute(k, 2, 7), TeamHilfe.Westflanke, tag, will: will, beginn: a.Tour!.Gruppen[0].Beginn);
            var g = a.Tour!.Gruppen[0]; for (int i = 0; i < 2; i++) { var m = g.Leute[i]; g.Leute[i] = new Mitglied(m.Geher, wesen) { Karte = m.Karte, Blick = m.Blick, Rationen = 6, Ziel = Zielgewicht.Gross, Steht = m.Steht }; }
            var r = new List<(double, double)>(); a.Tour.Nachgesehen = b => { if (!b.Gruppe.Abwaerts && b.Gruppe.Geschafft < .5) r.Add((b.Grenzen[0], k.Entscheidung.Grenze(b.Leute[0], new Zielumstand(Zielgewicht.Gross)))); }; for (int i = 0; i < 60 && r.Count < 3; i++) a.Tour.Schritt(); Ist.Wahr(r.Count > 0, "sie beraten"); return r.ToArray();
        }
        var rivale = Mit(Wesen.Wetteifernd, true, Zielart.AlsErster); Ist.Wahr(rivale.Any(x => Math.Abs(x.Grenze / x.Ohne - 1.2) < 1e-6), "wetteifernd 1,2-mal mit einem Rivalen"); Ist.Wahr(Mit(Wesen.Wetteifernd, true, Zielart.Hinauf).Concat(Mit(Wesen.Wetteifernd, false, Zielart.AlsErster)).All(x => Math.Abs(x.Grenze - x.Ohne) < 1e-6), "ohne Rivalen nicht");
        Ist.Wahr(Mit(Wesen.Stolz, true, Zielart.Hinauf).Any(x => Math.Abs(x.Grenze / x.Ohne - 1.1) < 1e-6), "stolz 1,1-mal vor anderen"); Ist.Wahr(Mit(Wesen.Bescheiden, true, Zielart.Hinauf).Any(x => Math.Abs(x.Grenze / x.Ohne - .9) < 1e-6), "bescheiden 0,9-mal"); Ist.Wahr(Mit(Wesen.Stolz, false, Zielart.Hinauf).All(x => Math.Abs(x.Grenze - x.Ohne) < 1e-6), "allein am Berg nicht");
        // Kommt er von einer gescheiterten Tour, gilt das auf der nächsten, und es steht im Spielstand
        using var l = NotfalltourTests.Eiger(8, 1); Tausche(l, 0, Wesen.Unsicher); var ich = l.Gruppe.Leute[0]; Rufe(l.Tour, "KehreUm", l.Gruppe, ""); NotfalltourTests.Laufe(l); Ist.Wahr(ich.Lebt && !l.Gruppe.WarOben, "heil zurück, nicht oben"); Mitglied Naechstes(Spielkern k) { var m = k.Mitglied(ich.Nummer, ich.Geher.Ausstattung, 5); return m; }
        Ist.Wahr(Naechstes(l.Kern).NachScheitern, "gemerkt"); using (var b = KletterHilfe.Neu(1)) { b.Uebernehme(JsonSerializer.Deserialize<Spielstand>(JsonSerializer.Serialize(l.Kern.Speicherstand()))!); Ist.Wahr(Naechstes(b).NachScheitern, "gespeichert"); }
        var t = l.Kern.NeueTour(new Tourverlauf { Gegend = Ort.Eiger, Beginn = DateOnly.FromDateTime(l.Gruppe.Jetzt).AddDays(3), BeginnUhr = 5, Ausgangspunkt = l.Gruppe.Auf.Stellen[0].FeldVon }); var gr = new Berggruppe { Auf = l.Gruppe.Auf, Ab = l.Gruppe.Ab, Beginn = l.Gruppe.Jetzt.Date.AddDays(3).AddHours(5) }; var neu = new Mitglied(Naechstes(l.Kern).Geher, Wesen.Unsicher) { Ziel = Zielgewicht.Gross, Rationen = 6 }; gr.Leute.Add(neu); double? grenze = null; t.Nachgesehen = b => grenze ??= b.Grenzen[0] / l.Kern.Entscheidung.Grenze(b.Leute[0], new Zielumstand(Zielgewicht.Gross)); t.Beginne(gr); for (int i = 0; i < 200 && grenze is null; i++) t.Schritt(); BewegungHilfe.Nahe(.9, grenze!.Value, 1e-6, "unsicher nach dem Scheitern 0,9-mal");
        Setze(gr, "ObenUm", (DateTime?)gr.Jetzt); int n = 0; while (t.Schritt() && ++n < 3000) { } if (neu.Lebt) Ist.Wahr(!neu.NachScheitern, "klappt die nächste, ist es vorbei");
    }

    /// <summary>B6, Rekord: Auf einer Route, die noch niemand gemacht hat, nehmen Wetteifernde mehr in Kauf.</summary>
    [Pruefung("test")]
    public static void B6_Eine_neue_Route_ist_ein_Rekord()
    {
        foreach (bool neu in new[] { true, false })
        {
            using var l = NotfalltourTests.Eiger(12, 2); var k = l.Kern; var g = k.Gelaende!; var auf = neu ? Weg.Ueber(g, l.Gruppe.Auf.Stellen.SelectMany(s => s.Glieder).Select(x => x.Feld).ToArray(), k.Unterwegs.Regeln, k.Welt!.Jahr.Steht, "linie|test") : l.Gruppe.Auf; var tag = l.Gruppe.Beginn;
            var t = k.NeueTour(new Tourverlauf { Gegend = Ort.Eiger, Beginn = DateOnly.FromDateTime(tag), BeginnUhr = 5, Ausgangspunkt = auf.Stellen[0].FeldVon }); var gr = new Berggruppe { Auf = auf, Ab = auf.Zurueck(), Beginn = tag }; foreach (var m in l.Gruppe.Leute) gr.Leute.Add(new Mitglied(m.Geher, Wesen.Wetteifernd) { Ziel = Zielgewicht.Gross, Rationen = 6 }); double? mal = null; t.Nachgesehen = b => mal ??= b.Grenzen[0] / k.Entscheidung.Grenze(b.Leute[0], new Zielumstand(Zielgewicht.Gross)); t.Beginne(gr); for (int i = 0; i < 200 && mal is null; i++) t.Schritt(); BewegungHilfe.Nahe(neu ? 1.2 : 1, mal!.Value, 1e-6, neu ? "neue Route" : "bekannte Route");
        }
    }

    /// <summary>B7: Wo keine Rettung hinkommt, rechnen Vorsichtige 10 Punkte dazu.</summary>
    [Pruefung("test")]
    public static void B7_Ohne_Rettung_sind_Vorsichtige_vorsichtiger()
    {
        foreach (var (region, jahr, soll) in new[] { ("Tibet", 1966, true), ("Alpen", 1966, false) })
        {
            using var l = NotfalltourTests.Eiger(5, 2, jahr); l.Tour.Rettung = new Notfalldienst(l.Kern.Notfallregeln, l.Kern.Notfallregeln.Dienst(region, jahr)); Tausche(l, 0, Wesen.Vorsichtig); int n = 0; l.Tour.Nachgesehen = b => { foreach (var m in b.Moeglich.SelectMany(x => x)) { n++; Ist.Gleich(soll, m.KeineRettung, $"{region} {m.Art}"); } var e = l.Kern.Entscheidung; var v = b.Leute[0]; var w = b.Moeglich[0][0]; double mit = e.Gefahr(v, w with { KeineRettung = false }), jetzt = e.Gefahr(v, w); Ist.Wahr(soll ? jetzt > mit || mit >= 100 : jetzt == mit, "das macht es gefährlicher"); };
            Neu(l.Gruppe, Lagenart.NeueStelle); for (int i = 0; i < 30 && n < 10; i++) l.Tour.Schritt(); Ist.Wahr(n > 0, "sie beraten");
        }
        // Mit dem Hubschrauber hängt es an der Höhe
        var d = new Notfallregeln(x => JahrTests.Daten[x], Umkehrtouren.E.Value, Umkehrtouren.L.Value.Krise); var pak = d.Dienst("Pakistan", 1985); Ist.Wahr(pak.Hubschrauber && !pak.SteigtHoch && d.KannHolen(pak, 3000, 5) && !d.KannHolen(pak, 8000, 5), "über seiner Höhe holt er niemanden");
    }

    /// <summary>B8: Die Flasche muss bis zum Ziel und zurück zum nächsten sicheren Platz reichen, nicht nur bis zur nächsten Stelle.</summary>
    [Pruefung("test")]
    public static void B8_Die_Flasche_reicht_bis_zum_Ziel_und_zurueck()
    {
        int n = 0; for (int s = 1; s <= 8; s++)
        {
            using var l = NotfalltourTests.Eiger(60 + s, 2, stelle: .4); if (l.Gruppe.Abwaerts || l.Tour.Fertig) continue; foreach (var m in l.Gruppe.Leute) { m.Koerper.Sauerstoff.Lade(6); m.Koerper.Flasche = true; Setze(m.Koerper, nameof(Koerper.Energie), 100.0); }          // sechs Teile sind zwei Stunden
            // Der erste sichere Platz liegt auf halbem Weg hinunter, der Gipfel ist keiner
            var plaetze = (Dictionary<(Weg, int), bool>)Hole(l.Gruppe, "Schlafplatz")!; int platz = l.Gruppe.Ab.Stellen.Count / 2; for (int i = 0; i < l.Gruppe.Ab.Stellen.Count; i++) plaetze[(l.Gruppe.Ab, i)] = i == platz;
            l.Tour.Nachgesehen = b => { 
                var g = b.Gruppe; if (g.Abwaerts || !g.Leute.All(m => m.Koerper.Flasche)) return; double luft = g.Leute[0].Koerper.Sauerstoff.Reicht(false); var ab = (Streckenplan)Hole(g, "PlanAb")!; double zurueck = ab.StundenAb[0] - ab.StundenAb[platz];
                foreach (var m in b.Moeglich[0].Where(m => m.Art == Was.Weiter && m.Stunden < 9 && zurueck > .5)) { n++; Ist.Wahr(m.Rueckweg <= luft / (m.Stunden + zurueck) * 1.05 + .01, $"{luft:0.0} Stunden Luft, {m.Stunden:0.0} bis oben, {zurueck:0.0} zurück bis zum sicheren Platz, Reserve {m.Rueckweg:0.00}"); }
            }; Neu(l.Gruppe, Lagenart.NeueStelle); l.Tour.Schritt();
        }
        Ist.Wahr(n >= 3, "gesehen " + n);
    }

    // ---- Schwere C ----------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>C6: Nebel mit starkem Wind zählt als beides, 16 Punkte. Zu sehen ist weiter Nebel.</summary>
    [Pruefung]
    public static void C6_Nebel_mit_Wind()
    {
        var r = Umkehrtouren.E.Value.R; var w = Vorausschau.Grob(new Wetterlage { Nebel = true, Wind = Windstufe.Kraeftig }); Ist.Gleich(16.0, r.Wetter(w), "beides"); Ist.Gleich(9.0, r.Wetter(Vorausschau.Grob(new Wetterlage { Nebel = true })), "nur Nebel"); Ist.Gleich(7.0, r.Wetter(Vorausschau.Grob(new Wetterlage { Wind = Windstufe.Kraeftig })), "nur Wind");
        Ist.Gleich(r.FindetWeg(6, 4, 1, Bergwetter.Nebel, false), r.FindetWeg(6, 4, 1, w, false), "den Weg findet man wie im Nebel");
    }

    /// <summary>C7: Auf Grat und Firn gehen höchstens vier an einem Seil.</summary>
    [Pruefung("test")]
    public static void C7_Auf_Grat_und_Firn_zu_viert()
    {
        int grat = 0; for (int s = 1; s <= 3; s++)
        {
            using var l = NotfalltourTests.Eiger(70 + s, 6, stelle: 0, koennen: 8); var g = l.Gruppe; var r = l.Kern.Unterwegs.Rechnung; for (int i = 0; i < 400 && l.Tour.Schritt(); i++) if (g.Stand == Gruppenstand.Unterwegs && g.Not is null && g.Stelle > 0 && g.Seile.Count > 0 && g.Gegangen() is { } f && (r.Firngrat(f) || r.Felsgrat(f) || r.IstFirn(f)) && l.G.Gletscher[f] == 0) { grat++; Ist.Wahr(g.Seile.All(x => x.Leute.Count(m => m.Lebt) <= 4), $"Feld {f}: " + string.Join("+", g.Seile.Select(x => x.Leute.Count))); }
        }
        Ist.Wahr(grat >= 5, "Grat und Firn kommen vor: " + grat);
    }
    /// <summary>Das Feld der Stelle, die gerade geschafft ist, wenn dort gegangen wurde.</summary>
    private static int? Gegangen(this Berggruppe g) { if (g.Stelle - 1 is >= 0 and var i && i < g.Weg.Stellen.Count && !g.Weg.Stellen[i].Klettern) return g.Weg.Stellen[i].FeldVon; return null; }

    /// <summary>C8: Am Gipfel darf der Spieler kurz oder bis zu einer Stunde bleiben. Die anderen wollen gleich hinunter.</summary>
    [Pruefung("test")]
    public static void C8_Am_Gipfel_bleiben()
    {
        int oben = 0; for (int s = 1; s <= 8 && oben < 2; s++)
        {
            using var l = NotfalltourTests.Eiger(80 + s, 2, weise: Spielweise.Selbst, koennen: 8); var g = l.Gruppe; bool Gipfel() { for (int i = 0; i < 500; i++) { if (l.Tour.Notfrage is { } not) l.Tour.AntworteNotfall(not.Rat); else if (l.Tour.Frage is { } f) { if (f.Lage == Lagenart.Gipfel) return true; l.Tour.Antworte(f.Rat.Nr); } else if (!l.Tour.Schritt() && l.Tour.Frage is null && l.Tour.Notfrage is null) return false; } return false; }
            if (!Gipfel()) continue; oben++; g.Fuehrer = g.Leute[0]; var da = g.ObenUm!.Value; int blieb = 0; while (l.Tour.Frage is { Lage: Lagenart.Gipfel } f)
            {
                int nr = f.Moeglich.ToList().FindIndex(m => m.Art == Was.Bleiben); if (nr < 0) break; Ist.Wahr(f.Rat.Nr != nr && f.Wuensche.All(w => f.Moeglich[w.Will.Nr].Art != Was.Bleiben), "von selbst bleibt keiner"); if (blieb == 0) Ist.Gleich(2, f.Moeglich.Count(m => m.Art == Was.Bleiben), "kurz oder eine Stunde"); var vor = g.Jetzt; int stelle = g.Stelle; l.Tour.Antworte(nr); if (g.Jetzt > vor) { blieb++; Ist.Gleich(stelle, g.Stelle, "sie sind noch oben"); } else break; for (int i = 0; i < 5 && l.Tour.Frage is null; i++) l.Tour.Schritt();
            }
            if (g.Leute.All(m => m.Lebt)) { Ist.Wahr(blieb >= 1, "er bleibt"); Ist.Wahr((g.Jetzt - da).TotalHours < 24 && blieb <= 4, "höchstens eine Stunde"); }
        }
        Ist.Wahr(oben > 0, "einer war oben");
    }

    /// <summary>C9 und C10: Stirbt einer fast, kostet es die anderen 10 mal Nähe, Charakter und Nerven. Treue trifft es beim festen Seilpartner stärker.</summary>
    [Pruefung("test")]
    public static void C9_C10_Fast_gestorben_und_fester_Seilpartner()
    {
        var G = Umkehrtouren.G.Value; double Verlust(bool fest)
        {
            using var l = NotfalltourTests.Eiger(90, 2); var g = l.Gruppe; Tausche(l, 0, Wesen.Treu | Wesen.RuhigUnterDruck); Tausche(l, 1, Wesen.Keines); var (a, b) = (g.Leute[0], g.Leute[1]);
            if (fest) { var p = Hole(l.Kern, "Seilpartner")!; var merke = p.GetType().GetMethod("Merke")!; for (int i = 0; i < 3; i++) { Ist.Wahr(!(bool)Rufe(p, "Fest", a.Nummer, b.Nummer)!, $"nach {i} Touren noch nicht"); var v = new Tourverlauf { Gegend = Ort.Eiger, Beginn = new DateOnly(1965, 7, 1 + i), Ausgangspunkt = 0, Ziellinie = i == 0 ? "a" : "b" }; v.Stuecke.Add(new Tourstueck { Leute = new[] { a.Nummer, b.Nummer }, Tag = v.Beginn, Uhr = 5, Stunden = 1, Felder = new[] { 0 }, Seil = Seilart.Gesichert, Art = Fortbewegung.Frei, HoechsterPunkt = 2000 }); merke.Invoke(p, new object[] { v }); } Ist.Wahr((bool)Rufe(p, "Fest", b.Nummer, a.Nummer)!, "nach drei Touren in zwei Projekten"); var geladen = p.GetType().GetMethod("Laden")!.Invoke(null, new object?[] { JsonNode.Parse(((JsonArray)Rufe(p, "Speichern")!).ToJsonString()) })!; Ist.Wahr((bool)Rufe(geladen, "Fest", a.Nummer, b.Nummer)!, "gespeichert"); }
            Setze(a.Koerper, nameof(Koerper.Energie), 100.0); Setze(a.Koerper, nameof(Koerper.Verfassung), 90.0); double nerven = a.Koerper.Koennen(Faehigkeit.Nerven); var danach = new List<Action>(); NotfalltourTests.Bricht(l, 1, Stufe.SehrSchwer); Rufe(l.Tour, "Pruefe", g, b, 0, null, null); double weg = 90 - a.Koerper.Verfassung, soll = G.Verlust(Erlebnis.FastGestorben, a.Wesen, nerven, 100, naehe: Naehe.Team, fuehrungDesLeiters: g.Fuehrer is { } f && f != a ? f.Koerper.Koennen(Faehigkeit.Fuehrung) : 0, festerPartner: fest);
            BewegungHilfe.Nahe(soll, weg, 1e-6, fest ? "mit festem Seilpartner" : "fast gestorben"); Rufe(l.Tour, "Mach", g); return weg;
        }
        double sonst = Verlust(false), fest = Verlust(true); BewegungHilfe.Nahe(1.25, fest / sonst, 1e-6, "treu beim festen Partner");
    }

    /// <summary>C11: Im vollen Lager 0,5 am Tag, Gesellige 1 mehr, Verschlossene und Unabhängige je 1 weniger.</summary>
    [Pruefung]
    public static void C11_Volles_Lager()
    {
        var G = Umkehrtouren.G.Value; foreach (var (w, plus) in new[] { (Wesen.Keines, .5), (Wesen.Gesellig, 1.5), (Wesen.Verschlossen, -.5), (Wesen.Unabhaengig, -.5), (Wesen.Verschlossen | Wesen.Unabhaengig, -1.5) }) BewegungHilfe.Nahe(-plus, G.Verlust(Erlebnis.VollesLager, w, 5, 100), 1e-9, w.ToString());
    }

    /// <summary>C12: Was man über Vermisste weiß, heute gesehen, der Plan oder nur die Richtung. Danach richtet sich, wie oft man sie findet.</summary>
    [Pruefung("test")]
    public static void C12_Vermisste_suchen()
    {
        using var l = NotfalltourTests.Eiger(95, 2); var g = l.Gruppe; var r = l.Kern.Notfallregeln; var w = l.Kern.Welt!.Regeln; var wann = g.Beginn.Date.AddDays(1).AddHours(10); Setze(g, "GesehenUm", g.Beginn); (string, double) Wo(DateTime t) => ((string, double))Rufe(l.Tour, "WoSuchen", g, t)!; double Findet((string Was, double Felder) x) => r.Findet(w, 5, 5, w.VermisstOrt(x.Was), 4, Bergwetter.Gut, x.Felder);
        var plan = Wo(wann); Ist.Gleich("plan_bekannt", plan.Item1, "sonst kennt man den Plan"); var weit = Enumerable.Range(0, l.G.N).Where(f => Math.Abs(l.G.X[f] - l.G.X[g.Feld]) > 900).Take(50).ToArray(); Setze(g, "Angesagt", g.Auf.Stellen.SelectMany(s => s.Glieder).Select(x => x.Feld).ToArray()); Ist.Gleich("plan_bekannt", Wo(wann).Item1, "ein kleiner Umweg zählt nicht"); Setze(g, "Angesagt", weit); var eins = Wo(wann); var drei = Wo(wann.AddDays(2)); Ist.Wahr(eins.Item1 == "nur_richtung" && drei.Item1 == "nur_richtung" && drei.Item2 > 3 * eins.Item2, "nur die Richtung, der Umkreis wächst"); Setze(g, "GesehenFeld", g.Feld); Setze(g, "GesehenUm", wann.AddHours(-5)); var heute = Wo(wann); Ist.Wahr(heute is ("gesehen_heute", 1), "heute gesehen");
        Console.WriteLine($"       heute gesehen {Findet(heute) * 100:0} %, Plan {Findet(plan) * 100:0} %, Richtung einen Tag {Findet(eins) * 100:0} %, drei Tage {Findet(drei) * 100:0} %"); Ist.Wahr(Findet(heute) > Findet(plan) && Findet(plan) > Findet(eins) && Findet(eins) > 2 * Findet(drei), "immer schlechter");
        var o = JsonNode.Parse(l.Tour.Speichern().ToJsonString())!; Ist.Gleich(50, o["gruppen"]![0]!["angesagt"]!.AsArray().Count, "der angesagte Weg steht im Spielstand");
    }

    /// <summary>C14: Aus dem Dorf läuft ein Bote der Expedition nach. Holt er sie ein, ist die Trauer vorbei. Sind sie schon an der Straße, erfahren sie es erst zuhause.</summary>
    [Pruefung("test")]
    public static void C14_Der_Bote_holt_sie_ein()
    {
        foreach (var (gehtage, soll) in new[] { (30.0, true), (1, false) })
        {
            using var k = KletterHilfe.Neu(41); Ist.Wahr(k.Betrete(Ort.Eiger).Ok, "Gegend"); k.BaueWelt(1966, 41); var tag = new DateOnly(1966, 7, 1); var l = new List<Mitglied>();
            foreach (var kl in k.Zufallsteam(NotfalltourTests.Westflanke, 8, 1966, Vorlagenstufe.SehrGut)) { k.Koerperregeln.BeginneTour(k.Koerper(kl.Nummer), k.Wuerfel, tag, 2300); var a = Ausstattung.Neueste(k.Welt!.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack"); var m = k.Mitglied(kl.Nummer, a, 6); m.Ziel = Zielgewicht.Gross; m.Rationen = 6; l.Add(m); }
            var ht = new HashSet<int>(); var v = k.PlaneExpedition(l[0].Nummer, l, ht, Kern.Linien.Linie.Aus(k.Gelaende!.Route(NotfalltourTests.Westflanke)!), tag) ?? throw new PruefungFehlt("kein Plan"); var x = k.BeginneExpedition(v, l, ht, l[0].Nummer, tag, 40, gehtage); for (int i = 0; i < 4; i++) k.RechneTag();
            var wer = x.Da.First(q => q.Nummer != x.Leiter); Rufe(x, "HaeltFuerTot", wer.Nummer); Ist.Wahr(x.Da.Any(q => q.M.Gemuet.Trauer > 0), "sie trauern"); bool alle = x.Leute.All(q => q.M.Lebt); int? heim = k.GehtAlleinHeim(wer.Nummer, "", 20, x.Heute.AddDays(5), 2300, 1000); Ist.Wahr(heim is not null, "er kommt ins Dorf"); if (!alle) throw new PruefungFehlt("es ist schon jemand gestorben, andere Saat nehmen");
            Ist.Gleich(soll, x.Da.Where(q => q != wer).All(q => q.M.Gemuet.Trauer == 0), $"{gehtage} Gehtage bis zur Straße"); Ist.Gleich(soll, x.Ereignisse.Any(e => e.Kennung == "berg.todgeglaubter_zurueck"), "gemeldet");
        }
    }

    /// <summary>Auf Touren ohne Expedition hat jeder eine Einheit Medizin dabei, und wer sich trennt, nimmt seine mit.</summary>
    [Pruefung("test")]
    public static void Medizin_auf_Touren()
    {
        using var l = NotfalltourTests.Eiger(97, 4); Ist.Gleich(4, l.Gruppe.Medizin, "eine je Kopf"); var weg = (Berggruppe)Rufe(l.Tour, "Spalte", l.Gruppe, l.Gruppe.Leute.Take(1).ToArray())!; Ist.Gleich(1, weg.Medizin, "er nimmt seine mit"); Ist.Gleich(3, l.Gruppe.Medizin, "der Rest bleibt");
        var k = l.Kern; var t = k.NeueTour(new Tourverlauf { Gegend = Ort.Eiger, Beginn = new DateOnly(1966, 7, 20), Ausgangspunkt = l.Gruppe.Auf.Stellen[0].FeldVon, Expedition = true }); var g = new Berggruppe { Auf = l.Gruppe.Auf, Ab = l.Gruppe.Ab, Beginn = new DateTime(1966, 7, 20, 5, 0, 0) }; g.Leute.AddRange(l.Gruppe.Leute); t.Beginne(g); Ist.Gleich(0, g.Medizin, "auf einer Expedition kommt sie aus dem Lager");
    }

    /// <summary>Ziehen und Sauerstoff teilen zählen in der Beziehung wie geholfen (P130). Der Kranke bekommt die Flasche.</summary>
    [Pruefung("test")]
    public static void Ziehen_und_Sauerstoff_teilen_ist_Hilfe()
    {
        // Gezogen wird, wer viel schlechter klettert als der, der vorsteigt. Sie stehen gleich vor so einer Stelle
        int gezogen = 0, stellen = 0; for (int s = 1; s <= 10 && gezogen < 3; s++)
        {
            using var l = NotfalltourTests.Eiger(s, 2, auf: NotfalltourTests.Nordwand, stelle: 0, koennen: 8); var g = l.Gruppe; for (int i = 0; i < 2; i++) { g.Leute[0].Wer.Koennen[i] = 8; g.Leute[1].Wer.Koennen[i] = (byte)(3 + s % 4); } Setze(g, "Jetzt", g.Beginn.Date.AddHours(10)); l.Kern.Vorausschau.Vergiss();
            var hier = Enumerable.Range(0, g.Auf.Stellen.Count).Where(i => g.Auf.Stellen[i].Klettern && l.Kern.Vorausschau.Stelle(g.Leute, g.Auf.Stellen[i], Technik.Ueblich, g.Jetzt) is { Wie.Ziehen: true }).ToArray(); stellen += hier.Length; var paare = new List<(int, int)>(); l.Tour.HatGeholfen = (a, b) => paare.Add((a.Nummer, b.Nummer));
            foreach (int st in hier) { if (g.Stand != Gruppenstand.Unterwegs || g.Not is not null || g.Lebende.Count() < 2 || g.Abwaerts) break; Setze(g, "Stelle", st); g.Seile.Clear(); Setze(g, "Technik", Technik.Ueblich); Rufe(l.Tour, "Gehe", g, g.Lebende.ToList()); }
            var zug = l.Tour.Ereignisse.Where(e => e.Kennung == "berg.ziehen").Select(e => (e.Beteiligte[0], e.Beteiligte[1])).ToArray(); if (zug.Length == 0) continue; gezogen++; foreach (var p in zug) Ist.Gleich(1, paare.Count(x => x == p), $"zählt einmal wie geholfen, gezogen {zug.Length} Mal");
        }
        Console.WriteLine($"       {stellen} Stellen, an denen gezogen wird, {gezogen} Touren");
        Ist.Wahr(gezogen > 0, "es wird gezogen");
        using (var l = NotfalltourTests.Eiger(99, 2))
        {
            var (gibt, krank) = (l.Gruppe.Leute[0], l.Gruppe.Leute[1]); gibt.Koerper.Sauerstoff.Lade(16); gibt.Koerper.Sauerstoff.Lade(10); krank.Koerper.Sauerstoff.Lade(0); l.Kern.Koerperregeln.Verletze(krank.Koerper, Zustandsart.Lungenoedem, Stufe.SehrSchwer); Setze(krank.Koerper, "OedemHoehe", 2500.0); double vor = l.Kern.Beziehungen.Sympathie(krank.Nummer, gibt.Nummer); Rufe(l.Tour, "Versorge", l.Gruppe, krank);
            Ist.Wahr(krank.Koerper.Sauerstoff.Teile.Max() > 13 && gibt.Koerper.Sauerstoff.Teile.Count == 1, "die vollste geht an den Kranken: " + string.Join("/", krank.Koerper.Sauerstoff.Teile) + ", er behält " + string.Join("/", gibt.Koerper.Sauerstoff.Teile)); Ist.Wahr(krank.Koerper.Flasche, "er atmet daraus"); Ist.Wahr(l.Kern.Beziehungen.Sympathie(krank.Nummer, gibt.Nummer) > vor, "zählt wie geholfen");
        }
    }
}
