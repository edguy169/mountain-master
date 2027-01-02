using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using Bergereignis = MountainMaster.Kern.Entscheiden.Bergereignis;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.AndereTeams;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Szenen;

/// <summary>
/// Macht aus dem Verlauf einer Tour eine Folge von Szenen (S5.1, P36, P39, P167, P325). Die Tour läuft im Hintergrund Stelle für Stelle durch. Eine Szene kommt, wenn etwas passiert, wenn es wirklich etwas zu entscheiden gibt oder an einem Ort, der zählt.
/// Alles andere steht in höchstens einem Satz in der nächsten Szene oder fällt weg. An der Tour ändert das nichts: Dieselben Entscheidungen führen mit und ohne Szenen zum selben Ende.
/// So wird sie benutzt: <see cref="Weiter"/> gibt die nächste Szene. Hat sie eine Auswahl, kommt zuerst <see cref="Waehle"/>. Gibt Weiter nichts mehr, ist die Tour zu Ende, und <see cref="Bericht"/> steht bereit.
/// </summary>
public sealed partial class Szenenfolge
{
    private readonly Spielkern _k; private readonly Bergtour _t; private readonly Szenenregeln _r; private readonly Beobachter _b;
    public Erzaehler Erzaehler { get; }
    /// <summary>Das Tagebuch: alle Szenen dieser Tour der Reihe nach, auch die, die der Kletterer allein erledigt hat.</summary>
    public List<Szene> Tagebuch { get; } = new();
    /// <summary>Die Szene, die gerade zu sehen ist.</summary>
    public Szene? Offen { get; private set; }
    public bool ZuEnde { get; private set; }
    /// <summary>Was der Kletterer ohne den Spieler entschieden hat, und warum.</summary>
    public List<Alleingang> Alleingaenge { get; } = new();
    public Bergtour Tour => _t;

    private readonly List<Satz> _wartet = new();                                    // Sätze für die nächste Szene
    private readonly Dictionary<string, double> _zuletzt = new(StringComparer.Ordinal);     // wann etwas zuletzt erzählt wurde, in Stunden seit dem Losgehen
    private (Was Was, double Gefahr, int Wert, bool Ab)? _wahl;                     // was der Spieler zuletzt an einer schweren Stelle wollte
    private readonly HashSet<int> _besucht = new();                                 // Hütten, Lager und Gipfel, an denen er schon gefragt wurde
    private bool _selbstGewaehlt;

    public Szenenfolge(Spielkern kern, Bergtour tour, Szenenregeln regeln, Bergnamen namen, int spieler)
    {
        (_k, _t, _r) = (kern, tour, regeln); Erzaehler = new Erzaehler(kern, regeln, namen, spieler, tour.Verlauf.Teilnehmer.Select(t => t.Kletterer)) { KannVerlieren = KannVerlieren, Mit = Dabei, Lager = feld => tour.Verlauf.Expedition && kern.Expedition is { } x && x.Lager.FindIndex(l => l.Feld == feld) is >= 0 and var nr ? nr : null }; _b = new Beobachter(kern, tour, regeln, spieler);
    }

    /// <summary>Wie der Spieler die Tour spielen will (P36). Umschalten geht jederzeit, auch mitten in der Tour.</summary>
    public Spielweise Spielweise { get => _t.Spielweise; set => _t.Spielweise = value; }

    /// <summary>Hier hält die Tour an, ohne dass es eine Szene gibt. Nur auf den festen Touren der Kindheit, dort ist dann eine Lektion dran (WM-KIND).</summary>
    public Func<Berggruppe, bool>? Halt { get; set; }

    // ---- Ablauf -------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Weiter bis zur nächsten Szene. null heißt, die Tour ist zu Ende.</summary>
    public Szene? Weiter()
    {
        if (Offen is { Gewaehlt: null } o && o.Wahlen.Any(w => w.Geht)) throw new InvalidOperationException("Diese Szene wartet auf eine Wahl"); Offen = null;
        while (!ZuEnde)
        {
            Hilft(); if (_b.Gruppe is not { } g) { Schluss(); break; }
            if (Halt is not null && !Gefragt && Halt(g)) { Hole(); return null; }
            bool erste = Tagebuch.Count == 0 && !Gefragt && !_b.Begonnen; if (erste) Hole();                         // der Aufbruch
            if (!Gefragt && !Vorbei(g)) Tritt();
            bool passiert = _wartet.Any(s => _r.IstSzene(s.Kennung)); var bis = g.Jetzt; int feld = g.Feld; if (!Gefragt && passiert && !Vorbei(g) && g.NeuEntscheiden) Tritt();      // sie reden gleich darüber, das gehört in dieselbe Szene
            // Nach einem Beben sind vielleicht erst andere Teams dran. Bis die eigene Frage kommt, bleibt der Satz stehen, sonst stünde sie allein da
            for (int n = 0; n < 500 && !Gefragt && !Vorbei(g) && g.NeuEntscheiden && g.Beben is not null && _wartet.Any(s => s.Kennung is "berg.beben" or "berg.beben_stark"); n++) Tritt();
            if (_b.Gruppe is not { } jetzt) { Schluss(); break; } g = jetzt; bool ende = Vorbei(g); var f = _t.Frage; var not = _t.Notfrage; int? wie = null; if (not is not null && Spielweise == Spielweise.Ueberspringen) { _t.AntworteNotfall(not.Rat); not = null; } var team = Teamfrage; if (team is not null && Spielweise == Spielweise.Ueberspringen) { _k.Gemeinschaft!.AntworteSelbst(); Hole(); team = null; }
            if (f is not null && Spielweise == Spielweise.Ueberspringen) wie = f.Rat.Nr; else if (f is not null) wie = Nebensache(f);
            passiert = _wartet.Any(s => _r.IstSzene(s.Kennung)); bool gefragt = f is not null && wie is null || not is not null || team is not null, zeigen = Spielweise switch { Spielweise.Selbst => true, Spielweise.BeiGefahr => gefragt || ende, _ => false };
            if (gefragt || passiert || ende || Tagebuch.Count == 0)
            {
                // Sind sie inzwischen schon weiter, gehört das in die nächste Szene
                var spaeter = gefragt || ende || !passiert || g.Jetzt <= bis ? null : _wartet.Where(x => x.Zeit > bis).ToList(); if (spaeter is not null && spaeter.Count < _wartet.Count) _wartet.RemoveAll(spaeter.Contains); else spaeter = null;
                var s = Baue(g, gefragt && team is null ? f : null, not, team, ende, !zeigen, spaeter is null ? null : (bis, feld)); Tagebuch.Add(s); if (spaeter is not null) _wartet.AddRange(spaeter); if (ende) Schluss(); if (zeigen) return Offen = s;
            }
            else if (wie is { } nr) { _selbstGewaehlt = Spielweise == Spielweise.Selbst; Antworte(nr); }
        }
        return null;
    }

    /// <summary>Der Spieler nimmt einen Knopf der offenen Szene. Was daraus wird, steht am Anfang der nächsten.</summary>
    /// <param name="knopf">Stelle in <see cref="Szene.Wahlen"/>.</param>
    public void Waehle(int knopf)
    {
        if (Offen is not { Gewaehlt: null } s) throw new InvalidOperationException("Es ist nichts zu wählen"); if (knopf < 0 || knopf >= s.Wahlen.Count || !s.Wahlen[knopf].Geht) throw new ArgumentOutOfRangeException(nameof(knopf));
        // Nach dem Laden stellt die Tour dieselbe Frage noch einmal
        if (s.Wahlen[knopf].Ja is { } ja) { if (Teamfrage is null) throw new InvalidOperationException("Es hat niemand gefragt"); s.Gewaehlt = knopf; AntworteTeam(ja); return; }
        if (s.Wahlen[knopf].Hilfe is not null)
        {
            if (_t.Notfrage is null) _t.Schritt(); if (_t.Notfrage is not { } n) throw new InvalidOperationException("Die Tour hat keine Frage mehr"); s.Gewaehlt = knopf; _wahl = null; _t.AntworteNotfall(s.Wahlen[knopf].Nr); Hole(); return;
        }
        if (_t.Frage is null) { _t.Schritt(); if (_t.Frage is null) throw new InvalidOperationException("Die Tour hat keine Frage mehr"); }
        s.Gewaehlt = knopf; var f = _t.Frage!; int nr = s.Wahlen[knopf].Nr; var m = f.Moeglich[nr]; var st = f.Gruppe.Naechste;
        if (f.Lage is Lagenart.NeueStelle or Lagenart.Abstieg or Lagenart.Gescheitert or Lagenart.Gipfel or Lagenart.Wetter or Lagenart.Koerper) _wahl = Geht(m.Art) ? (m.Art, f.Gefahr[nr], st.Wert, f.Gruppe.Abwaerts) : null;
        // Ging er weiter, obwohl ihm selbst oder einem anderen nicht wohl dabei war, kann sich später zeigen, wer recht hatte
        if (Geht(m.Art) && !f.Gruppe.Abwaerts && f.Gruppe.Lebende.Any() && (f.Wuensche.Where(w => w.Will.Nr < f.Moeglich.Count && !Geht(f.Moeglich[w.Will.Nr].Art)).Select(w => (int?)w.Wer.Nummer).FirstOrDefault() ?? (s.Wahlen[knopf].Meinung == "entscheiden.meinung_zu_gefaehrlich" ? Erzaehler.Spieler : null)) is { } warnte) Erzaehler.Gedaechtnis.Merke("gewarnt", warnte, Stunde(f.Gruppe.Jetzt));
        _selbstGewaehlt = true; Antworte(nr);
    }
    private static double Stunde(DateTime z) => DateOnly.FromDateTime(z).DayNumber * 24 + z.TimeOfDay.TotalHours;

