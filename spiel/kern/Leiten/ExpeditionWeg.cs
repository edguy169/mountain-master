using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Leiten;

// Wann eine Gruppe losgeht, wer seine Last ablegt, wie viele Flaschen gekauft werden und wer sie bekommt (P176)
public sealed partial class Expedition
{
    // ---- Aufbruch ---------------------------------------------------------------------------------------------------------------------------------------

    private const double Dunkel = 19, OhneLast = .3;
    /// <summary>
    /// Um wie viel Uhr sie losgehen: Bis 13 Uhr wollen sie da sein, durch Eisbruch und Lawinenhänge bis 9 Uhr, spätestens um 7 Uhr geht es los, und Undisziplinierte sind eine halbe Stunde zu spät.
    /// ANNAHME: Gerechnet wird je Kalendertag, wer schon am Vorabend losmüsste, geht um Mitternacht. Hinunter zählt eine Etappe mit gefährlichen Stellen ganz.
    /// </summary>
    internal double Aufbruch(IReadOnlyList<Expeditionsteilnehmer> t, int von, int bis, double last = 0, double teil = 1)
    {
        double ganz = 0, gefroren = 0, schwerste = -1; bool eis = true; var gehen = t.Where(x => x.M.Lebt).ToArray(); if (gehen.Length == 0) return 7; double tempo = gehen.Max(Tempo);
        for (int i = von; i != bis; i += Math.Sign(bis - von))
        {
            bool auf = bis > von; var b = Berg.Etappe(auf ? i : i - 1, Heute, false); double h = (auf ? b.Auf(tempo) * (1 + .34 * last) : b.Ab(tempo)) * teil; if (b.Gefroren > 0) gefroren = ganz + (auf ? Math.Min(1, b.Gefroren / b.Stunden / teil) : 1) * h; ganz += h; if (b.Schwerste > schwerste) (schwerste, eis) = (b.Schwerste, b.Eis);
        }
        var f = L.Gruppenfuehrer(gehen.Select(Jetzt).ToArray(), schwerste, Jetzt(Chef), eis); return Math.Max(0, L.Aufbruch(f, ganz, gefroren) ?? 0);
    }

    // ---- Aufgaben abgeben --------------------------------------------------------------------------------------------------------------------------------

    /// <summary>So viele Aufgaben blieben heute liegen, weil der Leiter sie nicht mehr geschafft und niemandem gegeben hat.</summary>
    public int BleibtLiegen { get; private set; }
    private static readonly FesterWurf _redetRein = new("expedition|redet_rein");
    /// <summary>
    /// Selbst schafft der Leiter am Tag zwei Aufgaben und eine halbe je Punkt Führung, andere gibt er an die, denen er vertraut. Was übrig bleibt, wird morgen gemacht. Kontrollierende reden manchmal hinein, dann bleibt es auch liegen (P176).
    /// ANNAHME: Eine Aufgabe ist jede Gruppe, die am Weg arbeitet, Lasten trägt oder Seile prüft, dazu Kranke versorgen und Flicken. Gipfelgang, Kranke hinunterbringen und wer in ein Lager umzieht, gehören zum Plan und bleiben nie liegen.
    /// </summary>
    /// <summary>Wem der Leiter heute in die Aufgabe geredet hat, mit denen, deren Arbeit deshalb liegen bleibt.</summary>
    private readonly List<(int Wem, Tagwerk Was, int[] Leute)> _hineingeredet = new();
    private void HatHineingeredet(IReadOnlyList<(int Wem, Tagwerk Was, int[] Leute)> drein, IReadOnlyDictionary<int, Tagesauftrag> heute)
    {
        foreach (var (wem, was, leute) in drein.Where(h => h.Wem != Leiter && Von(h.Wem).Da && h.Leute.All(w => !heute.TryGetValue(w, out var a) || a.Was is Tagwerk.Ruhen or Tagwerk.Frei)).DistinctBy(h => h.Wem).ToArray())
        { Folge(wem, Leiter, Folgeart.RedetHinein); Melde("berg.redet_rein", 8, Von(wem).Wo, new[] { Leiter, wem }).Mit(("arbeit", was)); }
    }
    private void GibtAb(Dictionary<int, Tagesauftrag> r)
    {
        static int Rang(Tagwerk w) => w switch { Tagwerk.KrankeVersorgen => 0, Tagwerk.WegVorbereiten => 1, Tagwerk.LastenTragen => 2, Tagwerk.SeilePruefen => 3, Tagwerk.Flicken => 4, _ => -1 };
        var aufgaben = r.Values.Where(a => Rang(a.Was) >= 0 && !a.Frei).GroupBy(a => (a.Was, a.Gruppe, a.Nach)).OrderBy(g => Rang(g.Key.Was)).ThenByDescending(g => g.Key.Nach).ThenBy(g => g.Key.Gruppe).ToArray(); BleibtLiegen = 0; if (aufgaben.Length <= 2) return;
        var chef = Jetzt(Chef); var (selbst, an, _) = L.Abgeben(chef, aufgaben.Length, Da.Where(x => x.Nummer != Leiter && FuehrtTrupp(x) && x.M.Koerper.EntscheidetMit).Select(Jetzt).ToArray());
        for (int i = selbst; i < aufgaben.Length; i++)
        {
            bool hinein = i < selbst + an.Count && chef.Wesen.Hat(Wesen.Kontrollierend) && _redetRein[((long)(_saat ^ Heute.DayNumber) << 8) | (uint)i] < L.RedetReinJeTag, liegt = i >= selbst + an.Count || hinein; if (!liegt) continue;
            if (hinein) _hineingeredet.Add((an[i - selbst].Nummer, aufgaben[i].Key.Was, aufgaben[i].Select(a => a.Wer).ToArray()));
            BleibtLiegen++; foreach (var a in aufgaben[i].ToArray()) r[a.Wer] = new(a.Wer, Tagwerk.Ruhen, a.Von, a.Von);
        }
    }

