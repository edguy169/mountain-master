using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Ruhm;

namespace MountainMaster.Tests.Karriere.Ruhm;

/// <summary>Paket 1: Ansehen und Ruhm (WM6.1).</summary>
public static class AnsehenTests
{
    private static void Etwa(double soll, double ist, string was, double um = .02) => Ist.Wahr(Math.Abs(soll - ist) <= Math.Max(.6, Math.Abs(soll) * um), FormattableString.Invariant($"{was}: soll {soll:0.#}, ist {ist:0.#}"));

    [Pruefung]
    public static void Rueckgang_wie_in_den_beiden_Tabellen()
    {
        var k = KletterHilfe.Neu(1); var r = Ruhmregeln.Von(new Karriereregeln(k.Daten!), k.Wertregeln);
        void Zeile(double wert, params (int Jahre, double Soll)[] l) { foreach (var (jahre, soll) in l) { double x = wert; for (int i = 0; i < jahre; i++) x = r.NachEinemJahr(x, wert); Etwa(soll, x, $"{wert} nach {jahre} Jahren", .004); } }
        Zeile(600, (1, 570), (5, 477), (10, 405)); Zeile(1200, (1, 1140), (5, 954), (10, 809)); Zeile(3700, (1, 3515), (5, 2942), (10, 2495)); Zeile(13000, (1, 12350), (5, 10338), (10, 8766));
        Zeile(200, (1, 160), (5, 66), (10, 21), (20, 0)); Zeile(440, (1, 418), (5, 350), (10, 297), (20, 247)); Zeile(3000, (1, 2850), (5, 2386), (10, 2023), (20, 1682)); Zeile(8000, (20, 4486));
        // Hundert kaum bekannte Erstbesteigungen ergeben zusammen 994 (P127)
        Etwa(994, r.Werk(Enumerable.Repeat(50.0, 100)), "hundert Erstbesteigungen");
    }

    /// <summary>Wie in ansehen_beispiele_probe.py: Karrieren aus vielen Touren.</summary>
    [Pruefung]
    public static void Beispielkarrieren_wie_in_der_Vorlage()
    {
        var k = KletterHilfe.Neu(1); var r = Ruhmregeln.Von(new Karriereregeln(k.Daten!), k.Wertregeln); double M(int s) => k.Wertregeln.StufeMal(s);
        (double, double) Lauf(double[][] jahre) { var alle = new List<double>(); double a = 0; for (int j = 0; j < jahre.Length; j++) { if (j > 0) a = r.NachEinemJahr(a, r.Werk(alle)); alle.AddRange(jahre[j]); a = r.MitNeuem(a, jahre[j].Sum(), r.Werk(alle)); } return (Math.Round(a), Math.Round(r.Werk(alle))); }
        var leicht = Enumerable.Repeat(20 * M(5), 8).ToArray(); var fleissig = Enumerable.Repeat(40 * M(7), 3).Concat(Enumerable.Repeat(40 * M(6), 4)).Concat(Enumerable.Repeat(40 * M(5), 3)).ToArray(); double wand = 70 * M(8);
        foreach (var (name, jahre, ansehen, werk) in new[] {
            ("leicht", Enumerable.Repeat(leicht, 5).ToArray(), 174.0, 174.0), ("drei Jahre", Enumerable.Repeat(fleissig, 3).ToArray(), 874.0, 874.0) })
        { var (a, w) = Lauf(jahre); Console.WriteLine($"  {name}: Ansehen {a}, Lebenswerk {w}"); Ist.Gleich(ansehen, a, name); Ist.Gleich(werk, w, name); }
        var star = Lauf(Enumerable.Range(0, 10).Select(j => fleissig.Append(wand).Append(j % 2 == 1 ? wand * 3 : wand).ToArray()).ToArray()); Console.WriteLine($"  Star: {star}"); Ist.Wahr(star.Item1 == 5102, "zehn Jahre mit großen Wänden");
    }

