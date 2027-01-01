using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Nahgross(int ab)
    {
        const BindingFlags F = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        int ok = 0, nein = 0;
        void P(string name, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{name}\tsoll {soll}\tist {ist}"); }
        object? Rufe(object o, string name, params object[] a) => o.GetType().GetMethods(F).First(m => m.Name == name && m.GetParameters().Length == a.Length && m.GetParameters().Select((p, i) => a[i] is null || p.ParameterType.IsInstanceOfType(a[i])).All(b => b)).Invoke(o, a);
        void Versuch(string name, Action a) { try { a(); } catch (Exception x) { var e = x; while (e.InnerException is not null) e = e.InnerException; Console.WriteLine($"TESTFEHLER\t{name}: {e.Message} {e.StackTrace?.Split('\n').FirstOrDefault()?.Trim()}"); } }

        int gross = 0;
        for (int s = ab; s < ab + 16 && gross < 3; s++)
            Versuch("große fremde Expedition " + s, () =>
            {
                FragtSeiten.AmBerg = true; FragtSeiten.Fragt = true; var w = Welt.Neu(s, 300); var k = w.K; FragtSeiten.Fragt = false;
                var zeit = Thema(k, "Zeit"); var regal = Feld(Thema(k, "Fern"), "_regal"); var karteVon = (IDictionary)Feld(regal, "_karteVon");
                var meine = k.Fahrten.Alle.Where(x => x.Stand == Fahrtstand.Geplant && x.Art == Fahrtart.Expedition && karteVon.Contains(x.Ziel) && k.Expeditionen.Von(x.Nr) is not null && !k.Expeditionen.Firmenfahrt(x.Nr) && !x.Leute.Contains(w.Ich)).OrderBy(x => x.Ziel.Contains("PATAGONIA") ? 1 : 0).ThenByDescending(x => k.Regeln.Berge[x.Ziel].Hoehe).ThenBy(x => x.Abreise).FirstOrDefault();
                if (meine is null) { Console.WriteLine($"info\tSaat {s}: keine geplante große Expedition mit Karte"); return; }
                foreach (var x in k.Fahrten.Von(w.Ich).ToArray()) k.Verteiler.Schritt(() => k.Fahrten.SageAb(x, Platzgrund.Wetter));
                Setze(StandVon(k, w.Ich), "Stand", 500000);
                var ich = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Expedition, meine.Ziel, "", w.Ich, new[] { w.Ich }, k.Heute.AddDays(1), 120)).Fahrt; if (ich is null) { Console.WriteLine($"info\tSaat {s}: Spieler kann nicht dorthin planen"); return; }
                for (int i = 0; i < 250 && k.SpielerAmBerg is null && ich.Stand != Fahrtstand.Geplatzt; i++) k.Weiter(1);
                if (k.SpielerAmBerg is null || !w.Kern.KarriereBetrittBerg()) { Console.WriteLine($"info\tSaat {s}: Spieler kommt nicht auf die Karte, Fahrt {ich.Stand}, ab {ich.Abreise:yyyy-MM-dd}, heute {k.Heute:yyyy-MM-dd}, am Berg {k.SpielerAmBerg is not null}, Ziel {meine.Ziel}"); return; }
                if (meine.Stand == Fahrtstand.Geplant) Setze(meine, "Stand", Fahrtstand.AmBerg);
                var nahe = (IDictionary)Feld(zeit, "_nahe");
                int vorZahl = nahe.Count; string vorStand = meine.Stand.ToString(); if (!nahe.Contains(meine.Nr)) Rufe(zeit, "RechneBerg", meine);
                if (!nahe.Contains(meine.Nr)) { Console.WriteLine($"info\tSaat {s}: rechnet fern, Ziel {meine.Ziel}, Route {meine.Route}, Weg {Rufe(zeit, "Waehle", meine)}, Karte {Feld(zeit, "_hier")} zu {Rufe(regal, "KarteVon", meine.Ziel)}, Gemeinschaft {k.Kern.Gemeinschaft is not null}, Liste {vorZahl}->{nahe.Count}, Stand {vorStand}, Firma {k.Expeditionen.Firmenfahrt(meine.Nr)}"); return; }
                var n = nahe[meine.Nr]!; Console.WriteLine($"info\tSaat {s}: wartet unten, heute {k.Heute:yyyy-MM-dd}, los ab {Feld(n, "Ab"):yyyy-MM-dd} bis {Feld(n, "Bis"):yyyy-MM-dd}, Gross {Feld(n, "Gross")}, Route {Feld(n, "Route")}"); var leute = meine.Leute.ToArray();
                for (int i = 0; i < 200 && Feld(n, "Team") is null && nahe.Contains(meine.Nr) && k.SpielerAmBerg is not null; i++) { k.FolgeDemBerg(k.Heute.AddDays(1)); }
                if (Feld(n, "Team") is null) { Console.WriteLine($"info\tSaat {s} {meine.Ziel}: kein Team auf der Karte entstanden, noch in der Liste: {nahe.Contains(meine.Nr)}, Spieler noch am Berg: {k.SpielerAmBerg is not null}"); return; }
                for (int i = 0; i < 15 && k.SpielerAmBerg is not null && nahe.Contains(meine.Nr); i++) k.FolgeDemBerg(k.Heute.AddDays(1));
                if (nahe.Contains(meine.Nr)) k.Verteiler.Schritt(() => Rufe(zeit, "Weiter", n, true));
                gross++;
                var tot = leute.Where(x => !k.Bestand.Lebt(x)).ToArray();
                Console.WriteLine($"info\tSaat {s} {meine.Ziel}: große Expedition zu Ende, Leute {leute.Length}, davon tot {tot.Length}, Fahrt {meine.Stand}");
                P("Große Expedition zu Ende: kein Team mehr am Berg", true, Feld(n, "Team") is null);
                for (int i = 0; i < 300 && meine.Stand is Fahrtstand.AmBerg or Fahrtstand.Rueckreise; i++) { if (k.SpielerAmBerg is not null) k.FolgeDemBerg(k.Heute.AddDays(1)); else k.Weiter(3); }
                P("Große Expedition zu Ende: Fahrt abgeschlossen", false, meine.Stand is Fahrtstand.Geplant or Fahrtstand.AmBerg or Fahrtstand.Rueckreise);
                P("Große Expedition zu Ende: kein Toter in einer geplanten Fahrt", 0, k.Fahrten.Alle.Count(x => x.Stand == Fahrtstand.Geplant && x.Leute.Any(tot.Contains)));
            });
        Console.WriteLine($"große Expeditionen zu Ende gerechnet: {gross}");

        FragtSeiten.AmBerg = false;
        (Welt w, Karrierewelt k, int ich) Neue() { FragtSeiten.Fragt = true; var w = Welt.Neu(ab, 250); w.K.Weiter(200); FragtSeiten.Fragt = false; return (w, w.K, w.Ich); }
        Fahrt Geplante(Karrierewelt k, int ich, int leute) => k.Fahrten.Alle.Where(x => x.Stand == Fahrtstand.Geplant && !x.Leute.Contains(ich) && x.Leute.Count >= leute && x.Leute.All(k.Bestand.Lebt)).OrderBy(x => x.Nr).First();

        Versuch("Folgen einer Tour", () =>
        {
            var (w, k, ich) = Neue(); var zeit = Thema(k, "Zeit"); var f = Geplante(k, ich, 3); var leute = f.Leute.ToArray();
            var aus = Activator.CreateInstance(Art("Fernausgang"), true)!; Setze(aus, "Ende", k.Heute);
            var er = (IList)Feld(aus, "Ereignisse"); var te = Art("Fernereignis"); var ta = Art("Fernart");
            object E(int wer, string art, int zahl, int tage) => Activator.CreateInstance(te, F, null, new object[] { k.Heute, wer, Enum.Parse(ta, art), zahl, tage }, null)!;
            er.Add(E(leute[0], "Tot", 1, 0)); er.Add(E(leute[1], "Verschollen", 1, 0));
            k.Verteiler.Schritt(() => Rufe(zeit, "Folgen", f, aus));
            P("Folgen: Toter und Verschollener leben nicht mehr", "False False", $"{k.Bestand.Lebt(leute[0])} {k.Bestand.Lebt(leute[1])}");
            P("Folgen: die anderen leben", true, leute.Skip(2).All(k.Bestand.Lebt));
            P("Folgen: Tote in keiner geplanten Fahrt mehr", 0, k.Fahrten.Alle.Count(x => x.Stand == Fahrtstand.Geplant && (x.Leute.Contains(leute[0]) || x.Leute.Contains(leute[1]))));
        });

        Versuch("Folgen der eigenen Tour", () =>
        {
            var (w, k, ich) = Neue(); var zeit = Thema(k, "Zeit"); var f = Geplante(k, ich, 3); var leute = f.Leute.ToArray();
            var koerper = k.Kern.Koerper(leute[0]); var ursache = koerper.GetType().GetProperty("Ursache") is { } pr ? pr.PropertyType : koerper.GetType().GetField("Ursache")!.FieldType;
            Setze(koerper, "Ursache", Enum.ToObject(ursache, 1));
            k.Verteiler.Schritt(() => Rufe(zeit, "SpielerFolgen", f, Bergergebnis.Umgekehrt));
            P("Eigene Tour: wer am Berg starb, ist tot", false, k.Bestand.Lebt(leute[0]));
            P("Eigene Tour: die anderen leben", true, leute.Skip(1).All(k.Bestand.Lebt));
            P("Eigene Tour: Toter in keiner geplanten Fahrt mehr", 0, k.Fahrten.Alle.Count(x => x.Stand == Fahrtstand.Geplant && x.Leute.Contains(leute[0])));
        });
        Console.WriteLine($"stimmt {ok}, Abweichung {nein}");
    }
}
