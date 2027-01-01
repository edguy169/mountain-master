using System.Text.Json;

namespace MountainMaster.Kern.Karriere.Ruhm;

// Ruhiger werden, Halbrente, Rente und Comeback (P213, P280, P289 bis P291, P295, P296). Niemand wird regelmäßig gefragt, er fragt sich nur, wenn etwas passiert ist
public sealed partial class Ruhmthema
{
    private Lustregeln L = null!; private readonly Dictionary<int, HashSet<string>> _zuege = new();
    /// <summary>Wer in Halbrente ist und noch einmal zurückkommen könnte.</summary>
    private readonly SortedSet<int> _halbrente = new();

    private void VerbindeKarriere()
    {
        L = Lustregeln.Von(K.Regeln.Daten);
        Auf<TraumErfuellt>(m => { if (_name.Finde(m.Wer) is { } n) n.Gescheitert = 0; FragtSich(m.Wer, "traum"); });
        Auf<TraumGeaendert>(m => { if (_name.Finde(m.Wer) is { } n) n.Gescheitert = 0; if (m.Neu is null) FragtSich(m.Wer, "kein_traum"); });
        Auf<SchadenGeblieben>(m => FragtSich(m.Wer, "schaden")); Auf<KindGeboren>(m => { if (K.Bestand.Lebt(m.Elternteil)) FragtSich(m.Elternteil, "kind"); if (m.Elternteil == K.Spieler) _kinder.Add(new(m.Nummer, m.Tag.DayNumber, 0)); });
        Auf<Geburtstag>(m => { if (m.Alter >= 40 && m.Alter % 5 == 0) FragtSich(m.Wer, "alter"); else if (m.Alter >= 60) KoerperReichtNicht(m.Wer); });
        Auf<Gestorben>(TrifftDieFreunde); Auf<BerufGewechselt>(m => NachDemBeruf(m.Wer)); Auf<Geburtstag>(m => NachDemBeruf(m.Wer));
        // Die letzte geplante Fahrt ist vorbei, oder sie fällt aus: Jetzt hört er wirklich auf (REDWM 33)
        Auf<FahrtVorbei>(m => { foreach (int w in m.Fahrt.Leute) HoertJetztAuf(w); }); Auf<FahrtGeplatzt>(m => { foreach (int w in m.Fahrt.Leute) HoertJetztAuf(w); }); Auf<NichtDabei>(m => HoertJetztAuf(m.Wer));
        // Drei Anlässe für ein Comeback (P296): eine Einladung vom engen Freund, der alte Traumberg wird frei, ein Rivale greift den Rekord an
        Auf<Eingeladen>(m => { if (Stand(m.Wer) == Karrierestand.Halbrente && K.Beziehungen.Sympathie(m.Wer, m.VonWem) >= _eng && K.Fahrten.Finde(m.FahrtNr) is { Art: Fahrtart.Expedition } f) KommtZurueck(m.Wer, f.Ziel); });
        Auf<RekordGeschafft>(m =>
        {
            // Greift er wirklich einen alten Rekord an? Eine schnellere Zeit nur den, der dort die Bestzeit hatte. Eine neue Route oder ein höchster Punkt nimmt niemandem etwas weg, alles andere übertrifft, was an dem Berg vorher war
            var e = m.Eintrag; if (e.Ziel.Length == 0 || e.Art is Chronikart.NeueRoute or Chronikart.HoechsterPunkt or Chronikart.Juengster or Chronikart.Aeltester) return; bool zeit = e.Art == Chronikart.Schnellste;
            var alte = (_chronikAm.GetValueOrDefault(e.Ziel) ?? Keine).Select(i => _chronik[i]).Concat(Geschichte(e.Ziel)).Where(x => !zeit || x.Art == Chronikart.Schnellste && x.Route == e.Route).SelectMany(x => x.Wer).Distinct().ToArray();
            foreach (int w in alte) if (_halbrente.Contains(w) && !e.Wer.Contains(w) && e.Wer.Any(r => Rivale(w, r))) KommtZurueck(w, e.Ziel);
        });
    }

