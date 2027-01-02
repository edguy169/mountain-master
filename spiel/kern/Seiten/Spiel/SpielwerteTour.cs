using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Szenen;
using MountainMaster.Kern.Welt;
using MountainMaster.Kern.Wert;

namespace MountainMaster.Kern.Seiten.Spiel;

// Von Losgehen bis zum Bericht. Gerechnet wird alles im Kern (S4a bis S4e, S5a), hier wird es zu Seiten
public sealed partial class Spielwerte
{
    // ---- Wer, wo, wann ------------------------------------------------------------------------------------------------------------------------

    /// <summary>Die eigene Gruppe auf der laufenden Tour, auch wenn sie noch am Ausgangspunkt steht.</summary>
    private Berggruppe? Gruppe => _kern.Bergtour?.Gruppen.FirstOrDefault(g => g.Leute.Any(l => l.Nummer == _t.Ich));
    private Expedition? Ex => _t.Expedition ? _kern.Expedition : null;
    /// <summary>Alle, die gerade bei einem sind: in den Szenen die Gruppe am Berg, sonst wer im selben Lager ist.</summary>
    private IReadOnlyList<Mitglied> Seilschaft => (_t.Unterwegs || Ex is null) && Gruppe is { } g ? g.Leute : Ex is { } x && x.Leute.FirstOrDefault(l => l.Nummer == _t.Ich) is { } ich ? x.Leute.Where(l => l.Da && l.Wo == ich.Wo && !l.Hochtraeger || l == ich).Select(l => l.M).ToArray() : Array.Empty<Mitglied>();
    private Szene? Szene => _t.Unterwegs && Lektion is null ? _kern.Szenen?.Offen ?? _kern.Szenen?.Tagebuch.LastOrDefault() : null;
    private DateOnly Tourtag => _t.Bericht is { } b ? b.Tag : Ab is { } ab ? ab.Heute : Szene is { } s ? s.Tag : Ex is { } x ? x.Heute : Gruppe is { } g ? DateOnly.FromDateTime(g.Jetzt) : _t.Beginn;
    private int Meer(int feld) => _kern.Gelaende is { } g && feld >= 0 && feld < g.N ? (int)Math.Round(g.Hoehenangabe(feld)) : 0;

    /// <summary>Wo die Tour anfängt: der nächste Platz mit Namen am Fuß der Route, sonst einfach der Ausgangspunkt (Annahme, im Bericht S6).</summary>
    private string Startort
    {
        get
        {
            if (_kern.Gelaende is not { } g || g.Ordner != _z.Gebiet) return T("seite.spiel_ausgangspunkt"); int f = _t.Laeuft && Ex is { } x ? x.Lager[0].Feld : _kern.Ansicht.LinieAus(Planlinie).Start;
            var o = g.OrteInDerNaehe(g.X[f], g.Y[f], 400).Select(i => g.Orte[i]).Where(o => o.Art is "lager" or "huette" && o.Feld >= 0 && g.Wand[o.Feld] == 0 && o.StehtIm(_z.Jahr) && Math.Abs(g.Z[o.Feld] - g.Z[f]) < 100).OrderBy(o => Math.Pow(o.X - g.X[f], 2) + Math.Pow(o.Y - g.Y[f], 2)).FirstOrDefault(); return MitLagern ? T("seite.spiel_basislager") : o is null ? T("seite.spiel_ausgangspunkt") : _kern.Bergnamen.Ort(_z.Gebiet, o.Name, Englisch);
        }
    }

    // ---- Anfangen --------------------------------------------------------------------------------------------------------------------------------

    public string TourStarten()
    {
        if (Kinderplanung) return KinderLos(); if (InKarriere) return IstAbenteuer ? MeineFahrt is null ? NachDerFahrt() : StarteAbenteuer() : KarriereLos(); Sicher(); if (IstAbenteuer) return StarteAbenteuer(); Packe(); if (_kern.Welt is null || _z.Packliste is null || Eigen && ZuLang) return Seitennamen.Packliste; int ich = _z.Teams[0].Leute[0]; HalteFreieLinie(); if (_z.BergOffen) { _t = new Tourstand { Frage = Bergwahl }; return Seitennamen.Frage; } if (Einwand_vor_dem_Start()) return Seitennamen.Frage; SchickeGeparkteHeim(); _t = new Tourstand { Laeuft = true, Ich = ich, Leute = _z.Teams[0].Leute.ToList(), Beginn = Anfang, Expedition = MitLagern && !_z.ErstAnsehen, OhneRoute = _z.ErstAnsehen }; 
        foreach (int n in _t.Leute) _kern.Ansicht.LerneBilder(n, _z.Berg);                                                         // die Bilder vom Berg haben alle gesehen (P223)
        if (_t.Expedition) { if (!StarteExpedition(Anfang)) { _t = new Tourstand { Frage = KeineLager }; return Seitennamen.Frage; } } else StelleTour(Anfang, true);
        // Dazu die anderen am Berg (P328). Wer auf dieselbe Route will, spricht sich ab und geht je einen Tag später los (P180, FIX-15 D)
        if (Eigen) return Seitennamen.Expedition;
        _kern.BeginneMitAnderen(Anfang); var vergeben = new Dictionary<string, int>(); if (Zielroute?.Id is { } meine) vergeben[meine] = 1;
        foreach (var t in _z.Teams.Skip(1)) if (t.Leute.Count > 0) { int spaeter = vergeben.GetValueOrDefault(t.Route); vergeben[t.Route] = spaeter + 1; _kern.LegeAnderesTeamAn(t.Leute, t.Route, Anfang.AddDays(spaeter)); } return KannWerVor();
    }
    private const string KleineresZiel = "kleineres_ziel", KeineLager = "keine_lager", Absagen = "absagen", LagerWeg = "lager_weg", AlleinWeiter = "allein", Abbrechen = "abbrechen", Aufgeben = "aufgeben", HeimFrage = "heim", Sturm = "sturm", Beben = "beben", Suchen = "suchen", EssenAus = "essen";

    /// <summary>Die Gruppe, wie sie mit dem Gepackten losgeht. Auch die Seiten davor rechnen mit ihr (F75).</summary>
    private Entscheiden.Berggruppe Aufstellung(DateOnly tag, bool neu)
    {
        var linie = _kern.Ansicht.LinieAus(Planlinie); var (auf, ab) = _kern.Wege(linie, Gepackt().Any(l => l.Ausstattung.Hat(Teil.Seil))); var g = _kern.Gelaende!; if (_z.Abstieg.Length > 0) ab = _kern.GewaehlterAbstieg(auf, ab, _z.Abstieg);
        var gr = _kern.StelleGruppe(Gepackt(), _t.Ich, auf, ab, tag, _z.Frei, linie.Route is null && Gewaehlte.Umgeht.Length == 0, neu, flaschen: _z.Flaschen && g.Z[linie.Ziel] > _kern.Basislagerregeln.FlascheAb, funk: _z.Funk, radio: _z.Radio, ziel: Wichtigkeit, ohneSeil: _z.Stil == Leiten.Expeditionsart.AlleinOhneSeil, flaschenplan: _z.Flaschenplan, ohneFlasche: _z.Flaschen && g.Z[linie.Ziel] > _kern.Basislagerregeln.FlascheAb ? WerOhne(_z.Teams[0].Leute.Contains(_z.Leitet) ? _z.Leitet : _t.Ich, Gepackt().Select(p => _kern.MitgliedMit(p, p.Wer == _t.Ich)).ToArray(), new HashSet<int>(), linie, tag).Ohne : null, uhr: _z.Losgehzeit); gr.ZeltDabei = ZeltGepackt; gr.Bescheid = _z.Bescheid;
        return gr;
    }

