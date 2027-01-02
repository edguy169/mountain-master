
namespace MountainMaster.Kern.Entscheiden;

// Wird in einer geführten Gruppe einer krank, geht er mit einem Führer oder Helfer hinunter, und der Rest geht weiter (FIX-16). Im Konzept: „Kann er mit Begleitung gehen, teilt sich die Gruppe. Einer oder zwei gehen mit, der Rest entscheidet neu.“
public sealed partial class Bergtour
{
    /// <summary>Ist jemand dabei, der die Gruppe führt: ein Führer von dort mit seinen Helfern, oder einer von ihnen im Auftrag einer Expedition?</summary>
    private static bool Gefuehrt(Berggruppe g) => g.Ortsfuehrer || g.Auftrag && g.Fuehrer is { Lebt: true };
    /// <summary>Wem die Höhe so zusetzt, dass er nicht weiter hinauf soll.</summary>
    private bool KrankFuerOben(Mitglied l) => l.Koerper.Hoehenkrankheit >= _k.KopfwehAb || l.Koerper.WillSofortHinunter || l.Koerper.Gehen.Kann != Kann.Selbst || l.Koerper.Leiden.Any(x => x.Art == Zustandsart.Lungenentzuendung);

    /// <summary>
    /// Schickt die Kranken hinunter. Ein Führer von dort hat Helfer dabei, von denen geht einer mit. Sonst geht einer aus der Gruppe mit: wer ihm nahesteht und den Weg gut kann, der Führer nur, wenn sonst niemand da ist. Dann müssen mindestens zwei übrig bleiben, wie sonst auch.
    /// Ist der Spieler selbst krank, entscheidet er das für sich.
    /// </summary>
    /// <returns>Wahr, wenn sich die Gruppe geteilt hat. Der Rest sieht dann neu nach.</returns>
    private bool SchicktKrankeHinunter(Berggruppe g, IReadOnlyList<Mitglied> leute)
    {
        if (!Gefuehrt(g) || g.Abwaerts || g.Verirrt || g.Not is not null || g.Stelle == 0 || g.NurHin || Regie is not null || leute.Count < 2) return false;
        var krank = leute.Where(l => l.Lebt && KrankFuerOben(l)).ToList(); if (krank.Count == 0 || krank.Count == leute.Count || krank.Any(l => l.Hilflos && !g.Ortsfuehrer || l.Spieler && FragtSpieler(leute))) return false;
        var gesund = leute.Where(l => l.Lebt && !krank.Contains(l)).ToList(); var mit = new List<Mitglied>();
        if (!g.Ortsfuehrer)
        {
            var kann = gesund.Where(l => !l.Hilflos && l.Koerper.Gehen.Kann == Kann.Selbst && l.Koerper.EntscheidetMit && !(l.Spieler && FragtSpieler(leute)) && Koerperregeln.Schlimmste(l.Koerper) < Stufe.Mittel)
                .OrderBy(l => ReferenceEquals(l, g.Fuehrer)).ThenByDescending(l => krank.Max(x => l.Naehe(x.Nummer))).ThenByDescending(l => l.Koerper.Koennen(Faehigkeit.Ueberleben)).ToList();
            if (kann.Count == 0) return false; mit.Add(kann[0]); if (gesund.Count - mit.Count < 2) return false;
        }
        if (mit.Count > 0) Melde(g, "berg.wird_begleitet", new[] { mit[0].Nummer, krank[0].Nummer }).Mit(("grund", "krank"), ("kann", krank[0].Koerper.Gehen.Kann), ("leute", mit.Count), ("verletzung", Schlimmstes(krank[0]))); else Melde(g, "berg.teilt_sich", new[] { gesund[0].Nummer, krank[0].Nummer });
        var x = Spalte(g, krank.Concat(mit).ToArray()); x.Nachtplan.Clear(); KehreUm(x, "krank"); g.NeuEntscheiden = true; g.Anlass = Lagenart.Koerper; g.GefragtAn = -1;
        if (krank.FirstOrDefault(l => l.Koerper.Gehen.Kann != Kann.Selbst) is { } traegt && Rettung is not null) { BeginneNot(x, traegt, Kern.Notfall.Notart.Liegt); HelferTragen(x); } return true;
    }

