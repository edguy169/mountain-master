using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Leiten;

/// <summary>Wie es um die Expedition steht.</summary>
public enum Expeditionsstand : byte { Laeuft, Fertig, ZeitVorbei, NachUnglueckSchluss, KeinerMehrFuerDenGipfel, ZuGefaehrlich, KriseOhneAusweg, AlleTot, ZeitReichtNicht, KleineresZiel, Abgebrochen, GenehmigungVorbei }

/// <summary>Warum ein Gipfelversuch nicht ganz hinaufführte.</summary>
public enum Umkehrgrund : byte { Keiner, Wetter, Verhaeltnisse, Kraft, Krank, Unfall, Vorraete, ZuSpaet, Gerufen }

/// <summary>Die Leute auf dem Weg zum Gipfel.</summary>
public sealed class Gipfelangriff
{
    public Umkehrgrund Grund { get; internal set; }
    public required int[] Leute { get; set; }
    /// <summary>Gute Tage, an denen Ausgeruhte nicht bis ins nächste Lager gekommen wären.</summary>
    public int Festgesessen { get; internal set; }
    public required int[] Helfer { get; init; }
    /// <summary>Lager, in denen sie unterwegs schlafen, das letzte ist das letzte Lager.</summary>
    public required int[] Weg { get; init; }
    public int Gewartet { get; internal set; }
    /// <summary>Tage, die sie in einem Lager bis 6.500 m auf das Wetterfenster gewartet haben, und ob sie von dort schon losgegangen sind.</summary>
    public int UntenGewartet { get; internal set; } public bool Aufgebrochen { get; internal set; }
    /// <summary>Heute bleiben sie dort und warten.</summary>
    public bool WartetHeute { get; internal set; }
    /// <summary>Der Weg ins nächste Lager ist ihnen heute zu gefährlich, und so viele Tage warten sie deshalb schon hintereinander.</summary>
    public bool Gefaehrlich { get; internal set; } public int GefahrGewartet { get; internal set; }
    /// <summary>Nächte, die sie im letzten Lager schon auf Wetter oder Kraft gewartet haben.</summary>
    public int ObenGewartet { get; internal set; }
    /// <summary>Die Zeiten für morgen, wenn der Spieler leitet (F21, F22): wann losgegangen wird, bis wann umzukehren ist, und was er daran verschoben hat.</summary>
    public double? Los { get; internal set; } public double Umkehr { get; internal set; } public double? Irrt { get; internal set; } public int Versatz { get; internal set; } public int Gefragt { get; internal set; } = -1;
    /// <summary>Um so viele Stunden hat der Leiter die Umkehrzeit verschoben, höchstens eine (F22).</summary>
    public int Umkehrversatz { get; internal set; }
    /// <summary>Geht der Spieler selbst hinauf: wie weit er sich beim Rückweg irrt, ob er denkt, dass es reicht, und ob er trotzdem weitergeht (K359).</summary>
    public double? EigenIrrt { get; internal set; } public bool? Reicht { get; internal set; } public bool Trotzdem { get; internal set; }
    /// <summary>Sie waren oben oder drehen um und gehen hinunter.</summary>
    public bool Zurueck { get; internal set; }
    public bool Geschafft { get; internal set; }
}

/// <summary>Ein anderer Plan samt Linie: der Berg dazu, was es kostet und auf welchem Feld welches Lager steht.</summary>
public sealed record Routenplan(Expeditionsplan Plan, IExpeditionsberg Berg, Func<Geplant, int> Feld, double MehrTage, double Gefahr, bool Neuland = false, bool Rekord = false);

/// <summary>
/// Eine Expedition Tag für Tag (P67, P78, P98, P119, P175 bis P181, Vorlage expedition_probe.py). Alle Entscheidungen kommen aus <see cref="Leiterregeln"/> und <see cref="Krisenregeln"/>, die Einteilung aus <see cref="Expeditionsplaner"/>.
/// Gerechnet wird in Etappen von Lager zu Lager mit einem Wurf je Etappe (P117), die Körper laufen mit ihren normalen Regeln mit. Wer mit dem Spieler unterwegs ist, wird Feld für Feld gerechnet, dafür gibt es <see cref="Genau"/>.
/// Jeder Morgen beginnt gleich: <see cref="Vorschlag"/> zeigt, wer was tun soll, und würfelt nichts. Der Leiter nimmt ihn oder stellt um, dann rechnet <see cref="Tag"/> den Tag.
/// </summary>
public sealed partial class Expedition
{
    public Expeditionsplaner P { get; }
    public Leiterregeln L => P.Regeln; public Krisenregeln Krise => P.Regeln.Krise; public Entscheidung E => P.Regeln.E;
    public Koerperregeln K { get; } public Gemuetsregeln G { get; } public Basislagerregeln Basislager { get; } public IExpeditionsberg Berg { get; private set; }
    private readonly Zufall _w;

    public Expeditionsplan Plan { get; private set; }
    public List<Expeditionsteilnehmer> Leute { get; } = new();
    /// <summary>Das Basislager mit allem, was gekauft wurde, danach die Lager von unten nach oben.</summary>
    public List<Expeditionslager> Lager { get; } = new();
    /// <summary>Lager, die nicht auf der jetzigen Linie liegen. Sie stehen noch, mit allem, was darin ist.</summary>
    public List<Expeditionslager> Abseits { get; } = new();
    public DateOnly Beginn { get; } public DateOnly Heute { get; private set; }
    /// <summary>Wie viele Tage sie höchstens am Berg sein dürfen.</summary>
    public int Frist { get; }
    public int Leiter { get; private set; }
    public int Jahr => Heute.Year;
    public Expeditionsstand Stand { get; private set; }
    public Gipfelangriff? Angriff { get; private set; }
    public int Versuche { get; private set; }
    public List<Bergereignis> Ereignisse { get; } = new(); public List<Koerpermeldung> Meldungen { get; } = new(); public List<Beziehungsfolge> Folgen { get; } = new();
    /// <summary>Teilt der Spieler selbst ein? Dann gilt nur, was er sagt, und wer keinen Auftrag hat, ist frei.</summary>
    public bool SelbstEinteilen { get; set; }
    /// <summary>Die Reserve des Spielers, sonst die des Leiters.</summary>
    public double Reserve { get; private set; }
    /// <summary>Vor dem ersten Tag legt, wer leitet, die Reserve selbst fest (P68). Das Essen im Basislager wächst oder schrumpft mit.</summary>
    public void SetzeReserve(Kern.Reserve r) { if (Heute != Beginn) return; double neu = P.Lager.ReserveAnteil(r); Lager[0].Rationen *= (1 + neu) / (1 + Reserve); Reserve = neu; }
    /// <summary>Die Höhen, zu denen die Runden zum Anpassen gehen (P173).</summary>
    public IEnumerable<double> Anpassungshoehen => P.Hoehe.Ziele(Plan.Basis, Plan.Hoehen).Select(i => HoeheVon(i + 1)).Where(h => h > Koerperregeln.BeginnM);
    /// <summary>Was das Gelände vom letzten Lager bis zum Gipfel zulässt, danach richtet sich, wie viele zusammen gehen.</summary>
    public Gipfelgelaende Gelaende { get; init; } = Gipfelgelaende.SteilOderUnbekannt;
    /// <summary>Gehtage vom Basislager bis zum letzten Ort mit Straße oder Flugplatz.</summary>
    public double Gehtage { get; init; } = 10;
    private int _pauseBis, _arbeitstage, _ungefaehrlich, _unglueck, _letztesUnglueck = -99, _naechsterAngriff, _saat; private bool _ruhteVorDemSteilen, _sofortGewechselt; private readonly List<(int Wer, Todesgrund Grund)> _tote = new(); private readonly List<int> _zerstoert = new();

    /// <summary>Eine Gruppe wird Feld für Feld gerechnet statt in einem Wurf. Gibt null, wenn dafür kein Weg da ist.</summary>
    public Func<Expedition, IReadOnlyList<Expeditionsteilnehmer>, Tagesauftrag, IReadOnlyList<int>?>? Genau { get; set; }

    public Expedition(Expeditionsplaner planer, Koerperregeln koerper, Gemuetsregeln gemuet, Basislagerregeln basis, IExpeditionsberg berg, Expeditionsplan plan, IEnumerable<Expeditionsteilnehmer> leute, int leiter, DateOnly beginn, int tage, int basisfeld, Func<Geplant, int> feld, Zufall wurf)
    {
        P = planer; K = koerper; G = gemuet; Basislager = basis; Berg = berg; Leiter = leiter; Beginn = Heute = beginn; Frist = tage; _w = wurf; Leute.AddRange(leute); Reserve = planer.Lager.ReserveAnteil(plan.Reserve);
        plan = MitZelten(plan); var ohneWeg = plan; Plan = plan = MitWegflaschen(plan);
        foreach (var l in Leute) if (plan.Von(l.Nummer) is { } e) (l.Rolle, l.Trupp) = (e.Rolle, e.Gruppe);
        _saat = (int)(_w.Random() * (1 << 30));
        // Unten liegt, was hinauf soll, und dazu Essen für alle bis zum Ende
        Lager.Add(new Expeditionslager { Feld = basisfeld, Hoehe = plan.Basis, Steht = true, Weg = 1, MaterialKg = plan.Bedarf.Sum(b => b.MaterialKg) * 1.5, Flaschen = 0, Rationen = Leute.Count * tage * (1 + Reserve), Medizin = (int)Math.Ceiling(Leute.Count * basis.MedizinJeKopf) }); Funk = Leute.Count >= basis.FunkAbLeuten;
        for (int i = 0; i < plan.Lager.Count; i++) Lager.Add(new Expeditionslager { Feld = feld(plan.Lager[i]), Hoehe = plan.Hoehen[i] });
        _wegflaschen = plan.Bedarf.Sum(b => b.Flaschen) - ohneWeg.Bedarf.Sum(b => b.Flaschen); Berg.SeileNurBis(SeilBis);
    }
    private readonly double? _wegflaschen;
    /// <summary>ANNAHME: Wo der Weg hoch oben vorbereitet wird, liegen dafür zusätzliche Flaschen, je Mann und Tag eine zum Arbeiten und eine halbe für die Nacht.</summary>
    private Expeditionsplan MitWegflaschen(Expeditionsplan plan)
    {
        if (!plan.Flaschen) return plan; var be = plan.Bedarf.ToArray(); double eine = be.Length == 0 || be[^1].Flaschen <= 0 ? plan.FlascheKg : (be[^1].Kg - be[^1].MaterialKg - be[^1].Rationen * P.Lager.Regeln.RationKg) / be[^1].Flaschen;
        for (int i = 1; i < (plan.MeistOhne ? FestIn(plan) : be.Length); i++) if (plan.Hoehen[i] > Basislager.FlascheAb) { double fl = Math.Ceiling(P.Aufbau.Wegtage(Berg.Etappe(i, Heute, false)) * P.Aufbau.Vorne * 1.5 * AnteilMit(plan)); be[i - 1] = be[i - 1] with { Flaschen = be[i - 1].Flaschen + fl, Kg = be[i - 1].Kg + fl * eine }; }
        return plan with { Bedarf = be };
    }

