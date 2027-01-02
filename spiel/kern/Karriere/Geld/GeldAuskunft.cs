namespace MountainMaster.Kern.Karriere.Geld;

// Reine Auskunft für die Seiten (WM-SEITEN D, Anfragen 102 und 110). Hier ändert sich nichts an der Welt
public sealed partial class Geldthema
{
    public int LohnAls(int wer, string beruf) => beruf == Berufe.Profi || beruf == Berufe.Arbeitslos ? 0 : (int)Math.Round(R.Durchschnittslohn(beruf, Land(wer), K.Heute.Year, K.Ruhm.Lebenswerk(wer)));
    public int Lernjahre(int wer, string beruf) => _geld[wer].Gelernt.Contains(beruf) ? 0 : Geldregeln.BrauchtLehre(beruf) ? R.Lehrjahre : R.Studienjahre(beruf);
    public DateOnly? GebundenBis(int wer) => Berufe.Teilzeittage(_geld[wer].Beruf) > 0 && _geld[wer].BerufSeit.AddMonths(12) is var t && t > K.Heute ? t : null;
    public int Kreditrate(int betrag, int jahre) => R.Rate(betrag, jahre);

    public IReadOnlyList<Wohnangebot> Wohnungen(int wer)
    {
        var g = _geld[wer]; double land = R.Lebenskosten(Land(wer), K.Heute.Year); int umzug = R.UmzugImOrt(g.Wohnung, land), kinder = K.Beziehungen.Kinder(wer);
        return Enum.GetValues<Wohnung>().Select(w =>
        {
            var nein = w < R.Mindestens(kinder) ? Wohnhindernis.MitKindern : w == Wohnung.Camping && !R.CampingGeht(Beruf(wer)) ? Wohnhindernis.MitDerStelle : Konto(wer) < umzug ? Wohnhindernis.ZuTeuer : Wohnhindernis.Keins; int preis = w == Wohnung.Camping ? 0 : Preis(wer, w), kredit = preis == 0 ? 0 : Kaufkredit(wer, w);
            return new Wohnangebot(w, (int)Math.Round(R.Miete(w) * land), nein, umzug, preis, kredit, preis > 0 && g.Eigen == 0 && w >= R.Mindestens(kinder) && Konto(wer) >= preis - kredit + umzug);
        }).ToArray();
    }
    public Kaufvorschau KaufVorschau(int wer, Wohnung w, int kredit)
    {
        var g = _geld[wer]; double land = R.Lebenskosten(Land(wer), K.Heute.Year); int preis = Preis(wer, w), hoechstens = Kaufkredit(wer, w), umzug = R.UmzugImOrt(g.Wohnung, land);
        kredit = Math.Clamp(kredit, 0, hoechstens); int rate = kredit > 0 ? R.Rate(kredit, KaufJahre) : 0;
        // Die Miete fällt weg, dafür kommt die Instandhaltung und die Rate
        double wohnen = K.Bestand.Alter(wer) < 18 || K.Beziehungen.KontoBei(wer) != 0 ? 0 : (Wohnkosten(g, land) - R.Instandhaltung(w) * land) * Hausanteil(wer);
        return new(preis, umzug, hoechstens, kredit, rate, KaufJahre, (int)Math.Round(Ueberschuss(wer, g) + wohnen - rate), Konto(wer) - preis + kredit - umzug);
    }
    public int ErholtInDerWohnung(Wohnung w) => (int)Math.Round(100 * R.ErholungWohnen(w));
    public int ErholtMitDemEssen(Lebensart a) => (int)Math.Round(100 * R.ErholungEssen(a));
    public int VerkaufWohnung(int wer) => (int)Math.Round(_geld[wer].Eigen * R.VerkaufAnteil);
    /// <summary>Was vom Verkaufserlös gleich an die Bank geht (WM-FUNDE S F45).</summary>
    public int Hauskredit(int wer) => VerkaufWohnung(wer) - Erloes(wer, _geld[wer]);
    public int LebenKostet(int wer, Lebensart a) => (int)Math.Round(R.Leben(a, K.Beziehungen.HatPartner(wer) ? 2 : 1, K.Beziehungen.Kinder(wer)) * R.Lebenskosten(Land(wer), K.Heute.Year));
    public (int Preis, int ImMonat, int Verkauf) FahrzeugKostet(Fahrzeug f) => (R.Fahrzeugpreis(f), R.FahrzeugImMonat(f), (int)Math.Round(R.Fahrzeugpreis(f) * R.FahrzeugVerkauf));

    public Fahrtgeld? GeldFuer(int fahrtNr)
    {
        if (K.Fahrten.Finde(fahrtNr) is not { } f || f.Art == Fahrtart.Klettergarten) return null; var k = _kassen.GetValueOrDefault(fahrtNr) ?? new Fahrtkasse { Nr = fahrtNr };
        var kosten = Kosten(f, k); var teile = Teile(f, k); var geber = k.Topf.GroupBy(z => z.Geber).Select(g => new Geldquelle(g.Key.Length == 0 ? "" : Gebername(g.Key), g.Sum(z => z.Betrag))).ToArray(); int fehlt = 0;
        if (!k.Bezahlt) foreach (int w in f.Leute) { if (ImKader(w) || k.Gezahlt.ContainsKey(w)) continue; fehlt += Math.Max(0, teile[w] + (Umsonst(k, w) ? 0 : K.Zeit.Reise(w, f.Ziel, f.Abreise).Kosten) - k.NurFuer(w) - Math.Max(0, Konto(w))); }
        return new Fahrtgeld(kosten.Posten, kosten.Summe, geber, teile, fehlt, k.Antrag.Length == 0 ? "" : Gebername(k.Antrag));
    }
    public int Preis(int wer, IReadOnlyList<string> teile, bool billig = false) => ImKader(wer) ? 0 : teile.Where(t => !Hat(wer, t)).Sum(t => Angebot(wer, t, int.MaxValue, billig)?.Zusammen ?? 0);
    private string Gebername(string kennung) => R.Geber.FirstOrDefault(g => g.Id == kennung)?.Name ?? kennung;
}
