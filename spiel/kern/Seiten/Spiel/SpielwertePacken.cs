using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Karriere.Zeit;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Linien;
using Teil = MountainMaster.Kern.Bewegung.Teil;

namespace MountainMaster.Kern.Seiten.Spiel;

// Die Packliste (P140, P325). Was mitmuss, rechnet der Planer, der Spieler schiebt es zwischen den Rucksäcken hin und her
public sealed partial class Spielwerte
{
    private const string Essen = "essen", Flaschen = "flaschen", Funkgeraet = "funk";
    private string Packschluessel => string.Join('|', _z.Gebiet, _z.Berg, Gewaehlte is { Eigene: true } l ? string.Join(',', l.Felder) : Gewaehlte.Route, _z.Jahr, _z.Monat, _z.Stil, _z.Frei, _z.Hochtraeger, string.Join(',', _z.Teams[0].Leute)) + (AufZeit ? "|zeit" : "");
    /// <summary>Fixseile legt nur eine Expedition mit Lagern. Ohne Lager kommen sie nicht in den Rucksack, auch wenn der Stil sie sonst vorsieht (FIX-14 E, alter Fund 58).</summary>
    private Stil Packstil => (Stil)(5 - (int)_z.Stil) is var s && s > Stil.Alpinstil && (!MitLagern || _z.ErstAnsehen) ? Stil.Alpinstil : s;
    /// <summary>Die Linie, die man vorhat.</summary>
    private Planlinie Gewaehlte => _t.Packt && _t.NeueLinie is { } neu ? neu : _z.Linien.Gewaehlt ?? new Planlinie { Route = _z.Route, Gegend = _z.Gebiet, Ziel = _z.Berg };
    /// <summary>Die Linie, die man vorhat. Wer frei klettern will, geht an Pendeln außen herum, wenn es geht.</summary>
    private Planlinie Planlinie => Gewaehlte is var l && (!_t.Laeuft || _t.Packt) && _z.Frei && !l.Eigene && FreieLinie(l.Route) is { } frei ? frei : l;

