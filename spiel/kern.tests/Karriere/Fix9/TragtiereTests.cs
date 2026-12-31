using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Abenteuer;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Leiten;
using MountainMaster.Tests.Leiten;

namespace MountainMaster.Tests.Karriere.Fix9;

/// <summary>FIX-9, Punkt 8: Yaks, Maultiere, Pferde und Kamele (P349).</summary>
public static class TragtiereTests
{
    private static void Gleich<T>(T soll, T ist, string text = "wie im Konzept") => Ist.Gleich(soll, ist, text);

    [Pruefung]
    public static void Je_Basislager_steht_welches_Tier_es_gibt()
    {
        using var k = KletterHilfe.Neu(1); var l = k.Daten!["anmarsch"].GetProperty("basislager").EnumerateArray().ToDictionary(b => b.GetProperty("basislager").GetString()!, b => b); foreach (var b in l.Values) Ist.Wahr(b.GetProperty("tier").GetProperty("herkunft").GetString()!.Length > 0, "mit Herkunft");
        foreach (var (name, art) in new[] { ("Everest Süd", Tragtier.Yak), ("K2 Nord", Tragtier.Kamel), ("K2", Tragtier.Keins) }) Gleich(art, Marschregeln.Tier(l[name]), name);
        foreach (var b in l.Values) if (Marschregeln.Tier(b) != Tragtier.Keins) Ist.Wahr(!b.GetProperty("tier").GetProperty("hinweis").GetString()!.Contains("letscher", StringComparison.Ordinal), "nie über Gletscher");
        Console.WriteLine("       " + string.Join(", ", l.Values.GroupBy(Marschregeln.Tier).OrderBy(g => g.Key).Select(g => $"{g.Count()} {g.Key}")));
    }

    /// <summary>Das Beispiel aus dem Konzept: 90 kg für 14 M statt 21 M.</summary>
    [Pruefung]
    public static void Der_Leiter_mietet_was_am_wenigsten_kostet()
    {
        var r = MarschProbe.Regeln.Value; var ohne = r.Kolonne(90, Tragtier.Keins); var yak = r.Kolonne(90, Tragtier.Yak); Gleich(new Kolonne(Tragtier.Keins, 0, 3, 21, 90), ohne); Gleich(new Kolonne(Tragtier.Yak, 1, 1, 14, 90), yak); Ist.Wahr(Math.Abs(r.KostenMal(Tragtier.Yak) - 2 / 3.0) < 1e-9, "ein Drittel gespart");
        var gross = r.Kolonne(1500, Tragtier.Yak); Gleich(50, r.Kolonne(1500, Tragtier.Keins).Traeger); Ist.Wahr(gross.Traeger < 20 && r.Streik(gross.Traeger, false, 5) == 0 && r.Streik(50, false, 5) > 0, "so wenige Träger streiken nicht"); var kamel = r.Kolonne(360, Tragtier.Kamel); Gleich((2, 2, 44.0), (kamel.Tiere, kamel.Traeger, kamel.AmTag));
        for (int kg = 1; kg < 2000; kg += 37) foreach (var a in Enum.GetValues<Tragtier>()) for (int n = 0; n < 4; n++) { var x = r.Kolonne(kg, a, n == 3 ? null : n * 5); Ist.Wahr(x.TragenKg >= kg && x.Traeger >= x.Tiere, "alles kommt mit, und jedes Tier hat seinen Träger"); }
        Gleich(Tragtier.Maultier, r.Auf(Tragtier.Yak, 2500)); Gleich(Tragtier.Yak, r.Auf(Tragtier.Yak, 3000));
        var weg = r.Weg("Everest Süd", 1963)!; Gleich(Tragtier.Yak, weg.Tier); Gleich(Tragtier.Keins, r.Weg("K2", 1963)!.Tier);
    }

