using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Leute;
using MountainMaster.Kern.Karriere.Ruhm;
using MountainMaster.Kern.Seiten;
using MountainMaster.Tests.Karriere.Fix11;
using MountainMaster.Tests.Seiten;
using static MountainMaster.Tests.Karriere.Beheben.LueckenBTests;

namespace MountainMaster.Tests.Karriere.Beheben;

/// <summary>WM-NACHFIX, Zeile S4c: Abenteuer, Kindheit und Texte in Anzeigen. Die Nummern sind die der Nachkontrollen 5B, 5E und 5I.</summary>
public static class NachfixS4cTests
{
    [Pruefung]
    public static void I_N22_Ein_Kind_bekommt_keine_Tabletten()
    {
        int gesehen = 0, medizin = 0; using var g = new GanzeKindheit(1, true, null, "en") { Nur = "11" };
        g.Gesehen = x => { if (x.Kern.Bergtour is not { Fertig: false } t) return; gesehen++; if (t.Tablettenvorrat > 0) medizin++; Ist.Wahr(!t.KannTablette && !t.NimmTablette(Tablette.Schmerz) && !x.Kern.NimmTablette(Tablette.Aufputsch), "im Kern geht es nicht"); if (x.Werte["tabletten"] is JsonArray a) Ist.Gleich(0, a.Count, "kein Knopf"); };
        g.Spiele("Französische Alpen", bis: "wochenplan"); Console.WriteLine($"       {gesehen} mal nachgesehen, {medizin} mal mit Medizin im Gepäck"); Ist.Wahr(gesehen > 0, "eine Tour mit 11");
        // In der Karriere danach gilt es wieder
        var kern = KletterHilfe.Neu(7); Karrierestart.Welt(kern); Ist.Wahr(!kern.InDerKindheit(), "in der Karriere darf er");
    }

    [Pruefung]
    public static void B_N5_Erstbegeher_ohne_Tag_und_ohne_deutsche_Saetze()
    {
        foreach (var (roh, de, en) in new[]
        {
            ("Hermann Buhl, 3. Juli 1953", "Hermann Buhl", "Hermann Buhl"), ("Edward Whymper (Leiter), Michel Croz", "Edward Whymper, Michel Croz", "Edward Whymper, Michel Croz"), ("Anderl Heckmair und Ludwig Vörg am 24. Juli", "Anderl Heckmair und Ludwig Vörg", "Anderl Heckmair and Ludwig Vörg"),
            ("Achille Compagnoni, Lino Lacedelli; Leiter Ardito Desio", "Achille Compagnoni, Lino Lacedelli", "Achille Compagnoni, Lino Lacedelli"), ("unbekannt, vor 1900", "", ""), ("Japanische Expedition unter Iwao Otsuka", "Japanische Expedition unter Iwao Otsuka", "expedition led by Iwao Otsuka"), ("Hans Ertl mit zwei Trägern", "Hans Ertl mit zwei Trägern", "Hans Ertl with two porters"),
        }) { Ist.Gleich(de, Erstbegeher.Namen(roh, false), roh); Ist.Gleich(en, Erstbegeher.Namen(roh, true), roh + " englisch"); }
        var alle = Dateien().SelectMany(Namen).Distinct().ToArray(); var ziffer = new System.Text.RegularExpressions.Regex(@"\d"); int leer = alle.Count(n => Erstbegeher.Namen(n, true).Length == 0); var mit = alle.Where(n => ziffer.IsMatch(Erstbegeher.Namen(n, false))).ToArray();
        Console.WriteLine($"       {alle.Length} verschiedene, auf Englisch nur das Jahr bei {leer}, mit Ziffern {mit.Length}"); if (Environment.GetEnvironmentVariable("WM_LISTE") is { } wohin) File.WriteAllLines(wohin, alle.Select(n => Erstbegeher.Namen(n, false) + " | " + Erstbegeher.Namen(n, true) + " | " + n.Replace('\n', ' ')));
        Ist.Gleich(0, mit.Length, string.Join("; ", mit.Take(5)));
    }
    private static IEnumerable<string> Dateien() => Directory.GetFiles(Path.Combine(Ort.Wurzel(), "recherche"), "OBJ_*.json", SearchOption.AllDirectories).Concat(new[] { Path.Combine(Ort.Wurzel(), "massive"), Environment.GetEnvironmentVariable("MM_KARTEN") ?? Path.Combine(Ort.Wurzel(), "..", "mountain-master-maps") }.Where(Directory.Exists).SelectMany(o => Directory.GetFiles(o, "routen.json", SearchOption.AllDirectories)));
    private static IEnumerable<string> Namen(string datei) => Suche(JsonNode.Parse(File.ReadAllText(datei)));
    private static IEnumerable<string> Suche(JsonNode? n) { if (n is JsonObject o) foreach (var (k, v) in o) { if (k == "erstbegeher" && v is JsonValue w && w.TryGetValue(out string? s)) yield return s; else foreach (var x in Suche(v)) yield return x; } else if (n is JsonArray a) foreach (var y in a) foreach (var x in Suche(y)) yield return x; }

