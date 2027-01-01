using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Liste 3: Geber, Beruf, Bank, Sorgen
    public static void Grenze11(int saat)
    {
        const BindingFlags F = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        int ok = 0, nein = 0;
        void P(string stelle, string fall, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{stelle}\t{fall}\tsoll {soll}\tist {ist}"); }
        FragtSeiten.Fragt = false; var w = Welt.Neu(saat, 500); w.K.Weiter(1500); var k = w.K; int ich = w.Ich;
        var geld = Thema(k, "Geld"); var R = Feld(geld, "R"); var gt = geld.GetType();
        object? M(object o, string n, params object?[] a) => o.GetType().GetMethods(F).First(m => m.Name == n && m.GetParameters().Length == a.Length && m.GetParameters().Select((p, i) => a[i] is null || (Nullable.GetUnderlyingType(p.ParameterType) ?? p.ParameterType).IsInstanceOfType(a[i])).All(x => x)).Invoke(o, a);
        void Schritt(Action a) => k.Verteiler.Schritt(a);
        void Versuch(string name, Action a) { try { a(); } catch (Exception x) { var e = x; while (e.InnerException is not null) e = e.InnerException; Console.WriteLine($"TESTFEHLER\t{name}: {e.Message} {e.StackTrace?.Split('\n')[0]}"); } }
        object G(int n) => StandVon(k, n);
        void Reich(int n, int m) { var g = G(n); Setze(g, "Seit", k.Heute); Setze(g, "Stand", m); Setze(g, "Summe", 0); }
        var tun = (IDictionary)Feld(k.Vormerkliste, "_tun");
        void Faellig(string art, int wer) { var e = tun[art]!; var a = (Action<Vormerkung>)e.GetType().GetField("Item2")!.GetValue(e)!; Schritt(() => a(new Vormerkung(0, k.Heute, art, wer, 0, "", false))); }
        var erw = k.Bestand.Lebende.Select(p => p.Nummer).Where(x => x != ich && k.Bestand.Alter(x) is > 25 and < 45).ToList();

        Versuch("Verträge zum Jahreswechsel", () =>
        {
            var alle = (IDictionary)Feld(geld, "_vertraege"); var vs = alle.Values.Cast<object>().Where(v => !(bool)(v.GetType().GetField("Angebot", F)?.GetValue(v) ?? false) && k.Bestand.Lebt((int)Feld(v, "Wer")) && (int)Feld(v, "Wer") != ich).ToList();
            var D = (System.Text.Json.JsonElement)Feld(R, "D"); var fo = D.GetProperty("foerderer"); int ohne = fo.GetProperty("jahre_ohne").GetInt32();
            Console.WriteLine($"info\tVerträge {vs.Count}, Schluss nach {ohne} Jahren ohne Passendes");
            var nj = gt.GetMethod("NeuesJahr", F)!; int i = 0;
            bool Da(object v) => alle.Contains((int)Feld(v, "Nr"));
            var dreimal = vs.Where(v => k.Bestand.Alter((int)Feld(v, "Wer")) < 25 == false).Take(40).ToList();
            foreach (var (vorher, soll) in new[] { (ohne - 2, true), (ohne - 1, false) })
            {
                var v = dreimal[i++]; Setze(v, "Bis", null!); Setze(v, "Passte", false); Setze(v, "Verletzt", false); Setze(v, "Von", new DateOnly(k.Heute.Year - 5, 1, 1)); Setze(v, "Ohne", vorher);
                Schritt(() => nj.Invoke(geld, new object[] { v, k.Heute.Year })); P("GeldGeber 342/345 Schluss nach Jahren ohne", $"vorher {vorher} Jahre ohne", soll, Da(v));
            }
            foreach (var (von, zaehlt) in new[] { (new DateOnly(k.Heute.Year - 1, 6, 30), 1), (new DateOnly(k.Heute.Year - 1, 7, 1), 0) })
            {
                var v = dreimal[i++]; Setze(v, "Bis", null!); Setze(v, "Passte", false); Setze(v, "Verletzt", false); Setze(v, "Von", von); Setze(v, "Ohne", 0);
                Schritt(() => nj.Invoke(geld, new object[] { v, k.Heute.Year })); P("GeldGeber 338 Jahr zählt erst bei Beginn vor Juli", $"Beginn {von:dd.MM.} Vorjahr", zaehlt, (int)Feld(v, "Ohne"));
            }
            var firmen = vs.Where(v => Da(v) && (string)M(M(R, "Gib", (string)Feld(v, "Geber"))!, "get_Art")! == "firma" && k.Ruhm.Stand((int)Feld(v, "Wer")) != Karrierestand.Rente).Skip(0).ToList(); Console.WriteLine($"info\tFirmenverträge {firmen.Count}"); i = 0;
            foreach (var (tage, neuVerhandelt) in new[] { (-1, true), (0, false), (1, false) })
            {
                var v = firmen[i++ % firmen.Count]; Setze(v, "Passte", true); Setze(v, "Verletzt", false); var bis = k.Heute.AddDays(tage); Setze(v, "Bis", bis); Setze(v, "Von", new DateOnly(k.Heute.Year - 5, 1, 1));
                Schritt(() => nj.Invoke(geld, new object[] { v, k.Heute.Year }));
                bool anders = !Da(v) || (DateOnly?)v.GetType().GetField("Bis", F)!.GetValue(v) != bis;
                P("GeldGeber 354 Vertrag läuft aus", $"endet heute{tage:+0;-0;+0}", neuVerhandelt, anders);
            }
        });

        Versuch("Dazulegen", () =>
        {
            var kasse = gt.GetMethod("Kasse", F)!;
            var f = k.Fahrten.Alle.FirstOrDefault(x => x.Stand == Fahrtstand.Geplant && kasse.Invoke(geld, new object[] { x.Nr }) is { } ka && !(bool)Feld(ka, "Bezahlt"));
            if (f is null) { Console.WriteLine("info\tkeine geplante Fahrt mit offener Kasse"); return; }
            int n = erw[0]; Reich(n, 100);
            foreach (var (b, soll) in new[] { (-1, false), (0, false), (1, true), (100, false), (99, true) }) P("GeldGeber 402 Dazulegen", $"{b} bei Konto {k.Geld.Konto(n)}", soll, k.Geld.GibtDazu(f.Nr, n, b));
        });

        Versuch("Gesperrt und lernen", () =>
        {
            int n = erw[1];
            foreach (var (tage, frei) in new[] { (-1, true), (0, true), (1, false) })
            { Setze(G(n), "GesperrtBis", k.Heute.AddDays(tage)); Faellig("geld/gesperrt", n); P("GeldBeruf 16 Sperre endet", $"bis heute{tage:+0;-0;+0}", frei, Feld0(G(n), "GesperrtBis") is null); }
            Setze(G(n), "GesperrtBis", null!);
            foreach (var (tage, fertig) in new[] { (0, true), (1, false) })
            { Setze(G(n), "Lernt", "TRADESPERSON"); Setze(G(n), "LerntBis", k.Heute.AddDays(tage)); Faellig("geld/fertig", n); P("GeldBeruf 21 ausgelernt", $"lernt bis heute{tage:+0;-0;+0}", fertig, (string)Feld(G(n), "Lernt") == ""); }
            Setze(G(n), "Lernt", "");
            int m = erw.First(x => k.Geld.DarfBeruf(x, "DOCTOR") != Berufshindernis.Staatskader); var gel = (ICollection<string>)Feld(G(m), "Gelernt"); gel.Add("DOCTOR");
            foreach (var (tage, soll) in new[] { (-1, "Keins"), (0, "Keins"), (1, "NochNichtAnerkannt") })
            { Setze(G(m), "AnerkanntAb", k.Heute.AddDays(tage)); P("GeldBeruf 139 Anerkennung", $"anerkannt ab heute{tage:+0;-0;+0}", soll, k.Geld.DarfBeruf(m, "DOCTOR").ToString()); }
            gel.Remove("MOUNTAIN_GUIDE");
            var geb = k.Bestand[m].Kletterer; var alt = (DateOnly)geb.GetType().GetProperty("Geburtstag")!.GetValue(geb)!; gel.Remove("MOUNTAIN_GUIDE");
            foreach (var (tage, jung) in new[] { (-1, true), (0, false) })
            { Setze(geb, "Geburtstag", k.Heute.AddYears(-21).AddDays(-tage)); P("GeldBeruf Bergführer ab 21", $"21 Jahre{tage:+0;-0;+0} Tage", jung, k.Geld.DarfBeruf(m, "MOUNTAIN_GUIDE") == Berufshindernis.ZuJung); }
            Setze(geb, "Geburtstag", alt);
        });

        Versuch("Bank", () =>
        {
            Setze(G(ich), "RatenSeit", null!); ((IList)Feld(G(ich), "Kredite")).Clear();
            var geb = k.Bestand[ich].Kletterer; Setze(geb, "Geburtstag", k.Heute.AddYears(-30));
            var l = (IList)Feld(geld, "_buchungen"); var bt = l.GetType().GetGenericArguments()[0]; l.Add(Activator.CreateInstance(bt, k.Heute, "Lohn", 60000));
            var a = k.Geld.Kreditrahmen(ich).First(x => x.Jahre == 5); int fragen = 0;
            Console.WriteLine($"info\tRahmen {a.Hoechstens}");
            foreach (var (b, soll) in new[] { (a.Hoechstens + 1, false), (a.Hoechstens, true), (0, false) }) P("GeldEreignisse 96 Bank sagt Ja bis zum Rahmen", $"{b}", soll, k.Geld.FragtBank(b, 5));
        });

        Versuch("Sorgen", () =>
        {
            var sorge = gt.GetMethod("SorgenDesSpielers", F)!; var offen = gt.GetMethod("Offen", F)!;
            var partner = k.Beziehungen.PartnerNummer(ich);
            bool familie = (bool)M(geld, "HatFamilie", ich)!; Console.WriteLine($"info\tSpieler hat Familie: {familie}");
        });
        Console.WriteLine($"info\tstimmt {ok}, Abweichung {nein}");
        object? Feld0(object o, string n) => o.GetType().GetField(n, F)!.GetValue(o);
    }
}
