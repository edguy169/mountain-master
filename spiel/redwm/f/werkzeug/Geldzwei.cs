using System.Collections;
using MountainMaster.Kern.Karriere;
namespace Redwm;

public static partial class Befehle
{
    public static void Geldzwei(int saat)
    {
        var w = Welt.Neu(saat, 200); FragtSeiten.Fragt = false; w.K.Weiter(400);
        var k = w.K; var geld = Thema(k, "Geld"); int ok = 0, nein = 0;
        void P(string name, object soll, object ist) { bool g = Equals(soll, ist); if (g) ok++; else nein++; Console.WriteLine($"{(g ? "stimmt" : "ABWEICHUNG")}\t{name}\tsoll {soll}\tist {ist}"); }
        object St(int n) => StandVon(k, n);
        void Reich(int n, int m) { var g = St(n); Setze(g, "Stand", m); Setze(g, "Seit", k.Heute); Setze(g, "Summe", 0); Setze(g, "Eigen", 0); ((IList)Feld(g, "Kredite")).Clear(); Setze(g, "Alpenverein", false); ((IList)Feld(g, "Versichert")).Clear(); Setze(g, "AlpenvereinJahr", 0); }
        int[] l = k.Bestand.Lebende.Select(p => p.Nummer).Where(n => n != w.Ich && k.Bestand.Alter(n) is > 22 and < 45).Take(4).ToArray();
        int Sum(params int[] x) => x.Sum(n => k.Geld.Konto(n));
        int a = l[0], b = l[1], c = l[2];
        // Rettung: drei Leute, 1000 M
        foreach (var n in new[] { a, b, c }) Reich(n, 10000);
        string berg = "OBJ_ALPS_MONT_BLANC_MASSIF_GRANDES_JORASSES";
        int v = Sum(a, b, c); Ruf(geld, "BezahleRettung", new[] { a, b, c }, berg, 1000, false); P("Rettung ohne Schutz: drei zahlen zusammen", 999, v - Sum(a, b, c));
        Setze(St(a), "Alpenverein", true); v = Sum(a, b, c); Ruf(geld, "BezahleRettung", new[] { a, b, c }, berg, 900, false); P("Rettung: Mitglied zahlt beim ersten Mal nichts", 600, v - Sum(a, b, c));
        v = Sum(a, b, c); Ruf(geld, "BezahleRettung", new[] { a, b, c }, berg, 900, false); P("Rettung: Mitglied zahlt beim zweiten Mal im Jahr", 900, v - Sum(a, b, c));
        v = Sum(a); Ruf(geld, "BezahleRettung", new[] { a }, berg, 0, false); P("Rettung 0 M", 0, v - Sum(a));
        // Geld zwischen zwei Menschen: Summe bleibt
        Reich(a, 5000); Reich(b, 5000); var fz = new int[] { a, b };
        var f = k.Fahrten.Alle.FirstOrDefault(x => x.Stand == Fahrtstand.Geplant && x.Art != Fahrtart.Klettergarten);
        if (f is not null)
        {
            int leiter = f.Leiter, anderer = l.First(n => n != leiter); Reich(leiter, 5000); Reich(anderer, 5000);
            v = Sum(leiter, anderer); int vl = k.Geld.Konto(leiter); Ruf(geld, "GegenDieRechte", anderer, f.Nr, 700); P("Gegen die Rechte: Summe bleibt", v, Sum(leiter, anderer)); P("Gegen die Rechte: Leiter bekommt", 700, k.Geld.Konto(leiter) - vl);
        }
        // Trennung: Konto, Wohnung, Kredit
        foreach (var (ea, eb, ek) in new[] { (7000, 1000, 0), (-800, 200, 0), (1001, 0, 0), (7000, 1000, 20000) })
        {
            Reich(a, ea); Reich(b, eb);
            if (ek > 0) { Reich(a, ea); ((IList)Feld(St(a), "Kredite")).Add(Neu("Kredit")); var kr = ((IList)Feld(St(a), "Kredite"))[0]!; Setze(kr, "Betrag", ek); Setze(kr, "Jahre", 25); Setze(kr, "Seit", k.Heute); Setze(kr, "Rate", 100); }
            int s0 = Sum(a, b), r0 = k.Geld.Haushalt(a).Kreditrest + k.Geld.Haushalt(b).Kreditrest;
            Ruf(geld, "Trennen", a, b); Ruf(geld, "Trennen", b, a);
            P($"Trennung {ea}/{eb}: Summe der Konten", s0, Sum(a, b));
            P($"Trennung {ea}/{eb}: beide gleich (höchstens 1 M Unterschied)", true, Math.Abs(k.Geld.Konto(a) - k.Geld.Konto(b)) <= 1);
            if (ek > 0) P("Trennung: Restschuld zusammen wie vorher (beide nicht Spieler)", r0, k.Geld.Haushalt(a).Kreditrest + k.Geld.Haushalt(b).Kreditrest);
        }
        // Gast gibt Geld in die Kasse und die Fahrt wird abgesagt
        var g2 = k.Fahrten.Alle.FirstOrDefault(x => x.Stand == Fahrtstand.Geplant && x.Art != Fahrtart.Klettergarten && !k.Geld.IstBezahlt(x.Nr) && x.Abreise > k.Heute.AddDays(3));
        if (g2 is not null)
        {
            int gast = l.First(n => !g2.Leute.Contains(n)); Reich(gast, 5000);
            bool ja = (bool)Ruf(geld, "GibtDazu", g2.Nr, gast, 1200);
            P("Gast gibt 1200", (true, 3800), (ja, k.Geld.Konto(gast)));
            k.Verteiler.Schritt(() => k.Fahrten.SageAb(g2, Platzgrund.Abgesagt));
            P("Absage: Gast hat alles zurück", 5000, k.Geld.Konto(gast));
        }
        Console.WriteLine($"stimmt {ok}, Abweichung {nein}");
    }
}
