using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Welt;
using G_ = MountainMaster.Kern.Gefahren.Einschlag;

namespace MountainMaster.Kern.Bewegung;

// Hier wird gewürfelt. Alles, was von selbst kommt, hat seinen festen Wurf je Feld und Stunde, der Rest kommt vom Würfel des Spiels.
public sealed partial class Unterwegs
{
    /// <summary>Sammelt, was in einem Aufruf passiert.</summary>
    private sealed class Lauf(IReadOnlyList<Geher> leute, DateOnly tag, double uhr, Zufall wurf)
    {
        public readonly IReadOnlyList<Geher> Leute = leute; public readonly DateOnly Tag = tag; public readonly double Uhr = uhr; public readonly Zufall Wurf = wurf;
        public readonly List<Unfall>[] Unfaelle = leute.Select(_ => new List<Unfall>()).ToArray();
        public readonly bool[] Tot = leute.Select(l => l.Tot).ToArray(), Liegt = new bool[leute.Count];
        public readonly string?[] Verloren = new string?[leute.Count]; public readonly double[] Rutscht = new double[leute.Count];
        /// <summary>Wie gut der beste hier Gefahren sieht, als Faktor auf das, was droht.</summary>
        public double Blick;
        /// <summary>Chance, dass einer rechtzeitig aufwacht, null wenn alle wach sind.</summary>
        public Func<Geher, double>? Schlaeft;
        public double? Halt;            // Stunden nach Beginn, zu denen es nicht weiterging
        public int HaltFeld; public double Dazu;
        /// <summary>Wo der Vorderste gerade ist: das Glied und wie weit darin. Danach steht fest, wo die anderen sind.</summary>
        public int Glied, Vorn = -1; public double Anteil = .5; public Lawinenhergang? Lawine;
        public readonly List<(double, Einschlag, int)> Puffer = new();
        public readonly int[] Nummern = leute.Select(l => l.Wer.Nummer).ToArray();
        public void Neu(int i, Unfall u) { Unfaelle[i].Add(u); if (u.Folge == Unfallfolge.Tot) Tot[i] = true; if (u.Folge >= Unfallfolge.Schwer || u.InDerSpalte) Liegt[i] = true; }
        public void Stopp(double nach, int feld) { if (Halt is null) { Halt = nach; HaltFeld = feld; } }
    }

    /// <summary>
    /// Ein Versuch an einer Stelle. Bis Wert 2 wird gegangen, das klappt immer, darüber geklettert. Unterwegs kann alles passieren, was dort droht.
    /// Wird jemand schwer verletzt, stirbt oder liegt in einer Spalte, ist an dieser Stelle Halt, und man entscheidet neu.
    /// </summary>
    /// <param name="lauf">Derselbe für alle Versuche an dieser Stelle. Ohne Angabe ist es der erste.</param>
    /// <param name="vorderster">Wer beim Spuren vorn geht. Wer abwechselt, zählt je Stelle eins weiter.</param>
    public Ergebnis Versuche(IReadOnlyList<Geher> leute, Stelle st, Vorgehen wie, DateOnly tag, double uhr, Zufall wurf, Stellenlauf? lauf = null, int vorderster = 0)
    {
        if (leute.Count == 0) return Nein(Hindernis.KannNichtMehr);
        (tag, uhr) = Verhaeltnisse.Zeit(tag, uhr);
        return st.Klettern ? Klettere(leute, st, wie, tag, uhr, wurf, lauf ?? new Stellenlauf()) : Gehe(leute, st, wie, tag, uhr, wurf, vorderster);
    }

    private static Ergebnis Nein(Hindernis h) => new(Ausgang.NichtMoeglich, h, 0, Array.Empty<Stueck>());

    // ---- Gehen ------------------------------------------------------------------------------------------------------------------------------

    private double Gehzeit(IReadOnlyList<Geher> leute, Stelle st, Vorgehen wie, DateOnly tag, double uhr, Zufall? wurf, out Spurstand[] spur)
    {
        spur = new Spurstand[st.Glieder.Length];
        if (_welt.Spuren.Anzahl > 0)
        {
            var (d, h) = Verhaeltnisse.Zeit(tag, uhr);
            // Eine Spur, die man nur noch ahnt, trifft der mit der besten Orientierung oder keiner
            bool? trifft = null;
            for (int i = 0; i < spur.Length; i++)
                if ((spur[i] = _welt.Spuren.Stand(st.Glieder[i].Feld, d, h)) == Spurstand.ZuAhnen && wurf is not null)
                    if (!(trifft ??= wurf.Random() < _welt.Regeln.Erkennt(leute.Max(l => l.Koennen(Faehigkeit.Orientierung))))) spur[i] = Spurstand.Keine;
        }
        double t = 0;
        var stuetzt = Stuetzen(leute, st);
        for (int i = 0; i < leute.Count; i++) t = Math.Max(t, Rechnung.GehStunden(leute[i], st, tag, uhr, wie.Gangart, spur) * (stuetzt?[i] > 0 ? _r.GestuetztZeit : 1));       // beide brauchen doppelt so lang
        return t + AbstandKostet(st, wie.Abstand, leute.Count, t);
    }

    /// <summary>
    /// Wer wen hält, je Platz der Seilschaft: 0 niemand, 1 er wird gestützt, 2 er stützt (P322). Jeder, der nur gestützt gehen kann, braucht einen eigenen Helfer daneben, der Kräftigste mit der wenigsten Last kommt zuerst dran.
    /// null heißt, es geht nicht: zu wenige Helfer, oder das Gelände hat schon Wert 1. Dann wird er gesichert geführt oder abgelassen, das ist Rettung.
    /// </summary>
    private static int[]? Stuetzen(IReadOnlyList<Geher> leute, Stelle st)
    {
        var r = new int[leute.Count]; int schwach = 0;
        for (int i = 0; i < r.Length; i++) if (leute[i].Koerper.Gehen.Kann == Kann.NurGestuetzt) { r[i] = 1; schwach++; }
        if (schwach == 0) return r;
        if (st.Wert >= 1 || leute.Count < 2 * schwach) return null;
        foreach (int i in Enumerable.Range(0, r.Length).Where(i => r[i] == 0).OrderByDescending(i => leute[i].Koennen(Faehigkeit.Kraft)).ThenBy(i => leute[i].LastKg).ThenBy(i => i).Take(schwach).ToArray()) r[i] = 2;
        return r;
    }

    /// <summary>Was beim Gehen im Weg steht. Abfrage und Versuch fragen beide hier.</summary>
    private Hindernis GehenMoeglich(IReadOnlyList<Geher> leute, Stelle st, DateOnly tag, double uhr) =>
        leute.Count == 0 || leute.Any(l => l.Tot || l.Koerper.Gehen.Kann == Kann.GehtNicht) || Stuetzen(leute, st) is null ? Hindernis.KannNichtMehr
        : leute.Any(l => Rechnung.LastAnteil(l, st, tag, uhr) > _r.LastHoechstens + 1e-9) ? Hindernis.ZuVielLast : Hindernis.Keins;

