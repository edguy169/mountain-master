using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Linien;

/// <summary>
/// Linien finden, prüfen und ändern (S4.3, P136, P333). Derselbe Planer für den Spieler und alle anderen, jeder mit seiner Karte und seinem Können.
/// Er liest beim Fragen keine Datei und ändert nichts, erst wer eine Linie nimmt, legt sie ins <see cref="Linienbuch"/>.
/// </summary>
public sealed class Linienplaner
{
    private readonly WeltAmBerg _welt;
    private readonly Gelaende _g;
    private readonly Bewegungsregeln _bewegung;
    private readonly Linienbuch _buch;
    private readonly Bergbild _bild;
    private readonly Func<int, double>? _steckt;
    private readonly HashSet<int> _gipfel;

    public Linienregeln Regeln { get; }
    /// <summary>Wie der zuletzt Gefragte den Berg sieht.</summary>
    public Bergbild Bild => _bild;

    /// <param name="steckt">Welcher Anteil eines Felds auf bekannten Routen schon voller Haken steckt. Ohne Angabe keiner.</param>
    public Linienplaner(WeltAmBerg welt, Bewegungsregeln bewegung, Linienregeln regeln, Linienbuch buch, Func<int, double>? steckt = null)
    {
        _welt = welt; _g = welt.Gelaende; _bewegung = bewegung; Regeln = regeln; _buch = buch; _bild = new Bergbild(welt, bewegung);
        _gipfel = _g.Gipfel.Select(o => _g.Orte[o].Feld).Where(f => f >= 0).ToHashSet();
        if (steckt is not null) _steckt = f => _g.RoutenAmFeld(f).Any(welt.Jahr.Kennt) ? steckt(f) : 0;
    }

    // ---- Zeichnen -------------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Macht aus einem gezogenen Strich eine Kette (P333). Der Strich sind die Felder, über die die Maus ging, in dieser Reihenfolge. Wo sie nicht aneinanderliegen,
    /// füllt der Kletterer die Lücke mit dem, was er weiß, und das Stück ist als ergänzt markiert. Null, wenn weniger als zwei Felder übrig bleiben.
    /// </summary>
    /// <param name="davor">Eine angefangene Linie, an die der Strich anschließt.</param>
    public Linie? AusStrich(IReadOnlyList<int> strich, EigeneKarte karte, in Plankopf wer, int von = -1, int tag = 0, Linie? davor = null)
    {
        var felder = new List<int>(); var ergaenzt = new List<bool>(); var platz = new Dictionary<int, int>();
        void Dazu(int f, bool neu)
        {
            // Kommt der Strich auf ein Feld zurück, war das dazwischen ein Zittern der Hand. Über einen Gipfel und zurück ist Absicht.
            if (platz.TryGetValue(f, out int i))
            {
                bool gipfel = false;
                for (int k = i + 1; k < felder.Count; k++) gipfel |= _gipfel.Contains(felder[k]);
                if (!gipfel)
                {
                    for (int k = felder.Count - 1; k > i; k--) if (platz.GetValueOrDefault(felder[k], -1) == k) platz.Remove(felder[k]);
                    felder.RemoveRange(i + 1, felder.Count - i - 1); ergaenzt.RemoveRange(i + 1, ergaenzt.Count - i - 1);
                    if (!neu) ergaenzt[i] = false;
                    return;
                }
            }
            platz[f] = felder.Count; felder.Add(f); ergaenzt.Add(neu);
        }
        if (davor is not null) for (int i = 0; i < davor.Anzahl; i++) { platz[davor.Felder[i]] = i; felder.Add(davor.Felder[i]); ergaenzt.Add(davor.Ergaenzt(i)); }
        bool gelesen = false;
        foreach (int f in strich)
        {
            if (f < 0 || f >= _g.N) continue;                                       // neben dem Berg
            if (felder.Count > 0 && felder[^1] == f) continue;
            // Wer eine Route nachzeichnet, pendelt dort, wo sie es tut (P346)
            if (felder.Count > 0 && !_g.SindNachbarn(felder[^1], f) && !_g.PendelInRoute(felder[^1], f))
            {
                if (!gelesen) { _bild.Lies(karte, wer, tag); gelesen = true; }
                var l = Fuelle(felder[^1], f, davor is null ? null : platz);
                for (int i = 1; i < l.Length - 1; i++) Dazu(l[i], true);
            }
            Dazu(f, false);
        }
        return felder.Count < 2 ? null : Linie.Neu(_g, _buch.NeueId(), Linienart.Gezeichnet, felder, ergaenzt, von);
    }