    // ---- Fragen ------------------------------------------------------------------------------------------------------------------------------------------------

    public Karrierestand Stand(int wer) => _name.Finde(wer)?.Stand ?? Karrierestand.Aktiv;
    public Einstellung Einstellung(int wer) => _name.Finde(wer) is not { } n ? Karriere.Einstellung.VollDabei : n.Stand switch { Karrierestand.Rente => Karriere.Einstellung.Rente, Karrierestand.Halbrente => Karriere.Einstellung.Halbrente, _ => n.Ruhiger ? Karriere.Einstellung.Ruhiger : Karriere.Einstellung.VollDabei };

    /// <summary>Seine Eigenschaften mit den deutschen Namen aus den Daten, klein geschrieben.</summary>
    private HashSet<string> Zuege(int wer) { if (!_zuege.TryGetValue(wer, out var z)) _zuege[wer] = z = K.Bestand[wer].Kletterer.Eigenschaften.Select(e => K.Kern.Eigenschaften[e].NameInDaten.ToLowerInvariant()).ToHashSet(StringComparer.Ordinal); return z; }
    private bool LebtVomKlettern(int wer) => K.Geld.Beruf(wer) == Geld.Berufe.Profi;
    public int Lust(int wer) => _name.Finde(wer) is not { } n ? 0 : L.Punkte(Zuege(wer), K.Planung.Bedeutung(wer), K.Bestand.Alter(wer), K.Leute.Dauerschaeden(wer).Count, n.ToteFreunde, LebtVomKlettern(wer));

    // ---- Er fragt sich, ob er noch will (P289) -------------------------------------------------------------------------------------------------------------------

    private void FragtSich(int wer, string grund)
    {
        // Der Spieler entscheidet selbst, wie viel er will (P287)
        if (wer == K.Spieler || !K.Bestand.Lebt(wer) || _name.Finde(wer) is not { } n || n.Stand == Karrierestand.Rente) return; var neu = Lustregeln.Ergebnis(Lust(wer));
        // Von allein geht es immer nur weiter nach unten
        if (neu <= Einstellung(wer)) return; _warum[wer] = grund; if (neu == Karriere.Einstellung.Ruhiger)
        {
            n.Ruhiger = true; K.Planung.PlaneNeu(wer); if (EngerFreund(wer)) FrageMit("ruhiger", Ruhmtexte.Von("karriere_ruhm.frage_ruhiger_" + grund, ("wer", NameVon(wer)), ("alter", K.Bestand.Alter(wer)), ("kinder", K.Beziehungen.Kinder(wer))), new[] { "verstehen", "ueberreden", "aufziehen" }, "verstehen", "verstehen", 14, wer); return;
        }
        if (neu == Karriere.Einstellung.Rente && !K.Leute.HoertNichtAuf(wer)) GehtInRente(wer); else if (n.Stand == Karrierestand.Aktiv) WillHalbrente(wer);
    }

    /// <summary>Lebt die Familie davon, dass er klettert, sucht er zuerst eine Stelle. Bis er sie hat, wird er nur ruhiger (P270).</summary>
    private void WillHalbrente(int wer)
    {
        var n = _name[wer]; if (n.Stand != Karrierestand.Aktiv) return; if (!K.Geld.FamilieLebtVomKlettern(wer)) { Wechsle(wer, Karrierestand.Halbrente); return; }
        bool schon = n.WillHalb; (n.Ruhiger, n.WillHalb) = (true, true); K.Geld.SuchtStelle(wer); if (!schon) K.Planung.PlaneNeu(wer);
    }
    public void FindetKeinenTraum(int wer) { if (wer != K.Spieler && K.Bestand.Lebt(wer) && _name.Finde(wer) is not null) { _warum[wer] = "kein_traum"; WillHalbrente(wer); } }
    /// <summary>Kommt das Geld jetzt von woanders, macht er ernst.</summary>
    private void NachDemBeruf(int wer) { if (wer != K.Spieler && K.Bestand.Lebt(wer) && _name.Finde(wer) is { WillHalb: true, Stand: Karrierestand.Aktiv } && !K.Geld.FamilieLebtVomKlettern(wer)) Wechsle(wer, Karrierestand.Halbrente); }

