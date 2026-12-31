using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Karriere.Ruhm;

namespace MountainMaster.Tests.Karriere.Ruhm;

/// <summary>Paket 5: Was jemand nach der Tour aus ihr macht (WM6.4).</summary>
public static class VermarktungTests
{
    private static readonly DateOnly Mai = new(1963, 5, 10);
    private static void Etwa(double soll, double ist, string was, double um = .01) => Ist.Wahr(Math.Abs(soll - ist) <= Math.Max(1, Math.Abs(soll) * um), FormattableString.Invariant($"{was}: soll {soll:0.#}, ist {ist:0.#}"));
    private static void SetzeZuege(Ruhmprobe p, int wer, params string[] zuege) { var e = p.K.Bestand[wer].Kletterer.Eigenschaften; e.Clear(); foreach (string z in zuege) e.Add(p.K.Kern.Eigenschaften.Alle.First(x => x.NameInDaten.Equals(z, StringComparison.OrdinalIgnoreCase)).Nr); }
    private static void Bis(Ruhmprobe p, int jahr, int monat, int tag) => Weltprobe.Laufe(p.K, new DateOnly(jahr, monat, tag));
    /// <summary>Leute, die sich alles leisten können.</summary>
    private static int[] Reiche(Ruhmprobe p, int zahl) { var l = p.K.Bestand.Lebende.Where(m => p.K.Geld.Beruf(m.Nummer) is "TRADESPERSON" or "GENERAL_WORKER" or "ENGINEER" or "FACTORY_INDUSTRIAL" or "OFFICE_ADMIN").Select(m => m.Nummer).ToHashSet(); var aus = p.Leute(120, null).Where(l.Contains).Take(zahl).ToArray(); Ist.Gleich(zahl, aus.Length, "genug Leute"); foreach (int w in aus) p.K.Geld.Bekomme(w, 200000, Einnahme.Sonstiges); return aus; }
    /// <summary>Eine kleine Gruppe unter Freunden steht als Erste auf einem Achttausender.</summary>
    private static Fahrt Erste(Ruhmprobe p, int[] l, Fahrtart art = Fahrtart.Expedition) => p.Tour(Ruhmprobe.Shisha, "", l, Ruhmprobe.Oben(Mai, flaschen: true), art, 30, new DateOnly(1963, 4, 20));

    [Pruefung]
    public static void Wer_was_macht_wie_in_rechte_probe()
    {
        var kern = KletterHilfe.Neu(1); var a = kern.Anlage.Eigenschaften; var r = new Zufall(5); var v = Marktregeln.Von(new Karriereregeln(kern.Daten!), kern.Anlage); var zahl = new int[3]; const int N = 6000;
        for (int i = 0; i < N; i++) zahl[v.Art(a.Wuerfle(r, "Westeuropa", a.WuerfleSchwerpunkt(r, "Westeuropa")).Select(e => a[e].NameInDaten.ToLowerInvariant()).ToHashSet(), false)]++;
        Console.WriteLine($"  Normaler Beruf: nichts {100.0 * zahl[0] / N:0} %, Interviews {100.0 * zahl[1] / N:0} %, auch Vorträge und Buch {100.0 * zahl[2] / N:0} %"); Etwa(15, 100.0 * zahl[0] / N, "nichts", .2); Etwa(63, 100.0 * zahl[1] / N, "Interviews", .05); Etwa(23, 100.0 * zahl[2] / N, "alles", .15);
        Ist.Gleich(3, v.Art(new HashSet<string> { "bescheiden" }, true), "wer davon lebt, macht alles"); Ist.Gleich(0, v.Art(new HashSet<string> { "verschlossen", "unabhängig", "stolz" }, true), "wer nie unterschreibt, macht gar nichts");
        foreach (var (vorschuss, soll) in new[] { (2500, 1), (4250, 2), (6200, 3), (15000, 4), (42000, 5) }) Ist.Gleich(soll, v.Lesungen(vorschuss), "Lesungen bei " + vorschuss); foreach (var (geld, ruhm) in new[] { (.7, .35), (1.0, .5), (1.5, .75), (3.0, 1.5) }) Ist.Gleich(ruhm, v.Ankommen(geld), "wie es ankommt");
        // Messner, Habeler, Whittaker und Simpson aus ruhm_probe.py: Schlagzeile, Interviews, Vorträge, Buch und Film zusammen
        double s = kern.Wertregeln.NurSchlagzeile, buch = s + v.Interviews + v.Vortraege + v.Ankommen(1); Etwa(3456, 2700 * .8 * (buch + v.Ankommen(1)), "alles"); Etwa(1188, 2700 * .4 * buch, "ohne Film"); Etwa(440, 500 * .8 * buch, "der Erste aus seinem Land"); Etwa(630, 300 * (s + v.Interviews + v.Vortraege + v.Ankommen(3)), "Bestseller nach einem Drama");
        // Das Beispiel aus profi_probe.py: Ruhm 630, Geschichte 300
        double wert = v.G.WertDerTour(630, 300); Etwa(820, v.G.Interviewgeld(wert), "Interviews"); Etwa(8200, 40 * v.G.Vortragshonorar(wert), "vierzig Abende");
    }

