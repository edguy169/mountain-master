using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Leiten;

/// <summary>
/// Der echte Berg, so weit eine Expedition ihn für ihre Etappen braucht: Zeiten, Gefahren und Wetter auf einer Linie vom Basislager bis zum Gipfel (P117, P175).
/// Gerechnet wird mit <see cref="Vorausschau"/>, also mit denselben Regeln wie Feld für Feld. Je Etappe wird höchstens einmal am Tag gerechnet.
/// </summary>
public sealed class Expeditionskarte : IExpeditionsberg
{
    private readonly Vorausschau _v; private readonly IReadOnlyList<Mitglied> _wer, _mitLuft; private readonly Gelaende _g; private readonly WeltAmBerg _welt; private Wetterquelle _quelle; private readonly string _zone;
    private readonly Dictionary<(int, bool, bool), Etappenblick> _heute = new(); private DateOnly _tag; private double[]? _auf;
    public Weg Hinauf { get; } public Weg Hinunter { get; }
    public bool OhneGipfel { get; init; }
    /// <summary>Je Lager die Nummer der Stelle, die dort beginnt. Vorne das Basislager mit 0, hinten der Gipfel.</summary>
    public int[] Lager { get; private set; }

    /// <param name="wer">Zwei gewöhnliche Kletterer mit Ausdauer 5, für die die Route nicht zu schwer ist. Wie schnell jemand wirklich ist, rechnet die Expedition dazu.</param>
    /// <param name="mitLuft">Dieselben mit Flasche.</param>
    public Expeditionskarte(Vorausschau v, Weg hinauf, IReadOnlyList<Mitglied> wer, IReadOnlyList<Mitglied> mitLuft, IReadOnlyList<int>? lager = null, Wetterquelle quelle = Wetterquelle.NurHimmel)
    {
        _v = v; Hinauf = hinauf; Hinunter = hinauf.Zurueck(); _wer = wer; _mitLuft = mitLuft; _g = v.U.Rechnung.G; _welt = v.U.Welt; _zone = _welt.Zone; _quelle = quelle; Lager = Array.Empty<int>(); Setze(lager ?? Array.Empty<int>());
    }
    /// <summary>Woher sie oben wissen, wie das Wetter wird. Das hängt an der Ausrüstung der Expedition.</summary>
    public Wetterquelle Quelle { get => _quelle; set { _quelle = value; _heute.Clear(); _ketten.Clear(); _aussicht.Clear(); } }
    /// <summary>Welche Stellen Lager sind, vom untersten zum obersten.</summary>
    public void Setze(IReadOnlyList<int> lager) { Lager = lager.Prepend(0).Append(Hinauf.Stellen.Count).ToArray(); _heute.Clear(); }
    public void OhneLager(int lager) => Setze(Lager[1..^1].Where((_, i) => i != lager - 1).ToArray());
    public int Feld(int lager) => Lager[lager] == 0 ? Hinauf.Stellen[0].FeldVon : Hinauf.Stellen[Lager[lager] - 1].FeldBis;
    /// <summary>Die Felder einer Etappe hinauf, samt Anfang und Ende.</summary>
    /// <param name="teil">Wer am Weg arbeitet, geht nur bis dorthin, wo er heute fertig wird, 0 bis 1.</param>
    public int[] Felder(int von, int bis, double teil = 1)
    {
        double ganz = 0, bisher = 0; for (int i = Lager[von]; i < Lager[bis]; i++) ganz += Hinauf.Stellen[i].Minuten; var f = new List<int>();
        for (int i = Lager[von]; i < Lager[bis] && (f.Count < 2 || bisher < teil * ganz - 1e-9); i++) { bisher += Hinauf.Stellen[i].Minuten; foreach (var x in Hinauf.Stellen[i].Glieder) if (f.Count == 0 || f[^1] != x.Feld) f.Add(x.Feld); }
        // Steht das Zelt neben der Linie, beginnt und endet der Weg beim Zelt (EICHEN-I Punkt 10)
        if (f.Count > 0 && von > 0 && von < Lager.Length - 1 && _zelte.TryGetValue(Lager[von], out int unten) && unten != f[0] && _g.SindNachbarn(unten, f[0])) f.Insert(0, unten);
        if (f.Count > 0 && teil >= 1 && bis < Lager.Length - 1 && _zelte.TryGetValue(Lager[bis], out int oben) && oben != f[^1] && _g.SindNachbarn(f[^1], oben)) f.Add(oben);
        return f.ToArray();
    }

    public bool ObenSturm(DateOnly tag, double stunde) => _welt.WetterAn(Hinauf.Stellen[^1].FeldBis, stunde >= 24 ? tag.AddDays(1) : tag, stunde % 24) is var w && (w.Wind >= Windstufe.Sturm || w.Phase == Phase.Sturm);
    public bool ObenSturm(DateOnly tag) => _welt.WetterAn(Hinauf.Stellen[^1].FeldBis, tag, 6).Wind >= Windstufe.Sturm;
    /// <summary>Es zählt das Wetter auf der Höhe, zu der sie wollen, am Tag zwischen Morgen und Nachmittag: Regen, Schnee und Gewitter, kräftiger Wind und Nebel.</summary>
    public Wetterhindernis Hindert(int lager, DateOnly tag)
    {
        int feld = lager < Lager.Length - 1 ? Feld(lager) : Hinauf.Stellen[^1].FeldBis; bool nebel = false, wind = false, nass = false; foreach (int uhr in new[] { 6, 9, 12, 15 }) { var w = _welt.WetterAn(feld, tag, uhr); nass |= w.Gewitter || w.SchneeCm > 0 || w.RegenMm > 0; wind |= w.Wind >= Windstufe.Kraeftig; nebel |= w.Nebel; }
        return nass ? Wetterhindernis.Niederschlag : wind ? Wetterhindernis.Wind : nebel ? Wetterhindernis.Sicht : Wetterhindernis.Nichts;
    }
    public double NeuschneeCm(int feld, DateOnly tag) { double cm = 0; foreach (int uhr in new[] { 4, 12, 20 }) cm += _welt.WetterAn(feld, tag, uhr).SchneeCm; return cm; }
    public Phase Wetter(DateOnly tag) => _welt.Vorhersage.Tagesphase(_zone, tag);
    public IReadOnlyList<Phase> Vorhersage(DateOnly heute, int tage, double risiko) => _welt.Vorhersage.Fuer(_zone, heute, tage, _quelle, risiko);
    public IReadOnlyList<Phase> Gipfelvorhersage(DateOnly heute, int tage, int gipfeltag, double risiko) => _welt.VorhersageFuerGipfel(Hinauf.Stellen[^1].FeldBis, heute, tage, gipfeltag, _quelle, risiko);
    public Umgebung Luft(double hoehe, DateOnly tag, double stunde) => _welt.Luft(FeldAuf(hoehe), tag, stunde, hoehe);
    /// <summary>Das Feld am Weg, das dieser Höhe am nächsten liegt. Danach zählt, ob dort der Wind ankommt.</summary>
    private int FeldAuf(double hoehe) { int f = Hinauf.Stellen[0].FeldVon; foreach (var s in Hinauf.Stellen) if (Math.Abs(_g.Z[s.FeldBis] - hoehe) < Math.Abs(_g.Z[f] - hoehe)) f = s.FeldBis; return f; }

