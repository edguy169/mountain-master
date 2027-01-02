using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Fern;

// Ein Blatt mit dem, was in dieser Welt dazukam: neue Routen, die jemand geklettert ist, und Stücke, die es vorher nicht enthielt (P345, neue Routen im Spiel).
public sealed partial class Etappenblatt
{
    private Etappenblatt Mit(int n, int hang, int[] aufKarte, IReadOnlyDictionary<string, Array> spalten, byte[] schutz, int[] enden, NachbarPaar[] paare, Route[] routen, Bergort[] orte) => new()
    {
        Ordner = Ordner, Name = Name, Stueck = Stueck, Nr = Nr, Kartenversion = Kartenversion, KartenN = KartenN, Kartenstand = Kartenstand, Suedhalbkugel = Suedhalbkugel, HauptwindGrad = HauptwindGrad, Baumgrenze = Baumgrenze, Schneegrenze = Schneegrenze,
        N = n, Hangfelder = hang, AufKarte = aufKarte, Spalten = spalten, Schutz = schutz, WandEnden = enden, Verzeichnis = Verzeichnis, Nachbarn = paare, Routen = routen, Orte = orte, Linien = Linien, Obenauf = Obenauf, Blickquelle = () => Einblicke,
    };

    /// <summary>Dasselbe Blatt mit den Richtungen der Lawinen, wie sie jetzt auf der Karte stehen (WETTER Punkt 3). Sonst ändert sich daran nichts.</summary>
    public Etappenblatt MitRichtung(byte[] karte)
    {
        if (karte.Length != KartenN) throw new InvalidDataException("Das Blatt gehört zu einer anderen Fassung der Karte: " + Ordner);
        var s = Spalten.ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal); var alt = (byte[])s["law_richtung"]; var neu = (byte[])alt.Clone(); for (int i = 0; i < N - Hangfelder; i++) neu[i] = karte[AufKarte[i]]; s["law_richtung"] = neu;
        return Mit(N, Hangfelder, AufKarte, s, Schutz, WandEnden, Nachbarn, Routen, Orte);
    }

    public Etappenblatt MitStand(string stand) => new()
    {
        Ordner = Ordner, Name = Name, Stueck = Stueck, Nr = Nr, Kartenversion = Kartenversion, KartenN = KartenN, Kartenstand = stand, Suedhalbkugel = Suedhalbkugel, HauptwindGrad = HauptwindGrad, Baumgrenze = Baumgrenze, Schneegrenze = Schneegrenze,
        N = N, Hangfelder = Hangfelder, AufKarte = AufKarte, Spalten = Spalten, Schutz = Schutz, WandEnden = WandEnden, Verzeichnis = Verzeichnis, Nachbarn = Nachbarn, Routen = Routen, Orte = Orte, Linien = Linien, Obenauf = Obenauf, Blickquelle = () => Einblicke,
    };

    /// <summary>
    /// Das Blatt, auf dem gerechnet wird: Hinter den Routen stehen alle möglichen Linien als Routen, die noch keiner kennt. Hat jemand eine geklettert, steht bei ihr das Jahr, und ab dem nächsten kennt sie die Szene (P168).
    /// </summary>
    /// <param name="begangen">Zu einer Kennung, was man über die erste Begehung in dieser Welt weiß.</param>
    internal Etappenblatt ZumRechnen(Func<string, (int Jahr, string Name, string Wer)?> begangen)
    {
        var routen = new List<Route>(Routen.Length + Linien.Length); foreach (var r in Routen) routen.Add(begangen(r.Id) is { } b && (r.Jahr is not int j || b.Jahr < j) ? r.Begangen(b.Jahr, b.Wer) : r.OffenAmAnfang ? r.NochOffen() : r);
        foreach (var l in Linien) { var b = begangen(l.Id); routen.Add(NeueRoute(routen.Count, l.Id, l.Ziel, b?.Name ?? "", b?.Jahr, b?.Wer, l.Felder, l.Fels, l.Eis, l.LaengeM, l.Hoehenmeter)); }
        var neu = Mit(N, Hangfelder, AufKarte, Spalten, Schutz, WandEnden, Nachbarn, routen.ToArray(), Orte); neu.Grundblatt = this; return neu;
    }

    internal static Route NeueRoute(int nr, string id, string ziel, string name, int? jahr, string? wer, int[] felder, int fels, int eis, double laenge, double hoehe) => new()
    {
        Nr = nr, Id = id, Ziel = ziel, Name = name, Jahr = jahr, Vor1963 = false, Erstbegeher = wer, Versuch = false, LeichtesterWeg = false, Grad = null, WertFels = fels, WertEis = eis, Stufe = "", Wand = null, LaengeM = laenge, Hoehenmeter = hoehe,
        OhneLinie = false, GleichWie = null, Folgt = null, RangBis1962 = null, FreiBis1962 = null, Felder = felder, Abschnitte = Array.Empty<Abschnitt>(), Linie = Array.Empty<(double, double, double)>(),
    };

    /// <summary>Nimmt ein kleines Blatt derselben Karte dazu, etwa das einer Route, die der Spieler gerade neu geklettert ist. Gemeinsame Felder bleiben eines.</summary>
    internal Etappenblatt Vereint(Etappenblatt dazu)
    {
        if (dazu.Ordner != Ordner || dazu.KartenN != KartenN) throw new InvalidDataException("Das Stück gehört zu einer anderen Fassung der Karte: " + dazu.Ordner);
        int a = N - Hangfelder, b = dazu.N - dazu.Hangfelder; var karte = AufKarte.Take(a).Concat(dazu.AufKarte.Take(b)).Distinct().OrderBy(f => f).ToArray(); var hier = (uint[])Spalten["law_hang"]; var dort = (uint[])dazu.Spalten["law_hang"];
        var haenge = Enumerable.Range(a, Hangfelder).Select(i => (Hang: hier[i], Neu: false, Von: i)).Concat(Enumerable.Range(b, dazu.Hangfelder).Select(i => (Hang: dort[i], Neu: true, Von: i))).GroupBy(h => h.Hang).Select(h => h.First()).OrderBy(h => h.Hang).ToArray();
        int n = karte.Length, ganz = n + haenge.Length; var aus = new (bool Neu, int Feld)[ganz]; for (int i = 0; i < n; i++) aus[i] = ImBlatt(karte[i]) is >= 0 and var f ? (false, f) : (true, dazu.ImBlatt(karte[i])); for (int i = 0; i < haenge.Length; i++) aus[n + i] = (haenge[i].Neu, haenge[i].Von);
        var spalten = new Dictionary<string, Array>(StringComparer.Ordinal); foreach (var (name, typ) in Massiv.Pflichtspalten) spalten[name] = typ switch { "f4" => Reihe<float>(name), "u1" => Reihe<byte>(name), "u2" => Reihe<ushort>(name), "u4" => Reihe<uint>(name), _ => throw new InvalidDataException(typ) };
        T[] Reihe<T>(string name) { var x = (T[])Spalten[name]; var y = (T[])dazu.Spalten[name]; return Array.ConvertAll(aus, q => q.Neu ? y[q.Feld] : x[q.Feld]); }
        var nr = new Dictionary<int, int>(n); for (int i = 0; i < n; i++) nr[karte[i]] = i; int[] Um(Etappenblatt von, int[] felder) => Array.ConvertAll(felder, f => f < 0 ? -1 : nr[von.AufKarte[f]]);
        var paare = Nachbarn.Select(p => (Von: this, P: p)).Concat(dazu.Nachbarn.Select(p => (Von: dazu, P: p))).Select(x => { int p = nr[x.Von.AufKarte[x.P.A]], q = nr[x.Von.AufKarte[x.P.B]]; return new NachbarPaar { A = (uint)Math.Min(p, q), B = (uint)Math.Max(p, q), L = x.P.L, Dz = p < q ? x.P.Dz : (short)-x.P.Dz }; }).DistinctBy(p => (p.A, p.B)).OrderBy(p => p.A).ThenBy(p => p.B).ToArray();
        var routen = Routen.Select(r => r.ImBlatt(Um(this, r.Felder))).ToList(); foreach (var r in dazu.Routen) if (routen.All(x => x.Id != r.Id)) routen.Add(NeueRoute(routen.Count, r.Id, r.Ziel, r.Name, r.Jahr, r.Erstbegeher, Um(dazu, r.Felder), r.WertFels, r.WertEis, r.LaengeM, r.Hoehenmeter));
        var orte = Orte.Select(o => o with { Feld = nr[AufKarte[o.Feld]] }).ToArray(); var linien = Linien.Select(l => l with { Felder = Um(this, l.Felder) }).ToArray(); var enden = WandEnden.Select(f => nr[AufKarte[f]]).Concat(dazu.WandEnden.Select(f => nr[dazu.AufKarte[f]])).Distinct().OrderBy(f => f).ToArray();
        Dictionary<string, Bewegung.Gipfelstueck?> Zusammen()
        {
            var o = Obenauf.ToDictionary(p => p.Key, p => p.Value is { } s ? s with { Felder = Um(this, s.Felder) } : null, StringComparer.Ordinal);
            foreach (var (id, s) in dazu.Obenauf) { if (o.ContainsKey(id)) continue; if (s is null) { o[id] = null; continue; } int f = nr[dazu.AufKarte[dazu.Orte[s.Ort].Feld]], ort = Array.FindIndex(orte, x => x.Feld == f && x.Art == "gipfel"); if (ort >= 0) o[id] = new(ort, Um(dazu, s.Felder)); }
            return o;
        }
        // Die Einblicke zählen erst die Routen, dann die Linien. Kommt eine Route dazu, rücken die Linien weiter
        int mehr = routen.Count - Routen.Length; var vorher = this; int alt = Routen.Length; Einblick[] Blicke() => mehr == 0 ? vorher.Einblicke : Array.ConvertAll(vorher.Einblicke, e => e.Route < alt ? e : e with { Route = e.Route + mehr });
        return new Etappenblatt
        {
            Ordner = Ordner, Name = Name, Stueck = Stueck, Nr = Nr, Kartenversion = Kartenversion, KartenN = KartenN, Kartenstand = Kartenstand, Suedhalbkugel = Suedhalbkugel, HauptwindGrad = HauptwindGrad, Baumgrenze = Baumgrenze, Schneegrenze = Schneegrenze, N = ganz, Hangfelder = haenge.Length,
            AufKarte = karte.Concat(Enumerable.Repeat(-1, haenge.Length)).ToArray(), Spalten = spalten, Schutz = Array.ConvertAll(aus, q => q.Neu ? dazu.Schutz[q.Feld] : Schutz[q.Feld]), WandEnden = enden, Verzeichnis = Verzeichnis, Nachbarn = paare, Routen = routen.ToArray(), Orte = orte, Linien = linien, Obenauf = Zusammen(), Blickquelle = Blicke,
        };
    }
}

