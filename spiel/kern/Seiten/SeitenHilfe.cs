using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Seiten;

/// <summary>Die Namen aller Seiten der Oberfläche. Die unter <see cref="Ueber"/> liegen über einer anderen Seite und verdecken sie nur halb.</summary>
public static class Seitennamen
{
    public const string Start = "start", Ziel = "ziel", Team = "team", Heimat = "heimat", Aussehen = "aussehen", Talent = "talent",
        Charakter = "charakter", Packliste = "packliste", Einstellungen = "einstellungen", Menue = "menue", Profil = "profil", Gesicht = "gesicht",
        Expedition = "expedition", Planung = "planung", AmBerg = "berg", Bericht = "bericht", Morgen = "morgen", Frage = "frage", Blatt = "blatt", Rueckfrage = "rueckfrage", Staende = "staende",
        Berg3D = "berg3d", Route = "route", Linie = "linie", Rollen = "rollen", Gegend = "gegend", Proviant = "proviant", Abenteuer = "abenteuer", Relief = "relief", Karriere = "karriere", Kindheit = "kindheit", Lehre = "lehre", KarriereFrage = "karriere_frage", KarriereKredit = "karriere_kredit", KarriereBuecher = "karriere_buecher";

    public static readonly IReadOnlySet<string> Ueber = new HashSet<string> { Menue, Staende, Profil, Morgen, Frage, Blatt, Rueckfrage, Rollen, Gegend, KarriereFrage, KarriereKredit, KarriereBuecher };
    /// <summary>Seiten, die es nur gibt, solange eine Tour läuft.</summary>
    public static readonly IReadOnlySet<string> AufTour = new HashSet<string> { Expedition, Planung, AmBerg, Abenteuer };
}

/// <summary>Was jede Seite gleich macht: ihre Texte schicken und sagen, welche Seite die Oberfläche zeigt.</summary>
internal static class SeitenHilfe
{
    public static NachrichtenArt TexteArt { get; } = new("texte",
        "Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche",
        new Angabe("sprache", Typ.Text, "Kürzel der Sprache, en oder de"),
        new Angabe("texte", Typ.Objekt, "Schlüssel und Text, die der Seite und die allgemeinen"));

    public static NachrichtenArt ZeigeArt { get; } = new("zeige",
        "Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt)",
        new Angabe("seite", Typ.Text, "Name der Seite"),
        new Angabe("ueber", Typ.Wahrheit, "ja, wenn sie über der Seite darunter liegt, wie das Menü"));

    public const string ReliefText = "Reliefkarte eines Abenteuers, leer beim Klettern: bild (Kennung für die Seite relief), breite und hoehe der Fläche, linie, gegangen (Punkte), orte (je x, y, name, seite (rechts, links, oben, unten, leer ohne Namen) und art), hier und tagesziel (x und y oder leer), massstab (breite und text), nah und kann_nah";

    /// <summary>Eine Zeile mit zwei Pfeilen. Gleich auf allen Seiten, auf denen man etwas durchklickt.</summary>
    public const string ZeilenText = "Zeilen mit zwei Pfeilen, je Zeile id, name (fertiger Text), wert (fertiger Text) und frei (nein, wenn es nur einen Wert gibt). Bei vielen Werten dazu liste (alle, fertige Texte) und stelle (welcher gilt, minus 1 wenn keiner)";

    /// <summary>Ab hier ist eine Richtung keine Richtung, sondern die Stelle in der aufgeklappten Liste.</summary>
    public const int Stelle = 1000;

    public static Angabe[] ZeileAendern { get; } =
    {
        new("zeile", Typ.Text, "id der Zeile"),
        new("richtung", Typ.Zahl, "minus 1 für den Pfeil links, 1 für den Pfeil rechts"),
    };

    public static Angabe[] ZeileWaehlen { get; } = { new("zeile", Typ.Text, "id der Zeile"), new("nr", Typ.Zahl, "Stelle in der Liste, ab 0") };

    public static void SendeTexte(Spielkern kern, Bruecke bruecke, string seite) =>
        bruecke.Senden(seite, "texte", new JsonObject
        {
            ["sprache"] = kern.Texte.Sprache,
            ["texte"] = kern.Texte.FuerSeite(seite),
        });
}

