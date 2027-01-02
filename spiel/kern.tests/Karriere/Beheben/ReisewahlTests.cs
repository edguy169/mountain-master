using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere.Fix11;
using MountainMaster.Tests.Karriere.Geld;

namespace MountainMaster.Tests.Karriere.Beheben;

/// <summary>Womit man fährt, wählt der Spieler selbst (P73, AUFTRAG_WM_BEHEBEN Teil D).</summary>
public static class ReisewahlTests
{
    private const string ElCapitan = "OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_EL_CAPITAN", MontBlanc = "OBJ_ALPS_MONT_BLANC_MASSIF_MONT_BLANC", Everest = "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST";
    internal static (Karrierewelt K, int Ich, int Freund) Welt(int geld = 20000)
    {
        var k = Weltprobe.Neu(120, 3, WeiterspielenTests.MitFragen, true); WeiterspielenTests.Laufe(k, 3); int ich = k.Spieler; k.Bestand[ich].Kletterer.Land = "GERMAN"; k.Bestand[ich].Kletterer.Heimat = "München"; ((Kern.Karriere.Geld.Geldthema)k.Geld).BeginneMit(ich, "OFFICE_ADMIN", geld);
        var x = Geldprobe.Mensch(k.Kern, "GERMAN", "München", 30); for (int i = 0; i < 10; i++) x.Koennen[i] = 7; k.Bestand.Nimm(x); ((Kern.Karriere.Geld.Geldthema)k.Geld).BeginneMit(x.Nummer, "WEALTHY", 60000); k.Beziehungen.LerntKennen(ich, x.Nummer, Kennenlernort.Tour); return (k, ich, x.Nummer);
    }
    private static Fahrt Plane(Karrierewelt k, string ziel, int leiter, int[] wer, int in_ = 12, int tage = 5, Reisewahl? wahl = null)
    {
        var ab = k.Heute.AddDays(in_); Fahrt? f = null; using var _ = wahl is null ? null : k.Zeit.Entwirf(new Reiseentwurf(ziel, ab, tage, wer, k.Regeln.Fahrtart(ziel), wahl)); k.Verteiler.Schritt(() => f = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, ziel, "", leiter, wer, ab, tage)).Fahrt); return f!;
    }
    private static void Auto(Karrierewelt k, int wer, Fahrzeug was) { k.Geld.Bekomme(wer, 10000, Einnahme.Sonstiges); k.Verteiler.Schritt(() => k.Geld.KaufeFahrzeug(wer, was)); Ist.Gleich(was, k.Geld.Haushalt(wer).Fahrzeug, "das Auto"); }
    private static void Waehle(Karrierewelt k, Fahrt f, Func<Reisewahl, Reisewahl> wie) => k.Verteiler.Schritt(() => k.Zeit.WaehleReise(f, wie(k.Zeit.Reisewahl(f))));
    private static void Bis(Karrierewelt k, Fahrt f, Fahrtstand stand) { for (int i = 0; i < 200 && f.Stand != stand; i++) { Ist.Wahr(f.Stand is not Fahrtstand.Geplatzt, "geplatzt"); k.Weiter(1); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); } Ist.Gleich(stand, f.Stand, "so weit"); }
    private static Reisezeile Hin(Reiseauskunft q, string id) => q.Hin.First(z => z.Id == id);
    private static void Zeige(Reiseauskunft q) { foreach (var (n, l) in new[] { ("hin", q.Hin), ("heim", q.Zurueck) }) foreach (var z in l) Console.WriteLine($"       {n} {(z.An ? "*" : " ")}{(z.Vorschlag ? "v" : " ")} {z.Id}: {z.Preis} M, {z.Dauer} Tage, {z.FreiKg:0} kg, da {z.Da:dd.MM.} {z.Grund}"); foreach (var b in q.Berg) Console.WriteLine($"       berg {(b.An ? "*" : " ")}{(b.Vorschlag ? "v" : " ")} fliegt {b.Fliegt}: {b.Preis} M, {b.Gehtage} Gehtage {b.Grund}"); Console.WriteLine($"       am Berg {q.AmBerg:dd.MM.}, daheim {q.Daheim:dd.MM.}, {q.Kosten} M"); }

    [Pruefung]
    public static void Jede_Art_steht_mit_Preis_Dauer_und_Gepaeck_da_und_was_nicht_geht_mit_Grund()
    {
        var (k, ich, _) = Welt(); Reiseauskunft Q(string ziel, Reisewahl? w = null) => k.Zeit.Reisewege(new Reiseentwurf(ziel, k.Heute.AddDays(12), 5, new[] { ich }, Fahrtart.Tour, w ?? new()))!; string vorher = Weltprobe.Stand(k); var nah = Q(MontBlanc); var weit = Q(ElCapitan); Zeige(nah); Zeige(weit); Ist.Gleich(vorher, Weltprobe.Stand(k), "Ansehen ändert nichts");
        Ist.Gleich(Reisegrund.Geht, Hin(nah, "trampen").Grund, "trampen geht auch mit Geld"); Ist.Gleich(0, Hin(nah, "trampen").Preis, "und kostet nichts"); Ist.Gleich(Reisegrund.KeinAuto, Hin(nah, "auto").Grund, "ohne Auto"); Ist.Wahr(Hin(nah, "bahn") is { Vorschlag: true, An: true, FreiKg: > 20 }, "vorgeschlagen ist die Bahn");
        Ist.Gleich(Reisegrund.Meer, Hin(weit, "trampen").Grund, "über das Meer trampt keiner"); Ist.Wahr(Hin(weit, "schiff") is { Grund: Reisegrund.Geht, FreiKg: 100 } s && s.Dauer > 10 && Hin(weit, "flugzeug") is { FreiKg: 20 } fl && fl.Preis > s.Preis, "Schiff und Flugzeug");
        var wie = k.Zeit.Reise(ich, MontBlanc, k.Heute.AddDays(12)); Ist.Gleich(wie.Kosten, nah.Kosten, "der Vorschlag kostet, was das Spiel bisher nahm"); k.Geld.Zahle(ich, k.Geld.Konto(ich) - 500, Zahlgrund.Sonstiges); Ist.Gleich(Reisegrund.KeinGeld, Hin(Q(ElCapitan), "flugzeug").Grund, "dafür reicht es nicht");
    }

    [Pruefung]
    public static void Hin_und_zurueck_getrennt_und_alles_rechnet_damit()
    {
        var (k, ich, _) = Welt(); var f = Plane(k, MontBlanc, ich, new[] { ich }, wahl: new Reisewahl("trampen", "bahn")); var q = k.Zeit.Reisewege(f)!; Zeige(q); int hin = f.BergAb.DayNumber - f.Abreise.DayNumber; Ist.Wahr(hin >= 2, "trampen dauert"); Ist.Gleich(q.AmBerg, f.BergAb, "Ankunft"); Ist.Gleich(q.Daheim, f.Rueckkehr, "Heimkehr");
        Ist.Wahr(q.Zurueck.First(z => z.An) is { Id: "bahn", Preis: > 0 } b && q.Kosten == b.Preis, "hin umsonst, zurück mit der Bahn"); Ist.Gleich(q.Kosten, k.Zeit.Reise(ich, MontBlanc, f.Abreise).Kosten, "so rechnet auch das Geld"); while (k.Heute < f.Abreise.AddDays(-1)) k.Weiter(1); k.Weiter(1); Ist.Gleich(Fahrtstand.Hinreise, f.Stand, "unterwegs");
        Ist.Gleich(-q.Kosten, k.Geld.Buchungen(ich).Where(x => x.Was == "Reise" && x.Tag == f.Abreise).Sum(x => x.Betrag), "bezahlt ist genau das"); Bis(k, f, Fahrtstand.AmBerg); Ist.Gleich(q.AmBerg, k.Heute, "an dem Tag sind sie da"); Bis(k, f, Fahrtstand.Rueckreise); Ist.Gleich(k.Heute.AddDays(Math.Max(1, (int)Math.Ceiling(q.Zurueck.First(z => z.An).Dauer - .5))), f.Rueckkehr, "die Heimfahrt dauert so lange wie gewählt");
    }

    [Pruefung]
    public static void Zu_spaet_fuers_Team_steht_vorher_da()
    {
        var (k, ich, freund) = Welt(); var f = Plane(k, MontBlanc, freund, new[] { freund, ich }); var q = k.Zeit.Reisewege(f)!; Zeige(q); var t = Hin(q, "trampen"); Ist.Gleich(Reisegrund.ZuSpaet, t.Grund, "zu spät"); Ist.Gleich(t.Da.DayNumber - f.BergAb.DayNumber, t.Tage, "so viele Tage"); Waehle(k, f, w => w with { Hin = "trampen" }); Ist.Gleich("", k.Zeit.Reisewahl(f).Hin, "und geht nicht"); Ist.Wahr(q.Berg.All(b => b.An || b.Grund == Reisegrund.NurLeiter), "über den Flug entscheidet der Leiter");
        // Leitet er selbst, warten die anderen auf ihn, wenn sie so lange können
        var g = Plane(k, MontBlanc, ich, new[] { ich, freund }, 40); var ab = g.BergAb; Waehle(k, g, w => w with { Hin = "trampen" }); Ist.Wahr(g.BergAb > ab, "das Team kommt später an"); Waehle(k, g, w => w with { Hin = "" }); Ist.Gleich(ab, g.BergAb, "und wieder zurück"); var besetzt = Plane(k, ElCapitan, freund, new[] { freund }, g.Rueckkehr.DayNumber - k.Heute.DayNumber); Ist.Wahr(besetzt is not null && Hin(k.Zeit.Reisewege(g)!, "trampen") is { Grund: Reisegrund.TeamKannNicht } z && z.Wer == freund, "der Freund hat danach schon etwas vor");
    }

    [Pruefung]
    public static void Umentscheiden_geht_bis_zur_Abreise_und_zurueck_bis_zur_Heimfahrt()
    {
        var (k, ich, _) = Welt(); var f = Plane(k, MontBlanc, ich, new[] { ich }); var ab = f.BergAb; Waehle(k, f, w => w with { Hin = "trampen", Zurueck = "trampen" }); Ist.Wahr(f.BergAb > ab, "später da"); var frei = k.Geld.Urlaub(ich, f.Abreise, f.Rueckkehr); Waehle(k, f, w => w with { Hin = "bahn", Zurueck = "bahn" }); Ist.Gleich(ab, f.BergAb, "wieder wie vorher"); var post = k.Beziehungen; Bis(k, f, Fahrtstand.AmBerg); Ist.Gleich(0, k.Zeit.Reisewege(f)!.Hin.Count, "hin ist vorbei");
        int konto = k.Geld.Konto(ich), preis = k.Zeit.Reisewege(f)!.Zurueck.First(z => z.Id == "bahn").Preis; var heim = f.Rueckkehr; Waehle(k, f, w => w with { Zurueck = "trampen" }); Ist.Gleich(konto + preis, k.Geld.Konto(ich), "die Bahn bekommt er zurück"); Ist.Wahr(f.Rueckkehr > heim, "dafür ist er später zuhause"); Waehle(k, f, w => w with { Zurueck = "bahn" }); Ist.Gleich(konto, k.Geld.Konto(ich), "und doch wieder die Bahn"); Ist.Gleich(heim, f.Rueckkehr, "wie vorher"); Waehle(k, f, w => w with { Zurueck = "trampen" });
        Bis(k, f, Fahrtstand.Rueckreise); int tage = f.Rueckkehr.DayNumber - k.Heute.DayNumber; Ist.Wahr(tage >= 2, "er trampt heim"); k.Weiter(1); Ist.Wahr(k.Zeit.Reisewege(f) is null, "unterwegs ist nichts mehr zu wählen"); Bis(k, f, Fahrtstand.Vorbei);
    }

    [Pruefung]
    public static void Die_Wahl_steht_im_Spielstand_und_alte_Staende_laden_weiter()
    {
        var (k, ich, _) = Welt(); var f = Plane(k, MontBlanc, ich, new[] { ich }, wahl: new Reisewahl("trampen", "bahn")); var b = Weltprobe.NachDemLaden(k); Ist.Gleich(Weltprobe.Stand(k), Weltprobe.Stand(b), "gespeichert und geladen"); Ist.Gleich(new Reisewahl("trampen", "bahn"), b.Zeit.Reisewahl(b.Fahrten.Finde(f.Nr)!), "die Wahl ist noch da"); var c0 = b.Fahrten.Finde(f.Nr)!; while (b.Heute < f.Abreise) b.Weiter(1); while (k.Heute < f.Abreise) k.Weiter(1); int Bezahlt(Karrierewelt w) => w.Geld.Buchungen(w.Spieler).Where(x => x.Was == "Reise" && x.Tag == f.Abreise).Sum(x => x.Betrag); Ist.Wahr(Bezahlt(k) < 0, "bezahlt"); Ist.Gleich(Bezahlt(k), Bezahlt(b), "nach dem Laden kostet es dasselbe"); Ist.Gleich(f.Rueckkehr, c0.Rueckkehr, "und dauert so lange");
        // Ein Stand von vorher kennt die Wahl nicht
        var (c, wer, _) = Welt(); var g = Plane(c, MontBlanc, wer, new[] { wer }); Ist.Wahr(!Weltprobe.Stand(c).Contains("reisewahl", StringComparison.Ordinal), "ohne Wahl steht nichts im Stand"); Ist.Gleich(new Reisewahl(), Weltprobe.NachDemLaden(c).Zeit.Reisewahl(g), "und nichts gilt");
    }

    [Pruefung]
    public static void Mitfahren_und_mitnehmen_sind_eigene_Zeilen()
    {
        var (k, ich, freund) = Welt(); Auto(k, freund, Fahrzeug.KleinesAuto); var f = Plane(k, MontBlanc, ich, new[] { ich, freund }); var q = k.Zeit.Reisewege(f)!; Zeige(q); string id = Reisewahl.Mitfahren + freund; var mit = Hin(q, id); Ist.Wahr(mit is { Art: Reiseart.Auto, FreiKg: > 50 } && mit.Fahrer == freund && mit.Mit!.SequenceEqual(new[] { freund }), "im Auto vom Freund");
        Waehle(k, f, w => w with { Hin = id, Zurueck = "trampen" }); q = k.Zeit.Reisewege(f)!; Ist.Gleich(mit.Preis, q.Kosten, "hin das halbe Benzin, zurück umsonst"); while (k.Heute < f.Abreise) k.Weiter(1); int seins = -k.Geld.Buchungen(freund).Where(x => x.Tag == f.Abreise && x.Was == "Reise").Sum(x => x.Betrag); if (seins > 0) Ist.Wahr(seins > 2 * mit.Preis, $"der Freund fährt allein heim und zahlt mehr: {seins}"); Ist.Gleich(-q.Kosten, k.Geld.Buchungen(ich).Where(x => x.Tag == f.Abreise && x.Was == "Reise").Sum(x => x.Betrag), "bezahlt");
        var (c, er, sie) = Welt(); Auto(c, er, Fahrzeug.GrossesAuto); var g = Plane(c, MontBlanc, er, new[] { er, sie }); var r = c.Zeit.Reisewege(g)!; Zeige(r); Waehle(c, g, w => w with { Hin = Reisewahl.Mitnehmen }); r = c.Zeit.Reisewege(g)!; Ist.Wahr(Hin(r, Reisewahl.Mitnehmen).An && Hin(r, Reisewahl.Mitnehmen).Preis < Hin(r, "auto").Preis, "zu zweit ist es billiger"); Ist.Wahr(r.Zurueck.Where(z => z.Grund == Reisegrund.Geht).All(z => z.Art == Reiseart.Auto) && r.Zurueck.Any(z => z.Grund == Reisegrund.AutoDort), "das Auto muss wieder heim");
        // Kommt der mit dem Auto nicht mit, erfährt er es
        var (d, ich2, f2) = Welt(); Auto(d, f2, Fahrzeug.KleinesAuto); var h = Plane(d, MontBlanc, ich2, new[] { ich2, f2 }); Waehle(d, h, w => w with { Hin = Reisewahl.Mitfahren + f2 }); Halt? halt; d.Verteiler.Schritt(() => d.Fahrten.Heraus(h, f2, Ausfallgrund.Abgesagt)); var lauf = d.Weiter(1); halt = lauf.Halte.FirstOrDefault(x => x.Text?.Schluessel == "karriere_anreise.ohne_auto"); Ist.Wahr(h.Stand == Fahrtstand.Geplatzt || halt is not null && d.Zeit.Reisewahl(h).Hin == "", "er fährt anders und weiß es"); if (halt?.Text is { } text) { d.Kern.Texte.WaehleSprache("en"); Console.WriteLine("       " + d.Kern.Texte.Hole(text)); }
    }

    [Pruefung]
    public static void Zum_Berg_fliegen_oder_gehen()
    {
        var (k, ich, _) = Welt(60000); k = k.Heute.Year >= 1964 ? k : k; while (k.Heute < new DateOnly(1964, 2, 1)) { k.Weiter(5); foreach (var q0 in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q0.Nr, q0.OhneAntwort); } foreach (var x in k.Fahrten.Von(ich).Where(x => x.Stand == Fahrtstand.Geplant).ToArray()) k.Verteiler.Schritt(() => { if (x.Leiter == ich) k.Fahrten.SageAb(x, Platzgrund.Abgesagt); else k.Fahrten.Heraus(x, ich, Ausfallgrund.Abgesagt); });
        k.Geld.Bekomme(ich, 60000, Einnahme.Sonstiges); var f = Plane(k, Everest, ich, new[] { ich }, 30, 100, new Reisewahl(Bergflug: false)); var q = k.Zeit.Reisewege(f)!; Zeige(q); Ist.Gleich(2, q.Berg.Count, "zu Fuß oder nach Lukla"); int zuFuss = (int)k.Zeit.Reise(ich, Everest, f.Abreise).Gehtage, tage = f.BergBis.DayNumber - f.BergAb.DayNumber, kosten = q.Kosten; Waehle(k, f, w => w with { Bergflug = true }); q = k.Zeit.Reisewege(f)!; Zeige(q);
        Ist.Wahr(k.Zeit.Reise(ich, Everest, f.Abreise).Gehtage < zuFuss, "weniger zu gehen"); Ist.Wahr(f.BergBis.DayNumber - f.BergAb.DayNumber < tage - 10, "und kürzer weg"); Ist.Gleich(kosten + q.Berg[1].Preis, q.Kosten, "der Flug kostet dazu"); Waehle(k, f, w => w with { Bergflug = false }); Ist.Gleich(tage, f.BergBis.DayNumber - f.BergAb.DayNumber, "wieder zu Fuß");
    }

    [Pruefung]
    public static void Wer_nur_mitgeht_faehrt_auf_seine_Art_heim()
    {
        var (k, ich, freund) = Welt(); var f = Plane(k, MontBlanc, freund, new[] { freund, ich }); Waehle(k, f, w => w with { Zurueck = "trampen" }); Ist.Gleich("trampen", k.Zeit.Reisewahl(f).Zurueck, "gewählt"); var da = k.Zeit.Reisewege(f)!.Daheim; Ist.Wahr(da > f.Rueckkehr, "später als das Team"); Bis(k, f, Fahrtstand.AmBerg); while (f.Stand == Fahrtstand.AmBerg) { k.Weiter(1); foreach (var x in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(x.Nr, x.OhneAntwort); } var ab = f.BergBis; int soll = (int)Math.Ceiling(k.Zeit.Reisearten(ich, MontBlanc, k.Heute).FirstOrDefault(a => a.Art == Reiseart.Trampen)?.Tage ?? 0);
        int n = 0; while ((k.Zeit.WohntBei(ich).Length > 0 || k.Fahrten.Laufende(ich) is not null) && n++ < 40) { k.Weiter(1); foreach (var x in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(x.Nr, x.OhneAntwort); } Console.WriteLine($"       ab {ab}, das Team {f.Rueckkehr}, er {k.Heute}"); Ist.Wahr(k.Heute > f.Rueckkehr, "er ist nach den anderen zuhause");
    }

    [Pruefung]
    public static void Beim_Weiterziehen_und_beim_Heimweg_von_dort_waehlt_man_auch()
    {
        var (k, ich, _) = Welt(); var f = Plane(k, ElCapitan, ich, new[] { ich }); Waehle(k, f, w => w with { Zurueck = "schiff" }); Bis(k, f, Fahrtstand.AmBerg); while (f.Stand == Fahrtstand.AmBerg) k.Weiter(1); string rainier = k.Regeln.Berge.Alle.First(b => b.Name == "Mount Rainier").Id; int schiff = k.Zeit.Reisewege(f)!.Zurueck.First(z => z.Id == "schiff").Preis; Fahrt? g = null; int? schon = null;
        k.Verteiler.Schritt(() => { g = k.Fahrten.Plane(new Fahrtplan("planung", Fahrtart.Tour, rainier, "", ich, new[] { ich }, f.Rueckkehr, 5), schonDort: true).Fahrt; schon = k.Zeit.ZiehtWeiter(g!.Nr, f.Nr); }); Ist.Gleich(schiff, schon ?? 0, "das Schiff nach Hause war schon bezahlt"); var q = k.Zeit.Reisewege(g!)!; Zeige(q);
        Ist.Wahr(Hin(q, "trampen") is { Vorschlag: false, Grund: Reisegrund.Geht } && Hin(q, "bahn") is { Vorschlag: true, Grund: Reisegrund.Geht } b && b.Preis < 300, "von Berg zu Berg ist es nah"); Ist.Wahr(q.Zurueck.Any(z => z.Id == "schiff") && q.Zurueck.First(z => z.Id == "trampen").Grund == Reisegrund.Meer, "und heim geht es über das Meer"); Waehle(k, g!, w => w with { Hin = "bahn" }); Ist.Gleich("bahn", k.Zeit.Reisewege(g!)!.Hin.First(z => z.An).Id, "gewählt"); var c = Weltprobe.NachDemLaden(k); Ist.Gleich(k.Zeit.Reisewege(g!)!.Kosten, c.Zeit.Reisewege(c.Fahrten.Finde(g!.Nr)!)!.Kosten, "auch nach dem Laden");
        // Wer dort bleibt, sucht sich später aus, womit er heimfährt
        var (d, er, _) = Welt(); var h = Plane(d, ElCapitan, er, new[] { er }); Bis(d, h, Fahrtstand.AmBerg); while (h.Stand == Fahrtstand.AmBerg) d.Weiter(1); d.Verteiler.Schritt(() => d.Fahrten.BleibtDort(h, er)); var l = d.Zeit.Heimwege(); Ist.Wahr(l.Count >= 2 && l.Count(z => z.An) == 1, "Schiff und Flugzeug"); d.Zeit.WaehleHeimweg("flugzeug"); var (tage, kosten) = d.Zeit.Heimweg(er); Ist.Wahr(tage < 5 && kosten == l.First(z => z.Id == "flugzeug").Preis, "mit dem Flugzeug"); d.Zeit.WaehleHeimweg("schiff"); int konto = d.Geld.Konto(er); Ist.Wahr(d.Zeit.Heimweg(er).Tage > 10, "mit dem Schiff"); d.Verteiler.Schritt(() => d.Planung.FahrHeim(er)); Ist.Gleich(konto - l.First(z => z.Id == "schiff").Preis, d.Geld.Konto(er), "bezahlt"); Ist.Gleich(0, d.Zeit.Heimwege().Count, "er fährt schon");
    }

    [Pruefung]
    public static void Reicht_das_Geld_vor_der_Abreise_nicht_mehr_sagt_es_das_Spiel()
    {
        var (k, ich, _) = Welt(); var f = Plane(k, MontBlanc, ich, new[] { ich }); Waehle(k, f, w => w with { Hin = "flugzeug" }); k.Geld.Zahle(ich, k.Geld.Konto(ich) - 120, Zahlgrund.Sonstiges); Halt? halt = null; while (k.Heute < f.Abreise.AddDays(-1) && halt is null) halt = k.Weiter(1).Halte.FirstOrDefault(x => x.Text?.Schluessel == "karriere_anreise.zu_teuer_jetzt"); Ist.Wahr(halt is not null, "es hält an und sagt es");
        foreach (string s in new[] { "en", "de" }) { k.Kern.Texte.WaehleSprache(s); string t = k.Kern.Texte.Hole(halt!.Text!); Console.WriteLine("       " + t); Ist.Wahr(!t.Contains('@') && !t.Contains('{'), t); } Ist.Gleich(new Reisewahl(), k.Zeit.Reisewahl(f), "es gilt wieder der Vorschlag"); Bis(k, f, Fahrtstand.Hinreise); Ist.Wahr(k.Geld.Konto(ich) >= 0, "und den kann er bezahlen");
    }

    [Pruefung]
    public static void Das_Gepaeck_einer_Expedition_kostet_je_nach_Reiseart_und_der_Plan_rechnet_damit()
    {
        var (k, ich, _) = Welt(200000); var ab = k.Heute.AddDays(90); (int Alles, int Fracht) Mit(string hin) { using var _ = k.Zeit.Entwirf(new Reiseentwurf(Everest, ab, 60, new[] { ich }, Fahrtart.Expedition, new Reisewahl(hin, ""))); var q = k.Zeit.Reisewege(new Reiseentwurf(Everest, ab, 60, new[] { ich }, Fahrtart.Expedition, new Reisewahl(hin, "")))!; Ist.Wahr(Hin(q, hin).An, hin); return (k.Geld.Kosten(ich, Everest, Fahrtart.Expedition, 1, ab, 60).Posten.Where(x => x.Was == Zahlgrund.Reise).Sum(x => x.Betrag), Hin(q, hin).GepaeckM); }
        var schiff = Mit("schiff"); var flug = Mit("flugzeug"); var bus = Mit("ueberlandbus"); Console.WriteLine($"       Schiff {schiff}, Flugzeug {flug}, Bus {bus}"); Ist.Wahr(flug.Fracht > schiff.Fracht, "im Flugzeug ist wenig frei"); Ist.Gleich(flug.Fracht - schiff.Fracht, flug.Alles - schiff.Alles, "der Plan rechnet genau das mit"); Ist.Gleich(bus.Fracht - schiff.Fracht, bus.Alles - schiff.Alles, "auch beim Bus");
    }
}