    [Pruefung]
    public static void Alle_bekannten_Leute_fangen_an_wie_ausgerechnet()
    {
        var p = Ruhmprobe.Neu(); int da = 0;
        foreach (var x in p.K.Regeln.Daten["startansehen_1963"].GetProperty("leute").EnumerateArray())
        {
            if (p.K.Bestand.Alle.FirstOrDefault(m => m.Name == x.GetProperty("name").GetString()) is not { } m) { Ist.Wahr(x.GetProperty("gestorben").ValueKind != System.Text.Json.JsonValueKind.Null, x.GetProperty("name").GetString() + " fehlt in der Welt"); continue; }
            da++; Etwa(x.GetProperty("lebenswerk").GetDouble(), p.R.Lebenswerk(m.Nummer), m.Name); Etwa(x.GetProperty("ansehen").GetDouble(), p.R.Ansehen(m.Nummer), m.Name); Etwa(x.GetProperty("ruhm").GetDouble(), p.R.Ruhm(m.Nummer), m.Name);
        }
        Ist.Gleich(161, da, "139 vorgefertigte und die 22 Lebenden aus der Hall of Fame");
        Ist.Wahr(p.R.Lebenswerk(p.Wer("Tsering Norbu")) > 33000, "Tsering Norbu"); Ist.Gleich(Bekanntheit.Legende, p.R.Bekannt(p.Wer("Edward Hilliard")), "Hilliard ist eine Legende");
        var gewoehnlich = p.Leute(60, null).Select(p.R.Ansehen).ToArray(); Console.WriteLine($"  Gewürfelte: Ansehen im Schnitt {gewoehnlich.Average():0}, höchstens {gewoehnlich.Max():0}"); Ist.Wahr(gewoehnlich.Average() is > 20 and < 500, "wer nur normale Touren macht, ist kein Star");
        double vorher = p.R.Ansehen(p.Wer("Edward Hilliard")), werk = p.R.Lebenswerk(p.Wer("Edward Hilliard")); Weltprobe.Laufe(p.K, new DateOnly(1964, 1, 1)); Etwa(werk / 2 + (vorher - werk / 2) * .9, p.R.Ansehen(p.Wer("Edward Hilliard")), "ein Jahr ohne Tour"); Ist.Gleich(werk, p.R.Lebenswerk(p.Wer("Edward Hilliard")), "das Lebenswerk sinkt nie");
    }

    [Pruefung]
    public static void Im_Team_wird_nach_Rolle_geteilt()
    {
        var p = Ruhmprobe.Neu(); var l = p.Leute(5); var vorher = l.Select(p.R.Lebenswerk).ToArray(); var taten = new Dictionary<int, Leistungseintrag>();
        // Leiter bleibt unten, einer führt oben, zwei sind dabei, einer unten
        var oben = l[1..4]; int chef = oben.OrderByDescending(w => p.K.Bestand[w].Kletterer[Faehigkeit.Fuehrung]).ThenBy(w => w).First();
        p.Tour(Ruhmprobe.Lhotse, "", l, Ruhmprobe.Oben(new DateOnly(1963, 5, 10), flaschen: true, wer: oben), Fahrtart.Expedition, 40);
        foreach (int w in l) taten[w] = p.R.Leistungen(w).Single(x => x.FahrtNr > 0);
        double voll = taten[chef].Ansehen / .8; Console.WriteLine($"  Lhotse mit Flasche, Tour {voll:0}: " + string.Join(", ", l.Select(w => $"{taten[w].Ansehen:0}")));
        foreach (int w in oben) if (w != chef) Etwa(voll * .4, taten[w].Ansehen, "Teilnehmer oben"); Etwa(voll * .25, taten[l[0]].Ansehen, "Leiter unten"); Etwa(voll * .1, taten[l[4]].Ansehen, "im Team unten");
        // Unter Freunden bekommt jeder alles, wer mit seinem Mentor dessen Route geht, nur 40 %
        var f = p.Leute(3); p.Tour(Ruhmprobe.Eiger, Ruhmprobe.Heckmair, new[] { f[0] }, Ruhmprobe.Oben()); p.Lehrer[f[1]] = f[0]; p.Tour(Ruhmprobe.Eiger, Ruhmprobe.Heckmair, f, Ruhmprobe.Oben());
        double A(int w) => p.R.Leistungen(w).Where(x => x.FahrtNr > 0).Select(x => x.Ansehen).DefaultIfEmpty(0).Max(); Etwa(A(f[2]) * .4, A(f[1]), "mit dem Mentor");
        for (int i = 0; i < l.Length; i++) Ist.Wahr(p.R.Lebenswerk(l[i]) > vorher[i], "das Lebenswerk wächst");
    }

