using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Planung;

namespace MountainMaster.Tests.Karriere.Planung;

/// <summary>Die Regeln gegen die Vorlagen in verfahren/spiel. Dieselben Eingaben müssen dieselben Antworten geben.</summary>
public static class PlanungsregelTests
{
    private static readonly Lazy<Planungsregeln> _r = new(() => { var k = KletterHilfe.Neu(); return Planungsregeln.Von(k.Karriereregeln, k.Eigenschaften); }); private static Planungsregeln R => _r.Value;
    private static UInt128 W(params string[] woerter) { UInt128 b = 0; foreach (string w in woerter) b |= R.Wort(w); return b; }

    [Pruefung]
    public static void Schritte_und_Groesse_wie_in_der_Vorlage()       // ziele_probe, P216
    {
        foreach (var (name, a, erst, unmoeglich, n, soll) in new[] { ("6.000er nach den Alpen", (6, 4810.0, 5, 6100.0), 1, false, 2, Zielgroesse.Gross), ("7.000er nach den Alpen", (6, 4810, 6, 7100), 1, false, 3, Zielgroesse.Traum), ("Profi, 7.000er", (8, 8126, 6, 7100), 0, false, 0, Zielgroesse.Locker), ("Profi, noch ein 8.000er", (8, 8126, 7, 8035), 0, false, 0, Zielgroesse.Normal),
            ("Eiger mit 16", (5, 3900, 8, 3967), 0, false, 3, Zielgroesse.Traum), ("Nanga Parbat nach dem Eiger", (8, 4800, 8, 8126), 1, false, 4, Zielgroesse.Traum), ("Everest ohne Flaschen", (9, 8126, 9, 8849), 0, true, 3, Zielgroesse.Traum), ("Walkerpfeiler", (7, 4810, 8, 4208), 0, false, 1, Zielgroesse.Gross) })
        { int s = R.Schritte(a.Item1, a.Item2, a.Item3, a.Item4, erst, false, unmoeglich); Ist.Gleich(n, s, name + ", Schritte"); Ist.Gleich(soll, R.Groesse(s, a.Item1, a.Item2, a.Item3, a.Item4), name); }
        Ist.Wahr(!R.AlsTraum(R.Schritte(5, 3900, 8, 8126, 1, false, false), W("ehrgeizig")), "mit 16 ist der Nanga Parbat noch zu weit weg"); Ist.Gleich(173, R.Ziele.Count, "Ziele");
        var l = R.Ziele.Where(z => z.Traum == 1).OrderByDescending(z => R.Gewicht(z, W("mag alpen", "ohne ehrgeiz", "gesellig"))).ThenBy(z => z.Nr).Take(5).Select(z => z.Nr).ToArray(); Ist.Wahr(l.Contains(9) && l.Contains(8), "ohne Ehrgeiz und mit Liebe zu den Alpen: Mont Blanc und Matterhorn, nicht " + string.Join(", ", l));
    }

    [Pruefung]
    public static void Ein_anderer_war_schneller_wie_in_der_Vorlage()       // traum_weg_probe, P280
    {
        void P(Traumweg weg, double v, int n, (Traumweg, double, int) ist, string was) => Ist.Gleich((weg, v, n), ist, was); var e = W("ehrgeizig");
        P(Traumweg.NichtsAendertSich, 0, 4, R.WarSchneller(4, e, false, false, true), "alle 14"); P(Traumweg.NaechsterFreierBerg, 0, 4, R.WarSchneller(4, 0, true, true, true), "irgendwo der Erste"); P(Traumweg.Bleibt, -5, 3, R.WarSchneller(4, 0, false, true, true), "Cerro Torre"); P(Traumweg.GrossesProjekt, -5, 2, R.WarSchneller(3, 0, false, true, true), "drei Schritte");
        P(Traumweg.BleibtEigeneArt, -5, 3, R.WarSchneller(3, e, false, true, true), "ehrgeizig"); P(Traumweg.GrossesProjekt, -5, 2, R.WarSchneller(3, e, false, true, false), "nichts mehr frei"); P(Traumweg.NurNochNormal, -5, 0, R.WarSchneller(1, 0, false, true, true), "ein Schritt"); P(Traumweg.LaesstEs, -5, 0, R.WarSchneller(4, W("leicht entmutigt"), false, true, true), "leicht entmutigt");
    }

