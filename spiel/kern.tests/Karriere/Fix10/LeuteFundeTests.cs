using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Karriere.Leute;
using MountainMaster.Kern.Karriere.Platzhalter;
using MountainMaster.Tests.Karriere.Fern;
using MountainMaster.Tests.Karriere.Geld;

namespace MountainMaster.Tests.Karriere.Fix10;

/// <summary>Was RED 3 an den Leuten und am Alltag gefunden hat.</summary>
public static class LeuteFundeTests
{
    private static DateOnly T(int j, int m, int t) => new(j, m, t);
    /// <summary>Leute und Geld echt, niemand plant etwas.</summary>
    private static Themenwahl Still => Themenwahl.Nur("leute", "geld").Statt("planung", () => new Fernwelt.Ruhe());
    private static Geldthema G(Karrierewelt k) => (Geldthema)k.Geld;
    private static int Dazu(Karrierewelt k, string beruf, string land = "GERMAN", string ort = "München", int alter = 28)
    {
        var x = Geldprobe.Mensch(k.Kern, land, ort, alter); k.Bestand.Nimm(x); G(k).BeginneMit(x.Nummer, beruf, 100000); return x.Nummer;
    }
    private static double Wert(Karrierewelt k, int wer, Faehigkeit f) => System.Text.Json.Nodes.JsonNode.Parse(Weltprobe.Stand(k)) is not null ? k.Bestand[wer].Kletterer[f] + Rest(k, wer, f) : 0;
    private static double Rest(Karrierewelt k, int wer, Faehigkeit f)
    {
        var lern = typeof(Leutethema).GetField("_lern", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(k.Leute)!;
        var stand = lern.GetType().GetMethod("Finde")!.Invoke(lern, new object[] { wer })!;
        return ((double[])stand.GetType().GetField("Rest")!.GetValue(stand)!)[(int)f];
    }

    [Pruefung]
    public static void Im_Sueden_lernt_man_Eis_zuhause_im_Juli()       // RED3-C, B5
    {
        double Dazu20(string land, string ort, int monat)
        {
            var k = Weltprobe.Neu(20, 1, Still); Weltprobe.Laufe(k, T(1964, monat, 5)); int w = Dazu(k, Berufe.Buero, land, ort); double vor = Wert(k, w, Faehigkeit.Eis);
            for (int i = 0; i < 20; i++) k.Leute.Trainiert(w, Faehigkeit.Eis, 1); return Wert(k, w, Faehigkeit.Eis) - vor;
        }
        Ist.Wahr(Dazu20("NEW_ZEALANDER", "Christchurch", 7) > 0, "Neuseeland im Juli"); Ist.Gleich(0.0, Dazu20("NEW_ZEALANDER", "Christchurch", 1), "Neuseeland im Januar");
        Ist.Wahr(Dazu20("GERMAN", "München", 1) > 0, "München im Januar"); Ist.Gleich(0.0, Dazu20("GERMAN", "München", 7), "München im Juli");
    }

    [Pruefung]
    public static void Im_Klettergarten_geht_es_ueber_sechs_hinaus()       // RED3-C, B6, und RED3-K, R7
    {
        var k = Weltprobe.Neu(40, 1, Still.Statt("zeit", () => new ZeitPlatzhalter()), true); int ich = k.Spieler; var x = k.Bestand[ich].Kletterer; (x.Talent, x.Schwerpunkt) = (Talentstufe.Elite, Schwerpunkt.FelsBigWall); x.Koennen[(int)Faehigkeit.Fels] = 6;
        G(k).BeginneMit(ich, Berufe.Reich, 1000000); double vor = Wert(k, ich, Faehigkeit.Fels);
        foreach (var t in Enum.GetValues<DayOfWeek>()) k.Kalender.SetzeWochentag(t, new Tagesplan(new Tat("training", Begriffe.FaehigkeitCodes[(int)Faehigkeit.Fels]))); Weltprobe.Laufe(k, T(1963, 2, 1)); Ist.Gleich(vor, Wert(k, ich, Faehigkeit.Fels), "zuhause ist bei 6 Schluss");
        foreach (var t in Enum.GetValues<DayOfWeek>()) k.Kalender.SetzeWochentag(t, new Tagesplan(new Tat("klettergarten"))); Weltprobe.Laufe(k, T(1963, 3, 1)); Ist.Wahr(Wert(k, ich, Faehigkeit.Fels) > vor + .05, "im Klettergarten nicht");
    }

    [Pruefung]
    public static void Kinder_werden_am_richtigen_Tag_aelter()       // RED3-C, C3
    {
        var k = Weltprobe.Neu(40, 1, Still, true); k.Leute.MerkeKind(k.Spieler, 1, T(1964, 3, 1)); k.Leute.MerkeKind(k.Spieler, 2, T(1964, 2, 29));
        Weltprobe.Laufe(k, T(1971, 2, 28)); Ist.Gleich(6, k.Leute.Kind(k.Spieler, 1)!.Alter, "einen Tag davor"); Ist.Gleich(6, k.Leute.Kind(k.Spieler, 2)!.Alter, "am 29. Februar geboren, noch nicht");
        Weltprobe.Laufe(k, T(1971, 3, 1)); Ist.Gleich(7, k.Leute.Kind(k.Spieler, 1)!.Alter, "am Geburtstag"); Ist.Gleich(7, k.Leute.Kind(k.Spieler, 2)!.Alter, "am Tag danach");
    }

    [Pruefung]
    public static void Wohnen_und_Essen_entscheiden_wie_schnell_man_sich_erholt()       // RED3-K, R2
    {
        (double Kopf, double Kraft) Nach(bool spieler, Wohnung wo, Lebensart wie)
        {
            var k = Weltprobe.Neu(40, 1, Still, spieler); int w = spieler ? k.Spieler : Dazu(k, Berufe.Arbeitslos); G(k).BeginneMit(w, Berufe.Reich, 5000000); G(k).SetzeLebensart(w, wie);
            if (spieler) foreach (var t in Enum.GetValues<DayOfWeek>()) k.Kalender.SetzeWochentag(t, new Tagesplan(new Tat("erholung")));
            Weltprobe.Laufe(k, T(1963, 3, 1)); G(k).MieteWohnung(w, wo); var h = G(k).Haushalt(w); Ist.Wahr(h.Wohnung == wo && (!spieler || h.Lebensart == wie), $"er wohnt so: {h}");
            var koerper = k.Leute.KoerperFuerTour(w); koerper.Verfassung = 20; typeof(Koerper).GetProperty("Obergrenze")!.SetValue(koerper, 50.0); k.Leute.VomBerg(w, koerper);
            Weltprobe.Laufe(k, T(1963, 3, 11)); return (k.Leute.Verfassung(w), k.Leute.KoerperFuerTour(w).Obergrenze);
        }
        var (zeltKopf, zeltKraft) = Nach(true, Wohnung.Klein, Lebensart.Sparsam); var (hausKopf, hausKraft) = Nach(true, Wohnung.Haus, Lebensart.Gut);
        Console.WriteLine($"  Zehn freie Tage: kleine Wohnung und sparsam Verfassung {zeltKopf:0.0}, Kräfte {zeltKraft:0.0}, Haus und gutes Essen {hausKopf:0.0} und {hausKraft:0.0}");
        Ist.Wahr(Math.Abs(zeltKopf - (20 + 10 * 2 * .95)) < .3, $"sparsam gibt 2 am freien Tag, es sind {zeltKopf:0.0}"); Ist.Wahr(Math.Abs(hausKopf - (20 + 10 * 4 * 1.15)) < .3, $"gut gibt 4, im Haus mehr, es sind {hausKopf:0.0}");
        Ist.Wahr(hausKraft > zeltKraft + 4 && zeltKraft is > 80 and < 86, $"auch die Kräfte kommen schneller zurück, {zeltKraft:0.0} und {hausKraft:0.0}");
        var (a, _) = Nach(false, Wohnung.Klein, Lebensart.Normal); var (b, _) = Nach(false, Wohnung.Haus, Lebensart.Normal); Ist.Wahr(b > a + .5, $"bei den anderen genauso, {a:0.0} und {b:0.0}");
    }

    [Pruefung]
    public static void Bei_der_Arbeit_lernt_man()       // RED3-K, R3
    {
        var k = Weltprobe.Neu(60, 1, Still);
        var soll = new (string Beruf, Faehigkeit F)[] { (Berufe.Wald, Faehigkeit.Kraft), (Berufe.Bau, Faehigkeit.Kraft), (Berufe.Lehrer, Faehigkeit.Fuehrung), (Berufe.Bergfuehrer, Faehigkeit.Orientierung), (Berufe.Bergfuehrer, Faehigkeit.Risiko), (Berufe.Hilfsarbeit, Faehigkeit.Ausdauer) };
        var paare = soll.Select(s => (s.Beruf, s.F, Mit: Dazu(k, s.Beruf), Ohne: Dazu(k, Berufe.Buero))).ToArray(); foreach (var p in paare) (k.Bestand[p.Mit].Kletterer.Geburtstag, k.Bestand[p.Ohne].Kletterer.Geburtstag) = (T(1935, 1, 2), T(1935, 1, 2));
        Weltprobe.Laufe(k, T(1965, 3, 1)); foreach (var p in paare) foreach (int w in new[] { p.Mit, p.Ohne }) k.Verteiler.Melde(new Geburtstag(w, 30)); k.Weiter();
        foreach (var p in paare) { double mit = Wert(k, p.Mit, p.F), ohne = Wert(k, p.Ohne, p.F); Console.WriteLine($"  {p.Beruf} {p.F}: {mit:0.00}, im Büro {ohne:0.00}"); Ist.Wahr(mit > ohne + .05, $"{p.Beruf} bringt {p.F}: {mit:0.00} gegen {ohne:0.00}"); }
    }

    [Pruefung]
    public static void Schwere_Arbeit_haelt_den_Spieler_in_Form()       // RED3-K, R3
    {
        double Fehlt(string beruf) { var k = Weltprobe.Neu(40, 1, Still, true); var x = k.Bestand[k.Spieler].Kletterer; (x.Land, x.Heimat) = ("GERMAN", "München"); x.Koennen[(int)Faehigkeit.Kraft] = 6; G(k).BeginneMit(k.Spieler, beruf, 5000); foreach (var t in Enum.GetValues<DayOfWeek>()) k.Kalender.SetzeWochentag(t, new Tagesplan(new Tat("erholung"))); Weltprobe.Laufe(k, T(1963, 9, 1)); return k.Leute.FehltForm(k.Spieler, Faehigkeit.Kraft); }
        double wald = Fehlt(Berufe.Hilfsarbeit), buero = Fehlt(Berufe.Buero); Ist.Wahr(wald < .1 && buero > .8, $"Hilfsarbeiter {wald:0.00}, im Büro {buero:0.00}");
    }

    [Pruefung]
    public static void Wer_keinen_festen_Partner_hat_hat_nicht_weniger_Freunde()       // RED3-K, R22
    {
        var k = Weltprobe.Neu(843, 1, Still); var r = ((Leutethema)k.Leute).GetType().GetField("R", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(k.Leute) as Leuteregeln;
        var groesse = typeof(Leutethema).GetMethod("Truppengroesse", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!;
        var schnitt = k.Bestand.Lebende.Where(p => p.Art == Personenart.Kletterer && !k.Regeln.Figuren.ContainsKey(p.Name)).GroupBy(p => k.Leute.PartnerAmAnfang(p.Nummer) != 0)
            .ToDictionary(g => g.Key, g => g.Average(p => k.Beziehungen.Bekannte(p.Nummer).Count(w => k.Beziehungen.Vertrauen(p.Nummer, w) >= r!.Truppe.V) >= (int)groesse.Invoke(k.Leute, new object[] { p.Kletterer, p.Kletterer.Alter(k.Heute) })! ? 1.0 : 0));
        Console.WriteLine($"  Die Truppe ist voll: mit Partner bei {schnitt[true]:P0}, ohne bei {schnitt[false]:P0}"); Ist.Wahr(schnitt[false] > .3, "vorher war sie ohne Partner nur bei 3 % voll");
    }

    [Pruefung]
    public static void Der_Rueckblick_zeigt_Geld_Arbeit_Training_Gesundheit_und_Reisen()       // RED3-K, R8
    {
        var k = Weltprobe.Neu(60, 1, Themenwahl.Nur("leute", "geld", "zeit").Statt("planung", () => new Fernwelt.Ruhe()).Statt("seiten", () => new Fragt()), true); int ich = k.Spieler; k.Bestand[ich].Kletterer.Heimat = "München"; G(k).BeginneMit(ich, Berufe.Buero, 5000);
        foreach (var t in Enum.GetValues<DayOfWeek>()) k.Kalender.SetzeWochentag(t, new Tagesplan(new Tat("training", Begriffe.FaehigkeitCodes[(int)Faehigkeit.Ausdauer]))); string berg = k.Zeit.Hausberge(ich)[0];
        Ist.Wahr(k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, berg, "", ich, new[] { ich }, T(1963, 1, 12), 2)).Fahrt is not null, "eine kleine Tour"); Weltprobe.Laufe(k, T(1963, 1, 25)); k.Leute.Erkrankt(ich, Zustandsart.Handgelenk, Stufe.Mittel); Weltprobe.Laufe(k, T(1963, 2, 2));
        var z = k.Rueckblick.Zeilen; foreach (var x in z) { string text = k.Kern.Texte.HoleIn(false, x.Text.Schluessel, x.Text.Werte.Select(w => (w.Key, (object)w.Value)).ToArray()); Console.WriteLine($"  {x.Teil}: {text}"); Ist.Wahr(!text.Contains('%') && !text.StartsWith('['), text); }
        foreach (var teil in Enum.GetValues<Rueckblickteil>()) Ist.Wahr(z.Any(x => x.Teil == teil), "es fehlt " + teil);
        k.Rueckblick.Gelesen(); Weltprobe.Laufe(k, T(1963, 2, 20)); var neu = Weltprobe.NachDemLaden(k); Ist.Wahr(neu.Rueckblick.Zeilen.Count == k.Rueckblick.Zeilen.Count, "auch nach dem Laden");
    }
    private sealed class Fragt : SeitenPlatzhalter { public override int Version => 1; public override bool FragtSpieler => true; }

    // ---- Stellen, die bisher keine Prüfung bemerkt hat (Punkt 5) ---------------------------------------------------------------------------------------

    [Pruefung]
    public static void Alte_Leute_sterben()
    {
        var k = Weltprobe.Neu(20, 1, Still); var alte = Enumerable.Range(0, 60).Select(_ => Dazu(k, Berufe.Reich, alter: 78)).ToArray(); int tot = 0; k.Verteiler.Hoere<Gestorben>("pruefung", m => { if (m.Art == Todesart.Alter && alte.Contains(m.Wer)) tot++; });
        Weltprobe.Laufe(k, T(1969, 1, 1)); Ist.Wahr(tot is > 8 and < 45, $"von 60 Achtundsiebzigjährigen sterben in sechs Jahren {tot} im Alter");
    }

    [Pruefung]
    public static void China_nimmt_in_der_Kulturrevolution_niemanden_auf()
    {
        var k = Weltprobe.Neu(20, 1, Still); Weltprobe.Laufe(k, T(1968, 3, 1)); int vorher = k.Bestand.Alle.Count(p => p.Kletterer.Land == "CHINESE"); for (int i = 0; i < 20; i++) k.Vormerkliste.Merke(k.Heute.AddDays(1 + i), "leute/neu", 0, 0, "CHINESE"); Weltprobe.Laufe(k, T(1968, 4, 1));
        Ist.Gleich(vorher, k.Bestand.Alle.Count(p => p.Kletterer.Land == "CHINESE"), "1968"); Weltprobe.Laufe(k, T(1974, 3, 1)); vorher = k.Bestand.Alle.Count(p => p.Kletterer.Land == "CHINESE"); for (int i = 0; i < 20; i++) k.Vormerkliste.Merke(k.Heute.AddDays(1 + i), "leute/neu", 0, 0, "CHINESE");
        Weltprobe.Laufe(k, T(1974, 4, 1)); Ist.Wahr(k.Bestand.Alle.Count(p => p.Kletterer.Land == "CHINESE") >= vorher + 15, "1974 wieder");
    }

    [Pruefung]
    public static void Verletzte_fahren_nicht_mit()
    {
        var k = Weltprobe.Neu(60, 1, Still); int a = Dazu(k, Berufe.Reich), b = Dazu(k, Berufe.Reich), c = Dazu(k, Berufe.Reich); var f = k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, Geldprobe.Eiger, "", a, new[] { a, b, c }, T(1963, 6, 10), 5)).Fahrt!; var fehlt = new List<string>(); int los = 0;
        k.Verteiler.Hoere<NichtDabei>("pruefung", m => fehlt.Add($"{m.Wer} {m.Grund}")); k.Verteiler.Hoere<FahrtBeginnt>("pruefung", m => los = m.Fahrt.Leute.Count); Weltprobe.Laufe(k, T(1963, 6, 1)); k.Leute.Erkrankt(b, Zustandsart.Beinbruch, Stufe.Schwer); Weltprobe.Laufe(k, T(1963, 6, 11));
        Ist.Gleich($"{b} Verletzt", string.Join(", ", fehlt), "nur der Verletzte bleibt daheim"); Ist.Gleich(2, los, "so viele fahren"); Ist.Wahr(!f.Leute.Contains(b), "er steht nicht mehr dabei");
    }

    // ---- Gerüst ------------------------------------------------------------------------------------------------------------------------------------------

    [Pruefung]
    public static void Faellt_der_Leiter_aus_zaehlt_die_Reise_des_neuen()       // RED3-C, Vermutung 2
    {
        var k = Weltprobe.Neu(60, 1, Themenwahl.Nur("leute", "geld", "zeit").Statt("planung", () => new Fernwelt.Ruhe())); int a = Dazu(k, Berufe.Reich, "NEW_ZEALANDER", "Christchurch"), b = Dazu(k, Berufe.Reich), c = Dazu(k, Berufe.Reich);
        var f = k.Fahrten.Plane(new Fahrtplan("probe", Fahrtart.Tour, Geldprobe.Eiger, "", a, new[] { a, b, c }, T(1963, 6, 10), 5)).Fahrt!; int vorher = f.BergAb.DayNumber - f.Abreise.DayNumber; k.Fahrten.Heraus(f, a, Ausfallgrund.Abgesagt);
        Ist.Wahr(f.Leiter != a, "ein anderer führt"); var r = k.Zeit.Reise(f.Leiter, f.Ziel, f.Abreise); Ist.Gleich(r.TageHin, f.BergAb.DayNumber - f.Abreise.DayNumber, $"Tage hin, aus Neuseeland waren es {vorher}"); Ist.Wahr(vorher > r.TageHin, "aus Neuseeland ist es weiter"); Ist.Gleich(5, f.BergBis.DayNumber - f.BergAb.DayNumber + 1, "Tage am Berg"); Ist.Gleich(f.BergBis.AddDays(1 + r.TageZurueck), f.Rueckkehr, "zurück");
    }

    [Pruefung]
    public static void Gaeste_und_Legenden_sind_keine_Organisatoren()       // Anfrage 35
    {
        var k = Weltprobe.Neu(1000, 1, Still); foreach (var p in k.Bestand.Lebende) Ist.Wahr(k.Leute.Rolle(p.Nummer) == Leuterolle.Gast == (p.Art == Personenart.Gast) && k.Leute.Rolle(p.Nummer) == Leuterolle.Legende == (p.Art == Personenart.Legende), p.Name);
        Ist.Wahr(k.Bestand.Lebende.Any(p => p.Art == Personenart.Gast) && k.Bestand.Lebende.Any(p => p.Art == Personenart.Legende), "es gibt beide"); Ist.Gleich(Weltprobe.Stand(k), Weltprobe.Stand(Weltprobe.NeuGeladen(k, Still)), "auch nach dem Laden");
        var schon = k.Fahrten.Alle.Where(f => k.Leute.Startexpedition(f.Nr) is { Stand: "am_berg" }).ToArray(); Ist.Gleich(3, schon.Length, "drei sind schon am Berg"); foreach (var f in schon) Ist.Gleich(k.Heute, f.BergAb, "am 1. Januar"); k.Weiter(); foreach (var f in schon) Ist.Gleich(Fahrtstand.AmBerg, f.Stand, "nach dem ersten Tag");
    }
}
