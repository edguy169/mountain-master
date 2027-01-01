using System.Collections;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Ruhm;
using MountainMaster.Tests.Karriere.Fix11;
using static MountainMaster.Tests.Karriere.Fix11.Innen;

namespace MountainMaster.Tests.Karriere.Beheben;

/// <summary>Umzug, Trennung, Aufhören, Tod, Freunde und was nach dem Laden noch da ist (REDWM 8, 9, 12, 15, 29, 31 bis 37).</summary>
public static class LebenBehebenTests
{
    private const string Everest = "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST", Eiger = "OBJ_ALPS_BERNESE_ALPS_EIGER";
    private static Karrierewelt Neu(Karrierewelt k) => Weltprobe.NeuGeladen(k, WeiterspielenTests.MitFragen);

    [Pruefung]
    public static void Nr29_nach_dem_Umzug_zaehlt_die_Anreise_vom_neuen_Ort()
    {
        var k = Griffe.Welt(31); int ich = k.Spieler; k.Allein(ich); k.Sauber(ich, 50_000); var l = k.Freie(1).Prepend(ich).ToArray(); var f = k.Fahrt(Eiger, 300, 3, Fahrtart.Tour, ich, l); string da = k.Bestand[ich].Kletterer.Heimat; int Hin() => f.BergAb.DayNumber - f.Abreise.DayNumber;
        int vorher = Hin(); var ort = k.Leute.Wohnorte.Where(o => o != da && k.Leute.Umzug(ich, o).Geht).OrderByDescending(o => k.Leute.Umzug(ich, o).Ausland).First(o => { string h = k.Bestand[ich].Kletterer.Heimat; k.Bestand[ich].Kletterer.Heimat = o; int t = k.Zeit.Reise(ich, Eiger, f.Abreise).TageHin; k.Bestand[ich].Kletterer.Heimat = h; return t != vorher; });
        int ab = k.Merkposten(); k.Verteiler.Schritt(() => k.Leute.ZiehtUm(ich, ort)); int soll = k.Zeit.Reise(ich, Eiger, f.Abreise).TageHin; Console.WriteLine($"  von {da} nach {ort}: {vorher} Tage, jetzt {Hin()}"); Ist.Gleich(soll, Hin(), "Anreise vom neuen Ort");
        var frei = Feld<IList>(k.Geldstand(ich), "Frei").Cast<object>().First(x => Feld<int>(x, "Fahrt") == f.Nr); Ist.Gleich(f.Rueckkehr.AddDays(-1), Feld<DateOnly>(frei, "Plan"), "der Urlaub geht mit"); Ist.Wahr(k.Beziehungen.Tagebuch.Skip(ab).Any(z => z.Text.Schluessel == "karriere_leute.reise_anders"), "und er erfährt es"); Console.WriteLine("  " + k.Satz("karriere_leute.reise_anders"));
    }

    [Pruefung]
    public static void Nr31_nach_Trennung_und_Tod_kommt_keiner_mehr_mit_und_das_Geld_ist_zurueck()
    {
        foreach (bool tot in new[] { false, true })
        {
            var k = Griffe.Welt(32); int ich = k.Spieler, er = k.Passend(ich); k.Allein(ich, er); k.Sauber(ich, 90_000); k.Paar(ich, er); var f = k.Fahrt(Everest, 300, 60, Fahrtart.Expedition, ich, k.Freie(3).Where(w => w != er).Take(2).Prepend(ich).ToArray());
            var b = Feld<IDictionary>(k.Beziehungen, "_begleiter"); int vorher = k.Geld.Konto(ich); Tue(k, k.Beziehungen, "NimmtPartnerMit", f.Nr, "ins_basislager"); int kostet = vorher - k.Geld.Konto(ich); Ist.Wahr(b.Contains(f.Nr), "er käme mit"); k.Hat(er, k.Geld.Konto(ich)); int da = k.Geld.Konto(ich);
            if (tot) k.Leute.Stirbt(er, Todesart.Unfall); else Tue(k, k.Beziehungen, "TrenneSpieler"); Ist.Wahr(!b.Contains(f.Nr), "er steht nicht mehr dabei"); Console.WriteLine($"  gekostet {kostet}, vorher {da}, nachher {k.Geld.Konto(ich)}"); if (kostet > 0 && !tot) Ist.Gleich(da + kostet, k.Geld.Buchungen(ich).Where(x => x.Was == "Zurueck").Sum(x => x.Betrag) + da, "das Geld ist zurück");
            if (kostet > 0) Ist.Wahr(k.Geld.Buchungen(ich).Any(x => x.Was == "Zurueck" && x.Betrag == kostet), "zurückgebucht"); Ist.Wahr(k.Expeditionen.ImBasislager(f.Nr).All(u => u.Wer != er), "auch kein Posten");
        }
    }

