using MountainMaster.Kern.Linien;

namespace MountainMaster.Kern.Karriere.Fern;

/// <summary>Schreibt das Blatt zu der Karte, die ein Rechenkern gerade geladen hat.</summary>
public static class Etappenblaetter
{
    /// <summary>Die Prüfzahl einer Karte auf der Platte.</summary>
    public static string Kartenstand(string ordner)
    {
        using var h = System.Security.Cryptography.IncrementalHash.CreateHash(System.Security.Cryptography.HashAlgorithmName.SHA256);
        foreach (string f in new[] { "felder.mmf", "nachbarn.mmn", "routen.json", "orte.json" }) if (File.Exists(Path.Combine(ordner, f))) h.AppendData(Dateizugriff.LiesAlles(Path.Combine(ordner, f))); return Convert.ToHexString(h.GetHashAndReset(), 0, 8);
    }

    public static Etappenblatt Baue(Spielkern k, bool mitLinien = true, Action<string>? sage = null)
    {
        var m = k.Massiv ?? throw new InvalidOperationException("Keine Karte geladen"); var g = k.Gelaende!; var regeln = new Linienregeln(k.Daten!["linien"]); Blattbauer.Grob = new Bewegung.Bewegungsregeln(k.Daten["bewegung"], k.Daten["entscheiden_am_berg"]).Etappen;
        var linien = mitLinien ? Liniensucher.Suche(k, sage) : new(); var einblicke = mitLinien ? Liniensucher.Einblicke(k, linien) : new();
        return Blattbauer.Baue(m, g, k.Lagerregeln, regeln, linien, einblicke);
    }

    /// <summary>Dasselbe mit den Linien, die schon in einem Blatt dieser Karte stehen. Gesucht wird nicht noch einmal, das dauert am längsten.</summary>
    public static Etappenblatt BaueMitLinienAus(Spielkern k, Etappenblatt alt)
    {
        var m = k.Massiv ?? throw new InvalidOperationException("Keine Karte geladen"); var g = k.Gelaende!; if (alt.Ordner != g.Ordner || alt.KartenN != g.N) throw new InvalidDataException("Das Blatt gehört zu einer anderen Fassung der Karte"); var regeln = new Linienregeln(k.Daten!["linien"]); Blattbauer.Grob = new Bewegung.Bewegungsregeln(k.Daten["bewegung"], k.Daten["entscheiden_am_berg"]).Etappen;
        var linien = alt.Linien.Select(l => new Blattbauer.Rohlinie(l.Id, l.Ziel, Array.ConvertAll(l.Felder, f => alt.AufKarte[f]), l.InDerWand, l.Von, l.Nach)).ToList(); k.BaueWelt(1963, 1); return Blattbauer.Baue(m, g, k.Lagerregeln, regeln, linien, Liniensucher.Einblicke(k, linien));
    }
}
