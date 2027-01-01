using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Tests.Karriere.Expeditionen;
using MountainMaster.Tests.Karriere.Fix11;

namespace MountainMaster.Tests.Seiten;

/// <summary>Eine Karriere, in der schon viel geschehen ist, für die Seiten aus WM-SEITEN Teil D: Toni Berger aus München ab 1963. Einmal gerechnet, danach aus dem Ordner für Zwischendateien geladen.</summary>
internal static class Karriereleben
{
    public static Karrierewelt Bis(Spielkern kern, int jahr)
    {
        string datei = Path.Combine(Path.GetTempPath(), $"mm_leben3_{jahr}_{File.GetLastWriteTimeUtc(typeof(Karriereleben).Assembly.Location).Ticks}.json"), alt = Environment.GetEnvironmentVariable("MM_LEBEN") is { Length: > 0 } o ? Path.Combine(o, $"leben_{jahr}.json") : datei;
        if (File.Exists(alt)) { kern.Uebernehme(SpielstandDatei.Laden(alt).Spielstand); kern.SelbstSpielen = true; return kern.Karrierewelt!; }
        var k = Rechne(kern, jahr); kern.SelbstSpielen = true; Innen.Setze(k.Seiten, "_spielt", true); if (jahr >= 1970) Post(k); SpielstandDatei.Speichern(alt, kern.Speicherstand()); return k;
    }

