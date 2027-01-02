using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere.Fix11;
using static MountainMaster.Tests.Karriere.Expeditionen.Expeditionsprobe;

namespace MountainMaster.Tests.Karriere.Expeditionen;

/// <summary>Genehmigungen, Sperrjahre, Umbuchen, ohne Genehmigung gehen und die Strafe (P12, P75, P185, P247, P281 bis P284, P288).</summary>
public static class GenehmigungTests
{
    private const string Pumori = EinladungTests.Pumori, ChoOyu = EinladungTests.ChoOyu;
    private static string Ziel(Karrierewelt k, string name) => k.Regeln.Berge.Alle.First(b => b.Name == name).Id;
    private static Genehmigungsauskunft Fragt(Karrierewelt k, int wer, string name, int jahr, int monat = 3, int leute = 4) => k.Expeditionen.Genehmigung(wer, Ziel(k, name), new DateOnly(jahr, monat, 10), leute);
    /// <summary>Lässt die Tage laufen, ohne etwas Neues anzufangen.</summary>
    private static void Tage(Karrierewelt k, int n) { for (int i = 0; i < n; i++) { k.Weiter(1); foreach (var q in k.Fragen.Offen.Where(q => !q.Art.StartsWith("expeditionen/", StringComparison.Ordinal)).ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); } }

    [Pruefung]
    public static void Jedes_Land_hat_seine_echten_Jahre()
    {
        var (k, ich, _, _) = Lage(); int pole = Mensch(k, 9, 60000, "WEALTHY", "POLISH", "Warschau"), inder = Mensch(k, 9, 60000, "WEALTHY", "INDIAN", "Delhi");
        void Ist_(string berg, int jahr, Genehmigungsstand soll, int wer = 0, int monat = 3) => Ist.Gleich(soll, Fragt(k, wer == 0 ? ich : wer, berg, jahr, monat).Stand, $"{berg} {jahr}");
        Ist_("Eiger", 1963, Genehmigungsstand.Unnoetig); Ist_("Mount Everest", 1964, Genehmigungsstand.Noetig); Ist_("Mount Everest", 1966, Genehmigungsstand.Gesperrt); Ist_("Mount Everest", 1969, Genehmigungsstand.Noetig); Ist_("Mount Everest", 1975, Genehmigungsstand.Gesperrt, 0, 5); Ist_("K2", 1970, Genehmigungsstand.Gesperrt, 0, 5); Ist_("K2", 1975, Genehmigungsstand.Noetig, 0, 5); Ist_("Nanga Parbat", 1965, Genehmigungsstand.Noetig, 0, 5);
        Ist_("Machapuchare", 1990, Genehmigungsstand.Gesperrt); Ist_("Shishapangma", 1970, Genehmigungsstand.Gesperrt); Ist_("Shishapangma", 1985, Genehmigungsstand.Noetig); Ist_("Lenin Peak", 1970, Genehmigungsstand.Gesperrt, 0, 6); Ist_("Lenin Peak", 1970, Genehmigungsstand.Noetig, pole, 6); Ist_("Lenin Peak", 1976, Genehmigungsstand.Noetig, 0, 6); Ist_("Noshaq", 1985, Genehmigungsstand.Unnoetig, 0, 6); Ist_("Shivling", 1975, Genehmigungsstand.Noetig, 0, 5); Ist_("Shivling", 1975, Genehmigungsstand.Unnoetig, inder, 5); Ist_("Nanda Devi", 1970, Genehmigungsstand.Gesperrt, 0, 5); Ist_("Nanda Devi", 1978, Genehmigungsstand.Noetig, 0, 5); Ist_("Nanda Devi", 1985, Genehmigungsstand.Gesperrt, 0, 5); Ist_("Aconcagua", 1990, Genehmigungsstand.Unnoetig, 0, 12);
        Ist.Gleich((12, 4000), (Fragt(k, ich, "Mount Everest", 1964).VorlaufMonate, Fragt(k, ich, "Mount Everest", 1964).Preis), "Everest 1964"); Ist.Gleich(100 * 4, Fragt(k, ich, "Aconcagua", 1990, 12).Preis, "Aconcagua je Person"); Ist.Gleich(3500 * 2, Fragt(k, ich, "Annapurna I", 2005, 3, 8).Preis, "ab 2000 je angefangene vier"); Ist.Gleich(6000 * 5, k.Expeditionen.Genehmigung(ich, Ziel(k, "Mount Everest"), new DateOnly(2003, 3, 10), 12, 20).Preis, "12 Kletterer und 20 Hochträger wie 17 Leute");
        Ist.Gleich(0, Fragt(k, ich, "Denali", 1970, 4).Preis, "Denali vor 1980 frei"); Ist.Gleich(2, Fragt(k, ich, "Denali", 1996, 4).VorlaufMonate, "ab 1995 zwei Monate vorher anmelden");
    }