    [Pruefung]
    public static void Dieselbe_Route_noch_einmal_bringt_nichts()
    {
        var p = Ruhmprobe.Neu(); var l = p.Leute(2); p.Tour(Ruhmprobe.Eiger, Ruhmprobe.Heckmair, l, Ruhmprobe.Oben(new DateOnly(1963, 7, 10))); double werk = p.R.Lebenswerk(l[0]); var erste = p.R.Leistungen(l[0]).Single(x => x.FahrtNr > 0);
        Console.WriteLine($"  Eiger-Nordwand wiederholt: {erste.Ansehen:0}"); Ist.Wahr(erste.Ansehen is >= 140 and <= 400, $"im Konzept 210, hier {erste.Ansehen}");
        p.Tour(Ruhmprobe.Eiger, Ruhmprobe.Heckmair, l, Ruhmprobe.Oben(new DateOnly(1963, 8, 10))); Ist.Gleich(werk, p.R.Lebenswerk(l[0]), "zum zweiten Mal zählt sie nicht");
        Ist.Gleich(2, p.R.Begehungen(Ruhmprobe.Eiger, Ruhmprobe.Heckmair), "aber beide stehen in der Chronik (P337)");
        // Im Winter ist sie ein neuer Rekord am Berg? Allein auf jeden Fall, das hat noch niemand geschafft
        Ist.Wahr(p.R.NochOffen(Ruhmprobe.Eiger, Ruhmprobe.Heckmair).Contains(Chronikart.ErsterAllein), "allein war noch niemand durch die Eiger-Nordwand"); p.Tour(Ruhmprobe.Eiger, Ruhmprobe.Heckmair, l[..1], Ruhmprobe.Oben(new DateOnly(1963, 9, 1)));
        Ist.Wahr(p.R.Lebenswerk(l[0]) > werk, "mit einem Rekord schon"); Ist.Wahr(p.O.Alle.OfType<RekordGeschafft>().Any(m => m.Eintrag.Art == Chronikart.ErsterAllein), "der Rekord wird gemeldet");
    }

    [Pruefung]
    public static void Grosse_Preise_gibt_es_in_dieser_Welt_nur_einmal()
    {
        var p = Ruhmprobe.Neu(); var l = p.Leute(4); p.VorDemEnde = f => p.K.Verteiler.Melde(new FerneTourVorbei(f, 8800, 0, 1, true, 0));
        p.Tour(Ruhmprobe.Everest, Ruhmprobe.Suedsattel, l[..2], Ruhmprobe.Oben(new DateOnly(1963, 5, 20)), Fahrtart.Expedition, 60); double a = p.R.Leistungen(l[0])[0].Ansehen; Console.WriteLine($"  Everest ohne Flasche 1963: {a:0}"); Ist.Wahr(a > 25000, $"der Erste ohne Sauerstoff auf Everest oder K2 bekommt 25.000, hier {a}");
        p.Tour(Ruhmprobe.K2, "", l[2..], Ruhmprobe.Oben(new DateOnly(1963, 8, 1)), Fahrtart.Expedition, 60); double b = p.R.Leistungen(l[2])[0].Ansehen; Console.WriteLine($"  K2 danach: {b:0}"); Ist.Wahr(b is > 5000 and < 15000, $"danach gibt es am K2 noch 5.000, hier {b}");
        Ist.Wahr(p.R.ChronikAm(Ruhmprobe.Everest).Any(e => e.Art == Chronikart.ErsteOhneFlasche && e.Wer.Contains(l[0])), "es steht in der Chronik");
        double ruhm = p.R.Ruhm(l[0]); Ist.Wahr(ruhm is > 250 and < 400, $"mit der Schlagzeile allein 270 (P191), hier {ruhm}");
    }

