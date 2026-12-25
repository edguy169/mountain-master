using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Bewegung;
using static MountainMaster.Tests.KoerperHilfe;

namespace MountainMaster.Tests;

/// <summary>Hochträger sind Leute wie alle anderen (P163 bis P165, Fund K4).</summary>
public static class HochtraegerTests
{
    private const string Everest = "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST", NangaParbat = "OBJ_HIMALAYA_OUTSIDE_NEPAL_WESTERN_HIMALAYA_NANGA_PARBAT";
    private static readonly Hochtraegerstufe[] Stufen = Enum.GetValues<Hochtraegerstufe>();

    private static List<Kletterer> Viele(Spielkern kern, Hochtraegerstufe s, int n, string region = "Himalaya", string land = "Nepal", int jahr = 1963)
    {
        var l = new List<Kletterer>(n); var r = new Zufall(17 + (int)s);
        for (int i = 0; i < n; i++) { var kartei = i % 200 == 0 ? _kartei = new Kartei() : _kartei!; l.Add(kern.Hochtraegerregeln.Wuerfle(kern.Anlage, kartei, r, s, region, land, jahr)); }
        return l;
    }
    private static Kartei? _kartei;

    [Pruefung]
    public static void Punkte_Mindestwerte_und_Koennen_je_Stufe()
    {
        var kern = KletterHilfe.Kern; var bewegung = BewegungHilfe.Regeln; const int n = 1500;
        // Punkte in Prozent, Höhe und Kraft mindestens, dann der Schnitt aus dem Konzept: Eis, Kraft, Ausdauer, Höhe, Überleben, Last auf 6.500 und 7.500 m
        (Dictionary<int, double> Punkte, int Mind, double[] Schnitt, double Kg65, double Kg75)[] soll =
        {
            (new() { [20] = 65, [30] = 30, [40] = 5 }, 3, new[] { 1.5, 3, 4, 3, 2 }, 15, 13), (new() { [20] = 5, [30] = 60, [40] = 30, [50] = 5 }, 4, new[] { 2.5, 4, 4, 4, 3 }, 19, 15),
            (new() { [40] = 15, [50] = 60, [65] = 24, [80] = 1 }, 5, new[] { 5.0, 5, 6, 6, 5 }, 22, 18), (new() { [50] = 10, [65] = 65, [80] = 24, [100] = 1 }, 6, new[] { 6, 6, 7, 7, 6.5 }, 25, 20),
        };
        var fuehrt = new double[4];
        foreach (var s in Stufen)
        {
            var l = Viele(kern, s, n); var x = soll[(int)s];
            foreach (var g in l.GroupBy(k => Startregeln.Kosten(k.Koennen))) Ist.Wahr(x.Punkte.TryGetValue(g.Key, out double p) && Math.Abs(100.0 * g.Count() / n - p) < 4, $"{s}: {g.Key} Punkte bei {100.0 * g.Count() / n:0} %");
            Ist.Wahr(l.All(k => k[Faehigkeit.Hoehe] >= x.Mind && k[Faehigkeit.Kraft] >= x.Mind && k[Faehigkeit.Ausdauer] >= Math.Max(4, x.Mind)), $"{s}: Höhe und Kraft mindestens {x.Mind}, Ausdauer mindestens 4"); Ist.Wahr(l.All(k => Hoechstwerte.Passt(k.Talent, k.Schwerpunkt, k.Koennen)), "nie mehr, als das Talent hergibt");
            var f = new[] { Faehigkeit.Eis, Faehigkeit.Kraft, Faehigkeit.Ausdauer, Faehigkeit.Hoehe, Faehigkeit.Ueberleben }; var ist = f.Select(y => l.Average(k => (double)k[y])).ToArray();
            double kg65 = l.Average(k => bewegung.KannTragen(k[Faehigkeit.Kraft], 6500, Bewegungsregeln.Lastgelaende.Schnee)), kg75 = l.Average(k => bewegung.KannTragen(k[Faehigkeit.Kraft], 7500, Bewegungsregeln.Lastgelaende.Schnee));
            fuehrt[(int)s] = l.Count(k => kern.Hochtraegerregeln.FuehrtTrupp(new Koerper(k, Regeln))) / (double)n;
            Console.WriteLine($"       {s,-8} Eis, Kraft, Ausdauer, Höhe, Überleben {string.Join(", ", ist.Select(y => y.ToString("0.0")))} (Konzept {string.Join(", ", x.Schnitt)}), trägt {kg65:0} und {kg75:0} kg ({x.Kg65} und {x.Kg75}), führt einen Trupp {100 * fuehrt[(int)s]:0} %");
            for (int i = 0; i < 5; i++) Nah(x.Schnitt[i], ist[i], 1.05, $"{s}: {f[i]}"); Nah(x.Kg65, kg65, 2.5, $"{s}: Last auf 6.500 m"); Nah(x.Kg75, kg75, 2.5, $"{s}: Last auf 7.500 m");
            Ist.Wahr(l.All(k => k.Hochtraeger == s && !k.DarfZumGipfel), "zum Gipfel gehen sie nie"); Ist.Wahr(l.All(k => k.Eigenschaften.Count > 0 && k.Name.Length > 0 && k.Alter(new DateOnly(1963, 1, 1)) is >= 20 and <= 40), "richtiger Charakter, Name und Alter");
        }
        Ist.Wahr(fuehrt[0] == 0 && fuehrt[1] < .2 && fuehrt[2] > .5 && fuehrt[3] > .9, "einen Trupp führen: nein, selten, meistens, ja");
        foreach (var (s, tag, familie) in new[] { (0, 14, 2000), (1, 21, 3000), (2, 29, 4500), (3, 43, 7000) }) { Nah(tag, kern.Hochtraegerregeln.AmTag((Hochtraegerstufe)s), 0, "Lohn"); Nah(familie, kern.Hochtraegerregeln.FuerDieFamilie((Hochtraegerstufe)s), 0, "Familie"); }
        Ist.Wahr(Stufen.All(s => kern.Texte.Gibt(Bezeichnungen.Schluessel(s))), "jede Stufe hat ihren Text");
    }

