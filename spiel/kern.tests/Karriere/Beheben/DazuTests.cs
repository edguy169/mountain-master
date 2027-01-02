using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using static MountainMaster.Tests.Karriere.Fix11.Innen;

namespace MountainMaster.Tests.Karriere.Beheben;

/// <summary>Was zu Teil B noch dazukam: einzelne Teile einlagern (Merkliste 58), Stellen nach ihren Erstbegehern (54), das Amt abgeben, Anfragen 114 und 115.</summary>
public static class DazuTests
{
    private const string Eiger = "OBJ_ALPS_BERNESE_ALPS_EIGER", Pumori = Expeditionen.EinladungTests.Pumori, Everest = "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST";
    private static void Ruhig(Karrierewelt k, int tage) { for (int i = 0; i < tage; i++) { k.Weiter(1); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); } }

    [Pruefung]
    public static void M58_einzelne_Teile_bleiben_dort_und_fehlen_zuhause()
    {
        var k = Griffe.Welt(101); int ich = k.Spieler; k.Sauber(ich, 20000); var teil = k.Geld.Ausruestung(ich).First(); int stueck = k.Geld.Ausruestung(ich).Count(a => a.Teil == teil.Teil); Ist.Gleich("", k.Expeditionen.LagertBei(ich), "zuhause geht es nicht"); Ist.Wahr(!k.Expeditionen.LagereTeilEin(ich, teil.Modell), "also bleibt es da");
        k.Verteiler.Schritt(() => k.Zeit.BleibeBei(ich, Pumori)); string ort = k.Expeditionen.Startort(Pumori); int konto = k.Geld.Konto(ich), m = k.Expeditionen.Teilmiete(ich, teil.Modell); k.Verteiler.Schritt(() => Ist.Wahr(k.Expeditionen.LagereTeilEin(ich, teil.Modell), "dort geht es")); Console.WriteLine($"  {teil.Modell} in {ort} für {m} M im Jahr"); Ist.Gleich(konto - m, k.Geld.Konto(ich), "die Miete für ein Jahr"); Ist.Gleich(stueck - 1, k.Geld.Ausruestung(ich).Count(a => a.Teil == teil.Teil), "es fehlt bei seinen Sachen");
        if (stueck == 1) { Ist.Wahr(!k.Geld.Hat(ich, teil.Teil) && !k.Geld.Hat(ich, teil.Teil, Eiger), "zuhause und am Eiger hat er es nicht"); Ist.Wahr(k.Geld.Hat(ich, teil.Teil, Pumori), "am Pumori schon"); } Ist.Wahr(k.Expeditionen.Eingelagertes(ich).Single() is { Teile.Count: 1, ImMonat: > 0 }, "es steht auf der Seite");
        // Speichern und laden, dann heimholen
        using var kern = new Spielkern(Ort.Wurzel(), 5); kern.Starte(); kern.Uebernehme(System.Text.Json.JsonSerializer.Deserialize<Kern.Spielstand>(System.Text.Json.JsonSerializer.Serialize(k.Kern.Speicherstand()))!); var l = kern.Karrierewelt!; Ist.Gleich(1, l.Geld.TeileBei(ich, ort).Count, "nach dem Laden noch da"); l.Verteiler.Schritt(() => Ist.Wahr(l.Expeditionen.HoleHeim(ich, Pumori), "heimschicken")); Ist.Gleich(stueck, l.Geld.Ausruestung(ich).Count(a => a.Teil == teil.Teil), "wieder zuhause"); Ist.Gleich(0, l.Expeditionen.Eingelagertes(ich).Count, "dort liegt nichts mehr");
        // Wer dorthin aufbricht, holt es sich
        k.Verteiler.Schritt(() => k.Zeit.FahrHeim(ich)); Ruhig(k, 20); k.Sauber(ich, 60000); var f = k.Fahrt(Pumori, 15, 20, Fahrtart.Tour, ich, ich); while (f.Stand == Fahrtstand.Geplant) { k.Weiter(1); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.Art == "expeditionen/leer" ? q.Angabe.Split(' ').ToList().IndexOf("heimlich") : q.Art.StartsWith("expeditionen/") ? q.Vorschlag : q.OhneAntwort); } if (f.Laeuft) Ist.Gleich(0, k.Geld.TeileBei(ich, ort).Count, "er hat es wieder bei sich");
    }

    [Pruefung]
    public static void M58_ohne_Geld_fuer_die_Miete_ist_es_weg()
    {
        var k = Griffe.Welt(102); int ich = k.Spieler; k.Sauber(ich, 5000); k.Verteiler.Schritt(() => k.Zeit.BleibeBei(ich, Pumori)); var teil = k.Geld.Ausruestung(ich).First(); k.Verteiler.Schritt(() => k.Expeditionen.LagereTeilEin(ich, teil.Modell)); string ort = k.Expeditionen.Startort(Pumori); k.Hat(ich, 0); var g = Feld<System.Collections.IDictionary>(k.Expeditionen, "_lager")[ich]!; Setze(((System.Collections.IList)g)[0]!, "Bis", k.Heute.DayNumber); int ab = k.Merkposten(); Tue(k, k.Expeditionen, "MieteFaellig", ich, ort); Ist.Gleich(0, k.Geld.TeileBei(ich, ort).Count, "verkauft"); Ist.Wahr(k.Merkposten() > ab, "er erfährt es");
    }

    [Pruefung]
    public static void Amt_im_Verein_abgeben()
    {
        var k = Griffe.Welt(103, 200); int ich = k.Spieler; var vereine = Feld<System.Collections.IDictionary>(k.Expeditionen, "_vereine"); Ist.Wahr(!k.Expeditionen.KannAmtAbgeben(ich), "ohne Amt kein Knopf"); object? v = null; foreach (object x in vereine.Values) if (k.Geld.AlleGeber(1963).Any(g => g.Kennung == Feld<string>(x, "Id") && g.Art == Geberart.Verein)) { v = x; break; } if (v is null) throw new PruefungFehlt("kein Verein"); Tue(k, k.Expeditionen, "SetzeChef", v, ich, false); foreach (var q in k.Fragen.Offen.Where(q => q.Art != "expeditionen/auftrag").ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort);
        Ist.Wahr(k.Expeditionen.KannAmtAbgeben(ich), "jetzt leitet er"); k.Verteiler.Schritt(() => Ist.Wahr(k.Expeditionen.GibAmtAb(ich), "abgeben")); Ist.Gleich("", k.Expeditionen.Verein(ich), "er leitet nichts mehr"); Ist.Wahr(k.Offen("expeditionen/auftrag") is null, "keine Frage des Vereins mehr"); Console.WriteLine("  " + k.Kern.Texte.Hole(k.Beziehungen.Tagebuch.Last().Text)); bool gefragt = false; for (int i = 0; i < 40; i++) { k.Weiter(1); foreach (var q in k.Fragen.Offen.ToArray()) { gefragt |= q.Art == "expeditionen/stelle" && q.Angabe == Feld<string>(v, "Id"); k.Fragen.Beantworte(q.Nr, q.OhneAntwort); } } Ist.Wahr(!gefragt, "derselbe Verein fragt ihn nicht gleich wieder"); Ist.Wahr(Feld<int>(v, "Chef") != ich, "jemand anderes");
    }

    [Pruefung]
    public static void Anfrage114_uebersprungene_Fuehrungen_zaehlen_fuer_jede_Route_einmal()
    {
        var k = Griffe.Welt(104); int ich = k.Spieler; var f = new Fuehrung(k.Heute, 2, Eiger, 4, new[] { "A B" }, 2); int vorher = k.Ruhm.TourenVon(ich).Count; for (int i = 0; i < 2; i++) k.Verteiler.Schritt(() => k.Verteiler.Melde(new Gefuehrt(ich, f))); Ist.Gleich(vorher + 1, k.Ruhm.TourenVon(ich).Count, "einmal, nicht zweimal"); var t = k.Ruhm.TourenVon(ich)[^1]; Ist.Wahr(t.Ziel == Eiger && t.Oben.Contains(ich), "er war oben"); k.Verteiler.Schritt(() => k.Verteiler.Melde(new Gefuehrt(ich, f with { Ziel = "" }))); Ist.Gleich(vorher + 1, k.Ruhm.TourenVon(ich).Count, "ein Skikurs zählt nicht");
    }

    [Pruefung]
    public static void Anfrage115_stirbt_ein_Kunde_hat_das_Folgen()
    {
        var k = Griffe.Welt(105); k.Kern.Texte.WaehleSprache("de"); int ich = k.Spieler; ((Geldthema)k.Geld).BeginneMit(ich, "MOUNTAIN_GUIDE", 5000); k.Verteiler.Schritt(() => k.Beziehungen.KundenTot(ich, 1, Eiger)); Console.WriteLine("  " + k.Kern.Texte.Hole(k.Beziehungen.Tagebuch.Last().Text)); Ist.Wahr(k.Beziehungen.Ruf(ich) != Partnerruf.Ruecksichtslos, "einmal macht noch keinen Ruf"); Ruhig(k, 3); k.Verteiler.Schritt(() => k.Beziehungen.KundenTot(ich, 2, Eiger)); Console.WriteLine("  " + k.Kern.Texte.Hole(k.Beziehungen.Tagebuch.Last().Text)); Ist.Gleich(Partnerruf.Ruecksichtslos, k.Beziehungen.Ruf(ich), "zweimal schon"); var s = k.Geldstand(ich); Ist.Wahr(Feld<double>(s, "Gefuehrt") > 0, "in diesem Monat kommen keine Kunden mehr");
    }

    [Pruefung]
    public static void M54_eine_Stelle_heisst_nach_dem_der_zuerst_hindurchklettert()
    {
        // Eine einzelne Tour: vorher nach der Lage, ab dem echten Jahr der echte Name
        using (var kern = new Spielkern(Ort.Wurzel(), 5)) { kern.Starte(); if (kern.Stellennamen.Auf("massiv_01_everest").FirstOrDefault(s => s.Name == "Hornbein-Couloir") is not { } h) throw new PruefungFehlt("die Liste fehlt"); Ist.Wahr(kern.Betrete("massiv_01_everest").Ok, "Everest"); kern.BaueWelt(1962 + 1, 5); Ist.Gleich("Hornbein-Couloir", kern.Gelaende!.Orte[h.Ort].Name, "ab 1963"); var frueher = kern.Stellennamen.FuerJahr("massiv_10_fitz_roy_cerro_torre", 1970); Ist.Wahr(frueher.Values.Any(n => n.De == "Schulter auf dem Nordpfeiler"), "1970 heißt sie noch nach der Lage"); Ist.Wahr(kern.Stellennamen.FuerJahr("massiv_10_fitz_roy_cerro_torre", 1985).Values.All(n => n.De != "Schulter auf dem Nordpfeiler"), "1985 nicht mehr"); }
        // Die Karriere: Hillary Step heißt nach dem, der in dieser Welt der Erste war, das Couloir erst einmal gar nicht
        var k = Griffe.Welt(106); k.Kern.Texte.WaehleSprache("de"); var l = k.Kern.Stellennamen.Auf("massiv_01_everest"); IReadOnlyDictionary<int, Kern.Welt.Ortsname> Namen() => k.Kern.Stellennamen.FuerWelt("massiv_01_everest", s => k.Ruhm.Stellenname(s.Karte, s.Ort)); var step = l.First(s => s.Name == "Hillary Step"); var couloir = l.First(s => s.Name == "Hornbein-Couloir"); var im = l.First(s => s.Name == "Im Hornbein-Couloir"); Console.WriteLine($"  {Namen()[step.Ort].De}, {Namen()[couloir.Ort].De}, {Namen()[im.Ort].De}"); Ist.Gleich("Hilliard Step", Namen()[step.Ort].De, "der Name aus dem Spiel"); Ist.Gleich(couloir.Lage, Namen()[couloir.Ort].De, "nach der Lage"); Ist.Wahr(Namen().Values.All(n => !n.De.Contains("Hornbein") && !n.De.Contains("Hillary")), "nirgends ein echter Name");
        // Jemand klettert die erste Route hindurch
        var r = k.Fern.Routen(Everest).Where(x => !x.Bekannt).First(x => couloir.Routen.Contains(x.Id)); var wer = k.Freie(2); Tue(k, k.Ruhm, "NachErsterBegehung", new RouteEroeffnet(Everest, r.Id, "x", wer, k.Heute)); string name = k.Bestand[wer[0]].Kletterer.Nachname; Console.WriteLine($"  {Namen()[couloir.Ort].De}, {Namen()[im.Ort].De}, {Namen()[im.Ort].Wo}"); Ist.Gleich(name + "-Couloir", Namen()[couloir.Ort].De, "nach ihm"); Ist.Gleich("Im " + name + "-Couloir", Namen()[im.Ort].De, "der Lagerplatz auch"); Tue(k, k.Ruhm, "NachErsterBegehung", new RouteEroeffnet(Everest, r.Id, "x", new[] { wer[1] }, k.Heute)); Ist.Gleich(name + "-Couloir", Namen()[couloir.Ort].De, "wer später kommt, ändert nichts mehr");
        // Ist es der Spieler, wird er gefragt
        k = Griffe.Welt(107); k.Kern.Texte.WaehleSprache("de"); int ich = k.Spieler; Tue(k, k.Ruhm, "NachErsterBegehung", new RouteEroeffnet(Everest, r.Id, "x", new[] { ich, wer[0] }, k.Heute)); var q = k.Offen("ruhm/stelle") ?? throw new PruefungFehlt("er wird nicht gefragt"); Console.WriteLine("  " + Expeditionen.Expeditionsprobe.Satz(k, q)); k.Fragen.Beantworte(q.Nr, 1); Ist.Gleich(k.Bestand[wer[0]].Kletterer.Nachname, k.Ruhm.Stellenname("massiv_01_everest", couloir.Ort), "er hat seinen Partner gewählt");
    }
}
