using System.Collections;
using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Expeditionen;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: übrige Stellen bei den Expeditionen
    public static void Grenze33(int saat)
    {
        FragtSeiten.Fragt = false; var p = new Pr(saat, int.Parse(Environment.GetEnvironmentVariable("WOCHEN") ?? "2400"), 700); var g = new G(p); var k = g.k; var th = g.th; var R = g.R; int ich = k.Spieler;
        var antw = new Dictionary<string, int>(); void Z(string s) => antw[s] = antw.GetValueOrDefault(s) + 1;
        int Zur(int w) => k.Planung.Zurueckgelegt(w);
        var ziele = g.Berge.Where(b => g.Ex(b) && !g.Abt(b) && k.Fern.HatBlatt(g.Id(b))).Select(g.Id).ToList();
        var ab = new DateOnly(k.Heute.Year + 1, 4, 10);
        var kasse = (IDictionary<string, int>)Pr.E(g.geld, "_geberkasse")!;
        void Leer() { foreach (var q in k.Fragen.Offen.Where(q => q.Art.StartsWith("expeditionen/")).ToList()) k.Fragen.NimmZurueck(q.Nr); }

        var ert = th.GetType().Assembly.GetTypes().First(t => t.Name == "Expeditionsregeln"); object ER(string n, params object[] a) => ert.GetMethod(n, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(null, a)!;

        p.Versuch("Art wählen und wie er geht", () =>
        {
            FragtSeiten.Fragt = true; var kleiner = ((IEnumerable)th.GetType().GetField("Kleiner", BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!).Cast<Expeditionsart>().ToArray(); int jahre = Convert.ToInt32(Pr.E(R, "LagernJahre"));
            var hoch = g.Berge.Where(b => g.Ex(b) && !g.Abt(b) && k.Fern.HatBlatt(g.Id(b))).OrderBy(b => Math.Abs(g.Hoch(b) - 8000)).Take(12).Select(g.Id);
            int n = 0;
            foreach (var ziel in hoch.Concat(ziele.Where((z, i) => i % 7 == 0).Take(20)))
            {
                var team = g.Team(1); var (f, x) = g.Fahrt(ziel, ab.AddDays(n++), ich, ich); if (f is null) continue; int tage = f.BergBis.DayNumber - f.BergAb.DayNumber + 1;
                var l = kleiner.Select(a => (Aufstellung?)g.M("Stelle", a, ich, ziel, f.Abreise, 0)).Where(q => q is not null && (q.Art != Expeditionsart.Belagerung || k.Regeln.Berge[ziel].Hoehe >= 8000)).Select(q => q!).ToArray();
                int Kopf(Aufstellung q) => (int)Math.Ceiling(k.Geld.Kosten(ich, ziel, f.Art, q.Kletterer, f.Abreise, tage, q).Summe / (double)q.Kletterer);
                var marken = l.SelectMany(q => new[] { Kopf(q) - 1, Kopf(q), Kopf(q) + 1 }).Append(0).Distinct().ToList();
                foreach (int m in marken)
                {
                    g.Konto(ich, Zur(ich) + m); double da = Math.Max(0, k.Geld.Konto(ich) - Zur(ich)) + Math.Max(0, k.Geld.Ueberschuss(ich)) * 12.0 * jahre;
                    // 55 wie er geht
                    var arten = ((IEnumerable<Expeditionsart>)g.M("Arten", ich, ziel)!).ToList(); Aufstellung? sw = null;
                    foreach (var a in arten) { var q = (Aufstellung?)g.M("Stelle", a, ich, ziel, f.Abreise, 0); if (q is not null && k.Geld.Kosten(ich, ziel, Fahrtart.Expedition, q.Kletterer, f.Abreise, tage, q).Summe / (double)q.Kletterer <= m) { sw = q; break; } }
                    var iw = k.Expeditionen.WieGehtEr(ich, ziel, f.Abreise, tage, m);
                    p.P("Aufstellung 55 die erste Art, die er sich je Kopf leisten kann", $"{ziel}, je Kopf {m}", sw is null ? "keine" : $"{sw.Art} {sw.Kletterer}", iw is null ? "keine" : $"{iw.Art} {iw.Kletterer}"); Z("55 " + (sw is null ? "keine" : "eine"));
                    // 121 Frage nach der Art
                    Leer(); p.Schritt(() => g.M("FrageArt", f)); var fr = k.Fragen.Offen.LastOrDefault(q => q.Art == "expeditionen/art" && q.Zahl == f.Nr);
                    if (l.Length < 2) { p.P("Einladen 121 bei nur einer Art wird nicht gefragt", $"{ziel}", false, fr is not null); Z("121 nur eine"); continue; }
                    var rat = k.Expeditionen.WieGehtEr(ich, ziel, f.Abreise, tage, da); int vor = rat is null ? l.Length - 1 : Math.Max(0, Array.FindIndex(l, q => q.Art == rat.Art));
                    p.P("Einladen 121 Arten und Vorschlag passen zum Geld", $"{ziel}, Höhe {k.Regeln.Berge[ziel].Hoehe}, Konto {m}", string.Join(' ', l.Select(q => (int)q.Art)) + " / " + vor, fr is null ? "keine Frage" : fr.Angabe + " / " + fr.Vorschlag); Z("121 Vorschlag " + vor);
                }
                Leer(); g.Weg(f);
            }
            FragtSeiten.Fragt = false;
        });

        p.Versuch("Fristen", () =>
        {
            int lm = Convert.ToInt32(Pr.E(R, "LeuteMonate")), gv = Convert.ToInt32(Pr.E(R, "GenehmigungVorLeuten")), schiffT = Convert.ToInt32(Pr.E(R, "SchiffTage"));
            int i = 0; var marken = (IDictionary)Pr.E(th, "_exp")!;
            var tageAb = Enumerable.Range(1, 9).Select(q => q * 5).Concat(new[] { schiffT - 1, schiffT, schiffT + 1, schiffT + 3, 200, 400, 700 }).Where(q => q > 0).Distinct().ToList();
            foreach (var ziel in ziele.Where((z, j) => j % 5 == 0).Take(16))
                foreach (int d in tageAb)
                {
                    var team = g.Team(2); var (f, x) = g.Fahrt(ziel, k.Heute.AddDays(d), team[0], team); if (f is null) { Z("18 nicht planbar"); continue; } i++;
                    var gen = k.Expeditionen.Genehmigung(f.Leiter, f.Ziel, f.Abreise, f.Leute.Count); var l = k.Expeditionen.Fristen(f.Nr);
                    if (gen.Stand is Genehmigungsstand.Noetig or Genehmigungsstand.Vergeben) { var v = f.Abreise.AddMonths(-gen.VorlaufMonate); var s = f.Abreise.AddMonths(-lm).AddMonths(-gv); var y = l.FirstOrDefault(q => q.Art == Fristart.Genehmigung); p.P("Fristen 18 Genehmigung spätestens vor dem Fragen der Leute", $"{ziel}, Vorlauf {gen.VorlaufMonate}", (v < s ? v : s).ToString(), y?.Bis.ToString()); Z("18 " + (v < s ? "Vorlauf" : v == s ? "gleich" : "Leute")); }
                    else p.P("Fristen 18 ohne nötige Genehmigung keine Frist dafür", $"{ziel} {gen.Stand}", false, l.Any(q => q.Art == Fristart.Genehmigung));
                    var plan = (Aufstellung)Pr.E(x!, "Plan")!;
                    foreach (int gebraucht in new[] { f.Leute.Count - 1, f.Leute.Count, f.Leute.Count + 1 })
                    {
                        Pr.S(x!, "Plan", plan with { Gebraucht = gebraucht }); var y = k.Expeditionen.Fristen(f.Nr).First(q => q.Art == Fristart.Leute);
                        p.P("Fristen 19 Leute erledigt, wenn genug mitgehen", $"{ziel}, {f.Leute.Count} Leute, gebraucht {gebraucht}", f.Leute.Count >= gebraucht, y.Erledigt); Z("19 " + (f.Leute.Count >= gebraucht));
                    }
                    Pr.S(x!, "Plan", plan);
                    var ml = (IDictionary<string, int>)Pr.E(x!, "Marken")!;
                    foreach (bool hat in new[] { false, true })
                    {
                        if (hat) ml["material"] = 1; else ml.Remove("material");
                        foreach (var v in k.Vormerkliste.Fuer(0).Where(v => v.Art == "expeditionen/material" && v.Zahl == f.Nr).ToList()) k.Vormerkliste.Streiche(v.Nr);
                        p.Schritt(() => g.M("FristenFuer", f, x)); var schiff = f.BergAb.AddDays(-schiffT);
                        var ist = k.Vormerkliste.Fuer(0).Where(v => v.Art == "expeditionen/material" && v.Zahl == f.Nr).Select(v => v.Tag.ToString()).ToList();
                        var soll = f.Stand != Fahrtstand.Geplant ? "" : schiff > k.Heute ? schiff.ToString() : !hat ? k.Heute.AddDays(1).ToString() : "";
                        p.P("Fristen 24 Material vormerken, sonst morgen nachholen", $"{ziel}, Schiff {schiff}, heute {k.Heute}, schon da {hat}", soll, string.Join(',', ist)); Z("24 " + (schiff > k.Heute ? "später" : schiff == k.Heute ? "heute" : "vorbei") + " " + hat);
                        foreach (var v in k.Vormerkliste.Fuer(0).Where(v => v.Art == "expeditionen/material" && v.Zahl == f.Nr).ToList()) k.Vormerkliste.Streiche(v.Nr);
                    }
                    g.Weg(f);
                }
        });

        p.Versuch("Saison nach dem Beben", () =>
        {
            var bd = (System.Text.Json.JsonElement)Pr.E(th, "BebenD")!; int dopp = bd.GetProperty("anmarsch_doppelt_tage").GetInt32(), niemand = bd.GetProperty("niemand_neues_tage").GetInt32();
            int i = 0;
            foreach (int d in new[] { 1, niemand - 1, niemand, niemand + 1, dopp - 1, dopp, dopp + 1 })
                foreach (int wo in new[] { 0, 1, 2 })
                    foreach (bool fragt in new[] { false, true })
                    {
                        if (wo == 0 && fragt) continue; FragtSeiten.Fragt = fragt; var team = g.Team(2); var t = wo == 0 ? team : wo == 1 ? new[] { ich, team[0] } : new[] { team[0], ich };
                        var (f, x) = g.Fahrt(ziele[(i++ * 5) % ziele.Count], k.Heute.AddDays(d), t[0], t); if (f is null) { Z("79 nicht planbar " + wo); continue; }
                        var vorher = f.Abreise; Leer(); p.Schritt(() => g.M("SaisonNachBeben", f));
                        bool frage = d <= dopp && fragt && f.Leute.Contains(ich) && (wo == 1 || d > niemand);
                        var q = k.Fragen.Offen.Any(q => q.Art == "expeditionen/beben" && q.Zahl == f.Nr);
                        bool weg = d <= niemand && d <= dopp && !frage;
                        string soll = frage ? "Frage" : weg ? "verlegt oder abgesagt" : "unverändert";
                        var jetzt = k.Fahrten.Finde(f.Nr); string ist = q ? "Frage" : jetzt is null || jetzt.Stand != Fahrtstand.Geplant || jetzt.Abreise != vorher ? "verlegt oder abgesagt" : "unverändert";
                        p.P("Beben 79 wer bald fährt, verschiebt, der Spieler wird gefragt", $"in {d} Tagen, Spieler {wo}, fragt {fragt}, Grenzen {niemand}/{dopp}", soll, ist); Z("79 " + soll);
                        Leer(); if (jetzt is not null) g.Weg(jetzt);
                    }
            FragtSeiten.Fragt = false;
            var halbe = (IDictionary)Pr.E(th, "_halbe")!;
            foreach (var b in g.Berge.Where(b => !g.Abt(b) && k.Fern.HatBlatt(g.Id(b))).Where((b, j) => j % 3 == 0))
                foreach (int jahr in new[] { k.Heute.Year, k.Heute.Year + 1, k.Heute.Year + 12, k.Heute.Year + 25 })
                {
                    var ziel = g.Id(b); var team = g.Team(2); var (f, x) = g.Fahrt(ziel, new DateOnly(jahr + 1, 4, 3), team[0], team); if (f is null) continue; halbe.Clear();
                    var r1 = g.M("Regel", f.Leiter, ziel, f.Abreise, f.Leute.Count, 0)!; var r2 = g.M("Regel", f.Leiter, ziel, f.Abreise.AddYears(1), f.Leute.Count, 0)!;
                    bool soll = (int)Pr.E(r1, "Preis")! > 0 && Pr.E(r2, "Stand")!.ToString() == "Noetig"; p.Schritt(() => g.M("BekommtHalbe", f));
                    p.P("Beben 95 die halbe Gebühr nur, wenn es eine gibt und das Land offen bleibt", $"{ziel} {f.Abreise}, Preis {Pr.E(r1, "Preis")}, Jahr darauf {Pr.E(r2, "Stand")}", soll, halbe.Count > 0); Z("95 " + soll); halbe.Clear(); g.Weg(f);
                }
        });

        p.Versuch("Strafen", () =>
        {
            var sperre = (IDictionary)Pr.E(th, "_sperre")!; var st = th.GetType().GetNestedType("Sperre", BindingFlags.NonPublic)!; var lt = sperre.GetType().GetGenericArguments()[1];
            object Neu(string land, int offen) { var s = Activator.CreateInstance(st, true)!; Pr.S(s, "Land", land); Pr.S(s, "Offen", offen); Pr.S(s, "Mal", 1); Pr.S(s, "Bis", k.Heute.AddYears(3).DayNumber); return s; }
            // 23 Strafe zahlen
            FragtSeiten.Fragt = true;
            foreach (int m in new[] { 1, 500, 4000 })
                foreach (int stand in new[] { m - 1, m, m + 1, 0, 3 * m })
                    foreach (int wahl in new[] { 0, 1 })
                    {
                        var l = (IList)Activator.CreateInstance(lt)!; var a = Neu("Nepal", m); var b = Neu("Indien", m); var c = Neu("Nepal", 0); l.Add(a); l.Add(b); l.Add(c); sperre[ich] = l; g.Konto(ich, stand); Leer();
                        p.Schritt(() => g.M("FrageStrafe", a)); var q = k.Fragen.Offen.LastOrDefault(q => q.Art == "expeditionen/strafe"); if (q is null) { p.P("Heimlich 23 es wird gefragt", $"{m} {stand}", true, false); continue; }
                        p.P("Heimlich 23 Vorschlag zahlen nur, wenn das Geld reicht", $"Strafe {m}, Konto {stand}", stand >= m ? 0 : 1, q.Vorschlag);
                        k.Fragen.Beantworte(q.Nr, wahl); bool zahlt = wahl == 0 && stand >= m;
                        p.P("Heimlich 23 nur die Strafe dieses Landes wird bezahlt", $"Strafe {m}, Konto {stand}, Wahl {wahl}", $"{(zahlt ? 0 : m)} {m} 0", $"{Pr.E(a, "Offen")} {Pr.E(b, "Offen")} {Pr.E(c, "Offen")}"); Z("23 " + zahlt);
                    }
            sperre.Remove(ich); FragtSeiten.Fragt = false;
            // 87 Bestraft
            foreach (int gebuehr in new[] { 0, 1, 700, 10000 })
                foreach (int n in new[] { 1, 2, 3, 7 })
                {
                    var leute = g.Team(n); int strafe = (int)ER("Geldstrafe", gebuehr, k.Heute.Year), je = (int)Math.Ceiling(strafe / (double)n);
                    var stände = new[] { je - 1, je, je + 1, 0, 10 * je, je, je };
                    foreach (var w in leute) sperre.Remove(w);
                    var soll = new List<int>(); for (int i = 0; i < leute.Length; i++) { g.Konto(leute[i], stände[i]); soll.Add(k.Geld.Konto(leute[i]) >= je ? 0 : je); }
                    p.Schritt(() => g.M("Bestraft", leute, leute[0], "Nepal", gebuehr, ziele[0], "erwischt"));
                    var ist = leute.Select(w => sperre.Contains(w) ? (int)Pr.E(((IList)sperre[w]!)[0]!, "Offen")! : -1).ToList();
                    p.P("Heimlich 87 wer nicht zahlen kann, schuldet seinen Teil", $"Gebühr {gebuehr}, {n} Leute, je {je}", string.Join(' ', soll), string.Join(' ', ist)); Z("87 " + (je == 0 ? "null" : "Betrag"));
                    foreach (var w in leute) sperre.Remove(w);
                }
            // 31 Wo
            foreach (var b in g.Berge)
                foreach (int jahr in new[] { 1975, 1979, 1980, 1981 })
                {
                    var ziel = g.Id(b); int wer = g.frei[0]; var tag = new DateOnly(jahr, 5, 1); var kb = k.Regeln.Berge[ziel];
                    bool grenze = kb.Laender.Select(l => (string)ER("Damals", l, jahr)).Distinct().Count() > 1 && kb.Laender.Contains("China") && jahr < 1980 && Pr.E(g.M("Regel", wer, ziel, tag, 2, 0)!, "Stand")!.ToString() == "Gesperrt";
                    string soll = grenze ? "Grenze" : Convert.ToDouble(Pr.E(b, "Wert")) >= 25 ? "Bekannt" : "Abgelegen";
                    p.P("Heimlich 31 welche Art von heimlich", $"{ziel} {jahr}, Wert {Pr.E(b, "Wert")}", soll, g.M("Wo", wer, ziel, tag)!.ToString()); Z("31 " + soll);
                }
        });

        p.Versuch("Versuchung", () =>
        {
            int immer = (int)Pr.E(R, "_immer")!, gr = (int)Pr.E(R, "_gross")!, tr = (int)Pr.E(R, "_traum")!, n3 = (int)Pr.E(R, "_nichtIn3")!, riv = (int)Pr.E(R, "_rivale")!; var schwere = (int[])Pr.E(R, "_schwere")!;
            var vor = (IDictionary<string, int>)Pr.E(R, "_vorsicht")!; var vers = (IDictionary<string, int>)Pr.E(R, "_versuchung")!; var namen = vor.Keys.Concat(vers.Keys).Distinct().ToList(); var zufall = new Random(7);
            var wot = th.GetType().Assembly.GetTypes().First(t => t.Name == "Heimlichkeit");
            var mengen = new List<HashSet<string>> { new() }; foreach (var n in namen) mengen.Add(new() { n }); foreach (var n in namen) foreach (var m in namen) if (n != m) mengen.Add(new() { n, m }); for (int i = 0; i < 200; i++) mengen.Add(namen.Where(_ => zufall.Next(3) == 0).ToHashSet());
            int gleich = 0;
            foreach (var menge in mengen)
                for (int bits = 0; bits < 16; bits++)
                    for (int w = 0; w < 3; w++)
                    {
                        bool gross = (bits & 1) != 0, traum = (bits & 2) != 0, ne = (bits & 4) != 0, ri = (bits & 8) != 0;
                        int v = immer + schwere[w] + menge.Where(vor.ContainsKey).Sum(n => vor[n]), t = (traum ? tr : gross ? gr : 0) + menge.Where(vers.ContainsKey).Sum(n => vers[n]) + (ne && (gross || traum) ? n3 : 0) + (ri ? riv : 0);
                        Func<string, bool> hat = menge.Contains;
                        p.P("Genehmigungsregeln 103 heimlich nur, wenn die Versuchung größer ist", $"{string.Join('+', menge)} {bits} {w}, Versuchung {t}, Vorsicht {v}", t > v, (bool)Pr.M(R, "Heimlich", hat, gross, traum, Enum.ToObject(wot, w), ne, ri)!); if (t == v) gleich++; Z("103 " + Math.Sign(t - v));
                    }
        });

        p.Versuch("Vereine", () =>
        {
            var P = Pr.E(th, "P")!; var feld = P.GetType().GetField("_fuehrungKlein", BindingFlags.NonPublic | BindingFlags.Instance); 
            var kletterer = p.Alle.Where(w => k.Bestand.Lebt(w)).ToList();
            var halb = kletterer.Where(w => k.Ruhm.Stand(w) == Karrierestand.Halbrente && k.Leute.Rolle(w) == Leuterolle.Kletterer).ToList(); p.Info($"84 Halbrente Kletterer {halb.Count}, davon der Typ {halb.Count(w => (int)g.M("Typ", w)! >= 1)}, Feld {feld is not null}");
            object? alt = feld?.GetValue(P);
            foreach (var w in halb.Take(40).Concat(kletterer.Where((w, i) => i % 11 == 0)))
            {
                double fu = k.Leute.Koennen(w, Faehigkeit.Fuehrung);
                foreach (double d in new double[] { double.NaN, -1, 0, 1, 2 })
                {
                    if (feld is not null) feld.SetValue(P, double.IsNaN(d) ? alt : Convert.ChangeType(Math.Floor(fu) + d, feld.FieldType));
                    double noetig = Convert.ToDouble(Pr.M(P, "NoetigeFuehrung", true, false, g.M("Wesen", w)));
                    bool soll = k.Ruhm.Stand(w) == Karrierestand.Halbrente && k.Leute.Rolle(w) == Leuterolle.Kletterer && fu >= noetig && (int)g.M("Typ", w)! >= 1;
                    p.P("Vereine 84 großer Leiter", $"Person {w}, Führung {fu}, nötig {noetig}, Typ {g.M("Typ", w)}", soll, k.Expeditionen.WirdGrosserLeiter(w)); Z("84 " + soll);
                }
                if (feld is not null) feld.SetValue(P, alt);
            }
            var vereine = ((IDictionary)Pr.E(th, "_vereine")!).Values.Cast<object>().ToList(); double sf = Convert.ToDouble(Pr.E(R, "StelleFuehrung")); int sa = Convert.ToInt32(Pr.E(R, "StelleAlter")); int faelle = 0;
            foreach (var v in vereine)
            {
                var geber = g.M("Geber", Pr.E(v, "Id")); if (geber is null || faelle >= 400) continue;
                var land = (string)Pr.E(geber, "Land")!;
                var leute = k.Planung.Landsleute(land).Where(w => k.Bestand.Lebt(w) && !(bool)g.M("Leitet", w)! && (bool)g.M("Passt", w, geber)! && k.Leute.Rolle(w) == Leuterolle.Kletterer && k.Bestand[w].Art == Personenart.Kletterer && (w == ich || k.Ruhm.Stand(w) is Karrierestand.Halbrente or Karrierestand.Rente)).Take(8).ToList();
                foreach (var w in leute)
                {
                    double fu = k.Leute.Koennen(w, Faehigkeit.Fuehrung); int alter = k.Bestand.Alter(w);
                    foreach (var (f1, a1) in new[] { ((int)sf, sa), ((int)Math.Floor(fu) - 1, sa), ((int)Math.Floor(fu), sa), ((int)Math.Floor(fu) + 1, sa), (0, alter - 1), (0, alter), (0, alter + 1) })
                    {
                        Pr.S(R, "StelleFuehrung", f1); Pr.S(R, "StelleAlter", a1); bool soll = fu >= Convert.ToDouble(Pr.E(R, "StelleFuehrung")) && alter <= Convert.ToInt32(Pr.E(R, "StelleAlter")) && alter >= 18;
                        var ist = (int[])g.M("Kandidaten", geber, 0)!; p.P("Vereine 90 Kandidat nur mit genug Führung und nicht zu alt", $"{land}, Person {w}, Führung {fu} ab {f1}, Alter {alter} bis {a1}", soll, ist.Contains(w)); faelle++; Z("90 " + soll);
                    }
                }
                Pr.S(R, "StelleFuehrung", (int)sf); Pr.S(R, "StelleAlter", sa);
            }
        });

        p.Versuch("Firmenteam", () =>
        {
            int i = 0;
            foreach (int d in new[] { -1, 0, 1, 40 })
            {
                var team = g.Team(1); var (f, x) = g.Fahrt(ziele[i++], ab.AddDays(i), team[0], team); if (f is null) continue; var ml = (IDictionary<string, int>)Pr.E(x!, "Marken")!;
                p.P("Firmen 45 ohne Firma keine eigene Rechnung", $"{f.Nr}", false, k.Expeditionen.RechneFirma(f));
                ml["firma"] = 1; Pr.S(f, "BergBis", k.Heute.AddDays(d)); p.Schritt(() => k.Expeditionen.RechneFirma(f));
                var ist = string.Join(',', k.Vormerkliste.Fuer(0).Where(v => v.Art == "expeditionen/firmaende" && v.Zahl == f.Nr).Select(v => v.Tag.ToString()));
                p.P("Firmen 45 Ende am letzten Bergtag, frühestens morgen", $"letzter Tag {f.BergBis}, heute {k.Heute}", (d > 0 ? k.Heute.AddDays(d) : k.Heute.AddDays(1)).ToString(), ist); Z("45 " + d);
                foreach (var v in k.Vormerkliste.Fuer(0).Where(v => v.Art == "expeditionen/firmaende" && v.Zahl == f.Nr).ToList()) k.Vormerkliste.Streiche(v.Nr); g.Weg(f);
            }
        });
        foreach (var e in antw.OrderBy(e => e.Key)) p.Info($"{e.Key}: {e.Value}");
        p.Ende();
    }
}
