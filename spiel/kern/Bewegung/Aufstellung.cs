using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Bewegung;

/// <summary>Mit wie viel Abstand sie durch einen Lawinenhang gehen (LAWINEN L5).</summary>
public enum Abstand : byte { Zusammen, MitAbstand, Einzeln }

/// <summary>Was eine Lawine angerichtet hat, für Bericht, Texte, Schuld und Geschichten (LAWINEN L5 Punkt 8, P239).</summary>
/// <param name="Hang">Der Hang, der abging, 0 wenn offen ist, woher sie kam.</param>
/// <param name="Vorn">Nummer dessen, der vorn ging, -1 wenn niemand ging.</param>
/// <param name="Ausgeloest">Nummer dessen, der sie auslöste, -1 wenn sie von selbst oder von anderen kam.</param>
/// <param name="Daneben">Wer stehen blieb, weil er darüber oder neben ihr war.</param>
/// <param name="AmSeil">Gingen sie am Seil?</param>
public sealed record Lawinenhergang(Lawinenstufe Stufe, uint Hang, int Feld, int Vorn, int Ausgeloest, int[] Erfasst, int[] Daneben, Abstand Gang, bool AmSeil);

/// <summary>
/// Wo jeder einer Gruppe auf der Linie steht und wen eine Lawine davon erfasst (LAWINEN L5). Würfeln und Fragen benutzen dieselbe Rechnung.
/// Der Platz in der Reihe zählt ab dem Vordersten. Wer weiter hinten ist als das Stück, das gerade gegangen wird, steht noch auf dem Stück davor.
/// </summary>
internal sealed class Aufstellung(Gelaende g, Gefahrenregeln r, Lawinenhaenge haenge)
{
    /// <summary>Wie sie stehen: der Abstand, ob alle bis auf einen an einem Stand sind und ob einer den Nächsten mitreißen kann.</summary>
    public readonly record struct Form(double AbstandM, bool Stand, bool Seil);
    public readonly record struct Punkt(int Feld, double X, double Y);

    private readonly Dictionary<(Stelle, int, int, Form, Lawinenstufe, bool), ulong[]> _gemerkt = new();

    /// <summary>Der Platz in der Reihe, der zu diesem in der Liste gehört. Vorn geht der Vorderste, dahinter die anderen der Reihe nach, wie beim Spuren.</summary>
    public static int Wer(int platz, int vorn, int leute) => (Math.Max(0, vorn) + platz) % leute;

    /// <summary>So oft löst sie der auf diesem Platz aus.</summary>
    public double Loest(int platz, int leute) => leute < 2 ? 1 : platz == 0 ? r.ErsterLoest : (1 - r.ErsterLoest) / (leute - 1);

