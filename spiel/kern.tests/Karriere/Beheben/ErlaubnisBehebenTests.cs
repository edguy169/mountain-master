using System.Collections;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere.Expeditionen;
using static MountainMaster.Tests.Karriere.Expeditionen.Expeditionsprobe;
using static MountainMaster.Tests.Karriere.Fix11.Innen;

namespace MountainMaster.Tests.Karriere.Beheben;

/// <summary>REDWM 16, 42, 45, 46, 49, 50, 57, 59 bis 62 und 65: Genehmigungen, die Daten dazu und was die Fragen zeigen.</summary>
public static class ErlaubnisBehebenTests
{
    private const string Pumori = EinladungTests.Pumori;
    private static string Ziel(Karrierewelt k, string name) => k.Regeln.Berge.Alle.First(b => b.Name == name).Id;
    private static object? Regel(Karrierewelt k, string berg, int jahr, int leute, int monat = 9) => Rufe(k.Expeditionen, "Regel", 0, Ziel(k, berg), new DateOnly(jahr, monat, 10), leute, 0);
    /// <summary>Eine Genehmigung, die schon erteilt ist.</summary>
    private static object Erteilt(Karrierewelt k, Fahrt f, string land, int preis)
    {
        var t = k.Expeditionen.GetType().GetNestedType("Antrag", System.Reflection.BindingFlags.NonPublic)!; var a = Activator.CreateInstance(t)!; var r = Feld<object>(k.Expeditionen, "R");
        foreach (var (n, x) in new (string, object)[] { ("Fahrt", f.Nr), ("Preis", preis), ("Gestellt", k.Heute.DayNumber), ("Von", f.Abreise.DayNumber), ("Bis", f.Rueckkehr.DayNumber), ("Land", land), ("Ziel", f.Ziel), ("Saison", Rufe(r, "Saison", f.Abreise)!), ("Erteilt", true) }) Setze(a, n, x); Feld<IDictionary>(k.Expeditionen, "_antrag")[f.Nr] = a; return a;
    }

    [Pruefung]
    public static void Nr45_bis_47_jeder_Name_in_den_Daten_gehoert_zu_einem_Berg()
    {
        var k = Griffe.Welt(81); var namen = k.Regeln.Berge.Alle.Select(b => b.Name).ToHashSet(StringComparer.Ordinal); var d = k.Regeln.Daten["genehmigungen"]; var fehlt = d.GetProperty("einzelne_berge").EnumerateArray().SelectMany(e => e.GetProperty("berge").EnumerateArray()).Select(x => x.GetString()!).Where(n => !namen.Contains(n)).Distinct().Order(StringComparer.Ordinal).ToArray();
        // Diese Trekkingberge gibt es auf den Karten noch nicht. Kommt einer dazu, fällt er hier auf, und der Name muss passen
        var nochNicht = new[] { "Abi", "Bokta", "Cherigo", "Chulu East", "Chulu West", "Ganja La Chuli", "Kongde Ri", "Kusum Kanguru", "Kyajo Ri", "Larkya", "Parchemuche", "Pharilapcha", "Pisang Peak", "Ramdung", "Yubra Himal" };
        Console.WriteLine("  nicht auf den Karten: " + string.Join(", ", fehlt)); Ist.Gleich("", string.Join(", ", fehlt.Except(nochNicht)), "falsch geschrieben oder neu"); Ist.Gleich(400, Feld<int>(Regel(k, "Kilimanjaro", 1985, 4)!, "Preis"), "Eintritt je Person"); Ist.Gleich((100, 0), (Feld<int>(Regel(k, "Yala Peak", 2005, 4)!, "Preis"), Feld<int>(Regel(k, "Yala Peak", 2005, 4)!, "VorlaufMonate")), "nur die kleine Genehmigung");
        // Expeditionen von 1963 nehmen die Route, die in den Daten steht
        var e = k.Regeln.Daten["expeditionen_zum_start"].GetProperty("expeditionen").EnumerateArray().Where(x => x.TryGetProperty("route", out _)).ToArray(); int gefunden = 0; foreach (var x in e) { string berg = Ziel(k, x.GetProperty("ziele")[0].GetString()!); if (!k.Fern.HatBlatt(berg)) continue; string id = x.TryGetProperty("route_id", out var r) ? r.GetString()! : ""; Ist.Wahr(k.Fern.Routen(berg).Any(y => y.Id == id), x.GetProperty("route").GetString() + " ist auf keiner Karte"); gefunden++; }
        Ist.Wahr(gefunden >= 5, "geprüft: " + gefunden); var nanga = k.Fahrten.Alle.Concat(Weltprobe.Neu(400, 5, mitSpieler: true).Fahrten.Alle).FirstOrDefault(f => f.Ziel == Ziel(k, "Nanga Parbat") && f.Art == Fahrtart.Expedition); if (nanga is not null) Ist.Wahr(nanga.Route.Contains("RUPAL"), nanga.Route);
    }

