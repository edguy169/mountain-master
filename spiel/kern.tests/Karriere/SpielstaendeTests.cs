using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Seiten.Karriere;

namespace MountainMaster.Tests.Karriere;

/// <summary>Berichtigung zu WM-G: Jeder Spielstand ist entweder eine einzelne Tour oder eine Karriere, und beides liegt beliebig oft nebeneinander.</summary>
public static class SpielstaendeTests
{
    private static Karrierewelt Karriere(Spielkern kern, int tage)
    {
        Ist.Wahr(kern.NeuerSpielstand(), "neuer Spielstand"); var ich = Weltprobe.Spieler(kern); var k = kern.BeginneKarriere(new Karriereangaben(160, ich.Nummer, 3)); var bis = k.Heute.AddDays(tage); for (int i = 0; i < 3 * tage && k.Heute < bis; i++) k.Weiter(bis.DayNumber - k.Heute.DayNumber); return k;
    }
    private static string Tour(Spielkern k) => k.Speicherstand().Stand.ToJsonString();

    [Pruefung]
    public static void Tour_und_Karriere_liegen_nebeneinander_und_beruehren_sich_nicht()
    {
        string ordner = SeitenTests.NeuerOrdner();
        try
        {
            using var s = new SeitenTests.Spieler(ordner, 7); var kern = s.Kern; Ist.Gleich(0, kern.Spielstaende.Count, "am Anfang gibt es keinen");
            // Eine Tour, die gerade läuft, dann eine Karriere, dann noch eine, dann wieder eine Tour
            SpielstandSeitenTests.GeheLos(s, 2); string tourSeite = kern.Ablauf.Seite, tour = Tour(kern), eins = kern.Standkennung; Ist.Gleich(Spielart.Tour, kern.Art, "eine einzelne Tour");
            var k = Karriere(kern, 40); string karriere = Weltprobe.Stand(k), zwei = kern.Standkennung;
            Ist.Wahr(kern.Art == Spielart.Karriere && zwei != eins && !kern.Werte.TourLaeuft && kern.Expedition is null && kern.Bergtour is null && kern.Welt is null, "von der Tour ist im Speicher nichts mehr da"); int leute = k.Bestand.Alle.Count(); Ist.Wahr(leute is >= 160 and < 175, $"die Leute dieser Karriere, dazu ein paar Neue seit Januar ({leute})"); Ist.Wahr(kern.Kartei.Anzahl <= leute + 2, "dazu höchstens der Vorschlag für die nächste Auswahl vor einer Tour");
            var k2 = Karriere(kern, 5); string karriere2 = Weltprobe.Stand(k2), drei = kern.Standkennung;
            Ist.Wahr(kern.NeuerSpielstand(), "eine neue Tour im Menü"); Ist.Wahr(kern.Karrierewelt is null && kern.Art == Spielart.Tour && kern.Kartei.Anzahl <= 2, "die Karriere läuft nicht im Hintergrund mit"); kern.KarriereFolgtDemBerg();
            string vier = kern.Standkennung; kern.Werte.NeueTour(); kern.Ablauf.Geladen(MountainMaster.Kern.Seiten.Seitennamen.Ziel); Ist.Wahr(kern.SpeichereStand(), "auch die zweite Tour lässt sich speichern");
            // Die Liste nennt die Art, und jeder Stand ist genau so, wie er verlassen wurde
            var liste = kern.Spielstaende.ToDictionary(x => x.Kennung); Ist.Gleich(4, liste.Count, "vier nebeneinander"); Ist.Wahr(liste.Values.All(x => x.Lesbar && x.Angaben is not null), "alle lesbar");
            Ist.Folge(new[] { Spielart.Tour, Spielart.Karriere, Spielart.Karriere, Spielart.Tour }, new[] { eins, zwei, drei, vier }.Select(x => liste[x].Art).ToArray(), "die Art steht in der Liste");
            Ist.Gleich("1963-02-10", liste[zwei].Angaben!.Tag, "mit dem Tag der Karriere"); Ist.Wahr(liste[zwei].Angaben!.Name.Length > 0 && liste[eins].Angaben is { Laeuft: true, Gebiet: Ort.Eiger } && liste[vier].Angaben is { Laeuft: false }, "und worum es geht");
            Ist.Wahr(kern.LadeStand(zwei), "zurück in die erste Karriere"); Ist.Gleich(karriere, Weltprobe.Stand(kern.Karrierewelt!), "sie steht, wo sie stand"); Ist.Gleich(Karriereseitennamen.Zuhause, kern.Ablauf.Seite, "Laden öffnet die Karriere"); Ist.Gleich(zwei, kern.Standkennung, "und gespeichert wird wieder dort");
            kern.Karrierewelt!.Weiter(10); string weiter = Weltprobe.Stand(kern.Karrierewelt!);
            Ist.Wahr(kern.LadeStand(eins), "zurück zur ersten Tour"); Ist.Gleich(tour, Tour(kern), "sie ist unverändert"); Ist.Wahr(kern.Karrierewelt is null && kern.Werte.TourLaeuft && kern.Ablauf.Seite == tourSeite, "Laden öffnet die Tour");
            Ist.Wahr(kern.LadeStand(drei), "die zweite Karriere"); Ist.Gleich(karriere2, Weltprobe.Stand(kern.Karrierewelt!), "auch unberührt"); Ist.Wahr(kern.LadeStand(zwei), "noch einmal die erste"); Ist.Gleich(weiter, Weltprobe.Stand(kern.Karrierewelt!), "beim Wechsel wurde vorher gespeichert");
        }
        finally { Ort.Aufraeumen(ordner); }
    }

