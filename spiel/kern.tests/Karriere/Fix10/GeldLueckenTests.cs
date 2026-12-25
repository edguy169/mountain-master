using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Tests.Karriere.Geld;
using static MountainMaster.Tests.Karriere.Geld.Geldprobe;

namespace MountainMaster.Tests.Karriere.Fix10;

/// <summary>Stellen beim Geld, die RED 3 verdreht hat, ohne dass eine Prüfung es bemerkte (FIX-10, Punkt 5).</summary>
public static class GeldLueckenTests
{
    private const BindingFlags Alles = (BindingFlags)(-1);
    private static Fahrt Plane(Geldprobe p, Fahrtart art, DateOnly ab, int tage, params int[] leute) => p.K.Fahrten.Plane(new Fahrtplan("geld", art, Everest, "", leute[0], leute, ab, tage)).Fahrt ?? throw new InvalidOperationException("Es fährt niemand");

    [Pruefung]
    public static void Was_im_Topf_liegt_zahlt_unterwegs_zuerst()
    {
        var p = Neu(leute: 10); int a = p.Dazu(Berufe.Arzt, 200000); p.G.SetzeBeitrag(0, a, Beitragsart.Geteilt); string geber = p.G.R.Geber.First(g => p.G.Geberkasse(g.Id) >= 3000).Id;
        var f = Plane(p, Fahrtart.Expedition, T(1963, 6, 3), 30, a); int kosten = p.K.Geld.Kosten(a, Everest, Fahrtart.Expedition, 1, f.Abreise, 30).Summe; Ist.Wahr(p.G.GeberZahlt(geber, f.Nr, 3000), "ein Geber gibt 3.000 M"); while (f.Stand != Fahrtstand.AmBerg) p.K.Weiter(1);
        var kassen = (System.Collections.IDictionary)typeof(Geldthema).GetField("_kassen", Alles)!.GetValue(p.G)!; var kasse = kassen[f.Nr]!; int Rest() => (int)kasse.GetType().GetMethod("TopfFuer")!.Invoke(kasse, new object[] { a })!; if (Rest() == 0) { var topf = (System.Collections.IList)kasse.GetType().GetField("Topf")!.GetValue(kasse)!; var z = topf[0]!; z.GetType().GetField("Rest")!.SetValue(z, 500); }
        int vorher = Rest(), konto = p.G.Konto(a); Ist.Wahr(p.K.Geld.Zahle(a, 100, Zahlgrund.Traeger), "Träger"); Ist.Gleich(vorher - 100, Rest(), $"aus dem Topf, die Fahrt kostet {kosten} M"); Ist.Gleich(konto, p.G.Konto(a), "das eigene Konto bleibt, wie es war");
        Ist.Wahr(p.K.Geld.Zahle(a, 50, Zahlgrund.Sonstiges), "etwas Privates"); Ist.Gleich(vorher - 100, Rest(), "das geht nicht aus dem Topf"); Ist.Gleich(konto - 50, p.G.Konto(a), "sondern vom Konto");
    }

    [Pruefung]
    public static void Eingeladene_zahlen_nichts_in_die_Kasse()
    {
        int[] Weg(Beitragsart art)
        {
            var p = Neu(leute: 10); int a = p.Dazu(Berufe.Arzt, 200000), b = p.Dazu(Berufe.Arzt, 200000), ruhig = p.Dazu(Berufe.Arzt, 200000); var f = Plane(p, Fahrtart.Expedition, T(1963, 6, 3), 30, a, b); p.G.SetzeBeitrag(f.Nr, b, art); while (f.Stand == Fahrtstand.Geplant) p.K.Weiter(1);
            return new[] { p.G.Konto(ruhig) - p.G.Konto(a), p.G.Konto(ruhig) - p.G.Konto(b) };
        }
        var geteilt = Weg(Beitragsart.Geteilt); var geladen = Weg(Beitragsart.Eingeladen); Console.WriteLine($"  Geteilt {geteilt[0]} und {geteilt[1]} M, eingeladen {geladen[0]} und {geladen[1]} M"); Ist.Wahr(geladen[1] < geteilt[1] - 500, "der Eingeladene zahlt nur seine Reise"); Ist.Wahr(geladen[0] > geteilt[0] + 500, "der Leiter seinen Teil mit");
    }

    [Pruefung]
    public static void Wer_krank_ist_bekommt_keinen_Lohn()
    {
        var p = Neu(leute: 10); int a = p.Dazu(Berufe.Buero, 5000), b = p.Dazu(Berufe.Buero, 5000); p.Bis(1963, 2, 1); p.K.Verteiler.Melde(new Verletzt(a, T(1963, 3, 1), 3)); p.K.Weiter(1); p.Bis(1963, 4, 1);
        Etwa(p.G.Lohn(b) * 20 / 21.7, p.G.Konto(b) - p.G.Konto(a), .08, "vier Wochen Lohn fehlen");
    }

    [Pruefung]
    public static void Das_Buchungsbuch_ueberlebt_das_Laden()
    {
        var p = Neu(spieler: true, leute: 10); p.G.BeginneMit(p.Ich, Berufe.Buero, 5000); p.Bis(1963, 4, 1); var vorher = p.G.Buchungen(p.Ich); Ist.Wahr(vorher.Count > 5, "drei Monate stehen drin"); var neu = Weltprobe.NeuGeladen(p.K, p.Wahl());
        Ist.Gleich(string.Join(", ", vorher), string.Join(", ", neu.Geld.Buchungen(p.Ich)), "Buchung für Buchung");
    }

    [Pruefung]
    public static void Fuehren_ist_nicht_ungefaehrlich()
    {
        var p = Neu(leute: 10); var fuehrer = Enumerable.Range(0, 900).Select(_ => p.Dazu(Berufe.Bergfuehrer, 5000)).ToHashSet(); int tot = 0; p.K.Verteiler.Hoere<Gestorben>("pruefung", m => { if (fuehrer.Contains(m.Wer) && m.Ursache == Todesursache.Sturz) tot++; });
        p.Bis(1968, 1, 1); Console.WriteLine($"  Von 900 Bergführern sterben in fünf Jahren {tot} beim Führen, nach dem Konzept rund 13"); Ist.Wahr(tot is >= 5 and <= 26, "0,3 % im Jahr");
    }
}
