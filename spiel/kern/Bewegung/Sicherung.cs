using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Bewegung;

/// <summary>Wie ein Sturz ausgehen kann, alle Chancen zusammen sind 1.</summary>
/// <param name="Heil">Gehalten, nichts passiert.</param>
/// <param name="Tot">Gehalten und trotzdem tot.</param>
/// <param name="Absturz">Nichts hält. Wer noch am selben Seil hängt, fällt mit.</param>
public readonly record struct Sturzausgang(double Heil, double Leicht, double Schwer, double Tot, double Absturz)
{
    public double TotGesamt => Tot + Absturz;
    /// <summary>Schwer verletzt oder tot, so zählt es bei der Gefahr (P170).</summary>
    public double Schlimm => Schwer + Tot + Absturz;
    public static readonly Sturzausgang Nichts = new(1, 0, 0, 0, 0), NurAbsturz = new(0, 0, 0, 0, 1);
    public Sturzausgang Mal(double p) => new(Heil * p, Leicht * p, Schwer * p, Tot * p, Absturz * p);
    public Sturzausgang Und(Sturzausgang o) => new(Heil + o.Heil, Leicht + o.Leicht, Schwer + o.Schwer, Tot + o.Tot, Absturz + o.Absturz);
}

/// <summary>Was in einer Seillänge zwischen Vorsteiger und Punktstand steckt.</summary>
/// <param name="Teile">So viele Teile je Seillänge.</param>
/// <param name="Haelt">Chance, dass eines einen Sturz hält.</param>
/// <param name="StandHaelt">Hält der Punktstand, wenn alle ausreißen? Er hängt an zwei Teilen.</param>
/// <param name="StundenDazu">So viel länger (oder unter 0 kürzer) als in der normalen Kletterzeit dauert das Sichern je Seillänge.</param>
public readonly record struct Zwischensicherung(int Teile, double Haelt, double StandHaelt, double StundenDazu)
{
    /// <summary>
    /// So lange dauert eine gesicherte Stelle mit diesem Sichern. Was er sich mehr nimmt, kommt ganz dazu. Nimmt er sich weniger, spart er denselben Anteil von dem, was das Sichern überhaupt kostet, also vom Abstand zwischen gesichert und gleichzeitig (EICHEN-F).
    /// Feste Minuten abzuziehen ließ das Sichern bei guten Kletterern ganz verschwinden. ANNAHME: Halb so lange sichern heißt, halb so viel Zeit dafür.
    /// </summary>
    /// <param name="laengen">Wie viele Seillängen die Stelle hat.</param>
    /// <param name="normal">Stunden fürs übliche Sichern einer Seillänge.</param>
    public double Dauert(double gesichert, double gleichzeitig, double laengen, double normal) =>
        StundenDazu >= 0 ? Math.Max(gleichzeitig, gesichert + StundenDazu * laengen) : gleichzeitig + Math.Max(0, gesichert - gleichzeitig) * Math.Max(0, 1 + StundenDazu / normal);
}

/// <summary>Sichern, Stürze und was sie hält (S3.2, P37, P99, P124). Gerechnet werden Chancen, gewürfelt wird in <see cref="Unterwegs"/>.</summary>
public sealed class Sicherung
{
    private readonly Stellenrechnung _s;
    private readonly Bewegungsregeln _r;
    private Sicherungsregeln S => _r.Sichern;
    public Sicherung(Stellenrechnung s) { _s = s; _r = s.R; }

    /// <summary>Geht Sichern hier überhaupt? Im Fels braucht es Seil und Felssicherung (oder steckende Haken), im Eis Seil und Eisgeräte. Wer allein ist, sichert sich selbst und braucht im Fels immer eigene Felssicherung (P140).</summary>
    public bool SichernMoeglich(IReadOnlyList<Geher> leute, Stelle st)
    {
        if (leute.Count == 0 || Ausstattung.Beste(leute, Teil.Seil) is null) return false;
        foreach (var g in st.Glieder)
        {
            if (_s.Schwerster(g.Feld) < 3) continue;
            bool fels = _s.G.Fels[g.Feld] > 0 && (Ausstattung.Beste(leute, Teil.Felssicherung) is not null || leute.Count > 1 && JeSeillaenge(g.Feld, false) >= S.StandTeile), eis = _s.G.Eis[g.Feld] > 0 && (Ausstattung.Beste(leute, Teil.Eisgeraete) is not null || _s.IstFirn(g.Feld));
            if (!fels && !eis) return false;
        }
        return true;
    }

