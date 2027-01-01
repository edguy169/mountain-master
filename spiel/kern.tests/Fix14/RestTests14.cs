using System.Reflection;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Notfall;

namespace MountainMaster.Tests.Fix14;

/// <summary>FIX-14 Teil E, der Rest von Prüfer 7 und die Panik nach dem Konzept (P129).</summary>
public static class Rest14Tests
{
    private const BindingFlags Alles = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
    private static void Setze(object o, string name, object? wert) { var t = o.GetType(); if (t.GetProperty(name, Alles) is { } p) p.SetValue(o, wert); else t.GetField(name, Alles)!.SetValue(o, wert); }

    /// <summary>Punkt 1: Erzählen sie vom Nebel oder vom Gewitter, dann ist es auch beim Klettern und beim Entscheiden da, ohne zu speichern und zu laden.</summary>
    [Pruefung] public static void Erzaehltes_Wetter_gilt_sofort()
    {
        int nebel = 0, blitz = 0; foreach (var (nr, wahl) in new[] { (2, "11_wolken_weiter"), (4, "11_wolken_weiter") })
        {
            using var g = new GanzeKindheit(nr, true) { Stark = true }; g.Will.Add(wahl); g.Gesehen = k =>
            {
                if (k.Gezeigt != Seitennamen.AmBerg || k.Kern.Kindheit?.Lehrtour is not { Jetzt: { } l, Plan.Frei: false } || k.Kern.Bergtour?.Gruppen[0] is not { Stand: Gruppenstand.Unterwegs } gr) return; var (tag, uhr) = Verhaeltnisse.Zeit(DateOnly.FromDateTime(gr.Jetzt), gr.Jetzt.TimeOfDay.TotalHours);
                var da = k.Kern.Vorausschau.Lage(gr.Feld, gr.Jetzt); if (l.Id == "nebel") { nebel++; Ist.Wahr(k.Kern.Welt!.WetterAn(gr.Feld, tag, uhr).Nebel && da.Nebel, $"Nebel erzählt, aber am Berg ist {Vorausschau.Grob(da)}"); } if (l.Id == "donner" && k.Kern.Welt!.WetterAn(gr.Feld, tag, uhr).Gewitter) { blitz++; Ist.Wahr(da.Gewitter && da.Nass > 0, $"Gewitter erzählt, aber am Berg ist {Vorausschau.Grob(da)}"); }
            };
            g.Spiele("Bayern");
        }
        Console.WriteLine($"     {nebel} Karten mit Nebel, {blitz} mit Gewitter"); Ist.Wahr(nebel > 0 && blitz > 0, "beides kam vor");
    }

    /// <summary>Punkt 3: Der Mentor lehnt nicht endlos ab, was er selbst fertig gemacht hat. Mit dieser Startzahl hörte es früher nie auf.</summary>
    [Pruefung] public static void Der_Mentor_nimmt_eine_gute_Linie_an() { using var g = new GanzeKindheit(53, true) { Stark = true, Nur = "14" }; g.Spiele("Französische Alpen"); Ist.Wahr(g.Gemacht.Contains("linie/neue Linie"), "die neue Linie steht"); int zurueck = g.Weg.Split("linie/schritt_zurueck").Length - 1; Ist.Wahr(zurueck < 30, $"{zurueck} Mal zurückgenommen"); }

    /// <summary>Punkt 4: Im Steilen hält er sich fest, im Gehgelände rennt er bei schwerer Panik los, bei leichter bleibt er stehen. Die anderen laufen ihm nach, und es geht nur hinunter.</summary>
    [Pruefung] public static void In_Panik_rennt_er_wo_man_gehen_kann()
    {
        int rannte = 0, hielt = 0, verletzt = 0, felder = 0; foreach (int leute in new[] { 1, 2, 3 }) for (int s = 1; s <= 5; s++) foreach (var wie in new[] { Stufe.Leicht, Stufe.Schwer })
        {
            using var l = NotfalltourTests.Eiger(s, leute, 1985, stelle: .1 + .12 * s); var g = l.Gruppe; if (g.Stand != Gruppenstand.Unterwegs || l.Tour.Fertig || g.Stelle == 0 || g.Lebende.Count() != leute) continue; var m = g.Leute[^1]; var st = g.Abwaerts ? g.Naechste : g.Auf.Stellen[g.Stelle - 1]; bool flach = !st.Klettern && !g.Naechste.Klettern;
            Setze(m.Gemuet, nameof(Gemuet.Panik), wie); Setze(m.Gemuet, nameof(Gemuet.PanikBis), (DateTime?)g.Jetzt.AddHours(2)); int ab = l.Tour.Ereignisse.Count; bool will = (bool)typeof(Bergtour).GetMethod("RenntLos", Alles)!.Invoke(l.Tour, new object[] { g, m, wie })!; Ist.Gleich(wie == Stufe.Schwer && !st.Klettern && (!g.Abwaerts || !g.Naechste.Klettern), will, $"{leute} Leute, Stelle {g.Stelle}, {(flach ? "flach" : "steil")}, {wie}");
            if (!will) { hielt++; continue; } Setze(g, "Rennt", m.Nummer); int stelle = g.Stelle; bool auf = !g.Abwaerts; for (int i = 0; i < 400 && m.Gemuet.InPanik(g.Jetzt) != Stufe.Keine && g.Stand == Gruppenstand.Unterwegs && (int)(g.GetType().GetField("Rennt", Alles)!.GetValue(g)!) != 0; i++) if (!l.Tour.Schritt()) break;
            var kam = l.Tour.Ereignisse.Skip(ab).Select(e => e.Kennung).ToArray(); Ist.Gleich(1, kam.Count(k => k == "berg.panik_rennt"), "einmal steht da, dass er rennt: " + string.Join(" ", kam)); rannte++; felder += Math.Abs(g.Stelle - stelle); if (auf && !g.Abwaerts) Ist.Wahr(g.Stelle <= stelle, "hinunter"); if (m.Koerper.Leiden.Any(x => x.Art != Zustandsart.Panik) || !m.Lebt) verletzt++;
        }
        Console.WriteLine($"     {rannte} Mal losgerannt, im Mittel {(double)felder / Math.Max(1, rannte):0.0} Stellen, {verletzt} danach verletzt, {hielt} Mal festgehalten"); Ist.Wahr(rannte > 5 && hielt > 5 && felder > 0, "beides kam vor");
    }
}