    /// <summary>
    /// Wen es erfasst, je Platz in der Reihe ein Bit. Beim Auslösen steht der auf Platz <paramref name="bei"/> dort, wo der Hang bricht, von oben ist er in der Mitte der Bahn.
    /// </summary>
    /// <param name="anteil">Wie weit er in diesem Glied schon ist, 0 bis 1.</param>
    /// <param name="hang">Der Hang, der abgeht, null beim Schätzen von oben, wo es noch offen ist.</param>
    public ulong Erfasst(Stelle st, int glied, double anteil, int leute, int bei, Form form, Lawinenstufe stufe, bool selbst, uint? hang)
    {
        ulong alle = leute >= 64 ? ulong.MaxValue : (1UL << leute) - 1; if (leute < 2 || form.AbstandM <= 0) return alle;
        var mitte = Ort(st, glied, anteil); ulong m = 1UL << bei; uint eigen = g.LawinenHang[mitte.Feld]; double oben = r.BruchOben(stufe), seite = r.BruchSeite(stufe);
        double grad = g.Steil[mitte.Feld] * Math.PI / 180, hoch = Math.Max(.3, Math.Cos(grad)); bool flach = g.Richtung[mitte.Feld] == 255; var (sin, cos) = Math.SinCos(g.Richtung[mitte.Feld] * Math.PI / 90);
        for (int p = 0; p < leute && p < 64; p++)
        {
            if (p == bei) continue; var o = Platz(st, glied, anteil, p, bei, form); double dx = o.X - mitte.X, dy = o.Y - mitte.Y;
            // Bergab ist die Richtung, in die das Feld schaut. Den Hang hinauf misst man auf dem Schnee, nicht auf der Karte
            double hinauf = flach ? 0 : -(dx * sin + dy * cos) / hoch, quer = flach ? Math.Sqrt(dx * dx + dy * dy) : Math.Abs(dx * cos - dy * sin);
            if (quer > seite) continue;
            // Löst einer sie aus, geht alles mit, was in seinem Hang nicht zu hoch steht, dazu wer darunter in ihrer Bahn ist
            if (selbst ? hinauf <= oben && (g.LawinenHang[o.Feld] == eigen || hinauf < 0 && eigen != 0 && haenge.Erfasst(eigen, o.Feld, stufe)) : o.Feld == mitte.Feld || (hang is uint h ? h != 0 && haenge.Erfasst(h, o.Feld, stufe) : g.Lawinen[(int)stufe][o.Feld] > 0)) m |= 1UL << p;
        }
        return m;
    }

    /// <summary>An so vielen Stellen im Glied sehen sie beim Schätzen nach.</summary>
    public const int Proben = 4;
    /// <summary>Dasselbe zum Schätzen, für jeden Platz, wenn der am Anfang, in der Mitte oder am Ende des Glieds ist.</summary>
    public ulong[] Masken(Stelle st, int glied, int leute, Form form, Lawinenstufe stufe, bool selbst)
    {
        var k = (st, glied, leute, form, stufe, selbst); if (_gemerkt.TryGetValue(k, out var r)) return r; if (_gemerkt.Count > 20000) _gemerkt.Clear();
        r = new ulong[leute * Proben]; for (int p = 0; p < leute; p++) for (int i = 0; i < Proben; i++) r[p * Proben + i] = Erfasst(st, glied, (i + .5) / Proben, leute, p, form, stufe, selbst, null); return _gemerkt[k] = r;
    }

    private Punkt Platz(Stelle st, int glied, double anteil, int platz, int bei, Form form)
    {
        if (!form.Stand) return Ort(st, glied, anteil, (bei - platz) * form.AbstandM);
        // Am Stand: Klettert der Vorderste, stehen die anderen am Anfang der Stelle. Kommt einer nach, ist der Vorderste schon am Ende
        double davor = 0; for (int i = 0; i < glied; i++) davor += st.Glieder[i].LaengeM; davor += anteil * st.Glieder[glied].LaengeM;
        return Ort(st, glied, anteil, platz == 0 ? st.LaengeM - davor : -davor);
    }

    /// <summary>Ein Punkt auf dem Weg, so viele Meter weiter als dieser. Wo der Weg aufhört, ist Schluss.</summary>
    internal Punkt Ort(Stelle st, int glied, double anteil, double weiter = 0)
    {
        double m = anteil * st.Glieder[glied].LaengeM + weiter;
        while (m < 0) { if (glied == 0) { if (st.Davor is not { } d) { m = 0; break; } st = d; glied = st.Glieder.Length; } glied--; m += st.Glieder[glied].LaengeM; }
        while (m > st.Glieder[glied].LaengeM) { m -= st.Glieder[glied].LaengeM; if (glied == st.Glieder.Length - 1) { if (st.Danach is not { } d) { m = st.Glieder[glied].LaengeM; break; } st = d; glied = 0; } else glied++; }
        // Ein Glied reicht von der Mitte zum vorigen Feld bis zur Mitte zum nächsten
        int f = st.Glieder[glied].Feld, a = glied > 0 ? st.Glieder[glied - 1].Feld : st.Davor?.Glieder[^1].Feld ?? f, b = glied < st.Glieder.Length - 1 ? st.Glieder[glied + 1].Feld : st.Danach?.Glieder[0].Feld ?? f;
        double t = st.Glieder[glied].LaengeM > 0 ? m / st.Glieder[glied].LaengeM : .5; int n = t < .5 ? a : b; double w = Math.Abs(t - .5);
        return new Punkt(f, g.X[f] + ((double)g.X[n] - g.X[f]) * w, g.Y[f] + ((double)g.Y[n] - g.Y[f]) * w);
    }
}

