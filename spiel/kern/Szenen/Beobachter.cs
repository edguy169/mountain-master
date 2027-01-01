using MountainMaster.Kern.Bewegung;
using Bergereignis = MountainMaster.Kern.Entscheiden.Bergereignis;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Szenen;

/// <summary>Ein Ereignis mit dem, was nur für den passenden Satz wichtig ist.</summary>
public sealed record Beobachtung(Bergereignis E, string? Zustand = null, string? Unterkunft = null);

/// <summary>
/// Ein Ereignis ist eine Lage, die sich gerade geändert hat (P39). Der Beobachter vergleicht nach jedem Schritt der Tour, was vorher war und was jetzt ist, und macht daraus Ereignisse für die Gruppe des Spielers.
/// Er rechnet nichts Neues aus und würfelt nicht mit dem Würfel des Spiels. Gemeldet wird nur, was der Kletterer des Spielers oder einer neben ihm bemerkt.
/// </summary>
public sealed class Beobachter
{
    private readonly Spielkern _k; private readonly Bergtour _t; private readonly Szenenregeln _r; private readonly int _spieler; private readonly FesterWurf _wurf;
    private Bild? _vor; private readonly List<(Mitglied Wer, Unfall Was)> _unfaelle = new(); private readonly List<Beratung> _beratungen = new();
    /// <summary>Alle Beratungen seit dem letzten Mal, für die Gründe im Bericht.</summary>
    public List<Beratung> Beraten { get; } = new();

    public Beobachter(Spielkern kern, Bergtour tour, Szenenregeln regeln, int spieler)
    {
        (_k, _t, _r, _spieler) = (kern, tour, regeln, spieler); _wurf = new FesterWurf($"momente|{kern.Welt?.Wetter.Saat}|{spieler}|{tour.Verlauf.Beginn.DayNumber}");
        tour.Verunglueckt += (g, m, u) => { if (Dabei(g)) _unfaelle.Add((m, u)); }; tour.Nachgesehen += b => { if (Dabei(b.Gruppe)) _beratungen.Add(b); };
    }

    public bool Dabei(Berggruppe g) { foreach (var l in g.Leute) if (l.Nummer == _spieler) return true; return false; }
    public Berggruppe? Gruppe { get { foreach (var g in _t.Gruppen) if (Dabei(g)) return g; return null; } }

    /// <summary>Nach dem Laden: Von hier an wird wieder verglichen, ohne dass alles noch einmal neu aussieht.</summary>
    internal void Fortsetzen(int? seil, int? art) { if (Gruppe is not { } g) return; _vor = Nimm(g); (_vor.Seil, _vor.Art) = ((Seilart?)seil, (Fortbewegung?)art); }
    internal bool Begonnen => _vor is not null; internal int? SeilJetzt => (int?)_vor?.Seil; internal int? ArtJetzt => (int?)_vor?.Art;

    /// <summary>So war es vor dem Schritt.</summary>
    private sealed class Bild
    {
        public DateTime Jetzt; public int Feld, Stelle, Stuecke; public bool Abwaerts, Dunkel, Klettert; public Weg Weg = null!; public Bergwetter Wetter; public Seilart? Seil; public Fortbewegung? Art; public Gruppenstand Stand;
        public Dictionary<string, int?> Lage = new(StringComparer.Ordinal); public Dictionary<int, Mensch> Leute = new();
    }
    private readonly record struct Mensch(bool Lebt, double Energie, double Verfassung, double Rationen, Stufe Panik, HashSet<string> Kaputt);

    private Bild Nimm(Berggruppe g)
    {
        var st = g.Naechste; var w = _t.V.Lage(g.Feld, g.Jetzt);
        var b = new Bild { Jetzt = g.Jetzt, Feld = g.Feld, Stelle = g.Stelle, Abwaerts = g.Abwaerts, Dunkel = w.Dunkel, Klettert = st.Klettern && g.Stelle < g.Weg.Stellen.Count, Weg = g.Weg, Wetter = Vorausschau.Grob(w), Stuecke = _t.Verlauf.Stuecke.Count, Stand = g.Stand, Seil = _vor?.Seil, Art = _vor?.Art };
        foreach (var l in g.Leute) b.Leute[l.Nummer] = new Mensch(l.Lebt, l.Koerper.Energie, l.Koerper.Verfassung, l.Rationen, l.Gemuet.InPanik(g.Jetzt), l.Geher.Ausstattung.Alle.Where(x => x.Geraet.Zustand == Geraetezustand.Kaputt).Select(x => x.Teil).ToHashSet(StringComparer.Ordinal));
        if (g.Stand == Gruppenstand.Unterwegs && g.Stelle < g.Weg.Stellen.Count) Bedingungen(g, st, w, b.Lage); return b;
    }

