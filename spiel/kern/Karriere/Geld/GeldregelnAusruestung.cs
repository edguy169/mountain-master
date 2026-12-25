using System.Text.Json;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Geld;

/// <summary>Was es in einer Gegend in einem Jahr zu kaufen gibt (P141).</summary>
public enum Marktstufe : byte { Nichts, Gebraucht, ZehnJahreAlt, Aktuell }

public sealed partial class Geldregeln
{
    /// <summary>Alle 13 Teile mit ihren Modellen.</summary>
    public Ausruestung Ausruestung { get; private set; } = null!;
    private int[] _marktjahre = null!;
    private readonly Dictionary<string, Marktstufe[]> _markt = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _marktregion = new(StringComparer.Ordinal);
    private HashSet<string> _gebrauchtNur = null!, _bilderAlpenUsa = null!, _bilderHimalaya = null!;
    private double _gebrauchtAnteil, _verkaufAnteil;

    /// <summary>Diese Teile bringt einer für alle mit (P139). Alles andere braucht jeder selbst.</summary>
    public static readonly IReadOnlySet<string> FuerAlle = new HashSet<string>(StringComparer.Ordinal) { Teil.Seil, Teil.Felssicherung, Teil.Nachzug, Teil.Trittleitern, Packliste.Schlafplatz };

    partial void LiesAusruestung()
    {
        var a = _r.Daten["ausruestung"];
        Ausruestung = new Ausruestung(a);
        _verkaufAnteil = a.GetProperty("regeln").GetProperty("verkauf_anteil").GetDouble();
        var m = _r.Daten["markt_regionen"];
        _marktjahre = m.GetProperty("jahre").EnumerateArray().Select(x => x.GetInt32()).ToArray();
        foreach (var p in m.GetProperty("regionen").EnumerateObject())
            _markt[p.Name] = p.Value.EnumerateArray().Select(x => x.GetString() switch { "aktuell" => Marktstufe.Aktuell, "zehn_jahre_alt" => Marktstufe.ZehnJahreAlt, "gebraucht" => Marktstufe.Gebraucht, "nichts" => Marktstufe.Nichts, var s => throw new InvalidDataException("Marktstufe " + s) }).ToArray();
        foreach (var p in D.GetProperty("markt").GetProperty("regionen").EnumerateObject()) foreach (var l in p.Value.EnumerateArray()) _marktregion[l.GetString()!] = p.Name;
        _gebrauchtNur = Menge(D.GetProperty("markt").GetProperty("gebraucht_nur"));
        _gebrauchtAnteil = m.GetProperty("gebraucht").GetProperty("preis_anteil").GetDouble();
        _bilderAlpenUsa = Menge(D.GetProperty("bilder").GetProperty("alpen_usa")); _bilderHimalaya = Menge(D.GetProperty("bilder").GetProperty("himalaya"));
    }

    public Marktstufe Markt(string land, int jahr) => _markt[_marktregion.GetValueOrDefault(land, "Westeuropa")][Math.Max(0, Array.FindLastIndex(_marktjahre, j => j <= jahr))];

    /// <summary>Alles, was es dort in diesem Jahr zu kaufen gibt, je Teil das Neueste zuerst und Gebrauchtes zuletzt.</summary>
    public IReadOnlyList<Marktangebot> Angebote(string land, int jahr)
    {
        var stufe = Markt(land, jahr);
        var l = new List<Marktangebot>();
        if (stufe == Marktstufe.Nichts) return l;
        // Vor 1973 ist das Modell von vor zehn Jahren das von 1963, etwas Älteres kennt das Spiel nicht
        int frueher = Math.Max(Startregeln.ErstesJahr, jahr - 10), neu = stufe == Marktstufe.ZehnJahreAlt ? frueher : jahr;
        foreach (var t in Ausruestung.Teile)
        {
            if (stufe >= Marktstufe.ZehnJahreAlt) foreach (var m in t.Modelle.Reverse()) if (m.GibtEs(neu)) l.Add(new Marktangebot(t.Id, m.Id, (int)Math.Round(Packliste.Preis(m, neu)), false));
            if (stufe == Marktstufe.Gebraucht && !_gebrauchtNur.Contains(t.Id)) continue;
            if (t.Modelle.LastOrDefault(m => m.GibtEs(frueher)) is { } alt) l.Add(new Marktangebot(t.Id, alt.Id, (int)Math.Round(alt.Preis * _gebrauchtAnteil), true));
        }
        return l;
    }