    private Ergebnis Gehe(IReadOnlyList<Geher> leute, Stelle st, Vorgehen wie, DateOnly tag, double uhr, Zufall wurf, int vorderster)
    {
        if (GehenMoeglich(leute, st, tag, uhr) is var h and not Hindernis.Keins) return Nein(h);
        double t = Gehzeit(leute, st, wie, tag, uhr, wurf, out var spur);
        var a = new Lauf(leute, tag, uhr, wurf); int vorn = vorderster % leute.Count;
        Durchlauf(a, st, wie, t, vorn, spur);
        return Fertig(a, st, wie, t, Ausgang.Geschafft, null, null, spur, vorn);
    }

    /// <summary>Alles, was auf dem Weg über die Felder droht, der Reihe nach, bis es jemanden aufhält.</summary>
    /// <param name="vorn">Wer vorn geht, -1 wenn niemand sich bewegt.</param>
    private void Durchlauf(Lauf a, Stelle st, Vorgehen wie, double stunden, int vorn, Spurstand[]? spur)
    {
        a.Blick = BlickVon(a);
        double ab = 0; bool ohneSeil = AmSeil(a.Leute, wie) < 2, frei = st.Klettern && !wie.AmFixseil && Art(a.Leute, wie) == Seilart.OhneSeil;
        for (int k = 0; k < st.Glieder.Length && a.Halt is null; k++)
        {
            var g = st.Glieder[k]; int f = g.Feld; double h = st.LaengeM > 0 ? stunden * g.LaengeM / st.LaengeM : stunden / st.Glieder.Length, m = g.LaengeM / 100;
            a.Puffer.Clear();
            Gefahren.Einschlaege(f, a.Tag, a.Uhr + ab, h, a.Nummern, a.Puffer, a.Blick);
            Gefahren.Kleine.Einschlaege(f, a.Tag, a.Uhr + ab, h, _klein); if (_klein.Count > 0) { foreach (double t in _klein) a.Puffer.Add((t, G_.Klein, -1)); a.Puffer.Sort((x, y) => x.Item1.CompareTo(y.Item1)); }
            foreach (var (nach, was, wen) in a.Puffer) { a.Glied = k; a.Anteil = h > 0 ? Math.Clamp(nach / h, 0, 1) : .5; a.Vorn = vorn; Einschlag(a, f, was, wen, ab + nach, wie, frei, st, was == G_.Stein ? Gefahren.SteinVon(f, a.Tag, a.Uhr + ab, nach, wen, a.Nummern) : null); if (a.Halt is not null) return; }
            if (vorn >= 0) { a.Glied = k; a.Anteil = a.Wurf.Random(); a.Vorn = vorn; Tritt(a, st, wie, f, k, m, ab + h * a.Anteil, vorn, spur?[k] == Spurstand.Gut, ohneSeil); }
            ab += h;
        }
    }

    private readonly List<double> _klein = new();
    private static double BlickVon(Lauf a) { double r = 0; for (int i = 0; i < a.Leute.Count; i++) if (!a.Tot[i]) r = Math.Max(r, a.Leute[i].Koennen(Faehigkeit.Risiko)); return r; }

    /// <summary>Was man selbst auslöst: eine Lawine, eine Spalte, die Wechte unter einem.</summary>
    private void Tritt(Lauf a, Stelle st, Vorgehen wie, int f, int glied, double m, double nach, int vorn, bool spur, bool ohneSeil)
    {
        double uhr = a.Uhr + nach;
        if (!st.Klettern && Rechnung.OrkanWirftUm(f, a.Tag, a.Uhr))
        {
            bool einer = false; var da = Enumerable.Range(0, a.Leute.Count).Where(i => !a.Tot[i]).ToArray();
            foreach (int i in da)
            {
                if (a.Tot[i] || a.Wurf.Random() >= WirftUm(a.Leute, wie, f, m, a.Tag, a.Uhr, i)) continue;
                bool ab = Faellt(a, i, NachDemUmwerfen(a.Leute, st, f, a.Tag, a.Uhr, i, !ohneSeil), _r.Sichern.SeillaengeM / 2, nach); einer |= a.Tot[i] || a.Liegt[i];
                a.Unfaelle[i][^1] = a.Unfaelle[i][^1] with { Grund = Sturzgrund.Ausgerutscht, Halt = !ab ? Sturzhalt.Gehalten : ohneSeil ? Sturzhalt.OhneSeil : Sturzhalt.NichtsDazwischen };
                if (ab && !ohneSeil) foreach (int j in da) if (j != i && !a.Tot[j]) a.Neu(j, new Unfall(Unfallursache.Sturz, Unfallfolge.Tot, 100, false, nach, Grund: Sturzgrund.Mitgerissen, Halt: Sturzhalt.NichtsDazwischen));
            }
            if (einer) { a.Stopp(nach, f); return; }
        }
        double loest = Gefahren.LoestAus(f, a.Tag, uhr, m * 100, wie.Gangart == Gangart.Schnell) * Gefahren.Augen(Gefahrensorte.Lawine, a.Blick);
        if (loest > 0)
        {
            // Zusammen ist es eine Querung, einzeln hat jeder seine eigene, und es trifft nur ihn
            if (wie.Abstand != Abstand.Einzeln) { if (a.Wurf.Random() < loest) { Lawine(a, st, wie, f, null, nach, WirfAusloeser(a, vorn)); return; } }
            else for (int i = 0; i < a.Leute.Count; i++) if (!a.Tot[i] && a.Wurf.Random() < loest) { Lawine(a, st, wie, f, new[] { i }, nach, i); return; }
        }
        if (Gefahren.Spalten(f) > 0)
        {
            var w = _v.Um(f, a.Tag, uhr); var (d, h) = Verhaeltnisse.Zeit(a.Tag, uhr);
            if (a.Wurf.Random() < Gefahren.SpalteJe100(f, w, d, h, a.Leute[vorn].Koennen(Faehigkeit.Risiko), spur) * Gefahren.SpaltenM(st, glied)) { InDieSpalte(a, wie, f, vorn, nach); return; }
        }
        if (_g.Wechte[f] > 0)
        {
            var (d, h) = Verhaeltnisse.Zeit(a.Tag, uhr); int groesse = Gefahren.Wechten.Haengt(f, d);
            if (groesse == 0) return;
            bool schlecht = _v.Um(f, a.Tag, uhr).SchlechteSicht;
            // Was einer erkennt, wissen alle
            bool sicher = spur || a.Leute.Any(l => Gefahren.SiehtWechte(l, f, d, schlecht));
            if (a.Wurf.Random() >= Gefahren.R.Wechte(groesse, Gefahren.Wechten.Zustand(f, d, h), sicher) * m) return;
            Gefahren.Wechten.Losgetreten(f, d);
            bool mit = !ohneSeil && groesse >= 3 && a.Wurf.Random() < Gefahren.R.WechteBeide, haelt = !ohneSeil && !mit && a.Wurf.Random() < Gefahren.R.WechtePartner;
            double tief = _g.ZMax[f] - _g.ZMin[f] + 100;
            if (haelt) a.Neu(vorn, new Unfall(Unfallursache.Sturz, Unfallfolge.Heil, 10, true, nach, Hergang: Hergang.WechteBricht, Grund: Sturzgrund.Wechte, Halt: Sturzhalt.Gehalten));
            else
            {
                for (int i = 0; i < a.Leute.Count; i++) if (i == vorn || mit && !a.Tot[i]) a.Neu(i, new Unfall(Unfallursache.Sturz, Unfallfolge.Tot, tief, false, nach, Grund: i == vorn ? Sturzgrund.Wechte : Sturzgrund.Mitgerissen, Halt: ohneSeil ? Sturzhalt.OhneSeil : Sturzhalt.NichtsDazwischen));
                a.Stopp(nach, f);
            }
        }
    }

