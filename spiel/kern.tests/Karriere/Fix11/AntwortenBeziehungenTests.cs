using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere.Beziehungen;

namespace MountainMaster.Tests.Karriere.Fix11;

/// <summary>Zu jeder Antwort auf eine Frage aus den Beziehungen und zu jeder Geldbuchung dort eine Prüfung, die die Wirkung nachsieht (RED4-C F19).</summary>
public static class AntwortenBeziehungenTests
{
    private const string Nanga = "OBJ_HIMALAYA_OUTSIDE_NEPAL_WESTERN_HIMALAYA_NANGA_PARBAT", Eiger = Beziehungsprobe.Eiger, Everest = Beziehungsprobe.Everest;
    /// <summary>Stellt genau diese Frage und gibt genau diese Antwort.</summary>
    internal static void Sag(this Karrierewelt k, string art, int wahl, int von = 0, long zahl = 0, string angabe = "") { var l = Enumerable.Repeat(TextRef.Von("karriere_beziehungen.antwort_offen_niemand"), 6).ToArray(); long nr = 0; k.Verteiler.Schritt(() => nr = k.Fragen.Stelle(art, TextRef.Von("karriere_beziehungen.frage_offen"), l, 0, 0, k.Heute.AddDays(30), von, zahl, angabe).Nr); k.Fragen.Beantworte(nr, wahl); }
    private static object Z(Karrierewelt k) => Innen.Feld<object>(k.Beziehungen, "Z");
    private static int Zahl(Karrierewelt k, string feld) => Innen.Feld<int>(Z(k), feld);
    private static double Mag(Karrierewelt k, int wer, int zu) => k.Beziehungen.Sympathie(wer, zu);
    /// <summary>Der Spieler mit einer Partnerin, die nicht klettert.</summary>
    private static (Karrierewelt K, int Ich, int Sie, int Mann) Zweisam(params string[] zuege) { var (k, ich, frau, mann) = FamilieFundeTests.Welt(); k.Paar(ich, frau); k.Bestand.Wechsle(frau, Personenart.Angehoeriger); for (int i = 0; i < 10; i++) k.Bestand[frau].Kletterer.Koennen[i] = 1; k.Mit(frau, zuege.Append("NO_CLIMBING").ToArray()); k.Weiter(1); k.Setze(frau, ich, 70, 75); return (k, ich, frau, mann); }
    private static Fahrt Plane(Karrierewelt k, int leiter, int[] leute, string ziel = Nanga, int ab = 40, int tage = 40, Fahrtart art = Fahrtart.Expedition) => k.Fahrten.Plane(new Fahrtplan("pruefung", art, ziel, "", leiter, leute, k.Heute.AddDays(ab), tage)).Fahrt ?? throw new PruefungFehlt("die Fahrt ging nicht");
    private static bool Steht(Karrierewelt k, string text) => k.Beziehungen.Tagebuch.Any(z => z.Text.Schluessel == "karriere_beziehungen." + text);

    // ---- Kennenlernen ----

    [Pruefung]
    public static void Kennenlernen_und_ein_Paar_werden()
    {
        foreach (var offen in Enum.GetValues<Offen>()) { var (k0, _, _, _) = FamilieFundeTests.Welt(); k0.Sag("beziehungen/offen", (int)offen); Ist.Gleich(offen, k0.Beziehungen.OffenFuer, "wofür er offen ist"); }
        foreach (string art in new[] { "beziehungen/wiedersehen", "beziehungen/will_treffen" }) foreach (int wahl in new[] { 0, 1 }) { var (k, _, frau, _) = FamilieFundeTests.Welt(); k.Sag(art, wahl, frau); Ist.Gleich(wahl == 0 ? frau : 0, Zahl(k, "Schwarm"), $"{art}, Antwort {wahl}"); }
        foreach (int wahl in new[] { 0, 1 }) { var (k, ich, frau, _) = FamilieFundeTests.Welt(); k.Sag("beziehungen/wiedersehen", 0, frau); k.Sag("beziehungen/paar", wahl, frau); Ist.Gleich(wahl == 0 ? frau : 0, k.Beziehungen.PartnerNummer(ich), $"ein Paar, Antwort {wahl}"); Ist.Gleich(wahl == 0 ? ich : 0, k.Beziehungen.PartnerNummer(frau), "sie auch"); Ist.Gleich(0, Zahl(k, "Schwarm"), "nicht mehr am Kennenlernen"); }
    }

