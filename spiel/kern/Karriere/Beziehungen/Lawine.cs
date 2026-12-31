using System.Text.Json.Nodes;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Karriere.Beziehungen;

// Wer nach einer Lawine die Schuld bekommt und was man sich darüber erzählt (AUFTRAG_LAWINEN Teil 3, P94, P239, P248). Für den Spieler und alle anderen gleich
public sealed partial class Beziehungsthema
{
    private readonly List<LawineAmBerg> _lawinen = new();
    /// <summary>Wer durch eine Lawine starb und wer zu ihm gehört. Am Todestag festgehalten, denn am Tag danach ist er vergessen.</summary>
    private readonly SortedDictionary<int, int[]> _hinterblieben = new();
    /// <summary>Wem die Angehörigen zu Unrecht die Schuld geben, bis es herauskommt: Fahrt, wer vorn ging, wen er beschuldigt hat und wer es glaubt.</summary>
    private readonly List<(int Fahrt, int Vorn, int Anderer, int[] Glaeubige)> _falsch = new();

    private void VerbindeLawine()
    {
        Auf<LawineAmBerg>(m => _lawinen.Add(m));
        Auf<Gestorben>(m => { if (m.Ursache == Todesursache.Lawine && K.Fahrten.Laufende(m.Wer) is not null) _hinterblieben[m.Wer] = Angehoerige(m.Wer); });
        BeiWahl("lawine_erzaehlen", (f, w, x) => ErzaehltVonDerLawine(w, (int)f.Zahl, x));
    }
    /// <summary>Erst wenn alle zuhause sind und jeder erzählt hat, wie es war.</summary>
    private void LawineVorbei(Fahrt f) { _lawinen.RemoveAll(l => l.Fahrt == f); foreach (int w in f.Leute) _hinterblieben.Remove(w); }
    private int[] Angehoerige(int wer) => new[] { PartnerNummer(wer) }.Concat(K.Leute.Eltern(wer)).Concat(_kennt.Finde(wer)?.Leute.Select(k => k.Wer).Where(w => FindePaar(wer, w) is { Familie: true }) ?? Array.Empty<int>()).Where(w => w > 0 && w != wer && Lebt(w)).Distinct().Order().ToArray();
    private int[] Tote(LawineAmBerg l) => l.Fahrt.Leute.Where(_hinterblieben.ContainsKey).ToArray();
    /// <summary>Angehörige, die nicht selbst dabei waren. Sie wissen nur, was man ihnen erzählt.</summary>
    private int[] ZuHause(LawineAmBerg l) => Tote(l).SelectMany(t => _hinterblieben[t]).Where(w => Lebt(w) && !l.Fahrt.Leute.Contains(w)).Distinct().Order().ToArray();
    private static bool Schuldig(LawineAmBerg l) => l.Gewarnt.Any(w => w != l.Vorn);

    /// <summary>
    /// PLATZHALTER, bis der Berg es selbst meldet: Der Leiter ging vorn und trat sie los. Gewarnt hat, wer vorsichtig, ängstlich oder verantwortungsbewusst ist und die Gefahr erkannt hat. War der Spieler dabei, wird keine Warnung angenommen, denn er weiß, was geschah.
    /// </summary>
    private LawineAmBerg Angenommen(Fahrt f, int[] tote) => new(f, K.Heute, 0, f.Leiter, f.Leiter, tote, f.Leute.Where(Lebt).ToArray(), f.Leute.Contains(K.Spieler) ? Array.Empty<int>()
        : f.Leute.Where(w => w != f.Leiter && (Wesen(w) & (Entscheiden.Wesen.Vorsichtig | Entscheiden.Wesen.Aengstlich | Entscheiden.Wesen.Verantwortungsbewusst)) != 0 && Fest("gewarnt", f.Nr * 1000 + w) < Erkennt(w)).ToArray());

    private void NachLawinen(Fahrt f, int[] da)
    {
        if (!_lawinen.Any(l => l.Fahrt == f) && f.Leute.Where(_hinterblieben.ContainsKey).ToArray() is { Length: > 0 } tote) _lawinen.Add(Angenommen(f, tote));
        foreach (var l in _lawinen.Where(l => l.Fahrt == f).ToArray()) { if (Schuldig(l)) GingVor(l, da); else NurPech(l); }
    }

