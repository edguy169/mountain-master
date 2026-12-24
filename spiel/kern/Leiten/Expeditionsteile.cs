using System.Text.Json.Nodes;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Leiten;

/// <summary>Was einer an einem Tag tut (P67, P98, P119).</summary>
public enum Tagwerk : byte { Frei, Ruhen, WegVorbereiten, LastenTragen, Runde, ZumLager, Gipfelgang, Hinunter, KrankeVersorgen, Flicken, Fernglas, SeilePruefen, Trainieren, Abbauen, AufEigeneFaust }

/// <summary>Der Auftrag eines Einzelnen für heute.</summary>
/// <param name="Von">Lager, von dem es losgeht, 0 ist das Basislager.</param>
/// <param name="Nach">Lager, zu dem es geht. Nach dem letzten Lager kommt der Gipfel.</param>
/// <param name="Gruppe">Wer dieselbe Zahl hat, geht zusammen. 0 heißt allein im Lager.</param>
/// <param name="Leicht">Mit wenig Last, etwa wer oben am Weg arbeiten soll. Sonst nimmt jeder etwas mit hinauf.</param>
public readonly record struct Tagesauftrag(int Wer, Tagwerk Was, int Von, int Nach, int Gruppe = 0, bool Leicht = false);

/// <summary>Was zwischen zwei Leuten hängen bleibt. Die Werte dafür stehen in der Tabelle der Beziehungen (P130), eintragen wird sie, wer Beziehungen verwaltet.</summary>
public enum Folgeart : byte { EgoistischGehandelt, WocheMitgearbeitet, Geredet, StreitGeklaert, UnfaireAuswahl, AbspracheGebrochen, AbspracheGebrochenGutGegangen, Verschwiegen, AufEigeneFaust, SchlechtGefuehrt }
public readonly record struct Beziehungsfolge(DateOnly Tag, int Wer, int Zu, Folgeart Art);

/// <summary>Einer in der Expedition.</summary>
public sealed class Expeditionsteilnehmer
{
    public Mitglied M { get; }
    public bool Hochtraeger { get; init; }
    public bool Versprochen { get; init; }
    public Bergaufgabe Rolle { get; internal set; }
    public int Trupp { get; internal set; }
    /// <summary>0 ist das Basislager, danach die Lager von unten nach oben.</summary>
    public int Wo { get; internal set; }
    /// <summary>So viele Tage Pause hat er noch.</summary>
    public int Pause { get; internal set; }
    public int Lasten { get; internal set; }
    /// <summary>Runden zum Anpassen, die er schon hinter sich hat.</summary>
    public int Runden { get; internal set; }
    public Tagwerk Heute { get; internal set; }
    public bool WarOben { get; internal set; }
    /// <summary>Nach Hause gegangen oder im Basislager fertig mit dieser Expedition.</summary>
    public bool Heim { get; internal set; }
    /// <summary>Er macht oben nicht mehr mit, bleibt aber da.</summary>
    public bool BleibtUnten { get; internal set; }
    /// <summary>Weiß der Leiter, dass er höhenkrank ist?</summary>
    public bool Bekannt { get; internal set; }
    public double KrankGestern { get; internal set; }
    public bool Enttaeuscht { get; internal set; }
    /// <summary>Tage in Folge, an denen es oben nichts zu essen und kein Gas gab.</summary>
    public int OhneEssen { get; internal set; }
    internal int ZuletztGeredet = -99, RundeZiel = -1, RundeNaechte, Mitgearbeitet; internal bool Schwieg;
    public int Nummer => M.Nummer; public bool Da => M.Lebt && !Heim;
    public Expeditionsteilnehmer(Mitglied m) { M = m; }

