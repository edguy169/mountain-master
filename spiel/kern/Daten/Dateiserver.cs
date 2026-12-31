using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace MountainMaster.Kern;

/// <summary>
/// Reicht der Oberfläche die Dateien des Spiels, nur auf diesem Rechner (127.0.0.1) und nur zum Lesen. Das Fenster nimmt ihn statt der Ordnerfreigabe von WebView2,
/// denn so lädt es genau auf dem Weg, den auch die Proben der Oberfläche gehen. Ein Schlüssel in der Adresse sorgt dafür, dass kein anderes Programm mitliest.
/// </summary>
public sealed class Dateiserver : IDisposable
{
    private readonly TcpListener _ohr = new(IPAddress.Loopback, 0);
    private readonly CancellationTokenSource _ende = new();
    private readonly string _wurzel; private readonly string? _karten;

    /// <summary>Datei, die nicht da ist oder nicht gelesen werden kann. Kommt von einem anderen Faden.</summary>
    public event Action<string>? Fehlt;
    public string Schluessel { get; } = Guid.NewGuid().ToString("N");
    public int Port { get; }
    /// <summary>Adresse des Hauptordners, mit Schrägstrich am Ende.</summary>
    public string Adresse => $"http://127.0.0.1:{Port}/{Schluessel}/";

    /// <param name="karten">Das Kartenprojekt daneben, erreichbar unter karten/.</param>
    public Dateiserver(string wurzel, string? karten)
    {
        _wurzel = Path.GetFullPath(wurzel); _karten = karten is null ? null : Path.GetFullPath(karten); _ohr.Start(256); Port = ((IPEndPoint)_ohr.LocalEndpoint).Port; _ = Task.Run(Hoere);
    }
    public void Dispose() { _ende.Cancel(); _ohr.Stop(); }

    private async Task Hoere()
    {
        while (!_ende.IsCancellationRequested)
        {
            TcpClient c; try { c = await _ohr.AcceptTcpClientAsync(_ende.Token).ConfigureAwait(false); } catch (Exception) when (_ende.IsCancellationRequested) { return; } catch (SocketException) { continue; }
            _ = Task.Run(() => Bediene(c));
        }
    }

    // Eine Verbindung bleibt offen, solange der Browser über sie fragt
    private async Task Bediene(TcpClient c)
    {
        using (c)
            try
            {
                c.NoDelay = true; var s = c.GetStream(); var puffer = new byte[16384]; int voll = 0;
                while (true)
                {
                    int ende; while ((ende = puffer.AsSpan(0, voll).IndexOf("\r\n\r\n"u8)) < 0) { if (voll == puffer.Length) return; int n = await s.ReadAsync(puffer.AsMemory(voll), _ende.Token).ConfigureAwait(false); if (n == 0) return; voll += n; }
                    string kopf = Encoding.ASCII.GetString(puffer, 0, ende); voll -= ende + 4; Buffer.BlockCopy(puffer, ende + 4, puffer, 0, voll);
                    var teile = kopf.Split("\r\n", 2)[0].Split(' '); if (teile.Length < 2) return; await Antworte(s, teile[0], teile[1]).ConfigureAwait(false);
                }
            }
            catch (Exception e) when (e is IOException or SocketException or OperationCanceledException or ObjectDisposedException) { }      // der Browser hat aufgelegt
    }

    private async Task Antworte(NetworkStream s, string art, string adresse)
    {
        if (art is not ("GET" or "HEAD")) { await Kopf(s, "405 Method Not Allowed", "text/plain", 0).ConfigureAwait(false); return; }
        FileStream? d = null; string? pfad = Finde(adresse);
        try { if (pfad is not null) d = Dateizugriff.OeffneZumLesen(pfad); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { Fehlt?.Invoke($"{adresse}, {e.GetType().Name}"); }
        if (d is null) { if (pfad is null) Fehlt?.Invoke(adresse); await Kopf(s, "404 Not Found", "text/plain", 0).ConfigureAwait(false); return; }
        await using (d) { await Kopf(s, "200 OK", Sorte(pfad!), d.Length).ConfigureAwait(false); if (art == "GET") await d.CopyToAsync(s, 1 << 17, _ende.Token).ConfigureAwait(false); }
    }

    private Task Kopf(NetworkStream s, string stand, string sorte, long laenge) =>
        s.WriteAsync(Encoding.ASCII.GetBytes(string.Create(CultureInfo.InvariantCulture, $"HTTP/1.1 {stand}\r\nContent-Type: {sorte}\r\nContent-Length: {laenge}\r\nCache-Control: no-store\r\nX-Content-Type-Options: nosniff\r\n\r\n")), _ende.Token).AsTask();

    /// <summary>Die Datei zu einer Adresse. Nichts, wenn der Schlüssel fehlt, sie aus dem Ordner hinausführt oder es sie nicht gibt.</summary>
    private string? Finde(string adresse)
    {
        int frage = adresse.IndexOf('?'); string p = Uri.UnescapeDataString(frage < 0 ? adresse : adresse[..frage]); if (!p.StartsWith("/" + Schluessel + "/", StringComparison.Ordinal)) return null; p = p[(Schluessel.Length + 2)..];
        string ordner = _wurzel; if (p.StartsWith("karten/", StringComparison.Ordinal)) { if (_karten is null) return null; ordner = _karten; p = p[7..]; }
        if (p.Contains(':') || p.Contains('\0')) return null; string voll = Path.GetFullPath(Path.Combine(ordner, p.TrimStart('/', '\\'))); return voll.StartsWith(ordner.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar, StringComparison.Ordinal) && File.Exists(voll) ? voll : null;
    }

    private static string Sorte(string pfad) => Path.GetExtension(pfad).ToLowerInvariant() switch
    {
        ".html" => "text/html; charset=utf-8", ".js" or ".mjs" => "text/javascript; charset=utf-8", ".css" => "text/css; charset=utf-8", ".json" => "application/json; charset=utf-8", ".svg" => "image/svg+xml", ".png" => "image/png",
        ".jpg" or ".jpeg" => "image/jpeg", ".woff2" => "font/woff2", ".woff" => "font/woff", ".ttf" => "font/ttf", _ => "application/octet-stream"
    };
}
