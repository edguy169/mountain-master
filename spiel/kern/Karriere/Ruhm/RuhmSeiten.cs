namespace MountainMaster.Kern.Karriere.Ruhm;

// Was die Seiten über das Thema noch wissen müssen (WM-SEITEN Teil C). Hier wird nur gefragt
public sealed partial class Ruhmthema
{
    /// <summary>Kam diese Tour beim Spieler in die Zeitung? Dieselben Hürden wie in <see cref="Drucke"/>: Bekannte immer, sonst nach dem Wert und danach, wie weit weg es war (P194).</summary>
    public bool KamInDieNews(Toureintrag t)
    {
        if (!K.SpielerLebt) return true; var leute = t.Oben.Concat(t.Dabei).ToArray(); if (leute.Any(w => w == K.Spieler || K.Beziehungen.Kennt(K.Spieler, w)) || t.Tote.Count > 0) return true;
        if ((_chronikAm.GetValueOrDefault(t.Ziel) ?? Keine).Any(i => _chronik[i].Tag == t.Tag && _chronik[i].Wer.Any(leute.Contains))) return true;
        return t.Wert >= _huerdeTour[Wo(new Ereignis(0, t.Tag, Newsart.Tour, TextRef.Von(""), t.Ziel, leute, t.Wert, false, false, true))];
    }
}
