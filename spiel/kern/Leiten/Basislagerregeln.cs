using System.Text.Json;

namespace MountainMaster.Kern.Leiten;

/// <summary>Was ein Tag im Basislager bringt (P119). Die Zahlen stehen in daten/expedition.json.</summary>
public sealed class Basislagerregeln
{
    private readonly (double Ab, double Wert)[] _mut;
    /// <summary>Unter so viel Energie ruht man, statt zu arbeiten.</summary>
    public double AusruhenUnter { get; }
    /// <summary>Wer so stark abgebaut hat, dass seine Energie nicht mehr höher steigt, erholt sich unten.</summary>
    public double ObergrenzeAb { get; }
    /// <summary>Ab dieser Höhe arbeiten sie mit Flasche, wenn der Plan welche hat.</summary>
    public double FlascheAb { get; }
    /// <summary>So lange dauert ein Arbeitstag am Berg höchstens, danach wird es dunkel.</summary>
    public double TagStunden { get; }
    /// <summary>So viel Energie soll nach einem Arbeitstag noch da sein.</summary>
    public double BleibtUebrig { get; }
    /// <summary>Bis in diese Höhe bringt eine Nacht noch genug.</summary>
    public double ErholungBis { get; }
    /// <summary>Vertrauen und Sympathie nach einem Gespräch, bei derselben Person höchstens einmal je Woche.</summary>
    public double Reden { get; }
    public double DrueckenVertrauenUnter { get; }
    public double StreitVertrauenAb { get; }
    public Basislagerregeln(JsonElement expedition)
    {
        var a = expedition.GetProperty("basislager"); double Z(string n) => a.GetProperty(n).GetDouble(); AusruhenUnter = Z("ausruhen_energie_unter"); ObergrenzeAb = Z("obergrenze_ab"); ErholungBis = Z("erholung_bis_m"); BleibtUebrig = Z("bleibt_uebrig"); FlascheAb = Z("flasche_ab_m"); TagStunden = Z("tag_stunden"); Reden = Z("reden"); DrueckenVertrauenUnter = Z("druecken_vertrauen_unter"); StreitVertrauenAb = Z("streit_vertrauen_ab");
        _mut = a.GetProperty("mut_machen").EnumerateArray().Select(x => (x[0].GetDouble(), x[1].GetDouble())).ToArray();
    }
    /// <summary>So viel Verfassung bringt es dem anderen, wenn man ihm Mut macht.</summary>
    public double MutMachen(double fuehrung) { foreach (var (ab, w) in _mut) if (fuehrung >= ab) return w; return 0; }
}