    private void InDieSpalte(Lauf a, Vorgehen wie, int f, int vorn, double nach)
    {
        var (m, gehalten, mit) = Treffer.WirfSpalte(AmSeil(a.Leute, wie), a.Wurf); var s = Gefahren.R.Spaltensturz(m);
        a.Neu(vorn, new Unfall(Unfallursache.Spalte, Treffer.Wirf(s.Tot, s.Schwer, s.Leicht, a.Wurf), m, gehalten, nach, null, true));
        if (mit) for (int i = 0; i < a.Leute.Count; i++) if (i != vorn) a.Neu(i, new Unfall(Unfallursache.Spalte, Treffer.Wirf(s.Tot, s.Schwer, s.Leicht, a.Wurf), m, false, nach, null, true));
        a.Stopp(nach, f);
    }

    private void Einschlag(Lauf a, int f, Einschlag was, int wen, double nach, Vorgehen wie, bool ohneSeilInDerWand, Stelle? st, int? von = null)
    {
        var da = Enumerable.Range(0, a.Leute.Count).Where(i => !a.Tot[i] && (wen < 0 || a.Nummern[i] == wen)).ToArray();
        if (da.Length == 0) return;
        if (was == G_.Lawine) { Lawine(a, st, wie, f, st is null ? da : wie.Abstand == Abstand.Einzeln ? new[] { da[(int)(a.Wurf.Random() * da.Length)] } : null, nach, -1); return; }
        if (was == G_.Klein)
        {
            // Eine kleine Lawine reißt nur mit, wer im Steilen ungesichert ist, und begräbt keinen. Alle anderen erschrecken und haben Schnee im Nacken (LAWINEN L4)
            var k = Gefahren.R.Klein; bool lose = _g.Steil[f] >= k.ReisstAbGrad && (ohneSeilInDerWand || st is { Klettern: false } && AmSeil(a.Leute, wie) < 2);
            foreach (int i in da)
            {
                if (lose && a.Wurf.Random() < k.ReisstMit) { bool ab = Faellt(a, i, Sicherung.FaelltOhneSeil(a.Leute[i], st!, f, 1000, a.Tag, a.Uhr + nach), 100, nach); a.Unfaelle[i][^1] = a.Unfaelle[i][^1] with { Grund = Sturzgrund.KleineLawine, Halt = ab ? Sturzhalt.OhneSeil : Sturzhalt.Gehalten }; }
                else a.Neu(i, new Unfall(Unfallursache.Lawine, lose && a.Wurf.Random() < k.Leicht ? Unfallfolge.Leicht : Unfallfolge.Heil, 0, false, nach, Klein: true));
            }
            if (da.Any(i => a.Liegt[i] || a.Tot[i])) a.Stopp(nach, f); return;
        }
        foreach (int i in da)
        {
            Unfallfolge folge; int? stufe = null; var ursache = Unfallursache.Eisschlag;
            switch (was)
            {
                case G_.Stein: { var t = Treffer.Stein(); folge = Treffer.Wirf(t.Tot, t.Schwer, t.Leicht, a.Wurf); ursache = Unfallursache.Steinschlag; break; }
                case G_.Serac: { var t = Treffer.Serac(_g.Steil[f]); folge = Treffer.Wirf(t.Tot, t.Schwer, t.Leicht, a.Wurf); break; }
                case G_.Blitz:
                    ursache = Unfallursache.Blitz;
                    if (a.Wurf.Random() < _r.BlitzTot) folge = Unfallfolge.Tot; else { stufe = 1 + (int)(a.Wurf.Random() * 4); folge = stufe >= 3 ? Unfallfolge.Schwer : Unfallfolge.Leicht; }
                    break;
                default: { var t = Treffer.WechteVonOben(_g.Steil[f], was == G_.WechteGross); folge = Treffer.Wirf(t.Tot, t.Schwer, t.Leicht, a.Wurf); break; }
            }
            // Ein Stein oder Eisbrocken, der trifft, kann auch den Helm kaputt machen
            if (folge != Unfallfolge.Heil && ursache != Unfallursache.Blitz && a.Leute[i].Ausstattung[Teil.Helm] is { } helm && a.Wurf.Random() < _r.Sichern.SeilLeidet) Abnutzung.Leidet(helm);
            a.Neu(i, new Unfall(ursache, folge, 0, false, nach, stufe, Von: von));
            // Ohne Seil wirft einen ein schwerer Treffer immer aus der Wand, ein leichter in der Hälfte der Fälle
            if (ohneSeilInDerWand && folge != Unfallfolge.Tot && (folge == Unfallfolge.Schwer || a.Wurf.Random() < Gefahren.R.SteinLeichtFaellt)) { bool ab = Faellt(a, i, Sicherung.FaelltOhneSeil(a.Leute[i], st!, f, 1000, a.Tag, a.Uhr + nach), 100, nach); a.Unfaelle[i][^1] = a.Unfaelle[i][^1] with { Grund = Sturzgrund.Getroffen, Halt = ab ? Sturzhalt.OhneSeil : Sturzhalt.Gehalten }; }
        }
        if (was == G_.Serac && st is not null) Fixseile.Loesche(st.Glieder.Select(g => g.Feld));
        if (was is G_.Serac or G_.WechteMittel or G_.WechteGross) Zerstoere(new[] { f }, a.Tag, a.Uhr + nach, Lager?.Invoke());
        if (da.Any(i => a.Liegt[i])) a.Stopp(nach, f);
    }

    /// <param name="wen">Wen es erfasst. Ohne Angabe zählt, wo jeder steht (LAWINEN L5).</param>
    /// <param name="loeser">Wer sie auslöst, -1 wenn sie von oben kommt.</param>
    private void Lawine(Lauf a, Stelle? st, Vorgehen wie, int f, int[]? wen, double nach, int loeser)
    {
        bool selbst = loeser >= 0;
        var (tag, uhr) = Verhaeltnisse.Zeit(a.Tag, a.Uhr + nach);
        uint hang = selbst ? _g.LawinenHang[f] : Gefahren.Hang(f, tag, uhr); LawineAb(hang, f, tag, uhr, Lager?.Invoke());
        if (st is not null) { var felder = st.Glieder.Select(g => g.Feld).ToArray(); _welt.Spuren.Loesche(felder); Fixseile.Loesche(felder); }
        var stufe = hang != 0 ? _letzteStufe : Gefahren.Echt(f, tag, uhr).StufeOben;
        if (selbst && hang != 0) Losgetreten?.Invoke(new Losgetreten(a.Nummern, hang, stufe, f, tag, uhr));
        if (wen is null) { int vorn = Math.Max(0, a.Vorn), mitte = loeser; if (mitte < 0) { var da = Enumerable.Range(0, a.Leute.Count).Where(i => !a.Tot[i]).ToArray(); mitte = da[(int)(a.Wurf.Random() * da.Length)]; } wen = WirfErfasste(a, st!, a.Glied, a.Anteil, wie, vorn, mitte, stufe, selbst, hang); }
        Merke(a, st, wie, stufe, hang, f, loeser, wen); Verschuettet(a, f, wen, nach);
    }

