using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Rettung;

namespace MountainMaster.Tests.Fix14;

/// <summary>FIX-14 B, die übrigen Punkte zum Notfall.</summary>
public static class Notfall14Tests
{
    /// <summary>Punkte 11, 12 und 14: In „Was danach geschah“ hat jeder einen Namen, die Tage stehen der Reihe nach, und wann er geholt wurde, steht dabei.</summary>
    [Pruefung("test")] public static void Was_danach_geschah_mit_Namen_und_Tagen()
    {
        int namen = 0, geholt = 0; for (int saat = 1; saat <= 6; saat++) foreach (bool helfer in new[] { true, false })
        {
            using var l = Wand.Stelle(Ort.Eiger, "MM_NEU_EIGER_ABSTIEG", 1966, saat, 3, true, (_, w) => w.Stellen.Count / 3, bescheid: true, monat: 7); var g = l.Gruppe; int ich = g.Leute[0].Nummer; DanachTests.Stirbt(g.Leute[0].Koerper); var tag = DateOnly.FromDateTime(g.Jetzt);
            // Die eigenen Leute suchten und fanden ihn, und erst danach kamen sie in seine Gruppe
            if (helfer) { foreach (string k in new[] { "berg.suche", "berg.gefunden_tot" }) l.Kern.Bergtour!.Verlauf.Draussen.Add(new(k, tag.AddDays(-1), 9, g.Feld, new[] { g.Leute[1].Nummer, ich })); }
            var z = l.Kern.Danach(ich); var texte = l.Kern.Nachspieltexte(ich).Select(t => l.Kern.Texte.Hole(t.Text)).ToArray(); var tage = z.Where(x => x.Tag is not null).Select(x => x.Tag!.Value).ToArray();
            Ist.Wahr(tage.Zip(tage.Skip(1)).All(p => p.First <= p.Second), "der Reihe nach: " + string.Join(" ", z.Select(x => x.Tag + x.Schluessel[6..])));
            foreach (var t in texte) Ist.Wahr(t.Length > 3 && !char.IsWhiteSpace(t[0]), "ohne Namen: " + t); foreach (var x in z) { if (x.Schluessel is "danach.suche_leute" or "danach.gefunden_tot") { Ist.Wahr(x.Wer != 0 && x.Wer != ich, x.Schluessel + " nennt, wer es war"); namen++; } if (x.Schluessel == "danach.geborgen") { Ist.Wahr(x.Tag is not null, "geholt ohne Tag"); geholt++; } }
        }
        Ist.Wahr(namen > 4 && geholt > 1, $"{namen} Sätze mit Namen, {geholt} Mal geholt");
    }

    private const System.Reflection.BindingFlags B = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
    /// <summary>Punkt 86: Wer zum Helfen losgeht und wieder zurück, hat nicht mehr Medizin als vorher.</summary>
    [Pruefung("test")] public static void Beim_Helfen_entsteht_keine_Medizin()
    {
        int gegangen = 0; for (int saat = 1; saat <= 6; saat++)
        {
            using var l = Wand.Stelle(Ort.Eiger, "MM_NEU_EIGER_ABSTIEG", 1966, saat, 4, true, (_, w) => w.Stellen.Count / 3, bescheid: true, monat: 7); var t = l.Kern.Bergtour!; var g = l.Gruppe; var andere = g.Leute.Where(x => !x.Spieler).TakeLast(1).ToArray();
            var z = (Berggruppe)typeof(Bergtour).GetMethod("Spalte", B)!.Invoke(t, new object[] { g, andere })!; Wand.Setze(z, "Stelle", Math.Min(g.Stelle + 4, g.Weg.Stellen.Count - 1)); Wand.Setze(z, "NeuEntscheiden", true); l.Kern.Koerperregeln.Verletze(andere[0].Koerper, Zustandsart.Beinbruch, Stufe.SehrSchwer);
            foreach (var x in t.Gruppen) Wand.Setze(x, "Medizin", 0); t.Spielweise = Spielweise.Ueberspringen; for (int i = 0; i < 3000 && t.Schritt(); i++) Ist.Gleich(0, t.Gruppen.Sum(x => x.Medizin), $"Startzahl {saat}: Medizin aus dem Nichts"); if (t.Gruppen.Count > 2) gegangen++;
        }
        Ist.Wahr(gegangen > 1, $"nur {gegangen} Mal ging jemand helfen");
    }
    /// <summary>Punkt 87: Stirbt einer, rechnen die Pläne nur noch mit denen, die leben.</summary>
    [Pruefung("test")] public static void Tote_zaehlen_in_keinem_Zeitplan()
    {
        foreach (int leute in new[] { 2, 3, 5 })
        {
            using var l = Wand.Stelle(Ort.Eiger, "MM_NEU_EIGER_ABSTIEG", 1966, 3, leute, true, (_, w) => w.Stellen.Count / 3, bescheid: true, monat: 7); var g = l.Gruppe; var tot = g.Leute[^1]; DanachTests.Stirbt(tot.Koerper);
            typeof(Bergtour).GetMethod("Pruefe", B)!.Invoke(l.Kern.Bergtour, new object?[] { g, tot, 0, null, null }); foreach (string was in new[] { "PlanAuf", "PlanAb", "PlanZurueck" }) if (typeof(Berggruppe).GetProperty(was, B)?.GetValue(g) is Streckenplan p || typeof(Berggruppe).GetField(was, B)?.GetValue(g) is Streckenplan q && (p = q) is not null) Ist.Wahr(p.Wer.Length == leute - 1 && !p.Wer.Contains(tot.Nummer), $"zu {leute}t steht der Tote im Plan: {string.Join(",", p.Wer)}");
        }
    }
}
