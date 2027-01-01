namespace MountainMaster.Kern.Karriere.Zeit;

// Reisen, Kosten, Anmarsch und gute Monate (WM0.3, P73, P74, P132, P244)
public sealed partial class Zeitthema
{
    private readonly Dictionary<(Reisepunkt Von, Reisepunkt Nach, int Monat, Fahrzeug Eigen, int Leute), IReadOnlyList<Reiseangebot>> _angebote = new();
    private readonly Dictionary<string, (string Id, double Km)[]> _nah = new(StringComparer.Ordinal);
    private readonly Dictionary<string, double> _hoehenmeter = new(StringComparer.Ordinal);

    private void VerbindeReisen()
    {
        Auf<FahrtBeginnt>(m => ReiseBeginnt(m.Fahrt)); Auf<Gestorben>(m => _bleibt.Remove(m.Wer)); Auf<Umgezogen>(m => _bleibt.Remove(m.Wer));
        // Hat er inzwischen etwas Neues vor, fährt er erst danach heim
        Faellig("zeit/heim", v => { if (K.Fahrten.Laufende(v.Wer) is null && _bleibt.Remove(v.Wer)) Melde(new WiederDaheim(v.Wer)); });
        // Zurück ist er erst, wenn er wieder zuhause ist, mit den Tagen, die er wirklich weg war (P77, REDWM 71). Bleibt er dort, zählt alles bis zur Heimkehr
        Auf<VomBergZurueck>(m => { if (K.SpielerLebt && m.Fahrt.Leute.Contains(K.Spieler)) _weg = (_weg is { } w && _bleibt.ContainsKey(K.Spieler) ? w.Ab : m.Fahrt.Abreise, m.Fahrt.Ziel, m.Ergebnis.Oben.Contains(K.Spieler)); });
        Auf<FahrtVorbei>(m => { if (m.Fahrt.Leute.Contains(K.Spieler) && !m.Fahrt.Geblieben.Contains(K.Spieler)) IstZurueck(); }); Auf<WiederDaheim>(m => { if (m.Wer == K.Spieler) IstZurueck(); });
        // Eine neue Route kann kürzer sein als alle bisher, dann wird neu nachgesehen
        Auf<RouteEroeffnet>(m => _hoehenmeter.Remove(m.Ziel));
    }

    /// <summary>Wann der Spieler aufgebrochen ist, an welchem Berg er war und ob er oben stand, bis er wieder zuhause ist.</summary>
    private (DateOnly Ab, string Ziel, bool Oben)? _weg;
    private void IstZurueck()
    {
        if (_weg is not { } w) return; _weg = null; K.Rueckblick.Trage(Rueckblickteil.Reisen, TextRef.Von(w.Oben ? "karriere_rueckblick.reise_oben" : "karriere_rueckblick.reise", ("ziel", K.Regeln.Berge[w.Ziel].Name), ("tage", K.Heute.DayNumber - w.Ab.DayNumber)));
    }

    /// <summary>Wer nach einer Tour dort geblieben ist, und bei welchem Berg (P226).</summary>
    private readonly SortedDictionary<int, string> _bleibt = new();
    public string WohntBei(int wer) => _bleibt.GetValueOrDefault(wer, "");
    public void BleibeBei(int wer, string ziel) { _ = K.Regeln.Berge[ziel]; _bleibt[wer] = ziel; }
    public (int Tage, int Kosten) Heimweg(int wer)
    {
        if (!_bleibt.TryGetValue(wer, out var ziel)) return (0, 0); var l = Angebote(Z.Anmarsch(ziel, K.Heute.Year, false, K.Kern.Marschregeln).Start, Wohnort(wer), K.Heute); int konto = K.Geld.Konto(wer);
        // Wer kein Geld mehr hat, trampt heim. Geht das nicht, kostet es ihn trotzdem etwas
        var womit = l.Where(a => a.Art != Reiseart.Trampen && a.Preis <= konto).MinBy(a => a.Preis) ?? l.FirstOrDefault(a => a.Art == Reiseart.Trampen) ?? l.MinBy(a => a.Preis)!; return (Math.Max(1, (int)Math.Ceiling(womit.Tage - .5)), womit.Preis);
    }
    public void FahrHeim(int wer) { if (_bleibt.ContainsKey(wer)) Merke(K.Heute.AddDays(Heimweg(wer).Tage), "zeit/heim", wer); }

