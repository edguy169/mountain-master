using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Platzhalter;
using MountainMaster.Kern.Karriere.Ruhm;

namespace MountainMaster.Tests.Karriere.Fix11;

/// <summary>Weiterspielen nach Tod oder Aufhören, mit allen echten Themen (RED4-C F1 bis F4, RED4-K F1 bis F3).</summary>
public static class WeiterspielenTests
{
    /// <summary>Seiten, die dem Spieler Fragen stellen, die Antwort gibt die Prüfung.</summary>
    internal sealed class Fragt : SeitenPlatzhalter { public override int Version => 1; public override bool FragtSpieler => true; public override bool SpieltAmBerg => false; }
    internal static readonly Themenwahl MitFragen = Themenwahl.Echt.Statt("seiten", () => new Fragt());
    private static Kletterer Neu(Karrierewelt k) => NeuerKletterer.Gewuerfelt(k.Kern.Anlage, k.Kern.Kartei, k.Kern.Wuerfel, k.Heute.Year).Fertig(k.Kern.Kartei, k.Kern.Wuerfel);
    private static int Vorgemerkt(Karrierewelt k, string art) => k.Vormerkliste.Fuer(k.Spieler).Count(v => v.Art == art);
    /// <summary>Beantwortet jede Frage mit dem Vorschlag und merkt sich, was gefragt wurde.</summary>
    internal static HashSet<string> Laufe(Karrierewelt k, int tage) { var l = new HashSet<string>(); for (var bis = k.Heute.AddDays(tage); k.Heute < bis;) { k.Weiter(1); foreach (var f in k.Fragen.Offen.ToArray()) { l.Add(f.Art); k.Fragen.Beantworte(f.Nr, f.Vorschlag); } } return l; }
    private static void Hier(Karrierewelt w, bool mitKind)
    {
        Ist.Wahr(w.SpielerLebt, "sie lebt"); Ist.Gleich(1, Vorgemerkt(w, "beziehungen/tag"), "sie hat einen Alltag"); Ist.Gleich(1, Vorgemerkt(w, "planung/spieler"), "und wird nach ihrem Traum gefragt");
        Ist.Gleich(0, w.Beziehungen.PartnerNummer(w.Spieler), "kein Partner"); Ist.Wahr(!w.Beziehungen.HatPartner(w.Spieler) && w.Beziehungen.KinderVon(w.Spieler).Count == 0, "keine erfundene Vergangenheit"); Ist.Gleich(0, w.Beziehungen.Tagebuch.Count, "leeres Tagebuch"); if (!mitKind) Ist.Gleich(0, w.Beziehungen.Bekannte(w.Spieler).Count, "sie kennt noch niemanden");
        var gefragt = Laufe(w, 200); Console.WriteLine("  gefragt: " + string.Join(", ", gefragt.Order())); Ist.Wahr(gefragt.Contains("planung/traum"), "nach dem Traum gefragt"); Ist.Wahr(gefragt.Contains("beziehungen/offen"), "nach der Liebe gefragt"); Ist.Gleich(1, Vorgemerkt(w, "beziehungen/tag"), "der Alltag geht weiter");
    }

    [Pruefung]
    public static void Nach_dem_Tod_geht_es_mit_jemand_Neuem_weiter()
    {
        var k = Weltprobe.Neu(200, 3, MitFragen, true); Laufe(k, 30); int alt = k.Spieler; k.Leute.Stirbt(alt, Todesart.Unfall); var w = Weiterspielen.MitNeuem(k.Kern, Neu(k)); Ist.Wahr(w.Spieler != alt && !w.Bestand.Lebt(alt), "jemand anderes"); Hier(w, false);
    }

