using MountainMaster.Kern;
using MountainMaster.Kern.Abenteuer;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Notfall;

namespace MountainMaster.Tests.Abenteuer;

/// <summary>Die elf Gefahren der Abenteuer, Verletzte auf Schlitten und Kamel, Kamele ohne Wasser und die Rettung an den Polen (S8.1b).</summary>
public static class AbenteuergefahrenTests
{
    private const string Suedpol = "ADV_ANTARCTICA_SOUTH_POLE_SKI_TO_THE_SOUTH_POLE", Nordpol = "ADV_ARCTIC_NORTH_POLE_SKI_TO_THE_NORTH_POLE";
    private static Spielkern Neu(long saat = 3) { var k = KletterHilfe.Neu(saat); Abenteuerlauf.BrauchtKarten(k); return k; }
    private static string Ziel(Spielkern k, string kurz) => k.Abenteuerregeln.Alle.First(a => a.Kurz == kurz).Ziel;

    [Pruefung] public static void Jede_Gefahr_der_Karten_hat_eine_Regel()
    {
        using var k = Neu(); var g = k.Abenteuerregeln.Gefahr; int n = 0; foreach (var a in k.Abenteuerregeln.Alle) foreach (var ab in k.Abenteuerkarte(a.Ziel).Abschnitte) foreach (var x in ab.Gefahren.Where(x => x.Art is "tiere" or "menschen")) { Ist.Wahr(g.AlleWer.Contains(g.Wer(x.Text)), x.Text); n++; }
        Ist.Wahr(n > 10, "Tiere und Menschen gibt es auf vielen Karten"); foreach (string w in new[] { "fluesse", "sturzflut", "wildwasser", "offenes_wasser" }) Ist.Wahr(g.Wasser(w) is not null, w); foreach (string t in new[] { "lawinen", "steinschlag", "eisbruch", "steil", "eis_am_weg" }) Ist.Wahr(g.Treffer(t) is not null, t); Ist.Wahr(g.Drift(2).Von < 0 && g.Drift(2).Bis > 0, "die Drift geht vor und zurück");
        Ist.Gleich(2, g.SchlittenHelfer, "zwei ziehen den Schlitten"); Ist.Gleich(10, g.KamelOhneWasser, "zehn Tage ohne Wasser");
    }