    [Pruefung]
    public static void Die_anderen_machen_daraus_was_zu_ihnen_passt()
    {
        var p = Ruhmprobe.Neu(geld: true); var l = Reiche(p, 4); int gesellig = l[0], normal = l[1], still = l[2], nie = l[3]; SetzeZuege(p, gesellig, "Gesellig"); SetzeZuege(p, normal, "Gelassen"); SetzeZuege(p, still, "Bescheiden"); SetzeZuege(p, nie, "Unabhängig", "Ohne Ehrgeiz", "Gesellig");
        var f = Erste(p, l); double Mal(int w) { var t = p.R.Leistungen(w).Single(x => x.FahrtNr == f.Nr); return t.Ruhm; } double Basis(int w) => Mal(w) / .1; var basis = l.ToDictionary(w => w, Basis); Console.WriteLine("  Ruhm nach der Schlagzeile: " + string.Join(", ", l.Select(w => $"{Mal(w):0}")));
        p.K.Geld.SetzeRechte(f.Nr, Rechtestufe.JederAlles); Bis(p, 1963, 7, 1); foreach (int w in l) Ist.Wahr(p.R.Vermarktungsarbeiten(w).All(a => a.Bis is not null), "alle wissen, wann sie fertig sind"); var arbeit = p.R.Vermarktungsarbeiten(gesellig); Console.WriteLine("  " + string.Join(", ", arbeit.Select(a => $"{a.Was} bis {a.Bis}")));
        // Unter Freunden mit einem unbekannten Leiter darf jeder alles. Gespeichert und geladen kommt dasselbe heraus
        var zweite = Ruhmprobe.Neu(geld: true); p.Lade(); Bis(p, 1965, 6, 1); Etwa(basis[normal] * .3, Mal(normal), "nur Interviews"); Etwa(basis[still] * .1, Mal(still), "nur die Schlagzeile"); Etwa(basis[nie] * .1, Mal(nie), "wer nie unterschreibt"); var buch = p.R.Buecher(gesellig).Single();
        double ankommen = buch.Ankommen switch { .7 => .35, 1 => .5, 1.5 => .75, _ => 1.5 }; Etwa(basis[gesellig] * (.6 + ankommen), Mal(gesellig), "mit Buch"); Ist.Wahr(buch.Einnahmen > 3000 && buch.Ziel == Ruhmprobe.Shisha, "es bringt Geld: " + buch.Einnahmen); Ist.Gleich(0, p.K.Geld.Medienvertraege(gesellig).Count, "der Vertrag ist erfüllt"); Ist.Wahr(p.R.Buecher().Count == 1, "nur einer schreibt");
        Ist.Wahr(p.R.Vermarktungswege(normal).Any(w => w.Was == Vermarktung.Buch && Math.Abs(w.Ruhm - basis[normal] * .25) < 1), "ein zweites Buch über dieselbe Tour bringt die Hälfte");
    }

