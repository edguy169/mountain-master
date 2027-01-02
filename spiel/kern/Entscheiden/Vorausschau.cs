using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Entscheiden;

/// <summary>Wie sie eine Stelle angehen würden und was dabei zu erwarten ist, je Person in der Reihenfolge der Gruppe.</summary>
/// <param name="Schlimm">Chance, dort schwer verletzt zu werden oder zu sterben.</param>
/// <param name="Sturz">Davon der eigene Sturz, das Höchste aller Leute.</param>
/// <param name="Draussen">Davon was von außen kommt, das Höchste aller Leute.</param>
/// <param name="Energie">Was es jeden kostet.</param>
/// <param name="Summe">Können minus Schwere, null wo er es nicht selbst klettern muss.</param>
public sealed record Stellenblick(Vorgehen Wie, bool Abseilen, double Stunden, double Fehlversuche, double[] Schlimm, double Sturz, double Draussen, double[] Energie, double?[] Summe)
{
    /// <summary>Was dem droht, für den es dort am gefährlichsten ist, nach Ursache.</summary>
    public Bedrohung Droht { get; init; }
}

/// <summary>Alles bis zum nächsten Platz auf der Linie.</summary>
/// <param name="Bis">Nummer der Stelle dahinter.</param>
/// <param name="Bergwetter">Das schlimmste Wetter, das er bis dahin erwartet.</param>
public sealed record Stueckblick(Technik Technik, int Von, int Bis, double Stunden, DateTime Ankunft, double[] Schlimm, double Sturz, double Draussen, double[] Energie, double?[] Summe, Bergwetter Wetter, bool ImDunkeln, int Hakenstellen, bool HaengtSofort = false);

/// <summary>Was eine ganze Strecke kostet, je Stelle: Stunden und Energie je Person, gerechnet bei dem Wetter, mit dem sie geplant haben.</summary>
public sealed class Streckenplan
{
    public required Weg Weg { get; init; }
    /// <summary>Nummern der Leute, für die er gilt, in der Reihenfolge von <see cref="EnergieAb"/>.</summary>
    public required int[] Wer { get; init; }
    /// <summary>Stunden von dieser Stelle bis zum Ende.</summary>
    public required double[] StundenAb { get; init; }
    public required double[][] EnergieAb { get; init; }
    public double Stunden => StundenAb[0];
    /// <summary>Was ihn das Stück zwischen zwei Stellen kostet.</summary>
    public double Energie(int nummer, int von, int bis) { int k = Array.IndexOf(Wer, nummer); return k < 0 || von >= bis ? 0 : EnergieAb[von][k] - EnergieAb[Math.Min(bis, EnergieAb.Length - 1)][k]; }
}

/// <summary>
/// Rechnet für eine Gruppe voraus, was wäre, wenn (P170, Schritt 2 und 3). Es gelten die normalen Regeln der Bewegung und der Gefahren, aber nur mit dem, was die Leute wissen (P168). Hier wird nie gewürfelt und nichts verändert.
/// </summary>
public sealed class Vorausschau
{
    public Unterwegs U { get; }
    public Koerperregeln K { get; }
    public Lagerregeln L { get; }
    private readonly Gelaende _g;
    private readonly Wetter _wetter;
    private readonly string _zone;
    private readonly Entscheidungsregeln _r;

    public Vorausschau(Unterwegs unterwegs, Koerperregeln koerper, Lagerregeln lager, Entscheidungsregeln r)
    {
        U = unterwegs; K = koerper; L = lager; _g = unterwegs.Rechnung.G; _wetter = unterwegs.Welt.Wetter; _zone = unterwegs.Welt.Zone;
        _r = r;
    }
    /// <summary>
    /// So viel Sturzgefahr nehmen sie an einer Stelle hin, um schneller zu sein. Unten nur das, was keiner spürt. Ganz oben ist Zeit die größere Gefahr, dort klettert man leichte Stellen frei hinunter, statt jede Seillänge abzuseilen oder zu sichern.
    /// ANNAHME: Von 7.000 bis 8.000 m steigt es gleichmäßig (EICHEN-C, Zahl in entscheiden_am_berg.json).
    /// </summary>
    internal const double HakenAbChance = .5;
    internal static double SpuertAb(Entscheidungsregeln r, double hoehe) => r.UntenHingenommen + (r.ObenHingenommen - r.UntenHingenommen) * Math.Clamp((hoehe - 7000) / 1000, 0, 1);

    internal static DateTime Wann(DateOnly tag, double uhr) => tag.ToDateTime(TimeOnly.MinValue).AddHours(uhr);
    internal static (DateOnly, double) Zeit(DateTime t) => (DateOnly.FromDateTime(t), t.TimeOfDay.TotalHours);
    public Wetterlage Lage(int feld, DateTime t) { var (d, h) = Zeit(t); return U.Rechnung.V.Um(feld, d, h); }

    /// <summary>Das Wetter, so grob wie es beim Entscheiden zählt. Regen zählt wie Schneefall (Annahme).</summary>
    public static Bergwetter Grob(Wetterlage w) => w.Gewitter ? Bergwetter.Gewitter : w.Sturm ? Bergwetter.Sturm : w.Niederschlag ? w.Wind >= Windstufe.Kraeftig ? Bergwetter.WindSchnee : Bergwetter.Schnee : w.Nebel ? w.Wind >= Windstufe.Kraeftig ? Bergwetter.WindNebel : Bergwetter.Nebel : w.Wind >= Windstufe.Kraeftig ? Bergwetter.Wind : Bergwetter.Gut;
    private static readonly int[] Schlimmer = { 0, 1, 3, 4, 5, 2, 6, 4 };
    private static Bergwetter Schlimmeres(Bergwetter a, Bergwetter b) => Schlimmer[(int)a] >= Schlimmer[(int)b] ? a : b;