    // ---- Depot ------------------------------------------------------------------------------------------------------------------------------------------

    private readonly HashSet<int> _abgelegt = new();
    /// <summary>Wer mit seiner Last wirklich angekommen ist.</summary>
    private int MitLast(IReadOnlyList<Expeditionsteilnehmer> oben) => oben.Count(x => !_abgelegt.Contains(x.Nummer));
    /// <summary>An welcher Stelle dieser Etappe er seine Last ablegt: gleich am Anfang, auf halbem Weg oder gar nicht. Abgelegt wird unter 30 Energie, oder wenn er nur ohne Last noch vor der Dunkelheit ankommt.</summary>
    /// <param name="rest">So lange gehen sie von hier noch bis zum Ziel, mit Last.</param>
    private double LegtAb(Expeditionsteilnehmer x, int von, double stunden, double rest, double last, double uhr, Etappenblick b, bool luft)
    {
        var p = Jetzt(x); double ohne = 1 / (1 + .34 * last); if (L.Depot(p, rest, rest * ohne, Dunkel - uhr)) return 0;
        p.Energie -= Kraft(x, von, von + 1, stunden / 2, last, b, luft); return L.Depot(p, rest - stunden / 2, (rest - stunden / 2) * ohne, Dunkel - uhr - stunden / 2) ? .5 : 1;
    }

    // ---- Sauerstoff -------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Nimmt er oben Flaschen? Jeder entscheidet für sich, Hochträger nehmen sie, sobald welche da sind (EICHEN-P).</summary>
    public bool MitFlasche(Expeditionsteilnehmer x) => Plan.MitFlasche(x.Nummer);
    /// <summary>Er geht ohne, obwohl das Team welche hat.</summary>
    private bool OhneLuft(Expeditionsteilnehmer x) => Plan.Flaschen && !x.Hochtraeger && Plan.Ohne.Contains(x.Nummer);
    /// <summary>In einem gemischten Team arbeiten ab 7.500 m zuerst die mit Flasche, am Weg und beim Tragen. Vorher ging hinauf, wer die Aufgabe hatte, auch ohne Flasche. Der war oben zu schwach zum Arbeiten, belegte aber die Plätze, und das letzte Lager wurde fast nie fertig (FIX-18).</summary>
    private bool ZuDuenn(Expeditionsteilnehmer x, int bis) => OhneLuft(x) && HoeheVon(bis) > Basislager.FlascheAb;
    /// <summary>Welcher Teil der Arbeit am Weg und beim Tragen hoch oben mit Flasche geschieht. Sind genug mit Flasche da, machen sie alles.</summary>
    private double AnteilMit(Expeditionsplan plan) => plan.Ohne.Count == 0 ? 1 : Math.Min(1, Leute.Count(x => plan.MitFlasche(x.Nummer)) / (double)Math.Max(1, P.Aufbau.Vorne));

