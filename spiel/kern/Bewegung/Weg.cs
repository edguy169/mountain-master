using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Bewegung;

/// <summary>Ein Feld auf einem Weg: wie viele Meter und Höhenmeter (unter 0 bergab) man darin zurücklegt.</summary>
public readonly record struct Glied(int Feld, double LaengeM, double Hoehenmeter);

/// <summary>Was die Einteilung von einem Glied wissen muss. <paramref name="Ort"/> ist die Nummer eines Platzes (Lager, Hütte, Sattel, Gipfel) oder -1.</summary>
public readonly record struct Rohglied(double LaengeM, double Hoehenmeter, int Wert, int Gefahr, int Ort, bool Abseilen = false, bool Allein = false);

/// <summary>Ein Stück Weg von rund 100 m (P105). Gewürfelt wird einmal je Versuch, an der schwersten Stelle darin.</summary>
public sealed class Stelle
{
    /// <summary>Was die ferne Rechnung sich zu dieser Stelle gemerkt hat (WM-E). Sonst leer.</summary>
    internal object? Fern;
    /// <summary>Die Stellen davor und danach auf diesem Weg, damit man weiß, wo die anderen einer Gruppe stehen (LAWINEN L5).</summary>
    public Stelle? Davor { get; internal set; }
    public Stelle? Danach { get; internal set; }
    internal static void Verbinde(IReadOnlyList<Stelle> s) { for (int i = 1; i < s.Count; i++) { s[i].Davor ??= s[i - 1]; s[i - 1].Danach ??= s[i]; } }
    public required int Nr { get; init; }
    public required Glied[] Glieder { get; init; }
    public required double LaengeM { get; init; }
    public required double Hoehenmeter { get; init; }
    public required int Wert { get; init; }
    /// <summary>Höchste Stufe der Anzeige (0 bis 3) aus Lawine, Steinschlag und Eisschlag.</summary>
    public required int Gefahr { get; init; }
    /// <summary>Der Platz, an dem sie endet, -1 wenn keiner.</summary>
    public required int Ort { get; init; }
    /// <summary>Die Route oder die selbst gemalte Linie, zu der sie gehört. Ohne Angabe wird nicht gezählt, was dort stecken bleibt.</summary>
    public string? Linie { get; init; }
    /// <summary>Hier wird im Abstieg üblicherweise abgeseilt.</summary>
    public bool Abseilen { get; init; }
    /// <summary>Ist es steil genug zum Abseilen? ANNAHME: ab 45 Höhenmetern auf 100 m Weg. Auf einem fast ebenen Grat rutscht kein Seil, dort klettert oder geht man (EICHEN-C).</summary>
    public bool ZumAbseilen => Abseilen || Math.Abs(Hoehenmeter) >= .45 * LaengeM;
    /// <summary>Minuten für einen Bergsteiger mit 5, gleich für alle. Danach werden nur Etappen eingeteilt.</summary>
    public required double Minuten { get; init; }
    /// <summary>So viele Stunden kostet es hier, die Fixseile erst zu legen, wenn eine Expedition heute an diesem Stück arbeitet (P98). Sonst 0.</summary>
    public double Seilarbeit { get; internal set; }
    /// <param name="ab">So viele Glieder fallen vorne weg.</param>
    internal Stelle Mit(int nr, int ab = 0) => new() { Nr = nr, Glieder = ab == 0 ? Glieder : Glieder[ab..], LaengeM = LaengeM, Hoehenmeter = Hoehenmeter, Wert = Wert, Gefahr = Gefahr, Ort = Ort, Linie = Linie, Abseilen = Abseilen, Minuten = Minuten, Pendel = Pendel, Seilarbeit = Seilarbeit };
    /// <summary>Hier wird hinübergependelt (P346), sonst null. Dann hat die Stelle nur ein Glied, das Feld, in dem man sich festhält.</summary>
    public Pendel? Pendel { get; init; }
    public bool Klettern => Wert >= 3;
    public int FeldVon => Pendel is { Zurueck: false } p ? p.Von : Glieder[0].Feld;
    public int FeldBis => Pendel is { Zurueck: true } p ? p.Von : Glieder[^1].Feld;
}

/// <summary>Mehrere Stellen bis zum nächsten Einschnitt (P167). Gibt es nur im Hintergrund.</summary>
public sealed record Etappe(int StelleVon, int Stellen, double LaengeM, double Hoehenmeter, int Wert, int Gefahr, int Ort, double Minuten);