    [Pruefung("test")]
    public static void Tiere_nehmen_immer_den_Umweg_und_tragen_Kranke()
    {
        int kaputt = 0, gefragt = 0, reiten = 0, gespeichert = 0;
        for (int i = 0; i < 16; i++)
        {
            using var k = MarschTests.Am(i + 1); var weg = k.Marschregeln.Weg("Everest Süd", 1963)!; var l = MarschTests.Leute(k, 6, spieler: 0, koennen: 4); var ko = k.Marschregeln.Kolonne(600, weg.Tier); var m = k.BeginneAnmarsch(weg, l, l[0].Nummer, new DateOnly(1963, 7, 1), ko.Traeger, 6 * 60, tiere: ko.Tiere); int n = 0; Gleich(Tragtier.Maultier, m.Tier, "unten gehen Maultiere");
            while (!m.Angekommen && n++ < 300) if (m.Frage is { } f) { if (f.Was == Marschereignis.WegKaputt) gefragt++; k.BeantworteMarschfrage(f.Wahlen.Contains(Marschwahl.ZumArzt) ? Marschwahl.ZumArzt : f.Wahlen[0]); } else { if (m.TagNr == 6 && i % 3 == 0) k.Koerperregeln.Verletze(l[3].Koerper, Zustandsart.Beinbruch, Stufe.Schwer); if (i < 2 && m.TagNr == 9) { MarschTests.Gleich_weiter(k, i); gespeichert++; } k.MarschTag(); }
            Ist.Wahr(m.Angekommen && m.Tiere <= m.Traeger && m.Lohn > 0, "sie kommen an"); if (m.Tiere > 0) Gleich(Tragtier.Yak, m.Tier, "oben sind es Yaks"); kaputt += m.Meldungen.Count(x => x.Was == Marschereignis.WegKaputt); reiten += m.Meldungen.Count(x => x.Was == Marschereignis.AufTier);
        }
        Console.WriteLine($"       16 Anmärsche in der Regenzeit: {kaputt} mal war der Weg weg, {gefragt} mal gefragt, {reiten} Kranke sind zurückgeritten"); Ist.Wahr(kaputt > 0 && gefragt == 0 && reiten > 0 && gespeichert >= 2, "Umweg ohne Frage, Kranke reiten, gespeichert und geladen");
    }

    [Pruefung]
    public static void Auf_dem_Rueckmarsch_ersetzt_ein_Tier_sechs_Traeger()
    {
        using var k = KletterHilfe.Neu(1); var l = k.Leiterregeln; var r = k.Marschregeln; var alt = l.Rueckmarsch(10, 0, 2); var neu = l.Rueckmarsch(10, 0, 2, 0, 0, false, r, Tragtier.Yak); Gleich(12, alt.Traeger, "sechs je Verletztem"); Gleich((2, 2), (neu.Traeger, neu.Tiere)); Gleich(alt.Gehtage, neu.Gehtage, "nicht schneller");
        foreach (double kg in new[] { 0.0, 90, 700 }) for (int g = 0; g < 3; g++) { var a = l.Rueckmarsch(10, kg, g, 1, 5, true); var b = l.Rueckmarsch(10, kg, g, 1, 5, true, null, Tragtier.Yak); Gleich(a, (b.Traeger, b.Wartetage, b.Gehtage), "ohne Tiere wie vorher"); }
    }

    /// <summary>Hier merkt es der Spieler: auf der Packseite.</summary>
    [Pruefung]
    public static void Auf_der_Packseite_stehen_sie_mit_Bild_und_Namen()
    {
        if (Ort.Karte("massiv_01_everest") is null) throw new PruefungFaelltAus("die Karte vom Everest ist hier nicht da"); using var s = new SeitenTests.Spieler(); s.Sende("start", "neue_tour"); s.Sende("gegend", "nehmen", new() { ["gegend"] = "massiv_01_everest", ["berg"] = "" }); JsonArray Tiere() => s.Werte("packliste")["tragtiere"]!.AsArray(); int mit = 0;
        for (int i = 0; i < 6; i++) { if (Tiere() is { Count: 1 }) mit++; s.Sende("ziel", "zeile_aendern", new() { ["zeile"] = "stil", ["richtung"] = 1 }); } Ist.Wahr(mit > 0, "mit Basislager gibt es sie"); Ist.Wahr(mit < 6, "ohne Basislager nicht"); while (Tiere().Count == 0) s.Sende("ziel", "zeile_aendern", new() { ["zeile"] = "stil", ["richtung"] = 1 });
        var x = Tiere()[0]!; Gleich("yak", x["art"]!.GetValue<string>()); Ist.Wahr(x["kosten"] is null, "bei einer einzelnen Tour kostet nichts"); string html = File.ReadAllText(Path.Combine(Ort.Wurzel(), "spiel", "oberflaeche", "index.html")); foreach (var a in Enum.GetValues<Tragtier>()) if (a != Tragtier.Keins) Ist.Wahr(html.Contains($"id=\"z-{Marschregeln.Kennung(a)}\"", StringComparison.Ordinal), "ein Bild für " + a);
        string vorher = x["name"]!.GetValue<string>(), traeger = x["traeger"]!.GetValue<string>(); Console.WriteLine($"       {vorher}, {traeger}"); var y = s.Sende("packliste", "tragtiere_aendern", new() { ["richtung"] = -1 })["tragtiere"]![0]!; Ist.Wahr(y["name"]!.GetValue<string>() != vorher && y["traeger"]!.GetValue<string>() != traeger, "ein Tier weniger, mehr Träger");
        var z = s.Sende("packliste", "neu_packen")["tragtiere"]![0]!; Gleich(vorher, z["name"]!.GetValue<string>(), "neu gepackt gilt wieder der Vorschlag");
    }

