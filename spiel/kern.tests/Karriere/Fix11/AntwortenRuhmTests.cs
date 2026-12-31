using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Karriere.Ruhm;
using MountainMaster.Tests.Karriere.Ruhm;

namespace MountainMaster.Tests.Karriere.Fix11;

/// <summary>Zu jeder Antwort auf eine Frage vom Ruhm und zu jeder Geldbuchung dort eine Prüfung, die die Wirkung nachsieht (RED4-C F19).</summary>
public static class AntwortenRuhmTests
{
    private static readonly DateOnly Mai = new(1963, 5, 10);
    private static void Beruehmt(Ruhmprobe p, int wer, double ruhm, double ansehen = 0) { var n = Innen.Rufe(p.R, "Aktuell", wer)!; foreach (string f in new[] { "Ruhm", "Ruhmeswerk" }) Innen.Setze(n, f, ruhm); if (ansehen > 0) foreach (string f in new[] { "Ansehen", "Lebenswerk" }) Innen.Setze(n, f, ansehen); }
    private static object Name(Ruhmprobe p, int wer) => Innen.Rufe(p.R, "Aktuell", wer)!;
    private static void Zuege(Ruhmprobe p, int wer, params string[] zuege) => p.K.Bestand[wer].Kletterer.Eigenschaften = zuege.Select(z => p.K.Kern.Eigenschaften.Finde(z)!.Nr).ToList();
    private static int Buch(Ruhmprobe p, int wer, string was) => p.K.Geld.Buchungen(wer).Where(b => b.Was == was).Sum(b => b.Betrag);
    /// <summary>Der Spieler war mit einem anderen als Erster auf der Shishapangma und ist wieder zuhause.</summary>
    private static (Ruhmprobe P, int Ich, int Chef, Fahrt F, Karrierefrage Q) Zurueck(Rechtestufe rechte, string art, bool leitet)
    {
        var p = Ruhmprobe.Neu(spieler: true, geld: true); var k = p.K; int ich = k.Spieler; (k.Bestand[ich].Kletterer.Land, k.Bestand[ich].Kletterer.Heimat) = ("GERMAN", "München"); k.Geld.BeginneMit(ich, "TRADESPERSON", 100000); int chef = p.Leute(1)[0]; k.Geld.BeginneMit(chef, "TRADESPERSON", 100000); Zuege(p, chef, "EASYGOING"); p.VorDemEnde = f => k.Geld.SetzeRechte(f.Nr, rechte);
        var t = p.Tour(Ruhmprobe.Shisha, "", leitet ? new[] { ich, chef } : new[] { chef, ich }, Ruhmprobe.Oben(Mai, flaschen: true), Fahrtart.Tour, 30, new DateOnly(1963, 4, 20)); for (int i = 0; i < 6 && k.Offen(art) is null; i++) k.Weiter(1); return (p, ich, chef, t, k.Offen(art) ?? throw new PruefungFehlt("nicht gefragt: " + art));
    }

    [Pruefung]
    public static void Was_man_aus_der_Tour_macht()       // P293
    {
        for (int wahl = 0; wahl < 4; wahl++) { var (p, ich, _, _, q) = Zurueck(Rechtestufe.JederAlles, "ruhm/vermarkten", true); int konto = p.K.Geld.Konto(ich); p.K.Fragen.Beantworte(q.Nr, wahl); var l = p.R.Vermarktungsarbeiten(ich).Select(a => a.Was).ToArray(); Ist.Wahr(l.SequenceEqual(new[] { Vermarktung.Interviews, Vermarktung.Vortraege, Vermarktung.Buch }.Take(wahl)), $"Antwort {wahl}: {string.Join(", ", l)}"); Ist.Gleich(wahl == 3, p.K.Geld.Konto(ich) > konto, "einen Vorschuss gibt es nur fürs Buch"); }
    }

    [Pruefung]
    public static void Gegen_die_Absprache_bekommt_der_Leiter_das_Geld()       // P294
    {
        foreach (int wahl in new[] { 0, 1 })
        {
            var (p, ich, chef, f, q) = Zurueck(Rechtestufe.AllesDemLeiter, "ruhm/trotzdem", false); p.K.Fragen.Beantworte(q.Nr, wahl); var dann = p.K.Offen("ruhm/vermarkten"); Ist.Gleich(wahl == 1, dann is not null, $"trotzdem, Antwort {wahl}"); if (dann is null) continue;
            p.K.Fragen.Beantworte(dann.Nr, 1); Beruehmt(p, ich, 1000); int vorIch = p.K.Geld.Konto(ich), vorChef = p.K.Geld.Konto(chef); p.K.Verteiler.Schritt(() => Innen.Rufe(p.R, "Tut", new Tagesanteil(ich, p.K.Heute, 5, false, ""), Vermarktung.Interviews)); Ist.Gleich(0, p.R.Vermarktungsarbeiten(ich).Count, "die Interviews sind gegeben"); int gab = p.K.Geld.Konto(chef) - vorChef; Console.WriteLine($"  die Interviews brachten {gab}"); Ist.Wahr(gab > 0, "das Geld bekommt der Leiter"); Ist.Gleich(vorIch, p.K.Geld.Konto(ich), "ihm selbst bleibt nichts"); Ist.Wahr(p.O.Alle.OfType<GegenRechteVeroeffentlicht>().Any(m => m.Wer == ich && m.Leiter == chef && m.Betrag == gab), "und der Leiter ist sauer");
        }
    }