    [Pruefung]
    public static void Nr32_wer_heiratet_ist_Familie_und_nach_der_Trennung_nicht_mehr()
    {
        var k = Griffe.Welt(33); var l = k.Freie(2); (k.Bestand[l[0]].Kletterer.Frau, k.Bestand[l[1]].Kletterer.Frau) = (false, true); k.Allein(l); k.Paar(l[0], l[1]); bool Familie() => k.Beziehungen.WieStehen(l[0], l[1]).Familie; Tue(k, k.Beziehungen, "Heirate", l[0], k.Leben(l[0])); Ist.Wahr(Familie(), "verheiratet"); k.Trenne(l[0]); Ist.Wahr(!Familie(), "getrennt");
        k = Griffe.Welt(34, 300); var paar = k.Bestand.Alle.Where(p => p.Lebt && p.Nummer != k.Spieler && k.Beziehungen.Stand(p.Nummer) == Familienstand.Verheiratet && k.Beziehungen.PartnerNummer(p.Nummer) > 0 && k.Beziehungen.PartnerNummer(p.Nummer) != k.Spieler).Select(p => p.Nummer).FirstOrDefault(); Ist.Wahr(paar > 0, "ein Ehepaar von vor 1963"); int mit = k.Beziehungen.PartnerNummer(paar); Ist.Wahr(k.Beziehungen.WieStehen(paar, mit).Familie, "Familie"); k.Trenne(paar); Ist.Wahr(!k.Beziehungen.WieStehen(paar, mit).Familie, "und danach nicht mehr");
    }

