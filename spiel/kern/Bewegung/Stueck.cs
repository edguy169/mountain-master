namespace MountainMaster.Kern.Bewegung;

/// <summary>Was jemand in einem Stück tut.</summary>
public enum Stueckart : byte
{
    Gehen,
    /// <summary>Im tiefen Schnee ohne fertige Spur gehen, vorn oder hinterher (<see cref="Stueck.PlatzInReihe"/>).</summary>
    Spuren,
    Klettern,
    /// <summary>Am Stand stehen, während andere klettern, etwa beim Fixseile legen. Beim normalen Klettern zu zweit steckt das Stehen schon in <see cref="Stueck.StehtStunden"/>.</summary>
    Sichern,
    Abseilen,
    Warten,
}

/// <summary>Worauf man geht, für Zeit und Energie ("Was Ausdauer ausmacht"). Tiefer Schnee steht extra in <see cref="Stueck.Schnee"/>.</summary>
public enum Untergrund : byte
{
    /// <summary>Guter Weg oder fester Firn.</summary>
    Fest,
    /// <summary>Schutt und Geröll.</summary>
    Schutt,
    Bruchharsch,
    /// <summary>Blankeis, ohne Sicherung begangen.</summary>
    Blankeis,
    /// <summary>Loser Sand. Fester Wüstenboden zählt als Schutt oder Weg.</summary>
    Sand,
    /// <summary>Pressrücken und Rinnen auf dem Meer (P344), nur in den Abenteuern.</summary>
    Packeis,
    /// <summary>Dichter Wald ohne Weg (P344), nur in den Abenteuern.</summary>
    Dschungel,
}

/// <summary>Normal, schnell oder vorsichtig (P71).</summary>
public enum Gangart : byte { Normal, Schnell, Vorsichtig }

/// <summary>Ziehen des Zweiten: Den Vorderen kostet es 4 Energie, den Zweiten 2 (Konzept, "Seilschaft mit verschiedenem Können").</summary>
public enum Ziehen : byte { Nein, Zieht, WirdGezogen }

/// <summary>Woher eine Verletzung kommt. Die ersten fünf sind die Spalten der Tabelle "Welche Verletzung es wird", in derselben Reihenfolge.</summary>
public enum Unfallursache : byte { Sturz, Steinschlag, Eisschlag, Lawine, Spalte, Blitz, Wasser, Angriff }

/// <summary>Wie es ausging, so grob wie in den Tabellen des Konzepts. Welche Verletzung es genau wird, rechnet der Körper (S3.4).</summary>
public enum Unfallfolge : byte { Heil, Leicht, Schwer, Tot }

/// <summary>Was bei einem gehaltenen Sturz genau geschah, fürs Erzählen. Am Ausgang ändert es nichts.</summary>
public enum Hergang : byte { Normal, WechteBricht, FixseilReisst, HakenReisst, PendelAngeschlagen }

/// <summary>Womit ein Sturz anfing (FIX-12). Nur zum Erzählen, am Ausgang ändert es nichts.</summary>
public enum Sturzgrund : byte
{
    Keiner,
    /// <summary>Die Stelle war zu schwer, er kam nicht weiter und fiel.</summary>
    ZuSchwer,
    /// <summary>Ein Griff oder Tritt brach aus.</summary>
    GriffBricht,
    /// <summary>Ein Fuß oder eine Hand rutschte ab.</summary>
    Ausgerutscht,
    /// <summary>Ein Stein oder Eis traf ihn und warf ihn hinaus.</summary>
    Getroffen, Wechte, Fixseil, Abseilen, Pendel, Steigklemme,
    /// <summary>Ein anderer am selben Seil riss ihn mit.</summary>
    Mitgerissen,
    /// <summary>Eine kleine Lawine riss ihn mit (LAWINEN L4).</summary>
    KleineLawine,
    /// <summary>Ein Beben warf ihn ab (LAWINEN L6).</summary>
    Beben,
    /// <summary>Er stand ohne Seil in der Wand, bis er sich nicht mehr halten konnte (RETTUNG Punkt 2).</summary>
    KraftZuEnde,
}

/// <summary>Was ihn hielt oder warum ihn nichts hielt (FIX-12).</summary>
public enum Sturzhalt : byte
{
    Keiner, Gehalten,
    /// <summary>Er kletterte ohne Seil.</summary>
    OhneSeil,
    /// <summary>Alle Haken und der Stand rissen aus, und kein Partner hielt ihn.</summary>
    HakenRissen,
    SeilRiss,
    /// <summary>Sie gingen gleichzeitig am Seil, und dazwischen war nichts, was hielt.</summary>
    NichtsDazwischen,
    /// <summary>Beim Fixseil hielt auch der Anker darunter nicht.</summary>
    AnkerRiss,
    /// <summary>Beim Abseilen hängt man an einem Punkt, da gibt es nichts Zweites.</summary>
    Abseilstand,
}

