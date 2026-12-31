// Rechnet einzelne Werte mit den Regeln des Spiels aus und stellt sie neben die Zahl im Konzept.
// Aufruf im Ordner des Projekts: dotnet run -c Release --project spiel/red5/g/werte
using System.Text.Json;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Welt;
JsonElement L(string n) => JsonDocument.Parse(File.ReadAllText($"daten/{n}.json")).RootElement.Clone();

Console.WriteLine("Lawine selbst ausgeloest, Hang 280 m, 37 Grad, normales Tempo (Konzept 3. Kapitel, P101)");
var g = new Gefahrenregeln(L("gefahren"));
double[] soll = { 20000, 5000, 1000, 200 }, sollSelbst = { 100000, 10000, 1000, 100 };
foreach (Lawinenstufe s in Enum.GetValues<Lawinenstufe>())
{
    int i = (int)s; if (i > 3) continue;
    Console.WriteLine($"  {s}: im Spiel 1 zu {1 / g.LoestAus(s, 37, 280, false):0}, Konzept 1 zu {soll[i]:0}; von selbst je Tag im Spiel 1 zu {1 / g.VonSelbst(s):0}, Konzept 1 zu {sollSelbst[i]:0}");
}

Console.WriteLine("Wechte bricht von selbst, je Tag, grosse Wechte: fest / frisch / weich / durchgeweicht");
var wj = L("gefahren").GetProperty("wechten");
Console.WriteLine($"  im Spiel 1 zu {string.Join(" / ", wj.GetProperty("von_selbst_je_tag").EnumerateArray().Select(x => Math.Round(1 / x.GetDouble())))}; Konzept 1 zu 10000 / 200 / 100 / 10");

Console.WriteLine("Beschaedigtes Fixseil bemerken (Regel P99, im Spiel nirgends benutzt)");
var w = new Wissensregeln(L("wissen_und_wege"), L("wissen_lernen"));
foreach (int risiko in new[] { 3, 5, 8, 10 })
    Console.WriteLine($"  Risiko {risiko}: Erkennt(11 - {risiko}) = {w.Erkennt(11 - risiko):P0}, Konzept = {w.Erkennt(risiko):P0}");

Console.WriteLine("Spalte, je 100 m fuer den Vorderen (P112), Risiko: ohne / 3 / 5 / 8 / 10");
double[][] sollSpalte = { new double[] { 10000, 13000, 15000, 18000, 20000 }, new double[] { 3000, 4500, 5400, 7400, 9000 }, new double[] { 1000, 1700, 2300, 4100, 6700 } };
for (int st = 1; st <= 3; st++)
{
    var ist = new[] { 0.0, w.Erkennt(3), w.Erkennt(5), w.Erkennt(8), w.Erkennt(10) }.Select(e => Math.Round(1 / g.Spalte(st, e)));
    Console.WriteLine($"  Stufe {st}: im Spiel 1 zu {string.Join(" / ", ist)}; Konzept 1 zu {string.Join(" / ", sollSpalte[st - 1])}");
}