    [Pruefung]
    public static void Was_machst_du_da_oben()       // P307
    {
        double Danach(int wahl, out int ruhig, out bool luege) { var (k, ich, frau, _) = FamilieFundeTests.Welt(); k.Sag("beziehungen/wiedersehen", 0, frau); k.Setze(frau, ich, 60, 60); var t = Innen.Feld<List<(int Tag, int Stufe, int Schwere)>>(Z(k), "Touren"); for (int i = 0; i < 3; i++) t.Add((k.Heute.DayNumber, 4, 5)); k.Sag("beziehungen/was_machst_du", wahl, frau); ruhig = Zahl(k, "Ruhig"); luege = Innen.Feld<System.Collections.IDictionary>(Z(k), "Gesagt").Contains(0); return Mag(k, frau, ich); }
        double wahr = Danach(0, out int r0, out bool l0), halb = Danach(1, out int r1, out bool l1), nichts = Danach(2, out int r2, out bool l2); Console.WriteLine($"  Sympathie nach der Wahrheit {wahr}, heruntergespielt {halb}, ausgewichen {nichts}"); Ist.Wahr(wahr < halb && halb < nichts && nichts == 60, "je schlimmer es klingt, desto mehr kostet es"); Ist.Wahr(r0 == 4 && r1 == 3 && r2 == 1, "nur das weiß sie dann"); Ist.Wahr(!l0 && l1 && !l2, "heruntergespielt kann auffliegen");
    }

    // ---- Zusammenleben ----

    [Pruefung]
    public static void Antrag_Kinderwunsch_und_Zusammenziehen()       // P259 bis P263
    {
        foreach (int wahl in new[] { 0, 1 })
        {
            var (k, ich, sie, _) = Zweisam(); k.Sag("beziehungen/antrag", wahl, sie, 0, "heiraten_ja,heiraten_nein,heiraten_spaeter|"); Ist.Gleich(wahl == 0 ? Familienstand.Verheiratet : Familienstand.Zusammen, k.Beziehungen.Stand(ich), $"Antrag, Antwort {wahl}"); Ist.Gleich(k.Beziehungen.Stand(ich), k.Beziehungen.Stand(sie), "bei ihr genauso");
            k.Sag("beziehungen/kinderwunsch", wahl, sie); Ist.Gleich(wahl == 0, Innen.Feld<bool>(Z(k), "Kinderwunsch"), $"Kinderwunsch, Antwort {wahl}");
        }
        foreach (int wahl in new[] { 0, 1 })
        {
            var (k, ich, sie, _) = Zweisam("INDEPENDENT", "ADVENTUROUS"); foreach (int w in new[] { ich, sie }) Innen.Setze(k.Leben(w), "WohntMit", false); Innen.Setze(k.Leben(ich), "Seit", k.Heute.DayNumber - 800); Innen.Setze(Z(k), "WohntSeit", 0); k.Setze(sie, ich, 80, 95); if (!(bool)Innen.Rufe(k.Beziehungen, "KopfReicht", sie)!) k.Beziehungen.Frage(Privatfrage.Heiraten); Ist.Gleich(false, k.Beziehungen.Partner!.WohntMit, "jeder für sich"); k.Sag("beziehungen/zusammenziehen", wahl, sie); Ist.Gleich(wahl == 0, k.Beziehungen.Partner!.WohntMit, $"zusammenziehen, Antwort {wahl}");
        }
    }

