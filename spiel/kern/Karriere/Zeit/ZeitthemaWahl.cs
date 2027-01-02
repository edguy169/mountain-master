using System.Text.Json;
using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Zeit;

// Womit der Spieler fährt, hin und zurück getrennt (P73, P132, WM-BEHEBEN D). Alle anderen entscheiden in ZeitthemaReisen wie bisher
public sealed partial class Zeitthema
{
    /// <summary>Was der Spieler für eine Fahrt gewählt hat, und ab der Abreise auch, was er schon bezahlt hat.</summary>
    private sealed class Reisestand { public string Hin = "", Zurueck = "", VonBerg = ""; public bool? Flug, Material; public bool AutoDort, Geflogen, Frei; public int Gezahlt; }
    private readonly SortedDictionary<int, Reisestand> _reisen = new();
    private Reiseentwurf? _entwurf; private bool _waehlt; private string _heimwahl = ""; private (int Tage, int Kosten)? _heimFest;
    /// <summary>So viele Tage vor der Abreise wird noch einmal nachgesehen, ob das Geld für seine Wahl reicht. Das ist vor dem letzten Zahltag.</summary>
    private const int Nachsehen = 2;
    private sealed record EigenerHeimweg(Fahrt Fahrt) : Meldung;

    /// <summary>Eine Reise des Spielers mit allem, was man zum Rechnen braucht.</summary>
    private sealed record Reiselage(int Ich, string Ziel, DateOnly Ab, int Bergtage, IReadOnlyList<int> Leute, int Leiter, Fahrtart Art, Reisewahl Wahl, Fahrt? F, string VonBerg, bool AutoDort) { public bool Leite => Leiter == Ich; }
    /// <summary>Jemand anders zahlt seine Reise. Dann fährt er, wie der Leiter gebucht hat (WM-LÜCKEN B), der Spieler genauso wie alle anderen.</summary>
    private bool Gebucht(Fahrt f, int wer) => f.Leiter != wer && K.Geld.WerZahltReise(f.Nr, wer) != Reisezahler.Selbst;
    private sealed record Weg1(string Id, Reiseangebot A, int Preis, int[] Mit, int Fahrer = 0);
    private sealed record Autofahrt(int Fahrer, int[] Mit, Reiseangebot Auto);
    private sealed record Gerechnet(Weg1 Hin, Weg1 Zurueck, IReadOnlyList<Weg1> Hinwege, IReadOnlyList<Weg1> Rueckwege, string Vorschlag, string VorschlagZurueck, Anmarschauskunft Weg, int Flug, int TageHin, int TageZurueck, bool Bleibt = false) { public int Summe => Hin.Preis + (Bleibt ? 0 : Zurueck.Preis) + Flug; }

    private void VerbindeWahl()
    {
        VerbindeUnterwegs();
        Auf<FahrtGeplant>(m =>
        {
            if (!m.Fahrt.Leute.Contains(K.Spieler)) return; if (_entwurf is { } e && e.Ziel == m.Fahrt.Ziel && m.Fahrt.Leiter == K.Spieler && e.Wahl with { Bleibt = false } != new Reisewahl()) (Stand(m.Fahrt).Hin, Stand(m.Fahrt).Zurueck, Stand(m.Fahrt).Flug, Stand(m.Fahrt).Material) = (e.Wahl.Hin, e.Wahl.Zurueck, e.Wahl.Bergflug, e.Wahl.Material); SiehNach(m.Fahrt);
        });
        Auf<KommtDazu>(m => { if (m.Wer == K.Spieler) SiehNach(m.Fahrt); });
        Auf<NichtDabei>(m => { if (m.Wer == K.Spieler) _reisen.Remove(m.Fahrt.Nr); else OhneSeinAuto(m.Fahrt, m.Wer); }); Auf<FahrtGeplatzt>(m => _reisen.Remove(m.Fahrt.Nr)); Auf<FahrtVorbei>(m => _reisen.Remove(m.Fahrt.Nr));
        Auf<VomBergZurueck>(m => { if (K.SpielerLebt && m.Fahrt.Leiter != K.Spieler && m.Fahrt.Leute.Contains(K.Spieler)) Melde(new EigenerHeimweg(m.Fahrt)); }); Auf<EigenerHeimweg>(m => FaehrtSelbstHeim(m.Fahrt));
        Faellig("zeit/eigener_heimweg", v => { if (K.Fahrten.Finde((int)v.Zahl) is { } f) FaehrtSelbstHeim(f); }); Faellig("zeit/verletzt_los", v => { if (K.Fahrten.Finde((int)v.Zahl) is { Stand: Fahrtstand.Geplant } f) VerletztLos(f); }); Faellig("zeit/reise", v => { if (K.Fahrten.Finde((int)v.Zahl) is { Stand: Fahrtstand.Geplant } f) ReichtEsNoch(f); });
        Auf<JetztHeim>(m => K.Planung.FahrHeim(m.Wer)); Auf<Gewaehlt_>(_ => _waehlt = false); Auf<WiederDaheim>(m => { if (m.Wer == K.Spieler) (_heimwahl, _heimFest) = ("", null); });
    }
    private Reisestand Stand(Fahrt f) { if (!_reisen.TryGetValue(f.Nr, out var s)) _reisen[f.Nr] = s = new(); return s; }
    private static int Ganze(double tage) => (int)Math.Ceiling(tage - .5);
    private static bool EigenesAuto(string id) => id is "auto" or "motorrad" or Karriere.Reisewahl.Mitnehmen;
    private static string Kennwort(Reiseart a) => a.ToString().ToLowerInvariant();

    // ---- Was er vorhat -----------------------------------------------------------------------------------------------------------------------

    private Reiselage? LageFuer(int wer, string ziel, DateOnly tag)
    {
        if (wer != K.Spieler) { foreach (var x in K.Fahrten.Von(wer)) if (x.Ziel == ziel && x.Abreise == tag && K.Bestand.Lebt(wer) && Gebucht(x, wer)) return Aus(x, wer); return null; }
        if (!K.SpielerLebt) return null; if (_entwurf is { } e && e.Ziel == ziel) return Aus(e) with { Ab = tag };
        var f = K.Fahrten.Von(wer).Where(x => x.Ziel == ziel).OrderBy(x => Math.Abs(x.Abreise.DayNumber - tag.DayNumber)).ThenBy(x => x.Nr).FirstOrDefault(); return f is null ? null : Aus(f) with { Ab = f.Stand == Fahrtstand.Geplant ? tag : f.Abreise };
    }
    private Reiselage Aus(Reiseentwurf e) => new(K.Spieler, e.Ziel, e.Abreise, e.Bergtage, e.Leute, K.Spieler, e.Art, e.Wahl, null, "", false);
    private Reiselage Aus(Fahrt f) => Aus(f, K.Spieler);
    private Reiselage Aus(Fahrt f, int wer) { var s = wer == K.Spieler ? _reisen.GetValueOrDefault(f.Nr) : null; return new(wer, f.Ziel, f.Abreise, f.BergBis.DayNumber - f.BergAb.DayNumber + 1, f.Leute, f.Leiter, f.Art, wer == K.Spieler ? Reisewahl(f) : new(), f, s?.VonBerg ?? "", s?.AutoDort ?? false); }
    public Reisewahl Reisewahl(Fahrt f) { bool bleibt = f.OhneHeimreise && f.Leiter == K.Spieler; return !Gebucht(f, K.Spieler) && _reisen.TryGetValue(f.Nr, out var s) ? new(s.Hin, s.Zurueck, s.Flug, bleibt, s.Material) : new(Bleibt: bleibt); }
    private int Teamtage(Reiselage l) => l.F is { } f && !l.Leite ? f.BergAb.DayNumber - f.Abreise.DayNumber : int.MaxValue;