    /// <summary>Sein Weg über eine Lücke, zuerst in der Nähe, zur Not überall.</summary>
    /// <param name="schon">Was schon zur Linie gehört. Führt ein Weg daran vorbei, nimmt er den, sonst ginge es ein Stück zurück und der letzte Punkt fiele weg.</param>
    private int[] Fuelle(int a, int b, Dictionary<int, int>? schon = null)
    {
        double Weit(int p, int q) { double x = _g.X[p] - _g.X[q], y = _g.Y[p] - _g.Y[q], z = _g.Z[p] - _g.Z[q]; return Math.Sqrt(x * x + y * y + z * z); }
        double erlaubt = Weit(a, b) * Regeln.KorridorMal + Regeln.KorridorPlusM;
        _bild.OhneAufschlag();
        // Zuerst ganz nah an der Geraden zwischen den zwei Punkten: Wer dicht nebeneinander klickt, will dort hinauf und nicht in einem Bogen um die halbe Wand
        double eng = Weit(a, b) * Regeln.KorridorMal;
        if (_bild.Suche(new[] { a }, new[] { b }, new Bergbild.Suchart { Pendeln = true, ZuSchwerMal = Regeln.ZuSchwerMal, Darf = f => f == a || f == b || schon?.ContainsKey(f) != true && Weit(a, f) + Weit(f, b) <= eng }) is { } gerade) return gerade;
        var art = new Bergbild.Suchart { Pendeln = true, ZuSchwerMal = Regeln.ZuSchwerMal, Darf = f => Weit(a, f) + Weit(f, b) <= erlaubt }; var weg = _bild.Suche(new[] { a }, new[] { b }, art);
        if (weg is not null && schon is not null && !schon.ContainsKey(b) && weg.Skip(1).Any(schon.ContainsKey))
        {
            var vorbei = _bild.Suche(new[] { a }, new[] { b }, new Bergbild.Suchart { Pendeln = true, ZuSchwerMal = Regeln.ZuSchwerMal, Darf = f => (f == a || !schon.ContainsKey(f)) && Weit(a, f) + Weit(f, b) <= erlaubt });
            if (vorbei is not null && _bild.Kosten(vorbei, art) <= Regeln.KorridorMal * _bild.Kosten(weg, art)) return vorbei;      // ein viel schlechterer Weg ist es nicht wert
        }
        return weg
            ?? _bild.Suche(new[] { a }, new[] { b }, new Bergbild.Suchart { Pendeln = true, ZuSchwerMal = Regeln.ZuSchwerMal })
            ?? throw new InvalidOperationException($"Von Feld {a} zu Feld {b} führt kein Weg");       // alle Felder hängen zusammen (P109)
    }

    /// <summary>Feld für Feld (P108): Ein Feld kommt dazu, liegt es nicht daneben, füllt er die Lücke.</summary>
    public Linie? Tippe(Linie linie, int feld, EigeneKarte karte, in Plankopf wer, int tag = 0) => AusStrich(new[] { feld }, karte, wer, linie.Von, tag, linie);

    /// <summary>Nimmt den letzten Schritt zurück. Gehört er zu einem ergänzten Stück, verschwindet das ganze Stück. Null, wenn nichts übrig bleibt.</summary>
    public Linie? Zuruecknehmen(Linie linie)
    {
        int n = linie.Anzahl - 1;
        while (n > 0 && linie.Ergaenzt(n - 1)) n--;
        return n < 2 ? null : Linie.Neu(_g, _buch.NeueId(), Linienart.Gezeichnet, linie.Felder.Take(n).ToArray(), Enumerable.Range(0, n).Select(linie.Ergaenzt).ToArray(), linie.Von);
    }

    // ---- Vorschläge -------------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Zwei oder drei verschiedene Linien, wie er sie auf seiner Karte findet, die beste zuerst (P136). Er macht Umwege um das Graue, bis wenig genug unbekannt ist.
    /// Verschiedene Kletterer finden so verschiedene Linien. Leer heißt, er weiß keinen Weg.
    /// </summary>
    /// <param name="starts">Wo es losgehen kann, sonst nur der Ausgangspunkt.</param>
    /// <param name="darf">Nur über diese Felder, etwa nur durch eine Wand. Ohne Angabe überall.</param>
    /// <param name="kurz">Auch Routen, die in der Wand enden (P340). Ohne Angabe nur bis zu den Zielen.</param>
    /// <param name="wand">Um welche Wand es dabei geht (Nummer des Wandnetzes). Ohne Angabe die, an deren Fuß er losgeht.</param>
    public IReadOnlyList<Vorschlag> Vorschlaege(EigeneKarte karte, in Plankopf wer, IReadOnlyList<int> starts, IReadOnlyList<int> ziele, int von = -1, int wieviele = 3, int tag = 0, Func<int, bool>? darf = null, Kurz kurz = Kurz.Nie, int wand = -1)
    {
        _bild.Lies(karte, wer, tag);
        var ganz = Finde(starts.ToArray(), ziele.ToArray(), wieviele, darf).Select(l => Mach(l, von)).ToArray();
        return kurz == Kurz.Nie ? ganz : MitKurzen(ganz, wand >= 0 ? wand : WandAm(starts), starts, von, wieviele, kurz);
    }

    // ---- Routen, die in der Wand enden (P340) ----------------------------------------------------------------------------------------------------

    /// <summary>Die Wand, an deren Fuß die meisten dieser Felder liegen, -1 wenn keine.</summary>
    private int WandAm(IReadOnlyList<int> starts)
    {
        var zahl = new Dictionary<int, int>();
        foreach (int s in starts)
        {
            var hier = new HashSet<int>(); if (_g.Wand[s] > 0) hier.Add(_g.Wand[s] - 1); foreach (int n in _g.Nachbarn(s)) if (_g.Wand[n] > 0) hier.Add(_g.Wand[n] - 1);
            foreach (int w in hier) zahl[w] = zahl.GetValueOrDefault(w) + 1;
        }
        return zahl.Count == 0 ? -1 : zahl.OrderByDescending(x => x.Value).ThenBy(x => x.Key).First().Key;
    }

    /// <summary>
    /// Hängt kurze Routen an, wenn ihm die ganze Wand zu schwer ist, er keinen Weg bis oben findet oder nur einen Tag hat und sie länger dauert. Mindestens eine passt immer noch in die Liste.
    /// </summary>
    private IReadOnlyList<Vorschlag> MitKurzen(IReadOnlyList<Vorschlag> ganz, int netz, IReadOnlyList<int> starts, int von, int wieviele, Kurz kurz)
    {
        bool einTag = kurz == Kurz.NurEinTag;
        if (einTag) ganz = ganz.Where(v => v.Meinung.Stunden <= Regeln.StundenAmTag).ToArray();
        if (netz < 0) return ganz;
        if (ganz.Count > 0 && GehtGanz(netz, einTag)) return ganz;
        var dazu = Kurze(netz, starts, von, Math.Max(1, wieviele - ganz.Count), einTag);
        if (dazu.Count == 0 || wieviele < 2 && ganz.Count > 0) return ganz;
        return ganz.Take(wieviele - Math.Min(dazu.Count, Math.Max(1, wieviele - ganz.Count))).Concat(dazu).Take(wieviele).ToArray();
    }

