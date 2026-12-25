using System.Reflection;
using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Tests.Entscheiden;
using MountainMaster.Tests.Leiten;

namespace MountainMaster.Tests.Notfall;

/// <summary>S4.4c: Tabletten, die Schneebrille, Last abnehmen und das Zelt, das nachts nachgibt.</summary>
public static class HelfenTests
{
    private static void Tausche(NotfalltourTests.Lage l, int wer, Wesen wesen, bool spieler = false, double mag = 50, string? eigenschaft = null) { var a = l.Gruppe.Leute[wer]; l.Gruppe.Leute[wer] = new Mitglied(a.Geher, wesen) { Karte = a.Karte, Blick = a.Blick, Rationen = 6, Spieler = spieler, Steht = _ => Naehe.Team, Mag = _ => mag }; l.Gruppe.Seile.Clear(); if (ReferenceEquals(l.Gruppe.Fuehrer, a)) l.Gruppe.Fuehrer = null; }
    private static void Muede(Mitglied m, double energie) => typeof(Koerper).GetProperty(nameof(Koerper.Energie))!.SetValue(m.Koerper, energie);
    private static string Alles(NotfalltourTests.Lage l) => string.Join(" ", l.Tour.Ereignisse.Select(e => e.Kennung[5..]));

    /// <summary>Schmerztabletten ab mittel verletzt, eine am Tag, jede kostet Medizin. Der Spieler wählt selbst und kann zu viele nehmen.</summary>
    [Pruefung("test")]
    public static void Schmerztabletten()
    {
        foreach (var (stufe, medizin, soll) in new[] { (Stufe.Mittel, 6, true), (Stufe.Leicht, 6, false), (Stufe.Mittel, 0, false) })
        {
            using var l = NotfalltourTests.Eiger(31, 2, 1985, stelle: .3); l.Gruppe.Medizin = medizin; NotfalltourTests.Bricht(l, 1, stufe, Zustandsart.Rippen); l.Tour.Schritt(); Ist.Gleich(soll ? 1 : 0, l.Hat("berg.tabletten"), $"{stufe}, Medizin {medizin}"); Ist.Gleich(soll ? 1 : 0, l.Gruppe.Leute[1].Koerper.Schmerztabletten, "sie wirkt"); Ist.Gleich(medizin - (soll ? 1 : 0), l.Gruppe.Medizin, "eine Einheit"); NotfalltourTests.Laufe(l);
            foreach (var t in l.Tour.Ereignisse.Where(e => e.Kennung == "berg.tabletten").GroupBy(e => (e.Tag, e.Beteiligte[0]))) Ist.Gleich(1, t.Count(), "eine am Tag"); Ist.Gleich(0, l.Hat("berg.tabletten_zu_viel"), "nie zu viele");
        }
        using (var l = NotfalltourTests.Eiger(31, 2, 1985, stelle: .3))
        {
            l.Gruppe.Medizin = 3; Tausche(l, 1, Wesen.Keines, true); l.Tour.Spielweise = Spielweise.Selbst; NotfalltourTests.Bricht(l, 1, Stufe.Mittel, Zustandsart.Rippen); l.Tour.Schritt(); var ich = l.Gruppe.Leute[1]; Ist.Gleich(0, l.Hat("berg.tabletten"), "der Spieler nimmt von selbst keine"); Ist.Wahr(l.Tour.Frage is not null && l.Tour.KannTablette, "er wird gefragt und könnte eine nehmen");
            Ist.Wahr(l.Kern.NimmTablette(Tablette.Schmerz) && l.Tour.Frage is not null, "genommen, die Frage bleibt"); Ist.Gleich(1, l.Hat("berg.tabletten"), "gemeldet"); Ist.Wahr(l.Tour.NimmTablette(Tablette.Schmerz) && ich.Koerper.Wie(Zustandsart.Vergiftung) == Stufe.Leicht, "zwei vergiften"); Ist.Gleich(1, l.Hat("berg.tabletten_zu_viel"), "zu viele"); Ist.Wahr(l.Tour.NimmTablette(Tablette.Aufputsch) && !l.Tour.KannTablette && !l.Tour.NimmTablette(Tablette.Schmerz), "dann ist die Medizin weg");
        }
        // Grob gerechnete Tage einer Expedition
        int nimmt = 0; for (int nr = 1; nr <= 6 && nimmt == 0; nr++) { var e = ExpeditionTests.Neu(nr, 12, 20); while (e.TagNr < 15) e.Tag(); foreach (var x in e.Da.Where(x => x.Wo > 0)) KoerperHilfe.Regeln.Verletze(x.M.Koerper, Zustandsart.Rippen, Stufe.Mittel); int vor = e.Lager[0].Medizin; for (int i = 0; i < 4; i++) e.Tag(); nimmt += e.Ereignisse.Count(q => q.Kennung == "berg.tabletten"); Ist.Wahr(e.Lager[0].Medizin <= vor - Math.Min(vor, nimmt), "sie kosten Medizin"); } Ist.Wahr(nimmt > 0, "auch in der Expedition");
    }

