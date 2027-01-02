using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Leiten;

/// <summary>Er kam mit seiner Gruppe nicht an, und niemand konnte es melden (P176, P178).</summary>
/// <param name="Von">Zwischen diesem Lager und dem darüber.</param>
/// <param name="Seit">Tag der Expedition, an dem er losging.</param>
/// <param name="Aufgegeben">Sie suchen nicht mehr und halten ihn für tot.</param>
/// <param name="Verletzt">So schwer war er verletzt, als ihn zuletzt jemand sah oder hörte, 0 bis 4 (RED5, Fund 61).</param>
/// <param name="Oedem">Wusste man da schon, dass er ein Ödem hat?</param>
public sealed record Vermisst(int Von, int Seit, bool Aufgegeben = false, int Verletzt = 0, bool Oedem = false)
{
    /// <summary>Sie sind bei ihm und bringen ihn hinunter. So viele Stunden haben sie ihn schon getragen.</summary>
    public bool Gefunden { get; init; }
    public double GetragenH { get; init; }
    /// <summary>So viele Runden wurde schon nach ihm gesucht.</summary>
    public int Runden { get; init; }
}

/// <summary>Wie es um die Zelte in einem Lager steht (P118).</summary>
public readonly record struct Zeltstand(int Angeschlagen, int Kaputt, int Brauchbar, double SchneeCm, bool Weg);

// Wenn oben etwas schiefgeht, ohne dass der Spieler dabei ist: Gruppen, die nicht ankommen, die Suche nach ihnen, Zelte im Sturm und Funk (P118, P176, P178)
public sealed partial class Expedition
{
    // ---- Überfällig und gesucht (P178) --------------------------------------------------------------------------------------------------------------

    private static bool Geht(Expeditionsteilnehmer x) => x.M.Lebt && x.M.Koerper.Gehen.Kann != Kann.GehtNicht && !x.M.Hilflos;
    /// <summary>Kann von dieser Gruppe niemand mehr gehen, erfährt es heute keiner. Wer noch lebt, liegt dort draußen, bis ihn jemand findet.</summary>
    private void FehltEiner(IReadOnlyList<Expeditionsteilnehmer> losgegangen)
    {
        if (_schon is not null || losgegangen.Count == 0) return;
        // Kamen andere zurück, fehlt nur der, den keiner mehr gesehen hat
        if (losgegangen.Any(Geht)) { foreach (var x in losgegangen) if (_stumm.Contains(x.Nummer) && x.Vermisst is null) x.Vermisst = Fehlt(x, Math.Clamp(x.Wo, 0, Letztes)); return; }
        if (losgegangen.All(x => !x.M.Lebt && x.Vermisst is null && !_stumm.Contains(x.Nummer))) return;
        int von = Math.Clamp(losgegangen.Min(x => x.Wo), 0, Letztes); foreach (var x in losgegangen) if (!x.M.Spieler && (x.M.Lebt || _stumm.Contains(x.Nummer))) x.Vermisst = Fehlt(x, von);
    }
    /// <summary>Mitgegeben wird nur, was am Morgen im Lager zu sehen war oder über Funk kam. Was ihm danach passiert ist, weiß niemand.</summary>
    /// <summary>Er sitzt noch am Berg fest und ist nicht im Lager. Ab jetzt wird er gesucht wie jeder, der nicht zurückkam (FIX-14, Punkt 1).</summary>
    internal void BliebOben(int nummer) { var x = Von(nummer); if (x.M.Lebt && !x.Heim && !x.M.Spieler && x.Vermisst is null) x.Vermisst = Fehlt(x, Math.Clamp(x.Wo, 0, Letztes)); }
    private Vermisst Fehlt(Expeditionsteilnehmer x, int von) { var (verletzt, oedem) = _gesehen.GetValueOrDefault(x.Nummer); return new(von, TagNr, false, verletzt, oedem); }
    private readonly Dictionary<int, (int Verletzt, bool Oedem)> _gesehen = new();
    /// <summary>Jeden Morgen, bevor sie losgehen: So stand es zuletzt um jeden, den andere sehen oder über Funk hören. Eine Verletzung sieht man, ein Ödem nur, wenn er schon als krank gilt.</summary>
    private void MerkeZustand() { foreach (var x in Da) if (x.Vermisst is null && (Funk || Da.Any(o => o != x && o.Wo == x.Wo))) _gesehen[x.Nummer] = (x.M.Koerper.Leiden.Where(l => Koerperregeln.IstVerletzung(l.Art)).Select(l => (int)l.Stufe).DefaultIfEmpty(0).Max(), x.Bekannt && Koerperregeln.HatOedem(x.M.Koerper)); }
    private readonly HashSet<int> _stumm = new();         // gestorben, ohne dass es jemand weiß
    /// <summary>War noch jemand dabei, der davon erzählen kann?</summary>
    private static bool Zeuge(Expeditionsteilnehmer x, IReadOnlyList<Expeditionsteilnehmer> dabei) => x.M.Spieler || dabei.Any(o => o != x && Geht(o));

