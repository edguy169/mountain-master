using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Leiten;

/// <summary>Was die Gruppe an einem Tag unterwegs tut.</summary>
public enum Marschtag : byte { Gehen, Ruhen, ZweiEtappen }

/// <summary>Warum zwei Etappen an einem Tag gerade nicht gehen.</summary>
public enum Zweietappen : byte { Geht, Gestern, ZuHoch, ZuKurz }

/// <summary>Was unterwegs passieren kann (P171).</summary>
public enum Marschereignis : byte { Streik, WegKaputt, SturmAmPass, Krank, Kopfweh, LastWeg, BleibtZurueck, WiederDa, ZumArzt, Verunglueckt, Gestorben, EssenAus, Angekommen, AufTier }

/// <summary>Was man dann tun kann.</summary>
public enum Marschwahl : byte { MehrZahlen, Verhandeln, Warten, Umweg, Hinueber, Weitergehen, OhneLast, AllePause, Zurueckbleiben, ZumArzt }

/// <param name="Wer">Um wen es geht, 0 um alle.</param>
/// <param name="Tage">Tage, die es kostet, soweit man es schon weiß.</param>
public readonly record struct Marschmeldung(DateOnly Tag, Marschereignis Was, int Wer = 0, int Tage = 0);
/// <summary>Der Leiter muss entscheiden. Leitet der Spieler, ist er es.</summary>
public sealed record Marschfrage(Marschereignis Was, int Wer, IReadOnlyList<Marschwahl> Wahlen);

/// <summary>Einer, der mitgeht.</summary>
public sealed class Marschierer
{
    public Mitglied M { get; }
    public int Nummer => M.Nummer;
    /// <summary>So viele Gehtage hat er hinter sich.</summary>
    public double Fort { get; internal set; }
    /// <summary>Er ist krank zurückgeblieben und kommt nach. Wer bei ihm bleibt, steht bei <see cref="Begleiter"/>.</summary>
    public bool Zurueck { get; internal set; }
    /// <summary>Nummer dessen, der bei ihm ist, 0 ist ein Träger.</summary>
    public int Begleiter { get; internal set; }
    /// <summary>Er bleibt bei einem Kranken.</summary>
    public bool Begleitet { get; internal set; }
    /// <summary>Er hat einen Kranken weggebracht oder verloren und geht der Gruppe nach.</summary>
    public bool GehtNach { get; internal set; }
    internal bool Hinab;
    /// <summary>Ernst krank oder verletzt und zum nächsten Arzt gebracht. Für ihn ist die Expedition vorbei.</summary>
    public bool Aufgegeben { get; internal set; }
    /// <summary>Er trägt nichts, bis es ihm besser geht.</summary>
    public bool OhneLast { get; internal set; }
    internal bool Gefragt;
    /// <summary>Geht er gerade mit der Gruppe?</summary>
    public bool Dabei => M.Lebt && !Zurueck && !Begleitet && !GehtNach && !Aufgegeben;
    public Marschierer(Mitglied m) { M = m; }
}