    [Pruefung]
    public static void Sie_kommen_aus_dem_Land_der_Bergseite()
    {
        var kern = KletterHilfe.Kern;
        foreach (var (region, land, herkunft) in new[] { ("Himalaya", "Nepal", "NEPALESE"), ("Himalaya", "Pakistan", "PAKISTANI"), ("Himalaya", "Indien", "INDIAN"), ("Karakorum", "Pakistan", "PAKISTANI"), ("China", "China", "CHINESE"), ("Suedamerika", "Peru", "PERUVIAN"), ("Suedamerika", "Argentinien", "ARGENTINIAN") })
            foreach (var s in Stufen)
            {
                var l = Viele(kern, s, 60, region, land, 1970);
                if (s == Hochtraegerstufe.Spitze && region == "Himalaya") Ist.Wahr(l.All(k => k.Land == "NEPALESE" && k.Namensliste == Namen.Sherpa), $"Spitzenleute im Himalaya sind immer Sherpas aus Nepal ({land})"); else Ist.Wahr(l.All(k => k.Land == herkunft), $"{land}, {s}");
            }
        Ist.Gleich("Pakistan", kern.Hochtraegerregeln.LandAm(NangaParbat), "am Nanga Parbat aus Pakistan"); Ist.Gleich("China", kern.Hochtraegerregeln.LandAm(Everest, "China"), "am Everest von Norden aus China");
        Ist.Folge(new[] { 0, 9, 3, 15 }, Hochtraegerregeln.Bekommt(new Hochtraegerstand("Himalaya", 8, 15), new[] { 0, 9, 3, 15 }), "reichen die guten, bekommt man sie");
        Ist.Folge(new[] { 2, 12, 60, 15 }, Hochtraegerregeln.Bekommt(new Hochtraegerstand("Himalaya", 60, 15), new[] { 2, 4, 63, 20 }), "sonst die Stufe darunter"); Ist.Folge(new[] { 1, 9, 0, 0 }, Hochtraegerregeln.Bekommt(new Hochtraegerstand("Himalaya", 60, 15), new[] { 1, 1, 6, 2 }, (60, 15)), "wer spät fragt, nur einfache und solide");
    }

