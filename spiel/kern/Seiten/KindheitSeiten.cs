using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Seiten;

// Kindheit und Jugend (WM-KIND, P35, P188). Die Touren laufen auf denselben Seiten wie jede andere Tour

/// <summary>New career: mit der Kindheit anfangen oder gleich mit 18.</summary>
public sealed class KarriereSeite : WerteSeite
{
    public KarriereSeite(Spielkern kern) : base(kern, Seitennamen.Karriere, "New career, wie man anfängt", new Angabe("endgueltig", Typ.Wahrheit, "ja, wenn der Tod endgültig ist und das Spiel von selbst speichert (P22)"), new Angabe("bereit", Typ.Wahrheit, "nein, wenn beim Start Dateien fehlten"))
    {
        MitMenue();
        // Jede Karriere bekommt ihren eigenen Spielstand
        string? Neu(Func<string> beginne) => kern.NeuesSpiel() ? beginne() : null;
        Auswahl("kindheit", "Mit vier Jahren anfangen (Antwort zeige)", _ => Neu(() => W.KindheitBeginnen(true)));
        Auswahl("achtzehn", "Gleich mit 18 anfangen (Antwort zeige)", _ => Neu(() => W.KindheitBeginnen(false)));
        Auswahl("erwachsen", "Ohne Kindheit mit 18 bis 23 anfangen, aus jedem Land (Antwort zeige)", _ => Neu(() => W.KarriereBeginnen(false)));
        Auswahl("tod", "Ist der Tod endgültig? (Antwort werte)", d => { W.KarriereEndgueltig = d["endgueltig"]!.GetValue<bool>(); return null; }, new Angabe("endgueltig", Typ.Wahrheit, "ja oder nein"));
        Auswahl("zurueck", "Back (Antwort zeige)", _ => Seitennamen.Start);
    }
    protected override JsonObject Werte() => new() { ["bereit"] = W.Bereit, ["endgueltig"] = W.KarriereEndgueltig };
}

/// <summary>Eine Szene der Geschichte mit Bild und höchstens einer Frage, am Ende der Rückblick.</summary>
public sealed class KindheitSeite : WerteSeite
{
    public KindheitSeite(Spielkern kern) : base(kern, Seitennamen.Kindheit, "Eine Szene der Kindheit",
        new Angabe("art", Typ.Text, "szene, rueckblick, tot oder leer"),
        new Angabe("titel", Typ.Text, "wie alt man ist"),
        new Angabe("zeit", Typ.Text, "Monat und Jahr"),
        new Angabe("bild", Typ.Text, "Name des gezeichneten Bilds"),
        new Angabe("text", Typ.Liste, "Absätze"),
        new Angabe("antworten", Typ.Liste, "Texte der Knöpfe"),
        new Angabe("tour", Typ.Wahrheit, "ja, wenn hier eine feste Tour losgeht. Die zweite Antwort überspringt sie"),
        new Angabe("zeilen", Typ.Liste, "beim Rückblick je name, wert und art"),
        new Angabe("plan", Typ.Liste, "der Wochenplan, " + SeitenHilfe.ZeilenText + ", sonst leer"),
        new Angabe("zum_plan", Typ.Text, "Knopf, der den Wochenplan aufschlägt, leer wenn es noch keinen gibt"),
        new Angabe("eigene", Typ.Text, "Knopf für eine selbst geplante Tour, leer wenn es gerade keine gibt"),
        new Angabe("geht", Typ.Wahrheit, "nein, solange im Wochenplan noch nichts steht"), new Angabe("grund", Typ.Text, "warum es noch nicht geht, sonst leer"))
    {
        MitMenue();
        Entscheidung("zeile_aendern", "Ein Pfeil im Wochenplan (Antwort werte)", d => { W.PlanAendern(Text(d, "zeile"), Zahl(d, "richtung")); return null; }, SeitenHilfe.ZeileAendern);
        Auswahl("plan", "Den Wochenplan aufschlagen (Antwort werte)", _ => { W.PlanOeffnen(); return null; });
        Auswahl("eigene", "Eine Tour selbst planen (Antwort zeige)", _ => W.EigeneTour());
        Entscheidung("antwort", "Ein Knopf (Antwort zeige)", d => W.KindheitAntwort(Zahl(d, "nr")), new Angabe("nr", Typ.Zahl, "Nummer des Knopfs"));
    }
    protected override JsonObject Werte() => W.Kindheitsseite();
}

/// <summary>Was über einer Seite liegt, solange eine feste Tour der Kindheit läuft: worauf der Mentor zeigt und was er dazu sagt. Es kommt von selbst nach den Werten jeder Seite.</summary>
public sealed class LehreSeite : Seite
{
    private readonly Spielkern _kern; private bool _da;
    public LehreSeite(Spielkern kern) => _kern = kern;
    public override string Name => Seitennamen.Lehre;
    public override IReadOnlyList<NachrichtenArt> Liefert { get; } = new[]
    {
        SeitenHilfe.ZeigeArt, new NachrichtenArt("zeigt", "Was man hier zum ersten Mal macht. Ohne Kindheit kommt diese Nachricht nie",
            new Angabe("aktiv", Typ.Wahrheit, "nein, wenn die feste Tour vorbei ist"), new Angabe("zeigt", Typ.Text, "was aufleuchtet, der Name eines Knopfs oder Kastens, sonst leer"), new Angabe("wartet", Typ.Wahrheit, "ja, solange man die Karte erst drehen muss"),
            new Angabe("text", Typ.Text, "was jemand dazu sagt, leer am Berg, dort steht es in der Szene"), new Angabe("name", Typ.Text, "wer es sagt"), new Angabe("gesicht", Typ.Objekt, "sein Kopf"), new Angabe("fehlt", Typ.Liste, "was auf dieser Tour noch nicht dran ist und deshalb nicht zu sehen ist"), new Angabe("ueberspringen", Typ.Text, "Knopf, mit dem man die Tour überspringt"), new Angabe("tabelle", Typ.Liste, "ein Vergleich nebeneinander, Zeilen aus drei Texten, die erste ist die Überschrift, sonst leer")),
    };
    public override IReadOnlyList<NachrichtenArt> Auswahlen { get; } = new[] { new NachrichtenArt("gedreht", "Die Karte wurde gedreht (Antwort zeige)"), new NachrichtenArt("ueberspringen", "Diese Tour überspringen (Antwort zeige)") };

    /// <summary>Nach den Werten einer Seite.</summary>
    internal void Schicke(Bruecke b, string seite)
    {
        if (Seitennamen.Ueber.Contains(seite)) return; var o = _kern.Werte.Lehrblatt(seite); if (o is null && !_da) return; _da = o is not null;
        b.Senden(Name, "zeigt", o ?? new JsonObject { ["aktiv"] = false, ["zeigt"] = "", ["wartet"] = false, ["text"] = "", ["name"] = "", ["gesicht"] = new JsonObject(), ["fehlt"] = new JsonArray(), ["ueberspringen"] = "", ["tabelle"] = new JsonArray() });
    }
    public override void BeiAuswahl(string art, JsonObject daten, Bruecke bruecke)
    {
        string seite = _kern.InEinemZug(() => { if (art == "gedreht") { _kern.Werte.KarteGedreht(); return _kern.Ablauf.Seite; } return _kern.Werte.LehreUeberspringen(); });
        _kern.Ablauf.Gezeigt(seite); bruecke.Senden(Name, "zeige", new JsonObject { ["seite"] = seite, ["ueber"] = false }); _kern.NachEntscheidung();
    }
}
