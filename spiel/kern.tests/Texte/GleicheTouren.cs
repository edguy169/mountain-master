using System.Security.Cryptography;
using System.Text;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Tests.Abenteuer;
using MountainMaster.Tests.Leiten;
using MountainMaster.Tests.Szenen;

namespace MountainMaster.Tests;

/// <summary>TEXTWERTE: Dieselbe Tour mit derselben Saat muss vorher und nachher gleich enden. Je Tour eine Zeile mit einer Prüfsumme über den Verlauf, die Leute und den nächsten Wurf. dotnet run -- gleich --zahl 40</summary>
public static class GleicheTouren
{
    private static string Summe(string s) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)))[..16];
    public static void Lauf(int zahl, TextWriter aus)
    {
        foreach (var t in Szenentouren.Alle.Where(t => Ort.Karte(t.Gegend) is not null)) for (int i = 0; i < zahl; i++)
        {
            bool selbst = i % 4 == 0; using var k = Szenentouren.Kern(t, 500 + i, selbst ? Spielweise.Selbst : Spielweise.Ueberspringen, 1 + i % 4, t.Stufe - i % 4, selbst); if (selbst) Szenentouren.Lauf(k); else k.Bergtour!.Laufe();
            string leute = string.Join("|", k.Bergtour!.Gruppen.SelectMany(g => g.Leute).Select(l => l.Nummer + l.Koerper.Speichern().ToJsonString())); aus.WriteLine($"{t.Name} {i} {Summe(k.Bergtour.Verlauf.Speichern().ToJsonString())} {Summe(leute)} {k.Wuerfel.Random():R}");
        }
        for (int nr = 1; nr <= zahl; nr++)
        {
            var (e, _, w) = ExpeditionTests.Baue(nr, 6 + nr % 7, nr % 3 * 10, gefahr: 1 + nr % 3, spieler: nr % 2 == 0 ? 2 : -1); for (int i = 0; i < 120 && e.Stand == Expeditionsstand.Laeuft && e.LagerFrage is null; i++) e.Tag();
            aus.WriteLine($"expedition {nr} {e.Stand} {e.TagNr} {e.Versuche} {e.Oben.Count} {Summe(string.Join("|", e.Leute.Select(l => l.Nummer + " " + l.Wo + l.Heim + l.M.Koerper.Speichern().ToJsonString())))} {w.Random():R}");
        }
        using var ab = KletterHilfe.Neu(1); if (ab.Abenteuerliste.Count >= 20) foreach (string ziel in ab.Abenteuerregeln.Alle.Select(a => a.Ziel).Where((_, i) => i % 5 == 0)) for (int nr = 1; nr <= Math.Max(1, zahl / 4); nr++) { using var k = KletterHilfe.Neu(1); aus.WriteLine($"{ziel} {nr} {Summe(System.Text.Json.JsonSerializer.Serialize(Abenteuerlauf.Lauf(k, ziel, 5 + nr % 3, nr)))} {k.Wuerfel.Random():R}"); }
    }
}