/// <summary>
/// Ein Weg über die Felder, eine echte Route oder eine selbst gemalte Linie, eingeteilt in Stellen und Etappen (S3.1).
/// Einmal gebaut, danach nur nachgeschlagen. Er gehört niemandem, jeder rechnet auf demselben Weg.
/// </summary>
public sealed class Weg
{
    public Gelaende Gelaende { get; }
    public IReadOnlyList<Stelle> Stellen { get; }
    public IReadOnlyList<Etappe> Etappen { get; }
    /// <summary>Die Route, der er folgt, sonst null.</summary>
    public Route? Route { get; private init; }
    public double LaengeM { get; }
    public double Aufstieg { get; }
    public double Abstieg { get; }

    private readonly Bewegungsregeln _regeln; private readonly Func<int, bool>? _steht;

    /// <param name="pendel">Je Glied das Pendel, das dorthin führt (oder beim Rückweg von dort weg), ohne Angabe keins.</param>
    private Weg(Gelaende g, IReadOnlyList<Glied> glieder, Bewegungsregeln regeln, Func<int, bool>? steht, IReadOnlyList<bool>? abseilen, string? linie, Pendel?[]? pendel = null)
    {
        Gelaende = g; _regeln = regeln; _steht = steht; var r = regeln.Etappen;
        var roh = new Rohglied[glieder.Count];
        for (int i = 0; i < roh.Length; i++)
        {
            int f = glieder[i].Feld;
            int gefahr = Math.Max(g.StufeLawine[f], Math.Max(g.StufeStein[f], g.StufeSerac[f]));
            roh[i] = new Rohglied(glieder[i].LaengeM, glieder[i].Hoehenmeter, pendel?[i] is { } p ? regeln.Pendeln.Wert(p.SeitlichM) : Math.Max(g.Fels[f], g.Eis[f]), gefahr, Platz(g, f, steht), abseilen?[i] ?? false, pendel?[i] is not null);
        }
        var teile = InStellen(roh, r);
        var stellen = new Stelle[teile.Count];
        int ab = 0;
        for (int i = 0; i < stellen.Length; i++)
        {
            // Für die Einteilung zählen zwei, einer pendelt und einer kommt nach
            var pe = pendel?[ab]; if (pe is not null) { teile[i] = teile[i] with { Minuten = (regeln.Pendeln.Ablassen + regeln.Pendeln.Versuch + regeln.Pendeln.Hinueberlassen) * 60 }; HatPendel = true; }
            var t = teile[i];
            stellen[i] = new Stelle { Pendel = pe, Nr = i, Glieder = glieder.Skip(ab).Take(t.Glieder).ToArray(), LaengeM = t.LaengeM, Hoehenmeter = t.Hoehenmeter, Wert = t.Wert, Gefahr = t.Gefahr, Ort = t.Ort, Minuten = t.Minuten, Abseilen = roh[ab].Abseilen, Linie = linie };
            ab += t.Glieder;
        }
        Stellen = stellen; Stelle.Verbinde(stellen);
        Etappen = InEtappen(teile, r);
        foreach (var x in glieder) { LaengeM += x.LaengeM; if (x.Hoehenmeter > 0) Aufstieg += x.Hoehenmeter; else Abstieg -= x.Hoehenmeter; }
    }

    /// <summary>Kommt auf diesem Weg ein Pendel vor?</summary>
    public bool HatPendel { get; private init; }

    /// <summary>Die Felder dieses Wegs von oben nach unten, gleich eingeteilt, wie wenn man ihn aus dem Spielstand lädt. Kommt darin ein Pendel vor, wird drüben gerade abgeseilt, wo kein Seil mehr hängt.</summary>
    public Weg Hinunter(string? linie = null, Func<Stelle, bool>? haengt = null) => Ueber(Gelaende, (HatPendel ? Zurueck(Stellen.Count, haengt) : Zurueck()).Stellen.SelectMany(s => s.Glieder).Select(x => x.Feld).ToArray(), _regeln, _steht, linie);