    [Pruefung]
    public static void Interviews_Vortraege_und_Lesungen_werden_bezahlt()       // P143, P254
    {
        var (p, ich, _, f, q) = Zurueck(Rechtestufe.JederAlles, "ruhm/vermarkten", true); p.K.Fragen.Beantworte(q.Nr, 2); Beruehmt(p, ich, 1000); void Tue(string was, params object?[] mit) => p.K.Verteiler.Schritt(() => Innen.Rufe(p.R, was, mit));
        Tue("Tut", new Tagesanteil(ich, p.K.Heute, 5, false, ""), Vermarktung.Interviews); Ist.Wahr(Buch(p, ich, nameof(Einnahme.Presse)) > 0, "Interviews bringen Geld"); Tue("Vortrag", ich, f.Nr); int einer = Buch(p, ich, nameof(Einnahme.Vortrag)); Ist.Wahr(einer > 0, "ein Vortrag über die Tour"); for (int i = 0; i < 9; i++) Tue("Vortrag", ich, f.Nr); int zehn = Buch(p, ich, nameof(Einnahme.Vortrag)); Ist.Wahr(zehn >= 9 * einer, $"jeder Abend wird bezahlt, {einer} und {zehn}");
        while (p.R.Vermarktungsarbeiten(ich).Count > 0) Tue("Vortrag", ich, f.Nr); zehn = Buch(p, ich, nameof(Einnahme.Vortrag)); p.K.BisZu(new DateOnly(1964, 2, 1)); foreach (var x in p.K.Fragen.Offen.ToArray()) p.K.Fragen.Beantworte(x.Nr, 0); while (p.K.Heute < new DateOnly(1964, 2, 1)) { foreach (var x in p.K.Fragen.Offen.ToArray()) p.K.Fragen.Beantworte(x.Nr, 0); p.K.Weiter(1); } Beruehmt(p, ich, 1000); zehn = Buch(p, ich, nameof(Einnahme.Vortrag)); Tue("Vortrag", ich, 0); Ist.Wahr(Buch(p, ich, nameof(Einnahme.Vortrag)) > zehn, "auch ein Vortrag nur mit seinem Namen");
        // Eine Lesung für den Verlag
        var l = Innen.Feld<System.Collections.IList>(p.R, "_lesungen"); var lese = Activator.CreateInstance(l.GetType().GetGenericArguments()[0], true)!; foreach (var (n, w) in new (string, object)[] { ("Wer", ich), ("Fahrt", f.Nr), ("Soll", 2), ("Bis", p.K.Heute.AddMonths(6)) }) if (lese.GetType().GetProperty(n, (System.Reflection.BindingFlags)52) is { } e) e.SetValue(lese, w); else Innen.Setze(lese, n, w); l.Add(lese); zehn = Buch(p, ich, nameof(Einnahme.Vortrag)); Tue("Lesung", ich, 1.0); Ist.Wahr(Buch(p, ich, nameof(Einnahme.Vortrag)) > zehn, "eine Lesung auch");
        // Unbekannt gibt es nur die Reise
        Beruehmt(p, ich, 10); zehn = Buch(p, ich, nameof(Einnahme.Vortrag)); Tue("Vortrag", ich, 0); Ist.Gleich(zehn, Buch(p, ich, nameof(Einnahme.Vortrag)), "ohne Namen gibt es nichts");
    }

    [Pruefung]
    public static void Auch_die_anderen_verdienen_an_ihren_Vortraegen()
    {
        int Verdient(double ruhm) { var p = Ruhmprobe.Neu(geld: true); var l = p.Leute(2); foreach (int w in l) { p.K.Geld.BeginneMit(w, "TRADESPERSON", 100000); Zuege(p, w, "SOCIABLE"); } var f = p.Tour(Ruhmprobe.Shisha, "", l, Ruhmprobe.Oben(Mai, flaschen: true), Fahrtart.Tour, 30, new DateOnly(1963, 4, 20)); p.K.Geld.SetzeRechte(f.Nr, Rechtestufe.JederAlles); while (p.R.Vermarktungsarbeiten(l[0]).All(a => a.Was != Vermarktung.Vortraege)) p.K.Weiter(1); Beruehmt(p, l[0], ruhm); var a = Innen.Feld<System.Collections.IDictionary>(p.R, "_arbeit").Values.Cast<object>().First(x => Innen.Feld<int>(x, "Wer") == l[0] && Innen.Feld<Vermarktung>(x, "Was") == Vermarktung.Vortraege); int vor = p.K.Geld.Konto(l[0]); p.K.Verteiler.Schritt(() => Innen.Rufe(p.R, "Fertig", a)); return p.K.Geld.Konto(l[0]) - vor; }
        int bekannt = Verdient(2000); Console.WriteLine($"  bekannt {bekannt}"); Ist.Wahr(bekannt > 0, "ein bekannter Name bekommt Geld dafür");
    }