/// <summary>
/// Eine Seite, die der Kern mit fertigen Werten füllt. Sie liefert texte, werte und zeige. Jede Auswahl ändert etwas im Kern,
/// danach kommen die Werte neu oder die nächste Seite wird gezeigt.
/// </summary>
public abstract class WerteSeite : Seite
{
    private readonly Dictionary<string, Func<JsonObject, string?>> _tun = new();
    private readonly List<NachrichtenArt> _auswahlen = new();

    protected Spielkern Kern { get; }
    protected ISeitenwerte W => Kern.Werte;

    protected WerteSeite(Spielkern kern, string name, string text, params Angabe[] angaben)
    {
        Kern = kern;
        Name = name;
        Liefert = new[] { SeitenHilfe.TexteArt, SeitenHilfe.ZeigeArt, new NachrichtenArt("werte", text, angaben) };
        Auswahl("start_fragen", "Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte)", _ => null);
    }

    public override string Name { get; }
    public override IReadOnlyList<NachrichtenArt> Liefert { get; }
    public override IReadOnlyList<NachrichtenArt> Auswahlen => _auswahlen;

    /// <summary>Die fertigen Werte, genau mit den Angaben der Liste.</summary>
    protected abstract JsonObject Werte();
    /// <summary>Steht auf der Seite gerade etwas? Ein Fenster, zu dem es nichts mehr gibt, geht nach dem Laden nicht wieder auf.</summary>
    internal bool Zeigbar() { try { Werte(); return true; } catch (Exception e) when (e is not OutOfMemoryException) { return false; } }

    /// <summary>Meldet eine Auswahl an. <paramref name="tun"/> gibt die Seite zurück, die danach gezeigt wird, oder nichts, dann kommen die Werte dieser Seite neu.</summary>
    protected void Auswahl(string art, string text, Func<JsonObject, string?> tun, params Angabe[] angaben)
    {
        _auswahlen.Add(new NachrichtenArt(art, text, angaben));
        _tun[art] = tun;
    }

    /// <summary>Eine Auswahl, mit der auf der Tour etwas entschieden ist oder Zeit vergeht. Danach speichert das Spiel, wenn der Tod endgültig ist (P325), und zwar erst, wenn die Antwort schon unterwegs ist.</summary>
    protected void Entscheidung(string art, string text, Func<JsonObject, string?> tun, params Angabe[] angaben)
    {
        Auswahl(art, text, tun, angaben);
        _entscheidungen.Add(art);
    }
    private readonly HashSet<string> _entscheidungen = new();

    /// <summary>Zeichen oben rechts, gibt es auf allen Seiten außer dem Start (P325).</summary>
    protected void MitMenue() => Auswahl("menue", "Das Zeichen oben rechts (Antwort zeige mit dem Menü)", _ => Seitennamen.Menue);

    internal override void NachFehler(Bruecke bruecke) => bruecke.Senden(Name, "werte", Werte());

    public override void BeiAuswahl(string art, JsonObject daten, Bruecke bruecke)
    {
        // Vor der Tour steht alles Gewählte an einer Stelle. Geht ein Klick schief, gilt die alte Wahl weiter
        if (!W.TourLaeuft && art != "start_fragen") { var vorher = W.Gewaehltes(); try { Fuehre(art, daten, bruecke); } catch (Exception e) when (e is not OutOfMemoryException) { W.Zurueck(vorher); throw; } } else Fuehre(art, daten, bruecke);
    }

