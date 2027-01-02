using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere.Fix11;
using static MountainMaster.Tests.Karriere.Expeditionen.Expeditionsprobe;
using static MountainMaster.Tests.Karriere.Expeditionen.VereinTests;

namespace MountainMaster.Tests.Karriere.Expeditionen;

/// <summary>Ostblock, China, der Pass, im Westen bleiben und was am 1. Januar 1963 schon lief (P83, P187, P230, P279).</summary>
public static class StaatTests
{
    private static Karrierewelt? _welt; private static Karrierewelt Welt() { if (_welt is null) { _welt = Weltprobe.Neu(1000, 7); Weltprobe.Laufe(_welt, new DateOnly(1963, 1, 10)); _welt.Kern.Texte.WaehleSprache("de"); } return _welt; }
    private static int Nr(Karrierewelt k, string name) => k.Bestand.Alle.First(p => p.Name == name).Nummer;

    [Pruefung]
    public static void Am_ersten_Januar_hat_jeder_Verein_seinen_Organisator()
    {
        var k = Welt(); var l = k.Expeditionen.Vereine; Ist.Gleich(39, l.Count, "37 Vereine und zwei Staaten"); Ist.Wahr(l.All(v => v.Organisator > 0), "jeder hat einen"); Ist.Gleich(l.Count, l.Select(v => v.Organisator).Distinct().Count(), "keiner zwei");
        foreach (var (wer, verein) in new[] { ("Karl Hellerkamm", "verein_05"), ("Nicholas Clifford", "verein_01"), ("Martin Warden", "verein_21"), ("Toshiro Imamura", "verein_09"), ("Mike Barnes", "verein_22"), ("Eric Shelton", "verein_23") }) Ist.Gleich(verein, k.Expeditionen.Verein(Nr(k, wer)), wer); foreach (var v in l) { var g = Geber(k, v.Kennung); Ist.Gleich(g.Land, k.Regeln.LandDeutsch(k.Bestand[v.Organisator].Kletterer.Land) is var d && g.Art == Geberart.Staat && g.Land == "Russland" ? "Russland" : d, "aus dem eigenen Land"); }
        Ist.Wahr(l.Count(v => v.Ziel.Length > 0) > 20, "die meisten haben gleich ein Ziel"); var nepal = l.Where(v => v.Ziel.Length > 0 && (Geber(k, v.Kennung).Ziele & Foerderziel.Hoehe) != 0 && (Geber(k, v.Kennung).Ziele & ~(Foerderziel.Hoehe | Foerderziel.Neues)) == 0); Ist.Wahr(nepal.All(v => k.Regeln.Berge[v.Ziel].Hoehe >= 7000), "wer Höhe fördert, will hoch hinaus");
    }

    [Pruefung]
    public static void Die_zwanzig_Expeditionen_vom_Anfang_laufen_unter_dem_richtigen_Dach()
    {
        var k = Welt(); var start = k.Fahrten.Alle.Where(f => k.Leute.Startexpedition(f.Nr) is not null).ToArray(); Fahrt An(string berg, string land) => start.First(f => k.Regeln.Berge[f.Ziel].Name == berg && k.Leute.Startexpedition(f.Nr)!.Team == land); Console.WriteLine("  " + start.Length + " Expeditionen"); Ist.Wahr(start.Length >= 18, "fast alle gehen auf");
        var everest = An("Mount Everest", "USA"); var p = k.Expeditionen.Von(everest.Nr)!; Ist.Wahr(p.Art == Expeditionsart.Belagerung && p.HochtraegerZahl == 37 && p.Flaschen > 0, $"Everest: {p.Art}, {p.HochtraegerZahl} Hochträger"); Ist.Wahr(k.Expeditionen.DarfLos(everest.Nr), "ihre Genehmigung haben sie");
        var nanga = An("Nanga Parbat", "Deutschland"); int karl = Nr(k, "Karl Hellerkamm"); Ist.Gleich("verein_05", k.Expeditionen.GeberVon(nanga.Nr), "die Erkundung gehört zu seinem Verein"); Ist.Wahr(!nanga.Leute.Contains(karl) && nanga.Leiter != karl && k.Expeditionen.ImBasislager(nanga.Nr).Any(u => u.Wer == karl), "er klettert nicht und sitzt im Basislager"); Ist.Gleich(karl, k.Expeditionen.Organisator(nanga.Nr), "auf die Beine gestellt hat er sie"); Ist.Gleich(nanga.Ziel, k.Expeditionen.Vereine.First(v => v.Kennung == "verein_05").Ziel, "danach will der Verein hinauf");
        var china = An("Shishapangma", "China"); Ist.Gleich("staat_02", k.Expeditionen.GeberVon(china.Nr), "China schickt der Staat"); Ist.Gleich(china.Ziel, k.Expeditionen.Vereine.First(v => v.Kennung == "staat_02").Ziel, "und kommt 1964 wieder");
        var kangri = An("Baltoro Kangri", "Japan"); Ist.Wahr(!k.Expeditionen.DarfLos(kangri.Nr), "der Antrag läuft noch"); Weltprobe.Laufe(k, new DateOnly(1963, 2, 2)); Ist.Wahr(k.Expeditionen.DarfLos(kangri.Nr), "am 1. Februar ist er durch"); _welt = null;
    }

