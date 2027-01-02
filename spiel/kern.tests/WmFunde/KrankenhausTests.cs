using System.Linq;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Zeit;
using MountainMaster.Tests.Karriere.Fix11;
using static MountainMaster.Tests.Karriere.Expeditionen.Expeditionsprobe;

namespace MountainMaster.Tests.WmFunde;

/// <summary>Verletzt nach Hause (WM-FUNDE 1, K B20, Konzept P192).</summary>
public static class KrankenhausTests
{
    private const string Pumori = MountainMaster.Tests.Karriere.Expeditionen.EinladungTests.Pumori;
    private static (Karrierewelt K, int Ich, Fahrt F, int[] Freunde) Zurueck(string ziel, bool ichVerletzt, Stufe stufe = Stufe.Schwer, int mit = 2)
    {
        var (k, ich, _, fr) = Lage(50000); var f = Plane(k, ich, fr.Take(mit).Prepend(ich).ToArray(), ziel, Expeditionsart.Alpinstil, 1); Raeume(k); Innen.Setze(f, "<Stand>k__BackingField", Fahrtstand.AmBerg);
        int wer = ichVerletzt ? ich : fr[0]; k.Verteiler.Schritt(() => { k.Verteiler.Melde(new AmBergVerletzt(wer, Zustandsart.Beinbruch, stufe, 60)); k.Leute.Verletze(wer, k.Heute.AddDays(60), (int)stufe); }); k.Verteiler.Schritt(() => k.Fahrten.VomBerg(f, new Bergergebnis(Array.Empty<int>(), null))); return (k, ich, f, fr);
    }
    private static void Tage(Karrierewelt k, int n) { var bis = k.Heute.AddDays(n); for (int i = 0; i < 200 && k.Heute < bis; i++) k.Weiter(1); }

    [Pruefung]
    public static void Schwer_verletzt_geht_es_erst_ins_Krankenhaus_und_einer_bleibt_da()
    {
        var (k, ich, f, fr) = Zurueck(Pumori, true); var bis = k.Zeit.ImKrankenhaus(ich); Ist.Gleich(k.Heute.AddDays(5), bis!.Value, "fünf Tage"); int wacht = fr.Single(x => k.Zeit.WachtBei(x) == ich); Ist.Gleich(1, fr.Count(x => f.Geblieben.Contains(x)), "nur einer bleibt"); Ist.Wahr(f.Geblieben.Contains(ich), "er fährt nicht mit den anderen");
        k = MountainMaster.Tests.Karriere.Weltprobe.NeuGeladen(k, WeiterspielenTests.MitFragen); Ist.Gleich(bis, k.Zeit.ImKrankenhaus(ich), "nach dem Laden auch"); int konto = k.Geld.Konto(ich); k.Verteiler.Schritt(() => k.Planung.FahrHeim(ich)); Ist.Wahr(k.Zeit.ImKrankenhaus(ich) is not null, "vorher kommt er nicht heim"); Tage(k, 6);
        Ist.Wahr(k.Zeit.ImKrankenhaus(ich) is null, "entlassen"); int weg = konto - k.Geld.Konto(ich); Console.WriteLine($"       gezahlt {weg} M"); Ist.Wahr(weg >= 150, "fünf Tage zu 30 M und der Flug, gezahlt " + weg); Tage(k, 20); Ist.Gleich("", k.Zeit.WohntBei(ich), "wieder zuhause"); Ist.Gleich("", k.Zeit.WohntBei(wacht), "der andere auch");
    }

    [Pruefung]
    public static void Ein_Freund_im_Krankenhaus_haelt_den_Spieler_nicht_auf_und_leicht_Verletzte_fahren_gleich_heim()
    {
        var (k, ich, f, fr) = Zurueck(Pumori, false); Ist.Wahr(k.Zeit.ImKrankenhaus(fr[0]) is not null && k.Zeit.WachtBei(fr[1]) == fr[0] && !f.Geblieben.Contains(ich), "der andere Freund bleibt bei ihm");
        (k, ich, f, fr) = Zurueck(Pumori, false, mit: 1); Ist.Gleich(fr[0], k.Zeit.WachtBei(ich), "ist sonst niemand da, bleibt der Spieler"); Ist.Wahr(k.Beziehungen.Tagebuch.Any(x => x.Text.Schluessel == "karriere_reise.wacht_bei"), "und er hört es");
        (k, ich, f, fr) = Zurueck(Pumori, true, Stufe.Mittel); Ist.Wahr(k.Zeit.ImKrankenhaus(ich) is null && f.Geblieben.Count == 0, "mittel verletzt fährt er mit heim");
    }

    [Pruefung]
    public static void Wer_nicht_bleiben_will_zahlt_nur_was_er_da_war()
    {
        var (k, ich, _, _) = Zurueck(Pumori, true); var q = k.Fragen.Offen.Single(x => x.Art == "leute/krankenhaus"); Tage(k, 1); k.Fragen.Beantworte(q.Nr, 1); Ist.Wahr(k.Zeit.ImKrankenhaus(ich) is null, "er geht"); Tage(k, 20); Ist.Gleich("", k.Zeit.WohntBei(ich), "und ist zuhause");
    }
}
