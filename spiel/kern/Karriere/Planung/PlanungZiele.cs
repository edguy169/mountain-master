using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Karriere.Planung;

// Ziele und Lebenstraum (WM3.1: P30, P59, P216, P229, P267, P270, P280)
public sealed partial class Planungsthema
{
    private readonly Dictionary<int, Bergblick[]> _kandidaten = new(); private Dictionary<string, System.Text.Json.JsonElement>? _traum1963;
    /// <summary>Bis zu diesen Höhen hat es schon jemand geschafft (P195, P242). Es spricht sich erst nach einem halben Jahr herum.</summary>

    private void VerbindeZiele()
    {
        Auf<FerneTourVorbei>(m => _stil[m.Fahrt.Nr] = m.Stil); Auf<RekordGeschafft>(m => { Bestzeit(m.Eintrag); if (m.Eintrag.Art == Chronikart.NeueRoute && K.SpielerLebt && m.Eintrag.Wer.Contains(K.Spieler)) MagNeueRouten(K.Spieler); }); Auf<FahrtVorbei>(m => _stil.Remove(m.Fahrt.Nr));
        Auf<VomBergZurueck>(m => { foreach (int w in m.Fahrt.Leute) if (K.Bestand.Lebt(w)) WarAmBerg(w, m.Fahrt, m.Ergebnis); if (K.Expeditionen.Organisator(m.Fahrt.Nr) is > 0 and var chef && !m.Fahrt.Leute.Contains(chef) && K.Bestand.Lebt(chef)) WarAmBerg(chef, m.Fahrt, m.Ergebnis); });
        Auf<RouteEroeffnet>(m => { _routen.Remove(m.Ziel); _bekannte.Remove(m.Ziel); VergissOrte(m.Ziel); if (_gemerkt.Remove(m.Route, out var l)) foreach (int w in l) if (_kopf.TryGetValue(w, out var k)) k.Merkliste.RemoveAll(x => x.Route == m.Route); });
        Auf<Gipfel>(m => { if (_alsErster.TryGetValue(m.Fahrt.Ziel, out var l)) foreach (int w in l.ToArray()) if (!m.Oben.Contains(w)) AndererWarSchneller(w, m.Fahrt.Ziel); });
        Auf<BerufGewechselt>(m => Sonst(m.Wer, "beruf:" + m.Neu)); Auf<BuchErschienen>(m => Sonst(m.Wer, "buch")); Auf<MedienErschienen>(m => { if (m.Was == Medium.Buch && m.Mal >= 2) Sonst(m.Wer, "buch"); }); Auf<Umgezogen>(m => Sonst(m.Wer, "umzug")); Auf<Geehrt>(m => Sonst(m.Wer, "ehrung:" + m.Ehrung)); Auf<Genesen>(m => Sonst(m.Wer, "genesen")); Auf<RettungAmBerg>(m => { foreach (int w in m.Retter) if (K.Bestand.Lebt(w)) Sonst(w, "rettung"); });
        // Was sich einmal im Jahr je Person ändert, kommt am eigenen Geburtstag (P343)
        Auf<Geburtstag>(m => { if (!K.Bestand.Lebt(m.Wer) || !_kopf.ContainsKey(m.Wer)) return; Sonst(m.Wer, "alter:" + m.Alter); Jahresblick(m.Wer); });
        Auf<KindGeboren>(m => FragtSich(m.Elternteil, "kind")); Auf<SchadenGeblieben>(m => FragtSich(m.Wer, "schaden"));
        Auf<Gestorben>(m => { foreach (int w in K.Fahrten.Laufende(m.Wer)?.Leute ?? Array.Empty<int>()) if (w != m.Wer && K.Bestand.Lebt(w) && _kopf.TryGetValue(w, out var k)) NachUnglueck(w, k, m.Ziel); });
        Auf<KarriereGeaendert>(m => { if (_kopf.TryGetValue(m.Wer, out var k) && !SelbstDran(m.Wer) && m.Neu != Karrierestand.Rente) { if (m.Neu == Karrierestand.Halbrente) { NimmTraum(m.Wer, k, null); k.Kleine.Clear(); } NeuerTraum(m.Wer, k); } else if (m.Neu == Karrierestand.Rente && _kopf.TryGetValue(m.Wer, out var r)) { NimmTraum(m.Wer, r, null); r.Kleine.Clear(); } });
    }

    /// <summary>Was der Spieler mag, zeigt er durch seine Touren. Nach seiner ersten neuen Route achtet seine Figur mehr auf neue Linien (P219).</summary>
    private void MagNeueRouten(int wer) { if (K.Kern.Eigenschaften.Finde("NEW_ROUTES") is not { } e || Wer(wer).Hat(e)) return; Wer(wer).Eigenschaften.Add(e.Nr); K.Beziehungen.Notiere(0, TextRef.Von("karriere_planung.mag_neue_routen")); }

    // ---- Was ihm das Klettern bedeutet (P267) -------------------------------------------------------------------------------------------

    public Bedeutung Bedeutung(int wer) { var k = Wer(wer); return R.Bedeutung(Planungsregeln.Wesen(k), k.Talent); }

    // ---- Was er schon geschafft hat ---------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Wie schwer und wie hoch er schon war, bevor es ihn in dieser Welt gab. Bei den Vorgefertigten aus ihren Touren (P212), bei den anderen aus der Vorgeschichte.
    /// ANNAHME: Steht nichts da, war seine schwerste Tour eine Stufe unter seinem Können, und wie hoch er war, folgt aus seinem Können in der Höhe.
    /// </summary>
    private void Vorleben(Mensch p, Denkstand k)
    {
        var x = p.Kletterer; k.Stufe = Math.Max(1, Math.Max(x[Faehigkeit.Fels], x[Faehigkeit.Eis]) - 1); foreach (var t in K.Leute.Vorgeschichte(p.Nummer)) k.Stufe = Math.Max(k.Stufe, t.Stufe); double hoch = R.HoeheVonFrueher(x[Faehigkeit.Hoehe]);
        if (Startansehen(p.Name) is { } s) foreach (var t in s.GetProperty("touren").EnumerateArray())
        {
            string tour = t.GetProperty("tour").GetString()!, rolle = t.GetProperty("rolle").GetString() ?? ""; if (tour.Contains("Winter", StringComparison.Ordinal)) k.Kennt |= Erstmal.Winter; if (tour.Contains("allein", StringComparison.Ordinal)) k.Kennt |= Erstmal.Allein;
            if (BergNamens(tour.Split(',')[0]) is not { } b) continue; bool oben = !rolle.Contains("nicht", StringComparison.Ordinal) && !tour.Contains("Versuch", StringComparison.Ordinal); hoch = Math.Max(hoch, oben ? b.Hoehe : b.Hoehe - 1000); Kennenlernen(k, x, b, oben);
        }
        k.Hoch = (int)hoch; if (hoch >= 6000) k.Kennt |= Erstmal.Himalaya; if (x[Faehigkeit.Fels] >= 8) k.Kennt |= Erstmal.Bigwall;
    }

    private Dictionary<string, System.Text.Json.JsonElement>? _startansehen; private Dictionary<string, Bergblick>? _namens;
    private System.Text.Json.JsonElement? Startansehen(string name)
    {
        if (_startansehen is null) { _startansehen = new(StringComparer.Ordinal); foreach (var p in K.Regeln.Daten["startansehen_1963"].GetProperty("leute").EnumerateArray()) _startansehen[p.GetProperty("name").GetString()!] = p; } return K.Heute == Karriereangaben.Beginn && _startansehen.TryGetValue(name, out var s) ? s : null;
    }
    private Bergblick? BergNamens(string name) { if (_namens is null) { _namens = new(StringComparer.Ordinal); foreach (var b in R.Berge.OrderByDescending(b => b.Wert)) _namens.TryAdd(b.Info.Name, b); } return _namens.GetValueOrDefault(name.Trim()); }

    /// <summary>Was an diesem Berg für ihn ein erstes Mal war, ist es danach nicht mehr.</summary>
    private void Kennenlernen(Denkstand k, Kletterer x, Bergblick b, bool oben)
    {
        if (b.Expedition) k.Kennt |= Erstmal.Himalaya; if (b.Patagonien) k.Kennt |= Erstmal.Patagonien; if (b.Kontinent != Heimatkontinent(x)) k.Kennt |= Erstmal.Kontinent; if (oben) Merkt(k.Oben, b.Id);
    }
    private static void Merkt(List<string> l, string id) { l.Remove(id); l.Add(id); if (l.Count > 80) l.RemoveAt(0); }
    private readonly Dictionary<string, string> _kontinent = new(StringComparer.Ordinal);
    private string Heimatkontinent(Kletterer k) { if (_kontinent.TryGetValue(k.Land, out var x)) return x; var l = K.Regeln.Berge.In(K.Regeln.LandDeutsch(k.Land)); return _kontinent[k.Land] = l.Count == 0 ? "Europa" : l.GroupBy(b => R.Berg(b.Id).Kontinent).OrderByDescending(g => g.Count()).ThenBy(g => g.Key, StringComparer.Ordinal).First().Key; }