    /// <summary>Die Reise des Spielers, wenn sie anders ist als bei allen anderen: weil er etwas gewählt hat, weil er von einem anderen Berg kommt oder weil das Übliche zu spät fürs Team wäre. Sonst null.</summary>
    private Gerechnet? Gewaehlt(int wer, string ziel, DateOnly tag)
    {
        if (LageFuer(wer, ziel, tag) is not { } l) return null; if (l.F is { } b && Gebucht(b, wer)) return NachBuchung(b, l); if (l.Wahl == new Reisewahl() && l.VonBerg.Length == 0 && (l.Leite || Plan(wer, ziel, l.Ab).Tage <= Teamtage(l)) && !Autos(l).Any(a => a.Mit.Contains(wer))) return null; /* sitzt er bei einem im Auto, gilt überall sein Teil vom Benzin (WM-NACHFIX F29) */ return Rechne(l);
    }

    /// <summary>
    /// Bezahlt jemand anders, nimmt er dasselbe wie der Leiter, von seinem Wohnort aus. Sitzt er beim Leiter im Auto, kostet es die Kasse seinen Teil vom Benzin.
    /// ANNAHME: Gibt es das bei ihm nicht, käme er zu spät oder trampt der Leiter, bucht der Leiter ihm das Beste nach Preis und Zeit.
    /// </summary>
    private Gerechnet NachBuchung(Fahrt f, Reiselage l)
    {
        var p = Plan(l.Ich, l.Ziel, l.Ab, true); int mehr = p.Tage - Ganze(p.Womit.Tage), spaetestens = Teamtage(l); var (weg, flug) = Bergweg(l, p); var leiter = f.Leiter == K.Spieler && K.SpielerLebt ? Rechne(Aus(f)) : null; var womit = leiter is null ? Plan(f.Leiter, l.Ziel, l.Ab).Womit.Art : default;
        var auto = leiter is null ? AutoVon(f, f.Leiter, f.Leute.Where(K.Bestand.Lebt).ToArray(), l.Ziel, l.Ab, spaetestens, new HashSet<int>()) : leiter.Hin.Id == Karriere.Reisewahl.Mitnehmen ? new Autofahrt(f.Leiter, leiter.Hin.Mit.Prepend(f.Leiter).ToArray(), leiter.Hin.A) : null;
        Weg1 Nimm(IReadOnlyList<Reiseangebot> angebote, Reiseart art, int bis)
        {
            if (auto is not null && auto.Mit.Contains(l.Ich)) return new(Karriere.Reisewahl.Mitfahren + f.Leiter, auto.Auto, Teil(auto.Auto, auto.Mit.Length), auto.Mit.Where(w => w != l.Ich).ToArray(), f.Leiter);
            var da = angebote.Where(a => Ganze(a.Tage) + mehr <= bis).ToArray(); var a = (art is Reiseart.Trampen or Reiseart.Auto or Reiseart.Motorrad ? null : da.FirstOrDefault(x => x.Art == art)) ?? Guenstig(da, Tageswert(l.Ich), int.MaxValue) ?? angebote.MinBy(x => x.Tage)!; return new(Kennwort(a.Art), a, a.Preis, Array.Empty<int>());
        }
        var hin = Nimm(Angebote(Zuhause(l.Ich), Strasse(l.Ziel, l.Ab.Year), l.Ab), leiter?.Hin.A.Art ?? womit, spaetestens); var zurueck = Nimm(Angebote(Strasse(l.Ziel, l.Ab.Year), Wohnort(l.Ich), l.Ab), leiter?.Zurueck.A.Art ?? womit, int.MaxValue);
        return new(hin, zurueck, new[] { hin }, new[] { zurueck }, hin.Id, zurueck.Id, weg, flug, Ganze(hin.A.Tage) + mehr, Ganze(zurueck.A.Tage) + mehr);
    }

    private Gerechnet Rechne(Reiselage l)
    {
        if (l.F is { } gebucht && Gebucht(gebucht, l.Ich)) return NachBuchung(gebucht, l);
        var p = Plan(l.Ich, l.Ziel, l.Ab); int mehr = p.Tage - Ganze(p.Womit.Tage); var (weg, flug) = Bergweg(l, p); var hin = Hinwege(l); string vor = Vorschlag(l, p, hin, mehr); var h = hin.FirstOrDefault(x => x.Id == l.Wahl.Hin) ?? hin.First(x => x.Id == vor);
        int tageHin = Ganze(h.A.Tage) + mehr; var zurueck = Rueckwege(l, h, l.Ab.AddDays((l.Leite ? tageHin : Teamtage(l)) + l.Bergtage)); string wie = l.VonBerg.Length > 0 && !l.AutoDort ? Kennwort(p.Womit.Art) : h.Id;
        string vorZ = (zurueck.FirstOrDefault(x => x.Id == wie) ?? zurueck.FirstOrDefault(x => x.A.Art == h.A.Art) ?? zurueck.Where(x => x.A.Art != Reiseart.Trampen).MinBy(x => x.Preis) ?? zurueck[0]).Id; var z = zurueck.FirstOrDefault(x => x.Id == l.Wahl.Zurueck) ?? zurueck.First(x => x.Id == vorZ);
        return new(h, z, hin, zurueck, vor, vorZ, weg, flug, tageHin, Ganze(z.A.Tage) + mehr, l.Wahl.Bleibt);
    }
    /// <summary>Was das Spiel von sich aus nimmt. Käme er damit zu spät für sein Team, das Günstigste, das noch rechtzeitig da ist.</summary>
    private string Vorschlag(Reiselage l, (Reiseangebot Womit, Anmarschauskunft Weg, int Tage, int Kosten, int Flug) p, IReadOnlyList<Weg1> hin, int mehr)
    {
        if (l.VonBerg.Length > 0) { var b = Weiterweg(l.Ich, l.VonBerg, l.Ziel, l.Ab); return (hin.FirstOrDefault(x => x.A.Art == b?.Art) ?? hin.MinBy(x => x.Preis)!).Id; } if (Autos(l with { Wahl = l.Wahl with { Hin = "" } }).FirstOrDefault(a => a.Mit.Contains(l.Ich)) is { } auto && hin.FirstOrDefault(x => x.Id == (auto.Fahrer == l.Ich ? Karriere.Reisewahl.Mitnehmen : Karriere.Reisewahl.Mitfahren + auto.Fahrer)) is { } sitzt) return sitzt.Id;
        int spaetestens = Teamtage(l); if (p.Tage <= spaetestens) return Kennwort(p.Womit.Art); return (hin.Where(x => Ganze(x.A.Tage) + mehr <= spaetestens).MinBy(x => x.Preis) ?? hin.First(x => x.A.Art == p.Womit.Art)).Id;
    }