    /// <summary>Lässt sich an diesem Feld ein fester Stand bauen? Mit eigener Felssicherung immer. Zu mehreren reichen steckende Haken, wer allein ist, braucht eigene (P140).</summary>
    public bool StandMoeglich(IReadOnlyList<Geher> leute, int feld) => Ausstattung.Beste(leute, Teil.Seil) is not null && (Ausstattung.Beste(leute, Teil.Felssicherung) is not null || leute.Count > 1 && JeSeillaenge(feld, false) >= S.StandTeile);

    /// <summary>
    /// Wie viele Teile der Vorsteiger in dieser Stelle je Seillänge legt und wie gut sie halten (P124). Der Spieler stellt das nie ein.
    /// </summary>
    /// <param name="gefuehlt">So kommt ihm die Stelle vor. Wer sich irrt, sichert zu wenig und weiß es nicht. Sonst die Summe der Stelle.</param>
    public Zwischensicherung Legt(IReadOnlyList<Geher> leute, Geher vorn, Punktstand st, DateOnly tag, double uhr, Gangart gang, double? gefuehlt = null, bool mitHaken = false, bool neuBohren = false)
    {
        int f = st.Feld; double summe = gefuehlt ?? st.Summe;
        double zeit = summe >= S.LeichtAb ? S.Leicht : summe > S.SchwerBis ? S.Normal : S.Schwer;
        zeit /= vorn.Sicherungsmut * (gang == Gangart.Schnell ? _r.Waghalsig : gang == Gangart.Vorsichtig ? _r.VorsichtigCharakter : 1);
        var (haelt, minuten, stand) = TeilHier(leute, f, tag, uhr, zeit);
        // Was schon steckt, hängt er zuerst ein, das dauert eine halbe Minute. In der übrigen Zeit legt er eigene
        bool eigene = Ausstattung.Beste(leute, Teil.Felssicherung) is not null; var (anteil, alt) = Steckt(f, eigene, neuBohren, tag);
        int drin = Math.Min(JeSeillaenge(f, eigene, neuBohren), (int)Math.Floor(zeit / S.StecktMinuten + 1e-9)), n = minuten <= 0 ? 0 : (int)Math.Floor((zeit - drin * S.StecktMinuten) / minuten + 1e-9);
        if (mitHaken) haelt = anteil * alt + (1 - anteil) * haelt;
        else if (drin > 0) { haelt = (drin * alt + n * haelt) / (drin + n); n += drin; minuten = S.StecktMinuten; }
        // Mit Haken steckt alle zwei Meter etwas, denn an jedem Teil zieht er sich hoch. Die Zeit dafür ist in der Zeit mit Haken schon drin
        if (mitHaken) return new Zwischensicherung((int)(S.SeillaengeM / _r.Haken.MeterJeTeil), haelt, 1 - Math.Pow(1 - Math.Max(haelt, stand), S.StandTeile), 0);
        return new Zwischensicherung(n, haelt, minuten <= 0 ? _s.V.Schnee(tag, uhr).Weich(f) ? S.FaengtWeich : S.FaengtHart : 1 - Math.Pow(1 - Math.Max(haelt, stand), S.StandTeile), (zeit - S.Normal) / 60);
    }

    /// <summary>So viele brauchbare Haken stecken hier auf einer Seillänge.</summary>
    private int JeSeillaenge(int f, bool eigene, bool neuBohren = false) { double a = _s.Steckt(f, eigene, neuBohren).Anteil; return a <= 0 ? 0 : (int)Math.Floor(a * S.SeillaengeM / _s.Stecken!.AbstandM + 1e-9); }
    private (double Anteil, double Haelt) Steckt(int f, bool eigene, bool neuBohren, DateOnly tag) { var x = _s.Steckt(f, eigene, neuBohren); return (x.Anteil, x.Haelt * (_s.Festigkeit(f, tag) >= 2 && _s.Risse(f) != 4 ? S.BruechigMal : 1)); }