    /// <summary>Später zeigt sich, ob die Warnung stimmte und ob das Umkehren richtig war (TEXTLISTE Teil C und D). Höchstens einmal je Tour, und nie, wenn jemand tot ist. ANNAHME: Eine Warnung gilt zwölf Stunden, nach dem Umkehren zählt das Wetter des nächsten Tages. Nur für die Texte.</summary>
    private void Rueckblick(Berggruppe g, string kennung, object? grund)
    {
        var war = Erzaehler.Gedaechtnis; double jetzt = Stunde(g.Jetzt); if (kennung == "berg.umkehr") war.Merke("umgekehrt", null, jetzt); if (war.Verlust) return; bool Seit(string was, double h, out int wer) { var x = war.Letztes(was); wer = x?.Wer ?? 0; return x is { } y && jetzt - y.Wann >= 0 && jetzt - y.Wann <= h; }
        if (Seit("gewarnt", 12, out int warnte))
        {
            bool schlecht = kennung is "berg.sturz" or "berg.sturz_gehalten" or "berg.verletzt_leicht" or "berg.verletzt_schwer" or "berg.stein_trifft" or "berg.eis_trifft" or "berg.lawine_trifft" or "berg.gescheitert_wieder", gut = kennung is "berg.gipfel" or "berg.route_zu_ende" or "berg.stelle_geschafft"; if ((schlecht || gut) && war.Erstmals("warnung")) MerkeJetzt(g, "berg.warnung_uebergangen", null, null, false, false, ("folge", schlecht ? "schlecht" : "gut"), ("um_wen", warnte));
            if (kennung == "berg.umkehr" && warnte != Erzaehler.Spieler && g.Lebende.Any(l => l.Nummer == warnte && l.Koerper.EntscheidetMit) && war.Erstmals("recht")) MerkeJetzt(g, "berg.recht_behalten", warnte, null, false, false, ("grund", grund));
        }
        if (kennung is "berg.sturm" or "berg.gewitter" or "berg.schneefall" && g.Abwaerts && Seit("umgekehrt", 24, out _) && war.Erstmals("umkehr_richtig")) MerkeJetzt(g, "berg.umkehr_war_richtig", null, null, false, false, ("grund", "wetter"));
    }

    /// <summary>Am Berg hat sich geändert, wie es weiterginge, etwa wer vorsteigt. Die offene Karte behält ihren Text und bekommt die neuen Möglichkeiten (FIX-15 B).</summary>
    internal void NeueWahlen()
    {
        if (Offen is not { Gewaehlt: null } s) return; if (_t.Frage is not { } f) { Offen = null; Hole(); return; } s.Wahlen = Knoepfe(f.Gruppe, f); s.BisZiel = BisZiel(f.Gruppe, f);
    }

    /// <summary>Der Spieler bricht den Einsatz ab. Das geht in jedem Schritt, auch wenn gerade keine Frage offen ist (RETTUNG Punkt 4). Falsch, wenn keiner läuft.</summary>
    public bool BrichEinsatzAb() { if (ZuEnde || !_t.BrichEinsatzAb()) return false; Offen = null; _wahl = null; Hole(); return true; }

    /// <summary>Alles auf einmal bis zum Ende, wie beim Überspringen. Offene Fragen beantwortet der Kletterer.</summary>
    public void BisZumEnde() { if (Offen is { Gewaehlt: null } s && s.Wahlen.Any(w => w.Geht)) { int nr = s.Wahlen.ToList().FindIndex(w => w.Rat); Waehle(nr >= 0 ? nr : s.Wahlen.ToList().FindIndex(w => w.Geht)); } Spielweise = Spielweise.Ueberspringen; while (Weiter() is not null) { } }

    private bool Vorbei(Berggruppe g) => g.Hilfsgang is not { Von: >= 0 } && !g.Dort && g.Stand != Gruppenstand.Unterwegs || !Lebt(g); private bool Lebt(Berggruppe g) { foreach (var l in g.Leute) if (l.Nummer == Erzaehler.Spieler) return l.Lebt; return false; }
    /// <summary>Wartet die Tour auf eine Antwort, am Berg oder im Notfall?</summary>
    /// <summary>Was sie gerade dabeihaben und ob sie eben erst aufgestanden sind, damit kein Satz von einem Seil redet, das keiner hat (FIX-13, Fund 100).</summary>
    private IReadOnlyCollection<string> Dabei(DateOnly tag, double uhr)
    {
        var l = new List<string>(4) { "kocher" }; if (_b.Gruppe is not { } g) return l; if (g.Lebende.Any(x => x.Geher.Ausstattung.Hat(Bewegung.Teil.Seil))) l.Add("seil"); if (g.Zelt) l.Add("zelt"); l.Add("handschuhe");
        double jetzt = tag.DayNumber * 24 + uhr; if (_t.Verlauf.Rasten.Count > 0 && _t.Verlauf.Rasten[^1] is var r && r.Leute.Contains(Erzaehler.Spieler) && jetzt - (r.Bis.DayNumber * 24 + r.BisUhr) is >= -1 and <= 1.5 && (r.Bis.DayNumber - r.Von.DayNumber) * 24 + r.BisUhr - r.VonUhr >= 4) l.Add("geschlafen"); return l;
    }
    private bool Gefragt => _t.Frage is not null || _t.Notfrage is not null || Teamfrage is not null;
    /// <summary>Ein anderes Team will etwas vom Spieler: zusammen gehen oder Hilfe (S4.6).</summary>
    private Teamfrage? Teamfrage => _k.Gemeinschaft is { Frage: { } f } && ReferenceEquals(_k.Bergtour, _t) && _b.Dabei(f.Gruppe) ? f : null;
    private void AntworteTeam(bool ja) { _k.Gemeinschaft!.Antworte(ja); Hole(); }
    /// <summary>Ein Schritt am Berg. Sind auch andere Teams da, ist der dran, dessen Uhr am weitesten zurück ist (S4.6).</summary>
    private void Tritt()
    {
        bool geht = _k.Gemeinschaft is not null && ReferenceEquals(_k.Bergtour, _t) ? _k.SchrittAmBerg() : _t.Schritt(); Hole(); Hilft();
        // Steht die Tour, ohne zu Ende zu sein oder etwas zu fragen, wartet sie auf etwas, das hier noch niemand kennt. Dann lieber eine klare Meldung als ein Spiel, das hängt
        _steht = geht || _t.Fertig || Gefragt ? 0 : _steht + 1; if (_steht > 100) throw new InvalidOperationException("Die Tour wartet auf eine Antwort, die die Szenen nicht kennen");
    }
    private int _steht;
    /// <summary>Hilft der Spieler einer Gruppe eines anderen Teams, geht er mit ihr, bis sie unten ist (P116, S4.6). So lange läuft die Zeit am Berg weiter, danach gehört er wieder zu seiner eigenen Tour.</summary>
    private void Hilft()
    {
        if (_k.Gemeinschaft is not { } m || !ReferenceEquals(_k.Bergtour, _t)) return; int n = 0;
        while (!Gefragt && m.Zusammen.Any(v => v.Hilft && v.Gaeste.Any(l => l.Nummer == Erzaehler.Spieler)) && n++ < 200_000 && _k.SchrittAmBerg()) { } if (n > 0) Hole();
    }
    private void Antworte(int nr) { _t.Antworte(nr); Hole(); }

    /// <summary>Für den Spieler ist die Tour vorbei. Sind andere noch unterwegs, rechnet sie im Hintergrund zu Ende.</summary>
    private void Schluss()
    {
        ZuEnde = true; if (_t.Fertig) return; if (_t.Frage is { } f) _t.Antworte(f.Rat.Nr); if (_t.Notfrage is { } n) _t.AntworteNotfall(n.Rat); if (Teamfrage is { } tf) _k.Gemeinschaft!.Antworte(tf.Art is Teamfragenart.Vorbei or Teamfragenart.Vorlassen or Teamfragenart.Steine && tf.Seil); var vorher = _t.Spielweise; _t.Spielweise = Spielweise.Ueberspringen; _t.Laufe(); _t.Spielweise = vorher; _t.Ereignisse.Clear(); _t.Meldungen.Clear(); _t.Notmeldungen.Clear();
    }

    // ---- Merken, was passiert ist --------------------------------------------------------------------------------------------------------------------

    private double Stunden(DateTime t) => (t - _t.Verlauf.Beginn.ToDateTime(TimeOnly.MinValue)).TotalHours;

    /// <summary>Holt ab, was seit dem letzten Mal passiert ist. Darf auch mitten in einem Schritt kommen, etwa beim Speichern nach jeder Entscheidung.</summary>
    internal void Hole()
    {
        if (ZuEnde) return; var g = _b.Gruppe; var neu = _b.Schau(); if (g is not null) foreach (var x in neu) Merke(g, x);
        if (g is not null) foreach (var m in _t.Notmeldungen) Merke(g, m); _t.Notmeldungen.Clear();
        _warenDa = _b.Gruppe?.Lebende.Count() ?? 0;
        foreach (var b in _b.Beraten) { if (_selbstGewaehlt) { _selbstGewaehlt = false; continue; } if (Grund(b) is { } a) Alleingaenge.Add(a); } _b.Beraten.Clear();
    }

    /// <summary>So viele waren sie vor dem letzten Schritt. Wo gerade jemand stirbt, zählt er noch mit.</summary>
    private int _warenDa;

    private void Merke(Berggruppe g, Beobachtung x, bool muss = false, bool gesprochen = false)
    {
        var e = x.E; string k = e.Kennung; var wer = e.Beteiligte.Count > 0 ? e.Beteiligte[0] : (int?)null; string schluessel = e.Art.Gruppe is Ereignisgruppe.Koerper or Ereignisgruppe.Kopf or Ereignisgruppe.Entscheidung && wer is not null ? k + "|" + wer : k == "berg.gelaende_neu" ? k + "|" + _k.Gelaende!.Baustein[e.Feld] : k;
        Erzaehler.Gedaechtnis.Merke(e); Rueckblick(g, k, e.Angaben?.GetValueOrDefault("grund"));
        // Mit dem eigenen Tod endet das Tagebuch. Was die anderen danach tun, erfährt niemand mehr (FIX-14, Fund 40)
        if (g.Leute.FirstOrDefault(l => l.Nummer == Erzaehler.Spieler) is { Lebt: false } && (!e.Beteiligte.Contains(Erzaehler.Spieler) || k is "berg.abschied" or "berg.trauert") && k is not ("berg.absturz_seilschaft" or "berg.seilschaft_tot")) return;
        // Ist jemand tot, zurückgelassen oder verschollen, gibt es keine heiteren Augenblicke mehr (Fund 37)
        if (_r.Heiter(k) && Erzaehler.Gedaechtnis.Verlust) return;
        double t = Stunden(e.Tag.ToDateTime(TimeOnly.MinValue).AddHours(e.Uhr)); if (_zuletzt.TryGetValue(schluessel, out double vor) && !muss && (_r.Einmal(k) || t - vor < _r.Pause(k))) return;
        // Wer noch nie vorkam, streitet nicht (FIX-14, Fund 45)
        if (k is "berg.uneinig" or "berg.streit" or "berg.murrt" or "berg.widerspricht" && e.Beteiligte.Any(p => !Erzaehler.Leute.Contains(p))) return;
        foreach (int p in e.Beteiligte) Erzaehler.Kommt(p); int da = g.Lebende.Count(), zahl = e.Art.Gruppe == Ereignisgruppe.Not ? Math.Max(da, _warenDa) : da; bool allein = da == 1; string richtung = g.Abwaerts ? "ab" : "auf";
        var s = Erzaehler.Finde(e, allein, richtung, _wartet, muss, gesprochen, x.Zustand, x.Unterkunft, zahl); if (s is null && _r.IstSzene(k)) s = Erzaehler.Finde(e, allein, richtung, _wartet, true, gesprochen, x.Zustand, x.Unterkunft, zahl); if (s is null) return;
        _zuletzt[schluessel] = t; _wartet.Add(s);
    }

