using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Seiten.Karriere;

namespace MountainMaster.Tests.Seiten;

/// <summary>Die Seiten aus WM-SEITEN Teil D, über ihre Knöpfe bedient: Man kommt hin und zurück, Ansehen ändert nichts, und jeder Knopf tut, was er sagt.</summary>
public static class LebensseitenTests
{
    private static readonly string[] Meine = { Karriereseitennamen.Welt, Karriereseitennamen.Ausruestung, Karriereseitennamen.Woche, Karriereseitennamen.Arbeit, Karriereseitennamen.Wohnung, Karriereseitennamen.Familie, Karriereseitennamen.Tagebuch, Karriereseitennamen.Post, Karriereseitennamen.Kalender, Karriereseitennamen.Zeitung, Karriereseitennamen.Genehmigung, Karriereseitennamen.Leiten, Karriereseitennamen.Verein, Karriereseitennamen.Halle, Karriereseitennamen.Mentor };

    private static GanzeTour Neu(int nr, string was = "klein") => new(nr, k => Karrierestart.Bringe(k, was));
    private static void Weg(GanzeTour t) { for (int i = 0; i < 20 && t.Drueber == Karriereseitennamen.Frage; i++) t.Klick("schliessen"); }
    private static void Auf(GanzeTour t, string seite) { t.Zeig(seite); Weg(t); Ist.Gleich(seite, t.Drueber ?? t.Seite, "aufgeschlagen"); }
    private static IEnumerable<JsonObject> Knoepfe(GanzeTour t)
    {
        var w = t.Werte; IEnumerable<JsonNode?> L(JsonNode? n) => n as JsonArray ?? new JsonArray(); foreach (var k in L(w["reiter"]).Concat(L(w["oben"]))) yield return k!.AsObject();
        foreach (var b in L(w["bloecke"])) { if (b!["hin"] is JsonObject h) yield return h; foreach (var k in L(b["knoepfe"]).Concat(L(b["wahl"]).SelectMany(x => L(x!["knoepfe"]))).Concat(L(b["zeilen"]).SelectMany(z => L(z!["knoepfe"]).Append(z["klick"])))) if (k is JsonObject o) yield return o; }
    }
    private static string Id(JsonObject k) => k["id"]!.GetValue<string>();
    private static bool Geht(JsonObject k) => k["grund"]!.GetValue<string>().Length == 0;
    private static void Druecke(GanzeTour t, string id) { Weg(t); var k = Knoepfe(t).FirstOrDefault(k => Id(k) == id) ?? throw new PruefungFehlt($"{t.Seite}: kein Knopf {id}, nur " + string.Join(", ", Knoepfe(t).Select(Id))); Ist.Gleich("", k["grund"]!.GetValue<string>(), $"{t.Seite}: {id} geht"); t.Klick("knopf", ("id", id)); }
    private static string Stand(GanzeTour t) => System.Text.Json.JsonSerializer.Serialize(t.Kern.Speicherstand().Stand.Where(x => x.Key is not ("seite" or "ueber" or "teile")).ToDictionary(x => x.Key, x => x.Value?.ToJsonString()));
    private static void Gleich(string vorher, string n, string wo) { if (n == vorher) return; int i = 0; while (i < Math.Min(n.Length, vorher.Length) && n[i] == vorher[i]) i++; throw new PruefungFehlt($"{wo} hat den Spielstand geändert, {vorher[Math.Max(0, i - 120)..Math.Min(vorher.Length, i + 60)]} statt {n[Math.Max(0, i - 120)..Math.Min(n.Length, i + 60)]}"); }

