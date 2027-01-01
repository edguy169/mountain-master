using System.Collections;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Tests.Karriere.Fix11;
using static MountainMaster.Tests.Karriere.Fix11.Innen;

namespace MountainMaster.Tests.Karriere.Beheben;

/// <summary>Geld und Schulden: Für die eigene Figur gilt derselbe Weg wie für alle, und was zurückkommt, kommt genau einmal zurück (REDWM 10, 11, 13, 14, 30, 38 bis 41, 43, 44, 54, 67 und 70).</summary>
public static class GeldBehebenTests
{
    private const string Everest = "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST", Eiger = "OBJ_ALPS_BERNESE_ALPS_EIGER", Denali = "OBJ_ALASKA_YUKON_ALASKA_RANGE_DENALI";

    [Pruefung]
    public static void Nr10_mit_Schulden_lebt_er_den_ganzen_Monat_sparsam_und_die_Zeit_laeuft_weiter()
    {
        var k = Griffe.Welt(3); int ich = k.Spieler; k.Allein(ich); k.Sauber(ich, 0); k.Hat(ich, 100); k.Geld.SetzeLebensart(ich, Lebensart.Normal); var s = k.Geldstand(ich);
        while (k.Heute.Day != 1) WeiterspielenTests.Laufe(k, 1); WeiterspielenTests.Laufe(k, 1); int lohn = k.Geld.Buchungen(ich).Where(b => b.Was == "Lohn").Select(b => b.Betrag).DefaultIfEmpty(0).Max(); Ist.Wahr(lohn > 0, "er hat Lohn");
        k.Hat(ich, -lohn / 2); Tue(k, k.Geld, "Schulden", ich, s); var seit = Feld<DateOnly?>(s, "SchuldenSeit"); Ist.Wahr(seit is not null, "er hat Schulden");
        int vorher = k.Geld.Buchungen(ich).Count; Tue(k, k.Geld, "SpielerMonat", k.Heute.Year, k.Heute.Month); int essen = -k.Geld.Buchungen(ich).Skip(vorher).Where(b => b.Was == "Essen").Sum(b => b.Betrag);
        k.Hat(ich, 100_000); Tue(k, k.Geld, "Schulden", ich, s); vorher = k.Geld.Buchungen(ich).Count; Tue(k, k.Geld, "SpielerMonat", k.Heute.Year, k.Heute.Month); int normal = -k.Geld.Buchungen(ich).Skip(vorher).Where(b => b.Was == "Essen").Sum(b => b.Betrag);
        Ist.Wahr(essen < normal, $"mit Schulden isst er sparsam ({essen} gegen {normal})");
        // Der Lohn macht das Konto für einen Augenblick voll. Am Ende des Monats hat er trotzdem noch Schulden, und die zwölf Monate laufen weiter
        k.Hat(ich, -lohn + 10); Tue(k, k.Geld, "Schulden", ich, s); Setze(s, "SchuldenSeit", k.Heute.AddMonths(-3)); Tue(k, k.Geld, "SpielerMonat", k.Heute.Year, k.Heute.Month);
        Ist.Wahr(k.Geld.Konto(ich) < 0 && Feld<DateOnly?>(s, "SchuldenSeit") == k.Heute.AddMonths(-3), $"die Zeit beginnt nicht jeden Monat neu ({k.Geld.Konto(ich)}, {Feld<DateOnly?>(s, "SchuldenSeit")})");
    }