    /// <summary>Wann es an diesem Tag hell und wieder dunkel wird.</summary>
    public (DateTime Von, DateTime Bis) Hell(DateTime tag)
    {
        var d = DateOnly.FromDateTime(tag); if (_hellTag != d) { _hell = _wetter.Hell(_zone, d); _hellTag = d; }
        return _hell is var (von, bis) ? (tag.Date.AddHours(von), tag.Date.AddHours(Math.Min(bis, 23.99))) : (tag.Date.AddHours(12), tag.Date.AddHours(12));
    }
    private DateOnly _hellTag; private (double, double)? _hell;

    /// <summary>
    /// Das schlimmste Wetter, mit dem sie bis dahin rechnen. Einen Umschwung merkt der Beste ein paar Stunden vorher, danach glauben sie, dass es so bleibt.
    /// </summary>
    public Bergwetter Erwartet(int feld, DateTime jetzt, DateTime bis, double merktStunden)
    {
        var w = Grob(Lage(feld, jetzt)); var weit = jetzt.AddHours(merktStunden); if (bis < weit) weit = bis;
        for (var t = jetzt.Date.AddHours(Math.Floor(jetzt.TimeOfDay.TotalHours / 8) * 8 + 8); t <= weit; t = t.AddHours(8)) w = Schlimmeres(w, Grob(Lage(feld, t.AddMinutes(1))));
        return w;
    }
    /// <summary>Wie schlimm ihm die Kälte zusetzt, wenn er so lange dort ist oder geht.</summary>
    public Kaeltefolge KaltNach(Mitglied l, int feld, DateTime jetzt, double stunden, Kaelteort ort, double merkt, Rastplatz? platz = null) => K.KaltNach(l.Koerper, stunden, ort, h => { var (d, u) = Zeit(jetzt.AddHours(h)); return U.Welt.Luft(feld, d, u); }, merkt, l.Koerper.Flasche, platz);
    public double MerktStunden(IReadOnlyList<Mitglied> leute) => U.Welt.Vorhersage.MerktUmschwungStunden(leute.Max(l => l.Koerper.Koennen(Faehigkeit.Risiko)));

    // ---- Schlafen ------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Dürfen sie an dieses Fixseil (P180)? Gefüllt von den anderen Teams, ohne Angabe darf jeder. Ändert sich eine Antwort, <see cref="Vergiss"/> aufrufen.</summary>
    public Func<IReadOnlyList<Mitglied>, Stelle, bool>? DarfAnsSeil { get; set; }
    /// <summary>Steht hier ein fremdes Zelt, in dem sie schlafen dürfen (P180)?</summary>
    public Func<IReadOnlyList<Mitglied>, int, bool>? FremdesZelt { get; set; }
    /// <summary>Hier hat schon jemand für die Nacht in der Wand zwei Bohrhaken gesetzt. Sie bleiben stecken und helfen allen danach (P123).</summary>
    internal HashSet<int> Staende { get; } = new();
    /// <summary>So viele Bohrhaken braucht das Bett in der Wand hier, 0, wo gewöhnliche Haken halten.</summary>
    internal int Bettbohrhaken(int feld, Unterkunft was) { if (was is Unterkunft.Haengematte or Unterkunft.Portaledge or Unterkunft.PortaledgeSturm) foreach (var b in L.Moeglich(U.Rechnung, feld, 0, Staende.Contains(feld))) if (b.Was == was) return b.Bohrhaken; return 0; }
    /// <summary>Haben andere in dieser Hütte schon alle Plätze (P169)? Dann bleibt der Boden.</summary>
    public Func<IReadOnlyList<Mitglied>, int, DateTime, bool>? HuetteVoll { get; set; }

    /// <summary>Wo und wie sie an diesem Feld die Nacht verbringen könnten, das Beste, wofür sie etwas dabeihaben.</summary>
    public (Unterkunft Was, Rastplatz[] Plaetze, double Baustunden, bool Nass) Nachtlager(IReadOnlyList<Mitglied> leute, int feld, bool zelt, DateTime jetzt)
    {
        zelt |= FremdesZelt?.Invoke(leute, feld) == true;
        var w = Lage(feld, jetzt); int n = leute.Count; var platz = new Rastplatz[n]; var a = leute[0].Geher.Ausstattung; bool huette = false;
        foreach (int o in _g.OrteAmFeld(feld)) if (_g.Orte[o].Art == "huette" && U.Welt.Jahr.Steht(o)) huette = true;
        var b = new Bauplatz(Unterkunft.Huette, 0);
        if (!huette)
        {
            var (d, h) = Zeit(jetzt); string? wand = a["schlafplatz"]?.Modell.Id; bool gefunden = false;
            foreach (var x in L.Moeglich(U.Rechnung, feld, U.Rechnung.V.Schnee(d, h).Cm(feld), Staende.Contains(feld)))
            {
                bool da = x.Was switch { Unterkunft.Zelt => zelt, Unterkunft.PortaledgeSturm => wand == "portaledge_sturm", Unterkunft.Portaledge => wand == "portaledge", Unterkunft.Haengematte => wand == "haengematte", Unterkunft.Biwaksack => leute.All(l => l.Geher.Ausstattung.Hat("biwaksack")), Unterkunft.ImSeil => a.Hat(Teil.Seil), Unterkunft.Windmauer or Unterkunft.Schneehoehle => false, _ => true };
                // Im Steilen hängt man, auch mit Biwaksack (P123)
                if (x.Was == Unterkunft.Biwaksack && _g.Steil[feld] >= 60 && _g.Lager[feld] < 1) da = false;
                if (da) { b = x; gefunden = true; break; }
            }
            if (!gefunden) b = new Bauplatz(_g.Steil[feld] >= 60 && a.Hat(Teil.Seil) ? Unterkunft.ImSeil : Unterkunft.OhneSchutz, 0);
        }
        bool nass = false, voll = huette && HuetteVoll?.Invoke(leute, feld, jetzt) == true;
        for (int i = 0; i < n; i++)
        {
            var aus = leute[i].Geher.Ausstattung; var sack = aus["schlafsack"];
            (platz[i], bool x) = L.Nacht(b.Was, aus.Hat("biwaksack"), sack is null ? Schlafsack.Keiner : sack.Angeschlagen ? Schlafsack.Angeschlagen : Schlafsack.Gut, w.Sturm, w.Niederschlag, b.Was is Unterkunft.Haengematte or Unterkunft.Portaledge or Unterkunft.PortaledgeSturm ? a["schlafplatz"]!.Zustand : Geraetezustand.Gut, huetteVoll: voll, kunstfaser: sack?.Modell.Id == "kunstfaser"); nass |= x;
        }
        return (b.Was, platz, L.Baustunden(b, n, _g.Z[feld], w.Sturm, leute.Max(l => l.Koerper.Koennen(Faehigkeit.Ueberleben))), nass);
    }