    /// <summary>Die eigene Seilschaft steht am Ausgangspunkt. Losgehen ist eine eigene Entscheidung.</summary>
    private void StelleTour(DateOnly tag, bool neu)
    {
        var gr = Aufstellung(tag, neu); var (auf, ab) = (gr.Auf, gr.Ab); var linie = _kern.Ansicht.LinieAus(Planlinie); var g = _kern.Gelaende!; int gipfel = _kern.GipfelVon(auf);
        _kern.LandDerSeite = _kern.Seitenland(_z.Berg, linie.Start, linie.Ziel); TraegerMit(gr, g.Z[linie.Start], tag, neu); var tour = _kern.NeueTour(new Tourverlauf { Gegend = _z.Gebiet, Beginn = tag, BeginnUhr = gr.Beginn.TimeOfDay.TotalHours, Ausgangspunkt = linie.Start, Geplant = _z.Stil, FreiGeplant = _z.Frei, Zielgipfel = gipfel < 0 ? null : gipfel, Ziellinie = linie.Route?.Id ?? (Gewaehlte.Umgeht is { Length: > 0 } um ? um : Gewaehlte.GleichWie is { Length: > 0 } wie ? wie : null), Vorher = (_t.TageGewartet, _t.TageErkundet) });
        BestimmeAnfuehrer(gr); tour.Beginne(gr); UebeEin(); tour.Spielweise = _kern.Voreinstellung(gr.Leute.First(l => l.Nummer == _t.Ich), auf, ab, gr.Beginn);
    }

    /// <summary>
    /// Auch im Alpinstil dürfen bis zu zwei Hochträger mit (P29, FIX-13, Fund 67). Sie gehen den ganzen Weg mit und tragen ihren Teil, deshalb zählt die Tour danach als unterstützt (P126).
    /// </summary>
    private void TraegerMit(Entscheiden.Berggruppe gr, double basis, DateOnly tag, bool neu)
    {
        if (_z.Stil != Leiten.Expeditionsart.Alpinstil || !MitTraegern || _z.Hochtraeger <= 0 || gr.Leute.Count < 2) return;
        var ht = neu || _t.Traeger.Count == 0 ? _kern.StelleHochtraeger(_z.Berg, Spielkern.Hochtraegerwunsch(_z.Hochtraeger), basis, tag, _kern.LandDerSeite ?? _kern.Hochtraegerregeln.LandAm(_z.Berg)) : _t.Traeger.Where(n => _kern.Kartei.Finde(n) is not null && !_kern.Koerper(n).Tot).Select(n => _kern.Mitglied(n, Ausstattung.Neueste(_kern.Welt!.Jahr, Hochtraegerregeln.Ausruestung.ToArray()))).ToList();
        _t.Traeger = ht.Select(h => h.Nummer).ToList(); if (ht.Count == 0) return; double essen = gr.Leute.Average(l => l.Rationen), kg = (gr.Leute.Sum(l => l.Geher.LastKg) + ht.Count * essen * _kern.Lagerregeln.RationKg) / (gr.Leute.Count + ht.Count); foreach (var h in ht) h.Rationen = essen; gr.Leute.AddRange(ht); foreach (var l in gr.Leute) l.Geher.LastKg = kg;
    }

    /// <summary>Sie gehen los, ab hier läuft die Tour in Szenen.</summary>
    private string GehLos() { _t.Unterwegs = true; _t.Fehlen.Clear(); StarteUhr(); if (Gruppe is { } los && _kern.Bergtour is { } lt) lt.Verlauf.Aufbruch ??= Entscheiden.Vorausschau.Zeit(los.Jetzt); _kern.BeginneSzenen(_t.Ich); return Weiter(); }

    /// <summary>Die nächste Szene, oder was nach der letzten kommt.</summary>
    private string Weiter()
    {
        if (Lehre is not null && !_t.Expedition) return LehreWeiter(); if (_kern.Szenen is not { } f) return TourSeite; if (f.Weiter() is not null) return Fremdfrage ?? Seitennamen.AmBerg;
        if (_t.Erkundet) return NachErkundung(); return _t.Expedition ? NachEtappe() : ZurueckOderSchluss();
    }

    private string Beende()
    {
        StelleRekordbuch(); if (!_t.Expedition && !_t.Unterwegs && !_t.Erkundet) _kern.BeginneSzenen(_t.Ich);                    // noch vor dem Losgehen zu Ende, der Bericht braucht trotzdem seine Zeilen
        if (_t.Expedition) _kern.SchliesseExpedition(); var (linie, bis, ab) = Geklettert(); _t.Bericht = new Tourbericht { Tag = Tourtag, Linie = linie, Glied = bis, Ab = ab }; NachEigenerLinie(_t.Bericht); NachDerUhr(_t.Bericht); _t.Ergebnis = Rechne(); MerkeAenderungen(_t.Bericht); MerkeLawinen(); _t.Laeuft = false; _t.Unterwegs = false; _t.Frage = ""; if (!InKarriere) _kern.BeendeMitAnderen(); SchreibeFest(); return Seitennamen.Bericht;
    }

    /// <summary>
    /// Klappt ein Plan nicht, wird zuerst alles andere geändert: früher los, mehr Reserve, mehr und stärkere Leute, dann erst die Route (P183, FIX-15 B, Fund 5). Im Karrieremodus und in der Kindheit plant die Geschichte.
    /// </summary>
    private void MerkeAenderungen(Tourbericht b)
    {
        if (InKarriere || Kind is not null || Lehre is not null || Eigen || IstAbenteuer || _t.Erkundet || _kern.Bergtour is not { } t || _kern.Koerper(_t.Ich).Tot || t.Verlauf.Gipfel.Any(z => z.Leute.Contains(_t.Ich))) return;
        var uhr = t.Verlauf.Aufbruch?.Uhr ?? t.Verlauf.BeginnUhr; b.Frueher = MitLagern ? null : ((int)Math.Floor(uhr) + 23) % 24;
        b.Nochmal = _kern.Umplanen.Aenderungen(Gewichte.Gipfel, Gewichte.Route, Routen(Berg).Count > 1).Where(a => a != Kern.Leiten.Planaenderung.FrueherLos || b.Frueher is not null).ToList();
        // Kennt er Teile der Route nicht, kann er sie zuerst ansehen (P171, P231)
        if (Aussichtspunkt is not null) b.Nochmal.Insert(b.Nochmal.Count - 1, Kern.Leiten.Planaenderung.ErstErkunden);
    }
    private JsonArray Aenderungsknoepfe() => Liste((_t.Bericht?.Nochmal ?? new()).Select((a, i) => (JsonNode?)new JsonObject { ["nr"] = i, ["name"] = a == Kern.Leiten.Planaenderung.FrueherLos ? T("seite.nochmal_frueher", ("uhr", Fmt.Uhr(_t.Bericht!.Frueher!.Value))) : T("seite.nochmal_" + a.ToString().ToLowerInvariant()) }));

