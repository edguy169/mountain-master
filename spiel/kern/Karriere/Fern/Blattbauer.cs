using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Fern;

/// <summary>
/// Schreibt aus einer fertigen Karte ihr Etappenblatt (WM-E). Die Karte wird nur gelesen. Alles, was Zeit und Chance bestimmt, kommt unverändert mit, deshalb rechnet der Kern auf dem Blatt dasselbe wie auf der Karte.
/// </summary>
public static partial class Blattbauer
{
    /// <summary>Eine Linie, wie der Sucher sie findet, noch mit Feldnummern der Karte.</summary>
    public sealed record Rohlinie(string Id, string Ziel, int[] Felder, bool InDerWand, int Von = -1, int Nach = -1);

    /// <param name="linien">Mögliche neue Linien, siehe <see cref="Liniensucher"/>.</param>
    public static Etappenblatt Baue(Massiv m, Gelaende g, Lagerregeln lager, Linienregeln regeln, IReadOnlyList<Rohlinie> linien, IReadOnlyList<Einblick> einblicke, IEnumerable<int>? umwege = null, Wegplan? wege = null, IReadOnlySet<int>? nur = null) => Baue(m, g, lager, regeln, linien, einblicke, nur, g.Routen, umwege, wege);

    /// <summary>Die Wege hinunter und auf den Gipfel, die es auf der Karte gibt (FIX-13).</summary>
    /// <param name="Felder">Alle Felder, über die sie führen.</param>
    /// <param name="Obenauf">Zu jeder Route und Linie das Stück bis zum Gipfel, mit Nummern der Karte.</param>
    public sealed record Wegplan(IReadOnlySet<int> Felder, IReadOnlyDictionary<string, Bewegung.Gipfelstueck?> Obenauf);

