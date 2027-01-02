using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Seiten.Karriere;
using MountainMaster.Tests.Karriere.Expeditionen;
using MountainMaster.Tests.Karriere.Fix11;

namespace MountainMaster.Tests.Seiten;

/// <summary>Der Startweg in den World Mode, nur für Prüfungen und Proben. Im Menü bleibt er gesperrt, bis ihn der Betreuer freigibt (AUFTRAG_WM_SEITEN, Punkt 12).</summary>
internal static class Karrierestart
{
    public const string Matterhorn = "OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_MATTERHORN", Eiger = "OBJ_ALPS_BERNESE_ALPS_EIGER", Pumori = "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_PUMORI";

    /// <summary>Eine kleine Welt mit einer Figur, die etwas kann, Freunde hat und gefragt wird.</summary>
    /// <param name="beruf">Ihr Beruf, leer für Büro.</param>
    public static (Karrierewelt K, int Ich, int[] Freunde) Welt(Spielkern kern, string beruf = "", int geld = 9000, int koennen = 8, long saat = 3, int leute = 120)
    {
        kern.SelbstSpielen = true; var x = kern.NeuerKletterer().Fertig(kern.Kartei, kern.Wuerfel); (x.Land, x.Heimat, x.Frau, x.Vorname, x.Nachname) = ("GERMAN", "München", false, "Anton", "Huber"); var k = kern.BeginneKarriere(new Karriereangaben(leute, x.Nummer, saat));
        int ich = k.Spieler; for (int i = 0; i < 10; i++) x.Koennen[i] = (byte)koennen; x.Eigenschaften.Clear(); foreach (string z in new[] { "Mag Himalaya", "Mag berühmte Ziele", "Ehrgeizig" }) x.Eigenschaften.Add(kern.Anlage.Eigenschaften.Alle.First(e => e.NameInDaten.Equals(z, StringComparison.OrdinalIgnoreCase)).Nr); ((Geldthema)k.Geld).BeginneMit(ich, beruf.Length > 0 ? beruf : Berufe.Buero, geld); k.Allein(ich); var fr = Enumerable.Range(0, 3).Select(i => Expeditionsprobe.Mensch(k, koennen)).ToArray(); foreach (int w in fr) Expeditionsprobe.Freunde(k, ich, w); foreach (int a in fr) foreach (int b in fr) if (a < b) Expeditionsprobe.Freunde(k, a, b);
        k.Verteiler.Schritt(() => k.Geld.KaufeFehlendes(ich, kern.Lagerplaner.Packliste.Markt.Teile.Select(t => t.Id).ToArray())); return (k, ich, fr);
    }