    /// <summary>Er kommt vom Berg. Seine Messlatte liegt vielleicht höher, und vielleicht ist er einem Ziel näher.</summary>
    private void WarAmBerg(int wer, Fahrt f, Bergergebnis e)
    {
        bool allein = f.Leute.Count == 1 && !K.Expeditionen.Firmenfahrt(f.Nr);
        if (!_kopf.TryGetValue(wer, out var k)) return; var b = R.Berg(f.Ziel); bool oben = e.Oben.Contains(wer); string route = e.Route.Length > 0 ? e.Route : f.Route; var blick = Route(f.Ziel, route); var w = Wesen(wer); bool winter = Winter(b, e.Gipfeltag ?? K.Heute);
        bool projekt = oben && !b.Abenteuer && (_fahrten.GetValueOrDefault(f.Nr)?.Art is Vorhabenart.Projekt or Vorhabenart.Traum && f.Leiter == wer || WieGross(k, b, blick, winter, allein, null, Arten(wer, k)).Item2 >= Zielgroesse.Gross);
        Kennenlernen(k, Wer(wer), b, oben); if (NurAnsehen(f) && !k.Angesehen.Contains(f.Route)) k.Angesehen.Add(f.Route); if (oben)
        {
            k.Hoch = Math.Max(k.Hoch, (int)b.Hoehe); if (blick is not null) k.Stufe = Math.Max(k.Stufe, blick.Stufe + (winter ? 1 : 0)); if (winter) k.Kennt |= Erstmal.Winter; if (allein) k.Kennt |= Erstmal.Allein; if (b.Hoehe >= 7500 && e.OhneFlasche(wer)) k.Kennt |= Erstmal.OhneFlasche; if (blick is { Bigwall: true }) k.Kennt |= Erstmal.Bigwall;
        }
        var t = new Tat(b, route, blick, oben, e.NeueRoute, f.Leute, K.Expeditionen.Organisator(f.Nr) is > 0 and var chef ? chef == wer : f.Leiter == wer, winter, e.OhneFlasche(wer), e.Oben.Count, Tag(e.Gipfeltag ?? K.Heute), f.Nr, e.Wertung?.Beste is { } w1 ? w1.Gipfel.All(g => g.Frei) : _stil.GetValueOrDefault(f.Nr)?.Frei, e.Wertung?.Beste is { } w2 ? w2.Rang == 6 : _stil.GetValueOrDefault(f.Nr) is { OhneSeil: true }); if (oben) _letzte[wer] = t; else _letzte.Remove(wer);
        if (k.Traum is { } traum) { if (Zaehlt(wer, R.Ziel(traum.Nr).Suche, traum, t) is { } was) Geschafft(wer, k, traum, was, t.Tag, true); else if (!oben && WillDorthin(traum, f, k)) Gescheitert(wer, k, traum, w); }
        foreach (var z in k.Kleine.ToArray()) if (Zaehlt(wer, R.Ziel(z.Nr).Suche, z, t) is { } was) Geschafft(wer, k, z, was, t.Tag, false);
        if (projekt) Sonst(wer, "projekt"); if (!f.Leute.Contains(wer)) return; if (!oben && !b.Abenteuer && blick is not null && (SelbstDran(wer) || PasstZuIhm(wer, k, b, blick) > 0)) Merkliste(wer, k, f.Ziel, route, true); if (oben) k.Merkliste.RemoveAll(m => m.Route == route && Streiche(_gemerkt, route, wer));
    }
    private static bool Streiche(Dictionary<string, SortedSet<int>> l, string was, int wer) { if (l.TryGetValue(was, out var s) && s.Remove(wer) && s.Count == 0) l.Remove(was); return true; }
    private bool WillDorthin(Vorsatzstand t, Fahrt f, Denkstand k) => t.Berg == f.Ziel || k.Plaene.Any(p => p.Fahrt == f.Nr && p.Art == Vorhabenart.Traum) || _fahrten.TryGetValue(f.Nr, out var n) && n.Art == Vorhabenart.Traum && Kandidaten(R.Ziel(t.Nr)).Any(b => b.Id == f.Ziel);

    private readonly record struct Tat(Bergblick Berg, string Route, Routenblick? Blick, bool Oben, bool Neu, IReadOnlyList<int> Leute, bool Leiter, bool Winter, bool OhneFlasche, int ObenZahl, int Tag, int Nr, bool? Frei, bool OhneSeil, bool Schnellste = false);
    /// <summary>Wie eine ferne Tour geklettert wurde, und die letzte Tour von jedem. Beides kommt im selben Schritt wie ihr Ende und wird deshalb nie gespeichert.</summary>
    private readonly Dictionary<int, Tourstil?> _stil = new(); private readonly Dictionary<int, Tat> _letzte = new();
    /// <summary>Eine neue Bestzeit steht erst in der Chronik, wenn die Tour gewertet ist (Anfrage 67).</summary>
    private void Bestzeit(Chronikeintrag e)
    {
        if (e.Art != Chronikart.Schnellste) return; foreach (int wer in e.Wer) { if (!_letzte.TryGetValue(wer, out var t) || t.Berg.Id != e.Ziel || !_kopf.TryGetValue(wer, out var k)) continue; t = t with { Schnellste = true }; bool Tempo(Vorsatzstand v) => (R.Ziel(v.Nr).Suche.Wie & Zielart.Tempo) != 0; if (k.Traum is { } z && Tempo(z) && Zaehlt(wer, R.Ziel(z.Nr).Suche, z, t) is { } was) Geschafft(wer, k, z, was, t.Tag, true); foreach (var v in k.Kleine.Where(Tempo).ToArray()) if (Zaehlt(wer, R.Ziel(v.Nr).Suche, v, t) is { } auch) Geschafft(wer, k, v, auch, t.Tag, false); }
    }