    private Reisepunkt Zuhause(int wer) => _bleibt.TryGetValue(wer, out var ziel) ? Z.Anmarsch(ziel, K.Heute.Year, false, K.Kern.Marschregeln).Start : Wohnort(wer);
    private Reisepunkt Wohnort(int wer)
    {
        var k = K.Bestand[wer].Kletterer; if (Z.Reisen.Heimat(k.Heimat) is { } p) return p;
        // Ein Ort, den die Liste nicht kennt: die Gegend des ersten Bergs in seinem Land. ANNAHME
        string land = K.Regeln.LandDeutsch(k.Land); var b = K.Regeln.Berge.In(land); return b.Count > 0 ? new Reisepunkt(k.Heimat, land, b[0].Breite, b[0].Laenge) : new Reisepunkt(k.Heimat, land, 47, 11);
    }

    private IReadOnlyList<Reiseangebot> Angebote(Reisepunkt a, Reisepunkt b, DateOnly tag, Fahrzeug eigen = Fahrzeug.Keins, int leute = 1)
    {
        // Preise ändern sich nur am 1. Januar und wenn der Suezkanal zu- oder aufgeht, gemerkt wird je Monat. Zwei Orte können gleich heißen, deshalb zählt der ganze Ort, nicht nur sein Name
        var k = (a, b, Reiseregeln.Monat(tag), eigen, leute); if (_angebote.TryGetValue(k, out var l)) return l;
        if (_angebote.Count > 4000) _angebote.Clear(); return _angebote[k] = Z.Reisen.Angebote(a, b, tag, eigen, leute);
    }

    public override IReadOnlyList<Reiseangebot> Reisearten(int wer, string ziel, DateOnly tag, Fahrzeug fahrzeug = Fahrzeug.Keins, int leute = 1)
    {
        var (a, b) = (Zuhause(wer), Z.Anmarsch(ziel, tag.Year, false, K.Kern.Marschregeln).Start); return Angebote(a, b, tag, fahrzeug == Fahrzeug.Keins ? Eigenes(wer) : fahrzeug, leute);
    }
    /// <summary>Sein eigenes Auto oder Motorrad (Anfrage 37).</summary>
    private Fahrzeug Eigenes(int wer) => K.Bestand.Lebt(wer) ? K.Geld.Haushalt(wer).Fahrzeug : Fahrzeug.Keins;

    public int Fahrpreis(string von, string nach, DateOnly tag)
    {
        if (von == nach || Z.Reisen.Heimat(von) is not { } a || Z.Reisen.Heimat(nach) is not { } b) return 0;
        var l = Angebote(a, b, tag); var womit = l.FirstOrDefault(x => x.Art == Reiseart.Bahn) ?? l.FirstOrDefault(x => x.Art == Reiseart.Flugzeug) ?? l.FirstOrDefault(x => x.Art != Reiseart.Trampen); return womit?.Preis ?? 0;
    }
    public override IReadOnlyList<Reiseangebot> Weiterreise(string von, string nach, DateOnly tag) => Angebote(Z.Anmarsch(von, tag.Year, false, K.Kern.Marschregeln).Start, Z.Anmarsch(nach, tag.Year, false, K.Kern.Marschregeln).Start, tag);
    public override Frachtauskunft Fracht(int wer, string ziel, DateOnly tag, bool perSchiff) => Z.Reisen.Fracht(tag, perSchiff, Z.Reisen.DurchSuez(Zuhause(wer), Z.Anmarsch(ziel, tag.Year, false, K.Kern.Marschregeln).Start));
    public override double Freigepaeck(Reiseart art, double kannTragen, Fahrzeug fahrzeug = Fahrzeug.Keins, int leute = 1) => Z.Reisen.Freigepaeck(art, kannTragen, fahrzeug, leute);
    public override Anmarschauskunft Anmarsch(string ziel, int jahr, bool fliegen = false) => Z.Anmarsch(ziel, jahr, fliegen, K.Kern.Marschregeln).Weg;