    // ---- Umstellen (P171, P178, P225) ------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Sucht eine andere Route, für die die Tage noch reichen (P171). Gefragt wird, wenn ein Lager weg ist oder die Linie dem Leiter zu gefährlich bleibt. Ohne Karte gibt es keine.
    /// </summary>
    public Func<Expedition, Routenplan?>? AndereRoute { get; set; }

    /// <summary>
    /// Ab heute gilt ein anderer Plan, etwa eine andere Linie oder andere Lager. Was auf der neuen Linie schon steht, bleibt stehen. Wer in einem Lager sitzt, das nicht mehr gebraucht wird, geht ins nächste darunter, das bleibt, oder ganz hinunter.
    /// </summary>
    public void Nachfuellen() { if (Heute == Beginn) Lager[0].MaterialKg = Math.Max(Lager[0].MaterialKg, Plan.Bedarf.Sum(b => b.MaterialKg) * 1.5); }
    public void Umstellen(Routenplan neu)
    {
        // Gerechnet wird der neue Plan mit dem neuen Berg, hinunter geht es aber noch über die alten Lager
        var bisher = Berg; Berg = neu.Berg; var plan = MitNotflaschen(MitWegflaschen(MitZelten(neu.Plan))); var alt = Lager.ToArray(); var alle = alt.Skip(1).Concat(Abseits).ToList(); var jetzt = new List<Expeditionslager> { alt[0] };
        // Was nicht auf der neuen Linie liegt, bleibt mit allem stehen und ist wieder da, wenn sie zurückwechseln (FIX-13, Fund 8)
        for (int i = 0; i < plan.Lager.Count; i++) { int f = neu.Feld(plan.Lager[i]); jetzt.Add(alle.FirstOrDefault(l => l.Feld == f) ?? new Expeditionslager { Feld = f, Hoehe = plan.Hoehen[i] }); }
        // Wo unterwegs ein neuer Abschnitt dazwischenliegt, ist der Weg zu den Lagern darüber noch nicht vorbereitet. Die Zelte dort stehen noch
        bool fehlt = false; var ohneWeg = new HashSet<Expeditionslager>(); foreach (var l in jetzt.Skip(1)) { bool steht = l.Steht || l.WegVorher > 0; if (fehlt && steht) ohneWeg.Add(l); fehlt |= !steht; }
        // Wer in einem Lager sitzt, das nicht mehr gebraucht wird, steigt heute noch ab bis zum nächsten, das bleibt. ANNAHME: Der Abstieg gehört zum Tag des Wechsels, morgen ruht er
        Berg = bisher; _schon = null; for (int wieder = 0; wieder < 3; wieder++) foreach (var g in Da.Where(x => x.Wo > 0 && x.Erkundet is null && Bleibt(x.Wo) < x.Wo).GroupBy(x => x.Wo).OrderByDescending(g => g.Key).Select(g => g.ToList()).ToArray()) { int ziel = Bleibt(g[0].Wo); Hinunter(g, ziel); foreach (var x in g) x.Pause = Math.Max(x.Pause, 1); }
        int Bleibt(int wo) { for (; wo > 0; wo--) if (jetzt.Any(l => ReferenceEquals(l, alt[wo])) && (alt[wo].Steht || alt[wo].WegVorher > 0) && !ohneWeg.Contains(alt[wo])) return wo; return 0; }
        foreach (var x in Leute) { int wo = Math.Max(0, jetzt.FindIndex(l => ReferenceEquals(l, alt[Bleibt(Math.Min(x.Wo, alt.Length - 1))]))); x.Wo = wo; x.GemeldetWo = Math.Min(x.GemeldetWo, jetzt.Count - 1); if (x.Gesehen is { } gs) x.Gesehen = (Math.Min(gs.Wo, jetzt.Count - 1), gs.Tag); if (x.Vermisst is { } v && v.Von > wo) x.Vermisst = v with { Von = wo }; x.RundeZiel = -1; x.RundeNaechte = 0; }
        Berg = neu.Berg; Lager.Clear(); Lager.AddRange(jetzt); Abseits.Clear(); Abseits.AddRange(alle.Where(l => l.Belegt && !jetzt.Contains(l)));
        foreach (var l in jetzt.Skip(1)) if (ohneWeg.Contains(l)) { if (l.Steht) (l.Steht, l.WegVorher, l.Weg) = (false, Math.Max(l.Weg, 1e-6), 0); } else if (l.WegVorher > 0) (l.Steht, l.Weg, l.WegVorher) = (true, l.WegVorher, 0);
        (Neuland, Rekord) = (neu.Neuland, neu.Rekord); Plan = plan; Berg.SeileNurBis(SeilBis); _gipfelweg = 0; Berg.SeileZumGipfel(false); Angriff = null; LagerFrage = null; _zerstoert.Clear(); _ungefaehrlich = 0; foreach (var l in Leute) if (plan.Von(l.Nummer) is { } e) (l.Rolle, l.Trupp) = (e.Rolle, e.Gruppe); Melde("berg.plan_geaendert", 9, 0, new[] { Leiter }).Mit(("grund", "andere_route"));
    }
    private Expedition(Expeditionsplaner planer, Koerperregeln koerper, Gemuetsregeln gemuet, Basislagerregeln basis, IExpeditionsberg berg, Expeditionsplan plan, DateOnly beginn, int frist, double reserve, Zufall wurf) { P = planer; K = koerper; G = gemuet; Basislager = basis; Berg = berg; Plan = plan; Beginn = beginn; Frist = frist; Reserve = reserve; _w = wurf; }

    // ---- Nachsehen -------------------------------------------------------------------------------------------------------------------------------

    public int TagNr => Heute.DayNumber - Beginn.DayNumber;
    /// <summary>Bis zu diesem Tag ist Pause.</summary>
    public int PauseBis => _pauseBis;
    public int TageUebrig => Frist - TagNr;
    public int Letztes => Lager.Count - 1;
    public Expeditionsteilnehmer Von(int nummer) => Leute.First(l => l.Nummer == nummer);
    public Expeditionsteilnehmer Chef => Von(Leiter);
    public Person Jetzt(Expeditionsteilnehmer t) => t.M.Jetzt(Heute.ToDateTime(new TimeOnly(7, 0)));
    public IEnumerable<Expeditionsteilnehmer> Da => Leute.Where(l => l.Da);
    public IReadOnlyCollection<int> Oben => Leute.Where(l => l.WarOben).Select(l => l.Nummer).ToArray();
    public int Schlafplaetze(int lager) => lager == 0 ? int.MaxValue : !Lager[lager].Steht ? 0 : Math.Max(0, EigenePlaetze(lager) + Geliehen(lager));
    private bool Hoch(int lager) => HoeheVon(lager) > P.Aufbau.ObenAb;
    private double HoeheVon(int lager) => lager <= Letztes ? Lager[lager].Hoehe : Math.Max(Lager[^1].Hoehe, _gipfelhoehe);
    /// <summary>Höhe des Gipfels, für Kälte, Energie und Anpassung.</summary>
    public required double Gipfelhoehe { get => _gipfelhoehe; init { _gipfelhoehe = value; if (_wegflaschen is { } weg) { Plan = MitNotflaschen(Plan); Lager[0].Flaschen = FlaschenKaufen(Plan, weg); } } } private readonly double _gipfelhoehe;

    /// <summary>Bis zu diesem Lager steht alles, ab dem nächsten wird noch am Weg gearbeitet. Gibt die Nummer des nächsten, oder eins mehr als das letzte.</summary>
    public int NaechstesLager { get { for (int i = 1; i <= Fest; i++) if (!Lager[i].Steht) return i; return Lager.Count; } }

    /// <summary>Was in dieses Lager noch hinauf muss, in Kilo, Rationen und Flaschen: was dort fehlt und was von dort noch weiter hinauf soll. Was oben zu viel ist, hilft unten nicht.</summary>
    public (double MaterialKg, double Rationen, double Flaschen) Fehlt(int ab)
    {
        double m = 0, r = 0, f = 0; for (int i = Letztes; i >= ab; i--) { var b = Plan.Bedarf[i - 1]; var (m0, r0, f0) = (m, r, f); m = Math.Max(0, b.MaterialKg - GeliehenKg(i) - Lager[i].MaterialKg + m); r = Math.Max(0, b.Rationen - Lager[i].Rationen + r); f = Math.Max(0, b.Flaschen + (i < Letztes ? Tragflaschen(i, Kg((m0, r0, f0))) : 0) - Lager[i].Flaschen + f); }
        // Was es unten nicht mehr gibt, fehlt nicht, dann muss es ohne gehen
        double mu = 0, ru = 0, fu = 0; for (int i = 0; i < ab; i++) { var u = Uebrig_(i); mu += u.MaterialKg; ru += u.Rationen; fu += u.Flaschen; } return (Math.Min(m, mu), Math.Min(r, ru), Math.Min(f, fu));
    }
    /// <summary>
    /// Auch wer hoch oben trägt, geht und schläft mit Flasche. Geplant wird für alle, die oben welche benutzen, dazu die Reserve (Konzept, Sauerstoff). So viele braucht es in diesem Lager, um das noch ins nächste zu bringen.
    /// Vorher fehlten diese Flaschen: Wer knapp plante, hatte sie beim Tragen verbraucht, bevor das letzte Lager voll war, und kam nie zu einem Versuch (FIX-16). ANNAHME: Das gilt, wenn das Lager, aus dem sie tragen, über 7.500 m liegt, denn dort erholt sich keiner. Je Last eine Nacht und der Weg hinauf, 100 Höhenmeter in der Stunde. Wer tiefer schläft, nimmt zum Tragen nur eine, wenn die Kraft sonst nicht reicht.
    /// </summary>
    private double Tragflaschen(int lager, double kg)
    {
        if (!Plan.Flaschen || kg <= 0 || lager < 1 || HoeheVon(lager) <= Basislager.FlascheAb) return 0; double hin = Math.Max(0, HoeheVon(lager + 1) - HoeheVon(lager)) / 100;
        return kg / P.Aufbau.Traegt(5, (HoeheVon(lager) + HoeheVon(lager + 1)) / 2) * (hin * Sauerstoff.JeStundeGehen / Sauerstoff.Voll + JeNacht) * AnteilMit(Plan) * (1 + Reserve);
    }
    /// <summary>Was man aus einem Lager weiter hinauftragen darf. Oben bleibt immer die Hälfte von dem, was dort liegen soll.</summary>
    private (double MaterialKg, double Rationen, double Flaschen) Uebrig_(int von) { var l = Lager[von]; if (von == 0) return (l.MaterialKg, Math.Max(0, l.Rationen - Da.Count() * 5), l.Flaschen); var b = Plan.Bedarf[von - 1]; return (Math.Max(0, l.MaterialKg - b.MaterialKg / 2), Math.Max(0, l.Rationen - Math.Max(b.Rationen / 2, 2 * Da.Count(x => x.Wo == von))), Math.Max(0, l.Flaschen - (von == Letztes ? b.Flaschen : 0))); }   /* FIX-17: Wer dort schläft, behält zwei Tage zu essen, das trägt ihm keiner weg */
    private double FlascheKg => Plan.Bedarf.Length == 0 || Plan.Bedarf[^1].Flaschen <= 0 ? Plan.FlascheKg : Math.Max(1, (Plan.Bedarf[^1].Kg - Plan.Bedarf[^1].MaterialKg - Plan.Bedarf[^1].Rationen * P.Lager.Regeln.RationKg) / Plan.Bedarf[^1].Flaschen);
    private double Kg((double M, double R, double F) x) => x.M + x.R * P.Lager.Regeln.RationKg + x.F * FlascheKg;
    /// <summary>Liegt überall, was dort liegen soll? Die Reserve darf angebrochen sein, dafür ist sie da. Zu zweit oder allein geht für weniger als eine halbe Traglast niemand mehr, dann zählt es auch als da (SPIELTEST-1).</summary>
    public bool Voll { get { if (NaechstesLager <= Letztes) return false; for (int i = 1; i <= Letztes; i++) if (Kg(Fehlt(i)) > Math.Max(Math.Max(.1, Reserve / (1 + Reserve)) * Plan.Bedarf.Skip(i - 1).Sum(b => b.Kg), Da.Count() <= 2 ? P.Aufbau.Traegt(5, (HoeheVon(i) + HoeheVon(i - 1)) / 2) / 2 : 0)) return false; return true; } }