    /// <summary>Bringt die Welt dorthin, wo man etwas ansehen will: heim, tour, expedition, fuehrer.</summary>
    public static Karrierewelt Bringe(Spielkern kern, string was)
    {
        var t = was.Split(' '); switch (t[0])
        {
            case "tour": { var (k, ich, fr) = Welt(kern); Fahre(k, Plane(k, ich, t.Length > 1 ? t[1] : Matterhorn, Fahrtart.Tour, fr[0], ich)); return k; }
            case "tour_zweit": { var (k, ich, fr) = Welt(kern); foreach (int w in fr) k.Bestand[w].Kletterer.Eigenschaften.Clear(); Fahre(k, Plane(k, ich, Matterhorn, Fahrtart.Tour, fr[1], ich)); return k; }      // der zweite Freund springt in dieser Welt nicht ab
            case "expedition": { var (k, ich, fr) = Welt(kern, Berufe.Reich, 200000, t.Length > 2 ? int.Parse(t[2], System.Globalization.CultureInfo.InvariantCulture) : 8); var f = Plane(k, ich, t.Length > 1 ? t[1] : Pumori, Fahrtart.Expedition, fr.Append(ich).ToArray()); Expeditionsprobe.Raeume(k); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(f.Nr)); if (k.Offen("expeditionen/antrag") is { } q) k.Fragen.Beantworte(q.Nr, 0); Fahre(k, f); return k; }
            // Wie „expedition“, aber ein Freund leitet
            case "expedition_mit": { var (k, ich, fr) = Welt(kern, Berufe.Reich, 200000); var f = Plane(k, fr[0], t.Length > 1 ? t[1] : Pumori, Fahrtart.Expedition, fr.Append(ich).ToArray()); Expeditionsprobe.Raeume(k); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(f.Nr)); if (k.Offen("expeditionen/antrag") is { } q) k.Fragen.Beantworte(q.Nr, 0); Fahre(k, f); return k; }
            case "fuehrer": { var (k, _, _) = Welt(kern, Berufe.Bergfuehrer); foreach (var d in new[] { DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday }) k.Kalender.SetzeWochentag(d, new Tagesplan(new Tat("arbeit"))); for (int i = 0; i < 400 && !(Fuehrung(k) is { Skikurs: false } f && k.Zeit.HatKarte(f.Ziel)); i++) { k.Weiter(1); Antworte(k); } return k; }
            // Ein Angebot einer Firma am Everest (P166), 1996 und gleich angekommen
            case "firma":
            {
                var (k, ich, _) = Welt(kern, Berufe.Bergfuehrer, 20000, 9); foreach (var x in k.Fahrten.Alle.ToArray()) if (x.Stand == Fahrtstand.Geplant) k.Verteiler.Schritt(() => k.Fahrten.SageAb(x, Platzgrund.Wetter)); k.Fragen.Offen.ToList().ForEach(q => k.Fragen.Beantworte(q.Nr, q.OhneAntwort));
                Springe(k, new DateOnly(1996, 3, 1)); var weg = kern.Teamregeln.Firmen.Wege.First(w => w.Seite is not null && w.Ziel is not null && w.Route is not null); Karriere.Fix11.Innen.Tue(k, k.Expeditionen, "FuehrtFirma", ich, weg.Ziel!, weg.Route!, new DateOnly(1996, 4, 1)); Fahre(k, k.Fahrten.Von(ich).First(x => k.Expeditionen.Firmenfahrt(x.Nr))); return k;
            }
            // Allein und ohne Seil in eine Wand, für die er viel zu schlecht klettert, mit einem erwachsenen Kind zuhause: So stirbt er am Berg, und das Kind kann weiterspielen
            case "tod":
            {
                var (k, ich, _) = Welt(kern, koennen: 2); k.Bestand[ich].Kletterer.Geburtstag = k.Heute.AddYears(-45); var geboren = k.Heute.AddYears(-20); k.Verteiler.Melde(new KindGeboren(ich, 1)); var kinder = Karriere.Fix11.Innen.Feld<System.Collections.IList>(k.Ruhm, "_kinder"); for (int n = 0; n < kinder.Count; n++) { var x = kinder[n]!; kinder[n] = Activator.CreateInstance(x.GetType(), Karriere.Fix11.Innen.Feld<int>(x, "Nummer"), geboren.DayNumber, Karriere.Fix11.Innen.Feld<int>(x, "Wer")); }
                Karriere.Fix11.Innen.Feld<List<int>>(k.Leben(ich), "Kinder").Add(geboren.DayNumber); var f = Plane(k, ich, Eiger, Fahrtart.Tour, ich); Karriere.Fix11.Innen.Setze(f, "<Stil>k__BackingField", Kletterstil.OhneSeil); Fahre(k, f); return k;
            }
            // Ein eigenes Team zu zweit auf der Genehmigung eines Freundes, der eine große Expedition leitet (P235), oder umgekehrt
            case "mitlauf":
            case "mitlauf_leiter":
            {
                var (k, ich, fr) = Welt(kern, Berufe.Reich, 200000); var mehr = Enumerable.Range(0, 3).Select(_ => Expeditionsprobe.Mensch(k, 8)).ToArray(); foreach (int a in mehr) { Expeditionsprobe.Freunde(k, ich, a); foreach (int b in fr.Concat(mehr)) if (a != b) Expeditionsprobe.Freunde(k, a, b); } bool gast = t[0] == "mitlauf"; int wirt = gast ? fr[0] : ich, chef = gast ? ich : fr[0]; Expeditionsprobe.Zuege(k, fr[0]);
                var g = Plane(k, wirt, Pumori, Fahrtart.Expedition, mehr.Append(wirt).ToArray()); Expeditionsprobe.Raeume(k); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(g.Nr)); if (k.Offen("expeditionen/antrag") is { } q0) k.Fragen.Beantworte(q0.Nr, 0); for (int i = 0; i < 33; i++) { k.Weiter(1); Antworte(k); } Ist.Wahr(k.Expeditionen.DarfLos(g.Nr), "die Genehmigung ist da"); if (gast && t.Length > 1 && t[1] == "frage") { Expeditionsprobe.Raeume(k); return k; }
                if (gast) { k.Verteiler.Schritt(() => k.Expeditionen.FrageEigenesTeam(g.Nr, 0)); foreach (string was_ in new[] { "mitlauf_aendert_wir_hilfe", "mitlauf_aendert_wir_hilfe", "mitlauf_aendert_wir_zuerst_1", "mitlauf_senden" }) Expeditionsprobe.Antworte(k, k.Offen("expeditionen/mitlauf")!, was_); for (int i = 0; i < 90 && k.Expeditionen.Zugesagt(Pumori) is null; i++) { k.Weiter(1); Antworte(k); } }
                int zweiter = gast ? fr[1] : Expeditionsprobe.Mensch(k, 8); if (!gast) Expeditionsprobe.Freunde(k, chef, zweiter);   // der andere Freund bekommt inzwischen ein besseres Angebot
                Fahrt f = null!; k.Verteiler.Schritt(() => { f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Expedition, Pumori, g.Route, chef, new[] { chef, zweiter }, g.Abreise.AddDays(3), 60)).Fahrt!; if (k.Expeditionen.Stelle(Expeditionsart.Alpinstil, chef, Pumori, f.Abreise, 2) is { } p) k.Expeditionen.Stelle(f.Nr, p); }); if (!gast) { k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(f.Nr)); for (int i = 0; i < 40 && k.Offen("expeditionen/mitlauf") is null; i++) { k.Weiter(1); foreach (var q in k.Fragen.Offen.Where(q => q.Art != "expeditionen/mitlauf").ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); } if (t.Length > 1 && t[1] == "frage") return k; foreach (string was_ in new[] { "mitlauf_aendert_sie_hilfe", "mitlauf_aendert_sie_hilfe", "mitlauf_gegen" }) Expeditionsprobe.Antworte(k, k.Offen("expeditionen/mitlauf")!, was_); }
                Ist.Wahr(k.Expeditionen.Mitlauf(f.Nr) is { Was.HilfeBis: 2 }, "es ist ausgemacht"); if (t.Length > 1) { Expeditionsprobe.Raeume(k); return k; } Fahre(k, gast ? f : g); return k;
            }
            // Eine Expedition geplant und vorher zu einer Tour eingeladen, für die Seiten zur Reise (WM-LÜCKEN B)
            case "geplant": { var (k, ich, fr) = Welt(kern, Berufe.Reich, 200000); var f = Plane(k, fr[0], Matterhorn, Fahrtart.Tour, fr[0], ich); k.Verteiler.Schritt(() => k.Geld.SetzeBeitrag(f.Nr, ich, Beitragsart.Eingeladen)); Plane(k, ich, t.Length > 1 ? t[1] : Pumori, Fahrtart.Expedition, fr.Append(ich).ToArray()); return k; }
            // Mit dem Schiff auf dem Weg nach Amerika
            case "unterwegs": { var (k, ich, fr) = Welt(kern, Berufe.Reich, 200000); var f = Plane(k, ich, "OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_EL_CAPITAN", Fahrtart.Tour, fr[0], ich); k.Verteiler.Schritt(() => k.Zeit.WaehleReise(f, new Reisewahl("schiff"))); while (f.Stand == Fahrtstand.Geplant) { k.Weiter(1); Antworte(k); } return k; }
            // Schwer verletzt vom Abenteuer zurück, im Krankenhaus oder schon auf dem Heimweg (WM-NACHFIX)
            case "krankenhaus" or "krankenhaus_heim":
            {
                var k = Bringe(kern, "abenteuer suedgeorgien"); int ich = k.Spieler; var f = k.SpielerAmBerg!; k.Verteiler.Schritt(() => { k.Verteiler.Melde(new AmBergVerletzt(ich, Zustandsart.Beinbruch, Stufe.Schwer, 60)); k.Leute.Verletze(ich, k.Heute.AddDays(60), (int)Stufe.Schwer); }); k.Verteiler.Schritt(() => k.Fahrten.VomBerg(f, new Bergergebnis(Array.Empty<int>(), null)));
                for (int i = 0; was.EndsWith("heim") && i < 30 && k.Zeit.ImKrankenhaus(ich) is not null; i++) { k.Weiter(1); Antworte(k); } return k;
            }
            // Ein Abenteuer ohne Klettern, am Start angekommen (F31)
            case "abenteuer": { var (k, ich, fr) = Welt(kern, Berufe.Reich, 200000); string ziel = kern.Abenteuerregeln.Alle.First(a => a.Kurz == (t.Length > 1 ? t[1] : "tenere")).Ziel; var los = k.Heute; var a1 = kern.Abenteuerregeln.Angabe(ziel); los = new DateOnly(1963, a1.LosMonat, a1.LosTag); if (k.Expeditionen.Genehmigung(ich, ziel, los, 2) is { Stand: not Genehmigungsstand.Unnoetig } ge && los < k.Heute.AddMonths(ge.VorlaufMonate + 2)) los = los.AddYears(1); var v = new Tourvorschlag(Vorhabenart.Tour, ziel, "", los.AddDays(-k.Zeit.Reise(ich, ziel, los).TageHin), kern.Abenteuerplan(ziel, los.Year, 2).Tage, 0, Array.Empty<int>()); Fahrt? f = null; while (k.Heute < v.Ab.AddDays(-90 - 31 * k.Expeditionen.Genehmigung(ich, ziel, los, 2).VorlaufMonate)) { k.Weiter(10); Antworte(k); } Expeditionsprobe.Raeume(k); k.Verteiler.Schritt(() => f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Abenteuer, ziel, "", ich, new[] { ich, fr[0] }, v.Ab, v.Tage)).Fahrt); if (f is not null && k.Expeditionen.Genehmigung(ich, ziel, v.Ab, 2).Stand != Genehmigungsstand.Unnoetig) k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(f.Nr)); Fahre(k, f ?? throw new PruefungFehlt("die Fahrt ging nicht")); return k; }
            case "klein": return Karriereleben.Klein(kern);
            case "leben": return Karriereleben.Bis(kern, int.Parse(t[1], System.Globalization.CultureInfo.InvariantCulture));
            default: { var (k, _, _) = Welt(kern); k.Weiter(20); return k; }
        }
    }
    /// <summary>Viele Jahre auf einmal, nur für Proben: Der Kalender springt, und alles Vorgemerkte rutscht um gleich viele Tage mit.</summary>
    private static void Springe(Karrierewelt k, DateOnly tag)
    {
        int um = tag.DayNumber - k.Heute.DayNumber; var liste = typeof(Karrierewelt).GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Select(f => f.GetValue(k)).OfType<Vormerkliste>().First(); var tage = Karriere.Fix11.Innen.Feld<SortedDictionary<int, List<Vormerkung>>>(liste, "_tage"); var alt = tage.ToArray(); tage.Clear();
        foreach (var (t, l) in alt) { foreach (var v in l) Karriere.Fix11.Innen.Setze(v, "<Tag>k__BackingField", v.Tag.AddDays(um)); tage[t + um] = l; } Karriere.Expeditionen.VereinTests.Am(k, tag);
    }
    public static Fuehrung? Fuehrung(Karrierewelt k) => k.Kalender.Am(k.Heute).Erste.Was == "arbeit" ? k.Geld.Fuehrt(k.Spieler, k.Heute) : null;
    public static Fahrt Plane(Karrierewelt k, int ich, string ziel, Fahrtart art, params int[] leute)
    {
        Fahrt? f = null; var ab = k.Heute.AddDays(20); var gut = k.Zeit.GuteMonate(ziel); while (gut.Count > 0 && !gut.Contains(ab.Month)) ab = ab.AddDays(10);
        if (art == Fahrtart.Expedition) return Expeditionsprobe.Plane(k, ich, leute, ziel, Expeditionsart.Unterstuetzt, 12 + (ab.Year - k.Heute.Year) * 12 + ab.Month - k.Heute.Month, 60);
        k.Verteiler.Schritt(() => f = k.Fahrten.Plane(new Fahrtplan("planung", art, ziel, k.Planung.Routen(ich, ziel).FirstOrDefault() ?? "", ich, leute, ab, 8)).Fahrt); return f ?? throw new PruefungFehlt("die Fahrt ging nicht");
    }
    public static void Antworte(Karrierewelt k) { foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.Art == "expeditionen/fehlt" ? Math.Max(0, q.Antworten.ToList().FindIndex(a => a.Schluessel.EndsWith("trotzdem", StringComparison.Ordinal))) : q.OhneAntwort); }
    public static void Fahre(Karrierewelt k, Fahrt f) { var gefragt = new List<string>(); k.Verteiler.Hoere<GeldFehlt>("fahre", m => gefragt.Add($"{k.Heute} Geld fehlt {m}")); k.Verteiler.Hoere<FahrtGeplatzt>("fahre", m => gefragt.Add($"{k.Heute} {m.Grund} {m.Fahrt.Leute.Count}")); for (int i = 0; i < 700 && f.Stand != Fahrtstand.AmBerg; i++) { Ist.Wahr(f.Stand != Fahrtstand.Geplatzt, $"die Fahrt ist geplatzt am {k.Heute}, Abreise {f.Abreise}, " + string.Join(", ", gefragt)); k.Weiter(1); gefragt.AddRange(k.Fragen.Offen.Select(q => q.Art + " " + q.Antworten[q.OhneAntwort].Schluessel)); Antworte(k); } Ist.Gleich(Fahrtstand.AmBerg, f.Stand, "am Berg"); }

    /// <summary>Für die Proben im Browser: danach zeigt die Oberfläche die Seite, auf der man jetzt ist.</summary>
    public static void Zeige(Spielkern kern, string was)
    {
        if (was.StartsWith("seite ", StringComparison.Ordinal)) { kern.Bruecke.Senden("start", "zeige", new JsonObject { ["seite"] = was[6..], ["ueber"] = false }); return; }
        var k = Bringe(kern, was); string seite = k.Lage == Lebenslage.Zuhause ? Karriereseitennamen.Zuhause : Karriereseitennamen.Reise; kern.Bruecke.Senden("start", "zeige", new JsonObject { ["seite"] = seite, ["ueber"] = false });
    }
}