    private int _seileBis = int.MaxValue;
    /// <summary>An welchen Tagen eine Firma diesen Weg hergerichtet hat, null, wenn es hier keine gibt (P166, FIX-16).</summary>
    public Func<DateOnly, bool>? Firmenweg { get; init; }
    public bool Hergerichtet(DateOnly tag) => Firmenweg?.Invoke(tag) == true;
    public void RichtetHer(DateOnly tag)
    {
        if (!Hergerichtet(tag)) return; var fix = _v.U.Fixseile; bool neu = false;
        foreach (var st in Hinauf.Stellen) if (st.Klettern) { if (!fix.Liegt(st)) { fix.Lege(st, tag); neu = true; } else foreach (var s in fix.An(st, tag).ToArray()) { if (fix.Begraben(s, tag, 9)) { fix.GrabeAus(s, tag, 9); neu = true; } if (s.Zustand != Geraetezustand.Gut) { fix.BessereAus(s, tag); neu = true; } } }
        if (neu) { _v.Vergiss(); _heute.Clear(); _ketten.Clear(); } if (Wetter(tag) == Phase.Gut) for (int i = 0; i < Lager.Length - 1; i++) Tritt(i, 1, tag, 6);
    }
    private bool _seileOben; public void SeileZumGipfel(bool liegen) { if (_seileOben != liegen) { _seileOben = liegen; _heute.Clear(); _ketten.Clear(); } }
    public void SeileNurBis(int lager) { if (_seileBis != lager) { _seileBis = lager; _heute.Clear(); _ketten.Clear(); } }
    /// <summary>Die Bahn, in der etwas herunterkam oder sich auftat: die Stelle in der Etappe, an der diese Gefahr liegt, und alle Stellen davor und danach, an denen sie auch liegt (EICHEN-L). Leer, wenn die Ursache nicht am Ort liegt.</summary>
    public IReadOnlyList<int> Bahn(int von, DateOnly tag, Unfallursache art, double wurf)
    {
        if (art is not (Unfallursache.Steinschlag or Unfallursache.Eisschlag or Unfallursache.Lawine or Unfallursache.Spalte)) return Array.Empty<int>();
        von = Math.Clamp(von, 0, Lager.Length - 2); var wann = tag.ToDateTime(new TimeOnly(9, 0)); var da = new Dictionary<int, double>();
        double Liegt(int i) { if (da.TryGetValue(i, out double v)) return v; Zeit(_wer, Hinauf.Stellen[i], wann, false, true, out var d); return da[i] = d is not { } b ? 0 : art switch { Unfallursache.Steinschlag => b.Stein, Unfallursache.Eisschlag => b.Serac, Unfallursache.Lawine => b.Lawine, _ => b.Spalte }; }
        double summe = 0; for (int i = Lager[von]; i < Lager[von + 1]; i++) summe += Liegt(i); if (summe <= 0) return Array.Empty<int>();
        int hier = Lager[von]; double x = wurf * summe; while (hier < Lager[von + 1] - 1 && (x -= Liegt(hier)) >= 0) hier++;
        // ANNAHME: Zur selben Bahn zählt, was mindestens ein Viertel so sehr davon bedroht ist wie die Stelle des Unglücks
        double ab = Liegt(hier) * .25; int a = hier, e = hier; while (a > 0 && Liegt(a - 1) > ab) a--; while (e < Hinauf.Stellen.Count - 1 && Liegt(e + 1) > ab) e++;
        return Enumerable.Range(a, e - a + 1).ToArray();
    }
    public Etappenblick Etappe(int von, DateOnly tag, bool flasche) => Etappe(von, tag, flasche, false);
    /// <summary>Dieselbe Etappe für einen, der am Seil nicht hinaufgehen will (FIX-15, F32).</summary>
    public Etappenblick OhneSeil(int von, DateOnly tag, bool flasche) => Etappe(von, tag, flasche, true);
    private Etappenblick Etappe(int von, DateOnly tag, bool flasche, bool lose)
    {
        if (tag != _tag) { _heute.Clear(); _tag = tag; } von = Math.Min(von, Lager.Length - 2); if (_heute.TryGetValue((von, flasche, lose), out var b)) return b; bool gipfel = von == Lager.Length - 2, hergerichtet = Hergerichtet(tag), frei = lose || !hergerichtet && (gipfel ? !_seileOben : von >= _seileBis);
        double auf = 0, ab = 0, steil = 0, klettert = 0, klettertAb = 0, heil = 1, tot = 0, summe = 0, wert = 0, haken = 0, pendel = 0; var ursache = new double[6]; int schwerste = 0, n = Lager[von + 1] - Lager[von]; var wer = flasche ? _mitLuft : _wer; var wann = tag.ToDateTime(new TimeOnly(9, 0)); var eis = new List<(double Bis, double Droht)>(n); var hin = new (double Std, Bedrohung? Droht)[n]; var her = new (double Std, Bedrohung? Droht)[n];
        for (int i = 0; i < n; i++)
        {
            var st = Hinauf.Stellen[Lager[von] + i]; hin[i].Std = Zeit(wer, st, wann, false, !frei, out hin[i].Droht); her[i].Std = Zeit(wer, Zurueck(Lager[von] + i), wann, true, !frei, out her[i].Droht); auf += hin[i].Std; ab += her[i].Std; if (st.Klettern) { steil += hin[i].Std * (1 - _v.U.Rechnung.GehAnteil(st)); double nur = frei ? 1 : _v.U.Rechnung.FixseilKletterAnteil(wer[0].Geher, st); klettert += hin[i].Std * nur; klettertAb += her[i].Std * nur; } if (st.Wert > wert) (wert, schwerste) = (st.Wert, Lager[von] + i); if (st.Pendel is null) haken = Math.Max(haken, MitHaken(st)); else pendel = Math.Max(pendel, st.Wert); eis.Add((auf, hin[i].Droht is { } o ? 1 - (1 - o.Serac) * (1 - o.Lawine) * (1 - o.Stein) : 0));          // auch Steine liegen fest, solange es gefroren ist (P103)
        }
        double gefroren = GefrorenBis(eis);
        // Zwischen den Lagern zählt, was zu der Uhrzeit abgeht, zu der sie dort sind: Los geht es nach P176, hinunter gleich danach. Die Gehzeit bleibt die vom Vormittag
        if (!gipfel && Aufbruch?.Invoke(auf, gefroren) is { } los)
        {
            double uhr = los; bool Anders(double h) => (int)Math.Floor(h / 2) != 4; for (int i = 0; i < n; i++) { double h = uhr + hin[i].Std / 2; if (Anders(h)) Zeit(wer, Hinauf.Stellen[Lager[von] + i], tag.ToDateTime(TimeOnly.MinValue).AddHours(h), false, !frei, out hin[i].Droht); uhr += hin[i].Std; }
            for (int i = n - 1; i >= 0; i--) { double h = uhr + her[i].Std / 2; if (Anders(h)) Zeit(wer, Zurueck(Lager[von] + i), tag.ToDateTime(TimeOnly.MinValue).AddHours(h), true, !frei, out her[i].Droht); uhr += her[i].Std; }
        }
        // ANNAHME: Zwischen den Lagern liegen an den Kletterstellen Fixseile (P98), dort zählt der eigene Sturz nur zu einem Teil: Beim Umhängen und beim Abseilen stürzen Leute auch am Fixseil. Wo keine hängen, zählt er ganz
        // Hinauf und hinunter zählt getrennt, denn wer nur hinaufzieht, ist auch nur einmal darunter (EICHEN-C)
        // Mit Flaschen geht es auch hinunter mit Luft, dafür werden angebrochene Flaschen aufgehoben (Konzept, EICHEN-D)
        var bilanz = new Bilanz(ursache); bool eisig = _g.Fels[Hinauf.Stellen[schwerste].FeldVon] == 0; int skill = eisig ? Koennen.Eis : Koennen.Fels; int ab0 = Lager[von];
        var hinauf = Richtung(Array.ConvertAll(hin, x => x.Droht), ab0, false, frei, wer[0], eisig, skill, 1, wann, bilanz); var hinab = Richtung(Array.ConvertAll(her, x => x.Droht), ab0, true, frei, wer[0], eisig, skill, 1, wann, bilanz); heil = bilanz.Heil; summe = bilanz.Summe; tot = bilanz.Tot;
        int u = 0; for (int k = 1; k < 6; k++) if (ursache[k] > ursache[u]) u = k; int f = Hinauf.Stellen.Count == 0 ? 0 : Hinauf.Stellen[schwerste].FeldVon;
        // Angeschlagene Stücke auf dem Weg: Reißt eines, gilt die Regel wie am Berg (P99), meist fängt der nächste Anker. ANNAHME: Ganz kaputte merkt man beim ersten Zug und ersetzt sie
        double riss = 0, rissTot = 0;
        if (!frei) for (int i = Lager[von]; i < Lager[von + 1]; i++) if (Hinauf.Stellen[i] is { Klettern: true } st && _v.U.Fixseile.Liegt(st)) foreach (var g in st.Glieder) foreach (var q in _v.U.Fixseile.An(st, tag).Where(q => q.Feld == g.Feld && q.Zustand == Geraetezustand.Angeschlagen)) { var aus = _v.U.Fixseile.Riss(wer[0].Geher, g.Feld, _v.U.Sicherung, _v.U.Rechnung, tag, 9); riss += q.Reisst(_v.U.Rechnung.R.Fixseil) * aus.Schlimm; rissTot += q.Reisst(_v.U.Rechnung.R.Fixseil) * aus.TotGesamt; }
        return _heute[(von, flasche, lose)] = new(Math.Max(.1, auf), Math.Max(.05, ab), 1 - heil, summe <= 0 ? .5 : Math.Clamp(tot / summe, 0, 1), wert, _g.Fels[f] == 0, (Unfallursache)u, auf <= 0 ? 0 : steil / auf, gefroren, ursache) { SchneeHin = Boden(Lager[von], hin, tag), SchneeHer = Boden(Lager[von], her, tag), Hin = hinauf, Her = hinab, Klettert = auf <= 0 ? 0 : klettert / auf, KlettertAb = ab <= 0 ? 0 : klettertAb / ab, Seile = !frei, Hergerichtet = hergerichtet, AbStelle = Lager[von], BisStelle = Lager[von + 1], Haken = haken, Pendel = pendel, Riss = riss, RissTot = riss <= 0 ? 0 : rissTot / riss, Lawinenstufe = ursache[(int)Unfallursache.Lawine] > 0 ? SchlimmsteLawine(ab0, hin, tag) : 0 };
    }
    /// <summary>Was unter den Füßen liegt, nach denselben Regeln wie Feld für Feld: Schneetiefe, Spur und Boden, gewichtet mit der Zeit, in der sie dort gehen. Am Seil geklettert wird extra gerechnet.</summary>
    private Schneeteil[] Boden(int erste, IReadOnlyList<(double Std, Bedrohung? Droht)> zeit, DateOnly tag)
    {
        var l = new Dictionary<(Schneestufe, bool, Untergrund), double>(); double ganz = 0; var schnee = _welt.Schnee.Lage(tag, 9); var r = _v.U.Rechnung;
        for (int i = 0; i < zeit.Count; i++)
        {
            var st = Hinauf.Stellen[erste + i]; double std = zeit[i].Std * (st.Klettern ? r.GehAnteil(st) : 1); if (std <= 0 || st.LaengeM <= 0) continue;
            foreach (var g in st.Glieder) { var (tief, spur) = Stellenrechnung.Tiefe(schnee.Stufe(g.Feld), _welt.Spuren.Stand(g.Feld, tag, 9)); double t = std * g.LaengeM / st.LaengeM; var art = (tief, spur, r.Boden(g.Feld, tag, 9)); l[art] = l.GetValueOrDefault(art) + t; ganz += t; }
        }
        return ganz <= 0 ? Array.Empty<Schneeteil>() : l.OrderBy(x => x.Key).Select(x => new Schneeteil(x.Key.Item1, x.Key.Item2, x.Key.Item3, x.Value / ganz)).ToArray();
    }
    public void Tritt(int etappe, double anteil, DateOnly tag, double uhr)
    {
        if (etappe < 0 || etappe >= Lager.Length - 1) return; if (uhr is < 0 or >= 24) { int d = (int)Math.Floor(uhr / 24); tag = tag.AddDays(d); uhr -= 24 * d; } double ganz = 0, bisher = 0; for (int i = Lager[etappe]; i < Lager[etappe + 1]; i++) ganz += Hinauf.Stellen[i].Minuten; var schnee = _welt.Schnee.Lage(tag, uhr); bool neu = false;
        for (int i = Lager[etappe]; i < Lager[etappe + 1] && (i == Lager[etappe] || bisher < anteil * ganz - 1e-9); i++) { bisher += Hinauf.Stellen[i].Minuten; foreach (var g in Hinauf.Stellen[i].Glieder) if (_v.U.Rechnung.AufSchnee(g.Feld, tag, schnee.Stufe(g.Feld))) { neu |= _welt.Spuren.Stand(g.Feld, tag, uhr) != Spurstand.Gut; _welt.Spuren.Tritt(g.Feld, tag, uhr); } }
        if (neu) { _v.Vergiss(); _heute.Clear(); _ketten.Clear(); }
    }
    /// <summary>Nur zum Messen (EICHEN-J Punkt 9): je Stelle Feld, Richtung und was dort droht. Ändert nichts.</summary>
    public Action<int, bool, double[]>? Sammle { get; set; }
    private sealed class Bilanz(double[] ursache) { public readonly double[] Ursache = ursache; public double Heil = 1, Summe, Tot; }
    /// <summary>Was auf dem Weg in eine Richtung droht, Stelle für Stelle aus den Aussichten zusammengezählt.</summary>
    /// <param name="droht">Je Stelle ab <paramref name="erste"/>, immer von unten nach oben gezählt.</param>
    /// <param name="wer">Wessen Können und Zustand in den Aussichten steckt.</param>
    /// <param name="rutschtMal">Wer eilt, rutscht öfter aus.</param>
    private Wegblick Richtung(IReadOnlyList<Bedrohung?> droht, int erste, bool ab, bool frei, Mitglied wer, bool eisig, int koennen, double rutschtMal, DateTime wann, Bilanz bilanz)
    {
        var r = _v.U.Rechnung.R; var oft = new double[6]; double hangSumme = 0, hangMeter = 0, schlimm = 0, toedlich = 0, su = 0, gew = 0, abzug = 0; var (dd, hh) = Vorausschau.Zeit(wann); var w0 = wer.Koerper; var w1 = wer.Geher;
        for (int i = 0; i < droht.Count; i++)
        {
            if (droht[i] is not { } d) continue; var st = Hinauf.Stellen[erste + i];
            double sturz = frei || !st.Klettern ? d.Sturz : d.Sturz * FixseilSturz, m = _v.U.Rechnung.Summe(w1, ab ? Zurueck(erste + i) : st, dd, hh, ab, true).Summe, gross = d.Schlimm <= 0 ? 0 : Math.Min(1, d.Tot / d.Schlimm);
            double hang = Hang(st, frei); if (hang > 0) { hangSumme += hang * m; hangMeter += hang; } var teile = new[] { sturz, d.Stein, d.Serac, d.Lawine, d.Spalte, d.Blitz }; Sammle?.Invoke(st.FeldVon, ab, teile); double hier = 1; for (int k = 0; k < 6; k++) { oft[k] += teile[k]; bilanz.Ursache[k] += teile[k]; hier *= 1 - teile[k]; }
            hier = 1 - hier; bilanz.Heil *= 1 - hier; bilanz.Summe += hier; schlimm += hier; double t = hier * gross; toedlich += t; bilanz.Tot += t; double gw = Math.Max(1e-7, sturz); su += gw * m; abzug += gw * w1.Koerper.Stellenabzug(_g.Z[st.FeldVon]); gew += gw;
        }
        double mitte = gew <= 0 ? 2 : su / gew, mal = RutschtMal * rutschtMal, vorsprung = RutschtVorsprung;
        if (Sammle is not null && hangMeter > 0 && mal > 0) { double c = mal * r.Sturz(Math.Min(hangSumme / hangMeter, vorsprung)); for (int i = 0; i < droht.Count; i++) if (droht[i] is not null && Hang(Hinauf.Stellen[erste + i], frei) is > 0 and var h) Sammle(Hinauf.Stellen[erste + i].FeldVon, ab, new[] { c * h / hangMeter, 0, 0, 0, 0, 0 }); }
        return new(oft, schlimm <= 0 ? .5 : Math.Clamp(toedlich / schlimm, 0, 1), mitte, gew <= 0 ? 0 : abzug / gew, koennen) { Sturz = fehlt => r.Sturz(Math.Min(mitte, 2) - fehlt) / r.Sturz(Math.Min(mitte, 2)), Rutscht = hangMeter <= 0 || mal <= 0 ? null : fehlt => mal * r.Sturz(Math.Min(hangSumme / hangMeter, vorsprung) - fehlt) * hangMeter / 100, HangAbzug = w0.Stellenabzug(_g.Z[Hinauf.Stellen[erste].FeldVon]) };
    }

