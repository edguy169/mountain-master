using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: Privatleben
    static readonly Dictionary<string, string[]> _tn = new() {["Treffen"] = new[] {"Begegnung","AbAlter","Gut","Mittel","Schlecht","Schief","Paar","Vorbei","Wochen","Treffen","NurFreund","NachMonaten","Eigene"},["Gefahr"] = new[] {"Touren","Mehr","BekanntTouren","BekanntJahre","KindMinus","EinmalInMonaten","GrosseWand","Seilfels","Ruhm"},["Heirat"] = new[] {"Sympathie","MonateZusammen","KindSympathie","KindAnsprechen"},["Umzug"] = new[] {"SelbesLand","Sprache","Fremd"},["Mitkommen"] = new[] {"Wochen","Ja","Nein"}};
    public static void Grenze21(int saat)
    {
        var p = new Pr(saat); var k = p.K; int ich = p.Ich;
        var bez = p.T("Beziehungen"); var D = Pr.E(bez, "D")!; var ruhm = p.T("Ruhm"); var fragen = k.Fragen;
        var leben = Pr.E(bez, "_leben")!; object Leben(int n) => leben.GetType().GetProperty("Item")!.GetValue(leben, new object[] { n })!;
        object Z() => Pr.E(bez, "Z")!; int I(object o, string n) => Convert.ToInt32(Pr.E(o, n)); double Dz(object o) => Convert.ToDouble(o);
        object DT(string a) => Pr.E(D, a)!; double DV(string a, string b) { int i = Array.IndexOf(_tn[a], b) + 1; object t = DT(a); while (i > 7) { t = Pr.E(t, "Rest")!; i -= 7; } return Dz(Pr.E(t, "Item" + i)!); }
        void Mag(int a, int b, double s) { p.Schritt(() => Pr.M(bez, "Trage", a, b)); var c = Pr.M(bez, "Suche", a, b)!; Pr.S(c, "Sympathie", s); Pr.S(c, "Am", p.Tag); }
        int Offene(string art) => fragen.Offen.Count(f => f.Art.EndsWith("/" + art));
        void Leeren() { var o = Pr.E(fragen, "_offen")!; ((IDictionary)o).Clear(); }
        var ichGeb = p.GebVon(ich);
        bool ichFrau = k.Bestand[ich].Kletterer.Frau;
        var paare = p.Alle.Where(x => k.Bestand[x].Kletterer.Frau != ichFrau && k.Bestand.Alter(x) is > 22 and < 34 && !k.Beziehungen.HatPartner(x)).ToList();
        int er = paare[0];
        var Z0 = Z().GetType();
        void FrischesZ() { Pr.S(bez, "Z", Activator.CreateInstance(Z0, true)); Pr.S(Z(), "OffenGefragt", true); }
        void Allein(int n) { var l = Leben(n); Pr.S(l, "Partner", 0); Pr.S(l, "Stand", Enum.ToObject(Pr.E(l, "Stand")!.GetType(), 0)); Pr.S(l, "Heirat", 0); Pr.S(l, "WohntMit", false); ((IList)Pr.E(l, "Kinder")!).Clear(); ((IList)Pr.E(l, "WirdKind")!).Clear(); Pr.S(l, "Pause", 0); }
        void Paar() { Leeren(); Allein(ich); Allein(er); FrischesZ(); p.Schritt(() => Pr.M(bez, "WirdPaar", er)); Pr.S(Leben(ich), "WohntMit", true); Pr.S(Leben(er), "WohntMit", true); Leeren(); }

        er = paare.OrderBy(x => (int)Pr.M(D, "RuhigBis", Pr.M(bez, "Zuege", x))!).First(); p.Info($"Partner {er}, hält ruhig aus bis Stufe {Pr.M(D, "RuhigBis", Pr.M(bez, "Zuege", er))}");
        p.Versuch("TagPrivat ab Alter", () =>
        {
            int ab = (int)DV("Treffen", "AbAlter"); Allein(ich); FrischesZ();
            foreach (var (t, soll) in new[] { (1, false), (0, true), (-1, true) })
            { p.Geb(ich, k.Heute.AddYears(-ab).AddDays(t)); Pr.S(Z(), "OffenGefragt", false); p.Schritt(() => Pr.M(bez, "TagPrivat", ich)); p.P("Privatleben 137 erst ab dem Alter gefragt", $"{ab} Jahre{-t:+0;-0;+0} Tage", soll, (bool)Pr.E(Z(), "OffenGefragt")!); Leeren(); }
            p.Geb(ich, ichGeb);
        });

        p.Versuch("Wer klettert oder berühmt ist, muss nichts erzählen", () =>
        {
            FragtSeiten.Fragt = true; double paarAb = DV("Treffen", "Paar"), schwelle = DV("Gefahr", "Ruhm");
            var namen = Pr.E(ruhm, "_name")!; var n = namen.GetType().GetProperty("Item")!.GetValue(namen, new object[] { ich })!;
            var art = k.Bestand[er]; var artAlt = art.Art;
            void Fall(Personenart a, double r, string name)
            {
                Leeren(); Allein(ich); Allein(er); FrischesZ(); Pr.S(art, "Art", a); Pr.S(n, "Ruhm", r); Pr.S(n, "Jahr", k.Heute.Year);
                var t = (IList)Pr.E(Z(), "Touren")!; for (int i = 0; i < 4; i++) t.Add((p.Tag - 5, 4, 5));
                Pr.S(Z(), "Schwarm", er); Mag(er, ich, paarAb + 1);
                p.Schritt(() => Pr.M(bez, "WieWeiter"));
                bool soll = !(a == Personenart.Kletterer || r >= schwelle);
                p.P("Privatleben 170 erzählen muss nur, wen man nicht kennt", name, soll, Offene("was_machst_du") == 1);
            }
            var kein = Enum.GetValues<Personenart>().First(x => x != Personenart.Kletterer);
            Fall(kein, schwelle - .01, "kein Kletterer, knapp unter dem Ruhm"); Fall(kein, schwelle, "kein Kletterer, genau der Ruhm"); Fall(kein, schwelle + .01, "kein Kletterer, knapp darüber"); Fall(kein, 0, "kein Kletterer, Ruhm 0"); Fall(Personenart.Kletterer, 0, "Kletterer, Ruhm 0");
            Pr.S(art, "Art", artAlt); Pr.S(n, "Ruhm", 0.0); FragtSeiten.Fragt = false; Leeren();
        });

        p.Versuch("Will der Partner Kinder", () =>
        {
            double will = (double)Pr.M(D, "WillKind", k.Heute.Year)!; int ja = 0;
            foreach (var s in new[] { p.Saat(r => r < will), p.Saat(r => r >= will), p.Saat(r => r < .02), p.Saat(r => r > .98) })
            {
                Leeren(); Allein(ich); Allein(er); FrischesZ(); var r = p.Wurf(bez, s, 1)[0];
                p.Schritt(() => Pr.M(bez, "WirdPaar", er));
                p.P("Privatleben 212 Kinderwunsch nach der Jahreszahl", $"Wurf {r:0.000}, Anteil {will:0.00}", r < will, (bool)Pr.E(Z(), "PartnerWill")!); ja++;
            }
        });

        p.Versuch("Nur ein Freund", () =>
        {
            double schwelle = DV("Treffen", "NurFreund"); var nur = (object)D; var feld = D.GetType().GetField("<Treffen>k__BackingField", Pr.F)!; var alt = feld.GetValue(D)!;
            var x = paare.First(x => (bool)Pr.M(bez, "StehtAuf", x, ichFrau)!);
            double fest = (double)Pr.M(bez, "Fest", "nur_freund", x, DateOnly.FromDayNumber(1 + k.Heute.Year))!;
            foreach (var (s, soll, n) in new[] { (fest - 1e-9, Privatantwort.Ja, "Schwelle knapp unter dem Wert"), (fest, Privatantwort.Ja, "Schwelle genau der Wert"), (fest + 1e-9, Privatantwort.Nein, "Schwelle knapp darüber") })
            {
                Allein(ich); Allein(x); FrischesZ(); Leeren(); p.Schritt(() => Pr.M(bez, "Trage", ich, x));
                var paarObj = Pr.M(bez, "FindePaar", ich, x);
                if (paarObj is null) p.Schritt(() => paarObj = Pr.M(bez, "NimmPaar", ich, x));
                Pr.S(paarObj!, "Stufe", Freundschaft.Freund);
                var neu = alt; var r = Pr.E(neu, "Rest")!; var f4 = r.GetType().GetField("Item4")!; f4.SetValue(r, s); neu.GetType().GetField("Rest")!.SetValue(neu, r); feld.SetValue(D, neu);
                var a = Privatantwort.GehtNicht; p.Schritt(() => a = k.Beziehungen.FragtNachTreffen(x)); feld.SetValue(D, alt);
                p.P("Privatleben 223 wer darunter liegt, bleibt Freund", $"{n}, Wert {fest:0.000}", soll, a);
            }
        });

        p.Versuch("Kinderwunsch und Geburt", () =>
        {
            Paar(); var l = Leben(ich); var le = Leben(er); int mutter = (int)Pr.E(bez, "Mutter")!;
            double monat = (double)Pr.M(D, "SchwangerImMonat", k.Bestand.Alter(mutter))!, sym = DV("Heirat", "KindSympathie");
            foreach (var s in new[] { p.Saat(r => r < monat), p.Saat(r => r >= monat && r < monat + .05) })
            {
                var wk = (IList)Pr.E(Leben(mutter), "WirdKind")!; wk.Clear(); Pr.S(Z(), "Kinderwunsch", true); Pr.S(Z(), "Angesprochen", true); Mag(er, ich, sym + 5);
                var r = p.Wurf(bez, s, 1)[0]; p.Schritt(() => Pr.M(bez, "KinderWollen"));
                p.P("Privatleben 400 Schwanger nur im Anteil des Monats", $"Wurf {r:0.000}, Anteil {monat:0.000}", r < monat, wk.Count == 1); wk.Clear();
            }
        });

        p.Versuch("Partneranzeige", () =>
        {
            Paar(); var l = Leben(ich); double wg = DV_(D, "WiederGut");
            Pr.S(l, "Heirat", 0); int kd = (int)Pr.M(bez, "KinderDaheim", l)!;
            double punkt = (double)Pr.M(D, "Punkt", Pr.M(bez, "Zuege", er), null, kd > 0)!;
            p.Info($"Punkt {punkt}, wieder gut ab {wg} darüber");
            string Wort(double s) { Mag(er, ich, s); return ((IEnumerable)Pr.E(Pr.E(bez, "Partner")!, "Wuensche")!).Cast<object>().Last().ToString()!; }
            int Stufe(double s) { var t = Wort(s); foreach (var i in "43210") if (t.Contains("partner_" + i)) return i - '0'; return -1; }
            foreach (var s in new[] { 100.0, 80.01, 80, 79.99, 65.01, 65, 64.99, punkt + wg + .01, punkt + wg, punkt + wg - .01, punkt, punkt - .01, 0 })
            {
                int soll = s >= 80 ? 4 : s >= 65 ? 3 : s >= punkt + wg ? 2 : s >= punkt ? 1 : 0;
                p.P("Privatleben 412 Stimmung des Partners", $"Sympathie {s}", soll, Stufe(s));
            }
            var wk = (IList)Pr.E(Leben((int)Pr.E(bez, "Mutter")!), "WirdKind")!;
            foreach (var (t, soll) in new[] { (0, false), (1, true), (244, true), (245, false), (246, false) })
            { wk.Clear(); wk.Add(p.Tag + t); var pa = Pr.E(bez, "Partner")!; p.P("Privatleben 414 Kind angekündigt", $"Geburt in {t} Tagen", soll, Pr.E(pa, "KindErwartet") is not null); }
            wk.Clear();
            foreach (var (mit, allein, soll) in new[] { (true, 0, true), (true, 1, false), (false, 0, false) })
            { Pr.S(l, "WohntMit", mit); Pr.S(Z(), "AlleinSeit", allein); p.P("Privatleben 414 wohnt zusammen", $"WohntMit {mit}, getrennt wohnend seit {allein}", soll, (bool)Pr.E(Pr.E(bez, "Partner")!, "WohntMit")!); }
        });

        p.Versuch("Wir wollen ein Kind", () =>
        {
            Paar(); var frage = Enum.Parse<Privatfrage>("WirWollenEinKind"); var l = Leben(ich);
            Privatantwort F(Privatfrage q) { var a = Privatantwort.GehtNicht; p.Schritt(() => a = k.Beziehungen.Frage(q)); return a; }
            var geb = p.GebVon(er); int mutter = (int)Pr.E(bez, "Mutter")!; var mg = p.GebVon(mutter);
            Mag(er, ich, DV("Heirat", "KindSympathie") + 5); Pr.S(Z(), "PartnerWill", true);
            foreach (var alter in new[] { 20, 30, 40, 44, 45, 46, 50, 60 })
            { p.Geb(mutter, k.Heute.AddYears(-alter).AddDays(-10)); double m = (double)Pr.M(D, "SchwangerImMonat", alter)!; p.P("Privatleben 434 Kinderwunsch nur, wenn noch möglich", $"Mutter {alter}, Anteil {m:0.000}", m > 0, F(frage) != Privatantwort.GehtNicht); }
            p.Geb(mutter, mg);
            var wieder = Enum.Parse<Privatfrage>("MutterArbeitetWieder"); var kinder = (IList)Pr.E(l, "Kinder")!;
            kinder.Clear(); p.P("Privatleben 439 Arbeit wieder nur mit Kind", "kein Kind", false, F(wieder) != Privatantwort.GehtNicht);
            kinder.Add(p.Tag - 400);
            foreach (var (d, soll) in new[] { (1, false), (0, true), (-1, true) }) { Pr.S(Leben(mutter), "Pause", p.Tag + d); p.P("Privatleben 439 nicht in der Babypause", $"Pause bis heute{d:+0;-0;+0} Tage", soll, F(wieder) != Privatantwort.GehtNicht); }
            kinder.Clear(); Pr.S(Leben(mutter), "Pause", 0);
        });

        p.Versuch("Zieht mit um", () =>
        {
            Paar(); var l = Leben(ich);
            var orte = k.Kern.Anlage; var orteK = typeof(MountainMaster.Kern.Karriere.Leute.Leuteregeln).GetProperty("Orte") ?? null;
            var regelOrte = Pr.E(Pr.E(p.T("Leute"), "R") ?? Pr.E(p.T("Leute"), "Regeln")!, "Orte")!;
            string heim = k.Bestand[ich].Kletterer.Heimat;
            var liste = k.Kern.Anlage.Laender.SelectMany(land => ((IEnumerable<string>)Pr.M(k.Kern.Anlage.Namen, "Orte", land)!)).Distinct().ToList();
            var nah = liste.Select(o => (o, km: (double)Pr.M(regelOrte, "Km", heim, o)!)).Where(x => x.km > 0).OrderBy(x => Math.Abs(x.km - 50)).Take(40).ToList();
            var h = k.Geld.Haushalt(ich);
            foreach (var (o, km) in new[] { nah.Where(x => x.km <= 50).OrderByDescending(x => x.km).FirstOrDefault(), nah.Where(x => x.km > 50).OrderBy(x => x.km).FirstOrDefault() })
            {
                if (o is null) continue; Mag(er, ich, 0);
                bool mit = (bool)Pr.M(bez, "ZiehtMit", ich, o)!;
                if (km <= 50) p.P("Privatleben 511 in der Nähe immer", $"{km:0.0} km", true, mit); else p.Info($"511 {km:0.0} km ergibt {mit}");
            }
            var gebiet = liste.Select(o => (o, km: (double)Pr.M(regelOrte, "Km", heim, o)!)).Where(x => x.km > 60).ToList();
            int selbes = (int)DV("Umzug", "SelbesLand"), sprache = (int)DV("Umzug", "Sprache"), fremd = (int)DV("Umzug", "Fremd");
            var landVon = (string o) => (string)Pr.M(bez, "LandVon", o, k.Bestand[ich].Kletterer.Land)!;
            string hier = (string)Pr.M(bez, "Wohnland", ich)!;
            foreach (var (o, _) in new[] { gebiet.First(x => landVon(x.o) == hier), gebiet.FirstOrDefault(x => landVon(x.o) != hier && (bool)Pr.M(D, "SelbeSprache", hier, landVon(x.o))!), gebiet.FirstOrDefault(x => landVon(x.o) != hier && !(bool)Pr.M(D, "SelbeSprache", hier, landVon(x.o))!) })
            {
                if (o is null) continue; string dort = landVon(o); bool sp = hier == dort || (bool)Pr.M(D, "SelbeSprache", hier, dort)!;
                foreach (var s in new[] { 79.99, 80.0 })
                foreach (var kind in new[] { -1, 5, 6, 17, 18 })
                {
                    Mag(er, ich, s); var kinder = (IList)Pr.E(l, "Kinder")!; kinder.Clear(); if (kind >= 0) kinder.Add(p.Tag - (int)(kind * 365.25) - 30);
                    var z = Pr.M(bez, "Zuege", er); bool schul = kind is >= 6 and < 18; bool eigen = (bool)Pr.E(h, "Eigen")!;
                    int punkte = (int)Pr.M(D, "Umzugspunkte", z)! + (s >= 80 ? 1 : 0) - (schul ? 1 : 0) - (eigen && !(bool)Pr.M(bez, "LebtLieber", z)! ? 1 : 0);
                    int braucht = hier == dort ? selbes : sp ? sprache : fremd;
                    p.P("Privatleben 518 und 519 Punkte gegen Schwelle", $"{hier} nach {dort}, Sympathie {s}, Kind {kind}: {punkte} von {braucht}", punkte >= braucht, (bool)Pr.M(bez, "ZiehtMit", ich, o)!);
                    kinder.Clear();
                }
            }
        });

        p.Versuch("Wie gefährlich eine Fahrt klingt", () =>
        {
            var ziel = k.Regeln.Berge.Finde(k.Fahrten.Alle.First().Ziel)!; var ab = new DateOnly(k.Heute.Year, 7, 1);
            foreach (var tage in new[] { 0, 1, 27, 28, 29 }) foreach (var leute in new[] { 1, 2 })
            {
                int soll = (int)Pr.M(D, "Klingt", ziel.Hoehe, tage / 7.0, false, Pr.M(D, "VieleTote", ziel.Id, k.Ruhm.ToteAm(ziel.Id)), k.Regeln.Jahreszeiten.Winterbegehung(ziel.Breite, ab), leute == 1, false, 0.0, 0.0)!;
                p.P("Privatleben 574 Dauer und Alleingang gehen ein", $"{tage} Tage, {leute} Leute", soll, (int)Pr.M(bez, "Klingt", ziel.Id, "", ab, ab.AddDays(tage), leute)!);
            }
        });

        p.Versuch("Was sagt die Familie", () =>
        {
            Paar(); var l = Leben(ich);
            foreach (var s in new[] { 40.0, 100.0 })
            {
                Mag(er, ich, s); var von = k.Heute.AddDays(10);
                double vorher = (int)Pr.M(bez, "WegTage", ich, l)! / 30.44, darf = (double)Pr.M(D, "Wegbleiben", Pr.M(bez, "Zuege", er), s, (bool)Pr.M(bez, "KleinesKind", l)!)!;
                var grenzen = new List<(int t, Familienantwort a)>(); var falsch = 0;
                for (int t = 0; t <= 500; t++)
                {
                    double weg = ((int)Pr.M(bez, "WegTage", ich, l)! + t) / 30.44, minus = (double)Pr.M(D.GetType(), "ZuLangeWeg", weg - darf)! - (double)Pr.M(D.GetType(), "ZuLangeWeg", vorher - darf)!;
                    var soll = minus <= 0 ? Familienantwort.Einverstanden : minus <= 10 ? Familienantwort.Ungern : Familienantwort.Streit;
                    var ist = k.Beziehungen.WasSagtDieFamilie(ich, "", von, von.AddDays(t));
                    if (ist != soll) falsch++; if (grenzen.Count == 0 || grenzen[^1].a != ist) grenzen.Add((t, ist));
                }
                p.P("Privatleben 584 Grenze zwischen Ja, ungern und Streit", $"Sympathie {s}, 0 bis 500 Tage, Wechsel bei {string.Join(", ", grenzen.Select(x => $"{x.t} {x.a}"))}", 0, falsch);
            }
        });

        p.Versuch("Partner und Gefahr beim Planen", () =>
        {
            FragtSeiten.Fragt = true; double schwelle = DV("Gefahr", "Ruhm");
            var namen = Pr.E(ruhm, "_name")!; var n = namen.GetType().GetProperty("Item")!.GetValue(namen, new object[] { ich })!;
            var art = k.Bestand[er]; var artAlt = art.Art; var kein = Enum.GetValues<Personenart>().First(x => x != Personenart.Kletterer);
            var ab = new DateOnly(k.Heute.Year + 1, 7, 1);
            var ziel = k.Fahrten.Alle.Where(x => x.Art == Fahrtart.Expedition).Select(x => x.Ziel).First();
            var f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Expedition, ziel, "", ich, new[] { ich }, ab, 60)).Fahrt!;
            foreach (var (a, r, name) in new[] { (kein, schwelle - .01, "knapp unter dem Ruhm"), (kein, schwelle, "genau der Ruhm"), (kein, schwelle + .01, "knapp darüber"), (kein, 0.0, "Ruhm 0"), (Personenart.Kletterer, 0.0, "Kletterer") })
            {
                Paar(); Pr.S(art, "Art", a); Pr.S(n, "Ruhm", r); Pr.S(n, "Jahr", k.Heute.Year); Pr.S(Z(), "Ruhig", 0); Mag(er, ich, 70);
                p.Schritt(() => Pr.M(bez, "ErfaehrtPlan", f));
                bool soll = !(a == Personenart.Kletterer || r >= schwelle);
                p.P("Privatleben 595 fragt nur, wer es nicht ohnehin weiß", name, soll, Offene("gefahr") == 1);
            }
            Pr.S(art, "Art", artAlt); Pr.S(n, "Ruhm", 0.0); Leeren();
            int wochen = (int)DV("Mitkommen", "Wochen"); var w = Pr.M(bez, "Wesen", er)!; p.Info($"Mitkommen ab mehr als {wochen} Wochen, Wesen {w}");
        });
        FragtSeiten.Fragt = false;
        p.Ende();
    }
    static double DV_(object o, string n) => Convert.ToDouble(Pr.E(o, n));
}