    /// <summary>
    /// Bis zu drei verschiedene kurze Routen durch den unteren Teil einer Wand, die höchste zuerst (P340). Sie enden dort, wo er nach seiner Meinung abseilen kann, und gehen nur über Felder, die er kennt.
    /// Bekannte Routen, die selbst in der Wand enden, kommen zuerst, höchstens die Hälfte der Plätze. Dahinter stehen neue Linien und Verlängerungen. Ein Stück einer bekannten langen Route schlägt er nicht vor, das bringt nichts.
    /// </summary>
    /// <param name="starts">Wo es losgeht. Liegt es nicht am Fuß der Wand, kommt der Weg dorthin dazu.</param>
    /// <param name="nurEinTag">Hinauf und wieder abgeseilt an einem Tag.</param>
    public IReadOnlyList<Vorschlag> KurzeRouten(EigeneKarte karte, in Plankopf wer, int netz, IReadOnlyList<int> starts, int von = -1, int wieviele = 3, int tag = 0, bool nurEinTag = false) { _bild.Lies(karte, wer, tag); return Kurze(netz, starts, von, wieviele, nurEinTag); }

    /// <summary>Kurze Routen für andere Kletterer: bekannte immer, neue nur, wenn ihm die ganze Wand zu schwer ist oder nicht in den einen Tag passt.</summary>
    public IReadOnlyList<Vorschlag> KurzeFuerAndere(EigeneKarte karte, in Plankopf wer, int netz, IReadOnlyList<int> starts, int von = -1, int wieviele = 3, int tag = 0, bool nurEinTag = false) { _bild.Lies(karte, wer, tag); return Kurze(netz, starts, von, wieviele, nurEinTag, !GehtGanz(netz, nurEinTag)); }

    /// <summary>Traut er sich durch die ganze Wand, vom Fuß bis zum oberen Rand, und passt das in einen Tag, wenn er nur einen hat?</summary>
    private bool GehtGanz(int netz, bool einTag)
    {
        var (unten, oben) = Rand(netz); if (unten.Length == 0 || oben.Length == 0 || Finde(unten, oben, 1, f => _g.Wand[f] == netz + 1).FirstOrDefault() is not { } durch) return false;
        var m = Meinung(Linie.Neu(_g, "", Linienart.Gesucht, durch)); return m.Zutrauen != Zutrauen.ZuSchwer && !(einTag && m.Stunden > Regeln.StundenAmTag);
    }

    private List<Vorschlag> Kurze(int netz, IReadOnlyList<int> starts, int von, int wieviele, bool nurEinTag, bool neue = true)
    {
        var aus = new List<Vorschlag>(); var gesehen = new List<HashSet<int>>();
        var enden = _g.Wandnetze[netz].FeldJePunkt.Where(f => f >= 0 && _g.Wand[f] == netz + 1 && !_bild.Grau[f] && !_bild.ZuSchwer[f] && SeiltAb(f)).Distinct().Where(f => Wandende.Von(_g, f, Regeln) == Linienende.InDerWand).OrderByDescending(f => _g.Z[f]).ThenBy(f => f).ToArray();
        var unten = Rand(netz).Unten.Where(f => !_bild.Grau[f] && !_bild.ZuSchwer[f]).ToArray();
        var art = new Bergbild.Suchart { Pendeln = true, NurBekanntes = true, Darf = f => _g.Wand[f] == netz + 1 };
        _bild.OhneAufschlag();
        foreach (var r in BekannteKurze(netz).OrderByDescending(r => r.Hoehenmeter).ThenBy(r => r.Nr))
        {
            if (aus.Count >= (neue ? (wieviele + 1) / 2 : wieviele)) break;
            var l = Linie.Aus(r); var m = Meinung(l); if (m.Zutrauen == Zutrauen.ZuSchwer || !m.TrautSich || nurEinTag && m.Stunden + AbseilStunden(r.Hoehenmeter) > Regeln.StundenAmTag) continue;
            if (gesehen.Any(o => r.Felder.Count(o.Contains) > (1 - Regeln.NeuAb) * r.Felder.Length)) continue;
            gesehen.Add(r.Felder.ToHashSet()); aus.Add(new Vorschlag(l, r, false, m));
        }
        for (int versuch = 0; neue && versuch < wieviele * 2 && aus.Count < wieviele; versuch++)
        {
            if (enden.Length == 0 || unten.Length == 0) break;
            _bild.SucheAlles(unten, art);
            int[]? beste = null;
            foreach (int f in enden)
            {
                if (_bild.WegZu(f) is not { Length: > 1 } w) continue;
                double hoch = _g.Z[f] - _g.Z[w[0]];
                if (hoch < Regeln.KurzMindestensM) continue;
                if (nurEinTag && _bild.Stunden(w, _welt.Jahr.Jahr, _steckt) + AbseilStunden(hoch) > Regeln.StundenAmTag) continue;
                if (gesehen.Any(o => w.Count(o.Contains) > (1 - Regeln.NeuAb) * w.Length) || !Lohnt(w)) continue;
                beste = w; break;
            }
            if (beste is null) break;
            gesehen.Add(beste.ToHashSet()); _bild.Verteuere(beste, _welt.Regeln.AndereLinieAufschlag);
            aus.Add(Mach(beste, von));
        }
        _bild.OhneAufschlag();
        return aus.Select(v => MitZustieg(v, starts, von)).ToList();
    }

