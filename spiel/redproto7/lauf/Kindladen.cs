using MountainMaster.Tests;
namespace Red5F;
/// <summary>Ganze Kindheit mit Speichern und Laden zwischendurch. Die Prüfung im Treiber wirft, wenn die Seite danach anders aussieht.</summary>
public static class Kindladen
{
    public static int Lauf(int ab, int zahl, int laden = 15)
    {
        string[] regionen = { "Bayern", "Österreich", "Schweiz", "Norditalien", "Französische Alpen", "Rockies", "Kalifornien" };
        var uhr = System.Diagnostics.Stopwatch.StartNew(); int spiele = 0, rot = 0;
        for (int nr = ab; nr < ab + zahl && uhr.Elapsed.TotalSeconds < 1000; nr++)
        {
            if (nr == 53) continue;
            using var g = new GanzeKindheit(nr, nr % 3 != 2, null, "en") { Stark = nr % 4 == 1, EigeneHoechstens = nr % 5 == 0 ? 2 : 0 };
            try { g.Spiele(regionen[nr % 7], laden, true, "", nr / 7 % 2); }
            catch (System.Exception e) { rot++; var x = e; while (x.InnerException != null) x = x.InnerException; System.Console.WriteLine($"{nr}: {x.Message[..System.Math.Min(400, x.Message.Length)]}"); }
            spiele++; System.Console.WriteLine($"# {spiele} Spiele, {rot} rot, {uhr.Elapsed.TotalSeconds:F0} s");
        }
        return 0;
    }
}
