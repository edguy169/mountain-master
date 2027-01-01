using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Seiten;
using static MountainMaster.Tests.SeitenTests;

namespace MountainMaster.Tests.Fix14;

/// <summary>Der Bericht am Ende aus FIX-14, Punkte 5 bis 9 und 52, dazu die Funde 60 und 61 von Prüfer 9.</summary>
public static class Fix14BerichtTests
{
    private static JsonObject O(string k, JsonNode v) => new() { [k] = v };
    private static string[] Zeilen(Spieler s) => s.Werte("bericht")["zeilen"]!.AsArray().Select(z => $"{z!["name"]}: {z["wert"]} [{z["art"]}]").ToArray();
    private static string Buch(Spieler s) { s.Sende("bericht", "nachlesen"); string b = s.Werte("blatt")["teile"]!.ToJsonString(); s.Sende("blatt", "schliessen"); return b; }

    /// <summary>Punkte 5 und 52: Was danach geschieht, ändert den Bericht nicht, auch nicht nach Speichern und Laden. Nach dem Umstellen steht alles in der neuen Sprache.</summary>
    [Pruefung]
    public static void Was_danach_geschah_aendert_am_Bericht_nichts()
    {
        foreach (int tour in new[] { 2, 0 })
        {
            string ordner = NeuerOrdner(); var s = new Spieler(ordner, 7); try
            {
                string seite = SpielstandSeitenTests.GeheLos(s, tour); int ich = tour == 2 ? s.Kern.Expedition!.Leute.First(l => l.M.Spieler).Nummer : s.Kern.Bergtour!.Gruppen[0].Leute.First(l => l.Spieler).Nummer; if (tour == 2) { s.Sende("expedition", "vorspulen", O("wie", "tag")); if (s.Kern.Ablauf.Offen == "frage") s.Sende("frage", "schliessen"); }
                MountainMaster.Tests.Rettung.DanachTests.Stirbt(s.Kern.Koerper(ich));
                if (tour == 2) s.Sende("expedition", "vorspulen", O("wie", "tag")); else for (int i = 0; i < 20 && s.Kern.Ablauf.Seite != "bericht"; i++) s.Sende("berg", "wahl", O("nr", s.Werte("berg")["wahl"]!.AsArray().First(w => w!["geht"]!.GetValue<bool>())!["nr"]!.DeepClone()));
                Ist.Gleich("bericht", s.Kern.Ablauf.Seite, "der Bericht"); var vorher = Zeilen(s); string buch = Buch(s); foreach (var z in vorher) Console.WriteLine("  " + z); var heute = s.Kern.Expedition?.Heute;
                s.Sende("bericht", "danach"); var danach = s.Werte("bericht")["danach"]!["zeilen"]!.AsArray().Select(z => z!["name"] + " " + z["wert"]).ToArray(); s.Sende("bericht", "danach"); if (tour == 2) Ist.Wahr(s.Kern.Expedition!.Heute > heute, "die anderen sind weitergegangen");
                Ist.Folge(vorher, Zeilen(s), "derselbe Bericht"); Ist.Gleich(buch, Buch(s), "dasselbe Tagebuch");
                Ist.Wahr(s.Kern.Speichere(), "gespeichert"); s.Dispose(); s = new Spieler(ordner, 9); Ist.Wahr(s.Kern.LadeStand(s.Kern.Standkennung), "geladen"); Ist.Folge(vorher, Zeilen(s), "auch nach dem Laden"); Ist.Gleich(buch, Buch(s), "das Tagebuch auch");
                s.Kern.Texte.WaehleSprache("de"); s.Kern.Einstellungen.Einheiten = Einstellungen.EinheitenFuss; var deutsch = Zeilen(s); foreach (var z in deutsch) Console.WriteLine("  " + z); Ist.Gleich(vorher.Length, deutsch.Length, "gleich viele Zeilen"); Ist.Wahr(deutsch.Any(z => z.StartsWith("Ausgang: Du bist nicht")) && deutsch.Any(z => z.StartsWith("Dauer:")) && !deutsch.Any(z => z.StartsWith("Time:") || z.Contains(" days")), "alles deutsch"); Ist.Wahr(!deutsch.Any(z => z.Contains(" m ") || z.EndsWith(" m []")), "und in Fuß");
                s.Sende("bericht", "danach"); var d2 = s.Werte("bericht")["danach"]!["zeilen"]!.AsArray().Select(z => z!["name"] + " " + z["wert"]).ToArray(); Ist.Gleich(danach.Length, d2.Length, "auch was danach geschah"); Ist.Wahr(danach.Zip(d2).All(x => x.First != x.Second), "ist jetzt deutsch: " + d2[0]); s.Kern.Texte.WaehleSprache("en"); s.Kern.Einstellungen.Einheiten = Einstellungen.EinheitenMeter; Ist.Folge(vorher, Zeilen(s), "und wieder zurück");
            }
            finally { s.Dispose(); Ort.Aufraeumen(ordner); }
        }
    }

