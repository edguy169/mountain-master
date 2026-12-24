using System.Globalization;
using System.Text;

namespace MountainMaster.Fenster;

/// <summary>
/// Das Protokoll des Fensters für spiel/windows_lauf.txt: was das Fenster getan hat, mit Zeiten und der Grenze aus P324 (grün oder ROT).
/// Es sammelt nur im Speicher und schreibt die Datei genau einmal, beim Schließen oder wenn das Spiel abstürzt
/// (<see cref="FangeAbstuerzeAb"/>). Während des Spielens fasst es keine Datei an.
/// Das ist ein Protokoll für Entwickler, kein Text im Spiel.
/// </summary>
public sealed class Protokoll
{
    /// <summary>So viele Zeilen vom Anfang und vom Ende bleiben, was dazwischen liegt, fällt weg. So wächst der Speicher nicht mit der Spieldauer.</summary>
    public const int Anfang = 1000, Ende = 4000;

    private readonly string _pfad;
    private readonly object _sperre = new();
    private readonly System.Diagnostics.Stopwatch _uhr = System.Diagnostics.Stopwatch.StartNew();
    private readonly List<string> _anfang = new();
    private readonly Queue<string> _ende = new();
    private int _weggefallen;
    private bool _geschrieben;

    public int Rot { get; private set; }
    public int Nachrichten { get; private set; }
    public double LangsterKlick { get; private set; }

    public Protokoll(string pfad) => _pfad = pfad;

    public void Zeile(string text)
    {
        string z = $"{DateTime.Now:HH:mm:ss.fff}  {text}";
        lock (_sperre)
        {
            if (_anfang.Count < Anfang) { _anfang.Add(z); return; }
            _ende.Enqueue(z);
            if (_ende.Count > Ende) { _ende.Dequeue(); _weggefallen++; }
        }
    }

    /// <summary>Eine Zeit gegen ihre Grenze, rot wenn sie drüber liegt.</summary>
    public void Zeit(string was, double sekunden, double grenze)
    {
        bool rot = sekunden > grenze;
        if (rot) Rot++;
        Zeile($"{(rot ? "ROT" : "ok ")}  {was}: {sekunden.ToString("0.000", CultureInfo.InvariantCulture)} s (Grenze {grenze.ToString("0.0", CultureInfo.InvariantCulture)} s)");
    }

    public void NachrichtVerarbeitet(double sekunden)
    {
        Nachrichten++;
        if (sekunden > LangsterKlick) LangsterKlick = sekunden;
    }

    public double SekundenSeitStart => _uhr.Elapsed.TotalSeconds;

    /// <summary>Hängt alles Gesammelte einmal an die Datei an. Jeder weitere Aufruf tut nichts.</summary>
    public void Schreibe()
    {
        lock (_sperre)
        {
            if (_geschrieben) return;
            _geschrieben = true;
            var sb = new StringBuilder();
            foreach (string z in _anfang) sb.AppendLine(z);
            if (_weggefallen > 0) sb.AppendLine($"... {_weggefallen} Zeilen weggelassen ...");
            foreach (string z in _ende) sb.AppendLine(z);
            try { File.AppendAllText(_pfad, sb.ToString(), new UTF8Encoding(false)); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* ein gesperrtes Protokoll darf das Spiel nicht anhalten */ }
        }
    }

    /// <summary>Stürzt das Spiel ab oder endet es, ohne dass das Fenster zuging, wird das Protokoll trotzdem noch geschrieben, mit dem Fehler am Ende.</summary>
    public void FangeAbstuerzeAb()
    {
        AppDomain.CurrentDomain.UnhandledException += (_, e) => Absturz(e.ExceptionObject);
        AppDomain.CurrentDomain.ProcessExit += (_, _) => Schreibe();
    }

    public void Absturz(object fehler)
    {
        Rot++;
        Zeile($"ROT  ABSTURZ nach {SekundenSeitStart:0.0} s, {fehler}");
        Schreibe();
    }
}
