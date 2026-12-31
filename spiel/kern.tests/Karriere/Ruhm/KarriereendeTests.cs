using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Ruhm;

namespace MountainMaster.Tests.Karriere.Ruhm;

/// <summary>Paket 4: Karriereende (WM6.5).</summary>
public static class KarriereendeTests
{
    private static void Bis(Ruhmprobe p, int jahr, int monat, int tag) => Weltprobe.Laufe(p.K, new DateOnly(jahr, monat, tag));
    private static void SetzeZuege(Ruhmprobe p, int wer, params string[] zuege) { var e = p.K.Bestand[wer].Kletterer.Eigenschaften; e.Clear(); foreach (string z in zuege) e.Add(p.K.Kern.Eigenschaften.Alle.First(x => x.NameInDaten.Equals(z, StringComparison.OrdinalIgnoreCase)).Nr); }

    /// <summary>Die Tabelle nach Alter aus P289, mit denselben Annahmen wie in ruhiger_probe.py.</summary>
    [Pruefung]
    public static void Wer_wann_ruhiger_wird_wie_in_der_Tabelle()
    {
        var kern = KletterHilfe.Neu(1); var l = Lustregeln.Von(kern.Daten!); var a = kern.Anlage.Eigenschaften; var r = new Zufall(7); const int N = 4000; var stand = new Dictionary<int, int[]>(); var rente = new List<int>(); var halb = new List<int>(); int feuer = 0, mit60 = 0; int abenteuer = 0, leiten = 0, klein = 0;
        var b = kern.Daten!["bedeutung_des_kletterns"].GetProperty("bedeutung"); string[] Liste(string n) => b.GetProperty(n).EnumerateArray().Select(x => x.GetString()!).ToArray(); var plus = Liste("plus"); var minus = Liste("minus"); foreach (int alter in new[] { 30, 40, 50, 60, 70, 80 }) stand[alter] = new int[4];
        for (int i = 0; i < N; i++)
        {
            var z = a.Wuerfle(r, "Westeuropa", a.WuerfleSchwerpunkt(r, "Westeuropa")).Select(e => a[e].NameInDaten.ToLowerInvariant()).ToHashSet(); int punkte = plus.Count(z.Contains) - minus.Count(z.Contains); var wichtig = punkte >= 2 ? Bedeutung.Lebensinhalt : punkte >= 0 ? Bedeutung.SehrWichtig : Bedeutung.Hobby;
            int schaden = 0, tote = 0, geburt = r.Random() < .6 ? (int)r.RandInt(25, 36) : 0; var s = Einstellung.VollDabei;
            for (int alter = 20; alter < 90; alter++)
            {
                if (stand.TryGetValue(alter, out var x)) x[(int)s]++; if (alter == 60 && s == Einstellung.Halbrente) { mit60++; if (l.Feuer(z, wichtig) >= l.FeuerAb) feuer++; } bool fragt = alter >= 40 && alter % 5 == 0 || r.Random() < .12 || alter == geburt; if (r.Random() < (s < Einstellung.Halbrente ? .015 : .005)) { schaden++; fragt = true; } if (r.Random() < (s < Einstellung.Halbrente ? .02 : .005)) { tote++; fragt = true; }
                if (!fragt || s == Einstellung.Rente) continue; var neu = Lustregeln.Ergebnis(l.Punkte(z, wichtig, alter, schaden, tote, false)); if (neu <= s) continue; if (neu == Einstellung.Halbrente) halb.Add(alter); if (neu == Einstellung.Rente) rente.Add(alter); s = neu;
                if (alter is >= 55 and <= 62 && s == Einstellung.Halbrente && l.HalbrenteZiel(z, false, r.Random() < .25, _ => r.Random()) is { } ziel) { if (ziel is >= 160 and <= 165) leiten++; else if (ziel is >= 166 and <= 172) abenteuer++; else klein++; }
            }
            
        }
        halb.Sort(); rente.Sort(); double summe = abenteuer + leiten + klein;
        foreach (var (alter, x) in stand) Console.WriteLine($"  Mit {alter}: voll dabei {100 * x[0] / N} %, ruhiger {100 * x[1] / N} %, Halbrente {100 * x[2] / N} %, Rente {100 * x[3] / N} %"); Console.WriteLine($"  Halbrente im Mittel mit {halb[halb.Count / 2]}, Rente mit {rente[rente.Count / 2]}, noch Feuer {100.0 * feuer / mit60:0.0} %. Ziele mit normalem Beruf: Abenteuer {100 * abenteuer / summe:0} %, leiten {100 * leiten / summe:0} %, kleiner {100 * klein / summe:0} %");
        void Etwa(int alter, params int[] soll) { for (int i = 0; i < 4; i++) Ist.Wahr(Math.Abs(100.0 * stand[alter][i] / N - soll[i]) <= 5, $"mit {alter}, Stufe {i}: soll {soll[i]} %, ist {100.0 * stand[alter][i] / N:0.0} %"); }
        Etwa(30, 90, 9, 0, 0); Etwa(40, 73, 22, 4, 0); Etwa(50, 19, 40, 40, 2); Etwa(60, 7, 24, 60, 9); Etwa(70, 1, 5, 45, 49); Etwa(80, 0, 1, 12, 88); Ist.Wahr(100.0 * feuer / mit60 is > .5 and < 6, "rund 2 % haben noch Feuer"); Ist.Wahr(halb[halb.Count / 2] is >= 48 and <= 58 && rente[rente.Count / 2] is >= 70 and <= 78, "Halbrente mit Mitte 50, Rente mit Mitte 70");
        Ist.Wahr(Math.Abs(100 * abenteuer / summe - 25) < 8 && Math.Abs(100 * leiten / summe - 9) < 6, "mit normalem Beruf 25 % Abenteuer, 9 % leiten");
    }

