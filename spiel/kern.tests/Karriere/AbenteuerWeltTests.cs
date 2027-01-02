using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Tests.Karriere.Fix11;

namespace MountainMaster.Tests.Karriere;

/// <summary>Abenteuer ohne Klettern in der Karriere (WM-LÜCKEN Teil D, F31, K B3 und B29).</summary>
public static class AbenteuerWeltTests
{
    private static DateOnly T(int j, int m, int t) => new(j, m, t);
    internal static string Id(Karrierewelt k, string kurz) => k.Kern.Abenteuerregeln.Alle.First(a => a.Kurz == kurz).Ziel;
    internal static void Kann(Karrierewelt k, int wer, byte wie) { foreach (var f in new[] { Faehigkeit.Ausdauer, Faehigkeit.Ueberleben, Faehigkeit.Orientierung, Faehigkeit.Nerven, Faehigkeit.Kraft, Faehigkeit.Fuehrung, Faehigkeit.Eis }) k.Bestand[wer].Kletterer.Koennen[(int)f] = wie; }
    internal static int[] Starke(Karrierewelt k, int zahl, byte wie = 9) { var l = k.Bestand.Lebende.Where(p => p.Art == Personenart.Kletterer && p.Nummer != k.Spieler && k.Fahrten.Von(p.Nummer).Count == 0 && k.Bestand.Alter(p.Nummer) is > 24 and < 45).Take(zahl).Select(p => p.Nummer).ToArray(); foreach (int w in l) Kann(k, w, wie); return l; }

    [Pruefung] public static void Alle_zwanzig_kommen_in_der_Karriere_an()
    {
        var k = Weltprobe.Neu(60, 3); var alle = k.Kern.Abenteuerregeln.Alle.ToArray(); Ist.Gleich(20, alle.Length, "zwanzig Abenteuer"); int wer = Starke(k, 1)[0];
        foreach (var a in alle)
        {
            Ist.Wahr(k.Regeln.Berge.Finde(a.Ziel) is not null, a.Kurz + " steht im Verzeichnis"); Ist.Gleich(Fahrtart.Abenteuer, k.Regeln.Fahrtart(a.Ziel), a.Kurz); var (tage, kamele) = k.Kern.Abenteuerplan(a.Ziel, 1990, 2); var los = T(1990, a.LosMonat, a.LosTag); var reise = k.Zeit.Reise(wer, a.Ziel, los); var kosten = k.Geld.Kosten(wer, a.Ziel, Fahrtart.Abenteuer, 2, los, tage);
            Console.WriteLine($"  {a.Kurz,-22} Stufe {a.Stufe,2} {tage,4} Tage, {kamele,2} Kamele, Reise {reise.TageHin} Tage {reise.Kosten} M, Kasse {kosten.Summe} M, Genehmigung 1963 {k.Expeditionen.Genehmigung(a.Ziel, T(1963, 6, 1), 2).Stand} 1990 {k.Expeditionen.Genehmigung(a.Ziel, los, 2).Stand}");
            Ist.Wahr(tage > 0 && reise.Kosten > 0 && k.Zeit.GuteMonate(a.Ziel).Single() == a.LosMonat, a.Kurz); Ist.Gleich(a.Art == Kern.Abenteuer.Abenteuerart.Wueste, kamele > 0, "Kamele nur in der Wüste " + a.Kurz);
        }
        foreach (int nr in Enumerable.Range(166, 7)) Ist.Wahr(((Array)Innen.Rufe(k.Planung, "Kandidaten", Innen.Rufe(Innen.Feld<object>(k.Planung, "R"), "Ziel", nr))!).Length > 0, "Ziel " + nr + " hat einen Ort");
    }