    [Pruefung]
    public static void Werbung_mit_seinem_Gesicht()       // P143
    {
        foreach (int wahl in new[] { 0, 1 }) { var p = Ruhmprobe.Neu(spieler: true, geld: true); int ich = p.K.Spieler; (p.K.Bestand[ich].Kletterer.Land, p.K.Bestand[ich].Kletterer.Heimat) = ("GERMAN", "München"); p.K.Geld.BeginneMit(ich, "TRADESPERSON", 1000); Beruehmt(p, ich, 1000); p.K.Verteiler.Schritt(() => Innen.Rufe(p.R, "Werbung")); var q = p.K.Offen("ruhm/werbung") ?? throw new PruefungFehlt($"keine Werbung, Ruhm {p.R.Ruhm(ich)}, Beruf {p.K.Geld.Beruf(ich)}"); int vor = p.K.Geld.Konto(ich); p.K.Fragen.Beantworte(q.Nr, wahl); Ist.Gleich(wahl == 0 ? (int)q.Zahl : 0, p.K.Geld.Konto(ich) - vor, $"Antwort {wahl}"); Ist.Wahr(q.Zahl > 0, "es gibt etwas dafür"); }
        // Im Staatskader gibt es das nicht, für den Spieler nicht und für die anderen auch nicht
        { var p = Ruhmprobe.Neu(spieler: true, geld: true); int ich = p.K.Spieler, a = p.Leute(1)[0]; foreach (int w in new[] { ich, a }) { p.K.Geld.BeginneMit(w, Berufe.Staat, 1000); Beruehmt(p, w, 1000); Zuege(p, w, "SOCIABLE"); } p.K.Verteiler.Schritt(() => Innen.Rufe(p.R, "Werbung")); Ist.Wahr(p.K.Offen("ruhm/werbung") is null, "keine Werbung im Staatskader"); Ist.Gleich(0.0, p.R.NameImMonat(a), "auch die anderen nicht"); (p.K.Bestand[a].Kletterer.Land, p.K.Bestand[a].Kletterer.Heimat) = ("GERMAN", "München"); p.K.Geld.BeginneMit(a, "TRADESPERSON", 1000); Ist.Wahr(p.R.NameImMonat(a) > 0, "sonst schon"); }
    }

    [Pruefung]
    public static void Das_Buch_eines_Toten()       // P142
    {
        foreach (int wahl in new[] { 0, 1 }) { var (p, ich, chef, f, q) = Zurueck(Rechtestufe.JederAlles, "ruhm/vermarkten", false); p.K.Fragen.Beantworte(q.Nr, 0); p.K.Verteiler.Schritt(() => Innen.Rufe(p.R, "Vererbe", chef, f.Nr)); var e = p.K.Offen("ruhm/erbe") ?? throw new PruefungFehlt("nicht gefragt"); p.K.Fragen.Beantworte(e.Nr, wahl); Ist.Gleich(wahl == 0, p.R.Vermarktungsarbeiten(ich).Any(a => a.Was == Vermarktung.Buch), $"Antwort {wahl}"); }
    }

    [Pruefung]
    public static void Abschied_und_Routenname()       // P194, P211
    {
        for (int wahl = 0; wahl < 3; wahl++)
        {

            var p = Ruhmprobe.Neu(spieler: true); int ich = p.K.Spieler; var l = p.Leute(2); foreach (var (a, b) in new[] { (l[0], l[1]), (l[1], l[0]), (ich, l[0]), (l[0], ich), (ich, l[1]), (l[1], ich) }) p.Mag[(a, b)] = 70; Innen.Feld<SortedDictionary<int, int[]>>(p.R, "_freundeVon")[l[0]] = new[] { l[1] }; p.K.Sag("ruhm/abschied", wahl, 0, l[0]); Ist.Gleich(wahl == 1 ? l[0] : 0, Innen.Feld<int>(p.R, "_fuer"), $"die nächste Tour für ihn, Antwort {wahl}"); Ist.Gleich(0, Innen.Feld<SortedDictionary<int, int[]>>(p.R, "_freundeVon").Count, "danach ist es erledigt");
        }
        var r = Ruhmprobe.Neu(spieler: true); int er = r.K.Spieler; string neu = r.K.Fern.Routen(Ruhmprobe.Eiger).First(x => !x.Bekannt).Id; r.Tour(Ruhmprobe.Eiger, neu, new[] { er, r.Leute(1)[0] }, Ruhmprobe.Oben(new DateOnly(1963, 7, 1), neu: true)); var q = r.K.Offen("ruhm/routenname") ?? throw new PruefungFehlt("nach dem Namen gefragt"); string name = (string)q.Antworten[1].Werte["name"]; Ist.Wahr(name != (string)q.Antworten[0].Werte["name"], "zwei Vorschläge"); r.K.Fragen.Beantworte(q.Nr, 1); Ist.Gleich(name, r.R.Routenname(Ruhmprobe.Eiger, neu), "so heißt sie jetzt");
    }