    // ---- Hin und zurück ----------------------------------------------------------------------------------------------------------------------

    private Reisepunkt Strasse(string ziel, int jahr) => Z.Anmarsch(ziel, jahr, false, K.Kern.Marschregeln).Start;
    private IReadOnlyList<Weg1> Hinwege(Reiselage l)
    {
        var start = Strasse(l.Ziel, l.Ab.Year); if (l.VonBerg.Length > 0) { var alle = Angebote(Strasse(l.VonBerg, l.Ab.Year), start, l.Ab, l.AutoDort ? Eigenes(l.Ich) : Fahrzeug.Keins).Select(a => new Weg1(Kennwort(a.Art), a, a.Preis, Array.Empty<int>())).ToArray(); var eigen = alle.Where(x => EigenesAuto(x.Id)).ToArray(); return l.AutoDort && eigen.Length > 0 ? eigen : alle; }
        var w = Angebote(Zuhause(l.Ich), start, l.Ab, Eigenes(l.Ich)).Select(a => new Weg1(Kennwort(a.Art), a, a.Preis, Array.Empty<int>())).ToList();
        if (AutoVon(l.Ich, l, new HashSet<int>(), true) is { } ich) w.Add(new(Karriere.Reisewahl.Mitnehmen, ich.Auto, Teil(ich.Auto, ich.Mit.Length), ich.Mit.Where(x => x != l.Ich).ToArray()));
        foreach (int f in l.Leute) if (f != l.Ich && K.Bestand.Lebt(f) && AutoVon(f, l, new HashSet<int>(), true) is { } a && a.Mit.Contains(l.Ich)) w.Add(new(Karriere.Reisewahl.Mitfahren + f, a.Auto, Teil(a.Auto, a.Mit.Length), a.Mit.Where(x => x != l.Ich).ToArray(), f));
        return w;
    }
    private IReadOnlyList<Weg1> Rueckwege(Reiselage l, Weg1 hin, DateOnly tag)
    {
        var start = Strasse(l.Ziel, l.Ab.Year); if (hin.Id == Karriere.Reisewahl.Mitnehmen) return new[] { hin }; bool auto = EigenesAuto(hin.Id) || l.AutoDort; var w = Angebote(start, Zuhause(l.Ich), tag, auto ? Eigenes(l.Ich) : Fahrzeug.Keins).Select(a => new Weg1(Kennwort(a.Art), a, a.Preis, Array.Empty<int>())).ToList();
        if (auto && w.Any(x => EigenesAuto(x.Id))) return w.Where(x => EigenesAuto(x.Id)).ToArray();       // das Auto muss wieder heim
        if (hin.Fahrer > 0) w.Add(hin);
        // Fährt ohnehin jemand mit dem Auto hin, der in der Nähe wohnt, und ist noch ein Platz frei, kann er zurück bei ihm einsteigen
        foreach (var a in Autos(l with { Wahl = l.Wahl with { Hin = hin.Id } })) if (a.Fahrer != hin.Fahrer && a.Fahrer != l.Ich && !a.Mit.Contains(l.Ich) && a.Mit.Length < Z.Reisen.Fahrzeuge[Eigenes(a.Fahrer)].Plaetze && WohnenNah(l.Ich, a.Fahrer)) w.Add(new(Karriere.Reisewahl.Mitfahren + a.Fahrer, a.Auto, Teil(a.Auto, a.Mit.Length + 1), a.Mit, a.Fahrer));
        return w;
    }
    private static int Teil(Reiseangebot auto, int leute) => (int)Math.Round(auto.Preis / (double)leute);

    /// <summary>
    /// Wer bei diesem Fahrer im Auto sitzt: wer in der Nähe wohnt, und alle teilen sich das Benzin (P73). ANNAHME: Das machen sie, wenn es für jeden darin billiger ist als seine eigene Fahrt und sie rechtzeitig ankommen.
    /// </summary>
    /// <param name="gewollt">Der Spieler will in diesem Auto sitzen. Dann bekommt er zuerst einen Platz, und ob es für ihn billiger ist, ist seine Sache. Fährt er selbst, steigt nur ein, für wen es sich lohnt.</param>
    private Autofahrt? AutoVon(int fahrer, Reiselage l, IReadOnlySet<int> sitzt, bool gewollt) => AutoVon(l.F, fahrer, l.Leute.Where(K.Bestand.Lebt).ToArray(), l.Ziel, l.Ab, l.Leite && gewollt ? int.MaxValue : l.F is { } f ? f.BergAb.DayNumber - f.Abreise.DayNumber : int.MaxValue, sitzt, gewollt ? l.Ich : 0);
    /// <param name="f">Wessen Reise ein anderer zahlt, der fährt höchstens beim Leiter mit und nimmt selbst niemanden mit.</param>
    private Autofahrt? AutoVon(Fahrt? f, int fahrer, IReadOnlyList<int> da, string ziel, DateOnly ab, int spaetestens, IReadOnlySet<int> sitzt, int ich = 0)
    {
        var eigen = Eigenes(fahrer); if (eigen is Fahrzeug.Keins or Fahrzeug.Motorrad || sitzt.Contains(fahrer) || f is not null && Gebucht(f, fahrer)) return null; Reiseangebot Sonst(int w) => Plan(w, ziel, ab).Womit; if (fahrer != ich && Sonst(fahrer).Art == Reiseart.Trampen) return null;
        if (Reisearten(fahrer, ziel, ab).FirstOrDefault(x => x.Art == Reiseart.Auto) is not { } auto || Ganze(auto.Tage) > spaetestens) return null;
        var will = da.Where(w => w != fahrer && !sitzt.Contains(w) && (f is null || fahrer == f.Leiter || !Gebucht(f, w)) && (w == ich || Sonst(w).Art != Reiseart.Trampen) && WohnenNah(w, fahrer)).OrderBy(w => w == ich ? 0 : 1).ToList();
        while (true)
        {
            var mit = will.Take(Z.Reisen.Fahrzeuge[eigen].Plaetze - 1).Prepend(fahrer).ToArray(); if (mit.Length < 2) return null; int teil = (int)Math.Round(2.0 * auto.Preis / mit.Length); int lieber = mit.FirstOrDefault(w => w != ich && 2 * Sonst(w).Preis < teil); if (lieber == 0) return new(fahrer, mit, auto); if (fahrer != ich || fahrer == lieber) return null; will.Remove(lieber);
        }
    }
    /// <summary>Alle Autos, mit denen das Team hinfährt, nach der Wahl des Spielers.</summary>
    private List<Autofahrt> Autos(Reiselage l)
    {
        var aus = new List<Autofahrt>(); var sitzt = new HashSet<int>(); void Dazu(Autofahrt? a) { if (a is null) return; aus.Add(a); foreach (int w in a.Mit) sitzt.Add(w); } string id = l.Wahl.Hin; var da = l.Leute.Where(K.Bestand.Lebt).ToArray(); int spaetestens = l.F is { } f ? f.BergAb.DayNumber - f.Abreise.DayNumber : int.MaxValue;
        if (id == Karriere.Reisewahl.Mitnehmen) Dazu(AutoVon(l.Ich, l, sitzt, true)); else if (Fahrer(id) is > 0 and var x) Dazu(AutoVon(x, l, sitzt, true)); if (id.Length > 0 || l.VonBerg.Length > 0) sitzt.Add(l.Ich);
        foreach (int fahrer in da) Dazu(AutoVon(l.F, fahrer, da, l.Ziel, l.Ab, spaetestens, sitzt)); return aus;
    }
    private static int Fahrer(string id) => id.StartsWith(Karriere.Reisewahl.Mitfahren, StringComparison.Ordinal) ? int.Parse(id.AsSpan(Karriere.Reisewahl.Mitfahren.Length), System.Globalization.CultureInfo.InvariantCulture) : 0;

