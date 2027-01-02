using System.Globalization;
using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Expeditionen;

// Ohne Genehmigung klettern, erwischt werden, erzählen oder schweigen, und die Strafe (P281 bis P284)
public sealed partial class Expeditionsthema
{
    /// <summary>Fahrten ohne Genehmigung, mit der Gebühr, die sie gekostet hätte, und dem Land, das bestraft.</summary>
    private sealed record Heimlichfahrt(Heimlichkeit Wo, int Gebuehr, string Land, bool Erwischt)
    {
        /// <summary>Wer gefragt wurde, abgesagt hat und deshalb davon weiß.</summary>
        public int[] Wissen { get; init; } = Array.Empty<int>();
    }
    private readonly SortedDictionary<int, Heimlichfahrt> _heimlich = new();
    /// <summary>Eine Tour, von der noch niemand weiß.</summary>
    private sealed record Verschwiegen(int Fahrt, string Ziel, string Route, int Leiter, int[] Leute, int[] Oben, int Ab, int BergAb, int BergBis, int Gipfel, bool NeueRoute, bool Flaschen, Heimlichkeit Wo, int Gebuehr, string Land, Fahrtart Art);
    private readonly SortedDictionary<int, Verschwiegen> _still = new();

    private void VerbindeHeimlich()
    {
        Auf<Zwischenfall>(m => { if (m.Art == Zwischenfallart.Festgehalten && _heimlich.TryGetValue(m.Fahrt.Nr, out var h) && h.Erwischt) Bestraft(m.Fahrt.Leute.Where(K.Bestand.Lebt).ToArray(), m.Fahrt.Leiter, h.Land, h.Gebuehr, m.Fahrt.Ziel, h.Wo == Heimlichkeit.Grenze ? "erwischt_grenze" : "erwischt"); });
        Auf<VomBergZurueck>(m => { if (_heimlich.TryGetValue(m.Fahrt.Nr, out var h)) NachHeimlich(m.Fahrt, h, m.Ergebnis); }); Auf<FahrtVorbei>(m => _heimlich.Remove(m.Fahrt.Nr)); Faellig("expeditionen/erzaehlt", v => Erzaehle((int)v.Zahl));
        // Hat ein anderer die Erstbesteigung vor, die er heimlich schon gemacht hat, erzählt er es sofort, egal wie er ist
        Auf<FahrtGeplant>(m => { foreach (var s in _still.Values.Where(s => s.Ziel == m.Fahrt.Ziel && s.Oben.Length > 0 && !s.Leute.Contains(m.Fahrt.Leiter)).ToArray()) if (!K.Ruhm.SchonGeschafft(s.Ziel)) Erzaehle(s.Fahrt); });
        K.Fragen.BeiAntwort("expeditionen/erzaehlen", (q, wahl) => { if (wahl == 0) Erzaehle((int)q.Zahl); else if (q.Angabe.Length == 0) Merke(K.Heute.AddYears(3), "expeditionen/spaeter", K.Spieler, q.Zahl); }); Faellig("expeditionen/spaeter", v => { if (_still.TryGetValue((int)v.Zahl, out var s) && SelbstDran(K.Spieler) && s.Leute.Contains(K.Spieler)) FrageErzaehlen(s, true); });
        K.Fragen.BeiAntwort("expeditionen/strafe", (q, wahl) => { if (wahl == 0 && _sperre.TryGetValue(K.Spieler, out var l)) foreach (var s in l) if (s.Land == q.Angabe && s.Offen > 0) { if (K.Geld.Zahle(K.Spieler, s.Offen, Zahlgrund.Genehmigung)) s.Offen = 0; else Sage(Text("strafe_reicht_nicht", ("land", Landwort(s.Land)), ("m", s.Offen)), 0); } });
    }

