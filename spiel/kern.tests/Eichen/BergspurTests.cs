namespace MountainMaster.Tests.Eichen;

/// <summary>WETTER Punkt 5: Die Messung, die eine einzelne Expedition Tag für Tag zeigt, läuft durch.</summary>
public static class BergspurTests
{
    [Pruefung]
    public static void Bergspur_zeigt_eine_Expedition_Tag_fuer_Tag()
    {
        var aus = new StringWriter(); Bergmessung.Spur("everest", 0, "", 1, aus); string t = aus.ToString(); Ist.Wahr(t.Contains(". Lager ", StringComparison.Ordinal), "mit den Tagen: " + t[..Math.Min(300, t.Length)]);
    }
}