    [Pruefung]
    public static void Bedeutung_und_Familie_wie_in_der_Vorlage()       // bedeutung_probe, P267, P269, P270
    {
        Ist.Gleich(Bedeutung.Lebensinhalt, R.Bedeutung(W("ehrgeizig", "unabhängig"), Talentstufe.Normal), "ehrgeizig und unabhängig"); Ist.Wahr(R.Bedeutung(W("ohne ehrgeiz"), Talentstufe.Normal) == Bedeutung.Hobby && R.Bedeutung(W("ohne ehrgeiz"), Talentstufe.Elite) != Bedeutung.Hobby, "ohne Ehrgeiz ist es ein Hobby, aber nie bei einem Elite-Talent");
        Ist.Gleich(1.0, R.Familie(W("egoistisch"), Bedeutung.SehrWichtig, true, true, false), "Egoisten ändern nichts"); double kinder = R.Familie(W("verantwortungsbewusst"), Bedeutung.SehrWichtig, true, true, false), partner = R.Familie(W("verantwortungsbewusst"), Bedeutung.SehrWichtig, false, true, false), knapp = R.Familie(W("verantwortungsbewusst"), Bedeutung.SehrWichtig, true, true, true);
        Ist.Wahr(kinder < partner && partner < 1 && kinder < knapp && knapp < 1, $"Kinder {kinder}, nur Partner {partner}, Kinder und knappes Geld {knapp}"); var k = Weltprobe.Neu(400); var z = k.Bestand.Lebende.GroupBy(p => k.Planung.Bedeutung(p.Nummer)).ToDictionary(g => g.Key, g => 100.0 * g.Count() / k.Bestand.Lebende.Count); Console.WriteLine("  " + string.Join(", ", z.Select(x => $"{x.Key} {x.Value:0} %"))); Ist.Wahr(z.Count == 3, "alle drei kommen vor");
    }

    [Pruefung]
    public static void Versuche_und_Erkunden_wie_in_der_Vorlage()       // versuche_probe, P225, P231
    {
        Ist.Gleich((127000.0, false), R.Budget(127000, 10000, true), "weiß genug"); Ist.Gleich((14000.0, false), R.Budget(14000, 10000, false), "vier Freunde"); Ist.Gleich((137000.0, true), R.Budget(127000, 10000, false), "große Expedition"); var (g, t) = (Zielgewicht.Gross, Zielgewicht.Traum); var mut = W("abenteuerlustig"); var vor = W("vorsichtig");
        Ist.Wahr(R.FaehrtHin(20000, 50000, g, mut, false, false) && !R.FaehrtHin(20000, 50000, g, 0, false, false) && !R.FaehrtHin(20000, 5000, t, mut, false, false) && R.FaehrtHin(300, 5000, g, 0, false, true) && !R.FaehrtHin(300, 5000, g, vor, false, false) && R.FaehrtHin(300, 5000, g, vor, false, true), "ohne Plan B");
        Ist.Gleich(Versuchsantwort.ZuSchwer, R.NochEinVersuch(80, 90, 0, 3, 50, 4, 2, g), "drei zu schwer"); Ist.Gleich(Versuchsantwort.Ja, R.NochEinVersuch(80, 90, 0, 3, 50, 4, 2, g, true), "mit Umweg"); Ist.Gleich(Versuchsantwort.WillNichtMehr, R.NochEinVersuch(50, 90, 0, 1, 50, 4, 2, Zielgewicht.Training), "Training"); Ist.Gleich(Versuchsantwort.KeineZeit, R.NochEinVersuch(80, 90, 0, 1, 7, 4, 2, g), "die Zeit reicht nicht"); Ist.Gleich(Versuchsantwort.KannNichtMehr, R.NochEinVersuch(80, 20, 0, 1, 50, 4, 2, g), "erschöpft");
        Ist.Gleich((80.0, 160.0), (R.UnterwegsImMonat("Nepal", 1963), R.UnterwegsImMonat("Deutschland", 1963)), "ein Monat in Nepal und daheim, weiterziehen_probe"); Ist.Wahr(R.HeimMitVerfassung(30) && !R.HeimMitVerfassung(70), "wer fertig ist, fährt heim");
    }

