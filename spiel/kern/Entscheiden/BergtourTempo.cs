using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Entscheiden;

// Unterwegs bewerten sie ihre Lage laufend (EICHEN-L): Wie schnell sind wir wirklich, reicht damit der Vorrat, ist es noch früh genug, und wie geht es mir?
// Gewürfelt wird dabei nichts. Wie gut einer schätzt, hängt an seinem Einschätzungsvermögen.
public sealed partial class Bergtour
{
    private void PlaneTempo(Berggruppe g)
    {
        g.PlanMal = 0; if (g.Abwaerts || g.NurHin || g.NurHinunter || Verlauf.Expedition || g.PlanAuf is not { } p || p.Stunden <= 0) return;
        var leute = g.Lebende.ToList(); if (leute.Count == 0) return; var weg = g.Auf;
        var braucht = leute.Select(l => p.Energie(l.Nummer, 0, weg.Stellen.Count)).ToArray();
        var rast = BisZumZiel(g, leute, leute.Select(l => l.Koerper.Energie).ToArray(), braucht, p.Stunden, weg, 0, p);
        g.PlanMal = (p.Stunden + rast.Dazu) / p.Stunden;
    }

    /// <summary>Wievielmal so lange wie geplant sie bisher gebraucht haben. 1, solange sie im Rahmen liegen.</summary>
    private double Tempo(Berggruppe g)
    {
        if (g.PlanMal <= 0 || g.Abwaerts || g.PlanAuf is not { } p || g.Stelle >= p.StundenAb.Length) return 1;
        var t = E.R.Tempo; double soll = (p.StundenAb[0] - p.StundenAb[g.Stelle]) * g.PlanMal, spiel = p.Stunden * g.PlanMal > 20 ? t.SpielLang : t.SpielTagestour;
        return Math.Clamp((g.Jetzt - g.LosAb).TotalHours / (soll + spiel), 1, t.Hoechstens);
    }

    private const double GewoehnlicheNacht = 14;
    private const double StreckbarTage = 1;          // ANNAHME: Ein fehlender Tag lässt sich mit halben Rationen überbrücken, deswegen kehrt keiner um

    /// <summary>
    /// So viele Stunden liegen noch vor ihnen, Nächte mitgerechnet. Hinauf zählt der Plan mit seinen Ruhetagen, hinunter muss sich keiner mehr eingewöhnen: höchstens ein Bergtag Gehen am Tag.
    /// </summary>
    /// <summary>Auf Wegen ohne Kletterstellen kommt man jederzeit zurück, und wo Hütten stehen, gibt es zu essen und ein Dach. Dort stellt sich die Frage nach Vorrat und Wetterfenster nicht.</summary>
    private bool VonHuetteZuHuette(Berggruppe g) => g.Auf.Stellen.All(s => !s.Klettern) || g.Nachtplan.Keys.Any(i => i > 0 && i < g.Auf.Stellen.Count && _g.OrteAmFeld(g.Auf.Stellen[i].FeldVon).Any(o => _g.Orte[o].Art == "huette"));

    private double Rest(Berggruppe g)
    {
        double hinauf = g.PlanAuf!.StundenAb[g.Stelle], hinunter = g.PlanAb!.Stunden * Math.Min(g.PlanMal, 24 / E.R.Tempo.BergtagStunden);
        // Mit geplanten Nächten zählen die, die noch vor ihnen liegen, und der letzte Tag nach oben. Die Ruhetage liegen nicht gleich verteilt am Weg
        return g.Nachtplan.Count > 0 ? g.Nachtplan.Where(n => n.Key > g.Stelle).Sum(n => n.Value) * 24 + Math.Min(hinauf, E.R.Tempo.BergtagStunden) + hinunter : hinauf * g.PlanMal + hinunter;
    }

    /// <summary>Womit er rechnet: das wirkliche Tempo, so gut er es einschätzt, und sein Zustand.</summary>
    private double Geschaetzt(Berggruppe g, Mitglied m)
    {
        var t = E.R.Tempo; double guete = Math.Min(1, t.GueteGrund + t.GueteJePunkt * m.Koerper.Koennen(Faehigkeit.Risiko));
        double zustand = 1 + Math.Max(0, t.MuedeAb - m.Koerper.Energie) / 100 + t.KrankMal * (int)m.Koerper.Wie(Zustandsart.Hoehenkrankheit);
        double tempo = Tempo(g); return tempo <= 1 ? 1 : (1 + (tempo - 1) * guete) * zustand;          // wer im Plan liegt, schlägt auf seinen Zustand nichts drauf, dafür gibt es die anderen Regeln
    }

    /// <summary>Wie knapp er es noch hinnimmt.</summary>
    private double Duldung(Mitglied m) => m.Wesen.Hat(Wesen.Waghalsig) || m.Wesen.Hat(Wesen.Stur) ? E.R.Tempo.DuldungWaghalsigStur : m.Wesen.Hat(Wesen.Ehrgeizig) ? E.R.Tempo.DuldungEhrgeizig : 1;