    /// <param name="nur">Nur diese Felder statt allem, was an den Routen hängt.</param>
    private static Etappenblatt Baue(Massiv m, Gelaende g, Lagerregeln lager, Linienregeln regeln, IReadOnlyList<Rohlinie> linien, IReadOnlyList<Einblick> einblicke, IReadOnlySet<int>? nur, IReadOnlyList<Route> alleRouten, IEnumerable<int>? umwege = null, Wegplan? wege = null)
    {
        var drin = new bool[g.N]; void Dazu(IEnumerable<int> l) { foreach (int f in l) if (f >= 0) drin[f] = true; }
        if (nur is not null) Dazu(nur);
        else
        {
            foreach (var r in g.Routen) Dazu(r.Felder); foreach (var l in linien) Dazu(l.Felder); if (umwege is not null) Dazu(umwege.ToArray());
            // Wer woanders hinuntergeht, muss unten zurück zum Ausgangspunkt (P323). Hinunter geht es auf dem leichtesten Weg oder auf einer anderen Route mit demselben Ende
            var fuesse = new Dictionary<int, HashSet<int>>(); void Zurueck(int unten, int start) { if (unten == start) return; if (!fuesse.TryGetValue(unten, out var l)) fuesse[unten] = l = new(); l.Add(start); }
            foreach (var gruppe in g.Routen.Where(r => r.Felder.Length > 1).GroupBy(r => r.Felder[^1])) { var ab = gruppe.OrderByDescending(r => r.LeichtesterWeg).ThenBy(r => Math.Max(r.WertFels, r.WertEis)).ThenBy(r => r.LaengeM).Take(4).Select(r => r.Felder[0]).Distinct().ToArray(); foreach (int unten in ab) foreach (var r in gruppe) Zurueck(unten, r.Felder[0]); }
            foreach (var (unten, starts) in fuesse) foreach (var weg in Bewegung.Fussweg.Viele(g, unten, starts)) Dazu(weg);
            // Hinter einem Pendel führt der Rückweg gerade hinunter (P346)
            foreach (var kette in g.Routen.Select(r => r.Felder).Concat(linien.Select(l => l.Felder))) for (int i = 1; i < kette.Length; i++) if (kette[i] >= 0 && kette[i - 1] >= 0 && (g.PendelVon(kette[i - 1], kette[i]) is not null || !g.SindNachbarn(kette[i - 1], kette[i]))) Dazu(Bewegung.Fussweg.Abseilen(g, kette[i], kette.Take(i).ToHashSet()));
            // Der Gipfel und die Plätze gleich daneben gehören dazu, auch wenn eine Route kurz davor aufhört
            foreach (var o in g.Orte) if (o.Feld >= 0 && !drin[o.Feld] && g.Nachbarn(o.Feld).ToArray().Any(n => drin[n])) drin[o.Feld] = true;
        }
        if (wege is not null) Dazu(wege.Felder); var karte = Enumerable.Range(0, g.N).Where(f => drin[f]).ToArray(); int n = karte.Length; var nr = new Dictionary<int, int>(n); for (int i = 0; i < n; i++) nr[karte[i]] = i;

        var haenge = karte.Select(f => g.LawinenHang[f]).Where(h => h != 0).Distinct().OrderBy(h => h).ToArray(); var hang = Haenge(g, haenge.ToHashSet()); int ganz = n + haenge.Length;
        var alle = karte.Concat(Enumerable.Repeat(-1, haenge.Length)).ToArray();
        var spalten = new Dictionary<string, Array>(StringComparer.Ordinal);
        foreach (var (name, typ) in Massiv.Pflichtspalten)
            spalten[name] = typ switch { "f4" => Nimm(m.F4(name), alle), "u1" => Nimm(m.U1(name), alle), "u2" => Nimm(m.U2(name), alle), "u4" => Nimm(m.U4(name), alle), _ => throw new InvalidDataException(typ) };
        for (int i = 0; i < haenge.Length; i++)
        {
            var h = hang[haenge[i]]; int k = n + i; ((uint[])spalten["law_hang"])[k] = haenge[i]; ((float[])spalten["x"])[k] = (float)h.X; ((float[])spalten["y"])[k] = (float)h.Y;
            ((float[])spalten["z"])[k] = ((float[])spalten["zmin"])[k] = ((float[])spalten["zmax"])[k] = (float)h.Z; ((float[])spalten["flaeche"])[k] = 1e12f; ((byte[])spalten["richtung"])[k] = h.Richtung; ((byte[])spalten["steil"])[k] = 40; ((byte[])spalten["art"])[k] = Gelaende.Gehgelaende;
        }

        var paare = new List<NachbarPaar>(); var b = g.Berg;
        for (int i = 0; i < n; i++)
        {
            var nb = g.Nachbarn(karte[i]); int ab = b.NachbarVon[karte[i]];
            for (int k = 0; k < nb.Length; k++) if (nr.TryGetValue(nb[k], out int j) && j > i) paare.Add(new NachbarPaar { A = (uint)i, B = (uint)j, L = (ushort)Math.Clamp((int)b.Laenge[ab + k], 0, 65535), Dz = g.SchrittHoehe[ab + k] });
        }

        int[] Ins(int[] f) => f.Select(x => x < 0 ? -1 : nr[x]).ToArray();
        var routen = alleRouten.Select(r => r.ImBlatt(Ins(r.Felder))).ToArray();
        var orte = g.Orte.Where(o => o.Feld >= 0 && nr.ContainsKey(o.Feld)).Select((o, i) => o with { Nr = i, Feld = nr[o.Feld] }).ToArray();
        var enden = alleRouten.Where(r => r.Felder.Length > 1).Select(r => r.Felder[^1]).Concat(linien.Select(l => l.Felder[^1])).Distinct().Where(f => Wandende.Von(g, f, regeln) == Linienende.InDerWand).Select(f => nr[f]).OrderBy(f => f).ToArray();
        var talorte = Bewegung.Abstiegssuche.Talorte(g); var schutz = new byte[ganz]; for (int i = 0; i < n; i++) schutz[i] = (byte)((int)lager.Schutz(g, karte[i]) | (lager.Tal.ImTal(g, karte[i]) ? Gelaende.TalImBlatt : 0) | (talorte.Contains(karte[i]) ? Gelaende.TalortImBlatt : 0));
        Dictionary<string, Bewegung.Gipfelstueck?> Hinauf()
        {
            var o = new Dictionary<string, Bewegung.Gipfelstueck?>(StringComparer.Ordinal); if (wege is null) return o;
            foreach (var (id, s) in wege.Obenauf) { if (s is null) { o[id] = null; continue; } var da = g.Orte[s.Ort]; int ort = Array.FindIndex(orte, x => x.Feld == nr[da.Feld] && x.Name == da.Name && x.Art == da.Art); if (ort >= 0) o[id] = new(ort, Ins(s.Felder)); }
            return o;
        }
        return new Etappenblatt
        {
            Ordner = g.Ordner, Name = g.Name, Stueck = g.Stueck, Nr = m.Nr, Kartenversion = g.Version, KartenN = g.N, Suedhalbkugel = g.Suedhalbkugel, HauptwindGrad = g.HauptwindGrad, Baumgrenze = g.Baumgrenze, Schneegrenze = g.Schneegrenze,
            N = ganz, Hangfelder = haenge.Length, AufKarte = alle, Spalten = spalten, Schutz = schutz, WandEnden = enden, Verzeichnis = m.Verzeichnis.Where(p => p.Key is "baustein" or "boden" or "gestein").ToDictionary(p => p.Key, p => p.Value),
            Nachbarn = paare.ToArray(), Routen = routen, Orte = orte, Linien = linien.Select(l => Mass(g, l, Ins(l.Felder))).ToArray(), Obenauf = Hinauf(), Blickquelle = einblicke.ToArray,
        };
    }