    [Pruefung]
    public static void Besseres_Angebot_wie_in_der_Vorlage()       // umplanen_probe, P227
    {
        Angebotsantwort A(Zielgewicht alt, Zielgewicht neu, double weg, bool wort = false, string? w = null) => R.Angebot(alt, neu, false, weg, 5000, 0, 4000, wort, w is null ? 0 : W(w)); var (n, g, t) = (Zielgewicht.Normal, Zielgewicht.Gross, Zielgewicht.Traum);
        Ist.Wahr(A(g, t, 500) == Angebotsantwort.Wechselt && A(g, t, 1000) == Angebotsantwort.Wechselt && A(g, t, 2000) == Angebotsantwort.BleibtZuTeuer && A(g, g, 0) == Angebotsantwort.BleibtNichtGroesser && A(n, g, 400, true, "treu") == Angebotsantwort.BleibtWortGegeben && A(g, t, 500, true, "treu") == Angebotsantwort.Wechselt, "wie in der Vorlage"); Ist.Gleich(Angebotsantwort.Beides, R.Angebot(g, t, true, 500, 5000, 0, 4000, false, 0), "beides geht");
        Ist.Wahr(R.WortMal(120) == .5 && R.WortMal(30) == 1, "mehr als drei Monate vorher halb (P84)");
    }

    [Pruefung]
    public static void Was_ein_Pro_verlangt_wie_in_der_Vorlage()       // mitkommen_probe, P233
    {
        void P(int? echt, int? sagt, double lohn, int lust, double gefahr, bool braucht = false, params string[] w) { Ist.Gleich(echt, R.Preis(lohn, 3, lust, gefahr, W(w), braucht, false), $"Preis {lust} {gefahr} {string.Join(",", w)}"); Ist.Gleich(sagt, R.Forderung(lohn, 3, lust, gefahr, W(w), braucht, false), "Forderung"); }
        P(0, 1800, 600, 2, 50); P(1800, 3600, 600, 1, 35); P(3600, 3600, 600, 0, 20); P(10800, 10800, 600, 0, 35, true); P(null, null, 600, 0, 50, true); P(18000, 18000, 600, 0, 50, true, "verantwortungslos"); P(10800, 10800, 600, 0, 50, true, "waghalsig"); P(null, null, 600, 0, 35, true, "vorsichtig"); P(12000, 12000, 2000, 0, 20); P(6000, 12000, 2000, 1, 20); P(null, null, 600, 0, 35);
    }

    [Pruefung]
    public static void Absagen_oder_trotzdem_fahren_wie_in_der_Vorlage()       // absagen_probe, P247
    {
        foreach (var (weg, lohn, w, traum, soll) in new[] { (100.0, 580.0, "stur", false, false), (3400, 580, "", false, false), (3400, 580, "stur", false, true), (3400, 580, "vorsichtig", true, false), (10600, 580, "", false, true), (10600, 580, "vorsichtig", false, false), (10600, 20000, "stur", false, false), (100000, 20000, "", true, true) }) Ist.Gleich(soll, R.FaehrtTrotzdem(weg, lohn, w.Length == 0 ? 0 : W(w), traum), $"{weg} von {lohn}, {w}");
    }

