using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Leiten;

// Wovon außer dem Ziel abhängt, wie viel Gefahr einer in Kauf nimmt (P170, P297): neue Route, Rekord, Rivalen, Leute, die zusehen
public sealed partial class Expedition
{
    /// <summary>Ist es eine neue Route oder eine Erstbesteigung? Abenteuerlustige nehmen dann mehr in Kauf.</summary>
    public bool Neuland { get; internal set; }
    /// <summary>Wäre der Gipfel ein Rekord, also der erste überhaupt, auf dieser Route, ohne Flasche oder im Winter (P127)?</summary>
    public bool Rekord { get; internal set; }
    /// <summary>Ist ein Team am selben Berg, das dasselbe will und es nur einer bekommen kann (P285)?</summary>
    public Func<Expedition, bool>? RivaleDa { get; set; }
    /// <summary>Ist gerade einer von ihnen weiter oben, als unser letztes Lager steht?</summary>
    public Func<Expedition, bool>? RivaleVorne { get; set; }
    /// <summary>Ist auf der Etappe ab diesem Lager jemand von außerhalb in Sicht oder Rufweite?</summary>
    public Func<Expedition, int, bool>? ZuschauerBei { get; set; }

    /// <summary>Ein Rivale am selben Berg oder ein Rekord spornt Wetteifernde an. ANNAHME: Neu ist die Route und offen der Rekord nur, bis die Ersten aus dem eigenen Team oben waren.</summary>
    /// <param name="von">Um die Etappe ab diesem Lager geht es.</param>
    private Zielumstand Umstand(Expeditionsteilnehmer x, int von, bool mehrAlsHalb = false)
    {
        var w = x.M.Wesen; bool offen = Gipfel.Count == 0;
        return new Zielumstand(x.M.Ziel, Neuland && offen, mehrAlsHalb, w.Hat(Wesen.Wetteifernd) && (Rekord && offen || RivaleDa?.Invoke(this) == true), w.Hat(Wesen.Stolz | Wesen.Bescheiden) && ZuschauerBei?.Invoke(this, Math.Clamp(von, 0, Letztes)) == true, x.M.Familie, x.M.NachScheitern);
    }
}