    /// <summary>Ein Weg über diese Felder, jedes muss Nachbar des vorigen sein oder sich von dort mit einem Pendel erreichen lassen (P346).</summary>
    /// <param name="steht">Gibt es diesen Ort in dem Jahr schon? Ohne Angabe zählen alle.</param>
    /// <param name="linie">Kennung einer neuen Linie, damit man sich merkt, welche Haken dort stecken bleiben.</param>
    public static Weg Ueber(Gelaende g, IReadOnlyList<int> felder, Bewegungsregeln regeln, Func<int, bool>? steht = null, string? linie = null)
    {
        g.Pendeln ??= regeln.Pendeln; Pendel?[]? pendel = null;
        for (int i = 1; i < felder.Count; i++)
            if (!g.SindNachbarn(felder[i - 1], felder[i]))
            {
                int a = felder[i - 1], b = felder[i]; pendel ??= new Pendel?[felder.Count];
                if (g.PendelVon(a, b) is { } hin) pendel[i] = hin;
                else if (g.PendelVon(b, a) is { } her) pendel[i - 1] = her with { Zurueck = true };
                else throw new ArgumentException($"Feld {felder[i]} liegt nicht neben Feld {felder[i - 1]}", nameof(felder));
            }
        return new Weg(g, Glieder(g, felder, 1, pendel), regeln, steht, null, linie, pendel);
    }

    /// <summary>Die Stelle, die auf diesem Feld beginnt, sonst die nächste daneben. So viele Stellen, wie der Weg hat, heißt am Ende.</summary>
    internal int StelleBei(Gelaende g, int feld)
    {
        double Weit(int f) { double x = g.X[f] - g.X[feld], y = g.Y[f] - g.Y[feld], z = g.Z[f] - g.Z[feld]; return x * x + y * y + z * z; }
        int best = Stellen.Count; double b = Weit(Stellen[^1].FeldBis); for (int i = Stellen.Count - 1; i >= 0; i--) if (Weit(Stellen[i].FeldVon) is var w && w < b) (best, b) = (i, w); return best;
    }
    /// <summary>Eine Route aus der Karte, hinauf oder hinunter. Hinunter kommt man über ein Pendel nicht zurück, dort wird gerade abgeseilt.</summary>
    public static Weg Auf(Gelaende g, Route route, Bewegungsregeln regeln, bool abwaerts = false, Func<int, bool>? steht = null, int[]? versetzt = null)
    {
        if (route.Felder.Length < 2) throw new ArgumentException("Diese Route hat keinen Verlauf: " + route.Id, nameof(route));
        g.Pendeln ??= regeln.Pendeln; var felder = (int[])(versetzt ?? route.Felder).Clone();
        var abseilen = Enumerable.Range(0, felder.Length).Select(i => g.AbschnittAn(route.Nr, i)?.Abseilen ?? false).ToArray();
        var pendel = JeGlied(route); for (int i = 1; i < felder.Length; i++) if (pendel?[i] is null && !g.SindNachbarn(felder[i - 1], felder[i])) (pendel ??= new Pendel?[felder.Length])[i] = g.PendelVon(felder[i - 1], felder[i]);      // eine Route, die erst im Spiel entstand
        if (abwaerts && pendel is not null && pendel.Any(p => p is not null)) { var auf = Auf(g, route, regeln, false, steht, versetzt); return auf.Zurueck(auf.Stellen.Count); }
        if (abwaerts) { Array.Reverse(felder); Array.Reverse(abseilen); }
        return new Weg(g, Glieder(g, felder, LaengeMal(g, route), pendel), regeln, steht, abseilen, route.Id, pendel) { Route = route };
    }

    private Weg(Weg w, bool abseilen = false)
    {
        // Dieselben Stellen in umgekehrter Reihenfolge, damit man beim Umkehren von jeder Stelle aus weiß, wo man weitergeht
        _regeln = w._regeln; _steht = w._steht; HatPendel = w.HatPendel; Gelaende = w.Gelaende; Route = w.Route; LaengeM = w.LaengeM; Aufstieg = w.Abstieg; Abstieg = w.Aufstieg; int n = w.Stellen.Count; var s = new Stelle[n];
        for (int i = 0; i < n; i++)
        {
            var x = w.Stellen[n - 1 - i]; var g = new Glied[x.Glieder.Length]; for (int k = 0; k < g.Length; k++) g[k] = x.Glieder[^(k + 1)] with { Hoehenmeter = -x.Glieder[^(k + 1)].Hoehenmeter };
            s[i] = new Stelle { Nr = i, Glieder = g, LaengeM = x.LaengeM, Hoehenmeter = -x.Hoehenmeter, Wert = x.Wert, Gefahr = x.Gefahr, Ort = i < n - 1 ? w.Stellen[n - 2 - i].Ort : -1, Minuten = x.Minuten, Linie = x.Linie, Abseilen = abseilen && x.Klettern && x.Pendel is null, Pendel = x.Pendel is { } p ? p with { Zurueck = !p.Zurueck } : null };
        }
        Stellen = s; Stelle.Verbinde(s); Etappen = Array.Empty<Etappe>();
    }

