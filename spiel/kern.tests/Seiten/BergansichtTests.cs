using System.Diagnostics;
using System.IO.Compression;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests;

/// <summary>Der Kern hinter der 3D-Ansicht (S6.3). Geprüft wird vor allem, dass nie mehr herauskommt, als die Figur weiß.</summary>
public static class BergansichtTests
{
    /// <summary>Ein Spieler mit offener 3D-Ansicht, so wie die Oberfläche mit dem Kern redet.</summary>
    internal sealed class Betrachter : IDisposable
    {
        public readonly Spielkern Kern = new(Ort.Wurzel(), 5);
        public readonly List<JsonObject> Post = new();
        public Betrachter() { Kern.Starte(); Kern.Bruecke.AnOberflaeche += n => Post.Add(JsonNode.Parse(n)!.AsObject()); Sende("start", "neue_tour"); }
        public void Sende(string seite, string art, JsonObject? d = null, bool dazu = false)
        {
            if (!dazu) Post.Clear(); Kern.Bruecke.VonOberflaeche(Bruecke.Nachricht(seite, art, d ?? new()));
            var f = Post.FirstOrDefault(p => p["art"]!.GetValue<string>() == "fehler"); Ist.Wahr(f is null, $"{seite}/{art} geht: {f?["daten"]}");
        }
        public JsonObject? Hole(string seite, string art) => Post.LastOrDefault(p => p["seite"]!.GetValue<string>() == seite && p["art"]!.GetValue<string>() == art)?["daten"]!.AsObject();
        public void Oeffne(string seite) { Sende(seite, "start_fragen"); Sende("berg3d", "offen", new() { ["seite"] = seite, ["ordner"] = "", ["stand"] = "" }, true); }
        public void Zeile(string zeile, int mal) { for (int i = 0; i < Math.Abs(mal); i++) Sende("ziel", "zeile_aendern", new() { ["zeile"] = zeile, ["richtung"] = Math.Sign(mal) }); }
        public void Dispose() => Kern.Dispose();
    }

    private static byte[] Aus(string text) { using var m = new MemoryStream(); using (var z = new GZipStream(new MemoryStream(Convert.FromBase64String(text)), CompressionMode.Decompress)) z.CopyTo(m); return m.ToArray(); }
    internal static int[] Felder(JsonNode n) => n.AsArray().Select(x => x!.GetValue<int>()).ToArray();
    private static JsonObject F(int f, string seite) => new() { ["seite"] = seite, ["feld"] = f };

    [Pruefung]
    public static void Geschickt_wird_nur_was_die_Figur_weiss()
    {
        using var b = new Betrachter(); b.Sende("ziel", "in_3d"); b.Oeffne("route");
        var g = b.Kern.Gelaende!; var w = Aus(b.Hole("berg3d", "wissen")!["daten"]!.GetValue<string>()); var k = b.Kern.Welt!.Karte(b.Kern.Ansicht.Frage!.Wer);
        Ist.Gleich(g.N * 4, w.Length, "vier Byte je Feld"); int grau = 0, bekannt = 0, anders = 0;
        for (int f = 0; f < g.N; f++)
        {
            int s = w[4 * f + 1] & 3, ge = w[4 * f + 1] >> 2 & 3;
            Ist.Gleich((int)k.Schwierigkeit(f), s, "die Stufe des Wissens stimmt");
            if (s == 0 && ge == 0) { grau++; Ist.Wahr(w[4 * f] == 0 && w[4 * f + 1] == 0 && w[4 * f + 2] == 0 && w[4 * f + 3] == 0, "von nie Gesehenem steht gar nichts da"); continue; }
            bekannt++; if (s > 0 && w[4 * f] != g.Berg.Schwer[f]) anders++;
            Ist.Wahr(k.Uebersehen(f) == Gefahrenart.Keine || (k.Uebersehen(f) & Gefahrenart.Steinschlag) == 0 || w[4 * f + 1] >> 6 == 0, "übersehener Steinschlag wird nicht gezeigt");
            Ist.Wahr(ge > 0 || (w[4 * f + 1] >> 4) == 0 && (w[4 * f + 2] & 63) == 0, "ohne Wissen über Gefahren keine Gefahr");
        }
        Ist.Wahr(grau > bekannt && bekannt > 2000, $"das meiste ist grau ({grau} grau, {bekannt} bekannt)"); Ist.Wahr(anders > 100, "die Schätzung darf falsch sein, sonst wäre es die Wahrheit");
        // Ein graues Feld verrät auch auf Klick nichts
        int nie = Enumerable.Range(0, g.N).First(f => k.Grau(f) && k.Gefahr(f) == Wissensstufe.Grau && g.Art[f] == Gelaende.Klettern); b.Sende("berg3d", "feld", F(nie, "route"));
        var d = b.Hole("berg3d", "feld")!; Ist.Wahr(d["zeilen"]!.AsArray().Count == 0 && d["quelle"]!.GetValue<string>() == "never seen", "nur nie gesehen");
        int da = g.Route("ROUTE_EL_CAPITAN_THE_NOSE")!.Felder[10]; b.Sende("berg3d", "feld", F(da, "route")); var namen = b.Hole("berg3d", "feld")!["zeilen"]!.AsArray().Select(z => z!["name"]!.GetValue<string>()).ToArray();
        Ist.Gleich("Terrain,Free,With pitons,Rockfall,Avalanches,Icefall,Place to sleep", string.Join(',', namen), "was P325 verlangt"); Ist.Wahr(!b.Hole("berg3d", "feld")!["zeilen"]![3]!["wert"]!.GetValue<string>().Any(char.IsDigit), "Häufigkeit nur in Worten");
    }