    /// <summary>Niemand hatte gewarnt: Keiner nimmt es ihm übel, er sich selbst schon. ANNAHME: Es belastet ihn so viel, wie gegen die eigene Art zu handeln.</summary>
    private void NurPech(LawineAmBerg l)
    {
        int wer = l.Ausgeloest; if (wer == 0 || !Lebt(wer) || !l.Erfasst.Any(w => w != wer)) return; K.Leute.Belastet(wer, D.GegenDieArt);
        if (IstSpieler(wer)) Schreibe(0, TextRef.Von(Tote(l).Length > 0 ? "karriere_beziehungen.lawine_vorwuerfe_tot" : "karriere_beziehungen.lawine_vorwuerfe", ("ziel", K.Regeln.Berge[l.Fahrt.Ziel].Name), ("erfasst", l.Erfasst.Count), ("tote", Tote(l).Length), ("gang", l.Gang)));
    }

    /// <summary>Wie schlimm es ausging, entscheidet, wie schwer es wiegt, wie bei jedem, der schlecht führt (P94).</summary>
    private Folgeart Folgen(LawineAmBerg l) => Tote(l).Length > 0 ? Folgeart.SchlechtGefuehrtTot : l.Erfasst.Where(Lebt).Select(w => K.Leute.KrankBis(w) is { } b ? b.DayNumber - Tag : 0).DefaultIfEmpty(0).Max() switch { >= 28 => Folgeart.SchlechtGefuehrtSchwer, > 0 => Folgeart.SchlechtGefuehrtLeicht, _ => Folgeart.SchlechtGefuehrt };

    /// <summary>Er ging vor, obwohl jemand gewarnt hatte. Was sie ihm am Berg dafür schon übel genommen haben, zählt nicht noch einmal.</summary>
    private void GingVor(LawineAmBerg l, int[] da)
    {
        int vorn = l.Vorn; if (!Lebt(vorn)) return; var art = Folgen(l); var (v, s, _) = D.Berg.Werte(art); bool tot = art == Folgeart.SchlechtGefuehrtTot; string ziel = K.Regeln.Berge[l.Fahrt.Ziel].Name; int warner = l.Gewarnt.Where(w => w != vorn).OrderByDescending(Lebt).ThenBy(w => w).First();
        foreach (int w in da)
        {
            if (w == vorn) continue; double mal = l.Erfasst.Contains(w) || l.Gewarnt.Contains(w) ? 1 : D.Berg.DabeiMal; var schon = _folgen.Where(x => x.Fahrt == l.Fahrt.Nr && x.Wer == w && x.Zu == vorn).ToArray(); double dv = Math.Min(0, v * mal - Math.Min(0, schon.Sum(x => x.V))), ds = Math.Min(0, s * mal - Math.Min(0, schon.Sum(x => x.S))); if (dv < 0 || ds < 0) Wirkt(w, vorn, dv, ds, tot ? D.Berg.NachTodBleibt : 0);
        }
        var ruf = RufVon(vorn); if (!ruf.Ruecksichtslos.Contains(Tag)) ruf.Ruecksichtslos.Add(Tag);
        if (IstSpieler(vorn)) { Schreibe(warner, TextRef.Von("karriere_beziehungen.lawine_du_gingst_vor", ("wer", Name(warner)), ("ziel", ziel), ("tote", Tote(l).Length), ("gang", l.Gang))); return; }      // was er zuhause erzählt, entscheidet er selbst
        if (K.SpielerLebt && da.Contains(K.Spieler)) Schreibe(vorn, TextRef.Von(l.Gewarnt.Contains(K.Spieler) ? "karriere_beziehungen.lawine_du_hast_gewarnt" : "karriere_beziehungen.lawine_er_ging_vor", ("wer", Name(vorn)), ("warner", Name(warner)), ("ziel", ziel), ("tote", Tote(l).Length)));
        // Zuhause erzählt er, wie es war, oder ein anderer sei vorgegangen (P239). Wer dabei war, kennt die Wahrheit
        int anderer = AndererVorn(l); bool luegt = anderer != 0 && WuerdeWegen(vorn, Trick.OpferBeschuldigen, anderer, l.Fahrt.Ziel, WillEs(anderer, l.Fahrt.Ziel)); if (luegt) SchiebtWeiter(l, vorn, anderer); else GebenSchuld(ZuHause(l), vorn, 1, l, warner);
    }
    /// <summary>Auf wen er es schieben könnte: am ehesten auf einen, der sich nicht mehr wehren kann, sonst auf den, den er am wenigsten mag.</summary>
    private int AndererVorn(LawineAmBerg l) => l.Fahrt.Leute.Where(w => w != l.Vorn && !IstSpieler(w)).OrderBy(Lebt).ThenBy(w => Sympathie(l.Vorn, w)).ThenBy(w => w).FirstOrDefault();