    /// <summary>Noch ein Versuch mit dieser Änderung: dieselbe Tour neu, und gleich dort, wo man sie ändert.</summary>
    public string NochEinmal(int nr)
    {
        if (_t.Bericht is not { } b || nr < 0 || nr >= b.Nochmal.Count) return Seitennamen.Bericht; var was = b.Nochmal[nr]; var frueher = b.Frueher; var linie = _z.Linien.Gewaehlt; NeueTour(); _z.Linien.Gewaehlt = linie;
        if (was == Kern.Leiten.Planaenderung.FrueherLos) _z.Losgehzeit = frueher;
        _z.ErstErkunden = was == Kern.Leiten.Planaenderung.ErstErkunden;
        return was == Kern.Leiten.Planaenderung.MehrReserve ? Seitennamen.Packliste : was == Kern.Leiten.Planaenderung.MehrOderStaerkereLeute ? Seitennamen.Team : Seitennamen.Ziel;
    }

    public string TourSeite => _t.Abenteuer is not null ? Seitennamen.Abenteuer : _t.Unterwegs ? Seitennamen.AmBerg : Seitennamen.Expedition;

    // ---- Leiste oben und Menü links -------------------------------------------------------------------------------------------------------------

    private static readonly string[] Wetterzeichen = { "klar", "wolken", "schnee" };
    private (string Zeichen, string Text) Himmel(int feld, DateOnly tag, double uhr)
    {
        var w = _kern.Welt!; Wetterschritt Um(DateOnly d, double u) => feld >= 0 ? w.WetterAn(feld, d, u) : w.Wetter.Um(w.Zone, Meer(feld), d, u); var x = Um(tag, uhr);
        // Gerechnet wird in drei Teilen des Tages. Angezeigt wird der Verlauf dazwischen, sonst spränge es um 8 Uhr um zehn Grad (FIX-14, Punkt 69)
        double mitte = 4 + 8 * Math.Floor(uhr / 8), dort = uhr < mitte ? mitte - 8 : mitte + 8; var neben = Um(tag.AddDays(dort < 0 ? -1 : dort >= 24 ? 1 : 0), (dort + 24) % 24); return Himmelwort(x with { Grad = x.Grad + (neben.Grad - x.Grad) * Math.Abs(uhr - mitte) / 8 });
    }
    /// <summary>Dasselbe Wort im Kopf der Seite und in den Sätzen (FIX-13, Fund 83).</summary>
    private static bool IstSturm(Wetterschritt x) => x.Phase == Phase.Sturm || x.Wind >= Windstufe.Sturm;
    /// <summary>Stürmt es dort an diesem Tag wirklich?</summary>
    private bool Stuermt(int feld, DateOnly tag) => new[] { 6, 8, 9, 12, 15 }.Any(u => IstSturm(_kern.Welt!.WetterAn(feld, tag, u)));
    private (string Zeichen, string Text) Himmelwort(Wetterschritt x)
    {
        string wort = x.Gewitter ? "seite.spiel_w_gewitter" : IstSturm(x) ? "seite.spiel_w_sturm" : x.SchneeCm > 0 ? "seite.spiel_w_schnee" : x.RegenMm > 0 ? "seite.spiel_w_regen" : x.Nebel ? "seite.spiel_w_nebel" : x.Wind >= Windstufe.Kraeftig ? "seite.spiel_w_windig" : x.Phase == Phase.Gut ? "seite.spiel_w_klar" : "seite.spiel_w_bewoelkt";
        return (Wetterzeichen[x.SchneeCm > 0 || x.RegenMm > 0 || x.Gewitter ? 2 : x.Phase == Phase.Gut && !x.Nebel ? 0 : 1], T("seite.spiel_grad_wetter", ("grad", Fmt.Temperatur(x.Grad)), ("wetter", T(wort))));
    }

    /// <summary>Bremst sie der Wind, steht bei der Zeit bis zum Ziel, warum es länger dauert (WETTER Punkt 1). Es zählt der Wind, der dort ankommt, wo sie sind.</summary>
    /// <summary>Dauert es jetzt mehr Nächte, als eingepackt ist, steht das dabei (WM-FUNDE, O F40).</summary>
    /// <summary>Vor dem ersten Schritt am Gipfeltag steht hier dieselbe Dauer, die das Lager genannt hat. Danach zählt, wie sie wirklich vorankommen (S F43).</summary>
    private TextRef? WieImLager(Entscheiden.Berggruppe g, TextRef? bis) => bis is { Schluessel: "szene.dauer_hinauf" } && _t.Expedition && g.Stelle <= 0 && !g.Abwaerts && Ex is { } x && _kern.Etappenauftrag is { Was: Tagwerk.Gipfelgang } a && x.Leute.Any(l => l.Nummer == _t.Ich) && Math.Round(x.Warum(_t.Ich, a).Stunden) is > 1 and <= 14 and var h ? TextRef.Von("szene.dauer_hinauf", ("zahl", (int)h)) : bis;
    private string Mehrnaechte(TextRef bz) { int n = bz.Schluessel.StartsWith("szene.dauer_nacht_", StringComparison.Ordinal) ? 1 : bz.Werte.TryGetValue("naechte", out var wert) && int.TryParse(wert, out int x) ? x : 0; return _t.Expedition || n <= Math.Max(0, _z.Naechte) ? "" : ". " + T(_z.Naechte <= 0 ? "seite.gepackt_keine" : _z.Naechte == 1 ? "seite.gepackt_eine" : "seite.gepackt_mehr", ("zahl", _z.Naechte)); }
    private string? Windgrund(Entscheiden.Berggruppe g)
    {
        string? s = _kern.Unterwegs.Rechnung.V.Um(g.Feld, DateOnly.FromDateTime(g.Jetzt), g.Jetzt.TimeOfDay.TotalHours).AmMann switch { Windstufe.Kraeftig => "seite.wind_kraeftig", Windstufe.Sturm => "seite.wind_sturm", Windstufe.Orkan => "seite.wind_orkan", _ => null };
        return s is null ? null : T(_kern.Texte.Fuer(s, g.Lebende.Count() == 1));
    }

