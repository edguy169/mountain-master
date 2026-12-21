using System.Globalization;
using System.Text;

namespace MountainMaster.Fenster;

/// <summary>
/// Schreibt spiel/windows_lauf.txt: was das Fenster getan hat, mit Zeiten und der Grenze aus P324 (grün oder ROT).
/// Das ist ein Protokoll für Entwickler, kein Text im Spiel.
/// </summary>
public sealed class Protokoll
{
    private readonly string _pfad;
    private readonly object _sperre = new();
    private readonly System.Diagnostics.Stopwatch _uhr = System.Diagnostics.Stopwatch.StartNew();

    public int Rot { get; private set; }
    public int Nachrichten { get; private set; }
    public double LangsterKlick { get; private set; }

    public Protokoll(string pfad) => _pfad = pfad;

    public void Zeile(string text)
    {
        string z = $"{DateTime.Now:HH:mm:ss.fff}  {text}";
        lock (_sperre)
        {
            try { File.AppendAllText(_pfad, z + Environment.NewLine, new UTF8Encoding(false)); }
            catch (IOException) { /* ein gesperrtes Protokoll darf das Spiel nicht anhalten */ }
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
}
