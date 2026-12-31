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
    /// <summary>Eine kleine Tour in der Nähe: so lange, so weit über das Basislager und mit so viel Last. ANNAHME: Der Anmarsch der Umgebung steht in keiner Karte.</summary>
    public (double Stunden, double HochM, double Last, double EnergieAb) KleineTour { get; }
    /// <summary>ANNAHME: Wer im Lager arbeitet, ruht den Rest des Tages, so viele Stunden zählen als Rast. Wer ausruht, rastet acht.</summary>
    public double RuheBeiArbeit { get; }
    /// <summary>ANNAHME: So viele Einheiten Medizin je Kopf liegen im Basislager.</summary>
    public double MedizinJeKopf { get; }
    public double SchreibtagAnteil { get; } public double TrainierenAnteil { get; }
    /// <summary>ANNAHME: Ab so vielen Leuten hat die Expedition Funk, wenn niemand etwas anderes gewählt hat (P176).</summary>
    public int FunkAbLeuten { get; }
    public int ArbeitSchweisstNach { get; } public int WetterTageGut { get; }
    /// <summary>Reden, Mut machen und vertragen geht bei derselben Person höchstens einmal in so vielen Tagen.</summary>
    public int AlleTage { get; }
    public Basislagerregeln(JsonElement expedition)
    {
        { var b = expedition.GetProperty("basislager"); double D(string n) => b.GetProperty(n).GetDouble(); var k = b.GetProperty("kleine_tour"); KleineTour = (k.GetProperty("stunden").GetDouble(), k.GetProperty("hoch_m").GetDouble(), k.GetProperty("last").GetDouble(), k.GetProperty("energie_ab").GetDouble()); RuheBeiArbeit = D("ruhe_bei_lagerarbeit"); MedizinJeKopf = D("medizin_je_kopf"); SchreibtagAnteil = D("schreibtag_anteil"); TrainierenAnteil = D("trainieren_anteil"); FunkAbLeuten = (int)D("funk_ab_leuten"); ArbeitSchweisstNach = (int)D("arbeit_schweisst_nach_tagen"); WetterTageGut = (int)D("wetter_tage_gut"); AlleTage = (int)D("alle_tage"); }
        var a = expedition.GetProperty("basislager"); double Z(string n) => a.GetProperty(n).GetDouble(); AusruhenUnter = Z("ausruhen_energie_unter"); ObergrenzeAb = Z("obergrenze_ab"); ErholungBis = Z("erholung_bis_m"); BleibtUebrig = Z("bleibt_uebrig"); FlascheAb = Z("flasche_ab_m"); TagStunden = Z("tag_stunden"); Reden = Z("reden"); DrueckenVertrauenUnter = Z("druecken_vertrauen_unter"); StreitVertrauenAb = Z("streit_vertrauen_ab");
        _mut = a.GetProperty("mut_machen").EnumerateArray().Select(x => (x[0].GetDouble(), x[1].GetDouble())).ToArray();
    }
    /// <summary>So viel Verfassung bringt es dem anderen, wenn man ihm Mut macht.</summary>
    public double MutMachen(double fuehrung) { foreach (var (ab, w) in _mut) if (fuehrung >= ab) return w; return 0; }
}