    /// <summary>ANNAHME: Ein Platz zählt als sicher, wenn man sich dort über Nacht so viel erholt. Weit oben ohne Zelt ist das nirgends so.</summary>
    public const double ErholungMindestens = 5;

    /// <summary>
    /// Erholen sie sich hier, und ist es über Nacht sicher genug? ANNAHME: Sicher genug heißt, dass die Nacht allein noch unter dem liegt, was jemand für dieses Ziel in Kauf nimmt (P170). In einer großen Wand nimmt man also einen schlechteren Platz als auf einer normalen Tour.
    /// </summary>
    public bool SichererPlatz(IReadOnlyList<Mitglied> leute, int feld, bool zelt, DateTime abends)
    {
        if (!KannSchlafen(leute, feld, zelt, abends)) return false;
        var b = Bleiben(leute, feld, abends, 9); for (int i = 0; i < b.Length; i++) if (_r.Grundgefahr + _r.Chance(b[i]) > _r.Ziel(leute[i].Ziel)) return false;
        return true;
    }

    /// <summary>Kann jeder von ihnen hier schlafen und sich dabei erholen?</summary>
    public bool KannSchlafen(IReadOnlyList<Mitglied> leute, int feld, bool zelt, DateTime jetzt)
    {
        var (_, plaetze, _, nass) = Nachtlager(leute, feld, zelt, jetzt); var (d, h) = Zeit(jetzt); var u = U.Welt.Luft(feld, d, h, nass: nass);
        for (int i = 0; i < leute.Count; i++) if (K.NachtBringt(leute[i].Koerper, 8, plaetze[i], u, leute[i].Koerper.Flasche) < ErholungMindestens) return false;
        return true;
    }

    // ---- Eine Stelle ---------------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Wie sie diese Stelle angehen: so schnell, wie es ohne spürbares Risiko geht, sonst so sicher wie möglich. Hinunter kommt das Abseilen dazu.
    /// </summary>
    /// <param name="seil">Die Leute an einem Seil, höchstens so viele, wie zusammen klettern.</param>
    /// <returns>null, wenn es so nicht geht.</returns>
    public Stellenblick? Stelle(IReadOnlyList<Mitglied> seil, Stelle st, Technik technik, DateTime wann, bool abwaerts = false, Stellenlauf? lauf = null, bool nachziehen = false, bool neuland = false)
    {
        if (Schnell is { } fern) return fern.Stelle(seil, st, technik, wann, abwaerts, lauf, nachziehen, neuland);
        // Solange sich an Leuten und Tageszeit nichts ändert, sieht dieselbe Stelle gleich aus. An der, an der sie schon scheiterten, wird immer neu gerechnet
        if (lauf is { Versuche: > 0 } or { Verfehlt: not null } or { Fortschritt: > 0 }) return Rechne(seil, st, technik, wann, abwaerts, lauf, nachziehen, neuland);
        var h = new HashCode(); foreach (var l in seil) { h.Add(Stempel(l)); h.Add(Tempowunsch?.Invoke(l)); if (l.SteigtVoraus(st)) h.Add(-l.Nummer); h.Add(l.WunschSeil(st)); } h.Add(abwaerts); h.Add(nachziehen); h.Add(neuland);
        var k = (st, technik, (int)((wann - DateTime.UnixEpoch).TotalHours / 2), h.ToHashCode());
        if (_gemerkt.TryGetValue(k, out var b)) return b;
        if (_gemerkt.Count > 20000) _gemerkt.Clear();
        // Gerechnet wird für die Mitte der zwei Stunden, damit es nicht darauf ankommt, wer zuerst fragt
        return _gemerkt[k] = Rechne(seil, st, technik, DateTime.UnixEpoch.AddHours(k.Item3 * 2 + 1), abwaerts, null, nachziehen, neuland);
    }
    private readonly Dictionary<(Stelle, Technik, int, int), Stellenblick?> _gemerkt = new();
    /// <summary>Jemand weiß mehr über den Berg oder hat andere Sachen dabei, alles muss neu geschätzt werden.</summary>
    public void Vergiss() { _gemerkt.Clear(); Schnell?.Vergiss(); }
    /// <summary>Was der Spieler als Tempo für seine Seilschaft will, null heißt so, wie sie es selbst nähmen (FIX-15, F10). Ohne Angabe null für alle.</summary>
    public Func<Mitglied, Gangart?>? Tempowunsch { get; set; }
    /// <summary>Für ferne Touren (WM-E): dieselbe Rechnung für eine Stelle, nur schneller. Beim Spieler immer null.</summary>
    internal Karriere.Fern.Fernblick? Schnell { get; set; }
    /// <summary>Die Rechnung selbst, ohne etwas zu merken.</summary>
    internal Stellenblick? RechneGenau(IReadOnlyList<Mitglied> seil, Stelle st, Technik technik, DateTime wann, bool abwaerts, Stellenlauf? lauf, bool nachziehen, bool neuland) => Rechne(seil, st, technik, wann, abwaerts, lauf, nachziehen, neuland);