    /// <summary>Der lange Zug von einem Lager zum Gipfel und zurück, schnell und mit den echten Leuten (EICHEN-D, Punkt 21). null, wenn sie so nicht durchkommen.</summary>
    /// <param name="los">Um wie viel Uhr sie losgehen.</param>
    public (Etappenblick Blick, Schnellgang.Zug Zug)? Schnellzug(int von, IReadOnlyList<Mitglied> leute, DateOnly tag, double los, bool flasche)
    {
        von = Math.Min(von, Lager.Length - 2); int erste = Lager[von], n = Hinauf.Stellen.Count - erste; var wann = tag.ToDateTime(TimeOnly.MinValue).AddHours(los); var vorher = leute.Select(l => l.Koerper.Flasche).ToArray();
        try
        {
            if (flasche) foreach (var l in leute) l.Koerper.Flasche = true;
            if (Schnellgang.Schaetze(_v, leute, Enumerable.Range(erste, n).Select(i => Hinauf.Stellen[i]).ToArray(), Enumerable.Range(0, n).Select(i => Zurueck(erste + n - 1 - i)).ToArray(), wann) is not { } z) return null;
            // Am schwersten hat es, wer dort am wenigsten kann, dessen Aussichten stehen in der Bedrohung
            double schwer = 0; int stelle = erste; for (int i = erste; i < Hinauf.Stellen.Count; i++) if (Hinauf.Stellen[i].Wert > schwer) (schwer, stelle) = (Hinauf.Stellen[i].Wert, i); bool eisig = _g.Fels[Hinauf.Stellen[stelle].FeldVon] == 0; var art = eisig ? Faehigkeit.Eis : Faehigkeit.Fels;
            var schwaechster = leute.MinBy(l => l.Koerper.Koennen(art))!; var bilanz = new Bilanz(new double[6]); double eilig = _v.U.Rechnung.R.FehlerMal(Gangart.Schnell); var am = tag.ToDateTime(new TimeOnly(9, 0));
            var hin = Richtung(z.Hin.Select(a => (Bedrohung?)a.Droht).ToArray(), erste, false, true, schwaechster, eisig, (int)schwaechster.Koerper.Koennen(art), eilig, am, bilanz);
            var her = Richtung(z.Her.Reverse().Select(a => (Bedrohung?)a.Droht).ToArray(), erste, true, true, schwaechster, eisig, (int)schwaechster.Koerper.Koennen(art), eilig, am, bilanz);
            double klettert = 0; foreach (var a in z.Hin) if (a.Stelle.Klettern) klettert += a.Stunden * (1 - _v.U.Rechnung.GehAnteil(a.Stelle)); int u = 0; for (int k = 1; k < 6; k++) if (bilanz.Ursache[k] > bilanz.Ursache[u]) u = k;
            return (new(Math.Max(.1, z.Hinauf), Math.Max(.05, z.Hinunter), 1 - bilanz.Heil, bilanz.Summe <= 0 ? .5 : Math.Clamp(bilanz.Tot / bilanz.Summe, 0, 1), schwer, eisig, (Unfallursache)u, z.Hinauf <= 0 ? 0 : klettert / z.Hinauf, 0, bilanz.Ursache) { Hin = hin, Her = her, Schnell = true }, z);
        }
        finally { for (int i = 0; i < leute.Count; i++) leute[i].Koerper.Flasche = vorher[i]; }
    }
    public double Begleiter(Lawinenstufe stufe) => _v.U.Gefahren.R.Begleiter(stufe);
    /// <summary>Welche Stufe eine Lawine dort hat, wo auf dieser Etappe die meiste Gefahr durch sie droht.</summary>
    private Lawinenstufe SchlimmsteLawine(int ab0, IReadOnlyList<(double Std, Bedrohung? Droht)> hin, DateOnly tag)
    {
        int wo = -1; for (int i = 0; i < hin.Count; i++) if (hin[i].Droht is { Lawine: > 0 } d && (wo < 0 || d.Lawine > hin[wo].Droht!.Value.Lawine)) wo = i; if (wo < 0) return 0; var r = Lawinenstufe.Ruhig; double meist = 0;
        foreach (var x in Hinauf.Stellen[ab0 + wo].Glieder) { var e = _v.U.Gefahren.Echt(x.Feld, tag, 9); double selbst = e.LawineLoesen * x.LaengeM / 100, oben = e.Lawine * hin[wo].Std * x.LaengeM / Math.Max(1, Hinauf.Stellen[ab0 + wo].LaengeM); if (selbst > meist) (meist, r) = (selbst, e.StufeHier); if (oben > meist) (meist, r) = (oben, e.StufeOben); }
        return r;
    }
    public double Augen(Gefahrensorte was, double risiko) => _v.U.Gefahren.Augen(was, risiko);
    public double Sieht(double risiko) => _v.U.Gefahren.Sieht(risiko);
    public double SpalteBlick(double risiko) => _v.U.Gefahren.SpalteBlick(risiko);
    public double MerktStunden(double risiko) => _welt.Vorhersage.MerktUmschwungStunden(risiko);
    public Etappenblick? Schnell(int von, IReadOnlyList<Mitglied> leute, DateOnly tag, double los, bool flasche) => Schnellzug(von, leute, tag, los, flasche)?.Blick;