    public JsonObject Leiste(string seite)
    {
        var s = Szene; int feld = s?.Feld ?? (Ex is { } x && x.Leute.FirstOrDefault(l => l.Nummer == _t.Ich) is { } e ? x.Lager[Math.Clamp(e.Wo, 0, x.Letztes)].Feld : Gruppe?.Feld ?? -1); double uhr = s?.Uhr ?? (Lektion is not null && Gruppe is { } lg ? lg.Jetzt.TimeOfDay.TotalHours : 8); var (zeichen, wetter) = Himmel(feld, Tourtag, uhr);
        var seiten = new List<(string Id, string Name)>(); if (_t.Unterwegs) seiten.Add((Seitennamen.AmBerg, "seite.alle_nav_berg")); seiten.Add((Seitennamen.Expedition, "seite.alle_nav_expedition")); seiten.Add((Seitennamen.Planung, "seite.alle_nav_planung"));
        return new JsonObject
        {
            ["datum"] = Fmt.Tag(Formate.Gerundet(Tourtag, uhr).Tag), ["uhr"] = s is null && Lektion is null ? "" : T("seite.spiel_etwa_uhr", ("uhr", Fmt.Uhr((int)Math.Round(uhr) % 24))), ["ort"] = ZiehtAb ? T("seite.spiel_abstieg") : T("seite.spiel_ort_hoehe", ("ort", Bergname(Berg)), ("hoehe", s is null && Ex is not null && feld >= 0 ? Lagermeter(feld) : Fmt.Meter(Meer(feld)))), ["wetter"] = wetter, ["zeichen"] = zeichen,
            ["zustand"] = s is null ? Zustand(_kern.Koerper(_t.Ich)) : new JsonObject(), ["seiten"] = Liste(seiten.Select(p => new JsonObject { ["id"] = p.Id, ["name"] = T(p.Name), ["an"] = p.Id == seite })), ["name"] = K(_t.Ich).Name, ["gesicht"] = Gesicht(_t.Ich),
        };
    }

    /// <summary>Wie es jemandem geht, in Worten: zuerst was ihm fehlt, sonst wie müde er ist.</summary>
    private JsonObject Zustand(Koerper k) => Zustandstext.Von(_kern.Texte, k);
    private JsonObject Mensch(Kletterer k, Koerper koerper) { var z = Zustand(koerper); z["name"] = Lehre?.Wer("opa") == k.Nummer ? T("karriere_kindheit.opa") : Rufname(k.Nummer); z["gesicht"] = Gesicht(k.Nummer); if (Lehre is not null && z["art"]!.GetValue<string>() == "achtung" && koerper.Leiden.Count > 0) z["text"] = T("karriere_kindheit.verletzt"); if (Lehre is { Plan.Id: "15" } && koerper.Hoehenkrankheit > 0 && Gruppe is not { Abwaerts: true }) (z["text"], z["art"]) = (T(koerper.Hoehenkrankheit > 35 ? "karriere_kindheit.kopfweh_schlimm" : "karriere_kindheit.kopfweh"), "achtung"); if (Notwort(k.Nummer) is { } not && z["art"]!.GetValue<string>() == "ok") (z["text"], z["art"]) = (T(not), "achtung"); return z; }
    /// <summary>Kommt jemand nicht mehr allein hinunter und fehlt ihm sonst nichts, steht neben ihm, warum (FIX-14, Fund 29).</summary>
    private string? Notwort(int nr) => Gruppe?.Not is not { Wer: var wer } n || wer != nr ? null : n.Art switch { Notfall.Notart.Haengt => "seite.spiel_z_haengt", Notfall.Notart.SitzenFest => "seite.spiel_z_sitzt_fest", Notfall.Notart.InDerSpalte => "seite.spiel_z_in_der_spalte", Notfall.Notart.Liegt => "seite.spiel_z_kann_nicht_gehen", _ => null };

    // ---- Am Berg --------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Die Knöpfe für Schmerztablette und Aufputschmittel, am Berg und im Lager (FIX-15, F01). Leer, wenn keine Medizin dabei ist oder er nicht selbst entscheidet. Kinder bekommen keine (WM-NACHFIX, 5I N22).</summary>
    private JsonArray Tablettenwahl()
    {
        int vorrat = 0; var k = (MountainMaster.Kern.Koerper?)null;
        if (Lektion is null && !_kern.InDerKindheit() && _t.Laeuft && _t.Abenteuer is null)
        {
            if (Ex is not { } x) { if (_kern.Bergtour is { Fertig: false, KannTablette: true } b) { vorrat = b.Tablettenvorrat; k = _kern.Koerper(_t.Ich); } }
            else if (_t.Unterwegs) { if (_kern.Bergtour is { Fertig: false, KannTablette: true } a) { vorrat = a.Tablettenvorrat; k = _kern.Koerper(_t.Ich); } }
            else if (x.Lager[0].Medizin > 0 && x.Da.FirstOrDefault(l => l.M.Spieler) is { M: { Lebt: true } m } && m.Koerper.EntscheidetMit) { vorrat = x.Lager[0].Medizin; k = m.Koerper; }
        }
        if (k is null || vorrat <= 0) return new JsonArray();
        JsonObject Eine(string id, int wirken) => new() { ["id"] = id, ["name"] = T("seite.tablette_" + id, ("zahl", vorrat)), ["warnung"] = wirken > 0 ? T("seite.tablette_wirkt") : "" };
        return Liste(new[] { Eine("schmerz", k.Schmerztabletten), Eine("aufputsch", k.Aufputschmittel) });
    }
    public string TabletteNehmen(string id)
    {
        if (Tablettenwahl().Count > 0) _kern.NimmTablette(id == "aufputsch" ? Entscheiden.Tablette.Aufputsch : Entscheiden.Tablette.Schmerz);
        return TourSeite;
    }

