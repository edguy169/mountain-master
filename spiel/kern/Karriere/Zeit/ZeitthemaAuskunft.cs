namespace MountainMaster.Kern.Karriere.Zeit;

// Reine Auskunft für die Seiten (WM-SEITEN D). Hier ändert sich nichts an der Welt
public sealed partial class Zeitthema
{
    public (double Breite, double Laenge)? Ortslage(string ort) => Z.Reisen.Heimat(ort) is { } p ? (p.Breite, p.Laenge) : null;

    /// <summary>Was ihn am wenigsten kostet, wenn ein Reisetag wie ein Tageslohn zählt, wie beim Planen. Getrampt wird dabei nicht.</summary>
    private Wegangabe Weg(int wer, Reisepunkt von, string ziel)
    {
        double tageswert = Math.Max(Z.Reisen.TagMindestensWert, K.Geld.Lohn(wer) / 30.0); var l = Angebote(von, Z.Anmarsch(ziel, K.Heute.Year, false, K.Kern.Marschregeln).Start, K.Heute, Eigenes(wer));
        var a = l.Where(a => a.Art != Reiseart.Trampen).MinBy(a => a.Preis + a.Tage * tageswert) ?? l.MinBy(a => a.Preis); return a is null ? new Wegangabe(0, 0) : new Wegangabe(a.Tage, a.Preis);
    }

    public IReadOnlyList<Umzugsweg> WegeNachUmzug(int wer, string ort, IReadOnlyList<string> eigene, int hoechstens)
    {
        if (Z.Reisen.Heimat(ort) is not { } neu) return Array.Empty<Umzugsweg>(); var alt = Wohnort(wer); double Km(Reisepunkt p, Berginfo b) => Reiseregeln.Luftlinie(p.Breite, p.Laenge, b.Breite, b.Laenge);
        // Gerechnet wird nur für Berge, die von einem der beiden Orte aus nah liegen, und für die eigenen Ziele. Die mit den meisten Routen zuerst
        double weit = Z.Reisen.HausbergeKm * 1.5; var nah = K.Regeln.Berge.Alle.Where(b => Math.Min(Km(alt, b), Km(neu, b)) <= weit && Math.Abs(Km(alt, b) - Km(neu, b)) > 50); var berge = eigene.Select(z => K.Regeln.Berge.Finde(z)).OfType<Berginfo>().Distinct().ToArray();
        IEnumerable<Umzugsweg> Aus(IEnumerable<Berginfo> l) => l.Select(b => new Umzugsweg(b.Id, Km(neu, b) < Km(alt, b), Weg(wer, alt, b.Id), Weg(wer, neu, b.Id))).Where(w => w.Vorher.Preis != w.Nachher.Preis || w.Vorher.Tage != w.Nachher.Tage);
        var naeher = nah.Where(b => Km(neu, b) < Km(alt, b) && !berge.Contains(b)).OrderByDescending(b => b.Routen).ThenBy(b => b.Id, StringComparer.Ordinal).Take(hoechstens); var ferner = nah.Where(b => Km(neu, b) > Km(alt, b) && !berge.Contains(b)).OrderByDescending(b => b.Routen).ThenBy(b => b.Id, StringComparer.Ordinal).Take(hoechstens);
        return Aus(berge).Concat(Aus(naeher)).Concat(Aus(ferner)).ToArray();
    }
}
