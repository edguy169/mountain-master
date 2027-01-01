using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: Raten, Pfändung, Dazugeben, Heimweg
    public static void Grenze20(int saat)
    {
        const BindingFlags F = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        int ok = 0, nein = 0;
        void P(string stelle, string fall, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{stelle}\t{fall}\tsoll {soll}\tist {ist}"); }
        FragtSeiten.Fragt = false; var w = Welt.Neu(saat, 500); w.K.Weiter(400); var k = w.K; int ich = w.Ich;
        var geld = Thema(k, "Geld"); var gt = geld.GetType(); var zeit = Thema(k, "Zeit");
        void Schritt(Action a) => k.Verteiler.Schritt(a);
        void Versuch(string name, Action a) { try { a(); } catch (Exception x) { var e = x; while (e.InnerException is not null) e = e.InnerException; Console.WriteLine($"TESTFEHLER\t{name}: {e.Message} {e.StackTrace?.Split('\n')[0]}"); } }
        void Konto(int n, int m) { var g = StandVon(k, n); Setze(g, "Seit", k.Heute); Setze(g, "Stand", m); Setze(g, "Summe", 0); }
        int I(object o, string n) => Convert.ToInt32(Feld(o, n));

        Versuch("Offene Raten nachzahlen", () =>
        {
            var zr = gt.GetMethod("ZahleRaten", F)!; var g = StandVon(k, ich); var kredite = (IList)Feld(g, "Kredite"); var alt = kredite.Cast<object>().ToList(); kredite.Clear();
            void Ruf() => Schritt(() => zr.Invoke(geld, new object[] { ich, g }));
            foreach (var (stand, offen) in new[] { (-5, 100), (0, 100), (1, 100), (99, 100), (100, 100), (101, 100), (500, 0) })
            {
                Konto(ich, stand); Setze(g, "RatenOffen", offen); Setze(g, "RatenSeit", offen > 0 ? (DateOnly?)k.Heute : null!); Ruf();
                int gezahlt = offen > 0 && stand > 0 ? Math.Min(offen, stand) : 0;
                P("GeldKredit 71 Nachzahlen nur, was da ist", $"Konto {stand}, offen {offen}", $"{stand - gezahlt}/{offen - gezahlt}", $"{I(g, "Stand")}/{I(g, "RatenOffen")}");
                P("GeldKredit 71 Merker weg, wenn alles bezahlt", $"Konto {stand}, offen {offen}", offen - gezahlt == 0, g.GetType().GetField("RatenSeit", F)!.GetValue(g) is null);
            }
            var typ = kredite.GetType().GetGenericArguments()[0];
            foreach (var (stand, jahre, schon) in new[] { (199, 2, 0), (200, 2, 0), (201, 2, 22), (201, 2, 23) })
            {
                kredite.Clear(); var kr = System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typ); Setze(kr, "Rate", 200); Setze(kr, "Jahre", jahre); Setze(kr, "Bezahlt", schon); kredite.Add(kr);
                Konto(ich, stand); Setze(g, "RatenOffen", 0); Setze(g, "RatenSeit", null!); Ruf();
                P("GeldKredit 75 Rate nur bei genug Geld, sonst offen", $"Konto {stand}, Rate 200", stand >= 200 ? $"{stand - 200}/0" : $"{stand}/200", $"{I(g, "Stand")}/{I(g, "RatenOffen")}");
                P("GeldKredit 78 Kredit endet nach der letzten Rate", $"{schon + 1} von {jahre * 12} Raten", schon + 1 < jahre * 12, kredite.Count == 1);
            }
            var D = (System.Text.Json.JsonElement)Feld(Feld(geld, "R"), "D"); int monate = D.GetProperty("kredit").GetProperty("pfaenden_nach_monaten").GetInt32();
            var fz = g.GetType().GetField("Fahrzeug", F)!; var altFz = fz.GetValue(g);
            foreach (var (tage, weg) in new[] { (1, false), (0, true), (-1, true) })
            {
                kredite.Clear(); fz.SetValue(g, Enum.GetValues(fz.FieldType).Cast<object>().First(x => Convert.ToInt32(x) != 0)); Konto(ich, 0); Setze(g, "RatenOffen", 100); Setze(g, "RatenSeit", (DateOnly?)k.Heute.AddMonths(-monate).AddDays(tage)); Ruf();
                P("GeldKredit 79 Pfändung erst nach der Frist", $"offen seit {monate} Monaten{-tage:+0;-0;+0} Tagen", weg, Convert.ToInt32(fz.GetValue(g)) == 0);
            }
            fz.SetValue(g, altFz); kredite.Clear(); foreach (var x in alt) kredite.Add(x); Setze(g, "RatenOffen", 0); Setze(g, "RatenSeit", null!);
        });

        Versuch("Etwas zur Fahrt dazugeben", () =>
        {
            var kasse = gt.GetMethods(F).First(m => m.Name == "Kasse" && m.GetParameters().Length == 1);
            var f = k.Fahrten.Alle.FirstOrDefault(x => x.Stand == Fahrtstand.Geplant && kasse.Invoke(geld, new object[] { x.Nr }) is { } ka && !(bool)Feld(ka, "Bezahlt"));
            if (f is null) { Console.WriteLine("info\tkeine Fahrt mit offener Kasse"); return; }
            Konto(ich, 500);
            foreach (var (betrag, soll) in new[] { (-1, false), (0, false), (1, true), (499, true) })
            { bool ist = false; Konto(ich, 500); Schritt(() => ist = k.Geld.GibtDazu(f.Nr, ich, betrag)); P("GeldGeber 402 nur ein echter Betrag", $"{betrag} bei Konto 500", soll, ist); }
            foreach (var betrag in new[] { 500, 501 })
            { bool ist = false; Konto(ich, 500); Schritt(() => ist = k.Geld.GibtDazu(f.Nr, ich, betrag)); P("GeldGeber 402 nicht mehr als da ist", $"{betrag} bei Konto 500", betrag <= 500, ist); }
        });

        Versuch("Heimweg mit wenig Geld", () =>
        {
            var bb = zeit.GetType().GetMethod("BleibeBei", F)!; var hw = zeit.GetType().GetMethod("Heimweg", F)!;
            var alle = k.Bestand.Lebende.Select(p => p.Nummer).Where(x => x != ich).Take(5).ToList();
            var ziel = k.Fahrten.Alle.Where(x => x.Art == Fahrtart.Expedition).Select(x => x.Ziel).First();
            foreach (var wer in alle.Take(2))
            {
                Schritt(() => bb.Invoke(zeit, new object[] { wer, ziel }));
                (int Tage, int Kosten) H(int konto) { Konto(wer, konto); return ((int, int))hw.Invoke(zeit, new object[] { wer })!; }
                var reich = H(1000000); var genau = H(reich.Kosten); var knapp = H(reich.Kosten - 1);
                P("ZeitthemaReisen 33 mit genau dem Fahrpreis dieselbe Reise", $"Konto {reich.Kosten}", reich, genau);
                P("ZeitthemaReisen 33 ein Mark zu wenig, dann anders", $"Konto {reich.Kosten - 1}: {knapp}", true, knapp.Kosten <= reich.Kosten);
            }
        });
        Console.WriteLine($"info\tstimmt {ok}, Abweichung {nein}");
    }
}