    /// <summary>
    /// Womit er fährt: was ihn am wenigsten kostet, wenn ein Reisetag wie ein Tageslohn zählt. Reicht sein Geld für nichts hin und zurück, trampt er, und wo das nicht geht, legen die anderen das Billigste für ihn aus. Dazu der Flug zum Berg, wenn er sich genauso lohnt.
    /// </summary>
    private (Reiseangebot Womit, Anmarschauskunft Weg, int Tage, int Kosten) Plan(int wer, string ziel, DateOnly tag)
    {
        var (weg, start) = Z.Anmarsch(ziel, tag.Year, false, K.Kern.Marschregeln); double laenger = K.Expeditionen.AnmarschMal(ziel, tag); if (laenger > 1) weg = weg with { Gehtage = weg.Gehtage * laenger }; var l = Angebote(Zuhause(wer), start, tag, Eigenes(wer));
        // Ist der Leiter unterwegs gestorben, fragen die anderen trotzdem noch nach seinem Weg. Sein Geld gibt es dann nicht mehr
        bool lebt = K.Bestand.Lebt(wer); double tageswert = Math.Max(Z.Reisen.TagMindestensWert, lebt ? K.Geld.Lohn(wer) / 30.0 : 0); int konto = lebt ? K.Geld.Konto(wer) : int.MaxValue;
        var flug = Z.Anmarsch(ziel, tag.Year, true, K.Kern.Marschregeln).Weg; if (laenger > 1) flug = flug with { Gehtage = flug.Gehtage * laenger }; var b = Z.Reisen.Bergflug; int fliegt = 0;
        if (flug.Flug > 0 && flug.Gehtage < weg.Gehtage && (!flug.Hubschrauber || flug.Hoehe < 3000) || weg.Start.Length > 0 && weg.Flug > 0)
        {
            int je = 2 * (int)Math.Ceiling((double)flug.Flug / b.Plaetze); if (weg.Flug > 0 || je < 2 * (weg.Gehtage + weg.Ruhetage - flug.Gehtage - flug.Ruhetage) * tageswert && je <= konto) (weg, fliegt) = (flug, je);
        }
        bool suedpol = Z.Reisen.Landmasse(start) == "Antarktis"; if (suedpol) fliegt += (int)Math.Ceiling((double)b.Antarktis(tag.Year) / b.Plaetze);
        if (l.Count == 0) throw new InvalidOperationException("Dorthin führt kein Weg: " + ziel); var womit = l[0]; double wenig = double.PositiveInfinity;
        // Getrampt wird nur, wenn das Geld für nichts anderes reicht (P226)
        foreach (var a in l) { if (a.Art == Reiseart.Trampen || 2 * a.Preis + fliegt > konto) continue; double m = 2 * (a.Preis + a.Tage * tageswert); if (m < wenig) (womit, wenig) = (a, m); }
        // Ein halber Tag geht am Tag der Ankunft mit, dann ist man noch am selben Tag am Berg
        int tage = (int)Math.Ceiling(womit.Tage - .5) + (suedpol ? b.AntarktisTage : 0); return (womit, weg, tage, 2 * womit.Preis + fliegt);
    }

    public override Reiseweg Reise(int wer, string ziel, DateOnly tag) { var (_, weg, tage, kosten) = Plan(wer, ziel, tag); return new Reiseweg(tage, tage, kosten, weg.Gehtage); }

    /// <summary>Jeder zahlt seine eigene Fahrt, wenn es losgeht, hin und zurück. Reicht das Geld nicht, legen es die anderen aus und niemand bucht etwas. ANNAHME, denn wer es sich nicht leisten kann, plant so etwas gar nicht erst.</summary>
    private void ReiseBeginnt(Fahrt f)
    {
        var da = f.Leute.Where(K.Bestand.Lebt).ToArray(); var preis = da.ToDictionary(w => w, w => (Womit: Plan(w, f.Ziel, f.Abreise).Womit, M: Reise(w, f.Ziel, f.Abreise).Kosten)); if (f.OhneHeimreise && preis.TryGetValue(f.Leiter, out var nurHin)) preis[f.Leiter] = (nurHin.Womit, nurHin.M - nurHin.Womit.Preis); var sitzt = new HashSet<int>();      // zurück zahlt er erst, wenn er fährt (P226)
        // Wer ein Auto hat, nimmt mit, wer in der Nähe wohnt, und alle im Auto teilen sich das Benzin (P73). ANNAHME: Das machen sie, wenn es für jeden darin billiger ist als seine eigene Fahrt und sie rechtzeitig ankommen
        foreach (int fahrer in da)
        {
            var eigen = Eigenes(fahrer); if (eigen is Fahrzeug.Keins or Fahrzeug.Motorrad || sitzt.Contains(fahrer) || preis[fahrer].Womit.Art == Reiseart.Trampen) continue;
            if (Reisearten(fahrer, f.Ziel, f.Abreise).FirstOrDefault(x => x.Art == Reiseart.Auto) is not { } auto || (int)Math.Ceiling(auto.Tage - .5) > f.BergAb.DayNumber - f.Abreise.DayNumber) continue;
            var mit = da.Where(w => w != fahrer && !sitzt.Contains(w) && preis[w].Womit.Art != Reiseart.Trampen && WohnenNah(w, fahrer)).Take(Z.Reisen.Fahrzeuge[eigen].Plaetze - 1).Prepend(fahrer).ToArray();
            int teil = (int)Math.Round(2.0 * auto.Preis / mit.Length); if (mit.Length < 2 || mit.Any(w => 2 * preis[w].Womit.Preis < teil)) continue;
            foreach (int w in mit) { sitzt.Add(w); preis[w] = (preis[w].Womit, preis[w].M - 2 * preis[w].Womit.Preis + teil); }
        }
        foreach (int w in da) if (preis[w].M > 0 && !K.Geld.ReiseFrei(f.Nr, w)) K.Geld.Zahle(w, preis[w].M, Zahlgrund.Reise);
        if (Fest("verspaetung", f.Nr, f.Abreise) < Z.Reisen.VerspaetungChance && f.BergAb > f.Abreise) Melde(new Verspaetung(f));
    }

