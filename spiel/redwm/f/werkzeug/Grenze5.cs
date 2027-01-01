using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Grenze5(int saat)
    {
        const BindingFlags F = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        int ok = 0, nein = 0;
        void P(string tor, string name, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{tor}\t{name}\tsoll {soll}\tist {ist}"); }
        object? Rufe(object o, string name, params object[] a) => o.GetType().GetMethods(F).First(m => m.Name == name && m.GetParameters().Length == a.Length && m.GetParameters().Select((p, i) => a[i] is null || p.ParameterType.IsInstanceOfType(a[i])).All(b => b)).Invoke(o, a);
        void Versuch(string name, Action a) { try { a(); } catch (Exception x) { var e = x; while (e.InnerException is not null) e = e.InnerException; Console.WriteLine($"TESTFEHLER\t{name}: {e.GetType().Name} {e.Message} {e.StackTrace?.Split('\n').FirstOrDefault()?.Trim()}"); } }
        FragtSeiten.Fragt = true; var w = Welt.Neu(saat, 300); w.K.Weiter(300); FragtSeiten.Fragt = false; var k = w.K; int ich = w.Ich;
        var geld = Thema(k, "Geld"); var R = Feld(geld, "R");
        Fahrt? Geplant() { var fk = (IDictionary)Feld(geld, "_kassen")!; Fahrt? f = null; for (int i = 0; i < 300 && (f = k.Fahrten.Alle.FirstOrDefault(x => x.Stand == Fahrtstand.Geplant && fk.Contains(x.Nr) && !(bool)Feld(fk[x.Nr]!, "Bezahlt")!)) is null; i++) k.Weiter(5); return f; }

        Versuch("Zahltag", () =>
        {
            var tage = ((System.Text.Json.JsonElement)Feld(R, "D")).GetProperty("fahrt").GetProperty("frist_tage");
            int t = tage.GetProperty("tour").GetInt32(), x = tage.GetProperty("expedition").GetInt32(); var f = Geplant()!;
            P("Zahltag", $"{f.Art}: Abreise minus Frist", f.Abreise.AddDays(-(f.Art == Fahrtart.Tour ? t : x)), k.Geld.Zahltag(f));
        });

        Versuch("Arbeitet", () =>
        {
            int n = k.Bestand.Lebende.Select(p => p.Nummer).First(x => x != ich && k.Geld.Beruf(x) is "OFFICE_ADMIN" or "TRADESPERSON" && k.Leute.KrankBis(x) is null);
            var g = StandVon(k, n); var frei = (IList)Feld(g, "Frei")!; Setze(g, "GesperrtBis", default(DateOnly)); frei.Clear();
            var tag = k.Heute.AddDays(30); while (!k.Geld.Arbeitet(n, tag) || !k.Geld.Arbeitet(n, tag.AddDays(1)) || !k.Geld.Arbeitet(n, tag.AddDays(-1))) tag = tag.AddDays(1);
            var typ = frei.GetType().GetGenericArguments()[0]; var bau = typ.GetConstructors().OrderByDescending(c => c.GetParameters().Length).FirstOrDefault();
            object neu = Activator.CreateInstance(typ, true) ?? throw new Exception(); Setze(neu, "Von", tag); Setze(neu, "Bis", tag); frei.Add(neu);
            P("Arbeitet", "freier Tag: davor, am Tag, danach", "True False True", $"{k.Geld.Arbeitet(n, tag.AddDays(-1))} {k.Geld.Arbeitet(n, tag)} {k.Geld.Arbeitet(n, tag.AddDays(1))}"); frei.Clear();
            Setze(g, "GesperrtBis", tag); P("Arbeitet", "gesperrt bis zum Tag: davor nein, am Tag wieder", "False True", $"{k.Geld.Arbeitet(n, tag.AddDays(-1))} {k.Geld.Arbeitet(n, tag)}");
        });

        Versuch("Vermarkten nach einem Jahr", () =>
        {
            var rechte = (IDictionary)Feld(geld, "_rechte")!; var typ = rechte.GetType().GetGenericArguments()[1];
            var stufen = Enum.GetValues(typ.GetProperty("Stufe", F)!.PropertyType);
            var erlaubt = Art("Geldregeln").GetMethod("Erlaubt", F)!; int gepr = 0, fehl = 0;
            var ende1 = k.Heute.AddYears(-1);
            foreach (var st in stufen) foreach (Vermarktung was in Enum.GetValues<Vermarktung>())
                foreach (var (ende, jahr) in new[] { (ende1.AddDays(1), 0), (ende1, 1) })
                {
                    var bau = typ.GetConstructors().First(c => c.GetParameters().Length == 4);
                    rechte[999999] = bau.Invoke(new object[] { 999999, 12345, st, ende }); gepr++;
                    if (k.Geld.DarfVermarkten(ich, 999999, was) != (bool)erlaubt.Invoke(null, new object[] { st, was, jahr })!) fehl++;
                }
            rechte.Remove(999999); P("DarfVermarkten", $"{gepr} Fälle: ein Tag vor Ablauf des Jahres und genau am Jahrestag", 0, fehl);
        });

        Versuch("Stiftung zu spät", () =>
        {
            var f = Geplant()!; var termin = (DateOnly)Rufe(geld, "Termin", k.Heute)!; var alt = f.Abreise;
            var tage = ((System.Text.Json.JsonElement)Feld(R, "D")).GetProperty("fahrt").GetProperty("frist_tage").GetProperty(f.Art == Fahrtart.Tour ? "tour" : "expedition").GetInt32();
            Setze(f, "Abreise", termin.AddDays(tage)); var a = k.Geld.WasSagtDieStiftung("stiftung_01", f.Nr).ToString(); Setze(f, "Abreise", termin.AddDays(tage + 1)); var b = k.Geld.WasSagtDieStiftung("stiftung_01", f.Nr).ToString(); Setze(f, "Abreise", alt);
            P("WasSagtDieStiftung", "Entscheidung genau am Zahltag: zu spät", "ZuSpaet", a); P("WasSagtDieStiftung", "Entscheidung einen Tag vor dem Zahltag: nicht zu spät", false, b == "ZuSpaet");
            P("Termin", "31.1. zählt nicht mehr, dann 30.9.", new DateOnly(1980, 9, 30), Rufe(geld, "Termin", new DateOnly(1980, 1, 31))!); P("Termin", "30.1.", new DateOnly(1980, 1, 31), Rufe(geld, "Termin", new DateOnly(1980, 1, 30))!);
        });
        Console.WriteLine($"stimmt {ok}, Abweichung {nein}");
    }
}
