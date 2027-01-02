using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Geld;

/// <summary>Das Expeditionsgeld eines Gebers für eine Fahrt (P142).</summary>
internal sealed class Zuschuss
{
    public string Geber = "";
    public int Betrag, Rest;
    /// <summary>Für wen er gedacht ist, 0 für das ganze Team. Ein Beitrag aus einem Vertrag gehört nur dem, der den Vertrag hat.</summary>
    public int Wer;
    /// <summary>Aus welchem Jahr der Beitrag stammt, wenn er aus einem Vertrag kommt. 0 steht für alte Spielstände, dort zählt das Jahr der Abreise.</summary>
    public int Jahr;
}

/// <summary>Die Kasse einer Fahrt: was sie kostet, wer wie viel zahlt und was von Geldgebern kommt. Es gibt sie von der Planung bis zur Rückkehr.</summary>
internal sealed class Fahrtkasse
{
    public int Nr;
    public bool Bezahlt;
    public SortedDictionary<int, (Beitragsart Art, int Betrag)> Beitrag = new();
    /// <summary>Kosten, die ein anderes Thema genauer kennt.</summary>
    public SortedDictionary<Zahlgrund, int> Genauer = new();
    /// <summary>Was jeder schon bezahlt hat, und welcher Teil davon bei einer Absage weg ist.</summary>
    public SortedDictionary<int, (int Betrag, int Weg)> Gezahlt = new();
    /// <summary>Was jeder davon aus seinen Verträgen bezahlt hat.</summary>
    public SortedDictionary<int, int> AusVertrag = new();
    /// <summary>Was jeder für eine gesparte Heimreise bekommen hat, solange diese Fahrt nicht losgeht.</summary>
    public SortedDictionary<int, int> Gespart = new();
    public List<Zuschuss> Topf = new();
    /// <summary>Kennung der Stiftung, bei der ein Antrag liegt, und die einzige, die man für diese Fahrt noch fragen darf (P252).</summary>
    public string Antrag = "", Gefragt = "";
    public Rechtestufe? Rechte;
    /// <summary>Die Geschichte ist schon vor der Tour verkauft (P294).</summary>
    public bool Verkauft;
    /// <summary>So viele Flüge mit Nachschub sind bezahlt (NACHSCHUB).</summary>
    public int? Fluege;

    public int TopfFuer(int wer) => Topf.Where(z => z.Wer == 0 || z.Wer == wer).Sum(z => z.Rest);

    /// <summary>Was aus seinen eigenen Verträgen kommt.</summary>
    public int NurFuer(int wer) => Topf.Where(z => z.Wer == wer && wer != 0).Sum(z => z.Rest);

    /// <summary>Legt etwas wieder zurück, das bezahlt war und bei einer Absage zurückkommt. Mit 0 ist es das Geld für das ganze Team.</summary>
    public void Lege(int wer, int betrag)
    {
        foreach (var z in Topf) { if (z.Wer != wer) continue; int x = Math.Min(z.Betrag - z.Rest, betrag); z.Rest += x; betrag -= x; }
    }

    /// <summary>Nimmt aus dem Topf, zuerst was nur ihm gehört. Gibt, wie viel da war.</summary>
    public int Nimm(int wer, int betrag)
    {
        int n = 0;
        foreach (var z in Topf.OrderBy(z => z.Wer == 0 ? 1 : 0))
        {
            if (z.Wer != 0 && z.Wer != wer || n >= betrag) continue;
            int x = Math.Min(z.Rest, betrag - n);
            z.Rest -= x; n += x;
        }
        return n;
    }

    public JsonObject Schreibe()
    {
        var o = new JsonObject { ["nr"] = Nr };
        if (Bezahlt) o["bezahlt"] = 1;
        if (Beitrag.Count > 0) o["beitrag"] = new JsonArray(Beitrag.SelectMany(b => new JsonNode?[] { b.Key, (int)b.Value.Art, b.Value.Betrag }).ToArray());
        if (Genauer.Count > 0) o["genauer"] = new JsonArray(Genauer.SelectMany(b => new JsonNode?[] { (int)b.Key, b.Value }).ToArray());
        if (Gezahlt.Count > 0) o["gezahlt"] = new JsonArray(Gezahlt.SelectMany(b => new JsonNode?[] { b.Key, b.Value.Betrag, b.Value.Weg }).ToArray());
        if (AusVertrag.Count > 0) o["vertraege"] = new JsonArray(AusVertrag.SelectMany(b => new JsonNode?[] { b.Key, b.Value }).ToArray());
        if (Gespart.Count > 0) o["gespart"] = new JsonArray(Gespart.SelectMany(b => new JsonNode?[] { b.Key, b.Value }).ToArray());
        if (Topf.Count > 0) o["topf"] = new JsonArray(Topf.SelectMany(z => new JsonNode?[] { z.Geber, z.Betrag, z.Rest, z.Wer }).ToArray());
        if (Topf.Any(z => z.Jahr > 0)) o["topfjahr"] = new JsonArray(Topf.Select(z => (JsonNode?)z.Jahr).ToArray());
        if (Antrag.Length > 0) o["antrag"] = Antrag;
        if (Gefragt.Length > 0) o["gefragt"] = Gefragt;
        if (Rechte is { } r) o["rechte"] = (int)r;
        if (Verkauft) o["verkauft"] = 1; if (Fluege is { } fl) o["fluege"] = fl;
        return o;
    }

    public static Fahrtkasse Lies(JsonNode n)
    {
        var o = n.AsObject();
        var k = new Fahrtkasse { Nr = o["nr"]!.GetValue<int>(), Bezahlt = o.ContainsKey("bezahlt"), Antrag = o["antrag"]?.GetValue<string>() ?? "", Gefragt = o["gefragt"]?.GetValue<string>() ?? "", Rechte = o["rechte"] is { } r ? (Rechtestufe)r.GetValue<int>() : null, Verkauft = o.ContainsKey("verkauft"), Fluege = o["fluege"]?.GetValue<int>() };
        static int Z(JsonArray a, int i) => a[i]!.GetValue<int>();
        if (o["beitrag"] is JsonArray b) for (int i = 0; i < b.Count; i += 3) k.Beitrag[Z(b, i)] = ((Beitragsart)Z(b, i + 1), Z(b, i + 2));
        if (o["genauer"] is JsonArray g) for (int i = 0; i < g.Count; i += 2) k.Genauer[(Zahlgrund)Z(g, i)] = Z(g, i + 1);
        if (o["gezahlt"] is JsonArray z) for (int i = 0; i < z.Count; i += 3) k.Gezahlt[Z(z, i)] = (Z(z, i + 1), Z(z, i + 2));
        if (o["vertraege"] is JsonArray v) for (int i = 0; i < v.Count; i += 2) k.AusVertrag[Z(v, i)] = Z(v, i + 1);
        if (o["gespart"] is JsonArray s) for (int i = 0; i < s.Count; i += 2) k.Gespart[Z(s, i)] = Z(s, i + 1);
        if (o["topf"] is JsonArray t) for (int i = 0; i < t.Count; i += 4) k.Topf.Add(new Zuschuss { Geber = t[i]!.GetValue<string>(), Betrag = Z(t, i + 1), Rest = Z(t, i + 2), Wer = Z(t, i + 3) });
        if (o["topfjahr"] is JsonArray j) for (int i = 0; i < j.Count; i++) k.Topf[i].Jahr = Z(j, i);
        return k;
    }
}