    private void Merke(Lauf a, Stelle? st, Vorgehen wie, Lawinenstufe stufe, uint hang, int f, int loeser, int[] wen) =>
        a.Lawine = new Lawinenhergang(stufe, hang, f, st is null || a.Vorn < 0 ? -1 : a.Nummern[a.Vorn], loeser < 0 ? -1 : a.Nummern[loeser], wen.Select(i => a.Nummern[i]).ToArray(), Enumerable.Range(0, a.Leute.Count).Where(i => !a.Tot[i] && !wen.Contains(i)).Select(i => a.Nummern[i]).ToArray(), wie.Abstand, st is not null && AmSeil(a.Leute, wie) > 1);

    private void Verschuettet(Lauf a, int f, int[] wen, double nach)
    {
        var folge = wen.Select(i => (I: i, L: Treffer.WirfLawine(_g.LawinenWand[f] != 0, a.Wurf))).ToArray();
        // Wer nicht begraben und nicht schwer verletzt ist, gräbt sofort, einen nach dem anderen und die flach Liegenden zuerst
        var helfer = Enumerable.Range(0, a.Leute.Count).Where(i => !a.Tot[i] && !a.Liegt[i] && folge.All(x => x.I != i || x.L.Lage <= Verschuettung.Teilweise && x.L.Folge < Unfallfolge.Schwer)).Select(i => a.Leute[i]).ToList();
        // Wer nachts nicht rechtzeitig aufwacht, gräbt keinen aus und kommt auch selbst nicht heraus (P15)
        var verschlafen = a.Schlaeft is null ? null : wen.Where(i => a.Wurf.Random() >= a.Schlaeft(a.Leute[i])).ToHashSet(); if (verschlafen is { Count: > 0 }) helfer.RemoveAll(h => verschlafen.Any(i => ReferenceEquals(a.Leute[i], h)));
        // Entscheidet jemand, ob und wie gegraben wird, bleibt es offen. Kann niemand graben, gibt es nichts zu entscheiden (RETTUNG Punkt 5)
        bool offen = GrabenOffen && helfer.Count > 0; double minuten = 0;
        foreach (var (i, l) in folge.OrderBy(x => x.L.Lage))
        {
            var fo = l.Folge; int? retter = null; bool begraben = l.Lage >= Verschuettung.Flach && fo != Unfallfolge.Tot;
            if (begraben && !offen) (fo, retter) = Grabe(a.Leute[i], l.Lage, fo, helfer, a.Wurf, ref minuten, verschlafen?.Contains(i) != true);
            a.Neu(i, new Unfall(Unfallursache.Lawine, fo, 0, false, nach, Lage: l.Lage, Retter: retter, Offen: begraben && offen, Schlaeft: verschlafen?.Contains(i) == true)); if (begraben && offen) a.Liegt[i] = true;
        }
        a.Dazu += minuten / 60; a.Stopp(nach, f);
    }

    /// <summary>Ist es an, bleiben Verschüttete liegen, bis die Tour sagt, wer gräbt. Sonst gräbt jeder sofort, der kann.</summary>
    public bool GrabenOffen { get; set; }
    /// <summary>Einen ausgraben (P72): die Helfer suchen ihn und graben, und jede Minute davor zählt.</summary>
    /// <param name="minuten">So lange liegt er schon, wenn sie bei ihm anfangen. Danach steht hier, wann sie mit ihm fertig sind.</param>
    public (Unfallfolge Folge, int? Retter) Grabe(Geher wer, Verschuettung lage, Unfallfolge folge, IReadOnlyList<Geher> helfer, Zufall wurf, ref double minuten, bool wach = true)
    {
        var l = helfer as List<Geher> ?? helfer.ToList(); string? geraet = l.Count > 0 ? Treffer.Suchgeraet(wer, l, wurf) : null; int? retter = null;
        if (wurf.Random() >= Treffer.Ueberlebt(lage, l.Count, geraet, minuten, wach)) folge = Unfallfolge.Tot;
        if (l.Count > 0) { minuten += Gefahren.R.Graben(geraet, l.Count, lage == Verschuettung.Tief); retter = l.MaxBy(h => h.Koennen(Faehigkeit.Ueberleben))!.Wer.Nummer; } return (folge, retter);
    }

    /// <summary>Jemand hat eine Lawine losgetreten. Wer darunter ist, den trifft sie auch (P116).</summary>
    public Action<Losgetreten>? Losgetreten { get; set; }
    /// <summary>Erfasst eine losgetretene Lawine dieses Feld?</summary>
    public bool Erfasst(Losgetreten l, int feld) => Gefahren.Haenge.Erfasst(l.Hang, feld, l.Stufe);
    /// <summary>Eine Lawine, die andere losgetreten haben, kommt auf sie herunter. Es gelten dieselben Folgen wie bei jeder anderen.</summary>
    /// <param name="von">Welche es war. Gehen sie gerade, erfasst sie nur die in ihrer Bahn, deren Mitte über irgendeinem von ihnen liegt (LAWINEN L5 Punkt 6).</param>
    /// <param name="st">Die Stelle, auf der sie gerade gehen, null, wenn sie irgendwo zusammensitzen.</param>
    public Ergebnis VonLawineErfasst(IReadOnlyList<Geher> leute, int feld, DateOnly tag, double uhr, Zufall wurf, Func<Geher, double>? schlaeft = null, Losgetreten? von = null, Stelle? st = null, Vorgehen? wie = null, int vorn = 0)
    {
        (tag, uhr) = Verhaeltnisse.Zeit(tag, uhr); var a = new Lauf(leute, tag, uhr, wurf) { Schlaeft = schlaeft }; var wen = Enumerable.Range(0, leute.Count).Where(i => !a.Tot[i]).ToArray(); wie ??= new Vorgehen();
        if (von is not null && st is not null && Array.FindIndex(st.Glieder, x => x.Feld == feld) is >= 0 and var glied && wen.Length > 1)
        {
            a.Glied = glied; a.Vorn = vorn % leute.Count; int mitte = wen[(int)(wurf.Random() * wen.Length)]; wen = wie.Abstand == Abstand.Einzeln ? new[] { mitte } : WirfErfasste(a, st, glied, .5, wie, a.Vorn, mitte, von.Stufe, false, von.Hang);
        }
        if (von is not null) Merke(a, st, wie, von.Stufe, von.Hang, feld, -1, wen); Verschuettet(a, feld, wen, 0);
        return Fertig(a, new Stelle { Nr = -1, Glieder = new[] { new Glied(feld, 0, 0) }, LaengeM = 0, Hoehenmeter = 0, Wert = 0, Gefahr = 0, Ort = -1, Minuten = 0 }, new Vorgehen(), 0, Ausgang.Unfall, null, null, null, 0, Stueckart.Warten);
    }

    // ---- Klettern ---------------------------------------------------------------------------------------------------------------------------