    /// <summary>Was in dieser Wand schon jemand gemacht hat und mitten darin aufhört.</summary>
    private IEnumerable<Route> BekannteKurze(int netz) => _g.Routen.Where(r => !r.Versuch && r.GleichWie is null && r.Folgt is null && r.Felder.Length > 1 && _g.Wand[r.Felder[^1]] == netz + 1 && _welt.Jahr.Kennt(r.Nr) && Wandende.Von(_g, r.Felder[^1], Regeln) == Linienende.InDerWand);

    /// <summary>Die Wand, durch die der größte Teil dieser Route geht, -1 wenn sie mehr als die Hälfte außerhalb verläuft.</summary>
    public int WandDer(Route r)
    {
        var w = r.Felder.Where(f => _g.Wand[f] > 0).GroupBy(f => _g.Wand[f] - 1).OrderByDescending(x => x.Count()).ThenBy(x => x.Key).FirstOrDefault(); return w is not null && w.Count() * 2 > r.Felder.Length ? w.Key : -1;
    }

    /// <summary>Die Wand, durch die die meisten bekannten Routen auf diesen Berg gehen, -1 wenn keine.</summary>
    public int WandVon(string ziel) => _g.RoutenAmZiel(ziel).Where(_welt.Jahr.Kennt).Select(nr => WandDer(_g.Routen[nr])).Where(w => w >= 0).GroupBy(w => w).OrderByDescending(x => x.Count()).ThenBy(x => x.Key).Select(x => (int?)x.Key).FirstOrDefault() ?? -1;

    /// <summary>Der Weg vom Ausgangspunkt zum Einstieg kommt davor, wenn er nicht schon am Fuß der Wand steht und einen kennt.</summary>
    private Vorschlag MitZustieg(Vorschlag v, IReadOnlyList<int> starts, int von)
    {
        var l = v.Linie; if (starts.Count == 0 || starts.Any(s => l.Platz(s) >= 0 || _g.Wand[s] == _g.Wand[l.Start] || _g.SindNachbarn(s, l.Start))) return v;
        var hin = _bild.Suche(starts.ToArray(), new[] { l.Start }, new Bergbild.Suchart { ZuSchwerMal = Regeln.ZuSchwerMal, GrauExtra = 1 });
        if (hin is null) return v;
        int h = Array.FindIndex(hin, f => l.Platz(f) >= 0); var ganz = hin[..h].Concat(l.Ab(l.Platz(hin[h]))).ToArray();
        return Mach(ganz, von);
    }

    internal double AbseilStunden(double meter) => meter / _bewegung.Sichern.SeillaengeM * _bewegung.Abseilen.StundenZuZweit;
    private bool SeiltAb(int f) => Wandende.KannAbseilen(_g, f, _bild.Riss(f), _bild.Wer.Bohrzeug, Wandende.StehtStand(_g, f, r => _welt.Jahr.Kennt(r.Nr)), Regeln);

    /// <summary>Neu, eine Verlängerung oder eine bekannte Route, die auch dort zu Ende ist.</summary>
    private bool Lohnt(int[] w)
    {
        if (!Neuheit.Klettert(_g, w, _bewegung.KletternAb)) return false;
        if (Neuheit.NeueFelder(_g, w, r => _welt.Jahr.Kennt(r.Nr)) >= Regeln.NeuAb) return true;
        foreach (int nr in _g.RoutenAmFeld(w[^1])) if (_welt.Jahr.Kennt(nr) && _g.Routen[nr] is { Versuch: false } r && r.Felder.Length > 1 && r.Felder[^1] == w[^1] && Neuheit.Neu(Neuheit.Zaehlt(_g, r.Felder), w) < Regeln.NeuAb) return true;
        return false;
    }

    /// <summary>Darf diese Linie so aufhören (P340)? In der Wand nur dort, wo er nach seiner Meinung abseilen kann.</summary>
    public (Linienende Wo, bool Geht) Ende(Linie linie, EigeneKarte karte, in Plankopf wer, int tag = 0) { _bild.Lies(karte, wer, tag); var m = Meinung(linie); return (m.Ende, m.Ende != Linienende.InDerWand || m.KannAbseilen); }

    private Vorschlag Mach(int[] felder, int von)
    {
        var linie = Linie.Neu(_g, Linienbuch.Suchkennung(felder, von), Linienart.Gesucht, felder, null, von);
        var (route, neu) = Neuheit.Aehnlichste(_g, felder, r => _welt.Jahr.Kennt(r.Nr));
        if (neu >= Regeln.NeuAb) route = null;
        bool klettert = Neuheit.Klettert(_g, felder, _bewegung.KletternAb);
        return new Vorschlag(linie, route, route is null && klettert && Neuheit.NeueFelder(_g, felder, r => _welt.Jahr.Kennt(r.Nr)) >= Regeln.NeuAb, Meinung(linie));
    }

