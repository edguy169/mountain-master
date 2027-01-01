using System.Text.Json;

namespace MountainMaster.Kern.Karriere.Expeditionen;

// Aus einem Hochträger wird ein Bergsteiger (P18, P163, P165)
public sealed partial class Expeditionsthema
{
    /// <summary>Wen der Spieler gerade ins Team nehmen könnte, je Fahrt. Bis er antwortet, steht er nur in der Kartei.</summary>
    private readonly SortedDictionary<int, int> _entdeckt = new();

    private void VerbindeHochtraeger()
    {
        Auf<AmBergAngekommen>(m => { if (m.Fahrt.Art == Fahrtart.Expedition && _exp.TryGetValue(m.Fahrt.Nr, out var x) && x.Plan.HochtraegerZahl > 0 && !SpieltAmBerg(m.Fahrt)) FaelltEinerAuf(m.Fahrt, x); });
        Faellig("expeditionen/hochtraeger", v => { if (K.Fahrten.Finde((int)v.Zahl) is { Stand: Fahrtstand.AmBerg } f) Aufgefallen(f, Wuerfle(f, v.Angabe == "legende")); });
        K.Fragen.BeiAntwort("expeditionen/hochtraeger", (q, wahl) => { if (!_entdeckt.Remove((int)q.Zahl, out int nr) || K.Kern.Kartei.Finde(nr) is not { } wer) return; if (wahl == 0) SteigtAuf(wer, q.Angabe.Split(' ').Select(s => int.Parse(s, System.Globalization.CultureInfo.InvariantCulture)).ToArray()); else K.Kern.Kartei.Entferne(wer); });
    }
    private bool SpieltAmBerg(Fahrt f) => K.Seiten.SpieltAmBerg && K.SpielerLebt && f.Leute.Contains(K.Spieler) && !FirmaVonSelbst(f);

    /// <summary>Infrage kommen nur Legenden mit 100 Punkten und außergewöhnliche Talente mit mindestens 50, beides einer von hundert. Ob der Leiter es merkt, hängt an seiner Führung. ANNAHME: Es passiert nach der halben Zeit am Berg.</summary>
    private void FaelltEinerAuf(Fahrt f, Expedition x)
    {
        double legende = 0, talent = 0; for (int s = 0; s < 4; s++) { var (l, t) = R.Entdeckung[s]; legende += 1 - Math.Pow(1 - l, x.Plan.Hochtraeger[s]); talent += 1 - Math.Pow(1 - t, x.Plan.Hochtraeger[s]); }
        double wurf = Wuerfel.Random(); if (wurf >= legende + talent || !K.Bestand.Lebt(f.Leiter) || Wuerfel.Random() >= R.Erkennt(K.Leute.Koennen(f.Leiter, Faehigkeit.Fuehrung))) return; Merke(K.Heute.AddDays(Math.Max(1, Bergtage(f) / 2)), "expeditionen/hochtraeger", 0, f.Nr, wurf < legende ? "legende" : "talent");
    }
    /// <summary>Er wird so gewürfelt wie jeder Hochträger, nur dass bei einem die Punkte und beim anderen das Talent feststehen. Er kommt aus dem Land der Bergseite, Legenden im Himalaya sind Sherpas.</summary>
    private Kletterer? Wuerfle(Fahrt f, bool legende)
    {
        var regeln = K.Kern.Hochtraegerregeln; string land = SeiteVon(f); if (!Hochtraegerregeln.Kennt(land) || R.HochtraegerDa(f.Ziel, land, K.Heute.Year) is not { } da) return null; var stufe = legende || _exp.TryGetValue(f.Nr, out var x) && x.Plan.Hochtraeger[2] == 0 ? Hochtraegerstufe.Spitze : Hochtraegerstufe.SehrGut;
        while (true) { var k = regeln.Wuerfle(K.Kern.Anlage, K.Kern.Kartei, Wuerfel, stufe, da.Region, land, K.Heute.Year, legende ? R.Legende : 0); if (!legende && Punkte(k) < R.TalentPunkte) { K.Kern.Kartei.Entferne(k); continue; } if (!legende) k.Talent = Talentstufe.Aussergewoehnlich; return k; }
    }

    /// <summary>Hochträger kommen aus dem Land, von dem aus man den Berg angeht (P165), und das ist das Land der Genehmigung.</summary>
    public string SeiteVon(Fahrt f) { string l = Regel(f.Leiter, f.Ziel, f.Abreise, Math.Max(1, f.Leute.Count)).Land; return Hochtraegerregeln.Kennt(l) ? l : K.Kern.Hochtraegerregeln.LandAm(f.Ziel); }
    /// <summary>Wie viele Punkte in seinem Können stecken (P163).</summary>
    private static int Punkte(Kletterer k) => k.Koennen.Sum(p => Startregeln.Kosten(p));

    /// <summary>Auf der Karte des Spielers: Einer, der wirklich dabei war und das Zeug dazu hat, fällt dem Leiter auf. Ruft das Thema Zeit, bevor die Hochträger entlassen werden.</summary>
    public void HochtraegerAmBerg(Fahrt f, IReadOnlyList<Kletterer> traeger)
    {
        if (!K.Bestand.Lebt(f.Leiter)) return; var wer = traeger.Where(k => k.Hochtraeger is Hochtraegerstufe.SehrGut or Hochtraegerstufe.Spitze && (Punkte(k) >= R.Legende || k.Talent == Talentstufe.Aussergewoehnlich && Punkte(k) >= R.TalentPunkte)).OrderByDescending(k => k.Koennen.Sum(p => p)).ThenBy(k => k.Nummer).FirstOrDefault(); if (wer is null || Wuerfel.Random() >= R.Erkennt(K.Leute.Koennen(f.Leiter, Faehigkeit.Fuehrung))) return; wer.Hochtraeger = null; Aufgefallen(f, wer);
    }