    private static readonly Dictionary<string, string> AnDich = new(StringComparer.Ordinal)
    {
        ["notfall.freiwillige_kommen"] = "notfall.freiwillige_kommen", ["notfall.bergrettung_kommt"] = "notfall.bergrettung_kommt", ["notfall.hubschrauber_kommt"] = "notfall.hubschrauber_kommt", ["notfall.hubschrauber_nicht_bis_hier"] = "notfall.hubschrauber_nicht_bis_hier", ["notfall.helfer_brechen_auf"] = "szene.du_helfer_brechen_auf", ["notfall.helfer_da"] = "szene.du_helfer_da", ["notfall.abgeholt"] = "szene.du_abgeholt", ["notfall.trupp_steigt_auf"] = "szene.du_trupp_steigt_auf", ["notfall.trupp_wartet"] = "szene.du_trupp_wartet", ["notfall.trupp_kommt_nicht_hin"] = "szene.du_trupp_kommt_nicht_hin", ["notfall.helfer_verunglueckt"] = "szene.du_helfer_verunglueckt", ["notfall.trupp_verunglueckt"] = "szene.du_trupp_verunglueckt", ["notfall.holt_hilfe"] = "szene.du_holt_hilfe", ["notfall.geht_weg"] = "szene.du_geht_weg", ["notfall.rettung_sucht"] = "szene.du_rettung_sucht", ["notfall.rettung_findet_lebend"] = "szene.du_rettung_findet_lebend",
    };
    /// <summary>Meldungen aus dem Notfall haben eigene feste Texte. Erzählt wird, was die eigenen Leute angeht. Geht es um den Spieler selbst, steht dort "you".</summary>
    private void Merke(Berggruppe g, Notfallmeldung m)
    {
        if (m.Draussen || !m.Wer.Any(w => g.Leute.Any(l => l.Nummer == w)) || !_r.Kennt(m.Schluessel)) return; int ich = Erzaehler.Spieler, platz = m.Wer.Count - 1 - m.Wer.Reverse().ToList().IndexOf(ich); string text = m.Schluessel; foreach (int p in m.Wer) Erzaehler.Kommt(p);
        if (m.Wer.Contains(ich)) { if (platz < m.Wer.Count - 1 || !AnDich.TryGetValue(m.Schluessel, out string? du)) return; text = du; }                 // was er selbst tut, hat er gerade gewählt
        double t = Stunden(m.Tag.ToDateTime(TimeOnly.MinValue).AddHours(m.Uhr)); if (_zuletzt.TryGetValue(m.Schluessel, out double vor) && t - vor < _r.Pause(m.Schluessel) || Erzaehler.EbenErst(text) || _wartet.Any(s => s.Schluessel == text)) return;
        _zuletzt[m.Schluessel] = t; _wartet.Add(new Satz(m.Schluessel, text, m.Tag, m.Uhr, m.Feld, m.Wer.Count > 0 ? m.Wer[0] : null, m.Wer.Count > 1 ? m.Wer[1] : null));
    }

    private void MerkeJetzt(Berggruppe g, string kennung, int? wer = null, object[]? werte = null, bool muss = false, bool gesprochen = false, params (string, object?)[] mit)
    {
        var (tag, uhr) = Vorausschau.Zeit(g.Jetzt); var e = Bergereignis.Neu(kennung, tag, uhr, g.Feld, wer is { } w ? new[] { w } : null, werte).Mit(mit); Lagewerte.Fuelle(e, _k, _t, g); Merke(g, new(e), muss, gesprochen);
    }

    // ---- Wann gefragt wird --------------------------------------------------------------------------------------------------------------------------

    private static bool Geht(Was w) => w is Was.Weiter or Was.Haken or Was.Schnell or Was.Abstieg or Was.Abseilen or Was.Flasche;

    /// <summary>
    /// "Gefragt wird nur, wenn etwas auf dem Spiel steht. Alles andere wird in einem Satz erzählt." Gibt die Nummer, mit der es ohne Frage weitergeht, oder null, wenn der Spieler entscheiden soll.
    /// Ohne Frage geht es, wenn das Stück leicht ist, der Kletterer sich wohlfühlt und keiner etwas anderes will. Dazu die Regel für gleich schwere Stellen: Es bleibt bei dem, was er zuletzt gewählt hat, bis es schwerer wird oder etwas schiefgeht.
    /// </summary>
    private int? Nebensache(Spielerfrage f)
    {
        var g = f.Gruppe; if (_wartet.Any(s => _r.IstSzene(s.Kennung) && _r.IstNotfall(s.Kennung))) return null;
        // Ein Ort, der zählt: Gipfel, Hütte, Lager
        if (f.Lage == Lagenart.Gipfel) return null; if (f.Lage is Lagenart.NeueStelle or Lagenart.Abstieg) foreach (int o in _k.Gelaende!.OrteAmFeld(g.Feld)) if (_k.Gelaende.Orte[o].Art is "huette" or "lager" && Tagebuch.Count > 0 && _besucht.Add(o)) return null;
        int rat = f.Rat.Nr; var m = f.Moeglich[rat]; bool einig = f.Wuensche.All(w => f.Moeglich.Count > w.Will.Nr && f.Moeglich[w.Will.Nr].Art == m.Art), leicht = m.Summe is null || m.Summe >= _r.LeichtAb;
        bool verletzt = g.Lebende.Any(l => l.Koerper.Leiden.Any(x => Koerperregeln.IstVerletzung(x.Art)));
        if (Spielweise == Spielweise.Selbst && f.Rat.Art == Wunschart.Gern && Geht(m.Art) && leicht && einig && !m.Nacht)
            if (f.Lage is Lagenart.NeueStelle or Lagenart.Abstieg || f.Lage == Lagenart.Wetter && m.Wetter is Bergwetter.Gut or Bergwetter.Wind || f.Lage == Lagenart.Koerper && !verletzt) return rat;
        bool gleich = f.Lage is Lagenart.NeueStelle or Lagenart.Abstieg or Lagenart.Gescheitert || Geht(m.Art) && f.Rat.Art == Wunschart.Gern && einig && !m.Nacht && (f.Lage == Lagenart.Koerper && !verletzt || f.Lage == Lagenart.Wetter && m.Wetter is Bergwetter.Gut or Bergwetter.Wind);
        // Will einer der anderen umkehren, redet der Spieler immer mit, sonst wäre die Tour ohne ihn zu Ende (WM-FUNDE, S V2)
        if (!g.Abwaerts && f.Wuensche.Any(w => w.Wer != f.Wer && f.Moeglich.Count > w.Will.Nr && f.Moeglich[w.Will.Nr].Art == Was.Umkehren)) return null;
        if (!gleich || _wahl is not { } z || z.Ab != g.Abwaerts || g.Naechste.Wert > z.Wert) return null;
        // Der erste und danach jeder dritte Fehlversuch ist wieder eine Frage wert
        if (f.Lage == Lagenart.Gescheitert || g.Seile.Any(s => s.Fehlversuche > 0)) { int fehl = g.Seile.Count == 0 ? 0 : g.Seile.Max(s => s.Fehlversuche); if (fehl <= 1 || fehl % 3 == 0) return null; }
        for (int i = 0; i < f.Moeglich.Count; i++) if (f.Moeglich[i].Art == z.Was) return f.Gefahr[i] <= z.Gefahr + _r.WiederFragenAb ? i : null; return null;
    }

    // ---- Eine Szene bauen -----------------------------------------------------------------------------------------------------------------------------

    private static readonly (string Wenn, string[] Weg)[] Verdraengt =
    {
        ("berg.neue_stelle", new[] { "berg.wird_steiler", "berg.gelaende_neu", "berg.leicht_voran" }), ("berg.einstieg", new[] { "berg.wird_steiler", "berg.gelaende_neu" }), ("berg.gipfel", new[] { "berg.gipfel_nah", "berg.leicht_voran", "berg.stelle_geschafft", "berg.wird_leichter", "berg.gelaende_neu", "berg.ruhiger_moment" }),
        ("berg.route_zu_ende", new[] { "berg.gipfel_nah", "berg.leicht_voran", "berg.stelle_geschafft", "berg.wird_leichter", "berg.gelaende_neu", "berg.ruhiger_moment", "berg.abseilen" }), ("berg.route_fertig", new[] { "berg.gipfel_nah", "berg.leicht_voran", "berg.stelle_geschafft", "berg.wird_leichter", "berg.gelaende_neu", "berg.ruhiger_moment", "berg.abstieg_beginnt" }), ("berg.umkehr", new[] { "berg.will_umkehren", "berg.einig" }), ("berg.morgen", new[] { "berg.wird_hell" }), ("berg.sturz_gehalten", new[] { "berg.gescheitert", "berg.beinahe" }), ("berg.beinahe", new[] { "berg.gescheitert" }), ("berg.gescheitert_wieder", new[] { "berg.gescheitert" }), ("berg.umkehrzeit_gebrochen", new[] { "berg.umkehrzeit" }),
        ("berg.absturz_seilschaft", new[] { "berg.absturz" }), ("berg.stelle_geschafft", new[] { "berg.leicht_voran", "berg.gescheitert", "berg.gescheitert_wieder" }), ("berg.wird_dunkel", new[] { "berg.dunkel_weiter" }), ("berg.leer", new[] { "berg.erschoepft", "berg.muede" }), ("berg.erschoepft", new[] { "berg.muede" }), ("berg.zustieg", new[] { "berg.leicht_voran", "berg.gelaende_neu" }),
        ("berg.zurueck", new[] { "berg.leicht_voran", "berg.wird_leichter", "berg.gelaende_neu", "berg.heiterer_moment", "berg.ruhiger_moment" }), ("berg.unten_im_tal", new[] { "berg.leicht_voran", "berg.wird_leichter", "berg.gelaende_neu", "berg.heiterer_moment", "berg.ruhiger_moment" }), ("berg.zurueck_ohne", new[] { "berg.leicht_voran", "berg.wird_leichter", "berg.gelaende_neu", "berg.heiterer_moment", "berg.ruhiger_moment" }), ("berg.abstieg_lang", new[] { "berg.leicht_voran" }), ("berg.markante_stelle", new[] { "berg.gelaende_neu", "berg.leicht_voran" }), ("berg.uneinig", new[] { "berg.einig" }),
        ("berg.sitzt_fest", new[] { "berg.braucht_hilfe" }), ("berg.king_swing", new[] { "berg.pendel_hinueber", "berg.pendel_daneben", "berg.stelle_geschafft", "berg.leicht_voran" }), ("berg.pendel_klappt", new[] { "berg.pendel_hinueber", "berg.pendel_daneben", "berg.stelle_geschafft", "berg.leicht_voran" }), ("berg.pendel_angeschlagen", new[] { "berg.pendel_daneben", "berg.beinahe" }),
    };

