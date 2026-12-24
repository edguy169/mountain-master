using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Bewegung;

/// <summary>
/// Bewegt Leute über eine Stelle (S3.1, S3.2, S3.5) und sagt vorher, wie es ausgehen kann. Ob jemand weitergeht oder umkehrt, entscheidet S4.
/// Jeder Aufruf ist ein Versuch. Klappt er nicht, stehen alle wieder am Anfang der Stelle, und man entscheidet neu. Für Spieler und alle anderen gilt dasselbe.
/// </summary>
public sealed partial class Unterwegs
{
    public Stellenrechnung Rechnung { get; }
    public Sicherung Sicherung { get; }
    public Gefahrenlage Gefahren { get; }
    public Treffer Treffer { get; }
    public Fixseile Fixseile { get; }
    public Seilschaften Seilschaften { get; }
    public Bewegungsregeln Regeln => _r;
    public WeltAmBerg Welt => _welt;
    private readonly Bewegungsregeln _r;
    private readonly Verhaeltnisse _v;
    private readonly Gelaende _g;
    private readonly WeltAmBerg _welt;
    private readonly double _verfehlt, _verfehltWeniger, _verfehltMehr, _verfehltNacht, _verfehltSchnell;

    public Unterwegs(Gefahrenlage gefahren, Stellenrechnung rechnung, System.Text.Json.JsonElement entscheiden)
    {
        Rechnung = rechnung; Gefahren = gefahren; Sicherung = new Sicherung(rechnung); Treffer = new Treffer(gefahren.R); _r = rechnung.R; _v = rechnung.V; _g = rechnung.G; _welt = _v.Welt;
        Fixseile = new Fixseile(_welt, _r); Seilschaften = new Seilschaften(_r);
        var e = entscheiden.GetProperty("verirren");
        _verfehlt = Bewegungsregeln.Z(e, "je_stelle_bei_orientierung_5"); _verfehltWeniger = Bewegungsregeln.Z(e, "je_punkt_weniger_mal"); _verfehltMehr = Bewegungsregeln.Z(e, "je_punkt_mehr_mal"); _verfehltNacht = Bewegungsregeln.Z(e, "nachts_mal"); _verfehltSchnell = Bewegungsregeln.Z(e, "schnell_mal");
    }

    /// <summary>Baut alles für eine Welt zusammen.</summary>
    public static Unterwegs Baue(Datenbestand daten, WeltAmBerg welt)
    {
        var r = new Bewegungsregeln(daten["bewegung"], daten["entscheiden_am_berg"]); var s = Rechne(daten, welt, r);
        return new Unterwegs(new Gefahrenlage(s, new Gefahrenregeln(daten["gefahren"])), s, daten["entscheiden_am_berg"]);
    }

    /// <summary>Die Rechnung für eine Stelle samt den Haken, die schon stecken.</summary>
    public static Stellenrechnung Rechne(Datenbestand daten, WeltAmBerg welt, Bewegungsregeln r)
    {
        var ohne = new Stellenrechnung(r, new Verhaeltnisse(welt, r, daten["wetter"]));
        return new Stellenrechnung(r, ohne.V) { Stecken = new Steckend(welt.Gelaende, new Steckregeln(daten["haken"], daten["wie_viel_los"]), r, welt.Ausruestung, ohne.Risse, welt.Jahr.Jahr) };
    }

    // ---- Planen -----------------------------------------------------------------------------------------------------------------------------

    /// <summary>Chance, die leichteste Linie zu verfehlen. Dann steht man an einer Stelle, die einen Punkt schwerer ist. Wer den Weg kennt, verfehlt sie bei guter Sicht nie.</summary>
    public double VerfehltChance(IReadOnlyList<Geher> leute, Wetterlage w, Gangart gang)
    {
        if (leute.Any(l => l.KenntWeg) && !w.SchlechteSicht) return 0;
        double o = leute.Max(l => l.Koennen(Faehigkeit.Orientierung)) - 5;
        return Math.Min(1, _verfehlt * Math.Pow(o < 0 ? _verfehltWeniger : _verfehltMehr, Math.Abs(o)) * (w.Dunkel ? _verfehltNacht : 1) * (gang == Gangart.Schnell ? _verfehltSchnell : 1));
    }

