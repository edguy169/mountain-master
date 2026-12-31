using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Beziehungen;

/// <summary>Was sich von jemandem herumgesprochen hat (P305). Es zählt nur, was ihn wirklich gefordert hat.</summary>
internal sealed class Taten
{
    /// <summary>Je Fähigkeit zwei Bit, höchstens drei: Taten, die jeder kennt, und solche, von denen man nur in seiner Gegend weiß.</summary>
    public int Ueberall, Gegend;
    public int UeberallAm, GegendAm;
    /// <summary>Wie oft er Winter, allein, große Höhe und Neues gemacht hat, je zwei Bit.</summary>
    public int Arten;
    public static int Zahl(int x, int i) => x >> 2 * i & 3;
    public static int Mehr(int x, int i) { int n = Math.Min(3, Zahl(x, i) + 1); return x & ~(3 << 2 * i) | n << 2 * i; }
    public JsonNode Schreibe() => new JsonArray(Ueberall, Gegend, UeberallAm, GegendAm, Arten);
    public static Taten Lies(JsonNode n) => new() { Ueberall = n[0]!.GetValue<int>(), Gegend = n[1]!.GetValue<int>(), UeberallAm = n[2]!.GetValue<int>(), GegendAm = n[3]!.GetValue<int>(), Arten = n[4]!.GetValue<int>() };
}

// Was man voneinander weiß (P305) und wen jemand mitbringt (P87)
public sealed partial class Beziehungsthema
{
    private Angaben<Taten> _taten = null!;
    private static readonly string[] Artencode = { "WINTER", "SOLO", "HIGH_ALTITUDE", "NEW_ROUTES" };
    private const double GrosseHoehe = 7000;

    private void VerbindeKennen()
    {
        _taten = NeueAngaben("taten", (Taten t) => t.Schreibe(), Taten.Lies);
        Auf<FahrtGeplant>(m => BringtJemandMit(m.Fahrt));
        K.Fragen.BeiAntwort("beziehungen/mitbringen", (f, wahl) =>
        {
            int freund = int.Parse(f.Angabe, System.Globalization.CultureInfo.InvariantCulture);
            if (wahl == 0 && K.Fahrten.Finde((int)f.Zahl) is { Stand: Fahrtstand.Geplant } x && Lebt(freund) && K.Leute.KannKlettern(freund)) K.Fahrten.Dazu(x, freund);
        });
    }

    /// <summary>
    /// Eine Tour spricht sich herum. Ab Schwere 7 überall, sonst nur in der eigenen Gegend. Für das Können zählt sie, wenn sie höchstens einen Punkt unter seinem Können lag oder es schwerer nicht geht.
    /// ANNAHME: Wie schwer eine ferne Tour war, sagt ihre schwerste Stelle in Fels, Eis oder Höhe. Solange es keine eigenen News gibt (P194), weiß man in der Gegend von allem.
    /// </summary>
    private void BekannteTat(Fahrt f, Bergergebnis e, int[] da)
    {
        var berg = K.Regeln.Berge[f.Ziel];
        foreach (int w in da)
        {
            if (!e.Oben.Contains(w) || !_gelernt.TryGetValue(w, out var was) || was.Count == 0) continue;
            var wert = e.Wertung?.Von(w)?.Leistungen.FirstOrDefault();
            double tour = wert?.Stufe ?? was.Where(x => x.Faehigkeit is Faehigkeit.Fels or Faehigkeit.Eis or Faehigkeit.Hoehe).Select(x => x.Schwere).DefaultIfEmpty(0).Max();
            bool ueberall = tour >= D.Taten.Ueberall, ohneSeil = wert is { Rang: 6 };
            if (_taten.Finde(w) is not { } t) _taten[w] = t = new();
            foreach (var x in was)
            {
                int i = (int)x.Faehigkeit; double schwere = x.Schwere + (ohneSeil && x.Faehigkeit == Faehigkeit.Nerven ? D.OhneSeilNerven : 0);
                if (schwere < Wer(w)[x.Faehigkeit] - 1 && schwere < D.HoechsteSchwere[i]) continue;
                if (ueberall) (t.Ueberall, t.UeberallAm) = (Taten.Mehr(t.Ueberall, i), Tag); else (t.Gegend, t.GegendAm) = (Taten.Mehr(t.Gegend, i), Tag);
            }
            if (!ueberall) continue;
            if (K.Regeln.Jahreszeiten.Winterbegehung(berg.Breite, e.Gipfeltag ?? K.Heute)) t.Arten = Taten.Mehr(t.Arten, 0);
            if (f.Leute.Count == 1) t.Arten = Taten.Mehr(t.Arten, 1);
            if (berg.Hoehe >= GrosseHoehe) t.Arten = Taten.Mehr(t.Arten, 2);
            if (e.NeueRoute) t.Arten = Taten.Mehr(t.Arten, 3);
        }
    }