/// <summary>
/// Anmarsch und Rückmarsch Tag für Tag (P74, P78, P171, P184). Er läuft von selbst und hält nur an, wenn etwas passiert. Leitet der Spieler, wird er dann gefragt.
/// Die Körper laufen mit: Wer langsam geht, passt sich an, wer rennt, wird höhenkrank. Essen und Tage zählen mit. Was Träger und Reise kosten, rechnet das Leben zuhause.
/// </summary>
public sealed class Marsch
{
    public Marschregeln R { get; } public Leiterregeln L { get; } public Koerperregeln K { get; } public Gemuetsregeln G { get; }
    private readonly Bewegungsregeln _bw; private readonly IMarschwetter _wetter; private readonly Zufall _w; private readonly Beziehungen? _bez; private readonly double _mut;
    public Marschweg Weg { get; }
    /// <summary>Geht es heim? Dann ohne Pausen für die Höhe und ein Fünftel schneller (P184).</summary>
    public bool Heimwaerts { get; }
    public List<Marschierer> Leute { get; } = new();
    public int Leiter { get; }
    public DateOnly Beginn { get; } public DateOnly Heute { get; private set; }
    /// <summary>Gehtage samt allen Umwegen.</summary>
    public double Gehtage { get; private set; }
    /// <summary>Gehtage im Plan, danach richtet sich, wie hoch sie gerade sind.</summary>
    public double Geplant { get; }
    public double Fort { get; private set; }
    /// <summary>Alle Träger, auch die, die ein Tier führen.</summary>
    public int Traeger { get; private set; }
    /// <summary>Tragtiere, die gerade mitgehen (P349), und welche es hier oben sind.</summary>
    public int Tiere { get; private set; }
    public Tragtier Tier => Tiere > 0 ? R.Auf(Weg.Tier, Hoehe(Fort)) : Tragtier.Keins;
    /// <summary>So viele Verletzte sitzen auf einem Tier statt seiner Last.</summary>
    public int Reiten { get; private set; }
    /// <summary>Was Träger und Tiere bis heute gekostet haben, in M, mit den Tagen zu doppeltem Lohn.</summary>
    public double Lohn => (TagNr + DoppelterLohn) * (Traeger * R.TraegerAmTag + Tiere * R.TierAmTag(Weg.Tier));
    public double Rationen { get; private set; }
    /// <summary>Was unterwegs verloren ging, in kg.</summary>
    public double Verloren { get; private set; }
    /// <summary>Tage, an denen die Träger doppelten Lohn bekommen haben.</summary>
    public int DoppelterLohn { get; private set; }
    /// <summary>Wo Ruhetage geplant sind, in Gehtagen. Der Spieler darf sie jederzeit ändern.</summary>
    public List<double> Ruhetage { get; } = new();
    /// <summary>Tage, die sie zuerst noch warten und packen.</summary>
    public int Wartetage { get; private set; }
    public List<Marschmeldung> Meldungen { get; } = new(); public List<Koerpermeldung> Koerper { get; } = new();
    private readonly Queue<(Marschereignis Was, int Wer)> _offen = new(); private bool _gestern2; private Marschtag _heute; private bool _pause; private int _genommen;
    public bool Angekommen { get; private set; }
    public Action? TagVorbei { get; set; }

    /// <param name="gehtage">Aus <see cref="Marschregeln.Gehtage"/>, beim Rückmarsch aus <see cref="Leiterregeln.Rueckmarsch"/>.</param>
    /// <param name="ruhetage">So viele Pausen für die Höhe plant der Leiter, null nach seinem Charakter.</param>
    public Marsch(Marschregeln regeln, Leiterregeln leiten, Koerperregeln koerper, Gemuetsregeln gemuet, Bewegungsregeln bewegung, IMarschwetter wetter, Marschweg weg, IEnumerable<Mitglied> leute, int leiter, DateOnly beginn, double gehtage, int traeger, double rationen, Zufall wurf, bool heimwaerts = false, int wartetage = 0, int? ruhetage = null, double mutMachen = 1, Beziehungen? beziehungen = null, int tiere = 0, int reiten = 0)
    {
        if (tiere > 0 && weg.Tier == Tragtier.Keins) throw new ArgumentException("Hier gibt es keine Tragtiere", nameof(tiere)); (Tiere, Reiten) = (Math.Min(tiere, traeger), Math.Min(tiere, reiten)); R = regeln; L = leiten; K = koerper; G = gemuet; _bw = bewegung; _wetter = wetter; Weg = weg; Leiter = leiter; Beginn = Heute = beginn; Gehtage = Geplant = gehtage; Traeger = traeger; Rationen = rationen; _w = wurf; Heimwaerts = heimwaerts; Wartetage = wartetage; _mut = mutMachen; _bez = beziehungen; Leute.AddRange(leute.Select(l => new Marschierer(l))); beziehungen?.Verbinde(Leute.Select(l => l.M).ToArray());
        if (!heimwaerts) SetzeRuhetage(ruhetage ?? regeln.Ruhetage(weg, Expeditionsplaner.Charakter(Jetzt(Chef))));
        if (Gehtage <= 0 && Wartetage <= 0) Angekommen = true;
    }
    /// <summary>Verteilt die Pausen gleichmäßig auf das Stück über 3.000 m, unten braucht sie niemand.</summary>
    public void SetzeRuhetage(int zahl) { Ruhetage.Clear(); double ab = Math.Max(Fort, Weg.Hoehe <= Weg.StartHoehe ? 0 : Math.Clamp((3000 - Weg.StartHoehe) / (Weg.Hoehe - Weg.StartHoehe), 0, 1) * Geplant), bis = Math.Max(ab, Geplant); for (int i = 0; i < zahl; i++) Ruhetage.Add(ab + (bis - ab) * (i + 1) / (zahl + 1)); }
    /// <summary>Ob die Gruppe morgen zwei Etappen gehen kann: höchstens jeden zweiten Tag, nur unter 4.000 m und nur, wenn der Weg noch so lang ist (P171).</summary>
    public Zweietappen ZweiEtappen => Wartetage > 0 || Gehtage - Fort < 2 ? Zweietappen.ZuKurz : _gestern2 ? Zweietappen.Gestern : Hoehe(Fort + 2) >= R.ZweiEtappenUnter ? Zweietappen.ZuHoch : Zweietappen.Geht;