    [Pruefung]
    public static void Erste_Frau_und_Erster_aus_dem_Land_am_Everest()
    {
        var p = Ruhmprobe.Neu(leute: 600); var amerikaner = p.K.Bestand.Lebende.First(m => m.Kletterer.Land == "AMERICAN" && !m.Kletterer.Frau && p.K.Leute.KannKlettern(m.Nummer)).Nummer; var leiter = p.Leute(1)[0]; p.VorDemEnde = f => p.K.Verteiler.Melde(new FerneTourVorbei(f, 8849, 0, 1, true, 0));
        p.Tour(Ruhmprobe.Everest, Ruhmprobe.Suedsattel, new[] { leiter, amerikaner }, Ruhmprobe.Oben(new DateOnly(1963, 5, 1), flaschen: true, wer: amerikaner), Fahrtart.Expedition, 60);
        var t = p.R.Leistungen(amerikaner).Single(x => x.FahrtNr > 0); Etwa(40, t.Ruhm, "100 mal 5 mal 80 % nur mit der Schlagzeile (Whittaker)"); Ist.Wahr(p.R.ChronikVon(amerikaner).Any(e => e.Art == Chronikart.ErsterAusDemLand), "steht in seiner Geschichte");
        int frau = p.Leute(1, true)[0]; double vorher = p.R.Ansehen(frau); p.Tour(Ruhmprobe.Everest, Ruhmprobe.Suedsattel, new[] { frau, p.Leute(1)[0] }, Ruhmprobe.Oben(new DateOnly(1964, 5, 1), flaschen: true, wer: frau), Fahrtart.Expedition, 60);
        Ist.Wahr(p.R.ChronikAm(Ruhmprobe.Everest).Count(e => e.Art == Chronikart.ErsteFrau) == 1, "die erste Frau auf dem Everest steht in der Chronik"); Etwa(50, p.R.Leistungen(frau).Single(x => x.FahrtNr > 0).Ruhm, "sie leitet und ist oben, also 100 mal 5");
    }

    [Pruefung]
    public static void Hoechster_Punkt_zaehlt_nur_bis_es_jemand_schafft()
    {
        var p = Ruhmprobe.Neu(); var l = p.Leute(2); p.VorDemEnde = f => p.K.Verteiler.Melde(new FerneTourVorbei(f, 7600, 0, 1, true, 0));
        p.Tour(Ruhmprobe.Shisha, "", l, _ => Bergergebnis.Umgekehrt, Fahrtart.Expedition, 50); var v = p.R.Leistungen(l[0]).Single(x => x.FahrtNr > 0); Console.WriteLine($"  Shishapangma bis 7.600 m: {v.Ansehen:0}"); Ist.Wahr(v.Ansehen > 50 && v.Ansehen < 1500, "ein Teil vom Wert der Erstbesteigung ohne Preis");
        Ist.Wahr(p.R.ChronikAm(Ruhmprobe.Shisha).Any(e => e.Art == Chronikart.HoechsterPunkt), "der höchste Punkt steht am Berg"); Ist.Wahr(!p.R.SchonGeschafft(Ruhmprobe.Shisha), "bestiegen ist sie noch nicht");
        var z = p.Leute(2); p.Tour(Ruhmprobe.Shisha, "", z, _ => Bergergebnis.Umgekehrt, Fahrtart.Expedition, 50); Ist.Wahr(p.R.Leistungen(z[0]).All(x => x.FahrtNr == 0), "gleich hoch wie die davor bringt nichts");
        p.VorDemEnde = null; p.Tour(Ruhmprobe.Shisha, "", l, Ruhmprobe.Oben(flaschen: true), Fahrtart.Expedition, 50); var e = p.R.Leistungen(l[0]).Where(x => x.FahrtNr > 0).ToArray(); Ist.Gleich(1, e.Length, "danach zählt nur noch der Erfolg"); Console.WriteLine($"  Erstbesteigung: {e[0].Ansehen:0}"); Ist.Wahr(e[0].Ansehen > 5000, "mit dem Preis für die Erstbesteigung"); Ist.Wahr(p.R.SchonGeschafft(Ruhmprobe.Shisha), "jetzt ist sie bestiegen");
    }