    [Pruefung]
    public static void Die_Aussprache_hat_drei_Ausgaenge()       // P265
    {
        var (k, ich, sie, mann) = Zweisam(); k.Setze(sie, ich, 60, 40); k.Sag("beziehungen/aussprache", 0, sie); double nach = Mag(k, sie, ich); Ist.Wahr(nach > 40, "die Entschuldigung hilft"); k.Setze(sie, ich, 60, 40); k.Sag("beziehungen/aussprache", 0, sie); Ist.Gleich(40.0, Mag(k, sie, ich), "aber nur einmal");
        (k, ich, sie, mann) = Zweisam(); k.Setze(sie, ich, 60, 60); k.Sag("beziehungen/aussprache", 2, sie); Ist.Gleich(60.0, Mag(k, sie, ich), "nichts ändern ändert nichts"); Ist.Gleich(0, Zahl(k, "ZuhauseBis"), "nichts versprochen");
        // Versprochen und doch gefahren: ein gebrochenes Wort
        k.Sag("beziehungen/aussprache", 1, sie); Ist.Gleich(k.Heute.AddMonths(6).DayNumber, Zahl(k, "ZuhauseBis"), "ein halbes Jahr zuhause"); double v = k.Beziehungen.Vertrauen(sie, ich); var f = Plane(k, ich, new[] { ich, mann }, Eiger, 5, 9, Fahrtart.Tour); k.Geld.Bekomme(mann, 50000, Einnahme.Sonstiges); k.Bis("nie", 7); Ist.Wahr(f.Laeuft, "er fährt"); Ist.Wahr(k.Beziehungen.Vertrauen(sie, ich) < v && Steht(k, "doch_gefahren"), "sie nimmt es ihm übel");
        // Versprochen und gehalten
        (k, ich, sie, _) = Zweisam(); k.Sag("beziehungen/aussprache", 1, sie); v = k.Beziehungen.Vertrauen(sie, ich); k.Bis("nie", 190); Ist.Wahr(k.Beziehungen.Vertrauen(sie, ich) > v, "gehalten zählt auch");
    }

    // ---- Der Partner und die Tour ----

    [Pruefung]
    public static void Wie_gefaehrlich_es_ist_sagt_man_nur_einmal()       // P257
    {
        double Danach(int wahl, out Karrierewelt k, out int ich, out int sie, out Fahrt f) { (k, ich, sie, _) = Zweisam(); Innen.Setze(Z(k), "Ruhig", 1); f = Plane(k, ich, new[] { ich }); var q = k.Offen("beziehungen/gefahr") ?? throw new PruefungFehlt("sie fragt nicht"); double vor = Mag(k, sie, ich); k.Fragen.Beantworte(q.Nr, wahl); return vor - Mag(k, sie, ich); }
        double wahr = Danach(0, out var k0, out int ich0, out int sie0, out var f0), halb = Danach(1, out _, out _, out _, out _), nichts = Danach(2, out _, out _, out _, out _); Console.WriteLine($"  Wahrheit kostet {wahr}, heruntergespielt {halb}, geschwiegen {nichts}"); Ist.Wahr(wahr > 0 && halb > 0 && halb <= wahr && nichts == 0, "was es kostet");
        k0.Fahrten.SageAb(f0, Platzgrund.Abgesagt); double vorher = Mag(k0, sie0, ich0); Plane(k0, ich0, new[] { ich0 }, ab: 60); Ist.Wahr(k0.Offen("beziehungen/gefahr") is null, "dieselbe Gefahr ist schon besprochen"); Ist.Gleich(vorher, Mag(k0, sie0, ich0), "und kostet nicht noch einmal");
    }

