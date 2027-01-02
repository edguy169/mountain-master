using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Expeditionen;

// Was der Leiter zuhause für den Anmarsch und das Wetter bestellt: Ruhetage, Tragtiere und Wetterdienst (P80, P171, P349)
public sealed partial class Expeditionsthema
{
    private Vorhersage? _vorhersage;
    private Vorhersage Wetterwerte => _vorhersage ??= new Vorhersage(Wetter.Aus(K.Regeln.Daten, K.Saat), K.Regeln.Daten["werte_nach_jahr"]);
    public double Wetterkosten(Wetterquelle quelle, int jahr) => Wetterwerte.Kosten(quelle, jahr);
    /// <summary>ANNAHME: Den Bericht im Radio nehmen alle außer leichten Zweierteams ohne Vorsicht (P176). Einen eigenen Wetterdienst nimmt ein vorsichtiger Leiter, wenn er mit Hochträgern geht. Dem Spieler schlägt das Spiel vor, was es bisher nahm, den Bericht im Radio.</summary>
    public Wetterquelle Wettervorschlag(int leiter, int leute, Expeditionsart art)
    {
        bool vorsichtig = K.Bestand.Lebt(leiter) && Wesenszuege.Von(Wer(leiter), K.Kern.Eigenschaften).Hat(Entscheiden.Wesen.Vorsichtig);
        return vorsichtig && leiter != K.Spieler && art >= Expeditionsart.Unterstuetzt ? Welt.Wetterquelle.EigenerDienst : Vorhersage.Ausruestung(leute, vorsichtig);
    }
    public Wetterquelle Wetterquelle(int fahrtNr) => K.Fahrten.Finde(fahrtNr) is not { } f ? Welt.Wetterquelle.NurHimmel : _exp.TryGetValue(fahrtNr, out var x) ? x.Plan.Wetter ?? Wettervorschlag(f.Leiter, f.Leute.Count, x.Plan.Art) : Wettervorschlag(f.Leiter, f.Leute.Count, Expeditionsart.Alpinstil);
    public void SetzeWetterquelle(int fahrtNr, Wetterquelle quelle) { if (Geplant(fahrtNr) is not null && _exp.TryGetValue(fahrtNr, out var x)) x.Plan = x.Plan with { Wetter = quelle }; }

    /// <summary>Der Weg, wie er für diese Fahrt gewählt ist, zu Fuß von der Straße oder ab dem Flugplatz.</summary>
    private Anmarschauskunft Weg(Fahrt f) => K.Zeit.Anmarsch(f.Ziel, f.Abreise.Year, K.Zeit.FliegtZumBerg(f));
    /// <summary>Was die Träger tragen. Fliegt das Gepäck bis ins Basislager, bleibt für sie nichts.</summary>
    internal double ZuTragen(Fahrt f) { double kg = K.Kern.Marschregeln.KgJeKopf * Koepfe(f); return K.Zeit.Materialflug(f.Leiter, f.Ziel, f.Abreise, kg, TraegerKosten(f)) is { An: true, Rest: <= 0 } ? 0 : kg; }
    private int TraegerKosten(Fahrt f) { var g = K.Regeln.Daten["geld"].GetProperty("fahrt"); return (int)Math.Round(g.GetProperty("traeger_je_kopf").GetDouble() * K.Kern.Marschregeln.KostenMal(Weg(f).Tier) * Koepfe(f) * (K.Zeit.Sicherheit(f.Ziel, f.Abreise) == Unsicherheit.Krieg ? 2 : 1)); }
    /// <summary>Das Gepäck fliegen lassen oder tragen lassen, für die Seite der Reise.</summary>
    public Materialflug? Materialflug(int fahrtNr) => K.Fahrten.Finde(fahrtNr) is { Art: Fahrtart.Expedition } f ? K.Zeit.Materialflug(f.Leiter, f.Ziel, f.Abreise, K.Kern.Marschregeln.KgJeKopf * Koepfe(f), TraegerKosten(f)) : null;
    public Anmarschplan? Anmarsch(int fahrtNr)
    {
        if (K.Fahrten.Finde(fahrtNr) is not { Art: Fahrtart.Expedition } f || !_exp.TryGetValue(fahrtNr, out var x)) return null; var a = Weg(f); if (a.Gehtage < 1) return null; var m = K.Kern.Marschregeln; double kg = ZuTragen(f); var k = m.Kolonne(kg, a.Tier, x.Plan.Tiere);
        int vor = K.Bestand.Lebt(f.Leiter) ? m.Ruhetage(new Marschweg(a.Basislager, a.Start, a.StartHoehe, a.Hoehe, a.Gehtage), Expeditionsplaner.Charakter(Mensch(f.Leiter))) : a.Ruhetage; return new(a.Gehtage * AnmarschMal(f.Ziel, f.Abreise), x.Plan.Ruhetage ?? vor, vor, a.Tier, k.Tiere, a.Tier == Tragtier.Keins ? 0 : m.Kolonne(kg, a.Tier, int.MaxValue).Tiere, k.Traeger, k.AmTag);
    }
    public bool SetzeAnmarsch(int fahrtNr, int? ruhetage = null, int? tiere = null)
    {
        if (Geplant(fahrtNr) is not { } f || Anmarsch(fahrtNr) is not { } p || !_exp.TryGetValue(fahrtNr, out var x)) return false; if (tiere is { } t) x.Plan = x.Plan with { Tiere = Math.Clamp(t, 0, p.Hoechstens) };
        if (ruhetage is { } r && Math.Clamp(r, 0, (int)Math.Ceiling(p.Gehtage)) is var neu && neu != p.Ruhetage) { int tage = f.BergBis.DayNumber - f.BergAb.DayNumber + 1 + neu - p.Ruhetage; if (K.Fahrten.Verschiebe(f, f.Abreise, Math.Max(1, tage)).Count > 0) return false; x.Plan = x.Plan with { Ruhetage = neu }; Melde(new ReisetageAnders(f)); } return true;
    }
}
