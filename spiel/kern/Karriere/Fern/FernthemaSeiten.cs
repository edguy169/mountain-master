using System.Collections.Concurrent;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Fern;

/// <summary>
/// Was man an einem Berg von wo sieht, gerechnet aus dem Etappenblatt (FIX-9, Anfrage 43): In welcher Himmelsrichtung eine Route liegt, welche Bergseiten man von ihr sieht und wie gut man jede Seite im Schnitt von den bekannten Routen aus sieht (P223).
/// </summary>
internal sealed class Bergseiten
{
    public static readonly string[] Namen = { "nord", "ost", "sued", "west" };
    /// <summary>ANNAHME: Ab einem Viertel der Seite hat man ein Bild davon.</summary>
    private const double SiehtAb = .25;
    /// <summary>Von einer bekannten Route sieht man im Schnitt diesen Teil der Seite, 0 bis 1.</summary>
    public double[] Sicht { get; } = new double[4];
    private readonly Dictionary<string, (int Seite, int Sieht)> _routen = new(StringComparer.Ordinal);

    private readonly Dictionary<string, double> _waende = new(StringComparer.Ordinal);
    /// <summary>Wie hoch die Wand ist, durch die sie geht, 0, wenn sie mehr als zur Hälfte am Grat oder gar nicht durch eine Wand läuft. Gemessen wie bei der Direttissima am Berg.</summary>
    public double Wandhoehe(string route) => _waende.GetValueOrDefault(route);
    private static double Wand(Etappenblatt b, int[] felder)
    {
        var art = (byte[])b.Spalten["art"]; var wand = (ushort[])b.Spalten["wand"]; var grat = (byte[])b.Spalten["grat"]; var z = (float[])b.Spalten["z"]; var k = felder.Where(f => art[f] == Gelaende.Klettern).ToArray();
        return k.Length == 0 || k.Count(f => grat[f] > 0) * 2 > k.Length || k.Count(f => wand[f] > 0) * 2 < k.Length ? 0 : Math.Max(0, z[felder[^1]] - z[k[0]]);
    }
    public string SeiteVon(string route) => _routen.TryGetValue(route, out var r) ? Namen[r.Seite] : "";
    public bool? Sieht(string route, string seite) => _routen.TryGetValue(route, out var r) ? (r.Sieht >> Array.IndexOf(Namen, seite) & 1) != 0 : null;

    /// <summary>Die Himmelsrichtung, in die die meisten ihrer Felder schauen, dieselbe Teilung wie in <see cref="Routensicht.SeiteVon"/>.</summary>
    private static int Richtung(byte[] richtung, int[] felder) { var z = new int[4]; foreach (int f in felder) z[(richtung[f] * 2 + 45) % 360 / 90]++; return Array.IndexOf(z, z.Max()); }

    public Bergseiten(Etappenblatt b, string ziel)
    {
        var richtung = (byte[])b.Spalten["richtung"]; int linien = b.Linien.Length, routen = b.Routen.Length;
        // In den Einblicken zählt als Ziel erst die Linie und dann die Route, als Standort erst die Route und dann die Linie
        var seite = new int[linien + routen]; var je = new int[4]; Array.Fill(seite, -1); void Nimm(int nr, string id, string z, int[] felder) { if (z != ziel || felder.Length < 2) return; int s = seite[nr] = Richtung(richtung, felder); je[s]++; _routen.TryAdd(id, (s, 1 << s)); _waende[id] = Wand(b, felder); }
        for (int i = 0; i < linien; i++) Nimm(i, b.Linien[i].Id, b.Linien[i].Ziel, b.Linien[i].Felder); for (int i = 0; i < routen; i++) Nimm(linien + i, b.Routen[i].Id, b.Routen[i].Ziel, b.Routen[i].Felder);
        var sieht = new double[routen + linien, 4]; foreach (var e in b.Blickquelle()) if (seite[e.Linie] is >= 0 and var s) sieht[e.Route, s] += Math.Min(1, e.Direkt + e.Sichtbar);
        int bekannt = 0; for (int r = 0; r < routen + linien; r++)
        {
            string id = r < routen ? b.Routen[r].Id : b.Linien[r - routen].Id; bool zaehlt = r < routen && Weltgeschichte.VonFrueher(b.Routen[r]) && b.Routen[r].Felder.Length > 1; if (zaehlt) bekannt++;
            for (int s = 0; s < 4; s++) { double teil = je[s] == 0 ? 0 : sieht[r, s] / je[s]; if (zaehlt) Sicht[s] += teil; if (teil >= SiehtAb && _routen.TryGetValue(id, out var x)) _routen[id] = (x.Seite, x.Sieht | 1 << s); }
        }
        if (bekannt > 0) for (int s = 0; s < 4; s++) Sicht[s] /= bekannt;
    }
}

