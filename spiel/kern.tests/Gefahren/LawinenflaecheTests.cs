using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Bewegung;
using MountainMaster.Tests.Welt;

namespace MountainMaster.Tests.Gefahren;

/// <summary>Eine Lawine erfasst nur, wer darin steht (LAWINEN L5).</summary>
public static class LawinenflaecheTests
{
    /// <summary>Eine Welt, in der man auf jedem Hang gleich oft eine Lawine lostritt, damit genug zum Zählen zusammenkommt.</summary>
    internal static Unterwegs Oft(WeltAmBerg welt, double loest = 1, double selbst = 0, Action<JsonNode>? dazu = null, bool echt = false)
    {
        var o = JsonNode.Parse(JahrTests.Daten["gefahren"].GetRawText())!; var l = o["lawine"]!; l["ausgeloest_je_querung"] = new JsonArray(loest, loest, loest, loest); l["von_selbst_je_tag"] = new JsonArray(selbst, selbst, selbst, selbst); l["steilheit_mal"] = new JsonArray(new JsonArray(0, 1), new JsonArray(90, 1)); l["ueber_wand_tot"] = 0; if (echt) l["von_selbst_je_tag"] = new JsonArray(selbst, 2 * selbst, selbst, 2 * selbst); dazu?.Invoke(o);
        o["erkennen"]!["getroffen_mal"] = new JsonArray(o["erkennen"]!["getroffen_mal"]!.AsArray().Select(_ => (JsonNode?)1).ToArray()); var r = BewegungHilfe.Regeln; var s = new Stellenrechnung(r, new Verhaeltnisse(welt, r)); return new Unterwegs(new Gefahrenlage(s, new Gefahrenregeln(JsonSerializer.SerializeToElement(o))), s, JahrTests.Daten["entscheiden_am_berg"]);
    }
    /// <summary>Der Hang ist wieder voll, als wäre nichts abgegangen.</summary>
    internal static void Voll(Unterwegs u) { var s = u.Welt.Schnee; ((Dictionary<uint, int>)typeof(Schnee).GetField("_abgegangen", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(s)!).Clear(); typeof(Schnee).GetProperty("Aenderung", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance)!.SetValue(s, s.GetType().GetProperty("Aenderung", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance)!.GetValue(s) is int a ? a + 1 : 0); }

    internal static Geher[] Leute(Unterwegs u, int n, int koennen = 5, bool seil = false) => Enumerable.Range(0, n).Select(_ => { var l = BewegungHilfe.Mensch(koennen, u.Welt.Jahr); if (!seil) l.Ausstattung[Teil.Seil] = null; return l; }).ToArray();

    /// <summary>Ein Stück Weg mitten in einem Lawinenhang, auf dem gegangen wird, mit einem Tag, an dem der Hang diese Stufe hat.</summary>
    /// <param name="steigt">Mindestens so steil geht es darauf bergauf.</param>
    internal static (Stelle St, int Glied, DateOnly Tag)? Hang(Unterwegs u, Lawinenstufe stufe, double steigt, Func<int, bool>? feld = null, int minHaenge = 3) => Haenge(u, stufe, steigt, feld, minHaenge).Select(x => ((Stelle, int, DateOnly)?)x).FirstOrDefault();
    private static IEnumerable<(Stelle St, int Glied, DateOnly Tag)> Haenge(Unterwegs u, Lawinenstufe stufe, double steigt, Func<int, bool>? feld, int minHaenge)
    {
        var g = u.Rechnung.G; var v = u.Rechnung.V; int jahr = u.Welt.Jahr.Jahr; var tage = Enumerable.Range(0, 120).Select(i => new DateOnly(jahr, 1, 3).AddDays(3 * i)).Select(t => (t, v.Schnee(t, 10))).ToArray(); var am = new Dictionary<uint, DateOnly>();
        foreach (var st in g.Routen.Where(r => r.Felder.Length > 1 && !r.OhneLinie).SelectMany(r => Weg.Auf(g, r, u.Regeln).Stellen).Where(s => !s.Klettern && s.Hoehenmeter > steigt * s.LaengeM))
            for (int i = 0; i < st.Glieder.Length; i++)
            {
                int f = st.Glieder[i].Feld; uint h = g.LawinenHang[f]; if (h == 0 || feld?.Invoke(f) == false || st.Glieder.Count(x => g.LawinenHang[x.Feld] == h) < minHaenge) continue;
                // Der Schnee ist im ganzen Hang derselbe
                if (!am.TryGetValue(h, out var t)) am[h] = t = tage.FirstOrDefault(x => u.Welt.Schnee.LawinenstufeBei(x.Item2.Neuschnee(f)) == stufe).t; if (t != default) { yield return (st, i, t); break; }
            }
    }

    /// <summary>Nur dieses eine Glied gehen, der Weg davor und danach bleibt, wie er ist.</summary>
    internal static Stelle Nur(Stelle st, int glied) { double ab = st.Glieder.Take(glied).Sum(x => x.LaengeM); return Unterwegs.Ausschnitt(st, ab / st.LaengeM, (ab + st.Glieder[glied].LaengeM) / st.LaengeM); }

    /// <summary>Für die Konsole: Trifft eine Lawine einen aus einer Gruppe, wie viele seiner Begleiter dann auch, Feld für Feld gewürfelt auf echten Routen. Danach richtet sich, was im Hintergrund gilt (LAWINEN L5 Punkt 9). Befehl: begleiter.</summary>
    public static void Begleiter(int wuerfe, TextWriter aus)
    {
        var w = new Zufall("begleiter"); var karten = new[] { Ort.Everest, "massiv_03_k2", "massiv_03_broad_peak", "massiv_11_annapurna", "massiv_101_manaslu", "massiv_12_dhaulagiri", Ort.Eiger }.Where(k => Ort.Karte(k) is not null).ToArray();
        // Wie oft sie selbst eine lösen und wie oft eine von oben kommt, steht zueinander wie in den Daten
        foreach (string wie in new[] { "wie sie es selbst täten", "immer zusammen" })
        {
            var mit = new double[4]; var zahl = new double[4]; var lawinen = new int[4]; var gaenge = new int[4, 3]; var oben = new int[4];
            foreach (string karte in karten)
            {
                var u = Oft(BewegungHilfe.Welt(karte, 1985, 5), .5, .5, null, true); var g = u.Rechnung.G; var leute = Leute(u, 5, 6, true); var je = new int[4]; int genug = wuerfe / karten.Length;
                var stellen = g.Routen.Where(r => r.Felder.Length > 1 && !r.OhneLinie).SelectMany(r => Weg.Auf(g, r, u.Regeln).Stellen).Where(s => s.Pendel is null && s.Glieder.Any(x => g.LawinenRichtung[x.Feld] != 0 || g.LawinenHang[x.Feld] != 0)).ToArray(); var d0 = new DateOnly(1985, 1, 3);
                for (int k = 0; k < 40000 && je.Skip(1).Any(x => x < genug); k++)
                {
                    var st = stellen[(int)(w.Random() * stellen.Length)]; var tag = d0.AddDays((int)(w.Random() * 360)); Voll(u); foreach (var l in leute) BewegungHilfe.Heile(new[] { l }, u.Welt.Jahr); if (st.Klettern && !u.Fixseile.Liegt(st)) u.Fixseile.Lege(st, tag);
                    var v = st.Klettern ? new Vorgehen { AmFixseil = true } : new Vorgehen { Abstand = wie[0] == 'i' ? Abstand.Zusammen : u.WieWeit(st, leute.Length, tag, 9, null) }; if (u.Versuche(leute, st, v, tag, 9, w, null, k).Lawine is not { } la) continue; int s = (int)la.Stufe, c = la.Erfasst.Length; if (je[s]++ >= genug) continue; lawinen[s]++; if (la.Ausgeloest < 0) oben[s]++; mit[s] += c * (c - 1); zahl[s] += c * (leute.Length - 1); gaenge[s, (int)la.Gang]++;
                }
            }
            aus.WriteLine($"{wie}: " + string.Join("; ", Enumerable.Range(0, 4).Select(s => $"{(Lawinenstufe)s} {100 * mit[s] / Math.Max(1, zahl[s]):0} % ({lawinen[s]} Lawinen, davon von oben {oben[s]}, mit Abstand {gaenge[s, 1]}, einzeln {gaenge[s, 2]})")));
        }
    }

    /// <summary>Was die Leute vorher schätzen, kommt beim Würfeln heraus: für jeden Platz, jede Art zu gehen und jede Stufe.</summary>
    [Pruefung]
    public static void Schaetzen_und_Wuerfeln_stimmen_ueberein()
    {
        var u = Oft(BewegungHilfe.Welt(Ort.Eiger, 1966, 3)); var w = new Zufall("flaeche"); int faelle = 0;
        foreach (var stufe in new[] { Lawinenstufe.Maessig, Lawinenstufe.Gross, Lawinenstufe.SehrGross })
        {
            if (Hang(u, stufe, .2) is not { } h) throw new PruefungFehlt("kein Hang der Stufe " + stufe); var st = h.St;
            foreach (var (seil, abstand) in new[] { (false, Abstand.Zusammen), (true, Abstand.Zusammen), (false, Abstand.MitAbstand) })
            {
                var leute = Leute(u, 5, 5, seil); var wie = new Vorgehen { Abstand = abstand, Seil = seil ? Seilart.Gesichert : Seilart.OhneSeil }; double[] soll = new double[5], ist = new double[5]; int zahl = 0, n = 1200; var (jeder, ganz) = (new int[5], 0); var gang = new int[5];
                var je = Enumerable.Range(0, st.Glieder.Length).Select(i => u.WennEineKommt(leute, st, i, wie, stufe, true).Erfasst).ToArray();
                for (int k = 0; k < n; k++)
                {
                    Voll(u); foreach (var l in leute) BewegungHilfe.Heile(new[] { l }, u.Welt.Jahr); if (!seil) foreach (var l in leute) l.Ausstattung[Teil.Seil] = null; var e = u.Versuche(leute, st, wie, h.Tag, 10, w); if (e.Lawine is not { Ausgeloest: >= 0 } la || la.Stufe != stufe) continue;
                    int glied = Array.FindIndex(st.Glieder, x => x.Feld == la.Feld); zahl++; for (int i = 0; i < 5; i++) { soll[i] += je[glied][i]; if (la.Erfasst.Contains(leute[i].Wer.Nummer)) ist[i]++; else Ist.Wahr(la.Daneben.Contains(leute[i].Wer.Nummer), "wer nicht drin ist, steht daneben"); if (leute[i].Wer.Nummer == la.Ausgeloest) gang[i]++; }
                    Ist.Wahr(la.Erfasst.Contains(la.Ausgeloest), "wer sie auslöst, ist immer drin"); if (la.Erfasst.Length == 5) ganz++; Ist.Gleich(abstand, la.Gang, "wie sie gingen"); Ist.Gleich(leute[0].Wer.Nummer, la.Vorn, "wer vorn ging"); foreach (var s in e.Stuecke) Ist.Gleich(la.Erfasst.Contains(s.Kletterer), s.Unfaelle.Any(x => x.Ursache == Unfallursache.Lawine), "nur wen sie erfasst, dem passiert etwas");
                }
                if (zahl < 150) continue; faelle++; Console.WriteLine($"       {stufe} {(seil ? "am Seil" : abstand)}: {zahl} Lawinen, erfasst {string.Join(" ", ist.Select(x => $"{100 * x / zahl:0}"))} %, geschätzt {string.Join(" ", soll.Select(x => $"{100 * x / zahl:0}"))} %, alle fünf {100.0 * ganz / zahl:0} %, ausgelöst {string.Join(" ", gang.Select(x => $"{100.0 * x / zahl:0}"))} %");
                BewegungHilfe.Nahe(.6, (double)gang[0] / zahl, .06, "der Erste löst sechs von zehn aus"); for (int i = 1; i < 5; i++) BewegungHilfe.Nahe(.1, (double)gang[i] / zahl, .04, "die anderen gleich oft");
                for (int i = 0; i < 5; i++) BewegungHilfe.Nahe(soll[i] / zahl, ist[i] / zahl, .08, $"{stufe}, Platz {i + 1}");
            }
        }
        Ist.Wahr(faelle >= 7, $"genug Fälle ({faelle})");
    }

    /// <summary>
    /// Fünf steigen am Morgen auf 7.900 m durch einen Hang der Stufe groß, und der dritte löst aus. Meist bleiben ein bis zwei stehen. Alle fünf trifft es nur, wenn sie zusammen gehen.
    /// </summary>
    [Pruefung]
    public static void Fuenf_steigen_und_der_dritte_loest_aus()
    {
        // Damit der dritte oft genug an der Reihe ist, löst hier der Erste nie aus. Gemessen an jedem Hang dieser Stufe an mehreren Bergen, jeder gleich oft, denn an einem einzelnen hängt es daran, wie die Route ihn quert
        var berge = new[] { "massiv_11_annapurna", "massiv_03_k2", "massiv_12_dhaulagiri", "massiv_101_manaslu", "massiv_01_everest" }.Where(k => Ort.Karte(k) is not null).ToArray(); bool karte = berge.Length > 0; if (!karte) berge = new[] { Ort.Eiger }; var alle = new List<(Unterwegs U, (Stelle St, int Glied, DateOnly Tag) H)>();
        foreach (string b in berge) { var u = Oft(BewegungHilfe.Welt(b, karte ? 1995 : 1966, 5), dazu: o => o["lawine"]!["aufstellung"]!["erster_loest"] = 0); var g = u.Rechnung.G; alle.AddRange(Haenge(u, Lawinenstufe.Gross, .5, f => karte ? Math.Abs(g.Z[f] - 7900) < 900 : g.Z[f] > 2600, 2).DistinctBy(h => h.St.Glieder[h.Glied].Feld).Take(30).Select(h => (u, h))); }
        if (alle.Count == 0) throw new PruefungFehlt("kein Hang der Stufe groß in dieser Höhe"); var w = new Zufall("fuenf"); int je = (int)Math.Ceiling(2000.0 / alle.Count);
        (int Zahl, double Stehen, int EinerOderZwei, int Alle) Lauf(Abstand wie, bool seil)
        {
            int zahl = 0, stehen = 0, einzwei = 0, ganz = 0;
            foreach (var (u, h) in alle)
            {
                var leute = Leute(u, 5, 7, seil); int hier = 0; for (int k = 0; k < 3000 && hier < je; k++)
                {
                    Voll(u); foreach (var l in leute) { BewegungHilfe.Heile(new[] { l }, u.Welt.Jahr); if (!seil) l.Ausstattung[Teil.Seil] = null; } var e = u.Versuche(leute, h.St, new Vorgehen { Abstand = wie, Seil = seil ? Seilart.Gesichert : Seilart.OhneSeil }, h.Tag, 7, w);
                    if (e.Lawine is not { } la || la.Ausgeloest != leute[2].Wer.Nummer || la.Stufe != Lawinenstufe.Gross) continue; hier++; int s = 5 - la.Erfasst.Length; stehen += s; if (s is 1 or 2) einzwei++; if (s == 0) ganz++;
                }
                zahl += hier;
            }
            Console.WriteLine($"       {alle.Count} Hänge an {berge.Length} Bergen von {alle.Min(x => x.U.Rechnung.G.Z[x.H.St.FeldVon]):0} bis {alle.Max(x => x.U.Rechnung.G.Z[x.H.St.FeldVon]):0} m, {wie}{(seil ? " am Seil" : "")}: {zahl} Lawinen, im Mittel bleiben {(double)stehen / Math.Max(1, zahl):0.0} stehen, einer oder zwei in {100.0 * einzwei / Math.Max(1, zahl):0} %, keiner in {100.0 * ganz / Math.Max(1, zahl):0} %"); return (zahl, (double)stehen / Math.Max(1, zahl), einzwei, ganz);
        }
        var weit = Lauf(Abstand.MitAbstand, false); var eng = Lauf(Abstand.Zusammen, false); var seil = Lauf(Abstand.Zusammen, true); Ist.Wahr(weit.Zahl >= 1800 && eng.Zahl >= 1800 && seil.Zahl >= 1800, "genug Lawinen");
        Ist.Wahr(weit.EinerOderZwei > weit.Zahl / 2, "mit Abstand bleiben meist einer oder zwei stehen"); Ist.Wahr(weit.Alle < weit.Zahl * .05, "mit Abstand trifft es fast nie alle"); Ist.Wahr(eng.Alle > eng.Zahl / 2, "zusammen trifft ein breiter Bruch alle fünf"); Ist.Wahr(seil.Stehen >= eng.Stehen, "am Seil stehen sie weiter auseinander als ohne");
    }
    /// <summary>Ein Achttausender, wenn die Karten da sind, sonst der Eiger.</summary>
    private static WeltAmBerg Hoch(out bool karte) { karte = Ort.Karte("massiv_11_annapurna") is not null; return BewegungHilfe.Welt(karte ? "massiv_11_annapurna" : Ort.Eiger, karte ? 1995 : 1966, 5); }

    /// <summary>Zwölf unter einem Hang der Stufe sehr groß um 6.600 m, dicht hintereinander: Meist trifft es fast alle, wenn die Bahn so breit ist, dass alle zwölf darin stehen. An einer schmalen bleiben welche daneben.</summary>
    [Pruefung]
    public static void Viele_unter_einem_sehr_grossen_Hang()
    {
        var u = Oft(Hoch(out var karte), 0, 200); var g = u.Rechnung.G; var w = new Zufall("viele"); var leute = Leute(u, 12, 6); int breite = 0, zahl = 0, fast = 0; double drin = 0; var schmal = (Zahl: 0, Drin: 0.0);
        foreach (var h in Haenge(u, Lawinenstufe.SehrGross, .1, f => (karte ? Math.Abs(g.Z[f] - 6600) < 600 : g.Z[f] > 2500) && g.LawinenRichtung[f] != 0, 1).Take(40))
        {
            // Der Trupp ist 55 m lang. Breit genug ist die Bahn, wenn auf dem ganzen Stück davor und dahinter dieselben Hänge herunterkommen
            var weg = Um(h.St, h.Glied, 55); var von = u.Gefahren.Haenge.Ueber(h.St.Glieder[h.Glied].Feld).Where(x => u.Gefahren.Haenge.Erfasst(x, h.St.Glieder[h.Glied].Feld, Lawinenstufe.SehrGross)).ToArray(); bool breit = von.Length > 0 && von.All(x => weg.All(f => u.Gefahren.Haenge.Erfasst(x, f, Lawinenstufe.SehrGross)));
            var st = Nur(h.St, h.Glied); int n = 0; double d = 0; int f10 = 0; for (int k = 0; k < 4000 && n < 250; k++) { Voll(u); if (u.Versuche(leute, st, new Vorgehen { Seil = Seilart.OhneSeil }, h.Tag, 10, w).Lawine is not { Ausgeloest: < 0, Stufe: Lawinenstufe.SehrGross } la) continue; n++; d += la.Erfasst.Length; if (la.Erfasst.Length >= 10) f10++; }
            if (breit) { breite++; zahl += n; drin += d; fast += f10; } else schmal = (schmal.Zahl + n, schmal.Drin + d);
        }
        Console.WriteLine($"       {breite} breite Bahnen: {zahl} Lawinen, im Mittel {drin / Math.Max(1, zahl):0.0} von 12, zehn und mehr in {100.0 * fast / Math.Max(1, zahl):0} %; an schmalen im Mittel {schmal.Drin / Math.Max(1, schmal.Zahl):0.0}"); Ist.Wahr(breite >= 3 && zahl >= 500, "genug Lawinen"); Ist.Wahr(fast > zahl * .6, "meist fast alle");
    }
    /// <summary>Alle Felder, die auf dem Weg höchstens so weit davor oder dahinter liegen.</summary>
    private static HashSet<int> Um(Stelle st, int glied, double meter)
    {
        var aus = new HashSet<int> { st.Glieder[glied].Feld }; foreach (int hin in new[] { -1, 1 }) { double m = 0; var s = st; int i = glied; while (m < meter) { i += hin; if (i < 0) { if (s.Davor is not { } d) break; s = d; i = d.Glieder.Length - 1; } else if (i >= s.Glieder.Length) { if (s.Danach is not { } d) break; s = d; i = 0; } aus.Add(s.Glieder[i].Feld); m += s.Glieder[i].LaengeM; } } return aus;
    }

    /// <summary>Von oben erfasst sie die in ihrer Bahn, bei wenig Schnee und viel Abstand nur wenige. Wer den Hang noch nicht betreten oder schon verlassen hat, bleibt stehen.</summary>
    [Pruefung]
    public static void Wo_jeder_steht_zaehlt()
    {
        var u = Oft(BewegungHilfe.Welt(Ort.Eiger, 1966, 3)); var g = u.Rechnung.G; var h = Hang(u, Lawinenstufe.Gross, .2) ?? throw new PruefungFehlt("kein Hang"); var leute = Leute(u, 5); double Summe(Abstand a, Lawinenstufe s, bool selbst, bool seil = false) => u.WennEineKommt(seil ? Leute(u, 5, 5, true) : leute, h.St, h.Glied, new Vorgehen { Abstand = a, Seil = seil ? Seilart.Gesichert : Seilart.OhneSeil }, s, selbst).Erfasst.Sum();
        foreach (bool selbst in new[] { true, false })
        {
            Ist.Wahr(Summe(Abstand.Zusammen, Lawinenstufe.Gross, selbst) > Summe(Abstand.MitAbstand, Lawinenstufe.Gross, selbst) + .5, "mit Abstand erfasst sie weniger"); Ist.Wahr(Summe(Abstand.MitAbstand, Lawinenstufe.Maessig, selbst) <= Summe(Abstand.MitAbstand, Lawinenstufe.Gross, selbst) + 1e-9 && Summe(Abstand.MitAbstand, Lawinenstufe.Gross, selbst) <= Summe(Abstand.MitAbstand, Lawinenstufe.SehrGross, selbst) + 1e-9, "je größer, desto mehr");
            Ist.Wahr(Summe(Abstand.Zusammen, Lawinenstufe.Ruhig, selbst) <= Summe(Abstand.Zusammen, Lawinenstufe.Maessig, selbst) + 1e-9, "ruhig höchstens wie mäßig"); BewegungHilfe.Nahe(selbst ? 5 : 1, Summe(Abstand.Einzeln, Lawinenstufe.Gross, selbst), 1e-9, "einzeln ist immer nur einer drin, jeder auf seiner eigenen Querung");
        }
        Ist.Wahr(Summe(Abstand.Zusammen, Lawinenstufe.Ruhig, true, true) > Summe(Abstand.Zusammen, Lawinenstufe.Ruhig, true) - 2, "am Seil"); var alle = u.WennEineKommt(leute, BewegungHilfe.An(g, h.St.Glieder[h.Glied].Feld, .5, 0), 0, new Vorgehen(), Lawinenstufe.Ruhig, false).Erfasst; Ist.Wahr(alle.All(x => x == 1), "auf einem Fleck trifft es alle");
        // Am Rand des Hangs: Wer davor steht und nicht darunter in seiner Bahn, ist nie drin
        foreach (var weg in g.Routen.Where(r => r.Felder.Length > 1 && !r.OhneLinie).Select(r => Weg.Auf(g, r, u.Regeln))) for (int nr = 0, i = 0, seit = 0; nr < weg.Stellen.Count; (nr, i) = i + 1 < weg.Stellen[nr].Glieder.Length ? (nr, i + 1) : (nr + 1, 0))
        {
            var st = weg.Stellen[nr]; if (g.LawinenHang[st.Glieder[i].Feld] == 0) { seit += (int)st.Glieder[i].LaengeM; continue; } int frei = seit; seit = 0; uint hier = g.LawinenHang[st.Glieder[i].Feld]; if (frei < 210 || Um(st, i, 210).Any(f => g.LawinenHang[f] != hier && u.Gefahren.Haenge.Erfasst(hier, f, Lawinenstufe.SehrGross)) || st.Klettern || st.Glieder[i].LaengeM > 45) continue;
            var x5 = u.WennEineKommt(leute, st, i, new Vorgehen { Abstand = Abstand.MitAbstand, Seil = Seilart.OhneSeil }, Lawinenstufe.SehrGross, true).Erfasst; BewegungHilfe.Nahe(.1, x5[4], 1e-9, "der Letzte steht noch vor dem Hang, ihn trifft es nur, wenn er sie selbst auslöst"); return;
        }
        throw new PruefungFehlt("kein Rand gefunden");
    }

    /// <summary>Ruhig gehen sie zusammen, mäßig mit Abstand, ab groß einzeln. Beides kostet Zeit. Wer den Hang nicht erkannt hat, geht einfach weiter.</summary>
    [Pruefung]
    public static void So_gehen_sie_je_Stufe()
    {
        var u = Oft(BewegungHilfe.Welt(Ort.Eiger, 1966, 3)); var g = u.Rechnung.G; var leute = Leute(u, 4); int blind = 0; var lerne = typeof(EigeneKarte).GetMethod("Lerne", BindingFlags.NonPublic | BindingFlags.Instance, new[] { typeof(int), typeof(byte) })!;
        foreach (var (stufe, soll) in new[] { (Lawinenstufe.Ruhig, Abstand.Zusammen), (Lawinenstufe.Maessig, Abstand.MitAbstand), (Lawinenstufe.Gross, Abstand.Einzeln), (Lawinenstufe.SehrGross, Abstand.Einzeln) })
        {
            var h = Hang(u, stufe, .1, minHaenge: 1) ?? throw new PruefungFehlt("kein Hang der Stufe " + stufe); var st = Nur(h.St, h.Glied); Ist.Gleich(soll, u.WieWeit(st, 4, h.Tag, 10, null), "so gehen sie bei " + stufe); Ist.Gleich(Abstand.Zusammen, u.WieWeit(st, 1, h.Tag, 10, null), "allein gibt es nichts zu verabreden");
            // Es zählt, ob ihn einer erkennt. Übersehen ihn alle, gehen sie zusammen
            EigeneKarte Karte(bool uebersieht) { var k = new EigeneKarte(g.Berg, "karte" + uebersieht); foreach (var x in st.Glieder) lerne.Invoke(k, new object[] { x.Feld, (byte)(1 | 1 << 2 | (uebersieht ? (int)Gefahrenart.Lawine : 0) << 5) }); return k; }
            if (stufe != Lawinenstufe.Ruhig && Karte(true).Uebersehen(st.Glieder[0].Feld).HasFlag(Gefahrenart.Lawine)) { blind++; Ist.Gleich(Abstand.Zusammen, u.WieWeit(st, 2, h.Tag, 10, new[] { Karte(true), Karte(true) }), "keiner erkennt ihn"); Ist.Gleich(soll, u.WieWeit(st, 2, h.Tag, 10, new[] { Karte(true), Karte(false) }), "einer erkennt ihn"); }
            double T(Abstand a) => u.Frage(leute, st, new Vorgehen { Abstand = a, Seil = Seilart.OhneSeil }, h.Tag, 10).Stunden; double eins = T(Abstand.Zusammen); BewegungHilfe.Nahe(eins * 4, T(Abstand.Einzeln), eins * .01, "einzeln wartet jeder, bis der vor ihm drüben ist"); double neu = st.Davor is { } d && g.LawinenHang[d.Glieder[^1].Feld] == g.LawinenHang[h.St.Glieder[h.Glied].Feld] ? 0 : 1; BewegungHilfe.Nahe(eins * (1 + neu * 150 / st.LaengeM), T(Abstand.MitAbstand), eins * .01, "mit Abstand wartet man einmal je Hang, bis der Letzte 150 m nachgekommen ist");
        }
        Ist.Wahr(blind > 0, "auch übersehene Hänge geprüft");
    }

    /// <summary>Im Hintergrund erfasst eine Lawine auch Begleiter, je nach Stufe. Wie oft es den Einzelnen trifft, bleibt dabei gleich, und Eis geht seinen eigenen Weg.</summary>
    [Pruefung]
    public static void Im_Hintergrund_trifft_es_Begleiter_mit()
    {
        var e = Leiten.ExpeditionTests.Neu(3, 8, 0); var m = typeof(Kern.Leiten.Expedition).GetMethod("Erwischt", BindingFlags.NonPublic | BindingFlags.Instance)!; const int N = 30000, L = 6; double lawine = .06, eis = .04, sturz = .05, chance = 1 - (1 - lawine) * (1 - eis) * (1 - sturz); var teile = new double[6]; teile[(int)Unfallursache.Lawine] = lawine; teile[(int)Unfallursache.Eisschlag] = eis; teile[(int)Unfallursache.Sturz] = sturz;
        int einzeln = 0, eisig = 0, gefallen = 0; double paare = 0, moeglich = 0, eispaare = 0, eismoeglich = 0;
        for (int i = 0; i < N; i++)
        {
            int law = 0, ei = 0; for (int p = 0; p < L; p++) { var x = (Unfallursache?)m.Invoke(e, new object[] { p + 1, chance, teile, 2, Lawinenstufe.Gross }); if (x == Unfallursache.Lawine) law++; else if (x == Unfallursache.Eisschlag) ei++; else if (x == Unfallursache.Sturz) gefallen++; }
            einzeln += law; eisig += ei; paare += law * (law - 1); moeglich += law * (L - 1); eispaare += ei * (ei - 1); eismoeglich += ei * (L - 1);
        }
        Console.WriteLine($"       jeden trifft eine Lawine in {100.0 * einzeln / N / L:0.0} %, dann auch jeden Begleiter in {100 * paare / moeglich:0} %, beim Eis {100 * eispaare / eismoeglich:0} %"); BewegungHilfe.Nahe(lawine, (double)einzeln / N / L, .004, "so oft trifft es jeden"); BewegungHilfe.Nahe(eis * (1 - lawine), (double)eisig / N / L, .004, "beim Eis genauso"); BewegungHilfe.Nahe(sturz * (1 - lawine) * (1 - eis), (double)gefallen / N / L, .003, "und beim Stürzen");
        BewegungHilfe.Nahe(.5, paare / moeglich, .06, "die Hälfte der Begleiter, wie dieser Berg sagt"); BewegungHilfe.Nahe(.49, eispaare / eismoeglich, .06, "beim Eis wie bisher"); foreach (var s in Enum.GetValues<Lawinenstufe>()) Ist.Wahr(BewegungHilfe.Gefahren.Begleiter(s) is > .25 and < .9, "für jede Stufe eine eigene Zahl");
    }
}

/// <summary>WETTER Punkt 3: Lawinen kommen aus der Richtung, die in der Karte steht.</summary>
public static class LawinenrichtungTests
{
    [Pruefung]
    public static void Die_Karte_sagt_wie_viel_aus_welcher_Richtung_kommt()
    {
        // Ältere Karten kennen nur ja und nein, dann verteilt es sich gleich
        Ist.Gleich(.5, Gelaende.LawinenAnteil(0b00000101, 0), "zwei Richtungen, Nord"); Ist.Gleich(.5, Gelaende.LawinenAnteil(0b00000101, 2), "und Ost"); Ist.Gleich(0.0, Gelaende.LawinenAnteil(0b00000101, 4), "von Süden nichts"); Ist.Gleich(0.0, Gelaende.LawinenAnteil(0, 0), "gar keine");
        // Mit Anteilen im Verhältnis 1 zu 3 zu 9
        Ist.Gleich(9 / 13.0, Gelaende.LawinenAnteil(0b01001011, 0), "Nord am meisten"); Ist.Gleich(3 / 13.0, Gelaende.LawinenAnteil(0b01001011, 2), "Ost mehr"); Ist.Gleich(1 / 13.0, Gelaende.LawinenAnteil(0b01001011, 6), "West wenig"); Ist.Gleich(0.0, Gelaende.LawinenAnteil(0b01001011, 1), "Nordost gibt es nicht");
        for (int m = 1; m < 256; m++) BewegungHilfe.Nahe(1, Enumerable.Range(0, 8).Sum(d => Gelaende.LawinenAnteil((byte)m, d)), 1e-12, "zusammen alles");
        // Im Spiel geht so viel ab, wie Anteil und Schnee jeder Richtung ergeben
        var u = BewegungHilfe.Unterwegs(Ort.Eiger, 1966, 3); var g = u.Rechnung.G; var v = u.Rechnung.V; var r = u.Gefahren.R; int mitAnteil = 0, n = 0;
        foreach (int f in Enumerable.Range(0, g.N).Where(f => g.LawinenRichtung[f] != 0 && g.Z[f] > 2500).Where((_, i) => i % 400 == 0))
            foreach (var tag in new[] { new DateOnly(1966, 2, 10), new DateOnly(1966, 4, 20), new DateOnly(1966, 12, 15) })
            {
                var s = v.Schnee(tag, 9); int stufe = u.Welt.Schnee.Hoehenstufe(g.Z[f]); double soll = 0; for (int d = 0; d < 8; d += 2) { double neu = s.Neuschnee(stufe, d); if (neu < r.SchneeAb && g.Z[f] < v.Schneegrenze(tag.Month)) continue; var l = u.Welt.Schnee.LawinenstufeBei(neu); soll += g.Lawinen[(int)l][f] * Gelaende.LawinenAnteil(g.LawinenRichtung[f], d) * r.VonSelbst(l) * s.SonneMal(stufe, d); }
                BewegungHilfe.Nahe(soll, u.Gefahren.LawinenJeTag(f, tag, 9), 1e-12 + soll * 1e-9, $"Feld {f} am {tag:dd.MM.}"); n++; if ((g.LawinenRichtung[f] & 0xAA) != 0) mitAnteil++;
            }
        // Im Etappenblatt stehen dieselben Anteile wie auf der Karte, sonst rechnen ferne Touren anders
        var blatt = MountainMaster.Kern.Karriere.Fern.Blattdatei.Lies(File.ReadAllBytes(Path.Combine(Ort.Wurzel(), "daten", "etappen", "massiv_06_eiger_moench_jungfrau.mmeb"))); var dort = (byte[])blatt.Spalten["law_richtung"]; for (int i = 0; i < blatt.N - blatt.Hangfelder; i++) Ist.Gleich(g.LawinenRichtung[blatt.AufKarte[i]], dort[i], "Blatt und Karte");
        Ist.Wahr(n > 50 && mitAnteil > n / 2, $"auf der Karte stehen Anteile ({mitAnteil} von {n})");
    }
}
