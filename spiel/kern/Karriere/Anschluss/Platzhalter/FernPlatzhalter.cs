namespace MountainMaster.Kern.Karriere.Platzhalter;

/// <summary>Platzhalter für ferne Touren. Jede Woche am Berg ein Wurf für Tod und Verletzung, am letzten Tag einer für den Gipfel. Die Routen kommen aus daten/routen.json.</summary>
public class FernPlatzhalter : Thema, IFern
{
    public override string Kennung => "fern";

    protected override void Verbinde() =>
        Faellig("fern/etappe", v => { if (K.Fahrten.Finde((int)v.Zahl) is { Stand: Fahrtstand.AmBerg } f) Etappe(f); });

    public virtual bool HatBlatt(string ziel) => false;

    public virtual IReadOnlyList<Fernroute> Routen(string ziel) => !K.Regeln.Daten["routen"].TryGetProperty(ziel, out var l) ? Array.Empty<Fernroute>() :
        l.EnumerateArray().Select(r => new Fernroute(r.GetProperty("id").GetString()!, r.GetProperty("name").GetString()!, r.TryGetProperty("route_status_1963", out var s) && s.GetString() == "EXISTING_BY_1963",
            r.TryGetProperty("first_success_year", out var j) && double.TryParse(j.ToString(), System.Globalization.CultureInfo.InvariantCulture, out double jahr) ? (int)jahr : 0)).OrderBy(r => !r.Bekannt).ToArray();

    public virtual double Unbekannt(int wer, string ziel, string route, double amAnfang = 1) => Routen(ziel).Any(r => r.Id == route && r.Bekannt) ? 0 : amAnfang;
    public virtual IReadOnlyList<(Fahrt Fahrt, Entscheiden.Bergtour Tour)> AufDieKarte() => Array.Empty<(Fahrt, Entscheiden.Bergtour)>();
    public virtual IReadOnlyList<Welt.Neuroute> Eroeffnet(Welt.Gelaende karte) => Array.Empty<Welt.Neuroute>();
    public virtual IReadOnlyList<string> SeitenNachSicht(string ziel) => Array.Empty<string>();
    public virtual string SeiteVon(string ziel, string route) => "";
    public virtual bool? SiehtSeite(string ziel, string route, string seite) => null;
    public virtual IReadOnlyList<string>? Packt(string ziel, string route, int fels, int eis, DateOnly tag) => null;
    public virtual double Bestzeit(string route) => 0;
    public virtual void MerkeZeit(string route, double stunden) { }
    public virtual DateOnly SeileBis(string karte) => DateOnly.MinValue;
    public virtual void VonDerKarte() { }
    public virtual void RechneZuEnde(Fahrt f, Entscheiden.Bergtour tour) => throw new InvalidOperationException("Der Platzhalter gibt keine Tour auf die Karte");
    public virtual void NeueRoute(string id, string ziel, string name, IReadOnlyList<int> felder, IReadOnlyList<int> leute, DateOnly tag) { }

    public virtual void RechneBis(Fahrt f, DateOnly schluss) { }
    public virtual bool BrichAb(Fahrt f) => false;
    public virtual void Rechne(Fahrt f) => Merke(Naechste(f), "fern/etappe", 0, f.Nr);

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
        if (K.Heute < f.BergBis) { Merke(Naechste(f), "fern/etappe", 0, f.Nr); return; }
        var da = f.Leute.Where(K.Leute.KannKlettern).ToArray();
        K.Zeit.BeendeBerg(f, da.Length > 0 && Wuerfel.Random() < (b.Hoehe >= 6500 ? .4 : .75) ? new Bergergebnis(da, K.Heute.AddDays(-Math.Min((int)K.Zeit.Reise(f.Leiter, f.Ziel, K.Heute).Gehtage, f.BergBis.DayNumber - f.BergAb.DayNumber)), f.Route) : Bergergebnis.Umgekehrt);
    }
}