    [Pruefung]
    public static void Am_bestiegenen_Berg_gibt_es_keine_Hoechstmarke()
    {
        var p = Ruhmprobe.Neu(); var l = p.Leute(2); p.VorDemEnde = f => p.K.Verteiler.Melde(new FerneTourVorbei(f, 3800, 0, 1, false, 0));
        p.Tour(Ruhmprobe.Eiger, "NEUE_ROUTE", l, _ => Bergergebnis.Umgekehrt); Console.WriteLine($"  Eiger bis 3.800 m auf neuer Route: {p.R.Leistungen(l[0]).Where(x => x.FahrtNr > 0).Sum(x => x.Ansehen):0}");
        Ist.Wahr(!p.R.ChronikAm(Ruhmprobe.Eiger).Any(e => e.Art == Chronikart.HoechsterPunkt), "„So hoch war noch niemand“ gibt es nur an freien Gipfeln");
    }

    [Pruefung]
    public static void Sammelziele_bringen_eine_eigene_Leistung()
    {
        var p = Ruhmprobe.Neu(); var l = p.Leute(1); double summe = 0; var waende = p.K.Regeln.Daten["ruhm"].GetProperty("sammelziele").GetProperty("listen").EnumerateArray().First(x => x.GetProperty("id").GetString() == "nordwaende_3").GetProperty("ziele").EnumerateArray().ToArray(); int tag = 1;
        foreach (var w in waende) { p.Tour(w.GetProperty("ziel").GetString()!, w.GetProperty("routen")[0].GetString()!, new[] { l[0], p.Leute(1)[0] }, Ruhmprobe.Oben(new DateOnly(1963, 7, tag++))); summe = p.R.Leistungen(l[0]).Where(x => x.FahrtNr > 0 && x.Ziel.Length > 0).Sum(x => x.Ansehen); Ist.Wahr(p.R.Sammlungen(l[0]).Any(s => s.Id == "nordwaende_3"), "der Stand ist zu sehen"); }
        var s3 = p.R.Leistungen(l[0]).Single(x => x.Art == Leistungsart.Sammelziel); Console.WriteLine($"  Drei Nordwände, Summe {summe:0}, dazu {s3.Ansehen:0} (Konzept 168)"); Ist.Wahr(s3.Ansehen > 60, "die drei Nordwände zählen"); Ist.Wahr(p.O.Alle.OfType<RekordGeschafft>().Any(m => m.Eintrag.Art == Chronikart.Sammelziel && m.Eintrag.Route == "nordwaende_3"), "es steht in seiner Geschichte");
    }

    [Pruefung]
    public static void Speichern_und_Laden_aendert_nichts()
    {
        var p = Ruhmprobe.Neu(); var l = p.Leute(12)[8..]; p.Tour(Ruhmprobe.Eiger, Ruhmprobe.Heckmair, l[..2], Ruhmprobe.Oben()); p.Tour(Ruhmprobe.K2, "", l, Ruhmprobe.Oben(new DateOnly(1964, 7, 1), wer: l[1..3]), Fahrtart.Expedition, 60, new DateOnly(1964, 6, 1));
        string vorher = Weltprobe.Stand(p.K); p.Lade(); Ist.Gleich(vorher, Weltprobe.Stand(p.K), "derselbe Stand"); var z = p.Leute(2); p.Tour(Ruhmprobe.K2, "", z, Ruhmprobe.Oben(), Fahrtart.Expedition, 60); string geladen = Weltprobe.Stand(p.K);
        var q = Ruhmprobe.Neu(); q.Tour(Ruhmprobe.Eiger, Ruhmprobe.Heckmair, l[..2], Ruhmprobe.Oben()); q.Tour(Ruhmprobe.K2, "", l, Ruhmprobe.Oben(new DateOnly(1964, 7, 1), wer: l[1..3]), Fahrtart.Expedition, 60, new DateOnly(1964, 6, 1)); q.Tour(Ruhmprobe.K2, "", z, Ruhmprobe.Oben(), Fahrtart.Expedition, 60); Ist.Gleich(Weltprobe.Stand(q.K), geladen, "es geht genauso weiter");
    }
}