    // ---- Was am nächsten Stück auffällt -----------------------------------------------------------------------------------------------------------

    /// <summary>Boden, Wetter und erkannte Gefahren an der nächsten Stelle, je Ereignis und wer es sieht.</summary>
    private void Bedingungen(Berggruppe g, Stelle st, Wetterlage w, Dictionary<string, int?> aus)
    {
        var r = _t.V.U.Rechnung; var G = r.G; var (tag, uhr) = Vorausschau.Zeit(g.Jetzt); int f = st.Glieder[st.Glieder.Length / 2].Feld; var welt = _k.Welt!; var leute = g.Lebende.ToArray(); if (leute.Length == 0) return;
        void Ja(string kennung, bool gilt, int? wer = null) { if (gilt) aus[kennung] = wer; }
        bool firn = r.IstFirn(f), eis = r.IstEis(f) || G.Eis[f] >= 3, fels = G.Fels[f] >= 2 && G.Eis[f] == 0, weich = (firn || eis) && r.EisIstWeich(f, tag, uhr); var tief = r.V.Schnee(tag, uhr).Stufe(f);
        Ja("berg.firn_hart", firn && !st.Klettern && !weich && w.Gefroren && tief == Schneestufe.Keiner && r.NochFirn(f, tag, uhr)); Ja("berg.schnee_weich", firn && weich && r.NochFirn(f, tag, uhr)); Ja("berg.blankeis", firn && !r.NochFirn(f, tag, uhr)); Ja("berg.bruchharsch", (firn || tief > 0) && r.V.Bruchharsch(f, tag, uhr));
        Ja("berg.fels_vereist", fels && w.Vereist && w.Nass > 0); Ja("berg.fels_nass", fels && !w.Vereist && w.Nass > 0); Ja("berg.fels_bruechig", fels && st.Klettern && r.Festigkeit(f, tag) >= 3);
        Ja("berg.eis_weich", eis && !firn && st.Klettern && w.Grad > 0); Ja("berg.eis_hart", eis && st.Klettern && w.Grad < _r.EisHartUnter);
        Ja("berg.spuren", !st.Klettern && tief >= Schneestufe.Knietief, leute.MaxBy(l => l.Koerper.Koennen(Faehigkeit.Kraft))!.Nummer);
        // Eine Spur, die nicht von ihnen selbst ist
        Ja("berg.fremde_spur", !g.Abwaerts && r.AufSchnee(f, tag, tief) && welt.Spuren.Stand(f, tag, uhr) == Spurstand.Gut && _t.Verlauf.Stuecke.All(x => Array.IndexOf(x.Felder, f) < 0));
        var u = welt.Luft(f, tag, uhr); Ja("berg.grosse_kaelte", u.Gefuehlt < _r.KaelteUnter); Ja("berg.hitze", w.Grad >= _r.HitzeAb);
        if (r.Stecken is { } s && st.Klettern && !g.Abwaerts) { var x = s.An(f); Ja("berg.haken_stecken", x.Plaetze > 0 && x.Gut * 2 >= x.Plaetze); Ja("berg.alte_haken", x.Plaetze > 0 && x.Alt > x.Gut); }
        // Eine Warnung gibt es nur, wenn sie jemand erkennt (P104). Es zählt der, der am besten schätzt
        bool stein = false, lawine = false, serac = false; int spalten = 0; bool kluft = false; foreach (var y in st.Glieder) { stein |= G.StufeStein[y.Feld] >= _r.GefahrAb; lawine |= G.StufeLawine[y.Feld] >= _r.GefahrAb; serac |= G.StufeSerac[y.Feld] >= _r.GefahrAb; spalten = Math.Max(spalten, G.Spalten[y.Feld]); kluft |= G.Randkluft[y.Feld] != 0; }
        int? Sieht(Gefahrenart was, byte[]? stufe) { Mitglied? m = null; foreach (var l in leute) if ((m is null || l.Koerper.Koennen(Faehigkeit.Risiko) > m.Koerper.Koennen(Faehigkeit.Risiko)) && (l.Karte is not { } k || st.Glieder.Any(y => (stufe is null || stufe[y.Feld] >= _r.GefahrAb) && k.Gefahr(y.Feld) != Wissensstufe.Grau && (was == Gefahrenart.Keine || (k.Uebersehen(y.Feld) & was) == 0)))) m = l; return m?.Nummer; }
        void Warnt(string kennung, bool gibt, Gefahrenart was, byte[]? stufe) { if (gibt && Sieht(was, stufe) is { } wer) aus[kennung] = wer; }
        if (stein && w.Gefroren) { if (Sieht(Gefahrenart.Steinschlag, G.StufeStein) is not null) aus["berg.rinne_ruhig"] = null; } else Warnt("berg.steinschlag_voraus", stein, Gefahrenart.Steinschlag, G.StufeStein);
        Warnt("berg.lawinenhang_voraus", lawine && r.V.Schnee(tag, uhr).Neuschnee(f) >= 10, Gefahrenart.Lawine, G.StufeLawine); Warnt("berg.serac_voraus", serac, Gefahrenart.Serac, G.StufeSerac); Warnt("berg.spalten_voraus", spalten >= 2, Gefahrenart.Keine, null); Ja("berg.randkluft", kluft); Ja("berg.schneebruecke", spalten > 0 && r.AufSchnee(f, tag, tief) && !st.Klettern);
        Mitglied? we = null; foreach (var l in leute) if (st.Glieder.Any(y => _t.V.U.Gefahren.Wechten.Haengt(y.Feld, tag) > 0 && _t.V.U.Gefahren.SiehtWechte(l.Geher, y.Feld, tag, w.SchlechteSicht))) { we = l; break; }
        if (we is not null) aus["berg.wechte_voraus"] = we.Nummer;
        if (_t.V.Erwartet(g.Feld, g.Jetzt, g.Jetzt.AddHours(6), _t.V.MerktStunden(leute)) is var kommt && Vorausschau.Grob(w) is Bergwetter.Gut or Bergwetter.Wind && kommt is Bergwetter.Schnee or Bergwetter.WindSchnee or Bergwetter.Sturm or Bergwetter.Gewitter) aus["berg.wetter_kippt"] = leute.MaxBy(l => l.Koerper.Koennen(Faehigkeit.Risiko))!.Nummer;
        foreach (var l in leute) { if (r.LastAnteil(l.Geher, st, tag, uhr) > _r.LastAb) { aus["berg.last_zu_schwer"] = l.Nummer; break; } }
        if (!g.Abwaerts && G.Z[g.Auf.Stellen[^1].FeldBis] - G.Z[g.Feld] <= _r.GipfelNahM && g.Geschafft > .6) aus["berg.gipfel_nah"] = null;
        if (g.Neuland && st.Klettern && !g.Abwaerts) aus["berg.neue_linie"] = null;
    }

