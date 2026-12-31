using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere.Fix11;
using static MountainMaster.Tests.Karriere.Expeditionen.Expeditionsprobe;

namespace MountainMaster.Tests.Karriere.Expeditionen;

/// <summary>Vereine, Bilanz, Organisatoren, Gäste, große Leiter und Firmen in einer kleinen Welt (P147, P149, P166, P250, P275 bis P279, P287).</summary>
public static class VereinTests
{
    internal const string Verein = "verein_06"; private const string Pumori = "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_PUMORI";
    internal static object Stand(Karrierewelt k, string id = Verein) { var d = Innen.Feld<object>(k.Expeditionen, "_vereine"); return ((System.Collections.IDictionary)d)[id] ?? throw new PruefungFehlt("kein Verein " + id); }
    internal static T F<T>(object v, string n) => (T)v.GetType().GetField(n)!.GetValue(v)!; internal static void S(object v, string n, object w) => v.GetType().GetField(n)!.SetValue(v, w);
    internal static object Leite(Karrierewelt k, int wer, string id = Verein) { var v = Stand(k, id); S(v, "Ruht", false); S(v, "Fahrt", 0); S(v, "Chef", 0); Innen.Tue(k, k.Expeditionen, "SetzeChef", v, wer, false); return v; }
    internal static Geldgeber Geber(Karrierewelt k, string id = Verein) => k.Geld.AlleGeber(k.Heute.Year).First(g => g.Kennung == id);
    internal static void Kasse(Karrierewelt k, string id, int m) => Innen.Feld<IDictionary<string, int>>(k.Geld, "_geberkasse")[id] = m;
    internal static void Am(Karrierewelt k, DateOnly tag) => typeof(Karrierewelt).GetProperty("Heute")!.SetValue(k, tag, BindingFlags.NonPublic | BindingFlags.Instance, null, null, null);

    /// <summary>Kein anderer im Land kommt für die Stelle infrage.</summary>
    private static void NurIch(Karrierewelt k) { Innen.Feld<SortedSet<int>>(k.Expeditionen, "_orgas").Clear(); foreach (int w in k.Planung.Landsleute("Deutschland")) if (w != k.Spieler) k.Bestand[w].Kletterer.Koennen[(int)Faehigkeit.Fuehrung] = 1; }

    [Pruefung]
    public static void Die_Bilanz_zaehlt_die_letzten_drei_Touren()
    {
        var (k, ich, l, fr) = Lage(); void P(int p) => Innen.Tue(k, k.Expeditionen, "NotiereBilanz", l, p); Ist.Gleich(0, k.Expeditionen.Bilanz(l), "ohne Tour null"); P(3); P(-1); P(-1); Ist.Gleich(1, k.Expeditionen.Bilanz(l), "drei Touren"); P(-1); Ist.Gleich(-3, k.Expeditionen.Bilanz(l), "die erste zählt nicht mehr"); Ist.Gleich(.5, k.Expeditionen.Zutrauen(l), "dafür gibt es noch die Hälfte"); P(-4); Ist.Gleich(0.0, k.Expeditionen.Zutrauen(l), "und jetzt nichts mehr"); Ist.Gleich(1.0, k.Expeditionen.Zutrauen(ich), "wer noch nichts geleitet hat, bekommt alles");
        // Eine ganze Fahrt mit zwei Toten, einmal gut und einmal schlecht geführt
        foreach (var (oben, tote, fuehrung, soll) in new[] { (true, 0, 9, 3), (false, 0, 9, -1), (false, 2, 9, -3), (true, 1, 1, -1) }) { var (w, i2, l2, f2) = Lage(); Ist.Wahr(f2.Length >= 4, "vier"); var f = Plane(w, l2, f2.Append(l2).ToArray(), Pumori, Expeditionsart.Selbststaendig, 14); w.Bestand[l2].Kletterer.Koennen[(int)Faehigkeit.Fuehrung] = (byte)fuehrung; Innen.Setze(f, "<Stand>k__BackingField", Fahrtstand.AmBerg); for (int i = 0; i < tote; i++) w.Verteiler.Schritt(() => w.Leute.Stirbt(f2[i], Todesart.AmBerg, Pumori)); w.Verteiler.Schritt(() => w.Fahrten.VomBerg(f, new Bergergebnis(oben ? new[] { l2 } : Array.Empty<int>(), oben ? w.Heute : null))); Ist.Gleich(soll, w.Expeditionen.Bilanz(l2), $"oben {oben}, tot {tote}, Führung {fuehrung}"); }
        var ab = Plane(k, fr[0], new[] { fr[0], fr[1], fr[2] }, Pumori, Expeditionsart.Selbststaendig, 14); k.Verteiler.Schritt(() => k.Fahrten.SageAb(ab, Platzgrund.Abgesagt)); Ist.Gleich(-2, k.Expeditionen.Bilanz(fr[0]), "abgesagt ohne guten Grund");
    }