/// <summary>Der Tag und die Reise im World Mode, über die Knöpfe bedient (WM-SEITEN Teil B).</summary>
public static class KarriereWegTests
{
    private static void Zu(GanzeTour t) { for (int i = 0; i < 20 && t.Drueber == Karriereseitennamen.Frage; i++) t.Klick("schliessen"); }
    private static string Knopf(GanzeTour t, string id) { var k = t.Werte["bloecke"]!.AsArray().SelectMany(b => b!["knoepfe"]!.AsArray().Concat(b["zeilen"]!.AsArray().SelectMany(z => z!["knoepfe"]!.AsArray()))).FirstOrDefault(x => x!["id"]!.GetValue<string>() == id) ?? throw new PruefungFehlt($"{t.Seite}: kein Knopf {id}, nur " + t.Werte["bloecke"]!.ToJsonString()); return k["grund"]!.GetValue<string>(); }
    private static void Druecke(GanzeTour t, string id) { Zu(t); string grund = Knopf(t, id); Ist.Gleich("", grund, $"{id} geht"); t.Klick("knopf", ("id", id)); }

    private static void TourSpielen(int nr, string was)
    {
        using var t = new GanzeTour(nr, k => Karrierestart.Bringe(k, was), Console.Out); var k = t.Kern.Karrierewelt!; var f = k.SpielerAmBerg!; t.Klick("seite", ("id", Karriereseitennamen.Reise)); if (t.Seite != Karriereseitennamen.Reise) t.Klick("weiter", ("tage", 1)); Ist.Gleich(Karriereseitennamen.Reise, t.Seite, "am Ende der Straße"); int ich = k.Spieler; int geld = k.Geld.Konto(ich);
        Druecke(t, "zum_berg"); for (int i = 0; i < 300 && t.Seite == Karriereseitennamen.Reise; i++) { if (t.Drueber is not null) { t.Klick("antwort", ("nr", 0)); continue; } var b = t.Werte["bloecke"]!.ToJsonString(); Druecke(t, b.Contains("\"wahl0\"") ? "wahl0" : b.Contains("\"da\",\"text\"") ? "da" : b.Contains("\"packen\"") ? "packen" : i % 2 == 0 ? b.Contains("\"tag_gehen\"") ? "tag_gehen" : "ein_tag" : "bis_da"); }
        Ist.Gleich(Seitennamen.Packliste, t.Seite, "erst wird gepackt"); Console.WriteLine($"  {k.Heute} {t.Werte["gepackt"]} fehlt: {string.Join(", ", t.Werte["fehlt"]!.AsArray().Select(x => x!["name"]))}"); t.Klick("los"); bool bericht = t.BisZumBericht(); k = t.Kern.Karrierewelt!; f = k.Fahrten.Finde(f.Nr) ?? f;
        if (bericht) { Console.WriteLine("  " + string.Join("; ", t.Werte["zeilen"]!.AsArray().Select(z => $"{z!["name"]}: {z["wert"]}"))); t.Klick("neue_tour"); }
        string zuletzt = "";      // die letzte Antwort kann „andere Vorschläge“ heißen, beim zweiten Mal wird die erste genommen
        for (int i = 0; i < 400 && t.Kern.Karrierewelt!.Lage != Lebenslage.Zuhause; i++) { if (t.Drueber is not null) { string frage = t.Werte["text"]!.ToJsonString(); t.Klick("antwort", ("nr", frage == zuletzt ? 0 : t.Werte["antworten"]!.AsArray().Count - 1)); zuletzt = frage; continue; } var b = t.Werte["bloecke"]!.ToJsonString(); Druecke(t, b.Contains("\"wahl0\"") ? "wahl0" : b.Contains("\"da\",\"text\"") ? "da" : b.Contains("\"bis_da\"") ? "bis_da" : "ankommen"); }
        k = t.Kern.Karrierewelt!; Ist.Gleich(Lebenslage.Zuhause, k.Lage, $"wieder zuhause, {k.Heute}, {t.Werte["text"]?.ToJsonString()}"); Ist.Wahr(t.Kern.Gelaende is null && t.Kern.Bergtour is null && t.Kern.Expedition is null, "vom Berg bleibt zuhause nichts liegen"); var tour = k.Ruhm.TourenVon(ich).LastOrDefault(); Console.WriteLine($"  {k.Heute}, lebt {k.SpielerLebt}, {t.Klicks} Klicks, im Tourenbuch: {tour?.Ziel} {tour?.Route} {tour?.Ausgang}, oben {tour?.Oben.Count}");
        Ist.Wahr(tour is not null && tour.Ziel == f.Ziel, "die Tour steht im Tourenbuch");
    }
    /// <summary>Ein Abenteuer aussuchen, mit einem Freund planen und die Seiten dazu ansehen (F31).</summary>
    [Pruefung]
    public static void Ein_Abenteuer_planen()
    {
        using var t = new GanzeTour(31, k => Karrierestart.Bringe(k, "heim"), Console.Out); var k = t.Kern.Karrierewelt!; int ich = k.Spieler; var gesehen = new List<string>(); string Seite() { Zu(t); if (t.Werte["bloecke"] is null) return t.Seite + " " + t.Werte.ToJsonString(); string s = string.Join(" | ", t.Werte["bloecke"]!.AsArray().Select(b => $"[{b!["titel"]}] " + string.Join("; ", b["zeilen"]!.AsArray().Select(z => $"{z!["name"]}: {z["wert"]}")) + " " + string.Join(" ", b["text"]?.AsArray().Select(x => x!.ToString()) ?? Array.Empty<string>()))); Ist.Wahr(!s.Contains('\u2064') && !s.Contains('['+"karriere"), s); return s; }
        t.Zeig(Karriereseitennamen.Tour); Zu(t); string wohin = Seite(); Console.WriteLine("  " + wohin[..Math.Min(1500, wohin.Length)]); Ist.Wahr(wohin.Contains("Greenland, east to west") && !wohin.Contains("South Pole"), "1963 nach Grönland, aber noch nicht zum Südpol");
        int nr = t.Kern.Abenteuerregeln.Alle.Where(x => (t.Kern.Abenteuerweg(x.Ziel).AnreiseAb ?? 0) <= 1963).OrderByDescending(x => x.Stufe * 1000 + x.Berg).ThenBy(x => x.Kurz, StringComparer.Ordinal).ToList().FindIndex(x => x.Kurz == "patagonien_nord"); Druecke(t, "abenteuer" + nr); Console.WriteLine("  " + Seite()); var zeile = t.Werte["bloecke"]!.AsArray().SelectMany(b => b!["zeilen"]!.AsArray()).SelectMany(z => z!["knoepfe"]!.AsArray()).FirstOrDefault(x => x!["id"]!.GetValue<string>().StartsWith("mit", StringComparison.Ordinal) && x["grund"]!.GetValue<string>().Length == 0); Ist.Wahr(zeile is not null, "jemand kommt mit"); t.Klick("knopf", ("id", zeile!["id"]!.GetValue<string>())); Druecke(t, "planen");
        var f = k.Fahrten.Von(ich).FirstOrDefault(f => f.Art == Fahrtart.Abenteuer) ?? throw new PruefungFehlt("keine Fahrt " + Seite()); Console.WriteLine("  " + Seite()); Ist.Gleich(2, f.Leute.Count, "zu zweit"); Ist.Gleich(11, f.BergAb.Month, "im November dort"); foreach (string s in new[] { Karriereseitennamen.Vorhaben, Karriereseitennamen.Anreise, Karriereseitennamen.Welt, Karriereseitennamen.Kalender }) { t.Zeig(s); Zu(t); gesehen.Add(t.Werte.ToJsonString()); }
        foreach (string kurz in new[] { "suedpol", "tenere", "amazonas_fuss" }) { string ziel = t.Kern.Abenteuerregeln.Alle.First(a => a.Kurz == kurz).Ziel; Ist.Wahr(k.Ruhm.SchonGeschafft(ziel) == (kurz != "amazonas_fuss"), kurz + " schon geschafft"); } Ist.Gleich("Roald Amundsen", k.Ruhm.ChronikAm(t.Kern.Abenteuerregeln.Alle.First(a => a.Kurz == "suedpol").Ziel).Single().Name, "wer zuerst am Südpol war");
        foreach (string s in gesehen) Ist.Wahr(!s.Contains('\u2064') && !s.Contains("\\u2064"), "kein doppelter Name " + s[..200]); Karrierestart.Fahre(k, f); Console.WriteLine($"  {k.Heute} angekommen");
    }
    /// <summary>Beim Planen steht, was der Nachschub kostet, und er lässt sich dort und auf der Seite der Fahrt weglassen (NACHSCHUB).</summary>
    [Pruefung]
    public static void Nachschub_beim_Planen()
    {
        using var t = new GanzeTour(31, k => Karrierestart.Bringe(k, "heim"), null); var k = t.Kern.Karrierewelt!; int ich = k.Spieler; string Zeile(string id) => t.Werte["bloecke"]!.AsArray().SelectMany(b => b!["zeilen"]!.AsArray()).FirstOrDefault(z => z!["id"]?.ToString() == id)?.ToJsonString() ?? ""; string Name(string n) => t.Werte["bloecke"]!.AsArray().SelectMany(b => b!["zeilen"]!.AsArray()).FirstOrDefault(z => z!["name"]?.ToString() == n)?["wert"]!.ToString() ?? "";
        void Auf(string kurz) { t.Zeig(Karriereseitennamen.Zuhause); t.Zeig(Karriereseitennamen.Tour); Zu(t); if (t.Werte.ToJsonString().Contains("\"anders\"")) Druecke(t, "anders"); int nr = t.Kern.Abenteuerregeln.Alle.Where(x => (t.Kern.Abenteuerweg(x.Ziel).AnreiseAb ?? 0) <= k.Heute.Year).OrderByDescending(x => x.Stufe * 1000 + x.Berg).ThenBy(x => x.Kurz, StringComparer.Ordinal).ToList().FindIndex(x => x.Kurz == kurz); Druecke(t, "abenteuer" + nr); Zu(t); if (t.Werte["bloecke"] is null) Console.WriteLine(t.Hier + t.Werte.ToJsonString()[..300]); }
        Auf("amazonas_fuss"); string wald = Name("Supplies"); Console.WriteLine("  " + wald); Ist.Wahr(wald.Contains("2 M a day"), wald); Auf("patagonien_nord"); Ist.Gleich("", Name("Supplies"), "nichts zu bestellen, also keine Zeile");
        Auf("groenland_laengs"); Console.WriteLine("  " + Zeile("nachschub")); Ist.Wahr(Name("Supplies").Contains("1 flight") && Name("Supplies").Contains("500 M"), Name("Supplies")); string mit = Name("Cost"), tage = Zeile("tage"); ((Geldthema)k.Geld).BeginneMit(ich, Berufe.Reich, 8000); int konto = k.Geld.Konto(ich); /* ohne Arbeit fehlt kein Lohn */
        void Setze(int m) => k.Verteiler.Schritt(() => Karriere.Fix11.Innen.Rufe(k.Geld, "Buche", ich, m - k.Geld.Konto(ich), "Sonstiges")); void Neu() { t.Klick("zeile_aendern", ("zeile", "ab"), ("richtung", 1)); t.Klick("zeile_aendern", ("zeile", "ab"), ("richtung", -1)); }
        bool satz = false; for (int m = -2000; m < 6000 && !satz; m += 100) { Setze(m); Neu(); string zeile = Zeile("nachschub"); satz = zeile.Contains("you have enough money"); if (satz) Console.WriteLine($"  Kosten {Name("Cost")}, hat {Name("You have for it")}: {zeile}"); } Ist.Wahr(satz, "die Seite sagt, dass es ohne Nachschub reicht"); Setze(konto); Neu();
        t.Klick("zeile_aendern", ("zeile", "nachschub"), ("richtung", 1)); Console.WriteLine("  " + mit + " auf " + Name("Cost") + ", " + Name("Supplies")); Ist.Wahr(Name("Supplies").StartsWith("None", StringComparison.Ordinal), Name("Supplies")); Ist.Wahr(mit != Name("Cost") && tage != Zeile("tage"), "ohne kostet es weniger und dauert länger");
        string knopf = t.Werte.ToJsonString(); Druecke(t, "planen"); var f = k.Fahrten.Von(ich).FirstOrDefault(f => f.Art == Fahrtart.Abenteuer) ?? throw new PruefungFehlt("keine Fahrt " + knopf); Ist.Wahr(f.OhneNachschub, "die Fahrt übernimmt es"); int lang = f.BergBis.DayNumber - f.BergAb.DayNumber; Zu(t); Druecke(t, "nachschub"); Ist.Wahr(!f.OhneNachschub && f.BergBis.DayNumber - f.BergAb.DayNumber < lang, "doch bestellt"); Console.WriteLine("  " + string.Join("; ", t.Werte["bloecke"]!.AsArray().First(b => b!["id"]?.ToString() == "kosten")!["zeilen"]!.AsArray().Select(z => $"{z!["name"]}: {z["wert"]}"))); Ist.Wahr(Name("Supply flights").Contains("500 M"), "der Flug steht bei den Kosten"); Druecke(t, "nachschub"); Ist.Wahr(f.OhneNachschub, "und wieder weg");
    }
    /// <summary>Ein Abenteuer in der Karriere, von der Ankunft bis nach Hause (F31): Es ist dasselbe wie im einzelnen Spiel, kostet Kamele, lehrt etwas und steht danach im Tourenbuch und im Lebenslauf.</summary>
    [Pruefung]
    public static void Ein_Abenteuer_ueber_die_Knoepfe()
    {
        foreach (var (nr, wohin) in new[] { (21, "tenere"), (22, "patagonien_nord"), (23, "jostedalsbreen") })
        {
            using var t = new GanzeTour(nr, k => Karrierestart.Bringe(k, "abenteuer " + wohin), Console.Out); var k = t.Kern.Karrierewelt!; var f = k.SpielerAmBerg!; int ich = k.Spieler, geld = k.Geld.Konto(ich); double ruhm = k.Ruhm.Ansehen(ich); Ist.Gleich(Fahrtart.Abenteuer, f.Art, "ein Abenteuer"); t.Klick("seite", ("id", Karriereseitennamen.Reise)); if (t.Seite != Karriereseitennamen.Reise) t.Klick("weiter", ("tage", 1));
            Ist.Wahr(!t.Werte.ToJsonString().Contains('\u2064') && !t.Werte.ToJsonString().Contains("\\u2064"), "kein doppelter Name"); Druecke(t, "zum_berg"); Ist.Gleich(Seitennamen.Proviant, t.Seite, "erst wird gepackt"); t.Klick("zurueck"); Ist.Gleich(Karriereseitennamen.Reise, t.Seite, "zurück zur Reise"); Druecke(t, "packen"); t.Klick("los"); Ist.Gleich(Seitennamen.Abenteuer, t.Seite, "unterwegs"); var los = k.Heute; Ist.Gleich(los, t.Kern.Abenteuer!.Beginn, "heute geht es los");
            for (int i = 0; i < 3000 && t.Hier != Seitennamen.Bericht; i++) { if (i == 7) { string vorher = Karriere.Weltprobe.Stand(t.Kern.Karrierewelt!); t.Lade(); Ist.Gleich(vorher, Karriere.Weltprobe.Stand(t.Kern.Karrierewelt!), "nach dem Laden dieselbe Welt"); Ist.Gleich(Seitennamen.Abenteuer, t.Hier, "nach dem Laden weiter unterwegs"); } if (t.Hier == Seitennamen.Frage) { t.Klick("antwort", ("nr", 0)); continue; } var w = t.Werte["wahl"]!.AsArray(); if (w.Count > 0) t.Klick("wahl", ("nr", w[0]!["nr"]!.DeepClone())); else t.Klick("weiter", ("wie", i % 3 == 0 ? "tag" : "ereignis")); }
            k = t.Kern.Karrierewelt!; Console.WriteLine($"  {wohin} {los} bis {k.Heute}: " + string.Join("; ", t.Werte["zeilen"]!.AsArray().Select(z => $"{z!["name"]}: {z["wert"]}"))); Ist.Wahr(t.Werte["geschichte"]!.GetValue<bool>(), "auf dem Knopf steht Weiter (5I N32)"); t.Klick("neue_tour"); k = t.Kern.Karrierewelt!;
            for (int i = 0; i < 400 && k.Lage != Lebenslage.Zuhause && k.SpielerLebt; i++) { if (t.Drueber is not null) { t.Klick("antwort", ("nr", t.Werte["antworten"]!.AsArray().Count - 1)); continue; } Druecke(t, "ankommen"); k = t.Kern.Karrierewelt!; }
            var tour = k.Ruhm.TourenVon(ich).LastOrDefault(); Console.WriteLine($"  {k.Heute}, lebt {k.SpielerLebt}, {tour?.Ziel} {tour?.Ausgang} oben {tour?.Oben.Count}, Wert {tour?.Wert:0}, Ansehen {ruhm:0} auf {k.Ruhm.Ansehen(ich):0}, Ruhm {k.Ruhm.Ruhm(ich):0}, Geld {geld} auf {k.Geld.Konto(ich)}"); Ist.Wahr(t.Kern.Abenteuer is null, "nichts bleibt liegen"); Ist.Gleich(f.Ziel, tour?.Ziel, "es steht im Tourenbuch");
            Ist.Wahr(Karriere.Fix11.Innen.Feld<List<Seitenthema.Tourbuch>>(k.Seiten, "_berichte").Any(b => b.Ziel == f.Ziel && b.Zeilen.Length > 2), "der Bericht steht im Lebenslauf"); if (tour!.Oben.Contains(ich)) { Ist.Wahr(k.Ruhm.Ansehen(ich) > ruhm, "es bringt Ansehen"); Ist.Wahr(t.Kern.Abenteuerbuch.Von(f.Ziel).Begangen == t.Kern.Abenteuerregeln.Angabe(f.Ziel).Begangen + 1, "es zählt einmal"); }
        }
    }
    /// <summary>Nachschub kostet (NACHSCHUB): auf dem Eis je Ort einen Flug, im Dschungel das Essen in den Dörfern. ganz durchgespielt, mit Laden unterwegs.</summary>
    [Pruefung] public static void Mit_Nachschub_durch_das_Eis() => MitNachschub(41, "groenland_laengs");
    [Pruefung] public static void Mit_Nachschub_durch_den_Dschungel() => MitNachschub(42, "amazonas_fuss");
    private static void MitNachschub(int nr, string wohin)
    {
        using var t = new GanzeTour(nr, k => Karrierestart.Bringe(k, "abenteuer " + wohin), null); var k = t.Kern.Karrierewelt!; var f = k.SpielerAmBerg!; int ich = k.Spieler; foreach (int w in f.Leute) for (int i = 0; i < k.Bestand[w].Kletterer.Koennen.Length; i++) k.Bestand[w].Kletterer.Koennen[i] = 10; var log = new List<string>(); string stelle = "";
        string Seite() { string s = t.Seite == Seitennamen.Proviant ? string.Join(" | ", t.Werte["nachschub"]!.AsArray().Select(x => $"{x!["name"]}={x["an"]}").Concat(t.Werte["zeilen"]!.AsArray().Concat(t.Werte["angaben"]!.AsArray()).Select(x => $"{x!["name"]}: {x["wert"]}"))) : ""; if (s.Length > 0) log.Add("PACKEN " + s); return s; }
        t.Klick("seite", ("id", Karriereseitennamen.Reise)); if (t.Seite != Karriereseitennamen.Reise) t.Klick("weiter", ("tage", 1)); Druecke(t, "zum_berg"); string packen = Seite(); int voll = k.Geld.Konto(ich), flug = k.Geld.Flugpreis;
        if (wohin == "groenland_laengs")
        {
            Ist.Gleich(1, k.Geld.BezahlteFluege(f.Nr) ?? -1, "ein Flug ist bezahlt"); Ist.Wahr(packen.Contains("DYE-2") && packen.Contains("500 M"), packen); int ort = t.Werte["nachschub"]![0]!["nr"]!.GetValue<int>(); t.Klick("nachschub", ("nr", ort)); Ist.Wahr(Seite().Contains("You get back"), "ohne den Flug kommt das Geld zurück"); t.Klick("nachschub", ("nr", ort)); Ist.Wahr(!Seite().Contains("You get back"), "doch wieder bestellt");
            // War er nicht geplant, zahlen sie ihn beim Losgehen. Wer es nicht hat, kommt so nicht los
            var kasse = ((System.Collections.IDictionary)Karriere.Fix11.Innen.Feld<object>(k.Geld, "_kassen"))[f.Nr]!; kasse.GetType().GetField("Fluege")!.SetValue(kasse, 0); void Setze(int m) => k.Verteiler.Schritt(() => Karriere.Fix11.Innen.Rufe(k.Geld, "Buche", ich, m - k.Geld.Konto(ich), "Sonstiges")); Setze(100); t.Klick("zeile_aendern", ("zeile", "funk"), ("richtung", 1)); t.Klick("zeile_aendern", ("zeile", "funk"), ("richtung", 1)); Ist.Wahr(Seite().Contains("you don't have that much"), "es steht da, dass das Geld nicht reicht"); t.Klick("los"); Ist.Gleich(Seitennamen.Proviant, t.Seite, "so geht es nicht los"); Setze(voll); var dabei = f.Leute.Where(w => k.Bestand.Lebt(w) && !f.Geblieben.Contains(w)).ToArray(); flug = (int)Math.Ceiling(flug / (double)dabei.Count(w => !k.Geld.ReiseFrei(f.Nr, w)));
        }
        else { Ist.Wahr(packen.Contains("Food on the way"), packen); flug = 0; }
        k = t.Kern.Karrierewelt!; Ist.Gleich(voll, k.Geld.Konto(ich), "beim Packen ist noch nichts bezahlt"); t.Klick("los"); k = t.Kern.Karrierewelt!; Ist.Gleich(voll - flug, k.Geld.Konto(ich), "was geplant war, ist schon bezahlt, den Rest teilen sie sich"); Ist.Wahr(t.Kern.Abenteuer!.EssenMehr is < 0, "das meiste Essen ist noch nicht gekauft"); double essen = 0; int mal = 0;
        for (int i = 0; i < 6000 && t.Hier != Seitennamen.Bericht; i++)
        {
            if (i % (wohin == "amazonas_fuss" ? 40 : 8) == 7) { string vorher = Karriere.Weltprobe.Stand(t.Kern.Karrierewelt!); t.Lade(); mal++; Ist.Gleich(vorher, Karriere.Weltprobe.Stand(t.Kern.Karrierewelt!), "nach dem Laden dieselbe Welt"); Ist.Gleich(Seitennamen.Abenteuer, t.Hier, "nach dem Laden weiter unterwegs"); }
            if (t.Kern.Abenteuer is { EssenMehr: { } em }) essen = em; if (t.Hier == Seitennamen.Frage) { log.Add("FRAGE " + t.Werte.ToJsonString()); t.Klick("antwort", ("nr", 0)); continue; }
            string jetzt = $"{t.Werte["titel"]} :: {string.Join(" / ", t.Werte["text"]!.AsArray().Select(x => x!.ToString()))}" + (t.Werte["frage"]!.ToString() is { Length: > 0 } fr ? " ?? " + fr + " [" + string.Join("|", t.Werte["wahl"]!.AsArray().Select(x => x!["name"] + " " + x["zeit"])) + "]" : ""); if (jetzt != stelle) log.Add(stelle = jetzt);
            var w = t.Werte["wahl"]!.AsArray(); if (w.Count > 0) t.Klick("wahl", ("nr", w[0]!["nr"]!.DeepClone())); else t.Klick("weiter", ("wie", "ereignis"));
        }
        log.Add("BERICHT " + string.Join("; ", t.Werte["zeilen"]!.AsArray().Select(z => $"{z!["name"]}: {z["wert"]}"))); File.WriteAllLines(Path.Combine(Path.GetTempPath(), "nachschub_" + wohin + ".txt"), log); Ist.Gleich(Seitennamen.Bericht, t.Hier, "es geht zu Ende"); k = t.Kern.Karrierewelt!; int danach = k.Geld.Konto(ich); t.Klick("neue_tour"); k = t.Kern.Karrierewelt!;
        for (int i = 0; i < 1500 && k.Lage != Lebenslage.Zuhause && k.SpielerLebt; i++) { if (t.Drueber is not null) { t.Klick("antwort", ("nr", t.Werte["antworten"]!.AsArray().Count - 1)); continue; } Druecke(t, "ankommen"); k = t.Kern.Karrierewelt!; }
        Console.WriteLine($"  {wohin}: {mal} mal geladen, {log.Count} Szenen, {log[^1]}; Essen gegen den Plan {essen:0} Tage, Konto {voll} auf {danach}, zuhause {k.Geld.Konto(ich)}, lebt {k.SpielerLebt}"); var tour = k.Ruhm.TourenVon(ich).LastOrDefault(); Ist.Gleich(f.Ziel, tour?.Ziel, "es steht im Tourenbuch"); Ist.Wahr(t.Kern.Abenteuer is null, "nichts bleibt liegen");
    }
    [Pruefung] public static void Eine_Tour_ueber_die_Knoepfe_von_der_Strasse_bis_wieder_nach_Hause() { foreach (int nr in new[] { 1, 2, 3 }) TourSpielen(nr, "tour"); }
    [Pruefung] public static void Eine_Expedition_mit_Anmarsch_und_Rueckmarsch_ueber_die_Knoepfe() { foreach (int nr in new[] { 4, 5 }) TourSpielen(nr, "expedition"); }