    private const double PlanBekannt = .7;                 // P170: Plan und letzte Meldung bekannt
    /// <summary>Jetzt wissen es alle.</summary>
    private void Bekannt(Expeditionsteilnehmer x, double uhr) { if (!_stumm.Remove(x.Nummer)) return; _tote.Add((x.Nummer, x.M.Koerper.Ursache == Todesursache.Sturz ? Todesgrund.Fehler : Todesgrund.Route)); foreach (var o in Da) G.Erlebt(o.M.Koerper, o.M.Gemuet, o.M.Wesen, Erlebnis.TodGehoert, Uhr(uhr), _w, naehe: o.M.Naehe(x.Nummer), sicher: true); SchwererTag(Tourlage.VerletztOderTot, Da); }
    /// <summary>Es gibt keine Aussicht mehr. Für die anderen ist er tot, auch wenn er noch lebt (P191).</summary>
    private void SuchtNichtMehr(IReadOnlyList<Expeditionsteilnehmer> weg) { foreach (var x in weg) { /* jeder erfährt, um wen es geht (RED Prototyp 16) */ Melde("berg.suche_aufgegeben", 9, Math.Clamp(x.Vermisst!.Von, 0, Letztes), new[] { x.Nummer }).Mit(("tage", Math.Max(1, TagNr - x.Vermisst.Seit))); x.Vermisst = x.Vermisst with { Aufgegeben = true }; _stumm.Add(x.Nummer); if (!x.M.Lebt) x.TotBekannt = true; Bekannt(x, 9); } }

