using MountainMaster.Kern.Bewegung;

namespace MountainMaster.Kern.Entscheiden;

/// <summary>Einer, der an der nächsten Stelle vorsteigen könnte.</summary>
/// <param name="An">Er steigt vor, wie es jetzt steht.</param>
/// <param name="Geht">Falsch, wenn es ihm dort zu gefährlich wäre. Das entscheidet jeder selbst.</param>
public readonly record struct Vorsteigerwahl(int Nummer, bool An, bool Geht);
/// <param name="Geht">Falsch, wenn es an dieser Stelle so nicht geht.</param>
public readonly record struct Sicherungswahl(Seilart Art, bool An, bool Geht);

// Wer vorsteigt, darf der Spieler an einer schweren Stelle wählen, auch nach einem Fehlversuch (FIX-15 B, Fund 26). Ohne Wahl bleibt es beim Besten an dieser Stelle
public sealed partial class Bergtour
{
    /// <summary>Wer an welcher Stelle vorgestiegen ist, zum Nachsehen.</summary>
    public Action<(int Von, int Bis), int>? StiegVor;

    /// <summary>
    /// Wer an der Stelle vor ihnen am Seil des Spielers vorsteigen kann. Leer, wenn gerade nichts gefragt ist, nicht hinauf gesichert geklettert wird, ein anderer führt oder er allein am Seil ist.
    /// </summary>
    public IReadOnlyList<Vorsteigerwahl> Vorsteigen
    {
        get
        {
            if (Frage is not { } f || _offen is not { } b || f.Lage is not (Lagenart.NeueStelle or Lagenart.Gescheitert or Lagenart.Wetter or Lagenart.Koerper)) return Array.Empty<Vorsteigerwahl>();
            if (Seil() is not var (g, st, seil, lauf) || Blick(g, st, seil, lauf) is not { } jetzt) return Array.Empty<Vorsteigerwahl>(); int vorn = Vorn(g, st, seil, lauf, jetzt.Wie);
            var l = new Vorsteigerwahl[seil.Length];
            for (int i = 0; i < seil.Length; i++) l[i] = new(seil[i].Nummer, i == vorn, i == vorn || seil[i].Spieler || Traut(b, g, st, seil, lauf, i));
            return l;
        }
    }

    /// <summary>Er steigt an dieser Stelle vor. Dieselbe Frage steht danach neu da, mit der neuen Zeit und der neuen Gefahr.</summary>
    public bool SteigeVor(int nummer)
    {
        var wahl = Vorsteigen; if (!wahl.Any(w => w.Nummer == nummer && w.Geht && !w.An) || Seil() is not var (g, st, seil, lauf)) return false;
        var wo = (st.FeldVon, st.FeldBis); foreach (var m in seil) m.Voraus?.Remove(wo); V.Vergiss();
        // Wählt er wieder den, der ohnehin vorn wäre, ist es wie nie gewählt
        if (Blick(g, st, seil, lauf) is not { } ohne || seil[Vorn(g, st, seil, lauf, ohne.Wie)].Nummer != nummer) (seil.First(m => m.Nummer == nummer).Voraus ??= new()).Add(wo);
        V.Vergiss(); FrageNeu(g); Speichert?.Invoke(); return true;
    }

    /// <summary>Dieselbe Frage noch einmal, mit dem, was sich geändert hat. Das ist kein neues Reden, deshalb zählt es nicht als Stillstand.</summary>
    private void FrageNeu(Berggruppe g)
    {
        if (Frage is not { } f || f.Gruppe != g || ReferenceEquals(_kleinOffen, g)) return; var lage = _offen?.Lage ?? f.Lage; VergissFrage(); g.OhneFortschritt = Math.Max(0, g.OhneFortschritt - 1);
        bool war = _wieder; _wieder = true; try { Entscheide(g, g.Lebende.ToList(), lage); } finally { _wieder = war; }
        if (Frage is null) { g.NeuEntscheiden = true; g.Anlass = lage; g.GefragtAn = -1; }
    }