    /// <summary>
    /// Für wie viele Gipfelleute reicht, was im letzten Lager wirklich liegt: Schlafplätze, zwei Tage Essen und drei Flaschen für jeden (P98). Dauert es länger, als der Plan im schlechten Fall vorsah, rechnet der Leiter damit weiter und schickt eine
    /// kleinere Gruppe, statt zu warten, bis alle zu müde sind.
    /// </summary>
    public int ReichtFuer { get { if (Letztes == 0) return 0; var l = Lager[Fest]; return l.Steht ? (int)Math.Min(Schlafplaetze(Fest), Math.Min(l.Rationen / Obentage(Letztes - Fest), Plan.Flaschen ? l.Flaschen / 3 + Da.Count(x => OhneLuft(x)) : 99) + 1e-9) : 0; } }
    public bool GenugFuerEine => ReichtFuer >= (Da.Count() == 1 ? 1 : 2);
    /// <summary>So lange wartet er, bis alle Lager voll sind. Danach geht es los, sobald oben genug für eine Gruppe liegt. ANNAHME: Auf die geschätzten Tage legt jeder seine eigene Reserve wie sonst auch (P68), Waghalsige gehen also eher los als Vorsichtige. Vorher warteten alle gleich lang (FIX-16).</summary>
    private double WartetBis => Plan.Aufbau.Mitte * (1 + Reserve);
    private bool Bereit => Voll || TagNr >= WartetBis && GenugFuerEine;
    /// <summary>Wie krank jemand ist, soweit es der Leiter weiß.</summary>
    private Krankenrat Rat(Expeditionsteilnehmer t) => !t.Bekannt ? Krankenrat.Nichts : L.Kranker(Jetzt(Chef), t.M.Koerper.Hoehenkrankheit, t.KrankGestern, Koerperregeln.HatOedem(t.M.Koerper), Arzt(t) is { } a ? AlsArzt(a) : null);
    /// <summary>Bräuchte jemand Pause, schickt ihn ein schwacher Leiter manchmal trotzdem los, mit Führung 2 in 25 % der Fälle, mit 10 in 2 % (P68). Der Wurf hängt fest an Tag und Person, damit sich der Vorschlag beim Ansehen nicht ändert.</summary>
    private bool Verplant(Expeditionsteilnehmer t) => _verplant[((long)(_saat ^ Heute.DayNumber) << 24) | (uint)(t.Nummer & 0xffffff)] < Expeditionsplaner.Pech(Chef.M.Koerper.Koennen(Faehigkeit.Fuehrung));
    private static readonly FesterWurf _verplant = new("expedition|verplant");
    /// <summary>Wer bis auf ein paar Punkte bei vollen Kräften ist und nicht hoch oben steht, braucht nach einem Tag Arbeit keinen Tag Ruhe (EICHEN-B). ANNAHME: ab 95 % seiner Obergrenze.</summary>
    private bool Frisch(Expeditionsteilnehmer t) => t.M.Koerper.Energie >= .95 * t.M.Koerper.Obergrenze && !Hoch(t.Wo);
    /// <summary>Kann er heute am Berg arbeiten?</summary>
    private bool KannArbeiten(Expeditionsteilnehmer t) => t.Da && !t.AmNachbarn && !t.OhneAusruestung && t.TrauertBis <= TagNr && (t.Pause <= 0 || t.Pause == 1 && (Frisch(t) || Verplant(t))) && !t.BleibtUnten && t.M.Koerper.Energie >= Math.Min(Basislager.AusruhenUnter, .85 * t.M.Koerper.Obergrenze) && t.M.Koerper.Obergrenze >= Basislager.ObergrenzeAb + (t.Wo == 0 && TageUebrig > 15 ? 8 : 0) && !Schwer(t) && (!t.Bekannt || t.M.Koerper.Hoehenkrankheit < P.Hoehe.Kopfweh) && t.M.Koerper.EntscheidetMit;
    /// <summary>Reicht seine Kraft für diese Etappen, und es bleibt noch etwas übrig? Wer sich völlig verausgabt, wird krank (P65).</summary>
    private bool Schafft(Expeditionsteilnehmer t, int von, int bis, double last, bool zurueck) => Schafft(t, von, bis, last, zurueck, true);
    /// <param name="flasche">Darf er hoch oben eine Flasche nehmen?</param>
    private bool Schafft(Expeditionsteilnehmer t, int von, int bis, double last, bool zurueck, bool flasche)
    {
        double e = 0; for (int i = von; i < bis; i++) { var b = Berg.Etappe(i, Heute, false); double h = b.Auf(Tempo(t)) * (1 + .34 * last); e += Kraft(t, i, i + 1, h, last, b, flasche && MitFlasche(t) && MitLuft(i, i + 1, 4)); if (zurueck) e += Kraft(t, i + 1, i, b.Ab(Tempo(t)), 0, b, false, true); }
        return t.M.Koerper.Energie - e >= Basislager.BleibtUebrig;
    }
    /// <summary>Käme einer mit voller Last an einem Tag zu einem Lager und zurück, mit derselben Stunde Spielraum wie beim Vorschlag für den Tag? Danach sucht der Leiter den Platz für Lager 1 aus.</summary>
    /// <summary>So viel Energie hat einer, der hier oben ausgeruht ist. ANNAHME: fünf unter voll.</summary>
    public const double VolleKraft = 95;
    public static bool TraegtAnEinemTag(Basislagerregeln r, double ausdauer, double stunden, double hinunter) => 400 / (150 + 50 * Math.Max(1, ausdauer)) * (stunden * (1 + .34 * .8) + hinunter) <= r.TagStunden + 1;
    /// <summary>Am Weg wird sechs Stunden am Tag gearbeitet, darauf beruhen die Tage im Plan (P98). Welcher Teil der ganzen Etappe hin und zurück ist das?</summary>
    private double Wegtag(Expeditionsteilnehmer t, int bis) { var b = Berg.Etappe(bis - 1, Heute, false); return Math.Min(1, 6 / (b.Auf(Tempo(t)) * 1.17 + b.Ab(Tempo(t)))); }
    /// <summary>Oben weitergearbeitet: nur für die eigene Gruppe, wenn der Spieler sie selbst geführt hat (SPIELTEST-2, Punkt 34).</summary>
    public bool Uebernachtet;
    /// <summary>So viele Runden zum Anpassen will der Leiter, null heißt so viele, wie jeder braucht.</summary>
    public int? Rundenwunsch { get; set; }
    /// <summary>Wie wichtig dem Spieler der Gipfel und wie wichtig ihm die Route ist (P183), null bei allen anderen.</summary>
    public (Zielgewicht Gipfel, Zielgewicht Route)? Gewichte { get; set; }
    public bool Mehrgemacht { get; set; }
    /// <summary>Ein Arbeitstag am Weg hat sechs Stunden (P98).</summary>
    private const double Arbeitsstunden = 6;
    /// <summary>
    /// So viele Stunden Arbeit passen nach diesem Auftrag noch in den Tag, 0 wenn keine. Am Weg ist es, was vom Arbeitstag übrig bleibt, wenn die Seile bis zum Lager hängen. Beim Tragen geht es um eine zweite Last, wenn hin und zurück höchstens ein halber Arbeitstag sind.
    /// </summary>
    public double Restarbeit(Tagesauftrag a, IReadOnlyList<Expeditionsteilnehmer> t)
    {
        if (t.Count == 0 || a.Nach <= a.Von) return 0; int bis = a.Nach;
        if (a.Was == Tagwerk.WegVorbereiten && bis < Letztes && !Lager[bis + 1].Steht) { double zuviel = Lager[bis].Weg + WegHeute(t, bis).Tage - P.Aufbau.Wegtage(Berg.Etappe(bis - 1, Heute, false)); return zuviel > .05 ? zuviel * Arbeitsstunden : 0; }
        if (a.Was == Tagwerk.LastenTragen) { var b = Berg.Etappe(bis - 1, Heute, false); double h = b.Stunden + b.StundenHinunter; return h <= Arbeitsstunden / 2 && Kg(Fehlt(bis)) > .5 ? h : 0; }
        return 0;
    }
    /// <summary>Was jeder auf diesem Weg trägt, in kg.</summary>
    public double LastJe(Tagesauftrag a, IReadOnlyList<Expeditionsteilnehmer> t) => t.Count == 0 || a.Nach <= a.Von ? 0 : Nimm(a.Von, a.Nach, t.ToList()) / t.Count;

