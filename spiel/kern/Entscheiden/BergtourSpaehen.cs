using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Entscheiden;

/// <summary>Wie sie sich den Berg ansehen (P168, P221).</summary>
public enum Spaehart : byte
{
    /// <summary>Einen Tag mit dem Fernglas: was man von dort sieht, ist danach ziemlich sicher.</summary>
    Fernglas,
    /// <summary>Mehrere Tage zuschauen, wie oft etwas abgeht.</summary>
    Zuschauen,
}
public enum Spaehgrund : byte { Geht, NichtUnterwegs, KeinPlatz, KeinEssen, NichtsNeues }

// Auf jeder Tour kann man bleiben, wo man ist, und den Berg beobachten (P104, P168, P221)
public sealed partial class Bergtour
{
    /// <summary>Weiß einer zu wenig über den Weg, schaut er erst. Wird für Gruppen ohne den Spieler gefragt, bevor sie losgehen.</summary>
    public Action<Bergtour, Berggruppe>? SchautErst { get; set; }

    /// <summary>Kann diese Gruppe hier bleiben und schauen? Am Ausgangspunkt immer, unterwegs nur an einem sicheren Schlafplatz und mit Essen für den Tag danach.</summary>
    public Spaehgrund KannSpaehen(Berggruppe g, Spaehart art = Spaehart.Fernglas)
    {
        var leute = g.Lebende.ToList(); if (g.Stand != Gruppenstand.Unterwegs || leute.Count == 0) return Spaehgrund.NichtUnterwegs;
        if (leute.All(l => l.Karte is null) || art == Spaehart.Zuschauen && NochTage(g) <= 0) return Spaehgrund.NichtsNeues; if (Unten(g)) return Spaehgrund.Geht;
        return leute.Min(l => l.Rationen) < 2 ? Spaehgrund.KeinEssen : V.SichererPlatz(leute, g.Feld, g.Zelt, g.Jetzt) ? Spaehgrund.Geht : Spaehgrund.KeinPlatz;
    }
    /// <summary>Noch am Ausgangspunkt einer Tour, nicht in einem Hochlager, von dem aus eine Gruppe der Expedition losgeht.</summary>
    private static bool Zuhause(Berggruppe g) => Unten(g) && !g.Gipfeltag && !g.NurHin;
    private static bool Unten(Berggruppe g) => g.Stelle == 0 && !g.Abwaerts;
    /// <summary>So lange bringt das Zuschauen von hier aus noch etwas, höchstens 14 Tage je Platz.</summary>
    private int NochTage(Berggruppe g) => _welt.Regeln.ZuschauenBis - g.Lebende.Select(l => l.Karte?.Zugeschaut(g.Feld) ?? 0).DefaultIfEmpty(0).Max();

    /// <summary>
    /// Sie bleiben so viele Tage hier und schauen, jeder trägt es in seine eigene Karte ein. Danach ist Morgen, und sie überlegen neu. Gibt, wie viele Tage es waren und an wie vielen davon man etwas sah.
    /// ANNAHME: Am Ausgangspunkt isst man, was unten liegt, und nicht aus dem Rucksack, und man schläft wie im Basislager einer Expedition.
    /// </summary>
    public (int Tage, int Klar) Spaehe(Berggruppe g, Spaehart art = Spaehart.Fernglas, int tage = 1)
    {
        if (KannSpaehen(g, art) != Spaehgrund.Geht) return (0, 0); tage = Math.Clamp(tage, 1, art == Spaehart.Zuschauen ? NochTage(g) : _welt.Regeln.ZuschauenBis); bool unten = Unten(g); int n = 0, klar = 0; var seit = g.Jetzt.Date;
        if (Frage?.Gruppe == g) Frage = null;
        for (; n < tage; n++)
        {
            if (g.Jetzt.Hour >= 12 && n == 0) BisMorgen(g); var leute = g.Lebende.ToList(); if (leute.Count == 0 || !unten && leute.Min(l => l.Rationen) < 1) break; int feld = g.Feld; var tag = DateOnly.FromDateTime(g.Jetzt); bool frei = _welt.Wetter.FreieSicht(_welt.Zone, _g.Z[feld], tag, 12); if (frei) klar++;
            foreach (var l in leute) if (l.Karte is { } k) { if (art == Spaehart.Fernglas) _welt.Lernen.Fernglas(k, l.Blick, feld, Wetter.TagNr(tag), frei); else _welt.Lernen.Zuschauen(k, feld, 1, frei); }
            if (frei) Melde(g, "berg.fernglas").Mit(("tage", n + 1)); BisMorgen(g);
        }
        if (unten) Verlauf.Geschaut += (g.Jetzt.Date - seit).Days; g.KartenNeu = true; g.NeuEntscheiden = true; g.Anlass = g.Abwaerts ? Lagenart.Abstieg : Lagenart.NeueStelle; g.GefragtAn = -1; g.LetztesWetter = Vorausschau.Grob(V.Lage(g.Feld, g.Jetzt)); V.Vergiss(); if (g.Lebende.Any()) SetzeUmkehrzeit(g); Speichert?.Invoke(); return (n, klar);
    }
    /// <summary>Sie warten am Ausgangspunkt, etwa bis zwei von ihnen von einer Erkundung zurück sind.</summary>
    public void WarteUnten(Berggruppe g, int tage) { if (!Unten(g)) return; for (int i = 0; i < tage && g.Lebende.Any(); i++) BisMorgen(g); if (g.Lebende.Any()) SetzeUmkehrzeit(g); }
    /// <summary>Am Ausgangspunkt bis zu dieser Stunde desselben Tages weiterschlafen. Dann gilt das als Aufbruch.</summary>
    public void WarteBis(Berggruppe g, int stunde) { if (!Unten(g) || g.Jetzt.Hour >= stunde) return; var um = g.Jetzt.Date.AddHours(stunde); Ruhe(g, (um - g.Jetzt).TotalHours, true, true); g.Jetzt = um; SetzeUmkehrzeit(g); }
    /// <summary>Am Berg schlafen sie, bis es hell wird. Unten stehen sie auf, wenn es Zeit zum Aufbrechen ist (P176): vor langen Touren in der Nacht, sonst um 7 Uhr, Undisziplinierte eine halbe Stunde später.</summary>
    private DateTime Morgen(Berggruppe g, DateTime tag) => Unten(g) ? tag.Date.AddHours(Math.Min(7.5, g.Beginn.TimeOfDay.TotalHours)) : V.Hell(tag.Date.AddHours(12)).Von;
    private void BisMorgen(Berggruppe g)
    {
        var morgen = Morgen(g, g.Jetzt.Date.AddDays(1)); Ruhe(g, Math.Max(1, (morgen - g.Jetzt).TotalHours), true, Unten(g));
        if (Math.Abs((morgen - g.Jetzt).TotalMinutes) < 1) g.Jetzt = morgen;          // das Schlafen rechnet auf eine halbe Minute genau, sonst stünde die Uhr auf 6:59
    }
}
