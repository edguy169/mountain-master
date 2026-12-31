using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Leute;

namespace MountainMaster.Tests.Karriere.Leute;

/// <summary>Der Körper für eine Tour, Verletzungen, Älterwerden, Trauer (P54, P62, P65, P121, P210, P299).</summary>
public static class GesundheitTests
{
    private static Karrierewelt Neu(int leute = 240) => Weltprobe.Neu(leute, 2, Themenwahl.Nur("leute"), true);
    private static Leuteregeln R => Leuteregeln.Von(KletterHilfe.Kern.Karriereregeln, KletterHilfe.Kern.Anlage);

    /// <summary>Genau gerechnet wie in altern_probe: gesund 79 und 84, zehn Schäden 76, nach Infarkt 72, nach beidem 66.</summary>
    [Pruefung]
    public static void Man_wird_so_alt_wie_in_der_Vorlage()
    {
        double Wird(bool frau, bool infarkt, bool schlag, int schaeden)
        {
            double s = 1, e = 0;
            for (int a = 40; a <= 120; a++) { double d = s * R.Sterbechance(a, frau, infarkt, schlag, schaeden); e += d * (a + .5); s -= d; }
            return e + s * 121;
        }
        foreach (var (soll, ist) in new[] { (79, Wird(false, false, false, 0)), (84, Wird(true, false, false, 0)), (76, Wird(false, false, false, 10)), (72, Wird(false, true, false, 0)), (66, Wird(false, true, true, 0)) })
            Ist.Gleich(soll, (int)Math.Round(ist), "Alter");
    }

    [Pruefung]
    public static void Verletzt_heilt_und_der_Koerper_weiss_es()
    {
        var k = Weltprobe.Neu(240, 2, mitSpieler: true); int w = k.Bestand.Lebende.First(p => p.Nummer != k.Spieler && k.Leute.KannKlettern(p.Nummer) && k.Fahrten.Naechste(p.Nummer) is null).Nummer; int genesen = 0; k.Verteiler.Hoere<Genesen>("pruefung", m => genesen += m.Wer == w ? 1 : 0);
        double vorher = k.Leute.Koennen(w, Faehigkeit.Fels);
        k.Leute.Erkrankt(w, Zustandsart.Beinbruch, Stufe.Schwer);
        var bis = k.Leute.KrankBis(w); Ist.Wahr(bis > k.Heute.AddDays(30), "ein gebrochenes Bein dauert");
        Ist.Wahr(!k.Leute.KannKlettern(w), "aus dem Krankenhaus kommt man nicht heraus");
        var koerper = k.Leute.KoerperFuerTour(w);
        Ist.Wahr(koerper.Leiden.Any(l => l.Art == Zustandsart.Beinbruch), "das Bein ist auch am Berg gebrochen");
        Ist.Wahr(k.Leute.Koennen(w, Faehigkeit.Fels) < vorher, "damit klettert man schlechter");
        double rest = koerper.Leiden[0].Rest;
        Weltprobe.Laufe(k, k.Heute.AddDays(40));
        Ist.Wahr(k.Leute.KoerperFuerTour(w).Leiden[0].Rest < rest, "es wird besser");
        var geladen = Weltprobe.NachDemLaden(k);
        Weltprobe.Laufe(k, bis!.Value.AddDays(1)); Weltprobe.Laufe(geladen, bis.Value.AddDays(1));
        Ist.Gleich(1, genesen, "einmal gesund geworden"); Ist.Wahr(k.Leute.KrankBis(w) is null && k.Leute.KannKlettern(w), "wieder gesund");
        Ist.Gleich(Weltprobe.Stand(k), Weltprobe.Stand(geladen), "nach dem Laden heilt es genauso");
    }

    [Pruefung]
    public static void Der_Koerper_laesst_sich_in_einen_anderen_Kern_tragen()
    {
        var k = Neu(); int w = k.Spieler;
        k.Leute.Erkrankt(w, Zustandsart.Prellung, Stufe.Mittel);
        k.Kern.KoerperAusDerWelt(new[] { w });
        Ist.Wahr(k.Kern.Koerper(w).Leiden.Any(l => l.Art == Zustandsart.Prellung), "am Berg hat er dieselbe Prellung");
        var fremd = KletterHilfe.Neu(3); var mit = Koerper.Laden(k.Leute.KoerperFuerTour(w).Speichern(), k.Bestand[w].Kletterer, fremd.Koerperregeln);
        Ist.Wahr(Math.Abs(mit.Koennen(Faehigkeit.Kraft) - k.Kern.Koerper(w).Koennen(Faehigkeit.Kraft)) < 1e-9, "im anderen Kern rechnet er gleich");
        var a = k.Leute.KoerperFuerTour(w); a.Verfassung = 80;
        k.Leute.VomBerg(w, a);
        Ist.Wahr(k.Leute.Verfassung(w) <= 80, "der Kopf braucht zuhause auch noch");
        Weltprobe.Laufe(k, k.Heute.AddDays(90));
        Ist.Wahr(k.Leute.Verfassung(w) > 95, "er erholt sich");
    }