    /// <summary>Derselbe Weg zurück. Wer vor Stelle i steht, geht hier bei Stelle Anzahl minus i weiter. Etappen hat er keine.</summary>
    /// <remarks>Führt er über ein Pendel, geht das nur, solange dort noch ein Seil hängt. Sonst gilt <see cref="Zurueck(int, Func{Stelle, bool}?)"/>.</remarks>
    public Weg Zurueck() => _zurueck ??= new Weg(this);
    private Weg? _zurueck;
    /// <summary>Derselbe Weg zurück, aber wo geklettert wurde, wird abgeseilt. So kommt man vom Ende einer Route herunter, die in der Wand aufhört (P340).</summary>
    public Weg Abgeseilt() => _abgeseilt ??= LetztesPendel(Stellen.Count, null) is >= 0 and var p ? Hinunter(p, true) : new Weg(this, true);
    private Weg? _abgeseilt;

    /// <summary>
    /// Der Rückweg für jemanden, der vor dieser Stelle steht. Hat er ein Pendel hinter sich und hängt dort kein Seil mehr, seilt er drüben gerade hinunter ab, bis er wieder auf seine Linie oder an den Fuß der Wand kommt (P346).
    /// Auch hier geht es bei Stelle Anzahl minus <paramref name="vor"/> weiter, gezählt nach den Stellen dieses Wegs.
    /// </summary>
    /// <param name="haengt">Hängt an dieser Stelle noch ein Seil? Ohne Angabe nirgends.</param>
    public Weg Zurueck(int vor, Func<Stelle, bool>? haengt = null) => LetztesPendel(vor, haengt) is >= 0 and var p ? Hinunter(p, false) : Zurueck();
    /// <summary>Derselbe Rückweg wie der eines anderen, der auf der gleichen Linie unterwegs ist.</summary>
    internal Weg ZurueckWie(Weg anderer) => anderer.AbPendel >= 0 ? Hinunter(anderer.AbPendel, false) : Zurueck();
    /// <summary>Bei einem Rückweg, der an einem Pendel gerade hinuntergeht: die Nummer dieser Stelle auf dem Hinweg, sonst -1. So steht es im Spielstand.</summary>
    internal int AbPendel { get; private init; } = -1;
    internal Weg Hinunter(int pendel) => pendel >= 0 ? Hinunter(pendel, false) : Zurueck();

    private int LetztesPendel(int vor, Func<Stelle, bool>? haengt)
    {
        if (HatPendel) for (int i = Math.Min(vor, Stellen.Count) - 1; i >= 0; i--) if (Stellen[i].Pendel is { Zurueck: false } && haengt?.Invoke(Stellen[i]) != true) return i;
        return -1;
    }

    private Weg Hinunter(int pendel, bool abseilen)
    {
        ref var da = ref (_hinunter ??= new Weg?[Stellen.Count * 2])[pendel * 2 + (abseilen ? 1 : 0)]; if (da is not null) return da;
        var g = Gelaende; var felder = new List<int>(); var ziel = new HashSet<int>(); int drueben = 0;
        for (int i = 0; i < pendel; i++) foreach (var x in Stellen[i].Glieder) felder.Add(x.Feld);
        var bei = new HashSet<int>(); { int k = 0; for (int i = 0; i <= pendel; i++) { if (Stellen[i].Pendel is not null) bei.Add(k); k += Stellen[i].Glieder.Length; } }
        drueben = Stellen[pendel].Pendel!.Nach; felder.Add(drueben); var kette = new List<int> { drueben };
        // Vom Ziel des Pendels hinunter bis zur eigenen Linie darunter, dann auf ihr weiter. Kommt darunter noch ein Pendel, geht es dort genauso
        for (int an = felder.Count - 1; an > 0;)
        {
            if (!bei.Contains(an)) { kette.Add(felder[--an]); continue; }
            ziel.Clear(); for (int i = 0; i < an; i++) ziel.Add(felder[i]);
            var weg = Fussweg.Abseilen(g, felder[an], ziel); if (weg.Length < 2) return Zurueck(); kette.AddRange(weg.Skip(1)); an = felder.LastIndexOf(weg[^1], an - 1);
        }
        var unten = new Weg(g, Glieder(g, kette, 1), _regeln, _steht, kette.Select(f => Math.Max(g.Fels[f], g.Eis[f]) >= 3).ToArray(), null);
        var oben = (abseilen ? new Weg(this, true) : Zurueck()).Stellen; var s = new List<Stelle>(oben.Take(Stellen.Count - 1 - pendel)); foreach (var x in unten.Stellen) s.Add(x.Mit(s.Count));
        return da = new Weg(this, s) { AbPendel = pendel };
    }
    private Weg?[]? _hinunter;