    [Pruefung]
    public static void Nr11_die_Restschuld_bleibt_beim_Uebernehmen_und_beim_Teilen()
    {
        var k = Griffe.Welt(4); int ich = k.Spieler, er = k.Passend(ich); k.Allein(ich, er); k.Sauber(ich, 20_000); k.Sauber(er, 20_000);
        k.Kredit(er, 10_000, 5, k.Heute.AddMonths(-30)); int rest = k.Rest(er); Ist.Wahr(rest < 6000, "die Hälfte ist weg"); k.Paar(ich, er); int beide = k.Rest(ich) + k.Rest(er); Tue(k, k.Geld, "Trennen", ich, er);
        Ist.Wahr(Math.Abs(beide - k.Rest(ich) - k.Rest(er)) <= 2, $"geteilt ist es genauso viel ({beide} gegen {k.Rest(ich)} und {k.Rest(er)})");
        k.Allein(ich, er); k.Sauber(er, 20_000); k.Kredit(er, 10_000, 5, k.Heute.AddMonths(-30)); k.Leute.Stirbt(ich, Todesart.Unfall); var w = MountainMaster.Kern.Karriere.Ruhm.Weiterspielen.MitNeuem(k.Kern, k.Bestand[er].Kletterer);
        Ist.Gleich(er, w.Spieler, "er ist jetzt die eigene Figur"); Ist.Wahr(Math.Abs(rest - w.Rest(er)) <= 1, $"er schuldet, was er vorher geschuldet hat ({rest} gegen {w.Rest(er)})");
    }

    [Pruefung]
    public static void Nr13_und_14_die_Bank_leiht_der_eigenen_Figur_so_viel_wie_jedem_anderen()
    {
        var k = Griffe.Welt(5); int ich = k.Spieler; k.Allein(ich); k.Sauber(ich, 1000); int Rahmen() => k.Geld.Kreditrahmen(ich).First(a => a.Jahre == 5).Hoechstens; int meiner = Rahmen();
        Setze(k, "<Spieler>k__BackingField", 0); int seiner = Rahmen(); Setze(k, "<Spieler>k__BackingField", ich); Ist.Wahr(seiner > 0 && Math.Abs(meiner - seiner) <= 1, $"am Anfang gleich viel ({meiner} gegen {seiner})");
        int a = k.Freie(1, w => k.Geld.Lohn(w) > 0)[0]; k.Sauber(a, -500); Setze(k.Geldstand(a), "SchuldenSeit", k.Heute); k.Kredit(a, 100, 5, k.Heute); Ist.Wahr(k.Geld.Kreditrahmen(a).Count > 0, "wer im Minus ist, darf trotzdem fragen, nur unbezahlte Raten sperren");
    }

    [Pruefung]
    public static void Nr30_nach_einem_weiten_Umzug_gibt_es_keinen_zweiten_Urlaub()
    {
        foreach (bool spieler in new[] { true, false })
        {
            var k = Griffe.Welt(6); int w = spieler ? k.Spieler : k.Freie(1)[0]; k.Allein(w); k.Sauber(w, 50_000); k.Verteiler.Schritt(() => k.Geld.WechsleBeruf(w, Berufe.Hilfsarbeit)); Setze(k.Geldstand(w), "BerufSeit", k.Heute.AddYears(-3)); int jahr = k.Heute.Year, anspruch = k.Geld.Urlaubsrest(w, jahr);
            k.Verteiler.Schritt(() => k.Geld.NimmFrei(w, k.Heute.AddDays(3), k.Heute.AddDays(13))); int weg = anspruch - k.Geld.Urlaubsrest(w, jahr); Ist.Wahr(weg > 3, "Tage genommen"); while (k.Heute < new DateOnly(jahr, 2, 2)) WeiterspielenTests.Laufe(k, 1);
            string da = k.Bestand[w].Kletterer.Heimat; var ort = k.Leute.Wohnorte.Where(o => o != da && k.Leute.Umzug(w, o) is { Geht: true, StelleBleibt: false, Ausland: false }).FirstOrDefault() ?? k.Leute.Wohnorte.First(o => o != da && k.Leute.Umzug(w, o) is { Geht: true, StelleBleibt: false });
            k.Verteiler.Schritt(() => k.Leute.ZiehtUm(w, ort)); Ist.Wahr(k.Geld.Urlaubsrest(w, jahr) <= anspruch - weg, $"nach dem Umzug nicht mehr als vorher ({anspruch} Tage, {weg} genommen, noch {k.Geld.Urlaubsrest(w, jahr)})");
        }
    }

