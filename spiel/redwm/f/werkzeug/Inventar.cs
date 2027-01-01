using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    const BindingFlags AlleMit = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
    static bool IstListe(Type t) => t != typeof(string) && typeof(IEnumerable).IsAssignableFrom(t) || t.Name.StartsWith("Angaben");
    static string Kurz(Type t) => t.IsGenericType ? t.Name.Split('`')[0] + "<" + string.Join(",", t.GetGenericArguments().Select(Kurz)) + ">" : t.Name;

    public static void Inventar()
    {
        var asm = typeof(Fahrt).Assembly;
        foreach (var t in asm.GetTypes().Where(t => t.Namespace?.Contains("Karriere") == true && !t.Name.Contains('<')).OrderBy(t => t.Namespace).ThenBy(t => t.Name))
        {
            if (t.IsEnum || t.IsInterface) continue;
            foreach (var f in t.GetFields(AlleMit).Where(f => !f.Name.Contains('<') && !f.IsStatic && IstListe(f.FieldType))) Console.WriteLine($"{t.Namespace!.Split('.').Last()}\t{t.Name}\tSpeicher\t{f.Name}\t{Kurz(f.FieldType)}");
            foreach (var p in t.GetProperties(AlleMit).Where(p => IstListe(p.PropertyType))) Console.WriteLine($"{t.Namespace!.Split('.').Last()}\t{t.Name}\tEigenschaft\t{p.Name}\t{Kurz(p.PropertyType)}");
            foreach (var m in t.GetMethods(AlleMit).Where(m => !m.IsSpecialName && !m.Name.Contains('<') && IstListe(m.ReturnType))) Console.WriteLine($"{t.Namespace!.Split('.').Last()}\t{t.Name}\tMethode\t{m.Name}({string.Join(",", m.GetParameters().Select(x => Kurz(x.ParameterType)))})\t{Kurz(m.ReturnType)}");
        }
    }
}