    /// <summary>Wie viel von einem Arbeitstag am Weg er heute noch schafft, 0 bis 1.</summary>
    public double Wegteil(Expeditionsteilnehmer t, int bis)
    {
        var b = Berg.Etappe(bis - 1, Heute, false); double w = Wegtag(t, bis), e = Kraft(t, bis - 1, bis, b.Auf(Tempo(t)) * 1.17 * w, .5, b, MitFlasche(t) && MitLuft(bis - 1, bis, 2)) + Kraft(t, bis, bis - 1, b.Ab(Tempo(t)) * w, 0, b, false, true); return Math.Clamp((t.M.Koerper.Energie - Basislager.BleibtUebrig) / Math.Max(1, e), 0, 1);
    }
    /// <summary>Wie viel vom Weg eine Gruppe heute schafft, in Tagen aus dem Plan, und wie viele Stunden sie dafür hin und zurück unterwegs ist. Das gilt beim Einteilen, in der groben Rechnung und Feld für Feld.</summary>
    public (double Tage, double Stunden) WegHeute(IReadOnlyList<Expeditionsteilnehmer> t, int bis)
    {
        if (t.Count == 0) return (0, 0); double weit = Math.Max(.2, t.Min(x => Wegteil(x, bis))), tage = (t.Count >= P.Aufbau.Vorne ? 1 : .6) * weit; var b = Berg.Etappe(bis - 1, Heute, false); double tempo = t.Max(Tempo), ganz = Math.Min(1, (Lager[bis].Weg + tage) / P.Aufbau.Wegtage(b));
        return (tage, Math.Max((b.Auf(tempo) + b.Ab(tempo)) * ganz, (b.Auf(tempo) * 1.17 + b.Ab(tempo)) * weit * Math.Min(1, 6 / (b.Auf(tempo) * 1.17 + b.Ab(tempo)))));
    }
    /// <summary>Wie lange diese Leute heute für diesen Auftrag brauchen, mit ihrem Tempo und ihrer Last. So lange heißt es beim Einteilen, und danach plant auch der Leiter.</summary>
    public double Dauert(IReadOnlyList<Expeditionsteilnehmer> t, Tagwerk was, int von, int nach)
    {
        if (t.Count == 0 || nach == von || Math.Max(von, nach) > Lager.Count) return 0; double tempo = t.Max(Tempo); if (nach < von) return Enumerable.Range(nach, von - nach).Sum(i => Berg.Etappe(i, Heute, false).Ab(tempo));
        if (was == Tagwerk.WegVorbereiten) return WegHeute(t, nach).Stunden; double last = was switch { Tagwerk.LastenTragen => .8, Tagwerk.SeilePruefen => .3, _ => nach - von == 1 ? .8 : .5 }, h = 0;
        for (int i = von; i < nach; i++) { var b = Berg.Etappe(i, Heute, false); h += b.Auf(tempo) * (1 + .34 * last) + (was is Tagwerk.LastenTragen or Tagwerk.SeilePruefen or Tagwerk.Gipfelgang ? b.Ab(tempo) : 0); } return h;
    }
    /// <summary>Wie weit die Gruppe des Spielers heute am Weg gekommen ist, in Tagen aus dem Plan. null, wenn er heute nicht dort war.</summary>
    internal double? WegGeschafft { get; set; }
    /// <summary>Wohin einer zum Ausruhen geht. Hoch oben erholt sich keiner, und wer schon stark abgebaut hat, muss ganz hinunter (P60).</summary>
    private int Ausruhen(Expeditionsteilnehmer t)
    {
        if (t.M.Koerper.Obergrenze < Basislager.ObergrenzeAb + 10 || t.M.Koerper.Energie < 25) return 0; int r = 0; for (int i = 1; i <= t.Wo; i++) if (Lager[i].Steht && Lager[i].Hoehe <= Basislager.ErholungBis) r = i; return r;
    }
    /// <summary>
    /// Wie weit einer hinuntergeht. FIX-17: Wer nur dem Wetter ausweicht oder dem leeren Lager, dem Körper nach aber gesund ist, geht beim Aufbau nicht ganz hinunter, sondern nur in das nächste Lager, in dem Essen liegt, bei schlechtem Wetter höchstens rund 6.500 m hoch.
    /// </summary>
    private int Abstiegsziel(Expeditionsteilnehmer t)
    {
        if (_pauseBis - TagNr > 3) return 0; var k = t.M.Koerper;
        if (NaechstesLager <= Fest && t.Pause < 2 && _pauseBis - TagNr < 2 && k.Energie >= Math.Min(Basislager.AusruhenUnter, .7 * k.Obergrenze) && k.Obergrenze >= Basislager.ObergrenzeAb)
        { bool wetter = SchlechtHier(t.Wo); for (int i = t.Wo - 1; i > 0; i--) if (Lager[i].Steht && (!wetter || HoeheVon(i) <= WartenBis) && Lager[i].Rationen >= 2 * (Da.Count(x => x.Wo == i) + 1)) return i; }
        return Math.Min(Ausruhen(t), KnappHier(t.Wo) ? WoEssenIst(t) : t.Wo);
    }
    /// <summary>
    /// FIX-17: In ein Lager zum Schlafen hinauf zieht nur, wer dort mit allen anderen zwei Tage zu essen hat, mit dem, was er selbst mitbringen kann. Sonst stieg er am nächsten Tag hungrig wieder ab und danach wieder hinauf.
    /// </summary>
    private bool SattDort(int lager, Dictionary<int, Tagesauftrag> r)
    {
        int dort = Da.Count(x => x.Wo == lager) + r.Values.Count(a => Schlaeft(a) == lager && Von(a.Wer).Wo != lager) + 1; double mit = Lager[lager - 1].Steht || lager == 1 ? Math.Max(0, Uebrig_(lager - 1).Rationen) : 0;
        return Lager[lager].Rationen + mit >= 2 * dort || lager <= Plan.Gross && Lager[lager].Rationen + mit >= dort;          // wer hinaufzieht, trägt sein Essen mit (Proviant)
    }
    /// <summary>Das nächste Lager darunter, in dem es noch für zwei Tage reicht, auch wenn er dazukommt.</summary>
    private int WoEssenIst(Expeditionsteilnehmer t) { for (int i = t.Wo - 1; i > 0; i--) if (Lager[i].Steht && Lager[i].Rationen >= 2 * (Da.Count(x => x.Wo == i) + Da.Count(x => x.Wo == t.Wo))) return i; return 0; }
    /// <summary>Mittel verletzt, ernsthaft krank, etwa eine Lungenentzündung, oder deutlich unterkühlt: Der gehört hinunter. Im Zelt hoch oben kühlt man über Wochen langsam aus, warm wird man erst im Basislager (P63).</summary>
    private static bool Schwer(Expeditionsteilnehmer t) => Kern.Notfall.Rueckkehr.Schont(t.M.Koerper);
    /// <summary>Geht hier das Essen aus? Kommt morgen Sturm, muss es für zwei Tage reichen.</summary>
    private bool KnappHier(int wo) => wo > 0 && Lager[wo].Rationen < Da.Count(x => x.Wo == wo) * (Berg.Vorhersage(Heute, 2, Chef.M.Koerper.Koennen(Faehigkeit.Risiko))[1] == Phase.Sturm ? 2 : 1);
    private bool WetterReicht(int bis) { var p = Berg.Wetter(Heute); return p == Phase.Gut || p == Phase.Schlecht && (!Hoch(bis) || Berg.Hindert(bis, Heute) == Wetterhindernis.Nichts); }          // P98: bei Wind nur unter 6.800 m, bei Sturm gar nicht
    /// <summary>FIX-17, Wetterbericht beim Aufbau: Nach viel Schnee wartet man, bevor man darunter hindurchgeht. „Viel“ ist so viel, dass auch die Seile geprüft werden müssen.</summary>
    private bool VielSchnee(int bis) => bis <= Letztes && L.SeilePruefen(0, neuschneeCm: Berg.NeuschneeCm(Lager[bis].Feld, Heute.AddDays(-1)));
    private bool AufbauWetter(int bis) => WetterReicht(bis) && !VielSchnee(bis);
    /// <summary>
    /// FIX-17: Solange noch Lager fehlen, geht es von hier bald weiter. Wer unter der Höhe ist, in der der Körper abbaut, und genug zu essen hat, wartet dort, statt einen Tag abzusteigen und am nächsten wieder hinauf.
    /// </summary>
    private bool WartetHier(Expeditionsteilnehmer t) => NaechstesLager <= Fest && t.Wo > 0 && Lager[t.Wo].Steht && HoeheVon(t.Wo) < K.FestsitzenAb && Lager[t.Wo].Rationen >= 2 * Da.Count(x => x.Wo == t.Wo) && !SchlechtHier(t.Wo);
    /// <summary>Nach viel Schnee geht auch keiner ohne Not hinunter.</summary>
    private bool HangVoll(Expeditionsteilnehmer t) => t.Wo > 0 && VielSchnee(t.Wo);
    /// <summary>FIX-17: Wer oben schlafen würde, geht vor einem für morgen angesagten Sturm nicht mehr hinauf. Bis rund 6.500 m wartet man ihn im Zelt ab (P177).</summary>
    private bool SturmVorDerTuer(int lager) => HoeheVon(lager) > WartenBis && Berg.Vorhersage(Heute, 2, Chef.M.Koerper.Koennen(Faehigkeit.Risiko))[1] == Phase.Sturm;
    /// <summary>
    /// FIX-17: Muss er wegen des Wetters von hier hinunter? Bis rund 6.500 m nicht, dort wartet man es ab. Darüber, wenn in den nächsten zwei Tagen Sturm angesagt ist oder das schlechte Wetter länger bleiben soll, als man in der Höhe wartet (P177).
    /// </summary>
    private bool SchlechtHier(int wo)
    {
        if (HoeheVon(wo) <= WartenBis) return false; var v = Berg.Vorhersage(Heute, 4, Chef.M.Koerper.Koennen(Faehigkeit.Risiko)); int w = (int)(L.WieLangeWarten(HoeheVon(wo), 99) ?? 99);
        return v[1] == Phase.Sturm || v.Take(Math.Clamp(w + 1, 1, v.Count)).All(p => p != Phase.Gut);
    }
    /// <summary>
    /// FIX-17: Stehen die Lager und liegt für die nächste Gipfelgruppe genug oben, trägt keiner mehr und man wartet unten. Nachgefüllt wird nicht, was nur durch das Warten oben fehlt.
    /// </summary>
    private bool LagerVersorgt => NaechstesLager > Fest && Bereit && Enumerable.Range(1, Fest).All(i => Lager[i].Rationen >= Math.Min(Plan.Bedarf[i - 1].Rationen, 2 * Plan.Gipfelgruppe));
    /// <summary>Ist er hoch genug angepasst, um dort zu arbeiten? ANNAHME: Ist die Etappe selbst so hoch wie die Grenze, reicht es, wenn er bis auf 300 m an ihren Anfang angepasst ist, sonst ginge an einem kleinen Berg mit einem einzigen Lager nie jemand los.</summary>
    private bool Angepasst(Expeditionsteilnehmer t, int bis) => HoeheVon(bis) - t.M.Koerper.Anpassung < Math.Max(P.Aufbau.NichtUeber, HoeheVon(bis) - HoeheVon(bis - 1) + 300);
    /// <summary>Müsste er sich noch weiter anpassen, um beim Gipfelgang gesund zu bleiben?</summary>
    private bool BrauchtRunde(Expeditionsteilnehmer t)
    {
        if (t.BleibtUnten || t.Runden >= 7 || Letztes == 0) return false; if (HoeheVon(Letztes) - t.M.Koerper.Anpassung >= P.Aufbau.NichtUeber && P.Hoehe.Ziele(Plan.Basis, Plan.Hoehen).Count > t.Runden) return true;
        // Der Leiter kann die Zahl der Runden selbst bestimmen, nur was sein muss, bleibt (SPIELTEST-2, Punkt 7)
        if (Rundenwunsch is { } wunsch) return t.Runden < wunsch && P.Hoehe.Ziele(Plan.Basis, Plan.Hoehen).Count > 0;       // so kann er oben nicht einmal arbeiten
        return !t.Hochtraeger && !t.WarOben && P.Hoehe.BeimGipfel(t.M.Koerper, Plan.Basis, Plan.Hoehen) >= 46;
    }

