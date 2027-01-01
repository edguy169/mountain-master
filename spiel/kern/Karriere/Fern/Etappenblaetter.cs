using MountainMaster.Kern.Linien;

namespace MountainMaster.Kern.Karriere.Fern;

/// <summary>Schreibt das Blatt zu der Karte, die ein Rechenkern gerade geladen hat.</summary>
public static class Etappenblaetter
{
    /// <summary>Die Prüfzahl einer Karte auf der Platte.</summary>
    public static string Kartenstand(string ordner)
    {
        using var h = System.Security.Cryptography.IncrementalHash.CreateHash(System.Security.Cryptography.HashAlgorithmName.SHA256);
        foreach (string f in new[] { "felder.mmf", "nachbarn.mmn", "routen.json", "orte.json" }) if (File.Exists(Path.Combine(ordner, f))) h.AppendData(Dateizugriff.LiesAlles(Path.Combine(ordner, f))); return Convert.ToHexString(h.GetHashAndReset(), 0, 8);
    }

    public static Etappenblatt Baue(Spielkern k, bool mitLinien = true, Action<string>? sage = null) => OhneWetter(() => Schreibe(k, mitLinien, sage));
    private static Etappenblatt OhneWetter(Func<Etappenblatt> tun) { Welt.WeltAmBerg.Notzone = "BERNESE_ALPS"; try { return tun(); } finally { Welt.WeltAmBerg.Notzone = null; } }
    private static Etappenblatt Schreibe(Spielkern k, bool mitLinien, Action<string>? sage)
    {
        var m = k.Massiv ?? throw new InvalidOperationException("Keine Karte geladen"); var g = k.Gelaende!; var regeln = new Linienregeln(k.Daten!["linien"]); Blattbauer.Grob = new Bewegung.Bewegungsregeln(k.Daten["bewegung"], k.Daten["entscheiden_am_berg"]).Etappen;
        var linien = mitLinien ? Liniensucher.Suche(k, sage) : new(); var einblicke = mitLinien ? Liniensucher.Einblicke(k, linien) : new();
        return Blattbauer.Baue(m, g, k.Lagerregeln, regeln, linien, einblicke, Umwege(k, sage), Wege(k, linien));
    }

    /// <summary>Dasselbe mit den Linien, die schon in einem Blatt dieser Karte stehen. Gesucht wird nicht noch einmal, das dauert am längsten.</summary>
    public static Etappenblatt BaueMitLinienAus(Spielkern k, Etappenblatt alt, Action<string>? sage = null) => OhneWetter(() => SchreibeMitLinienAus(k, alt, sage));
    private static Etappenblatt SchreibeMitLinienAus(Spielkern k, Etappenblatt alt, Action<string>? sage)
    {
        var m = k.Massiv ?? throw new InvalidOperationException("Keine Karte geladen"); var g = k.Gelaende!; if (alt.Ordner != g.Ordner || alt.KartenN != g.N) throw new InvalidDataException("Das Blatt gehört zu einer anderen Fassung der Karte"); var regeln = new Linienregeln(k.Daten!["linien"]); Blattbauer.Grob = new Bewegung.Bewegungsregeln(k.Daten["bewegung"], k.Daten["entscheiden_am_berg"]).Etappen;
        var linien = alt.Linien.Select(l => new Blattbauer.Rohlinie(l.Id, l.Ziel, Array.ConvertAll(l.Felder, f => alt.AufKarte[f]), l.InDerWand, l.Von, l.Nach)).ToList(); k.BaueWelt(1963, 1); var blicke = Liniensucher.Einblicke(k, linien); return Blattbauer.Baue(m, g, k.Lagerregeln, regeln, linien, blicke, Umwege(k, sage), Wege(k, linien));
    }

    /// <summary>Dasselbe Blatt, nur mit den Wegen hinunter und auf den Gipfel dazu (FIX-13). Linien, Umwege und Einblicke bleiben, wie sie sind.</summary>
    public static Etappenblatt BaueMitWegen(Spielkern k, Etappenblatt alt) => OhneWetter(() =>
    {
        var m = k.Massiv ?? throw new InvalidOperationException("Keine Karte geladen"); var g = k.Gelaende!; if (alt.Ordner != g.Ordner || alt.KartenN != g.N || alt.Routen.Length != g.Routen.Count || alt.Routen.Where((r, i) => r.Id != g.Routen[i].Id).Any()) throw new InvalidDataException("Das Blatt gehört zu einer anderen Fassung der Karte");
        var regeln = new Linienregeln(k.Daten!["linien"]); Blattbauer.Grob = new Bewegung.Bewegungsregeln(k.Daten["bewegung"], k.Daten["entscheiden_am_berg"]).Etappen; var linien = alt.Linien.Select(l => new Blattbauer.Rohlinie(l.Id, l.Ziel, Array.ConvertAll(l.Felder, f => alt.AufKarte[f]), l.InDerWand, l.Von, l.Nach)).ToList();
        return Blattbauer.Baue(m, g, k.Lagerregeln, regeln, linien, alt.Einblicke, null, Wege(k, linien), alt.AufKarte.Take(alt.N - alt.Hangfelder).ToHashSet());
    });

