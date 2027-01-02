using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Planung;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Seiten.Karriere;
using MountainMaster.Tests.Karriere.Fix11;
using MountainMaster.Tests.Seiten;
using static MountainMaster.Tests.Karriere.Beheben.LueckenBTests;

namespace MountainMaster.Tests.Karriere.Beheben;

/// <summary>Planen, Reise, Genehmigung und Karte aus der Prüfung des World Mode (AUFTRAG_WM_FUNDE Teil 3).</summary>
public static class Funde3Tests
{
    internal static string Zeile(GanzeTour t, string name, string feld = "wert") => Zeilen(t.Werte).FirstOrDefault(z => z["name"]!.GetValue<string>() == name)?[feld]?.ToString() ?? "-";
    internal static IEnumerable<JsonObject> Zeilen(JsonNode? n) { if (n is JsonObject o) { if (o.ContainsKey("name") && o.ContainsKey("wert")) yield return o; foreach (var x in o) foreach (var y in Zeilen(x.Value)) yield return y; } else if (n is JsonArray a) foreach (var x in a) foreach (var y in Zeilen(x)) yield return y; }
    private static int Zahl(string m) => int.Parse(new string(m.Where(char.IsDigit).ToArray()), System.Globalization.CultureInfo.InvariantCulture);

    [Pruefung]
    public static void VF1_Reine_Abstiege_stehen_hinauf_nirgends_zur_Wahl()
    {
        var kern = KletterHilfe.Neu(7); var k = Karrierestart.Welt(kern).K; int ohne = 0, mit = 0; foreach (var b in k.Regeln.Berge.Alle) { var r = k.Fern.Routen(b.Id); if (r.Count > 0) mit++; ohne += r.Count(x => x.Id.Contains("_ABSTIEG", StringComparison.Ordinal)); Ist.Wahr(!k.Planung.Routen(k.Spieler, b.Id).Any(x => x.Contains("_ABSTIEG", StringComparison.Ordinal)), b.Id); } Console.WriteLine($"       {mit} Berge mit Routen"); Ist.Gleich(0, ohne, "Abstiege in der Auswahl");
    }