    /// <summary>Am Fluss wird der Spieler gefragt. Außen herum bleibt trocken und kostet Zeit, hindurch reißt es manchmal einen mit. Mitten in der Frage gespeichert geht es genau gleich weiter.</summary>
    [Pruefung] public static void Am_Fluss_hindurch_oder_aussen_herum()
    {
        using var k = Neu(); string ziel = Ziel(k, "amazonas_fuss"); int durch = 0, weg = 0, mit = 0, alle = 0, schlimmer = 0; for (int i = 0; i < 24; i++)
        {
            bool hindurch = i % 2 == 0; var a = k.Abenteuerregeln.Angabe(ziel); var leute = Abenteuerlauf.Team(k, 3, hindurch ? 4 : 1, 2008, true); var t = k.BeginneAbenteuer(ziel, Abenteuerregeln.Los(a, 2008), leute, leiter: leute[0].Nummer, saat: 50 + i); int fragen = 0; while (!t.Fertig && fragen < (hindurch ? 60 : 25))
            {
                if (t.Frage is not { } f) { t.Tag(); t.Ereignisse.RemoveAll(e => e.Kennung is not "abenteuer.fluss_durch" and not "abenteuer.mitgerissen"); mit += hindurch ? 0 : t.Ereignisse.Count; t.Ereignisse.Clear(); continue; }
                if (f.Worum is not "abenteuer.fluss") { t.Antworte(f.Rat); continue; }
                fragen++; Ist.Folge(new[] { Abenteuertat.Hindurch, Abenteuertat.Umweg }, f.Wahlen.Select(w => w.Tat).ToList(), "zwei Möglichkeiten"); alle++; if (f.Wahlen[0].Gefahr > f.Wahlen[1].Gefahr) schlimmer++; Ist.Wahr(f.Wahlen[0].Tage < f.Wahlen[1].Tage, "hindurch ist schneller"); t.Ereignisse.Clear(); t.Antworte(hindurch ? 0 : 1); if (hindurch) { if (t.Ereignisse.Any(e => e.Kennung is "abenteuer.fluss_durch" or "abenteuer.mitgerissen" or "berg.tot")) durch++; weg += t.Ereignisse.Count(e => e.Kennung == "abenteuer.mitgerissen"); } else Ist.Wahr(t.Ereignisse.Any(e => e.Kennung == "abenteuer.fluss_umweg") && !t.Ereignisse.Any(e => e.Kennung is "abenteuer.mitgerissen" or "abenteuer.fluss_durch"), "außen herum bleibt er trocken"); t.Ereignisse.Clear();
            }
        }
        Ist.Wahr(durch > 200 && weg > 0 && weg < durch / 10, $"{weg} von {durch} mal reißt es ihn mit"); Ist.Gleich(0, mit, "wer außen herum geht, wird nicht mitgerissen");
        Ist.Wahr(schlimmer > .5 * alle, $"hindurch kommt ihm öfter gefährlicher vor, {schlimmer} von {alle}");        // wer kaum noch etwas zu essen hat, fürchtet den Umweg mehr
        // Speichern, während die Frage offen ist
        using var x = Neu(11); var ax = x.Abenteuerregeln.Angabe(ziel); var tx = x.BeginneAbenteuer(ziel, Abenteuerregeln.Los(ax, 2008), Abenteuerlauf.Team(x, 4, 3, 2008, true), saat: 9); while (tx.Frage?.Worum is null) { if (tx.Frage is { } f) x.BeantworteAbenteuer(f.Rat); else x.AbenteuerTag(); if (tx.Fertig) throw new PruefungFehlt("kein Fluss"); }
        using var y = Neu(99); y.Uebernehme(System.Text.Json.JsonSerializer.Deserialize<Spielstand>(System.Text.Json.JsonSerializer.Serialize(x.Speicherstand()))!); foreach (var z in new[] { x, y }) { while (z.Abenteuer!.Frage is null) z.AbenteuerTag(); Ist.Gleich("abenteuer.fluss", z.Abenteuer.Frage!.Worum, "dieselbe Frage"); z.BeantworteAbenteuer(0); for (int i = 0; i < 20 && !z.Abenteuer.Fertig; i++) if (z.Abenteuer.Frage is { } f) z.BeantworteAbenteuer(f.Rat); else z.AbenteuerTag(); }
        Ist.Gleich(x.Abenteuer!.Speichern().ToJsonString(), y.Abenteuer!.Speichern().ToJsonString(), "danach läuft es gleich weiter");
    }

    /// <summary>In der Wüste steht nur am Regentag und am Tag danach ein Fluss im Weg (Fund 53). Auf den nassen Karten bleibt er, wie er war.</summary>
    [Pruefung] public static void Eine_Sturzflut_gibt_es_nur_nach_Regen()
    {
        using var k = Neu(); int n = 0, trocken = 0; var je = new List<string>();
        foreach (string kurz in new[] { "sahara_nord_sued", "gobi", "grand_canyon" })
        {
            string ziel = Ziel(k, kurz); Ist.Wahr(!k.Abenteuerkarte(ziel).Abschnitte.Any(a => a.Gefahren.Any(g => g.Art == "fluesse")), kurz + ": kein Fluss, der immer fließt"); Ist.Wahr(k.Abenteuerkarte(ziel).Abschnitte.Any(a => a.Gefahren.Any(g => g.Art == "sturzflut")), kurz + ": eine Sturzflut");
            int hier = 0; for (int i = 0; i < 60; i++)
            {
                var t = Abenteuerlauf.Starte(k, ziel, 6, i); int davor = n;
                while (!t.Fertig)
                {
                    var tag = t.Heute; double km = t.Gruppen[0].Km; t.Tag(); bool Regen(DateOnly d) => new[] { km, t.Gruppen[0].Km }.Any(x => t.Wetter.Am(d, t.Karte.Hoehe(x)).Schritte.Any(s => s.RegenMm > 0));
                    if (t.Ereignisse.Any(e => e.Kennung is "abenteuer.fluss" or "abenteuer.furt")) { n++; if (!Regen(tag) && !Regen(tag.AddDays(-1))) trocken++; } t.Ereignisse.Clear();
                }
                if (n > davor) hier++;
            }
            je.Add($"{kurz} {hier} von 60");
        }
        Console.WriteLine($"       Abenteuer mit Sturzflut: {string.Join(", ", je)}"); Ist.Gleich(0, trocken, "Wasser ohne Regen"); Ist.Wahr(n > 0, "nach Regen kommt manchmal eine");
        Ist.Gleich(0, k.Abenteuerregeln.Gefahr.Wasser("fluesse")!.RegenTage, "ein Fluss führt immer Wasser");
    }

