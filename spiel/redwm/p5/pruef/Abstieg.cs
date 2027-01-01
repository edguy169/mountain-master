using MountainMaster.Kern.Karriere;
namespace Pruef;

// Abstiegswege, die als Kletterroute angeboten werden.
public static class Abstieg
{
    public static void Lauf()
    {
        var k = Bau.Neu(Start.Zahl("--saat", 1), 300, "profi", false); int ich = k.Spieler;
        bool Ab(string r) => r.Contains("_ABSTIEG");
        int berge = 0, mit = 0, routen = 0, ab = 0, erste = 0, leichteste = 0; var bsp = new List<string>();
        foreach (var b in k.Regeln.Berge.Alle)
        {
            var l = k.Fern.Routen(b.Id).Where(r => r.Bekannt).ToArray(); if (l.Length == 0) continue; berge++; routen += l.Length; int n = l.Count(r => Ab(r.Id)); if (n == 0) continue; mit++; ab += n;
            var p = k.Planung.Routen(ich, b.Id); if (p.Count > 0 && Ab(p[0])) { erste++; if (bsp.Count < 12) bsp.Add($"{b.Name}: {k.Ruhm.Routenname(b.Id, p[0])} (von {l.Length} Routen, {p.Count} machbar)"); }
        }
        Console.WriteLine($"Berge mit bekannten Routen {berge}, Routen {routen}; Berge mit Abstiegsweg in der Auswahl {mit}, Abstiegswege {ab}; als erster Vorschlag {erste}");
        foreach (var s in bsp) Console.WriteLine("  " + s);
        foreach (var name in new[] { "Castleton Tower", "Matterhorn", "Fitz Roy", "El Capitan" })
        {
            var b = k.Regeln.Berge.Alle.First(x => x.Name == name); Console.WriteLine(name + " Auswahl: " + string.Join(" / ", k.Fern.Routen(b.Id).Where(r => r.Bekannt).Select(r => (Ab(r.Id) ? "[AB] " : "") + r.Name)).Replace("\n", " "));
        }
    }
}