public sealed partial class Unterwegs
{
    private Aufstellung? _aufstellung;
    private Aufstellung Reihen => _aufstellung ??= new Aufstellung(_g, Gefahren.R, Gefahren.Haenge);

    /// <summary>Wie sie an dieser Stelle hintereinander sind. Wer nicht vorankommt, steht mit den anderen auf einem Fleck.</summary>
    /// <param name="amSeil">So viele hängen an einem Seil.</param>
    internal static Aufstellung.Form Reihe(Stelle st, Vorgehen wie, Seilart art, int amSeil, Gefahrenregeln r) =>
        st.LaengeM < 1 ? new(0, false, false) : wie.AmFixseil ? new(r.AbstandSeil, false, false) : st.Klettern && art == Seilart.Gesichert ? new(r.AbstandSeil, true, false)
        // ANNAHME: Mit so viel Abstand hält keiner den anderen und keiner reißt ihn mit
        : wie.Abstand != Abstand.Zusammen ? new(r.AbstandWeit, false, false) : amSeil >= 2 ? new(r.AbstandSeil, false, true) : new(r.AbstandLose, false, false);
    private Aufstellung.Form Reihe(IReadOnlyList<Geher> leute, Stelle st, Vorgehen wie) => Reihe(st, wie, Art(leute, wie), AmSeil(leute, wie), Gefahren.R);

    /// <summary>So oft hält einer am Seil den Nächsten, wenn der mitgerissen wird. ANNAHME: wie beim gleichzeitigen Gehen auf weichem Firn, dort zählt das Können im Eis.</summary>
    internal double HaeltInDerLawine(double eis) { var s = _r.Sichern; return Math.Clamp((s.FirnVon + s.FirnBis) / 2 + (eis - 5) * s.FirnJePunkt, s.FirnVon, s.FirnBis); }

    /// <summary>
    /// Was es für jeden heißt, wenn hier eine Lawine kommt: wie oft sie ihn erfasst und wie oft er dabei stirbt. Zum Entscheiden, ohne Wurf.
    /// </summary>
    /// <param name="haelt">Je Person, wie oft sie am Seil den Nächsten hält. Leer, wenn keiner den anderen mitreißen kann.</param>
    /// <param name="tot">Wie oft jemand stirbt, wenn keiner, einer oder mehrere graben können.</param>
    internal void InDerLawine(Stelle st, int glied, int leute, int vorn, Aufstellung.Form form, Lawinenstufe stufe, bool selbst, ReadOnlySpan<double> haelt, ReadOnlySpan<double> tot, Span<double> erfasst, Span<double> stirbt)
    {
        erfasst.Clear(); stirbt.Clear();
        if (leute < 2 || form.AbstandM <= 0) { for (int i = 0; i < leute; i++) (erfasst[i], stirbt[i]) = (1, tot[0]); return; }
        var masken = Reihen.Masken(st, glied, leute, form, stufe, selbst);
        for (int fall = 0; fall < masken.Length; fall++)
        {
            double w = (selbst ? Reihen.Loest(fall / Aufstellung.Proben, leute) : 1.0 / leute) / Aufstellung.Proben; ulong m = masken[fall];
            if (!form.Seil) { Zaehle(m, w, erfasst, stirbt, tot); continue; }
            int von = System.Numerics.BitOperations.TrailingZeroCount(m), bis = 63 - System.Numerics.BitOperations.LeadingZeroCount(m); double pa = 1;
            for (int a = von; a >= 0; a--)
            {
                double ha = a > 0 ? haelt[Aufstellung.Wer(a - 1, vorn, leute)] : 1, pb = 1;
                for (int b = bis; b < leute; b++)
                {
                    double hb = b < leute - 1 ? haelt[Aufstellung.Wer(b + 1, vorn, leute)] : 1; Zaehle((b >= 63 ? ulong.MaxValue : (1UL << b + 1) - 1) & ~((1UL << a) - 1), w * pa * ha * pb * hb, erfasst, stirbt, tot); pb *= 1 - hb;
                }
                pa *= 1 - ha;
            }
        }
        void Zaehle(ulong m, double w, Span<double> erfasst, Span<double> stirbt, ReadOnlySpan<double> tot)
        {
            if (w <= 0) return; double t = tot[Math.Min(2, leute - System.Numerics.BitOperations.PopCount(m))];
            for (int p = 0; p < leute; p++) if ((m >> p & 1) != 0) { int i = Aufstellung.Wer(p, vorn, leute); erfasst[i] += w; stirbt[i] += w * t; }
        }
    }