    /// <summary>Die Nacht dort draußen, ohne Zelt. Was er an Essen und Gas bei sich hat, braucht er zuerst auf, damit schmilzt er Schnee (Konzept, Durst. EICHEN-D). Wer für tot gehalten wird und wieder gehen kann, kommt von selbst herunter (P192).</summary>
    private void NachtDraussen() { foreach (var x in Leute.Where(x => x.Vermisst is not null && x.M.Lebt && !x.Heim && !_aufTour.Contains(x.Nummer)).ToArray()) { EineNacht(x, Heute); if (x.M.Lebt && x.Vermisst!.Aufgegeben && Geht(x)) IstZurueck(x); } }
    /// <summary>Er steht plötzlich wieder im Basislager. Sobald die Nachricht da ist, ist die Trauer vorbei.</summary>
    private void IstZurueck(Expeditionsteilnehmer x) { x.Vermisst = null; x.Wo = 0; ZurueckVomTod.Add(x.Nummer); _tote.RemoveAll(t => t.Wer == x.Nummer); Melde("berg.kommt_wieder_allein", 20, 0, new[] { x.Nummer }, new[] { Ort(0), 20.0 }, new[] { x.Nummer }).Mit(("tot_geglaubt", true)); if (Leute.All(o => o.M.Lebt)) foreach (var o in Da) o.M.Gemuet.Trauer = 0; }
    /// <summary>Wer auf einer Etappe ist, die Feld für Feld gerechnet wird, hat seine Nächte dort schon hinter sich.</summary>
    private readonly HashSet<int> _aufTour = new();
    /// <summary>Die Gruppe des Spielers kam nicht zurück, und die anderen haben aufgehört zu suchen (P191).</summary>
    internal void HaeltFuerTot(int nummer) { var x = Von(nummer); if (x.Vermisst is not null || x.Heim) return; x.Vermisst = new(Math.Clamp(x.Wo, 0, Letztes), TagNr, true); _aufTour.Add(nummer); _stumm.Add(nummer); Bekannt(x, 9); }
    /// <summary>Er kam doch herunter. Sind sie noch da? Nach dem Ende wird zwei Tage gepackt, dann ist das Lager leer (P192).</summary>
    internal bool TrifftSieNoch(int nummer, DateOnly tag) { _aufTour.Remove(nummer); var x = Von(nummer); if (Stand != Expeditionsstand.Laeuft && !Kern.Notfall.Heimwegregeln.NochDa(tag.DayNumber - Heute.DayNumber, 0, PackenTage)) return false; if (x.Vermisst is not null) IstZurueck(x); return true; }
    private const double PackenTage = 2;                   // P192
    /// <summary>Nach dem Ende der Expedition: Nach so vielen Tagen kann er wieder gehen und kommt ins Lager, null, wenn er es nicht schafft.</summary>
    internal int? SchlepptSich(Expeditionsteilnehmer x, int hoechstens) { for (int t = 0; t < hoechstens && x.M.Lebt; t++) { if (Geht(x)) { x.Vermisst = null; x.Wo = 0; ZurueckVomTod.Add(x.Nummer); return t; } EineNacht(x, Heute.AddDays(t)); } return null; }
    private void EineNacht(Expeditionsteilnehmer x, DateOnly tag)
    {
        var k = x.M.Koerper; double h = HoeheVon(x.Vermisst!.Von + 1); K.Schlafe(k, 9, new Rastplatz(Platzart.OhneSchutz, x.M.Geher.Ausstattung.Hat("biwaksack")), Berg.Luft(h, tag, 2), _w, Meldungen); double isst = Math.Min(1, x.M.Rationen); x.M.Rationen -= isst; K.Tagesende(k, new Tageslage(tag, h, Aufenthalt.Berg, Rationen: isst, Wasser: isst > 0, Bergtag: true), _w, Meldungen); if (!x.M.Lebt && !x.Vermisst.Aufgegeben) _stumm.Add(x.Nummer);
    }
    /// <summary>Für tot gehalten und doch zurückgekommen (P191, P192).</summary>
    public List<int> ZurueckVomTod { get; } = new();