    /// <summary>Mit eigenem Team auf fremder Genehmigung, und als Leiter mit einem fremden Team auf der eigenen (P235). Am Berg sind beide auf derselben Karte, und was ausgemacht ist, gilt dort.</summary>
    [Pruefung]
    public static void Ein_eigenes_Team_bei_einer_grossen_Expedition_ueber_die_Knoepfe()
    {
        foreach (string was in new[] { "mitlauf", "mitlauf_leiter" })
        {
            using var t = new GanzeTour(5, k => Karrierestart.Bringe(k, was), Console.Out); var k = t.Kern.Karrierewelt!; var f = k.SpielerAmBerg!; t.Klick("seite", ("id", Karriereseitennamen.Reise)); if (t.Seite != Karriereseitennamen.Reise) t.Klick("weiter", ("tage", 1));
            Druecke(t, "zum_berg"); for (int i = 0; i < 300 && t.Seite == Karriereseitennamen.Reise; i++) { if (t.Drueber is not null) { t.Klick("antwort", ("nr", 0)); continue; } var b = t.Werte["bloecke"]!.ToJsonString(); Druecke(t, b.Contains("\"wahl0\"") ? "wahl0" : b.Contains("\"da\",\"text\"") ? "da" : b.Contains("\"packen\"") ? "packen" : i % 2 == 0 ? b.Contains("\"tag_gehen\"") ? "tag_gehen" : "ein_tag" : "bis_da"); }
            Ist.Gleich(Seitennamen.Packliste, t.Seite, "gepackt wird wie immer"); t.Klick("los"); bool steht = false; for (int i = 0; i < 6 && !steht && t.Seite == Seitennamen.Expedition && t.Drueber is null; i++) { t.Klick("vorspulen", ("wie", "tag")); steht = t.Werte.ToJsonString().Contains("You have a deal", StringComparison.Ordinal); } if (was == "mitlauf") Ist.Wahr(steht, "auf der Seite steht, was ausgemacht ist"); bool bericht = t.BisZumBericht(); var m = t.Kern.Expedition?.Mitlauf; Console.WriteLine($"  {was}: {t.Kern.Karrierewelt!.Heute}, Team {m?.IstTeam}, Hilfe getan {m?.Erfuellt}, {m?.Arbeitstage} Arbeitstage, gebrochen {m?.Gebrochen}, die anderen versucht {m?.AndereVersucht} vorbei {m?.AndereVorbei}, {t.Klicks} Klicks, Bericht {bericht}");
            Ist.Wahr(m is not null, "am Berg gilt, was ausgemacht ist"); Ist.Gleich(was == "mitlauf", m!.IstTeam, "wer mitläuft"); if (bericht) t.Klick("neue_tour"); string zuletzt = ""; for (int i = 0; i < 400 && t.Kern.Karrierewelt!.Lage != Lebenslage.Zuhause; i++) { if (t.Drueber is not null) { string frage = t.Werte["text"]!.ToJsonString(); t.Klick("antwort", ("nr", frage == zuletzt ? 0 : t.Werte["antworten"]!.AsArray().Count - 1)); zuletzt = frage; continue; } var b = t.Werte["bloecke"]!.ToJsonString(); Druecke(t, b.Contains("\"wahl0\"") ? "wahl0" : b.Contains("\"da\",\"text\"") ? "da" : b.Contains("\"bis_da\"") ? "bis_da" : "ankommen"); } Ist.Gleich(Lebenslage.Zuhause, t.Kern.Karrierewelt!.Lage, "wieder zuhause");
        }
    }