    /// <summary>Steht das Lager schon, in dem er sich als Nächstes anpassen soll?</summary>
    private bool RundeWartet(Expeditionsteilnehmer t) { if (t.RundeZiel > 0) return true; if (!BrauchtRunde(t)) return false; var z = P.Hoehe.Ziele(Plan.Basis, Plan.Hoehen); return z.Count > 0 && Lager[z[Math.Min(t.Runden, z.Count - 1)] + 1].Steht; }

    // ---- Der Vorschlag für heute (P119) -----------------------------------------------------------------------------------------------------------

    /// <summary>Wer heute was tun soll. Gewürfelt wird hier nichts, man kann ihn also beliebig oft ansehen.</summary>
    public IReadOnlyList<Tagesauftrag> Vorschlag()
    {
        _hineingeredet.Clear(); _gehalten.Clear();
        if (ZiehtAb) return Abzug();
        if (Fragt is not null) return Da.Select(t => t.Wo > 0 ? new Tagesauftrag(t.Nummer, Tagwerk.Hinunter, t.Wo, 0, 1) : new Tagesauftrag(t.Nummer, Tagwerk.Ruhen, 0, 0)).ToList();
        if (SelbstEinteilen && Chef.M.Spieler) return NurAngeordnet();
        bool schlecht = Berg.Wetter(Heute) != Phase.Gut && Berg.Vorhersage(Heute, 2, Chef.M.Koerper.Koennen(Faehigkeit.Risiko))[1] != Phase.Gut;
        var r = new Dictionary<int, Tagesauftrag>(); int gruppe = 0; bool klein = Da.Count() < 8; void Gib(Expeditionsteilnehmer t, Tagwerk was, int nach, int gr = 0) => r[t.Nummer] = new(t.Nummer, was, t.Wo, nach, gr);
        bool Frei(Expeditionsteilnehmer t) => t.Da && !r.ContainsKey(t.Nummer);
        // 1. Kranke, Verletzte und wer nicht mehr mitmacht. Wer auf Erkundung ist, ist nicht da
        var unten = Unten(); bool schautErst = SchautErst(unten); foreach (var t in Da) if (t.Erkundet is not null) Gib(t, Tagwerk.Erkunden, 0);
        foreach (var t in Da)
        {
            if (t.Erkundet is not null) continue;
            var rat = Rat(t); bool runter = rat >= Krankenrat.Runter || Schwer(t) || t.BleibtUnten || t.OhneEssen >= 1;          /* ohne Essen und Gas gibt es auch kein Wasser, dann geht es selbst im Sturm hinunter */
            if (runter && t.Wo > 0) Gib(t, Tagwerk.Hinunter, 0, ++gruppe); else if (runter || rat == Krankenrat.NichtHoeher) Gib(t, Tagwerk.Ruhen, t.Wo);
        }
        var kranke = r.Values.Where(a => a.Was == Tagwerk.Hinunter).Select(a => a.Wer).ToList();
        // Wer schwer dran ist, geht nicht allein: Einer, der mit ihm im Lager ist, begleitet ihn
        foreach (int k in kranke) if (Von(k) is var kr && (kr.M.Koerper.Hoehenkrankheit >= 46 || Koerperregeln.Schlimmste(kr.M.Koerper) >= Stufe.Mittel) && Da.FirstOrDefault(t => Frei(t) && t.Wo == kr.Wo && t.M.Koerper.Energie > 30 && (Angriff is null || !Angriff.Leute.Contains(t.Nummer))) is { } b) Gib(b, Tagwerk.Hinunter, 0, r[k].Gruppe);
        if (kranke.Count == 0 && Da.Any(t => t.Bekannt && t.Wo == 0) || Da.Any(t => t.Wo == 0 && t.M.Koerper.Hoehenkrankheit >= 46))
            if (Da.Where(t => Frei(t) && t.Wo == 0 && Angriff?.Leute.Contains(t.Nummer) != true && Fragbar(t)).MaxBy(t => t.Nummer == ArztNummer ? 99 : Heilkunst(t)) is { } arzt) Gib(arzt, Tagwerk.KrankeVersorgen, 0);
        // Wer müde ist, geht dorthin, wo er sich erholt. Bleibt es schlecht, wartet auch über dem großen Lager keiner
        foreach (var t in Da) if (Frei(t) && t.Wo > 0 && Angriff?.Leute.Contains(t.Nummer) != true && Angriff?.Helfer.Contains(t.Nummer) != true && Berg.Wetter(Heute) != Phase.Sturm && !HaeltVorne(t, schlecht) && !RuhtOben(t, schlecht) && (t.Pause >= 2 || _pauseBis - TagNr >= 2 || SchlechtHier(t.Wo) || KnappHier(t.Wo) || t.M.Koerper.Energie < Math.Min(Basislager.AusruhenUnter, .7 * t.M.Koerper.Obergrenze) || t.M.Koerper.Obergrenze < Basislager.ObergrenzeAb) && Abstiegsziel(t) is var wohin && wohin < t.Wo) Gib(t, Tagwerk.Hinunter, wohin, 9000 + wohin);
        // Der Gipfelgang geht vor
        if (Angriff is { } an) GipfelAuftraege(an, r, ref gruppe);
        // Ruht das ganze Team, arbeiten nur die weiter, die gerade über dem großen Lager sind. Dort oben erholt sich keiner
        bool ruhe = TagNr >= _pauseBis && GemeinsameRuhe(), pause = TagNr < _pauseBis; if (ruhe) foreach (var t in Da) if (Frei(t) && t.Wo <= Plan.Gross + 1) Gib(t, Tagwerk.Ruhen, t.Wo);
        if (!pause)
        {
            int s = NaechstesLager; bool Schont(Expeditionsteilnehmer t) => !klein && t.Rolle == Bergaufgabe.Gipfel && t.Trupp == 0 || Angriff?.Leute.Contains(t.Nummer) == true;
            // 2. Der Weg zum nächsten Lager
            if (s <= Letztes)
            {
                // Zwei Seilschaften gehen vorn, zwei ruhen oben und lösen sie ab, wenn dafür Platz ist. Mehr als die Hälfte des Teams geht nie nach vorn, sonst trägt niemand das Essen nach (EICHEN-B)
                int betten = Math.Min(Schlafplaetze(s - 1), Math.Clamp(Da.Count(x => !x.BleibtUnten) / 2, Mindestens, 2 * P.Aufbau.Vorne)); var kand = Da.Where(t => Frei(t) && !t.BleibtUnten && !NurGast(t) && (s == 1 || Angepasst(t, s - 1)) && !Schont(t) && (KannArbeiten(t) || s > 1 && t.Wo == s - 1 && HaeltVorne(t, false))).OrderBy(t => t.M.Koerper.Obergrenze < 75).ThenBy(t => ZuDuenn(t, s)).ThenBy(t => t.Rolle == Bergaufgabe.WegVorbereiten ? 0 : t.Hochtraeger ? 2 : 1).ThenByDescending(t => LegtSeile(t, s)).ThenByDescending(t => Math.Max(t.M.Koerper.Koennen(Faehigkeit.Eis), t.M.Koerper.Koennen(Faehigkeit.Fels))).ToList();
                var oben = kand.Where(t => t.Wo == s - 1).ToList(); var bereit = oben.Where(t => KannArbeiten(t) && Angepasst(t, s) && Wegteil(t, s) >= .4).ToList(); if (bereit.Take(P.Aufbau.Vorne).All(t => !LegtSeile(t, s)) && bereit.FirstOrDefault(t => LegtSeile(t, s)) is { } legt) { bereit.Remove(legt); bereit.Insert(0, legt); } bereit = bereit.Take(P.Aufbau.Vorne).ToList(); if (bereit.All(t => !LegtSeile(t, s))) bereit.Clear(); int g = ++gruppe;
                if (bereit.Count >= Mindestens && AufbauWetter(s) && !schautErst) foreach (var t in bereit) Gib(t, Tagwerk.WegVorbereiten, s, g); if (s > 1) foreach (var t in oben.Take(betten)) if (Frei(t)) Gib(t, Tagwerk.Ruhen, t.Wo);
                /* hinauf ziehen nur so viele, wie dort oben zwei Tage zu essen haben, die anderen tragen erst einmal (EICHEN-C) */ int mehr = Math.Min(betten - Math.Min(oben.Count, betten), s == 1 ? 99 : Math.Max(0, (int)(Lager[s - 1].Rationen / 2) - Da.Count(x => x.Wo == s - 1))); if (s > 1 && (mehr >= Mindestens || oben.Count > 0)) foreach (var t in kand.Where(t => t.Wo != s - 1).Take(mehr).ToArray()) Hin(t, s - 1, g, s - 1 > Plan.Gross + 1);
            }
            // 3. Lasten: Trupps pendeln auf den Etappen, auf denen am meisten fehlt. Es zählt nur, was unten auch bereitliegt, sonst steigen sie leer hinauf, und unten trägt keiner
            double Traegbar(int i) { var f = Fehlt(i); var u = Uebrig_(i - 1); return Kg((Math.Min(f.MaterialKg, u.MaterialKg), Math.Min(f.Rationen, u.Rationen), Math.Min(f.Flaschen, u.Flaschen))) + Kg(Lager[i].Depot); }
            var etappen = Enumerable.Range(1, Letztes).Where(i => Lager[i].Steht && AufbauWetter(i) && !LagerVersorgt).Select(i => (Bis: i, Arbeit: Traegbar(i) / Math.Max(1, P.Aufbau.Traegt(5, (HoeheVon(i) + HoeheVon(i - 1)) / 2)))).Where(x => x.Arbeit > .5).ToList();
            double ges = etappen.Sum(x => x.Arbeit); bool TraegtUnten(Expeditionsteilnehmer t) => NaechstesLager <= Letztes && Angriff?.Leute.Contains(t.Nummer) != true && !RundeWartet(t);          // solange noch Lager fehlen, tragen auch die Gipfelleute bis zum großen Lager mit, danach werden sie geschont (1953). Ihre Runden zum Anpassen gehen vor
            var traeger = Da.Where(t => Frei(t) && KannArbeiten(t) && !NurGast(t) && (!Schont(t) || TraegtUnten(t))).ToList(); int zahl = traeger.Count;
            foreach (var (bis, arbeit) in etappen.OrderByDescending(x => x.Bis))
            {
                int betten = bis == 1 ? 999 : Schlafplaetze(bis - 1) - r.Values.Count(a => Schlaeft(a) == bis - 1), n = Math.Max(2, Math.Min((int)Math.Ceiling(zahl * arbeit / ges), (int)Math.Ceiling(arbeit))), im = 0;
                // Jeder Trupp braucht einen, der ihn führt, und hat höchstens sieben Leute
                var trupp = traeger.Where(t => Frei(t) && (!Schont(t) || bis <= Plan.Gross + 1) && !(t.Wo > bis - 1 && t.Wo > Plan.Gross && HaeltVorne(t, schlecht)) && (t.Wo != bis - 1 ? Angepasst(t, Math.Max(1, bis - 1)) : Angepasst(t, bis) && KannTragen(t, bis))).OrderBy(t => ZuDuenn(t, bis)).ThenByDescending(t => t.Wo == bis - 1).ThenByDescending(t => t.Wo).ThenBy(t => t.Trupp).ToArray(); /* FIX-17: Wer schon höher ist, steigt nicht ab, um unten zu tragen und wieder hinaufzusteigen, solange unten andere da sind */ if (trupp.Count(t => t.Wo <= bis - 1) >= Mindestens) trupp = trupp.Where(t => t.Wo <= bis - 1).ToArray(); int zahlHier = Math.Min(n, Math.Max(0, betten)); if (trupp.Length > zahlHier) { var erster = trupp.FirstOrDefault(FuehrtTrupp); trupp = trupp.Take(zahlHier).ToArray(); if (zahlHier > 0 && erster is not null && !trupp.Any(FuehrtTrupp)) trupp[^1] = erster; }
                int fuehrer = trupp.Count(FuehrtTrupp), trupps = Math.Min(fuehrer, (trupp.Length + Expeditionsplaner.TruppBis - 1) / Expeditionsplaner.TruppBis), erste = gruppe + 1; gruppe += trupps;
                // Vom großen Lager an zieht nur ein, für wen dort zwei Tage zu essen liegt. Sonst müssten alle am nächsten Tag hungrig wieder hinunter
                int satt = bis - 1 <= Plan.Gross ? 999 : (int)(Lager[bis - 1].Rationen / 2) - r.Values.Count(a => Schlaeft(a) == bis - 1) - Da.Count(x => Frei(x) && x.Wo == bis - 1);
                foreach (var t in trupp.OrderByDescending(FuehrtTrupp).Take(trupps * Expeditionsplaner.TruppBis))
                { int g = erste + im++ % trupps; if (t.Wo < bis - 1 && satt-- <= 0) continue; if (t.Wo != bis - 1) Hin(t, bis - 1, g); else if (Hin_Zurueck(t, bis) <= Basislager.TagStunden + 1 && Schafft(t, bis - 1, bis, .8, true)) Gib(t, Tagwerk.LastenTragen, bis, g); else if (Schlafplaetze(bis) - r.Values.Count(a => Schlaeft(a) == bis) - Da.Count(x => Frei(x) && x.Wo == bis) > 0 && !SchlechtHier(bis) && SattDort(bis, r)) r[t.Nummer] = new(t.Nummer, Tagwerk.ZumLager, t.Wo, bis, g, !Schafft(t, bis - 1, bis, .8, false)); }      // geht es sich an einem Tag oder mit ihrer Kraft nicht hin und zurück aus, schlafen sie oben
            }
            foreach (var t in Da.Where(t => Frei(t) && t.Wo > Plan.Gross + 1 && (HaeltVorne(t, schlecht) && (!Ausgeruht(t) || NaechstesLager <= Letztes) || RuhtOben(t, schlecht))).ToArray()) Gib(t, Tagwerk.Ruhen, t.Wo);
            // 6. Wer sich noch anpassen muss, geht auf seine nächste Runde
            // FIX-17: Wer beim Arbeiten höher gestiegen ist als sein Ziel, hat die Runde überholt (P173, Arbeit zählt mit). Sonst bleibt er für immer an ihr hängen
            foreach (var t in Da) if (t.RundeZiel > 0 && t.Wo > t.RundeZiel) { t.RundeZiel = -1; t.RundeNaechte = 0; }
            var ziele = P.Hoehe.Ziele(Plan.Basis, Plan.Hoehen); int rg = ++gruppe;
            foreach (var t in Da.Where(t => Frei(t) && KannArbeiten(t) && Angriff?.Leute.Contains(t.Nummer) != true).ToArray())
            {
                if (GehtZumNachbarn(t)) { Gib(t, Tagwerk.Runde, 0, rg); continue; }
                int ziel = t.RundeZiel > 0 ? t.RundeZiel : ziele.Count == 0 || !BrauchtRunde(t) ? -1 : ziele[Math.Min(t.Runden, ziele.Count - 1)] + 1; if (ziel < 0) continue;
                while (ziel > 0 && (!Lager[ziel].Steht || Schlafplaetze(ziel) - r.Values.Count(a => Schlaeft(a) == ziel) - Da.Count(x => Frei(x) && x != t && x.Wo == ziel) <= 0)) ziel--; if (ziel <= 0) continue;
                if (t.Wo == ziel) { if (t.RundeNaechte < P.Hoehe.Als(ziel - 1, HoeheVon(ziel), t.Runden).Naechte) Gib(t, Tagwerk.Runde, ziel, rg); else if ((!LebtOben(t.Wo) || /* FIX-17: reicht die Anpassung noch nicht, geht es zum Erholen hinunter (P173), sonst zählt die Runde nie */ BrauchtRunde(t)) && Berg.Wetter(Heute) != Phase.Sturm && !HangVoll(t)) Gib(t, Tagwerk.Hinunter, 0, rg); else Gib(t, Tagwerk.Runde, ziel, rg); }
                else if (t.Wo < ziel && AufbauWetter(ziel) && !SturmVorDerTuer(ziel) && !SchlechtHier(ziel) && Schafft(t, t.Wo, t.Wo + 1, .5, false)) { var u = P.Hoehe.Unterwegs(Plan.Basis, Plan.Hoehen, ziel - 1).Select(x => x + 1).Append(ziel).First(x => x > t.Wo && Lager[x].Steht); Gib(t, Tagwerk.Runde, u, rg); }
            }
            // Ist alles oben und gibt es nichts mehr zu tragen, wartet man im Basislager auf gutes Wetter. Dort erholt man sich, und oben bleiben die Plätze frei für die, die sich noch anpassen (P177, EICHEN-C)
            if (NaechstesLager > Letztes && etappen.Count == 0 && Berg.Wetter(Heute) != Phase.Sturm) foreach (var t in Da.Where(t => Frei(t) && t.Wo > 0 && (LagerVersorgt || LohntAbstieg(t)) && !LebtOben(t.Wo) && !HangVoll(t) && t.RundeZiel <= 0 && Angriff?.Leute.Contains(t.Nummer) != true && Angriff?.Helfer.Contains(t.Nummer) != true).ToArray()) Gib(t, Tagwerk.Hinunter, 0, rg);
            // Hoch oben sitzt keiner herum, wer nichts zu tun hat, geht hinunter
            foreach (var t in Da.Where(t => Frei(t) && t.Wo > Plan.Gross + 1 && LohntAbstieg(t) && !LebtOben(t.Wo) && !HangVoll(t) && !WartetHier(t) && Angriff?.Leute.Contains(t.Nummer) != true && Angriff?.Helfer.Contains(t.Nummer) != true).ToArray()) if (Berg.Wetter(Heute) != Phase.Sturm) Gib(t, Tagwerk.Hinunter, NurSoTief(t.Wo), rg);
        }
        // Seile prüfen, Flicken, Fernglas
        /* FIX-17: Seile prüft, wer sie braucht, beim Aufbau und für den Gipfelgang */ if (!pause && !Berg.Hergerichtet(Heute) && NaechstesLager > 1 && (NaechstesLager <= Fest || Angriff is not null) && WetterReicht(1) && Enumerable.Range(1, NaechstesLager - 1).FirstOrDefault(i => L.SeilePruefen(Lager[i].SeileSeit, Lager[i].SeileFraglich) && Hoch(i) == false) is > 0 and var pr)
        { var zwei = Da.Where(t => Frei(t) && KannArbeiten(t) && !NurGast(t) && t.Wo == pr - 1).OrderByDescending(t => t.Nummer == Rolle(Teamrolle.Seilchef)).ThenByDescending(t => t.M.Koerper.Koennen(Faehigkeit.Risiko)).Take(2).ToArray(); if (zwei.Length == 2) { gruppe++; foreach (var t in zwei) Gib(t, Tagwerk.SeilePruefen, pr, gruppe); } }
        // Geflickt wird, was die nächste Gruppe braucht. Bei allem anderen flicken die, die frei haben
        int kaputt = Da.Sum(t => t.M.Geher.Ausstattung.Alle.Count(a => a.Geraet.Angeschlagen && Abnutzung?.ZuAlt(a.Teil, a.Geraet, Jahr) != true)); bool eilig = kaputt > 0 && Da.Any(t => Angeschlagenes(t) is not null && (r.TryGetValue(t.Nummer, out var a) && a.Nach > a.Von || Angriff?.Leute.Contains(t.Nummer) == true || t.Rolle == Bergaufgabe.WegVorbereiten));
        if (eilig && Da.Where(t => Frei(t) && t.Wo == 0 && Fragbar(t)).MaxBy(t => t.M.Koerper.Koennen(Faehigkeit.Ueberleben) + (t.Nummer == Rolle(Teamrolle.Materialchef) ? 100 : 0)) is { } flickt) { Gib(flickt, Tagwerk.Flicken, 0); kaputt--; }
        Spaehen(unten, Frei, r, ref gruppe); GibtAb(r);
        // Alle anderen haben frei
        foreach (var t in Da.Where(Frei).ToArray()) r[t.Nummer] = Freizeit(t, ref kaputt);
        // Niemand geht am Berg allein (P309), außer gesund bei gutem Wetter auf dem bekannten Weg mit seinen Seilen
        if (Berg.Wetter(Heute) != Phase.Gut && Da.Count() > 1) foreach (var a in r.Values.Where(a => a.Von != a.Nach && Von(a.Wer).M.Koerper.Hoehenkrankheit < 46 && !Schwer(Von(a.Wer)) && Lager[a.Von].Rationen >= Da.Count(x => x.Wo == a.Von)).ToArray()) if (!r.Values.Any(o => o.Wer != a.Wer && o.Von != o.Nach && Math.Min(o.Von, o.Nach) <= Math.Min(a.Von, a.Nach) && Math.Max(o.Von, o.Nach) >= Math.Max(a.Von, a.Nach))) r[a.Wer] = a with { Was = Tagwerk.Ruhen, Nach = a.Von, Gruppe = 0 };
        NichtFestsitzen(r); BleibenOderHinunter(r); return r.Values.Select(AmSeil).OrderBy(a => a.Gruppe).ThenBy(a => a.Wer).ToArray();

        // An einem Tag so weit hinauf, wie es Lager mit freien Betten gibt und sein Tag reicht
        void Hin(Expeditionsteilnehmer t, int ziel, int g, bool leicht = false)
        {
            if (t.Wo > ziel) { if (Berg.Wetter(Heute) == Phase.Sturm) Gib(t, Tagwerk.Ruhen, t.Wo); else Gib(t, Tagwerk.Hinunter, ziel, g); return; }
            if (!Ausgeruht(t) && (HoeheVon(t.Wo) <= Basislager.ErholungBis || t.Pause > 0)) { Gib(t, Tagwerk.Ruhen, t.Wo); return; }          // FIX-20: weiter oben wird keiner mehr ausgeruht, dort zählt nur, ob die Kraft für das Stück reicht
            int bis = t.Wo; double h = 0; for (int i = t.Wo + 1; i <= ziel && Lager[i].Steht && AufbauWetter(i) && !SturmVorDerTuer(i) && Angepasst(t, i); i++) { h += Berg.Etappe(i - 1, Heute, false).Stunden; if (h > 9 && bis > t.Wo || !Schafft(t, t.Wo, i, leicht ? .3 : i == t.Wo + 1 ? .8 : .5, false)) break; /* FIX-17: in kein Lager ziehen, aus dem ihn dieselbe Vorhersage morgen wieder wegschickt */ if (Schlafplaetze(i) - r.Values.Count(a => Schlaeft(a) == i) > 0 && !SchlechtHier(i) && SattDort(i, r)) bis = i; }
            if (bis > t.Wo) r[t.Nummer] = new(t.Nummer, Tagwerk.ZumLager, t.Wo, bis, g, leicht); else Gib(t, Tagwerk.Ruhen, t.Wo);
        }
    }
    /// <summary>
    /// FIX-17: Solange noch Lager fehlen, geht einer ohne Arbeit nur so weit hinunter, bis ihn die Höhe nicht mehr auszehrt und es zu essen gibt. Vorher lief er bis unter das große Lager und am nächsten Tag alles wieder hinauf.
    /// </summary>
    private int NurSoTief(int wo)
    {
        int unten = Plan.Gross + 1; if (NaechstesLager > Fest) return unten; int z = WoEsNichtZehrt(wo); while (z > unten && (!Lager[z].Steht || Lager[z].Rationen < 2 * (Da.Count(x => x.Wo == z) + 1))) z--; return Math.Max(unten, z);
    }
    /// <summary>Wer vorne am Weg arbeitet, ruht sich im obersten Lager aus und geht nicht nach jedem Tag hinunter, solange es dort etwas bringt und das Wetter hält.</summary>
    private bool HaeltVorne(Expeditionsteilnehmer t, bool schlecht) => !schlecht && _pauseBis <= TagNr && t.Wo == Math.Min(NaechstesLager, Letztes) - 1 && t.Wo > 0 && !Bereit && t.Pause < 2 && (EinTagBringt(t) > 0 || t.Pause <= 0 && Ausgeruht(t)) && !t.BleibtUnten && !Schwer(t) && t.M.Koerper.Energie >= 20 && t.M.Koerper.Obergrenze >= Basislager.ObergrenzeAb - 5 && t.M.Koerper.Hoehenkrankheit < P.Hoehe.Kopfweh && Lager[t.Wo].Rationen >= Da.Count(x => x.Wo == t.Wo);
    /// <summary>
    /// Wer oben trägt, ruht einen Tag dort, wo er ist, und trägt dann wieder, solange ihn dieser eine Tag wieder zu Kräften bringt und es weiter oben noch etwas zu tun gibt. Erst nach mehreren Lasten hintereinander geht er hinunter. Sonst liefe er jeden zweiten Tag umsonst hinunter und wieder hinauf.
    /// </summary>
    private bool RuhtOben(Expeditionsteilnehmer t, bool schlecht)
    {
        if (schlecht || _pauseBis > TagNr || t.Wo <= Plan.Gross || t.Wo >= Letztes || t.Pause >= 2 || t.BleibtUnten || Schwer(t) || t.M.Koerper.Energie < 20 || t.M.Koerper.Obergrenze < Basislager.ObergrenzeAb || t.M.Koerper.Hoehenkrankheit >= P.Hoehe.Kopfweh || Lager[t.Wo].Rationen < 2 * Da.Count(x => x.Wo == t.Wo)) return false;
        if (!Lager[t.Wo + 1].Steht || Kg(Fehlt(t.Wo + 1)) <= P.Aufbau.Traegt(5, HoeheVon(t.Wo + 1)) / 2) return false;
        return t.Pause <= 0 && Ausgeruht(t) || t.M.Koerper.Energie + EinTagBringt(t) >= .88 * t.M.Koerper.Obergrenze;
    }
    /// <summary>
    /// Hoch oben zehrt jeder Tag im Zelt, und wer zu lange wartet, kommt nicht mehr hinunter, liegt da und verdurstet, wenn das Gas ausgeht (P61, FIX-13). Jeder geht darum hinunter, bevor es so weit ist: wenn nach noch einem Tag hier die Kraft nicht mehr bis zum nächsten Lager reichte, in dem es nicht mehr zehrt.
    /// </summary>
    /// <param name="tage">So viele Tage müssten sie hier noch warten, einen ohne Angabe. Vor einem angesagten Sturm sind es mehr, dann gehen sie, solange der Wind sie noch lässt (EICHEN-Q).</param>
    private bool MussHinunter(Expeditionsteilnehmer t, int tage = 1)
    {
        if (t.Wo <= 0 || t.Erkundet is not null || HoeheVon(t.Wo) < K.FestsitzenAb || t.M.Koerper.Gehen.Kann == Kann.GehtNicht) return false;
        double e = t.M.Koerper.Energie - tage * K.FestsitzenKostet(t.M.Koerper, new Rastplatz(Platzart.Zelt), HoeheVon(t.Wo), Lager[Math.Min(t.Wo, Letztes)].Flaschen >= JeNacht); for (int i = t.Wo; i > WoEsNichtZehrt(t.Wo); i--) { var b = Berg.Etappe(i - 1, Heute, false); e -= Kraft(t, i, i - 1, b.Ab(Tempo(t)), 0, b); }
        return e < Basislager.BleibtUebrig;
    }
    /// <summary>Das höchste Lager darunter, in dem ein Tag Warten nichts kostet, sonst das Basislager.</summary>
    private int WoEsNichtZehrt(int wo) { int z = wo - 1; while (z > 0 && (!Lager[z].Steht || HoeheVon(z) >= K.FestsitzenAb)) z--; return Math.Max(0, z); }
    /// <summary>So viele der nächsten drei Tage sollen stürmisch werden, so wie es der Leiter heute weiß.</summary>
    private int SturmTage() => Berg.Vorhersage(Heute, 4, Chef.M.Koerper.Koennen(Faehigkeit.Risiko)).Skip(1).Count(p => p == Phase.Sturm);
    private void NichtFestsitzen(Dictionary<int, Tagesauftrag> r)
    {
        foreach (var a in r.Values.Where(a => a.Was is not (Tagwerk.Hinunter or Tagwerk.Erkunden or Tagwerk.Gipfelgang) && Schlaeft(a) == a.Von).ToArray()) if (Von(a.Wer) is var t && MussHinunter(t, Berg.Wetter(Heute) == Phase.Sturm ? 1 : 1 + SturmTage())) { int z = WoEsNichtZehrt(t.Wo); r[a.Wer] = new(a.Wer, Tagwerk.Hinunter, t.Wo, z, 9000 + 100 * t.Wo + z); }
    }
    /// <summary>Was ihm ein Ruhetag samt Nacht dort bringt, wo er ist. Ab 7.000 m zehrt er, dann ist es weniger als nichts (P61).</summary>
    private double EinTagBringt(Expeditionsteilnehmer t)
    {
        var platz = new Rastplatz(Platzart.Zelt); if (HoeheVon(t.Wo) >= K.FestsitzenAb) return -K.FestsitzenKostet(t.M.Koerper, platz, HoeheVon(t.Wo), Lager[Math.Min(t.Wo, Letztes)].Flaschen >= JeNacht); var u = Berg.Luft(HoeheVon(t.Wo), Heute, 12); return K.PauseBringt(t.M.Koerper, RuheStunden, u, false) + K.NachtBringt(t.M.Koerper, SchlafStunden, platz, u, false);
    }
    private double Hin_Zurueck(Expeditionsteilnehmer t, int bis) { var b = Berg.Etappe(bis - 1, Heute, false); return b.Auf(Tempo(t)) * 1.27 + b.Ab(Tempo(t)); }
    /// <summary>Über dem großen Lager geht nur weiter, wer ausgeruht ist. Einmal müde, holt man das dort oben nicht mehr auf.</summary>
    /// <summary>
    /// FIX-20: Darf er von seinem Lager aus eine Last zum nächsten tragen? Wer ausgeruht ist, immer, wenn es seine Kraft hergibt. Hoch oben wird keiner mehr ausgeruht, dort trägt auch, wem nach dem ganzen Gang mit voller Last noch die Reserve bleibt. Vorher lagen die Lasten wochenlang in Lager 2.
    /// </summary>
    private bool KannTragen(Expeditionsteilnehmer t, int bis) => t.ObenHintereinander <= P.Aufbau.ObenHintereinander && (Ausgeruht(t) && Schafft(t, bis - 1, bis, .3, false) || t.Pause <= 0 && t.ObenHintereinander < P.Aufbau.ObenHintereinander && Hin_Zurueck(t, bis) <= Basislager.TagStunden + 1 && Schafft(t, bis - 1, bis, .8, true));
    private bool Ausgeruht(Expeditionsteilnehmer t) => t.Wo <= Plan.Gross || t.M.Koerper.Energie >= .88 * t.M.Koerper.Obergrenze;
    /// <summary>
    /// Kann er auf dem Weg zu diesem Lager Seile legen? Nach allen Abzügen muss er einen Punkt besser sein als die schwerste Stelle, egal ob Kletterer oder Hochträger (P163). ANNAHME: Einer vorn, der es kann, reicht, die anderen sichern und tragen nach.
    /// </summary>
    public bool LegtSeile(Expeditionsteilnehmer t, int lager) { var b = Berg.Etappe(lager - 1, Heute, false); return Frei == false && LegtMitHaken(t, b) || t.M.Koerper.Koennen(b.Eis ? Faehigkeit.Eis : Faehigkeit.Fels) >= b.Schwerste + 1; }
    /// <summary>Einen Trupp mit Lasten führt ein Kletterer oder ein Hochträger mit Führung ab 5 (P98, P163).</summary>
    public static bool FuehrtTrupp(Expeditionsteilnehmer t) => !t.Hochtraeger || t.M.Koerper.Koennen(Faehigkeit.Fuehrung) >= Expeditionsplaner.TruppFuehrenAb;
    /// <summary>
    /// Bis 5.500 m zehrt die Höhe nicht (P60), dort kann man leben, sich anpassen und auf Wetter warten, solange für drei Tage Essen da ist. Darum muss am Denali keiner jedes Mal bis ganz nach unten (EICHEN-C).
    /// </summary>
/// <summary>Hinunter geht nur, wem es etwas bringt: Nachschub, bessere Erholung oder Schutz vor Sturm (SPIELTEST-2, Punkt 35). Die Höhenanpassung läuft über die Runden. Sonst bleibt er oben, an jedem Berg nach derselben Regel.</summary>
    private bool LohntAbstieg(Expeditionsteilnehmer t) => KnappHier(t.Wo) || Ausruhen(t) < t.Wo || HoeheVon(t.Wo) > Basislager.ErholungBis || Hoch(t.Wo) && Berg.Vorhersage(Heute, 2, Chef.M.Koerper.Koennen(Faehigkeit.Risiko))[1] == Phase.Sturm;
    private bool LebtOben(int lager) => lager > 0 && Lager[lager].Steht && HoeheVon(lager) <= LebenBis && Lager[lager].Rationen >= 3 * Da.Count(x => x.Wo == lager);
    private const double LebenBis = 5500;
    /// <summary>In welchem Lager er nach diesem Auftrag schläft.</summary>
    public static int Schlaeft(in Tagesauftrag a) => a.Was is Tagwerk.ZumLager or Tagwerk.Runde or Tagwerk.Hinunter ? a.Nach : a.Von;

