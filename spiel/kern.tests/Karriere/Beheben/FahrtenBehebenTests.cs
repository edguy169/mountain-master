using System.Collections;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Tests.Karriere.Expeditionen;
using static MountainMaster.Tests.Karriere.Expeditionen.Expeditionsprobe;
using static MountainMaster.Tests.Karriere.Fix11.Innen;

namespace MountainMaster.Tests.Karriere.Beheben;

/// <summary>REDWM 2 bis 7 und 17 bis 27: Wird eine Fahrt verschoben, abgesagt oder von einem anderen geleitet, wandert alles mit, und der Spieler erfährt es.</summary>
public static class FahrtenBehebenTests
{
    private const string Eiger = "OBJ_ALPS_BERNESE_ALPS_EIGER", Pumori = EinladungTests.Pumori;
    private static string Ein(Karrierewelt k, Func<Berginfo, bool> f) => k.Regeln.Berge.Alle.First(f).Id;
    private static void Verschiebe(Karrierewelt k, Fahrt f, DateOnly ab) { IReadOnlyList<int> nein = Array.Empty<int>(); k.Verteiler.Schritt(() => nein = k.Fahrten.Verschiebe(f, ab)); Ist.Gleich(0, nein.Count, "alle können"); }
    private static string[] Neu(Karrierewelt k, int ab) => k.Beziehungen.Tagebuch.Skip(ab).Select(z => k.Kern.Texte.Hole(z.Text)).ToArray();

    [Pruefung]
    public static void Nr2_und_6_nach_vorn_verlegt_bleibt_keine_alte_Erinnerung_liegen()
    {
        var (k, ich, _, fr) = Lage(200000); var f = Plane(k, ich, fr.Append(ich).ToArray(), Pumori, Expeditionsart.Selbststaendig, 15); Raeume(k); k.Verteiler.Schritt(() => { foreach (int w in fr.Skip(1)) k.Fahrten.Heraus(f, w, Ausfallgrund.Abgesagt); }); var neu = f.Abreise.AddDays(-60); Console.WriteLine($"  {k.Heute}, statt {f.Abreise} am {neu}"); Verschiebe(k, f, neu); int doppelt = 0;
        for (int i = 0; i < 420 && k.Fahrten.Finde(f.Nr) is { Stand: Fahrtstand.Geplant }; i++)
        {
            k.Weiter(1); doppelt = Math.Max(doppelt, k.Fragen.Offen.Count(q => q.Art == "expeditionen/material" && q.Zahl == f.Nr)); foreach (var q in k.Fragen.Offen.Where(q => q.Art is not "expeditionen/material").ToArray()) k.Fragen.Beantworte(q.Nr, q.Art == "expeditionen/leer" ? Math.Max(0, q.Angabe.Split(' ').ToList().IndexOf("heimlich")) : q.Art == "expeditionen/fehlt" ? q.Angabe.Split(' ').ToList().IndexOf("so") : q.Art.StartsWith("planung/", StringComparison.Ordinal) ? q.OhneAntwort : q.Vorschlag);      // eine Einladung, die in die Zeit fällt, würde die Fahrt absagen
        }
        Ist.Wahr(doppelt <= 1, "dieselbe Frage nur einmal"); Ist.Wahr(k.Heute > neu.AddDays(-30), "ohne Absturz bis kurz vor die Abreise: " + k.Heute);
    }

