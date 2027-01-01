using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Entscheiden;

/// <summary>Woran man in einem Einsatz gerade ist (Merkliste 40). Das jeweilige Ziel steht auf der Seite oben.</summary>
public enum Einsatzschritt : byte { Lage, Trupp, Ausruestung, Hinkommen, Finden, Versorgen, Hinunterbringen, BisZumHubschrauber, Warten, Selbst, Herausholen }

/// <summary>Was die Seite über den laufenden Einsatz wissen muss. Es steht nur drin, was der Spieler auch wissen kann.</summary>
/// <param name="HaeltTage">So lange hält er nach eigener Schätzung noch durch, null, wenn man ihn noch nicht gesehen hat.</param>
/// <param name="Gemeldet">Weiß jemand draußen davon?</param>
/// <param name="Abbrechen">Kann man jetzt abbrechen?</param>
public sealed record Einsatzstand(Einsatzschritt Schritt, Mitglied Opfer, double? HaeltTage, bool Gemeldet, bool Abbrechen);

/// <summary>Eine Gruppe ist auf dem Weg zu jemandem in Not (RETTUNG Punkt 4).</summary>
public sealed class Hilfsgang
{
    /// <summary>Nummer der Gruppe in Not und um wen es geht.</summary>
    public required int Ziel { get; init; } public required int Wem { get; init; }
    public Einsatzschritt Schritt { get; internal set; }
    /// <summary>Die eigene Gruppe, die so lange wartet, -1, solange sie noch nicht los sind.</summary>
    internal int Von = -1;
    internal bool Zweit, Leicht, Zurueck; internal Nothandlung? Wahl;
    /// <summary>Wo er ist, weiß man noch nicht genau, sie suchen ihn auf dem Weg, den er gehen wollte.</summary>
    public bool Sucht { get; init; }
    internal int Runden;

    internal JsonArray Speichern() => new(Ziel, Wem, (int)Schritt, Von, Zweit, Leicht, Zurueck, Sucht, Runden);
    internal static Hilfsgang Laden(JsonArray a) => new() { Ziel = a[0]!.GetValue<int>(), Wem = a[1]!.GetValue<int>(), Schritt = (Einsatzschritt)a[2]!.GetValue<int>(), Von = a[3]!.GetValue<int>(), Zweit = a[4]!.GetValue<bool>(), Leicht = a[5]!.GetValue<bool>(), Zurueck = a[6]!.GetValue<bool>(), Sucht = a[7]!.GetValue<bool>(), Runden = a[8]!.GetValue<int>() };
}

// Der Einsatz mit seinen Schritten: Lage, Trupp, Ausrüstung, Hinkommen, Finden, dann mit dem Notfall der anderen zusammen Versorgen und Hinunterbringen. Unterwegs gelten die normalen Regeln für Wege, Wetter und Gefahren.
public sealed partial class Bergtour
{
    private bool FragtHier(Berggruppe g) => Spielweise != Spielweise.Ueberspringen && g.Lebende.Any(l => l.Spieler && l.Koerper.EntscheidetMit);

    /// <summary>Die Gruppe hat gehört, dass jemand in Not ist, und kann etwas tun.</summary>
    internal void BieteHilfeAn(Berggruppe g, Berggruppe z, bool schonZugesagt) { if (g.Hilfsgang is null && z.Not is { } n) g.Hilfsgang = new Hilfsgang { Ziel = z.Nr, Wem = n.Wer, Schritt = schonZugesagt ? Einsatzschritt.Trupp : Einsatzschritt.Lage }; }

