using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Leute;

/// <summary>
/// Hält eine feste Tour auf ihrer Geschichte (P188): Der Weg bleibt der geplante, das Wetter ist, wie es sein soll, und niemand stirbt oder verletzt sich schwer. Alles andere rechnen die normalen Regeln.
/// </summary>
internal sealed class Kinderregie : IRegie
{
    private const double KraftMindestens = 18, Hinan = .75, Hinab = .7; private const int Fehlversuche = 1, OhneFortschritt = 5;
    private readonly bool _selbst; private readonly bool _verletzt;
    /// <param name="selbst">Man entscheidet wie später, die Regie hilft nur, wenn es gar nicht weitergeht.</param>
    /// <param name="verletzt">Kleine Verletzungen dürfen vorkommen.</param>
    public Kinderregie(bool selbst, bool verletzt) => (_selbst, _verletzt) = (selbst, verletzt);

    private static readonly Was[] Hinauf = { Was.Weiter, Was.Haken, Was.Suchen, Was.Schnell }, Hinunter = { Was.Abstieg, Was.Abseilen, Was.Suchen, Was.Schnell };
    public int? Entscheidet(Berggruppe g, Lagenart lage, IReadOnlyList<Was> moeglich)
    {
        if (_selbst) return null; if (g.Technik == Technik.Schnell && Finde(Was.Schnell) is int s) return s; foreach (var w in g.Abwaerts ? Hinunter : Hinauf) if (Finde(w) is int i) return i; return -1;
        int? Finde(Was w) { for (int i = 0; i < moeglich.Count; i++) if (moeglich[i] == w) return i; return null; }
    }

    public Ergebnis Ausgang(Berggruppe g, Stelle st, Ergebnis e, int fehlversuche)
    {
        var a = e.Ausgang is Bewegung.Ausgang.Fehlversuch or Bewegung.Ausgang.Sturz or Bewegung.Ausgang.Unfall ? fehlversuche >= Fehlversuche ? Bewegung.Ausgang.Geschafft : Bewegung.Ausgang.Fehlversuch : !_selbst && e.Ausgang == Bewegung.Ausgang.Teilweise ? Bewegung.Ausgang.Geschafft : e.Ausgang;
        // Der Mentor zieht mit am Seil, viel länger als ein geübter Bergsteiger brauchen sie deshalb nirgends
        double hoechstens = Math.Max(.1, st.Minuten / 60 * (g.Abwaerts ? Hinab : Hinan)); return e with { Ausgang = a, Stunden = g.Seile.Count > 0 && !_selbst ? Math.Min(e.Stunden, hoechstens) : e.Stunden, SeilKlemmt = false, Stuecke = e.Stuecke.Select(s => s.Unfaelle.Count == 0 && s.Verloren is null ? s : s with { Verloren = null, Unfaelle = s.Unfaelle.Select(Milde).ToArray() }).ToArray() };
    }
    private Unfall Milde(Unfall u) => u with { Folge = u.Folge == Unfallfolge.Heil || !_verletzt ? Unfallfolge.Heil : Unfallfolge.Leicht, Stufe = u.Stufe is null ? null : 1, InDerSpalte = false, Lage = null, Gehalten = true, HoeheM = Math.Min(u.HoeheM, 3) };

    public bool HilftHinueber(Berggruppe g) => g.OhneFortschritt > OhneFortschritt;

    public void Danach(Berggruppe g)
    {
        if (!_selbst) g.Verirrt = g.VerirrtGemerkt = false;                 // der Mentor kennt den Weg
        foreach (var l in g.Lebende)
        {
            var k = l.Koerper; if (k.Energie < KraftMindestens) k.Energie = Math.Min(k.Obergrenze, KraftMindestens); k.Verfassung = Math.Max(k.Verfassung, 60); k.Hoehenkrankheit = Math.Min(k.Hoehenkrankheit, 45); k.Unterkuehlung = Math.Min(k.Unterkuehlung, 15); (k.FrostFuesse, k.FrostHaende, k.OedemHoehe) = (Math.Min(k.FrostFuesse, 10), Math.Min(k.FrostHaende, 10), 0);
            if (l.Rationen < 1) l.Rationen = 1; l.Gemuet.Ruhig();
        }
    }
}