    // ---- Wer macht es (P281)? ------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Bekannt ist ein Berg ab Wert 25. Über eine gesperrte Grenze geht, wer in ein Land will, das für ihn ganz zu ist, und im Nachbarland starten kann.</summary>
    private Heimlichkeit Wo(int wer, string ziel, DateOnly tag)
    {
        var b = K.Regeln.Berge[ziel]; if (b.Laender.Select(l => Expeditionsregeln.Damals(l, tag.Year)).Distinct().Count() > 1 && b.Laender.Contains("China") && tag.Year < 1980 && Regel(wer, ziel, tag, 2).Stand == Genehmigungsstand.Gesperrt) return Heimlichkeit.Grenze; return P.Berg(ziel).Wert >= 25 ? Heimlichkeit.Bekannt : Heimlichkeit.Abgelegen;
    }
    public IReadOnlyCollection<int>? WarHeimlichDabei(int fahrtNr) => _still.TryGetValue(fahrtNr, out var s) ? s.Leute : IstHeimlich(fahrtNr) ? K.Fahrten.Finde(fahrtNr)?.Leute : null;
    public bool IstHeimlich(int fahrtNr) => _heimlich.TryGetValue(fahrtNr, out var h) && !h.Erwischt || _still.ContainsKey(fahrtNr);
    /// <summary>Treue, Verantwortungsbewusste und Mitfühlende sagen es gleich, aber nur, wenn sie nicht dabei waren (P239).</summary>
    private bool Verraten(Heimlichfahrt h) => h.Wissen.Any(K.Beziehungen.RedetSofort);
    private bool MachtHeimlich(int wer, string ziel, DateOnly tag, bool nichtErlaubt)
    {
        if (Verschlossen(wer)) return false; var (_, g) = K.Planung.WieGross(wer, ziel); bool traum = K.Planung.Lebenstraum(wer)?.Berg == ziel || g == Zielgroesse.Traum; bool rivale = !K.Ruhm.SchonGeschafft(ziel) && _antrag.Values.Any(a => a.Ziel == ziel && K.Fahrten.Finde(a.Fahrt) is { } f && !f.Leute.Contains(wer)); var w = Wesen(wer); return R.Heimlich(n => P.Hat(w, n), g == Zielgroesse.Gross, traum, Wo(wer, ziel, tag), nichtErlaubt, rivale);
    }
    public bool WuerdeHeimlich(int wer, string ziel, DateOnly tag) => MachtHeimlich(wer, ziel, tag, true);
    private int Gebuehr(Fahrt f) => Math.Max(Regel(0, f.Ziel, f.Abreise, f.Leute.Count).Preis, R.GebuehrWennZu(K.Regeln.Berge[f.Ziel], f.Abreise.Year, f.Leute.Count));
    public void GehHeimlich(int fahrtNr) { if (Geplant(fahrtNr) is { } f) GehtHeimlich(f); }
    /// <summary>Dieses Land bestraft ihn, wenn es auffliegt.</summary>
    private string Strafland(Fahrt f, Heimlichkeit wo) { var l = K.Regeln.Berge[f.Ziel].Laender.Select(x => Expeditionsregeln.Damals(x, f.Abreise.Year)).ToArray(); return wo == Heimlichkeit.Grenze ? l.First(x => x != "China") : l[0]; }
    /// <summary>Im Auftrag eines Vereins oder Staates macht es niemand. Wer nicht mitmachen will, kommt gar nicht erst mit.</summary>
    private void GehtHeimlich(Fahrt f)
    {
        if (_exp.TryGetValue(f.Nr, out var x) && x.Geber.Length > 0) { K.Fahrten.SageAb(f, Platzgrund.KeineGenehmigung); return; } _antrag.Remove(f.Nr); var wo = Wo(f.Leiter, f.Ziel, f.Abreise); _heimlich[f.Nr] = new(wo, Gebuehr(f), Strafland(f, wo), false); K.Geld.SetzeKosten(f.Nr, Zahlgrund.Genehmigung, 0);
        foreach (int w in f.Leute.ToArray()) if (w != f.Leiter && !SelbstDran(w) && f.Stand == Fahrtstand.Geplant && !MachtHeimlich(w, f.Ziel, f.Abreise, true)) { if (_heimlich.TryGetValue(f.Nr, out var h)) _heimlich[f.Nr] = h with { Wissen = h.Wissen.Append(w).ToArray() }; K.Fahrten.Heraus(f, w, Ausfallgrund.Abgesagt); if (f.Leiter == K.Spieler && K.SpielerLebt) Sage(Text("macht_nicht_heimlich", ("wer", Name(w))), w); }
    }