    [Pruefung]
    public static void Der_Verein_tauscht_seinen_Organisator_aus()
    {
        // Bis -1 bleibt er, bis -4 nur für einen Besseren, ab -5 muss er gehen
        foreach (var (punkte, besser, bleibt) in new[] { (-1, true, true), (-3, false, true), (-3, true, false), (-5, false, false) })
        {
            var (k, ich, _, _) = Lage(); int alt = Mensch(k, 6), neu = Mensch(k, 9); foreach (int w in new[] { alt, neu }) Innen.Tue(k, k.Leute, "GibStelle", w, "zusaetzlich"); Zuege(k, neu, "Mag große Höhe"); Zuege(k, alt, "Mag große Höhe"); k.Bestand[ich].Kletterer.Koennen[(int)Faehigkeit.Fuehrung] = 1; k.Verteiler.Schritt(() => ((SortedSet<int>)Innen.Feld<object>(k.Expeditionen, "_orgas")).Clear()); if (besser) Innen.Feld<SortedSet<int>>(k.Expeditionen, "_orgas").Add(neu);
            else k.Bestand[neu].Kletterer.Land = "FRENCH"; var v = Leite(k, alt); Innen.Tue(k, k.Expeditionen, "NotiereBilanz", alt, punkte); Innen.Tue(k, k.Expeditionen, "PruefeChef", v, Geber(k)); int chef = F<int>(v, "Chef"); Ist.Gleich(bleibt, chef == alt, $"Bilanz {punkte}, Besserer da {besser}, jetzt leitet {(chef == alt ? "der alte" : chef == neu ? "der neue" : "ein anderer")}"); if (besser && !bleibt) Ist.Gleich(neu, chef, "der Bessere"); Ist.Wahr(chef > 0, "irgendwer leitet ihn immer"); if (chef != alt) Ist.Gleich("zusaetzlich", k.Leute.Stelle(alt), "der alte ist frei");
        }
    }

    [Pruefung]
    public static void Ein_Kletterer_wird_nur_Organisator_wenn_er_der_Typ_dafuer_ist()
    {
        var (k, _, l, _) = Lage(); int Typ(params string[] z) { Zuege(k, l, z); return (int)Innen.Rufe(k.Expeditionen, "Typ", l)!; } int leer = Typ(); Ist.Gleich(leer + 2, Typ("Geborener Anführer"), "geborener Anführer"); Ist.Gleich(leer + 2, Typ("Diszipliniert", "Kontrollierend"), "je einer dazu"); Ist.Gleich(leer - 1, Typ("Verschlossen"), "einer weg"); Ist.Wahr(Typ("Geborener Anführer", "Neigt zu Panik") < 0, "wer zu Panik neigt, nie");
        Zuege(k, l, "Geborener Anführer"); Innen.Rufe(k.Ruhm, "Wechsle", l, Karrierestand.Halbrente); Ist.Wahr(k.Expeditionen.WirdGrosserLeiter(l), "in Halbrente kann er ein großer Leiter werden"); var g = Geber(k); int[] wer = (int[])Innen.Rufe(k.Expeditionen, "Kandidaten", g, 0)!; Ist.Wahr(wer.Contains(l), "der Verein fragt ihn"); k.Bestand[l].Kletterer.Koennen[(int)Faehigkeit.Fuehrung] = 4; Ist.Wahr(!((int[])Innen.Rufe(k.Expeditionen, "Kandidaten", g, 0)!).Contains(l), "mit Führung 4 nicht"); k.Bestand[l].Kletterer.Koennen[(int)Faehigkeit.Fuehrung] = 9;
        var v = Leite(k, l); Ist.Gleich(Leuterolle.Organisator, k.Leute.Rolle(l), "er ist jetzt Organisator"); Ist.Gleich(Verein, k.Expeditionen.Verein(l), "und hat einen Verein"); Ist.Gleich(l, F<int>(v, "Chef"), "leitet ihn");
    }