    // ---- Nachsehen ----------------------------------------------------------------------------------------------------------------------------------

    public Marschierer Von(int nummer) => Leute.First(l => l.Nummer == nummer);
    private Marschierer Chef => Leute.First(l => l.Nummer == Leiter) is { M.Lebt: true, Aufgegeben: false } c ? c : Leute.Where(l => l.M.Lebt && !l.Aufgegeben).DefaultIfEmpty(Leute[0]).MaxBy(l => l.M.Koerper.Koennen(Faehigkeit.Fuehrung))!;
    private Person Jetzt(Marschierer x) => x.M.Jetzt(Heute.ToDateTime(new TimeOnly(7, 0)));
    public int TagNr => Heute.DayNumber - Beginn.DayNumber;
    public IEnumerable<Marschierer> Gruppe => Leute.Where(l => l.Dabei);
    /// <summary>Auf dieser Höhe schlafen sie nach so vielen Gehtagen. ANNAHME: Der Weg steigt gleichmäßig, Täler dazwischen kennt die Liste der Wege nicht.</summary>
    public double Hoehe(double fort) { double t = Gehtage <= 0 ? 1 : Math.Clamp(fort / Gehtage, 0, 1); return Heimwaerts ? Weg.Hoehe + (Weg.StartHoehe - Weg.Hoehe) * t : Weg.StartHoehe + (Weg.Hoehe - Weg.StartHoehe) * t; }
    /// <summary>So viele Tage sind sie hinter dem Plan.</summary>
    public double Verspaetung => TagNr - (Fort + _genommen);
    /// <summary>Wann sie nach jetzigem Stand ankommen.</summary>
    public DateOnly Ankunft => Heute.AddDays(Wartetage + (int)Math.Ceiling(Math.Max(0, Gehtage - Fort)) + Ruhetage.Count(r => r >= Fort));
    /// <summary>Reicht das Essen bis zum Ende?</summary>
    public bool EssenReicht => Rationen >= Leute.Count(l => l.M.Lebt && !l.Aufgegeben) * (Ankunft.DayNumber - Heute.DayNumber);
    private bool Kopfweh(Marschierer x) => x.M.Koerper.Hoehenkrankheit >= L.NichtHoeherAb;
    private bool Ernst(Marschierer x) => Koerperregeln.HatOedem(x.M.Koerper) || x.M.Koerper.Hoehenkrankheit >= 72 || Koerperregeln.Schlimmste(x.M.Koerper) >= Stufe.Schwer;

    /// <summary>Was der Leiter heute vorhat (P171). Gewürfelt wird dabei nichts.</summary>
    public Marschtag Vorschlag()
    {
        if (Wartetage > 0) return Marschtag.Ruhen; var g = Gruppe.ToArray(); if (g.Length == 0) return Marschtag.Ruhen; var chef = Jetzt(Chef); bool starr = chef.Wesen.Hat(Wesen.Starr), krank = g.Any(Kopfweh), ernst = g.Any(x => x.M.Koerper.Hoehenkrankheit >= 46);
        if (!Heimwaerts && (ernst || krank && !starr)) return Marschtag.Ruhen;                  // ein Ruhetag mehr, bis es weg ist
        // ANNAHME: Gut angepasst heißt, dass alle schon so hoch angepasst sind, wie sie gerade schlafen
        bool fit = g.All(x => x.M.Koerper.Hoehenkrankheit <= 0 && x.M.Koerper.Energie >= 60 && Koerperregeln.Schlimmste(x.M.Koerper) <= Stufe.Leicht && x.M.Koerper.Anpassung >= Hoehe(Fort)), spaet = Verspaetung >= R.SpaetAb;
        if (Ruhetage.Any(r => r <= Fort) && (starr || !fit && !(spaet && !krank))) return Marschtag.Ruhen;
        bool eilt = (spaet || !EssenReicht) && !starr && !_gestern2 && !krank && Hoehe(Fort + 2) < R.ZweiEtappenUnter && Gehtage - Fort >= 2 && g.All(x => x.M.Koerper.Energie >= 60); return eilt ? Marschtag.ZweiEtappen : Marschtag.Gehen;
    }

