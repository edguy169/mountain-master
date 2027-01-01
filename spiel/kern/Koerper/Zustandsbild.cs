namespace MountainMaster.Kern;

/// <summary>Der Grund hinter einem Porträt (Merkliste 56).</summary>
public enum Zustandsfarbe : byte
{
    /// <summary>Ausgeruht und gesund.</summary>
    Gruen,
    /// <summary>Müde oder leicht verletzt.</summary>
    Gelb,
    /// <summary>Erschöpft, schwer krank oder schwer verletzt.</summary>
    Rot,
    /// <summary>Tot oder vermisst.</summary>
    Grau,
}

public enum Ermuedung : byte { Ausgeruht, Muede, Erschoepft }

/// <summary>
/// Wie es jemandem geht, für das Bild und das Wort daneben (Merkliste 56, P310). Das ist die einzige Stelle, die das entscheidet,
/// für die einzelne Tour genauso wie für den World Mode. Beide kommen aus denselben Angaben, darum passen sie immer zusammen.
/// </summary>
public static class Zustandsbild
{
    /// <summary>Was ihm fehlt, das Schlimmste zuerst, höchstens eine Verletzung und eine Krankheit (FIX-13, Fund 62). Mit Lungenentzündung oder Ödem ist niemand ausgeruht.</summary>
    public static IReadOnlyList<Zustandsart> Leiden(Koerper k) => Zaehlt(k).GroupBy(l => Koerperregeln.IstVerletzung(l.Art)).Select(g => g.OrderByDescending(l => Lebensgefahr(l.Art)).ThenByDescending(l => l.Stufe).First()).OrderByDescending(l => l.Stufe).Select(l => l.Art).ToArray();

    /// <summary>Wie müde er ist. Mit Verfassung unter 40 sieht man ihm das an wie mit halber Kraft (P310).</summary>
    public static Ermuedung Muede(Koerper k) => k.Energie < 30 ? Ermuedung.Erschoepft : k.Energie < 60 || k.Verfassung < 40 ? Ermuedung.Muede : Ermuedung.Ausgeruht;

    /// <param name="k">Nichts heißt, ihm fehlt nichts (so gibt es der World Mode, <see cref="Karriere.ILeute.KoerperAmBerg"/>).</param>
    public static Zustandsfarbe Farbe(Koerper? k, bool vermisst = false)
    {
        if (vermisst || k is { Tot: true }) return Zustandsfarbe.Grau;
        if (k is null) return Zustandsfarbe.Gruen;
        var l = Zaehlt(k).ToArray(); var m = Muede(k);
        if (m == Ermuedung.Erschoepft || l.Any(x => x.Stufe >= Stufe.Schwer || Lebensgefahr(x.Art))) return Zustandsfarbe.Rot;
        return m == Ermuedung.Muede || l.Length > 0 ? Zustandsfarbe.Gelb : Zustandsfarbe.Gruen;
    }

    /// <summary>Die Höhenkrankheit führt der Körper als Punkte und nicht als Leiden, zu sehen ist sie genauso (FIX-14, Fund 61).</summary>
    private static IEnumerable<Leiden> Zaehlt(Koerper k) => k.Leiden.Where(l => l.Stufe > Stufe.Keine && l.Art is not (Zustandsart.Hunger or Zustandsart.Durst or Zustandsart.Panik) || l.Stufe >= Stufe.Mittel).Concat(k.Wie(Zustandsart.Hoehenkrankheit) is >= Stufe.Mittel and var h && k.Leiden.All(l => l.Art != Zustandsart.Hoehenkrankheit) ? new[] { new Leiden { Art = Zustandsart.Hoehenkrankheit, Stufe = h } } : Array.Empty<Leiden>());
    private static bool Lebensgefahr(Zustandsart a) => a is Zustandsart.Lungenoedem or Zustandsart.Hirnoedem or Zustandsart.Herzinfarkt or Zustandsart.Schlaganfall;
}
