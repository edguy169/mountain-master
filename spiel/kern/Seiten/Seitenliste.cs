namespace MountainMaster.Kern.Seiten;

/// <summary>Alle Seiten der Oberfläche. Eine neue Seite kommt nur hier dazu.</summary>
public static class Seitenliste
{
    public static IEnumerable<Seite> Alle(Spielkern k) => new Seite[]
    {
        new StartSeite(k), new ZielSeite(k), new GegendSeite(k), new TeamSeite(k), new HeimatSeite(k), new AussehenSeite(k), new TalentSeite(k), new CharakterSeite(k),
        new PacklisteSeite(k), new MenueSeite(k), new StaendeSeite(k), new ProfilSeite(k), new EinstellungenSeite(k), new GesichtSeite(k),
        new ExpeditionSeite(k), new MorgenSeite(k), new PlanungSeite(k), new RollenSeite(k), new FrageSeite(k), new BergSeite(k), new BlattSeite(k), new BerichtSeite(k), new RueckfrageSeite(k),
        new RouteSeite(k), new LinieSeite(k), new Berg3DSeite(k),
        new ProviantSeite(k), new AbenteuerSeite(k), new ReliefSeite(k),
        new KarriereSeite(k), new KindheitSeite(k), new LehreSeite(k),
    };
}