    // ---- Tempo (FIX-15, F10) ----
    public int? Spielerumkehr => _t.Expedition || Kind is not null ? null : _z.Umkehrstunde;
    public Bewegung.Gangart? Spielertempo => _t.Tempo == 1 ? Bewegung.Gangart.Vorsichtig : _t.Tempo == 2 ? Bewegung.Gangart.Schnell : null;
    private static readonly string[] Tempi = { "normal", "vorsichtig", "schnell" };
    private string Tempowort(int nr) => T("seite.tempo_" + Tempi[nr]);
    private JsonArray Tempowahl() => Lektion is not null || !_t.Laeuft || _t.Abenteuer is not null ? new JsonArray() : Liste(new[] { 1, 0, 2 }.Select(n => new JsonObject { ["nr"] = n, ["name"] = Tempowort(n), ["an"] = _t.Tempo == n }));
    // ---- Wer führt, wer was übernimmt, und was man auf dem Grat sieht (FIX-15, F18 und F19) ----
    private string Fuellwoerter(Sauerstoff luft) => string.Join(", ", luft.Teile.Select(x => T("seite.flasche_" + Sauerstoff.Anzeige(x).ToString().ToLowerInvariant())));
    private static void BestimmeAnfuehrer(Entscheiden.Berggruppe g)
    {
        if (g.Fuehrer is not null) return; int a = MountainMaster.Kern.Lagerplaner.Anfuehrer(g.Leute.Select(l => l.Wer).ToArray(), (i, j) => g.Leute[i].Jetzt(g.Beginn).Vertrauen(g.Leute[j].Jetzt(g.Beginn))); if (a >= 0) g.Anfuehrer = g.Leute[a];
    }
    private JsonArray Berghinweise()
    {
        var t = _kern.Bergtour; if (t is null || !_t.Laeuft || _t.Abenteuer is not null || Lektion is not null || Kind is not null || t.Gruppen.FirstOrDefault(x => x.Leute.Any(l => l.Spieler)) is not { } g) return new JsonArray();
        var l = new List<string>(); var weg = g.Weg.Stellen;
        // Wie voll die eigenen Flaschen sind, die angebrochene zuerst (FIX-15, F17)
        if (g.Leute.First(x => x.Spieler).Koerper.Sauerstoff is { Teile.Count: > 0 } luft) l.Add(T("seite.berg_sauerstoff", ("stand", Fuellwoerter(luft))));
        // Beim Aufbruch: wer führt und wer sich um was kümmert. Zu zweit macht man alles zusammen
        if (g.Jetzt.Date == g.Beginn.Date && !g.Abwaerts && g.Fuehrer is null)
        {
            if (g.Anfuehrer is { } a) l.Add(T("seite.berg_anfuehrer", ("wer", K(a.Nummer).Vorname)));
            if (MountainMaster.Kern.Lagerplaner.Aufgaben(g.Leute.Select(x => x.Wer).ToArray()) is { } auf) l.Add(T("seite.berg_aufgaben", ("weg", K(g.Leute[auf.Route].Nummer).Vorname), ("wetter", K(g.Leute[auf.Wetter].Nummer).Vorname), ("packen", K(g.Leute[auf.Packen].Nummer).Vorname)));
        }
        // Auf jedem Schneegrat steht, ob jemand eine Wechte sieht, auch wenn eine da ist, die keiner erkennt (Konzept, Wechten)
        if (g.Stelle < weg.Count)
        {
            var r = t.V.U.Rechnung; var (tag, uhr) = Entscheiden.Vorausschau.Zeit(g.Jetzt); var grat = weg[g.Stelle].Glieder.Select(x => x.Feld).Where(f => r.G.Grat[f] > 0 && (r.IstFirn(f) || r.IstEis(f))).ToArray();
            if (grat.Length > 0) { bool schlecht = _kern.Vorausschau.Lage(g.Feld, g.Jetzt).SchlechteSicht; l.Add(T(g.Lebende.Any(x => grat.Any(f => t.V.U.Gefahren.Wechten.Haengt(f, tag) > 0 && t.V.U.Gefahren.SiehtWechte(x.Geher, f, tag, schlecht))) ? "seite.berg_wechte" : "seite.berg_keine_wechte")); }
        }
        return Liste(l.Select(x => (JsonNode?)x));
    }
    public string TempoWaehlen(int nr)
    {
        if (Lektion is not null || !_t.Laeuft || nr < 0 || nr >= Tempi.Length || nr == _t.Tempo) return TourSeite;
        // Steht gerade eine Frage offen, wird sie mit dem neuen Tempo neu gestellt
        if (_t.Unterwegs && _kern.Szenen is { Offen: { Gewaehlt: null } s } f && s.Wahlen.Any(w => w.Geht)) { HoleFrage(f); _t.Tempo = nr; f.Umgeplant(); return Weiter(); }
        _t.Tempo = nr; return TourSeite;
    }

    public JsonObject AmBerg()
    {
        if (Lektion is { } lektion && Gruppe is not null) return Lehrszene(lektion);
        var f = _kern.Szenen; if (f is null || Szene is not { } s || Gruppe is not { } g) return new JsonObject { ["karte"] = true, ["umplanen"] = false, ["hinunter"] = false, ["spielweise"] = 0, ["notfall"] = false, ["ziel"] = "", ["abbrechen"] = false, ["auftrag"] = "", ["titel"] = "", ["text"] = "", ["zitate"] = new JsonArray(), ["abstand"] = new JsonArray(), ["wahl"] = new JsonArray(), ["leute"] = new JsonArray(), ["bis_ziel"] = "", ["essen"] = "", ["heute"] = new JsonArray(), ["tabletten"] = new JsonArray(), ["tempo"] = new JsonArray(), ["hinweise"] = new JsonArray(), ["leiste"] = Leiste(Seitennamen.AmBerg) };
        bool offen = s.Gewaehlt is null && s.Wahlen.Any(w => w.Geht); double essen = g.Lebende.Select(l => l.Rationen).DefaultIfEmpty(0).Average();
        return new JsonObject
        {
            ["karte"] = true, ["tabletten"] = Tablettenwahl(), ["tempo"] = Tempowahl(), ["hinweise"] = Berghinweise(), ["umplanen"] = KannUmplanen, ["hinunter"] = KannAbstieg, ["spielweise"] = f.Spielweise == Spielweise.BeiGefahr ? 1 : 0, ["notfall"] = s.Notfall, ["ziel"] = Einsatzziel, ["abbrechen"] = _kern.Bergtour?.Einsatz is { Abbrechen: true }, ["auftrag"] = Heuteauftrag(g), ["titel"] = Gross(f.Erzaehler.Ortsname(s.Ort)), ["text"] = string.Join(' ', s.Ergebnis.Concat(s.Jetzt).Concat(s.Gesagt.Where(x => !x.Gesprochen)).Select(f.Text)),
            ["zitate"] = Liste(s.Gesagt.Where(x => x.Gesprochen && x.Wer is not null).Select(x => new JsonObject { ["text"] = T("seite.spiel_zitat", ("text", f.Text(x))), ["gesicht"] = Gesicht(x.Wer!.Value) })),
            ["abstand"] = offen ? Abstandwahl(s) : new JsonArray(),
            ["vorn"] = offen ? Vorsteigerwahl(s) : new JsonArray(), ["sicherung"] = offen ? Sicherungswahl(s) : new JsonArray(),
            ["wahl"] = offen ? Liste(s.Wahlen.Select((w, i) => new JsonObject { ["nr"] = i, ["name"] = f.Knopfname(w), ["zeit"] = w.Geht ? w.Dauer is { } d ? _kern.Texte.Hole(d) : "" : w.Grund is { } gr ? T(gr) : "", ["meinung"] = Meinung(w), ["art"] = w.Meinung is null or "entscheiden.meinung_wohl" && !w.EssenFehlt ? "" : "achtung", ["geht"] = w.Geht }).Concat(LastVon(s) is { } schwach ? new[] { new JsonObject { ["nr"] = s.Wahlen.Count, ["name"] = T("seite.berg_last_nehmen", ("name", Rufname(schwach.Nummer))), ["zeit"] = "", ["meinung"] = "", ["art"] = "", ["geht"] = true } } : Array.Empty<JsonObject>()))
                : Liste(new[] { new JsonObject { ["nr"] = 0, ["name"] = T("szene.weiter"), ["zeit"] = "", ["meinung"] = "", ["art"] = "", ["geht"] = true } }),
            ["leute"] = Liste(g.Leute.Select(l => { var m = Mensch(l.Wer, l.Koerper); if (g.Unglueck is { } u && u.Wen.Contains(l.Nummer)) (m["text"], m["art"]) = (T(Notfall.Notfalltexte.Kurz(u.Art)), "achtung"); return m; })), ["bis_ziel"] = offen && WieImLager(g, s.BisZiel) is { } bz ? Gross(_kern.Texte.Hole(bz)) + Mehrnaechte(bz) + (Windgrund(g) is { } wind ? " " + wind : "") : "", ["essen"] = essen < .75 ? _t.Expedition ? "" : T("seite.spiel_kein_essen") : Tage((int)Math.Round(essen)),
            ["heute"] = Liste(f.Heute().Select(h => new JsonObject { ["uhr"] = h.Uhr, ["text"] = h.Satz })), ["leiste"] = Leiste(Seitennamen.AmBerg),
        };
    }
    /// <summary>Hilft er jemandem oder braucht er selbst Hilfe, steht oben, worum es gerade geht (RETTUNG Punkt 4).</summary>
    private string Einsatzziel => _kern.Gemeinschaft?.Frage is { Art: MountainMaster.Kern.AndereTeams.Teamfragenart.Helfen } hf && _t.Unterwegs && Gruppe == hf.Gruppe && hf.Ihre.Leute.FirstOrDefault(l => l.Nummer == hf.Opfer) is { } in_not ? T("seite.berg_wem_helfen", ("wer", Rufname(in_not.Nummer))) : _kern.Bergtour is { Einsatz: null, Notfrage: { } nf } && nf.Opfer.Nummer != _t.Ich ? T("seite.berg_in_not", ("wer", Rufname(nf.Opfer.Nummer))) : _kern.Bergtour?.Einsatz is { } e ? T(Notfall.Notfalltexte.Schluessel(e.Schritt), ("wer", Rufname(e.Opfer.Nummer))) : "";
    public string EinsatzAbbrechen() { if (!_t.Unterwegs || _kern.Szenen is not { } f) return TourSeite; return f.BrichEinsatzAb() ? Weiter() : Seitennamen.AmBerg; }
    /// <summary>Was heute dran ist, für welches Lager und wie weit es noch ist (SPIELTEST-2, Punkt 14).</summary>
    private string Heuteauftrag(Entscheiden.Berggruppe g)
    {
        if (!_t.Expedition || Ex is not { } x || _kern.Etappenauftrag is not { } a) return ""; string was = Gross(Aufgabentext(a.Was, a.Nach));
        if (g.Abwaerts && a.Nach < a.Von) return was; if (g.Abwaerts) return T("seite.berg_auftrag_zurueck", ("was", was), ("lager", Satzlager(a.Von))) + (g.ObenUm is null ? "" : " " + T(a.Was == Tagwerk.LastenTragen ? "seite.berg_warum_last" : "seite.berg_warum_seile"));
        double last = a.Was is Tagwerk.LastenTragen or Tagwerk.ZumLager ? x.LastJe(a, g.Leute.Select(l => x.Von(l.Nummer)).ToList()) : 0; if (last >= 1) was = was + ". " + T("seite.berg_traegst", ("kg", Fmt.Zahl(Math.Round(last))));
        double rest = g.Auf.Stellen.Skip(Math.Max(0, g.Stelle)).Sum(s => s.LaengeM); return rest < 1 ? was : T("seite.berg_auftrag_weit", ("was", was), ("meter", Fmt.Meter(Math.Round(rest / 10) * 10)));
    }