    /// <summary>Die offene Frage an den Spieler, wenn er leitet.</summary>
    public Marschfrage? Frage => _offen.Count == 0 || !Chef.M.Spieler ? null : Als(_offen.Peek());
    private static Marschfrage Als((Marschereignis Was, int Wer) x) => new(x.Was, x.Wer, x.Was switch
    {
        Marschereignis.Streik => new[] { Marschwahl.MehrZahlen, Marschwahl.Verhandeln, Marschwahl.Warten }, Marschereignis.WegKaputt => new[] { Marschwahl.Umweg, Marschwahl.Hinueber }, Marschereignis.SturmAmPass => new[] { Marschwahl.Warten, Marschwahl.Weitergehen },
        Marschereignis.ZumArzt => new[] { Marschwahl.ZumArzt, Marschwahl.AllePause }, _ => new[] { Marschwahl.OhneLast, Marschwahl.AllePause, Marschwahl.Zurueckbleiben },
    });

    // ---- Ein Tag ------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Ein Tag unterwegs. Passiert etwas, worüber der Spieler entscheiden muss, steht es danach in <see cref="Frage"/>, und der Tag geht mit <see cref="Antworte"/> weiter.
    /// </summary>
    /// <param name="wahl">Was die Gruppe heute tut, null nimmt den Vorschlag des Leiters.</param>
    public void Tag(Marschtag? wahl = null)
    {
        if (Angekommen) return; if (_offen.Count > 0) throw new InvalidOperationException("Erst die offene Frage beantworten"); _heute = Wartetage > 0 ? Marschtag.Ruhen : wahl ?? Vorschlag(); _pause = false; if (_heute == Marschtag.ZweiEtappen && (_gestern2 || Hoehe(Fort + 2) >= R.ZweiEtappenUnter)) _heute = Marschtag.Gehen;
        double rest = Gehtage - Fort - (_heute == Marschtag.ZweiEtappen ? 2 : 1); bool sturm = _wetter.Wetter(Heute) == Phase.Sturm;
        if (_heute != Marschtag.Ruhen)
        {
            if (_w.Random() < R.Streik(Traeger, Weg.Unruhig, rest)) Offen(Marschereignis.Streik); if (_w.Random() < R.WegKaputt(_wetter.Regenzeit(Heute))) { if (Tiere > 0) Tu((Marschereignis.WegKaputt, 0), Marschwahl.Umweg, false); else Offen(Marschereignis.WegKaputt); }
            if (_w.Random() < R.LastWeg(Traeger)) { Verloren += R.LastWegKg; Melde(Marschereignis.LastWeg); } if (sturm && Hoehe(Fort + 1) > R.PassUeber) Offen(Marschereignis.SturmAmPass);
        }
        foreach (var x in Gruppe.ToArray()) Sieh(x); Weiter();
    }
    private void Offen(Marschereignis was, int wer = 0) { _offen.Enqueue((was, wer)); Melde(was, wer); }
    private void Melde(Marschereignis was, int wer = 0, int tage = 0) => Meldungen.Add(new(Heute, was, wer, tage));
    /// <summary>Wer krank ist: Bei etwas Leichtem geht er ohne Last weiter. Mit Kopfweh hilft nur Pause, das macht der Plan. Ernst Kranke kommen zum Arzt, wenn es hinaufgeht.</summary>
    private void Sieh(Marschierer x)
    {
        var k = x.M.Koerper; var s = Stufe.Keine; double heilt = 0; foreach (var l in k.Leiden) if (l.Art is not (Zustandsart.Hunger or Zustandsart.Durst or Zustandsart.Panik)) { if (l.Stufe > s) s = l.Stufe; heilt = Math.Max(heilt, l.Rest * l.Heiltage); }
        if (Kopfweh(x)) { if (!x.Gefragt) { x.Gefragt = true; Melde(Marschereignis.Kopfweh, x.Nummer); } if (Heimwaerts || !Ernst(x)) return; } else if (s == Stufe.Keine) { x.Gefragt = false; x.OhneLast = false; return; }
        if (Heimwaerts) { x.OhneLast = true; return; } if (Ernst(x)) { if (x.Nummer != Chef.Nummer) Offen(Marschereignis.ZumArzt, x.Nummer); return; } if (x.Gefragt) return; x.Gefragt = true;
        if (s == Stufe.Leicht || heilt < R.LangeKrankAb) { if (Chef.M.Spieler && x.Nummer != Leiter) Offen(Marschereignis.Krank, x.Nummer); else { x.OhneLast = true; Melde(Marschereignis.Krank, x.Nummer); } } else Offen(Marschereignis.Krank, x.Nummer);
    }
    private void Weiter() { while (_offen.Count > 0) { if (Chef.M.Spieler) return; var q = _offen.Peek(); Tu(q, Entscheide(q)); } Laufe(); }
    /// <summary>Der Spieler leitet und hat entschieden.</summary>
    public void Antworte(Marschwahl wahl) { var f = Frage ?? throw new InvalidOperationException("Es ist keine Frage offen"); if (!f.Wahlen.Contains(wahl)) throw new ArgumentException("Das geht hier nicht: " + wahl, nameof(wahl)); Tu(_offen.Peek(), wahl); Weiter(); }