    public void NeuPacken() { if (AufTour) return; Sicher(); _z.Packliste = null; _z.Tragtiere = null; _z.Gepackt.Remove(Packschluessel); Packe(); }
    private Packstand Packstand() => new() { Liste = _z.Packliste, Fuer = _z.GepacktFuer, Naechte = _z.Naechte, Tragtiere = _z.Tragtiere };
    private void Hole(Packstand p) => (_z.Packliste, _z.GepacktFuer, _z.Naechte, _z.Tragtiere) = (p.Liste, p.Fuer, p.Naechte, p.Tragtiere);
    private const int Packstaende = 12;
    /// <summary>Hat sich an Route, Zeit oder Team etwas geändert, wird neu gepackt. Sonst bleibt, was der Spieler verschoben hat.</summary>
    private void Packe()
    {
        if (_z.Packliste is not null && _z.GepacktFuer == Packschluessel || !Betritt()) return; if (_z.Packliste is not null && !_t.Laeuft) { _z.Gepackt.Remove(_z.GepacktFuer); while (_z.Gepackt.Count >= Packstaende) _z.Gepackt.Remove(_z.Gepackt.Keys.First()); _z.Gepackt[_z.GepacktFuer] = Packstand(); } if (!_t.Laeuft && _z.Gepackt.Remove(Packschluessel, out var schon)) { Hole(schon); return; } var leute = _z.Teams[0].Leute.Select(K).ToArray(); int n = leute.Length; var (p, hoch) = Bedarf(); var liste = _kern.Lagerplaner.Packliste; double ration = _kern.Lagerregeln.RationKg;
        var packs = leute.Select(_ => new List<Packstueck>()).ToList(); var bleibt = new List<Packstueck>(); var gemeinsam = new List<Packstueck>();
        _z.Gepackte = _z.Teams[0].Leute.ToList(); if (InKarriere) PackeEigenes(p, packs, gemeinsam, bleibt); else foreach (var z in p.Zeilen.Where(z => !z.FuerHochtraeger))
        {
            double je = z.Kg / z.Menge; bool eigen = z.Modell is not null && liste.Markt.Teil(z.Teil).FuerJeden && z.Menge == n && z.Teil != Teil.Seil;
            if (z.Modell is null) { var x = new Packstueck { Teil = z.Teil, Menge = z.Menge, Kg = z.Kg }; if (MitLagern && z.Teil != Kern.Packliste.Abseilhaken) bleibt.Add(x); else gemeinsam.Add(x); continue; }              // Fixseil und Haken zum Abseilen. Die Haken braucht man für den Rückweg, sie bleiben nie unten (Punkt 32)
            for (int i = 0; i < z.Menge; i++) { var x = new Packstueck { Teil = z.Teil, Modell = z.Modell.Id, Kg = je }; if (eigen) packs[i].Add(x); else gemeinsam.Add(x); }
        }
        // Essen wie bei allen anderen Teams (FIX-13, Fund 112): für alle Nächte und einen Tag mehr, auf langen Touren mit Reserve. Mit Lagern essen sie, was dort liegt
        int tage = MitLagern ? 0 : Esstage(leute, p); if (!MitLagern) foreach (var x in packs) x.Add(new Packstueck { Teil = Essen, Menge = tage, Kg = tage * ration });
        var kann = Kann(leute, hoch); foreach (var x in gemeinsam.OrderByDescending(x => x.Kg)) packs[Enumerable.Range(0, n).MinBy(i => (packs[i].Sum(y => y.Kg) + x.Kg) / kann[i])].Add(x);
        if (Lehre?.Hat("wand") == true && Kindernaechte > 0 && packs.All(p => p.All(x => x.Teil != Teil.Nachzug)) && _kern.Lagerplaner.Packliste.Markt.Teil(Teil.Nachzug).Modelle.LastOrDefault(m => m.GibtEs(_z.Jahr)) is { } zug) packs[^1].Add(new Packstueck { Teil = Teil.Nachzug, Modell = zug.Id, Kg = zug.Kg });      // in Kalifornien ziehen sie die Säcke nach
        packs.Add(bleibt); _z.Packliste = packs; _z.GepacktFuer = Packschluessel; _z.Naechte = MitLagern ? p.Naechte : Naechte(Planlinie);
        // Rechnet die Gruppe mit ihrem Gepäck mehr Nächte als gedacht, packt sie auch dafür Essen ein (F112). Tag für Tag, weil das Essen selbst wiegt und die Nächte verschiebt
        for (int runde = 0; runde < 10 && !MitLagern && _z.Naechte < Entscheiden.Bergtour.NaechteZaehltBis && _z.Naechte + 1 > tage; runde++)
        {
            tage++; foreach (var x in packs.SkipLast(1)) { int i = x.FindIndex(y => y.Teil == Essen); x[i] = new Packstueck { Teil = Essen, Menge = tage, Kg = tage * ration }; }
            _z.Naechte = Naechte(Planlinie);
        }
    }
    private int Esstage(Kletterer[] leute, Packergebnis p) { if (AufZeit && _leicht) return p.Naechte + 1; if (_esstageFuer == Packschluessel) return _esstage; var (auf, ab) = _kern.Wege(_kern.Ansicht.LinieAus(Planlinie)); _esstage = _kern.EssenFuerSpieler(leute, p, auf, ab, Anfang, _z.Frei, Naechte(Planlinie, false)); _esstageFuer = Packschluessel; return _esstage; }
    /// <summary>So viele Nächte zählt die Rechnung höchstens. Dann reicht ihnen die Kraft auf diesem Weg gar nicht.</summary>
    private bool KraftReichtKaum => _z.Naechte >= Entscheiden.Bergtour.NaechteZaehltBis;
    private string Naechtewort(int n) => n == 0 ? T("seite.route_naechte_keine") : n >= Entscheiden.Bergtour.NaechteZaehltBis ? T("seite.route_naechte_viele", ("zahl", Fmt.Zahl(n))) : Fmt.Zahl(n);
    private int _esstage; private string? _esstageFuer;
    private readonly Dictionary<string, int> _naechte = new(StringComparer.Ordinal);
    private int Naechte(Planlinie l, bool mitGepaeck = true)
    {
        // Ist für diesen Weg schon gepackt, wird mit genau diesen Leuten und Rucksäcken gerechnet, wie beim Losgehen. Sonst mit einer üblichen Ausrüstung (F75)
        var gepackt = mitGepaeck && !_t.Laeuft && _z.Packliste is not null && _z.GepacktFuer == Packschluessel && Weg(l) == Weg(Planlinie) ? Gepackt() : null;
        string s = Packschluessel + "|" + Anfang.DayNumber + "|" + _t.Laeuft + "|" + Weg(l) + "|" + (gepackt is null ? "" : string.Join(',', gepackt.Select(r => r.Kg.ToString("R", System.Globalization.CultureInfo.InvariantCulture)))); if (_naechte.TryGetValue(s, out int n)) return n; if (_naechte.Count > 60) _naechte.Clear();
        if (gepackt is not null) return _naechte[s] = Math.Max(Kindernaechte, _kern.NaechteDerAufstellung("naechte|" + s, () => Aufstellung(Anfang, true), _z.Teams[0].Leute));
        var (auf, ab) = _kern.Wege(_kern.Ansicht.LinieAus(l)); return _naechte[s] = Math.Max(Kindernaechte, _kern.NaechteFuerSpieler(_z.Teams[0].Leute.Select(K).ToArray(), auf, ab, Anfang, _z.Frei));
        static string Weg(Planlinie x) => x.Eigene ? string.Join(',', x.Felder) : x.Route ?? "";
    }
    public int? Naechteplan(string route) => MitLagern || !Betritt() || _z.Teams[0].Leute.Count == 0 ? null : Naechte(_z.Frei && FreieLinie(route) is { } frei ? frei : new Planlinie { Route = route, Gegend = _z.Gebiet, Ziel = _z.Berg });
    /// <summary>Was die eigene Figur für diese Linie, dieses Team und diese Zeit für nötig hält, und wie hoch es hinaufgeht.</summary>
    private (Packergebnis Liste, double Hoch) Bedarf()
    {
        if (_bedarfFuer == Packschluessel && _bedarf is { } da) return da; var leute = _z.Teams[0].Leute.Select(K).ToArray(); var (auf, ab) = _kern.Wege(_kern.Ansicht.LinieAus(Planlinie)); var rechnung = _kern.Unterwegs.Rechnung; double hoch = auf.Stellen.Max(s => (double)_kern.Gelaende!.Z[s.FeldBis]);
        Packergebnis Liste(bool leitern) => _kern.Lagerplaner.Packliste.Baue(Kern.Packliste.Felder(auf, rechnung, Anfang), Kern.Packliste.Felder(ab, rechnung, Anfang), leute.Select(k => (_kern.MitAlter(k, Faehigkeit.Fels, Anfang), _kern.MitAlter(k, Faehigkeit.Eis, Anfang))).ToArray(), _z.Jahr, Packstil, _z.Frei, lagerAusMaterial: MitLagern, hochtraeger: MitLagern ? _z.Hochtraeger : 0, naechteMindestens: Kindernaechte, leitern: leitern);
        var p = Liste(false); _leicht = false; if (AufZeit && Leicht(p, auf, ab) is { } leicht) (p, _leicht) = (leicht, true); else if (!_z.Frei && _kern.LeiternNoetig(p, auf)) p = Liste(true);
        // Wird es in den Nächten auf der Route mit Schlafsack und Biwaksack zu kalt, gehört ein Zelt dazu (EICHEN-O Punkt 4)
        if (!MitLagern && !_leicht && _kern.ZeltNoetig(leute, auf, ab, Anfang, _z.Frei)) p = p with { Zeilen = p.Zeilen.Append(_kern.Lagerplaner.Packliste.Schlafzelt(leute.Length, _z.Jahr)).ToArray() };
        _bedarfFuer = Packschluessel; return (_bedarf = (p, hoch)).Value;
    }
    private (Packergebnis Liste, double Hoch)? _bedarf; private string? _bedarfFuer;
    private double[] Kann(IReadOnlyList<Kletterer> leute, double hoehe) => leute.Select(k => _kern.Unterwegs.Regeln.KannTragen(_kern.Koerperregeln.MitAlter(k, Faehigkeit.Kraft, Anfang), hoehe, Bewegungsregeln.Lastgelaende.Steil)).ToArray();