    [Pruefung]
    public static void Eine_Linie_ziehen_Umweg_nehmen_fertig_machen_und_planen()
    {
        // An der North America Wall kennt er Umwege (Karte vom 31.12.2026)
        using var b = new Betrachter(); b.Sende("ziel", "in_3d"); b.Oeffne("route"); var g = b.Kern.Gelaende!; var felder = g.Route("ROUTE_EL_CAPITAN_NORTH_AMERICA_WALL")!.Felder;
        b.Sende("route", "zeichnen"); b.Oeffne("linie"); Ist.Wahr(b.Hole("linie", "werte")!["felder"]!.GetValue<string>() == "", "noch keine Linie");
        b.Sende("berg3d", "feld", F(felder[0], "linie")); var bild = b.Hole("berg3d", "bild")!; Ist.Wahr(Felder(bild["ringe"]!).Contains(felder[1]), "nach dem ersten Feld haben die Nachbarn einen Ring");
        b.Sende("berg3d", "strich", new() { ["seite"] = "linie", ["felder"] = new JsonArray(felder.Skip(1).Take(20).Where((_, i) => i is < 5 or > 8).Select(f => (JsonNode?)f).ToArray()) });
        bild = b.Hole("berg3d", "bild")!; var linie = Felder(bild["linien"]!.AsArray().First(l => l!["art"]!.GetValue<string>() == "weg")!["felder"]!);
        for (int i = 1; i < linie.Length; i++) Ist.Wahr(g.SindNachbarn(linie[i - 1], linie[i]) || g.PendelVon(linie[i - 1], linie[i]) is not null, "die Kette hängt zusammen"); Ist.Wahr(b.Kern.Werte.Linien.Entwurf!.Ergaenzt.Length > 0, "die Lücke ist als ergänzt gemerkt");
        Ist.Wahr(bild["marken"]!.AsArray().Count > 0, "schwere Stellen sind markiert"); var w = b.Hole("linie", "werte")!; Ist.Wahr(w["grund"]!.GetValue<string>().Length > 0, "es steht dabei, dass sie nicht bis oben geht");
        bool umweg = false;
        for (int nr = 0; nr < bild["marken"]!.AsArray().Count && !umweg; nr++)
        {
            b.Sende("berg3d", "marke", new() { ["seite"] = "linie", ["nr"] = nr }); var u = b.Hole("linie", "werte")!["stelle"]!["umwege"]!.AsArray(); Ist.Wahr(u.Count <= 2, "höchstens zwei Umwege");
            if (u.Count > 0) { umweg = true; b.Sende("linie", "umweg", new() { ["nr"] = 0 }); var neu = Felder(b.Hole("berg3d", "bild")!["linien"]!.AsArray().First(l => l!["art"]!.GetValue<string>() == "weg")!["felder"]!); Ist.Wahr(!neu.SequenceEqual(linie) && neu[^1] == linie[^1], "ein Klick übernimmt den Umweg"); }
            else b.Sende("berg3d", "marke", new() { ["seite"] = "linie", ["nr"] = nr });
        }
        Ist.Wahr(umweg, "zu mindestens einer Stelle kennt er einen Umweg");
        b.Sende("linie", "schritt_zurueck"); b.Sende("linie", "zu_ende"); w = b.Hole("linie", "werte")!; Ist.Wahr(w["oben"]!.GetValue<bool>() && w["meinung"]!.GetValue<string>().Length > 0 && w["wert"]!.AsArray().Count >= 2, "er macht sie fertig, sagt etwas dazu, und der Wert steht dabei");
        b.Sende("linie", "merken"); b.Oeffne("route"); Ist.Gleich(1, b.Hole("route", "werte")!["gemerkt"]!.AsArray().Count, "gemerkt"); b.Sende("route", "weiter", new() { ["nr"] = 0 }); b.Oeffne("linie");
        b.Sende("linie", "planen"); Ist.Gleich("ziel", b.Hole("linie", "zeige")!["seite"]!.GetValue<string>(), "geplant geht es zurück zur Auswahl"); b.Sende("ziel", "start_fragen"); Ist.Wahr(b.Hole("ziel", "werte")!["titel"]!.GetValue<string>().Contains("Your line"), "und dort steht die eigene Linie");
        // Alles davon kommt in den Spielstand und wieder heraus
        string bildVorher = b.Kern.Speicherstand().Stand.ToJsonString(); b.Kern.Uebernehme(new Spielstand { Wuerfel = b.Kern.Speicherstand().Wuerfel, Stand = JsonNode.Parse(bildVorher)!.AsObject() }); Ist.Gleich(bildVorher, b.Kern.Speicherstand().Stand.ToJsonString(), "nach dem Laden steht alles wieder da");
    }

