namespace MountainMaster.Kern;

public sealed partial class Kartei
{
    /// <summary>Jemand aus einer anderen Kartei ist hier zu Gast und behält seine Nummer (WM-E). So klettert dieselbe Person auf dem Etappenblatt.</summary>
    internal void Leihe(Kletterer k) { if (_nachNummer.TryAdd(k.Nummer, k)) _alle.Add(k); }
    /// <summary>Niemand ist mehr da. Wer dazukommt, etwa ein Hochträger, bekommt eine Nummer weit über denen der Welt.</summary>
    internal void LeereGaeste(int naechste) { _nachNummer.Clear(); _alle.Clear(); _naechste = naechste; Vergessen(); }
    internal void Zurueck(int nummer) { if (_nachNummer.Remove(nummer, out var k)) _alle.Remove(k); }
}