    /// <summary>Rechnet einen Versuch an einer Kletterstelle fertig durch. Würfelt nicht und verändert nichts.</summary>
    public Versuchsplan Plane(IReadOnlyList<Geher> leute, Stelle st, Vorgehen wie, DateOnly tag, double uhr, Stellenlauf? lauf = null)
    {
        if (leute.Any(l => l.Tot || l.Koerper.Klettern.Kann != Kann.Selbst)) return Versuchsplan.Nein(Hindernis.KannNichtMehr);
        bool nach = wie.Nachziehen && Ausstattung.Beste(leute, Teil.Nachzug) is not null;
        var last = leute.Select(l => nach ? 0 : Rechnung.LastAnteil(l, st, tag, uhr)).ToArray();
        if (last.Any(a => a > _r.LastHoechstens + 1e-9)) return Versuchsplan.Nein(Hindernis.ZuVielLast);
        if (wie.AmFixseil) return AmFixseil(leute, st, wie, tag, uhr, last);

        bool spur = Spur(st, tag, uhr) == Spurstand.Gut;
        double dazu = lauf?.Verfehlt == true ? -1 : 0; bool eigene = Ausstattung.Beste(leute, Teil.Felssicherung) is not null;
        Punktstand S(int i) => (wie.MitHaken ? Rechnung.MitHaken(leute[i], st, tag, uhr, eigene, wie.NeuBohren) : Rechnung.Summe(leute[i], st, tag, uhr, wie.Abwaerts, spur, last[i])).Plus(dazu);
        var art = leute.Count < 2 ? Seilart.OhneSeil : wie.Seil;
        if (wie.MitHaken || wie.FixseilLegen) art = Seilart.Gesichert;
        double um = leute.Any(l => l.Zuletzt is Seilart z && z != art) ? _r.UmstellenStunden : 0;       // wer anders sichert als zuletzt, verliert Zeit
        var stand = Enumerable.Range(0, leute.Count).Select(S).ToArray();
        if (wie.Gangart == Gangart.Vorsichtig && stand.Any(s => s.Summe < _r.VorsichtigAb)) return Versuchsplan.Nein(Hindernis.NichtVorsichtig);
        var plaene = new Kletterplan[leute.Count];
        double griff = wie.MitHaken ? 0 : st.Glieder.Where(g => _g.Fels[g.Feld] >= 3).Sum(g => _r.GriffBricht(Rechnung.Festigkeit(g.Feld, tag), g.LaengeM)) * (1 - _r.GriffHaelt(wie.Gangart));
        double Zeit(int i, Punktstand s) => Rechnung.KletterStunden(leute[i], st, s, art, tag, uhr, wie.Abwaerts, wie.Gangart, spur, last[i]);

        if (art == Seilart.OhneSeil)
        {
            double t = 0;
            for (int i = 0; i < leute.Count; i++)
            {
                var s = stand[i]; int wert = Rechnung.Schwerster(s.Feld);
                s = s.Plus(-_r.NervenAbzug(leute[i].Koennen(Faehigkeit.Nerven), s.Summe));
                double p = _r.Klappt(s.Summe, wie.Gangart), q = _r.Sturz(s.Summe, wie.Gangart);
                plaene[i] = new Kletterplan(leute[i], false, true, s, p, q + (1 - p - q) * _r.AbsturzOhneSeil(wert), griff, Sicherung.FaelltOhneSeil(leute[i], st, s.Feld, lauf?.UeberBoden ?? 1000, tag, uhr), false, last[i]);
                if (lauf?.IstOben(leute[i]) != true) t = Math.Max(t, Zeit(i, s));
            }
            return new Versuchsplan(Hindernis.Keins, t + um, plaene, 0);
        }

        if (Ausstattung.Beste(leute, Teil.Seil) is not { } seil) return Versuchsplan.Nein(Hindernis.KeinSeil);
        if (art == Seilart.Gleichzeitig)
        {
            // Es zählt der Schwächste. Fällt er und das Seil hält nicht, reißt er die anderen mit
            int schwach = 0; double t = 0;
            for (int i = 0; i < leute.Count; i++) { if (stand[i].Summe < stand[schwach].Summe) schwach = i; t = Math.Max(t, Zeit(i, stand[i])); }
            for (int i = 0; i < leute.Count; i++)
            {
                bool er = i == schwach;
                plaene[i] = new Kletterplan(leute[i], false, er, stand[i], er ? _r.Klappt(stand[i].Summe, wie.Gangart) : 1, er ? _r.Sturz(stand[i].Summe, wie.Gangart) : 0, er ? griff : 0,
                    er ? Sicherung.FaelltGleichzeitig(leute, leute[i], leute[i == 0 ? 1 : 0], stand[i].Feld, tag, uhr) : Sturzausgang.Nichts, true, last[i]);
            }
            return new Versuchsplan(Hindernis.Keins, t + um, plaene, 0);
        }

        // Einer klettert, einer sichert. Der Bessere geht vor, beim Abklettern kommt er zuletzt
        if (wie.MitHaken && !Rechnung.HakenMoeglich(leute, st)) return Versuchsplan.Nein(Hindernis.KeineHaken);
        if (!Sicherung.SichernMoeglich(leute, st)) return Versuchsplan.Nein(Hindernis.KeineSicherung);
        int vorn = wie.Vorn ?? Enumerable.Range(0, leute.Count).OrderByDescending(i => stand[i].Summe).ThenBy(i => i).First();
        if (wie.FixseilLegen && stand[vorn].Summe < _r.Fixseil.LegenAb) return Versuchsplan.Nein(Hindernis.NichtGutGenug);
        var z = Sicherung.Legt(leute, leute[vorn], stand[vorn], tag, uhr, wie.Gangart, wie.Gefuehlt, wie.MitHaken, wie.NeuBohren);
        bool quer = Rechnung.Quergang(stand[vorn].Feld); double stunden = 0, haken = 0, bohr = 0, sicherung = 0;
        double partner = leute.Where((_, i) => i != vorn).Max(l => l.Koennen(Faehigkeit.Kraft));
        for (int i = 0; i < leute.Count; i++)
        {
            var s = stand[i];
            if (i == vorn)
            {
                plaene[i] = new Kletterplan(leute[i], true, true, s, _r.Klappt(s.Summe, wie.Gangart), _r.Sturz(s.Summe, wie.Gangart), griff, Sicherung.Faellt(z, seil, partner), true, last[i]);
                stunden = Math.Max(stunden, wie.MitHaken ? 0 : Zeit(i, s));
                continue;
            }
            bool klemmen = leute[i].Ausstattung.Hat(Teil.Steigklemmen) && !quer && !wie.Abwaerts || wie.FixseilLegen;
            // Am Seil von oben hat er einen Punkt mehr, gezogen noch einen. Im Quergang hilft ihm das Seil nicht, und er pendelt
            if (!quer) s = s.Plus(wie.Ziehen ? 2 : 1);
            double rutscht = klemmen && leute[i].Ausstattung[Teil.Steigklemmen]?.Angeschlagen == true ? 1 - Math.Pow(1 - _r.SteigklemmenRutschen, st.LaengeM / _r.Sichern.SeillaengeM) : 0;
            plaene[i] = new Kletterplan(leute[i], false, !klemmen, s, klemmen ? 1 : _r.Klappt(s.Summe, wie.Gangart), klemmen ? 0 : _r.Sturz(s.Summe, wie.Gangart), klemmen ? rutscht : quer ? griff : 0,
                quer ? Sicherung.Faellt(z, seil, partner) : klemmen ? Sicherung.Faellt(new Zwischensicherung(0, 0, 1, 0), seil, 0) : Sturzausgang.Nichts, quer, last[i]);
            if (!klemmen && !wie.MitHaken) stunden = Math.Max(stunden, Zeit(i, s));
        }
        if (wie.MitHaken)
        {
            var fs = Ausstattung.Beste(leute, Teil.Felssicherung); var leiter = Ausstattung.Beste(leute, Teil.Trittleitern)!;
            stunden = Rechnung.HakenStunden(leute[vorn], st, stand[vorn], fs, leiter, wie.NeueLinie, wie.NeuBohren) * (nach ? 1 : _r.LastZeit(last.Max()));
            // Nur wo nichts steckt, lässt man selbst etwas zurück. Bohrhaken bleiben alle, von den anderen ein Teil
            foreach (var g in st.Glieder)
            {
                if (_g.Fels[g.Feld] < 3) continue;
                double selbst = (1 - Rechnung.Steckt(g.Feld, eigene, wie.NeuBohren).Anteil) * g.LaengeM;
                if (Rechnung.Risse(g.Feld) == 4) bohr += selbst / _r.Haken.MeterJeTeil;
                else { double n = (fs?.Werte.HakenVerlust ?? 0) * selbst / 100; haken += n; if (Rechnung.Stecken?.NurSicherung(st.Linie, g.Feld, true) == true) sicherung += n; }
            }
        }
        else
        {
            // Das übliche Sichern steckt schon in der Zeit. Schneller als gleichzeitig am Seil geht es nie (Annahme)
            double schnellstens = Rechnung.KletterStunden(leute[vorn], st, stand[vorn], Seilart.Gleichzeitig, tag, uhr, wie.Abwaerts, wie.Gangart, spur, last[vorn]);
            stunden = Math.Max(schnellstens, stunden + z.StundenDazu * st.LaengeM / _r.Sichern.SeillaengeM);
            // Auch von den Haken zum Sichern bleibt ein Teil stecken, aber nur, wo er selbst welche schlagen muss
            if (Rechnung.Stecken is { } stecken && Ausstattung.Beste(leute, Teil.Felssicherung) is { } fs)
                foreach (var g in st.Glieder)
                {
                    if (_g.Fels[g.Feld] < 3 || Rechnung.Risse(g.Feld) == 4) continue;
                    double n = fs.Werte.HakenVerlust * stecken.AbstandM / 100 * stecken.SchlaegtJeM(g.Feld, true) * g.LaengeM;
                    haken += n; if (stecken.NurSicherung(st.Linie, g.Feld, false)) sicherung += n;
                }
        }
        if (wie.FixseilLegen)
        {
            double? l = Seilschaften.LastBeimSeillegen(leute.Count, st.LaengeM, leute.Average(x => x.Koennen(Faehigkeit.Kraft)), _g.Z[st.FeldVon], Fixseile.KgJeStueck);
            if (l is null) return Versuchsplan.Nein(Hindernis.ZuVielLast);
            stunden *= _r.Fixseil.LegenMal * l.Value;
        }
        else if (leute.Count > 2) stunden *= _r.ZuDrittMal;
        if (nach) { var n = Ausstattung.Beste(leute, Teil.Nachzug)!; stunden *= n.Angeschlagen ? _r.NachzugAltZeit : n.Werte.Zeit; }
        if (wie.Ziehen && !quer) stunden += _r.ZiehenStunden * (leute.Count - 1);
        return new Versuchsplan(Hindernis.Keins, stunden + um, plaene, haken + bohr, bohr, sicherung);
    }