    [Pruefung]
    public static void Vorschlaege_und_die_Liste_der_Routen_richten_sich_nach_dem_Jahr()
    {
        using var b = new Betrachter(); while (b.Kern.Werte.Ziel()["zeit"]!.GetValue<string>() is var z && int.Parse(z[^4..]) is var j && j != 1963) b.Zeile("jahr", j > 1963 ? -1 : 1); b.Sende("ziel", "in_3d"); b.Oeffne("route"); var alle = b.Hole("route", "werte")!["routen"]!.AsArray();
        Ist.Wahr(alle.All(r => r!["jahr"]!.GetValue<string>() is "" || int.Parse(r["jahr"]!.GetValue<string>()) <= 1963) && alle.Any(r => r!["name"]!.GetValue<string>() == "Salvard Wall"), "1963 gibt es nur, was bis dahin geklettert war, mit den Namen aus dem Spiel (P211)");
        b.Sende("route", "vorschlagen"); b.Oeffne("linie"); var v = b.Hole("linie", "werte") ?? throw new Exception("keine Werte"); Ist.Wahr(v["vorschlaege"]!.AsArray().Count is >= 1 and <= 3, "er schlägt bis zu drei Linien vor"); Ist.Wahr(v["oben"]!.GetValue<bool>(), "sie kommen oben an");
        var linie = Felder(b.Hole("berg3d", "bild")!["linien"]!.AsArray().First(x => x!["art"]!.GetValue<string>() == "weg")!["felder"]!); var wo = b.Kern.Gelaende!; double hoch = wo.Z[linie[^1]] - wo.Z[linie[0]]; Console.WriteLine($"       Vorschlag durch die Wand, {linie.Length} Felder, {hoch:0} m hoch, {string.Join(", ", v["wert"]!.AsArray().Select(z => z!["name"] + " " + z["wert"]))}, {v["grund"]}"); Ist.Wahr(hoch > 200 && linie.Count(f => wo.WandVon(f) is not null) * 2 > linie.Length, "der Vorschlag geht durch die Wand, nicht auf dem Wanderweg von hinten");
        if (v["vorschlaege"]!.AsArray().Count > 1) { b.Sende("linie", "vorschlag", new() { ["nr"] = 1 }); Ist.Wahr(b.Hole("linie", "werte")!["vorschlaege"]![1]!["an"]!.GetValue<bool>(), "ein Klick nimmt eine andere"); }
    }