    /// <summary>
    /// Dasselbe, aber durch eine bestimmte Wand, wenn es ihm um die Wand geht und nicht nur um den Gipfel (P225). Vom Ausgangspunkt zum Wandfuß, durch die Wand und weiter zum Gipfel.
    /// </summary>
    /// <param name="kurz">Auch Routen, die in der Wand enden (P340).</param>
    public IReadOnlyList<Vorschlag> DurchDieWand(EigeneKarte karte, in Plankopf wer, int netz, int start, int gipfel, int von = -1, int wieviele = 3, int tag = 0, Kurz kurz = Kurz.Nie)
    {
        _bild.Lies(karte, wer, tag);
        var ganz = Durch(netz, start, gipfel, von, wieviele);
        return kurz == Kurz.Nie ? ganz : MitKurzen(ganz, netz, new[] { start }, von, wieviele, kurz);
    }
    private IReadOnlyList<Vorschlag> Durch(int netz, int start, int gipfel, int von, int wieviele)
    {
        var (unten, oben) = Rand(netz);
        if (unten.Length == 0 || oben.Length == 0) return Array.Empty<Vorschlag>();
        var aus = new List<Vorschlag>();
        foreach (var l in Finde(unten, oben, wieviele, f => _g.Wand[f] == netz + 1))
        {
            // Hin geht man außen herum, oben den kürzesten Weg. Das Klettern im Zustieg nimmt er in Kauf, wenn es nicht anders geht
            var art = new Bergbild.Suchart { ZuSchwerMal = Regeln.ZuSchwerMal, GrauExtra = 1 };
            var hin = _bild.Suche(new[] { start }, new[] { l[0] }, art); var weiter = _bild.Suche(new[] { l[^1] }, new[] { gipfel }, art);
            if (hin is null || weiter is null) continue;
            // Trifft der Zustieg die Linie schon weiter oben, geht es dort los, und oben genauso
            var platz = new Dictionary<int, int>(); for (int i = 0; i < l.Length; i++) platz[l[i]] = i;
            int h = Array.FindIndex(hin, platz.ContainsKey), w = Array.FindLastIndex(weiter, platz.ContainsKey);
            int a = platz[hin[h]], b = platz[weiter[w]];
            if (b <= a) continue;
            var ganz = hin[..h].Concat(l[a..(b + 1)]).Concat(weiter[(w + 1)..]).ToArray();
            aus.Add(Mach(ganz.Distinct().Count() == ganz.Length ? ganz : l, von));
        }
        return aus;
    }

    /// <summary>Wo man in eine Wand einsteigt und oben wieder herauskommt: Felder der Wand mit einem Nachbarn außerhalb, unten tiefer, oben höher.</summary>
    public (int[] Unten, int[] Oben) Rand(int netz) => Rand(_g, netz, Regeln.WandAnteil);
    public static (int[] Unten, int[] Oben) Rand(Gelaende g, int netz, double anteil)
    {
        var f = g.Wandnetze[netz].FeldJePunkt.Where(x => x >= 0 && g.Wand[x] == netz + 1).Distinct().OrderBy(x => x).ToArray();
        if (f.Length == 0) return (f, f);
        double tief = f.Min(x => g.ZMin[x]), hoch = f.Max(x => g.ZMax[x]), t = anteil * (hoch - tief);
        var unten = f.Where(x => g.Z[x] <= tief + t && Aussen(x, y => g.Z[y] < g.Z[x])).ToArray();
        var oben = f.Where(x => g.Z[x] >= hoch - t && Aussen(x, y => g.Z[y] > g.Z[x])).ToArray();
        return (unten, oben);
        bool Aussen(int x, Func<int, bool> so) { foreach (int y in g.Nachbarn(x)) if (g.Wand[y] != netz + 1 && so(y)) return true; return false; }
    }

    private List<int[]> Finde(int[] starts, int[] ziele, int wieviele, Func<int, bool>? darf)
    {
        double erlaubt = _welt.Regeln.GrauHoechstens(_bild.Wer.Blick);
        var aus = new List<int[]>(); var gesehen = new List<HashSet<int>>();
        _bild.OhneAufschlag(); var reihe = new Suchreihe(_bild, starts, ziele, darf);
        for (int versuch = 0; versuch < wieviele * 2 && aus.Count < wieviele; versuch++)
        {
            int[]? beste = null; double anteil = 0;
            foreach (int extra in new[] { 0, 1, 3, 10, 40 })
            {
                var l = reihe.Suche(extra);
                if (l is null || l.Length < 2) break;
                double a = (double)l.Count(f => _bild.Grau[f]) / l.Length;
                if (beste is null || a < anteil - .001) { beste = l; anteil = a; }
                if (a <= erlaubt) break;
            }
            if (beste is null) break;
            reihe.Verteuere(beste, _welt.Regeln.AndereLinieAufschlag);
            if (gesehen.Any(o => beste.Count(o.Contains) > (1 - Regeln.NeuAb) * beste.Length)) continue;
            gesehen.Add(beste.ToHashSet());
            aus.Add(beste);
        }
        _bild.OhneAufschlag();
        return aus;
    }

    // ---- Meinung ----------------------------------------------------------------------------------------------------------------------------

    /// <summary>Seine Meinung zu einer Linie. Vorher muss seine Karte gelesen sein, das tut <see cref="Beurteile"/> oder jede Suche.</summary>
    private Linienmeinung Meinung(Linie l)
    {
        double schwerste = 0, drueber = double.NegativeInfinity, gefahr = 0, bohr = 0, lang = 0, auf = 0; int grau = 0; bool haken = false, pendelt = l.Route is { Pendel.Length: > 0 };
        foreach (var x in Weg.Glieder(_g, l.Felder, 1))
        {
            int f = x.Feld;
            lang += x.LaengeM; auf += Math.Max(0, x.Hoehenmeter);
            if (_bild.Grau[f]) { grau++; continue; }                                 // über das, was er nie sah, sagt er nur, dass er es nicht kennt
            schwerste = Math.Max(schwerste, _bild.Wert(f)); gefahr = Math.Max(gefahr, _bild.Gefahr[f]);
            if (Bergbild.Ganz(_bild.Wert(f)) >= _bewegung.KletternAb) drueber = Math.Max(drueber, _bild.Drueber(f));        // wo man geht, braucht es kein Können (Funde 22 und 76)
            haken |= _bild.MitHaken[f];
            if (_g.Art[f] == Gelaende.Klettern && _g.Fels[f] >= 3 && _bild.Riss(f) == 4 && Bergbild.Ganz(_bild.Schwer[f]) >= 8) bohr += x.LaengeM / _bewegung.Haken.MeterJeTeil;
        }
        for (int i = 1; i < l.Anzahl; i++) if (!_g.SindNachbarn(l.Felder[i - 1], l.Felder[i]) && _g.PendelVon(l.Felder[i - 1], l.Felder[i]) is { } p) { pendelt = true; schwerste = Math.Max(schwerste, _bewegung.Pendeln.Wert(p.SeitlichM)); drueber = Math.Max(drueber, _bild.PendelDrueber(p)); }
        var traut = drueber <= .5 ? Zutrauen.Schafft : drueber <= Regeln.SchwerBis + .5 ? Zutrauen.Schwer : Zutrauen.ZuSchwer;       // gerundet höchstens gleich, höchstens 2 darüber (P325)
        double unbekannt = (double)grau / l.Anzahl, stunden = _bild.Stunden(l.Felder, _welt.Jahr.Jahr, _steckt);
        bool sicher = unbekannt <= _welt.Regeln.GrauHoechstens(_bild.Wer.Blick);
        int tage = Math.Max(1, (int)Math.Ceiling(stunden / Regeln.StundenAmTag));
        var m = new Linienmeinung(stunden, tage, lang, auf, schwerste, traut, haken, _bild.LinieGefahr(l.Felder), gefahr, unbekannt, sicher, (int)Math.Round(bohr), Array.Empty<TextRef>()) { Ende = Wandende.Von(_g, l.Ziel, Regeln), KannAbseilen = SeiltAb(l.Ziel), Pendelt = pendelt };
        return m with { Saetze = Saetze(l, m) };
    }