    [Pruefung] public static void Jede_ferne_Fahrt_kommt_zu_einem_Ende()
    {
        var k = Weltprobe.Neu(120, 4); k.BisZu(T(1963, 3, 1)); int am = 0;
        foreach (var a in k.Kern.Abenteuerregeln.Alle.Where(a => a.Kurz != "amazonas_fuss").ToArray())
        {
            var l = Starke(k, 2); var uhr = System.Diagnostics.Stopwatch.StartNew(); var aus = Innen.Rufe(k.Fern, "Erlebe", Fern(k, a.Ziel, l))!; var oben = Innen.Feld<int[]>(aus, "Oben"); var ende = Innen.Feld<DateOnly>(aus, "Ende"); int e = ((System.Collections.ICollection)aus.GetType().GetProperty("Ereignisse")!.GetValue(aus)!).Count, g = ((System.Collections.ICollection)aus.GetType().GetProperty("Gelernt")!.GetValue(aus)!).Count;
            Console.WriteLine($"  {a.Kurz,-22} {oben.Length} am Ziel, {ende.DayNumber - T(1990, a.LosMonat, a.LosTag).DayNumber + 1} Tage, {e} Ereignisse, {g} lernen, {uhr.ElapsedMilliseconds} ms"); am += oben.Length; Ist.Wahr(g + e > 0, "es ist etwas geschehen");
        }
        Ist.Wahr(am >= 20, "gute Leute kommen meistens an, " + am);
    }
    /// <summary>Gefahr wird danach gerechnet, was er selbst kann, und in Halbrente gilt die Grenze einer normalen Tour mit seinem Charakter (P213, K B3).</summary>
    [Pruefung]
    public static void Einem_Anfaenger_ist_es_zu_gefaehrlich()
    {
        var k = Weltprobe.Neu(80, 6); k.BisZu(T(1963, 2, 1)); var pol = Innen.Rufe(Innen.Feld<object>(k.Planung, "R"), "Berg", Id(k, "groenland_quer"))!; var l = Starke(k, 3); Kann(k, l[1], 3); string ziel = Id(k, "groenland_quer"); foreach (int a in l) foreach (int b in l) if (a != b) Expeditionen.Expeditionsprobe.Freunde(k, a, b);
        double G(int w) => (double)Innen.Rufe(k.Planung, "GefahrAbenteuer", w, pol, null, false)!; Console.WriteLine($"  wer es kann {G(l[0]):0}, der Anfänger {G(l[1]):0}"); Ist.Wahr(G(l[0]) < 25 && G(l[1]) > 40, "harmlos für den einen, Wahnsinn für den anderen");
        var ja = k.Planung.WasSagtEr(l[2], l[0], ziel, "", T(1964, 8, 10), T(1964, 9, 15)); var nein = k.Planung.WasSagtEr(l[1], l[0], ziel, "", T(1964, 8, 10), T(1964, 9, 15)); Console.WriteLine($"  der Gute {ja.Ja} {ja.Nein}, der Anfänger {nein.Ja} {nein.Nein}"); Ist.Wahr(!nein.Ja && nein.Nein is Neingrund.ZuSchwer or Neingrund.ZuGefaehrlich, "der Anfänger kommt nicht mit");
        var r = Innen.Feld<Kern.Karriere.Planung.Planungsregeln>(k.Planung, "R"); double Grenze(string z) => r.GrenzeAbenteuer(r.Wort(z), Kern.Entscheiden.Zielgewicht.Normal); Ist.Gleich(51.0, Math.Round(Grenze("ehrgeizig")), "ein Ehrgeiziger"); Ist.Gleich(56.0, Math.Round(Grenze("waghalsig")), "ein Waghalsiger");
    }

    /// <summary>Wer von einem Abenteuer träumt, nimmt es sich vor, sobald er es kann. Reicht es noch nicht, kommt erst ein kleineres (P290, K B29).</summary>
    [Pruefung]
    public static void Vom_Traum_zum_Plan()
    {
        var k = Weltprobe.Neu(80, 7); k.BisZu(T(1963, 2, 1)); var l = Starke(k, 2); Kann(k, l[1], 4); var plan = k.Planung; var koepfe = Innen.Feld<System.Collections.IDictionary>(plan, "_kopf"); var ziel = Innen.Rufe(Innen.Feld<object>(plan, "R"), "Ziel", 168)!; var ist = new List<string>();
        foreach (int w in l)
        {
            ((Kern.Karriere.Geld.Geldthema)k.Geld).BeginneMit(w, Berufe.Reich, 100000); k.Allein(w); var kopf = koepfe[w]!; k.Verteiler.Schritt(() => { foreach (var p in Innen.Feld<System.Collections.IList>(kopf, "Plaene").Cast<object>().ToArray()) Innen.Rufe(plan, "Streiche", kopf, p); Innen.Rufe(plan, "NimmTraum", w, kopf, Innen.Rufe(plan, "Fasse", w, kopf, ziel, "")); Innen.Rufe(plan, "PlaneGrosses", w, kopf, Innen.Rufe(plan, "Wesen", w)); });
            string p0 = Innen.Feld<System.Collections.IList>(kopf, "Plaene").Cast<object>().Select(p => Innen.Feld<string>(p, "Ziel") + " " + Innen.Feld<object>(p, "Art") + " " + DateOnly.FromDayNumber(Innen.Feld<int>(p, "Ab"))).FirstOrDefault() ?? ""; ist.Add(p0); Console.WriteLine("  " + p0);
        }
        Ist.Wahr(ist[0].Contains("GREENLAND") && ist[0].Contains("Traum"), "er geht nach Grönland"); Ist.Wahr(ist[1].StartsWith("ADV_", StringComparison.Ordinal) && !ist[1].Contains("GREENLAND") && ist[1].Contains("Projekt"), "er übt erst an etwas Kleinerem");
    }