    private string Teilname(Packstueck x)
    {
        if (x.Teil == Essen) return T(x.Menge == 1 ? "seite.spiel_teil_essen_eins" : "seite.spiel_teil_essen", ("zahl", Fmt.Zahl(x.Menge, 1))); if (x.Teil == Flaschen) return T(x.Menge == 1 ? "seite.pack_flaschen_eins" : "seite.pack_flaschen", ("zahl", Fmt.Zahl(x.Menge))); if (x.Teil == Funkgeraet) return T("seite.plan_funk"); if (x.Teil == Kern.Packliste.Zelt) return T(x.Menge == 1 ? "seite.spiel_teil_zelt_eins" : "seite.spiel_teil_zelt", ("zahl", Fmt.Zahl(x.Menge))); if (x.Modell.Length == 0) return T(x.Teil == Kern.Packliste.Fixseil ? "seite.spiel_teil_fixseil" : "seite.spiel_teil_abseilhaken", ("zahl", Fmt.Zahl(x.Menge)));
        var t = _kern.Lagerplaner.Packliste.Markt.Teil(x.Teil); return T(t.Modelle.FirstOrDefault(m => m.Id == x.Modell)?.TextSchluessel ?? t.TextSchluessel);
    }

    public JsonObject Packliste()
    {
        Sicher(); if (!AufTour) Packe(); var leute = AufTour ? Seilschaft.Select(m => m.Nummer).ToList() : _z.Teams[0].Leute; var packs = AufTour ? Rucksaecke() : _z.Packliste ?? leute.Select(_ => new List<Packstueck>()).Append(new()).ToList();
        bool karte = AufTour || Betritt(); double hoch = karte && _kern.Gelaende is { } g && _kern.Ansicht.LinieAus(Planlinie) is var l ? l.Felder.Max(f => (double)g.Z[f]) : Berg.Hoehe; var kann = karte ? Kann(leute.Select(K).ToArray(), hoch) : leute.Select(_ => double.MaxValue).ToArray(); bool gezogen = packs.Any(p => p.Any(x => x.Teil == Teil.Nachzug));
        var aus = new JsonObject
        {
            ["auf_tour"] = AufTour, ["berg"] = InKarriere ? Bergname(Berg) : "",
            ["spalten"] = Liste(packs.Select((teile, i) =>
            {
                double kg = teile.Sum(x => x.Kg); bool person = i < leute.Count; var o = new JsonObject { ["name"] = person ? K(leute[i]).Name : (Startort is var start && start == T("seite.spiel_ausgangspunkt") ? T("seite.spiel_bleibt_start") : T("seite.spiel_bleibt", ("ort", start))), ["gewicht"] = Fmt.Gewicht(kg), ["zu_viel"] = person && !gezogen && kg > kann[i], ["teile"] = Liste(teile.Select(x => new JsonObject { ["name"] = x.Teil == Flaschen && AufTour && person ? Teilname(x) + " (" + Fuellwoerter(Seilschaft[i].Koerper.Sauerstoff) + ")" : Teilname(x), ["gewicht"] = Fmt.Gewicht(x.Kg), ["wofuer"] = Wofuer(x.Teil) })) };
                if (person) o["gesicht"] = Gesicht(leute[i]); return o;
            })),
        };
        bool leicht = AufZeit && !AufTour && karte && Bedarf() is { Liste: not null } && _leicht; aus["gepackt"] = AufTour || !karte ? "" : T(leute.Count == 1 ? leicht ? "seite.pack_leicht_allein" : "seite.pack_gepackt_allein" : leicht ? "seite.pack_leicht" : "seite.pack_gepackt", ("name", K(leute[0]).Vorname), ("route", _z.BergOffen ? Gebietsname(Gebiet) : Routenartikel.Mit(Linienname(Planlinie), Englisch))); aus["fehlt"] = AufTour || !karte ? new JsonArray() : Fehlendes(); aus["lager"] = AufTour || !karte ? new JsonArray() : Lagerbedarf(); if (!AufTour && karte && MitLagern && _plan is { } plan && Jahreszeitsatz(plan, Anfang) is { Length: > 0 } zeit) aus["gepackt"] = aus["gepackt"] + " " + zeit; if (!AufTour && karte && !MitLagern && KraftReichtKaum) aus["gepackt"] = aus["gepackt"] + " " + T("seite.pack_kraft_reicht_nicht", ("tage", Tage(Esstage(leute.Select(K).ToArray(), Bedarf().Liste)))); if (!AufTour && karte && !MitLagern && ZuKalt()) aus["gepackt"] = aus["gepackt"] + " " + Kaltsatz;
        aus["zeilen"] = AufTour || hoch <= _kern.Basislagerregeln.FlascheAb || !karte ? new JsonArray() : MitLagern || !_z.Flaschen ? Liste(Flaschenzeilen()) : Liste(Flaschenzeilen().Append(Zeile("flaschenplan", "seite.packliste_flaschenplan", Flaschenwort(_z.Flaschenplan), Flaschenplaene.Select(Flaschenwort), Array.IndexOf(Flaschenplaene, _z.Flaschenplan))));
        aus["tragtiere"] = Kolonnenseite() is { } tiere ? new JsonArray(tiere) : new JsonArray(); aus["grund"] = AufTour ? "" : !Freigabe(Seitennamen.Packliste, "los") || Kinderplanung && Lehre!.Jetzt is { Id: "packen" } ? T("seite.pack_erst_verschieben") : Eigen && ZuLang ? T(Ferien ? "seite.pack_zu_lang_ferien" : "seite.pack_zu_lang") : ""; return aus;
    }