    private List<TextRef> Saetze(Linie l, Linienmeinung m)
    {
        var s = new List<TextRef>();
        void Sagt(string schluessel, params (string, object)[] werte) { if (s.Count < 3) s.Add(TextRef.Von(schluessel, werte)); }
        if (m.Zutrauen == Zutrauen.ZuSchwer) Sagt("linie.zu_schwer");
        if (!m.TrautSich) Sagt("linie.zu_unbekannt");
        if (m.Ende == Linienende.InDerWand) Sagt(m.KannAbseilen ? "linie.kein_gipfel" : "linie.kein_stand");
        int gipfel = l.Ziel; double je100 = 0;
        if (_gipfel.Contains(gipfel))
        {
            var d = Direttissima.Miss(_g, l.Felder, gipfel, Regeln);
            if (d.Wand >= 0 && d.WandhoeheM >= Regeln.DirektWandAbM)
            {
                je100 = m.Bohrhaken / d.WandhoeheM * 100;
                if (l.Route is null && d.Gerade && je100 <= Regeln.DirektBohrhaken && !Direttissima.SchonGemacht(_welt, d.Wand, gipfel, Regeln)) Sagt("linie.erste_direttissima");
            }
        }
        else if (m.AufstiegM > 0) je100 = m.Bohrhaken / m.AufstiegM * 100;
        if (je100 > Regeln.DirektBohrhaken) Sagt("linie.viel_bohren");
        if (m.SchlimmsteGefahr >= Regeln.GefahrGrossAb) Sagt("linie.gefaehrlich");
        if (m.Zutrauen == Zutrauen.Schwer) Sagt("linie.schwer");
        if (m.Tage > 1 && !l.Felder.Any(f => _g.Lager[f] >= 1 && !_bild.Grau[f])) Sagt("linie.kein_schlafplatz");
        if (m.MitHaken) Sagt("linie.mit_haken");
        if (m.Pendelt) Sagt("linie.mit_pendel");
        if (m.TrautSich && m.Unbekannt > 0) Sagt("linie.etwas_unbekannt");
        if (m.Zutrauen == Zutrauen.Schafft && m.TrautSich) Sagt("linie.schafft");
        if (m.SchlimmsteGefahr <= Regeln.GefahrRuhigBis && m.TrautSich) Sagt("linie.ruhig");
        return s;
    }

    /// <summary>Was er zu einer Linie sagt, egal woher sie kommt.</summary>
    public Linienmeinung Beurteile(Linie linie, EigeneKarte karte, in Plankopf wer, int tag = 0) { _bild.Lies(karte, wer, tag); return Meinung(linie); }

    /// <summary>Dasselbe für viele Linien auf einmal, etwa für die Liste der bekannten Routen. Seine Karte wird nur einmal gelesen.</summary>
    public IReadOnlyList<Linienmeinung> Beurteile(IReadOnlyList<Linie> linien, EigeneKarte karte, in Plankopf wer, int tag = 0) { _bild.Lies(karte, wer, tag); return linien.Select(Meinung).ToArray(); }

    // ---- Schwerste und gefährlichste Stellen, Umwege -------------------------------------------------------------------------------------------

    /// <summary>Die schwersten und die gefährlichsten Stellen, wie er sie sieht (P333), jede Art für sich, die schlimmste zuerst.</summary>
    public IReadOnlyList<Markierung> Markiere(Linie linie, EigeneKarte karte, in Plankopf wer, int tag = 0)
    {
        _bild.Lies(karte, wer, tag);
        var glieder = Weg.Glieder(_g, linie.Felder, 1);
        var aus = new List<Markierung>();
        aus.AddRange(Schlimmste(linie, glieder, Markierungsart.Schwer, Regeln.SchwerAb, Regeln.SchwerAbstand));
        aus.AddRange(Schlimmste(linie, glieder, Markierungsart.Gefahr, Regeln.GefahrAb, Regeln.GefahrAbstand));
        return aus;
    }

    // Bei der Schwierigkeit zählt, wie weit sie über seinem Können liegt, sonst stünde eine leichte Eisstelle für den Felsmann nie da
    private double Schlimm(int f, Markierungsart a) => a == Markierungsart.Schwer ? _bild.Drueber(f) : _bild.Gefahr[f];
    private double Zeigt(int f, Markierungsart a) => a == Markierungsart.Schwer ? _bild.Schwer[f] : _bild.Gefahr[f];