    // ---- Zum Berg fliegen --------------------------------------------------------------------------------------------------------------------

    /// <summary>Zu Fuß und mit dem Flugzeug. null, wenn es das eine oder das andere dort nicht gibt.</summary>
    private (Anmarschauskunft Fuss, Anmarschauskunft Flug, int Preis)? Bergwege(string ziel, DateOnly tag)
    {
        var fuss = Z.Anmarsch(ziel, tag.Year, false, K.Kern.Marschregeln).Weg; var flug = Z.Anmarsch(ziel, tag.Year, true, K.Kern.Marschregeln).Weg; if (fuss.Flug > 0 || flug.Flug == 0 || flug.Gehtage >= fuss.Gehtage) return null;
        double laenger = K.Expeditionen.AnmarschMal(ziel, tag); return (fuss with { Gehtage = fuss.Gehtage * laenger }, flug with { Gehtage = flug.Gehtage * laenger }, 2 * (int)Math.Ceiling((double)flug.Flug / Z.Reisen.Bergflug.Plaetze));
    }
    private (Anmarschauskunft Weg, int Flug) Bergweg(Reiselage l, (Reiseangebot Womit, Anmarschauskunft Weg, int Tage, int Kosten, int Flug) p)
    {
        if (Bergwege(l.Ziel, l.Ab) is not { } b) return (p.Weg, p.Flug); int ohne = p.Flug - (p.Weg.Flug > 0 ? b.Preis : 0); bool fliegt = l.Leite ? l.Wahl.Bergflug ?? p.Weg.Flug > 0 : (l.F is { } f && f.Leiter == K.Spieler ? Reisewahl(f).Bergflug : null) ?? Plan(l.Leiter, l.Ziel, l.Ab).Weg.Flug > 0; return fliegt ? (b.Flug, ohne + b.Preis) : (b.Fuss, ohne);
    }
    /// <summary>So viele Tage dauert der Weg von der Straße ins Basislager und wieder zurück, mit Pausen, wie in <see cref="Bergtage"/>.</summary>
    private int Wegtage(Anmarschauskunft a) => (int)Math.Ceiling(a.Gehtage) + (int)Math.Ceiling(a.Gehtage * FernR.RueckmarschMal) + a.Ruhetage;
    public int Wegtage(Bergwegzeile b) => (int)Math.Ceiling(b.Gehtage) + (int)Math.Ceiling(b.Gehtage * FernR.RueckmarschMal) + b.Ruhetage;
    public bool FliegtZumBerg(Fahrt f) => Bergwege(f.Ziel, f.Abreise) is not null && ((f.Leiter == K.Spieler && K.SpielerLebt ? Reisewahl(f).Bergflug : null) ?? Plan(f.Leiter, f.Ziel, f.Abreise).Weg.Flug > 0);
    private bool GeradeGeflogen(string ziel) => K.Spieler != 0 && K.Fahrten.Laufende(K.Spieler) is { Stand: Fahrtstand.AmBerg } f && f.Ziel == ziel && _reisen.TryGetValue(f.Nr, out var s) && s.Geflogen;
    public bool InsLagerGeflogen(Fahrt f) => _reisen.TryGetValue(f.Nr, out var s) && s.Geflogen && Z.Anmarsch(f.Ziel, f.Abreise.Year, true, K.Kern.Marschregeln).Weg.Hubschrauber;

    // ---- Auskunft für die Seite --------------------------------------------------------------------------------------------------------------

