using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Entscheiden;

namespace MountainMaster.Tests.Rettung;

/// <summary>RETTUNG Punkt 4: der Einsatz mit seinen Schritten, als Helfer, als Opfer und als einer, der abbricht.</summary>
public static class EinsatzTests
{
    private const string Westflanke = "MM_NEU_EIGER_ABSTIEG"; private const System.Reflection.BindingFlags B = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
    /// <summary>Zwei Gruppen einer Tour am Eiger. Die obere hat einen Schwerverletzten, in der unteren ist der Spieler.</summary>
    internal static (Wand W, Berggruppe Oben, int Opfer) Zwei(long saat, int jahr = 1966, int unten = 3, int abstand = 5, Stufe wie = Stufe.SehrSchwer)
    {
        var l = Wand.Stelle(Ort.Eiger, Westflanke, jahr, saat, unten + 2, true, (_, w) => w.Stellen.Count / 3, weise: Spielweise.Selbst, monat: 7); var g = l.Gruppe; var hoch = g.Leute.Skip(unten).ToArray();
        var z = (Berggruppe)typeof(Bergtour).GetMethod("Spalte", B)!.Invoke(l.Tour, new object[] { g, hoch })!; Wand.Setze(z, "Stelle", g.Stelle + abstand); Wand.Setze(z, "NeuEntscheiden", true); l.Kern.Koerperregeln.Verletze(hoch[^1].Koerper, Kern.Zustandsart.Beinbruch, wie); l.Tour.Ereignisse.Clear(); return (l, z, hoch[^1].Nummer);
    }

    [Pruefung("test")]
    public static void Als_Helfer_durch_alle_Schritte()
    {
        int fertig = 0, geholfen = 0, gerettet = 0; foreach (int saat in new[] { 1, 2, 3, 4 })
        {
            var (l, z, opfer) = Zwei(saat); using (l)
            {
                var schritte = new List<Einsatzschritt>(); var fragen = new List<Nothandlung>(); void Merke() { if (l.Tour.Einsatz is { } e && (schritte.Count == 0 || schritte[^1] != e.Schritt)) schritte.Add(e.Schritt); }
                bool zuEnde = l.Laufe(q => { Merke(); fragen.AddRange(q.Moeglich.Select(m => m.Was)); int i = q.Moeglich.ToList().FindIndex(m => m.Was is Nothandlung.Hingehen or Nothandlung.AlleGehen or Nothandlung.MitAllem or Nothandlung.Versorgen or Nothandlung.Hinunterbringen); return i < 0 ? q.Rat : i; }, f => { Merke(); int i = l.Gruppe.Stand == Gruppenstand.BeiAnderen ? f.Moeglich.ToList().FindIndex(m => m.Art is Was.Weiter or Was.Abstieg) : -1; return i < 0 ? f.Rat.Nr : i; });
                Console.WriteLine($"       {saat}: {string.Join(" ", schritte)} | {l.Kurz}"); if (zuEnde) fertig++; if (l.Hat("berg.einsatz_beginnt") > 0) geholfen++; if (l.Tour.Gruppen.SelectMany(g => g.Leute).First(m => m.Nummer == opfer).Lebt) gerettet++;
                Ist.Gleich(5, l.Tour.Gruppen.Sum(g => g.Leute.Count), "niemand geht verloren"); foreach (var g in l.Tour.Gruppen) Ist.Wahr(g.Stand is Gruppenstand.Unten or Gruppenstand.AlleTot or Gruppenstand.Gerettet, "endet mit " + g.Stand);
                if (l.Hat("berg.einsatz_beginnt") > 0) Ist.Wahr(fragen.Contains(Nothandlung.Hingehen) && fragen.Contains(Nothandlung.ZuZweit) && schritte.Contains(Einsatzschritt.Hinkommen), "Lage, Trupp, Hinkommen");
            }
        }
        Console.WriteLine($"       {fertig} zu Ende, {geholfen} Einsätze, {gerettet} von 4 Verletzten leben"); Ist.Gleich(4, fertig, "jede Tour geht zu Ende"); Ist.Wahr(geholfen >= 3 && gerettet >= 2, "der Spieler hilft, und es nützt");
    }