    /// <summary>Alles, wovon abhängt, wie gut er gerade klettert und geht, so grob, dass es sich nicht jede Stunde ändert.</summary>
    internal static int Stempel(Mitglied l)
    {
        var k = l.Koerper; var h = new HashCode(); h.Add(l.Nummer); h.Add(k.Energie >= 70 ? 4 : k.Energie >= 45 ? 3 : k.Energie >= 25 ? 2 : k.Energie >= 10 ? 1 : 0); h.Add(k.Verfassung >= 40 ? 2 : k.Verfassung >= 10 ? 1 : 0); h.Add(l.Geher.LastKg); h.Add(l.Geher.Ausstattung.Stempel); h.Add(l.Geher.NurFrei); h.Add(l.Geher.NurOhneSeil); h.Add(l.Geher.NieFreiAllein);
        foreach (var x in k.Leiden) { h.Add(x.Art); h.Add(x.Stufe); }
        h.Add(k.Wie(Zustandsart.Unterkuehlung)); h.Add(k.Wie(Zustandsart.Hoehenkrankheit)); h.Add(k.TaubeHaende); h.Add(k.TaubeFuesse); h.Add(k.Flasche); h.Add(k.Tot); h.Add(k.Schmerztabletten); h.Add(k.Aufputschmittel);
        return h.ToHashCode();
    }