    private Weg(Weg w, IReadOnlyList<Stelle> stellen, bool etappen = false)
    {
        _regeln = w._regeln; _steht = w._steht; Gelaende = w.Gelaende; Route = w.Route; Stellen = stellen; Stelle.Verbinde(stellen); Etappen = etappen ? InEtappen(stellen.Select(x => new Teil(x.Glieder.Length, x.LaengeM, x.Hoehenmeter, x.Wert, x.Gefahr, x.Ort, x.Minuten)).ToArray(), w._regeln.Etappen) : Array.Empty<Etappe>(); HatPendel = stellen.Any(s => s.Pendel is not null);
        foreach (var s in stellen) { LaengeM += s.LaengeM; foreach (var x in s.Glieder) if (x.Hoehenmeter > 0) Aufstieg += x.Hoehenmeter; else Abstieg -= x.Hoehenmeter; }
    }

    /// <summary>Was nach dem Ende der Route noch dazukommt, bis zum Gipfel. Beim Weg hinunter ist es das Stück davor. Leer, wenn nichts dazukommt.</summary>
    public int[] Dazu { get; private init; } = Array.Empty<int>();
    /// <summary>Kommt es vor der Route statt danach?</summary>
    public bool DazuDavor { get; private init; }

    /// <summary>Dieser Weg und danach oder davor noch ein Stück über diese Felder. Es beginnt dort, wo der Weg aufhört, oder endet dort, wo er beginnt. Eine Route bleibt dieselbe Route.</summary>
    public Weg Und(int[] felder, bool davor = false)
    {
        if (felder.Length < 2) return this; var eigene = Stellen.SelectMany(s => s.Glieder).Select(x => x.Feld).ToArray(); string? linie = Stellen[0].Linie;
        if (Route is null) return Ueber(Gelaende, davor ? felder.Concat(eigene.SkipWhile(f => f == felder[^1])).ToArray() : eigene.Concat(felder.Skip(1)).ToArray(), _regeln, _steht, linie);
        var stueck = Ueber(Gelaende, felder, _regeln, _steht, linie).Stellen; var s = new List<Stelle>(); var (vorn, hinten) = davor ? (stueck, Stellen) : (Stellen, stueck);
        // Das Feld, an dem beide zusammenstoßen, zählt nur einmal. Sein zweites Glied ist 0 m lang
        foreach (var x in vorn) s.Add(x.Mit(s.Count)); foreach (var x in hinten) if (x.Nr > 0) s.Add(x.Mit(s.Count)); else if (x.Glieder.Length > 1) s.Add(x.Mit(s.Count, 1));
        return new Weg(this, s, true) { Dazu = felder, DazuDavor = davor };
    }

    private static double LaengeMal(Gelaende g, Route route)
    {
        double summe = 0;
        var pendel = JeGlied(route); for (int i = 1; i < route.Felder.Length; i++) if (pendel?[i] is null) summe += Weit(g, route.Felder[i - 1], route.Felder[i]);
        return route.LaengeM > 0 ? route.LaengeM / Math.Max(1, summe) : 1;
    }
    /// <summary>Die Glieder einer Route von unten nach oben.</summary>
    public static Glied[] Glieder(Gelaende g, Route route) => Glieder(g, route.Felder, LaengeMal(g, route), JeGlied(route));
    /// <summary>Je Glied einer Route das Pendel, das dorthin führt, null wenn sie keins hat.</summary>
    private static Pendel?[]? JeGlied(Route route) { if (route.Pendel.Length == 0) return null; var r = new Pendel?[route.Felder.Length]; foreach (var x in route.Pendel) r[x.Glied + 1] = x.Als(route); return r; }