    /// <summary>Die Stelle, um die es bei der Wahl geht.</summary>
    public (int Von, int Bis)? VorsteigenAn => Seil() is var (_, st, _, _) ? (st.FeldVon, st.FeldBis) : null;

    private (Berggruppe G, Stelle St, Mitglied[] Seil, Stellenlauf Lauf)? Seil()
    {
        if (Spieler() is not { } s || !s.Ich.Koerper.EntscheidetMit) return null; var g = s.G; if (g.Abwaerts || g.Stelle >= g.Weg.Stellen.Count || g.Fuehrer is { Lebt: true } f && !ReferenceEquals(f, s.Ich)) return null;
        var st = g.Naechste; if (!st.Klettern || st.Pendel is not null) return null; var leute = g.Lebende.ToList(); if (leute.Count < 2) return null;
        // Dieselbe Seilschaft, die gleich geht: die alte, solange sie schon kletterten und keiner fehlt, sonst neu eingeteilt
        if (g.Kletterten && g.Seile.Sum(x => x.Leute.Count(l => l.Lebt)) == leute.Count && g.Seile.FirstOrDefault(x => x.Leute.Contains(s.Ich)) is { } alt)
            return !alt.Drueber && alt.Leute.Count(l => l.Lebt) > 1 ? (g, st, alt.Leute.Where(l => l.Lebt).ToArray(), alt.Lauf) : null;
        var neu = Teile(g, leute, NaechsteKletterei(g)).First(t => t.Contains(s.Ich)); return neu.Count > 1 ? (g, st, neu.ToArray(), new Stellenlauf()) : null;
    }

    /// <summary>
    /// Ohne Seil, gleichzeitig am Seil oder gesichert (P170, „Neue Stelle“): was der Spieler vor einer Kletterstelle hinauf wählen kann. Leer, wenn nichts gefragt ist, ein anderer führt oder es nichts zu wählen gibt,
    /// etwa am festen Seil oder an Haken.
    /// </summary>
    public IReadOnlyList<Sicherungswahl> Sicherungen
    {
        get
        {
            if (Frage is not { } f || _offen is null || f.Lage is not (Lagenart.NeueStelle or Lagenart.Gescheitert or Lagenart.Wetter or Lagenart.Koerper) || Seilstelle() is not var (g, st, seil, lauf)) return Array.Empty<Sicherungswahl>();
            if (Ansicht(g, st, seil, lauf) is not { Abseilen: false, Wie: { AmFixseil: false, MitHaken: false } } jetzt) return Array.Empty<Sicherungswahl>();
            var wo = (st.FeldVon, st.FeldBis); var war = seil.Select(m => m.WunschSeil(st)).ToArray(); var l = new List<Sicherungswahl>();
            foreach (var art in new[] { Seilart.OhneSeil, Seilart.Gleichzeitig, Seilart.Gesichert })
            {
                if (art == Seilart.Gleichzeitig && seil.Length < 2) continue;
                foreach (var m in seil) (m.Seilwunsch ??= new())[wo] = art;
                var b = Ansicht(g, st, seil, lauf);
                l.Add(new(art, jetzt.Wie.Seil == art, b is { Abseilen: false, Wie: { AmFixseil: false, MitHaken: false } } && b.Wie.Seil == art));
            }
            for (int i = 0; i < seil.Length; i++) if (war[i] is { } a) seil[i].Seilwunsch![wo] = a; else seil[i].Seilwunsch!.Remove(wo);
            V.Vergiss(); return l.Count(x => x.Geht) > 1 ? l : Array.Empty<Sicherungswahl>();
        }
    }

    /// <summary>So sichern sie an dieser Stelle. Dieselbe Frage steht danach neu da, mit der neuen Zeit und der neuen Gefahr.</summary>
    public bool Sichere(Seilart art)
    {
        if (!Sicherungen.Any(w => w.Art == art && w.Geht && !w.An) || Seilstelle() is not var (g, st, seil, _)) return false;
        var wo = (st.FeldVon, st.FeldBis); foreach (var m in seil) { (m.Seilwunsch ??= new())[wo] = art; if (art != Seilart.Gesichert) m.Voraus?.Remove(wo); }
        V.Vergiss(); FrageNeu(g); Speichert?.Invoke(); return true;
    }

