using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Platzhalter;
using MountainMaster.Kern.Karriere.Ruhm;
using MountainMaster.Kern.Seiten;
using MountainMaster.Tests.Karriere;
using MountainMaster.Tests.Karriere.Ruhm;
using static MountainMaster.Tests.SeitenTests;

namespace MountainMaster.Tests.Fix14;

/// <summary>Merkliste 59, Deutsch in der Sprachwahl und die Nacharbeit zu WM-SEITEN Teil D.</summary>
public static class Fix14NacharbeitTests
{
    private static string S(JsonNode? n) => n!.GetValue<string>();

    /// <summary>Ohne den Schalter gibt es kein Deutsch, auch nicht, wenn es noch in der Datei steht. Mit ihm ist es wieder da.</summary>
    [Pruefung]
    public static void Deutsch_steht_erst_mit_dem_Schalter_in_der_Sprachwahl()
    {
        string? vorher = Environment.GetEnvironmentVariable("MM_DEUTSCH"); string ordner = NeuerOrdner(); Directory.CreateDirectory(ordner);
        try
        {
            foreach (bool an in new[] { false, true })
            {
                Environment.SetEnvironmentVariable("MM_DEUTSCH", an ? "1" : null); File.WriteAllText(Path.Combine(ordner, Einstellungen.Dateiname), """{"sprache":"de","einheiten":"meter","anzeige":"fenster"}"""); using var s = new Spieler(ordner); Ist.Gleich(an ? "de" : "en", s.Kern.Texte.Sprache, "die Sprache beim Start");
                var z = s.Werte("einstellungen")["zeilen"]!.AsArray().Select(x => S(x!["id"])).ToArray(); Ist.Gleich(an, z.Contains("sprache"), "die Zeile Sprache"); Ist.Wahr(z.Contains("einheiten"), "die übrigen Zeilen stehen da");
            }
        }
        finally { Environment.SetEnvironmentVariable("MM_DEUTSCH", vorher); Directory.Delete(ordner, true); }
    }

    /// <summary>Merkliste 59: Ohne Buchvertrag, also im ganzen Prototyp, gibt es die Aufgabe nicht.</summary>
    [Pruefung]
    public static void Ohne_Vertrag_schreibt_keiner_an_einem_Buch()
    {
        using var t = Fix13BKnoepfeTests.Everest(5); Fix13BKnoepfeTests.Tage(t, 2); t.Klick("aendern", ("gruppe", t.Werte["gruppen"]!.AsArray()[0]!["nr"]!.DeepClone())); var l = t.Werte["im_lager"]!.AsArray().Select(z => S(z!["name"])).ToArray(); Console.WriteLine("       " + string.Join(" / ", l)); Ist.Wahr(l.Length > 3 && !l.Any(n => n.Contains("book", StringComparison.OrdinalIgnoreCase)), "kein Buch in der Liste");
    }

    /// <summary>Teil D: Der Hut ist ein Männerhut. Frauen bekommen ihn weder gewürfelt noch gewählt.</summary>
    [Pruefung]
    public static void Keine_Frau_traegt_den_Hut()
    {
        var kern = new Spielkern(Ort.Wurzel(), 1); kern.Starte(); var typ = typeof(Spielkern).Assembly.GetType("MountainMaster.Kern.Seiten.Spiel.Kopfangaben")!; object zeichner = Activator.CreateInstance(typ, true)!; var kopf = typ.GetMethod("Kopf")!; int hut = 0;
        foreach (bool frau in new[] { false, true }) for (int i = 0; kern.Anlage.GibtGesicht("europa", frau, i); i++)
        {
            var k = new Kletterer { Vorname = "K", Nachname = "K", Frau = frau, Geburtstag = new DateOnly(1935, 1, 1), Namensliste = "DEUTSCH", Zahl = kern.Anlage.Gesicht("europa", frau, i).Zahl, Wahl = i < 20 ? new AussehenWahl { Gesicht = i, Kopf = "hut", Haarfarbe = kern.Anlage.WuerfleAussehen(new Zufall(i), "DEUTSCH", frau, 1963).Haarfarbe } : null };
            var o = ((JsonObject)kopf.Invoke(zeichner, new object[] { kern.Bild(k, new DateOnly(1965, 7, 1)), Zustandsfarbe.Gruen })!)["angaben"]!.AsObject(); if ((string?)o["kopfbedeckung"] != "hut") continue; hut++; Ist.Wahr(!frau, "eine Frau mit Hut");
        }
        Ist.Wahr(hut >= 15, $"Männer tragen ihn weiter: {hut}");
    }