    private Ergebnis Klettere(IReadOnlyList<Geher> leute, Stelle st, Vorgehen wie, DateOnly tag, double uhr, Zufall wurf, Stellenlauf lauf)
    {
        lauf.Verfehlt ??= VerfehltChance(leute, _v.Um(st.FeldVon, tag, uhr), wie.Gangart) is var v and > 0 && wurf.Random() < v;
        var plan = Plane(leute, st, wie, tag, uhr, lauf);
        if (!plan.Geht) return Nein(plan.Hindernis);
        // Mit Haken kann man mittendrin schlafen: Reicht die Zeit nicht für den Rest, endet das Stück im Seil. Gewürfelt wird erst, wenn sie die Stelle zu Ende klettern
        double rest = wie.MitHaken ? 1 - lauf.Fortschritt : 1;
        if (wie.MitHaken && wie.HoechstensStunden is double zeit && zeit < plan.Stunden * rest - 1e-9) return Teilweise(leute, st, wie, tag, uhr, wurf, lauf, plan, Math.Max(0, zeit) / plan.Stunden);
        var ganz = st; if (rest < 1) st = Ausschnitt(st, lauf.Fortschritt, 1);
        lauf.Versuche++; var freigelegt = wie.AmFixseil ? Fixseile.An(st, tag).Where(x => Fixseile.Begraben(x, tag, uhr)).ToArray() : Array.Empty<Fixseilstueck>();
        if (!wie.AmFixseil) foreach (var l in leute) l.Zuletzt = Art(leute, wie);
        var reihe = Reihe(leute, plan, wie, lauf);
        double augen = Gefahren.Augen(Gefahrensorte.Sturz, Blickt(leute));      // Absturzstellen: Wer sie erkennt, sichert und passt auf
        int? wer = null; bool stuerzt = false;
        bool einzeln = !wie.AmFixseil && Art(leute, wie) == Seilart.OhneSeil;
        var scheitert = new List<(int I, bool Sturz, bool Griff)>();
        foreach (int i in reihe)
        {
            var k = plan.Leute[i];
            double u = k.Wuerfelt ? wurf.Random() : 0;
            if (k.Wuerfelt && u >= k.Klappt) { scheitert.Add((i, u < k.Klappt + k.Sturz * augen, false)); }
            else if (k.Griff > 0 && wurf.Random() < k.Griff) { scheitert.Add((i, true, true)); }
            else continue;
            if (!einzeln) break;
        }
        double fehlt = plan.FehlStunden is double pf ? plan.Ablassen + pf : _r.FehlversuchStunden, t = scheitert.Count == 0 ? plan.Stunden * rest : einzeln && scheitert.Count < reihe.Length ? Math.Max(plan.Stunden * rest, fehlt) : fehlt;
        // Kleine Fehler (Merkliste 38): Wer sich hält oder im Seil hängt, klettert weiter. Am Seil kostet es Zeit und Kraft, ohne Seil bleibt der Schreck
        var rutschte = plan.RutschtGehalten <= 0 || scheitert.Count > 0 ? Array.Empty<int>() : reihe.Where(i => plan.Leute[i].Wuerfelt && Zeigt(leute[i], st, tag, uhr, lauf.Versuche, 2) < plan.RutschtGehalten).ToArray();
        if (plan.RutschtStunden > 0) t += rutschte.Length * _r.RutschtFehlversuch * _r.FehlversuchStunden - (scheitert.Count == 0 ? plan.RutschtStunden : 0);
        Gefahren.Kletternde.Klettert(leute, st.Glieder.Where(g => _g.Fels[g.Feld] > 0 && Rechnung.Festigkeit(g.Feld, tag) >= 2).Select(g => g.Feld).ToArray(), tag, uhr, t);
        var a = new Lauf(leute, tag, uhr, wurf); if (plan.RutschtStunden > 0) foreach (int i in rutschte) a.Rutscht[i] = _r.RutschtFehlversuch;
        if (scheitert.Count == 0) Durchlauf(a, st, wie, t, wie.AmFixseil ? -1 : Math.Max(0, Array.FindIndex(plan.Leute.ToArray(), k => k.Vorn)), null); else Durchlauf(a, An(st, plan.Leute[scheitert[0].I].Punkte.Feld), wie, t, -1, null);
        if (a.Halt is not null) return Fertig(a, st, wie, t, Ausgang.Unfall, plan, null, null, 0);

        foreach (var (i, sturz, durchGriff) in scheitert)
        {
            wer ??= i;
            if (!sturz) continue;
            stuerzt = true; var k = plan.Leute[i]; double nach = t * wurf.Random();
            if (wie.AmFixseil) { foreach (var s in Fixseile.An(st, tag).Where(s => s.Zustand != Geraetezustand.Gut).Take(1).ToArray()) Fixseile.Entferne(s.Nr); }
            var grund = wie.AmFixseil ? Sturzgrund.Fixseil : st.Pendel is not null ? Sturzgrund.Pendel : !durchGriff ? Sturzgrund.ZuSchwer : k.Ausgang.TotGesamt <= 0 && !k.Vorn && !k.Mit && !einzeln ? Sturzgrund.Steigklemme : Zeigt(leute[i], st, tag, uhr, lauf.Versuche, 3) * k.Griff < k.Rutscht ? Sturzgrund.Ausgerutscht : Sturzgrund.GriffBricht;
            bool ab = Faellt(a, i, k.Ausgang, st.Pendel is { } p ? p.SeitlichM : k.Vorn || k.Mit ? _r.Sichern.SeillaengeM / 2 : 5, nach);
            var u = a.Unfaelle[i][^1]; if (!ab && wie.AmFixseil) a.Unfaelle[i][^1] = u with { Hergang = Hergang.FixseilReisst }; else if (!ab && st.Pendel is not null) a.Unfaelle[i][^1] = u with { Hergang = Hergang.PendelAngeschlagen };
            else if (!ab && k.Vorn && plan.Sichert is { } z && Ausstattung.Beste(leute, Teil.Seil) is { } am && Zeigt(leute[i], st, tag, uhr, lauf.Versuche, 1) < Sicherung.WarHakenGerissen(z, am, leute.Where((_, j) => j != i).Select(l => l.Koennen(Faehigkeit.Kraft)).DefaultIfEmpty(0).Max(), u.Folge)) a.Unfaelle[i][^1] = u with { Hergang = Hergang.HakenReisst };
            // Warum es ihn nicht hielt, wissen die Leute danach. Der Würfel des Spiels wird davon nicht berührt
            var halt = !ab ? Sturzhalt.Gehalten : einzeln ? Sturzhalt.OhneSeil : wie.AmFixseil ? Sturzhalt.AnkerRiss : Art(leute, wie) == Seilart.Gleichzeitig ? Sturzhalt.NichtsDazwischen
                : plan.Sichert is { } si && Ausstattung.Beste(leute, Teil.Seil) is { } sl && Zeigt(leute[i], st, tag, uhr, lauf.Versuche, 4) < Sicherung.WarSeilGerissen(si, sl, leute.Where((_, j) => j != i).Select(l => l.Koennen(Faehigkeit.Kraft)).DefaultIfEmpty(0).Max()) ? Sturzhalt.SeilRiss : Sturzhalt.HakenRissen;
            a.Unfaelle[i][^1] = a.Unfaelle[i][^1] with { Grund = grund, Halt = halt };
            if (ab && k.Mit) for (int j = 0; j < leute.Count; j++) if (j != i && !a.Tot[j]) a.Neu(j, new Unfall(Unfallursache.Sturz, Unfallfolge.Tot, Math.Max(100, lauf.UeberBoden), false, nach, Grund: Sturzgrund.Mitgerissen, Halt: halt));
            if (!ab && !einzeln && !wie.AmFixseil && Ausstattung.Beste(leute, Teil.Seil) is { } seil && wurf.Random() < _r.Sichern.SeilLeidet) seil.Zustand = (Geraetezustand)Math.Min((int)Geraetezustand.Kaputt, (int)seil.Zustand + 1);
            // Ausrüstung geht vor allem durch Stürze und Schläge kaputt (§28, FIX-15 D): der Helm des Gestürzten, und die Sicherung, die ihn gehalten hat. ANNAHME: mit derselben Chance wie beim Seil, mit eigenem Würfel
            if (leute[i].Ausstattung[Teil.Helm] is { } helm && Zeigt(leute[i], st, tag, uhr, lauf.Versuche, 6) < _r.Sichern.SeilLeidet) Abnutzung.Leidet(helm);
            if (!ab && !einzeln && !wie.AmFixseil && Ausstattung.Beste(leute, Teil.Felssicherung) is { } haken && Zeigt(leute[i], st, tag, uhr, lauf.Versuche, 8) < _r.Sichern.SeilLeidet) Abnutzung.Leidet(haken);
        }
        if (scheitert.Count == 0) foreach (var x in freigelegt) Fixseile.GrabeAus(x, tag, uhr + t);
        foreach (var (i, _, _) in scheitert) if (!wie.AmFixseil) Verliert(a, i, plan.Leute[i].Punkte.Feld);
        // Wer es geschafft hat, ist oben, auch wenn der Nächste scheitert
        foreach (int i in reihe) { if (scheitert.Any(x => x.I == i)) { if (!einzeln) break; continue; } lauf.Oben.Add(leute[i]); }
        var aus = scheitert.Count == 0 ? Ausgang.Geschafft : stuerzt ? Ausgang.Sturz : Ausgang.Fehlversuch;
        var erg = Fertig(a, st, wie, t, aus, plan, scheitert.Select(x => x.I).ToHashSet(), null, 0) with
        {
            Vorn = plan.Leute.FirstOrDefault(k => k.Vorn)?.Wer.Wer.Nummer,
            Griffe = plan.GriffGehalten <= 0 ? Array.Empty<int>() : reihe.Where(i => plan.Leute[i].Griff > 0 && scheitert.All(x => x.I != i) && Zeigt(leute[i], st, tag, uhr, lauf.Versuche, 0) < plan.GriffGehalten).Select(i => leute[i].Wer.Nummer).ToArray(),
            Ausgerutscht = rutschte.Select(i => leute[i].Wer.Nummer).ToArray(),
        };
        if (aus != Ausgang.Geschafft) return erg with { Wer = leute[wer!.Value] };
        Hinterlasse(ganz, wie, plan, rest);
        return erg with { Haken = plan.HakenVerbraucht * rest, Bohrhaken = plan.Bohrhaken * rest, FixseilStuecke = wie.FixseilLegen ? Fixseile.Lege(ganz, tag) : 0 };
    }