    [Pruefung]
    public static void I_N12_Vor_der_Route_steht_der_Artikel()
    {
        foreach (var (name, en, soll) in new[] { ("Vaudrin-Route", false, "die Vaudrin-Route"), ("Vaudrin Route", true, "the Vaudrin Route"), ("Hörnligrat", false, "den Hörnligrat"), ("Hörnli Ridge", true, "the Hörnli Ridge"), ("Nordwand", false, "die Nordwand"), ("Marco-e-Rosa-Couloir", false, "das Marco-e-Rosa-Couloir"), ("The Nose", true, "The Nose"), ("Astroman", true, "Astroman"), ("Normalweg von Süden", false, "den Normalweg von Süden"), ("South Ridge from the saddle", true, "the South Ridge from the saddle") }) Ist.Gleich(soll, Routenartikel.Mit(name, en), name);
    }

    [Pruefung]
    public static void I_N17_N29_Gegenden_in_der_Sprache_des_Spielers()
    {
        var kern = KletterHilfe.Neu(7); var k = Karrierestart.Welt(kern).K; string Name(Berginfo b) { string g = Ruhmtexte.Gebiet(kern.Texte, b); return g.StartsWith('@') ? kern.Texte.Hole(g[1..]) : g; } var eine = k.Regeln.Berge.Alle.GroupBy(b => b.Gebiet).Select(g => g.First()).ToArray();
        kern.Texte.WaehleSprache("en"); var falsch = eine.Select(Name).Where(n => System.Text.RegularExpressions.Regex.IsMatch(n, @"\b(?:mit|und|bei|der|Alpen|Übrige|Hohe Tatra|Durchquerung)\b|[Gg]ebirge\b") && n != "Totes Gebirge").ToArray(); Ist.Gleich(0, falsch.Length, "deutsch im Englischen: " + string.Join("; ", falsch));
        kern.Texte.WaehleSprache("de"); falsch = eine.Select(Name).Where(n => System.Text.RegularExpressions.Regex.IsMatch(n, @"\b(?:with|and|Alps|Traverses|Massif|Southern (?!Wash)|Western|Islands?)\b")).ToArray(); Console.WriteLine("       " + string.Join("; ", falsch)); Ist.Wahr(falsch.All(n => n is "Scafell Massif" or "Snowdon Massif"), "englisch im Deutschen: " + string.Join("; ", falsch));
        Ist.Gleich("Kaisergebirge", Ortsnamen.Jetzt(kern, "SUB_EUROPE__ALPS__KAISER_MOUNTAINS"), "Kaiser"); Ist.Gleich("Wetterstein", Ortsnamen.Jetzt(kern, "SUB_EUROPE__ALPS__WETTERSTEIN_MOUNTAINS"), "Wetterstein"); Ist.Gleich("Mount Kenia", Ortsnamen.Jetzt(kern, "SUB_AFRICA__MOUNT_KENYA_MASSIF__MOUNT_KENYA"), "Kenia");
    }

