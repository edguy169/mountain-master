namespace MountainMaster.Kern.Wert;

/// <summary>Wofür es einen Zuschlag gibt (P127).</summary>
public enum Rekordart : byte
{
    Berg, Route, WenigeOben, OhneSauerstoff, Winter, WinterRoute, FreiRoute, FreiBerg, RangBerg, RangRoute, Zeit, Direttissima, ErsteFrau,
}

/// <summary>Ein Rekord oder Zuschlag auf einem Gipfel. Alle zusammen werden malgenommen.</summary>
public sealed record Rekord(Rekordart Art, Rekordstufe Stufe, double Mal)
{
    /// <summary>Für den Ruhm zählen nur Erste und erste Wiederholungen (P191).</summary>
    public bool Zaehlt => Stufe != Rekordstufe.Danach && Mal > 1;
}

/// <summary>Ein Preis, den es in der Geschichte nur einmal gibt. Er wird mit nichts malgenommen.</summary>
/// <param name="Name">Name in daten/tourwert.json.</param>
public sealed record Preis(string Name, double Wert);

/// <summary>Woraus sich die Stufe einer Tour ergibt (P127).</summary>
/// <param name="Stelle">Die schwerste Stelle, so wie sie geklettert wurde (P47).</param>
/// <param name="Gefahr">Wie oft dort auch gute Leute sterben, 0 bis 1 je Begehung.</param>
public sealed record Stufenrechnung(int Stelle, int Hoehe, int Gefahrstufen, double Gefahr, int Winter, int Gescheitert, int FremdesFixseil)
{
    public int Stufe => Stelle + Hoehe + Gefahrstufen + Winter + Gescheitert + FremdesFixseil;
}

/// <summary>Ein Gipfel oder eine zu Ende gekletterte Wand mit allem, was dazugehört.</summary>
/// <param name="Ort">Nummer des Gipfels in den Orten der Gegend, -1 wenn die Route unter dem Gipfel endet, wie am El Capitan.</param>
/// <param name="Weg">Kennung der Route oder der neuen Linie, über die er hinaufkam.</param>
/// <param name="NeueRoute">Mindestens 30 % der Felder kannte noch keine Route.</param>
/// <param name="Frei">An keiner Stelle an Haken hochgezogen (P126).</param>
public sealed record Gipfelleistung(Bergangabe Berg, int Ort, string Weg, bool NeueRoute, bool Frei, Stufenrechnung Rechnung, IReadOnlyList<Rekord> Rekorde)
{
    public int Stufe => Rechnung.Stufe;
    /// <summary>Vom Einstieg bis zum Ende. Bei einer Verlängerung nur die neuen (P340).</summary>
    public double Hoehenmeter { get; init; }
    /// <summary>So hoch ist das Stück davon, das in einer großen Wand liegt und sehr schwere Stellen hat. Minus 1, wenn es keiner gemessen hat, wie bei Touren weit weg.</summary>
    public double WandM { get; init; } = -1;
    /// <summary>Wie viel die Länge zählt: ab 500 Höhenmetern voll, darunter anteilig. Für den ersten Menschen auf einem Gipfel immer voll (P340).</summary>
    public double Laenge { get; init; } = 1;
    /// <summary>Sie hört in der Wand auf, ohne Gipfel.</summary>
    public bool InDerWand { get; init; }
    /// <summary>Bei einer Verlängerung, die wieder in der Wand aufhört: was die Wiederholung der kurzen Route allein wert gewesen wäre. Weniger bekommt er nie (P340).</summary>
    public Gipfelleistung? Wiederholung { get; init; }
    /// <summary>Stufe mal Länge mal Rekorde, ohne den Berg.</summary>
    public double Mal(Wertregeln r) => Math.Max(r.StufeMal(Stufe) * Laenge * RekordeMal, Wiederholung?.Mal(r) ?? 0);
    /// <summary>Die Felder, über die es hinaufging.</summary>
    public IReadOnlyList<int> Felder { get; init; } = Array.Empty<int>();
    public double RekordeMal => Rekorde.Aggregate(1.0, (a, r) => a * r.Mal);
    public bool HatRekord => Rekorde.Any(r => r.Zaehlt);
    /// <summary>Für den Ruhm zählt nur, was die Leute draußen verstehen, eine erste Frau dort wie eine Erstbesteigung.</summary>
    public double RuhmMal(Wertregeln r) => Rekorde.Aggregate(1.0, (a, x) => a * (x.Art == Rekordart.ErsteFrau ? r.FrauRuhm : x.Mal));
}

