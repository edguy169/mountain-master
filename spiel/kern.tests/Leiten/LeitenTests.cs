using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Entscheiden;

namespace MountainMaster.Tests.Leiten;

/// <summary>Die Tabellen zum Leiten aus dem Konzept, eine nach der anderen: Gipfelteam (P236, P237), Ja sagen, Umplanen (P183, P225, P227, P231), Erzählen (P238), Umkehrzeit und Flaschen (P176, P177).</summary>
public static class LeitenTests
{
    private static Spielkern K => KletterHilfe.Kern;
    private static Person P(Wesen w = Wesen.Keines, double koennen = 5, int nr = 1, double verfassung = 80) => new(Enumerable.Repeat(koennen, 10).ToArray()) { Nummer = nr, Wesen = w, Verfassung = verfassung };
    private static Anwaerter A(double koennen, int nr, double obergrenze = 100, double zuSchwer = 0, bool versprochen = false, Zielgewicht ziel = Zielgewicht.Normal) => new(P(koennen: koennen, nr: nr), obergrenze, zuSchwer, ziel, versprochen);

    [Pruefung]
    public static void Wie_viele_zum_Gipfel_gehen()
    {
        var g = K.Expeditionsplaner.Gipfel;
        Ist.Gleich(2, g.WieViele(10, 13, Gipfelgelaende.SteilOderUnbekannt, true), "Everest 1953"); Ist.Gleich(6, g.WieViele(6, 8, Gipfelgelaende.GratUndFirn), "Dhaulagiri 1960"); Ist.Gleich(10, g.WieViele(10, 200, Gipfelgelaende.LeichterSchnee), "Shishapangma 1964");
        Ist.Gleich(2, g.WieViele(6, 60, Gipfelgelaende.SteilOderUnbekannt), "Südwestwand 1975, die Ersten"); Ist.Gleich(4, g.WieViele(6, 60, Gipfelgelaende.SteilMitFixseil), "Südwestwand 1975, danach"); Ist.Gleich(3, g.WieViele(3, 5, Gipfelgelaende.SteilOderUnbekannt), "drei, wenn sonst einer übrig bleibt");
        Ist.Gleich(2, g.WieViele(6, 8, Gipfelgelaende.GratUndFirn, tageMit: n => n <= 2 ? 50 : 56), "sechs Kletterer, zwei Hochträger: vier dauert zu lang"); Ist.Gleich(6, g.WieViele(6, 12, Gipfelgelaende.GratUndFirn, tageMit: n => 50 + n * .5), "ab acht und vier sind sechs kein Problem");
    }

    [Pruefung]
    public static void Wer_zum_Gipfel_geht()
    {
        var g = K.Expeditionsplaner.Gipfel; var l = new[] { A(5, 1, ziel: Zielgewicht.Traum), A(8, 2), A(7, 3), A(6, 4, versprochen: true), A(9, 5, obergrenze: 60), A(9, 6, zuSchwer: 3) };
        Ist.Folge(new[] { 3, 0, 1, 2 }, g.Reihenfolge(l[0].Wer, l, 0, true).ToArray(), "erst wem es versprochen ist, dann der Leiter mit seinem Lebenstraum, dann die Besten"); Ist.Folge(new[] { 3, 1, 2, 0 }, g.Reihenfolge(l[0].Wer, l, 0, true, true).ToArray(), "leitet er für andere, zählt nur, wer besser ist"); Ist.Gleich(80.0, Gipfelwahl.Wert(l[1], true), "Mittel aus Höhe, Ausdauer und Eis mal zehn");
        // Ein Egoist nimmt seine Freunde
        var ego = new Person(Enumerable.Repeat(5.0, 10).ToArray()) { Nummer = 1, Wesen = Wesen.Egoistisch, Mag = i => i == 3 ? 90 : 40 }; Ist.Gleich(2, g.Reihenfolge(ego, l, 0, true).Where(i => i is 1 or 2).First(), "der Freund kommt vor dem Besseren"); Ist.Wahr(Gipfelwahl.Unfair(new[] { 0, 2 }, new[] { 0, 2, 1 }, l, 0, true), "und das ist unfair"); Ist.Wahr(!Gipfelwahl.Unfair(new[] { 0, 1 }, new[] { 0, 1, 2 }, l, 0, true), "die Besten sind fair");
    }

