using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Leiten;

/// <summary>Was der Spieler tut, wenn jemand von der Expedition fehlt (RETTUNG Punkt 4).</summary>
public enum Suchantwort : byte
{
    /// <summary>Er geht selbst suchen, Feld für Feld.</summary>
    SelbstGehen,
    /// <summary>Er bleibt, und die anderen suchen, wie sie es für richtig halten.</summary>
    AndereSuchen,
    /// <summary>Als Leiter: Heute sucht niemand.</summary>
    HeuteNicht,
    /// <summary>Als Leiter: Die Suche ist zu Ende.</summary>
    Aufhoeren,
}

/// <summary>Was man über die Vermissten weiß. Es steht nur drin, was gemeldet oder gesehen wurde.</summary>
/// <param name="Von">Sie gingen von diesem Lager zum nächsten.</param>
/// <param name="Aussicht">Wie die anderen ihre Aussicht einschätzen.</param>
/// <param name="Gefunden">Sie sind gefunden, und es braucht Leute, um sie hinunterzubringen.</param>
public sealed record Suchlage(IReadOnlyList<int> Wer, int Von, int Tage, HilfeAussicht Aussicht, bool Gefunden, IReadOnlyList<Suchantwort> Antworten);

// Die Suche nach Leuten der Expedition und wie man sie hinunterbringt (P72, P170, P178), in Runden von vier Stunden
public sealed partial class Expedition
{
    /// <summary>Wie viele Helfer und Stunden es vom Weg zwischen zwei Lagern bis ins untere braucht. Setzt, wer die Karte hat. Ohne Karte gilt steiles Gelände (P72).</summary>
    public Func<int, bool, Transport?>? Abtransport { get; set; }
    /// <summary>ANNAHME: Sie liegen in der Mitte der Etappe, also halb so weit wie von Lager zu Lager.</summary>
    private Transport Hinunter(int von, bool hilftMit) => Abtransport?.Invoke(von, hilftMit) is { } t ? t with { Stunden = t.Stunden / 2 } : new(3, Math.Abs(HoeheVon(von + 1) - HoeheVon(von)) / 2 / 150);
    private const double RundeStunden = 4; private const int RundenAmTag = 2;
    /// <summary>ANNAHME: So viele Stunden arbeiten sie an einem Tag, wie bei allem anderen am Berg.</summary>
    private const double Suchtag = 10;

    private HilfeAussicht Hoffnung(IReadOnlyList<Expeditionsteilnehmer> weg, int von, int tage, double hin) => L.Krise.Aussicht(HoeheVon(von + 1), Schutz.Biwak, tage, hin, verletzt: weg.Max(x => x.Vermisst!.Verletzt), oedem: weg.Any(x => x.Vermisst!.Oedem));
    private IEnumerable<Expeditionsteilnehmer[]> Fehlende(bool gefunden) => Leute.Where(x => x.Vermisst is { Aufgegeben: false } v && v.Gefunden == gefunden).GroupBy(x => (x.Vermisst!.Von, x.Vermisst.Seit)).Select(g => g.ToArray());