    private static Karrierewelt Rechne(Spielkern kern, int jahr)
    {
        kern.SelbstSpielen = false; var x = kern.NeuerKletterer().Fertig(kern.Kartei, kern.Wuerfel); (x.Vorname, x.Nachname, x.Land, x.Heimat, x.Frau) = ("Toni", "Berger", "GERMAN", "München", false); byte[] kann = { 7, 7, 7, 6, 6, 6, 5, 6, 7, 5 }; for (int i = 0; i < 10; i++) x.Koennen[i] = kann[i];
        var k = kern.BeginneKarriere(new Karriereangaben(200, x.Nummer, 7)); int ich = k.Spieler; ((Geldthema)k.Geld).BeginneMit(ich, Berufe.Handwerk, 1240); k.Kalender.SetzeWochentag(DayOfWeek.Monday, new(new Tat("training", "strength"))); k.Kalender.SetzeWochentag(DayOfWeek.Wednesday, new(new Tat("freunde")));
        Laufe(k, new DateOnly(jahr, 3, 14)); if (jahr < 1970) return k; var fr = Enumerable.Range(0, 5).Select(_ => Expeditionsprobe.Mensch(k, 8)).ToArray(); foreach (int w in fr) Expeditionsprobe.Freunde(k, ich, w); foreach (int a in fr) foreach (int b in fr) if (a < b) Expeditionsprobe.Freunde(k, a, b);
        if (!k.Beziehungen.HatPartner(ich)) { var frau = k.Bestand.Lebende.Where(p => p.Kletterer.Frau && k.Bestand.Alter(p.Nummer) is > 20 and < 35).Select(p => p.Nummer).FirstOrDefault(); if (frau > 0) k.Paar(ich, frau); }
        k.Geld.Bekomme(ich, 40000, Einnahme.Sonstiges); Innen.Tue(k, k.Beziehungen, "Nimm", fr[0], ich, false); int schueler = k.Bestand.Lebende.Where(p => k.Bestand.Alter(p.Nummer) is > 16 and < 24 && p.Nummer != ich).Select(p => p.Nummer).First(); Expeditionsprobe.Freunde(k, ich, schueler); Innen.Tue(k, k.Beziehungen, "Nimm", ich, schueler, false);
        Innen.Tue(k, k.Expeditionen, "LagereEin", ich, Karrierestart.Pumori, 340.0); var v = k.Expeditionen.Vereine.FirstOrDefault(v => k.Geld.AlleGeber(k.Heute.Year).Any(g => g.Kennung == v.Kennung && g.Land == "Deutschland" && g.Art == Geberart.Verein && !g.Gross)); if (v is not null) { var feld = k.Expeditionen.GetType().GetField("_vereine", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(k.Expeditionen)!; var stand = ((System.Collections.IDictionary)feld)[v.Kennung]!; Innen.Tue(k, k.Expeditionen, "SetzeChef", stand, ich, false); }
        Laufe(k, new DateOnly(jahr, 6, 1)); foreach (var f in k.Fahrten.Von(ich).Where(f => f.Stand == Fahrtstand.Geplant).ToArray()) k.Verteiler.Schritt(() => { if (f.Leiter == ich) k.Fahrten.SageAb(f, Platzgrund.Abgesagt); else k.Fahrten.Heraus(f, ich, Ausfallgrund.Abgesagt); });
        var da = fr.Where(w => k.Bestand.Lebt(w) && k.Leute.KannKlettern(w)).Append(ich).ToArray(); Expeditionsprobe.Plane(k, ich, da, Karrierestart.Pumori, Expeditionsart.Unterstuetzt, 16, 60); return k;
    }
    /// <summary>Eine Einladung, ein Angebot und zwei Antworten, damit die Post nicht leer ist.</summary>
    private static void Post(Karrierewelt k)
    {
        int ich = k.Spieler; var fr = k.Beziehungen.Freunde(ich).Where(k.Bestand.Lebt).Take(4).ToArray(); string ziel = Karrierestart.Eiger, route = k.Planung.Routen(ich, ziel).FirstOrDefault() ?? ""; var (von, bis) = (k.Heute.AddDays(30), k.Heute.AddDays(37));
        if (fr.Length > 0) Innen.Tue(k, k.Planung, "FrageSpieler", ich, fr[0], ziel, route, von, bis, Fahrtart.Tour, 2, "planung/dazu", 0L, k.Planung.WasSagtEr(ich, fr[0], ziel, route, von, bis));
        var g = ((Geldthema)k.Geld).R.Geber.First(g => g.Art == "foerderer" && g.Gibt(k.Heute.Year)); var v = Activator.CreateInstance(typeof(Geldthema).Assembly.GetType("MountainMaster.Kern.Karriere.Geld.Vertrag")!)!; Innen.Setze(v, "Wer", ich); Innen.Setze(v, "Geber", g.Id); Innen.Tue(k, k.Geld, "Teile", v, g); Innen.Tue(k, k.Geld, "Biete", v, 2, null);
        foreach (var (w, was) in fr.Skip(1).Zip(new[] { "kommt_mit", "nimmt_an" })) k.Verteiler.Schritt(() => k.Beziehungen.Notiere(w, TextRef.Von("karriere_expeditionen." + was, ("wer", k.Bestand[w].Name), ("ziel", k.Regeln.Berge[Karrierestart.Pumori].Name)))); var gezeigt = Innen.Feld<ICollection<long>>(k.Seiten, "Gezeigt"); foreach (var q in k.Fragen.Offen) gezeigt.Add(q.Nr);
    }
    /// <summary>Dasselbe im Kleinen, ohne die zehn Jahre davor: Partnerin, Mentor, Schüler, Geplantes, Eingelagertes und Post.</summary>
    public static Karrierewelt Klein(Spielkern kern)
    {
        var (k, ich, fr) = Karrierestart.Welt(kern, Berufe.Handwerk, 40000); for (int i = 0; i < 45; i++) { k.Weiter(1); Karrierestart.Antworte(k); } var frau = k.Bestand.Lebende.First(p => p.Kletterer.Frau && k.Bestand.Alter(p.Nummer) is > 20 and < 35 && !k.Beziehungen.HatPartner(p.Nummer)).Nummer; k.Paar(ich, frau); Innen.Tue(k, k.Beziehungen, "Nimm", fr[0], ich, false);
        int schueler = k.Bestand.Lebende.First(p => k.Bestand.Alter(p.Nummer) is > 16 and < 24 && p.Nummer != ich && p.Nummer != frau).Nummer; Expeditionsprobe.Freunde(k, ich, schueler); Innen.Tue(k, k.Beziehungen, "Nimm", ich, schueler, false); Innen.Tue(k, k.Expeditionen, "LagereEin", ich, Karrierestart.Pumori, 340.0);
        foreach (var f in k.Fahrten.Von(ich).Where(f => f.Stand == Fahrtstand.Geplant).ToArray()) k.Verteiler.Schritt(() => { if (f.Leiter == ich) k.Fahrten.SageAb(f, Platzgrund.Abgesagt); else k.Fahrten.Heraus(f, ich, Ausfallgrund.Abgesagt); }); Expeditionsprobe.Plane(k, ich, fr.Append(ich).ToArray(), Karrierestart.Pumori, Expeditionsart.Unterstuetzt, 20, 60); Post(k); return k;
    }
    /// <summary>Lässt die Welt laufen und antwortet, was seine Figur vorschlägt. Die Fragen der letzten Tage bleiben offen.</summary>
    private static void Laufe(Karrierewelt k, DateOnly bis) { for (int i = 0; i < 6000 && k.Heute < bis; i++) { k.BisZu(bis); if (k.Heute >= bis.AddDays(-20)) { if (k.Fragen.Offen.Count == 0) continue; foreach (var q in k.Fragen.Offen.Where(q => q.Bis <= k.Heute).ToArray()) k.Fragen.Beantworte(q.Nr, q.Vorschlag); k.Weiter(1); continue; } foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.Vorschlag); } }
}