    /// <summary>
    /// Am Firnhang kann man auch ausrutschen, wo man geht (Konzept: „Abrutschen“, im harten Firn hält der Pickel fast nichts). Gestürzt wird so oft wie beim Klettern mit derselben Summe, und nur ein Teil lässt sich nicht mehr bremsen.
    /// ANNAHME: Das zählt ab 25 Grad. Ausgeruht passiert es fast nie, erschöpft oft, das rechnet die Expedition für jeden dazu (EICHEN-C).
    /// </summary>
    private double Hang(Stelle st, bool frei) { if (st.Klettern || !frei) return 0; double lang = 0; foreach (var g in st.Glieder) if (_g.Steil[g.Feld] >= 25 && (_v.U.Rechnung.IstFirn(g.Feld) || _v.U.Rechnung.IstEis(g.Feld))) lang += g.LaengeM; return lang; }
    /// <summary>Wie schwer die Stelle ist, wenn man im Fels Haken nimmt, wo es damit leichter ist. ANNAHME: Wer Seile legt, setzt Bohrhaken, wo es kaum Risse gibt, denn dafür haben sie mehrere Tage Zeit (P70).</summary>
    private const int NurBohrhaken = 4;
    private double MitHaken(Stelle st) { if (st.Wert < 3) return st.Wert; var h = _v.U.Rechnung.R.Haken; double w = 0; foreach (var g in st.Glieder) { int f = g.Feld; w = Math.Max(w, Math.Max(_g.Eis[f], _g.Fels[f] < 3 ? _g.Fels[f] : Math.Min(_g.Fels[f], Math.Min(h.Wert(_v.U.Rechnung.Risse(f)), h.Wert(NurBohrhaken))))); } return Math.Min(w, st.Wert); }
    public double RutschtMal { get; init; }
    /// <summary>So viel vom eigenen Sturz bleibt am Fixseil.</summary>
    public double FixseilSturz { get; init; }
    public double RutschtVorsprung { get; init; } = 99;
    /// <summary>So gut klettern die, deren Zeiten hier gelten.</summary>
    public (int Fels, int Eis, int Hoehe) Koennen { get; init; }
    private Stelle Zurueck(int i) => Hinunter.Stellen[Hinunter.Stellen.Count - 1 - i];
    /// <summary>Wann einer mit gewöhnlicher Reserve losgeht, aus den Gehstunden und denen, die gefroren sein sollten. Ohne geht es um 9 Uhr.</summary>
    public Func<double, double, double>? Aufbruch { get; init; }
    /// <summary>
    /// Gehstunden bis hinter die letzte Stelle, die gefroren sein sollte (P176). ANNAHME: Das gilt für eine Etappe, auf der Eisschlag, Lawinen und Steine hinauf zusammen 0,02 % ausmachen (vor EICHEN-B 0,3 %, vor EICHEN-C 0,15 %, seither ist weniger Eis und Schnee unterwegs, und der Khumbu-Eisbruch soll weiter dazugehören). Dahinter liegt, was weniger als ein Zehntel davon beiträgt.
    /// </summary>
    private double GefrorenBis(List<(double Bis, double Droht)> stellen) { double ganz = stellen.Sum(s => s.Droht); if (ganz <= 0 || ganz < _v.U.Gefahren.R.FruehGehenAb) return 0; double bis = 0; foreach (var s in stellen) if (s.Droht >= .1 * ganz) bis = s.Bis; return bis > 0 ? bis : stellen[^1].Bis; }
    /// <param name="seil">Hängen an den Kletterstellen Fixseile? Dann zählt die Zeit am Seil.</param>
    private double Zeit(IReadOnlyList<Mitglied> wer, Stelle st, DateTime wann, bool ab, bool seil, out Bedrohung? droht)
    {
        var b = _v.Stelle(wer, st, Technik.Ueblich, wann, ab) ?? (ab ? null : _v.Stelle(wer, st, Technik.Haken, wann, false)); droht = b?.Droht; if (!seil || !st.Klettern) return b?.Stunden ?? st.Minuten / 60;
        var (d, h) = Vorausschau.Zeit(wann); return _v.U.Rechnung.FixseilStunden(wer[0].Geher, st, d, h, ab, 0);
    }
    /// <summary>Jetzt hängen Seile an den Kletterstellen bis zu diesem Lager, auch für alle, die Feld für Feld gehen.</summary>
    public void Vorbereitet(int lager, DateOnly tag) { for (int i = Lager[lager - 1]; i < Lager[lager]; i++) { var st = Hinauf.Stellen[i]; if (st.Klettern && !(_v.U.Fixseile.Liegt(st) && _v.U.Fixseile.An(st, tag).All(s => s.Zustand == Geraetezustand.Gut))) _v.U.Fixseile.Lege(st, tag); } _v.Vergiss(); _ketten.Clear(); }

    /// <summary>Wer am Weg arbeitet, geht am fertigen Teil an den Seilen, die dort schon hängen, und legt am neuen Teil welche (P98). So hängen sie auch für alle, die Feld für Feld gehen, sonst kletterten sie jeden Tag alles von vorn ohne Seil.</summary>
    /// <param name="felder">Die Felder von diesem Teil der Etappe.</param>
    internal void HaengeSeile(IReadOnlyCollection<int> felder, int lager, DateOnly tag)
    {
        for (int i = Lager[lager - 1]; i < Lager[lager]; i++) { var st = Hinauf.Stellen[i]; if (st.Klettern && st.Glieder.All(g => felder.Contains(g.Feld)) && !_v.U.Fixseile.Liegt(st)) _v.U.Fixseile.Lege(st, tag); } _v.Vergiss(); _ketten.Clear();
    }
    /// <summary>Welcher Teil der Etappe hinter ihnen liegt, wenn sie bis zu diesem Feld gekommen sind, gemessen wie in <see cref="Felder"/>.</summary>
    internal double Anteil(int von, int bis, int feld)
    {
        double ganz = 0, da = 0; for (int i = Lager[von]; i < Lager[bis]; i++) { ganz += Hinauf.Stellen[i].Minuten; if (Hinauf.Stellen[i].Glieder.Any(g => g.Feld == feld)) da = ganz; } return ganz <= 0 ? 1 : feld == Feld(von) ? 0 : da / ganz;
    }

