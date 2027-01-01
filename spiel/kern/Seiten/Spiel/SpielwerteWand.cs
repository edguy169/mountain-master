using System.Text.Json.Nodes;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Seiten.Spiel;

// Das Bild für große Wände (SPIELTEST-1, Punkt 1): die Wand von vorn, die Linie hinauf, Bänder und Schlafplätze mit Namen
public sealed partial class Spielwerte
{
    private const int Breit = 716, Hoch = 372, Kopf = 88, Fuss = 338, Mitte = 372;
    /// <summary>ANNAHME: Eine Wand ist es, wenn mindestens 60 % der Höhenmeter über Felder ab 60 Grad gehen und es mehr als 250 m sind.</summary>
        /// <summary>So weit darf ein Band von der Linie weg sein, in Metern.</summary>
    private const double AmBand = 30;

    private sealed record Wandblick(bool Wand, int[] Felder, (int Glied, int Ort)[] Baender);
    private Wandblick? _wand; private string? _wandFuer;
    /// <summary>Geht die Linie, die man vorhat, durch eine große Wand? Das sagt die Karte, eine Liste von Bergen gibt es nicht.</summary>
    private Wandblick Wand()
    {
        var g = _kern.Gelaende!; var f = _kern.Ansicht.LinieAus(Planlinie).Felder; string fuer = g.Ordner + "|" + string.Join(',', f); if (_wandFuer == fuer && _wand is { } da) return da;
        bool wand = Wert.Wandlinie.Ist(g, f); var baender = new List<(int, int)>();
        if (wand) for (int o = 0; o < g.Orte.Count; o++)
            {
                if (g.Orte[o] is not { Art: "lager" } ort || ort.Feld < 0) continue; int n = Naechstes(f, ort.Feld, out double weit); if (n > 0 && n < f.Count - 1 && weit <= AmBand && g.Z[f[n]] > g.Z[f[0]] + 30) baender.Add((n, o));
            }
        _wandFuer = fuer; return _wand = new(wand, f.ToArray(), baender.OrderBy(b => b.Item1).DistinctBy(b => b.Item1).ToArray());
    }
    private int Naechstes(IReadOnlyList<int> f, int feld, out double weit)
    {
        var g = _kern.Gelaende!; int n = -1; double best = double.MaxValue; for (int i = 0; i < f.Count; i++) { double d = f[i] == feld ? 0 : Math.Pow(g.X[f[i]] - g.X[feld], 2) + Math.Pow(g.Y[f[i]] - g.Y[feld], 2) + Math.Pow(g.Z[f[i]] - g.Z[feld], 2); if (d < best) (best, n) = (d, i); } weit = Math.Sqrt(best); return n;
    }
    /// <summary>In einer Wand heißt ein Lager wie das Band, auf dem es steht, wenn das einen Namen hat.</summary>
    private string? Bandname(int feld)
    {
        if (!MitLagern || _kern.Gelaende is not { } g || !Wand().Wand) return null; var w = Wand(); foreach (var (glied, ort) in w.Baender) if (w.Felder[glied] == feld || g.Orte[ort].Feld == feld) return _kern.Bergnamen.Ort(_z.Gebiet, g.Orte[ort].Name, Englisch); return null;
    }

