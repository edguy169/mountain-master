using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Leiten;

/// <summary>Wer im Team wofür da ist (P171, P120). Rollen sind Verantwortung und keine Klassen, niemand klettert oder trägt damit besser. Der Leiter steht extra, der Kameramann im Vertrag (P144).</summary>
public enum Teamrolle : byte { Stellvertreter, Kletterchef, Seilchef, Materialchef, Verbindung, Arzt }

/// <summary>Einer, der eine Rolle bekommen kann.</summary>
/// <param name="Vertrauen">So sehr vertraut ihm der Leiter. Zählt nur bei Gleichstand.</param>
public readonly record struct Rollenanwaerter(int Nummer, Kletterer Wer, double Vertrauen, bool ArztVonBeruf = false, Koerper? Koerper = null);

/// <summary>Wer welche Rolle bekommt und wann sie bei einer Abstimmung passt (P171, P170).</summary>
public static class Rollen
{
    /// <summary>Darunter gibt es keine Rollen.</summary>
    public const int AbLeuten = 4;
    private const double Erste = .6, Zweite = .4, ArztImBeruf = 9;       // P171, P120
    public static readonly IReadOnlyList<Teamrolle> Alle = Enum.GetValues<Teamrolle>();

    /// <summary>Wie gut er dafür ist, 0 bis 10. Bei zwei Fähigkeiten zählt die erste 60 % und die zweite 40 %.</summary>
    /// <param name="eis">Ist die schwerste Stelle der Route Eis? Sonst zählt Fels.</param>
    public static double Eignung(Teamrolle rolle, Kletterer wer, bool eis, bool arztVonBeruf = false, Koerper? koerper = null)
    {
        double K(Faehigkeit f) => koerper?.MitAlter(f) ?? wer[f]; double wand = K(eis ? Faehigkeit.Eis : Faehigkeit.Fels);
        return rolle switch
        {
            Teamrolle.Kletterchef => Erste * wand + Zweite * K(Faehigkeit.Risiko), Teamrolle.Seilchef => Erste * wand + Zweite * K(Faehigkeit.Ueberleben), Teamrolle.Materialchef => K(Faehigkeit.Ueberleben),
            Teamrolle.Arzt => arztVonBeruf ? Math.Max(ArztImBeruf, K(Faehigkeit.Ueberleben)) : K(Faehigkeit.Ueberleben), _ => K(Faehigkeit.Fuehrung),
        };
    }
    /// <summary>Der Beste für diese Rolle, bei Gleichstand der, dem der Leiter mehr vertraut. null, wenn niemand da ist.</summary>
    public static int? Bester(Teamrolle rolle, IEnumerable<Rollenanwaerter> leute, bool eis)
    {
        Rollenanwaerter? b = null; double wert = 0; foreach (var x in leute) { double w = Eignung(rolle, x.Wer, eis, x.ArztVonBeruf, x.Koerper); if (b is not { } y || w > wert + 1e-9 || w > wert - 1e-9 && x.Vertrauen > y.Vertrauen) (b, wert) = (x, w); } return b?.Nummer;
    }
    /// <summary>
    /// Wessen Rolle zu dieser Lage passt, sein Wort zählt dann mehr (P170): Kletterchef bei neuer Stelle und Fehlversuch, Seilchef bei altem Seil, Materialchef bei der Ausrüstung, Arzt bei Körper und Not.
    /// </summary>
    public static Teamrolle? Passt(Lagenart lage, bool altesSeil = false) => lage switch
    {
        Lagenart.NeueStelle or Lagenart.Gescheitert => altesSeil ? Teamrolle.Seilchef : Teamrolle.Kletterchef, Lagenart.Ausruestung => Teamrolle.Materialchef, Lagenart.Koerper or Lagenart.Not => Teamrolle.Arzt, _ => null,
    };
}
