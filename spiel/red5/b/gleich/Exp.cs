// Punkt 5, Expedition: dieselben Leute, dieselbe Saat. Keine Spielerfigur, Spieler als Mitglied, Spieler als Leiter.
// Aufbau wie kern.tests/Leiten/EverestKarte.Beginne, nur mit wählbarem Platz der Spielerfigur.
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests;
using MountainMaster.Tests.Leiten;
using Linie = MountainMaster.Kern.Linien.Linie;

public static class ExpGleich
{
    static readonly string[] Teile = { Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, Teil.Steigklemmen, "biwaksack", "schlafsack" };
    public sealed record Ende(bool Oben, int ObenZahl, int Tote, int Tage, string Stand, int Leute, int Schnell, int Lagerfragen, string Spur, int ZweiterTot);

    public static int Tage; public static readonly HashSet<(int, int, int)> Gesehen = new();
    public static void Brille(int zahl) { using var k = EverestKarte.Kern(); int n = 0, leute = 0; foreach (var f in new (int Kl, int Tr, int Ko, bool Fl)[] { (12, 20, 8, true), (8, 4, 6, true), (4, 0, 8, false), (8, 0, 7, true) }) for (int nr = 0; nr < zahl; nr++) { var e = Eine(k, nr + 100 * f.Kl + f.Tr, f.Kl, f.Tr, f.Ko, f.Fl, -1); if (e is null) continue; n++; leute += e.Leute; } Console.WriteLine($"Expeditionen {n}, Leute {leute}, Tage {Tage}: Brille weg {Gesehen.Count(x => x.Item3 == 0)}, Handschuh weg {Gesehen.Count(x => x.Item3 == 1)}, schneeblind {Gesehen.Count(x => x.Item3 == 2)}"); }
    public static Ende Eine(Spielkern unbenutzt, int nr, int kletterer, int traeger, int koennen, bool flaschen, int platz, TextWriter aus = null)
    {
        using var k = EverestKarte.Kern(); int jahr = int.TryParse(Environment.GetEnvironmentVariable("JAHR"), out var j) ? j : 1963, tage = 75; var beginn = new DateOnly(jahr, 3, 25); k.Kartei.Leeren(); k.VergissKoerper(); k.Wuerfel.Seed(1000003L * nr + 17); k.BaueWelt(jahr, nr + 1); var w = new Zufall($"everest|{nr}"); var linie = Linie.Aus(k.Gelaende!.Route(EverestKarte.Sued)!); double basis = k.Gelaende.Z[linie.Start]; var leute = new List<Mitglied>();
        for (int i = 0; i < kletterer; i++)
        {
            var kl = k.NeuerKletterer(new Vorlage(Schwerpunkt.Hoehe, Vorlagenstufe.SehrGut), jahr).Fertig(k.Kartei, k.Wuerfel); for (int f = 0; f < 10; f++) kl[(Faehigkeit)f] = (int)Math.Clamp(koennen + w.RandInt(-1, 1), 1, 10); if (i == 0) kl[Faehigkeit.Fuehrung] = Math.Max(6, koennen);
            k.Koerperregeln.BeginneTour(k.Koerper(kl.Nummer), k.Wuerfel, beginn, basis); var m = k.Mitglied(kl.Nummer, Ausstattung.Neueste(k.Welt!.Jahr, Teile), 6); leute.Add(new Mitglied(m.Geher, m.Wesen) { Blick = m.Blick, Karte = m.Karte, Ziel = Zielgewicht.Gross, Vertraut = m.Vertraut, Mag = m.Mag, Spieler = i == platz }); leute[^1].Karte!.Lerne(linie.Felder, 3);
        }
        var ht = k.StelleHochtraeger(EverestKarte.Ziel, Spielkern.Hochtraegerwunsch(traeger), basis, beginn, "Nepal"); leute.AddRange(ht); var htn = ht.Select(h => h.Nummer).ToHashSet();
        if (Umgedreht) { var r = new List<Mitglied> { leute[0] }; r.AddRange(leute.Skip(1).Take(kletterer - 1).Reverse()); r.AddRange(leute.Skip(kletterer).Reverse()); leute = r; }
        var v = k.PlaneExpedition(leute[0].Nummer, leute, htn, linie, beginn, flaschen);
        if (v is null) return null;
        var e = k.BeginneExpedition(v, leute, htn, leute[0].Nummer, beginn, tage, 18);
        var spur = new System.Text.StringBuilder($"Plan {string.Join(",", v.Plan.Hoehen.Select(h => $"{h:0}"))} {v.Plan.Kg:0}kg|"); int fragen = 0, n = 0;
        while (e.Stand == Expeditionsstand.Laeuft && ++n < 400)
        {
            if (e.LagerFrage is { } f) { fragen++; e.Waehle(f.Lager, f.Wege[0]); continue; }
            if (e.AlleinFrage) { e.GehtAllein(false); continue; }
            if (Offen != null) { var ich = leute[1].Nummer; var a = e.Vorschlag().FirstOrDefault(x => x.Wer == ich); if (e.Leute.Any(x => x.Nummer == ich && x.M.Lebt)) { var h = e.Warum(ich, a.Wer == ich ? a : null); if (h.Grund is Tagesgrund.WegFehlt or Tagesgrund.WeiterHinauf && h.Mal > 0 && !Offen.ContainsKey(h.Lager) && h.Lager < e.Lager.Count) Offen[h.Lager] = (h.Mal, e.TagNr); } }
            k.RechneTag(); Tage++; if (Offen != null) foreach (var l in Offen.Keys.ToList()) if (e.Lager[l].Steht || e.P.Aufbau.Wegtage(e.Berg.Etappe(l - 1, e.Heute, false)) - e.Lager[l].Weg <= .05) { Dauern.Add((Offen[l].Mal, e.TagNr - Offen[l].Tag)); Offen.Remove(l); } foreach (var x in e.Leute) { var b = x.M.Koerper; if (b.BrilleWeg) Gesehen.Add((nr, x.Nummer, 0)); if (b.HandschuhWeg) Gesehen.Add((nr, x.Nummer, 1)); if (b.Leiden.Any(l => l.Art == Zustandsart.Schneeblindheit)) Gesehen.Add((nr, x.Nummer, 2)); }
            spur.Append($"{e.TagNr}:{string.Join("", e.Leute.Select(x => x.M.Lebt ? x.Wo.ToString() : "x"))}/{e.Gipfel.Count} ");
            aus?.WriteLine($"Tag {e.TagNr,2} {e.Berg.Wetter(e.Heute),-8} {string.Join("", e.Leute.Select(x => x.M.Lebt ? x.Wo.ToString() : "x"))} Gipfel {e.Gipfel.Count}");
        }
        Letzte = e; return new Ende(e.Oben.Count > 0, e.Oben.Count, e.Leute.Count(x => !x.M.Lebt), e.TagNr, e.Stand.ToString(), e.Leute.Count, e.SchnelleZuege, fragen, spur.ToString(), e.Leute.Count(x => x.Nummer == leute[1].Nummer && !x.M.Lebt));
    }