    /// <summary>Die Helfer des Führers bringen ihn hinunter, wenn er nicht mehr allein gehen kann. ANNAHME: Es sind so viele wie in einem Trupp der Rettung, am Kilimandscharo kommen auf jeden Gast mehrere Träger.</summary>
    /// <returns>Wahr, wenn sie ihn tragen.</returns>
    private bool HelferTragen(Berggruppe g)
    {
        if (!g.Ortsfuehrer || Rettung is null || g.Not is not { Art: Kern.Notfall.Notart.Liegt or Kern.Notfall.Notart.Haengt, Unterwegs: false, Retter: 0 } n || g.Leute.FirstOrDefault(l => l.Nummer == n.Wer) is not { Lebt: true } opfer) return false;
        var gesund = g.Lebende.Where(l => l != opfer && !l.Hilflos && l.Koerper.Gehen.Kann == Kann.Selbst && !KrankFuerOben(l)).ToArray();
        if (!g.Abwaerts && gesund.Length > 0 && g.Lebende.All(l => l == opfer || gesund.Contains(l)))
        {
            // Die anderen gehen mit dem Führer weiter
            Melde(g, "berg.teilt_sich", new[] { gesund[0].Nummer, opfer.Nummer }); var oben = Spalte(g, gesund); oben.NeuEntscheiden = true; oben.Anlass = Lagenart.Koerper; oben.GefragtAn = -1;
        }
        n.Retter = Rettung.Regeln.TruppLeute; n.Unterwegs = true; n.BisStelle = int.MaxValue; n.Entschieden = true; if (!g.Abwaerts) KehreUm(g, "unfall");
        Melde(g, "berg.wird_getragen", new[] { opfer.Nummer }).Mit(("leute", n.Retter), ("meter_hinunter", (double)_g.Z[g.Feld] - _g.Z[g.Weg.Stellen[^1].FeldBis]), ("verletzung", Schlimmstes(opfer))); return true;
    }

    /// <summary>
    /// Auf dem Weg hinunter trägt ein Kranker oder Verletzter nur, was er noch tragen kann. Den Rest nehmen die anderen, und was keiner mehr tragen kann, bleibt liegen. Vorher blieben sie neben dem zu schweren Rucksack sitzen, bis der Kranke starb (FIX-16). Einem Gast nimmt der Helfer des Führers die Last ab.
    /// </summary>
    private void Erleichtern(Berggruppe g, IReadOnlyList<Mitglied> leute)
    {
        if (!g.Abwaerts || g.Stelle >= g.Weg.Stellen.Count) return; var st = g.Weg.Stellen[g.Stelle]; var (tag, uhr) = Vorausschau.Zeit(g.Jetzt); double hoechstens = _u.Regeln.LastHoechstens;
        foreach (var m in leute)
        {
            if (!m.Lebt || m.Geher.LastKg <= 0 || _u.Rechnung.LastAnteil(m.Geher, st, tag, uhr) is var a && a <= hoechstens + 1e-9) continue;
            double zuviel = double.IsInfinity(a) ? m.Geher.LastKg : m.Geher.LastKg * (1 - 1 / a); m.Geher.LastKg = Math.Max(0, m.Geher.LastKg - zuviel - 1e-6); V.Vergiss(); if (g.Ortsfuehrer) continue;
            foreach (var h in leute.Where(l => l != m && l.Lebt && l.Koerper.Gehen.Kann == Kann.Selbst && !KrankFuerOben(l)).OrderByDescending(l => l.Koerper.Koennen(Faehigkeit.Kraft)))
            {
                double an = _u.Rechnung.LastAnteil(h.Geher, st, tag, uhr), frei = h.Geher.LastKg <= 0 ? zuviel : an < 1 ? h.Geher.LastKg * (1 / an - 1) : 0, nimmt = Math.Min(zuviel, frei); if (nimmt < .5) continue;
                h.Geher.LastKg += nimmt; zuviel -= nimmt; Melde(g, "berg.last_abgenommen", new[] { h.Nummer, m.Nummer }).Mit(("kilo", nimmt)); if (zuviel < .5) break;
            }
        }
    }
}
