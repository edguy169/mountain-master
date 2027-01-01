using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Seiten;

namespace Red5F;

/// <summary>Nachstellen mit echten Knöpfen.</summary>
public static class Nach
{
    static Testspieler _s = null!; static string _seite = "start"; static JsonObject _w = new(); static string _ordner = "";
    static void Start(long saat = 7) { _ordner = Path.Combine(Path.GetTempPath(), "mm_nach_" + Guid.NewGuid().ToString("N")[..8]); _s = new Testspieler(_ordner, saat); _seite = "start"; }
    static void Neustart(long saat = 99) { _s.Dispose(); _s = new Testspieler(_ordner, saat); _seite = "start"; }
    static void K(string art, params (string, JsonNode)[] d)
    {
        var o = new JsonObject(); foreach (var (k, v) in d) o[k] = v; var a = _s.Sende(_seite, art, o);
        var z = _s.Antworten.Where(x => x["art"]!.GetValue<string>() == "zeige").Select(x => x["daten"]!.AsObject()).ToList();
        if (z.Count > 0) { _seite = z[^1]["seite"]!.GetValue<string>(); _w = _s.Werte(_seite); } else if (a.Count > 0) _w = a;
        Console.WriteLine($"  {art} {(o.Count > 0 ? o.ToJsonString() : "")} -> {_seite}");
    }
    static string Kurz(string t, int n = 250) => t.Length > n ? t[..n] : t;
    static void Zeig(string was) => Console.WriteLine($"[{was}] {_seite}: {Kurz(_w.ToJsonString())}");

    static void Dateien() { foreach (var f in Directory.GetFiles(_ordner, "*", SearchOption.AllDirectories)) Console.WriteLine($"  Datei {Path.GetRelativePath(_ordner, f)} {new FileInfo(f).Length}"); }
    public static void Lauf(string was)
    {
        switch (was)
        {
            case "anlegen":
                for (int schritt = 0; schritt < 4; schritt++)
                {
                    Console.WriteLine($"--- Speichern beim Anlegen, Schritt {schritt + 1}");
                    Start(); K("karriere"); K("kindheit");
                    for (int i = 0; i < schritt; i++) K("weiter");
                    K("menue"); Zeig("Menü"); var von = _seite; K("speichern"); Zeig("nach Speichern");
                    foreach (var f in Directory.GetFiles(_ordner, "*", SearchOption.AllDirectories).Where(f => f.Contains("spiel", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".json") || f.EndsWith(".mm"))) Console.WriteLine("Datei " + f); Neustart(); Zeig("neu gestartet"); _w = _s.Werte(_seite); Zeig("Startseite"); K("laden"); Zeig("nach Laden");
                }
                break;
            case "ueberschreibt":
                Console.WriteLine("--- Guter Spielstand, dann beim Anlegen speichern");
                Start(); K("neue_tour"); K("weiter"); K("weiter"); K("los"); if (_seite == "frage") K("antwort", ("nr", 0)); K("menue"); K("speichern"); Zeig("Tour gespeichert");
                Neustart(); _w = _s.Werte(_seite); K("laden"); Zeig("Tour lädt"); Neustart(); _w = _s.Werte(_seite); K("karriere"); K("kindheit"); K("menue"); K("speichern"); Zeig("nach Speichern");
                Neustart(); _w = _s.Werte(_seite); K("laden"); Zeig("Laden danach");
                break;
            case "alter_stand":
                Console.WriteLine("--- Laufende Kindheit gespeichert, neue Kindheit angefangen, beim Anlegen gespeichert");
                Start(); K("karriere"); K("kindheit"); for (int i = 0; i < 4; i++) K("weiter"); Zeig("in der Kindheit"); K("menue"); K("speichern"); Zeig("gute Kindheit gespeichert");
                Dateien(); Neustart(); _w = _s.Werte(_seite); K("laden"); Zeig("lädt");
                Neustart(); _w = _s.Werte(_seite); K("karriere"); K("kindheit"); K("menue"); K("speichern"); Zeig("nach Speichern"); Dateien();
                Neustart(); _w = _s.Werte(_seite); K("laden"); Zeig("Laden danach"); Neustart(); _w = _s.Werte(_seite); K("karriere"); Zeig("Karriere");
                break;
            case "kindheit_dann_tour":
                Console.WriteLine("--- Kindheit gespeichert, danach eine Einzeltour gestartet");
                Start(); K("karriere"); K("kindheit"); for (int i = 0; i < 4; i++) K("weiter"); K("menue"); K("speichern"); Zeig("Kindheit gespeichert"); Dateien();
                Neustart(); _w = _s.Werte(_seite); K("neue_tour"); K("weiter"); K("weiter"); K("los"); if (_seite == "frage" || _seite == "rueckfrage") { Zeig("Frage"); K("antwort", ("nr", 0)); } Zeig("Tour läuft"); Dateien();
                _s.Kern.Beende(); Neustart(); _w = _s.Werte(_seite); K("karriere"); Zeig("Karriere"); K("schliessen"); Neustart(); _w = _s.Werte(_seite); K("laden"); Zeig("Laden"); Dateien();
                break;
            case "tour_anlegen":
                Console.WriteLine("--- Speichern beim Anlegen einer Figur in der Einzeltour");
                Start(); K("neue_tour"); K("weiter"); K("neu"); K("menue"); K("speichern"); Zeig("nach Speichern"); Neustart(); _w = _s.Werte(_seite); K("laden"); Zeig("nach Laden");
                break;
        }
        _s.Dispose();
    }
}
