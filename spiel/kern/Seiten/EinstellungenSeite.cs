using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Seiten;

/// <summary>Die Einstellungen (P330). In S0 nur die Sprache, English oder Deutsch. Der Kern merkt sie sich und schickt die Texte neu.</summary>
public sealed class EinstellungenSeite : Seite
{
    private readonly Spielkern _kern;
    public EinstellungenSeite(Spielkern kern) => _kern = kern;

    public const string SeitenName = "einstellungen";

    public override string Name => SeitenName;

    public override IReadOnlyList<NachrichtenArt> Liefert { get; } = new[]
    {
        SeitenHilfe.TexteArt,
        SeitenHilfe.ZeigeArt,
        new NachrichtenArt("einstellungen", "Was gerade eingestellt ist",
            new Angabe("sprache", Typ.Text, "Kürzel der gewählten Sprache"),
            new Angabe("sprache_name", Typ.Text, "Name der gewählten Sprache in ihr selbst, English oder Deutsch"),
            new Angabe("sprachen", Typ.Liste, "Kürzel aller Sprachen in der Reihenfolge, in der die Pfeile sie durchlaufen")),
    };

    public override IReadOnlyList<NachrichtenArt> Auswahlen { get; } = new[]
    {
        new NachrichtenArt("start_fragen", "Die Seite steht und fragt nach Texten und Einstellungen (Antwort texte und einstellungen)"),
        new NachrichtenArt("sprache_vorher", "Pfeil links bei der Sprache (Antwort texte und einstellungen)"),
        new NachrichtenArt("sprache_naechste", "Pfeil rechts bei der Sprache (Antwort texte und einstellungen)"),
        new NachrichtenArt("zurueck", "Der Knopf Zurück (Antwort zeige)"),
    };

    public override void BeiAuswahl(string art, JsonObject daten, Bruecke bruecke)
    {
        switch (art)
        {
            case "start_fragen":
                break;
            case "sprache_vorher":
                Wechsle(-1);
                break;
            case "sprache_naechste":
                Wechsle(+1);
                break;
            case "zurueck":
                SeitenHilfe.Zeige(bruecke, Name, LeereSeite.SeitenName);
                return;
        }
        Melde(bruecke);
    }

    private void Wechsle(int richtung)
    {
        var s = Texte.Sprachen;
        int i = ((s.ToList().IndexOf(_kern.Texte.Sprache) + richtung) % s.Count + s.Count) % s.Count;
        _kern.Texte.WaehleSprache(s[i]);
        _kern.Einstellungen.Sprache = s[i];
        _kern.Einstellungen.Speichere();
    }

    private void Melde(Bruecke bruecke)
    {
        SeitenHilfe.SendeTexte(_kern, bruecke, Name);
        string k = _kern.Texte.Sprache;
        bruecke.Senden(Name, "einstellungen", new JsonObject
        {
            ["sprache"] = k,
            ["sprache_name"] = _kern.Texte.Hole(k == "de" ? "einstellungen.name_de" : "einstellungen.name_en"),
            ["sprachen"] = new JsonArray(Texte.Sprachen.Select(x => (JsonNode)JsonValue.Create(x)!).ToArray()),
        });
    }
}
