namespace MountainMaster.Kern.Karriere.Geld;

// Wem die Geschichte einer Tour gehört (P53, P294), wie in rechte_probe
public sealed partial class Geldthema
{
    private readonly SortedDictionary<int, Tourrechte> _rechte = new();

    private void VerbindeRechte()
    {
        Faellig("geld/rechte", v => _rechte.Remove((int)v.Zahl));
        // Ist der Leiter tot, fragt niemand mehr danach
        Auf<Gestorben>(m => { foreach (int nr in _rechte.Values.Where(r => r.Leiter == m.Wer).Select(r => r.Fahrt).ToArray()) _rechte.Remove(nr); });
    }

    private Rechtestufe Rechte(Fahrt f, Fahrtkasse k)
    {
        if (k.Verkauft) return Rechtestufe.AllesDemLeiter;
        if (k.Rechte is { } r) return r;
        // ANNAHME: Ein großer Leiter ist einer mit Ansehen ab 3.700, wie der Star bei den Firmen. Auf normalen Touren unter Freunden gehört die Geschichte allen
        if (!K.Bestand.Lebt(f.Leiter)) return Rechtestufe.JederAlles;
        bool freunde = !k.Topf.Any(z => _geberkasse.ContainsKey(z.Geber)) && K.Ruhm.Ansehen(f.Leiter) < Werte.GetProperty("grosser_leiter_ab").GetInt32();
        if (f.Art != Fahrtart.Expedition && freunde) return Rechtestufe.JederAlles;
        return R.NormaleRechte(Wer(f.Leiter), false, freunde);
    }

    public Rechtestufe Rechte(int fahrtNr) => _kassen.TryGetValue(fahrtNr, out var k) && K.Fahrten.Finde(fahrtNr) is { } f ? Rechte(f, k) : _rechte.TryGetValue(fahrtNr, out var r) ? r.Stufe : Rechtestufe.JederAlles;
    public void SetzeRechte(int fahrtNr, Rechtestufe stufe) { if (_kassen.TryGetValue(fahrtNr, out var k) && !k.Verkauft) k.Rechte = stufe; }

    /// <summary>Gemerkt wird nur, solange jemand etwas nicht darf.</summary>
    private void NotiereRechte(Fahrt f, Fahrtkasse k)
    {
        if (f.Leute.Count(K.Bestand.Lebt) < 2 || !K.Bestand.Lebt(f.Leiter) || Rechte(f, k) is var s && s == Rechtestufe.JederAlles) return;
        _rechte[f.Nr] = new Tourrechte(f.Nr, f.Leiter, s, K.Heute);
        if (s == Rechtestufe.ErstDerLeiter) Merke(K.Heute.AddYears(1), "geld/rechte", 0, f.Nr);
    }

    public bool DarfVermarkten(int wer, int fahrtNr, Vermarktung was)
    {
        if (K.Fahrten.Finde(fahrtNr) is { } f) return f.Leiter == wer || Geldregeln.Erlaubt(Rechte(fahrtNr), was, 0);
        if (!_rechte.TryGetValue(fahrtNr, out var r) || r.Leiter == wer) return true;
        return Geldregeln.Erlaubt(r.Stufe, was, K.Heute >= r.Ende.AddYears(1) ? 1 : 0);
    }

    private bool LebtDavon(int wer) => Beruf(wer) == Berufe.Profi;
    public bool VeroeffentlichtTrotzdem(int wer, int leiter, bool lebenstraum, bool warObenOderDrama) => R.Veroeffentlicht(Wer(wer), K.Beziehungen.Sympathie(wer, leiter), lebenstraum, true, warObenOderDrama, LebtDavon(wer));

    public bool WillMehrRechte(int fahrtNr, int wer) => Rechte(fahrtNr) != Rechtestufe.JederAlles && K.Bestand.Lebt(wer) && K.Fahrten.Finde(fahrtNr)?.Leiter != wer && R.RechteSindIhmWichtig(Wer(wer), LebtDavon(wer));
    public bool RechteVerkauft(int fahrtNr) => _kassen.TryGetValue(fahrtNr, out var k) && k.Verkauft;
    public Rechtestufe? VerhandeltRechte(int fahrtNr, int eingeladen, bool brauchtIhn, bool lebenstraum)
    {
        var s = Rechte(fahrtNr);
        if (s == Rechtestufe.JederAlles || !K.Bestand.Lebt(eingeladen) || !R.RechteSindIhmWichtig(Wer(eingeladen), LebtDavon(eingeladen))) return s;
        if (!_kassen.TryGetValue(fahrtNr, out var k) || K.Fahrten.Finde(fahrtNr) is not { } f || !K.Bestand.Lebt(f.Leiter)) return s;
        if (!k.Verkauft && (brauchtIhn || K.Beziehungen.Sympathie(f.Leiter, eingeladen) >= 68)) return s - 1;
        return lebenstraum ? s : null;
    }

    public void GegenDieRechte(int wer, int fahrtNr, int verdient)
    {
        int leiter = K.Fahrten.Finde(fahrtNr)?.Leiter ?? (_rechte.TryGetValue(fahrtNr, out var r) ? r.Leiter : 0);
        if (leiter == 0 || leiter == wer) return;
        if (verdient > 0) { Muss(wer, verdient, Zahlgrund.Sonstiges); if (K.Bestand.Lebt(leiter)) Bekomme(leiter, verdient, Einnahme.Sonstiges); }
        Melde(new GegenRechteVeroeffentlicht(wer, leiter, fahrtNr, verdient));
    }
}
