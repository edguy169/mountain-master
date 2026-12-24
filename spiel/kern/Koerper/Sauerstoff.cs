namespace MountainMaster.Kern;

/// <summary>So zeigt das Spiel eine Flasche an (P9).</summary>
public enum Fuellstand : byte { Leer, Viertel, Halb, DreiViertel, Voll }

/// <summary>Die Flaschen, die einer dabeihat, in Teilen. Eine volle hat 16. Je Stunde sind es gehend 3 und schlafend 1 Teil (P9), eine halbe Stunde zählt halb.</summary>
public sealed class Sauerstoff
{
    public const int Voll = 16, JeStundeGehen = 3, JeStundeSchlaf = 1;

    private readonly List<double> _teile = new();
    /// <summary>Teile je Flasche, die angebrochene zuerst.</summary>
    public IReadOnlyList<double> Teile => _teile;
    public double Summe { get { double s = 0; foreach (double t in _teile) s += t; return s; } }

    public void Lade(double teile = Voll)
    {
        if (teile is < 0 or > Voll) throw new ArgumentOutOfRangeException(nameof(teile));
        _teile.Add(teile);
    }

    /// <summary>Legt eine Flasche ab, etwa ins Lager, und gibt, was noch darin ist.</summary>
    public double Ablegen(int stelle) { double t = _teile[stelle]; _teile.RemoveAt(stelle); return t; }

    /// <summary>So viele Stunden reicht alles zusammen.</summary>
    public double Reicht(bool imSchlaf) => Summe / (imSchlaf ? JeStundeSchlaf : JeStundeGehen);

    /// <summary>Atmet so lange und gibt, für wie viele Stunden es gereicht hat. Leere Flaschen bleiben als 0 in der Liste, bis er sie wegwirft.</summary>
    internal double Atme(double stunden, bool imSchlaf)
    {
        double je = imSchlaf ? JeStundeSchlaf : JeStundeGehen, rest = stunden * je, weg = 0;
        for (int i = 0; i < _teile.Count && rest > 1e-12; i++)
        {
            double t = Math.Min(_teile[i], rest);
            _teile[i] -= t; rest -= t; weg += t;
        }
        return Math.Min(stunden, weg / je);
    }

    public void LeereWeg() => _teile.RemoveAll(t => t <= 1e-9);

    /// <summary>Angezeigt wird nur voll, drei Viertel, halb, ein Viertel oder leer.</summary>
    public static Fuellstand Anzeige(double teile) => teile <= 1e-9 ? Fuellstand.Leer : (Fuellstand)Math.Clamp((int)Math.Ceiling(teile / (Voll / 4.0) - 1e-9), 1, 4);
}