    /// <summary>Abbrechen geht in jedem Schritt, und die Tour geht danach ordentlich zu Ende.</summary>
    [Pruefung("test")]
    public static void Abbrechen_geht_in_jedem_Schritt()
    {
        var wo = new HashSet<Einsatzschritt>(); foreach (var ab in new[] { Einsatzschritt.Lage, Einsatzschritt.Trupp, Einsatzschritt.Ausruestung, Einsatzschritt.Hinkommen, Einsatzschritt.Versorgen, Einsatzschritt.Hinunterbringen, Einsatzschritt.Warten })
        {
            var (l, z, opfer) = Zwei(2); using (l)
            {
                bool brach = false; for (int n = 0; n < 6000 && !l.Tour.Fertig; n++)
                {
                    if (!brach && l.Tour.Einsatz is { Abbrechen: true } e && (l.Tour.Notfrage?.Schritt ?? e.Schritt) == ab) { Ist.Wahr(l.Tour.BrichEinsatzAb(), "bricht ab: " + ab); brach = true; wo.Add(ab); Ist.Wahr(l.Tour.Notfrage is null && l.Tour.Frage is null, "keine Frage mehr offen"); }
                    l.Tour.Schritt(); if (l.Tour.Frage is { } f) { int i = !brach ? f.Moeglich.ToList().FindIndex(m => m.Art is Was.Weiter or Was.Abstieg) : -1; if (brach || ab != Einsatzschritt.Hinkommen || l.Tour.Einsatz?.Schritt != ab) l.Tour.Antworte(i < 0 ? f.Rat.Nr : i); }
                    if (l.Tour.Notfrage is { } q && (brach || (q.Schritt ?? l.Tour.Einsatz?.Schritt) != ab)) { int i = brach ? q.Moeglich.ToList().FindIndex(m => m.Was is Nothandlung.NichtHelfen or Nothandlung.Weggehen) : q.Moeglich.ToList().FindIndex(m => m.Was is Nothandlung.Hingehen or Nothandlung.AlleGehen or Nothandlung.MitAllem or Nothandlung.Versorgen or Nothandlung.Hinunterbringen); l.Tour.AntworteNotfall(i < 0 ? q.Rat : i); }
                }
                Console.WriteLine($"       {ab}: {(brach ? "abgebrochen" : "kam nicht vor")}, {l.Kurz}"); Ist.Wahr(l.Tour.Fertig, ab + ": geht zu Ende"); Ist.Gleich(5, l.Tour.Gruppen.Sum(g => g.Leute.Count), "niemand geht verloren");
            }
        }
        Ist.Wahr(wo.IsSupersetOf(new[] { Einsatzschritt.Lage, Einsatzschritt.Trupp, Einsatzschritt.Hinkommen }), "in jedem Schritt davor"); Ist.Wahr(wo.Contains(Einsatzschritt.Versorgen) || wo.Contains(Einsatzschritt.Hinunterbringen) || wo.Contains(Einsatzschritt.Warten), "und bei ihm");
    }

    /// <summary>Mitten auf dem Hinweg gespeichert, geht es genauso weiter.</summary>
    [Pruefung("test")]
    public static void Mitten_im_Einsatz_gespeichert()
    {
        var (l, z, opfer) = Zwei(2); using (l)
        {
            int Will(Notfallfrage q) { int i = q.Moeglich.ToList().FindIndex(m => m.Was is Nothandlung.Hingehen or Nothandlung.ZuZweit or Nothandlung.MitAllem or Nothandlung.Versorgen or Nothandlung.Hinunterbringen); return i < 0 ? q.Rat : i; }
            l.Laufe(Will, bis: () => l.Tour.Gruppen.Any(g => g.Hilfsgang is { Schritt: Einsatzschritt.Hinkommen } && g.Stelle > 0)); Ist.Wahr(l.Tour.Einsatz?.Schritt == Einsatzschritt.Hinkommen, "auf dem Hinweg: " + l.Kurz); string text = JsonSerializer.Serialize(l.Kern.Speicherstand()); Spielkern Neu() { var k = KletterHilfe.Neu(1); k.Uebernehme(JsonSerializer.Deserialize<Spielstand>(text)!); return k; }
            using var a = Neu(); Ist.Gleich(text, JsonSerializer.Serialize(a.Speicherstand()), "geladen und wieder gespeichert ist dasselbe"); using var b = Neu(); string Weiter(Spielkern k) { var w = new Wand(k, k.Bergtour!, k.Bergtour!.Gruppen[0]); Ist.Wahr(w.Laufe(Will), "zu Ende"); return JsonSerializer.Serialize(k.Speicherstand()); } Ist.Gleich(Weiter(a), Weiter(b), "beide gehen gleich weiter");
        }
    }

