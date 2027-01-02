using System.Globalization;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Seiten.Karriere;

namespace MountainMaster.Kern;

/// <summary>
/// Viele Spielstände nebeneinander (Berichtigung zu WM-G). Jeder ist entweder eine einzelne Tour oder eine Karriere. Im Speicher ist immer nur einer, beim Wechseln wird der alte vorher gespeichert.
/// Eine Tour innerhalb der Karriere gehört zur Karriere und steht in ihrem Spielstand.
/// </summary>
public sealed partial class Spielkern
{
    /// <summary>Was gerade gespielt wird.</summary>
    public Spielart Art => Karrierewelt is null ? Spielart.Tour : Spielart.Karriere;
    /// <summary>Unter dieser Kennung wird gespeichert, auch von selbst.</summary>
    public string Standkennung { get; private set; } = SpielstandDatei.Erste;
    /// <summary>Die Datei zu dieser Kennung. Ohne Ordner (Prüfungen) gibt es keine.</summary>
    public string? Standpfad => _einstellungenOrdner is null ? null : SpielstandDatei.Pfad(_einstellungenOrdner, Standkennung);

    /// <summary>Alle Spielstände für die Liste, der zuletzt gespeicherte zuerst, jeder mit seiner Art.</summary>
    public IReadOnlyList<Standkopf> Spielstaende => _einstellungenOrdner is null ? Array.Empty<Standkopf>() : SpielstandDatei.Liste(_einstellungenOrdner).Where(k => k.Angaben is not { Leer: true }).ToArray();

    /// <summary>
    /// Eine neue Tour oder eine neue Karriere im Menü. Was gerade läuft, wird gespeichert und aus dem Speicher genommen, danach ist das Spiel leer und hat eine neue Kennung.
    /// Eine Tour stellt man dann wie immer zusammen, für eine Karriere legt man die eigene Figur an und ruft <see cref="BeginneKarriere"/>.
    /// </summary>
    /// <returns>Nein, wenn das Speichern nicht ging. Dann läuft alles weiter wie vorher, und der Grund steht in <see cref="SpielstandProblem"/>.</returns>
    public bool NeuerSpielstand()
    {
        SpielstandProblem = null;
        if (!SichereVorDemWechsel()) return false;
        string neu = SpielstandDatei.NeueKennung(_einstellungenOrdner); if (neu == Standkennung) neu = (int.Parse(neu, CultureInfo.InvariantCulture) + 1).ToString(CultureInfo.InvariantCulture);      // der alte hat noch keine Datei
        Uebernehme(Spielstand.Von(new Zufall(NeueStartzahl())));
        Gewechselt(neu);
        return true;
    }

    /// <summary>
    /// Single climb oder New career im Menü: Was noch läuft, wird gespeichert, und das Neue bekommt seinen eigenen Spielstand, sobald unter der alten Kennung schon etwas liegt. So überschreibt nie etwas Neues etwas Altes.
    /// Nach einer beendeten Tour bleibt im Speicher, was <see cref="ISeitenwerte.NeueTour"/> übernimmt, deshalb räumt nur eine Karriere ganz.
    /// </summary>
    internal bool NeuesSpiel()
    {
        if (Karrierewelt is not null) return NeuerSpielstand(); SpielstandProblem = null; if (Standpfad is null) return true;
        if ((Werte.TourLaeuft || Kindheit is not null) && !SpeichereStand()) return false; Gewechselt(Spielstaende.Any(k => k.Kennung == Standkennung) ? SpielstandDatei.NeueKennung(_einstellungenOrdner) : Standkennung); return true;
    }

    /// <summary>
    /// Lädt einen Spielstand aus der Liste und öffnet damit den passenden Modus. Ist es ein anderer als der laufende, wird der laufende vorher gespeichert.
    /// Den laufenden noch einmal zu laden ist das freie Laden, das gibt es mit endgültigem Tod nicht (P22).
    /// </summary>
    public bool LadeStand(string kennung)
    {
        SpielstandProblem = null;
        if (_einstellungenOrdner is null || Spielstaende.All(k => k.Kennung != kennung)) return false;
        if (kennung == Standkennung ? LaeuftVonSelbst : !SichereVorDemWechsel()) return false;
        try { Uebernehme(Lies(SpielstandDatei.Pfad(_einstellungenOrdner, kennung))); }
        catch (SpielstandException e) { SpielstandProblem = e.Text; return false; }
        Gewechselt(kennung);
        return true;
    }

    /// <summary>Er spielt gerade mit endgültigem Tod. Vom Hauptmenü aus darf er wieder hinein, dort steht ja genau der letzte Stand.</summary>
    internal bool LaeuftVonSelbst => SpeichertVonSelbst && Ablauf.Seite != Seiten.Seitennamen.Start;

    /// <summary>Speichert den laufenden Spielstand unter seiner eigenen Kennung.</summary>
    public bool SpeichereStand() => Speichere(mitKoepfen: false);

    /// <summary>Name, Berg und Tag, so heißt die Datei im Ordner (SPIELTEST-2, Punkt 37).</summary>
    private string Standtitel(Spielstand s)
    {
        string name = s.Angaben?.Name ?? "", ort = ""; if (Karrierewelt is null) { var (n, o) = Werte.Standtitel; if (name.Length == 0) name = n; ort = o; } return string.Join(", ", new[] { name, ort, s.Angaben?.Tag ?? "" }.Where(x => x.Length > 0));
    }
    /// <summary>Der Spieler will den Ordner mit seinen Spielständen sehen. Aufmachen kann ihn nur das Fenster.</summary>
    public event Action<string>? OrdnerGewuenscht;
    public void ZeigeOrdner() { if (_einstellungenOrdner is null) return; Directory.CreateDirectory(_einstellungenOrdner); OrdnerGewuenscht?.Invoke(_einstellungenOrdner); }