    [Pruefung]
    public static void Selbst_planen_oder_mitgehen_wie_in_der_Vorlage()       // organisieren_probe, P241, P242
    {
        double J(double kosten, double hat, double spart) => R.Jahre(kosten, hat, spart, 0, 2); double everest = J(127490, 1000, 2420), klein = J(5930, 1000, 2420), mit = J(4190, 1000, 2420); Ist.Wahr(Math.Abs(klein - 2.04) < .1 && Math.Abs(mit - 1.32) < .1 && everest > 20, $"{klein:0.0} und {mit:0.0} Jahre");
        Ist.Gleich(Zielweg.InPosition, R.Weg(null, 13.8, 0, false, false), "Hilfsarbeiter am Everest"); Ist.Gleich(Zielweg.Mitgehen, R.Weg(null, mit, 0, false, false), "gegen Selbstkosten"); Ist.Gleich(Zielweg.Mitgehen, R.Weg(klein, mit, W("teamspieler"), false, false), "Teamspieler"); Ist.Gleich(Zielweg.Selbst, R.Weg(klein, mit, W("unabhängig"), false, false), "unabhängig"); Ist.Gleich(Zielweg.Mitgehen, R.Weg(6.3, 0, W("geborener anführer"), false, false), "Arzt"); Ist.Gleich(Zielweg.Selbst, R.Weg(2.2, 0, W("geborener anführer"), false, false), "Reicher");
        Ist.Wahr(R.Denkbar(7500) >= 7760 && R.Denkbar(7500) < 8035, "Alpinstil: ein Stück über dem Höchsten ist denkbar"); Ist.Wahr(R.NoetigeFuehrung(true, true, 0) > R.NoetigeFuehrung(true, false, 0) && R.NoetigeFuehrung(false, false, 0) == 0, "Belagerungen verlangen mehr Führung, kleine Touren keine");
    }

    [Pruefung]
    public static void Wann_einer_Ja_sagt_wie_in_der_Vorlage()       // einladung_probe, P298
    {
        // Ein Bekannter fragt fürs Wochenende: Training reicht. Zwei Punkte zu leicht: keine Lust, außer ein Freund fragt
        (Neingrund, Jagrund) A(UInt128 w, bool mag, double gefahr, double vertrauen, double sympathie, Zielgewicht ziel, double luft, bool expedition) { var x = R.Antwort(z => R.Grenze(w, z), mag, gefahr, vertrauen, sympathie, ziel, luft, expedition, false); return (x.Nein, x.Grund); } var n = Zielgewicht.Normal;
        Ist.Gleich((Neingrund.Keiner, Jagrund.Training), A(0, false, 18, 50, 52, n, 0, false), "so schwer wie sein Können"); Ist.Gleich(Neingrund.KeineLust, A(0, false, 12, 50, 52, n, 2, false).Item1, "zu leicht"); Ist.Gleich((Neingrund.Keiner, Jagrund.Freund), A(0, false, 12, 60, 60, n, 2, false), "ein Freund fragt");
        Ist.Gleich(Neingrund.MagIhnNicht, A(0, true, 35, 35, 50, Zielgewicht.Gross, 0, true).Item1, "traut dem Leiter nicht"); Ist.Gleich((Neingrund.Keiner, Jagrund.Ziel), A(0, true, 35, 50, 50, Zielgewicht.Gross, 0, true), "sein großes Projekt"); Ist.Gleich(Neingrund.KeineLust, A(0, false, 35, 50, 50, n, 0, true).Item1, "eine fremde Expedition ist kein Training");
        Ist.Wahr(A(W("vorsichtig"), true, 35, 50, 52, n, 0, false).Item1 == Neingrund.ZuGefaehrlich && A(W("waghalsig"), true, 35, 50, 52, n, 0, false).Item1 == Neingrund.Keiner, "Vorsichtige sagen Nein, Waghalsige Ja");
    }

    [Pruefung]
    public static void Wer_nach_neuen_Linien_sucht_wie_in_der_Vorlage()       // route_waehlen_probe, P219, P222
    {
        Ist.Wahr(R.Neugierig(W("mag neue routen", "visionär")) == Kern.Welt.Neugier.Sucher && R.Neugierig(W("mag neue routen", "stur")) == Kern.Welt.Neugier.MagNeueRouten && R.Neugierig(W("abenteuerlustig")) == Kern.Welt.Neugier.Andere, "drei Arten"); Ist.Wahr(R.Ideen(Kern.Welt.Neugier.Sucher) == 3 && R.Ideen(Kern.Welt.Neugier.Andere) == 1 && R.MerklisteHoechstens == 10, "drei Ideen, höchstens zehn auf der Liste");
        Ist.Wahr(R.Grau(W("vorsichtig")) < R.Grau(0) && R.Grau(0) < R.Grau(W("abenteuerlustig")), "wie viel unbekannt sein darf"); Ist.Wahr(R.Passt(-1) > R.Passt(1) && R.Passt(0) > R.Passt(3) && R.Passt(-1) > R.Passt(-4), "am liebsten etwas schwerer als das eigene Können (P55, RED4-K F6)");
    }
}