    [Pruefung]
    public static void Alte_Spielstaende_sind_Touren_und_nie_ist_einer_beides()
    {
        string ordner = SeitenTests.NeuerOrdner();
        try
        {
            using (var s = new SeitenTests.Spieler(ordner, 7)) { SpielstandSeitenTests.GeheLos(s, 2); Ist.Wahr(s.Kern.Speichere(), "gespeichert"); }
            string pfad = SpielstandDatei.Pfad(ordner, SpielstandDatei.Erste); var o = JsonNode.Parse(File.ReadAllText(pfad))!.AsObject(); Ist.Folge(new[] { "version", "art", "angaben", "wuerfel", "summe", "stand" }, o.Select(x => x.Key).ToArray(), "Art und Angaben stehen vorn");
            o.Remove("art"); o.Remove("angaben"); File.WriteAllText(pfad, o.ToJsonString());      // so sah er vorher aus
            using var n = new SeitenTests.Spieler(ordner, 8); var kern = n.Kern; Ist.Wahr(kern.Spielstaende.Single() is { Kennung: SpielstandDatei.Erste, Art: Spielart.Tour, Lesbar: true, Angaben: null }, "ein alter gilt als Tour");
            Ist.Wahr(kern.LadeStand(SpielstandDatei.Erste) && kern.Werte.TourLaeuft && kern.Art == Spielart.Tour, "und lädt weiter");
            Ist.Wirft<InvalidOperationException>(() => kern.BeginneKarriere(new Karriereangaben(160)), "mitten in einer Tour beginnt keine Karriere"); Karriere(kern, 1);
            var falsch = kern.Speicherstand(); falsch.Art = Spielart.Tour; Ist.Wirft<SpielstandException>(() => kern.Uebernehme(falsch), "eine Tour mit einer Karriere darin gibt es nicht"); Ist.Wahr(kern.Karrierewelt is not null, "das laufende Spiel bleibt");
            falsch = kern.Speicherstand(); falsch.Stand.Remove("karriere"); falsch.Stand.Remove(Spielkern.TeileListe); Ist.Wirft<SpielstandException>(() => kern.Uebernehme(falsch), "und keine Karriere ohne ihre Welt"); Ist.Wahr(kern.SpeichereStand(), "gespeichert");
            // Eine kaputte Datei bleibt in der Liste stehen, sagt es und stört die anderen nicht
            string kaputt = SpielstandDatei.Pfad(ordner, "kaputt"); File.WriteAllText(kaputt, "{\"version\":1,"); File.WriteAllText(kaputt + ".sicherung-v1-x", "x"); var liste = kern.Spielstaende; Ist.Wahr(liste.Count == 3 && !liste.Single(x => x.Kennung == "kaputt").Lesbar, "Sicherungen stehen nicht in der Liste"); string vorher = Weltprobe.Stand(kern.Karrierewelt!);
            Ist.Wahr(!kern.LadeStand("kaputt") && kern.SpielstandProblem is not null, "sie lädt nicht"); Ist.Gleich(vorher, Weltprobe.Stand(kern.Karrierewelt!), "die Karriere läuft weiter"); Ist.Wahr(!kern.LadeStand("gibt_es_nicht"), "eine fremde Kennung auch nicht");
        }
        finally { Ort.Aufraeumen(ordner); }
    }

