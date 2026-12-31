using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Expeditionen;

// Was ein Erdbeben mit den Expeditionen macht (AUFTRAG_LAWINEN, Teil 2): ferne Teams, die Saison danach, die Rettung, der Spieler, Genehmigung und Geld, Zeitung
public sealed partial class Expeditionsthema
{
    private Erdbeben? _kalender; private Erdbeben Kalender => _kalender ??= Erdbeben.Aus(K.Regeln.Daten, K.Saat); private string[]? _lagen; private JsonElement BebenD => R.Beben;
    private string[] Lagen => _lagen ??= K.Regeln.Berge.Alle.Select(b => K.Zeit.Wetterlage(b.Id)).Where(l => l.Length > 0 && Kalender.Lagen.Contains(l)).Distinct().Order(StringComparer.Ordinal).ToArray();
    /// <summary>Wer seine Expedition wegen eines Bebens abgebrochen hat, bekommt die Genehmigung für denselben Berg im nächsten Jahr zur halben Gebühr.</summary>
    private readonly SortedDictionary<(int Leiter, string Ziel), int> _halbe = new();

    private void VerbindeBeben()
    {
        Auf<JahrBeginnt>(_ => MerkeBeben()); Faellig("expeditionen/bebenjahr", _ => MerkeBeben()); Faellig("expeditionen/beben", v => { var a = v.Angabe.Split('|'); BebenIst(a[0], v.Zahl == 1); });
        K.Fragen.BeiAntwort("expeditionen/beben", (q, wahl) => NachBeben(q, q.Angabe.Split(' ')[wahl]));
        Auf<VomBergZurueck>(m => { if (_abgebrochen.Remove(m.Fahrt.Nr)) BekommtHalbe(m.Fahrt); });
    }
    private void MerkeBeben() { foreach (string lage in Lagen) foreach (var b in Kalender.Zwischen(lage, K.Heute, new DateOnly(K.Heute.Year, 12, 31))) Merke(b.Tag > K.Heute ? b.Tag : K.Heute.AddDays(1), "expeditionen/beben", 0, b.Staerke == Bebenstaerke.Stark ? 1 : 0, lage); }

    // ---- Fragen ----------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Das letzte starke Beben in dieser Gegend, höchstens so viele Tage vor diesem Tag. Nur was schon geschehen ist, denn eine Vorwarnung gibt es nicht.</summary>
    private DateOnly? LetztesStarkes(string ziel, DateOnly tag, int tage)
    {
        string lage = K.Zeit.Wetterlage(ziel); if (lage.Length == 0 || !Kalender.Lagen.Contains(lage) || Kalender.GruppeVon(lage) == "keine") return null; var bis = tag < K.Heute ? tag : K.Heute; if (bis < tag.AddDays(-tage)) return null; DateOnly? best = null; foreach (var b in Kalender.Zwischen(lage, tag.AddDays(-tage), bis)) if (b.Staerke == Bebenstaerke.Stark) best = b.Tag; return best;
    }
    public bool BebenSperre(string ziel, DateOnly tag) => LetztesStarkes(ziel, tag, I(BebenD, "niemand_neues_tage")) is not null;
    public double AnmarschMal(string ziel, DateOnly tag) => LetztesStarkes(ziel, tag, I(BebenD, "anmarsch_doppelt_tage")) is not null ? BebenD.GetProperty("anmarsch_mal").GetDouble() : 1;
    public double HubschrauberMal(string ziel, DateOnly tag) => LetztesStarkes(ziel, tag, I(BebenD, "hubschrauber_tage")) is not null ? BebenD.GetProperty("hubschrauber_mal").GetDouble() : 1;

    // ---- Ferne Teams --------------------------------------------------------------------------------------------------------------------------------------------