    private List<Markierung> Schlimmste(Linie l, Glied[] glieder, Markierungsart art, double ab, double abstand)
    {
        var aus = new List<Markierung>(); var weg = new bool[l.Anzahl];
        double hoechste = double.NaN;
        while (aus.Count < Regeln.StellenJeArt)
        {
            int m = -1;
            for (int i = 0; i < l.Anzahl; i++)
                if (!weg[i] && !_bild.Grau[l.Felder[i]] && Zeigt(l.Felder[i], art) >= ab && (m < 0 || Schlimm(l.Felder[i], art) > Schlimm(l.Felder[m], art))) m = i;
            if (m < 0) break;
            double s = Schlimm(l.Felder[m], art);
            if (double.IsNaN(hoechste)) hoechste = s; else if (s < hoechste - abstand) break;
            int von = m, bis = m; double lang = glieder[m].LaengeM;
            bool Passt(int i) => i >= 0 && i < l.Anzahl && !weg[i] && !_bild.Grau[l.Felder[i]] && Schlimm(l.Felder[i], art) >= s - Regeln.UmMindestens && lang + glieder[i].LaengeM <= Regeln.StelleM;
            while (true)
            {
                if (Passt(bis + 1)) lang += glieder[++bis].LaengeM;
                else if (Passt(von - 1)) lang += glieder[--von].LaengeM;
                else break;
            }
            for (int i = von; i <= bis; i++) weg[i] = true;
            aus.Add(new Markierung(von, bis, l.Felder[m], art, Zeigt(l.Felder[m], art)));
        }
        return aus;
    }

    /// <summary>
    /// Bis zu zwei Umwege um eine markierte Stelle, in der Nähe und nur über Felder, die er kennt (P333). Jeder ist leichter, wo es zu schwer war, oder sicherer, wo etwas kommt.
    /// Leer heißt, er weiß keinen, etwa weil die Stelle am Einstieg oder am Gipfel liegt.
    /// </summary>
    public IReadOnlyList<Umweg> Umwege(Linie linie, Markierung stelle, EigeneKarte karte, in Plankopf wer, int tag = 0)
    {
        var aus = new List<Umweg>();
        if (stelle.Von <= 0 || stelle.Bis >= linie.Anzahl - 1) return aus;
        _bild.Lies(karte, wer, tag);
        var glieder = Weg.Glieder(_g, linie.Felder, 1);
        double grenze = Schlimm(stelle.Feld, stelle.Art) - Regeln.UmMindestens;
        var wo = Enumerable.Range(stelle.Von, stelle.Bis - stelle.Von + 1).Select(i => linie.Felder[i]).ToHashSet();
        var art0 = new Bergbild.Suchart();
        foreach (double fenster in Regeln.FensterM)
        {
            int a = stelle.Von, b = stelle.Bis; double l = 0;
            while (a > 0 && l < fenster) l += glieder[--a].LaengeM;
            l = 0;
            while (b < linie.Anzahl - 1 && l < fenster) l += glieder[++b].LaengeM;
            var bisher = linie.Felder.Skip(a).Take(b - a + 1).ToHashSet();
            // Dreimal so lang wie das Stück der Linie dazwischen, mehr macht er nicht (P170)
            _bild.OhneAufschlag();
            double alt = Math.Max(_bild.Kosten(linie.Ab(0).AsSpan(a, b - a + 1), art0), .25);
            var art = new Bergbild.Suchart
            {
                Pendeln = true, HoechstensKosten = alt * Regeln.UmwegMal, Mindestens = _bild.Luftlinie(linie.Felder[b]),
                Darf = f => !wo.Contains(f) && (bisher.Contains(f) || (linie.Platz(f) < 0 && !_bild.Grau[f] && Schlimm(f, stelle.Art) <= grenze)),
            };
            for (int versuch = 0; versuch < Regeln.Umwege * 2 && aus.Count < Regeln.Umwege; versuch++)
            {
                var w = _bild.Suche(new[] { linie.Felder[a] }, new[] { linie.Felder[b] }, art);
                if (w is null) break;
                var neu = w.Where(f => !bisher.Contains(f)).ToArray();
                _bild.Verteuere(neu, _welt.Regeln.AndereLinieAufschlag);
                if (neu.Length == 0 || aus.Any(u => neu.Count(u.Felder.Contains) > Regeln.GleichBis * neu.Length)) continue;
                aus.Add(MachUmweg(linie, stelle, a, b, w));
            }
            _bild.OhneAufschlag();
            if (aus.Count > 0) break;                                                 // in der Nähe genügt
        }
        return aus;
    }