    /// <summary>Ein fester Wurf für das, was nur erzählt wird. Der Würfel des Spiels wird davon nicht berührt.</summary>
    private double Zeigt(Geher wer, Stelle st, DateOnly tag, double uhr, int versuch, int was) => new FesterWurf($"{_welt.Wetter.Saat}|erzählt{(was < 2 ? "" : was / 2)}|{wer.Wer.Nummer}|{Wetter.TagNr(tag)}")[((long)Rechnung.G.WurfNr(st.FeldVon) * 64 + versuch % 64) * 48 + (int)uhr * 2 + was % 2];

    /// <summary>Nach einem Fehlversuch fällt manchmal etwas herunter, was man gerade in der Hand hat (P125): im Fels Hammer oder Handschuh, im Eis Pickel oder Handschuh. Auf Schnee und Eis kann es auch die Brille sein (Nachtrag S4.4c).</summary>
    private void Verliert(Lauf a, int i, int feld)
    {
        if (!a.Tot[i]) a.Verloren[i] = Kern.Entscheiden.Kleinkram.Verliert(a.Leute[i], _r, () => a.Wurf.Random() < Rechnung.Eisanteil(feld, a.Tag, a.Uhr), true, _g.Eis[feld] >= _r.EisgeraeteAb, a.Wurf) ?? a.Verloren[i];
    }

    private void Hinterlasse(Stelle st, Vorgehen wie, Versuchsplan plan, double teil)
    {
        if (wie.MitHaken || plan.HakenVerbraucht > 0) Rechnung.Stecken?.Setzt(st, (plan.HakenVerbraucht - plan.Bohrhaken - plan.NurSicherung) * teil, plan.Bohrhaken * teil, plan.NurSicherung * teil, wie.MitHaken);
    }

    /// <summary>Sie klettern, bis die Zeit um ist, und hängen dann im Seil. Unterwegs kann alles passieren, was dort droht.</summary>
    private Ergebnis Teilweise(IReadOnlyList<Geher> leute, Stelle st, Vorgehen wie, DateOnly tag, double uhr, Zufall wurf, Stellenlauf lauf, Versuchsplan plan, double teil)
    {
        double von = lauf.Fortschritt; var stueck = Ausschnitt(st, von, von + teil);
        foreach (var l in leute) l.Zuletzt = Seilart.Gesichert;
        double t = plan.Stunden * teil; var a = new Lauf(leute, tag, uhr, wurf);
        Gefahren.Kletternde.Klettert(leute, stueck.Glieder.Where(g => _g.Fels[g.Feld] > 0 && Rechnung.Festigkeit(g.Feld, tag) >= 2).Select(g => g.Feld).ToArray(), tag, uhr, t);
        Durchlauf(a, stueck, wie, t, Math.Max(0, Array.FindIndex(plan.Leute.ToArray(), k => k.Vorn)), null);
        if (a.Halt is null) { lauf.Fortschritt = von + teil; Hinterlasse(st, wie, plan, teil); }
        return Fertig(a, stueck, wie, t, Ausgang.Teilweise, plan, null, null, 0) with { Haken = a.Halt is null ? plan.HakenVerbraucht * teil : 0, Bohrhaken = a.Halt is null ? plan.Bohrhaken * teil : 0, Vorn = plan.Leute.FirstOrDefault(k => k.Vorn)?.Wer.Wer.Nummer };
    }

    /// <summary>Ein Teil einer Stelle, von und bis als Anteil ihrer Länge. Wert, Linie und Nummer bleiben, gewürfelt wird weiter für die ganze Stelle.</summary>
    public static Stelle Ausschnitt(Stelle st, double von, double bis)
    {
        var l = new List<Glied>(); double ab = 0, a = von * st.LaengeM, e = bis * st.LaengeM;
        foreach (var g in st.Glieder)
        {
            double m = Math.Min(e, ab + g.LaengeM) - Math.Max(a, ab); ab += g.LaengeM;
            if (m > 1e-9) l.Add(new Glied(g.Feld, m, g.LaengeM > 0 ? g.Hoehenmeter * m / g.LaengeM : 0));
        }
        if (l.Count == 0) l.Add(st.Glieder[^1] with { LaengeM = 0, Hoehenmeter = 0 });
        return new Stelle { Nr = st.Nr, Glieder = l.ToArray(), LaengeM = Math.Max(0, e - a), Hoehenmeter = l.Sum(g => g.Hoehenmeter), Wert = st.Wert, Gefahr = st.Gefahr, Ort = bis >= 1 ? st.Ort : -1, Minuten = st.Minuten * (bis - von), Linie = st.Linie, Abseilen = st.Abseilen, Davor = st.Davor, Danach = st.Danach };
    }

