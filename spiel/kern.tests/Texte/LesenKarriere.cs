using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Seiten.Karriere;
using MountainMaster.Tests.Karriere.Expeditionen;
using MountainMaster.Tests.Karriere.Fix11;
using MountainMaster.Tests.Seiten;

namespace MountainMaster.Tests.Lesezeug;

/// <summary>Spielt fünf Jahre einer Karriere über die Seiten und druckt alles, was dort neu dasteht, zum Lesen am Stück (TEXTE 3). Mit Familie, Beruf, Einladungen, Reisen, einer Expedition und am Ende dem Tod. Auf Deutsch spielt eine Frau. Aufruf: lesen --nur karriere, dazu --saat und --sprache.</summary>
internal static class LesenKarriere
{
    private static readonly string[] Blaetter = { Karriereseitennamen.Zuhause, "karriere_arbeit", "karriere_familie", Karriereseitennamen.Welt, "karriere_zeitung", "karriere_post", Karriereseitennamen.Kalender, "karriere_woche", "karriere_mentor", Karriereseitennamen.Leute, Karriereseitennamen.Vorhaben, Karriereseitennamen.Tour, Karriereseitennamen.Fahrt, Karriereseitennamen.Leiten, Karriereseitennamen.Anreise, "karriere_ausruestung", "karriere_wohnung", "karriere_buecher", "karriere_verein", "karriere_tagebuch" };