    [Pruefung]
    public static void Der_Spieler_leitet_einen_Verein_vom_Angebot_bis_zur_Heimkehr()
    {
        var (k, ich, l, fr) = Lage(80000); Zuege(k, ich, "Mag große Höhe"); for (int i = 0; i < 4; i++) Mensch(k); var v = Stand(k); S(v, "Ruht", false); S(v, "Fahrt", 0); S(v, "Chef", 0); NurIch(k); Innen.Tue(k, k.Expeditionen, "SucheChef", v); var q = Offen(k, "stelle"); Console.WriteLine("  " + Satz(k, q)); Antworte(k, q, "stelle_ja"); Ist.Gleich(ich, F<int>(v, "Chef"), "er leitet ihn"); Ist.Gleich(Leuterolle.Kletterer, k.Leute.Rolle(ich), "und klettert weiter selbst");
        // Das Geld reicht erst nicht, dann schon
        Raeume(k); S(v, "Ziel", Pumori); S(v, "Neu", false); S(v, "Route", k.Fern.Routen(Pumori).First(r => r.Bekannt).Id); Kasse(k, Verein, 100); Innen.Tue(k, k.Expeditionen, "Zielwahl", v); Ist.Wahr(k.Offen("expeditionen/auftrag") is null, "ohne Geld kein Auftrag"); Kasse(k, Verein, 60000); Innen.Tue(k, k.Expeditionen, "Zielwahl", v); q = Offen(k, "auftrag"); Console.WriteLine("  " + Satz(k, q)); int konto = k.Geld.Konto(ich); Antworte(k, q, "auftrag_ja"); var f = k.Fahrten.Von(ich).First(x => x.Von == "expeditionen"); Ist.Gleich(Pumori, f.Ziel, "dorthin"); Ist.Gleich(Verein, k.Expeditionen.GeberVon(f.Nr), "der Verein zahlt"); Ist.Gleich(0, k.Geld.Geberkasse(Verein), "aus seiner Kasse");
        var gesehen = BisHeim(k, f); Console.WriteLine("  " + string.Join(" | ", gesehen.Distinct().Take(12))); Ist.Gleich(Fahrtstand.Vorbei, f.Stand, "bis heim"); Ist.Wahr(gesehen.Contains("expeditionen/art") && gesehen.Contains("expeditionen/wen") && gesehen.Contains("expeditionen/antrag"), "er plant sie selbst"); Ist.Wahr(f.Leute.Count >= 2, "mit anderen"); Ist.Wahr(k.Geld.Geberkasse(Verein) is > 60000 and < 120000, $"was übrig ist, geht zurück: {k.Geld.Geberkasse(Verein)}"); Ist.Wahr(k.Geld.Konto(ich) > konto - 4000, "ihn kostet es fast nichts"); Ist.Wahr(k.Expeditionen.Bilanz(ich) != 0, "die Bilanz zählt");
        Innen.Tue(k, k.Expeditionen, "NotiereBilanz", ich, -9); Innen.Tue(k, k.Expeditionen, "PruefeChef", v, Geber(k)); Ist.Wahr(F<int>(v, "Chef") != ich, "danach muss er gehen");
    }

