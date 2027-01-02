using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Linien;

namespace MountainMaster.Kern.Seiten;

/// <summary>Was die 3D-Ansicht über Ort, Zeit und die eigene Figur wissen muss (S6.3). Solange es keine Karte gibt, gibt es auch keine Frage.</summary>
/// <param name="Gegend">Ordner wie in massive/index.json.</param>
/// <param name="Ziel">Kennung des Bergs, wie bei den Routen der Karte.</param>
/// <param name="Berg">Sein Name, fertig zum Zeigen.</param>
/// <param name="Wer">Nummer der eigenen Karte in <see cref="Welt.WeltAmBerg.Karte"/>.</param>
/// <param name="Name">Vorname der eigenen Figur.</param>
/// <param name="Saat">Startzahl der Welt, falls noch keine gebaut ist.</param>
public sealed record Bergfrage(string Gegend, string Ziel, string Berg, int Jahr, DateOnly Tag, int Wer, Plankopf Kopf, string Name, long Saat, Expeditionsart Art, bool Frei);

/// <summary>Jemand anderes am Berg, so weit die eigene Figur es wissen kann.</summary>
/// <param name="Feld">Wo er wirklich ist. Gezeigt wird es nur, wenn man ihn sehen kann.</param>
/// <param name="Zuletzt">Wo man zuletzt von ihm gehört hat, -1 wenn nie.</param>
/// <param name="ZuletztUhr">Wann das war.</param>
public sealed record AndererAmBerg(string Name, int Feld, int Zuletzt = -1, int ZuletztUhr = 0);

/// <summary>Verirrt (P286). Der Punkt steht dort, wo die Figur zu sein glaubt.</summary>
/// <param name="Bemerkt">Ja, sobald sie merkt, dass sie falsch ist. Dann steht an der letzten sicheren Stelle ein Fragezeichen.</param>
/// <param name="Sicher">Glied der Linie, an dem sie sich zuletzt sicher war.</param>
/// <param name="Gefunden">Ja, wenn sie wieder weiß, wo sie ist. Dann wird der Irrweg nachgezeichnet.</param>
/// <param name="Irrweg">Die Felder des Irrwegs.</param>
public sealed record Verirrung(bool Bemerkt, int Sicher, bool Gefunden, IReadOnlyList<int> Irrweg);

/// <summary>Wo die eigene Seilschaft gerade ist und wie es dort aussieht.</summary>
/// <param name="Schluessel">Gleich, solange es dieselbe Tour ist. Dann wandert der Punkt, sonst springt er.</param>
/// <param name="Linie">Die geplante Linie.</param>
/// <param name="Glied">Wo man auf ihr ist, oder zu sein glaubt.</param>
/// <param name="NaechsterPlatz">Glied des nächsten Platzes, bis dahin zeigt die Kamera die Linie.</param>
/// <param name="Abstieg">Nach der Tour der Weg hinunter, nur schwach zu sehen.</param>
/// <param name="SchlechteSicht">Nebel, Schneefall oder Sturm.</param>
public sealed record Tourort(string Schluessel, Planlinie Linie, int Glied, int NaechsterPlatz, double Stunde, bool SchlechteSicht, bool Fernglas, IReadOnlyList<AndererAmBerg> Andere, Verirrung? Verirrt = null, bool Vorbei = false, IReadOnlyList<int>? Abstieg = null);

/// <summary>Ein Lager der eigenen Expedition oder eine Last, die schon am Berg liegt.</summary>
/// <param name="Art">lager, depot (nur Lasten) oder geplant.</param>
/// <param name="Text">Was auf dem Schild steht.</param>
/// <param name="Leute">Wer von den eigenen Leuten gerade dort ist, leer wenn niemand.</param>
public sealed record Lagerplatz(int Feld, string Art, string Text, string Leute);

/// <summary>Eine Route aus der Karte oder eine selbst gezogene Linie, so wie sie im Spielstand steht.</summary>
public sealed class Planlinie
{
    /// <summary>Kennung einer Route der Karte, sonst leer.</summary>
    public string Route { get; set; } = "";
    public int[] Felder { get; set; } = Array.Empty<int>();
    /// <summary>Stellen in Felder, an denen der Kletterer eine Lücke gefüllt hat.</summary>
    public int[] Ergaenzt { get; set; } = Array.Empty<int>();
    public string Gegend { get; set; } = "";
    public string Ziel { get; set; } = "";
    /// <summary>Name der Route auf der Karte.</summary>
    public string Name { get; set; } = "";
    /// <summary>Diese Route der Karte ist es, nur geht die Linie an den Pendeln außen herum, damit alles frei geklettert ist. Sonst leer.</summary>
    public string Umgeht { get; set; } = "";
    /// <summary>Gezeichnet, aber über dieselben Felder wie diese Route (P136): Dann ist sie keine neue und heißt wie sie. Sonst leer.</summary>
    public string GleichWie { get; set; } = "";
    /// <summary>So viele Felder am Anfang sind nur der Fußweg vom Lager zum Einstieg. Sie zählen nicht zur Route.</summary>
    public int Zustieg { get; set; }
    /// <summary>So viele Felder am Anfang hat das Spiel vor die gezeichnete Linie gesetzt, auch wenn darin schon geklettert wird. Bewertet wird vorher und unterwegs nur, was danach kommt (FIX-14, Punkt 91).</summary>
    public int Davor { get; set; }
    /// <summary>Höhenmeter, damit man eigene Linien auseinanderhält.</summary>
    public double Hoehenmeter { get; set; }

    /// <summary>Andere Gipfel, über die sie geht, und ob sie gerade durch eine Wand führt. Nur beim Planen in der Karriere gemessen.</summary>
    public string[] Weitere { get; set; } = Array.Empty<string>();
    public bool Gerade { get; set; }
    /// <summary>Die schwerste Stelle im Fels und im Eis.</summary>
    public int Fels { get; set; }
    public int Eis { get; set; }

    public bool Eigene => Route.Length == 0;
}

/// <summary>Was der Spieler an Linien hat: die gewählte, die angefangene und die für später.</summary>
public sealed class Linienvorrat
{
    /// <summary>Steht nur da, wenn die Route nicht aus der Liste auf der Seite Wo und wann kommt.</summary>
    public Planlinie? Gewaehlt { get; set; }
    public Planlinie? Entwurf { get; set; }
    public List<Planlinie> Gemerkt { get; set; } = new();
}
