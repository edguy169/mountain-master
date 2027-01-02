using MountainMaster.Kern.AndereTeams;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern;

// Ein eigenes Team läuft bei einer großen Expedition mit (P235)
public sealed partial class Spielkern
{
    /// <summary>
    /// Ab jetzt gilt am Berg, was die beiden ausgemacht haben. Das Team nimmt dieselben Lagerplätze wie die große Expedition, sonst könnten sie einander nicht helfen. Ein zweiter Aufruf, etwa nach dem Laden, ändert nichts mehr.
    /// </summary>
    /// <param name="leiterZuerst">Besteht der Leiter der großen Expedition darauf, dass seine Leute zuerst gehen?</param>
    public void KoppleMitlauf(Expedition grosse, Expedition team, Mitlaufabsprache was, bool leiterZuerst)
    {
        if (ReferenceEquals(grosse, team) || grosse.NachDemTag is not null && team.NachDemTag is not null) return;
        if (team.Mitlauf is null)
        {
            if (was.Was != Mitbenutzt.NurBasislager || was.HilfeBis > 0) StelleLagerWie(grosse, team);
            team.Mitlauf = new Mitlauf { Was = was, IstTeam = true, Andere = grosse.Leiter, LeiterZuerst = leiterZuerst }; grosse.Mitlauf = new Mitlauf { Was = was, IstTeam = false, Andere = team.Leiter, LeiterZuerst = leiterZuerst };
        }
        void Gleiche() { var (g, t) = (grosse.FuerAndere(), team.FuerAndere()); grosse.Uebernimm(t); team.Uebernimm(g); }
        grosse.NachDemTag = Gleiche; team.NachDemTag = () => { team.ZaehleHilfe(); Gleiche(); }; Gleiche();
        if (Gemeinschaft is { } x && TeamVon(x, grosse) is { } a && TeamVon(x, team) is { } b) { x.Erlaube(a, b, was.Was != Mitbenutzt.NurBasislager); x.Erlaube(b, a, true); }
    }
    private static Team? TeamVon(Gemeinschaft x, Expedition e) => x.Teams.FirstOrDefault(t => ReferenceEquals(t.Expedition, e));

    /// <summary>Gehen beide auf derselben Linie, stehen auch die Zelte am selben Platz. Falsch, wenn es dort für das Team keinen Plan gibt, dann bleibt es bei seinen eigenen Lagern.</summary>
    public bool StelleLagerWie(Expedition grosse, Expedition team)
    {
        var felder = grosse.Lager.Skip(1).Select(l => l.Feld).ToArray(); if (felder.Length == 0 || team.Lager.Skip(1).Select(l => l.Feld).SequenceEqual(felder)) return true;
        var t = Gemeinschaft is { } x ? TeamVon(x, team) : null; if ((t is null ? _expeditionslinie : t.Linie) is not { } linie || felder.Any(f => !linie.Felder.Contains(f))) return false;
        var leute = team.Da.Select(l => l.M).ToArray(); var ht = team.Da.Where(l => l.Hochtraeger).Select(l => l.Nummer).ToHashSet(); if (PlaneExpedition(team.Leiter, leute, ht, linie, team.Heute, team.Plan.Flaschen, team.Plan.Reserve, lagerFelder: felder) is not { } v) return false;
        team.Umstellen(new Routenplan(v.Plan, v.Karte, l => { if (t is null) (_expeditionskarte, _expeditionslinie) = (v.Karte, v.Linie); else (t.Karte, t.Linie) = (v.Karte, v.Linie); return FeldVon(v.Karte, l); }, 0, 0, team.Neuland, team.Rekord)); team.Nachfuellen(); return true;
    }
}