    private Versuchsplan AmFixseil(IReadOnlyList<Geher> leute, Stelle st, Vorgehen wie, DateOnly tag, double uhr, double[] last)
    {
        if (!Fixseile.Liegt(st)) return Versuchsplan.Nein(Hindernis.KeinFixseil);
        var stuecke = Fixseile.An(st, tag); double haelt = 1, t = 0;
        foreach (var s in stuecke) haelt *= 1 - s.Reisst(_r.Fixseil);
        var p = new Kletterplan[leute.Count];
        for (int i = 0; i < p.Length; i++)
        {
            p[i] = new Kletterplan(leute[i], false, false, new Punktstand(10, st.FeldVon, double.NaN, double.NaN), 1, 0, 1 - haelt, Fixseile.Riss(leute[i], st.FeldVon, Sicherung, Rechnung, tag, uhr), false, last[i]);
            t = Math.Max(t, Rechnung.FixseilStunden(leute[i], st, tag, uhr, wie.Abwaerts, last[i]));
        }
        return new Versuchsplan(Hindernis.Keins, t, p, 0);
    }

    /// <summary>Die schlechteste Spur auf den Feldern der Stelle, auf denen Schnee liegt.</summary>
    private Spurstand Spur(Stelle st, DateOnly tag, double uhr)
    {
        if (_welt.Spuren.Anzahl == 0) return Spurstand.Keine;
        var (d, h) = Verhaeltnisse.Zeit(tag, uhr); var schlecht = Spurstand.Gut; bool eine = false;
        foreach (var g in st.Glieder) if (Rechnung.IstFirn(g.Feld) || Rechnung.IstEis(g.Feld)) { eine = true; var s = _welt.Spuren.Stand(g.Feld, d, h); if (s != Spurstand.Gut) schlecht = s; }
        return eine ? schlecht : Spurstand.Keine;
    }