    private Szene Baue(Berggruppe g, Spielerfrage? f, Notfallfrage? not, Teamfrage? team, bool ende, bool uebersprungen, (DateTime Um, int Feld)? damals = null)
    {
        var jetztUm = damals?.Um ?? g.Jetzt; int hier = damals?.Feld ?? g.Feld; var (tag, uhr) = Vorausschau.Zeit(jetztUm); var gesagt = new List<Satz>();
        if (f is not null)
        {
            if (f.Lage is Lagenart.NeueStelle or Lagenart.Abstieg && g.Naechste.Klettern && !(g.Abwaerts && g.Naechste.Abseilen) && f.Moeglich[f.Rat.Nr].Summe is < 3 || f.Lage == Lagenart.NeueStelle && f.Rat.Art != Wunschart.Gern) MerkeJetzt(g, g.Abwaerts ? "berg.abklettern" : "berg.neue_stelle", g.Abwaerts ? null : g.Seile.FirstOrDefault(s => !s.Drueber)?.Leute.FirstOrDefault(l => l.Lebt)?.Nummer ?? g.Lebende.First().Nummer, null, _wartet.Count == 0, false, ("wert", g.Naechste.Wert), ("meter", g.Naechste.LaengeM), ("vorn", g.Abwaerts ? null : g.Seile.FirstOrDefault(s => !s.Drueber)?.Vorn), ("seil", g.Lebende.Any(l => l.Geher.Ausstattung.Hat(Teil.Seil)) ? "ja" : "nein"), ("grund", g.Abwaerts ? g.Lebende.Any(l => l.Geher.Ausstattung.Hat(Teil.Seil)) ? "ohne_abseilen" : "kein_seil" : null));
            if (g.Naechste.Klettern) _b.Gefragt = (g.Abwaerts, g.Naechste.Wert);
            // Was die anderen wollen, steht als ihr eigener Satz über der Auswahl. Zuerst, wer etwas anderes will als der eigene Kletterer
            _wartet.RemoveAll(s => s.Kennung is "berg.will_weiter" or "berg.will_umkehren" or "berg.will_warten" or "berg.will_biwakieren" or "berg.will_umweg" or "berg.will_haken"); var rat = f.Moeglich[f.Rat.Nr].Art;
            foreach (var (wer, will) in f.Wuensche.OrderBy(w => f.Moeglich[w.Will.Nr].Art == rat ? 1 : 0))
            {
                if (will.Nr >= f.Moeglich.Count || Beobachter.Wunsch(f.Moeglich[will.Nr], g.Abwaerts) is not { } k || !wer.Koerper.EntscheidetMit) continue; if (f.Moeglich[will.Nr].Art == rat && (gesagt.Count > 0 || f.Rat.Art == Wunschart.Gern && f.Moeglich.Count < 3)) continue;
                int n = _wartet.Count; MerkeJetzt(g, k, wer.Nummer, null, f.Moeglich[will.Nr].Art != rat, true, ("grund", Willgrund(f, wer, will.Nr)), ("zahl", f.Wuensche.Count)); if (_wartet.Count > n) { gesagt.Add(_wartet[^1]); _wartet.RemoveAt(_wartet.Count - 1); } if (gesagt.Count >= 1) break;
            }
        }
        if (f?.Lage == Lagenart.Zwischenfall)
        {
            // Wie bei den Nachrichten im Lager kommt die Fassung, die am längsten nicht dran war
            var anfang = f.Moeglich[0].Art == Was.NochHinauf ? "szene.frage_seil_" : "szene.frage_hoehle_"; _wartet.RemoveAll(s => s.Schluessel.StartsWith(anfang, StringComparison.Ordinal));
            _wartet.Add(new Satz("", Enumerable.Range(1, 3).Select(i => anfang + i).OrderBy(Erzaehler.ZuletztDran).First(), tag, uhr, g.Feld));
        }
        // Am Ende zählt nur noch, wie es ausging
        if (ende) _wartet.RemoveAll(s => s.Kennung != "berg.rueckweg" && (!_r.IstSzene(s.Kennung) && Gruppe(s) is Ereignisgruppe.Weg or Ereignisgruppe.Wetter or Ereignisgruppe.Gefahr or Ereignisgruppe.Seil || s.Kennung is "berg.erschoepft" or "berg.muede"));
        // Auf einer Karte zu einer Rettung steht nur, was zur Not gehört (FIX-14, Punkt 32)
        bool rettung = !ende && (not is not null || team is { Art: Teamfragenart.Helfen } || g.Not is { Art: not Notfall.Notart.Toter } || g.Unglueck is not null || g.Hilfsgang is { Zurueck: false }); if (rettung) _wartet.RemoveAll(s => !ZurNot(s, g.Hilfsgang is not null));
        // In einer Notlage liest man nur, was dazugehört. Vom Gehen, vom schönen Wetter oder vom nahen Gipfel steht dort nichts (FIX-13, Fund 31, und FIX-14, Gemeinsam)
        bool nurNot = not is not null || team is { Art: Teamfragenart.Helfen } || g.Stand is Gruppenstand.BrauchtHilfe or Gruppenstand.SitztFest || _wartet.Any(x => _r.IstNotfall(x.Kennung)); if (nurNot) _wartet.RemoveAll(x => !_r.IstNotfall(x.Kennung) && (Gruppe(x) == Ereignisgruppe.Andere || Gruppe(x) == Ereignisgruppe.Weg && !_r.IstSzene(x.Kennung) || _r.NichtInNot(x.Kennung)));
        // Wetter und Tageszeit müssen noch stimmen, wenn der Satz dasteht
        _wartet.RemoveAll(s => s.Zeit < jetztUm.AddMinutes(-20) && !_r.IstNotfall(s.Kennung) && !Erzaehler.StimmtNoch(s, hier, tag, uhr));
        if (not is not null) { var (d, h) = Vorausschau.Zeit(g.Jetzt); if (!Erzaehler.EbenErst(Notfalltexte.Schluessel(not.Aussicht))) gesagt.Add(new Satz("", Notfalltexte.Schluessel(not.Aussicht), d, h, g.Feld)); if (_wartet.Count == 0 && g.Unglueck is { } un && un.Wen.Contains(not.Opfer.Nummer)) { Erzaehler.Kommt(not.Opfer.Nummer); _wartet.Add(new Satz("berg.braucht_hilfe", Notfalltexte.Schluessel(un.Art), d, h, g.Feld, not.Opfer.Nummer)); } else if (_wartet.Count == 0) MerkeJetzt(g, g.Leute.Contains(not.Opfer) ? "berg.braucht_hilfe" : "berg.hoert_not", not.Opfer.Nummer, null, gesagt.Count == 0); }
        if (team is { Art: Teamfragenart.Helfen } && _wartet.All(s => Gruppe(s) != Ereignisgruppe.Not)) MerkeJetzt(g, "berg.notruf_gehoert"); else if (team is { Art: Teamfragenart.Zusammen } && _wartet.All(s => s.Kennung != "berg.zusammen_frage")) { Erzaehler.Kommt(team.Andere.Sprecher(team.Ihre).Nummer); MerkeJetzt(g, "berg.zusammen_frage", team.Andere.Sprecher(team.Ihre).Nummer); }
        if (team is { Art: Teamfragenart.Vorbei or Teamfragenart.Vorlassen }) gesagt.Add(new Satz("", team.Art == Teamfragenart.Vorbei ? "szene.eng_hinten" : "szene.eng_vorn", tag, uhr, g.Feld));
        if (team is { Art: Teamfragenart.Steine }) gesagt.Add(new Satz("", "szene.steine_frage", tag, uhr, g.Feld));
        // Was jemand sagte, steht mit seinem Bild über der Auswahl, als sagte er es jetzt. Ist es länger her, gehört es nicht mehr dorthin
        _wartet.RemoveAll(s => s.Gesprochen && s.Zeit < jetztUm.AddHours(-_r.RedeGiltStunden));
        // "Hier könntest du bleiben" stimmt nur, solange sie dort sind. Der Kopf der Szene nennt den Ort von jetzt
        _wartet.RemoveAll(s => s.Kennung is "berg.platz_erreicht" or "berg.markante_stelle" && s.Ort is { } dort && !AmOrt(dort, s.Feld, hier));
        // Seit Stunden auf derselben Höhe: dann geht es nicht „leicht voran“, und es steht da, warum (FIX-14, Punkt 90)
        if (!rettung && !ende && damals is null && StehtSeit(g, jetztUm) is { } grund) { _wartet.RemoveAll(s => s.Kennung is "berg.leicht_voran" or "berg.stelle_geschafft"); if (!Erzaehler.EbenErst(grund)) _wartet.Add(new Satz("", grund, tag, uhr, g.Feld)); }
        if (_wartet.Count == 0 && not is null && !rettung && g.Lebende.Any()) Notdurft(g, f, gesagt.Count > 0);
        var da = _wartet.Select(s => s.Kennung).ToHashSet(StringComparer.Ordinal); foreach (var (wenn, weg) in Verdraengt) if (da.Contains(wenn)) foreach (string w in weg) _wartet.RemoveAll(s => s.Kennung == w);
        // Was vom Licht erzählt, gilt nur, solange es noch so ist (Fund 80)
        bool finster = Erzaehler.Zeitwort(tag, uhr) is "nacht" or "abend"; _wartet.RemoveAll(x => x.Kennung is "berg.wird_dunkel" or "berg.dunkel_weiter" && !finster && x.Zeit < jetztUm.AddHours(-2) || x.Kennung == "berg.wird_hell" && finster && x.Zeit < jetztUm.AddHours(-2));
        // Wo jemand stirbt, steht nichts anderes daneben
        if (da.Contains("berg.tot")) { var tote = _wartet.Where(s => s.Kennung == "berg.tot").Select(s => s.Wer).ToHashSet(); _wartet.RemoveAll(s => s.Kennung is "berg.heiterer_moment" or "berg.ruhiger_moment" or "berg.leicht_voran" or "berg.gelaende_neu" || s.Kennung is "berg.gescheitert" or "berg.gescheitert_wieder" or "berg.stelle_geschafft" && tote.Contains(s.Wer)); }
        var folge = _wartet.ToList();
        // Höchstens vier Sätze, das Wichtigste zuerst. Vom Weg dorthin erzählen höchstens zwei
        int platz = _r.Saetze - gesagt.Count, vomWeg = 0; var nimmt = new List<Satz>(); foreach (var s in _wartet.Select((s, i) => (s, i)).OrderBy(x => _r.Rang(x.s.Kennung)).ThenByDescending(x => x.i).Select(x => x.s))
        {
            if (nimmt.Count >= platz) break; if (nimmt.Any(x => x.Kennung == s.Kennung && (x.Wer == s.Wer || !_r.IstNotfall(s.Kennung)))) continue; bool normal = !_r.IstSzene(s.Kennung); if (normal && (s.Zeit < jetztUm.AddHours(-1) || nimmt.Count > 0) && ++vomWeg > _r.SaetzeVomWeg) continue; nimmt.Add(s);
        }
        bool solo = g.Lebende.Count() == 1;
        // Nie nur ein Zitat: Dazu gehört ein Satz, worum es geht (Fund 82)
        if (nimmt.Count > 0 && nimmt.Count >= platz && nimmt.All(s => s.Gesprochen)) nimmt.RemoveAt(nimmt.Count - 1); if (rettung && nimmt.All(s => s.Gesprochen) && g.Lebende.Any() && Rettungssatz(g) is { } stand) nimmt.Add(new Satz("", stand.Text, tag, uhr, g.Feld, stand.Wer)); if (nimmt.All(s => s.Gesprochen)) nimmt.Add(new Satz("", new[] { Entscheidungstexte.Schluessel(f?.Lage ?? Lagenart.Planen), Entscheidungstexte.Schluessel(Lagenart.Planen), "szene.noch_da", "szene.weiter_so" }.Select(x => _k.Texte.Fuer(x, solo)).First(x => x is "szene.weiter_so" or "szene.allein_weiter_so" || !Erzaehler.EbenErst(x)), tag, uhr, g.Feld)); if (g.Stand == Gruppenstand.SitztFest) nimmt.Add(new Satz("", "szene.sitzt_fest", tag, uhr, g.Feld)); if (nimmt.Count + gesagt.Count > _r.Saetze) nimmt.RemoveAt(nimmt.Count - 2);
        gesagt.AddRange(nimmt.Where(s => s.Gesprochen)); nimmt.RemoveAll(s => s.Gesprochen);
        // Erst, was bis hierher war, der Reihe nach. Dann das Neueste, das Wichtigste zuerst, und was dazu noch auffällt
        var wann = nimmt.Where(s => _r.IstSzene(s.Kennung)).Select(s => (DateTime?)s.Zeit).Max(); bool Davor(Satz s) => wann is { } w ? s.Zeit < w.AddMinutes(-6) || s.Zeit <= w && !_r.IstSzene(s.Kennung) && Gruppe(s) is Ereignisgruppe.Weg or Ereignisgruppe.Seil : s.Zeit < jetztUm.AddMinutes(-15);
        var vorher = nimmt.Where(s => s.Kennung.Length > 0 && Davor(s)).OrderBy(s => s.Zeit).ThenBy(s => folge.IndexOf(s)).ToArray(); var jetzt = nimmt.Where(s => !vorher.Contains(s)).OrderBy(s => _r.IstSzene(s.Kennung) ? 0 : 1).ThenBy(s => s.Zeit).ThenBy(s => folge.IndexOf(s)).ToArray(); if (jetzt.Length == 0 && gesagt.Count == 0) (vorher, jetzt) = (vorher[..^1], vorher[^1..]);
        // Höchstens vier Sätze, auch wenn ein Text aus zweien besteht (P39, FIX-15 B, Fund 10)
        var zuviel = Zuviele(vorher.Concat(jetzt).Concat(gesagt).ToList()); if (zuviel.Count > 0) { vorher = vorher.Where(s => !zuviel.Contains(s)).ToArray(); jetzt = jetzt.Where(s => !zuviel.Contains(s)).ToArray(); gesagt.RemoveAll(zuviel.Contains); }
        foreach (var s in vorher.Concat(jetzt).Concat(gesagt)) { Erzaehler.Gelesen(s); if (!uebersprungen && s.Kennung.Length > 0 && _k.Texte.Berg.Fassung(s.Schluessel)?.Verlust is { } weg) _t.Verliert(g, s.Wer ?? Erzaehler.Spieler, weg); } _wartet.Clear(); var o = _k.Gelaende!.OrteAmFeld(hier).Where(x => g.WarOben || _k.Gelaende.Orte[x].Art != "gipfel").OrderBy(x => nimmt.Any(s => s.Ort == x) ? 0 : 1).ToArray();
        var ganzOben = nimmt.FirstOrDefault(s => s.Kennung is "berg.gipfel" or "berg.route_zu_ende" or "berg.route_fertig");       // von dort geht es gleich auf einem anderen Weg hinunter
        return new Szene { Nr = Tagebuch.Count, Tag = tag, Uhr = uhr, Feld = ganzOben?.Ort is < 0 and { } z ? -1 - z : hier, Ort = ganzOben?.Ort ?? (o.Length > 0 ? o[0] : nimmt.FirstOrDefault(s => s.Kennung is "berg.platz_erreicht" or "berg.markante_stelle" && s.Feld == hier && s.Ort is >= 0)?.Ort ?? -1 - hier), Ergebnis = vorher, Jetzt = jetzt, Gesagt = gesagt, Notfall = not is not null || vorher.Concat(jetzt).Any(s => _r.IstNotfall(s.Kennung)), Uebersprungen = uebersprungen, BisZiel = not is null && team is null && f is not null ? BisZiel(g, f) : null, Wahlen = not is not null ? Knoepfe(not) : team is not null ? Knoepfe(team) : f is null ? Array.Empty<Szenenwahl>() : Knoepfe(g, f) };
    }
    /// <summary>
    /// Was nicht mehr auf die Seite passt. Zuerst bleibt, was die Lage oder die Frage erklärt, wobei etwas verloren geht und wie sie vom Fuß des Abstiegs zurückkommen, dann das Wichtigste. Nur Zitate stehen nie da.
    /// </summary>
    private List<Satz> Zuviele(List<Satz> alle)
    {
        bool Muss(Satz s) => s.Kennung.Length == 0 || s.Kennung == "berg.rueckweg" || _k.Texte.Berg.Fassung(s.Schluessel)?.Verlust is not null;
        // Am Start zählt die erste Stelle mehr als der Satz zum Aufbruch (FIX-15 B, angenommen): passt nicht alles, fällt der weg
        bool stelle = alle.Any(s => s.Kennung == "berg.neue_stelle"); double Rang(Satz s) => s.Kennung.Length == 0 ? 0 : stelle && s.Kennung == "berg.aufbruch" ? _r.Rang("berg.neue_stelle") + .5 : _r.Rang(s.Kennung);
        var reihe = alle.Select((s, i) => (s, i)).OrderBy(x => Muss(x.s) ? 0 : 1).ThenBy(x => Rang(x.s)).ThenBy(x => x.i).Select(x => x.s).ToList();
        if (reihe.Count > 0 && reihe[0].Gesprochen && reihe.FirstOrDefault(s => !s.Gesprochen) is { } worum) { reihe.Remove(worum); reihe.Insert(0, worum); }
        int frei = _r.Saetze; var weg = new List<Satz>(); foreach (var s in reihe) { int n = Satzzahl(Erzaehler.Text(s)); if (n <= frei || weg.Count == 0 && frei == _r.Saetze) frei -= n; else weg.Add(s); }
        return weg;
    }
    /// <summary>So viele Sätze hat ein Text.</summary>
    private static int Satzzahl(string text) => Math.Max(1, System.Text.RegularExpressions.Regex.Split(text.Trim(), @"(?<=[.!?][""“”’]?)\s+(?=\p{Lu}|[""“„])").Count(s => s.Length > 0));