    /// <summary>Was er angefangen hat, bringt er vorher noch zu Ende (P291).</summary>
    private void GehtInRente(int wer) { if (K.Fahrten.Von(wer).Count == 0) { Wechsle(wer, Karrierestand.Rente); return; } if (_name[wer].GehtBald) return; _name[wer].GehtBald = true; Melde(new WillAufhoeren(wer)); }
    private void HoertJetztAuf(int wer) { if (_name.Finde(wer) is { GehtBald: true } && K.Bestand.Lebt(wer) && K.Fahrten.Von(wer).Count == 0) Wechsle(wer, Karrierestand.Rente); }
    public bool PlantNochNeues(int wer) => _name.Finde(wer) is not { } n || n.Stand != Karrierestand.Rente && !n.GehtBald;

    /// <summary>In Halbrente schafft der Körper irgendwann auch die kleineren Ziele nicht mehr (P291). ANNAHME: wenn Ausdauer und Kraft beide unter 2 liegen.</summary>
    private void KoerperReichtNicht(int wer) { if (wer != K.Spieler && Stand(wer) == Karrierestand.Halbrente && !K.Leute.HoertNichtAuf(wer) && K.Leute.Koennen(wer, Faehigkeit.Ausdauer) < L.KoerperAb && K.Leute.Koennen(wer, Faehigkeit.Kraft) < L.KoerperAb) GehtInRente(wer); }

    private void Wechsle(int wer, Karrierestand neu)
    {
        var n = _name[wer]; if (n.Stand == neu) return; var alt = n.Stand; (n.Stand, n.GehtBald, n.WillHalb) = (neu, false, false); if (neu == Karrierestand.Aktiv) (n.Ruhiger, n.Gescheitert) = (false, 0);
        if (neu == Karrierestand.Halbrente) { n.Traumberg = K.Planung.Lebenstraum(wer) is { Berg.Length: > 0 } t ? _id[t.Berg] : 0; _halbrente.Add(wer); } else _halbrente.Remove(wer);
        // Wer ganz aufhört, klettert nicht mehr. Das steht dann auch bei seinen Eigenschaften (P213)
        if (neu == Karrierestand.Rente && K.Kern.Eigenschaften.Finde("NO_CLIMBING") is { } nie && !K.Bestand[wer].Kletterer.Hat(nie)) { K.Bestand[wer].Kletterer.Eigenschaften.Add(nie.Nr); _zuege.Remove(wer); }
        Melde(new KarriereGeaendert(wer, alt, neu));
        Melden(neu == Karrierestand.Aktiv ? Newsart.Comeback : Newsart.Aufgehoert, Ruhmtexte.Von(neu switch { Karrierestand.Aktiv => "karriere_ruhm.news_comeback", Karrierestand.Halbrente => _warum.GetValueOrDefault(wer) is { Length: > 0 } warum ? "karriere_ruhm.news_halbrente_" + warum : "karriere_ruhm.news_halbrente", _ => "karriere_ruhm.news_rente" }, ("wer", NameVon(wer)), ("alter", K.Bestand.Alter(wer)), ("kinder", K.Beziehungen.Kinder(wer)), ("grund", _warum.GetValueOrDefault(wer, ""))), "", new[] { wer }, AnsehenOderEhrung(wer), true); if (neu != Karrierestand.Aktiv || alt != Karrierestand.Aktiv) _warum.Remove(wer);
        if (wer != K.Spieler) K.Planung.PlaneNeu(wer);
    }