    /// <summary>Der Weg zu ihnen: auf der eigenen Linie vor oder zurück, sonst quer über den Berg, so weit sie ihn kennen.</summary>
    private Weg? Hinueber(Berggruppe g, IReadOnlyList<Mitglied> leute, int hier, int dort)
    {
        if (hier == dort) return null; var felder = g.Auf.Stellen.Concat(g.Ab.Stellen).SelectMany(s => s.Glieder).Select(x => x.Feld).ToList(); int[]? weg = null;
        foreach (var linie in new[] { g.Weg, g.Auf, g.Ab }) { var l = linie.Stellen.SelectMany(s => s.Glieder).Select(x => x.Feld).Append(linie.Stellen[^1].FeldBis).ToList(); int a = l.IndexOf(hier), b = l.IndexOf(dort); if (a < 0 || b < 0 || a == b) continue; var t = new List<int>(); foreach (int f in l.Skip(Math.Min(a, b)).Take(Math.Abs(a - b) + 1)) if (t.Count == 0 || t[^1] != f) t.Add(f); if (a > b) t.Reverse(); weg = t.ToArray(); break; }
        weg ??= leute.Where(l => l.Karte is not null).MaxBy(l => l.Koerper.Koennen(Faehigkeit.Orientierung)) is { } k ? _welt.Wegsuche.Wege(k.Karte!, k.Blick, hier, dort, wieviele: 1, tag: Wetter.TagNr(DateOnly.FromDateTime(g.Jetzt))).FirstOrDefault(x => x.Geht)?.Felder : null;
        if (weg is null || weg.Length < 2) return null; for (int i = 1; i < weg.Length; i++) if (!_g.SindNachbarn(weg[i - 1], weg[i])) return null; return Weg.Ueber(_g, weg, _u.Regeln, _welt.Jahr.Steht, "hilfe");
    }
    private Aufstieg? Blick(Berggruppe g, Mitglied[] wer, Weg weg)
    {
        double h = 0, heil = 1, summe = 9, schlimm = 0; bool nacht = false; var (_, dunkel) = V.Hell(g.Jetzt); foreach (var st in weg.Stellen) { var b = V.Stelle(wer, st, Technik.Ueblich, g.Jetzt, st.Hoehenmeter < 0); if (b is null) return null; h += b.Stunden; double c = b.Schlimm.Max(); heil *= 1 - c; schlimm = Math.Max(schlimm, c); foreach (var s in b.Summe) if (s is { } x) summe = Math.Min(summe, x); nacht |= g.Jetzt.AddHours(h) > dunkel; } return new(h, 1 - heil, schlimm, summe, nacht);
    }
    private static Mitglied[] Erste(Berggruppe g) => g.Lebende.OrderBy(l => l.Spieler ? 0 : 1).Take(2).ToArray();
    /// <summary>Die Gruppe in Not, solange man ihr noch helfen kann.</summary>
    private Berggruppe? ZielVon(Hilfsgang h) => Gruppen.FirstOrDefault(x => x.Nr == h.Ziel) is { Stand: Gruppenstand.Unterwegs, Not: not null } z && z.Leute.Any(l => l.Nummer == h.Wem && l.Lebt) ? z : null;