    /// <summary>Teil D: Der Monat in einer Einladung wechselt mit der Sprache.</summary>
    [Pruefung]
    public static void Der_Monat_in_einer_Nachricht_wechselt_mit_der_Sprache()
    {
        var t = KletterHilfe.Neu(1).Texte; var m = TextRef.Von("karriere_expeditionen.frage_art", ("ziel", "K2"), ("monat", Ruhmtexte.Schluessel("karriere_planung.monat_5")), ("jahr", "1963")); t.WaehleSprache("en"); string en = t.Hole(m); t.WaehleSprache("de"); string de = t.Hole(m); Console.WriteLine($"       {en} / {de}");
        Ist.Wahr(en.Contains("May", StringComparison.Ordinal) && !en.Contains('@'), en); Ist.Wahr(de.Contains("Mai", StringComparison.Ordinal) && !de.Contains('@'), de);
        foreach (string datei in new[] { "Planung/PlanungSpieler.cs", "Expeditionen/Expeditionsthema.cs" }) Ist.Wahr(!File.ReadAllText(Path.Combine(Ort.Wurzel(), "spiel/kern/Karriere", datei)).Contains("T(Planungstexte.Monat(", StringComparison.Ordinal), datei + " legt keinen fertigen Monat ab");
    }

    /// <summary>Teil D: Von einem Berg steht im Monat höchstens eine gewöhnliche Tour in der Zeitung, und die Überschrift passt zum Satz.</summary>
    [Pruefung]
    public static void Ein_Berg_fuellt_die_Zeitung_nicht_allein()
    {
        var p = Ruhmprobe.Neu(spieler: true); var k = p.K; var l = p.Leute(8); foreach (int w in l) p.Mag[(k.Spieler, w)] = 60; for (int i = 0; i < 8; i += 2) p.Tour(Ruhmprobe.Eiger, Ruhmprobe.Heckmair, l[i..(i + 2)], Ruhmprobe.Oben()); Weltprobe.Laufe(k, new DateOnly(1963, 4, 2));
        var mal = p.R.Zeitung.SelectMany(a => a.Meldungen.Where(m => m.Ziel == Ruhmprobe.Eiger && m.Text.Schluessel is "karriere_ruhm.news_tour" or "karriere_ruhm.news_schnellste").GroupBy(m => m.Text.Schluessel).Select(g => g.Count())).ToArray(); Console.WriteLine("       " + string.Join(", ", mal)); Ist.Wahr(mal.Length > 0 && mal.All(n => n == 1), "je Monat eine");
        var typ = typeof(Spielkern).Assembly.GetTypes().Single(x => x.Name == "ZeitungSeite"); var art = typ.GetMethod("Kopfart", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!;
        foreach (var (satz, soll) in new[] { ("schnellste", "zeit"), ("hoechsterpunkt", "hoeher"), ("aeltester", "alter"), ("liste_x", "liste"), ("erste", "rekord") }) Ist.Gleich(soll, (string)art.Invoke(null, new object[] { new Zeitungsmeldung(new DateOnly(1963, 5, 1), Newsart.Rekord, TextRef.Von("karriere_ruhm.news_" + satz), "", Array.Empty<int>(), true) })!, satz);
    }
}