    // ---- Fragen -----------------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Wie es an dieser Stelle steht, ohne zu würfeln: Dauer, Chance und was jedem droht. Mit einer Karte zählt nur, was derjenige weiß (P168).
    /// </summary>
    /// <param name="karte">Die Karte dessen, der schätzt. Ohne Angabe zählt, was wirklich da ist.</param>
    /// <param name="hoechstens">So oft würde er es versuchen.</param>
    public Aussicht Frage(IReadOnlyList<Geher> leute, Stelle st, Vorgehen wie, DateOnly tag, double uhr, Stellenlauf? lauf = null, EigeneKarte? karte = null, int hoechstens = 5)
    {
        // Noch nicht gewürfelt, ob sie die leichteste Linie finden: Dann zählt beides, so oft es vorkommt
        double v = st.Klettern && lauf?.Verfehlt is null ? VerfehltChance(leute, _v.Um(st.FeldVon, tag, uhr), wie.Gangart) : 0;
        if (v <= 0) return FrageAuf(leute, st, wie, tag, uhr, lauf, karte, hoechstens);
        Aussicht a = FrageAuf(leute, st, wie, tag, uhr, Stellenlauf.Mit(lauf, false), karte, hoechstens), b = FrageAuf(leute, st, wie, tag, uhr, Stellenlauf.Mit(lauf, true), karte, hoechstens);
        if (a.Hindernis != Hindernis.Keins || b.Hindernis != Hindernis.Keins) return a;
        double M(double x, double y) => (1 - v) * x + v * y;
        return new Aussicht(Hindernis.Keins, M(a.Stunden, b.Stunden), M(a.Klappt, b.Klappt), M(a.AmEnde, b.AmEnde), M(a.Fehlversuche, b.Fehlversuche), a.JeKletterer.Zip(b.JeKletterer, (x, y) => x.Gemischt(y, v)).ToArray());
    }