    /// <summary>Stehen sie noch an dem Ort, von dem der Satz redet? Ein Absatz in der Wand liegt oft ein Stück neben dem Ende der Seillänge. Hat dieses Ende selbst einen Namen, sind sie dort und nicht mehr am Absatz.</summary>
    private bool AmOrt(int ort, int satz, int feld)
    {
        if (ort < 0) return -1 - ort == feld; var g = _k.Gelaende!; var da = g.OrteAmFeld(feld); return g.Orte[ort].Feld == feld || da.Contains(ort) || satz == feld && da.All(o => g.Orte[o].Art == "gipfel");
    }
    /// <summary>Gehört der Satz auf eine Karte zu einer Rettung? Was mit Menschen geschieht, Gefahren, schlechteres Wetter und wie es dazu kam, ja. Was vom Klettern, Rasten, Gipfel oder von schönem Wetter erzählt, nicht.</summary>
    private bool ZurNot(Satz s, bool unterwegsHin)
    {
        if (s.Kennung.Length == 0 || _r.IstNotfall(s.Kennung)) return true; string k = s.Kennung; switch (Gruppe(s))
        {
            case Ereignisgruppe.Not or Ereignisgruppe.Koerper or Ereignisgruppe.Gefahr: return true;
            case Ereignisgruppe.Kopf: return k is not ("berg.allein" or "berg.zoegert" or "berg.will_nur_runter" or "berg.kopf_muede");
            case Ereignisgruppe.Wetter: return k is "berg.wetter_kippt" or "berg.schneefall" or "berg.regen" or "berg.nebel" or "berg.sturm" or "berg.gewitter" or "berg.sturm_vorbei" or "berg.wird_dunkel" or "berg.dunkel_weiter" or "berg.grosse_kaelte" or "berg.blitz_nah";
            case Ereignisgruppe.Lager: return k is "berg.vorrat_leer" or "berg.vorrat_knapp" or "berg.halbe_rationen" or "berg.lager_erreicht" or "berg.zelt_kaputt";
            case Ereignisgruppe.Seil: return k is "berg.sturz" or "berg.absturz" or "berg.absturz_seilschaft" or "berg.sturz_gehalten" or "berg.haken_reisst" or "berg.fixseil_reisst" or "berg.seil_klemmt";
            case Ereignisgruppe.Gipfel: return k is "berg.gipfel" or "berg.erste_oben" or "berg.route_zu_ende" or "berg.zurueck" or "berg.zurueck_ohne" or "berg.unten_im_tal" or "berg.tour_zu_ende" or "berg.tag_zu_ende";
            case Ereignisgruppe.Weg: return unterwegsHin && k is "berg.verirrt" or "berg.weg_gefunden" or "berg.weg_nicht_gefunden" or "berg.griff_bricht" or "berg.fuss_rutscht" or "berg.gescheitert" or "berg.umweg" or "berg.wird_steiler";
            case Ereignisgruppe.Entscheidung: return k is "berg.teilt_sich" or "berg.allein_weiter" or "berg.treffpunkt" or "berg.dank" or "berg.steine_losgetreten" or "berg.umkehr";
            default: return false;
        }
    }
    /// <summary>Sind sie beim Aufstieg nach zwei Karten und mindestens zwei Stunden noch auf derselben Höhe? Dann der Satz mit dem Grund, sonst null.</summary>
    private string? StehtSeit(Berggruppe g, DateTime jetzt)
    {
        if (g.Abwaerts || g.Stelle == 0 || Tagebuch.Count < 2) return null; var z = _k.Gelaende!.Z; var davor = Tagebuch[^2]; if (davor.Feld < 0 || Tagebuch[^1].Feld < 0 || Math.Abs(z[davor.Feld] - z[g.Feld]) >= 10 || Math.Abs(z[Tagebuch[^1].Feld] - z[g.Feld]) >= 10) return null;
        if ((jetzt - davor.Tag.ToDateTime(TimeOnly.MinValue).AddHours(davor.Uhr)).TotalHours < 2) return null; var l = _t.V.Lage(g.Feld, jetzt); bool allein = g.Lebende.Count() == 1; return l.Sturm ? allein ? "szene.steht_sturm_allein" : "szene.steht_sturm" : l.Dunkel ? allein ? "szene.steht_dunkel_allein" : "szene.steht_dunkel" : allein ? "szene.steht_allein" : "szene.steht";
    }
    /// <summary>Woran man gerade ist, wenn sonst nichts zu sagen ist.</summary>
    private (string Text, int Wer)? Rettungssatz(Berggruppe g)
    {
        // Jeden gibt es in drei Fassungen, und keine kommt gleich noch einmal
        (string, int)? Neu(string was, int wer) { foreach (string n in new[] { "notfall.stand_" + was, "notfall.stand_" + was + "_2", "notfall.stand_" + was + "_3" }) if (!Erzaehler.EbenErst(n)) return (n, wer); return null; }
        string allein = g.Lebende.Count() < 3 && g.Hilfsgang is null || g.Lebende.Count() == 1 ? "_allein" : ""; if (g.Hilfsgang is { } h) return Neu("hin" + allein, h.Wem); if (g.Not is not { } n || g.Leute.FirstOrDefault(l => l.Nummer == n.Wer) is not { Lebt: true } o) return null;
        if (o.Nummer == Erzaehler.Spieler || n.Art == Notfall.Notart.SitzenFest) return Neu("ich" + (g.Lebende.Count() == 1 ? "" : "_wir"), o.Nummer); return Neu((n.Unterwegs ? "traegt" : "wartet") + allein, o.Nummer);
    }
    private static Ereignisgruppe Gruppe(Satz s) => s.Kennung.StartsWith("berg.", StringComparison.Ordinal) ? Bergereignisse.Hole(s.Kennung).Gruppe : Ereignisgruppe.Not;