    public int Fernglas(Mitglied wer, int lager, DateOnly tag) { int f = Feld(Math.Min(lager, Lager.Length - 1)); return wer.Karte is not { } k ? 0 : _welt.Lernen.Fernglas(k, wer.Blick, f, Kern.Welt.Wetter.TagNr(tag), _welt.Wetter.FreieSicht(_zone, _g.Z[f], tag, 12)); }

    private readonly HashSet<(int, int)> _gegangen = new();
    /// <summary>Wer welche Etappe schon gegangen ist, für den Spielstand. Sonst lernte er nach dem Laden noch einmal dasselbe.</summary>
    internal int[] SchonGegangen { get => _gegangen.OrderBy(x => x).SelectMany(x => new[] { x.Item1, x.Item2 }).ToArray(); set { _gegangen.Clear(); for (int i = 0; i + 1 < value.Length; i += 2) _gegangen.Add((value[i], value[i + 1])); } }
    public void Gegangen(Mitglied wer, int von, int bis, DateOnly tag)
    {
        int a = Math.Min(von, bis), b = Math.Max(von, bis); if (wer.Karte is not { } k || a < 0 || b >= Lager.Length || a == b) return; var felder = Hinauf.Stellen.Skip(Lager[a]).Take(Lager[b] - Lager[a]).SelectMany(s => s.Glieder).Select(x => x.Feld).ToArray(); k.Geklettert(felder);
        if (_g.Schutz is not null || !_gegangen.Add((wer.Nummer, a))) return; int f = Feld(b); bool frei = _welt.Wetter.FreieSicht(_zone, _g.Z[f], tag, 12);          // auf dem Etappenblatt gibt es keine Aussicht
        _welt.Lernen.Geklettert(k, wer.Blick, felder, $"{f}|expedition", frei); _welt.Lernen.Vorbeigehen(k, wer.Blick, f, "expedition", Kern.Welt.Wetter.TagNr(tag), frei, wer.Geher.Ausstattung.Hat("fernglas"));
    }
    /// <summary>ANNAHME: Hinauf über Kletterstellen fällt so oft etwas hinunter wie bei einem Fehlversuch am Berg.</summary>
    public string? Verliert(Mitglied wer, Etappenblick b, DateOnly tag, Zufall wurf) => b.Steil <= 0 ? null : Kleinkram.Verliert(wer.Geher, _v.U.Regeln, () => b.Eis, true, b.Schwerste >= _v.U.Regeln.EisgeraeteAb, wurf);

    public int Zuschauen(Mitglied wer, int lager, DateOnly tag) { int f = Feld(Math.Min(lager, Lager.Length - 1)); if (wer.Karte is not { } k) return 0; _welt.Lernen.Zuschauen(k, f, 1, _welt.Wetter.FreieSicht(_zone, _g.Z[f], tag, 12)); return k.Zugeschaut(f); }
    public int Zugeschaut(Mitglied wer, int lager) => wer.Karte?.Zugeschaut(Feld(Math.Min(lager, Lager.Length - 1))) ?? 0;
    public (double Grau, double Hoechstens) Unbekannt(Mitglied wer, int bis) { if (wer.Karte is not { } k) return (0, 1); var f = Felder(bis - 1, bis); return (f.Length == 0 ? 0 : (double)f.Count(k.Grau) / f.Length, _welt.Regeln.GrauHoechstens(wer.Blick)); }
    /// <summary>Sucht die Aussichtsplätze auf der Karte des Einzelnen, vom Basislager aus. Den Planer hat der Kern.</summary>
    public Func<Mitglied, DateOnly, IReadOnlyList<Linien.Aussichtsplatz>>? Aussichten { get; init; }
    private readonly Dictionary<int, (DateOnly Tag, IReadOnlyList<Linien.Aussichtsplatz> Plaetze)> _aussicht = new();
    public IReadOnlyList<Linien.Aussichtsplatz> Aussicht(Mitglied wer, DateOnly tag)
    {
        if (Aussichten is null || wer.Karte is null) return Array.Empty<Linien.Aussichtsplatz>(); if (_aussicht.TryGetValue(wer.Nummer, out var a) && a.Tag == tag) return a.Plaetze;
        var p = Aussichten(wer, tag); _aussicht[wer.Nummer] = (tag, p); return p;
    }
    public bool SchauVon(Mitglied wer, int feld, DateOnly tag) => wer.Karte is { } k && _welt.Lernen.Fernglas(k, wer.Blick, feld, Kern.Welt.Wetter.TagNr(tag), _welt.Wetter.FreieSicht(_zone, _g.Z[feld], tag, 12)) > 0;
    public double Hoehe(int feld) => _g.Z[feld];