    [Pruefung]
    public static void Der_Staat_plant_das_ganze_Jahr()
    {
        var k = Welt(); _welt = null; var russen = k.Planung.Landsleute("Sowjetunion").ToArray(); Ist.Wahr(russen.Length > 30, "genug Leute"); var kader = russen.Where(w => k.Leute.Rolle(w) == Leuterolle.Kletterer && k.Leute.KannKlettern(w)).ToArray(); Ist.Wahr(kader.All(k.Expeditionen.StaatPlant), "für alle plant der Staat"); Ist.Gleich("staat_01", k.Expeditionen.Verein(kader[0]), "sie gehören zum Kader"); Ist.Wahr(k.Planung.Landsleute("Polen").All(w => !k.Expeditionen.StaatPlant(w)), "in Polen plant jeder selbst");
        var geplant = kader.SelectMany(k.Fahrten.Von).Where(f => f.Von == "expeditionen").Distinct().ToArray(); Console.WriteLine($"  {kader.Length} im Kader, {geplant.Length} Touren vom Staat, " + string.Join(", ", geplant.GroupBy(f => k.Regeln.Berge[f.Ziel].Gebietsname).Select(g => g.Key + " " + g.Count()))); Ist.Wahr(geplant.Count(f => f.Abreise.Month is 7 or 8) >= kader.Length / 8, "Sommerlager und Meisterschaft"); Ist.Wahr(kader.Count(w => k.Fahrten.Von(w).Any(f => f.Von == "expeditionen")) > kader.Length * .6, "die meisten sind dabei"); foreach (var f in geplant.Where(f => f.Abreise.Month < 8)) if (k.Fern.Routen(f.Ziel).FirstOrDefault(r => r.Id == f.Route) is { } r && f.Leute.All(kader.Contains)) Ist.Wahr(Math.Max(r.Fels, r.Eis) <= f.Leute.Min(k.Planung.SchwersteTour) + 1, "höchstens einen Grad schwerer als im Tourenbuch");
        var besuch = k.Fahrten.Alle.Where(f => f.Von == "expeditionen" && f.Abreise.Month is 6 or 7 && !f.Leute.All(russen.Contains) && k.Regeln.Berge[f.Ziel].Laender.Any(l => l is "Georgien" or "Russland" or "Tadschikistan" or "Kirgisistan")).ToArray(); Console.WriteLine("  Besuch: " + string.Join("; ", besuch.Select(f => k.Regeln.LandDeutsch(k.Bestand[f.Leiter].Kletterer.Land) + " " + f.Leute.Count + " an " + k.Regeln.Berge[f.Ziel].Name))); Ist.Wahr(besuch.Any(f => k.Bestand[f.Leiter].Kletterer.Land == "FRENCH"), "1963 sind die Franzosen eingeladen"); Ist.Wahr(besuch.Any(f => k.Bestand[f.Leiter].Kletterer.Land == "POLISH"), "und Polen kommen jeden Sommer"); Ist.Wahr(besuch.All(f => k.Expeditionen.DarfLos(f.Nr)), "wer eingeladen ist, darf hinein");
        Weltprobe.Laufe(k, new DateOnly(1964, 1, 10)); Ist.Wahr(kader.Where(k.Bestand.Lebt).SelectMany(k.Fahrten.Von).All(f => f.Von != "planung" || k.Zeit.IstHausberg(f.Leiter, f.Ziel)), "selbst geht niemand weiter weg als an die Hausberge"); Ist.Wahr(k.Fahrten.Alle.Any(f => f.Von == "expeditionen" && f.Abreise.Month is 5 or 6 && k.Bestand[f.Leiter].Kletterer.Land is "RUSSIAN" or "KAZAKH" or "GEORGIAN" or "KYRGYZ" && k.Regeln.Berge[f.Ziel].Laender.Contains("Frankreich")), "im Jahr nach den Franzosen kommt der Gegenbesuch");
    }

