using System.Text.Json.Nodes;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Leiten;

/// <summary>Wem eine Expedition gehört. Daran hängt, was nach dem ersten Gipfel geschieht (EICHEN-N Punkt 1).</summary>
public enum Traegerschaft : byte
{
    /// <summary>Freunde auf eigene Rechnung: Jeder entscheidet selbst.</summary>
    Freunde,
    /// <summary>Ein Verein, ein Staat oder ein Geldgeber: Mit dem ersten Gipfel ist das Ziel erreicht.</summary>
    Auftraggeber,
    /// <summary>Eine Firma mit zahlenden Gästen: Jeder Gast bekommt seinen Versuch.</summary>
    Firma,
}

// Was jeder für sich selbst will, und was nach dem ersten Gipfel und nach einem gescheiterten Versuch geschieht (EICHEN-N Punkte 1 bis 4)
public sealed partial class Expedition
{
    private readonly Traegerschaft _gehoert;
    /// <summary>Wem die Expedition gehört. Wer für andere leitet, nimmt immer die Besten (P236).</summary>
    public Traegerschaft Gehoert { get => _gehoert; init { _gehoert = value; if (value == Traegerschaft.Auftraggeber) NurDieExpedition = true; } }

    /// <summary>Der Spieler leitet und hat nach dem ersten Gipfel gesagt, dass es weitergeht.</summary>
    /// <summary>Der letzte Tag, an dem die Genehmigung gilt, null ohne eine oder für die ganze Saison. Danach schickt der Begleiter alle hinunter, auch wenn jemand gerade zum Gipfel will (WM-FUNDE 1).</summary>
    public DateOnly? GiltBis { get; internal set; }
    private bool _weiterNachGipfel, _nachGipfelGefragt;
    /// <summary>Der Auftrag ist erfüllt, und der Leiter schickt von sich aus keinen mehr los.</summary>
    public bool AuftragErfuellt => Gehoert == Traegerschaft.Auftraggeber && Gipfel.Count > 0 && !_weiterNachGipfel;
    /// <summary>Weiß man nicht, wer Gast ist, sind es alle außer dem Leiter.</summary>
    private bool IstGast(Expeditionsteilnehmer x) => x.Gast || x.Nummer != Leiter && !x.Hochtraeger && Leute.All(l => !l.Gast);

    /// <summary>Gäste einer Firma tragen keine Lasten und arbeiten nicht am Weg. Sie gehen nur zum Anpassen und zum Gipfel, im Rucksack haben sie ihre eigenen Sachen. Alles andere machen Führer und Hochträger (FIX-18, entschieden am 02.01.2027).</summary>
    public bool NurGast(Expeditionsteilnehmer x) => Gehoert == Traegerschaft.Firma && x.Gast;
    private static bool IstLastarbeit(Tagwerk was) => was is Tagwerk.WegVorbereiten or Tagwerk.LastenTragen or Tagwerk.SeilePruefen or Tagwerk.Abbauen;
    /// <summary>Darf der Leiter ihm das auftragen?</summary>
    public bool DarfArbeiten(Expeditionsteilnehmer x, Tagwerk was) => !NurGast(x) || !IstLastarbeit(was);

    /// <summary>Darf er nach den Regeln dieser Expedition noch hinauf, und will er? Ob er sich den Weg heute zutraut, steht in <see cref="TrautSich"/>.</summary>
    private bool DarfHinauf(Expeditionsteilnehmer x)
    {
        // FIX-17: Nach dem Gipfel geht nur noch, was geplant war: die zweite Gipfelgruppe, und wem ein Platz versprochen ist
        if (x.HatGenug) return false; if (Gehoert == Traegerschaft.Firma && !x.Gast && !x.Erlaubt && Leute.Any(NurGast)) return false; /* eine Firma bringt ihre Gäste hinauf, ein Führer geht mit ihnen, siehe GastFuehrer (FIX-18) */ if (Gipfel.Count == 0 || _weiterNachGipfel) return true;
        return Gehoert switch
        {
            // Wem ein Platz versprochen ist, der bekommt ihn einmal. Wer schon oben steht, geht im selben guten Wetter, siehe Nachruecken
            Traegerschaft.Auftraggeber => (x.Versprochen || x.Erlaubt) && x.Angriffe == 0,
            Traegerschaft.Firma => x.Erlaubt || IstGast(x) && x.Angriffe == 0,
            // Gezählt werden nur die Gruppen, die oben waren. Sonst verbrauchte ein gescheiterter Versuch den Platz der zweiten Gruppe (FIX-18)
            _ => Umgekehrt.Count(g => g == Umkehrgrund.Keiner) < Math.Max(1, Plan.Gipfelgruppen) || (x.Versprochen || x.Erlaubt) && x.Angriffe == 0,
        };
    }
    /// <summary>
    /// FIX-17: Auf eine weitere Gruppe wird nur gewartet, wenn das Wetter bald passt. Bald heißt: die Ruhetage und so weit, wie die Vorhersage reicht, gezählt seit dem letzten Gipfel.
    /// </summary>
    private bool WartetZuLange() => Gipfel.Count > 0 && !_weiterNachGipfel && Heute.DayNumber - Gipfel.Max(g => g.Tag).DayNumber > (int)L.Ruhetage + VorhersageTage;
    private const int VorhersageTage = 8;
    /// <summary>Vier Ruhetage nach einem Versuch, für jeden, der oben war (P177).</summary>
    private bool RuhtNachVersuch(Expeditionsteilnehmer x) => TagNr < x.LetzterAngriff + (int)L.Ruhetage;
    /// <summary>Er hat mehr als die Hälfte des Wegs hinter sich, wenn er auf dieser Etappe ist. Das zählt für Sture.</summary>
    private bool UeberHalb(int etappe) => 2 * etappe > Letztes;

