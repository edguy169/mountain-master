using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Zeit;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Karriere.Fern;
using MountainMaster.Tests.Karriere.Zeit;

namespace MountainMaster.Tests.Karriere.Fix9;

/// <summary>Gemeinsames für die Prüfungen zu FIX-9: der Spieler am Eiger, mit Teams, die man selbst losschickt.</summary>
internal static class Probe9
{
    public const string Eiger = ReisenTests.Eiger, Karte = "massiv_06_eiger_moench_jungfrau";
    public sealed class Ohr : Thema { public override string Kennung => "ohr"; public readonly List<Meldung> Alles = new(); protected override void Verbinde() => Auf<Meldung>(Alles.Add); public IEnumerable<T> Von<T>() => Alles.OfType<T>(); }
    public sealed class Selbst : Kern.Karriere.Platzhalter.SeitenPlatzhalter { public override bool SpieltAmBerg => true; }
    public static Themenwahl Themen(params string[] echt) => Themenwahl.Nur(new[] { "zeit", "fern" }.Concat(echt).ToArray()).Statt("planung", () => new Fernwelt.Ruhe());
    public static (Karrierewelt K, Ohr O) Neu(int leute, long saat, bool spieler, params string[] echt) { Ohr? o = null; var t = Themen(echt).Und(() => o = new Ohr()); if (spieler) t = t.Statt("seiten", () => new Selbst()); var k = Weltprobe.Neu(leute, saat, t, spieler); return (k, o!); }
    public static int[] Freie(Karrierewelt k, int zahl, int ab = 0) => k.Bestand.Lebende.Where(p => p.Nummer != k.Spieler && k.Leute.KannKlettern(p.Nummer) && k.Fahrten.Von(p.Nummer).Count == 0).Skip(ab).Take(zahl).Select(p => p.Nummer).ToArray();
    public static void Stark(Karrierewelt k, params int[] wer) { foreach (int w in wer) for (int f = 0; f < 10; f++) k.Bestand[w].Kletterer.Koennen[f] = 9; }
    public static Fahrt Schicke(Karrierewelt k, string ziel, string route, int[] leute, int inTagen, int tage = 24, Fahrtart art = Fahrtart.Tour) => k.Fahrten.Plane(new Fahrtplan("probe", art, ziel, route, leute[0], leute, k.Heute.AddDays(inTagen), tage)).Fahrt ?? throw new PruefungFehlt("Fahrt geht nicht");
    /// <summary>Der Spieler fährt zu zweit hin und steht dann auf der Karte.</summary>
    public static Fahrt SpielerHin(Karrierewelt k, string ziel, string route = "", int tage = 14)
    {
        if (Ort.Karte(Ort.Eiger) is null) throw new PruefungFaelltAus("die Karte vom Eiger ist hier nicht da"); k.Geld.Bekomme(k.Spieler, 50000, Einnahme.Sonstiges); var mit = Freie(k, 1)[0]; Stark(k, k.Spieler, mit); k.Bestand[k.Spieler].Kletterer.Heimat = "München"; var f = Schicke(k, ziel, route, new[] { k.Spieler, mit }, 3, tage);
        while (k.SpielerAmBerg is null) k.Weiter(); Ist.Wahr(k.Kern.KarriereBetrittBerg(), "er steht auf der Karte"); return f;
    }
    public sealed class PruefungFehlt : Exception { public PruefungFehlt(string s) : base(s) { } }
}