    /// <summary>
    /// Bringt ihn diese Tour dem Ziel näher? Gibt, was er damit abhaken kann.
    /// Wie geklettert wurde, sagt die Tour. ANNAHME: Eine ferne Expedition weiß nicht, ob es frei war, dort zählt es, wenn er mindestens einen Punkt besser ist als die schwerste Stelle.
    /// </summary>
    private string? Zaehlt(int wer, Zielsuche s, Vorsatzstand v, Tat t)
    {
        if (!s.AmBerg || !(t.Oben || s.Dabei || (s.Wie & Zielart.Leiter) != 0 && t.Leiter && t.ObenZahl > 0) || v.Berg.Length > 0 && v.Berg != t.Berg.Id || !PasstBerg(wer, s, t.Berg)) return null; var w = s.Wie; var b = t.Blick; double luft = b is null ? 0 : Luft(wer, b.Route);
        if (v.EigeneArt == 1 && !t.Neu || v.EigeneArt == 2 && !t.Winter) return null; bool Ist(Zielart a) => (w & a) != 0;
        if (Ist(Zielart.Neu) && !t.Neu || Ist(Zielart.Erste) && v.EigeneArt == 0 && !IstErste(t.Berg.Id, wer) || Ist(Zielart.Winter | Zielart.ErsteImWinter) && !t.Winter || Ist(Zielart.Allein) && t.Leute.Count > 1 || Ist(Zielart.AlleinOderWinter) && !t.Winter && t.Leute.Count > 1 || Ist(Zielart.OhneFlasche) && !t.OhneFlasche || Ist(Zielart.Klein) && t.Leute.Count > 4) return null;
        if (Ist(Zielart.Frei) && !(t.Frei ?? luft >= 1) || Ist(Zielart.OhneSeil) && !t.OhneSeil || Ist(Zielart.Tempo) && !t.Schnellste || Ist(Zielart.Leiter) && !t.Leiter || Ist(Zielart.AlleOben) && t.ObenZahl < t.Leute.Count || Ist(Zielart.Heil) && t.Leute.Any(l => !K.Bestand.Lebt(l))) return null;
        if (Ist(Zielart.MitFreund) && !t.Leute.Any(l => l != wer && K.Bestand.Lebt(l) && K.Beziehungen.Sympathie(wer, l) >= R.EngeFreunde) || Ist(Zielart.MitGrossem) && !t.Leute.Any(l => l != wer && K.Bestand.Lebt(l) && K.Ruhm.Ansehen(l) >= 3000) || Ist(Zielart.MitFrau) && !t.Leute.Any(l => l != wer && Wer(l).Frau) || Ist(Zielart.Frauenteam) && t.Leute.Any(l => !Wer(l).Frau)) return null;
        if (Ist(Zielart.MitKind) && !t.Leute.Any(l => l != wer && K.Leute.Eltern(l).Contains(wer)) || Ist(Zielart.MitPartner) && !t.Leute.Any(l => l != wer && K.Leute.PartnerAmAnfang(wer) == l) || Ist(Zielart.AnderesLand) && t.Leute.All(l => Wer(l).Land == Wer(wer).Land)) return null;
        if (Ist(Zielart.ErsteFrau) && (!Wer(wer).Frau || K.Ruhm.ChronikAm(t.Berg.Id).Any(e => e.Art == Chronikart.ErsteFrau && !e.Wer.Contains(wer))) || Ist(Zielart.ErsterAusDemLand) && K.Ruhm.ChronikAm(t.Berg.Id).Any(e => e.Wer.Any(l => l != wer && K.Bestand.Finde(l) is { } m && m.Kletterer.Land == Wer(wer).Land) && e.Tag < Datum(t.Tag))) return null;
        if (b is null ? s.StufeAb > 0 || s.FelsAb > 0 || s.HmAb > 0 || s.Wand.Length > 0 : b.Stufe < s.StufeAb || b.Stufe > s.StufeBis || b.Route.Fels < s.FelsAb || b.Route.Hoehenmeter < s.HmAb || s.Wand.Length > 0 && !s.Wand.Any(x => t.Route.Contains(x, StringComparison.Ordinal)) || s.AndererWeg && b.Leichtester || s.Bekannt && t.Neu) return null;
        if (s.Nur == "rivale" && !(v.Route.Length > 0 ? v.Route == t.Route : Gescheiterte(wer).Any(g => g.Route == t.Route))) return null; if (s.Besonders == "schwerer" && b is not null && b.Stufe < (_kopf[wer].Stufe)) return null; if (s.Besonders is "gescheitert" or "weggeschnappt" or "zurueck" && !_kopf[wer].Merkliste.Any(m => m.Ziel == t.Berg.Id && m.Gescheitert > 0)) return null;
        return s.Zaehlt switch { "touren" => "f" + t.Nr, "routen" => t.Route, "kontinente" => t.Berg.Kontinent, "jahre" => "j" + Datum(t.Tag).Year, "monate" => "m" + Datum(t.Tag).ToString("yyyyMM", System.Globalization.CultureInfo.InvariantCulture), "laender" => t.Leute.Select(l => Wer(l).Land).FirstOrDefault(l => l != Wer(wer).Land && !v.Geschafft.Any(g => g.Was == l)) ?? "", _ => t.Neu && Ist(Zielart.Neu) ? t.Route : t.Berg.Id };
    }
    private bool IstErste(string ziel, int wer) => K.Ruhm.ChronikAm(ziel).FirstOrDefault(e => e.Art == Chronikart.Erstbesteigung) is { } e ? e.Wer.Contains(wer) : !K.Ruhm.SchonGeschafft(ziel);

    private void Geschafft(int wer, Denkstand k, Vorsatzstand v, string was, int tag, bool traum)
    {
        var s = R.Ziel(v.Nr).Suche; if (was.Length == 0) return; v.Geschafft.RemoveAll(g => g.Was == was || s.Fenster > 0 && g.Tag < tag - s.Fenster); v.Geschafft.Add((was, tag)); if (v.Geschafft.Count < v.Zahl) return;
        if (traum) { NimmTraum(wer, k, null); if (K.Ruhm.Stand(wer) == Karrierestand.Halbrente) k.Halb++; Melde(new TraumErfuellt(wer, v.Vorsatz)); if (SelbstDran(wer)) FrageNachTraum(wer); else DenktNach(wer, 14 + (int)Wuerfel.RandRange(45)); } else { k.Kleine.Remove(v); Melde(new ZielErreicht(wer, v.Vorsatz)); if (!SelbstDran(wer)) KleineZiele(wer, k, Wesen(wer)); }
    }

    /// <summary>Ziele, die nicht am Berg geschafft werden: Beruf, Buch, Umzug, Ehrung, Ansehen.</summary>
    private void Sonst(int wer, string was)
    {
        if (!_kopf.TryGetValue(wer, out var k)) return; bool Trifft(Vorsatzstand v) { string s = R.Ziel(v.Nr).Suche.Sonst; return s == was || was.StartsWith("alter:", StringComparison.Ordinal) && s.StartsWith("alter:", StringComparison.Ordinal) && int.Parse(was[6..], System.Globalization.CultureInfo.InvariantCulture) >= int.Parse(s[6..], System.Globalization.CultureInfo.InvariantCulture); }
        if (k.Traum is { } t && Trifft(t)) Geschafft(wer, k, t, was, HeuteNr, true); foreach (var z in k.Kleine.ToArray()) if (Trifft(z)) Geschafft(wer, k, z, was, HeuteNr, false);
    }

    /// <summary>Einmal im Jahr: Ansehen, Ruhm und ob er vom Klettern lebt.</summary>
    private void Jahresblick(int wer)
    {
        var k = _kopf[wer]; foreach (var v in k.Kleine.Append(k.Traum).OfType<Vorsatzstand>().ToArray())
        {
            string s = R.Ziel(v.Nr).Suche.Sonst; bool da = s switch
            {
                "ansehen:elternteil" => (K.Leute.Elternteil(wer) is > 0 and var e ? e : K.Beziehungen.Mentor(wer) ?? 0) is > 0 and var x && K.Bestand.Lebt(x) && K.Ruhm.Lebenswerk(wer) > K.Ruhm.Lebenswerk(x), "ansehen:rivale" => Rivalen(wer).ToArray() is { Length: > 0 } gegner && gegner.All(r => K.Ruhm.Ansehen(wer) > K.Ruhm.Ansehen(r)), "ansehen:schueler" => K.Beziehungen.Schuetzlinge(wer).Any(s => K.Ruhm.Ansehen(s) >= 1000),
                "ansehen:land" => K.Ruhm.Ansehen(wer) >= 1000 && Rang(wer, true), "ansehen:welt" => K.Ruhm.Ansehen(wer) >= 3000 && Rang(wer, false),
                _ => s.StartsWith("ruhm:", StringComparison.Ordinal) && K.Ruhm.Ruhm(wer) >= double.Parse(s[5..], System.Globalization.CultureInfo.InvariantCulture) || s.StartsWith("beruf:PROFESSIONAL_CLIMBER", StringComparison.Ordinal) && K.Geld.Beruf(wer) == "PROFESSIONAL_CLIMBER",
            };
            if (!da) { if (s.StartsWith("beruf:PROF", StringComparison.Ordinal)) v.Geschafft.Clear(); continue; } if (s.StartsWith("beruf:PROF", StringComparison.Ordinal)) v.Zahl = 3; Geschafft(wer, k, v, "j" + K.Heute.Year, HeuteNr, v == k.Traum);
        }
        if (!SelbstDran(wer)) WoLeben(wer);
    }
    /// <summary>ANNAHME: Verglichen wird mit denen, die er kennt, und mit allen, die einen Traum wie seinen haben. Alle durchzugehen wäre jeden Tag zu viel.</summary>
    private bool Rang(int wer, bool land) { double a = K.Ruhm.Ansehen(wer); string l = Wer(wer).Land; return !_kopf.Keys.Any(x => x != wer && (!land || Wer(x).Land == l) && K.Ruhm.Ansehen(x) > a); }

    // ---- Der Traum (P216, P229) -----------------------------------------------------------------------------------------------------------------