    [Pruefung]
    public static void Der_Spieler_kann_den_Auftrag_ablehnen_verschieben_oder_ein_anderes_Ziel_wollen()
    {
        foreach (string wie in new[] { "auftrag_nein", "auftrag_spaeter", "auftrag_anderes" })
        {
            var (k, ich, _, _) = Lage(80000); var v = Leite(k, ich); Raeume(k); S(v, "Ziel", Pumori); S(v, "Neu", false); S(v, "Route", k.Fern.Routen(Pumori).First(r => r.Bekannt).Id); Kasse(k, Verein, 60000); Innen.Tue(k, k.Expeditionen, "Zielwahl", v); var q = Offen(k, "auftrag"); var ab = DateOnly.FromDayNumber((int)q.Zahl); Antworte(k, q, wie); var f = k.Fahrten.Von(ich).FirstOrDefault(x => x.Von == "expeditionen");
            if (wie == "auftrag_nein") Ist.Wahr(f is null && k.Geld.Geberkasse(Verein) == 60000, "dieses Jahr nicht"); if (wie == "auftrag_spaeter") Ist.Gleich(ab.AddYears(1), f!.Abreise, "ein Jahr später"); if (wie == "auftrag_anderes") Ist.Wahr(F<string>(v, "Ziel") != Pumori, "ein anderer Berg");
        }
        var (w, ich2, _, _) = Lage(80000); var v2 = Stand(w); S(v2, "Ruht", false); S(v2, "Chef", 0); NurIch(w); Innen.Tue(w, w.Expeditionen, "SucheChef", v2); Antworte(w, Offen(w, "stelle"), "stelle_nein"); Ist.Wahr(F<int>(v2, "Chef") is var c && c > 0 && c != ich2, "dann leitet ihn ein anderer");
    }

    [Pruefung]
    public static void Fehlt_Geld_zahlt_ein_Gast_mit()
    {
        foreach (bool ja in new[] { true, false })
        {
            var (k, ich, _, fr) = Lage(60000); int gast = Mensch(k, 2, 90000); k.Bestand.Wechsle(gast, Personenart.Gast); Innen.Feld<SortedSet<int>>(k.Expeditionen, "_gaeste").Add(gast); Freunde(k, ich, gast); var f = Plane(k, ich, fr.Append(ich).ToArray(), Pumori, Expeditionsart.Unterstuetzt, 15); Raeume(k); k.Verteiler.Schritt(() => k.Expeditionen.SuchtGaeste(f.Nr, 6000)); var q = Offen(k, "gast"); Console.WriteLine("  " + Satz(k, q)); int vorher = k.Geld.Konto(gast); Antworte(k, q, ja ? "gast_ja" : "gast_nein"); Ist.Gleich(ja, k.Expeditionen.ImBasislager(f.Nr).Contains((gast, Aufgabe.Gast)), "er sitzt im Basislager"); if (!ja) { Ist.Gleich(vorher, k.Geld.Konto(gast), "zahlt nichts"); continue; } Ist.Wahr(vorher - k.Geld.Konto(gast) > 6000, "das Fehlende und was er selbst kostet");
            k.Verteiler.Schritt(() => k.Expeditionen.SuchtGaeste(f.Nr, 25000)); Ist.Wahr(k.Expeditionen.ImBasislager(f.Nr).Count(u => u.Posten == Aufgabe.Gast) <= 2, "höchstens zwei"); Raeume(k); k.Verteiler.Schritt(() => k.Expeditionen.Beantrage(f.Nr)); var gesehen = BisHeim(k, f); Ist.Gleich(Fahrtstand.Vorbei, f.Stand, "bis heim, " + string.Join(" | ", gesehen.TakeLast(9)));
        }
        var (w, _, l2, fr2) = Lage(); int g2 = Mensch(w, 2, 90000); Innen.Feld<SortedSet<int>>(w.Expeditionen, "_gaeste").Add(g2); Freunde(w, l2, g2); var a = Plane(w, l2, new[] { l2, fr2[0] }, Pumori, Expeditionsart.Alpinstil, 14); w.Verteiler.Schritt(() => w.Expeditionen.SuchtGaeste(a.Nr, 6000)); Ist.Gleich(0, w.Expeditionen.ImBasislager(a.Nr).Count, "ohne Basislager keine Gäste"); w.Verteiler.Schritt(() => w.Fahrten.SageAb(a, Platzgrund.Wetter)); var b = Plane(w, l2, new[] { l2, fr2[0], fr2[1], fr2[2] }, Pumori, Expeditionsart.Selbststaendig, 15); w.Verteiler.Schritt(() => w.Expeditionen.SuchtGaeste(b.Nr, 6000)); Ist.Gleich(1, w.Expeditionen.ImBasislager(b.Nr).Count, "andere nehmen ihn einfach mit");
    }