    /// <summary>Für eine Firma am Everest führen (P166, Anfrage 85): mit Kunden, anderen Führern und Hochträgern auf der Karte. Danach sind die Fremden wieder weg.</summary>
    [Pruefung]
    public static void Eine_Firmenfahrt_mit_Kunden_auf_der_Karte()
    {
        using var t = new GanzeTour(9, k => Karrierestart.Bringe(k, "firma"), Console.Out); var k = t.Kern.Karrierewelt!; var f = k.SpielerAmBerg!; int ich = k.Spieler, leute = t.Kern.Kartei.Alle.Count(), bestand = k.Bestand.Alle.Count(); var g = t.Kern.Teamregeln.Firmen.Everest(k.Heute.Year, t.Kern.Teamregeln.Firmen.Wege.First(w => w.Ziel == f.Ziel && w.Route == f.Route).Seite!); Console.WriteLine($"  {k.Heute} {k.Lage} {f.Stand} bis {f.BergBis} Karte {k.Zeit.HatKarte(f.Ziel)} selbst {!k.Expeditionen.FirmaVonSelbst(f)}"); t.Klick("seite", ("id", Karriereseitennamen.Reise)); if (t.Seite != Karriereseitennamen.Reise) t.Klick("weiter", ("tage", 1)); Zu(t);
        Druecke(t, "zum_berg"); Ist.Gleich(Seitennamen.Packliste, t.Seite, "gepackt wird wie immer"); Console.WriteLine($"  {k.Heute} {f.Ziel}, {t.Werte["spalten"]!.AsArray().Count - 1} Leute, {g}, fehlt: {string.Join(", ", t.Werte["fehlt"]!.AsArray().Select(x => x!["name"]))}"); Ist.Gleich(g.Kunden + g.FuehrerAusland, t.Werte["spalten"]!.AsArray().Count - 1, "Kunden und Führer"); var gepackt = t.Werte["lager"]!.AsArray().Select(l => l!["was"]!.GetValue<string>()).ToArray(); t.Klick("los"); Ist.Gleich(Seitennamen.Expedition, t.Seite, "im Basislager"); Ist.Gleich(string.Join(" | ", t.Kern.Expedition!.Plan.Bedarf.Select(b => Math.Round(b.MaterialKg))), string.Join(" | ", gepackt.Select(x => x.Split(' ')[0])), "dieselben Hochträger und dieselben Lager wie beim Packen (EICHEN-P)"); Ist.Gleich(g.FuehrerNepal, t.Kern.Expedition!.Leute.Count(l => l.Hochtraeger), "so viele nepalesische Führer wie in der Tabelle (FIX-18)"); Ist.Gleich(g.Kunden, t.Kern.Expedition!.Leute.Count(t.Kern.Expedition!.NurGast), "so viele Gäste"); Ist.Wahr(t.Kern.Expedition!.Leute.Count(l => l.Hochtraeger) > 0, "mit Hochträgern");
        if (t.BisZumBericht()) { Console.WriteLine("  " + string.Join("; ", t.Werte["zeilen"]!.AsArray().Select(z => $"{z!["name"]}: {z["wert"]}"))); t.Klick("neue_tour"); } k = t.Kern.Karrierewelt!;
        for (int i = 0; i < 400 && k.Lage != Lebenslage.Zuhause; i++) { if (t.Drueber is not null) { t.Klick("antwort", ("nr", t.Werte["antworten"]!.AsArray().Count - 1)); continue; } Druecke(t, "ankommen"); } var tour = k.Ruhm.TourenVon(ich).LastOrDefault(); Console.WriteLine($"  {k.Heute}, lebt {k.SpielerLebt}, {t.Klicks} Klicks, {tour?.Ausgang}, oben {tour?.Oben.Count}");
        Ist.Gleich(Lebenslage.Zuhause, k.Lage, "wieder zuhause"); Ist.Gleich(leute, t.Kern.Kartei.Alle.Count() - (k.Bestand.Alle.Count() - bestand) - k.Fragen.Offen.Count(q => q.Art == "expeditionen/hochtraeger"), "von den Kunden bleibt niemand in der Kartei");
    }