    // ---- Vergleichen ------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Alles, was seit dem letzten Mal passiert ist, in der Reihenfolge der Zeit. Danach sind die Listen der Tour leer.</summary>
    public List<Beobachtung> Schau()
    {
        var aus = new List<Beobachtung>(); var g = Gruppe; if (g is null) { _t.Ereignisse.Clear(); _t.Meldungen.Clear(); return aus; }
        // Meist ist gerade ein anderes Team dran, dann hat sich hier nichts getan
        if (_vor is { } v && v.Jetzt == g.Jetzt && v.Stand == g.Stand && v.Stelle == g.Stelle && ReferenceEquals(v.Weg, g.Weg) && v.Stuecke == _t.Verlauf.Stuecke.Count && _t.Ereignisse.Count + _t.Meldungen.Count + _unfaelle.Count + _beratungen.Count == 0) return aus;
        // Beim ersten Mal gibt es noch kein Vorher
        var vor = _vor; bool erst = vor is null; vor ??= Nimm(g); var jetzt = Nimm(g); var leute = g.Leute.ToDictionary(l => l.Nummer); var (tag, uhr) = Vorausschau.Zeit(g.Jetzt); int feld = g.Feld;
        void Neu(string kennung, int? wer = null, object[]? werte = null, int? wen = null, string? zustand = null, string? unterkunft = null, DateTime? wann = null, int? wo = null)
        {
            var (d, h) = wann is { } z ? Vorausschau.Zeit(z) : (tag, uhr); var p = wen is { } b ? new[] { wer!.Value, b } : wer is { } a ? new[] { a } : null; aus.Add(new(Bergereignis.Neu(kennung, d, h, wo ?? feld, p, werte, bemerkt: g.Leute.Select(l => l.Nummer).ToArray()), zustand, unterkunft));
        }
        var tour = _t.Ereignisse.Where(e => e.Bemerkt is null || e.Bemerkt.Contains(_spieler)).OrderBy(e => e.Tag).ThenBy(e => e.Uhr).ToArray();      // nach einer Teilung rechnet erst die eine, dann die andere Gruppe (FIX-13, Fund 108)
        _t.Ereignisse.Clear(); var meldungen = _t.Meldungen.Where(m => leute.ContainsKey(m.Kletterer)).ToArray(); _t.Meldungen.Clear();
        var unfaelle = _unfaelle.ToArray(); _unfaelle.Clear(); var beraten = _beratungen.ToArray(); _beratungen.Clear(); Beraten.AddRange(beraten);

        // 1 Was die Tour selbst meldet, genauer gesagt, wo es geht
        int abgestuerzt = tour.Count(e => e.Kennung == "berg.absturz"), spalte = tour.Count(e => e.Kennung == "berg.in_der_spalte"); var schon = new HashSet<string>(StringComparer.Ordinal); int n = 0;
        foreach (var e in tour)
        {
            string k = e.Kennung; int? wer = e.Beteiligte.Count > 0 ? e.Beteiligte[0] : null; var u = k is "berg.beinahe" or "berg.in_der_spalte" ? unfaelle.Skip(n).FirstOrDefault(x => x.Wer.Nummer == wer && (k == "berg.beinahe" ? x.Was.Ursache == Unfallursache.Sturz && x.Was.Folge == Unfallfolge.Heil : x.Was.Ursache == Unfallursache.Spalte)) : default;
            var wann = e.Tag.ToDateTime(TimeOnly.MinValue).AddHours(e.Uhr); void Statt(string anders, int? w = null, object[]? werte = null, int? wen = null, string? unterkunft = null) => Neu(anders, w, werte, wen, null, unterkunft, wann, e.Feld);
            switch (k)
            {
                case "berg.beinahe" when u.Was is { Gehalten: true } && Haelt(g, wer!.Value) is { } h: Statt("berg.sturz_gehalten", wer, null, h); break;
                case "berg.beinahe" when u.Was is { Gehalten: false } && _t.V.U.Rechnung.IstFirn(e.Feld): Statt("berg.firn_gefangen", wer); break;
                case "berg.absturz" when abgestuerzt > 1: if (schon.Add(k)) Statt("berg.absturz_seilschaft", wer); break;
                case "berg.in_der_spalte" when spalte > 1: if (schon.Add(k)) Statt("berg.beide_in_der_spalte", wer); break;
                case "berg.in_der_spalte" when u.Was is { Gehalten: true }: Statt("berg.spalte_gehalten", wer); break;
                case "berg.gescheitert" when g.Seile.Any(s => s.Fehlversuche >= 3 && s.Leute.Any(l => l.Nummer == wer)): Statt("berg.gescheitert_wieder", wer); break;
                case "berg.platz_erreicht" when g.Abwaerts && e.Werte[0] is int ziel and >= 0 && _k.Gelaende!.Orte[ziel].Art == "gipfel": break;
                case "berg.platz_erreicht" when Markant(e.Werte[0]) is var (allein, eigen) && (allein || eigen): if (!allein) aus.Add(new(e)); Statt("berg.markante_stelle", null, new[] { e.Werte[0] }); break;
                case "berg.zurueck" when _t.Verlauf.Stuecke.Count == 0: break;               // sie sind gar nicht erst losgegangen
                case "berg.zurueck" when g.Leute.Any(l => !l.Lebt) || _t.Verlauf.Teilnehmer.Count > g.Leute.Count && _t.Gruppen.Any(x => x != g && x.Stand is Gruppenstand.BrauchtHilfe or Gruppenstand.AlleTot or Gruppenstand.SitztFest): Statt("berg.zurueck_ohne", null, new[] { e.Werte[0] }); break;
                case "berg.zurueck" when !g.Werktag && (g.Daheim >= 0 ? g.Daheim : g.Weg.Stellen[^1].FeldBis) != _t.Verlauf.Ausgangspunkt: Statt("berg.unten_im_tal"); Statt("berg.tour_zu_ende"); break;      // drüben im Tal, die Heimfahrt ist ein Satz
                case "berg.zurueck": aus.Add(new(e)); Statt(g.Werktag ? "berg.tag_zu_ende" : "berg.tour_zu_ende"); break;
                case "berg.wetter_besser" when vor.Wetter == Bergwetter.Sturm: Statt("berg.sturm_vorbei"); break;
                case "berg.wetter_besser" when vor.Wetter == Bergwetter.Nebel: Statt("berg.sicht_frei"); break;
                case "berg.biwak_im_seil": aus.Add(new(e, null, Bett(g))); break;
                case "berg.gipfel": aus.Add(new(e)); Oben(g, Statt); break;
                case "berg.route_zu_ende" or "berg.route_fertig": aus.Add(new(e)); if (g.Lebende.FirstOrDefault(l => l.Nummer != _spieler) is { } spricht) Statt("berg.gipfel_worte", spricht.Nummer); break;
                default: aus.Add(new(e)); break;
            }
        }
        // 2 Körper
        foreach (var m in meldungen)
        {
            string? z = m.Zustand is { } a ? Erzaehler.Wort(a) : null; bool lebt = leute[m.Kletterer].Lebt; if (!lebt) continue;
            string? k = m.Was switch
            {
                Koerperereignis.Taub => "berg.kalt", Koerperereignis.Erfroren => "berg.erfroren", Koerperereignis.Unterkuehlt => "berg.unterkuehlt", Koerperereignis.Hoehenkrank => m.Stufe == Stufe.Leicht ? "berg.kopfweh" : "berg.hoehenkrank", Koerperereignis.Oedem => "berg.oedem",
                Koerperereignis.OedemVorbei => "berg.tiefer_besser", Koerperereignis.Geheilt => "berg.besser", Koerperereignis.Erschoepft => "berg.erschoepft", Koerperereignis.Zusammengebrochen => "berg.leer", Koerperereignis.FlascheLeer => "berg.flasche_leer", Koerperereignis.Durchnaesst => "berg.durchnaesst",
                Koerperereignis.Verletzt when m.Zustand == Zustandsart.Rippen && unfaelle.All(x => x.Wer.Nummer != m.Kletterer) => "berg.rippe_vom_husten", Koerperereignis.Schlimmer => m.Zustand == Zustandsart.OffeneWunde ? "berg.wunde_entzuendet" : "berg.wird_schlimmer",
                Koerperereignis.Krank => m.Zustand switch { Zustandsart.Hitze => "berg.hitze_krank", Zustandsart.Schneeblindheit => "berg.schneeblind", Zustandsart.Hunger => "berg.hunger", Zustandsart.Durst => "berg.durst", _ => "berg.krank" }, _ => null,
            };
            if (k is not null) Neu(k, m.Kletterer, zustand: z);
        }
        // 3 Unterwegs: was sie wirklich getan haben
        var stuecke = _t.Verlauf.Stuecke; var seil = vor.Seil; var art = vor.Art; bool gegangen = false;
        for (int i = vor.Stuecke; i < stuecke.Count; i++)
        {
            var s = stuecke[i]; if (Array.IndexOf(s.Leute, _spieler) < 0) continue; gegangen = true; bool klettern = s.Art != Fortbewegung.Gehen; var ab = s.Tag.ToDateTime(TimeOnly.MinValue).AddHours(s.Uhr); int f = s.Felder[0]; int erster = s.Leute[0];
            if (seil is null && !klettern && !s.Abwaerts) Neu("berg.zustieg", wann: ab, wo: f);
            if (s.Art == Fortbewegung.Abseilen) { if (art != Fortbewegung.Abseilen) Neu("berg.abseilen", wann: ab, wo: f); }
            else if (s.Seil != Seilart.OhneSeil && (seil is null or Seilart.OhneSeil) && leute.Values.Any(l => l.Geher.Ausstattung.Hat(Bewegung.Teil.Seil))) Neu("berg.ans_seil", wann: ab, wo: f);
            else if (klettern && s.Seil == Seilart.OhneSeil && s.Wert >= 3 && _k.Gelaende!.Steil[f] >= _r.SteilOhneSeil) Neu("berg.ohne_seil", _spieler, wann: ab, wo: f);
            else if (klettern && s.Abwaerts && s.Wert >= 4) Neu("berg.abklettern", wann: ab, wo: f);
            if (klettern && s.Art != Fortbewegung.Pendeln && !s.Abwaerts && s.Seil == Seilart.Gesichert && s.Wert >= 4 && s.Leute.Length > 1 && s.Felder.Count(x => _t.V.U.Rechnung.Risse(x) >= 3) * 2 > s.Felder.Length) Neu("berg.kaum_sicherung", erster, wann: ab, wo: f);
            if (s.FixseilGelegt > 0) Neu("berg.fixseil_liegt", wann: ab, wo: f);
            if (vor.Dunkel && jetzt.Dunkel) Neu("berg.dunkel_weiter", wann: ab, wo: f);
            if (s.Geschafft && klettern && Gefragt is { } q && q.Ab == s.Abwaerts && s.Wert >= q.Wert && s.Art != Fortbewegung.Abseilen) { Neu("berg.stelle_geschafft", erster); Gefragt = null; }
            (seil, art) = (s.Seil, s.Art);
        }
        jetzt.Seil = seil; jetzt.Art = art;
        // 4 Was sich geändert hat
        if (g.Stand == Gruppenstand.Unterwegs)
        {
            foreach (var (k, wer) in jetzt.Lage) if (erst || !vor.Lage.ContainsKey(k)) Neu(k, wer, k == "berg.gipfel_nah" ? new object[] { OrtAn(g.Auf.Stellen[^1].FeldBis) } : null);
            if (gegangen && jetzt.Lage.ContainsKey("berg.spuren") && vor.Lage.TryGetValue("berg.spuren", out var spurt) && g.Lebende.Count() > 1) Neu("berg.spuren_wechsel", g.Lebende.First(l => l.Nummer != spurt).Nummer);
            if (jetzt.Klettert && !jetzt.Abwaerts && (erst || !vor.Klettert) && (g.Naechste.Linie ?? g.Auf.Route?.Id) is var linie) Neu("berg.einstieg", werte: new object[] { linie ?? "" });
            var G = _k.Gelaende!; if (erst || G.Baustein[jetzt.Feld] != G.Baustein[vor.Feld]) Neu("berg.gelaende_neu");
            if (g.Seile.Any(s => s.Lauf.Verfehlt == true && s.Leute.Any(l => l.Nummer == _spieler)) && gegangen) Neu("berg.verstiegen", g.Seile.First(s => s.Leute.Any(l => l.Nummer == _spieler)).Leute.First(l => l.Lebt || true).Nummer);
            if (gegangen && jetzt.Jetzt > vor.Jetzt && vor.Dunkel != jetzt.Dunkel) { var (von, bis) = _t.V.Hell(g.Jetzt); DateTime Wann(DateTime z) { while (z > jetzt.Jetzt) z = z.AddDays(-1); return z < vor.Jetzt ? jetzt.Jetzt : z; } if (jetzt.Dunkel) Neu("berg.wird_dunkel", werte: new object[] { bis.TimeOfDay.TotalHours }, wann: Wann(bis)); else Neu("berg.wird_hell", werte: new object[] { von.TimeOfDay.TotalHours }, wann: Wann(von)); }
        }
        // 5 Nacht und Morgen
        if (!erst && !gegangen && _t.Verlauf.Rasten.Count > 0 && _t.Verlauf.Rasten[^1] is var rast && rast.Leute.Contains(_spieler) && (g.Jetzt - vor.Jetzt).TotalHours >= 3 && _t.V.Lage(g.Feld, vor.Jetzt.AddHours((g.Jetzt - vor.Jetzt).TotalHours / 2)).Dunkel && g.Stand == Gruppenstand.Unterwegs)
        {
            string? bett = Bett(g); if (bett == "schneehoehle") Neu("berg.schneehoehle", wann: vor.Jetzt.AddHours(2)); else if (bett == "windmauer") Neu("berg.windmauer", wann: vor.Jetzt.AddHours(1)); Neu("berg.nacht", unterkunft: bett, wann: g.Jetzt.AddHours(-4)); if (!jetzt.Dunkel) Neu("berg.morgen", unterkunft: Bett(g));
            if (jetzt.Wetter is Bergwetter.Sturm or Bergwetter.Gewitter or Bergwetter.WindSchnee && _t.Verlauf.Rasten.Where(x => x.Feld == g.Feld && x.Leute.Contains(_spieler)).Select(x => x.Von).Distinct().Count() is >= 2 and var naechte) Neu("berg.sitzen_fest", werte: new object[] { naechte });
        }
        // 6 Kopf, Kraft und Vorrat
        foreach (var l in g.Leute)
        {
            if (!vor.Leute.TryGetValue(l.Nummer, out var p) || !p.Lebt || !l.Lebt) continue; var m = jetzt.Leute[l.Nummer];
            if (p.Energie >= _r.MuedeUnter && m.Energie < _r.MuedeUnter) Neu("berg.muede", l.Nummer); if (p.Panik != Stufe.Keine && m.Panik == Stufe.Keine) Neu("berg.panik_vorbei", l.Nummer);
            if (p.Verfassung >= 10 && m.Verfassung < 10) Neu("berg.will_nur_runter", l.Nummer); else if (p.Verfassung >= 20 && m.Verfassung < 20) Neu("berg.kopf_muede", l.Nummer); else if (p.Verfassung >= 40 && m.Verfassung < 40) Neu("berg.zoegert", l.Nummer);
            if (p.Rationen > 0 && m.Rationen <= 0) Neu("berg.vorrat_leer"); foreach (string teil in m.Kaputt) if (!p.Kaputt.Contains(teil)) Neu("berg.teil_kaputt", l.Nummer, new object[] { teil });
            if (erst && l.Geher.Ausstattung.Alle.Any(x => x.Geraet.Zustand == Geraetezustand.Angeschlagen)) Neu("berg.teil_alt", l.Nummer);
        }
        // 7 Wer weitergeht, lässt die Toten zurück
        // Abschied nimmt nur, wer bei ihm war. Solange noch keiner weiß, was mit dem Gestürzten ist, steht auch noch nichts davon da (FIX-14, Punkt 39)
        foreach (var e in tour) if (e.Kennung is "berg.bei_ihm" or "berg.ausgegraben" or "berg.gefunden_tot" && e.Beteiligte.Count > 0 && !Erreicht.Contains(e.Beteiligte[^1])) Erreicht.Add(e.Beteiligte[^1]);
        if (gegangen && g.Unglueck is null) foreach (var tot in g.Leute.Where(l => !l.Lebt && !Verabschiedet.Contains(l.Nummer)).ToArray()) { Verabschiedet.Add(tot.Nummer); if (WarBei(tot) && g.Lebende.FirstOrDefault(l => l.Nummer != _spieler) is { } wer) Neu("berg.abschied", wer.Nummer, wen: tot.Nummer); }
        if (gegangen && Verabschiedet.Count > 0 && g.Lebende.FirstOrDefault(l => l.Gemuet.Trauer > 0) is { } traurig) Neu("berg.trauert", traurig.Nummer, wen: Verabschiedet[^1]);
        if (vor.Leute.Count > 1 && g.Leute.Count(l => l.Lebt) == 0 && abgestuerzt < 2) Neu("berg.seilschaft_tot");
        // 8 Beraten
        foreach (var b in beraten) Beratung(b, Neu);
        // 9 Vorhersage, einmal am Tag. Am Berg kommt sie nur mit dem Funkgerät
        if (g.Jetzt.Hour >= 5 && g.Jetzt.Date != Vorhersagetag.Date && g.Funk && g.Lebende.Any())
        {
            var welt = _k.Welt!; var d = DateOnly.FromDateTime(g.Jetzt); var x = welt.Vorhersage.Fuer(welt.Zone, d, 1, Wetterquelle.Radio, g.Lebende.Max(l => l.Koerper.Koennen(Faehigkeit.Risiko)));
            if (Vorhersagetag.Date == g.Jetzt.Date.AddDays(-1) && FuerMorgen == Phase.Gut && x[0] != Phase.Gut) Neu("berg.vorhersage_falsch"); else if (x[0] == Phase.Gut && x[1] != Phase.Gut) Neu("berg.vorhersage_schlecht"); (Vorhersagetag, FuerMorgen) = (g.Jetzt, x[1]);
        }
        // 10 Lange allein, langer Abstieg, stille Momente
        if (g.Lebende.Count() == 1) { AlleinSeit ??= g.Jetzt; if ((g.Jetzt - AlleinSeit.Value).TotalHours >= _r.AlleinAb && gegangen) Neu("berg.allein", g.Lebende.First().Nummer); } else AlleinSeit = null;
        if (gegangen && g.Abwaerts) { if (!vor.Abwaerts || AbSeit is null) AbSeit = vor.Jetzt; if ((g.Jetzt - AbSeit.Value).TotalHours >= _r.AbstiegLangAb) Neu("berg.abstieg_lang"); }
        if (gegangen && jetzt.Wetter == Bergwetter.Gut && g.Stand == Gruppenstand.Unterwegs && g.Leute.All(l => l.Lebt && l.Koerper.Energie >= 30 && !l.Koerper.Leiden.Any(x => Koerperregeln.IstVerletzung(x.Art) && x.Stufe >= Stufe.Mittel)) && _wurf[_t.Verlauf.Stuecke.Count] < _r.MomentChance)
            if (g.Lebende.FirstOrDefault(l => l.Nummer != _spieler) is { } witzig && _wurf[100000 + _t.Verlauf.Stuecke.Count] < .5) Neu("berg.heiterer_moment", witzig.Nummer); else Neu("berg.ruhiger_moment", werte: new object[] { OrtAn(g.Feld) });
        else if (gegangen && jetzt.Wetter is Bergwetter.Gut or Bergwetter.Wind && !jetzt.Klettert && !vor.Klettert && !jetzt.Dunkel) Neu("berg.leicht_voran");
        _vor = jetzt; return aus;
    }