    /// <summary>Haben sie ein Zelt dabei, in das alle passen? Eines ist für zwei.</summary>
    private bool ZeltGepackt => _z.Packliste is { } p && p.SkipLast(1).Sum(s => s.Where(x => x.Teil == Kern.Packliste.Zelt).Sum(x => x.Menge)) * 2 >= _z.Teams[0].Leute.Count;
    private string Kaltsatz => T(_z.Teams[0].Leute.Count == 1 ? "seite.pack_zu_kalt_allein" : "seite.pack_zu_kalt");
    /// <summary>Reicht das, was jetzt in den Rucksäcken ist, für die Nächte auf der Route? Gerechnet wie bei allen anderen (EICHEN-O Punkt 4).</summary>
    private bool ZuKalt()
    {
        if (_z.Naechte <= 0 || _z.Packliste is not { } packs) return false; string s = Packschluessel + "|" + ZeltGepackt + "|" + string.Join(';', packs.Select(p => string.Join(',', p.Where(x => x.Teil is Kern.Packliste.Schlafsack or Kern.Packliste.Biwaksack or Kern.Packliste.Schlafplatz or Teil.Seil).Select(x => x.Teil + x.Modell)))); if (_kaltFuer == s) return _zuKalt;
        var (auf, ab) = _kern.Wege(_kern.Ansicht.LinieAus(Planlinie)); _zuKalt = _kern.SchlafzeugFehlt(Gepackt(), auf, ab, Anfang, _z.Frei, ZeltGepackt); _kaltFuer = s; return _zuKalt;
    }
    private string? _kaltFuer; private bool _zuKalt;