    /// <summary>Lage, Trupp und Ausrüstung, eine Frage nach der anderen. Wahr, solange der Spieler überlegt oder sie nichts anderes tun.</summary>
    private bool PlaneEinsatz(Berggruppe g)
    {
        var h = g.Hilfsgang!; if (h.Schritt > Einsatzschritt.Ausruestung) return false; if (ZielVon(h) is not { } z || !g.Lebende.Any()) { g.Hilfsgang = null; Melde(g, "berg.einsatz_vorbei"); return false; }
        var wer = Erste(g); var weg = Hinueber(g, wer, g.Feld, z.Feld); var a = weg is null ? null : Blick(g, wer, weg); bool da = g.Feld == z.Feld || Meter(g.Feld, z.Feld) <= Rettung!.Regeln.NahM; if (a is null && !da) { g.Hilfsgang = null; Melde(g, "berg.kein_weg_hin"); return false; }
        var opfer = z.Leute.First(l => l.Nummer == h.Wem); var chef = wer[0]; var p = chef.Jetzt(g.Jetzt); double stunden = a?.Stunden ?? 0, haelt = Haelt(z, z.Not!, opfer, wer); var aussicht = Entscheidung.Aussicht(haelt * 24, stunden * 1.5); double gefahr = a is null ? 0 : E.Gefahr(p, Moeglich(a, g, p)), grenze = E.GrenzeRettung(p, chef.Naehe(h.Wem), chef.Ziel, aussicht == HilfeAussicht.Keine ? HilfeAussicht.Gering : aussicht); var koennen = Koennen(g);
        if (FragtHier(g) && h.Wahl is null)
        {
            V.Vergiss(); var m = new List<Notwahl>(); switch (h.Schritt)
            {
                case Einsatzschritt.Lage: m.Add(new(Nothandlung.Hingehen, gefahr, grenze, stunden, 0)); if (z.Not!.Gemeldet is null && ErfaehrtEs(g)) m.Add(new(Nothandlung.MeldeWeiter, 0, grenze, 0, 0)); m.Add(new(Nothandlung.NichtHelfen, 0, grenze, 0, 0)); break;
                case Einsatzschritt.Trupp: if (koennen.Count < 3) { h.Zweit = false; h.Schritt = Einsatzschritt.Ausruestung; return PlaneEinsatz(g); } m.Add(new(Nothandlung.AlleGehen, gefahr, grenze, stunden, 0)); m.Add(new(Nothandlung.ZuZweit, gefahr, grenze, stunden, 0)); m.Add(new(Nothandlung.NichtHelfen, 0, grenze, 0, 0)); break;
                default: m.Add(new(Nothandlung.MitAllem, gefahr, grenze, stunden, 0)); if (koennen.Any(l => l.Geher.LastKg > LeichtHoechstensKg)) m.Add(new(Nothandlung.Leicht, gefahr, grenze, Leichter(g, wer, weg) ?? stunden, 0)); m.Add(new(Nothandlung.NichtHelfen, 0, grenze, 0, 0)); break;
            }
            if (m.Count == 2 && h.Schritt == Einsatzschritt.Ausruestung) { BrichAuf(g, z, h, koennen); return true; }
            _notOffen = (g, m); Notfrage = new Notfallfrage(g, g.Lebende.First(l => l.Spieler), opfer, aussicht, m, m[0].Gefahr <= grenze && aussicht != HilfeAussicht.Keine || h.Schritt != Einsatzschritt.Lage ? 0 : m.Count - 1) { Schritt = h.Schritt }; return true;
        }
        var w = h.Wahl; h.Wahl = null; if (w is Nothandlung.NichtHelfen || w is null && h.Schritt == Einsatzschritt.Lage && (gefahr > grenze || aussicht == HilfeAussicht.Keine)) { g.Hilfsgang = null; Melde(z, "berg.hilfe_verweigert", new[] { chef.Nummer }); return false; }
        if (w == Nothandlung.MeldeWeiter) { z.Not!.Gemeldet = g.Jetzt; Gesehen(z); z.Not.Entschieden = false; Melde(g, "berg.hilfe_gerufen", new[] { chef.Nummer }).Mit(("womit", "funk"), ("fuer", h.Wem)); g.Hilfsgang = null; return false; }
        if (h.Schritt == Einsatzschritt.Trupp) h.Zweit = w == Nothandlung.ZuZweit; if (h.Schritt == Einsatzschritt.Ausruestung) h.Leicht = w == Nothandlung.Leicht; if (h.Schritt < Einsatzschritt.Ausruestung) { h.Schritt++; return PlaneEinsatz(g); } BrichAuf(g, z, h, koennen); return true;
    }
    /// <summary>Wer von ihnen gehen kann.</summary>
    private List<Mitglied> Koennen(Berggruppe g) => g.Lebende.Where(l => l.Koerper.Gehen.Kann == Kann.Selbst && l.Koerper.EntscheidetMit && !l.Hilflos).ToList();
    /// <summary>ANNAHME: Wer leicht geht, nimmt nur mit, was in den kleinen Rucksack passt, und lässt Zelt, Medizin und Flaschen zurück.</summary>
    private const double LeichtHoechstensKg = 5;
    private double? Leichter(Berggruppe g, Mitglied[] wer, Weg? weg) { if (weg is null) return null; var last = wer.Select(l => l.Geher.LastKg).ToArray(); foreach (var l in wer) l.Geher.LastKg = Math.Min(l.Geher.LastKg, LeichtHoechstensKg); V.Vergiss(); try { return Blick(g, wer, weg)?.Stunden; } finally { for (int i = 0; i < wer.Length; i++) wer[i].Geher.LastKg = last[i]; V.Vergiss(); } }

