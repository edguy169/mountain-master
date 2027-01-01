using System.Collections;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Expeditionen;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: Geber, Fahrtkosten, Ereignisse, Gäste und Leiterpläne
    public static void Grenze36(int saat)
    {
        FragtSeiten.Fragt = false; var p = new Pr(saat, int.Parse(Environment.GetEnvironmentVariable("WOCHEN") ?? "2400"), 700); var g = new G(p); var k = g.k; var th = g.th; var R = g.R; int ich = k.Spieler;
        var geld = g.geld; var GR = Pr.E(geld, "R")!; var antw = new Dictionary<string, int>(); void Z(string s) => antw[s] = antw.GetValueOrDefault(s) + 1;
        var asm = geld.GetType().Assembly; Type Typ(string n) => asm.GetTypes().First(t => t.Name == n);
        object Stand(int w) => StandVon(k, w);
        object? GM(string n, params object?[] a) => Pr.M(geld, n, a);
        object Neu(string typ) => Activator.CreateInstance(Typ(typ), true)!;
        var ziele = g.Berge.Where(b => g.Ex(b) && !g.Abt(b) && k.Fern.HatBlatt(g.Id(b))).Select(g.Id).ToList();
        var touren = g.Berge.Where(b => !g.Ex(b) && !g.Abt(b) && k.Fern.HatBlatt(g.Id(b))).Select(g.Id).ToList();
        var leute = p.Alle.Where(w => { try { return k.Bestand.Lebt(w) && Stand(w) is not null; } catch { return false; } }).ToList();
        var ab = new DateOnly(k.Heute.Year + 1, 4, 10);
        var kassen = (IDictionary)Pr.E(geld, "_kassen")!;
        void Leer() { foreach (var q in k.Fragen.Offen.Where(q => q.Art.StartsWith("geld/") || q.Art.StartsWith("expeditionen/")).ToList()) k.Fragen.NimmZurueck(q.Nr); }

        p.Versuch("Genehmigung in den Kosten", () =>
        {
            foreach (var ziel in ziele.Concat(touren.Take(60)))
                foreach (int j in new[] { 1966, 1975, 1985, 1995, 2005, 2020 })
                {
                    var von = new DateOnly(j, 5, 5); var art = ziele.Contains(ziel) ? Fahrtart.Expedition : Fahrtart.Tour; int w = g.frei[3];
                    int preis = k.Expeditionen.Genehmigung(w, ziel, von, 4, 0).Preis; var ko = (Fahrtkosten)GM("Kosten", w, ziel, art, 4, von, 30, null)!;
                    var posten = ((IEnumerable)Pr.E(ko, "Posten")!).Cast<object>().Where(q => Pr.E(q, "Was")?.ToString() == "Genehmigung").ToList();
                    p.P("GeldFahrt 68 die Genehmigung steht nur bei einem Preis über null drin", $"{ziel} {j}, Preis {preis}", preis > 0 ? $"1 {preis}" : "0", posten.Count == 0 ? "0" : $"{posten.Count} {Pr.E(posten[0], "Betrag")}"); Z("68 " + (preis > 0));
                }
        });

        p.Versuch("Aufbringen und bezahlen können", () =>
        {
            var bez = p.T("Beziehungen"); var nur = (IDictionary<int, int>)Pr.E(Pr.E(bez, "Z")!, "Nur")!; int i = 0;
            foreach (var w in g.frei.Where((w, j) => j % 5 == 0).Take(60).Prepend(ich))
            {
                var traum = k.Planung.Lebenstraum(w)?.Berg;
                var ziel = i % 3 == 0 && traum is not null && k.Fern.HatBlatt(traum) ? traum : i % 2 == 0 ? ziele[i % ziele.Count] : touren[i % touren.Count]; i++;
                var art = ziele.Contains(ziel) ? Fahrtart.Expedition : Fahrtart.Tour;
                foreach (var (nr, grenze) in new (int, int?)[] { (0, null), (55555, null), (55555, 0), (55555, 500) })
                {
                    if (grenze is { } gr) nur[nr] = gr; else nur.Remove(55555);
                    foreach (int konto in new[] { -10, 0, 499, 500, 501, 100000 })
                    {
                        g.Konto(w, konto); int da = k.Geld.Konto(w); if (nr > 0 && w == ich && grenze is { } gr2) da = Math.Min(da, gr2);
                        bool t = traum == ziel; if ((art == Fahrtart.Expedition || t) && w != ich) da += (int)GM("TrautSichKredit", w, t)!;
                        p.P("GeldFahrt 134 mehr als das Zugesagte kommt nicht vom Konto", $"Person {w}, Konto {konto}, Grenze {grenze}, {art}", da, (int)GM("Aufbringen", w, ziel, art, nr)!); Z("134 " + (grenze is null ? "ohne" : "mit") + (w == ich ? " Spieler" : ""));
                    }
                }
                nur.Remove(55555);
                if ((bool)GM("ImKader", w)!) continue;
                foreach (int n in new[] { 1, 2, 6 })
                {
                    var von = ab.AddDays(i); int tage = 21; var st = Stand(w); var r = k.Zeit.Reise(w, ziel, von);
                    var ber = GM("Berechne", w, st, von, von.AddDays(r.TageHin + tage + r.TageZurueck - 1))!; int lohn = (int)(ber.GetType().GetProperty("Verlust")?.GetValue(ber) ?? ber.GetType().GetField("Verlust")!.GetValue(ber))!;
                    g.Konto(w, 0); int braucht0 = k.Geld.Kosten(w, ziel, art, n, von, tage, null).Summe / n + r.Kosten + (int)GM("FehlendeAusruestung", w, ziel, art)! + lohn;
                    g.Konto(w, 0); g.Konto(w, 0); int plus = (int)GM("Aufbringen", w, ziel, art, 0)! + (int)GM("VertragsbeitragFuer", w, ziel, von.Year)!; int hoff = art == Fahrtart.Expedition && w != ich ? (int)((double)GM("Hoffnung", w, ziel, (double)(braucht0 * n), n, von)! / n) : 0;
                    foreach (int konto in new[] { braucht0 - plus - 1, braucht0 - plus, braucht0 - plus + 1, braucht0 - plus - hoff - 1, braucht0 - plus - hoff, 0 }.Distinct())
                    {
                        g.Konto(w, konto); int da = (int)GM("Aufbringen", w, ziel, art, 0)! + (int)GM("VertragsbeitragFuer", w, ziel, von.Year)!; int braucht = k.Geld.Kosten(w, ziel, art, n, von, tage, null).Summe / n + r.Kosten + (int)GM("FehlendeAusruestung", w, ziel, art)! + lohn;
                    var rr = k.Zeit.Reise(w, ziel, von); var ber2 = GM("Berechne", w, st, von, von.AddDays(rr.TageHin + tage + rr.TageZurueck - 1))!; int lohn2 = (int)(ber2.GetType().GetProperty("Verlust")?.GetValue(ber2) ?? ber2.GetType().GetField("Verlust")!.GetValue(ber2))!; braucht += lohn2 - lohn + rr.Kosten - r.Kosten;
                        double h = art == Fahrtart.Expedition && w != ich ? (double)GM("Hoffnung", w, ziel, (double)(braucht * n), n, von)! / n : 0;
                        bool soll = da >= braucht || art == Fahrtart.Expedition && w != ich && da + h >= braucht;
                        p.P("GeldFahrt 148 es reicht mit Erspartem, sonst bei Expeditionen mit der Hoffnung auf Geber", $"Person {w}, {ziel}, Leute {n}, da {da}, Hoffnung {h}, braucht {braucht}", soll, k.Geld.KannBezahlen(w, ziel, art, n, von, tage, null)); Z($"148 {art} {soll} {(da == braucht ? "genau" : "")}");
                    }
                }
            }
        });

        p.Versuch("Zahlen mit Kredit", () =>
        {
            int i = 0;
            foreach (var w in g.frei.Where((w, j) => j % 4 == 1).Take(60).Prepend(ich))
                foreach (bool exp in new[] { true, false })
                {
                    var ziel = exp ? ziele[i % ziele.Count] : touren[i % touren.Count]; i++; if ((bool)GM("ImKader", w)!) continue;
                    var st = Stand(w); var kred = (IList)Pr.E(st, "Kredite")!;
                    foreach (int d in new[] { -300, -1, 0, 1 })
                    {
                        var f = k.Fahrten.Plane(new Fahrtplan("expeditionen", exp ? Fahrtart.Expedition : Fahrtart.Tour, ziel, g.Route(ziel), w, new[] { w }, ab.AddDays(i % 200), 21)).Fahrt; if (f is null) continue;
                        var kas = GM("Kasse", f.Nr); if (kas is null) { g.Weg(f); continue; }
                        const int m = 400; var teile = new SortedDictionary<int, int> { [w] = m }; int reise = (bool)GM("Umsonst", kas, w)! ? 0 : k.Zeit.Reise(w, f.Ziel, f.Abreise).Kosten;
                        int verlust = ((IEnumerable)Pr.E(st, "Frei")!).Cast<object>().Where(q => (int)Pr.E(q, "Fahrt")! == f.Nr && !(bool)Pr.E(q, "Bezahlt")!).Sum(q => (int)Pr.E(q, "Verlust")!);
                        var vorher = kred.Cast<object>().ToList(); kred.Clear(); var rs = Pr.E(st, "RatenSeit"); Pr.S(st, "RatenSeit", null);
                        g.Konto(w, m + reise + verlust + d); int fehlt = m + reise + verlust - k.Geld.Konto(w);
                        int hoechst = ((IEnumerable)GM("Kreditrahmen", w)!).Cast<object>().Where(q => (int)Pr.E(q, "Jahre")! == 5).Select(q => (int)Pr.E(q, "Hoechstens")!).FirstOrDefault();
                        bool soll = fehlt > 0 && w != ich && exp && Math.Min(fehlt, hoechst) > 0;
                        p.Schritt(() => GM("Zahlt", f, kas, w, st, teile));
                        p.P("GeldFahrt 218 Kredit nur, wenn etwas fehlt, nicht für Touren und nicht für den Spieler", $"Person {w}, {(exp ? "Expedition" : "Tour")}, fehlt {fehlt}, Rahmen {hoechst}", soll, kred.Count > 0); Z($"218 {soll} {Math.Sign(fehlt)}");
                        kred.Clear(); foreach (var q in vorher) kred.Add(q); Pr.S(st, "RatenSeit", rs); g.Weg(f);
                    }
                }
        });

        p.Versuch("Verträge und Topf", () =>
        {
            var vertraege = (IDictionary)Pr.E(geld, "_vertraege")!; var von_ = (IDictionary)Pr.E(geld, "_vertragVon")!; var vlt = von_.GetType().GetGenericArguments()[1];
            var geberIds = ((IEnumerable)Pr.E(GR, "Geber")!).Cast<object>().Select(x => (string)Pr.E(x, "Id")!).ToList(); int i = 0;
            foreach (var w in g.frei.Take(25))
            {
                foreach (bool naechstes in new[] { false, true })
                {
                    var tag = naechstes ? new DateOnly(k.Heute.Year + 1, 5, 2) : k.Heute.AddDays(3);
                    var (f, x) = g.Fahrt(ziele[i++ % ziele.Count], tag, w, w); if (f is null) continue; var kas = GM("Kasse", f.Nr)!; var topf = (IList)Pr.E(kas, "Topf")!;
                    var treffer = GM("Treffer", f.Ziel, f.Route, f.Leute, f.Abreise.Year, !k.Ruhm.SchonGeschafft(f.Ziel), false)!;
                    var alt = von_.Contains(w) ? von_[w] : null;
                    foreach (var id in geberIds)
                    {
                        var v = Neu("Vertrag"); Pr.S(v, "Nr", 99999); Pr.S(v, "Wer", w); Pr.S(v, "Geber", id); Pr.S(v, "Beitrag", 1000); Pr.S(v, "Rest", 600); Pr.S(v, "Vorgriff", 100); Pr.S(v, "Von", k.Heute);
                        bool zaehlt; try { zaehlt = (bool)GM("ZaehltFuer", v, treffer)!; } catch { continue; } if (!zaehlt) continue;
                        var liste = (IList)Activator.CreateInstance(vlt)!; liste.Add(v); von_[w] = liste; topf.Clear();
                        int frei = (int)GM("Frei", v, f.Abreise.Year)!; int da = (int)(frei * k.Expeditionen.Zutrauen(w)); p.Schritt(() => GM("FuelleVertraege", f, kas));
                        bool spaeter = f.Abreise.Year > k.Heute.Year;
                        p.P("GeldGeber 384 Vorgriff aufs nächste Jahr, im selben Jahr ist der Beitrag weg", $"Person {w}, Abreise {f.Abreise}, frei {frei}, zählt {da}", da <= 0 ? "600 100" : spaeter ? $"600 {100 + da}" : "0 100", $"{Pr.E(v, "Rest")} {Pr.E(v, "Vorgriff")}"); Z($"384 {spaeter} {da > 0}");
                        break;
                    }
                    if (alt is null) von_.Remove(w); else von_[w] = alt; topf.Clear(); g.Weg(f);
                }
            }
            // Zurück aus dem Topf
            var grund = Typ("Platzgrund"); var tot = Enumerable.Range(1, 6000).First(n => { try { return k.Bestand[n] is not null && !k.Bestand.Lebt(n); } catch { return false; } }); int lebt = g.frei[5];
            var (f2, x2) = g.Fahrt(ziele[3], ab, g.frei[6], g.frei[6]); var k2 = GM("Kasse", f2!.Nr)!; var t2 = (IList)Pr.E(k2, "Topf")!; var echt = f2.Abreise;
            foreach (int jahr in new[] { k.Heute.Year - 1, k.Heute.Year, k.Heute.Year + 1 })
                foreach (var (rest, vorgriff, vrest) in new[] { (0, 0, 0), (1, 0, 0), (300, 100, 900), (300, 500, 100) })
                {
                    Pr.S(f2, "Abreise", new DateOnly(jahr, 4, 4));
                    var v = Neu("Vertrag"); Pr.S(v, "Nr", 99999); Pr.S(v, "Beitrag", 1000); Pr.S(v, "Rest", vrest); Pr.S(v, "Vorgriff", vorgriff); Pr.S(v, "Geber", geberIds[0]); vertraege[99999] = v;
                    object Zu(string geber) { var z = Neu("Zuschuss"); Pr.S(z, "Geber", geber); Pr.S(z, "Rest", rest); Pr.S(z, "Betrag", rest); return z; }
                    t2.Clear(); t2.Add(Zu("v99999")); t2.Add(Zu("person_" + lebt)); t2.Add(Zu("person_" + tot)); g.Konto(lebt, 1000); int vorTot = 0;
                    p.Schritt(() => GM("TopfZurueck", f2, k2, null));
                    string soll = jahr > k.Heute.Year ? $"{vrest} {Math.Max(0, vorgriff - rest)}" : jahr == k.Heute.Year ? $"{Math.Min(1000, vrest + rest)} {vorgriff}" : $"{vrest} {vorgriff}";
                    p.P("GeldGeber 411 was übrig ist, geht an den Vertrag zurück, je nach Jahr", $"Abreise {jahr}, Rest {rest}, Vertrag {vrest}/{vorgriff}", soll, $"{Pr.E(v, "Rest")} {Pr.E(v, "Vorgriff")}"); Z("411 " + Math.Sign(jahr - k.Heute.Year));
                    p.P("GeldGeber 414 eine Person bekommt ihren Rest nur, wenn sie lebt", $"Rest {rest}", $"{1000 + rest} {vorTot}", $"{k.Geld.Konto(lebt)} 0"); Z("414 " + (rest > 0));
                    vertraege.Remove(99999); t2.Clear();
                }
            Pr.S(f2, "Abreise", echt); g.Weg(f2);
        });

        p.Versuch("Neue Verträge", () =>
        {
            var vertraege = (IDictionary)Pr.E(geld, "_vertraege")!; var von_ = (IDictionary)Pr.E(geld, "_vertragVon")!;
            var merkV = vertraege.Keys.Cast<object>().Select(x => (x, vertraege[x])).ToList(); var merkVon = von_.Keys.Cast<object>().Select(x => (x, ((IEnumerable)von_[x]!).Cast<object>().ToList())).ToList(); var echtD = (JsonElement)Pr.E(GR, "D")!; var lt = von_.GetType().GetGenericArguments()[1];
            void Herstellen() { vertraege.Clear(); von_.Clear(); }
            HashSet<int> Lauf(int talente, int ruhm)
            {
                var n = JsonNode.Parse(echtD.GetRawText())!; n["foerderer"]!["talente_ab"] = talente; n["firma"]!["extern"]!["ab_ruhm"] = ruhm;
                Pr.S(GR, "D", JsonDocument.Parse(n.ToJsonString()).RootElement.Clone()); Herstellen(); p.Schritt(() => GM("GeberJahr", false));
                var s = vertraege.Values.Cast<object>().Select(v => (int)Pr.E(v, "Wer")!).ToHashSet(); Pr.S(GR, "D", echtD); return s;
            }
            int t0 = echtD.GetProperty("foerderer").GetProperty("talente_ab").GetInt32(), r0 = echtD.GetProperty("firma").GetProperty("extern").GetProperty("ab_ruhm").GetInt32();
            var erste = Lauf(t0, r0); p.Info($"169 mit Vertrag im Grundlauf {erste.Count}");
            foreach (var w in erste)
                p.P("GeldGeber 169 keinen Vertrag im Ruhestand oder im Staatskader, nur mit Ansehen oder Ruhm", $"Person {w}, Ansehen {k.Ruhm.Ansehen(w):0.#}, Ruhm {k.Ruhm.Ruhm(w):0}", true, k.Ruhm.Stand(w) != Karrierestand.Rente && !(bool)GM("ImKader", w)! && (k.Ruhm.Ansehen(w) >= t0 || k.Ruhm.Ruhm(w) >= r0));
            int nA = 0, nR = 0;
            foreach (var w in erste.OrderByDescending(w => k.Ruhm.Ansehen(w)))
            {
                double a = k.Ruhm.Ansehen(w); if (nA >= 40 || a < 1) continue; int u = (int)Math.Floor(a);
                if (!Lauf(u, int.MaxValue).Contains(w)) continue; nA++;
                p.P("GeldGeber 169 ab genau diesem Ansehen ist er dabei, darüber nicht mehr", $"Person {w}, Ansehen {a}, Grenze {u + 1}", false, Lauf((int)Math.Floor(a) + 1, int.MaxValue).Contains(w)); Z("169 Ansehen" + (a == u ? " genau" : ""));
            }
            foreach (var w in erste.OrderByDescending(w => k.Ruhm.Ruhm(w)))
            {
                double r = k.Ruhm.Ruhm(w); if (nR >= 40 || r < 1) continue; int u = (int)Math.Floor(r);
                if (!Lauf(int.MaxValue, u).Contains(w)) continue; nR++;
                p.P("GeldGeber 169 ab genau diesem Ruhm ist er dabei, darüber nicht mehr", $"Person {w}, Ruhm {r}, Grenze {u + 1}", false, Lauf(int.MaxValue, u + 1).Contains(w)); Z("169 Ruhm" + (r == u ? " genau" : ""));
            }
            Herstellen(); foreach (var (x, v) in merkV) vertraege[x] = v; foreach (var (x, l) in merkVon) { var liste = (IList)Activator.CreateInstance(lt)!; foreach (var y in l) liste.Add(y); von_[x] = liste; }
        });

        p.Versuch("Stiftungen", () =>
        {
            var stiftungen = ((IEnumerable)Pr.E(GR, "Geber")!).Cast<object>().Where(x => (string)Pr.E(x, "Art")! == "stiftung").ToList();
            var daten = (IDictionary)Pr.E(Pr.E(Pr.E(GR, "_r")!, "Daten")!, "_dateien")!; var echtA = (JsonDocument)daten["geld_auftreiben"]!;
            foreach (var (s, budget) in stiftungen.SelectMany(s => new[] { (s, -1.0), (s, 0.0), (s, 2.0), (s, 3000.0) }))
            {
                daten["geld_auftreiben"] = echtA; if (budget >= 0) { var n = JsonNode.Parse(echtA.RootElement.GetRawText())!; n["stiftungen"]!["budget_im_jahr"] = budget; daten["geld_auftreiben"] = JsonDocument.Parse(n.ToJsonString()); }
                string id = (string)Pr.E(s, "Id")!; foreach (var kk in kassen.Values) Pr.S(kk!, "Antrag", "");
                var gebaut = new List<(Fahrt F, object K, double Kosten)>(); int i = 0;
                foreach (var w in g.frei.Take(220))
                {
                    if (gebaut.Count >= 60) break;
                    var (f, x) = g.Fahrt(ziele[i % ziele.Count], ab.AddDays(i++ % 150), w, w); if (f is null) continue; var kas = GM("Kasse", f.Nr)!;
                    if (GM("Pruefe", s, f, kas)!.ToString() != "Keins") { g.Weg(f); continue; }
                    Pr.S(kas, "Antrag", id); var ko = GM("Kosten", f, kas)!; gebaut.Add((f, kas, (int)Pr.E(ko, "Summe")! + f.Leute.Sum(q => k.Zeit.Reise(q, f.Ziel, f.Abreise).Kosten)));
                }
                if (gebaut.Count == 0) continue;
                foreach (var (f, kas, _) in gebaut) ((IList)Pr.E(kas, "Topf")!).Clear();
                double alle = gebaut.Sum(q => q.Kosten), rest = (double)Pr.E(GR, "Stiftungsbudget")!; var soll = new Dictionary<int, int>();
                foreach (var (f, kas, kosten) in gebaut.OrderByDescending(q => k.Ruhm.Ansehen(q.F.Leiter)).ThenBy(q => q.F.Nr)) { int m = Math.Min((int)Pr.M(GR, "Zuschuss", kosten, alle)!, (int)rest); rest -= m; soll[f.Nr] = m; }
                p.Schritt(() => GM("Entscheiden"));
                foreach (var (f, kas, _) in gebaut)
                {
                    var z = ((IEnumerable)Pr.E(kas, "Topf")!).Cast<object>().Where(q => (string)Pr.E(q, "Geber")! == id).ToList();
                    p.P("GeldStiftung 122 in den Topf kommt nur ein Betrag über null", $"{id}, Fahrt {f.Nr}, Anteil {soll[f.Nr]}", soll[f.Nr] > 0 ? $"1 {soll[f.Nr]}" : "0", z.Count == 0 ? "0" : $"{z.Count} {Pr.E(z[0], "Betrag")}"); Z("122 " + (soll[f.Nr] > 0));
                }
                p.Info($"122 {id}: {gebaut.Count} Anträge, Rest {rest}");
                foreach (var (f, kas, _) in gebaut) { ((IList)Pr.E(kas, "Topf")!).Clear(); g.Weg(f); }
                daten["geld_auftreiben"] = echtA;
            }
        });

        p.Versuch("Gäste", () =>
        {
            var gaeste = (ICollection<int>)Pr.E(th, "_gaeste")!; var merk = gaeste.ToList(); int gh = Convert.ToInt32(Pr.E(R, "GastHoechstens")), i = 0;
            foreach (var w in g.frei.Take(60))
            {
                var (f, x) = g.Fahrt(ziele[i % ziele.Count], ab.AddDays(i++ % 150), w, w); if (f is null) continue;
                var unten = (IList)Pr.E(x!, "Unten")!; int chef = (int)g.M("Verantwortlich", f, x)!;
                var gast = p.Alle.Where(q => k.Bestand.Lebt(q) && q != w && q != ich && q > 20 * i && (k.Beziehungen.Kennt(q, chef) || k.Bestand[q].Kletterer.Land == k.Bestand[chef].Kletterer.Land) && !g.exp.Values.Cast<object>().Any(y => ((IEnumerable)Pr.E(y, "Unten")!).Cast<object>().Any(u => (int)u.GetType().GetField("Item1")!.GetValue(u)! == q))).FirstOrDefault();
                if (gast == 0) { g.Weg(f); continue; }
                gaeste.Clear(); gaeste.Add(gast);
                foreach (int fehlt in new[] { 1, gh, gh + 1, 3 * gh })
                {
                    int noch = Math.Min(Convert.ToInt32(Pr.E(R, "GaesteHoechstens")), (int)Math.Ceiling(fehlt / (double)gh)); int je = Math.Min(gh, (int)Math.Ceiling(fehlt / (double)noch)); int kostet = (int)g.M("Gastkosten", f, x, gast)! + je;
                    var plan = (Aufstellung)Pr.E(x!, "Plan")!; bool moeglich = k.Zeit.Sicherheit(f.Ziel, f.Abreise) != Unsicherheit.Krieg;
                    for (int runde = 0; runde < 4; runde++) { g.Konto(gast, kostet); kostet = (int)g.M("Gastkosten", f, x, gast)! + je; }
                    foreach (int stand in new[] { kostet - 1, kostet, kostet + 1 })
                    {
                        unten.Clear(); g.Konto(gast, stand); int jetzt = (int)g.M("Gastkosten", f, x, gast)! + je; bool soll = moeglich && stand >= jetzt; p.Schritt(() => k.Expeditionen.SuchtGaeste(f.Nr, fehlt)); p.P("Leiter 62 Gast wird nur, wer es bezahlen kann", $"{gast} bei {chef}, fehlt {fehlt}, Konto {stand}, braucht {jetzt}", soll, unten.Count > 0); Z($"62 {soll}");
                    }
                }
                // Gäste suchen nur, wenn etwas fehlt
                var kas = GM("Kasse", f.Nr)!;
                foreach (int stand in new[] { -1000, 0, 5_000_000 })
                {
                    unten.Clear(); g.Konto(w, stand); g.Konto(gast, 5_000_000); int luecke = (int)GM("Luecke", f, kas)!; bool soll = luecke > 0 && k.Zeit.Sicherheit(f.Ziel, f.Abreise) != Unsicherheit.Krieg; p.Schritt(() => GM("Gaeste", f, kas));
                    p.P("GeldStiftung 133 Gäste nur, wenn Geld fehlt", $"Leiter {w}, Konto {stand}, Lücke {luecke}", soll, unten.Count > 0); Z($"133 {soll}");
                }
                unten.Clear(); g.Weg(f);
            }
            int tn = 0;
            foreach (var w in g.frei.Skip(60).Take(20))
            {
                var t = k.Fahrten.Plane(new Fahrtplan("expeditionen", Fahrtart.Tour, touren[tn % touren.Count], g.Route(touren[tn % touren.Count]), w, new[] { w }, ab.AddDays(tn++), 7)).Fahrt; if (t is null) continue;
                var kt = GM("Kasse", t.Nr); if (kt is not null) { g.Konto(w, -100000); int luecke = (int)GM("Luecke", t, kt)!; gaeste.Clear(); var gq = g.frei[100]; gaeste.Add(gq); g.Konto(gq, 5_000_000); p.Schritt(() => GM("Gaeste", t, kt)); p.P("GeldStiftung 133 bei einer Tour werden keine Gäste gesucht", $"Fahrt {t.Nr}, Lücke {luecke}", false, g.exp.Contains(t.Nr)); Z($"133 Tour Lücke {luecke > 0}"); }
                g.Weg(t);
            }
            gaeste.Clear(); foreach (var q in merk) gaeste.Add(q);
        });

        p.Versuch("Leiterpläne", () =>
        {
            var P = Pr.E(th, "P")!; var orgas = ((IEnumerable<int>)Pr.E(th, "_orgas")!).Where(w => k.Bestand.Lebt(w) && w != ich).Concat(g.frei.Take(40)).ToList(); int jahre = Convert.ToInt32(Pr.E(R, "LagernJahre")); int n = 0, i = 0;
            var blicke = g.Berge.Where(b => g.Ex(b) && !g.Abt(b) && k.Fern.HatBlatt(g.Id(b))).ToList();
            foreach (var w in orgas)
            {
                if (n >= 45) break; var b = blicke[i++ % blicke.Count]; var id = g.Id(b); var blick = Pr.M(P, "Berg", id)!; var route = (string)g.M("Vereinsroute", blick, false, Enum.ToObject(Typ("Foerderziel"), 0))!; if (route.Length == 0) continue; int tage = k.Planung.Bergtage(id, route);
                var frei = (DateOnly?)g.M("Freier", w, id, 6, tage, null); var arten = ((IEnumerable<Expeditionsart>)g.M("Arten", w, id)!).ToList();
                (int? Nr, Expeditionsart? Art, bool Ja) Lauf(int konto)
                {
                    g.Konto(w, konto); var vor = k.Fahrten.Von(w).Select(f => f.Nr).ToHashSet(); bool ja = false; p.Schritt(() => ja = (bool)g.M("GrosserPlan", w, blick, false)!);
                    var neu = k.Fahrten.Alle.Where(f => f.Leiter == w && !vor.Contains(f.Nr) && f.Stand == Fahrtstand.Geplant).ToList(); Expeditionsart? art = null;
                    if (neu.Count > 0 && g.exp.Contains(neu[0].Nr)) art = ((Aufstellung)Pr.E(g.exp[neu[0].Nr]!, "Plan")!).Art; foreach (var f in neu) g.Weg(f); Leer(); return (neu.Count > 0 ? neu[0].Nr : null, art, ja);
                }
                if (frei is not { } von) { var l0 = Lauf(5_000_000); p.P("Leiter 32 ohne freien Termin kein Plan", $"{w} {id}", false, l0.Ja); Z("32 kein Termin"); continue; }
                if (von > k.Heute.AddMonths(18)) { var l0 = Lauf(5_000_000); p.P("Leiter 32 weiter als achtzehn Monate plant niemand", $"{w} {id} {von}", false, l0.Ja); Z("32 zu spät"); continue; }
                var reise = k.Zeit.Reise(w, id, von);
                var teile = arten.Select(a => (a, Plan: (Aufstellung?)g.M("Stelle", a, w, id, von, 0))).TakeWhile(q => q.Plan is not null).Select(q => (q.a, q.Plan, Anteil: k.Geld.Kosten(w, id, Fahrtart.Expedition, q.Plan!.Kletterer, von, tage, q.Plan).Summe / q.Plan.Kletterer + reise.Kosten, Wen: k.Planung.WenFragen(w, id, route, von, von.AddDays(tage + reise.TageHin + reise.TageZurueck), 60).Count)).ToList();
                var reich = Lauf(5_000_000);
                if (!teile.Any(q => q.Wen >= q.Plan!.Gebraucht - 1)) { p.P("Leiter 33 ohne genug Leute kein Plan", $"{w} {id}, " + string.Join(' ', teile.Select(q => $"{q.Wen}/{q.Plan!.Gebraucht}")), false, reich.Ja); Z("33 zu wenig Leute"); continue; }
                foreach (var t in teile) Z($"33 Leute {Math.Sign(t.Wen - (t.Plan!.Gebraucht - 1))}");
                if (!reich.Ja || reich.Art is null) continue; n++;
                var basis = teile.First(q => q.a == reich.Art); p.P("Leiter 33 geplant wird nur mit genug Leuten", $"{w} {id} {reich.Art}, {basis.Wen} von {basis.Plan!.Gebraucht}", true, basis.Wen >= basis.Plan.Gebraucht - 1);
                int spar = 12 * jahre * Math.Max(0, k.Geld.Ueberschuss(w));
                var stw = Stand(w); var uk = Pr.E(stw, "UnterhaltKinder")!; foreach (bool klein in new[] { false, true }) {
                int ziel0 = 100000; if (klein) { Pr.S(stw, "UnterhaltKinder", Convert.ChangeType(0, uk.GetType())); int u0 = k.Geld.Ueberschuss(w); Pr.S(stw, "UnterhaltKinder", Convert.ChangeType(1, uk.GetType())); int je1 = u0 - k.Geld.Ueberschuss(w); if (u0 <= 0 || je1 <= 0) { Pr.S(stw, "UnterhaltKinder", uk); continue; } ziel0 = u0 / je1; }
                Pr.S(stw, "UnterhaltKinder", Convert.ChangeType(ziel0, uk.GetType()));
                int Anteil() { var rr = k.Zeit.Reise(w, id, von); return k.Geld.Kosten(w, id, Fahrtart.Expedition, basis.Plan!.Kletterer, von, tage, basis.Plan).Summe / basis.Plan.Kletterer + rr.Kosten; }
                int Spar() => 12 * jahre * Math.Max(0, k.Geld.Ueberschuss(w));
                int c = basis.Anteil - spar; for (int runde = 0; runde < 4; runde++) { g.Konto(w, c); c = Anteil() - Spar(); }
                foreach (int d in new[] { -1, 0, 1 })
                {
                    g.Konto(w, c + d); int anteil = Anteil(), sp = Spar(); bool soll = k.Geld.Konto(w) + sp >= anteil; var l = Lauf(c + d); if (soll && l.Art != reich.Art) { g.Konto(w, c + d); var rr3 = k.Zeit.Reise(w, id, von); var wen3 = k.Planung.WenFragen(w, id, route, von, von.AddDays(tage + rr3.TageHin + rr3.TageZurueck), 60); var f3 = g.M("StelleAuf", w, null, id, route, von, basis.Plan, basis.Plan!.Kletterer, wen3, true, ""); p.Info($"32dbg {w} wen {wen3.Count} gebraucht {basis.Plan.Gebraucht} anlegen {(f3 is null ? "nein" : "ja")}"); if (f3 is Fahrt ff) g.Weg(ff); Leer(); }
                    p.P("Leiter 32 eine Art nur, wenn Konto und Erspartes in drei Jahren reichen", $"{w} {id} {reich.Art}, Anteil {anteil}, Spielraum {sp}, Konto {c + d}", soll, l.Art == reich.Art); Z($"32 Geld {soll} {(c + d + sp == anteil ? "genau" : "")}");
                }
                }
                Pr.S(stw, "UnterhaltKinder", uk);
            }
            p.Info($"Leiterpläne mit Erfolg {n}");
        });

        p.Versuch("Ereignisse", () =>
        {
            FragtSeiten.Fragt = true; var bez = p.T("Beziehungen"); var st = Stand(ich); int i = 0;
            foreach (int tage in new[] { 1, 2, 3, 40 })
            {
                var (f, x) = g.Fahrt(ziele[i++], k.Heute.AddDays(tage), ich, ich); if (f is null) { p.Info($"26 nicht planbar {tage}"); continue; }
                foreach (var wer in new[] { ich, g.frei[9] })
                {
                    Leer(); var m = new GeldFehlt(wer, f, 900); p.Schritt(() => GM("Melde", m));
                    bool soll = wer == ich && (f.Abreise.DayNumber - k.Heute.DayNumber) > 1; p.P("GeldEreignisse 26 gefragt wird nur der Spieler mit mehr als einem Tag Zeit", $"in {(f.Abreise.DayNumber - k.Heute.DayNumber)} Tagen, Spieler {wer == ich}", soll, k.Fragen.Offen.Any(q => q.Art == "geld/geld_fehlt")); Z("26 " + soll);
                }
                int traut = (int)GM("TrautSichKredit", ich, k.Planung.Lebenstraum(ich)?.Berg == f.Ziel)!;
                if (tage > 2) foreach (int betrag in new[] { traut - 1, traut, traut + 1 })
                {
                    Leer(); p.Schritt(() => GM("GeldFehltIhm", new GeldFehlt(ich, f, betrag))); var q = k.Fragen.Offen.LastOrDefault(q => q.Art == "geld/geld_fehlt");
                    p.P("GeldEreignisse 88 die Bank wird nur vorgeschlagen, wenn er sich so viel traut", $"traut {traut}, Betrag {betrag}", traut >= betrag ? 0 : 1, q?.Vorschlag); Z("88 " + (traut >= betrag));
                }
                var nein = Typ("Stiftungsnein"); var stiftung = (string)Pr.E(((IEnumerable)Pr.E(GR, "Geber")!).Cast<object>().First(q => (string)Pr.E(q, "Art")! == "stiftung"), "Id")!;
                foreach (int betrag in new[] { 0, 1, 500 })
                {
                    var tb = (IList)Pr.E(bez, "_tagebuch")!; tb.Clear(); p.Schritt(() => GM("StiftungSagt", new StiftungEntschieden(f.Nr, stiftung, betrag, Stiftungsnein.Keins), f));
                    var texte = string.Join(" ", k.Beziehungen.Tagebuch.Select(z => z.Text.Schluessel + " " + string.Join(' ', z.Text.Werte.Select(v => v.ToString()))));
                    p.P("GeldEreignisse 102 ja nur mit Betrag", $"Betrag {betrag}", betrag > 0, texte.Contains("er_stiftung_ja", StringComparison.Ordinal)); p.P("GeldEreignisse 102 ohne Betrag steht ein Nein im Tagebuch", $"Betrag {betrag}", betrag <= 0, texte.Contains("er_stiftung_nein_zuwenig", StringComparison.Ordinal)); Z("102 " + (betrag > 0)); if (betrag == 0) p.Info("102 " + texte);
                }
                g.Weg(f); Leer();
            }
            // 63 Sorgen
            var allein = !k.Beziehungen.HatPartner(ich); var fremde = p.Alle.Where(w => k.Bestand.Lebt(w) && !k.Beziehungen.HatPartner(w) && k.Bestand.Alter(w) is > 20 and < 40 && w != ich).ToList();
            p.Info($"63 Spieler Familie {GM("HatFamilie", ich)}, Alter {k.Bestand.Alter(ich)}");
            foreach (bool paar in new[] { false, true })
            {
                if (paar && !(bool)GM("HatFamilie", ich)!) Pr.M(bez, "WirdPaar", fremde[0]);
                bool fam = (bool)GM("HatFamilie", ich)!; var uk = Pr.E(st, "UnterhaltKinder")!;
                foreach (int u in new[] { 0, 30 })
                    foreach (int her in new[] { 364, 365, 366 })
                    {
                        Pr.S(st, "UnterhaltKinder", Convert.ChangeType(u, uk.GetType())); g.Konto(ich, 1_000_000);
                        double bleibt = (double)geld.GetType().GetMethods(BindingFlags.NonPublic | BindingFlags.Instance).First(m => m.Name == "Ueberschuss" && m.GetParameters().Length == 2).Invoke(geld, new[] { (object)ich, st })!;
                        int grenze = (int)Math.Ceiling(-12 * bleibt);
                        foreach (int konto in new[] { grenze - 1, grenze, grenze + 1, 0 })
                        {
                            Leer(); g.Konto(ich, konto); Pr.S(geld, "_arbeitAm", 0); Pr.S(geld, "_sorgeAm", k.Heute.DayNumber - her);
                            var rat = k.Geld.Rat(ich); if (rat is not null && rat.Grund == Berufsgrund.GeldReichtNicht) { Z("63 erst die Stelle"); continue; }
                            bool soll = fam && her >= 365 && bleibt < 0 && k.Geld.Konto(ich) + 12 * bleibt < 0; p.Schritt(() => GM("SorgenDesSpielers", ich, st));
                            p.P("GeldEreignisse 63 Sorgen nur mit Familie, im Minus, höchstens einmal im Jahr", $"Familie {fam}, bleibt {bleibt:0}, Konto {konto}, letzte Sorge vor {her}", soll, k.Fragen.Offen.Any(q => q.Art == "geld/geldsorgen")); Z($"63 {soll} Familie {fam}");
                        }
                    }
                Pr.S(st, "UnterhaltKinder", uk);
            }
            var ohne = p.Alle.Where(w => { try { if (!k.Bestand.Lebt(w) || Stand(w) is null || (bool)GM("HatFamilie", w)! || k.Bestand.Alter(w) <= 25) return false; g.Konto(w, -5_000_000); var rt = k.Geld.Rat(w); return rt is null || rt.Grund != Berufsgrund.GeldReichtNicht; } catch { return false; } }).Take(25).ToList();
            foreach (int wer in ohne.Append(ich))
            {
                var sw = Stand(wer); Leer(); Pr.S(geld, "_arbeitAm", 0); Pr.S(geld, "_sorgeAm", 0); g.Konto(wer, -5_000_000);
                var rat = k.Geld.Rat(wer); double bl = (double)geld.GetType().GetMethods(BindingFlags.NonPublic | BindingFlags.Instance).First(m => m.Name == "Ueberschuss" && m.GetParameters().Length == 2).Invoke(geld, new[] { (object)wer, sw })!;
                if (rat is not null && rat.Grund == Berufsgrund.GeldReichtNicht) { Z("63 erst die Stelle"); continue; }
                bool fam = (bool)GM("HatFamilie", wer)!; p.Schritt(() => GM("SorgenDesSpielers", wer, sw)); int a1 = k.Fragen.Offen.Count(q => q.Art == "geld/geldsorgen");
                p.P("GeldEreignisse 63 ohne Familie keine Geldsorgen", $"Person {wer}, Familie {fam}, bleibt {bl:0}", fam && bl < 0 ? 1 : 0, a1); Z("63 Familie " + fam);
                Pr.S(geld, "_sorgeAm", 0); p.Schritt(() => GM("SorgenDesSpielers", wer, sw)); p.P("GeldEreignisse 63 keine zweite Frage, solange eine offen ist", $"Person {wer}", a1, k.Fragen.Offen.Count(q => q.Art == "geld/geldsorgen"));
            }
            Leer(); FragtSeiten.Fragt = false;
        });
        foreach (var e in antw.OrderBy(e => e.Key)) p.Info($"{e.Key}: {e.Value}");
        p.Ende();
    }
}
