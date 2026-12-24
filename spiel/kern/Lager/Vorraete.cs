using System.Text.Json.Nodes;

namespace MountainMaster.Kern;

/// <summary>
/// Vorräte an einem Ort oder auf einem Rücken (P66). Essen und Gas zählen zusammen als Tagesrationen, Material in Einheiten zu 4 kg, aus einer wird ein Schlafplatz.
/// </summary>
public sealed class Vorraete
{
    public double Rationen { get; set; }
    public int Medizin { get; set; }
    public double Material { get; set; }
    /// <summary>Stücke von 50 m mit Haken und Ankern.</summary>
    public double Fixseile { get; set; }
    /// <summary>Stücke davon, die durchs Liegen angeschlagen sind.</summary>
    public double FixseileAngeschlagen { get; set; }
    /// <summary>Teile je Flasche.</summary>
    public List<double> Flaschen { get; } = new();

    public bool Leer => Rationen <= 1e-9 && Medizin == 0 && Material <= 1e-9 && Fixseile <= 1e-9 && Flaschen.Count == 0;

    /// <summary>Was alles zusammen wiegt. Medizin wiegt fast nichts, Flaschen wiegen voll und angebrochen gleich.</summary>
    public double Kg(Lagerregeln r, double flascheKg, double seilKg) => Rationen * r.RationKg + Material * r.MaterialKg + Fixseile * seilKg + Flaschen.Count * flascheKg;

    /// <summary>Nimmt so viel wie möglich von dem, was gewünscht ist, und gibt, was es wirklich war.</summary>
    public Vorraete Nimm(double rationen = 0, int medizin = 0, double material = 0, double fixseile = 0, int flaschen = 0)
    {
        var v = new Vorraete { Rationen = Math.Min(Rationen, rationen), Medizin = Math.Min(Medizin, medizin), Material = Math.Min(Material, material), Fixseile = Math.Min(Fixseile, fixseile) };
        // Zuerst gute Seile und volle Flaschen
        v.FixseileAngeschlagen = Math.Max(0, v.Fixseile - (Fixseile - FixseileAngeschlagen));
        Rationen -= v.Rationen; Medizin -= v.Medizin; Material -= v.Material; Fixseile -= v.Fixseile; FixseileAngeschlagen -= v.FixseileAngeschlagen;
        for (int i = 0; i < flaschen && Flaschen.Count > 0; i++)
        {
            int beste = 0;
            for (int j = 1; j < Flaschen.Count; j++) if (Flaschen[j] > Flaschen[beste]) beste = j;
            v.Flaschen.Add(Flaschen[beste]); Flaschen.RemoveAt(beste);
        }
        return v;
    }

    public void Lege(Vorraete v)
    {
        Rationen += v.Rationen; Medizin += v.Medizin; Material += v.Material; Fixseile += v.Fixseile; FixseileAngeschlagen += v.FixseileAngeschlagen; Flaschen.AddRange(v.Flaschen);
    }

    public JsonObject Speichern()
    {
        var o = new JsonObject();
        void Z(string n, double w) { if (w != 0) o[n] = w; }
        Z("essen", Rationen); Z("medizin", Medizin); Z("material", Material); Z("seile", Fixseile); Z("seile_alt", FixseileAngeschlagen);
        if (Flaschen.Count > 0) { var l = new JsonArray(); foreach (double t in Flaschen) l.Add((JsonNode)t); o["flaschen"] = l; }
        return o;
    }

    public static Vorraete Laden(JsonObject? o)
    {
        var v = new Vorraete();
        if (o is null) return v;
        double Z(string n) => o[n]?.GetValue<double>() ?? 0;
        v.Rationen = Z("essen"); v.Medizin = (int)Z("medizin"); v.Material = Z("material"); v.Fixseile = Z("seile"); v.FixseileAngeschlagen = Z("seile_alt");
        if (o["flaschen"] is JsonArray l) foreach (var t in l) v.Flaschen.Add(t!.GetValue<double>());
        return v;
    }
}