    /// <summary>
    /// Trägt er diesen Weg heute mit? Gezählt wird Stück für Stück, von Lager zu Lager, und das gefährlichste entscheidet (P170). Es gilt seine eigene Grenze mit seinem eigenen Charakter, ob er leitet oder nicht.
    /// Das Wetter zählt hier nicht, darüber entscheidet die Vorhersage. Gerechnet wird ausgeruht, wie beim Leiter bisher.
    /// </summary>
    /// <param name="los">Geht es gleich los, zählt auch, was die Kälte unterwegs anrichtet. Ohne Uhrzeit ist es ein Blick von weit weg, dann weiß das noch keiner.</param>
    private bool TrautSich(Expeditionsteilnehmer x, int von, int bis, double? los = null)
    {
        var p = Jetzt(x); p.Energie = 80;
        for (int i = von; i < bis; i++)
        {
            var b = Berg.Etappe(i, Heute, i == Letztes && MitFlasche(x)); bool seile = i < Math.Min(Fest, NaechstesLager - 1);
            if (E.Gefahr(p, Sicht(b, p, 2, seile) with { Wetter = Bergwetter.Gut, KaltDanach = los is { } uhr ? KaltNach(x, i, uhr, b.Auf(Tempo(x)), 0, false) : default }) > E.Grenze(p, Umstand(x, i, UeberHalb(i)))) return false;
        }
        return true;
    }

    /// <summary>Wie schlimm ihm die Kälte auf diesem Stück zusetzen wird (EICHEN-N Punkt 7): hinauf und wieder hinunter, zu der Uhrzeit und in der Höhe, in der er dann ist.</summary>
    private Kaeltefolge KaltNach(Expeditionsteilnehmer x, int etappe, double los, double hinauf, double hinunter, bool luft)
    {
        double a = HoeheVon(etappe), z = HoeheVon(etappe + 1); return K.KaltNach(x.M.Koerper, hinauf + hinunter, Kaelteort.Unterwegs, h => { double uhr = los + h, weit = h <= hinauf ? h / Math.Max(.01, hinauf) : 1 - (h - hinauf) / Math.Max(.01, hinunter); int tag = (int)Math.Floor(uhr / 24); return Berg.Luft(a + (z - a) * Math.Clamp(weit, 0, 1), Heute.AddDays(tag), uhr - 24 * tag); }, Berg.MerktStunden(x.M.Koerper.Koennen(Faehigkeit.Risiko)), luft);
    }

