namespace MountainMaster.Kern.Entscheiden;

/// <summary>
/// Einer, der mitentscheidet, so wie es ihm gerade geht (P170). Gilt für den Spieler, seine Partner und alle anderen gleich.
/// Es ist eine Momentaufnahme: Vor jeder Entscheidung wird sie aus Körper und Kletterer neu gelesen (<see cref="Von"/>).
/// </summary>
public sealed class Person
{
    public int Nummer { get; init; }
    public Wesen Wesen { get; init; }
    /// <summary>Was er gerade kann, mit allen Abzügen aus Verletzung und Krankheit.</summary>
    public double[] Koennen { get; } = new double[Begriffe.AnzahlFaehigkeiten];
    public double Energie { get; set; } = 80;
    public double Verfassung { get; set; } = 80;
    /// <summary>Schlimmste Verletzung, 0 bis 4.</summary>
    public int Verletzt { get; set; }
    /// <summary>Kälte und Erfrierung, 0 bis 3. Es zählt die schlimmere der beiden Skalen, tief erfroren wie mittel.</summary>
    public int Kalt { get; set; }
    public int Hoehenkrank { get; set; }
    /// <summary>Im Schock geht niemand freiwillig weiter hinauf (P129).</summary>
    public bool Schock { get; set; }
    public bool Panik { get; set; }
    /// <summary>Wie sehr er jemandem vertraut, 0 bis 100. Ohne Angabe 50, so beginnt jede Beziehung (P130).</summary>
    public Func<int, double>? Vertraut { get; init; }
    /// <summary>Wie gern er jemanden mag, 0 bis 100.</summary>
    public Func<int, double>? Mag { get; init; }

    public Person(params double[] koennen) { for (int i = 0; i < Koennen.Length; i++) Koennen[i] = i < koennen.Length ? koennen[i] : 5; }

    public double this[Faehigkeit f] => Koennen[(int)f];
    public double Vertrauen(Person o) => Vertraut?.Invoke(o.Nummer) ?? 50;
    public double Sympathie(Person o) => Mag?.Invoke(o.Nummer) ?? 50;
    /// <summary>Die schlimmste seiner Skalen, so sehen es die anderen.</summary>
    public int WieSchlimm => Math.Min(3, Math.Max(Verletzt, Math.Max(Kalt, Hoehenkrank)));

    /// <summary>Ein Kletterer am Berg, so wie es ihm jetzt geht.</summary>
    public static Person Von(Koerper k, Wesen wesen, Gemuet? gemuet = null, Func<int, double>? vertraut = null, Func<int, double>? mag = null, DateTime? jetzt = null)
    {
        var p = new Person { Nummer = k.Wer.Nummer, Wesen = wesen, Vertraut = vertraut, Mag = mag, Energie = k.Energie, Verfassung = k.Verfassung };
        for (int i = 0; i < p.Koennen.Length; i++) p.Koennen[i] = k.Koennen((Faehigkeit)i);
        foreach (var l in k.Leiden) if (Koerperregeln.IstVerletzung(l.Art)) p.Verletzt = Math.Max(p.Verletzt, (int)l.Stufe);
        int frost = Math.Max((int)k.Wie(Zustandsart.ErfroreneFinger), (int)k.Wie(Zustandsart.ErfroreneZehen));
        // Erfrierungen: leicht, schwer, tief. Tief erfroren zählt laut Konzept wie mittel, denn weh tut es nicht mehr
        p.Kalt = Math.Min(3, Math.Max((int)k.Wie(Zustandsart.Unterkuehlung), k.FrostUnbemerkt ? 0 : Math.Min(2, frost)));
        p.Hoehenkrank = Math.Min(3, (int)k.Wie(Zustandsart.Hoehenkrankheit));
        if (k.Wie(Zustandsart.Lungenoedem) != Stufe.Keine || k.Wie(Zustandsart.Hirnoedem) != Stufe.Keine) p.Hoehenkrank = 3;
        if (gemuet is not null && jetzt is { } j) { p.Schock = gemuet.ImSchock(j); p.Panik = gemuet.InPanik(j) != Stufe.Keine; }
        return p;
    }
}

/// <summary>Was man tun kann. Nur, wofür Gelände, Ausrüstung, Leute und Zeit da sind.</summary>
public enum Was : byte { Weiter, Schnell, Seil, Haken, Umweg, Warten, Biwak, Pause, Umkehren, Allein, Abstieg, Abseilen, Flasche, Suchen, Flicken, NachObenHeraus, Bleiben, Weiterarbeiten, HierSchlafen, Rufen, MitDenAnderen, Trennen, NochHinauf, Kappen, Graben, NichtGraben }