    /// <summary>Aufputschmittel nimmt nur ein Waghalsiger, wenn er fast leer und das Ziel nah ist.</summary>
    [Pruefung("test")]
    public static void Aufputschmittel()
    {
        foreach (var (wesen, stelle, energie, soll) in new[] { (Wesen.Waghalsig, .97, 20.0, 1), (Wesen.Keines, .97, 20, 0), (Wesen.Waghalsig, .5, 20, 0), (Wesen.Waghalsig, .97, 60, 0) })
        {
            using var l = NotfalltourTests.Eiger(33, 2, 1985, stelle: stelle); if (l.Gruppe.Abwaerts) throw new InvalidOperationException("schon oben"); l.Gruppe.Medizin = 2; Tausche(l, 1, wesen); Muede(l.Gruppe.Leute[1], energie); double fehlt = l.G.Z[l.Gruppe.Auf.Stellen[^1].FeldBis] - l.G.Z[l.Gruppe.Feld]; Ist.Gleich(stelle > .9, fehlt <= 150, $"nah oder weit, {fehlt:0} m"); l.Tour.Schritt(); Ist.Gleich(soll, l.Gruppe.Leute[1].Koerper.Aufputschmittel, $"{wesen} bei {stelle} mit Energie {energie}"); Ist.Gleich(soll, l.Hat("berg.tabletten"), "gemeldet");
        }
    }

    /// <summary>Wer erschöpft ist und die anderen aufhält, gibt dem Stärksten die halbe Last, wenn der ihn mag oder führt. Erholt trägt er wieder selbst.</summary>
    [Pruefung("test")]
    public static void Last_abnehmen()
    {
        int gleich = 0; foreach (var (mag, fuehrt, energie, spieler) in new[] { (70.0, false, 15.0, false), (50, false, 15, false), (50, true, 15, false), (70, false, 60, false), (70, false, 15, true) })
        {
            using var l = NotfalltourTests.Eiger(35, 3, 1966, stelle: .3); var g = l.Gruppe; for (int i = 0; i < 3; i++) { Tausche(l, i, Wesen.Keines, spieler && i < 2, mag); g.Leute[i].Geher.LastKg = 15; Muede(g.Leute[i], 80); } l.Tour.Spielweise = spieler ? Spielweise.Selbst : Spielweise.Ueberspringen;
            var m = g.Leute[2]; Muede(m, energie); var stark = g.Leute.Take(2).MaxBy(x => x.Koerper.Koennen(Faehigkeit.Kraft))!; if (fuehrt) g.Fuehrer = stark; double vor = l.Kern.Beziehungen.Sympathie(m.Nummer, stark.Nummer); var st = g.Naechste; Ist.Wahr(!st.Klettern, "Gehgelände"); l.Tour.Schritt(); bool soll = energie < 25 && (mag > 50 || fuehrt) && !spieler;
            Ist.Gleich(soll ? 1 : 0, l.Hat("berg.last_abgenommen"), $"mag {mag}, führt {fuehrt}, Energie {energie}, Spieler {spieler}: {Alles(l)}"); Ist.Gleich(soll ? 7.5 : 15, m.Geher.LastKg, "halbe Last"); Bewegung.BewegungHilfe.Nahe(45, g.Leute.Sum(x => x.Geher.LastKg), 1e-9, "nichts verschwindet"); Ist.Gleich(soll, l.Kern.Beziehungen.Sympathie(m.Nummer, stark.Nummer) > vor, "zählt wie geholfen");
            if (spieler) { Ist.Gleich(stark.Spieler, l.Tour.BrauchtHilfeMitLast == m, "der Spieler könnte"); Ist.Wahr(l.Tour.NimmLastAb() && m.Geher.LastKg == 7.5 && l.Hat("berg.last_abgenommen") == 1, "und tut es"); continue; }
            if (!soll) continue; string text = JsonSerializer.Serialize(l.Kern.Speicherstand()); using var b = KletterHilfe.Neu(1); b.Uebernehme(JsonSerializer.Deserialize<Spielstand>(text)!); Ist.Gleich(text, JsonSerializer.Serialize(b.Speicherstand()), "steht im Spielstand"); gleich++;
            NotfalltourTests.Laufe(l); if (g.Leute.All(x => x.Lebt)) foreach (var x in g.Leute) Bewegung.BewegungHilfe.Nahe(15, x.Geher.LastKg, 1e-9, "am Ende trägt jeder wieder seines");
        }
        Ist.Gleich(2, gleich, "beide Gründe");
    }