    /// <summary>Jede Seite öffnen, alle Reiter und Zeilen durchsehen und wieder gehen. Danach ist die Welt dieselbe.</summary>
    [Pruefung]
    public static void Oeffnen_und_Verlassen_aendert_den_Spielstand_nicht()
    {
        foreach (string was in new[] { "klein", "tour" })
        {
            using var t = Neu(11, was); Weg(t); string vorher = Stand(t); int n = 0;
            foreach (string s in Meine)
            {
                Auf(t, s); Gleich(vorher, Stand(t), $"{was}: {s}"); foreach (string id in Knoepfe(t).Where(Geht).Select(Id).Where(NurAnsehen).Distinct().OrderBy(x => x.StartsWith("nur_", StringComparison.Ordinal) || x.StartsWith("wo_", StringComparison.Ordinal) ? 1 : 0).Take(40).ToArray()) { if (!Knoepfe(t).Any(k => Id(k) == id && Geht(k))) continue; Druecke(t, id); n++; if (t.Seite != s || t.Drueber is not null) Auf(t, s); } Gleich(vorher, Stand(t), $"{was}: durchsehen von {s}");
                Weg(t); if (t.Werte["zurueck"]!.GetValue<string>().Length > 0) { t.Klick("zurueck"); Ist.Wahr(t.Seite != s, $"{s} hat einen Weg zurück"); Gleich(vorher, Stand(t), $"{was}: zurück von {s}"); }
            }
            Ist.Wahr(n > 30, $"{n} Knöpfe zum Ansehen"); Console.WriteLine($"  {was}: {n} Knöpfe angesehen");
        }
    }
    /// <summary>Knöpfe, die nur etwas zeigen: Reiter, Filter, Zeilen und der Weg auf eine andere Seite.</summary>
    private static bool NurAnsehen(string id) => new[] { "nur_", "blatt_", "jahr", "teil_", "wo_", "zu_", "berg", "route_", "ort", "p", "alt_", "geschichte", "kredit", "buecher", "seiten", "q", "a0", "a1", "fahrt", "w" }.Any(a => id.StartsWith(a, StringComparison.Ordinal)) && !id.StartsWith("plan", StringComparison.Ordinal) && !id.StartsWith("wort_", StringComparison.Ordinal) && !id.StartsWith("weg", StringComparison.Ordinal) && !id.StartsWith("wieder", StringComparison.Ordinal);

    /// <summary>Jeder Knopf auf jeder Seite, der nicht gesperrt ist, lässt sich drücken, und danach steht wieder eine Seite da.</summary>
    [Pruefung]
    public static void Jeder_Knopf_geht()
    {
        int n = 0; foreach (string s in Meine.Append(Karriereseitennamen.Berg))
        {
            using var t = Neu(12); Weg(t); if (s == Karriereseitennamen.Berg) { Auf(t, Karriereseitennamen.Welt); t.Klick("suchen", ("text", "Eiger")); Druecke(t, "berg_" + Karrierestart.Eiger); } else Auf(t, s); var schon = new HashSet<string>();
            while (schon.Count < 60 && Knoepfe(t).Where(Geht).Select(Id).OrderBy(x => x.StartsWith("nur_", StringComparison.Ordinal) || x.StartsWith("wo_", StringComparison.Ordinal) ? 1 : 0).FirstOrDefault(id => !schon.Contains(id) && id is not ("absagen" or "in_3d")) is { } id)
            {
                schon.Add(id); n++; for (int i = 0; i < 2 && t.Seite == s && t.Drueber is null && Knoepfe(t).Any(k => Id(k) == id && Geht(k)); i++) Druecke(t, id);
                if (t.Drueber is not null and not Karriereseitennamen.Frage) foreach (string unten in Knoepfe(t).Where(Geht).Select(Id).Take(5).ToArray()) if (t.Drueber is not null && Knoepfe(t).Any(k => Id(k) == unten && Geht(k))) { Druecke(t, unten); n++; }
                if (t.Seite != s || t.Drueber is not null) { if (s == Karriereseitennamen.Berg) { Auf(t, Karriereseitennamen.Welt); t.Klick("suchen", ("text", "Eiger")); Druecke(t, "berg_" + Karrierestart.Eiger); } else Auf(t, s); }
            }
            Console.WriteLine($"  {s}: {schon.Count}");
        }
        Ist.Wahr(n > 150, $"{n} Knöpfe");
    }

