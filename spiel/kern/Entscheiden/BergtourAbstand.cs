using MountainMaster.Kern.Bewegung;

namespace MountainMaster.Kern.Entscheiden;

// Wie weit sie im nächsten Lawinenhang auseinander gehen, darf der Spieler wählen, wenn er führt oder keiner führt (LAWINEN L5 Punkt 7)
public sealed partial class Bergtour
{
    /// <summary>
    /// Der Lawinenhang vor ihnen und wie sie gerade hindurch wollen. Null, wenn sie keinen erkannt haben, in dem Abstand vernünftig wäre, wenn ein anderer führt oder nur einer da ist.
    /// Gesucht wird bis zum nächsten Platz, gemeint sind dann alle Stellen, die dort zusammenhängen.
    /// </summary>
    public (IReadOnlyList<Stelle> Hang, Abstand Wie)? Hangwahl
    {
        get
        {
            if (Spieler() is not { } s || !s.Ich.Koerper.EntscheidetMit) return null; var g = s.G; var leute = g.Lebende.ToList(); if (leute.Count < 2 || g.Fuehrer is { Lebt: true } f && !ReferenceEquals(f, s.Ich) || g.Weg is not { } weg) return null;
            var hang = new List<Stelle>(); var (tag, uhr) = Vorausschau.Zeit(g.Jetzt); var karten = leute.All(l => l.Karte is not null) ? leute.Select(l => l.Karte!).ToArray() : null;
            for (int i = Math.Max(0, g.Stelle); i < weg.Stellen.Count; i++)
            {
                var st = weg.Stellen[i]; if (!st.Klettern && _u.WieWeit(st, leute.Count, tag, uhr, karten) > Abstand.Zusammen) hang.Add(st); else if (hang.Count > 0) break; if (st.Ort >= 0 && hang.Count == 0) break;
            }
            return hang.Count == 0 ? null : (hang, s.Ich.Wunschgang(hang[0]) ?? _u.WieWeit(hang[0], leute.Count, tag, uhr, karten));
        }
    }

    /// <summary>Durch diesen Hang gehen sie so. War gerade eine Frage offen, wird sie neu gestellt, denn Zeit und Gefahr haben sich geändert.</summary>
    public bool GehtMit(Abstand wie)
    {
        if (Hangwahl is not { } h) return false; var (g, _) = Spieler()!.Value; var wo = h.Hang.Select(st => (st.FeldVon, st.FeldBis)).ToHashSet(); foreach (var l in g.Lebende) l.Gang = (wo, wie); V.Vergiss();
        if (Frage is { } f && f.Gruppe == g) { Frage = null; _offen = null; g.NeuEntscheiden = true; g.Anlass = f.Lage; g.GefragtAn = -1; } Speichert?.Invoke(); return true;
    }
}