    /// <summary>P340: Eine Linie darf in der Wand enden. Dann steht das da, sie zählt nach ihrer Länge, und der Bericht nennt keinen Gipfel.</summary>
    [Pruefung]
    public static void Eine_Linie_darf_in_der_Wand_enden_und_zaehlt_nach_ihrer_Laenge()
    {
        using var b = new Betrachter(); b.Sende("ziel", "in_3d"); b.Oeffne("route"); var g = b.Kern.Gelaende!; var nose = g.Route("ROUTE_EL_CAPITAN_THE_NOSE")!.Felder; b.Sende("route", "zeichnen"); b.Oeffne("linie");
        int stand = Enumerable.Range(4, nose.Length - 5).First(i => g.Lager[nose[i]] >= 1 && g.Z[nose[i]] - g.Z[nose[0]] > 150); b.Sende("berg3d", "feld", F(nose[0], "linie")); b.Sende("berg3d", "strich", new() { ["seite"] = "linie", ["felder"] = new JsonArray(nose.Skip(1).Take(stand).Select(f => (JsonNode?)f).ToArray()) });
        var w = b.Hole("linie", "werte")!; Ist.Wahr(w["oben"]!.GetValue<bool>() && w["grund"]!.GetValue<string>().Contains("no summit", StringComparison.Ordinal), $"sie darf dort enden, und das steht dabei: {w["grund"]}");
        string kurz = string.Join(", ", w["wert"]!.AsArray().Select(z => z!["name"] + " " + z["wert"]));
        b.Sende("linie", "planen"); Ist.Gleich("ziel", b.Hole("linie", "zeige")!["seite"]!.GetValue<string>(), "so lässt sie sich planen"); b.Sende("ziel", "weiter"); b.Sende("team", "team_wuerfeln"); b.Sende("team", "weiter"); KleineSeitenTests.Gut(b.Kern); b.Sende("packliste", "los"); b.Sende("expedition", "jetzt", new() { ["nr"] = 0, ["knopf"] = 0 }); b.Sende("berg", "spielweise", new() { ["nr"] = 2 });
        b.Sende("bericht", "start_fragen"); var zeilen = b.Hole("bericht", "werte")!["zeilen"]!.AsArray(); string alles = string.Join("; ", zeilen.Select(z => z!["name"] + ": " + z["wert"])); Console.WriteLine($"       Linie über {g.Z[nose[stand]] - g.Z[nose[0]]:0} m, {kurz}. {alles}"); Ist.Wahr(zeilen.All(z => z!["name"]!.GetValue<string>() != "Summit"), "kein Gipfel");
    }

