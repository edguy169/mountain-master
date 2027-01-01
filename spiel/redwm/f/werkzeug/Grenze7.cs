using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3, Geld: Haushalt, Wohnen, Jahresfrage, Trennen, Banklohn
    public static void Grenze7(int saat)
    {
        const BindingFlags F = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        int ok = 0, nein = 0;
        void P(string stelle, string fall, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{stelle}\t{fall}\tsoll {soll}\tist {ist}"); }
        FragtSeiten.Fragt = false; var w = Welt.Neu(saat, 400); w.K.Weiter(700); var k = w.K; int ich = w.Ich;
        var geld = Thema(k, "Geld"); var R = Feld(geld, "R"); var gt = geld.GetType();
        object? M(object o, string n, params object?[] a) => o.GetType().GetMethods(F).First(m => m.Name == n && m.GetParameters().Length == a.Length && m.GetParameters().Select((p, i) => a[i] is null || (Nullable.GetUnderlyingType(p.ParameterType) ?? p.ParameterType).IsInstanceOfType(a[i])).All(x => x)).Invoke(o, a);
        void Schritt(Action a) => k.Verteiler.Schritt(a);
        void Versuch(string name, Action a) { try { a(); } catch (Exception x) { var e = x; while (e.InnerException is not null) e = e.InnerException; Console.WriteLine($"TESTFEHLER\t{name}: {e.Message} {e.StackTrace?.Split('\n')[0]}"); } }
        object G(int n) => StandVon(k, n);
        void Reich(int n, int m) { var g = G(n); Setze(g, "Seit", k.Heute); Setze(g, "Stand", m); Setze(g, "Summe", 0); }
        var kreditArt = gt.Assembly.GetTypes().First(t => t.Name == "Kredit" && t.Namespace!.Contains("Geld"));
        object Kredit(int betrag, int jahre, int rate, DateOnly seit) { var kr = Activator.CreateInstance(kreditArt, true)!; Setze(kr, "Betrag", betrag); Setze(kr, "Jahre", jahre); Setze(kr, "Rate", rate); Setze(kr, "Seit", seit); return kr; }
        IList Kredite(int n) => (IList)Feld(G(n), "Kredite");
        var frei = k.Bestand.Lebende.Select(p => p.Nummer).Where(x => x != ich && k.Bestand.Alter(x) is > 22 and < 50 && !k.Fahrten.Von(x).Any()).ToList();
        var single = frei.Where(x => !k.Beziehungen.HatPartner(x) && k.Beziehungen.Kinder(x) == 0).ToList();
        Console.WriteLine($"info\tfrei {frei.Count}, ohne Partner {single.Count}");

        Versuch("Meldung Geld alle", () =>
        {
            int meldungen = 0; k.Verteiler.Hoere<GeldAus>("probe", m => meldungen++);
            foreach (var (n, art) in new[] { (ich, "Spieler"), (single[0], "anderer") })
                foreach (var (start, ab, soll) in new[] { (100, 99, 0), (100, 100, 1), (100, 101, 1), (1, 1, 1), (0, 1, 0), (-1, 1, 0) })
                { Reich(n, start); meldungen = 0; Schritt(() => k.Geld.Muss(n, ab, Zahlgrund.Sonstiges)); P("GeldKonto 62/63 Meldung Geld alle", $"{art}: {start} minus {ab}", soll, meldungen); }
        });

        Versuch("Alpenverein Jahr", () =>
        {
            var g = G(ich); Reich(ich, 10000);
            foreach (var (jahr, kostet) in new[] { (k.Heute.Year - 1, true), (k.Heute.Year, false) })
            {
                Setze(g, "Alpenverein", false); Setze(g, "VereinBezahlt", jahr); int v = k.Geld.Konto(ich);
                Schritt(() => k.Geld.SetzeAlpenverein(ich, true)); P("GeldKredit SetzeAlpenverein Beitrag je Jahr", $"zuletzt bezahlt {(jahr == k.Heute.Year ? "dieses Jahr" : "letztes Jahr")}", kostet, k.Geld.Konto(ich) < v);
            }
        });

        Versuch("Jahresfrage", () =>
        {
            var jf = gt.GetMethod("JahresfrageHaushalt", F)!;
            void Frage(int n) => Schritt(() => jf.Invoke(geld, new[] { n, G(n) }));
            var alpen = new[] { "Deutschland", "Österreich", "Schweiz", "Italien", "Frankreich", "Slowenien" };
            var s = single.FirstOrDefault(x => (bool)M(geld, "SichertSichAb", k.Bestand[x].Kletterer)! && alpen.Contains((string)M(geld, "Land", x)!));
            if (s == 0) Console.WriteLine("info\tniemand sichert sich ab");
            else
            {
                foreach (var (konto, soll) in new[] { (499, false), (500, false), (501, true) })
                { Setze(G(s), "Alpenverein", false); Setze(G(s), "Fahrzeug", Fahrzeug.KleinesAuto); Setze(G(s), "Wohnung", Wohnung.Klein); Setze(G(s), "Eigen", 1); Reich(s, konto); Frage(s); P("GeldHaushalt 364 Verein ab 500", $"Konto {konto}", soll, (bool)Feld(G(s), "Alpenverein")); }
                var alt = (DateOnly)k.Bestand[s].Kletterer.GetType().GetProperty("Geburtstag")!.GetValue(k.Bestand[s].Kletterer)!;
                foreach (var (tage, soll) in new[] { (-1, false), (0, true) })
                { Setze(k.Bestand[s].Kletterer, "Geburtstag", k.Heute.AddYears(-18).AddDays(-tage)); Setze(G(s), "Alpenverein", false); Reich(s, 1000); Frage(s); P("GeldHaushalt 342 erst ab 18", $"18 Jahre {(tage < 0 ? "minus 1 Tag" : "genau")}", soll, (bool)Feld(G(s), "Alpenverein")); }
                Setze(k.Bestand[s].Kletterer, "Geburtstag", alt);
            }
            // Auto: ab dem Dreifachen des Preises, und nur wenn jeden Monat genug übrig bleibt
            int preis = (int)M(R, "Fahrzeugpreis", Fahrzeug.KleinesAuto)!, monat = Convert.ToInt32(M(R, "FahrzeugImMonat", Fahrzeug.KleinesAuto));
            var a = single.FirstOrDefault(x => { Setze(G(x), "Fahrzeug", Fahrzeug.Keins); Setze(G(x), "Eigen", 1); Reich(x, 3 * preis); return (double)M(geld, "Ueberschuss", x, G(x))! > monat; });
            if (a == 0) Console.WriteLine("info\tniemand hat genug übrig fürs Auto");
            else foreach (var (konto, soll) in new[] { (3 * preis - 1, false), (3 * preis, true) })
            { Setze(G(a), "Fahrzeug", Fahrzeug.Keins); Reich(a, konto); Frage(a); P("GeldHaushalt 363 Auto ab dem Dreifachen", $"Konto {konto} (Preis {preis})", soll, (Fahrzeug)Feld(G(a), "Fahrzeug") != Fahrzeug.Keins); }
            if (a != 0)
            {
                // zu wenig übrig: die Kreditrate so wählen, dass knapp mehr und knapp weniger als die Autokosten bleiben
                Kredite(a).Clear(); Kredite(a).Add(Kredit(100000, 25, 5000, k.Heute)); Reich(a, 3 * preis + 100); Setze(G(a), "Fahrzeug", Fahrzeug.Keins);
                int basis = 5000 + (int)Math.Floor((double)M(geld, "Ueberschuss", a, G(a))! - monat);
                foreach (var rate in new[] { basis, basis + 1, basis + 2 })
                { Kredite(a).Clear(); Kredite(a).Add(Kredit(100000, 25, rate, k.Heute)); Setze(G(a), "Fahrzeug", Fahrzeug.Keins); Reich(a, 3 * preis + 100); var ue = (double)M(geld, "Ueberschuss", a, G(a))!; Frage(a); P("GeldHaushalt 363 Auto nur wenn übrig", $"übrig {ue:0.##}, Auto kostet {monat} im Monat", ue > monat, (Fahrzeug)Feld(G(a), "Fahrzeug") != Fahrzeug.Keins); }
                Kredite(a).Clear();
            }
            // Umzug nur wenn das Geld für den Umzug da ist
            var z = single.FirstOrDefault(x => !(bool)M(R, "CampingGeht", (string)M(geld, "Beruf", x)!)! && (string)M(geld, "Beruf", x)! != "");
            if (z != 0)
            {
                Setze(G(z), "Eigen", 0); Setze(G(z), "Wohnung", Wohnung.Camping);
                int um = (int)M(R, "UmzugImOrt", Wohnung.Camping, (double)M(R, "Lebenskosten", (string)M(geld, "Land", z)!, k.Heute.Year)!)!;
                foreach (var (konto, soll) in new[] { (um - 1, Wohnung.Camping), (um, Wohnung.Klein) })
                { Setze(G(z), "Wohnung", Wohnung.Camping); Reich(z, konto); Frage(z); P("GeldHaushalt 357 Umzug nur mit Geld", $"Konto {konto} (Umzug {um})", soll.ToString(), Feld(G(z), "Wohnung").ToString()!); }
            }
            // Zelt: ab drei Kletterpunkten
            var camp = single.Where(x => (bool)M(R, "CampingGeht", (string)M(geld, "Beruf", x)!)! && !(bool)M(R, "Staatsland", (string)M(geld, "Land", x)!, k.Heute.Year)!).ToList();
            var gesehen = new HashSet<string>();
            foreach (var x in camp)
            {
                int pkt = (int)M(R, "Kletterpunkte", k.Bestand[x].Kletterer)!; if (pkt is not (2 or 3) || gesehen.Contains("p" + pkt)) continue;
                Setze(G(x), "Eigen", 0); Setze(G(x), "Wohnung", Wohnung.Klein); Reich(x, 300000); Setze(G(x), "Fahrzeug", Fahrzeug.KleinesAuto);
                int streber = (int)M(R, "Zahl", k.Bestand[x].Kletterer, new[] { "ehrgeizig", "wetteifernd", "stolz", "diszipliniert" })!;
                Reich(x, 1); Setze(G(x), "Wohnung", Wohnung.Klein); Reich(x, 2000); Frage(x);
                P("GeldHaushalt 353 Zelt ab 3 Kletterpunkten", $"{pkt} Punkte, wenig Geld", pkt >= 3 ? "Camping" : "Klein", Feld(G(x), "Wohnung").ToString()!); gesehen.Add("p" + pkt);
                if (pkt == 3 && streber > 0) gesehen.Add("s");
            }
            var st = camp.FirstOrDefault(x => (int)M(R, "Kletterpunkte", k.Bestand[x].Kletterer)! >= 3 && (int)M(R, "Zahl", k.Bestand[x].Kletterer, new[] { "ehrgeizig", "wetteifernd", "stolz", "diszipliniert" })! > 0);
            if (st != 0)
            {
                double land = (double)M(R, "Lebenskosten", (string)M(geld, "Land", st)!, k.Heute.Year)!;
                double grenze = 12 * (Convert.ToDouble(M(R, "Miete", Wohnung.Klein)) + Convert.ToDouble(M(R, "Leben", Lebensart.Sparsam, 1, 0))) * land;
                foreach (var (konto, soll) in new[] { ((int)Math.Floor(grenze), "Camping"), ((int)Math.Floor(grenze) + 1, "Klein") })
                { Setze(G(st), "Eigen", 0); Setze(G(st), "Wohnung", Wohnung.Camping); Reich(st, konto); Frage(st); P("GeldHaushalt 355 mit einem Jahr Geld wieder Miete", $"Konto {konto}, Grenze {grenze:0.##}", soll, Feld(G(st), "Wohnung").ToString()!); }
            }
            else Console.WriteLine("info\tkein ehrgeiziger Zeltbewohner");
        });

        Versuch("Kaufen", () =>
        {
            var x = single.FirstOrDefault(y => { Setze(G(y), "Eigen", 0); Kredite(y).Clear(); Reich(y, 10_000_000); return k.Geld.KannKaufen(y) is { } wo && (int)M(geld, "BesterKredit", y, G(y), wo)! > 100; });
            if (x == 0) { Console.WriteLine("info\tniemand mit Kredit"); return; }
            var wo = k.Geld.KannKaufen(x)!.Value; int preis = (int)M(geld, "Preis", x, wo)!; int um = (int)M(R, "UmzugImOrt", (Wohnung)Feld(G(x), "Wohnung"), (double)M(R, "Lebenskosten", (string)M(geld, "Land", x)!, k.Heute.Year)!)!;
            int kr = (int)M(geld, "BesterKredit", x, G(x), wo)!;
            foreach (var (konto, soll) in new[] { (preis - kr + um - 1, false), (preis - kr + um, true) })
            { Reich(x, konto); P("GeldKredit 101 KannKaufen", $"{wo}: Konto {konto} (Preis {preis}, Kredit {kr}, Umzug {um})", soll, k.Geld.KannKaufen(x) == wo); }
            int lohn = (int)M(geld, "LohnTeil", x, G(x), 25)!;
            Reich(x, 10_000_000); Setze(G(x), "RatenSeit", k.Heute); P("GeldHaushalt 172 kein Kredit mit offenen Raten", "Raten offen, Kredit 1", false, k.Geld.KaufeWohnung(x, wo, 1)); Setze(G(x), "RatenSeit", null!);
            Reich(x, 10_000_000); P("GeldHaushalt 172 Rate muss in den Lohn passen", $"Kredit {lohn + 1}, erlaubt {lohn}", false, k.Geld.KaufeWohnung(x, wo, lohn + 1));
            int nehmen = Math.Min(lohn, kr);
            Reich(x, preis - nehmen + um - 1); P("GeldHaushalt 174 Konto mit Kredit", "1 zu wenig", false, k.Geld.KaufeWohnung(x, wo, nehmen));
            Reich(x, preis - nehmen + um); P("GeldHaushalt 174 Konto mit Kredit", $"genau genug, Kredit {nehmen}", "True 0", $"{k.Geld.KaufeWohnung(x, wo, nehmen)} {k.Geld.Konto(x)}");
            Reich(x, 10_000_000); P("GeldHaushalt 149 Eigentum schon da", "zweiter Kauf", false, k.Geld.KaufeWohnung(x, wo, 0));
        });

        Versuch("Einkommen", () =>
        {
            foreach (var x in single.Take(40))
            {
                var g = G(x); Kredite(x).Clear(); Setze(g, "SchuldenSeit", null!); Setze(g, "GesperrtBis", default(DateOnly));
                double voll = (double)M(geld, "Einnahmen", x, g)!; double lohn = (double)M(geld, "Grundlohn", x, g)!; if (lohn < 1) continue;
                foreach (var (tage, soll) in new[] { (-1, voll), (0, voll), (1, voll - lohn) })
                { Setze(g, "GesperrtBis", k.Heute.AddDays(tage)); P("GeldHaushalt 54 gesperrt bis", $"bis heute{tage:+0;-0;+0}", Math.Round(soll, 3), Math.Round((double)M(geld, "Einnahmen", x, g)!, 3)); }
                Setze(g, "GesperrtBis", default(DateOnly)); break;
            }
            foreach (var x in single)
            {
                var g = G(x); Kredite(x).Clear(); Setze(g, "SchuldenSeit", null!);
                if (k.Planung.Bedeutung(x) == Bedeutung.Lebensinhalt) continue;
                double e = (double)M(geld, "Einnahmen", x, g)!; double ko = (double)M(geld, "Kosten", x, g, Lebensart.Normal)!; if (e - ko < 2) continue;
                foreach (var (rate, soll) in new[] { ((int)Math.Floor(e - ko), "Normal"), ((int)Math.Floor(e - ko) + 1, "Sparsam") })
                { Kredite(x).Clear(); Kredite(x).Add(Kredit(100000, 25, rate, k.Heute)); P("GeldHaushalt 65 sparsam wenn es nicht reicht", $"Einnahmen {e:0.##}, Kosten {ko:0.##}, Rate {rate}", soll, M(geld, "WieErLebt", x, g)!.ToString()!); }
                Kredite(x).Clear(); break;
            }
        });

        Versuch("Zeltpunkte", () =>
        {
            var namen = new[] { "ehrgeizig", "wetteifernd", "stolz", "diszipliniert", "häuslich", "abenteuerlustig", "bescheiden", "sparsam", "genügsam", "anspruchsvoll", "eitel", "gesellig" };
            int ab = (int)R.GetType().GetProperty("ZeltAb")!.GetValue(R)!; int n = 0, f = 0, verschieden = 0;
            var wp = R.GetType().GetMethod("Wohnpunkte")!;
            var listen = new List<string[]> { Array.Empty<string>() }; foreach (var a in namen) { listen.Add(new[] { a }); foreach (var b in namen) listen.Add(new[] { a, b }); }
            foreach (var z in listen)
                foreach (var (symp, viel) in new[] { (79.0, false), (79.99, false), (80.0, true), (81.0, true) })
                { n++; bool soll = (int)wp.Invoke(R, new object[] { z, viel, false })! >= ab; if (k.Geld.ZeltPunkte(z, symp) != soll) f++; if (viel && soll != ((int)wp.Invoke(R, new object[] { z, false, false })! >= ab)) verschieden++; }
            P("GeldHaushalt 134 Zelt mit Partner ab Sympathie 80", $"{n} Fälle, davon {verschieden} wo die 80 den Ausschlag gibt", 0, f);
        });

        Versuch("Trennen", () =>
        {
            var tr = gt.GetMethod("Trennen", F)!;
            var paar = single.Skip(5).Take(2).ToArray(); int a = paar[0], b = paar[1];
            var merk = (IDictionary)Feld(k.Vormerkliste, "_nachNr");
            foreach (var (tage, soll) in new[] { (-1, 0), (0, 0), (1, 1) })
            {
                Kredite(a).Clear(); Kredite(b).Clear(); var ende = k.Heute.AddDays(tage); Kredite(a).Add(Kredit(1000, 5, 20, ende.AddYears(-5)));
                int Vor() => merk.Values.Cast<Vormerkung>().Count(v => v.Art == "geld/kredit" && v.Wer == b && v.Tag == ende);
                int vorher = Vor(); Schritt(() => tr.Invoke(geld, new object[] { a, b })); P("GeldHaushalt 289 geteilter Kredit vorgemerkt", $"läuft aus heute{tage:+0;-0;+0}", soll, Vor() - vorher);
            }
            Kredite(a).Clear(); Kredite(b).Clear();
        });

        Versuch("Banklohn und Rettungen", () =>
        {
            var l = (IList)Feld(geld, "_buchungen"); var alt = l.Cast<object>().ToArray(); var bt = l.GetType().GetGenericArguments()[0];
            var zu = k.Ruhm.Ruhm(ich);
            double Lohn(DateOnly? tag) { l.Clear(); if (tag is { } t) l.Add(Activator.CreateInstance(bt, t, nameof(Einnahme.Lohn), 12000)); return (double)M(geld, "Banklohn", ich, G(ich))!; }
            double null_ = Lohn(null);
            foreach (var (tage, soll) in new[] { (-1, 0.0), (0, 0.0), (1, 1000.0) }) P("GeldKredit 19 Lohn der letzten zwölf Monate", $"Buchung vor 12 Monaten{tage:+0;-0;+0} Tage", soll, Math.Round(Lohn(k.Heute.AddMonths(-12).AddDays(tage)) - null_, 3));
            l.Clear(); foreach (var o in alt) l.Add(o);
            var m = (IList)Feld(G(ich), "Rettungen");
        });
        Console.WriteLine($"info\tstimmt {ok}, Abweichung {nein}");
    }
}
