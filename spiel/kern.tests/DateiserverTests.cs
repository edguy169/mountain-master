using System.Net;
using MountainMaster.Kern;

namespace MountainMaster.Tests;

/// <summary>Der Dateiserver, über den das Fenster die Oberfläche und die Karten lädt.</summary>
public static class DateiserverTests
{
    [Pruefung]
    public static void Jede_Datei_kommt_unversehrt_an_und_nichts_ausserhalb()
    {
        string w = Path.Combine(Path.GetTempPath(), "mm_dateien_" + Guid.NewGuid().ToString("N"), "Mountain Master"), k = w + " Karten"; Directory.CreateDirectory(Path.Combine(w, "massive", "ä b")); Directory.CreateDirectory(k);
        try
        {
            var viel = new byte[3_000_017]; new Random(1).NextBytes(viel); File.WriteAllBytes(Path.Combine(w, "massive", "ä b", "g0.mmk"), viel); File.WriteAllText(Path.Combine(w, "a.js"), "1"); File.WriteAllText(Path.Combine(k, "n.json"), "{}"); File.WriteAllText(Path.Combine(Path.GetDirectoryName(w)!, "geheim.txt"), "x"); File.WriteAllText(Path.Combine(w, "leer.bin"), "");
            using var s = new Dateiserver(w, k); using var h = new HttpClient(); HttpResponseMessage Hole(string was) => h.GetAsync(new Uri(was)).Result;
            var alle = Enumerable.Range(0, 24).Select(_ => h.GetByteArrayAsync(s.Adresse + "massive/%C3%A4%20b/g0.mmk")).ToArray(); Task.WaitAll(alle); Ist.Wahr(alle.All(a => a.Result.AsSpan().SequenceEqual(viel)), "24 auf einmal, alle gleich");
            var js = Hole(s.Adresse + "spiel/../a.js?x=1"); Ist.Gleich("text/javascript", js.Content.Headers.ContentType!.MediaType!, "Sorte"); Ist.Gleich("{}", h.GetStringAsync(s.Adresse + "karten/n.json").Result, "Karten daneben"); Ist.Gleich(0, h.GetByteArrayAsync(s.Adresse + "leer.bin").Result.Length, "leere Datei");
            foreach (string b in new[] { s.Adresse + "fehlt.js", s.Adresse + "..%2Fgeheim.txt", s.Adresse + "karten/..%2Fgeheim.txt", s.Adresse + "massive", $"http://127.0.0.1:{s.Port}/a.js", $"http://127.0.0.1:{s.Port}/falsch/a.js" }) Ist.Gleich(HttpStatusCode.NotFound, Hole(b).StatusCode, b);
        }
        finally { Directory.Delete(Path.GetDirectoryName(w)!, true); }
    }
}
