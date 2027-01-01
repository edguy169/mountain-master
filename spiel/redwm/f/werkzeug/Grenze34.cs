using System.Collections;
using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Expeditionen;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: Geld, dazu die Leiterstellen
    public static void Grenze34(int saat)
    {
        FragtSeiten.Fragt = false; var p = new Pr(saat, int.Parse(Environment.GetEnvironmentVariable("WOCHEN") ?? "2400"), 700); var g = new G(p); var k = g.k; var th = g.th; var R = g.R; int ich = k.Spieler;
        var geld = g.geld; var GR = Pr.E(geld, "R")!; var bez = p.T("Leute"); var antw = new Dictionary<string, int>(); void Z(string s) => antw[s] = antw.GetValueOrDefault(s) + 1;
        var asm = geld.GetType().Assembly;
        string B(string n) => (string)asm.GetTypes().First(t => t.Name == "Berufe" && t.Namespace!.EndsWith("Geld")).GetField(n, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!;
        object Stand(int w) => StandVon(k, w);
        object? GM(string n, params object?[] a) => Pr.M(geld, n, a);
        var ziele = g.Berge.Where(b => g.Ex(b) && !g.Abt(b) && k.Fern.HatBlatt(g.Id(b))).Select(g.Id).ToList();
        var leute = p.Alle.Where(w => { try { return k.Bestand.Lebt(w) && Stand(w) is not null; } catch { return false; } }).ToList();
        var ab = new DateOnly(k.Heute.Year + 1, 4, 10);
        p.Info($"Leute mit Geldstand {leute.Count}, Spieler lebt {k.SpielerLebt}, Alter {k.Bestand.Alter(ich)}");

        p.Versuch("Berufsrat", () =>
        {
            int monate = k.Regeln.Daten["bedeutung_des_kletterns"].GetProperty("profi_werden").GetProperty("zurueck_in_den_job_wenn_geld_reicht_unter_monaten").GetInt32();
            var erwachsene = leute.Where(w => k.Bestand.Alter(w) is >= 18 and <= 65 && ((string)Pr.E(Stand(w), "Wartet")!).Length == 0).ToList();
            foreach (var (w, i) in erwachsene.Where((w, i) => i % 3 == 0).Select((w, i) => (w, i)).Take(160))
            {
                var st = Stand(w); var alt = (string)Pr.E(st, "Beruf")!; var pj = Pr.E(st, "ProfiJahre")!; var uk = Pr.E(st, "UnterhaltKinder")!; var wichtig = k.Planung.Bedeutung(w);
                // 65 Profi oder arbeitslos
                Pr.S(st, "Beruf", B(i % 2 == 0 ? "Profi" : "Arbeitslos")); string bb = k.Geld.Beruf(w);
                if (bb == B("Profi") || bb == B("Arbeitslos"))
                {
                    var art = wichtig == Bedeutung.Lebensinhalt ? "Sparsam" : "Normal"; var lt = asm.GetTypes().First(t => t.Name == "Lebensart");
                    double kosten = (double)GM("Kosten", w, st, Enum.Parse(lt, art))!, ein = bb == B("Profi") ? (double)GM("KlettergeldImMonat", w)! + Convert.ToDouble(Pr.E(st, "KletterNeu")) / 12.0 : 0;
                    double schwelle = kosten * monate - 6 * ein;
                    foreach (int konto in new[] { (int)Math.Floor(schwelle) - 1, (int)Math.Floor(schwelle), (int)Math.Ceiling(schwelle), (int)Math.Ceiling(schwelle) + 1, 0, -1 }.Distinct())
                    {
                        g.Konto(w, konto); bool soll = k.Geld.Konto(w) + 6 * ein < kosten * monate; var rat = k.Geld.Rat(w);
                        p.P("GeldJahresfrage 65 zurück in den Job, wenn das Geld nicht reicht", $"Person {w}, {bb}, Konto {konto}, Schwelle {schwelle:0.##}", soll, rat is not null); Z("65 " + soll);
                    }
                }
                // 73 Bergführer mit Familie
                Pr.S(st, "Beruf", B("Fabrik")); Pr.S(st, "ProfiJahre", Convert.ChangeType(0, pj.GetType())); string land = (string)GM("Land", w)!;
                if (k.Geld.Beruf(w) == B("Fabrik") && GM("DarfBeruf", w, B("Bergfuehrer"))!.ToString() == "Keins")
                {
                    var spar = Enum.Parse(asm.GetTypes().First(t => t.Name == "Lebensart"), "Sparsam");
                    double fuehrer = (double)Pr.M(GR, "Durchschnittslohn", B("Bergfuehrer"), land, k.Heute.Year, k.Ruhm.Lebenswerk(w))!;
                    bool fam = (bool)GM("HatFamilie", w)!; double pl = (double)GM("Partnerlohn", w)!;
                    Pr.S(st, "UnterhaltKinder", Convert.ChangeType(0, uk.GetType())); double k0 = (double)GM("Kosten", w, st, spar)!; Pr.S(st, "UnterhaltKinder", Convert.ChangeType(1, uk.GetType())); double einheit = (double)GM("Kosten", w, st, spar)! - k0;
                    int kipp = einheit > 0 ? Math.Max(0, (int)Math.Floor((fuehrer + pl - k0) / einheit)) : 0;
                    foreach (int u in new[] { 0, kipp, kipp + 1, 500 }.Distinct())
                    {
                        Pr.S(st, "UnterhaltKinder", Convert.ChangeType(u, uk.GetType())); double ko = (double)GM("Kosten", w, st, spar)!; bool reicht = !fam || fuehrer + pl >= ko;
                        bool soll = reicht && (wichtig == Bedeutung.Lebensinhalt || fuehrer >= (double)GM("Grundlohn", w, st)!);
                        var rat = k.Geld.Rat(w); p.P("GeldJahresfrage 73 Bergführer mit Familie nur, wenn es zum Leben reicht", $"Person {w}, Familie {fam}, Führerlohn {fuehrer:0}, Partner {pl:0}, Kosten {ko:0}", soll, rat is not null && rat.Grund.ToString() == "Bergfuehrer"); Z($"73 {soll} Familie {fam}");
                    }
                }
                // 133 bis 142
                foreach (var beruf in new[] { B("Fabrik"), B("Ski"), B("Bergfuehrer"), B("Arzt"), B("Student"), B("Bau"), B("Hilfsarbeit") })
                    foreach (bool zeit in new[] { false, true })
                        foreach (int u in new[] { 0, 3, 500 })
                        {
                            Pr.S(st, "Beruf", beruf); Pr.S(st, "UnterhaltKinder", Convert.ChangeType(u, uk.GetType())); var b0 = k.Geld.Beruf(w); string land2 = (string)GM("Land", w)!;
                            double Lohn(string x) => (double)Pr.M(GR, "Durchschnittslohn", x, land2, k.Heute.Year, k.Ruhm.Lebenswerk(w))!;
                            bool Darf(string x) => GM("DarfBeruf", w, x)!.ToString() == "Keins";
                            var berufe = asm.GetTypes().First(t => t.Name == "Berufe" && t.Namespace!.EndsWith("Geld"));
                            bool Bm(string n, string x) => (bool)Pr.M(berufe, n, x)!; object Sm(string n, string x) => berufe.GetMethod(n, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(null, new object[] { x })!;
                            bool soll; string? neu = null; string zweig;
                            if (wichtig == Bedeutung.Hobby || w == ich || (bool)Sm("OhneDienst", b0) || b0 == B("Student") || k.Bestand.Alter(w) < 18) { soll = false; zweig = "133 nie"; }
                            else
                            {
                                var ohne = ((IEnumerable<string>)(berufe.Assembly.GetTypes().SelectMany(t => t.GetFields(BindingFlags.NonPublic | BindingFlags.Static)).First(f => f.Name == "OhneVoraussetzung").GetValue(null)!));
                                if (!zeit) { var x = ohne.Append(B("Bergfuehrer")).Where(Darf).MaxBy(Lohn); neu = x is not null && Lohn(x) > (double)GM("Grundlohn", w, st)! ? x : null; zweig = "137 " + (neu is null ? "nichts Besseres" : "besser"); }
                                else if (b0 == B("Bergfuehrer")) { neu = null; zweig = "140 ist Führer"; }
                                else if (Darf(B("Bergfuehrer"))) { neu = B("Bergfuehrer"); zweig = "140 wird Führer"; }
                                else { neu = (bool)Sm("Saison", b0) || Convert.ToInt32(Sm("Teilzeittage", b0)) > 0 ? null : new[] { B("Ski"), B("Wald"), B("Bau"), B("Teilzeit11") }.FirstOrDefault(Darf); zweig = "140 " + (neu is null ? "keine Saison" : "Saison"); }
                                soll = neu is not null && neu != b0 && !((bool)GM("HatFamilie", w)! && Lohn(neu) + (double)GM("Partnerlohn", w)! < (double)GM("Kosten", w, st, Enum.Parse(asm.GetTypes().First(t => t.Name == "Lebensart"), "Sparsam"))!);
                            }
                            bool ist = k.Geld.BerufVerbautTour(w, zeit);
                            p.P("GeldJahresfrage 133 bis 142 neuer Beruf nur, wenn erlaubt und es mit Familie noch reicht", $"Person {w}, {b0}, fehlt Zeit {zeit}, Unterhalt {u}", soll + (soll ? " " + neu : ""), ist + (ist ? " " + k.Geld.Beruf(w) : "")); Z($"{zweig} {soll}");
                        }
                Pr.S(st, "Beruf", alt); Pr.S(st, "ProfiJahre", pj); Pr.S(st, "UnterhaltKinder", uk);
            }
        });

        p.Versuch("Kaufen und Rüsten", () =>
        {
            int i = 0;
            foreach (var w in leute.Where((w, j) => j % 5 == 0).Take(80))
            {
                var st = Stand(w); var angebote = k.Geld.Markt(w).ToList(); var best = ((IEnumerable<object>)((IEnumerable)Pr.M(GR, "Bestellbar", k.Heute.Year, true)!).Cast<object>()).Concat(((IEnumerable)Pr.M(GR, "Bestellbar", k.Heute.Year, false)!).Cast<object>()).ToList();
                var wahl = angebote.Where((a, j) => j % 4 == i % 4).Take(4).Cast<object>().Concat(best.Where((a, j) => j % 7 == i % 7).Take(3)).ToList(); i++;
                var sachen = (IList)Pr.E(st, "Sachen")!;
                foreach (var a0 in wahl)
                    foreach (bool verk in new[] { false, true })
                    {
                        var a = (dynamic)a0; int zus = (int)Pr.E(a0, "Zusammen")!, tage = (int)Pr.E(a0, "Tage")!; string teil = (string)Pr.E(a0, "Teil")!, modell = (string)Pr.E(a0, "Modell")!;
                        var alt = GM("Bestes", st, teil); int altes = verk && alt is not null ? (int)GM("Verkaufswert", alt)! : 0;
                        foreach (int konto in new[] { zus - altes - 1, zus - altes, zus - altes + 1 })
                        {
                            var kopie = sachen.Cast<object>().ToList(); g.Konto(w, konto); int vor = k.Geld.Konto(w); bool soll = vor + altes >= zus; int n0 = sachen.Count;
                            foreach (var v in k.Vormerkliste.Fuer(w).Where(v => v.Art == "geld/paket").ToList()) k.Vormerkliste.Streiche(v.Nr);
                            bool ist = (bool)Pr.M(geld, "Kaufe", w, a0, verk)!;
                            p.P("GeldAusruestung 84 bis 88 gekauft wird nur mit genug Geld", $"Person {w}, {modell}, Konto {konto}, Preis {zus}, Verkauf {altes}", soll, ist); Z("84 " + soll + (tage > 0 ? " bestellt" : " sofort"));
                            if (ist)
                            {
                                bool paket = k.Vormerkliste.Fuer(w).Any(v => v.Art == "geld/paket" && v.Tag == k.Heute.AddDays(tage));
                                p.P("GeldAusruestung 84 Bestelltes kommt später, sonst gleich", $"Person {w}, {modell}, Tage {tage}", tage > 0, paket); 
                                p.P("GeldAusruestung 88 das alte wird nur verkauft, wenn es etwas bringt", $"Person {w}, {modell}, alt {altes}, verkaufen {verk}", konto + altes - zus, k.Geld.Konto(w)); Z("88 " + (altes > 0));
                            }
                            sachen.Clear(); foreach (var x in kopie) sachen.Add(x);
                        }
                    }
                // 176 vor der Abreise
                var ziel = ziele[i % ziele.Count]; var (f, x2) = g.Fahrt(ziel, ab.AddDays(i * 40), w, w); if (f is null || (bool)GM("ImKader", w)!) { g.Weg(f); continue; }
                var braucht = ((IEnumerable)GM("Braucht", w, f.Ziel, f.Route, f.Art)!).Cast<string>().ToList(); var alles = sachen.Cast<object>().ToList();
                var erstes = braucht.FirstOrDefault(t => !t.StartsWith("funk", StringComparison.Ordinal) && GM("Angebot", w, t, int.MaxValue, true) is not null);
                if (erstes is not null)
                {
                    sachen.Clear(); int billig = (int)Pr.E(GM("Angebot", w, erstes, int.MaxValue, true)!, "Zusammen")!;
                    foreach (int konto in new[] { -500, -1, 0, billig - 1, billig, billig + 1, 100000 })
                    {
                        sachen.Clear(); g.Konto(w, konto); p.Schritt(() => GM("Ruestet", w, st, f));
                        var hat = GM("Bestes", st, erstes) is not null; int nach = k.Geld.Konto(w);
                        p.P("GeldAusruestung 176 ohne Geld wird nichts gekauft, ab dem billigsten Preis schon", $"Person {w}, {erstes}, Konto {konto}, billigstes {billig}", konto >= billig, hat); p.P("GeldAusruestung 176 niemand gibt mehr aus, als er hat", $"Person {w}, Konto {konto} danach {nach}", true, nach >= Math.Min(0, konto)); Z("176 " + (konto >= billig));
                    }
                }
                sachen.Clear(); foreach (var y in alles) sachen.Add(y); g.Weg(f);
            }
        });

        p.Versuch("Bilder", () =>
        {
            var seiten = new[] { "nord", "ost", "sued", "west" };
            foreach (var b in g.Berge.Select(g.Id).Where((z, j) => j % 2 == 0).ToList())
                foreach (var seite in seiten)
                {
                    var bb = k.Regeln.Berge[b]; double rang = k.Fern.SeitenNachSicht(b) is { Count: 4 } sicht ? seiten.Select(s => (double)GM("Fest", "bild/" + b + "/" + s, 0, default(DateOnly))!).Order().ElementAt(sicht.ToList().IndexOf(seite)) : (double)GM("Fest", "bild/" + b + "/" + seite, 0, default(DateOnly))!;
                    if (bb.Routen >= 5) rang *= .85; else if (bb.Routen == 0) rang = Math.Min(.9999, rang * 1.05);
                    bool soll = rang < (double)Pr.M(GR, "Bilderanteil", bb, k.Heute.Year)!; p.P("GeldAusruestung 262 bis 263 welche Seiten es als Bild gibt", $"{b} {seite}, Routen {bb.Routen}", soll, k.Geld.GibtBild(b, seite)); Z($"262 {(bb.Routen >= 5 ? "viele" : bb.Routen == 0 ? "keine" : "ein paar")} {soll}");
                }
            var bild = geld.GetType().GetNestedType("Bildregeln", BindingFlags.NonPublic);
            double min = (GR is not null ? ((System.Text.Json.JsonElement)Pr.E(GR, "D")!).GetProperty("bilder").GetProperty("mindest_sympathie").GetDouble() : 0), eng = ((System.Text.Json.JsonElement)Pr.E(GR, "D")!).GetProperty("bilder").GetProperty("enge_freunde").GetDouble();
            var bzt = k.Beziehungen; int paare = 0;
            for (int i = 0; i + 1 < leute.Count && paare < 120; i += 2)
            {
                int w = leute[i], gf = leute[i + 1]; var ziel = ziele[i % ziele.Count]; var st = Stand(gf); var bilder = (ISet<string>)Pr.E(st, "Bilder")!; bool hatte = !bilder.Add(ziel + "|nord");
                if (k.Planung.Lebenstraum(gf)?.Berg == ziel || k.Planung.Ziele(gf).Any(z => z.Berg == ziel)) { if (!hatte) bilder.Remove(ziel + "|nord"); continue; }
                paare++; var kl = k.Bestand[gf]; bool nurEng = (bool)Pr.M(GR, "Hat", GM("Wer", gf), "wetteifernd")! || (bool)Pr.M(GR, "Hat", GM("Wer", gf), "egoistisch")!; double grenze = nurEng ? eng : min;
                foreach (double d in new[] { -1.0, -0.01, 0, 0.01, 1 })
                {
                    double jetzt = bzt.Sympathie(gf, w); bzt.Aendere(gf, w, 0, grenze + d - jetzt); double sym = bzt.Sympathie(gf, w);
                    var ist = k.Geld.FragtNachBild(w, gf, ziel, "nord"); p.P("GeldAusruestung 289 ein Bild gibt nur, wer einen genug mag", $"{gf} fragt {w}, Sympathie {sym:0.###}, Grenze {grenze}", sym >= grenze ? "Ja" : "MagNicht", ist.ToString()); Z($"289 eng {nurEng} {sym >= grenze}");
                }
                if (!hatte) bilder.Remove(ziel + "|nord");
            }
        });
        foreach (var e in antw.OrderBy(e => e.Key)) p.Info($"{e.Key}: {e.Value}");
        p.Ende();
    }
}