    private Umweg MachUmweg(Linie alt, Markierung stelle, int a, int b, int[] w)
    {
        int von = 0, hinten = 0, m = b - a + 1;                                     // was am Anfang und am Ende gleich bleibt
        while (von < w.Length && von < m && w[von] == alt.Felder[a + von]) von++;
        while (hinten < w.Length - von && hinten < m - von && w[^(hinten + 1)] == alt.Felder[b - hinten]) hinten++;
        var neu = w[von..^hinten];
        int gliedVon = a + von, gliedBis = b - hinten;
        var felder = alt.Felder.Take(gliedVon).Concat(neu).Concat(alt.Felder.Skip(gliedBis + 1)).ToArray();
        var ergaenzt = Enumerable.Range(0, gliedVon).Select(alt.Ergaenzt).Concat(neu.Select(_ => false)).Concat(Enumerable.Range(gliedBis + 1, alt.Anzahl - gliedBis - 1).Select(alt.Ergaenzt)).ToArray();
        var linie = Linie.Neu(_g, Linienbuch.Suchkennung(felder, alt.Von), alt.Art == Linienart.Route ? Linienart.Gesucht : alt.Art, felder, ergaenzt, alt.Von);
        var vorher = alt.Felder.Skip(gliedVon - 1).Take(gliedBis - gliedVon + 3).ToArray(); var nachher = felder.Skip(gliedVon - 1).Take(neu.Length + 2).ToArray();
        double mehr = _bild.Stunden(nachher, _welt.Jahr.Jahr, _steckt) - _bild.Stunden(vorher, _welt.Jahr.Jahr, _steckt);
        double schwer = neu.Max(_bild.Wert), gefahr = neu.Max(f => _bild.Gefahr[f]);
        double drueberNeu = neu.Max(_bild.Drueber), drueberAlt = vorher.Max(_bild.Drueber), gefahrAlt = vorher.Max(f => _bild.Gefahr[f]);
        var s = new List<TextRef>();
        bool schneller = mehr < 0, laenger = mehr >= .5;
        if (stelle.Art == Markierungsart.Schwer)
        {
            s.Add(TextRef.Von(schneller ? "linie.umweg_leichter_schneller" : laenger ? "linie.umweg_leichter_laenger" : "linie.umweg_leichter"));
            if (gefahr > gefahrAlt + Regeln.UmMindestens) s.Add(TextRef.Von("linie.umweg_gefaehrlicher"));
        }
        else
        {
            s.Add(TextRef.Von(schneller ? "linie.umweg_sicherer_schneller" : laenger ? "linie.umweg_sicherer_laenger" : "linie.umweg_sicherer"));
            if (drueberNeu > drueberAlt + Regeln.UmMindestens) s.Add(TextRef.Von("linie.umweg_schwerer"));
        }
        return new Umweg(linie, gliedVon, gliedBis, neu, mehr, schwer, gefahr, s);
    }

    // ---- Erkunden -------------------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Die besten Plätze, um sich das Unbekannte an einer Linie anzusehen (P168, P171): der mit dem meisten zuerst, bei Gleichstand der nächste. Zwei Leute gehen für höchstens drei Tage,
    /// dazwischen schauen sie einen Tag mit dem Fernglas. Zählt nur, was er in dieser Zeit erreicht, auf Wegen, die ihm leicht fallen. Leer heißt, es ist nichts unbekannt oder nirgends zu sehen.
    /// </summary>
    public IReadOnlyList<Aussichtsplatz> WoErkunden(Linie linie, EigeneKarte karte, in Plankopf wer, int start, int tag = 0, int wieviele = 3)
    {
        _bild.Lies(karte, wer, tag);
        var grau = linie.Felder.Where(f => _bild.Grau[f]).Distinct().ToArray();
        if (grau.Length == 0) return Array.Empty<Aussichtsplatz>();
        // Aus jedem Kästchen ein Feld, auf dem man stehen kann, das höchste, denn von dort sieht man am weitesten
        double mx = grau.Average(f => (double)_g.X[f]), my = grau.Average(f => (double)_g.Y[f]), k = Regeln.KastenM;
        var kaesten = new Dictionary<(int, int), int>();
        foreach (int f in _g.FelderInDerNaehe(mx, my, _welt.Regeln.SichtHoechstensM))
        {
            if (_g.Art[f] is not (Gelaende.Wanderweg or Gelaende.Gehgelaende) || _g.Gletscher[f] != 0) continue;
            var ort = ((int)(_g.X[f] / k), (int)(_g.Y[f] / k));
            if (!kaesten.TryGetValue(ort, out int b) || _g.Z[f] > _g.Z[b]) kaesten[ort] = f;
        }
        double Weit(int f) { double x = _g.X[f] - mx, y = _g.Y[f] - my; return x * x + y * y; }
        var plaetze = kaesten.Values.Append(start).Distinct().OrderBy(Weit).ThenBy(f => f).Take(Regeln.Plaetze).ToArray();
        var sieht = new int[plaetze.Length];
        Parallel.For(0, plaetze.Length, i => { var auge = _welt.Sicht.AugenAuf(plaetze[i]); foreach (int f in grau) if (_welt.Sicht.Entfernung(auge, f) >= 0) sieht[i]++; });
        var aus = new List<Aussichtsplatz>();
        double hoechstens = (Regeln.ErkundenTage - 1) * Regeln.StundenAmTag / 2;                                       // einen Tag schauen sie, der Rest ist hin und zurück
        // Mehr als das Vierfache seiner Stunden kostet ein leichter Weg in der Suche nicht, weiter muss sie nie laufen
        var wege = _bild.SucheAlle(start, plaetze, new Bergbild.Suchart { Darf = f => _bild.Drueber(f) <= 0, HoechstensKosten = hoechstens * 4 });
        for (int i = 0; i < plaetze.Length; i++)
        {
            if (sieht[i] == 0 || wege[i] is not { } w) continue;
            double std = _bild.Stunden(w, _welt.Jahr.Jahr);
            if (std <= hoechstens) aus.Add(new Aussichtsplatz(plaetze[i], sieht[i], grau.Length, std, 1 + (int)Math.Ceiling(2 * std / Regeln.StundenAmTag)));
        }
        return aus.OrderByDescending(a => a.Sieht).ThenBy(a => a.Stunden).ThenBy(a => a.Feld).Take(wieviele).ToArray();
    }

    /// <summary>Er steht dort und schaut einen Tag mit dem Fernglas (P221). Gibt, wie viele Felder der Linie danach noch unbekannt sind.</summary>
    public int Erkunde(Linie linie, EigeneKarte karte, in Plankopf wer, int feld, int tag, bool freieSicht)
    {
        _welt.Lernen.Fernglas(karte, wer.Blick, feld, tag, freieSicht);
        return linie.Unbekannte(karte);
    }
}