    [Pruefung]
    public static void Am_Berg_nur_die_eigene_Linie_und_der_Weg_des_Punkts()
    {
        using var b = new Betrachter(); b.Sende("ziel", "weiter"); b.Sende("team", "weiter"); KleineSeitenTests.Gut(b.Kern); b.Sende("packliste", "los"); b.Sende("expedition", "jetzt", new() { ["nr"] = 0, ["knopf"] = 0 }); b.Oeffne("berg"); var bild = b.Hole("berg3d", "bild")!; var g = b.Kern.Gelaende!; var ich = bild["ich"]!;
        int Hier(JsonNode i) => Felder(i["felder"]!)[i["glied"]!.GetValue<int>()]; Ist.Gleich(b.Kern.Bergtour!.Gruppen[0].Feld, Hier(ich), "der Punkt steht, wo die Szene spielt"); Ist.Gleich("tour", bild["modus"]!.GetValue<string>(), "am Berg");
        int feld = Hier(ich); int daneben = g.Nachbarn(feld).ToArray().First(f => !Felder(ich["felder"]!).Contains(f)); b.Sende("berg3d", "feld", F(daneben, "berg")); Ist.Gleich(-1, b.Hole("berg3d", "feld")!["feld"]!.GetValue<int>(), "andere Felder zeigen am Berg nichts (P303)");
        bool gewandert = false, nacht = false;
        for (int i = 0; i < 60 && b.Kern.Werte.TourLaeuft && !(gewandert && nacht && b.Kern.Werte.KannUmplanen); i++)
        {
            b.Sende("berg", "start_fragen"); var wahl = b.Hole("berg", "werte")!["wahl"]!.AsArray().First(x => x!["geht"]!.GetValue<bool>())!["nr"]!.DeepClone(); b.Sende("berg", "wahl", new() { ["nr"] = wahl }); if (!b.Kern.Werte.TourLaeuft || b.Kern.Werte.TourSeite != "berg") break; b.Oeffne("berg"); bild = b.Hole("berg3d", "bild")!; double sek = bild["ich"]!["sekunden"]!.GetValue<double>(); Ist.Wahr(sek <= 4, "der Punkt wandert höchstens vier Sekunden"); gewandert |= sek >= 1; Ist.Gleich(b.Kern.Bergtour!.Gruppen[0].Feld, Hier(bild["ich"]!), "und steht wieder, wo die Szene spielt");
            if (bild["licht"]!["hoch"]!.GetValue<double>() < -bild["licht"]!["dunkel"]!.GetValue<double>()) { nacht = true; Ist.Gleich(50.0, bild["licht"]!["lampe"]!.GetValue<double>(), "die Lampe reicht 50 m"); }
        }
        Ist.Wahr(gewandert, "der Punkt ist gewandert"); if (b.Kern.Werte.TourLaeuft) { b.Sende("berg3d", "feld", F(Felder(bild["ich"]!["felder"]!)[bild["ich"]!["glied"]!.GetValue<int>() - 1], "berg")); Ist.Gleich("sure", b.Hole("berg3d", "feld")!["quelle"]!.GetValue<string>(), "wo man war, weiß man Bescheid"); }
        if (b.Kern.Werte.KannUmplanen)
        {
            // Umplanen: was gegangen ist, bleibt, und Nacht stört auf der Karte nicht
            b.Sende("berg", "umplanen"); b.Oeffne("linie"); Ist.Wahr(b.Hole("berg3d", "bild")!["licht"]!["hoch"]!.GetValue<double>() > 10, "auf der Karte ist es hell"); var erst = b.Hole("linie", "werte")!; Ist.Wahr(!erst["kann_zurueck"]!.GetValue<bool>(), "wer noch nichts gezeichnet hat, kann nichts zurücknehmen (FIX-14, Punkt 102)");
            int zahl = int.Parse(new string(erst["felder"]!.GetValue<string>().Where(char.IsDigit).ToArray()), System.Globalization.CultureInfo.InvariantCulture); Ist.Wahr(zahl <= g.Route("ROUTE_EL_CAPITAN_THE_NOSE")!.Felder.Length, $"der Fußweg zählt nicht mit (FIX-14, Punkt 91): {zahl}"); b.Sende("linie", "loeschen"); var l = b.Hole("berg3d", "bild")!["linien"]!.AsArray(); int gegangen = bild["ich"]!["glied"]!.GetValue<int>() + 1;
            Ist.Gleich(gegangen, Felder(l.First(x => x!["art"]!.GetValue<string>() == "spur")!["felder"]!).Length, "Löschen geht nur bis dorthin, wo man steht"); b.Sende("linie", "schritt_zurueck"); Ist.Gleich(gegangen, Felder(b.Hole("berg3d", "bild")!["linien"]!.AsArray().First(x => x!["art"]!.GetValue<string>() == "spur")!["felder"]!).Length, "Zurücknehmen auch");
            b.Sende("linie", "zu_ende"); b.Sende("linie", "planen"); Ist.Gleich("berg", b.Hole("linie", "zeige")!["seite"]!.GetValue<string>(), "danach geht es am Berg weiter"); b.Oeffne("berg"); Ist.Gleich("", b.Hole("berg3d", "bild")!["ich"]!["route"]!.GetValue<string>(), "auf dem neuen Weg");
        }
        if (b.Kern.Werte.TourLaeuft) b.Sende("berg", "spielweise", new() { ["nr"] = 2 }); b.Sende("bericht", "start_fragen"); b.Oeffne("bericht"); var namen = b.Hole("bericht", "werte")!["zeilen"]!.AsArray().Select(z => z!["name"]!.GetValue<string>()).ToArray(); Ist.Wahr(namen.Contains("How it ended") && namen.Contains("Time"), "der Bericht hat seine Zeilen");
    }