    [Pruefung]
    public static void Er_fragt_sich_nur_wenn_etwas_passiert_ist()
    {
        var p = Ruhmprobe.Neu(); var k = p.K; var l = p.Leute(3); int a = l[0], b = l[1]; SetzeZuege(p, a, "Vorsichtig", "Ängstlich", "Gelassen"); p.Wichtig[a] = Bedeutung.Hobby; Ist.Gleich(Einstellung.VollDabei, p.R.Einstellung(a), "ohne Anlass bleibt alles, wie es ist"); Ist.Wahr(p.R.Lust(a) < 0, "obwohl er keine Lust mehr hat");
        p.Mag[(a, b)] = 80; k.Leute.Stirbt(b, Todesart.AmBerg, Ruhmprobe.Eiger, Todesursache.Sturz); Ist.Wahr(p.R.Einstellung(a) >= Einstellung.Ruhiger, "nach dem Tod des Freundes schon"); var m = p.O.Alle.OfType<KarriereGeaendert>().Where(x => x.Wer == a).ToArray(); Console.WriteLine($"  Punkte {p.R.Lust(a)}, jetzt {p.R.Einstellung(a)}"); Ist.Gleich(p.R.Stand(a) == Karrierestand.Aktiv ? 0 : 1, m.Length, "die Halbrente wird gemeldet");
        // Zum dritten Mal am Traum gescheitert
        int c = l[2], d = p.Leute(1)[0]; SetzeZuege(p, c, "Gelassen", "Ohne Ehrgeiz"); p.Wichtig[c] = Bedeutung.Hobby; p.Traum[c] = new Vorsatz(1, Ruhmprobe.Lhotse); for (int i = 1; i <= 3; i++) { p.Tour(Ruhmprobe.Lhotse, "", new[] { c, d }, _ => Bergergebnis.Umgekehrt, Fahrtart.Expedition, 10); Ist.Gleich(i < 3, p.R.Einstellung(c) == Einstellung.VollDabei, $"nach der {i}. Reise"); }
        string s = Weltprobe.Stand(p.K); p.Lade(); Ist.Gleich(s, Weltprobe.Stand(p.K), "gespeichert");
    }

