using System.Text.Json.Nodes;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

/// <summary>Was der Rechenkern über die Welt am Berg hält (S1).</summary>
public sealed partial class Spielkern
{
    /// <summary>Die Welt der laufenden Tour, null solange keine begonnen hat.</summary>
    public WeltAmBerg? Welt { get; private set; }

    /// <summary>
    /// Baut die Welt für eine Tour in der betretenen Gegend (<see cref="Betrete(string)"/>). Ohne Saat wird das Wetter dieser Welt ausgewürfelt.
    /// </summary>
    public WeltAmBerg BaueWelt(int jahr, long? saat = null, string? ziel = null)
    {
        if (Daten is null || Gelaende is null) throw new InvalidOperationException("Erst eine Gegend betreten");
        BenenneStellen(jahr); return Welt = new WeltAmBerg(Daten, Gelaende, jahr, saat ?? Wuerfel.RandInt(1, int.MaxValue), ziel);
    }

    private void SpeichereWelt(JsonObject stand)
    {
        if (Welt is not { } w) return; var o = w.Speichern(); if (w.Gelaende.Geschichte is { } g) o["geschichte"] = g.Speichern(); stand[WeltAmBerg.ImStand] = o;
    }

    /// <summary>Stellt die Welt aus dem Spielstand her. Dazu wird die Gegend betreten, wenn sie es nicht schon ist.</summary>
    private void LadeWelt(JsonObject stand)
    {
        if (stand[WeltAmBerg.ImStand] is not JsonObject o) { Welt = null; return; }
        try { LadeWeltAus(o); }
        catch (Exception e) when (e is NullReferenceException or InvalidOperationException or FormatException or InvalidDataException or EndOfStreamException or ArgumentException or KeyNotFoundException or IndexOutOfRangeException)
        { throw new SpielstandException(e, "spielstand.kaputt", ("grund", e.Message)); }
    }

    private void LadeWeltAus(JsonObject o)
    {
        string gegend = o["gegend"]!.GetValue<string>();
        if (Gelaende?.Ordner != gegend)
        {
            var b = Betrete(gegend);
            if (Gelaende is null) throw new SpielstandException("welt.gegend_fehlt", ("gegend", gegend), ("meldungen", b.Meldungen.Count));
        }
        // Welche Routen und Rekorde hier gelten, steht dabei. Ohne Eintrag gilt die echte Geschichte
        var g = o["geschichte"] is JsonObject x ? Gelaende!.Mit(Weltgeschichte.Laden(x)) : Gelaende!.Grund; if (!ReferenceEquals(g, Gelaende)) Gelaende = g;
        Welt = WeltAmBerg.Laden(o, Daten!, Gelaende!); BenenneStellen(Welt.Jahr.Jahr);
    }

    private Stellennamen? _stellennamen; private Datenbestand? _stellenAus;
    /// <summary>Stellen am Berg, die nach Menschen heißen, für alle Karten.</summary>
    public Stellennamen Stellennamen { get { if (!ReferenceEquals(_stellenAus, Daten)) (_stellennamen, _stellenAus) = (new Stellennamen(Daten!["stellen"]), Daten); return _stellennamen!; } }
    /// <summary>In der Karriere stehen die Namen in der Geschichte dieser Welt, bei einer einzelnen Tour gilt das echte Jahr. Auf einem Etappenblatt zeigt niemand Namen.</summary>
    private void BenenneStellen(int jahr)
    {
        if (Gelaende is not { } g || Blatt is not null) return; var namen = g.Geschichte?.Stellen ?? Stellennamen.FuerJahr(g.Ordner, jahr); if (g.Geschichte is null) g.Umbenannt(namen); Bergnamen.Merke(g.Ordner, namen.Values);
    }
}
