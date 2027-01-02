using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Karriere.Planung;

// Abenteuer ohne Klettern planen (F31, P46, P216, P213, P290): davon träumen, sich herantrauen, losfahren, mitkommen
public sealed partial class Planungsthema
{
    /// <summary>Überleben, Ausdauer, Orientierung und Nerven sind hier das, was Fels und Eis an der Wand sind.</summary>
    private static readonly Faehigkeit[] Abenteuerkoennen = { Faehigkeit.Ausdauer, Faehigkeit.Ueberleben, Faehigkeit.Orientierung, Faehigkeit.Nerven };
    private int Abenteuerstufe(Bergblick b) => K.Kern.Abenteuerregeln.Angabe(b.Id).Stufe;
    /// <summary>Sein schwächstes Können davon gegen die Stufe des Abenteuers, so wie das Klettern gegen die schwerste Stelle.</summary>
    private double LuftAbenteuer(int wer, Bergblick b) { double l = double.MaxValue; foreach (var f in Abenteuerkoennen) l = Math.Min(l, K.Leute.Koennen(wer, f)); return l - Abenteuerstufe(b); }
    /// <summary>Wie gefährlich es ihm zuhause vorkommt: dieselben Punkte wie bei jeder Tour, gerechnet mit dem, was er selbst kann (P213, K B3).</summary>
    private double GefahrAbenteuer(int wer, Bergblick b, DateOnly? tag = null, bool allein = false) => R.Gefahr(LuftAbenteuer(wer, b), b.Hoehe, K.Leute.Koennen(wer, Faehigkeit.Hoehe), false, 0, tag is { } t && Winter(b, t), allein, tag is { } t2 && K.Zeit.Sicherheit(b.Id, t2) == Unsicherheit.Krieg);
    /// <summary>In Halbrente gilt bei den Abenteuern die Grenze einer normalen Tour, und Ehrgeiz zählt bei jedem (P213). ANNAHME: Wer noch aktiv ist, nimmt wie sonst so viel in Kauf, wie es ihm bedeutet.</summary>
    private double GrenzeAbenteuer(int wer, UInt128 w, Zielgewicht z)
    {
        var stand = K.Ruhm.Einstellung(wer); if (stand >= Einstellung.Halbrente) z = Zielgewicht.Normal; else if (stand == Einstellung.Ruhiger && z > Zielgewicht.Gross) z = Zielgewicht.Gross; bool kinder = K.Beziehungen.Kinder(wer) > 0, partner = K.Beziehungen.HatPartner(wer);
        return R.GrenzeAbenteuer(w, z, !kinder && !partner ? 1 : R.Familie(w, Bedeutung(wer), kinder, partner, MussVerdienen(wer)));
    }
    /// <summary>Lust auf so etwas hat, wer in Halbrente ist, das Abenteuer liebt oder selbst davon träumt (P213, P290).</summary>
    private bool MagAbenteuer(int wer, UInt128 w) => K.Ruhm.Einstellung(wer) >= Einstellung.Halbrente || R.Hat(w, "abenteuerlustig") || Lebenstraum(wer) is { } t && R.Ziel(t.Nr).Suche.Abenteuer.Length > 0;

    /// <summary>Kommt man in diesem Jahr überhaupt hin? Zum Südpol etwa erst, seit es Flüge gibt.</summary>
    private bool KommtHin(Bergblick b, DateOnly tag) => !b.Abenteuer || K.Kern.Abenteuerweg(b.Id).AnreiseAb is not { } ab || tag.Year >= ab;
    /// <summary>Das nächste Mal, dass man dort in der richtigen Jahreszeit losgeht, wenn man frühestens an diesem Tag abreist.</summary>
    private DateOnly Abenteuerstart(int wer, Bergblick b, DateOnly frueh)
    {
        var a = K.Kern.Abenteuerregeln.Angabe(b.Id); for (int j = frueh.Year; ; j++) { var los = new DateOnly(j, a.LosMonat, a.LosTag); var ab = los.AddDays(-K.Zeit.Reise(wer, b.Id, los).TageHin); if (ab >= frueh) return ab; }
    }

    private bool TrautSich(int wer, UInt128 w, Bergblick b, Zielgewicht z) => LuftAbenteuer(wer, b) >= -R.FesteSchritteFehlen && GefahrAbenteuer(wer, b) <= GrenzeAbenteuer(wer, w, z);
    private Routenwahl Abenteuerwahl(int wer, Bergblick b, int schritte) => new(b, new Routenblick(new Fernroute("", "", true, 0), Abenteuerstufe(b), true, false, 0, 0), LuftAbenteuer(wer, b), GefahrAbenteuer(wer, b), 1, 0, schritte, Zielgroesse.Gross, false, false);

    /// <summary>
    /// Wohin er mit diesem Traum gehen kann, das berühmteste zuerst. Reicht sein Können dafür noch nicht, kommt erst ein kleineres dran, etwa Grönland vor der Antarktis (P290). Das ist dann ein großes Projekt und noch nicht der Traum.
    /// </summary>
    private IEnumerable<Routenwahl> Abenteuerziele(int wer, Denkstand k, Vorsatzstand t, Zielangabe z, UInt128 w)
    {
        var traum = (t.Berg.Length > 0 ? new[] { R.Berg(t.Berg) } : Erreichbar(wer, z).Where(b => !t.Geschafft.Any(g => g.Was == b.Id))).ToArray(); int fehlt = SchritteZu(wer, k, z); var geht = traum.Where(b => TrautSich(wer, w, b, Zielgewicht.Traum)).ToArray();
        if (geht.Length > 0 || traum.Length == 0) return geht.Select(b => Abenteuerwahl(wer, b, fehlt)); int leichter = traum.Min(Abenteuerstufe); var am = K.Heute.AddMonths(6);
        return R.Berge.Where(b => b.Abenteuer && Abenteuerstufe(b) < leichter && !k.Oben.Contains(b.Id) && TrautSich(wer, w, b, Zielgewicht.Gross) && Darf(wer, b, am)).OrderByDescending(Abenteuerstufe).ThenByDescending(b => b.Wert).ThenBy(b => b.Nr).Select(b => Abenteuerwahl(wer, b, Math.Max(1, fehlt - 1)));
    }
    /// <summary>Ist es der Traum selbst oder erst das Kleinere davor?</summary>
    private static Vorhabenart TraumOderVorher(Zielangabe z, Bergblick b) => z.Suche.Abenteuer.Length == 0 || PasstFest(z.Suche, b) ? Vorhabenart.Traum : Vorhabenart.Projekt;
}
