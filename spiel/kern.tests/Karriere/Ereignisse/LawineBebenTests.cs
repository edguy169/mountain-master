using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere.Beziehungen;
using MountainMaster.Tests.Karriere.Fix11;
using static MountainMaster.Tests.Karriere.Ereignisse.ZuhauseTests;

namespace MountainMaster.Tests.Karriere.Ereignisse;

/// <summary>Schuld nach einer Lawine, was man sich erzählt, und das Erdbeben zuhause (AUFTRAG_LAWINEN Teil 3).</summary>
public static class LawineBebenTests
{
    private const string Nanga = "OBJ_HIMALAYA_OUTSIDE_NEPAL_WESTERN_HIMALAYA_NANGA_PARBAT", Eiger = Beziehungsprobe.Eiger;
    private sealed class Lage { public Karrierewelt K = null!; public int Ich, Vorn, Warner, Tot, Witwe, Mitgeher; public Fahrt F = null!; }
    /// <summary>Vier auf einer Tour, dazu die Frau von einem von ihnen zuhause. Eine Lawine erfasst einen, und so wie die Prüfung es will, ging jemand vorn und hat jemand gewarnt.</summary>
    private static Lage Lawine(bool spielerVorn, bool gewarnt, bool tot = true, Action<Lage>? vorher = null, bool melden = true, Action<Lage, LawineAmBerg>? danach = null)
    {
        var (k, ich, frau, mann) = FamilieFundeTests.Welt(); var l = new Lage { K = k, Ich = ich, Witwe = frau }; var andere = k.Fremde(6, x => !x.Frau).Where(w => w != mann && w != ich).Take(2).ToArray(); (l.Tot, l.Warner, l.Mitgeher) = (mann, andere[0], andere[1]); l.Vorn = spielerVorn ? ich : l.Mitgeher; foreach (int w in new[] { mann, andere[0], andere[1] }) k.Mit(w); k.Allein(mann, frau); k.Paar(mann, frau); foreach (int w in new[] { ich, mann, frau, andere[0], andere[1] }) foreach (int x in new[] { ich, mann, frau, andere[0], andere[1] }) if (w != x) k.Setze(w, x, 60, 60); vorher?.Invoke(l);
        l.F = k.Tour(new[] { ich, mann, andere[0], andere[1] }, f => { if (melden) k.Verteiler.Melde(new LawineAmBerg(f, k.Heute, 2, l.Vorn, l.Vorn, new[] { l.Tot }, new[] { l.Vorn, l.Warner }, gewarnt ? new[] { l.Warner } : Array.Empty<int>(), "zusammen")); if (tot) k.Leute.Stirbt(mann, Todesart.AmBerg, f.Ziel, Todesursache.Lawine); danach?.Invoke(l, new LawineAmBerg(f, k.Heute, 2, l.Vorn, l.Vorn, new[] { l.Tot }, new[] { l.Vorn }, new[] { l.Warner })); }); return l;
    }

    [Pruefung]
    public static void Wer_trotz_Warnung_vorging_verliert_Vertrauen()
    {
        var l = Lawine(false, true); Ist.Wahr(Traut(l.K, l.Warner, l.Vorn) <= 60 - 27 && Mag(l.K, l.Warner, l.Vorn) <= 60 - 26, $"wer gewarnt hat: {Traut(l.K, l.Warner, l.Vorn)}, {Mag(l.K, l.Warner, l.Vorn)}"); Ist.Wahr(Traut(l.K, l.Ich, l.Vorn) is < 50 and var ich && ich > Traut(l.K, l.Warner, l.Vorn), "wer nur dabei war, etwas weniger"); Ist.Wahr(Traut(l.K, l.Witwe, l.Vorn) <= 60 - 27, "die Frau des Toten auch: " + Traut(l.K, l.Witwe, l.Vorn)); Ist.Wahr(Steht(l.K, "lawine_er_ging_vor"), "der Spieler erfährt, warum"); Ist.Wahr(Traut(l.K, l.Warner, l.Ich) >= 60, "dem Spieler nimmt es keiner übel");
        Ist.Wahr(Innen.Feld<double>(Innen.Rufe(l.K.Beziehungen, "Trage", l.Witwe, l.Vorn)!, "Immer") > 0, "ein Teil davon bleibt für immer");
        // Ohne Toten wiegt es weniger
        var leicht = Lawine(false, true, false); Ist.Wahr(Traut(leicht.K, leicht.Warner, leicht.Vorn) is < 60 and var v && v > Traut(l.K, l.Warner, l.Vorn), "ohne Toten weniger");
    }