    /// <summary>Über diese Stelle hat der Spieler zuletzt nachgedacht. Ist sie geschafft, darf er sich freuen.</summary>
    public (bool Ab, int Wert)? Gefragt { get; set; }
    /// <summary>Lag der Tote dort, wo die anderen waren? Wer ungehalten abstürzt oder unter dem Schnee liegt, ist weg, bis jemand bei ihm war.</summary>
    private bool WarBei(Mitglied tot) => Erreicht.Contains(tot.Nummer) || !(Notfall.Verschollenregeln.Begraben(tot.Koerper.Ursache) || tot.Koerper.Ursache == Todesursache.Sturz && _t.Verlauf.Vorfaelle.LastOrDefault(v => v.Kletterer == tot.Nummer && v.Art == Leiten.Vorfallart.Tot) is not { Halt: Bewegung.Sturzhalt.Gehalten });
    internal readonly List<int> Erreicht = new();
    internal readonly List<int> Verabschiedet = new(); internal DateTime Vorhersagetag; internal Phase FuerMorgen; internal DateTime? AlleinSeit, AbSeit;

    private object OrtAn(int feld) { var o = _k.Gelaende!.OrteAmFeld(feld); return o.Count > 0 ? o[0] : -1 - feld; }
    /// <summary>Wer ihn am Seil gehalten hat: der Partner, bei dreien der Nächste.</summary>
    private static int? Haelt(Berggruppe g, int wer) { foreach (var s in g.Seile) if (s.Leute.Any(l => l.Nummer == wer)) foreach (var l in s.Leute) if (l.Nummer != wer && l.Lebt) return l.Nummer; return null; }
    private string? Bett(Berggruppe g) { var l = g.Lebende.ToArray(); return l.Length == 0 ? null : Erzaehler.Wort(Lagertexte.Schluessel(_t.V.Nachtlager(l, g.Feld, g.Zelt, g.Jetzt).Was)); }