    // ---- Zelte (P118) ---------------------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Jeden Abend: Wohnt jemand im Lager, räumt er den Schnee weg, immer zwei an einem Zelt, und spannt ab. Zieht der Letzte aus und kommt ein Sturm, legt er die Zelte flach. Danach wird jedes Zelt für diese Nacht gerechnet, je nachdem, wie geschützt der Platz ist.
    /// ANNAHME: Im Lager stehen so viele Zelte, wie dort bisher höchstens Leute schliefen, jedes für zwei.
    /// </summary>
    /// <summary>Wer heute Morgen ging, legt die Zelte flach, das kostet je Zelt Arbeit (P68, FIX-15 D).</summary>
    private void FlachLegen(Expeditionslager l, int i, IReadOnlyDictionary<int, int> morgens)
    {
        var gingen = Da.Where(x => morgens.GetValueOrDefault(x.Nummer) == i && x.Wo != i && x.M.Lebt).ToArray();
        if (gingen.Length == 0 || Berg.Zelte(l.Feld, Heute) is not { Brauchbar: > 0 } z) return;
        double h = P.Lager.Regeln.FlachlegenStunden(z.Brauchbar) / gingen.Length; foreach (var x in gingen) K.Arbeite(x.M.Koerper, h, Berg.Luft(l.Hoehe, Heute, 8), _w, Meldungen);
    }
    private void Zelte(IReadOnlyDictionary<int, int> morgens)
    {
        // Hat eine Gruppe am Berg heute eine Lawine oder Eis losgetreten, ist auch das Lager darunter weg, mit allem, was darin war
        var getroffen = new List<int>(); for (int i = 1; i <= Letztes; i++) if (Berg.Verschuettet(Lager[i].Feld, Heute) && Lager[i].Steht) { var l = Lager[i]; l.Steht = false; l.MaterialKg = l.Rationen = l.Flaschen = 0; _zerstoert.Add(i); getroffen.Add(i); Melde("berg.lager_weg", 15, i, werte: new[] { Ort(i) }).Mit(("grund", "verschuettet")); } foreach (int i in getroffen) Raeume(i); Verhindert(getroffen);
        for (int i = 1; i <= Letztes; i++)
        {
            var l = Lager[i]; if (!l.Steht) continue; var hier = Da.Where(x => x.Wo == i).ToArray(); bool sturm = Berg.Wetter(Heute) == Phase.Sturm;
            if (Berg.Zelte(l.Feld, Heute) is { } vor && hier.Length > 0 && vor.SchneeCm > 0 && morgens.Values.All(w => w != i))
            {
                if (vor.SchneeCm > VerschneitAbCm) { double lang = P.Lager.Regeln.FreilegenStunden(vor.SchneeCm, 1, hier.Length, l.Hoehe); Melde("berg.lager_verschneit", 14, i, werte: new[] { Ort(i) }).Mit(("schnee_cm", vor.SchneeCm), ("stunden", double.IsInfinity(lang) ? null : Math.Max(1, (int)Math.Round(Math.Min(4, lang))))); } double h = P.Lager.Regeln.FreilegenStunden(vor.SchneeCm, 1, hier.Length, l.Hoehe); if (!double.IsInfinity(h)) foreach (var x in hier) K.Arbeite(x.M.Koerper, Math.Min(4, h), Berg.Luft(l.Hoehe, Heute, 15), _w, Meldungen);
            }
            bool flach = false; if (hier.Length == 0 && Da.Any(x => morgens.GetValueOrDefault(x.Nummer) == i && x.Wo != i) && Berg.Vorhersage(Heute, 3, Chef.M.Koerper.Koennen(Faehigkeit.Risiko)).Contains(Phase.Sturm)) { flach = true; FlachLegen(l, i, morgens); Melde("berg.zelte_flachgelegt", 8, i, werte: new[] { Ort(i) }).Mit(("grund", "sturm_kommt")); }
            var sichert = sturm ? WerSichert(l, hier) : null; if (sturm && hier.Any(x => x.M.Spieler)) Sturmnacht = (sichert?.Nummer ?? 0, i, 0, 0); var (alt, neu) = Berg.Nacht(l.Feld, Heute, hier.Select(x => x.M.Koerper).ToArray(), flach, !sturm || sichert is not null, (Schlafplaetze(i) + 1) / 2); if (neu is not { } n || alt is not { } a) continue; if (sturm && hier.Any(x => x.M.Spieler)) Sturmnacht = (sichert?.Nummer ?? 0, i, Math.Max(0, n.Angeschlagen - a.Angeschlagen), Math.Max(0, n.Kaputt - a.Kaputt));
            if (n.Angeschlagen > a.Angeschlagen) Melde("berg.zelt_beschaedigt", 3, i).Mit(("grund", sturm ? "wind" : "schnee"), ("zahl", n.Angeschlagen - a.Angeschlagen)); if (n.Kaputt > a.Kaputt) { Melde("berg.zelt_kaputt", 3, i, werte: new[] { Ort(i) }).Mit(("grund", sturm ? "wind" : "schnee"), ("zahl", n.Kaputt - a.Kaputt), ("noch", n.Brauchbar)); GibtNach(l, hier, a.Brauchbar, n.Kaputt - a.Kaputt); l.MaterialKg = Math.Max(0, l.MaterialKg - 2 * P.Lager.Regeln.SchlafplatzKg * (n.Kaputt - a.Kaputt)); }
            else if (sichert is not null && Berg.Wetter(Heute.AddDays(-1)) != Phase.Sturm && n.Angeschlagen == a.Angeschlagen) Melde("berg.zelt_gesichert", 22, i, new[] { sichert.Nummer });
            if (n.Brauchbar == 0 && a.Brauchbar > 0) { l.Steht = false; _zerstoert.Add(i); Melde("berg.lager_weg", 4, i, werte: new[] { Ort(i) }).Mit(("grund", sturm ? "wind" : "schnee")); OhneLagerHinunter(i, hier); Raeume(i); }
            else if (n.Angeschlagen > 0 && hier.Where(x => x.Heute is Tagwerk.Ruhen or Tagwerk.Frei).MaxBy(x => x.M.Koerper.Koennen(Faehigkeit.Ueberleben)) is { } fl && P.Lager.Regeln.KannFlicken(fl.M.Koerper.Koennen(Faehigkeit.Ueberleben))) Berg.FlickeZelt(l.Feld, fl.M.Koerper.Koennen(Faehigkeit.Ueberleben));
        }
    }
    /// <summary>
    /// Im Sturm geht einer hinaus und spannt nach, der Beste, der noch Kraft hat. Der Spieler entscheidet das für sich selbst (P118). Bleibt er drinnen, geht ein anderer, und wenn keiner kann, bleibt es den Zelten überlassen.
    /// ANNAHME: Es kostet je Zelt eine halbe Stunde Arbeit. Unter 20 Energie oder ab einer mittleren Verletzung geht keiner mehr hinaus.
    /// </summary>
    private Expeditionsteilnehmer? WerSichert(Expeditionslager l, Expeditionsteilnehmer[] hier)
    {
        if (hier.Length == 0) return null; Expeditionsteilnehmer? wer = hier.FirstOrDefault(x => x.M.Spieler && _sturmAntwort == true) ?? hier.Where(x => KannHinaus(x) && !(x.M.Spieler && _sturmAntwort == false)).MaxBy(x => x.M.Koerper.Koennen(Faehigkeit.Ueberleben));
        if (wer is not null) { K.Arbeite(wer.M.Koerper, Math.Min(3, .5 * ((hier.Length + 1) / 2)), Berg.Luft(l.Hoehe, Heute, 22), _w, Meldungen); if (!wer.M.Lebt) { Tot(wer, Todesgrund.Krankheit, 22, hier); return null; } } return wer;
    }
    private static bool KannHinaus(Expeditionsteilnehmer x) => x.M.Lebt && x.M.Koerper.Energie >= 20 && x.M.Koerper.EntscheidetMit && Koerperregeln.Schlimmste(x.M.Koerper) < Stufe.Mittel;
    /// <summary>Wie die letzte Sturmnacht im Lager des Spielers ausging: wer draußen war (0 keiner), in welchem Lager, wie viele Zelte angeschlagen und wie viele zerstört sind. null ohne Sturm.</summary>
    public (int Wer, int Lager, int Angeschlagen, int Kaputt)? Sturmnacht { get; private set; }
    private bool? _sturmAntwort; private int _sturmGefragt = -1;
    /// <summary>
    /// Heute ist Sturm, und der Spieler sitzt in diesem Lager im Zelt: Geht er hinaus und sichert, oder wartet er drinnen ab? null, wenn es nichts zu fragen gibt. Antwortet er nicht, hält es seine Figur wie alle anderen.
    /// </summary>
    public int? Sturmfrage => Stand == Expeditionsstand.Laeuft && _sturmAntwort is null && Berg.Wetter(Heute) == Phase.Sturm && Da.FirstOrDefault(x => x.M.Spieler) is { Wo: > 0 } ich && Lager[ich.Wo].Steht && KannHinaus(ich) ? ich.Wo : null;
    /// <summary>Er geht hinaus und sichert die Zelte, oder er bleibt drinnen. Gilt, bis der Sturm vorbei ist, gefragt wird also nur einmal (FIX-13, Fund 94).</summary>
    public void AntworteSturm(bool hinaus) { if (Sturmfrage is not null) _sturmAntwort = hinaus; }
    /// <summary>
    /// Mitten in der Nacht geben Zelte nach. Wer rechtzeitig aufwacht, 50 %, mit leichtem Schlaf 60 %, mit tiefem 39 % (P15), zieht sich an und kommt bei den anderen unter. Wer weiterschläft, liegt bis zum Morgen in den Resten.
    /// ANNAHME: Es trifft die zweite Hälfte der Nacht, und jeder wacht für sich auf.
    /// </summary>
    private void GibtNach(Expeditionslager l, Expeditionsteilnehmer[] hier, int zelte, int kaputt)
    {
        if (hier.Length == 0) return; var u = Berg.Luft(l.Hoehe, Heute, 3);
        foreach (int z in Enumerable.Range(0, zelte).OrderBy(_ => _w.Random()).Take(kaputt).ToArray()) foreach (var x in hier.Skip(2 * z).Take(2))
            if (x.M.Lebt && _w.Random() >= x.M.Koerper.WachtRechtzeitigAuf) { K.LiegtInDenResten(x.M.Koerper, HalbeNacht, new Rastplatz(Platzart.Zelt), u, Meldungen); if (!x.M.Lebt) Tot(x, Todesgrund.Krankheit, 5, hier); }
    }
    private const double HalbeNacht = 4;
    private const double VerschneitAbCm = 50;              // P118: darunter sieht man das Lager sofort