public sealed partial class Fernthema
{
    private static readonly ConcurrentDictionary<(Blattregal, string), Bergseiten> _seiten = new();
    private Bergseiten? Seiten(string ziel) => HatBlatt(ziel) ? _seiten.GetOrAdd((_regal, ziel), k => new Bergseiten(k.Item1.Hole(k.Item1.KarteVon(k.Item2)!), k.Item2)) : null;

    public override IReadOnlyList<string> SeitenNachSicht(string ziel) => Seiten(ziel) is { } s ? Bergseiten.Namen.Select((n, i) => (n, i)).OrderByDescending(x => s.Sicht[x.i]).ThenBy(x => x.i).Select(x => x.n).ToArray() : Array.Empty<string>();
    public override string SeiteVon(string ziel, string route) => Seiten(ziel)?.SeiteVon(route) ?? "";
    public double Wandhoehe(string ziel, string route) => Seiten(ziel)?.Wandhoehe(route) ?? 0;
    public double DirektAb => K.Regeln.Daten.Einmal(() => new Linien.Linienregeln(K.Regeln.Daten["linien"])).DirektWandAbM;
    public override bool? SiehtSeite(string ziel, string route, string seite) => Seiten(ziel)?.Sieht(route, seite);

    private readonly Dictionary<(string Route, int Jahr, int Monat, int Fels, int Eis), string[]> _packt = new();
    public IReadOnlyList<(string Route, bool VonFrueher)> Begangene(string karte) { if (_regal.Kopf(karte) is null) return Array.Empty<(string, bool)>(); var schon = Gegend(karte).Zustand.Begangen; return Blatt(karte).Routen.Where(r => !r.Versuch && (VonFrueher(r) || schon.ContainsKey(r.Id))).Select(r => (r.Id, VonFrueher(r))).ToArray(); }
    public int? SchwereAn(string karte, string route, int feld) => _regal.Kopf(karte) is not null && Blatt(karte) is var b && b.ImBlatt(feld) is >= 0 and var hier && b.Route(route) is { } r && Array.IndexOf(r.Felder, hier) >= 0 ? Math.Max(((byte[])b.Spalten["fels"])[hier], ((byte[])b.Spalten["eis"])[hier]) : null;
    public override IReadOnlyList<string>? Packt(string ziel, string route, int fels, int eis, DateOnly tag)
    {
        if (route.Length == 0 || !HatBlatt(ziel)) return null; var wann = (route, Math.Clamp(tag.Year, Startregeln.ErstesJahr, 2020), tag.Month, fels, eis); if (_packt.TryGetValue(wann, out var da)) return da;
        string karte = _regal.KarteVon(ziel)!; if (Blatt(karte).Route(route) is not { Felder.Length: > 1 }) return null; var k = Gegend(karte).Kern(K, _regal, ziel); var (auf, ab) = k.Wege(k.Gelaende!.Route(route)!); var rechnung = k.Unterwegs.Rechnung; var am = new DateOnly(wann.Item2, tag.Month, 15);
        var p = k.Lagerplaner.Packliste.Baue(Kern.Packliste.Felder(auf, rechnung, am), Kern.Packliste.Felder(ab, rechnung, am), new[] { ((double)fels, (double)eis), (fels, eis) }, am.Year); Raeume(); if (_packt.Count > 4000) _packt.Clear();
        return _packt[wann] = p.Zeilen.Where(z => z.Modell is not null && z.Menge > 0).Select(z => z.Teil).Distinct().ToArray();
    }
}