    // An der Engstelle steht oben, was ohne ihn geschähe
    private static Szenenwahl[] Knoepfe(Teamfrage f) => f.Art is Teamfragenart.Vorbei or Teamfragenart.Vorlassen ? new[] { f.Seil, !f.Seil }.Select((ja, i) => new Szenenwahl(i, Was.Weiter, (f.Art == Teamfragenart.Vorbei ? "szene.eng_vorbei_" : "szene.eng_lassen_") + (ja ? "ja" : "nein"), null, null, Ja: ja)).ToArray()
        : f.Art == Teamfragenart.Steine ? new[] { f.Seil, !f.Seil }.Select((ja, i) => new Szenenwahl(i, Was.Weiter, ja ? "szene.steine_zugeben" : "szene.steine_ausrede", null, null, Ja: ja)).ToArray()
        : f.Art == Teamfragenart.Zusammen ? new[] { new Szenenwahl(0, Was.Weiter, "szene.zusammen_ja", null, null, Ja: true), new Szenenwahl(1, Was.Weiter, "szene.zusammen_nein", null, null, Ja: false) }
        : new[] { new Szenenwahl(0, Was.Weiter, "szene.helfen_ja", null, null, Ja: true), new Szenenwahl(1, Was.Weiter, "szene.helfen_nein", null, null, Ja: false) };

    /// <summary>Was der eigene Kletterer meint, steht nur dabei, wenn er etwas Bedenken macht. Unter jeder Antwort „Damit fühle ich mich wohl“ sagt nichts (FIX-14, Fund 31).</summary>
    private static Szenenwahl[] NurWennEsEtwasSagt(Szenenwahl[] l) => l.Any(w => w.Meinung is not null and not "entscheiden.meinung_wohl") ? l : l.Select(w => w with { Meinung = null }).ToArray();

    /// <summary>Jemand ist in Not: ihn hinunterbringen, bei ihm bleiben, Hilfe holen oder gehen (P170, S4.4).</summary>
    private Szenenwahl[] Knoepfe(Notfallfrage n)
    {
        var ich = n.Wer.Jetzt(n.Gruppe.Jetzt); return n.Moeglich.Select((m, i) =>
        {
            var dauer = m.Was is Nothandlung.Hinunterbringen or Nothandlung.HilfeHolen or Nothandlung.Weggehen or Nothandlung.Zurueck ? Dauer(m.Stunden, false) : m.Was is Nothandlung.Hingehen or Nothandlung.AlleGehen or Nothandlung.ZuZweit or Nothandlung.MitAllem or Nothandlung.Leicht or Nothandlung.ZuIhm ? Dauer(m.Stunden, true, true) : null;
            string meinung = m.Gefahr <= m.Grenze - _t.E.Abstand(ich) ? "entscheiden.meinung_wohl" : m.Gefahr <= m.Grenze ? "entscheiden.meinung_zu_heiss" : "entscheiden.meinung_zu_gefaehrlich";
            // Steht er ohne Halt und die Kraft geht aus, sagt der Knopf, wie lange noch (FIX-14, Punkt 22)
            if (m.Was is Nothandlung.Signale or Nothandlung.Schutz && n.Gruppe.Not?.StehtBis is { } bis) meinung = (bis - n.Gruppe.Jetzt).TotalMinutes switch { < 15 => "entscheiden.haelt_minuten", < 45 => "entscheiden.haelt_halbe", < 90 => "entscheiden.haelt_eine", _ => "entscheiden.haelt_stunden" }; return new Szenenwahl(i, Was.Bleiben, Notfalltexte.Schluessel(m.Was), dauer, meinung, i == n.Rat, null, m.Was);
        }).ToArray() is var alle ? NurWennEsEtwasSagt(alle) : alle;
    }

    /// <summary>Hat sich nichts Auffälliges geändert, steht wenigstens da, worum es gerade geht.</summary>
    private void Notdurft(Berggruppe g, Spielerfrage? f, bool gesagt)
    {
        var schwach = g.Lebende.MinBy(l => l.Koerper.Energie)!; bool muss = !gesagt;
        switch (f?.Lage)
        {
            case Lagenart.Koerper when schwach.Koerper.Energie < 45: MerkeJetzt(g, schwach.Koerper.Energie < 10 ? "berg.erschoepft" : "berg.muede", schwach.Nummer, null, muss); break;
            case Lagenart.NeueStelle when g.Naechste.Klettern && !g.Abwaerts: MerkeJetzt(g, "berg.neue_stelle", g.Lebende.First().Nummer, null, muss); break;
            case Lagenart.Gescheitert: MerkeJetzt(g, "berg.gescheitert", g.Lebende.First().Nummer, null, muss, false, ("wert", g.Naechste.Wert), ("versuch", _b.Fehlversuche > 0 ? _b.Fehlversuche : null)); break;
            case Lagenart.Verirrt: MerkeJetzt(g, "berg.weg_nicht_gefunden", null, null, muss); break;
            case Lagenart.Wetter when _t.V.Lage(g.Feld, g.Jetzt).Dunkel: MerkeJetzt(g, "berg.dunkel_weiter", null, null, muss, false, ("klettern", g.Naechste.Klettern)); break;
            case Lagenart.Wetter when _t.V.Hell(g.Jetzt).Bis is var dunkel && (dunkel - g.Jetzt).TotalHours is >= 0 and < 4: MerkeJetzt(g, "berg.wird_dunkel", null, new object[] { dunkel.TimeOfDay.TotalHours }, muss); break;
            default: if (g.Abwaerts) MerkeJetzt(g, "berg.abstieg_lang", null, null, muss); else MerkeJetzt(g, "berg.leicht_voran", null, null, muss); break;
        }
    }