    public Reiseauskunft? Reisewege(Reiseentwurf e) => K.SpielerLebt ? Auskunft(Aus(e)) : null;
    public Reiseauskunft? Reisewege(Fahrt f) => K.SpielerLebt && f.Leute.Contains(K.Spieler) && !f.Geblieben.Contains(K.Spieler) && (f.Stand is Fahrtstand.Geplant or Fahrtstand.Hinreise or Fahrtstand.AmBerg || f.Stand == Fahrtstand.Rueckreise && f.Leiter == K.Spieler && f.BergBis == K.Heute && f.Rueckkehr > K.Heute) ? Auskunft(Aus(f)) : null;
    private Reiseauskunft Auskunft(Reiselage l)
    {
        var g = Rechne(l); var f = l.F; int ich = l.Ich, konto = K.Geld.Konto(ich); bool geplant = f is null or { Stand: Fahrtstand.Geplant }; var s = f is null ? null : _reisen.GetValueOrDefault(f.Nr); var zahlt = f is null ? Reisezahler.Selbst : K.Geld.WerZahltReise(f.Nr, ich); bool gebucht = f is not null && Gebucht(f, ich); int teamtage = Teamtage(l);
        int mehr = g.TageHin - Ganze(g.Hin.A.Tage); var ankunft = geplant ? l.Ab.AddDays(l.Leite ? g.TageHin : teamtage) : f!.BergAb; var fort = f is { Stand: not Fahrtstand.Geplant } ? f.Stand == Fahrtstand.Rueckreise ? K.Heute : f.BergBis.AddDays(1) : ankunft.AddDays(l.Bergtage);      // der Tag, an dem die Heimreise beginnt
        // Was das Team nicht mitmacht oder er selbst nicht kann, steht dabei, bevor er es wählt
        (Reisegrund, int) Zeit(DateOnly heim) { var bis = f?.Rueckkehr ?? l.Ab; if (!K.Fahrten.Frei(ich, f is null ? l.Ab : bis, heim, f)) return (Reisegrund.SchonWasVor, 0); if (l.Leite && f is not null) foreach (int w in f.Leute) if (w != ich && K.Bestand.Lebt(w) && !f.Geblieben.Contains(w) && !K.Fahrten.Frei(w, bis, heim, f)) return (Reisegrund.TeamKannNicht, w); return (Reisegrund.Geht, 0); }
        bool Teuer(int summe) => summe > konto && summe > 0 && zahlt == Reisezahler.Selbst;
        Reisezeile Zeile(Weg1 w, bool hin)
        {
            int tage = Ganze(w.A.Tage) + mehr; var da = (hin ? l.Ab : fort).AddDays(hin ? tage : Math.Max(f is null ? 0 : 1, tage)); var (grund, wer) = (Reisegrund.Geht, 0); int spaeter = 0;
            // Zurück fährt er genauso, solange er nichts anderes gewählt hat
            int zurueck = EigenesAuto(w.Id) || w.Fahrer > 0 || l.Wahl.Zurueck.Length == 0 && l.VonBerg.Length == 0 ? w.Preis : g.Zurueck.Preis; if (g.Bleibt) zurueck = 0; int summe = hin ? w.Preis + zurueck + g.Flug : geplant ? g.Hin.Preis + w.Preis + g.Flug : w.Preis - (s?.Gezahlt ?? 0);
            if (Teuer(summe)) grund = Reisegrund.KeinGeld; else if (hin && tage > teamtage) (grund, spaeter) = (Reisegrund.ZuSpaet, tage - teamtage); else if (hin && l.Leite) (grund, wer) = Zeit(da.AddDays(l.Bergtage + g.TageZurueck)); else if (!hin) (grund, wer) = Zeit(da);
            bool an = w.Id == (hin ? g.Hin : g.Zurueck).Id && (hin || !g.Bleibt); if (an) grund = Reisegrund.Geht; return new(w.Id, w.A.Art, w.Preis, w.A.Tage, Frei(w, ich), hin ? Uebrig(l, w) : 0, da, an, w.Id == (hin ? g.Vorschlag : g.VorschlagZurueck), grund, w.Mit, w.Fahrer, w.A.Hafen, w.A.Zielhafen, spaeter, wer);
        }
        var hinZ = !geplant ? new List<Reisezeile>() : g.Hinwege.Select(w => Zeile(w, true)).ToList(); var zurZ = f is { OhneHeimreise: true, Stand: not Fahrtstand.Geplant } && l.Leite ? new List<Reisezeile>() : g.Rueckwege.Select(w => Zeile(w, false)).ToList();
        if (geplant && !gebucht) Fehlend(hinZ, l.VonBerg.Length > 0 ? Strasse(l.VonBerg, l.Ab.Year) : Zuhause(ich), Strasse(l.Ziel, l.Ab.Year), l.Ab.Year, l.AutoDort ? Reisegrund.AutoDort : Eigenes(ich) == Fahrzeug.Keins ? Reisegrund.KeinAuto : l.VonBerg.Length > 0 ? Reisegrund.AutoDaheim : Reisegrund.KeineStrecke, l.AutoDort);
        bool autoDort = zurZ.Count > 0 && zurZ.All(z => EigenesAuto(z.Id)) && !EigenesAutoReicht(l); if (zurZ.Count > 0 && !gebucht) Fehlend(zurZ, Strasse(l.Ziel, l.Ab.Year), Zuhause(ich), fort.Year, autoDort ? Reisegrund.AutoDort : Eigenes(ich) == Fahrzeug.Keins ? Reisegrund.KeinAuto : Reisegrund.AutoDaheim, autoDort);
        var berg = new List<Bergwegzeile>(); if (geplant && Bergwege(l.Ziel, l.Ab) is { } b)
        {
            bool fliegt = g.Weg.Flug > 0, sonst = Plan(l.Leiter, l.Ziel, l.Ab).Weg.Flug > 0; int ohne = g.Summe - (fliegt ? b.Preis : 0), leute = Math.Clamp(l.Leute.Count, 1, Z.Reisen.Bergflug.Plaetze); Reisegrund nur = l.Leite ? Reisegrund.Geht : Reisegrund.NurLeiter;
            berg.Add(new(false, "", false, 0, b.Fuss.Gehtage, b.Fuss.Ruhetage, 0, !fliegt, !sonst, fliegt ? nur : Reisegrund.Geht)); berg.Add(new(true, b.Flug.Start, b.Flug.Hubschrauber, b.Preis, b.Flug.Gehtage, b.Flug.Ruhetage, Z.Reisen.Freigepaeck(Reiseart.Auto, 0, Fahrzeug.GrossesAuto, leute), fliegt, sonst, fliegt ? Reisegrund.Geht : nur != Reisegrund.Geht ? nur : Teuer(ohne + b.Preis) ? Reisegrund.KeinGeld : Reisegrund.Geht));
        }
        int heimtage = Math.Max(f is null ? 0 : 1, g.TageZurueck); return new(Zuhause(ich).Name, l.Ziel, Geordnet(hinZ), Geordnet(zurZ), berg, ankunft, f is { Stand: Fahrtstand.Rueckreise } ? f.Rueckkehr : fort.AddDays(heimtage), zahlt == Reisezahler.Selbst ? g.Summe + Uebrig(l, g.Hin) : 0) { Zahlt = zahlt, Gebucht = gebucht, Bleibt = g.Bleibt, Fort = fort, BleibenImMonat = geplant && l.Leite && !IstHausberg(ich, l.Ziel) ? K.Planung.LebenDort(l.Ziel) : 0 };
    }
    /// <summary>Gibt es überhaupt nur das eigene Auto, steht kein Grund dabei.</summary>
    private bool EigenesAutoReicht(Reiselage l) => Angebote(Strasse(l.Ziel, l.Ab.Year), Zuhause(l.Ich), l.Ab).Count == 0;
    private static IReadOnlyList<Reisezeile> Geordnet(List<Reisezeile> l) => l.OrderBy(z => z.Art).ThenBy(z => z.Id == Karriere.Reisewahl.Mitnehmen ? 1 : z.Fahrer > 0 ? 2 : 0).ThenBy(z => z.Fahrer).ToArray();