    [Pruefung]
    public static void Kopien_und_Speichern_von_selbst_gelten_je_Spielstand()
    {
        string ordner = SeitenTests.NeuerOrdner();
        try
        {
            using var s = new SeitenTests.Spieler(ordner, 7); var kern = s.Kern; SpielstandSeitenTests.GeheLos(s, 2, endgueltig: true); string hart = kern.Standkennung;
            Ist.Wahr(kern.Spielstaende.Single().Angaben is { Endgueltig: true }, "mit endgültigem Tod steht er schon in der Datei"); Ist.Gleich(null, kern.KopiereStand(hart), "eine Kopie wäre das freie Laden durch die Hintertür (P22)"); Ist.Wahr(!kern.LadeStand(hart), "neu laden geht auch nicht");
            byte[] tour = File.ReadAllBytes(kern.Standpfad!); var k = Karriere(kern, 20); byte[] nachWechsel = File.ReadAllBytes(SpielstandDatei.Pfad(ordner, hart)); Ist.Wahr(kern.SpeichereStand(), "die Karriere speichert in ihre eigene Datei"); Ist.Wahr(File.ReadAllBytes(SpielstandDatei.Pfad(ordner, hart)).SequenceEqual(nachWechsel) && tour.Length > 0, "die Datei der Tour bleibt, wie sie war");
            string alt = Weltprobe.Stand(k), eigen = kern.Standkennung; string? kopie = kern.KopiereStand(eigen); Ist.Wahr(kopie is not null, "eine Karriere lässt sich kopieren"); k.Weiter(15); Ist.Wahr(kern.SpeichereStand(), "das Original läuft weiter");
            Ist.Wahr(kern.LadeStand(kopie!), "die Kopie"); Ist.Gleich(alt, Weltprobe.Stand(kern.Karrierewelt!), "steht noch beim alten Tag"); Ist.Wahr(kern.LadeStand(hart), "von dort zurück in die Tour mit endgültigem Tod geht, denn es ist ihr letzter Stand"); Ist.Wahr(kern.SpeichertVonSelbst, "sie speichert weiter von selbst");
        }
        finally { Ort.Aufraeumen(ordner); }
    }

    /// <summary>Im Ordner steht, wer wo unterwegs ist. Alte Dateien laden weiter und heißen nach dem nächsten Speichern lesbar (SPIELTEST-2, Punkt 37).</summary>
    [Pruefung]
    public static void Die_Dateien_heissen_lesbar()
    {
        string ordner = Path.Combine(Path.GetTempPath(), "mm_namen_" + Guid.NewGuid().ToString("N"));
        try
        {
            string[] Da(string wo) => Directory.GetFiles(wo, "*.json").Select(f => Path.GetFileName(f)!).Where(f => f.EndsWith(").json") || f.StartsWith("spielstand")).Order().ToArray(); string neben = Path.Combine(ordner, "spielstaende"), stand;
            using (var s = new SeitenTests.Spieler(ordner, 7))
            {
                var kern = s.Kern; SpielstandSeitenTests.GeheLos(s, 2); Ist.Wahr(kern.Speichere(), "speichern"); var eins = Da(ordner).Single(); string wer = kern.Werte.Standtitel.Name; Console.WriteLine("       " + eins); Ist.Wahr(wer.Length > 0 && eins.StartsWith(wer + ", ") && eins.EndsWith(" (1).json"), "Name vorn, Nummer hinten");
                // So sah es vorher aus
                stand = File.ReadAllText(kern.SpielstandPfad!); File.Move(kern.SpielstandPfad!, Path.Combine(ordner, "spielstand.json")); Ist.Wahr(kern.SpielstandPfad!.EndsWith("spielstand.json"), "die alte Datei gilt weiter"); Ist.Wahr(kern.Lade(), "und lädt"); Ist.Wahr(kern.Speichere(), "gespeichert"); Ist.Gleich(eins, Da(ordner).Single(), "danach heißt sie lesbar und die alte ist weg");
                Karriere(kern, 3); Ist.Wahr(kern.SpeichereStand(), "eine Karriere"); var zwei = Da(neben).Single(); Console.WriteLine("       " + zwei); Ist.Wahr(zwei.EndsWith(" (2).json"), "die nächste Nummer"); Ist.Gleich("2", kern.Standkennung, "unter derselben Kennung");
                string? auf = null; kern.OrdnerGewuenscht += o => auf = o; s.Sende("menue", "ordner"); Ist.Gleich(ordner, auf, "der Knopf im Menü öffnet den Ordner");
            }
            // Eine Kopie aus dem Explorer behält ihren Namen und steht als eigener Stand in der Liste
            File.Copy(Directory.GetFiles(neben).Single(), Path.Combine(neben, "Meine Kopie.json")); using var n = new SeitenTests.Spieler(ordner, 8); Ist.Gleich("2|Meine Kopie|spielstand", string.Join('|', n.Kern.Spielstaende.Select(k => k.Kennung).Order(StringComparer.Ordinal)), "alle drei"); Ist.Wahr(n.Kern.LadeStand("Meine Kopie") && n.Kern.SpeichereStand(), "sie lädt und speichert"); Ist.Wahr(File.Exists(Path.Combine(neben, "Meine Kopie.json")), "unter ihrem Namen");
        }
        finally { if (Directory.Exists(ordner)) Directory.Delete(ordner, true); }
    }
}