    [Pruefung]
    public static void Wer_im_Ostblock_lebt_braucht_einen_Pass()
    {
        var k = Welt(); var polen = k.Planung.Landsleute("Polen").ToArray(); int west = k.Planung.Landsleute("Österreich")[0]; string eiger = k.Regeln.Berge.Alle.First(b => b.Name == "Eiger").Id, everest = k.Regeln.Berge.Alle.First(b => b.Name == "Mount Everest").Id; var beste = Innen.Feld<SortedSet<int>>(k.Expeditionen, "_pass"); double Anteil(IEnumerable<int> wer, int jahr) { int ja = 0, n = 0; foreach (int w in wer) for (int t = 0; t < 40; t++) { n++; if (k.Expeditionen.PassKlappt(w, west, eiger, new DateOnly(jahr, 1, 1).AddDays(t * 7))) ja++; } return ja / (double)Math.Max(1, n); }
        var gute = polen.Where(beste.Contains).ToArray(); var andere = polen.Except(gute).ToArray(); Ist.Wahr(gute.Length == Math.Min(10, polen.Length), "die zehn Besten"); double a = Anteil(gute, 1965), b = Anteil(andere, 1965), c = Anteil(andere, 1975); Console.WriteLine($"  Pass für die Besten {a:P0}, die anderen {b:P0}, ab 1970 {c:P0}"); Ist.Wahr(a is > .4 and < .6 && b == 0 && (andere.Length == 0 || c is > .4 and < .6), "so oft wie im Konzept"); Ist.Gleich(1.0, Anteil(polen, 1990), "ab 1990 darf jeder"); Ist.Wahr(k.Expeditionen.PassKlappt(west, polen[0], eiger, new DateOnly(1965, 7, 1)), "im Westen fragt niemand"); Ist.Wahr(!k.Expeditionen.PassKlappt(polen[0], polen[0], eiger, new DateOnly(1965, 7, 1)), "allein in die Alpen darf er nicht");
        var tatra = k.Regeln.Berge.Alle.FirstOrDefault(x => x.Laender.Contains("Polen") || x.Laender.Contains("Slowakei")); if (tatra is not null) Ist.Wahr(k.Expeditionen.PassKlappt(polen[0], polen[0], tatra.Id, new DateOnly(1965, 7, 1)), "in die Tatra schon"); int von = 0; for (int i = 0; i < 3; i++) if (k.Expeditionen.PassKlappt(polen[i], polen[i], everest, new DateOnly(1965, 3, 1))) von++; Ist.Wahr(von > 0, "eine Expedition im Jahr geht hinaus");
    }

