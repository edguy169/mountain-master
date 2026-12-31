using System.Globalization;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using MountainMaster.Kern;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.Welt;

/// <summary>Das Testgelände der Everest-Südseite aus verfahren/spiel/everest_sued_60m.npz, gebaut wie in karte_probe.py.</summary>
internal sealed class Testgelaende
{
    public required Berg Berg { get; init; }
    public required int Breite { get; init; }
    public required Dictionary<string, int> Orte { get; init; }

    private static (int[] Form, byte[] Roh) Npy(ZipArchive z, string name)
    {
        using var s = z.GetEntry(name + ".npy")!.Open();
        using var m = new MemoryStream();
        s.CopyTo(m);
        var b = m.ToArray();
        int kopf = b[6] == 1 ? BitConverter.ToUInt16(b, 8) : (int)BitConverter.ToUInt32(b, 8), ab = (b[6] == 1 ? 10 : 12) + kopf;
        string text = Encoding.Latin1.GetString(b, 10, kopf);
        var form = Regex.Match(text, @"'shape': \(([^)]*)\)").Groups[1].Value.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Select(x => int.Parse(x, CultureInfo.InvariantCulture)).ToArray();
        return (form, b[ab..]);
    }

    public static Testgelaende Lade()
    {
        using var datei = File.OpenRead(Path.Combine(Ort.Wurzel(), "verfahren", "spiel", "everest_sued_60m.npz"));
        using var zip = new ZipArchive(datei);
        var (form, zr) = Npy(zip, "z");
        int h = form[0], w = form[1], n = h * w;
        var z = MemoryMarshal.Cast<byte, short>(zr).ToArray();
        var s = Npy(zip, "s").Roh; var g = Npy(zip, "g").Roh;
        var orte = MemoryMarshal.Cast<byte, long>(Npy(zip, "orte").Roh).ToArray();
        var (nf, nr) = Npy(zip, "namen");
        int lang = nr.Length / nf[0];
        var namen = Enumerable.Range(0, nf[0]).Select(i => Encoding.UTF32.GetString(nr, i * lang, lang).TrimEnd('\0')).ToArray();
        var von = new List<int>(); var nach = new List<int>(); var std = new List<double>(); var weit = new List<double>();
        foreach (var (oy, ox) in new[] { (0, 1), (1, 0), (1, 1), (1, -1), (0, -1), (-1, 0), (-1, -1), (-1, 1) })
        {
            double l = 60 * Math.Sqrt(oy * oy + ox * ox);
            for (int y = Math.Max(0, -oy); y < h - Math.Max(0, oy); y++)
                for (int x = Math.Max(0, -ox); x < w - Math.Max(0, ox); x++)
                {
                    int a = y * w + x, b = (y + oy) * w + x + ox;
                    double dz = z[b] - z[a];
                    von.Add(a); nach.Add(b); weit.Add(l); std.Add(l / 3500 + Math.Max(dz, 0) / 350 + Math.Max(-dz, 0) / 900);
                }
        }
        var schwer = s.Take(n).Select(x => (byte)(x < 30 ? 1 : x < 40 ? 2 : x < 50 ? 3 : x < 60 ? 5 : x < 70 ? 6 : 8)).ToArray();
        return new Testgelaende
        {
            Breite = w, Orte = namen.Select((x, i) => (x, (int)(orte[2 * i] * w + orte[2 * i + 1]))).ToDictionary(x => x.x, x => x.Item2),
            Berg = Berg.AusSchritten(von.ToArray(), nach.ToArray(), std.ToArray(), weit.ToArray(), schwer, g.Take(n).Select(x => (float)x).ToArray(), z.Select(x => (float)x).ToArray(), s.Take(n).Select(x => x < 20).ToArray()),
        };
    }

    /// <summary>Freie Sicht im Raster, wie sieht() in karte.py.</summary>
    public bool Sieht(int von, int feld)
    {
        var (y0, x0) = Math.DivRem(von, Breite); var (y1, x1) = Math.DivRem(feld, Breite);
        int n = Math.Max(Math.Abs(y1 - y0), Math.Abs(x1 - x0));
        for (int i = 1; i < n; i++)
        {
            double t = i * (1.0 / n);
            int y = (int)Math.Round(y0 + (y1 - y0) * t), x = (int)Math.Round(x0 + (x1 - x0) * t);
            if (Berg.Hoehe[y * Breite + x] > (double)Berg.Hoehe[von] + 12 + ((double)Berg.Hoehe[feld] - Berg.Hoehe[von]) * t) return false;
        }
        return true;
    }
}

