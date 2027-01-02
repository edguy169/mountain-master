using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere.Geld;

namespace MountainMaster.Tests.Karriere.Fix11;

/// <summary>Nach der Tour: weiterziehen, dort bleiben oder heimfahren, auch für den, der nur mitgegangen ist (P226, Anfrage 65, RED4-K F19).</summary>
public static class DortBleibenTests
{
    private const string Elbrus = "OBJ_CAUCASUS_GREATER_CAUCASUS_MOUNT_ELBRUS", Aconcagua = "OBJ_ANDES_PRINCIPAL_CORDILLERA_ACONCAGUA", ElCapitan = "OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_EL_CAPITAN", MontBlanc = "OBJ_ALPS_MONT_BLANC_MASSIF_MONT_BLANC";
    private static (Karrierewelt K, int Ich, int Freund) Welt(int geld = 20000)
    {
        var k = Weltprobe.Neu(120, 3, WeiterspielenTests.MitFragen, true); WeiterspielenTests.Laufe(k, 3); int ich = k.Spieler; ((Kern.Karriere.Geld.Geldthema)k.Geld).BeginneMit(ich, "OFFICE_ADMIN", geld); var x = Geldprobe.Mensch(k.Kern, "GERMAN", "München", 30); for (int i = 0; i < 10; i++) x.Koennen[i] = 7; k.Bestand.Nimm(x); ((Kern.Karriere.Geld.Geldthema)k.Geld).BeginneMit(x.Nummer, "WEALTHY", 60000); k.Beziehungen.LerntKennen(ich, x.Nummer, Kennenlernort.Tour); return (k, ich, x.Nummer);
    }
    private static Fahrt Los(Karrierewelt k, string ziel, int leiter, int[] wer, bool ohne = false)
    {
        var f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, ziel, "", leiter, wer, k.Heute.AddDays(2), 4) { OhneHeimreise = ohne }).Fahrt!; for (int i = 0; i < 120 && f.Stand is Fahrtstand.Geplant or Fahrtstand.Hinreise; i++) WeiterspielenTests.Laufe(k, 1); Ist.Gleich(Fahrtstand.AmBerg, f.Stand, "am Berg"); return f;
    }
    /// <summary>Lässt sie am Berg fertig werden und wartet auf die Frage.</summary>
    private static Karrierefrage? Danach(Karrierewelt k, Fahrt f, string art) { for (int i = 0; i < 60; i++) { if (k.Offen(art) is { } da) return da; if (f.Stand is Fahrtstand.Vorbei) return null; k.Weiter(1); foreach (var x in k.Fragen.Offen.Where(x => x.Art != art).ToArray()) k.Fragen.Beantworte(x.Nr, x.OhneAntwort); } return null; }
    private static int Antwort(Karrierewelt k, Karrierefrage f, string schluessel) => f.Antworten.Select((a, i) => (a, i)).First(x => x.a.Schluessel == schluessel).i;

    [Pruefung]
    public static void Wer_bleibt_wohnt_dort_und_reist_von_dort_aus_weiter()
    {
        var (k, ich, _) = Welt(); int vorher = k.Zeit.Reise(ich, ElCapitan, k.Heute).Kosten, nah = k.Zeit.Reise(ich, MontBlanc, k.Heute).Kosten; var f = Los(k, ElCapitan, ich, new[] { ich }); var q = Danach(k, f, "planung/weiter"); Ist.Wahr(q is not null, "am Ende der Tour kommt die Frage"); int konto = k.Geld.Konto(ich);
        k.Fragen.Beantworte(q!.Nr, Antwort(k, q, "karriere_planung.weiter_bleiben_meer")); Ist.Gleich(ElCapitan, k.Zeit.WohntBei(ich), "er wohnt dort"); Ist.Wahr(k.Fahrten.Laufende(ich) is null, "er ist nicht mehr unterwegs"); Ist.Wahr(k.Geld.Konto(ich) > konto, "die bezahlte Heimfahrt bekommt er zurück"); Ist.Wahr(k.Zeit.Reise(ich, ElCapitan, k.Heute).Kosten < vorher / 5, "vor der Tür kostet die Reise fast nichts"); Ist.Wahr(k.Zeit.Reise(ich, MontBlanc, k.Heute).Kosten > nah, "in die Alpen ist es jetzt weit");
        Ist.Gleich(Weltprobe.Stand(k), Weltprobe.Stand(Weltprobe.NachDemLaden(k)), "gespeichert und geladen"); WeiterspielenTests.Laufe(k, 1); int dann = k.Geld.Konto(ich); WeiterspielenTests.Laufe(k, 30); Console.WriteLine($"  ein Monat dort: {dann} auf {k.Geld.Konto(ich)}"); Ist.Wahr(k.Geld.Buchungen(ich).Any(b => b.Was == "Wohnen" && b.Tag > f.BergBis), "das Zimmer kostet etwas"); Ist.Wahr(k.Fahrten.Von(ich).Count == 0 || k.Fahrten.Naechste(ich) is not null, "er kann von dort planen");
        if (k.Zeit.WohntBei(ich).Length > 0) { foreach (var x in k.Fahrten.Von(ich).ToArray()) k.Fahrten.SageAb(x, Platzgrund.Abgesagt); int alt = k.Geld.Konto(ich); k.Verteiler.Schritt(() => k.Planung.FahrHeim(ich)); Ist.Wahr(k.Geld.Konto(ich) < alt, "die Heimfahrt kostet"); for (int i = 0; i < 60 && k.Zeit.WohntBei(ich).Length > 0; i++) k.Weiter(1); } Ist.Gleich("", k.Zeit.WohntBei(ich), "wieder zuhause"); Ist.Wahr(k.Zeit.Reise(ich, MontBlanc, k.Heute).Kosten <= nah * 1.5, "alles rechnet wieder von zuhause");
    }

    [Pruefung]
    public static void Wer_nur_mitgeht_wird_auch_gefragt_wie_es_weitergeht()       // F19
    {
        var (k, ich, freund) = Welt(); var f = Los(k, ElCapitan, freund, new[] { freund, ich }); Karrierefrage? q = null; for (int i = 0; i < 60 && q is null && f.Stand != Fahrtstand.Vorbei; i++) { q = k.Offen("planung/weiter") ?? k.Offen("planung/weiter_mit"); if (q is null) { k.Weiter(1); foreach (var x in k.Fragen.Offen.Where(x => !x.Art.StartsWith("planung/weiter", StringComparison.Ordinal)).ToArray()) k.Fragen.Beantworte(x.Nr, x.OhneAntwort); } }
        Ist.Wahr(q is not null, "er wird gefragt"); k.Kern.Texte.WaehleSprache("de"); Console.WriteLine("  " + k.Kern.Texte.Hole(q!.Text) + " " + string.Join(" / ", q.Antworten.Select(a => k.Kern.Texte.Hole(a)))); Ist.Wahr(q.Antworten.Any(a => a.Schluessel == "karriere_planung.weiter_nein"), "heimfahren geht immer");
    }

    [Pruefung]
    public static void Ohne_Rueckreise_geplant_zahlt_man_nur_den_Hinweg()
    {
        int Kostet(bool ohne) { var (k, ich, _) = Welt(); int vorher = k.Geld.Konto(ich); var f = Los(k, ElCapitan, ich, new[] { ich }, ohne); int reise = -k.Geld.Buchungen(ich).Where(b => b.Was == "Reise").Sum(b => b.Betrag); if (ohne) { var q = Danach(k, f, "planung/weiter"); if (q is not null) { Ist.Gleich("karriere_planung.weiter_bleiben_meer", q.Antworten[q.OhneAntwort].Schluessel, "ohne Antwort bleibt er"); k.Fragen.Beantworte(q.Nr, q.OhneAntwort); } Ist.Gleich(ElCapitan, k.Zeit.WohntBei(ich), "er bleibt dort"); } return reise; }
        int hinUndZurueck = Kostet(false), hin = Kostet(true); Console.WriteLine($"  hin und zurück {hinUndZurueck} M, nur hin {hin} M"); Ist.Wahr(Math.Abs(hinUndZurueck - 2 * hin) <= 2 && hin > 0, "genau die Hälfte");
    }
}
