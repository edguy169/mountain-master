using System.Collections;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Vertragstellen(int saat)
    {
        var w = Welt.Neu(saat, 300); FragtSeiten.Fragt = false; w.K.Weiter(365 * 6);
        var k = w.K; var geld = Thema(k, "Geld"); int ok = 0, nein = 0; var je = new SortedDictionary<string, int>();
        void P(string name, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; int n = je[name] = je.GetValueOrDefault(name) + 1; if (!g || n == 1) Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{name}\tsoll {soll}\tist {ist}"); }
        var uhr = System.Diagnostics.Stopwatch.StartNew();
        while (uhr.Elapsed.TotalSeconds < 200)
        {
            var vertraege = ((IDictionary)Feld(geld, "_vertraege")).Values.Cast<object>().ToArray();
            foreach (var f in k.Fahrten.Alle.Where(f => f.Stand == Fahrtstand.Geplant && f.Art != Fahrtart.Klettergarten && f.Abreise > k.Heute.AddDays(5)).ToArray())
            {
                var meine = vertraege.Where(v => f.Leute.Contains((int)Feld(v, "Wer")) && (int)Feld(v, "Rest") > 0 && !(bool)Feld(v, "Angebot")).ToArray();
                if (meine.Length == 0 || f.Stand != Fahrtstand.Geplant) continue;
                var kasse = Ruf(geld, "Kasse", f.Nr); if (kasse is null || (bool)Feld(kasse, "Bezahlt")) continue;
                var topf = (IList)Feld(kasse, "Topf");
                var vorher = meine.Select(v => ((int)Feld(v, "Rest"), (int)Feld(v, "Vorgriff"))).ToArray(); int n0 = topf.Count;
                var alteTopf = topf.Cast<object>().Select(z => (string)Feld(z, "Geber")).ToHashSet();
                Ruf(geld, "FuelleVertraege", f, kasse);
                for (int i = 0; i < meine.Length; i++)
                {
                    var z = topf.Cast<object>().Skip(n0).FirstOrDefault(x => (string)Feld(x, "Geber") == "v" + Feld(meine[i], "Nr")); if (z is null) continue;
                    int da = (int)Feld(z, "Betrag"), rest = (int)Feld(meine[i], "Rest"), vor = (int)Feld(meine[i], "Vorgriff");
                    if (f.Abreise.Year > k.Heute.Year) { P("Vertrag in die Kasse, Fahrt nächstes Jahr: Vorgriff steigt um den Betrag", vorher[i].Item2 + da, vor); P("Vertrag nächstes Jahr: Rest dieses Jahr bleibt", vorher[i].Item1, rest); }
                    else { P("Vertrag in die Kasse, Fahrt dieses Jahr: Rest ist weg", 0, rest); if ((int)Feld(meine[i], "Wer") != f.Leiter) P("Vertrag dieses Jahr, nicht Leiter: alles in der Kasse", vorher[i].Item1, da); else P("Vertrag dieses Jahr, Leiter: höchstens der Rest in der Kasse", true, da <= vorher[i].Item1); }
                }
                var voll = topf.Count; Ruf(geld, "FuelleVertraege", f, kasse); P("Vertrag zweimal füllen legt nichts doppelt hin", voll, topf.Count);
                // Absage: alles zurück
                var v1 = meine.Select(v => ((int)Feld(v, "Rest"), (int)Feld(v, "Vorgriff"))).ToArray();
                var beigetragen = meine.Select(v => topf.Cast<object>().Where(z => (string)Feld(z, "Geber") == "v" + Feld(v, "Nr")).Sum(z => (int)Feld(z, "Rest"))).ToArray();
                Ruf(geld, "TopfZurueck", f, kasse, (Platzgrund?)Platzgrund.Abgesagt);
                for (int i = 0; i < meine.Length; i++)
                {
                    if (f.Abreise.Year > k.Heute.Year) P("Absage nächstes Jahr: Vorgriff sinkt um den Rest in der Kasse", Math.Max(0, v1[i].Item2 - beigetragen[i]), (int)Feld(meine[i], "Vorgriff"));
                    else if (f.Abreise.Year == k.Heute.Year) P("Absage dieses Jahr: Rest kommt zurück", Math.Min((int)Feld(meine[i], "Beitrag"), v1[i].Item1 + beigetragen[i]), (int)Feld(meine[i], "Rest"));
                }
                topf.Clear();
            }
            // Jahreswechsel
            if (k.Heute.Month == 12 && k.Heute.Day > 10)
            {
                var vor = ((IDictionary)Feld(geld, "_vertraege")).Values.Cast<object>().Where(v => !(bool)Feld(v, "Angebot")).Select(v => (v, nr: (int)Feld(v, "Nr"), schon: (int)Feld(v, "Vorgriff"))).ToArray();
                int jahr = k.Heute.Year; while (k.Heute.Year == jahr) k.Weiter(1);
                var jetzt = (IDictionary)Feld(geld, "_vertraege");
                foreach (var x in vor.Where(x => jetzt.Contains(x.nr)))
                {
                    var v = jetzt[x.nr]!; if ((bool)Feld(v, "Angebot")) continue;
                    int beitrag = (int)Feld(v, "Beitrag"), rest = (int)Feld(v, "Rest");
                    P("Neues Jahr: Rest ist höchstens Beitrag minus Vorgriff", true, rest <= Math.Max(0, beitrag - x.schon));
                    if ((int)Feld(v, "Vorgriff") != 0) Console.WriteLine($"info\tam {k.Heute} Vertrag {x.nr} Mensch {Feld(v, "Wer")} Vorgriff vorher {x.schon} jetzt {Feld(v, "Vorgriff")} Rest {rest} Beitrag {beitrag}; Kassen mit diesem Vertrag: {string.Join(" ", ((IDictionary)Feld(geld, "_kassen")).Values.Cast<object>().Where(ka => ((IList)Feld(ka, "Topf")).Cast<object>().Any(z => (string)Feld(z, "Geber") == "v" + x.nr)).Select(ka => { var ff = k.Fahrten.Finde((int)Feld(ka, "Nr")); return $"Fahrt {Feld(ka, "Nr")} ab {ff?.Abreise} {string.Join(",", ((IList)Feld(ka, "Topf")).Cast<object>().Where(z => (string)Feld(z, "Geber") == "v" + x.nr).Select(z => Feld(z, "Betrag")))}"; }))}");
                }
            }
            k.Weiter(13);
        }
        foreach (var (n, z) in je) Console.WriteLine($"je\t{n}\t{z}");
        Console.WriteLine($"stimmt {ok}, Abweichung {nein}, bis {k.Heute}");
    }
}