    private static double Weit(Gelaende g, int a, int b)
    {
        double x = (double)g.X[a] - g.X[b], y = (double)g.Y[a] - g.Y[b], z = (double)g.Z[a] - g.Z[b];
        return Math.Sqrt(x * x + y * y + z * z);
    }

    /// <summary>Je Feld den halben Weg vom vorigen und den halben zum nächsten.</summary>
    /// <param name="pendel">Je Glied ein Pendel, wie beim Bauen eines Wegs. Es zählt nur, wie weit man schwingt, und davor und danach geht der Weg für sich weiter. Ohne Angabe ist jeder Sprung zwischen Feldern, die sich nicht berühren, eins.</param>
    public static Glied[] Glieder(Gelaende g, IReadOnlyList<int> felder, double laengeMal, Pendel?[]? pendel = null)
    {
        int n = felder.Count;
        var r = new Glied[n];
        bool Sprung(int i) => i > 0 && i < n && (pendel is null ? !g.SindNachbarn(felder[i - 1], felder[i]) : pendel[i] is { Zurueck: false } || pendel[i - 1] is { Zurueck: true });
        bool eins = false; for (int i = 1; i < n && !eins; i++) eins = Sprung(i);
        if (eins)
        {
            // Beim Pendel gehört das Schwingen ganz zu dem Feld, das tiefer liegt. Sein halber Weg zum nächsten Feld zählt dort
            for (int i = 0; i < n; i++)
            {
                int f = felder[i]; bool davor = Sprung(i), danach = Sprung(i + 1), hin = davor && g.Z[f] <= g.Z[felder[i - 1]], her = danach && !hin && g.Z[f] <= g.Z[felder[i + 1]];
                if (hin || her) { int o = hin ? felder[i - 1] : felder[i + 1]; var p = pendel?[i]; r[i] = new Glied(f, p?.LaengeM ?? Weit(g, f, o), hin ? (double)g.Z[f] - g.Z[o] : (double)g.Z[o] - g.Z[f]); continue; }
                double l = 0, h = 0;
                if (i > 0 && !davor) { bool ganz = Sprung(i - 1) && g.Z[felder[i - 1]] <= g.Z[felder[i - 2]]; double w = ganz ? 1 : .5; l += Weit(g, felder[i - 1], f) * w; h += ((double)g.Z[f] - g.Z[felder[i - 1]]) * w; }
                if (i < n - 1 && !danach) { bool ganz = Sprung(i + 2) && g.Z[felder[i + 1]] <= g.Z[felder[i + 2]]; double w = ganz ? 1 : .5; l += Weit(g, f, felder[i + 1]) * w; h += ((double)g.Z[felder[i + 1]] - g.Z[f]) * w; }
                r[i] = new Glied(f, l * laengeMal, h);
            }
            return r;
        }
        for (int i = 0; i < n; i++)
        {
            double l = (i > 0 ? Weit(g, felder[i - 1], felder[i]) / 2 : 0) + (i < n - 1 ? Weit(g, felder[i], felder[i + 1]) / 2 : 0);
            r[i] = new Glied(felder[i], l * laengeMal, ((double)g.Z[felder[Math.Min(i + 1, n - 1)]] - g.Z[felder[Math.Max(i - 1, 0)]]) / 2);
        }
        return r;
    }

    /// <summary>Lager, Hütte, Sattel oder Gipfel auf dem Feld, sonst -1. Biwakplätze stehen in der Karte als Lager.</summary>
    private static int Platz(Gelaende g, int feld, Func<int, bool>? steht)
    {
        foreach (int o in g.OrteAmFeld(feld)) if (g.Orte[o].Art is "gipfel" or "huette" or "lager" or "scharte" && (steht is null || steht(o))) return o;
        return -1;
    }

    // ---- Einteilen (Vorlage etappen_probe.py) --------------------------------------------------------------------------------------------

    public readonly record struct Teil(int Glieder, double LaengeM, double Hoehenmeter, int Wert, int Gefahr, int Ort, double Minuten);

