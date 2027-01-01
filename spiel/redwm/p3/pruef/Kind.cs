using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Ruhm;
using MountainMaster.Tests.Karriere;
namespace Pruef;

// Lange spielen, bis ein Kind erwachsen ist, dann mit dem Kind weiter.
public static class Kind
{
    const System.Reflection.BindingFlags F = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
    static void Gebaere(Karrierewelt k, Random r)
    {
        var t = k.Beziehungen.GetType(); var leben = t.GetField("_leben", F)!.GetValue(k.Beziehungen)!; var idx = leben.GetType().GetProperty("Item")!;
        int ich = k.Spieler; object l = idx.GetValue(leben, new object[] { ich })!;
        if (k.Beziehungen.PartnerNummer(ich) == 0)
        {
            bool frau = k.Bestand[ich].Kletterer.Frau;
            var x = k.Bestand.Lebende.Where(p => p.Nummer != ich && p.Kletterer.Frau != frau && k.Beziehungen.PartnerNummer(p.Nummer) == 0 && k.Bestand.Alter(p.Nummer) is >= 20 and <= 40).Select(p => p.Nummer).ToArray();
            try { Bau.Schritt(k, () => t.GetMethod("WerdenPaar", F)!.Invoke(k.Beziehungen, new object[] { ich, x[r.Next(x.Length)], false })); } catch (Exception e) { Affe.Fehler("paar", e); }
        }
        Bau.Schritt(k, () => t.GetMethod("BekommtKind", F)!.Invoke(k.Beziehungen, new[] { (object)ich, l }));
    }
    static void Altern(Karrierewelt k)
    {
        var liste = (System.Collections.IList)k.Ruhm.GetType().GetField("_kinder", F)!.GetValue(k.Ruhm)!;
        for (int i = 0; i < liste.Count; i++) { var alt = liste[i]!; var tp = alt.GetType(); int nr = (int)tp.GetProperty("Nummer")!.GetValue(alt)!; int wer = (int)tp.GetProperty("Wer")!.GetValue(alt)!;
            liste[i] = Activator.CreateInstance(tp, F | System.Reflection.BindingFlags.CreateInstance, null, new object[] { nr, k.Heute.AddYears(-19).DayNumber, wer }, null); }
    }
    public static void Lauf()
    {
        for (long saat = Start.Zahl("--ab", 1); saat < Start.Zahl("--ab", 1) + Start.Zahl("--zahl", 3); saat += Start.Zahl("--schritt", 1))
        {
            var k = Bau.Neu(saat, 100, "familie"); var p = new Pruefer(k, saat); var uhr = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                var r = new Random((int)saat);
                for (int w = 0; w < 30 && k.SpielerLebt; w++) { Affe.Woche(k, r, "familie"); k.Weiter(7); }
                if (!k.SpielerLebt) continue;
                Gebaere(k, r);
                for (int w = 0; w < 20 + r.Next(60) && k.SpielerLebt; w++) { Affe.Woche(k, r, "familie"); k.Weiter(7); }
                if (!k.SpielerLebt) continue;
                Altern(k);
                if (saat % 2 == 0) k.Leute.Stirbt(k.Spieler, Todesart.Krankheit); else for (int i = 0; i < 100 && !k.Ruhm.HoereAuf(); i++) k.Weiter(7);
                k.Weiter(1); k.Weiter(1);
                Console.WriteLine($"saat {saat}: {k.Heute:yyyy-MM-dd} lebt {k.SpielerLebt} stand {k.Ruhm.Stand(k.Spieler)} nachfolger {k.Ruhm.Nachfolger.Count} partner {k.Beziehungen.PartnerNummer(k.Spieler)} {uhr.Elapsed.TotalSeconds:0}s");
                if (k.Ruhm.Nachfolger.Count == 0 || !Weiterspielen.Geht(k.Kern)) continue;
                int alt = k.Spieler; var n = k.Ruhm.Nachfolger[0]; int partner = k.Beziehungen.PartnerNummer(alt);
                var vorher = k.Fahrten.Alle.Where(f => f.Leute.Contains(alt) && f.Stand is not (Fahrtstand.Vorbei or Fahrtstand.Geplatzt)).Select(f => f.Nr).ToArray();
                k = Weiterspielen.MitKind(k.Kern, n.Nummer); int ich = k.Spieler; p.Neu(k); p.NachWechsel(alt, "kind");
                int pn = k.Beziehungen.PartnerNummer(ich);
                Console.WriteLine($"  Kind {ich} alter {n.Alter} partner {pn}; alter Spieler {alt} lebt {k.Bestand.Lebt(alt)}; Partner des Alten {partner}; in Fahrten {k.Fahrten.Von(ich).Count()}; Geld {k.Geld.Konto(ich)}; Fragen {k.Fragen.Offen.Count}; Post {k.Ruhm.Post.Count}; Jahresplan {k.Planung.Jahresplan(ich).Count()}; Kinder-Nachfolger danach {k.Ruhm.Nachfolger.Count}");
                var ab = k.Heute; var zahl = 0;
                while (k.SpielerLebt && k.Heute < ab.AddYears(5) && uhr.Elapsed.TotalMinutes < 8)
                {
                    foreach (var q in k.Fragen.Offen.ToArray()) { if (zahl++ < 12) Console.WriteLine($"    Frage {q.Art} Zahl {q.Zahl} nach {k.Heute.DayNumber - ab.DayNumber} Tagen"); k.Fragen.Beantworte(q.Nr, q.Vorschlag); }
                    var vor = k.Heute; k.Weiter(1); if (k.Heute != vor) p.Tag(); if (Start.Opt("--konto") != null && k.SpielerLebt && k.Geld.Konto(k.Spieler) < 0) { Console.WriteLine($"    MINUS {k.Heute:yyyy-MM-dd} {k.Geld.Konto(k.Spieler)}: " + string.Join("; ", k.Geld.Buchungen(k.Spieler).TakeLast(8).Select(b => $"{b.Tag:MM-dd} {b.Was} {b.Betrag}"))); break; }
                }
                Console.WriteLine($"  Ende {k.Heute:yyyy-MM-dd} lebt {k.SpielerLebt}");
            }
            catch (Exception e) { Affe.Fehler("kind saat " + saat, e); }
        }
        Pruefer.Ausgabe();
        foreach (var (w, (z, d)) in Affe.Abstuerze) Console.WriteLine($"{z}x ABSTURZ {w}\n{d.Substring(0, Math.Min(900, d.Length))}");
    }
}
