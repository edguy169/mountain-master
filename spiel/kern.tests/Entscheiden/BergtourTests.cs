using System.Diagnostics;
using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Bewegung;

namespace MountainMaster.Tests.Entscheiden;

/// <summary>S4.1: Eine Gruppe geht los, entscheidet, kehrt um, teilt sich und kommt wieder herunter.</summary>
public static class BergtourTests
{
    internal const string Nordwand = "ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE", Westflanke = "MM_NEU_EIGER_ABSTIEG";

    /// <summary>Ein ganzer Kern mit einer Tour am Eiger, so wie sie das Spiel startet.</summary>
    internal static Spielkern Kern(long saat, int leute, int stufe, string auf, Spielweise weise = Spielweise.Ueberspringen, Gruppenart art = Gruppenart.Freunde, params string[] charakter)
    {
        var k = KletterHilfe.Neu(saat); Ist.Wahr(k.Betrete(Ort.Eiger).Ok, "Gegend"); k.BaueWelt(1966, saat); var g = k.Gelaende!; var tag = new DateTime(1966, 7, 20);
        while (!Wetter.GuterTag(k.Welt!.Wetter.Tag(k.Welt.Zone, 3900, DateOnly.FromDateTime(tag)))) tag = tag.AddDays(1);
        var team = Enumerable.Range(0, leute).Select(_ => k.NeuerKletterer(new Vorlage(Schwerpunkt.EisMixed, (Vorlagenstufe)stufe), 1966).Fertig(k.Kartei, k.Wuerfel)).ToArray();
        var t = k.NeueTour(new Tourverlauf { Gegend = Ort.Eiger, Beginn = DateOnly.FromDateTime(tag), BeginnUhr = 4, Ausgangspunkt = g.Route(auf)!.Felder[0] }); t.Spielweise = weise;
        var gr = new Berggruppe { Auf = Weg.Auf(g, g.Route(auf)!, k.Unterwegs.Regeln, false, k.Welt.Jahr.Steht), Ab = Weg.Auf(g, g.Route(Westflanke)!, k.Unterwegs.Regeln, true, k.Welt.Jahr.Steht), Beginn = tag.AddHours(4), Art = art };
        for (int i = 0; i < leute; i++)
        {
            foreach (string c in charakter) if (!team[i].Eigenschaften.Contains(k.Eigenschaften.Finde(c)!.Nr)) team[i].Eigenschaften.Add(k.Eigenschaften.Finde(c)!.Nr);
            var a = Ausstattung.Neueste(k.Welt.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack"); var m = k.Mitglied(team[i].Nummer, a, 7.5); m.Ziel = Zielgewicht.Gross; m.Rationen = 4;
            if (i == 0 && weise != Spielweise.Ueberspringen) { var s = new Mitglied(m.Geher, m.Wesen) { Karte = m.Karte, Blick = m.Blick, Spieler = true, Ziel = m.Ziel, Rationen = 4 }; m = s; }
            gr.Leute.Add(m);
        }
        if (art != Gruppenart.Freunde) gr.Fuehrer = gr.Leute[0];
        t.Beginne(gr); return k;
    }

    [Pruefung("test")]
    public static void Jede_Tour_kommt_zu_einem_Ende()
    {
        var ende = new SortedDictionary<string, int>(); int geteilt = 0; var kam = new SortedDictionary<string, int>();
        for (int i = 0; i < 18; i++)
        {
            using var k = Kern(i + 1, 1 + i % 6, 5 + i % 3, i % 2 == 0 ? Nordwand : Westflanke, art: i % 4 == 3 ? Gruppenart.Expedition : Gruppenart.Freunde); var t = k.Bergtour!; int schritte = 0; while (t.Schritt()) Ist.Wahr(++schritte < 5000, "hört nicht auf");
            foreach (var g in t.Gruppen) { string s = g.Stand + (g.WarOben ? " war oben" : ""); ende[s] = ende.GetValueOrDefault(s) + 1; } if (t.Gruppen.Count > 1) geteilt++;
            foreach (var e in t.Ereignisse) kam[e.Kennung[5..]] = kam.GetValueOrDefault(e.Kennung[5..]) + 1;
            var v = t.Verlauf; Ist.Wahr(v.Fertig, "das Ende steht im Verlauf"); Ist.Gleich(1 + i % 6, v.Teilnehmer.Count, "alle stehen drin"); Ist.Gleich(t.Gruppen.Sum(g => g.Leute.Count), v.Teilnehmer.Count, "niemand geht verloren");
            foreach (var g in t.Gruppen) foreach (var l in g.Leute) Ist.Wahr(!l.Koerper.Tot == !v.Tote.Contains(l.Nummer), "Tote stehen im Verlauf");
            for (int n = 1; n < v.Stuecke.Count; n++) if (t.Gruppen.Count == 1 && v.Stuecke[n].Leute.SequenceEqual(v.Stuecke[n - 1].Leute)) Ist.Wahr(v.Seit(v.Stuecke[n].Tag, v.Stuecke[n].Uhr) >= v.Seit(v.Stuecke[n - 1].Tag, v.Stuecke[n - 1].Uhr) - 1e-6, "die Zeit geht nur vorwärts");
        }
        Console.WriteLine($"       {string.Join(", ", ende.Select(x => $"{x.Key} {x.Value}"))}, geteilt {geteilt}"); Console.WriteLine("       " + string.Join(", ", kam.Select(x => $"{x.Key} {x.Value}")));
    }

    [Pruefung("test")]
    public static void Gespeichert_und_geladen_geht_es_genauso_weiter()
    {
        for (int i = 0; i < 6; i++)
        {
            using var a = Kern(40 + i, 2 + i % 3, 7, i % 2 == 0 ? Nordwand : Westflanke); int bis = 3 + 7 * i; for (int n = 0; n < bis; n++) a.Bergtour!.Schritt();
            string text = JsonSerializer.Serialize(a.Speicherstand()); using var b = KletterHilfe.Neu(1); Ist.Wahr(b.Betrete(Ort.Eiger).Ok, "Gegend"); b.Uebernehme(JsonSerializer.Deserialize<Spielstand>(text)!);
            Ist.Wahr(b.Bergtour is not null, "die Tour ist da"); Ist.Gleich(text, JsonSerializer.Serialize(b.Speicherstand()), "geladen und wieder gespeichert ist dasselbe");
            a.Bergtour!.Laufe(); b.Bergtour!.Laufe(); Ist.Gleich(a.Bergtour.Verlauf.Speichern().ToJsonString(), b.Bergtour!.Verlauf.Speichern().ToJsonString(), $"Tour {i} geht nach {bis} Schritten genauso weiter");
        }
    }

    [Pruefung("test")]
    public static void Der_Spieler_wird_gefragt_und_entscheidet()
    {
        using (var k = Kern(5, 2, 7, Nordwand, Spielweise.Selbst))
        {
            var t = k.Bergtour!; t.Schritt(); var f = t.Frage ?? throw new PruefungFehlt("am Einstieg kommt eine Frage"); Ist.Wahr(!t.Schritt(), "ohne Antwort geht es nicht weiter"); Ist.Gleich(f.Moeglich.Count, f.Gefahr.Count, "zu jeder Möglichkeit eine Einschätzung"); Ist.Wahr(f.Moeglich.Any(m => m.Art == Was.Umkehren) && f.Moeglich.Any(m => m.ZumZiel), "weiter und umkehren");
            string vorher = JsonSerializer.Serialize(k.Speicherstand()); using var b = KletterHilfe.Neu(1); b.Betrete(Ort.Eiger); b.Uebernehme(JsonSerializer.Deserialize<Spielstand>(vorher)!); b.Bergtour!.Schritt(); Ist.Gleich(f.Moeglich.Count, b.Bergtour.Frage!.Moeglich.Count, "nach dem Laden kommt dieselbe Frage"); Ist.Folge(f.Gefahr, b.Bergtour.Frage.Gefahr, "mit derselben Einschätzung");
            Ist.Wirft<ArgumentOutOfRangeException>(() => t.Antworte(99), "diese Möglichkeit gibt es nicht");
            // Wer immer umkehren will und allein entscheidet, ist gleich wieder unten
            int fragen = 0; while (!t.Fertig && fragen++ < 200) { if (t.Frage is { } q) { int um = -1; for (int i = 0; i < q.Moeglich.Count; i++) if (q.Moeglich[i].Art == Was.Umkehren) um = i; t.Antworte(um >= 0 ? um : q.Rat.Nr); } else t.Schritt(); }
            Ist.Wahr(t.Fertig, "zu Ende");
        }
        // Überspringen fragt nie, bei Gefahr seltener als selbst spielen
        int Fragen(Spielweise w) { using var k = Kern(6, 1, 7, Westflanke, w); var t = k.Bergtour!; int n = 0; for (int i = 0; i < 3000 && !t.Fertig; i++) if (t.Frage is { } q) { n++; t.Antworte(q.Rat.Nr); } else t.Schritt(); return n; }
        int selbst = Fragen(Spielweise.Selbst), gefahr = Fragen(Spielweise.BeiGefahr); Ist.Gleich(0, Fragen(Spielweise.Ueberspringen), "Überspringen fragt nie"); Ist.Wahr(gefahr <= selbst && selbst > 0, $"bei Gefahr {gefahr}, selbst {selbst}");
    }

    [Pruefung("test")]
    public static void Umkehrzeit_und_Absprache()
    {
        var L = Umkehrtouren.L.Value; Person P(Wesen w = 0, double vertrauen = 50) => new(5, 5, 5, 5, 5, 5, 5, 5, 5, 5) { Wesen = w, Vertraut = _ => vertrauen };
        // Everest, 5 Stunden Abstieg, dunkel gegen 18:30: 11 Uhr, waghalsig halb eins, vorsichtig 10 (P177, Reserve seit EICHEN-B größer)
        BewegungHilfe.Nahe(11, L.Umkehrzeit(P(), 18.5, 5), .01, "normal"); BewegungHilfe.Nahe(12.5, L.Umkehrzeit(P(Wesen.Waghalsig), 18.5, 5), .01, "waghalsig"); BewegungHilfe.Nahe(10, L.Umkehrzeit(P(Wesen.Vorsichtig), 18.5, 5), .01, "vorsichtig");
        Ist.Wahr(L.HaeltAbsprache(P(), null, Zielgewicht.Gross, 3) && L.HaeltAbsprache(P(), null, Zielgewicht.Gross, 1) && !L.HaeltAbsprache(P(), null, Zielgewicht.Traum, 1), "28 gegen 12, 27 und 35"); Ist.Wahr(!L.HaeltAbsprache(P(Wesen.Stur), null, Zielgewicht.Gross, .5), "Sture gehen weiter"); Ist.Wahr(L.HaeltAbsprache(P(Wesen.Treu | Wesen.Stur), P(), Zielgewicht.Traum, .5, leiterIstFreund: true), "Treue halten sich beim Freund immer daran");
    }

    [Pruefung("test")]
    public static void Schwache_Teams_kehren_meistens_um_und_sterben_nicht()
    {
        foreach (var f in Umkehrtouren.Alle)
        {
            const int n = 60; int unten = 0, tot = 0; Parallel.For(0, n, i => { var a = Umkehrtouren.Lauf(f, i, f.Schwach); if (a.Heil && !a.Oben) Interlocked.Increment(ref unten); if (a.Tote > 0) Interlocked.Increment(ref tot); });
            Console.WriteLine($"       {f.Tour.Name}, Stufe {f.Schwach}: {unten} von {n} umgekehrt, {tot} mit Toten"); Ist.Wahr(unten > n / 2, "die meisten kehren um"); Ist.Wahr(tot <= n * .08, "kaum einer stirbt");
        }
    }

    [Pruefung("test")]
    public static void Schnell_genug_und_ohne_Dateien()
    {
        using var k = KletterHilfe.Neu(9); Ist.Wahr(k.Betrete(Ort.Eiger).Ok, "Gegend"); k.BaueWelt(1966, 9); var g = k.Gelaende!; var tag = new DateTime(1966, 7, 20); while (!Wetter.GuterTag(k.Welt!.Wetter.Tag(k.Welt.Zone, 3900, DateOnly.FromDateTime(tag)))) tag = tag.AddDays(1);
        double Tag(int gruppen)
        {
            var t = k.NeueTour(new Tourverlauf { Gegend = Ort.Eiger, Beginn = DateOnly.FromDateTime(tag), Ausgangspunkt = 0 }); var auf = new[] { Nordwand, Westflanke, "ROUTE_EIGER_MITTELLEGI_RIDGE_EIGER_TRAVERSE" }.Select(r => Weg.Auf(g, g.Route(r)!, k.Unterwegs.Regeln, false, k.Welt.Jahr.Steht)).ToArray(); var ab = Weg.Auf(g, g.Route(Westflanke)!, k.Unterwegs.Regeln, true, k.Welt.Jahr.Steht); var uhr = Stopwatch.StartNew();
            for (int i = 0; i < gruppen; i++)
            {
                var gr = new Berggruppe { Auf = auf[i % 3], Ab = ab, Beginn = tag.AddHours(4 + i % 3) };
                for (int j = 0; j < 2; j++) { var p = k.NeuerKletterer(new Vorlage(Schwerpunkt.EisMixed, (Vorlagenstufe)(5 + i % 4)), 1966).Fertig(k.Kartei, k.Wuerfel); var m = k.Mitglied(p.Nummer, Ausstattung.Neueste(k.Welt.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack"), 7.5); m.Ziel = Zielgewicht.Gross; gr.Leute.Add(m); }
                t.Beginne(gr);
            }
            while (t.Gruppen.Any(x => x.Stand == Gruppenstand.Unterwegs && x.Jetzt < tag.AddHours(28)) && t.Schritt()) { }
            return uhr.Elapsed.TotalSeconds;
        }
        Tag(2); long gelesen = Dateizugriff.Gelesen, geschrieben = Dateizugriff.Geschrieben; double a = Tag(10), b = Tag(50);
        Console.WriteLine($"       ein Tag am Eiger mit 20 Leuten {a:0.00} s, mit 100 Leuten {b:0.00} s"); Ist.Gleich(gelesen, Dateizugriff.Gelesen, "keine Datei gelesen"); Ist.Gleich(geschrieben, Dateizugriff.Geschrieben, "keine Datei geschrieben"); Ist.Wahr(b < a * 5 * 2 + .3, "die Zeit wächst nur mit der Zahl der Leute"); Ist.Wahr(b < 10, "100 Leute unter 10 s");
    }
}
