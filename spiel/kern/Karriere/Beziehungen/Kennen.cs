using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Beziehungen;

/// <summary>Was sich von jemandem herumgesprochen hat (P305). Es zählt nur, was ihn wirklich gefordert hat.</summary>
internal sealed class Taten
{
    /// <summary>Je Fähigkeit zwei Bit, höchstens drei: Taten, die jeder kennt, und solche, von denen man nur in seiner Gegend weiß.</summary>
    public int Ueberall, Gegend;
    public int UeberallAm, GegendAm;
    /// <summary>Wie oft er Winter, allein, große Höhe und Neues gemacht hat, je zwei Bit.</summary>
    public int Arten, ArtenGegend;
    public static int Zahl(int x, int i) => x >> 2 * i & 3;
    public static int Mehr(int x, int i) { int n = Math.Min(3, Zahl(x, i) + 1); return x & ~(3 << 2 * i) | n << 2 * i; }
    public JsonNode Schreibe() => new JsonArray(Ueberall, Gegend, UeberallAm, GegendAm, Arten, ArtenGegend);
    public static Taten Lies(JsonNode n) => new() { Ueberall = n[0]!.GetValue<int>(), Gegend = n[1]!.GetValue<int>(), UeberallAm = n[2]!.GetValue<int>(), GegendAm = n[3]!.GetValue<int>(), Arten = n[4]!.GetValue<int>(), ArtenGegend = n.AsArray().Count > 5 ? n[5]!.GetValue<int>() : 0 };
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
        Auf<FahrtGeplant>(m => { BringtJemandMit(m.Fahrt); WillstDuJemandenMitbringen(m.Fahrt); }); Auf<KommtDazu>(m => { if (IstSpieler(m.Wer)) WillstDuJemandenMitbringen(m.Fahrt); });
        K.Fragen.BeiAntwort("beziehungen/mitgenommen", (f, wahl) => { if (wahl != 0 || !Lebt(f.Von)) return; if (K.Fahrten.Finde((int)f.Zahl) is not { Stand: Fahrtstand.Geplant } t || t.Leute.Count >= D.Seilpartner.Team || !K.Fahrten.Dazu(t, K.Spieler)) { Schreibe(f.Von, TextRef.Von("karriere_beziehungen.kein_platz_mehr", ("wer", Name(f.Von)))); return; } if (t.Leiter != f.Von) LerntKennen(K.Spieler, t.Leiter, Kennenlernort.UeberFreunde); });
        K.Fragen.BeiAntwort("beziehungen/wen_mitbringen", (f, wahl) =>
        {
            var wen = f.Angabe.Split(',').Select(x => int.Parse(x, System.Globalization.CultureInfo.InvariantCulture)).ToArray(); if (wahl >= wen.Length || K.Fahrten.Finde((int)f.Zahl) is not { Stand: Fahrtstand.Geplant } t || !t.Leute.Contains(K.Spieler)) return; int wer = wen[wahl];
            if (Lebt(wer) && t.Leute.Count < D.Seilpartner.Team && DarfMit(t, K.Spieler, wer) && Kaeme(wer, K.Spieler, t) && K.Fahrten.Dazu(t, wer)) Schreibe(wer, TextRef.Von("karriere_beziehungen.bringst_mit", ("wer", Name(wer)))); else Schreibe(t.Leiter, TextRef.Von("karriere_beziehungen.darf_nicht_mit", ("leiter", Name(t.Leiter)), ("wer", Name(wer))));
        });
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
            // Leichteres kennt man nur in der eigenen Gegend, auch drei leichte Alleingänge verraten dort eine Vorliebe
            ref int arten = ref (ueberall ? ref t.Arten : ref t.ArtenGegend);
            if (K.Regeln.Jahreszeiten.Winterbegehung(berg.Breite, e.Gipfeltag ?? K.Heute)) arten = Taten.Mehr(arten, 0);
            if (f.Leute.Count == 1 && !K.Expeditionen.Firmenfahrt(f.Nr)) arten = Taten.Mehr(arten, 1);
            if (berg.Hoehe >= GrosseHoehe) arten = Taten.Mehr(arten, 2);
            if (e.NeueRoute) arten = Taten.Mehr(arten, 3);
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