    /// <summary>So oft hat er gesehen oder gehört, was der andere darin kann, höchstens drei, und wann zuletzt.</summary>
    private (int Mal, int Zuletzt) Weiss(int wer, int wen, int f)
    {
        int mal = 0, am = 0;
        if (FindePaar(wer, wen) is { } p && p.KamVor(f) is var n and > 0) (mal, am) = (n, p.Letzte);
        if (_taten.Finde(wen) is { } t)
        {
            if (Taten.Zahl(t.Ueberall, f) is var u and > 0) (mal, am) = (mal + u, Math.Max(am, t.UeberallAm));
            if (Taten.Zahl(t.Gegend, f) is var g and > 0 && K.Zeit.WohnenNah(wer, wen)) (mal, am) = (mal + g, Math.Max(am, t.GegendAm));
        }
        if (IstMentor(wen, wer) || IstMentor(wer, wen)) return (Math.Min(3, Math.Max(mal, D.KenntZumStart.Mentor)), Tag);
        return (Math.Min(3, mal), am);
    }

    public Einschaetzung Schaetzt(int wer, int wen, Faehigkeit f)
    {
        int wert = Math.Max(1, (int)Math.Round(K.Leute.MitAlter(wen, f)));      // was er heute noch kann, nicht was er einmal gelernt hat
        if (wer == wen) return new(wert, wert);
        var (mal, zuletzt) = Weiss(wer, wen, (int)f);
        int breit = D.Spanne[mal];
        if (mal > 0 && Tag - zuletzt > D.Einschaetzen.Jahre * 365.25) breit = Math.Max(1, breit);
        // Der Würfel hängt fest an den beiden und der Fähigkeit, und die engere Spanne liegt immer in der weiten
        double w = Fest("schaetzt", wer * 9973 + wen, DateOnly.FromDayNumber((int)f + 1)); int k = (int)(w * 4), m = k == 0 ? 0 : k == 3 ? 1 : (int)(w * 8) & 1;
        int von = wert - (breit == 3 ? k : breit == 1 ? m : 0);
        if (mal == 0) von += (Wesen(wen) & Entscheiden.Wesen.Stolz) != 0 ? D.Einschaetzen.Stolz : (Wesen(wen) & Entscheiden.Wesen.Bescheiden) != 0 ? D.Einschaetzen.Bescheiden : 0;
        von = Math.Clamp(von, 1, 10 - breit);
        return new(von, von + breit);
    }

