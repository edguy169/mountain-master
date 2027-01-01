using System.Collections;
using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: die reinen Regeln (Schwellen, Laden, Zählen)
    public static void Grenze37(int saat)
    {
        FragtSeiten.Fragt = false; var p = new Pr(saat, int.Parse(Environment.GetEnvironmentVariable("WOCHEN") ?? "2400"), 700); var g = new G(p); var k = g.k; int ich = k.Spieler;
        var antw = new Dictionary<string, int>(); void Z(string s) => antw[s] = antw.GetValueOrDefault(s) + 1;
        var asm = g.geld.GetType().Assembly; Type Typ(string n) => asm.GetTypes().First(t => t.Name == n);
        object Uni(string n) => RuntimeHelpers.GetUninitializedObject(Typ(n));
        var bez = p.T("Beziehungen"); var D = Pr.E(bez, "D")!; var ruhm = p.T("Ruhm"); var zeit = p.T("Zeit");
        var leute = p.Alle.Where(w => k.Bestand.Lebt(w)).ToList(); var rnd = new Random(saat);
        int Bits(UInt128 x) => (int)(ulong.PopCount((ulong)x) + ulong.PopCount((ulong)(x >> 64)));
        UInt128 Maske(string n) => (UInt128)Convert.ChangeType(Pr.E(D, n), typeof(UInt128))!;
        List<UInt128> Proben(UInt128 alle) { var bits = Enumerable.Range(0, 128).Where(i => ((alle >> i) & 1) != 0).ToList(); var l = new List<UInt128> { 0 }; for (int j = 0; j < 4000; j++) { UInt128 z = 0; int n = rnd.Next(0, 9); for (int q = 0; q < n && bits.Count > 0; q++) z |= (UInt128)1 << bits[rnd.Next(bits.Count)]; l.Add(z); } return l; }

        p.Versuch("Mentor", () =>
        {
            UInt128 nie = Maske("_mentorNie"), zwei = Maske("_mentorZwei"), plus = Maske("_mentorPlus"), minus = Maske("_mentorMinus");
            int braucht = (int)Pr.E(D, "_mentorBraucht")!, halb = (int)Pr.E(D, "_mentorHalbrente")!, el = (int)Pr.E(D, "_elite")!, au = (int)Pr.E(D, "_aussergewoehnlich")!;
            p.Info($"Mentor braucht {braucht}, halb {halb}, elite {el}, auss {au}");
            foreach (var z in Proben(zwei | plus | minus | nie))
                foreach (var t in Enum.GetValues<Talentstufe>())
                    foreach (bool h in new[] { false, true })
                    {
                        int pkt = 2 * Bits(z & zwei) + Bits(z & plus) - Bits(z & minus) + (t == Talentstufe.Elite ? el : t == Talentstufe.Aussergewoehnlich ? au : 0) + (h ? halb : 0);
                        bool soll = (z & nie) == 0 && pkt >= braucht; bool ist = (bool)Pr.M(D, "WillMentorSein", z, t, h)!;
                        if (soll != ist || rnd.Next(400) == 0) p.P("Mentor 24 ab den nötigen Punkten", $"Punkte {pkt} von {braucht}, nie {(z & nie) != 0}", soll, ist); else p.Ok++;
                        if ((z & nie) == 0) Z($"24 Mentor {Math.Clamp(pkt - braucht, -2, 2)}");
                    }
        });

        p.Versuch("Fragt selbst", () =>
        {
            UInt128 plus = Maske("_fragtPlus"), minus = Maske("_fragtMinus");
            foreach (var z in Proben(plus | minus).Take(800))
                foreach (bool frau in new[] { false, true })
                    foreach (int j in new[] { 1950, 1959, 1960, 1969, 1970, 1979, 1980, 1989, 1990, 1999, 2000, 2009, 2010, 2020, 2040 })
                    {
                        int pkt = Bits(z & plus) - Bits(z & minus); double latte = frau ? Convert.ToDouble(Pr.M(D, "Stufig", Pr.E(D, "_latteFrau"), j)) : Convert.ToDouble(Pr.E(D, "_latteMann"));
                        bool ist = (bool)Pr.M(D, "FragtSelbst", z, frau, j)!; if ((pkt >= latte) != ist) p.P("Privatdaten 231 ab der Latte", $"{pkt} gegen {latte}, {frau} {j}", pkt >= latte, ist); else p.Ok++;
                        Z($"231 {Math.Sign(pkt - latte)}");
                    }
        });

        p.Versuch("Tricks", () =>
        {
            var trickTyp = Typ("Trick"); double anstand = Convert.ToDouble(Pr.E(D, "_anstand")), je5 = Convert.ToDouble(Pr.E(D, "_jeFuenf")), traum = Convert.ToDouble(Pr.E(D, "_traum")), gross = Convert.ToDouble(Pr.E(D, "_gross")), riv = Convert.ToDouble(Pr.E(D, "_rivale"));
            var am = (IDictionary)Pr.E(D, "_anstandMal")!; var vm = (IDictionary)Pr.E(D, "_versuchungMal")!; var schwere = (IList)Pr.E(D, "_trickSchwere")!;
            UInt128 alle = 0; foreach (var key in am.Keys) alle |= (UInt128)key; foreach (var key in vm.Keys) alle |= (UInt128)key;
            var zs = Proben(alle).Take(300).ToList();
            foreach (var z in zs)
                foreach (int was in new[] { 0, 1, 2, 3 })
                    foreach (bool gr in new[] { false, true }) foreach (bool tr in new[] { false, true }) foreach (bool an in new[] { false, true })
                    {
                        double a0 = anstand, v = (tr ? traum : gr ? gross : 0) + (an ? riv : 0); foreach (DictionaryEntry e in am) if ((z & (UInt128)e.Key) != 0) a0 += Convert.ToDouble(e.Value); foreach (DictionaryEntry e in vm) if ((z & (UInt128)e.Key) != 0) v += Convert.ToDouble(e.Value);
                        double s = Convert.ToDouble(schwere[was]); double gleich = 50 + (v - s - a0) * 5 / je5;
                        foreach (double sym in new[] { gleich - 5, gleich, gleich + 5, 50, 0, 100 })
                        {
                            double a1 = a0 + (sym - 50) / 5 * je5; bool soll = v > a1 + s; bool ist = (bool)Pr.M(D, "Trickst", z, Enum.ToObject(trickTyp, was), sym, gr, tr, an)!;
                            if (soll != ist) p.P("Tricks 36 nur wenn die Versuchung größer ist als Anstand und Schwere", $"v {v}, a {a1}, s {s}", soll, ist); else p.Ok++;
                            Z($"36 {(v == a1 + s ? "genau" : soll ? "drüber" : "drunter")}");
                        }
                    }
        });

        p.Versuch("Glaube", () =>
        {
            var wagnis = Typ("Wagnis"); double sm = Convert.ToDouble(Pr.E(D, "SchrittM")), sw = Convert.ToDouble(Pr.E(D, "SchrittWert")), ab = Convert.ToDouble(Pr.E(D, "GlaubtAb"));
            var visionaer = leute.Where(w => Pr.M(bez, "Wesen", w)!.ToString()!.Contains("Visionaer")).Take(3).ToList(); var normal = leute.Where(w => !visionaer.Contains(w) && !Pr.M(bez, "Wesen", w)!.ToString()!.Contains("Visionaer")).Take(12).ToList();
            var gesch = (Array)Pr.E(bez, "_geschafft")!; var alleW = Enum.GetValues(wagnis).Cast<object>().ToList();
            foreach (var (was, satz) in alleW.SelectMany(w => new[] { (w, 0), (w, 1), (w, 2), (w, 3) }))
            {
                var echtT = gesch.GetValue(Convert.ToInt32(was))!; if (satz > 0) { var tt = echtT.GetType(); var t2 = Activator.CreateInstance(tt, satz == 1 ? 5000.0 : 0.0, satz == 3 ? 0.0 : 6000.0, satz == 2 ? k.Heute.Year - 1 : k.Heute.Year)!; gesch.SetValue(t2, Convert.ToInt32(was)); double sollW = satz == 2 ? 6000 : satz == 1 ? 5000 : 0; p.P("Glaube 42 Wissen aus dem Vorjahr zählt, aus diesem Jahr noch nicht", $"{was} Satz {satz}", sollW, Convert.ToDouble(Pr.M(bez, "Weiss", was))); }
                double weiss = Convert.ToDouble(Pr.M(bez, "Weiss", was)); string name = was.ToString()!;
                double? schritt = name is "OhneFlasche" or "Alpinstil" ? sm : name == "FreiKlettern" ? sw : null;
                var werte = schritt is { } st ? new[] { weiss + st - 1, weiss + st, weiss + st + 1, 0, 100000 } : new[] { 0.0, 1, 8000 };
                foreach (var leiter in normal.Take(3).Concat(visionaer.Take(2)).Append(ich))
                    foreach (var wer in normal.Skip(3).Take(3).Append(ich).Append(leiter))
                        foreach (double w in werte)
                            foreach (double vt in new[] { ab - 1, ab, ab + 1 })
                            {
                                if (wer != leiter && wer != ich) Pr.M(bez, "Setze", wer, leiter, vt, 50.0);
                                bool denkbar = schritt is { } s2 ? w <= weiss + s2 : weiss > 0;
                                bool vis = leiter == ich || visionaer.Contains(leiter); double v = wer != leiter && wer != ich ? Convert.ToDouble(k.Beziehungen.Vertrauen(wer, leiter)) : 0;
                                bool soll = denkbar || vis && (wer == leiter || wer == ich || v >= ab); bool ist = (bool)Pr.M(bez, "HaeltFuerMoeglich", wer, leiter, was, w)!;
                                if (soll != ist) p.P("Glaube 42 und 44 ein Schritt weiter, darüber nur mit Visionär und Vertrauen", $"{name} Wissen {weiss} Wert {w}, Vertrauen {v}, visionär {vis}", soll, ist); else p.Ok++;
                                Z($"42 {name} {(schritt is { } s3 ? Math.Sign(w - weiss - s3) : weiss > 0 ? 1 : 0)}"); if (!denkbar && vis && wer != leiter && wer != ich) Z($"44 Vertrauen {Math.Sign(v - ab)}");
                            }
                gesch.SetValue(echtT, Convert.ToInt32(was));
            }
        });

        p.Versuch("Nie vermarkten", () =>
        {
            var V = Pr.E(ruhm, "V")!; var mag = ((IEnumerable<string>)Pr.E(V, "MagNicht")!).ToList();
            foreach (int n in new[] { 0, 1, 2, 3 }) { if (n > mag.Count) continue; var s = mag.Take(n).Append("XYZ").ToHashSet(); p.P("RuhmVermarktung 346 ab zwei Dingen nie", $"{n}", n >= 2, (bool)Pr.M(V, "Nie", (IReadOnlySet<string>)s)!); }
        });

        p.Versuch("Passende Paare", () =>
        {
            var regeln = Pr.E(g.leu, "R")!; var passt = ((IEnumerable)Pr.E(regeln, "_passt")!).Cast<object>().Select(t => ((byte)t.GetType().GetField("Item1")!.GetValue(t)!, (byte)t.GetType().GetField("Item2")!.GetValue(t)!)).ToList(); var gegen = ((IEnumerable)Pr.E(regeln, "_gegen")!).Cast<object>().Select(t => ((byte)t.GetType().GetField("Item1")!.GetValue(t)!, (byte)t.GetType().GetField("Item2")!.GetValue(t)!)).ToList();
            var ks = leute.Take(90).Select(w => k.Bestand[w].Kletterer).ToList();
            foreach (var a in ks) foreach (var b in ks)
            {
                bool sg = gegen.Any(x => a.Eigenschaften.Contains(x.Item1) && b.Eigenschaften.Contains(x.Item2) || a.Eigenschaften.Contains(x.Item2) && b.Eigenschaften.Contains(x.Item1)); bool sp = passt.Any(x => a.Eigenschaften.Contains(x.Item1) && b.Eigenschaften.Contains(x.Item2));
                bool ig = (bool)Pr.M(regeln, "HatGegensatz", a, b)!, ip = (bool)Pr.M(regeln, "HatPassendes", a, b)!;
                if (sg != ig) p.P("Leuteregeln 146 Gegensatz ab einem Paar", $"{a.Nachname} {b.Nachname}", sg, ig); else p.Ok++; if (sp != ip) p.P("Leuteregeln 147 Passendes ab einem Paar", $"{a.Nachname} {b.Nachname}", sp, ip); else p.Ok++; Z($"146 {sg}"); Z($"147 {sp}");
            }
        });

        p.Versuch("Europa und Suez", () =>
        {
            var rr = Pr.E(Pr.E(zeit, "Z")!, "Reisen")!; var e = ((IEnumerable<double>)Pr.E(rr, "_europa")!).ToArray(); p.Info("Europa " + string.Join(' ', e));
            string LM(double b, double l) => (string)Pr.M(rr, "Landmasse", b, l)!;
            bool Eu(double b, double l) => LM(b, l) is "Eurasien" or "Großbritannien" or "Korsika" or "Lofoten" or "Island" && b >= e[0] && b <= e[1] && l >= Math.Min(e[2], -25) && l <= e[3];
            var bs = new[] { e[0] - .001, e[0], e[0] + .001, e[1] - .001, e[1], e[1] + .001, 46, 0, 60.0 }; var ls = new[] { Math.Min(e[2], -25) - .001, Math.Min(e[2], -25), Math.Min(e[2], -25) + .001, e[3] - .001, e[3], e[3] + .001, 8, 44.999, 45, 45.001, 27.999, 28, 28.001, 86, 139.0 };
            foreach (var b in bs) foreach (var l in ls) { var pt = new MountainMaster.Kern.Karriere.Zeit.Reisepunkt("x", "x", b, l); bool ist = (bool)Pr.M(rr, "Europa", pt)!; if (ist != Eu(b, l)) p.P("Reiseregeln 83 Rand von Europa", $"{b} {l}", Eu(b, l), ist); else p.Ok++; Z($"83 {ist}"); }
            var pts = new List<(double, double)>(); foreach (var b in new[] { 46.0, 60, 30, 0, -30, 35.7, 37, -25, -6, e[0], e[1] }) foreach (var l in ls.Concat(new[] { 31.0, 51, 134, 147 })) pts.Add((b, l));
            bool Ost(double b, double l) => LM(b, l) switch { "Eurasien" => !Eu(b, l) && l > 45, "Afrika" => l > 28, "Japan" or "Südkorea" or "Australien" or "Neuguinea" => true, _ => false };
            foreach (var a in pts) foreach (var b in pts) { bool soll = Eu(a.Item1, a.Item2) && Ost(b.Item1, b.Item2) || Eu(b.Item1, b.Item2) && Ost(a.Item1, a.Item2); bool ist = (bool)Pr.M(rr, "DurchSuez", new MountainMaster.Kern.Karriere.Zeit.Reisepunkt("a", "x", a.Item1, a.Item2), new MountainMaster.Kern.Karriere.Zeit.Reisepunkt("b", "x", b.Item1, b.Item2))!; if (soll != ist) p.P("Reiseregeln 189 durch den Suezkanal", $"{a} {b}", soll, ist); else p.Ok++; Z($"189 {ist}"); }
            p.Info("189 Landmassen " + string.Join(',', pts.Select(x => LM(x.Item1, x.Item2)).Distinct()));
        });

        p.Versuch("Schon geschafft", () =>
        {
            foreach (var b in g.Berge)
            {
                var id = g.Id(b); object amb; try { amb = Pr.M(ruhm, "AmBerg", id)!; } catch { continue; } int echt = (int)Pr.E(amb, "Begangen")!;
                p.P("RuhmChronik 121 geschafft ab einer Begehung", $"{id} {echt}", echt > 0, k.Ruhm.SchonGeschafft(id));
                foreach (int n in new[] { 0, 1 }) { Pr.S(amb, "Begangen", n); bool ist = k.Ruhm.SchonGeschafft(id); if (ist != n > 0) p.P("RuhmChronik 121 null und eins", $"{id} {n}", n > 0, ist); else p.Ok++; Z($"121 {n}"); }
                Pr.S(amb, "Begangen", echt);
            }
        });

        p.Versuch("Kinderregie und Wand", () =>
        {
            var reg = Uni("Kinderregie"); var f = reg.GetType().GetField("OhneFortschritt", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance)!; int grenze = Convert.ToInt32(f.GetValue(reg));
            if (!f.IsLiteral && grenze == 0) { f.SetValue(reg, 5); grenze = 5; }
            var gt = reg.GetType().GetMethod("HilftHinueber")!.GetParameters()[0].ParameterType; var gr = RuntimeHelpers.GetUninitializedObject(gt);
            foreach (int n in new[] { 0, grenze - 1, grenze, grenze + 1 }) { Pr.S(gr, "OhneFortschritt", n); p.P("Kinderregie 33 erst über der Grenze wird geholfen", $"{n} gegen {grenze}", n > grenze, (bool)reg.GetType().GetMethod("HilftHinueber")!.Invoke(reg, new[] { gr })!); }
            var bl = Uni("Etappenblatt"); var wf = bl.GetType().GetField("WandEnden", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
            var werte = new[] { 3, 10, 11, 500 }; if (wf is not null) wf.SetValue(bl, werte); else Pr.S(bl, "WandEnden", werte);
            foreach (int feld in new[] { 0, 2, 3, 4, 9, 10, 11, 12, 499, 500, 501 }) p.P("Etappenblatt 75 genau die Felder der Liste", $"{feld}", werte.Contains(feld), (bool)bl.GetType().GetMethod("EndetInDerWand")!.Invoke(bl, new object[] { feld })!);
        });

        p.Versuch("Denkstand laden", () =>
        {
            var lies = Typ("Denkstand").GetMethod("Lies")!; var namen = new List<string> { "", "A", "B" };
            foreach (int? st in new int?[] { null, -1, 0, 1, 7, 98, 99, 100, 105 })
            {
                var plan = new JsonArray(1L, 0, 1, 2, 10, 20, 0, 0, 100, 0L); if (st is { } v) plan.Add(v);
                var a = new JsonArray(0, 0, 0, null, new JsonArray(), new JsonArray(plan), new JsonArray(), new JsonArray(), 0, 5L, 0, 0, 0, 0, 0, 0);
                var d = lies.Invoke(null, new object[] { a, namen })!; var x = ((IList)Pr.E(d, "Plaene")!)[0]!;
                p.P("Denkstand 61 Stil und heimlich aus einer Zahl", $"gespeichert {st}", st is null ? "-1 False" : st >= 99 ? $"{st - 100} True" : $"{st} False", $"{Pr.E(x, "Stil")} {Pr.E(x, "Heimlich")}");
            }
        });

        p.Versuch("Angaben laden", () =>
        {
            var lies = Typ("Person").GetMethods().FirstOrDefault(m => m.Name == "Lies" && m.GetParameters().Length == 1) ?? asm.GetTypes().Where(t => t.Name == "Person" && t.Namespace!.EndsWith("Karriere")).Select(t => t.GetMethod("Lies")).First()!;
            var voll = new object[] { 11, 12, 13, 1, "staat", "Koch", 1, 14, 15, 16, 17, 1.5, 2.5 };
            foreach (int n in new[] { 3, 4, 10, 11, 12, 13 })
            {
                var a = new JsonArray(voll.Take(n).Select(v => v switch { int i => (JsonNode)JsonValue.Create(i), string s => JsonValue.Create(s), double x => JsonValue.Create(x), _ => null! }).ToArray());
                string soll, ist; object? o = null; string err = ""; try { o = lies.Invoke(null, new object[] { a }); } catch (TargetInvocationException ex) { err = ex.InnerException!.GetType().Name; }
                if (n == 4) { p.Info($"36 mit vier Werten: {(err.Length > 0 ? err : "geht")}"); continue; }
                soll = n <= 3 ? "11 0 0 0 0" : $"11 15 {(n > 10 ? 17 : 0)} {(n > 12 ? 1.5 : 0)} {(n > 12 ? 2.5 : 0)}";
                ist = o is null ? err : $"{Pr.E(o, "Gerechnet")} {Pr.E(o, "WohntSeit")} {Pr.E(o, "Eltern2")} {Pr.E(o, "Geschrieben")} {Pr.E(o, "Abgezogen")}";
                p.P("Angaben 36 was nach Länge gelesen wird", $"{n} Werte", soll, ist);
            }
        });

        p.Versuch("Krankheit übernehmen", () =>
        {
            var heil = g.leu.GetType().GetMethod("AlsLeiden", BindingFlags.NonPublic | BindingFlags.Instance)!; var ht = heil.GetParameters()[0].ParameterType;
            foreach (double rest in new[] { -1.0, 0, 1e-9, .5, 1 })
            {
                var h = RuntimeHelpers.GetUninitializedObject(ht); Pr.S(h, "Tage", Convert.ChangeType(40, ht.GetProperty("Tage")?.PropertyType ?? ht.GetField("Tage")!.FieldType)); Pr.S(h, "Rest", rest); Pr.S(h, "Ab", k.Heute.DayNumber - 5);
                var l = heil.Invoke(g.leu, new[] { h })!; double got = Convert.ToDouble(Pr.E(l, "Heiltage")); double soll = rest > 0 ? 40 / rest : 40;
                p.P("LeuteGesundheit 97 Heiltage ohne Teilen durch null", $"Rest {rest}", soll.ToString("0.###"), got.ToString("0.###"));
            }
        });

        p.Versuch("Zuerst wer schuldet", () =>
        {
            int nz = 0, minus = 0, plus = 0;
            foreach (var w in leute)
            {
                var st = StandVon(k, w); if (st is null) continue; var uk = Pr.E(st, "UnterhaltKinder")!;
                foreach (int kinder in new[] { 0, 1, 3, 30 })
                {
                    Pr.S(st, "UnterhaltKinder", Convert.ChangeType(kinder, uk.GetType()));
                    foreach (int konto in new[] { -1, 0, 1000 })
                    {
                        g.Konto(w, konto); bool schulden = k.Geld.Haushalt(w).Schulden; int ue = k.Geld.Ueberschuss(w); bool soll = schulden || ue < 0; bool ist = (bool)Pr.M(ruhm, "BrauchtGeld", w)!;
                        if (soll != ist) p.P("RuhmVermarktung 100 braucht Geld bei Schulden oder Minus", $"{w} {schulden} {ue}", soll, ist); else p.Ok++; if (ue == 0) nz++; else if (ue < 0) minus++; else plus++; Z($"100 Schulden {schulden}");
                    }
                }
                Pr.S(st, "UnterhaltKinder", uk);
            }
            p.Info($"100 Überschuss null {nz}, minus {minus}, plus {plus}");
        });

        p.Versuch("Frauen", () =>
        {
            var kl = leute.Where(w => k.Bestand[w].Art == Personenart.Kletterer).ToList();
            var maenner = kl.Where(w => !k.Bestand[w].Kletterer.Frau).ToList(); var fr = kl.First(w => k.Bestand[w].Kletterer.Frau); var R = Pr.E(g.leu, "R")!; double eng = Convert.ToDouble(Pr.E(R, "EngAb"));
            var latteM = g.leu.GetType().GetMethod("Latte", BindingFlags.NonPublic | BindingFlags.Instance)!;
            foreach (var m in maenner)
            {
                var c = k.Bestand[m].Kletterer; int fp = (int)Pr.M(g.leu, "Frauenpunkte", c)!;
                foreach (double sym in new[] { eng - 1, eng, eng + 1 })
                    foreach (bool gross in new[] { false, true }) foreach (bool fem in new[] { false, true })
                    {
                        Pr.M(bez, "Setze", m, fr, 50.0, sym); var latte = (int?)latteM.Invoke(g.leu, new object[] { k.Heute.Year, gross }); bool staat = Startregeln.Staatskader(c.Land, k.Heute.Year);
                        int pkt = fp + (k.Beziehungen.Sympathie(m, fr) >= eng ? 1 : 0) + (fem ? 1 : 0); string soll = staat || latte is null || pkt >= latte ? "Ja" : pkt == latte - 1 && gross ? "NurBasislager" : "Nein";
                        string ist = k.Leute.NimmtFrauMit(m, fr, gross, fem).ToString(); if (soll != ist) p.P("LeuteFrauen 24 Punkte gegen die Latte", $"{m} Punkte {pkt} Latte {latte} groß {gross}", soll, ist); else p.Ok++; if (latte is { } l && !staat) Z($"24 Frauen {Math.Clamp(pkt - l, -2, 2)} {ist}");
                    }
            }
            int ab = ((JsonElement)Pr.E(g.leu, "Frauenregel")!).GetProperty("frauenexpedition").GetProperty("leiterin_fuehrung_ab").GetInt32(); var person = Pr.E(g.leu, "_person")!; int tagL = (int)Pr.E(g.leu, "Tag")!;
            foreach (var w in kl.Where(w => k.Bestand[w].Kletterer.Frau))
            {
                var c = k.Bestand[w].Kletterer; var ps = Pr.M(person, "Finde", w); if (ps is null) continue; var echt = Pr.E(ps, "Abgelehnt")!; var fe = c[Faehigkeit.Fuehrung];
                bool traits = new[] { "FEMINIST", "AMBITIOUS", "DECISIVE", "NATURAL_LEADER" }.Any(n => (bool)Pr.M(g.leu, "Hat", c, n)!); bool klettert = (bool)Pr.M(g.leu, "Klettert", w)!;
                foreach (int vor in new[] { -1, 0, 1, 1094, 1095, 1096, 1097 })
                {
                    Pr.S(ps, "Abgelehnt", vor < 0 ? 0 : tagL - vor); bool soll = klettert && fe >= ab && vor >= 0 && vor <= 3 * 365.25 && traits; bool ist = k.Leute.WillFrauenexpedition(w);
                    if (soll != ist) p.P("LeuteFrauen 44 drei Jahre nach einem Nein", $"{w} Führung {fe} gegen {ab}, vor {vor}, Wesen {traits}", soll, ist); else p.Ok++; if (klettert && traits) Z($"44F {soll} F{Math.Sign(fe - ab)}");
                }
                Pr.S(ps, "Abgelehnt", echt);
            }
        });
        foreach (var e in antw.OrderBy(e => e.Key)) p.Info($"{e.Key}: {e.Value}");
        p.Ende();
    }
}
