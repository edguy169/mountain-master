using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Exfamilie(int saat)
    {
        const BindingFlags F = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        FragtSeiten.Fragt = false; var w = Welt.Neu(saat, 400); var k = w.K; int ich = w.Ich;
        var bez = Thema(k, "Beziehungen"); var leben = Feld(bez, "_leben")!; var finde = leben.GetType().GetMethods().First(m => m.Name == "Finde");
        var trenne = bez.GetType().GetMethods(F).First(m => m.Name == "Trenne" && m.GetParameters().Length == 3);
        var ang = bez.GetType().GetMethod("Angehoerige", F)!; var paar = bez.GetType().GetMethod("FindePaar", F)!;
        int n = 0, bleibt = 0, ohneKind = 0, ohneKindBleibt = 0;
        foreach (var a in k.Bestand.Lebende.Select(p => p.Nummer).ToArray())
        {
            int b = k.Beziehungen.PartnerNummer(a); if (a == ich || b == 0 || b == ich || a > b) continue;
            var l = finde.Invoke(leben, new object[] { a })!; if (Feld(l, "Stand")!.ToString() != "Verheiratet") continue;
            bool kinder = ((ICollection)Feld(l, "Kinder")!).Count > 0;
            var vor = ((int[])ang.Invoke(bez, new object[] { a })!).Contains(b);
            k.Verteiler.Schritt(() => trenne.Invoke(bez, new object?[] { a, l, null }));
            var nach = ((int[])ang.Invoke(bez, new object[] { a })!).Contains(b); var fam = (bool)Feld(paar.Invoke(bez, new object[] { a, b })!, "Familie")!;
            n++; if (nach) bleibt++; if (!kinder) { ohneKind++; if (nach) ohneKindBleibt++; }
            if (n <= 3) Console.WriteLine($"fall\t{a}/{b}\tKinder {kinder}\tvor der Trennung Angehoerige {vor}\tdanach {nach}\tFamilie-Merkmal {fam}\tPartnerNummer danach {k.Beziehungen.PartnerNummer(a)}");
        }
        Console.WriteLine($"info\t{n} Ehepaare von 1963 getrennt: Ex gilt weiter als Angehöriger bei {bleibt}; ohne Kinder {ohneKindBleibt} von {ohneKind}");
        // Gegenprobe: ein später geschlossenes Paar (ohne Familie-Merkmal) nach der Trennung
        var frei = k.Bestand.Lebende.Select(p => p.Nummer).Where(x => x != ich && k.Beziehungen.PartnerNummer(x) == 0 && k.Bestand.Alter(x) >= 18).Take(2).ToArray();
        var f0 = paar.Invoke(bez, new object[] { frei[0], frei[1] }); Console.WriteLine($"info\tGegenprobe: Fremde {frei[0]}/{frei[1]}, Familie-Merkmal {(f0 is null ? "kein Paar" : Feld(f0, "Familie"))}");
    }
}