    /// <summary>Sie gehen los. Die eigene Tour wartet so lange, wer nicht mitkommt, geht seinen eigenen Weg weiter.</summary>
    private void BrichAuf(Berggruppe g, Berggruppe z, Hilfsgang h, List<Mitglied> koennen)
    {
        var gehen = h.Zweit ? koennen.OrderBy(l => l.Spieler ? 0 : 1).ThenByDescending(l => l.Koerper.Koennen(Faehigkeit.Ueberleben) + l.Koerper.Koennen(Faehigkeit.Ausdauer)).Take(2).ToList() : g.Lebende.All(koennen.Contains) ? koennen : koennen.Count >= 2 ? koennen : g.Lebende.ToList(); g.Hilfsgang = null;
        var halt = g; if (g.Lebende.Any(l => !gehen.Contains(l))) { halt = Spalte(g, gehen); g.NeuEntscheiden = true; g.Anlass = g.Abwaerts ? Lagenart.Abstieg : Lagenart.NeueStelle; g.Seile.Clear(); if (g.Fuehrer is null) g.LetzterKoerper = Koerperstand(g); }
        Melde(halt, "berg.einsatz_beginnt", new[] { gehen[0].Nummer, h.Wem }).Mit(("leute", gehen.Count())); foreach (var l in gehen) Verlauf.Geholfen.Add(l.Nummer); GehHin(halt, null, z, h, gehen);
    }
    /// <param name="alt">Die Gruppe, mit der sie bis hierher kamen, wenn sie schon unterwegs waren.</param>
    private void GehHin(Berggruppe halt, Berggruppe? alt, Berggruppe z, Hilfsgang h, List<Mitglied> gehen)
    {
        var von = alt ?? halt; int hier = von.Feld; var weg = Meter(hier, z.Feld) <= Rettung!.Regeln.NahM ? null : Hinueber(alt is null ? halt : von, gehen, hier, z.Feld); if (weg is null) weg = Weg.Ueber(_g, new[] { hier, hier == z.Feld ? _g.Nachbarn(hier)[0] : NaechstesFeld(hier, z.Feld) }, _u.Regeln, _welt.Jahr.Steht, "hilfe");
        bool runter = _g.Z[z.Feld] < _g.Z[hier]; bool gleich = Meter(hier, z.Feld) <= Rettung.Regeln.NahM;
        var n = new Berggruppe { Auf = runter ? weg.Zurueck() : weg, Ab = runter ? weg : weg.Zurueck(), Art = halt.Art, Auftrag = halt.Auftrag, Leiter = halt.Leiter, Beginn = von.Jetzt, LosUm = von.Jetzt, Bescheid = true, Neuland = halt.Neuland, NurHin = !runter, NurHinunter = runter, Zelt = von.Zelt && !h.Leicht, Funk = halt.Funk || von.Funk, Medizin = h.Leicht ? 0 : von.Medizin };
        n.Hilfsgang = new Hilfsgang { Ziel = z.Nr, Wem = h.Wem, Schritt = Einsatzschritt.Hinkommen, Von = halt.Nr, Zweit = h.Zweit, Leicht = h.Leicht, Sucht = h.Sucht }; if (!h.Leicht) von.Medizin = 0; n.Leute.AddRange(gehen); foreach (var l in gehen) { von.Leute.Remove(l); if (h.Leicht) l.Geher.LastKg = Math.Min(l.Geher.LastKg, LeichtHoechstensKg); } if (von.Fuehrer is { } f && gehen.Contains(f)) { n.Fuehrer = f; if (ReferenceEquals(von, halt)) halt.Fuehrer = null; }
        von.Seile.Clear(); if (alt is null) halt.Stand = Gruppenstand.BeiAnderen; else { alt.Hilfsgang = null; alt.Stand = Gruppenstand.Unten; } int melden = Ereignisse.Count; var tagFertig = von.TagFertig; Beginne(n); n.Medizin = n.Hilfsgang.Leicht ? 0 : n.Medizin; n.Umkehrzeit = null; n.TagFertig = tagFertig; if (Ereignisse.Count > melden) Ereignisse.RemoveAll(e => e.Kennung == "berg.aufbruch" && Ereignisse.IndexOf(e) >= melden); if (gleich) KommtAn(n);
    }
    private int NaechstesFeld(int hier, int dort) { int best = -1; foreach (int f in _g.Nachbarn(hier)) if (best < 0 || Meter(f, dort) < Meter(best, dort)) best = f; return best; }