    internal JsonObject Speichern(Func<Mitglied, JsonObject> mitglied) => new()
    {
        ["m"] = mitglied(M), ["ht"] = Hochtraeger, ["versprochen"] = Versprochen, ["zahlen"] = new JsonArray((int)Rolle, Trupp, Wo, Pause, Lasten, Runden, (int)Heute, ZuletztGeredet, RundeZiel, RundeNaechte, Mitgearbeitet, OhneEssen), ["krank"] = KrankGestern, ["ja"] = new JsonArray(WarOben, Heim, BleibtUnten, Bekannt, Enttaeuscht, Schwieg),
    };
    internal static Expeditionsteilnehmer Laden(JsonObject o, Func<JsonObject, Mitglied> mitglied)
    {
        var z = o["zahlen"]!.AsArray().Select(x => x!.GetValue<int>()).ToArray(); var j = o["ja"]!.AsArray().Select(x => x!.GetValue<bool>()).ToArray();
        return new(mitglied(o["m"]!.AsObject())) { Hochtraeger = o["ht"]!.GetValue<bool>(), Versprochen = o["versprochen"]!.GetValue<bool>(), Rolle = (Bergaufgabe)z[0], Trupp = z[1], Wo = z[2], Pause = z[3], Lasten = z[4], Runden = z[5], Heute = (Tagwerk)z[6], ZuletztGeredet = z[7], RundeZiel = z[8], RundeNaechte = z[9], Mitgearbeitet = z[10], OhneEssen = z[11], KrankGestern = o["krank"]!.GetValue<double>(), WarOben = j[0], Heim = j[1], BleibtUnten = j[2], Bekannt = j[3], Enttaeuscht = j[4], Schwieg = j[5] };
    }
}

/// <summary>Ein Lager der Expedition und was darin liegt.</summary>
public sealed class Expeditionslager
{
    public required int Feld { get; init; }
    public required double Hoehe { get; init; }
    /// <summary>Tage Arbeit am Weg hierher, die schon getan sind.</summary>
    public double Weg { get; internal set; }
    public bool Steht { get; internal set; }
    /// <summary>Zelte, Seile und Material in kg. Das Basislager hat, was gekauft wurde.</summary>
    public double MaterialKg { get; internal set; }
    public double Rationen { get; internal set; }
    public double Flaschen { get; internal set; }
    /// <summary>Lasten, die unterwegs hierher liegen geblieben sind.</summary>
    public double DepotKg { get; internal set; }
    /// <summary>Tage, seit jemand die Seile auf dem Weg hierher geprüft hat.</summary>
    public int SeileSeit { get; internal set; }

    internal JsonObject Speichern() => new() { ["feld"] = Feld, ["hoehe"] = Hoehe, ["steht"] = Steht, ["was"] = new JsonArray(Weg, MaterialKg, Rationen, Flaschen, DepotKg), ["seile"] = SeileSeit };
    internal static Expeditionslager Laden(JsonObject o) { var w = o["was"]!.AsArray().Select(x => x!.GetValue<double>()).ToArray(); return new() { Feld = o["feld"]!.GetValue<int>(), Hoehe = o["hoehe"]!.GetValue<double>(), Steht = o["steht"]!.GetValue<bool>(), Weg = w[0], MaterialKg = w[1], Rationen = w[2], Flaschen = w[3], DepotKg = w[4], SeileSeit = o["seile"]!.GetValue<int>() }; }
}

/// <summary>Wie eine Etappe an einem Tag aussieht, so wie es die Leute erwarten.</summary>
/// <param name="Stunden">Hinauf ohne Last für einen gewöhnlichen Kletterer.</param>
/// <param name="Chance">Dass es einen auf dem Hin- und Rückweg schwer erwischt.</param>
/// <param name="Tot">Wie viele davon es nicht überleben, 0 bis 1.</param>
/// <param name="Schwerste">Der schwerste Wert.</param>
/// <param name="Steil">Anteil der Zeit, in dem man am Fixseil klettert statt zu gehen.</param>
public readonly record struct Etappenblick(double Stunden, double StundenHinunter, double Chance, double Tot, double Schwerste, bool Eis, Bewegung.Unfallursache Ursache, double Steil = 0);

/// <summary>Was die Expedition vom Berg und vom Wetter braucht.</summary>
public interface IExpeditionsberg
{
    Phase Wetter(DateOnly tag);
    IReadOnlyList<Phase> Vorhersage(DateOnly heute, int tage, double risikoeinschaetzung);
    /// <param name="von">Lager, in dem es losgeht, 0 ist das Basislager. Vom letzten geht es zum Gipfel.</param>
    Etappenblick Etappe(int von, DateOnly tag, bool flasche);
    /// <summary>Das Wetter dort oben an diesem Tag.</summary>
    Umgebung Luft(double hoehe, DateOnly tag, double stunde);
    /// <summary>Lager, die in dieser Nacht zerstört wurden, ab 1.</summary>
    IEnumerable<int> Zerstoert(DateOnly tag, IReadOnlyList<Expeditionslager> lager, Zufall w);
    /// <summary>Der Weg zu diesem Lager ist fertig, an den steilen Stellen hängen jetzt Seile, oder sie sind gerade ausgebessert worden.</summary>
    void Vorbereitet(int lager, DateOnly tag) { }
}