/// <summary>Ein Sturz oder Treffer.</summary>
/// <param name="HoeheM">Wie tief er gefallen ist, 0 wenn er nicht fiel.</param>
/// <param name="Gehalten">Das Seil, der Partner oder er selbst hat ihn gehalten.</param>
/// <param name="Stufe">Beim Blitz steht die Stufe schon fest: 1 leicht, 2 mittel, 3 schwer, 4 sehr schwer. Sonst null.</param>
/// <param name="Stunde">Wie viele Stunden nach Beginn des Stücks es geschah.</param>
/// <param name="InDerSpalte">Er liegt in einer Spalte und muss erst heraus (P113).</param>
/// <param name="Lage">Wie er nach einer Lawine liegt (P72), sonst null.</param>
/// <param name="Retter">Wer ihn aus der Lawine gegraben hat, null wenn niemand graben musste oder konnte.</param>
/// <param name="Klein">Es war nur eine kleine Lawine: Sie erschreckt, begräbt aber keinen.</param>
/// <param name="Offen">Er ist verschüttet, und ob ihn jemand ausgräbt, ist noch nicht entschieden (RETTUNG Punkt 5).</param>
/// <param name="Schlaeft">Er wachte nicht auf und kommt allein nicht heraus.</param>
/// <param name="Von">Wer den Stein losgetreten hat, null wenn er von selbst kam.</param>
public sealed record Unfall(Unfallursache Ursache, Unfallfolge Folge, double HoeheM, bool Gehalten, double Stunde = 0, int? Stufe = null, bool InDerSpalte = false, Hergang Hergang = Hergang.Normal, Gefahren.Verschuettung? Lage = null, int? Retter = null, int? Von = null, Sturzgrund Grund = Sturzgrund.Keiner, Sturzhalt Halt = Sturzhalt.Keiner, bool Klein = false, bool Offen = false, bool Schlaeft = false);

/// <summary>
/// Das Ergebnis einer Bewegung für einen Kletterer (Auftrag S3). S3a füllt es, S3b macht daraus Energie, Kälte und Verletzung.
/// Ein Stück ist kurz genug, dass Art, Boden und Schnee darin gleich bleiben, meist rund 100 m Weg. Wer nichts erlebt, hat eine leere Liste bei <see cref="Unfaelle"/>.
/// </summary>
public sealed record Stueck
{
    /// <summary>Nummer in der Kartei.</summary>
    public required int Kletterer { get; init; }
    public required DateOnly Tag { get; init; }
    /// <summary>Uhrzeit am Anfang, 0 bis unter 24.</summary>
    public required double Uhr { get; init; }
    /// <summary>Wie lange es gedauert hat, samt Fehlversuchen.</summary>
    public required double Stunden { get; init; }
    public required int FeldVon { get; init; }
    public required int FeldBis { get; init; }
    public required double HoeheVon { get; init; }
    public required double HoeheBis { get; init; }
    public required Stueckart Art { get; init; }

    /// <summary>Weg in Metern.</summary>
    public double LaengeM { get; init; }
    /// <summary>Schwerster Wert darin, 0 bis 10. Ab 3 wird geklettert.</summary>
    public int Wert { get; init; }
    public Untergrund Boden { get; init; }
    /// <summary>Wie tief man wirklich einsinkt. In einer fertigen Spur steht hier die Tiefe des Schnees daneben und <see cref="FertigeSpur"/> ist wahr.</summary>
    public Welt.Schneestufe Schnee { get; init; }
    public bool FertigeSpur { get; init; }
    /// <summary>Beim Spuren: 1 der Erste, 2 der Zweite, 3 der Dritte, 4 ab dem Vierten. Wer abwechselt, hat mehrere Stücke. Sonst 0.</summary>
    public int PlatzInReihe { get; init; }
    public Gangart Gangart { get; init; }

    /// <summary>Last im Rucksack in kg.</summary>
    public double LastKg { get; init; }
    /// <summary>Last geteilt durch das, was er hier tragen kann (P66). 1 heißt voll, mehr als vier Drittel geht nicht.</summary>
    public double LastAnteil { get; init; }
    /// <summary>Welcher Teil davon Gehen auf festem Firn ist, auch wenn die Stelle als Klettern zählt, 0 bis 1 (EICHEN-C).</summary>
    public double GehAnteil { get; init; }

    /// <summary>Gesichert geklettert, einer nach dem anderen. Dafür gilt die eigene Zeile bei der Energie (4,5 statt 6), sie gilt für das ganze Stück samt Stehen am Stand.</summary>
    public bool Gesichert { get; init; }
    /// <summary>Mit Haken und Trittleitern, das kostet je Stunde halb so viel Energie wie freies Klettern.</summary>
    public bool MitHaken { get; init; }
    public bool AmFixseil { get; init; }
    public Ziehen Ziehen { get; init; }
    /// <summary>So viele der Stunden steht er still am Stand oder hängt im Seil (für die Kälte).</summary>
    public double StehtStunden { get; init; }

    /// <summary>Wie oft es nicht klappte. Jeder Fehlversuch kostet 3 Energie, die Zeit steckt schon in <see cref="Stunden"/>.</summary>
    public int Fehlversuche { get; init; }
    /// <summary>Ausrutscher am Seil, in Teilen eines Fehlversuchs. So viel Kraft kosten sie.</summary>
    public double Ausgerutscht { get; init; }
    /// <summary>Was ihm dabei heruntergefallen ist, eine Kennung aus <see cref="Teil"/>, sonst null (P125).</summary>
    public string? Verloren { get; init; }
    /// <summary>Er kann nur gestützt gehen, und einer hält ihn (P322).</summary>
    public bool WirdGestuetzt { get; init; }
    /// <summary>Er hält jemanden. Das kostet Energie wie mit voller Last.</summary>
    public bool Stuetzt { get; init; }
    public IReadOnlyList<Unfall> Unfaelle { get; init; } = Array.Empty<Unfall>();

    /// <summary>Der erste Sturz, null wenn keiner war.</summary>
    public Unfall? Sturz => Unfaelle.FirstOrDefault(u => u.Ursache == Unfallursache.Sturz);
    public bool Tot => Unfaelle.Any(u => u.Folge == Unfallfolge.Tot);
}
