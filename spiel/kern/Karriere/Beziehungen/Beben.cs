using System.Text.Json;

namespace MountainMaster.Kern.Karriere.Beziehungen;

/// <summary>Ein Erdbeben, so wie es zuhause ankommt.</summary>
public readonly record struct Bebentag(string Lage, DateOnly Tag, bool Stark);

/// <summary>PLATZHALTER für <c>Erdbeben.Zwischen</c> aus kern/Welt (AUFTRAG_LAWINEN, L1). Gleiche Saat, gleiche Beben, nichts wird gespeichert. Sobald es die echte Rechnung gibt, fällt diese Klasse mit daten/beben_platzhalter.json weg.</summary>
internal sealed class Bebenkalender
{
    private readonly (double Stark, double Mittel, string[] Lagen)[] _gruppen; public double HausWeg { get; } public int HilfeTage { get; } public int GeldTage { get; }
    public Bebenkalender(Datenbestand d)
    {
        var e = d["beben_platzhalter"]; _gruppen = e.GetProperty("gruppen").EnumerateArray().Select(g => (g.GetProperty("stark_alle_jahre").GetDouble(), g.GetProperty("mittel_alle_jahre").GetDouble(), g.GetProperty("lagen").EnumerateArray().Select(x => x.GetString()!).ToArray())).ToArray();
        var z = e.GetProperty("zuhause"); (HausWeg, HilfeTage, GeldTage) = (z.GetProperty("haus_zerstoert_nach_starkem").GetDouble(), z.GetProperty("hilfe_tage").GetInt32(), z.GetProperty("geld_urlaubstage").GetInt32());
    }
    private static bool Passt(string lage, string muster) => muster.EndsWith('*') ? lage.StartsWith(muster[..^1], StringComparison.Ordinal) : lage == muster;
    /// <summary>Die Beben eines Jahres in einer Gegend, höchstens ein starkes und ein mittleres. Der Wurf ist eine feste Zahl von 0 bis 1.</summary>
    public IEnumerable<Bebentag> ImJahr(string lage, int jahr, Func<int, double> wurf)
    {
        int i = Array.FindIndex(_gruppen, g => g.Lagen.Any(m => Passt(lage, m))); if (i < 0) yield break; var g = _gruppen[i]; DateOnly Am(int n) => new DateOnly(jahr, 1, 1).AddDays((int)(wurf(n) * 365));
        if (wurf(0) < 1 / g.Stark) yield return new(lage, Am(1), true); if (wurf(2) < 1 / g.Mittel) yield return new(lage, Am(3), false);
    }
}

// Ein Erdbeben, und jemand, den man kennt, ist dort. Oder man ist selbst dort, und zuhause haben sie Angst (AUFTRAG_LAWINEN Teil 3)
public sealed partial class Beziehungsthema
{
    private Bebenkalender? _bebenkalender; private Bebenkalender Beben => _bebenkalender ??= new(K.Regeln.Daten); private string[]? _lagen;
    private string[] Lagen => _lagen ??= K.Regeln.Berge.Alle.Select(b => K.Zeit.Wetterlage(b.Id)).Where(l => l.Length > 0).Distinct().Order(StringComparer.Ordinal).ToArray();

