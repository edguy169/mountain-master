using System.Collections;
using System.Linq;
using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using Asm = System.Reflection.Assembly;

namespace Redwm;
public static partial class Befehle
{
    private static object Thema(Karrierewelt k, string name) => typeof(Karrierewelt).GetProperty(name, Alles).GetValue(k);
    private static Type Art(string name) => typeof(Karrierewelt).Assembly.GetTypes().First(t => t.Name == name);
    private static object Neu(string name, params object[] a) => Activator.CreateInstance(Art(name), Alles, null, a, null);
    private static void Setze(object o, string name, object v)
    {
        for (var t = o.GetType(); t is not null; t = t.BaseType)
        {
            if (t.GetField(name, Alles | BindingFlags.DeclaredOnly) is { } f) { f.SetValue(o, v); return; }
            if (t.GetProperty(name, Alles | BindingFlags.DeclaredOnly) is { } p) { p.SetValue(o, v); return; }
        }
        throw new Exception("kein Feld " + name);
    }
    private static object Eintrag(object angaben, int wer)
    {
        var item = angaben.GetType().GetProperties(Alles).First(p => p.GetIndexParameters().Length == 1);
        return item.GetValue(angaben, new object[] { wer });
    }

    /// <summary>Angaben, die in den Läufen nie vorkamen, von Hand herstellen, speichern, laden, vergleichen.</summary>
    public static void Hand(int saat)
    {
        var w = Welt.Neu(saat, 300);
        for (int i = 0; i < 40 && w.K.Heute.Year < 1966; i++) w.K.Weiter(30);
        var k = w.K; var ich = w.Ich; var heute = k.Heute.DayNumber;
        var proben = new List<(string Name, Action Setzen, Func<Karrierewelt, Spielkern, string> Lesen)>();

        // Anhaltegründe zwischen zwei Tagen
        var halte = (IList)Feld(k, "_halte");
        proben.Add(("Halt (Grund, Wer, Text)", () => { halte.Add(Neu("Halt", Anhaltegrund.AmBerg, ich, null)); }, (x, _) => Wert(Feld(x, "_halte"))));

        // Form im Lernstand
        proben.Add(("Form (Fehlt, Am, Haelt)", () => { var l = Eintrag(Feld(Thema(k, "Leute"), "_lern"), ich); var form = (Array)Feld(l, "Form"); form.SetValue(Neu("Form", 0.4321, heute - 3, heute + 77), 1); }, (x, _) => Wert(Feld(Eintrag(Feld(Thema(x, "Leute"), "_lern"), ich), "Form"))));

        // Vorgeschichte aus der Kindheit
        var fr = Array.CreateInstance(Art("FruehereTour"), 2); fr.SetValue(Neu("FruehereTour", 1951, 3), 0); fr.SetValue(Neu("FruehereTour", 1958, 7), 1);
        proben.Add(("FruehereTour (Jahr, Stufe)", () => { Setze(Thema(k, "Leute"), "_mentor", 2); Setze(Thema(k, "Leute"), "_fruehereTouren", fr); }, (x, _) => Wert(Feld(Thema(x, "Leute"), "_fruehereTouren"))));

        // Sammeltouren für Listen
        proben.Add(("Sammeltour (Wert, Stil, Tag)", () => { var n = Eintrag(Feld(Thema(k, "Ruhm"), "_name"), ich); ((IDictionary)Feld(n, "Sammelt"))[3] = Neu("Sammeltour", 3.5, 5, heute - 9); }, (x, _) => Wert(Feld(Eintrag(Feld(Thema(x, "Ruhm"), "_name"), ich), "Sammelt"))));

        // Lawine am Berg, noch nicht abgerechnet
        var fahrt = k.Fahrten.Alle.LastOrDefault();
        var andere = k.Bestand.Lebende.Select(p => p.Nummer).Where(n => n != ich).Take(3).ToArray();
        proben.Add(("LawineAmBerg (alle 9)", () => ((IList)Feld(Thema(k, "Beziehungen"), "_lawinen")).Add(Neu("LawineAmBerg", fahrt, k.Heute.AddDays(-1), 3, andere[0], andere[1], new[] { andere[0] }, new[] { andere[1] }, new[] { andere[2] }, "Nordwand")),
            (x, _) => string.Join(";", ((IList)Feld(Thema(x, "Beziehungen"), "_lawinen")).Cast<object>().Select(l => Wert(((dynamic)null) is null ? string.Join(",", new[] { "Am", "Stufe", "Vorn", "Ausgeloest", "Erfasst", "Darueber", "Gewarnt", "Gang" }.Select(f => Wert(Feld(l, f)))) + ",Fahrt " + Wert(Feld(Feld(l, "Fahrt"), "Nr")) : "")))));

        // Kinder im Rückblick
        proben.Add(("Ruhmthema+Kind (Nummer, Geboren, Wer)", () => ((IList)Feld(Thema(k, "Ruhm"), "_kinder")).Add(Neu("Kind", 2, heute - 400, andere[0])), (x, _) => Wert(Feld(Thema(x, "Ruhm"), "_kinder"))));

        var vorher = new List<string>();
        foreach (var p in proben) { try { p.Setzen(); } catch (Exception e) { Console.WriteLine($"{p.Name}\tHERSTELLEN GING NICHT: {(e.InnerException ?? e).Message}"); } }
        foreach (var p in proben) vorher.Add(p.Lesen(k, w.Kern));
        var g = Welt.Geladen(w.Kern, saat);
        for (int i = 0; i < proben.Count; i++)
        {
            string nachher; try { nachher = proben[i].Lesen(g.Karrierewelt, g); } catch (Exception e) { nachher = "Fehler " + (e.InnerException ?? e).Message; }
            Console.WriteLine($"{proben[i].Name}\t{(vorher[i] == nachher ? "gleich" : "VERSCHIEDEN")}\t{Graph.Kurz(vorher[i], 150)}\t{Graph.Kurz(nachher, 150)}");
        }

        // Lernbuch der Expedition des Spielers
        var regelnArt = Art("Fernregeln");
        var regeln = Activator.CreateInstance(regelnArt, Alles, null, new object[] { k.Regeln.Daten["fern"] }, null);
        var buch = Neu("Expeditionslernen", regeln, new[] { 3, 4, 5 }, true, 8125.5, true);
        Setze(buch, "_gefuehrt", true); ((ISet<int>)Feld(buch, "_not")).Add(4); ((ISet<int>)Feld(buch, "_durch")).Add(5);
        var json = (System.Text.Json.Nodes.JsonObject)Ruf(buch, "Speichern");
        var zurueck = Art("Expeditionslernen").GetMethod("Laden", Alles | BindingFlags.Static).Invoke(null, new[] { System.Text.Json.Nodes.JsonNode.Parse(json.ToJsonString()), regeln });
        foreach (var f in new[] { "_eis", "_gipfel", "_flaschen", "_gefuehrt", "_not", "_durch" }) Console.WriteLine($"Expeditionslernen.{f}\t{(Wert(Feld(buch, f)) == Wert(Feld(zurueck, f)) ? "gleich" : "VERSCHIEDEN")}\t{Wert(Feld(buch, f))}\t{Wert(Feld(zurueck, f))}");
        Console.WriteLine($"Expeditionslernen._zettel\t{(((System.Text.Json.Nodes.JsonObject)Ruf(zurueck, "Speichern")).ToJsonString() == json.ToJsonString() ? "gleich" : "VERSCHIEDEN")}");
    }
}