    private readonly SortedSet<int> _abgebrochen = new();
    /// <summary>
    /// Wen es an diesem Tag trifft. Wer am Berg über dem Basislager ist, stirbt mit der Chance aus dem Auftrag, im Basislager unter Eis oder Lawinenhängen mit einem Viertel davon. Eine Lawine erfasst einen Teil des Teams zugleich, deshalb trifft es oft mehrere (L5, Punkt 9). Für den Einzelnen ändert das nichts.
    /// ANNAHME: Im Hintergrund weiß niemand, wer gerade wo ist. Die Hälfte ist oben, die andere unten, und das Basislager gilt als gefährdet, wenn die Route es ist.
    /// </summary>
    private int[] Trifft(Fahrt f, DateOnly tag, bool stark)
    {
        if (tag < f.BergAb.AddDays((int)Math.Ceiling(K.Zeit.Reise(f.Leiter, f.Ziel, f.BergAb).Gehtage)) || tag > f.BergBis || f.Art == Fahrtart.Klettergarten) return Array.Empty<int>(); var d = BebenD.GetProperty(stark ? "stark" : "mittel"); double p = d.GetProperty("tot").GetDouble(), erfasst = d.GetProperty("erfasst").GetDouble(); if (Fest("beben_team", f.Nr, tag) >= p / erfasst) return Array.Empty<int>();
        bool lager = f.Art == Fahrtart.Expedition && K.Fern.Routen(f.Ziel).FirstOrDefault(r => r.Id == f.Route) is { Gefahr: > 0 }; double unten = lager ? BebenD.GetProperty("basislager_mal").GetDouble() : 0; return f.Leute.Where(w => K.Bestand.Lebt(w) && Fest("beben_wer", w, tag) < erfasst * (Fest("beben_oben", w, tag) < BebenD.GetProperty("oben_anteil").GetDouble() ? 1 : unten)).ToArray();
    }
    /// <summary>Nach einem starken Beben brechen zwei von drei Teams ab, die vorsichtigen immer, die waghalsigen nur eins von drei. Trifft es jemanden aus dem Team, ist immer Schluss.</summary>
    private bool BrichtAb(Fahrt f, DateOnly tag) { double p = BebenD.GetProperty("abbruch").GetProperty(Ist(f.Leiter, "waghalsig") ? "waghalsig" : Ist(f.Leiter, "vorsichtig") ? "vorsichtig" : "sonst").GetDouble(); return Fest("beben_ab", f.Nr, tag) < p; }
    private bool SpielerEntscheidet(Fahrt f) => f.Leiter == K.Spieler && SelbstDran(K.Spieler);

    /// <summary>
    /// Bei der Ankunft am Berg: An welchem Tag bricht dieses Team wegen eines Bebens ab? Das Beben steht im Kalender fest, die Leute erfahren es erst an dem Tag. Wer nach einem starken Beben noch hingefahren ist, entscheidet bei der Ankunft.
    /// </summary>
    public DateOnly? Bebenschluss(Fahrt f)
    {
        string lage = K.Zeit.Wetterlage(f.Ziel); if (lage.Length == 0 || !Kalender.Lagen.Contains(lage) || Kalender.GruppeVon(lage) == "keine") return null; if (!SpielerEntscheidet(f) && LetztesStarkes(f.Ziel, K.Heute, I(BebenD, "niemand_neues_tage")) is { } eben && BrichtAb(f, eben)) return K.Heute.AddDays(1);
        foreach (var b in Kalender.Zwischen(lage, K.Heute.AddDays(1), f.BergBis)) { bool stark = b.Staerke == Bebenstaerke.Stark; if (Trifft(f, b.Tag, stark).Length > 0 || stark && !SpielerEntscheidet(f) && BrichtAb(f, b.Tag)) return b.Tag; } return null;
    }
    public void BebenBeendet(Fahrt f) { _abgebrochen.Add(f.Nr); if (f.Leute.Contains(K.Spieler) && K.SpielerLebt) Sage(Text(f.Leiter == K.Spieler ? "beben_ab_ich" : "beben_ab", ("wer", Name(f.Leiter)), ("ziel", Berg(f.Ziel))), f.Leiter); }

    private void BebenIst(string lage, bool stark)
    {
        var tag = K.Heute; var dort = K.Fahrten.Alle.Where(f => K.Zeit.Wetterlage(f.Ziel) == lage).ToArray(); var karte = K.Zeit.InDerNaehe().Where(t => t.AufDerKarte).Select(t => t.Fahrt.Nr).ToHashSet(); var tote = new List<int>(); var vermisst = new List<int>(); int leute = 0;
        foreach (var f in dort.Where(f => f.Stand == Fahrtstand.AmBerg))
        {
            // Auf der Karte des Spielers macht das Beben der Bergteil (L6)
            leute += f.Leute.Count(K.Bestand.Lebt); if (karte.Contains(f.Nr) || SpieltAmBerg(f)) continue; foreach (int w in Trifft(f, tag, stark)) { bool weg = Fest("beben_weg", w, tag) < BebenD.GetProperty("vermisst").GetDouble(); K.Leute.Stirbt(w, weg ? Todesart.Verschollen : Todesart.AmBerg, f.Ziel, Todesursache.Lawine); if (!K.Bestand.Lebt(w)) (weg ? vermisst : tote).Add(w); }
            if (stark && SpielerEntscheidet(f) && K.SpielerLebt) K.Fragen.Stelle("expeditionen/beben", Text("frage_beben_dort", ("ziel", Berg(f.Ziel))), new[] { Text("beben_abbrechen"), Text("beben_bleiben") }, Ist(K.Spieler, "waghalsig") ? 1 : 0, 0, K.Heute.AddDays(1), 0, f.Nr, "abbrechen bleiben");
        }
        Melde(new BebenInDerGegend(lage, stark, leute, tote, vermisst)); if (stark) foreach (var f in dort.Where(f => f.Stand == Fahrtstand.Geplant).ToArray()) SaisonNachBeben(f);
    }

    // ---- Die Saison danach und der Spieler zuhause ------------------------------------------------------------------------------------------------------------------

