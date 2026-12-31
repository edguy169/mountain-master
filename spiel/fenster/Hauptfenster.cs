using System.Diagnostics;
using System.Text.Json.Nodes;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using MountainMaster.Kern;

namespace MountainMaster.Fenster;

/// <summary>
/// Das Fenster. Es zeigt die Oberfläche in WebView2 und reicht Nachrichten durch: Auswahlen der Seite gehen an den Kern,
/// was der Kern schickt, geht an die Seite (P325). Eigene Regeln und eigene Texte hat das Fenster nicht.
/// </summary>
public sealed class Hauptfenster : Form
{

    private readonly Spielkern _kern;
    private readonly Protokoll _log;
    /// <summary>Der Hauptordner. Unter ihm liegen spiel/oberflaeche, ansicht und massive, die Seite holt sich die Karten selbst (S6.3).</summary>
    private readonly string _wurzel;
    private readonly string _datenOrdner;
    private readonly WebView2 _web = new() { Dock = DockStyle.Fill, DefaultBackgroundColor = Color.FromArgb(0x1D, 0x23, 0x27) };
    private readonly Stopwatch _seitenUhr = new();
    private bool _geschlossen, _anzeigeAusgefallen;
    private Dateiserver? _dateien;

    public Hauptfenster(Spielkern kern, Protokoll log, string wurzel, string datenOrdner)
    {
        _kern = kern;
        _log = log;
        _wurzel = wurzel;
        _datenOrdner = datenOrdner;
        BackColor = Color.FromArgb(0x1D, 0x23, 0x27);
        ClientSize = new Size(1280, 720);     // 16 zu 9, die Seite wird im Verhältnis gezogen (P325)
        MinimumSize = new Size(640, 360);
        StartPosition = FormStartPosition.CenterScreen;
        Controls.Add(_web);
        Shown += async (_, _) => await StarteAsync();
        FormClosing += (_, e) =>
        {
            // Beim Herunterfahren und wenn die Anzeige ausgefallen ist, kann niemand mehr eine Frage beantworten
            bool sofort = _anzeigeAusgefallen || e.CloseReason is CloseReason.WindowsShutDown or CloseReason.TaskManagerClosing;
            if (!_geschlossen && !_kern.FensterSchliesst(sofort)) { e.Cancel = true; return; }
            _geschlossen = true;
        };
        FormClosed += (_, _) => { Beende(); _dateien?.Dispose(); };
        _kern.BeendenGewuenscht += () => { if (IsHandleCreated && !IsDisposed && !_geschlossen) BeginInvoke(Close); };
        _kern.AnzeigeGeaendert += StelleAnzeigeEin;
        _kern.OrdnerGewuenscht += ZeigeOrdner;
    }

    /// <summary>Macht den Ordner mit den Spielständen im Explorer auf.</summary>
    private void ZeigeOrdner(string ordner)
    {
        if (IsHandleCreated && !IsDisposed) BeginInvoke(() =>
        {
            try { using var _ = Process.Start(new ProcessStartInfo(ordner) { UseShellExecute = true }); }
            catch (Exception e) when (e is System.ComponentModel.Win32Exception or InvalidOperationException) { _log.Zeile($"Ordner ging nicht auf, {e.Message}"); }
        });
    }

    /// <summary>Vollbild oder Fenster, wie in den Einstellungen gewählt (P325).</summary>
    private void StelleAnzeigeEin()
    {
        bool voll = _kern.Einstellungen.Anzeige == Einstellungen.AnzeigeVollbild;
        if (voll == (FormBorderStyle == FormBorderStyle.None)) return;
        WindowState = FormWindowState.Normal;   // sonst bleibt unten die Leiste von Windows stehen
        FormBorderStyle = voll ? FormBorderStyle.None : FormBorderStyle.Sizable;
        if (voll) WindowState = FormWindowState.Maximized;
        else { ClientSize = new Size(1280, 720); CenterToScreen(); }
        _log.Zeile(voll ? "Anzeige Vollbild" : "Anzeige Fenster");
    }