    /// <summary>Was sich auf dieser Tour gezeigt hat (P305), höchstens zwei je Tour. ANNAHME, woran man es merkt: am Ziel und am Wetter, am Streit, am Umkehren, am Führen und daran, wer wem geholfen oder geschadet hat.</summary>
    private void Bemerkt(int a, int b, Fahrt f, Bergergebnis e)
    {
        var p = NimmPaar(a, b); if (p.Touren > D.Einschaetzen.AlleAb) return; Merkt(Math.Min(a, b), Math.Max(a, b), p.MerktA); Merkt(Math.Max(a, b), Math.Min(a, b), p.MerktB);
        void Merkt(int wer, int wen, List<byte> liste)
        {
            var berg = K.Regeln.Berge[f.Ziel]; var k = Wer(wen); var von = _folgen.Where(x => x.Fahrt == f.Nr && x.Zu == wen).ToArray(); var codes = new List<string>(); bool kamHoch = e.Oben.Count > 0;
            if (von.Any(x => x.S <= D.Entschuldigung.Streit)) codes.AddRange(new[] { "SELFISH", "IRRESPONSIBLE", "CALLOUS", "CONFRONTATIONAL", "STUBBORN", "IMPATIENT", "RECKLESS", "CONTROLLING" }); if (von.Any(x => x.S > 0 && x.V > 0)) codes.AddRange(new[] { "SELF_SACRIFICING", "EMPATHETIC", "TEAM_PLAYER", "RESPONSIBLE", "LOYAL", "PATIENT" });
            if (wen == f.Leiter) codes.AddRange(new[] { "NATURAL_LEADER", "CONTROLLING", "DECISIVE", "INDECISIVE" }); if (!kamHoch) codes.AddRange(new[] { "CAUTIOUS", "NERVOUS", "DEMORALIZED_EASILY", "PESSIMISTIC", "STUBBORN" }); else codes.AddRange(new[] { "RECKLESS", "FEARLESS", "AMBITIOUS", "DECISIVE" });
            if (K.Regeln.Jahreszeiten.Winterbegehung(berg.Breite, e.Gipfeltag ?? K.Heute)) codes.AddRange(new[] { "WINTER", "COLD_SENSITIVE", "COLD_RESISTANT" }); if (berg.Hoehe >= GrosseHoehe) codes.AddRange(new[] { "HIGH_ALTITUDE", "LOW_APPETITE_AT_ALTITUDE", "ALTITUDE_APPETITE" }); if (e.NeueRoute) codes.AddRange(new[] { "NEW_ROUTES", "ADVENTUROUS" });
            int n = 0; foreach (string c in codes) { if (n >= D.Einschaetzen.JeTour) break; if (K.Kern.Eigenschaften.Finde(c) is { } z && k.Eigenschaften.Contains(z.Nr) && !liste.Contains(z.Nr)) { liste.Add(z.Nr); n++; } }
        }
    }