    [Pruefung]
    public static void Nr33_wer_aufhoeren_will_plant_nichts_Neues_und_hoert_wirklich_auf()
    {
        var k = Griffe.Welt(35, 200, 200); var l = k.Bestand.Alle.Where(p => p.Lebt && p.Art == Personenart.Kletterer && p.Nummer != k.Spieler && k.Fahrten.Laufende(p.Nummer) is null && k.Fahrten.Von(p.Nummer).Any(f => f.Stand == Fahrtstand.Geplant)).Select(p => p.Nummer).Take(20).ToArray(); Ist.Wahr(l.Length >= 10, "genug Leute mit Plänen");
        foreach (int w in l) Tue(k, k.Ruhm, "GehtInRente", w); int bis = k.Fahrten.Alle.Max(f => f.Nr), neue = 0; var spaet = k.Heute.AddDays(900); var gesehen = new HashSet<int>();
        while (k.Heute < spaet) { k.Weiter(5); foreach (var f in k.Fahrten.Alle.Where(f => f.Nr > bis)) if (gesehen.Add(f.Nr) && f.Leute.Any(w => l.Contains(w))) { neue++; Console.WriteLine($"  {k.Heute} {f.Nr} {f.Art} {f.Von} Leiter {f.Leiter} ({string.Join(",", f.Leute.Where(l.Contains))})"); } foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); }
        Ist.Gleich(0, neue, "keine neue Fahrt"); Ist.Wahr(l.Where(k.Bestand.Lebt).All(w => k.Ruhm.Stand(w) == Karrierestand.Rente), "alle haben aufgehört: " + string.Join(",", l.Where(w => k.Bestand.Lebt(w) && k.Ruhm.Stand(w) != Karrierestand.Rente)));
    }
    [Pruefung]
    public static void Nr33_faellt_die_letzte_Fahrt_aus_ist_Schluss()
    {
        var k = Griffe.Welt(36); var l = k.Freie(2); foreach (int w in l) k.Sauber(w, 50_000); var f = k.Fahrt(Eiger, 100, 3, Fahrtart.Tour, l[0], l); Tue(k, k.Ruhm, "GehtInRente", l[1]); Ist.Wahr(k.Ruhm.Stand(l[1]) != Karrierestand.Rente, "die eine macht er noch"); k.Verteiler.Schritt(() => k.Fahrten.SageAb(f, Platzgrund.Abgesagt)); Ist.Wahr(k.Ruhm.Stand(l[1]) == Karrierestand.Rente, "abgesagt, er hört auf");
    }

    [Pruefung]
    public static void Nr34_und_35_nach_dem_Aufhoeren_und_nach_dem_Tod_ist_keine_Anfrage_mehr_offen()
    {
        var k = Griffe.Welt(37); int ich = k.Spieler; var l = k.Freie(3); void Frage(string art, int von) => k.Fragen.Stelle(art, TextRef.Von("karriere_beziehungen.antwort_person", ("wer", "X")), new[] { TextRef.Von("karriere_beziehungen.antwort_kann_mit"), TextRef.Von("karriere_beziehungen.antwort_diesmal_nicht") }, 0, 1, k.Heute.AddDays(20), von, 999999, l[2].ToString());
        foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); Frage("beziehungen/mitbringen", l[0]); Frage("beziehungen/mitbringen", l[1]); k.Leute.Stirbt(l[0], Todesart.Unfall); Ist.Wahr(k.Fragen.Offen.All(q => q.Von != l[0]), "35: ein Toter fragt nichts mehr"); Ist.Wahr(k.Fragen.Offen.Any(q => q.Von == l[1]), "der andere schon");
        while (k.Fahrten.Laufende(ich) is not null) k.Weiter(1); Ist.Wahr(k.Ruhm.HoereAuf(), "aufgehört"); Ist.Wahr(k.Fragen.Offen.All(q => q.Art != "beziehungen/mitbringen"), "34: keine Frage zu einer Fahrt mehr offen");
    }

    [Pruefung]
    public static void Nr36_stirbt_der_Organisator_macht_es_der_Leiter()
    {
        foreach (bool tot in new[] { true, false })
        {
            var k = Griffe.Welt(38); var l = k.Freie(4); foreach (int w in l) k.Sauber(w, 90_000); var f = k.Fahrt(Everest, 400, 60, Fahrtart.Expedition, l[0], l.Take(3).ToArray()); var e = Feld<IDictionary>(k.Expeditionen, "_exp"); if (!e.Contains(f.Nr)) Tue(k, k.Expeditionen, "Uebliche", f); Setze(e[f.Nr]!, "Organisator", l[3]); Ist.Gleich(l[3], k.Expeditionen.Organisator(f.Nr), "er organisiert");
            if (tot) k.Leute.Stirbt(l[3], Todesart.Unfall); else Tue(k, k.Ruhm, "Wechsle", l[3], Karrierestand.Rente); Ist.Gleich(0, k.Expeditionen.Organisator(f.Nr), "niemand außer dem Leiter");
        }
    }

    [Pruefung]
    public static void Nr37_wer_absagt_nennt_den_wahren_Grund()
    {
        var k = Griffe.Welt(39); var l = k.Freie(3); (k.Bestand[l[1]].Kletterer.Frau, k.Bestand[l[2]].Kletterer.Frau) = (true, false); k.Allein(l); Neingrund Sagt(int w) => k.Planung.WasSagtEr(w, l[0], Eiger, "", k.Heute.AddDays(20), k.Heute.AddDays(25)).Nein;
        k.Paar(l[2], l[1]); k.Kind(l[1]); var baby = Sagt(l[1]); Ist.Wahr(baby != Neingrund.Verletzt, $"Babypause ist keine Krankheit ({baby})"); Tue(k, k.Ruhm, "Wechsle", l[2], Karrierestand.Rente); var rente = Sagt(l[2]); Ist.Wahr(rente != Neingrund.Verletzt && rente != baby, $"Rente auch nicht ({rente})");
        foreach (var g in new[] { baby, rente }) { k.Kern.Texte.WaehleSprache("de"); Console.WriteLine("  " + k.Kern.Texte.Hole(MountainMaster.Kern.Karriere.Planung.Planungstexte.Nein(g))); }
    }

    [Pruefung]
    public static void Nr12_sind_alle_Routennamen_vergeben_gibt_es_einen_Ersatz_und_keine_endlose_Frage()
    {
        var k = Griffe.Welt(40); int ich = k.Spieler; string ziel = Eiger, route = k.Fern.Routen(ziel).First().Id; var chronik = Feld<IList>(k.Ruhm, "_chronik"); var art = chronik.GetType().GetGenericArguments()[0]; var vorlage = k.Ruhm.ChronikAm(ziel).First();
        var e = vorlage with { Art = Chronikart.NeueRoute, Route = route, Wer = new[] { ich }, Tag = k.Heute }; chronik.Add(e); var am = Feld<IDictionary>(k.Ruhm, "_chronikAm"); if (!am.Contains(ziel)) am[ziel] = new List<int>(); ((IList)am[ziel]!).Add(chronik.Count - 1); var namen = Feld<IDictionary>(k.Ruhm, "_routennamen");
        Tue(k, k.Ruhm, "FrageNachName", e, 0); int runden = 0; for (; runden < 200 && k.Offen("ruhm/routenname") is { } q; runden++) { foreach (var a in q.Antworten) if (a.Werte.TryGetValue("name", out var n)) namen[ziel + "|x" + namen.Count] = n; k.Fragen.Beantworte(q.Nr, q.Antworten.Count - 1); }
        Ist.Wahr(runden < 200, "irgendwann ist Schluss"); Console.WriteLine($"  nach {runden} Fragen heißt sie {k.Ruhm.Routenname(ziel, route)}"); Ist.Wahr(k.Ruhm.Routenname(ziel, route).Length > 0, "sie hat einen Namen");
    }

    [Pruefung]
    public static void Nr8_und_9_Rettung_und_Zurueckgelassen_stehen_auch_nach_dem_Laden_noch_da()
    {
        (string Chronik, string Ruf) Lauf(bool laden)
        {
            var k = Griffe.Welt(41); var l = k.Freie(3); foreach (int w in l) k.Sauber(w, 50_000); var f = k.Fahrt(Eiger, 2, 3, Fahrtart.Tour, l[0], l); int nr = f.Nr; k.Verteiler.Melde(new RettungAmBerg(f, new[] { l[1] }, new[] { l[2] })); k.Verteiler.Melde(new AnlaesseAmBerg(f, new[] { new MountainMaster.Kern.Notfall.Berganlass(l[1], l[0], MountainMaster.Kern.Notfall.Berganlassart.Zurueckgelassen) }));
            if (laden) k = Neu(k); var r = Feld<IDictionary>(k.Ruhm, "_rettung"); var z = Feld<IEnumerable>(k.Beziehungen, "_liessZurueck"); return (string.Join(",", r.Keys.Cast<object>()), string.Join(",", z.Cast<object>()));
        }
        var (a, b) = (Lauf(false), Lauf(true)); Ist.Wahr(a.Chronik.Length > 0 && a.Ruf.Length > 0, "gemerkt"); Ist.Gleich(a.Chronik, b.Chronik, "8: die Rettung"); Ist.Gleich(a.Ruf, b.Ruf, "9: wer jemanden zurückließ");
    }

    [Pruefung]
    public static void Nr15_Freunde_laden_die_eigene_Figur_in_einem_gewoehnlichen_Jahr_ein()
    {
        int fragen = 0, mit = 0, selbst = 0;
        foreach (long saat in new long[] { 42, 43, 44 })
        {
            var k = Griffe.Welt(saat, 200, 30); int ich = k.Spieler; k.Allein(ich); k.Sauber(ich, 30_000); var l = k.Freie(200, w => k.Leute.Wohnland(w) == k.Leute.Wohnland(ich)).Concat(k.Bestand.Alle.Where(p => p.Lebt && p.Art == Personenart.Kletterer && p.Nummer != ich && k.Leute.KannKlettern(p.Nummer)).OrderBy(p => Math.Abs(k.Leute.Koennen(p.Nummer, Faehigkeit.Fels) - k.Leute.Koennen(ich, Faehigkeit.Fels))).Select(p => p.Nummer)).Distinct().Take(6).ToArray();
            foreach (int w in l) { k.Beziehungen.LerntKennen(ich, w, Kennenlernort.Tour); Rufe(k.Beziehungen, "Setze", ich, w, 75.0, 75.0); Rufe(k.Beziehungen, "Setze", w, ich, 75.0, 75.0); var p = Rufe(k.Beziehungen, "NimmPaar", ich, w)!; Setze(p, "Stufe", Array.IndexOf(l, w) < 3 ? Freundschaft.EngerFreund : Freundschaft.Freund); Setze(p, "Touren", 4); Setze(p, "Halbe", 12); Setze(p, "Erste", k.Heute.DayNumber - 1500); Setze(p, "Letzte", k.Heute.DayNumber - 30); } Console.WriteLine($"  {k.Beziehungen.Bekannte(ich).Count(w => k.Beziehungen.WieStehen(ich, w).Stufe >= Freundschaft.Freund)} Freunde");
            var bis = k.Heute.AddDays(365); var gesehen = new HashSet<long>(); var arten = new SortedDictionary<string, int>(); while (k.Heute < bis && k.SpielerLebt) { k.Weiter(1); foreach (var q in k.Fragen.Offen.ToArray()) { if (gesehen.Add(q.Nr)) arten[q.Art] = arten.GetValueOrDefault(q.Art) + 1; if (q.Art == "beziehungen/mitgenommen") { fragen++; if (fragen <= 3) Console.WriteLine("  " + k.Kern.Texte.Hole(q.Text)); k.Fragen.Beantworte(q.Nr, 0); if (k.Fahrten.Finde((int)q.Zahl)?.Leute.Contains(ich) == true) mit++; } else { if (q.Art == "beziehungen/wen_mitbringen" && selbst++ < 2) Console.WriteLine("  " + k.Kern.Texte.Hole(q.Text) + " " + string.Join(" / ", q.Antworten.Select(k.Kern.Texte.Hole))); k.Fragen.Beantworte(q.Nr, q.OhneAntwort); } } }
            Console.WriteLine($"  Saat {saat}: " + string.Join(", ", arten.Where(a => a.Key.Contains("mit") || a.Key.Contains("tour") || a.Key.Contains("einladung")).Select(a => $"{a.Key} {a.Value}")));
        }
        Console.WriteLine($"  in drei Jahren {fragen} Anfragen von Freunden im Team, {mit} mal war er dabei, {selbst} mal durfte er selbst jemanden vorschlagen"); Ist.Wahr(fragen > 0 && mit > 0, "es kommen Einladungen, und wer Ja sagt, ist dabei");
    }
}