    /// <param name="ohneLinie">Es ist noch keine Route gewählt, dann sieht man nur den Berg.</param>
    private JsonObject Wandzeichnung(Wandblick w, bool ohneLinie = false)
    {
        var g = _kern.Gelaende!; var f = w.Felder; double unten = f.Min(i => (double)g.Z[i]), hoch = f.Max(i => (double)g.Z[i]); double ym = (Fuss - Kopf) / (hoch - unten); double mx = f.Average(i => (double)g.X[i]), my = f.Average(i => (double)g.Y[i]);
        // Wohin die Wand schaut: dorthin, wohin sie nach oben zurückweicht. Von dort steht man davor
        var nah = Enumerable.Range(0, g.N).Where(i => g.Steil[i] >= Wert.Wandlinie.AbGrad && Math.Abs(g.X[i] - mx) < 250 && Math.Abs(g.Y[i] - my) < 250 && g.Z[i] > unten && g.Z[i] < hoch).ToArray(); if (nah.Length < 3) nah = f; double zm = nah.Average(i => (double)g.Z[i]), nx = nah.Average(i => (double)g.X[i]), ny = nah.Average(i => (double)g.Y[i]), dx = 0, dy = 0; foreach (int i in nah) { dx += (g.X[i] - nx) * (g.Z[i] - zm); dy += (g.Y[i] - ny) * (g.Z[i] - zm); }
        // Ein Berg ohne Wand hat keine eine Richtung, dann schaut man vom Ausgangspunkt zum Ziel
        if (!w.Wand) (dx, dy) = (g.X[f[^1]] - g.X[f[0]], g.Y[f[^1]] - g.Y[f[0]]);
        double lang = Math.Sqrt(dx * dx + dy * dy); if (lang < 1e-6) (dx, dy, lang) = (0, 1, 1); dx /= lang; dy /= lang; double Quer(int i) => (g.X[i] - mx) * -dy + (g.Y[i] - my) * dx; double Tiefe(int i) => (g.X[i] - mx) * dx + (g.Y[i] - my) * dy;
        // Rechts und links stimmen für den, der unten davor steht, denn Y wächst nach Süden
        double weit = Math.Max(20, f.Max(i => Math.Abs(Quer(i)))), xm = w.Wand ? Math.Min(2.4 * ym, 95 / weit) : Math.Min(1.3 * ym, 200 / weit), von = w.Wand ? -260 : Tiefe(f[0]) - 100, hinten = w.Wand ? 420 : Tiefe(f[^1]) + 190, umkreis = w.Wand ? 4000 : 15000; (int X, int Y) P(int i) => ((int)Math.Round(Mitte + Quer(i) * xm), (int)Math.Round(Fuss - (g.Z[i] - unten) * ym)); JsonNode N(int i) { var (x, y) = P(f[i]); return new JsonArray(x, y); }

        // Der Umriss und das Relief: in kleinen Kästchen das vorderste Feld und wie hell es ist
        const int Kx = 6, Ky = 6; int spalten = Breit / Kx + 1, zeilen = Hoch / Ky; var vorn = new double[spalten, zeilen]; var ton = new int[spalten, zeilen]; for (int a = 0; a < spalten; a++) for (int b = 0; b < zeilen; b++) { vorn[a, b] = double.MaxValue; ton[a, b] = -1; } var oben = new double[spalten]; Array.Fill(oben, -1e9);
        double rand = Mitte / xm + 60;
        for (int i = 0; i < g.N; i++)
        {
            if (Math.Abs(g.X[i] - mx) > umkreis || Math.Abs(g.Y[i] - my) > umkreis || Math.Abs(Quer(i)) > rand) continue; double t = Tiefe(i); if (t < von || t > hinten || g.ZMax[i] < unten) continue;
            double zu = Math.Max(g.ZMax[i], g.Z[i]), ab = Math.Min(g.ZMin[i], g.Z[i]), breit = Math.Clamp(g.Steil[i] >= 45 ? g.Flaeche[i] / Math.Max(8, zu - ab) : Math.Sqrt(g.Flaeche[i]), 8, 120); double xa = Mitte + (Quer(i) - breit / 2) * xm, xb = Mitte + (Quer(i) + breit / 2) * xm; int ya = (int)Math.Floor((Fuss - (zu - unten) * ym) / Ky), yb = (int)Math.Floor((Fuss - (ab - unten) * ym) / Ky);
            int hell = Helligkeit(g, i, dx, dy); for (int a = Math.Max(0, (int)Math.Floor(xa / Kx)); a <= Math.Min(spalten - 1, (int)Math.Floor(xb / Kx)); a++) { if (t < hinten - 90) oben[a] = Math.Max(oben[a], zu); for (int b = Math.Max(0, ya); b <= Math.Min(zeilen - 1, yb); b++) if (t < vorn[a, b]) { vorn[a, b] = t; ton[a, b] = hell; } }
        }
        var umriss = new List<JsonNode?>(); for (int a = 0; a < spalten; a++) { double z = Math.Clamp(oben[a], unten, hoch + 60 / ym); umriss.Add(new JsonArray(Math.Min(Breit, a * Kx + Kx / 2), (int)Math.Round(Fuss - (z - unten) * ym))); }
        var toene = new System.Text.StringBuilder(); for (int b = 0; b < zeilen; b++) for (int a = 0; a < spalten; a++) toene.Append((char)('0' + Math.Max(0, ton[a, b] < 0 ? Nachbarton(ton, a, b, spalten, zeilen) : ton[a, b])));

        var x = Ex; int hier = _t.Unterwegs && Gruppe is { } gr ? Naechstes(f, gr.Feld, out _) : -1; int fertig = x is null ? Math.Max(0, hier) : Naechstes(f, x.Lager[Math.Min(x.NaechstesLager - 1, x.Letztes)].Feld, out _), weitest = Math.Max(fertig, hier);
        // Der angefangene Weg zum nächsten Lager: So weit hängen schon Seile
        if (x is not null && x.NaechstesLager <= x.Letztes) { int bis = Naechstes(f, x.Lager[x.NaechstesLager].Feld, out _); double teil = x.Lager[x.NaechstesLager].Weg / Math.Max(1e-9, x.P.Aufbau.Wegtage(x.Berg.Etappe(x.NaechstesLager - 1, x.Heute, false))); fertig += (int)Math.Floor((bis - fertig) * Math.Clamp(teil, 0, 1)); weitest = Math.Max(fertig, weitest); }
        if (x is not null) weitest = Math.Max(weitest, Weitestes(x, f));
        var plaetze = new List<JsonObject>(); var lage = x?.Lage(_t.Ich);
        void Platz(string art, string name, int glied, string stand, IEnumerable<int> leute) { var (px, py) = P(f[glied]); plaetze.Add(new JsonObject { ["art"] = art, ["name"] = name, ["hoehe"] = Fmt.Meter(g.Hoehenangabe(f[glied])), ["x"] = px, ["y"] = py, ["stand"] = stand, ["leute"] = Liste(leute.Take(5).Select(n => (JsonNode?)Gesicht(n))) }); }
        var belegt = new HashSet<int>();
        if (x is null) { Platz("unten", Startort, 0, "", _t.Unterwegs ? Array.Empty<int>() : _t.Leute); belegt.Add(0); }
        else for (int i = 0; i < x.Lager.Count; i++)
            {
                int glied = Naechstes(f, x.Lager[i].Feld, out _); belegt.Add(glied); var b = lage!.Lager[i]; bool da = i > 0 && b.Steht; string stand = i == 0 ? "" : da ? T("seite.spiel_essen_fuer", ("tage", Tage((int)b.EssenTage))) : T(x.NaechstesLager == i ? "seite.wand_als_naechstes" : "seite.wand_geplant");
                // Was dort schon abgelegt ist, steht dabei (SPIELTEST-2, Punkt 14)
                if (i > 0 && x.Lager[i].MaterialKg >= 1) stand = string.Join(", ", new[] { stand, T("seite.feld_kilo", ("kg", Fmt.Zahl(Math.Round(x.Lager[i].MaterialKg)))) }.Where(s => s.Length > 0));
                Platz(i == 0 ? "unten" : da ? "lager" : "geplant", Lagername(i), glied, stand, x.Da.Where(l => l.Wo == i && !l.Hochtraeger && !(_t.Unterwegs && Gruppe?.Leute.Any(m => m.Nummer == l.Nummer) == true)).Select(l => l.Nummer));
            }
        if (x is not null && _t.Lagerwahl) for (int i = 1; i < x.Lager.Count; i++) plaetze.First(o => o["name"]!.GetValue<string>() == Lagername(i))["feld"] = x.Lager[i].Feld;
        foreach (int frei in FreiePlaetze(g.Z)) { int glied = Naechstes(f, frei, out _); belegt.Add(glied); Platz("frei", T("seite.lager_platz"), glied, "", Array.Empty<int>()); plaetze[^1]["feld"] = frei; }
        if (!_t.Lagerwahl) foreach (var (glied, ort) in w.Baender) if (belegt.All(b => Math.Abs(g.Z[f[b]] - g.Z[f[glied]]) > 12)) Platz("band", _kern.Bergnamen.Ort(_z.Gebiet, g.Orte[ort].Name, Englisch), glied, "", Array.Empty<int>());
        int gipfel = g.OrteAmFeld(f[^1]).FirstOrDefault(o => g.Orte[o].Art == "gipfel", -1); Platz("ziel", gipfel >= 0 ? _kern.Bergnamen.Ort(_z.Gebiet, g.Orte[gipfel].Name, Englisch) : T("seite.spiel_routenende"), f.Length - 1, "", Array.Empty<int>());
        // Steht dort ein Gipfel, gilt seine Höhe und nicht die der Mitte des Felds
        if (gipfel >= 0) { plaetze[^1]["hoehe"] = Fmt.Meter(g.Orte[gipfel].Z); plaetze[^1]["y"] = (int)Math.Round(Fuss - (g.Orte[gipfel].Z - unten) * ym); }
        if (ohneLinie) plaetze.RemoveAll(p => p["art"]!.GetValue<string>() is not ("unten" or "ziel") || p["art"]!.GetValue<string>() == "ziel" && gipfel < 0);
        Schilder(plaetze);
        var o2 = new JsonObject { ["umriss"] = Liste(umriss), ["toene"] = toene.ToString(), ["spalten"] = spalten, ["fertig"] = ohneLinie ? new JsonArray() : Liste(Enumerable.Range(0, weitest + 1).Select(N)), ["offen"] = ohneLinie ? new JsonArray() : Liste(Enumerable.Range(weitest, f.Length - weitest).Select(N)), ["seile"] = x is null || ohneLinie ? new JsonArray() : Liste(Enumerable.Range(0, fertig + 1).Where(_ => fertig > 0).Select(N)), ["plaetze"] = Liste(plaetze.Select(p => (JsonNode?)p)) };
        // Was zuletzt dazukam, hebt sich ab, und oben am Seil steht, wie weit es reicht (SPIELTEST-2, Punkt 14)
        int alt = x is null || ohneLinie || _t.SeileVorher < 0 ? fertig : Naechstes(f, _t.SeileVorher, out _); o2["seile_neu"] = alt < fertig ? Liste(Enumerable.Range(alt, fertig - alt + 1).Select(N)) : new JsonArray();
        o2["seil_ende"] = x is null || ohneLinie || fertig <= 0 ? new JsonObject() : new JsonObject { ["x"] = P(f[fertig]).X, ["y"] = P(f[fertig]).Y, ["text"] = T("seite.wand_seile_bis", ("hoehe", Fmt.Meter(g.Hoehenangabe(f[fertig])))) };
        o2["hier"] = hier < 0 ? new JsonObject() : new JsonObject { ["hoehe"] = Fmt.Meter(g.Hoehenangabe(f[hier])), ["x"] = P(f[hier]).X, ["y"] = P(f[hier]).Y, ["leute"] = Liste(Gruppe!.Leute.Take(5).Select(l => (JsonNode?)Gesicht(l.Nummer))) }; return o2;
    }
    /// <summary>Je Kästchen eine von zehn Stufen, das Licht kommt von links oben. Steiles ist dunkler als Bänder.</summary>
    private static int Helligkeit(Gelaende g, int i, double dx, double dy)
    {
        if (g.Richtung[i] == 255) return 8; double w = g.Richtung[i] * 2 * Math.PI / 180, sx = Math.Sin(w), sy = -Math.Cos(w), nz = Math.Cos(g.Steil[i] * Math.PI / 180), nh = Math.Sin(g.Steil[i] * Math.PI / 180), vor = -(sx * dx + sy * dy) * nh, seit = (sx * -dy + sy * dx) * nh; return (int)Math.Clamp(Math.Round(4.5 - 3.6 * seit + 1.6 * nz + 1.2 * (vor - .7)), 0, 9);
    }
    private static int Nachbarton(int[,] t, int a, int b, int n, int m) { for (int r = 1; r < 5; r++) for (int i = -r; i <= r; i++) for (int j = -r; j <= r; j++) if (a + i >= 0 && a + i < n && b + j >= 0 && b + j < m && t[a + i, b + j] >= 0) return t[a + i, b + j]; return 5; }
    /// <summary>Die Schilder stehen alle links und rücken auseinander, bis sich keins mehr überdeckt.</summary>
    private static void Schilder(List<JsonObject> p)
    {
        p.Sort((a, b) => b["y"]!.GetValue<int>().CompareTo(a["y"]!.GetValue<int>())); if (p.Count == 0) return; int abstand = Math.Min(28, (Fuss - Kopf + 18) / Math.Max(1, p.Count - 1)); var y = p.Select(o => (double)o["y"]!.GetValue<int>()).ToArray();
        for (int i = 1; i < y.Length; i++) y[i] = Math.Min(y[i], y[i - 1] - abstand); double mindestens = Kopf - 6; for (int i = y.Length - 1; i >= 0 && y[i] < mindestens; i--) { y[i] = mindestens; mindestens += abstand; } for (int i = 0; i < p.Count; i++) p[i]["schild"] = (int)Math.Round(y[i]);
    }
}