    /// <summary>
    /// Jeden Morgen: Mit Funk gelten sie nach zwei verpassten Meldungen als überfällig, ohne einen Tag nach der Verabredung. Dann gehen die aus den Lagern suchen, die sich den Weg für sie trauen, nie einer allein, und nur solange es Aussicht gibt.
    /// Gesucht wird in Runden von vier Stunden, zwei am Tag. Ist er gefunden, wird er versorgt und hinuntergebracht, sobald genug Leute da sind. ANNAHME: Gesucht wird auf dem Weg zwischen den Lagern, den alle kennen, also zählt der Ort wie „Plan und letzte Meldung bekannt“.
    /// </summary>
    private void SucheVermisste()
    {
        MerkeZustand(); var beschaeftigt = new HashSet<int>(); foreach (var g in Fehlende(true).ToArray()) BringtHinunter(g, null, 0, beschaeftigt);
        foreach (var alle in Fehlende(false).ToArray())
        {
            // Wer sich wieder aufrappelt, kommt selbst ins nächste Lager darunter
            var (von, seit) = (alle[0].Vermisst!.Von, alle[0].Vermisst!.Seit); foreach (var x in alle.Where(Geht)) { x.Vermisst = null; x.Wo = von; Melde("berg.kommt_wieder_allein", 12, x.Wo, new[] { x.Nummer }, new[] { Ort(x.Wo), 12.0 }, new[] { x.Nummer }).Mit(("tage", Math.Max(1, TagNr - seit)), ("verletzung", Schlimmstes(x))); }
            var weg = alle.Where(x => x.Vermisst is not null).ToArray(); if (weg.Length == 0) continue; int tage = TagNr - seit, ab = Funk ? 1 : 2; if (tage < ab) continue; if (tage == ab) { if (Funk) Melde("berg.funk_nichts_von_ihnen", 7, von).Mit(("von_lager", von), ("tage", tage)); Melde("berg.vermisst", 7, von, new[] { weg[0].Nummer }).Mit(("zahl", weg.Length), ("tage", tage)); }
            var b = Berg.Etappe(von, Heute, false); double hin = b.Stunden / Basislager.TagStunden; var aussicht = Hoffnung(weg, von, tage, hin); var wetter = Berg.Wetter(Heute); if (wetter == Phase.Sturm) { if (aussicht == HilfeAussicht.Keine && tage > 6) SuchtNichtMehr(weg); continue; }
            if (_suchantwort is Suchantwort.HeuteNicht or Suchantwort.SelbstGehen) continue;
            var sicht = wetter == Phase.Gut ? Bergwetter.Gut : Bergwetter.Schnee; var sucher = Suchleute(weg, von, b, aussicht, beschaeftigt).Take(4).ToArray();
            if (sucher.Length < 2) { if (aussicht == HilfeAussicht.Keine) SuchtNichtMehr(weg); continue; }
            Melde("berg.suche", 8, von, new[] { sucher[0].Nummer, weg[0].Nummer }).Mit(("sucher", sucher.Length), ("tage", tage), ("von_lager", von)); foreach (var o in sucher) beschaeftigt.Add(o.Nummer); int runde = 0; bool gefunden = false;
            for (; runde < RundenAmTag && !gefunden; runde++)
            {
                var da = sucher.Where(o => o.M.Lebt).ToArray(); if (da.Length < 2) break; double uhr = 8 + runde * RundeStunden;
                foreach (var o in da) { if (runde == 0) Geht(o, von, von + 1, b.Auf(Tempo(o)), uhr, .2, b); else Geht(o, von + 1, von, b.Ab(Tempo(o)), uhr, 0, b); if (o.M.Lebt) Trifft(o, b, von, uhr + RundeStunden / 2, da); }
                da = sucher.Where(o => o.M.Lebt).ToArray(); if (da.Length < 2) break; foreach (var x in weg) x.Vermisst = x.Vermisst! with { Runden = x.Vermisst.Runden + 1 };
                gefunden = _w.Random() < E.R.FindetVermissten(da.Max(o => o.M.Koerper.Koennen(Faehigkeit.Orientierung)), da.Max(o => o.M.Koerper.Koennen(Faehigkeit.Ueberleben)), PlanBekannt, RundeStunden, sicht);
            }
            foreach (var o in sucher) o.Pause = Math.Max(o.Pause, 1); if (!gefunden) { if (aussicht == HilfeAussicht.Keine) SuchtNichtMehr(weg); else Melde("berg.suche_nichts", 17, von, new[] { weg[0].Nummer }).Mit(("sucher", sucher.Length), ("tage", tage), ("wieder", true)); continue; }
            int wer = sucher.First(o => o.M.Lebt).Nummer; double um = 8 + runde * RundeStunden; foreach (var x in weg) { Melde(x.M.Lebt ? "berg.gefunden_lebend" : "berg.gefunden_tot", um, von, new[] { wer, x.Nummer }).Mit(("tage", tage), ("womit", "gesucht"), ("kann", x.M.Lebt ? x.M.Koerper.Gehen.Kann : null), ("ursache", x.M.Lebt ? null : x.M.Koerper.Ursache), ("verletzung", x.M.Lebt ? Schlimmstes(x) : null)); if (x.M.Lebt) { x.Vermisst = x.Vermisst! with { Gefunden = true }; Versorgt(Von(wer), x, um); Hilft(Von(wer), x); } else { x.Vermisst = null; x.Wo = von; x.TotBekannt = true; Bekannt(x, um); } }
            var lebt = weg.Where(x => x.M.Lebt).ToArray(); if (lebt.Length > 0) BringtHinunter(lebt, sucher.Where(o => o.M.Lebt).ToArray(), Suchtag - runde * RundeStunden, beschaeftigt);
        }
        _suchantwort = null;
    }
    private IEnumerable<Expeditionsteilnehmer> Suchleute(IReadOnlyList<Expeditionsteilnehmer> weg, int von, Etappenblick b, HilfeAussicht aussicht, HashSet<int> beschaeftigt)
    {
        bool Traut(Expeditionsteilnehmer o) { var p = Jetzt(o); return E.Gefahr(p, Sicht(b, p, 2, true) with { ZumZiel = false }) <= E.GrenzeRettung(p, weg.Max(x => o.M.Naehe(x.Nummer)), o.M.Ziel, aussicht); }
        return Da.Where(o => !o.M.Spieler && !beschaeftigt.Contains(o.Nummer) && Math.Abs(o.Wo - von) <= 1 && Lagerhelfer.Taugt(o) && Traut(o)).OrderBy(o => Math.Abs(o.Wo - von)).ThenByDescending(o => o.M.Koerper.Koennen(Faehigkeit.Orientierung));
    }
    /// <summary>Verbinden, schienen und Höhenmedizin, aus dem Vorrat der Expedition (P326).</summary>
    private void Versorgt(Expeditionsteilnehmer wer, Expeditionsteilnehmer x, double uhr)
    {
        bool etwas = false; string? was1 = null; foreach (var was in new[] { Behandlung.Hoehenmedizin, Behandlung.Verbinden, Behandlung.Schienen }) for (int i = 0; i < 4 && K.Versorge(was, wer.M.Koerper, x.M.Koerper, Jahr, Lager[0].Medizin, wer.ArztVonBeruf) is { Geht: true } v; i++) { Lager[0].Medizin -= v.Medizin; etwas = true; was1 = was switch { Behandlung.Verbinden => "verbunden", Behandlung.Schienen => "geschient", _ => "hoehenmedizin" }; if (was == Behandlung.Hoehenmedizin) break; } if (etwas) Melde("berg.versorgt", uhr, x.Vermisst?.Von ?? x.Wo, new[] { wer.Nummer, x.Nummer }).Mit(("was", was1), ("verletzung", Schlimmstes(x)), ("kann", x.M.Koerper.Gehen.Kann));
    }
    /// <summary>Sie bringen ihn ins untere Lager. Sind sie zu wenige, kommen welche dazu, und bis dahin bleiben sie bei ihm.</summary>
    /// <param name="da">Wer schon bei ihm ist, null am nächsten Morgen.</param>
    private void BringtHinunter(Expeditionsteilnehmer[] wen, Expeditionsteilnehmer[]? da, double stunden, HashSet<int> beschaeftigt)
    {
        foreach (var x in wen)
        {
            if (!x.M.Lebt) { x.Wo = x.Vermisst!.Von; x.Vermisst = null; x.TotBekannt = true; _stumm.Add(x.Nummer); Bekannt(x, 8); continue; } int von = x.Vermisst!.Von;
            if (Geht(x)) { x.Vermisst = null; x.Wo = von; Melde("berg.kommt_wieder_allein", 12, von, new[] { x.Nummer }, new[] { Ort(von), 12.0 }, new[] { x.Nummer }).Mit(("verletzung", Schlimmstes(x))); continue; }
            if (Berg.Wetter(Heute) == Phase.Sturm) continue; var b = Berg.Etappe(von, Heute, false); var t = Hinunter(von, x.M.Koerper.EntscheidetMit && Koerperregeln.Schlimmste(x.M.Koerper) < Stufe.SehrSchwer);
            var helfer = (da ?? Array.Empty<Expeditionsteilnehmer>()).ToList(); double h = da is null ? Suchtag : stunden; if (helfer.Count < t.Helfer) helfer.AddRange(Suchleute(wen, von, b, HilfeAussicht.Gut, beschaeftigt).Where(o => !helfer.Contains(o)).Take(t.Helfer - helfer.Count).ToArray()); foreach (var o in helfer) beschaeftigt.Add(o.Nummer);
            if (helfer.Count < t.Helfer) continue; if (x.Vermisst.GetragenH <= 0) Melde("berg.wird_getragen", 8, von, new[] { x.Nummer }).Mit(("leute", helfer.Count), ("verletzung", Schlimmstes(x)), ("zu_lager", von)); double jetzt = Math.Min(h, t.Stunden - x.Vermisst.GetragenH);
            foreach (var o in helfer) { K.Arbeite(o.M.Koerper, Math.Max(0, jetzt), Berg.Luft(HoeheVon(von), Heute, 13), _w, Meldungen); if (o.M.Lebt) Trifft(o, b, von, 13, helfer); o.Pause = Math.Max(o.Pause, 1); }
            double fertig = x.Vermisst.GetragenH + jetzt; if (fertig >= t.Stunden - 1e-6) { x.Vermisst = null; x.Wo = von; Melde("berg.gerettet", 17, von, new[] { x.Nummer }).Mit(("womit", "getragen"), ("zu_lager", von)); } else x.Vermisst = x.Vermisst with { GetragenH = fertig };
        }
    }