    [Pruefung]
    public static void Nr38_der_Verlag_verlangt_nur_was_noch_offen_ist()
    {
        var k = Griffe.Welt(7); int ich = k.Spieler; k.Sauber(ich, 0); k.Hat(ich, 50_000); var art = k.Geld.GetType().Assembly.GetType("MountainMaster.Kern.Karriere.Geld.Medienvertrag")!; var m = Activator.CreateInstance(art)!;
        foreach (var (n, x) in new (string, object)[] { ("Nr", 991), ("Wer", ich), ("Fahrt", 7777), ("Vorschuss", 3000), ("Erwartet", 5000), ("Frist", k.Heute.AddDays(5)), ("Was", Medium.Exklusivrechte), ("Art", Medienvertragsart.NurFuerDieTour) }) Setze(m, n, x); Feld<IDictionary>(k.Geld, "_medien").Add(991, m);
        var z = Activator.CreateInstance(k.Geld.GetType().Assembly.GetType("MountainMaster.Kern.Karriere.Geld.Zuschuss")!)!; Setze(z, "Geber", "m991"); Setze(z, "Betrag", 3000); Setze(z, "Rest", 1800); Tue(k, k.Geld, "MedienZurueck", 991, z, false); int ab = k.Merkposten(); Tue(k, k.Geld, "NichtGeliefert", m);
        Ist.Gleich(50_000 - 1200, k.Geld.Konto(ich), "1.800 sind schon wieder beim Verlag"); string satz = k.Kern.Texte.Hole(k.Beziehungen.Tagebuch[^1].Text); Console.WriteLine("  " + satz); Ist.Wahr(k.Merkposten() > ab && !satz.Contains("book") && satz.Contains("paper"), "63: eine Zeitung ist kein Buch");
    }

    [Pruefung]
    public static void Nr39_faellt_ein_bezahlter_Mitfahrer_aus_bekommen_die_Zahler_seinen_Lohn_zurueck()
    {
        var k = Griffe.Welt(8); var l = k.Freie(6); foreach (int w in l) k.Sauber(w, 60_000); var f = k.Fahrt(Everest, 200, 60, Fahrtart.Expedition, l[0], l); k.Verteiler.Schritt(() => k.Geld.SetzeBeitrag(f.Nr, l[2], Beitragsart.Pro, 3000)); Tue(k, k.Geld, "MussStehen", f, true);
        var gezahlt = Feld<IDictionary>(k.Kasse(f.Nr), "Gezahlt"); Ist.Wahr(k.Geld.IstBezahlt(f.Nr) && f.Leute.Count == 6, "bezahlt"); int Da() => l.Where(w => w != l[2]).Sum(k.Geld.Konto); int vorher = Da(), reise = k.Zeit.Reise(l[2], f.Ziel, f.Abreise).Kosten; k.Verteiler.Schritt(() => k.Fahrten.Heraus(f, l[2], Ausfallgrund.Abgesagt));
        Ist.Wahr(Da() - vorher >= 3000, $"Lohn und Reise kommen zurück ({Da() - vorher}, Lohn 3000, Reise {reise})"); Ist.Gleich(reise + 3000, Da() - vorher, "genau das"); _ = gezahlt;
    }