    /// <summary>Am Ende des Wegs: bei ihm, oder wieder dort, wo sie losgingen.</summary>
    private void KommtAn(Berggruppe g)
    {
        var h = g.Hilfsgang!; var halt = Gruppen.First(x => x.Nr == h.Von); if (h.Zurueck || g.Umgekehrt) { WiederZurueck(g, halt); return; }
        if (ZielVon(h) is not { } z) { Melde(g, "berg.einsatz_vorbei"); GehZurueck(g); return; }
        if (Meter(g.Feld, z.Feld) > 2 * Rettung!.Regeln.NahM && !(h.Sucht && h.Runden == 0)) { GehHin(halt, g, z, h, g.Lebende.ToList()); return; }          // sie sind inzwischen woanders
        g.Stand = Gruppenstand.AmZiel; g.Dort = true; if (g.Not is not null) { g.Not = null; g.Hilflos = null; } z.Not!.Kommen.Add((g.Jetzt, g.Lebende.Select(l => l.Nummer).ToArray(), 0)); if (z.Jetzt < g.Jetzt && z.Not.StehtBis is { } bis && bis > g.Jetzt) z.Not.Entschieden = false;
    }
    /// <summary>Sie sind wieder dort, wo sie losgingen, und die eigene Tour geht weiter.</summary>
    private void WiederZurueck(Berggruppe g, Berggruppe halt)
    {
        halt.Leute.AddRange(g.Leute); g.Leute.Clear(); g.Seile.Clear(); halt.Jetzt = g.Jetzt; halt.TagFertig = g.TagFertig; halt.Fuehrer ??= g.Fuehrer; halt.Medizin += g.Medizin; g.Medizin = 0; (halt.Not, halt.Hilflos, g.Not, g.Hilflos) = (g.Not, g.Hilflos, null, null); g.Hilfsgang = null; g.Stand = Gruppenstand.Unten; halt.Stand = Gruppenstand.Unterwegs; halt.LosUm ??= halt.Beginn; halt.Seile.Clear(); halt.LetzterKoerper = Koerperstand(halt); halt.NeuEntscheiden = true; halt.Anlass = halt.Abwaerts ? Lagenart.Abstieg : Lagenart.NeueStelle; halt.GefragtAn = -1; halt.OhneFortschritt = 0;
    }
    /// <summary>Den Weg, den sie gekommen sind, wieder zurück.</summary>
    private void GehZurueck(Berggruppe g)
    {
        var h = g.Hilfsgang!; h.Zurueck = true; var halt = Gruppen.First(x => x.Nr == h.Von); if (g.Feld == halt.Feld) { WiederZurueck(g, halt); return; } g.Stand = Gruppenstand.Unterwegs; g.Dort = false;
        if (!g.Abwaerts) { KehreUm(g, "gerufen"); return; }
        var felder = g.Weg.Stellen.Take(g.Stelle).SelectMany(s => s.Glieder).Select(x => x.Feld).Append(g.Feld).ToList(); var t = new List<int>(); foreach (int f in felder) if (t.Count == 0 || t[^1] != f) t.Add(f); t.Reverse(); if (t.Count < 2) { WiederZurueck(g, halt); return; }
        var weg = Weg.Ueber(_g, t.ToArray(), _u.Regeln, _welt.Jahr.Steht, "hilfe"); var n = new Berggruppe { Auf = weg, Ab = weg.Zurueck(), Art = g.Art, Auftrag = g.Auftrag, Leiter = g.Leiter, Beginn = g.Jetzt, LosUm = g.Jetzt, Bescheid = true, NurHin = true, Zelt = g.Zelt, Funk = g.Funk, Medizin = g.Medizin, Hilfsgang = new Hilfsgang { Ziel = h.Ziel, Wem = h.Wem, Schritt = Einsatzschritt.Hinkommen, Von = h.Von, Zurueck = true } }; n.Leute.AddRange(g.Leute); g.Leute.Clear(); g.Medizin = 0; g.Seile.Clear(); g.Dort = false; g.Hilfsgang = null; g.Stand = Gruppenstand.Unten; var tf = g.TagFertig; int m = Ereignisse.Count; Beginne(n); n.TagFertig = tf; n.Umkehrzeit = null; if (Ereignisse.Count > m) Ereignisse.RemoveAll(e => e.Kennung == "berg.aufbruch" && Ereignisse.IndexOf(e) >= m);
    }

    /// <summary>Wer bei den anderen angekommen ist, gehört jetzt zu ihnen. Wurde er dort nicht mehr gebraucht, geht er zurück.</summary>
    private void RaeumeEinsaetzeAuf()
    {
        // Findet sie heute niemand, bleiben sie, wo sie sind
        foreach (var z in Gruppen) if (z.Versteckt && z.Stand == Gruppenstand.Unterwegs && Gruppen.All(x => x.Hilfsgang is not { Sucht: true } h || x.Stand != Gruppenstand.Unterwegs)) z.Stand = Gruppenstand.SitztFest;
        for (int i = 0; i < Gruppen.Count; i++)
        {
            var g = Gruppen[i]; if (g.Dort && (g.Leute.Count == 0 || !Gruppen.Any(z => z.Not is { } n && z.Stand == Gruppenstand.Unterwegs && n.Kommen.Any(k => k.Wer.Contains(g.Leute[0].Nummer))))) { g.Dort = false; if (g.Leute.Count == 0) { if (g.Hilfsgang is null) g.Stand = Gruppenstand.Unten; } else if (g.Hilfsgang is null) { g.Stand = Gruppenstand.Unterwegs; if (!g.Abwaerts) KehreUm(g, "gerufen"); g.NeuEntscheiden = true; } }
            if (g.Hilfsgang is not { Von: >= 0 } h) continue; var halt = Gruppen.First(x => x.Nr == h.Von);
            if (g.Leute.Count == 0 || g.Stand == Gruppenstand.AlleTot || !g.Lebende.Any()) { g.Hilfsgang = null; if (g.Stand is Gruppenstand.Unterwegs or Gruppenstand.AmZiel) g.Stand = g.Leute.Count == 0 ? Gruppenstand.Unten : Gruppenstand.AlleTot; if (halt.Stand == Gruppenstand.BeiAnderen) halt.Stand = halt.Leute.Count == 0 ? Gruppenstand.Unten : Gruppenstand.AlleTot; continue; }
            if (g.Stand == Gruppenstand.Gerettet) { g.Hilfsgang = null; if (halt.Stand == Gruppenstand.BeiAnderen) halt.Stand = halt.Leute.Count == 0 ? Gruppenstand.Unten : Gruppenstand.AlleTot; continue; }
            if (g.Stand == Gruppenstand.AmZiel && ZielVon(h) is null) GehZurueck(g);
        }
    }