    /// <summary>Große Teams ruhen gemeinsam, nach zehn Arbeitstagen und bevor es in den steilen Teil geht.</summary>
    private bool GemeinsameRuhe()
    {
        var (nach10, steil) = P.Aufbau.Gemeinsam(Jahr, Da.Count()); if (nach10 > 0 && _arbeitstage % (10 + nach10) >= 10) return true;
        return steil > 0 && !_ruhteVorDemSteilen && NaechstesLager > Plan.Gross + 1 && NaechstesLager <= Letztes && Kg(Fehlt(Plan.Gross + 1)) <= .1 * Plan.Bedarf.Skip(Plan.Gross).Sum(b => b.Kg);
    }

    /// <summary>Zum Gipfel geht es nur an einem guten Tag, an dem es oben auch nicht stürmt.</summary>
    private bool Gipfelwetter => Berg.Wetter(Heute) == Phase.Gut && !Berg.ObenSturm(Heute);
    private void GipfelAuftraege(Gipfelangriff an, Dictionary<int, Tagesauftrag> r, ref int gruppe)
    {
        int g = ++gruppe, h = ++gruppe; var team = an.Leute.Select(Von).Where(t => t.Da && !r.ContainsKey(t.Nummer)).ToArray(); if (team.Length == 0) return; int wo = team.Min(t => t.Wo);
        void Alle(Tagwerk was, int nach) { foreach (var t in team) r[t.Nummer] = was == Tagwerk.ZumLager && t.Wo >= nach ? new(t.Nummer, Tagwerk.Ruhen, t.Wo, t.Wo) : new(t.Nummer, was, t.Wo, nach, g, true); }          // wer schon weiter oben ist, wartet dort auf die anderen
        // Helfer tragen mit hinauf und gehen am nächsten Tag wieder hinunter
        foreach (var t in an.Helfer.Select(Von).Where(t => t.Da && !r.ContainsKey(t.Nummer))) { bool hinauf = !an.Zurueck && t.Wo < Fest && t.Wo <= wo && KannArbeiten(t) && t.RundeZiel != -2; int nach = hinauf ? an.Weg.FirstOrDefault(x => x > t.Wo) : 0; r[t.Nummer] = hinauf && nach > 0 && WetterReicht(nach) ? new(t.Nummer, Tagwerk.ZumLager, t.Wo, nach, h) : t.Wo > 0 ? new(t.Nummer, Tagwerk.Hinunter, t.Wo, 0, h) : new(t.Nummer, Tagwerk.Ruhen, 0, 0); }
        if (wo > 0 && !an.Zurueck && KnappHier(wo) && wo < Letztes && !WetterReicht(an.Weg.First(x => x > wo))) { Alle(Tagwerk.Hinunter, 0); return; }          // sie sitzen fest und das Essen geht aus
        if (an.Zurueck) { if (Berg.Wetter(Heute) == Phase.Sturm && wo > 0 && !team.Any(t => MussHinunter(t)) && Lager[wo].Rationen > team.Length) Alle(Tagwerk.Ruhen, wo); else Alle(Tagwerk.Hinunter, wo > Plan.Gross + 1 ? Plan.Gross + 1 : 0); return; }
        if (an.WartetHeute && (wo > 0 || an.Gefaehrlich) && wo < Letztes) { Alle(Tagwerk.Ruhen, wo); return; }
        if (wo < Letztes) { int nach = an.Weg.First(x => x > wo); /* Ist das Stück selbst für Ausgeruhte zu lang, schlafen sie im Lager dazwischen, sonst säßen sie für immer fest (SPIELTEST-1). Über den festen Lagern steht noch keines, dorthin tragen sie ihr Zelt selbst (EICHEN-D) */ while (nach > wo + 1 && (Lager[nach - 1].Steht || nach - 1 > Fest) && team.All(t => t.M.Koerper.Energie >= .95 * t.M.Koerper.Obergrenze) && team.Any(t => t.Wo == wo && !Schafft(t, wo, nach, .3, false))) nach--; if (team.Any(t => t.Wo == wo && (!Schafft(t, wo, nach, .3, false) || an.Gewartet < 2 && !Ausgeruht(t) && EinTagBringt(t) > 0))) { Alle(Tagwerk.Ruhen, wo); return; } if (WetterReicht(nach) || Berg.Wetter(Heute) != Phase.Sturm && wo > 0) Alle(Tagwerk.ZumLager, nach); else Alle(Tagwerk.Ruhen, wo); return; }
        Alle(Gipfelwetter ? Tagwerk.Gipfelgang : Tagwerk.Ruhen, Gipfelwetter ? Letztes + 1 : wo);
    }