    // ---- In der Nähe des Wohnorts ------------------------------------------------------------------------------------------------

    private double Fahrweg(Reisepunkt a, Reisepunkt b) => Z.Reisen.Landmasse(a) == Z.Reisen.Landmasse(b) ? Z.Reisen.Fahrweg(Reiseregeln.Luftlinie(a, b)) : double.PositiveInfinity;
    private (string Id, double Km)[] ImUmkreis(int wer)
    {
        var p = Zuhause(wer); if (_nah.TryGetValue(p.Name, out var l)) return l; string land = Z.Reisen.Landmasse(p); double weit = Z.Reisen.HausbergeKm; var aus = new List<(string, double)>();
        // 250 km sind höchstens gut zwei Breitengrade, der Rest fällt sofort weg
        foreach (var b in K.Regeln.Berge.Alle) if (Math.Abs(b.Breite - p.Breite) < 2.5 && Z.Reisen.Fahrweg(Reiseregeln.Luftlinie(p.Breite, p.Laenge, b.Breite, b.Laenge)) is var km && km <= weit && Z.Reisen.Landmasse(b.Breite, b.Laenge) == land) aus.Add((b.Id, km));
        return _nah[p.Name] = aus.OrderBy(x => x.Item2).ThenBy(x => x.Item1, StringComparer.Ordinal).ToArray();
    }
    public string Wetterlage(string ziel) => Z.Lage(ziel);
    public override bool IstHausberg(int wer, string ziel) { var b = K.Regeln.Berge[ziel]; return Fahrweg(Zuhause(wer), new Reisepunkt(b.Name, "", b.Breite, b.Laenge)) <= Z.Reisen.HausbergeKm; }
    public override IReadOnlyList<string> Hausberge(int wer) => ImUmkreis(wer).Select(x => x.Id).ToArray();
    public override bool WohnenNah(int a, int b) => Fahrweg(Zuhause(a), Zuhause(b)) <= Z.Reisen.HausbergeKm;

    // ---- Wann und wie lange ------------------------------------------------------------------------------------------------------

    public override IReadOnlyList<int> GuteMonate(string ziel) => Z.Monate(ziel).Gut;
    public override IReadOnlyList<int> Monatswerte(string ziel) => Z.Monate(ziel).Werte;

    /// <summary>Hin und zurück zu Fuß wie bei den fernen Touren, Ruhetage, die Tour selbst und genug Reserve für das Wetter (Anfrage 11).</summary>
    public override int Bergtage(string ziel, Fahrtart art)
    {
        if (art == Fahrtart.Klettergarten) return 1; var weg = Z.Anmarsch(ziel, K.Heute.Year, false, K.Kern.Marschregeln).Weg; bool gross = art == Fahrtart.Expedition && K.Regeln.Berge[ziel].Hoehe >= FernR.ExpeditionAb;
        return (int)Math.Ceiling(weg.Gehtage) + (int)Math.Ceiling(weg.Gehtage * FernR.RueckmarschMal) + weg.Ruhetage + Z.TageAmBerg(ziel, gross, gross ? 0 : Hoehenmeter(ziel));
    }
    /// <summary>Die mittlere bekannte Route an diesem Berg.</summary>
    private double Hoehenmeter(string ziel)
    {
        if (_hoehenmeter.TryGetValue(ziel, out double h)) return h; if (!K.Fern.HatBlatt(ziel)) return _hoehenmeter[ziel] = 0;
        var l = K.Fern.Routen(ziel).Where(r => r.Bekannt && r.Hoehenmeter > 0).Select(r => r.Hoehenmeter).Order().ToArray(); return _hoehenmeter[ziel] = l.Length == 0 ? 0 : l[l.Length / 2];
    }
    private Fern.Fernregeln? _fernregeln;
    private Fern.Fernregeln FernR => _fernregeln ??= new Fern.Fernregeln(K.Regeln.Daten["fern"]);
}