    /// <summary>Was die eigene Figur davon hält. Reicht das Essen nicht bis oben, sagt sie das dazu.</summary>
    private string Meinung(Szenenwahl w) => !w.EssenFehlt ? w.Meinung is { } m ? T(m) : "" : w.Meinung is null or "entscheiden.meinung_wohl" ? T("szene.essen_reicht_nicht") : T(w.Meinung) + " " + T("szene.essen_reicht_nicht");
    private static string Gross(string s) => s.Length == 0 ? s : char.ToUpper(s[0], System.Globalization.CultureInfo.InvariantCulture) + s[1..];
    private string Tage(int n) => T(n == 1 ? "seite.spiel_ein_tag" : "seite.spiel_tage", ("zahl", n));

    /// <summary>Wem man gerade die halbe Last abnehmen kann (P130). Das ist ein Knopf mehr, danach wird dieselbe Frage neu gestellt.</summary>
    private Mitglied? LastVon(Szene s) => s.Gewaehlt is null && s.Wahlen.Any(w => w.Geht) && s.Wahlen.All(w => w.Ja is null && w.Hilfe is null) ? _kern.Bergtour?.BrauchtHilfeMitLast : null;
    public string Waehle(int nr)
    {
        if (Lektion is not null) return LehreWaehle(nr);
        if (_t.Unterwegs && _kern.Szenen is { Offen: { } da } folge && nr == da.Wahlen.Count && LastVon(da) is not null) { HoleFrage(folge); if (_kern.Bergtour!.NimmLastAb()) folge.Umgeplant(); return Weiter(); }
        if (!_t.Unterwegs || _kern.Szenen is not { } f) return TourSeite; if (f.Offen is { Gewaehlt: null } s && s.Wahlen.Any(w => w.Geht)) { if (nr < 0 || nr >= s.Wahlen.Count || !s.Wahlen[nr].Geht) return Seitennamen.AmBerg; HoleFrage(f); f.Waehle(nr); } return Weiter();
    }
    /// <summary>0 alles spielen, 1 nur bei Gefahr fragen, 2 bis zum Ende überspringen (P36).</summary>
    public string SpielweiseWaehlen(int nr)
    {
        if (!_t.Unterwegs || _kern.Szenen is not { } f) return TourSeite; HoleFrage(f); if (nr == 2) { var vorher = f.Spielweise; f.BisZumEnde(); string weiter = Weiter(); if (_t.Laeuft && _kern.Bergtour is { } t) t.Spielweise = vorher; return weiter; }
        _t.Weise = f.Spielweise = nr == 1 ? Spielweise.BeiGefahr : Spielweise.Selbst; return Seitennamen.AmBerg;
    }

    /// <summary>Nach dem Laden stellt die Tour die offene Frage erst wieder, wenn sie weitergeht. Dabei entscheidet man selbst, sonst fragt sie vielleicht nicht mehr. Fragen anderer Teams hebt schon das Laden auf.</summary>
    private void HoleFrage(Szenenfolge f) { if (f.Offen is not { Gewaehlt: null } s || !s.Wahlen.Any(w => w.Geht && w.Ja is null) || _kern.Bergtour is not { Frage: null, Notfrage: null } t) return; var wie = t.Spielweise; t.Spielweise = Spielweise.Selbst; t.Schritt(); t.Spielweise = wie; }

    // ---- Wo man ist, für die 3D-Ansicht --------------------------------------------------------------------------------------------------------------

