using System.Text.Json;

namespace MountainMaster.Kern.Leiten;

/// <summary>Tiere, die auf dem Anmarsch tragen (P349).</summary>
public enum Tragtier : byte { Keins, Yak, Maultier, Pferd, Kamel }

/// <summary>Wer das Gepäck ins Basislager bringt. Zu jedem Tier gehört ein Träger, der es führt und seine eigene Last trägt.</summary>
/// <param name="Traeger">Alle Träger, auch die, die ein Tier führen.</param>
/// <param name="AmTag">Was alle zusammen am Tag kosten, in M.</param>
public readonly record struct Kolonne(Tragtier Art, int Tiere, int Traeger, double AmTag, double TragenKg);

public sealed partial class Marschregeln
{
    private readonly Dictionary<Tragtier, (double Kg, double AmTag)> _tiere = new(); private readonly double _yakAb;
    /// <summary>Was ein Träger am Tag kostet (P66).</summary>
    public double TraegerAmTag { get; }
    /// <summary>ANNAHME: So viel kommt je Kletterer ins Basislager. Es sind die 500 M für Träger je Kopf, die im Konzept als Startwert stehen.</summary>
    public double KgJeKopf { get; }

    private void LiesTiere(JsonElement anmarsch, out double yakAb, out double amTag, out double jeKopf)
    {
        var t = anmarsch.GetProperty("tiere"); foreach (var a in Enum.GetValues<Tragtier>()) if (a != Tragtier.Keins) { var x = t.GetProperty(Kennung(a)); _tiere[a] = (x.GetProperty("kg").GetDouble(), x.GetProperty("am_tag").GetDouble()); }
        yakAb = t.GetProperty("yak_ab_m").GetDouble(); amTag = anmarsch.GetProperty("traeger_am_tag").GetDouble(); jeKopf = t.GetProperty("kg_je_kopf").GetDouble();
    }
    public static string Kennung(Tragtier a) => a.ToString().ToLowerInvariant();
    /// <summary>Welches Tier es zu einem Basislager gibt, aus daten/anmarsch.json. Führt der Weg über einen Gletscher, keins.</summary>
    public static Tragtier Tier(JsonElement basislager) => basislager.TryGetProperty("tier", out var t) ? Enum.Parse<Tragtier>(t.GetProperty("art").GetString()!, true) : Tragtier.Keins;

    public double TierKg(Tragtier a) => a == Tragtier.Keins ? 0 : _tiere[a].Kg;
    public double TierAmTag(Tragtier a) => a == Tragtier.Keins ? 0 : _tiere[a].AmTag;
    /// <summary>Unter 3.000 m gehen Maultiere statt der Yaks, sie tragen und kosten gleich viel.</summary>
    public Tragtier Auf(Tragtier a, double hoehe) => a == Tragtier.Yak && hoehe < _yakAb ? Tragtier.Maultier : a;

    /// <summary>So viele Tiere und Träger braucht es für diese Last. Was die Tiere samt ihren Führern nicht schaffen, tragen weitere Träger.</summary>
    /// <param name="tiere">Vom Leiter gewählt, null nimmt seinen Vorschlag.</param>
    public Kolonne Kolonne(double kg, Tragtier art, int? tiere = null)
    {
        int Hoechstens() => (int)Math.Ceiling(kg / (TierKg(art) + TraegerKg) - 1e-9); if (art == Tragtier.Keins || kg <= 0) return Mit(0); if (tiere is { } n) return Mit(Math.Clamp(n, 0, Hoechstens()));
        // Der Leiter nimmt, was am wenigsten kostet, bei gleichem Preis mit weniger Leuten
        var beste = Mit(0); for (int i = 1; i <= Hoechstens(); i++) if (Mit(i) is var x && (x.AmTag < beste.AmTag - 1e-9 || x.AmTag <= beste.AmTag + 1e-9 && x.Traeger < beste.Traeger)) beste = x; return beste;
        Kolonne Mit(int i) { int traeger = i + Traeger(Math.Max(0, kg - i * (TierKg(art) + TraegerKg))); return new(i == 0 ? Tragtier.Keins : art, i, traeger, traeger * TraegerAmTag + i * TierAmTag(art), traeger * TraegerKg + i * TierKg(art)); }
    }
    /// <summary>Welchen Teil des Trägerlohns man mit Tieren noch zahlt, mit Yaks zwei Drittel.</summary>
    public double KostenMal(Tragtier art) => art == Tragtier.Keins ? 1 : (TraegerAmTag + TierAmTag(art)) / (TraegerAmTag * (TierKg(art) + TraegerKg) / TraegerKg);
}
