using System.Collections;
using System.Reflection;
using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Expeditionen;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: die übrigen Geldstellen
    public static void Grenze35(int saat)
    {
        FragtSeiten.Fragt = false; var p = new Pr(saat, int.Parse(Environment.GetEnvironmentVariable("WOCHEN") ?? "2400"), 700); var g = new G(p); var k = g.k; var th = g.th; var R = g.R; int ich = k.Spieler;
        var geld = g.geld; var GR = Pr.E(geld, "R")!; var antw = new Dictionary<string, int>(); void Z(string s) => antw[s] = antw.GetValueOrDefault(s) + 1;
        var asm = geld.GetType().Assembly; Type Typ(string n) => asm.GetTypes().First(t => t.Name == n);
        Type berufe = asm.GetTypes().First(t => t.Name == "Berufe" && t.Namespace!.EndsWith("Geld"));
        string B(string n) => (string)berufe.GetField(n, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!;
        object Sm(Type t, string n, params object?[] a) => t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static).First(m => m.Name == n && m.GetParameters().Length == a.Length).Invoke(null, a)!;
        object Stand(int w) => StandVon(k, w);
        object? GM(string n, params object?[] a) => Pr.M(geld, n, a);
        object Neu(string typ) => Activator.CreateInstance(Typ(typ), true)!;
        var ziele = g.Berge.Where(b => g.Ex(b) && !g.Abt(b) && k.Fern.HatBlatt(g.Id(b))).Select(g.Id).ToList();
        var leute = p.Alle.Where(w => { try { return k.Bestand.Lebt(w) && Stand(w) is not null; } catch { return false; } }).ToList();
        var ab = new DateOnly(k.Heute.Year + 1, 4, 10);
        var lt = Typ("Lebensart"); object Spar = Enum.Parse(lt, "Sparsam");
        var D = (JsonElement)Pr.E(GR, "D")!;
        var kassen = (IDictionary)Pr.E(geld, "_kassen")!;
        string[] orte = ((IDictionary)Pr.E(GR, "_ortLage")!).Keys.Cast<string>().ToArray();

        p.Versuch("Länder, Orte, Märkte", () =>
        {
            foreach (var o in orte.Append("Nirgendwo").Append(""))
            {
                var lage = k.Geld.GetType().GetMethod("Lage") is null ? null : GM("Lage", o); var l = (ValueTuple<double, double>?)Pr.M(GR, "Lage", o);
                p.P("Geldregeln 127 im Süden nur mit Breite unter null", o, l is { } v && v.Item1 < 0, (bool)Pr.M(GR, "ImSueden", o)!); Z("127 " + (l is { } y && y.Item1 < 0));
            }
            var laender = ((IDictionary)Pr.E(GR, "_stufen")!).Keys.Cast<string>().Append("Nirgendwo").ToList();
            foreach (var land in laender)
                for (int j = 1955; j <= 2035; j++)
                {
                    var stufe = Pr.M(GR, "Stufe", land, j)!; int fest = (int)stufe.GetType().GetField("Item3")!.GetValue(stufe)!;
                    p.P("Geldregeln 144 Staatsland nur mit festem Gehalt", $"{land} {j}, fest {fest}", fest > 0, (bool)Pr.M(GR, "Staatsland", land, j)!); Z("144 " + (fest > 0));
                    bool kader = D.GetProperty("geber").EnumerateArray().Any(x => x.GetProperty("art").GetString() == "staat" && (x.GetProperty("bis").ValueKind == JsonValueKind.Null || j <= x.GetProperty("bis").GetInt32()) && x.GetProperty("laender").EnumerateArray().Any(q => q.GetString() == land));
                    p.P("GeldregelnHaushalt 139 Staatskader nur bis zum letzten Jahr", $"{land} {j}", kader, (bool)Pr.M(GR, "Kader", land, j)!); Z("139 " + kader);
                    // Angebote
                    var st = Pr.M(GR, "Markt", land, j)!.ToString()!; var ang = ((IEnumerable)Pr.M(GR, "Angebote", land, j)!).Cast<object>().ToList(); int neuJahr = st == "ZehnJahreAlt" ? Math.Max(Startregeln.ErstesJahr, j - 10) : j;
                    var teile = ((IEnumerable)Pr.E(Pr.E(GR, "Ausruestung")!, "Teile")!).Cast<object>().ToList();
                    var stufeNr = (int)Convert.ChangeType(Pr.M(GR, "Markt", land, j)!, typeof(int)); int abNr = (int)Convert.ChangeType(Enum.Parse(Typ("Marktstufe"), "ZehnJahreAlt"), typeof(int));
                    int sollNeu = stufeNr < abNr ? 0 : teile.Sum(t => ((IEnumerable)Pr.E(t, "Modelle")!).Cast<object>().Count(m => (bool)Pr.M(m, "GibtEs", neuJahr)!));
                    p.P("GeldregelnAusruestung 50 Neues nur auf Märkten ab der Stufe zehn Jahre alt", $"{land} {j}, Markt {st}", sollNeu, ang.Count(a => !(bool)Pr.E(a, "Gebraucht")!)); Z("50 " + st);
                }
            var jobs = new[] { B("Ski"), B("Wald"), B("Bau"), B("Fabrik") }; var saisonOrt = (IDictionary)Pr.E(GR, "_saisonOrt")!; var km = GR.GetType().GetMethod("Km")!;
            foreach (var o in orte.Append("Nirgendwo"))
                foreach (var job in jobs)
                    foreach (int j in new[] { 1960, 1965, 1970, 1975, 1980, 1990, 2000, 2020 }.Concat(saisonOrt.Values.Cast<object>().Select(x => (int?)x.GetType().GetField("Item1")!.GetValue(x) ?? 0).Distinct().Where(x => x is > 1900 and < 2100).SelectMany(x => new[] { x - 1, x, x + 1 })).Distinct())
                    {
                        bool soll; var lo = (ValueTuple<double, double>?)Pr.M(GR, "Lage", o);
                        if (job != B("Ski") && job != B("Wald")) soll = true;
                        else
                        {
                            var reg = saisonOrt.Contains(o) ? new List<string> { o } : lo is { } h ? saisonOrt.Keys.Cast<string>().Where(x => (ValueTuple<double, double>?)Pr.M(GR, "Lage", x) is { } d && (double)km.Invoke(null, new object[] { h, d })! <= 60).ToList() : new();
                            soll = reg.Any(r => { var v = saisonOrt[r]!; int? ski = (int?)v.GetType().GetField("Item1")!.GetValue(v); bool wald = (bool)v.GetType().GetField("Item2")!.GetValue(v)!; return job == B("Wald") ? wald : ski <= j; });
                        }
                        p.P("Geldregeln 222 Ski und Waldarbeit nur in der Nähe und ab dem Jahr", $"{o} {job} {j}", soll, (bool)Pr.M(GR, "GibtArbeit", o, job, j)!); Z($"222 {job} {soll}");
                    }
            var nein = Typ("Stiftungsnein");
            foreach (var n in Enum.GetValues(nein))
                foreach (int betrag in new[] { -1, 0, 1, 500 })
                {
                    var s = new StiftungEntschieden(1, "stiftung_x", betrag, (Stiftungsnein)n!);
                    var texte = Typ("Geldtexte"); var ist = (TextRef)texte.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static).First(m => m.Name == "Von" && m.GetParameters().Length == 2 && m.GetParameters()[0].ParameterType == typeof(StiftungEntschieden)).Invoke(null, new object[] { s, "Name" })!; string soll = n.ToString() != "Keins" ? ((TextRef)texte.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static).First(m => m.Name == "Von" && m.GetParameters().Length == 1 && m.GetParameters()[0].ParameterType == nein).Invoke(null, new[] { n })!).Schluessel : "stiftung_" + (betrag > 0 ? "ja" : "zuwenig");
                    p.P("Geldtexte 56 ja nur mit Betrag, sonst zu wenig oder der Grund", $"{n} {betrag}", true, n.ToString() != "Keins" ? ist.Schluessel == soll : ist.Schluessel.EndsWith(betrag > 0 ? "ja" : "zuwenig", StringComparison.Ordinal)); Z("56 " + (n.ToString() == "Keins" ? "Betrag " + (betrag > 0) : "Grund"));
                }
        });

        p.Versuch("Veröffentlichen", () =>
        {
            var t = ((JsonElement)Pr.E(GR, "Er")!).GetProperty("trickst"); var zug = (IDictionary)Pr.E(GR, "_zug")!; var v = t.GetProperty("versuchung");
            foreach (var w in leute.Where((w, i) => i % 9 == 0))
            {
                var kl = (Kletterer)GM("Wer", w)!; bool Hat(string z) => (bool)Pr.M(GR, "Hat", kl, z)!;
                double a0 = t.GetProperty("anstand").GetProperty("immer").GetDouble(); foreach (var q in t.GetProperty("anstand").EnumerateObject()) if (zug.Contains(q.Name) && Hat(q.Name)) a0 += q.Value.GetDouble();
                double schwere = t.GetProperty("schwere").GetProperty("trotzdem veröffentlichen").GetDouble();
                for (int bits = 0; bits < 16; bits++)
                {
                    bool traum = (bits & 1) != 0, gross = (bits & 2) != 0, drama = (bits & 4) != 0, lebt = (bits & 8) != 0;
                    double vs = traum ? v.GetProperty("traum").GetDouble() : gross ? v.GetProperty("gross").GetDouble() : 0; if (drama) vs += 10; if (lebt) vs += 10;
                    foreach (var z in new[] { "wetteifernd", "ehrgeizig", "stolz" }) if (Hat(z)) vs += v.GetProperty(z).GetDouble();
                    foreach (var q in t.GetProperty("versuchung_nur_veroeffentlichen").EnumerateObject()) if (zug.Contains(q.Name) && Hat(q.Name)) vs += q.Value.GetDouble();
                    double gleich = 50 + 5 * (vs - schwere - a0);
                    foreach (double d in new[] { -.01, 0, .01 }) { double sym = gleich + d; bool soll = vs > a0 + (sym - 50) / 5 + schwere; p.P("GeldregelnGeber 108 veröffentlicht nur, wenn die Versuchung größer ist", $"{w}, Sympathie {sym:0.##}, Versuchung {vs}, Anstand {a0}", soll, (bool)Pr.M(GR, "Veroeffentlicht", kl, sym, traum, gross, drama, lebt)!); Z("108 " + soll); }
                }
            }
        });

        p.Versuch("Raten, Zahlen, Medien, Beruf", () =>
        {
            var st = Stand(ich); var kred = (IList)Pr.E(st, "Kredite")!; var krv = kred.Cast<object>().ToList(); kred.Clear(); var rs = Pr.E(st, "RatenSeit"); int ro = (int)Pr.E(st, "RatenOffen")!;
            foreach (int stand in new[] { -10, -1, 0, 1, 99, 100, 101, 5000 })
                foreach (int offen in new[] { 0, 1, 100 })
                {
                    g.Konto(ich, stand); Pr.S(st, "RatenOffen", offen); Pr.S(st, "RatenSeit", offen > 0 ? (DateOnly?)k.Heute : null); int vor = k.Geld.Konto(ich);
                    p.Schritt(() => GM("ZahleRaten", ich, st)); int n = vor > 0 && offen > 0 ? Math.Min(offen, vor) : 0;
                    p.P("GeldKredit 83 offene Raten nur aus vorhandenem Geld", $"Konto {stand}, offen {offen}", $"{vor - n} {offen - n} {offen - n > 0}", $"{k.Geld.Konto(ich)} {Pr.E(st, "RatenOffen")} {Pr.E(st, "RatenSeit") is not null}"); Z("83 " + (n > 0));
                }
            Pr.S(st, "RatenOffen", ro); Pr.S(st, "RatenSeit", rs); foreach (var x in krv) kred.Add(x);
            // Medien zurück
            var medien = (IDictionary)Pr.E(geld, "_medien")!; var art = Typ("Medienvertragsart");
            foreach (var a in Enum.GetValues(art))
                foreach (bool geplatzt in new[] { false, true })
                    foreach (int rest in new[] { -1, 0, 1, 300 })
                        foreach (bool da in new[] { false, true })
                        {
                            var m = Neu("Medienvertrag"); Pr.S(m, "Nr", 9999); Pr.S(m, "Wer", ich); Pr.S(m, "Art", a); if (da) medien[9999] = m; else medien.Remove(9999);
                            var z = Neu("Zuschuss"); Pr.S(z, "Rest", rest); g.Konto(ich, 1000); p.Schritt(() => GM("MedienZurueck", 9999, z, geplatzt));
                            bool soll = !geplatzt && da && a!.ToString() != "NurFuerDieTour" && rest > 0;
                            p.P("GeldMedien 123 der Rest geht nur bei laufendem Vertrag an ihn", $"{a}, geplatzt {geplatzt}, Rest {rest}, Vertrag {da}", $"{1000 + (soll ? rest : 0)} {(soll ? rest : 0)}", $"{k.Geld.Konto(ich)} {Pr.E(m, "Privat")}"); Z("123 " + soll); medien.Remove(9999);
                        }
            // Wechsel des Berufs
            var namen = berufe.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static).Where(f => f.FieldType == typeof(string)).Select(f => (string)f.GetValue(null)!).ToList();
            foreach (var w in leute.Where((w, i) => i % 40 == 0).Take(20))
            {
                var s2 = Stand(w); var alt = (string)Pr.E(s2, "Beruf")!;
                foreach (var ziel in namen)
                {
                    Pr.S(s2, "Beruf", B("Fabrik")); Pr.S(s2, "Lernt", ""); if (GM("DarfBeruf", w, ziel)!.ToString() != "Keins" || ziel == B("Fabrik")) continue;
                    var gel = ((IEnumerable<string>)Pr.E(s2, "Gelernt")!).Contains(ziel); bool lehre = (bool)Sm(Typ("Geldregeln"), "BrauchtLehre", ziel); int j = (int)Pr.M(GR, "Studienjahre", ziel)!;
                    string soll = gel ? ziel : lehre ? B("Lehre") : j > 0 ? B("Student") : ziel;
                    p.Schritt(() => k.Geld.WechsleBeruf(w, ziel));
                    p.P("GeldBeruf 188 was ein Studium braucht, beginnt als Student", $"Person {w}, Ziel {ziel}, gelernt {gel}, Lehre {lehre}, Jahre {j}", soll, (string)Pr.E(s2, "Beruf")!); Z("188 " + (gel ? "gelernt" : lehre ? "Lehre" : j > 0 ? "Studium" : "gleich"));
                }
                // Familie lebt vom Klettern
                var uk = Pr.E(s2, "UnterhaltKinder")!;
                foreach (var beruf in new[] { B("Profi"), B("Fabrik") })
                {
                    Pr.S(s2, "Beruf", beruf);
                    foreach (int u in new[] { 0, 2, 20, 500 })
                    {
                        Pr.S(s2, "UnterhaltKinder", Convert.ChangeType(u, uk.GetType()));
                        bool soll = k.Geld.Beruf(w) == B("Profi") && (bool)GM("HatFamilie", w)! && (double)GM("Partnerlohn", w)! < (double)GM("Kosten", w, s2, Spar)!;
                        p.P("GeldBeruf 234 vom Klettern leben Profis mit Familie, wenn der Partner nicht reicht", $"Person {w} {beruf} Unterhalt {u}", soll, k.Geld.FamilieLebtVomKlettern(w)); Z("234 " + soll);
                    }
                }
                Pr.S(s2, "UnterhaltKinder", uk); Pr.S(s2, "Beruf", alt);
            }
        });

        p.Versuch("Zahlen aus dem Topf", () =>
        {
            var topfArt = Typ("Zahlgrund"); int i = 0;
            foreach (var grund in Enum.GetValues(topfArt))
            {
                bool erlaubt = (bool)(geld.GetType().GetMethod("AusTopfErlaubt", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public)!.Invoke(geld, new[] { grund }))!;
                foreach (int topfgeld in new[] { 0, 99, 100, 101 })
                    foreach (int konto in new[] { -1, 0, 1, 100 })
                    {
                        var w = g.frei[i % 300]; i++; var (f, x) = g.Fahrt(ziele[i % ziele.Count], ab.AddDays(i % 200), w, w); if (f is null) continue;
                        var kas = GM("Kasse", f.Nr)!; var topf = (IList)Pr.E(kas, "Topf")!; topf.Clear(); var z = Neu("Zuschuss"); Pr.S(z, "Geber", "x"); Pr.S(z, "Betrag", topfgeld); Pr.S(z, "Rest", topfgeld); topf.Add(z);
                        Pr.S(f, "Stand", Fahrtstand.AmBerg); bool laeuft = k.Fahrten.Laufende(w) is { } fl && fl.Nr == f.Nr;
                        g.Konto(w, konto); int vor = k.Geld.Konto(w); int davon = erlaubt && laeuft ? Math.Min(100, topfgeld) : 0; bool soll = !(vor < 100 - davon && 100 > davon);
                        bool ist = k.Geld.Zahle(w, 100, (dynamic)grund);
                        p.P("GeldKonto 95 zuerst der Topf, sonst bleibt alles wie es war", $"{grund}, Topf {topfgeld}, Konto {konto}, unterwegs {laeuft}", $"{soll} {(soll ? topfgeld - davon : topfgeld)} {(soll ? vor + davon - 100 : vor)}", $"{ist} {Pr.E(z, "Rest")} {k.Geld.Konto(w)}"); Z($"95 Topf {davon > 0} {soll}");
                        Pr.S(f, "Stand", Fahrtstand.Geplant); g.Weg(f);
                    }
            }
        });

        p.Versuch("Monat des Spielers", () =>
        {
            FragtSeiten.Fragt = true; var buch = (IList)Pr.E(geld, "_buchungen")!; var bt = buch.GetType().GetGenericArguments()[0]; var alt = buch.Cast<object>().ToList();
            var rb = Pr.E(k, "Rueckblick")!; var zeilen = (IList)Pr.E(rb, "_zeilen")!;
            foreach (int tage in new[] { -2, -1, 0, 1, 2 })
                foreach (int betrag in new[] { -777, 777, 0 })
                {
                    buch.Clear(); var seit = k.Heute.AddMonths(-1); var ctor = bt.GetConstructors().OrderByDescending(c => c.GetParameters().Length).First();
                    var args = ctor.GetParameters().Select(q => q.ParameterType == typeof(DateOnly) ? (object)seit.AddDays(tage) : q.ParameterType == typeof(int) ? betrag : q.ParameterType == typeof(string) ? "Lohn" : Activator.CreateInstance(q.ParameterType)!).ToArray(); buch.Add(ctor.Invoke(args));
                    zeilen.Clear(); g.Konto(ich, 100000); p.Schritt(() => GM("SpielerMonat", k.Heute.Year, k.Heute.Month));
                    int ein = 0, aus = 0; foreach (var b in buch.Cast<object>()) { var tag = (DateOnly)Pr.E(b, "Tag")!; int bt2 = (int)Pr.E(b, "Betrag")!; if (tag > seit) { if (bt2 > 0) ein += bt2; else aus -= bt2; } }
                    string ist = "kein Eintrag"; foreach (var z in zeilen) { var tr = (TextRef)z!.GetType().GetField("Item3")!.GetValue(z)!; if (tr.Schluessel.StartsWith("karriere_rueckblick.geld", StringComparison.Ordinal) || tr.Schluessel.StartsWith("karriere_rueckblick.schulden", StringComparison.Ordinal)) ist = string.Join(' ', ((IEnumerable)Pr.E(tr, "Werte")!).Cast<object>().Take(2).Select(q => q.ToString())); }
                    p.P("GeldKonto 126 der Monat zählt nur, was seit dem letzten Monatsanfang gebucht ist", $"Buchung {tage} Tage um die Grenze, {betrag}", true, ist.Contains(ein.ToString()) && ist.Contains(aus.ToString())); if (tage == 0 && betrag == 777) p.Info($"126 Beispiel: erwartet ein {ein} aus {aus}, Eintrag {ist}"); Z("126 " + tage);
                }
            buch.Clear(); foreach (var x in alt) buch.Add(x); FragtSeiten.Fragt = false;
        });

        p.Versuch("Wohnen", () =>
        {
            var wohnung = Typ("Wohnung"); int n = 0;
            foreach (var w in leute.Where(w => k.Bestand.Alter(w) >= 18 && k.Beziehungen.HatPartner(w) && (int)Pr.E(Stand(w), "Eigen")! == 0).Take(60).Concat(leute.Where(w => k.Bestand.Alter(w) >= 18 && !k.Beziehungen.HatPartner(w) && (int)Pr.E(Stand(w), "Eigen")! == 0).Take(15)))
            {
                var s2 = Stand(w); var ss = Pr.E(s2, "SchuldenSeit");
                foreach (bool schulden in new[] { false, true })
                {
                    Pr.S(s2, "Eigen", 0); var mind = Pr.M(GR, "Mindestens", k.Beziehungen.Kinder(w))!; var klein = Enum.Parse(wohnung, "Klein"); Pr.S(s2, "Wohnung", ((IComparable)mind).CompareTo(klein) > 0 ? mind : klein); g.Konto(w, 2_000_000); Pr.S(s2, "SchuldenSeit", schulden ? (DateOnly?)k.Heute : null);
                    var kann = GM("KannKaufen", w); bool soll = k.Beziehungen.HatPartner(w) && !schulden && k.Planung.Bedeutung(w) != Bedeutung.Lebensinhalt && (double)GM("Fest", "haeuslich", w, default(DateOnly))! < .65 && kann is not null;
                    p.Schritt(() => GM("JahresfrageHaushalt", w, s2));
                    p.P("GeldHaushalt 359 kaufen nur Paare ohne Schulden, denen Klettern nicht alles ist", $"Person {w}, Paar {k.Beziehungen.HatPartner(w)}, Schulden {schulden}, {k.Planung.Bedeutung(w)}", soll, (int)Pr.E(s2, "Eigen")! > 0); Z($"359 {soll}");
                    if ((int)Pr.E(s2, "Eigen")! > 0) { p.Schritt(() => GM("VerkaufeEigenes", w, s2)); Pr.S(s2, "Eigen", 0); ((IList)Pr.E(s2, "Kredite")!).Clear(); }
                }
                Pr.S(s2, "SchuldenSeit", ss);
                // Wohnwunsch
                var kred = (IList)Pr.E(s2, "Kredite")!; var zuege = (IReadOnlyCollection<string>)((IEnumerable)Pr.E(GM("Wer", w)!, "Eigenschaften")!).Cast<object>().Select(e => e.ToString()!).ToHashSet();
                foreach (double sym in new[] { 0, 79.99, 80, 80.01, 100 })
                {
                    double land = (double)Pr.M(GR, "Lebenskosten", GM("Land", w), k.Heute.Year)!, lohn = ((double)GM("Grundlohn", w, s2)! + (double)GM("Partnerlohn", w)!) / land; var a = GM("WieErLebt", w, s2)!; int eigen = (int)Pr.E(s2, "Eigen")!;
                    var punkte = Pr.M(GR, "Wohnpunkte", zuege, sym >= 80, eigen > 0); var rate = kred.Cast<object>().Where(q => (bool)Pr.E(q, "Wohnung")!).Sum(q => (int)Pr.E(q, "Rate")!) / land;
                    var anteil = Pr.M(GR, "IstAnteil", lohn, Pr.E(s2, "Wohnung"), a, Pr.M(GR, "LebtLieber", zuege), k.Beziehungen.Kinder(w), Convert.ToDouble(Pr.M(GR, "FahrzeugImMonat", Pr.E(s2, "Fahrzeug"))) / land, eigen > 0, rate, 0.0);
                    int soll = (int)Pr.M(GR, "FehlendeStufen", punkte, anteil, Pr.E(s2, "Wohnung"), a)!;
                    p.P("GeldHaushalt 318 fehlende Stufen, enge Paare ab Sympathie 80", $"Person {w}, Sympathie {sym}", soll, (int)GM("FehltAmLeben", w, zuege, sym)!); Z("318 " + (sym >= 80));
                }
            }
        });
        foreach (var e in antw.OrderBy(e => e.Key)) p.Info($"{e.Key}: {e.Value}");
        p.Ende();
    }
}