    // ---- Finden (P170, P178) ----------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Wen eine Expedition vermisst und der Spieler sucht, und wen davon sie gefunden haben.</summary>
    public List<int> Vermisste { get; } = new(); public List<int> GefundenVonUns { get; } = new();

    /// <summary>Die Vermissten liegen irgendwo auf diesem Weg. Wo, erfährt niemand, bis sie gefunden sind.</summary>
    internal void VerstecktDort(Berggruppe sucher, IReadOnlyList<Mitglied> wer, double anteil, bool bekannt)
    {
        var z = Neben(sucher); z.Leute.AddRange(wer); z.Jetzt = sucher.Jetzt; z.LosUm = z.Jetzt; z.TagFertig = sucher.TagFertig; z.LetztesWetter = sucher.LetztesWetter; z.Versteckt = true; bool runter = sucher.Abwaerts; z.Weg = runter ? z.Ab : z.Auf; z.Abwaerts = runter; z.Stelle = Math.Clamp((int)(anteil * z.Weg.Stellen.Count), 1, Math.Max(1, z.Weg.Stellen.Count - 1)); z.LetzterKoerper = Koerperstand(z); Gruppen.Add(z); Vermisste.AddRange(wer.Select(l => l.Nummer));
        foreach (var l in wer) if (Verlauf.Teilnehmer.All(t => t.Kletterer != l.Nummer)) Verlauf.Teilnehmer.Add(new Tourteilnehmer(l.Nummer, Tourrolle.Teilnehmer));
        var opfer = wer.FirstOrDefault(l => l.Lebt && (l.Hilflos || l.Koerper.Gehen.Kann != Kann.Selbst)) ?? wer.FirstOrDefault(l => l.Lebt); if (opfer is null) z.Stand = Gruppenstand.AlleTot; else { int n = Ereignisse.Count; BeginneNot(z, opfer, Notart.Liegt); Ereignisse.RemoveRange(n, Ereignisse.Count - n); z.Not!.Versorgt = true; }
        sucher.Hilfsgang = new Hilfsgang { Ziel = z.Nr, Wem = (opfer ?? wer[0]).Nummer, Schritt = bekannt ? Einsatzschritt.Hinkommen : Einsatzschritt.Finden, Sucht = true };
    }

    /// <summary>
    /// Sie gehen den Weg ab, den die Vermissten genommen haben. Wer rufen kann, den hört man in Rufweite. Sonst sieht man ihn, wenn man vorbeikommt, mit der Chance aus P170 für einen, dessen Ort man kennt, denn im Schnee übersieht man leicht einen. Hinauf und hinunter kommt man je einmal vorbei.
    /// </summary>
    private void SuchtUnterwegs(Berggruppe g)
    {
        var h = g.Hilfsgang!; if (h.Von >= 0 || g.Stelle >= g.Weg.Stellen.Count || Gruppen.FirstOrDefault(x => x.Nr == h.Ziel) is not { } z || !g.Lebende.Any()) return; double weit = Meter(g.Feld, z.Feld); bool lebt = z.Lebende.Any(), nah = weit <= Rettung!.Regeln.NahM || g.Weg.Stellen[g.Stelle].Glieder.Any(x => x.Feld == z.Feld);
        if (z.Versteckt)
        {
            bool sicher = h.Schritt == Einsatzschritt.Hinkommen ? nah : lebt && z.Lebende.Any(l => l.Koerper.EntscheidetMit) && BekommtMit(g, z); int pass = g.Abwaerts ? 2 : 1;
            if (!sicher && nah && (h.Runden & pass) == 0) { h.Runden |= pass; sicher = _w.Random() < Rettung.Regeln.Findet(_welt.Regeln, g.Lebende.Max(l => l.Koerper.Koennen(Faehigkeit.Orientierung)), g.Lebende.Max(l => l.Koerper.Koennen(Faehigkeit.Ueberleben)), _welt.Regeln.VermisstOrt("gesehen_heute"), Rettung.Regeln.SuchrundeStunden, Vorausschau.Grob(V.Lage(g.Feld, g.Jetzt)), 1); }
            if (!sicher) return; z.Versteckt = false; GefundenVonUns.AddRange(z.Leute.Select(l => l.Nummer)); foreach (var l in g.Lebende) Verlauf.Geholfen.Add(l.Nummer); var wer = g.Lebende.FirstOrDefault(l => l.Spieler) ?? g.Lebende.First(); foreach (var l in z.Leute.ToArray()) Melde(g, l.Lebt ? "berg.gefunden_lebend" : "berg.gefunden_tot", new[] { wer.Nummer, l.Nummer }).Mit(("womit", "gesucht"), ("kann", l.Lebt ? l.Koerper.Gehen.Kann : null), ("ursache", l.Lebt ? null : l.Koerper.Ursache)); h.Schritt = Einsatzschritt.Hinkommen;
            if (!lebt) { g.Hilfsgang = null; if (!g.Abwaerts) KehreUm(g, "gerufen"); return; }
        }
        if (!z.Lebende.Any() || z.Stand != Gruppenstand.Unterwegs) { g.Hilfsgang = null; Melde(g, "berg.einsatz_vorbei"); if (!g.Abwaerts) KehreUm(g, "gerufen"); return; }
        if (!nah) { if (g.Abwaerts == z.Abwaerts || Meter(g.Weg.Stellen[^1].FeldBis, z.Feld) < weit || !g.Abwaerts) return; }
        // Sie sind bei ihm. Ab jetzt sind sie eine Gruppe, versorgen ihn und bringen ihn hinunter
        g.Hilfsgang = null; g.Stand = Gruppenstand.AmZiel; g.Dort = true; if (z.Not is { } n) n.Kommen.Add((g.Jetzt, g.Lebende.Select(l => l.Nummer).ToArray(), 0)); else { z.Leute.AddRange(g.Leute); g.Leute.Clear(); g.Seile.Clear(); g.Stand = Gruppenstand.Unten; }
    }