    /// <summary>Die Angehörigen der Toten. Ist der Spieler einer von ihnen, steht es in seinem Tagebuch, so wie man es ihm erzählt hat.</summary>
    private void GebenSchuld(IEnumerable<int> wem, int schuld, double mal, LawineAmBerg? l, int warner)
    {
        var (v, s, _) = D.Berg.Werte(Folgeart.SchlechtGefuehrtTot); if (K.Bestand.Finde(schuld) is null) return;
        foreach (int w in wem) if (Lebt(w) && w != schuld) { if (Lebt(schuld)) Wirkt(w, schuld, v * mal, s * mal, mal > 0 ? D.Berg.NachTodBleibt : 0); if (l is not null && IstSpieler(w)) Schreibe(schuld, TextRef.Von("karriere_beziehungen.lawine_angehoerig", ("wer", Name(schuld)), ("toter", Name(Tote(l).First(t => _hinterblieben[t].Contains(w)))), ("warner", Name(warner)), ("ziel", K.Regeln.Berge[l.Fahrt.Ziel].Name))); }
    }
    /// <summary>Angehörige glauben es, wenn sie dem anderen nicht mehr vertrauen als ihm.</summary>
    private void SchiebtWeiter(LawineAmBerg l, int vorn, int anderer)
    {
        var zuhause = ZuHause(l); var glaubt = zuhause.Where(w => Vertrauen(w, vorn) >= Vertrauen(w, anderer) && w != anderer).ToArray(); int warner = l.Gewarnt.First(w => w != vorn);
        GebenSchuld(glaubt, anderer, 1, l, warner); GebenSchuld(zuhause.Except(glaubt), vorn, 1, l, warner); if (glaubt.Length > 0) _falsch.Add((l.Fahrt.Nr, vorn, anderer, glaubt)); Beschuldige(vorn, anderer, l.Fahrt.Nr, l.Fahrt.Leute, true);
    }
    /// <summary>Kommt die Wahrheit heraus, geben die Angehörigen dem die Schuld, der sie verdient.</summary>
    private void LawineKommtHeraus(Geheimnis g)
    {
        foreach (var x in _falsch.Where(x => x.Fahrt == g.Fahrt && x.Vorn == g.Taeter && x.Anderer == g.Opfer).ToArray()) { _falsch.Remove(x); GebenSchuld(x.Glaeubige, x.Anderer, -1, null, 0); GebenSchuld(x.Glaeubige, x.Vorn, 1, null, 0); }
    }

    // ---- Der Spieler erzählt zuhause davon ----------------------------------------------------------------------------------------------------------------------------

