using System.Text.RegularExpressions;
using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Tests.Entscheiden;

public static class BergereignisTests
{
    [Pruefung]
    public static void Die_Liste_ist_stimmig()
    {
        foreach (var e in Bergereignisse.Alle)
        {
            Ist.Wahr(Regex.IsMatch(e.Kennung, @"^berg\.[a-z][a-z_0-9]*$"), "Kennung wie in den Sprachdateien: " + e.Kennung);
            Ist.Wahr(e.Leute.All(l => l is "wer" or "wen"), "nur wer und wen: " + e.Kennung);
            Ist.Wahr(e.Werte.All(Bergereignisse.Lueckenwerte.ContainsKey), "bekannte Lücken: " + e.Kennung);
            Ist.Wahr(e.Anlass.Length > 0, "ein Anlass: " + e.Kennung);
        }
        Ist.Gleich(Bergereignisse.Alle.Count, Bergereignisse.Alle.Select(e => e.Kennung).Distinct().Count(), "keine doppelt");
        var g = Bergereignis.Neu("berg.sturz_gehalten", new DateOnly(1966, 7, 1), 9, 5, new[] { 1, 2 });
        Ist.Gleich("berg.sturz_gehalten", g.Kennung, "angelegt");
        Ist.Wirft<ArgumentException>(() => Bergereignis.Neu("berg.sturz_gehalten", g.Tag, 9, 5, new[] { 1 }), "fehlt einer, fällt es auf");
        Ist.Wirft<ArgumentException>(() => Bergereignis.Neu("berg.gibt_es_nicht", g.Tag, 9, 5), "unbekannte fallen auf");
    }
}