    /// <summary>Ohne Brille am sonnigen Tag auf Schnee: Der Spieler wird gewarnt, und nach fünf Stunden brennen die Augen (P65).</summary>
    [Pruefung("test")]
    public static void Ohne_Schneebrille()
    {
        int gewarnt = 0, blind = 0, ohne = 0; for (int s = 0; s < 6; s++) foreach (bool weg in new[] { true, false })
        {
            using var l = NotfalltourTests.Eiger(40 + s, 2, 1966, stelle: .1); Tausche(l, 0, Wesen.Keines, true); foreach (var m in l.Gruppe.Leute) m.Koerper.BrilleWeg = weg; int n = 0; while (l.Tour.Schritt() && ++n < 6000) if (l.Gruppe.Leute.Any(m => m.Koerper.Wie(Zustandsart.Schneeblindheit) > Stufe.Keine)) { if (weg) blind++; else ohne++; break; }
            if (weg) gewarnt += l.Hat("berg.sonne_auf_schnee"); else Ist.Gleich(0, l.Hat("berg.sonne_auf_schnee") + (l.Tour.Ereignisse.Any(e => e.Kennung == "berg.teil_verloren") ? 1 : 0) * 0, "mit Brille kein Wort"); foreach (var t in l.Tour.Ereignisse.Where(e => e.Kennung == "berg.sonne_auf_schnee").GroupBy(e => e.Tag)) Ist.Gleich(1, t.Count(), "einmal am Tag");
        }
        Console.WriteLine($"       {gewarnt} Warnungen, {blind} von 6 Touren mit brennenden Augen"); Ist.Wahr(gewarnt > 0 && blind > 0 && ohne == 0, "ohne Brille wird man geblendet"); var k = NotfalltourTests.Eiger(41, 1); using (k) { var ko = k.Gruppe.Leute[0].Koerper; ko.BrilleWeg = ko.HandschuhWeg = true; k.Kern.Koerperregeln.BeginneTour(ko, new Zufall(1)); Ist.Wahr(!ko.BrilleWeg && !ko.HandschuhWeg, "zur nächsten Tour ist wieder alles da"); }
    }

    /// <summary>Gibt nachts das Zelt nach, liegt die Hälfte bis zum Morgen in den Resten, mit leichtem Schlaf 40 %, mit tiefem 61 % (P15, P118).</summary>
    [Pruefung("test")]
    public static void Das_Zelt_gibt_nachts_nach()
    {
        var kern = KletterHilfe.Kern; var gibtNach = typeof(Expedition).GetMethod("GibtNach", BindingFlags.NonPublic | BindingFlags.Instance)!; foreach (var (zug, soll) in new[] { ((string?)null, .5), ("LIGHT_SLEEPER", .4), ("HEAVY_SLEEPER", .61) })
        {
            int trifft = 0, n = 0; double verlust = 0; for (int nr = 1; nr <= 3; nr++)
            {
                var e = ExpeditionTests.Neu(nr, 12, 20); while (e.TagNr < 12) e.Tag(); var hier = e.Da.Take(4).Select(x => new Expeditionsteilnehmer(new Mitglied(new Geher(Neu(x.Nummer), new Koerper(Neu(x.Nummer), kern.Koerperregeln)), Wesen.Keines))).ToArray(); Kletterer Neu(int nummer) { var w = new Kletterer { Nummer = nummer, Geburtstag = new DateOnly(1930, 1, 1), Koennen = Enumerable.Repeat((byte)5, 10).ToArray() }; if (zug is not null) w.Eigenschaften.Add(kern.Eigenschaften.Finde(zug)!.Nr); return w; }
                for (int i = 0; i < 1000; i++) { foreach (var x in hier) Muede(x.M, 70); gibtNach.Invoke(e, new object[] { e.Lager[1], hier, 2, 1 }); int hin = hier.Count(x => x.M.Koerper.Energie < 70); Ist.Wahr(hin <= 2 && (hier[0].M.Koerper.Energie == 70 && hier[1].M.Koerper.Energie == 70 || hier[2].M.Koerper.Energie == 70 && hier[3].M.Koerper.Energie == 70), "nur die zwei in dem Zelt"); trifft += hin; n += 2; verlust += hier.Sum(x => 70 - x.M.Koerper.Energie); foreach (var x in hier.Where(x => !x.M.Lebt)) throw new InvalidOperationException("tot"); if (i % 25 == 0) hier = hier.Select(x => new Expeditionsteilnehmer(new Mitglied(new Geher(x.M.Wer, new Koerper(x.M.Wer, kern.Koerperregeln)), Wesen.Keines))).ToArray(); }
            }
            Console.WriteLine($"       {zug ?? "normal"}: {trifft / (double)n:0.0%} schlafen weiter, das kostet {verlust / trifft:0.0} Energie"); Bewegung.BewegungHilfe.Nahe(soll, trifft / (double)n, .03, zug ?? "normal");
        }
    }
}