    /// <summary>Wer von unten hinaufschaut, warnt über Funk, wenn eine Gruppe heute durch eine Rinne oder unter einen Serac geht (P243). ANNAHME: Gewarnt wird, wo es so gefährlich ist, dass man auch selbst darüber reden würde, also ab 0,3 %.</summary>
    private void Warnt(Expeditionsteilnehmer t)
    {
        if (!Funk) return; foreach (var x in Da) if (x != t && x.Heute is Tagwerk.LastenTragen or Tagwerk.ZumLager or Tagwerk.WegVorbereiten or Tagwerk.Runde && x.Wo < Lager.Count && Berg.Etappe(x.Wo, Heute, false) is { Chance: >= WarntAb, Ursache: Unfallursache.Eisschlag or Unfallursache.Steinschlag or Unfallursache.Lawine }) { Melde("berg.warnung_funk", 11, x.Wo, new[] { t.Nummer }).Mit(("wovor", Berg.Etappe(x.Wo, Heute, false).Ursache)); return; }
    }
    private const double WarntAb = .003;

    // ---- Funk und Aufträge, was man davon hört --------------------------------------------------------------------------------------------------------------

    private readonly Dictionary<int, (Tagwerk Was, int Nach)> _gestern = new();
    /// <summary>Was dem Spieler der Leiter heute aufträgt, wenn es etwas anderes ist als gestern (P67, P119).</summary>
    private void SagtAn(Dictionary<int, Tagesauftrag> heute)
    {
        if (TagNr == 0) Melde("berg.plan_steht", 7, Chef.Wo, new[] { Leiter }).Mit(("lager_zahl", Letztes), ("tage", TageUebrig)); if (Da.FirstOrDefault(x => x.M.Spieler) is { } wartet && (!heute.TryGetValue(wartet.Nummer, out var nichts) || nichts.Was is Tagwerk.Ruhen)) Melde("berg.wartet_auf_wetter", 8, wartet.Wo, new[] { wartet.Nummer }).Mit(("grund", Warum(wartet.Nummer, null).Grund)); if (Da.FirstOrDefault(x => x.M.Spieler) is not { } ich || ich.Nummer == Leiter || !heute.TryGetValue(ich.Nummer, out var a)) return;
        if (!a.Frei && a.Was is not (Tagwerk.Ruhen or Tagwerk.Frei) && (!_gestern.TryGetValue(ich.Nummer, out var g) || g != (a.Was, a.Nach))) Melde("berg.auftrag", 7, ich.Wo, new[] { Leiter, ich.Nummer }, new[] { Ort(a.Nach) }).Mit(("arbeit", a.Was), ("zu_lager", a.Nach), ("mit", heute.Values.FirstOrDefault(o => o.Wer != ich.Nummer && a.Gruppe != 0 && o.Gruppe == a.Gruppe) is { Wer: > 0 } mm ? mm.Wer : null)); _gestern[ich.Nummer] = (a.Was, a.Nach);
    }