    /// <summary>Ein Toter am Berg trifft seine engen Freunde und festen Partner. Wer ängstlich, vorsichtig oder leicht entmutigt ist, fragt sich das auch nach anderen schlimmen Erlebnissen (P248).</summary>
    private void TrifftDieFreunde(Gestorben m)
    {
        _halbrente.Remove(m.Wer); _warum.Remove(m.Wer); if (m.Art is not (Todesart.AmBerg or Todesart.Verschollen)) return; var dabei = K.Fahrten.Laufende(m.Wer)?.Leute ?? Array.Empty<int>();
        // Wen der Tote kannte, ist da manchmal schon vergessen. Dann wird einmal nachgesehen, wer ihn kannte
        var kannten = K.Beziehungen.Bekannte(m.Wer) is { Count: > 0 } l ? l : K.Bestand.Lebende.Select(p => p.Nummer).Where(w => K.Beziehungen.Kennt(w, m.Wer)).ToArray();
        foreach (int w in kannten.Concat(TourenIndex(m.Wer).SelectMany(i => _touren[i].Oben.Concat(_touren[i].Dabei))).Concat(dabei).Distinct().Order().ToArray())
        {
            if (w == m.Wer || !K.Bestand.Lebt(w) || _name.Finde(w) is not { } n) continue;
            if (K.Beziehungen.Kennt(w, m.Wer) && K.Beziehungen.Sympathie(w, m.Wer) >= _eng || K.Leute.PartnerAmAnfang(w) == m.Wer) { n.ToteFreunde++; FragtSich(w, "toter"); }
            else if (dabei.Contains(w) && (Zart(w) || Zuege(w).Contains("mitfühlend"))) FragtSich(w, "toter");
        }
    }
    private bool Zart(int wer) => Zuege(wer) is var z && (z.Contains("ängstlich") || z.Contains("vorsichtig") || z.Contains("leicht entmutigt"));

    /// <summary>Nach jeder Tour: Ging es zum Traum und wieder nicht, oder war es schlimm?</summary>
    private void NachDerTour(Fahrt f, int[] oben, bool drama)
    {
        foreach (int w in f.Leute)
        {
            if (w == K.Spieler || !K.Bestand.Lebt(w) || _name.Finde(w) is not { } n) continue; bool fragt = drama && Zart(w);
            if (oben.Contains(w)) n.Gescheitert = 0;
            else if (K.Planung.Lebenstraum(w)?.Berg == f.Ziel)
            {
                // Sture geben nie auf, Ungeduldige und leicht Entmutigte fragen sich das schon nach der zweiten Reise (P216)
                int nach = L.NachReisen(Zuege(w)); n.Gescheitert++; if (nach > 0 && n.Gescheitert % nach == 0) fragt = true;
            }
            if (fragt) FragtSich(w, "gescheitert");
        }
    }

    // ---- Comeback (P296) ---------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Ein Rivale ist, gegen wen er schon oft genug verloren hat (P130). Zwei Wetteifernde messen sich auch so.</summary>
    private bool Rivale(int wer, int anderer) => K.Beziehungen.Rivalen(wer).Contains(anderer) || Zuege(wer).Contains("wetteifernd") && Zuege(anderer).Contains("wetteifernd");
    private void TraumbergFrei(Func<string, bool> gehtJetzt) { foreach (int w in _halbrente.ToArray()) if (_name[w].Traumberg is > 0 and var t && gehtJetzt(_id[t])) KommtZurueck(w, _id[t]); }

    /// <summary>Er kommt nur, wenn er noch Feuer hat und sein Körper das Ziel noch schafft. ANNAHME für den Körper: höchstens so weit unter der leichtesten Route wie jeder andere, und Höhe 5 ab 7.000 m.</summary>
    private void KommtZurueck(int wer, string ziel)
    {
        if (wer == K.Spieler || Stand(wer) != Karrierestand.Halbrente || !K.Bestand.Lebt(wer) || L.Feuer(Zuege(wer), K.Planung.Bedeutung(wer)) < L.FeuerAb || K.Regeln.Berge.Finde(ziel) is not { } berg) return;
        if (berg.Hoehe >= 7000 && K.Leute.Koennen(wer, Faehigkeit.Hoehe) < 5 || K.Leute.Koennen(wer, Faehigkeit.Ausdauer) < 4) return; double fels = K.Leute.Koennen(wer, Faehigkeit.Fels) + 1, eis = K.Leute.Koennen(wer, Faehigkeit.Eis) + 1;
        var routen = K.Fern.Routen(ziel).Where(r => r.Bekannt).ToArray(); if (routen.Length > 0 && routen.All(r => r.Fels > fels || r.Eis > eis)) return; WillZurueck(wer, ziel);
    }