    /// <summary>Wie ein anderer Leiter entscheidet: Er verhandelt, geht den Umweg, wartet im Sturm und lässt nur zurück, wer länger krank ist. Eilt es, zahlt er. Waghalsige gehen über die kaputte Stelle, wenn sie spät dran sind, und durch den Sturm.</summary>
    private Marschwahl Entscheide((Marschereignis Was, int Wer) x)
    {
        var chef = Jetzt(Chef); bool wagt = chef.Wesen.Hat(Wesen.Waghalsig), eilt = Verspaetung >= R.SpaetAb || !EssenReicht;
        return x.Was switch { Marschereignis.Streik => eilt ? Marschwahl.MehrZahlen : Marschwahl.Verhandeln, Marschereignis.WegKaputt => wagt && eilt ? Marschwahl.Hinueber : Marschwahl.Umweg, Marschereignis.SturmAmPass => wagt ? Marschwahl.Weitergehen : Marschwahl.Warten, Marschereignis.ZumArzt => Marschwahl.ZumArzt, _ => x.Wer == Chef.Nummer ? Marschwahl.AllePause : Marschwahl.Zurueckbleiben };
    }
    /// <param name="gefragt">Nein, wenn es nichts zu entscheiden gab: Tiere kommen nie über eine kaputte Stelle, sie nehmen immer den Umweg (P349).</param>
    private void Tu((Marschereignis Was, int Wer) q, Marschwahl w, bool gefragt = true)
    {
        if (gefragt) _offen.Dequeue(); var x = q.Wer == 0 ? null : Von(q.Wer);
        switch (w)
        {
            case Marschwahl.MehrZahlen: DoppelterLohn++; break;
            case Marschwahl.Verhandeln: if (_w.Random() >= R.Verhandeln * Chef.M.Koerper.Koennen(Faehigkeit.Fuehrung)) _pause = true; break;
            case Marschwahl.Warten: case Marschwahl.AllePause: _pause = true; break;
            case Marschwahl.Umweg: { int t = R.UmwegTage[(int)_w.RandInt(0, R.UmwegTage.Length - 1)]; Gehtage += t; Meldungen.Add(new(Heute, Marschereignis.WegKaputt, 0, t)); break; }
            case Marschwahl.Hinueber: foreach (var y in Gruppe.ToArray()) Hinueber(y); break;
            case Marschwahl.OhneLast: x!.OhneLast = true; break;
            case Marschwahl.Zurueckbleiben: Lass(x!, false); break;
            case Marschwahl.ZumArzt: Lass(x!, true); break;
        }
    }
    /// <summary>Riskant über die kaputte Stelle, eine Kletterstelle mit Wert 4. ANNAHME: Sie gehen am Seil, gehaltene Stürze gehen aus wie mit dem Seil dieses Jahres.</summary>
    private void Hinueber(Marschierer x)
    {
        if (_w.Random() >= _bw.Sturz(x.M.Koerper.Koennen(Faehigkeit.Fels) - R.WegWert)) return; var seil = Ausstattung.Beste(Gruppe.Select(l => l.M.Geher).ToArray(), Teil.Seil)?.Werte.Sturz ?? Array.Empty<double>(); double z = _w.Random(); var f = Unfallfolge.Schwer;
        if (seil.Length == 4) { f = Unfallfolge.Tot; for (int i = 0; i < 4; i++) { if (z < seil[i]) { f = (Unfallfolge)i; break; } z -= seil[i]; } } if (f == Unfallfolge.Heil) return; K.Verunglueckt(x.M.Koerper, new Unfall(Unfallursache.Sturz, f, 10, seil.Length == 4), _w, Koerper); Melde(x.M.Lebt ? Marschereignis.Verunglueckt : Marschereignis.Gestorben, x.Nummer); if (!x.M.Lebt) Trauer(x);
    }
    /// <summary>Er bleibt zurück und kommt nach, oder er wird zum nächsten Arzt gebracht. Allein bleibt er nie (P171). ANNAHME: Gibt es Träger, geht einer von ihnen mit, sonst einer aus der Gruppe.</summary>
    private void Lass(Marschierer x, bool arzt)
    {
        var mit = Traeger > 0 ? null : Gruppe.Where(o => o != x && o != Chef).MaxBy(o => o.M.Naehe(x.Nummer)); if (Traeger > 0) { Traeger--; if (arzt && Tiere > 0) { Tiere--; Melde(Marschereignis.AufTier, x.Nummer); } } else if (mit is null) { _pause = true; return; }          // ohne Begleiter warten alle
        x.Begleiter = mit?.Nummer ?? 0; x.Fort = Fort; if (mit is not null) { mit.Fort = Fort; (mit.Begleitet, mit.GehtNach, mit.Hinab) = (!arzt, arzt, arzt); _bez?.Trage(new Beziehungsfolge(Heute, mit.Nummer, x.Nummer, Folgeart.Geholfen)); }
        x.Aufgegeben = arzt; x.Zurueck = !arzt; Melde(arzt ? Marschereignis.ZumArzt : Marschereignis.BleibtZurueck, x.Nummer);
    }
    private void Trauer(Marschierer x) { foreach (var o in Leute) if (o != x && o.M.Lebt) G.Erlebt(o.M.Koerper, o.M.Gemuet, o.M.Wesen, Erlebnis.TodGehoert, Heute.ToDateTime(new TimeOnly(18, 0)), _w, naehe: o.M.Naehe(x.Nummer), sicher: true); }