    /// <summary>Hat die Stelle einen eigenen Satz, oder steht sie nur als Merkpunkt in der Karte?</summary>
    private (bool Allein, bool Eigen) Markant(object ort)
    {
        if (ort is not int nr || nr < 0) return default; var o = _k.Gelaende!.Orte[nr]; if (o.Art is "gipfel" or "huette" or "lager" or "ort") return default;
        return (o.Art == "markant", _k.Texte.Berg.Fassungen("berg.markante_stelle").Any(f => f.Worte.Any(w => w.Was == "stelle" && w.Werte.Contains(o.Name))));
    }

    /// <summary>Waren schon andere auf diesem Berg? Das weiß die Liste der Erstbesteigungen, dieselbe, nach der die Tour bewertet wird.</summary>
    private void Oben(Berggruppe g, Action<string, int?, object[]?, int?, string?> neu)
    {
        if (g.Auf.Route is not { } r || _k.Tourwertung.Buch.AmZiel(r.Ziel) is not { } bisher) return;
        if (bisher.Begangen > 0) neu("berg.andere_waren_hier", null, null, null, null); else neu("berg.erste_oben", null, new[] { OrtAn(g.Auf.Stellen[^1].FeldBis) }, null, null);
        if (g.Lebende.FirstOrDefault(l => l.Nummer != _spieler) is { } spricht) neu("berg.gipfel_worte", spricht.Nummer, null, null, null);
    }

