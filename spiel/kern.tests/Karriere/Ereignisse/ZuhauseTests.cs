using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Ereignisse;
using MountainMaster.Tests.Karriere.Beziehungen;
using MountainMaster.Tests.Karriere.Fix11;

namespace MountainMaster.Tests.Karriere.Ereignisse;

/// <summary>Was zwischen dem Spieler und seinem Partner passiert, jede Antwort mit ihrer Wirkung (WM7.3, P255 bis P266, P306).</summary>
public static class ZuhauseTests
{
    private const string Nanga = "OBJ_HIMALAYA_OUTSIDE_NEPAL_WESTERN_HIMALAYA_NANGA_PARBAT";
    internal static object Z(Karrierewelt k) => Innen.Feld<object>(k.Beziehungen, "Z");
    internal static T Z<T>(Karrierewelt k, string feld) => Innen.Feld<T>(Z(k), feld);
    internal static bool Steht(Karrierewelt k, string text) => k.Beziehungen.Tagebuch.Any(z => z.Text.Schluessel.EndsWith("." + text, StringComparison.Ordinal));
    internal static double Mag(Karrierewelt k, int wer, int zu) => k.Beziehungen.Sympathie(wer, zu);
    internal static double Traut(Karrierewelt k, int wer, int zu) => k.Beziehungen.Vertrauen(wer, zu);
    /// <summary>Der Spieler mit einer Partnerin, die nicht klettert, und einem Freund, der klettert.</summary>
    internal static (Karrierewelt K, int Ich, int Sie, int Mann) Zweisam(params string[] zuege) { var (k, ich, frau, mann) = FamilieFundeTests.Welt(); k.Paar(ich, frau); k.Bestand.Wechsle(frau, Personenart.Angehoeriger); for (int i = 0; i < 10; i++) k.Bestand[frau].Kletterer.Koennen[i] = 1; k.Mit(frau, zuege.Append("NO_CLIMBING").ToArray()); k.Weiter(1); k.Setze(frau, ich, 70, 75); return (k, ich, frau, mann); }
    internal static Fahrt Plane(Karrierewelt k, int leiter, int[] leute, string ziel = Nanga, int ab = 40, int tage = 40, Fahrtart art = Fahrtart.Expedition) => k.Fahrten.Plane(new Fahrtplan("pruefung", art, ziel, "", leiter, leute, k.Heute.AddDays(ab), tage)).Fahrt ?? throw new PruefungFehlt("die Fahrt ging nicht");
    private static void Stelle(Karrierewelt k, string was, params object?[] mit) => Innen.Tue(k, k.Beziehungen, was, mit);
    /// <summary>Tut etwas so, als wäre heute derselbe Tag in einem anderen Jahr.</summary>
    private static void ImJahr(Karrierewelt k, int jahr, Action tun) { const string Tag = "<Heute>k__BackingField"; var heute = k.Heute; Innen.Setze(k, Tag, new DateOnly(jahr, heute.Month, heute.Day)); try { tun(); } finally { Innen.Setze(k, Tag, heute); } }
    /// <summary>Gibt auf die offene Frage die Antwort mit diesem Namen.</summary>
    internal static void Antworte(this Karrierewelt k, string art, string wahl) { var f = k.Offen(art) ?? throw new PruefungFehlt("nicht gefragt: " + art); int i = f.Antworten.ToList().FindIndex(a => a.Schluessel.EndsWith("antwort_" + wahl, StringComparison.Ordinal)); Ist.Wahr(i >= 0, $"{art} hat keine Antwort {wahl}"); k.Fragen.Beantworte(f.Nr, i); }