    [Pruefung]
    public static void Kann_ich_mitkommen()       // P256
    {
        var (k, ich, sie, _) = Zweisam("ADVENTUROUS"); int vor = k.Geld.Konto(ich); double mag = Mag(k, sie, ich); var f = Plane(k, ich, new[] { ich }); var q = k.Offen("beziehungen/mitkommen"); Ist.Wahr(q is not null, "sie fragt"); int jetzt = k.Geld.Konto(ich); k.Fragen.Beantworte(q!.Nr, 0); Ist.Wahr(jetzt - k.Geld.Konto(ich) > 100, $"der Platz im Basislager kostet {jetzt - k.Geld.Konto(ich)}"); Ist.Wahr(Mag(k, sie, ich) > mag, "sie freut sich"); Ist.Wahr(k.Offen("beziehungen/gefahr") is null || !f.Leute.Contains(sie), "sie klettert nicht mit");
        // Eine andere Reise versprochen: gemacht und nicht gemacht
        foreach (bool macht in new[] { true, false })
        {
            (k, ich, sie, _) = Zweisam("ADVENTUROUS"); f = Plane(k, ich, new[] { ich }, ab: 200); k.Fragen.Beantworte(k.Offen("beziehungen/mitkommen")!.Nr, 1); Ist.Gleich(f.Rueckkehr.AddMonths(12).DayNumber, Zahl(k, "ReiseBis"), "ein Jahr nach der Tour"); k.Fahrten.SageAb(f, Platzgrund.Abgesagt); double v = k.Beziehungen.Vertrauen(sie, ich);
            if (macht) { k.Mit(sie); bool geht = false; for (int i = 5; i < 200 && !geht; i += 7) geht = k.Beziehungen.FahrtZusammenWeg(k.Heute.AddDays(i), 14, false); Ist.Wahr(geht, "sie fahren zusammen weg"); while (Zahl(k, "UrlaubBis") > 0) k.Bis("nie", 1); Ist.Gleich(0, Zahl(k, "ReiseBis"), "eingelöst"); Ist.Wahr(k.Beziehungen.Vertrauen(sie, ich) > v, "Wort gehalten"); }
            else { int bis = Zahl(k, "ReiseBis"); k.Setze(sie, ich, 90, 95); k.Verteiler.Schritt(() => { }); while (k.Heute.DayNumber <= bis && !Steht(k, "reise_vergessen")) { k.Setze(sie, ich, 90, 95); k.Bis("nie", 30); } Ist.Wahr(Steht(k, "reise_vergessen"), "sie hat es nicht vergessen"); Ist.Wahr(k.Beziehungen.Vertrauen(sie, ich) < 90, "Wort gebrochen"); }
        }
        (k, ich, sie, _) = Zweisam("ADVENTUROUS"); Plane(k, ich, new[] { ich }); mag = Mag(k, sie, ich); k.Fragen.Beantworte(k.Offen("beziehungen/mitkommen")!.Nr, 2); Ist.Wahr(Mag(k, sie, ich) < mag, "ein Nein ärgert sie");
        // Mit Kindern fragt sie nicht, denn niemand kann auf sie aufpassen
        (k, ich, sie, _) = Zweisam("ADVENTUROUS"); k.Kind(sie); Innen.Setze(k.Leben(sie), "Pause", 0); Plane(k, ich, new[] { ich }); Ist.Wahr(k.Offen("beziehungen/mitkommen") is null, "mit Kindern fragt sie nicht");
    }

    [Pruefung]
    public static void Der_Partner_des_Leiters_bleibt_mit_einem_kleinen_Kind_daheim()       // P256
    {
        int Mit(int alter) { var (k, _) = Beziehungsprobe.Welt(); int l = k.Fremde(1, x => !x.Frau && x.Alter(k.Heute) > 30)[0]; k.Allein(l); var leben = k.Leben(l); Innen.Setze(leben, "Stand", Familienstand.Verheiratet); Innen.Setze(leben, "PartnerFrau", true); Innen.Feld<List<int>>(leben, "Kinder").Add(k.Heute.AddYears(-alter).DayNumber); for (int i = 0; i < 800 && k.Beziehungen.PartnerNummer(l) == 0; i++) { var f = Plane(k, l, new[] { l }, Everest, 1, 30); Innen.Tue(k, k.Beziehungen, "BringtPartnerMit", f); k.Fahrten.SageAb(f, Platzgrund.Abgesagt); } return k.Beziehungen.PartnerNummer(l); }
        Ist.Gleich(0, Mit(3), "mit einem Dreijährigen bleibt sie zuhause"); Ist.Wahr(Mit(9) != 0, "mit einem Neunjährigen kommt sie irgendwann mit");
    }