    [Pruefung]
    public static void Firmen_brauchen_ab_1995_gute_Fuehrer_und_fragen_auch_den_Spieler()
    {
        var (k, ich, _, _) = Lage(20000); int guter = Mensch(k, 9, 1000, Kern.Karriere.Geld.Berufe.Bergfuehrer), schwacher = Mensch(k, 6, 1000, Kern.Karriere.Geld.Berufe.Bergfuehrer); void Werk(int w, double m) => Innen.Setze(Innen.Feld<object>(k.Ruhm, "_name").GetType().GetProperty("Item")!.GetValue(Innen.Feld<object>(k.Ruhm, "_name"), new object[] { w })!, "Lebenswerk", m); foreach (int w in new[] { ich, guter, schwacher }) Werk(w, 5000);
        Innen.Tue(k, k.Expeditionen, "FirmenImJanuar"); Ist.Wahr(k.Fahrten.Von(guter).Count == 0 && k.Offen("expeditionen/firma") is null, "1963 gibt es keine Firmen"); foreach (var f0 in k.Fahrten.Alle.ToArray()) if (f0.Stand == Fahrtstand.Geplant) k.Verteiler.Schritt(() => k.Fahrten.SageAb(f0, Platzgrund.Wetter)); Am(k, new DateOnly(1996, 1, 2)); Innen.Tue(k, k.Expeditionen, "FirmenImJanuar");
        var fg = k.Fahrten.Von(guter).Single(); Console.WriteLine($"  {k.Regeln.Berge[fg.Ziel].Name} {fg.Abreise} bis {fg.Rueckkehr}"); Ist.Wahr(k.Expeditionen.Firmenfahrt(fg.Nr) && k.Regeln.Berge[fg.Ziel].Name == "Mount Everest", "er führt am Everest"); Ist.Gleich(0, k.Fahrten.Von(schwacher).Count, "mit Höhe 6 nimmt ihn keine Firma"); var q = Offen(k, "firma"); Console.WriteLine("  " + Satz(k, q)); Antworte(k, q, "firma_ja"); var f = k.Fahrten.Von(ich).Single(x => k.Expeditionen.Firmenfahrt(x.Nr)); Ist.Gleich(Beitragsart.Pro, k.Expeditionen.Abgemacht(f.Nr, ich)!.Geld, "er wird bezahlt"); Ist.Wahr(k.Expeditionen.DarfLos(f.Nr), "die Genehmigung hat die Firma");
        Innen.Setze(f, "<Stand>k__BackingField", Fahrtstand.AmBerg); Am(k, f.BergBis); int konto = k.Geld.Konto(ich); Innen.Tue(k, k.Expeditionen, "FirmaFertig", f.Nr); Ist.Gleich(Fahrtstand.Rueckreise, f.Stand, "es geht heim");
    }