    /// <summary>Reicht der Vorrat nach seiner Schätzung nicht mehr, um weiter hinauf zu gehen? Ist es oben drüber kürzer als zurück, stellt sich die Frage nicht.</summary>
    private bool ReichtNicht(Berggruppe g, Mitglied m, double wartet = 0)
    {
        if (g.PlanMal <= 0 || g.Abwaerts || VonHuetteZuHuette(g) || g.PlanAuf is not { } auf || g.PlanAb is not { } ab || g.Stelle == 0 && g.Jetzt <= g.Beginn.AddHours(E.R.Tempo.SpielLang) || g.Stelle >= auf.StundenAb.Length) return false;
        // Wer schon auskühlt, will nicht tagelang liegen bleiben
        if (wartet > GewoehnlicheNacht && m.Koerper.Wie(Zustandsart.Unterkuehlung) != Stufe.Keine) return true;
        // Wer länger als eine Nacht stehen bleiben will, rechnet diese Zeit beim Vorrat mit, auch wenn er sonst im Plan liegt
        double laenger = Math.Max(0, wartet - GewoehnlicheNacht), mal = Geschaetzt(g, m); if (mal <= E.R.Tempo.AbMal && laenger <= 0) return false;
        double vor = Rest(g) * mal + laenger;
        if (vor <= (Math.Max(0, m.Rationen) + StreckbarTage) * 24 * Duldung(m)) return false;
        if (laenger > 0) return true;          // Warten ist dann schlechter als jetzt zu gehen, egal in welche Richtung
        int an = g.Auf.Stellen.Count - g.Stelle; return g.PlanZurueck is not { } z || an < 0 || an >= z.StundenAb.Length || z.StundenAb[an] < auf.StundenAb[g.Stelle] + ab.Stunden;
    }

    // ---- Der Wetterbericht (EICHEN-L) ------------------------------------------------------------------------------------------------------

    /// <summary>Woher diese Gruppe ihr Wetter weiß, für die Seiten.</summary>
    public Wetterquelle Woher(Berggruppe g) => Quelle(g);
    private Wetterquelle Quelle(Berggruppe g) => g.Radio && Eigene(g) == Wetterquelle.NurHimmel ? Wetterquelle.Radio : Eigene(g);
    private Wetterquelle Eigene(Berggruppe g) => _welt.Vorhersage.Ausruestung(g.Leute.Count, g.Leute.Any(l => l.Wesen.Hat(Wesen.Vorsichtig)), ((g.PlanAuf?.Stunden ?? 0) + (g.PlanAb?.Stunden ?? 0)) * Math.Max(1, g.PlanMal));

    /// <summary>Reicht der Vorrat nicht mehr, wenn sie die angesagten schlechten Tage aussitzen müssen? Gefragt wird nur, wenn noch mehr als ein Tag vor ihnen liegt und der Weg zurück kürzer ist.</summary>
    private bool WetterKommt(Berggruppe g, Mitglied m)
    {
        if (g.PlanMal <= 0 || g.Abwaerts || VonHuetteZuHuette(g) || g.PlanAuf is not { } auf || g.PlanAb is not { } ab || g.Stelle >= auf.StundenAb.Length || g.Stelle == 0 && g.Jetzt <= g.Beginn.AddHours(E.R.Tempo.SpielLang)) return false;
        double rest = Rest(g) * Geschaetzt(g, m); if (rest <= _welt.Vorhersage.LangeTour) return false;
        int an = g.Auf.Stellen.Count - g.Stelle; if (g.PlanZurueck is { } z && an >= 0 && an < z.StundenAb.Length && z.StundenAb[an] >= auf.StundenAb[g.Stelle] + ab.Stunden) return false;
        var quelle = Quelle(g); var tag = DateOnly.FromDateTime(g.Jetzt); double risiko = m.Koerper.Koennen(Faehigkeit.Risiko);
        int weit = Math.Min((int)Math.Ceiling(rest / 24), _welt.Vorhersage.Reichweite(_welt.Zone, tag.Year, quelle, risiko)); if (weit <= 0) return false;
        var bericht = _welt.Vorhersage.Fuer(_welt.Zone, tag, weit, quelle, risiko); // Schlechte Tage sitzen sie aus. Liegen bleiben lässt sie nur der Sturm. Jeder angesagte Sturmtag zählt so weit, wie man der Ansage trauen kann: dem Himmel weniger als dem Radio, und wer gut einschätzt, mehr (EICHEN-L)
        double verloren = 0; for (int d = 1; d < bericht.Length; d++) if (bericht[d] == Phase.Sturm) verloren += _welt.Vorhersage.Trefferchance(_welt.Zone, tag.Year, d, quelle, risiko);
        return verloren >= 1 && rest / 24 + verloren > (Math.Max(0, m.Rationen) + StreckbarTage) * Duldung(m);
    }

    /// <summary>Sind sie langsamer als geplant, dauert auch der Abstieg länger, und die Umkehrzeit rückt nach vorn. Wer zu viel will, rechnet damit später.</summary>
    private double FruehereUmkehr(Berggruppe g)
    {
        if (g.PlanAb is not { } ab) return 0; var m = Planer(g); double mal = Geschaetzt(g, m); if (mal <= E.R.Tempo.AbMal) return 0;
        var w = m.Wesen; return w.Hat(Wesen.Waghalsig) || w.Hat(Wesen.Stur) ? 0 : Math.Min(6, (mal - 1) * ab.Stunden);
    }
}
