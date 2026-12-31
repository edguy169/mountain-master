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
}