    // ---- Ein Tag ------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Rechnet einen Tag und den Morgen danach. Ohne Aufträge gilt der Vorschlag.</summary>
    public void Tag(IReadOnlyList<Tagesauftrag>? auftraege = null)
    {
        if (Stand != Expeditionsstand.Laeuft) return; if (Bebenfrage is not null) NachBeben(Bebenantwort.Weiter); if (MitmachFrage is { } mit) { AntworteMitmachen(mit.Rat); if (Stand != Expeditionsstand.Laeuft) return; } bool pause = TagNr < _pauseBis || GemeinsameRuhe(); if (GemeinsameRuhe() && P.Aufbau.Gemeinsam(Jahr, Da.Count()) is var (n10, st) && !(n10 > 0 && _arbeitstage % (10 + n10) >= 10)) { _ruhteVorDemSteilen = true; _pauseBis = TagNr + st; }
        Berg.RichtetHer(Heute); HoltNach(6); Folgen.Clear(); if (auftraege is not null && Da.FirstOrDefault(x => x.M.Spieler) is { } selbst) GehtEigenenWeg(selbst.Nummer, auftraege); /* F13 */ var vorschlag = Vorschlag(); var drein = _hineingeredet.ToArray(); _gehaltenHeute = _gehalten.ToArray(); /* auch bei eigenen Aufträgen, dabei wird gemerkt, wem der Leiter hineinredet und wen er zurückhält */ var heute = (auftraege ?? vorschlag).ToDictionary(a => a.Wer); if (ZiehtAb) foreach (var a in Abzug()) if (!heute.TryGetValue(a.Wer, out var er) || !GiltNoch(er)) heute[a.Wer] = a; foreach (var a in heute.Values.ToArray()) heute[a.Wer] = AmSeil(a); BleibtDrueben(heute);          // beim Abzug geht keiner mehr hinauf
        int null_ = 0; foreach (var t in Da) if (!heute.ContainsKey(t.Nummer)) heute[t.Nummer] = SelbstEinteilen ? Freizeit(t, ref null_) : new(t.Nummer, Tagwerk.Ruhen, t.Wo, t.Wo); NichtVerhungern(heute); NiemandAllein(heute); SagtAn(heute); MerkeRat(heute); var morgens = Da.ToDictionary(t => t.Nummer, t => t.Wo);
        foreach (var t in Da) { t.Heute = heute[t.Nummer].Was; t.Unterwegs = 0; if (t.Wo <= Plan.Gross) t.ObenHintereinander = 0; if (t.Pause > 0) t.Pause--; if (t.Heute is not (Tagwerk.Ruhen or Tagwerk.Frei) && !heute[t.Nummer].Frei) t.Mitgearbeitet++; }
        for (int i = 1; i <= Letztes; i++) if (Lager[i].Steht) { Lager[i].SeileSeit++; Lager[i].SeileFraglich |= Berg.Wetter(Heute) == Phase.Sturm || L.SeilePruefen(0, neuschneeCm: Berg.NeuschneeCm(Lager[i].Feld, Heute)); }
        BrichtAuf(heute); foreach (var t in Da) if (heute.TryGetValue(t.Nummer, out var er) && er.Was == Tagwerk.Erkunden) t.Heute = Tagwerk.Erkunden;
        foreach (var t in Da.ToArray()) if (t.M.Lebt && ImLager(t, heute[t.Nummer])) heute[t.Nummer] = heute[t.Nummer] with { Was = Tagwerk.Frei };
        // Erst wer hinuntergeht, damit oben Betten frei werden, dann von oben nach unten
        foreach (var gr in heute.Values.Where(a => Von(a.Wer).Da).GroupBy(a => (a.Was, a.Von, a.Nach, a.Gruppe, a.Leicht)).OrderBy(g => g.Key.Was == Tagwerk.Hinunter ? 0 : 1).ThenByDescending(g => g.Key.Von).ThenBy(g => g.Key.Gruppe).ToArray()) Mach(gr.Select(a => Von(a.Wer)).Where(t => t.Da).ToList(), gr.First());
        Sturmnacht = null; HatHineingeredet(drein, heute); AufEigeneFaust(heute); Abend(heute); Bebt(morgens); Zelte(morgens); VorraeteDraussen(); NachtDraussen(); OhneMeldung(); Weitersagen(); Melden(morgens); if (Berg.Wetter(Heute.AddDays(1)) != Phase.Sturm) _sturmAntwort = null;
        if (!pause) _arbeitstage++; else if (P.Aufbau.Gemeinsam(Jahr, Da.Count()).Nach10 > 0) _arbeitstage++;
        Berg.SeileUeberNacht(Heute);          // was auf die Seile kommt, auch wenn sich niemand um sie kümmert (FIX-15 F22)
        Heute = Heute.AddDays(1); Morgen(); MerkeAusgang(); PlaneGipfel(); NachDemTag?.Invoke();
    }
}