    [Pruefung]
    public static void Andere_Leute_verirrt_Lager_Seile_und_Spuren()
    {
        using var b = new Betrachter(); b.Sende("ziel", "in_3d"); b.Oeffne("route"); var k = b.Kern; var g = k.Gelaende!; var welt = k.Welt!; var q = k.Ansicht.Frage!; var nose = g.Route("ROUTE_EL_CAPITAN_THE_NOSE")!.Felder; var tag = q.Tag; var karte = welt.Karte(q.Wer);
        var auge = welt.Sicht.AugenAuf(nose[0]); var sichtbar = welt.Sicht.Sichtbar(auge).Select(x => (x.Feld, x.Entfernung)).ToArray(); int nah = sichtbar.First(x => x.Entfernung is > 200 and < 280).Feld, mittel = sichtbar.First(x => x.Entfernung is > 500 and < 900).Feld, fern = sichtbar.First(x => x.Entfernung is > 1500 and < 4500).Feld, weg = Enumerable.Range(0, g.N).First(f => welt.Sicht.Entfernung(auge, f) < 0);
        AndererAmBerg[] andere = { new("Nah", nah), new("Mittel", mittel, nose[3], 9), new("Fern", fern, nose[4], 10), new("Weg", weg, nose[5], 11), new("Unbekannt", weg) };
        Tourort Ort(double uhr = 12, bool nebel = false, bool glas = false, Verirrung? v = null) => new("probe", new Planlinie { Route = "ROUTE_EL_CAPITAN_THE_NOSE", Gegend = q.Gegend, Ziel = q.Ziel }, 0, 5, uhr, nebel, glas, andere, v);
        string Wer(Tourort o) => string.Join(' ', k.Ansicht.Bild(Seitennamen.AmBerg, q, o)["leute"]!.AsArray().Select(x => x!["name"]!.GetValue<string>() + (x["blass"]!.GetValue<bool>() ? "?" : "")));
        Ist.Gleich("Nah Mittel Fern, 10 am? Weg, 11 am?", Wer(Ort()), "ohne Fernglas bis 1 km, sonst blass mit Uhrzeit, Unbekannte fehlen (P303)"); Ist.Gleich("Nah Mittel Fern Weg, 11 am?", Wer(Ort(glas: true)), "mit Fernglas bis 5 km");
        Ist.Gleich("Nah Mittel, 9 am? Fern, 10 am? Weg, 11 am?", Wer(Ort(nebel: true, glas: true)), "im Nebel 300 m"); Ist.Gleich("Nah Mittel, 9 am? Fern, 10 am? Weg, 11 am?", Wer(Ort(23, glas: true)), "nachts auch");
        var licht = k.Ansicht.Bild(Seitennamen.AmBerg, q, Ort(nebel: true))["licht"]!; Ist.Wahr(licht["halb"]!.GetValue<double>() == 50 && licht["weg"]!.GetValue<double>() == 300, "im Nebel nach 50 m halb und nach 300 m ganz weg");
        var irr = new Verirrung(false, 2, false, new[] { nose[2], mittel }); var o1 = k.Ansicht.Bild(Seitennamen.AmBerg, q, Ort(v: irr)); Ist.Wahr(o1["frage"]!.GetValue<int>() < 0 && o1["ich"]!["irr"]!.AsArray().Count == 0, "solange er es nicht merkt, verrät nichts etwas (P286)");
        Ist.Gleich(nose[2], k.Ansicht.Bild(Seitennamen.AmBerg, q, Ort(v: irr with { Bemerkt = true }))["frage"]!.GetValue<int>(), "bemerkt steht das Fragezeichen an der letzten sicheren Stelle"); var o3 = k.Ansicht.Bild(Seitennamen.AmBerg, q, Ort(v: irr with { Bemerkt = true, Gefunden = true })); Ist.Wahr(o3["frage"]!.GetValue<int>() < 0 && o3["ich"]!["irr"]!.AsArray().Count == 1, "danach ist der Irrweg nachgezeichnet");
        // Ein Lager, das er kennt, eines, das er nicht kennt, ein Seil und eine Spur auf bekannten Feldern
        welt.Lernen.Geklettert(karte, q.Kopf.Blick, nose[..8], "probe"); k.Lagerbuch.Baue(nose[4], q.Wer, tag, 1); k.Lagerbuch.Baue(nose[12], 7, tag, 1); var weg1 = MountainMaster.Kern.Bewegung.Weg.Ueber(g, nose[..8], k.Unterwegs.Regeln); foreach (var st in weg1.Stellen) if (st.Klettern) k.Unterwegs.Fixseile.Lege(st, tag); welt.Spuren.Tritt(nose[..4], tag, 8);
        var o4 = k.Ansicht.Bild(Seitennamen.AmBerg, q, Ort()); var schilder = o4["schilder"]!.AsArray().Select(x => x!["name"]!.GetValue<string>()).ToArray(); Ist.Wahr(schilder.Contains("Camp 1") && !schilder.Contains("Camp 2"), "nur Lager, die auf der eigenen Karte stehen (P179)");
        var arten = o4["linien"]!.AsArray().Select(x => x!["art"]!.GetValue<string>()).ToHashSet(); Ist.Wahr(arten.Contains("seil") && arten.Contains("spur"), "Fixseil und Spur sind Linien");
    }