    // ---- Was er in Halbrente noch vorhat (P290) ----------------------------------------------------------------------------------------------------------------------------

    public int? ZielInHalbrente(int wer, int schon = 0) => Stand(wer) != Karrierestand.Halbrente ? null
        : L.HalbrenteZiel(Zuege(wer), LebtVomKlettern(wer), K.Bestand[wer].Kletterer[Faehigkeit.Fuehrung] >= L.LeitenAb, i => Fest("halbrente", wer * 1000 + schon, new DateOnly(1963, 1, 1).AddDays(i)));
}

/// <summary>Die Zahlen aus daten/ruhiger_werden.json (P289 bis P291, P296).</summary>
public sealed class Lustregeln
{
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Datenbestand, Lustregeln> Schon = new();
    public static Lustregeln Von(Datenbestand d) => Schon.GetValue(d, x => new Lustregeln(x));
    private readonly JsonElement _d; private readonly (int Ab, int Punkte)[] _alter; private readonly Dictionary<string, int> _zuege; private readonly int _start, _schaden, _toter, _hoechstens, _davonLeben;
    private readonly (int Nr, string[] Mag, string[] Charakter, int Schritte, bool Gross, bool Verkauft)[] _ziele; private readonly int? _stur; private readonly int _normal, _ungeduldig; private readonly double _malEhrgeiz, _malOhne, _malVerkauft;
    public int FeuerAb { get; } public double KoerperAb { get; } public int LeitenAb { get; }

    private Lustregeln(Datenbestand daten)
    {
        _d = daten["ruhiger_werden"]; int I(JsonElement e, string n) => e.GetProperty(n).GetInt32(); (_start, _schaden, _toter, _hoechstens, _davonLeben) = (I(_d, "start"), I(_d, "je_bleibender_schaden"), I(_d, "je_toter_freund"), I(_d, "hoechstens_je"), I(_d, "muss_davon_leben"));
        _alter = _d.GetProperty("alter").EnumerateObject().Select(p => (int.Parse(p.Name, System.Globalization.CultureInfo.InvariantCulture), p.Value.GetInt32())).OrderBy(x => x.Item1).ToArray(); _zuege = _d.GetProperty("eigenschaften").EnumerateObject().ToDictionary(p => p.Name, p => p.Value.GetInt32(), StringComparer.Ordinal);
        FeuerAb = I(_d.GetProperty("comeback"), "feuer_ab"); var e = daten["ruhm"].GetProperty("karriereende"); (KoerperAb, LeitenAb) = (e.GetProperty("koerper_ab").GetDouble(), I(e, "leiten_ab"));
        var h = _d.GetProperty("halbrente_ziele"); int[] Liste(string n) => h.GetProperty(n).EnumerateArray().Select(x => x.GetInt32()).ToArray(); var gross = Liste("gross"); var verkauft = Liste("verkauft_sich"); var mal = h.GetProperty("mal");
        (_malEhrgeiz, _malOhne, _malVerkauft) = (mal.GetProperty("gross_und_ehrgeizig_oder_wetteifernd").GetDouble(), mal.GetProperty("gross_und_ohne_ehrgeiz").GetDouble(), mal.GetProperty("verkauft_sich_und_er_lebt_davon").GetDouble());
        var ziele = daten["ziele"].GetProperty("ziele").EnumerateArray().ToDictionary(z => z.GetProperty("nr").GetInt32());
        _ziele = gross.Concat(Liste("kleiner")).Select(nr => (nr, ziele[nr].GetProperty("mag").EnumerateArray().Select(x => "mag " + x.GetString()!.ToLowerInvariant()).ToArray(), ziele[nr].GetProperty("charakter").EnumerateArray().Select(x => x.GetString()!.ToLowerInvariant()).ToArray(),
            ziele[nr].TryGetProperty("schwere", out var s) && s.ValueKind == JsonValueKind.Object && s.TryGetProperty("schritte", out var st) ? st.GetInt32() : 1, gross.Contains(nr), verkauft.Contains(nr))).ToArray();
        var auf = daten["ziele"].GetProperty("aufgeben").GetProperty("fragt_sich_nach_so_vielen_gescheiterten_reisen"); (_normal, _ungeduldig, _stur) = (I(auf, "normal"), I(auf, "ungeduldig oder leicht entmutigt"), auf.GetProperty("stur").ValueKind == JsonValueKind.Number ? I(auf, "stur") : null);
    }

