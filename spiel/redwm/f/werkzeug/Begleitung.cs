using System.Collections;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Begleitung(int saat)
    {
        int gefunden = 0;
        for (int s = saat; s < saat + 2; s++)
        {
            var w = Welt.Neu(s, 300); FragtSeiten.Fragt = false; w.K.Weiter(1500);
            var k = w.K;
            var kand = k.Bestand.Lebende.Select(p => p.Nummer).FirstOrDefault(n => k.Fahrten.Von(n).Any(f => f.Stand == Fahrtstand.Geplant && f.Leiter == n && f.Art == Fahrtart.Expedition));
            if (kand == 0) continue;
            bool ok = w.Weiterspielen(kand); k = w.K;
            Console.WriteLine($"info Saat {s}: Wechsel {ok}, Spieler {k.Spieler} == {kand}; {string.Join(" / ", w.Fehler.Values)}");
            var fahrt = k.Fahrten.Von(kand).First(f => f.Stand == Fahrtstand.Geplant && f.Leiter == kand && f.Art == Fahrtart.Expedition);
            Verheirate(k, kand, fahrt);
            var bez = Thema(k, "Beziehungen"); var geld = Thema(k, "Geld");
            Setze(StandVon(k, kand), "Stand", 200000);
            int Er() => (int)Prop(bez, "Er");
            foreach (var fall in new[] { "abgesagt", "getrennt, dann abgesagt" })
            {
                var z = Feld(bez, "Z"); var bezahlt = (IDictionary)Feld(z, "Bezahlt");
                if (!(bool)Prop(bez, "HabPartner")) { Console.WriteLine($"info Saat {s}: kein Partner; Stand {k.Beziehungen.Stand(kand)}, HatPartner {k.Beziehungen.HatPartner(kand)}, Er {Prop(bez, "Er")}"); break; }
                if (!bezahlt.Contains(fahrt.Nr)) { k.Verteiler.Schritt(() => Ruf(bez, "NimmtPartnerMit", fahrt.Nr, "ins_basislager")); }
                if (!bezahlt.Contains(fahrt.Nr)) { Console.WriteLine($"info Saat {s}: Partner nicht auf eigene Kosten dabei: HabPartner {Prop(bez,"HabPartner")}, dabei {fahrt.Leute.Contains(Er())}, Begleiter {(Feld(bez,"_begleiter") as IDictionary)!.Contains(fahrt.Nr)}, Posten {Ruf(Feld(bez,"K") is var kk ? Feld(kk,"Expeditionen") : null!, "PostenFuer", fahrt.Nr, Er())?.ToString() ?? "keiner"}"); break; }
                int kosten = (int)bezahlt[fahrt.Nr]!; gefunden++;
                if (fall.StartsWith("getrennt")) k.Verteiler.Schritt(() => Ruf(bez, "TrenneSpieler"));
                int vor = k.Geld.Konto(kand); int buch = k.Geld.Buchungen(kand).Count;
                var grund = Enum.Parse(Art("Platzgrund"), "KeineGenehmigung");
                k.Verteiler.Schritt(() => Ruf(k.Fahrten, "SageAb", fahrt, grund));
                var neu = k.Geld.Buchungen(kand).Skip(buch).Select(b => b.ToString()).ToList();
                Console.WriteLine($"Saat {s} Fahrt {fahrt.Nr} {fall}: für den Partner bezahlt {kosten}, Konto {vor} -> {k.Geld.Konto(kand)}, neue Buchungen: {string.Join(" | ", neu)}; noch vermerkt: {((IDictionary)Feld(Feld(bez, "Z"), "Bezahlt")).Contains(fahrt.Nr)}");
                // neue Fahrt für den zweiten Fall
                FragtSeiten.Fragt = true; w = Welt.Neu(s, 300); FragtSeiten.Fragt = false; w.K.Weiter(1500); k = w.K; w.Weiterspielen(kand); k = w.K;
                fahrt = k.Fahrten.Von(kand).First(f => f.Stand == Fahrtstand.Geplant && f.Leiter == kand && f.Art == Fahrtart.Expedition);
                Verheirate(k, kand, fahrt);
                bez = Thema(k, "Beziehungen"); geld = Thema(k, "Geld"); Setze(StandVon(k, kand), "Stand", 200000);
            }
        }
    }

    private static bool EchterPartner(MountainMaster.Kern.Karriere.Karrierewelt k, int n)
    {
        var l = Feld(Thema(k, "Beziehungen"), "_leben"); var eintrag = l.GetType().GetProperties((System.Reflection.BindingFlags)60).First(p => p.GetIndexParameters().Length == 1).GetValue(l, new object[] { n })!;
        int p = (int)Feld(eintrag, "Partner"); return p != 0 && k.Bestand.Lebt(p);
    }

    private static void Verheirate(MountainMaster.Kern.Karriere.Karrierewelt k, int ich, MountainMaster.Kern.Karriere.Fahrt f)
    {
        var l = Feld(Thema(k, "Beziehungen"), "_leben"); var index = l.GetType().GetProperties((System.Reflection.BindingFlags)60).First(p => p.GetIndexParameters().Length == 1);
        int er = k.Bestand.Lebende.Select(p => p.Nummer).First(n => n != ich && !f.Leute.Contains(n) && !k.Beziehungen.HatPartner(n) && k.Bestand.Alter(n) > 22);
        foreach (var (a, b) in new[] { (ich, er), (er, ich) }) { var e = index.GetValue(l, new object[] { a })!; Setze(e, "Partner", b); Setze(e, "Stand", Enum.Parse(Art("Familienstand"), "Verheiratet")); Setze(e, "WohntMit", true); }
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