    private static string? Will(Was w, bool abwaerts) => abwaerts && w is Was.Weiter or Was.Schnell or Was.Allein ? null : w switch { Was.Weiter or Was.Schnell or Was.Allein => "berg.will_weiter", Was.Umkehren => "berg.will_umkehren", Was.Warten => "berg.will_warten", Was.Biwak => "berg.will_biwakieren", Was.Umweg => "berg.will_umweg", Was.Haken => "berg.will_haken", _ => null };
    /// <summary>Als Ereignis, was jemand will, null wenn es nichts zu sagen gibt.</summary>
    internal static string? Wunsch(Moeglichkeit m, bool abwaerts) => Will(m.Eigentlich ?? m.Art, abwaerts);

    private void Beratung(Beratung b, Neuheit neu)
    {
        var g = b.Gruppe; var e = b.Beschluss; int n = b.Leute.Count; if (e.Plan < 0 || e.Plan >= b.Moeglich[0].Count) return; var plan = b.Moeglich[0][e.Plan].Art; var will = Enumerable.Range(0, n).Select(i => b.Moeglich[i][e.Wuensche[i].Nr].Art).ToArray();
        int f = -1; for (int i = 0; i < n; i++) if (g.Fuehrer is { } fu && b.Leute[i].Nummer == fu.Nummer) f = i; bool verschieden = will.Distinct().Count() > 1;
        if (verschieden)
        {
            int a = Array.FindIndex(will, w => w == plan), c = Array.FindIndex(will, w => w != plan); if (a >= 0 && c >= 0) { neu("berg.uneinig", b.Leute[a].Nummer, wen: b.Leute[c].Nummer); if (Will(will[c], g.Abwaerts) is { } was && b.Leute[c].Nummer != _spieler) neu(was, b.Leute[c].Nummer); }
            if (f >= 0 && will[f] == plan) neu("berg.fuehrer_entscheidet", b.Leute[f].Nummer); else if (e.Einig) neu("berg.einig");
        }
        if (plan == Was.Pause) neu("berg.rast"); else if (plan == Was.Schnell) neu("berg.schnell"); else if (plan == Was.Suchen && g.WeissVerirrt) neu("berg.weg_nicht_gefunden");
    }
    private delegate void Neuheit(string kennung, int? wer = null, object[]? werte = null, int? wen = null, string? zustand = null, string? unterkunft = null, DateTime? wann = null, int? wo = null);
}