    /// <summary>Eine Führung, selbst gespielt (P90): Der Lohn kommt aus dem Wochenplan, die Kunden sind danach wieder weg, und niemand ist auf einer Fahrt.</summary>
    [Pruefung]
    public static void Eine_Fuehrung_selbst_gespielt()
    {
        using var t = new GanzeTour(6, k => Karrierestart.Bringe(k, "fuehrer"), Console.Out); var k = t.Kern.Karrierewelt!; var f = Karrierestart.Fuehrung(k)!; int ich = k.Spieler, geld = k.Geld.Konto(ich), leute = t.Kern.Kartei.Alle.Count(), bestand = k.Bestand.Alle.Count(); var am = k.Heute; Zu(t);
        Druecke(t, "fuehren"); Ist.Gleich(Seitennamen.Packliste, t.Seite, "gepackt wird wie immer"); var namen = t.Werte["spalten"]!.AsArray().Select(s => s!["name"]!.GetValue<string>()).ToArray(); foreach (string n in f.Kunden) Ist.Wahr(namen.Contains(n), $"{n} kommt mit, {string.Join(", ", namen)}"); t.Klick("los"); if (t.BisZumBericht()) { Console.WriteLine("  " + string.Join("; ", t.Werte["zeilen"]!.AsArray().Select(z => $"{z!["name"]}: {z["wert"]}"))); t.Klick("neue_tour"); }
        k = t.Kern.Karrierewelt!; Console.WriteLine($"  {am} bis {k.Heute}, {f.Ziel}, {geld} M, danach {k.Geld.Konto(ich)} M, lebt {k.SpielerLebt}"); Ist.Wahr(k.Heute > am, "die Tage sind vergangen"); Ist.Wahr(k.Heute.DayNumber - am.DayNumber <= f.Tage + 3, "länger als gebucht warten die Kunden nicht"); Ist.Gleich(leute, t.Kern.Kartei.Alle.Count() - (k.Bestand.Alle.Count() - bestand), "von den Kunden bleibt niemand in der Kartei"); Ist.Wahr(t.Kern.Gelaende is null, "und keine Karte"); Ist.Gleich(0, k.Fahrten.Von(ich).Count, "keine Fahrt");
    }