    public Vorsatz? Lebenstraum(int wer) => _kopf.GetValueOrDefault(wer)?.Traum?.Vorsatz;
    public IReadOnlyList<Vorsatz> Ziele(int wer)
    {
        if (_kopf.GetValueOrDefault(wer) is not { } k) return Array.Empty<Vorsatz>(); var l = new List<Vorsatz>(); if (k.Traum is { } t) l.Add(t.Vorsatz);
        // Was er sich fest vorgenommen hat, gehört dazu, auch wenn es kein Ziel von der Liste ist
        foreach (var p in k.Plaene) if (p.Art is Vorhabenart.Projekt or Vorhabenart.Traum or Vorhabenart.Erkundung && !l.Any(x => x.Berg == p.Ziel)) l.Add(new Vorsatz(0, p.Ziel, p.Route)); l.AddRange(k.Kleine.Select(z => z.Vorsatz)); return l;
    }
    public IReadOnlyList<Zielstand> Zielstaende(int wer) => _kopf.GetValueOrDefault(wer) is not { } k ? Array.Empty<Zielstand>() : k.Kleine.Prepend(k.Traum).OfType<Vorsatzstand>().Select(v => new Zielstand(v.Vorsatz, v.Geschafft.Count, v.Zahl, SchritteZu(wer, k, v), v.Gescheitert)).ToArray();

    /// <summary>Alle Berge, die zu einem Ziel passen könnten, ohne auf die Person zu schauen. Der berühmteste zuerst.</summary>
    private Bergblick[] Kandidaten(Zielangabe z)
    {
        if (_kandidaten.TryGetValue(z.Nr, out var l)) return l; var s = z.Suche; return _kandidaten[z.Nr] = R.Berge.Where(b => (b.Abenteuer ? s.Abenteuer.Length > 0 : K.Fern.HatBlatt(b.Id)) && PasstFest(s, b)).OrderByDescending(b => b.Wert).ThenByDescending(b => b.Hoehe).ThenBy(b => b.Nr).ToArray();
    }
    private static bool PasstFest(Zielsuche s, Bergblick b)
    {
        if (s.Abenteuer.Length > 0) return b.Abenteuer && s.Abenteuer.Any(a => b.Id.Contains(a, StringComparison.Ordinal)); if (b.Abenteuer) return false; if (s.Berge.Length > 0) return Array.IndexOf(s.Berge, b.Id) >= 0;
        return (!s.Acht || b.Info.Achttausender) && b.Hoehe >= s.HoeheAb && b.Wert >= s.WertAb && b.Wert <= s.WertBis && (s.Gebirge.Length == 0 || b.Id.StartsWith(s.Gebirge, StringComparison.Ordinal)) && (s.Land.Length == 0 || b.Info.Laender.Contains(s.Land)) && s.Gegend switch { "Alpen" => b.Alpen, "Patagonien" => b.Patagonien, _ => true };
    }
    private bool PasstBerg(int wer, Zielsuche s, Bergblick b) => PasstFest(s, b) && s.Gegend switch { "Heimat" => K.Zeit.IstHausberg(wer, b.Id), "Fremd" => !K.Zeit.IstHausberg(wer, b.Id) && !b.Info.Laender.Contains(Landname(wer)), "Land" => b.Info.Laender.Contains(Landname(wer)), _ => true };
    private string Landname(int wer) => K.Regeln.LandDeutsch(Wer(wer).Land);

    private static readonly HashSet<string> Sowjetunion = new(StringComparer.Ordinal) { "Russland", "Georgien", "Kasachstan", "Kirgistan", "Kirgisistan", "Tadschikistan", "Usbekistan", "Aserbaidschan", "Armenien", "Ukraine", "Krim (bis 1991 Sowjetunion)" };
    /// <summary>Darf er in dieses Land? Wer im Staatskader ist, klettert nur im eigenen, und ein gesperrtes Land ist für Fremde zu (P75, P229).</summary>
    private bool Darf(int wer, Bergblick b, DateOnly tag)
    {
        if (!KommtHin(b, tag)) return false; string land = Wer(wer).Land, name = Landname(wer); bool Eigenes(string l) => l == name || land != "CHINESE" && Startregeln.Staatskader(land, 1970) && tag.Year < 1990 && Sowjetunion.Contains(l); if (b.Info.Laender.Any(Eigenes)) return true;
        return !Startregeln.Staatskader(land, tag.Year) && K.Expeditionen.Genehmigung(wer, b.Id, tag, 1).Stand != Genehmigungsstand.Gesperrt;
    }

    /// <summary>Kann er davon träumen? Es muss einen Berg geben, auf den er darf, und er muss es für möglich halten.</summary>
    private bool TraeumtDavon(int wer, Zielangabe z, UInt128 w, Denkstand k)
    {
        var s = z.Suche; var p = K.Bestand[wer]; bool leiter = p.Art is Personenart.Organisator or Personenart.Legende || K.Leute.Rolle(wer) == Leuterolle.Organisator, wirdLeiter = !leiter && z.Traum == 2 && K.Expeditionen.WirdGrosserLeiter(wer); if (z.Traum == 0 || z.Traum == 2 != (leiter || wirdLeiter)) return false; if (z.Nr == Vereinsziel && K.Expeditionen.Verein(wer).Length == 0) return false; if (!wirdLeiter && !(SelbstDran(wer) && s.Abenteuer.Length > 0) /* die Halbrente gibt es für den Spieler nicht (P213) */ && z.Gruppe.StartsWith("Abenteuer", StringComparison.Ordinal) != (K.Ruhm.Stand(wer) == Karrierestand.Halbrente && !leiter)) return false;
        if (z.Unmoeglich && !(s.Acht || s.Berge.Length > 0 ? Moeglich(wer, z) : R.Hat(w, "visionär"))) return false; if (!Nur(wer, s)) return false; if ((s.Wie & (Zielart.Winter | Zielart.ErsteImWinter)) != 0 && R.Hat(w, "nie winter") || (s.Wie & Zielart.Allein) != 0 && R.Hat(w, "nie allein") || (s.Wie & Zielart.OhneSeil) != 0 && R.Hat(w, "nie frei allein") || (z.ErsteMale & Erstmal.Bigwall) != 0 && R.Hat(w, "nie bigwall")) return false;
        if (s.Wie == Zielart.Egal && s.Berge.Length > 0 && s.Zahl == 1 && !s.Alle && s.Berge.All(k.Oben.Contains) && s.Wand.Length == 0) return false; return !s.AmBerg || Erreichbar(wer, z).Any();
    }
    /// <summary>Warum er davon nicht träumen kann, in derselben Reihenfolge wie oben geprüft (WM-NACHFIX, 5I N16).</summary>
    private string Traumgrund(int wer, Zielangabe z, UInt128 w, Denkstand k)
    {
        var s = z.Suche; if (z.Nr == Vereinsziel && K.Expeditionen.Verein(wer).Length == 0) return "verein"; if (z.Gruppe.StartsWith("Abenteuer", StringComparison.Ordinal) != (K.Ruhm.Stand(wer) == Karrierestand.Halbrente) && !(SelbstDran(wer) && s.Abenteuer.Length > 0)) return "halbrente";
        if (z.Unmoeglich && !(s.Acht || s.Berge.Length > 0 ? Moeglich(wer, z) : R.Hat(w, "visionär"))) return "unmoeglich"; if (!Nur(wer, s)) return s.Nur; if ((s.Wie & (Zielart.Winter | Zielart.ErsteImWinter)) != 0 && R.Hat(w, "nie winter")) return "nie_winter"; if ((s.Wie & Zielart.Allein) != 0 && R.Hat(w, "nie allein")) return "nie_allein"; if ((s.Wie & Zielart.OhneSeil) != 0 && R.Hat(w, "nie frei allein")) return "nie_ohneseil"; if ((z.ErsteMale & Erstmal.Bigwall) != 0 && R.Hat(w, "nie bigwall")) return "nie_bigwall";
        if (s.Wie == Zielart.Egal && s.Berge.Length > 0 && s.Zahl == 1 && !s.Alle && s.Berge.All(k.Oben.Contains) && s.Wand.Length == 0) return "geschafft"; var l = Kandidaten(z).Where(b => s.Gegend is "" or "Alpen" or "Patagonien" || PasstBerg(wer, s, b)).ToArray(); return (s.Wie & Zielart.Erste) != 0 && l.Length > 0 && l.All(b => K.Ruhm.SchonGeschafft(b.Id)) ? "vergeben" : l.Length > 0 && s.Gegend != "Heimat" ? "genehmigung" : "geht_nicht";
    }
    private bool Nur(int wer, Zielsuche s) => s.Nur switch { "" => true, "frau" => Wer(wer).Frau, "elternteil" => K.Leute.Elternteil(wer) > 0 || K.Beziehungen.Mentor(wer) is not null, "partner" => K.Beziehungen.HatPartner(wer), "kind" => K.Beziehungen.Kinder(wer) > 0, "toter" => K.Leute.Trauer(wer) > 0, "halbrente" => K.Ruhm.Stand(wer) == Karrierestand.Halbrente, "schueler" => K.Beziehungen.Schuetzlinge(wer).Count > 0, "rivale" => s.AmBerg ? Gescheiterte(wer).Any() : Rivalen(wer).Any(r => K.Ruhm.Ansehen(r) > K.Ruhm.Ansehen(wer)), _ => false };
    private IEnumerable<int> Rivalen(int wer) => K.Beziehungen.Rivalen(wer).Where(K.Bestand.Lebt);
    /// <summary>Die Routen, an denen seine Rivalen gescheitert sind.</summary>
    private IEnumerable<(string Ziel, string Route)> Gescheiterte(int wer) => Rivalen(wer).Where(_kopf.ContainsKey).SelectMany(r => _kopf[r].Merkliste).Where(m => m.Gescheitert > 0 && m.Route.Length > 0).Select(m => (m.Ziel, m.Route));