    [Pruefung]
    public static void Nr3_und_4_Zahltag_und_Urlaub_wandern_mit()
    {
        var k = Griffe.Welt(61); var l = k.Freie(2, w => k.Geld.Beruf(w) is Berufe.Buero or Berufe.Handwerk); foreach (int w in l) k.Sauber(w, 20000); var f = k.Fahrt(Eiger, 60, 6, Fahrtart.Tour, l[0], l); var alt = k.Geld.Zahltag(f); object? Frei(int w) => Feld<IList>(k.Geldstand(w), "Frei").Cast<object>().FirstOrDefault(x => Feld<int>(x, "Fahrt") == f.Nr);
        Ist.Wahr(Frei(l[1]) is not null, "Urlaub ist eingetragen"); Verschiebe(k, f, f.Abreise.AddYears(1)); Ist.Gleich(f.Abreise, Feld<DateOnly>(Frei(l[1])!, "Von"), "der Urlaub liegt am neuen Tag"); Ist.Gleich(f.Rueckkehr.AddDays(-1), Feld<DateOnly>(Frei(l[1])!, "Plan"), "bis zur Heimkehr");
        while (k.Heute < alt.AddDays(3)) { k.Weiter(1); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); } Ist.Gleich(Fahrtstand.Geplant, f.Stand, "sie steht noch"); Ist.Wahr(!k.Geld.IstBezahlt(f.Nr), "am alten Tag kassiert niemand"); Ist.Wahr(l.All(f.Leute.Contains), "und niemand fliegt heraus");
    }

    [Pruefung]
    public static void Nr5_die_Foerderung_wandert_mit_und_ist_nach_der_Absage_wieder_da()
    {
        var k = Griffe.Welt(62); int w = k.Freie(1)[0]; var v = Activator.CreateInstance(k.Geld.GetType().Assembly.GetType("MountainMaster.Kern.Karriere.Geld.Vertrag")!)!; var geber = ((IEnumerable)Feld<object>(Feld<object>(k.Geld, "R"), "Geber")).Cast<object>().First(g => Feld<bool>(g, "FuerLeute"));
        Setze(v, "Nr", 882); Setze(v, "Wer", w); Setze(v, "Beitrag", 2000); Setze(v, "Rest", 2000); Setze(v, "Geber", Feld<string>(geber, "Id")); var liste = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(v.GetType()))!; liste.Add(v); Feld<IDictionary>(k.Geld, "_vertraege").Add(882, v); Feld<IDictionary>(k.Geld, "_vertragVon")[w] = liste;
        var f = k.Fahrt("OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST", 200, 60, Fahrtart.Expedition, w, w); Tue(k, k.Geld, "FuelleVertraege", f, k.Kasse(f.Nr)); int drin = Feld<IList>(k.Kasse(f.Nr), "Topf").Cast<object>().Sum(z => Feld<int>(z, "Betrag")); Ist.Wahr(drin > 0, "der Vertrag zahlt mit"); Ist.Gleich(2000 - drin, Feld<int>(v, "Rest"), "aus diesem Jahr");
        Verschiebe(k, f, f.Abreise.AddYears(1)); k.Verteiler.Schritt(() => k.Fahrten.SageAb(f, Platzgrund.Abgesagt)); Ist.Gleich((2000, 0), (Feld<int>(v, "Rest"), Feld<int>(v, "Vorgriff")), "alles wieder frei");
    }

    [Pruefung]
    public static void Nr17_wer_gestrichen_wird_oder_wessen_Fahrt_platzt_erfaehrt_warum()
    {
        // Das Geld fehlt am Zahltag: Die anderen fahren ohne ihn
        var k = Griffe.Welt(63); k.Kern.Texte.WaehleSprache("de"); int ich = k.Spieler; var l = k.Freie(3); foreach (int w in l) k.Sauber(w, 30000); k.Sauber(ich, 30000); var f = k.Fahrt(Eiger, 20, 6, Fahrtart.Tour, l[0], l.Append(ich).ToArray()); int ab = k.Merkposten(); k.Hat(ich, 0); Tue(k, k.Geld, "MussStehen", f, true); if (f.Leute.Contains(ich)) throw new PruefungFehlt("Aufbau: er konnte zahlen");
        var neu = Neu(k, ab); Console.WriteLine("  " + string.Join(" / ", neu)); Ist.Wahr(neu.Any(s => s.Contains("Eiger")), "es steht da, dass er nicht mitfährt");
        // Der Leiter hat kein Geld und niemand springt ein
        foreach (var grund in new[] { Platzgrund.KeinGeld, Platzgrund.ZuWenigLeute, Platzgrund.KeineGenehmigung, Platzgrund.Abgesagt }) { k = Griffe.Welt(64); k.Kern.Texte.WaehleSprache("de"); l = k.Freie(1); f = k.Fahrt(Eiger, 30, 6, Fahrtart.Tour, l[0], l[0], k.Spieler); ab = k.Merkposten(); k.Verteiler.Schritt(() => k.Fahrten.SageAb(f, grund)); neu = Neu(k, ab); Console.WriteLine("  " + string.Join(" / ", neu)); Ist.Wahr(neu.Any(s => s.Contains("Eiger")), grund + " steht nirgends"); }
    }

    [Pruefung]
    public static void Nr18_und_20_faellt_der_Leiter_aus_erfaehrt_er_es_und_wird_an_alles_erinnert()
    {
        var (k, ich, _, fr) = Lage(200000); k.Kern.Texte.WaehleSprache("de"); var f = Plane(k, fr[0], new[] { fr[0], ich }, Pumori, Expeditionsart.Selbststaendig, 15); Raeume(k); int ab = k.Merkposten(); k.Verteiler.Schritt(() => k.Fahrten.Heraus(f, fr[0], Ausfallgrund.Verletzt)); Ist.Gleich(ich, f.Leiter, "er leitet jetzt"); var neu = Neu(k, ab); Console.WriteLine("  " + string.Join(" / ", neu));
        Ist.Wahr(neu.Length >= 2, "wer ausfällt und wer jetzt leitet"); Ist.Wahr(k.Vormerkliste.Fuer(ich).Any(v => v.Art == "expeditionen/erinnerung" && v.Zahl == f.Nr), "die Erinnerungen kommen jetzt zu ihm");
    }

    [Pruefung]
    public static void Nr19_ein_neuer_Leiter_braucht_eine_Genehmigung_wenn_der_alte_keine_brauchte()
    {
        var k = Griffe.Welt(65, 120); string berg = Ein(k, b => b.Laender.Count == 1 && b.Laender[0] == "Indien" && b.Hoehe > 6500 && k.Expeditionen.Genehmigung(b.Id, new DateOnly(1975, 5, 1), 3).Stand == Genehmigungsstand.Noetig); while (k.Heute.Year < 1970) { k.Weiter(30); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); }
        var l = k.Freie(3); string heim = k.Bestand[l[0]].Kletterer.Land; k.Bestand[l[0]].Kletterer.Land = "INDIAN"; k.Bestand[l[1]].Kletterer.Land = "GERMAN"; k.Bestand[l[2]].Kletterer.Land = "GERMAN"; var f = k.Fahrt(berg, 300, 40, Fahrtart.Expedition, l[0], l); Ist.Wahr(k.Expeditionen.DarfLos(f.Nr), "der Inder braucht keine"); k.Verteiler.Schritt(() => k.Fahrten.Heraus(f, l[0], Ausfallgrund.Abgesagt)); if (f.Stand != Fahrtstand.Geplant) return;
        Ist.Wahr(!k.Expeditionen.DarfLos(f.Nr), "der neue Leiter schon"); while (k.Fahrten.Finde(f.Nr) is { Stand: Fahrtstand.Geplant }) { k.Weiter(1); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); } Ist.Wahr(f.Stand == Fahrtstand.Geplatzt || k.Expeditionen.DarfLos(f.Nr), "ohne fährt niemand los");
    }

    [Pruefung]
    public static void Nr22_und_23_auf_eine_Einladung_kommt_immer_eine_Antwort()
    {
        var k = Griffe.Welt(66); k.Kern.Texte.WaehleSprache("de"); int ich = k.Spieler; var l = k.Freie(2); k.Beziehungen.LerntKennen(ich, l[0], Kennenlernort.Tour); k.Beziehungen.LerntKennen(ich, l[1], Kennenlernort.Tour); var f = k.Fahrt(Eiger, 60, 6, Fahrtart.Tour, ich, ich); int ab = k.Merkposten(); k.Verteiler.Schritt(() => k.Expeditionen.LadeEin(f.Nr, l[0])); k.Weiter(1); var neu = Neu(k, ab); Console.WriteLine("  " + string.Join(" / ", neu)); Ist.Wahr(neu.Any(s => s.Contains(k.Bestand[l[0]].Name) && s.Contains("kommt")), "er hört, ob er mitkommt");
        k.Kalender.SetzeHalt(Anhaltegrund.Einladung, false); ab = k.Merkposten(); k.Halte(Anhaltegrund.Einladung, l[1], TextRef.Von("karriere_expeditionen.kommt_mit", ("wer", k.Bestand[l[1]].Name), ("ziel", "Eiger"))); Ist.Gleich(1, k.Merkposten() - ab, "auch wenn das Spiel dafür nicht anhält");
    }

    [Pruefung]
    public static void Nr21_vor_der_Zusage_steht_da_was_wegfaellt()
    {
        var (k, ich, leiter, fr) = Lage(200000); k.Kern.Texte.WaehleSprache("de"); var x = Plane(k, leiter, fr.Append(leiter).ToArray(), Pumori, Expeditionsart.Selbststaendig, 12); Raeume(k); var eigene = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, Eiger, "", ich, new[] { ich }, x.Abreise.AddDays(5), 4)).Fahrt!; Raeume(k); k.Verteiler.Schritt(() => k.Expeditionen.LadeEin(x.Nr, ich));
        var q = k.Offen("expeditionen/einladung") ?? throw new PruefungFehlt("keine Einladung"); string ja = k.Kern.Texte.Hole(q.Antworten[0]); Console.WriteLine("  " + ja); Ist.Wahr(ja.Contains("Eiger"), ja); Ist.Gleich(Fahrtstand.Geplant, eigene.Stand, "bis dahin bleibt sie");
    }

    [Pruefung]
    public static void Nr25_ohne_Geld_wird_gesagt_was_nicht_geht()
    {
        var k = Griffe.Welt(67); k.Kern.Texte.WaehleSprache("de"); int ich = k.Spieler; k.Sauber(ich, 0); int ab = k.Merkposten(); Tue(k, k.Expeditionen, "LagereEin", ich, Pumori, 500.0); var neu = Neu(k, ab); Console.WriteLine("  " + string.Join(" / ", neu)); Ist.Wahr(neu.Length > 0, "das Material ist weg, und niemand sagt es");
    }

    [Pruefung]
    public static void Nr26_liegt_die_Frist_nah_wird_gleich_gefragt()
    {
        var (k, ich, _, fr) = Lage(200000); k.Kern.Texte.WaehleSprache("de"); var f = Plane(k, ich, fr.Append(ich).ToArray(), Pumori, Expeditionsart.Selbststaendig, 15); Raeume(k); var frist = k.Expeditionen.Fristen(f.Nr).First(x => x.Art == Fristart.Material).Bis; Verschiebe(k, f, f.Abreise.AddDays(-(frist.DayNumber - k.Heute.DayNumber - 8))); frist = k.Expeditionen.Fristen(f.Nr).First(x => x.Art == Fristart.Material).Bis; Console.WriteLine($"  heute {k.Heute}, letztes Schiff {frist}"); bool gefragt = false; for (int i = 0; i < 8 && !gefragt; i++) { k.Weiter(1); gefragt = k.Offen("expeditionen/material") is not null; } Ist.Wahr(gefragt, "die Frage nach dem Material kommt");
    }

    [Pruefung]
    public static void Nr27_Raub_und_Freilassung_haben_einen_Satz()
    {
        foreach (var art in new[] { Zwischenfallart.Raub, Zwischenfallart.Entfuehrt, Zwischenfallart.Ueberfall }) { var k = Griffe.Welt(68); int ich = k.Spieler; var f = k.Fahrt(Eiger, 30, 6, Fahrtart.Tour, ich, ich); int ab = k.Merkposten(); k.Verteiler.Schritt(() => k.Verteiler.Melde(new Zwischenfall(f, art, Array.Empty<int>()))); Ist.Wahr(k.Merkposten() > ab, art + " steht nirgends"); ab = k.Merkposten(); k.Verteiler.Schritt(() => k.Verteiler.Melde(new Freigekommen(f, new[] { ich }))); Ist.Wahr(k.Merkposten() > ab, "frei"); }
    }
}
