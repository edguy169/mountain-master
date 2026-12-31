using System.Collections;
using System.Linq;
using System.Reflection;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Leute;

namespace Redwm;
public static partial class Befehle
{
    private static object Ruf(object o, string name, params object[] a) => o.GetType().GetMethods(Alles).First(m => m.Name == name && m.GetParameters().Length == a.Length).Invoke(o, a);
    private static object Feld(object o, string name)
    {
        for (var t = o.GetType(); t is not null; t = t.BaseType)
        {
            if (t.GetField(name, Alles | BindingFlags.DeclaredOnly) is { } f) return f.GetValue(o);
            if (t.GetProperty(name, Alles | BindingFlags.DeclaredOnly) is { } p) return p.GetValue(o);
        }
        throw new Exception("kein Feld " + name);
    }

    private static string Wert(object v) => v switch
    {
        null => "null", string s => s,
        IDictionary d => "{" + string.Join(",", d.Keys.Cast<object>().Select(k => k + "=" + Wert(d[k])).OrderBy(x => x, StringComparer.Ordinal)) + "}",
        IEnumerable e => "[" + string.Join(",", e.Cast<object>().Select(Wert)) + "]",
        _ => v.ToString()
    };

    private static readonly string[] KindFelder = { "Stand", "Region", "Alter", "_szene", "Spieler", "Freund", "Mentor", "ZweiterMentor", "Beruf", "PruefungGeschafft", "FreundGeschafft", "SeilGeschenkt", "Spektakulaer", "_allein", "_verletzt", "_gespielt", "_schwere", "_tage", "_oft", "_schwer", "_bestandenMit", "_folge", "_gelernt", "_was", "_koennen", "_freundKoennen", "_training", "_touren", "Weg", "NeueRoute", "NeueRouteAusgang", "_gegangen", "_geprueft", "_freundGeprueft", "_ruhig" };
    private static readonly string[] LehrFelder = { "Teil", "_nr", "_versuche", "_offen", "Folge", "_marken", "_weg", "Gaeste", "_gesperrt", "_gewitter", "_nebel", "Erlebt" };