    /// <summary>Vier Wochen lang fährt niemand Neues hin, acht Wochen lang dauert der Anmarsch doppelt so lang. Der Spieler entscheidet selbst.</summary>
    private void SaisonNachBeben(Fahrt f)
    {
        int bis = f.Abreise.DayNumber - K.Heute.DayNumber; if (bis > I(BebenD, "anmarsch_doppelt_tage")) return; bool ich = f.Leute.Contains(K.Spieler) && K.SpielerLebt;
        if (ich && SelbstDran(K.Spieler)) { bool leitet = f.Leiter == K.Spieler; if (leitet || bis > I(BebenD, "niemand_neues_tage")) { K.Fragen.Stelle("expeditionen/beben", Text(leitet ? "frage_beben" : "frage_beben_mit", ("wer", Name(f.Leiter)), ("ziel", Berg(f.Ziel)), ("monat", Monat(f.Abreise))), leitet ? new[] { Text("beben_fahren"), Text("beben_verschieben"), Text("beben_anders") } : new[] { Text("beben_mitfahren"), Text("beben_absagen") }, Ist(K.Spieler, "waghalsig") ? 0 : 1, 0, K.Heute.AddDays(Math.Clamp(bis - 1, 0, 14)), f.Leiter == K.Spieler ? 0 : f.Leiter, f.Nr, leitet ? "fahren verschieben anders" : "fahren absagen"); return; } }
        if (bis > I(BebenD, "niemand_neues_tage")) return; string ziel = f.Ziel; int leiter = f.Leiter; bool ging = K.Planung.VerschiebeUmEinJahr(f.Nr); if (!ging && f.Stand == Fahrtstand.Geplant) K.Fahrten.SageAb(f, Platzgrund.Wetter); if (ich) Sage(Text(ging ? "beben_jahr" : "beben_aus", ("wer", Name(leiter)), ("ziel", Berg(ziel))), leiter);
    }
    private void NachBeben(Karrierefrage q, string wahl)
    {
        if (K.Fahrten.Finde((int)q.Zahl) is not { } f) return; switch (wahl)
        {
            case "abbrechen": if (f.Stand == Fahrtstand.AmBerg) { _abgebrochen.Add(f.Nr); K.Zeit.BrichAb(f); } break;
            case "verschieben": if (f.Stand == Fahrtstand.Geplant && !K.Planung.VerschiebeUmEinJahr(f.Nr)) K.Fahrten.SageAb(f, Platzgrund.Wetter); break;
            case "anders": if (f.Stand == Fahrtstand.Geplant) { K.Fahrten.SageAb(f, Platzgrund.Wetter); K.Planung.SchlagVor(K.Spieler); } break;
            case "absagen": if (f.Stand == Fahrtstand.Geplant) K.Fahrten.Heraus(f, K.Spieler, Ausfallgrund.Abgesagt); break;      // ein guter Grund, sein Wort bricht er damit nicht
        }
    }

    // ---- Genehmigung und Geld ------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Ist das Land im nächsten Jahr zu, hilft ihm auch das nichts, wie beim Umbuchen.</summary>
    private void BekommtHalbe(Fahrt f) { if (!K.Bestand.Lebt(f.Leiter) || Regel(f.Leiter, f.Ziel, f.Abreise, Math.Max(1, f.Leute.Count)).Preis <= 0 || Regel(f.Leiter, f.Ziel, f.Abreise.AddYears(1), Math.Max(1, f.Leute.Count)).Stand != Genehmigungsstand.Noetig) return; _halbe[(Verantwortlich(f), f.Ziel)] = K.Heute.Year + 1; if (Verantwortlich(f) == K.Spieler && K.SpielerLebt) Sage(Text("beben_halbe", ("ziel", Berg(f.Ziel)), ("jahr", K.Heute.Year + 1)), 0); }
    private int Verantwortlich(Fahrt f) => _exp.TryGetValue(f.Nr, out var x) ? Verantwortlich(f, x) : f.Leiter;
    /// <summary>Welcher Teil der Gebühr für diesen Leiter an diesem Berg gilt.</summary>
    private double Gebuehrteil(int leiter, string ziel, DateOnly tag) => _halbe.TryGetValue((leiter, ziel), out int jahr) && jahr == tag.Year ? R.UmbuchenAnteil : 1;

    private void SchreibeBeben(JsonObject teil) { if (_halbe.Count > 0) teil["halbe"] = new JsonArray(_halbe.Select(h => (JsonNode?)new JsonArray(h.Key.Leiter, h.Key.Ziel, h.Value)).ToArray()); if (_abgebrochen.Count > 0) teil["abgebrochen"] = new JsonArray(_abgebrochen.Select(n => (JsonNode?)n).ToArray()); }
    private void LiesBeben(JsonObject teil) { _halbe.Clear(); _abgebrochen.Clear(); foreach (var h in teil["halbe"]?.AsArray() ?? new JsonArray()) _halbe[(h![0]!.GetValue<int>(), h[1]!.GetValue<string>())] = h[2]!.GetValue<int>(); foreach (var n in teil["abgebrochen"]?.AsArray() ?? new JsonArray()) _abgebrochen.Add(n!.GetValue<int>()); }
}
