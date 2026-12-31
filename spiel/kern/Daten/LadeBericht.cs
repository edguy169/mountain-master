namespace MountainMaster.Kern;

public enum Schwere { Hinweis, Fehler }

/// <summary>Eine Meldung beim Laden: welche Datei und was damit ist. Der Text kommt erst bei der Anzeige aus den Sprachdateien (Schlüssel und Werte).</summary>
public sealed record LadeMeldung(Schwere Schwere, string Datei, TextRef Text)
{
    public string Schluessel => Text.Schluessel;
    public override string ToString() => $"{(Schwere == Schwere.Fehler ? "FEHLER" : "Hinweis")} {Datei}: {Text}";
}

/// <summary>Was beim Start gelesen wurde, wie lange es gedauert hat und was fehlt oder kaputt ist.</summary>
public sealed class LadeBericht
{
    private readonly List<LadeMeldung> _meldungen = new();
    public IReadOnlyList<LadeMeldung> Meldungen => _meldungen;
    public bool Ok => _meldungen.All(m => m.Schwere != Schwere.Fehler);
    public int DateienGelesen { get; internal set; }
    public long BytesGelesen { get; internal set; }
    public double Sekunden { get; internal set; }

    public void Fehler(string datei, string schluessel, params (string Name, object Wert)[] werte) =>
        _meldungen.Add(new LadeMeldung(Schwere.Fehler, datei, TextRef.Von(schluessel, werte)));

    public void Hinweis(string datei, string schluessel, params (string Name, object Wert)[] werte) =>
        _meldungen.Add(new LadeMeldung(Schwere.Hinweis, datei, TextRef.Von(schluessel, werte)));

    /// <summary>Hängt an, was ein Teil beim Laden nebenher gemeldet hat.</summary>
    internal void Uebernimm(LadeBericht teil)
    {
        _meldungen.AddRange(teil._meldungen);
        DateienGelesen += teil.DateienGelesen;
        BytesGelesen += teil.BytesGelesen;
    }

    /// <summary>Kurzfassung für Protokolle und Tests (Schlüssel statt Text).</summary>
    public override string ToString() =>
        $"{DateienGelesen} Dateien, {BytesGelesen / 1048576.0:0.0} MB, {Sekunden:0.00} s, {(Ok ? "alles in Ordnung" : "FEHLER")}"
        + string.Concat(_meldungen.Select(m => Environment.NewLine + "  " + m));
}
