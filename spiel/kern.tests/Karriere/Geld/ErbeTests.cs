using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Karriere.Ruhm;
using MountainMaster.Tests.Karriere.Fix11;
using static MountainMaster.Tests.Karriere.Fix11.Innen;

namespace MountainMaster.Tests.Karriere.Geld;

/// <summary>Das Erbe (Auftraggeber, 01.01.2027): Es wird genau so viel verteilt, wie da war.</summary>
public static class ErbeTests
{
    private sealed class Ohr : Thema { public override string Kennung => "ohr"; public readonly List<Meldung> Was = new(); protected override void Verbinde() { Auf<Nachlass>(Was.Add); Auf<Geerbt>(Was.Add); } }
    private static (Karrierewelt K, Ohr O) Welt(long saat, bool spieler = false, int leute = 60) { var o = new Ohr(); var k = Weltprobe.Neu(leute, saat, WeiterspielenTests.MitFragen.Und(() => o), spieler); k.Weiter(3); return (k, o); }

    private static object Stand(Karrierewelt k, int wer) { var a = Feld<object>(k.Geld, "_geld"); return a.GetType().GetMethod("Finde")!.Invoke(a, new object[] { wer })!; }
    private static void Hat(Karrierewelt k, int wer, int geld) { var s = Stand(k, wer); Setze(s, "Stand", geld); Setze(s, "Seit", k.Heute); Setze(s, "Summe", 0); }
    private static System.Collections.IList Liste(Karrierewelt k, int wer, string name) => Feld<System.Collections.IList>(Stand(k, wer), name);
    private static int Wartet(Karrierewelt k, int von) => Feld<System.Collections.IList>(k.Geld, "_erbteile").Cast<object>().Where(t => Feld<int>(t, "Von") == von).Sum(t => Feld<int>(t, "Geld"));
    private static void Stirbt(Karrierewelt k, int wer, Todesart art = Todesart.Unfall) => k.Leute.Stirbt(wer, art);
    /// <summary>Zwei Kletterer ohne Anhang, ohne Schulden und ohne eigene Wohnung, der erste ist ein Mann, die zweite eine Frau.</summary>
    private static (int Er, int Sie) Zwei(Karrierewelt k)
    {
        var l = k.Bestand.Alle.Where(p => p.Art == Personenart.Kletterer && p.Lebt && p.Nummer != k.Spieler && k.Fahrten.Laufende(p.Nummer) is null && p.Kletterer.Land != "USSR").Take(2).ToArray(); int er = l[0].Nummer, sie = l[1].Nummer; (l[0].Kletterer.Frau, l[1].Kletterer.Frau) = (false, true);
        k.Allein(er, sie); foreach (int w in new[] { er, sie }) Sauber(k, w); k.Bestand[er].Kletterer.Geburtstag = k.Bestand[sie].Kletterer.Geburtstag = new DateOnly(1935, 5, 5); return (er, sie);
    }
    private static void Sauber(Karrierewelt k, int w) { var s = Stand(k, w); Liste(k, w, "Kredite").Clear(); Setze(s, "Eigen", 0); Setze(s, "RatenSeit", null); Hat(k, w, 1000); }
    private static Nachlass Von(Ohr o, int wer) { var n = o.Was.OfType<Nachlass>().Last(x => x.Wer == wer); Ist.Gleich(n.Da, n.Schulden + n.Leute + n.Wartet + n.Draussen + n.Verfallen, "es wird genau so viel verteilt, wie da war"); return n; }

    [Pruefung]
    public static void Die_Haelfte_an_den_Partner_die_Haelfte_an_die_Kinder_am_18_Geburtstag()
    {
        var (k, o) = Welt(4); var (er, sie) = Zwei(k); k.Paar(er, sie); k.Kind(sie); k.Weiter(400); k.Kind(sie); Sauber(k, er); Sauber(k, sie); Hat(k, er, 10_001); int vorher = k.Geld.Konto(sie); var geboren = k.Beziehungen.KinderVon(er); Ist.Gleich(2, geboren.Count, "zwei Kinder");
        Stirbt(k, er); var n = Von(o, er); Ist.Gleich(10_001, n.Da, "was da war"); Ist.Gleich(5001, n.Leute, "die Hälfte an sie"); Ist.Gleich(5000, n.Wartet, "die Hälfte für die Kinder"); Ist.Gleich(5001, k.Geld.Konto(sie) - vorher, "auf ihrem Konto"); Ist.Gleich(5000, Wartet(k, er), "aufgehoben");
        string s = Weltprobe.Stand(k); var g = Karrierewelt.Laden(k.Kern, System.Text.Json.Nodes.JsonNode.Parse(s)!.AsObject(), WeiterspielenTests.MitFragen.Und(() => new Ohr())); Ist.Gleich(5000, Wartet(g, er), "auch im Spielstand");
        g.BisZu(geboren[0].AddYears(18).AddDays(10)); Ist.Gleich(2500, Wartet(g, er), "das erste Kind ist 18 und hat seins"); g.BisZu(geboren[1].AddYears(18).AddDays(10)); Ist.Gleich(0, Wartet(g, er), "das zweite auch");
    }