    /// <summary>Darin stehen die Zelte mit ihrem Zustand (P118). Ohne wird der Sturm grob gewürfelt.</summary>
    public Func<Lagerbuch>? Buch { get; init; }
    /// <summary>Wem die Lager gehören.</summary>
    public const int Besitzer = -1;
    private Kern.Lager? Eigenes(int feld, DateOnly tag) { if (Buch is null) return null; foreach (var l in Buch().An(feld, tag)) if (l.Besitzer == Besitzer && l.TourLaeuft && !l.Weg) return l; return null; }
    public bool Verschuettet(int feld, DateOnly tag) { if (Buch is null) return false; bool weg = false; foreach (var l in Buch().An(feld, tag).ToArray()) if (l.Besitzer == Besitzer && l.TourLaeuft && l.Weg) { weg |= l.WegAm >= MountainMaster.Kern.Welt.Wetter.TagNr(tag) - 1 || l.WegAm == 0; Buch().Vergiss(l); } return weg; }
    private static Zeltstand Als(Kern.Lager l) => new(l.Zelte.Count(z => z == Geraetezustand.Angeschlagen), l.Zelte.Count(z => z == Geraetezustand.Kaputt), l.BrauchbareZelte, l.SchneeCm, l.Weg);
    public Zeltstand? Zelte(int feld, DateOnly tag) => Eigenes(feld, tag) is { } l ? Als(l) : null;
    public (Zeltstand? Vorher, Zeltstand? Danach) Nacht(int feld, DateOnly tag, IReadOnlyCollection<Koerper> bewohner, bool flach, bool gesichert = true, int zelte = int.MaxValue)
    {
        // Mehr Zelte, als Material da ist, stehen nirgends. Reicht es nicht, rücken sie zusammen (RED Prototyp 88)
        if (Buch is null) return (null, null); var b = Buch(); int braucht = Math.Max(1, Math.Min(zelte, (bewohner.Count + 1) / 2)); var l = Eigenes(feld, tag) ?? b.Baue(feld, Besitzer, tag, braucht);
        if (bewohner.Count > 0) { if (l.BrauchbareZelte < braucht) b.StelleZeltAuf(l, tag, braucht - l.BrauchbareZelte); b.ZiehEin(l, tag, bewohner); } else if (l.Bewohner > 0 || flach) b.ZiehAus(l, tag, flach);
        var vor = Als(l); l.KeinerSichert = !gesichert; l.Gedeckt = true; b.HoleNach(l, tag.AddDays(1)); l.KeinerSichert = l.Gedeckt = false; return (vor, Als(l));
    }
    public bool FlickeZelt(int feld, double ueberleben) { if (Buch is null) return false; foreach (var l in Buch().Alle) if (l.Feld == feld && l.Besitzer == Besitzer && l.TourLaeuft) for (int i = 0; i < l.Zelte.Count; i++) if (l.Zelte[i] == Geraetezustand.Angeschlagen) return Buch().Flicke(l, i, ueberleben); return false; }
    public (int Schaeden, bool Fort, double Stunden, bool Offen) PruefeSeile(IReadOnlyList<Mitglied> leute, int lager, DateOnly tag, double hoechstens = double.MaxValue)
    {
        var fix = _v.U.Fixseile; var r = _v.U.Rechnung.R; int schaeden = 0; bool fort = false, rest = false, sicht = _welt.WetterAn(Feld(lager), tag, 12).SchlechteSicht; double stunden = 0;
        // Was nicht mehr in den Tag passt, bleibt für morgen. Eine Arbeit wird aber immer fertig
        bool Passt(double h) { if (stunden > 0 && stunden + h > hoechstens) { rest = true; return false; } stunden += h; return true; }
        for (int i = Lager[lager - 1]; i < Lager[lager]; i++)
        {
            var st = Hinauf.Stellen[i]; if (!st.Klettern) continue; double legen = Zeit(_wer, st, tag.ToDateTime(new TimeOnly(9, 0)), false, false, out _) * r.Fixseil.LegenMal; if (!fix.Liegt(st)) { if (Passt(legen)) { fix.Lege(st, tag); fort = true; } continue; }
            var stuecke = fix.An(st, tag).ToArray(); foreach (var s in stuecke) { if (fix.Begraben(s, tag, 9)) { fix.GrabeAus(s, tag, 9); fort = true; } if (s.Zustand != Geraetezustand.Gut && leute.Any(l => fix.Bemerkt(s, l.Geher, tag, true, sicht)) && Passt(legen * r.Fixseil.AusbessernMal / Math.Max(1, stuecke.Length))) { fix.BessereAus(s, tag); schaeden++; } }
        }
        if (schaeden > 0 || fort) { _v.Vergiss(); _ketten.Clear(); _heute.Clear(); } return (schaeden, fort, stunden, rest);
    }
    public double EssenHaelt(double hoehe) => _v.L.EssenHaelt(hoehe);
    public double Verweht(int feld, DateOnly tag)
    {
        if ((Windstufe)Math.Max((int)_welt.WetterAn(feld, tag, 6).Wind, Math.Max((int)_welt.WetterAn(feld, tag, 14).Wind, (int)_welt.WetterAn(feld, tag, 22).Wind)) < Windstufe.Sturm) return 0;
        if (Eigenes(feld, tag) is { } l && l.SchneeCm >= _v.L.SchneeStufe) return 0;
        return _v.L.Weht[(int)_v.L.Schutz(_g, feld)];
    }
    public IReadOnlyList<int>? Bahn(int von, DateOnly tag, Unfallursache art, Func<double> wurf) => art is Unfallursache.Steinschlag or Unfallursache.Eisschlag or Unfallursache.Lawine or Unfallursache.Spalte ? Bahn(von, tag, art, wurf()) : null;
    private static Abgang Als(Unfallursache art) => art switch { Unfallursache.Lawine => Abgang.Lawine, Unfallursache.Steinschlag => Abgang.Steinschlag, Unfallursache.Spalte => Abgang.Spalte, _ => Abgang.Serac };
    public int MitteDerEtappe(int von) { von = Math.Clamp(von, 0, Lager.Length - 2); return Hinauf.Stellen[Math.Clamp((Lager[von] + Lager[von + 1]) / 2, 0, Hinauf.Stellen.Count - 1)].FeldBis; }
    public int Merktage(Unfallursache art) => _welt.Regeln.NachAbgang(Als(art)).Tage;
    public void Erfahren(Mitglied wer, IReadOnlyList<int> stellen, DateOnly tag, Unfallursache art) { if (wer.Karte is { } k) k.Passiert(stellen.SelectMany(i => Hinauf.Stellen[i].Glieder).Select(x => x.Feld).ToArray(), Kern.Welt.Wetter.TagNr(tag), Als(art), _welt.Regeln); }
    public bool SiehtSchaden(IReadOnlyList<Mitglied> leute, int lager, DateOnly tag)
    {
        var fix = _v.U.Fixseile; bool? sicht = null; for (int i = Lager[lager - 1]; i < Lager[lager]; i++) if (Hinauf.Stellen[i] is { Klettern: true } st) { if (!fix.Liegt(st)) return true; foreach (var s in fix.An(st, tag)) if (s.Zustand != Geraetezustand.Gut && s.SchadenSichtbar && leute.Any(l => fix.Bemerkt(s, l.Geher, tag, false, sicht ??= _welt.WetterAn(Feld(lager), tag, 12).SchlechteSicht))) return true; } return false;
    }
    public (bool Beschaedigt, bool Weg) Seile(int lager, DateOnly tag)
    {
        bool schlecht = false, weg = false; for (int i = Lager[lager - 1]; i < Lager[lager]; i++) { var st = Hinauf.Stellen[i]; if (!st.Klettern) continue; if (!_v.U.Fixseile.Liegt(st)) { weg = true; continue; } foreach (var s in _v.U.Fixseile.An(st, tag)) { schlecht |= s.Zustand != Geraetezustand.Gut; weg |= _v.U.Fixseile.Begraben(s, tag, 9); } } return (schlecht, weg);
    }

    // ---- Ein Beben (LAWINEN L6) ----------------------------------------------------------------------------------------------------------------------------

    public bool SpaltenOhneSeil(int lager, DateOnly tag)
    {
        for (int i = Lager[lager - 1]; i < Lager[lager]; i++) { var st = Hinauf.Stellen[i]; if (st.Klettern && _v.U.Fixseile.Liegt(st)) continue; foreach (var x in st.Glieder) if (_v.U.Gefahren.Spalten(x.Feld) > 0) return true; } return false;
    }
    public void SeileUeberNacht(DateOnly tag) { if (_v.U.SeileBis(tag.AddDays(1)) > 0) { _v.Vergiss(); _ketten.Clear(); _heute.Clear(); } }
    public IReadOnlyList<Beben> Beben(DateOnly tag) => _v.Schnell is not null ? Array.Empty<Beben>() : _v.U.BebenZwischen(tag.ToDateTime(TimeOnly.MinValue), tag.AddDays(1).ToDateTime(TimeOnly.MinValue)).ToArray();
    public int LawinenImBeben(Beben b) => _v.U.Bebt(b).Haenge.Count;
    public IReadOnlyList<Unfall>[] ImBeben(Beben b, int feld, bool imLager, IReadOnlyList<Mitglied> leute, Zufall w)
    {
        var st = imLager ? null : Hinauf.Stellen.FirstOrDefault(s => s.Glieder.Any(x => x.Feld == feld)); double anteil = 0; if (st is not null) { double m = 0; foreach (var x in st.Glieder) { if (x.Feld == feld) { m += x.LaengeM / 2; break; } m += x.LaengeM; } anteil = m / Math.Max(1, st.LaengeM); }
        var wie = st is null ? null : new Vorgehen { AmFixseil = st.Klettern, Abstand = st.Klettern ? Abstand.Zusammen : _v.U.WieWeit(st, leute.Count, b.Tag, b.Uhr, null) }; bool nachts = imLager && b.Uhr is < 6 or > 21;
        return _v.U.ImBeben(leute.Select(l => l.Geher).ToArray(), _v.U.Bebt(b), feld, w, st, wie, anteil, 0, nachts ? l => l.Koerper.WachtRechtzeitigAuf : null).Stuecke.Select(s => s.Unfaelle).ToArray();
    }
    public bool LagerWegImBeben(Beben b, int feld) => _v.U.Trifft(_v.U.Bebt(b), feld) is not null;
    public int FeldAufEtappe(int etappe, double anteil)
    {
        double ganz = 0; for (int i = Lager[etappe]; i < Lager[etappe + 1]; i++) ganz += Hinauf.Stellen[i].Minuten; double x = anteil * ganz;
        for (int i = Lager[etappe]; i < Lager[etappe + 1]; i++) { var st = Hinauf.Stellen[i]; if (x > st.Minuten && i < Lager[etappe + 1] - 1) { x -= st.Minuten; continue; } double m = Math.Min(1, x / Math.Max(.01, st.Minuten)) * st.LaengeM; foreach (var g in st.Glieder) if ((m -= g.LaengeM) <= 0) return g.Feld; return st.FeldBis; }
        return Hinauf.Stellen[^1].FeldBis;
    }
    public int PauseNachBeben(Beben b) => _welt.Beben.Von(b.Staerke).PauseTage;
    public bool BrichtNachBebenAb(Beben b, Wesen leiter, int nummer) => _v.U.BrichtNachBebenAb(b, leiter, nummer);

