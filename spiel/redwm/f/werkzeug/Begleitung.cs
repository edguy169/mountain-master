using System.Collections;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Begleitung(int saat)
    {
        int gefunden = 0;
        for (int s = saat; s < saat + 8 && gefunden < 3; s++)
        {
            var w = Welt.Neu(s, 300); FragtSeiten.Fragt = false; w.K.Weiter(1500);
            var k = w.K;
            var kand = k.Bestand.Lebende.Select(p => p.Nummer).FirstOrDefault(n => k.Beziehungen.HatPartner(n) && k.Fahrten.Von(n).Any(f => f.Stand == Fahrtstand.Geplant && f.Leiter == n && f.Art == Fahrtart.Expedition));
            if (kand == 0) continue;
            bool ok = w.Weiterspielen(kand); k = w.K;
            Console.WriteLine($"info Saat {s}: Wechsel {ok}, Spieler {k.Spieler} == {kand}; {string.Join(" / ", w.Fehler.Values)}");
            var fahrt = k.Fahrten.Von(kand).First(f => f.Stand == Fahrtstand.Geplant && f.Leiter == kand && f.Art == Fahrtart.Expedition);
            var bez = Thema(k, "Beziehungen"); var geld = Thema(k, "Geld");
            Setze(StandVon(k, kand), "Stand", 200000);
            int Er() => (int)Prop(bez, "Er");
            foreach (var fall in new[] { "abgesagt", "getrennt, dann abgesagt" })
            {
                var z = Feld(bez, "Z"); var bezahlt = (IDictionary)Feld(z, "Bezahlt");
                if (!k.Beziehungen.HatPartner(kand)) break;
                if (!bezahlt.Contains(fahrt.Nr)) { k.Verteiler.Schritt(() => Ruf(bez, "NimmtPartnerMit", fahrt.Nr, "ins_basislager")); }
                if (!bezahlt.Contains(fahrt.Nr)) { try { var ks = Ruf(geld, "Kosten", kand, fahrt.Ziel, fahrt.Art, fahrt.Leute.Count + 1, fahrt.Abreise, fahrt.BergBis.DayNumber - fahrt.BergAb.DayNumber + 1); Console.WriteLine($"info Kosten {Prop(ks, "Selbstkosten")}, Konto {k.Geld.Konto(kand)}, Stand {fahrt.Stand}, Leiter {fahrt.Leiter}, Er {Er()}, HabPartner {Prop(bez, "HabPartner")}"); Ruf(bez, "NimmtPartnerMit", fahrt.Nr, "ins_basislager"); Console.WriteLine($"info danach bezahlt {bezahlt.Contains(fahrt.Nr)}, Begleiter {(Feld(bez, "_begleiter") as IDictionary)!.Contains(fahrt.Nr)}, Konto {k.Geld.Konto(kand)}, Z gleich {ReferenceEquals(z, Feld(bez, "Z"))}"); } catch (Exception x) { Console.WriteLine(x.InnerException?.ToString() ?? x.ToString()); } }
                if (!bezahlt.Contains(fahrt.Nr)) { Console.WriteLine($"info Saat {s}: Partner nicht auf eigene Kosten dabei: HabPartner {Prop(bez,"HabPartner")}, dabei {fahrt.Leute.Contains(Er())}, Begleiter {(Feld(bez,"_begleiter") as IDictionary)!.Contains(fahrt.Nr)}, Posten {Ruf(Feld(bez,"K") is var kk ? Feld(kk,"Expeditionen") : null!, "PostenFuer", fahrt.Nr, Er())?.ToString() ?? "keiner"}"); break; }
                int kosten = (int)bezahlt[fahrt.Nr]!; gefunden++;
                if (fall.StartsWith("getrennt")) k.Verteiler.Schritt(() => Ruf(bez, "TrenneSpieler"));
                int vor = k.Geld.Konto(kand); int buch = k.Geld.Buchungen(kand).Count;
                var grund = Enum.Parse(Art("Platzgrund"), "KeineGenehmigung");
                k.Verteiler.Schritt(() => Ruf(k.Fahrten, "SageAb", fahrt, grund));
                var neu = k.Geld.Buchungen(kand).Skip(buch).Select(b => b.ToString()).ToList();
                Console.WriteLine($"Saat {s} Fahrt {fahrt.Nr} {fall}: für den Partner bezahlt {kosten}, Konto {vor} -> {k.Geld.Konto(kand)}, neue Buchungen: {string.Join(" | ", neu)}; noch vermerkt: {((IDictionary)Feld(Feld(bez, "Z"), "Bezahlt")).Contains(fahrt.Nr)}");
                // neue Fahrt für den zweiten Fall
                w = Welt.Neu(s, 300); w.K.Weiter(1500); k = w.K; w.Weiterspielen(kand);
                fahrt = k.Fahrten.Von(kand).First(f => f.Stand == Fahrtstand.Geplant && f.Leiter == kand && f.Art == Fahrtart.Expedition);
                bez = Thema(k, "Beziehungen"); geld = Thema(k, "Geld"); Setze(StandVon(k, kand), "Stand", 200000);
            }
        }
    }

    private static object Prop(object o, string name) => o.GetType().GetProperty(name, (System.Reflection.BindingFlags)60)!.GetValue(o)!;

    public static void Lagern(int saat)
    {
        var w = Welt.Neu(saat, 250); FragtSeiten.Fragt = false; w.K.Weiter(400);
        var k = w.K; int ich = w.Ich; var exp = Thema(k, "Expeditionen");
        var ziel = k.Fahrten.Alle.First(f => f.Art == Fahrtart.Expedition).Ziel;
        var lager = (IDictionary)Feld(exp, "_lager");
        string Lager() => lager.Contains(ich) ? string.Join(",", ((IEnumerable)lager[ich]!).Cast<object>().Select(g => $"{Feld(g, "Start")}:{Feld(g, "Kg")}")) : "nichts";
        foreach (var (geld, wahl) in new[] { (100000, "LagereEin"), (100000, "SchickHeim"), (0, "LagereEin"), (0, "SchickHeim") })
        {
            lager.Remove(ich); Setze(StandVon(k, ich), "Stand", geld); int buch = k.Geld.Buchungen(ich).Count;
            var vorher = k.Fragen.Offen.Count;
            k.Verteiler.Schritt(() => { if (wahl == "LagereEin") Ruf(exp, "LagereEin", ich, ziel, 500.0); else Ruf(exp, "SchickHeim", ich, 500.0); });
            Console.WriteLine($"{wahl} 500 kg mit {geld} M: Konto {k.Geld.Konto(ich)}, Lager {Lager()}, neue Buchungen {k.Geld.Buchungen(ich).Count - buch}, neue Fragen {k.Fragen.Offen.Count - vorher}");
        }
    }
}