    /// <summary>Wie oft ein Teil hier hält und wie viele Minuten es dauert. Bei Fels mit Eis zählt der Anteil.</summary>
    private (double Haelt, double Minuten, double Stand) TeilHier(IReadOnlyList<Geher> leute, int f, DateOnly tag, double uhr, double zeit)
    {
        var g = _s.G; double an = _s.Eisanteil(f, tag, uhr);
        double hf = 0, mf = 0, he = 0, me = 0;
        if (an < 1)
        {
            int riss = _s.Risse(f);
            if (riss == 4) (hf, mf) = (S.BohrhakenHaelt(_s.Jahr), S.BohrhakenMinuten);
            else if (Ausstattung.Beste(leute, Teil.Felssicherung) is { } fs) (hf, mf) = (HaeltFels(riss, _s.Festigkeit(f, tag), leute), fs.Werte.Minuten * S.RissDauer(riss));
        }
        if (an > 0 && Ausstattung.Beste(leute, Teil.Eisgeraete) is { } eg) (he, me) = (eg.Werte.EisHaelt * (eg.Angeschlagen ? S.AngeschlagenMal : 1) * (_s.EisIstWeich(f, tag, uhr) ? S.WeichesEisMal : 1), S.EisMinuten(Math.Max(_s.Jahr, eg.Modell.KaufbarAb) is var j && eg.Modell.KaufbarAb < 1970 ? 1963 : j) * (_r.DuennesEis(g.Bausteine[g.Baustein[f]]) ? S.DuennesEis : 1));
        return Gemischt(hf, mf, he, me, an, zeit, Ausstattung.Beste(leute, Teil.Seil));
    }

    /// <summary>
    /// Fels und Eis nebeneinander. Eisschrauben gehen nur dort, wo Eis ist, Haken nur im Fels. Wer nur eines dabeihat, findet seltener einen Platz und braucht je Teil entsprechend länger. Wer beides hat, nimmt beides oder nur das Bessere, je nachdem, was in der üblichen Zeit mehr hält.
    /// Vorher sicherte man ohne Haken im Mischgelände, als wäre alles Eis, und wer Haken dazunahm, war schlechter gesichert (FIX-16).
    /// </summary>
    /// <returns>Wie oft ein Teil hält, wie lange es dauert, und wie oft eines am Stand hält. Am Stand nimmt er immer das Bessere, Zeit und Platz dafür gibt es dort.</returns>
    internal (double Haelt, double Minuten, double Stand) Gemischt(double hf, double mf, double he, double me, double an, double zeit, Geraet? seil)
    {
        if (an <= 0 || mf <= 0 && me <= 0) return mf <= 0 ? (he, me, he) : (hf, mf, hf); if (an >= 1) return me <= 0 ? (hf, mf, hf) : (he, me, he);
        double stand = Math.Max(me > 0 ? he : 0, mf > 0 ? hf : 0), wenigste = double.PositiveInfinity; (double, double, double) r = (0, 0, stand);
        if (mf <= 0) return (he, me / an, stand); if (me <= 0) return (hf, mf / (1 - an), stand);
        void Nimm(double h, double m) { int n = (int)Math.Floor(zeit / m + 1e-9); double s = seil is null ? -h : Faellt(new Zwischensicherung(n, h, 1 - Math.Pow(1 - stand, S.StandTeile), 0), seil, 0).Schlimm; if (s < wenigste - 1e-12) (wenigste, r) = (s, (h, m, stand)); }
        Nimm(hf * (1 - an) + he * an, mf * (1 - an) + me * an); Nimm(he, me / an); Nimm(hf, mf / (1 - an)); return r;
    }

    private double HaeltFels(int riss, int fest, IReadOnlyList<Geher> leute)
    {
        if (riss == 4) return S.BohrhakenHaelt(_s.Jahr);
        var fs = Ausstattung.Beste(leute, Teil.Felssicherung);
        double h = fs?.Werte.Haelt[riss - 1] ?? 0;
        return h * (fest >= 2 ? S.BruechigMal : 1) * (fs?.Angeschlagen == true ? S.AngeschlagenMal : 1);
    }

