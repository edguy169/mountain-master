using System.Collections;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    /// <summary>Spielt Karrieren und rechnet nach jedem Schritt nach, ob die Bestände zueinander passen.</summary>
    public static void Bilanz(int saat, int sekunden)
    {
        var uhr = System.Diagnostics.Stopwatch.StartNew();
        var funde = new SortedDictionary<string, (int N, string Bsp)>(); var geprueft = new SortedDictionary<string, long>();
        var tot = new HashSet<int>(); int leute = 0; int runde = 0;
        var w = Welt.Neu(saat, 250);
        void Pruefe(string regel, bool gut, Func<string> bsp)
        {
            geprueft[regel] = geprueft.GetValueOrDefault(regel) + 1;
            if (gut) return;
            var alt = funde.GetValueOrDefault(regel);
            funde[regel] = (alt.N + 1, alt.N == 0 ? $"Saat {w.Saat} am {w.K.Heute} Spieler {w.Ich}: {bsp()}" : alt.Bsp);
        }
        while (uhr.Elapsed.TotalSeconds < sekunden)
        {
            if (w.K.Heute.Year >= 1992 || (!w.K.SpielerLebt && !w.Weiterspielen())) { saat += 100; w = Welt.Neu(saat, 250); tot.Clear(); leute = 0; }
            if (w.K.SpielerLebt) { int ich0 = w.Ich, k0 = w.K.Geld.Konto(ich0); var b0 = w.K.Geld.Buchungen(ich0).ToList(); var d0 = w.K.Heute;
                try { w.Schritt(); } catch (Exception e) { Console.WriteLine($"Absturz Saat {saat} am {w.K.Heute}: {e.GetType().Name} {e.Message}"); saat += 100; w = Welt.Neu(saat, 250); tot.Clear(); leute = 0; continue; }
                if (w.K.SpielerLebt && w.Ich == ich0)
                {
                    var b1 = w.K.Geld.Buchungen(ich0).ToList(); foreach (var b in b0) b1.Remove(b);
                    int summe = b1.Sum(b => b.Betrag), jetzt = w.K.Geld.Konto(ich0);
                    Pruefe("Geld: Kontoänderung des Spielers gleich Summe der neuen Buchungen", jetzt - k0 == summe, () => $"von {d0} bis {w.K.Heute}: Konto {k0} -> {jetzt}, gebucht {summe}: {string.Join(", ", b1.Select(b => b.Was + " " + b.Betrag))}");
                } }
            else try { w.Schritt(); } catch { saat += 100; w = Welt.Neu(saat, 250); tot.Clear(); leute = 0; continue; }
            if (++runde % 3 != 0) continue;
            var k = w.K; var geld = Thema(k, "Geld"); var kassen = (IDictionary)Feld(geld, "_kassen");
            var alle = k.Bestand.Alle.ToArray();
            Pruefe("Leute: es wird niemand weniger", alle.Length >= leute, () => $"{leute} -> {alle.Length}"); leute = alle.Length;
            Pruefe("Leute: jede Nummer einmal", alle.Select(p => p.Nummer).Distinct().Count() == alle.Length, () => "doppelt");
            foreach (var p in alle) { if (tot.Contains(p.Nummer)) Pruefe("Leute: Tote bleiben tot", !p.Lebt, () => $"Mensch {p.Nummer} lebt wieder"); if (!p.Lebt) tot.Add(p.Nummer); }
            var fahrten = k.Fahrten.Alle.ToDictionary(f => f.Nr);
            foreach (var gruppe in fahrten.Values.Where(f => f.Stand == Fahrtstand.Geplant && f.Art != Fahrtart.Klettergarten).SelectMany(f => f.Leute.Select(n => (n, f))).GroupBy(x => x.n))
            {
                var l = gruppe.Select(x => x.f).OrderBy(f => f.Abreise).ToArray();
                for (int i = 1; i < l.Length; i++) Pruefe("Plätze: niemand auf zwei Fahrten zur selben Zeit", l[i].Abreise >= l[i - 1].Rueckkehr, () => $"Mensch {gruppe.Key}: Fahrt {l[i - 1].Nr} {l[i - 1].Art} {l[i - 1].Abreise}..{l[i - 1].Rueckkehr} und Fahrt {l[i].Nr} {l[i].Art} {l[i].Abreise}..{l[i].Rueckkehr}");
            }
            foreach (var p in alle) if (p.Lebt && k.Beziehungen.PartnerNummer(p.Nummer) is > 0 and var pn && k.Bestand.Finde(pn) is { } pp)
            {
                Pruefe("Leute: der Partner lebt", pp.Lebt, () => $"Mensch {p.Nummer} Partner {pn}");
                if (pp.Lebt && k.Beziehungen.PartnerNummer(pn) != 0) Pruefe("Leute: Partnerschaft ist gegenseitig", k.Beziehungen.PartnerNummer(pn) == p.Nummer, () => $"Mensch {p.Nummer} -> {pn} -> {k.Beziehungen.PartnerNummer(pn)}");
            }
            foreach (var f in fahrten.Values)
            {
                Pruefe("Plätze: niemand doppelt in einer Fahrt", f.Leute.Distinct().Count() == f.Leute.Count, () => $"Fahrt {f.Nr} {string.Join(",", f.Leute)}");
                if (f.Stand == Fahrtstand.Geplant)
                {
                    Pruefe("Plätze: Leiter ist dabei", f.Leute.Contains(f.Leiter), () => $"Fahrt {f.Nr} Leiter {f.Leiter} Leute {string.Join(",", f.Leute)}");
                    Pruefe("Plätze: keine Toten in geplanten Fahrten", f.Leute.All(k.Bestand.Lebt), () => $"Fahrt {f.Nr} ab {f.Abreise}: tot {string.Join(",", f.Leute.Where(x => !k.Bestand.Lebt(x)))}");
                    Pruefe("Plätze: geplante Fahrt liegt nicht in der Vergangenheit", f.Abreise >= k.Heute, () => $"Fahrt {f.Nr} ab {f.Abreise}");
                }
            }
            foreach (DictionaryEntry e in kassen)
            {
                int nr = (int)e.Key; var kasse = e.Value!; var f = fahrten.GetValueOrDefault(nr);
                Pruefe("Geld: keine Kasse ohne Fahrt", f is not null && f.Stand is not (Fahrtstand.Vorbei), () => $"Kasse {nr}, Fahrt {(f is null ? "fehlt" : f.Stand.ToString())}");
                foreach (var z in (IEnumerable)Feld(kasse, "Topf")) Pruefe("Geld: Topfrest zwischen null und Zusage", (int)Feld(z, "Rest") >= 0 && (int)Feld(z, "Rest") <= (int)Feld(z, "Betrag"), () => $"Fahrt {nr} {Feld(z, "Geber")} {Feld(z, "Rest")}/{Feld(z, "Betrag")}");
                if (f is null || f.Stand != Fahrtstand.Geplant) continue;
                var gezahlt = ((IDictionary)Feld(kasse, "Gezahlt")).Keys.Cast<int>().ToArray();
                Pruefe("Geld: gezahlt haben nur Leute, die mitfahren", gezahlt.All(f.Leute.Contains), () => $"Fahrt {nr} gezahlt {string.Join(",", gezahlt)} Leute {string.Join(",", f.Leute)}");
                Pruefe("Geld: Vertragsanteil nur bei Zahlern", ((IDictionary)Feld(kasse, "AusVertrag")).Keys.Cast<int>().All(x => gezahlt.Contains(x) || !k.Bestand.Lebt(x)), () => { var av = (IDictionary)Feld(kasse, "AusVertrag"); return $"Fahrt {nr} {f.Art} ab {f.Abreise}: aus Vertrag {string.Join(",", av.Keys.Cast<int>().Select(x => $"{x}={av[x]}(lebt {k.Bestand.Lebt(x)}, dabei {f.Leute.Contains(x)})"))} gezahlt {string.Join(",", gezahlt)} Spieler dabei {f.Leute.Contains(w.Ich)}"; });
            }
            foreach (var v in ((IDictionary)Feld(geld, "_vertraege")).Values)
            {
                int wer = (int)Feld(v, "Wer");
                Pruefe("Verträge: Rest und Vorgriff nicht negativ und nicht über dem Beitrag", (int)Feld(v, "Rest") >= 0 && (int)Feld(v, "Rest") <= (int)Feld(v, "Beitrag") && (int)Feld(v, "Vorgriff") >= 0 && (int)Feld(v, "Vorgriff") <= (int)Feld(v, "Beitrag"), () => $"Vertrag {Feld(v, "Nr")} Rest {Feld(v, "Rest")} Vorgriff {Feld(v, "Vorgriff")} Beitrag {Feld(v, "Beitrag")}");
                Pruefe("Verträge: keine Verträge von Toten", k.Bestand.Lebt(wer), () => $"Vertrag {Feld(v, "Nr")} Mensch {wer}");
            }
            foreach (var p in alle)
            {
                if (!p.Lebt) continue;
                object g; try { g = StandVon(k, p.Nummer); } catch { continue; }
                var frei = ((IEnumerable)Feld(g, "Frei")).Cast<object>().ToArray(); var weg = (IDictionary)Feld(g, "UrlaubWeg");
                Pruefe("Urlaub: Rest nie negativ", k.Geld.Urlaubsrest(p.Nummer, k.Heute.Year) >= 0, () => $"Mensch {p.Nummer}");
                foreach (var jahr in frei.Where(x => (DateOnly)Feld(x, "Von") >= k.Heute).SelectMany(x => ((IEnumerable)Feld(x, "Urlaub")).Cast<(int Jahr, int Tage)>()).Where(u => u.Jahr >= k.Heute.Year).GroupBy(u => u.Jahr))
                { int gebucht = jahr.Sum(u => u.Tage), gezaehlt = weg.Contains(jahr.Key) ? (int)weg[jahr.Key]! : 0; Pruefe("Urlaub: gebuchte bezahlte Tage sind alle gezählt", gezaehlt >= gebucht, () => $"Mensch {p.Nummer} Jahr {jahr.Key}: gebucht {gebucht}, gezählt {gezaehlt}, Beruf {Feld(g, "Beruf")} seit {Feld(g, "BerufSeit")} frei {string.Join(" ", frei.Select(x => $"{Feld(x, "Von")}..{Feld(x, "Bis")}(F{Feld(x, "Fahrt")})"))} Buchungen {string.Join("; ", k.Geld.Buchungen(p.Nummer).TakeLast(14).Select(b => b.ToString()))}"); }
                foreach (var x in frei)
                {
                    int fnr = (int)Feld(x, "Fahrt"); if (fnr == 0) continue;
                    var f = fahrten.GetValueOrDefault(fnr);
                    Pruefe("Urlaub: frei für eine Fahrt nur, wer mitfährt", f is not null && (f.Leute.Contains(p.Nummer) || f.Stand != Fahrtstand.Geplant), () => $"Mensch {p.Nummer} hat frei für Fahrt {fnr} ({(f is null ? "gibt es nicht" : f.Stand + ", ab " + f.Abreise + ", Leute " + string.Join(",", f.Leute))})");
                    if (f is not null && f.Stand == Fahrtstand.Geplant) Pruefe("Urlaub: Zeitraum passt zur Fahrt", (DateOnly)Feld(x, "Von") == f.Abreise, () => $"Mensch {p.Nummer} Fahrt {fnr} frei ab {Feld(x, "Von")}, Abreise {f.Abreise}");
                }
                foreach (var kr in (IEnumerable)Feld(g, "Kredite")) Pruefe("Schulden: Raten nicht über die Laufzeit hinaus", (int)Feld(kr, "Bezahlt") <= 12 * (int)Feld(kr, "Jahre") && (int)Feld(kr, "Betrag") >= 0, () => $"Mensch {p.Nummer}");
                Pruefe("Schulden: offene Raten nicht negativ", (int)Feld(g, "RatenOffen") >= 0, () => $"Mensch {p.Nummer} {Feld(g, "RatenOffen")}");
                var sachen = ((IEnumerable)Feld(g, "Sachen")).Cast<object>().ToArray();
                Pruefe("Ausrüstung: nie zweimal dasselbe Stück", sachen.Distinct().Count() == sachen.Length, () => $"Mensch {p.Nummer}");
            }
        }
        Console.WriteLine($"Saat bis {saat}, {runde} Schritte, {uhr.Elapsed.TotalSeconds:0} s");
        foreach (var (regel, n) in geprueft) Console.WriteLine($"{regel}\tgeprüft {n}\tverletzt {funde.GetValueOrDefault(regel).N}\t{funde.GetValueOrDefault(regel).Bsp}");
    }
}
