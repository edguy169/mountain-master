using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    /// <summary>Lauf wie bilanz, bis zum ersten Tag, an dem sich das Spielerkonto anders ändert als gebucht.</summary>
    public static void Sprung(int saat)
    {
        var w = Welt.Neu(saat, 250);
        while (w.K.Heute.Year < 1992)
        {
            if (!w.K.SpielerLebt) { if (!w.Weiterspielen()) return; continue; }
            var k = w.K; int ich = w.Ich; var bez = Thema(k, "Beziehungen"); var geld = Thema(k, "Geld");
            string Lage() => $"Konto {k.Geld.Konto(ich)}, eigener Stand {Feld(StandVon(k, ich), "Stand")}, KontoBei {k.Beziehungen.KontoBei(ich)}, HatPartner {k.Beziehungen.HatPartner(ich)}, Partner {k.Beziehungen.PartnerNummer(ich)}" + (k.Beziehungen.PartnerNummer(ich) is > 0 and var p ? $" (lebt {k.Bestand.Lebt(p)}, Art {k.Bestand[p].Art}, sein Stand {Feld(StandVon(k, p), "Stand")})" : "") + $", Art Spieler {k.Bestand[ich].Art}, Stand {k.Beziehungen.Stand(ich)}";
            int k0 = k.Geld.Konto(ich); var b0 = k.Geld.Buchungen(ich).ToList(); var d0 = k.Heute; var vorher = Lage(); var chronik = 0;
            var g0 = StandVon(k, ich); string Zahlen(object g) => $"Wohnung {Feld(g, "Wohnung")}, Eigen {Feld(g, "Eigen")}, Fahrzeug {Feld(g, "Fahrzeug")}, Kredite {((System.Collections.ICollection)Feld(g, "Kredite")).Count}, Sachen {((System.Collections.ICollection)Feld(g, "Sachen")).Count}, RatenOffen {Feld(g, "RatenOffen")}, Fahrten {string.Join(" ", k.Fahrten.Von(ich).Select(f => $"{f.Nr}:{f.Art}:{f.Stand}:{f.Abreise}:{f.Ziel}"))}"; var z0 = Zahlen(g0);
            w.Schritt();
            if (w.K.SpielerLebt && w.Ich == ich)
            {
                var b1 = w.K.Geld.Buchungen(ich).ToList(); foreach (var b in b0) b1.Remove(b);
                if (w.K.Geld.Konto(ich) - k0 != b1.Sum(b => b.Betrag))
                {
                    Console.WriteLine($"Buchungen vorher {b0.Count}, nachher {w.K.Geld.Buchungen(ich).Count}; letzte 6 vorher: {string.Join("; ", b0.TakeLast(6).Select(b => $"{b.Tag} {b.Was} {b.Betrag}"))}\nletzte 6 nachher: {string.Join("; ", w.K.Geld.Buchungen(ich).TakeLast(6).Select(b => $"{b.Tag} {b.Was} {b.Betrag}"))}"); Console.WriteLine("Spur: " + string.Join(" | ", w.Spur.TakeLast(8))); Console.WriteLine($"gleiches Geldfach {ReferenceEquals(g0, StandVon(w.K, ich))}, gleiche Welt {ReferenceEquals(k, w.K)}\n{z0}\n{Zahlen(StandVon(w.K, ich))}"); Console.WriteLine($"von {d0} bis {w.K.Heute}\nvorher:  {vorher}\nnachher: {Lage()}\ngebucht: {string.Join(", ", b1.Select(b => b.Was + " " + b.Betrag))}");
                    return;
                }
            }
        }
    }
}
