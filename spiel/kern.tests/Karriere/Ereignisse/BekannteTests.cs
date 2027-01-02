using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Ereignisse;
using MountainMaster.Tests.Karriere.Beziehungen;
using MountainMaster.Tests.Karriere.Fix11;
using static MountainMaster.Tests.Karriere.Ereignisse.ZuhauseTests;

namespace MountainMaster.Tests.Karriere.Ereignisse;

/// <summary>Was der Spieler mit Freunden, Bekannten und beim Traum erlebt, jede Antwort mit ihrer Wirkung (WM7.3).</summary>
public static class BekannteTests
{
    private const string Nanga = "OBJ_HIMALAYA_OUTSIDE_NEPAL_WESTERN_HIMALAYA_NANGA_PARBAT", Eiger = Beziehungsprobe.Eiger;
    /// <summary>Der Spieler, eine Frau und ein Mann, die beide klettern und seine Freunde sind.</summary>
    private static (Karrierewelt K, int Ich, int Frau, int Mann) Freunde(double traut = 75, double mag = 80)
    {
        var (k, ich, frau, mann) = FamilieFundeTests.Welt(); foreach (int w in new[] { ich, frau, mann }) { for (int i = 0; i < 10; i++) k.Bestand[w].Kletterer.Koennen[i] = 7; if (w != ich) k.Mit(w); k.Geld.Bekomme(w, 20000, Einnahme.Sonstiges); } foreach (int w in new[] { frau, mann }) k.Beide(ich, w, traut, mag); k.Weiter(1); foreach (int w in new[] { frau, mann }) Befreunde(k, ich, w, traut, mag); Ohne(k); return (k, ich, frau, mann);
    }
    private static void Ohne(Karrierewelt k) { foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); }
    internal static void Befreunde(Karrierewelt k, int a, int b, double traut, double mag) { k.Beide(a, b, traut, mag); Innen.Setze(Innen.Rufe(k.Beziehungen, "FindePaar", a, b)!, "Stufe", Freundschaft.Freund); }
    /// <summary>Eine Welt, in der auch die anderen wirklich planen.</summary>
    private static (Karrierewelt K, int Ich, int Mann) Echt(double traut = 75) { var k = Weltprobe.Neu(80, 3, WeiterspielenTests.MitFragen, true); int ich = k.Spieler; WeiterspielenTests.Laufe(k, 3); int mann = k.Bestand.Lebende.First(p => p.Nummer != ich && p.Art == Personenart.Kletterer && k.Leute.KannKlettern(p.Nummer) && k.Bestand.Alter(p.Nummer) is > 20 and < 45).Nummer; k.Mit(mann); for (int i = 0; i < 10; i++) foreach (int w in new[] { ich, mann }) k.Bestand[w].Kletterer.Koennen[i] = 7; Befreunde(k, ich, mann, traut, 80); Ohne(k); return (k, ich, mann); }
    private static Fahrt? Verabredet(Karrierewelt k, int ich, int mit) => k.Fahrten.Von(ich).FirstOrDefault(f => f.Leute.Contains(mit) && f.Leute.Count == 2);

    [Pruefung]
    public static void Jemand_schiebt_einem_die_Schuld_zu()       // P240
    {
        double[] mag = new double[3]; bool[] raus = new bool[3]; for (int w = 0; w < 3; w++) { var (k, ich, _, mann) = Freunde(); k.Sag("beziehungen/schuld", w, mann, 0, "widerspricht,schweigt,macht_oeffentlich|"); mag[w] = Mag(k, mann, ich) + Traut(k, mann, ich) + Mag(k, ich, mann); raus[w] = k.Offen("beziehungen/entschuldigen") is not null; } Ist.Gleich(3, mag.Distinct().Count() == 3 || mag.Distinct().Count() == 2 && raus.Distinct().Count() == 2 ? 3 : 0, $"drei Wege: {string.Join(", ", mag)}");
    }

    [Pruefung]
    public static void Man_trifft_jemanden_wieder()       // P87
    {
        var (k, ich, frau, mann) = FamilieFundeTests.Welt(); int fremd = k.Fremde(4).First(w => w != mann && w != frau); foreach (int w in new[] { ich, fremd }) for (int i = 0; i < 10; i++) k.Bestand[w].Kletterer.Koennen[i] = 7; k.Geld.Bekomme(ich, 9000, Einnahme.Sonstiges); k.Geld.Bekomme(fremd, 9000, Einnahme.Sonstiges); void Abend() => Innen.Tue(k, k.Beziehungen, "TrifftWieder", ich, fremd, Kennenlernort.Huette);
        k.Beziehungen.LerntKennen(ich, fremd, Kennenlernort.Huette); Abend(); Ist.Gleich("huette", k.Offen("beziehungen/wiedergetroffen")?.Text.Werte["wo"], "auf der Hütte"); k.Antworte("beziehungen/wiedergetroffen", "zusammen_los"); if (k.Offen("beziehungen/tour_zu_zweit") is not null) k.Antworte("beziehungen/tour_zu_zweit", "abgemacht"); var f = Verabredet(k, ich, fremd); Ist.Wahr(f is not null || Steht(k, "kein_termin"), "ausgemacht oder kein Termin"); Ist.Gleich(f is not null, Steht(k, "tour_ausgemacht"), "steht da"); Ist.Wahr(f is not null, "sie gehen zusammen");
        for (int i = 0; i < 40; i++) { k.Weiter(1); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); } Abend(); Ist.Wahr(k.Offen("beziehungen/wiedergetroffen") is null, "je Person nur einmal");
        // Auch wer nie mit ihm loszog, fragt kein zweites Mal
        { var (k2, a, _, m) = FamilieFundeTests.Welt(); int b = k2.Fremde(4).First(w => w != m && k2.Leute.KannKlettern(w)); k2.Beziehungen.LerntKennen(a, b, Kennenlernort.Huette); Innen.Tue(k2, k2.Beziehungen, "TrifftWieder", a, b, Kennenlernort.Huette); k2.Antworte("beziehungen/wiedergetroffen", "ein_andermal"); Innen.Setze(k2.Beziehungen, "_wiederAb", 0); Innen.Tue(k2, k2.Beziehungen, "TrifftWieder", a, b, Kennenlernort.Huette); Ist.Wahr(k2.Offen("beziehungen/wiedergetroffen") is null, "derselbe fragt nur einmal"); }
    }

    [Pruefung]
    public static void Ein_Freund_trennt_sich()       // P196
    {
        for (int w = 0; w < 3; w++) { var (k, ich, _, mann) = Freunde(); double s = Mag(k, mann, ich); k.Sag("beziehungen/freund_getrennt", w, mann, 0, "anrufen,mit_ihm_los,nichts_tun|"); if (k.Offen("beziehungen/tour_zu_zweit") is not null) k.Antworte("beziehungen/tour_zu_zweit", "abgemacht"); Ist.Gleich(w < 2, Mag(k, mann, ich) > s, "wer sich meldet"); Ist.Gleich(w == 1, Verabredet(k, ich, mann) is not null || Steht(k, "kein_termin"), "wer mit ihm losgeht"); }
        // Beide sind Freunde
        for (int w = 0; w < 3; w++) { var (k, ich, frau, mann) = Freunde(); double m = Mag(k, mann, ich), f = Mag(k, frau, ich); k.Sag("beziehungen/paar_getrennt", w, mann, frau, "zu_ihm,zu_ihr,raushalten|"); Ist.Wahr(Math.Sign(Mag(k, mann, ich) - m) == (w == 0 ? 1 : w == 1 ? -1 : 0) && Math.Sign(Mag(k, frau, ich) - f) == (w == 1 ? 1 : w == 0 ? -1 : 0), "einer freut sich, der andere nicht: " + w); }
        // Und so kommt die Frage zustande
        { var (k, ich, frau, mann) = Freunde(); k.Paar(mann, frau); foreach (int w in new[] { frau, mann }) { Befreunde(k, ich, w, 75, 80); Innen.Setze(k.Leben(w), "Stand", Familienstand.Verheiratet); } k.Trenne(mann); Ist.Gleich("paar_getrennt", k.Fragen.Offen.Select(q => q.Art.Split('/')[1]).FirstOrDefault(a => a.EndsWith("getrennt")), "mit beiden befreundet"); }
    }

    [Pruefung]
    public static void Der_Traum_eines_Freundes()       // P280
    {
        foreach (var (wahl, weiter, traut, text) in new[] { ("mut_machen", 1, 75, "bleibt_dran"), ("mut_machen", 0, 75, "sucht_neuen_traum"), ("abraten", 1, 75, "laesst_den_traum"), ("abraten", 1, 40, "hoert_nicht"), ("raushalten", 1, 75, "") })
        {
            var (k, ich, mann) = Echt(traut); k.Verteiler.Schritt(() => k.Planung.SetzeTraum(mann, new Vorsatz(14, Eiger))); var l = new[] { "mut_machen", "abraten", "raushalten" }; k.Sag("beziehungen/traum_weg", Array.IndexOf(l, wahl), mann, weiter, string.Join(',', l) + "|14;" + Eiger); Ist.Wahr(text.Length == 0 || Steht(k, text), $"{wahl}, Vertrauen {traut}: {text}"); if (weiter == 1) Ist.Gleich(text == "laesst_den_traum", k.Planung.Lebenstraum(mann)?.Berg != Eiger, "ob er den Traum noch hat");
        }
    }

    [Pruefung]
    public static void Besser_oder_schlechter_als_gedacht()       // P305
    {
        // Nur bei Stolzen und Bescheidenen liegt man manchmal ganz daneben. Wer in der Spanne liegt, über den steht nichts da
        foreach (var (zug, text) in new[] { ("HUMBLE", "besser_als_gedacht"), ("PROUD", "schlechter_als_gedacht") })
        {
            int drin = 0, daneben = 0; var (k, ich, _, _) = FamilieFundeTests.Welt(); foreach (int w in k.Bestand.Lebende.Where(p => p.Nummer != ich && p.Art == Personenart.Kletterer).Select(p => p.Nummer).Take(120).ToArray())
            {
                if (k.Beziehungen.Kennt(ich, w)) continue; k.Mit(w, zug); k.Bestand[w].Kletterer.Koennen[(int)Faehigkeit.Fels] = 6; k.Beziehungen.LerntKennen(ich, w, Kennenlernort.Huette); var x = k.Beziehungen.Schaetzt(ich, w, Faehigkeit.Fels); bool aussen = x.Von > 6 || x.Bis < 6; int n = k.Beziehungen.Tagebuch.Count(t => t.Wer == w);
                k.Verteiler.Melde(new AmBergGelernt(w, new[] { new Kern.Karriere.Fern.Lernstoff(Faehigkeit.Fels, 1, 5) })); Innen.Tue(k, k.Beziehungen, "MerktWieGutErIst", w); var neu = k.Beziehungen.Tagebuch.Where(t => t.Wer == w).Skip(n).ToArray(); Ist.Gleich(aussen, neu.Length == 1, $"zwischen {x.Von} und {x.Bis}, in Wirklichkeit 6"); if (aussen) { daneben++; Ist.Wahr(neu[0].Text.Schluessel.EndsWith(text) && neu[0].Text.Werte["worin"] == "fels", text); } else drin++;
            }
            Ist.Wahr(drin > 0 && daneben > 0, $"{zug}: {drin} wie gedacht, {daneben} nicht");
        }
    }

    [Pruefung]
    public static void Ein_Platz_fuer_den_eigenen_Schuetzling()       // P273
    {
        var (k, ich, frau, mann) = Freunde(); double s = Mag(k, mann, ich); k.Sag("beziehungen/vorschlagen", 1, mann, 0, "schlaegt_vor,schlaegt_nicht_vor|"); Ist.Gleich(s, Mag(k, mann, ich), "nichts gesagt"); k.Sag("beziehungen/vorschlagen", 0, mann, 0, "schlaegt_vor,schlaegt_nicht_vor|"); Ist.Wahr(Steht(k, "vorschlag_nein"), "ohne passende Fahrt wird nichts daraus");
        // Dem Schützling fehlt Geld: ganz, gar nicht oder halb
        for (int w = 0; w < 3; w++) { (k, ich, frau, mann) = Freunde(); int konto = k.Geld.Konto(ich); k.Sag("beziehungen/mentor_zahlt", w, mann, 400); Ist.Gleich(w == 0 ? 400 : w == 1 ? 0 : 200, konto - k.Geld.Konto(ich), "bezahlt, Antwort " + w); }
    }

    [Pruefung]
    public static void Was_man_von_Freunden_hoert()       // P268, P270, P272
    {
        var (k, ich, frau, mann) = Freunde(); k.Verteiler.Schritt(() => { k.Geld.WechsleBeruf(mann, Kern.Karriere.Geld.Berufe.Profi); k.Verteiler.Melde(new Umgezogen(frau, "München", "Innsbruck")); k.Verteiler.Melde(new WohnungGewechselt(mann, Wohnung.Camping, Wohnung.Klein, false, false)); k.Verteiler.Melde(new WohnungGewechselt(frau, Wohnung.Klein, Wohnung.Camping, false, false)); }); k.Verteiler.Melde(new BerufGewechselt(mann, "TEACHER", Kern.Karriere.Geld.Berufe.Profi)); foreach (string t in new[] { "bekannte_umgezogen", "bekannte_aus_zelt_arbeit", "bekannte_zelt", "bekannte_profi" }) Ist.Wahr(Steht(k, t), t);
        int fremd = k.Fremde(4).First(w => w != mann && w != frau); int n = k.Beziehungen.Tagebuch.Count; k.Verteiler.Melde(new Umgezogen(fremd, "München", "Innsbruck")); Ist.Gleich(n, k.Beziehungen.Tagebuch.Count, "von Fremden hört er nichts: " + k.Beziehungen.Tagebuch.Last().Text.Schluessel); var f = Plane(k, mann, new[] { mann, frau }); k.Verteiler.Melde(new GeldFehlt(mann, f, 700)); var z = k.Beziehungen.Tagebuch.Last(); Ist.Wahr(z.Text.Schluessel.EndsWith("bekannte_geld_fehlt") && z.Text.Werte["betrag"] == "700" && z.Text.Werte["ziel"] == "Nanga Parbat", "wie viel und wofür");
    }

    // ---- Der eigene Traum (P216, P248, P269) ----

    [Pruefung]
    public static void Will_man_den_Traum_noch()
    {
        foreach (var (grund, sicherer) in new[] { ("gescheitert", false), ("unglueck", true), ("schaden", true) }) for (int wahl = 0; wahl < 3; wahl++)
        {
            var (k, ich, _) = Echt(); k.Verteiler.Schritt(() => k.Planung.SetzeTraum(ich, new Vorsatz(14, Eiger))); Ohne(k); Innen.Tue(k, k.Planung, "FragtSich", ich, grund); var f = k.Offen("planung/noch")!; Ist.Wahr(f.Text.Schluessel.EndsWith("frage_noch_" + grund), "warum er fragt"); Ist.Wahr(f.Antworten[1].Schluessel.EndsWith(sicherer ? "noch_sicherer" : "noch_neu"), "was er suchen kann"); k.Fragen.Beantworte(f.Nr, wahl);
            Ist.Gleich(wahl == 0, k.Planung.Lebenstraum(ich) is not null, "behalten"); Ist.Gleich(wahl == 1, k.Offen("planung/traum") is not null, "nur wer sucht, wird nach einem neuen gefragt");
        }
        // Ein Kind stellt nur einen gefährlichen Traum in Frage
        { var (k, ich, _) = Echt(); k.Verteiler.Schritt(() => k.Planung.SetzeTraum(ich, new Vorsatz(4, Beziehungsprobe.Everest))); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); bool Fragt(byte kann) { for (int i = 0; i < 10; i++) k.Bestand[ich].Kletterer.Koennen[i] = kann; Innen.Tue(k, k.Planung, "FragtSich", ich, "kind"); bool da = k.Offen("planung/noch") is not null; if (k.Offen("planung/noch") is { } q) { Ist.Gleich(1, q.Vorschlag, "die Figur würde etwas Ungefährlicheres suchen"); k.Fragen.Beantworte(q.Nr, 0); } return da; } bool gut = Fragt(10), schwach = Fragt(1); Ist.Wahr(schwach && !gut, $"wer es kann, fragt sich nichts: {gut}, {schwach}"); }
    }

    // ---- Die Liste ----

    [Pruefung]
    public static void Jedes_Ereignis_in_der_Liste_hat_Texte_Antworten_und_Werte()
    {
        var k = Weltprobe.Neu(40, 1); var l = Ereignisverzeichnis.Von(k.Regeln.Daten); var fehlt = new List<string>(); Ist.Wahr(l.Alle.Count > 140 && l.Alle.Select(e => e.Kennung).Distinct().Count() == l.Alle.Count, "eigene Kennungen: " + l.Alle.Count); string[] wege = { "frage", "tagebuch", "post", "zeitung", "rueckblick", "halt" };
        foreach (var e in l.Alle)
        {
            if (e.Wege.Count == 0 || e.Wege.Any(w => !wege.Contains(w))) fehlt.Add(e.Kennung + " Weg"); if (e.Wege.Contains("frage") && e.Antworten.Count < 2) fehlt.Add(e.Kennung + " Antworten"); if (e.Texte.Count == 0) fehlt.Add(e.Kennung + " Texte");
            foreach (string t in e.Texte) { string satz = k.Kern.Texte.Hole(TextRef.Von(t)); if (satz == t || satz == "[" + t + "]" || satz.Length == 0) fehlt.Add(t + " fehlt"); foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(satz, @"\{(\w+)")) if (!e.Werte.Contains(m.Groups[1].Value)) fehlt.Add(t + " braucht " + m.Groups[1].Value); if (l.Alle.Count(x => x.Texte.Contains(t)) > 1 && e.Bedingungen.Count == 0) fehlt.Add(t + " gehört zu zweien ohne Bedingung"); }
            if (e.Bedingungen.TryGetValue("naehe", out var n) && n.Except(new[] { "partner", "rivale", "mentor", "schuetzling", "familie", "bester", "eng", "freund", "bekannt", "fremd" }).Any()) fehlt.Add(e.Kennung + " naehe");
        }
        Ist.Wahr(fehlt.Count == 0, string.Join(" / ", fehlt.Take(40))); Ist.Gleich("zuhause.mentor_empfiehlt", l.Zu(TextRef.Von("karriere_beziehungen.frage_platz_angebot", ("dabei", 1)))?.Kennung, "der Mentor fährt mit"); Ist.Gleich("zuhause.mentor_empfiehlt_von_zuhause", l.Zu(TextRef.Von("karriere_beziehungen.frage_platz_angebot", ("dabei", 0)))?.Kennung, "der Mentor bleibt daheim"); Ist.Wahr(l.Zu(TextRef.Von("karriere_geld.beruf_teacher")) is null, "ein Beruf ist kein Ereignis");
    }

    /// <summary>Zu jeder Frage und jeder Zeile, die in einem Jahr kommt, gibt es ein Ereignis, und seine Werte stehen in der Liste.</summary>
    [Pruefung]
    public static void Was_in_einer_Karriere_kommt_steht_in_der_Liste()
    {
        var k = Weltprobe.Neu(80, 5, WeiterspielenTests.MitFragen, true); var m = new Mitschrift(); m.Horche(k); var z = new Random(5); while (k.Heute < new DateOnly(1964, 3, 1) && k.SpielerLebt) { var v = k.Weiter(1); m.Schau(v.Halte); foreach (var f in k.Fragen.Offen.ToArray()) if (k.SpielerLebt && k.Fragen.Finde(f.Nr) is not null) m.Beantworte(f, z); if (k.SpielerLebt && z.Next(6) == 0) Ereignisprobe.Druecke(k, z); m.Schau(); }
        var l = Ereignisverzeichnis.Von(k.Regeln.Daten); var fehlt = new List<string>(); foreach (var (t, e) in m.Alles) { if (t.StartsWith("karriere_expeditionen.", StringComparison.Ordinal)) continue;      // steht in der Liste unter fehlt_noch: P1 bis P229 abseits des Bergs
            var da = l.Alle.Where(x => x.Texte.Contains(t)).ToArray(); if (da.Length == 0) { fehlt.Add(t); continue; } foreach (string w in e.Werte) if (!da.Any(x => x.Werte.Contains(w))) fehlt.Add(t + " " + w); if (!da.Any(x => x.Wege.Contains(e.Weg))) fehlt.Add(t + " kommt als " + e.Weg); } Console.WriteLine($"  {m.Alles.Count} Texte, {m.Alles.Values.Sum(e => e.Zahl)} mal"); Ist.Wahr(fehlt.Count == 0, string.Join(" / ", fehlt.Take(40)));
    }
}
