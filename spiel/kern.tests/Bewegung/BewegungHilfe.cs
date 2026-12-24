using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Welt;

namespace MountainMaster.Tests.Bewegung;

/// <summary>Leute, Ausrüstung und Lagen für die Prüfungen zu S3a.</summary>
internal static class BewegungHilfe
{
    private static readonly Lazy<Bewegungsregeln> R = new(() => new Bewegungsregeln(JahrTests.Daten["bewegung"], JahrTests.Daten["entscheiden_am_berg"]));
    private static readonly Lazy<Gefahrenregeln> G = new(() => new Gefahrenregeln(JahrTests.Daten["gefahren"]));
    public static Bewegungsregeln Regeln => R.Value;
    public static Gefahrenregeln Gefahren => G.Value;

    public static readonly string[] Alles = { Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, Teil.Steigklemmen, Teil.Nachzug, Teil.Trittleitern, Teil.Suchgeraet };

    public static WeltAmBerg Welt(string gegend, int jahr, long saat) => new(JahrTests.Daten, Probenhilfe.Gelaende(gegend), jahr, saat);
    public static Unterwegs Unterwegs(string gegend, int jahr, long saat = 1) => Kern.Bewegung.Unterwegs.Baue(JahrTests.Daten, Welt(gegend, jahr, saat));

    /// <summary>Dasselbe, aber in den Routen steckt noch nichts.</summary>
    public static Unterwegs OhneHaken(string gegend, int jahr, long saat = 1)
    {
        var welt = Welt(gegend, jahr, saat); var s = new Stellenrechnung(Regeln, new Verhaeltnisse(welt, Regeln, JahrTests.Daten["wetter"]));
        return new Unterwegs(new Gefahrenlage(s, Gefahren), s, JahrTests.Daten["entscheiden_am_berg"]);
    }

    private static int _nummer;
    /// <summary>Jemand mit überall demselben Können, einzelne Werte lassen sich ändern.</summary>
    public static Geher Mensch(int koennen, Weltjahr? jahr = null, params (Faehigkeit F, int Wert)[] sonst)
    {
        var k = new Kletterer { Nummer = ++_nummer, Vorname = "Probe " + _nummer, Geburtstag = new DateOnly(1935, 1, 1) };
        for (int i = 0; i < Begriffe.AnzahlFaehigkeiten; i++) k.Koennen[i] = (byte)koennen;
        foreach (var (f, w) in sonst) k[f] = w;
        return new Geher(k, new Koerper(k, KoerperHilfe.Regeln), jahr is null ? null : Ausstattung.Neueste(jahr, Alles)) { KenntWeg = true };
    }

    /// <summary>Alles wieder da und heil. Stürze machen das Seil schlecht, und manchmal fällt etwas herunter, das soll beim Zählen nicht stören.</summary>
    public static void Heile(IEnumerable<Geher> leute, Weltjahr jahr)
    {
        foreach (var l in leute) { l.Koerper.HandschuhWeg = l.Koerper.BrilleWeg = false; foreach (string t in Alles) if (l.Ausstattung[t] is not { Zustand: Geraetezustand.Gut } && jahr.Neuestes(t) is { } m) l.Ausstattung[t] = new Geraet(m) { Gekauft = jahr.Jahr }; }
    }

    /// <summary>Eine erfundene Stelle an einem echten Feld.</summary>
    public static Stelle An(Gelaende g, int feld, double meter = 100, double? hoehenmeter = null) => new()
    { Nr = 0, Glieder = new[] { new Glied(feld, meter, hoehenmeter ?? meter) }, LaengeM = meter, Hoehenmeter = hoehenmeter ?? meter, Wert = Math.Max(g.Fels[feld], g.Eis[feld]), Gefahr = 0, Ort = -1, Minuten = 0 };

    /// <summary>Das erste Feld, für das alles stimmt.</summary>
    public static int Feld(Gelaende g, Func<int, bool> so) { for (int f = 0; f < g.N; f++) if (so(f)) return f; throw new PruefungFehlt("kein passendes Feld in " + g.Name); }

    /// <summary>Ein Tag und eine Stunde mit dem gesuchten Wetter an diesem Feld.</summary>
    public static (DateOnly Tag, double Uhr) Zeit(Verhaeltnisse v, int feld, Func<Wetterlage, bool> so, int jahr, int vonMonat = 1, int bisMonat = 12, double[]? uhren = null)
    {
        for (var t = new DateOnly(jahr, vonMonat, 1); t < new DateOnly(jahr, bisMonat, 28); t = t.AddDays(1)) foreach (double u in uhren ?? new[] { 10.0, 13, 20, 2 }) if (so(v.Um(feld, t, u))) return (t, u);
        throw new PruefungFehlt("dieses Wetter kam nicht vor");
    }

    public static void Nahe(double soll, double ist, double weit, string text) => Ist.Wahr(Math.Abs(soll - ist) <= weit, $"{text} (erwartet {soll:0.#####}, gefunden {ist:0.#####})");
    public static JsonElement Json(string s) => JsonDocument.Parse(s).RootElement.Clone();
}