    /// <summary>Kopiert einen gespeicherten Spielstand. Gibt die Kennung der Kopie, oder nichts, wenn es nicht geht. Mit endgültigem Tod geht es nie, sonst gäbe es das freie Laden doch wieder (P22).</summary>
    public string? KopiereStand(string kennung)
    {
        SpielstandProblem = null;
        if (_einstellungenOrdner is null || Spielstaende.FirstOrDefault(k => k.Kennung == kennung) is not { Lesbar: true } kopf || Endgueltig(kopf)) return null;
        string neu = SpielstandDatei.NeueKennung(_einstellungenOrdner); _beimLaden = false;
        try { SpielstandDatei.Kopiere(_einstellungenOrdner, kennung, neu); return neu; }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { SpielstandProblem = TextRef.Von("spielstand.nicht_geschrieben", ("grund", e.Message)); return null; }
    }

    /// <summary>Ältere Stände sagen es nicht vorn, dort muss man nachsehen.</summary>
    private bool Endgueltig(Standkopf kopf)
    {
        if (kopf.Angaben is { } a) return a.Endgueltig;
        try { return Wahl(SpielstandDatei.Laden(SpielstandDatei.Pfad(_einstellungenOrdner!, kopf.Kennung), nurLesen: true).Spielstand.Stand)?["EndgueltigerTod"]?.GetValue<bool>() ?? true; }
        catch (Exception e) when (e is not OutOfMemoryException) { return true; }
    }

    /// <summary>Gibt es nichts, was verloren gehen könnte, entsteht auch keine Datei.</summary>
    private bool SichereVorDemWechsel() => Standpfad is null || !(Karrierewelt is not null || Werte.TourLaeuft || _ungespeichert) || SpeichereStand();

    private void Gewechselt(string kennung)
    {
        Standkennung = kennung;
        _tourLief = Werte.TourLaeuft;
        _ungespeichert = _gemeldet = false;
    }

    // ---- Was im Spielstand über ihn selbst steht --------------------------------------------------------------------------

    private static JsonNode? Wahl(JsonObject stand) => stand["werte"]?["vorher"];

    private Standangaben Angaben(JsonObject stand)
    {
        if (Karrierewelt is { } k) return new() { Tag = Tagwort(k.Heute), Name = k.Bestand.Finde(k.Spieler)?.Name ?? "", Laeuft = true, Endgueltig = KarriereEndgueltig };
        if (Kindheit is { } kind) return new() { Name = Kartei.Finde(kind.Spieler)?.Name ?? "", Laeuft = true };      // ohne Gegend, daran erkennt man die Kindheit
        var w = Wahl(stand); int ich = stand["werte"]?["tour"]?["Ich"]?.GetValue<int>() ?? 0;
        return new()
        {
            Gebiet = w?["Gebiet"]?.GetValue<string>() ?? "", Berg = w?["Berg"]?.GetValue<string>() ?? "", Name = Kartei.Finde(ich)?.Name ?? Werte.Standtitel.Name, Laeuft = Werte.TourLaeuft, Leer = !Werte.TourLaeuft && stand["seite"]?.GetValue<string>() == Seiten.Seitennamen.Start, Endgueltig = Werte.EndgueltigerTod,
            Tag = Bergtag is { } t ? Tagwort(t) : w is null || Werte.InKindheit ? "" : string.Create(CultureInfo.InvariantCulture, $"{w["Jahr"]?.GetValue<int>():0000}-{w["Monat"]?.GetValue<int>():00}"),
        };
    }
    private static string Tagwort(DateOnly t) => t.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>Was die Datei über ihre Art sagt, muss zu dem passen, was darin steht. Ältere Stände sagen nichts und gelten als Tour.</summary>
    private static void PruefeArt(Spielstand s)
    {
        bool karriere = s.Stand[KarriereImStand] is JsonObject;
        if (s.ArtImStand is not null && karriere != (s.Art == Spielart.Karriere)) throw new SpielstandException("spielstand.ohne_teil", ("teil", KarriereImStand));
    }

    /// <summary>Nach dem Laden steht der passende Modus offen: in der Karriere eine ihrer Seiten, sonst nie eine davon.</summary>
    private void OeffneModus()
    {
        // Ein Bericht, den noch niemand gelesen hat, kommt zuerst. Erst danach weiß die Welt, wer tot ist (WM-FUNDE, S F1)
        if (Karrierewelt is not null && !Werte.TourLaeuft && Ablauf.Seite == Seiten.Seitennamen.Bericht) return;
        if (Karrierewelt is not null && !Werte.TourLaeuft && (!Karriereseitennamen.Gehoert(Ablauf.Seite) || !Karrierewelt.SpielerLebt && Ablauf.Seite == Karriereseitennamen.Zuhause)) Ablauf.Geladen(Karrierewelt.SpielerLebt ? Karriereseitennamen.Zuhause : Karriereseitennamen.Ende);
        else if (Karrierewelt is null && Karriereseitennamen.Gehoert(Ablauf.Seite)) Ablauf.Geladen(Seiten.Seitennamen.Start);
    }
}