    /// <summary>Neue Stelle nach rund 100 m, beim Wechsel zwischen Gehen und Klettern, hinter einem Platz und am Rand einer Abseilstrecke.</summary>
    public static List<Teil> InStellen(IReadOnlyList<Rohglied> f, Etappenregeln r)
    {
        var aus = new List<Teil>();
        int n = 0, w = 0, g = 0, ort = -1; double l = 0, hm = 0; bool ab = false, allein = false;
        void Fertig() { aus.Add(new Teil(n, l, hm, w, g, ort, Minuten(l, hm, w, r))); n = 0; l = 0; hm = 0; w = 0; g = 0; ort = -1; }
        foreach (var x in f)
        {
            if (n > 0 && (l + x.LaengeM / 2 > r.StelleM || w >= 3 != x.Wert >= 3 || ort >= 0 || ab != x.Abseilen || allein || x.Allein)) Fertig();
            n++; l += x.LaengeM; hm += x.Hoehenmeter; w = Math.Max(w, x.Wert); g = Math.Max(g, x.Gefahr); if (x.Ort >= 0) ort = x.Ort; ab = x.Abseilen; allein = x.Allein;
        }
        if (n > 0) Fertig();
        return aus;
    }

    // Für die Einteilung gilt für alle dieselbe Zeit: gesichert, ein Punkt besser, heute
    private static readonly double[] KletterMinuten = { 42, 55, 65, 80, 95, 180, 360, 360 };
    internal static double KletterStunden(double meter, int wert) => meter / 100 * KletterMinuten[Math.Clamp(wert - 3, 0, KletterMinuten.Length - 1)] / 60;
    private static double Minuten(double l, double hm, int w, Etappenregeln r)
    {
        if (w >= 3) return l / 100 * KletterMinuten[w - 3];
        double a = Math.Abs(hm) / (hm > 0 ? r.BergaufM : r.BergabM) * 60, b = l / r.EbenM * 60;
        return Math.Max(a, b) + Math.Min(a, b) / 2;
    }

    private sealed class Lauf { public double L, Hm, Min; public int W, G, Ort = -1, N, Letzt; }

    public static List<Etappe> InEtappen(IReadOnlyList<Teil> st, Etappenregeln r)
    {
        var aus = new List<Lauf>(); Lauf? c = null;
        foreach (var s in st)
        {
            bool neu = c is not null && (c.Ort >= 0 || c.W >= 3 != s.Wert >= 3 || (s.Wert >= 3 && s.Wert >= c.W + r.NeuAbPunkten) || (c.W >= 3 && s.Wert <= c.Letzt - r.NeuAbPunkten && s.Wert <= c.W - r.NeuAbPunkten)
                || c.G >= r.GefahrAb != s.Gefahr >= r.GefahrAb || c.Min + s.Minuten > r.HoechstensMin);
            if (neu) { aus.Add(c!); c = null; }
            c ??= new Lauf();
            c.L += s.LaengeM; c.Hm += s.Hoehenmeter; c.Min += s.Minuten; c.W = Math.Max(c.W, s.Wert); c.G = Math.Max(c.G, s.Gefahr); c.Ort = s.Ort; c.Letzt = s.Wert; c.N++;
        }
        if (c is not null) aus.Add(c);
        // Zu kurze gehen im Nachbarn auf, außer sie sind schwerer oder gefährlicher als beide Nachbarn
        for (int i = 0; aus.Count > 1 && i < aus.Count;)
        {
            var e = aus[i];
            var nb = new List<Lauf>(); if (i > 0) nb.Add(aus[i - 1]); if (i + 1 < aus.Count) nb.Add(aus[i + 1]);
            if (e.Min < r.ZuKurzMin && !(nb.All(n => e.W >= n.W + r.NeuAbPunkten) || nb.All(n => e.G >= r.GefahrAb && r.GefahrAb > n.G)))
            {
                int j = i > 0 && (i == aus.Count - 1 || aus[i - 1].Ort < 0) ? i - 1 : i + 1;
                var (a, b) = j < i ? (aus[j], e) : (e, aus[j]);
                var n = new Lauf { L = a.L + b.L, Hm = a.Hm + b.Hm, Min = a.Min + b.Min, W = Math.Max(a.W, b.W), G = Math.Max(a.G, b.G), Ort = b.Ort, N = a.N + b.N, Letzt = a.Letzt };
                int v = Math.Min(i, j);
                aus.RemoveRange(v, 2); aus.Insert(v, n);
                i = 0;
            }
            else i++;
        }
        var erg = new List<Etappe>(aus.Count); int ab = 0;
        foreach (var e in aus) { erg.Add(new Etappe(ab, e.N, e.L, e.Hm, e.W, e.G, e.Ort, e.Min)); ab += e.N; }
        return erg;
    }
}
