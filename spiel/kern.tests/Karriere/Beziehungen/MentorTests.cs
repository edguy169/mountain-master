using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Tests.Karriere.Beziehungen;

/// <summary>Mentor und Schützling (WM5.6, P273), unfaire Tricks und Geschichten (WM4.5, P238 bis P240).</summary>
public static class MentorTests
{
    [Pruefung]
    public static void So_viele_wuerden_Mentor_werden()
    {
        // Vorlage mentor_probe: aktiv machen es 19 % bei normalem Talent, 33 % bei Elite, 51 % bei Außergewöhnlich
        var (k, _) = Beziehungsprobe.Welt(1200, 5); var b = k.Beziehungen; int s = k.Fremde(1, x => !x.Frau)[0]; k.Mit(s); var kl = k.Bestand[s].Kletterer; Array.Fill(kl.Koennen, (byte)1); kl.Geburtstag = new DateOnly(1945, 1, 1);
        foreach (var (talent, soll) in new[] { (Talentstufe.Normal, 19), (Talentstufe.Elite, 33), (Talentstufe.Aussergewoehnlich, 51) })
        {
            kl.Talent = talent; var l = k.Bestand.Lebende.Where(p => p.Art == Personenart.Kletterer && p.Kletterer.Alter(k.Heute) >= 27 && !k.Regeln.Figuren.ContainsKey(p.Name)).Select(p => p.Nummer).ToArray(); int ja = l.Count(m => b.WuerdeMentor(m, s));
            Console.WriteLine($"  Schützling mit Talent {talent}: {100.0 * ja / l.Length:0} % der Älteren würden es machen, Vorlage {soll}"); Ist.Wahr(Math.Abs(100.0 * ja / l.Length - soll) < 8, "wie in der Vorlage");
        }
    }

    [Pruefung]
    public static void Mentoren_finden_sich_von_allein_und_enden_wenn_man_eingeholt_hat()
    {
        var (k, _) = Beziehungsprobe.Welt(843, 6); var b = k.Beziehungen; int neu = 0, ende = 0; k.Verteiler.Hoere<MentorGefunden>("pruefung", m => { neu++; Ist.Wahr(b.Mentor(m.Schueler) == m.Mentor && b.Schuetzlinge(m.Mentor).Contains(m.Schueler) && b.Kennt(m.Schueler, m.Mentor), "beide wissen es"); }); k.Verteiler.Hoere<MentorZuEnde>("pruefung", _ => ende++);
        Weltprobe.Laufe(k, new DateOnly(1968, 1, 1)); Console.WriteLine($"  In fünf Jahren {neu} neue Paare und {ende} zu Ende, Vorlage rund sechs im Jahr"); Ist.Wahr(neu is >= 5 and <= 90, "ein paar im Jahr");
        foreach (var p in k.Bestand.Lebende) Ist.Wahr(b.Schuetzlinge(p.Nummer).Count <= 2 && b.Schuetzlinge(p.Nummer).All(s => k.Bestand[s].Kletterer.Geburtstag > p.Kletterer.Geburtstag.AddYears(7)), "höchstens zwei, und viel jünger");
        // Anfrage 69: auch nach vielen gemeinsamen und bekannten Touren
        foreach (var p in k.Bestand.Lebende) foreach (int s in b.Schuetzlinge(p.Nummer)) foreach (var f in Enum.GetValues<Faehigkeit>()) Ist.Wahr(b.Schaetzt(p.Nummer, s, f).Genau && b.Schaetzt(s, p.Nummer, f).Genau, "Mentor und Schützling kennen sich genau");
        Ist.Gleich(k.Teil(), k.Geladen().Teil(), "nach dem Laden gleich");
        int schueler = k.Bestand.Lebende.First(p => b.Mentor(p.Nummer) is not null).Nummer, m = b.Mentor(schueler)!.Value; Array.Fill(k.Bestand[schueler].Kletterer.Koennen, (byte)8); Array.Fill(k.Bestand[m].Kletterer.Koennen, (byte)5); int vorher = ende; Weltprobe.Laufe(k, k.Heute.AddDays(370)); Ist.Wahr(ende > vorher && b.Mentor(schueler) != m, "eingeholt, dann sind sie einfach Freunde");
    }