    private Stellenblick? Rechne(IReadOnlyList<Mitglied> seil, Stelle st, Technik technik, DateTime wann, bool abwaerts, Stellenlauf? lauf, bool nachziehen, bool neuland)
    {
        var (tag, uhr) = Zeit(wann); int n = seil.Count; var leute = new Geher[n]; for (int i = 0; i < n; i++) leute[i] = seil[i].Geher;
        IReadOnlyList<EigeneKarte>? karten = null; if (seil.All(l => l.Karte is not null)) { var k = new EigeneKarte[n]; for (int i = 0; i < n; i++) k[i] = seil[i].Karte!; karten = k; }
        Aussicht Frag(Vorgehen v) => karten is null ? U.Frage(leute, st, v, tag, uhr, lauf) : U.FrageGemeinsam(leute, st, v, tag, uhr, lauf, karten);
        var gang = technik == Technik.Schnell ? Gangart.Schnell : seil.Select(l => Tempowunsch?.Invoke(l)).FirstOrDefault(x => x is not null) ?? Gangart.Normal; Vorgehen? wie = null; Aussicht? b = null;
        // Vorsichtig geht nur, wo es ihnen leicht genug fällt, an schweren Stellen klettern sie wie gewohnt
        Vorgehen Geht(Vorgehen v) => v.Gangart == Gangart.Vorsichtig && U.FrageNurKlettern(leute, st, v, tag, uhr, lauf).Hindernis == Hindernis.NichtVorsichtig ? v with { Gangart = Gangart.Normal } : v;
        // Hat der Spieler gesagt, wer vorsteigt, dann geht der vorn, gesichert oder an Haken (FIX-15 B)
        int voraus = -1; if (st.Klettern && !abwaerts) for (int i = 0; i < n; i++) if (seil[i].SteigtVoraus(st)) voraus = i;
        Vorgehen MitVorn(Vorgehen v) => voraus < 0 ? v : v with { Vorn = voraus }; double sturz = 0, spuertAb = SpuertAb(_r, _g.Z[st.FeldVon]); bool seilen = false; double? jeStunde = null;
        // Ist keine Art sicher, zählt alles zusammen: der eigene Sturz und was in der Zeit von oben kommt. Wer länger sichert, steht auch länger unter den Steinen (FIX-16, vorher zählte nur der Sturz)
        double Alles(double r, double h) { if (jeStunde is null) { double probe = Math.Max(.1, h); var d = U.Droht(leute, st, new Vorgehen { Seil = Seilart.Gesichert, Abwaerts = abwaerts, Gangart = gang }, tag, uhr, probe, karten)[0]; jeStunde = -Math.Log(Math.Max(1e-12, 1 - (d with { Sturz = 0 }).Schlimm)) / probe; } return 1 - (1 - r) * Math.Exp(-jeStunde.Value * h); }
        if (!st.Klettern) { wie = Geht(new Vorgehen { Abwaerts = abwaerts, Gangart = gang, Abstand = seil[0].Wunschgang(st) ?? U.WieWeit(st, n, tag, uhr, karten) }); b = Frag(wie); if (b.Hindernis != Hindernis.Keins) return null; }
        else if (st.Pendel is { } pendel)
        {
            // Hinüberpendeln (P346) geht nur auf eine Art. Zurück kommt man nur, wenn noch ein Seil hängt
            bool haengt = U.Fixseile.Liegt(st) && (DarfAnsSeil?.Invoke(seil, st) ?? true); if (pendel.Zurueck && !haengt) return null;
            wie = haengt ? new Vorgehen { AmFixseil = true, Abwaerts = abwaerts } : Geht(new Vorgehen { Seil = Seilart.Gesichert, Gangart = gang, Nachziehen = nachziehen }); b = Frag(wie); if (b.Hindernis != Hindernis.Keins) return null;
        }
        else
        {
            // Haken als eigene Wahl heißt: an jedem Haken hochziehen (auch gegen den Schalter Frei). Sonst wählen sie selbst den schnelleren Weg
            bool mitHaken = technik == Technik.Haken && !abwaerts && U.Rechnung.HakenMoeglich(leute, st);
            bool auchHaken = technik != Technik.Haken && !abwaerts && U.Rechnung.DarfHaken(leute, st);
            double zeit = double.PositiveInfinity;
            void Pruefe(Vorgehen v)
            {
                v = Geht(MitVorn(v)); var a = U.FrageNurKlettern(leute, st, v, tag, uhr, lauf); if (a.Hindernis != Hindernis.Keins) return;
                double r = 0; foreach (var x in a.JeKletterer) r = Math.Max(r, 1 - (1 - x.Sturz) * (1 - x.Fixseil));
                bool gut = r < spuertAb, bisher = wie is not null && sturz < spuertAb;
                if (wie is null || gut && (!bisher || a.Stunden < zeit) || !gut && !bisher && Alles(r, a.Stunden) < Alles(sturz, zeit)) (wie, b, zeit, sturz) = (v, a, a.Stunden, r);
            }
            if (st.Abseilen && abwaerts && leute.All(l => l.Koerper.KannAbseilen) && Ausstattung.Beste(leute, Teil.Seil) is not null) { }
            // Hängt hier ein Fixseil, gehen sie daran (P69, P99)
            else if (U.Fixseile.Liegt(st) && (DarfAnsSeil?.Invoke(seil, st) ?? true) && leute.All(l => l.Ausstattung.Hat(Teil.Steigklemmen) || abwaerts)) Pruefe(new Vorgehen { AmFixseil = true, Abwaerts = abwaerts });
            else if (mitHaken) Pruefe(new Vorgehen { MitHaken = true, Nachziehen = nachziehen, NeueLinie = neuland, Gangart = Gangart.Normal });
            else
            {
                bool amSeil = n == 1 && BleibtAmSeil(leute[0], st), scheut = n == 1 && leute[0].NieFreiAllein && !leute[0].NurOhneSeil;
                // Hat der Spieler gesagt, wie gesichert wird, gilt das, solange es überhaupt geht (FIX-15 D, Fund 29)
                if (!abwaerts && seil.Select(l => l.WunschSeil(st)).FirstOrDefault(x => x is not null) is { } will && (will != Seilart.Gleichzeitig || n > 1) && (will != Seilart.OhneSeil || !scheut) && (voraus < 0 || will == Seilart.Gesichert))
                    Pruefe(new Vorgehen { Seil = will, Abwaerts = abwaerts, Gangart = gang, Nachziehen = nachziehen });
                bool gewaehlt = wie is not null; if (gewaehlt) auchHaken = false;
                if (!gewaehlt && ((technik != Technik.Gesichert || n < 2) && !amSeil && !scheut && voraus < 0)) Pruefe(new Vorgehen { Seil = Seilart.OhneSeil, Abwaerts = abwaerts, Gangart = gang, Nachziehen = nachziehen });
                if (!gewaehlt && n > 1 && technik != Technik.Gesichert && voraus < 0 && !(wie is not null && sturz < spuertAb)) Pruefe(new Vorgehen { Seil = Seilart.Gleichzeitig, Abwaerts = abwaerts, Gangart = gang, Nachziehen = nachziehen });
                // Auch wer allein ist, sichert sich selbst, wenn er Seil und Haken dabeihat (P140). Vorher ging er alles ohne Seil, was nicht mit Haken ging (FIX-12)
                if (!gewaehlt && (n > 1 || !leute[0].NurOhneSeil) && !(wie is not null && sturz < spuertAb)) Pruefe(new Vorgehen { Seil = Seilart.Gesichert, Abwaerts = abwaerts, Gangart = gang, Nachziehen = nachziehen }); if (amSeil && wie is null && !auchHaken) Pruefe(new Vorgehen { Seil = Seilart.OhneSeil, Abwaerts = abwaerts, Gangart = gang, Nachziehen = nachziehen });
                // Den Zweiten zu ziehen kostet 20 Minuten (P45). ANNAHME: Sie tun es, wenn sie dadurch im Mittel schneller oben sind
                if (wie is { Seil: Seilart.Gesichert } && !abwaerts && n > 1 && b!.AmEnde < 1 - 1e-9 && U.FrageNurKlettern(leute, st, wie with { Ziehen = true }, tag, uhr, lauf) is { Hindernis: Hindernis.Keins } g && g.Stunden * b.AmEnde < b.Stunden * g.AmEnde) (wie, b) = (wie with { Ziehen = true }, g);
                // Wer nie frei allein klettert, geht nur dann ohne Seil, wenn er sonst nicht mehr hinunterkommt
                if (scheut && abwaerts && wie is null && !(Ausstattung.Beste(leute, Teil.Seil) is not null && leute.All(l => l.Koerper.KannAbseilen))) Pruefe(new Vorgehen { Seil = Seilart.OhneSeil, Abwaerts = abwaerts, Gangart = gang, Nachziehen = nachziehen });
                // Ohne den Schalter Frei: Geht es mit Haken schneller oder, wo frei nichts sicher ist, sicherer, nehmen sie Haken
                // ANNAHME: Ist frei unsicher und mit Haken sicher, nehmen sie Haken auch dann, wenn es bis viermal so lang dauert
                // Haken nehmen sie erst, wo sie frei nur noch eine Chance von 50 % oder weniger sehen (Konzept, „Frei oder mit Haken?“). Vorher hakten sie sich durch jede Stelle mit etwas Sturzgefahr, und wer Haken dabeihatte, war länger unter den Steinen (FIX-16)
                if (auchHaken && (wie is null || b!.Klappt <= HakenAbChance))
                {
                    var v = MitVorn(new Vorgehen { MitHaken = true, Nachziehen = nachziehen, NeueLinie = neuland, Gangart = Gangart.Normal }); var a = U.FrageNurKlettern(leute, st, v, tag, uhr, lauf);
                    if (a.Hindernis == Hindernis.Keins)
                    {
                        double r = 0; foreach (var x in a.JeKletterer) r = Math.Max(r, 1 - (1 - x.Sturz) * (1 - x.Fixseil)); bool gut = r < spuertAb, bisher = wie is not null && sturz < spuertAb;
                        if (wie is null || gut && !bisher && a.Stunden <= 4 * b!.Stunden && Alles(r, a.Stunden) < Alles(sturz, b.Stunden) || (gut || !bisher) && a.Stunden / Math.Max(.01, a.AmEnde) < b!.Stunden / Math.Max(.01, b.AmEnde)) (wie, b, sturz) = (v, a, r);
                    }
                }
            }
            bool gescheitert = lauf is { Versuche: > 0 };
            if (abwaerts && (st.ZumAbseilen || wie is null || gescheitert) && !(wie is not null && sturz < spuertAb && !gescheitert) && Ausstattung.Beste(leute, Teil.Seil) is not null && leute.All(l => l.Koerper.KannAbseilen))
            {
                // Abseilen, wo man nicht leicht hinunterklettert oder es schon einmal nicht ging
                var (t, _, fehler, _) = U.FrageAbseilen(leute, st, tag, uhr); double f = fehler.Max();
                if (wie is null || gescheitert || f < spuertAb || f < sturz)
                {
                    wie = new Vorgehen { Abwaerts = true }; seilen = true; var d = U.Droht(leute, st, wie, tag, uhr, t, karten);
                    b = new Aussicht(Hindernis.Keins, t, 1, 1, 0, d.Select((x, i) => x with { Sturz = 1 - (1 - x.Sturz) * (1 - fehler[i]), Tot = 1 - (1 - x.Tot) * (1 - fehler[i]) }).ToArray());
                }
            }
            if (wie is null) return null;
            if (!seilen) b = Frag(wie);         // erst jetzt zählt, was dabei von außen kommt
        }
        var schlimm = new double[n]; double draussen = 0; sturz = 0;
        for (int i = 0; i < n; i++) { var x = b!.JeKletterer[i]; schlimm[i] = x.Schlimm; sturz = Math.Max(sturz, x.Sturz); draussen = Math.Max(draussen, (x with { Sturz = 0 }).Schlimm); }
        var stuecke = U.Vorschau(leute, st, wie, tag, uhr, b!.Stunden, seilen); var energie = new double[n]; for (int i = 0; i < n; i++) energie[i] = K.Kosten(leute[i].Koerper, stuecke[i]) + b.Fehlversuche / n * 3;
        var summe = new double?[n];
        if (st.Klettern && !seilen && !wie.AmFixseil)
        {
            int vorn = 0; var p = new double[n]; bool eigene = Ausstattung.Beste(leute, Teil.Felssicherung) is not null;
            for (int i = 0; i < n; i++) { p[i] = (wie.MitHaken ? U.Rechnung.MitHaken(leute[i], st, tag, uhr, eigene) : U.Rechnung.Summe(leute[i], st, tag, uhr, abwaerts)).Summe - (lauf?.Verfehlt == true ? 1 : 0); if (p[i] > p[vorn]) vorn = i; }
            if (wie.Vorn is { } gesagt) vorn = gesagt;
            // Die anderen gehen am Seil von oben und haben einen Punkt mehr, mit Steigklemmen müssen sie gar nicht klettern
            for (int i = 0; i < n; i++) summe[i] = st.Pendel is not null ? i == vorn ? p[i] : null : i == vorn || wie.Seil != Seilart.Gesichert && !wie.MitHaken ? p[i] : leute[i].Ausstattung.Hat(Teil.Steigklemmen) && !abwaerts ? null : p[i] + (wie.Ziehen ? 2 : 1);
        }
        return new Stellenblick(wie, seilen, b.Stunden, b.Fehlversuche, schlimm, sturz, draussen, energie, summe) { Droht = b.JeKletterer.MaxBy(x => x.Schlimm) };
    }

