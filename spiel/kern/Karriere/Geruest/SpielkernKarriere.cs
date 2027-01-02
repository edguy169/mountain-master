using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;

namespace MountainMaster.Kern;

/// <summary>Was der Rechenkern über den World Mode hält. Ohne laufende Karriere ist alles wie im Prototyp.</summary>
public sealed partial class Spielkern
{
    private const string KarriereImStand = "karriere";
    private Karriereregeln? _karriereregeln;
    private Datenbestand? _karriereregelnAus;

    /// <summary>Vor <see cref="BeginneKarriere"/> einschalten, wenn jemand vor dem Bildschirm sitzt: Er wird gefragt und klettert seine Touren selbst. Danach steht es im Spielstand (WM-SEITEN).</summary>
    public bool SelbstSpielen { get; set; }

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

    /// <summary>
    /// Beginnt eine Karriere am 1. Januar 1963, in einem eigenen Spielstand (<see cref="NeuerSpielstand"/>). Solange eine einzelne Tour läuft, geht es nicht, denn ein Spielstand ist entweder eine Tour oder eine Karriere.
    /// </summary>
    public Karrierewelt BeginneKarriere(Karriereangaben? angaben = null)
    {
        if (Karrierewelt is null && (Werte.TourLaeuft || Bergtour is not null || Expedition is not null || Marsch is not null || Abenteuer is not null)) throw new InvalidOperationException("Es läuft noch eine einzelne Tour, erst NeuerSpielstand rufen");
        Karrierewelt = Karrierewelt.Neu(this, angaben ?? new());
        HalteLeute();
        Seiten.Karriere.Karriereseiten.MeldeAn(this);
        return Karrierewelt;
    }

    /// <summary>Eine Tour in der Karriere räumt am Ende ihre Leute aus der Kartei, so wie jede. Wer zur Welt gehört, bleibt.</summary>
    private void HalteLeute() { Kartei.Bleibt = nr => Karrierewelt?.Bestand.Finde(nr) is not null; KriegHier = () => Karrierewelt is { SpielerAmBerg: { } f } k && k.Zeit.Sicherheit(f.Ziel, k.Heute) == Unsicherheit.Krieg; }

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
        KarriereNachspiel(); KarriereFolgtDemBerg();
        k.Verteiler.Schritt(() => k.Zeit.BeendeBerg(fahrt, ergebnis));
    }

    /// <summary>
    /// Der Spieler ist am Berg gestorben: Die anderen bringen die Tour oder Expedition ohne ihn zu Ende, und was sie dabei erfahren, hebt die Karriere auf. Gezeigt wird es erst, wenn er das Beenden wählt (Anfrage 98).
    /// Wer das <see cref="Bergergebnis"/> zusammenstellt, ruft es vorher, damit auch zählt, was nach seinem Tod geschah. Sonst ruft es <see cref="KarriereVomBerg"/>.
    /// </summary>
    public void KarriereNachspiel()
    {
        if (Karrierewelt is not { SpielerAmBerg: not null, Seiten: Seiten.Karriere.Seitenthema s } k || s.Nachspiel.Count > 0 || Bergtour is null && Expedition is null || !Koerper(k.Spieler).Tot) return;
        s.MerkeNachspiel(Nachspieltexte(k.Spieler));
    }
    internal void VergissKarriere() { Karrierewelt = null; Kartei.Bleibt = null; KriegHier = null; }

    /// <summary>Beim Weiterspielen mit einer neuen Figur dieselbe Wahl der Themen wie vorher, sonst alle echten.</summary>
    private Themenwahl? _naechsteWahl;
    internal Karrierewelt SpielerWechselt(int neu)
    {
        var k = Karrierewelt!; int alt = k.Spieler; var s = Speicherstand();
        // Erst als Text, denn im Speicher stehen manche Zahlen noch in einer anderen Größe als in der Datei
        var stand = JsonNode.Parse(s.Stand.ToJsonString())!.AsObject(); var welt = stand[KarriereImStand]!.AsObject(); welt["spieler"] = neu; welt["fragen"]!["offen"] = new JsonArray(); welt["rueckblick"] = new JsonArray(); welt.Remove("halte");
        _naechsteWahl = k.Wahl; s.Stand = stand; try { Uebernehme(s); } finally { _naechsteWahl = null; }
        Karrierewelt!.SpielerWechselt(alt); return Karrierewelt;
    }

    private void SpeichereKarriere(JsonObject stand) { if (Karrierewelt is { } k) stand[KarriereImStand] = k.Speichern(); }

    private void LadeKarriere(JsonObject stand)
    {
        Karrierewelt = stand[KarriereImStand] is JsonObject o ? Karrierewelt.Laden(this, o, _naechsteWahl) : null;
        if (Karrierewelt is null) { Kartei.Bleibt = null; KriegHier = null; return; }
        HalteLeute();
        Seiten.Karriere.Karriereseiten.MeldeAn(this);
    }
}