    /// <summary>Die Berge zu diesem Ziel, auf die er darf und die noch frei sind, wenn er der Erste sein will.</summary>
    private IEnumerable<Bergblick> Erreichbar(int wer, Zielangabe z, DateOnly? tag = null)
    {
        var s = z.Suche; var am = tag ?? K.Heute.AddMonths(6); bool erste = (s.Wie & Zielart.Erste) != 0;
        foreach (var b in s.Gegend is "Heimat" ? K.Zeit.Hausberge(wer).Select(R.Berg).Where(b => !b.Abenteuer && K.Fern.HatBlatt(b.Id) && PasstFest(s, b)).OrderByDescending(b => b.Wert) : (IEnumerable<Bergblick>)Kandidaten(z)) if ((s.Gegend is "" or "Alpen" or "Patagonien" or "Heimat" || PasstBerg(wer, s, b)) && (!erste || !K.Ruhm.SchonGeschafft(b.Id)) && Darf(wer, b, am)) yield return b;
    }

    /// <summary>Wie viele Schritte ihm bei diesem Ziel noch fehlen. Bei Zielen ohne Berg steht es in der Liste.</summary>
    private int SchritteZu(int wer, Denkstand k, Zielangabe z, int weniger = 0)
    {
        if (z.FesteSchritte > 0) return z.FesteSchritte; if (z.Stufe == 0) return z.Suche.StufeAb > 0 ? R.Schritte(k.Stufe, k.Hoch, z.Suche.StufeAb, k.Hoch, 0, false, false) : z.Suche.Abenteuer.Length > 0 ? 4 : z.Suche.WertAb > 0 ? 3 : 1;
        bool unmoeglich = z.Unmoeglich && !Moeglich(wer, z), niemand = z.Niemand && !SchonGemacht(z); return Math.Max(0, R.Schritte(k.Stufe, k.Hoch, z.Stufe, z.Hoehe, Planungsregeln.Zahl((UInt128)(ushort)(z.ErsteMale & ~k.Kennt)), niemand, unmoeglich) - weniger);
    }
    private int SchritteZu(int wer, Denkstand k, Vorsatzstand v) => SchritteZu(wer, k, R.Ziel(v.Nr));

    /// <summary>Die fünf passendsten mit ihren Schritten. Findet sich nichts, das drei Schritte weg ist, die größten seiner großen Projekte.</summary>
    private List<(Zielangabe Ziel, double Gewicht, int Schritte)> Traeume(int wer, Denkstand k, UInt128 w, int ausser = 0, int groesserAls = -1, bool alle = false)
    {
        var l = new List<(Zielangabe Ziel, double Gewicht, int Schritte)>(); var klein = new List<(Zielangabe Ziel, double Gewicht, int Schritte)>();
        foreach (var z in R.Ziele)
        {
            if (z.Nr == ausser || z.Traum == 0 || (z.Mag & w) == 0) continue; int n = SchritteZu(wer, k, z); if (n <= groesserAls || n == 0) continue; double g = R.Gewicht(z, w); if (Fremd(wer, z, w)) g *= R.FremdeGegend; bool traum = R.AlsTraum(n, w); if (!traum && n >= R.TraumVon || !TraeumtDavon(wer, z, w, k)) continue; (traum ? l : klein).Add((z, g, n));
        }
        if (l.Count == 0 && klein.Count > 0) { int max = klein.Max(x => x.Schritte); l = klein.Where(x => x.Schritte == max).ToList(); } return l.OrderByDescending(x => x.Gewicht).ThenBy(x => x.Ziel.Nr).Take(alle ? int.MaxValue : R.Beste).ToList();
    }
    /// <summary>Ein Ziel in einer fremden Gegend zählt halb, außer er mag sie.</summary>
    private bool Fremd(int wer, Zielangabe z, UInt128 w) => z.Gegend switch { "Himalaya" => !R.Hat(w, "mag himalaya") && Heimatkontinent(Wer(wer)) != "Asien", "Alpen" => !R.Hat(w, "mag alpen") && Heimatkontinent(Wer(wer)) != "Europa", "USA" => !R.Hat(w, "mag westküste der usa") && Heimatkontinent(Wer(wer)) != "Nordamerika", _ => false };

    public IReadOnlyList<Vorsatz> Traumvorschlaege(int wer) => _kopf.GetValueOrDefault(wer) is not { } k ? Array.Empty<Vorsatz>() : Traeume(wer, k, Wesen(wer)).Select(x => new Vorsatz(x.Ziel.Nr, FesterBerg(wer, x.Ziel, 0))).ToArray();

    /// <summary>Der Berg dazu, wenn es genau um einen geht. Bei offenen Zielen bleibt es offen, welcher es wird.</summary>
    private string FesterBerg(int wer, Zielangabe z, double wurf, IEnumerable<Bergblick>? auswahl = null)
    {
        var s = z.Suche; if (s.Berge.Length == 1) return s.Berge[0]; if (!s.Einer && !s.Hoechster || (s.Wie & Zielart.Erste) != 0) return ""; var l = (auswahl ?? Erreichbar(wer, z)).ToList(); if (l.Count == 0) return ""; if (s.Hoechster) return (s.StufeAb > 0 ? l.MaxBy(b => Routen(b.Id).Where(r => r.Route.Bekannt).Select(r => r.Stufe).DefaultIfEmpty(0).Max()) : l.MaxBy(b => (b.Wert >= 50 ? 1e5 : 0) * (z.Nr == 7 ? 1 : 0) + b.Hoehe))!.Id; return l[(int)(wurf * Math.Min(5, l.Count))].Id;
    }

    private void TraumAmAnfang(Mensch p, Denkstand k, UInt128 w)
    {
        if (_traum1963 is null) { _traum1963 = new(StringComparer.Ordinal); foreach (var l in K.Regeln.Daten["lebenstraum_1963"].GetProperty("leute").EnumerateArray()) _traum1963[l.GetProperty("name").GetString()!] = l; }
        if (K.Heute != Karriereangaben.Beginn || !_traum1963.TryGetValue(p.Name, out var x) || x.GetProperty("nr").ValueKind != System.Text.Json.JsonValueKind.Number) { NeuerTraum(p.Nummer, k); return; }
        var z = R.Ziel(x.GetProperty("nr").GetInt32()); string berg = ""; if (x.GetProperty("berg").ValueKind == System.Text.Json.JsonValueKind.String) berg = BergNamens(x.GetProperty("berg").GetString()!.Split(',')[0] switch { "Eiger-Nordwand" => "Eiger", "Everest" => "Mount Everest", var n => n })?.Id ?? "";
        NimmTraum(p.Nummer, k, Fasse(p.Nummer, k, z, berg.Length > 0 ? berg : FesterBerg(p.Nummer, z, Wuerfel.Random())));
    }

    private Vorsatzstand Fasse(int wer, Denkstand k, Zielangabe z, string berg)
    {
        var s = z.Suche; int zahl = s.Alle ? Math.Max(1, s.Berge.Length > 0 ? s.Berge.Length : Erreichbar(wer, z, new DateOnly(2000, 6, 1)).Count()) : s.Zahl; int neue = s.Kleiner.Length == 0 ? 0 : K.Ruhm.ChronikVon(wer).Count(e => e.Art == Chronikart.NeueRoute); foreach (int kleiner in s.Kleiner) if (neue < kleiner / 2) zahl = kleiner;      // wer noch kaum neue Routen hat, nimmt sich weniger vor (P216). ANNAHME: kaum heißt weniger als die Hälfte
        var v = new Vorsatzstand { Nr = z.Nr, Berg = berg, Schritte = SchritteZu(wer, k, z), Seit = HeuteNr, Zahl = zahl, Route = Zielroute(z, berg) };
        // Bei Sammlungen zählt, was er schon hat
        if (s.Wie == Zielart.Egal && s.Fenster == 0 && s.Wand.Length == 0 && s.Zaehlt.Length == 0 && s.StufeAb == 0 && zahl > 1) foreach (string id in k.Oben) if (R.Finde(id) is { } b && PasstBerg(wer, s, b) && v.Geschafft.Count < zahl - 1) v.Geschafft.Add((id, HeuteNr)); return v;
    }