    /// <summary>Kommt auf diesem Glied eine Lawine dieser Stufe: wie oft sie jeden erfasst und wie oft er stirbt.</summary>
    /// <param name="selbst">Löst einer von ihnen sie aus, oder kommt sie von oben?</param>
    public (double[] Erfasst, double[] Tot) WennEineKommt(IReadOnlyList<Geher> leute, Stelle st, int glied, Vorgehen wie, Lawinenstufe stufe, bool selbst, int vorn = 0)
    {
        int n = leute.Count; double[] er = new double[n], to = new double[n], graben = new double[3]; bool wand = _g.LawinenWand[st.Glieder[glied].Feld] != 0; for (int j = 0; j < 3; j++) graben[j] = Treffer.LawineTot(wand, Math.Min(j, n - 1), null);
        if (wie.Abstand == Abstand.Einzeln && n > 1) { double c = selbst ? 1 : 1.0 / n; Array.Fill(er, c); Array.Fill(to, c * graben[Math.Min(2, n - 1)]); return (er, to); }
        InDerLawine(st, glied, n, vorn, Reihe(leute, st, wie), stufe, selbst, leute.Select(l => HaeltInDerLawine(l.Koennen(Faehigkeit.Eis))).ToArray(), graben, er, to); return (er, to);
    }

    /// <summary>Wen eine Lawine wirklich erfasst, mit allen, die am Seil mitgerissen werden. Platz in der Liste.</summary>
    /// <param name="bei">Wer sie auslöst oder in der Mitte ihrer Bahn ist.</param>
    private int[] WirfErfasste(Lauf a, Stelle st, int glied, double anteil, Vorgehen wie, int vorn, int bei, Lawinenstufe stufe, bool selbst, uint hang)
    {
        // Nur wer noch lebt, geht mit
        var reihe = Enumerable.Range(0, a.Leute.Count).Select(p => Aufstellung.Wer(p, vorn, a.Leute.Count)).Where(i => !a.Tot[i]).ToArray(); var form = Reihe(a.Leute, st, wie); int n = reihe.Length;
        ulong m = Reihen.Erfasst(st, glied, anteil, n, Array.IndexOf(reihe, bei), form, stufe, selbst, hang); var wen = Enumerable.Range(0, n).Where(p => (m >> p & 1) != 0).ToList();
        if (form.Seil)
        {
            int von = wen[0], bis = wen[^1]; bool Haelt(int p) => a.Wurf.Random() < HaeltInDerLawine(a.Leute[reihe[p]].Koennen(Faehigkeit.Eis));
            while (von > 0 && !Haelt(von - 1)) von--; while (bis < n - 1 && !Haelt(bis + 1)) bis++; wen = Enumerable.Range(von, bis - von + 1).ToList();
        }
        return wen.Select(p => reihe[p]).ToArray();
    }

