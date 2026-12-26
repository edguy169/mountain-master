using System.Globalization;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;

namespace MountainMaster.Tests.Karriere.Planung;

/// <summary>Zum Ansehen, keine Prüfung: wohin die Leute fahren, wie oft und warum eine Fahrt platzt (Auftrag WM-PLANUNG, Probe am Ende).</summary>
public static class Planungsprobe
{
    private sealed class Zeitraum
    {
        public readonly int[] Leute = new int[3], Touren = new int[3], Weit = new int[3], Hoch = new int[3]; public int Geplant, Los, Oben, Umkehr, Verschoben, Weiter; public readonly Dictionary<string, int> Platzt = new(), Raus = new(), Gegend = new(), Nein = new(), Berg = new(), Hoch6 = new(), Leiter = new(), ObenArt = new();
    }
    /// <summary>Dasselbe getrennt nach Talent (P350).</summary>
    private sealed class Talentzeile { public int Jahre, Touren, Zuhause, NeuElCap, NeuHoch, WandHoch, Gross, GrossHoch; public readonly HashSet<int> Alle = new(), Hoch = new(), Acht = new(); }
    private static readonly string[] Klasse = { "Hobbykletterer", "guter Kletterer", "einer der 30 Besten" };

    /// <summary>Eine Welt ohne Spieler. Wer am Jahresanfang zu den dreißig Besten im Fels oder Eis gehört, zählt als einer der Besten, wer Klettern nur als Hobby sieht, als Hobbykletterer.</summary>
    public static int Welt(int bis, int leute, long saat, TextWriter aus)
    {
        var k = Weltprobe.Neu(leute, saat); var je = new SortedDictionary<int, Zeitraum>(); Zeitraum Z() { int d = (k.Heute.Year - 1963) / 10; if (!je.TryGetValue(d, out var z)) je[d] = z = new(); return z; } void P(Dictionary<string, int> d, string w) => d[w] = d.GetValueOrDefault(w) + 1; var klasse = new Dictionary<int, int>(); var je6000 = new HashSet<int>(); var oben6000 = new HashSet<int>(); var kletterer = new HashSet<int>(); int traum = 0, erfuellt = 0, aufgegeben = 0;
        var talent = Enum.GetValues<Schwerpunkt>().ToDictionary(x => x, _ => new Talentzeile()); Talentzeile Tal(int w) => talent[k.Bestand[w].Kletterer.Schwerpunkt]; var imJahr = new Dictionary<int, int>(); var grosse = new Dictionary<string, bool>(StringComparer.Ordinal);
        bool Grosswand(string ziel, string route) { if (route.Length == 0 || k.Regeln.Berge[ziel].Hoehe < 6000 || !k.Fern.HatBlatt(ziel)) return false; if (grosse.TryGetValue(route, out bool g)) return g; return grosse[route] = k.Fern.Routen(ziel).FirstOrDefault(x => x.Id == route) is { Fels: >= 6, Hoehenmeter: >= 500 }; }
        // Wem große Höhe nicht liegt (P350): Wie kommt er trotzdem hin?
        var regeln = MountainMaster.Kern.Karriere.Planung.Planungsregeln.Von(k.Kern.Karriereregeln, k.Kern.Eigenschaften); var fremd = new Dictionary<string, (int Mal, HashSet<int> Wer)>(StringComparer.Ordinal); var passtHoehe = new HashSet<int>(); var fremdHoch = new HashSet<int>(); bool Liegt(int w) => (regeln.Art(MountainMaster.Kern.Karriere.Planung.Planungsregeln.Wesen(k.Bestand[w].Kletterer), k.Bestand[w].Kletterer.Schwerpunkt) & MountainMaster.Kern.Karriere.Planung.Kletterart.Hoehe) != 0;
        // Stürzt die Rechnung am Berg an einem Tag ab, wird ab dem letzten Monatsstand neu gerechnet, und die Fahrten, die an diesem Tag losgehen, fallen aus. Hilft das nicht, war es eine große Expedition von vorher
        bool still = false; int abstuerze = 0, gestrichen = 0; var staende = new List<string>(); void H<T>(string wer, Action<T> a) where T : Meldung => k.Verteiler.Hoere<T>(wer, m => { if (!still) a(m); });
        void Hoere()
        {
            H<FahrtBeginnt>("probe3", m => { if (k.Regeln.Berge[m.Fahrt.Ziel].Hoehe < 6000) return; var plan = k.Planung.Jahresplan(m.Fahrt.Leiter).FirstOrDefault(v => v.FahrtNr == m.Fahrt.Nr)?.Art; foreach (int w in m.Fahrt.Leute) if (klasse.ContainsKey(w)) { if (Liegt(w)) { passtHoehe.Add(w); continue; } fremdHoch.Add(w); var wie = k.Planung.WieWichtig(w, m.Fahrt.Ziel, m.Fahrt.Route); string was = m.Fahrt.Von != "planung" ? "nicht aus der Planung" : w != m.Fahrt.Leiter ? "eingeladen, " + ((wie.Gipfel > wie.Route ? wie.Gipfel : wie.Route) is var gw && gw == MountainMaster.Kern.Entscheiden.Zielgewicht.Traum ? "sein Lebenstraum" : gw == MountainMaster.Kern.Entscheiden.Zielgewicht.Gross ? "eins seiner Ziele" : k.Beziehungen.Sympathie(w, m.Fahrt.Leiter) >= 58 ? "von einem Freund" : "lernt etwas dabei") : plan == Vorhabenart.Traum ? "eigener Lebenstraum" : Grosswand(m.Fahrt.Ziel, m.Fahrt.Route) ? "große Wand" : plan == Vorhabenart.Projekt ? "großes Projekt" : "" + plan; if (!fremd.TryGetValue(was, out var x)) x = (0, new()); x.Wer.Add(w); fremd[was] = (x.Mal + 1, x.Wer); } });
            H<RouteEroeffnet>("probe", m => { foreach (int w in m.Leute) if (k.Bestand.Finde(w) is not null) { if (m.Ziel.EndsWith("EL_CAPITAN", StringComparison.Ordinal)) Tal(w).NeuElCap++; else if (k.Regeln.Berge[m.Ziel].Hoehe >= 6000) Tal(w).NeuHoch++; } });
            H<FahrtBeginnt>("probe2", m => { foreach (int w in m.Fahrt.Leute) if (klasse.ContainsKey(w)) { Tal(w).Touren++; imJahr[w] = imJahr.GetValueOrDefault(w) + 1; if (k.Regeln.Berge[m.Fahrt.Ziel].Hoehe >= 6000) Tal(w).Hoch.Add(w); if (k.Regeln.Berge[m.Fahrt.Ziel].Hoehe >= 8000) Tal(w).Acht.Add(w); } if (m.Fahrt.Von != "planung") return; var t = Tal(m.Fahrt.Leiter); if (Grosswand(m.Fahrt.Ziel, m.Fahrt.Route)) t.WandHoch++; if (k.Planung.Jahresplan(m.Fahrt.Leiter).FirstOrDefault(v => v.FahrtNr == m.Fahrt.Nr)?.Art == Vorhabenart.Projekt) { t.Gross++; if (k.Regeln.Berge[m.Fahrt.Ziel].Hoehe >= 6000) t.GrossHoch++; } });
            H<FahrtGeplant>("probe", _ => Z().Geplant++); H<FahrtBeginnt>("probe", m => { var z = Z(); z.Los++; P(z.Gegend, Gegend(k, m.Fahrt.Ziel)); P(z.Berg, m.Fahrt.Ziel); P(z.Leiter, m.Fahrt.Von + " " + (k.Planung.Jahresplan(m.Fahrt.Leiter).FirstOrDefault(v => v.FahrtNr == m.Fahrt.Nr)?.Art.ToString() ?? "ohne Plan")); if (k.Regeln.Berge[m.Fahrt.Ziel].Hoehe >= 6000) P(z.Hoch6, k.Regeln.Berge[m.Fahrt.Ziel].Name); foreach (int w in m.Fahrt.Leute) if (klasse.TryGetValue(w, out int c)) { z.Touren[c]++; if (k.Regeln.Berge[m.Fahrt.Ziel].Hoehe >= 6000) z.Hoch[c]++; if (Gegend(k, m.Fahrt.Ziel) != "Alpen") z.Weit[c]++; } if (k.Regeln.Berge[m.Fahrt.Ziel].Hoehe >= 6000) je6000.UnionWith(m.Fahrt.Leute); });
            H<VomBergZurueck>("probe", m => { if (m.Ergebnis.Oben.Count > 0) { Z().Oben++; P(Z().ObenArt, m.Fahrt.Von + " " + (k.Planung.Jahresplan(m.Fahrt.Leiter).FirstOrDefault(v => v.FahrtNr == m.Fahrt.Nr)?.Art.ToString() ?? "ohne Plan")); } else Z().Umkehr++; if (k.Regeln.Berge[m.Fahrt.Ziel].Hoehe >= 6000) oben6000.UnionWith(m.Ergebnis.Oben); }); H<FahrtGeplatzt>("probe", m => P(Z().Platzt, m.Grund.ToString())); H<NichtDabei>("probe", m => P(Z().Raus, m.Grund.ToString())); H<GeldFehlt>("probe", _ => P(Z().Raus, "GeldFehlt")); H<Abgesagt>("probe", m => P(Z().Nein, m.Grund.ToString())); H<FahrtVerschoben>("probe", _ => Z().Verschoben++); H<ZiehtWeiter>("probe", _ => Z().Weiter++);
            H<TraumErfuellt>("probe", _ => erfuellt++); H<TraumGeaendert>("probe", m => { if (m.Alt is null) traum++; else aufgegeben++; });
        }
        Hoere(); void Streiche(DateOnly tag, bool nurGrosse) { foreach (var f in k.Fahrten.Alle.Where(f => f.Stand == Fahrtstand.Geplant && f.Abreise == tag && (!nurGrosse || f.Art == Fahrtart.Expedition)).ToArray()) if (f.Stand == Fahrtstand.Geplant) { k.Fahrten.SageAb(f, Platzgrund.KeineGenehmigung); gestrichen++; } }
        double Sicher(DateOnly bisTag)
        {
            double zeit = 0; int mal = 0; var tag = DateOnly.MinValue; while (k.Heute < bisTag)
            {
                var ziel = new DateOnly(k.Heute.Year, k.Heute.Month, 1).AddMonths(1); if (ziel > bisTag) ziel = bisTag; if (mal == 0) { staende.Add(Weltprobe.Stand(k)); if (staende.Count > 5) staende.RemoveAt(0); }
                try { zeit += Weltprobe.Laufe(k, ziel); mal = 0; }
                catch (Exception e) when (e is AggregateException or InvalidOperationException && mal < 8)
                {
                    tag = tag > k.Heute ? tag : k.Heute; mal++; abstuerze++; Console.Error.WriteLine($"Absturz {k.Heute}, {mal}. Mal: {e.GetBaseException().Message}"); still = true; k = Karrierewelt.Laden(k.Kern, System.Text.Json.Nodes.JsonNode.Parse(staende[Math.Max(0, staende.Count - mal)])!.AsObject(), null); Hoere(); k.Messung.An = true;
                    while (k.Heute.AddDays(1) < tag) { if (mal > 1) Streiche(k.Heute.AddDays(1), true); Weltprobe.Laufe(k, k.Heute.AddDays(1)); } Streiche(tag, false); still = false;
                }
            }
            return zeit;
        }
        string F(double x) => x.ToString("0.0", CultureInfo.InvariantCulture); string L(Dictionary<string, int> d, int n = 9) => string.Join(", ", d.OrderByDescending(x => x.Value).Take(n).Select(x => x.Key + " " + x.Value));
        void Zeige(int d, Zeitraum z)
        {
            aus.WriteLine($"ab {1963 + d * 10}: geplant {z.Geplant}, los {z.Los}, oben {z.Oben}, umgekehrt {z.Umkehr}, verschoben {z.Verschoben}, weitergezogen {z.Weiter}"); for (int c = 0; c < 3; c++) if (z.Leute[c] > 0) aus.WriteLine($"   {Klasse[c]} ({z.Leute[c]} Jahre): Touren im Jahr {F((double)z.Touren[c] / z.Leute[c])}, nicht in die Alpen {F((double)z.Weit[c] / z.Leute[c])}, über 6.000 m {((double)z.Hoch[c] / z.Leute[c]).ToString("0.00", CultureInfo.InvariantCulture)}");
            aus.WriteLine($"   wohin: {L(z.Gegend)}"); aus.WriteLine($"   Berge: {string.Join(", ", z.Berg.OrderByDescending(x => x.Value).Take(12).Select(x => k.Regeln.Berge[x.Key].Name + " " + x.Value))}, {z.Berg.Count} verschiedene"); aus.WriteLine($"   ab 6.000 m: {z.Hoch6.Values.Sum()} Fahrten ({L(z.Hoch6, 14)})"); aus.WriteLine($"   warum: {L(z.Leiter)}, davon oben: {L(z.ObenArt)}"); aus.WriteLine($"   geplatzt: {z.Platzt.Values.Sum()} ({L(z.Platzt)})"); aus.WriteLine($"   einzelne fielen aus: {L(z.Raus)}"); aus.WriteLine($"   Nein gesagt: {L(z.Nein)}");
        }
        k.Messung.An = true; double s = 0; for (int jahr = 1963; jahr <= bis; jahr++)
        {
            klasse.Clear(); var l = k.Bestand.Lebende.Select(p => p.Nummer).Where(n => k.Leute.Rolle(n) == Leuterolle.Kletterer && k.Leute.KannKlettern(n) && k.Bestand.Alter(n) >= 16 && k.Ruhm.Stand(n) != Karrierestand.Rente).ToArray(); var beste = l.OrderByDescending(n => Math.Max(k.Leute.Koennen(n, Faehigkeit.Fels), k.Leute.Koennen(n, Faehigkeit.Eis))).ThenBy(n => n).Take(30).ToHashSet(); foreach (int n in l) { klasse[n] = beste.Contains(n) ? 2 : k.Planung.Bedeutung(n) == Bedeutung.Hobby ? 0 : 1; Z().Leute[klasse[n]]++; kletterer.Add(n); Tal(n).Jahre++; Tal(n).Alle.Add(n); } imJahr.Clear(); s += Sicher(new DateOnly(jahr + 1, 1, 1)); foreach (int n in l) if (!imJahr.ContainsKey(n)) Tal(n).Zuhause++; if (jahr % 10 == 2 || jahr == bis) { int d = (jahr - 1963) / 10; if (je.TryGetValue(d, out var fertig)) Zeige(d, fertig); aus.Flush(); } if (jahr % 5 == 4) Console.Error.WriteLine($"Ende {jahr}: {s:0} s, {k.Bestand.Lebende.Count} Leute");
        }
        aus.WriteLine(Weltprobe.Zeiten(k)); aus.WriteLine($"{leute} Leute, 1963 bis {bis}, {s:0} Sekunden, {abstuerze} Abstürze am Berg umgangen, dafür {gestrichen} Fahrten gestrichen");
        aus.WriteLine($"Von {kletterer.Count} Kletterern waren {je6000.Count} je an einem Berg über 6.000 m, {oben6000.Count} oben. Träume neu {traum}, geändert {aufgegeben}, erfüllt {erfuellt}"); aus.WriteLine("| Talent | Leute | je über 6.000 m | je am Achttausender | Touren im Jahr | Jahre ohne Tour | große Projekte | davon über 6.000 m | große Wände ab 6.000 m geplant | neue Routen El Capitan | neue Routen über 6.000 m |"); foreach (var (t, z) in talent) if (z.Alle.Count > 0) aus.WriteLine($"| {t} | {z.Alle.Count} | {z.Hoch.Count} ({100.0 * z.Hoch.Count / z.Alle.Count:0} %) | {z.Acht.Count} | {F((double)z.Touren / z.Jahre)} | {100.0 * z.Zuhause / z.Jahre:0} % | {z.Gross} | {z.GrossHoch} | {z.WandHoch} | {z.NeuElCap} | {z.NeuHoch} |"); aus.WriteLine($"Kletterer je über 6.000 m, ohne Träger und andere: {talent.Values.Sum(z => z.Hoch.Count)}. Verschiedene Berge: {je.Values.SelectMany(z => z.Berg.Keys).Distinct().Count()}");
        int liegt = kletterer.Count(Liegt); aus.WriteLine($"Große Höhe liegt {liegt} Kletterern, davon {passtHoehe.Count} je über 6.000 m, den anderen {kletterer.Count - liegt} nicht, davon {fremdHoch.Count}. Deren Gründe: {string.Join(", ", fremd.OrderByDescending(x => x.Value.Mal).Select(x => $"{x.Key} {x.Value.Mal} mal, {x.Value.Wer.Count} Leute"))}");
        aus.WriteLine("Laufende Träume: " + string.Join(", ", k.Bestand.Lebende.Select(p => k.Planung.Lebenstraum(p.Nummer)).Where(v => v is not null).GroupBy(v => v!.Nr).OrderByDescending(g => g.Count()).Take(12).Select(g => k.Kern.Texte.HoleIn(false, "karriere_planung.ziel_" + g.Key) + " " + g.Count()))); k.Messung.An = false;
        var (ruhig, sommer, unterwegs, langsam) = Weltprobe.ZweiWochen(k, bis + 1); aus.WriteLine($"{bis + 1}: ruhige Woche {ruhig * 1000:0} ms, Hochsommer {sommer * 1000:0} ms, {unterwegs} Leute unterwegs. {langsam}"); return 0;
    }
    /// <summary>Sucht den ersten Tag, an dem eine geladene Welt anders weitergeht, und zeigt, wo.</summary>
    public static int Gleich(int leute, DateOnly ab, DateOnly bis, TextWriter aus)
    {
        var a = Weltprobe.Neu(leute); Weltprobe.Laufe(a, ab); var b = Weltprobe.NachDemLaden(a); while (a.Heute < bis)
        {
            Weltprobe.Laufe(a, a.Heute.AddDays(1)); Weltprobe.Laufe(b, b.Heute.AddDays(1)); var (x, y) = (Weltprobe.Stand(a), Weltprobe.Stand(b)); if (x == y) continue; aus.WriteLine("anders am " + a.Heute); Zeige("", a.Speichern(), b.Speichern(), aus, 0); return 1;
        }
        aus.WriteLine("gleich bis " + bis); return 0;
    }
    private static int Zeige(string wo, System.Text.Json.Nodes.JsonNode? a, System.Text.Json.Nodes.JsonNode? b, TextWriter aus, int mal)
    {
        string x = a?.ToJsonString() ?? "null", y = b?.ToJsonString() ?? "null"; if (x == y || mal > 25) return mal; if (x.Length + y.Length < 400) { aus.WriteLine($"{wo}: {x} | {y}"); return mal + 1; }
        if (a is System.Text.Json.Nodes.JsonObject o && b is System.Text.Json.Nodes.JsonObject p) { foreach (var k in o.Select(e => e.Key).Union(p.Select(e => e.Key)).ToArray()) mal = Zeige(wo + "." + k, o[k], p[k], aus, mal); return mal; }
        if (a is System.Text.Json.Nodes.JsonArray l && b is System.Text.Json.Nodes.JsonArray m) { if (l.Count != m.Count) aus.WriteLine($"{wo}: {l.Count} | {m.Count}"); for (int i = 0; i < Math.Min(l.Count, m.Count); i++) mal = Zeige(wo + "[" + i + "]", l[i], m[i], aus, mal); return mal; } aus.WriteLine($"{wo}: {x[..Math.Min(300, x.Length)]} | {y[..Math.Min(300, y.Length)]}"); return mal + 1;
    }
    private static string Gegend(Karrierewelt k, string ziel) { var b = k.Regeln.Berge[ziel]; return ziel.StartsWith("OBJ_ALPS", StringComparison.Ordinal) ? "Alpen" : ziel.Split('_') is { Length: > 1 } t ? t[1] : b.Laender[0]; }