    /// <summary>Geschätzte Dauer in vollen Stunden, ab zwei Tagen in Tagen.</summary>
    /// <param name="etappe">Auf einer Etappe der Expedition geht es nur bis ins nächste Lager, nicht bis ganz oben.</param>
    /// <param name="naechte">So viele Nächte gehören dazu, und so lange dauern sie. Sie stehen einzeln da, sonst springt die Zahl von 5 auf 14 Stunden (Z1).</param>
    private static TextRef? Dauer(double stunden, bool hinauf, bool etappe = false, int naechte = 0, double nachtstunden = 0)
    {
        if (naechte > 0)
        {
            var werte = new (string, object)[] { ("stunden", Math.Max(2, (int)Math.Round(stunden - nachtstunden, MidpointRounding.AwayFromZero))), ("naechte", naechte) }; bool eine = naechte == 1; if (eine) werte = werte[..1];
            return hinauf && etappe ? TextRef.Von(eine ? "szene.dauer_nacht_etappe" : "szene.dauer_naechte_etappe", werte) : hinauf ? TextRef.Von(eine ? "szene.dauer_nacht_hinauf" : "szene.dauer_naechte_hinauf", werte) : TextRef.Von(eine ? "szene.dauer_nacht_hinunter" : "szene.dauer_naechte_hinunter", werte);
        }
        int h = (int)Math.Round(stunden, MidpointRounding.AwayFromZero); if (stunden <= 0) return null; if (hinauf && etappe) return h >= 48 ? TextRef.Von("szene.dauer_tage_etappe", ("zahl", (int)Math.Round(h / 24.0, MidpointRounding.AwayFromZero))) : h < 1 ? TextRef.Von("szene.dauer_kurz_etappe") : h == 1 ? TextRef.Von("szene.dauer_eine_etappe") : TextRef.Von("szene.dauer_etappe", ("zahl", h));
        if (h >= 48) return TextRef.Von(hinauf ? "szene.dauer_tage_hinauf" : "szene.dauer_tage_hinunter", ("zahl", (int)Math.Round(h / 24.0, MidpointRounding.AwayFromZero)));
        return h < 1 ? TextRef.Von(hinauf ? "szene.dauer_kurz_hinauf" : "szene.dauer_kurz_hinunter") : h == 1 ? TextRef.Von(hinauf ? "szene.dauer_eine_hinauf" : "szene.dauer_eine_hinunter") : TextRef.Von(hinauf ? "szene.dauer_hinauf" : "szene.dauer_hinunter", ("zahl", h));
    }

    /// <summary>Wie lange es noch bis zum Ziel dauert, wenn sie jetzt weitergehen (EICHEN-D, Punkt 9). Gehen sie ohnehin nicht weiter, gilt die schnellste Möglichkeit, die zum Ziel führt.</summary>
    private static TextRef? BisZiel(Berggruppe g, Spielerfrage f)
    {
        var hin = f.Moeglich.Where(m => m.ZumZiel && !m.Allein).ToArray(); if (hin.Length == 0) return null; var gleich = hin.Where(m => m.Art is not (Was.Biwak or Was.Pause or Was.Warten or Was.Bleiben)).ToArray(); var m = (gleich.Length > 0 ? gleich : hin).MinBy(m => m.Stunden)!;
        return Dauer(m.Stunden, !g.Abwaerts, g.Art == Gruppenart.Expedition && g.Auftrag && !g.Gipfeltag, m.Naechte, m.Nachtstunden);
    }
    /// <summary>Wie lange ein einzelner Schritt dauert, unter einer Stunde auf fünf Minuten genau.</summary>
    private static TextRef? Schrittdauer(double stunden)
    {
        if (stunden <= 0) return null; int min = Math.Max(5, (int)Math.Round(stunden * 12, MidpointRounding.AwayFromZero) * 5), h = (int)Math.Round(stunden, MidpointRounding.AwayFromZero);
        return min < 55 ? TextRef.Von("szene.schritt_minuten", ("zahl", min)) : stunden < 1.25 ? TextRef.Von("szene.schritt_stunde") : stunden < 1.75 ? TextRef.Von("szene.schritt_anderthalb") : TextRef.Von("szene.schritt_stunden", ("zahl", h));
    }

    private static bool Gleich(TextRef? a, TextRef? b) => a?.Schluessel == b?.Schluessel && (b is null || b.Werte.All(w => Equals(a!.Werte.GetValueOrDefault(w.Key), w.Value)));
    /// <summary>Bis zu so vielen Stunden heißt es kurz abwarten, ob es vorbeizieht, darüber auf besseres Wetter warten (FIX-14, Fund 30). Nur für die Beschriftung.</summary>
    private const double KurzWarten = 8;

    /// <summary>Angeboten wird, was in dieser Lage geht, mit geschätzter Dauer. Zweimal dasselbe gibt es nicht.</summary>
    private IReadOnlyList<Szenenwahl> Knoepfe(Berggruppe g, Spielerfrage f)
    {
        var l = new List<Szenenwahl>(); var ich = f.Wer.Jetzt(g.Jetzt);
        // Die kleinen Fragen haben genau ihre zwei Antworten (FIX-15)
        if (f.Lage == Lagenart.Zwischenfall) return f.Moeglich.Select((m, i) => new Szenenwahl(i, m.Art, Entscheidungstexte.Schluessel(m.Art), Schrittdauer(m.Schritt), null, i == f.Rat.Nr)).ToArray();
        for (int i = 0; i < f.Moeglich.Count; i++)
        {
            var m = f.Moeglich[i]; string was = m.Art == Was.Weiter && g.Naechste.Pendel is { Zurueck: false } ? "szene.wahl_pendeln" : m.Art == Was.Bleiben ? m.Schritt < .5 ? "szene.wahl_kurz_bleiben" : "szene.wahl_weile_bleiben" : m.Art == Was.Warten && m.Schritt <= KurzWarten ? "szene.wahl_warten_kurz" : m.Art == Was.Warten && f.Moeglich.Any(x => x.Art == Was.Warten && x.Schritt > KurzWarten && x.Schritt < m.Schritt) ? "szene.wahl_warten_laenger" : m.Art == Was.Warten && m.SchneeSetztSich ? "szene.wahl_warten_schnee" : m.Art == Was.Biwak && g.Jetzt.Hour is >= 4 and < 15 && !_t.V.Lage(g.Feld, g.Jetzt).Dunkel ? "szene.wahl_rasten_bis_morgen" : Entscheidungstexte.Schluessel(m.Art);
            var dauer = m.Art == Was.Umkehren ? Dauer(m.Schritt, false) ?? TextRef.Von("szene.dauer_sofort") : Schrittdauer(m.Schritt);     // ganz unten sind sie gleich wieder weg (FIX-15 B, Fund 10)
            // Schnell steht nur da, wenn es für dasselbe Stück auch sichtbar schneller geht (FIX-14, Punkt 27)
            if (m.Art == Was.Schnell && l.FindIndex(x => x.Art is Was.Weiter or Was.Abstieg) is >= 0 and var normal)
            {
                var n = f.Moeglich[l[normal].Nr]; double mal = m.SchrittNormal > 0 && n.SchrittNormal > 0 && n.Schritt > 0 ? m.Schritt / m.SchrittNormal / (n.Schritt / n.SchrittNormal) : 1; dauer = Schrittdauer(n.Schritt * Math.Min(1, mal));
                if (Gleich(dauer, l[normal].Dauer)) { if (i == f.Rat.Nr) l[normal] = l[normal] with { Rat = true }; continue; }
            }
            int doppelt = l.FindIndex(x => x.Art == m.Art && Gleich(x.Dauer, dauer)); if (doppelt >= 0) { if (i == f.Rat.Nr) l[doppelt] = l[doppelt] with { Nr = i, Rat = true }; continue; }
            l.Add(new Szenenwahl(i, m.Art, was, dauer, Entscheidungstexte.Meinung(_t.E, ich, m, f.Gefahr[i], f.Grenze), i == f.Rat.Nr, EssenFehlt: m.EssenFehlt && m.ZumZiel, Eigentlich: m.Art is Was.MitDenAnderen or Was.Trennen && m.Eigentlich is { } tat ? Entscheidungstexte.Schluessel(tat) : null));
        }
        if (!g.Abwaerts && g.Naechste.Klettern && f.Moeglich[f.Rat.Nr].Summe is < 3 && l.All(x => x.Art != Was.Haken) && Ausstattung.Beste(g.Lebende.Select(x => x.Geher).ToArray(), Teil.Trittleitern) is null) l.Add(new Szenenwahl(-1, Was.Haken, Entscheidungstexte.Schluessel(Was.Haken), null, null, false, "szene.grund_keine_trittleitern"));
        return NurWennEsEtwasSagt(l.ToArray());
    }

    /// <summary>Womit jemand begründet, was er will. Wer umkehren oder warten will, dem macht am Weitergehen etwas Sorgen. Wer weiterwill, hat gutes Wetter, es nicht mehr weit oder findet den Rückweg schlimmer.</summary>
    private string Willgrund(Spielerfrage f, Mitglied wer, int nr)
    {
        var g = f.Gruppe; var p = wer.Jetzt(g.Jetzt); var m = f.Moeglich[nr]; var alle = g.Lebende.Select(l => l.Jetzt(g.Jetzt)).ToArray(); if (!m.ZumZiel || !Geht(m.Art)) { var hart = f.Moeglich.Where(x => x.ZumZiel && Geht(x.Art)).OrderBy(x => _t.E.Gefahr(p, x, alle)).FirstOrDefault(); return m.Art == Was.Warten && g.Abwaerts == false && hart is { Wetter: Bergwetter.Gut } ? "schnee" : hart is null ? "kein_weg" : _t.E.Sorge(p, hart, alle); }
        return !g.Abwaerts && _k.Gelaende!.Z[g.Auf.Stellen[^1].FeldBis] - _k.Gelaende.Z[g.Feld] <= _r.GipfelNahM ? "nicht_mehr_weit" : m.Wetter is Bergwetter.Gut or Bergwetter.Wind && !m.Nacht ? "wetter_haelt" : m.Nacht ? "keine_wahl" : "zeit_reicht";
    }
    private bool KannVerlieren(int? wer, string was) => _b.Gruppe is { } g && _t.KannVerlieren(g, wer ?? Erzaehler.Spieler, was);

    // ---- Warum er so entschieden hat -----------------------------------------------------------------------------------------------------------------