    // ---- Der Spieler entscheidet (P170) ---------------------------------------------------------------------------------------------------------------------------

    private Suchantwort? _suchantwort; private int _suchGefragt = -1;
    /// <summary>
    /// Fehlt jemand und gilt als überfällig, sagt der Spieler einmal am Tag, was er tut. Selbst gehen kann er, wenn er in einem Lager daneben ist und gehen kann. Suchen lassen oder aufhören bestimmt nur der Leiter. null, wenn es nichts zu fragen gibt.
    /// </summary>
    public Suchlage? Suchfrage
    {
        get
        {
            if (Stand != Expeditionsstand.Laeuft || _suchGefragt == TagNr || Da.FirstOrDefault(x => x.M.Spieler) is not { } ich || !ich.M.Koerper.EntscheidetMit || Fehlende(false).Concat(Fehlende(true)).FirstOrDefault(g => TagNr - g[0].Vermisst!.Seit >= (Funk ? 1 : 2) - (g[0].Vermisst!.Gefunden ? 1 : 0)) is not { } weg) return null;
            var v = weg[0].Vermisst!; var l = new List<Suchantwort>(); if (Math.Abs(ich.Wo - v.Von) <= 1 && Lagerhelfer.Taugt(ich) && Berg.Wetter(Heute) != Phase.Sturm && Genau is not null) l.Add(Suchantwort.SelbstGehen); l.Add(Suchantwort.AndereSuchen); if (Chef.M.Spieler && !v.Gefunden) { l.Add(Suchantwort.HeuteNicht); l.Add(Suchantwort.Aufhoeren); }
            return new(weg.Select(x => x.Nummer).ToArray(), v.Von, TagNr - v.Seit, Hoffnung(weg, v.Von, TagNr - v.Seit, Berg.Etappe(v.Von, Heute, false).Stunden / Basislager.TagStunden), v.Gefunden, l);
        }
    }
    /// <summary>Die Etappe, auf der der Spieler gesucht hat, ist zu Ende: Wen sie fanden, der ist jetzt unten im Lager, oder man weiß, dass er tot ist.</summary>
    /// <param name="gefunden">Wen sie fanden. Wer nicht dabei ist, bleibt vermisst.</param>
    /// <param name="heim">Wen ein Hubschrauber oder Retter abholten.</param>
    internal void NachDerSuche(IReadOnlyCollection<int> gefunden, IReadOnlyCollection<int> heim)
    {
        foreach (var x in Leute.Where(x => x.Vermisst is not null)) if (gefunden.Contains(x.Nummer)) { x.Wo = x.Vermisst!.Von; x.Vermisst = null; if (!x.M.Lebt) { x.TotBekannt = true; _stumm.Add(x.Nummer); Bekannt(x, 12); } else if (heim.Contains(x.Nummer)) x.Heim = true; } else x.Vermisst = x.Vermisst! with { Runden = x.Vermisst.Runden + 1 };
    }
    /// <summary>Gilt für heute. Geht er selbst, beginnt danach <c>Spielkern.BeginneSuche</c> die Etappe.</summary>
    public void AntworteSuche(Suchantwort a) { if (Suchfrage is not { } s) return; if (!s.Antworten.Contains(a)) throw new ArgumentOutOfRangeException(nameof(a)); _suchGefragt = TagNr; _suchantwort = a; if (a == Suchantwort.Aufhoeren) { var weg = Leute.Where(x => s.Wer.Contains(x.Nummer)).ToArray(); Melde("berg.suche_aufgegeben", 8, s.Von, new[] { weg[0].Nummer }).Mit(("tage", weg[0].Vermisst is { } wv ? Math.Max(1, TagNr - wv.Seit) : null)); SuchtNichtMehr(weg); } }
}
