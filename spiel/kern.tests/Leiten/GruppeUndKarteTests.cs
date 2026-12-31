using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using Linie = MountainMaster.Kern.Linien.Linie;

namespace MountainMaster.Tests.Leiten;

/// <summary>S4.2 auf der echten Karte vom Eiger: zusammen planen ohne Chef, eine Expedition planen und führen, der Spieler Feld für Feld, speichern und laden.</summary>
public static class GruppeUndKarteTests
{
    private static readonly DateOnly Tag = new(1966, 7, 10);
    private static Spielkern Am(long saat = 1) { var k = KletterHilfe.Neu(saat); if (!k.Betrete(Ort.Eiger).Ok) throw new InvalidOperationException("Gegend"); k.BaueWelt(1966, saat); return k; }
    private static List<Mitglied> Leute(Spielkern k, int zahl, int stufe, int spieler = -1, bool kennt = false, Zielgewicht ziel = Zielgewicht.Gross)
    {
        var l = new List<Mitglied>(); int i = -1; foreach (var kl in k.Zufallsteam(k.Gelaende!.Routen.First(r => r.Name.Contains("Westflanke") || r.Name.Contains("West Flank")).Id, zahl, 1966, (Vorlagenstufe)stufe))
        {
            i++; k.Koerperregeln.BeginneTour(k.Koerper(kl.Nummer), k.Wuerfel, Tag, 2300); var a = Ausstattung.Neueste(k.Welt!.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack");
            var m = Mitglied.Von(k.Geher(kl.Nummer, a, 6), k.Eigenschaften, k.Welt); l.Add(new Mitglied(m.Geher, m.Wesen) { Blick = m.Blick, Karte = m.Karte, Ziel = ziel, Spieler = i == spieler }); if (kennt) l[^1].Karte!.Lerne(Enumerable.Range(0, k.Gelaende!.N), 3);
        }
        return l;
    }

    private const string Guggi = "ROUTE_JUNGFRAU_GUGGI_ROUTE", Heckmair = "ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE", Westflanke = "ROUTE_EIGER_WEST_FLANK";

    /// <summary>Ohne Chef (P179, P182): Jeder bringt ein, was er findet, erklärt es, und jeder schätzt alles selbst. Nur einer kennt den Berg gut.</summary>
    [Pruefung("test")]
    public static void Zusammen_planen_ohne_Chef()
    {
        foreach (var (stufe, wer) in new[] { (4, "Amateure"), (6, "sehr gute") })
        {
            using var k = Am(); var l = Leute(k, 4, stufe); l[2].Karte!.Lerne(Enumerable.Range(0, k.Gelaende!.N), 3); var nw = k.Gelaende.Route(Heckmair)!; var idee = k.Linienplaner.Vorschlaege(l[2].Karte!, MountainMaster.Kern.Linien.Plankopf.Von(l[2].Wer, k.Eigenschaften), new[] { nw.Felder[0] }, new[] { nw.Felder[^1] }, wieviele: 1)[0].Linie; if (stufe == 4) idee = Linie.Aus(nw); int f = idee.Felder.FirstOrDefault(x => l[0].Karte!.Schwierigkeit(x) < Wissensstufe.ZiemlichSicher, -1); Console.WriteLine($"       von der Idee ist dem Ersten {idee.AnteilUnbekannt(l[0].Karte!):P0} unbekannt"); var vorher = f < 0 ? default : l[0].Karte!.Schwierigkeit(f);
            var uhr = System.Diagnostics.Stopwatch.StartNew(); var e = k.Gruppenplan.Plane(l, 2, idee, new[] { idee.Start }, new[] { idee.Ziel }, Tag.ToDateTime(new TimeOnly(9, 0))); double t = uhr.Elapsed.TotalSeconds;
            Console.WriteLine($"       {wer}: plant {e.Planer}, {e.Vorschlaege.Count} Wege von {string.Join(" ", e.Vorschlaege.Select(v => $"{v.Von} ({v.WieDieIdee:P0} wie die Idee)"))}, gewählt {e.Gewaehlt}, kommen {e.Kommt.Count}, sagen ab {e.SagtAb.Count}, Einwände {string.Join(" ", e.Einwaende.Select(x => x.Was))}, Anführer {e.Anfuehrer}, {t:0.00} s");
            for (int i = 0; i < 4; i++) Console.WriteLine($"         {i}: Grenze {e.Grenzen[i]:0}, " + string.Join(", ", e.Sicht[i].Select(m => $"{k.Entscheidung.Gefahr(l[i].Jetzt(Tag.ToDateTime(TimeOnly.MinValue)), m):0} ({m.Stunden:0} h, Summe {m.Summe:0.0}{(m.WegWeit ? ", unbekannt" : "")})")));
            if (f >= 0) Ist.Wahr(l[0].Karte!.Schwierigkeit(f) > vorher, "wer es nicht wusste, weiß jetzt mehr"); if (f >= 0) Ist.Wahr(l[0].Karte!.Schwierigkeit(f) < l[2].Karte!.Schwierigkeit(f), "aber unsicherer als der, der es erzählt hat"); Ist.Gleich(1.0, e.Vorschlaege[0].WieDieIdee, "die Idee steht vorn"); Ist.Wahr(e.Aufgaben is not null, "zu viert teilt man sich die Aufgaben"); Ist.Gleich(4, e.Kommt.Count + e.SagtAb.Count, "jeder kommt mit oder sagt ab"); Ist.Wahr(t < 20, "es dauert nicht zu lange");
            if (stufe == 4) Ist.Wahr(e.Einwaende.Count >= 3, "für Amateure ist die Nordwand nichts");
        }
    }

    /// <summary>Eine Expedition auf der echten Karte, Tag für Tag, dazu eine zu leichte Tour ohne Lager.</summary>
    [Pruefung("test")]
    public static void Expedition_auf_der_Karte()
    {
        foreach (var (route, zahl) in new[] { (Guggi, 8), (Guggi, 3), (Westflanke, 4) })
        {
            using var k = Am(); var l = Leute(k, zahl, 6, kennt: true); var linie = Linie.Aus(k.Gelaende!.Route(route)!); var ht = new HashSet<int>(); var uhr = System.Diagnostics.Stopwatch.StartNew(); var v = k.PlaneExpedition(l[0].Nummer, l, ht, linie, Tag); Ist.Wahr(v is not null, "es gibt einen Plan"); double tp = uhr.Elapsed.TotalSeconds;
            Console.WriteLine($"       {route} zu {zahl}: Lager {string.Join(" ", v!.Plan.Hoehen.Select(h => $"{h:0}"))}, {v.Plan.Kg:0} kg, Aufbau {v.Plan.Aufbau.Mitte:0} Tage, alles {v.Plan.Tage:0}, geplant in {tp:0.00} s; Etappen " + string.Join(" | ", Enumerable.Range(0, v.Karte.Lager.Length - 1).Select(i => v.Karte.Etappe(i, Tag, false)).Select(b => $"{b.Stunden:0.0} h hinauf, {b.StundenHinunter:0.0} hinunter, Wert {b.Schwerste}, Gefahr {b.Chance:P2}, tödlich {b.Tot:P0}, {b.Ursache}")));
            var x = k.BeginneExpedition(v, l, ht, l[0].Nummer, Tag, 30); long gelesen = Dateizugriff.Gelesen + Dateizugriff.Geschrieben; uhr.Restart(); while (x.Stand == Expeditionsstand.Laeuft) k.RechneTag(); double je = uhr.Elapsed.TotalSeconds / Math.Max(1, x.TagNr); Ist.Gleich(gelesen, Dateizugriff.Gelesen + Dateizugriff.Geschrieben, "keine Dateizugriffe");
            Console.WriteLine($"       {x.Stand} an Tag {x.TagNr}, oben {x.Oben.Count}, Tote {x.Leute.Count(y => !y.M.Lebt)}, {je:0.000} s je Tag; " + string.Join(" ", x.Ereignisse.GroupBy(y => y.Kennung[5..]).Select(g => $"{g.Key} {g.Count()}"))); Ist.Wahr(je < 2, "ein Tag ist schnell gerechnet");
        }
    }

    /// <summary>Der Spieler ist dabei: Seine Etappen laufen Feld für Feld, der Rest in Etappen. Mitten auf der Etappe speichern und laden ändert nichts.</summary>
    [Pruefung("test")]
    public static void Der_Spieler_geht_Feld_fuer_Feld()
    {
        using var k = Am(3); var l = Leute(k, 6, 6, spieler: 1, kennt: true); var linie = Linie.Aus(k.Gelaende!.Route(Guggi)!); var ht = new HashSet<int>(); var v = k.PlaneExpedition(l[0].Nummer, l, ht, linie, Tag)!; var x = k.BeginneExpedition(v, l, ht, l[0].Nummer, Tag, 25); int etappen = 0, gleich = 0; var uhr = System.Diagnostics.Stopwatch.StartNew();
        while (x.Stand == Expeditionsstand.Laeuft)
        {
            var a = x.Vorschlag(); var t = k.BeginneEtappe(a); if (t is not null) { t.Spielweise = Spielweise.Ueberspringen; etappen++; if (etappen is 2 or 5) { for (int i = 0; i < 5; i++) t.Schritt(); Pruefe(a); gleich++; } int n = 0; while (!t.Fertig && n++ < 500) { t.Laufe(); if (t.Frage is { } f) t.Antworte(f.Rat.Nr); } Ist.Wahr(t.Fertig, "die Etappe geht zu Ende"); }
            var ich = x.Leute.First(y => y.M.Spieler); int wo = ich.Wo; int tag = x.TagNr; k.RechneTag(a); if (t is not null) Console.WriteLine($"       Tag {tag + 1}: {a.First(q => q.Wer == ich.Nummer).Was} {wo} nach {a.First(q => q.Wer == ich.Nummer).Nach}, {string.Join(" ", t.Gruppen.Select(g => g.Stand))}, danach in Lager {ich.Wo}, Energie {ich.M.Koerper.Energie:0}");
        }
        Console.WriteLine($"       {x.Stand} an Tag {x.TagNr}, oben {x.Oben.Count}, Tote {x.Leute.Count(y => !y.M.Lebt)}, Etappen des Spielers {etappen}, {uhr.Elapsed.TotalSeconds:0.0} s"); Ist.Wahr(etappen > 0 && gleich > 0, "er war unterwegs");

        void Pruefe(IReadOnlyList<Tagesauftrag> a)
        {
            string text = JsonSerializer.Serialize(k.Speicherstand()); Spielkern Neu() { var b = KletterHilfe.Neu(1); b.Uebernehme(JsonSerializer.Deserialize<Spielstand>(text)!); return b; }
            using var b = Neu(); Ist.Gleich(text, JsonSerializer.Serialize(b.Speicherstand()), "geladen und wieder gespeichert ist dasselbe"); using var c = Neu(); string Weiter(Spielkern q) { int n = 0; while (!q.Bergtour!.Fertig && n++ < 500) { q.Bergtour.Laufe(); if (q.Bergtour.Frage is { } f) q.Bergtour.Antworte(f.Rat.Nr); } q.RechneTag(a); for (int i = 0; i < 3 && q.Expedition!.Stand == Expeditionsstand.Laeuft; i++) q.RechneTag(); return JsonSerializer.Serialize(q.Speicherstand()); }
            Ist.Gleich(Weiter(b), Weiter(c), "beide gehen gleich weiter"); Console.WriteLine($"       mitten in der Etappe gespeichert und geladen, {text.Length / 1024} KB");
        }
    }

    /// <summary>Die Linie wird unbrauchbar: Der Leiter findet auf seiner Karte eine andere und stellt um (P171, P225).</summary>
    [Pruefung("test")]
    public static void Eine_andere_Route()
    {
        using var k = Am(2); var l = Leute(k, 8, 6, kennt: true); var linie = Linie.Aus(k.Gelaende!.Route(Guggi)!); var ht = new HashSet<int>(); var x = k.BeginneExpedition(k.PlaneExpedition(l[0].Nummer, l, ht, linie, Tag)!, l, ht, l[0].Nummer, Tag, 40); for (int i = 0; i < 6; i++) k.RechneTag();
        var uhr = System.Diagnostics.Stopwatch.StartNew(); var r = x.AndereRoute!(x); Console.WriteLine($"       gesucht in {uhr.Elapsed.TotalSeconds:0.0} s: " + (r is null ? "keine" : $"Lager {string.Join(" ", r.Plan.Hoehen.Select(h => $"{h:0}"))}, Aufbau {r.Plan.Aufbau.Mitte:0} Tage, Gefahr {r.Gefahr:0}, mehr Tage {r.MehrTage}")); if (r is null) return;
        var alt = x.Lager.Select(y => y.Feld).ToArray(); x.Umstellen(r); Ist.Gleich(r.Plan.Lager.Count, x.Letztes, "so viele Lager wie im neuen Plan"); Ist.Wahr(x.Da.All(y => y.Wo <= x.Letztes && (y.Wo == 0 || x.Lager[y.Wo].Steht)), "jeder sitzt in einem Lager, das steht"); Ist.Gleich(alt[0], x.Lager[0].Feld, "das Basislager bleibt"); while (x.Stand == Expeditionsstand.Laeuft) k.RechneTag(); Console.WriteLine($"       danach {x.Stand} an Tag {x.TagNr}, oben {x.Oben.Count}");
    }
}
