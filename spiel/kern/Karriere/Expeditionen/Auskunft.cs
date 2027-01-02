namespace MountainMaster.Kern.Karriere.Expeditionen;

// Reine Auskunft für die Seiten (WM-SEITEN D, Anfragen 100, 109, 110, 111). Hier ändert sich nichts an der Welt
public sealed partial class Expeditionsthema
{
    string IExpeditionen.Startort(string ziel) => Startort(ziel);
    public Lagerpreis Lagerpreise(int wer, string bei) => _lager.TryGetValue(wer, out var l) && l.FirstOrDefault(g => g.Ziel == bei && g.Start.Length > 0) is { } g ? new((int)Math.Ceiling(Miete(bei, Gewicht(wer, g)) * 12), (int)Math.Round(Gewicht(wer, g) * R.SchiffM)) : new(0, 0);
    public double Zuhause(int wer) => _lager.TryGetValue(wer, out var l) ? l.Where(g => g.Start.Length == 0).Sum(g => g.Kg) : 0;

    public Materialstand Material(int fahrtNr)
    {
        if (K.Fahrten.Finde(fahrtNr) is not { } f || Von(fahrtNr) is not { } plan) return new(0, 0, 0); double braucht = Bedarfkg(plan, Math.Max(f.Leute.Count, plan.Kletterer)); double dort = Math.Min(braucht, Eingelagert(f.Leiter, f.Ziel)); return new(braucht, dort, Math.Min(braucht - dort, Zuhause(f.Leiter)));
    }

    /// <summary>Die nächsten Zeiten, in denen man dort hinaufgeht, mit dem letzten Tag für den Antrag und dem, der den Platz schon hat.</summary>
    public IReadOnlyList<Genehmigungszeit> Genehmigungszeiten(int wer, string ziel, int leute, int hoechstens, DateOnly? eigen = null)
    {
        var gut = K.Zeit.GuteMonate(ziel); var aus = new List<Genehmigungszeit>(); var saisons = new HashSet<(Reisezeit, int)>();
        for (int m = 0; m <= 12 * R.AntragJahre && aus.Count < hoechstens; m++)
        {
            var ab = new DateOnly(K.Heute.Year, K.Heute.Month, 1).AddMonths(m + 1); if (!gut.Contains(ab.AddDays(30).Month) || ab > K.Heute.AddYears(R.AntragJahre)) continue; var s = R.Saison(ab); if (!saisons.Add((s, ab.AddDays(45).Year))) continue; if (eigen is { } tag && R.Saison(tag) == s && tag.AddDays(45).Year == ab.AddDays(45).Year) ab = tag;
            var r = Regel(wer, ziel, ab, leute); if (r.Stand == Genehmigungsstand.Unnoetig) return aus; var bis = ab.AddMonths(-r.VorlaufMonate); var a = WerHatPlatz(ziel, r, ab, ab.AddDays(90), 0); int fahrt = a?.Fahrt ?? 0; var f = fahrt > 0 ? K.Fahrten.Finde(fahrt) : null;
            var stand = Genehmigung(wer, ziel, ab, leute).Stand; aus.Add(new(s == Reisezeit.Fruehjahr ? "fruehjahr" : s == Reisezeit.Sommer ? "sommer" : s == Reisezeit.Herbst ? "herbst" : "winter", ab.AddDays(45).Year, ab, stand, bis, bis < K.Heute, f?.Leiter ?? 0, fahrt));
        }
        return aus;
    }
    public Platzregel Platz(string ziel, DateOnly tag) => Regel(0, ziel, tag, 1).Platz switch { Platzart.Frei => Platzregel.Frei, Platzart.BergUndSaison => Platzregel.EinTeamJeSaison, Platzart.Gebirgsgruppe => Platzregel.EinTeamJeGruppe, Platzart.BergGleichzeitig => Platzregel.EinTeamZugleich, _ => Platzregel.Abstand };

    public Heimlichauskunft OhneGenehmigung(int wer, string ziel, DateOnly tag, IReadOnlyList<int> leute, int fahrtNr)
    {
        var wo = Wo(wer, ziel, tag); int n = Math.Max(1, leute.Count); int gebuehr = Math.Max(Regel(0, ziel, tag, n).Preis, R.GebuehrWennZu(K.Regeln.Berge[ziel], tag.Year, n)); string land = Regel(wer, ziel, tag, n).Land;
        bool schon = _sperre.TryGetValue(wer, out var l) && l.Any(s => s.Land == land && s.Mal > 0); bool verein = fahrtNr > 0 && GeberVon(fahrtNr).Length > 0;
        return new((int)Math.Round(100 * R.Erwischt(wo, 0, (Von(fahrtNr)?.HochtraegerZahl ?? 0) > 0)), Expeditionsregeln.Geldstrafe(gebuehr, tag.Year), schon ? R.SperreNochEinmal : R.SperreJahre, (int)Math.Round(100 * R.AmtGreiftDurch(wo)), leute.Where(w => w != wer && !MachtHeimlich(w, ziel, tag, true)).ToArray(), verein);
    }
    public IReadOnlyList<Landsperre> Sperren(int wer) => _sperre.TryGetValue(wer, out var l) ? l.Where(s => s.Bis > K.Heute.DayNumber || s.Offen > 0).Select(s => new Landsperre(s.Land, DateOnly.FromDayNumber(s.Bis), s.Offen)).ToArray() : Array.Empty<Landsperre>();
    public Vereinsmeinung WieZufrieden(int wer) => !_bilanz.TryGetValue(wer, out var l) || l.Count == 0 ? Vereinsmeinung.NochNichts : l.Sum() >= R.BilanzBleibt ? Vereinsmeinung.Zufrieden : l.Sum() > R.BilanzRaus ? Vereinsmeinung.Unzufrieden : Vereinsmeinung.WillNeuen;
    public IReadOnlyList<string> GeschlosseneLaender(int wer) => K.Regeln.Berge.Alle.SelectMany(b => b.Laender).Distinct().Select(l => K.Regeln.Berge.In(l).OrderByDescending(b => b.Hoehe).FirstOrDefault()).OfType<Berginfo>().Where(b => b.Laender.Count == 1).Select(b => Regel(wer, b.Id, K.Heute, 2)).Where(r => r.Stand == Genehmigungsstand.Gesperrt).Select(r => r.Land).Where(l => l.Length > 0).Distinct().Order(StringComparer.Ordinal).ToArray();
}