    [Pruefung]
    public static void Kinder_zaehlen_dort_wo_sie_leben()       // P197, P202, P272
    {
        // Schon getrennt in die Welt gekommen: beim Vater zählen sie nicht als da, bei der Mutter schon
        var (k, _) = Beziehungsprobe.Welt(1000, 5); int vaeter = 0, muetter = 0, zusammen = 0; foreach (var p in k.Bestand.Lebende) { if (k.Beziehungen.KinderVon(p.Nummer).Count(t => t > k.Heute.AddYears(-18)) is not > 0 and var n) continue; var l = k.Leben(p.Nummer); if (k.Beziehungen.Stand(p.Nummer) != Familienstand.Getrennt) { zusammen++; continue; } if (p.Kletterer.Frau) { muetter++; Ist.Gleich(k.Beziehungen.KinderVon(p.Nummer).Count(t => t > k.Heute.AddYears(-18)), k.Beziehungen.Kinder(p.Nummer), "bei der Mutter"); } else { vaeter++; Ist.Gleich(0, k.Beziehungen.Kinder(p.Nummer), $"{p.Name} ist getrennt, die Kinder leben nicht bei ihm"); } }
        Console.WriteLine($"  getrennt mit kleinen Kindern: {vaeter} Väter, {muetter} Mütter, zusammen {zusammen}"); Ist.Wahr(vaeter > 0 && zusammen > 0, "es gibt solche");
        // Ein Kletterpaar von 1963 hat seine Kinder zusammen, und jedes zählt nur einmal
        var paare = k.Bestand.Lebende.Where(p => k.Beziehungen.PartnerNummer(p.Nummer) > p.Nummer).Select(p => (A: p.Nummer, B: k.Beziehungen.PartnerNummer(p.Nummer))).ToArray(); int mitKind = 0;
        foreach (var (a, b) in paare) { Ist.Wahr(k.Beziehungen.KinderVon(a).SequenceEqual(k.Beziehungen.KinderVon(b)), "dieselben Kinder"); if (k.Beziehungen.KinderVon(a).Count == 0) continue; mitKind++; Ist.Wahr(Gemerkt(k, a) == 0 || Gemerkt(k, b) == 0, "nur bei einem von beiden gemerkt"); }
        var (m, _) = Beziehungsprobe.Welt(); int frau = m.Fremde(1, x => x.Frau && x.Alter(m.Heute) > 21)[0], mann = m.Fremde(1, x => !x.Frau && x.Alter(m.Heute) > 30)[0]; m.Allein(frau, mann); Innen.Feld<List<int>>(m.Leben(frau), "Kinder").Add(m.Heute.AddYears(-1).DayNumber); Innen.Rufe(m.Beziehungen, "Verheiratet1963", frau, mann); Ist.Wahr(m.Beziehungen.Kinder(frau) == 1 && m.Beziehungen.Kinder(mann) == 1, "das Kind gehört beiden"); Console.WriteLine($"  {paare.Length} Kletterpaare 1963, {mitKind} mit Kindern");
        int vorher = Gemerkt(m, frau, mann); Innen.Rufe(m.Beziehungen, "MeldeKinder", frau); Innen.Rufe(m.Beziehungen, "MeldeKinder", mann); Ist.Gleich(vorher + 1, Gemerkt(m, frau, mann), "klettern beide, zählt das Kind einmal");
    }
    private static int Gemerkt(Karrierewelt k, params int[] eltern) => eltern.Sum(w => k.Vormerkliste.Fuer(w).Count(v => v.Art == "leute/kind"));

    // ---- Streit ----

    [Pruefung]
    public static void Entschuldigen_annehmen_und_noch_einmal_versuchen()       // P119
    {
        foreach (int wahl in new[] { 0, 1 }) { var (k, ich, _, mann) = FamilieFundeTests.Welt(); k.Setze(mann, ich, 60, 40); k.Sag("beziehungen/entschuldigen", wahl, mann); Ist.Wahr(Mag(k, mann, ich) > 40 == (wahl == 0), $"entschuldigen, Antwort {wahl}"); }
        { var (k, ich, _, mann) = FamilieFundeTests.Welt(); k.Setze(mann, ich, 20, 30); k.Sag("beziehungen/entschuldigen", 0, mann); Ist.Gleich(30.0, Mag(k, mann, ich), "er nimmt es nicht an"); Ist.Wahr(Steht(k, "nimmt_nicht_an"), "und der Spieler liest es"); }
        foreach (int wahl in new[] { 0, 1 }) { var (k, ich, _, mann) = FamilieFundeTests.Welt(); k.Setze(ich, mann, 60, 40); k.Sag("beziehungen/annehmen", wahl, mann); Ist.Wahr(Mag(k, ich, mann) > 40 == (wahl == 0), $"annehmen, Antwort {wahl}"); }
        // Was seine Figur vorschlägt: vertraut sie ihm noch, nimmt sie an
        foreach (int v in new[] { 60, 20 }) { var (k, ich, _, mann) = FamilieFundeTests.Welt(); k.Setze(ich, mann, v, 35); k.Setze(mann, ich, 50, 60); Innen.Tue(k, k.Beziehungen, "WillSichEntschuldigen", mann, ich, "1"); Ist.Gleich(v == 60 ? 0 : 1, k.Offen("beziehungen/annehmen")!.Vorschlag, $"Vorschlag bei Vertrauen {v}"); }
        // Sagt der andere Nein, versucht er es später wieder, bis zu dreimal
        { var (k, _) = Beziehungsprobe.Welt(); var l = k.Fremde(2); foreach (int w in l) k.Mit(w, "EASYGOING"); k.Setze(l[1], l[0], 20, 30); k.Setze(l[0], l[1], 50, 60); Innen.Tue(k, k.Beziehungen, "WillSichEntschuldigen", l[0], l[1], "1"); var noch = k.Vormerkliste.Fuer(l[0]).Single(x => x.Art == "beziehungen/entschuldigung"); Ist.Gleich("2", noch.Angabe, "ein zweiter Versuch"); k.Setze(l[1], l[0], 60, 30); Weltprobe.Laufe(k, noch.Tag.AddDays(1)); Ist.Wahr(Mag(k, l[1], l[0]) > 30, "beim zweiten Mal klappt es"); Innen.Tue(k, k.Beziehungen, "WillSichEntschuldigen", l[0], l[1], "3"); }
    }

