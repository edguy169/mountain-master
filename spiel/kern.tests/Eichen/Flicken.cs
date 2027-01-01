namespace MountainMaster.Tests.Eichen;

/// <summary>
/// Die alten Flicken einzeln herausnehmen, nur zum Messen (EICHEN-O Punkt 6): <c>berge --nur nose --ohne_flicken 2,4</c>. Die Nummern stehen in FLICKEN_EICHEN.md, die Werte hier sind die von vor dem Flicken.
/// </summary>
public static class Flicken
{
    public static readonly IReadOnlyDictionary<int, string> Ohne = new Dictionary<int, string>
    {
        [1] = "gefahren.serac.karte_mal=1", [2] = "gefahren.stein.karte_mal=0.01", [3] = "gefahren.lawine.ausgeloest_je_querung=[0.00005,0.0002,0.001,0.005]", [4] = "gefahren.wechten.von_selbst_je_tag=[0.0001,0.005,0.01,0.1]",
        [5] = "gefahren.spalten.je_100_m=[0.0001,0.0003333333333333333,0.001]", [9] = "expedition.aufbauen.ausrutschen_vorsprung_hoechstens=99", [10] = "koerper.hoehe.todeszone.ueber_m=99999", [11] = "gefahren.serac.frueh_gehen_ab=0",
        [12] = "entscheiden_am_berg.nacht_im_fels.lange_wand_mal=1", [14] = "wenn_es_schiefgeht.reserve={\"waghalsig\":0.1,\"normal\":0.3,\"vorsichtig\":0.5}",
    };
    /// <param name="ohne">Nummern mit Komma, „alle“ für alle.</param>
    public static string Setze(string? setze, string? ohne)
    {
        var l = new List<string>(); if (!string.IsNullOrEmpty(ohne)) foreach (int nr in ohne == "alle" ? Ohne.Keys.ToArray() : ohne.Split(',').Select(int.Parse)) l.Add(Ohne.TryGetValue(nr, out var s) ? s : throw new ArgumentException($"Flicken {nr} lässt sich nicht herausnehmen")); if (!string.IsNullOrEmpty(setze)) l.Add(setze); return string.Join(';', l);
    }

    /// <summary>Jeder lässt sich herausnehmen: Die Stelle gibt es in den Daten, und das Spiel rechnet danach damit.</summary>
    [Pruefung]
    public static void Jeder_Flicken_laesst_sich_herausnehmen()
    {
        foreach (int nr in Ohne.Keys) { Bergmessung.Setze = Setze(null, nr.ToString()); try { using var k = Bergmessung.Haupt(); Ist.Wahr(k.Entscheidung is not null && k.Koerperregeln is not null, $"Flicken {nr}"); } finally { Bergmessung.Setze = ""; } }
    }
}