    [Pruefung]
    public static void Rueckfall_und_Dauerschaeden_kommen_vor_und_machen_aelter()
    {
        var k = Neu(200); int bleibt = 0; k.Verteiler.Hoere<SchadenGeblieben>("pruefung", _ => bleibt++);
        var l = k.Bestand.Lebende.Where(p => p.Nummer != k.Spieler).Take(80).Select(p => p.Nummer).ToArray();
        foreach (int w in l) k.Leute.Erkrankt(w, Zustandsart.Knie, Stufe.Schwer);
        Weltprobe.Laufe(k, k.Heute.AddDays(400));
        Console.WriteLine($"  Nach 80 schweren Knieverletzungen blieb {bleibt} mal etwas");
        Ist.Wahr(bleibt is > 0 and < 70, $"manchmal bleibt etwas, hier {bleibt} mal");
        Ist.Wahr(l.Where(w => k.Bestand.Lebt(w)).Sum(w => k.Leute.Dauerschaeden(w).Count) > 0, "und es steht beim Kletterer");
    }

    [Pruefung]
    public static void Schlaganfall_macht_die_Hoehe_gefaehrlich()
    {
        // Vorlage schlaganfall_probe: 4.300 m 0,5 %, 5.300 m 1 %, 8.300 m 8 % je Tag
        var k = Neu(); int w = k.Spieler; k.Leute.Erkrankt(w, Zustandsart.Schlaganfall, Stufe.Schwer);
        Ist.Wahr(k.Leute.HatteSchlaganfall(w), "er hatte einen");
        var koerper = k.Leute.KoerperFuerTour(w);
        foreach (var (h, p) in new[] { (4300.0, .005), (5300, .01), (8300, .08) }) { double ist = k.Kern.Koerperregeln.SchlaganfallJeTag(koerper, k.Heute, h); Ist.Wahr(Math.Abs(ist - p) < p * .15, $"{h} m: {ist:P2} statt {p:P1}"); }
        Weltprobe.Laufe(k, k.Heute.AddYears(1));
        Ist.Wahr(k.Leute.HatteSchlaganfall(w), "das bleibt für immer");
    }

    [Pruefung]
    public static void Wer_einen_Freund_verliert_trauert_und_faengt_sich_wieder()
    {
        var k = Neu(); var (a, b) = k.Bestand.Lebende.Select(p => (p.Nummer, k.Leute.PartnerAmAnfang(p.Nummer))).First(x => x.Item2 != 0);
        k.Leute.Stirbt(b, Todesart.Unfall);
        double t = k.Leute.Trauer(a);
        Ist.Wahr(t is > 5 and <= 80, $"Trauer {t:0}"); Ist.Wahr(k.Leute.Verfassung(a) < 100, "es geht ihm schlecht"); Ist.Gleich(0, k.Leute.PartnerAmAnfang(a), "er hat keinen Partner mehr");
        Weltprobe.Laufe(k, k.Heute.AddYears(4));
        if (k.Bestand.Lebt(a)) Ist.Wahr(k.Leute.Trauer(a) < t / 2, "mit den Jahren wird es besser");
    }

    /// <summary>Ein Mann kann mit 60 nicht mehr so viel wie mit 30, auch wenn auf dem Papier dasselbe steht (P121).</summary>
    [Pruefung]
    public static void Im_Alter_laesst_die_Kraft_nach()
    {
        var k = Neu(); int w = k.Spieler; var ich = k.Bestand[w].Kletterer; ich.Koennen[(int)Faehigkeit.Kraft] = 9;
        ich.Geburtstag = new DateOnly(1935, 1, 1); double jung = k.Leute.Koennen(w, Faehigkeit.Kraft);
        ich.Geburtstag = new DateOnly(1893, 1, 1); double alt = k.Leute.Koennen(w, Faehigkeit.Kraft);
        Ist.Wahr(alt < jung - .2, $"mit 28 {jung:0.0}, mit 69 {alt:0.0}");
    }
}