    public static void Lauf(int saat, string sprache, TextWriter aus)
    {
        GanzeTour.LadeJe = int.MaxValue; int ich = 0; int[] freunde = Array.Empty<int>(); var r = new Random(saat); var gesehen = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal); var mal = new Dictionary<string, int>(StringComparer.Ordinal);
        using var t = new GanzeTour(saat, kern =>
        {
            kern.Texte.WaehleSprache(sprache); (var k, ich, freunde) = Karrierestart.Welt(kern, Berufe.Handwerk, 30000, 6, saat, 200);
            if (sprache == "de") { var x = k.Bestand[ich].Kletterer; (x.Frau, x.Vorname) = (true, "Anna"); }
            int paar = k.Bestand.Lebende.First(p => p.Kletterer.Frau != k.Bestand[ich].Kletterer.Frau && p.Nummer != ich && !freunde.Contains(p.Nummer) && k.Bestand.Alter(p.Nummer) is > 20 and < 35 && !k.Beziehungen.HatPartner(p.Nummer)).Nummer; k.Paar(ich, paar);
        });
        void Zeige(string wo)
        {
            if (!gesehen.TryGetValue(wo, out var alt)) gesehen[wo] = alt = new(StringComparer.Ordinal); var neu = new HashSet<string>(StringComparer.Ordinal); var z = new List<string>(); Sammle(t.Werte, "");
            void Sammle(JsonNode? n, string feld)
            {
                if (n is JsonObject o) { if (o.Count == 2 && o.ContainsKey("name") && o.ContainsKey("wert")) { string s = $"{o["name"]}: {o["wert"]}"; if (neu.Add(s) && !alt.Contains(s)) z.Add(s); return; } foreach (var (k, v) in o) if (k is not ("id" or "gesicht" or "art" or "seiten" or "farbe" or "kuerzel" or "karte" or "bild" or "datum" or "liste")) Sammle(v, k); }
                else if (n is JsonArray a) foreach (var v in a) Sammle(v, feld);
                else if (n is JsonValue w && w.TryGetValue<string>(out var s) && s.Length > 9 && s.Contains(' ') && neu.Add(s) && !alt.Contains(s)) z.Add(s);
            }
            gesehen[wo] = neu; if (z.Count == 0) return; foreach (string s in z) mal[s] = mal.GetValueOrDefault(s) + 1; aus.WriteLine($"[{t.Kern.Karrierewelt!.Heute:yyyy-MM-dd} {wo}] " + string.Join(" / ", z));
        }
        t.Nach = () => Zeige(t.Hier); int buch = 0, gepackt = 0;
        var k = t.Kern.Karrierewelt!; var anfang = k.Heute; bool expedition = false, tod = false; DateOnly monat = anfang; string zuletzt = ""; int fest = 0;
        bool Hat(string id) => t.Werte["bloecke"] is JsonArray b && b.SelectMany(x => x!["knoepfe"]!.AsArray().Concat(x["zeilen"]!.AsArray().SelectMany(z => z!["knoepfe"]!.AsArray()))).Any(x => x!["id"]!.GetValue<string>() == id && x["grund"]!.GetValue<string>().Length == 0);
        for (int i = 0; i < 6000 && t.Klicks < 9000; i++)
        {
            k = t.Kern.Karrierewelt!; var tb = k.Beziehungen.Tagebuch; for (; buch < tb.Count; buch++) { string s = t.Kern.Texte.Hole(tb[buch].Text); mal[s] = mal.GetValueOrDefault(s) + 1; aus.WriteLine($"[{k.Heute:yyyy-MM-dd} TAGEBUCH] {s}"); }
            if (!k.SpielerLebt) { foreach (string s in new[] { Karriereseitennamen.Ende, Karriereseitennamen.Leute }) { t.Zeig(s); Zeige(s); } break; }
            string stand = $"{k.Heute} {t.Hier} {t.Werte["text"]}"; fest = stand == zuletzt ? fest + 1 : 0; zuletzt = stand;
            if (t.Hier is Karriereseitennamen.Frage or Seitennamen.Frage) { int n = t.Werte["antworten"]!.AsArray().Count; if (n == 0) { t.Klick("schliessen"); continue; } int nr = fest > 3 ? fest % n : r.Next(n); aus.WriteLine("    > " + (t.Werte["antworten"]![nr] is JsonObject a ? a["name"] ?? a["text"] : t.Werte["antworten"]![nr])); t.Klick("antwort", ("nr", nr)); continue; }
            if (t.Hier == Seitennamen.Packliste) { if (++gepackt > 60) break; t.Klick("los"); if (t.Hier is Seitennamen.Packliste or Seitennamen.Frage) { if (t.Hier == Seitennamen.Frage) t.Klick("antwort", ("nr", 0)); if (t.Hier == Seitennamen.Packliste) { aus.WriteLine("    (es geht nicht los) " + t.Werte["grund"]); break; } } if (t.BisZumBericht()) { Zeige("bericht"); t.Klick("neue_tour"); } continue; }
            if (t.Seite == Karriereseitennamen.Reise || k.Lage != Lebenslage.Zuhause)
            {
                if (t.Seite != Karriereseitennamen.Reise) { t.Klick("seite", ("id", Karriereseitennamen.Reise)); if (t.Seite != Karriereseitennamen.Reise) { t.Klick("weiter", ("tage", 1)); continue; } }
                string id = new[] { "wahl0", "da", "zum_berg", "packen", i % 2 == 0 ? "tag_gehen" : "bis_da", "ein_tag", "bis_da", "ankommen", "tag_gehen" }.FirstOrDefault(Hat) ?? ""; if (id == "wahl0" && r.Next(2) == 0 && Hat("wahl1")) id = "wahl1"; if (id.Length > 0) { t.Klick("knopf", ("id", id)); continue; } if (k.Lage == Lebenslage.Zuhause) t.Klick("seite", ("id", Karriereseitennamen.Zuhause)); else t.Klick("weiter", ("tage", 1)); continue;
            }
            if (k.Heute >= monat) { monat = k.Heute.AddDays(75); foreach (string s in Blaetter) { try { t.Zeig(s); Zeige(s); } catch (Exception e) when (e is PruefungFehlt or KeyNotFoundException or ArgumentException or NullReferenceException) { aus.WriteLine($"    ({s}: {e.Message})"); } } t.Zeig(Karriereseitennamen.Zuhause); }
            double jahre = (k.Heute.DayNumber - anfang.DayNumber) / 365.25;
            if (!expedition && jahre > 0.3) { expedition = true; try { k.Geld.Bekomme(ich, 60000, Einnahme.Sonstiges); var da = freunde.Where(w => k.Bestand.Lebt(w) && k.Leute.KannKlettern(w)).Append(ich).ToArray(); var f = Karrierestart.Plane(k, ich, Karrierestart.Pumori, Fahrtart.Expedition, da); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(f.Nr)); aus.WriteLine($"    (Expedition geplant, {f.Abreise})"); } catch (PruefungFehlt e) { aus.WriteLine("    (keine Expedition: " + e.Message + ")"); expedition = false; anfang = anfang.AddDays(0); k.Weiter(30); } }
            if (!tod && jahre > 5 && k.Fahrten.Laufende(ich) is null) { try { var f = Karrierestart.Plane(k, ich, Karrierestart.Eiger, Fahrtart.Tour, ich); tod = true; for (int n = 0; n < 10; n++) k.Bestand[ich].Kletterer.Koennen[n] = 2; Innen.Setze(f, "<Stil>k__BackingField", Kletterstil.OhneSeil); aus.WriteLine($"    (Tour ohne Seil geplant, {f.Abreise})"); } catch (PruefungFehlt) { } }
            if (jahre > 7) break; t.Klick("weiter", ("tage", 7));
        }
        aus.WriteLine("===== am häufigsten"); foreach (var (s, n) in mal.Where(x => x.Value > 2).OrderByDescending(x => x.Value).Take(120)) aus.WriteLine($"{n} {s}");
    }
}
