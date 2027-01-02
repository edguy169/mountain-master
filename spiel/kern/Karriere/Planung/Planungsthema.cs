using System.Text.Json.Nodes;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Karriere.Platzhalter;
using MountainMaster.Kern.Karriere.Zeit;

namespace MountainMaster.Kern.Karriere.Planung;

/// <summary>
/// Thema 4, Planung (WM3.1 bis WM3.4): was jemand will, was er dieses Jahr und die nächsten Jahre vorhat, welche Route er nimmt und wer mitkommt.
/// Gerechnet wird nur, wer gerade etwas entscheidet: nach jeder Tour, nach großen Einschnitten und spätestens ein halbes Jahr nach der letzten Planung (P343).
/// </summary>
public sealed partial class Planungsthema : Thema, IPlanung
{
    public override string Kennung => "planung";
    public override int Version => 1;

    private Planungsregeln? _regeln; internal Planungsregeln R => _regeln ??= Planungsregeln.Von(K.Regeln, K.Kern.Eigenschaften);
    private Zielregeln? _zeitregeln; private Zielregeln Z => _zeitregeln ??= Zielregeln.Von(K.Regeln);
    private readonly SortedDictionary<int, Denkstand> _kopf = new(); private long _planNr = 1;
    /// <summary>Wer an diesem Berg als Erster oben sein will, und wer diese Linie auf der Merkliste hat. Damit muss niemand alle durchgehen.</summary>
    private readonly Dictionary<string, SortedSet<int>> _alsErster = new(StringComparer.Ordinal), _gemerkt = new(StringComparer.Ordinal), _sucht = new(StringComparer.Ordinal);

    private Kletterer Wer(int wer) => K.Bestand[wer].Kletterer;
    private UInt128 Wesen(int wer) => Planungsregeln.Wesen(Wer(wer));
    /// <summary>Entscheidet der Spieler das selbst? Ohne Seiten dafür macht es seine Figur wie jeder andere.</summary>
    private bool SelbstDran(int wer) => wer == K.Spieler && wer != 0 && K.Seiten.FragtSpieler;
    private bool Klettert(int wer) => K.Bestand[wer].Art is Personenart.Kletterer or Personenart.Hochtraeger && !R.Hat(Wesen(wer), "nie klettert nicht") && K.Leute.Rolle(wer) == Leuterolle.Kletterer;
    private static int Tag(DateOnly t) => t.DayNumber; private static DateOnly Datum(int t) => DateOnly.FromDayNumber(t); private int HeuteNr => K.Heute.DayNumber;

    protected override void Verbinde()
    {
        // Was erst vorgemerkt und noch nicht ausgemacht ist, lässt er sein (REDWM 33)
        Auf<WillAufhoeren>(m => { if (_kopf.TryGetValue(m.Wer, out var k)) k.Plaene.RemoveAll(p => p.Fahrt == 0); });
        Faellig("planung/planen", v => Nachdenken(v.Wer)); Faellig(ZusageArt, v => SagtZu(v.Wer, (int)v.Zahl)); Faellig("planung/los", v => Losgehen(v.Wer, v.Zahl)); Faellig("planung/frist", v => VorDerFrist((int)v.Zahl)); Faellig("planung/rechnen", v => RechnetAus((int)v.Zahl));
        Faellig("planung/dazu", v => { if (v.Angabe == "ja" && K.Fahrten.Finde((int)v.Zahl) is { Stand: Fahrtstand.Geplant } f) { K.Fahrten.Dazu(f, v.Wer); Teilnehmer(f); } });
        VerbindeZiele(); VerbindeSaison(); VerbindeRoute(); VerbindeMitkommen(); VerbindeSpieler();
        Auf<Gestorben>(m => Vergiss(m.Wer));
    }

    private void Vergiss(int wer)
    {
        if (!_kopf.Remove(wer, out var k)) return; if (_landsleute.TryGetValue(Wer(wer).Land, out var land)) land.Remove(wer); foreach (var l in _alsErster.Values) l.Remove(wer); foreach (var l in _gemerkt.Values) l.Remove(wer); Suche(wer, k, ""); foreach (var p in k.Plaene) K.Vormerkliste.Streiche(p.Vormerkung); K.Vormerkliste.Streiche(k.Naechste);
    }

    protected override void Kommt(Mensch p)
    {
        var k = new Denkstand(); _kopf[p.Nummer] = k; Landsmann(p.Nummer); var w = Planungsregeln.Wesen(p.Kletterer); Vorleben(p, k);
        if (SelbstDran(p.Nummer)) { Merke(K.Heute.AddDays(1), "planung/spieler", p.Nummer); return; }
        TraumAmAnfang(p, k, w); KleineZiele(p.Nummer, k, w); DenktNach(p.Nummer, 1 + (int)Wuerfel.RandRange(R.NeuNachdenken));
    }

