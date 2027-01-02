namespace MountainMaster.Kern.Karriere.Platzhalter;

/// <summary>Platzhalter für Thema 1. Wege nach der Luftlinie, Wetter nach dem Erdteil. Alle Zahlen hier sind nur zum Weiterbauen da, keine Regeln.</summary>
public class ZeitPlatzhalter : Thema, IZeit
{
    public override string Kennung => "zeit";

    protected override void Verbinde()
    {
        K.Kalender.Biete("klettergarten", a => K.Leute.Klettergarten(a.Wer, a.Angabe == Begriffe.FaehigkeitCodes[(int)Faehigkeit.Eis] ? Faehigkeit.Eis : Faehigkeit.Fels, a.Anteil));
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

    /// <summary>Hier ist jede Fahrt ohne den Spieler fern. Wer in der Nähe des Spielers klettert, wird später genau gerechnet (P116).</summary>
    public virtual void RechneWartende() { }
    public virtual void RechneBerg(Fahrt f) => K.Fern.Rechne(f);

    public virtual void BeendeBerg(Fahrt f, Bergergebnis ergebnis)
    {
        if (ergebnis.Oben.Count > 0) Melde(new Gipfel(f, ergebnis));
        K.Fahrten.VomBerg(f, ergebnis);
    }

    // Was mit dem echten Thema dazukam, beantwortet der Platzhalter so einfach wie möglich
    public virtual IReadOnlyList<Reiseangebot> Reisearten(int wer, string ziel, DateOnly tag, Fahrzeug fahrzeug = Fahrzeug.Keins, int leute = 1) { var r = Reise(wer, ziel, tag); return new[] { new Reiseangebot(Reiseart.Bahn, r.Kosten / 2, r.TageHin, "", "") }; }
    public virtual IReadOnlyList<Reiseangebot> Weiterreise(string von, string nach, DateOnly tag) { double km = Entfernung(K.Regeln.Berge[von], K.Regeln.Berge[nach]); return new[] { new Reiseangebot(Reiseart.Bahn, (int)(km * .08), Math.Ceiling(km / 900), "", "") }; }
    public virtual Frachtauskunft Fracht(int wer, string ziel, DateOnly tag, bool perSchiff) => perSchiff ? new(.5, 42, 56) : new(8, 0, 0);
    public virtual double Freigepaeck(Reiseart art, double kannTragen, Fahrzeug fahrzeug = Fahrzeug.Keins, int leute = 1) => kannTragen;
    public virtual Anmarschauskunft Anmarsch(string ziel, int jahr, bool fliegen = false) { var b = K.Regeln.Berge[ziel]; return new("", "", 0, b.Hoehe, Gehtage(b), 0); }
    public virtual bool IstHausberg(int wer, string ziel) => K.Regeln.Berge[ziel].Laender.Contains(K.Regeln.LandDeutsch(K.Bestand[wer].Kletterer.Land));
    public virtual IReadOnlyList<string> Hausberge(int wer) => K.Regeln.Berge.In(K.Regeln.LandDeutsch(K.Bestand[wer].Kletterer.Land)).Select(b => b.Id).ToArray();
    public virtual bool WohnenNah(int a, int b) => K.Bestand[a].Kletterer.Heimat == K.Bestand[b].Kletterer.Heimat;
    public virtual IReadOnlyList<int> Monatswerte(string ziel) { var gut = GuteMonate(ziel); return Enumerable.Range(1, 12).Select(m => gut.Contains(m) ? 100 : 30).ToArray(); }
    public virtual Unsicherheit Sicherheit(string ziel, DateOnly tag) => Unsicherheit.Sicher;
    public virtual bool Entfuehrt(int fahrtNr) => false;
    public virtual IReadOnlyList<TeamInDerNaehe> InDerNaehe() => Array.Empty<TeamInDerNaehe>();
    public virtual bool BetrittBerg() => false;
    public virtual void VerlaesstBerg() { }
}