    /// <summary>Geht es durch eine bestimmte Wand, etwa die Eiger-Nordwand, gehört die Route zum Ziel. Zuerst die leichteste bekannte dort.</summary>
    private string Zielroute(Zielangabe z, string berg) { var s = z.Suche; return berg.Length == 0 || s.Wand.Length == 0 || (s.Wie & Zielart.Neu) != 0 || R.Berg(berg).Abenteuer ? "" : Routen(berg).Where(r => r.Route.Bekannt && r.Stufe >= s.StufeAb && s.Wand.Any(x => r.Route.Id.Contains(x, StringComparison.Ordinal))).MinBy(r => r.Stufe)?.Route.Id ?? ""; }

    private void NimmTraum(int wer, Denkstand k, Vorsatzstand? neu) { if (k.Traum is { Berg.Length: > 0 } alt) Streiche(_alsErster, alt.Berg, wer); k.Traum = neu; TrageAlsErster(wer, k); }
    private void TrageAlsErster(int wer, Denkstand k) { if (k.Traum is { Berg.Length: > 0, EigeneArt: 0 } t && (R.Ziel(t.Nr).Suche.Wie & Zielart.Erste) != 0) Trage(_alsErster, t.Berg, wer); }

    /// <summary>Er sucht sich einen neuen Traum. Gewürfelt wird nur unter den fünf, die am besten passen.</summary>
    private bool NeuerTraum(int wer, Denkstand k, int ausser = 0)
    {
        var stand = K.Ruhm.Einstellung(wer); if (stand == Einstellung.Rente) return false; var alt = k.Traum?.Vorsatz;
        // In Halbrente nimmt er sich vor, was dann zu ihm passt (P290). Wer ruhiger geworden ist, sucht sich keinen neuen großen Traum mehr (P289)
        if (stand == Einstellung.Halbrente && K.Ruhm.ZielInHalbrente(wer, k.Halb) is { } nr && R.GibtZiel(nr)) { NimmTraum(wer, k, Fasse(wer, k, R.Ziel(nr), FesterBerg(wer, R.Ziel(nr), Wuerfel.Random()))); k.Aufgegeben = false; Melde(new TraumGeaendert(wer, alt, k.Traum!.Vorsatz)); return true; } if (stand == Einstellung.Ruhiger) { k.Aufgegeben = true; return false; }
        var w = Wesen(wer); bool eltern = K.Beziehungen.Kinder(wer) > 0; var passend = Traeume(wer, k, w, ausser == 0 ? k.Zuletzt : ausser, alle: eltern); if (passend.Count == 0) { k.Aufgegeben = true; return false; } Vorsatzstand? neu = null;
        while (neu is null && passend.Count > 0)
        {
            var l = passend.Take(R.Beste).ToList(); double wurf = Wuerfel.Random() * l.Sum(x => x.Gewicht); var wahl = l[^1]; foreach (var x in l) if ((wurf -= x.Gewicht) < 0) { wahl = x; break; }
            // Mit Kindern kommt nur infrage, was ihm die Gefahr noch wert ist (P269)
            neu = Fasse(wer, k, wahl.Ziel, FesterBerg(wer, wahl.Ziel, Wuerfel.Random())); if (eltern && TraumGefahr(wer, k, neu) > Grenze(wer, w, Zielgewicht.Traum)) { neu = null; passend.Remove(wahl); }
        }
        if (neu is null) { k.Aufgegeben = true; K.Ruhm.FindetKeinenTraum(wer); return false; } NimmTraum(wer, k, neu); k.Aufgegeben = false; if (K.Heute != Karriereangaben.Beginn) Melde(new TraumGeaendert(wer, alt, k.Traum!.Vorsatz)); return true;
    }

    /// <summary>Kleinere Ziele neben dem Traum (P216). ANNAHME: zwei auf einmal, ausgesucht wie der Traum.</summary>
    private void KleineZiele(int wer, Denkstand k, UInt128 w)
    {
        var er = Arten(wer, k); IEnumerable<Bergblick> Fuer(Zielangabe z) => Erreichbar(wer, z).Where(b => BergFuerIhn(er, b, z.Suche));
        while (k.Kleine.Count < 2)
        {
            var l = R.Ziele.Where(z => z.Traum == 0 && (z.Mag & w) != 0 && k.Kleine.All(x => x.Nr != z.Nr) && Nur(wer, z.Suche)).Select(z => (Ziel: z, Gewicht: R.Gewicht(z, w))).OrderByDescending(x => x.Gewicht).ThenBy(x => x.Ziel.Nr).Where(x => !x.Ziel.Suche.AmBerg || Fuer(x.Ziel).Any()).Take(R.Beste + 3).ToList(); if (l.Count == 0) return;
            double wurf = Wuerfel.Random() * l.Sum(x => x.Gewicht); var wahl = l[^1].Ziel; foreach (var x in l) if ((wurf -= x.Gewicht) < 0) { wahl = x.Ziel; break; } var v = Fasse(wer, k, wahl, wahl.Suche.Hoechster ? FesterBerg(wer, wahl, 0, Fuer(wahl)) : ""); if (wahl.Suche is { Nur: "rivale", AmBerg: true }) (v.Berg, v.Route) = Gescheiterte(wer).First(); k.Kleine.Add(v); if (K.Heute != Karriereangaben.Beginn) Melde(new ZielGesetzt(wer, v.Vorsatz));
        }
    }

    /// <summary>Was er drei Jahre lang nicht angegangen ist, hat er nicht mehr vor, so weit plant er (P217). Dann ist Platz für ein anderes kleines Ziel.</summary>
    private void ErneuereKleine(int wer, Denkstand k, UInt128 w)
    {
        if (K.Ruhm.Stand(wer) != Karrierestand.Aktiv) return; int alt = HeuteNr - R.VorausJahre * 365; if (k.Kleine.RemoveAll(v => Math.Max(v.Seit, v.Geschafft.Select(g => g.Tag).DefaultIfEmpty(0).Max()) < alt && !k.Plaene.Any(p => v.Berg.Length > 0 && p.Ziel == v.Berg)) > 0 || k.Kleine.Count < 2) KleineZiele(wer, k, w);
    }

    // ---- Scheitern, aufgeben, ein anderer war schneller (P216, P248, P280) ---------------------------------------------------------------------

    private void Gescheitert(int wer, Denkstand k, Vorsatzstand t, UInt128 w) { t.Gescheitert++; if (R.FragtSichNach(w) is { } n && t.Gescheitert % n == 0) FragtSich(wer, "gescheitert"); }

