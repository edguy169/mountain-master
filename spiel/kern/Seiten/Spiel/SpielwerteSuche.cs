using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Seiten.Spiel;

// Jemand von der Expedition fehlt: Der Spieler sagt, ob er selbst geht oder was die anderen tun (RETTUNG Punkt 4)
public sealed partial class Spielwerte
{
    /// <summary>Kann er nichts bestimmen und selbst nicht gehen, wird er auch nicht gefragt.</summary>
    private Suchlage? Suchfrage => Ex?.Suchfrage is { Antworten.Count: > 1 } s ? s : null;
    private string Suchsatz(Suchlage s) => T(s.Gefunden ? s.Wer.Count > 1 ? "expedition.such_gefunden_mehrere" : "expedition.such_gefunden" : s.Wer.Count > 1 ? "expedition.such_frage_mehrere" : "expedition.such_frage", ("wer", Vornamen(s.Wer)), ("von", Lagername(s.Von)), ("bis", s.Von + 1 <= Ex!.Letztes ? Lagername(s.Von + 1) : Bergname(Berg)));
    private string Vornamen(IReadOnlyList<int> n) { var l = n.Select(i => K(i).Vorname).ToList(); return l.Count < 2 ? string.Concat(l) : T("seite.bericht_lawine_und", ("a", string.Join(", ", l.Take(l.Count - 1))), ("b", l[^1])); }
    /// <summary>Wie lange schon, und was die anderen von ihrer Lage halten.</summary>
    private string Suchstand(Suchlage s) => (s.Gefunden ? "" : (s.Tage <= 1 ? T("expedition.such_tag") : T("expedition.such_tage", ("zahl", s.Tage))) + " ") + T(Notfall.Notfalltexte.Schluessel(s.Aussicht));

    private string Gesucht(int nr)
    {
        if (Suchfrage is not { } s) return Ex is null ? Seitennamen.Bericht : Seitennamen.Expedition; if (nr < 0 || nr >= s.Antworten.Count) return Seitennamen.Expedition;
        if (s.Antworten[nr] != Suchantwort.SelbstGehen) { Ex!.AntworteSuche(s.Antworten[nr]); return NachTag(); }
        if (_kern.BeginneSuche() is not { } tour) return Seitennamen.Expedition; var g = tour.Gruppen[0]; tour.Spielweise = _t.Weise ?? Spielweise.Selbst;
        _t.Heute = _kern.Suchauftraege.Select(a => HandAuftrag.Aus(a)).ToList(); _t.Unterwegs = true; _t.Gruende.Clear(); _kern.BeginneSzenen(_t.Ich); return Weiter();
    }
}