    // ---- Erwischt (P282) ---------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Gewürfelt wird einmal je Tour, bei der Ankunft. Gibt den Tag, an dem die Beamten kommen, oder nichts. In Tibet kommen zwei Monate Haft dazu.</summary>
    public DateOnly? FliegtAuf(Fahrt f)
    {
        if (!_heimlich.TryGetValue(f.Nr, out var h) || h.Erwischt) return null; int andere = K.Zeit.WerIstAm(f.Ziel).Count(x => x.Nr != f.Nr && x.Art == Fahrtart.Expedition); if (Wuerfel.Random() >= R.Erwischt(h.Wo, andere, (Von(f.Nr)?.HochtraegerZahl ?? 0) > 0)) return null;
        _heimlich[f.Nr] = h with { Erwischt = true }; if (h.Wo == Heimlichkeit.Grenze) f.TageZurueck += R.HaftTage; int tage = Math.Max(1, f.BergBis.DayNumber - K.Heute.DayNumber); return K.Heute.AddDays(1 + (int)Wuerfel.RandRange(tage));
    }

    // ---- Erzählen oder schweigen (P283) -----------------------------------------------------------------------------------------------------------------------------

    /// <summary>Weiß die Welt von dieser Tour noch nichts? Fragt der Ruhm, bevor er sie wertet. Wer erwischt wurde, muss nichts mehr erzählen.</summary>
    public bool Schweigt(int fahrtNr) => _heimlich.TryGetValue(fahrtNr, out var h) && !h.Erwischt && !Verraten(h) && K.Fahrten.Finde(fahrtNr) is { } f && f.Leute.Any(K.Bestand.Lebt) && (f.Leute.Contains(K.Spieler) && K.SpielerLebt && K.Seiten.FragtSpieler || !ErzaehltGleich(f));
    private int Redner(Fahrt f) => K.Bestand.Lebt(f.Leiter) ? f.Leiter : f.Leute.First(K.Bestand.Lebt); private int Neigung(int wer) => R.ErzaehltSofort.Count(z => z == "profi" ? K.Geld.Beruf(wer) == Geld.Berufe.Profi : Ist(wer, z)) - R.SchweigtLieber.Count(z => Ist(wer, z));
    private bool ErzaehltGleich(Fahrt f) { int wer = Redner(f), n = Neigung(wer); return n > 0 || n == 0 && !PlantDort(wer, K.Regeln.Berge[f.Ziel].Laender[0]); }
    private bool PlantDort(int wer, string land) => K.Planung.Jahresplan(wer).Any(p => p.Ziel.Length > 0 && p.Ab > K.Heute && K.Regeln.Berge[p.Ziel].Laender.Contains(land)) || K.Planung.Ziele(wer).Any(z => z.Berg.Length > 0 && K.Regeln.Berge[z.Berg].Laender.Contains(land));

