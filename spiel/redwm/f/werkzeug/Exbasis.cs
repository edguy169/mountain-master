using System.Collections;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    // Nach der Trennung: fährt die Ex als Begleitung im Basislager weiter mit?
    public static void Exbasis(int saat)
    {
        for (int s = saat; s < saat + 6; s++)
        {
            var w = Welt.Neu(s, 300); FragtSeiten.Fragt = false; w.K.Weiter(1500); var k = w.K;
            var kand = k.Bestand.Lebende.Select(p => p.Nummer).FirstOrDefault(n => k.Fahrten.Von(n).Any(f => f.Stand == Fahrtstand.Geplant && f.Leiter == n && f.Art == Fahrtart.Expedition));
            if (kand == 0 || !w.Weiterspielen(kand)) continue; k = w.K;
            var fahrt = k.Fahrten.Von(kand).First(f => f.Stand == Fahrtstand.Geplant && f.Leiter == kand && f.Art == Fahrtart.Expedition);
            Verheirate(k, kand, fahrt); var bez = Thema(k, "Beziehungen"); Setze(StandVon(k, kand), "Stand", 200000);
            if (!(bool)Prop(bez, "HabPartner")) continue; int er = (int)Prop(bez, "Er");
            k.Verteiler.Schritt(() => Ruf(bez, "NimmtPartnerMit", fahrt.Nr, "ins_basislager"));
            var beg = (IDictionary)Feld(bez, "_begleiter")!; bool begleitet = beg.Contains(fahrt.Nr), posten = fahrt.Leute.Contains(er) || k.Expeditionen.ImBasislager(fahrt.Nr).Any(p => p.Wer == er);
            if (!begleitet) { Console.WriteLine($"info\tSaat {s}: nicht mitgenommen"); continue; }
            k.Verteiler.Schritt(() => Ruf(bez, "TrenneSpieler"));
            var team = fahrt.Leute.Where(x => x != er).ToArray(); int vor = team.Count(x => k.Beziehungen.Bekannte(er).Contains(x));
            bool unterwegs = false;
            for (int i = 0; i < 900 && k.SpielerLebt && fahrt.Stand is not (Fahrtstand.Vorbei or Fahrtstand.Geplatzt); i++)
            {
                if (k.SpielerAmBerg is not null) k.FolgeDemBerg(k.Heute.AddDays(1)); else k.Weiter(3);
                if (fahrt.Stand == Fahrtstand.AmBerg) unterwegs |= k.Expeditionen.ImBasislager(fahrt.Nr).Any(p => p.Wer == er);
            }
            Console.WriteLine($"fall\tSaat {s}\tFahrt {fahrt.Nr}\tEx {er}\tmit Posten {posten}\tnach der Trennung noch Begleitung {begleitet}\tFahrt am Ende {fahrt.Stand}\tEx im Basislager waehrend der Fahrt {unterwegs}\tEx kennt vom Team vorher {vor}, nachher {team.Count(x => k.Beziehungen.Bekannte(er).Contains(x))} von {team.Length}");
        }
    }
}