    /// <summary>Dieselbe Stelle, aber nur an diesem Feld. Wer scheitert, ist dort und nicht überall.</summary>
    private static Stelle An(Stelle st, int feld) => new() { Nr = st.Nr, Glieder = new[] { new Glied(feld, 1, 0) }, LaengeM = 1, Hoehenmeter = st.Hoehenmeter, Wert = st.Wert, Gefahr = st.Gefahr, Ort = -1, Minuten = st.Minuten, Linie = st.Linie };

    /// <summary>Würfelt, wie ein Sturz ausgeht. Gibt wahr, wenn nichts gehalten hat.</summary>
    private static bool Faellt(Lauf a, int i, Sturzausgang s, double meter, double nach)
    {
        double u = a.Wurf.Random(); Unfallfolge f; bool ab = false;
        if ((u -= s.Absturz) < 0) { f = Unfallfolge.Tot; ab = true; }
        else if ((u -= s.Tot) < 0) f = Unfallfolge.Tot;
        else if ((u -= s.Schwer) < 0) f = Unfallfolge.Schwer;
        else if ((u -= s.Leicht) < 0) f = Unfallfolge.Leicht;
        else f = Unfallfolge.Heil;
        a.Neu(i, new Unfall(Unfallursache.Sturz, f, ab ? Math.Max(100, meter) : meter * a.Wurf.Random(), !ab, nach));
        return ab;
    }

    /// <summary>Sie standen ohne Seil in der Wand, bis die Kraft zu Ende war (RETTUNG Punkt 2).</summary>
    public Ergebnis KannNichtMehr(IReadOnlyList<Geher> leute, Stelle st, int feld, double ueberBoden, DateOnly tag, double uhr, Zufall wurf)
    {
        (tag, uhr) = Verhaeltnisse.Zeit(tag, uhr); var a = new Lauf(leute, tag, uhr, wurf); for (int i = 0; i < leute.Count; i++) if (!a.Tot[i]) { bool ab = Faellt(a, i, Sicherung.FaelltOhneSeil(leute[i], st, feld, ueberBoden, tag, uhr), Math.Min(100, ueberBoden), 0); a.Unfaelle[i][^1] = a.Unfaelle[i][^1] with { Grund = Sturzgrund.KraftZuEnde, Halt = ab ? Sturzhalt.OhneSeil : Sturzhalt.Gehalten }; }
        a.Stopp(0, feld); return Fertig(a, new Stelle { Nr = -1, Glieder = new[] { new Glied(feld, 0, 0) }, LaengeM = 0, Hoehenmeter = 0, Wert = 0, Gefahr = 0, Ort = -1, Minuten = 0 }, new Vorgehen(), 0, Ausgang.Unfall, null, null, null, 0, Stueckart.Warten);
    }

    // ---- Abseilen und Warten ------------------------------------------------------------------------------------------------------------------

    /// <summary>Dauer, Haken und Chance auf einen tödlichen Fehler je Person beim Abseilen über eine Stelle (P125).</summary>
    public (double Stunden, double Haken, double[] Fehler, double Klemmt) FrageAbseilen(IReadOnlyList<Geher> leute, Stelle st, DateOnly tag, double uhr, bool standSteckt = false)
    {
        standSteckt |= Rechnung.Stecken?.StandSteckt(st) == true;
        var a = _r.Abseilen; double n = st.LaengeM / _r.Sichern.SeillaengeM * (leute.Count > 0 && Ausstattung.Beste(leute, Teil.Seil) is { Halb: true } ? 2 : 1);       // mit dem halben Seil kommt man je Mal nur halb so weit (P125)
        var w = _v.Um(st.FeldVon, tag, uhr); bool bruch = st.Glieder.Any(g => _g.Fels[g.Feld] > 0 && Rechnung.Festigkeit(g.Feld, tag) >= 2);
        var fehler = leute.Select(l => 1 - Math.Pow(1 - a.Fehler * (l.Koerper.Energie < a.WenigEnergie ? a.WenigEnergieMal : 1) * (w.Dunkel ? a.DunkelMal : 1) * (w.Sturm ? a.SturmMal : 1), n)).ToArray();
        return (n * (a.StundenZuZweit + a.StundenJeWeiterer * Math.Max(0, leute.Count - 2)), standSteckt ? 0 : n, fehler, 1 - Math.Pow(1 - (w.Sturm || bruch ? a.KlemmtSchlecht : a.Klemmt), n));
    }

    /// <summary>Seilt über eine Stelle ab. Jede Seillänge kostet einen Haken, außer es steckt schon ein Stand.</summary>
    public Ergebnis SeileAb(IReadOnlyList<Geher> leute, Stelle st, DateOnly tag, double uhr, Zufall wurf, bool standSteckt = false)
    {
        (tag, uhr) = Verhaeltnisse.Zeit(tag, uhr);
        if (leute.Count > 0 && Ausstattung.Beste(leute, Teil.Seil) is null) return Nein(Hindernis.KeinSeil);
        if (leute.Count == 0) return Nein(Hindernis.KannNichtMehr);
        if (st.Pendel is not null || leute.Any(l => l.Tot || !l.Koerper.KannAbseilen)) return Nein(Hindernis.Abseilen);
        var (t, haken, fehler, klemmt) = FrageAbseilen(leute, st, tag, uhr, standSteckt);
        var a = new Lauf(leute, tag, uhr, wurf); var wie = new Vorgehen { Abwaerts = true };
        Durchlauf(a, st, wie, t, -1, null);
        if (a.Halt is null) for (int i = 0; i < leute.Count; i++) if (wurf.Random() < fehler[i]) { double nach = t * wurf.Random(); a.Neu(i, new Unfall(Unfallursache.Sturz, Unfallfolge.Tot, 100, false, nach, Grund: Sturzgrund.Abseilen, Halt: Sturzhalt.Abseilstand)); a.Stopp(nach, st.FeldVon); }
        bool fest = wurf.Random() < klemmt;
        return Fertig(a, st, wie, t, Ausgang.Geschafft, null, null, null, 0, Stueckart.Abseilen) with { Haken = haken, SeilKlemmt = fest && a.Halt is null };
    }

