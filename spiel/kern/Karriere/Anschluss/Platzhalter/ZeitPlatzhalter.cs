using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Platzhalter;

/// <summary>Platzhalter für Thema 1. Wege nach der Luftlinie, Wetter nach dem Erdteil, am Berg ein Wurf am Ende. Alle Zahlen hier sind nur zum Weiterbauen da, keine Regeln.</summary>
public class ZeitPlatzhalter : Thema, IZeit
{
    public override string Kennung => "zeit";

    protected override void Verbinde()
    {
        Faellig("zeit/etappe", v => { if (K.Fahrten.Finde((int)v.Zahl) is { Stand: Fahrtstand.AmBerg } f) Etappe(f); });
        K.Kalender.Biete("klettergarten", a => K.Leute.Trainiert(a.Wer, Faehigkeit.Fels, a.Anteil));
    }

    public virtual Reiseweg Reise(int wer, string ziel, DateOnly tag)
    {
        var b = K.Regeln.Berge[ziel];
        var land = K.Regeln.Berge.In(K.Regeln.LandDeutsch(K.Bestand[wer].Kletterer.Land));
        double km = b.Laender.Contains(K.Regeln.LandDeutsch(K.Bestand[wer].Kletterer.Land)) ? 300 : land.Count == 0 ? 6000 : Entfernung(land[0], b);
        // 1963 fährt man in den Himalaya noch mit dem Schiff, ab 1970 fliegt man
        int tage = km <= 100 ? 0 : km <= 1500 ? 1 : km <= 4000 ? 3 : tag.Year < 1970 ? 14 : 3;
        return new Reiseweg(tage, tage, (int)Math.Round(20 + km * .15), Gehtage(b));
    }

    private static double Gehtage(Berginfo b) => b.Hoehe >= 6500 ? 8 : b.Hoehe >= 5000 ? 3 : .5;

    /// <summary>Luftlinie in Kilometern.</summary>
    private static double Entfernung(Berginfo a, Berginfo b)
    {
        const double g = Math.PI / 180;
        double h = Math.Pow(Math.Sin((b.Breite - a.Breite) * g / 2), 2) + Math.Cos(a.Breite * g) * Math.Cos(b.Breite * g) * Math.Pow(Math.Sin((b.Laenge - a.Laenge) * g / 2), 2);
        return 12742 * Math.Asin(Math.Min(1, Math.Sqrt(h)));
    }

    private static readonly int[] Norden = { 6, 7, 8, 9 }, Himalaya = { 4, 5, 9, 10 }, Karakorum = { 6, 7, 8 }, Sueden = { 1, 2, 12 };
    public virtual IReadOnlyList<int> GuteMonate(string ziel)
    {
        var b = K.Regeln.Berge[ziel];
        return K.Regeln.Jahreszeiten.Teil(b.Breite) switch { Erdteil.Sueden => Sueden, Erdteil.Tropen => Norden, _ => b.Hoehe < 6500 ? Norden : b.Breite > 33 ? Karakorum : Himalaya };
    }

    public virtual int Bergtage(string ziel, Fahrtart art)
    {
        var b = K.Regeln.Berge[ziel];
        return art == Fahrtart.Klettergarten ? 1 : (int)Math.Ceiling(2 * Gehtage(b)) + (b.Hoehe >= 8000 ? 50 : b.Hoehe >= 6500 ? 30 : b.Hoehe >= 5000 ? 12 : 2);
    }

    public virtual IReadOnlyList<Fahrt> WerIstAm(string ziel) => K.Fahrten.Alle.Where(f => f.Stand == Fahrtstand.AmBerg && f.Ziel == ziel).ToArray();

    public virtual void RechneBerg(Fahrt f) => Merke(Naechste(f), "zeit/etappe", 0, f.Nr);

    /// <summary>Alle sieben Tage einmal nachsehen und am letzten Tag Schluss machen.</summary>
    private DateOnly Naechste(Fahrt f) => K.Heute.AddDays(7) < f.BergBis ? K.Heute.AddDays(7) : f.BergBis > K.Heute ? f.BergBis : K.Heute;

    private void Etappe(Fahrt f)
    {
        var b = K.Regeln.Berge[f.Ziel];
        double tot = b.Hoehe >= 8000 ? .004 : b.Hoehe >= 6500 ? .003 : .002;
        foreach (int w in f.Leute)
        {
            if (!K.Bestand.Lebt(w)) continue;
            double wurf = Wuerfel.Random();
            if (wurf < tot) K.Leute.Stirbt(w, Todesart.AmBerg, f.Ziel, Todesursache.Sturz);
            else if (wurf < tot * 6) K.Leute.Verletze(w, K.Heute.AddDays(20 + (int)Wuerfel.RandRange(100)), 2);
        }
        if (K.Heute < f.BergBis) { Merke(Naechste(f), "zeit/etappe", 0, f.Nr); return; }
        var da = f.Leute.Where(K.Leute.KannKlettern).ToArray();
        BeendeBerg(f, da.Length > 0 && Wuerfel.Random() < (b.Hoehe >= 6500 ? .4 : .75) ? new Bergergebnis(da, K.Heute.AddDays(-(int)Math.Min(Gehtage(b), f.BergBis.DayNumber - f.BergAb.DayNumber)), f.Route) : Bergergebnis.Umgekehrt);
    }

    public virtual void BeendeBerg(Fahrt f, Bergergebnis ergebnis)
    {
        if (ergebnis.Oben.Count > 0) Melde(new Gipfel(f, ergebnis));
        K.Fahrten.VomBerg(f, ergebnis);
    }
}
