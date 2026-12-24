using System.Text.Json;
using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.AndereTeams;

/// <summary>Was ein Team hier will (P285).</summary>
public enum Zielart : byte { Hinauf, AlsErster, AlleinOderSchneller, ErsterDesLandes }

/// <summary>Zwei Gruppen am selben Berg: Sind sie Konkurrenten, und tun sie sich trotzdem zusammen (P285, Vorlage am_selben_berg_probe.py)?</summary>
public sealed class Konkurrenz
{
    [Flags] public enum Lage : byte { Keine = 0, AlleinZuSchwer = 1, Rivale = 2, AndererSchneller = 4, SelbstSchneller = 8 }
    public enum Zusammen : byte { Nein, Geteilt, WieSonst }

    private readonly double _grund, _ja; private readonly double[] _ziel, _lage; private readonly (Wesen W, double P)[] _wesen;

    public Konkurrenz(JsonElement d)
    {
        _grund = d.GetProperty("grundwert").GetDouble(); _ja = d.GetProperty("ja_ab").GetDouble(); var z = d.GetProperty("erster_sein_ist_ihm"); _ziel = new[] { "nicht wichtig", "normal", "gross", "traum" }.Select(n => z.GetProperty(n).GetDouble()).ToArray();
        var l = d.GetProperty("lage"); _lage = new[] { "allein zu gefährlich oder zu schwer", "rivale", "der andere braucht bis oben höchstens 80 % seiner Zeit", "er selbst braucht höchstens 80 % der Zeit des anderen" }.Select(n => l.GetProperty(n).GetDouble()).ToArray();
        _wesen = d.GetProperty("eigenschaften").EnumerateObject().Select(p => (Wesenszuege.NachName(p.Name.Replace("ä", "ae")), p.Value.GetDouble())).ToArray();
        if (_wesen.Any(x => x.Item1 == Wesen.Keines)) throw new InvalidDataException("Eigenschaft in am_selben_berg.json");
    }

    /// <summary>Will er sich den Erfolg teilen? Gezählt wird aus der Sicht eines Führers.</summary>
    public double Punkte(Wesen wesen, Zielgewicht wichtig, double sympathie = 50, Lage lage = Lage.Keine)
    {
        double p = _grund + (sympathie - 50) / 2 + _ziel[(int)wichtig]; for (int i = 0; i < _lage.Length; i++) if ((lage & (Lage)(1 << i)) != 0) p += _lage[i];
        foreach (var (w, x) in _wesen) if (wesen.Hat(w)) p += x; return p;
    }
    public bool Ja(double punkte) => punkte >= _ja;

    private static bool Will(Zielart z, bool gleichesLand) => z is Zielart.AlsErster or Zielart.AlleinOderSchneller || z == Zielart.ErsterDesLandes && gleichesLand;
    /// <summary>Wollen beide dasselbe, und nur einer kann es bekommen? Dann lassen sie einander auch nicht vorbei.</summary>
    public static bool Konkurrenten(Zielart a, Zielart b, bool gleichesLand) => Will(a, gleichesLand) && Will(b, gleichesLand);

    public Zusammen TunSichZusammen(Zielart a, Zielart b, double punkteA, double punkteB, bool gleichesLand)
    {
        if (a == Zielart.AlleinOderSchneller || b == Zielart.AlleinOderSchneller) return Zusammen.Nein;
        return Will(a, gleichesLand) || Will(b, gleichesLand) ? Ja(punkteA) && Ja(punkteB) ? Zusammen.Geteilt : Zusammen.Nein : Zusammen.WieSonst;
    }
}
