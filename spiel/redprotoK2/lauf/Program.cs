// Prüfer K2: spielt über die Knöpfe und schreibt mit, was der Spieler sieht. Ändert nichts am Spiel.
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Seiten;
using MountainMaster.Tests;

var t = new GanzeTour(int.Parse(args[0]));
string Hier() => t.Drueber ?? t.Seite;
string Kurz(JsonNode w, int n = 2600) { var o = w.DeepClone().AsObject(); o.Remove("leiste"); var s = o.ToJsonString(new System.Text.Json.JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }); s = System.Text.RegularExpressions.Regex.Replace(s, "\"gesicht\":\\{[^}]*\\}|\"(profil|karte|relief|bild|wand|umriss|toene|offen|begangen)\":(\\[[^\\]]*\\]|\\{[^}]*\\}|\"[^\"]*\")", "\"~\":0"); return s.Length > n ? s[..n] : s; }
void Zeig(string titel = null) => Console.WriteLine($"## {titel ?? Hier()}\n{Kurz(t.Werte)}");
// Befehle: art[:name=wert]*  oder  ?  (zeigen)
foreach (var b in args.Skip(1))
{
    var p = b.Split(':');
    if (p[0] == "?") { Zeig(); continue; }
    if (p[0] == "feld") { Console.WriteLine($"{p[1]} = {Kurz(new JsonObject { ["x"] = t.Werte[p[1]]?.DeepClone() }, 4000)}"); continue; }
    var d = p.Skip(1).Select(x => x.Split('=')).Select(x => (x[0], int.TryParse(x[1], out int i) ? JsonValue.Create(i) : (JsonNode)JsonValue.Create(x[1]))).ToArray();
    try { t.Klick(p[0], d); } catch (Exception e) { Console.WriteLine($"!! {b}: {e.Message.Split('\n')[0]}"); break; }
}