    private static T[] Nimm<T>(T[] von, int[] felder) where T : struct { var r = new T[felder.Length]; for (int i = 0; i < r.Length; i++) if (felder[i] >= 0) r[i] = von[felder[i]]; return r; }

    private static Blattlinie Mass(Gelaende g, Rohlinie l, int[] imBlatt)
    {
        double lang = 0, hoch = 0, std = 0; int fels = 0, eis = 0, gefahr = 0;
        foreach (var x in Bewegung.Weg.Glieder(g, l.Felder, 1))
        {
            lang += x.LaengeM; if (x.Hoehenmeter > 0) hoch += x.Hoehenmeter; int f = x.Feld; fels = Math.Max(fels, g.Fels[f]); eis = Math.Max(eis, g.Eis[f]); gefahr = Math.Max(gefahr, Math.Max(g.StufeLawine[f], Math.Max(g.StufeStein[f], g.StufeSerac[f])));
            std += Bewegung.Weg.InStellen(new[] { new Bewegung.Rohglied(x.LaengeM, x.Hoehenmeter, Math.Max(g.Fels[f], g.Eis[f]), 0, -1) }, Grob)[0].Minuten / 60;
        }
        return new Blattlinie(l.Id, l.Ziel, imBlatt, fels, eis, gefahr, lang, hoch, std, l.InDerWand, l.Von, l.Nach);
    }
    internal static Bewegung.Etappenregeln Grob { get; set; } = null!;

    private readonly record struct Hang(double X, double Y, double Z, byte Richtung);

    /// <summary>Höhe und Richtung jedes Lawinenhangs, gemittelt über alle seine Felder auf der Karte, so wie der Schnee es braucht.</summary>
    private static Dictionary<uint, Hang> Haenge(Gelaende g, HashSet<uint> welche)
    {
        var s = welche.ToDictionary(h => h, _ => new double[7]);
        for (int f = 0; f < g.N; f++)
        {
            if (g.LawinenHang[f] is var h && h == 0 || !s.TryGetValue(h, out var a)) continue;
            double fl = g.Flaeche[f]; a[0] += fl; a[1] += fl * g.Z[f]; a[2] += g.X[f]; a[3] += g.Y[f]; a[4]++; if (g.Richtung[f] == 255) continue;
            var (si, co) = Math.SinCos(g.Richtung[f] * Math.PI / 90); a[5] += fl * si; a[6] += fl * co;
        }
        return s.ToDictionary(p => p.Key, p =>
        {
            var a = p.Value; double grad = (Math.Atan2(a[5], a[6]) * 180 / Math.PI + 360) % 360;
            return new Hang(a[2] / a[4], a[3] / a[4], a[1] / a[0], (byte)((int)Math.Round(grad / 2) % 180));
        });
    }
}