    [Pruefung]
    public static void Ein_Wort_eingelegt_und_die_Haelfte_faellt_zurueck()
    {
        var (k, _) = Beziehungsprobe.Welt(400, 8); var b = k.Beziehungen; var l = k.Fremde(3, x => !x.Frau); int leiter = l[0], mentor = l[1], s = l[2]; foreach (int w in l) { k.Mit(w, "RESERVED"); k.Geld.Bekomme(w, 90000, Einnahme.Sonstiges); } k.Mit(mentor, "EMPATHETIC");
        k.Bestand[mentor].Kletterer.Geburtstag = new DateOnly(1920, 1, 1); k.Bestand[s].Kletterer.Geburtstag = new DateOnly(1941, 6, 1); Array.Fill(k.Bestand[mentor].Kletterer.Koennen, (byte)7); Array.Fill(k.Bestand[s].Kletterer.Koennen, (byte)4);
        Ist.Wahr(b.WuerdeMentor(mentor, s), "er würde"); for (int i = 0; i < 4 && b.Mentor(s) is null; i++) { k.Tour(new[] { mentor, s }, _ => { b.Aendere(mentor, s, 9, 11); b.Aendere(s, mentor, 9, 11); }); }
        if (b.Mentor(s) != mentor) { Console.WriteLine("  Hobbykletterer suchen keinen"); return; }
        k.Setze(leiter, mentor, 55, 60); var f = k.Fahrten.Plane(new Fahrtplan("pruefung", Fahrtart.Expedition, Beziehungsprobe.Everest, "", leiter, new[] { leiter }, k.Heute.AddDays(200), 60)).Fahrt!; Ist.Wahr(!b.LegtWortEin(mentor, s, f.Nr), "mit 55 hört der Leiter nicht auf ihn"); k.Setze(leiter, mentor, 60, 60); Ist.Wahr(b.LegtWortEin(mentor, s, f.Nr) && f.Leute.Contains(s), $"ab 60 nimmt er ihn mit, Vertrauen {b.Vertrauen(leiter, mentor)}, gesund {k.Leute.KannKlettern(s)}, frei {k.Fahrten.Frei(s, f.Abreise, f.Rueckkehr)}, Verein {k.Expeditionen.Verein(leiter)}, steht {f.Stand}, dabei {string.Join(",", f.Leute)} von {s}");
        var n = k.Geladen(); Ist.Gleich(k.Teil(), n.Teil(), "nach dem Laden gleich"); while (f.Stand != Fahrtstand.AmBerg) k.Weiter(); b.Aendere(leiter, s, -8, -6); while (f.Stand == Fahrtstand.AmBerg) k.Weiter(); Ist.Gleich(56.0, b.Vertrauen(leiter, mentor), "die Hälfte fällt auf ihn zurück");
    }

    [Pruefung]
    public static void So_viele_tricksen()
    {
        // Vorlage tricks_probe, jemandem gegenüber, den man nicht besonders mag (40), wenn der dasselbe will
        var (k, _) = Beziehungsprobe.Welt(1200, 5); var b = k.Beziehungen; var l = k.Bestand.Lebende.Where(p => p.Art == Personenart.Kletterer && !k.Regeln.Figuren.ContainsKey(p.Name)).Select(p => p.Nummer).ToArray(); int gegen = l[^1]; l = l[..^1].Where(w => b.PartnerNummer(w) != gegen).ToArray(); bool Wuerde(int w, Trick was, bool t) { k.Setze(w, gegen, 50, 40); return b.WuerdeTricksen(w, was, gegen, t); }
        foreach (var (was, gross, traum) in new[] { (Trick.PlanVerheimlichen, 66.0, 93.0), (Trick.FalschesErzaehlen, 3, 15), (Trick.GegenDieAbsprache, .7, 5), (Trick.OpferBeschuldigen, 0, .5) })
        {
            double g = 100.0 * l.Count(w => Wuerde(w, was, false)) / l.Length, t = 100.0 * l.Count(w => Wuerde(w, was, true)) / l.Length; Console.WriteLine($"  {was}: großes Projekt {g:0.0} %, Lebenstraum {t:0.0} %, Vorlage {gross} und {traum}"); Ist.Wahr(Math.Abs(g - gross) < 6 && Math.Abs(t - traum) < 6, "wie in der Vorlage");
        }
    }