/// <summary>Die eigene Karte in den Lagen von karte_probe.py: Schätzung, Auswege, alter Stand, Erzählen, Suchen, neue Linien, unterwegs, El Capitan (S1.4).</summary>
public sealed class KarteProbe : IProbe
{
    public string Name => "karte";
    public string Grenze => "test";
    public string PythonSkript => "spiel/kern.tests/Welt/karte_vergleich.py";
    public string Referenz => "karte_referenz.json";
    public bool BrauchtNumpy => true;

    public static readonly Lazy<Wissensregeln> Regeln = new(() => new Wissensregeln(JahrTests.Daten["wissen_und_wege"], JahrTests.Daten["wissen_lernen"]));

    private static string Summe(IEnumerable<int> l) => Probenhilfe.Summe(l.ToArray())[..16];
    private static JsonNode B(double x) => Probenhilfe.Bits(x);
    private static JsonArray Linien(IEnumerable<Linie> l) =>
        new(l.Select(r => (JsonNode?)new JsonArray(r.Felder.Length, Summe(r.Felder), B(r.Stunden), B(r.Gefahr), B(r.Schwerste), B(r.Grau), Probenhilfe.Liste(r.Luecken.Select(x => x.Length)), r.Geht)).ToArray());

    // Die Chance, jemanden zu finden, gehört zu S4.4. Hier nur für den Vergleich, wie findet_vermissten in entscheiden.py
    private static double FindetVermissten(double orient, double ueberleben, double ort, double stunden, string wetter)
    {
        var s = JahrTests.Daten["entscheiden_am_berg"].GetProperty("suche_vermisst");
        double Z(string n) => s.GetProperty(n).GetDouble();
        return Math.Max(.015, Math.Min(.94, Z("grund") + Z("orientierung") * orient + Z("ueberleben") * ueberleben + Z("ort_bekannt") * ort + Z("stunde") * Math.Min(Z("stunden_max"), stunden) - s.GetProperty("wetter").GetProperty(wetter).GetDouble()));
    }