    private void NachHeimlich(Fahrt f, Heimlichfahrt h, Bergergebnis e)
    {
        if (h.Erwischt || !f.Leute.Any(K.Bestand.Lebt)) return; var s = new Verschwiegen(f.Nr, f.Ziel, f.Route, f.Leiter, f.Leute.ToArray(), e.Oben.ToArray(), f.Abreise.DayNumber, f.BergAb.DayNumber, f.BergBis.DayNumber, e.Gipfeltag?.DayNumber ?? 0, e.NeueRoute, e.Flaschen, h.Wo, h.Gebuehr, h.Land, f.Art);
        if (!Schweigt(f.Nr)) { if (f.Leute.Contains(K.Spieler) && h.Wissen.FirstOrDefault(K.Beziehungen.RedetSofort) is > 0 and var wer) Sage(Text("hat_es_erzaehlt", ("wer", Name(wer)), ("ziel", Berg(f.Ziel))), wer); AmtHoert(s); return; } _still[f.Nr] = s; if (f.Leute.Contains(K.Spieler) && SelbstDran(K.Spieler) && K.Bestand.Lebt(K.Spieler)) { FrageErzaehlen(s, false); return; }
        // Er hat dort noch etwas vor und wartet damit. Verschlossene erzählen es von sich aus nie
        if (Neigung(Redner(f)) == 0) Merke(K.Heute.AddYears(3), "expeditionen/erzaehlt", 0, f.Nr);
    }
    private void FrageErzaehlen(Verschwiegen s, bool spaeter) => K.Fragen.Stelle("expeditionen/erzaehlen", Text(spaeter ? "frage_doch_erzaehlen" : "frage_erzaehlen", ("ziel", Berg(s.Ziel)), ("prozent", (int)Math.Round(100 * R.AmtGreiftDurch(s.Wo)))), new[] { Text("erzaehlen"), Text("schweigen") }, Neigung(K.Spieler) > 0 ? 0 : 1, 1, K.Heute.AddDays(14), 0, s.Fahrt, spaeter ? "spaeter" : "");

    /// <summary>Jetzt weiß es jeder. Ansehen und Ruhm gibt es wie immer, und das Amt greift vielleicht durch.</summary>
    public void Erzaehle(int fahrtNr)
    {
        if (!_still.Remove(fahrtNr, out var s)) return; static DateOnly D(int t) => DateOnly.FromDayNumber(t); var f = new Fahrt { Nr = s.Fahrt, Von = Kennung, Art = s.Art, Ziel = s.Ziel, Route = s.Route, Leiter = s.Leiter, LeuteListe = s.Leute.ToList(), Abreise = D(s.Ab), BergAb = D(s.BergAb), BergBis = D(s.BergBis), Rueckkehr = D(s.BergBis), Stand = Fahrtstand.Vorbei };
        K.Ruhm.TraegtNach(f, new Bergergebnis(s.Oben, s.Gipfel == 0 ? null : D(s.Gipfel), s.Route, s.NeueRoute, s.Flaschen)); AmtHoert(s);
    }
    private void AmtHoert(Verschwiegen s) { var da = s.Leute.Where(K.Bestand.Lebt).ToArray(); if (da.Length > 0 && Wuerfel.Random() < R.AmtGreiftDurch(s.Wo)) Bestraft(da, s.Leiter, s.Land, s.Gebuehr, s.Ziel, "amt_hoert"); }

    // ---- Die Strafe (P284) ----------------------------------------------------------------------------------------------------------------------------------------

