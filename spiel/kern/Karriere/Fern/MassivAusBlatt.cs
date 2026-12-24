using MountainMaster.Kern.Karriere.Fern;

namespace MountainMaster.Kern;

public sealed partial class Massiv
{
    /// <summary>Eine Karte, die nur aus den Feldern eines Etappenblatts besteht (WM-E). Bilder, Wandnetze und Höhengitter hat sie nicht.</summary>
    internal static Massiv Aus(Etappenblatt b)
    {
        var m = new Massiv
        {
            Ordner = b.Ordner, Name = b.Name, Nr = b.Nr, Stueck = b.Stueck, N = b.N, Version = b.Kartenversion, Suedhalbkugel = b.Suedhalbkugel, HauptwindGrad = b.HauptwindGrad, Baumgrenze = b.Baumgrenze, Schneegrenze = b.Schneegrenze,
            Verzeichnis = b.Verzeichnis, Nachbarn = b.Nachbarn, Routen = b.Routen, Orte = b.Orte,
            SpaltenInfos = Pflichtspalten.ToDictionary(p => p.Name, p => new SpaltenInfo(p.Name, p.Typ, 0), StringComparer.Ordinal),
        };
        foreach (var (name, reihe) in b.Spalten) m._spalten[name] = reihe;
        return m;
    }
}
