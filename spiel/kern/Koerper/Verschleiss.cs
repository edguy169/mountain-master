using System.Text.Json;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

// Was das Alter kostet (Auftrag ALTER): Fähigkeiten lassen anteilig nach, und ab 50 bleibt an Knie, Rücken oder Fingern Verschleiß
public sealed partial class Kletterer
{
    /// <summary>Verschleiß an Knie, Rücken und Fingern, für immer. Je Körperteil höchstens ein Eintrag, leicht oder mittel.</summary>
    public IReadOnlyList<Dauerschaden> Verschleiss { get; set; } = Array.Empty<Dauerschaden>();
    /// <summary>Welche Körperteile schon einmal schwer verletzt waren, je Teil ein Bit in der Reihenfolge der Daten. Dort kommt Verschleiß doppelt so oft.</summary>
    internal byte WarSchwer { get; set; }
    /// <summary>Womit der Verschleiß beim Anlegen gewürfelt wurde. 0 heißt, der Spieler wollte keinen, null, es hat noch niemand gewürfelt.</summary>
    internal long? Verschleisswurf { get; set; }
}

public sealed class Verschleissregeln
{
    /// <summary>In diesem Alter wird zum ersten Mal gewürfelt.</summary>
    public int Ab { get; }
    private readonly (int Ab, double Chance)[] _chance; private readonly Zustandsart[] _teile; private readonly string?[] _koerperteil; private readonly double _nachSchwer;
    public IReadOnlyList<Zustandsart> Teile => _teile;

    public Verschleissregeln(JsonElement koerper)
    {
        var d = koerper.GetProperty("verschleiss"); _chance = d.GetProperty("chance_im_jahr_ab").EnumerateObject().Select(p => (int.Parse(p.Name, System.Globalization.CultureInfo.InvariantCulture), p.Value.GetDouble())).OrderBy(p => p.Item1).ToArray(); Ab = _chance[0].Ab;
        _teile = d.GetProperty("teile").EnumerateArray().Select(x => Enum.Parse<Zustandsart>(x.GetString()!)).ToArray(); _nachSchwer = d.GetProperty("nach_schwerer_verletzung_mal").GetDouble();
        _koerperteil = new string?[Enum.GetValues<Zustandsart>().Length]; foreach (var p in koerper.GetProperty("dauerschaden").GetProperty("koerperteil").EnumerateObject()) _koerperteil[(int)Enum.Parse<Zustandsart>(p.Name)] = p.Value.GetString();
    }

    /// <summary>Chance in diesem Lebensjahr, dass überhaupt etwas dazukommt, ohne frühere Verletzung.</summary>
    public double Chance(int alter) { double c = 0; foreach (var (ab, x) in _chance) if (alter >= ab) c = x; return c; }

    /// <summary>Das Körperteil war schwer verletzt. Knie und Beinbruch sind dasselbe Teil, ebenso alles an der Hand.</summary>
    public void MerkeVerletzung(Kletterer k, Zustandsart art, Stufe stufe)
    {
        if (stufe < Stufe.Schwer || _koerperteil[(int)art] is not { } wo) return; for (int i = 0; i < _teile.Length; i++) if (_koerperteil[(int)_teile[i]] == wo) k.WarSchwer |= (byte)(1 << i);
    }

    /// <summary>Ein Lebensjahr. Trifft es ihn, steht der Verschleiß danach an ihm, und zurück kommt, was jetzt da ist. Beim zweiten Mal am selben Teil wird es mittel, mehr nicht.</summary>
    internal Dauerschaden? EinJahr(Kletterer k, int alter, double wurf)
    {
        double je = Chance(alter) / _teile.Length;
        for (int i = 0; i < _teile.Length; i++)
        {
            double c = (k.WarSchwer >> i & 1) != 0 ? je * _nachSchwer : je; if (wurf >= c) { wurf -= c; continue; }
            var art = _teile[i]; var alt = k.Verschleiss.FirstOrDefault(d => d.Art == art); if (alt.Stufe >= Stufe.Mittel) return null;
            var neu = new Dauerschaden(art, alt.Stufe + 1); k.Verschleiss = k.Verschleiss.Where(d => d.Art != art).Append(neu).OrderBy(d => Array.IndexOf(_teile, d.Art)).ToArray(); return neu;
        }
        return null;
    }