    // ---- Was ohne Frage geschieht ----

    [Pruefung]
    public static void Neues_zaehlt_und_die_Grundlage_haelt()       // P86
    {
        var p = Ruhmprobe.Neu(); var l = p.Leute(2); double vor = p.R.Ansehen(l[0]); p.Tour(Ruhmprobe.Shisha, "", l, Ruhmprobe.Oben(new DateOnly(1963, 7, 1), flaschen: true), Fahrtart.Expedition, 40); double wert = p.R.Leistungen(l[0]).Single(x => x.FahrtNr > 0).Ansehen; Console.WriteLine($"  Ansehen {vor:0} auf {p.R.Ansehen(l[0]):0}, die Tour war {wert:0} wert"); Ist.Wahr(wert > 0 && p.R.Ansehen(l[0]) >= Math.Min(p.R.Lebenswerk(l[0]), vor + wert) - .1, "der volle Wert kommt dazu");
        var r = Innen.Feld<Ruhmregeln>(p.R, "R"); double werk = r.GrundlageAb * 2; Ist.Gleich(werk * r.Grundlage, r.MitNeuem(1, 1, werk), "tiefer als die Grundlage geht es nie"); double x = werk; for (int i = 0; i < 80; i++) x = r.NachEinemJahr(x, werk); Ist.Wahr(x >= werk * r.Grundlage, "auch nach achtzig Jahren nicht"); Ist.Wahr(r.MitNeuem(1, 1, r.GrundlageAb / 2) < 3, "kleine Namen haben keine Grundlage");
    }

    [Pruefung]
    public static void Auf_wen_man_hoert()       // P84, P197, P292
    {
        var p = Ruhmprobe.Neu(); var l = p.Leute(3); Beruehmt(p, l[1], 100, 5000); var person = Innen.Feld<object>(p.K.Leute, "_person"); var eintrag = person.GetType().GetMethod("Finde")!.Invoke(person, new object[] { l[0] })!; Innen.Setze(eintrag, "Eltern", l[1]); Ist.Wahr(p.K.Leute.Eltern(l[0]).Contains(l[1]), "sein Kind"); p.K.Bestand[l[0]].Kletterer.Geburtstag = p.K.Heute.AddYears(-20); Ist.Gleich(5000.0, p.R.Gehoer(l[0]), "mit 20 kennt man das Kind einer Legende"); p.K.Bestand[l[0]].Kletterer.Geburtstag = p.K.Heute.AddYears(-30); Ist.Gleich(p.R.Ansehen(l[0]), p.R.Gehoer(l[0]), "mit 30 zählt nur er selbst");
        var n = Name(p, l[2]); Innen.Setze(n, "Ehrung", 1); double preis = p.R.Gehoer(l[2]); Innen.Setze(n, "Ehrung", 2); double hall = p.R.Gehoer(l[2]); Ist.Wahr(preis >= 1000 && hall >= 3000, $"eine Ehrung zählt: {preis} und {hall}");
    }

    [Pruefung]
    public static void Ein_Toter_am_Berg_steht_einmal_in_der_Zeitung()       // P194
    {
        var p = Ruhmprobe.Neu(spieler: true); var l = p.Leute(3); foreach (int w in l) { p.Mag[(p.K.Spieler, w)] = 80; Beruehmt(p, w, 2000, 5000); } p.VorDemEnde = f => p.K.Leute.Stirbt(l[1], Todesart.AmBerg, f.Ziel, Todesursache.Lawine); p.Tour(Ruhmprobe.Eiger, Ruhmprobe.Heckmair, l, _ => Bergergebnis.Umgekehrt); for (int i = 0; i < 40; i++) p.K.Weiter(1); Ist.Gleich(1, p.R.Zeitung.SelectMany(z => z.Meldungen).Count(m => m.Art == Newsart.Gestorben && m.Wer.Contains(l[1])), "genau einmal");
    }
}
