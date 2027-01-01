using MountainMaster.Kern.Bewegung;

namespace MountainMaster.Kern.Entscheiden;

// Was jemand in Panik tut (P129): Im Steilen klammert er sich fest. Wo man gehen kann, rennt er bei schwerer Panik ungesichert los, sonst bleibt er, wo er ist
public sealed partial class Bergtour
{
    /// <summary>Das nächste Stück hinunter von hier, und ob es der eigene Weg weiter ist oder der Weg zurück, den sie gekommen sind. Nichts, wo man nicht gehen kann.</summary>
    private Stelle? Renngelaende(Berggruppe g)
    {
        if (g.Stelle >= g.Weg.Stellen.Count || !g.Abwaerts && g.Stelle == 0) return null;
        var st = g.Abwaerts ? g.Naechste : g.Auf.Zurueck().Stellen[g.Auf.Stellen.Count - g.Stelle]; return st.Klettern || st.Abseilen || st.Pendel is not null ? null : st;
    }
    private void InPanik(Berggruppe g, Mitglied m, string was) { Melde(g, was, new[] { m.Nummer }).Mit(("grund", g.PanikWarum), ("um_wen", g.PanikUm), ("boden", Boden(g.Feld)), ("klettern", g.Stelle < g.Weg.Stellen.Count && g.Naechste.Klettern)); g.NeuEntscheiden = true; g.Anlass = Lagenart.Koerper; }
    /// <summary>Rennt er los? Wer schwer in Panik ist, tut es, wo man gehen kann. Liegt einer, der nicht mitkann, halten die anderen ihn fest, sonst bliebe der allein (Annahme, im Bericht).</summary>
    private bool RenntLos(Berggruppe g, Mitglied m, Stufe wie) => wie == Stufe.Schwer && Regie is null && m.Koerper.Gehen.Kann == Kann.Selbst && g.Not is null && g.Lebende.All(l => l.Koerper.Gehen.Kann == Kann.Selbst) && Renngelaende(g) is not null;

    /// <summary>Er rennt ein Stück, ohne Seil und ohne zu schauen, und die anderen laufen ihm nach. Ja, wenn damit dieser Schritt vorbei ist. Es endet, wo es steil wird, wo der Weg aufhört, oder wenn die Panik nachlässt.</summary>
    private bool Rennt(Berggruppe g, List<Mitglied> leute)
    {
        if (g.Rennt == 0) return false; var m = leute.FirstOrDefault(l => l.Nummer == g.Rennt);
        if (m is null || m.Koerper.Gehen.Kann != Kann.Selbst || m.Gemuet.InPanik(g.Jetzt) != Stufe.Schwer || g.Not is not null || Renngelaende(g) is not { } st) { if (!g.RenntSchon && m is not null) InPanik(g, m, "berg.panik"); g.Rennt = 0; g.RenntSchon = false; g.NeuEntscheiden = true; g.Anlass = Lagenart.Koerper; return false; }
        if (!g.RenntSchon) { InPanik(g, m, "berg.panik_rennt"); g.RenntSchon = true; }
        var beginn = g.Jetzt; var (tag, uhr) = Vorausschau.Zeit(beginn); double dauer = 0; var danach = new List<Action>(); bool da = true; g.Seile.Clear(); g.Technik = Technik.Ueblich; _gehen.Clear();
        void Lauf(Mitglied[] l, Vorgehen wie)
        {
            var e = _u.Versuche(l.Select(x => x.Geher).ToArray(), st, wie, tag, uhr, _w, new Stellenlauf(), g.Stelle); if (e.Ausgang == Ausgang.NichtMoeglich) { da = false; return; }
            dauer = Math.Max(dauer, e.Stunden); MerkeLawine(g, e); _gehen.Add((l, st, wie, e.Stunden)); bool vor = g.Abwaerts; g.Abwaerts = true; Schreibe(g, st, l, wie, false, e, e.Stunden); g.Abwaerts = vor; Trage(g, l, e.Stuecke, danach); da &= e.Ausgang == Ausgang.Geschafft;
        }
        Lauf(new[] { m }, new Vorgehen { Seil = Seilart.OhneSeil, Gangart = Gangart.Schnell, Abwaerts = true });
        var rest = leute.Where(l => !ReferenceEquals(l, m)).ToList(); if (da && rest.Count > 0) foreach (var t in Teile(g, rest, null)) { var l = t.ToArray(); if (V.Stelle(l, st, Technik.Schnell, beginn, true, null) is { } b) Lauf(l, b.Wie); else da = false; }
        Vor(g, Math.Max(.1, dauer)); _gehen.Clear(); foreach (var d in danach) d();
        if (!da || !m.Lebt || !leute.All(l => l.Lebt)) { g.Rennt = 0; g.RenntSchon = false; g.NeuEntscheiden = true; g.Anlass = m.Lebt ? Lagenart.Koerper : Lagenart.Not; return true; }
        g.Stelle += g.Abwaerts ? 1 : -1; g.OhneFortschritt = 0; g.GefragtAn = -1; g.NeuEntscheiden = true; g.Anlass = Lagenart.Koerper; return true;
    }
}