    [Pruefung]
    public static void Nur_Partner_nur_Kinder_oder_niemand()
    {
        var (k, o) = Welt(5); var (er, sie) = Zwei(k); k.Paar(er, sie); Hat(k, er, 7000); int vorher = k.Geld.Konto(sie); Stirbt(k, er); Ist.Gleich(7000, Von(o, er).Leute, "alles an sie"); Ist.Gleich(7000, k.Geld.Konto(sie) - vorher, "auf dem Konto");
        (er, sie) = Zwei(k); Hat(k, er, 7000); Stirbt(k, er); Ist.Gleich(7000, Von(o, er).Verfallen, "niemand da");
        (er, sie) = Zwei(k); k.Paar(er, sie); k.Kind(sie); Stirbt(k, er); Sauber(k, sie); Hat(k, sie, 7000); Stirbt(k, sie); Ist.Gleich(7000, Von(o, sie).Wartet, "alles an das Kind");
    }

    [Pruefung]
    public static void Erst_die_Schulden_und_reicht_es_nicht_erbt_niemand()
    {
        var (k, o) = Welt(6); var (er, sie) = Zwei(k); k.Paar(er, sie); Hat(k, er, 5000); var liste = Liste(k, er, "Kredite"); var kredit = Activator.CreateInstance(liste.GetType().GetGenericArguments()[0])!; foreach (var (n, x) in new (string, object)[] { ("Betrag", 3000), ("Jahre", 5), ("Rate", 50), ("Seit", k.Heute) }) Setze(kredit, n, x); liste.Add(kredit);
        Stirbt(k, er); var a = Von(o, er); Ist.Wahr(a.Schulden is >= 2900 and <= 3100 && a.Leute == 5000 - a.Schulden, $"erst die Schulden, dann sie ({a})");
        (er, sie) = Zwei(k); k.Paar(er, sie); Hat(k, er, -400); int vorher = k.Geld.Konto(sie); Setze(Stand(k, er), "Eigen", 30_000); Stirbt(k, er); var b = Von(o, er); Ist.Gleich(0, b.Leute + b.Wartet + b.Draussen, "niemand erbt"); Ist.Gleich(vorher, k.Geld.Konto(sie), "auch keine Schulden"); Ist.Gleich(0, Feld<int>(Stand(k, sie), "Eigen"), "und kein Haus");
    }

    [Pruefung]
    public static void Das_Haus_an_den_Partner_und_wer_schon_eins_hat_bekommt_das_Geld()
    {
        var (k, o) = Welt(7); var (er, sie) = Zwei(k); k.Paar(er, sie); var s = Stand(k, er); Setze(s, "Eigen", 30_000); Setze(s, "Wohnung", Wohnung.Haus); Stirbt(k, er); Ist.Gleich(30_000, Feld<int>(Stand(k, sie), "Eigen"), "ihr gehört es"); Ist.Wahr(Feld<Wohnung>(Stand(k, sie), "Wohnung") == Wohnung.Haus && o.Was.OfType<Geerbt>().Any(x => x.Wer == sie && x.Wohnung), "sie wohnt darin");
        (er, sie) = Zwei(k); k.Paar(er, sie); Setze(Stand(k, er), "Eigen", 30_000); Setze(Stand(k, sie), "Eigen", 20_000); int vorher = k.Geld.Konto(sie); Stirbt(k, er); var n = Von(o, er); Ist.Wahr(n.Da > 1000 && n.Leute == n.Da && k.Geld.Konto(sie) - vorher == n.Da, $"verkauft und ausgezahlt ({n})"); Ist.Gleich(20_000, Feld<int>(Stand(k, sie), "Eigen"), "ihre eigene bleibt");
    }

    [Pruefung]
    public static void Der_Spieler_erfaehrt_was_er_erbt()
    {
        var (k, o) = Welt(8, true); int ich = k.Spieler; var (er, sie) = Zwei(k); k.Allein(ich); int mit = k.Bestand[ich].Kletterer.Frau ? er : sie; k.Paar(ich, mit); Sauber(k, ich); Hat(k, mit, 4000); int vorher = k.Geld.Konto(ich); Stirbt(k, mit);
        Ist.Gleich(4000, k.Geld.Konto(ich) - vorher, "auf seinem Konto"); var t = k.Beziehungen.Tagebuch.Single(z => z.Text.Schluessel.StartsWith("karriere_geld.er_erbe", StringComparison.Ordinal)); string satz = k.Kern.Texte.Hole(t.Text); Console.WriteLine("  " + satz); Ist.Wahr(satz.Contains(k.Bestand[mit].Name) && satz.Contains("000"), satz);
        Ist.Wahr(k.Geld.Buchungen(ich).Any(b => b.Was == nameof(Einnahme.Erbe) && b.Betrag == 4000), "und in den Buchungen");
    }