    private Aussicht FrageAuf(IReadOnlyList<Geher> leute, Stelle st, Vorgehen wie, DateOnly tag, double uhr, Stellenlauf? lauf, EigeneKarte? karte, int hoechstens)
    {
        double stunden, klappt = 1, ende = 1, fehl = 0;
        var sturz = new Sturzausgang[leute.Count]; double[] seil = new double[leute.Count], seilTot = new double[leute.Count];
        if (!st.Klettern) stunden = Gehzeit(leute, st, wie, tag, uhr, null, out _) ;
        else
        {
            var plan = Plane(leute, st, wie, tag, uhr, lauf);
            if (!plan.Geht) return new Aussicht(plan.Hindernis, 0, 0, 0, 0, Array.Empty<Bedrohung>());
            for (int i = 0; i < plan.Leute.Count; i++)
            {
                var k = plan.Leute[i];
                if (lauf?.IstOben(k.Wer) == true) continue;
                // Bis es klappt, er aufgibt oder schwer verletzt ist: p klappt, der Rest sind Fehlversuche
                double aus = k.Sturz * k.Ausgang.Schlimm, c = Math.Clamp(1 - k.Klappt - aus, 0, 1), n = c >= 1 ? hoechstens : (1 - Math.Pow(c, hoechstens)) / (1 - c), p = k.Klappt * n;
                double stuerze = k.Sturz * n + k.Griff * p;
                klappt *= k.Klappt * (1 - k.Griff); ende *= p; fehl += Math.Max(0, n - p);
                if (wie.AmFixseil) { seil[i] = k.Griff * k.Ausgang.Schlimm; seilTot[i] = k.Griff * k.Ausgang.TotGesamt; continue; }
                sturz[i] = sturz[i].Und(k.Ausgang.Mal(stuerze));
                if (k.Mit) for (int j = 0; j < sturz.Length; j++) if (j != i) sturz[j] = sturz[j].Und(Sturzausgang.NurAbsturz.Mal(stuerze * k.Ausgang.Absturz));
            }
            stunden = plan.Stunden * (wie.MitHaken && lauf is not null ? 1 - lauf.Fortschritt : 1) + fehl * _r.FehlversuchStunden;
        }
        var droht = new Bedrohung[leute.Count];
        var ge = Drohen(leute, st, wie, tag, uhr, stunden, karte);
        for (int i = 0; i < droht.Length; i++)
        {
            double sch = Math.Min(1, sturz[i].Schlimm);
            droht[i] = ge[i] with { Sturz = 1 - (1 - sch) * (1 - ge[i].Sturz), Fixseil = Math.Min(1, seil[i]), Tot = 1 - (1 - Math.Min(1, sturz[i].TotGesamt + seilTot[i])) * (1 - ge[i].Tot) };
        }
        return new Aussicht(Hindernis.Keins, stunden, klappt, ende, fehl, droht);
    }