    /// <summary>
    /// Wie ein Sturz ins Seil ausgeht (P124). Er stürzt irgendwo in der Seillänge, es zählt nur, was bis dahin unter ihm steckt. Reißt ein Teil aus, fällt er auf das nächste, und die Chance auf schwer oder tot
    /// verdoppelt sich. Reißen alle, muss der Punktstand halten, und zuletzt kann ein starker Partner ihn noch halten.
    /// </summary>
    /// <param name="hinauf">Bei gleichzeitig am Seil steckt immer dieselbe Zahl von Teilen dazwischen, dann ist das falsch.</param>
    public Sturzausgang Faellt(Zwischensicherung z, Geraet seil, double kraftPartner, bool hinauf = true)
    {
        var w = seil.Werte.Sturz; double leicht = 0, schwer = 0, tot = 0, ab = 0, heil = 0;
        int von = hinauf ? 0 : z.Teile, zahl = z.Teile - von + 1;
        double partner = Math.Clamp((kraftPartner - S.KraftAb) * S.KraftJePunkt, 0, 1), reisst = seil.Angeschlagen ? S.SeilReisst : 0;
        for (int k = von; k <= z.Teile; k++)
        {
            double r = 1.0 / zahl;
            for (int j = 0; j < k; j++) { Halt(r * z.Haelt, j); r *= 1 - z.Haelt; }
            double haelt = z.StandHaelt + (1 - z.StandHaelt) * partner;
            Halt(r * haelt, k); ab += r * (1 - haelt);
        }
        return new Sturzausgang(heil, leicht, schwer, tot, ab);

        void Halt(double p, int gerissen)
        {
            if (p <= 0) return;
            ab += p * reisst; p *= 1 - reisst;
            double m = Math.Pow(S.JeAusgerissen, gerissen), t = Math.Min(1, w[3] * m), s = Math.Min(1 - t, w[2] * m), rest = 1 - t - s, l = rest * w[1] / (w[0] + w[1]);
            tot += p * t; schwer += p * s; leicht += p * l; heil += p * (rest - l);
        }
    }

    /// <summary>Nichts hielt ihn. Wie wahrscheinlich ist es, dass das Seil riss und nicht alle Haken ausrissen? Dieselbe Rechnung wie <see cref="Faellt"/>.</summary>
    public double WarSeilGerissen(Zwischensicherung z, Geraet seil, double kraftPartner)
    {
        double partner = Math.Clamp((kraftPartner - S.KraftAb) * S.KraftJePunkt, 0, 1), reisst = seil.Angeschlagen ? S.SeilReisst : 0, haken = 0; if (reisst <= 0) return 0;
        for (int k = 0; k <= z.Teile; k++) haken += Math.Pow(1 - z.Haelt, k) / (z.Teile + 1) * (1 - z.StandHaelt) * (1 - partner);
        double amSeil = (1 - haken) * reisst; return amSeil / (amSeil + haken);
    }

    /// <summary>Er wurde gehalten, und so ging es aus. Wie wahrscheinlich ist es, dass dabei mindestens ein Teil ausgerissen ist? Dieselbe Rechnung wie <see cref="Faellt"/>.</summary>
    public double WarHakenGerissen(Zwischensicherung z, Geraet seil, double kraftPartner, Unfallfolge folge)
    {
        var w = seil.Werte.Sturz; double alle = 0, gerissen = 0, partner = Math.Clamp((kraftPartner - S.KraftAb) * S.KraftJePunkt, 0, 1);
        for (int k = 0; k <= z.Teile; k++) { double r = 1.0 / (z.Teile + 1); for (int j = 0; j < k; j++) { Halt(r * z.Haelt, j); r *= 1 - z.Haelt; } Halt(r * (z.StandHaelt + (1 - z.StandHaelt) * partner), k); }
        return alle <= 0 ? 0 : gerissen / alle;
        void Halt(double p, int n)
        {
            double m = Math.Pow(S.JeAusgerissen, n), t = Math.Min(1, w[3] * m), s = Math.Min(1 - t, w[2] * m), rest = 1 - t - s, l = rest * w[1] / (w[0] + w[1]); double x = p * (folge switch { Unfallfolge.Tot => t, Unfallfolge.Schwer => s, Unfallfolge.Leicht => l, _ => rest - l }); alle += x; if (n > 0) gerissen += x;
        }
    }