    private void Bestraft(int[] leute, int leiter, string land, int gebuehr, string ziel, string text)
    {
        if (leute.Length == 0) return; int strafe = Expeditionsregeln.Geldstrafe(gebuehr, K.Heute.Year), je = (int)Math.Ceiling(strafe / (double)leute.Length); foreach (int w in leute)
        {
            if (!_sperre.TryGetValue(w, out var l)) _sperre[w] = l = new(); var s = l.FirstOrDefault(x => x.Land == land); if (s is null) l.Add(s = new Sperre { Land = land }); s.Mal++; int jahre = s.Mal > 1 ? R.SperreNochEinmal : R.SperreJahre; s.Bis = K.Heute.AddYears(jahre).DayNumber; bool ich = SelbstDran(w); if (!ich && K.Geld.Konto(w) >= je && K.Geld.Zahle(w, je, Zahlgrund.Genehmigung)) continue; s.Offen += je;
            if (ich) { Sage(Text(text, ("ziel", Berg(ziel)), ("land", Landwort(land)), ("jahre", jahre)), 0); FrageStrafe(s); }
        }
        if (K.Bestand.Lebt(leiter)) NotiereBilanz(leiter, R.BilanzHeimlich);
        // Wer dort gerade etwas geplant hat, bekommt keine Genehmigung mehr
        foreach (int w in leute) foreach (var f in K.Fahrten.Von(w).Where(f => f.Stand == Fahrtstand.Geplant).ToArray()) if (_antrag.TryGetValue(f.Nr, out var a) && a.Land == land) { if (f.Leiter == w) { _antrag.Remove(f.Nr); K.Fahrten.SageAb(f, Platzgrund.KeineGenehmigung); } else K.Fahrten.Heraus(f, w, Ausfallgrund.DarfNicht); }
    }
    /// <summary>Wo die Genehmigung nichts kostet, gibt es auch keine Geldstrafe, nur die Sperre. Reicht sein Geld nicht, erfährt er es nur, gefragt wird er im nächsten Januar, in dem er zahlen könnte.</summary>
    private void FrageStrafe(Sperre s) { if (s.Offen <= 0) return; if (K.Geld.Konto(K.Spieler) < s.Offen) { K.Beziehungen.Notiere(0, Text("frage_strafe", ("land", Landwort(s.Land)), ("m", s.Offen))); return; } K.Fragen.Stelle("expeditionen/strafe", Text("frage_strafe", ("land", Landwort(s.Land)), ("m", s.Offen)), new[] { Text("strafe_zahlen", ("m", s.Offen)), Text("strafe_nicht") }, 0, 1, K.Heute.AddDays(30), 0, s.Offen, s.Land); }
    /// <summary>Wer noch nicht gezahlt hat, überlegt es sich jeden Januar neu, denn bis dahin bleibt das Land für ihn zu.</summary>
    private void ZahltStrafen()
    {
        foreach (var (w, l) in _sperre.ToArray()) { foreach (var s in l) if (s.Offen > 0) { if (SelbstDran(w)) { if (K.Geld.Konto(w) >= s.Offen) FrageStrafe(s); } else if (K.Geld.Konto(w) - K.Planung.Zurueckgelegt(w) >= s.Offen && K.Geld.Zahle(w, s.Offen, Zahlgrund.Genehmigung)) s.Offen = 0; } }
    }

    private void SchreibeHeimlich(JsonObject teil)
    {
        static JsonArray Z(int[] l) => new(l.Select(x => (JsonNode?)x).ToArray()); if (_heimlich.Count > 0) teil["heimlich"] = new JsonArray(_heimlich.Select(h => (JsonNode?)new JsonArray(h.Key, (int)h.Value.Wo, h.Value.Gebuehr, h.Value.Land, h.Value.Erwischt ? 1 : 0, Z(h.Value.Wissen))).ToArray());
        if (_still.Count > 0) teil["still"] = new JsonArray(_still.Values.Select(s => (JsonNode?)new JsonArray(s.Fahrt, s.Ziel, s.Route, s.Leiter, Z(s.Leute), Z(s.Oben), s.Ab, s.BergAb, s.BergBis, s.Gipfel, s.NeueRoute ? 1 : 0, s.Flaschen ? 1 : 0, (int)s.Wo, s.Gebuehr, s.Land, (int)s.Art)).ToArray());
    }
    private void LiesHeimlich(JsonObject teil)
    {
        int I(JsonNode? n) => n!.GetValue<int>(); int[] L(JsonNode? n) => n!.AsArray().Select(I).ToArray(); _heimlich.Clear(); _still.Clear(); foreach (var h in teil["heimlich"]?.AsArray() ?? new JsonArray()) _heimlich[I(h![0])] = new((Heimlichkeit)I(h[1]), I(h[2]), h[3]!.GetValue<string>(), I(h[4]) != 0) { Wissen = h.AsArray().Count > 5 ? L(h[5]) : Array.Empty<int>() };
        foreach (var s in teil["still"]?.AsArray() ?? new JsonArray()) _still[I(s![0])] = new(I(s[0]), s[1]!.GetValue<string>(), s[2]!.GetValue<string>(), I(s[3]), L(s[4]), L(s[5]), I(s[6]), I(s[7]), I(s[8]), I(s[9]), I(s[10]) != 0, I(s[11]) != 0, (Heimlichkeit)I(s[12]), I(s[13]), s[14]!.GetValue<string>(), (Fahrtart)I(s[15]));
    }
}
