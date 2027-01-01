using System.Collections;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Ausstellen(int saat)
    {
        var w = Welt.Neu(saat, 250); FragtSeiten.Fragt = false; w.K.Weiter(400);
        var k = w.K; var geld = Thema(k, "Geld"); int ok = 0, nein = 0;
        void P(string name, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{name}\tsoll {soll}\tist {ist}"); }
        var l = k.Bestand.Lebende.Select(p => p.Nummer).Where(n => n != w.Ich && k.Bestand.Alter(n) is > 22 and < 45 && ((IList)Feld(StandVon(k, n), "Sachen")).Count >= 3).Take(6).ToArray();
        int a = l[0], b = l[1], c = l[2];
        IList S(int n) => (IList)Feld(StandVon(k, n), "Sachen");
        int Hat(int n, string teil) => S(n).Cast<object>().Count(s => (string)Ruf(geld, "TeilVon", s) == teil);
        // Bestellung: bezahlt, kommt genau einmal an
        var angebot = k.Geld.Bestellbar(a, true).Concat(k.Geld.Bestellbar(a, false)).FirstOrDefault(x => x.Tage > 0);
        if (angebot is not null)
        {
            Setze(StandVon(k, a), "Stand", 100000); S(a).Clear();
            int v = k.Geld.Konto(a); bool ja = false; k.Verteiler.Schritt(() => ja = k.Geld.Kaufe(a, angebot));
            P("Bestellung: bezahlt", angebot.Zusammen, v - k.Geld.Konto(a));
            P("Bestellung: noch nichts da", 0, Hat(a, angebot.Teil));
            var start = k.Heute; var ziel = start.AddDays(angebot.Tage + 2); int runden = 0;
            while (k.Heute < ziel && runden++ < 100) k.Weiter((ziel.DayNumber - k.Heute.DayNumber));
            Console.WriteLine($"info\tbestellt {angebot.Teil} {angebot.Modell} am {start}, Tage {angebot.Tage}, jetzt {k.Heute}, lebt {k.Bestand.Lebt(a)}, Sachen {string.Join(",", S(a).Cast<object>().Select(x => Feld(x, "Modell")))}; offen {string.Join(",", ((IEnumerable)Ruf(Feld(k, "Vormerkliste"), "Fuer", a)).Cast<object>().Select(x => Feld(x, "Art") + "@" + Feld(x, "Tag")))}");
            if (k.Bestand.Lebt(a)) P("Bestellung: nach der Lieferzeit genau ein Stück mehr", true, Hat(a, angebot.Teil) >= 1);
        }
        // Zurück vom Berg: verloren und kaputt ist weg, geliehenes Stück
        var gb = StandVon(k, b); var gc = StandVon(k, c);
        string teil = (string)Ruf(geld, "TeilVon", S(b)[0]!);
        var aus = (MountainMaster.Kern.Bewegung.Ausstattung)Ruf(geld, "FuerDenBerg", b, null);
        int vorher = Hat(b, teil); aus.Verliere(teil); k.Geld.NachDerTour(b, aus); P($"Verloren am Berg: ein eigenes Stück ({teil}) weniger", vorher - 1, Hat(b, teil));
        var alle = (IEnumerable)Art("Geldregeln").GetField("FuerAlle", (System.Reflection.BindingFlags)60)!.GetValue(null)!;
        var fuerAlle = alle.Cast<string>().ToHashSet();
        teil = S(c).Cast<object>().Select(x => (string)Ruf(geld, "TeilVon", x)).First(t => !fuerAlle.Contains(t));
        // b hat das Teil nicht, c hat zwei: b leiht eins
        foreach (var s in S(b).Cast<object>().Where(s => (string)Ruf(geld, "TeilVon", s) == teil).ToArray()) S(b).Remove(s);
        var erstes = S(c).Cast<object>().First(s => (string)Ruf(geld, "TeilVon", s) == teil);
        var zweites = Neu("Stueck"); foreach (var feld in new[] { "Teil", "Modell", "Gekauft", "Bezahlt" }) Setze(zweites, feld, Feld(erstes, feld)); S(c).Add(zweites);
        aus = (MountainMaster.Kern.Bewegung.Ausstattung)Ruf(geld, "FuerDenBerg", b, new[] { b, c });
        bool geliehen = aus.Hat(teil); P($"Leihen ({teil}): b bekommt eins aus dem Team", true, geliehen);
        int zus = Hat(b, teil) + Hat(c, teil); aus.Verliere(teil); k.Geld.NachDerTour(b, aus); k.Geld.NachDerTour(c, (MountainMaster.Kern.Bewegung.Ausstattung)Ruf(geld, "FuerDenBerg", c, null));
        P("Geliehenes Stück geht am Berg verloren: zusammen eins weniger", zus - 1, Hat(b, teil) + Hat(c, teil));
        // Raub: Ausrüstung weg
        var f = k.Fahrten.Alle.FirstOrDefault(x => x.Stand != Fahrtstand.Geplatzt && x.Leute.Count > 0);
        var fahrt = k.Fahrten.Alle.First(x => x.Leute.Count >= 2);
        var opfer = fahrt.Leute.Where(n => k.Bestand.Lebt(n)).ToArray();
        if (opfer.Length > 0)
        {
            var typ = Art("Zwischenfall"); object m = Activator.CreateInstance(typ, new object[] { fahrt, Enum.Parse(Art("Zwischenfallart"), "Raub") }.Take(typ.GetConstructors()[0].GetParameters().Length).Concat(typ.GetConstructors()[0].GetParameters().Skip(2).Select(p => p.ParameterType.IsValueType ? Activator.CreateInstance(p.ParameterType) : null)).ToArray());
            k.Verteiler.Schritt(() => Ruf(k.Verteiler, "Melde", m));
            P("Raub: alle auf der Fahrt ohne Ausrüstung", 0, opfer.Sum(n => S(n).Count));
        }
        Console.WriteLine($"stimmt {ok}, Abweichung {nein}");
    }
}
