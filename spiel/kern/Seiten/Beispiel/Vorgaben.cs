using System.Text.Json;
using System.Text.Json.Serialization;

namespace MountainMaster.Kern.Seiten.Beispiel;

// Die Formen von beispiel.json und gesichter_beispiel.json. Beide sind ins Programm eingebaut und werden einmal beim Start gelesen.

public sealed record RouteVorgabe(string Name, int Jahr, string? Bild, string? Id);
public sealed record BergVorgabe(string Name, string Bild, List<RouteVorgabe> Routen, string? Ziel);
public sealed record GebietVorgabe(string Name, List<string> Start, List<string> Stil, List<BergVorgabe> Berge, string? Karte);
public sealed record LandVorgabe(string Name, string Liste, string Typ, List<string> Orte);
public sealed record Eintrag(string Id, string Name);
public sealed record Teilangaben(string Name, Dictionary<string, JsonElement> Angaben);
public sealed record SchwerpunktVorgabe(string Name, List<string> Oben);
public sealed record VorlageVorgabe(string Name, int Stufe);
public sealed record StartVorgabe(List<Person> Team, int Gebiet, int Berg, int Ausgangspunkt, int Jahr, int Monat, int Route, int Stil);
public sealed record PackVorgabe([property: JsonPropertyName("zu_viel_ab_kg")] double ZuVielAbKg, List<JsonElement> Erster, List<JsonElement> Zweiter, List<JsonElement> Jeder, List<JsonElement> Bleibt);

public sealed record Vorgaben(
    List<GebietVorgabe> Gebiete, int[] Jahre, List<LandVorgabe> Laender, int[] Alter, List<Eintrag> Typen, Dictionary<string, string> Frisuren, List<Eintrag> Haarfarben,
    List<Teilangaben> Baerte, List<Teilangaben> Brillen, List<Teilangaben> Kopf, List<Eintrag> Faehigkeiten, int[] Kosten, List<string> Talente, List<SchwerpunktVorgabe> Schwerpunkte,
    [property: JsonPropertyName("punkte_jung")] int[] PunkteJung, [property: JsonPropertyName("punkte_ab_20")] int[] PunkteAb20, List<VorlageVorgabe> Vorlagen, Dictionary<string, string> Eigenschaften, List<string[]> Gegensaetze,
    [property: JsonPropertyName("charakter_von_bis")] int[] CharakterVonBis, [property: JsonPropertyName("koerper_hoechstens")] int KoerperHoechstens, StartVorgabe Start, PackVorgabe Packen);

public sealed record TypVorgabe(double[] Haut, double Ton, bool Kraus);
public sealed record GesichterVorgaben(List<string> Regler, Dictionary<string, TypVorgabe> Typen, Dictionary<string, List<double[]>> Jacken, Dictionary<string, Dictionary<string, double>> Miene, Dictionary<string, List<double[]>> Gesichter);

/// <summary>Wie jemand aussieht, so wie es der Spieler durchklickt. Haar ist der Name der Frisur aus daten/gesichter.json.</summary>
public sealed class Aussehen
{
    public int Typ { get; set; }
    public int Gesicht { get; set; }
    public string Haar { get; set; } = "";
    public int Haarfarbe { get; set; } = 1;
    public int Bart { get; set; }
    public int Brille { get; set; }
    public int Kopf { get; set; }
    /// <summary>Nur bei den festen Leuten der Beispieltouren: Miene und dunkle Brille gibt es beim Erstellen nicht.</summary>
    public string Miene { get; set; } = "ruhig";
    public bool DunkleBrille { get; set; }
}

public sealed class Person
{
    public string Vorname { get; set; } = "";
    public string Nachname { get; set; } = "";
    public bool Frau { get; set; }
    public int Alter { get; set; } = 20;
    public int Land { get; set; }
    public int Ort { get; set; }
    public int Talent { get; set; } = 1;
    public int Schwerpunkt { get; set; }
    public int Punkte { get; set; } = 30;
    /// <summary>selbst, vorlage oder gewuerfelt</summary>
    public string Woher { get; set; } = "selbst";
    public int Vorlage { get; set; }
    /// <summary>Hintergrund des Bilds</summary>
    public string Farbe { get; set; } = "blau";
    public int[] F { get; set; } = { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 };
    public List<string> Eigenschaften { get; set; } = new();
    public Aussehen Aussehen { get; set; } = new();
}

public sealed class TeamStand
{
    public List<Person> Leute { get; set; } = new();
    public int Berg { get; set; }
    public int Route { get; set; }
}

public sealed class Packteil
{
    public string Name { get; set; } = "";
    public double Kg { get; set; }
}

/// <summary>Alles, was man vor der Tour gewählt hat. Steht so im Spielstand.</summary>
public sealed class Zustand
{
    public int Gebiet { get; set; }
    public int Berg { get; set; }
    public int Ausgangspunkt { get; set; }
    public int Jahr { get; set; }
    public int Monat { get; set; }
    public int Route { get; set; }
    public int Stil { get; set; }
    /// <summary>Nur wer allein geht, kann das Seil weglassen.</summary>
    public bool OhneSeil { get; set; }
    /// <summary>0 vorsichtig, 1 normal, 2 schnell (P71)</summary>
    public int Tempo { get; set; } = 1;
    /// <summary>Niemand zieht sich an einem Haken hoch (P126).</summary>
    public bool Frei { get; set; }
    /// <summary>Das Spiel speichert von selbst (P22). Ältere Spielstände kennen es nicht, dort bleibt es beim freien Speichern.</summary>
    public bool EndgueltigerTod { get; set; }
    public List<TeamStand> Teams { get; set; } = new();
    public int GezeigtesTeam { get; set; }
    public int Vorlage { get; set; } = 2;
    /// <summary>Der Kletterer, der gerade erstellt oder geändert wird. NeuNummer ist seine Stelle im Team, minus 1 für einen neuen.</summary>
    public Person? Neu { get; set; }
    public int NeuNummer { get; set; } = -1;
    public int ProfilNummer { get; set; }
    public List<List<Packteil>> Packliste { get; set; } = new();
    /// <summary>Eigene Linien und die Route, wenn sie in der 3D-Ansicht gewählt ist.</summary>
    public Linienvorrat Linien { get; set; } = new();
    /// <summary>Startzahl der Welt, aus dem Würfel abgelesen, ohne zu würfeln. 0 heißt noch keine.</summary>
    public long Weltsaat { get; set; }
}

internal static class Vorgabedatei
{
    public static readonly JsonSerializerOptions Optionen = new() { PropertyNameCaseInsensitive = true };

    public static T Lies<T>(string datei)
    {
        var asm = typeof(Vorgabedatei).Assembly;
        using var s = asm.GetManifestResourceStream(asm.GetManifestResourceNames().Single(n => n.EndsWith("." + datei, StringComparison.Ordinal)))!;
        return JsonSerializer.Deserialize<T>(s, Optionen)!;
    }
}