    /// <summary>
    /// Nach dem Versuch fragt sich jeder, der nicht oben war, ob er noch einmal will (P225): Verfassung, Körper und Zeit. Wer nicht mehr will, hilft unten weiter mit. Der Spieler wird gefragt.
    /// </summary>
    private void FragtNachVersuch(Gipfelangriff an)
    {
        foreach (var x in an.Leute.Select(Von).Where(x => x.Da)) { x.LetzterAngriff = TagNr; x.Angriffe++; }
        foreach (var x in Da.Where(x => !x.Hochtraeger && !x.WarOben && !x.BleibtUnten && !x.HatGenug).ToArray())
        {
            if (!an.Leute.Contains(x.Nummer) && !an.Geschafft) continue; bool will = WillNoch(x);
            if (x.M.Spieler) { if (x.Nummer != Leiter && !AuftragErfuellt) FragtIhn(x, Mitmachgrund.NachVersuch, will ? Mitmachen.MachtMit : Mitmachen.BleibtUnten); }
            else if (!will) { x.HatGenug = true; Melde("berg.wer_macht_weiter", 10, x.Wo, new[] { x.Nummer }).Mit(("antwort", "hat_genug")); }
        }
    }
    /// <summary>Er geht aus dem Gipfelteam, die anderen gehen weiter. Auch für ihn war es ein Versuch.</summary>
    private void SteigtAus(Expeditionsteilnehmer x) { x.LetzterAngriff = TagNr; x.Angriffe++; if (!x.Hochtraeger && !x.M.Spieler && !WillNoch(x)) x.HatGenug = true; }
    /// <summary>
    /// Auf dem Weg zum Gipfel, am Morgen in einem Lager: Ist das nächste Stück dem Leiter heute zu gefährlich, wartet das Team, so lange die Höhe es zulässt (P177). Traut sich nur einer nicht, steigt er aus, und die anderen gehen weiter, wenn es noch zwei sind.
    /// </summary>
    private bool WegZuGefaehrlich(Gipfelangriff an, Expeditionsteilnehmer[] team, int wo)
    {
        an.Gefaehrlich = false; if (Berg.Wetter(Heute) == Phase.Sturm || Chef.M.Spieler && SelbstEinteilen) return false; double los = Aufbruch(team.ToList(), wo, wo + 1); var nein = team.Where(x => x.Wo == wo && !x.Hochtraeger && !x.M.Spieler && !TrautSich(x, wo, wo + 1, los)).ToArray(); int reicht = Allein || Leute.Count == 1 ? 1 : 2;
        if (TrautSich(Chef, wo, wo + 1, los) && (nein.Length == 0 || team.Length - nein.Length >= reicht)) { an.GefahrGewartet = 0; if (nein.Length == 0) return false; foreach (var x in nein) { SteigtAus(x); Melde("berg.umkehr", 7, wo, werte: new[] { Ort(wo + 1) }, dazu: new[] { x.Nummer }).Mit(("grund", Umkehrgrund.Verhaeltnisse)); } an.Leute = an.Leute.Where(n => nein.All(x => x.Nummer != n)).ToArray(); return false; }
        an.Gefaehrlich = true; double essen = wo == 0 ? 99 : Lager[wo].Rationen / Math.Max(1, team.Length); if (L.WieLangeWarten(HoeheVon(wo), essen) is { } t && ++an.GefahrGewartet > Math.Min(t, UntenHoechstens)) { an.Zurueck = true; an.Grund = Umkehrgrund.Verhaeltnisse; } return true;
    }
    /// <summary>Will er selbst noch einmal, mit dem, was er jetzt von sich und vom Berg weiß?</summary>
    private bool WillNoch(Expeditionsteilnehmer x)
    {
        var p = Jetzt(x); var b = Berg.Etappe(Letztes, Heute, MitFlasche(x)); if (Umplanen is not { } u) return L.FitFuerGipfel(p, x.M.Koerper.Obergrenze);
        // Wie lange es noch reicht, prüft der Leiter für alle. Was man unten auskurieren kann, entscheidet sich bis zum nächsten Mal
        return u.NochEinmal(p, x.M.Koerper.Obergrenze, x.M.Ziel, TageUebrig, GipfelWeg.Length + 3, 0, Math.Max(0, Als(x, b).ZuSchwer), Frei == false) is Versuchsende.Keines or Versuchsende.ZeitUm;
    }

    /// <summary>
    /// Der Auftrag ist erfüllt. Hinauf darf noch, wer schon in einem der beiden oberen Lager steht und im selben guten Wetter gehen kann. Er muss zu zweit sein, wie jede Seilschaft.
    /// </summary>
    private bool Nachruecken(Gipfelangriff an)
    {
        if (!AuftragErfuellt || !an.Geschafft || Letztes < 1 || Chef.M.Spieler || !Gipfelwetter) return false;
        var vh = Berg.Gipfelvorhersage(Heute, 2, 1, Chef.M.Koerper.Koennen(Faehigkeit.Risiko)); int ab = Math.Max(1, Letztes - 1); var b = Berg.Etappe(Letztes, Heute, Plan.Flaschen);
        var nach = Da.Where(x => !x.Hochtraeger && !x.WarOben && !x.HatGenug && !an.Leute.Contains(x.Nummer) && x.Wo >= ab && (x.Wo == Letztes || vh[1] == Phase.Gut) && !x.BleibtUnten && !Schwer(x) && x.M.Koerper.Hoehenkrankheit < P.Hoehe.Kopfweh && HaeltFuerMoeglich(x) && P.Gipfel.KommtInFrage(Als(x, b)) && Kosten(x, b.Auf(Tempo(x)), b.Ab(Tempo(x)), b) < x.M.Koerper.Energie && TrautSich(x, x.Wo, Letztes + 1)).ToArray();
        if (nach.Length < 2) return false; Los(Nr(nach), Array.Empty<int>()); Angriff!.Aufgebrochen = true; foreach (var x in nach) Melde("berg.gipfelteam", 7, x.Wo, new[] { x.Nummer }).Mit(("leute", nach.Length), ("mit", nach.First(o => o != x).Nummer)); return true;
    }