    // ---- Mentor und Freunde ----

    [Pruefung]
    public static void Freund_mitbringen_Fuersprache_und_Platz()       // P73, P273
    {
        foreach (int wahl in new[] { 0, 1 })
        {
            var (k, ich, frau, mann) = FamilieFundeTests.Welt(); foreach (int w in new[] { frau, mann }) k.Geld.Bekomme(w, 100000, Einnahme.Sonstiges); var f = Plane(k, ich, new[] { ich }, Eiger, 20, 5, Fahrtart.Tour); k.Sag("beziehungen/mitbringen", wahl, frau, f.Nr, mann.ToString()); Ist.Gleich(wahl == 0, f.Leute.Contains(mann), $"mitbringen, Antwort {wahl}");
            k.Sag("beziehungen/fuersprache", wahl, mann, f.Nr, frau.ToString()); Ist.Gleich(wahl == 0, f.Leute.Contains(frau), $"Fürsprache, Antwort {wahl}");
            var g = Plane(k, mann, new[] { mann }, Eiger, 60, 5, Fahrtart.Tour); k.Sag("beziehungen/platz_angebot", wahl, frau, g.Nr); Ist.Gleich(wahl == 0, g.Leute.Contains(ich), $"der freie Platz, Antwort {wahl}");
        }
    }

    [Pruefung]
    public static void Mentor_werden_und_die_Kosten_uebernehmen()       // P273
    {
        foreach (int wahl in new[] { 0, 1 })
        {
            var (k, ich, _, mann) = FamilieFundeTests.Welt(); k.Bestand[ich].Kletterer.Geburtstag = k.Bestand[mann].Kletterer.Geburtstag.AddYears(-15); for (int i = 0; i < 10; i++) { k.Bestand[ich].Kletterer.Koennen[i] = 9; k.Bestand[mann].Kletterer.Koennen[i] = 3; } k.Sag("beziehungen/mentor_annehmen", wahl, mann); Ist.Gleich(wahl == 0, k.Beziehungen.Schuetzlinge(ich).Contains(mann), $"als Mentor, Antwort {wahl}");
            int vorIch = k.Geld.Konto(ich), vorEr = k.Geld.Konto(mann); double v = k.Beziehungen.Vertrauen(mann, ich); k.Sag("beziehungen/mentor_zahlt", wahl, mann, 700); Ist.Gleich(wahl == 0 ? 700 : 0, vorIch - k.Geld.Konto(ich), "der Mentor zahlt"); Ist.Gleich(wahl == 0 ? 700 : 0, k.Geld.Konto(mann) - vorEr, "der Schützling bekommt es"); Ist.Gleich(wahl == 0, k.Beziehungen.Vertrauen(mann, ich) > v, "und ist dankbar");
            var (q, ich2, _, mann2) = FamilieFundeTests.Welt(); q.Sag("beziehungen/mentor_angebot", wahl, mann2); Ist.Gleich(wahl == 0 ? mann2 : null, q.Beziehungen.Mentor(ich2), $"einen Mentor nehmen, Antwort {wahl}");
        }
    }

    // ---- Tricks ----