    /// <summary>Jede Seite öffnen und wieder verlassen ändert am Spielstand nichts (AUFTRAG_WM_SEITEN, Punkt 8).</summary>
    [Pruefung]
    public static void Ansehen_aendert_nichts()
    {
        foreach (string was in new[] { "heim", "tour", "fuehrer" })
        {
            using var t = new GanzeTour(7, k => Karrierestart.Bringe(k, was)); var k = t.Kern.Karrierewelt!; string Stand() => System.Text.Json.JsonSerializer.Serialize(t.Kern.Speicherstand().Stand.Where(x => x.Key is not ("seite" or "ueber" or "teile")).ToDictionary(x => x.Key, x => x.Value?.ToJsonString())); t.Klick("seite", ("id", Karriereseitennamen.Zuhause)); Zu(t); string vorher = Stand(); void Gleich(string wo) { string n = Stand(); if (n == vorher) return; int i = 0; while (i < Math.Min(n.Length, vorher.Length) && n[i] == vorher[i]) i++; throw new PruefungFehlt($"{was}: {wo} hat den Spielstand geändert, {vorher[Math.Max(0, i - 120)..Math.Min(vorher.Length, i + 60)]} statt {n[Math.Max(0, i - 120)..Math.Min(n.Length, i + 60)]}"); }
            foreach (string s in Karriereseitennamen.Menue) { t.Klick("seite", ("id", s)); Gleich(s); } t.Klick("seite", ("id", Karriereseitennamen.Vorhaben)); Druecke(t, "neu"); Gleich("Tour planen"); t.Klick("suchen", ("text", "Matterhorn")); Druecke(t, "berg0"); Gleich("ein Berg"); for (int i = 0; i < 3; i++) t.Klick("zeile_aendern", ("zeile", "ab"), ("richtung", 1)); if (was == "tour") Ist.Wahr(t.Werte.ToJsonString().Contains("No 3D view", StringComparison.Ordinal), "am Berg steht dabei, warum es gerade nicht geht"); else { Druecke(t, "in_3d"); Ist.Gleich(Seitennamen.Route, t.Seite, "die Routen in 3D"); t.Berg("offen", ("ordner", ""), ("stand", "")); t.Klick("zurueck"); Ist.Gleich(Karriereseitennamen.Tour, t.Seite, "zurück zum Plan"); Gleich("Routen in 3D"); } t.Klick("zurueck"); Gleich("zurück");
            if (k.Fragen.Offen.Count > 0) { t.Klick("fragen"); Gleich("eine Frage"); }
        }
    }