    public static int Blaetter(TextWriter aus)
    {
        var k = Weltprobe.Neu(200); var uhr = System.Diagnostics.Stopwatch.StartNew(); int n = 0, r = 0, lin = 0, wand = 0; var je = new List<(double, string)>();
        foreach (var b in k.Regeln.Berge.Alle.Where(b => k.Fern.HatBlatt(b.Id))) { double t = uhr.Elapsed.TotalMilliseconds; var l = k.Fern.Routen(b.Id); n++; r += l.Count(x => x.Bekannt); lin += l.Count(x => !x.Bekannt); wand += l.Count(x => x.InDerWand); je.Add((uhr.Elapsed.TotalMilliseconds - t, b.Name)); }
        aus.WriteLine($"{n} Ziele mit Blatt, {r} bekannt, {lin} offen, {wand} in der Wand, {uhr.Elapsed.TotalMilliseconds:0} ms"); foreach (var x in je.OrderByDescending(x => x.Item1).Take(5)) aus.WriteLine($"{x.Item1:0} ms {x.Item2}");
        uhr.Restart(); foreach (var b in k.Regeln.Berge.Alle.Where(b => k.Fern.HatBlatt(b.Id))) _ = k.Fern.Routen(b.Id); aus.WriteLine($"noch einmal {uhr.Elapsed.TotalMilliseconds:0} ms");
        foreach (var z in new[] { "OBJ_ALPS_BERNESE_ALPS_EIGER", "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST" }) foreach (var x in k.Fern.Routen(z).Take(60)) aus.WriteLine(x.ToString());
        return 0;
    }
}