    [Pruefung]
    public static void Nur_Pech_nimmt_ihm_keiner_uebel()
    {
        var l = Lawine(true, false); double nach = l.K.Leute.Verfassung(l.Ich); Ist.Wahr(Traut(l.K, l.Warner, l.Ich) >= 60 && Traut(l.K, l.Witwe, l.Ich) >= 60, "niemand verliert Vertrauen"); Ist.Wahr(Steht(l.K, "lawine_vorwuerfe_tot"), "er macht sich selbst Vorwürfe"); Ist.Wahr(!Steht(l.K, "lawine_du_gingst_vor") && l.K.Offen("beziehungen/lawine_erzaehlen") is null, "niemand fragt");
        var m = Lawine(false, false); Ist.Wahr(!Steht(m.K, "lawine_vorwuerfe_tot") && nach < m.K.Leute.Verfassung(m.Ich) - 1, $"wer sie nicht losgetreten hat, auch nicht: {nach}, {m.K.Leute.Verfassung(m.Ich)}");
    }

    [Pruefung]
    public static void Was_der_Spieler_zuhause_erzaehlt()       // P239
    {
        var traut = new Dictionary<string, (double Ich, double Anderer)>(); foreach (string wahl in new[] { "ich_ging_vor", "sagt_es_nicht", "anderer_ging_vor" })
        {
            var l = Lawine(true, true); Ist.Wahr(Steht(l.K, "lawine_du_gingst_vor"), "er weiß, warum sie sauer sind"); Ist.Wahr(l.K.Offen("beziehungen/bericht") is null, "nur eine Frage dazu"); for (int i = 0; i < 6 && l.K.Offen("beziehungen/lawine_erzaehlen") is null; i++) l.K.Weiter(1); var w = l.K.Geladen(true); double Danach(Karrierewelt k) { k.Antworte("beziehungen/lawine_erzaehlen", wahl); return Traut(k, l.Witwe, l.Ich); }
            double geladen = Danach(w), hier = Danach(l.K); Ist.Gleich(geladen, hier, "nach dem Laden dasselbe"); traut[wahl] = (hier, Math.Min(Traut(l.K, l.Witwe, l.Warner), Traut(l.K, l.Witwe, l.Mitgeher)));
        }
        Ist.Wahr(traut["ich_ging_vor"].Ich < 40 && traut["sagt_es_nicht"].Ich >= 60 && traut["anderer_ging_vor"].Ich >= 60, "die Witwe glaubt, was man ihr sagt");
    }

    [Pruefung]
    public static void Die_Luege_kommt_heraus()       // P239
    {
        foreach (bool treu in new[] { false, true })
        {
            var l = Lawine(true, true, vorher: x => { foreach (int w in new[] { x.Warner, x.Mitgeher }) x.K.Mit(w, treu ? "LOYAL" : "STUBBORN"); }); for (int i = 0; i < 6 && l.K.Offen("beziehungen/lawine_erzaehlen") is null; i++) l.K.Weiter(1); l.K.Setze(l.Witwe, l.Ich, 70, 70); double vor = Traut(l.K, l.Witwe, l.Ich); l.K.Antworte("beziehungen/lawine_erzaehlen", "anderer_ging_vor"); Ist.Gleich(treu, l.K.Offen("beziehungen/zur_rede") is not null || Traut(l.K, l.Witwe, l.Ich) < vor, "ein Treuer sagt gleich, wie es war"); if (l.K.Offen("beziehungen/zur_rede") is { } f) { l.K.Fragen.Beantworte(f.Nr, 0); } if (treu) Ist.Wahr(Traut(l.K, l.Witwe, l.Ich) < vor - 20, "dann gibt die Witwe ihm die Schuld");
        }
    }

    [Pruefung]
    public static void Schiebt_er_es_auf_den_Toten_glaubt_ihm_nur_wer_ihm_traut()       // P239
    {
        foreach (double traut in new[] { 95.0, 5.0 }) { double vor = 0, nach = 0; Lawine(false, true, danach: (l, m) => { l.K.Setze(l.Witwe, l.Tot, 50, 80); l.K.Setze(l.Witwe, l.Vorn, traut, 95); vor = Traut(l.K, l.Witwe, l.Vorn); Innen.Rufe(l.K.Beziehungen, "SchiebtWeiter", m, l.Vorn, l.Tot); nach = Traut(l.K, l.Witwe, l.Vorn); }); Ist.Gleich(traut > 50, nach >= vor, $"Vertrauen {traut}: {vor}, {nach}"); }
    }

    [Pruefung]
    public static void Ohne_Angaben_vom_Berg_gilt_der_Platzhalter()
    {
        var l = Lawine(false, false, melden: false); Ist.Wahr(Traut(l.K, l.Witwe, l.Ich) >= 60 && !Steht(l.K, "lawine_du_gingst_vor"), "war der Spieler dabei, wird keine Warnung erfunden"); Ist.Wahr(Steht(l.K, "lawine_vorwuerfe_tot"), "der Leiter ging vorn");
        Ist.Gleich(Weltprobe.Stand(l.K), Weltprobe.Stand(l.K.Geladen(true)), "gespeichert");
    }