    /// <summary>
    /// Wer allein mit einem Seil unterwegs ist und nicht ohne Seil klettern will, sichert sich in steilem, schwerem Gelände immer selbst, auch wenn er sich sicher fühlt (FIX-13, Fund 4). Ohne Seil geht er dort nur, wo es anders gar nicht geht.
    /// ANNAHME: Schwer ist es ab Wert 5, steil, wo auch abgeseilt würde.
    /// </summary>
    internal static bool BleibtAmSeil(Geher wer, Stelle st) => !wer.NurOhneSeil && st.Klettern && st.Wert >= AmSeilAb && st.ZumAbseilen && wer.Ausstattung.Hat(Teil.Seil);
    private const int AmSeilAb = 5;

    /// <summary>Was ihnen droht, wenn sie so lange hierbleiben.</summary>
    public double[] Bleiben(IReadOnlyList<Mitglied> leute, int feld, DateTime wann, double stunden)
    {
        if (Schnell is { } fern) return fern.Bleiben(leute, feld, wann, stunden);
        DateOnly tag; double uhr; var g = new Geher[leute.Count]; for (int i = 0; i < g.Length; i++) g[i] = leute[i].Geher;
        IReadOnlyList<EigeneKarte>? karten = leute.All(l => l.Karte is not null) ? leute.Select(l => l.Karte!).ToArray() : null;
        // Ein Meter Weg, damit die Stunden zählen, das Auslösen beim Gehen fällt dabei nicht ins Gewicht
        var st = new Stelle { Nr = -1, Glieder = new[] { new Glied(feld, .01, 0) }, LaengeM = .01, Hoehenmeter = 0, Wert = 0, Gefahr = 0, Ort = -1, Minuten = 0 };
        // In der Nacht gefriert es und fällt weniger herunter als am Nachmittag, deshalb alle drei Stunden neu nachsehen
        var heil = new double[g.Length]; Array.Fill(heil, 1);
        for (double t = 0; t < stunden - 1e-9; t += 3) { (tag, uhr) = Zeit(wann.AddHours(t + Math.Min(1.5, (stunden - t) / 2))); var d = U.Droht(g, st, new Vorgehen(), tag, uhr, Math.Min(3, stunden - t), karten); for (int i = 0; i < heil.Length; i++) heil[i] *= 1 - d[i].Schlimm; }
        for (int i = 0; i < heil.Length; i++) heil[i] = 1 - heil[i];
        return heil;
    }