    [Pruefung]
    public static void KB28_Verschieben_bucht_die_Genehmigung_um_oder_beantragt_neu()
    {
        var kern = KletterHilfe.Neu(7); var (k, ich, fr) = Karrierestart.Welt(kern, geld: 200000); var f = Karrierestart.Plane(k, ich, Karrierestart.Pumori, Fahrtart.Expedition, fr.Append(ich).ToArray()); Genehmigt(k, f); int konto = k.Geld.Konto(ich);
        var herbst = f.Abreise.AddDays(7 * 26); var u = k.Expeditionen.WennVerschoben(f.Nr, herbst); Ist.Wahr(u is not null, "es kostet etwas und steht vorher da"); IReadOnlyList<int> nein = null!; k.Verteiler.Schritt(() => nein = k.Fahrten.Verschiebe(f, herbst)); Ist.Gleich(0, nein.Count, "alle können"); foreach (var q in k.Fragen.Offen.Where(q => q.Art == "expeditionen/umbuchen").ToArray()) k.Fragen.Beantworte(q.Nr, 0); Console.WriteLine($"       {u} {konto} auf {k.Geld.Konto(ich)}, darf los {k.Expeditionen.DarfLos(f.Nr)}"); Ist.Wahr(k.Geld.Konto(ich) < konto || !k.Expeditionen.DarfLos(f.Nr), "umgebucht oder neu beantragt");
        k.Verteiler.Schritt(() => k.Fahrten.Verschiebe(f, herbst.AddYears(1))); Ist.Wahr(!k.Expeditionen.DarfLos(f.Nr), "1965 ist Nepal zu, die alte gilt nicht");
    }
    internal static void Genehmigt(Karrierewelt k, Fahrt f) { k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(f.Nr)); for (int i = 0; i < 90 && !k.Expeditionen.DarfLos(f.Nr); i++) { foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.Art == "expeditionen/antrag" ? 0 : q.OhneAntwort); k.Weiter(1); } Ist.Wahr(k.Expeditionen.DarfLos(f.Nr), "genehmigt"); }

    [Pruefung]
    public static void OF28_Ein_gestellter_Antrag_heisst_ueberall_beantragt()
    {
        Fahrt f = null!; var t = Auf(kern => { var (k, ich, fr) = Karrierestart.Welt(kern, geld: 200000); f = Karrierestart.Plane(k, ich, Karrierestart.Pumori, Fahrtart.Expedition, fr.Append(ich).ToArray()); return k; }); var k = t.Kern.Karrierewelt!; int nr = f.Nr;
        t.Zeig(Karriereseitennamen.Vorhaben); Druecke(t, Knoepfe(t.Werte).First(x => x["id"]!.GetValue<string>().EndsWith(nr.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal))["id"]!.GetValue<string>()); Ist.Gleich(Karriereseitennamen.Fahrt, t.Seite, "die Fahrt"); Ist.Gleich("Still missing", Zeile(t, "Permit"), "vorher");
        k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(nr)); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.Art == "expeditionen/antrag" ? 0 : q.OhneAntwort); Ist.Wahr(k.Expeditionen.AntragLaeuft(nr), "er läuft"); t.Zeig(Karriereseitennamen.Fahrt); var alle = Zeilen(t.Werte).Where(z => z["name"]!.GetValue<string>() == "Permit").Select(z => z["wert"]!.GetValue<string>()).ToArray(); Console.WriteLine("       " + string.Join(" | ", alle)); Ist.Wahr(alle.Count(x => x.StartsWith("Applied", StringComparison.Ordinal)) == 2, "links und rechts dasselbe"); Ist.Wahr(!Knoepfe(t.Werte).Any(x => x["id"]!.GetValue<string>() == "antrag"), "kein zweiter Antrag");
        t.Zeig(Karriereseitennamen.Leiten); string weg = t.Werte["weg"]!.ToJsonString(); Ist.Wahr(weg.Contains("Permit applied for", StringComparison.Ordinal), weg); t.Zeig(Karriereseitennamen.Genehmigung); Ist.Wahr(t.Werte.ToJsonString().Contains("applied for, answer", StringComparison.Ordinal) && !Knoepfe(t.Werte).Any(x => x["id"]!.GetValue<string>() == "antrag"), "auch auf der Seite Genehmigungen");
    }

    [Pruefung]
    public static void OF29_Eine_Fahrt_kostet_ueberall_dasselbe()
    {
        foreach (string berg in new[] { "Zugspitze", "Eiger", "Pumori" })
        {
            var t = Auf(kern => Karrierestart.Welt(kern, geld: 200000).K); var k = t.Kern.Karrierewelt!; int ich = k.Spieler; t.Zeig(Karriereseitennamen.Vorhaben); Druecke(t, "neu"); t.Klick("suchen", ("text", berg)); Druecke(t, "berg0"); Ist.Gleich(berg, t.Werte["titel"]!.GetValue<string>(), "der Berg"); for (int n = berg == "Pumori" ? 3 : berg == "Eiger" ? 1 : 0; n > 0; n--) Druecke(t, Knoepfe(t.Werte).First(x => x["id"]!.GetValue<string>().StartsWith("mit", StringComparison.Ordinal) && (x["text"] ?? x["name"])?.GetValue<string>() is "Take along" && x["grund"]!.GetValue<string>().Length == 0)["id"]!.GetValue<string>());
            int geplant = Zahl(Zeile(t, "Cost")); Console.WriteLine("       Plan: " + string.Join(" | ", Zeilen(t.Werte).Take(16).Select(z => z["name"] + " " + z["wert"])) + " | " + ((JsonArray)t.Werte["bloecke"]!).First(b => b!["id"]!.GetValue<string>() == "wer")!["titel"]); Druecke(t, "planen"); int dann = Zahl(Zeile(t, "For you")); Console.WriteLine($"       {berg}: {geplant} beim Planen, {dann} auf der Seite der Fahrt: " + string.Join(", ", ((JsonArray)t.Werte["bloecke"]!).First(b => b!["id"]!.GetValue<string>() == "kosten")!["zeilen"]!.AsArray().Select(z => z!["name"] + " " + z["wert"]))); Ist.Gleich(geplant, dann, berg);
            if (berg == "Pumori") continue; var f = k.Fahrten.Von(ich).First(); Bis(k, f, Fahrtstand.AmBerg); k.FolgeDemBerg(f.BergBis); t.Kern.KarriereVomBerg(Bergergebnis.Umgekehrt); Bis(k, f, Fahrtstand.Vorbei); Console.WriteLine($"       bezahlt " + string.Join(", ", k.Geld.Buchungen(ich).Where(x => x.Betrag < 0).TakeLast(8).Select(x => $"{x.Was} {x.Betrag} {x.Tag}")));
        }
    }

    [Pruefung]
    public static void OF30_Fuer_eine_Fahrt_gibt_es_nur_eine_Frist()
    {
        var kern = KletterHilfe.Neu(7); var (k, ich, fr) = Karrierestart.Welt(kern, geld: 200000); var f = Karrierestart.Plane(k, ich, Karrierestart.Pumori, Fahrtart.Expedition, fr.Append(ich).ToArray()); k.Verteiler.Schritt(() => k.Fahrten.Verschiebe(f, f.Abreise.AddDays(14))); var bis = k.Expeditionen.AntragBis(f.Nr)!.Value; Ist.Gleich(bis, k.Expeditionen.Fristen(f.Nr).First(x => x.Art == Fristart.Genehmigung).Bis, "Fristen"); var z = k.Expeditionen.Genehmigungszeiten(ich, f.Ziel, f.Leute.Count, 4, f.Abreise); Ist.Wahr(z.Any(x => x.Ab == f.Abreise), "die Saison der Fahrt nennt ihren Tag");
        while (k.Heute <= bis) { k.Weiter(1); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); if (f.Stand != Fahrtstand.Geplant) break; } Console.WriteLine($"       {bis}, danach {k.Expeditionen.AntragBis(f.Nr)}, Abreise {f.Abreise} {f.Stand}"); if (f.Stand == Fahrtstand.Geplant && !k.Expeditionen.DarfLos(f.Nr)) Ist.Wahr(k.Expeditionen.AntragBis(f.Nr) >= k.Heute || f.Abreise.AddMonths(-k.Expeditionen.Genehmigung(f.Leiter, f.Ziel, f.Abreise, f.Leute.Count).VorlaufMonate) < k.Heute, "danach der letzte Tag des Landes");
    }

    private static string Alles(GanzeTour t) => t.Werte.ToJsonString(new System.Text.Json.JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
    private static JsonObject? Knopf_(GanzeTour t, string anfang) => Knoepfe(t.Werte).FirstOrDefault(x => x["id"]!.GetValue<string>().StartsWith(anfang, StringComparison.Ordinal));

    [Pruefung]
    public static void VF10_Ein_Ziel_ohne_Hoehe_zeigt_keine_null_Meter()
    {
        var t = Auf(kern => Karrierestart.Welt(kern, geld: 200000).K); var k = t.Kern.Karrierewelt!; int ohne = 0; var l = k.Regeln.Berge.Alle.Where(b => b.Hoehe <= 0).ToArray(); Console.WriteLine($"       {l.Length} ohne Höhe: " + string.Join(", ", l.Take(5).Select(b => b.Name))); Ist.Wahr(l.Length < 30, "nur Ziele ohne Gipfel");
        foreach (var b in l.Take(4)) { t.Zeig(Karriereseitennamen.Vorhaben); Druecke(t, "neu"); t.Klick("suchen", ("text", b.Name)); if (Alles(t).Contains("\"0 m\"", StringComparison.Ordinal) || Alles(t).Contains("\"0 m,", StringComparison.Ordinal)) { ohne++; Console.WriteLine("       " + b.Name); } }
        Ist.Gleich(0, ohne, "0 m");
    }

    [Pruefung]
    public static void VF11_Nach_Suedamerika_nur_mit_Schiff_oder_Flug_nach_Alaska_mit_Faehre()
    {
        var kern = KletterHilfe.Neu(7); var (k, ich, _) = Karrierestart.Welt(kern); var r = new MountainMaster.Kern.Karriere.Zeit.Reiseregeln(k.Regeln.Daten); var tag = new DateOnly(1963, 6, 1); int landweg = 0, gar = 0, zahl = 0; var nur = new HashSet<string>();
        foreach (var o in new[] { "Denver", "New York", "Mexiko-Stadt", "Lima", "Santiago", "Anchorage", "München" }) if (r.Heimat(o) is { } a) foreach (var b in k.Regeln.Berge.Alle)
        {
            var p = new MountainMaster.Kern.Karriere.Zeit.Reisepunkt(b.Name, b.Laender[0], b.Breite, b.Laenge); string von = r.Landmasse(a), nach = r.Landmasse(p); if (von == nach || !(new[] { von, nach }.Contains("Südamerika") || new[] { von, nach }.Contains("Alaska"))) continue; var l = r.Angebote(a, p, tag); zahl++; if (l.Count == 0) { gar++; Console.WriteLine($"       {o} nach {b.Name}: nichts"); continue; }
            if (new[] { von, nach }.Contains("Südamerika")) { foreach (var x in l) nur.Add(x.Art.ToString()); if (l.Any(x => x.Art is not (Reiseart.Schiff or Reiseart.Flugzeug))) { landweg++; if (landweg < 5) Console.WriteLine($"       {o} nach {b.Name}: {string.Join(", ", l.Select(x => x.Art))}"); } }
        }
        Console.WriteLine($"       {zahl} Wege, nach Südamerika: {string.Join(", ", nur)}"); Ist.Gleich(0, landweg, "über Land"); Ist.Gleich(0, gar, "kein Weg"); var den = r.Heimat("Denver")!; var denali = k.Regeln.Berge.Alle.First(b => b.Name == "Denali"); Ist.Gleich(1, r.Faehren(den, new("Denali", "USA", denali.Breite, denali.Laenge))!.Value, "eine Fähre nach Alaska");
    }

    [Pruefung]
    public static void OF2_OF3_Gesperrtes_3D_und_warum_er_keine_Zeit_hat()
    {
        var t = Auf(kern => { var (k, ich, fr) = Karrierestart.Welt(kern, geld: 200000); Karrierestart.Plane(k, ich, Karrierestart.Pumori, Fahrtart.Expedition, fr.Append(ich).ToArray()); return k; }); var k = t.Kern.Karrierewelt!; var f = k.Fahrten.Von(k.Spieler).First();
        t.Zeig(Karriereseitennamen.Vorhaben); Druecke(t, "neu"); t.Klick("suchen", ("text", "Zugspitze")); Druecke(t, "berg0"); string Route() => Zeilen(t.Werte).First(z => z["name"]!.GetValue<string>() == "Route").ToJsonString(); Console.WriteLine("       " + Route()); bool sperre = Route().Contains("No 3D view", StringComparison.Ordinal); Ist.Wahr(sperre != Route().Contains("in_3d", StringComparison.Ordinal), "Knopf oder Grund");
        for (int i = 0; i < 24 && !Alles(t).Contains(k.Kern.Texte.Hole("karriere_tour.schon_weg"), StringComparison.Ordinal); i++) { var z = (JsonObject)Zeilen(t.Werte).First(x => x["name"]!.GetValue<string>() == "Month"); t.Klick("zeile_aendern", ("zeile", z["id"]!.GetValue<string>()), ("richtung", 1)); } Console.WriteLine($"       {f.Abreise} bis {f.Rueckkehr} {f.Stand}: " + string.Join(" | ", Zeilen(t.Werte).Select(z => z["name"] + " " + z["wert"]))); Ist.Wahr(Alles(t).Contains(k.Kern.Texte.Hole("karriere_tour.schon_weg"), StringComparison.Ordinal), "er sagt, dass er dann weg ist"); Ist.Wahr(!Alles(t).Contains(k.Kern.Texte.Hole("karriere_planung.fehlt_zeit"), StringComparison.Ordinal), "nicht irgendein anderer Grund");
    }

    [Pruefung]
    public static void SF5_Gemeinsam_los_zeigt_erst_wohin_und_wann()
    {
        var kern = KletterHilfe.Neu(7); var (k, ich, fr) = Karrierestart.Welt(kern, geld: 20000); int wer = fr[0]; var m = typeof(MountainMaster.Kern.Karriere.Beziehungen.Beziehungsthema).GetMethod("GehtMitIhmLos", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!; k.Verteiler.Schritt(() => m.Invoke(k.Beziehungen, new object[] { wer }));
        Ist.Gleich(0, k.Fahrten.Von(ich).Count, "noch nichts ausgemacht"); var q = k.Fragen.Offen.FirstOrDefault(x => x.Art == "beziehungen/tour_zu_zweit"); Ist.Wahr(q is not null, "erst die Frage"); Console.WriteLine("       " + kern.Texte.Hole(q!.Text)); k.Fragen.Beantworte(q.Nr, 1); Ist.Gleich(0, k.Fahrten.Von(ich).Count, "lieber nicht");
        k.Verteiler.Schritt(() => m.Invoke(k.Beziehungen, new object[] { wer })); q = k.Fragen.Offen.First(x => x.Art == "beziehungen/tour_zu_zweit"); k.Fragen.Beantworte(q.Nr, 0); var f = k.Fahrten.Von(ich).Single(); Ist.Wahr(f.Leute.Contains(wer) && f.Leute.Contains(ich), "beide dabei"); Ist.Wahr(kern.Texte.Hole(q.Text).Contains(k.Regeln.Berge[f.Ziel].Name, StringComparison.Ordinal), "derselbe Berg");
    }

    [Pruefung]
    public static void SF14_Keiner_kann_vorsteigen_steht_schon_beim_Planen()
    {
        var kern = KletterHilfe.Neu(7); var (k, ich, fr) = Karrierestart.Welt(kern); string eiger = k.Regeln.Berge.Alle.First(b => b.Name == "Eiger").Id; int ja = 0, nein = 0; foreach (var r in k.Fern.Routen(eiger)) { bool kann = k.Planung.KannVor(new[] { ich }, eiger, r.Id); if (kann) ja++; else nein++; if (r.Fels <= 2 && r.Eis <= 2) Ist.Wahr(kann, r.Name); } Console.WriteLine($"       {ja} Routen gehen, {nein} nicht"); var anfaenger = k.Bestand.Lebende.Where(p => p.Art == Personenart.Kletterer).MinBy(p => k.Leute.Koennen(p.Nummer, Faehigkeit.Fels) + k.Leute.Koennen(p.Nummer, Faehigkeit.Eis))!;
        var schwer = k.Fern.Routen(eiger).MaxBy(r => Math.Max(r.Fels, r.Eis))!; Console.WriteLine($"       {schwer.Name} {schwer.Fels}/{schwer.Eis}, {k.Leute.Koennen(anfaenger.Nummer, Faehigkeit.Fels):0.0}/{k.Leute.Koennen(anfaenger.Nummer, Faehigkeit.Eis):0.0}"); Ist.Wahr(!k.Planung.KannVor(new[] { anfaenger.Nummer }, eiger, schwer.Id), "der Schwächste kommt die schwerste nicht hinauf");
    }

    [Pruefung]
    public static void KB19_Freies_Gepaeck_zaehlt_bei_jedem_Leiter()
    {
        var kern = KletterHilfe.Neu(7); var (k, ich, fr) = Karrierestart.Welt(kern, geld: 200000); var tag = k.Heute.AddMonths(9); double luft = k.Regeln.Daten["geld"].GetProperty("fahrt").GetProperty("uebergepaeck_kg").GetDouble() / 4 * k.Zeit.Fracht(fr[0], Karrierestart.Pumori, tag, false).JeKg; int mehr = k.Zeit.GepaeckMehr(fr[0], Karrierestart.Pumori, tag, luft, 4); var w = k.Zeit.Reisearten(fr[0], Karrierestart.Pumori, tag); Console.WriteLine($"       {mehr} M gegen {luft * 4:0} M im Flugzeug, {w.Count} Arten"); Ist.Wahr(mehr <= 0, "das Flugzeug ist das Teuerste");
        var (a, b) = (k.Zeit.GepaeckMehr(fr[0], Karrierestart.Pumori, tag, luft, 1), k.Zeit.GepaeckMehr(fr[0], Karrierestart.Pumori, tag, luft, 2)); Ist.Gleich(a * 2, b, "je Kopf");
    }

    [Pruefung]
    public static void KB21_Das_Gepaeck_kann_allein_zum_Berg_fliegen()
    {
        var kern = KletterHilfe.Neu(7); var (k, ich, fr) = Karrierestart.Welt(kern, geld: 200000); var tag = new DateOnly(1975, 4, 1); var l = k.Regeln.Berge.Alle.Select(b => (b.Name, b.Id, M: k.Zeit.Materialflug(ich, b.Id, tag, 360, 2000))).Where(x => x.M is not null).ToArray(); Console.WriteLine($"       {l.Length} Berge: " + string.Join(", ", l.Take(6).Select(x => $"{x.Name} {x.M!.Fluege} mal {x.M.Preis} statt {x.M.Spart} {x.M.An}"))); Ist.Wahr(l.Length > 0, "es gibt welche"); Ist.Wahr(l.All(x => x.M!.An == x.M.Preis < x.M.Spart), "jeder nimmt das Billigere");
    }

    [Pruefung]
    public static void KB22_Alle_Lebenstraeume_stehen_zur_Wahl()
    {
        var t = Auf(kern => Karrierestart.Welt(kern, geld: 200000).K); var k = t.Kern.Karrierewelt!; t.Zeig(Karriereseitennamen.Vorhaben); if (Knopf_(t, "traum_anders") is not null) Druecke(t, "traum_anders"); Druecke(t, "alle"); int n = k.Planung.AlleTraeume(k.Spieler).Count; Console.WriteLine($"       {n} Ziele, {k.Planung.AlleTraeume(k.Spieler).Count(x => x.Geht)} gehen: " + string.Join(", ", Zeilen(t.Werte).Take(5).Select(z => z["name"]))); Ist.Gleich(100, n, "Lebensträume"); Ist.Gleich(0, t.Kern.Texte.Fehlende.Count(x => x.Contains("gruppe", StringComparison.Ordinal)), "Gruppen haben Namen");
        t.Klick("suchen", ("text", "Everest")); int treffer = Zeilen(t.Werte).Count(z => z["name"]!.GetValue<string>().Contains("Everest", StringComparison.Ordinal)); Ist.Wahr(treffer > 1, "gefunden"); var id = Knoepfe(t.Werte).First(x => x["id"]!.GetValue<string>().StartsWith("nimm", StringComparison.Ordinal) && (x["grund"]?.GetValue<string>() ?? "").Length == 0)["id"]!.GetValue<string>(); Druecke(t, id); Ist.Gleich(id[4..], k.Planung.Lebenstraum(k.Spieler)!.Nr.ToString(System.Globalization.CultureInfo.InvariantCulture), "der Traum");
    }

    [Pruefung]
    public static void KC27_Fragen_braucht_Vorlauf_und_die_Antwort_kommt_spaeter()
    {
        var kern = KletterHilfe.Neu(7); var (k, ich, fr) = Karrierestart.Welt(kern, geld: 200000); string eiger = k.Regeln.Berge.Alle.First(b => b.Name == "Eiger").Id; var ab = k.Heute.AddDays(60); Ist.Gleich(ab.AddDays(-28), k.Planung.FragenBis(eiger, ab, ab.AddDays(10)), "vier Wochen"); Ist.Gleich(ab.AddDays(-2), k.Planung.FragenBis(eiger, ab, ab.AddDays(3)), "fürs Wochenende zwei Tage"); Ist.Gleich(ab.AddMonths(-6), k.Planung.FragenBis(Karrierestart.Pumori, ab, ab.AddDays(60)), "sechs Monate");
        var wer = k.Planung.WerKaemeMit(ich, eiger, "", ab, ab.AddDays(12)).Where(m => m.Ja).Select(m => m.Wer).ToArray(); if (wer.Length == 0) { Console.WriteLine("       keiner kommt mit"); return; } Fahrt f = null!; k.Verteiler.Schritt(() => f = k.Planung.Plane(ich, new Tourvorschlag(Vorhabenart.Tour, eiger, "", ab, 5, 0, new[] { wer[0] }))!); if (!f.Leute.Contains(wer[0])) return; var am = k.Planung.AntwortAm(f.Nr, wer[0]); Console.WriteLine($"       Antwort {am}"); Ist.Wahr(am > k.Heute, "nicht sofort"); while (k.Heute <= am) { foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); k.Weiter(1); } Ist.Wahr(k.Planung.AntwortAm(f.Nr, wer[0]) is null, "dann ist sie da");
    }

    [Pruefung]
    public static void OF38_Aus_China_plant_1963_niemand_selbst()
    {
        var kern = KletterHilfe.Neu(7); var (k, ich, _) = Karrierestart.Welt(kern); string berg = k.Regeln.Berge.Alle.First(b => b.Name == "Matterhorn").Id; var chinese = k.Bestand.Lebende.FirstOrDefault(p => p.Art == Personenart.Kletterer && p.Kletterer.Land == "CHINESE"); if (chinese is null) { Console.WriteLine("       " + string.Join(", ", k.Bestand.Lebende.Select(p => p.Kletterer.Land).Distinct())); throw new Exception("kein Chinese"); } var n = k.Expeditionen.DarfSelbstPlanen(chinese.Nummer, berg); Ist.Wahr(n is not null, "gesperrt"); Console.WriteLine("       " + kern.Texte.Hole(n!));
    }

    [Pruefung]
    public static void Verletzt_darf_man_los_und_wird_vorher_gewarnt()
    {
        var t = Auf(kern => Karrierestart.Welt(kern, geld: 200000).K); var k = t.Kern.Karrierewelt!; int ich = k.Spieler; string berg = k.Regeln.Berge.Alle.First(b => b.Name == "Zugspitze").Id; k.Verteiler.Schritt(() => k.Leute.Erkrankt(ich, Zustandsart.Handgelenk, Stufe.Mittel)); var bis = k.Leute.KrankBis(ich); Ist.Wahr(bis is not null && k.Leute.KannKlettern(ich), "er darf los"); var a = k.Planung.Auskunft(ich, berg, "", k.Heute.AddDays(10), 1)!; Ist.Wahr((a.Fehlt & Fehlt.Gesundheit) != 0, "Warnung beim Planen");
        Fahrt f = null!; k.Verteiler.Schritt(() => f = k.Planung.Plane(ich, new Tourvorschlag(Vorhabenart.Tour, berg, "", k.Heute.AddDays(10), 2, 0, Array.Empty<int>()))!); bool warnt = false; for (int i = 0; i < 12 && f.Stand == Fahrtstand.Geplant; i++) { foreach (var h in k.Weiter(1).Halte) if (h.Text?.Schluessel == "karriere_anreise.verletzt_los") { warnt = true; Console.WriteLine("       " + k.Heute + " " + t.Kern.Texte.Hole(h.Text)); } foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); } Ist.Wahr(warnt, "Warnung am Tag davor"); Ist.Wahr(f.Stand is Fahrtstand.Hinreise or Fahrtstand.AmBerg, "und trotzdem los, " + f.Stand);
    }

    [Pruefung]
    public static void SF21_OF35_Namen_haben_genau_einen_Artikel()
    {
        Ist.Gleich("the Bernese Alps", Bergartikel.Mit("Bernese Alps", "the"), "Gebirge"); Ist.Gleich("the South Col Route", Bergartikel.Mit("the South Col Route", "the"), "nicht doppelt"); Ist.Gleich("Munich", Bergartikel.Mit("Munich", "the"), "Stadt");
    }

    [Pruefung]
    public static void OF14_OF34_Hoehen_stehen_in_der_gewaehlten_Einheit()
    {
        var kern = KletterHilfe.Neu(7); var t = kern.Texte; var alt = t.InFuss; try { t.InFuss = () => true; string fuss = t.Hole("karriere_ruhm.news_hoechsterpunkt", new Dictionary<string, string> { ["wer"] = "Anna", ["ziel"] = "K2", ["hoehe"] = "8000", ["leute"] = "2", ["jahr"] = "1963" }); Console.WriteLine("       " + fuss); Ist.Wahr(fuss.Contains("26,247 ft", StringComparison.Ordinal) && !fuss.Contains(" m", StringComparison.Ordinal), fuss); } finally { t.InFuss = alt; }
        string meter = t.Hole("karriere_ruhm.news_hoechsterpunkt", new Dictionary<string, string> { ["wer"] = "Anna", ["ziel"] = "K2", ["hoehe"] = "8000", ["leute"] = "2", ["jahr"] = "1963" }); Console.WriteLine("       " + meter); Ist.Wahr(meter.Contains("8,000 m", StringComparison.Ordinal), meter); string ort = t.Hole("seite.spiel_ort_hoehe", new Dictionary<string, string> { ["ort"] = "Schneibstein", ["hoehe"] = "1,770 m" }); Ist.Wahr(ort != "Schneibstein, 1,770 m", ort);
    }

    [Pruefung]
    public static void OF26_Solange_eine_Frage_offen_ist_laeuft_keine_Zeit_OF31_Zeitung_am_Anfang()
    {
        var t = Auf(kern => Karrierestart.Welt(kern, geld: 20000).K); var k = t.Kern.Karrierewelt!; t.Zeig(Karriereseitennamen.Welt); Ist.Wahr(Alles(t).Contains(t.Kern.Texte.Hole("karriere_zeitung.noch_keine"), StringComparison.Ordinal), "die Zeitung sagt, wann sie kommt");
        k.Verteiler.Schritt(() => k.Fragen.Stelle("planung/traum", TextRef.Von("karriere_planung.frage_traum"), new[] { TextRef.Von("karriere_planung.ohne_traum") }, 0, 0, k.Heute.AddDays(5))); t.Zeig(Karriereseitennamen.Zuhause); var tag = k.Heute; t.Klick("weiter", ("tage", 1)); Ist.Wahr(k.Heute > tag || t.Hier == Karriereseitennamen.Frage || t.Kern.Ablauf.Offen == Karriereseitennamen.Frage, "weiter oder die Frage: " + t.Hier); if (t.Kern.Ablauf.Offen == Karriereseitennamen.Frage) { var da = k.Heute; try { t.Klick("weiter", ("tage", 7)); } catch (Exception) { /* die Seite der Frage kennt den Knopf nicht */ } Ist.Gleich(da, k.Heute, "unter der Frage steht die Zeit"); }
    }
}