/// <summary>FIX-9, Punkt 1: Auf der Karte des Spielers gelten die Routen, Namen und Rekorde dieser Welt.</summary>
public static class GeschichteTests
{
    [Pruefung]
    public static void Auf_der_Karte_gelten_Routen_und_Namen_dieser_Welt()
    {
        if (Ort.Karte(Ort.Eiger) is null) throw new PruefungFaelltAus("die Karte vom Eiger ist hier nicht da");
        var (k, o) = Probe9.Neu(300, 11, true); k.BisZu(new DateOnly(1964, 7, 1)); var offen = k.Fern.Routen(Probe9.Eiger).Where(r => !r.Bekannt && !r.InDerWand).OrderBy(r => Math.Max(r.Fels, r.Eis)).Take(8).ToArray();
        for (int i = 0; i < offen.Length; i++) { var l = Probe9.Freie(k, 2, i * 3); Probe9.Stark(k, l); Probe9.Schicke(k, Probe9.Eiger, offen[i].Id, l, 1, 30); } k.BisZu(new DateOnly(1970, 7, 1)); var neu = o.Von<RouteEroeffnet>().Where(r => r.Ziel == Probe9.Eiger).ToArray(); Ist.Wahr(neu.Length >= 2, "jemand hat neue Routen gemacht");
        Probe9.SpielerHin(k, Probe9.Eiger); var kern = k.Kern; var g = kern.Gelaende!; var jahr = kern.Welt!.Jahr; var buch = kern.Tourwertung.Buch; int echt = 0, eigene = 0;
        foreach (var r in g.Routen.Where(r => r.Ziel == Probe9.Eiger && r.Felder.Length > 1))
        {
            var hier = neu.FirstOrDefault(n => n.Route == r.Id); if (hier is not null) { eigene++; Ist.Gleich(hier.Name, r.Name, "der Name dieser Welt"); Ist.Gleich(1964, r.Jahr, "ihr Jahr"); Ist.Wahr(jahr.Kennt(r.Nr), "man kennt sie"); Ist.Wahr(buch.AnRoute(r.Id).Begangen > 0, "wer sie geht, ist nicht der Erste"); }
            else if (g.Grund.Routen.Count > r.Nr && g.Grund.Routen[r.Nr] is { Jahr: >= 1963 and < 1970, Vor1963: not true, Versuch: false } && r.Folgt is null) { echt++; Ist.Wahr(!jahr.Kennt(r.Nr), r.Name + " gibt es hier noch nicht"); Ist.Gleich(0, buch.AnRoute(r.Id).Begangen, "wer sie jetzt geht, ist der Erste"); }
        }
        Console.WriteLine($"       {neu.Length} neue Routen seit 1963, {eigene} davon auf der Karte, {echt} aus den Büchern sind noch offen"); Ist.Wahr(echt > 0 && eigene == neu.Length, "beides kommt vor");
        string vorher = kern.Welt.Speichern().ToJsonString() + g.Geschichte!.Speichern().ToJsonString(); var s = kern.Speicherstand(); var neuer = KletterHilfe.Neu(99); string pfad = Path.GetTempFileName(); try { SpielstandDatei.Speichern(pfad, s); neuer.Uebernehme(SpielstandDatei.Laden(pfad).Spielstand); } finally { File.Delete(pfad); }
        Ist.Gleich(vorher, neuer.Welt!.Speichern().ToJsonString() + neuer.Gelaende!.Geschichte!.Speichern().ToJsonString(), "nach dem Laden gilt dasselbe"); Ist.Wahr(g.Routen.Select(r => (r.Id, r.Name, r.Jahr)).SequenceEqual(neuer.Gelaende.Routen.Select(r => (r.Id, r.Name, r.Jahr))), "dieselben Routen");
        Ist.Wahr(jahr.Routen.SequenceEqual(neuer.Welt.Jahr.Routen), "und dasselbe bekannt");
    }

    [Pruefung]
    public static void Eine_einzelne_Tour_behaelt_die_echte_Geschichte()
    {
        if (Ort.Karte(Ort.Eiger) is null) throw new PruefungFaelltAus("die Karte vom Eiger ist hier nicht da"); using var kern = KletterHilfe.Neu(3); kern.Betrete(Ort.Karte(Ort.Eiger)!); kern.BaueWelt(1970, 5); Ist.Gleich(null, kern.Gelaende!.Geschichte, "keine andere Geschichte");
        Ist.Wahr(kern.Gelaende.Routen.Any(r => r is { Jahr: >= 1963 and < 1970, Versuch: false } && kern.Welt!.Jahr.Kennt(r.Nr) && kern.Tourwertung.Buch.AnRoute(r.Id).Begangen > 0), "Routen aus den Sechzigern sind bekannt"); Ist.Wahr(!kern.Welt!.Speichern().ContainsKey("geschichte"), "im Spielstand steht nichts dazu");
    }

    [Pruefung]
    public static void Rekorde_am_Achttausender_kommen_aus_dieser_Welt()
    {
        if (Ort.Karte(Ort.Everest) is null) throw new PruefungFaelltAus("die Karte vom Everest ist hier nicht da"); using var kern = KletterHilfe.Neu(3); kern.Betrete(Ort.Karte(Ort.Everest)!); var grund = kern.Gelaende!; string ziel = ReisenTests.Everest;
        var w = new Weltgeschichte(); w.Oben(ziel, 9); var leer = Buch(w); var a = leer.AmZiel(ziel)!; var angabe = kern.Wertregeln.AngabeZu(ziel)!; Ist.Gleich(0, a.OhneFlasche, "ohne Flasche war 1985 hier noch niemand oben"); Ist.Gleich(0, a.Winter, "auch nicht im Winter"); Ist.Wahr(leer.NochDa("everest_ohne_flasche", 1978), "der Preis ist noch da"); Ist.Gleich(kern.Wertregeln.MenschenOben("Mount Everest", 1962) + 9, leer.Menschen(angabe), "neun mehr als Ende 1962");
        w.Vergeben("everest_ohne_flasche"); w.Vergeben("achttausender_winter|Mount Everest"); var voll = Buch(w); a = voll.AmZiel(ziel)!; Ist.Gleich(1, a.OhneFlasche, "jetzt schon"); Ist.Gleich(1, a.Winter, "und im Winter"); Ist.Wahr(!voll.NochDa("everest_ohne_flasche", 1978), "der Preis ist weg");
        kern.Uebernimm(kern.Massiv!, grund); kern.BaueWelt(1985, 5); Ist.Gleich(2, kern.Tourwertung.Buch.AmZiel(ziel)!.OhneFlasche, "bei einer einzelnen Tour gilt 1978");
        Kern.Wert.Rekordbuch Buch(Weltgeschichte x) { kern.Uebernimm(kern.Massiv!, grund.Mit(x)); kern.BaueWelt(1985, 5); return kern.Tourwertung.Buch; }
    }
}