    /// <summary>
    /// Zu jeder Route und Linie, wie es auf den Gipfel geht und wo man hinunterkommt, gesucht auf der Karte. Einmal kennt man alle Routen, dann die, die man 1963, 1980, 2000 und 2020 kennt, und einmal ist kein Seil dabei.
    /// </summary>
    private static Blattbauer.Wegplan Wege(Spielkern k, IReadOnlyList<Blattbauer.Rohlinie> linien)
    {
        var bekannt = new[] { 2020, 2000, 1980, 1963 }.Select(j => { k.BaueWelt(j, 1); return k.Gelaende!.Routen.Where(r => k.Welt!.Jahr.Kennt(r.Nr)).Select(r => r.Nr).ToHashSet(); }).ToArray();          // dazwischen kommen Routen dazu, auf denen es kürzer hinuntergeht
        k.BaueWelt(1963, 1); var g = k.Gelaende!; var regeln = k.Unterwegs.Regeln; var felder = new HashSet<int>(); var oben = new Dictionary<string, Bewegung.Gipfelstueck?>(StringComparer.Ordinal); var schon = new HashSet<(int, int)>();
        foreach (var r in g.Routen) if (r.Felder.Length > 1 && r.Felder.All(f => f >= 0)) Eine(r.Id, r.Felder, k.ZumGipfel(Bewegung.Weg.Auf(g, r, regeln)), true);
        foreach (var l in linien) Eine(l.Id, l.Felder, k.ZumGipfelNach(l.Ziel, l.Felder), false);
        return new(felder, oben);
        void Eine(string id, int[] kette, Bewegung.Gipfelstueck? s, bool route)
        {
            oben[id] = s; if (s is not null) { felder.UnionWith(s.Felder); felder.Add(g.Orte[s.Ort].Feld); } if (k.EndetInDerWand(kette[^1])) return; var auf = s is { Felder.Length: > 1 } ? kette.Concat(s.Felder.Skip(1)).ToArray() : kette;
            // Neue Linien mit demselben Anfang und Ende kommen auf demselben Weg hinunter oder auf ihrem eigenen, der ohnehin im Blatt steht
            if (!route && !schon.Add((auf[0], auf[^1]))) return;
            foreach (var (kennt, seil) in new (Func<Route, bool>, bool)[] { (_ => true, true), (r => bekannt[0].Contains(r.Nr), true), (r => bekannt[1].Contains(r.Nr), true), (r => bekannt[2].Contains(r.Nr), true), (r => bekannt[3].Contains(r.Nr), true), (_ => true, false) }.Take(route ? 6 : 1)) if (Bewegung.Abstiegssuche.Suche(g, auf, r => kennt(r) || r.Id == id, regeln, seil) is { } w) felder.UnionWith(w);
        }
    }

    private const int Koepfe = 12;
    /// <summary>
    /// Wer unterwegs merkt, dass es ihm vorn zu schwer oder zu gefährlich ist, geht um die Stelle herum (P333). Diese Umwege führen über Felder neben der Route, die ohne sie auf dem Blatt fehlten.
    /// Gesucht werden sie genau wie am Berg, von zwölf ausgedachten Leuten je Route, vom Anfänger bis zum Könner und in drei verschiedenen Jahren.
    /// </summary>
    private static HashSet<int> Umwege(Spielkern k, Action<string>? sage)
    {
        var aus = new HashSet<int>(); var g = k.Gelaende!; var w = new Zufall("umwege"); var alle = k.Eigenschaften; int zahl = 0; var uhr = System.Diagnostics.Stopwatch.StartNew(); int nr = 0;
        foreach (int jahr in new[] { 1963, 1985, 2015 })
        {
            k.BaueWelt(jahr, 1); var plan = k.Linienplaner;
            for (int kopf = 0; kopf < Koepfe / 3; kopf++)
            {
                int koennen = 4 + kopf * 5 / 3; var kartei = new Kartei(); var wer = NeuerKletterer.AusVorlage(k.Anlage, kartei, w, new Vorlage((kopf & 1) == 0 ? Schwerpunkt.EisMixed : Schwerpunkt.FelsBigWall, Vorlagenstufe.ImLandVorn), jahr).Fertig(kartei, w); for (int f = 0; f < 10; f++) wer.Koennen[f] = (byte)Math.Clamp(koennen + (int)w.RandRange(3) - 1, 1, 10);
                foreach (var r in g.Routen)
                {
                    if (r.Felder.Length < 4 || r.OhneLinie || r.Felder.Any(f => f < 0)) continue; wer.Nummer = 900_000 + ++nr; var karte = k.Welt!.Karte(wer.Nummer); var linie = Linie.Aus(r); var p = Plankopf.Von(wer, alle, (kopf & 1) == 0);
                    foreach (var m in plan.Markiere(linie, karte, p, 180)) foreach (var u in plan.Umwege(linie, m, karte, p, 180)) { zahl++; aus.UnionWith(u.Linie.Felder); } k.Welt.Vergiss(wer.Nummer);
                }
            }
        }
        sage?.Invoke($"{zahl} Umwege in {uhr.Elapsed.TotalSeconds:0.0} s, {aus.Count} Felder"); return aus;
    }
}