    /// <summary>Ein Lager geht verloren, wenn eine Lawine oder ein Serac darüber kommt, oder wenn im Sturm die Zelte brechen. ANNAHME: Dafür müsste jedes Zelt in einer Nacht zweimal schlechter werden (P123).</summary>
    public IEnumerable<int> Zerstoert(DateOnly tag, IReadOnlyList<Expeditionslager> lager, Zufall w)
    {
        var weg = new List<int>(); _woran.Clear();
        for (int i = 1; i < lager.Count; i++) if (lager[i].Steht)
        {
            int f = lager[i].Feld; double schnee = _v.U.Gefahren.LawinenJeTag(f, tag, 20), c = schnee + _g.Serac[f] * _v.U.Gefahren.R.SeracKarte, berg = c; var wind = _welt.WetterAn(f, tag, 22).Wind;
            if (Buch is null && wind >= Windstufe.Sturm) { double z = _v.L.ZeltSchlechter(_g.Grat[f] != 0 ? Windschutz.Ausgesetzt : Windschutz.Normal, wind, tag.Year, false, true, 5); c = 1 - (1 - Math.Min(1, c)) * (1 - z * z); }
            if (c > 0 && w.Random() is var u && u < c) { weg.Add(i); if (u < berg) { _woran[i] = (u < schnee ? Unfallursache.Lawine : Unfallursache.Eisschlag, f); if (Eigenes(f, tag) is { } zelte) Buch!().Vergiss(zelte); } }
        }
        return weg;
    }
    public double LagerDroht(int feld, DateOnly tag, double nochSchneeCm = 0) => Math.Min(1, (nochSchneeCm > 0 ? _v.U.Gefahren.LawinenNachSchnee(feld, tag, 20, nochSchneeCm) : _v.U.Gefahren.LawinenJeTag(feld, tag, 20)) + _g.Serac[feld] * _v.U.Gefahren.R.SeracKarte);
    private readonly Dictionary<int, (Unfallursache Woran, int Feld)> _woran = new();
    /// <summary>Ein Zelt schützt nicht vor Lawinen und Eisschlag. Wer darin liegt, den trifft es wie unterwegs, und graben können nur die anderen, die auch dort waren (EICHEN-C).</summary>
    public (Unfallursache Woran, Unfallfolge Folge)? ImLager(int lager, int leute, Zufall w)
    {
        if (!_woran.TryGetValue(lager, out var x)) return null; var tr = _v.U.Treffer;
        if (x.Woran == Unfallursache.Lawine) { var m = _v.U.Gefahren.R.Mitgerissen; return (x.Woran, Gefahren.Treffer.Wirf(tr.LawineTot(false, Math.Max(0, leute - 1), null), m.Schwer, m.Leicht, w)); }
        var (tot, schwer, leicht) = tr.Serac(_g.Steil[x.Feld]); return (x.Woran, Gefahren.Treffer.Wirf(tot, schwer, leicht, w));
    }

    // ---- Zum Planen ----------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Wie das Gelände über dem letzten Platz aussieht, so wie zuletzt gerechnet. Danach richtet sich, wie viele zusammen zum Gipfel gehen (P237).</summary>
    public Gipfelgelaende Oben { get; private set; } = Gipfelgelaende.SteilOderUnbekannt;

    /// <summary>Hängen oben nach dem Plan Seile, gehen an steilen Stellen mehr zusammen als ohne.</summary>
    public Gipfelgelaende GipfelgelaendeFuer(Expeditionsplan plan) => plan.Gipfelseile && Oben == Gipfelgelaende.SteilOderUnbekannt ? Gipfelgelaende.SteilMitFixseil : Oben;