    /// <summary>Alle bleiben an einem Feld, warten, biwakieren oder bauen etwas. Gefahren von oben gelten dort wie überall.</summary>
    /// <param name="schlaeft">Schlafen sie, die Chance jedes Einzelnen, rechtzeitig aufzuwachen.</param>
    public Ergebnis Warte(IReadOnlyList<Geher> leute, int feld, DateOnly tag, double uhr, double stunden, Zufall wurf, Func<Geher, double>? schlaeft = null)
    {
        if (!(stunden >= 0) || double.IsInfinity(stunden)) throw new ArgumentOutOfRangeException(nameof(stunden), stunden, "So lange kann man nicht warten");
        (tag, uhr) = Verhaeltnisse.Zeit(tag, uhr);
        var st = new Stelle { Nr = -1, Glieder = new[] { new Glied(feld, 0, 0) }, LaengeM = 0, Hoehenmeter = 0, Wert = 0, Gefahr = 0, Ort = -1, Minuten = 0 };
        var a = new Lauf(leute, tag, uhr, wurf) { Schlaeft = schlaeft }; var wie = new Vorgehen();
        Durchlauf(a, st, wie, stunden, -1, null);
        return Fertig(a, st, wie, stunden, Ausgang.Geschafft, null, null, null, 0, Stueckart.Warten);
    }

    // ---- Stücke -----------------------------------------------------------------------------------------------------------------------------

    /// <summary>Wie die Stücke aussähen, wenn alles glattgeht. Damit schätzt man, was ein Weg an Energie kostet. Ändert nichts.</summary>
    public IReadOnlyList<Stueck> Vorschau(IReadOnlyList<Geher> leute, Stelle st, Vorgehen wie, DateOnly tag, double uhr, double stunden, bool abseilen = false)
    {
        (tag, uhr) = Verhaeltnisse.Zeit(tag, uhr); var a = new Lauf(leute, tag, uhr, Ohne);
        return Fertig(a, st, wie, stunden, Ausgang.Geschafft, null, null, null, 0, abseilen ? Stueckart.Abseilen : st.Klettern ? Stueckart.Klettern : null, true).Stuecke;
    }
    private static readonly Zufall Ohne = new(0);

    /// <summary>Macht aus dem, was passiert ist, für jeden ein Stück.</summary>
    private Ergebnis Fertig(Lauf a, Stelle st, Vorgehen wie, double stunden, Ausgang aus, Versuchsplan? plan, HashSet<int>? gescheitert, Spurstand[]? spur, int vorn, Stueckart? art = null, bool vorschau = false)
    {
        if (a.Halt is double halt) { stunden = halt + a.Dazu; aus = Ausgang.Unfall; }
        bool da = aus is Ausgang.Geschafft or Ausgang.Teilweise; int von = st.FeldVon, bis = da ? st.FeldBis : a.Halt is null ? von : a.HaltFeld;
        double hVon = _g.Z[von], hBis = _g.Z[bis], weg = da ? st.LaengeM : 0;
        if (a.Halt is double x && plan is null && st.LaengeM > 0) foreach (var g in st.Glieder) { if (g.Feld == a.HaltFeld) break; weg += g.LaengeM; }

        // Boden und Schnee, wie sie auf dem längsten Teil des Wegs sind
        var schnee = _v.Schnee(a.Tag, a.Uhr); var tiefe = new double[5]; var boden = new double[Enum.GetValues<Untergrund>().Length]; double fertig = 0, imSchnee = 0;
        for (int i = 0; i < st.Glieder.Length; i++)
        {
            int f = st.Glieder[i].Feld; double l = Math.Max(1, st.Glieder[i].LaengeM);
            var (tief, spurDa) = Stellenrechnung.Tiefe(schnee.Stufe(f), spur?[i] ?? Spurstand.Keine);
            if (st.Klettern && !(Rechnung.IstFirn(f) || Rechnung.IstEis(f))) tief = Schneestufe.Keiner;       // im steilen Fels hält kein Schnee auf
            tiefe[(int)tief] += l; boden[(int)Rechnung.Boden(f, a.Tag, a.Uhr)] += l;
            if (tief > Schneestufe.Keiner) { imSchnee += l; if (spurDa) fertig += l; }
        }
        var haupt = (Schneestufe)Array.IndexOf(tiefe, tiefe.Max()); bool inSpur = imSchnee > 0 && fertig * 2 >= imSchnee;
        double gehen = Rechnung.GehAnteil(st); var r = new Stueck[a.Leute.Count]; var stuetzt = plan is null && art is null ? Stuetzen(a.Leute, st) : null;
        for (int i = 0; i < r.Length; i++)
        {
            var g = a.Leute[i]; var k = plan?.Leute[i]; bool gesichert = (plan is not null || vorschau && st.Klettern && art == Stueckart.Klettern) && !wie.AmFixseil && Art(a.Leute, wie) == Seilart.Gesichert;
            double last = k?.LastAnteil ?? (vorschau && wie.Nachziehen ? 0 : Rechnung.LastAnteil(g, st, a.Tag, a.Uhr)); if (stuetzt?[i] == 2) last = Math.Max(1, last);
            var was = art ?? (st.Klettern ? wie.FixseilLegen && !k!.Vorn && Traegt(i) ? Stueckart.Sichern : Stueckart.Klettern : haupt > Schneestufe.Keiner && !inSpur ? Stueckart.Spuren : Stueckart.Gehen);
            r[i] = new Stueck
            {
                Kletterer = g.Wer.Nummer, Tag = a.Tag, Uhr = a.Uhr, Stunden = stunden, FeldVon = von, FeldBis = bis, HoeheVon = hVon, HoeheBis = hBis, Art = was, LaengeM = weg, Wert = st.Wert,
                Boden = (Untergrund)Array.IndexOf(boden, boden.Max()), Schnee = haupt, FertigeSpur = inSpur, Gangart = wie.Gangart, PlatzInReihe = was == Stueckart.Spuren ? Math.Min(4, (i - vorn + r.Length) % r.Length + 1) : 0,
                LastKg = wie.Nachziehen && (plan is not null || vorschau) ? 0 : g.LastKg, LastAnteil = last, GehAnteil = was == Stueckart.Klettern ? gehen : 0, Gesichert = gesichert, MitHaken = wie.MitHaken && (plan is not null || vorschau), AmFixseil = wie.AmFixseil && (plan is not null || vorschau),
                Ziehen = gesichert && k is not null && wie.Ziehen && r.Length > 1 && !Rechnung.Quergang(k!.Punkte.Feld) ? k.Vorn ? Ziehen.Zieht : Ziehen.WirdGezogen : Ziehen.Nein,
                StehtStunden = was is Stueckart.Warten or Stueckart.Sichern ? stunden : gesichert || was == Stueckart.Abseilen ? stunden * _r.StehtAmStand(r.Length) : 0,
                Fehlversuche = gescheitert?.Contains(i) == true ? 1 : 0, Ausgerutscht = a.Rutscht[i], Unfaelle = a.Unfaelle[i], Verloren = a.Verloren[i], WirdGestuetzt = stuetzt?[i] == 1, Stuetzt = stuetzt?[i] == 2,
            };
        }
        if (da && art is null && !vorschau)
        {
            var (tag, uhr) = Verhaeltnisse.Zeit(a.Tag, a.Uhr + stunden);
            foreach (var g in st.Glieder) if (Rechnung.AufSchnee(g.Feld, a.Tag, schnee.Stufe(g.Feld))) _welt.Spuren.Tritt(g.Feld, tag, uhr);
        }
        return new Ergebnis(aus, Hindernis.Keins, stunden, r) { Lawine = a.Lawine };

        // Beim Fixseile legen gehen zwei vorn, die anderen warten und tragen
        bool Traegt(int i) => Enumerable.Range(0, i).Count(j => !plan!.Leute[j].Vorn) >= 1;
    }
}
