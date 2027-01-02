using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
namespace Pruef;

// Ganze Lebensläufe mitschreiben (eigene Figur und andere) und alle Leute auf Unsinn absuchen.
//   leben --ab N --zahl 1 --bis 2000 --leute 1000 [--affe] --aus PFAD
public static class Leben
{
    sealed class Hoert : Thema { public override string Kennung => "p5ohr"; public readonly List<Meldung> Neu = new(); protected override void Verbinde() => Auf<Meldung>(Neu.Add); }
    sealed class P { public List<(DateOnly T, string S)> E = new(); public int MinKonto = int.MaxValue, MaxKonto = int.MinValue; public List<string> Jahre = new(); public int Heiraten, Umzuege, Berufe, Touren; }

    public static void Lauf()
    {
        string aus = Start.Opt("--aus", "/tmp/p5log"); Directory.CreateDirectory(aus);
        bool affe = Start.A.Contains("--affe");
        for (long saat = Start.Zahl("--ab", 1); saat < Start.Zahl("--ab", 1) + Start.Zahl("--zahl", 1); saat++) Eins(saat, affe, aus);
    }

    static void Eins(long saat, bool affe, string aus)
    {
        Hoert o = null; var grund = Themenwahl.Echt.Und(() => o = new Hoert()); Bau.Wahl = grund;
        var l = Start.Opt("--leben", Bau.Leben[saat % Bau.Leben.Length]); var r = new Random((int)saat);
        var k = Bau.Neu(saat, Start.Zahl("--leute", 1000), l, fragt: true);
        var ende = new DateOnly(Start.Zahl("--bis", 2000), 1, 1); var uhr = System.Diagnostics.Stopwatch.StartNew(); double max = Start.Zahl("--min", 18);
        var wer = new Dictionary<int, P>(); P Von(int n) { if (!wer.TryGetValue(n, out var p)) wer[n] = p = new P(); return p; }
        var funde = new SortedDictionary<string, (int N, List<string> B)>(); var krank = new List<(int Wer, DateOnly Ab, string Ziel, DateOnly Bis)>();
        void Fund(string w, string d) { if (!funde.TryGetValue(w, out var a)) a = (0, new()); if (a.B.Count < 6) a.B.Add(d); funde[w] = (a.N + 1, a.B); }
        string N(int n) => n == 0 ? "-" : k.Bestand.Finde(n) is { } m ? $"{m.Name}#{n}({k.Bestand.Alter(n)}{(m.Kletterer.Frau ? "w" : "m")})" : "#" + n;
        string B(string id) => string.IsNullOrEmpty(id) ? "-" : k.Regeln.Berge.Finde(id)?.Name ?? id;
        void Ev(int n, string s) { if (n > 0) Von(n).E.Add((k.Heute, s)); }
        int Alter(int n) => k.Bestand.Alter(n);
        int spieler = k.Spieler; var jahr = 0;
        var gesehen = new HashSet<Buchung>();
        void Stand(int y)
        {
            var neu = k.Geld.Buchungen(spieler).Where(b => gesehen.Add(b)).ToArray(); if (neu.Length > 0) Von(spieler).Jahre.Add($"   Geld bis Anfang {y}: " + string.Join(", ", neu.GroupBy(b => b.Was).Select(g => $"{g.Key} {g.Sum(b => b.Betrag)} ({g.Count()}x)")));
            foreach (var m in k.Bestand.Lebende.ToArray())
            {
                int n = m.Nummer; var p = Von(n); int konto = k.Geld.Konto(n); p.MinKonto = Math.Min(p.MinKonto, konto); p.MaxKonto = Math.Max(p.MaxKonto, konto);
                int pn = k.Beziehungen.PartnerNummer(n);
                p.Jahre.Add($"{y} | {Alter(n)} J | {m.Kletterer.Heimat} | {k.Geld.Beruf(n)} | Lohn {k.Geld.Lohn(n)} | Konto {konto} | Partner {N(pn)} {k.Beziehungen.Stand(n)} | Kinder {k.Beziehungen.Kinder(n)} | {k.Ruhm.Stand(n)} | Ansehen {k.Ruhm.Ansehen(n):0} Ruhm {k.Ruhm.Ruhm(n):0} Werk {k.Ruhm.Lebenswerk(n):0} | {m.Art}");
            }
        }
        Stand(1963);
        var spur = Start.A.SkipWhile(x => x != "--spur").Skip(1).Take(1).SelectMany(x => x.Split(',')).Select(int.Parse).ToArray(); var letzt = new Dictionary<int, (int K, string B, string S)>();
        try
        {
            while (k.Heute < ende && uhr.Elapsed.TotalMinutes < max && k.SpielerLebt)
            {
                if (affe) Affe.Woche(k, r, l);
                for (int t = 0; t < 7; t++)
                {
                    var schonKrank = k.Bestand.Lebende.Select(m => m.Nummer).Where(n => k.Leute.KrankBis(n) is { } kb0 && kb0 > k.Heute.AddDays(3)).ToHashSet(); k.Weiter(1); var neu = o.Neu.ToArray(); o.Neu.Clear();
                    foreach (var m in neu)
                    {
                        switch (m)
                        {
                            case Gestorben g: Ev(g.Wer, $"GESTORBEN {g.Art} {B(g.Ziel)} {g.Ursache}"); if (Alter(g.Wer) > 100) Fund("stirbt ueber 100", N(g.Wer)); break;
                            case Verletzt v: Ev(v.Wer, $"verletzt Schwere {v.Schwere} bis {v.Bis:yyyy-MM-dd}"); break;
                            case Zusammengekommen z: Ev(z.Wer, "zusammen mit " + N(z.Partner)); Ev(z.Partner, "zusammen mit " + N(z.Wer)); Paar("zusammen", z.Wer, z.Partner); break;
                            case Zusammengezogen z: Ev(z.Wer, "zieht zusammen mit " + N(z.Partner)); Paar("zieht zusammen", z.Wer, z.Partner); break;
                            case Geheiratet g: Ev(g.Wer, "heiratet " + N(g.Partner)); Von(g.Wer).Heiraten++; if (g.Partner > 0) { Ev(g.Partner, "heiratet " + N(g.Wer)); Von(g.Partner).Heiraten++; } Paar("heiraten", g.Wer, g.Partner); break;
                            case Getrennt g: Ev(g.Wer, "getrennt von " + N(g.Partner)); Ev(g.Partner, "getrennt von " + N(g.Wer)); break;
                            case PartnerWeg g: Ev(g.Wer, $"Partner weg {N(g.Partner)} tot={g.Tot}"); break;
                            case KindGeboren kg:
                                {
                                    Ev(kg.Elternteil, $"Kind {kg.Nummer} geboren mit {N(kg.Anderer)}"); Ev(kg.Anderer, $"Kind geboren mit {N(kg.Elternteil)}");
                                    foreach (var e in new[] { kg.Elternteil, kg.Anderer }) if (e > 0 && k.Bestand.Finde(e) is { } em) { int a = Alter(e); if (em.Kletterer.Frau && (a < 18 || a > 45)) Fund(a < 18 ? "Mutter unter 18" : "Mutter ueber 45", $"saat {saat} {k.Heute} {N(e)}"); if (!em.Kletterer.Frau && (a < 18 || a > 65)) Fund(a < 18 ? "Vater unter 18" : "Vater ueber 65", $"saat {saat} {k.Heute} {N(e)}"); if (!em.Lebt && e == kg.Elternteil) Fund("Kind von Toter", $"{N(e)}"); }
                                    if (kg.Anderer > 0 && k.Bestand.Finde(kg.Anderer) is { } a2 && k.Bestand.Finde(kg.Elternteil) is { } a1 && a1.Kletterer.Frau == a2.Kletterer.Frau) Fund("Kind von zwei Gleichgeschlechtlichen", $"saat {saat} {N(kg.Elternteil)} {N(kg.Anderer)}");
                                    break;
                                }
                            case Umgezogen u: Ev(u.Wer, $"zieht um {u.Von} -> {u.Nach}" + (u.NichtsDabei ? " mit nichts" : "")); Von(u.Wer).Umzuege++; break;
                            case KarriereGeaendert g: Ev(g.Wer, $"Karriere {g.Alt}->{g.Neu}"); if (g.Neu == Karrierestand.Rente && Alter(g.Wer) < 25) Fund("hoert unter 25 auf", $"saat {saat} {k.Heute} {N(g.Wer)}"); break;
                            case MentorGefunden g: Ev(g.Schueler, "Mentor " + N(g.Mentor)); if (k.Bestand.Finde(g.Mentor) != null && Alter(g.Mentor) + 0 < Alter(g.Schueler)) Fund("Mentor juenger als Schueler", $"saat {saat} {k.Heute} Schueler {N(g.Schueler)} Mentor {N(g.Mentor)}"); break;
                            case RivaleGeworden g: Ev(g.Wer, "Rivale " + N(g.Gegen)); break;
                            case FahrtBeginnt b:
                                foreach (var w in b.Fahrt.Leute)
                                {
                                    if (k.Bestand.Finde(w) is not { Lebt: true }) continue; Von(w).Touren++; int a = Alter(w);
                                    if (a < 16) Fund("unter 16 auf Fahrt", $"saat {saat} {k.Heute} {N(w)} {b.Fahrt.Art} {B(b.Fahrt.Ziel)}");
                                    if (a > 70) Fund("ueber 70 auf Fahrt", $"saat {saat} {k.Heute} {N(w)} {b.Fahrt.Art} {B(b.Fahrt.Ziel)}");
                                    if (schonKrank.Contains(w) && k.Leute.KrankBis(w) is { } kb && kb > k.Heute) Fund("krank oder verletzt auf Fahrt", $"saat {saat} {k.Heute:yyyy-MM-dd} fahrt {b.Fahrt.Nr} {N(w)} krank bis {kb:yyyy-MM-dd} kannKlettern {k.Leute.KannKlettern(w)} verletzt am {Von(w).E.LastOrDefault(e => e.S.StartsWith("verletzt")).T:yyyy-MM-dd} kommt so oft vor: fahrtbeginn {b.Fahrt.Abreise:yyyy-MM-dd} {b.Fahrt.Art} {B(b.Fahrt.Ziel)} leiter {b.Fahrt.Leiter == w}");
                                    if (schonKrank.Contains(w) && k.Leute.KrankBis(w) is { } kb2 && kb2 > k.Heute.AddDays(3)) krank.Add((w, k.Heute, b.Fahrt.Ziel, kb2));
                                    if (k.Ruhm.Stand(w) == Karrierestand.Rente) Fund("in Rente auf Fahrt", $"saat {saat} {k.Heute} {N(w)} {B(b.Fahrt.Ziel)}");
                                    Ev(w, $"Abfahrt {b.Fahrt.Art} {B(b.Fahrt.Ziel)} (Leiter {(b.Fahrt.Leiter == w ? "selbst" : N(b.Fahrt.Leiter))}, {b.Fahrt.Leute.Count} Leute, von {b.Fahrt.Von})");
                                }
                                break;
                            case VomBergZurueck v: break;
                            case FahrtVorbei v: foreach (var w in v.Fahrt.Leute) Ev(w, $"wieder zuhause von {B(v.Fahrt.Ziel)}"); break;
                            case BleibtDort bd: Ev(bd.Wer, "bleibt dort " + B(bd.Fahrt.Ziel)); break;
                            default:
                                if (m.GetType().Name is "BerufGewechselt" or "VertragGeschlossen" or "VertragBeendet" or "KreditAufgenommen" or "WohnungGewechselt" or "Geehrt")
                                {
                                    var pw = m.GetType().GetProperty("Wer")?.GetValue(m) as int? ?? 0; Ev(pw, m.ToString()); if (m.GetType().Name == "BerufGewechselt") Von(pw).Berufe++;
                                }
                                break;
                        }
                    }
                    foreach (var sp in spur) if (k.Bestand.Finde(sp) is { } sm)
                    {
                        var jetzt = (K: k.Geld.Konto(sp), B: k.Geld.Beruf(sp), S: $"{k.Beziehungen.Stand(sp)}/{k.Beziehungen.Kinder(sp)}");
                        var ev = neu.Where(m => m.GetType().GetProperty("Wer")?.GetValue(m) is int w && w == sp).Select(m => m.ToString()).ToArray();
                        if (!letzt.TryGetValue(sp, out var alt)) Console.WriteLine($"SPUR {sp} {k.Heute} neu da: {sm.Name} geb {sm.Kletterer.Geburtstag} {sm.Art} konto {jetzt.K} beruf {jetzt.B} {jetzt.S} wohnt {sm.Kletterer.Heimat} lohn {k.Geld.Lohn(sp)}");
                        else if (Math.Abs(jetzt.K - alt.K) > 900 || jetzt.B != alt.B || jetzt.S != alt.S) Console.WriteLine($"SPUR {sp} {k.Heute} konto {alt.K}->{jetzt.K} beruf {alt.B}->{jetzt.B} {jetzt.S} lohn {k.Geld.Lohn(sp)} ueber {k.Geld.Ueberschuss(sp)} | {string.Join("; ", ev)}");
                        letzt[sp] = jetzt;
                    }
                    if (k.Heute.Month == 1 && k.Heute.Day == 1 && k.Heute.Year != jahr) { jahr = k.Heute.Year; Stand(jahr); }
                    if (!k.SpielerLebt) break;
                }
                void Paar(string w, int a, int b) { }
            }
        }
        catch (Exception e) { Affe.Fehler("leben saat " + saat, e); }
        // Paare werden hier geprüft, beim Zustandekommen
        foreach (var (n, p) in wer)
            foreach (var (tag, s) in p.E)
                if (s.StartsWith("zusammen mit ") || s.StartsWith("heiratet ")) { var i = s.IndexOf('#'); var j = s.IndexOf('(', i + 1); if (i > 0 && int.TryParse(s.AsSpan(i + 1, j - i - 1), out int q) && k.Bestand.Finde(q) is { } other && k.Bestand.Finde(n) is { } me) { int a1 = me.Kletterer.Alter(tag), a2 = other.Kletterer.Alter(tag); if (a1 < 18) Fund("unter 18 " + (s[0] == 'h' ? "verheiratet" : "Paar"), $"saat {saat} {tag} {me.Name}#{n} {a1} mit {other.Name}#{q} {a2}"); if (Math.Abs(a1 - a2) > 25 && a1 > a2) Fund("Altersabstand ueber 25", $"saat {saat} {tag} {me.Name}#{n} {a1} mit {other.Name}#{q} {a2}"); } }
        foreach (var (n, p) in wer)
        {
            if (k.Bestand.Finde(n) is not { } m) continue;
            if (p.Heiraten > 3) Fund("mehr als 3 Heiraten", $"saat {saat} {N(n)} {p.Heiraten}");
            if (p.Umzuege > 10) Fund("mehr als 10 Umzuege", $"saat {saat} {N(n)} {p.Umzuege}");
            if (p.Berufe > 15) Fund("mehr als 15 Berufswechsel", $"saat {saat} {N(n)} {p.Berufe}");
            var t = k.Ruhm.TourenVon(n);
            foreach (var g in t.GroupBy(x => x.Tag.Year)) if (g.Count() > 25) Fund("mehr als 25 Touren im Jahr", $"saat {saat} {N(n)} {g.Key}: {g.Count()}");
            foreach (var g in t.GroupBy(x => x.Tag)) if (g.Select(x => x.Ziel).Distinct().Count() > 1) Fund("am selben Tag an zwei Bergen", $"saat {saat} {N(n)} {g.Key:yyyy-MM-dd} {string.Join(" und ", g.Select(x => B(x.Ziel)))}");
            foreach (var x in t) { if (x.Tag > k.Heute) Fund("Tour in der Zukunft", N(n)); if (m.Todestag is { } td && x.Tag > td) Fund("Tour nach dem Tod", $"saat {saat} {N(n)} {x.Tag} tot {td}"); }
        }
        int touren_alle = 0, ab = 0; var abB = new SortedDictionary<string, int>();
        foreach (var (n, p) in wer) foreach (var x in k.Ruhm.TourenVon(n)) { touren_alle++; if (x.Route.Contains("_ABSTIEG")) { ab++; var key = B(x.Ziel) + " | " + k.Ruhm.Routenname(x.Ziel, x.Route) + (x.Oben.Contains(n) ? " | oben" : ""); abB[key] = abB.GetValueOrDefault(key) + 1; } }
        Fund($"Personentouren gesamt {touren_alle}, davon auf Abstiegswegen {ab}", string.Join("\n      ", abB.OrderByDescending(z => z.Value).Take(15).Select(z => z.Value + "x " + z.Key)));
        int serien = 0; var sb = new List<string>(); int serienOben = 0; foreach (var (n, p) in wer) { var t = k.Ruhm.TourenVon(n).OrderBy(x => x.Tag).ToArray(); int a = 0; for (int i = 1; i <= t.Length; i++) if (i == t.Length || t[i].Ziel != t[a].Ziel || t[i].Route != t[a].Route) { if (i - a >= 5 && t[i - 1].Tag.DayNumber - t[a].Tag.DayNumber <= 90) { serien++; if (t.Skip(a).Take(i - a - 1).Any(x => x.Oben.Contains(n))) serienOben++; sb.Add($"{i - a}x hoch[{string.Join(" ", t.Skip(a).Take(i - a).Take(12).Select(x => x.Hoechster.ToString("0")))}] dabei {string.Join(",", t.Skip(a).Take(i - a).Select(x => x.Oben.Count + x.Dabei.Count).Distinct())} (oben {t.Skip(a).Take(i - a).Count(x => x.Oben.Contains(n))}, art {string.Join("/", t.Skip(a).Take(i - a).Select(x => x.Art).Distinct())}) {N(n)} {B(t[a].Ziel)} | {k.Ruhm.Routenname(t[a].Ziel, t[a].Route)} {t[a].Tag:yyyy-MM-dd} bis {t[i - 1].Tag:yyyy-MM-dd}"); } a = i; } }
        Fund($"dieselbe Route 5+ mal hintereinander binnen 90 Tagen: {serien}, davon nach einem Erfolg weiter dieselbe {serienOben}", string.Join("\n      ", sb.OrderByDescending(x => int.Parse(x[..x.IndexOf('x')])).Take(6)));
        int schulden = 0, schuldenFest = 0; foreach (var m in k.Bestand.Lebende) { if (k.Geld.Konto(m.Nummer) < -5000) { schulden++; if (k.Geld.Beruf(m.Nummer) is "STUDENT" or "PART_TIME_5" or "PART_TIME_11" or "UNEMPLOYED" or "ARBEITSLOS" or "SKI_WORK") schuldenFest++; } }
        Fund($"lebende mit mehr als 5000 Schulden {schulden}, davon Teilzeit/Student/ohne Arbeit {schuldenFest}", "");
        int geklettert = 0; foreach (var kr in krank) { var x = k.Ruhm.TourenVon(kr.Wer).FirstOrDefault(t => t.Ziel == kr.Ziel && t.Tag >= kr.Ab && t.Tag <= kr.Ab.AddDays(45) && t.Tag < kr.Bis); if (x is not null) { geklettert++; Fund("krank abgefahren UND geklettert", $"saat {saat} {N(kr.Wer)} ab {kr.Ab:yyyy-MM-dd} krank bis {kr.Bis:yyyy-MM-dd} Tour {x.Tag:yyyy-MM-dd} {B(x.Ziel)} oben {x.Oben.Contains(kr.Wer)}"); } }
        Fund($"krank (noch ueber 20 Tage) bei Abfahrt {krank.Count}, davon mit Tour am Berg {geklettert}", "");
        foreach (var ziel in new[] { "El Capitan", "Fitz Roy", "Devils Tower", "Matterhorn" })
        {
            var g = new SortedDictionary<string, (int N, int O, double W, int H, double Hoch)>(); foreach (var (n, p) in wer) foreach (var x in k.Ruhm.TourenVon(n)) { if (B(x.Ziel) != ziel) continue; var key = k.Ruhm.Routenname(x.Ziel, x.Route) + " {" + x.Route.Replace("ROUTE_", "").Replace("MM_NEU_", "") + "} " + (x.Art.ToString()) + (x.Winter ? " W" : ""); var a = g.GetValueOrDefault(key); g[key] = (a.N + 1, a.O + (x.Oben.Contains(n) ? 1 : 0), a.W + x.Wert, Math.Max(a.H, x.Stunden > 0 ? (int)x.Stunden : 0), a.Hoch + x.Hoechster); }
            Fund("Wege an " + ziel, string.Join("\n      ", g.OrderByDescending(z => z.Value.N).Select(z => $"{z.Key}: {z.Value.N} Personentouren, oben {z.Value.O}, Wert im Mittel {z.Value.W / z.Value.N:0}, laengste {z.Value.H} h, hoechster im Mittel {z.Value.Hoch / z.Value.N:0}")));
        }
        if (Start.Opt("--berg") is { } bn) { var da = new SortedDictionary<string, string>(); foreach (var (n, p) in wer) foreach (var x in k.Ruhm.TourenVon(n)) { if (B(x.Ziel) != bn) continue; string key = $"{x.Tag:yyyy-MM-dd} {x.Route.Replace("ROUTE_", "")} {string.Join(",", x.Oben.Concat(x.Dabei).OrderBy(v => v))}"; da[key] = $"{x.Ausgang} oben {x.Oben.Count} hoch {x.Hoechster:0} h {x.Stunden:0.0} winter {x.Winter} art {x.Art} koennen {string.Join(" ", x.Oben.Concat(x.Dabei).Select(v => $"F{k.Leute.Koennen(v, MountainMaster.Kern.Faehigkeit.Fels):0}E{k.Leute.Koennen(v, MountainMaster.Kern.Faehigkeit.Eis):0}A{k.Leute.Koennen(v, MountainMaster.Kern.Faehigkeit.Ausdauer):0}"))}"; } File.WriteAllLines(Path.Combine(Start.Opt("--aus", "/tmp/p5log"), $"berg_{saat}.txt"), da.Select(e => e.Key + " | " + e.Value)); }
        // Lebensläufe ausgeben
        var alle = k.Bestand.Alle.Where(m => wer.ContainsKey(m.Nummer)).ToArray();
        var wahl = new List<(string Warum, int N)> { ("eigene Figur", spieler) };
        wahl.AddRange(alle.OrderByDescending(m => k.Ruhm.Lebenswerk(m.Nummer)).Take(3).Select(m => ("sehr erfolgreich", m.Nummer)));
        wahl.AddRange(alle.Where(m => m.Art == Personenart.Kletterer).OrderBy(m => wer[m.Nummer].MinKonto).Take(2).Select(m => ("arm", m.Nummer)));
        wahl.AddRange(alle.Where(m => m.Art == Personenart.Kletterer).OrderByDescending(m => wer[m.Nummer].MaxKonto).Take(2).Select(m => ("reich", m.Nummer)));
        wahl.AddRange(alle.Where(m => m.Todestag is { } && m.Art == Personenart.Kletterer).OrderBy(m => m.Kletterer.Alter(m.Todestag.Value)).Take(2).Select(m => ("kurz", m.Nummer)));
        foreach (var sp in spur) if (wer.ContainsKey(sp)) wahl.Add(("verfolgt", sp));
        var zr = new Random((int)saat * 7);
        wahl.AddRange(alle.Where(m => m.Art == Personenart.Kletterer).OrderBy(_ => zr.Next()).Take(5).Select(m => ("zufällig", m.Nummer)));
        using (var w = new StreamWriter(Path.Combine(aus, $"leben_{saat}{(affe ? "a" : "")}.txt")))
            foreach (var (warum, n) in wahl.DistinctBy(x => x.N))
            {
                var m = k.Bestand[n]; var p = wer.GetValueOrDefault(n) ?? new P(); var kl = m.Kletterer;
                w.WriteLine($"=================== [{warum}] {m.Name}#{n} {(kl.Frau ? "w" : "m")} geb {kl.Geburtstag:yyyy-MM-dd} {kl.Land} {kl.Talent} {m.Art} {(m.Todestag is { } td ? "tot " + td.ToString("yyyy-MM-dd") : "lebt")} | Heiraten {p.Heiraten} Umzüge {p.Umzuege} Berufe {p.Berufe} Fahrten {p.Touren}");
                var touren = k.Ruhm.TourenVon(n);
                foreach (var z in p.Jahre)
                {
                    if (z.StartsWith(" ")) { w.WriteLine(z); continue; } int y = int.Parse(z[..4]); w.WriteLine(z);
                    var zeilen = p.E.Where(e => e.T.Year == y && !(e.S.StartsWith("wieder zuhause"))).Select(e => (e.T, e.S))
                        .Concat(touren.Where(x => x.Tag.Year == y).Select(x => (x.Tag, $"TOUR {B(x.Ziel)} | {k.Ruhm.Routenname(x.Ziel, x.Route)} | {x.Ausgang}{(x.Oben.Contains(n) ? " ich oben" : "")}{(x.Tote.Contains(n) ? " ich tot" : "")} | {x.Oben.Count + x.Dabei.Count} Leute{(x.Expedition ? " Exp" : "")}{(x.Winter ? " Winter" : "")}{(x.Flaschen ? " Flaschen" : "")} art {x.Art} wert {x.Wert:0} h {x.Stunden:0} hoch {x.Hoechster:0}"))).OrderBy(e => e.Item1);
                    foreach (var (tag, s) in zeilen) w.WriteLine($"      {tag:MM-dd} {s}");
                }
            }
        using (var w = new StreamWriter(Path.Combine(aus, $"funde_{saat}{(affe ? "a" : "")}.txt")))
        {
            w.WriteLine($"saat {saat} {l} bis {k.Heute:yyyy-MM-dd} lebt {k.SpielerLebt} Personen {k.Bestand.Anzahl} lebend {k.Bestand.AnzahlLebende} Minuten {uhr.Elapsed.TotalMinutes:0.0}");
            foreach (var (s, (n, b)) in funde) { w.WriteLine($"{n}x {s}"); foreach (var x in b) w.WriteLine("      " + x); }
            foreach (var (s, (n, d)) in Affe.Abstuerze) w.WriteLine($"{n}x ABSTURZ {s}\n{d}");
        }
        Console.WriteLine(File.ReadAllText(Path.Combine(aus, $"funde_{saat}{(affe ? "a" : "")}.txt")));
    }
}