    /// <summary>Was es auf dieser Strecke nicht gibt, steht grau mit dem Grund dabei, aber nur, was man vermissen würde.</summary>
    private void Fehlend(List<Reisezeile> l, Reisepunkt a, Reisepunkt b, int jahr, Reisegrund auto, bool nurAuto)
    {
        void Grau(Reiseart art, Reisegrund g) { if (l.All(z => z.Art != art)) l.Add(new(Kennwort(art), art, 0, 0, 0, 0, default, false, false, g)); }
        if (nurAuto) { foreach (var x in Angebote(a, b, K.Heute)) Grau(x.Art, Reisegrund.AutoDort); return; }
        bool meer = Z.Reisen.Faehren(a, b) is null; Grau(Reiseart.Trampen, Reisegrund.Meer); if (l.All(z => z.Art is not (Reiseart.Bahn or Reiseart.Bus or Reiseart.Ueberlandbus))) Grau(Reiseart.Bahn, meer ? Reisegrund.Meer : Reisegrund.KeineStrecke); if (Eigenes(K.Spieler) != Fahrzeug.Motorrad && l.All(z => !EigenesAuto(z.Id))) { if (l.All(z => z.Art != Reiseart.Auto)) Grau(Reiseart.Auto, auto == Reisegrund.KeinAuto || !meer ? auto : Reisegrund.Meer); }
        else if (Eigenes(K.Spieler) == Fahrzeug.Motorrad) Grau(Reiseart.Motorrad, meer ? Reisegrund.Meer : auto); if (meer && jahr > 1975) Grau(Reiseart.Schiff, Reisegrund.NichtMehr);
    }

    // ---- Gepäck (P132, P139) -----------------------------------------------------------------------------------------------------------------

    /// <summary>Was jemand tragen kann, steht fest, auch ohne dass eine Karte geladen ist.</summary>
    private Bewegung.Bewegungsregeln Tragen { get { var d = K.Regeln.Daten; return d.Einmal(() => new Bewegung.Bewegungsregeln(d["bewegung"], d["entscheiden_am_berg"])); } }
    private double Frei(Weg1 w, int ich) => Z.Reisen.Freigepaeck(w.A.Art, Tragen.KannTragen(K.Leute.Koennen(ich, Faehigkeit.Kraft), 0, Bewegung.Bewegungsregeln.Lastgelaende.Weg), w.A.Art == Reiseart.Auto ? Eigenes(w.Fahrer > 0 ? w.Fahrer : ich) : Fahrzeug.Keins, w.Mit.Length + 1);
    /// <summary>ANNAHME: Auf eine Expedition nimmt jeder so viel mit, dass es im Flugzeug 20 kg zu viel sind, wie im Konzept (geld_probe). Was nicht frei ist, kostet Fracht, mit dem Flugzeug Luftfracht, sonst Schiffsfracht.</summary>
    private int Uebrig(Reiselage l, Weg1 w) => l.Art != Fahrtart.Expedition ? 0 : Uebrig(l.Ich, l.Ziel, l.Ab, w);
    private int Uebrig(int wer, string ziel, DateOnly tag, Weg1 w)
    {
        double kg = Z.Reisen.Freigepaeck(Reiseart.Flugzeug, 0) + K.Regeln.Daten["geld"].GetProperty("fahrt").GetProperty("uebergepaeck_kg").GetDouble() / 4; return (int)Math.Round(Math.Max(0, kg - Frei(w, wer)) * Fracht(wer, ziel, tag, w.A.Art != Reiseart.Flugzeug).JeKg);
    }
    /// <summary>Was frei ist, hängt vom Fahrzeug ab, bei jedem Leiter. Das ganze Team fährt dabei wie er (WM-FUNDE 3, K B19).</summary>
    public int GepaeckMehr(int leiter, string ziel, DateOnly tag, double sonst, int leute = 1)
    {
        if (!K.Bestand.Lebt(leiter)) return 0; int je; if (leiter == K.Spieler && LageFuer(leiter, ziel, tag) is { Art: Fahrtart.Expedition } l) je = Uebrig(l, Rechne(l).Hin);
        else { var a = Plan(leiter, ziel, tag).Womit; int mit = a.Art == Reiseart.Auto ? Math.Clamp(leute, 1, Z.Reisen.Fahrzeuge[Eigenes(leiter)].Plaetze) - 1 : 0; je = Uebrig(leiter, ziel, tag, new Weg1("", a, a.Preis, new int[mit])); }
        return (je - (int)Math.Round(sonst)) * leute;
    }
    /// <summary>Jeder Leiter lässt das Gepäck fliegen, wenn es die Träger billiger macht. Der Spieler kann es anders wollen (P158, WM-FUNDE 3, K B21).</summary>
    public Materialflug? Materialflug(int leiter, string ziel, DateOnly tag, double kg, int traeger)
    {
        if (Bergwege(ziel, tag) is not { } b || b.Fuss.Gehtage <= 0 || kg <= 0) return null; int fluege = (int)Math.Ceiling(kg / Z.Reisen.Bergflug.MaterialKg(0) - 1e-9), preis = fluege * b.Flug.Flug; double rest = b.Flug.Gehtage / b.Fuss.Gehtage; int spart = (int)Math.Round(traeger * (1 - rest)); bool vor = preis < spart;
        return new(fluege, preis, spart, rest, (leiter == K.Spieler && K.SpielerLebt ? LageFuer(leiter, ziel, tag)?.Wahl.Material : null) ?? vor, vor);
    }

    // ---- Wählen ------------------------------------------------------------------------------------------------------------------------------

    public bool WaehltGerade => _waehlt;
    private sealed class Ende(Action tun) : IDisposable { public void Dispose() => tun(); }
    public bool? NachschubImEntwurf(string ziel) => _entwurf is { } e && e.Ziel == ziel ? e.Nachschub : null;
    public int Kleinflugzeug(int jahr) => Z.Reisen.Bergflug.Preis(false, jahr);
    public IDisposable? Entwirf(Reiseentwurf entwurf) { var alt = _entwurf; _entwurf = entwurf; return new Ende(() => _entwurf = alt); }