    [Pruefung]
    public static void Nach_dem_Aufhoeren_geht_es_weiter_und_der_Alte_lebt_wie_jeder_andere()
    {
        var k = Weltprobe.Neu(200, 1, MitFragen, true); Laufe(k, 30); int alt = k.Spieler; while (!k.Ruhm.HoereAuf()) Laufe(k, 10); var w = Weiterspielen.MitNeuem(k.Kern, Neu(k)); int geld = w.Geld.Konto(alt); Hier(w, false); Ist.Wahr(w.Bestand.Lebt(alt) && w.Ruhm.Stand(alt) == Karrierestand.Rente, "der Alte ist in Rente"); Ist.Wahr(w.Geld.Konto(alt) != geld, "sein Geld läuft weiter"); Ist.Gleich(0, w.Geld.Buchungen(alt).Count, "seine Buchungen sind weg");
    }

    [Pruefung]
    public static void Zwanzig_neue_Figuren_haben_alle_kein_fremdes_Leben()
    {
        var k = Weltprobe.Neu(100, 2, MitFragen, true); for (int i = 0; i < 20; i++) { k.Leute.Stirbt(k.Spieler, Todesart.Unfall); k = Weiterspielen.MitNeuem(k.Kern, Neu(k)); Ist.Wahr(!k.Beziehungen.HatPartner(k.Spieler) && k.Beziehungen.KinderVon(k.Spieler).Count == 0, $"die {i + 1}. Figur bringt niemanden mit"); Laufe(k, 35); }
        string s = Weltprobe.Stand(k); Ist.Gleich(s, Weltprobe.Stand(Weltprobe.NeuGeladen(k, MitFragen)), "gespeichert");
    }

    [Pruefung]
    public static void Mit_dem_Kind_geht_es_in_der_echten_Welt_weiter()
    {
        var k = Weltprobe.Neu(40, 3, MitFragen, true); int alt = k.Spieler; Laufe(k, 5); k.Verteiler.Melde(new KindGeboren(alt, 1)); for (; k.Heute < new DateOnly(1981, 1, 20);) { Laufe(k, 30); if (!k.SpielerLebt) break; }
        if (k.SpielerLebt) k.Leute.Stirbt(alt, Todesart.Unfall); while (k.Heute < new DateOnly(1981, 1, 20)) k.Weiter(1);
        var w = Weiterspielen.MitKind(k.Kern, k.Ruhm.Nachfolger.Single().Nummer); int ich = w.Spieler; Ist.Gleich(alt, w.Leute.Elternteil(ich), "sie ist das Kind"); Ist.Wahr(w.Beziehungen.KinderVon(ich).Count == 0 && !w.Beziehungen.HatPartner(ich), "ohne eigenes Leben bisher"); Hier(w, true);
    }

    /// <summary>China nimmt in diesen Jahren niemanden in den Kader auf, mit dem eigenen Kind spielt man trotzdem weiter.</summary>
    [Pruefung]
    public static void Mit_dem_Kind_geht_es_auch_in_China_weiter()
    {
        foreach (int jahr in new[] { 1966, 1970 })
        {
            var k = Weltprobe.Neu(40, 3, null, true); int alt = k.Spieler; (k.Bestand[alt].Kletterer.Land, k.Bestand[alt].Kletterer.Heimat) = ("CHINESE", "Peking"); k.Verteiler.Melde(new KindGeboren(alt, 1)); Ist.Wahr(!Startregeln.Aufnahme("CHINESE", jahr), $"{jahr} ist zu");
            k.Leute.Stirbt(alt, Todesart.Unfall); while (k.Heute.Year < jahr) k.Weiter(60); var kinder = Innen.Feld<System.Collections.IList>(k.Ruhm, "_kinder"); var x = kinder[0]!; kinder[0] = Activator.CreateInstance(x.GetType(), Innen.Feld<int>(x, "Nummer"), k.Heute.AddYears(-20).DayNumber, 0);
            var w = Weiterspielen.MitKind(k.Kern, k.Ruhm.Nachfolger.Single().Nummer); Ist.Wahr(w.SpielerLebt && w.Bestand.Alter(w.Spieler) == 20, "zwanzig und am Leben"); for (int i = 0; i < 10; i++) w.Weiter(7);
        }
    }
}
