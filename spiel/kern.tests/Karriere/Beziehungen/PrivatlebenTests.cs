using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;

namespace MountainMaster.Tests.Karriere.Beziehungen;

/// <summary>Partner, Hochzeit, Kinder und Trennung (WM5.5, P195 bis P202, P255 bis P266, P272, P306, P307).</summary>
public static class PrivatlebenTests
{
    private static double Prozent(int a, int b) => 100.0 * a / Math.Max(1, b);

    [Pruefung]
    public static void Familien_wie_in_der_Vorlage()
    {
        // Vorlage familie_probe und Tabelle P196: 1963 mit 25 sind 46 % allein und 37 % verheiratet, mit 35 9 und 83, mit 45 8 und 79
        var (k, _) = Beziehungsprobe.Welt(1600, 7); var b = k.Beziehungen;
        foreach (var (von, bis, allein, verheiratet, kinder) in new[] { (23, 27, 46, 37, 22), (33, 37, 9, 83, 74), (42, 48, 8, 79, 80) })
        {
            var l = k.Bestand.Lebende.Where(p => p.Kletterer.Alter(k.Heute) >= von && p.Kletterer.Alter(k.Heute) <= bis && !p.Kletterer.Frau).Select(p => p.Nummer).ToArray(); int a = l.Count(w => b.Stand(w) == Familienstand.Allein), v = l.Count(w => b.Stand(w) == Familienstand.Verheiratet), g = l.Count(w => b.KinderVon(w).Count > 0);
            Console.WriteLine($"  1963 mit {von} bis {bis} ({l.Length} Leute): {Prozent(a, l.Length):0} % allein, {Prozent(v, l.Length):0} % verheiratet, {Prozent(g, l.Length):0} % haben Kinder, Vorlage {allein}, {verheiratet} und {kinder}");
            Ist.Wahr(Math.Abs(Prozent(a, l.Length) - allein) < 14 && Math.Abs(Prozent(v, l.Length) - verheiratet) < 14 && Math.Abs(Prozent(g, l.Length) - kinder) < 15, "wie in der Tabelle");
        }
        foreach (var p in k.Bestand.Lebende) { Ist.Wahr(b.HatPartner(p.Nummer) || b.Stand(p.Nummer) != Familienstand.Verheiratet, "Verheiratete wohnen immer zusammen"); if (b.HatPartner(p.Nummer)) Ist.Wahr(b.Partnerarbeit(p.Nummer) is not null, "der Partner hat einen Beruf"); }
        Ist.Gleich(k.Teil(), k.Geladen().Teil(), "nach dem Laden gleich");
        int nr(string n) => k.Bestand.Lebende.First(p => p.Name == n).Nummer; int m = nr("Michel Vaudrin"), y = nr("Yvette Vaudrin"); Ist.Wahr(b.PartnerNummer(m) == y && b.PartnerNummer(y) == m && b.WieStehen(m, y).Paar && b.Stand(m) == Familienstand.Verheiratet, "das Ehepaar von 1963");
    }

    [Pruefung]
    public static void Das_Leben_der_anderen_laeuft_mit_dem_Alter_ab()
    {
        var (k, _) = Beziehungsprobe.Welt(600, 4); int ehen = 0, kinder = 0, getrennt = 0, paare = 0; var stand = new Dictionary<int, Familienstand>();
        k.Verteiler.Hoere<Geheiratet>("pruefung", _ => ehen++); k.Verteiler.Hoere<KindGeboren>("pruefung", m => { if (!m.Zweiter) kinder++; }); k.Verteiler.Hoere<Getrennt>("pruefung", _ => getrennt++); k.Verteiler.Hoere<Zusammengekommen>("pruefung", m => { if (m.Partner != 0) paare++; });
        Weltprobe.Laufe(k, new DateOnly(1973, 1, 1)); Console.WriteLine($"  In zehn Jahren {ehen} Hochzeiten, {kinder} Kinder, {getrennt} Trennungen, {paare / 2} neue Kletterpaare");
        Ist.Wahr(ehen > 80 && kinder > 120 && getrennt is > 8 and < 200 && paare / 2 <= 12, "ein normales Leben");
        var l = k.Bestand.Lebende.Where(p => p.Kletterer.Alter(k.Heute) is >= 33 and <= 37).Select(p => p.Nummer).ToArray(); Ist.Wahr(Prozent(l.Count(w => k.Beziehungen.Stand(w) == Familienstand.Verheiratet), l.Length) > 60, "mit 35 sind auch 1973 die meisten verheiratet");
        foreach (var p in k.Bestand.Lebende) if (k.Beziehungen.PartnerNummer(p.Nummer) is var x and > 0) Ist.Gleich(p.Nummer, k.Beziehungen.PartnerNummer(x), "ein Paar sind immer zwei");
    }