    /// <summary>Punkte 6 bis 8 und Fund 60: je eine Zeile für Unfall, Rettung und Tod, die Verletzungen der Toten, der richtige Tag und kein Haken ohne Gipfel.</summary>
    [Pruefung]
    public static void Unfall_Rettung_und_Tod_stehen_im_Bericht()
    {
        using var s = new Spieler(null, 7); SpielstandSeitenTests.GeheLos(s, 0); var t = s.Kern.Bergtour!; var g = t.Gruppen[0]; var ich = g.Leute.First(l => l.Spieler); var er = g.Leute.First(l => !l.Spieler); var v = t.Verlauf; var tag = v.Beginn;
        string Lies() => string.Join("\n", s.Kern.Szenen!.Bericht().Select(z => $"{z.Art}|{s.Kern.Texte.Hole(z.Name)}|{s.Kern.Texte.Hole(z.Wert)}")); var anfang = Lies(); Ist.Wahr(anfang.Contains("hoechster|") && !anfang.Contains("gipfel|"), "der höchste Punkt ist kein Gipfel");
        v.Vorfaelle.Add(new(ich.Nummer, Vorfallart.Schwer, g.Feld, tag, 14, Todesursache.Keine, MountainMaster.Kern.Bewegung.Sturzgrund.GriffBricht, MountainMaster.Kern.Bewegung.Sturzhalt.Keiner, 12)); v.Vorfaelle.Add(new(ich.Nummer, Vorfallart.Gerettet, g.Feld, tag.AddDays(1), 9));
        string b = Lies(); Console.WriteLine(b); Ist.Wahr(b.Contains("Accident|you (badly hurt") || b.Contains("Accident|You (badly hurt"), "der Unfall"); Ist.Wahr(b.Contains("A hold broke") && b.Contains("A fall of 12 m"), "mit Grund und Höhe"); Ist.Wahr(b.Contains("gerettet|Rescue|"), "die Rettung"); Ist.Wahr(!b.Contains("before you had really started") && !b.Contains("got down safely"), "und im Ausgang");
        s.Kern.Koerperregeln.Verletze(er.Koerper, Zustandsart.Schulter, Stufe.Schwer); MountainMaster.Tests.Rettung.DanachTests.Stirbt(er.Koerper); v.Vorfaelle.Add(new(er.Nummer, Vorfallart.Tot, g.Feld, tag, 23.7, Todesursache.Kaelte)); b = Lies(); Console.WriteLine(b); string morgen = s.Kern.Formate.TagMonat(tag.AddDays(1)), name = er.Wer.Vorname;
        Ist.Wahr(b.Split('\n').First(z => z.StartsWith("verletzt|")).Contains(name), "die Verletzung des Toten zählt mit"); Ist.Wahr(b.Split('\n').First(z => z.StartsWith("tot|")).Contains(morgen + ", 12 am"), "kurz vor Mitternacht ist es schon der nächste Tag");
        foreach (var (uhr, d, h) in new[] { (23.4, 0, 23), (23.5, 1, 0), (0.2, 0, 0), (24.0, 1, 0), (12.5, 0, 13) }) Ist.Gleich((tag.AddDays(d), h), Formate.Gerundet(tag, uhr), "gerundet " + uhr);
    }