    /// <summary>Der nächste gute Tag um 9 Uhr, von hier aus gesehen. So rechnen sie, wenn sie mit gutem Wetter planen.</summary>
    public DateTime GuteZeit(DateTime wann, double hoehe)
    {
        for (int i = 0; i <= 60; i++)
            foreach (int v in i == 0 ? new[] { 0 } : new[] { i, -i }) { var t = wann.Date.AddDays(v); if (DateOnly.FromDateTime(t) < Wetter.Weltbeginn) continue; if (Wetter.GuterTag(_wetter.Tag(_zone, hoehe, DateOnly.FromDateTime(t)))) return t.AddHours(9); }
        return wann.Date.AddHours(9);
    }

    /// <summary>Der nächste Abend mit Sturm an diesem Platz, von hier aus gesehen. So kalt kann es dort um diese Jahreszeit werden. null, wenn es zwei Monate lang keinen gibt.</summary>
    public DateTime? SturmZeit(DateTime abends, int feld)
    {
        for (int i = 0; i <= 60; i++) foreach (int v in i == 0 ? new[] { 0 } : new[] { i, -i }) { var t = abends.AddDays(v); if (DateOnly.FromDateTime(t) >= Wetter.Weltbeginn && Lage(feld, t).Sturm) return t; }
        return null;
    }

    // ---- Bis zum nächsten Platz ------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Alles vom Anfang dieser Stelle bis zum nächsten Platz auf der Linie: Lager, Hütte, Biwakplatz, Sattel oder Gipfel. Hängt man in der Wand und wird es vorher dunkel, endet das Stück dort, wo sie schlafen können.
    /// </summary>
    /// <returns>null, wenn eine Stelle davon so nicht zu machen ist.</returns>
    public Stueckblick? Stueck(IReadOnlyList<Mitglied> seil, Weg weg, int von, Technik technik, DateTime jetzt, bool abwaerts, bool zelt, Stellenlauf? lauf = null, bool nachziehen = false, bool neuland = false, int hoechstens = 80)
    {
        if (Schnell is { } fern) return fern.Stueck(seil, weg, von, technik, jetzt, abwaerts, zelt, lauf, nachziehen, neuland, hoechstens);
        int n = seil.Count, haken = 0; bool gleich = false; var heil = new double[n]; Array.Fill(heil, 1); var energie = new double[n]; var summe = new double?[n]; double stunden = 0, sturz = 1, draussen = 1; int i = von; var (_, dunkel) = Hell(jetzt); bool warHell = jetzt < dunkel;
        for (; i < weg.Stellen.Count && i - von < hoechstens; i++)
        {
            var st = weg.Stellen[i]; var wann = jetzt.AddHours(stunden);
            var s = Stelle(seil, st, technik, wann, abwaerts, i == von ? lauf : null, nachziehen, neuland); if (s is null) return null;
            // Käme die Dunkelheit mitten in dieser Stelle und kann man davor schlafen, ist hier der Biwakplatz für heute
            if (i > von && warHell && wann.AddHours(s.Stunden) > dunkel && SichererPlatz(seil, st.FeldVon, zelt, wann)) { if (s.Wie.MitHaken) haken++; break; }
            stunden += s.Stunden; sturz *= 1 - s.Sturz; draussen *= 1 - s.Draussen; if (s.Wie.MitHaken) { haken++; gleich |= i == von; }
            for (int k = 0; k < n; k++) { heil[k] *= 1 - s.Schlimm[k]; energie[k] += s.Energie[k]; if (s.Summe[k] is double x && !(summe[k] <= x)) summe[k] = x; }
            if (st.Ort >= 0) { i++; break; }
        }
        var an = jetzt.AddHours(stunden); for (int k = 0; k < n; k++) heil[k] = 1 - heil[k];
        int feld = weg.Stellen[Math.Min(i, weg.Stellen.Count) - 1].FeldBis;
        return new Stueckblick(technik, von, i, stunden, an, heil, 1 - sturz, 1 - draussen, energie, summe, Erwartet(feld, jetzt, an, MerktStunden(seil)), Lage(feld, an).Dunkel && (warHell || an.Date == jetzt.Date && Lage(feld, jetzt).Dunkel), haken, gleich);
    }