    private void Fuehre(string art, JsonObject daten, Bruecke bruecke)
    {
        var welt = Kern.Karrierewelt; long bisher = welt?.Verteiler.Schritte ?? 0; string? weiter = W.Freigabe(Name, art) ? Kern.InEinemZug(() => _tun[art](daten)) : null; bool nach = Kern.NachDemKlick;
        // In der Karriere zählt jeder Klick, nach dem in der Welt etwas anders ist, sonst lebt nach einem harten Ende wieder, wer schon tot war (WM-FUNDE, S F1)
        bool geaendert = art != "start_fragen" && !ReferenceEquals(welt, null) && (!ReferenceEquals(welt, Kern.Karrierewelt) ? art != "laden" : welt.Verteiler.Schritte != bisher); string? dazu = art == "start_fragen" ? null : Kern.InEinemZug(W.KarriereSchritt); bool speichern = nach | Kern.NachDemKlick | geaendert | _entscheidungen.Contains(art);
        if (weiter is null)
        {
            if (art == "start_fragen")
            {
                Kern.Ablauf.Gezeigt(Name);   // was zu sehen ist, sagt die Oberfläche, auch wenn sie neu geladen wurde
                SeitenHilfe.SendeTexte(Kern, bruecke, Name);
            }
            Kern.Lehrseite?.Schicke(bruecke, Name);
            bruecke.Senden(Name, "werte", Werte());
            if (art != "start_fragen") NachWerten(bruecke);
        }
        else if (weiter.Length > 0)
        {
            string? offen = art == "laden" ? Kern.Ablauf.Offen : null;       // eine Frage, die beim Speichern offen war
            Zeige(weiter);
            if (offen is not null) Zeige(offen);
        }
        // In der Karriere kann die Welt etwas wollen, während man am Berg ist (WM-SEITEN)
        if (dazu is not null && dazu != weiter && !(dazu == Kern.Ablauf.Offen)) Zeige(dazu);
        if (speichern) Kern.NachEntscheidung();

        void Zeige(string seite)
        {
            Kern.Ablauf.Gezeigt(seite);
            bruecke.Senden(Name, "zeige", new JsonObject { ["seite"] = seite, ["ueber"] = Seitennamen.Ueber.Contains(seite) });
        }
    }

    /// <summary>Was nach einer Auswahl außer den Werten noch neu ist, auf den Seiten mit 3D-Ansicht das, was über dem Berg liegt.</summary>
    protected virtual void NachWerten(Bruecke bruecke) { }

    /// <summary>Die Werte noch einmal, wenn sie sich ohne einen Klick auf dieser Seite geändert haben, zum Beispiel weil die Karte jetzt geladen ist.</summary>
    internal void SchickeWerte(Bruecke bruecke) { Kern.Lehrseite?.Schicke(bruecke, Name); bruecke.Senden(Name, "werte", Werte()); }

    /// <summary>Rückgabe für <see cref="Auswahl"/>: nichts schicken (zum Beispiel beim Beenden).</summary>
    protected const string Nichts = "";

    protected static string Text(JsonObject d, string name) => d[name]!.GetValue<string>();
    protected static int Zahl(JsonObject d, string name) => (int)d[name]!.GetValue<double>();
}

/// <summary>Welche Seite gerade zu sehen ist. Eine Seite, die darüber liegt, ändert die Seite darunter nicht.</summary>
public sealed class Ablauf
{
    public string Seite { get; private set; } = Seitennamen.Start;
    /// <summary>Wie oft die Seite darunter gewechselt hat. Daran merkt eine Seite, dass man weg war.</summary>
    public int Wechsel { get; private set; }
    /// <summary>Die Seite, zu der die Einstellungen zurückführen.</summary>
    public string VorDenEinstellungen { get; private set; } = Seitennamen.Start;

    public void Gezeigt(string seite)
    {
        if (seite == Seitennamen.Rueckfrage) return;                         // danach geht es genau da weiter, wo man war
        Offen = Seitennamen.Ueber.Contains(seite) && seite is not (Seitennamen.Menue or Seitennamen.Staende) ? seite : null;
        if (Seitennamen.Ueber.Contains(seite)) return;
        if (seite == Seitennamen.Einstellungen && Seite != Seitennamen.Einstellungen) VorDenEinstellungen = Seite;
        if (seite != Seite) Wechsel++;
        Seite = seite;
    }

    /// <summary>Wo man im Spiel ist. Die Einstellungen gehören nicht dazu, sonst käme man nach dem Laden nicht mehr in die Tour zurück.</summary>
    public string OhneEinstellungen => Seite == Seitennamen.Einstellungen ? VorDenEinstellungen : Seite;

    /// <summary>Ein Spielstand ist geladen, was vorher zu sehen war, gilt nicht mehr.</summary>
    public void Geladen(string seite, string? offen = null)
    {
        Seite = VorDenEinstellungen = seite;
        Offen = offen;
    }

    /// <summary>Das Fenster, das gerade über der Seite liegt, etwa eine Frage, die auf eine Antwort wartet. Es kommt mit in den Spielstand.</summary>
    public string? Offen { get; private set; }
}