    private void VerbindeBeben()
    {
        Auf<JahrBeginnt>(_ => MerkeBeben(K.Heute.Year)); Auf<WeltSteht>(_ => MerkeBeben(K.Heute.Year));
        Faellig("beziehungen/beben", v => BebenIst(new Bebentag(v.Angabe, K.Heute, v.Zahl == 1)));
        Faellig("beziehungen/beben_nachricht", v => HoertVonIhm(v.Wer, v.Angabe));
        BeiWahl("beben_melden", (f, w, _) => { if (!Lebt(f.Von)) return; if (w == "meldet_sich") Redet(f.Von); else { var (v, s, _) = D.Berg.Werte(Leiten.Folgeart.Verschwiegen); Wirkt(f.Von, K.Spieler, v, s); Schreibe(f.Von, TextRef.Von("karriere_beziehungen.beben_keine_nachricht", ("wer", Name(f.Von)))); } });
        BeiWahl("beben_haus", (f, w, x) => HilftImTal(f.Von, w, (int)f.Zahl, x));
    }
    private void MerkeBeben(int jahr) { for (int i = 0; i < Lagen.Length; i++) { string lage = Lagen[i]; int nr = i; foreach (var b in Beben.ImJahr(lage, jahr, n => Fest("beben", nr * 10 + n, new DateOnly(jahr, 1, 1)))) if (b.Tag >= K.Heute) Merke(b.Tag, "beziehungen/beben", 0, b.Stark ? 1 : 0, lage); } }

    private bool InDerGegend(Fahrt f, string lage) => f.Stand == Fahrtstand.AmBerg && K.Zeit.Wetterlage(f.Ziel) == lage;
    /// <summary>Wo er gerade ist: am Berg, oder er wohnt nach einer Tour noch dort. Leer, wenn er nicht in dieser Gegend ist.</summary>
    private string IstDort(int wer, string lage) => lage.Length == 0 ? "" : K.Fahrten.Laufende(wer) is { } f ? InDerGegend(f, lage) ? f.Ziel : "" : K.Zeit.WohntBei(wer) is { Length: > 0 } z && K.Zeit.Wetterlage(z) == lage ? z : "";

    private void BebenIst(Bebentag b)
    {
        if (!K.SpielerLebt) return; int ich = K.Spieler; string hier = IstDort(ich, b.Lage);
        if (hier.Length > 0)
        {
            // Zuhause haben sie Angst, bis er sich meldet
            int wer = HabPartner && IstDort(Er, b.Lage).Length == 0 ? Er : Freunde(ich, Freundschaft.EngerFreund).Where(w => IstDort(w, b.Lage).Length == 0).OrderByDescending(w => Sympathie(w, ich)).ThenBy(w => w).FirstOrDefault(); if (wer == 0) return;
            FrageMit("beben_melden", TextRef.Von("karriere_beziehungen.frage_beben_melden", ("wer", Name(wer)), ("ziel", K.Regeln.Berge[hier].Name), ("stark", b.Stark ? 1 : 0), ("weg", K.Heute.Year < 1990 ? "brief" : "anruf")), new[] { "meldet_sich", "meldet_sich_nicht" }, "meldet_sich", "meldet_sich_nicht", 7, wer); return;
        }
        // Erst hört man nur vom Beben, später, wie es ihm geht
        foreach (int w in Bekannte(ich).Where(w => Liiert(w, ich) || FindePaar(ich, w) is { Familie: true } || Stufe(ich, w) >= Freundschaft.Freund).Concat(HabPartner ? new[] { Er } : Array.Empty<int>()).Distinct().Order().ToArray())
            if (Lebt(w) && IstDort(w, b.Lage) is { Length: > 0 } ziel) { Schreibe(w, MitNaehe(TextRef.Von(b.Stark ? "karriere_beziehungen.beben_stark" : "karriere_beziehungen.beben_mittel", ("wer", Name(w)), ("ziel", K.Regeln.Berge[ziel].Name)), w)); Merke(K.Heute.AddDays(Math.Max(1, K.Ruhm.Nachrichtentage(w))), "beziehungen/beben_nachricht", w, b.Stark ? 1 : 0, ziel); }
        if (b.Stark) HausWeg(b);
    }
    /// <summary>Lebt er nicht mehr, kommt diese Nachricht auf dem Weg, auf dem man von Toten hört.</summary>
    private void HoertVonIhm(int wer, string ziel) { if (!K.SpielerLebt || !Lebt(wer)) return; bool verletzt = K.Leute.KrankBis(wer) is { } b && b > K.Heute; Schreibe(wer, TextRef.Von(verletzt ? "karriere_beziehungen.beben_verletzt" : "karriere_beziehungen.beben_gut", ("wer", Name(wer)), ("ziel", K.Regeln.Berge[ziel].Name))); }