    /// <summary>Der Weg, den die Gruppe gerade geht, als Linie. Beim Abstieg ist es ein anderer als beim Aufstieg.</summary>
    private Planlinie? Tourlinie
    {
        get
        {
            if (_t.Bericht is { } b) return b.Linie; if (_t.Expedition && !_t.Unterwegs) return Planlinie; if (Gruppe is not { } g) return Planlinie; var weg = g.Weg ?? g.Auf; bool hinauf = ReferenceEquals(weg, g.Auf); if (weg.Route is { } r && hinauf) return new Planlinie { Route = r.Id, Gegend = _z.Gebiet, Ziel = _z.Berg };
            var eigen = hinauf ? _z.Linien.Gewaehlt : null; return new Planlinie { Name = eigen?.Name ?? "", GleichWie = eigen?.GleichWie ?? "", Umgeht = eigen?.Umgeht ?? "", Davor = eigen?.Davor ?? 0, Felder = weg.Stellen.SelectMany(s => s.Glieder).Select(x => x.Feld).ToArray(), Gegend = _z.Gebiet, Ziel = _z.Berg };
        }
    }

    public Tourort? Tourort
    {
        get
        {
            if (!_t.Laeuft && _t.Bericht is null || _kern.Gelaende is not { } g || _kern.Welt is not { } w || Tourlinie is not { } l) return null; if (_t.Bericht is { } b) return new Tourort("bericht", l, b.Glied, b.Glied, 12, false, false, Array.Empty<AndererAmBerg>(), null, true, b.Ab);
            if (Ex is { } x && !_t.Unterwegs) { int feld = x.Lager[Math.Clamp(x.Leute.First(p => p.Nummer == _t.Ich).Wo, 0, x.Letztes)].Feld, i = Math.Max(0, Array.IndexOf(_kern.Ansicht.LinieAus(l).Felder.ToArray(), feld)); return new Tourort("lager", l, i, i, 12, false, true, Andere(), null); }
            if (Gruppe is not { } gr) return null; var weg = gr.Weg ?? gr.Auf; int bis = 0; for (int i = 0; i < Math.Min(gr.Stelle, weg.Stellen.Count); i++) bis += weg.Stellen[i].Glieder.Length; int naechster = bis; for (int i = gr.Stelle; i < weg.Stellen.Count; i++) { naechster += weg.Stellen[i].Glieder.Length; if (weg.Stellen[i].Ort >= 0) break; }
            double uhr = Szene?.Uhr ?? gr.Jetzt.TimeOfDay.TotalHours; var irr = gr.WeissVerirrt ? new Verirrung(true, bis, false, Array.Empty<int>()) : null; return new Tourort(_t.Beginn + (gr.Abwaerts ? "|ab" : "|auf") + (_t.Erkundet ? "|erkundet" : ""), l, bis, Math.Max(bis, naechster - 1), uhr, w.Wetter.Um(w.Zone, g.Z[gr.Feld], Tourtag, uhr).SchlechteSicht, !_t.Unterwegs, Andere(), irr);
        }
    }

    /// <summary>Wer sonst am Berg ist. Von Fremden weiß man nur, wie viele es sind, die eigenen weiteren Teams kennt man beim Namen (P328).</summary>
    private IReadOnlyList<AndererAmBerg> Andere() => _kern.Gemeinschaft is not { } x ? Array.Empty<AndererAmBerg>() : x.Unterwegs.Where(u => u.Team.Art != AndereTeams.Teamart.Spieler && u.Gruppe.Lebende.Any()).Select(u => new AndererAmBerg(Teamname(u.Team, u.Gruppe.Lebende.Count()), u.Gruppe.Feld)).ToArray();
    private string Teamname(AndereTeams.Team t, int zahl) { int i = _z.Teams.FindIndex(z => z.Leute.Count > 0 && t.Leute.Any(l => l.Nummer == z.Leute[0])); return i > 0 ? T("seite.spiel_team_nr", ("nr", i + 1)) : T(zahl == 1 ? "seite.spiel_einer" : "seite.spiel_gruppe", ("zahl", zahl)); }

    /// <summary>Am Berg wird umgeplant (P333).</summary>
    /// <remarks>Ist die Linie dieselbe wie vorher, ändert sich nichts. Ein kleiner Umweg macht aus einer bekannten Route keine eigene Linie, es gilt dieselbe Grenze wie beim Zeichnen (FIX-13, Fund 87).</remarks>
    private void PlaneUm(Planlinie linie)
    {
        if (!_t.Unterwegs || _t.Expedition || _t.Erkundet || _kern.Gelaende is not { } g) return; var neu = _kern.Ansicht.LinieAus(linie); var alt = _kern.Ansicht.LinieAus(Gewaehlte); if (Tourlinie is { } jetzt && _kern.Ansicht.LinieAus(jetzt).Felder.SequenceEqual(neu.Felder) || alt.Felder.SequenceEqual(neu.Felder)) { Lehre?.Getan("band"); return; }
        string wie = Gewaehlte is var w && !w.Eigene ? w.Route : w.Umgeht.Length > 0 ? w.Umgeht : w.GleichWie; if (linie.Eigene && linie.GleichWie.Length == 0 && g.Route(wie) is { } r && Kern.Linien.Neuheit.Neu(Kern.Linien.Neuheit.Zaehlt(g, neu.Felder), r.Felder.ToHashSet()) is var anders && anders < _kern.Linienplaner.Regeln.NeuAb) linie.GleichWie = wie;
        if (_kern.LenkeUm(neu, _z.Berg, _t.Ich)) { NimmLinie(linie); Lehre?.Getan("band"); Weiter(); }
    }
    /// <summary>Umplanen kann nur, wer noch auf dem Weg nach oben ist und selbst bestimmt, wohin.</summary>
    public bool KannUmplanen => _t.Laeuft && _t.Unterwegs && !_t.Expedition && !_t.Erkundet && Gruppe is { Abwaerts: false, Stand: Gruppenstand.Unterwegs };

    // ---- Zum Nachlesen ------------------------------------------------------------------------------------------------------------------------------------

    public void BlattWaehlen(string was) => _t.Blatt = was;
    private IEnumerable<Tagebucheintrag> Szenentagebuch() { if (Lehre is { } lehre) { foreach (var e in Lehrtagebuch(lehre)) yield return e; yield break; } if (_kern.Szenen is not { } f) yield break; for (int i = 0; i < f.Tagebuch.Count; i++) { if (ReferenceEquals(f.Tagebuch[i], f.Offen) && _t.Laeuft) continue; var z = f.Zeile(i); yield return new(z.Tag, (int)Math.Round(f.Tagebuch[i].Uhr), z.Wahl is null || f.Tagebuch[i].Wahlen.Count(w => w.Geht) < 2 ? z.Satz : T("seite.spiel_tagebuch_wahl", ("satz", z.Satz), ("wahl", z.Wahl))); } }

    private IEnumerable<Tagebucheintrag> Lagertagebuch() => _kern.Lagerszenen is not { } l ? Array.Empty<Tagebucheintrag>() : l.Tagebuch.Select(s => new Tagebucheintrag(s.Tag, (int)Math.Round(s.Uhr), string.Join(' ', s.Jetzt.Select(l.Erzaehler.Text))));