    /// <summary>Punkt 9: Der höchste Punkt liegt nie unter dem, was unterwegs zu sehen war. Geprüft nach jeder Entscheidung, nicht erst am Ende.</summary>
    [Pruefung]
    public static void Der_hoechste_Punkt_liegt_nie_unter_dem_was_man_sah()
    {
        int mal = 0; for (int saat = 1; saat <= 16; saat++)
        {
            using var s = new Spieler(null, saat); SpielstandSeitenTests.GeheLos(s, 0); var wuerfel = new Random(saat); var g = s.Kern.Gelaende!; int ich = s.Kern.Bergtour!.Gruppen[0].Leute.First(l => l.Spieler).Nummer; double gesehen = 0;
            for (int i = 0; i < 60 && s.Kern.Werte.TourLaeuft && s.Kern.Ablauf.Seite == "berg"; i++)
            {
                gesehen = Math.Max(gesehen, g.Z[s.Kern.Bergtour!.Gruppen.First(x => x.Leute.Any(l => l.Nummer == ich)).Feld]); if (s.Kern.Szenen!.Bericht().FirstOrDefault(z => z.Art == "hoechster") is { } h) { string wert = s.Kern.Texte.Hole(h.Wert); double m = double.Parse(new string(wert.TakeWhile(c => char.IsDigit(c) || c == ',').Where(char.IsDigit).ToArray()), System.Globalization.CultureInfo.InvariantCulture); mal++; Ist.Wahr(m >= gesehen - 1, $"Saat {saat}, Schritt {i}: im Bericht {wert}, gesehen {gesehen:0} m"); }
                if (s.Kern.Ablauf.Offen is { } o) { if (o == "frage") s.Sende("frage", "antwort", O("nr", 0)); else break; continue; }
                var w = s.Werte("berg")["wahl"]!.AsArray().Where(x => x!["geht"]!.GetValue<bool>()).ToArray(); s.Sende("berg", "wahl", O("nr", w[wuerfel.Next(4) > 0 ? 0 : wuerfel.Next(w.Length)]!["nr"]!.DeepClone()));
            }
        }
        Console.WriteLine($"       {mal} mal verglichen"); Ist.Wahr(mal > 25, "oft genug verglichen");
    }

    /// <summary>Fund 61: Auch in einem Lagernamen steht die Höhe in den gewählten Einheiten.</summary>
    [Pruefung]
    public static void Hoehen_in_Lagernamen_folgen_den_Einheiten()
    {
        using var s = new Spieler(null, 7); var n = s.Kern.Bergnamen; var f = typeof(MountainMaster.Kern.Szenen.Bergnamen).GetMethod("Masse", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!; string M(string x) => (string)f.Invoke(n, new object[] { x })!;
        Ist.Gleich("on the Lhotse Face at 7,150 m", M("on the Lhotse Face at 7,150 m"), "in Metern"); s.Kern.Einstellungen.Einheiten = Einstellungen.EinheitenFuss; Ist.Gleich("on the Lhotse Face at 23,458 ft", M("on the Lhotse Face at 7,150 m"), "in Fuß");
        // Alle Seiten eines Everestplans, auf Fuß gestellt: nirgends steht eine Höhe in Metern
        using var t = new GanzeTour(1); Spieltest.StelleEin(t, Spieltest.Plaene["everest"]); t.Kern.Einstellungen.Einheiten = Einstellungen.EinheitenFuss; foreach (string seite in new[] { "packliste", "expedition", "planung" }) { if (seite == "expedition") t.Klick("los"); string w = t.Kern.Ablauf.Offen is null ? "" : ""; var aus = new List<JsonObject>(); void Hoere(string x) => aus.Add(JsonNode.Parse(x)!.AsObject()); t.Kern.Bruecke.AnOberflaeche += Hoere; t.Kern.Bruecke.VonOberflaeche(Bruecke.Nachricht(seite, "start_fragen", new JsonObject())); t.Kern.Bruecke.AnOberflaeche -= Hoere; w = aus.First(a => a["art"]!.GetValue<string>() == "werte")["daten"]!.ToJsonString(); if (seite != "packliste") Ist.Wahr(w.Contains(" ft"), seite + " in Fuß"); var m = System.Text.RegularExpressions.Regex.Match(w, @".{0,60}\d,\d{3} m\b"); Ist.Wahr(!m.Success, seite + ": " + m.Value); }
    }
}