    /// <summary>In diesem Notfall ist der Spieler Helfer oder Opfer, oder er ist auf dem Weg dorthin. null, wenn nichts ist.</summary>
    public Einsatzstand? Einsatz
    {
        get
        {
            if (Rettung is null || Gruppen.FirstOrDefault(x => x.Leute.Any(l => l.Spieler && l.Lebt)) is not { } g) return null;
            if (g.Hilfsgang is { Zurueck: false } h && !(h.Sucht && g.Abwaerts && g.Stelle >= g.Weg.Stellen.Count) && Gruppen.FirstOrDefault(x => x.Nr == h.Ziel)?.Leute.FirstOrDefault(l => l.Nummer == h.Wem) is { } wem) return new(h.Schritt == Einsatzschritt.Hinkommen && h.Sucht ? Einsatzschritt.Finden : h.Schritt, wem, null, ZielVon(h)?.Not?.Gemeldet is not null, true);
            if (g.Unglueck is { } u && g.Leute.FirstOrDefault(l => u.Wen.Contains(l.Nummer)) is { Spieler: false } dort) return new(Einsatzschritt.Herausholen, dort, null, false, false);
            if (g.Not is not { } n || n.Art == Notart.Toter || g.Leute.FirstOrDefault(l => l.Nummer == n.Wer) is not { Lebt: true } o) return null; double haelt = Haelt(g, n, o, g.Lebende); bool selbst = o.Spieler || n.Art == Notart.SitzenFest || Helfer(g, n).All(l => !l.Spieler);
            return new(selbst ? Einsatzschritt.Selbst : !n.Versorgt ? Einsatzschritt.Versorgen : n.Unterwegs ? n.BisStelle < g.Weg.Stellen.Count ? Einsatzschritt.BisZumHubschrauber : Einsatzschritt.Hinunterbringen : n.Entschieden ? Einsatzschritt.Warten : Einsatzschritt.Lage, o, haelt, n.Gemeldet is not null, !selbst);
        }
    }

