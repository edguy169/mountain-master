using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Seiten.Karriere;
using MountainMaster.Tests.Karriere.Fix11;
using MountainMaster.Tests.Karriere.Geld;
using MountainMaster.Tests.Seiten;

namespace MountainMaster.Tests.Karriere.Beheben;

/// <summary>Was im World Mode beim Planen und Reisen nicht ankam (AUFTRAG_WM_LUECKEN Teil B).</summary>
public static class LueckenBTests
{
    private const string ElCapitan = "OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_EL_CAPITAN", MontBlanc = "OBJ_ALPS_MONT_BLANC_MASSIF_MONT_BLANC", NangaParbat = "OBJ_KARAKORAM_NANGA_PARBAT_NANGA_PARBAT";
    internal static Fahrt Plane(Karrierewelt k, string ziel, int leiter, int[] wer, int in_ = 12, int tage = 5)
    { var ab = k.Heute.AddDays(in_); Fahrt? f = null; k.Verteiler.Schritt(() => f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, ziel, "", leiter, wer, ab, tage)).Fahrt); return f!; }
    internal static void Bis(Karrierewelt k, Fahrt f, Fahrtstand stand) { for (int i = 0; i < 200 && f.Stand != stand; i++) { Ist.Wahr(f.Stand is not Fahrtstand.Geplatzt, "geplatzt"); k.Weiter(1); foreach (var q in k.Fragen.Offen.Where(q => q.Art != "planung/weiter").ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); } Ist.Gleich(stand, f.Stand, "so weit"); }
    private static int Reisegeld(Karrierewelt k, int wer, DateOnly tag) => -k.Geld.Buchungen(wer).Where(x => x.Was == "Reise" && x.Tag == tag).Sum(x => x.Betrag);

    // ---- Die Seiten, über die echten Knöpfe ----------------------------------------------------------------------------------------------------

    internal static GanzeTour Auf(Func<Spielkern, Karrierewelt> welt) => new(7, x => welt(x));
    private static void Weg(GanzeTour t) { for (int i = 0; i < 20 && t.Drueber == Karriereseitennamen.Frage; i++) t.Klick("schliessen"); }
    internal static IEnumerable<JsonObject> Knoepfe(JsonNode? n) { if (n is JsonObject o) { if (o.ContainsKey("grund") && o.ContainsKey("id")) yield return o; foreach (var x in o) foreach (var y in Knoepfe(x.Value)) yield return y; } else if (n is JsonArray a) foreach (var x in a) foreach (var y in Knoepfe(x)) yield return y; }
    internal static JsonObject Knopf(GanzeTour t, string id) { Weg(t); return Knoepfe(t.Werte).FirstOrDefault(k => k["id"]!.GetValue<string>() == id) ?? throw new PruefungFehlt($"{t.Seite}: kein Knopf {id}, nur " + string.Join(", ", Knoepfe(t.Werte).Select(k => k["id"]))); }
    internal static string Grund(GanzeTour t, string id) => Knopf(t, id)["grund"]!.GetValue<string>();
    internal static void Druecke(GanzeTour t, string id) { Ist.Gleich("", Grund(t, id), $"{t.Seite}: {id} geht"); t.Klick("knopf", ("id", id)); Weg(t); }

    // ---- Wer die Reise zahlt, entscheidet -------------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Wer_eingeladen_ist_faehrt_wie_der_Leiter_gebucht_hat()
    {
        var (k, ich, freund) = ReisewahlTests.Welt(); k.Geld.Bekomme(freund, 60000, Einnahme.Sonstiges); var f = Plane(k, ElCapitan, freund, new[] { freund, ich }); var selbst = k.Zeit.Reisewege(f)!; Ist.Wahr(!selbst.Gebucht && selbst.Hin.Count > 2, "geteilt: er wählt selbst"); k.Verteiler.Schritt(() => k.Zeit.WaehleReise(f, new Reisewahl("flugzeug", "schiff"))); k.Verteiler.Schritt(() => k.Geld.SetzeBeitrag(f.Nr, ich, Beitragsart.Eingeladen));
        var q = k.Zeit.Reisewege(f)!; Ist.Wahr(q.Gebucht && q.Hin.Count == 1 && q.Zurueck.Count == 1 && q.Zahlt == Reisezahler.Expedition && q.Kosten == 0, "nur, was gebucht ist, und es kostet ihn nichts"); Ist.Gleich(new Reisewahl(), k.Zeit.Reisewahl(f), "seine alte Wahl gilt nicht mehr"); k.Verteiler.Schritt(() => k.Zeit.WaehleReise(f, new Reisewahl("schiff"))); Ist.Gleich(new Reisewahl(), k.Zeit.Reisewahl(f), "wählen geht nicht");
        int konto = k.Geld.Konto(ich); Bis(k, f, Fahrtstand.Hinreise); Ist.Gleich(0, Reisegeld(k, ich, f.Abreise), "er zahlt nichts"); Bis(k, f, Fahrtstand.Rueckreise);
        // Dortbleiben kann er trotzdem, aber die Heimfahrt war nicht seine
        int vorher = k.Geld.Konto(ich); k.Verteiler.Schritt(() => k.Fahrten.BleibtDort(f, ich)); Ist.Gleich(vorher, k.Geld.Konto(ich), "geschenkt bekommt er sie nicht"); Ist.Wahr(k.Zeit.Heimwege().Count >= 2, "ab jetzt wählt und zahlt er selbst");
    }

    [Pruefung]
    public static void Leitet_der_Spieler_fahren_die_Eingeladenen_wie_er_gebucht_hat()
    {
        var (k, ich, freund) = ReisewahlTests.Welt(60000); var f = Plane(k, ElCapitan, ich, new[] { ich, freund }); k.Verteiler.Schritt(() => k.Geld.SetzeBeitrag(f.Nr, freund, Beitragsart.Eingeladen)); void Waehle(string art) => k.Verteiler.Schritt(() => k.Zeit.WaehleReise(f, new Reisewahl(art, art))); int Preis(string art) => 2 * k.Zeit.Reisearten(freund, ElCapitan, f.Abreise).First(a => a.Art.ToString().ToLowerInvariant() == art).Preis;
        Waehle("schiff"); Ist.Gleich(Preis("schiff"), k.Zeit.Reise(freund, ElCapitan, f.Abreise).Kosten, "mit dem Schiff"); Waehle("flugzeug"); Ist.Gleich(Preis("flugzeug"), k.Zeit.Reise(freund, ElCapitan, f.Abreise).Kosten, "mit dem Flugzeug"); var tag = k.Geld.Zahltag(f); while (k.Heute < tag || !k.Geld.IstBezahlt(f.Nr)) k.Weiter(1);
        // Ist die Kasse schon bezahlt, wird umgebucht
        int konto = k.Geld.Konto(ich), kasse = k.Geld.AusDerKasse(f.Nr); Waehle("schiff"); int neu = k.Geld.AusDerKasse(f.Nr); Ist.Wahr(neu != kasse, "die Kasse zahlt anders"); Ist.Gleich(konto + kasse - neu, k.Geld.Konto(ich), "und der Leiter bekommt den Unterschied"); Waehle("flugzeug"); Ist.Gleich(konto, k.Geld.Konto(ich), "hin und her kostet nichts");
        int seins = k.Geld.Konto(freund); while (k.Heute < f.Abreise) k.Weiter(1); Ist.Wahr(k.Geld.Konto(freund) >= seins - 2000, "der Freund zahlt nichts dafür");
    }

    [Pruefung]
    public static void Die_Seite_zeigt_womit_wann_und_wer_zahlt()
    {
        Karrierewelt k = null!; Fahrt f = null!; var t = Auf(kern => { var (w, ich, fr) = Karrierestart.Welt(kern); k = w; f = Plane(w, MontBlanc, fr[0], new[] { fr[0], ich }, 20); w.Verteiler.Schritt(() => w.Geld.SetzeBeitrag(f.Nr, ich, Beitragsart.Eingeladen)); return w; });
        t.Zeig(Karriereseitennamen.Vorhaben); Weg(t); var auf = Knoepfe(t.Werte).First(x => x["id"]!.GetValue<string>().EndsWith(f.Nr.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal)); Druecke(t, auf["id"]!.GetValue<string>()); Druecke(t, "anreise"); Ist.Gleich(Karriereseitennamen.Anreise, t.Seite, "aufgeschlagen"); string s = t.Werte.ToJsonString(); Console.WriteLine("       " + s[..Math.Min(1500, s.Length)]); Ist.Wahr(!Knoepfe(t.Werte).Any(x => x["id"]!.GetValue<string>().StartsWith("hin_", StringComparison.Ordinal)), "nichts zu wählen"); Ist.Wahr(s.Contains(t.Kern.Texte.Hole("karriere_anreise.zahlt_expedition"), StringComparison.Ordinal), "wer zahlt");
    }

    // ---- F21 und F1 ----------------------------------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Im_Staatskader_plant_der_Staat_und_die_Seite_sagt_warum()
    {
        Karrierewelt k = null!; var t = Auf(kern => { var (w, ich, _) = Karrierestart.Welt(kern); k = w; string alt = w.Bestand[ich].Kletterer.Land; (w.Bestand[ich].Kletterer.Land, w.Bestand[ich].Kletterer.Heimat) = ("RUSSIAN", "Moskau"); w.Verteiler.Schritt(() => w.Planung.NeuesLand(ich, alt)); return w; });
        string nanga = k.Regeln.Berge.Alle.First(b => b.Name == "Nanga Parbat").Id; Ist.Wahr(k.Expeditionen.DarfSelbstPlanen(k.Spieler, nanga) is not null, "nach Pakistan nicht"); foreach (string h in k.Zeit.Hausberge(k.Spieler)) Ist.Wahr(k.Expeditionen.DarfSelbstPlanen(k.Spieler, h) is null, "an die Hausberge schon");
        t.Zeig(Karriereseitennamen.Vorhaben); Druecke(t, "neu"); t.Klick("suchen", ("text", "Nanga")); Druecke(t, "berg0"); string grund = Grund(t, "planen"); Console.WriteLine("       " + grund); Ist.Gleich(t.Kern.Texte.Hole("karriere_expeditionen.staat_plant"), grund, "grau mit Grund");
    }

    [Pruefung]
    public static void Beim_Planen_sagt_man_dass_man_dort_bleibt()
    {
        Karrierewelt k = null!; var t = Auf(kern => { var (w, _, _) = Karrierestart.Welt(kern, geld: 30000); k = w; return w; }); int ich = k.Spieler; t.Zeig(Karriereseitennamen.Vorhaben); Druecke(t, "neu"); t.Klick("suchen", ("text", "El Capitan")); Druecke(t, "berg0"); Druecke(t, "anreise"); Druecke(t, "zurueck_bleiben"); t.Klick("zurueck"); Druecke(t, "planen"); var f = k.Fahrten.Naechste(ich)!; Ist.Wahr(f.OhneHeimreise, "ohne Heimreise"); var q = k.Zeit.Reisewege(f)!; Ist.Wahr(q.Bleibt && q.BleibenImMonat > 0 && q.Kosten == q.Hin.First(z => z.An).Preis, "er zahlt nur die Hinreise");
        k.Verteiler.Schritt(() => k.Zeit.WaehleReise(f, k.Zeit.Reisewahl(f) with { Bleibt = false })); Ist.Wahr(!f.OhneHeimreise && k.Zeit.Reisewege(f)!.Kosten > q.Kosten, "umentschieden"); k.Verteiler.Schritt(() => k.Zeit.WaehleReise(f, k.Zeit.Reisewahl(f) with { Bleibt = true })); var b = Weltprobe.NachDemLaden(k); Ist.Wahr(b.Zeit.Reisewahl(b.Fahrten.Finde(f.Nr)!).Bleibt, "auch nach dem Laden");
        (k, ich, _) = ReisewahlTests.Welt(); f = Plane(k, ElCapitan, ich, new[] { ich }); k.Verteiler.Schritt(() => k.Zeit.WaehleReise(f, new Reisewahl(Bleibt: true))); q = k.Zeit.Reisewege(f)!; Bis(k, f, Fahrtstand.Hinreise); Ist.Gleich(q.Kosten, Reisegeld(k, ich, f.Abreise), "bezahlt ist nur hin"); Bis(k, f, Fahrtstand.Rueckreise); foreach (var x in k.Fragen.Offen.Where(x => x.Art == "planung/weiter").ToArray()) k.Fragen.Beantworte(x.Nr, x.OhneAntwort); Ist.Gleich(ElCapitan, k.Zeit.WohntBei(ich), "er lebt jetzt dort");
    }

    // ---- F16, F25, F5, F32 ------------------------------------------------------------------------------------------------------------------------

    /// <summary>Alles, was auf der Seite in den Zeilen steht, in einem Text.</summary>
    internal static string Zeilen(GanzeTour t) => string.Join("\n", (t.Werte["bloecke"] as JsonArray ?? new()).SelectMany(b => (b!["zeilen"] as JsonArray ?? new()).Select(z => z!["name"] + ": " + z["wert"] + " | " + z["unten"]).Concat((b["text"] as JsonArray ?? new()).Select(x => "" + x))));
    private static void Suche(GanzeTour t, string berg) { t.Zeig(Karriereseitennamen.Vorhaben); Druecke(t, "neu"); t.Klick("suchen", ("text", berg)); Druecke(t, "berg0"); }

    [Pruefung]
    public static void Beim_Planen_steht_was_die_Tour_wert_ist()
    {
        Karrierewelt k = null!; var t = Auf(kern => { var (w, _, _) = Karrierestart.Welt(kern, geld: 30000); k = w; return w; }); string vorher = Weltprobe.Stand(k); Suche(t, "Matterhorn"); string s = Zeilen(t); Console.WriteLine("       " + s.Replace("\n", "\n       ")); Ist.Wahr(s.Contains(t.Kern.Texte.Hole("karriere_tour.wert") + ":", StringComparison.Ordinal), "der Wert steht da"); Ist.Gleich(vorher, Weltprobe.Stand(k), "Ansehen ändert nichts");
        int ich = k.Spieler; Tourwert Wert(Tourfrage f) => k.Ruhm.WasWaereEsWert(ich, f)!; var tag = new DateOnly(1963, 7, 1); string m = Karrierestart.Matterhorn, r = k.Planung.Routen(ich, m).First(); var normal = Wert(new(m, r, tag, 2)); var allein = Wert(new(m, r, tag, 1)); var neu = Wert(new(m, "", tag, 2, NeueLinie: true, Fels: 5, Hoehenmeter: 1000)); var gerade = Wert(new(m, "", tag, 2, NeueLinie: true, Fels: 5, Hoehenmeter: 1000, Gerade: true)); var dazu = Wert(new(m, r, tag, 2, Weitere: new[] { Karrierestart.Eiger }));
        Ist.Wahr(allein.Ansehen >= normal.Ansehen && neu.Ansehen > normal.Ansehen && neu.Erste.Contains(Chronikart.NeueRoute), "eine neue Linie ist mehr wert"); Ist.Wahr(Math.Abs(gerade.Ansehen / neu.Ansehen - 1.5) < .01 && gerade.Erste.Contains(Chronikart.Direttissima), "gerade durch die Wand anderthalbmal so viel"); Ist.Wahr(dazu.Ansehen > normal.Ansehen, "mit noch einem Gipfel mehr");
        string eiger = k.Regeln.Berge.Alle.First(b => b.Id == Karrierestart.Eiger).Id; var waende = k.Fern.Routen(eiger).Where(x => k.Fern.Wandhoehe(eiger, x.Id) > 0).ToArray(); Console.WriteLine("       " + string.Join(", ", waende.Select(x => $"{x.Name} {k.Fern.Wandhoehe(eiger, x.Id):0}"))); Ist.Wahr(waende.Any(x => k.Fern.SeiteVon(eiger, x.Id) == "nord" && Wert(new(eiger, x.Id, tag, 2)).WandOffen), "am Eiger ist die Nordwand noch offen");
    }

    [Pruefung]
    public static void Ruhetage_Tragtiere_und_Wetterdienst_bestellt_der_Leiter_zuhause()
    {
        Karrierewelt k = null!; Fahrt f = null!; var t = Auf(kern => { var (w, ich, fr) = Karrierestart.Welt(kern, geld: 200000); k = w; f = Karrierestart.Plane(w, ich, Karrierestart.Pumori, Fahrtart.Expedition, fr.Append(ich).ToArray()); return w; }); t.Zeig(Karriereseitennamen.Vorhaben); Weg(t); Druecke(t, Knoepfe(t.Werte).Select(x => x["id"]!.GetValue<string>()).First(x => x.EndsWith(f.Nr.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal))); Console.WriteLine("       " + Zeilen(t).Replace("\n", "\n       "));
        void Zeile(string id, int r) => t.Klick("zeile_aendern", ("zeile", id), ("richtung", r)); int Kosten(Zahlgrund was) => k.Geld.GeldFuer(f.Nr)!.Posten.Where(p => p.Was == was).Sum(p => p.Betrag); var a = k.Expeditionen.Anmarsch(f.Nr)!; int tage = f.BergBis.DayNumber - f.BergAb.DayNumber, traeger = Kosten(Zahlgrund.Traeger), wetter = Kosten(Zahlgrund.Wetter); Ist.Wahr(a.Tiere > 0 && wetter > 0, "Tiere und der Bericht im Radio sind vorgeschlagen und kosten etwas");
        Zeile("ruhetage", 1); Ist.Gleich(a.Ruhetage + 1, k.Expeditionen.Anmarsch(f.Nr)!.Ruhetage, "ein Ruhetag mehr"); Ist.Gleich(tage + 1, f.BergBis.DayNumber - f.BergAb.DayNumber, "und einen Tag länger weg"); Zeile("ruhetage", -1); Zeile("tiere", -1); Ist.Gleich(a.Tiere - 1, k.Expeditionen.Anmarsch(f.Nr)!.Tiere, "ein Tier weniger"); Ist.Wahr(Kosten(Zahlgrund.Traeger) > traeger, "dann braucht es mehr Träger"); Zeile("wetter", 1); Ist.Gleich(Kern.Welt.Wetterquelle.EigenerDienst, k.Expeditionen.Wetterquelle(f.Nr), "eigener Wetterdienst"); Ist.Wahr(Kosten(Zahlgrund.Wetter) > 4 * wetter, $"rund das Fünffache: {wetter}, {Kosten(Zahlgrund.Wetter)}");
        Zeile("ruhetage", 1); var b = Weltprobe.NachDemLaden(k); var c = b.Expeditionen.Anmarsch(f.Nr)!; Ist.Wahr(c.Tiere == a.Tiere - 1 && c.Ruhetage == a.Ruhetage + 1 && b.Expeditionen.Wetterquelle(f.Nr) == Kern.Welt.Wetterquelle.EigenerDienst, "alles noch da nach dem Laden");
    }

    [Pruefung]
    public static void Unterwegs_bestimmt_der_Leiter_ob_sie_gehen_rasten_oder_zwei_Etappen_machen()
    {
        Karrierewelt k = null!; var t = Auf(kern => k = Karrierestart.Bringe(kern, "expedition")); t.Zeig(Karriereseitennamen.Reise); var werte = (Kern.Seiten.Spiel.Spielwerte)t.Kern.Werte; Druecke(t, "zum_berg"); var m = werte.Karrieremarsch!; Ist.Wahr(m is not null, "sie marschieren"); Console.WriteLine("       " + Zeilen(t).Replace("\n", "\n       ")); void Frage() { for (int i = 0; i < 9 && m!.Frage is not null; i++) Druecke(t, "wahl0"); }
        double fort = m!.Fort; var tag = k.Heute; Druecke(t, "tag_ruhen"); Frage(); Ist.Wahr(m.Fort == fort && k.Heute == tag.AddDays(1), "ein Ruhetag"); int ruhe = m.Ruhetage.Count; t.Klick("zeile_aendern", ("zeile", "ruhetage"), ("richtung", 1)); Ist.Gleich(ruhe + 1, m.Ruhetage.Count, "Ruhetage ändert man auch unterwegs"); fort = m.Fort; Druecke(t, "tag_zweietappen"); Frage(); Ist.Wahr(m.Fort >= fort + 1, "zwei Etappen"); Ist.Wahr(Grund(t, "tag_zweietappen").Length > 0, "nicht zwei Tage hintereinander"); Console.WriteLine("       " + Grund(t, "tag_zweietappen")); Ist.Gleich("", Grund(t, "tag_gehen"), "gehen geht immer");
    }
}