    [Pruefung]
    public static void Der_Platz_gehoert_dem_der_zuerst_kommt()
    {
        var (k, _, l, fr) = Lage(); int zweiter = fr[0], dritter = fr[1]; var a = Plane(k, l, new[] { l, fr[2] }, Pumori, Expeditionsart.Alpinstil, 15); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(a.Nr)); Ist.Wahr(!k.Expeditionen.DarfLos(a.Nr), "noch nicht entschieden"); var monat = k.Heute.Month; Tage(k, 32); Ist.Wahr(k.Expeditionen.DarfLos(a.Nr) && k.Heute.Month != monat, "am Ende des Monats ist sie da");
        Ist.Gleich(Genehmigungsstand.Vergeben, k.Expeditionen.Genehmigung(zweiter, Pumori, a.Abreise, 2).Stand, "ein Team je Berg und Saison"); Ist.Gleich(Genehmigungsstand.Noetig, k.Expeditionen.Genehmigung(zweiter, ChoOyu, a.Abreise, 2).Stand, "der Nachbarberg ist frei");
        // Zwei Anträge im selben Monat: Das höhere Ansehen gewinnt
        var ja = new List<int>(); var nein = new List<int>(); k.Verteiler.Hoere<GenehmigungEntschieden>("pruefung", m => (m.Erteilt ? ja : nein).Add(m.FahrtNr)); int nummer = k.Fahrten.Alle.Max(f => f.Nr); var b = Plane(k, zweiter, new[] { zweiter, fr[3] }, ChoOyu, Expeditionsart.Alpinstil, 14); var c = Plane(k, dritter, new[] { dritter, Mensch(k) }, ChoOyu, Expeditionsart.Alpinstil, 14); foreach (var f in new[] { b, c }) k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(f.Nr)); int besser = k.Ruhm.Ansehen(zweiter) >= k.Ruhm.Ansehen(dritter) ? b.Nr : c.Nr; Tage(k, 32); foreach (var l0 in new[] { ja, nein }) l0.RemoveAll(n => n != b.Nr && n != c.Nr); Console.WriteLine($"  Anträge {b.Nr} {b.Stand} {b.Abreise} und {c.Nr} {c.Stand}, ja {string.Join(",", ja)}, nein {string.Join(",", nein)}, besser {besser}"); Ist.Wahr(ja.SequenceEqual(new[] { besser }) && nein.Contains(b.Nr + c.Nr - besser), "einer ja, einer nein");
    }

    [Pruefung]
    public static void Der_Spieler_beantragt_selbst_und_erfaehrt_die_Antwort()
    {
        var (k, ich, l, fr) = Lage(200000); var f = Plane(k, ich, fr.Append(ich).ToArray(), Pumori, Expeditionsart.Selbststaendig, 15); Raeume(k); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(f.Nr)); var q = Offen(k, "antrag"); Console.WriteLine("  " + Satz(k, q)); Antworte(k, q, "beantragen"); string gehoert = ""; for (int i = 0; i < 40 && !k.Expeditionen.DarfLos(f.Nr); i++) { var v = k.Weiter(1); gehoert += string.Join(" ", v.Halte.Select(h => h.Text is { } t ? k.Kern.Texte.Hole(t) : "")); Raeume(k); } gehoert += string.Join(" ", k.Weiter(1).Halte.Select(h => h.Text is { } t ? k.Kern.Texte.Hole(t) : "")); Console.WriteLine("  " + gehoert.Trim()); Ist.Wahr(k.Expeditionen.DarfLos(f.Nr) && gehoert.Contains("Genehmigung", StringComparison.Ordinal), "er hört davon");
        // Zu spät: Er bekommt den nächsten freien Termin gezeigt
        foreach (string wie in new[] { "naechster_termin", "ohne_gehen", "fehlt_absagen" })
        {
            (k, ich, l, fr) = Lage(200000); f = Plane(k, ich, fr.Append(ich).ToArray(), Pumori, Expeditionsart.Selbststaendig, 9); Raeume(k); var ab = f.Abreise; k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(f.Nr)); q = Offen(k, "leer"); if (wie == "naechster_termin") Console.WriteLine("  " + Satz(k, q)); Antworte(k, q, wie);
            if (wie == "naechster_termin") Ist.Wahr(f.Abreise >= ab.AddMonths(1) && k.Offen("expeditionen/antrag") is not null, $"neuer Termin {f.Abreise}, und jetzt kann er sie beantragen"); else if (wie == "ohne_gehen") Ist.Wahr(k.Expeditionen.DarfLos(f.Nr) || f.Stand == Fahrtstand.Geplatzt, "er geht ohne"); else Ist.Gleich(Fahrtstand.Geplatzt, f.Stand, "abgesagt");
        }
        // Den Platz hat ein anderer: anschreiben
        (k, ich, l, fr) = Lage(200000); var fremd = Plane(k, l, new[] { l, fr[0] }, Pumori, Expeditionsart.Alpinstil, 15); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(fremd.Nr)); Tage(k, 32); Raeume(k); f = Plane(k, ich, new[] { ich, fr[1] }, Pumori, Expeditionsart.Alpinstil, 14); Raeume(k); k.Verteiler.Schritt(() => k.Fahrten.Verschiebe(f, fremd.Abreise)); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(f.Nr)); q = k.Offen("expeditionen/leer") ?? throw new PruefungFehlt("er müsste hören, dass der Platz weg ist: " + string.Join(", ", k.Fragen.Offen.Select(o => o.Art))); Console.WriteLine("  " + Satz(k, q)); Antworte(k, q, "fragt_leiter"); Antworte(k, Offen(k, "mitlauf"), "mitlauf_senden"); for (int i = 0; i < 90 && !k.Expeditionen.DarfLos(f.Nr); i++) Tage(k, 1); Ist.Wahr(k.Expeditionen.DarfLos(f.Nr), "sein Team darf auf der Genehmigung des Freundes mit");
    }

    [Pruefung]
    public static void Umbuchen_kostet_einmal_die_halbe_Gebuehr()
    {
        var (k, ich, _, fr) = Lage(200000); var f = Plane(k, ich, fr.Append(ich).ToArray(), Pumori, Expeditionsart.Selbststaendig, 15); Raeume(k); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(f.Nr)); Antworte(k, Offen(k, "antrag"), "beantragen"); Tage(k, 32); Raeume(k); int Weg() { int v = k.Geld.Konto(ich); if (!k.Planung.VerschiebeUmEinJahr(f.Nr)) { Ist.Wahr(!k.Planung.GehtEinJahrSpaeter(f.Nr), "von sich aus bietet es das Spiel nicht an"); k.Verteiler.Schritt(() => k.Fahrten.Verschiebe(f, f.Abreise.AddYears(1))); } if (k.Offen("expeditionen/umbuchen") is { } q) k.Fragen.Beantworte(q.Nr, 0); return v - k.Geld.Konto(ich); }
        // 1965 ist Nepal zu. Dann gilt sie nicht weiter, und die Gebühr ist weg
        int jahr = f.Abreise.Year; int weg = Weg(); Console.WriteLine($"  von {jahr} auf {f.Abreise.Year}: {weg} M"); Ist.Gleich(jahr == 1964 ? 2000 : 1000, weg, "in ein Sperrjahr lässt sich nichts umbuchen"); Ist.Wahr(!k.Expeditionen.DarfLos(f.Nr), "er steht ohne da");
        string rakaposhi = Ziel(k, "Rakaposhi"); (k, ich, _, fr) = Lage(200000); f = Plane(k, ich, fr.Append(ich).ToArray(), rakaposhi, Expeditionsart.Selbststaendig, 18); Raeume(k); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(f.Nr)); Antworte(k, Offen(k, "antrag"), "beantragen"); Tage(k, 32); Raeume(k); weg = Weg(); Ist.Gleich(1000, weg, "die Hälfte von 2.000 M"); Ist.Wahr(k.Expeditionen.DarfLos(f.Nr), "und sie gilt weiter"); Raeume(k);
    }

    [Pruefung]
    public static void Eine_neue_Sperre_nimmt_die_Genehmigung_weg()
    {
        // Beantragt 1963 für das Frühjahr 1965. Am 1. Januar 1965 macht Nepal zu
        var (k, ich, _, _) = Lage(200000); int l = Mensch(k), m1 = Mensch(k); foreach (int w in new[] { l, m1 }) Freunde(k, ich, w); while (k.Heute < new DateOnly(1964, 1, 10)) Tage(k, 1); Raeume(k); int l2 = Mensch(k), m2 = Mensch(k); var f = Plane(k, l2, new[] { l2, m2 }, Ziel(k, "Annapurna I"), Expeditionsart.Alpinstil, 9); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(f.Nr)); Ist.Wahr(!k.Expeditionen.DarfLos(f.Nr), "neun Monate vorher ist es in Nepal zu spät"); if (f.Stand == Fahrtstand.Geplant) { Tage(k, 300); Ist.Wahr(f.Stand != Fahrtstand.AmBerg && (f.Stand == Fahrtstand.Geplatzt || f.Abreise.Year > 1964), "ohne Genehmigung fährt niemand los"); }
        var a = Innen.Feld<System.Collections.IDictionary>(k.Expeditionen, "_antrag"); int l3 = Mensch(k), m3 = Mensch(k); var g = Plane(k, l3, new[] { l3, m3 }, Ziel(k, "Annapurna I"), Expeditionsart.Alpinstil, 14); int geld = k.Geld.Konto(l3); var neu = Activator.CreateInstance(a.GetType().GetGenericArguments()[1], true)!; foreach (var (n, x) in new (string, object)[] { ("Fahrt", g.Nr), ("Ziel", g.Ziel), ("Land", "Nepal"), ("Erteilt", true), ("Preis", 3000) }) Innen.Setze(neu, n, x); a[g.Nr] = neu; Ist.Wahr(k.Expeditionen.DarfLos(g.Nr), "genehmigt"); Innen.Tue(k, k.Expeditionen, "NeueSperren"); bool zu = k.Expeditionen.Genehmigung(l3, g.Ziel, g.Abreise, 2).Stand == Genehmigungsstand.Gesperrt; Ist.Gleich(zu, !k.Expeditionen.DarfLos(g.Nr), "sobald das Land zu ist, gilt sie nicht mehr"); Ist.Wahr(zu, $"Abreise {g.Abreise}");
    }

    [Pruefung]
    public static void Ohne_Genehmigung_erwischt_heisst_Strafe_und_Sperre()
    {
        var (k, ich, _, fr) = Lage(200000); Zuege(k, fr[0], "Verantwortungslos", "Waghalsig", "Unabhängig", "Abenteuerlustig"); k.Verteiler.Schritt(() => k.Planung.SetzeTraum(fr[0], new Vorsatz(4, Pumori))); var f = Plane(k, ich, new[] { ich, fr[0], fr[1] }, Pumori, Expeditionsart.Selbststaendig, 1); Zuege(k, fr[1], "Vorsichtig", "Diszipliniert"); Raeume(k); k.Verteiler.Schritt(() => k.Expeditionen.GehHeimlich(f.Nr)); Ist.Wahr(!f.Leute.Contains(fr[1]), "der Vorsichtige macht nicht mit"); Ist.Wahr(k.Expeditionen.DarfLos(f.Nr), "er versucht es");
        var h = Innen.Feld<System.Collections.IDictionary>(k.Expeditionen, "_heimlich"); object alt = h[f.Nr]!; h[f.Nr] = alt.GetType().GetConstructors()[0].Invoke(new[] { Innen.Feld<object>(alt, "Wo"), Innen.Feld<object>(alt, "Gebuehr"), Innen.Feld<object>(alt, "Land"), true }); var da = f.Leute.ToArray(); int geld = k.Geld.Konto(ich); k.Verteiler.Schritt(() => k.Verteiler.Melde(new Zwischenfall(f, Zwischenfallart.Festgehalten, Array.Empty<int>())));
        var q = Offen(k, "strafe"); Console.WriteLine("  " + Satz(k, q)); Ist.Gleich(Genehmigungsstand.Gesperrt, k.Expeditionen.Genehmigung(ich, ChoOyu, k.Heute.AddMonths(15), 4).Stand, "fünf Jahre gesperrt"); Ist.Gleich(Genehmigungsstand.Noetig, k.Expeditionen.Genehmigung(ich, Ziel(k, "Rakaposhi"), k.Heute.AddYears(1), 4).Stand, "nur in diesem Land"); int je = (int)Math.Ceiling(2000 / (double)da.Length); Antworte(k, q, "strafe_zahlen"); Ist.Gleich(geld - je, k.Geld.Konto(ich), "so viel wie die Gebühr, geteilt"); Ist.Gleich(Genehmigungsstand.Gesperrt, k.Expeditionen.Genehmigung(ich, ChoOyu, k.Heute.AddMonths(15), 4).Stand, "gezahlt, aber gesperrt bleibt er fünf Jahre"); Ist.Gleich(Genehmigungsstand.Noetig, k.Expeditionen.Genehmigung(ich, ChoOyu, new DateOnly(1969, 3, 10), 4).Stand, "danach darf er wieder"); var n = Weltprobe.NachDemLaden(k); Ist.Gleich(Weltprobe.Stand(k), Weltprobe.Stand(n), "auch gespeichert");
    }

    [Pruefung]
    public static void Heimlich_oben_zaehlt_erst_wenn_er_es_erzaehlt()
    {
        foreach (bool erzaehlt in new[] { true, false })
        {
            var (k, ich, _, fr) = Lage(200000); var f = Plane(k, ich, new[] { ich, fr[0] }, Pumori, Expeditionsart.Alpinstil, 1); Raeume(k); k.Bestand[fr[0]].Kletterer.Eigenschaften.Clear(); Zuege(k, fr[0], "Verantwortungslos", "Waghalsig", "Unabhängig"); k.Verteiler.Schritt(() => k.Planung.SetzeTraum(fr[0], new Vorsatz(4, Pumori))); k.Verteiler.Schritt(() => k.Expeditionen.GehHeimlich(f.Nr)); double ansehen = k.Ruhm.Ansehen(ich); Innen.Setze(f, "<Stand>k__BackingField", Fahrtstand.AmBerg); k.Verteiler.Schritt(() => k.Fahrten.VomBerg(f, new Bergergebnis(f.Leute.ToArray(), k.Heute)));
            Ist.Gleich(ansehen, k.Ruhm.Ansehen(ich), "noch weiß es niemand"); var q = Offen(k, "erzaehlen"); if (erzaehlt) Console.WriteLine("  " + Satz(k, q)); Antworte(k, q, erzaehlt ? "erzaehlen" : "schweigen"); Ist.Gleich(erzaehlt, k.Ruhm.Ansehen(ich) > ansehen, erzaehlt ? "jetzt zählt es" : "er schweigt"); Ist.Gleich(erzaehlt, k.Ruhm.SchonGeschafft(Pumori) && k.Ruhm.Ansehen(ich) > ansehen, "in der Chronik");
        }
    }

    [Pruefung]
    public static void Einen_neuen_Termin_gibt_es_nur_wenn_der_Antrag_dann_geht()
    {
        // Er hat für diesen Berg schon eine Genehmigung. Früher bekam er immer spätere Termine gezeigt, und jeder wurde wieder abgelehnt (Anfrage 92)
        var (k, ich, _, fr) = Lage(200000); var erste = Plane(k, ich, new[] { ich, fr[0] }, Pumori, Expeditionsart.Alpinstil, 15); Raeume(k); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(erste.Nr)); Antworte(k, Offen(k, "antrag"), "beantragen"); Tage(k, 32); Raeume(k); Ist.Wahr(k.Expeditionen.DarfLos(erste.Nr), "die erste ist genehmigt");
        var zweite = Plane(k, ich, new[] { ich, fr[1] }, Pumori, Expeditionsart.Alpinstil, 20); Raeume(k); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(zweite.Nr)); var q = Offen(k, "leer"); Console.WriteLine("  " + Satz(k, q)); Ist.Gleich("karriere_expeditionen.leer_schon", q.Text.Schluessel, "der Grund steht da"); Ist.Wahr(q.Antworten.All(a => a.Schluessel != "karriere_expeditionen.naechster_termin"), "ein anderer Termin hilft nicht");
        // Wer immer den nächsten Termin nimmt, ist nach wenigen Fragen fertig und bleibt in den drei Jahren, für die man Anträge stellen kann
        (k, ich, _, fr) = Lage(200000); var f = Plane(k, ich, new[] { ich, fr[0], fr[1] }, Pumori, Expeditionsart.Selbststaendig, 9); Raeume(k); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(f.Nr)); int n = 0; while (k.Offen("expeditionen/leer") is { } l && n++ < 9) { int i = l.Antworten.ToList().FindIndex(a => a.Schluessel == "karriere_expeditionen.naechster_termin"); if (i < 0) break; k.Fragen.Beantworte(l.Nr, i); if (k.Offen("expeditionen/antrag") is { } a) k.Fragen.Beantworte(a.Nr, 0); } Ist.Wahr(n <= 2 && f.Abreise <= k.Heute.AddYears(3), $"nach {n} Fragen, Abreise {f.Abreise}"); Tage(k, 32); Ist.Wahr(k.Expeditionen.DarfLos(f.Nr), "und die Genehmigung kommt");
    }

    [Pruefung]
    public static void Ohne_Gebuehr_keine_Frage_nach_der_Strafe_und_kein_Jahr_spaeter_wenn_jemand_nicht_kann()
    {
        var (k, ich, _, fr) = Lage(200000); Innen.Tue(k, k.Expeditionen, "Bestraft", new[] { ich }, ich, "Nepal", 0, Pumori, "erwischt"); Ist.Wahr(k.Offen("expeditionen/strafe") is null, "0 M fragt niemand"); Ist.Gleich(Genehmigungsstand.Gesperrt, k.Expeditionen.Genehmigung(ich, ChoOyu, k.Heute.AddMonths(15), 4).Stand, "gesperrt ist er trotzdem");
        // Wer nicht zahlen kann, wird nicht gefragt. Er erfährt es, und im nächsten Januar, in dem das Geld reicht, kommt die Frage
        { var (w, i, _, _) = Lage(200000); ((Kern.Karriere.Geld.Geldthema)w.Geld).BeginneMit(i, "TEACHER", 100); Innen.Tue(w, w.Expeditionen, "Bestraft", new[] { i }, i, "Nepal", 60000, Pumori, "erwischt"); Ist.Wahr(w.Offen("expeditionen/strafe") is null, "gefragt wird er nicht"); Ist.Wahr(w.Beziehungen.Tagebuch.Any(z => z.Text.Schluessel == "karriere_expeditionen.frage_strafe" && z.Text.Werte["m"] == "60000"), "aber er weiß, was es kostet"); w.Geld.Bekomme(i, 90000, Einnahme.Sonstiges); for (int t = 0; t < 370 && w.Offen("expeditionen/strafe") is null; t++) { w.Weiter(1); foreach (var x in w.Fragen.Offen.Where(x => x.Art != "expeditionen/strafe").ToArray()) w.Fragen.Beantworte(x.Nr, x.OhneAntwort); } Ist.Gleich(1, w.Heute.Month, "im Januar"); Ist.Wahr(w.Offen("expeditionen/strafe") is not null, "wird er gefragt"); }
        var f = Plane(k, ich, new[] { ich, fr[0], fr[1] }, Ziel(k, "Rakaposhi"), Expeditionsart.Selbststaendig, 14); Ist.Wahr(k.Planung.GehtEinJahrSpaeter(f.Nr), "alle können"); Plane(k, fr[0], new[] { fr[0], fr[2] }, ChoOyu, Expeditionsart.Alpinstil, 26); Ist.Wahr(!k.Planung.GehtEinJahrSpaeter(f.Nr), "einer hat dann etwas anderes vor");
    }
}
