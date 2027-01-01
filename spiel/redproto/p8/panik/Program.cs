// Prüfer 8: Schwere Panik. Rennt der Kletterer wirklich ungesichert los, wie der Satz sagt? (P129)
using System.Reflection;
const BindingFlags A = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
var tests = Assembly.Load("MountainMaster.Tests");
var eiger = tests.GetTypes().First(t => t.Name == "NotfalltourTests").GetMethod("Eiger", A)!;
object? Hole(object o, string n) => o.GetType().GetProperty(n, A) is { } p ? p.GetValue(o) : o.GetType().GetField(n, A)!.GetValue(o);
int faelle = 0, gerannt = 0, gestanden = 0, steil = 0;
for (int saat = 1; saat <= 20; saat++)
{
    var par = eiger.GetParameters().Select(p => p.HasDefaultValue ? p.DefaultValue : null).ToArray();
    par[0] = (long)saat; par[1] = 1;
    var lage = eiger.Invoke(null, par)!;
    dynamic tour = Hole(lage, "Tour")!; dynamic g = Hole(lage, "Gruppe")!; dynamic ich = g.Leute[0];
    var erlebe = ((object)tour).GetType().GetMethod("Erlebe", A)!;
    var was = Enum.Parse(erlebe.GetParameters()[2].ParameterType, "TodDaneben");
    bool rennt = false;
    for (int i = 0; i < 40 && !rennt; i++)
    {
        ich.Koerper.Verfassung = 5.0;
        erlebe.Invoke((object)tour, new object?[] { (object)g, (object)ich, was, 0, null });
        foreach (dynamic e in tour.Ereignisse) if (e.Kennung == "berg.panik_rennt") rennt = true;
    }
    if (!rennt) continue;
    faelle++;
    int vorher = g.Stelle; DateTime bis = ich.Gemuet.PanikBis;
    var st = g.Weg.Stellen[Math.Min(vorher, g.Weg.Stellen.Length - 1)]; if (st.Klettern) steil++;
    for (int i = 0; i < 20 && g.Jetzt < bis; i++) { if (tour.Frage != null) break; if (!tour.Schritt()) break; if (g.Jetzt < bis && g.Stelle != vorher) break; }
    if (g.Stelle == vorher) gestanden++; else gerannt++;
    Console.WriteLine($"Saat {saat}: Meldung panik_rennt, Kletterstelle {st.Klettern}, Stelle {vorher} -> {g.Stelle}, lebt {ich.Lebt}");
}
Console.WriteLine($"{faelle} Fälle, {gestanden} geblieben, {gerannt} bewegt, {steil} davon an einer Kletterstelle");
