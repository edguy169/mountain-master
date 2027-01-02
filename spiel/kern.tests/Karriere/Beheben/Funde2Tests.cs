using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Seiten.Karriere;
using MountainMaster.Tests.Karriere.Fix11;
using static MountainMaster.Tests.Karriere.Fix11.Innen;

namespace MountainMaster.Tests.Karriere.Beheben;

/// <summary>WM-FUNDE Teil 2: Geld, Beruf, Familie, Erstellung. Die Nummern sind die aus BERICHT_REDWM_1 (S), _5 (V), _9 (O) und _K2 (K).</summary>
public static class Funde2Tests
{
    private static LeuteseitenTests.Klicker Auf(Karrierewelt k, string seite) { var s = new LeuteseitenTests.Klicker(k.Kern); s.Oeffne(seite); return s; }
    private static IEnumerable<JsonNode> Bloecke(LeuteseitenTests.Klicker s) => s.Werte["bloecke"]!.AsArray().Select(b => b!);
    private static IEnumerable<JsonNode> Alle(LeuteseitenTests.Klicker s) => Bloecke(s).SelectMany(b => b["zeilen"]!.AsArray().Select(z => z!));
    private static void Druecke(LeuteseitenTests.Klicker s, string id) => s.Tu("knopf", new() { ["id"] = id });
    private const string Eiger = "OBJ_ALPS_BERNESE_ALPS_EIGER", Matterhorn = "OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_MATTERHORN", MontBlanc = "OBJ_ALPS_MONT_BLANC_MASSIF_MONT_BLANC";

    [Pruefung]
    public static void F3_der_Kaufknopf_nennt_genau_was_abgebucht_wird()
    {
        var k = Griffe.Welt(31); int ich = k.Spieler; k.Allein(ich);
        var ziele = new[] { Eiger, Matterhorn, MontBlanc };
        var teile = k.Geld.Braucht(ich, Matterhorn, "", Fahrtart.Expedition).ToArray(); Ist.Wahr(teile.Length > 3, "es wird einiges gebraucht");
        foreach (int geld in new[] { 0, 40, 300, 900, 100_000 })
            foreach (string ziel in ziele)
            {
                k.Sauber(ich, geld); Feld<System.Collections.IList>(k.Geldstand(ich), "Sachen").Clear();
                var zettel = k.Geld.Einkaufszettel(ich, teile, ziel); Ist.Wahr(zettel.Summe <= geld, "nie mehr als da ist");
                k.Verteiler.Schritt(() => k.Geld.KaufeFehlendes(ich, teile, ziel));
                Ist.Gleich(zettel.Summe, geld - k.Geld.Konto(ich), $"abgebucht ist der genannte Preis ({geld} M, {ziel})");
                var nochmal = k.Geld.Einkaufszettel(ich, teile, ziel); int vorher = k.Geld.Konto(ich); k.Verteiler.Schritt(() => k.Geld.KaufeFehlendes(ich, teile, ziel)); Ist.Gleich(nochmal.Summe, vorher - k.Geld.Konto(ich), "auch beim zweiten Mal");
            }
    }

    [Pruefung]
    public static void F8_auf_der_Fahrtseite_steht_der_Preis_der_Route()
    {
        foreach (int geld in new[] { 100_000, 300, 0 })
        {
            var k = Griffe.Welt(32); int ich = k.Spieler; k.Allein(ich); k.Sauber(ich, 50_000); var f = k.Fahrt(Eiger, 60, 6, Fahrtart.Tour, ich, ich);
            k.Sauber(ich, geld); Feld<System.Collections.IList>(k.Geldstand(ich), "Sachen").Clear(); 
            var s = Auf(k, Karriereseitennamen.Vorhaben); s.Tu("fahrt", new() { ["nr"] = f.Nr }); s.Oeffne(Karriereseitennamen.Fahrt); var zeile = Alle(s).First(z => z.ToJsonString().Contains("\"kaufen\"")); var knopf = zeile["knoepfe"]!.AsArray().Select(x => x!).First(x => (string)x["id"]! == "kaufen");
            int genannt = int.Parse(Regex.Replace(Regex.Match((string)knopf["text"]!, "[0-9][0-9.,]*").Value, "[.,]", ""));
            int vorher = k.Geld.Konto(ich); bool zu = ((string?)knopf["grund"] ?? "").Length > 0;
            if (zu) { Ist.Wahr(genannt > geld, "gesperrt nur, wenn es nicht reicht"); continue; }
            Druecke(s, "kaufen"); Ist.Gleich(genannt, vorher - k.Geld.Konto(ich), $"bei {geld} M zahlt er, was auf dem Knopf steht");
        }
    }