    public void WaehleReise(Fahrt f, Reisewahl wahl)
    {
        if (Gebucht(f, K.Spieler) || Reisewege(f) is not { } q) return; int kasse = K.Geld.AusDerKasse(f.Nr); var s = Stand(f); var alt = Rechne(Aus(f)); bool geht(IReadOnlyList<Reisezeile> l, string id) => id.Length == 0 || l.Any(z => z.Id == id && z.Grund == Reisegrund.Geht);
        if (f.Stand == Fahrtstand.Geplant)
        {
            if (!geht(q.Hin, wahl.Hin) || wahl.Zurueck != s.Zurueck && !geht(q.Zurueck, wahl.Zurueck)) return; if (f.Leiter != K.Spieler) wahl = wahl with { Bergflug = null, Material = null }; (s.Hin, s.Zurueck, s.Flug, s.Material) = (wahl.Hin, wahl.Zurueck, wahl.Bergflug, wahl.Material); if (f.Leiter == K.Spieler) f.OhneHeimreise = wahl.Bleibt && !IstHausberg(K.Spieler, f.Ziel); var neu = Rechne(Aus(f)); if (f.Leiter != K.Spieler) return;
            // Wer fliegt, statt zu gehen, ist kürzer unterwegs, und umgekehrt
            int tage = f.BergBis.DayNumber - f.BergAb.DayNumber + 1 + Wegtage(neu.Weg) - Wegtage(alt.Weg); _waehlt = true; if (neu.Weg.Flug > 0 != alt.Weg.Flug > 0) { K.Fahrten.Verschiebe(f, f.Abreise, Math.Max(1, tage)); Melde(new ReisetageAnders(f)); } else K.Fahrten.NachUmzug(K.Spieler); BuchtUm(f, kasse); Melde(new Gewaehlt_()); return;
        }
        if (!geht(q.Zurueck, wahl.Zurueck)) return; s.Zurueck = wahl.Zurueck; var g = Rechne(Aus(f)); int mehr = g.Zurueck.Preis - s.Gezahlt; if (!s.Frei && mehr > 0) K.Geld.Muss(K.Spieler, mehr, Zahlgrund.Reise); else if (!s.Frei && mehr < 0) K.Geld.Bekomme(K.Spieler, -mehr, Einnahme.Zurueck); s.Gezahlt = g.Zurueck.Preis;
        if (f.Leiter != K.Spieler) return; BuchtUm(f, kasse); var vorher = f.Rueckkehr; f.TageZurueck = g.TageZurueck; f.Rueckkehr = f.Stand == Fahrtstand.Rueckreise ? K.Heute.AddDays(Math.Max(1, f.TageZurueck)) : f.BergBis.AddDays(1 + f.TageZurueck);
        if (f.Stand == Fahrtstand.Rueckreise) { K.Vormerkliste.Streiche(f.Vormerkung); f.Vormerkung = K.Vormerkliste.Merke(f.Rueckkehr, Fahrten.WeiterArt, 0, f.Nr); }
        if (f.Rueckkehr > vorher) K.Geld.NimmFrei(K.Spieler, vorher, f.Rueckkehr.AddDays(-1));        // so lange fehlt er noch unbezahlt
    }
    /// <summary>Hat die Kasse schon bezahlt, was der Leiter jetzt anders bucht, wird umgebucht.</summary>
    private void BuchtUm(Fahrt f, int vorher) { if (vorher > 0 && K.Geld.AusDerKasse(f.Nr) - vorher is var mehr && mehr != 0) K.Geld.KasseBuchtUm(f.Nr, mehr); }
    /// <summary>Erst wenn alle Meldungen dazu zugestellt sind, gilt eine Änderung der Reisetage wieder als etwas Neues.</summary>
    private sealed record Gewaehlt_ : Meldung;

    // ---- Wenn es doch nicht geht -------------------------------------------------------------------------------------------------------------