    [Pruefung] public static void Das_Packeis_treibt_vor_und_zurueck()
    {
        using var k = Neu(); int vor = 0, zurueck = 0; double summe = 0; for (int i = 0; i < 12; i++) { var t = Abenteuerlauf.Starte(k, Nordpol, 8, i); while (!t.Fertig) { t.Tag(); if (!t.Fertig) summe += t.Gruppen[0].Km - t.Tage[^1].BisKm; vor += t.Ereignisse.Count(e => e.Kennung == "abenteuer.drift_vor"); zurueck += t.Ereignisse.Count(e => e.Kennung == "abenteuer.drift_zurueck"); t.Ereignisse.Clear(); } }
        Ist.Wahr(vor > 0 && zurueck > vor / 2, $"{vor} mal vor, {zurueck} mal zurück"); foreach (int i in Enumerable.Range(0, 5)) { var t = Abenteuerlauf.Starte(k, Suedpol, 8, i); while (!t.Fertig) { t.Tag(); Ist.Wahr(!t.Ereignisse.Any(e => e.Kennung.StartsWith("abenteuer.drift")), "am Südpol treibt nichts"); t.Ereignisse.Clear(); } }
    }

    [Pruefung] public static void Kamele_sterben_erst_nach_mehr_als_zehn_Tagen_ohne_Wasser()
    {
        using var k = Neu(); string ziel = Ziel(k, "taklamakan"); int tot = 0; for (int i = 0; i < 120; i++) { var t = Abenteuerlauf.Starte(k, ziel, 4, i); var ohne = new Dictionary<int, int>(); while (!t.Fertig) { var vorher = t.Gruppen.ToDictionary(g => g.Nr, g => g.KameleOhne); t.Tag(); foreach (var e in t.Ereignisse.Where(e => e.Kennung == "abenteuer.kamel_tot")) { tot++; Ist.Wahr(vorher.GetValueOrDefault(e.Gruppe, 99) >= 10, "sie hatten mehr als zehn Tage nichts zu trinken"); } t.Ereignisse.Clear(); } Ist.Wahr(t.TagNr < 200, "niemand pendelt ewig am Brunnen"); }
        Ist.Wahr(tot > 0, "manchmal sterben welche");
    }