/// <summary>
/// Eine Leistung: ein Gipfel, oder mehrere in einem Zug als eine einzige (P316).
/// Wert = Berg mal Stufe mal Länge mal Rekorde mal Rang, dazu große Preise (P127, P340).
/// </summary>
/// <param name="Rang">1 Belagerung bis 6 allein ohne Seil (P126), nach dem, was wirklich passiert ist.</param>
/// <param name="Ueberschreitung">Zuschlag für alles zusammen, 1 wenn es keine war.</param>
public sealed record Leistung(IReadOnlyList<Gipfelleistung> Gipfel, int Rang, double RangMal, double Ueberschreitung, Rekordstufe? UeberschreitungStufe, IReadOnlyList<Preis> Preise, double Stunden = 0)
{
    public int Stufe => Gipfel.Max(g => g.Stufe);
    public double OhnePreise(Wertregeln r) => Gipfel.Sum(g => g.Berg.Szene * g.Mal(r)) * Ueberschreitung * RangMal;
    /// <summary>Was die ganze Leistung fürs Ansehen in der Szene wert ist, vor dem Verteilen im Team.</summary>
    public double Wert(Wertregeln r) => OhnePreise(r) + Preise.Sum(p => p.Wert);

    /// <summary>
    /// Punkte für den Ruhm, ohne Vermarktung und Anteil: Berg mal Länge mal Rekorde plus ein Zehntel der Preise. Ohne Rekord gibt es keinen, außer bei einem Drama (P191).
    /// </summary>
    /// <param name="drama">Ein Unglück, eine Rettung oder ein knappes Überleben. Das zählt wie ein Rekord mal 2.</param>
    /// <param name="ersterAusDemLand">Nur am Everest. Dort zählt es wie eine Erstbesteigung und nicht noch einmal, weil erst wenige oben waren.</param>
    public double RuhmPunkte(Wertregeln r, bool drama = false, bool ersterAusDemLand = false)
    {
        double preise = Preise.Sum(p => p.Wert) * r.RuhmPreise;
        double summe = 0; bool rekord = drama || ersterAusDemLand;
        // Beim Ersten und der ersten Wiederholung einer Überschreitung zählen alle Gipfel, danach nur, wo es selbst ein Rekord war
        bool alle = UeberschreitungStufe is Rekordstufe.Erster or Rekordstufe.Wiederholung;
        foreach (var g in Gipfel)
        {
            if (!alle && !g.HatRekord && !rekord) continue;
            double mal = Math.Max(g.Laenge * g.RuhmMal(r), g.Wiederholung is { } w && (w.HatRekord || rekord) ? w.Laenge * w.RuhmMal(r) : 0);
            if (ersterAusDemLand)
            {
                double besteigung = g.Rekorde.Where(x => x.Art is Rekordart.Berg or Rekordart.Route or Rekordart.WenigeOben or Rekordart.ErsteFrau).Select(x => x.Art == Rekordart.ErsteFrau ? r.FrauRuhm : x.Mal).DefaultIfEmpty(1).Max();
                mal = mal / besteigung * Math.Max(besteigung, r.LandRuhm);
            }
            summe += g.Berg.Ruhm * mal;
        }
        return summe * (alle ? Ueberschreitung : 1) * (drama ? r.Drama : 1) + preise;
    }
}

/// <summary>Welche Rolle jemand auf der Tour hatte (P189). Es zählt immer die beste.</summary>
public enum Rolle : byte { LeiterUndChef, Chef, Oben, OhneChefOben, LeiterUnten, Unten, NichtImTeam }

/// <summary>Was die Tour einem Menschen bringt.</summary>
/// <param name="Leistungen">Was er selbst geschafft hat, das Beste zuerst. War er nicht oben, das, wovon er seinen Anteil bekommt.</param>
/// <param name="Ansehen">Die beste Leistung zählt ganz, jede weitere 5 % weniger als die davor (P86).</param>
/// <param name="Ruhm">Wenn er nichts weiter dafür tut, also nur mit der Schlagzeile.</param>
/// <param name="HoechsterPunkt">Der Wert kommt nur daher, dass jemand höher kam als alle davor (P190).</param>
public sealed record Personenwert(int Kletterer, Rolle Rolle, double Anteil, IReadOnlyList<Leistung> Leistungen, double Ansehen, double Ruhm, bool HoechsterPunkt = false);