    private static readonly Entscheiden.Flaschenplan[] Flaschenplaene = { Entscheiden.Flaschenplan.AmGipfeltag, Entscheiden.Flaschenplan.AbHoehe, Entscheiden.Flaschenplan.NurImNotfall };
    private string Flaschenwort(Entscheiden.Flaschenplan p) => p switch { Entscheiden.Flaschenplan.AmGipfeltag => T("seite.packliste_flasche_gipfeltag"), Entscheiden.Flaschenplan.AbHoehe => T("seite.packliste_flasche_ab", ("hoehe", Fmt.Meter(_kern.Basislagerregeln.FlascheAb))), _ => T("seite.packliste_flasche_notfall") };
    public void PackenAendern(string zeile, int richtung) { if (!AufTour && zeile.StartsWith(Flaschenzeile, StringComparison.Ordinal) && int.TryParse(zeile[Flaschenzeile.Length..], out int wer)) { FlascheAendern(wer); return; } if (!AufTour && zeile == "flaschenplan") _z.Flaschenplan = Naechstes(Flaschenplaene, _z.Flaschenplan, richtung); }

    // ---- Tragtiere auf dem Anmarsch (P349) -----------------------------------------------------------------------------------------------

    /// <summary>Der Weg ins Basislager und wer dort hinträgt. null, wenn sie kein Basislager haben, es dort keine Tiere gibt oder sie schon oben sind.</summary>
    private (Kern.Karriere.Anmarschauskunft Weg, Kolonne Kolonne)? AufDemAnmarsch()
    {
        if (_t.Laeuft || !MitLagern || InKarriere || _kern.Karrierewelt is null || _kern.Karriereregeln is not { } r || !r.Berge.Alle.Any(b => b.Id == _z.Berg)) return null; var m = _kern.Marschregeln; var weg = Zielregeln.Von(r).Anmarsch(_z.Berg, _z.Jahr, false, m).Weg;
        return weg.Tier == Tragtier.Keins || weg.Gehtage <= 0 ? null : (weg, m.Kolonne(m.KgJeKopf * _z.Teams[0].Leute.Count, weg.Tier, _z.Tragtiere));
    }
    private JsonObject? Kolonnenseite()
    {
        if (AufDemAnmarsch() is not var (weg, k)) return null; var m = _kern.Marschregeln; var art = m.Auf(weg.Tier, weg.Hoehe); string Name(Tragtier a, int n) => T("seite.tier_" + Marschregeln.Kennung(a) + (n == 1 ? "_eins" : ""), ("zahl", Fmt.Zahl(n)));
        var o = new JsonObject { ["art"] = Marschregeln.Kennung(art), ["name"] = Name(art, k.Tiere), ["traeger"] = T(k.Traeger == 1 ? "seite.tier_traeger_eins" : "seite.tier_traeger", ("zahl", Fmt.Zahl(k.Traeger))), ["mehr"] = m.Kolonne(m.KgJeKopf * _z.Teams[0].Leute.Count, weg.Tier, k.Tiere + 1).Tiere > k.Tiere, ["weniger"] = k.Tiere > 0 };
        if (_kern.Karrierewelt is not null) o["kosten"] = T("seite.tier_kosten", ("betrag", Fmt.Zahl(k.AmTag * (weg.Gehtage + weg.Ruhetage))));      // bei einer einzelnen Tour kostet nichts
        return o;
    }
    public void TragtiereAendern(int richtung) { if (AufDemAnmarsch() is var (_, k)) _z.Tragtiere = Math.Max(0, k.Tiere + Math.Sign(richtung)); }