    public IReadOnlyList<string> KenntZuege(int wer, int wen)
    {
        var alle = Wer(wen).Eigenschaften; var e = K.Kern.Eigenschaften;
        if (wer == wen || FindePaar(wer, wen) is { } p && p.Touren >= D.Einschaetzen.AlleAb || IstMentor(wen, wer) || IstMentor(wer, wen) || Liiert(wer, wen)) return alle.Select(x => e[x].Code).ToArray();
        var l = new List<byte>();
        // Auf jeder Tour merkt man zwei, zuerst die, die sich dort gezeigt haben. Zeigte sich nichts, immer in derselben Reihenfolge
        var paar = FindePaar(wer, wen); int touren = paar?.Touren ?? 0; var gemerkt = paar is null ? new List<byte>() : wer < wen ? paar.MerktA : paar.MerktB;
        if (touren > 0) l.AddRange(gemerkt.Where(alle.Contains).Concat(alle.Where(x => !gemerkt.Contains(x)).OrderBy(x => Fest("zug", wer * 9973 + wen, DateOnly.FromDayNumber(x + 1)))).Take(touren * D.Einschaetzen.JeTour));
        // Aus Interviews und Büchern kennen alle dieselben zwei
        if (K.Ruhm.Ruhm(wen) >= D.Ruf.Ansehen) l.AddRange(alle.Where(x => e[x].Art == EigenschaftArt.Charakter).OrderBy(x => Fest("auffaellig", wen, DateOnly.FromDayNumber(x + 1))).Take(D.Taten.Auffaellig));
        var codes = l.Distinct().Select(x => e[x].Code).ToList();
        if (_taten.Finde(wen) is { } t) for (int i = 0; i < Artencode.Length; i++) if (Taten.Zahl(t.Arten, i) + (Taten.Zahl(t.ArtenGegend, i) is var nah and > 0 && K.Zeit.WohnenNah(wer, wen) ? nah : 0) >= D.Taten.Vorliebe && alle.Any(x => e[x].Code == Artencode[i]) && !codes.Contains(Artencode[i])) codes.Add(Artencode[i]);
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
                if (f.Leute.Contains(freund) || !K.Leute.KannKlettern(freund) || !K.Fahrten.Frei(freund, f.Abreise, f.Rueckkehr) || !Kaeme(freund, w, f)) continue;
                if (IstSpieler(f.Leiter))
                    Fragt("mitbringen", TextRef.Von("karriere_beziehungen.frage_mitbringen", ("wer", Name(w)), ("freund", Name(freund))), new[] { TextRef.Von("karriere_beziehungen.antwort_kann_mit"), TextRef.Von("karriere_beziehungen.antwort_diesmal_nicht") },
                        0, 1, Frist(f.Abreise, 7), w, f.Nr, freund.ToString(System.Globalization.CultureInfo.InvariantCulture), Anhaltegrund.Einladung);
                else if (DarfMit(f, w, freund))
                {
                    // Ist der Freund der Spieler, kommt er nicht einfach mit, er wird gefragt (REDWM 15)
                    if (IstSpieler(freund)) LaedtEin(f, w); else K.Fahrten.Dazu(f, freund);
                }
                return;
            }
        }
    }

    /// <summary>Einen Fremden nimmt der Leiter mit, wenn er dem traut, der fragt. Wen er nicht leiden kann, den nicht. ANNAHME</summary>
    private bool DarfMit(Fahrt f, int fragt, int freund) => Kennt(f.Leiter, freund) ? Sympathie(f.Leiter, freund) >= D.Berg.Grundwert - 10 : Vertrauen(f.Leiter, fragt) >= D.Berg.Grundwert;

    /// <summary>Käme er mit? Den Spieler fragt man auch, wenn er sonst lieber etwas anderes täte. Nur wer gar nicht kann, wird nicht gefragt.</summary>
    private bool Kaeme(int wer, int fragt, Fahrt f) => K.Planung.KaemeMit(wer, fragt, f.Ziel, f.Abreise, f.Rueckkehr) is var z && (z.Ja || IstSpieler(wer) && z.Grund is Neingrund.KeineLust or Neingrund.ZuLeicht or Neingrund.KeinGeld or Neingrund.Familie);

    /// <summary>Kommt der Spieler auf eine kleine Tour mit, auf der noch Platz ist, darf auch er fragen, ob jemand mitdarf. Wer die Tour plant, entscheidet. Seine Figur fragt so wie alle anderen.</summary>
    private void WillstDuJemandenMitbringen(Fahrt f)
    {
        int ich = K.Spieler; if (!K.SpielerLebt || f.Leiter == ich || !f.Leute.Contains(ich) || f.Stand != Fahrtstand.Geplant || f.Abreise <= K.Heute || f.Art is not (Fahrtart.Tour or Fahrtart.Klettergarten) || f.Leute.Count < 2 || f.Leute.Count >= D.Seilpartner.Team || K.Fragen.Offen.Any(q => q.Art == "beziehungen/wen_mitbringen" && q.Zahl == f.Nr)) return;
        var wen = Freunde(ich, Freundschaft.Freund).Where(w => !f.Leute.Contains(w) && K.Leute.KannKlettern(w) && K.Fahrten.Frei(w, f.Abreise, f.Rueckkehr) && Kaeme(w, ich, f)).OrderByDescending(w => Sympathie(ich, w)).ThenBy(w => w).Take(3).ToArray(); if (wen.Length == 0) return;
        var x = Wesen(ich); bool fragt = (x & Entscheiden.Wesen.Verschlossen) == 0 && ((x & Entscheiden.Wesen.Gesellig) != 0 || Freunde(ich, Freundschaft.EngerFreund).Contains(wen[0]));
        Fragt("wen_mitbringen", TextRef.Von("karriere_beziehungen.frage_wen_mitbringen", ("leiter", Name(f.Leiter)), ("ziel", K.Regeln.Berge[f.Ziel].Name)), wen.Select(w => TextRef.Von("karriere_beziehungen.antwort_person", ("wer", Name(w)))).Append(TextRef.Von("karriere_beziehungen.antwort_niemanden")).ToArray(), fragt ? 0 : wen.Length, wen.Length, Frist(f.Abreise, 7), 0, f.Nr, string.Join(',', wen), Anhaltegrund.Einladung);
    }

    /// <summary>Ein Freund fragt den Spieler, ob er auf eine kleine Tour mitkommt, auf der noch Platz ist.</summary>
    private void LaedtEin(Fahrt f, int wer)
    {
        if (f.Abreise <= K.Heute || K.Fragen.Offen.Any(q => q.Art == "beziehungen/mitgenommen" && q.Zahl == f.Nr)) return; bool will = K.Planung.KaemeMit(K.Spieler, wer, f.Ziel, f.Abreise, f.Rueckkehr).Ja;
        Fragt("mitgenommen", TextRef.Von(f.Leiter == wer ? "karriere_beziehungen.frage_mitgenommen" : "karriere_beziehungen.frage_mitgenommen_mit", ("wer", Name(wer)), ("leiter", Name(f.Leiter)), ("ziel", K.Regeln.Berge[f.Ziel].Name), ("ab", Tagwort(f.Abreise)), ("bis", Tagwort(f.Rueckkehr))), new[] { TextRef.Von("karriere_beziehungen.antwort_komme_mit"), TextRef.Von("karriere_beziehungen.antwort_diesmal_nicht") },
            will ? 0 : 1, 1, Frist(f.Abreise, 7), wer, f.Nr, "", Anhaltegrund.Einladung);
    }
    private static string Tagwort(DateOnly t) => t.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>So viele Tage hat er Zeit zum Antworten, aber nie länger als bis zum Tag davor.</summary>
    private DateOnly Frist(DateOnly vor, int tage) { var b = K.Heute.AddDays(tage); if (b >= vor) b = vor.AddDays(-1); return b < K.Heute ? K.Heute : b; }
}