    /// <summary>Andere Teams haben auf dem Hinweg dieselbe Gefahr. Trifft es einen, kehren sie um, und jetzt braucht er Hilfe.</summary>
    [Pruefung("test")]
    public static void Auch_die_Helfer_koennen_verungluecken()
    {
        int unterwegs = 0, pech = 0, da = 0; for (int s = 0; s < 6; s++) foreach (bool immer in new[] { false, true })
        {
            using var k = AndereTeams.TeamHilfe.Kern(1966, 9 + s); k.Wuerfel.Seed($"helfer|{s}"); var tag = AndereTeams.TeamHilfe.GuterTag(k, new DateOnly(1966, 7, 1)); var x = k.BeginneMitAnderen(tag, false); var a = k.LegeTeamAn(AndereTeams.TeamHilfe.Leute(k, 2, 7), Westflanke, tag, beginn: tag.ToDateTime(new TimeOnly(3, 0))); var b = k.LegeTeamAn(AndereTeams.TeamHilfe.Leute(k, 4, 8), Westflanke, tag, beginn: tag.ToDateTime(new TimeOnly(3, 20)));
            AndereTeams.TeamHilfe.Bis(k, tag.ToDateTime(new TimeOnly(8, 0))); k.Koerperregeln.Verletze(a.Leute.First().Koerper, Zustandsart.Beinbruch, Stufe.Schwer); bool war = false;
            AndereTeams.TeamHilfe.Bis(k, tag.ToDateTime(TimeOnly.MinValue).AddDays(6), () => { if (a.Tour!.Gruppen.FirstOrDefault(g => g.Not is not null)?.Not is { } n && typeof(Notlage).GetProperty("Kommen", B)!.GetValue(n) is List<(DateTime Da, int[] Wer, double Gefahr)> l && l.Count > 0) { war = true; if (immer) for (int i = 0; i < l.Count; i++) l[i] = (l[i].Da, l[i].Wer, 1); else for (int i = 0; i < l.Count; i++) Ist.Wahr(l[i].Gefahr is >= 0 and < .5, $"so gefährlich ist der Weg nicht: {l[i].Gefahr:P1}"); } return !a.AmBerg && !b.AmBerg; });
            bool traf = a.Tour!.Notmeldungen.Any(m => m.Schluessel == "notfall.helfer_verunglueckt"), kamen = a.Tour.Notmeldungen.Any(m => m.Schluessel == "notfall.helfer_da"); if (war && immer) unterwegs++; if (traf) pech++; if (kamen) da++; Console.WriteLine($"       {s} {(immer ? "Pech" : "normal")}: unterwegs {war}, verunglückt {traf}, angekommen {kamen}; Helfer {string.Join(" ", b.Tour!.Gruppen.Select(g => g.Leute.Count + " " + g.Stand))}");
            Ist.Gleich(4, b.Tour.Gruppen.Sum(g => g.Leute.Count), "die Helfer sind danach wieder bei ihrem Team"); if (immer && war) Ist.Wahr(b.Leute.Any(l => !l.Lebt || Koerperregeln.Schlimmste(l.Koerper) >= Stufe.Mittel) || !traf, "einen hat es erwischt");
        }
        Console.WriteLine($"       {unterwegs} mal unterwegs, {pech} mal verunglückt, {da} mal angekommen"); Ist.Wahr(pech > 0 && da > 0, "beides kommt vor");
    }

