namespace MountainMaster.Kern;

public sealed partial class Spielkern
{
    private (object? Daten, string Karte, int Ab) _fuehrerpflicht = (null, "", int.MaxValue);
    /// <summary>Darf man an diesem Berg in diesem Jahr nur mit einem Führer von dort hinauf? Dann ist einer mit Helfern dabei (FIX-16). Steht in den Genehmigungen, zurzeit nur am Kilimandscharo ab 1991.</summary>
    internal bool Fuehrerpflicht(DateOnly tag)
    {
        if (Daten is not { } d || Gelaende?.Ordner is not { } karte || !d.Hat("genehmigungen") || !d.Hat("massivliste")) return false; karte = Path.GetFileName(karte);
        if (!ReferenceEquals(_fuehrerpflicht.Daten, d) || _fuehrerpflicht.Karte != karte)
        {
            int ab = int.MaxValue; var teile = karte.Split('_'); int nr = teile.Length > 1 && int.TryParse(teile[1], out int z) ? z : -1;
            foreach (var m in d["massivliste"].EnumerateArray()) if (m.GetProperty("nr").GetInt32() == nr)
            {
                var namen = m.TryGetProperty("ziele", out var zl) ? zl.EnumerateArray().Select(x => x.GetProperty("name").GetString()).ToHashSet() : new();
                foreach (var e in d["genehmigungen"].GetProperty("einzelne_berge").EnumerateArray()) if (e.TryGetProperty("fuehrer_pflicht_ab", out var p) && e.GetProperty("berge").EnumerateArray().Any(b => namen.Contains(b.GetString()))) ab = Math.Min(ab, p.GetInt32());
            }
            _fuehrerpflicht = (d, karte, ab);
        }
        return tag.Year >= _fuehrerpflicht.Ab;
    }
}