    /// <summary>Der Spieler lernt jemanden kennen und wird ein Paar, ohne Zufall.</summary>
    internal static (Karrierewelt K, int Er) Verliebt(params string[] zuege)
    {
        var (k, _) = Beziehungsprobe.Welt(240, 9, true, true); int ich = k.Spieler; var b = k.Beziehungen; k.Mit(ich, "EASYGOING"); k.Bestand[ich].Kletterer.Frau = false; b.OffenFuer = Offen.Frauen; k.Geld.BeginneMit(ich, "OFFICE_ADMIN", 30000);
        for (int i = 0; i < 1500 && !k.Fragen.Offen.Any(f => f.Art == "beziehungen/wiedersehen"); i++) { k.Weiter(); foreach (var f in k.Fragen.Offen.Where(f => f.Art != "beziehungen/wiedersehen").ToArray()) k.Fragen.Beantworte(f.Nr, f.Vorschlag); }
        var frage = k.Fragen.Offen.First(f => f.Art == "beziehungen/wiedersehen"); int er = frage.Von; k.Mit(er, zuege); Ist.Wahr(k.Bestand[er].Art == Personenart.Angehoeriger && k.Bestand[er].Kletterer.Koennen.Max() <= 3 && k.Bestand[er].Kletterer.Frau, "jemand von außerhalb");
        k.Fragen.Beantworte(frage.Nr, 0); b.Aendere(er, ich, 20, 17); foreach (DayOfWeek t in Enum.GetValues<DayOfWeek>()) k.Kalender.SetzeWochentag(t, new Tagesplan(new Tat("treffen", "essen")));
        for (int i = 0; i < 60 && !k.Fragen.Offen.Any(f => f.Art == "beziehungen/paar"); i++) k.Weiter();
        Ist.Wahr(k.Fragen.Offen.Any(f => f.Art == "beziehungen/paar"), "nach ein paar Treffen fragt einer, ob sie ein Paar sind"); k.Fragen.Beantworte(k.Fragen.Offen.First(f => f.Art == "beziehungen/paar").Nr, 0);
        foreach (DayOfWeek t in Enum.GetValues<DayOfWeek>()) k.Kalender.SetzeWochentag(t, new Tagesplan(new Tat("erholung"))); Ist.Wahr(b.PartnerNummer(ich) == er && b.Stand(ich) == Familienstand.Zusammen && !b.HatPartner(ich), "ein Paar, aber noch jeder für sich");
        k.Setze(er, ich, 70, 78); return (k, er);
    }
    private static void Weiter(Karrierewelt k, int tage = 1) { for (int i = 0; i < tage; i++) { k.Weiter(); foreach (var f in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(f.Nr, f.OhneAntwort); } }

    [Pruefung]
    public static void Vom_Kennenlernen_bis_zum_Kind()
    {
        var (k, er) = Verliebt("ADVENTUROUS"); int ich = k.Spieler; var b = k.Beziehungen; Ist.Gleich(Privatantwort.GehtNicht, b.Frage(Privatfrage.Zusammenziehen), "erst nach sechs Monaten"); Ist.Gleich(Privatantwort.Nein, b.Frage(Privatfrage.Heiraten), "viel zu früh");
        k.Setze(er, ich, 70, 80); for (int i = 0; i < 190; i++) Weiter(k); k.Setze(er, ich, 80, 82); Ist.Gleich(Privatantwort.Ja, b.Frage(Privatfrage.Zusammenziehen), "wer einen sehr liebt und eigenen Kopf hat, zieht 1963 schon ohne Trauschein zusammen"); Ist.Wahr(b.HatPartner(ich) && b.Partnerarbeit(ich) is { Anteil: 1 }, "ein gemeinsames Konto"); Ist.Gleich(ich, b.KontoBei(er), "ihr Lohn kommt bei ihm an");
        k.Setze(er, ich, 80, 79); b.Frage(Privatfrage.Heiraten); Weiter(k, 1100); k.Setze(er, ich, 80, 79); if (b.Stand(ich) != Familienstand.Verheiratet) Ist.Gleich(Privatantwort.Ja, b.Frage(Privatfrage.Heiraten), "nach drei Jahren sagt sie ja");
        for (int i = 0; i < 40 && b.Frage(Privatfrage.WirWollenEinKind) != Privatantwort.Ja; i++) { if (i == 39) { Console.WriteLine("  Sie will keine Kinder"); return; } Weiter(k); }
        var geboren = new List<int>(); k.Verteiler.Hoere<KindGeboren>("pruefung", m => { if (!m.Zweiter && (m.Elternteil == ich || m.Elternteil == er)) geboren.Add(m.Elternteil); }); bool erwartet = false; for (int i = 0; i < 1500 && b.Kinder(ich) == 0; i++) { Weiter(k); if (i % 30 == 0) k.Setze(er, ich, 80, 79); if (b.Partner?.KindErwartet is not null) erwartet = true; }
        Ist.Wahr(b.Kinder(ich) == 1 && b.Kinder(er) == 1 && geboren.Count == 1 && erwartet, $"ein Kind, einmal gemeldet, hier {b.Kinder(ich)}, {b.Kinder(er)}, {geboren.Count}"); Ist.Wahr(b.BleibtZuhause(er) && b.Partnerarbeit(ich) is { Anteil: 0 } && k.Leute.Kind(geboren[0], 1) is not null || geboren[0] == er, "die Mutter ist zuhause, der Lohn fällt weg");
        Ist.Gleich(Privatantwort.GehtNicht, b.Frage(Privatfrage.MutterArbeitetWieder), "im ersten Jahr nicht"); Weiter(k, 400); Ist.Gleich(Privatantwort.Ja, b.Frage(Privatfrage.MutterArbeitetWieder), "danach schon"); Ist.Wahr(b.Partnerarbeit(ich) is { Anteil: 1 }, "wieder voller Lohn");
        var n = k.Geladen(true); Ist.Gleich(k.Teil(), n.Teil(), "nach dem Laden gleich"); foreach (var z in b.Tagebuch) Ist.Wahr(!k.Kern.Texte.Hole(z.Text).Contains('{'), z.Text.ToString());
    }

    [Pruefung]
    public static void Zu_lange_weg_macht_Aerger_und_irgendwann_geht_er()
    {
        // Vorlage partner_probe: Fünf Monate im Jahr hält ein normaler Partner rund fünf Jahre aus, drei Monate immer
        foreach (var (monate, haelt) in new[] { (3, true), (6, false) })
        {
            var (k, er) = Verliebt(); int ich = k.Spieler; var b = k.Beziehungen; k.Setze(er, ich, 70, 78); int jahre = 0; bool geredet = false;
            for (; jahre < 7 && b.PartnerNummer(ich) == er; jahre++)
            {
                k.Geld.Bekomme(ich, 9000, Einnahme.Sonstiges); var f = k.Fahrten.Plane(new Fahrtplan("pruefung", Fahrtart.Expedition, Beziehungsprobe.Eiger, "", ich, new[] { ich }, k.Heute.AddDays(3), (int)(monate * 30.4) - 4)).Fahrt; Ist.Wahr(f is not null, "Fahrt");
                for (int t = 0; t < 365; t++) { k.Weiter(); foreach (var q in k.Fragen.Offen.ToArray()) { if (q.Art == "beziehungen/aussprache") geredet = true; k.Fragen.Beantworte(q.Nr, q.OhneAntwort); } }
            }
            Console.WriteLine($"  Jedes Jahr {monate} Monate weg: {(b.PartnerNummer(ich) == er ? "hält" : $"vorbei nach {jahre} Jahren")}, Sympathie {b.Sympathie(er, ich):0}, {string.Join(", ", b.Tagebuch.TakeLast(4).Select(z => z.Text.Schluessel.Split('.')[1]))}");
            Ist.Gleich(haelt, b.PartnerNummer(ich) == er, $"{monate} Monate im Jahr"); if (!haelt) { Ist.Wahr(geredet, "vorher gibt es eine Aussprache"); Ist.Gleich(Familienstand.Getrennt, b.Stand(ich), "getrennt"); }
        }
    }

    [Pruefung]
    public static void Zusammen_wegfahren_tut_beiden_gut()
    {
        var (k, er) = Verliebt(); int ich = k.Spieler; var b = k.Beziehungen; k.Setze(er, ich, 70, 60); int konto = k.Geld.Konto(ich);
        Ist.Wahr(b.FahrtZusammenWeg(k.Heute.AddDays(5), 7), "eine Woche"); Ist.Gleich(konto - 280, k.Geld.Konto(ich), "20 M je Person und Tag"); double s0 = b.Sympathie(er, ich); Weiter(k, 13);
        Ist.Wahr(b.Sympathie(er, ich) - s0 is >= 2.9 and <= 4.1, $"eine Woche bringt 3, hier {b.Sympathie(er, ich) - s0:0.0}"); Ist.Wahr(!b.FahrtZusammenWeg(k.Heute.AddDays(-1), 7), "nicht gestern");
        Ist.Wahr(b.FahrtZusammenWeg(k.Heute.AddDays(2), 14) || k.Geld.Urlaubsrest(ich, k.Heute.Year) < 10, "zwei Wochen"); double s1 = b.Sympathie(er, ich); Weiter(k, 20); Ist.Wahr(b.Sympathie(er, ich) - s1 <= 4.1, "im Jahr höchstens 6 zusammen");
    }

    [Pruefung]
    public static void Fuer_unmoeglich_halten_sie_was_noch_keiner_geschafft_hat()
    {
        // Vorlage glaube_probe: 1963 ist ohne Sauerstoff bis 8.517 m denkbar, im Alpinstil bis 7.760 m
        var (k, _) = Beziehungsprobe.Welt(); var b = k.Beziehungen; var l = k.Fremde(3); k.Mit(l[0]); k.Mit(l[1], "VISIONARY"); k.Mit(l[2]);
        bool Geht(int wer, int leiter, Wagnis was, double wert) => b.HaeltFuerMoeglich(wer, leiter, was, wert);
        Ist.Wahr(Geht(l[0], l[0], Wagnis.OhneFlasche, 8516) && !Geht(l[0], l[0], Wagnis.OhneFlasche, 8611) && Geht(l[0], l[0], Wagnis.Alpinstil, 7760) && !Geht(l[0], l[0], Wagnis.Alpinstil, 8035) && !Geht(l[0], l[0], Wagnis.AchttausenderImWinter, 0), "1963");
        Ist.Wahr(Geht(l[1], l[1], Wagnis.OhneFlasche, 8848), "der Visionär traut es sich"); k.Setze(l[2], l[1], 59, 60); Ist.Wahr(!Geht(l[2], l[1], Wagnis.OhneFlasche, 8848), "mit 59 noch nicht"); k.Setze(l[2], l[1], 60, 60); Ist.Wahr(Geht(l[2], l[1], Wagnis.OhneFlasche, 8848), "ab 60 kommt er mit");
        foreach (int w in l) k.Geld.Bekomme(w, 90000, Einnahme.Sonstiges); k.Tour(new[] { l[0], l[2] }, null, Beziehungsprobe.Everest, Fahrtart.Expedition, 60); Ist.Wahr(!Geht(l[0], l[0], Wagnis.Alpinstil, 9000), "im selben Jahr hat es noch keiner gehört"); Weltprobe.Laufe(k, new DateOnly(k.Heute.Year + 1, 1, 2)); Ist.Wahr(Geht(l[0], l[0], Wagnis.OhneFlasche, 8848), "danach glaubt es jeder"); Ist.Gleich(k.Teil(), k.Geladen().Teil(), "nach dem Laden gleich");
    }
}
