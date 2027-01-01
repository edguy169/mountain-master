using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: Tourenplanung, Rücklagen, Fristen
    public static void Grenze16(int saat)
    {
        const BindingFlags F = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        int ok = 0, nein = 0;
        void P(string stelle, string fall, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{stelle}\t{fall}\tsoll {soll}\tist {ist}"); }
        FragtSeiten.Fragt = false; var w = Welt.Neu(saat, 500); w.K.Weiter(400); var k = w.K; int ich = w.Ich;
        var pl = Thema(k, "Planung"); var pt = pl.GetType(); var R = Feld(pl, "R"); var ex = Thema(k, "Expeditionen"); var et = ex.GetType();
        void Schritt(Action a) => k.Verteiler.Schritt(a);
        void Versuch(string name, Action a) { try { a(); } catch (Exception x) { var e = x; while (e.InnerException is not null) e = e.InnerException; Console.WriteLine($"TESTFEHLER\t{name}: {e.Message} {e.StackTrace?.Split('\n')[0]}"); } }
        int Heute() => k.Heute.DayNumber;
        var nachNr = (IDictionary)Feld(k.Vormerkliste, "_nachNr");
        List<object> Neue(Action a) { var vorher = nachNr.Keys.Cast<object>().ToHashSet(); Schritt(a); return nachNr.Keys.Cast<object>().Where(x => !vorher.Contains(x)).Select(x => nachNr[x]!).ToList(); }
        object E(object o, string n) => o.GetType().GetProperty(n, F)?.GetValue(o) ?? o.GetType().GetField(n, F)!.GetValue(o)!;
        int RI(string n) => Convert.ToInt32(E(R, n));

        Versuch("Prüfen vor der Zahlfrist", () =>
        {
            var no = pt.GetMethod("Notiere", F)!; var fahrten = (IDictionary)Feld(pl, "_fahrten");
            foreach (var art in new[] { Fahrtart.Tour, Fahrtart.Expedition })
            {
                var f = k.Fahrten.Alle.FirstOrDefault(x => x.Art == art && x.Stand == Fahrtstand.Geplant); if (f is null) { Console.WriteLine($"info\tkeine geplante Fahrt {art}"); continue; }
                var alt = f.Abreise; var merk = fahrten.Contains(f.Nr) ? fahrten[f.Nr] : null;
                int vor = (art == Fahrtart.Expedition ? RI("FristExpedition") : RI("FristTour")) + RI("PruefenVorFrist");
                foreach (var (x, soll) in new[] { (-1, false), (0, false), (1, true) })
                {
                    Setze(f, "Abreise", k.Heute.AddDays(vor + x));
                    var neu = Neue(() => no.Invoke(pl, new object[] { f, 1L, Enum.ToObject(no.GetParameters()[2].ParameterType, 0), 0 }));
                    P("PlanungSaison 30 Erinnerung vor der Frist", $"{art}, Frist {x:+0;-0;+0} Tage nach heute", soll, neu.Any(v => (string)E(v, "Art") == "planung/frist"));
                }
                Setze(f, "Abreise", alt); if (merk is not null) fahrten[f.Nr] = merk;
            }
        });

        Versuch("Zurückgelegtes Geld", () =>
        {
            var zm = pt.GetMethods(F).First(m => m.Name == "Zurueckgelegt" && m.GetParameters().Length == 2); var kopf = (IDictionary)Feld(pl, "_kopf");
            int wer = kopf.Keys.Cast<int>().First(x => x != ich); var denk = kopf[wer]!; var plaene = (IList)Feld(denk, "Plaene"); var typ = plaene.GetType().GetGenericArguments()[0];
            var alt = plaene.Cast<object>().ToList(); plaene.Clear();
            int Z() => (int)zm.Invoke(pl, new object[] { wer, -1L })!;
            var exp = k.Fahrten.Alle.Where(x => x.Art == Fahrtart.Expedition).Select(x => x.Ziel).First(); var tour = k.Fahrten.Alle.Where(x => x.Art == Fahrtart.Tour).Select(x => x.Ziel).First();
            foreach (var (ziel, frist) in new[] { (exp, RI("FristExpedition")), (tour, RI("FristTour")) })
                foreach (var (x, fahrt, soll) in new[] { (-1, 7, 0), (0, 7, 500), (1, 7, 500), (-1, 0, 500) })
                {
                    plaene.Clear(); var p = Activator.CreateInstance(typ, true)!; Setze(p, "Nr", 99L); Setze(p, "Ziel", ziel); Setze(p, "Fahrt", fahrt); Setze(p, "Ab", Heute() + frist + x); Setze(p, "Kosten", 500); plaene.Add(p);
                    P("PlanungSaison 67 Rücklage bis zur Zahlfrist", $"{ziel[..12]}, Fahrt {fahrt}, Frist {x:+0;-0;+0}", soll, Z());
                }
            plaene.Clear(); foreach (var o in alt) plaene.Add(o);
        });

        Versuch("Großes Vorhaben einmal verschieben", () =>
        {
            var sp = pt.GetMethod("Spaeter", F)!; var kopf = (IDictionary)Feld(pl, "_kopf"); int wer = kopf.Keys.Cast<int>().First(x => x != ich); var denk = kopf[wer]!; var plaene = (IList)Feld(denk, "Plaene"); var typ = plaene.GetType().GetGenericArguments()[0];
            var alt = plaene.Cast<object>().ToList();
            var ziel = k.Fahrten.Alle.Where(x => x.Art == Fahrtart.Expedition).Select(x => x.Ziel).First();
            var artT = typ.GetField("Art", F)!.FieldType;
            foreach (var (name, schon, soll) in new[] { ("Projekt", 0, true), ("Projekt", 1, false), ("Traum", 0, true), ("Wochenende", 0, false) })
            {
                plaene.Clear(); var p = Activator.CreateInstance(typ, true)!; Setze(p, "Nr", 98L); Setze(p, "Ziel", ziel); Setze(p, "Ab", Heute() + 100); typ.GetField("Art", F)!.SetValue(p, Enum.Parse(artT, name)); Setze(p, "Verschoben", schon); plaene.Add(p);
                Neue(() => sp.Invoke(pl, new[] { wer, denk, p }));
                P("PlanungSaison 291 nur ein Großes und nur einmal verschieben", $"{name}, schon verschoben {schon}", soll, plaene.Contains(p) && (int)Feld(p, "Ab") == Heute() + 465);
            }
            plaene.Clear(); foreach (var o in alt) plaene.Add(o);
        });

        Versuch("Wie viel vom Ersparten", () =>
        {
            var ei = pt.GetMethod("Eigenes", F)!;
            int wer = k.Bestand.Lebende.Select(p => p.Nummer).First(x => x != ich && k.Beziehungen.HatPartner(x));
            var g = StandVon(k, wer); var alt = (Feld(g, "Stand"), Feld(g, "Seit"), Feld(g, "Summe"));
            foreach (var konto in new[] { -1, 0, 1, 10000 })
            {
                Setze(g, "Seit", k.Heute); Setze(g, "Stand", konto); Setze(g, "Summe", 0); int ist = k.Geld.Konto(wer);
                int bis = k.Beziehungen.GeldGrenze(wer, false);
                double soll = ist <= 0 ? ist : bis >= 2 ? 0 : 0;
                var stufen = typeof(Fahrtart).Assembly.GetTypes().First(t => t.Name == "Geldstufe");
                int ganz = Convert.ToInt32(Enum.Parse(stufen, "GanzesErspartes")), halb = Convert.ToInt32(Enum.Parse(stufen, "HalbesErspartes"));
                soll = ist <= 0 ? ist : bis >= ganz ? ist : bis >= halb ? ist / 2.0 : 0;
                P("PlanungSaison 75 was er vom Ersparten nimmt", $"Konto {ist}, erlaubt Stufe {bis}", soll, (double)ei.Invoke(pl, new object[] { wer, Fahrtart.Expedition, false })!);
                P("PlanungSaison 75 für eine Tour das ganze Konto", $"Konto {ist}", (double)ist, (double)ei.Invoke(pl, new object[] { wer, Fahrtart.Tour, false })!);
            }
            Setze(g, "Stand", alt.Item1); Setze(g, "Seit", alt.Item2); Setze(g, "Summe", alt.Item3);
        });

        Versuch("Spätestens beantragen", () =>
        {
            var sp = et.GetMethod("Spaetestens", F)!; var regel = et.GetMethod("Regel", F)!;
            var f = k.Fahrten.Alle.First(x => x.Art == Fahrtart.Expedition); var alt = f.Abreise;
            var r = regel.Invoke(ex, new object[] { f.Leiter, f.Ziel, f.Abreise, 3, 0 })!; int v = Convert.ToInt32(E(r, "VorlaufMonate"));
            foreach (var x in new[] { -30, -1, 0, 1, 13, 14, 15, 60 })
            {
                Setze(f, "Abreise", k.Heute.AddDays(x).AddMonths(v)); var bis = f.Abreise.AddMonths(-v); var bald = k.Heute.AddDays(14);
                var soll = bis >= bald ? bald : bis >= k.Heute ? bis : k.Heute;
                P("Genehmigungen 116 Frage läuft nicht in der Vergangenheit ab", $"letzter Tag {bis.DayNumber - Heute():+0;-0;+0}", soll, (DateOnly)sp.Invoke(ex, new object[] { f, r })!);
            }
            Setze(f, "Abreise", alt);
        });
        Console.WriteLine($"info\tstimmt {ok}, Abweichung {nein}");
    }
}