/// <summary>Was wäre, wenn: eine Möglichkeit, so wie sie sich einer vorstellt (P170). Die Werte füllt <see cref="Vorausschau"/> aus Gelände, Wetter und dem, was er weiß.</summary>
public sealed record Moeglichkeit(Was Art)
{
    /// <summary>Zeit bis zum Ziel.</summary>
    public double Stunden { get; init; }
    /// <summary>So viele Nächte stecken in den <see cref="Stunden"/>, und so lange dauern sie zusammen, mit den Rasten dazwischen. Die Seiten nennen daneben nur die Stunden, die sie klettern (Z1).</summary>
    public int Naechte { get; init; }
    public double Nachtstunden { get; init; }
    /// <summary>So lange dauert der Schritt selbst, den sie jetzt täten, etwa bis zum nächsten Platz, bis zum Morgen oder das Hinüberpendeln. Umkehren zählt ganz bis unten.</summary>
    public double Schritt { get; init; }
    /// <summary>So lange dauert dasselbe Stück nach dem Plan, ohne sich zu beeilen. Ein schneller Schritt reicht oft weiter, deshalb zählt zum Vergleichen das Verhältnis.</summary>
    public double SchrittNormal { get; init; }
    /// <summary>Das Essen reicht nicht für die Zeit bis zum Ziel. Nur ein Hinweis, die Gefahr rechnet mit <see cref="VorratKnapp"/>.</summary>
    public bool EssenFehlt { get; init; }
    /// <summary>Chance, dass es ihn auf dem nächsten Stück schwer erwischt oder tötet.</summary>
    public double Chance { get; init; }
    /// <summary>Können minus Schwere an der schwersten Stelle davon, null wenn nichts schwer ist.</summary>
    public double? Summe { get; init; }
    public int Fehlversuche { get; init; }
    /// <summary>So höhenkrank ist er, wenn er so lange hier oben bleibt, 0 bis 3. Nur beim Warten und Biwakieren.</summary>
    public int HoeheDanach { get; init; }
    /// <summary>So schlimm wird ihm die Kälte danach zugesetzt haben, 0 bis 3 (EICHEN-N Punkt 7).</summary>
    public Kaeltefolge KaltDanach { get; init; }
    /// <summary>So höhenkrank ist der Kränkste der Gruppe, 0 bis 3, wenn sie damit weiter hinauf gehen oder dort bleiben, wo er nicht gesund wird.</summary>
    public int KrankOben { get; init; }
    public Bergwetter Wetter { get; init; }
    /// <summary>Stunden bis seine Energie oder Flasche leer ist, geteilt durch die Stunden, die er noch braucht.</summary>
    public double Rueckweg { get; init; } = 9;
    public bool Nacht { get; init; }
    public bool VorratKnapp { get; init; }
    /// <summary>So langsam, wie sie wirklich sind, reicht der Vorrat nach seiner Schätzung nicht mehr, um weiter hinauf zu gehen (EICHEN-L).</summary>
    public bool ReichtNicht { get; init; }
    public bool WegWeit { get; init; }
    public bool ZumZiel { get; init; } = true;
    public bool Allein { get; init; }
    /// <summary>Sind sie sich uneinig, steht hier, was diese Seite wirklich tun will (FIX-13, Fund 1).</summary>
    public Was? Eigentlich { get; init; }
    /// <summary>Haken oder Flasche, obwohl er das nicht wollte (P126). Erst wenn alles andere über der Grenze liegt.</summary>
    public bool Stilbruch { get; init; }
    /// <summary>Dorthin kann keine Rettung kommen (P151).</summary>
    public bool KeineRettung { get; init; }
    /// <summary>Gewartet wird, weil sich der frische Schnee vor ihnen setzt (LAWINEN L3).</summary>
    public bool SchneeSetztSich { get; init; }
}

public enum Wunschart : byte
{
    /// <summary>Es geht ihm gut dabei.</summary>
    Gern,
    /// <summary>Es wird ihm zu heiß, es liegt aber noch unter seiner Grenze.</summary>
    MitBedenken,
    Wartet,
    KehrtUm,
    /// <summary>Alles liegt über seiner Grenze, das ist das Ungefährlichste, und es ist nicht das Umkehren.</summary>
    Notloesung,
    NichtsAnderes,
    Spieler,
}

public enum Haltung : byte { Dafuer, GehtMit, Murrt, Widerspricht, WeigertSich, KehrtMitUm, GehtAlleinWeiter }

/// <summary>Was einer will: welche Möglichkeit, wie gern und wie gefährlich sie ihm vorkommt.</summary>
public readonly record struct Wunsch(int Nr, Wunschart Art, double Gefahr);

/// <summary>Was eine Gruppe beschlossen hat.</summary>
/// <param name="Plan">Nummer der Möglichkeit.</param>
/// <param name="Wuensche">Je Person, in der Reihenfolge der Gruppe.</param>
/// <param name="Haltungen">Wie jeder dazu steht.</param>
/// <param name="Umgestimmt">Der Führer wollte etwas anderes und hat nachgegeben.</param>
public sealed record Beschluss(int Plan, IReadOnlyList<Wunsch> Wuensche, IReadOnlyList<Haltung> Haltungen, IReadOnlyDictionary<int, double> Punkte, bool Umgestimmt)
{
    public bool Einig => Haltungen.All(h => h is Haltung.Dafuer or Haltung.GehtMit);
}

/// <summary>Die Umstände, von denen abhängt, wie viel einer in Kauf nimmt (P170, P297, P269).</summary>
public readonly record struct Zielumstand(Zielgewicht Ziel, bool Neuland = false, bool MehrAlsHalb = false, bool Rivale = false, bool Zuschauer = false, double Familie = 1, bool NachScheitern = false)
{
    public Zielumstand() : this(Zielgewicht.Normal) { }
}