    /// <summary>
    /// Will er noch? Der Körper und der Kopf entscheiden mit. Ob er überhaupt ruhiger wird, fragt danach das Thema Ruhm (P289). ANNAHME: Er gibt auf, wenn seine Verfassung unter 40 liegt, wenn ihm der Traum gefährlicher vorkommt, als er noch in Kauf nimmt, oder wenn er leicht zu entmutigen ist.
    /// </summary>
    private void FragtSich(int wer, string grund)
    {
        if (!_kopf.TryGetValue(wer, out var k) || k.Traum is not { } t || !K.Bestand.Lebt(wer)) return; Melde(new TraumInFrage(wer, t.Vorsatz)); var w = Wesen(wer);
        // Nach der Geburt fragt sich der Spieler nur etwas, wenn sein Traum gefährlicher ist, als er noch in Kauf nimmt (P269)
        if (SelbstDran(wer)) { bool zuViel = TraumGefahr(wer, k, t) > Grenze(wer, w, Zielgewicht.Traum); if (grund != "kind" || zuViel) FrageObNoch(wer, t, grund, zuViel); return; } if (R.Hat(w, "stur")) return;
        if (K.Leute.Verfassung(wer) >= 40 && !(R.Hat(w, "leicht entmutigt") && t.Gescheitert > 0) && TraumGefahr(wer, k, t) <= Grenze(wer, w, Zielgewicht.Traum)) return; GibtAuf(wer, k);
    }
    public void FragtZuerst(int wer, int wen) { if (_kopf.TryGetValue(wer, out var k)) k.Zuerst = wen; }
    public IReadOnlyList<int> Landsleute(string land) => _landsleute.Where(x => K.Regeln.LandDeutsch(x.Key) == land || land == "Sowjetunion" && x.Key != "CHINESE" && Startregeln.Staatskader(x.Key, 1970)).OrderBy(x => x.Key, StringComparer.Ordinal).SelectMany(x => x.Value).Where(K.Bestand.Lebt).ToArray();
    public IReadOnlyList<int> GutGenugFuer(IEnumerable<int> leute, string ziel, string route, DateOnly von, DateOnly bis, int fehltHoechstens = 2, bool auchVergebene = false)
    {
        if (R.Finde(ziel) is not { } b) return Array.Empty<int>(); var r = Route(ziel, route) ?? LeichtesteRoute(ziel); var l = new List<(double Gut, int Wer)>(); foreach (int w in leute)
        {
            if (!Klettert(w) || !K.Leute.KannKlettern(w) || !K.Ruhm.PlantNochNeues(w) || !K.Fahrten.Frei(w, von, bis) && (!auchVergebene || ImWeg(w, von, bis) is not { Length: 1 })) continue; var k = Kraefte(w); double luft = r is null ? 0 : Luft(k, r.Route), hoch = Hoehenluft(k, b); if (luft < -fehltHoechstens || b.Hoehe >= 6000 && hoch < -1) continue; l.Add((Math.Min(luft, 2) + (b.Hoehe >= 6000 ? Math.Min(hoch, 3) : 0) + K.Leute.Koennen(w, Faehigkeit.Ausdauer) * .4, w));
        }
        return l.OrderByDescending(x => x.Gut).ThenBy(x => x.Wer).Select(x => x.Wer).ToArray();
    }
    public IReadOnlyList<string> Traumberge(int wer) => _kopf.GetValueOrDefault(wer)?.Traum is not { } t || R.Ziel(t.Nr) is not { Suche: { AmBerg: true, Abenteuer.Length: 0 } } z ? Array.Empty<string>() : t.Berg.Length > 0 ? new[] { t.Berg } : Erreichbar(wer, z).Where(b => !t.Geschafft.Any(g => g.Was == b.Id)).Take(20).Select(b => b.Id).ToArray();
    public int SchwersteTour(int wer) => _kopf.GetValueOrDefault(wer)?.Stufe ?? 0;
    public void Erreicht(int wer, string was) { if (K.Bestand.Lebt(wer)) Sonst(wer, was); }
    public void NeuesLand(int wer, string vorher) { if (_landsleute.TryGetValue(vorher, out var l)) l.Remove(wer); Landsmann(wer); PlaneNeu(wer); }
    /// <summary>Den Verein zum besten des Landes machen kann sich nur vornehmen, wer einen hat (P278).</summary>
    private const int Vereinsziel = 165;

    public void GibTraumAuf(int wer) { if (K.Bestand.Lebt(wer) && _kopf.TryGetValue(wer, out var k)) GibtAuf(wer, k); }
    private void GibtAuf(int wer, Denkstand k)
    {
        if (k.Traum is not { } t) return; int nr = t.Nr; NimmTraum(wer, k, null); k.Zuletzt = nr; Enttaeuscht(wer, R.VerfassungAufgeben); foreach (var p in k.Plaene.Where(p => p.Art == Vorhabenart.Traum && p.Fahrt == 0).ToArray()) Streiche(k, p); Melde(new TraumGeaendert(wer, t.Vorsatz, null)); if (!SelbstDran(wer)) DenktNach(wer, 30 + (int)Wuerfel.RandRange(60));
    }
    private double TraumGefahr(int wer, Denkstand k, Vorsatzstand t)
    {
        var z = R.Ziel(t.Nr); if (!z.Suche.AmBerg) return 0; if (z.Suche.Abenteuer.Length > 0) return (t.Berg.Length > 0 ? new[] { R.Berg(t.Berg) } : Erreichbar(wer, z).Where(b => !t.Geschafft.Any(g => g.Was == b.Id))).Select(b => GefahrAbenteuer(wer, b)).DefaultIfEmpty(0).Min(); if (t.Berg.Length > 0 && BesteRoute(wer, t.Berg, Zielgewicht.Traum, z, t.EigeneArt) is { } r) return r.Gefahr; if (z.Stufe == 0) return 0;
        double koennen = Math.Max(K.Leute.Koennen(wer, Faehigkeit.Fels), K.Leute.Koennen(wer, Faehigkeit.Eis)); return R.Gefahr(koennen - z.Stufe, z.Hoehe, K.Leute.Koennen(wer, Faehigkeit.Hoehe), (z.Suche.Wie & (Zielart.Neu | Zielart.Erste)) != 0, 0, (z.Suche.Wie & Zielart.Winter) != 0, (z.Suche.Wie & Zielart.Allein) != 0, false, (z.Suche.Wie & (Zielart.OhneFlasche | Zielart.Klein)) != 0);
    }

    /// <summary>Nach einem Unglück: Die einen fragen sich, ob es das wert ist, die anderen zieht es genau dorthin zurück (P248).</summary>
    private void NachUnglueck(int wer, Denkstand k, string ziel)
    {
        var w = Wesen(wer); if (R.FragtSichNachErlebnis(w, true)) FragtSich(wer, "unglueck"); if (ziel.Length > 0 && R.WillZurueck(w) && !SelbstDran(wer) && R.Finde(ziel) is { Abenteuer: false } && !k.Kleine.Any(z => z.Berg == ziel)) { if (k.Kleine.Count >= 2) k.Kleine.RemoveAt(0); k.Kleine.Add(new Vorsatzstand { Nr = 145, Berg = ziel, Schritte = 1, Seit = HeuteNr }); Melde(new ZielGesetzt(wer, k.Kleine[^1].Vorsatz)); }
    }

    private void AndererWarSchneller(int wer, string ziel)
    {
        if (!_kopf.TryGetValue(wer, out var k) || k.Traum is not { } t || t.Berg != ziel || K.Ruhm.ChronikAm(ziel).Any(e => e.Art == Chronikart.Erstbesteigung && e.Wer.Contains(wer))) return; var w = Wesen(wer); bool eigeneArt = Routen(ziel).Any(r => !r.Route.Bekannt && Luft(wer, r.Route) >= 0) || !R.Hat(w, "nie winter") && K.Ruhm.NochOffen(ziel).Contains(Chronikart.ErsteImWinter);
        var (weg, verfassung, schritte) = R.WarSchneller(SchritteZu(wer, k, t), w, false, true, eigeneArt); Enttaeuscht(wer, verfassung); Melde(new AndererWarSchneller(wer, t.Vorsatz, weg)); if (SelbstDran(wer)) { FrageSchneller(wer, t, weg); return; } NachSchnellerem(wer, k, t, weg, schritte);
    }
    /// <summary>Sein eigener Weg: 1 eine neue Route, wenn dort noch eine geht, die er kann, sonst 2 im Winter.</summary>
    private int EigeneArt(int wer, string berg) => Routen(berg).Any(r => !r.Route.Bekannt && Luft(wer, r.Route) >= 0) ? 1 : 2;
    private void NachSchnellerem(int wer, Denkstand k, Vorsatzstand t, Traumweg weg, int schritte)
    {
        Streiche(_alsErster, t.Berg, wer); if (weg is Traumweg.BleibtEigeneArt or Traumweg.GrossesProjektEigeneArt) t.EigeneArt = EigeneArt(wer, t.Berg); else t.EigeneArt = 3; t.Schritte = schritte;      // 3 heißt, dasselbe Ziel ohne der Erste zu sein
        if (weg is Traumweg.Bleibt or Traumweg.BleibtEigeneArt) return; k.Traum = null; if (weg is Traumweg.GrossesProjekt or Traumweg.GrossesProjektEigeneArt) k.Kleine.Insert(0, t); if (!NeuerTraum(wer, k, t.Nr)) Melde(new TraumGeaendert(wer, t.Vorsatz, null));
    }

    // ---- Was die Leute im Kopf bremst (P59, P195, P242) ----------------------------------------------------------------------------------------------