    [Pruefung]
    public static void I_N16_Ein_graues_Ziel_sagt_warum()
    {
        var k = Karrierestart.Welt(KletterHilfe.Neu(7), geld: 200000).K; var l = k.Planung.AlleTraeume(k.Spieler); var zu = l.Where(z => !z.Geht).ToArray(); Ist.Wahr(l.Where(z => z.Geht).All(z => z.Grund.Length == 0), "was geht, hat keinen Grund"); Ist.Wahr(zu.All(z => k.Kern.Texte.Gibt(z.Grund)), "jeder Grund hat einen Satz: " + string.Join(", ", zu.Select(z => z.Grund).Where(g => !k.Kern.Texte.Gibt(g)).Distinct()));
        foreach (var g in zu.GroupBy(z => z.Grund)) Console.WriteLine($"       {g.Count(),3} {k.Kern.Texte.Hole(g.Key)}  ({string.Join(", ", g.Take(12).Select(z => z.Ziel.Nr))})"); Ist.Wahr(zu.Count(z => z.Grund == "karriere_vorhaben.traum_geht_nicht") * 10 <= l.Count, "fast jedes sagt es genau");
    }

    [Pruefung]
    public static void E_N9_Der_Zahltag_liegt_nie_in_der_Vergangenheit()
    {
        var (k, ich, fr) = Karrierestart.Welt(KletterHilfe.Neu(7), geld: 200000); var f = Karrierestart.Plane(k, ich, Karrierestart.Pumori, Fahrtart.Expedition, fr.Append(ich).ToArray()); while (k.Heute < f.Abreise.AddDays(-1)) { Ist.Wahr(k.Geld.Zahltag(f) >= k.Heute, $"{k.Geld.Zahltag(f)} am {k.Heute}"); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); k.Weiter(5); if (f.Stand != Fahrtstand.Geplant) break; }
    }

    [Pruefung]
    public static void I_N23_B_F23_Namen_der_Routen_auf_Englisch()
    {
        Ist.Gleich("Hocheck", MountainMaster.Kern.Seiten.Spiel.Titel.Englisch("Hocheck"), "Hocheck ist ein Name"); var kern = KletterHilfe.Neu(7); var k = Karrierestart.Welt(kern).K; var namen = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var b in k.Regeln.Berge.Alle) foreach (var r in k.Fern.Routen(b.Id)) { string n = k.Ruhm.Routenname(b.Id, r.Id); if (n.Length > 0) namen.Add(b.Name + ": " + n); }
        var deutsch = new System.Text.RegularExpressions.Regex(@"-Route\b|[a-zäöüß](?:route|führe|weg|wand|grat|pfeiler|kante|verschneidung|rinne|flanke|sporn|kamin|eck)\b|\b(?:der|die|das|und|durch|über|vom|zum|mit)\b"); var da = namen.Where(n => deutsch.IsMatch(n[(n.IndexOf(": ", StringComparison.Ordinal) + 2)..])).ToArray();
        Console.WriteLine($"       {namen.Count} Namen, {da.Length} davon noch deutsch"); if (Environment.GetEnvironmentVariable("WM_LISTE") is { } wohin) File.WriteAllLines(wohin, namen.Select(n => (da.Contains(n) ? "D " : "  ") + n)); Ist.Gleich(0, da.Count(n => n.Contains("-Route", StringComparison.Ordinal)), "Bindestrich");
    }

    [Pruefung]
    public static void I_N35_Der_neue_Abschnitt_nennt_seine_eigene_Laenge()
    {
        using var k = KletterHilfe.Neu(3); MountainMaster.Tests.Abenteuer.Abenteuerlauf.BrauchtKarten(k); int da = 0;
        foreach (string kurz in new[] { "suedgeorgien", "tenere" }) { var t = MountainMaster.Tests.Abenteuer.Abenteuerlauf.Starte(k, k.Abenteuerregeln.Alle.First(a => a.Kurz == kurz).Ziel, 7, 1); for (int i = 0; i < 200 && !t.Fertig; i++) t.Tag(); var lang = t.Karte.Abschnitte.Select(a => Math.Max(1, Math.Round(a.Bis - a.Von))).ToHashSet(); foreach (var e in t.Ereignisse.Where(e => e.Kennung == "abenteuer.abschnitt")) { da++; Ist.Wahr(lang.Contains(Convert.ToDouble(e.Werte[0], System.Globalization.CultureInfo.InvariantCulture)), $"{kurz}: {e.Werte[0]} von {string.Join(", ", lang)}"); } }
        Console.WriteLine($"       {da} mal gemeldet"); Ist.Wahr(da > 0, "kam vor");
    }

    [Pruefung]
    public static void I_N28_N34_N36_Kleine_Saetze()
    {
        var t = Auf(kern => Karrierestart.Welt(kern, geld: 200000).K); var x = t.Kern.Texte; x.WaehleSprache("en"); string Tiere(int n) => x.Hole("karriere_fahrt.tiere_wert", ("tiere", "1 yak"), ("traeger", n), ("m", "9 M")); Ist.Gleich("1 yak, 1 porter, 9 M a day", Tiere(1), "einer"); Ist.Gleich("1 yak, 2 porters, 9 M a day", Tiere(2), "zwei");
        x.WaehleSprache("de"); Ist.Gleich("Zum zweiten Mal überhaupt", x.Hole("seite.bericht_zweiter"), "für alle"); var k = t.Kern.Karrierewelt!; string nanga = k.Regeln.Berge.Alle.First(b => b.Name == "Nanga Parbat").Id; var seite = MountainMaster.Kern.Seiten.Karriere.Karriereseiten.Alle(t.Kern).OfType<MountainMaster.Kern.Seiten.Karriere.VorhabenSeite>().Single();
        string Satz(string berg) => (string)typeof(MountainMaster.Kern.Seiten.Karriere.VorhabenSeite).GetMethod("Zieltext", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(seite, new object[] { k.Planung.AlleTraeume(k.Spieler).First().Ziel with { Nr = 4, Berg = berg } })!; Console.WriteLine("       " + Satz(nanga) + " / " + Satz("")); Ist.Wahr(!Satz(nanga).Contains("zum Beispiel", StringComparison.Ordinal) && Satz("").Contains("zum Beispiel", StringComparison.Ordinal), "das Beispiel nur ohne Berg");
    }

    [Pruefung]
    public static void I_N14_Alte_Zeilen_im_Tagebuch_behalten_ihren_Satz()
    {
        var um = k_Umgebaut; foreach (string sprache in new[] { "en", "de" }) { var t = KletterHilfe.Neu(7).Texte; t.WaehleSprache(sprache); foreach (var alt in new[] { TextRef.Von("karriere_planung.verschoben", ("ziel", "Pumori"), ("jahr", "1965")), TextRef.Von("karriere_planung.verschoben", ("jahr", "1965")) }) { string s = t.Hole(um(alt)); Console.WriteLine("       " + s); Ist.Wahr(!s.Contains('{') && s.Contains("1965", StringComparison.Ordinal), s); } }
        var neu = TextRef.Von("karriere_planung.verschoben", ("ziel", "Pumori"), ("tag", "1965-04-01")); Ist.Gleich(neu.Schluessel, um(neu).Schluessel, "neue bleiben");
    }
    private static TextRef k_Umgebaut(TextRef t) => (TextRef)typeof(Karrierewelt).Assembly.GetType("MountainMaster.Kern.Karriere.Beziehungen.Beziehungsthema")!.GetMethod("Umgebaut", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!.Invoke(null, new object[] { t })!;
}