    [Pruefung]
    public static void Im_Westen_bleiben_kann_man_nur_einmal_im_Leben_leicht()
    {
        foreach (string wie in new[] { "westen_bleiben", "westen_heim" })
        {
            var (k, ich, _, _) = Lage(5000); foreach (var z in k.Fahrten.Von(ich).ToArray()) k.Verteiler.Schritt(() => k.Fahrten.SageAb(z, Platzgrund.Abgesagt)); string alt = k.Bestand[ich].Kletterer.Land; k.Bestand[ich].Kletterer.Land = "POLISH"; k.Bestand[ich].Kletterer.Heimat = "Zakopane"; k.Verteiler.Schritt(() => k.Planung.NeuesLand(ich, alt)); string eiger = k.Regeln.Berge.Alle.First(b => b.Name == "Eiger").Id; Fahrt? f = null; k.Verteiler.Schritt(() => f = k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, eiger, "", ich, new[] { ich }, k.Heute.AddDays(200), 10)).Fahrt); Raeume(k); Karrierefrage? q = null; for (int i = 0; i < 260 && q is null; i++) { k.Weiter(1); q = k.Offen("expeditionen/westen"); foreach (var x in k.Fragen.Offen.Where(x => x.Art != "expeditionen/westen").ToArray()) k.Fragen.Beantworte(x.Nr, x.OhneAntwort); }
            if (q is null) throw new PruefungFehlt("niemand fragt ihn, " + f!.Stand); Console.WriteLine("  " + Satz(k, q)); Ist.Gleich(1, q.OhneAntwort, "ohne Antwort fährt er heim"); Antworte(k, q, wie); if (wie == "westen_heim") { Ist.Gleich("POLISH", k.Bestand[ich].Kletterer.Land, "er bleibt Pole"); continue; } k.Weiter(1); Ist.Gleich("SWISS", k.Bestand[ich].Kletterer.Land, "jetzt gehört er zur Schweiz"); Ist.Gleich(0, Math.Max(0, k.Geld.Konto(ich)), "sein Geld ist weg"); Ist.Gleich(Kern.Karriere.Geld.Berufe.Hilfsarbeit, k.Geld.Beruf(ich), "er fängt als Hilfsarbeiter an"); Ist.Wahr(k.Planung.Landsleute("Schweiz").Contains(ich) && !k.Planung.Landsleute("Polen").Contains(ich), "und steht auf der richtigen Liste");
        }
    }

    [Pruefung]
    public static void Im_Kader_setzt_der_Staat_auch_die_Touren_des_Spielers_an()
    {
        var k = Weltprobe.Neu(1000, 7, WeiterspielenTests.MitFragen, true); int ich = k.Spieler; string alt = k.Bestand[ich].Kletterer.Land; (k.Bestand[ich].Kletterer.Land, k.Bestand[ich].Kletterer.Heimat) = ("RUSSIAN", "Moskau"); for (int i = 0; i < 10; i++) k.Bestand[ich].Kletterer.Koennen[i] = 7; k.Verteiler.Schritt(() => k.Planung.NeuesLand(ich, alt)); k.Kern.Texte.WaehleSprache("de"); var saetze = new List<string>(); while (k.Heute < new DateOnly(1963, 12, 1)) { foreach (var h in k.Weiter(1).Halte) if (h.Text is { } t) saetze.Add(k.Kern.Texte.Hole(t)); foreach (var q in k.Fragen.Offen.ToArray()) { Ist.Wahr(q.Art != "planung/tour" || k.Heute < new DateOnly(1963, 1, 5), "niemand schlägt ihm eigene Touren vor"); k.Fragen.Beantworte(q.Nr, q.OhneAntwort); } }
        foreach (string s in saetze.Where(s => s.Contains("Staat") || s.Contains("Sommerlager") || s.Contains("Meisterschaft") || s.Contains("Gruppe")).Distinct().Take(6)) Console.WriteLine("  " + s); Ist.Wahr(saetze.Any(s => s.StartsWith("Sommerlager", StringComparison.Ordinal)), "das Lager wird ihm angesagt"); k.Verteiler.Schritt(() => Ist.Wahr(k.Planung.Plane(ich, new Tourvorschlag(Vorhabenart.Tour, k.Regeln.Berge.Alle.First(b => b.Name == "Ushba").Id, "", k.Heute.AddMonths(7), 10, 0, Array.Empty<int>())) is null, "selbst planen darf er dort nicht"));
    }
}