    private void Laufe()
    {
        var g = Gruppe.ToArray(); int etappen = _pause || _heute == Marschtag.Ruhen ? 0 : _heute == Marschtag.ZweiEtappen ? 2 : 1; if (etappen == 2) DoppelterLohn++; double vor = Fort;
        if (Wartetage > 0) Wartetage--; else if (etappen == 0) { int i = _pause ? -1 : Ruhetage.FindIndex(r => r <= Fort); if (i >= 0) { Ruhetage.RemoveAt(i); _genommen++; } } else { Fort = Math.Min(Gehtage, Fort + etappen); if (Ruhetage.FindIndex(r => r <= vor) is >= 0 and var weg) Ruhetage.RemoveAt(weg); }
        int esser = Leute.Count(l => l.M.Lebt && !l.Aufgegeben); double satt = esser == 0 ? 1 : Math.Clamp(Rationen / esser, 0, 1); if (satt < 1 && Rationen > 0) Melde(Marschereignis.EssenAus); Rationen = Math.Max(0, Rationen - esser);
        foreach (var x in g) EinTag(x, vor, Fort, etappen, satt, g.Length);
        foreach (var x in Leute) if (x.Zurueck && x.M.Lebt) Nach(x, satt); else if (x.GehtNach && x.M.Lebt) Hinterher(x, satt);
        Reden(g); _gestern2 = etappen == 2; Heute = Heute.AddDays(1); if (Fort >= Gehtage - 1e-9 && Wartetage <= 0) { Angekommen = true; Melde(Marschereignis.Angekommen); } if (!Leute.Any(l => l.M.Lebt && !l.Aufgegeben)) Angekommen = true; TagVorbei?.Invoke();
    }
    /// <summary>ANNAHME: Wer nachkommt, geht unter 4.000 m anderthalb Etappen am Tag, denn er trägt wenig und kennt den Weg der Gruppe.</summary>
    private double Schnell(double fort) => Hoehe(fort + 2) < R.ZweiEtappenUnter ? 1.5 : 1;
    private void Hinterher(Marschierer x, double satt)
    {
        double vor = x.Fort; if (x.Hinab) { x.Fort = Math.Max(0, vor - 1); x.Hinab = x.Fort > 0; } else x.Fort = Math.Min(Gehtage, vor + Schnell(vor)); EinTag(x, vor, x.Fort, 1, satt, 2); if (x.M.Lebt && !x.Hinab && x.Fort >= Fort - 1e-9) { x.GehtNach = false; Melde(Marschereignis.WiederDa, x.Nummer); }
    }