    [Pruefung]
    public static void Zu_lange_weg_und_heimkommen()       // P255
    {
        var (k, ich, sie, _) = Zweisam(); double v = Traut(k, sie, ich), s = Mag(k, sie, ich); k.Sag("beziehungen/zu_lange_weg", 0, sie, 0, "zuhoeren,kuerzer_fahren,abtun|"); Ist.Wahr(Traut(k, sie, ich) > v && Mag(k, sie, ich) > s, "zuhören ist ein gutes Gespräch"); Ist.Gleich(0, Z<int>(k, "ZuhauseBis"), "versprochen ist nichts");
        k.Sag("beziehungen/zu_lange_weg", 1, sie, 0, "zuhoeren,kuerzer_fahren,abtun|"); Ist.Gleich(k.Heute.AddMonths(6).DayNumber, Z<int>(k, "ZuhauseBis"), "ein halbes Jahr zuhause"); Ist.Wahr(Steht(k, "versprichst_zuhause"), "steht im Tagebuch");
        foreach (var (mag, wie) in new[] { (90, "freut"), (60, "gut"), (20, "kuehl") }) { (k, ich, sie, _) = Zweisam(); k.Setze(sie, ich, 70, mag); Stelle(k, "KommtHeim", "Nanga Parbat", 28); Ist.Wahr(!Steht(k, "heimkommen_" + wie), "vier Wochen sind noch nicht lang"); Stelle(k, "KommtHeim", "Nanga Parbat", 35); Ist.Wahr(Steht(k, "heimkommen_" + wie), $"bei Sympathie {mag}: {wie}"); }
    }