    [Pruefung]
    public static void Nr40_platzt_das_naechste_Ziel_ist_die_gesparte_Heimreise_wieder_weg()
    {
        var k = Griffe.Welt(9); var l = k.Freie(2); foreach (int w in l) k.Sauber(w, 30_000); var von = k.Fahrt(Eiger, 20, 3, Fahrtart.Tour, l[0], l); var neu = k.Fahrt("OBJ_ALPS_PENNINE_ALPS_VALAIS_ALPS_MATTERHORN", 60, 4, Fahrtart.Tour, l[0], l[0]);
        int vorher = k.Geld.Konto(l[0]); var m = k.Planung.GetType().GetMethod("SpartDieHeimreise", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!; k.Verteiler.Schritt(() => m.Invoke(k.Planung, m.GetParameters().Length == 5 ? new object[] { l[0], von, neu.Nr, neu.Ziel, k.Heute } : new object[] { l[0], von, neu.Ziel, k.Heute })); int gut = k.Geld.Konto(l[0]) - vorher;
        Ist.Wahr(gut > 0, $"er hat gespart ({gut})"); k = NachLaden(k); neu = k.Fahrten.Finde(neu.Nr)!; k.Verteiler.Schritt(() => k.Fahrten.SageAb(neu, Platzgrund.Abgesagt)); Ist.Gleich(vorher, k.Geld.Konto(l[0]), "danach ist nichts übrig");
    }
    private static Karrierewelt NachLaden(Karrierewelt k) => Weltprobe.NeuGeladen(k, WeiterspielenTests.MitFragen);

    [Pruefung]
    public static void Nr41_vom_Vertrag_ist_nur_weg_was_in_der_Tour_steckt()
    {
        var k = Griffe.Welt(10); int w = k.Freie(1)[0]; var v = Activator.CreateInstance(k.Geld.GetType().Assembly.GetType("MountainMaster.Kern.Karriere.Geld.Vertrag")!)!; Console.WriteLine("  " + string.Join(",", v.GetType().GetFields().Select(f => f.Name)));
        Setze(v, "Nr", 881); Setze(v, "Wer", w); Setze(v, "Beitrag", 2000); Setze(v, "Rest", 2000); Setze(v, "Geber", ((IEnumerable)Feld<object>(Feld<object>(k.Geld, "R"), "Geber")).Cast<object>().First(g => Feld<bool>(g, "FuerLeute")) is var g0 ? Feld<string>(g0, "Id") : "");
        Feld<IDictionary>(k.Geld, "_vertraege").Add(881, v); Feld<IDictionary>(k.Geld, "_vertragVon")[w] = Liste(v); var f = k.Fahrt(Everest, 200, 60, Fahrtart.Expedition, w, w); Feld<IDictionary>(k.Expeditionen, "_bilanz")[w] = new List<int>(); double traut = 1; for (int i = 1; i < 20 && traut >= 1; i++) { Feld<IDictionary>(k.Expeditionen, "_bilanz")[w] = new List<int> { -i }; traut = k.Expeditionen.Zutrauen(w); } Ist.Wahr(traut is > 0 and < 1, "nach schlechten Touren gibt es nur die Hälfte");
        Tue(k, k.Geld, "FuelleVertraege", f, k.Kasse(f.Nr)); var topf = Feld<IList>(k.Kasse(f.Nr), "Topf"); if (topf.Count == 0) { Console.WriteLine("  der Vertrag zählt für diesen Berg nicht"); Ist.Wahr(false, "Aufbau"); } int drin = topf.Cast<object>().Sum(z => Feld<int>(z, "Betrag")); Ist.Gleich(2000 - drin, Feld<int>(v, "Rest"), "der Rest bleibt im Vertrag");
        k.Verteiler.Schritt(() => k.Fahrten.SageAb(f, Platzgrund.Abgesagt)); Ist.Gleich(2000, Feld<int>(v, "Rest"), "und nach der Absage ist alles wieder da");
    }
    private static object Liste(object x) { var l = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(x.GetType()))!; l.Add(x); return l; }

    [Pruefung]
    public static void Nr43_geht_etwas_Geliehenes_verloren_fehlt_es_dem_der_es_hergegeben_hat()
    {
        var k = Griffe.Welt(11); var l = k.Freie(2); var f = k.Fahrt(Eiger, 1, 3, Fahrtart.Tour, l[0], l); for (int i = 0; i < 12 && f.Stand != Fahrtstand.AmBerg; i++) k.Weiter(1); Ist.Wahr(f.Laeuft, "unterwegs");
        IList Sachen(int w) => Feld<IList>(k.Geldstand(w), "Sachen"); string teil = k.Geld.Ausruestung(l[1]).Select(s => s.Teil).First(t => !Geldregeln.FuerAlle.Contains(t)); string TeilVon(object s) => (string)Rufe(k.Geld, "TeilVon", s)!;
        foreach (var s in Sachen(l[0]).Cast<object>().Where(s => TeilVon(s) == teil).ToArray()) Sachen(l[0]).Remove(s); var eins = Sachen(l[1]).Cast<object>().First(s => TeilVon(s) == teil); var zwei = Activator.CreateInstance(eins.GetType())!; foreach (var n in eins.GetType().GetFields()) n.SetValue(zwei, n.GetValue(eins)); Sachen(l[1]).Add(zwei);
        int Hat() => l.Sum(w => Sachen(w).Cast<object>().Count(s => TeilVon(s) == teil)); Ist.Gleich(2, Hat(), "er hat zwei, der andere keins"); var a = k.Geld.FuerDenBerg(l[0], f.Leute); Ist.Wahr(a[teil] is not null, "geliehen"); Rufe(a, "MerkeVerloren", teil); a[teil] = null; k.Verteiler.Schritt(() => k.Geld.NachDerTour(l[0], a)); Ist.Gleich(1, Hat(), "eins ist weg");
    }

