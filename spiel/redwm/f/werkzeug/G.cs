using System.Collections;
using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Expeditionen;
namespace Redwm;

/// <summary>Gemeinsame Griffe für die Proben ab Grenze31.</summary>
public sealed class G
{
    public Pr p; public Karrierewelt k; public object th, R, geld, leu, pl; public IDictionary exp; public List<int> frei;
    public G(Pr pr) { p = pr; k = pr.K; th = pr.T("Expeditionen"); R = Pr.E(th, "R")!; geld = pr.T("Geld"); leu = pr.T("Leute"); pl = pr.T("Planung"); exp = (IDictionary)Pr.E(th, "_exp")!; frei = pr.Alle.Where(w => k.Leute.KannKlettern(w) && k.Fahrten.Von(w).Count == 0 && k.Fahrten.Laufende(w) is null && k.Bestand.Alter(w) is > 20 and < 45).OrderByDescending(w => k.Leute.Koennen(w, Faehigkeit.Hoehe) + k.Leute.Koennen(w, Faehigkeit.Fels)).ToList(); }
    public object? M(string n, params object?[] a) => Pr.M(th, n, a);
    public int Heute => k.Heute.DayNumber;
    public void Konto(int n, int m) { var g = Befehle.Stand(k, n); Befehle.Setz(g, "Seit", k.Heute); Befehle.Setz(g, "Stand", m); Befehle.Setz(g, "Summe", 0); }
    public object Berg(string id) => Pr.M(Pr.E(th, "P")!, "Berg", id)!;
    public List<object> Berge => ((IEnumerable)Pr.E(Pr.E(th, "P")!, "Berge")!).Cast<object>().ToList();
    public string Id(object b) => (string)Pr.E(b, "Id")!; public double Hoch(object b) => Convert.ToDouble(Pr.E(b, "Hoehe")); public bool Ex(object b) => (bool)Pr.E(b, "Expedition")!; public bool Abt(object b) => (bool)Pr.E(b, "Abenteuer")!;
    public string Route(string ziel) => k.Fern.Routen(ziel).FirstOrDefault(r => r.Bekannt)?.Id ?? "";
    /// <summary>Eine Expeditionsfahrt mit Eintrag im Thema.</summary>
    public (Fahrt? F, object? X) Fahrt(string ziel, DateOnly ab, int leiter, params int[] team)
    {
        var f = k.Fahrten.Plane(new Fahrtplan("expeditionen", Fahrtart.Expedition, ziel, Route(ziel), leiter, team, ab, 40)).Fahrt; if (f is null) return (null, null);
        var x = M("Trage", f, new Aufstellung(Expeditionsart.Selbststaendig, team.Length, 2, 0, new int[4], 0), null); return (f, x);
    }
    public void Weg(Fahrt? f) { if (f is null) return; if (f.Stand == Fahrtstand.Geplant) k.Fahrten.SageAb(f, Platzgrund.KeinGeld); exp.Remove(f.Nr); ((IDictionary)Pr.E(th, "_antrag")!).Remove(f.Nr); }
    int naechster;
    public int[] Team(int n) { var t = frei.Skip(naechster).Take(n).ToArray(); naechster = (naechster + n) % (frei.Count - 40); return t; }
    public List<(string Art, int Tag)> Vorm(long zahl) => k.Vormerkliste.Fuer(0).Where(v => v.Zahl == zahl).Select(v => (v.Art, v.Tag.DayNumber)).ToList();
}
public static partial class Befehle
{
    internal static object Stand(Karrierewelt k, int n) => StandVon(k, n);
    internal static void Setz(object o, string n, object? v) => Setze(o, n, v);
}