    [Pruefung]
    public static void Der_Partner_hat_Angst_und_schreibt()       // P257
    {
        foreach (string wahl in new[] { "beruhigen", "keine_antwort", "umkehren" })
        {
            var (k, ich, sie, mann) = Zweisam("NERVOUS"); var f = Plane(k, ich, new[] { ich, mann }, ab: 2); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); k.Geld.Bekomme(ich, 90000, Einnahme.Sonstiges); k.Geld.Bekomme(mann, 90000, Einnahme.Sonstiges); Ist.Wahr(k.Bis("beziehungen/angst", 60) is not null, "sie schreibt auf dem Anmarsch"); double v = Traut(k, sie, ich), s = Mag(k, sie, ich); k.Antworte("beziehungen/angst", wahl);
            Ist.Gleich(wahl == "umkehren", f.Stand != Fahrtstand.AmBerg, "nur wer umkehrt, ist nicht mehr am Berg"); Ist.Gleich(wahl != "keine_antwort", Traut(k, sie, ich) + Mag(k, sie, ich) > v + s, wahl + " und was sie davon hält"); Ist.Gleich(wahl == "umkehren", Steht(k, "umgekehrt_fuer"), "steht im Tagebuch"); Ist.Gleich(wahl == "keine_antwort", Steht(k, "wartet_auf_antwort"), "sie wartet");
        }
        // Allein heimfahren gibt es nicht, umkehren kann nur, wer leitet
        { var (k, ich, sie, mann) = Zweisam("NERVOUS"); Plane(k, mann, new[] { mann, ich }, ab: 2); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); k.Geld.Bekomme(ich, 90000, Einnahme.Sonstiges); k.Geld.Bekomme(mann, 90000, Einnahme.Sonstiges); if (k.Bis("beziehungen/angst", 60) is { } f) Ist.Gleich(2, f.Antworten.Count, "ohne umkehren"); }
    }

    [Pruefung]
    public static void Eine_Luege_kommt_heraus()       // P257, P259
    {
        double Danach(int wahl, double traut, out bool geglaubt) { var (k, ich, sie, _) = Zweisam(); k.Setze(sie, ich, traut, 75); k.Sag("beziehungen/luege", wahl, sie, 4, "gibt_zu,streitet_ab|verletzt"); geglaubt = Steht(k, "glaubt_dir"); return Traut(k, sie, ich) + Mag(k, sie, ich); }
        double zu = Danach(0, 80, out _), ab = Danach(1, 80, out bool g1), ab2 = Danach(1, 30, out bool g2), zu2 = Danach(0, 30, out _); Ist.Wahr(g1 && ab == 155, "wem sie traut, dem glaubt sie, und nichts passiert"); Ist.Wahr(zu < 155, "zugeben kostet"); Ist.Wahr(!g2 && ab2 < zu2, "ohne Vertrauen ist Abstreiten schlimmer als Zugeben");
        // Beim Geld genauso
        { var (k, ich, sie, _) = Zweisam(); k.Setze(sie, ich, 80, 75); k.Sag("beziehungen/heimlich", 1, sie, 2, "gibt_zu,streitet_ab|"); Ist.Gleich(155.0, Traut(k, sie, ich) + Mag(k, sie, ich), "auch hier glaubt sie ihm"); k.Sag("beziehungen/heimlich", 0, sie, 2, "gibt_zu,streitet_ab|"); Ist.Wahr(Traut(k, sie, ich) + Mag(k, sie, ich) < 155, "zugeben kostet"); }
    }

    [Pruefung]
    public static void Geld_fuer_den_Berg()       // P259
    {
        foreach (string wahl in new[] { "ueberreden", "weniger_nehmen", "heimlich_nehmen", "geld_lassen" })
        {
            var (k, ich, sie, mann) = Zweisam(); k.Setze(sie, ich, 60, 45); k.Geld.Bekomme(ich, 10000, Einnahme.Sonstiges); var f = Plane(k, ich, new[] { ich, mann }, ab: 100); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); int grenze = k.Beziehungen.GeldGrenze(ich, false); double vor = Mag(k, sie, ich);
            k.Verteiler.Schritt(() => k.Beziehungen.WillGemeinsamesGeld(f.Nr, 5000, (Geldstufe)Math.Max(1, grenze), false)); Ist.Wahr(k.Offen("beziehungen/geld_berg") is null || grenze < 1, "bis zu ihrer Grenze fragt niemand"); if (k.Offen("beziehungen/geld_berg") is null) k.Verteiler.Schritt(() => k.Beziehungen.WillGemeinsamesGeld(f.Nr, 5000, (Geldstufe)(grenze + 2), false));
            var frage = k.Offen("beziehungen/geld_berg")!; Ist.Wahr(frage.Text.Werte["geld"] == "5000" && frage.Text.Werte["ziel"] == "Nanga Parbat", "wie viel und wofür"); k.Antworte("beziehungen/geld_berg", wahl);
            Ist.Gleich(wahl == "geld_lassen", !f.Leute.Contains(ich) || f.Stand != Fahrtstand.Geplant, "nur wer es lässt, fährt nicht"); Ist.Gleich(wahl == "weniger_nehmen", k.Beziehungen.FuerDieFahrt(ich, f.Nr)?.ToString() == frage.Text.Werte["erlaubt"], "so viel, wie sie mitmacht, gilt für diese Fahrt"); Ist.Gleich(wahl == "ueberreden", Mag(k, sie, ich) < vor, "offen nehmen ärgert sie gleich"); Ist.Gleich(wahl == "heimlich_nehmen", Z<int>(k, "Heimlich") > 0, "heimlich kommt später heraus");
            if (wahl == "weniger_nehmen") { k.Fahrten.SageAb(f, Platzgrund.Abgesagt); Ist.Wahr(k.Beziehungen.FuerDieFahrt(ich, f.Nr) is null, "ohne Fahrt keine Abmachung"); }
        }
    }

    [Pruefung]
    public static void Heiraten_oder_nicht()       // P261
    {
        const string A = "heiraten_ja,heiraten_nein,heiraten_spaeter|", H = "termin_versprechen,ehrlich_sein,ausweichen_heirat|";
        { var (k, ich, sie, _) = Zweisam(); double s = Mag(k, sie, ich); k.Sag("beziehungen/antrag", 2, sie, 0, A); Ist.Wahr(Mag(k, sie, ich) == s && Z<int>(k, "NeinHeirat") == 0, "später heißt warten"); k.Sag("beziehungen/antrag", 1, sie, 0, A); Ist.Wahr(Mag(k, sie, ich) < s && Z<int>(k, "NeinHeirat") == k.Heute.DayNumber && Steht(k, "aerger_will_nicht_heiraten"), "ein klares Nein tut weh"); }
        double[] mag = new double[3], traut = new double[3]; for (int w = 0; w < 3; w++) { var (k, ich, sie, _) = Zweisam(); k.Sag("beziehungen/hingehalten", w, sie, 2, H); (mag[w], traut[w]) = (Mag(k, sie, ich), Traut(k, sie, ich)); Ist.Gleich(w == 0, Z<int>(k, "TerminBis") > 0, "nur wer einen Termin nennt, hat einen"); }
        Ist.Wahr(mag[0] == 75 && mag[1] < 75 && mag[1] == mag[2] && traut[1] > traut[2], $"der Termin beruhigt sie, Ehrlichkeit zählt beim Vertrauen: {string.Join(", ", mag)}, {string.Join(", ", traut)}");
        // Der Termin verstreicht
        foreach (bool haelt in new[] { true, false }) { var (k, ich, sie, _) = Zweisam(); k.Sag("beziehungen/hingehalten", 0, sie, 2, H); if (haelt) k.Sag("beziehungen/antrag", 0, sie, 0, A); for (int i = 0; i < 13; i++) { k.Setze(sie, ich, 80, 90); k.Bis("nie", 30); } Ist.Gleich(!haelt, Steht(k, "termin_vergessen"), "wer nicht heiratet, bricht sein Wort"); }
    }

    [Pruefung]
    public static void Gross_oder_klein_feiern()       // P261
    {
        foreach (int wahl in new[] { 0, 1 })
        {
            var (k, ich, sie, mann) = Zweisam(); k.Beide(ich, mann, 80, 80); k.Verteiler.Schritt(() => { }); int freunde = k.Beziehungen.Freunde(ich).Count; Ist.Wahr(freunde > 0, "er hat Freunde"); mann = k.Beziehungen.Freunde(ich)[0]; k.Geld.Bekomme(ich, 20000, Einnahme.Sonstiges); int konto = k.Geld.Konto(ich); double mag = Mag(k, mann, ich), sieMag = Mag(k, sie, ich);
            k.Sag("beziehungen/hochzeit", wahl, sie, 0, "gross_feiern,klein_feiern|"); Ist.Gleich(wahl == 0 ? 20 * (freunde + 2) : 0, konto - k.Geld.Konto(ich), "je Gast ein Tag Urlaub"); Ist.Gleich(wahl == 0, Mag(k, mann, ich) > mag, "die Freunde waren da"); Ist.Gleich(wahl == 1, Mag(k, sie, ich) > sieMag, "ein Wochenende zu zweit"); Ist.Wahr(Steht(k, wahl == 0 ? "hochzeit_gross" : "hochzeit_klein"), "steht im Tagebuch");
        }
    }

    [Pruefung]
    public static void Das_Kind_bekommt_seinen_Namen_und_traegt_ihn_beim_Klettern()       // P263, P199
    {
        var (k, ich, sie, _) = Zweisam(); k.Kind(sie); var f = k.Bis("beziehungen/kindname", 2)!; Ist.Wahr(f is not null && f.Antworten.Count == 3, "drei Vorschläge"); string b = f!.Text.Werte["b"]; Ist.Wahr(b.Length > 0 && b != f.Text.Werte["a"], "verschiedene Namen: " + b); k.Fragen.Beantworte(f.Nr, 1); int nr = k.Beziehungen.KinderVon(ich).Count; Ist.Gleich(b, k.Leute.Kind(ich, nr)!.Name, "so heißt es jetzt"); var w = Ereignisprobe.Kopie(k); Ist.Gleich(b, w.Leute.Kind(ich, nr)!.Name, "auch nach dem Laden");
    }

    [Pruefung]
    public static void Zu_wenig_gemeinsames_Leben()       // P264
    {
        const string A = "mehr_goennen,durchhalten,abwinken|"; { var (k, ich, sie, _) = Zweisam(); k.Verteiler.Schritt(() => k.Geld.SetzeLebensart(ich, Lebensart.Sparsam)); k.Bis("nie", 32); k.Setze(sie, ich, 70, 75); k.Sag("beziehungen/zu_wenig_leben", 0, sie, 2, A); Ist.Gleich(75.0, Mag(k, sie, ich), "sie leben besser, kein Ärger"); Ist.Wahr(Steht(k, "leben_besser"), "steht da"); k.Bis("nie", 32); Ist.Gleich(Lebensart.Normal, k.Geld.Haushalt(ich).Lebensart, "ab dem nächsten Monat"); }
        { var (k, ich, sie, _) = Zweisam(); k.Sag("beziehungen/zu_wenig_leben", 2, sie, 2, A); Ist.Gleich(65.0, Mag(k, sie, ich), "abwinken kostet fünf je Stufe"); }
        { var (k, ich, sie, mann) = Zweisam(); k.Sag("beziehungen/zu_wenig_leben", 1, sie, 2, A); Ist.Gleich(65.0, Mag(k, sie, ich), "ohne Fahrt gibt es nichts durchzuhalten"); }
        { var (k, ich, sie, mann) = Zweisam(); Plane(k, ich, new[] { ich, mann }, Beziehungsprobe.Eiger, 20, 4, Fahrtart.Tour); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); k.Setze(sie, ich, 70, 75); k.Sag("beziehungen/zu_wenig_leben", 1, sie, 2, A); Ist.Gleich(75.0, Mag(k, sie, ich), "bis zur Heimkehr hält sie still"); Ist.Gleich(2, Z<int>(k, "Durchhalten"), "vergessen hat sie es nicht"); }
        // Ohne Wunsch nach etwas Eigenem, sonst zählt das Gesparte mit (K C29). Hat sich bis zur Heimkehr nichts geändert, ist das Wort gebrochen. Das kostet genau so viel wie jedes andere gebrochene Wort
        {
            (double Traut, double Mag) Nach(bool leer) { var (k, ich, sie, _) = Zweisam("NERVOUS", "RESPONSIBLE"); k.Verteiler.Schritt(() => k.Geld.SetzeLebensart(ich, Lebensart.Sparsam)); k.Bis("nie", 32); k.Setze(sie, ich, 90, 75); if (leer) { Innen.Setze(Z(k), "Kaufwunsch", 0); Innen.Setze(Z(k), "Durchhalten", 2); Stelle(k, "DurchgehaltenVorbei"); Ist.Wahr(Steht(k, "nichts_geaendert"), "es hat sich nichts geändert"); } else Stelle(k, "HaeltWort", ich, sie, false); return (Traut(k, sie, ich), Mag(k, sie, ich)); }
            var leer = Nach(true); Ist.Gleich(Nach(false), leer, "wie jedes gebrochene Wort"); Ist.Wahr(leer.Traut < 90, $"das Vertrauen sinkt, {leer.Traut}");
        }
    }

    [Pruefung]
    public static void Er_geht_oder_bleibt_doch()       // P265
    {
        foreach (var (wahl, traut, mag, bleibt) in new[] { ("gehen_lassen", 80, 40, false), ("noch_einmal_reden", 80, 44, true), ("noch_einmal_reden", 20, 44, false), ("noch_einmal_reden", 80, 10, false) })
        {
            var (k, ich, sie, _) = Zweisam(); k.Setze(sie, ich, traut, mag); Stelle(k, "WillGehen"); k.Antworte("beziehungen/trennung", wahl); Ist.Gleich(bleibt, k.Beziehungen.HatPartner(ich), $"{wahl} bei Vertrauen {traut} und Sympathie {mag}"); Ist.Wahr(Steht(k, bleibt ? "bleibt_doch" : "verlaesst_dich"), "steht da");
            if (bleibt) { k.Setze(sie, ich, 80, 44); Stelle(k, "WillGehen"); k.Antworte("beziehungen/trennung", wahl); Ist.Wahr(!k.Beziehungen.HatPartner(ich), "ein zweites Mal hilft Reden nicht"); }
        }
    }

    [Pruefung]
    public static void Auf_der_Expedition_kommt_ein_Brief()       // P265
    {
        foreach (string wahl in new[] { "weitermachen", "zurueckschreiben", "heimfahren" })
        {
            var (k, ich, sie, mann) = Zweisam(); var f = Plane(k, ich, new[] { ich, mann }, ab: 2); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); k.Geld.Bekomme(ich, 90000, Einnahme.Sonstiges); k.Geld.Bekomme(mann, 90000, Einnahme.Sonstiges); for (int i = 0; i < 60 && f.Stand != Fahrtstand.AmBerg; i++) k.Bis("nie", 1); Ist.Gleich(Fahrtstand.AmBerg, f.Stand, "am Berg");
            k.Setze(sie, ich, 80, 44); Stelle(k, "WillGehen"); Ist.Wahr(k.Offen("beziehungen/trennung") is null, "keiner redet mit ihm"); k.Antworte("beziehungen/trennung_brief", wahl); Ist.Gleich(wahl == "heimfahren", f.Stand != Fahrtstand.AmBerg, "wer heimfährt, ist nicht mehr am Berg"); Ist.Gleich(wahl != "weitermachen", k.Beziehungen.HatPartner(ich), wahl);
        }
    }

    [Pruefung]
    public static void Umziehen_gegen_ihren_Willen()       // P264, P266
    {
        foreach (string wahl in new[] { "hier_bleiben", "allein_ziehen", "sich_trennen" })
        {
            var (k, ich, sie, _) = Zweisam("NERVOUS"); k.Setze(sie, ich, 50, 46); k.Bestand[ich].Kletterer.Heimat = "München"; k.Geld.Bekomme(ich, 50000, Einnahme.Sonstiges); string nach = new[] { "Chamonix", "Turin", "Grenoble" }.First(o => !k.Beziehungen.ZiehtMit(ich, o)); k.Verteiler.Schritt(() => k.Leute.PlaneUmzug(ich, nach)); for (int i = 0; i < 40 && k.Offen("beziehungen/umzug") is null; i++) k.Weiter(1);
            Ist.Gleich(nach, k.Offen("beziehungen/umzug")?.Text.Werte["ort"], "sie sagt es vor dem Umzug"); k.Antworte("beziehungen/umzug", wahl); Ist.Gleich(wahl != "sich_trennen", k.Beziehungen.HatPartner(ich), "getrennt"); k.Bis("nie", 220); Ist.Gleich(wahl != "hier_bleiben", k.Bestand[ich].Kletterer.Heimat == nach, "umgezogen: " + wahl); Ist.Gleich(wahl == "hier_bleiben", Steht(k, "ihr_bleibt"), "steht da");
        }
    }

    [Pruefung]
    public static void Die_Polizei_auf_dem_Zeltplatz()       // P260
    {
        const string A = "verheiratet_stellen,zugeben_unverheiratet,zweites_zelt|"; for (int w = 0; w < 3; w++) { var (k, ich, sie, _) = Zweisam("ADVENTUROUS"); int konto = k.Geld.Konto(ich); k.Sag("beziehungen/polizei", w, sie, 0, A); Ist.Gleich(w == 2 ? 20 : 0, konto - k.Geld.Konto(ich), "das zweite Zelt kostet"); Ist.Wahr(Steht(k, w == 0 ? Mag(k, sie, ich) < 75 ? "polizei_peinlich" : "polizei_geglaubt" : w == 1 ? "polizei_heim" : "polizei_zelt"), "steht da"); }
        // Einmal, nur ohne Trauschein und nur bis 1973
        { var (k, ich, sie, _) = Zweisam("ADVENTUROUS"); k.Bestand[ich].Kletterer.Land = "GERMAN"; k.Bestand[ich].Kletterer.Heimat = "München"; Stelle(k, "KommtDiePolizei"); bool kam = k.Offen("beziehungen/polizei") is not null; Ist.Wahr(kam, "beim ersten gemeinsamen Urlaub"); k.Antworte("beziehungen/polizei", "zweites_zelt"); Stelle(k, "KommtDiePolizei"); Ist.Wahr(k.Offen("beziehungen/polizei") is null, "nur einmal"); }
        // Das Gesetz fiel 1973, danach kommt niemand mehr
        foreach (int jahr in new[] { 1973, 1974, 1980 }) { var (k, ich, _, _) = Zweisam("ADVENTUROUS"); (k.Bestand[ich].Kletterer.Land, k.Bestand[ich].Kletterer.Heimat) = ("GERMAN", "München"); ImJahr(k, jahr, () => Stelle(k, "KommtDiePolizei")); Ist.Gleich(jahr <= 1973, k.Offen("beziehungen/polizei") is not null, $"im Jahr {jahr}"); }
        { var (k, ich, sie, _) = Zweisam("ADVENTUROUS"); k.Bestand[ich].Kletterer.Land = "GERMAN"; k.Bestand[ich].Kletterer.Heimat = "München"; k.Sag("beziehungen/antrag", 0, sie, 0, "heiraten_ja,heiraten_nein,heiraten_spaeter|"); Stelle(k, "KommtDiePolizei"); Ist.Wahr(k.Offen("beziehungen/polizei") is null, "Verheiratete fragt niemand"); }
    }

    [Pruefung]
    public static void Die_versprochene_Reise()       // P306
    {
        foreach (string wahl in new[] { "reise_fahren", "reise_verschieben", "reise_brechen" })
        {
            var (k, ich, sie, _) = Zweisam(); Stelle(k, "VersprichtReise", k.Heute.AddDays(120)); int bis = Z<int>(k, "ReiseBis"); Ist.Wahr(k.Bis("beziehungen/reise_steht_an", 95) is not null, "einen Monat vorher fragt sie"); double v = Traut(k, sie, ich); k.Antworte("beziehungen/reise_steht_an", wahl);
            if (wahl == "reise_verschieben") { Ist.Gleich(DateOnly.FromDayNumber(bis).AddMonths(12).DayNumber, Z<int>(k, "ReiseBis"), "ein Jahr später"); k.Bis("beziehungen/reise_steht_an", 370); Ist.Gleich(2, k.Offen("beziehungen/reise_steht_an")?.Antworten.Count ?? 0, "noch einmal verschieben geht nicht"); }
            else if (wahl == "reise_brechen") Ist.Wahr(Traut(k, sie, ich) < v && Steht(k, "reise_vergessen"), "gebrochen"); else Ist.Wahr(Steht(k, "reise_geplant") || Steht(k, "reise_geht_nicht"), "sie erfährt, ob es klappt");
        }
    }

    [Pruefung]
    public static void Mehr_Lohn_und_das_eigene_Haus()       // P264
    {
        foreach (int wahl in new[] { 0, 1 }) { var (k, ich, sie, _) = Zweisam(); k.Verteiler.Schritt(() => k.Geld.SetzeLebensart(ich, Lebensart.Sparsam)); k.Bis("nie", 32); k.Sag("beziehungen/mehr_verdient", wahl, sie, 0, "besser_leben,alles_sparen|"); k.Bis("nie", 32); Ist.Gleich(wahl == 0 ? Lebensart.Normal : Lebensart.Sparsam, k.Geld.Haushalt(ich).Lebensart, "wie sie jetzt leben"); }
        for (int wahl = 0; wahl < 3; wahl++)
        {
            var (k, ich, sie, _) = Zweisam(); ((Kern.Karriere.Geld.Geldthema)k.Geld).BeginneMit(ich, "ENGINEER", 60000); k.Setze(sie, ich, 70, 75); k.Sag("beziehungen/kaufen", wahl, sie, 0, "kaufen_ja,kaufen_warten,erst_der_berg|"); Ist.Wahr(!k.Geld.Haushalt(ich).Eigen, "vor der Frage nach dem Kredit ist nichts unterschrieben");
            // Seit WM-LÜCKEN F15 folgt auf das Ja die Frage, wie viel sie leihen
            if (wahl == 0) { var q = k.Fragen.Offen.Last(f => f.Art == "beziehungen/kredit"); k.Verteiler.Schritt(() => k.Fragen.Beantworte(q.Nr, q.Vorschlag)); }
            Ist.Gleich(wahl == 0, k.Geld.Haushalt(ich).Eigen, "gekauft"); Ist.Gleich(wahl == 2, Mag(k, sie, ich) < 75, "erst der Berg ärgert sie sofort");
        }
    }
}
