using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: Krankheit, Alter, Beruf, Buchfrist, Förderer
    public static void Grenze17(int saat)
    {
        const BindingFlags F = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        int ok = 0, nein = 0;
        void P(string stelle, string fall, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{stelle}\t{fall}\tsoll {soll}\tist {ist}"); }
        FragtSeiten.Fragt = false; var w = Welt.Neu(saat, 500); w.K.Weiter(400); var k = w.K; int ich = w.Ich;
        var geld = Thema(k, "Geld"); var gt = geld.GetType(); var leu = Thema(k, "Leute"); var lt = leu.GetType();
        void Schritt(Action a) => k.Verteiler.Schritt(a);
        void Versuch(string name, Action a) { try { a(); } catch (Exception x) { var e = x; while (e.InnerException is not null) e = e.InnerException; Console.WriteLine($"TESTFEHLER\t{name}: {e.Message} {e.StackTrace?.Split('\n')[0]}"); } }
        var alle = k.Bestand.Lebende.Select(p => p.Nummer).Where(x => x != ich).ToList();
        void Geb(int n, DateOnly d) => Setze(k.Bestand[n].Kletterer, "Geburtstag", d);
        DateOnly GebVon(int n) { var o = k.Bestand[n].Kletterer; return (DateOnly)o.GetType().GetProperty("Geburtstag")!.GetValue(o)!; }

        Versuch("Krank bis", () =>
        {
            var krankM = lt.GetMethods(F).First(m => m.Name == "Krank" && m.GetParameters().Length == 1);
            int wer = alle.First(x => k.Leute.KrankBis(x) is null && k.Bestand.Alter(x) is > 22 and < 30);
            var g = krankM.Invoke(leu, new object[] { wer })!;
            foreach (var (t, soll) in new[] { (-1, false), (0, false), (1, true) }) { Setze(g, "KrankBis", k.Heute.DayNumber + t); P("LeuteGesundheit 26 gesund am Stichtag", $"krank bis heute{t:+0;-0;+0}", soll, k.Leute.KrankBis(wer) is not null); }
            Setze(g, "KrankBis", 0);
            var vl = lt.GetMethod("Verletze", F)!; var stufe = vl.GetParameters().Length > 2 ? 1 : 0;
            void Verl(DateOnly bis) => Schritt(() => vl.Invoke(leu, new object[] { wer, bis, stufe }.Take(vl.GetParameters().Length).ToArray()));
            Verl(k.Heute); P("LeuteGesundheit 37 Verletzung nur in die Zukunft", "bis heute", true, k.Leute.KrankBis(wer) is null);
            Verl(k.Heute.AddDays(-1)); P("LeuteGesundheit 37 Verletzung nur in die Zukunft", "bis gestern", true, k.Leute.KrankBis(wer) is null);
            Verl(k.Heute.AddDays(1)); P("LeuteGesundheit 37 Verletzung nur in die Zukunft", "bis morgen", k.Heute.AddDays(1), k.Leute.KrankBis(wer));
            Verl(k.Heute.AddDays(30)); Verl(k.Heute.AddDays(29)); P("LeuteGesundheit 37 kürzere Verletzung ersetzt keine längere", "29 nach 30 Tagen", k.Heute.AddDays(30), k.Leute.KrankBis(wer));
            Verl(k.Heute.AddDays(31)); P("LeuteGesundheit 37 längere ersetzt", "31 nach 30 Tagen", k.Heute.AddDays(31), k.Leute.KrankBis(wer));
        });

        Versuch("Alter 32", () =>
        {
            var kt = lt.GetMethod("KoerperFuerTour", F)!; int wer = alle.First(x => k.Leute.KrankBis(x) is null && k.Bestand.Alter(x) is > 22 and < 30); var alt = GebVon(wer);
            foreach (var (j, soll) in new[] { (31, 0), (32, 0), (33, 33) }) { Geb(wer, k.Heute.AddYears(-j).AddDays(-1)); var o = kt.Invoke(leu, new object[] { wer })!; P("LeuteGesundheit 106 Alter zählt erst über 32", $"{j} Jahre", soll, Convert.ToInt32(o.GetType().GetField("Alt", F)?.GetValue(o) ?? o.GetType().GetProperty("Alt", F)!.GetValue(o))); }
            Geb(wer, alt);
        });

        Versuch("Beruf: Rat nach Alter", () =>
        {
            int wer = alle.FirstOrDefault(x => k.Bestand.Alter(x) is > 25 and < 55 && k.Geld.Rat(x) is not null);
            if (wer == 0)
            {
                var geldstaende = Feld(geld, "_geld");
                foreach (var x in alle.Where(x => k.Bestand.Alter(x) is > 25 and < 55).Take(300)) { var g = StandVon(k, x); Setze(g, "Seit", k.Heute); Setze(g, "Stand", -50000); Setze(g, "Summe", 0); if (k.Geld.Rat(x) is not null) { wer = x; break; } }
            }
            if (wer == 0) { Console.WriteLine("info\tniemand bekommt einen Rat"); return; }
            var alt = GebVon(wer); Console.WriteLine($"info\tPerson {wer}, Rat {k.Geld.Rat(wer)}");
            foreach (var (j, soll) in new[] { (17, false), (18, true), (65, true), (66, false) }) { Geb(wer, k.Heute.AddYears(-j).AddDays(-1)); P("GeldJahresfrage 58 Rat nur von 18 bis 65", $"{j} Jahre", soll, k.Geld.Rat(wer) is not null); }
            Geb(wer, alt);
        });

        Versuch("Förderer: zu alt für Talente", () =>
        {
            var R = Feld(geld, "R"); var D = (System.Text.Json.JsonElement)Feld(R, "D"); int schluss = D.GetProperty("foerderer").GetProperty("talente_schluss").GetInt32();
            var vertraege = (IDictionary)Feld(geld, "_vertraege"); var nj = gt.GetMethod("NeuesJahr", F)!; var gib = R.GetType().GetMethod("Gib", F)!;
            var vs = vertraege.Values.Cast<object>().Where(v => { var g = gib.Invoke(R, new object[] { (string)Feld(v, "Geber") })!; var art = (string)g.GetType().GetProperty("Art")!.GetValue(g)!; int wer = (int)Feld(v, "Wer"); if (art == "firma" || wer == ich || !k.Bestand.Lebt(wer) || k.Ruhm.Stand(wer) == Karrierestand.Rente) return false; var ziele = g.GetType().GetMethod("ZieleIm", F)!.Invoke(g, new object[] { k.Heute.Year })!; var gibt = (bool)g.GetType().GetMethod("Gibt", F)!.Invoke(g, new object[] { k.Heute.Year })!; return gibt && (Convert.ToInt32(ziele) & Convert.ToInt32(Enum.Parse(ziele.GetType(), "Talente"))) != 0; }).ToList();
            Console.WriteLine($"info\tTalentverträge {vs.Count}, Schluss mit {schluss} Jahren");
            int i = 0;
            foreach (var (j, soll) in new[] { (schluss - 1, true), (schluss, false) })
            {
                if (i >= vs.Count) break; var v = vs[i++]; int wer = (int)Feld(v, "Wer"); var alt = GebVon(wer); Geb(wer, k.Heute.AddYears(-j).AddDays(-1));
                Setze(v, "Passte", true); Setze(v, "Verletzt", false); Setze(v, "Tage", 99);
                Schritt(() => nj.Invoke(geld, new object[] { v, k.Heute.Year })); var bis = v.GetType().GetField("Bis", F)?.GetValue(v) ?? v.GetType().GetProperty("Bis", F)?.GetValue(v);
                P("GeldGeber 350 zu alt für die Talentförderung", $"{j} Jahre", soll, vertraege.Contains((int)Feld(v, "Nr")) && bis is null);
                Geb(wer, alt);
            }
        });

        Versuch("Buchfrist", () =>
        {
            var mk = gt.GetMethod("MerkeKnapp", F)!; var bw = gt.GetMethod("BuchWirdKnapp", F)!; var typ = mk.GetParameters()[0].ParameterType;
            var nachNr = (IDictionary)Feld(k.Vormerkliste, "_nachNr");
            object Vertrag(DateOnly frist) { var m = Activator.CreateInstance(typ, true)!; Setze(m, "Nr", 990001); Setze(m, "Wer", ich); Setze(m, "Frist", frist); typ.GetField("Was", F)!.SetValue(m, Enum.Parse(typ.GetField("Was", F)!.FieldType, "Buch")); Setze(m, "Vorschuss", 1000); return m; }
            DateOnly Tag(object v) => (DateOnly)v.GetType().GetProperty("Tag")!.GetValue(v)!;
            foreach (var x in new[] { -30, 0, 1, 2, 60 })
            {
                var frist = k.Heute.AddDays(x).AddMonths(6); var t = frist.AddMonths(-6); var vorher = nachNr.Keys.Cast<object>().ToHashSet();
                Schritt(() => mk.Invoke(geld, new[] { Vertrag(frist) }));
                var neu = nachNr.Keys.Cast<object>().Where(y => !vorher.Contains(y)).Select(y => nachNr[y]!).ToList();
                P("GeldEreignisse 135 Verlag meldet sich ein halbes Jahr vorher", $"Meldetag {t.DayNumber - k.Heute.DayNumber:+0;-0;+0}", t > k.Heute ? t : k.Heute.AddDays(1), neu.Count > 0 ? Tag(neu[^1]) : default);
            }
            FragtSeiten.Fragt = true;
            foreach (var (x, soll) in new[] { (-1, true), (0, true), (1, false) })
            {
                int vorher = k.Fragen.Offen.Count(q => q.Art == "geld/buch_knapp");
                Schritt(() => bw.Invoke(geld, new[] { Vertrag(k.Heute.AddMonths(7).AddDays(x)) }));
                P("GeldEreignisse 140 Frage erst ab sieben Monaten vor der Frist", $"7 Monate{x:+0;-0;+0} Tage", soll, k.Fragen.Offen.Count(q => q.Art == "geld/buch_knapp") > vorher);
                foreach (var q in k.Fragen.Offen.Where(q => q.Art == "geld/buch_knapp").ToList()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort);
            }
        });
        Console.WriteLine($"info\tstimmt {ok}, Abweichung {nein}");
    }
}