    /// <summary>Zuhause planen, die Route in 3D aussuchen und die Fahrt wieder absagen, alles über die Knöpfe.</summary>
    [Pruefung]
    public static void Eine_Tour_planen_aendern_und_absagen()
    {
        using var t = new GanzeTour(8, k => Karrierestart.Bringe(k, "heim")); var k = t.Kern.Karrierewelt!; int ich = k.Spieler; Zu(t); foreach (var f0 in k.Fahrten.Von(ich).ToArray()) VorhabenWeg(k, f0); t.Klick("seite", ("id", Karriereseitennamen.Vorhaben)); Druecke(t, "neu"); t.Klick("suchen", ("text", "Matterhorn")); Druecke(t, "berg0"); Console.WriteLine("  " + string.Join("; ", t.Werte["bloecke"]!.AsArray()[0]!["zeilen"]!.AsArray().Select(z => $"{z!["name"]}: {z["wert"]}")));
        Druecke(t, "in_3d"); t.Berg("offen", ("ordner", ""), ("stand", "")); var routen = t.Werte["routen"]!.AsArray(); Ist.Wahr(routen.Count > 2, "es gibt Routen"); string welche = routen[1]!["id"]!.GetValue<string>(); if (!routen[1]!["an"]!.GetValue<bool>()) t.Klick("waehlen", ("id", welche)); t.Klick("planen"); Ist.Gleich(Karriereseitennamen.Tour, t.Seite, "zurück zum Plan"); var freund = t.Werte["bloecke"]!.AsArray().First(b => b!["id"]!.GetValue<string>() == "wer")!["zeilen"]!.AsArray().SelectMany(z => z!["knoepfe"]!.AsArray()).FirstOrDefault(x => x!["grund"]!.GetValue<string>() == ""); if (freund is not null) Druecke(t, freund["id"]!.GetValue<string>());
        Druecke(t, "planen"); Ist.Gleich(Karriereseitennamen.Fahrt, t.Seite, "die Fahrt steht"); for (int i = 0; i < 9 && t.Drueber is not null; i++) t.Klick("schliessen"); var f = k.Fahrten.Von(ich).Last(); Ist.Gleich(welche, f.Route, "mit der Route aus der 3D-Ansicht"); var ab = f.Abreise; t.Klick("zeile_aendern", ("zeile", "ab"), ("richtung", 1)); Console.WriteLine($"  {f.Ziel} {f.Route} {ab} dann {f.Abreise}, {f.Leute.Count} Leute"); Ist.Gleich(ab.AddDays(7), f.Abreise, "eine Woche später"); Druecke(t, "absagen"); Ist.Gleich(Fahrtstand.Geplant, f.Stand, "erst nach der Rückfrage"); Druecke(t, "absagen"); Ist.Gleich(Fahrtstand.Geplatzt, f.Stand, "abgesagt");
    }
    private static void VorhabenWeg(Karrierewelt k, Fahrt f) => k.Verteiler.Schritt(() => { if (f.Stand == Fahrtstand.Geplant) { if (f.Leiter == k.Spieler) k.Fahrten.SageAb(f, Platzgrund.Abgesagt); else k.Fahrten.Heraus(f, k.Spieler, Ausfallgrund.Abgesagt); } });
}