    public JsonObject Lauf(bool voll)
    {
        var regeln = Regeln.Value;
        var t = Testgelaende.Lade();
        var b = t.Berg;
        var o = t.Orte;
        int w = t.Breite;
        var eingabe = JsonNode.Parse(File.ReadAllText(Path.Combine(Ort.Wurzel(), "spiel", "kern.tests", "Welt", "karte_eingabe.json")))!["fotos"]!;
        int[] Foto(string anteil) { var bit = Convert.FromBase64String(eingabe[anteil]!.GetValue<string>()); return Enumerable.Range(0, b.N).Where(f => (bit[f >> 3] >> (7 - (f & 7)) & 1) != 0).ToArray(); }
        var suche = new Wegsuche(b, regeln) { FesteSchrittlaenge = 60 };
        EigeneKarte Alles(string name) { var a = new EigeneKarte(b, name); a.Lerne(Enumerable.Range(0, b.N), 3); return a; }
        var normal = new Blick(Fels: 6, Eis: 7);
        var st = new[] { o["basis"], o["lager1"], o["lager2"], o["lhotse"], o["suedsattel"], o["gipfel"] };
        var alles = Alles("alles");
        var liste = new List<int>();
        for (int i = 0; i + 1 < st.Length; i++) liste.AddRange(suche.Wege(alles, normal, st[i], st[i + 1], true, wieviele: 1, grauEgal: true)[0].Felder.Skip(i == 0 ? 0 : 1));
        var linie = liste.ToArray();
        EigeneKarte Szene(string name, string anteil) { var k = new EigeneKarte(b, name); k.Lerne(Foto(anteil), 1); k.Lerne(linie, 2); return k; }

        var r = new JsonObject { ["normalweg"] = new JsonArray(linie.Length, Summe(linie)) };
        int i0 = Array.IndexOf(linie, o["lager2"]), i1 = Array.IndexOf(linie, o["lhotse"]);
        var kaputt = linie[(i0 + 6)..(i1 + 1)];
        var ka = kaputt.ToHashSet();
        for (int k = 0; k < kaputt.Length; k += 3)
            for (int f = 0; f < b.N; f++) if (Math.Abs(f / w - kaputt[k] / w) <= 4 && Math.Abs(f % w - kaputt[k] % w) <= 4) ka.Add(f);
        ka.Remove(o["lager2"]);
        r["lawine"] = new JsonArray(ka.Count, Summe(ka.OrderBy(f => f)));
        var lager = st[1..^1];

        var karten = new Dictionary<string, EigeneKarte> { ["normalweg"] = Szene("a", "0"), ["fotos_40"] = Szene("b", "0.4"), ["fotos_85"] = Szene("c", "0.85"), ["fernglas"] = Szene("d", "0.4") };
        var q = Enumerable.Range(0, b.N).Where(f => { double dy = f / w - o["lager2"] / w, dx = f % w - o["lager2"] % w; return Math.Sqrt(dy * dy + dx * dx) < 45 && t.Sieht(o["lager2"], f); }).ToArray();
        karten["fernglas"].Lerne(q, 2);
        r["vom_lager_2"] = new JsonArray(q.Length, Summe(q));
        karten["alles"] = Alles("x");
        var schaetzt = new JsonObject(); var auswege = new JsonObject();
        string Schaetzung(EigeneKarte k, Blick p, int tag)
        {
            suche.Lies(k, p, tag);
            using var h = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            h.AppendData(MemoryMarshal.AsBytes(suche.Schwer.AsSpan())); h.AppendData(MemoryMarshal.AsBytes(suche.Gefahr.AsSpan()));
            return Convert.ToHexStringLower(h.GetHashAndReset());
        }
        foreach (var (n, k) in karten)
        {
            foreach (int f in lager) k.Erfaehrt(Wegsuche.Lager(f), Wegsuche.Steht, 10);
            k.Erfaehrt(Wegsuche.Lager(o["lhotse"]), Wegsuche.Weg, 30);
            k.Passiert(ka, 30, Abgang.Lawine, regeln);
            foreach (var (e, zug) in new[] { ("", Zug.Keiner), ("vorsichtig", Zug.Vorsichtig), ("waghalsig,abenteuerlustig", Zug.Waghalsig | Zug.Abenteuerlustig), ("pessimistisch", Zug.Pessimistisch), ("optimistisch", Zug.Optimistisch) })
            {
                var p = normal with { Zuege = zug };
                schaetzt[n + "|" + e] = new JsonArray(Schaetzung(k, p, 30), Schaetzung(k, p, 99));
                if (e.EndsWith("mistisch")) continue;
                auswege[n + "|" + e] = new JsonArray(suche.Auswege(k, p, o["basis"], o["gipfel"], linie, lager, ka, 30, true).Select(a => (JsonNode?)new JsonArray((int)a.Art, B(a.Tage), B(a.Gefahr), a.Felder.Length, Summe(a.Felder))).ToArray());
            }
        }
        r["schaetzt"] = schaetzt; r["auswege"] = auswege;

        var alt = new JsonObject();
        foreach (bool funk in new[] { true, false })
        {
            var ich = Szene("m", "0.4"); var bote = Szene("n", "0.4");
            string l3 = Wegsuche.Lager(o["lhotse"]);
            foreach (int f in lager) ich.Erfaehrt(Wegsuche.Lager(f), Wegsuche.Steht, 10);
            bote.Erfaehrt(l3, Wegsuche.Weg, 30);
            var tage = new JsonArray();
            for (int tag = 30; tag <= 33; tag++)
            {
                if (tag >= (funk ? 30 : 32)) ich.ErzaehltVon(bote, dinge: new[] { l3 });
                bool weg = ich.Staende[l3].Zustand == Wegsuche.Weg;
                tage.Add((JsonNode)new JsonArray(weg, B(suche.Auswege(ich, normal, o["basis"], o["gipfel"], linie, lager, weg ? ka : new HashSet<int>(), tag, true)[0].Tage)));
            }
            alt[funk ? "funk" : "ohne"] = tage;
        }
        r["alter_stand"] = alt;

        var x = new EigeneKarte(b, "x"); var y = Alles("y");
        x.ErzaehltVon(y); x.Erfaehrt("seil", "kaputt", 5); y.Erfaehrt("seil", "gut", 3); x.ErzaehltVon(y);
        var teil = new EigeneKarte(b, "t");
        teil.ErzaehltVon(Szene("u", "0.85"), .5, wurf: new Zufall(11));
        var ts = Enumerable.Range(0, b.N).Select(f => (byte)teil.Schwierigkeit(f)).ToArray();
        var tg = Enumerable.Range(0, b.N).Select(f => (byte)teil.Gefahr(f)).ToArray();
        r["erzaehlen"] = new JsonArray(Enumerable.Range(0, b.N).Max(f => (int)x.Schwierigkeit(f)), Enumerable.Range(0, b.N).Min(f => (int)x.Schwierigkeit(f)), new JsonArray(x.Staende["seil"].Zustand, x.Staende["seil"].Tag),
            Probenhilfe.Liste(Enumerable.Range(0, 4).Select(i => ts.Count(v => v == i))), Probenhilfe.Liste(Enumerable.Range(0, 4).Select(i => tg.Count(v => v == i))), Probenhilfe.Summe(ts));

        var suchen = new JsonObject();
        foreach (var (n, zustand, wo, li, seit) in new[] { ("heute", Wegsuche.Gesehen, "suedsattel", linie, 0), ("plan", Wegsuche.Meldung, "lager2", linie, 1), ("richtung_1", Wegsuche.Meldung, "lager2", null, 1), ("richtung_3", Wegsuche.Meldung, "lager2", null, 3), ("nichts", "", "", null, 1) })
        {
            var k = Szene("s", "0.4");
            if (zustand != "") k.Erfaehrt(Wegsuche.Gruppe("A"), zustand, 30, feld: o[wo]);
            var (fe, ort) = suche.WoSuchen(k, "A", li, 30 + seit);
            var z = new JsonArray(fe.Count, Summe(fe.OrderBy(f => f)), B(ort));
            double Findet(string wt, out int zahl) { var (a, l) = suche.SucheAb(k, fe, 4, wt); zahl = l.Count; return l.Count == 0 ? 0 : Math.Round(FindetVermissten(6, 6, ort, 4, wt) * a, 12); }
            foreach (string wt in new[] { "gut", "schnee", "nebel" }) { k.Abgesucht.Clear(); z.Add(B(Findet(wt, out int zahl))); z.Add(zahl); }
            k.Abgesucht.Clear();
            for (int i = 0; i < 3; i++) z.Add(B(Findet("gut", out _)));
            suchen[n] = z;
        }
        r["suchen"] = suchen;

        r["neue_linien"] = new JsonObject(karten.Select(p => KeyValuePair.Create(p.Key, (JsonNode?)Linien(suche.Wege(p.Value, normal, o["basis"], o["suedsattel"], true)))));
        double[] stufen = { 0, .00001, .00003, .0001, .0003, .0008, .002, .005, .01, .02, .04 };
        var rest = linie[i0..(Array.IndexOf(linie, o["suedsattel"]) + 1)];
        var unterwegs = new JsonObject();
        foreach (var (n, k) in karten)
            foreach (var (e, zug) in new[] { ("", Zug.Keiner), ("vorsichtig", Zug.Vorsichtig), ("waghalsig", Zug.Waghalsig) })
                unterwegs[n + "|" + e] = new JsonArray(suche.Unterwegs(k, normal with { Zuege = zug }, o["lager2"], o["suedsattel"], o["lager1"], rest, g => stufen[(int)Math.Round(g)], 30, 10, true)
                    .Select(m => (JsonNode?)new JsonArray((int)m.Art, B(m.Stunden), B(m.Chance), B(m.Summe), m.Nacht, m.ZumZiel, Summe(m.Felder))).ToArray());
        r["unterwegs"] = unterwegs;

        var yo = Probenhilfe.Gelaende(Ort.Yosemite);
        var cap = yo.Routen.Where(v => v.Wand == "e01elcap" && v.Felder.Length > 0).ToArray();
        var nose = cap.First(v => v.Name == "The Nose");
        int s0 = nose.Felder[0], s1 = nose.Felder[^1];
        var wand = Enumerable.Range(0, yo.N).Where(f => Math.Abs(yo.X[f] - yo.X[s0]) < 1500 && Math.Abs(yo.Y[f] - yo.Y[s0]) < 1200).ToArray();
        void Alte(EigeneKarte k) { foreach (var v in cap) if (v.Jahr <= 1963) k.Lerne(v.Felder, 2); }
        var ys = new Wegsuche(yo.Berg, regeln) { FesteSchrittlaenge = 60 };
        var ec = new JsonObject();
        foreach (var (n, tun) in new (string, Action<EigeneKarte>)[] { ("nose", k => k.Lerne(nose.Felder, 2)), ("routen_1963", Alte), ("dazu_fotos", k => { k.Lerne(wand, 1); Alte(k); }), ("alles", k => k.Lerne(Enumerable.Range(0, yo.N), 3)) })
            foreach (int fe in new[] { 8, 5 })
            {
                var k = new EigeneKarte(yo.Berg, n);
                tun(k);
                ec[$"{n}|{fe}"] = Linien(ys.Wege(k, new Blick(Fels: fe), s0, s1, false));
            }
        r["el_capitan"] = ec;
        return r;
    }
}
