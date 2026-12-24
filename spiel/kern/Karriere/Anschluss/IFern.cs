namespace MountainMaster.Kern.Karriere;

/// <summary>Eine Route oder mögliche Linie an einem Ziel, wie man sie ohne Karte kennt (P222).</summary>
/// <param name="Bekannt">Nein bei einer möglichen Linie, die noch niemand geklettert ist.</param>
/// <param name="Jahr">Jahr der ersten Begehung, 0 wenn unbekannt.</param>
public sealed record Fernroute(string Id, string Name, bool Bekannt, int Jahr);

/// <summary>
/// Anschluss für ferne Touren (WM-E, P345): rechnet eine Fahrt ohne Karte, ein Wurf je Etappe, und hält, was sich an den Routen der Welt geändert hat. Fragt und benutzt es vor allem Thema 1.
/// </summary>
public interface IFern
{
    // ---- Fragen ----
    /// <summary>Gibt es für dieses Ziel schon ein Etappenblatt?</summary>
    bool HatBlatt(string ziel);
    /// <summary>Was es an diesem Ziel heute gibt, bekannte Routen zuerst.</summary>
    IReadOnlyList<Fernroute> Routen(string ziel);

    // ---- Bitten ----
    /// <summary>Rechnet diese Fahrt, die heute am Berg ankommt, bis zum Ende des Rückmarschs. Ist sie fertig, ruft es <see cref="IZeit.BeendeBerg"/>, an dem Tag, an dem es so weit ist.</summary>
    void Rechne(Fahrt f);
}