    // "Das dauert noch ungefaehr N Tage" (Weg) gegen die Tage, bis der Weg wirklich fertig ist
    public static Dictionary<int, (int Mal, int Tag)> Offen; public static List<(int Mal, int Echt)> Dauern = new(); public static int Nie;
    public static void Dauer(int zahl)
    {
        using var k = EverestKarte.Kern(); foreach (var f in new (int Kl, int Tr, int Ko, bool Fl)[] { (12, 20, 8, true), (8, 4, 6, true), (4, 0, 8, false), (8, 0, 7, true) }) { int von = Dauern.Count; for (int nr = 0; nr < zahl; nr++) { Offen = new(); Eine(k, nr, f.Kl, f.Tr, f.Ko, f.Fl, 1); Nie += Offen.Count; Offen = null; }
            var t = Dauern.Skip(von).ToList(); Console.WriteLine($"{f}: {t.Count} Ansagen, {Kurz(t)}"); }
        Console.WriteLine($"GESAMT {Dauern.Count} Ansagen, {Kurz(Dauern)}, nie fertig geworden {Nie}");
        foreach (var g in Dauern.GroupBy(x => x.Mal).OrderBy(g => g.Key)) Console.WriteLine($"  angesagt {g.Key} Tage: {g.Count()} mal, wirklich Mitte {g.Select(x => x.Echt).Order().ElementAt(g.Count() / 2)}, laengstens {g.Max(x => x.Echt)}");
    }
    static string Kurz(List<(int Mal, int Echt)> t) => t.Count == 0 ? "-" : $"genau oder frueher {t.Count(x => x.Echt <= x.Mal)}, bis doppelt {t.Count(x => x.Echt > x.Mal && x.Echt <= 2 * x.Mal)}, mehr als doppelt {t.Count(x => x.Echt > 2 * x.Mal)}";
    public static bool Umgedreht; public static Expedition Letzte; public static List<int> Reihenfolge;
    public static void Reihe(int zahl, int welche)
    {
        using var k = EverestKarte.Kern(); var f = new (int Kl, int Tr, int Ko, bool Fl)[] { (12, 20, 8, true), (8, 4, 6, true), (4, 0, 8, false), (8, 0, 7, true) }[welche];
        var s = new double[2, 4]; var platz = new double[2, 3]; int n = 0;
        int start = int.TryParse(Environment.GetEnvironmentVariable("START"), out var st) ? st : 0;
        for (int nr = start; nr < start + zahl; nr++)
        {
            var e = new Ende[2];
            for (int i = 0; i < 2; i++)
            {
                Umgedreht = i == 1; e[i] = Eine(k, nr, f.Kl, f.Tr, f.Ko, f.Fl, -1); if (e[i] is null) break;
                s[i, 0] += e[i].Oben ? 1 : 0; s[i, 1] += e[i].ObenZahl; s[i, 2] += e[i].Tote; s[i, 3] += e[i].Tage;
                // Vorderes und hinteres Drittel der Liste (ohne Leiter): wer kommt hinauf?
                var kl = Letzte.Leute.Where(x => !x.Hochtraeger).Skip(1).ToList(); int d = Math.Max(1, kl.Count / 3);
                platz[i, 0] += kl.Take(d).Count(x => x.WarOben); platz[i, 1] += kl.Skip(kl.Count - d).Count(x => x.WarOben);
            }
            Umgedreht = false; if (e[0] != null) n++;
        }
        Console.WriteLine($"{f}: {n} Paare, Expeditionen mit Gipfel {s[0, 0]}/{s[1, 0]}, Leute oben {s[0, 1]}/{s[1, 1]}, Tote {s[0, 2]}/{s[1, 2]}, Tage {s[0, 3]}/{s[1, 3]}; oben im vorderen/hinteren Drittel: normal {platz[0, 0]}/{platz[0, 1]}, umgedreht {platz[1, 0]}/{platz[1, 1]}");
    }
    public static void Lauf(int zahl, int welche, int ab)
    {
        using var k = EverestKarte.Kern();
        var faelle = new (int Kl, int Tr, int Ko, bool Fl)[] { (12, 20, 8, true), (8, 4, 6, true), (4, 0, 8, false), (8, 0, 7, true) };
        var (kl, tr, ko, fl) = faelle[welche];
        var erg = new Dictionary<int, Ende[]> { [-1] = new Ende[zahl], [1] = new Ende[zahl], [0] = new Ende[zahl] }; var fehler = new List<string>();
        for (int i = 0; i < zahl; i++)
        {
            foreach (int platz in new[] { -1, 1, 0 }) try { erg[platz][i] = Eine(k, ab + i, kl, tr, ko, fl, platz); } catch (Exception x) { fehler.Add($"nr {i} platz {platz}: {x.GetType().Name} {x.Message}"); }
            if (i % 10 == 9 || i == zahl - 1)
            {
                var p = Enumerable.Range(0, i + 1).Where(j => erg[-1][j] is not null && erg[1][j] is not null && erg[0][j] is not null).ToArray();
                Console.WriteLine($"== Everest {kl}+{tr} Können {ko} Flaschen {fl} ab {ab}: {p.Length} Läufe, {fehler.Count} Fehler");
                foreach (var (platz, name) in new[] { (-1, "kein Spieler     "), (1, "Spieler Mitglied "), (0, "Spieler Leiter   ") })
                {
                    var l = p.Select(j => erg[platz][j]).ToArray(); if (l.Length == 0) continue;
                    Console.WriteLine($"   {name}: Gipfel {l.Count(x => x.Oben),3}, Leute oben {l.Sum(x => x.ObenZahl),4}, Tote {l.Sum(x => x.Tote),4}, Tage {l.Average(x => x.Tage):0.0}, schnelle Züge {l.Sum(x => x.Schnell)}, Lagerfragen {l.Sum(x => x.Lagerfragen)}, Figur 2 tot {l.Sum(x => x.ZweiterTot)}; wie ohne Spieler {p.Count(j => erg[platz][j].Spur == erg[-1][j].Spur)}");
                }
                Console.Out.Flush();
            }
        }
        foreach (var z in fehler.Take(5)) Console.WriteLine("   " + z);
    }

    public static void Doppelt(int welche)
    {
        using var k = EverestKarte.Kern(); var faelle = new (int Kl, int Tr, int Ko, bool Fl)[] { (12, 20, 8, true), (8, 4, 6, true), (4, 0, 8, false), (8, 0, 7, true) }; var (kl, tr, ko, fl) = faelle[welche];
        var uhr = System.Diagnostics.Stopwatch.StartNew();
        var a = Eine(k, 1, kl, tr, ko, fl, -1); var b = Eine(k, 2, kl, tr, ko, fl, -1); var c = Eine(k, 1, kl, tr, ko, fl, -1);
        var x = a.Spur.Split(' '); var y = c.Spur.Split(' '); int d = 0; while (d < Math.Min(x.Length, y.Length) && x[d] == y[d]) d++; if (d < x.Length) Console.WriteLine($"erster Unterschied: {x[d]} gegen {(d < y.Length ? y[d] : "-")}");
        Console.WriteLine($"gleiche Saat zweimal gleich: {a.Spur == c.Spur}, {uhr.Elapsed.TotalSeconds / 3:0.0} s je Lauf, Tage {a.Tage} oben {a.ObenZahl}");
    }
}
