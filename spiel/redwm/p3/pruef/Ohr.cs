using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
namespace Pruef;

// Lange Laeufe: jeden Uebergang mitzaehlen und gleich nach dem Schritt pruefen.
public static class Ohr
{
    sealed class Hoert : Thema { public override string Kennung => "ohr"; public readonly List<Meldung> Neu = new(); protected override void Verbinde() => Auf<Meldung>(Neu.Add); }
    public static void Lauf()
    {
        var zahl = new SortedDictionary<string, int>(); var funde = new SortedDictionary<string, (int, string)>(); var uhr = System.Diagnostics.Stopwatch.StartNew(); int max = Start.Zahl("--min", 30);
        void Z(string s) => zahl[s] = zahl.GetValueOrDefault(s) + 1;
        void Fund(string w, string d) { var a = funde.GetValueOrDefault(w); funde[w] = (a.Item1 + 1, a.Item2 ?? d); }
        var grund = Bau.Wahl;
        for (long saat = Start.Zahl("--ab", 1); uhr.Elapsed.TotalMinutes < max && saat < Start.Zahl("--ab", 1) + Start.Zahl("--zahl", 10); saat++)
        {
            Hoert? o = null; Bau.Wahl = grund.Und(() => o = new Hoert());
            var l = Bau.Leben[saat % Bau.Leben.Length]; var r = new Random((int)saat); var k = Bau.Neu(saat, 120, l); var ende = new DateOnly(Start.Zahl("--bis", 1985), 1, 1); var beginn = System.Diagnostics.Stopwatch.StartNew();
            var offen = new List<(DateOnly Tag, int Wer)>(); var tot = new Dictionary<int, string>(); var leiterDamals = new Dictionary<int, int>(); var letzter = "";
            try
            {
                while (k.Heute < ende && k.SpielerLebt && uhr.Elapsed.TotalMinutes < max && beginn.Elapsed.TotalMinutes < Start.Zahl("--je", 5))
                {
                    Affe.Woche(k, r, l);
                    for (int t = 0; t < 7; t++)
                    {
                        var vor = k.Heute; k.Weiter(1); var neu = o!.Neu.ToArray(); o.Neu.Clear(); if (!k.SpielerLebt) break;
                        foreach (var gs in neu.OfType<Gestorben>()) tot.TryAdd(gs.Wer, k.Heute.ToString("yyyy-MM-dd") + " " + gs.Art);
                        foreach (var m in neu)
                        {
                            var n = m.GetType().Name; Z(n);
                            switch (m)
                            {
                                case Geheiratet g when g.Partner > 0: if (k.Bestand.Lebt(g.Wer) && k.Bestand.Lebt(g.Partner) && k.Beziehungen.PartnerNummer(g.Wer) != g.Partner && !neu.OfType<Getrennt>().Any()) Fund("geheiratet, aber nicht Partner", $"saat {saat} {k.Heute}"); break;
                                case Zusammengezogen z when z.Partner > 0: if (k.Bestand.Lebt(z.Partner) && k.Bestand.Lebt(z.Wer) && k.Beziehungen.PartnerNummer(z.Partner) != z.Wer && !neu.OfType<Getrennt>().Any()) Fund("zusammengezogen, Partner einseitig", $"saat {saat}"); break;
                                case Getrennt g when g.Partner > 0: if (k.Beziehungen.PartnerNummer(g.Wer) == g.Partner && !neu.Any(x => x is Zusammengekommen)) Fund("getrennt, aber noch Partner", $"saat {saat} {k.Heute}"); break;
                                case VertragBeendet v: if (k.Bestand.Lebt(v.Wer) && k.Geld.Vertraege(v.Wer).Any(x => x.ToString()!.Contains(v.Name) && x.ToString()!.Contains(v.Geber.ToString())) && !neu.OfType<VertragGeschlossen>().Any()) Fund("beendeter Vertrag laeuft weiter", $"saat {saat} {v.Name} " + string.Join(";", k.Geld.Vertraege(v.Wer))); break;
                                case KarriereGeaendert g: Z($"Karriere {g.Alt}->{g.Neu}" + (g.Wer == k.Spieler ? " (ich)" : "")); break;
                                case FahrtBeginnt b:
                                    foreach (var w in b.Fahrt.Leute) { if (!k.Bestand.Lebt(w) && !neu.OfType<Gestorben>().Any(x => x.Wer == w)) Fund("Toter faehrt los", $"saat {saat} Fahrt {b.Fahrt.Nr} {b.Fahrt.Art} {b.Fahrt.Von} heute {k.Heute:yyyy-MM-dd} wer {w} gestorben {tot.GetValueOrDefault(w)} im selben Schritt {neu.OfType<Gestorben>().Any(x => x.Wer == w)} Stand jetzt {b.Fahrt.Stand} noch dabei {b.Fahrt.Leute.Contains(w)} leute {b.Fahrt.Leute.Count}"); if (w == k.Spieler && k.Ruhm.Stand(w) == Karrierestand.Rente) Fund("Spieler in Rente faehrt los", $"saat {saat} {b.Fahrt.Nr}"); }
                                    if (b.Fahrt.Art == Fahrtart.Expedition) { Z("Expedition faehrt los"); if (!k.Expeditionen.DarfLos(b.Fahrt.Nr)) { var hf = (System.Collections.IDictionary)k.Expeditionen.GetType().GetField("_heimlich", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(k.Expeditionen)!; if (!hf.Contains(b.Fahrt.Nr)) Fund("Expedition faehrt ohne Genehmigung und nicht heimlich los" + (leiterDamals.GetValueOrDefault(b.Fahrt.Nr) != b.Fahrt.Leiter ? ", Leiter gewechselt" : ", gleicher Leiter"), $"saat {saat} {k.Heute:yyyy-MM-dd} Fahrt {b.Fahrt.Nr} {b.Fahrt.Ziel} von {b.Fahrt.Von} gen {k.Expeditionen.Genehmigung(b.Fahrt.Leiter, b.Fahrt.Ziel, b.Fahrt.Abreise, b.Fahrt.Leute.Count).Stand}"); else Z("Expedition heimlich los"); } } break;
                                case BebenInDerGegend e: foreach (var w in e.Tote) if (k.Bestand.Lebt(w)) Fund("Bebentoter lebt", $"saat {saat} {w}"); break;
                                case Zwischenfall e: foreach (var w in e.Tote) if (k.Bestand.Lebt(w)) Fund("Toter aus Zwischenfall lebt", $"saat {saat} {w}"); break;
                                case GenehmigungEntschieden e: Z(e.Erteilt ? "Genehmigung ja" : "Genehmigung nein"); break;
                                case FahrtGeplant fg: leiterDamals[fg.Fahrt.Nr] = fg.Fahrt.Leiter; break;
                                case BleibtDort b: offen.Add((k.Heute, b.Wer)); break;
                                case NichtDabei nd: Z("NichtDabei " + nd.Grund + (nd.Wer == k.Spieler ? " (ich)" : "")); break;
                                case FahrtGeplatzt fp: Z("Geplatzt " + fp.Grund); break;
                            }
                        }
                        if (Start.Opt("--fahrt") != null && k.Fahrten.Finde(Start.Zahl("--fahrt", 0)) is { } sf) { var g = k.Expeditionen.Genehmigung(sf.Leiter, sf.Ziel, sf.Abreise, sf.Leute.Count); var stand = $"{sf.Stand} {sf.Art} von {sf.Von} ziel {sf.Ziel[^Math.Min(25, sf.Ziel.Length)..]} route {sf.Route} leiter {sf.Leiter} leute {sf.Leute.Count} abreise {sf.Abreise:yyyy-MM-dd} gen {g.Stand} darflos {k.Expeditionen.DarfLos(sf.Nr)}"; if (stand != letzter) { letzter = stand; Console.WriteLine($"  {k.Heute:yyyy-MM-dd} {stand} [{string.Join(",", neu.Where(x => x.ToString()!.Contains("Nr = " + sf.Nr + ",")).Select(x => x.GetType().Name))}]"); } }
                        if (k.Heute != vor && k.Heute.Day == 1) foreach (var (tag, w) in offen.ToArray()) if (k.Heute > tag.AddYears(2)) { offen.Remove((tag, w)); Z("BleibtDort nach 2 Jahren nachgesehen"); if (k.Bestand.Lebt(w) && k.Fahrten.Laufende(w) is { } f && f.Geblieben.Contains(w) && f.Abreise < tag) Fund("zwei Jahre spaeter immer noch dort geblieben", $"saat {saat} wer {w} Fahrt {f.Nr} {f.Stand}"); }
                    }
                }
            }
            catch (Exception e) { Affe.Fehler("ohr saat " + saat, e); }
            Console.WriteLine($"saat {saat} {l} bis {k.Heute:yyyy-MM-dd} lebt {k.SpielerLebt}"); Console.Out.Flush();
            Console.WriteLine("ZAHL " + string.Join(", ", zahl.Select(x => x.Key + "=" + x.Value)));
            foreach (var (w, (n, d)) in funde) Console.WriteLine($"{n,4}x {w} | {d}");
            foreach (var (w, (n, d)) in Affe.Abstuerze) Console.WriteLine($"{n}x ABSTURZ {w}");
        }
        Bau.Wahl = grund;
    }
}