    [Pruefung]
    public static void In_der_Karriere_kosten_Kamele_und_bringen_die_Haelfte_zurueck()
    {
        var (k, _) = Probe9.Neu(40, 3, false, "geld"); var a = k.Kern.Abenteuerregeln.Alle.First(x => x.Art == Abenteuerart.Wueste); var wer = Probe9.Freie(k, 4); Probe9.Stark(k, wer); foreach (int w in wer) { k.Geld.Bekomme(w, 200000, Einnahme.Sonstiges); } var vorher = wer.ToDictionary(w => w, k.Geld.Konto);
        var t = k.Kern.BeginneAbenteuer(a.Ziel, Abenteuerregeln.Los(a, 1970), wer.Select(w => k.Kern.AbenteuerMitglied(w, false)).ToArray(), saat: 5); int n = t.Gruppen.Sum(g => g.Kamele); Ist.Wahr(n > 0, "sie nehmen Kamele"); var nachher = wer.ToDictionary(w => w, k.Geld.Konto); foreach (int w in wer) Gleich((int)Math.Ceiling(n * 1000.0 / wer.Length), vorher[w] - nachher[w], "der Kaufpreis geteilt");
        while (!t.Fertig) t.Tag(); int uebrig = t.Gruppen.Where(g => g.Stand is Abenteuerstand.AmZiel or Abenteuerstand.Aufgegeben).Sum(g => g.Kamele), leben = t.Gruppen.SelectMany(g => g.Lebende).Count(); k.Kern.BeendeAbenteuer(); int zurueck = wer.Sum(w => k.Geld.Konto(w) - nachher[w]); Console.WriteLine($"       {n} Kamele gekauft, {uebrig} leben noch, {zurueck:N0} M zurück"); Ist.Wahr(leben > 0 && uebrig > 0, "sie bringen welche heim"); Ist.Wahr(Math.Abs(zurueck - uebrig * 500) <= leben, "für jedes die Hälfte");
    }

    [Pruefung]
    public static void Expeditionen_der_Welt_zahlen_mit_Yaks_ein_Drittel_weniger()
    {
        var (k, _) = Probe9.Neu(20, 1, false, "geld"); int mit = 0, ohne = 0;
        foreach (var b in k.Regeln.Berge.Alle.Where(b => b.Hoehe >= 7000)) { var tier = k.Zeit.Anmarsch(b.Id, 1970).Tier; var p = k.Geld.Kosten(k.Bestand.Lebende.First().Nummer, b.Id, Fahrtart.Expedition, 6, new DateOnly(1970, 4, 1), 60).Posten.First(x => x.Was == Zahlgrund.Traeger).Betrag; if (tier == Tragtier.Yak) { mit++; Ist.Wahr(p is 2000 or 4000, $"{b.Name}: {p} M statt 3.000"); } else if (tier == Tragtier.Keins) { ohne++; Ist.Wahr(p is 3000 or 6000, b.Name + " wie vorher"); } }
        Console.WriteLine($"       {mit} Siebentausender mit Yaks, {ohne} ohne Tiere"); Ist.Wahr(mit > 0 && ohne > 0, "beides kommt vor");
    }
}
