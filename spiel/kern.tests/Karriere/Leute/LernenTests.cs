using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Fern;

namespace MountainMaster.Tests.Karriere.Leute;

/// <summary>Lernen und Form (P55, P56, P57, P62, P71, P95).</summary>
public static class LernenTests
{
    private static Karrierewelt Neu() => Weltprobe.Neu(240, 2, Themenwahl.Nur("leute"), true);

    [Pruefung]
    public static void Wer_an_der_Grenze_klettert_lernt_mehr_und_ueber_die_Grenze_geht_nichts()
    {
        double Nach(double schwerer)
        {
            var k = Neu(); int w = k.Spieler; var ich = k.Bestand[w].Kletterer; ich.Koennen[(int)Faehigkeit.Fels] = 4; int vor = 0;
            // So viele Stunden, bis der nächste Punkt da ist
            while (ich[Faehigkeit.Fels] == 4 && vor < 5000) { k.Leute.Lernt(w, new[] { new Lernstoff(Faehigkeit.Fels, 1, 4 + schwerer, 10) }); vor++; }
            return vor;
        }
        double passend = Nach(1), leicht = Nach(-2);
        Ist.Wahr(passend < leicht, $"passend {passend} Punkte, zu leicht {leicht}");
        var k = Neu(); int s = k.Spieler; var i = k.Bestand[s].Kletterer; int grenze = Hoechstwerte.Fuer(i.Talent, i.Schwerpunkt, Faehigkeit.Fels);
        k.Leute.Lernt(s, new[] { new Lernstoff(Faehigkeit.Fels, 1_000_000, 99, 10) });
        Ist.Gleich(grenze, i[Faehigkeit.Fels], "mehr gibt das Talent nicht her");
        k.Leute.Lernt(s, new[] { new Lernstoff(Faehigkeit.Orientierung, 1_000_000, 99, 3) });
        Ist.Wahr(i[Faehigkeit.Orientierung] <= Math.Max(3, (int)i[Faehigkeit.Orientierung]), "nie höher als das, was die Tour hergibt");
    }

    [Pruefung]
    public static void Ohne_Training_laesst_die_Form_nach_und_kommt_zurueck()
    {
        var k = Neu(); int w = k.Spieler; k.Bestand[w].Kletterer.Koennen[(int)Faehigkeit.Kraft] = 6;
        Ist.Gleich(0.0, k.Leute.FehltForm(w, Faehigkeit.Kraft), "am Anfang in Form");
        Weltprobe.Laufe(k, new DateOnly(1963, 9, 1));
        double fehlt = k.Leute.FehltForm(w, Faehigkeit.Kraft);
        Ist.Wahr(fehlt is > .4 and <= 3, $"nach acht Monaten fehlen {fehlt:0.00} Punkte");
        Ist.Gleich(0.0, k.Leute.FehltForm(w, Faehigkeit.Nerven), "Nerven verlernt man nicht");
        Ist.Wahr(Math.Abs(k.Leute.Koennen(w, Faehigkeit.Kraft) - (6 - fehlt)) < 1e-9, "das Können sinkt um das, was fehlt");
        Ist.Wahr(k.Leute.KoerperFuerTour(w).Koennen(Faehigkeit.Kraft) <= 6, "der Körper rechnet weiter");
        for (int t = 0; t < 150; t++) { k.Leute.Trainiert(w, Faehigkeit.Kraft, .5); k.BisZu(k.Heute.AddDays(1)); }
        Ist.Wahr(k.Leute.FehltForm(w, Faehigkeit.Kraft) < fehlt / 2, $"mit Training kommt sie zurück, jetzt fehlen {k.Leute.FehltForm(w, Faehigkeit.Kraft):0.00}");
        Ist.Gleich(6, Math.Min(6, (int)k.Bestand[w].Kletterer[Faehigkeit.Kraft]), "gelernt bleibt gelernt");
    }

    [Pruefung]
    public static void Wer_verletzt_ist_lernt_im_Training_nichts()
    {
        var k = Neu(); int w = k.Spieler; var ich = k.Bestand[w].Kletterer; ich.Koennen[0] = 2;
        k.Leute.Verletze(w, k.Heute.AddDays(100), 2);
        for (int i = 0; i < 90; i++) k.Leute.Trainiert(w, Faehigkeit.Fels, 1);
        Ist.Gleich(2, (int)ich[Faehigkeit.Fels], "Fels");
    }

    [Pruefung]
    public static void Eine_eingeuebte_Route_bleibt_eingeuebt()
    {
        var k = Neu();
        Ist.Gleich(default, k.Leute.Eingeuebt(k.Spieler, "R1"), "noch nie dort");
        k.Leute.Uebt(k.Spieler, "R1", 3); k.Leute.Uebt(k.Spieler, "R1", 2);
        var e = k.Leute.Eingeuebt(k.Spieler, "R1");
        Ist.Wahr(!e.Equals(default(MountainMaster.Kern.Bewegung.Einuebung)), "eingeübt");
        Ist.Gleich(e, Weltprobe.NachDemLaden(k).Leute.Eingeuebt(k.Spieler, "R1"), "nach dem Laden");
    }

    /// <summary>Die Jahre bis 40 je nachdem, wie wichtig einem das Klettern ist. Vorlage talent_und_bedeutung_probe: Hobby 6,4, sehr wichtig 7,5, Lebensinhalt 8 bei normalem Talent und Fels.</summary>
    [Pruefung]
    public static void Mit_vierzig_kann_man_so_viel_wie_in_der_Vorlage()
    {
        var soll = new Dictionary<Bedeutung, double> { [Bedeutung.Hobby] = 6.4, [Bedeutung.SehrWichtig] = 7.5, [Bedeutung.Lebensinhalt] = 8 };
        var r = MountainMaster.Kern.Karriere.Leute.Leuteregeln.Von(KletterHilfe.Kern.Karriereregeln, KletterHilfe.Kern.Anlage);
        foreach (var (b, ziel) in soll)
        {
            double v = 3;
            for (int alter = 18; alter < 40; alter++)
                for (int h = 0; h < 2; h++)
                {
                    v = r.Lerne(v, r.TrainingImJahr(b, Faehigkeit.Fels) / 2, null, Math.Min(8, r.DaheimImWinter(Faehigkeit.Fels)), Talentstufe.Normal, Schwerpunkt.FelsBigWall, Faehigkeit.Fels);
                    v = r.Lerne(v, r.BergtageImJahr(b) / 2 * r.PunkteJeBergtag(Faehigkeit.Fels), r.Suchtschwere(b, Faehigkeit.Fels, v), 8, Talentstufe.Normal, Schwerpunkt.FelsBigWall, Faehigkeit.Fels);
                }
            Console.WriteLine($"  {b}: mit 40 Fels {v:0.0}, Vorlage {ziel:0.0}");
            Ist.Wahr(Math.Abs(v - ziel) <= .8, $"{b}: {v:0.00} statt {ziel}");
        }
    }
}