    /// <summary>Hört der Spieler von einem anderen Team, dass jemand Hilfe braucht, geht er dieselben Schritte.</summary>
    [Pruefung("test")]
    public static void Der_Spieler_hilft_einem_anderen_Team()
    {
        int gefragt = 0, geholfen = 0; for (int s = 0; s < 8 && geholfen < 3; s++)
        {
            using var k = AndereTeams.TeamHilfe.Kern(1966, 9 + s); var tag = AndereTeams.TeamHilfe.GuterTag(k, new DateOnly(1966, 7, 1)); var ich = AndereTeams.TeamHilfe.Spieler(k, Westflanke, tag, 3, 8); ich.Spielweise = Spielweise.Selbst; var x = k.BeginneMitAnderen(tag, false); var b = k.LegeTeamAn(AndereTeams.TeamHilfe.Leute(k, 2, 7), Westflanke, tag, beginn: tag.ToDateTime(new TimeOnly(3, 0)));
            var schritte = new HashSet<Einsatzschritt>(); bool verletzt = false; int opfer = b.Leute.First().Nummer, n = 0; while (!ich.Fertig && ++n < 9000)
            {
                k.SchrittAmBerg(); if (ich.Einsatz is { } e) schritte.Add(e.Schritt); if (!verletzt && ich.Gruppen[0].Jetzt.Hour >= 8) { verletzt = true; k.Koerperregeln.Verletze(b.Leute.First().Koerper, Zustandsart.Beinbruch, Stufe.SehrSchwer); }
                if (x.Frage is { } f) { gefragt++; x.Antworte(true); } if (ich.Frage is { } q) ich.Antworte(ich.Gruppen.Any(g => g.Hilfsgang is not null) ? Math.Max(0, q.Moeglich.ToList().FindIndex(m => m.Art is Was.Weiter or Was.Abstieg)) : q.Rat.Nr);
                if (ich.Notfrage is { } u) { int i = u.Moeglich.ToList().FindIndex(m => m.Was is Nothandlung.Hingehen or Nothandlung.AlleGehen or Nothandlung.MitAllem or Nothandlung.Versorgen or Nothandlung.Hinunterbringen); ich.AntworteNotfall(i < 0 ? u.Rat : i); }
            }
            if (schritte.Contains(Einsatzschritt.Hinkommen) || schritte.Contains(Einsatzschritt.Versorgen)) geholfen++; Console.WriteLine($"       {s}: {string.Join(" ", schritte)}; Spieler {string.Join(" ", ich.Gruppen.Select(g => g.Leute.Count + " " + g.Stand))}, die anderen {string.Join(" ", b.Tour!.Gruppen.Select(g => g.Leute.Count + " " + g.Stand))}"); Ist.Wahr(ich.Fertig, "geht zu Ende");
            Ist.Gleich(1, ich.Gruppen.Concat(b.Tour.Gruppen).Count(g => g.Leute.Any(l => l.Nummer == opfer)), "das Opfer ist genau einmal da");
        }
        Console.WriteLine($"       {gefragt} mal gefragt, {geholfen} mal geholfen"); Ist.Wahr(geholfen > 0, "man kann anderen helfen");
    }

    /// <summary>Die Karte hat sich geändert, während die eigene Gruppe bei einem Verletzten war und niemand mehr beim Rucksack stand (FIX-13 E). Auch dann lässt sich laden und zu Ende gehen.</summary>
    [Pruefung("test")]
    public static void Geaenderte_Karte_mitten_im_Einsatz()
    {
        var (l, z, _) = Zwei(2); using (l)
        {
            foreach (var g in new[] { l.Gruppe, z }) { Wand.Setze(g, "Ab", g.Auf.Zurueck()); } l.Laufe(q => Math.Max(0, q.Moeglich.ToList().FindIndex(m => m.Was is Nothandlung.Hingehen or Nothandlung.AlleGehen or Nothandlung.MitAllem)), bis: () => l.Gruppe.Stand == Gruppenstand.BeiAnderen); Ist.Gleich(0, l.Gruppe.Leute.Count, "alle sind hingegangen");
            using var b = KletterHilfe.Neu(1); b.Uebernehme(JsonSerializer.Deserialize<Spielstand>(JsonSerializer.Serialize(l.Kern.Speicherstand()).Replace("\"spiegel\":1", "\"spiegel\":0", StringComparison.Ordinal))!); b.Bergtour!.Spielweise = Spielweise.Ueberspringen; int n = 0; while (!b.Bergtour.Fertig && n++ < 100) b.Bergtour.Laufe(200); Ist.Wahr(b.Bergtour.Fertig, "geht zu Ende"); Ist.Gleich(5, b.Bergtour.Gruppen.Sum(g => g.Leute.Count), "niemand geht verloren");
        }
    }
}
