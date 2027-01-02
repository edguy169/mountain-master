using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;

namespace MountainMaster.Kern.Karriere.Geld;

/// <summary>Ein eigenes Stück Ausrüstung.</summary>
internal sealed class Stueck
{
    public string Teil = "", Modell = "";
    public Geraetezustand Zustand;
    public int Gekauft, Bezahlt;
    /// <summary>Aus dem Expeditionstopf, vom Staat oder von einer Firma. Behalten darf man es, verkaufen nicht (P142).</summary>
    public bool Geschenkt;
    /// <summary>Gebraucht gekauft, gilt wie zu alt (P141).</summary>
    public bool Gebraucht;
    /// <summary>Ein Seil, von dem ein Stück fehlt (P125).</summary>
    public bool Halb;
    /// <summary>Der Ort, an dem es eingelagert ist, leer, wenn es bei ihm ist (Merkliste 58).</summary>
    public string Ort = "";
}

internal sealed partial class Geldstand
{
    public List<Stueck> Sachen = new();
    /// <summary>Bilder und Bücher vom Berg, als Ziel und Seite. Ohne Seite ist es ein Buch.</summary>
    public SortedSet<string> Bilder = new(StringComparer.Ordinal);
    /// <summary>Für diese Fahrt hat jemand schon gesagt, wie die Sachen zurückkamen.</summary>
    public int ZurueckVon;

    internal void SchreibeSachen(JsonObject o) => SchreibeAusruestung(o);
    internal void LiesSachen(JsonObject o) => LiesAusruestung(o);

    partial void SchreibeAusruestung(JsonObject o)
    {
        if (Sachen.Count > 0) o["hat"] = new JsonArray(Sachen.SelectMany(s => new JsonNode?[] { s.Modell, (int)s.Zustand + (s.Geschenkt ? 4 : 0) + (s.Gebraucht ? 8 : 0) + (s.Halb ? 16 : 0), s.Gekauft, s.Bezahlt }).ToArray());
        if (Sachen.Any(s => s.Ort.Length > 0)) o["hat_wo"] = new JsonArray(Sachen.Select((s, i) => (s, i)).Where(x => x.s.Ort.Length > 0).SelectMany(x => new JsonNode?[] { x.i, x.s.Ort }).ToArray());
        if (Bilder.Count > 0) o["bilder"] = new JsonArray(Bilder.Select(b => (JsonNode?)b).ToArray());
        if (ZurueckVon != 0) o["zurueck"] = ZurueckVon;
    }

    partial void LiesAusruestung(JsonObject o)
    {
        if (o["hat"] is JsonArray a)
            for (int i = 0; i < a.Count; i += 4)
            {
                int z = a[i + 1]!.GetValue<int>();
                Sachen.Add(new Stueck { Modell = a[i]!.GetValue<string>(), Zustand = (Geraetezustand)(z & 3), Geschenkt = (z & 4) != 0, Gebraucht = (z & 8) != 0, Halb = (z & 16) != 0, Gekauft = a[i + 2]!.GetValue<int>(), Bezahlt = a[i + 3]!.GetValue<int>() });
            }
        int vorher = Sachen.Count - (o["hat"]?.AsArray().Count ?? 0) / 4; foreach (var x in (o["hat_wo"]?.AsArray() ?? new JsonArray()).Chunk(2)) Sachen[vorher + x[0]!.GetValue<int>()].Ort = x[1]!.GetValue<string>();
        foreach (var b in o["bilder"]?.AsArray() ?? new JsonArray()) Bilder.Add(b!.GetValue<string>());
        ZurueckVon = o["zurueck"]?.GetValue<int>() ?? 0;
    }
}