    [Pruefung]
    public static void Anheuern_im_Spiel_speichern_und_entlassen()
    {
        // Eine Karte im Himalaya gibt es noch nicht. Die Welt am Eiger reicht, es zählt nur das Jahr und die Kennung des Bergs
        var kern = KletterHilfe.Neu(5); kern.Betrete(Ort.Eiger); kern.BaueWelt(1963, 5); Teams.Mitkletterer(kern.Anlage, kern.Kartei, kern.Wuerfel, 3);
        Ist.Gleich(0, kern.HeureHochtraeger(kern.Gelaende!.Routen[0].Ziel, new[] { 5, 5, 5, 5 }).Count, "in den Alpen gibt es keine");
        var l = kern.HeureHochtraeger(Everest, new[] { 4, 8, 6, 2 }, "Nepal"); Ist.Folge(new[] { 4, 8, 6, 2 }, Stufen.Select(s => l.Count(k => k.Hochtraeger == s)).ToArray(), "eine große Expedition"); Ist.Gleich(23, kern.Kartei.Anzahl, "sie stehen in der Kartei"); Ist.Gleich(23, kern.Kartei.Alle.Select(k => k.Name).Distinct().Count(), "jeder heißt anders");
        var mehr = kern.HeureHochtraeger(Everest, new[] { 0, 0, 0, 20 }, "Nepal"); Ist.Folge(new[] { 0, 0, 7, 13 }, Stufen.Select(s => mehr.Count(k => k.Hochtraeger == s)).ToArray(), "1963 gibt es 15 Spitzenleute, zwei sind schon dabei");
        kern.Koerperregeln.Verletze(kern.Koerper(l[0].Nummer), Zustandsart.Knoechel, Stufe.Leicht);
        var neu = KletterHilfe.Neu(1); neu.Uebernehme(Spielstand.Von(kern.Wuerfel, JsonNode.Parse(kern.Speicherstand().Stand.ToJsonString())!.AsObject())); foreach (var k in kern.Kartei.Alle) KletterHilfe.Gleich(k, neu.Kartei[k.Nummer]); Ist.Gleich(Stufe.Leicht, neu.Koerper(l[0].Nummer).Wie(Zustandsart.Knoechel), "auch ihr Körper ist im Spielstand");
        int letzte = neu.Kartei.Alle.Max(k => k.Nummer); neu.EntlasseHochtraeger(); Ist.Gleich(3, neu.Kartei.Anzahl, "danach bleiben nur die Kletterer"); Ist.Wahr(neu.Kartei.Finde(l[0].Nummer) is null && !neu.Kartei.Namen.Contains(l[0].Name), "Name und Nummer sind weg");
        Ist.Gleich(letzte + 1, Teams.Mitkletterer(neu.Anlage, neu.Kartei, neu.Wuerfel, 1)[0].Nummer, "ihre Nummer bekommt niemand mehr"); Ist.Wahr(neu.Speicherstand().Stand[Spielkern.KoerperImStand] is null, "und nichts bleibt im Spielstand");
    }

    [Pruefung]
    public static void Am_Berg_zaehlen_nur_ihre_Werte()
    {
        // Fixseile legt, wer nach allen Abzügen einen Punkt besser ist als die Stelle, egal ob Kletterer oder Hochträger
        var kern = KletterHilfe.Neu(5); kern.Betrete(Ort.Eiger); kern.BaueWelt(1963, 5); var g = kern.Gelaende!; var u = kern.Unterwegs;
        int feld = BewegungHilfe.Feld(g, f => g.Eis[f] == 5 && g.Fels[f] == 0 && g.Steil[f] is > 45 and < 60 && g.Z[f] > 3200); var (tag, uhr) = BewegungHilfe.Zeit(u.Rechnung.V, feld, w => w is { SchlechteSicht: false, Gewitter: false, Dunkel: false, Niederschlag: false, Grad: < 0 and > -15 }, 1963, 6, 9);
        int legt = 0, legtNicht = 0;
        foreach (var s in Stufen)
        {
            var paar = Enumerable.Range(0, 12).Select(_ => kern.Hochtraegerregeln.Wuerfle(kern.Anlage, kern.Kartei, kern.Wuerfel, s, "Himalaya", "Nepal", 1963)).ToArray();
            for (int i = 0; i < 12; i += 2)
            {
                var leute = new[] { paar[i], paar[i + 1] }.Select(k => kern.Geher(k.Nummer, Ausstattung.Neueste(kern.Welt!.Jahr, BewegungHilfe.Alles), 5)).ToArray(); var zwilling = new[] { paar[i], paar[i + 1] }.Select(k => { var z = new Kletterer { Nummer = k.Nummer + 100000, Vorname = "Z", Geburtstag = k.Geburtstag, Koennen = k.Koennen, Eigenschaften = k.Eigenschaften }; return new Geher(z, new Koerper(z, kern.Koerperregeln), Ausstattung.Neueste(kern.Welt!.Jahr, BewegungHilfe.Alles)) { LastKg = 5 }.NachCharakter(Blick.Von(z, kern.Eigenschaften).Zuege, u.Regeln); }).ToArray();
                Versuchsplan Plan(Geher[] wer) => u.Plane(wer, BewegungHilfe.An(g, feld, 50), new Vorgehen { FixseilLegen = true }, tag, uhr); var a = Plan(leute); var b = Plan(zwilling);
                Ist.Gleich(b.Geht, a.Geht, "wie ein Kletterer mit denselben Werten"); if (a.Geht) { Nah(b.Stunden, a.Stunden, 1e-9, "gleich schnell"); legt++; } else legtNicht++;
                if (s == Hochtraegerstufe.Einfach) Ist.Wahr(!a.Geht, "einfache legen im steilen Eis keine Fixseile");
            }
        }
        Ist.Wahr(legt > 0 && legtNicht > 0, $"manche können es, manche nicht ({legt} und {legtNicht})");
    }
}