    /// <summary>
    /// Der Spieler bricht den Einsatz ab, egal in welchem Schritt. Auf dem Hinweg kehrt seine Gruppe um. Ist er schon bei dem Verletzten, geht er für sich hinunter. Ob das heißt, dass er ihn zurückgelassen hat, sagt P170.
    /// </summary>
    public bool BrichEinsatzAb()
    {
        if (Einsatz is not { Abbrechen: true } || Gruppen.FirstOrDefault(x => x.Leute.Any(l => l.Spieler && l.Lebt)) is not { } g) return false; Frage = null; _offen = null; Notfrage = null; _notOffen = null; var ich = g.Lebende.First(l => l.Spieler);
        if (g.Hilfsgang is { } h)
        {
            if (h.Sucht && h.Von < 0) { Melde(g, "berg.einsatz_abgebrochen", new[] { ich.Nummer, h.Wem }); g.Hilfsgang = null; if (!g.Abwaerts) KehreUm(g, "gerufen"); g.NeuEntscheiden = true; return true; }
            if (h.Von < 0) { g.Hilfsgang = null; if (ZielVon(h) is { } y) Melde(y, "berg.hilfe_verweigert", new[] { ich.Nummer }); g.NeuEntscheiden = true; return true; }
            Melde(g, "berg.einsatz_abgebrochen", new[] { ich.Nummer, h.Wem }); if (ZielVon(h) is { } z) { ImStich(g, z, ich); foreach (var k in z.Not!.Kommen.Where(k => k.Wer.Contains(ich.Nummer)).ToArray()) z.Not.Kommen.Remove(k); } GehZurueck(g); return true;
        }
        // Sind Retter bei ihm, machen sie weiter, und nur der Spieler geht
        if (g.Not!.Retter > 0) { Melde(g, "berg.einsatz_abgebrochen", new[] { ich.Nummer, g.Not.Wer }); var t = Spalte(g, new[] { ich }); t.Suche = null; if (!t.Abwaerts) KehreUm(t, "gerufen"); t.NeuEntscheiden = true; t.Anlass = Lagenart.Abstieg; return true; }
        Melde(g, "berg.einsatz_abgebrochen", new[] { ich.Nummer, g.Not!.Wer }); g.Not.Unterwegs = false; g.Not.BisStelle = int.MaxValue; g.Not.Versorgt = true; g.Not.Entschieden = false; g.Not.Wahl = Nothandlung.Weggehen; return true;
    }
    /// <summary>Er lebt, er hätte noch eine Chance, niemand anders ist unterwegs und niemand draußen weiß davon: Dann hat er ihn zurückgelassen (P170, P130).</summary>
    private void ImStich(Berggruppe g, Berggruppe z, Mitglied wer)
    {
        var n = z.Not!; if (n.Gemeldet is not null || n.Kommen.Any(k => !k.Wer.Contains(wer.Nummer)) || z.Leute.FirstOrDefault(l => l.Nummer == n.Wer) is not { Lebt: true } o || Entscheidung.Aussicht(Haelt(z, n, o, z.Lebende) * 24, 1) == HilfeAussicht.Keine) return;
        LaesstZurueck(g, wer, o);
    }
    private void LaesstZurueck(Berggruppe g, Mitglied l, Mitglied opfer) { Melde(g, "berg.zurueckgelassen", new[] { l.Nummer, opfer.Nummer }).Mit(("lebt", opfer.Lebt), ("hoffnung", opfer.Lebt)); var z = Rettung!.Regeln.HatZurueckgelassen; Rettung.Denkt?.Invoke(opfer.Nummer, l.Nummer, z.Vertrauen, z.Sympathie); Rettung.Merkt?.Invoke(new(opfer.Nummer, l.Nummer, Berganlassart.Zurueckgelassen)); Erlebe(g, l, Erlebnis.Zurueckgelassen, 0, opfer); }

    /// <summary>Eine Gruppe aus einem anderen Team, die Hilfe braucht, gehört ab jetzt zu dieser Tour, damit alles an einer Uhr hängt.</summary>
    internal Berggruppe Uebernimm(Berggruppe fremd)
    {
        var z = Neben(fremd); z.Leute.AddRange(fremd.Leute); z.Fuehrer = fremd.Fuehrer; Weiter(z, fremd); (z.Medizin, z.Funk, z.Not, z.Suche, z.Hilflos, z.ZeltDabei) = (fremd.Medizin, fremd.Funk, fremd.Not, fremd.Suche, fremd.Hilflos, fremd.ZeltDabei); Gesehen(z); z.LosUm = fremd.LosUm; z.Bescheid = fremd.Bescheid; fremd.Not = null; fremd.Hilflos = null; fremd.Suche = null; if (z.Not is { } n) { if (n.Gemeldet is null && n.Boten.Count > 0) n.Angerufen ??= n.Boten.Max(_ => fremd.Jetzt.AddHours(fremd.Abwaerts ? z.Plan.StundenAb[Math.Min(z.Stelle, z.Plan.StundenAb.Length - 1)] : z.PlanZurueck!.Stunden)); n.Boten.Clear(); n.SpielerWeiss = true; n.Entschieden = false; }
        foreach (var l in z.Leute) if (Verlauf.Teilnehmer.All(t => t.Kletterer != l.Nummer)) Verlauf.Teilnehmer.Add(new Tourteilnehmer(l.Nummer, Tourrolle.Teilnehmer)); return z;
    }
}
