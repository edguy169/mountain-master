using System.Collections;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Restgeld(int saat)
    {
        FragtSeiten.Fragt = true;
        var w = Welt.Neu(saat, 250); FragtSeiten.Fragt = false; w.K.Weiter(300);
        var k = w.K; int ich = w.Ich; int ok = 0, nein = 0;
        var geld = Thema(k, "Geld"); var bez = Thema(k, "Beziehungen"); var exp = Thema(k, "Expeditionen"); var plan = Thema(k, "Planung"); var zeit = Thema(k, "Zeit");
        void P(string name, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{name}\tsoll {soll}\tist {ist}"); }
        void Reich(int n, int m) => Setze(StandVon(k, n), "Stand", m);
        int Konto(int n) => k.Geld.Konto(n);
        void Tu(Action a) { try { k.Verteiler.Schritt(a); } catch (Exception x) { Console.WriteLine($"FEHLER\t{(x.InnerException ?? x).GetType().Name}: {(x.InnerException ?? x).Message}"); } }
        var l = k.Bestand.Lebende.Select(p => p.Nummer).Where(n => n != ich && k.Bestand.Alter(n) is > 22 and < 50).Take(12).ToArray();
        int a1 = l[0], b1 = l[1], c1 = l[2];
        void Paar(int x, int y)
        {
            var le = Feld(bez, "_leben"); var idx = le.GetType().GetProperties((System.Reflection.BindingFlags)60).First(p => p.GetIndexParameters().Length == 1);
            foreach (var (u, v) in new[] { (x, y), (y, x) }) { var e = idx.GetValue(le, new object[] { u })!; Setze(e, "Partner", v); Setze(e, "Stand", Enum.Parse(Art("Familienstand"), "Verheiratet")); Setze(e, "WohntMit", true); }
        }
        var ziel = k.Fahrten.Alle.First(f => f.Art == Fahrtart.Expedition).Ziel;

        Reich(ich, 5000); Reich(a1, 100); int v1 = Konto(ich), v2 = Konto(a1);
        Tu(() => Ruf(bez, "HilftImTal", a1, "geld_schicken", 300, ziel)); P("Beben, Geld schicken: ich zahle", 300, v1 - Konto(ich)); P("Beben, Geld schicken: er bekommt", 300, Konto(a1) - v2);
        Reich(ich, 10); v1 = Konto(ich); v2 = Konto(a1); Tu(() => Ruf(bez, "HilftImTal", a1, "geld_schicken", 300, ziel)); P("Beben ohne Geld: nichts bewegt", 0, (v1 - Konto(ich)) + (Konto(a1) - v2));
        Reich(a1, 900); Reich(b1, 0); v2 = Konto(b1); Tu(() => Ruf(bez, "Zahlt", a1, b1, 400)); P("Mentor zahlt: Mentor", 500, Konto(a1)); P("Mentor zahlt: Schüler bekommt", 400, Konto(b1) - v2);
        Paar(ich, c1);
        Reich(ich, 50000); v1 = Konto(ich); var freunde = k.Beziehungen.Freunde(ich).Count; Tu(() => Ruf(bez, "Feiert", "gross_feiern")); var urlaubsregel = Prop2(Feld2(bez, "D"), "Urlaub"); var jeTag = Convert.ToDouble(Prop2(urlaubsregel, "Item3"));
        P($"Hochzeit groß ({freunde} Gäste)", (int)Math.Round((freunde + 2) * jeTag), v1 - Konto(ich));
        v1 = Konto(ich); Tu(() => Ruf(bez, "Feiert", "klein_feiern")); P("Hochzeit klein kostet nichts", 0, v1 - Konto(ich));
        v1 = Konto(ich); Tu(() => Ruf(bez, "Polizei", "zweites_zelt")); P("Zweites Zelt", (int)jeTag, v1 - Konto(ich));

        // Lager: Jahresmiete
        FragtSeiten.Fragt = true; var lager = (IDictionary)Feld(exp, "_lager"); lager.Remove(ich); Reich(ich, 100000); Tu(() => Ruf(exp, "LagereEin", ich, ziel, 500.0));
        string start = (string)Feld(((IList)lager[ich]!)[0]!, "Start"); int miete = (int)Math.Ceiling((double)Ruf(exp, "Miete", ziel, 500.0) * 12);
        v1 = Konto(ich); Tu(() => Ruf(exp, "MieteFaellig", ich, start)); P("Lagermiete nach einem Jahr", miete, v1 - Konto(ich));
        Reich(ich, miete - 1); v1 = Konto(ich); Tu(() => Ruf(exp, "MieteFaellig", ich, start)); P("Lagermiete 1 M zu wenig: nichts abgebucht", 0, v1 - Konto(ich)); P("Lagermiete 1 M zu wenig: Lager weg", false, lager.Contains(ich));
        Reich(ich, miete); Tu(() => Ruf(exp, "LagereEin", ich, ziel, 500.0)); Reich(ich, miete); Tu(() => Ruf(exp, "MieteFaellig", ich, start)); P("Lagermiete genau genug: Konto leer", 0, Konto(ich)); P("Lagermiete genau genug: Lager bleibt", true, lager.Contains(ich)); FragtSeiten.Fragt = false;

        // Fahrten mit mehreren Leuten
        var f = k.Fahrten.Alle.First(x => x.Stand == Fahrtstand.Geplant && x.Art == Fahrtart.Expedition && x.Leute.Count(k.Bestand.Lebt) >= 3);
        var da = f.Leute.Where(k.Bestand.Lebt).ToArray(); foreach (var n in da) Reich(n, 100000);
        var x1 = ((IDictionary)Feld(exp, "_exp")!)[f.Nr]!; Setze(x1, "Geber", "");
        var vor = da.Select(Konto).ToArray(); Tu(() => Ruf(exp, "ZahltFamilien", f, 1000, 1)); var weg = da.Select((n, i) => vor[i] - Konto(n)).ToArray();
        var zahler = weg.Where(x => x != 0).ToArray(); P($"Hochträgerfamilien 1000 M: jeder Zahler gleich viel ({zahler.Length} Zahler: {string.Join(",", weg)})", true, zahler.Distinct().Count() == 1 && zahler.Sum() >= 1000 && zahler.Sum() < 1000 + zahler.Length);
        vor = da.Select(Konto).ToArray(); Tu(() => Ruf(exp, "Fliegt", f, x1)); weg = da.Select((n, i) => vor[i] - Konto(n)).ToArray(); zahler = weg.Where(x => x != 0).ToArray(); P($"Material fliegt: alle Zahler gleich ({string.Join(",", weg)})", true, zahler.Distinct().Count() <= 1);
        Reich(f.Leiter, 100000); v1 = Konto(f.Leiter); Tu(() => Ruf(exp, "ZahltGebuehr", f, 700)); P("Gebühr 700 ohne Geber: Leiter zahlt", 700, v1 - Konto(f.Leiter));
        v1 = Konto(f.Leiter); Tu(() => Ruf(exp, "ZahltGebuehr", f, 0)); P("Gebühr 0", 0, v1 - Konto(f.Leiter));

        // Strafe: zwei Leute, einer davon der Spieler
        Reich(ich, 100000); Reich(a1, 100000); var sperre = (IDictionary)Feld(exp, "_sperre"); sperre.Remove(ich); sperre.Remove(a1);
        var regeln = Art("Expeditionsregeln"); var gs = regeln.GetMethod("Geldstrafe", (System.Reflection.BindingFlags)60)!; int strafe = (int)gs.Invoke(null, new object[] { 1000, k.Heute.Year })!; int je = (int)Math.Ceiling(strafe / 2.0);
        FragtSeiten.Fragt = true; v1 = Konto(ich); v2 = Konto(a1); Tu(() => Ruf(exp, "Bestraft", new[] { ich, a1 }, ich, "Nepal", 1000, ziel, "erwischt"));
        P($"Strafe {strafe}: der andere zahlt seinen Teil gleich", je, v2 - Konto(a1)); P("Strafe: ich noch nichts (Frage offen)", 0, v1 - Konto(ich));
        var q = k.Fragen.Offen.LastOrDefault(z => z.Art == "expeditionen/strafe"); if (q is not null) { k.Fragen.Beantworte(q.Nr, 0); P("Strafe: nach Ja zahle ich genau meinen Teil", je, v1 - Konto(ich)); v1 = Konto(ich); Tu(() => Ruf(exp, "ZahltStrafen")); P("Strafe: im Januar nicht noch einmal", 0, v1 - Konto(ich)); } else P("Strafe: Frage kommt", true, false);
        FragtSeiten.Fragt = false;

        // Versicherung
        var f2 = k.Fahrten.Alle.FirstOrDefault(x => x.Stand == Fahrtstand.Geplant && x.Art == Fahrtart.Expedition && x.Leute.Count > 1);
        if (f2 is not null)
        {
            int n = f2.Leiter; Reich(n, 100000); ((IList)Feld(StandVon(k, n), "Versichert")).Clear(); var ang = Ruf(geld, "Versicherung", n, f2.Ziel, 4, false, false, f2.Abreise, false); 
            int monate = Math.Max(1, (int)Math.Ceiling((f2.Rueckkehr.DayNumber - f2.Abreise.DayNumber) / 30.4)); v1 = Konto(n); bool ja = false; Tu(() => ja = (bool)Ruf(geld, "Versichere", n, f2.Nr, 4, false, false));
            if (ja) { P($"Versicherung: {monate} Monate", monate * (int)Feld(ang, "ImMonat"), v1 - Konto(n)); v1 = Konto(n); Tu(() => Ruf(geld, "Versichere", n, f2.Nr, 4, false, false)); P("Versicherung: nicht doppelt", 0, v1 - Konto(n)); }
            else Console.WriteLine($"info Versicherung nicht möglich: {ang}");
        }

        // Buch fertig: Anteile
        var medien = (IDictionary)Feld(geld, "_medien")!; var m = Neu("Medienvertrag"); Setze(m, "Nr", 9999); Setze(m, "Wer", a1); Setze(m, "Vorschuss", 1000); Setze(m, "Privat", 1000); medien[9999] = m;
        var vm = Feld(k, "Vormerkliste"); int Tant() => ((IEnumerable)Ruf(vm, "Fuer", a1)).Cast<object>().Where(e => (string)Feld(e, "Art") == "geld/tantieme").Sum(e => (int)Convert.ToInt64(Feld(e, "Zahl")));
        int t0 = Tant(); v1 = Konto(a1); Tu(() => Ruf(geld, "MedienFertig", 9999, 2003)); P("Buch bringt 2003 bei 1000 Vorschuss: Rest in vier Raten", 1003, Tant() - t0); P("Buch fertig: sofort nichts", 0, Konto(a1) - v1);
        var m2 = Neu("Medienvertrag"); Setze(m2, "Nr", 9998); Setze(m2, "Wer", a1); Setze(m2, "Vorschuss", 1000); medien[9998] = m2; t0 = Tant(); Tu(() => Ruf(geld, "MedienFertig", 9998, 400)); P("Buch bringt weniger als Vorschuss: keine Raten", 0, Tant() - t0);
        Tu(() => Ruf(geld, "MedienFertig", 9998, 5000)); P("Derselbe Vertrag zweimal fertig: nichts", 0, Tant() - t0);

        // In der Fremde bleiben
        var bleibt = (IDictionary)Feld(zeit, "_bleibt"); Reich(a1, 10000); bleibt[a1] = ziel; int kosten = k.Zeit.Heimweg(a1).Kosten; v1 = Konto(a1); Tu(() => Ruf(plan, "FahrHeim", a1)); P("Heimfahrt aus der Fremde: einmal bezahlt", kosten, v1 - Konto(a1));
        v1 = Konto(a1); Tu(() => Ruf(plan, "FahrHeim", a1)); P("Zweimal heimfahren: nicht noch einmal", 0, v1 - Konto(a1));
        bleibt[b1] = ziel; Reich(b1, 100000); v1 = Konto(b1); var R = Feld(plan, "R"); var land = ((IReadOnlyList<string>)Feld(Feld(Ruf(R, "Berg", ziel), "Info"), "Laender"))[0];
        int woche = (int)Math.Round((double)Ruf(R, "UnterwegsImMonat", land, k.Heute.Year) * 7 / 30.4); Tu(() => Ruf(plan, "WocheDort", b1)); int heim = v1 - Konto(b1) - woche; P($"Eine Woche in der Fremde kostet {woche} (dazu höchstens die Heimfahrt {heim})", true, heim == 0 || heim > 0);
        P("Woche in der Fremde: mindestens die Woche bezahlt", true, v1 - Konto(b1) >= woche);

        // Rechte zurückverlangen
        var ruhm = Thema(k, "Ruhm"); Reich(ich, 2000); Reich(c1, 2000); v1 = Konto(ich) + Konto(c1); v2 = Konto(c1); Tu(() => Ruf(ruhm, "GibGeldZurueck", c1, 500)); P("Gegen die Rechte, Geld zurück: Summe bleibt", v1, Konto(ich) + Konto(c1)); P("Geld zurück: er bekommt", 500, Konto(c1) - v2);

        // Schutzgeld und Raub
        Reich(a1, 300); var typ = Art("Zwischenfallart"); var f3 = k.Fahrten.Alle.First(x => x.Leute.Count(k.Bestand.Lebt) >= 2 && x.Stand == Fahrtstand.Geplant);
        var d3 = f3.Leute.Where(k.Bestand.Lebt).ToArray(); foreach (var n in d3) Reich(n, 300); Reich(d3[0], -50);
        Tu(() => Ruf(zeit, "Trifft", f3, Enum.Parse(typ, "Raub"))); P($"Raub: wer Geld hat, hat danach 0 oder weniger als vorher ({string.Join(",", d3.Select(Konto))})", true, d3.Skip(1).All(n => Konto(n) < 300 && Konto(n) >= 0)); P("Raub: Schulden werden nicht größer", -50, Konto(d3[0]));
        Console.WriteLine($"stimmt {ok}, Abweichung {nein}");
    }
}
public static partial class Befehle
{
    private static object Prop2(object o, string name)
    {
        var t = o.GetType(); const System.Reflection.BindingFlags b = (System.Reflection.BindingFlags)60;
        return t.GetProperty(name, b) is { } p ? p.GetValue(o)! : t.GetField(name, b)!.GetValue(o)!;
    }
    private static object Feld2(object o, string name)
    {
        var t = o.GetType(); const System.Reflection.BindingFlags b = (System.Reflection.BindingFlags)60;
        for (var x = t; x != null; x = x.BaseType) { if (x.GetProperty(name, b | System.Reflection.BindingFlags.DeclaredOnly) is { } p) return p.GetValue(o)!; if (x.GetField(name, b | System.Reflection.BindingFlags.DeclaredOnly) is { } f) return f.GetValue(o)!; }
        throw new Exception("kein " + name);
    }
}
