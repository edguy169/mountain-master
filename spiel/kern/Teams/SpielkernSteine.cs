using MountainMaster.Kern.AndereTeams;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

// Jemand hat Steine losgetreten, und die darunter haben es gemerkt (P49, S4.6b)
public sealed partial class Spielkern
{
    /// <summary>
    /// Redet er sich heraus? Verantwortungslose immer, Stolze außer bei engen Freunden (P297), alle anderen geben es zu.
    /// </summary>
    public bool RedetSichHeraus(Mitglied wer, Mitglied vor) => wer.Wesen.Hat(Wesen.Verantwortungslos) || wer.Wesen.Hat(Wesen.Stolz) && (wer.Mag?.Invoke(vor.Nummer) ?? 50) < Teamregeln.StolzGibtZuAb;

    /// <summary>
    /// Zugeben ist eine Entschuldigung (P130), sie wird ab dem Vertrauen aus P119 angenommen. Eine Ausrede kostet nur bei dem etwas, der sie durchschaut: Er erkennt die Wahrheit, oder er vertraut ihm ohnehin nicht. Wer nur danebenstand, reagiert mit 55 %.
    /// ANNAHME: Eine Ausrede zählt wie etwas Verschwiegenes, das herauskommt. Eine eigene Zahl nennt das Konzept nicht.
    /// </summary>
    private void SteinVon(Bergtour tour, Berggruppe g, Mitglied getroffen, int von)
    {
        Bergtour? seine = null; Berggruppe? dort = null; Mitglied? er = null;
        void Suche(Bergtour t) { foreach (var x in t.Gruppen) foreach (var l in x.Leute) if (l.Nummer == von) (seine, dort, er) = (t, x, l); }
        Suche(tour); if (er is null && Gemeinschaft is { } alle) foreach (var t in alle.Teams) if (er is null && t.Tour is { } o) Suche(o);
        if (er is null || !er.Lebt || !er.Koerper.EntscheidetMit) return; bool redet = RedetSichHeraus(er, getroffen); if (er.Spieler && Gemeinschaft?.FragtNachSteinen(dort!, tour, g, getroffen.Nummer, !redet) == true) return; SteinGesagt(tour, g, getroffen, er, seine!, dort!, redet);
    }
    /// <summary>Der Spieler hat selbst entschieden, was er dazu sagt (P130).</summary>
    private void SteinGesagt(Teamfrage f, bool zugeben)
    {
        if (f.Andere.Tour is not { } tour || f.Ihre.Leute.FirstOrDefault(l => l.Nummer == f.Opfer) is not { } getroffen || Gemeinschaft?.Spieler?.Tour is not { } seine || f.Gruppe.Leute.FirstOrDefault(l => l.Spieler) is not { Lebt: true } er) return; SteinGesagt(tour, f.Ihre, getroffen, er, seine, f.Gruppe, !zugeben);
    }
    private void SteinGesagt(Bergtour tour, Berggruppe g, Mitglied getroffen, Mitglied er, Bergtour seine, Berggruppe dort, bool heraus)
    {
        int von = er.Nummer; string was = heraus ? "berg.ausrede" : "berg.steine_losgetreten";
        tour.Melde(g, was, new[] { von }).Mit(("um_wen", getroffen.Nummer)); if (!ReferenceEquals(dort, g) && er.Spieler) seine.Melde(dort, was, new[] { von }).Mit(("um_wen", getroffen.Nummer));          // beide Seiten bekommen mit, was gesagt wird
        // Freizeitleute gibt es nur für diese Tour, mit ihnen entsteht keine Beziehung
        bool Hobby(int nr) => Gemeinschaft?.Teams.Any(t => t.Art == Teamart.Hobby && t.Leute.Any(l => l.Nummer == nr)) == true; if (von <= 0 || Hobby(von)) return; var tag = DateOnly.FromDateTime(g.Jetzt);
        foreach (var l in g.Lebende.ToArray())
        {
            if (l.Nummer == von || l.Nummer <= 0 || Hobby(l.Nummer)) continue; double mal = ReferenceEquals(l, getroffen) ? 1 : Beziehungsregeln.DabeiMal, vertraut = Beziehungen.Vertrauen(l.Nummer, von);
            if (!heraus) { if (vertraut >= Basislagerregeln.StreitVertrauenAb) Beziehungen.Trage(new Beziehungsfolge(tag, von, l.Nummer, Folgeart.StreitGeklaert, mal), mal); continue; }
            // Ein fester Wurf, damit eine Ausrede den Würfel des Spiels nicht verschiebt
            bool erkennt = new FesterWurf($"{Welt!.Wetter.Saat}|ausrede|{l.Nummer}|{von}")[Wetter.TagNr(tag) * 24L + g.Jetzt.Hour] < Welt.Regeln.Erkennt(l.Koerper.Koennen(Faehigkeit.Risiko));
            if (erkennt || vertraut < Beziehungsregeln.UnschuldigAb) Beziehungen.Trage(new Beziehungsfolge(tag, von, l.Nummer, Folgeart.Verschwiegen, mal), mal);
        }
    }
}
