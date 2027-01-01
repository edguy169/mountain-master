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
        int gegangen = 0; for (int nr = 1; nr <= 3; nr++)
        {
            using var t = new GanzeTour(nr); Spieltest.StelleEin(t, Zurueck14Tests.West()); t.Klick("los"); int n = 0;
            Notprobe14.Spiele(t, Notprobe14.Hilft, x => { if (Notprobe14.Hier(x) != "berg") return n > 4; var b = x.Kern.Bergtour!; if (n++ == 4) { Notprobe.Tu(x.Kern, "voraus"); foreach (var g in b.Gruppen) Wand.Setze(g, "Medizin", 0); } if (n > 4) { Ist.Gleich(0, b.Gruppen.Sum(g => g.Medizin), $"Spiel {nr}: Medizin aus dem Nichts, " + Notprobe14.Lage(b)); if (b.Gruppen.Any(g => g.Hilfsgang is { Schritt: Einsatzschritt.Hinkommen })) gegangen++; } return false; });
        }
        Ist.Wahr(gegangen > 0, $"nie ging jemand helfen");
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

    /// <summary>Punkt 21: Wer um Hilfe gerufen hat, geht nicht ungefragt weiter, auch nicht, wenn er wieder auf die Beine kommt und sonst nur bei Gefahr gefragt werden will.</summary>
    [Pruefung("test")] public static void Nach_dem_Hilferuf_bewegt_sich_niemand_ungefragt()
    {
        int lagen = 0; foreach (int s in new[] { 16, 18, 28, 30, 36, 40 }) foreach (int jahr in new[] { 1985, 1965 })
        {
            using var l = Wand.Stelle(Ort.Eiger, "ROUTE_EIGER_WEST_FLANK", jahr, 300 + s, 1, s % 3 != 0, (g, w) => w.Stellen.Count * 2 / 3, koennen: 2 + s % 3, weise: Spielweise.BeiGefahr); var ich = l.Gruppe.Leute[0]; Wand.Setze(ich.Koerper, "Energie", 5.0 + s % 40); bool rief = false; int wo = -1;
            l.Laufe(q => { int i = q.Moeglich.ToList().FindIndex(x => x.Was == Nothandlung.Signale); rief = i >= 0; wo = l.Gruppe.Stelle; return i >= 0 ? i : q.Rat; }, f => { if (rief) lagen++; rief = false; return f.Rat.Nr; }, bis: () => { Ist.Wahr(!rief || !ich.Lebt || l.Gruppe.Stelle == wo || l.Hat("berg.gerettet") > 0 || l.Gruppe.Not?.Unterwegs == true, $"{s} {jahr}: nach dem Hilferuf ungefragt weiter, {l.Kurz}"); return false; }, hoechstens: 400);
        }
        Ist.Wahr(lagen > 1, $"nur {lagen} Mal nach dem Rufen gefragt");
    }
    /// <summary>Punkt 22: Geht beim Stehen die Kraft aus, steht auf dem Knopf, wie lange er sich noch hält, und nicht, dass er sich wohlfühlt.</summary>
    [Pruefung("test")] public static void Beim_Rufen_steht_wie_lange_die_Kraft_reicht()
    {
        var gelesen = new HashSet<string>(); for (int s = 0; s < 4; s++) foreach (bool band in new[] { true, false })
        {
            using var l = Wand.Stelle(Ort.Yosemite, "Freerider", 1965, 300 + s, 1, false, (g, w) => FestsitzenTests.Wo(g, w, band), koennen: 5, weise: Spielweise.Selbst); var f = l.Kern.BeginneSzenen(l.Gruppe.Leute[0].Nummer);
            for (int n = 0; n < 30 && f.Weiter() is { } z; n++)
            {
                if (l.Gruppe.Not?.StehtBis is not null) foreach (var w in z.Wahlen.Where(w => w.Hilfe == Nothandlung.Signale)) { gelesen.Add(w.Meinung!); Ist.Wahr(w.Meinung!.StartsWith("entscheiden.haelt_", StringComparison.Ordinal), "auf dem Knopf steht " + w.Meinung); }
                if (z.Wahlen.Count > 0) { var ruf = z.Wahlen.FirstOrDefault(w => w.Hilfe == Nothandlung.Signale || w.Hilfe is null && w.Art == Was.Rufen) ?? z.Wahlen.First(w => w.Rat); f.Waehle(ruf.Nr); }
            }
        }
        Console.WriteLine("     " + string.Join(" / ", gelesen)); Ist.Wahr(gelesen.Count > 0, "die Lage kam nicht vor");
    }
}