    public void Verschieben(int von, int teil, int nach)
    {
        if (AufTour) { GibWeiter(von, teil, nach); return; } if (_z.Packliste is not { } p || von < 0 || von >= p.Count || nach < 0 || nach >= p.Count || von == nach || teil < 0 || teil >= p[von].Count) return;
        var x = p[von][teil]; p[von].RemoveAt(teil); if (x.Teil == Essen && p[nach].FirstOrDefault(y => y.Teil == Essen) is { } da) { da.Menge += x.Menge; da.Kg += x.Kg; } else p[nach].Add(x); if (Kinderplanung) Lehre!.Getan("packen");
    }

    // ---- Losgehen ------------------------------------------------------------------------------------------------------------------------

    /// <summary>Aus der Packliste wird, was jeder wirklich dabeihat. Gegessen wird gemeinsam, egal wer das Essen trägt.</summary>
    private List<Spielkern.Rucksack> Gepackt()
    {
        Packe(); var leute = _z.Teams[0].Leute; var p = _z.Packliste!; var besitz = InKarriere ? Besitz() : new(); double essen = p.SkipLast(1).Sum(x => x.Where(y => y.Teil == Essen).Sum(y => y.Menge)) / leute.Count; var markt = _kern.Lagerplaner.Packliste.Markt;
        return leute.Select((nr, i) =>
        {
            var a = new Ausstattung(); foreach (var x in p[i].Where(x => x.Modell.Length > 0)) a[x.Teil] = EigenesTeil(x, besitz, markt.Teil(x.Teil).Modelle.First(m => m.Id == x.Modell));
            return new Spielkern.Rucksack(nr, a, p[i].Sum(x => x.Kg), essen);
        }).ToList();
    }