    // ---- Erdbeben ----

    /// <summary>Wie die ruhige Welt, aber mit den echten Wegen und Gegenden.</summary>
    private static (Karrierewelt K, int Ich, int Sie, int Mann) MitWegen()
    {
        var k = Weltprobe.Neu(240, 3, Themenwahl.Nur("beziehungen", "leute", "geld", "zeit").Statt("planung", () => new Beziehungsprobe.Ruhig()).Statt("fern", () => new Beziehungsprobe.Heil()).Statt("seiten", () => new Beziehungsprobe.Fragend()), true); int ich = k.Spieler, mann = k.Fremde(1)[0], sie = k.Fremde(1, x => x.Frau)[0]; k.Allein(ich, sie, mann); k.Paar(ich, sie); k.Bestand.Wechsle(sie, Personenart.Angehoeriger); k.Mit(sie, "NO_CLIMBING"); k.Weiter(1); k.Setze(sie, ich, 70, 75); foreach (int w in new[] { ich, mann }) k.Geld.Bekomme(w, 90000, Einnahme.Sonstiges); return (k, ich, sie, mann);
    }

    private static void Beben(Karrierewelt k, string ziel, bool stark) => Innen.Tue(k, k.Beziehungen, "BebenIst", new Kern.Karriere.Beziehungen.Bebentag(Wetterlage(k, ziel), k.Heute, stark));
    private static string Wetterlage(Karrierewelt k, string ziel) => k.Zeit.Wetterlage(ziel);

    [Pruefung]
    public static void Beben_kommen_so_oft_wie_sie_sollen()
    {
        var k = Weltprobe.Neu(40, 1); string l = Wetterlage(k, Nanga); Ist.Wahr(l.StartsWith("HIMALAYA") || l.StartsWith("KARAKORAM"), "die Lage am Nanga Parbat: " + l); var kal = Innen.Feld<object>(k.Beziehungen, "Beben"); int stark = 0, mittel = 0, alpen = 0; var w = new Random(1); for (int j = 1; j <= 5000; j++) { foreach (Kern.Karriere.Beziehungen.Bebentag b in (System.Collections.IEnumerable)Innen.Rufe(kal, "ImJahr", l, 2000, (Func<int, double>)(_ => w.NextDouble()))!) if (b.Stark) stark++; else mittel++; alpen += ((System.Collections.IEnumerable)Innen.Rufe(kal, "ImJahr", Wetterlage(k, Eiger), 2000, (Func<int, double>)(_ => w.NextDouble()))!).Cast<object>().Count(); }
        Console.WriteLine($"  in 5.000 Jahren {stark} starke, {mittel} mittlere"); Ist.Wahr(stark is > 65 and < 105 && mittel is > 360 and < 480 && alpen == 0, "alle 60 und alle 12 Jahre, am Eiger nie");
    }

    [Pruefung]
    public static void Erst_nur_das_Beben_und_spaeter_wie_es_ihm_geht()       // P194
    {
        var (k, ich, sie, mann) = MitWegen(); k.Geld.Bekomme(mann, 90000, Einnahme.Sonstiges); BekannteTests.Befreunde(k, ich, mann, 80, 80); int zweiter = k.Bestand.Lebende.First(p => p.Nummer != ich && p.Nummer != mann && p.Art == Personenart.Kletterer && k.Leute.KannKlettern(p.Nummer) && k.Fahrten.Von(p.Nummer).Count == 0).Nummer; k.Geld.Bekomme(zweiter, 90000, Einnahme.Sonstiges); var f = Plane(k, mann, new[] { mann, zweiter }, ab: 2); for (int i = 0; i < 60 && f.Stand != Fahrtstand.AmBerg; i++) k.Bis("nie", 1); BekannteTests.Befreunde(k, ich, mann, 80, 80);
        Beben(k, Eiger, true); Ist.Wahr(!Steht(k, "beben_stark"), "anderswo geht es ihn nichts an"); Beben(k, Nanga, true); Ist.Wahr(Steht(k, "beben_stark") && !Steht(k, "beben_gut"), "erst nur das Beben"); k.Bis("nie", 4); Ist.Wahr(Steht(k, "beben_gut") || Steht(k, "beben_verletzt") || !k.Bestand.Lebt(mann), "später, wie es ihm geht");
    }

