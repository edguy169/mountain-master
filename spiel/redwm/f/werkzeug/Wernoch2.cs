using System.Collections;
using System.Reflection;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Wernoch2(int saat, int schritte, int monate)
    {
        FragtSeiten.Fragt = false; var w = Welt.Neu(saat, 400); var k = w.K; int ich = w.Ich; for (int i = 0; i < 4000 && k.Heute.Year < 1963 + schritte && k.SpielerLebt; i++) { if (k.SpielerAmBerg is not null) k.FolgeDemBerg(k.Heute.AddDays(1)); else k.Weiter(20); } FragtSeiten.Fragt = true;
        var nah = new List<int>();
        void Nimm(IEnumerable<int> l, int n) { foreach (var x in l.Where(x => x != ich && k.Bestand.Lebt(x) && !nah.Contains(x)).Take(n)) nah.Add(x); }
        Nimm(k.Beziehungen.Freunde(ich), 3); Nimm(k.Beziehungen.Mentoren(ich), 1); Nimm(k.Beziehungen.Rivalen(ich), 1); Nimm(k.Leute.Eltern(ich), 1);
        var inFahrt = k.Fahrten.Alle.Where(f => f.Stand == Fahrtstand.Geplant).SelectMany(f => f.Leute).Where(x => x != ich).Distinct().ToList();
        Nimm(inFahrt.Where((x, i) => i % 5 == 0), 15);
        foreach (var v in k.Expeditionen.Vereine) Nimm(new[] { v.Organisator }, 1);
        var partnerTr = k.Bestand.Lebende.Select(p => p.Nummer).Where(x => x != ich && k.Beziehungen.HatPartner(x)).Take(6).ToList(); Nimm(partnerTr, 6);
        Console.WriteLine($"info\tHeute {k.Heute:yyyy-MM-dd}, Fahrten geplant {k.Fahrten.Alle.Count(f => f.Stand == Fahrtstand.Geplant)}, Leute darauf {inFahrt.Count}, Vereinsfahrten {k.Expeditionen.Vereine.Count}, sterben {nah.Count}");
        var namen = nah.ToDictionary(x => x, x => k.Bestand[x].Kletterer.Name);
        var doppelteNamen = k.Bestand.Alle.GroupBy(p => p.Kletterer.Name).Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet();
        long postAb = k.Ruhm.Post.Count > 0 ? k.Ruhm.Post.Max(n => n.Nr) : 0; int tagebuchAb = k.Beziehungen.Tagebuch.Count;
        var tagTod = k.Heute;
        foreach (var x in nah) k.Verteiler.Schritt(() => k.Leute.Stirbt(x, Todesart.Unfall));
        var tot = nah.ToHashSet();
        var funde = new SortedDictionary<string, (int n, string bsp)>();
        void F(string was, string bsp) { funde[was] = funde.TryGetValue(was, out var v) ? (v.n + 1, v.bsp) : (1, bsp); }
        int pruefungen = 0, fahrtenGeprueft = 0, listen = 0;
        var vorher = new HashSet<string>();
        void Pruefe(string wann)
        {
            pruefungen++;
            var alleTot = k.Bestand.Alle.Where(p => !k.Bestand.Lebt(p.Nummer)).Select(p => p.Nummer).ToHashSet();
            foreach (var f in k.Fahrten.Alle.Where(f => f.Stand == Fahrtstand.Geplant))
            {
                fahrtenGeprueft++;
                foreach (var x in f.Leute.Where(alleTot.Contains)) F("geplante Fahrt mit Totem", $"{wann}: Fahrt {f.Nr} Person {x} ({f.Art})");
                if (alleTot.Contains(f.Leiter)) F("geplante Fahrt mit totem Leiter", $"{wann}: Fahrt {f.Nr} Leiter {f.Leiter}");
                foreach (var (wer, posten) in k.Expeditionen.Von(f.Nr) is { } a ? Posten(k, f.Nr) : new()) if (alleTot.Contains(wer)) F("Posten an Toten", $"{wann}: Fahrt {f.Nr} {wer} {posten}");
            }
            foreach (var p in k.Bestand.Lebende)
            {
                listen++;
                int x = p.Nummer;
                if (k.Beziehungen.PartnerNummer(x) is var pn && pn > 0 && alleTot.Contains(pn)) F("Partner ist tot", $"{wann}: {x} -> {pn}");
                foreach (var y in k.Beziehungen.Freunde(x).Where(alleTot.Contains)) F("Freundesliste mit Totem", $"{wann}: {x} -> {y}");
                foreach (var y in k.Beziehungen.Bekannte(x).Where(alleTot.Contains)) F("Bekanntenliste mit Totem", $"{wann}: {x} -> {y}");
                foreach (var y in k.Beziehungen.Mentoren(x).Where(alleTot.Contains)) F("Mentorenliste mit Totem", $"{wann}: {x} -> {y}");
                foreach (var y in k.Beziehungen.Schuetzlinge(x).Where(alleTot.Contains)) F("Schützlingsliste mit Totem", $"{wann}: {x} -> {y}");
                foreach (var y in k.Beziehungen.Rivalen(x).Where(alleTot.Contains)) F("Rivalenliste mit Totem", $"{wann}: {x} -> {y}");
            }
            if (k.SpielerLebt)
            {
                foreach (var v in k.Expeditionen.Vereine) { if (alleTot.Contains(v.Organisator)) F("Vereinsfahrt mit totem Organisator", $"{wann}: {v.Kennung} {v.Organisator} {v.Ziel}"); }
                foreach (var ziel in new[] { "OBJ_HIMALAYA_EVEREST", "OBJ_ALPS_MONT_BLANC_MASSIF_GRANDES_JORASSES" })
                {
                    var von = k.Heute.AddDays(200);
                    foreach (var m in k.Planung.WerKaemeMit(ich, ziel, "", von, von.AddDays(20))) if (alleTot.Contains(m.Wer)) F("wer käme mit: Toter", $"{wann}: {m.Wer}");
                    foreach (var y in k.Planung.WenFragen(ich, ziel, "", von, von.AddDays(20))) if (alleTot.Contains(y)) F("wen fragen: Toter", $"{wann}: {y}");
                }
                foreach (var v in k.Planung.Vorschlaege(ich, 5)) foreach (var y in v.Mit.Where(alleTot.Contains)) F("Tourvorschlag mit Totem", $"{wann}: {y} {v.Ziel}");
                foreach (var nf in k.Ruhm.Nachfolger) if (nf.Wer > 0 && alleTot.Contains(nf.Wer)) F("Nachfolger tot", $"{wann}: {nf.Wer}");
            }
        }
        Pruefe("gleich nach dem Tod");
        for (int m = 1; m <= monate && k.SpielerLebt; m++)
        {
            var bis = k.Heute.AddDays(30);
            for (int i = 0; i < 40 && k.Heute < bis && k.SpielerLebt; i++)
            {
                foreach (var q in k.Fragen.Offen.ToArray())
                {
                    foreach (var (dx, n) in namen) if (!doppelteNamen.Contains(n) && (q.Von == dx || q.Text.Werte.Values.Contains(n))) F($"neue Frage nennt Toten: {q.Art} {q.Text.Schluessel}", $"{k.Heute:yyyy-MM-dd}: {dx} von={q.Von}");
                    k.Verteiler.Schritt(() => { if (k.Fragen.Offen.Any(x => x.Nr == q.Nr)) k.Fragen.Beantworte(q.Nr, q.Vorschlag); });
                }
                if (k.SpielerAmBerg is not null) k.FolgeDemBerg(k.Heute.AddDays(1)); else k.Weiter((bis.DayNumber - k.Heute.DayNumber) is var r && r > 0 ? r : 1);
            }
            Pruefe($"Monat {m}");
        }
        foreach (var n in k.Ruhm.Post.Where(n => n.Nr > postAb && n.Tag > tagTod.AddDays(30)))
            foreach (var (dx, name) in namen) if (!doppelteNamen.Contains(name) && (n.VonWem == dx || n.Text.Werte.Values.Contains(name))) F($"Post nennt Toten: {n.Art} {n.Text.Schluessel}", $"{n.Tag:yyyy-MM-dd}: {dx} vonWem={n.VonWem}");
        foreach (var t in k.Beziehungen.Tagebuch.Skip(tagebuchAb).Where(t => t.Tag > tagTod.AddDays(30)))
            foreach (var (dx, name) in namen) if (!doppelteNamen.Contains(name) && (t.Wer == dx || t.Text.Werte.Values.Contains(name))) F($"Tagebuch nennt Toten: {t.Text.Schluessel}", $"{t.Tag:yyyy-MM-dd}: {dx}");
        Console.WriteLine($"info\tHeute {k.Heute:yyyy-MM-dd}, lebt {k.SpielerLebt}, Prüfrunden {pruefungen}, geplante Fahrten angesehen {fahrtenGeprueft}, Personen-Durchgänge {listen}, Post neu {k.Ruhm.Post.Count(n => n.Nr > postAb)}, Tagebuch neu {k.Beziehungen.Tagebuch.Count - tagebuchAb}");
        foreach (var (was, v) in funde) Console.WriteLine($"fund\t{was}\t{v.n}\t{v.bsp}");
    }

    private static List<(int Wer, Aufgabe Posten)> Posten(Karrierewelt k, int fahrt)
    {
        var t = Thema(k, "Expeditionen"); var m = t.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).First(m => m.ReturnType == typeof(IReadOnlyList<(int Wer, Aufgabe Posten)>));
        return ((IReadOnlyList<(int Wer, Aufgabe Posten)>)m.Invoke(t, new object[] { fahrt })!).ToList();
    }
}