    /// <summary>
    /// Wie viele volle Flaschen im Basislager liegen: für alle, die oben Flaschen benutzen, 3 Teile je Stunde Steigen und 8 je Nacht, dazu die Reserve des Leiters. Dazu kommt, was beim Vorbereiten des Wegs oben gebraucht wird.
    /// ANNAHME: Gezählt wird ab 7.500 m, je Gipfelgruppe gehen ab acht Leuten zwei Helfer bis ins letzte Lager mit, und es ist nie weniger, als nach dem Plan in den Lagern liegen soll.
    /// </summary>
    private double FlaschenKaufen(Expeditionsplan plan, double weg)
    {
        double soll = Math.Ceiling(plan.Bedarf.Sum(b => b.Flaschen)); if (!plan.Flaschen) return soll; double bisLager = 0, zumGipfel = 0; int naechte = 0; int n = plan.Hoehen.Length;
        for (int i = 0; i <= n; i++) { double hoch = i < n ? plan.Hoehen[i] : Gipfelhoehe; if (hoch <= Basislager.FlascheAb) continue; double h = Berg.Etappe(i, Heute, true).Stunden; if (i < n) { bisLager += h; naechte++; } else zumGipfel = h; }
        int alle = Leute.Count(x => !x.Hochtraeger), mit = Leute.Count(x => !x.Hochtraeger && plan.MitFlasche(x.Nummer)), oben = Leute.Count >= Expeditionsplaner.FlaschenFuerAlle ? alle : plan.Gipfelgruppe * Math.Max(1, plan.Gipfelgruppen), gipfel = plan.Ohne.Count == 0 ? oben : Math.Min(oben, mit), notfall = plan.Ohne.Count == 0 ? 0 : Math.Min(oben - gipfel, alle - mit), helfer = Da.Count() >= 8 ? 2 * Math.Max(1, plan.Gipfelgruppen) : 0; var leute = Enumerable.Repeat((bisLager + zumGipfel, (double)naechte), gipfel).Concat(Enumerable.Repeat((bisLager, (double)naechte), helfer));
        double tragen = 0, kg = 0, eine = soll <= 0 ? plan.FlascheKg : FlascheKg; for (int i = n; i >= 1; i--) { double fl = Tragflaschen(i, kg); tragen += fl; kg += plan.Bedarf[i - 1].Kg + fl * eine; }
        return Math.Max(soll, L.Flaschen(Reserve, leute) + notfall + Math.Ceiling(weg * (1 + Reserve))) + Math.Ceiling(tragen);
    }

    /// <summary>Wer ohne gehen will, bekommt eine für den Notfall (P176). ANNAHME: Das gilt für jeden, der zum Gipfel soll, wenn der über 7.500 m liegt, und sie liegt im letzten Lager.</summary>
    private Expeditionsplan MitNotflaschen(Expeditionsplan plan)
    {
        if (plan.Flaschen || Gipfelhoehe <= Basislager.FlascheAb || plan.Bedarf.Length == 0) return plan; double kg = plan.FlascheKg; int n = plan.Gipfelgruppe * Math.Max(1, plan.Gipfelgruppen); var be = plan.Bedarf.ToArray(); int f = FestIn(plan) - 1; be[f] = be[f] with { Flaschen = be[f].Flaschen + n, Kg = be[f].Kg + n * kg }; return plan with { Bedarf = be };
    }