    private void SiehNach(Fahrt f) { var tag = f.Abreise.AddDays(-Nachsehen); if (tag > K.Heute) Merke(tag, "zeit/reise", 0, f.Nr); WarntVorher(f); }
    /// <summary>Verletzt oder krank darf man los, aber am Tag davor sagt es einem die Figur noch einmal (entschieden am 02.01.2027).</summary>
    private void WarntVorher(Fahrt f) { var tag = f.Abreise.AddDays(-1); if (tag > K.Heute && !K.Vormerkliste.Fuer(K.Spieler).Any(v => v.Art == "zeit/verletzt_los" && v.Zahl == f.Nr && v.Tag == tag)) Merke(tag, "zeit/verletzt_los", K.Spieler, f.Nr); }
    private void VerletztLos(Fahrt f) { if (!K.SpielerLebt || !f.Leute.Contains(K.Spieler)) return; if (f.Abreise.AddDays(-1) != K.Heute) { WarntVorher(f); return; } if (K.Leute.KrankBis(K.Spieler) is { } bis && bis >= f.Abreise) K.Halte(Anhaltegrund.Termin, 0, TextRef.Von(K.Leute.KannKlettern(K.Spieler) ? "karriere_anreise.verletzt_los" : "karriere_anreise.verletzt_bleibt", ("berg", K.Regeln.Berge[f.Ziel].Name), ("bis", bis.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)))); }
    private void ReichtEsNoch(Fahrt f)
    {
        if (!K.SpielerLebt || !f.Leute.Contains(K.Spieler)) return; if (f.Abreise.AddDays(-Nachsehen) > K.Heute) { SiehNach(f); return; } var wahl = Reisewahl(f) with { Bleibt = false }; if (wahl == new Reisewahl()) return; var g = Rechne(Aus(f));
        bool weg = wahl.Hin.Length > 0 && g.Hin.Id != wahl.Hin || wahl.Zurueck.Length > 0 && g.Zurueck.Id != wahl.Zurueck; if (weg || g.Summe > K.Geld.Konto(K.Spieler) && !K.Geld.ReiseFrei(f.Nr, K.Spieler)) NimmVorschlag(f, weg ? "karriere_anreise.geht_nicht_mehr" : "karriere_anreise.zu_teuer_jetzt");
    }
    private void OhneSeinAuto(Fahrt f, int wer) { if (!_reisen.TryGetValue(f.Nr, out var s) || Fahrer(s.Hin) != wer && Fahrer(s.Zurueck) != wer && s.Hin != Karriere.Reisewahl.Mitnehmen || !K.SpielerLebt || f.Stand != Fahrtstand.Geplant) return; if (s.Hin == Karriere.Reisewahl.Mitnehmen) { if (Hinwege(Aus(f)).All(w => w.Id != s.Hin)) s.Hin = "auto"; return; } NimmVorschlag(f, "karriere_anreise.ohne_auto", wer); }
    private void NimmVorschlag(Fahrt f, string satz, int wer = 0)
    {
        var s = Stand(f); (s.Hin, s.Zurueck, s.Flug, s.Material) = ("", "", null, null); if (f.Leiter == K.Spieler) { _waehlt = true; K.Fahrten.NachUmzug(K.Spieler); Melde(new Gewaehlt_()); } K.Halte(Anhaltegrund.Termin, 0, TextRef.Von(satz, ("berg", K.Regeln.Berge[f.Ziel].Name), ("name", wer == 0 ? "" : K.Bestand[wer].Name), ("womit", Ruhm.Ruhmtexte.Schluessel("karriere_anreise.art_" + Kennwort(Rechne(Aus(f)).Hin.A.Art)))));
    }

    // ---- Die Heimfahrt -----------------------------------------------------------------------------------------------------------------------

    /// <summary>Wer nicht leitet, fährt nach der Tour allein heim, wenn er dafür länger oder kürzer braucht als das Team. Erst sagt er aber, ob er bleibt oder weiterzieht.</summary>
    private void FaehrtSelbstHeim(Fahrt f)
    {
        int ich = K.Spieler; if (!K.SpielerLebt || f.Stand != Fahrtstand.Rueckreise || f.Geblieben.Contains(ich) || !f.Leute.Contains(ich) || !_reisen.TryGetValue(f.Nr, out var s) || s.Zurueck.Length == 0 || Gebucht(f, ich)) return; var g = Rechne(Aus(f)); int tage = Math.Max(1, g.TageZurueck), schon = K.Heute.DayNumber - f.BergBis.DayNumber; if (tage == Math.Max(1, f.TageZurueck)) return;
        if (K.Fragen.Offen.Any(q => q.Art is "planung/weiter" or "planung/weiter_mit" && q.Zahl == f.Nr)) { Merke(K.Heute.AddDays(1), "zeit/eigener_heimweg", 0, f.Nr); return; } if (K.Fahrten.Naechste(ich) is { } n && n.Abreise <= f.Rueckkehr) return;      // er zieht gleich weiter
        _heimFest = (Math.Max(1, tage - schon), s.Gezahlt); K.Fahrten.BleibtDort(f, ich); Melde(new JetztHeim(ich));
    }
    public void WillHeim(Fahrt f) => FaehrtSelbstHeim(f);
    private sealed record JetztHeim(int Wer) : Meldung;

    private IReadOnlyList<Reiseangebot> Heimangebote(string ziel) => Angebote(Strasse(ziel, K.Heute.Year), Wohnort(K.Spieler), K.Heute);
    public bool GibtEsAllesZuKaufen(string ziel, int jahr) { var p = Strasse(ziel, jahr); return !Z.Reisen.Arm(p.Land) && Z.Reisen.Landmasse(p) is not ("Antarktis" or "Arktis" or "Grönland"); }
    public IReadOnlyList<Reisezeile> Heimwege()
    {
        int ich = K.Spieler; if (!K.SpielerLebt || WohntBei(ich) is not { Length: > 0 } ziel || _heimFest is not null || K.Vormerkliste.Fuer(ich).Any(v => v.Art == "zeit/heim")) return Array.Empty<Reisezeile>(); int konto = K.Geld.Konto(ich); var l = Heimangebote(ziel); string an = Kennwort(HeimWomit(ich, l, _heimwahl).Art), vor = Kennwort(HeimWomit(ich, l, "").Art);
        return l.Select(a => { var w = new Weg1(Kennwort(a.Art), a, a.Preis, Array.Empty<int>()); return new Reisezeile(w.Id, a.Art, a.Preis, a.Tage, Frei(w, ich), 0, K.Heute.AddDays(Math.Max(1, Ganze(a.Tage))), w.Id == an, w.Id == vor, a.Preis > konto && w.Id != an ? Reisegrund.KeinGeld : Reisegrund.Geht, Hafen: a.Hafen, Zielhafen: a.Zielhafen); }).OrderBy(z => z.Art).ToArray();
    }
    public void WaehleHeimweg(string id) { if (Heimwege().Any(z => z.Id == id && z.Grund == Reisegrund.Geht)) _heimwahl = id; }
    /// <summary>Wer kein Geld mehr hat, trampt heim. Geht das nicht, kostet es ihn trotzdem etwas.</summary>
    private Reiseangebot HeimWomit(int wer, IReadOnlyList<Reiseangebot> l, string wahl) { int konto = K.Geld.Konto(wer); return l.FirstOrDefault(a => wer == K.Spieler && Kennwort(a.Art) == wahl && a.Preis <= konto) ?? Guenstig(l, Tageswert(wer), konto) ?? l.FirstOrDefault(a => a.Art == Reiseart.Trampen) ?? l.MinBy(a => a.Preis)!; }

    public int Reisekosten(Fahrt f, int wer) => K.Bestand.Lebt(wer) && Gebucht(f, wer) ? NachBuchung(f, Aus(f, wer)).Summe : Reise(wer, f.Ziel, f.Abreise).Kosten;
    public int HeimfahrtGezahlt(Fahrt f, int wer) => f.OhneHeimreise && wer == f.Leiter || K.Geld.WerZahltReise(f.Nr, wer) != Reisezahler.Selbst ? 0 : wer == K.Spieler && _reisen.TryGetValue(f.Nr, out var s) ? s.Gezahlt : Heimweg(wer).Kosten;

    public int? ZiehtWeiter(int neu, int alt)
    {
        if (K.Fahrten.Finde(neu) is not { } n || K.Fahrten.Finde(alt) is not { } a || !_reisen.TryGetValue(alt, out var s)) return null; var x = Stand(n); (x.VonBerg, x.AutoDort, x.Hin, x.Zurueck) = (a.Ziel, EigenesAuto(s.Hin) || s.AutoDort, "", ""); return s.Frei || a.OhneHeimreise ? 0 : s.Gezahlt;
    }

    // ---- Spielstand --------------------------------------------------------------------------------------------------------------------------

    private void SchreibeWahl(JsonObject teil)
    {
        SchreibeUnterwegs(teil);
        if (_reisen.Count > 0) teil["reisewahl"] = new JsonArray(_reisen.Select(x => (JsonNode?)new JsonArray(x.Key, x.Value.Hin, x.Value.Zurueck, x.Value.Flug is { } b ? b ? 1 : 0 : -1, x.Value.VonBerg, (x.Value.AutoDort ? 1 : 0) + (x.Value.Geflogen ? 2 : 0) + (x.Value.Frei ? 4 : 0) + (x.Value.Material is { } y ? y ? 16 : 8 : 0), x.Value.Gezahlt)).ToArray());
        if (_heimwahl.Length > 0) teil["heimwahl"] = _heimwahl; if (_heimFest is { } h) teil["heimfest"] = new JsonArray(h.Tage, h.Kosten);
    }
    private void LiesWahl(JsonObject teil)
    {
        LiesUnterwegs(teil);
        _reisen.Clear(); foreach (var n in teil["reisewahl"]?.AsArray() ?? new JsonArray()) { int I(int i) => n![i]!.GetValue<int>(); _reisen[I(0)] = new Reisestand { Hin = n![1]!.GetValue<string>(), Zurueck = n[2]!.GetValue<string>(), Flug = I(3) < 0 ? null : I(3) == 1, VonBerg = n[4]!.GetValue<string>(), AutoDort = (I(5) & 1) != 0, Geflogen = (I(5) & 2) != 0, Frei = (I(5) & 4) != 0, Material = (I(5) & 16) != 0 ? true : (I(5) & 8) != 0 ? false : null, Gezahlt = I(6) }; }
        _heimwahl = teil["heimwahl"]?.GetValue<string>() ?? ""; _heimFest = teil["heimfest"] is JsonArray h ? (h[0]!.GetValue<int>(), h[1]!.GetValue<int>()) : null;
    }
}