    /// <summary>
    /// Ein Gast oder einer, dem ein Platz versprochen ist, ist als Einziger übrig. Er geht nicht allein: Ein Führer oder Hochträger begleitet ihn, der ausgeruht ist und die Höhe am besten verträgt. null, wenn keiner kann.
    /// </summary>
    /// <param name="bald">Es reicht, wenn nach den Ruhetagen einer könnte.</param>
    private Expeditionsteilnehmer? Begleiter(Expeditionsteilnehmer x, bool bald = false) => Gipfel.Count == 0 || !(x.Versprochen || x.Erlaubt || Gehoert == Traegerschaft.Firma && IstGast(x)) ? null
        : Da.Where(o => o != x && !o.BleibtUnten && !Schwer(o) && L.FitFuerGipfel(Jetzt(o), o.M.Koerper.Obergrenze) && (bald || KannArbeiten(o) && !RuhtNachVersuch(o) && !BrauchtRunde(o) && o.M.Koerper.Energie >= 60 && (o.Hochtraeger || TrautSich(o, 0, Letztes + 1))) && (o.Hochtraeger || o.WarOben && !IstGast(o) || Gehoert != Traegerschaft.Firma && o.WarOben)).MaxBy(o => o.M.Koerper.Koennen(Faehigkeit.Hoehe));

    /// <summary>Wer Gäste einer Firma zum Gipfel führt: ein ausgeruhter Führer, der Spieler zuerst, sonst ein Hochträger. Allein schickt eine Firma ihre Gäste nie hinauf (FIX-18, ANNAHME: einer je Gruppe).</summary>
    private Expeditionsteilnehmer? GastFuehrer() => Da.Where(o => !NurGast(o) && !o.BleibtUnten && !Schwer(o) && L.FitFuerGipfel(Jetzt(o), o.M.Koerper.Obergrenze) && KannArbeiten(o) && !RuhtNachVersuch(o) && !BrauchtRunde(o) && o.M.Koerper.Energie >= 60 && (o.Hochtraeger || o.M.Spieler || TrautSich(o, 0, Letztes + 1)))
        .OrderByDescending(o => o.M.Spieler).ThenBy(o => o.Hochtraeger).ThenByDescending(o => o.M.Koerper.Koennen(Faehigkeit.Hoehe)).FirstOrDefault();

    /// <summary>Kann der Spieler den Leiter fragen, ob er trotzdem noch hinauf darf? Nur, wenn es nach den Regeln dieser Expedition für ihn vorbei ist.</summary>
    public bool DarfFragen(int wer) => Stand == Expeditionsstand.Laeuft && !ZiehtAb && wer != Leiter && Von(wer) is { Da: true, WarOben: false, BleibtUnten: false, HatGenug: false, Hochtraeger: false, Gefragt: false } x && !DarfHinauf(x);
    /// <summary>Er fragt, ob er noch hinauf darf. Der Leiter urteilt wie bei jeder Meldung zum Gipfelteam, verglichen mit ihm selbst, denn es nimmt niemandem den Platz weg (P236). Gefragt wird einmal.</summary>
    public (bool Ja, Absagegrund Grund) FragtNachGipfel(int wer)
    {
        if (!DarfFragen(wer)) return (false, Absagegrund.Keiner); var x = Von(wer); x.Gefragt = true; var b = Berg.Etappe(Letztes, Heute, MitFlasche(x)); var a = Als(x, b); double w = Gipfelwahl.Wert(a, b.Eis);
        var (chance, grund) = P.Gipfel.SagtJa(a, w, w, Jetzt(Chef).Vertrauen(Jetzt(x))); bool ja = chance > 0 && _w.Random() < chance; x.Erlaubt = ja; Melde(ja ? "berg.melden_ja" : "berg.melden_nein", 8, x.Wo, new[] { Leiter }).Mit(("grund", ja || grund == Absagegrund.Keiner ? null : grund), ("wofuer", "gipfel"), ("um_wen", x.Nummer)); return (ja, ja ? Absagegrund.Keiner : grund);
    }

    private JsonNode SpeichereWillen() => new JsonArray((int)Gehoert, _weiterNachGipfel ? 1 : 0, _nachGipfelGefragt ? 1 : 0, _essenBleibt, GiltBis?.DayNumber ?? 0);
    private void LadeWillen(JsonNode? n) { if (n is not JsonArray a) return; (_weiterNachGipfel, _nachGipfelGefragt) = (a[1]!.GetValue<int>() != 0, a[2]!.GetValue<int>() != 0); if (a.Count > 3) _essenBleibt = a[3]!.GetValue<int>(); if (a.Count > 4 && a[4]!.GetValue<int>() is > 0 and var gilt) GiltBis = DateOnly.FromDayNumber(gilt); }
}