    /// <summary>Kommt in diesem Lebensjahr etwas dazu?</summary>
    internal bool Trifft(Kletterer k, int alter, double wurf) { double je = Chance(alter) / _teile.Length; for (int i = 0; i < _teile.Length; i++) wurf -= (k.WarSchwer >> i & 1) != 0 ? je * _nachSchwer : je; return wurf < 0; }

    /// <summary>Alles, was bis zu diesem Alter zusammengekommen ist. Mit demselben Wurf kommt mit jedem Jahr höchstens etwas dazu.</summary>
    public void BisHeute(Kletterer k, int alter, FesterWurf wurf) { k.Verschleiss = Array.Empty<Dauerschaden>(); for (int a = Ab; a < alter; a++) EinJahr(k, a, wurf[a]); }
    /// <summary>Für jemanden, der mit diesem Wurf angelegt wird. 0 heißt ohne.</summary>
    public IReadOnlyList<Dauerschaden> FuerNeue(long wurf, int alter) { if (wurf == 0 || alter <= Ab) return Array.Empty<Dauerschaden>(); var k = new Kletterer(); BisHeute(k, alter, new FesterWurf("verschleiss|" + wurf)); return k.Verschleiss; }
}

public sealed partial class Koerperregeln
{
    /// <summary>
    /// Wie viel von Kraft, Ausdauer, Fels und Eis in diesem Alter übrig ist, 1 heißt alles (§ 10.6). Bei Fels und Eis gilt es nur in steilen Wänden und auf kleinen Tritten, also ab Wert 5.
    /// Null, wenn das Alter hier nichts senkt.
    /// </summary>
    public double? Altersanteil(Faehigkeit f, double alter) => alter > AltAb && Alterstabelle(f) is { } t && t[alter] is var x and < 10 ? x / 10 : null;
    /// <summary>Ab diesem Wert zählen Alter und Dauerschäden bei Fels und Eis.</summary>
    internal double SteilAb => _dauerAbWert;
    private Tabelle? Alterstabelle(Faehigkeit f) => f switch { Faehigkeit.Kraft => _alterKraft, Faehigkeit.Ausdauer => _alterAusdauer, Faehigkeit.Fels => _alterWand, Faehigkeit.Eis => _alterTritt, _ => null };

    /// <summary>Was jemand gelernt hat, mit dem, was Alter und Verschleiß davon übrig lassen. Ohne Verletzung, Form und Tagesverfassung. Damit plant und schätzt man.</summary>
    /// <param name="feldwert">So schwer ist die Stelle, um die es geht. Ohne Angabe zählt bei Fels und Eis das, was er selbst gerade noch klettert.</param>
    public double MitAlter(Kletterer k, Faehigkeit f, DateOnly tag, double? feldwert = null) => MitAlter(k, f, k.Alter(tag), k.Verschleiss, feldwert);
    /// <inheritdoc cref="MitAlter(Kletterer, Faehigkeit, DateOnly, double?)"/>
    public double MitAlter(Kletterer k, Faehigkeit f, int alter, IReadOnlyList<Dauerschaden> verschleiss, double? feldwert = null) => MitAlter(k[f], f, alter, verschleiss, feldwert);
    public double MitAlter(int wert, Faehigkeit f, int alter, IReadOnlyList<Dauerschaden> verschleiss, double? feldwert = null)
    {
        if (alter <= AltAb && verschleiss.Count == 0 || f > Faehigkeit.Kraft || f is Faehigkeit.Fels or Faehigkeit.Eis && (feldwert ?? wert) < _dauerAbWert) return wert;
        double s = 0; foreach (var d in verschleiss) s += DauerPunkte(d, (int)f); if (Altersanteil(f, alter + Math.Min(_dauerJahreBis, _dauerJahre * verschleiss.Count)) is { } mal) s += wert * (1 - mal); return Math.Max(0, wert - s);
    }
}

public sealed partial class Koerper
{
    /// <summary>Was er gelernt hat, mit Alter und Verschleiß, ohne alles, was ihm nur heute fehlt. Damit plant man.</summary>
    public double MitAlter(Faehigkeit f, double? feldwert = null) => Regeln.MitAlter(Wer, f, Alt, Wer.Verschleiss, feldwert);
}

public sealed partial class Spielkern
{
    /// <summary>Was jemand an diesem Tag noch kann, mit Alter und Verschleiß.</summary>
    public double MitAlter(Kletterer k, Faehigkeit f, DateOnly tag, double? feldwert = null) => Koerperregeln.MitAlter(k, f, tag, feldwert);
}