    /// <summary>Was die ganze Strecke kostet, je Stelle. Wird beim Losgehen einmal gerechnet.</summary>
    public Streckenplan Strecke(IReadOnlyList<Mitglied> seil, Weg weg, DateTime wann, bool abwaerts, bool nachziehen = false, bool neuland = false)
    {
        if (Schnell is { } fern) return fern.Strecke(seil, weg, wann, abwaerts, nachziehen, neuland);
        int m = weg.Stellen.Count, n = seil.Count; var h = new double[m + 1]; var e = new double[m + 1][]; e[m] = new double[n];
        for (int i = m - 1; i >= 0; i--)
        {
            var s = Stelle(seil, weg.Stellen[i], Technik.Ueblich, wann, abwaerts, null, nachziehen, neuland); e[i] = new double[n];
            // Was gar nicht geht, zählt wie für die Einteilung der Etappen
            h[i] = h[i + 1] + (s?.Stunden ?? weg.Stellen[i].Minuten / 60); for (int k = 0; k < n; k++) e[i][k] = e[i + 1][k] + (s?.Energie[k] ?? weg.Stellen[i].Minuten / 60 * 5);
        }
        return new Streckenplan { Weg = weg, Wer = seil.Select(l => l.Nummer).ToArray(), StundenAb = h, EnergieAb = e };
    }

    /// <summary>Chance je Person, dass es sie auf dieser ganzen Strecke schwer erwischt, von jetzt an Stelle für Stelle gerechnet (FIX-13, Fund 49). Was gar nicht geht, zählt nur mit seiner Zeit.</summary>
    /// <returns>Die Chancen, und wann sie am Ende sind.</returns>
    internal (double[] Schlimm, DateTime An) Ganz(IReadOnlyList<Mitglied> leute, Weg weg, int von, DateTime jetzt, bool abwaerts, bool nachziehen, bool neuland)
    {
        var heil = new double[leute.Count]; Array.Fill(heil, 1); var seil = leute.Count <= 3 ? leute : leute.Take(2).ToArray();
        for (int i = von; i < weg.Stellen.Count; i++)
        {
            var st = weg.Stellen[i]; if (Stelle(seil, st, Technik.Ueblich, jetzt, abwaerts, null, nachziehen, neuland) is not { } s) { jetzt = jetzt.AddHours(st.Minuten / 60); continue; }
            for (int k = 0; k < heil.Length; k++) heil[k] *= 1 - s.Schlimm[Math.Min(k, s.Schlimm.Length - 1)]; jetzt = jetzt.AddHours(s.Stunden);
        }
        for (int k = 0; k < heil.Length; k++) heil[k] = 1 - heil[k]; return (heil, jetzt);
    }

    // ---- Umsehen -------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Er schaut sich die Felder vor ihm an, die er noch nicht kennt (P104). Bis 300 m sieht er alles aus der Nähe, weiter weg nur bei freier Sicht und nur einen Teil der Gefahren. Ein Wurf je Stelle, Platz und Tag.
    /// </summary>
    public bool SiehtSichUm(Mitglied m, Weg weg, int ab, int bis, DateTime jetzt)
    {
        if (m.Karte is not { } k || ab >= weg.Stellen.Count) return false;
        bool neu = false;
        int hier = weg.Stellen[ab].FeldVon; FesterWurf? w = null; bool frei = !Lage(hier, jetzt).SchlechteSicht; var r = U.Welt.Regeln; double erkennt = r.Erkennt(m.Koerper.Koennen(Faehigkeit.Risiko));
        int schon = ReferenceEquals(m.Kennt.Weg, weg) ? m.Kennt.Bis : 0; bool luecke = false; if (schon < ab) schon = ab;
        for (int i = schon; i < bis && i < weg.Stellen.Count; i++)
        {
            foreach (var x in weg.Stellen[i].Glieder)
            {
                int f = x.Feld; if (k.Gefahr(f) != Wissensstufe.Grau && k.Schwierigkeit(f) >= Wissensstufe.ZiemlichSicher) continue; luecke = true;
                double dx = _g.X[f] - _g.X[hier], dy = _g.Y[f] - _g.Y[hier], dz = _g.Z[f] - _g.Z[hier]; bool nah = dx * dx + dy * dy + dz * dz <= Lernen.Nah * Lernen.Nah;
                if (!nah && !frei) continue;
                w ??= new FesterWurf($"umsehen|{k.Kennung}|{_g.WurfNr(hier)}|{Wetter.TagNr(DateOnly.FromDateTime(jetzt))}");
                double chance = erkennt * (nah ? r.GefahrNah * (frei ? 1 : .5) : r.GefahrOhneFernglas); var u = Gefahrenart.Keine; long n = _g.WurfN, nr = _g.WurfNr(f); uint hang = _g.LawinenHang[f];
                if (_g.StufeLawine[f] > 0 && w.Value[hang > 0 ? -(long)hang - 1 : nr] >= chance) u |= Gefahrenart.Lawine;
                if (_g.StufeStein[f] > 0 && w.Value[n + nr] >= chance) u |= Gefahrenart.Steinschlag;
                if (_g.StufeSerac[f] > 0 && w.Value[2 * n + nr] >= chance) u |= Gefahrenart.Serac;
                k.Lerne(f, Wissen.Packe(nah ? 2 : 1, nah ? 2 : 1, nah, u)); neu = true;
            }
            if (!luecke) schon = i + 1;
        }
        m.Kennt = (weg, schon);
        return neu;
    }
}
