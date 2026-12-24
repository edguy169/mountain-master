using System.Text.Json.Nodes;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Seiten.Beispiel;

namespace MountainMaster.Kern;

/// <summary>Was der Rechenkern für die Seiten der Oberfläche hält: ihre Werte, welche gerade gezeigt wird, dazu Speichern, Laden und Beenden aus dem Menü.</summary>
public sealed partial class Spielkern
{
    /// <summary>Woher die Seiten ihre Werte haben (S6 mit festen Beispielwerten).</summary>
    public ISeitenwerte Werte => _werte ??= new Beispielwerte(this);
    private ISeitenwerte? _werte;
    public Formate Formate { get; private set; } = null!;
    public Ablauf Ablauf { get; } = new();
    public Kopfspeicher Koepfe { get; private set; } = Kopfspeicher.Lade(null);

    private void BaueSeiten()
    {
        Formate = new Formate(this);
        foreach (var seite in Seitenliste.Alle(this)) Bruecke.Registriere(seite);
    }

    private void StarteSeiten()
    {
        Werte.Bereite();
        Koepfe = Kopfspeicher.Lade(_einstellungenOrdner);
        KannLaden = SpielstandPfad is not null && File.Exists(SpielstandPfad);
    }

    // ---- Speichern, Laden, Beenden (Menü, P325) ---------------------------------------------------------------------------

    /// <summary>Die Datei des Spielstands, neben den Einstellungen. Ohne Ordner (Tests) gibt es keine.</summary>
    public string? SpielstandPfad => _einstellungenOrdner is null ? null : Path.Combine(_einstellungenOrdner, "spielstand.json");
    public bool KannSpeichern => SpielstandPfad is not null;
    public bool KannLaden { get; private set; }
    /// <summary>Warum Speichern oder Laden zuletzt nicht ging, sonst nichts.</summary>
    public TextRef? SpielstandProblem { get; private set; }

    /// <summary>Das Spiel soll sich schließen, gespeichert ist schon.</summary>
    public event Action? BeendenGewuenscht;
    /// <summary>In den Einstellungen wurde zwischen Vollbild und Fenster gewechselt.</summary>
    public event Action? AnzeigeGeaendert;
    internal void AnzeigeGewechselt() => AnzeigeGeaendert?.Invoke();

    private void SpeichereSeiten(JsonObject stand)
    {
        stand["seite"] = Ablauf.OhneEinstellungen;
        stand["werte"] = Werte.Stand();
    }

    private void LadeSeiten(JsonObject stand)
    {
        if (stand["werte"] is JsonNode w) Werte.Uebernehme(w.AsObject());
        else Werte.NeueTour();      // ältere Spielstände haben noch keine, dann ist auch keine Tour begonnen
        Ablauf.Geladen(SeiteNachDemLaden(stand["seite"]?.GetValue<string>() ?? ""));
    }

    /// <summary>Läuft eine Tour, geht es immer in der Tour weiter (P325). Ältere Spielstände nennen manchmal eine Seite, von der kein Weg dorthin führt.</summary>
    private string SeiteNachDemLaden(string gespeichert)
    {
        if (Werte.TourLaeuft) return Seitennamen.AufTour.Contains(gespeichert) || gespeichert == Seitennamen.Packliste ? gespeichert : Werte.TourSeite;
        bool vorDerTour = Bruecke.Seiten.OfType<WerteSeite>().Any(x => x.Name == gespeichert) && !Seitennamen.Ueber.Contains(gespeichert) && !Seitennamen.AufTour.Contains(gespeichert);
        return vorDerTour && gespeichert != Seitennamen.Einstellungen ? gespeichert : Seitennamen.Start;
    }

    public bool Speichere()
    {
        SpielstandProblem = null;
        if (SpielstandPfad is null) return false;
        try { SpielstandDatei.Speichern(SpielstandPfad, Speicherstand()); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            SpielstandProblem = TextRef.Von("spielstand.nicht_geschrieben", ("grund", e.Message));
            return false;
        }
        Koepfe.Speichere();
        KannLaden = true;
        return true;
    }

    public bool Lade()
    {
        SpielstandProblem = null;
        if (SpielstandPfad is null) return false;
        try { Uebernehme(SpielstandDatei.Laden(SpielstandPfad).Spielstand); return true; }
        catch (SpielstandException e) { SpielstandProblem = e.Text; return false; }
    }

    /// <summary>Beenden aus dem Menü oder mit dem Kreuz am Fenster. Läuft eine Tour, wird vorher gespeichert (P325).</summary>
    public void Beende()
    {
        if (_beendet) return;
        _beendet = true;
        if (Werte.TourLaeuft) Speichere();
        BeendenGewuenscht?.Invoke();
    }
    private bool _beendet;
}
