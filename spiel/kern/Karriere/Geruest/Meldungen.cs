namespace MountainMaster.Kern.Karriere;

/// <summary>Etwas ist passiert. Jede Art ist ein eigener kleiner Typ, sie stehen im Anschluss des Themas, das sie meldet.</summary>
public abstract record Meldung
{
    /// <summary>Der Tag, an dem es passiert ist. Setzt das Gerüst.</summary>
    public DateOnly Tag { get; internal set; }
}

// Was das Gerüst selbst meldet
/// <summary>Jemand hat Geburtstag. Der Anlass für alles, was einmal im Jahr je Person geprüft wird (P343).</summary>
public sealed record Geburtstag(int Wer, int Alter) : Meldung;
/// <summary>Jemand Neues ist in der Welt. Seine Angaben sind da schon in jedem Thema angelegt.</summary>
public sealed record PersonDazu(int Wer) : Meldung;
/// <summary>Der erste Tag eines Monats, gemeint ist der Monat davor. Nicht für eine Runde über alle Leute gedacht.</summary>
public sealed record MonatVorbei(int Jahr, int Monat) : Meldung;
/// <summary>Der 1. Januar. Nur für das, was wirklich am Kalender hängt: Urlaub, neue Ausrüstung, Vereinsgeld, Kader, Rückgang beim Ansehen (P343).</summary>
public sealed record JahrBeginnt(int Jahr) : Meldung;
public sealed record FahrtGeplant(Fahrt Fahrt) : Meldung;
public sealed record FahrtBeginnt(Fahrt Fahrt) : Meldung;
/// <summary>Der erste Tag des Anmarschs.</summary>
public sealed record AmBergAngekommen(Fahrt Fahrt) : Meldung;
/// <summary>Der Rückmarsch ist vorbei, jetzt kommt die Heimreise.</summary>
public sealed record VomBergZurueck(Fahrt Fahrt, Bergergebnis Ergebnis) : Meldung;
/// <summary>Alle sind wieder zuhause. Danach gibt es die Fahrt nicht mehr.</summary>
public sealed record FahrtVorbei(Fahrt Fahrt) : Meldung;
/// <summary>Der Tag der Abreise bleibt, aber Anreise, Zeit am Berg und Heimkehr liegen jetzt anders, weil der Leiter woanders wohnt oder ein anderer leitet.</summary>
public sealed record ReisetageAnders(Fahrt Fahrt) : Meldung;
/// <summary>Der alte Leiter fällt aus, ein anderer übernimmt. Genehmigung und Erinnerungen hängen am Leiter und werden darauf neu geprüft (REDWM 18 bis 20).</summary>
public sealed record LeiterWechsel(Fahrt Fahrt, int Alt) : Meldung;
public sealed record FahrtGeplatzt(Fahrt Fahrt, Platzgrund Grund) : Meldung;
/// <summary>Er fährt nach der Tour nicht mit den anderen heim, sondern bleibt dort (P226).</summary>
public sealed record BleibtDort(Fahrt Fahrt, int Wer) : Meldung;
/// <summary>Jemand kommt erst später zu einer geplanten Fahrt dazu.</summary>
public sealed record KommtDazu(Fahrt Fahrt, int Wer) : Meldung;
/// <summary>Einer fährt nicht mit, obwohl er eingeplant war.</summary>
public sealed record NichtDabei(Fahrt Fahrt, int Wer, Ausfallgrund Grund) : Meldung;

/// <summary>
/// Der eine Weg, auf dem ein Thema sagt, was passiert ist. Wer meldet, wartet nicht auf die anderen: Zugestellt wird, wenn der laufende Schritt fertig ist, immer in der
/// Reihenfolge, in der gemeldet wurde. Gespeichert wird nichts, denn zwischen zwei Klicks ist nie eine Meldung unterwegs.
/// </summary>
public sealed class Verteiler
{
    private readonly Karrierewelt _k;
    private readonly Dictionary<Type, List<(string Von, Action<Meldung> Tun)>> _hoerer = new();
    private readonly Queue<Meldung> _offen = new();
    private int _tiefe;

    /// <summary>So viele Meldungen darf ein einziger Schritt auslösen. Mehr heißt, dass sich zwei Themen im Kreis anstoßen.</summary>
    private const int Hoechstens = 1_000_000;

    internal Verteiler(Karrierewelt k) => _k = k;

    /// <summary>Wie viele Meldungen seit dem Start zugestellt sind, für Prüfungen.</summary>
    public long Zugestellt { get; private set; }
    /// <summary>Zählt mit, wie oft sich in der Welt etwas getan hat. Daran sieht die Seite, ob ein Klick etwas geändert hat, das gespeichert werden muss.</summary>
    public long Schritte { get; private set; }

    /// <summary>Hört eine Art von Meldung. Themen nehmen dafür ihr eigenes Auf, das hier ist für Prüfungen und Werkzeuge.</summary>
    public void Hoere<T>(string von, Action<T> tun) where T : Meldung
    {
        if (!_hoerer.TryGetValue(typeof(T), out var l)) _hoerer[typeof(T)] = l = new();
        l.Add((von, m => tun((T)m)));
    }

    /// <summary>Sagt allen, die es hören wollen, was passiert ist.</summary>
    public void Melde(Meldung m)
    {
        m.Tag = _k.Heute; Schritte++;
        _offen.Enqueue(m);
        if (_tiefe == 0) Leere();
    }

    /// <summary>Führt etwas am Stück aus. Was dabei gemeldet wird, kommt erst danach an.</summary>
    public void Schritt(Action tun)
    {
        _tiefe++; Schritte++;
        try { tun(); }
        finally { _tiefe--; }
        if (_tiefe == 0) Leere();
    }

    private void Leere()
    {
        _tiefe++;
        try
        {
            for (int n = 0; _offen.TryDequeue(out var m); n++)
            {
                if (n > Hoechstens) throw new InvalidOperationException("Meldungen stoßen sich im Kreis an, zuletzt " + m.GetType().Name);
                Zugestellt++;
                Stelle_zu(m, m.GetType());
                Stelle_zu(m, typeof(Meldung));
            }
        }
        finally { _tiefe--; if (_tiefe == 0) _offen.Clear(); }
    }

    private void Stelle_zu(Meldung m, Type art)
    {
        if (!_hoerer.TryGetValue(art, out var l)) return;
        foreach (var (von, tun) in l) _k.Messung.Miss(von, m.GetType().Name, () => tun(m));
    }
}