    // ---- Bekannte im Tal -------------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Ein Hochträger, der dort zuhause ist. Sein Dorf gehört zu dem Berg, der ihm am nächsten liegt. PLATZHALTER: Noch gibt es keine Hochträger als Personen, dann kommt hier niemand vor.</summary>
    private bool WohntImTal(int wer, string lage) => K.Bestand.Finde(wer) is { Lebt: true, Art: Personenart.Hochtraeger } && Dorfberg(wer) is { Length: > 0 } z && K.Zeit.Wetterlage(z) == lage;
    private string Dorfberg(int wer) => K.Ruhm.TourenVon(wer).Select(t => t.Ziel).LastOrDefault() ?? "";
    private void HausWeg(Bebentag b)
    {
        foreach (int w in Bekannte(K.Spieler).Where(w => WohntImTal(w, b.Lage)).ToArray())
        {
            if (Fest("haus", w, b.Tag) >= Beben.HausWeg) continue; string ziel = Dorfberg(w); int geld = (int)Math.Round(Beben.GeldTage * D.Urlaub.JeTag); var weg = K.Zeit.Reise(K.Spieler, ziel, K.Heute); var antworten = new List<string> { "geld_schicken", "hinfahren", "nichts_tun" };
            FrageMit("beben_haus", TextRef.Von("karriere_beziehungen.frage_beben_haus", ("wer", Name(w)), ("ziel", K.Regeln.Berge[ziel].Name), ("geld", geld), ("reise", weg.Kosten), ("tage", weg.TageHin + Beben.HilfeTage + weg.TageZurueck)), antworten.ToArray(), Sympathie(K.Spieler, w) >= D.Berg.Grundwert ? "geld_schicken" : "nichts_tun", "nichts_tun", 14, w, geld, ziel);
        }
    }
    /// <summary>ANNAHME: Geld zählt wie ein gehaltenes Wort, selbst helfen wie Hilfe am Berg. Nichts tun merkt er sich wie etwas, das man ihm verschwiegen hat.</summary>
    private void HilftImTal(int wer, string wahl, int geld, string ziel)
    {
        if (!Lebt(wer)) return; int ich = K.Spieler;
        if (wahl == "geld_schicken" && K.Geld.Zahle(ich, geld, Zahlgrund.Sonstiges)) { K.Geld.Bekomme(wer, geld, Einnahme.Sonstiges); Wirkt(wer, ich, D.WortGehalten.V, D.WortGehalten.S); Pruefe(wer, ich); Schreibe(wer, TextRef.Von("karriere_beziehungen.beben_geld_da", ("wer", Name(wer)), ("geld", geld))); return; }
        if (wahl == "hinfahren") { var weg = K.Zeit.Reise(ich, ziel, K.Heute); int tage = weg.TageHin + Beben.HilfeTage + weg.TageZurueck; if (K.Fahrten.Frei(ich, K.Heute.AddDays(1), K.Heute.AddDays(tage)) && K.Geld.Zahle(ich, weg.Kosten, Zahlgrund.Reise)) { K.Geld.NimmFrei(ich, K.Heute.AddDays(1), K.Heute.AddDays(tage)); var (v, s, _) = D.Berg.Werte(Leiten.Folgeart.Geholfen); Wirkt(wer, ich, v, s); Wirkt(ich, wer, v, s); Pruefe(wer, ich); Schreibe(wer, TextRef.Von("karriere_beziehungen.beben_geholfen", ("wer", Name(wer)), ("tage", tage))); return; } }
        if (wahl != "nichts_tun") Schreibe(wer, TextRef.Von("karriere_beziehungen.beben_geht_nicht", ("wer", Name(wer)))); else { var (v, s, _) = D.Berg.Werte(Leiten.Folgeart.Verschwiegen); Wirkt(wer, ich, v, s); }
    }
}