    public IReadOnlyList<string> KenntZuege(int wer, int wen)
    {
        var alle = Wer(wen).Eigenschaften; var e = K.Kern.Eigenschaften;
        if (wer == wen || FindePaar(wer, wen) is { } p && p.Touren >= D.Einschaetzen.AlleAb || IstMentor(wen, wer) || IstMentor(wer, wen) || Liiert(wer, wen)) return alle.Select(x => e[x].Code).ToArray();
        var l = new List<byte>();
        // Auf jeder Tour merkt man zwei, immer in derselben Reihenfolge
        int touren = FindePaar(wer, wen)?.Touren ?? 0;
        if (touren > 0) l.AddRange(alle.OrderBy(x => Fest("zug", wer * 9973 + wen, DateOnly.FromDayNumber(x + 1))).Take(touren * D.Einschaetzen.JeTour));
        // Aus Interviews und Büchern kennen alle dieselben zwei
        if (K.Ruhm.Ruhm(wen) >= D.Ruf.Ansehen) l.AddRange(alle.Where(x => e[x].Art == EigenschaftArt.Charakter).OrderBy(x => Fest("auffaellig", wen, DateOnly.FromDayNumber(x + 1))).Take(D.Taten.Auffaellig));
        var codes = l.Distinct().Select(x => e[x].Code).ToList();
        if (_taten.Finde(wen) is { } t) for (int i = 0; i < Artencode.Length; i++) if (Taten.Zahl(t.Arten, i) >= D.Taten.Vorliebe && alle.Any(x => e[x].Code == Artencode[i]) && !codes.Contains(Artencode[i])) codes.Add(Artencode[i]);
        return codes;
    }

    // ---- Freunde von Freunden (P87) ---------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Auf kleinen Touren mit freiem Platz fragt mancher, ob noch jemand mitdarf. Gesellige für jeden Freund, Verschlossene nie, alle anderen nur für einen engen. Wer die Tour plant, entscheidet, ein Nein kostet nichts.
    /// </summary>
    private void BringtJemandMit(Fahrt f)
    {
        if (f.Art is not (Fahrtart.Tour or Fahrtart.Klettergarten) || f.Leute.Count < 2 || f.Leute.Count >= D.Seilpartner.Team) return;
        foreach (int w in f.Leute.ToArray())
        {
            if (w == f.Leiter || IstSpieler(w)) continue;
            var x = Wesen(w);
            if ((x & Entscheiden.Wesen.Verschlossen) != 0) continue;
            foreach (int freund in Freunde(w, (x & Entscheiden.Wesen.Gesellig) != 0 ? Freundschaft.Freund : Freundschaft.EngerFreund))
            {
                if (f.Leute.Contains(freund) || IstSpieler(freund) || !K.Leute.KannKlettern(freund) || !K.Fahrten.Frei(freund, f.Abreise, f.Rueckkehr) || !K.Planung.KaemeMit(freund, w, f.Ziel, f.Abreise, f.Rueckkehr).Ja) continue;
                if (IstSpieler(f.Leiter))
                    Fragt("mitbringen", TextRef.Von("karriere_beziehungen.frage_mitbringen", ("wer", Name(w)), ("freund", Name(freund))), new[] { TextRef.Von("karriere_beziehungen.antwort_kann_mit"), TextRef.Von("karriere_beziehungen.antwort_diesmal_nicht") },
                        0, 1, Frist(f.Abreise, 7), w, f.Nr, freund.ToString(System.Globalization.CultureInfo.InvariantCulture), Anhaltegrund.Einladung);
                // Einen Fremden nimmt er mit, wenn er dem traut, der fragt. Wen er nicht leiden kann, den nicht. ANNAHME
                else if (Kennt(f.Leiter, freund) ? Sympathie(f.Leiter, freund) >= D.Berg.Grundwert - 10 : Vertrauen(f.Leiter, w) >= D.Berg.Grundwert) K.Fahrten.Dazu(f, freund);
                return;
            }
        }
    }

    /// <summary>So viele Tage hat er Zeit zum Antworten, aber nie länger als bis zum Tag davor.</summary>
    private DateOnly Frist(DateOnly vor, int tage) { var b = K.Heute.AddDays(tage); if (b >= vor) b = vor.AddDays(-1); return b < K.Heute ? K.Heute : b; }
}