    [Pruefung]
    public static void Mitwisser_reden_und_das_Opfer_bekommt_recht()
    {
        var (k, _) = Beziehungsprobe.Welt(); var b = k.Beziehungen; var l = k.Fremde(4); foreach (int w in l) k.Mit(w); int raus = 0; k.Verteiler.Hoere<TrickAufgeflogen>("pruefung", _ => raus++);
        k.Beide(l[0], l[1], 50, 50); k.Setze(l[2], l[0], 50, 50); b.MerkeTrick(l[0], l[1], Trick.GegenDieAbsprache, new[] { l[2] }); Ist.Gleich(0, raus, "er schweigt"); Weltprobe.Laufe(k, k.Heute.AddYears(1).AddDays(3)); Ist.Gleich(k.Bestand.Alter(l[2]) >= 60 ? 1 : 0, raus, "auch am 1. Januar");
        k.Setze(l[2], l[0], 40, 10); Weltprobe.Laufe(k, new DateOnly(k.Heute.Year + 1, 1, 3)); Ist.Gleich(1, raus, "jetzt kann er ihn nicht mehr leiden"); Ist.Gleich(39.0, b.Vertrauen(l[1], l[0]), "wie ein gebrochenes Wort");
        k.Mit(l[3], "LOYAL"); k.Beide(l[0], l[1], 50, 50); b.MerkeTrick(l[0], l[1], Trick.GegenDieAbsprache, new[] { l[3] }, 0, true); Ist.Gleich(2, raus, "Treue sagen es gleich"); Ist.Gleich(28.0, b.Vertrauen(l[1], l[0]), "fast gestorben zählt viel mehr");
    }

    [Pruefung]
    public static void Der_Spieler_wird_gefragt_und_kann_luegen()
    {
        var (k, plan) = Beziehungsprobe.Welt(240, 3, true, true); int ich = k.Spieler; var b = k.Beziehungen; k.Geld.Bekomme(ich, 60000, Einnahme.Sonstiges); int a = k.Fremde(1, x => !x.Frau && !b.Kennt(ich, x.Nummer))[0]; k.Mit(ich, "LOYAL", "RESPONSIBLE"); k.Mit(a);
        b.LerntKennen(ich, a, Kennenlernort.Huette); plan.Plan[a] = Beziehungsprobe.Eiger; var f = k.Fahrten.Plane(new Fahrtplan("pruefung", Fahrtart.Tour, Beziehungsprobe.Eiger, "", ich, new[] { ich }, k.Heute.AddDays(20), 4)).Fahrt!; var q = k.Fragen.Offen.First(x => x.Art == "beziehungen/was_vor"); Ist.Gleich(a, q.Von, "er will dasselbe und fragt"); Ist.Gleich(3, q.Antworten.Count, "drei Antworten");
        double kopf = k.Leute.Verfassung(ich), s = b.Sympathie(a, ich); k.Fragen.Beantworte(q.Nr, 2); Ist.Gleich(kopf - 10, k.Leute.Verfassung(ich), "gegen die eigene Art, das nimmt ihn mit"); k = k.Geladen(true); b = k.Beziehungen;
        for (int i = 0; i < 60 && !k.Fragen.Offen.Any(x => x.Art == "beziehungen/zur_rede"); i++) k.Weiter(); q = k.Fragen.Offen.First(x => x.Art == "beziehungen/zur_rede"); k.Fragen.Beantworte(q.Nr, 0); Ist.Wahr(b.Sympathie(a, ich) >= s - .1, $"halb so schlimm wie sonst, und er hat sich entschuldigt, hier {b.Sympathie(a, ich)}");
        var e = b.FragtNachBerg(ich, a, Beziehungsprobe.Eiger, k.Fern.Routen(Beziehungsprobe.Eiger).First(r => r.Bekannt).Id); Ist.Wahr(e.Weiss && e.WieViel is Erzaehlt.Alles, $"eine bekannte Route kennt er: {e}");
    }
}