    [Pruefung]
    public static void Rechte_werden_beachtet_oder_gebrochen()
    {
        // Ein großer Name: Erst der Leiter, die anderen halten Vorträge und schreiben erst nach einem Jahr
        var p = Ruhmprobe.Neu(geld: true); var l = Reiche(p, 3); int chef = l[2], a = l[0], b = l[1]; SetzeZuege(p, a, "Gesellig"); SetzeZuege(p, b, "Gesellig"); SetzeZuege(p, chef, "Gelassen"); int nr = 0;
        p.VorDemEnde = f => { p.K.Geld.SetzeRechte(f.Nr, Rechtestufe.ErstDerLeiter); nr = f.Nr; }; Erste(p, new[] { chef, a, b }); Bis(p, 1963, 9, 1); double r = p.R.Leistungen(a).Single(x => x.FahrtNr == nr).Ruhm; Ist.Wahr(p.R.Vermarktungsarbeiten(a).Count == 0 && !p.K.Geld.DarfVermarkten(a, nr, Vermarktung.Buch), "noch ein Jahr warten");
        Bis(p, 1964, 9, 1); var arbeit = p.R.Vermarktungsarbeiten(a); Ist.Wahr(arbeit.Any(x => x.Was == Vermarktung.Buch), "nach einem Jahr schreibt er"); Ist.Wahr(p.R.Leistungen(a).Single(x => x.FahrtNr == nr).Ruhm > r, "und hält Vorträge"); Ist.Wahr(!p.O.Alle.OfType<GegenRechteVeroeffentlicht>().Any(), "niemand bricht sein Wort");
        // Alles dem Leiter: Wer stolz, stur und ehrgeizig ist, ihn nicht mag und dort seinen Traum hatte, tut es trotzdem. Das Geld bekommt der Leiter
        p = Ruhmprobe.Neu(geld: true); l = Reiche(p, 3); (chef, a, b) = (l[0], l[1], l[2]); SetzeZuege(p, chef, "Gelassen"); SetzeZuege(p, a, "Stolz", "Stur", "Ehrgeizig", "Egoistisch"); SetzeZuege(p, b, "Gesellig", "Treu"); p.Traum[a] = new Vorsatz(4, Ruhmprobe.Shisha); p.Mag[(a, chef)] = 30; p.Mag[(b, chef)] = 80;
        p.VorDemEnde = f => { p.K.Geld.SetzeRechte(f.Nr, Rechtestufe.AllesDemLeiter); nr = f.Nr; }; Erste(p, l); Bis(p, 1965, 9, 1); var bruch = p.O.Alle.OfType<GegenRechteVeroeffentlicht>().ToArray(); Console.WriteLine("  Trotzdem veröffentlicht: " + string.Join(", ", bruch.Select(x => x.Betrag + " M")));
        Ist.Wahr(bruch.Length is 2 or 3 && bruch.All(x => x.Wer == a && x.Leiter == chef && x.FahrtNr == nr) && bruch.Any(x => x.Betrag > 3000), "nur einer bricht die Absprache"); Ist.Wahr(p.R.Buecher(a).Count == 1 && p.R.Buecher(b).Count == 0, "sein Buch gibt es");
    }

    [Pruefung]
    public static void Stirbt_der_Autor_schreibt_ein_Partner_weiter()
    {
        var p = Ruhmprobe.Neu(geld: true); var l = Reiche(p, 3); SetzeZuege(p, l[0], "Gesellig"); SetzeZuege(p, l[1], "Gelassen"); SetzeZuege(p, l[2], "Gelassen"); p.Mag[(l[2], l[0])] = 90; p.Mag[(l[1], l[0])] = 40; Erste(p, l, Fahrtart.Tour); Bis(p, 1963, 8, 1); Ist.Wahr(p.K.Geld.Medienvertraege(l[0]).Count == 1, "er hat einen Vertrag");
        p.K.Leute.Stirbt(l[0], Todesart.Unfall); p.K.Weiter(2); Ist.Wahr(p.R.Vermarktungsarbeiten(l[2]).Any(a => a.Was == Vermarktung.Buch) && p.R.Vermarktungsarbeiten(l[1]).All(a => a.Was != Vermarktung.Buch), "der bessere Freund übernimmt"); Bis(p, 1965, 1, 1); Ist.Wahr(p.R.Buecher(l[2]).Count == 1 && p.R.Buecher(l[0]).Count == 0, "und es erscheint");
    }