    private async Task StarteAsync()
    {
        try
        {
            var uhr = Stopwatch.StartNew();
            var bericht = await Task.Run(() => _kern.Starte());
            Text = _kern.Texte.Hole("allgemein.titel");
            StelleAnzeigeEin();
            _log.Zeile($"Kern gestartet, {bericht}");
            _log.Zeit("Gegend laden", bericht.Sekunden, Grenzen.GegendSekunden);
            foreach (var m in bericht.Meldungen) _log.Zeile($"{(m.Schwere == Schwere.Fehler ? "FEHLER" : "Hinweis")} {m.Datei}, {_kern.Texte.Hole(m.Text)}");
            if (!bericht.Ok) _log.Zeile("ROT  Beim Laden der Daten ist etwas schiefgegangen, die Seite zeigt es an");

            var env = await CoreWebView2Environment.CreateAsync(null, Path.Combine(_datenOrdner, "WebView2"),
                new CoreWebView2EnvironmentOptions("--ignore-gpu-blocklist --enable-unsafe-swiftshader"));      // ohne passende Grafikkarte zeichnet sonst der Browser gar kein 3D, so rechnet er es selbst
            await _web.EnsureCoreWebView2Async(env);
            var cw = _web.CoreWebView2;
            _log.Zeile($"WebView2 {cw.Environment.BrowserVersionString}");
            cw.ProcessFailed += (_, e) =>
            {
                _anzeigeAusgefallen = e.ProcessFailedKind is CoreWebView2ProcessFailedKind.BrowserProcessExited or CoreWebView2ProcessFailedKind.RenderProcessExited or CoreWebView2ProcessFailedKind.RenderProcessUnresponsive;
                _log.Zeile($"ROT  Die Anzeige (WebView2) ist ausgefallen, {e.ProcessFailedKind}, {e.Reason}");
            };
            cw.Settings.IsZoomControlEnabled = false;
            cw.Settings.IsStatusBarEnabled = false;
            cw.Settings.AreDefaultContextMenusEnabled = false;
            // Eigener Dateiserver nur für diesen Rechner statt der Ordnerfreigabe von WebView2. Unter Windows blieb damit die Karte leer (26.12.2026)
            _dateien = new Dateiserver(_wurzel, Karten.Nebenan(_wurzel));
            _dateien.Fehlt += was => { if (IsHandleCreated && !IsDisposed) BeginInvoke(() => _log.Zeile($"ROT  Datei fehlt, {was}")); };
            await HoereFehlerDerSeite(cw);
            cw.WebMessageReceived += BeiNachrichtVonSeite;
            cw.NavigationCompleted += (_, e) =>
            {
                _log.Zeile(e.IsSuccess ? "Oberfläche geladen" : $"ROT  Oberfläche nicht geladen ({e.WebErrorStatus})");
                if (e.IsSuccess) _log.Zeit("Seite aufbauen", _seitenUhr.Elapsed.TotalSeconds, Grenzen.SzeneSekunden);
            };
            _kern.Bruecke.AnOberflaeche += AnSeite;
            _seitenUhr.Restart();
            cw.Navigate(_dateien.Adresse + "spiel/oberflaeche/index.html");
            _log.Zeit("Start bis Seite angefordert", uhr.Elapsed.TotalSeconds, Grenzen.GegendSekunden + Grenzen.SzeneSekunden);
        }
        catch (WebView2RuntimeNotFoundException)
        {
            _log.Zeile("ROT  WebView2 ist nicht installiert");
            MessageBox.Show(_kern.Texte.Hole("fenster.webview2_fehlt"), _kern.Texte.Hole("allgemein.titel"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
        }
        catch (Exception e)
        {
            _log.Zeile($"ROT  Start fehlgeschlagen, {e}");
            MessageBox.Show(_kern.Texte.Hole("fenster.start_fehlgeschlagen", ("grund", e.Message)), _kern.Texte.Hole("allgemein.titel"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
        }
    }

    /// <summary>Was in der Seite schiefgeht, steht sonst nirgends: Fehler im Programm der Seite, Warnungen des Browsers und welche Grafikkarte er benutzt.</summary>
    private async Task HoereFehlerDerSeite(CoreWebView2 cw)
    {
        void Hoere(string was, Func<JsonNode, string?> text) => cw.GetDevToolsProtocolEventReceiver(was).DevToolsProtocolEventReceived += (_, e) =>
        {
            try { if (text(JsonNode.Parse(e.ParameterObjectAsJson)!) is { } t) _log.Zeile($"ROT  In der Seite, {(t.Length > 900 ? t[..900] : t)}"); } catch (Exception x) { _log.Zeile($"Meldung der Seite nicht lesbar, {x.Message}"); }
        };
        Hoere("Runtime.exceptionThrown", n => n["exceptionDetails"] is { } d ? $"{d["text"]} {d["exception"]?["description"]}" : null);
        Hoere("Runtime.consoleAPICalled", n => (string?)n["type"] is "error" or "warning" ? string.Join(" ", n["args"]!.AsArray().Select(a => (a!["description"] ?? a["value"])?.ToString())) : null);
        Hoere("Log.entryAdded", n => (string?)n["entry"]?["level"] is "error" or "warning" ? $"{n["entry"]!["text"]} {n["entry"]!["url"]}" : null);
        try { await cw.CallDevToolsProtocolMethodAsync("Runtime.enable", "{}"); await cw.CallDevToolsProtocolMethodAsync("Log.enable", "{}"); } catch (Exception x) { _log.Zeile($"Fehler der Seite werden nicht mitgeschrieben, {x.Message}"); }
        cw.NavigationCompleted += async (_, _) =>
        {
            try { _log.Zeile("Grafik " + await cw.ExecuteScriptAsync("(()=>{try{const g=document.createElement('canvas').getContext('webgl2');if(!g)return 'kein WebGL2';const e=g.getExtension('WEBGL_debug_renderer_info');const t=e?g.getParameter(e.UNMASKED_RENDERER_WEBGL):g.getParameter(g.RENDERER);g.getExtension('WEBGL_lose_context')?.loseContext();return t}catch(x){return 'Fehler '+x}})()")); } catch (Exception x) { _log.Zeile($"Grafik nicht lesbar, {x.Message}"); }
        };
    }

    // Seite an Kern: nur Auswahlen. Die Zeit bis zur Antwort des Kerns zählt als Klick (P324, 0,2 s).
    private void BeiNachrichtVonSeite(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
    {
        string json = e.WebMessageAsJson;
        var uhr = Stopwatch.StartNew();
        try { _kern.Bruecke.VonOberflaeche(json); }
        catch (Exception x) { _log.Zeile($"ROT  Der Kern hat bei einer Nachricht der Seite versagt ({x.Message})"); }
        uhr.Stop();
        _log.NachrichtVerarbeitet(uhr.Elapsed.TotalSeconds);
        if (json.StartsWith("{\"seite\":\"gesicht\",\"art\":\"gezeichnet\"", StringComparison.Ordinal)) KopfGezeichnet(json);
        if (json.StartsWith("{\"seite\":\"berg3d\",\"art\":\"da\"", StringComparison.Ordinal)) GegendGezeichnet(json);
        _log.Zeile($"Seite an Kern  {Kurz(json)}  {uhr.Elapsed.TotalMilliseconds:0.0} ms{(uhr.Elapsed.TotalSeconds > Grenzen.KlickSekunden ? "  ROT über 200 ms" : "")}");
        if (uhr.Elapsed.TotalSeconds > Grenzen.KlickSekunden) _log.Zeit("Klick", uhr.Elapsed.TotalSeconds, Grenzen.KlickSekunden);
    }

    // Ein neuer Kopf darf 0,5 s brauchen (P324).
    private void KopfGezeichnet(string json) => _log.Zeit("Kopf zeichnen", JsonNode.Parse(json)!["daten"]!["ms"]!.GetValue<double>() / 1000, Grenzen.KopfSekunden);

    // Eine Gegend ist in unter 5 s da (P324), gemessen vom Öffnen, bis die 3D-Ansicht alles gezeichnet hat.
    private void GegendGezeichnet(string json) => _log.Zeit("Gegend in 3D", JsonNode.Parse(json)!["daten"]!["ms"]!.GetValue<double>() / 1000, Grenzen.GegendSekunden);

    // Kern an Seite.
    private void AnSeite(string json)
    {
        _log.Zeile($"Kern an Seite  {Kurz(json)}");
        if (IsDisposed || _web.CoreWebView2 is null) return;
        _web.CoreWebView2.PostWebMessageAsJson(json);
    }

    private static string Kurz(string json)
    {
        try
        {
            var n = JsonNode.Parse(json)!.AsObject();
            return $"{n["seite"]}/{n["art"]}" + (json.Length > 160 ? $" ({json.Length} Zeichen)" : " " + json);
        }
        catch (Exception) { return json.Length > 160 ? json[..160] : json; }
    }

    private void Beende()
    {
        _log.Zeile($"Ende nach {_log.SekundenSeitStart:0.0} s, {_log.Nachrichten} Nachrichten von der Seite, die längste brauchte {_log.LangsterKlick * 1000:0.0} ms");
        _log.Zeile(_log.Rot == 0 ? "FENSTER ALLES IN ORDNUNG" : $"FENSTER ROT, {_log.Rot} Zeiten über der Grenze");
    }
}