public static partial class Blattbauer
{
    /// <summary>
    /// Der Spieler, oder jemand in seiner Nähe, ist auf der geladenen Karte eine neue Route gegangen. Ihr Blatt entsteht sofort, dazu kommen die Nachbarfelder, die schon im Blatt der Karte stehen, damit beides aneinanderpasst.
    /// </summary>
    internal static Etappenblatt FuerRoute(Massiv m, Gelaende g, Lagerregeln lager, Linienregeln regeln, Etappenblatt? basis, string id, string ziel, string name, int jahr, string wer, IReadOnlyList<int> felder)
    {
        var drin = felder.ToHashSet(); if (basis is not null) foreach (int f in felder) foreach (int n in g.Nachbarn(f)) if (basis.ImBlatt(n) >= 0) drin.Add(n);
        double lang = 0, hoch = 0; foreach (var x in Bewegung.Weg.Glieder(g, felder.ToArray(), 1)) { lang += x.LaengeM; hoch += Math.Max(0, x.Hoehenmeter); }
        var r = Etappenblatt.NeueRoute(0, id, ziel, name, jahr, wer, felder.ToArray(), felder.Max(f => (int)g.Fels[f]), felder.Max(f => (int)g.Eis[f]), lang, hoch);
        return Baue(m, g, lager, regeln, Array.Empty<Rohlinie>(), Array.Empty<Einblick>(), drin, new[] { r });
    }
}