    /// <summary>Ein Beinbruch: Auf dem Eis ziehen ihn zwei auf dem Schlitten, in der Wüste trägt ihn ein Kamel, auf dem Land braucht es mehr Leute.</summary>
    [Pruefung] public static void Den_Verletzten_nimmt_der_Schlitten_oder_das_Kamel()
    {
        using var k = Neu(); string? Wie(string ziel, int leute, out double helfer)
        {
            helfer = -1; for (int saat = 0; saat < 60; saat++)
            {
                var t = Abenteuerlauf.Starte(k, ziel, 7, saat, 1963, leute); for (int i = 0; i < 3; i++) t.Tag(); if (t.Fertig || t.Gruppen.Count > 1) continue; t.Ereignisse.Clear(); var m = t.Gruppen[0].Lebende.Last(); k.Abenteuerumfeld.K.Verunglueckt(m.Koerper, new Unfall(Unfallursache.Sturz, Unfallfolge.Schwer, 0, false, 12), new Zufall(saat)); if (!m.Lebt || m.Koerper.Gehen.Kann == Kern.Kann.Selbst) continue;
                for (int i = 0; i < 12 && !t.Fertig; i++) { t.Tag(); if (t.Ereignisse.FirstOrDefault(e => e.Kennung is "abenteuer.zieht_ihn" or "abenteuer.auf_kamel") is { } e) { helfer = e.Werte.Count > 0 ? Convert.ToDouble(e.Werte[0]) : 0; return e.Kennung; } }
            }
            return null;
        }
        Ist.Gleich("abenteuer.zieht_ihn", Wie(Ziel(k, "groenland_quer"), 3, out double eis), "auf dem Eis zu dritt"); Ist.Gleich(2.0, eis, "zwei ziehen den Schlitten"); Ist.Gleich("abenteuer.auf_kamel", Wie(Ziel(k, "taklamakan"), 3, out _), "in der Wüste sitzt er auf dem Kamel");
    }

    [Pruefung] public static void Im_Dschungel_gibt_es_keinen_Sturm()
    {
        using var k = Neu(); var t = Abenteuerlauf.Starte(k, Ziel(k, "amazonas_fuss"), 5, 1); int sturm = 0, regen = 0; for (int i = 0; i < 2000; i++) { var tag = t.Beginn.AddDays(i); if (!t.Wetter.Am(tag, 100, false).Sturm) continue; sturm++; var w = t.Wetter.Am(tag, 100, true); Ist.Wahr(!w.Sturm, "unter den Bäumen bleibt niemand wegen Wind liegen"); if (w.Schritte.Any(s => s.RegenMm > 0)) regen++; } Ist.Wahr(sturm == 0 || regen > 0, $"{sturm} Stürme, {regen} mal Regen");
        for (int i = 0; i < 4; i++) { var l = Abenteuerlauf.Lauf(k, Ziel(k, "amazonas_fuss"), 5, i); Ist.Gleich(0.0, l.Sturmtage, "kein Tag im Sturm"); }
    }

    [Pruefung] public static void An_den_Polen_kommt_selten_jemand_ab_den_Jahren_mit_Fluegen()
    {
        using var k = Neu(); Rettungsstufe S(string ziel, int jahr) => k.AbenteuerRettung(k.Abenteuerkarte(ziel), jahr).Stufe; Ist.Wahr(S(Nordpol, 1970) == Rettungsstufe.Niemand && S(Nordpol, 1971) == Rettungsstufe.Selten, "Nordpol ab 1971"); Ist.Wahr(S(Suedpol, 1984) == Rettungsstufe.Niemand && S(Suedpol, 1985) == Rettungsstufe.Selten, "Südpol ab 1985"); Ist.Wahr(S(Ziel(k, "antarktis_quer"), 1990) == Rettungsstufe.Selten, "auch quer durch die Antarktis");
    }

    /// <summary>Wer Gefahren erkennt, dem passiert weniger.</summary>
    [Pruefung] public static void Wer_es_kann_weicht_aus()
    {
        using var k = Neu(); int Zahl(int koennen) { int n = 0; foreach (string wo in new[] { "neuseeland", "amazonas_fuss" }) for (int i = 0; i < 60; i++) { var t = Abenteuerlauf.Starte(k, Ziel(k, wo), koennen, i); while (!t.Fertig) { t.Tag(); n += t.Ereignisse.Count(e => e.Kennung is "abenteuer.abgerutscht" or "abenteuer.mitgerissen" or "abenteuer.tier_greift_an" or "abenteuer.ausgerutscht" or "berg.stein_trifft" or "berg.lawine_trifft" or "abenteuer.angegriffen"); t.Ereignisse.Clear(); } } return n; }
        int drei = Zahl(3), neun = Zahl(9); Ist.Wahr(drei > 10 && neun < .6 * drei, $"Können 3: {drei}, Können 9: {neun}");
    }
}