    [Pruefung]
    public static void Kaufen_wohnen_arbeiten_und_die_Woche()
    {
        using var t = Neu(13); Weg(t); var k = t.Kern.Karrierewelt!; int ich = k.Spieler, geld;
        Auf(t, Karriereseitennamen.Woche); Druecke(t, "feld4_0"); Druecke(t, "w1"); var vorher = k.Kalender.Woche[4]; Ist.Wahr(vorher.Erste.Angabe != "ice_climbing", "noch nicht übernommen"); Druecke(t, "behalten"); Ist.Gleich("ice_climbing", k.Kalender.Am(k.Heute.AddDays(((int)DayOfWeek.Friday - (int)k.Heute.DayOfWeek + 7) % 7 + 7)).Erste.Angabe, "am Freitag jetzt Eis");
        Ist.Wahr(Knoepfe(t).Any(x => x["grund"]!.GetValue<string>() == t.Kern.Texte.Hole("karriere_woche.kein_buch")), "schreiben geht nur mit einem Buchvertrag");
        Auf(t, Karriereseitennamen.Wohnung); geld = k.Geld.Konto(ich); Druecke(t, "auto_Motorrad"); Ist.Gleich(geld, k.Geld.Konto(ich), "erst nach der Rückfrage"); Druecke(t, "auto_Motorrad"); Ist.Wahr(k.Geld.Konto(ich) < geld, "das Motorrad kostet etwas");
        Auf(t, Karriereseitennamen.Ausruestung); string weg = Knoepfe(t).Where(Geht).Select(Id).First(x => x.StartsWith("verkaufen_", StringComparison.Ordinal)); geld = k.Geld.Konto(ich); Druecke(t, weg); Ist.Wahr(k.Geld.Konto(ich) > geld, "verkauft bringt Geld"); Druecke(t, "teil_" + weg["verkaufen_".Length..]); string kauf = Knoepfe(t).Where(Geht).Select(Id).First(x => x.StartsWith("kauf", StringComparison.Ordinal)); geld = k.Geld.Konto(ich); Druecke(t, kauf); Ist.Wahr(k.Geld.Konto(ich) < geld, "und neu kaufen kostet");
        Auf(t, Karriereseitennamen.Arbeit); Druecke(t, "kredit"); Ist.Gleich(Karriereseitennamen.Kredit, t.Drueber, "der Kredit ist ein Blatt über der Seite"); t.Klick("zurueck"); Ist.Wahr(t.Drueber is null && t.Seite == Karriereseitennamen.Arbeit, "und geht wieder zu"); Druecke(t, "buecher"); Ist.Gleich(Karriereseitennamen.Buecher, t.Drueber, "Bücher und Filme auch"); t.Klick("zurueck");
    }

    [Pruefung]
    public static void Post_und_Genehmigung()
    {
        using var t = Neu(14); Weg(t); var k = t.Kern.Karrierewelt!; int ich = k.Spieler; Auf(t, Karriereseitennamen.Post); var q = k.Fragen.Offen.First(q => q.Art == "planung/mitkommen"); Druecke(t, "q" + q.Nr); Ist.Wahr(t.Werte["brief"] is JsonObject, t.Seite + t.Drueber + t.Werte.ToJsonString()[..300]); string brief = t.Werte["brief"]!["text"]!.GetValue<string>(); Ist.Wahr(!brief.Contains(k.Bestand[q.Von].Name, StringComparison.Ordinal), "der Brief ist in der Ichform: " + brief); Druecke(t, "antwort1"); Ist.Wahr(k.Fragen.Finde(q.Nr) is null, "beantwortet");
        k.Verteiler.Schritt(() => k.Beziehungen.Notiere(k.Beziehungen.Freunde(ich)[0], TextRef.Von("karriere_ruhm.post_tot", ("name", "X")))); Auf(t, Karriereseitennamen.Post); Ist.Wahr(!t.Werte.ToJsonString().Contains("post_tot", StringComparison.Ordinal), "Todesnachrichten stehen im Tagebuch, nicht in der Post");
        Auf(t, Karriereseitennamen.Genehmigung); var f = k.Fahrten.Von(ich).First(f => f.Ziel == Karrierestart.Pumori); var g = k.Expeditionen.Genehmigung(ich, f.Ziel, f.Abreise, f.Leute.Count); Console.WriteLine($"  Pumori {f.Abreise}: {g.Stand}"); string text = t.Werte["bloecke"]!.ToJsonString(); Ist.Wahr(k.Expeditionen.Sperren(ich) is not null && text.Contains("\"ohne\""), "wie es ohne geht, steht dabei");
    }
}