    [Pruefung]
    public static void Als_eigenes_Kind_kommt_das_Erbe_zum_Ersparten()
    {
        foreach (bool tot in new[] { true, false })
        {
            var (k, o) = Welt(3, true, 40); int alt = k.Spieler; k.Allein(alt); k.Verteiler.Melde(new KindGeboren(alt, 1)); var geboren = k.Heute.AddYears(-17); k.Bestand[alt].Kletterer.Geburtstag = geboren.AddYears(-22); var l = k.Leben(alt); Feld<List<int>>(l, "Kinder").Add(geboren.DayNumber);
            // Das Kind ist schon 17, damit die Prüfung nicht achtzehn Jahre Welt rechnet
            var da = Feld<System.Collections.IList>(k.Ruhm, "_kinder"); da[da.Count - 1] = Activator.CreateInstance(da[da.Count - 1]!.GetType(), 1, geboren.DayNumber, 0); Sauber(k, alt); Hat(k, alt, 8000);
            if (!tot) { while (!k.Ruhm.HoereAuf()) WeiterspielenTests.Laufe(k, 10); } else Stirbt(k, alt);
            if (tot) Ist.Gleich(8000, Von(o, alt).Wartet, "für das Kind aufgehoben"); var ziel = geboren.AddYears(18).AddDays(20); while (k.Heute < ziel) k.Weiter(30); if (tot) Ist.Gleich(8000, Wartet(k, alt), "wartet weiter, weil man mit ihm weiterspielen kann");
            var nach = k.Ruhm.Nachfolger.FirstOrDefault(); if (nach is null) { Console.WriteLine("  kein Nachfolger in dieser Welt"); Ist.Wahr(false, "das Kind ist spielbar"); return; }
            var w = Weiterspielen.MitKind(k.Kern, nach.Nummer); int ich = w.Spieler; if (tot) { Ist.Gleich(0, Wartet(w, alt), "ausgezahlt"); Ist.Wahr(w.Geld.Konto(ich) >= 8000, $"Erspartes und Erbe ({w.Geld.Konto(ich)})"); continue; }
            Ist.Wahr(w.Bestand.Lebt(alt), "der Elternteil lebt noch"); Sauber(w, alt); w.Allein(alt); Feld<List<int>>(w.Leben(alt), "Kinder").Add(w.Bestand[ich].Kletterer.Geburtstag.DayNumber); Hat(w, alt, 8000); int vorher = w.Geld.Konto(ich); Stirbt(w, alt, Todesart.Alter); Ist.Gleich(8000, w.Geld.Konto(ich) - vorher, "erst wenn er stirbt");
        }
    }

    [Pruefung]
    public static void Ueber_Jahrzehnte_geht_nichts_verloren()
    {
        var (k, o) = Welt(11, false, 150);
        // Erben gibt es unter Kletterern nur, wo zwei verheiratet sind oder zusammen wohnen (WM-BEHEBEN A). Damit das in zehn Jahren oft genug vorkommt, sind es am Anfang mehr Paare
        var frei = k.Bestand.Alle.Where(p => p.Art == Personenart.Kletterer && p.Lebt && p.Kletterer.Land != "USSR" && k.Fahrten.Laufende(p.Nummer) is null && k.Beziehungen.PartnerNummer(p.Nummer) == 0).ToArray(); foreach (var (m, f) in frei.Where(p => !p.Kletterer.Frau).Zip(frei.Where(p => p.Kletterer.Frau)).Take(25)) { k.Allein(m.Nummer, f.Nummer); k.Paar(m.Nummer, f.Nummer); }
        k.BisZu(new DateOnly(1973, 1, 1)); var alle = o.Was.OfType<Nachlass>().ToArray(); foreach (var n in alle) Ist.Gleich(n.Da, n.Schulden + n.Leute + n.Wartet + n.Draussen + n.Verfallen, "Nachlass von " + n.Wer);
        var erbt = o.Was.OfType<Geerbt>().ToArray(); Console.WriteLine($"  {alle.Length} Tote mit Nachlass, {erbt.Length} Erben, {alle.Count(n => n.Wartet > 0)} mal für Kinder aufgehoben, {alle.Count(n => n.Schulden > n.Da - 1 && n.Schulden > 0)} mal nur Schulden, mit Ausrüstung {erbt.Count(e => e.Sachen > 0)}"); Ist.Wahr(alle.Length > 0 && erbt.Length > 0, "es wird geerbt");
    }
}