    /// <summary>Krank oder verletzt genug, dass ihm eine Flasche zusteht, bevor andere eine bekommen.</summary>
    private static bool BrauchtLuft(Expeditionsteilnehmer x) => x.M.Lebt && (x.M.Koerper.Hoehenkrankheit >= 46 || Koerperregeln.HatOedem(x.M.Koerper) || Koerperregeln.Schlimmste(x.M.Koerper) >= Stufe.Mittel);
    /// <summary>Flaschen, die in diesem Lager für Kranke und Verletzte liegen bleiben, je einem eine.</summary>
    private double FuerKranke(int lager, IReadOnlyCollection<Expeditionsteilnehmer> ausser) => Da.Count(x => x.Wo == lager && BrauchtLuft(x) && !ausser.Contains(x));
    /// <summary>
    /// Wer in diesem Lager heute Nacht mit Flasche schläft. Wird es knapp, bekommen sie zuerst Kranke und Verletzte, dann die Gipfelleute, dann ihre Helfer und wer vorne am Weg arbeitet (P176).
    /// ANNAHME: Helfer bekommen nur, was die Gipfelleute für ihren Tag nicht mehr brauchen, je Mann zwei.
    /// </summary>
    private HashSet<int> SchlaeftMitFlasche(int lager, IReadOnlyList<Expeditionsteilnehmer> hier)
    {
        var wer = new HashSet<int>(); var l = Lager[lager]; if (l.Hoehe <= Basislager.FlascheAb || lager == 0 || l.Flaschen < JeNacht) return wer; double da = l.Flaschen; bool Gipfel_(Expeditionsteilnehmer x) => MitFlasche(x) && Angriff?.Leute.Contains(x.Nummer) == true;
        void Gib(Func<Expeditionsteilnehmer, bool> an, double lass) { foreach (var x in hier) if (!wer.Contains(x.Nummer) && an(x) && da - lass >= JeNacht) { wer.Add(x.Nummer); da -= JeNacht; } }
        Gib(BrauchtLuft, 0); Gib(Gipfel_, 0); if (!Plan.Flaschen) return wer; bool vorne = lager == Math.Min(NaechstesLager, Letztes) - 1; double fuerOben = Angriff is { Zurueck: false } a && lager == Letztes ? 2 * a.Leute.Count(n => Von(n).Da && MitFlasche(Von(n))) : 0;
        Gib(x => MitFlasche(x) && (vorne || Angriff?.Helfer.Contains(x.Nummer) == true), fuerOben); return wer;
    }
    /// <summary>Wer in einem Lager ankommt, legt seine Flaschen dort ab, angebrochene bleiben angebrochen. Jede Flasche gibt es also nur einmal, im Lager oder am Körper.</summary>
    private void LegtFlaschenAb(Expeditionsteilnehmer x) { var k = x.M.Koerper; if (k.Sauerstoff.Teile.Count == 0) { k.Flasche = false; return; } if (k.Tot) return; if (x.Wo > 0 && (int)(k.Sauerstoff.Summe / Sauerstoff.Voll + 1e-6) is > 0 and var volle) Melde("berg.flaschen_abgelegt", 17, Math.Clamp(x.Wo, 0, Letztes), new[] { x.Nummer }, new[] { Ort(x.Wo) }).Mit(("flaschen", volle)); Lager[Math.Clamp(x.Wo, 0, Letztes)].Flaschen += k.Sauerstoff.Summe / Sauerstoff.Voll; Leere(k); k.Flasche = false; }
    private static void Leere(Koerper k) { while (k.Sauerstoff.Teile.Count > 0) k.Sauerstoff.Ablegen(0); }
    /// <summary>
    /// Was die Gruppe des Spielers für ihre Etappe an Flaschen aus dem Lager mitnimmt, gleich gerechnet wie bei allen anderen: am Gipfeltag bis zu zwei je Mann, sonst hoch oben eine. Was übrig ist, legen sie am Abend wieder ab.
    /// </summary>
    internal void NimmtFlaschenMit(IReadOnlyList<Expeditionsteilnehmer> t, Tagesauftrag a)
    {
        int von = Math.Clamp(a.Von, 0, Letztes); foreach (var x in t) x.M.Flaschenplan = Flaschenplan.NurImNotfall; if (a.Nach < a.Von) { foreach (var x in t) NimmtFlasche(x, von); return; }
        var mit = t.Where(MitFlasche).ToArray(); if (mit.Length == 0) return; bool gipfel = a.Was == Tagwerk.Gipfelgang; double vorrat = Lager[von].Flaschen - FuerKranke(von, t), je = gipfel ? Math.Min(2, Math.Floor(vorrat / mit.Length)) : MitLuft(a.Von, a.Nach, mit.Length) ? 1 : 0; if (je < 1) return;
        foreach (var x in mit) { Leere(x.M.Koerper); for (int i = 0; i < je; i++) x.M.Koerper.Sauerstoff.Lade(); (x.M.Flaschenplan, x.M.FlascheAbM) = (gipfel ? Flaschenplan.AmGipfeltag : Flaschenplan.AbHoehe, gipfel ? 0 : Basislager.FlascheAb); } Lager[von].Flaschen -= je * mit.Length;
    }
    private const double JeNacht = Sauerstoff.JeStundeSchlaf * 8.0 / Sauerstoff.Voll;
    /// <summary>Muss einer krank oder verletzt hinunter, nimmt er hoch oben eine Flasche mit, wenn eine da ist.</summary>
    private void NimmtFlasche(Expeditionsteilnehmer x, int lager) { if (HoeheVon(lager) > Basislager.FlascheAb && BrauchtLuft(x) && Lager[lager].Flaschen >= 1) { Lager[lager].Flaschen--; x.M.Koerper.Sauerstoff.Lade(); x.M.Koerper.Flasche = true; } }
}
