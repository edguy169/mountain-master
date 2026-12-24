using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Welt;

namespace MountainMaster.Tests.Leiten;

/// <summary>Anmarsch und Rückmarsch Tag für Tag (P74, P78, P171, P184).</summary>
public static class MarschTests
{
    private static Spielkern Am(long saat = 1) { var k = KletterHilfe.Neu(saat); if (!k.Betrete(Ort.Eiger).Ok) throw new InvalidOperationException("Gegend"); k.BaueWelt(1963, saat); return k; }
    public static List<Mitglied> Leute(Spielkern k, int zahl, int spieler = -1, int koennen = 6)
    {
        var l = new List<Mitglied>(); for (int i = 0; i < zahl; i++) { var kl = k.NeuerKletterer(new Vorlage(Schwerpunkt.Hoehe, Vorlagenstufe.SehrGut), 1963).Fertig(k.Kartei, k.Wuerfel); for (int f = 0; f < 10; f++) kl[(Faehigkeit)f] = koennen; var m = k.Mitglied(kl.Nummer, Ausstattung.Neueste(k.Welt!.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack"), 6); l.Add(new Mitglied(m.Geher, m.Wesen) { Blick = m.Blick, Karte = m.Karte, Ziel = Zielgewicht.Gross, Spieler = i == spieler, Vertraut = m.Vertraut, Mag = m.Mag }); }
        return l;
    }

    /// <summary>1963 zu Fuß ab Kathmandu meist vier Wochen, zum K2 weniger als drei, mit zwei bis drei Zwischenfällen. Niemand kommt halb tot an, denn wer Kopfweh hat, macht Pause.</summary>
    [Pruefung("test")]
    public static void So_lange_dauert_der_Anmarsch()
    {
        foreach (var (name, traeger, von, bis) in new[] { ("Everest Süd", 200, 23, 33), ("K2", 150, 15, 24) })
        {
            using var k = Am(); var weg = k.Marschregeln.Weg(name, 1963, unruhig: name == "K2")!; var tage = new List<int>(); var was = new Dictionary<Marschereignis, int>(); int tot = 0, spaeter = 0; double krank = 0, energie = 0, angepasst = 0; const int n = 40;
            for (int i = 0; i < n; i++)
            {
                k.Kartei.Leeren(); k.VergissKoerper(); var l = Leute(k, 8); var m = k.BeginneAnmarsch(weg, l, l[0].Nummer, new DateOnly(1963, 2, 20).AddDays(i), traeger, 8 * 60); int geplant = m.Ankunft.DayNumber - m.Beginn.DayNumber; while (!m.Angekommen && m.TagNr < 90) k.MarschTag(); Ist.Wahr(m.Angekommen, "sie kommen an"); tage.Add(m.TagNr);
                foreach (var x in m.Meldungen.Where(x => x.Was != Marschereignis.Angekommen)) was[x.Was] = was.GetValueOrDefault(x.Was) + 1; tot += l.Count(x => !x.Lebt); spaeter += m.Leute.Count(x => x.M.Lebt && !x.Dabei); krank += l.Average(x => x.Koerper.Hoehenkrankheit); energie += l.Average(x => x.Koerper.Energie); angepasst += l.Average(x => x.Koerper.Anpassung); Ist.Wahr(m.TagNr >= weg.Gehtage * .9, $"in {m.TagNr} statt {geplant} Tagen, schneller als die Gehtage geht es kaum");
            }
            tage.Sort(); Console.WriteLine($"       {name}: {weg.Gehtage:0} Gehtage, unterwegs {tage[n / 10]} bis {tage[n * 9 / 10]}, Mitte {tage[n / 2]} Tage; je Marsch {was.Values.Sum() / (double)n:0.0} Zwischenfälle ({string.Join(", ", was.OrderByDescending(x => x.Value).Select(x => $"{x.Key} {x.Value / (double)n:0.0}"))}); gestorben {tot}, kommen nach {spaeter}, höhenkrank im Schnitt {krank / n:0}, Energie {energie / n:0}, angepasst auf {angepasst / n:0} m von {weg.Hoehe:0}");
            Ist.Wahr(tage[n / 2] >= von && tage[n / 2] <= bis, $"{name}: Mitte {tage[n / 2]} Tage"); Ist.Wahr(tot <= 3, $"{tot} von {n * 8} gestorben"); Ist.Wahr(energie / n > 60 && krank / n < 24, "sie kommen in guter Verfassung an");
        }
    }

    /// <summary>Kleine Gruppen ohne Träger sind schneller, Ruhetage hängen am Leiter, und ein Weg, den es in dem Jahr noch nicht gibt, fehlt.</summary>
    [Pruefung]
    public static void Wege_und_Ruhetage()
    {
        var r = MarschProbe.Regeln.Value; var w = r.Weg("Everest Süd", 1963)!; Ist.Wahr(r.Gehtage(w, 4, 7, 0) < w.Gehtage, "kleine, fitte Gruppen"); Ist.Gleich(w.Gehtage, r.Gehtage(w, 8, 7, 200), "große nicht"); int knapp = r.Ruhetage(w, Reserve.Knapp), normal = r.Ruhetage(w, Reserve.Normal), viel = r.Ruhetage(w, Reserve.MitSpielraum); Ist.Wahr(knapp < normal && normal < viel, $"{knapp} {normal} {viel} Ruhetage");
        Ist.Wahr(r.Weg("Everest Süd", 1975, true)!.Gehtage < w.Gehtage / 2, "ab Lukla ist es viel kürzer"); Ist.Wahr(r.Weg("Gibt es nicht", 1963) is null, "unbekannt"); Ist.Gleich(34, r.Traeger(1000), "1.000 kg zu je 30 kg");
    }

    /// <summary>Leitet der Spieler, wird er gefragt, jede Antwort geht, und nach dem Laden geht es genau gleich weiter, auch mitten in einer Frage.</summary>
    [Pruefung("test")]
    public static void Fragen_und_speichern()
    {
        var gefragt = new Dictionary<Marschereignis, int>(); int gleich = 0;
        for (int i = 0; i < 7; i++)
        {
            using var k = Am(i + 3); var l = Leute(k, 6, spieler: 0, koennen: 4); var m = k.BeginneAnmarsch(k.Marschregeln.Weg("K2", 1963, unruhig: true)!, l, l[0].Nummer, new DateOnly(1963, 5, 1), 150, 6 * 60); int n = 0;
            while (!m.Angekommen && n++ < 200)
            {
                if (m.Frage is { } f) { gefragt[f.Was] = gefragt.GetValueOrDefault(f.Was) + 1; if (gleich < 3) { Gleich_weiter(k, i); gleich++; } k.BeantworteMarschfrage(f.Wahlen[(n + i) % f.Wahlen.Count]); } else k.MarschBisEtwasPassiert();
            }
            Ist.Wahr(m.Angekommen, "sie kommen an");
        }
        Console.WriteLine($"       gefragt: {string.Join(", ", gefragt.Select(x => $"{x.Key} {x.Value}"))}"); Ist.Wahr(gefragt.Count >= 3, "verschiedene Fragen"); Ist.Gleich(3, gleich, "dreimal gespeichert");

        static void Gleich_weiter(Spielkern k, int i)
        {
            string text = JsonSerializer.Serialize(k.Speicherstand()); Spielkern Neu() { var b = KletterHilfe.Neu(1); b.Uebernehme(JsonSerializer.Deserialize<Spielstand>(text)!); return b; } using var a = Neu(); using var b = Neu(); Ist.Gleich(text, JsonSerializer.Serialize(a.Speicherstand()), "geladen und wieder gespeichert ist dasselbe");
            string Weiter(Spielkern q) { int n = 0; while (!q.Marsch!.Angekommen && n++ < 200) { if (q.Marsch.Frage is { } f) q.BeantworteMarschfrage(f.Wahlen[0]); else q.MarschTag(); } return JsonSerializer.Serialize(q.Speicherstand()); } Ist.Gleich(Weiter(a), Weiter(b), "beide gehen gleich weiter");
        }
    }
}