    /// <summary>Leitet der Spieler, wird er gefragt. Andere Leiter nehmen ihn immer auf.</summary>
    private void Aufgefallen(Fahrt f, Kletterer? wer)
    {
        if (wer is null) return; wer.Hochtraeger = null; var team = f.Leute.Where(K.Bestand.Lebt).OrderBy(w => w == f.Leiter ? 0 : 1).ToArray(); if (!SelbstDran(f.Leiter)) { SteigtAuf(wer, team); return; }
        _entdeckt[f.Nr] = wer.Nummer; K.Fragen.Stelle("expeditionen/hochtraeger", Text("frage_hochtraeger", ("wer", wer.Name), ("ziel", Berg(f.Ziel)), ("eis", wer[Faehigkeit.Eis]), ("hoehe", wer[Faehigkeit.Hoehe]), ("ausdauer", wer[Faehigkeit.Ausdauer])), new[] { Text("hochtraeger_ja"), Text("hochtraeger_nein") }, 0, 1, K.Heute.AddDays(14), 0, f.Nr, string.Join(' ', team), Anhaltegrund.Einladung);
    }
    /// <summary>
    /// Ab jetzt ist er ein Kletterer wie jeder andere, mit Namen, Herkunft, Können und Charakter, und Bergführer von Beruf. Mit den Leuten der Expedition versteht er sich gut. ANNAHME: so gut wie eine Truppe, die sich von früher kennt.
    /// </summary>
    private void SteigtAuf(Kletterer wer, int[] team)
    {
        K.Bestand.Nimm(wer, Personenart.Hochtraeger); K.Geld.BeginneMit(wer.Nummer, Geld.Berufe.Bergfuehrer, Math.Max(0, K.Geld.Konto(wer.Nummer))); foreach (int w in team) if (K.Bestand.Lebt(w)) { K.Beziehungen.LerntKennen(wer.Nummer, w, Kennenlernort.Tour); foreach (var (a, b) in new[] { (wer.Nummer, w), (w, wer.Nummer) }) K.Beziehungen.Aendere(a, b, R.TruppeV - K.Beziehungen.Vertrauen(a, b), R.TruppeS - K.Beziehungen.Sympathie(a, b)); }
        if (team.Length > 0) K.Beziehungen.HatEntdeckt(team[0], wer.Nummer); Melde(new HochtraegerAufgestiegen(wer.Nummer)); if (team.Contains(K.Spieler) && K.SpielerLebt && !SelbstDran(team[0])) Sage(Text("hochtraeger_dabei", ("wer", wer.Name)), wer.Nummer);
    }
    /// <summary>Wer am Ende der Fahrt noch auf eine Antwort wartet, geht wieder nach Hause.</summary>
    private void SchreibeHochtraeger(System.Text.Json.Nodes.JsonObject teil) { if (_entdeckt.Count > 0) teil["entdeckt"] = new System.Text.Json.Nodes.JsonArray(_entdeckt.SelectMany(e => new System.Text.Json.Nodes.JsonNode?[] { e.Key, e.Value }).ToArray()); }
    private void LiesHochtraegerTeil(System.Text.Json.Nodes.JsonObject teil) { _entdeckt.Clear(); foreach (var e in (teil["entdeckt"]?.AsArray() ?? new System.Text.Json.Nodes.JsonArray()).Chunk(2)) _entdeckt[e[0]!.GetValue<int>()] = e[1]!.GetValue<int>(); }
}

internal sealed partial class Expeditionsregeln
{
    /// <summary>Je Stufe, wie oft einer eine Legende ist und wie oft ein außergewöhnliches Talent mit genug Punkten (P165).</summary>
    public (double Legende, double Talent)[] Entdeckung { get; private set; } = null!; private SortedDictionary<int, double> _erkennt = null!; public int Legende => 100; public int TalentPunkte => 50; public double TruppeV { get; private set; } public double TruppeS { get; private set; }
    /// <summary>So oft fällt es einem Leiter mit dieser Führung auf.</summary>
    public double Erkennt(double fuehrung) => _erkennt.GetValueOrDefault((int)Math.Floor(fuehrung + 1e-9));
    partial void LiesHochtraeger(Datenbestand d)
    {
        var h = d["hochtraeger"]; var stufen = h.GetProperty("stufen"); Entdeckung = new[] { "einfach", "solide", "sehr_gut", "spitze" }.Select((n, i) => { double l = 0, t = 0, alle = 0; foreach (var p in stufen.GetProperty(n).GetProperty("punkte_prozent").EnumerateObject()) { int punkte = int.Parse(p.Name, System.Globalization.CultureInfo.InvariantCulture); double g = p.Value.GetDouble(); alle += g; if (punkte >= 100) l += g; else if (punkte >= 50) t += g; } return i < 2 ? (0, 0) : (l / alle, t / alle * .01); }).ToArray();
        _erkennt = new(h.GetProperty("entdeckung").GetProperty("erkennt_prozent_nach_fuehrung").EnumerateObject().ToDictionary(p => int.Parse(p.Name, System.Globalization.CultureInfo.InvariantCulture), p => p.Value.GetDouble() / 100)); var b = d["bekannte_zum_start"].GetProperty("werte").GetProperty("Truppe"); (TruppeV, TruppeS) = (b[0].GetDouble(), b[1].GetDouble());
    }
}