    private JsonNode SpeichereNot() => new JsonObject { ["unglueck"] = new JsonArray(_merkstellen.Where(u => TagNr <= u.Bis).Select(u => (JsonNode?)new JsonObject { ["s"] = new JsonArray(u.Stellen.Select(s => (JsonNode?)s).ToArray()), ["art"] = (int)u.Woran, ["bis"] = u.Bis, ["wer"] = new JsonArray(u.Kennen.Select(s => (JsonNode?)s).ToArray()) }).ToArray()), ["vermisst"] = new JsonArray(Leute.Where(x => x.Vermisst is not null).Select(x => (JsonNode?)new JsonArray(x.Nummer, x.Vermisst!.Von, x.Vermisst.Seit, x.Vermisst.Aufgegeben ? 1 : 0, x.Vermisst.Verletzt, x.Vermisst.Oedem ? 1 : 0, x.Vermisst.Gefunden ? 1 : 0, (int)(x.Vermisst.GetragenH * 60), x.Vermisst.Runden)).ToArray()), ["gesehen"] = new JsonArray(_gesehen.Where(p => p.Value.Verletzt > 0 || p.Value.Oedem).OrderBy(p => p.Key).Select(p => (JsonNode?)new JsonArray(p.Key, p.Value.Verletzt, p.Value.Oedem ? 1 : 0)).ToArray()), ["stumm"] = new JsonArray(_stumm.Order().Select(x => (JsonNode?)x).ToArray()), ["zurueck"] = new JsonArray(ZurueckVomTod.Select(x => (JsonNode?)x).ToArray()), ["such"] = _suchantwort is { } sa ? (int)sa : null, ["such_gefragt"] = _suchGefragt, ["sturm"] = _sturmAntwort, ["sturmnacht"] = Sturmnacht is { } sn ? new JsonArray(sn.Wer, sn.Lager, sn.Angeschlagen, sn.Kaputt) : null, ["sturm_gefragt"] = _sturmGefragt, ["gebrochen"] = new JsonArray(_gebrochen.Order().Select(x => (JsonNode?)x).ToArray()), ["gestern"] = new JsonArray(_gestern.OrderBy(x => x.Key).Select(x => (JsonNode?)new JsonArray(x.Key, (int)x.Value.Was, x.Value.Nach)).ToArray()) };
    private void LadeNot(JsonObject? o)
    {
        if (o is null) return; static int[] Z(JsonNode? n) => n!.AsArray().Select(x => x!.GetValue<int>()).ToArray(); foreach (var v in o["vermisst"]!.AsArray()) { var z = Z(v); Von(z[0]).Vermisst = new(z[1], z[2], z[3] == 1, z.Length > 4 ? z[4] : 0, z.Length > 5 && z[5] == 1) { Gefunden = z.Length > 8 && z[6] == 1, GetragenH = z.Length > 8 ? z[7] / 60.0 : 0, Runden = z.Length > 8 ? z[8] : 0 }; }
        foreach (var v in o["gesehen"]?.AsArray() ?? new JsonArray()) { var z = Z(v); _gesehen[z[0]] = (z[1], z[2] == 1); }
        _suchantwort = (Suchantwort?)o["such"]?.GetValue<int>(); _suchGefragt = o["such_gefragt"]?.GetValue<int>() ?? -1; _sturmAntwort = o["sturm"]?.GetValue<bool>(); Sturmnacht = o["sturmnacht"] is JsonArray sn ? (sn[0]!.GetValue<int>(), sn[1]!.GetValue<int>(), sn[2]!.GetValue<int>(), sn[3]!.GetValue<int>()) : null; _sturmGefragt = o["sturm_gefragt"]?.GetValue<int>() ?? -1; foreach (int n in Z(o["stumm"])) _stumm.Add(n); if (o["bahnen"] is { } alt && Z(alt) is { Length: > 0 } b) _merkstellen.Add(new(b, Bewegung.Unfallursache.Lawine, int.MaxValue, new SortedSet<int>(Leute.Select(x => x.Nummer)))); /* alte Stände: alle wissen es, wie damals */ foreach (var u in o["unglueck"]?.AsArray() ?? new JsonArray()) _merkstellen.Add(new(Z(u!["s"]), (Bewegung.Unfallursache)u["art"]!.GetValue<int>(), u["bis"]!.GetValue<int>(), new SortedSet<int>(Z(u["wer"])))); ZurueckVomTod.AddRange(Z(o["zurueck"])); _gebrochen.UnionWith(Z(o["gebrochen"])); foreach (var v in o["gestern"]!.AsArray()) { var z = Z(v); _gestern[z[0]] = ((Tagwerk)z[1], z[2]); }
    }
}