    [Pruefung]
    public static void Oeffnen_und_Klicken_ist_schnell_und_liest_danach_keine_Datei()
    {
        using var b = new Betrachter(); b.Zeile("gebiet", 1); b.Sende("ziel", "in_3d"); var uhr = Stopwatch.StartNew(); b.Oeffne("route"); double auf = uhr.Elapsed.TotalSeconds; int kb = b.Post.Sum(p => p.ToJsonString().Length) / 1024;
        Ist.Gleich("massiv_06_eiger_moench_jungfrau", b.Kern.Gelaende!.Ordner, "am Eiger"); long vorher = Dateizugriff.Gelesen + Dateizugriff.Geschrieben; var zeiten = new List<double>(); var nord = b.Kern.Gelaende.Route("ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE")!.Felder;
        void Miss(string seite, string art, JsonObject? d = null) { var u = Stopwatch.StartNew(); b.Sende(seite, art, d); zeiten.Add(u.Elapsed.TotalSeconds); }
        void Oeffne(string seite) { var u = Stopwatch.StartNew(); b.Sende(seite, "start_fragen"); b.Sende("berg3d", "offen", new() { ["seite"] = seite, ["ordner"] = b.Kern.Gelaende!.Ordner, ["stand"] = "" }); zeiten.Add(u.Elapsed.TotalSeconds); }
        Miss("route", "waehlen", new() { ["id"] = "ROUTE_EIGER_WEST_FLANK" }); Miss("route", "zeichnen"); Oeffne("linie");
        for (int i = 0; i < 6; i++) Miss("berg3d", "strich", new() { ["seite"] = "linie", ["felder"] = new JsonArray(nord.Skip(i * 10).Take(10).Where((_, n) => n % 3 != 1).Select(f => (JsonNode?)f).ToArray()) });
        for (int i = 0; i < 3; i++) Miss("berg3d", "marke", new() { ["seite"] = "linie", ["nr"] = i }); Miss("linie", "zu_ende"); Miss("linie", "schritt_zurueck"); Miss("route", "vorschlagen"); Miss("route", "waehlen", new() { ["id"] = "ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE" }); Miss("route", "vorschlagen");
        Ist.Gleich(vorher, Dateizugriff.Gelesen + Dateizugriff.Geschrieben, "nach dem Betreten wird keine Datei mehr angefasst (P324)"); Ist.Wahr(auf < Grenzen.GegendSekunden, $"der Eiger ist im Kern in {auf:0.0} s da"); Ist.Wahr(zeiten.Max() < Grenzen.KlickSekunden, $"jeder Klick unter 0,2 s, längster {zeiten.Max() * 1000:0} ms (Nummer {zeiten.IndexOf(zeiten.Max())})");
        Console.WriteLine($"       Eiger im Kern in {auf:0.0} s offen, {kb} KB an die Oberfläche, {zeiten.Count} Klicks, Mitte {zeiten.Order().ElementAt(zeiten.Count / 2) * 1000:0} ms, längster {zeiten.Max() * 1000:0} ms");
    }
}