    /// <summary>Die Kletterstelle vor dem Spieler und wer mit ihm am Seil ist, auch wenn er allein ist.</summary>
    private (Berggruppe G, Stelle St, Mitglied[] Seil, Stellenlauf Lauf)? Seilstelle()
    {
        if (Spieler() is not { } s || !s.Ich.Koerper.EntscheidetMit) return null; var g = s.G; if (g.Abwaerts || g.Stelle >= g.Weg.Stellen.Count || g.Fuehrer is { Lebt: true } f && !ReferenceEquals(f, s.Ich)) return null;
        var st = g.Naechste; if (!st.Klettern || st.Pendel is not null) return null; if (g.Lebende.Count() < 2) return (g, st, new[] { s.Ich }, new Stellenlauf());
        return Seil() ?? (g, st, new[] { s.Ich }, new Stellenlauf());
    }

    private Stellenblick? Ansicht(Berggruppe g, Stelle st, Mitglied[] seil, Stellenlauf lauf)
        => V.Stelle(seil, st, lauf.Fortschritt > 0 ? Technik.Haken : g.Technik, g.Jetzt, false, lauf, g.Nachziehen, g.Neuland);

    /// <summary>Wie sie diese Stelle gehen würden. Null, wenn dabei keiner vorsteigt.</summary>
    private Stellenblick? Blick(Berggruppe g, Stelle st, Mitglied[] seil, Stellenlauf lauf)
    {
        var b = V.Stelle(seil, st, lauf.Fortschritt > 0 ? Technik.Haken : g.Technik, g.Jetzt, false, lauf, g.Nachziehen, g.Neuland);
        return b is { Abseilen: false, Wie.AmFixseil: false } && (b.Wie.MitHaken || b.Wie.Seil == Seilart.Gesichert) ? b : null;
    }

    private int Vorn(Berggruppe g, Stelle st, Mitglied[] seil, Stellenlauf lauf, Vorgehen wie)
    {
        if (wie.Vorn is { } v) return v; var (tag, uhr) = Vorausschau.Zeit(g.Jetzt); bool eigene = Ausstattung.Beste(seil.Select(l => l.Geher).ToArray(), Teil.Felssicherung) is not null;
        double S(Mitglied l) => (wie.MitHaken ? _u.Rechnung.MitHaken(l.Geher, st, tag, uhr, eigene) : _u.Rechnung.Summe(l.Geher, st, tag, uhr)).Summe;
        int beste = 0; for (int i = 1; i < seil.Length; i++) if (S(seil[i]) > S(seil[beste])) beste = i; return beste;
    }

    /// <summary>Würde er das vorsteigen? Gerechnet wie jede andere Möglichkeit, mit seiner eigenen Grenze.</summary>
    private bool Traut(Lagebild b, Berggruppe g, Stelle st, Mitglied[] seil, Stellenlauf lauf, int i)
    {
        int wer = b.Leute.ToList().IndexOf(seil[i]), weiter = b.Wahlen.FindIndex(w => w.Was == Was.Weiter); if (wer < 0 || weiter < 0) return false;
        var wo = (st.FeldVon, st.FeldBis); var war = seil.Select(m => m.Voraus?.Contains(wo) == true).ToArray();
        for (int k = 0; k < seil.Length; k++) { seil[k].Voraus?.Remove(wo); } (seil[i].Voraus ??= new()).Add(wo);
        var blick = Blick(g, st, seil, lauf); seil[i].Voraus!.Remove(wo); for (int k = 0; k < seil.Length; k++) if (war[k]) seil[k].Voraus!.Add(wo);
        if (blick is null) return false; var m = b.JePerson()[wer][weiter] with { Chance = blick.Schlimm[i], Summe = blick.Summe[i] };
        return E.Gefahr(b.Personen[wer], m, b.Personen) <= b.Grenzen[wer];
    }
}