    /// <summary>Hält er dieses Ziel für möglich? Was die Welt schon gesehen hat und wer weiter denkt, weiß das Thema Beziehungen.</summary>
    private bool Moeglich(int wer, Zielangabe z) { var s = z.Suche; return Wagt(s) is { } was ? K.Beziehungen.HaeltFuerMoeglich(wer, wer, was, z.Hoehe) : R.Hat(Wesen(wer), "visionär"); }
    private static Wagnis? Wagt(Zielsuche s) => (s.Wie & Zielart.Winter) != 0 && s.Acht ? Wagnis.AchttausenderImWinter : (s.Wie & Zielart.Klein) != 0 ? Wagnis.Alpinstil : (s.Wie & Zielart.OhneFlasche) != 0 ? Wagnis.OhneFlasche : null;
    /// <summary>Hat es schon jemand geschafft, was am Anfang noch niemand geschafft hatte?</summary>
    private bool SchonGemacht(Zielangabe z)
    {
        var s = z.Suche; if (Wagt(s) is not { } was || was == Wagnis.Alpinstil) return false; var art = was == Wagnis.OhneFlasche ? Chronikart.ErsteOhneFlasche : Chronikart.ErsteImWinter;
        return (s.Berge.Length > 0 ? s.Berge : s.Acht ? R.Berge.Where(b => b.Hoehe >= 8000).Select(b => b.Id) : Array.Empty<string>()).Any(b => K.Ruhm.SchonGeschafft(b) && !K.Ruhm.NochOffen(b).Contains(art));
    }

    public Ansicht WasDenktEr(int wer, Kopfblock block, double hoehe, int leiter = 0)
    {
        var was = block switch { Kopfblock.OhneFlasche => Wagnis.OhneFlasche, Kopfblock.Alpinstil => Wagnis.Alpinstil, _ => Wagnis.AchttausenderImWinter }; if (!K.Beziehungen.HaeltFuerMoeglich(wer, wer, was, hoehe) && (leiter == 0 || leiter == wer || !K.Bestand.Lebt(leiter) || !K.Beziehungen.HaeltFuerMoeglich(wer, leiter, was, hoehe))) return Ansicht.GehtNicht;
        // Es zu glauben heißt noch nicht, es zu wollen. Dafür muss er gut genug sein, und es muss ihm die Gefahr wert sein
        var w = Wesen(wer); double h = K.Leute.Koennen(wer, Faehigkeit.Hoehe), luft = h - (hoehe >= 8500 ? 9 : hoehe >= 8000 ? 8 : 7); if (block == Kopfblock.OhneFlasche && K.Kern.Flaschenwahl is { } fw && fw.Fraglich(hoehe)) { luft = fw.Luft(h, K.Leute.Koennen(wer, Faehigkeit.Ausdauer), hoehe); if (luft < 0) return Ansicht.ZuRiskant; /* dieselbe Regel wie in der Expedition (EICHEN-O) */ luft = fw.Risikoluft(h, K.Leute.Koennen(wer, Faehigkeit.Ausdauer), hoehe); } double gefahr = R.Gefahr(luft, hoehe, h, false, 0, block == Kopfblock.AchttausenderImWinter, false, false, block != Kopfblock.AchttausenderImWinter) + 8; return gefahr <= Grenze(wer, w, Zielgewicht.Gross) ? Ansicht.WillEs : Ansicht.ZuRiskant;
    }


    /// <summary>Zählt dieser Tag dort als Winter (P246)?</summary>
    private bool Winter(Bergblick b, DateOnly tag) => K.Regeln.Jahreszeiten.Winterbegehung(b.Info.Breite, tag);

    // ---- Wie groß etwas für ihn ist (P183, P216) -----------------------------------------------------------------------------------------------------

    public (int Schritte, Zielgroesse Groesse) WieGross(int wer, string ziel, string route = "") => _kopf.GetValueOrDefault(wer) is not { } k ? (0, Zielgroesse.Normal) : WieGross(k, R.Berg(ziel), Route(ziel, route) ?? LeichtesteRoute(ziel), false, false, null, Arten(wer, k));
    private (int, Zielgroesse) WieGross(Denkstand k, Bergblick b, Routenblick? r, bool winter, bool allein, bool? frei = null, Kletterart er = Kletterart.Hoehe)
    {
        var neu = Erstmal.Nichts; if (b.Expedition) neu |= Erstmal.Himalaya; if (b.Patagonien) neu |= Erstmal.Patagonien; if (r is { Bigwall: true }) neu |= Erstmal.Bigwall; if (winter) neu |= Erstmal.Winter; if (allein) neu |= Erstmal.Allein; int stufe = (r?.Stufe ?? (b.Abenteuer ? Abenteuerstufe(b) : 3)) + (winter ? 1 : 0);
        // Höhe allein ist kein Schritt nach oben, wenn sie nicht zu ihm passt (P350)
        double hoehe = (er & Kletterart.Hoehe) == 0 && k.Traum?.Berg != b.Id ? Math.Min(b.Hoehe, R.HoheAb) : b.Hoehe; int n = R.Schritte(k.Stufe, k.Hoch, stufe, hoehe, Planungsregeln.Zahl((UInt128)(ushort)(neu & ~k.Kennt)), (frei ?? !K.Ruhm.SchonGeschafft(b.Id)) || r is { Route.Bekannt: false }, false); return (n, R.Groesse(n, k.Stufe, k.Hoch, stufe, b.Hoehe));
    }

    public (Zielgewicht Gipfel, Zielgewicht Route) WieWichtig(int wer, string ziel, string route = "")
    {
        if (_kopf.GetValueOrDefault(wer) is not { } k) return (Zielgewicht.Normal, Zielgewicht.Training); var g = Zielgewicht.Training; var rt = Zielgewicht.Training;
        // Ein Ziel ist ein Gipfel oder eine Wand. Wer die Eiger-Nordwand will, dem ist der Gipfel nebensächlich (P183)
        void Von(Vorsatzstand v, Zielgewicht z) { var s = R.Ziel(v.Nr).Suche; if (!(v.Berg == ziel || v.Berg.Length == 0 && s.AmBerg && (s.Berge.Contains(ziel) || k.Plaene.Any(p => p.Ziel == ziel && p.Art == Vorhabenart.Traum)))) return; bool wand = s.Wand.Length > 0 || (s.Wie & (Zielart.Neu | Zielart.Frei)) != 0 || v.EigeneArt == 1; if (wand) { if (z > rt) rt = z; } else if (z > g) g = z; }
        var er = Arten(wer, k); var hier = Route(ziel, route) ?? LeichtesteRoute(ziel); bool fremd = wer != K.Spieler && (R.Berg(ziel).Abenteuer ? !MagAbenteuer(wer, Wesen(wer)) : PasstZuIhm(k, er, R.Berg(ziel), hier) <= 0);      // Nur sein Lebenstraum macht ihm etwas Fremdes groß (P350)
        if (k.Traum is { } t) Von(t, Zielgewicht.Traum); foreach (var x in k.Kleine) Von(x, fremd ? Zielgewicht.Normal : Zielgewicht.Gross); if (!fremd && k.Merkliste.Any(m => m.Route == route && route.Length > 0) && rt < Zielgewicht.Gross) rt = Zielgewicht.Gross;
        var groesse = WieGross(k, R.Berg(ziel), hier, false, false, null, er).Item2; var von = groesse switch { Zielgroesse.Locker => Zielgewicht.Training, Zielgroesse.Normal => Zielgewicht.Normal, _ => Zielgewicht.Gross }; if (von == Zielgewicht.Gross && fremd) von = Zielgewicht.Normal; return (g > von ? g : von, rt);
    }
    private Zielgewicht Gewicht(int wer, string ziel, string route) { var (a, b) = WieWichtig(wer, ziel, route); return a > b ? a : b; }

    /// <summary>Wie viel er in Kauf nimmt, mit Familie und knappem Geld (P170, P269, P270). Wer ruhiger geworden ist, höchstens so viel wie bei einem großen Projekt, in Halbrente nur noch so viel wie beim Training (P213, P289).</summary>
    private double Grenze(int wer, UInt128 w, Zielgewicht z, bool neuland = false)
    {
        var stand = K.Ruhm.Einstellung(wer); if (stand >= Einstellung.Halbrente) z = Zielgewicht.Training; else if (stand == Einstellung.Ruhiger && z > Zielgewicht.Gross) z = Zielgewicht.Gross; bool kinder = K.Beziehungen.Kinder(wer) > 0, partner = K.Beziehungen.HatPartner(wer); return R.Grenze(w, z, neuland, !kinder && !partner ? 1 : R.Familie(w, Bedeutung(wer), kinder, partner, MussVerdienen(wer)));
    }
    /// <summary>Lebt er vom Klettern, und reicht das Geld kein Jahr (P270)?</summary>
    private bool MussVerdienen(int wer) { if (K.Geld.Beruf(wer) != "PROFESSIONAL_CLIMBER") return false; var h = K.Geld.Haushalt(wer); return K.Geld.Konto(wer) + K.Geld.Klettergeld(wer) < R.KnappMonate * (h.Wohnkosten + h.Leben + h.Raten); }
}