    [Pruefung]
    public static void Nr42_bei_einer_neuen_Sperre_kommt_die_Gebuehr_wirklich_zurueck()
    {
        var (k, ich, _, fr) = Lage(200000); var f = Plane(k, ich, fr.Append(ich).ToArray(), Pumori, Expeditionsart.Selbststaendig, 30); Raeume(k); Erteilt(k, f, "Nepal", 1000); var kasse = k.Kasse(f.Nr); Tue(k, k.Geld, "MussStehen", f, true); Raeume(k); if (!k.Geld.IstBezahlt(f.Nr)) throw new PruefungFehlt("Aufbau: nicht bezahlt"); int konto = k.Geld.Konto(ich);
        int ab = k.Merkposten(); Tue(k, k.Expeditionen, "NeueSperren"); string weg = string.Join(" / ", k.Beziehungen.Tagebuch.Skip(ab).Select(z => k.Kern.Texte.Hole(z.Text))); Console.WriteLine($"  {weg} ({k.Geld.Konto(ich) - konto} M)"); Ist.Wahr(k.Geld.Konto(ich) > konto, "er bekommt seinen Anteil zurück"); Ist.Gleich(1, k.Merkposten() - ab, "ein Satz und keine zweite Ablehnung");
    }

    [Pruefung]
    public static void Nr49_und_57_Bergfuehrer_und_Hoechstzahl_gelten()
    {
        var k = Griffe.Welt(82); Ist.Gleich(12, Feld<int>(Regel(k, "Imja Tse", 1985, 4)!, "Hoechstens"), "zwölf Leute an einem Trekkingberg"); var l = k.Freie(14); var f = k.Fahrt(Ziel(k, "Imja Tse"), 200, 20, Fahrtart.Tour, l[0], l[..12]); Setze(f, "<Abreise>k__BackingField", new DateOnly(1985, 9, 1)); bool kam = true; k.Verteiler.Schritt(() => kam = k.Fahrten.Dazu(f, l[12])); Ist.Wahr(!kam && f.Leute.Count == 12, "der dreizehnte darf nicht mit"); ((Kern.Karriere.Geld.Geldthema)k.Geld).BeginneMit(l[0], "TEACHER", 1000);
        Ist.Wahr(Rufe(k.Expeditionen, "FuehrerFehlt", Ziel(k, "Kilimanjaro"), new DateOnly(1995, 9, 1), new[] { l[0] }) is true, "ab 1991 braucht man einen Bergführer"); Ist.Wahr(Rufe(k.Expeditionen, "FuehrerFehlt", Ziel(k, "Kilimanjaro"), new DateOnly(1985, 9, 1), new[] { l[0] }) is false, "vorher nicht"); ((Kern.Karriere.Geld.Geldthema)k.Geld).BeginneMit(l[1], "MOUNTAIN_GUIDE", 1000); Ist.Wahr(Rufe(k.Expeditionen, "FuehrerFehlt", Ziel(k, "Kilimanjaro"), new DateOnly(1995, 9, 1), new[] { l[0], l[1] }) is false, "ist einer dabei, reicht das");
    }