    [Pruefung]
    public static void Der_beste_Freund_hoert_nicht_ganz_auf_und_Rente_wartet_auf_die_letzte_Fahrt()
    {
        var p = Ruhmprobe.Neu(); var k = p.K; var l = p.Leute(2); int a = l[0]; SetzeZuege(p, a, "Vorsichtig", "Ängstlich", "Gelassen", "Leicht entmutigt", "Ohne Ehrgeiz"); p.Wichtig[a] = Bedeutung.Hobby; k.Bestand[a].Kletterer.Geburtstag = new DateOnly(1903, 3, 1); Console.WriteLine($"  Punkte mit 59: {p.R.Lust(a)}");
        var f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, Ruhmprobe.Eiger, "", a, l, new DateOnly(1963, 4, 1), 5)).Fahrt!; p.Mag[(a, l[1])] = 50; var tot = p.Leute(1)[0]; p.Mag[(a, tot)] = 90; k.Leute.Stirbt(tot, Todesart.AmBerg, Ruhmprobe.Eiger, Todesursache.Sturz);
        Ist.Wahr(p.R.Stand(a) != Karrierestand.Rente, "erst bringt er die geplante Fahrt zu Ende"); while (k.Fahrten.Finde(f.Nr) is not null) k.Weiter(); Ist.Gleich(Karrierestand.Rente, p.R.Stand(a), "dann ist Schluss"); Ist.Wahr(!k.Leute.KannKlettern(a), "wer in Rente ist, klettert nicht mehr"); Ist.Wahr(k.Bestand[a].Kletterer.Hat(k.Kern.Eigenschaften.Finde("NO_CLIMBING")!), "und das steht bei seinen Eigenschaften");
    }

    [Pruefung]
    public static void Comeback_nur_mit_Feuer_Anlass_und_Koerper()
    {
        var p = Ruhmprobe.Neu(); var k = p.K; var l = p.Leute(3); foreach (int w in l) { p.Wichtig[w] = Bedeutung.Lebensinhalt; p.Traum[w] = new Vorsatz(4, Ruhmprobe.Lhotse); for (int i = 0; i < 10; i++) k.Bestand[w].Kletterer.Koennen[i] = 7; } SetzeZuege(p, l[0], "Ehrgeizig", "Stur"); SetzeZuege(p, l[1], "Gelassen", "Vorsichtig"); SetzeZuege(p, l[2], "Ehrgeizig", "Stur"); k.Bestand[l[2]].Kletterer.Koennen[4] = 2;
        var r = typeof(Ruhmthema).GetMethod("Wechsle", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!; foreach (int w in l) k.Verteiler.Schritt(() => r.Invoke(p.R, new object[] { w, Karrierestand.Halbrente })); Ist.Wahr(l.All(w => p.R.Stand(w) == Karrierestand.Halbrente && p.R.ZielInHalbrente(w) is not null), "alle drei in Halbrente, jeder mit einem Ziel");
        p.Lade(); Bis(p, 1969, 3, 5); // Nepal war 1965 bis 1968 zu und macht 1969 wieder auf
        Ist.Gleich(Karrierestand.Aktiv, p.R.Stand(l[0]), "sein Traumberg ist wieder frei"); Ist.Wahr(p.R.Stand(l[1]) != Karrierestand.Aktiv, "ohne Feuer kommt niemand zurück"); Ist.Wahr(p.R.Stand(l[2]) != Karrierestand.Aktiv, "und nicht, wenn der Körper die Höhe nicht schafft");
        Ist.Wahr(p.O.Alle.OfType<KarriereGeaendert>().Any(m => m.Wer == l[0] && m.Neu == Karrierestand.Aktiv), "es wird gemeldet");
    }

    [Pruefung]
    public static void Ehrungen_kommen_im_Januar()
    {
        var p = Ruhmprobe.Neu(spieler: true); int hilliard = p.Wer("Edward Hilliard"); Ist.Gleich(63, p.R.HallOfFame.Count, "63 stehen am Anfang drin"); foreach (string n in new[] { "Heinrich Hager", "Louise Borel", "Kirill Kusnezow" }) Ist.Gleich(Ehrenart.Preis, p.R.Ehrung(p.Wer(n)), n); Ist.Gleich(Ehrenart.Keine, p.R.Ehrung(hilliard), "Hilliard ist erst 43");
        Ist.Wahr(p.R.Gehoer(p.Wer("Heinrich Hager")) >= 1000, "auf ihn hört man wie mit Ansehen 1.000"); Bis(p, 1964, 12, 31); Ist.Gleich(Ehrenart.Keine, p.R.Ehrung(hilliard), "Ende 1964 noch nicht"); double ruhm = p.R.Ruhm(hilliard); Bis(p, 1965, 2, 5); Ist.Gleich(Ehrenart.HallOfFame, p.R.Ehrung(hilliard), "im Januar 1965"); Ist.Wahr(p.R.Ruhm(hilliard) > ruhm * .9 && p.R.Gehoer(hilliard) >= 3000, "Ruhm kommt dazu");
        var z = p.R.Zeitung.First(a => a.Jahr == 1965 && a.Monat == 1); Ist.Wahr(z.Meldungen.Any(m => m.Art == Newsart.Ehrung && m.Wer.Contains(hilliard)), "es steht in der Januar-Ausgabe"); foreach (var m in z.Meldungen) Console.WriteLine("  " + Ruhmtexte.Satz(p.K.Kern.Texte, m.Text)); Console.WriteLine($"  {p.R.HallOfFame.Count} in der Hall of Fame Anfang 1965");
        string s = Weltprobe.Stand(p.K); p.Lade(); Ist.Gleich(s, Weltprobe.Stand(p.K), "gespeichert");
    }

    [Pruefung]
    public static void Die_33_Toten_haben_eine_ganze_Seite()
    {
        var p = Ruhmprobe.Neu(); var tote = p.R.HallOfFame.Where(e => e.Nummer == 0).ToArray(); Ist.Gleich(33, tote.Length, "33 Tote"); foreach (var e in tote) { var a = p.R.Altprofil(e.Name) ?? throw new PruefungFehlt(e.Name); Ist.Wahr(a.Eigenschaften.Count >= 4 && a.Koennen.Count == 10 && a.Land.Length > 0 && a.Geschichte.Count + a.Groesste.Count > 0, $"{e.Name}: {a.Eigenschaften.Count} Eigenschaften, {a.Geschichte.Count} Einträge, Land {a.Land}"); string s = Ruhmtexte.Satz(p.K.Kern.Texte, a.Tod); Ist.Wahr(!s.Contains('['), s); }
        var b = p.R.Altprofil("Hermann Buchler")!; Console.WriteLine($"  {b.Name}, {b.Geboren} bis {b.Gestorben}, {b.Talent}, {Ruhmtexte.Satz(p.K.Kern.Texte, b.Tod)}, Lebenswerk {b.Lebenswerk:0}, " + string.Join("; ", b.Geschichte.Select(g => $"{g.Tag.Year} {p.K.Regeln.Berge[g.Ziel].Name}")));
    }

    [Pruefung]
    public static void Aufhoeren_Rueckblick_und_in_derselben_Welt_weiterspielen()
    {
        var p = Ruhmprobe.Neu(spieler: true, leute: 120); var k = p.K; int ich = k.Spieler; var freund = p.Leute(1)[0]; p.Tour(Ruhmprobe.Eiger, Ruhmprobe.Heckmair, new[] { ich, freund }, Ruhmprobe.Oben()); p.Tour(Ruhmprobe.Shisha, "", new[] { ich, freund }, Ruhmprobe.Oben(flaschen: true), Fahrtart.Expedition, 20);
        Ist.Wahr(!Weiterspielen.Geht(k.Kern) && p.R.Nachfolger.Count == 0, "solange er klettert, übernimmt niemand"); Ist.Wahr(p.R.HoereAuf(), "er hört auf"); Ist.Wahr(p.O.Alle.OfType<KarriereVorbei>().Any(), "der Rückblick kommt"); var r = p.R.Rueckblick(ich)!; Console.WriteLine($"  {r.Touren} Touren, {r.Gipfel} Gipfel, Platz {r.Platz}, Lebenswerk {r.Lebenswerk:0}, meist mit {k.Bestand[r.Partner[0].Wer].Name}"); Ist.Wahr(r is { Touren: 2, Gipfel: 2 } && r.Partner[0] == (freund, 2) && r.Rekorde.Any(e => e.Art == Chronikart.Erstbesteigung), "der Rückblick stimmt");
        int leute = k.Bestand.AnzahlLebende; var neu = NeuerKletterer.Gewuerfelt(k.Kern.Anlage, k.Kern.Kartei, k.Kern.Wuerfel, k.Heute.Year).Fertig(k.Kern.Kartei, k.Kern.Wuerfel); var w = Weiterspielen.MitNeuem(k.Kern, neu); Ist.Gleich(neu.Nummer, w.Spieler, "jetzt spielt der Neue"); Ist.Gleich(leute + 1, w.Bestand.AnzahlLebende, "der Alte lebt weiter"); Ist.Wahr(w.Ruhm.SchonGeschafft(Ruhmprobe.Shisha) && w.Heute == k.Heute, "in derselben Welt, am selben Tag"); Ist.Gleich(0, w.Ruhm.Post.Count, "ohne die Post des Alten"); Weltprobe.Laufe(w, w.Heute.AddDays(40)); Ist.Gleich(Karrierestand.Rente, w.Ruhm.Stand(ich), "der Alte bleibt in Rente");
    }

    [Pruefung]
    public static void Mit_dem_eigenen_Kind_weiterspielen()
    {
        var p = Ruhmprobe.Neu(spieler: true, leute: 80); var k = p.K; int ich = k.Spieler; k.Verteiler.Melde(new KindGeboren(ich, 1)); k.Verteiler.Melde(new KindGeboren(ich, 2)); p.Mag[(ich, p.Leute(1)[0])] = 85; Bis(p, 1980, 12, 1); if (!k.SpielerLebt) return; p.R.HoereAuf(); Ist.Gleich(0, p.R.Nachfolger.Count, "mit 17 ist es noch zu jung"); Bis(p, 1981, 1, 5); var n = p.R.Nachfolger; Ist.Gleich(2, n.Count, "jetzt gehen beide"); string name = k.Bestand[ich].Kletterer.Nachname; k.Leute.Stirbt(ich, Todesart.Unfall); Ist.Gleich(2, p.R.Nachfolger.Count, "auch nach dem Tod");
        var w = Weiterspielen.MitKind(k.Kern, 1); var kind = w.Bestand[w.Spieler].Kletterer; Console.WriteLine($"  {k.Bestand[ich].Name} gibt an {kind.Name} weiter, {kind.Alter(w.Heute)} Jahre, {kind.Schwerpunkt}, {kind.Talent}"); Ist.Gleich(name, kind.Nachname, "derselbe Nachname"); Ist.Gleich(18, kind.Alter(w.Heute), "so alt, wie es ist"); Ist.Gleich(k.Bestand[ich].Kletterer.Heimat, kind.Heimat, "aus demselben Ort"); Weltprobe.Laufe(w, w.Heute.AddDays(30));
    }

    [Pruefung]
    public static void Grosser_Ruhm_veraendert_die_Welt()
    {
        var p = Ruhmprobe.Neu(spieler: true); var k = p.K; int ich = k.Spieler; p.Tour(Ruhmprobe.Everest, Ruhmprobe.Suedsattel, new[] { ich, p.Leute(1)[0] }, Ruhmprobe.Oben(), Fahrtart.Expedition, 20); Weltprobe.Laufe(k, k.Heute.AddDays(10)); Console.WriteLine($"  Ruhm {p.R.Ruhm(ich):0}, {p.R.Bekannt(ich)}: " + string.Join(" ", p.R.Post.Select(n => Ruhmtexte.Satz(k.Kern.Texte, n.Text)))); Ist.Wahr(p.O.Alle.OfType<BekannterGeworden>().Any(m => m.Wer == ich), "gemeldet"); Ist.Wahr(p.R.Post.Any(n => n.Text.Schluessel.Contains("post_ruhm", StringComparison.Ordinal)), "und er bekommt Post");
    }
}
