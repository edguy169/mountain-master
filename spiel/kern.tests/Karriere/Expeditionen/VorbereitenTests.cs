using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere.Fix11;
using static MountainMaster.Tests.Karriere.Expeditionen.Expeditionsprobe;

namespace MountainMaster.Tests.Karriere.Expeditionen;

/// <summary>Selbst organisieren: Art, Leute, Liste mit Fristen, Material, Posten, Anmarsch und was am Ende übrig bleibt (P92, P241 bis P247, P256).</summary>
public static class VorbereitenTests
{
    private const string Pumori = EinladungTests.Pumori, ChoOyu = EinladungTests.ChoOyu;
    private static object Eintrag(Karrierewelt k, Fahrt f) => Innen.Feld<System.Collections.IDictionary>(k.Expeditionen, "_exp")[f.Nr]!;
    private static Fahrt Eigene(Karrierewelt k, int ich, int[] mit, string ziel = Pumori, int monate = 15) { Fahrt? f = null; k.Verteiler.Schritt(() => f = k.Planung.Plane(ich, new Tourvorschlag(Vorhabenart.Projekt, ziel, "", k.Heute.AddMonths(monate), 40, 3000, mit))); return f ?? throw new PruefungFehlt("er kann nichts planen"); }

    [Pruefung]
    public static void Wer_selbst_plant_waehlt_Art_und_Leute()
    {
        foreach (string art in new[] { "art_2", "art_3", "art_4" })
        {
            var (k, ich, _, fr) = Lage(200000); var f = Eigene(k, ich, new[] { fr[0] }); var q = Offen(k, "art"); if (art == "art_2") Console.WriteLine("  " + Satz(k, q)); Antworte(k, q, art); var plan = k.Expeditionen.Von(f.Nr)!; Ist.Gleich(int.Parse(art[4..]), (int)plan.Art, "so soll sie gehen");
            if (plan.Kletterer <= f.Leute.Count) continue; int n = f.Leute.Count; q = Offen(k, "wen"); if (art == "art_3") Console.WriteLine("  " + Satz(k, q)); int gefragt = int.Parse(q.Angabe.Split(' ')[0]); k.Fragen.Beantworte(q.Nr, 0); if (k.Offen("expeditionen/wen") is { } noch) { Ist.Wahr(!noch.Angabe.Split(' ').Contains(gefragt.ToString()), "wen er schon gefragt hat, steht nicht noch einmal da"); k.Fragen.Beantworte(noch.Nr, noch.Antworten.Count - 1); }
            for (int i = 0; i < 40 && f.Leute.Count == n; i++) { k.Weiter(1); foreach (var x in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(x.Nr, x.Art == "expeditionen/gegenangebot" ? 0 : x.OhneAntwort); } Ist.Wahr(f.Leute.Contains(gefragt), "er kommt mit");
        }
    }

    [Pruefung]
    public static void Die_Liste_rechnet_vom_Starttermin_zurueck_und_erinnert_zwei_Wochen_vorher()
    {
        var (k, ich, _, fr) = Lage(300000); var f = Plane(k, ich, fr.Append(ich).ToArray(), Pumori, Expeditionsart.Selbststaendig, 14); Raeume(k); var l = k.Expeditionen.Fristen(f.Nr); Console.WriteLine("  Abreise " + f.Abreise + ", Anmarsch " + f.BergAb + ": " + string.Join(", ", l.Select(x => $"{x.Art} bis {x.Bis}{(x.Erledigt ? " erledigt" : "")}")));
        Ist.Gleich(f.Abreise.AddMonths(-6), l.First(x => x.Art == Fristart.Leute).Bis, "Leute ein halbes Jahr vorher"); Ist.Gleich(f.BergAb.AddDays(-56), l.First(x => x.Art == Fristart.Material).Bis, "acht Wochen Schiff vor dem Anmarsch"); Ist.Wahr(l.Select(x => x.Bis).SequenceEqual(l.Select(x => x.Bis).Order()), "das Nächste zuerst");
        var q = k.Bis("expeditionen/material", 420) ?? throw new PruefungFehlt("nach dem Material fragt niemand"); Console.WriteLine("  " + Satz(k, q)); Ist.Gleich(f.BergAb.AddDays(-56 - 14), k.Heute, "zwei Wochen vorher"); Antworte(k, q, "mit_flugzeug"); Ist.Gleich(2, Innen.Feld<SortedDictionary<string, int>>(Eintrag(k, f), "Marken")["material"], "es fliegt"); Ist.Wahr(k.Expeditionen.Fristen(f.Nr).First(x => x.Art == Fristart.Material).Erledigt, "erledigt");
    }

    [Pruefung]
    public static void Fliegen_kostet_viel_mehr_als_das_Schiff()
    {
        int Kosten(string wie) { var (k, ich, _, fr) = Lage(300000); var f = Plane(k, ich, fr.Append(ich).ToArray(), Pumori, Expeditionsart.Selbststaendig, 14); Raeume(k); Antworte(k, k.Bis("expeditionen/material", 420)!, wie); int vorher = k.Geld.Konto(ich); for (int i = 0; i < 30 && !k.Geld.IstBezahlt(f.Nr); i++) { k.Weiter(1); foreach (var x in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(x.Nr, x.OhneAntwort); } Ist.Wahr(k.Geld.IstBezahlt(f.Nr), "am Zahltag ist es bezahlt"); return -k.Geld.Buchungen(ich).Where(b => b.Was is "Reise").Sum(b => b.Betrag); }
        int schiff = Kosten("mit_schiff"), luft = Kosten("mit_flugzeug"); Console.WriteLine($"  sein Anteil an der Fracht: Schiff {schiff} M, Flugzeug {luft} M"); Ist.Wahr(luft > schiff + 100, "das Flugzeug kostet mehr");
    }

    [Pruefung]
    public static void Fehlen_Leute_entscheidet_er_was_wird()
    {
        foreach (string wie in new[] { "fehlt_kleiner", "fehlt_jahr", "fehlt_trotzdem", "fehlt_absagen" })
        {
            var (k, ich, _, fr) = Lage(300000); /* Verschoben wird nur, wenn das Land ein Jahr später offen ist (REDWM 16). Nepal ist 1965 bis 1968 zu, darum geht dieser Fall in die Anden */ var f = Plane(k, ich, new[] { ich, fr[0], fr[1] }, wie == "fehlt_jahr" ? "OBJ_ANDES_PRINCIPAL_CORDILLERA_ACONCAGUA" : Pumori, Expeditionsart.Selbststaendig, 14); Raeume(k); var ab = f.Abreise; k.Verteiler.Schritt(() => { }); var q = k.Bis("expeditionen/fehlt", 300) ?? throw new PruefungFehlt("niemand fragt"); if (wie == "fehlt_kleiner") Console.WriteLine("  " + Satz(k, q)); Ist.Gleich(ab.AddMonths(-6).AddDays(-14), k.Heute, "zwei Wochen vor der Frist"); Antworte(k, q, wie);
            switch (wie) { case "fehlt_kleiner": Ist.Gleich(Expeditionsart.Alpinstil, k.Expeditionen.Von(f.Nr)!.Art, "jetzt in einem Zug"); break; case "fehlt_jahr": Ist.Gleich(ab.AddYears(1), f.Abreise, "ein Jahr später"); break; case "fehlt_trotzdem": Ist.Wahr(f.Stand == Fahrtstand.Geplant && f.Abreise == ab, "es bleibt dabei"); break; default: Ist.Gleich(Fahrtstand.Geplatzt, f.Stand, "abgesagt"); break; }
        }
    }

    [Pruefung]
    public static void Uebriges_Material_einlagern_heimschicken_oder_verschenken()
    {
        foreach (string wie in new[] { "lagern", "heimschicken", "verschenken" })
        {
            var (k, ich, _, fr) = Lage(300000); var f = Plane(k, ich, new[] { ich, fr[0], fr[1], fr[2] }, Pumori, Expeditionsart.Selbststaendig, 1); Raeume(k); Innen.Tue(k, k.Expeditionen, "WohinDamit", f, Eintrag(k, f)); var q = Offen(k, "einlagern"); if (wie == "lagern") Console.WriteLine("  " + Satz(k, q)); int vorher = k.Geld.Konto(ich); Antworte(k, q, wie); int weg = vorher - k.Geld.Konto(ich); var da = k.Expeditionen.Eingelagertes(ich); var plan = k.Expeditionen.Von(f.Nr)!; var (anteil, fracht) = k.Expeditionen.MaterialDa(ich, ChoOyu, plan with { Kletterer = 4 }); Console.WriteLine($"  {wie}: {weg} M bezahlt, danach ist {anteil:0.0} da, Fracht {fracht} M");
            if (wie == "lagern") { Ist.Wahr(da.Count == 1 && Math.Abs(da[0].Kg - 150) < 1 && weg is > 20 and < 60, "150 kg im Zimmer, ein Jahr in Nepal rund 27 M"); Ist.Wahr(anteil > .99 && fracht == 0, "beim nächsten Mal in derselben Gegend ist es schon dort"); int ohne = k.Geld.Kosten(fr[3], ChoOyu, Fahrtart.Expedition, 4, k.Heute.AddYears(1), 40, plan).Summe, mit = k.Geld.Kosten(ich, ChoOyu, Fahrtart.Expedition, 4, k.Heute.AddYears(1), 40, plan).Summe; Ist.Wahr(mit < ohne - 1500, $"und wird abgezogen, {mit} statt {ohne} M"); var n = Weltprobe.NachDemLaden(k); Ist.Gleich(1, n.Expeditionen.Eingelagertes(ich).Count, "auch nach dem Laden"); }
            else if (wie == "heimschicken") Ist.Wahr(da.Count == 0 && weg == 75 && anteil > .99 && fracht == 75, "steht zuhause und muss wieder hin"); else Ist.Wahr(weg == 0 && anteil == 0, "weg ist weg");
        }
        // Nach einem Jahr wird die Miete fällig. Wer sie nicht zahlen kann, verliert alles
        foreach (int geld in new[] { 60000, 0 }) { var (k, ich, _, _) = Lage(300000); k.Verteiler.Schritt(() => Innen.Rufe(k.Expeditionen, "LagereEin", ich, Pumori, 150.0)); ((Kern.Karriere.Geld.Geldthema)k.Geld).BeginneMit(ich, "UNEMPLOYED", geld); /* Die Miete wird erst fällig, wenn das Jahr um ist */ foreach (System.Collections.IEnumerable gueter in Innen.Feld<System.Collections.IDictionary>(k.Expeditionen, "_lager").Values) foreach (var g in gueter) g!.GetType().GetField("Bis")!.SetValue(g, k.Heute.DayNumber); Innen.Tue(k, k.Expeditionen, "MieteFaellig", ich, k.Zeit.Anmarsch(Pumori, 1963).Start); Ist.Gleich(geld > 0 ? 1 : 0, k.Expeditionen.Eingelagertes(ich).Count, $"mit {geld} M"); }
    }

    [Pruefung]
    public static void Im_Basislager_sitzt_wer_nicht_klettert_und_der_Partner_bekommt_einen_Posten()
    {
        var (k, ich, _, fr) = Lage(400000); int sie = Mensch(k, 1, 0, Kern.Karriere.Geld.Berufe.Arzt, "GERMAN", "München", "Abenteuerlustig"); k.Bestand[sie].Kletterer.Frau = true; k.Paar(ich, sie); var f = Plane(k, ich, fr.Append(ich).ToArray(), ChoOyu, Expeditionsart.Belagerung); Raeume(k); Ist.Gleich(3, k.Expeditionen.Von(f.Nr)!.Posten, "drei Posten"); Ist.Gleich(Aufgabe.Arzt, k.Expeditionen.PostenFuer(f.Nr, sie) ?? Aufgabe.Klettern, "Ärztin"); int vorher = k.Geld.Konto(ich); Innen.Tue(k, k.Beziehungen, "NimmtPartnerMit", f.Nr, "ins_basislager"); Ist.Wahr(k.Expeditionen.ImBasislager(f.Nr).Contains((sie, Aufgabe.Arzt)), "sie ist die Ärztin im Basislager"); Ist.Gleich(vorher, k.Geld.Konto(ich), "das zahlt die Kasse, nicht er allein"); Ist.Wahr(k.Expeditionen.PostenFuer(f.Nr, sie) is null, "nur einmal");
        f = Plane(k, fr[0], new[] { fr[0], fr[1] }, Pumori, Expeditionsart.Selbststaendig, 24); Ist.Wahr(k.Expeditionen.PostenFuer(f.Nr, ich) is null, "kleine Expeditionen haben keine Posten");
    }

    [Pruefung]
    public static void Anmarsch_und_Rueckmarsch_laufen_Tag_fuer_Tag_in_der_Welt()
    {
        var (k, ich, _, fr) = Lage(400000); var f = Plane(k, ich, new[] { ich, fr[0], fr[1], fr[2] }, Pumori, Expeditionsart.Unterstuetzt, 1); Raeume(k); var weg = Innen.Rufe(k.Expeditionen, "Marschweg", Pumori); Ist.Wahr(weg is not null, "zu Fuß ins Basislager"); Console.WriteLine("  " + weg); Ist.Gleich(6, (int)Innen.Rufe(k.Expeditionen, "Koepfe", f)!, "vier und zwei Hochträger");
        Ist.Wahr(k.Kern.KarriereAnmarsch() is null, "zuhause marschiert niemand");
    }

    private sealed class AmBerg : Kern.Karriere.Platzhalter.SeitenPlatzhalter { public override bool FragtSpieler => true; public override bool SpieltAmBerg => true; }
    [Pruefung]
    public static void Vom_Anmarsch_ueber_die_Expedition_zurueck_an_die_Strasse()
    {
        var k = Weltprobe.Neu(60, 3, Themenwahl.Echt.Statt("seiten", () => new AmBerg()), true); int ich = k.Spieler; var x = k.Bestand[ich].Kletterer; (x.Land, x.Heimat) = ("GERMAN", "München"); for (int i = 0; i < 10; i++) x.Koennen[i] = 8; ((Kern.Karriere.Geld.Geldthema)k.Geld).BeginneMit(ich, "WEALTHY", 200000); k.Allein(ich); var fr = Enumerable.Range(0, 3).Select(_ => Mensch(k, 8)).ToArray(); foreach (int w in fr) Freunde(k, ich, w); Raeume(k);
        var f = Plane(k, ich, fr.Append(ich).ToArray(), Pumori, Expeditionsart.Unterstuetzt, 15, 60); /* mit Antrag und genug Vorlauf, sonst gibt es keine Genehmigung */ Raeume(k); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(f.Nr)); for (int i = 0; i < 600 && k.SpielerAmBerg is null && f.Stand != Fahrtstand.Geplatzt; i++) { k.Weiter(1); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); } var kern = k.Kern; if (Ort.Karte(Ort.Everest) is null) throw new PruefungFaelltAus("die Karte vom Everest ist hier nicht da"); Ist.Wahr(kern.KarriereBetrittBerg(), $"er ist am Berg (die Fahrt: {f.Stand})"); var beginn = k.Heute;
        void Geh() { for (int i = 0; i < 120 && !kern.Marsch!.Angekommen; i++) { while (kern.Marsch.Frage is { } q) kern.BeantworteMarschfrage(q.Wahlen[0]); if (!kern.Marsch.Angekommen) kern.KarriereMarschTag(); Ist.Gleich(kern.Marsch.Heute, k.Heute, "derselbe Tag im Tal und in der Welt"); } }
        var m = kern.KarriereAnmarsch() ?? throw new PruefungFehlt("kein Anmarsch"); Ist.Wahr(m.Traeger > 0 && m.Tiere > 0, "mit Trägern und Yaks"); int traeger = m.Traeger, yaks = m.Tiere; Geh(); int hin = k.Heute.DayNumber - beginn.DayNumber; /* Seit 1964 fliegt man nach Lukla, der Fußweg ist kurz (vorher ab Banepa, 20 bis 45 Tage) */ Ist.Gleich("Lukla", m.Weg.Start, "ab 1964 über Lukla"); Ist.Wahr(hin >= m.Weg.Gehtage && hin <= 3 * m.Weg.Gehtage, $"{hin} Tage hinauf bei {m.Weg.Gehtage} Gehtagen"); kern.KarriereImBasislager();
        var route = kern.Gelaende!.Routen.First(r => r.Ziel == Pumori && r.Vor1963 != false && r.Felder.Length > 1); var plan = k.Expeditionen.Von(f.Nr)!; var ht = kern.StelleHochtraeger(Pumori, plan.Hochtraeger, m.Weg.Hoehe, k.Heute); var alle = m.Leute.Where(l => l.M.Lebt).Select(l => l.M).Concat(ht).ToArray(); var v = kern.PlaneExpedition(ich, alle, ht.Select(h => h.Nummer).ToHashSet(), Kern.Linien.Linie.Aus(route), k.Heute, plan.Flaschen > 0) ?? throw new PruefungFehlt("kein Plan");
        kern.BeginneNachAnmarsch(v, ht, 25, hin); for (int i = 0; i < 60 && kern.Expedition!.Stand == Kern.Leiten.Expeditionsstand.Laeuft; i++) { kern.RechneTag(); kern.KarriereFolgtDemBerg(); } if (kern.Expedition!.Da.Any(l => l.Wo > 0)) throw new PruefungFehlt("noch jemand oben"); var oben = kern.Expedition.Leute.Where(l => l.WarOben && !l.Hochtraeger).Select(l => l.Nummer).ToArray(); var unten = k.Heute;
        Ist.Wahr(kern.KarriereRueckmarsch() is { Heimwaerts: true }, "jetzt zurück"); Geh(); int zurueck = k.Heute.DayNumber - unten.DayNumber; kern.KarriereVomRueckmarsch(new Bergergebnis(oben, oben.Length > 0 ? unten : null)); Ist.Gleich(Fahrtstand.Rueckreise, f.Stand, "danach geht es heim"); for (int i = 0; i < 30 && f.Stand != Fahrtstand.Vorbei; i++) { k.Weiter(1); foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); }
        Ist.Gleich(Lebenslage.Zuhause, k.Lage, "daheim"); Console.WriteLine($"  {traeger} Träger und {yaks} Yaks, {hin} Tage hinauf, {oben.Length} auf dem Gipfel, {zurueck} Tage zurück"); Ist.Wahr(zurueck >= 3 && zurueck < hin + 10, $"der Rückmarsch geht schneller: {zurueck} Tage");
    }
}