    /// <summary>Wer eine Lawine auslöst: meistens der Erste, sonst einer der anderen (LAWINEN L5 Punkt 2).</summary>
    private int WirfAusloeser(Lauf a, int vorn)
    {
        var reihe = Enumerable.Range(0, a.Leute.Count).Select(p => Aufstellung.Wer(p, vorn, a.Leute.Count)).Where(i => !a.Tot[i]).ToArray(); if (reihe.Length == 1) return reihe[0];
        double u = a.Wurf.Random(), e = Gefahren.R.ErsterLoest; return u < e ? reihe[0] : reihe[1 + Math.Min(reihe.Length - 2, (int)((u - e) / (1 - e) * (reihe.Length - 1)))];
    }

    /// <summary>So geht man bei dieser Lawinenstufe (LAWINEN L5 Punkt 7): ruhig zusammen, mäßig mit Abstand, ab groß einzeln.</summary>
    internal static Abstand Gang(Lawinenstufe s) => s switch { Lawinenstufe.Ruhig => Abstand.Zusammen, Lawinenstufe.Maessig => Abstand.MitAbstand, _ => Abstand.Einzeln };

    /// <summary>Wie sie durch die Lawinenhänge dieser Stelle gehen wollen. Es zählt der schlimmste, den einer von ihnen erkannt hat. ANNAHME: Wer den Hang erkennt, schätzt auch richtig ein, wie viel Schnee darin liegt.</summary>
    /// <param name="karten">Was jeder weiß, ohne Angabe wissen sie alles.</param>
    public Abstand WieWeit(Stelle st, int leute, DateOnly tag, double uhr, IReadOnlyList<EigeneKarte>? karten)
    {
        if (leute < 2 || st.LaengeM < 1) return Abstand.Zusammen; var r = Abstand.Zusammen;
        foreach (var x in st.Glieder)
        {
            int f = x.Feld; if (_g.LawinenHang[f] == 0) continue; if (karten is not null) { var u = Gefahrenart.Alle; foreach (var k in karten) if (k.Gefahr(f) != Wissensstufe.Grau) u &= k.Uebersehen(f); if ((u & Gefahrenart.Lawine) != 0) continue; }
            if (Gefahren.LoestAus(f, tag, uhr, 100, false, out var stufe) > 0) r = (Abstand)Math.Max((int)r, (int)Gang(stufe));
        }
        return r;
    }

    /// <summary>So viele Stunden länger dauert es. Mit Abstand warten sie einmal je Hang, bis der Letzte so weit nachgekommen ist, einzeln wartet jeder, bis der vor ihm drüben ist.</summary>
    /// <param name="stunden">So lange dauert die Stelle ohne Warten.</param>
    internal double AbstandKostet(Stelle st, Abstand gang, int leute, double stunden)
    {
        if (leute < 2 || gang == Abstand.Zusammen) return 0; double m = gang == Abstand.MitAbstand ? NeueHaenge(st) * Gefahren.R.AbstandWeit : 0; if (gang == Abstand.Einzeln) foreach (var x in st.Glieder) if (_g.LawinenHang[x.Feld] != 0) m += x.LaengeM;
        return stunden * (leute - 1) * m / Math.Max(1, st.LaengeM);
    }

    /// <summary>So viele Lawinenhänge fangen auf dieser Stelle an. Je Hang wartet man einmal, bis alle nachgekommen sind.</summary>
    private int NeueHaenge(Stelle st)
    {
        int n = 0; uint davor = st.Davor is { } d ? _g.LawinenHang[d.Glieder[^1].Feld] : 0;
        foreach (var x in st.Glieder) { uint h = _g.LawinenHang[x.Feld]; if (h != 0 && h != davor) n++; davor = h; } return n;
    }
}