    [Pruefung]
    public static void Wann_der_Leiter_Ja_sagt()
    {
        var g = K.Expeditionsplaner.Gipfel; double[,] soll = { { .5, 1, 1 }, { 0, .5, 1 }, { 0, 0, .25 } }; double[] v = { 30, 55, 80 }, w = { 70, 60, 50 };
        for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++) Ist.Gleich(soll[i, j], g.SagtJa(A(6, 1), w[i], 60, v[j]).Chance, $"Zeile {i}, Spalte {j}"); Ist.Gleich(Absagegrund.NichtFit, g.SagtJa(A(6, 1, obergrenze: 60), 90, 60, 90).Grund, "nicht fit"); Ist.Gleich(Absagegrund.ZuSchwach, g.SagtJa(A(6, 1, zuSchwer: 3), 90, 60, 90).Grund, "zu schwer für ihn");
    }

    [Pruefung]
    public static void Noch_ein_Versuch()
    {
        // 4 Tage je Versuch, 4 Ruhetage, 8 gefährliche Stellen, jedes zweite Mal beinahe abgestürzt (Vorlage versuche_probe.py)
        var u = K.Umplanen; int Versuche(double tage, double mal, double verfassung, out Versuchsende ende) { int n = 0; while (true) { n++; tage -= 4; verfassung -= u.Rueckschlag(Zielgewicht.Gross) * mal + 12; ende = u.NochEinmal(P(verfassung: verfassung + 4 * u.RuhetagPlus), 85, Zielgewicht.Gross, tage, 4, 2, 1); if (ende != Versuchsende.Keines) return n; verfassung += 4 * u.RuhetagPlus; tage -= 4; } }
        foreach (var (tage, mal, v, soll, warum) in new[] { (21.0, 1.0, 95.0, 2, Versuchsende.ZeitUm), (21, 1.75, 65, 2, Versuchsende.ZeitUm), (60, 1.75, 95, 4, Versuchsende.WillNicht), (60, 1.75, 65, 2, Versuchsende.WillNicht), (60, 1, 95, 6, Versuchsende.WillNicht), (60, 1, 65, 3, Versuchsende.WillNicht), (60, .5, 95, 7, Versuchsende.ZeitUm), (60, .5, 65, 4, Versuchsende.WillNicht) })
        { int n = Versuche(tage, mal, v, out var e); Ist.Gleich(soll, n, $"{tage} Tage, Rückschlag mal {mal}, Verfassung {v}"); Ist.Gleich(warum, e, "und dann ist Schluss, weil"); }
        Ist.Gleich(Versuchsende.StelleZuSchwer, u.NochEinmal(P(), 90, Zielgewicht.Gross, 50, 4, 2, 3), "drei Punkte zu schwer"); Ist.Gleich(Versuchsende.Keines, u.NochEinmal(P(), 90, Zielgewicht.Gross, 50, 4, 2, 3, true), "mit Haken doch"); Ist.Gleich(Versuchsende.WillNicht, u.NochEinmal(P(verfassung: 50), 90, Zielgewicht.Training, 50, 4, 2), "nur zum Training braucht es mehr Lust"); Ist.Gleich(Versuchsende.KoerperNicht, u.NochEinmal(P(), 65, Zielgewicht.Gross, 50, 4, 2), "der Körper macht nicht mehr mit");
    }

    [Pruefung]
    public static void Unten_bleiben_hinfahren_und_erkunden()
    {
        var u = K.Umplanen; Ist.Gleich(Untenbleiben.HochgehenUndBauen, u.Unten(.1, .15, true, 1), "genug bekannt und sicher genug"); Ist.Gleich(Untenbleiben.Fernglas, u.Unten(.4, .15, true, 1), "zu viel unbekannt"); Ist.Gleich(Untenbleiben.Zuschauen, u.Unten(.1, .15, false, 3), "zu gefährlich, erst zuschauen"); Ist.Gleich(Untenbleiben.AndereLinie, u.Unten(.1, .15, false, 14), "nach 14 Tagen wird es nicht besser"); Ist.Gleich(Untenbleiben.Fernglas, u.Unten(.1, .05, true, 1), "Vorsichtige wollen mehr wissen");
        Ist.Wahr(u.FaehrtHin(Zielgewicht.Gross, false, 20000, 50000, true, abenteuerlustig: true) && !u.FaehrtHin(Zielgewicht.Gross, false, 20000, 50000, true) && !u.FaehrtHin(Zielgewicht.Traum, false, 20000, 5000, true, abenteuerlustig: true), "Anteile vom Ersparten"); Ist.Wahr(u.FaehrtHin(Zielgewicht.Gross, false, 300, 5000, true, schonInDerGegend: true) && !u.FaehrtHin(Zielgewicht.Gross, false, 300, 5000, true, vorsichtig: true) && u.FaehrtHin(Zielgewicht.Gross, false, 300, 5000, true, vorsichtig: true, schonInDerGegend: true), "Vorsichtige nur, wenn sie schon da sind");
        Ist.Wahr(u.ErstErkunden(10000, 127000) && !u.ErstErkunden(10000, 14000) && !u.ErstErkunden(10000, 127000, true), "Karl Hellerkamm erkundet, die vier Freunde fahren gleich hin");
        Ist.Gleich(Angebotsantwort.Wechselt, u.BesseresAngebot(Zielgewicht.Gross, Zielgewicht.Traum, false, 500, 5000, 0, 4000), "500 M weg"); Ist.Gleich(Angebotsantwort.BleibtZuTeuer, u.BesseresAngebot(Zielgewicht.Gross, Zielgewicht.Traum, false, 2000, 5000, 0, 4000), "2.000 M weg"); Ist.Gleich(Angebotsantwort.BleibtNichtGroesser, u.BesseresAngebot(Zielgewicht.Gross, Zielgewicht.Gross, false, 0, 5000, 0, 4000), "nicht größer");
        Ist.Gleich(Angebotsantwort.BleibtBeimWort, u.BesseresAngebot(Zielgewicht.Normal, Zielgewicht.Gross, false, 400, 5000, 0, 4000, true, Wesen.Treu), "Treue halten ihr Wort"); Ist.Gleich(Angebotsantwort.Wechselt, u.BesseresAngebot(Zielgewicht.Gross, Zielgewicht.Traum, false, 500, 5000, 0, 4000, true, Wesen.Treu), "außer für den Lebenstraum"); Ist.Gleich(Angebotsantwort.BleibtBeimWort, u.BesseresAngebot(Zielgewicht.Gross, Zielgewicht.Traum, false, 500, 5000, 0, 4000, true, Wesen.Treu, true), "einem Freund gegenüber nie");
        Ist.Folge(new[] { Planaenderung.FrueherLos, Planaenderung.MehrReserve, Planaenderung.MehrOderStaerkereLeute, Planaenderung.AndereRoute, Planaenderung.Verschieben }, u.Aenderungen(Zielgewicht.Gross, Zielgewicht.Normal).ToArray(), "die Reihenfolge"); Ist.Wahr(u.Aenderungen(Zielgewicht.Training, Zielgewicht.Training).Contains(Planaenderung.AndererGipfel), "beim Training auch ein anderer Gipfel");
    }

    [Pruefung]
    public static void Was_man_sich_erzaehlt()
    {
        var r = K.Erzaehlregeln; Ist.Gleich((5.0, 7.0), r.Neu((4, 7), (5, 8), 60), "4 bis 7 und 5 bis 8"); Ist.Gleich((6.0, 7.0), r.Neu((4, 7), (6, 7), 60), "er war selbst dort"); Ist.Gleich((5.0, 8.0), r.Neu(null, (5, 8), 60), "vorher grau"); Ist.Gleich((7.0, 8.0), r.Neu((3, 5), (7, 8), 50), "passt nicht, aber er vertraut ihm"); Ist.Gleich((3.0, 5.0), r.Neu((3, 5), (7, 8), 49), "passt nicht, und er vertraut ihm nicht");
        Ist.Gleich(Erzaehlt.Alles, r.WasErSagt(P(), 50), "ab 50 alles"); Ist.Gleich(Erzaehlt.NurToedliches, r.WasErSagt(P(), 49), "darunter nur, was einen umbringt"); Ist.Gleich(Erzaehlt.NurToedliches, r.WasErSagt(P(Wesen.Egoistisch), 60), "Egoisten erst ab 68"); Ist.Gleich(Erzaehlt.Alles, r.WasErSagt(P(Wesen.Egoistisch), 68), "dann alles"); Ist.Gleich(Erzaehlt.ToedlichesRestImTausch, r.WasErSagt(P(), 90, true), "wer dort selbst etwas vorhat"); Ist.Gleich(Erzaehlt.Alles, r.WasErSagt(P(), 20, true, true), "im Tausch"); Ist.Gleich(Erzaehlt.Nichts, r.WasErSagt(P(Wesen.Gefuehlskalt), 90, true), "Gefühlskalte sagen nichts");
        Ist.Gleich((6.0, 9.0), r.Gelogen((4, 7)), "eine Lüge ist zwei Punkte schwerer"); Ist.Wahr(r.WarGelogen((6, 9), 4, true) && !r.WarGelogen((6, 9), 5, true) && !r.WarGelogen((6, 9), 4, false), "zwei Punkte daneben, und er war dort");
    }

    [Pruefung]
    public static void Umkehrzeit_Flaschen_und_Warten()
    {
        var l = K.Leiterregeln; Ist.Gleich(11.0, l.Umkehrzeit(P(), 18.5, 5), "normal 11 Uhr"); Ist.Gleich(12.5, l.Umkehrzeit(P(Wesen.Waghalsig), 18.5, 5), "waghalsig halb eins"); Ist.Gleich(10.0, l.Umkehrzeit(P(Wesen.Vorsichtig), 18.5, 5), "vorsichtig 10 Uhr");
        Ist.Gleich(1.0, l.WieLangeWarten(7900, 5, 0), "auf 8.000 m eine Nacht mehr"); Ist.Gleich(2.0, l.WieLangeWarten(7900, 5, 2), "mit genug Sauerstoff zwei"); Ist.Gleich(0.0, l.WieLangeWarten(8500, 5, 5), "darüber gar nicht"); Ist.Gleich(2.0, l.WieLangeWarten(7000, 5), "darunter ein bis zwei Tage"); Ist.Gleich(1.0, l.WieLangeWarten(7000, 1), "nur, solange das Essen reicht"); Ist.Wahr(l.WieLangeWarten(7000, 1, 0, true) is null, "ist der Abstieg gefährlicher, bleibt man sitzen");
        Ist.Wahr(l.FreieHand(new Person { Vertraut = _ => 61 }, P(koennen: 6)) && !l.FreieHand(new Person { Vertraut = _ => 59 }, P(koennen: 6)) && !l.FreieHand(new Person { Vertraut = _ => 90 }, P(koennen: 5)) && !l.FreieHand(new Person { Wesen = Wesen.Kontrollierend, Vertraut = _ => 70 }, P(koennen: 6)) && l.FreieHand(new Person { Wesen = Wesen.Gelassen, Vertraut = _ => 52 }, P(koennen: 6)), "freie Hand");
    }

    [Pruefung]
    public static void Jeder_Text_zum_Leiten_ist_da()
    {
        var alle = Enum.GetValues<Tagwerk>().Select(Leitentexte.Schluessel).Concat(Enum.GetValues<Bergaufgabe>().Select(Leitentexte.Schluessel)).Concat(Enum.GetValues<Expeditionsstand>().Select(Leitentexte.Schluessel)).Concat(Enum.GetValues<Kern.Leiten.Auswegart>().Select(Leitentexte.Schluessel)).Concat(Enum.GetValues<Absagegrund>().Select(Leitentexte.Schluessel)).Concat(Enum.GetValues<Planeinwand>().Select(Leitentexte.Schluessel)).Concat(Enum.GetValues<Heimgrund>().Select(Leitentexte.Schluessel))
            .Concat(Enum.GetValues<Gipfelstart>().Select(Leitentexte.Schluessel)).Concat(Enum.GetValues<Untenbleiben>().Select(Leitentexte.Schluessel)).Concat(Enum.GetValues<Versuchsende>().Select(Leitentexte.Schluessel)).Concat(Enum.GetValues<Zielabsage>().Select(Leitentexte.Schluessel)).Concat(Enum.GetValues<Planaenderung>().Select(Leitentexte.Schluessel)).Concat(Enum.GetValues<Erzaehlt>().Select(Leitentexte.Schluessel)).Concat(Enum.GetValues<Gruppenstand>().Select(Entscheidungstexte.Schluessel)).ToArray();
        foreach (string k in alle) Ist.Wahr(K.Texte.Schluessel.Contains(k), "Text zu " + k); Ist.Gleich(alle.Length, alle.Distinct().Count(), "jeder hat seinen eigenen");
    }
}