    /// <summary>Die Gefahren einer Stelle für jeden, der dabei ist.</summary>
    private Bedrohung[] Drohen(IReadOnlyList<Geher> leute, Stelle st, Vorgehen wie, DateOnly tag, double uhr, double stunden, EigeneKarte? karte)
    {
        var r = new Bedrohung[leute.Count]; var g = Gefahren.R; double ab = uhr; var nummern = leute.Select(l => l.Wer.Nummer).ToArray(); int glied = -1;
        bool ohneSeil = wie.Seil == Seilart.OhneSeil || leute.Count < 2;
        foreach (var x in st.Glieder)
        {
            int f = x.Feld; glied++; double h = st.LaengeM > 0 ? stunden * x.LaengeM / st.LaengeM : 0, m = x.LaengeM / 100;
            for (int i = 0; i < r.Length; i++)
            {
                bool vorn = i == 0;      // in Spalten und auf Wechten zählt, wer vorn geht
                var e = karte is null ? Gefahren.Echt(f, tag, ab, nummern) : Gefahren.Gesehen(f, tag, ab, leute[i], karte);
                var se = Treffer.Serac(_g.Steil[f]); var stein = Treffer.Stein(); int helfer = leute.Count - 1;
                double lawTot = Treffer.LawineTot(_g.LawinenWand[f] != 0, 0, null), law = e.Lawine * h + e.LawineLoesen * m * (wie.Gangart == Gangart.Schnell ? g.SchnellMal : 1);
                if (wie.Einzeln && helfer > 0) lawTot = Treffer.LawineTot(_g.LawinenWand[f] != 0, helfer, Treffer.Suchgeraet(leute[i], leute.Where((_, j) => j != i), null));
                double wirft = ohneSeil && st.Klettern ? stein.Schwer + stein.Leicht * g.SteinLeichtFaellt : 0;      // aus der Wand geworfen
                var wm = Treffer.WechteVonOben(_g.Steil[f], false); var wg = Treffer.WechteVonOben(_g.Steil[f], true);
                double spalte = 0, spalteTot = 0, wechte = 0;
                if (vorn && e.Spalte > 0)
                {
                    double p = Gefahren.SpalteJe100(f, _v.Um(f, tag, ab), tag, ab, leute[0].Koennen(Faehigkeit.Risiko), false) * Gefahren.SpaltenM(st, glied); var s = Treffer.Spalte(AmSeil(leute, wie));
                    spalte = p * (s.Tot + s.Schwer); spalteTot = p * s.Tot;
                }
                if (e.Wechte > 0)
                {
                    // Hat er sie nicht gesehen, weiß er nichts davon. In der Wirklichkeit zählt, ob einer sie erkennt
                    double sieht = 1 - leute.Aggregate(1.0, (a, l) => a * (1 - Gefahren.SiehtChance(l.Koennen(Faehigkeit.Risiko), _v.Um(f, tag, ab).SchlechteSicht)));
                    double p = e.Wechte * m * (karte is null ? 1 - sieht * (1 - g.WechteErkannt) : 1); bool gross = _g.Wechte[f] >= 3;
                    double mit = gross ? g.WechteBeide : 0, faellt = AmSeil(leute, wie) < 2 ? 1 : mit + (1 - mit) * (1 - g.WechtePartner);
                    wechte = vorn ? p * faellt : AmSeil(leute, wie) < 2 ? 0 : p * mit;
                }
                double um = wm.Tot * e.WechteMittel * h + wg.Tot * e.WechteGross * h;
                r[i] = r[i].Dann(new Bedrohung(0, e.Stein * h * Math.Max(stein.Tot + stein.Schwer, stein.Tot + wirft), Math.Min(1, law * (lawTot + (1 - lawTot) * g.Mitgerissen.Schwer)), e.Serac * h * (se.Tot + se.Schwer), spalte,
                    Math.Min(1, wechte + (wm.Tot + wm.Schwer) * e.WechteMittel * h + (wg.Tot + wg.Schwer) * e.WechteGross * h), 0, e.Blitz * h * (_r.BlitzTot + (1 - _r.BlitzTot) / 2),
                    Math.Min(1, e.Stein * h * (stein.Tot + wirft) + law * lawTot + e.Serac * h * se.Tot + spalteTot + wechte + um + e.Blitz * h * _r.BlitzTot)));
            }
            ab += h;
        }
        return r;
    }

    private static int AmSeil(IReadOnlyList<Geher> leute, Vorgehen wie) => wie.Seil == Seilart.OhneSeil || Ausstattung.Beste(leute, Teil.Seil) is null ? 1 : leute.Count;
}
