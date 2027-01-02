using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Seiten;

// Die Seiten der Abenteuer ohne Klettern (S8.2). Gewählt wird auf der Seite Ort und Zeit, das Team ist dasselbe wie beim Klettern.

public sealed class ProviantSeite : WerteSeite
{
    public ProviantSeite(Spielkern kern) : base(kern, Seitennamen.Proviant, "Was auf ein Abenteuer mitkommt und wohin man Nachschub bestellt",
        new Angabe("titel", Typ.Text, "Name des Abenteuers"),
        new Angabe("zeit", Typ.Text, "Länge und erster Tag"),
        new Angabe("zeilen", Typ.Liste, SeitenHilfe.ZeilenText),
        new Angabe("nachschub", Typ.Liste, "Orte, wohin man in diesem Jahr etwas bestellen kann, je nr, name und an"),
        new Angabe("angaben", Typ.Liste, "was daraus folgt, je name, wert und art"),
        new Angabe("relief", Typ.Objekt, SeitenHilfe.ReliefText))
    {
        MitMenue();
        Auswahl("zeile_aendern", "Ein Pfeil an einer Zeile (Antwort werte)", d => { W.ProviantAendern(Text(d, "zeile"), Zahl(d, "richtung")); return null; }, SeitenHilfe.ZeileAendern);
        Auswahl("nachschub", "Hierhin bestellen oder nicht (Antwort werte)", d => { W.NachschubUmschalten(Zahl(d, "nr")); return null; }, new Angabe("nr", Typ.Zahl, "nr des Orts"));
        Auswahl("neu_packen", "Pack again, die Figur packt selbst (Antwort werte)", _ => { W.ProviantNeu(); return null; });
        Auswahl("zurueck", "Back (Antwort zeige)", _ => W.TourLaeuft ? W.TourSeite : W.KarriereSeite(Seitennamen.Proviant, false) ?? Seitennamen.Team);
        Entscheidung("los", "Losgehen (Antwort zeige)", _ => W.TourLaeuft ? W.TourSeite : W.IstAbenteuer ? kern.GeheLos() : Seitennamen.Ziel);
    }
    protected override JsonObject Werte() => W.Proviant();
}

public sealed class AbenteuerSeite : TourSeite
{
    public AbenteuerSeite(Spielkern kern) : base(kern, Seitennamen.Abenteuer, "Unterwegs auf einem Abenteuer, links die Karte, rechts was passiert",
        new Angabe("relief", Typ.Objekt, SeitenHilfe.ReliefText),
        new Angabe("titel", Typ.Text, "wo sie sind"),
        new Angabe("notfall", Typ.Wahrheit, "roter Streifen über der Szene, wenn einer nicht mehr gehen kann"),
        new Angabe("text", Typ.Liste, "Sätze zu dem, was passiert ist"),
        new Angabe("zitate", Typ.Liste, "was jemand sagt, je text und gesicht"),
        new Angabe("frage", Typ.Text, "worum es geht, leer wenn nichts zu entscheiden ist"),
        new Angabe("wahl", Typ.Liste, "Antworten auf die Frage, je nr, name, zeit, meinung und art (achtung, wenn die Figur abrät)"),
        new Angabe("sonst", Typ.Liste, "was man ohne Frage tun kann, je id und name"),
        new Angabe("kann_weiter", Typ.Wahrheit, "nein, solange eine Frage offen oder alles vorbei ist"),
        new Angabe("ende", Typ.Wahrheit, "ja, wenn nur noch der Bericht kommt"),
        new Angabe("leute", Typ.Liste, "die Gruppe, je name, text, art und gesicht"),
        new Angabe("vorraete", Typ.Liste, "je name, wert und art"),
        new Angabe("wetter", Typ.Liste, "die nächsten Tage, je tag, zeichen, wort und achtung"),
        new Angabe("zeilen", Typ.Liste, SeitenHilfe.ZeilenText))
    {
        Entscheidung("weiter", "Ein Tag, bis etwas passiert, oder am Ende zum Bericht (Antwort zeige)", d => W.AbenteuerWeiter(Text(d, "wie")), new Angabe("wie", Typ.Text, "tag oder ereignis"));
        Entscheidung("wahl", "Eine Antwort (Antwort zeige)", d => W.AbenteuerWahl(Zahl(d, "nr")), new Angabe("nr", Typ.Zahl, "Nummer"));
        Entscheidung("sonst", "Pause, umkehren, allein weiter oder Hilfe rufen (Antwort zeige, vorher oft mit einer Frage)", d => W.AbenteuerTun(Text(d, "id")), new Angabe("id", Typ.Text, "id"));
        Auswahl("zeile_aendern", "Ein Pfeil an einer Zeile (Antwort werte)", d => { W.AbenteuerZeile(Text(d, "zeile"), Zahl(d, "richtung")); return null; }, SeitenHilfe.ZeileAendern);
        Auswahl("karte", "Ganze Strecke oder nur die Umgebung (Antwort werte)", d => { W.AbenteuerKarte(d["nah"]!.GetValue<bool>()); return null; }, new Angabe("nah", Typ.Wahrheit, "ja für die Umgebung"));
        Auswahl("ganze_tour", "Whole trip (Antwort zeige)", _ => { W.BlattWaehlen("tagebuch"); return Seitennamen.Blatt; });
    }
    protected override JsonObject Werte() => W.Abenteuerseite();
}

/// <summary>Die Bilder der Reliefkarten. Die Oberfläche holt jedes nur einmal und behält es.</summary>
public sealed class ReliefSeite : Seite
{
    private readonly Spielkern _kern;
    public ReliefSeite(Spielkern kern) => _kern = kern;
    public override string Name => Seitennamen.Relief;
    public override IReadOnlyList<NachrichtenArt> Liefert { get; } = new[] { new NachrichtenArt("bild", "Antwort auf holen", new Angabe("schluessel", Typ.Text, "Kennung der Karte"), new Angabe("bild", Typ.Text, "das Bild (data:image/png), leer wenn es die Kennung nicht gibt"), new Angabe("rand", Typ.Text, "wie deckend es ist, als Maske darüber (data:image/png), leer wenn überall ganz")) };
    public override IReadOnlyList<NachrichtenArt> Auswahlen { get; } = new[] { new NachrichtenArt("holen", "Das Bild zu einer Karte (Antwort bild)", new Angabe("schluessel", Typ.Text, "Kennung der Karte")) };
    public override void BeiAuswahl(string art, JsonObject daten, Bruecke bruecke) { string s = daten["schluessel"]!.GetValue<string>(); var (bild, rand) = _kern.Werte.Reliefdaten(s); bruecke.Senden(Name, "bild", new JsonObject { ["schluessel"] = s, ["bild"] = bild, ["rand"] = rand }); }
}