    private void EinTag(Marschierer x, double von, double bis, int etappen, double satt, int leute)
    {
        var k = x.M.Koerper; double a = Hoehe(von), b = Hoehe(bis);
        if (etappen > 0) for (int i = 0; i < etappen; i++) K.Bewege(k, new Stueck { Kletterer = x.Nummer, Tag = Heute, Uhr = 8 + i * R.GehenStunden * .7, Stunden = R.GehenStunden, FeldVon = 0, FeldBis = 0, HoeheVon = a, HoeheBis = b, Art = Stueckart.Gehen, Schnee = Schneestufe.Keiner, LastAnteil = x.OhneLast ? 0 : R.Last }, _wetter.Luft((a + b) / 2, Heute, 12), _w, Koerper);
        var platz = new Rastplatz(Platzart.Basislager); double ruhe = Math.Clamp(15 - etappen * R.GehenStunden, 0, 8); if (ruhe > 0) K.Raste(k, ruhe, platz, _wetter.Luft(b, Heute, 12), _w, Koerper); K.Schlafe(k, 9, platz, _wetter.Luft(b, Heute, 2), _w, Koerper);
        if (satt < 1) satt = Math.Min(1, satt + K.FindetEssen(k, b, Heute.Month is 12 or <= 2)); K.Tagesende(k, new Tageslage(Heute, b, Aufenthalt.Anmarsch, Rationen: satt), _w, Koerper); G.Tag(k, x.M.Gemuet, x.M.Wesen, false, false, leute, etappen == 0);
        if (!x.M.Lebt) { Melde(Marschereignis.Gestorben, x.Nummer); Trauer(x); }
    }
    /// <summary>Der Kranke ruht, bis er gesund ist, und geht dann nach. Die Gruppe wartet nicht.</summary>
    private void Nach(Marschierer x, double satt)
    {
        var mit = x.Begleiter == 0 ? null : Von(x.Begleiter); bool gesund = x.M.Koerper.Hoehenkrankheit < 10 && Koerperregeln.Schlimmste(x.M.Koerper) <= Stufe.Leicht && x.M.Koerper.Energie >= 50; double vor = x.Fort; if (gesund) x.Fort = Math.Min(Gehtage, vor + Schnell(vor)); int et = gesund ? 1 : 0;
        EinTag(x, vor, x.Fort, et, satt, 2); if (mit is not null) { EinTag(mit, vor, x.Fort, et, satt, 2); mit.Fort = x.Fort; }
        if (!x.M.Lebt) { x.Zurueck = false; if (mit is not null) (mit.Begleitet, mit.GehtNach) = (false, true); } else if (gesund && x.Fort >= Fort - 1e-9) { x.Zurueck = x.Gefragt = x.OhneLast = false; if (mit is not null) mit.Begleitet = false; else Traeger++; Melde(Marschereignis.WiederDa, x.Nummer); }
    }
    /// <summary>So viele Tage braucht einer noch bis ins Basislager, der bei der Ankunft fehlt.</summary>
    public int FehltNoch(Marschierer x) => x.Dabei ? 0 : (int)Math.Ceiling(Gehtage - x.Fort + (x.Hinab ? 2 * x.Fort : 0) + (x.Zurueck ? Math.Max(x.M.Koerper.Hoehenkrankheit / 20, x.M.Koerper.Leiden.Where(l => l.Stufe >= Stufe.Mittel).Select(l => l.Rest * l.Heiltage).DefaultIfEmpty(0).Max()) : 0));

    /// <summary>Abends redet der Leiter wie im Basislager mit denen, die es brauchen (P175).</summary>
    private void Reden(Marschierer[] g)
    {
        var c = Chef; if (!c.Dabei || _bez is null) return; var andere = g.Where(x => x != c && x.M.Lebt).ToArray(); if (andere.Length == 0) return;
        foreach (var q in L.MitWemReden(Jetzt(c), andere.Select(Jetzt).ToArray(), Array.Empty<(Person, Person, double)>(), n => _geredet.TryGetValue(n, out int t) ? t : null, TagNr, _w)) { _geredet[q.Wer] = TagNr; if (q.Art == Gespraechsart.MutMachen) Von(q.Wer).M.Koerper.Verfassung += _mut; else _bez.Trage(new Beziehungsfolge(Heute, q.Wer, c.Nummer, Folgeart.Geredet)); }
    }
    private readonly Dictionary<int, int> _geredet = new();

