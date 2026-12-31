using System.Text.Json;

namespace MountainMaster.Kern.Karriere.Leute;

/// <summary>Wer Frauen mitnimmt, was Feministen tun, und wann eine Expedition nur mit Frauen entsteht (P274). Beim Können gilt für alle dasselbe.</summary>
public sealed partial class Leutethema
{
    private JsonElement Frauenregel => K.Regeln.Daten["frauen"];
    private bool HatEines(Kletterer k, JsonElement liste) { var e = K.Regeln.Daten["kuerzel"].GetProperty("eigenschaften"); foreach (var x in liste.EnumerateArray()) if (Hat(k, e.GetProperty(x.GetString()!).GetProperty("kuerzel").GetString()!)) return true; return false; }
    private int Zahl(Kletterer k, JsonElement liste) { int z = 0; var e = K.Regeln.Daten["kuerzel"].GetProperty("eigenschaften"); foreach (var x in liste.EnumerateArray()) if (Hat(k, e.GetProperty(x.GetString()!).GetProperty("kuerzel").GetString()!)) z++; return z; }

    /// <summary>So viele Punkte braucht ein Leiter in diesem Jahr, null heißt, alle nehmen Frauen mit.</summary>
    private int? Latte(int jahr, bool gross)
    {
        var m = Frauenregel.GetProperty("leiter_nimmt_frau_mit"); int? w = null;
        foreach (var p in m.GetProperty("braucht_grosse_expedition").EnumerateObject()) if (int.Parse(p.Name, System.Globalization.CultureInfo.InvariantCulture) <= jahr) w = p.Value.ValueKind == JsonValueKind.Null ? null : p.Value.GetInt32();
        return w + (gross ? 0 : m.GetProperty("kleine_tour").GetInt32());
    }

    public Frauenantwort NimmtFrauMit(int leiter, int frau, bool grosseExpedition, bool feministImTeam = false)
    {
        var k = Wer(leiter);
        if (k.Frau || !Wer(frau).Frau || Startregeln.Staatskader(k.Land, K.Heute.Year) || Latte(K.Heute.Year, grosseExpedition) is not { } braucht) return Frauenantwort.Ja;
        int punkte = Frauenpunkte(k) + (K.Beziehungen.Sympathie(leiter, frau) >= R.EngAb ? 1 : 0) + (feministImTeam ? 1 : 0);
        // Fehlt nur ein Punkt, bietet er ihr einen Platz im Basislager an. Auf kleinen Touren gibt es keins
        return punkte >= braucht ? Frauenantwort.Ja : punkte == braucht - 1 && grosseExpedition ? Frauenantwort.NurBasislager : Frauenantwort.Nein;
    }

    /// <summary>Nur aus dem Charakter, ohne dass er sie kennt.</summary>
    internal int Frauenpunkte(Kletterer k) { var m = Frauenregel.GetProperty("leiter_nimmt_frau_mit"); return (HatEines(k, m.GetProperty("plus_3")) ? 3 : 0) + Zahl(k, m.GetProperty("plus")) - Zahl(k, m.GetProperty("minus")); }

    public void FrauAbgelehnt(int leiter, int frau, IReadOnlyList<int> team)
    {
        if (_person.Finde(frau) is not { } p) return;
        p.Abgelehnt = Tag;
        var f = Frauenregel.GetProperty("feminist");
        K.Beziehungen.Aendere(frau, leiter, 0, f.GetProperty("abgelehnte_sympathie").GetDouble());
        foreach (int w in team) if (w != leiter && w != frau && K.Bestand.Lebt(w) && Hat(Wer(w), "FEMINIST")) K.Beziehungen.Aendere(w, leiter, 0, f.GetProperty("leiter_bleibt_beim_nein_sympathie").GetDouble());
    }

    public bool WillFrauenexpedition(int wer)
    {
        var k = Wer(wer);
        return k.Frau && Klettert(wer) && k[Faehigkeit.Fuehrung] >= Frauenregel.GetProperty("frauenexpedition").GetProperty("leiterin_fuehrung_ab").GetInt32() && _person.Finde(wer) is { Abgelehnt: > 0 and var t } && Tag - t <= 3 * 365.25
            && (Hat(k, "FEMINIST") || Hat(k, "AMBITIOUS") || Hat(k, "DECISIVE") || Hat(k, "NATURAL_LEADER"));
    }
}
