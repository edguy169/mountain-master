using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests;
using MountainMaster.Tests.Leiten;
using Linie = MountainMaster.Kern.Linien.Linie;
using MountainMaster.Kern.Bewegung;

namespace Red5;

/// <summary>Expeditionen mit Spieler und Etappen. Nach jedem Tag: Essen, Flaschen, Material, Medizin zählen.</summary>
public static class Summen
{
    static readonly string[] Teile = { Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack" };
    public static Spielkern Kern(int nr, Random r, out string was)
    {
        if (nr % 3 == 0)
        {
            var k = EverestKarte.Kern(); int kl = 4 + r.Next(12), tr = r.Next(3) == 0 ? 0 : r.Next(30), ko = 6 + r.Next(4);
            EverestKarte.Beginne(k, nr, kl, tr, ko, 1963 + r.Next(25), 30 + r.Next(50), r.Next(3) > 0, spieler: true); was = $"Everest {kl}+{tr}"; return k;
        }
        {
            int jahr = 1963 + r.Next(30); var k = KletterHilfe.Neu(nr); k.Betrete(Ort.Eiger); k.BaueWelt(jahr, nr); const string route = "ROUTE_JUNGFRAU_GUGGI_ROUTE"; var tag = new DateOnly(jahr, 6 + r.Next(3), 1 + r.Next(20)); int zahl = 3 + r.Next(12), ich = r.Next(zahl); var l = new List<Mitglied>(); int i = -1;
            foreach (var kl in k.Zufallsteam(route, zahl, jahr, (Vorlagenstufe)r.Next(5, 9))) { i++; k.Koerperregeln.BeginneTour(k.Koerper(kl.Nummer), k.Wuerfel, tag, 2300); var m = k.Mitglied(kl.Nummer, Ausstattung.Neueste(k.Welt.Jahr, Teile), 6); l.Add(new Mitglied(m.Geher, m.Wesen) { Blick = m.Blick, Karte = m.Karte, Ziel = (Zielgewicht)r.Next(1, 4), Spieler = i == ich, Vertraut = m.Vertraut, Mag = m.Mag }); l[^1].Karte.Lerne(Enumerable.Range(0, k.Gelaende.N), 3); }
            int leiter = l[r.Next(l.Count)].Nummer; var ht = new HashSet<int>(); var v = k.PlaneExpedition(leiter, l, ht, Linie.Aus(k.Gelaende.Route(route)), tag); if (v is null) { was = null; return k; } k.BeginneExpedition(v, l, ht, leiter, tag, 15 + r.Next(40), 1 + r.Next(6)); was = $"Guggi {jahr} {zahl} Leute"; return k;
        }
    }

    public sealed record Stand(double Essen, double Flaschen, double Material, double Depot, int Medizin);
    public static Stand Zaehle(Spielkern k)
    {
        var x = k.Expedition; var t = k.Bergtour;
        var leute = x.Leute.Select(l => l.M).ToList();
        double essen = x.Lager.Sum(l => l.Rationen) + leute.Sum(m => m.Rationen);
        double fl = x.Lager.Sum(l => l.Flaschen) + leute.Sum(m => m.Koerper.Sauerstoff.Summe) / Sauerstoff.Voll;
        int med = x.Lager.Sum(l => l.Medizin) + (t is { Fertig: false } ? t.Gruppen.Sum(g => g.Medizin) : 0);
        return new(essen, fl, x.Lager.Sum(l => l.MaterialKg), x.Lager.Sum(l => l.DepotKg), med);
    }
    static string Lagerbild(Expedition x) => string.Join(" ", x.Lager.Select((l, i) => $"{i}:{(l.Steht ? "o" : ".")}E{l.Rationen:0.0}/M{l.MaterialKg:0}/F{l.Flaschen:0.0}/D{l.DepotKg:0}"));

    public static void Lauf(int ab, int zahl, bool alles)
    {
        var art = new SortedDictionary<string, (int Mal, double Max, string Wo)>();
        void Fund(string was, double um, string wo) { art.TryGetValue(was, out var a); art[was] = (a.Mal + 1, Math.Max(a.Max, um), a.Mal == 0 || um > a.Max ? wo : a.Wo); }
        int laeufe = 0, tageGesamt = 0, etappen = 0, fehler = 0;
        for (int nr = ab; nr < ab + zahl; nr++)
        {
            var r = new Random(nr * 31 + 5);
            try
            {
                using var k = Kern(nr, r, out string was); if (was is null) continue; laeufe++;
                var x = k.Expedition; int tage = 0, gelesen = 0;
                var essenStart = Zaehle(k);
                while (x.Stand == Expeditionsstand.Laeuft && tage++ < 200)
                {
                    tageGesamt++;
                    var vor = Zaehle(k); string bildVor = Lagerbild(x);
                    if (x.LagerFrage is { } f) { var weg = f.Wege[r.Next(f.Wege.Count)]; x.Waehle(f.Lager, weg); var n = Zaehle(k); Pruefe(vor, n, $"Ausweg {weg.Art}", nr, x, bildVor, "Ausweg " + weg.Art); continue; }
                    var plan = x.Vorschlag().ToList();
                    if (k.BeginneEtappe(plan) is { } t)
                    {
                        etappen++; t.Spielweise = (Spielweise)r.Next(3); int n = 0;
                        while (!k.Bergtour.Fertig && n++ < 20000) { t = k.Bergtour; if (t.Frage is { } q) t.Antworte(r.Next(3) == 0 ? r.Next(q.Moeglich.Count) : q.Rat.Nr); else if (t.Notfrage is { } nf) t.AntworteNotfall(r.Next(2) == 0 ? r.Next(nf.Moeglich.Count) : nf.Rat); else t.Schritt(); }
                    }
                    k.RechneTag(plan);
                    var meld = x.Ereignisse.Skip(gelesen).Select(e => e.Kennung).ToList(); gelesen = x.Ereignisse.Count;
                    if (k.Expedition is null) break;
                    Pruefe(vor, Zaehle(k), string.Join(",", meld.Distinct().Where(m => m.Contains("lager") || m.Contains("depot") || m.Contains("last") || m.Contains("hubschrauber") || m.Contains("vorrat"))), nr, x, bildVor, was);
                    if (meld.Contains("berg.depot_weg"))
                    {
                        if (Zaehle(k).Depot >= vor.Depot - 1e-9 && vor.Depot > 0) Fund("Depot als weg gemeldet, liegt noch", vor.Depot, $"Saat {nr} Tag {x.TagNr}: vorher {bildVor} | nachher {Lagerbild(x)}");
                    }
                }
            }
            catch (Exception e) { fehler++; Console.WriteLine($"ROT {nr}: {e.GetType().Name} {e.Message} {e.StackTrace?.Split('\n').FirstOrDefault(z => z.Contains("Kern"))}"); }
        }
        void Pruefe(Stand v, Stand n, string meld, int nr, Expedition x, string bildVor, string was)
        {
            string wo = $"Saat {nr} Tag {x.TagNr} [{meld}] vorher {bildVor} | nachher {Lagerbild(x)}";
            if (n.Essen > v.Essen + 1e-6) Fund("Essen mehr", n.Essen - v.Essen, wo);
            if (n.Flaschen > v.Flaschen + 1e-6) Fund("Flaschen mehr", n.Flaschen - v.Flaschen, wo);
            if (n.Material > v.Material + 1e-6) Fund("Material mehr", n.Material - v.Material, wo);
            if (n.Material > v.Material + 1e-6 && n.Depot < v.Depot - 1e-6) Fund("Material mehr, weil Depot gefunden", n.Material - v.Material, wo);
            if (n.Medizin > v.Medizin) Fund("Medizin mehr", n.Medizin - v.Medizin, wo);
            if (n.Material > v.Material + 1e-6 && !(n.Depot < v.Depot - 1e-6)) Fund("Material mehr OHNE Depot", n.Material - v.Material, wo);
            if (alles) Console.WriteLine($"{was} {wo} E {v.Essen:0.0}->{n.Essen:0.0} M {v.Material:0.0}->{n.Material:0.0} D {v.Depot:0}->{n.Depot:0} F {v.Flaschen:0.00}->{n.Flaschen:0.00}");
        }
        Console.WriteLine($"{laeufe} Expeditionen, {tageGesamt} Tage, {etappen} eigene Etappen, {fehler} Abstürze");
        foreach (var (w, a) in art) Console.WriteLine($"{w}: {a.Mal} mal, höchstens {a.Max:0.00}\n     {a.Wo}");
    }
}