    [Pruefung]
    public static void Nr28_was_verloren_oder_kaputt_ist_erfaehrt_der_Spieler()
    {
        var k = Griffe.Welt(12); int ich = k.Spieler; string teil = k.Geld.Ausruestung(ich)[0].Teil; var a = k.Geld.FuerDenBerg(ich); Rufe(a, "MerkeVerloren", teil); int ab = k.Merkposten(); k.Verteiler.Schritt(() => k.Geld.NachDerTour(ich, a)); Ist.Wahr(k.Merkposten() > ab, "es steht im Tagebuch");
        string en = k.Kern.Texte.Hole(k.Beziehungen.Tagebuch[^1].Text); k.Kern.Texte.WaehleSprache("de"); string de = k.Kern.Texte.Hole(k.Beziehungen.Tagebuch[^1].Text); Console.WriteLine($"  {en} / {de}"); Ist.Wahr(en != de && !de.Contains('@') && !de.Contains('['), "in beiden Sprachen");
    }

    [Pruefung]
    public static void Nr44_der_Alpenverein_kostet_einmal_im_Jahr()
    {
        var k = Griffe.Welt(13); int ich = k.Spieler; k.Sauber(ich, 5000); k.Verteiler.Schritt(() => k.Geld.SetzeAlpenverein(ich, true)); while (k.Heute < new DateOnly(1965, 1, 1)) WeiterspielenTests.Laufe(k, 10); var t = k.Heute; while (t.Month != 12 || t.Day < 2) { WeiterspielenTests.Laufe(k, 1); t = k.Heute; }
        k.Verteiler.Schritt(() => { k.Geld.SetzeAlpenverein(ich, false); k.Geld.SetzeAlpenverein(ich, true); }); WeiterspielenTests.Laufe(k, 32); var l = k.Geld.Buchungen(ich).Where(b => b.Was == "Versicherung" && b.Tag > new DateOnly(t.Year, 2, 1) && b.Tag < new DateOnly(t.Year + 1, 2, 1)).ToArray(); Console.WriteLine("  " + string.Join(", ", l.Select(b => $"{b.Tag} {b.Betrag}"))); Ist.Gleich(1, l.Length, "ein Beitrag in diesem Jahr");
    }

    [Pruefung]
    public static void Nr54_wer_bei_der_Versicherung_schwindelt_zahlt_selbst_und_abgesagt_gibt_es_das_Geld_zurueck()
    {
        var k = Griffe.Welt(14); int ich = k.Spieler; k.Allein(ich); k.Sauber(ich, 50_000); foreach (bool luege in new[] { false, true })
        {
            var f = k.Fahrt(Eiger, 2, 3, Fahrtart.Tour, ich, ich); Ist.Wahr(k.Geld.Versichere(ich, f.Nr, 6, !luege, f.BergAb.Month is 12 or 1 or 2), "versichert"); while (f.Stand != Fahrtstand.AmBerg && f.Stand != Fahrtstand.Geplatzt) k.Weiter(1); int vorher = k.Geld.Konto(ich), ab = k.Merkposten(); k.Verteiler.Schritt(() => k.Geld.BezahleRettung(new[] { ich }, Eiger, 5000));
            Ist.Gleich(luege ? 5000 : 0, vorher - k.Geld.Konto(ich), luege ? "allein, obwohl ein Team angegeben war" : "ehrlich, sie zahlt"); Ist.Wahr(k.Merkposten() > ab, "und er erfährt es"); Console.WriteLine("  " + k.Kern.Texte.Hole(k.Beziehungen.Tagebuch[^1].Text)); while (k.Fahrten.Laufende(ich) is not null) WeiterspielenTests.Laufe(k, 1);
        }
        var g = k.Fahrt(Eiger, 30, 3, Fahrtart.Tour, ich, ich); int da = k.Geld.Konto(ich); Ist.Wahr(k.Geld.Versichere(ich, g.Nr, 6, true, true) || k.Geld.Versichere(ich, g.Nr, 6, true, false), "versichert"); Ist.Wahr(k.Geld.Konto(ich) < da, "bezahlt"); k.Verteiler.Schritt(() => k.Fahrten.SageAb(g, Platzgrund.Abgesagt)); Ist.Gleich(da, k.Geld.Konto(ich), "abgesagt, alles zurück");
    }