    /// <summary>Der neue Spieler sucht sich seinen Traum selbst und bekommt gleich die ersten Vorschläge, genau wie am Anfang des Spiels. Der alte denkt wieder selbst.</summary>
    protected override void SpielerWechselt(int alt, bool kannteWelt)
    {
        if (K.Bestand.Lebt(alt) && _kopf.ContainsKey(alt)) PlaneNeu(alt); int ich = K.Spieler; foreach (string s in new[] { "planung/spieler", "planung/vorschlag" }) K.Vormerkliste.StreicheAlle(s, alt); if (!kannteWelt || !SelbstDran(ich) || _kopf.GetValueOrDefault(ich) is not { } k) return;
        NimmTraum(ich, k, null); k.Kleine.Clear(); Suche(ich, k, ""); foreach (var p in k.Plaene.Where(p => p.Fahrt == 0).ToArray()) { K.Vormerkliste.Streiche(p.Vormerkung); k.Plaene.Remove(p); }
        K.Vormerkliste.Streiche(k.Naechste); k.Naechste = 0; Merke(K.Heute.AddDays(1), "planung/spieler", ich);
    }

    private void DenktNach(int wer, int tage) { if (_kopf.GetValueOrDefault(wer) is not { } k) return; K.Vormerkliste.Streiche(k.Naechste); k.Naechste = Merke(K.Heute.AddDays(tage), "planung/planen", wer); }
    public void PlaneNeu(int wer) { if (K.Bestand.Lebt(wer) && !SelbstDran(wer)) DenktNach(wer, 1 + (int)Wuerfel.RandRange(7)); }

    /// <summary>Ein Rückschlag im Kopf, etwa ein aufgegebener Traum (P54). Wer gerade krank liegt, hat andere Sorgen. ANNAHME</summary>
    private void Enttaeuscht(int wer, double punkte)
    {
        if (punkte >= 0 || !K.Bestand.Lebt(wer) || K.Leute.KrankBis(wer) is not null) return; var k = K.Leute.KoerperFuerTour(wer); if (k.Leiden.Count > 0) return; k.Verfassung += punkte; K.Leute.VomBerg(wer, k);
    }

    // ---- Spielstand ----------------------------------------------------------------------------------------------------------------------

    protected override void Schreibe(JsonObject teil)
    {
        var namen = new List<string> { "" }; var nr = new Dictionary<string, int>(StringComparer.Ordinal) { [""] = 0 }; int N(string s) { if (!nr.TryGetValue(s, out int i)) { nr[s] = i = namen.Count; namen.Add(s); } return i; }
        teil["leute"] = new JsonArray(_kopf.Select(x => (JsonNode?)new JsonArray(x.Key, x.Value.Schreibe(N))).ToArray()); teil["fahrten"] = new JsonArray(_fahrten.Select(x => (JsonNode?)new JsonArray(x.Key, x.Value.Plan, (int)x.Value.Art, x.Value.Verschoben)).ToArray());
        teil["namen"] = new JsonArray(namen.Select(s => (JsonNode?)s).ToArray()); teil["plan"] = _planNr; if (_danach.Count > 0) teil["danach"] = new JsonArray(_danach.Select(x => (JsonNode?)new JsonArray(x.Key, x.Value.Ziel, x.Value.Route)).ToArray());
    }

    protected override void Lies(JsonObject teil)
    {
        _kopf.Clear(); _fahrten.Clear(); _alsErster.Clear(); _gemerkt.Clear(); _landsleute.Clear(); _sucht.Clear(); _danach.Clear(); foreach (var x in teil["danach"]?.AsArray() ?? new JsonArray()) _danach[x![0]!.GetValue<int>()] = (x[1]!.GetValue<string>(), x[2]!.GetValue<string>()); var namen = teil["namen"]!.AsArray().Select(n => n!.GetValue<string>()).ToArray(); _planNr = teil["plan"]!.GetValue<long>();
        foreach (var x in teil["leute"]!.AsArray()) { int wer = x![0]!.GetValue<int>(); var k = _kopf[wer] = Denkstand.Lies(x[1]!.AsArray(), namen); Landsmann(wer); if (k.Sucht.Length > 0) Trage(_sucht, k.Sucht, wer); TrageAlsErster(wer, k); foreach (var m in k.Merkliste) Trage(_gemerkt, m.Route, wer); }
        foreach (var x in teil["fahrten"]!.AsArray()) _fahrten[x![0]!.GetValue<int>()] = new Fahrtnotiz(x[1]!.GetValue<long>(), (Vorhabenart)x[2]!.GetValue<int>(), x[3]!.GetValue<int>());
    }
    private static void Trage(Dictionary<string, SortedSet<int>> l, string was, int wer) { if (!l.TryGetValue(was, out var s)) l[was] = s = new(); s.Add(wer); }

    /// <summary>Was das Thema über eine geplante Fahrt wissen muss: zu welchem Plan des Leiters sie gehört.</summary>
    private sealed record Fahrtnotiz(long Plan, Vorhabenart Art, int Verschoben);
    private readonly SortedDictionary<int, Fahrtnotiz> _fahrten = new();
}
