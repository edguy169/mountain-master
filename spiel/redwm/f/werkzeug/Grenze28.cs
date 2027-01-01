using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Planung;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: Ziele und Träume
    public static void Grenze28(int saat)
    {
        var p = new Pr(saat, 600, 600); var k = p.K;
        var pl = p.T("Planung"); var R = Pr.E(pl, "R")!; var bez = p.T("Beziehungen"); var leu = p.T("Leute"); var ruhm = p.T("Ruhm"); var geld = p.T("Geld");
        var kopf = (IDictionary)Pr.E(pl, "_kopf")!; object Kopf(int w) => kopf[w]!;
        int Heute() => k.Heute.DayNumber; int RI(string n) => Convert.ToInt32(Pr.E(R, n)); double RD(string n) => Convert.ToDouble(Pr.E(R, n));
        var A = typeof(Karrierewelt).Assembly; Type Art(string n) => A.GetTypes().First(t => t.Name == n);
        MethodInfo Meth(string n) => pl.GetType().GetMethods(Pr.F).Where(x => x.Name == n).OrderByDescending(x => x.GetParameters().Length).First();
        var klettern = p.Alle.Where(w => kopf.Contains(w) && (bool)Pr.M(pl, "Klettert", w)! && k.Leute.KannKlettern(w) && k.Fahrten.Laufende(w) is null && k.Bestand.Alter(w) is > 22 and < 45).ToList();
        var berge = ((IEnumerable)Pr.E(pl, "MitBlatt")!).Cast<object>().ToList();
        string Id(object b) => (string)Pr.E(b, "Id")!; double Hoch(object b) => Convert.ToDouble(Pr.E(b, "Hoehe"));

        p.Versuch("Gemerkte Liste", () =>
        {
            var m = pl.GetType().GetMethod("Merkt", Pr.F | BindingFlags.Static)!;
            foreach (var n in new[] { 1, 79, 80, 81, 200 })
            {
                var l = new List<string>(); for (int i = 0; i < n; i++) m.Invoke(null, new object[] { l, "b" + i });
                p.P("PlanungZiele 58 höchstens achtzig, die ältesten fallen raus", $"{n} Einträge", $"{Math.Min(n, 80)} ab b{Math.Max(0, n - 80)}", $"{l.Count} ab {l[0]}");
                m.Invoke(null, new object[] { l, l[0] }); p.P("PlanungZiele 58 höchstens achtzig, die ältesten fallen raus", $"ältesten erneut merken bei {l.Count}", true, l.Count == Math.Min(n, 80) && (l.Count == 1 || l[^1] == "b" + Math.Max(0, n - 80)));
            }
        });

        // Ein leeres Denken für die Rückkehr, danach wieder das alte
        var denk = Art("Denkstand"); var war = Meth("WarAmBerg");
        p.Versuch("Nach dem Gipfel", () =>
        {
            var frei = klettern.Where(x => k.Fahrten.Von(x).Count == 0).ToList(); int gi = 0, nr = 0;
            var hoehen = berge.Where(b => (bool)Pr.E(b, "Expedition")!).OrderBy(Hoch).ToList();
            var unter = hoehen.Last(b => Hoch(b) < 7500); var drueber = hoehen.First(b => Hoch(b) >= 7500); var tour = berge.First(b => !(bool)Pr.E(b, "Expedition")!);
            var wand = berge.First(b => !(bool)Pr.E(b, "Expedition")! && Pr.M(pl, "LeichtesteRoute", Id(b)) is { } lr && (bool)Pr.E(lr, "Bigwall")!);
            foreach (var (b, n, flaschen, oben) in new[] { (unter, 1, false, true), (drueber, 1, false, true), (drueber, 2, false, true), (drueber, 1, true, true), (drueber, 1, false, false), (tour, 1, false, true), (tour, 2, true, true), (tour, -1, true, true), (drueber, -1, false, true), (wand, 1, true, true), (wand, -1, true, true) })
            {
                bool imWinter = n < 0; var leute = frei.Skip(gi).Take(Math.Abs(n)).ToList(); gi += Math.Abs(n); var w = leute[0]; bool exp = (bool)Pr.E(b, "Expedition")!;
                var f = k.Fahrten.Plane(new Fahrtplan("planung", exp ? Fahrtart.Expedition : Fahrtart.Tour, Id(b), "", w, leute, k.Heute.AddDays(500 + 60 * nr++), exp ? 40 : 4)).Fahrt; if (f is null) { p.Info($"69 keine Fahrt {Id(b)}"); continue; }
                var alt = kopf[w]!; var neu = Activator.CreateInstance(denk, true)!; kopf[w] = neu;
                var route = Pr.M(pl, "LeichtesteRoute", Id(b)); var r = route is null ? null : Pr.E(route, "Route")!; var rid = r is null ? "" : (string)Pr.E(r, "Id")!;
                var tag = new DateOnly(1970, 7, 15); if (imWinter) { tag = new DateOnly(1970, 1, 15); if (!(bool)Pr.M(pl, "Winter", b, tag)!) tag = new DateOnly(1970, 7, 15); } bool winter = (bool)Pr.M(pl, "Winter", b, tag)!;
                var e = new Bergergebnis(oben ? new[] { w } : Array.Empty<int>(), tag, rid, false, flaschen);
                p.Schritt(() => war.Invoke(pl, new object[] { w, f, e }));
                var kennt = (Erstmal)Pr.E(neu, "Kennt")!; int hoch = (int)Pr.E(neu, "Hoch")!; int stufe = (int)Pr.E(neu, "Stufe")!;
                string fall = $"{Id(b)} {Hoch(b)} m, {Math.Abs(n)} Leute, {tag}, {(flaschen ? "mit" : "ohne")} Flaschen, {(oben ? "oben" : "umgekehrt")}";
                p.P("PlanungZiele 69 was er vom Gipfel mitnimmt", fall + ", höchster Berg", oben ? (int)Hoch(b) : 0, hoch);
                p.P("PlanungZiele 69 was er vom Gipfel mitnimmt", fall + ", allein", oben && Math.Abs(n) == 1, (kennt & Erstmal.Allein) != 0);
                p.P("PlanungZiele 69 was er vom Gipfel mitnimmt", fall + ", ohne Flaschen hoch", oben && Hoch(b) >= 7500 && !flaschen, (kennt & Erstmal.OhneFlasche) != 0);
                p.P("PlanungZiele 69 was er vom Gipfel mitnimmt", fall + ", Winter", oben && winter, (kennt & Erstmal.Winter) != 0);
                if (route is not null) p.P("PlanungZiele 69 was er vom Gipfel mitnimmt", fall + ", Schwierigkeit", oben ? Convert.ToInt32(Pr.E(route, "Stufe")) + (winter ? 1 : 0) : 0, stufe);
                if (route is not null) p.P("PlanungZiele 69 was er vom Gipfel mitnimmt", fall + ", große Wand", oben && (bool)Pr.E(route, "Bigwall")!, (kennt & Erstmal.Bigwall) != 0);
                var letzte = (IDictionary)Pr.E(pl, "_letzte")!; p.P("PlanungZiele 71 die letzte Tour nur mit Gipfel", fall, oben, letzte.Contains(w));
                if (oben && letzte.Contains(w)) { var t = letzte[w]!; p.P("PlanungZiele 71 die letzte Tour nur mit Gipfel", fall + ", Leiter, Flaschen, Anzahl oben, Tag", $"True {!flaschen} 1 {tag.DayNumber}", $"{Pr.E(t, "Leiter")} {Pr.E(t, "OhneFlasche")} {Pr.E(t, "ObenZahl")} {Pr.E(t, "Tag")}"); }
                kopf[w] = alt; if (f.Stand == Fahrtstand.Geplant) k.Fahrten.SageAb(f, Platzgrund.KeinGeld);
            }
        });

        p.Versuch("Großes Vorhaben zählt", () =>
        {
            var frei = klettern.Where(x => k.Fahrten.Von(x).Count == 0).ToList(); int gi = 10, nr = 0; var sonstNr = R.GetType().GetProperty("Ziele", Pr.F)!.GetValue(R) as IEnumerable;
            var projektZiel = sonstNr!.Cast<object>().First(z => (string)Pr.E(Pr.E(z, "Suche")!, "Sonst")! == "projekt"); var vt = Art("Vorsatzstand");
            var tour = berge.First(b => !(bool)Pr.E(b, "Expedition")!);
            foreach (var (art, fuehrt, oben) in new[] { (Vorhabenart.Projekt, true, true), (Vorhabenart.Traum, true, true), (Vorhabenart.Tour, true, true), (Vorhabenart.Projekt, false, true), (Vorhabenart.Projekt, true, false) })
            {
                var leute = frei.Skip(gi).Take(2).ToList(); gi += 2; var w = fuehrt ? leute[0] : leute[1];
                var f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, Id(tour), "", leute[0], leute, k.Heute.AddDays(900 + 60 * nr++), 4)).Fahrt!;
                var alt = kopf[w]!; var neu = Activator.CreateInstance(denk, true)!; kopf[w] = neu; Pr.S(neu, "Hoch", 9000); Pr.S(neu, "Stufe", 30); Pr.S(neu, "Kennt", Enum.ToObject(typeof(Erstmal), (ushort)1023)); var v = Activator.CreateInstance(vt, true)!; Pr.S(v, "Nr", Pr.E(projektZiel, "Nr")!); Pr.S(v, "Zahl", 5); ((IList)Pr.E(neu, "Kleine")!).Add(v);
                ((IDictionary)Pr.E(pl, "_fahrten")!)[f.Nr] = Activator.CreateInstance(Art("Fahrtnotiz"), new object[] { 0L, art, 0 });
                var route = Pr.M(pl, "LeichtesteRoute", Id(tour))!; var blick = route; var e = new Bergergebnis(oben ? new[] { w } : Array.Empty<int>(), new DateOnly(1970, 7, 15), (string)Pr.E(Pr.E(route, "Route")!, "Id")!);
                // wie groß die Tour für ihn auch ohne Vorhaben wäre
                var arten = Pr.M(pl, "Arten", w, neu); var groesse = Meth("WieGross").Invoke(pl, new object?[] { neu, tour, blick, false, false, null, arten }.Take(Meth("WieGross").GetParameters().Length).ToArray())!; var gr = Pr.E(groesse, "Item2")!.ToString()!; var grW = Pr.E(groesse, "Item2")!; bool gross = Convert.ToInt32(grW) >= Convert.ToInt32(Enum.Parse(grW.GetType(), "Gross"));
                p.Schritt(() => war.Invoke(pl, new object[] { w, f, e })); bool gezaehlt = ((IList)Pr.E(v, "Geschafft")!).Count > 0;
                bool soll = oben && (art is Vorhabenart.Projekt or Vorhabenart.Traum && fuehrt || gross);
                p.P("PlanungZiele 66 großes Vorhaben nur mit Gipfel und als Leiter", $"{art}, {(fuehrt ? "führt" : "geht mit")}, {(oben ? "oben" : "umgekehrt")}, Größe {gr}", soll, gezaehlt);
                kopf[w] = alt; if (f.Stand == Fahrtstand.Geplant) k.Fahrten.SageAb(f, Platzgrund.KeinGeld);
            }
        });

        var tatT = pl.GetType().GetNestedType("Tat", BindingFlags.NonPublic)!; var zaehlt = Meth("Zaehlt"); var vorT = Art("Vorsatzstand");
        var ich = klettern.First(x => !(bool)Pr.E(Pr.M(bez, "Wer", x)!, "Frau")!); var frau = klettern.First(x => (bool)Pr.E(Pr.M(bez, "Wer", x)!, "Frau")!);
        var berg = berge.First(b => !(bool)Pr.E(b, "Expedition")! && k.Ruhm.ChronikAm(Id(b)).Count == 0);
        var leer = new Zielsuche(Array.Empty<string>(), false, "", "", "", false, 0, 0, 9999, Array.Empty<string>(), 0, 99, 0, 0, Zielart.Egal, 1, "", 0, false, false, false, false, false, Array.Empty<string>(), Array.Empty<int>(), "", "", "");
        int[] Team(int erster, int n) => new[] { erster }.Concat(klettern.Where(x => x != erster).Take(n - 1)).ToArray();
        object Tat(int[] leute, bool oben = true, bool neu = false, bool leiter = false, bool winter = false, bool ohneFlasche = false, int obenZahl = -1, bool? frei = null, bool ohneSeil = false, bool schnell = false, object? b = null, object? blick = null, string route = "r", int tag = 0) => Activator.CreateInstance(tatT, new object?[] { b ?? berg, route, blick, oben, neu, leute, leiter, winter, ohneFlasche, obenZahl < 0 ? leute.Length : obenZahl, tag == 0 ? Heute() : tag, 5, frei, ohneSeil, schnell })!;
        string? Z(int wer, Zielsuche s, object t) => (string?)zaehlt.Invoke(pl, new object[] { wer, s, Activator.CreateInstance(vorT, true)!, t });

        p.Versuch("Wie geklettert werden muss", () =>
        {
            var solo = Team(ich, 1); var zwei = Team(ich, 2);
            void Fall(int zeile, string was, Zielart wie, object t, bool soll, int wer = 0) => p.P($"PlanungZiele {zeile} Bedingung {was}", was, soll, Z(wer == 0 ? ich : wer, leer with { Wie = wie }, t) is not null);
            Fall(96, "neu, Tour nicht neu", Zielart.Neu, Tat(solo), false); Fall(96, "neu, Tour neu", Zielart.Neu, Tat(solo, neu: true), true);
            Fall(96, "Winter, ohne", Zielart.Winter, Tat(solo), false); Fall(96, "Winter, mit", Zielart.Winter, Tat(solo, winter: true), true);
            Fall(96, "erste im Winter, ohne", Zielart.ErsteImWinter, Tat(solo), false);
            Fall(96, "allein, eins", Zielart.Allein, Tat(solo), true); Fall(96, "allein, zwei", Zielart.Allein, Tat(zwei), false);
            Fall(96, "allein oder Winter, zwei im Sommer", Zielart.AlleinOderWinter, Tat(zwei), false); Fall(96, "allein oder Winter, zwei im Winter", Zielart.AlleinOderWinter, Tat(zwei, winter: true), true); Fall(96, "allein oder Winter, eins im Sommer", Zielart.AlleinOderWinter, Tat(solo), true);
            Fall(96, "ohne Flaschen, mit", Zielart.OhneFlasche, Tat(solo), false); Fall(96, "ohne Flaschen, ohne", Zielart.OhneFlasche, Tat(solo, ohneFlasche: true), true);
            foreach (var n in new[] { 1, 3, 4, 5, 8 }) Fall(96, $"kleine Gruppe, {n}", Zielart.Klein, Tat(Team(ich, n)), n <= 4);
            foreach (var (frei, soll) in new (bool?, bool)[] { (true, true), (false, false), (null, false) }) Fall(97, $"frei {frei?.ToString() ?? "unbekannt"} ohne Route", Zielart.Frei, Tat(solo, frei: frei), soll);
            Fall(97, "ohne Seil, mit Seil", Zielart.OhneSeil, Tat(solo), false); Fall(97, "ohne Seil, ohne", Zielart.OhneSeil, Tat(solo, ohneSeil: true), true);
            Fall(97, "Bestzeit, keine", Zielart.Tempo, Tat(solo), false); Fall(97, "Bestzeit, ja", Zielart.Tempo, Tat(solo, schnell: true), true);
            Fall(97, "Leiter, nein", Zielart.Leiter, Tat(zwei), false); Fall(97, "Leiter, ja", Zielart.Leiter, Tat(zwei, leiter: true), true);
            foreach (var o in new[] { 0, 1, 2, 3 }) Fall(97, $"alle oben, {o} von 3", Zielart.AlleOben, Tat(Team(ich, 3), obenZahl: o), o == 3);
            Fall(97, "alle heil, alle leben", Zielart.Heil, Tat(Team(ich, 3)), true);
            var tot = p.Alle.First(x => !k.Bestand.Lebt(x) == false && x != ich); Fall(97, "alle heil, einer fehlt", Zielart.Heil, Tat(new[] { ich, 999999 }), false);
            // Spielraum um eins, mit echten Routen
            var paare = new List<(int Wer, object B, object R, double L)>();
            foreach (var x in klettern.Take(60)) foreach (var b in berge.Where(b => !(bool)Pr.E(b, "Expedition")!).Take(40)) { var r = Pr.M(pl, "LeichtesteRoute", Id(b)); if (r is null) continue; double l = (double)Pr.M(pl, "Luft", x, Pr.E(r, "Route"))!; if (l is > 0 and < 2) paare.Add((x, b, r, l)); }
            foreach (var q in new[] { paare.Where(x => x.L < 1).OrderByDescending(x => x.L).FirstOrDefault(), paare.FirstOrDefault(x => x.L == 1), paare.Where(x => x.L > 1).OrderBy(x => x.L).FirstOrDefault() })
                if (q.B is not null) p.P("PlanungZiele 97 frei ohne Angabe: ein Punkt Spielraum", $"Spielraum {q.L:0.###}", q.L >= 1, Z(q.Wer, leer with { Wie = Zielart.Frei }, Tat(new[] { q.Wer }, b: q.B, blick: q.R, route: (string)Pr.E(Pr.E(q.R, "Route")!, "Id")!)) is not null);
        });

        p.Versuch("Erste Frau und Erster aus dem Land", () =>
        {
            var chronik = (IList)Pr.E(ruhm, "_chronik")!; var am = (IDictionary)Pr.E(ruhm, "_chronikAm")!; var et = Art("Chronikeintrag");
            void Eintrag(Chronikart art, int wer, DateOnly tag) { chronik.Add(Activator.CreateInstance(et, new object[] { tag, art, Id(berg), "r", new[] { wer }, "" })); var l = (IList?)am[Id(berg)] ?? (IList)Activator.CreateInstance(am.GetType().GetGenericArguments()[1])!; am[Id(berg)] = l; l.Add(chronik.Count - 1); }
            void Weg() { am.Remove(Id(berg)); chronik.RemoveAt(chronik.Count - 1); }
            string Land(int w) => (string)Pr.E(Pr.M(bez, "Wer", w)!, "Land")!;
            var andereFrau = klettern.Last(x => x != frau && (bool)Pr.E(Pr.M(bez, "Wer", x)!, "Frau")!);
            var ef = leer with { Wie = Zielart.ErsteFrau };
            p.P("PlanungZiele 100 erste Frau", "Mann", false, Z(ich, ef, Tat(Team(ich, 1))) is not null);
            p.P("PlanungZiele 100 erste Frau", "Frau, noch keine oben", true, Z(frau, ef, Tat(new[] { frau })) is not null);
            Eintrag(Chronikart.ErsteFrau, frau, k.Heute); p.P("PlanungZiele 100 erste Frau", "Frau, sie selbst steht im Buch", true, Z(frau, ef, Tat(new[] { frau })) is not null); Weg();
            Eintrag(Chronikart.ErsteFrau, andereFrau, k.Heute); p.P("PlanungZiele 100 erste Frau", "Frau, eine andere steht im Buch", false, Z(frau, ef, Tat(new[] { frau })) is not null); Weg();
            var el = leer with { Wie = Zielart.ErsterAusDemLand };
            var landsmann = p.Alle.First(x => x != ich && Land(x) == Land(ich)); var fremd = p.Alle.First(x => Land(x) != Land(ich));
            foreach (var (wer, d, soll, n) in new[] { (landsmann, -1, false, "Landsmann am Tag davor"), (landsmann, 0, true, "Landsmann am selben Tag"), (landsmann, 1, true, "Landsmann danach"), (fremd, -1, true, "Fremder davor"), (ich, -1, true, "er selbst davor") })
            { Eintrag(Chronikart.Erstbesteigung, wer, k.Heute.AddDays(d)); p.P("PlanungZiele 100 Erster aus seinem Land", n, soll, Z(ich, el, Tat(Team(ich, 1))) is not null); Weg(); }
        });

        p.Versuch("Abhaken mit Zeitfenster", () =>
        {
            var geschafft = Meth("Geschafft"); var ziel = ((IEnumerable)Pr.E(R, "Ziele")!).Cast<object>().First(z => Convert.ToInt32(Pr.E(Pr.E(z, "Suche")!, "Fenster")) > 0 && Convert.ToInt32(Pr.E(Pr.E(z, "Suche")!, "Zahl")) >= 3);
            var s = (Zielsuche)Pr.E(ziel, "Suche")!; int fenster = s.Fenster; p.Info($"109 Fenster {fenster}");
            foreach (var d in new[] { -1, 0, 1 })
            {
                var v = Activator.CreateInstance(vorT, true)!; Pr.S(v, "Nr", Pr.E(ziel, "Nr")!); Pr.S(v, "Zahl", 10); var l = (List<(string Was, int Tag)>)Pr.E(v, "Geschafft")!; int tag = Heute();
                l.Add(("alt", tag - fenster + d)); var neu = Activator.CreateInstance(denk, true)!;
                p.Schritt(() => geschafft.Invoke(pl, new object[] { ich, neu, v, "neu", tag, false }));
                p.P("PlanungZiele 109 was zu lange her ist, fällt raus", $"alter Eintrag {fenster - d} Tage her, Fenster {fenster}", d >= 0, l.Any(x => x.Was == "alt"));
                p.Schritt(() => geschafft.Invoke(pl, new object[] { ich, neu, v, "neu", tag, false })); p.P("PlanungZiele 109 dasselbe zählt nur einmal", $"zweimal dasselbe, Abstand {d}", 1, l.Count(x => x.Was == "neu"));
            }
            var w = Activator.CreateInstance(vorT, true)!; Pr.S(w, "Nr", Pr.E(ziel, "Nr")!); var lw = (List<(string Was, int Tag)>)Pr.E(w, "Geschafft")!; var n2 = Activator.CreateInstance(denk, true)!;
            p.Schritt(() => geschafft.Invoke(pl, new object[] { ich, n2, w, "", Heute(), false })); p.P("PlanungZiele 109 leerer Eintrag zählt nicht", "nichts", 0, lw.Count);
        });

        p.Versuch("Wer welches Ziel haben kann", () =>
        {
            var nurM = Meth("Nur"); bool Nur(int w, string n, bool amBerg = false) => (bool)nurM.Invoke(pl, new object[] { w, leer with { Nur = n, Sonst = amBerg ? "" : "x" } })!;
            var alle = p.Alle.Where(x => kopf.Contains(x)).ToList();
            var proben = new (string Nur, Func<int, bool> Hat)[] {
                ("frau", x => (bool)Pr.E(Pr.M(bez, "Wer", x)!, "Frau")!), ("elternteil", x => k.Leute.Elternteil(x) > 0 || k.Beziehungen.Mentor(x) is not null), ("partner", x => k.Beziehungen.HatPartner(x)), ("kind", x => k.Beziehungen.Kinder(x) > 0),
                ("toter", x => k.Leute.Trauer(x) > 0), ("halbrente", x => k.Ruhm.Stand(x) == Karrierestand.Halbrente), ("schueler", x => k.Beziehungen.Schuetzlinge(x).Count > 0), ("rivale", x => k.Beziehungen.Rivalen(x).Any(r => k.Bestand.Lebt(r) && k.Ruhm.Ansehen(r) > k.Ruhm.Ansehen(x))) };
            foreach (var (n, hat) in proben)
            {
                var ja = alle.Where(hat).Take(3).ToList(); var nein = alle.Where(x => !hat(x)).Take(3).ToList(); p.Info($"177 {n}: mit {ja.Count}, ohne {nein.Count}");
                foreach (var x in ja) p.P("PlanungZiele 177 Ziel nur für bestimmte Leute", $"{n}, Person {x} hat es", true, Nur(x, n));
                foreach (var x in nein) p.P("PlanungZiele 177 Ziel nur für bestimmte Leute", $"{n}, Person {x} hat es nicht", false, Nur(x, n));
            }
            p.P("PlanungZiele 177 Ziel nur für bestimmte Leute", "ohne Einschränkung", true, Nur(ich, "")); p.P("PlanungZiele 177 Ziel nur für bestimmte Leute", "unbekannte Einschränkung", false, Nur(ich, "gibtesnicht"));
        });

        p.Versuch("Sammlungen zählen Altes mit", () =>
        {
            var fasse = Meth("Fasse"); var passt = pl.GetType().GetMethod("PasstBerg", Pr.F)!;
            var ziele = ((IEnumerable)Pr.E(R, "Ziele")!).Cast<object>().ToList();
            var sammel = ziele.First(z => { var s = (Zielsuche)Pr.E(z, "Suche")!; return s.Wie == Zielart.Egal && s.Fenster == 0 && s.Wand.Length == 0 && s.Zaehlt.Length == 0 && s.StufeAb == 0 && !s.Alle && s.Zahl >= 3 && s.Kleiner.Length == 0 && s.AmBerg; });
            var su = (Zielsuche)Pr.E(sammel, "Suche")!; var passend = berge.Where(b => (bool)passt.Invoke(pl, new object[] { ich, su, b })!).Select(Id).Take(su.Zahl + 3).ToList(); p.Info($"231 Zahl {su.Zahl}, passende Berge {passend.Count}");
            foreach (var n in new[] { 0, 1, su.Zahl - 2, su.Zahl - 1, su.Zahl, su.Zahl + 2 })
            {
                if (n > passend.Count) continue; var neu = Activator.CreateInstance(denk, true)!; var oben = (ICollection<string>)Pr.E(neu, "Oben")!; foreach (var id in passend.Take(n)) oben.Add(id);
                var v = fasse.Invoke(pl, new object[] { ich, neu, sammel, "" })!;
                p.P("PlanungZiele 231 Altes zählt, aber nie bis ganz voll", $"schon {n} passende, Ziel {su.Zahl}", Math.Min(n, su.Zahl - 1), ((ICollection)Pr.E(v, "Geschafft")!).Count);
            }
        });

        p.Versuch("Kleine Ziele", () =>
        {
            var kleine = Meth("KleineZiele"); var erneuere = Meth("ErneuereKleine"); int mit = 0;
            foreach (var w in klettern.Take(40))
            {
                foreach (var n in new[] { 0, 1, 2, 3 })
                {
                    var alt = kopf[w]!; var neu = Activator.CreateInstance(denk, true)!; kopf[w] = neu; var l = (IList)Pr.E(neu, "Kleine")!;
                    for (int i = 0; i < n; i++) { var v = Activator.CreateInstance(vorT, true)!; Pr.S(v, "Nr", -1 - i); Pr.S(v, "Seit", Heute()); l.Add(v); }
                    p.Schritt(() => kleine.Invoke(pl, new object[] { w, neu, Pr.M(pl, "Wesen", w)! }));
                    if (n >= 2) p.P("PlanungZiele 260 höchstens zwei kleine Ziele werden aufgefüllt", $"Person {w}, vorher {n}", n, l.Count); else if (l.Count == 2) { mit++; p.P("PlanungZiele 260 höchstens zwei kleine Ziele werden aufgefüllt", $"Person {w}, vorher {n}", 2, l.Count); } else p.Info($"260 Person {w} vorher {n} nachher {l.Count}");
                    kopf[w] = alt;
                }
                if (mit > 12) break;
            }
            int jahre = RI("VorausJahre"); var x = klettern.First(y => k.Ruhm.Stand(y) == Karrierestand.Aktiv); int altGrenze = Heute() - jahre * 365;
            foreach (var d in new[] { -1, 0, 1 })
            {
                var alt = kopf[x]!; var neu = Activator.CreateInstance(denk, true)!; kopf[x] = neu; var l = (IList)Pr.E(neu, "Kleine")!;
                for (int i = 0; i < 2; i++) { var v = Activator.CreateInstance(vorT, true)!; Pr.S(v, "Nr", -1 - i); Pr.S(v, "Seit", altGrenze + d); l.Add(v); }
                p.Schritt(() => erneuere.Invoke(pl, new object[] { x, neu, Pr.M(pl, "Wesen", x)! }));
                p.P("PlanungZiele 270 nach drei Jahren ohne Anlauf ist ein Ziel weg", $"seit {jahre} Jahren und {-d} Tagen unberührt", d >= 0, l.Cast<object>().Any(v => Convert.ToInt32(Pr.E(v, "Nr")) == -1));
                kopf[x] = alt;
            }
        });

        p.Versuch("Auslosen der kleinen Ziele", () =>
        {
            var kleine = Meth("KleineZiele"); int gleich = 0, n = 0;
            foreach (var w in klettern.Take(60))
            {
                var alt = kopf[w]!; var neu = Activator.CreateInstance(denk, true)!; kopf[w] = neu; var l = (IList)Pr.E(neu, "Kleine")!; var v0 = Activator.CreateInstance(vorT, true)!; Pr.S(v0, "Nr", -1); l.Add(v0);
                var wesen = (UInt128)Pr.M(pl, "Wesen", w)!; var erArt = Pr.M(pl, "Arten", w, neu);
                var wahl = ((IEnumerable)Pr.E(R, "Ziele")!).Cast<object>().Where(z => Convert.ToInt32(Pr.E(z, "Traum")) == 0 && ((UInt128)Pr.E(z, "Mag")! & wesen) != 0 && (bool)Meth("Nur").Invoke(pl, new object[] { w, Pr.E(z, "Suche")! })!)
                    .Select(z => (Z: z, G: (double)Pr.M(R, "Gewicht", z, wesen)!, Nr: Convert.ToInt32(Pr.E(z, "Nr")))).OrderByDescending(q => q.G).ThenBy(q => q.Nr)
                    .Where(q => !(bool)Pr.E(Pr.E(q.Z, "Suche")!, "AmBerg")! || ((IEnumerable)Meth("Erreichbar").Invoke(pl, new object?[] { w, q.Z, null }.Take(Meth("Erreichbar").GetParameters().Length).ToArray())!).Cast<object>().Any(b => (bool)Pr.M(pl, "BergFuerIhn", erArt, b, Pr.E(q.Z, "Suche"))!))
                    .Take(RI("Beste") + 3).ToList();
                if (wahl.Count < 2) { kopf[w] = alt; continue; }
                p.Wurf(pl, 4711 + w, 0); var z1 = Pr.E(pl, "_wuerfel"); double zufall = (double)Pr.M(z1!, "Random")!; p.Wurf(pl, 4711 + w, 0);
                double wurf = zufall * wahl.Sum(q => q.G); int soll = wahl[^1].Nr; foreach (var q in wahl) if ((wurf -= q.G) < 0) { soll = q.Nr; break; }
                p.Schritt(() => kleine.Invoke(pl, new object[] { w, neu, wesen }));
                n++; p.P("PlanungZiele 263 gelost wird nach Gewicht", $"Person {w}, {wahl.Count} zur Wahl, Los {zufall:0.###}", soll, l.Count > 1 ? Convert.ToInt32(Pr.E(l[1]!, "Nr")) : 0);
                kopf[w] = alt; if (n >= 25) break;
            }
        });

        p.Versuch("Wer gut genug ist", () =>
        {
            var tour = berge.Where(b => !(bool)Pr.E(b, "Expedition")!).Select(Id).Take(8).ToList(); var hoch = berge.Where(b => Hoch(b) >= 6000).Select(Id).Take(8).ToList(); var unter = berge.Where(b => Hoch(b) is < 6000 and > 4000).Select(Id).Take(4).ToList();
            var von = k.Heute.AddDays(3000); var bis = von.AddDays(10); int faelle = 0;
            foreach (var z in tour.Concat(hoch).Concat(unter))
            {
                var b = Pr.M(R, "Berg", z)!; var route = Pr.M(pl, "LeichtesteRoute", z); var r = route is null ? null : Pr.E(route, "Route");
                foreach (var fehlt in new[] { 0, 2 })
                {
                    var leute = klettern.Take(60).ToList(); var ist = k.Planung.GutGenugFuer(leute, z, r is null ? "" : (string)Pr.E(r, "Id")!, von, bis, fehlt);
                    var soll = leute.Where(w => (bool)Pr.M(pl, "Klettert", w)! && k.Leute.KannKlettern(w) && k.Ruhm.Stand(w) != Karrierestand.Rente && k.Fahrten.Frei(w, von, bis)).Where(w => { var kr = Pr.M(pl, "Kraefte", w)!; double luft = r is null ? 0 : (double)Pr.M(pl, "Luft", kr, r)!, ho = Convert.ToDouble(Pr.E(kr, "Hoehe")) - Convert.ToDouble(Pr.M(R, "HoeheBraucht", Pr.E(b, "Hoehe"))); return luft >= -fehlt && !(Hoch(b) >= 6000 && ho < -1); }).ToList();
                    faelle++; p.P("PlanungZiele 293 wer für die Route gut genug ist", $"{z} {Hoch(b)} m, darf fehlen {fehlt}, {soll.Count} von {leute.Count}", string.Join(",", soll.Order()), string.Join(",", ist.Order()));
                }
            }
        });

        p.Versuch("Nach einem Unglück zurück", () =>
        {
            var nach = Meth("NachUnglueck"); var tour = Id(berge.First(b => !(bool)Pr.E(b, "Expedition")! && !(bool)Pr.E(b, "Abenteuer")!));
            var wer = klettern.Where(x => (bool)Pr.M(R, "WillZurueck", Pr.M(pl, "Wesen", x))!).Take(2).ToList(); var nicht = klettern.Where(x => !(bool)Pr.M(R, "WillZurueck", Pr.M(pl, "Wesen", x))!).Take(2).ToList(); p.Info($"318 wollen zurück {wer.Count}, nicht {nicht.Count}");
            foreach (var w in wer.Concat(nicht)) foreach (var (n, schon) in new[] { (0, false), (1, false), (2, false), (3, false), (2, true) })
            {
                var alt = kopf[w]!; var neu = Activator.CreateInstance(denk, true)!; kopf[w] = neu; var l = (IList)Pr.E(neu, "Kleine")!;
                for (int i = 0; i < n; i++) { var v = Activator.CreateInstance(vorT, true)!; Pr.S(v, "Nr", -1 - i); if (schon && i == 1) Pr.S(v, "Berg", tour); l.Add(v); }
                p.Schritt(() => nach.Invoke(pl, new object[] { w, neu, tour })); var nrn = string.Join(",", l.Cast<object>().Select(v => Convert.ToInt32(Pr.E(v, "Nr"))));
                var ausgang = Enumerable.Range(0, n).Select(i => -1 - i).ToList(); if (wer.Contains(w) && !schon) { if (ausgang.Count >= 2) ausgang.RemoveAt(0); ausgang.Add(145); }
                p.P("PlanungZiele 318 nach dem Unglück verdrängt der Berg das älteste Ziel", $"Person {w}, vorher {n} Ziele{(schon ? ", Berg schon dabei" : "")}", string.Join(",", ausgang), nrn);
                kopf[w] = alt;
            }
        });

        p.Versuch("Muss vom Klettern leben", () =>
        {
            var muss = Meth("MussVerdienen"); var profis = p.Alle.Where(x => k.Geld.Beruf(x) == "PROFESSIONAL_CLIMBER").Take(4).ToList(); var andere = p.Alle.Where(x => k.Bestand.Lebt(x) && k.Geld.Beruf(x) is not ("PROFESSIONAL_CLIMBER" or "")).Take(2).ToList(); p.Info($"384 Profis {profis.Count}");
            void Konto(int n, int m) { var g = StandVon(k, n); Setze(g, "Seit", k.Heute); Setze(g, "Stand", m); Setze(g, "Summe", 0); }
            foreach (var w in profis)
            {
                var h = k.Geld.Haushalt(w); double grenze = RD("KnappMonate") * (h.Wohnkosten + h.Leben + h.Raten) - k.Geld.Klettergeld(w); int g = (int)Math.Ceiling(grenze);
                foreach (var m in new[] { g - 1, g, g + 1, 0 }) { Konto(w, m); p.P("PlanungZiele 384 Profi muss verdienen, wenn es knapp wird", $"Person {w}, Konto {k.Geld.Konto(w)}, Grenze {grenze:0}", k.Geld.Konto(w) < grenze, (bool)muss.Invoke(pl, new object[] { w })!); }
            }
            foreach (var w in andere) { Konto(w, -100000); p.P("PlanungZiele 384 Profi muss verdienen, wenn es knapp wird", $"Person {w} kein Profi, Schulden", false, (bool)muss.Invoke(pl, new object[] { w })!); }
        });
        p.Ende();
    }
}
