using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3, Geld: Rest der Haushaltsgrenzen
    public static void Grenze8(int saat)
    {
        const BindingFlags F = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        int ok = 0, nein = 0;
        void P(string stelle, string fall, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{stelle}\t{fall}\tsoll {soll}\tist {ist}"); }
        FragtSeiten.Fragt = false; var w = Welt.Neu(saat, 400); w.K.Weiter(1500); var k = w.K; int ich = w.Ich;
        var geld = Thema(k, "Geld"); var R = Feld(geld, "R"); var gt = geld.GetType();
        object? M(object o, string n, params object?[] a) => o.GetType().GetMethods(F).First(m => m.Name == n && m.GetParameters().Length == a.Length && m.GetParameters().Select((p, i) => a[i] is null || (Nullable.GetUnderlyingType(p.ParameterType) ?? p.ParameterType).IsInstanceOfType(a[i])).All(x => x)).Invoke(o, a);
        void Schritt(Action a) => k.Verteiler.Schritt(a);
        void Versuch(string name, Action a) { try { a(); } catch (Exception x) { var e = x; while (e.InnerException is not null) e = e.InnerException; Console.WriteLine($"TESTFEHLER\t{name}: {e.Message} {e.StackTrace?.Split('\n')[0]}"); } }
        object G(int n) => StandVon(k, n);
        void Reich(int n, int m) { var g = G(n); Setze(g, "Seit", k.Heute); Setze(g, "Stand", m); Setze(g, "Summe", 0); }
        var kreditArt = gt.Assembly.GetTypes().First(t => t.Name == "Kredit" && t.Namespace!.Contains("Geld"));
        object Kredit(int betrag, int jahre, int rate, DateOnly seit) { var kr = Activator.CreateInstance(kreditArt, true)!; Setze(kr, "Betrag", betrag); Setze(kr, "Jahre", jahre); Setze(kr, "Rate", rate); Setze(kr, "Seit", seit); return kr; }
        IList Kredite(int n) => (IList)Feld(G(n), "Kredite");
        var frei = k.Bestand.Lebende.Select(p => p.Nummer).Where(x => x != ich && k.Bestand.Alter(x) is > 22 and < 60).ToList();
        var single = frei.Where(x => !k.Beziehungen.HatPartner(x) && k.Beziehungen.Kinder(x) == 0 && !k.Fahrten.Von(x).Any()).ToList();

        Versuch("Blank-Termin Handler", () =>
        {
            var tun = (IDictionary)Feld(k.Vormerkliste, "_tun"); var e = tun["geld/leer"]!; var a = (Action<Vormerkung>)e.GetType().GetField("Item2")!.GetValue(e)!;
            int meldungen = 0; k.Verteiler.Hoere<GeldAus>("probe", m => meldungen++);
            int n = single[0];
            foreach (var (konto, schuld, soll) in new[] { (1, false, 0), (0, false, 1), (-1, false, 1), (0, true, 0) })
            { Kredite(n).Clear(); Reich(n, konto); Setze(G(n), "SchuldenSeit", schuld ? k.Heute : null!); meldungen = 0; Schritt(() => a(new Vormerkung(0, k.Heute, "geld/leer", n, 0, "", false))); P("GeldKonto 16 Termin blank", $"Konto {konto}, schon Schulden {(schuld ? "ja" : "nein")}", soll, Math.Min(meldungen, 1)); }
        });

        Versuch("Wohnkosten", () =>
        {
            var g = G(single[1]); Setze(g, "Wohnung", Wohnung.Klein);
            foreach (var eigen in new[] { 0, 1 }) { Setze(g, "Eigen", eigen); var soll = Convert.ToDouble(M(R, eigen > 0 ? "Instandhaltung" : "Miete", Wohnung.Klein)) * 2.0; P("GeldHaushalt 39 Miete oder Instandhaltung", $"Eigen {eigen}", soll, (double)M(geld, "Wohnkosten", g, 2.0)!); }
        });

        Versuch("Mieten", () =>
        {
            var viele = frei.Where(x => k.Beziehungen.Kinder(x) >= 1).ToList(); Console.WriteLine($"info\tmit Kindern {viele.Count}, davon drei oder mehr {viele.Count(x => k.Beziehungen.Kinder(x) >= 3)}");
            foreach (var x in new[] { viele.FirstOrDefault(y => k.Beziehungen.Kinder(y) is 1 or 2), viele.FirstOrDefault(y => k.Beziehungen.Kinder(y) >= 3) })
            {
                if (x == 0) continue; var mind = (Wohnung)M(R, "Mindestens", k.Beziehungen.Kinder(x))!;
                Reich(x, 100000); Setze(G(x), "Wohnung", Wohnung.Haus); Setze(G(x), "Eigen", 1);
                P("GeldHaushalt 145 Platz für Kinder", $"{k.Beziehungen.Kinder(x)} Kinder, eine Stufe unter {mind}", false, k.Geld.MieteWohnung(x, mind - 1));
                P("GeldHaushalt 145 Platz für Kinder", $"{k.Beziehungen.Kinder(x)} Kinder, genau {mind}", true, k.Geld.MieteWohnung(x, mind));
                P("GeldHaushalt 149 Eigentum wird beim Mieten verkauft", "Eigen danach", 0, (int)Feld(G(x), "Eigen"));
                Setze(G(x), "Wohnung", Wohnung.Haus); Setze(G(x), "Eigen", 0); P("GeldHaushalt 145 kein Zelt mit Kindern", "Camping", false, k.Geld.MieteWohnung(x, Wohnung.Camping));
            }
            var z = single[2]; Reich(z, 100000); Setze(G(z), "Wohnung", Wohnung.Klein); Setze(G(z), "Eigen", 1);
            P("GeldHaushalt 145 dieselbe Wohnung, aber gekauft", "Klein gekauft, Klein mieten", true, k.Geld.MieteWohnung(z, Wohnung.Klein));
        });

        Versuch("Sparen unterwegs", () =>
        {
            var sp = gt.GetMethod("SpartUnterwegs", F)!; var f = k.Fahrten.Alle.First(); var alt = f.Abreise;
            int n = single[3]; var geb = (DateOnly)k.Bestand[n].Kletterer.GetType().GetProperty("Geburtstag")!.GetValue(k.Bestand[n].Kletterer)!;
            foreach (var (tage, jahreMinus, soll) in new[] { (6, 30 * 365, false), (7, 30 * 365, true), (60, 30 * 365, true), (60, 18 * 365 - 10, false) })
            { Setze(k.Bestand[n].Kletterer, "Geburtstag", k.Heute.AddDays(-jahreMinus)); Setze(f, "Abreise", k.Heute.AddDays(-tage)); Reich(n, 10000); Schritt(() => sp.Invoke(geld, new object[] { n, G(n), f })); P("GeldHaushalt 116 Essen unterwegs", $"{tage} Tage weg, Alter {k.Bestand.Alter(n)}", soll, k.Geld.Konto(n) > 10000); }
            Setze(k.Bestand[n].Kletterer, "Geburtstag", geb); Setze(f, "Abreise", alt);
        });

        Versuch("Trennen, Kredit des Partners", () =>
        {
            var tr = gt.GetMethod("Trennen", F)!; int a = single[4], b = single[5]; var merk = (IDictionary)Feld(k.Vormerkliste, "_nachNr");
            foreach (var (tage, soll) in new[] { (-1, 0), (0, 0), (1, 1) })
            {
                Kredite(a).Clear(); Kredite(b).Clear(); var ende = k.Heute.AddDays(tage); Kredite(b).Add(Kredit(1000, 5, 20, ende.AddYears(-5)));
                int Vor() => merk.Values.Cast<Vormerkung>().Count(v => v.Art == "geld/kredit" && v.Wer == a && v.Tag == ende);
                int vorher = Vor(); Schritt(() => tr.Invoke(geld, new object[] { a, b })); P("GeldHaushalt 290 Kredit des Partners vorgemerkt", $"läuft aus heute{tage:+0;-0;+0}", soll, Vor() - vorher);
            }
            Kredite(a).Clear(); Kredite(b).Clear();
        });

        Versuch("Kredit mit Betrag 0", () =>
        {
            int n = single[6]; Kredite(n).Clear(); Kredite(n).Add(Kredit(0, 5, 0, k.Heute));
            var ohne = 0; try { M(geld, "BesitzTeil", n, G(n), 5); } catch { ohne = 1; } P("GeldKredit 38 Kredit mit Betrag 0", "kein Teilen durch null", 0, ohne); Kredite(n).Clear();
        });

        Versuch("Sich trauen", () =>
        {
            var stufe = gt.Assembly.GetTypes().First(t => t.Name == "Geldstufe"); int kredit = Convert.ToInt32(Enum.Parse(stufe, "Kredit")); int unter = 0, genau = 0, drueber = 0, f = 0;
            foreach (var x in frei)
                foreach (var traum in new[] { false, true })
                {
                    int gg = Convert.ToInt32((object)k.Beziehungen.GeldGrenze(x, traum)); var a = k.Geld.Kreditrahmen(x).FirstOrDefault(q => q.Jahre == 5);
                    int voll = a is null ? 0 : (int)(a.Hoechstens * (double)M(R, "TrautSich", k.Bestand[x].Kletterer, traum)!);
                    int soll = gg < kredit ? 0 : voll; if (gg < kredit) unter++; else if (gg == kredit) genau++; else drueber++;
                    if (k.Geld.TrautSichKredit(x, traum) != soll) f++;
                }
            P("GeldKredit 52 Kredit nur wenn die Grenze es erlaubt", $"darunter {unter}, genau {genau}, darüber {drueber}", 0, f);
        });

        Versuch("Monat des Spielers", () =>
        {
            var l = (IList)Feld(geld, "_buchungen"); var bt = l.GetType().GetGenericArguments()[0]; var sm = gt.GetMethod("SpielerMonat", F)!;
            foreach (var (tage, bleibt) in new[] { (-1, false), (0, true), (1, true) })
            {
                l.Clear(); var tag = k.Heute.AddYears(-2).AddDays(tage); l.Add(Activator.CreateInstance(bt, tag, "probe", 5)); Reich(ich, 100000);
                Schritt(() => sm.Invoke(geld, new object[] { k.Heute.Year, k.Heute.Month }));
                P("GeldKonto 120 Buchungen zwei Jahre", $"vor 2 Jahren{tage:+0;-0;+0} Tage", bleibt, l.Cast<object>().Any(o => (string)o.GetType().GetProperty("Was")!.GetValue(o)! == "probe"));
            }
        });
        Console.WriteLine($"info\tstimmt {ok}, Abweichung {nein}");
    }
}