    /// <summary>Mitten auf einem fernen Abenteuer gespeichert und geladen, geht es genauso weiter.</summary>
    [Pruefung]
    public static void Mitten_unterwegs_geladen_geht_es_gleich_weiter()
    {
        var k = Weltprobe.Neu(80, 8); k.BisZu(T(1963, 10, 1)); var l = Starke(k, 2); foreach (int w in l) ((Kern.Karriere.Geld.Geldthema)k.Geld).BeginneMit(w, Berufe.Reich, 100000); string ziel = Id(k, "tenere"), warum = ""; Fahrt? f = null; k.Verteiler.Hoere<FahrtGeplatzt>("probe", m => { if (m.Fahrt == f) warum = k.Heute + " " + m.Grund; }); k.Verteiler.Schritt(() => f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Abenteuer, ziel, "", l[1], new[] { l[1] }, T(1963, 10, 30), 35)).Fahrt); Ist.Wahr(f is not null, "geplant"); k.BisZu(T(1963, 11, 9)); Ist.Gleich(Fahrtstand.AmBerg, f!.Stand, "unterwegs, " + warum);
        int vorher = k.Kern.Abenteuerbuch.Von(ziel).Begangen; var neu = Weltprobe.NachDemLaden(k); Ist.Gleich(Weltprobe.Stand(k), Weltprobe.Stand(neu), "derselbe Stand"); foreach (var x in new[] { k, neu }) x.BisZu(T(1964, 1, 15)); Ist.Gleich(Weltprobe.Stand(k), Weltprobe.Stand(neu), "gleich weiter"); Console.WriteLine($"  {k.Ruhm.TourenVon(l[1]).Last().Ausgang}, {vorher} auf {k.Kern.Abenteuerbuch.Von(ziel).Begangen}"); Ist.Wahr(k.Ruhm.TourenVon(l[1]).Any(t => t.Ziel == ziel), "es steht im Tourenbuch");
    }

    /// <summary>Was andere erleben, liest der Spieler zuhause in der Zeitung (F31).</summary>
    [Pruefung]
    public static void Von_anderen_steht_es_in_der_Zeitung()
    {
        var k = Weltprobe.Neu(120, 8, mitSpieler: true); k.BisZu(T(1963, 2, 1)); int l = 0, oben = 0; var wer = Starke(k, 8); var orte = new List<string>(); foreach (int w in wer) ((Kern.Karriere.Geld.Geldthema)k.Geld).BeginneMit(w, Berufe.Reich, 200000);
        foreach (var a in k.Kern.Abenteuerregeln.Alle.Where(a => a.Erste is null || a.Erste.Value.Item1 <= 1963).Take(4)) { int er = wer[l++], mit = wer[l++ % 8]; Fahrt? f = null; var los = T(a.LosMonat > 4 ? 1963 : 1964, a.LosMonat, a.LosTag); int tage = k.Kern.Abenteuerplan(a.Ziel, los.Year, 2).Tage; k.Verteiler.Schritt(() => f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Abenteuer, a.Ziel, "", er, new[] { er, mit }, los, tage)).Fahrt); if (f is not null) orte.Add(a.Ziel); }
        foreach (int w in wer) Expeditionen.Expeditionsprobe.Freunde(k, k.Spieler, w, 30, 30); while (k.Heute < T(1964, 9, 1) && k.SpielerLebt) { k.Weiter(1); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); }
        foreach (string z in orte) { var touren = k.Ruhm.TourenVon(wer[orte.IndexOf(z) * 2]).Where(t => t.Ziel == z).ToArray(); var news = k.Ruhm.NewsUeber(z); oben += touren.Count(t => t.Oben.Count > 0); foreach (var n in news) { string satz = k.Kern.Texte.Hole(n.Text); Console.WriteLine("  " + satz); Ist.Wahr(!satz.Contains('{') && !satz.Contains("karriere_", StringComparison.Ordinal), satz); } if (touren.Any(t => t.Oben.Count > 0)) Ist.Wahr(news.Count > 0, z + " steht in der Zeitung"); }
        Ist.Wahr(orte.Count >= 2 && oben > 0, $"{orte.Count} geplant, {oben} geschafft");
    }

    /// <summary>Das Zelt auf einer Tour ohne Lager kostet jeden gleich viel, den Spieler wie alle anderen (EICHEN-P, Frage 4).</summary>
    [Pruefung]
    public static void Das_Zelt_kostet_jeden_gleich_viel()
    {
        var k = Weltprobe.Neu(80, 8, mitSpieler: true); k.BisZu(T(1963, 2, 1)); int er = Starke(k, 1)[0]; var l = new[] { k.Spieler, er }; foreach (int w in l) ((Kern.Karriere.Geld.Geldthema)k.Geld).BeginneMit(w, Berufe.Reich, 100000); if (k.Fahrten.Naechste(k.Spieler) is { } alt) k.Fahrten.SageAb(alt, Platzgrund.Abgesagt);
        var f = k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, "OBJ_ALPS_BERNESE_ALPS_EIGER", "", er, l, T(1963, 8, 1), 5)).Fahrt!; Ist.Wahr(f is not null, "geplant"); var vorher = l.Select(w => k.Geld.Konto(w)).ToArray(); k.Verteiler.Schritt(() => k.Geld.ZahlenZelt(f!));
        Ist.Folge(new[] { 125, 125 }, l.Select((w, i) => vorher[i] - k.Geld.Konto(w)).ToArray(), "jeder 125 M"); Ist.Gleich(125, k.Geld.Zeltpreis, "steht auch beim Packen");
    }

    /// <summary>Nachschub kostet je Ort einen Flug, steht in der Kasse, und andere lassen ihn weg, wenn sie ihn sich nicht leisten können (NACHSCHUB).</summary>
    [Pruefung]
    public static void Nachschub_kostet_und_wer_es_nicht_hat_laesst_ihn_weg()
    {
        var k = Weltprobe.Neu(80, 8); k.BisZu(T(1963, 7, 1)); string eis = Id(k, "antarktis_quer"), wald = Id(k, "amazonas_fuss"); int Flug(string z, int jahr) => k.Geld.Kosten(0, z, Fahrtart.Abenteuer, 2, T(jahr, 10, 1), 100).Posten.Where(p => p.Was == Zahlgrund.Nachschub).Sum(p => p.Betrag);
        Ist.Gleich(1000, Flug(eis, 1963), "zwei Orte, zwei Flüge"); Ist.Gleich(600, Flug(eis, 2020), "2020 kostet der Flug 300 M"); Ist.Gleich(0, Flug(wald, 1963), "im Dschungel fliegt niemand, dort kauft man ein"); Ist.Gleich(0, Flug(Id(k, "alaska_yukon"), 1963), "wer dadurch nicht früher ankommt, bestellt nichts");
        foreach (bool reich in new[] { true, false })
        {
            var l = Starke(k, 2); foreach (int w in l) ((Kern.Karriere.Geld.Geldthema)k.Geld).BeginneMit(w, reich ? Berufe.Reich : Berufe.Hilfsarbeit, 200000); var los = T(reich ? 1963 : 1964, 11, 1); var ab = los.AddDays(-k.Zeit.Reise(l[0], eis, los).TageHin); int tage = k.Kern.Abenteuerplan(eis, los.Year, 2).Tage; Fahrt? f = null; k.Verteiler.Schritt(() => f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Abenteuer, eis, "", l[0], l, ab, tage)).Fahrt); Ist.Wahr(f is { OhneNachschub: false }, "bestellt wird, was Tage spart"); k.BisZu(k.Geld.Zahltag(f!).AddDays(-1)); if (f!.Stand != Fahrtstand.Geplant) throw new PruefungFehlt("geplatzt"); Ist.Wahr(!k.Geld.IstBezahlt(f.Nr), "noch nicht bezahlt " + k.Heute + " " + k.Geld.Zahltag(f));
            if (!reich) { var teil = k.Geld.GeldFuer(f.Nr)!.Teile; foreach (int w in l) { int weg = k.Zeit.Reise(w, eis, f.Abreise).Kosten + k.Geld.LohnFuer(f.Nr, w); Innen.Rufe(k.Geld, "Buche", w, teil[w] + weg - 100 - k.Geld.Konto(w), "Sonstiges"); } }
            k.Weiter(1); Console.WriteLine($"  reich {reich}: {f.Stand}, {f.Leute.Count} Leute, bezahlt {k.Geld.IstBezahlt(f.Nr)}, Flüge {k.Geld.BezahlteFluege(f.Nr)}, {f.BergBis.DayNumber - f.BergAb.DayNumber + 1} statt {tage} Tage"); Ist.Gleich(!reich, f.OhneNachschub, "nur wem das Geld fehlt, der lässt ihn weg"); Ist.Gleich(reich ? 2 : 0, k.Geld.BezahlteFluege(f.Nr) ?? -1, "bezahlte Flüge"); Ist.Gleich(2, f.Leute.Count, "beide fahren trotzdem");
        }
    }

    /// <summary>Nur zum Nachsehen: Wer geht in dreißig Jahren von selbst?</summary>
    public static void Dreissig_Jahre(int leute, int bis)
    {
        var k = Weltprobe.Neu(leute, 5); var l = new List<string>(); var ab = new SortedDictionary<string, int>(); int fahrten = 0, geplatzt = 0; k.Verteiler.Hoere<FahrtGeplant>("probe", g => { if (g.Fahrt.Art == Fahrtart.Abenteuer) fahrten++; }); k.Verteiler.Hoere<FahrtGeplatzt>("probe", g => { if (g.Fahrt.Art == Fahrtart.Abenteuer) { geplatzt++; l.Add($"{k.Heute} geplatzt {g.Grund} {g.Fahrt.Ziel}"); } });
        k.Verteiler.Hoere<VomBergZurueck>("probe", v => { if (v.Fahrt.Art == Fahrtart.Abenteuer) l.Add($"{k.Heute} {v.Fahrt.Ziel[4..]} ab {v.Fahrt.BergAb} zu {v.Fahrt.Leute.Count}, {v.Ergebnis.Oben.Count} am Ziel"); });
        var uhr = System.Diagnostics.Stopwatch.StartNew(); for (int j = 1966; j <= bis; j += 3) { Weltprobe.Laufe(k, T(j, 1, 1)); var halb = k.Bestand.Lebende.Where(p => k.Ruhm.Stand(p.Nummer) == Karrierestand.Halbrente).ToArray(); int traum = halb.Count(p => k.Planung.Lebenstraum(p.Nummer) is { Nr: >= 166 and <= 172 }); Console.WriteLine($"  {j}: {halb.Length} in Halbrente, {traum} träumen vom Abenteuer, {fahrten} geplant, {geplatzt} geplatzt, {uhr.Elapsed.TotalSeconds:0} s"); }
        foreach (var x in l.TakeLast(40)) Console.WriteLine("  " + x);
    }
    private static object Fern(Karrierewelt k, string ziel, int[] l)
    {
        var a = k.Kern.Abenteuerregeln.Angabe(ziel); var t = k.Fern.GetType().Assembly.GetType("MountainMaster.Kern.Karriere.Fern.Fernfahrt")!; var x = System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(t); var los = T(1990, a.LosMonat, a.LosTag);
        foreach (var (n, w) in new (string, object)[] { ("Nr", 7), ("Karte", ""), ("Route", ""), ("Ziel", ziel), ("Leiter", l[0]), ("Leute", l), ("Ab", los), ("Bis", los.AddDays(900)), ("Koerper", new SortedDictionary<int, System.Text.Json.Nodes.JsonObject>()) }) t.GetProperty(n)!.SetValue(x, w); return x;
    }
}
