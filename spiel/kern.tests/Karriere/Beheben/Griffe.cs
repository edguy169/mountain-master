using System.Collections;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere.Fix11;
using static MountainMaster.Tests.Karriere.Fix11.Innen;

namespace MountainMaster.Tests.Karriere.Beheben;

/// <summary>Griffe für die Prüfungen zu WM-BEHEBEN, Teil A. Die Nummern sind die aus BERICHT_REDWM.md.</summary>
internal static class Griffe
{
    public static Karrierewelt Welt(long saat, int leute = 60, int tage = 3) 
    {
        for (long s = saat; ; s += 100) { var k = Weltprobe.Neu(leute, s, WeiterspielenTests.MitFragen, true); if (k.ImKader(k.Spieler)) continue; WeiterspielenTests.Laufe(k, tage); return k; }
    }
    public static bool ImKader(this Karrierewelt k, int wer) => (bool)Rufe(k.Geld, "ImKader", wer)!;
    public static object Geldstand(this Karrierewelt k, int wer) { var a = Feld<object>(k.Geld, "_geld"); return a.GetType().GetMethod("Finde")!.Invoke(a, new object[] { wer })!; }
    /// <summary>Genau so viel auf dem Konto, keine Kredite, nichts Eigenes.</summary>
    public static void Sauber(this Karrierewelt k, int wer, int geld)
    {
        var s = k.Geldstand(wer); k.Kredite(wer).Clear(); foreach (var (n, x) in new (string, object?)[] { ("Eigen", 0), ("RatenSeit", null), ("RatenOffen", 0), ("SchuldenSeit", null), ("UnterhaltKinder", 0) }) Setze(s, n, x); k.Hat(wer, geld);
    }
    public static void Hat(this Karrierewelt k, int wer, int geld) { var s = k.Geldstand(wer); Setze(s, "Stand", geld); Setze(s, "Seit", k.Heute); Setze(s, "Summe", 0); }
    public static IList Kredite(this Karrierewelt k, int wer) => Feld<IList>(k.Geldstand(wer), "Kredite");
    public static void Kredit(this Karrierewelt k, int wer, int betrag, int jahre, DateOnly seit, bool wohnung = false, int bezahlt = 0)
    {
        var l = k.Kredite(wer); var c = Activator.CreateInstance(l.GetType().GetGenericArguments()[0])!; int rate = (int)Rufe(Feld<object>(k.Geld, "R"), "Rate", betrag, jahre)!;
        foreach (var (n, x) in new (string, object)[] { ("Betrag", betrag), ("Jahre", jahre), ("Rate", rate), ("Seit", seit), ("Wohnung", wohnung), ("Bezahlt", bezahlt) }) Setze(c, n, x); l.Add(c);
    }
    public static int Rest(this Karrierewelt k, int wer) => (int)Math.Round(k.Kredite(wer).Cast<object>().Sum(c => (double)Rufe(k.Geld, "Rest", wer, c)!));
    public static object Kasse(this Karrierewelt k, int fahrt) => Feld<IDictionary>(k.Geld, "_kassen")[fahrt]!;
    /// <summary>Kletterer, die jetzt zuhause sind und nichts vorhaben.</summary>
    public static int[] Freie(this Karrierewelt k, int zahl, Func<int, bool>? dazu = null) => k.Bestand.Alle.Where(p => p.Art == Personenart.Kletterer && p.Lebt && p.Nummer != k.Spieler && k.Bestand.Alter(p.Nummer) is > 20 and < 45 && !k.ImKader(p.Nummer) && k.Fahrten.Von(p.Nummer).Count == 0 && k.Leute.KannKlettern(p.Nummer) && (dazu?.Invoke(p.Nummer) ?? true)).Select(p => p.Nummer).Take(zahl).ToArray();
    /// <summary>Jemand, der zum Spieler passt: ein freier Kletterer, und er ist ein Mann, wenn sie eine Frau ist.</summary>
    public static int Passend(this Karrierewelt k, int ich) { int er = k.Freie(1)[0]; k.Bestand[er].Kletterer.Frau = !k.Bestand[ich].Kletterer.Frau; return er; }
    /// <summary>Eine geplante Fahrt, so weit weg, wie man will. Alles, was die Leute sonst vorhatten, fällt vorher aus.</summary>
    public static Fahrt Fahrt(this Karrierewelt k, string ziel, int inTagen, int bergtage, Fahrtart art, int leiter, params int[] team)
    {
        foreach (int w in team) foreach (var g in k.Fahrten.Von(w).Where(g => g.Stand == Fahrtstand.Geplant).ToArray()) k.Fahrten.Heraus(g, w, Ausfallgrund.Abgesagt);
        var r = k.Fern.Routen(ziel).FirstOrDefault(x => x.Bekannt)?.Id ?? ""; Planergebnis? p = null; k.Verteiler.Schritt(() => p = k.Fahrten.Plane(new Fahrtplan("planung", art, ziel, r, leiter, team, k.Heute.AddDays(inTagen), bergtage)));
        return p!.Fahrt ?? throw new PruefungFehlt("die Fahrt geht nicht: " + string.Join(",", p.Verhindert));
    }
    public static string[] Tagebuch(this Karrierewelt k, int ab = 0) => k.Beziehungen.Tagebuch.Skip(ab).Select(z => z.Text.Schluessel).ToArray();
    public static string Satz(this Karrierewelt k, string schluessel) => k.Kern.Texte.Hole(k.Beziehungen.Tagebuch.Last(z => z.Text.Schluessel == schluessel).Text);
    public static int Merkposten(this Karrierewelt k) => k.Beziehungen.Tagebuch.Count;
}