    /// <summary>Kindheit von Hand durchspielen, nach jedem Schritt speichern, laden, vergleichen.</summary>
    public static void Kindlauf(int ab, int wieviele, int sekunden)
    {
        var uhr = System.Diagnostics.Stopwatch.StartNew();
        var proben = new Dictionary<string, int>(); var fehler = new Dictionary<string, string>(); var ende = new Dictionary<string, int>();
        for (int s = ab; s < ab + wieviele && uhr.Elapsed.TotalSeconds < sekunden; s++)
        {
            var zufall = new Random(s);
            var kern = Welt.NeuerKern(s);
            var reg = Kindheit.Regionen(kern); var region = reg.Keys.OrderBy(x => x, StringComparer.Ordinal).ElementAt(s % reg.Count); var ort = reg[region][zufall.Next(reg[region].Count)];
            var vorlage = MountainMaster.Kern.Karriere.Leute.Kindheit.Heimat(kern, region, ort);
            var wahl = NeuerKletterer.Gewuerfelt(kern.Anlage, kern.Kartei, kern.Wuerfel, 1963);
            var angaben = new Kindheitsangaben(region, ort, "Toni", "Test", wahl.Aussehen, Talentstufe.Normal, (Schwerpunkt)(s % 6), wahl.Eigenschaften.ToArray(), s);
            Kindheit k;
            try { k = kern.BeginneKindheit(angaben); } catch (Exception x) { fehler["Beginn " + region] = x.Message; continue; }
            for (int schritt = 0; schritt < 600 && uhr.Elapsed.TotalSeconds < sekunden; schritt++)
            {
                k = kern.Kindheit;
                // Speichern, laden, vergleichen
                try
                {
                    var neu = Welt.Geladen(kern, s); var n = neu.Kindheit;
                    var lehr = k.Lehrtour is not null;
                    proben["Stand " + (lehr ? "in einer Lehrtour" : "zwischen den Touren")] = proben.GetValueOrDefault("Stand " + (lehr ? "in einer Lehrtour" : "zwischen den Touren")) + 1;
                    foreach (var f in KindFelder) { string a = Wert(Feld(k, f)), b = n is null ? "keine Kindheit" : Wert(Feld(n, f)); proben["Kindheit." + f] = proben.GetValueOrDefault("Kindheit." + f) + 1; if (a != b) fehler["Kindheit." + f] = $"Saat {s} Schritt {schritt}: vorher {a}, nachher {b}"; }
                    if (lehr) foreach (var f in LehrFelder) { string a = Wert(Feld(k.Lehrtour, f)), b = n?.Lehrtour is null ? "keine Lehrtour" : Wert(Feld(n.Lehrtour, f)); proben["Lehrtour." + f] = proben.GetValueOrDefault("Lehrtour." + f) + 1; if (a != b) fehler["Lehrtour." + f] = $"Saat {s} Schritt {schritt}: vorher {a}, nachher {b}"; }
                    string j1 = Json(kern), j2 = Json(neu); proben["Spielstand gleich"] = proben.GetValueOrDefault("Spielstand gleich") + 1;
                    if (j1 != j2) { int i = 0; while (i < Math.Min(j1.Length, j2.Length) && j1[i] == j2[i]) i++; fehler["Spielstand " + schritt] = $"Saat {s}: ...{j1.Substring(Math.Max(0, i - 80), Math.Min(160, j1.Length - Math.Max(0, i - 80)))} | ...{j2.Substring(Math.Max(0, i - 80), Math.Min(160, j2.Length - Math.Max(0, i - 80)))}"; }
                    string q1 = k.Jetzt is { } a1 ? a1.Kennung + " " + a1.Antworten.Count : "-", q2 = n?.Jetzt is { } a2 ? a2.Kennung + " " + a2.Antworten.Count : "-"; proben["Frage gleich"] = proben.GetValueOrDefault("Frage gleich") + 1; if (q1 != q2) fehler["Frage"] = $"Saat {s} Schritt {schritt}: {q1} / {q2}";
                }
                catch (Exception x) { fehler["Laden " + (x.InnerException ?? x).GetType().Name] = $"Saat {s} Schritt {schritt}: {(x.InnerException ?? x).Message} {(x.InnerException ?? x).StackTrace?.Split('\n').FirstOrDefault()}"; }

                // weiterspielen
                try
                {
                    if (k.Lehrtour is { } t)
                    {
                        int w = zufall.Next(10);
                        if (t.Jetzt is { } l && w < 6) { if (t.Knoepfe.Count > 0 && zufall.Next(3) > 0) Ruf(t, "Waehle", zufall.Next(t.Knoepfe.Count)); else Ruf(t, "Getan", t.Wartet ? "gedreht" : l.Id); }
                        else if (w < 9) Ruf(t, "Weiter");
                        else Ruf(k, "NachLehrtour", zufall.Next(2) == 0);
                        if (schritt % 40 == 39 && k.Lehrtour is not null) Ruf(k, "NachLehrtour", true);
                    }
                    else
                    {
                        var j = k.Jetzt; if (j is null) break;
                        if (j.Tour.Length > 0 && zufall.Next(2) == 0) Ruf(k, "BeginneLehrtour", j.Tour, 0);
                        else k.Antworte(zufall.Next(3) == 0 ? j.Vorschlag : zufall.Next(j.Antworten.Count));
                    }
                }
                catch (Exception x) { var i = x.InnerException ?? x; fehler["Spielen " + i.GetType().Name + " " + i.Message] = $"Saat {s} Schritt {schritt} {i.StackTrace?.Split('\n').FirstOrDefault()}"; try { if (k.Lehrtour is not null) Ruf(k, "NachLehrtour", false); else if (k.Jetzt is { } j) k.Antworte(j.Vorschlag); else break; } catch { break; } }
            }
            ende[kern.Kindheit.Stand.ToString()] = ende.GetValueOrDefault(kern.Kindheit.Stand.ToString()) + 1;
        }
        foreach (var p in proben.OrderBy(x => x.Key, StringComparer.Ordinal)) Console.WriteLine($"{p.Key}\t{p.Value}");
        Console.WriteLine("Ende: " + string.Join(", ", ende.Select(x => x.Key + " " + x.Value)));
        Console.WriteLine($"Abweichungen und Fehler: {fehler.Count}"); foreach (var f in fehler.Take(40)) Console.WriteLine($"  {f.Key}: {f.Value}");
    }
}
