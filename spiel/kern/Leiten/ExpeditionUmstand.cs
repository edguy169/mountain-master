using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Leiten;

// Wovon außer dem Ziel abhängt, wie viel Gefahr einer in Kauf nimmt (P170, P297): neue Route, Rekord, Rivalen, Leute, die zusehen
public sealed partial class Expedition
{
    private bool _neuland, _rekord;
    /// <summary>Ist es eine neue Route oder eine Erstbesteigung? Abenteuerlustige nehmen dann mehr in Kauf. ANNAHME: Neu ist sie nur, bis die Ersten aus dem eigenen Team oben waren, dasselbe gilt für den Rekord.</summary>
    public bool Neuland { get => _neuland && Gipfel.Count == 0; internal set => _neuland = value; }
    /// <summary>Wäre der Gipfel ein Rekord, also der erste überhaupt, auf dieser Route, ohne Flasche oder im Winter (P127)?</summary>
    public bool Rekord { get => _rekord && Gipfel.Count == 0; internal set => _rekord = value; }
    /// <summary>Ist ein Team am selben Berg, das dasselbe will und es nur einer bekommen kann (P285)?</summary>
    public Func<Expedition, bool>? RivaleDa { get; set; }
    /// <summary>Ist gerade einer von ihnen weiter oben, als unser letztes Lager steht?</summary>
    public Func<Expedition, bool>? RivaleVorne { get; set; }
    /// <summary>Ist auf der Etappe ab diesem Lager jemand von außerhalb in Sicht oder Rufweite?</summary>
    public Func<Expedition, int, bool>? ZuschauerBei { get; set; }

    /// <summary>Halten die Leute von heute das, was sie vorhaben, überhaupt für möglich (P195, P242)? Ohne gibt es keinen Block im Kopf.</summary>
    /// <remarks>Gefragt wird mit wahr, wenn es ohne Flasche zum Gipfel gehen soll.</remarks>
    public Func<Expedition, bool, bool>? GiltAlsUnmoeglich { get; set; }
    /// <summary>Reicht dem Leiter das Geld für doppelten Lohn an diese Hochträger? Beim zweiten Mal, mit wahr, zahlt er ihn (Konzept Geld wird knapp, WM-FUNDE K C12). Ohne Karriere kostet es nichts.</summary>
    internal Func<Expedition, IReadOnlyList<Kletterer>, bool, bool>? DoppelterLohn { get; set; }
    /// <summary>Ab diesem Vertrauen zum Leiter machen sie trotzdem mit, wenn der daran glaubt.</summary>
    public double GlaubeVertrauenAb { get; set; } = 60;
    private static bool Visionaer(Expeditionsteilnehmer x) => x.M.Spieler || x.M.Wesen.Hat(Wesen.Visionaer);
    /// <summary>Glaubt er, dass man so auf den Gipfel kommt, oder vertraut er wenigstens dem Leiter genug, der daran glaubt?</summary>
    public bool HaeltFuerMoeglich(Expeditionsteilnehmer x) => GiltAlsUnmoeglich?.Invoke(this, !MitFlasche(x)) != true || Visionaer(x) || x != Chef && Visionaer(Chef) && Jetzt(x).Vertrauen(Jetzt(Chef)) >= GlaubeVertrauenAb;

    /// <summary>Wer unsicher ist, traut sich nach einer gescheiterten Expedition weniger, bis wieder eine Tour klappt (P297). ANNAHME: Geklappt hat sie für alle, wenn einer aus dem Team oben war. Geht es noch zu einem kleineren Ziel, entscheidet erst das.</summary>
    private void MerkeAusgang() { if (Stand is Expeditionsstand.Laeuft or Expeditionsstand.KleineresZiel) return; MerkeWort(); foreach (var x in Leute) if (x.M.Lebt && !x.Hochtraeger) x.M.Koerper.NachScheitern = Gipfel.Count == 0; }

