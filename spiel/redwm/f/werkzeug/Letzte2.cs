using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Letzte2(int saat)
    {
        const BindingFlags F = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        int ok = 0, nein = 0;
        void P(string name, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{name}\tsoll {soll}\tist {ist}"); }
        object? Rufe(object o, string name, params object[] a) => o.GetType().GetMethods(F).First(m => m.Name == name && m.GetParameters().Length == a.Length && m.GetParameters().Select((p, i) => a[i] is null || p.ParameterType.IsInstanceOfType(a[i])).All(b => b)).Invoke(o, a);
        void Versuch(string name, Action a) { try { a(); } catch (Exception x) { var e = x; while (e.InnerException is not null) e = e.InnerException; Console.WriteLine($"TESTFEHLER\t{name}: {e.Message} {e.StackTrace?.Split('\n').FirstOrDefault()?.Trim()}"); } }
        FragtSeiten.Fragt = true; var w = Welt.Neu(saat, 250); FragtSeiten.Fragt = false; var k = w.K; int ich = w.Ich;
        var geld = Thema(k, "Geld"); var R = Feld(geld, "R");

        Versuch("Auto im Monat", () =>
        {
            Setze(StandVon(k, ich), "Stand", 100000); bool ja = false;
            foreach (var art in Enum.GetValues<Fahrzeug>().Where(a => a != Fahrzeug.Keins)) { if (!k.Geld.KaufeFahrzeug(ich, art)) continue; ja = true;
                int soll = (int)Rufe(R, "FahrzeugImMonat", art)!; var vor = k.Geld.Buchungen(ich).Count; var da = k.Heute; k.Weiter(65);
                var b = k.Geld.Buchungen(ich).Where(x => x.Tag > da && x.Was == nameof(Zahlgrund.Fahrzeug)).ToList();
                P($"{art}: je Monat {soll}, nichts doppelt ({b.Count} Buchungen)", true, b.Count >= 1 && b.All(x => x.Betrag == -soll) && b.Select(x => x.Tag.Year * 12 + x.Tag.Month).Distinct().Count() == b.Count); break; }
            if (!ja) Console.WriteLine("info\tkein Fahrzeug kaufbar");
        });

        Versuch("Figuren starten mit Ausrüstung", () =>
        {
            int leute = 0, doppelt = 0, stuecke = 0;
            foreach (var p in k.Bestand.Lebende) { var g = StandVon(k, p.Nummer); var l = ((IEnumerable)Feld(g, "Sachen")).Cast<object>().Select(s => (string)Feld(s, "Teil")).ToList(); if (l.Count == 0) continue; leute++; stuecke += l.Count; if (l.Distinct().Count() != l.Count) doppelt++; }
            P($"Anfangsausrüstung: kein Teil doppelt ({leute} Leute, {stuecke} Stücke)", 0, doppelt);
        });

        Versuch("Expedition aufstellen", () =>
        {
            var exp = Thema(k, "Expeditionen"); k.Weiter(365 * 3); int n = 0, gut = 0;
            foreach (var f in k.Fahrten.Alle.Where(x => x.Art == Fahrtart.Expedition && x.Stand == Fahrtstand.Geplant && k.Expeditionen.Von(x.Nr) is not null).ToList())
            {
                var plan = k.Expeditionen.Von(f.Nr)!; var neu = plan with { Flaschen = 7 };
                k.Verteiler.Schritt(() => Rufe(exp, "Stelle", f.Nr, neu, null!)); var a = k.Expeditionen.Von(f.Nr)!;
                k.Verteiler.Schritt(() => Rufe(exp, "Stelle", f.Nr, a, null!)); var b = k.Expeditionen.Von(f.Nr)!;
                n++; if (a.Flaschen == 7 && b.Flaschen == 7 && a.Hochtraeger.Sum() <= plan.Hochtraeger.Sum() && b.Hochtraeger.SequenceEqual(a.Hochtraeger)) gut++;
                k.Verteiler.Schritt(() => Rufe(exp, "Stelle", f.Nr, plan, null!));
            }
            P($"Aufstellung: Flaschen übernommen, Träger nicht mehr als gewünscht, zweimal gleich ({n} Expeditionen)", n, gut);
        });

        Versuch("Vorschlag und übliche Aufstellung", () =>
        {
            var exp = Thema(k, "Expeditionen"); var R2 = Feld(exp, "R"); int n = 0, gut = 0, m = 0, mgut = 0;
            foreach (var z in k.Regeln.Berge.Alle.Where(b => b.Hoehe > 6000).Select(b => b.Id).Take(20))
                foreach (var art in Enum.GetValues<Expeditionsart>())
                {
                    var plan = (Aufstellung?)Rufe(exp, "Stelle", art, ich, z, k.Heute.AddDays(100), 0); if (plan is null) continue; n++;
                    int soll = plan.Flaschen == 0 ? 0 : (int)Rufe(R2, "Flaschen", Math.Min(plan.Kletterer, (int)Prop(R2, "GipfelplaetzeBelagerung")))!;
                    bool ohne = art is not (Expeditionsart.Belagerung or Expeditionsart.Unterstuetzt);
                    if (plan.Flaschen == soll && (!ohne || plan.Flaschen == 0)) gut++;
                }
            P($"Vorschlag: Flaschen nach Teamgröße, ohne Träger keine ({n} Vorschläge)", n, gut);
            foreach (var f in k.Fahrten.Alle.Where(x => x.Art == Fahrtart.Expedition && x.Stand == Fahrtstand.Geplant && k.Expeditionen.Von(x.Nr) is not null && Ruf(Feld(k, "Leute"), "Startexpedition", x.Nr) is null).ToList())
            {
                k.Verteiler.Schritt(() => Rufe(exp, "Uebliche", f)); var p = k.Expeditionen.Von(f.Nr)!; m++;
                if (p.Kletterer == f.Leute.Count && p.Gebraucht == Math.Min(f.Leute.Count, 2) && p.Flaschen == 0 && p.Hochtraeger.Sum() == 0 && p.Posten == 0) mgut++;
            }
            P($"Übliche Aufstellung: Zahl wie Team, ohne Träger und Flaschen ({m} Expeditionen)", m, mgut);
        });

        var ruhm = Thema(k, "Ruhm");
        Versuch("Honorar", () =>
        {
            var a = Neu("Arbeit"); int wer = k.Bestand.Lebende.Select(p => p.Nummer).First(x => x != ich); Setze(a, "Wer", wer); int v = k.Geld.Konto(wer);
            k.Verteiler.Schritt(() => Rufe(ruhm, "Bezahlt", a, 345, Einnahme.Vortrag)); P("Honorar einmal gutgeschrieben", 345, k.Geld.Konto(wer) - v);
            k.Verteiler.Schritt(() => Rufe(ruhm, "Bezahlt", a, 0, Einnahme.Vortrag)); P("Honorar 0: nichts", 345, k.Geld.Konto(wer) - v);
        });

        Versuch("Buch oder Film erscheint", () =>
        {
            var V = Feld(ruhm, "V"); var stoff = (IDictionary)Feld(ruhm, "_stoff"); var buecher = (IList)Feld(ruhm, "_buecher"); int n = 0, gut = 0;
            foreach (int fahrt in stoff.Keys.Cast<int>().ToList())
            {
                var t = Rufe(ruhm, "Stoff", fahrt); if (t is null) continue; int wer = ((IEnumerable)Feld(t, "Oben")).Cast<int>().FirstOrDefault(x => x != ich && k.Bestand.Lebt(x)); if (wer == 0) continue;
                var a = Neu("Arbeit"); Setze(a, "Wer", wer); Setze(a, "Fahrt", fahrt); Setze(a, "Was", Enum.Parse(Art("Vermarktung"), "Buch"));
                double punkte = (double)Rufe(ruhm, "Punkte", wer, fahrt)!; double mal = (double)Rufe(ruhm, "MalWert", fahrt, false)!;
                int v = k.Geld.Konto(wer); int nr = k.Geld.VerkaufeDanach(wer, fahrt, punkte, Medium.Buch, mal); if (nr <= 0) continue; int vorschuss = k.Geld.Medienvertraege(wer).First(m => m.Nr == nr).Vorschuss;
                P("Verkauf: der Vorschuss kommt sofort", vorschuss, k.Geld.Konto(wer) - v);
                Setze(a, "Vertrag", nr); v = k.Geld.Konto(wer); int vorB = buecher.Count;
                k.Verteiler.Schritt(() => Rufe(ruhm, "Erscheint", a, 1000.0));
                int delta = k.Geld.Konto(wer) - v; n++;
                int soll = (int)Rufe(V, "Lesungen", vorschuss)!; var g2 = Feld(V, "G"); double hon = (double)Rufe(g2, "Vortragshonorar", (double)Rufe(ruhm, "Erzaehlwert", wer, fahrt)!)!;
                int erwartet = k.Ruhm.Ruhm(wer) >= (double)Convert.ToDouble(Prop(V, "BezahltAb")) ? (int)Math.Round(soll * hon) : 0;
                if (buecher.Count - vorB == 1 && delta == erwartet) gut++; else Console.WriteLine($"info\tBuch Fahrt {fahrt}: Bücher {buecher.Count - vorB}, Geld {delta}, erwartet {erwartet}, Lesungen {soll} je {hon}, Ruhm {k.Ruhm.Ruhm(wer):0}");
                if (n == 8) break;
            }
            P($"Erscheinen: genau ein Buch, sofort nur die Lesungen ({n} Bücher)", n, gut);
        });
        Console.WriteLine($"stimmt {ok}, Abweichung {nein}");
    }
}