    // ---- Unterwegs -------------------------------------------------------------------------------------------------------------------------

    /// <summary>Was die Leute gerade dabeihaben, ohne eine Spalte für das, was unten liegt.</summary>
    private List<List<Packstueck>> Rucksaecke() => Seilschaft.Select(m =>
    {
        var l = m.Geher.Ausstattung.Alle.Where(x => x.Geraet.Zustand != Geraetezustand.Kaputt).Select(x => new Packstueck { Teil = x.Teil, Modell = x.Geraet.Modell.Id, Kg = x.Geraet.Modell.Kg }).ToList(); if (m.Rationen > .05) l.Add(new Packstueck { Teil = Essen, Menge = Math.Round(m.Rationen, 1), Kg = m.Rationen * _kern.Lagerregeln.RationKg });
        // Was kein einzelnes Gerät ist, gehört genauso dazu: Haken zum Abseilen, Flaschen, Funk und Radio (FIX-13, Fund 86)
        if (Ex is null && _z.Packliste is { } p && _z.Teams[0].Leute.IndexOf(m.Nummer) is >= 0 and var i && i < p.Count - 1) l.AddRange(p[i].Where(x => x.Modell.Length == 0 && x.Teil != Essen).Select(x => new Packstueck { Teil = x.Teil, Menge = x.Menge, Kg = x.Kg }));
        if (m.Koerper.Sauerstoff.Teile.Count is > 0 and var n) l.Add(new Packstueck { Teil = Flaschen, Menge = n, Kg = n * _kern.Welt!.Jahr.SauerstoffflascheKg }); if (Ex is null && Gruppe is { Funk: true } && m.Nummer == _t.Ich) l.Add(new Packstueck { Teil = Funkgeraet, Kg = _kern.Abenteuerumfeld.FunkKg(_z.Jahr) }); return l;
    }).ToList();
    /// <summary>Einer gibt einem anderen aus seiner Seilschaft etwas. Hat der es schon, geht es nicht. Essen teilen sie sowieso.</summary>
    private void GibWeiter(int von, int teil, int nach)
    {
        var l = Seilschaft; if (von < 0 || von >= l.Count || nach < 0 || nach >= l.Count || von == nach) return; var r = Rucksaecke()[von]; if (teil < 0 || teil >= r.Count || r[teil].Modell.Length == 0) return; var (a, b) = (l[von].Geher, l[nach].Geher); string t = r[teil].Teil; if (a.Ausstattung[t] is not { } g || b.Ausstattung.Hat(t)) return;
        b.Ausstattung[t] = g; a.Ausstattung[t] = null; a.LastKg = Math.Max(0, a.LastKg - g.Modell.Kg); b.LastKg += g.Modell.Kg; _kern.Vorausschau.Vergiss();
    }
}
