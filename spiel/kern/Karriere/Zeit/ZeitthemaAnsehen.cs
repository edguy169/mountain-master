using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Zeit;

// Zuhause die Karte eines Bergs aufschlagen, um eine Tour zu planen oder eine Linie zu malen (WM-SEITEN B)
public sealed partial class Zeitthema
{
    public string KarteVon(string ziel) => Regal.KarteVon(ziel) ?? "";
    public bool HatKarte(string ziel) => Karriereregeln.IstAbenteuer(ziel) ? K.Kern.Abenteuerliste.Any(x => x.Ziel == ziel) : K.Fern.InDerWelt(ziel) && Regal.KarteVon(ziel) is { } karte && Karten.GibtEs(karte);
    public bool ZeigeBerg(string ziel)
    {
        if (_hier.Length > 0 || K.SpielerAmBerg is not null || Regal.KarteVon(ziel) is not { } karte || !Karten.GibtEs(karte)) return false; var geladen = Karten.Hole(karte); if (geladen.Gelaende is not { } g) return false;
        var k = K.Kern; if (k.Gelaende?.Ordner != karte) k.Uebernimm(geladen.Massiv!, g.Mit(Geschichte(g.Grund))); k.BaueWelt(Math.Clamp(K.Heute.Year, Weltjahr.Erstes, Weltjahr.Letztes), K.Saat, ziel); if (K.SpielerLebt) KennenDieGegend(new[] { K.Spieler }); return true;      // was er zuhause auf der Karte schon kennt (F19)
    }
}
