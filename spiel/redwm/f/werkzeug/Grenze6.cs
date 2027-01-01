using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3, Geld: Konto, Schulden, Raten, Kredit, Fristen im Haushalt
    public static void Grenze6(int saat)
    {
        const BindingFlags F = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        int ok = 0, nein = 0;
        void P(string stelle, string fall, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{stelle}\t{fall}\tsoll {soll}\tist {ist}"); }
        FragtSeiten.Fragt = false; var w = Welt.Neu(saat, 300); w.K.Weiter(400); var k = w.K; int ich = w.Ich;
        var geld = Thema(k, "Geld"); var R = Feld(geld, "R");
        object Ruf2(object o, string n, params object?[] a) => o.GetType().GetMethods(F).First(m => m.Name == n && m.GetParameters().Length == a.Length && m.GetParameters().Select((p, i) => a[i] is null || p.ParameterType.IsInstanceOfType(a[i])).All(x => x)).Invoke(o, a)!;
        void Schritt(Action a) => k.Verteiler.Schritt(a);
        void Versuch(string name, Action a) { try { a(); } catch (Exception x) { var e = x; while (e.InnerException is not null) e = e.InnerException; Console.WriteLine($"TESTFEHLER\t{name}: {e.Message}"); } }
        object G(int n) => StandVon(k, n);
        void Reich(int n, int m) { var g = G(n); Setze(g, "Seit", k.Heute); Setze(g, "Stand", m); Setze(g, "Summe", 0); }
        var erwachsene = k.Bestand.Lebende.Select(p => p.Nummer).Where(x => x != ich && k.Bestand.Alter(x) is > 22 and < 40 && !k.Beziehungen.HatPartner(x) && k.Beziehungen.KontoBei(x) == 0 && !k.Fahrten.Von(x).Any()).ToList();
        bool Schuld(int n) => Feld(G(n), "SchuldenSeit") is not null;

        Versuch("Buche", () =>
        {
            foreach (var (n, art) in new[] { (ich, "Spieler"), (erwachsene[0], "anderer") })
            {
                foreach (var (start, ab, konto, schuld) in new[] { (100, 99, 1, false), (100, 100, 0, false), (100, 101, -1, true), (0, 1, -1, true) })
                {
                    Reich(n, start); Setze(G(n), "SchuldenSeit", null!);
                    Schritt(() => k.Geld.Muss(n, ab, Zahlgrund.Sonstiges));
                    P("GeldKonto 62/63/72 Buche+Schulden", $"{art}: {start} minus {ab}", $"{konto} {schuld}", $"{k.Geld.Konto(n)} {Schuld(n)}");
                }
                Reich(n, -1); Schritt(() => k.Geld.Muss(n, 1, Zahlgrund.Sonstiges)); Setze(G(n), "SchuldenSeit", k.Heute.AddDays(-5));
                Schritt(() => k.Geld.Bekomme(n, 1, Einnahme.Lohn));
                P("GeldKonto 78 Schulden enden", $"{art}: -2 plus 1", "-1 True", $"{k.Geld.Konto(n)} {Schuld(n)}");
                Schritt(() => k.Geld.Bekomme(n, 1, Einnahme.Lohn));
                P("GeldKonto 78 Schulden enden", $"{art}: genau auf 0", "0 False", $"{k.Geld.Konto(n)} {Schuld(n)}");
                foreach (var (name, tat) in new (string, Action)[] { ("Zahle", () => k.Geld.Zahle(n, -1, Zahlgrund.Sonstiges)), ("Muss", () => k.Geld.Muss(n, -1, Zahlgrund.Sonstiges)), ("Bekomme", () => k.Geld.Bekomme(n, -1, Einnahme.Lohn)) })
                { bool wirft = false; try { tat(); } catch (ArgumentOutOfRangeException) { wirft = true; } P("GeldKonto 90 negativer Betrag", $"{art}: {name} -1", true, wirft); }
            }
            int bu = k.Geld.Buchungen(ich).Count; Schritt(() => k.Geld.Bekomme(ich, 0, Einnahme.Lohn)); P("GeldKonto Buche 0", "Buchungen unverändert", bu, k.Geld.Buchungen(ich).Count);
        });

        Versuch("Blank-Termin", () =>
        {
            var rechne = geld.GetType().GetMethod("Rechne", F)!; var liste = Feld(k.Vormerkliste, "_nachNr");
            int minus = 0, plus = 0, falsch = 0; var bsp = "";
            foreach (var n in erwachsene.Skip(1).Take(150))
                foreach (var start in new[] { 1000, 1, 0, -1, -1000 })
                {
                    var g = G(n); Reich(n, start); Setze(g, "SchuldenSeit", start < 0 ? k.Heute : null!); if (n % 2 == 0) { var l = (IList)Feld(g, "Kredite"); l.Clear(); var kr = Activator.CreateInstance(geld.GetType().Assembly.GetTypes().First(t => t.Name == "Kredit" && t.Namespace!.Contains("Geld")), true)!; Setze(kr, "Betrag", 1000000); Setze(kr, "Jahre", 25); Setze(kr, "Rate", 100000); Setze(kr, "Seit", k.Heute); l.Add(kr); }
                    Schritt(() => rechne.Invoke(geld, new object[] { n, g }));
                    int summe = (int)Feld(g, "Summe"); long nr = Convert.ToInt64(Feld(g, "LeerNr"));
                    bool soll = summe < 0 && start >= 0 || summe > 0 && start < 0; int? tage = null;
                    if (soll) { tage = Math.Min(36500, 1 + (int)Math.Ceiling(Math.Abs(start) / (double)Math.Abs(summe) * 30.4375)); if (summe < 0) minus++; else plus++; }
                    DateOnly? am = nr != 0 && ((IDictionary)liste).Contains(nr) ? ((Vormerkung)((IDictionary)liste)[nr]!).Tag : null;
                    // am Termin muss das Konto die Null wirklich erreicht haben, am Vortag des Vortags noch nicht
                    bool gut = soll ? am is { } d && Konto2(d) * Math.Sign(summe) >= 0 && (Math.Abs(start) < Math.Abs(summe) / 10 || Konto2(d.AddDays(-2)) * Math.Sign(summe) <= 0) : am is null;
                    int Konto2(DateOnly tag) => start + (int)(summe * ((tag.DayNumber - k.Heute.DayNumber) / Geldregeln_TageImMonat));
                    if (!gut) { falsch++; bsp = $"{n}: Stand {start} Summe {summe} Termin {am:yyyy-MM-dd}"; }
                }
            P("GeldKonto 52/53 Termin wenn das Konto die Null kreuzt", $"{erwachsene.Skip(1).Take(150).Count() * 5} Fälle (sinkend {minus}, steigend {plus}) {bsp}", 0, falsch);
        });

        Versuch("Kredit läuft aus", () =>
        {
            var tun = (IDictionary)Feld(k.Vormerkliste, "_tun");
            void Faellig(string art, int wer) { var e = tun[art]!; var a = (Action<Vormerkung>)e.GetType().GetField("Item2")!.GetValue(e)!; Schritt(() => a(new Vormerkung(0, k.Heute, art, wer, 0, "", false))); }
            var kreditArt = geld.GetType().Assembly.GetTypes().First(t => t.Name == "Kredit" && t.Namespace!.Contains("Geld"));
            int n = erwachsene[^1]; var l = (IList)Feld(G(n), "Kredite");
            foreach (var (tage, bleibt) in new[] { (-1, 0), (0, 0), (1, 1) })
            {
                l.Clear(); var kr = Activator.CreateInstance(kreditArt, true)!; Setze(kr, "Betrag", 1000); Setze(kr, "Jahre", 5); Setze(kr, "Rate", 20); Setze(kr, "Seit", k.Heute.AddYears(-5).AddDays(tage)); l.Add(kr);
                Faellig("geld/kredit", n); P("GeldHaushalt 11 Kredit läuft aus", $"Ende heute{tage:+0;-0;} Tage", bleibt, l.Count);
            }
            foreach (var (tage, kinder) in new[] { (-1, 0), (0, 0), (1, 2) })
            {
                Setze(G(n), "UnterhaltKinder", 2); Setze(G(n), "UnterhaltBis", k.Heute.AddDays(tage));
                Faellig("geld/unterhalt", n); P("GeldHaushalt 12 Unterhalt läuft aus", $"bis heute{tage:+0;-0;} Tage", kinder, (int)Feld(G(n), "UnterhaltKinder"));
            }
        });

        Versuch("Kredit", () =>
        {
            int n = ich; var l = (IList)Feld(G(n), "Kredite"); l.Clear(); Setze(G(n), "RatenSeit", null!); Reich(n, 100000);
            Alt(n, 17, 364); P("GeldKredit 45 unter 18", "17 Jahre und 364 Tage", 0, k.Geld.Kreditrahmen(n).Count);
            Alt(n, 18, 0); P("GeldKredit 45 unter 18", "am 18. Geburtstag", true, k.Geld.Kreditrahmen(n).Count > 0);
            Alt(n, 30, 0); Setze(G(n), "Eigen", 0); P("GeldKredit 46 lange Laufzeit nur mit Eigentum", "ohne Eigentum längste", 5, k.Geld.Kreditrahmen(n).Max(a => a.Jahre));
            Setze(G(n), "Eigen", 1000); P("GeldKredit 46 lange Laufzeit nur mit Eigentum", "mit Eigentum länger als 5", true, k.Geld.Kreditrahmen(n).Max(a => a.Jahre) > 5); Setze(G(n), "Eigen", 0);
            var a5 = k.Geld.Kreditrahmen(n).First(a => a.Jahre == 5);
            P("GeldKredit NimmKredit Rahmen", $"1 über {a5.Hoechstens}", false, k.Geld.NimmKredit(n, a5.Hoechstens + 1, 5));
            P("GeldKredit NimmKredit Betrag", "0", false, k.Geld.NimmKredit(n, 0, 5));
            P("GeldKredit NimmKredit Laufzeit", "7 Jahre gibt es ohne Eigentum nicht", false, k.Geld.NimmKredit(n, 1, 7));
            P("GeldKredit NimmKredit Rahmen", "genau der Rahmen", a5.Hoechstens > 0, k.Geld.NimmKredit(n, a5.Hoechstens, 5));
        });

        Versuch("Raten", () =>
        {
            var zahle = geld.GetType().GetMethod("ZahleRaten", F)!; var kreditArt = geld.GetType().Assembly.GetTypes().First(t => t.Name == "Kredit" && t.Namespace!.Contains("Geld"));
            int n = ich; var g = G(n); var l = (IList)Feld(g, "Kredite");
            object Neu2(int bezahlt) { var kr = Activator.CreateInstance(kreditArt, true)!; Setze(kr, "Betrag", 1000); Setze(kr, "Jahre", 1); Setze(kr, "Rate", 90); Setze(kr, "Seit", k.Heute); Setze(kr, "Bezahlt", bezahlt); return kr; }
            foreach (var (stand, offen, konto) in new[] { (91, 0, 1), (90, 0, 0), (89, 90, 89), (0, 90, 0) })
            {
                l.Clear(); l.Add(Neu2(0)); Setze(g, "RatenOffen", 0); Setze(g, "RatenSeit", null!); Reich(n, stand);
                Schritt(() => zahle.Invoke(geld, new object[] { n, g }));
                P("GeldKredit ZahleRaten Rate 90", $"Stand {stand}: offen/Konto", $"{offen} {konto}", $"{Feld(g, "RatenOffen")} {k.Geld.Konto(n)}");
            }
            foreach (var (vorher, rest) in new[] { (10, 1), (11, 0) })
            {
                l.Clear(); l.Add(Neu2(vorher)); Setze(g, "RatenOffen", 0); Setze(g, "RatenSeit", null!); Reich(n, 1000);
                Schritt(() => zahle.Invoke(geld, new object[] { n, g })); P("GeldKredit ZahleRaten letzte Rate", $"{vorher} von 12 bezahlt: Kredit danach noch da", rest, l.Count);
            }
            foreach (var (offen, stand, restOffen, konto) in new[] { (50, 49, 1, 0), (50, 50, 0, 0), (50, 51, 0, 1) })
            {
                l.Clear(); Setze(g, "RatenOffen", offen); Setze(g, "RatenSeit", k.Heute); Reich(n, stand);
                Schritt(() => zahle.Invoke(geld, new object[] { n, g }));
                P("GeldKredit 71 Nachzahlen", $"offen {offen}, Stand {stand}: offen/Konto/RatenSeit weg", $"{restOffen} {konto} {restOffen == 0}", $"{Feld(g, "RatenOffen")} {k.Geld.Konto(n)} {Feld(g, "RatenSeit") is null}");
            }
        });

        Versuch("Rettung", () =>
        {
            var m = geld.GetType().GetMethod("RettungenZuletzt", F)!; var g = G(erwachsene[^2]); var l = (IList)Feld(g, "Rettungen");
            int jahre = ((System.Text.Json.JsonElement)Feld(R, "D")).GetProperty("rettung").GetProperty("aufschlag_jahre").GetInt32();
            foreach (var (tage, zaehlt) in new[] { (-1, 0), (0, 0), (1, 1) }) { l.Clear(); l.Add(k.Heute.AddYears(-jahre).AddDays(tage)); P("GeldKredit 120 Rettungen zählen", $"vor {jahre} Jahren{tage:+0;-0;} Tage", zaehlt, (int)m.Invoke(geld, new object[] { g })!); }
            l.Clear();
        });

        Versuch("Alpenverein", () =>
        {
            var g = G(ich); Reich(ich, 10000); Setze(g, "Alpenverein", false); Setze(g, "VereinBezahlt", 0);
            int v = k.Geld.Konto(ich); Schritt(() => k.Geld.SetzeAlpenverein(ich, true)); bool gezahlt = k.Geld.Konto(ich) < v;
            P("GeldKredit SetzeAlpenverein", "erster Beitritt im Jahr zahlt", true, gezahlt);
            v = k.Geld.Konto(ich); Schritt(() => k.Geld.SetzeAlpenverein(ich, true)); P("GeldKredit SetzeAlpenverein", "schon Mitglied", v, k.Geld.Konto(ich));
        });
        Console.WriteLine($"info\tstimmt {ok}, Abweichung {nein}");
        void Alt(int n, int jahre, int tage) => Setze(k.Bestand[n].Kletterer, "Geburtstag", k.Heute.AddYears(-jahre).AddDays(-tage));
    }
    const double Geldregeln_TageImMonat = 30.4375;
}
