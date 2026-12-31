using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Tests.Eichen;
using MountainMaster.Tests.Szenen;

namespace MountainMaster.Tests.Entscheiden;

/// <summary>EICHEN-D, Punkt 8 und 9: Wie lange es bis oben dauert, mit Nächten, und was am Knopf steht.</summary>
public static class ZeitBisObenTests
{
    /// <summary>Im Mittel liegen die geschätzten Nächte höchstens eine neben dem, was das Team dann wirklich braucht.</summary>
    [Pruefung]
    public static void Die_geschaetzten_Naechte_stimmen_auf_eine_genau()
    {
        using var haupt = KletterHilfe.Neu(1); foreach (var b in Messberge.Alle("nose,nordwand7,nordwand8,mittellegi"))
        {
            var n = Bergmessung.Miss(haupt, b, 300).SelectMany(t => t.Naechte).ToArray(); double daneben = n.Average(q => Math.Abs(q.Geschaetzt - q.Gebraucht)); Console.WriteLine($"       {b.Name}: {n.Length} mal geschätzt, im Mittel {n.Average(q => q.Geschaetzt):0.0} Nächte, gebraucht {n.Average(q => q.Gebraucht):0.0}, daneben {daneben:0.00}");
            Ist.Wahr(daneben <= 1, $"{b.Name}: {daneben:0.00} Nächte daneben");
        }
    }

    /// <summary>Dasselbe für den Spieler an The Nose. Am Knopf steht nur der Schritt, darüber einmal die Zeit bis oben, und nach dem Laden dasselbe.</summary>
    [Pruefung]
    public static void Am_Knopf_steht_der_Schritt_und_darueber_die_Zeit_bis_oben()
    {
        if (Ort.Karte(Ort.Yosemite) is null) throw new PruefungFaelltAus("die Karte von Yosemite ist hier nicht da"); var fehler = new List<double>(); int pendel = 0, oben = 0;
        for (int saat = 1; saat <= 6; saat++)
        {
            using var k = Szenentouren.Kern(Szenentouren.Alle[0], saat, Spielweise.Selbst); var gesagt = new List<(DateTime Wann, int Naechte)>(); var T = k.Texte;
            Szenentouren.Lauf(k, null, s =>
            {
                if (s.Wahlen.All(w => !w.Geht) || k.Bergtour?.Frage is not { } f) return; foreach (var w in s.Wahlen.Where(w => w.Geht && w.Art != Was.Umkehren && w.Dauer is not null)) Ist.Wahr(w.Dauer!.Schluessel.StartsWith("szene.schritt_", StringComparison.Ordinal), "am Knopf steht nur dieser Schritt, nicht " + T.Hole(w.Dauer));
                if (f.Moeglich.Any(m => m.ZumZiel && m.Stunden > .5)) Ist.Wahr(s.BisZiel is not null, "über den Möglichkeiten steht die ganze Zeit"); Ist.Gleich(s.BisZiel is { } z ? T.Hole(z) : "", k.Szenen!.Offen!.BisZiel is { } y ? T.Hole(y) : "", "eine Szene, eine Zeit");
                foreach (var w in s.Wahlen.Where(w => w.Was == "szene.wahl_pendeln")) { pendel++; double h = f.Moeglich[w.Nr].Schritt; Ist.Wahr(h is > 0 and < 1.01, $"hinüberpendeln dauert {h:0.0} Stunden"); Ist.Wahr(w.Dauer!.Schluessel is "szene.schritt_minuten" or "szene.schritt_stunde", "in Minuten"); }
                if (!f.Gruppe.Abwaerts && f.Moeglich.FirstOrDefault(m => m.ZumZiel && m.Art is Was.Weiter or Was.Haken) is { } q) gesagt.Add((f.Gruppe.Jetzt, q.Naechte));
            });
            if (k.Bergtour is not { } t || t.Gruppen.Min(g => g.ObenUm) is not { } um) continue; oben++;
            foreach (var (wann, n) in gesagt.Where(x => x.Wann < um)) fehler.Add(Math.Abs(n - t.Verlauf.Rasten.Where(r => r.Biwak).Select(r => (Von: r.Von.ToDateTime(TimeOnly.MinValue).AddHours(r.VonUhr), Bis: r.Bis.ToDateTime(TimeOnly.MinValue).AddHours(r.BisUhr))).Where(r => r.Bis > r.Von.AddHours(1) && r.Bis > wann.AddHours(2) && r.Von < um).Select(r => r.Von.AddHours(-12).Date).Distinct().Count()));
        }
        Console.WriteLine($"       {oben} von 6 Touren oben, {fehler.Count} mal geschätzt, im Mittel {fehler.DefaultIfEmpty(0).Average():0.00} Nächte daneben, {pendel} mal am Pendel gefragt"); Ist.Wahr(oben > 0 && fehler.Average() <= 1, $"{fehler.DefaultIfEmpty(9).Average():0.00} Nächte daneben"); Ist.Wahr(pendel > 0, "am Pendel wurde gefragt");
    }

    /// <summary>Reicht das Essen nicht für die geschätzte Zeit, warnt die eigene Figur. Reicht es, sagt sie nichts dazu. Der Hinweis geht auch durch den Spielstand.</summary>
    [Pruefung]
    public static void Reicht_das_Essen_nicht_warnt_die_eigene_Figur()
    {
        if (Ort.Karte(Ort.Yosemite) is null) throw new PruefungFaelltAus("die Karte von Yosemite ist hier nicht da");
        foreach (var (essen, warnt) in new[] { (12.0, false), (1.0, true) })
        {
            using var k = Szenentouren.Kern(Szenentouren.Alle[0] with { Rationen = essen }, 1, Spielweise.Selbst); int ja = 0, nein = 0, n = 0; var f = k.Szenen!; while (n++ < 6 && f.Weiter() is { } s) { if (k.Bergtour!.Gruppen[0].Abwaerts) break; foreach (var w in s.Wahlen.Where(w => w.Geht)) { if (w.EssenFehlt) ja++; else nein++; Ist.Wahr(!(w.EssenFehlt && w.Art == Was.Umkehren), "beim Umkehren braucht es den Satz nicht"); } if (s.Wahlen.Any(w => w.Geht)) f.Waehle(Szenentouren.Rat(s)); }
            Ist.Wahr(warnt ? ja > 0 : ja == 0 && nein > 0, $"Essen für {essen:0} Tage: {ja} mal gewarnt, {nein} mal nicht");
        }
        var x = new Szenenwahl2().Rund(); Ist.Wahr(x, "gespeichert und geladen bleibt der Hinweis");
    }
    private sealed class Szenenwahl2 { public bool Rund() { var a = new Kern.Szenen.Szenenwahl(1, Was.Weiter, "entscheiden.was_weiter", null, null, EssenFehlt: true); var t = typeof(Kern.Szenen.Szenenwahl); var alle = (System.Reflection.BindingFlags)(-1); return ((Kern.Szenen.Szenenwahl)t.GetMethod("Laden", alle)!.Invoke(null, new[] { t.GetMethod("Speichern", alle)!.Invoke(a, null) })!).EssenFehlt; } }
}
