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
        Rechnung = rechnung; Gefahren = gefahren; Sicherung = new Sicherung(rechnung); Treffer = new Treffer(gefahren.R); _r = rechnung.R; _v = rechnung.V; _g = rechnung.G; _welt = _v.Welt; _g.Pendeln = _r.Pendeln;
        Fixseile = new Fixseile(_welt, _r); Seilschaften = new Seilschaften(_r);
        var e = entscheiden.GetProperty("verirren");
        _verfehlt = Bewegungsregeln.Z(e, "je_stelle_bei_orientierung_5"); _verfehltWeniger = Bewegungsregeln.Z(e, "je_punkt_weniger_mal"); _verfehltMehr = Bewegungsregeln.Z(e, "je_punkt_mehr_mal"); _verfehltNacht = Bewegungsregeln.Z(e, "nachts_mal"); AufDemWegMal = Bewegungsregeln.Z(e, "auf_dem_weg_mal"); _verfehltSchnell = Bewegungsregeln.Z(e, "schnell_mal");
    }

    /// <summary>Baut alles für eine Welt zusammen.</summary>
    public static Unterwegs Baue(Datenbestand daten, WeltAmBerg welt)
    {
        var r = daten.Einmal(() => new Bewegungsregeln(daten["bewegung"], daten["entscheiden_am_berg"])); var s = Rechne(daten, welt, r);
        return new Unterwegs(new Gefahrenlage(s, daten.Einmal(() => new Gefahrenregeln(daten["gefahren"]))), s, daten["entscheiden_am_berg"]);
    }

    /// <summary>Die Rechnung für eine Stelle samt den Haken, die schon stecken.</summary>
    public static Stellenrechnung Rechne(Datenbestand daten, WeltAmBerg welt, Bewegungsregeln r)
    {
        var ohne = new Stellenrechnung(r, new Verhaeltnisse(welt, r));
        return new Stellenrechnung(r, ohne.V) { Stecken = new Steckend(welt.Gelaende, daten.Einmal(() => new Steckregeln(daten["haken"], daten["wie_viel_los"])), r, welt.Ausruestung, ohne.Risse, welt.Jahr.Jahr) };
    }

    /// <summary>So viel seltener verläuft man sich auf einem markierten Weg oder in einer Spur (X5).</summary>
    public double AufDemWegMal { get; }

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
        if (leute.Count == 0 || leute.Any(l => l.Tot || l.Koerper.Klettern.Kann != Kann.Selbst)) return Versuchsplan.Nein(Hindernis.KannNichtMehr);
        bool nach = wie.Nachziehen && Ausstattung.Beste(leute, Teil.Nachzug) is not null;
        var last = leute.Select(l => nach ? 0 : Rechnung.LastAnteil(l, st, tag, uhr)).ToArray();
        if (last.Any(a => a > _r.LastHoechstens + 1e-9)) return Versuchsplan.Nein(Hindernis.ZuVielLast);
        if (st.Pendel is { } pendel) return Pendle(leute, st, pendel, wie, tag, uhr, last, lauf);
        if (wie.AmFixseil) return AmFixseil(leute, st, wie, tag, uhr, last);

        bool spur = Spur(st, tag, uhr) == Spurstand.Gut;
        double dazu = lauf?.Verfehlt == true ? -1 : 0; bool eigene = Ausstattung.Beste(leute, Teil.Felssicherung) is not null;
        Punktstand S(int i) => (wie.MitHaken ? Rechnung.MitHaken(leute[i], st, tag, uhr, eigene, wie.NeuBohren) : Rechnung.Summe(leute[i], st, tag, uhr, wie.Abwaerts, spur, last[i])).Plus(dazu);
        var art = Art(leute, wie);
        double um = leute.Any(l => l.Zuletzt is Seilart z && z != art) ? _r.UmstellenStunden : 0;       // wer anders sichert als zuletzt, verliert Zeit
        var stand = Enumerable.Range(0, leute.Count).Select(S).ToArray();
        if (wie.Gangart == Gangart.Vorsichtig && stand.Any(s => s.Summe < _r.VorsichtigAb)) return Versuchsplan.Nein(Hindernis.NichtVorsichtig);
        var plaene = new Kletterplan[leute.Count];
        double bricht = wie.MitHaken ? 0 : st.Glieder.Where(g => _g.Fels[g.Feld] >= 3).Sum(g => _r.GriffBricht(Rechnung.Festigkeit(g.Feld, tag), g.LaengeM));
        double Griff(double summe) => wie.MitHaken ? 0 : st.Glieder.Where(g => _g.Fels[g.Feld] >= 3).Sum(g => { int fest = Rechnung.Festigkeit(g.Feld, tag); return _r.GriffBricht(fest, g.LaengeM) * _r.HaeltNicht(wie.Gangart, summe, fest); });
        // Ein Fuß oder eine Hand rutscht ab, mit und ohne Seil gleich oft (Merkliste 38). An Haken hängt er, da zählt es nicht
        double gleitet = wie.MitHaken ? 0 : 1 - (1 - _r.Rutscht(st.Glieder.Where(g => Rechnung.Schwerster(g.Feld) >= 3).Sum(g => g.LaengeM))) * st.Glieder.Where(g => Rechnung.Schwerster(g.Feld) >= 3 && Rechnung.OrkanWirftUm(g.Feld, tag, uhr)).Aggregate(1.0, (a, g) => a * Math.Pow(1 - _r.WirftUmJe100, g.LaengeM / 100));
        double Weg(double summe) => gleitet * _r.RutschtWeg(wie.Gangart, summe);
        double Zeit(int i, Punktstand s) => Rechnung.KletterStunden(leute[i], st, s, art, tag, uhr, wie.Abwaerts, wie.Gangart, spur, last[i]);

        if (art == Seilart.OhneSeil)
        {
            double t = 0;
            for (int i = 0; i < leute.Count; i++)
            {
                var s = stand[i]; int wert = Rechnung.Schwerster(s.Feld);
                s = s.Plus(-_r.NervenAbzug(leute[i].Koennen(Faehigkeit.Nerven), s.Summe));
                double p = _r.Klappt(s.Summe, wie.Gangart), q = _r.Sturz(s.Summe, wie.Gangart);
                plaene[i] = new Kletterplan(leute[i], false, true, s, p, q + (1 - p - q) * _r.AbsturzOhneSeil(wert), Griff(s.Summe) + Weg(s.Summe), Sicherung.FaelltOhneSeil(leute[i], st, s.Feld, lauf?.UeberBoden ?? 1000, tag, uhr), false, last[i]) { Rutscht = Weg(s.Summe) };
                if (lauf?.IstOben(leute[i]) != true) t = Math.Max(t, Zeit(i, s));
            }
            return new Versuchsplan(Hindernis.Keins, t + um, plaene, 0, GriffGehalten: bricht - Griff(stand.Max(x => x.Summe))) { RutschtGehalten = gleitet - Weg(stand.Max(x => x.Summe)) };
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
                plaene[i] = new Kletterplan(leute[i], false, er, stand[i], er ? _r.Klappt(stand[i].Summe, wie.Gangart) : 1, er ? _r.Sturz(stand[i].Summe, wie.Gangart) : 0, er ? Griff(stand[i].Summe) + Weg(stand[i].Summe) : 0,
                    er ? Sicherung.FaelltGleichzeitig(leute, leute[i], leute[i == 0 ? 1 : 0], stand[i].Feld, tag, uhr) : Sturzausgang.Nichts, true, last[i]) { Rutscht = er ? Weg(stand[i].Summe) : 0 };
            }
            return new Versuchsplan(Hindernis.Keins, t + um, plaene, 0, GriffGehalten: bricht - Griff(stand[schwach].Summe)) { RutschtGehalten = gleitet - Weg(stand[schwach].Summe) };
        }

        // Einer klettert, einer sichert. Der Bessere geht vor, beim Abklettern kommt er zuletzt
        if (wie.MitHaken && !Rechnung.HakenMoeglich(leute, st)) return Versuchsplan.Nein(Hindernis.KeineHaken);
        if (!Sicherung.SichernMoeglich(leute, st) || wie.FixseilLegen && leute.Count < 2) return Versuchsplan.Nein(Hindernis.KeineSicherung);
        int vorn = wie.Vorn ?? Enumerable.Range(0, leute.Count).OrderByDescending(i => stand[i].Summe).ThenBy(i => i).First();
        if (wie.FixseilLegen && stand[vorn].Summe < _r.Fixseil.LegenAb) return Versuchsplan.Nein(Hindernis.NichtGutGenug);
        var z = Sicherung.Legt(leute, leute[vorn], stand[vorn], tag, uhr, wie.Gangart, wie.Gefuehlt, wie.MitHaken, wie.NeuBohren);
        bool quer = Rechnung.Quergang(stand[vorn].Feld); double stunden = 0, haken = 0, bohr = 0, sicherung = 0;
        double partner = leute.Where((_, i) => i != vorn).Select(l => l.Koennen(Faehigkeit.Kraft)).DefaultIfEmpty(0).Max();       // allein hält ihn am Ende niemand
        for (int i = 0; i < leute.Count; i++)
        {
            var s = stand[i];
            if (i == vorn)
            {
                plaene[i] = new Kletterplan(leute[i], true, true, s, _r.Klappt(s.Summe, wie.Gangart), _r.Sturz(s.Summe, wie.Gangart), Griff(s.Summe), Sicherung.Faellt(z, seil, partner), true, last[i]);
                stunden = Math.Max(stunden, wie.MitHaken ? 0 : Zeit(i, s));
                continue;
            }
            bool klemmen = leute[i].Ausstattung.Hat(Teil.Steigklemmen) && !quer && !wie.Abwaerts || wie.FixseilLegen;
            // Am Seil von oben hat er einen Punkt mehr, gezogen noch einen. Im Quergang hilft ihm das Seil nicht, und er pendelt
            if (!quer) s = s.Plus(wie.Ziehen ? 2 : 1);
            double rutscht = klemmen && leute[i].Ausstattung[Teil.Steigklemmen]?.Angeschlagen == true ? 1 - Math.Pow(1 - _r.SteigklemmenRutschen, st.LaengeM / _r.Sichern.SeillaengeM) : 0;
            plaene[i] = new Kletterplan(leute[i], false, !klemmen, s, klemmen ? 1 : _r.Klappt(s.Summe, wie.Gangart), klemmen ? 0 : _r.Sturz(s.Summe, wie.Gangart), klemmen ? rutscht : quer ? Griff(s.Summe) : 0,
                quer ? Sicherung.Faellt(z, seil, partner) : klemmen ? Sicherung.Faellt(new Zwischensicherung(0, 0, 1, 0), seil, 0) : Sturzausgang.Nichts, quer, last[i]);
            if (!klemmen && !wie.MitHaken) stunden = Math.Max(stunden, Zeit(i, s));
        }
        if (wie.MitHaken)
        {
            var fs = Ausstattung.Beste(leute, Teil.Felssicherung); var leiter = Ausstattung.Beste(leute, Teil.Trittleitern)!;
            stunden = Rechnung.HakenStunden(leute[vorn], st, stand[vorn], fs, leiter, wie.NeueLinie, wie.NeuBohren, Rechnung.Summe(leute[vorn], st, tag, uhr).Summe) * (nach ? 1 : _r.LastZeit(last.Max()));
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
            stunden = z.Dauert(stunden, schnellstens, st.LaengeM / _r.Sichern.SeillaengeM, _r.Sichern.Normal / 60);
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
        double rutschen = gleitet * plaene.Count(p => p.Wuerfelt) * _r.RutschtFehlversuch * _r.FehlversuchStunden;      // am Seil hängt er sich rein, schüttelt aus und klettert weiter
        return new Versuchsplan(Hindernis.Keins, stunden + um + rutschen, plaene, haken + bohr, bohr, sicherung, bricht - Griff(stand[vorn].Summe), z) { RutschtGehalten = gleitet, RutschtStunden = rutschen };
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
        // Viel Neuschnee begräbt sie, dann muss man sie erst ausgraben
        double begraben = stuecke.Count == 0 ? 0 : stuecke.Count(s => Fixseile.Begraben(s, tag, uhr)) / (double)stuecke.Count;
        return new Versuchsplan(Hindernis.Keins, t * (1 + begraben * _r.Fixseil.LegenMal * _r.Fixseil.AusgrabenMal), p, 0);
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
    /// <param name="vorderster">Wer beim Gehen vorn ist, wie bei <see cref="Versuche"/>.</param>
    public Aussicht Frage(IReadOnlyList<Geher> leute, Stelle st, Vorgehen wie, DateOnly tag, double uhr, Stellenlauf? lauf = null, EigeneKarte? karte = null, int hoechstens = 5, int vorderster = 0) =>
        Frage(leute, st, wie, tag, uhr, lauf, karte is null ? null : new Blickende(leute, _ => karte, false), hoechstens, vorderster);

    /// <summary>
    /// Dasselbe für eine Gruppe, die miteinander redet: Erkennt einer eine Gefahr, wissen es alle (P170).
    /// </summary>
    /// <param name="karten">Die Karten der Leute, in derselben Reihenfolge.</param>
    public Aussicht FrageGemeinsam(IReadOnlyList<Geher> leute, Stelle st, Vorgehen wie, DateOnly tag, double uhr, Stellenlauf? lauf, IReadOnlyList<EigeneKarte> karten, int hoechstens = 5, int vorderster = 0) =>
        Frage(leute, st, wie, tag, uhr, lauf, new Blickende(leute, i => karten[i], true), hoechstens, vorderster);

    /// <summary>Nur das Klettern selbst, ohne das, was von außen kommt. Damit vergleicht man schnell mehrere Arten, eine Stelle anzugehen.</summary>
    public Aussicht FrageNurKlettern(IReadOnlyList<Geher> leute, Stelle st, Vorgehen wie, DateOnly tag, double uhr, Stellenlauf? lauf, int hoechstens = 5) =>
        Frage(leute, st, wie, tag, uhr, lauf, Niemand, hoechstens, 0);
    private static readonly Blickende Niemand = new(Array.Empty<Geher>(), _ => throw new InvalidOperationException(), false);

    /// <summary>Wer hinschaut und was er weiß.</summary>
    private sealed record Blickende(IReadOnlyList<Geher> Leute, Func<int, EigeneKarte> Karte, bool Alle);

    private Aussicht Frage(IReadOnlyList<Geher> leute, Stelle st, Vorgehen wie, DateOnly tag, double uhr, Stellenlauf? lauf, Blickende? karte, int hoechstens, int vorderster)
    {
        if (leute.Count == 0) return Aussicht.Nein(Hindernis.KannNichtMehr);
        // Noch nicht gewürfelt, ob sie die leichteste Linie finden: Dann zählt beides, so oft es vorkommt
        double v = st.Klettern && lauf?.Verfehlt is null ? VerfehltChance(leute, _v.Um(st.FeldVon, tag, uhr), wie.Gangart) : 0;
        if (v <= 0) return FrageAuf(leute, st, wie, tag, uhr, lauf, karte, hoechstens, vorderster);
        Aussicht a = FrageAuf(leute, st, wie, tag, uhr, Stellenlauf.Mit(lauf, false), karte, hoechstens, vorderster), b = FrageAuf(leute, st, wie, tag, uhr, Stellenlauf.Mit(lauf, true), karte, hoechstens, vorderster);
        if (a.Hindernis != Hindernis.Keins || b.Hindernis != Hindernis.Keins) return a;
        double M(double x, double y) => (1 - v) * x + v * y;
        return new Aussicht(Hindernis.Keins, M(a.Stunden, b.Stunden), M(a.Klappt, b.Klappt), M(a.AmEnde, b.AmEnde), M(a.Fehlversuche, b.Fehlversuche), a.JeKletterer.Zip(b.JeKletterer, (x, y) => x.Gemischt(y, v)).ToArray());
    }

    /// <summary>So oft wirft ihn der Orkan auf diesem Stück zu Fuß um, und er kann sich nicht mehr halten. Ob er sich hält, rechnet wie beim Ausrutschen an der Wand (WETTER Punkt 1).</summary>
    private double WirftUm(IReadOnlyList<Geher> leute, Vorgehen wie, int f, double m, DateOnly tag, double uhr, int i) =>
        leute[i].Tot || !Rechnung.OrkanWirftUm(f, tag, uhr) ? 0 : (1 - Math.Pow(1 - _r.WirftUmJe100, m)) * _r.RutschtWeg(wie.Gangart, Rechnung.Summe(leute[i], f, tag, uhr, wie.Abwaerts).Summe);
    private Sturzausgang NachDemUmwerfen(IReadOnlyList<Geher> leute, Stelle st, int f, DateOnly tag, double uhr, int i, bool amSeil) => amSeil ? Sicherung.FaelltGleichzeitig(leute, leute[i], leute[i == 0 ? 1 : 0], f, tag, uhr) : Sicherung.FaelltOhneSeil(leute[i], st, f, 1000, tag, uhr);

    private Aussicht FrageAuf(IReadOnlyList<Geher> leute, Stelle st, Vorgehen wie, DateOnly tag, double uhr, Stellenlauf? lauf, Blickende? karte, int hoechstens, int vorderster)
    {
        double stunden, klappt = 1, ende = 1, fehl = 0; int vorn = vorderster % leute.Count;
        var sturz = new Sturzausgang[leute.Count]; double[] seil = new double[leute.Count], seilTot = new double[leute.Count];
        if (!st.Klettern)
        {
            var h = GehenMoeglich(leute, st, tag, uhr);
            if (h != Hindernis.Keins) return Aussicht.Nein(h);
            stunden = Gehzeit(leute, st, wie, tag, uhr, null, out _);
            bool seilig = AmSeil(leute, wie) > 1;
            foreach (var g in st.Glieder) for (int i = 0; i < leute.Count; i++)
                if (WirftUm(leute, wie, g.Feld, g.LaengeM / 100, tag, uhr, i) is > 0 and var p) { var aus = NachDemUmwerfen(leute, st, g.Feld, tag, uhr, i, seilig); sturz[i] = sturz[i].Und(aus.Mal(p)); if (seilig) for (int j = 0; j < leute.Count; j++) if (j != i) sturz[j] = sturz[j].Und(Sturzausgang.NurAbsturz.Mal(p * aus.Absturz)); }
        }
        else
        {
            var plan = Plane(leute, st, wie, tag, uhr, lauf);
            if (!plan.Geht) return Aussicht.Nein(plan.Hindernis);
            vorn = Math.Max(0, plan.Leute.ToList().FindIndex(k => k.Vorn));
            bool einzeln = !wie.AmFixseil && Art(leute, wie) == Seilart.OhneSeil;
            double ganz = plan.Stunden * (wie.MitHaken && lauf is not null ? 1 - lauf.Fortschritt : 1), augen = Gefahren.Augen(Gefahrensorte.Sturz, Blickt(leute));      // wie beim Würfeln: Wer Absturzstellen erkennt, passt dort auf (FIX-12)
            var je = new List<(double Schafft, double Nochmal)>();
            foreach (int i in Reihe(leute, plan, wie, lauf))
            {
                var k = plan.Leute[i];
                // Bei jedem Versuch schafft er es, versucht es noch einmal, oder es ist aus. Bricht ein Griff aus, ist es ein Sturz wie jeder andere
                double griff = k.Klappt * k.Griff, faellt = k.Sturz * augen + griff, p = k.Klappt - griff, c = Math.Clamp(1 - p - faellt * k.Ausgang.Schlimm, 0, 1);
                double n = c >= 1 ? hoechstens : (1 - Math.Pow(c, hoechstens)) / (1 - c), dran = einzeln ? 1 : ende;      // am Seil kommt er erst dran, wenn die vor ihm oben sind
                klappt *= p; ende *= p * n; fehl += dran * Math.Max(0, n - p * n); je.Add((p, c));
                if (wie.AmFixseil) { seil[i] = dran * n * k.Griff * k.Ausgang.Schlimm; seilTot[i] = dran * n * k.Griff * k.Ausgang.TotGesamt; continue; }
                sturz[i] = sturz[i].Und(k.Ausgang.Mal(dran * faellt * n));
                if (k.Mit) for (int j = 0; j < sturz.Length; j++) if (j != i) sturz[j] = sturz[j].Und(Sturzausgang.NurAbsturz.Mal(dran * faellt * n * k.Ausgang.Absturz));
            }
            // Im Mittel über alles, was herauskommen kann: Nur wer es schafft, braucht die ganze Zeit
            stunden = einzeln ? DauerEinzeln(je, ganz, hoechstens) : ende * ganz + fehl * (plan.FehlStunden ?? _r.FehlversuchStunden) + (1 - ende) * plan.Ablassen;
        }
        var droht = new Bedrohung[leute.Count];
        var ge = ReferenceEquals(karte, Niemand) ? new Bedrohung[leute.Count] : Drohen(leute, st, wie, tag, uhr, stunden, karte, vorn, !st.Klettern ? 1 : wie.AmFixseil ? 0 : ende);
        for (int i = 0; i < droht.Length; i++)
        {
            double sch = Math.Min(1, sturz[i].Schlimm);
            droht[i] = ge[i] with { Sturz = 1 - (1 - sch) * (1 - ge[i].Sturz), Fixseil = Math.Min(1, seil[i]), Tot = 1 - (1 - Math.Min(1, sturz[i].TotGesamt + seilTot[i])) * (1 - ge[i].Tot) };
        }
        return new Aussicht(Hindernis.Keins, stunden, klappt, ende, fehl, droht);
    }

    /// <summary>In dieser Reihenfolge klettern die, die noch nicht oben sind: erst der Vorsteiger, dann die anderen. Beim Abklettern geht der Schwächere zuerst.</summary>
    private static int[] Reihe(IReadOnlyList<Geher> leute, Versuchsplan plan, Vorgehen wie, Stellenlauf? lauf) =>
        Enumerable.Range(0, leute.Count).Where(i => lauf?.IstOben(leute[i]) != true).OrderBy(i => plan.Leute[i].Vorn == wie.Abwaerts).ThenBy(i => i).ToArray();

    /// <summary>Mittlere Dauer ohne Seil, wo jeder für sich klettert. Eine Runde dauert so lange wie die Stelle, wenn es einer schafft, und so lange wie ein Fehlversuch, wenn es keiner schafft.</summary>
    private double DauerEinzeln(List<(double Schafft, double Nochmal)> je, double ganz, int hoechstens)
    {
        double t = 0, fehl = _r.FehlversuchStunden;
        for (int runde = 0; runde < hoechstens; runde++)
        {
            double alle = 1, fertig = 1, keiner = 1, jeder = 1;
            foreach (var (p, c) in je)
            {
                double offen = Math.Pow(c, runde), oben = c >= 1 ? 0 : p * (1 - offen) / (1 - c);
                alle *= offen + oben; fertig *= oben; keiner *= offen * (1 - p) + oben; jeder *= offen * p + oben;
            }
            // Zusammen: alle, die noch unten sind, schaffen es; keiner; oder ein Teil
            t += (jeder - fertig) * ganz + (keiner - fertig) * fehl + (alle - jeder - keiner + fertig) * Math.Max(ganz, fehl);
        }
        return t;
    }

    /// <summary>Was an einer Stelle von außen droht, wenn man so lange dort bleibt, ohne sich zu bewegen. Karten wie bei <see cref="FrageGemeinsam"/>.</summary>
    public IReadOnlyList<Bedrohung> Droht(IReadOnlyList<Geher> leute, Stelle st, Vorgehen wie, DateOnly tag, double uhr, double stunden, IReadOnlyList<EigeneKarte>? karten = null) =>
        Drohen(leute, st, wie, tag, uhr, stunden, karten is null ? null : new Blickende(leute, i => karten[i], true), 0, 0);

    /// <summary>Wer im Trupp am besten sieht, sagt es den anderen.</summary>
    private static double Blickt(IReadOnlyList<Geher> leute) { double r = 0; foreach (var l in leute) if (!l.Tot) r = Math.Max(r, l.Koennen(Faehigkeit.Risiko)); return r; }

    /// <summary>Die Gefahren einer Stelle für jeden, der dabei ist, Stunde für Stunde wie beim Würfeln.</summary>
    /// <param name="vorn">Wer vorn geht. Er tritt in die Spalten und auf die Wechten.</param>
    /// <param name="hinueber">So oft kommen sie wirklich hinüber. Wer scheitert, löst nichts aus.</param>
    private Bedrohung[] Drohen(IReadOnlyList<Geher> leute, Stelle st, Vorgehen wie, DateOnly tag, double uhr, double stunden, Blickende? karte, int vorn, double hinueber)
    {
        // Was er erkennt, dem weicht er aus. Das zählt vorher genauso wie nachher beim Würfeln, sonst warnt er vor mehr, als kommt (FIX-12)
        double blick = Blickt(leute), augenL = Gefahren.Augen(Gefahrensorte.Lawine, blick), augenE = Gefahren.Augen(Gefahrensorte.Eis, blick), augenS = Gefahren.Augen(Gefahrensorte.Stein, blick);
        var r = new Bedrohung[leute.Count]; var g = Gefahren.R; double ab = uhr, beginn = Kletternde.Zeit(tag, uhr); var nummern = leute.Select(l => l.Wer.Nummer).ToArray(); int glied = -1, amSeil = AmSeil(leute, wie), helfer = leute.Count - 1, zahl = leute.Count; var form = Reihe(leute, st, wie); double[]? haelt = null, graben = null, dabei = null, dabeiTot = null, loest = null, loestTot = null; string?[]? geraet = null; double lawSchwer = g.Mitgerissen.Schwer / (1 - g.Mitgerissen.Tot);
        bool aus = !wie.AmFixseil && st.Klettern && Art(leute, wie) == Seilart.OhneSeil;      // aus der Wand geworfen
        bool lose = aus || !st.Klettern && amSeil < 2;
        var stein = Treffer.Stein(); double wirft = aus ? stein.Schwer + stein.Leicht * g.SteinLeichtFaellt : 0;
        var (sTot, sSchwer) = Treffer.Spalte(amSeil); var (mTot, mSchwer) = Treffer.SpaltePartner(amSeil);
        foreach (var x in st.Glieder)
        {
            int f = x.Feld; glied++; double h = st.LaengeM > 0 ? stunden * x.LaengeM / st.LaengeM : 0, m = x.LaengeM / 100 * hinueber, bis = ab + h; bool wand = _g.LawinenWand[f] != 0;
            var se = Treffer.Serac(_g.Steil[f]); var wm = Treffer.WechteVonOben(_g.Steil[f], false); var wg = Treffer.WechteVonOben(_g.Steil[f], true); var w = _v.Um(f, tag, ab);
            bool spur = !st.Klettern && _welt.Spuren.Anzahl > 0 && Verhaeltnisse.Zeit(tag, ab) is var (d, zeit) && _welt.Spuren.Stand(f, d, zeit) == Spurstand.Gut;
            // Was von selbst kommt, hängt an der Stunde, was man auslöst, am Weg
            double Sieht() => spur ? 1 : 1 - leute.Aggregate(1.0, (a, l) => a * (1 - Gefahren.SiehtChance(l.Koennen(Faehigkeit.Risiko), w.SchlechteSicht)));
            double spalten = m > 0 && Gefahren.Spalten(f) > 0 ? Gefahren.SpalteJe100(f, w, tag, ab, leute[vorn].Koennen(Faehigkeit.Risiko), spur) * Gefahren.SpaltenM(st, glied) * hinueber : 0;
            for (double t = ab; ;)
            {
                double ende = Math.Min(bis, Math.Floor(t + 1e-9) + 1), dt = ende - t; bool erst = t == ab;
                Gefahrenwerte alle = karte is null ? Gefahren.Echt(f, tag, t, nummern, beginn) : karte.Alle ? Gefahren.Gesehen(f, tag, t, karte.Leute, karte.Karte, nummern, beginn) : default;
                for (int i = 0; i < r.Length; i++)
                {
                    var e = karte is { Alle: false } ? Gefahren.Gesehen(f, tag, t, leute[i], karte.Karte(i), beginn) : alle; e = e with { Lawine = e.Lawine * augenL, LawineLoesen = e.LawineLoesen * augenL, Serac = e.Serac * augenE, Stein = e.Stein * augenS };
                    // Eine Lawine erfasst nur, wer in ihrer Bahn steht, und die anderen können graben. Einzeln trifft sie nur einen von ihnen (LAWINEN L5)
                    double lawSchlimm = 0, lawTot = 0, spalte = 0, spalteTot = 0, wechte = 0; bool oben = e.Lawine > 0, selbst = erst && e.LawineLoesen > 0 && m > 0;
                    if (oben || selbst)
                    {
                        if (haelt is null)
                        {
                            haelt = new double[zahl]; geraet = new string?[zahl]; graben = new double[3]; dabei = new double[zahl]; dabeiTot = new double[zahl]; loest = new double[zahl]; loestTot = new double[zahl];
                            for (int j = 0; j < zahl; j++) { haelt[j] = HaeltInDerLawine(leute[j].Koennen(Faehigkeit.Eis)); if (helfer > 0) geraet[j] = Treffer.Suchgeraet(leute[j], leute.Where((_, o) => o != j), null); }
                        }
                        for (int j = 0; j < 3; j++) graben![j] = Treffer.LawineTot(wand, Math.Min(j, helfer), geraet![i]);
                        void Trifft(double p, bool vonIhnen, double[] er, double[] to)
                        {
                            if (wie.Abstand == Abstand.Einzeln && helfer > 0) { double c = vonIhnen ? p : p / zahl; lawTot += c * graben![Math.Min(2, helfer)]; lawSchlimm += c * Math.Min(1, graben![Math.Min(2, helfer)] + (1 - graben![Math.Min(2, helfer)]) * lawSchwer); return; }
                            InDerLawine(st, glied, zahl, vorn, form, vonIhnen ? e.StufeHier : e.StufeOben, vonIhnen, haelt!, graben!, er, to); lawTot += p * to[i]; lawSchlimm += p * Math.Min(1, to[i] + (er[i] - to[i]) * lawSchwer);
                        }
                        if (oben) Trifft(e.Lawine * dt, false, dabei!, dabeiTot!);
                        if (selbst) Trifft(e.LawineLoesen * m * (wie.Gangart == Gangart.Schnell ? g.SchnellMal : 1), true, loest!, loestTot!);
                    }
                    if (erst)
                    {
                        if (e.Spalte > 0) (spalte, spalteTot) = i == vorn ? (spalten * (sTot + sSchwer), spalten * sTot) : (spalten * (mTot + mSchwer), spalten * mTot);
                        if (e.Wechte > 0)
                        {
                            // Hat er sie nicht gesehen, weiß er nichts davon. In der Wirklichkeit zählt, ob einer sie erkennt
                            double p = e.Wechte * m * (karte is null ? 1 - Sieht() * (1 - g.WechteErkannt) : 1), mit = _g.Wechte[f] >= 3 && amSeil > 1 ? g.WechteBeide : 0;
                            wechte = i == vorn ? p * (amSeil < 2 ? 1 : mit + (1 - mit) * (1 - g.WechtePartner)) : p * mit;
                        }
                    }
                    double klein = lose && _g.Steil[f] >= g.Klein.ReisstAbGrad ? e.Klein * dt * g.Klein.ReisstMit : 0;       // wer ungesichert im Steilen steht, den reißt auch eine kleine Lawine mit
                    double um = wm.Tot * e.WechteMittel * dt + wg.Tot * e.WechteGross * dt;
                    r[i] = r[i].Dann(new Bedrohung(0, e.Stein * dt * Math.Max(stein.Tot + stein.Schwer, stein.Tot + wirft), Math.Min(1, lawSchlimm + klein), e.Serac * dt * (se.Tot + se.Schwer), spalte,
                        Math.Min(1, wechte + (wm.Tot + wm.Schwer) * e.WechteMittel * dt + (wg.Tot + wg.Schwer) * e.WechteGross * dt), 0, e.Blitz * dt * (_r.BlitzTot + (1 - _r.BlitzTot) / 2),
                        Math.Min(1, e.Stein * dt * (stein.Tot + wirft) + lawTot + klein + e.Serac * dt * se.Tot + spalteTot + wechte + um + e.Blitz * dt * _r.BlitzTot)));
                }
                t = ende;
                if (t >= bis - 1e-9) break;
            }
            ab = bis;
        }
        return r;
    }

    /// <summary>Wie wirklich gesichert wird. Mit Haken und beim Fixseile legen immer, und wer allein ist, sichert sich selbst (P140). Gleichzeitig am Seil geht nur zu mehreren.</summary>
    private static Seilart Art(IReadOnlyList<Geher> leute, Vorgehen wie) => wie.MitHaken || wie.FixseilLegen ? Seilart.Gesichert : leute.Count < 2 && wie.Seil == Seilart.Gleichzeitig ? Seilart.OhneSeil : wie.Seil;

    private static int AmSeil(IReadOnlyList<Geher> leute, Vorgehen wie) => wie.Seil == Seilart.OhneSeil || Ausstattung.Beste(leute, Teil.Seil) is null ? 1 : leute.Count;
}