    [Pruefung]
    public static void Nr50_und_65_eine_Genehmigung_gilt_nur_so_viele_Wochen_und_der_Grund_stimmt()
    {
        var (k, ich, _, fr) = Lage(200000); string k2 = Ziel(k, "K2"); int wochen = Feld<int>(Rufe(k.Expeditionen, "Regel", ich, k2, new DateOnly(1976, 5, 10), 4, 0)!, "Wochen"); Console.WriteLine("  K2 1976: " + wochen + " Wochen"); Ist.Wahr(wochen is 6 or 8 or 12, "Wochen aus den Daten"); string rakaposhi = Ziel(k, "Rakaposhi"); var regel = Rufe(k.Expeditionen, "Regel", ich, rakaposhi, k.Heute.AddMonths(18), 4, 0)!; wochen = Feld<int>(regel, "Wochen"); if (wochen == 0) return;
        var f = Plane(k, ich, fr.Append(ich).ToArray(), rakaposhi, Expeditionsart.Selbststaendig, 18, wochen * 7 + 60); Raeume(k); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(f.Nr)); var q = Offen(k, "leer"); Console.WriteLine("  " + Satz(k, q)); Ist.Gleich("karriere_expeditionen.leer_dauer", q.Text.Schluessel, "der Grund"); Antworte(k, q, "kuerzer_bleiben"); Ist.Wahr(f.BergBis.DayNumber - f.BergAb.DayNumber < wochen * 7, "die Tour ist jetzt kürzer"); Ist.Wahr(k.Offen("expeditionen/antrag") is not null, "und er kann den Antrag stellen");
        // Ein Begleiter ist dort gesperrt
        (k, ich, _, fr) = Lage(200000); f = Plane(k, ich, fr.Append(ich).ToArray(), rakaposhi, Expeditionsart.Selbststaendig, 18); Raeume(k); Tue(k, k.Expeditionen, "Bestraft", new[] { fr[0] }, fr[0], "Pakistan", 2000, rakaposhi, "erwischt"); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(f.Nr)); q = Offen(k, "leer"); Console.WriteLine("  " + Satz(k, q)); Ist.Gleich("karriere_expeditionen.leer_begleiter", q.Text.Schluessel, "nicht zu spät, sondern er"); Antworte(k, q, "ohne_ihn"); Ist.Wahr(!f.Leute.Contains(fr[0]), "ohne ihn"); Ist.Wahr(k.Offen("expeditionen/antrag") is not null, "geht es");
    }

    [Pruefung]
    public static void Nr59_und_60_die_Frage_zeigt_was_wirklich_droht()
    {
        var (k, ich, l, fr) = Lage(200000); var f = Plane(k, ich, new[] { ich, fr[0], fr[1], fr[2] }, Pumori, Expeditionsart.Selbststaendig, 15); Raeume(k); TextRef Ohne() => (TextRef)Rufe(k.Expeditionen, "Ohne", f)!; var allein = Ohne(); var g = Plane(k, l, new[] { l, fr[3] }, Pumori, Expeditionsart.Alpinstil, 15); Raeume(k); var zwei = Ohne();
        Console.WriteLine("  " + k.Kern.Texte.Hole(allein) + " / " + k.Kern.Texte.Hole(zwei)); Ist.Wahr(int.Parse(zwei.Werte["prozent"]) > int.Parse(allein.Werte["prozent"]), "mit anderen am Berg ist die Gefahr größer"); int gebuehr = (int)Rufe(k.Expeditionen, "Gebuehr", f)!; int voll = Expeditionsstrafe(gebuehr, f.Abreise.Year); Ist.Gleich((int)Math.Ceiling(voll / 4.0), int.Parse(allein.Werte["m"]), "nur sein Anteil");
        Tue(k, k.Expeditionen, "Bestraft", new[] { ich }, ich, "Nepal", 100, Pumori, "erwischt"); Raeume(k); Ist.Gleich(10, int.Parse(Ohne().Werte["jahre"]), "beim zweiten Mal zehn Jahre");
    }
    private static int Expeditionsstrafe(int gebuehr, int jahr) => (int)typeof(Spielkern).Assembly.GetType("MountainMaster.Kern.Karriere.Expeditionen.Expeditionsregeln")!.GetMethod("Geldstrafe")!.Invoke(null, new object[] { gebuehr, jahr })!;

    [Pruefung]
    public static void Nr61_was_schon_liegt_kostet_keine_Fracht_mehr()
    {
        var (k, ich, _, fr) = Lage(200000); var f = Plane(k, ich, fr.Append(ich).ToArray(), Pumori, Expeditionsart.Selbststaendig, 15); Raeume(k); Tue(k, k.Expeditionen, "LagereEin", ich, Pumori, 5000.0); var q0 = k.Merkposten(); Ist.Gleich(0.0, (double)Rufe(k.Expeditionen, "NochKg", f, Feld<IDictionary>(k.Expeditionen, "_exp")[f.Nr])!, "nichts mehr zu schicken"); while (k.Fahrten.Finde(f.Nr) is { Stand: Fahrtstand.Geplant }) { k.Weiter(1); Ist.Wahr(k.Offen("expeditionen/material") is null, "danach wird nicht gefragt"); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.Art == "expeditionen/leer" ? q.Angabe.Split(' ').ToList().IndexOf("heimlich") : q.Art.StartsWith("expeditionen/") ? q.Vorschlag : q.OhneAntwort); }
    }

    [Pruefung]
    public static void Nr16_andere_weichen_nicht_in_ein_gesperrtes_Jahr_aus()
    {
        var (k, _, l, fr) = Lage(200000); var erster = Plane(k, l, new[] { l, fr[0] }, Pumori, Expeditionsart.Alpinstil, 15); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(erster.Nr)); for (int i = 0; i < 32; i++) { k.Weiter(1); Raeume(k); } var f = Plane(k, fr[1], new[] { fr[1], fr[2] }, Pumori, Expeditionsart.Alpinstil, 14); k.Verteiler.Schritt(() => k.Fahrten.Verschiebe(f, erster.Abreise)); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(f.Nr));
        Console.WriteLine($"  {f.Stand}, {f.Abreise}"); Ist.Wahr(f.Stand == Fahrtstand.Geplatzt || k.Expeditionen.DarfLos(f.Nr) || k.Expeditionen.Genehmigung(f.Leiter, Pumori, f.Abreise, 2).Stand != Genehmigungsstand.Gesperrt, "er plant nicht in ein Jahr, in dem der Berg zu ist");
    }
}