    [Pruefung]
    public static void Der_Spieler_bucht_alles_selbst()
    {
        var p = Ruhmprobe.Neu(spieler: true, geld: true); var k = p.K; int ich = k.Spieler; (k.Bestand[ich].Kletterer.Land, k.Bestand[ich].Kletterer.Heimat) = ("GERMAN", "München"); k.Geld.BeginneMit(ich, "TRADESPERSON", 100000); var f = Erste(p, new[] { ich, Reiche(p, 1)[0] }, Fahrtart.Tour);
        for (int i = 0; i < 6 && !k.Fragen.Offen.Any(q => q.Art == "ruhm/vermarkten"); i++) k.Weiter(1); var frage = k.Fragen.Offen.Single(q => q.Art == "ruhm/vermarkten"); k.Kern.Texte.WaehleSprache("de"); var de = k.Kern.Texte; Console.WriteLine("  " + Ruhmtexte.Satz(de, frage.Text)); foreach (var a in frage.Antworten) Console.WriteLine("    " + Ruhmtexte.Satz(de, a));
        Ist.Gleich(4, frage.Antworten.Count, "nichts, Interviews, Vorträge, Buch"); double basis = p.R.Leistungen(ich).Single(x => x.FahrtNr == f.Nr).Ruhm / .1; int geld = k.Geld.Konto(ich); k.Fragen.Beantworte(frage.Nr, 3); Ist.Gleich(3, p.R.Vermarktungsarbeiten(ich).Count, "drei Sachen vor sich"); Ist.Wahr(k.Geld.Konto(ich) > geld + 500, "der Vorschuss ist da");
        foreach (var t in Enum.GetValues<DayOfWeek>()) k.Kalender.SetzeWochentag(t, new Tagesplan(new Kern.Karriere.Tat("schreiben"))); int tage = 0; while (p.R.Buecher(ich).Count == 0 && tage++ < 700) Tag(p); Console.WriteLine($"  Nach {tage} Tagen fertig, neben einer vollen Stelle"); Ist.Wahr(tage is > 150 and < 330, "sieben bis elf Monate: " + tage);
        double ruhm = p.R.Leistungen(ich).Single(x => x.FahrtNr == f.Nr).Ruhm, an = p.R.Buecher(ich)[0].Ankommen switch { .7 => .35, 1 => .5, 1.5 => .75, _ => 1.5 }; Etwa(basis * (.6 + an), ruhm, "Schlagzeile, Interviews, Vorträge und Buch"); Ist.Wahr(k.Rueckblick.Zeilen.Any(z => z.Text.Schluessel.Contains("buch_da")), "er erfährt, wie es ankommt");
        // Lesungen: eine gehalten, den Rest nicht, dann ist der Verlag sauer
        var lesen = p.R.Lesungen(ich).Single(); Ist.Wahr(lesen.Soll is >= 1 and <= 4 && k.Kalender.Termine.Any(t => t.Text.Schluessel.EndsWith("termin_lesungen")), "der Verlag will Lesungen"); p.Lade(); k = p.K; Ist.Gleich(lesen, p.R.Lesungen(ich).Single(), "auch nach dem Laden");
        for (int i = 0; i < 230; i++) { if (k.Fragen.Offen.FirstOrDefault(q => q.Art == "ruhm/lesung") is { } lesung) k.Fragen.Beantworte(lesung.Nr, 1); Tag(p); } Ist.Wahr(p.R.Lesungen(ich).Count == 0 && p.R.Post.Any(x => x.Art == Postart.Verlag), "Post vom Verlag");
        // Vorträge ohne neue Geschichte: höchstens 20 im Monat und 40 im Jahr
        int frei = p.R.AbendeFrei(ich); foreach (var t in Enum.GetValues<DayOfWeek>()) k.Kalender.SetzeWochentag(t, new Tagesplan(new Kern.Karriere.Tat("vortrag"))); var ab = new DateOnly(k.Heute.Year + 1, 1, 1); while (k.Heute < ab) Tag(p); Ist.Gleich(40, p.R.AbendeFrei(ich), "neues Jahr"); while (k.Heute.Month == 1) Tag(p); Ist.Gleich(20, p.R.AbendeFrei(ich), "zwanzig im Januar"); while (k.Heute.Month < 4) Tag(p); Ist.Gleich(0, p.R.AbendeFrei(ich), "mehr geht nicht");
    }
    private static void Tag(Ruhmprobe p) { foreach (var q in p.K.Fragen.Offen.ToArray()) p.K.Fragen.Beantworte(q.Nr, 0); p.K.Weiter(1); }

    /// <summary>Anfrage 55: Fällt etwas am letzten Tag eines Wochenendes an, muss es auf einen späteren Tag warten, sonst steht die Welt.</summary>
    [Pruefung]
    public static void Ein_Wochenende_haelt_die_Arbeit_nur_auf()
    {
        var p = Ruhmprobe.Neu(geld: true); var l = Reiche(p, 1); int a = l[0]; SetzeZuege(p, a, "Gelassen"); Erste(p, l, Fahrtart.Tour); while (p.R.Vermarktungsarbeiten(a).Count == 0) p.K.Weiter(1);
        while (p.R.Vermarktungsarbeiten(a) is { Count: > 0 } offen && p.K.Heute.Year == 1963) { if (offen[0].Bis is { } bis && bis.DayNumber - p.K.Heute.DayNumber is >= 2 and <= 4 && p.K.Fahrten.Von(a).Count == 0) p.Tour(Ruhmprobe.Eiger, "", l, _ => Bergergebnis.Umgekehrt, Fahrtart.Tour, Math.Max(1, bis.DayNumber - p.K.Heute.DayNumber - 2)); p.K.Weiter(1); }
        Ist.Gleich(0, p.R.Vermarktungsarbeiten(a).Count, "am Ende sind die Interviews gegeben");
    }
}