    private bool _amWetter, _gemerkt;
    /// <summary>P130: Wer oben stand, weil der Leiter sein Wort gehalten hat, dankt es ihm. Kam keiner hinauf, weil das Wetter nicht mitspielte, nimmt es niemand übel.</summary>
    private void MerkeWort()
    {
        if (_gemerkt) return; _gemerkt = true;                                          // das Ende wird am selben Tag zweimal angesehen
        foreach (var x in Leute) if (x.Versprochen && x.WarOben && x.Nummer != Leiter) Folge(Leiter, x.Nummer, Folgeart.WortGehalten);
        if (Leute.Any(x => x.WarOben)) return;
        var grund = Stand == Expeditionsstand.KriseOhneAusweg && Lager[0].Rationen < .05 * Da.Count() ? Umkehrgrund.Vorraete : Umgekehrt.LastOrDefault();      // im Basislager ist das Essen ausgegangen
        if (grund is Umkehrgrund.ZuSpaet or Umkehrgrund.Vorraete) { EigeneFehler(grund); return; }
        if (!_amWetter && grund != Umkehrgrund.Verhaeltnisse) return;
        var da = Da.ToArray(); for (int i = 0; i < da.Length; i++) for (int j = i + 1; j < da.Length; j++) Folge(da[i].Nummer, da[j].Nummer, Folgeart.AmWetterGescheitert);
    }
    /// <summary>
    /// Keiner war oben, und zuletzt sind sie umgekehrt, weil es zu spät war oder die Vorräte nicht reichten. Das hängt am Leiter, am Wetter ist keiner schuld. Nur wer glaubt, dass er falsch entschieden hat, trägt es ihm nach (P130).
    /// </summary>
    private void EigeneFehler(Umkehrgrund grund)
    {
        if (_bez is null || !Chef.Da) return; bool jemand = false;
        foreach (var x in Da.Where(x => x.Nummer != Leiter)) if (_w.Random() < Erkennt(x.M.Koerper.Koennen(Faehigkeit.Risiko)) || Jetzt(x).Vertrauen(Jetzt(Chef)) < _bez.R.UnschuldigAb) { Folge(x.Nummer, Leiter, Folgeart.GescheitertDurchFehler); jemand = true; }
        if (jemand) Melde("berg.gescheitert_fehler", 18, 0, new[] { Leiter }).Mit(("grund", grund));
    }
    /// <summary>
    /// Nach dem Gipfel zeigt sich, wer recht hatte: Ist von denen, die weitergingen, einer tot oder verletzt, die Umgekehrten, sonst die anderen. Nahm einer alle über die Zeit mit und es ging schief, trifft es ihn.
    /// </summary>
    private void RechtBehalten(IReadOnlyList<Expeditionsteilnehmer> weiter, IReadOnlyList<Expeditionsteilnehmer> zurueck, Expeditionsteilnehmer? ueberzogen)
    {
        bool schief = weiter.Any(x => !x.M.Lebt || Koerperregeln.Schlimmste(x.M.Koerper) >= Stufe.Mittel);
        if (ueberzogen is not null)
        {
            if (!schief) Folge(ueberzogen.Nummer, Leiter, Folgeart.AbspracheGebrochenGutGegangen);
            else foreach (var x in weiter) Folge(ueberzogen.Nummer, x.Nummer, Folgeart.AlleInGefahr);
        }
        foreach (var a in schief ? zurueck : weiter) foreach (var b in schief ? weiter : zurueck) Folge(a.Nummer, b.Nummer, Folgeart.RechtBehalten);
    }

    /// <summary>Ein Rivale am selben Berg oder ein Rekord spornt Wetteifernde an.</summary>
    /// <param name="von">Um die Etappe ab diesem Lager geht es.</param>
    private Zielumstand Umstand(Expeditionsteilnehmer x, int von, bool mehrAlsHalb = false)
    {
        var w = x.M.Wesen; 
        return new Zielumstand(x.M.Ziel, Neuland, mehrAlsHalb, w.Hat(Wesen.Wetteifernd) && (Rekord || RivaleDa?.Invoke(this) == true), w.Hat(Wesen.Stolz | Wesen.Bescheiden) && ZuschauerBei?.Invoke(this, Math.Clamp(von, 0, Letztes)) == true, x.M.Familie, x.M.NachScheitern);
    }
}