    /// <summary>Was man bestellen kann: alles Aktuelle, zum normalen Preis und mit Fracht (P141).</summary>
    public IReadOnlyList<Marktangebot> Bestellbar(int jahr, bool perSchiff)
    {
        var l = new List<Marktangebot>();
        foreach (var t in Ausruestung.Teile) foreach (var m in t.Modelle.Reverse()) if (m.GibtEs(jahr)) l.Add(new Marktangebot(t.Id, m.Id, (int)Math.Round(Packliste.Preis(m, jahr)), false, (int)Math.Ceiling(m.Kg * FrachtKg(jahr, perSchiff)), perSchiff ? D.GetProperty("fahrt").GetProperty("schiff_tage").GetInt32() : D.GetProperty("fahrt").GetProperty("luft_tage").GetInt32()));
        return l;
    }
    public double FrachtKg(int jahr, bool perSchiff) => perSchiff ? D.GetProperty("fahrt").GetProperty("schiff_kg").GetDouble() : Gleitend(_jahre, Reihe(D.GetProperty("fahrt").GetProperty("luftfracht_kg")), jahr);

    /// <summary>Die Hälfte vom Kaufpreis, und nur, wenn es gut und nicht zu alt ist.</summary>
    public int Verkaufswert(int bezahlt) => (int)Math.Round(bezahlt * _verkaufAnteil);
    public string TeilVon(string modell) => Ausruestung.Teile.First(t => t.Modelle.Any(m => m.Id == modell)).Id;

    /// <summary>
    /// Was man für eine Linie braucht, wenn man nur ihre schwersten Stellen kennt.
    /// ANNAHME: Grob nach den Grenzen aus P140. Die genaue Liste gibt es, sobald die Karte geladen ist, dann nimmt man die Packliste vom Berg.
    /// </summary>
    /// <param name="kann">Das Können des Besten im Fels.</param>
    public IReadOnlyList<string> Braucht(double hoehe, int fels, int eis, double hoehenmeter, bool expedition, double kann, int jahr)
    {
        var l = new List<string>();
        bool schnee = eis >= 1 || hoehe >= 4000, haken = fels >= 6 && kann - fels <= -1, wand = fels >= 5 && hoehenmeter >= 500, nacht = expedition || hoehenmeter >= 1200 || wand && haken;
        if (fels >= 3 || eis >= 3 || schnee) l.Add(Teil.Seil);
        if (schnee) { l.Add(Teil.Steigeisen); l.Add(Teil.Pickel); }
        if (eis >= 5) l.Add(Teil.Eisgeraete);
        if (fels >= 3 || expedition) l.Add(Teil.Helm);
        if (fels >= 3) l.Add(Teil.Felssicherung);
        if (haken) l.Add(Teil.Trittleitern);
        if (haken || expedition) l.Add(Teil.Steigklemmen);
        if (wand && haken) { l.Add(Teil.Nachzug); l.Add(Packliste.Schlafplatz); }
        if (nacht || hoehenmeter >= 800) l.Add(Packliste.Biwaksack);
        if (nacht && !expedition) l.Add(Packliste.Schlafsack);      // in den Lagern steckt er schon im Material
        if (eis >= 2 && Ausruestung.Teil(Teil.Suchgeraet).Modelle[0].KaufbarAb <= jahr) l.Add(Teil.Suchgeraet);
        return l;
    }

    // ---- Bilder (P223) ---------------------------------------------------------------------------------------------------------------

    /// <summary>Von welchem Teil der Bergseiten es in diesem Jahr Bilder zu kaufen gibt.</summary>
    public double Bilderanteil(Berginfo b, int jahr)
    {
        var w = _r.Daten["werte_nach_jahr"];
        string reihe = b.Laender.Any(_bilderHimalaya.Contains) ? "bilder_himalaya" : b.Laender.Any(_bilderAlpenUsa.Contains) ? "bilder_alpen_usa" : "bilder_sonst";
        return Gleitend(w.GetProperty("jahre").EnumerateArray().Select(x => x.GetInt32()).ToArray(), Reihe(w.GetProperty("gleitend").GetProperty(reihe)), jahr);
    }
}