    [Pruefung]
    public static void Zuhause_haben_sie_Angst_bis_er_sich_meldet()
    {
        foreach (string wahl in new[] { "meldet_sich", "meldet_sich_nicht" }) { var (k, ich, sie, mann) = MitWegen(); foreach (int w in new[] { ich, mann }) k.Geld.Bekomme(w, 90000, Einnahme.Sonstiges); var f = Plane(k, ich, new[] { ich, mann }, ab: 2); for (int i = 0; i < 60 && f.Stand != Fahrtstand.AmBerg; i++) k.Bis("nie", 1); double v = Traut(k, sie, ich); Beben(k, Nanga, false); k.Antworte("beziehungen/beben_melden", wahl); Ist.Gleich(wahl == "meldet_sich", Traut(k, sie, ich) > v, wahl); Ist.Gleich(wahl != "meldet_sich", Traut(k, sie, ich) < v && Steht(k, "beben_keine_nachricht"), wahl); }
    }

    [Pruefung]
    public static void Das_Haus_eines_Hochtraegers()
    {
        for (int w = 0; w < 3; w++) { var (k, ich, _, mann) = Zweisam(); k.Geld.Bekomme(ich, 20000, Einnahme.Sonstiges); k.Setze(mann, ich, 50, 50); int konto = k.Geld.Konto(ich); k.Sag("beziehungen/beben_haus", w, mann, 600, "geld_schicken,hinfahren,nichts_tun|" + Nanga); Ist.Gleich(w, Traut(k, mann, ich) switch { 57 => 0, 58 => 1, < 50 => 2, _ => 3 }, "sein Vertrauen: " + Traut(k, mann, ich)); Ist.Gleich(w == 0, konto - k.Geld.Konto(ich) == 600, "geschickt"); Ist.Gleich(w == 2, konto == k.Geld.Konto(ich), "nichts tun kostet nichts"); }
        // Nur Hochträger aus der Gegend, nur nach einem starken Beben
        { var (k, ich, _, mann) = Zweisam(); k.Bestand.Wechsle(mann, Personenart.Hochtraeger); var art = k.Offen("beziehungen/beben_haus"); for (int i = 0; i < 6 && art is null; i++) { Beben(k, Nanga, true); art = k.Offen("beziehungen/beben_haus"); k.Weiter(1); } Ist.Wahr(art is null, "ohne eine Tour dort weiß niemand, wo er wohnt"); }
    }

    [Pruefung]
    public static void Nur_ein_starkes_Beben_zerstoert_Haeuser_und_nicht_alle()
    {
        foreach (bool stark in new[] { true, false })
        {
            var k = Weltprobe.Neu(240, 3, Themenwahl.Nur("beziehungen", "leute", "geld", "zeit", "ruhm").Statt("planung", () => new Beziehungsprobe.Ruhig()).Statt("fern", () => new Beziehungsprobe.Heil()).Statt("seiten", () => new Beziehungsprobe.Fragend()), true); int ich = k.Spieler; k.Allein(ich); k.Geld.Bekomme(ich, 20000, Einnahme.Sonstiges);
            var traeger = k.Bestand.Lebende.Where(p => p.Nummer != ich && p.Art == Personenart.Kletterer && k.Fahrten.Laufende(p.Nummer) is null).Take(12).Select(p => p.Nummer).ToArray(); var touren = Innen.Feld<List<Toureintrag>>(k.Ruhm, "_touren"); var von = Innen.Feld<Dictionary<int, List<int>>>(k.Ruhm, "_tourenVon");
            foreach (int w in traeger) { k.Bestand.Wechsle(w, Personenart.Hochtraeger); k.Setze(ich, w, 60, 60); k.Setze(w, ich, 60, 60); von[w] = new() { touren.Count }; touren.Add(new Toureintrag(k.Heute, Nanga, "", w, new[] { w }, Array.Empty<int>(), Array.Empty<int>(), Tourausgang.Oben, 0, false, false, false, false, false, 8000, 0, 100)); }
            Beben(k, Eiger, stark); Ist.Wahr(k.Offen("beziehungen/beben_haus") is null, "ein Beben anderswo trifft niemanden"); Beben(k, Nanga, stark); int weg = k.Fragen.Offen.Count(f => f.Art == "beziehungen/beben_haus"); Console.WriteLine($"  {(stark ? "stark" : "mittel")}: {weg} von {traeger.Length} Häusern"); Ist.Wahr(stark ? weg is > 3 and < 12 : weg == 0, "Häuser: " + weg);
            if (k.Offen("beziehungen/beben_haus") is { } q) { var t = q.Text.Werte; Ist.Wahr(t["geld"] == "600" && int.Parse(t["reise"]) > 0 && int.Parse(t["tage"]) > 14, "was es kostet und wie lange es dauert"); int konto = k.Geld.Konto(ich); k.Antworte("beziehungen/beben_haus", "hinfahren"); Ist.Wahr(k.Geld.Konto(ich) < konto, "die Reise kostet"); }
        }
    }
}