    /// <summary>Die Zeiten über die ganze Linie. Beim Planen werden sie viele Male gebraucht und hängen nur an Tag, Flaschen und Seilen, deshalb werden sie einmal gerechnet (FIX-13, Umplanen war zu langsam).</summary>
    private sealed record Zeitkette(double[] Auf, double[] Luft, double[] Frei, double[] SteilAuf, double[] SteilZu, double[] KletterAuf, double[] Ab, DateTime Wann);
    private readonly Dictionary<(DateOnly, bool, bool), Zeitkette> _ketten = new(); private readonly Dictionary<int, bool> _stufe = new();
    /// <summary>
    /// Wie lange eine Stelle beim Planen zählt: Schnee und Boden wie an diesem guten Tag, der Wind aber so, wie er in dem Monat auf dieser Höhe üblich ist. Ein einziger Tag mit wenig Wind brächte zu wenige Lager und zu wenige Tage (FIX-16).
    /// Der Wind bremst nur das Gehen. Dass er auch das Klettern etwas schwerer macht, zählt hier nicht, das trifft nur kurze Stücke.
    /// </summary>
    /// <param name="gipfel">Am Gipfeltag warten sie auf gutes Wetter. Zwischen den Lagern tragen sie unter 6.800 m auch an schlechten Tagen, darüber nicht (P98).</param>
    private double Planzeit(IReadOnlyList<Mitglied> wer, Stelle st, DateTime wann, bool ab, bool seil, bool gipfel)
    {
        double ganz = Zeit(wer, st, wann, ab, seil, out _); var r = _v.U.Rechnung; double geht = !st.Klettern ? 1 : seil ? 1 - r.FixseilKletterAnteil(wer[0].Geher, st) : r.GehAnteil(st); if (geht <= 0) return ganz;
        int f = st.FeldVon; var (d, h) = Vorausschau.Zeit(wann); double heute = r.R.WindGehen(r.V.Um(f, d, h).AmMann), ueblich = 0; int monat = (gipfel ? d : d.AddDays(Gipfeltage[0])).Month;
        var oft = _welt.Wetter.Windklima(_zone, _g.Z[f], monat, gipfel || _g.Z[f] >= Hochlager, _welt.Talwind.AmKletterer(_g, f)); for (int i = 0; i < oft.Count; i++) ueblich += oft[i] * r.R.WindGehen((Windstufe)i);
        return ganz * (1 - geht + geht * ueblich / heute);
    }
    private const double Hochlager = 6800;
    private Zeitkette Kette(DateOnly tag, bool flaschen, bool gipfelseile)
    {
        gipfelseile |= Hergerichtet(tag.AddDays(Gipfeltage[0])); int n = Hinauf.Stellen.Count; var auf = new double[n + 1]; var luft = new double[n + 1]; var frei = new double[n + 1]; var steilAuf = new double[n + 1]; var steilZu = new double[n + 1]; var kletterAuf = new double[n + 1]; var wann = _v.GuteZeit(tag.ToDateTime(new TimeOnly(9, 0)), _g.Z[Hinauf.Stellen[^1].FeldBis]);
        // Zum Gipfel geht es erst an einem ordentlichen Tag gegen Ende der Reise, darauf warten sie. Mit dem Wind vom ersten Tag zu rechnen, brächte Lager bis auf den Gipfel (EICHEN-C, ANNAHME: der beste von vier guten Tagen in Woche 4 bis 7)
        var oben = wann; double kurz = double.MaxValue; int ab0 = Math.Max(0, n - Math.Max(5, n / 4));
        foreach (int t in Gipfeltage) { var d0 = _v.GuteZeit(tag.AddDays(t).ToDateTime(new TimeOnly(9, 0)), _g.Z[Hinauf.Stellen[^1].FeldBis]); double h = 0; for (int i = ab0; i < n; i++) h += Planzeit(_wer, Hinauf.Stellen[i], d0, false, gipfelseile, true); if (h < kurz) (kurz, oben) = (h, d0); }
        for (int i = n - 1; i >= 0; i--) { double za = Planzeit(_wer, Hinauf.Stellen[i], wann, false, true, false); auf[i] = auf[i + 1] + za; steilZu[i] = steilZu[i + 1] + (Hinauf.Stellen[i].Klettern ? za * _v.U.Rechnung.FixseilKletterAnteil(_wer[0].Geher, Hinauf.Stellen[i]) : 0); double h = Planzeit(_wer, Hinauf.Stellen[i], oben, false, gipfelseile, true); luft[i] = luft[i + 1] + (flaschen ? Planzeit(_mitLuft, Hinauf.Stellen[i], oben, false, gipfelseile, true) : h); kletterAuf[i] = kletterAuf[i + 1] + (Hinauf.Stellen[i].Klettern ? h * (gipfelseile ? _v.U.Rechnung.FixseilKletterAnteil(_wer[0].Geher, Hinauf.Stellen[i]) : 1) : 0); steilAuf[i] = steilAuf[i + 1] + (Hinauf.Stellen[i].Klettern ? h * (1 - _v.U.Rechnung.GehAnteil(Hinauf.Stellen[i])) : 0); frei[i] = frei[i + 1] + Planzeit(_wer, Hinunter.Stellen[n - 1 - i], oben, true, gipfelseile, true); }
        // Am Seil hinunter bis zu jeder Stelle, damit jede Etappe nur noch eine Differenz ist
        var ab = new double[n + 1]; for (int i = 0; i < n; i++) ab[i + 1] = ab[i] + Planzeit(_wer, Zurueck(i), wann, true, true, false);
        return new(auf, luft, frei, steilAuf, steilZu, kletterAuf, ab, wann);
    }
    /// <summary>
    /// Der Berg für den Planer: alle Stellen, an denen ein Zelt stehen könnte, mit den Zeiten dazwischen. Ob ein Platz sicher ist, schätzt der Leiter.
    /// </summary>
    /// <param name="ausdauer">Vom Langsamsten im Team.</param>
    /// <param name="amGipfel">Vom Langsamsten, der zum Gipfel darf. Hochträger gehen nie mit hinauf.</param>
    /// <param name="sicher">Hält der Leiter dieses Feld für sicher genug zum Schlafen?</param>
    /// <param name="gipfelKraft">Was der Gipfeltag kostet: Stunden hinauf, davon steil, Stunden hinunter und die Höhe des Lagers. Ohne Flasche.</param>
    /// <param name="traegt">Kommen die Träger auf einer Etappe mit diesen Stunden hinauf und hinunter und zwischen diesen Höhen mit Last an einem Tag hin und zurück?</param>
    private static readonly int[] Gipfeltage = { 24, 31, 38, 45 };
    public Bergprofil Profil(double ausdauer, DateOnly tag, bool flaschen, Func<int, bool> sicher, Func<int, bool> unbekannt, double? amGipfel = null, Func<double, double, double, double, bool>? traegt = null, Func<double, double, double, double, double>? gipfelKraft = null, Func<Func<int, int, (double Auf, double Steil, double Von, double Bis)>, Lagerplaner.Angriffsblick>? angriff = null, bool gipfelseile = false)
    {
        int n = Hinauf.Stellen.Count; if (!_ketten.TryGetValue((tag, flaschen, gipfelseile), out var kette)) _ketten[(tag, flaschen, gipfelseile)] = kette = Kette(tag, flaschen, gipfelseile);
        double[] auf = _auf = kette.Auf, luft = kette.Luft, frei = kette.Frei, steilAuf = kette.SteilAuf, steilZu = kette.SteilZu, kletterAuf = kette.KletterAuf; var wann = kette.Wann;
        double langsam = 400 / (150 + 50 * Math.Max(1, ausdauer)); var stelle = new List<int> { 0 }; var pl = new List<Platzangebot>(); bool steil = false; var (d, uhr) = Vorausschau.Zeit(wann); pl.Add(new(Hinauf.Stellen[0].FeldVon, _g.Z[Hinauf.Stellen[0].FeldVon], 3, true));
        for (int i = 1; i < n; i++)
        {
            int f = Zeltfeld(i); steil |= Hinauf.Stellen[i - 1].Klettern; if (f == Oberstes) continue; if (_g.Z[f] >= LagerUnter) continue; if (!_stufe.TryGetValue(f, out bool stufe)) _stufe[f] = stufe = _v.L.Moeglich(_v.U.Rechnung, f, 0).Any(b => b.Was == Unterkunft.Zelt); if (_g.Lager[f] < 2 && !stufe) continue;
            pl.Add(new(f, _g.Z[f], _g.Lager[f], sicher(f), stufe, steil)); stelle.Add(i);
        }
        Stellen = stelle.ToArray(); int von = stelle[^1]; bool grau = false; double schwer = 0; bool grat = false; for (int i = von; i < n; i++) { var s = Hinauf.Stellen[i]; schwer = Math.Max(schwer, s.Wert); grau |= unbekannt(s.FeldBis); grat |= _g.Grat[s.FeldBis] != 0; }
        // Von einem Platz zum anderen, Stunden hinauf und hinunter an den Fixseilen
        bool AnEinemTag(int von, int platz) { double hin = auf[stelle[von]] - auf[stelle[platz]], ab = kette.Ab[stelle[platz]] - kette.Ab[stelle[von]]; return traegt!(hin, ab, _g.Z[Hinauf.Stellen[stelle[von]].FeldVon], _g.Z[Hinauf.Stellen[stelle[platz]].FeldVon]); }
        int hart = 0; for (int i = 1; i < n; i++) if (Hinauf.Stellen[i].Wert > Hinauf.Stellen[hart].Wert) hart = i;
        // Gute Ausdauer macht nur das Gehen schneller, nicht das Klettern (EICHEN-D, Punkt 20)
        double Dehnt(double ganz, double steil, double tempo) => ganz <= 0 ? 0 : (ganz - steil) * tempo + steil * Math.Max(1, tempo);
        return new Bergprofil(pl, (a, b) => Dehnt(_auf[stelle[a]] - _auf[stelle[b]], steilZu[stelle[a]] - steilZu[stelle[b]], langsam) * 1.17, (a, b) => _auf[stelle[a]] - _auf[stelle[b]], a => Dehnt(luft[stelle[a]] + frei[stelle[a]], kletterAuf[stelle[a]] * (luft[stelle[a]] + frei[stelle[a]]) / Math.Max(1e-9, luft[stelle[a]]), amGipfel is { } ag ? 400 / (150 + 50 * Math.Max(1, ag)) : langsam), Oben = schwer >= 3 || grau ? Gipfelgelaende.SteilOderUnbekannt : grat ? Gipfelgelaende.GratUndFirn : Gipfelgelaende.LeichterSchnee, _g.Fels[Hinauf.Stellen[hart].FeldVon] == 0, traegt is null ? null : AnEinemTag, gipfelKraft is null || flaschen ? null : a => gipfelKraft(luft[stelle[a]], steilAuf[stelle[a]], frei[stelle[a]], _g.Z[Hinauf.Stellen[stelle[a]].FeldVon]), flaschen ? null : angriff?.Invoke((a, b) => (luft[stelle[a]] - luft[stelle[b]], steilAuf[stelle[a]] - steilAuf[stelle[b]], _g.Z[Hinauf.Stellen[stelle[a]].FeldVon], _g.Z[Hinauf.Stellen[stelle[b]].FeldVon])));
    }
    /// <summary>
    /// Wo das Zelt steht, wenn hier eine neue Stelle anfängt: auf ihrem ersten Feld. Auf einer Linie, die keine Route der Karte ist, endet die Stelle davor oft gerade auf dem Band, dann steht es dort (SPIELTEST-1).
    /// </summary>
    /// <summary>Die Felder der Linie, wenn sie von der Route der Karte abweicht, sonst null.</summary>
    public int[]? Umgangen { get; set; }
    private Func<int, double>? _platzgefahr;
    /// <summary>Wie gefährlich dem Leiter ein Feld vorkommt, größer ist schlimmer. Null heißt, er schaut sich nur die Linie an (EICHEN-I Punkt 10).</summary>
    public Func<int, double>? Platzgefahr
    {
        get => _platzgefahr;
        set
        {
            _platzgefahr = value; _zelte.Clear(); if (value is null) return;
            for (int s = 1; s < Hinauf.Stellen.Count; s++)
            {
                int f = Linienfeld(s), beste = f; double am = value(f);
                foreach (int n in _g.Nachbarn(f)) if (n != Oberstes && _g.Lager[n] >= _g.Lager[f] && Math.Abs(_g.Z[n] - _g.Z[f]) <= 60 && value(n) is var x && x < am) { am = x; beste = n; }
                if (beste != f) _zelte[s] = beste;
            }
        }
    }
    /// <summary>Auf dem Gipfel steht nie ein Lager (FIX-13, Fund 28).</summary>
    private int Oberstes => Hinauf.Stellen[^1].FeldBis;
    private readonly Dictionary<int, int> _zelte = new();
    /// <summary>Die Zelte neben der Linie, je Stelle und Feld. Gehört in den Spielstand, denn nach dem Laden weiß niemand mehr, was der Leiter damals sah.</summary>
    public int[] Zeltfelder
    {
        get => _zelte.OrderBy(p => p.Key).SelectMany(p => new[] { p.Key, p.Value }).ToArray();
        set { _zelte.Clear(); for (int i = 0; i + 1 < value.Length; i += 2) _zelte[value[i]] = value[i + 1]; }
    }
    /// <summary>Das Zelt kommt auf das Feld der Linie oder daneben, je nachdem, wo er die wenigste Gefahr sieht. Wer schlecht einschätzt, stellt es auch mal in die Schussbahn.</summary>
    internal int Zeltfeld(int stelle) => _zelte.TryGetValue(stelle, out int f) ? f : Linienfeld(stelle);
    private int Linienfeld(int stelle) { int f = Hinauf.Stellen[stelle].FeldVon; if (stelle == 0 || Hinauf.Route is not null || _g.Lager[f] >= 2) return f; var davor = Hinauf.Stellen[stelle - 1]; return davor.Ort >= 0 && _g.Lager[davor.FeldBis] >= 2 ? davor.FeldBis : f; }
    /// <summary>Alle Felder der Linie, an denen ein Zelt stehen kann, dieselben, aus denen der Planer wählt.</summary>
    public int[] Zeltplaetze() => Enumerable.Range(1, Math.Max(0, Hinauf.Stellen.Count - 1)).Select(Zeltfeld).Where(f => f != Oberstes && (_g.Lager[f] >= 2 || _v.L.Moeglich(_v.U.Rechnung, f, 0).Any(b => b.Was == Unterkunft.Zelt))).Distinct().ToArray();
    /// <summary>FIX-20: Ab dieser Höhe steht nie ein Lager, weil sich keiner hoch genug anpassen kann, um dort zu bauen (P59). Ohne die Grenze plante der Leiter am Nordgrat des Everest Zelte auf 8.700 m und fand dann, dass sie nie fertig werden.</summary>
    public double LagerUnter { get; set; } = double.MaxValue;
    /// <summary>Zu jedem Platz aus <see cref="Profil"/> die Stelle auf der Linie.</summary>
    public int[] Stellen { get; private set; } = Array.Empty<int>();
}