    /// <summary>Läuft, bis etwas passiert, der Spieler gefragt wird oder sie da sind (P171). Gibt, was in dieser Zeit passiert ist.</summary>
    public IReadOnlyList<Marschmeldung> BisEtwasPassiert(int hoechstens = 200) { int n = Meldungen.Count; while (!Angekommen && _offen.Count == 0 && Meldungen.Count == n && hoechstens-- > 0) Tag(); return Meldungen.Skip(n).ToArray(); }

    // ---- Spielstand ---------------------------------------------------------------------------------------------------------------------------------

    public JsonObject Speichern(Func<Mitglied, JsonObject> mitglied) => new()
    {
        ["weg"] = JsonSerializer.SerializeToNode(Weg), ["heim"] = Heimwaerts, ["leiter"] = Leiter, ["tage"] = new JsonArray(Beginn.DayNumber, Heute.DayNumber), ["zahlen"] = new JsonArray(Gehtage, Geplant, Fort, Rationen, Verloren), ["ganze"] = new JsonArray(Traeger, DoppelterLohn, Wartetage, _genommen, (int)_heute, Tiere, Reiten), ["ja"] = new JsonArray(_gestern2, _pause, Angekommen),
        ["ruhe"] = new JsonArray(Ruhetage.Select(r => (JsonNode?)r).ToArray()), ["offen"] = new JsonArray(_offen.Select(q => (JsonNode?)new JsonArray((int)q.Was, q.Wer)).ToArray()), ["geredet"] = new JsonArray(_geredet.Select(q => (JsonNode?)new JsonArray(q.Key, q.Value)).ToArray()),
        ["leute"] = new JsonArray(Leute.Select(x => (JsonNode?)new JsonObject { ["m"] = mitglied(x.M), ["fort"] = x.Fort, ["mit"] = x.Begleiter, ["ja"] = new JsonArray(x.Zurueck, x.Begleitet, x.Aufgegeben, x.OhneLast, x.Gefragt, x.GehtNach, x.Hinab) }).ToArray()),
    };
    public static Marsch Laden(JsonObject o, Marschregeln regeln, Leiterregeln leiten, Koerperregeln koerper, Gemuetsregeln gemuet, Bewegungsregeln bewegung, IMarschwetter wetter, Zufall wurf, Func<JsonObject, Mitglied> mitglied, double mutMachen = 1, Beziehungen? beziehungen = null)
    {
        static T L<T>(JsonNode? n) => n.Deserialize<T>()!; var z = L<double[]>(o["zahlen"]); var i = L<int[]>(o["ganze"]); var j = L<bool[]>(o["ja"]); var t = L<int[]>(o["tage"]); var l = o["leute"]!.AsArray().Select(x => (O: x!.AsObject(), M: mitglied(x["m"]!.AsObject()))).ToArray();
        var m = new Marsch(regeln, leiten, koerper, gemuet, bewegung, wetter, L<Marschweg>(o["weg"]), l.Select(x => x.M), L<int>(o["leiter"]), DateOnly.FromDayNumber(t[0]), z[1], i[0], z[3], wurf, L<bool>(o["heim"]), i[2], 0, mutMachen, beziehungen, i.Length > 5 ? i[5] : 0, i.Length > 6 ? i[6] : 0) { Gehtage = z[0], Fort = z[2], Verloren = z[4], DoppelterLohn = i[1], Heute = DateOnly.FromDayNumber(t[1]), Angekommen = j[2], _genommen = i[3], _heute = (Marschtag)i[4], _gestern2 = j[0], _pause = j[1] };
        m.Ruhetage.Clear(); m.Ruhetage.AddRange(L<double[]>(o["ruhe"])); foreach (var q in o["offen"]!.AsArray()) { var a = L<int[]>(q); m._offen.Enqueue(((Marschereignis)a[0], a[1])); } foreach (var q in o["geredet"]!.AsArray()) { var a = L<int[]>(q); m._geredet[a[0]] = a[1]; }
        for (int n = 0; n < l.Length; n++) { var x = m.Leute[n]; var b = L<bool[]>(l[n].O["ja"]); (x.Fort, x.Begleiter, x.Zurueck, x.Begleitet, x.Aufgegeben, x.OhneLast, x.Gefragt, x.GehtNach, x.Hinab) = (L<double>(l[n].O["fort"]), L<int>(l[n].O["mit"]), b[0], b[1], b[2], b[3], b[4], b[5], b[6]); } return m;
    }
}
