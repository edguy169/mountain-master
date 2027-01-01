using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: Partnerschaft
    public static void Grenze10(int saat)
    {
        const BindingFlags F = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        int ok = 0, nein = 0;
        void P(string stelle, string fall, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{stelle}\t{fall}\tsoll {soll}\tist {ist}"); }
        FragtSeiten.Fragt = false; var w = Welt.Neu(saat, 400); w.K.Weiter(200); var k = w.K; int ich = w.Ich;
        var bez = Thema(k, "Beziehungen"); var bt = bez.GetType(); var D = Feld(bez, "D");
        object? M(object o, string n, params object?[] a) => o.GetType().GetMethods(F).First(m => m.Name == n && m.GetParameters().Length == a.Length && m.GetParameters().Select((p, i) => a[i] is null || (Nullable.GetUnderlyingType(p.ParameterType) ?? p.ParameterType).IsInstanceOfType(a[i])).All(x => x)).Invoke(o, a);
        object? E(object o, string n) => o.GetType().GetProperty(n, F)?.GetValue(o) ?? o.GetType().GetField(n, F)!.GetValue(o);
        void Schritt(Action a) => k.Verteiler.Schritt(a);
        void Versuch(string name, Action a) { try { a(); } catch (Exception x) { var e = x; while (e.InnerException is not null) e = e.InnerException; Console.WriteLine($"TESTFEHLER\t{name}: {e.Message} {e.StackTrace?.Split('\n')[0]}"); } }
        int Tag() => k.Heute.DayNumber;
        void En(object o, string n, string v) { var f = o.GetType().GetField(n, F)!; f.SetValue(o, Enum.Parse(f.FieldType, v)); }
        var spieler = k.Bestand[ich].Kletterer;
        if (k.Bestand.Alter(ich) < 25) Setze(spieler, "Geburtstag", k.Heute.AddYears(-30));
        var er = k.Bestand.Lebende.First(p => p.Nummer != ich && k.Bestand.Alter(p.Nummer) is > 25 and < 35 && p.Kletterer.Frau != spieler.Frau && !k.Beziehungen.HatPartner(p.Nummer) && k.Beziehungen.Kinder(p.Nummer) == 0).Nummer;
        var leben = (object)Feld(bez, "_leben");
        object Leben(int n) => leben.GetType().GetProperty("Item")!.GetValue(leben, new object[] { n })!;
        var ichL = Leben(ich);
        En(ichL, "Stand", "Allein");
        Schritt(() => M(bez, "WirdPaar", er));
        object Z() => E(bez, "Z")!;
        // Beide kennen sich, Sympathie setzen
        void Mag(double s)
        {
            Schritt(() => M(bez, "Trage", er, ich));
            var kontakt = M(bez, "Suche", er, ich)!; Setze(kontakt, "Sympathie", s); Setze(kontakt, "Am", Tag());
        }
        Console.WriteLine($"info\tSpieler {ich}, Partner {er}, Stand {Feld(ichL, "Stand")}");

        Versuch("Heiraten und Kind", () =>
        {
            var heirat = E(D, "Heirat")!; double symp = Convert.ToDouble(E(heirat, "Item1")), kind = Convert.ToDouble(E(heirat, "Item3"));
            var z = M(bez, "Zuege", er)!; bool ohne = (bool)M(D, "BrauchtKeineHochzeit", z, k.Heute.Year)!; double jahre = (double)M(D, "SagtJaNach", z, (double)k.Heute.Year)!;
            Console.WriteLine($"info\tHeirat ab {symp}, Kind ab {kind}, Ja nach {jahre} Jahren (ohne Wartezeit {ohne})");
            void Neu2(int seitTage, double s) { En(ichL, "Stand", "Zusammen"); Setze(ichL, "WohntMit", true); Setze(ichL, "Heirat", 0); Setze(ichL, "Partner", er); Setze(ichL, "Seit", Tag() - seitTage); En(Leben(er), "Stand", "Zusammen"); Setze(Leben(er), "Heirat", 0); Setze(Leben(er), "Partner", ich); Mag(s); }
            int lang = 20 * 366;
            foreach (var (s, soll) in new[] { (symp - .01, "Nein"), (symp, "Ja") }) { Neu2(lang, s); Privatantwort a = default; Schritt(() => a = k.Beziehungen.Frage(Privatfrage.Heiraten)); P("Privatleben 431 Antrag ab Sympathie", $"Sympathie {s}", soll, a.ToString()); }
            if (!ohne) { int tage = (int)Math.Ceiling(jahre * 365.25); foreach (var (t, soll) in new[] { (tage - 1, "Nein"), (tage + 1, "Ja") }) { Neu2(t, 100); Privatantwort a = default; Schritt(() => a = k.Beziehungen.Frage(Privatfrage.Heiraten)); P("Privatleben 431 Antrag nach Jahren", $"{t} Tage zusammen, nötig {jahre} Jahre", soll, a.ToString()); } }
            else Console.WriteLine("info\tdieser Partner braucht keine Wartezeit");
            foreach (var (s, will, soll) in new[] { (kind - .01, true, "Nein"), (kind, true, "Ja"), (kind, false, "Nein") }) { Neu2(lang, s); Setze(Z(), "PartnerWill", will); Privatantwort a = default; Schritt(() => a = k.Beziehungen.Frage(Privatfrage.WirWollenEinKind)); P("Privatleben 435 Kinderwunsch ab Sympathie", $"Sympathie {s}, Partner will {will}", soll, a.ToString()); }
        });

        Versuch("Zuhause bei den Kindern", () =>
        {
            var ml = E(D, "Mutterlohn")!; double vollAb = Convert.ToDouble(E(ml, "Item2"));
            var kinder = (ICollection<int>)Feld(ichL, "Kinder"); var fort = (ICollection<int>)Feld(ichL, "Fort");
            En(ichL, "Stand", "Verheiratet"); Setze(ichL, "Partner", er); Setze(ichL, "Pause", 0); Setze(Leben(er), "Pause", 0); Setze(ichL, "ArbeitetWieder", !spieler.Frau ? true : false); Setze(Z(), "VaterZuhause", !spieler.Frau);
            foreach (var (jahre, soll) in new[] { (vollAb - .02, true), (vollAb + .02, false) })
            { kinder.Clear(); fort.Clear(); kinder.Add(Tag() - (int)Math.Round(jahre * 365.25)); P("Privatleben 450 ab Alter des Jüngsten wieder Lohn", $"Jüngstes {jahre:0.##}, Grenze {vollAb}", soll, k.Beziehungen.BleibtZuhause(ich)); }
            kinder.Clear(); P("Privatleben 450 ab Alter des Jüngsten wieder Lohn", "kein Kind", false, k.Beziehungen.BleibtZuhause(ich));
            var kindBis = (int)E(E(D, "Geburt")!, "Item5")!;
            foreach (var (tage, soll) in new[] { (-1, false), (0, false), (1, true) })
            { int g = k.Heute.AddYears(-kindBis).DayNumber + tage; P("Familie 251 bis wann Kind", $"geboren an der Grenze{tage:+0;-0;+0} Tage", soll, (bool)M(bez, "Klein", g)!); kinder.Clear(); kinder.Add(g); P("Familie 253 Kinder daheim", $"geboren an der Grenze{tage:+0;-0;+0} Tage", soll ? 1 : 0, (int)M(bez, "KinderDaheim", ichL)!); }
            kinder.Clear(); kinder.Add(Tag() - 400); fort.Add(Tag() - 400); P("Familie 253 Kinder daheim", "Kind ist fort", 0, (int)M(bez, "KinderDaheim", ichL)!); fort.Clear(); kinder.Clear();
        });

        Versuch("Gemeinsames Geld", () =>
        {
            var stufen = Enum.GetValues(Thema(k, "Geld").GetType().Assembly.GetTypes().First(t => t.Name == "Geldstufe")).Cast<object>().ToArray();
            En(ichL, "Stand", "Verheiratet");
            foreach (var traum in new[] { false, true })
            {
                int grenze = Convert.ToInt32((object)k.Beziehungen.GeldGrenze(ich, traum));
                foreach (var st in stufen.Where(s => Convert.ToInt32(s) <= grenze)) { var r = (bool)M(bez, "NimmtGemeinsamesGeld", ich, st, traum, false)!; P("Privatleben 480 bis zur Grenze ohne Fragen", $"Stufe {st}, Grenze {grenze}", true, r); }
            }
        });

        Versuch("Ziehen mit", () =>
        {
            var x = k.Bestand.Lebende.First(p => p.Nummer != ich && p.Nummer != er && k.Bestand.Alter(p.Nummer) is > 30 and < 45 && !k.Beziehungen.HatPartner(p.Nummer) && k.Beziehungen.Kinder(p.Nummer) == 0).Nummer;
            var l = Leben(x); En(l, "Stand", "Verheiratet"); Setze(l, "Partner", 0); var kinder = (ICollection<int>)Feld(l, "Kinder");
            var geld = Thema(k, "Geld"); var g = StandVon(k, x); Setze(g, "Wohnung", Wohnung.Klein);
            var ort = k.Bestand.Lebende.Select(p => p.Kletterer.Heimat).First(o => { kinder.Clear(); kinder.Add(Tag() - 10 * 365); var r = k.Beziehungen.ZiehtMit(x, o); kinder.Clear(); return !r; });
            foreach (var (alter, soll) in new[] { (5.98, true), (6.02, false), (17.98, false), (18.02, true) })
            { kinder.Clear(); kinder.Add(Tag() - (int)Math.Round(alter * 365.25)); P("Privatleben 514 Schulkind von 6 bis 18", $"Kind {alter}, fremde Sprache ({ort})", soll, k.Beziehungen.ZiehtMit(x, ort)); }
            kinder.Clear();
        });

        Versuch("Versprechen zu Hause zu bleiben", () =>
        {
            var fl = bt.GetMethod("FaehrtLos", F)!; var f = k.Fahrten.Alle.First(); var (a0, r0) = (f.Abreise, f.Rueckkehr);
            foreach (var (rest, dauer, gebrochen) in new[] { (0, 8, false), (1, 7, false), (1, 8, true) })
            { En(ichL, "Stand", "Verheiratet"); Setze(ichL, "Partner", er); Mag(90); Setze(Z(), "ZuhauseBis", Tag() + rest); Setze(f, "Abreise", k.Heute); Setze(f, "Rueckkehr", k.Heute.AddDays(dauer)); Schritt(() => fl.Invoke(bez, new object[] { f })); P("Privatleben 656 doch gefahren", $"Versprechen noch {rest} Tage, Fahrt {dauer} Tage", gebrochen, (int)Feld(Z(), "ZuhauseBis") == 0 && rest > 0); }
            Setze(f, "Abreise", a0); Setze(f, "Rueckkehr", r0);
        });

        Versuch("Schon gesagt", () =>
        {
            var sd = bt.GetMethod("SchonDurch", F)!; int monate = (int)E(E(D, "Gefahr")!, "Item6")!; var l = (int[])Feld(Z(), "Letzter");
            foreach (var (tage, soll) in new[] { (-1, false), (0, false), (1, true) })
            { Array.Clear(l); l[3] = k.Heute.AddMonths(-monate).AddDays(tage).DayNumber; P("Privatleben 599 einmal in Monaten", $"letztes Mal vor {monate} Monaten{tage:+0;-0;+0} Tage", soll, (bool)sd.Invoke(bez, new object[] { 3 })!); }
            Array.Clear(l);
        });

        Versuch("Bekannt als", () =>
        {
            var ba = bt.GetMethod("BekanntAls", F)!; int jahre = (int)E(E(D, "Gefahr")!, "Item4")!; var l = (List<(int Tag, int Stufe, int Schwere)>)Feld(Z(), "Touren");
            foreach (var (tage, bleibt) in new[] { (-1, 0), (0, 1), (1, 1) })
            { l.Clear(); l.Add((k.Heute.AddYears(-jahre).DayNumber + tage, 2, 0)); ba.Invoke(bez, null); P("Privatleben 197 alte Touren vergessen", $"vor {jahre} Jahren{tage:+0;-0;+0} Tage", bleibt, l.Count); }
            l.Clear();
        });

        Versuch("Babypause", () =>
        {
            var geb = E(D, "Geburt")!; int monate = (int)E(geb, "Item1")!, ab = (int)E(geb, "Item2")!; var el = Leben(spieler.Frau ? ich : er);
            var m = Leben(ich); var mutter = spieler.Frau ? ich : er; var ml2 = Leben(mutter); var w2 = (IList)Feld(ml2, "WirdKind");
            En(ichL, "Stand", "Verheiratet"); Setze(ichL, "Partner", er); En(Leben(er), "Stand", "Verheiratet"); Setze(Leben(er), "Partner", ich);
            foreach (var (tage, pause) in new[] { (-1, false), (0, false), (1, true) })
            { w2.Clear(); Setze(ml2, "Pause", Tag() + tage); P("Familie 371 Babypause bis", $"Pause bis heute{tage:+0;-0;+0}", pause, k.Beziehungen.Babypause(mutter) is not null); }
            Setze(ml2, "Pause", 0); double grenze = (monate - ab + 1) * 30.44;
            foreach (var (tage, pause) in new[] { (0, false), (1, true), ((int)Math.Floor(grenze), true), ((int)Math.Floor(grenze) + 1, false) })
            { w2.Clear(); w2.Add(Tag() + tage); P("Familie 372 Babypause vor der Geburt", $"Geburt in {tage} Tagen, Grenze {grenze:0.#}", pause, k.Beziehungen.Babypause(mutter) is not null); }
            w2.Clear();
        });
        Versuch("Über der Grenze und eigener Kopf", () =>
        {
            var x = k.Bestand.Lebende.First(p => p.Nummer != ich && p.Nummer != er && k.Bestand.Alter(p.Nummer) is > 30 and < 45 && !k.Beziehungen.HatPartner(p.Nummer)).Nummer;
            var l = Leben(x); En(l, "Stand", "Verheiratet"); Setze(l, "Partner", 0);
            var stufen = Enum.GetValues(Thema(k, "Geld").GetType().Assembly.GetTypes().First(t => t.Name == "Geldstufe")).Cast<object>().ToArray();
            foreach (var traum in new[] { false, true })
            { int g = k.Beziehungen.GeldGrenze(x, traum); foreach (var st in stufen.Where(q => Convert.ToInt32(q) >= g - 1)) P("Privatleben 480 darüber nicht ohne Zustimmung", $"Stufe {st} ({Convert.ToInt32(st)}), Grenze {g}", Convert.ToInt32(st) <= g, (bool)M(bez, "NimmtGemeinsamesGeld", x, st, traum, false)!); }
            En(ichL, "Stand", "Verheiratet"); Setze(ichL, "Partner", er);
            var z = M(bez, "Zuege", er)!; int kopf = (int)M(D, "EigenerKopf", z)!, latte = (int)M(D, "Latte", (string)M(bez, "Wohnland", er)!, k.Heute.Year)!;
            foreach (var sy in new[] { 79.99, 80.0 }) { Mag(sy); P("Privatleben 306 Kopf reicht", $"Sympathie {sy}, eigener Kopf {kopf}, nötig {latte}", kopf + (sy >= 80 ? 1 : 0) >= latte, (bool)M(bez, "KopfReicht", er)!); }
        });
        Console.WriteLine($"info\tstimmt {ok}, Abweichung {nein}");
    }
}