    [Pruefung]
    public static void V2_beim_Berufswechsel_geht_kein_Lohn_verloren()
    {
        foreach (int tag in new[] { 2, 16, 30 })
        {
            var (k, ich) = Angestellt(33);
            k.Weiter_bis(new DateOnly(1963, 6, 1)); Ist.Wahr(k.Heute.Day == 1 && k.Heute.Month == 6, "Anfang Juni");
            k.Weiter_bis(new DateOnly(1963, 6, tag)); int alt = k.Geld.Lohn(ich);
            k.Verteiler.Schritt(() => k.Geld.Kuendige(ich)); k.Weiter_bis(new DateOnly(1963, 7, 1));
            var lohn = k.Geld.Buchungen(ich).Last(b => b.Was == nameof(Einnahme.Lohn));
            double soll = alt * (tag - 1) / 30.0; Ist.Wahr(Math.Abs(lohn.Betrag - soll) <= 1, $"gekündigt am {tag}. Juni, Lohn {lohn.Betrag} statt {soll:0}");
        }
    }
    [Pruefung]
    public static void V3_wer_sich_immer_wieder_erholt_zahlt_nur_einen_Einsatz()
    {
        using var l = MountainMaster.Tests.Notfall.NotfalltourTests.Eiger(5, 2); var g = l.Gruppe; int wer = g.Leute[0].Nummer; int vorher = l.Kern.Einsaetze.Count;
        void Ruf(int retter) { var n = new MountainMaster.Kern.Notfall.Notlage { Wer = wer, Seit = g.Jetzt }; Setze(n, "Einsatz", true); typeof(MountainMaster.Kern.Notfall.Notlage).GetProperty("Retter")!.SetValue(n, retter); Rufe(l.Tour, "Bezahle", g, n, true); }
        Ruf(0); Ruf(0); Ruf(0); Ist.Gleich(1, l.Kern.Einsaetze.Count - vorher, "dreimal gerufen und jedes Mal selbst wieder auf den Beinen, das ist ein Einsatz");
        Ruf(6); Ist.Gleich(2, l.Kern.Einsaetze.Count - vorher, "kommt dann wirklich jemand, kostet das");
    }

    [Pruefung]
    public static void F12_die_Frage_nach_der_Stelle_nennt_Arbeit_und_Lohn()
    {
        var (k, ich) = Angestellt(34); var g = (Geldthema)k.Geld; string was = (string)Rufe(g, "WelcheStelle", Berufe.Bergfuehrer)!;
        string satz = k.Kern.Texte.Hole(TextRef.Von("karriere_geld.frage_stelle_neu", ("was", was)));
        Ist.Wahr(satz.Contains(k.Geld.LohnAls(ich, Berufe.Bergfuehrer).ToString()) && !satz.Contains('{') && !satz.Contains('@'), "Arbeit und Lohn stehen da: " + satz);
        string lernen = k.Kern.Texte.Hole(TextRef.Von("karriere_geld.frage_stelle_neu", ("was", (string)Rufe(g, "WelcheStelle", Berufe.Ingenieur)!))); Ist.Wahr(!lernen.Contains('{') && lernen.Length > 10, lernen);
    }

    [Pruefung]
    public static void O15_ein_winziger_Kredit_kostet_nicht_ein_Mehrfaches()
    {
        var k = Griffe.Welt(35); var g = (Geldthema)k.Geld; var r = Innen.Feld<object>(g, "R");
        foreach (int betrag in new[] { 1, 9, 100, 12345 })
        {
            int monate = k.Geld.Kreditmonate(betrag, 3), summe = Enumerable.Range(1, 36).Sum(m => (int)Rufe(r, "Faellig", betrag, 3, m)!);
            Ist.Wahr(summe >= betrag && summe <= betrag * 1.2 + 2 && monate <= 36, $"{betrag} M geliehen, {summe} M bezahlt in {monate} Monaten");
        }
    }

    /// <summary>Jemand mit Bürostelle, in einem Land, wo der Staat nicht zahlt.</summary>
    private static (Karrierewelt K, int Ich) Angestellt(long saat)
    {
        for (long x = saat; ; x += 50) { var k = Griffe.Welt(x); int ich = k.Spieler; k.Allein(ich); k.Sauber(ich, 60_000); ((Geldthema)k.Geld).BeginneMit(ich, Berufe.Buero, 60_000); if (k.Geld.Beruf(ich) == Berufe.Buero) return (k, ich); }
    }
    private static void Weiter_bis(this Karrierewelt k, DateOnly tag)
    {
        for (int i = 0; i < 2000 && k.Heute < tag; i++) { foreach (var q in k.Fragen.Offen.ToArray()) k.Verteiler.Schritt(() => k.Fragen.Beantworte(q.Nr, q.OhneAntwort)); k.Weiter(1); }
    }
}
