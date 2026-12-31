// RED5-D, P8-F28: Kostet derselbe Aufwand mehr, wenn die Figur an dem Tag schon einmal erschoepft war?
using System;
using System.Linq;
using System.Reflection;
var t = Assembly.Load("MountainMaster.Tests");
const BindingFlags A = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
var h = t.GetType("MountainMaster.Kern.Tests.Koerper.KoerperHilfe") ?? t.GetTypes().First(x => x.Name == "KoerperHilfe");
var regeln = h.GetProperty("Regeln", A).GetValue(null);
var mensch = h.GetMethod("Mensch", A);
var werte = mensch.GetParameters().Select(p => p.ParameterType == typeof(string[]) ? (object)Array.Empty<string>() : p.HasDefaultValue ? p.DefaultValue : null).ToArray();
var k = mensch.Invoke(null, werte);
var kt = regeln.GetType().Assembly.GetType("MountainMaster.Kern.Koerper");
var nimm = regeln.GetType().GetMethod("Nimm", A);
foreach (bool war in new[] { false, true })
{
    var koerper = Activator.CreateInstance(kt, k, regeln);
    kt.GetProperty("WarErschoepft", A).SetValue(koerper, war);
    nimm.Invoke(regeln, new object[] { koerper, 10.0, null });
    Console.WriteLine($"schon erschoepft gewesen {war}: Energie 100 -> {kt.GetProperty("Energie", A).GetValue(koerper)}");
}