    private int Charakter(IReadOnlySet<string> z) => _zuege.Sum(p => z.Contains(p.Key) ? p.Value : 0);
    private int Wichtig(Bedeutung b) => _d.GetProperty("bedeutung").GetProperty(b switch { Bedeutung.Lebensinhalt => "lebensinhalt", Bedeutung.SehrWichtig => "sehr_wichtig", _ => "hobby" }).GetInt32();
    public int Feuer(IReadOnlySet<string> zuege, Bedeutung b) => _start + Wichtig(b) + Charakter(zuege);
    public int Punkte(IReadOnlySet<string> zuege, Bedeutung b, int alter, int schaeden, int tote, bool lebtDavon) => Feuer(zuege, b) + _alter.LastOrDefault(a => alter >= a.Ab).Punkte + Math.Max(_hoechstens, schaeden * _schaden) + Math.Max(_hoechstens, tote * _toter) + (lebtDavon ? _davonLeben : 0);
    public static Einstellung Ergebnis(int punkte) => punkte >= 0 ? Einstellung.VollDabei : punkte >= -2 ? Einstellung.Ruhiger : punkte >= -5 ? Einstellung.Halbrente : Einstellung.Rente;
    /// <summary>Nach so vielen gescheiterten Reisen zum Traum fragt er sich, ob er noch will. 0 heißt nie.</summary>
    public int NachReisen(IReadOnlySet<string> z) => z.Contains("stur") ? _stur ?? 0 : z.Contains("ungeduldig") || z.Contains("leicht entmutigt") ? _ungeduldig : _normal;

    /// <summary>Ein Ziel für die Halbrente, gewürfelt unter den fünf, die am besten passen, wie in ruhiger_probe.py.</summary>
    /// <param name="wurf">Eine feste Zahl von 0 bis 1 für jede Stelle.</param>
    public int? HalbrenteZiel(IReadOnlySet<string> z, bool lebtDavon, bool darfLeiten, Func<int, double> wurf)
    {
        bool ehrgeiz = z.Contains("ehrgeizig") || z.Contains("wetteifernd"), ohne = z.Contains("ohne ehrgeiz"); int hoechstens = ehrgeiz ? 6 : ohne ? 3 : 5; var l = new List<(double W, double R, int Nr)>();
        foreach (var x in _ziele)
        {
            if (x.Nr is >= 160 and <= 165 && !darfLeiten || x.Schritte > hoechstens) continue;
            double w = Math.Pow(2, x.Mag.Count(z.Contains)) * Math.Pow(1.4, x.Charakter.Count(z.Contains)) * (x.Gross && ehrgeiz ? _malEhrgeiz : 1) * (x.Gross && ohne ? _malOhne : 1) * (x.Verkauft && lebtDavon ? _malVerkauft : 1); l.Add((w, wurf(x.Nr), x.Nr));
        }
        var beste = l.OrderByDescending(x => x.W).ThenByDescending(x => x.R).Take(5).ToArray(); if (beste.Length == 0) return null; double r = wurf(0) * beste.Sum(x => x.W); foreach (var x in beste) if ((r -= x.W) < 0) return x.Nr; return beste[^1].Nr;
    }
}
