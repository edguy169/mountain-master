using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Tests.Rettung;

/// <summary>Nur für die Probe der Oberfläche (probe_rettung.py): stellt mitten in einer Tour eine Notlage her. Gespielt wird sie danach über die echten Knöpfe.</summary>
internal static class Notprobe
{
    private const BindingFlags B = BindingFlags.Instance | BindingFlags.NonPublic;
    public static string Tu(Spielkern k, string was)
    {
        var t = k.Bergtour; var g = t?.Gruppen.FirstOrDefault(x => x.Leute.Any(l => l.Spieler)); var ich = g?.Leute.FirstOrDefault(l => l.Spieler);
        switch (was)
        {
            // Die anderen gehen ein Stück voraus, und einer bricht sich dort das Bein
            case "voraus" or "partner" when g!.Leute.All(l => l.Spieler || !l.Lebt): return "";          // er ist schon ohne die anderen unterwegs
            case "voraus": { var andere = g!.Leute.Where(l => !l.Spieler).TakeLast(2).ToArray(); var z = (Berggruppe)typeof(Bergtour).GetMethod("Spalte", B)!.Invoke(t, new object[] { g, andere })!; Wand.Setze(z, "Stelle", Math.Min(g.Stelle + 4, g.Weg.Stellen.Count - 1)); Wand.Setze(z, "NeuEntscheiden", true); k.Koerperregeln.Verletze(andere[^1].Koerper, Zustandsart.Beinbruch, Stufe.SehrSchwer); return andere[^1].Wer.Name; }
            case "partner": { var l = g!.Leute.Last(l => !l.Spieler && l.Lebt); k.Koerperregeln.Verletze(l.Koerper, Zustandsart.Beinbruch, Stufe.SehrSchwer); return l.Wer.Name; }
            case "zeig": return string.Join(" | ", t!.Gruppen.Select(x => $"{x.Nr} {x.Stand} {x.Jetzt:dd. HH:mm} St.{x.Stelle}/{x.Weg.Stellen.Count} {(x.Abwaerts ? "ab" : "auf")} [{string.Join(",", x.Leute.Select(l => l.Wer.Vorname + (l.Lebt ? "" : "+")))}] {(x.Hilfsgang is { } h ? $"Gang {h.Schritt} zu {h.Ziel}" : "")} {(x.Not is { } n ? $"Not {n.Art}" : "")}")) + " :: " + string.Join(" ", k.Szenen!.Tagebuch.TakeLast(2).SelectMany(s => s.Ergebnis.Concat(s.Jetzt)).Select(s => s.Kennung));
            case "verschuettet": UnglueckTests.Begrabe(g!, MountainMaster.Kern.Gefahren.Verschuettung.Flach); return g!.Leute[^1].Wer.Name;
            // Allein und ohne Seil auf einem Band, und die nächste Stelle ist ihm zu schwer
            case "fest": for (int i = 0; i < 10; i++) ich!.Wer[(Faehigkeit)i] = 5; Wand.Setze(g!, "Stelle", FestsitzenTests.Wo(k.Gelaende!, g!.Weg, true)); Wand.Setze(g, "NeuEntscheiden", true); Wand.Setze(t!, "Frage", null); Wand.Setze(t!, "_offen", null); g.Seile.Clear(); typeof(MountainMaster.Kern.Szenen.Szenenfolge).GetMethod("Umgeplant", B)!.Invoke(k.Szenen, null); return "Stelle " + g.Stelle;
            case "ich": k.Koerperregeln.Verletze(ich!.Koerper, Zustandsart.Beinbruch, Stufe.SehrSchwer); return ich.Wer.Name;
            case "alle_tot": foreach (var l in g!.Leute) DanachTests.Stirbt(l.Koerper); return g.Leute.Count.ToString();
            case "ich_tot": DanachTests.Stirbt(ich!.Koerper); return ich.Wer.Name;
            // In einer Expedition kommen zwei nicht zurück
            case "fehlt": { var x = k.Expedition!; var s = x.Leute.First(l => l.M.Spieler); Wand.Setze(s, "Wo", 1); Wand.Setze(s.M.Koerper, "Energie", 90.0); var weg = x.Da.Where(l => l.Wo >= 1 && !l.M.Spieler && l.Nummer != x.Leiter).OrderByDescending(l => l.Wo).Take(2).ToArray(); foreach (var l in weg) { k.Koerperregeln.Verletze(l.M.Koerper, Zustandsart.Beinbruch, Stufe.Schwer); Wand.Setze(l, "Vermisst", new Vermisst(1, x.TagNr - 1)); } return weg.Length.ToString(); }
            default: throw new ArgumentException(was);
        }
    }
}
