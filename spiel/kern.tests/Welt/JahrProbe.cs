using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.Welt;

/// <summary>Jedes Jahr von 1963 bis 2020: Ausrüstung, Höhenmedizin, Hochträger, bekannte Routen (S1.2).</summary>
public sealed class JahrProbe : IProbe
{
    public string Name => "jahr";
    public string Grenze => "test";
    public string PythonSkript => "spiel/kern.tests/Welt/jahr_probe.py";
    public string Referenz => "jahr_referenz.json";

    public JsonObject Lauf(bool voll)
    {
        using var daten = DatenLader.LadeDaten(Ort.Wurzel(), new LadeBericht());
        var aus = new Ausruestung(daten["ausruestung"]);
        var gegenden = new[] { Ort.Yosemite, Ort.Eiger }.Select(o => (o, Probenhilfe.Gelaende(o))).ToArray();
        var r = new JsonObject();
        for (int j = Weltjahr.Erstes; j <= Weltjahr.Letztes; j++)
        {
            var jahre = gegenden.Select(g => (g.o, G: g.Item2, J: new Weltjahr(daten, aus, g.Item2, j))).ToArray();
            var w = jahre[0].J;
            var ht = new JsonObject();
            foreach (var (region, ziel, land) in new[] { ("Himalaya", "OBJ_HIMALAYA_X", "Nepal"), ("Karakorum", "OBJ_KARAKORAM_X", "Pakistan"), ("China", "OBJ_HIMALAYA_X", "China"), ("Suedamerika", "OBJ_ANDES_X", "Peru") })
            {
                var h = w.Hochtraeger(ziel, land)!;
                if (h.Region != region) throw new PruefungFehlt("Region der Hochträger");
                ht[region] = new JsonArray(h.SehrGute, h.Spitze);
            }
            var routen = new JsonObject();
            foreach (var (o, g, k) in jahre)
            {
                string[] Mit(Routenstand s) => g.Routen.Where(x => k.Routen[x.Nr] == s).Select(x => x.Id).ToArray();
                var bek = Mit(Routenstand.Bekannt);
                routen[o] = new JsonArray(bek.Length, Probenhilfe.Liste(Mit(Routenstand.Versuch)), Probenhilfe.Liste(Mit(Routenstand.Ungeklaert).OrderBy(x => x, StringComparer.Ordinal)), bek[^1]);
            }
            r[j.ToString()] = new JsonObject
            {
                ["ausruestung"] = Probenhilfe.Liste(w.Modelle.Values.SelectMany(m => m).Select(m => m.Id).OrderBy(x => x, StringComparer.Ordinal)),
                ["medizin"] = new JsonArray(w.MittelGegenHirnoedem, w.MittelGegenLungenoedem), ["hochtraeger"] = ht, ["routen"] = routen,
            };
        }
        return r;
    }
}
