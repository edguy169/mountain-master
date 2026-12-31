using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;
using Linie = MountainMaster.Kern.Linien.Linie;

namespace MountainMaster.Tests.Entscheiden;

/// <summary>S4.5c: Touren auf Routen, die in der Wand enden (P340). Hinauf, abseilen, unten, und der Wert stimmt.</summary>
public static class WandendeTourTests
{
    private const string Pfeiler = "ROUTE_MIDDLE_CATHEDRAL_ROCK_CENTRAL_PILLAR_OF_FRENZY", Gold = "ROUTE_JEBEL_RUM_GOLDFINGER";

    /// <summary>Zwei Leute gehen an einem guten Tag los, so wie es das Spiel macht. Der Abstieg ist mit Absicht der falsche, die Tour muss ihn selbst setzen.</summary>
    private static Bergtour Los(Spielkern k, Weg auf, int monat, int stufe = 6)
    {
        var tag = new DateTime(k.Welt!.Jahr.Jahr, monat, 10); double hoch = k.Gelaende!.Z[auf.Stellen[^1].FeldBis]; while (!Wetter.GuterTag(k.Welt.Wetter.Tag(k.Welt.Zone, hoch, DateOnly.FromDateTime(tag)))) tag = tag.AddDays(1);
        var t = k.NeueTour(new Tourverlauf { Gegend = k.Gelaende.Ordner, Beginn = DateOnly.FromDateTime(tag), BeginnUhr = 7, Ausgangspunkt = auf.Stellen[0].FeldVon }); var gr = new Berggruppe { Auf = auf, Ab = auf, Beginn = tag.AddHours(7) };
        for (int i = 0; i < 2; i++)
        {
            var p = k.NeuerKletterer(new Vorlage(Schwerpunkt.FelsBigWall, (Vorlagenstufe)stufe), k.Welt.Jahr.Jahr).Fertig(k.Kartei, k.Wuerfel);
            var m = k.Mitglied(p.Nummer, Ausstattung.Neueste(k.Welt.Jahr, Teil.Seil, Teil.Helm, Teil.Felssicherung, "biwaksack"), 5); m.Karte!.Lerne(auf.Stellen.SelectMany(s => s.Glieder).Select(x => x.Feld), 3); m.Ziel = Zielgewicht.Gross; m.Rationen = 2; gr.Leute.Add(m);
        }
        t.Beginne(gr); return t;
    }
    private static void Lauf(Bergtour t) { int n = 0; while (t.Schritt()) Ist.Wahr(++n < 2000, "hört nicht auf"); }

    private static void Durch(Bergtour t, Weg auf, string ziel, bool geladen = false)
    {
        var g = t.Gruppen.Single(); var v = t.Verlauf; Ist.Gleich(ziel, v.Ziellinie, "das geplante Ende steht im Verlauf"); Ist.Wahr(g.Stand == Gruppenstand.Unten && g.WarOben && g.Lebende.Count() == 2, $"oben gewesen und heil unten ({g.Stand})");
        var ab = v.Stuecke.Where(s => s.Abwaerts).ToArray(); Ist.Wahr(ab.Length > 0 && ab.All(s => s.Art == Fortbewegung.Abseilen), "hinunter wird nur abgeseilt"); Ist.Gleich(auf.Stellen[0].FeldVon, ab[^1].Felder[^1], "bis zum Einstieg"); Ist.Wahr(ab.All(s => s.Leute.Length == 2), "alle beide"); Ist.Gleich(0, v.Gipfel.Count, "auf keinem Gipfel");
        if (geladen) return;                                                        // was vor dem Laden gemeldet wurde, hat die Anzeige schon
        var e = t.Ereignisse.Select(x => x.Kennung).ToArray(); Ist.Wahr(e.Contains("berg.route_zu_ende") && e.Contains("berg.abseilen") && e.Contains("berg.zurueck") && !e.Contains("berg.gipfel"), "die Meldungen passen: " + string.Join(" ", e));
    }

    /// <summary>Der erste gewürfelte Lauf, bei dem sie nicht umkehren. Umkehren ist erlaubt, aber nicht immer.</summary>
    private static (Spielkern K, Bergtour T, int Umgekehrt) BisOben(Func<int, Spielkern> kern, Func<Spielkern, Weg> weg, int monat)
    {
        for (int i = 0; i < 10; i++) { var k = kern(i + 1); var t = Los(k, weg(k), monat); Lauf(t); if (t.Gruppen.Count == 1 && t.Gruppen[0].WarOben && t.Gruppen[0].Lebende.Count() == 2) return (k, t, i); k.Dispose(); }
        throw new PruefungFehlt("in zehn Versuchen kam niemand hinauf");
    }
    private static Spielkern Yosemite(long saat, int jahr) { var k = KletterHilfe.Neu(saat); Ist.Wahr(k.Betrete(Ort.Yosemite).Ok, "Gegend"); k.BaueWelt(jahr, saat); return k; }

