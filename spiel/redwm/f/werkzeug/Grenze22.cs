using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: Privatleben, Rest
    public static void Grenze22(int saat)
    {
        var p = new Pr(saat); var k = p.K; int ich = p.Ich; FragtSeiten.Fragt = true;
        var bez = p.T("Beziehungen"); var D = Pr.E(bez, "D")!; var ruhm = p.T("Ruhm"); var fragen = k.Fragen; var geld = p.T("Geld");
        var leben = Pr.E(bez, "_leben")!; object Leben(int n) => leben.GetType().GetProperty("Item")!.GetValue(leben, new object[] { n })!;
        object Z() => Pr.E(bez, "Z")!; double Dz(object o) => Convert.ToDouble(o);
        double DV(string a, string b) { int i = Array.IndexOf(_tn[a], b) + 1; object t = Pr.E(D, a)!; while (i > 7) { t = Pr.E(t, "Rest")!; i -= 7; } return Dz(Pr.E(t, "Item" + i)!); }
        void Mag(int a, int b, double s) { p.Schritt(() => Pr.M(bez, "Trage", a, b)); var c = Pr.M(bez, "Suche", a, b)!; Pr.S(c, "Sympathie", s); Pr.S(c, "Am", p.Tag); }
        int Offene(string art) => fragen.Offen.Count(f => f.Art.EndsWith("/" + art));
        void Leeren() => ((IDictionary)Pr.E(fragen, "_offen")!).Clear();
        bool ichFrau = k.Bestand[ich].Kletterer.Frau;
        var paare = p.Alle.Where(x => k.Bestand[x].Kletterer.Frau != ichFrau && k.Bestand.Alter(x) is > 22 and < 34 && !k.Beziehungen.HatPartner(x)).ToList();
        int er = paare[0];
        var Z0 = Z().GetType();
        void FrischesZ() { Pr.S(bez, "Z", Activator.CreateInstance(Z0, true)); Pr.S(Z(), "OffenGefragt", true); }
        void Allein(int n) { var l = Leben(n); Pr.S(l, "Partner", 0); Pr.S(l, "Stand", Enum.ToObject(Pr.E(l, "Stand")!.GetType(), 0)); Pr.S(l, "Heirat", 0); Pr.S(l, "WohntMit", false); ((IList)Pr.E(l, "Kinder")!).Clear(); ((IList)Pr.E(l, "WirdKind")!).Clear(); Pr.S(l, "Pause", 0); }
        void Paar() { Leeren(); Allein(ich); Allein(er); FrischesZ(); p.Schritt(() => Pr.M(bez, "WirdPaar", er)); Pr.S(Leben(ich), "WohntMit", true); Pr.S(Leben(er), "WohntMit", true); Leeren(); }
        void Befreunde(int a, int b) { p.Schritt(() => Pr.M(bez, "Trage", a, b)); var pa = Pr.M(bez, "NimmPaar", a, b)!; Pr.S(pa, "Stufe", Freundschaft.Freund); }

        p.Versuch("Ein Kletterer fragt den Spieler", () =>
        {
            var x = paare.First(x => (bool)Pr.M(bez, "StehtAuf", x, ichFrau)!); var gi = p.GebVon(ich); var gx = p.GebVon(x);
            double fest = (double)Pr.M(bez, "Fest", "nur_freund", x, DateOnly.FromDayNumber(1 + k.Heute.Year))!, nur = DV("Treffen", "NurFreund");
            var stufen = (Array)Pr.E(D, "Stufen")!; double sym = Dz(Pr.E(stufen.GetValue(0)!, "Sympathie") ?? 0);
            double abstand = Dz(Pr.E(Pr.E(D, "Kletterpaar")!, "Item2")!);
            p.Info($"Wert nur_freund {fest:0.000} gegen {nur}, Sympathie ab {sym}, Abstand {abstand}");
            var offen = Enum.Parse<Offen>("Beide");
            bool Fall(int alterIch, int tageIch, int alterEr, int tageEr, double s, Offen o = (Offen)3)
            {
                Leeren(); Allein(ich); Allein(x); FrischesZ(); Pr.S(Z(), "Offen", offen);
                p.Geb(ich, k.Heute.AddYears(-alterIch).AddDays(tageIch)); p.Geb(x, k.Heute.AddYears(-alterEr).AddDays(tageEr));
                Befreunde(x, ich); Mag(x, ich, s); Leeren();
                p.Schritt(() => Pr.M(bez, "WillDenSpielerTreffen", x)); return Offene("will_treffen") == 1;
            }
            bool wert = fest >= nur;
            foreach (var (t, soll) in new[] { (1, false), (0, true), (-1, true) })
            {
                p.P("Privatleben 229 Spieler erst ab 18", $"18 Jahre{-t:+0;-0;+0} Tage", soll && wert, Fall(18, t, 20, 0, 90));
                p.P("Privatleben 229 der andere erst ab 18", $"18 Jahre{-t:+0;-0;+0} Tage", soll && wert, Fall(20, 0, 18, t, 90));
            }
            int max = (int)Math.Floor(abstand * 365.25);
            foreach (var (d, soll) in new[] { (0, true), (max, true), (max + 1, false) })
                p.P("Privatleben 230 Altersabstand", $"{d} Tage bei höchstens {abstand} Jahren", soll && wert, Fall(40, 0, 40, -d, 90));
            foreach (var (s, soll) in new[] { (sym - .01, false), (sym, true), (sym + .01, true) })
                p.P("Privatleben 230 Sympathie reicht", $"{s} bei Schwelle {sym}", soll && wert, Fall(30, 0, 30, 0, s));
            p.P("Privatleben 230 wer nur Freund bleibt, fragt nicht", $"Wert {fest:0.000}, Schwelle {nur}", wert, Fall(30, 0, 30, 0, 90));
            p.Geb(ich, gi); p.Geb(x, gx); Leeren();
        });

        p.Versuch("Kopf reicht zum Zusammenziehen", () =>
        {
            int jahr = k.Heute.Year; int n = 0;
            foreach (var x in paare.Take(12))
            {
                er = x; Paar(); var z = Pr.M(bez, "Zuege", x)!; int kopf = (int)Pr.M(D, "EigenerKopf", z)!, latte = (int)Pr.M(D, "Latte", (string)Pr.M(bez, "Wohnland", x)!, jahr)!;
                foreach (var s in new[] { 79.99, 80.0, 80.01 })
                { Mag(x, ich, s); p.P("Privatleben 306 Kopf gegen Latte", $"Person {x}, Sympathie {s}: {kopf}+{(s >= 80 ? 1 : 0)} gegen {latte}", kopf + (s >= 80 ? 1 : 0) >= latte, (bool)Pr.M(bez, "KopfReicht", x)!); }
                n++;
            }
            er = paare[0];
        });

        p.Versuch("Unter dem Punkt", () =>
        {
            foreach (var (heirat, kinder) in new[] { (false, false), (true, false), (false, true), (true, true) })
            {
                Paar(); var l = Leben(ich);
                if (heirat) Pr.S(l, "Heirat", p.Tag - 400); if (kinder) ((IList)Pr.E(l, "Kinder")!).Add(p.Tag - 500);
                var z = Pr.M(bez, "Zuege", er)!; double punkt = (double)Pr.M(D, "Punkt", z, heirat ? (int?)DateOnly.FromDayNumber(p.Tag - 400).Year : null, kinder)!;
                foreach (var d in new[] { .01, 0, -.01 })
                {
                    Paar(); l = Leben(ich); if (heirat) Pr.S(l, "Heirat", p.Tag - 400); if (kinder) ((IList)Pr.E(l, "Kinder")!).Add(p.Tag - 500);
                    Mag(er, ich, punkt + d); p.Schritt(() => Pr.M(bez, "PruefeTrennung", false));
                    p.P("Privatleben 325 Punkt mit Ehe und Kindern", $"verheiratet {heirat}, Kinder {kinder}, Punkt {punkt}, Sympathie {punkt + d}", d < 0, (bool)Pr.E(Z(), "Gewarnt")!);
                    Leeren();
                }
            }
        });

        p.Versuch("Geld der letzten zwölf Monate", () =>
        {
            var bergkosten = ((IEnumerable)Pr.E(bez, "Bergkosten")!).Cast<string>().First();
            var buch = (IList)Pr.E(geld, "_buchungen")!; var alt = buch.Cast<object>().ToList();
            var g = (IList?)null; var grenze = k.Heute.AddMonths(-12);
            var altEr = er; er = paare.Take(40).OrderBy(x => { er = x; Paar(); Mag(x, ich, 50); return (int)Pr.M(bez, "GeldGrenze", ich, false)!; }).First(); Paar(); Mag(er, ich, 50); p.Info($"495 Partner {er}, Grenze {Pr.M(bez, "GeldGrenze", ich, false)}, Wohnung eigen {k.Geld.Haushalt(ich).Eigen}");
            foreach (var (t, soll) in new[] { (-1, false), (0, false), (1, true), (2, true) })
            {
                Paar(); Mag(er, ich, 50); buch.Clear(); buch.Add(new Buchung(grenze.AddDays(t), "Kredit", 10)); buch.Add(new Buchung(grenze.AddDays(t), bergkosten, -1_000_000));
                var st = StandVon(k, ich); Setze(st, "Stand", 0); Setze(st, "Seit", k.Heute);
                p.Schritt(() => Pr.M(bez, "GemeinsamesGeld"));
                var gl = (int[])Pr.E(Z(), "Geld")!;
                p.P("Privatleben 495 nur die letzten zwölf Monate", $"Ausgabe {t:+0;-0;+0} Tage neben der Grenze", soll, gl.Any(v => v == p.Tag));
                Leeren();
            }
            buch.Clear(); foreach (var x in alt) buch.Add(x); er = altEr;
        });

        p.Versuch("Zieht mit in der Nähe", () =>
        {
            var regelOrte = typeof(MountainMaster.Kern.Karriere.Leute.Leuteregeln).GetProperty("Orte", Pr.F)!.GetValue(Pr.E(p.T("Leute"), "R"))!;
            var liste = k.Kern.Anlage.Laender.SelectMany(land => (IEnumerable<string>)Pr.M(k.Kern.Anlage.Namen, "Orte", land)!).Distinct().ToList();
            var wer = k.Bestand[ich].Kletterer; string heimAlt = wer.Heimat; int n = 0;
            foreach (var heim in liste)
            {
                foreach (var o in liste)
                {
                    if (o == heim) continue; double km = (double)Pr.M(regelOrte, "Km", heim, o)!; if (km is <= 30 or > 50) continue;
                    Paar(); Pr.S(wer, "Heimat", heim); Mag(er, ich, 0);
                    p.P("Privatleben 511 bis 50 km immer", $"{heim} nach {o}, {km:0.0} km", true, (bool)Pr.M(bez, "ZiehtMit", ich, o)!); n++; break;
                }
                if (n >= 5) break;
            }
            Pr.S(wer, "Heimat", heimAlt);
        });

        p.Versuch("Zeltplatz ab zwei Tagen", () =>
        {
            var vm = k.Vormerkliste; 
            foreach (var tage in new[] { 0, 1, 2, 3 })
            {
                Paar(); var st = StandVon(k, ich); Setze(st, "Stand", 100000); Setze(st, "Seit", k.Heute);
                var von = k.Heute.AddDays(200 + tage * 20);
                Pr.S(Z(), "UrlaubBis", 0);
                var vorher = Pr.E(vm, "Anzahl"); bool ging = false; p.Schritt(() => ging = k.Beziehungen.FahrtZusammenWeg(von, tage, false, ""));
                var nachher = Pr.E(vm, "Anzahl");
                p.P("Privatleben 548 Zeltplatz erst ab zwei Tagen", $"{tage} Tage, ging {ging}", tage < 1 ? 0 : tage > 1 ? 2 : 1, Convert.ToInt32(nachher) - Convert.ToInt32(vorher));
            }
        });

        p.Versuch("Mitkommen bei langer Fahrt", () =>
        {
            int wochen = (int)DV("Mitkommen", "Wochen");
            var x = p.Alle.First(x => k.Bestand.Alter(x) is > 18 && !k.Beziehungen.HatPartner(x) && ((MountainMaster.Kern.Entscheiden.Wesen)Pr.M(bez, "Wesen", x)! & MountainMaster.Kern.Entscheiden.Wesen.Aengstlich) == 0 && ((MountainMaster.Kern.Entscheiden.Wesen)Pr.M(bez, "Wesen", x)! & (MountainMaster.Kern.Entscheiden.Wesen.Abenteuerlustig | MountainMaster.Kern.Entscheiden.Wesen.Gesellig)) != 0);
            er = x; var ziel = k.Fahrten.Alle.Where(f => f.Art == Fahrtart.Expedition).Select(f => f.Ziel).First();
            int i = 0;
            Fahrt Neue(int tage) { var ab = new DateOnly(k.Heute.Year + 2 + i++, 7, 1); return k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Expedition, ziel, "", ich, new[] { ich }, ab, tage)).Fahrt!; }
            foreach (var tage in new[] { wochen * 7 - 20, wochen * 7 - 6, wochen * 7 + 10, wochen * 7 + 30 })
            {
                var f = Neue(Math.Max(1, tage)); Paar(); Mag(er, ich, 90);
                int dauer = f.Rueckkehr.DayNumber - f.Abreise.DayNumber;
                p.Schritt(() => Pr.M(bez, "WillMitkommen", f));
                p.P("Privatleben 614 fragt erst bei mehr Wochen", $"{dauer} Tage bei Grenze {wochen * 7}", dauer > wochen * 7, Offene("mitkommen") == 1); Leeren();
            }
            foreach (var kinder in new[] { 0, 1 })
            {
                var f = Neue(wochen * 7 + 20); Paar(); Mag(er, ich, 90); if (kinder > 0) ((IList)Pr.E(Leben(ich), "Kinder")!).Add(p.Tag - 500);
                p.Schritt(() => Pr.M(bez, "WillMitkommen", f));
                p.P("Privatleben 622 mit Kind daheim keine Frage", $"{kinder} Kinder", kinder == 0, Offene("mitkommen") == 1); Leeren();
            }
            er = paare[0];
        });

        p.Versuch("Nach der Tour schwer verletzt", () =>
        {
            var leute = p.T("Leute"); var krank = Pr.E(leute, "_krank")!; var gt = krank.GetType().GetGenericArguments()[0]; var g = Pr.M(krank, "Finde", ich) ?? Activator.CreateInstance(gt, true)!; krank.GetType().GetProperty("Item")!.SetValue(krank, g, new object[] { ich });
            var ziel = k.Fahrten.Alle.Where(f => f.Art == Fahrtart.Tour).Select(f => f.Ziel).First(); var alt = Pr.E(g, "KrankBis")!;
            var f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, ziel, "", ich, new[] { ich }, k.Heute.AddYears(5), 3)).Fahrt!;
            foreach (var d in new[] { 0, 27, 28, 29 })
            {
                Paar(); Mag(er, ich, 90); Pr.S(Z(), "Ruhig", 4); Pr.S(Z(), "Gute", 1); Pr.S(g, "KrankBis", p.Tag + d);
                var gd = (IDictionary)Pr.E(Z(), "Gesagt")!; var vt = gd.GetType().GetGenericArguments()[1]; gd.Add(f.Nr, Activator.CreateInstance(vt, 1, Enum.ToObject(vt.GetGenericArguments()[1], 0)));
                p.Schritt(() => Pr.M(bez, "NachTourPrivat", f, Bergergebnis.Umgekehrt, new[] { ich }));
                p.P("Privatleben 678 schwer verletzt ab 28 Tagen", $"noch {d} Tage krank", d >= 28, Convert.ToInt32(Pr.E(Z(), "Gute")) == 0); Leeren();
            }
            Pr.S(g, "KrankBis", alt);
        });

        p.Versuch("Partner liest Zeitung", () =>
        {
            var zeitung = (IList)Pr.E(ruhm, "_zeitung")!; var alt = zeitung.Cast<object>().ToList();
            var ziel = k.Fahrten.Alle.Where(f => f.Art == Fahrtart.Tour).Select(f => f.Ziel).First(); var art = default(Newsart);
            foreach (var d in new[] { -61, -60, -59 })
            {
                Paar(); Mag(er, ich, 90); zeitung.Clear(); int xtag = p.Tag - 30;
                var m = new Zeitungsmeldung(DateOnly.FromDayNumber(xtag + d), art, MountainMaster.Kern.TextRef.Von("x"), ziel, new[] { ich }, false);
                zeitung.Add(new Zeitungsausgabe(k.Heute.Year, k.Heute.Month, new[] { m }));
                var unklar = (IList)Pr.E(Z(), "Unklar")!; unklar.Add((xtag, 1, 0, ziel));
                p.Schritt(() => Pr.M(bez, "LiestZeitung"));
                p.P("Privatleben 707 Meldung höchstens 60 Tage davor", $"Meldung {-d} Tage vor der Tour", d >= -60, unklar.Count == 0); Leeren();
            }
            foreach (var alter in new[] { 119, 120, 121 })
            {
                Paar(); Mag(er, ich, 90); zeitung.Clear(); var unklar = (IList)Pr.E(Z(), "Unklar")!; unklar.Add((p.Tag - alter, 1, 0, ziel));
                p.Schritt(() => Pr.M(bez, "LiestZeitung"));
                p.P("Privatleben 706 nach 120 Tagen vergessen", $"Tour vor {alter} Tagen", alter > 120, unklar.Count == 0); Leeren();
            }
            zeitung.Clear(); foreach (var x in alt) zeitung.Add(x);
        });
        FragtSeiten.Fragt = false;
        p.Ende();
    }
}
