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
        var herbst = f.Abreise.AddDays(7 * 26); var u = k.Expeditionen.WennVerschoben(f.Nr, herbst); Ist.Wahr(u is not null, "es kostet etwas und steht vorher da"); IReadOnlyList<int> nein = null!; k.Verteiler.Schritt(() => nein = k.Fahrten.Verschiebe(f, herbst)); Ist.Gleich(0, nein.Count, "alle können"); Console.WriteLine($"       {u} {konto} auf {k.Geld.Konto(ich)}, darf los {k.Expeditionen.DarfLos(f.Nr)}"); Ist.Wahr(k.Geld.Konto(ich) < konto || !k.Expeditionen.DarfLos(f.Nr), "umgebucht oder neu beantragt");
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
}