    /// <summary>Fängt er sich im Firn selbst (P99)? Im weichen zur Hälfte, im harten kaum, in Fels und Eis nie.</summary>
    public double FaengtSich(Geher wer, int feld, DateOnly tag, double uhr)
    {
        if (!_s.NochFirn(feld, tag, uhr) || !wer.Ausstattung.Hat(Teil.Pickel) && !wer.Ausstattung.Hat(Teil.Eisgeraete)) return 0;
        return Math.Clamp((_s.V.Schnee(tag, uhr).Weich(feld) ? S.FaengtWeich : S.FaengtHart) + Math.Max(0, wer.Koennen(Faehigkeit.Eis) - 5) * S.FaengtJePunkt, 0, 1);
    }

    /// <summary>Gleichzeitig am Seil: Wie oft bleibt das Seil irgendwo hängen, und wie geht es dann aus? <see cref="Sturzausgang.Absturz"/> reißt beide mit.</summary>
    public Sturzausgang FaelltGleichzeitig(IReadOnlyList<Geher> leute, Geher faellt, Geher haelt, int f, DateOnly tag, double uhr)
    {
        var seil = Ausstattung.Beste(leute, Teil.Seil)!;
        double selbst = FaengtSich(faellt, f, tag, uhr), p; bool firn = _s.NochFirn(f, tag, uhr);
        if (_s.Felsgrat(f)) p = S.Felsgrat;
        else if (_s.Firngrat(f)) p = S.Firngrat;
        else if (firn) p = _s.V.Schnee(tag, uhr).Weich(f) ? Math.Clamp((S.FirnVon + S.FirnBis) / 2 + (haelt.Koennen(Faehigkeit.Eis) - 5) * S.FirnJePunkt, S.FirnVon, S.FirnBis) : S.Hart;
        else
        {
            /* Auf 25 Metern findet sich immer ein Platz für das Bessere */ var (_, min, h) = TeilHier(leute, f, tag, uhr, S.Normal); bool eigene = Ausstattung.Beste(leute, Teil.Felssicherung) is not null, drin = JeSeillaenge(f, eigene) >= S.SeillaengeM / S.TeilJeM;
            if (drin) h = Math.Max(_s.Risse(f) == 4 ? 0 : h, Steckt(f, eigene, false, tag).Haelt);
            if (!drin && (min <= 0 || _s.Risse(f) == 4)) p = _s.IstEis(f) || _s.IstFirn(f) ? S.Hart : S.Glatt;
            else return Faellt(new Zwischensicherung((int)(S.SeillaengeM / S.TeilJeM), h, S.Glatt, 0), seil, 0, false);
        }
        // Im Firn rutscht er, bis das Seil hält, am Fels ist es ein gehaltener Sturz
        var gehalten = firn || _s.Firngrat(f) ? Sturzausgang.Nichts : Faellt(new Zwischensicherung(0, 0, 1, 0), seil, 0);
        return Sturzausgang.Nichts.Mal(selbst).Und(gehalten.Mal((1 - selbst) * p)).Und(Sturzausgang.NurAbsturz.Mal((1 - selbst) * (1 - p)));
    }

    /// <summary>Ohne Seil: Auf den ersten 5 Metern verletzt man sich bloß, bis 10 Meter schwer, darüber ist es tödlich. Im Firn kann man sich noch fangen.</summary>
    /// <param name="ueberBoden">So viele Höhenmeter liegt der Anfang der Stelle über dem letzten Platz, an dem man stehen bleibt.</param>
    public Sturzausgang FaelltOhneSeil(Geher wer, Stelle st, int feld, double ueberBoden, DateOnly tag, double uhr)
    {
        double selbst = FaengtSich(wer, feld, tag, uhr), h = Math.Max(1, Math.Abs(st.Hoehenmeter)), leicht = Anteil(_r.NurVerletztBis), schwer = Anteil(_r.SchwerBis) - leicht;
        double Anteil(double bis) => Math.Clamp((bis - ueberBoden) / h, 0, 1);
        return Sturzausgang.Nichts.Mal(selbst).Und(new Sturzausgang(0, leicht, schwer, 0, 1 - leicht - schwer).Mal(1 - selbst));
    }
}