    [Pruefung]
    public static void Ein_grosser_Leiter_plant_ohne_Verein_fuer_seinen_Traum()
    {
        var (k, _, l, fr) = Lage(); var alle = fr.Concat(Enumerable.Range(0, 6).Select(_ => Mensch(k))).ToArray(); foreach (int w in alle) { Freunde(k, l, w); Zuege(k, w, "Mag große Höhe", "Waghalsig"); } Zuege(k, l, "Stur"); k.Bestand.Wechsle(l, Personenart.Organisator); Innen.Tue(k, k.Leute, "GibStelle", l, "zusaetzlich"); Innen.Feld<SortedSet<int>>(k.Expeditionen, "_orgas").Add(l); k.Geld.Bekomme(l, 200000, Einnahme.Sonstiges); foreach (int w in alle) k.Geld.Bekomme(w, 100000, Einnahme.Sonstiges); string everest = k.Regeln.Berge.Alle.First(b => b.Name == "Mount Everest").Id; k.Verteiler.Schritt(() => k.Planung.SetzeTraum(l, new Vorsatz(160, everest))); Ist.Wahr(k.Planung.Traumberge(l).SequenceEqual(new[] { everest }), "sein Traum ist der Everest");
        int konto = k.Geld.Konto(l); Innen.Tue(k, k.Expeditionen, "FreieLeiter"); var f = k.Fahrten.Alle.FirstOrDefault(x => k.Expeditionen.Organisator(x.Nr) == l) ?? throw new PruefungFehlt("er plant nichts"); Console.WriteLine($"  {k.Regeln.Berge[f.Ziel].Name} {f.Abreise}, {f.Leute.Count} Leute, {k.Expeditionen.Von(f.Nr)!.Art}"); Ist.Gleich(everest, f.Ziel, "dorthin"); Ist.Wahr(!f.Leute.Contains(l) && k.Expeditionen.ImBasislager(f.Nr).Any(u => u.Wer == l), "er bleibt unten"); Ist.Gleich("", k.Expeditionen.GeberVon(f.Nr), "ohne Verein"); Ist.Wahr(k.Geld.Konto(l) < konto, "er zahlt seinen Teil"); Ist.Wahr(k.Expeditionen.Organisiert(l), "er organisiert gerade"); int zahl = k.Fahrten.Alle.Count; Innen.Tue(k, k.Expeditionen, "FreieLeiter"); Ist.Gleich(zahl, k.Fahrten.Alle.Count, "zwei zugleich macht er nicht");
        // Schaffen es seine Leute, ist der Traum erfüllt, obwohl er selbst nie oben war
        Innen.Setze(f, "<Stand>k__BackingField", Fahrtstand.AmBerg); k.Verteiler.Schritt(() => k.Fahrten.VomBerg(f, new Bergergebnis(f.Leute.Take(2).ToArray(), k.Heute))); Ist.Wahr(k.Planung.Lebenstraum(l)?.Nr != 160, "der Traum ist erfüllt"); Ist.Gleich(3, k.Expeditionen.Bilanz(l), "und die Bilanz gehört ihm"); Ist.Gleich(0, k.Expeditionen.Bilanz(f.Leiter), "nicht dem, der am Berg führt");
    }

    [Pruefung]
    public static void Ein_Verein_sucht_sich_Ziele_nach_Prestige()
    {
        var (k, _, l, _) = Lage(); object Ziele(string id) { var v = Leite(k, l, id); Kasse(k, id, 180000); return Innen.Rufe(k.Expeditionen, "BesteZiele", v, Geber(k, id), 5)!; } string[] Namen(object o) => ((System.Collections.IEnumerable)o).Cast<object>().Select(x => ((Kern.Karriere.Planung.Bergblick)x.GetType().GetField("Item1")!.GetValue(x)!).Info.Name).ToArray(); double[] Wert(object o) => ((System.Collections.IEnumerable)o).Cast<object>().Select(x => (double)x.GetType().GetField("Item4")!.GetValue(x)!).ToArray();
        k.Bestand[l].Kletterer.Land = "JAPANESE"; var alpen = Ziele("verein_11"); Console.WriteLine("  Alpen: " + string.Join(", ", Namen(alpen).Zip(Wert(alpen)).Select(x => x.First + " " + x.Second))); Ist.Wahr(Namen(alpen).All(n => k.Regeln.Berge.Alle.First(b => b.Name == n).Id.StartsWith("OBJ_ALPS", StringComparison.Ordinal)), "wer die Alpen fördert, will in die Alpen"); Ist.Wahr(Wert(alpen).SequenceEqual(Wert(alpen).OrderDescending()) && Wert(alpen)[0] >= 300, "neue Linien an den berühmtesten Bergen"); k.Bestand[l].Kletterer.Land = "GERMAN"; var hoch = Ziele("verein_06"); Console.WriteLine("  Höhe und Neues: " + string.Join(", ", Namen(hoch).Zip(Wert(hoch)).Select(x => x.First + " " + x.Second))); Ist.Wahr(Namen(hoch).All(n => k.Regeln.Berge.Alle.First(b => b.Name == n).Hoehe >= 7000), "wer Höhe fördert, will ab 7.000 m");
        var v6 = Stand(k); S(v6, "Weg", k.Regeln.Berge.Alle.First(b => b.Name == Namen(hoch)[0]).Id); Ist.Wahr(!Namen(Innen.Rufe(k.Expeditionen, "BesteZiele", v6, Geber(k), 5)!).Contains(Namen(hoch)[0]), "woran er gescheitert ist, fällt weg");
    }
}
