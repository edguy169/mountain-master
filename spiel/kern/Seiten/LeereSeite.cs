using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Seiten;

/// <summary>Die leere Seite aus S0.1. Ein Knopf fragt den Kern nach einem Wurf (S0.2), dazu meldet der Kern beim Start, was er geladen hat.</summary>
public sealed class LeereSeite : Seite
{
    private readonly Spielkern _kern;
    public LeereSeite(Spielkern kern) => _kern = kern;

    public const string SeitenName = "leer";

    public override string Name => SeitenName;

    public override IReadOnlyList<NachrichtenArt> Liefert { get; } = new[]
    {
        SeitenHilfe.TexteArt,
        SeitenHilfe.ZeigeArt,
        new NachrichtenArt("kern_bereit", "Der Kern läuft und sagt, was er beim Start geladen hat",
            new Angabe("kern", Typ.Text, "Name und Stand des Kerns"),
            new Angabe("daten_ok", Typ.Wahrheit, "ja, wenn nichts fehlt oder kaputt ist"),
            new Angabe("dateien", Typ.Zahl, "Zahl der gelesenen Dateien (daten und Massiv)"),
            new Angabe("felder", Typ.Zahl, "Zahl der Felder des geladenen Massivs, 0 wenn keins geladen ist"),
            new Angabe("massiv", Typ.Text, "Name des geladenen Massivs, leer wenn keins geladen ist"),
            new Angabe("sekunden", Typ.Zahl, "wie lange das Laden gedauert hat"),
            new Angabe("meldungen", Typ.Liste, "fertige Texte zu fehlenden oder kaputten Dateien in der gewählten Sprache, Liste von Text")),
        new NachrichtenArt("wurf", "Antwort auf wuerfeln: ein Wurf des eigenen Würfels",
            new Angabe("nr", Typ.Zahl, "laufende Nummer des Wurfs seit dem Start"),
            new Angabe("wert", Typ.Zahl, "Kommazahl von 0 bis unter 1"),
            new Angabe("augen", Typ.Zahl, "ganze Zahl von 1 bis 6")),
    };

    public override IReadOnlyList<NachrichtenArt> Auswahlen { get; } = new[]
    {
        new NachrichtenArt("start_fragen", "Die Seite steht und fragt nach Texten und ob der Kern bereit ist (Antwort texte und kern_bereit)"),
        new NachrichtenArt("wuerfeln", "Der Knopf Würfeln wurde gedrückt (Antwort wurf)"),
        new NachrichtenArt("einstellungen_oeffnen", "Das Zeichen oben rechts wurde gedrückt (Antwort zeige)"),
    };

    public override void BeiAuswahl(string art, JsonObject daten, Bruecke bruecke)
    {
        switch (art)
        {
            case "start_fragen":
                SeitenHilfe.SendeTexte(_kern, bruecke, Name);
                MeldeBereit(bruecke);
                break;
            case "einstellungen_oeffnen":
                SeitenHilfe.Zeige(bruecke, Name, EinstellungenSeite.SeitenName);
                break;
            case "wuerfeln":
                bruecke.Senden(Name, "wurf", new JsonObject
                {
                    ["nr"] = ++_zaehler,
                    ["wert"] = _kern.Wuerfel.Random(),
                    ["augen"] = (int)_kern.Wuerfel.RandInt(1, 6),
                });
                break;
        }
    }

    private int _zaehler;

    public void MeldeBereit(Bruecke bruecke)
    {
        var b = _kern.Bericht;
        var meldungen = new JsonArray();
        foreach (var m in b.Meldungen)
            meldungen.Add(_kern.Texte.Hole(m.Schwere == Schwere.Fehler ? "meldung.fehler" : "meldung.hinweis", ("datei", m.Datei), ("text", _kern.Texte.Hole(m.Text))));
        bruecke.Senden(Name, "kern_bereit", new JsonObject
        {
            ["kern"] = Spielkern.Name,
            ["daten_ok"] = b.Ok,
            ["dateien"] = b.DateienGelesen,
            ["felder"] = _kern.Massiv?.N ?? 0,
            ["massiv"] = _kern.Massiv?.Name ?? "",
            ["sekunden"] = Math.Round(b.Sekunden, 3),
            ["meldungen"] = meldungen,
        });
    }
}
