using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;

namespace MountainMaster.Kern;

/// <summary>Was der Rechenkern über den World Mode hält. Ohne laufende Karriere ist alles wie im Prototyp.</summary>
public sealed partial class Spielkern
{
    private const string KarriereImStand = "karriere";
    private Karriereregeln? _karriereregeln;
    private Datenbestand? _karriereregelnAus;

    /// <summary>Die laufende Karriere oder nichts.</summary>
    public Karrierewelt? Karrierewelt { get; private set; }

    public Karriereregeln Karriereregeln
    {
        get
        {
            var d = Daten ?? throw new InvalidOperationException("Der Kern ist noch nicht gestartet");
            if (_karriereregeln is null || !ReferenceEquals(d, _karriereregelnAus)) (_karriereregeln, _karriereregelnAus) = (new Karriereregeln(d), d);
            return _karriereregeln;
        }
    }

    /// <summary>Beginnt eine Karriere am 1. Januar 1963.</summary>
    public Karrierewelt BeginneKarriere(Karriereangaben? angaben = null)
    {
        Karrierewelt = Karrierewelt.Neu(this, angaben ?? new());
        HalteLeute();
        Seiten.Karriere.Karriereseiten.MeldeAn(this);
        return Karrierewelt;
    }

    public void BeendeKarriere() => Karrierewelt = null;

    /// <summary>Die Touren des Prototyps räumen ihre Leute danach aus der Kartei. Wer zur Welt gehört, bleibt.</summary>
    private void HalteLeute() => Kartei.Bleibt = nr => Karrierewelt?.Bestand.Finde(nr) is not null;

    // ---- Wenn der Spieler am Berg ist (P78) -----------------------------------------------------------------------------------

    /// <summary>Welcher Tag am Berg gerade ist, egal ob Anmarsch, Basislager, Tour oder Abenteuer.</summary>
    public DateOnly? Bergtag
    {
        get
        {
            DateOnly? t = null;
            void Und(DateOnly? x) { if (x is { } y && (t is null || y > t)) t = y; }
            Und(Marsch?.Heute); Und(Expedition?.Heute); Und(Gemeinschaft?.Heute); Und(Abenteuer?.Heute);
            if (Bergtour?.Uhrzeit is { } uhr) Und(DateOnly.FromDateTime(uhr));
            return t;
        }
    }

    /// <summary>Nach jedem Tag am Berg aufrufen: Die Welt zieht bis zu diesem Tag nach. Ohne Karriere oder am selben Tag passiert nichts.</summary>
    public void KarriereFolgtDemBerg()
    {
        if (Karrierewelt is { SpielerAmBerg: not null } k && Bergtag is { } t && t > k.Heute) k.FolgeDemBerg(t);
    }

    /// <summary>Die Tour des Spielers ist vorbei, der Rückmarsch auch. Ab jetzt reist er nach Hause und der Kalender läuft wieder in Tagen.</summary>
    public void KarriereVomBerg(Bergergebnis ergebnis)
    {
        if (Karrierewelt is not { SpielerAmBerg: { } fahrt } k) return;
        KarriereFolgtDemBerg();
        k.Verteiler.Schritt(() => k.Zeit.BeendeBerg(fahrt, ergebnis));
    }

    private void SpeichereKarriere(JsonObject stand) { if (Karrierewelt is { } k) stand[KarriereImStand] = k.Speichern(); }

    private void LadeKarriere(JsonObject stand)
    {
        Karrierewelt = stand[KarriereImStand] is JsonObject o ? Karrierewelt.Laden(this, o) : null;
        if (Karrierewelt is null) return;
        HalteLeute();
        Seiten.Karriere.Karriereseiten.MeldeAn(this);
    }
}
