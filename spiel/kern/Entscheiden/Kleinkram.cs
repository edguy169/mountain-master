using MountainMaster.Kern.Bewegung;

namespace MountainMaster.Kern.Entscheiden;

/// <summary>Was unterwegs verloren geht und wie man sich die Füße wärmt, an einer Stelle für die Tour am Berg, die Expedition und das Abenteuer (FIX-13, Fund 47).</summary>
public static class Kleinkram
{
    /// <summary>Dem fällt etwas aus der Hand (P125): auf Schnee und Eis Pickel, Handschuh oder Brille, im Fels Hammer oder Handschuh. Gibt das Teil, null, wenn alles da bleibt.</summary>
    /// <param name="mal">So oft könnte in dieser Zeit etwas herunterfallen, ein Fehlversuch zählt eins.</param>
    /// <param name="eis">Arbeitet er im Schnee und Eis?</param>
    /// <param name="klettert">Hat er gerade Gerät in der Hand?</param>
    public static string? Verliert(Geher g, Bewegungsregeln r, Func<bool> eis, bool klettert, bool eisgeraete, Zufall wurf, double mal = 1)
    {
        if (mal <= 0 || wurf.Random() >= 1 - Math.Pow(1 - (g.Koerper.TaubeHaende ? r.VerliertTaub : r.Verliert), mal)) return null;
        var teile = new List<string>(3); if (!g.Koerper.HandschuhWeg) teile.Add(Teil.Handschuh);
        if (eis()) { string geraet = eisgeraete && g.Ausstattung.Hat(Teil.Eisgeraete) ? Teil.Eisgeraete : Teil.Pickel; if (klettert && g.Ausstattung.Hat(geraet)) teile.Add(geraet); if (!g.Koerper.BrilleWeg) teile.Add(Teil.Brille); }
        else if (klettert && g.Ausstattung[Teil.Felssicherung] is { } fs && fs.Modell.KaufbarAb <= r.HammerBis) teile.Add(Teil.Hammer);
        if (teile.Count == 0) return null; string was = teile[(int)(wurf.Random() * teile.Count)];
        Nimm(g, was); return was;
    }
    /// <summary>Das Teil ist weg, für den Rest der Tour. Ohne Hammer lassen sich die Haken nicht mehr schlagen.</summary>
    internal static void Nimm(Geher g, string was) { if (was == Teil.Handschuh) g.Koerper.HandschuhWeg = true; else if (was == Teil.Brille) g.Koerper.BrilleWeg = true; else g.Ausstattung.Verliere(was == Teil.Hammer ? Teil.Felssicherung : was); }

    /// <summary>Wer keine Brille mehr hat, wird in der Sonne auf Schnee schneeblind (P65).</summary>
    public static bool Blendet(Koerperregeln k, Koerper wer, bool sonne, bool schnee, double stunden, Zufall wurf, List<Koerpermeldung>? meldungen)
    {
        if (!wer.BrilleWeg || wer.Tot || !sonne || !schnee || stunden <= 0) return false; k.OhneBrille(wer, stunden, wurf, meldungen); return true;
    }

    /// <summary>Draußen in der Nacht wärmt einer dem anderen die tauben Füße am Bauch (P63). ANNAHME: Jeder kann einem helfen, und es macht, wer Überleben am besten kann und selbst nichts Taubes hat.</summary>
    public static List<(Mitglied Hilft, Mitglied Wem)> WaermenFuesse(Koerperregeln k, IReadOnlyList<Mitglied> leute, double stunden)
    {
        var aus = new List<(Mitglied, Mitglied)>(); HashSet<Mitglied>? helfen = null;
        foreach (var m in leute)
        {
            if (!m.Lebt || !m.Koerper.TaubeFuesse) continue; Mitglied? h = null;
            foreach (var l in leute) if (l != m && l.Lebt && !l.Koerper.TaubeFuesse && l.Koerper.EntscheidetMit && l.Naehe(m.Nummer) >= Naehe.Team && helfen?.Contains(l) != true && (h is null || l.Koerper.Koennen(Faehigkeit.Ueberleben) > h.Koerper.Koennen(Faehigkeit.Ueberleben))) h = l;
            if (h is null) continue; (helfen ??= new()).Add(h); k.WaermeFuesse(m.Koerper, stunden); aus.Add((h, m));
        }
        return aus;
    }
}
