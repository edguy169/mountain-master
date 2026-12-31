using MountainMaster.Kern;
using MountainMaster.Kern.Karriere.Fern;

namespace MountainMaster.Tests.Eichen;

/// <summary>Zeigt, was auf den Etappenblättern steht, zum Aussuchen der Messberge.</summary>
public static class Bergliste
{
    public static void Zeige(string nur, string route, TextWriter aus)
    {
        foreach (string d in Directory.GetFiles(Path.Combine(Ort.Wurzel(), "daten", "etappen"), "*" + Blattdatei.Endung).Where(f => f.Contains(nur)).OrderBy(f => f, StringComparer.Ordinal))
        {
            var b = Blattdatei.Lies(File.ReadAllBytes(d)); aus.WriteLine($"== {Path.GetFileNameWithoutExtension(d)}: {b.Routen.Length} Routen");
            foreach (var r in b.Routen.Where(r => r.Felder.Length > 1 && (r.Id + r.Name).Contains(route, StringComparison.OrdinalIgnoreCase)).OrderByDescending(r => r.LeichtesterWeg).ThenBy(r => r.Id, StringComparer.Ordinal)) aus.WriteLine($"  {(r.LeichtesterWeg ? "*" : " ")} {r.Id} | {r.Name} | F{r.WertFels} E{r.WertEis} {r.Hoehenmeter:0} hm, {b.Hoehe(r.Felder[0]):0} bis {b.Hoehe(r.Felder[^1]):0} m, {r.Jahr}");
        }
    }
}