    /// <summary>Alles, was auf dieser Tour geschah, nach Tagen.</summary>
    private IEnumerable<Tagebucheintrag> Offenes() => _t.Zeilen is not null ? Array.Empty<Tagebucheintrag>() : (_t.Expedition && !_t.Unterwegs ? Array.Empty<Tagebucheintrag>() : Szenentagebuch()).Concat(Lagertagebuch());
    /// <summary>Hält fest, was bis hierher im Tagebuch steht, weil das, woraus es kommt, gleich nicht mehr da ist.</summary>
    private void HefteEin(Func<IEnumerable<Tagebucheintrag>> was) => _t.Tagebuch.AddRange(was().ToArray().Zip(Fmt.Fest(() => was().Select(e => new[] { e.Text })), (e, f) => e with { Text = f[0] }));
    private void HefteEin(DateOnly tag, int uhr, Func<string> satz) => _t.Tagebuch.Add(new(tag, uhr, Fmt.Fest(satz)));
    /// <summary>Die Einträge nach Tagen. Was auf Mitternacht gerundet ist, gehört schon zum nächsten (FIX-14, Punkt 8).</summary>
    private static IEnumerable<IGrouping<DateOnly, Tagebucheintrag>> NachTagen(IEnumerable<Tagebucheintrag> l) => l.Where(z => z.Text.Length > 0).Select(z => z with { Tag = z.Tag.AddDays(z.Uhr / 24), Uhr = z.Uhr % 24 }).GroupBy(z => z.Tag).OrderBy(g => g.Key);
    private IEnumerable<JsonObject> Tourtagebuch() => NachTagen(_t.Tagebuch.Concat(Offenes())).Select(g => new JsonObject { ["titel"] = Fmt.Tag(g.Key), ["zeilen"] = Liste(g.OrderBy(z => z.Uhr).Select(z => new JsonObject { ["links"] = Fmt.Uhr(z.Uhr), ["rechts"] = Fmt.Lies(z.Text) })) });

    public JsonObject Blatt()
    {
        JsonObject Teil(string titel, IEnumerable<JsonObject> zeilen) => new() { ["titel"] = titel, ["zeilen"] = Liste(zeilen) }; if (_t.Blatt == "vorraete") return new JsonObject { ["titel"] = T("seite.blatt_vorraete"), ["art"] = "vorraete", ["teile"] = Liste(Vorratsteile().Select(x => Teil(x.Titel, x.Zeilen.Select(z => new JsonObject { ["links"] = z.Name, ["rechts"] = z.Wert })))) };
        if (_t.Abenteuer is not null) return Abenteuertagebuch(); return new JsonObject { ["titel"] = Titel, ["art"] = "tagebuch", ["teile"] = Liste(Tourtagebuch()) };
    }

    // ---- Bericht ----------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Auf den festen Touren der Kindheit gibt es weder Rekorde noch Ruhm, dort hat die Regie mitgeholfen.</summary>
    public JsonObject Bericht()
    {
        if (_t.Abenteuer?.Bericht is not null) return Abenteuerberichtseite();
        return new JsonObject { ["titel"] = Titel, ["zeit"] = Fmt.MonatJahr(_t.Beginn.Month, _t.Beginn.Year - JahreFrueher), ["karte"] = true, ["abenteuer"] = false, ["relief"] = new JsonObject(), ["geschichte"] = Kind is not null || InKarriere, ["nochmal"] = Aenderungsknoepfe(), ["taufe"] = Taufe(), ["danach"] = Danachblatt(), ["zeilen"] = Liste(_t.Zeilen is { } fest ? fest.Select(z => Paar(Fmt.Lies(z[0]), Fmt.Lies(z[1]), z[2] == Eigenart ? "" : z[2])) : Berichtszeilen()) };
    }
    private IEnumerable<JsonObject> Berichtszeilen() => MitFrueherenZielen(_t.NurGemerkt ? Enumerable.Empty<JsonObject>() : Zielzeilen()).Concat(_t.Verluste.Select(v => Paar(T("szene.bericht_tot"), Fmt.Lies(v.Satz), "achtung"))).Concat(Lawinenzeilen());
    /// <summary>So ist die Zeile mit dem Namen einer eigenen Route markiert. Gibt man ihr später einen anderen, ändert sich nur diese.</summary>
    private const string Eigenart = "eigen";
    private static string[] Dreier(JsonObject z) => new[] { z["name"]!.GetValue<string>(), z["wert"]!.GetValue<string>(), z["art"]!.GetValue<string>() };
    /// <summary>Die Tour ist zu Ende: Bericht und Tagebuch werden einmal festgeschrieben. Alles, was danach gerechnet wird, lässt sie in Ruhe.</summary>
    private void SchreibeFest()
    {
        if (_t.Zeilen is not null) return; HefteEin(Offenes); string linie = T("szene.bericht_linie"); var z = Fmt.Fest(() => Berichtszeilen().Select(Dreier)); int nr = _t.Bericht?.Linie is { } l && WirklichEigen(l) ? Berichtszeilen().ToList().FindLastIndex(x => x["name"]!.GetValue<string>() == linie) : -1; if (nr >= 0) z[nr][2] = Eigenart; _t.Zeilen = z;
    }
    /// <summary>Was zu dem Ziel gehört, das gerade zu Ende ist, die Zeit auf der Uhr gleich nach den ersten drei Zeilen.</summary>
    private IEnumerable<JsonObject> Zielzeilen() { var z = (_t.Expedition ? Expeditionsbericht() : Tourzeilen()).ToList(); return z.Take(3).Concat(Zeitzeilen()).Concat(z.Skip(3)); }
    private IEnumerable<JsonObject> Tourzeilen() => (_kern.Szenen?.Bericht() ?? Array.Empty<Berichtszeile>()).Where(z => Lehre is not { Plan.Frei: false } || z.Art is not ("stil" or "geklettert" or "stufe" or "neu" or "ansehen" or "ruhm")).Select(z => Paar(_kern.Texte.Hole(z.Name), z.Name.Schluessel == "szene.bericht_linie" && _t.Bericht?.Linie is { Name.Length: > 0 } eigen && WirklichEigen(eigen) ? eigen.Name : Zahlen(z), Berichtart(z)));
    /// <summary>Große Zahlen bekommen die Trennzeichen der Sprache.</summary>
    private string Zahlen(Berichtszeile z) => z.Art is "ansehen" or "ruhm" && double.TryParse(z.Wert.Werte.GetValueOrDefault("zahl"), System.Globalization.CultureInfo.InvariantCulture, out double x) ? Fmt.Zahl(x) : _kern.Texte.Hole(z.Wert);
    private static string Berichtart(Berichtszeile z) => z.Art == "tot" || z.Art == "ausgang" && z.Wert.Schluessel.Contains("tot", StringComparison.Ordinal) ? "achtung" : z.Art is "neu" or "gipfel" or "gerettet" or "geholfen" ? "ok" : "";
}
