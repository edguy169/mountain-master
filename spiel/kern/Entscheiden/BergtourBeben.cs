using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Entscheiden;

// Ein Beben, während sie unterwegs sind (LAWINEN L6). Jede Gruppe erlebt es, wenn ihre eigene Uhr dort ankommt, und es ist für alle dasselbe. Was danach kommt, entscheidet der Spieler oder wer führt
public sealed partial class Bergtour
{
    /// <summary>Wer gerade an welchem Seil auf welcher Stelle ist, nur solange sie gehen.</summary>
    private readonly List<(Mitglied[] Leute, Stelle St, Vorgehen Wie, double Stunden)> _gehen = new();

    /// <summary>Ferne Touren erfahren es über die Welt (AUFTRAG_LAWINEN Teil 2), sonst träfe es sie doppelt.</summary>
    private void BebenIn(Berggruppe g, DateTime von, DateTime bis)
    {
        if (Fern is not null) return; foreach (var b in _u.BebenZwischen(von, bis)) Bebt(g, b, von);
    }

    private void Bebt(Berggruppe g, Beben b, DateTime von)
    {
        bool stark = b.Staerke == Bebenstaerke.Stark; var s = _u.Bebt(b); Melde(g, stark ? "berg.beben_stark" : "berg.beben"); g.Beben = b; g.NeuEntscheiden = true; g.Anlass = Lagenart.Beben;
        if (s.Haenge.Count > 0) Melde(g, "berg.beben_ringsum"); if (_untenHerum) return;
        var danach = new List<Action>(); double graben = 0; bool tot = false;
        if (_gehen.Count > 0) foreach (var (leute, st, wie, stunden) in _gehen.ToArray()) Trifft(leute, st, wie, stunden <= 0 ? 0 : Math.Clamp((s.Um - von).TotalHours / stunden, 0, 1)); else Trifft(g.Lebende.ToArray(), null, null, 0);
        if (graben > 0) Vor(g, graben); foreach (var d in danach) d(); if (tot) g.Anlass = Lagenart.Not;
        if (stark) foreach (var l in g.Lebende.ToArray()) Erlebe(g, l, Erlebnis.GefaehrlicheStelle);

        void Trifft(Mitglied[] wer, Stelle? st, Vorgehen? wie, double anteil)
        {
            wer = wer.Where(l => l.Lebt).ToArray(); if (wer.Length == 0) return; bool schlaf = st is null && V.Lage(g.Feld, s.Um).Dunkel; var e = _u.ImBeben(wer.Select(l => l.Geher).ToArray(), s, g.Feld, _w, st, wie, anteil, g.Stelle, schlaf ? l => l.Koerper.WachtRechtzeitigAuf : null); MerkeLawine(g, e); graben = Math.Max(graben, e.Stunden);
            for (int i = 0; i < wer.Length; i++) { int vorher = Verletzt(wer[i].Koerper); foreach (var x in e.Stuecke[i].Unfaelle) _k.Verunglueckt(wer[i].Koerper, x, _w, Meldungen, wer[i].Geher.Ausstattung.Hat(Bewegung.Teil.Helm)); Unfaelle(g, wer[i], e.Stuecke[i].Unfaelle, vorher, danach); tot |= !wer[i].Lebt; }
        }
    }

    /// <summary>
    /// Der Spieler hat nach einem Beben gewählt. ANNAHME: Will einer nach einem starken Beben hinunter oder erst einmal warten, redet ihm das keiner aus, dann machen es alle so. Will er weiter, führt aber ein anderer, entscheidet der nach seiner Vorsicht.
    /// </summary>
    private void NachBeben(Lagebild b, int nr)
    {
        var g = b.G; if (g.Beben is not { Staerke: Bebenstaerke.Stark } beben) { Beschliesse(b, nr); return; }
        if (b.Wahlen[nr].Was is Was.Umkehren or Was.Warten or Was.Biwak or Was.Pause) { Fuehre(g, b, nr); return; }
        int um = b.Wahlen.FindIndex(w => w.Was == Was.Umkehren); if (!g.Abwaerts && um >= 0 && g.Fuehrer is { Lebt: true, Spieler: false } && BrichtNachBebenAb(g, beben)) Fuehre(g, b, um); else Beschliesse(b, nr);
    }

    /// <summary>Nach einem starken Beben bleibt höchstens jedes dritte Team am Berg. Wer führt, entscheidet nach Vorsicht, und für alle Gruppen eines Teams gilt dasselbe.</summary>
    private bool BrichtNachBebenAb(Berggruppe g, Beben b)
    {
        var w = g.Leiter?.Wesen ?? (g.Fuehrer ?? g.Lebende.MaxBy(l => l.Koerper.Koennen(Faehigkeit.Fuehrung)))?.Wesen ?? Wesen.Keines; return _u.BrichtNachBebenAb(b, w, Verlauf.Leiter ?? Verlauf.Teilnehmer[0].Kletterer);
    }
}
