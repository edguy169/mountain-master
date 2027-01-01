using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: Spielerplanung, Einladen, Staat
    public static void Grenze13(int saat)
    {
        const BindingFlags F = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        int ok = 0, nein = 0;
        void P(string stelle, string fall, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{stelle}\t{fall}\tsoll {soll}\tist {ist}"); }
        FragtSeiten.Fragt = false; var w = Welt.Neu(saat, 500); w.K.Weiter(400); var k = w.K; int ich = w.Ich;
        object? M(object o, string n, params object?[] a) => o.GetType().GetMethods(F).First(m => m.Name == n && m.GetParameters().Length == a.Length && m.GetParameters().Select((p, i) => a[i] is null || (Nullable.GetUnderlyingType(p.ParameterType) ?? p.ParameterType).IsInstanceOfType(a[i])).All(x => x)).Invoke(o, a);
        void Schritt(Action a) => k.Verteiler.Schritt(a);
        void Versuch(string name, Action a) { try { a(); } catch (Exception x) { var e = x; while (e.InnerException is not null) e = e.InnerException; Console.WriteLine($"TESTFEHLER\t{name}: {e.Message} {e.StackTrace?.Split('\n')[0]}"); } }
        var pl = Thema(k, "Planung"); var pt = pl.GetType(); var R = Feld(pl, "R"); var ex = Thema(k, "Expeditionen"); var et = ex.GetType();
        var erw = k.Bestand.Lebende.Select(p => p.Nummer).Where(x => x != ich && k.Bestand.Alter(x) is > 25 and < 45 && !k.Fahrten.Von(x).Any() && k.Leute.KannKlettern(x)).ToList();

        Versuch("Vorschläge ab 15 und nicht in die Vergangenheit", () =>
        {
            int wer = k.Bestand.Lebende.Select(p => p.Nummer).FirstOrDefault(x => k.Planung.Vorschlaege(x).Count > 0);
            Console.WriteLine($"info\tPerson mit Vorschlägen {wer}, Anzahl {(wer == 0 ? 0 : k.Planung.Vorschlaege(wer).Count)}"); if (wer == 0) return;
            var geb = k.Bestand[wer].Kletterer; var alt = (DateOnly)geb.GetType().GetProperty("Geburtstag")!.GetValue(geb)!;
            foreach (var (tage, leer) in new[] { (-1, true), (0, false), (1, false) }) { Setze(geb, "Geburtstag", k.Heute.AddYears(-15).AddDays(-tage)); P("PlanungSpieler 65 ab 15 Jahren", $"15 Jahre{tage:+0;-0;+0} Tage", leer, k.Planung.Vorschlaege(wer).Count == 0); }
            Setze(geb, "Geburtstag", alt);
            var t = k.Planung.Vorschlaege(wer)[0];
            P("PlanungSpieler 81 nicht in die Vergangenheit", "gestern", true, k.Planung.Plane(wer, t with { Ab = k.Heute.AddDays(-1) }) is null);
        });

        Versuch("Antwortfrist", () =>
        {
            var af = pt.GetMethod("Antwortfrist", F)!; int Ant(string art, bool exp) => (int)M(R, "Antwort", Enum.Parse(R.GetType().Assembly.GetTypes().First(x => x.Name == "Vorhabenart"), art), exp, k.Heute.Year)!;
            int frist(int vorlauf, int dauer, bool exp) => (int)af.Invoke(pl, new object[] { exp ? Fahrtart.Expedition : Fahrtart.Tour, k.Heute.AddDays(vorlauf), k.Heute.AddDays(vorlauf + dauer), 0 })!;
            int we = Ant("Wochenende", false), to = Ant("Tour", false);
            foreach (var (vor, dauer, soll) in new[] { (0, 2, 0), (1, 2, 0), (we + 1, 2, we), (we, 2, we - 1), (100, 3, we), (100, 4, to), (to, 10, to - 1), (to + 1, 10, to), (100, 10, to) })
                P("PlanungSpieler 130 Frist zum Überlegen", $"Abreise in {vor} Tagen, Dauer {dauer}", Math.Max(0, soll), frist(vor, dauer, false));
        });

        Versuch("Kann der Leiter zahlen", () =>
        {
            var lh = et.GetMethod("LeiterHat", F)!; var exp = (IDictionary)Feld(ex, "_exp");
            var f = k.Fahrten.Alle.FirstOrDefault(x => exp.Contains(x.Nr) && (string)Feld(exp[x.Nr]!, "Geber") == "" && x.Leiter != ich);
            if (f is null) { Console.WriteLine("info\tkeine Expedition ohne Geber"); return; }
            var g = StandVon(k, f.Leiter); Setze(g, "Seit", k.Heute); Setze(g, "Stand", 100000); Setze(g, "Summe", 0);
            int frei = 100000 - (int)M(pl, "Zurueckgelegt", f.Leiter)!;
            foreach (var (m, soll) in new[] { (frei - 1, true), (frei, true), (frei + 1, false) }) P("Einladen 109 Leiter kann zahlen", $"{m} bei frei {frei}", soll, (bool)lh.Invoke(ex, new object[] { f, exp[f.Nr]!, m })!);
        });

        Versuch("Staatskader", () =>
        {
            var be = et.GetMethod("Beste", F)!; var leute = et.GetMethod("Leute", F)!;
            foreach (var land in new[] { "Polen", "Sowjetunion", "Tschechoslowakei" })
            {
                var alle = ((int[])be.Invoke(ex, new object[] { land })!); if (alle.Length == 0) continue; int n = alle[0]; var geb = k.Bestand[n].Kletterer; var alt = (DateOnly)geb.GetType().GetProperty("Geburtstag")!.GetValue(geb)!;
                foreach (var (tage, soll) in new[] { (-1, false), (0, true) }) { Setze(geb, "Geburtstag", k.Heute.AddYears(-18).AddDays(-tage)); P("Staat 56 Beste erst ab 18", $"18 Jahre{tage:+0;-0;+0} Tage ({land})", soll, ((int[])be.Invoke(ex, new object[] { land })!).Contains(n)); }
                Setze(geb, "Geburtstag", alt); break;
            }
        });
        Console.WriteLine($"info\tstimmt {ok}, Abweichung {nein}");
    }
}