    [Pruefung]
    public static void Nr54_der_Spieler_wird_vor_einer_Expedition_gefragt()
    {
        var k = Griffe.Welt(15); int ich = k.Spieler; k.Allein(ich); k.Sauber(ich, 90_000); var l = k.Freie(3).Prepend(ich).ToArray(); foreach (int w in l) k.Sauber(w, 90_000); var f = k.Fahrt(Denali, 200, 30, Fahrtart.Expedition, ich, l); Tue(k, k.Geld, "MussStehen", f, true); var q = k.Offen("geld/versicherung");
        Ist.Wahr(!k.ImKader(ich), "nicht im Kader"); Ist.Wahr(q is not null, "er wird gefragt"); Console.WriteLine("  " + k.Kern.Texte.Hole(q!.Text) + " " + string.Join(" / ", q.Antworten.Select(k.Kern.Texte.Hole))); int da = k.Geld.Konto(ich); k.Fragen.Beantworte(q.Nr, 0); Ist.Wahr(k.Geld.Konto(ich) < da, "versichert und bezahlt");
    }

    [Pruefung]
    public static void Nr67_und_70_was_angezeigt_wird_stimmt_mit_dem_Gebuchten()
    {
        var k = Griffe.Welt(16); int ich = k.Spieler, er = k.Passend(ich); k.Allein(ich, er); k.Sauber(ich, 20_000); k.Sauber(er, 20_000); int allein = k.Geld.Haushalt(ich).Wohnkosten; k.Paar(ich, er); int ab = k.Geld.Buchungen(ich).Count; var h = k.Geld.Haushalt(ich); Tue(k, k.Geld, "SpielerMonat", k.Heute.Year, k.Heute.Month); var b = k.Geld.Buchungen(ich).Skip(ab).ToArray();
        Ist.Gleich(h.Wohnkosten, -b.Where(x => x.Was == "Wohnen").Sum(x => x.Betrag), $"Wohnen (allein {allein})"); Ist.Wahr(k.Beziehungen.KontoBei(er) == 0, "jeder hat sein Konto");
        k.Sauber(ich, 5000); int rahmen = k.Geld.Kreditrahmen(ich).First(a => a.Jahre == 5).Hoechstens; Ist.Wahr(rahmen > 20, "Rahmen"); k.Verteiler.Schritt(() => k.Geld.FragtBank(rahmen, 5)); var q = k.Offen("geld/bank")!; k.Kredit(ich, rahmen / 2, 5, k.Heute); k.Fragen.Beantworte(q.Nr, 0); var t = k.Beziehungen.Tagebuch[^1].Text; Ist.Wahr(t.Schluessel.EndsWith("bank_nein_lohn") && t.Werte["hoechstens"] != "0", "so viel ginge noch: " + k.Kern.Texte.Hole(t));
    }

    [Pruefung]
    public static void Systemwechsel_wer_im_Westen_bleibt_zahlt_keinen_Umzug()
    {
        var k = Griffe.Welt(17); int w = k.Spieler; k.Allein(w); k.Sauber(w, 4000); k.Bestand[w].Kletterer.Land = "POLISH"; k.Bestand[w].Kletterer.Heimat = k.Leute.Wohnorte.First(o => o.Contains("TATRA", StringComparison.OrdinalIgnoreCase) || o == "Warsaw"); k.Verteiler.Schritt(() => Rufe(k.Expeditionen, "BleibtImWesten", w, "Schweiz")); Ist.Gleich(0, k.Geld.Konto(w), "sein Geld ist zuhause geblieben, mehr nicht"); Ist.Wahr(k.Leute.Wohnland(w) == "SWISS", "er wohnt dort");
    }
}