    /// <summary>Nur was auffällt: umkehren, umgehen, warten, biwakieren, mit Haken, eilen. Dass er weitergeht, muss er nicht erklären.</summary>
    private Alleingang? Grund(Beratung b)
    {
        var e = b.Beschluss; int ich = -1; for (int i = 0; i < b.Leute.Count; i++) if (b.Leute[i].Nummer == Erzaehler.Spieler) ich = i; if (e.Plan < 0 || e.Plan >= b.Moeglich[0].Count) return null; var plan = b.Moeglich[0][e.Plan];
        if (plan.Art is Was.Weiter or Was.Abstieg or Was.Allein or Was.Abseilen or Was.Bleiben) return null; var (tag, uhr) = Vorausschau.Zeit(b.Gruppe.Jetzt); string warum;
        if (b.Lage == Lagenart.Umkehrzeit && plan.Art == Was.Umkehren) warum = "szene.grund_umkehrzeit";
        else if (ich >= 0 && b.Moeglich[ich][e.Wuensche[ich].Nr].Art != plan.Art) warum = "szene.grund_andere";
        else
        {
            // Was ihm am Weitergehen am meisten Sorgen macht, zählt mit den Punkten aus P170
            var p = b.Leute[Math.Max(0, ich)]; var r = _t.E.R; var hart = b.Moeglich[Math.Max(0, ich)].Where(m => m.ZumZiel && Geht(m.Art)).OrderBy(m => _t.E.Gefahr(p, m, b.Leute)).FirstOrDefault(); if (hart is null) warum = "szene.grund_kein_weg";
            else
            {
                var sorgen = new (string Was, double Punkte)[] { ("szene.grund_wetter", r.Wetter(hart.Wetter)), ("szene.grund_nacht", hart.Nacht ? r.Nacht : 0), ("szene.grund_kraft", Math.Max(r.Rueckweg(hart.Rueckweg), p.Energie < 25 ? r.Rueckweg(1) : 0)), ("szene.grund_schwer", r.JePunktZuSchwer * Math.Max(0, -(hart.Summe ?? 0)) + r.JeFehlversuch * hart.Fehlversuche + r.Chance(hart.Chance)),
                    ("szene.grund_verletzt", r.Verletzung(p.Verletzt)), ("szene.grund_kaelte", r.Kaelte(Math.Max(p.Kalt, hart.KaltDanach.Kalt)) + (hart.KaltDanach.Erfroren > p.Verletzt ? r.Verletzung(hart.KaltDanach.Erfroren) : 0)), ("szene.grund_hoehe", r.Hoehe(p.Hoehenkrank)), ("szene.grund_anderer", b.Leute.Where(x => x != p).Select(x => r.Andere(x.WieSchlimm)).DefaultIfEmpty(0).Max()), ("szene.grund_vorrat", hart.VorratKnapp ? r.VorratKnapp : 0) };
                var groesste = sorgen.MaxBy(x => x.Punkte); warum = groesste.Punkte <= 0 ? "szene.grund_sicher" : groesste.Was;
            }
        }
        return new Alleingang(tag, uhr, b.Gruppe.Feld, plan.Art, warum);
    }

    // ---- Voreinstellung (P36) --------------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Bei leichten Touren "Frag mich, wenn es gefährlich wird", bei allen anderen "Selbst spielen". Leicht ist eine Tour, wenn der Kletterer an der schwersten Stelle auf dem Hin- und Rückweg noch drei Punkte besser ist. So viel braucht es auch, damit unterwegs keiner reden muss (P170).
    /// </summary>
    public static Spielweise Voreinstellung(Vorausschau v, Szenenregeln r, Mitglied spieler, Weg auf, Weg ab, DateTime wann)
    {
        double hoch = 0; foreach (var s in auf.Stellen) hoch = Math.Max(hoch, v.U.Rechnung.G.Z[s.FeldBis]); var (tag, uhr) = Vorausschau.Zeit(v.GuteZeit(wann, hoch).Date.AddHours(12));
        foreach (var s in auf.Stellen) if (s.Klettern && v.U.Rechnung.Summe(spieler.Geher, s, tag, uhr).Summe < r.LeichtAb) return Spielweise.Selbst; foreach (var s in ab.Stellen) if (s.Klettern && !s.Abseilen && v.U.Rechnung.Summe(spieler.Geher, s, tag, uhr, true).Summe < r.LeichtAb) return Spielweise.Selbst; return Spielweise.BeiGefahr;
    }

    // ---- Spielstand -------------------------------------------------------------------------------------------------------------------------------------

    internal JsonObject Speichern()
    {
        // Was die Tour in diesem Schritt schon gemeldet hat, gehört noch dazu
        Hole(); var o = new JsonObject { ["spieler"] = Erzaehler.Spieler, ["texte"] = Erzaehler.Speichern(), ["tagebuch"] = new JsonArray(Tagebuch.Select(s => (JsonNode?)s.Speichern()).ToArray()), ["wartet"] = new JsonArray(_wartet.Select(s => (JsonNode?)s.Speichern()).ToArray()), ["zuletzt"] = new JsonObject(_zuletzt.OrderBy(x => x.Key, StringComparer.Ordinal).Select(x => KeyValuePair.Create(x.Key, (JsonNode?)x.Value))), ["besucht"] = new JsonArray(_besucht.Order().Select(x => (JsonNode?)x).ToArray()), ["allein"] = new JsonArray(Alleingaenge.Select(a => (JsonNode?)new JsonArray(a.Tag.DayNumber, a.Uhr, a.Feld, (int)a.Was, a.Grund)).ToArray()) };
        if (Offen is { } s) o["offen"] = s.Nr; if (ZuEnde) o["ende"] = true; if (_wahl is { } w) o["wahl"] = new JsonArray((int)w.Was, w.Gefahr, w.Wert, w.Ab); if (_selbstGewaehlt) o["selbst"] = true; var b = new JsonObject { ["begonnen"] = _b.Begonnen, ["seil"] = _b.SeilJetzt, ["art"] = _b.ArtJetzt, ["tote"] = new JsonArray(_b.Verabschiedet.Select(x => (JsonNode?)x).ToArray()), ["bei"] = new JsonArray(_b.Erreicht.Select(x => (JsonNode?)x).ToArray()), ["vorhersage"] = _b.Vorhersagetag, ["morgen"] = (int)_b.FuerMorgen };
        if (_b.Gefragt is { } q) b["gefragt"] = new JsonArray(q.Ab, q.Wert); if (_b.AlleinSeit is { } a1) b["allein_seit"] = a1; if (_b.AbSeit is { } a2) b["ab_seit"] = a2; if (_b.SturmSeit is { } a3) b["sturm_seit"] = a3; if (_b.Fehlversuche > 0) b["fehl"] = _b.Fehlversuche; if (_b.Zuletzt.Count > 0) b["zuletzt"] = new JsonObject(_b.Zuletzt.OrderBy(x => x.Key).Select(x => KeyValuePair.Create(x.Key.ToString(System.Globalization.CultureInfo.InvariantCulture), (JsonNode?)x.Value))); if (_b.Beruhigt.Count > 0) b["beruhigt"] = new JsonArray(_b.Beruhigt.OrderBy(x => x.Key).Select(x => (JsonNode?)new JsonArray(x.Key, x.Value)).ToArray()); o["blick"] = b; return o;
    }

    internal static Szenenfolge Laden(JsonObject o, Spielkern kern, Bergtour tour, Szenenregeln regeln, Bergnamen namen)
    {
        var f = new Szenenfolge(kern, tour, regeln, namen, o["spieler"]!.GetValue<int>()); f.Erzaehler.Laden(o["texte"]!.AsObject()); f.Tagebuch.AddRange(o["tagebuch"]!.AsArray().Select(x => Szene.Laden(x!))); f._wartet.AddRange(o["wartet"]!.AsArray().Select(x => Satz.Laden(x!))); foreach (var (k, v) in o["zuletzt"]!.AsObject()) f._zuletzt[k] = v!.GetValue<double>(); foreach (var x in o["besucht"]!.AsArray()) f._besucht.Add(x!.GetValue<int>());
        foreach (var x in o["allein"]!.AsArray()) f.Alleingaenge.Add(new(DateOnly.FromDayNumber(x![0]!.GetValue<int>()), x[1]!.GetValue<double>(), x[2]!.GetValue<int>(), (Was)x[3]!.GetValue<int>(), x[4]!.GetValue<string>())); if (o["offen"] is { } nr) f.Offen = f.Tagebuch[nr.GetValue<int>()]; f.ZuEnde = o["ende"] is not null; if (o["wahl"] is JsonArray w) f._wahl = ((Was)w[0]!.GetValue<int>(), w[1]!.GetValue<double>(), w[2]!.GetValue<int>(), w[3]!.GetValue<bool>()); f._selbstGewaehlt = o["selbst"] is not null;
        var b = o["blick"]!; f._b.Verabschiedet.AddRange(b["tote"]!.AsArray().Select(x => x!.GetValue<int>())); f._b.Erreicht.AddRange(b["bei"]?.AsArray().Select(x => x!.GetValue<int>()) ?? Array.Empty<int>()); f._b.Vorhersagetag = b["vorhersage"]!.GetValue<DateTime>(); f._b.FuerMorgen = (Phase)b["morgen"]!.GetValue<int>(); if (b["gefragt"] is JsonArray q) f._b.Gefragt = (q[0]!.GetValue<bool>(), q[1]!.GetValue<int>()); f._b.AlleinSeit = b["allein_seit"]?.GetValue<DateTime>(); f._b.SturmSeit = b["sturm_seit"]?.GetValue<DateTime>(); f._b.Fehlversuche = b["fehl"]?.GetValue<int>() ?? 0; if (b["zuletzt"] is JsonObject zu) foreach (var (k, v) in zu) f._b.Zuletzt[int.Parse(k, System.Globalization.CultureInfo.InvariantCulture)] = v!.GetValue<string>(); if (b["beruhigt"] is JsonArray be) foreach (var v in be) f._b.Beruhigt[v![0]!.GetValue<int>()] = v[1]!.GetValue<int>(); f._b.AbSeit = b["ab_seit"]?.GetValue<DateTime>();
        if (b["begonnen"]!.GetValue<bool>()) f._b.Fortsetzen(b["seil"]?.GetValue<int>(), b["art"]?.GetValue<int>()); return f;
    }
}