    private bool LawineErzaehlen(Fahrt f)
    {
        if (!K.SpielerLebt || _lawinen.FirstOrDefault(l => l.Fahrt == f && l.Vorn == K.Spieler && Schuldig(l)) is not { } l) return false; int anderer = AndererVorn(l), warner = l.Gewarnt.First(w => w != l.Vorn); var zuhause = ZuHause(l); bool luegt = anderer != 0 && WuerdeWegen(K.Spieler, Trick.OpferBeschuldigen, anderer, f.Ziel, false);
        var antworten = anderer != 0 ? new[] { "ich_ging_vor", "sagt_es_nicht", "anderer_ging_vor" } : new[] { "ich_ging_vor", "sagt_es_nicht" };
        Fragt("lawine_erzaehlen", TextRef.Von(Tote(l).Length > 0 ? "karriere_beziehungen.frage_lawine_tot" : "karriere_beziehungen.frage_lawine", ("ziel", K.Regeln.Berge[f.Ziel].Name), ("tote", Tote(l).Length), ("angehoerige", zuhause.Length), ("anderer", Name(anderer)), ("warner", Name(warner))),
            antworten.Select(a => TextRef.Von("karriere_beziehungen.antwort_" + a, ("anderer", Name(anderer)))).ToArray(), luegt ? 2 : 0, 1, K.Heute.AddDays(14), anderer, f.Nr, string.Join(',', antworten) + "|" + string.Join(',', zuhause) + ";" + string.Join(',', f.Leute.Where(w => w != K.Spieler)) + ";" + warner, Anhaltegrund.Einladung); return true;
    }
    private void ErzaehltVonDerLawine(string wahl, int fahrt, string extra)
    {
        int[] L(string x) => x.Length == 0 ? Keine : x.Split(',').Select(y => int.Parse(y, System.Globalization.CultureInfo.InvariantCulture)).ToArray(); var t = extra.Split(';'); int[] zuhause = L(t[0]), dabei = L(t[1]); int ich = K.Spieler, warner = int.Parse(t[2], System.Globalization.CultureInfo.InvariantCulture);
        // Wer es selbst sagt, dem nehmen sie es übel, aber er steht zu seinem Wort
        if (wahl == "ich_ging_vor") { GebenSchuld(zuhause, ich, 1, null, warner); foreach (int w in dabei.Where(Lebt)) Wirkt(w, ich, D.WortGehalten.V, 0); return; }
        // Verschweigt er es, erfahren es die Angehörigen vielleicht später von jemandem, der dabei war
        if (wahl == "sagt_es_nicht") { if (warner != 0 && Lebt(warner)) { var (v, s, _) = D.Berg.Werte(Folgeart.Verschwiegen); Wirkt(warner, ich, v, s); } if (zuhause.FirstOrDefault(Lebt) is > 0 and var einer) MerkeTrick(ich, einer, Trick.FalschesErzaehlen, dabei, fahrt); return; }
        int anderer = dabei.OrderBy(Lebt).ThenBy(w => Sympathie(ich, w)).ThenBy(w => w).FirstOrDefault(); if (anderer == 0) return; var glaubt = zuhause.Where(w => Vertrauen(w, ich) >= Vertrauen(w, anderer) && w != anderer).ToArray(); GebenSchuld(glaubt, anderer, 1, null, 0); GebenSchuld(zuhause.Except(glaubt), ich, 1, null, 0); if (glaubt.Length > 0) _falsch.Add((fahrt, ich, anderer, glaubt)); Beschuldige(ich, anderer, fahrt, dabei.Append(ich).ToArray(), true);
    }

    private void SchreibeLawine(JsonObject teil)
    {
        static JsonArray Z(IEnumerable<int> l) => new(l.Select(x => (JsonNode?)x).ToArray());
        if (_lawinen.Count > 0) teil["lawinen"] = new JsonArray(_lawinen.Select(l => (JsonNode?)new JsonArray(l.Fahrt.Nr, l.Am.DayNumber, l.Stufe, l.Vorn, l.Ausgeloest, Z(l.Erfasst), Z(l.Darueber), Z(l.Gewarnt), l.Gang)).ToArray());
        if (_hinterblieben.Count > 0) teil["hinterblieben"] = new JsonArray(_hinterblieben.Select(x => (JsonNode?)new JsonArray(x.Key, Z(x.Value))).ToArray()); if (_falsch.Count > 0) teil["falsche_schuld"] = new JsonArray(_falsch.Select(x => (JsonNode?)new JsonArray(x.Fahrt, x.Vorn, x.Anderer, Z(x.Glaeubige))).ToArray());
    }
    private void LiesLawine(JsonObject teil)
    {
        static int[] Z(JsonNode? n) => n!.AsArray().Select(x => x!.GetValue<int>()).ToArray();
        foreach (var n in teil["lawinen"]?.AsArray() ?? new JsonArray()) { int I(int i) => n![i]!.GetValue<int>(); if (K.Fahrten.Finde(I(0)) is { } f) _lawinen.Add(new(f, DateOnly.FromDayNumber(I(1)), I(2), I(3), I(4), Z(n![5]), Z(n[6]), Z(n[7]), n[8]!.GetValue<string>())); }
        foreach (var n in teil["hinterblieben"]?.AsArray() ?? new JsonArray()) _hinterblieben[n![0]!.GetValue<int>()] = Z(n[1]); foreach (var n in teil["falsche_schuld"]?.AsArray() ?? new JsonArray()) _falsch.Add((n![0]!.GetValue<int>(), n[1]!.GetValue<int>(), n[2]!.GetValue<int>(), Z(n[3])));
    }
}