    [Pruefung]
    public static void Was_man_ueber_Berge_und_Plaene_sagt()       // P238 bis P240
    {
        for (int wahl = 0; wahl < 5; wahl++)
        {
            var (k, ich, _, mann) = FamilieFundeTests.Welt(); k.Setze(mann, ich, 50, 50); int geheim = Geheim(k); k.Sag("beziehungen/fragt_nach_berg", wahl, mann, 0, Eiger); Ist.Wahr(Mag(k, mann, ich) > 50 == (wahl == 0), $"nur wer alles erzählt, macht sich beliebt, Antwort {wahl}"); Ist.Gleich(geheim + (wahl >= 3 ? 1 : 0), Geheim(k), $"Falsches kann auffliegen, Antwort {wahl}");
        }
        for (int wahl = 0; wahl < 3; wahl++)
        {
            var (k, _, _, mann) = FamilieFundeTests.Welt(); var verraten = new List<PlanVerraten>(); k.Verteiler.Hoere<PlanVerraten>("pruefung", verraten.Add); int geheim = Geheim(k); k.Sag("beziehungen/was_vor", wahl, mann, 77, Eiger); Ist.Gleich(wahl == 0 ? 1 : 0, verraten.Count(x => x.Ziel == Eiger), $"er weiß es, Antwort {wahl}"); Ist.Gleich(geheim + (wahl == 2 ? 1 : 0), Geheim(k), $"gelogen, Antwort {wahl}");
        }
    }
    private static int Geheim(Karrierewelt k) => Innen.Feld<System.Collections.IList>(k.Beziehungen, "_geheim").Count;
    private static int Egoist(Karrierewelt k, int wer) => Innen.Feld<List<int>>(Innen.Rufe(k.Beziehungen, "RufVon", wer)!, "Egoistisch").Count;

    [Pruefung]
    public static void Bericht_zur_Rede_stellen_und_sich_wehren()       // P239, P240
    {
        for (int wahl = 0; wahl < 3; wahl++) { var (k, ich, _, mann) = FamilieFundeTests.Welt(); k.Setze(mann, ich, 60, 60); k.Sag("beziehungen/bericht", wahl, mann, 0); Ist.Gleich(wahl == 2 ? 1 : 0, Egoist(k, mann), $"nur die Schuldzuweisung schadet seinem Ruf, Antwort {wahl}"); Ist.Wahr(Mag(k, mann, ich) < 60 == (wahl == 2), "und er nimmt es übel"); }
        for (int wahl = 0; wahl < 3; wahl++)
        {
            var (k, ich, frau, mann) = FamilieFundeTests.Welt(); k.Setze(ich, mann, 60, 45); k.Setze(mann, ich, 60, 60); k.Setze(frau, ich, 80, 60); k.Setze(frau, mann, 50, 60); k.Sag("beziehungen/opfer", wahl, mann); Ist.Wahr(Mag(k, ich, mann) > 45 == (wahl == 1), $"zur Rede gestellt und versöhnt, Antwort {wahl}"); Ist.Gleich(wahl == 2 ? 1 : 0, Egoist(k, mann), $"öffentlich gemacht, Antwort {wahl}"); Ist.Wahr(Mag(k, frau, mann) < 60 == (wahl == 2) && Mag(k, mann, ich) < 60 == (wahl == 2), "die anderen glauben es, und er ist sauer");
        }
        // Zugeben, abstreiten, die Schuld weitergeben
        for (int wahl = 0; wahl < 3; wahl++)
        {
            var (k, ich, frau, mann) = FamilieFundeTests.Welt(); k.Setze(mann, ich, 80, 70); k.Setze(mann, frau, 60, 60); k.Sag("beziehungen/zur_rede", wahl, mann, 0, $"{mann}|{(int)Trick.FalschesErzaehlen}|0|1|0||{frau}|{k.Heute.DayNumber}"); Ist.Gleich(wahl == 0 ? 1 : 0, Egoist(k, ich), $"wer es zugibt, hat den Ruf, Antwort {wahl}"); Ist.Wahr(Mag(k, mann, frau) < 60 == (wahl == 2), "weitergegeben trifft es sie");
        }
    }

    [Pruefung]
    public static void Urlaub_kostet_und_tut_gut()       // P306
    {
        var (k, ich, sie, _) = Zweisam(); k.Setze(sie, ich, 60, 60); int vor = k.Geld.Konto(ich); bool geht = false; for (int i = 5; i < 200 && !geht; i += 7) geht = k.Beziehungen.FahrtZusammenWeg(k.Heute.AddDays(i), 10, false); Ist.Wahr(geht, "sie fahren"); int teuer = vor - k.Geld.Konto(ich); Ist.Wahr(teuer > 20 && k.Geld.Buchungen(ich).Any(b => b.Was == nameof(Zahlgrund.Familie) && b.Betrag == -teuer), $"das kostet {teuer}");
    }
}