    [Pruefung]
    public static void Eine_ganze_Tour_zu_zweit_am_Goldfinger()
    {
        string wurzel = Ort.MitKarte(Ort.WadiRum);
        try
        {
            Spielkern Kern(int saat) { var k = new Spielkern(wurzel, saat); k.Starte(); var b = k.Betrete(Ort.WadiRum); Ist.Wahr(b.Ok, "Wadi Rum lädt: " + b); k.BaueWelt(1985, saat); return k; }
            Weg Auf(Spielkern k) => Weg.Auf(k.Gelaende!, k.Gelaende!.Route(Gold)!, k.Unterwegs.Regeln, false, k.Welt!.Jahr.Steht);
            var (k, t, um) = BisOben(Kern, Auf, 4); using var _ = k; Durch(t, t.Gruppen[0].Auf, Gold);
            var w = k.Tourwertung.Rechne(t.Verlauf); var g = w.Leute[0].Leistungen.Single().Gipfel.Single(); Ist.Wahr(g.Weg == Gold && g.NeueRoute && g.InDerWand && Math.Abs(g.Hoehenmeter - 108) < 1, "1985 ist Goldfinger neu, 108 m ohne Gipfel"); Ist.Gleich(2, w.Leute.Count(l => l.Ansehen > 0), "beide bekommen etwas dafür");
            Console.WriteLine($"       Goldfinger zu zweit: {(t.Gruppen[0].Jetzt - t.Gruppen[0].Beginn).TotalHours:0.0} Stunden, davon hinauf {(t.Gruppen[0].ObenUm!.Value - t.Gruppen[0].Beginn).TotalHours:0.0}, {(g.Frei ? "frei" : "mit Haken")}, Stufe {g.Stufe}, Wert {w.Leute[0].Ansehen:0}, {um} mal vorher umgekehrt");
        }
        finally { Ort.Aufraeumen(wurzel); }
    }

    [Pruefung]
    public static void Central_Pillar_of_Frenzy_und_Speichern_beim_Abseilen()
    {
        Weg Auf(Spielkern k) => Weg.Auf(k.Gelaende!, k.Gelaende!.Route(Pfeiler)!, k.Unterwegs.Regeln, false, k.Welt!.Jahr.Steht);
        var (k, t, um) = BisOben(s => Yosemite(s, 1975), Auf, 6); using (k) Durch(t, t.Gruppen[0].Auf, Pfeiler);
        // Dieselbe Tour noch einmal, gespeichert mitten im Abseilen
        using var a = Yosemite(um + 1, 1975); var ta = Los(a, Auf(a), 6); while (!ta.Gruppen[0].Abwaerts) ta.Schritt(); ta.Schritt(); string text = JsonSerializer.Serialize(a.Speicherstand());
        using var b = KletterHilfe.Neu(1); b.Betrete(Ort.Yosemite); b.Uebernehme(JsonSerializer.Deserialize<Spielstand>(text)!); Ist.Gleich(text, JsonSerializer.Serialize(b.Speicherstand()), "geladen und wieder gespeichert ist dasselbe"); Lauf(ta); Lauf(b.Bergtour!); Ist.Gleich(ta.Verlauf.Speichern().ToJsonString(), b.Bergtour!.Verlauf.Speichern().ToJsonString(), "und es geht genauso weiter"); Durch(b.Bergtour, b.Bergtour.Gruppen[0].Auf, Pfeiler, true);
    }

    [Pruefung]
    public static void Die_eigene_Linie_steht_im_Linienbuch_und_Umplanen_aendert_das_Ziel_nicht()
    {
        // Das untere Stück einer Route, die es 1963 noch nicht gab
        int[] Felder(Spielkern k) { var r = k.Gelaende!.Route(Pfeiler)!; return r.Felder[..^1]; }
        Weg Auf(Spielkern k) => Weg.Ueber(k.Gelaende!, Felder(k), k.Unterwegs.Regeln, k.Welt!.Jahr.Steht);
        var (k, t, _) = BisOben(s => Yosemite(s, 1963), Auf, 6); using (k)
        {
            string id = t.Verlauf.Ziellinie!; Ist.Folge(Felder(k), k.Linienbuch.Finde(id)!.Felder, "die Linie steht im Linienbuch, auch wenn sie noch keine Kennung hatte"); Durch(t, t.Gruppen[0].Auf, id);
            Ist.Wahr(k.Tourwertung.Rechne(t.Verlauf).Leute[0].Leistungen.Single().Gipfel.Single() is { NeueRoute: true, InDerWand: true }, "und zählt als neue Route");
        }
        // Unterwegs auf eine andere Linie umgeplant: Das Ziel vom Losgehen bleibt
        using var u = Yosemite(3, 1975); var nose = u.Gelaende!.Route("ROUTE_EL_CAPITAN_THE_NOSE")!; var tu = Los(u, Weg.Auf(u.Gelaende, nose, u.Unterwegs.Regeln, false, u.Welt!.Jahr.Steht), 6); var g = tu.Gruppen[0]; g.Auf = Weg.Ueber(u.Gelaende, nose.Felder[..20], u.Unterwegs.Regeln, null, "linie|anders"); Ist.Gleich(nose.Id, tu.Verlauf.Ziellinie, "umgeplant wird nur der Weg");
        var zwei = new Berggruppe { Auf = Weg.Auf(u.Gelaende, u.Gelaende.Route(Pfeiler)!, u.Unterwegs.Regeln), Ab = g.Ab, Beginn = g.Beginn }; zwei.Leute.Add(u.Mitglied(u.NeuerKletterer(new Vorlage(Schwerpunkt.FelsBigWall, Vorlagenstufe.SehrGut), 1975).Fertig(u.Kartei, u.Wuerfel).Nummer, Ausstattung.Neueste(u.Welt.Jahr, Teil.Seil, Teil.Felssicherung), 5)); tu.Beginne(zwei); Ist.Gleich(nose.Id, tu.Verlauf.Ziellinie, "auch eine zweite Gruppe ändert es nicht");
    }
}
