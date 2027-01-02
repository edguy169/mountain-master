using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Tests.Karriere.Beziehungen;
using MountainMaster.Tests.Karriere.Fix11;
using static MountainMaster.Tests.Karriere.Ereignisse.ZuhauseTests;

namespace MountainMaster.Tests.Karriere.Ereignisse;

/// <summary>Was der Spieler bei Geld, Arbeit und Ruhm erlebt, jede Antwort mit ihrer Wirkung (WM7.3).</summary>
public static class GeldRuhmTests
{
    private const string Nanga = "OBJ_HIMALAYA_OUTSIDE_NEPAL_WESTERN_HIMALAYA_NANGA_PARBAT";
    /// <summary>Die ruhige Welt mit echtem Ruhm: der Spieler, seine Partnerin und ein enger Freund.</summary>
    private static (Karrierewelt K, int Ich, int Freund, object R) MitRuhm()
    {
        var k = Weltprobe.Neu(240, 3, Themenwahl.Nur("beziehungen", "leute", "geld", "ruhm").Statt("planung", () => new Beziehungsprobe.Ruhig()).Statt("fern", () => new Beziehungsprobe.Heil()).Statt("seiten", () => new Beziehungsprobe.Fragend()), true); int ich = k.Spieler, f = k.Fremde(1)[0]; k.Allein(ich, f); k.Mit(f); k.Weiter(1); Ohne(k); BekannteTests.Befreunde(k, ich, f, 75, 80); return (k, ich, f, k.Ruhm);
    }
    private static void Ohne(Karrierewelt k) { foreach (var q in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(q.Nr, q.OhneAntwort); }
    private static object Name(object r, int wer) => Innen.Rufe(r, "Aktuell", wer)!;
    private static object Geldstand(Karrierewelt k, int wer) { var a = Innen.Feld<object>(k.Geld, "_geld"); return a.GetType().GetMethod("Finde")!.Invoke(a, new object[] { wer })!; }
    private static bool Zeitung(Karrierewelt k, string text) => Innen.Feld<System.Collections.IEnumerable>(k.Ruhm, "_ereignisse").Cast<object>().Any(e => Innen.Feld<TextRef>(e, "Text").Schluessel == "karriere_ruhm." + text);

    // ---- Beruf (P228, P270, P271, P300) ----

    [Pruefung]
    public static void Stelle_Arbeit_und_Geldsorgen()
    {
        foreach (int w in new[] { 0, 1 }) { var (k, ich, _, _) = FamilieFundeTests.Welt(); ((Geldthema)k.Geld).BeginneMit(ich, "GENERAL_WORKER", 9000); k.Sag("geld/stelle", w, 0, 0, "stelle_nehmen,stelle_lassen|" + Berufe.Profi); Ist.Gleich(w == 0, k.Geld.Beruf(ich) == Berufe.Profi, "nimmt sie"); Ist.Gleich(w == 1, Innen.Feld<ICollection<string>>(k.Geld, "_ratNein").Contains(Berufe.Profi), "ein Nein gilt, bis sich etwas ändert"); }
        foreach (int w in new[] { 0, 1 }) { var (k, ich, _, _) = FamilieFundeTests.Welt(); ((Geldthema)k.Geld).BeginneMit(ich, Berufe.Profi, 100); k.Sag("geld/arbeit", w, 0, 0, "arbeit_suchen,weitermachen|"); if (w == 0) { var q = k.Offen("geld/arbeit_was"); Ist.Wahr(q is not null && q.Antworten.Count >= 2, "wer sucht, sieht, was es gibt"); k.Fragen.Beantworte(q!.Nr, 0); } Ist.Gleich(w == 1, k.Geld.Beruf(ich) == Berufe.Profi, "wer weitermacht, bleibt Profi"); }
        { var (k, ich, _, _) = FamilieFundeTests.Welt(); ((Geldthema)k.Geld).BeginneMit(ich, "GENERAL_WORKER", 900); k.Sag("geld/geldsorgen", 1, 0, 0, "grosse_tour,sparsam_leben|"); k.Bis("nie", 32); Ist.Gleich(Lebensart.Sparsam, k.Geld.Haushalt(ich).Lebensart, "ab dem nächsten Monat sparsam"); }
    }

    [Pruefung]
    public static void Nach_der_Schule_und_nach_der_Lehre()       // P300
    {
        foreach (var (w, art, erster) in new[] { (0, "studium_was", Berufe.Lehrer), (1, "lehre_was", Berufe.Handwerk), (2, "arbeit_was", "") })
        {
            var (k, ich, _, _) = FamilieFundeTests.Welt(); k.Bestand[ich].Kletterer.Geburtstag = k.Heute.AddYears(-18).AddDays(-20); ((Geldthema)k.Geld).BeginneMit(ich, Berufe.Student, 300); Innen.Feld<SortedSet<string>>(Geldstand(k, ich), "Gelernt").Clear(); k.Sag("geld/nach_der_schule", w, 0, 0, "studium,lehre,arbeiten|"); var f = k.Offen("geld/" + art); Ist.Wahr(f is not null && f.Antworten.Count >= 2, "was genau: " + art); if (erster.Length > 0) Ist.Wahr(f!.Angabe.StartsWith("beruf_" + erster.ToLowerInvariant()), "zuerst " + erster); k.Fragen.Beantworte(f!.Nr, f.Antworten.Count - 1);
            Ist.Gleich(w == 0 ? Berufe.Student : w == 1 ? Berufe.Lehre : k.Geld.Beruf(ich), k.Geld.Beruf(ich), "was er jetzt ist"); if (w == 2) Ist.Wahr(k.Geld.Beruf(ich) is not (Berufe.Student or Berufe.Lehre), "er arbeitet");
        }
        foreach (int w in new[] { 0, 1 }) { var (k, ich, _, _) = FamilieFundeTests.Welt(); ((Geldthema)k.Geld).BeginneMit(ich, Berufe.Student, 300); k.Sag("geld/ausgelernt", w, 0, 0, "im_beruf,etwas_anderes|TEACHER"); Ist.Gleich(w == 0, k.Geld.Beruf(ich) == Berufe.Lehrer, "arbeitet im Beruf"); Ist.Gleich(w == 1, k.Offen("geld/arbeit_was") is not null, "oder sucht etwas anderes"); }
    }

    // ---- Geld für die Tour (P138, P251, P252) ----

    [Pruefung]
    public static void Die_Bank_sagt_Ja_oder_warum_nicht()
    {
        { var (k, ich, _, _) = FamilieFundeTests.Welt(); ((Geldthema)k.Geld).BeginneMit(ich, "ENGINEER", 9000); k.Geld.Bekomme(ich, 6000, Einnahme.Lohn); k.Verteiler.Schritt(() => k.Geld.FragtBank(500, 5)); var f = k.Offen("geld/bank"); Ist.Wahr(f is not null && int.Parse(f.Text.Werte["rate"]) > 0, "der Vertrag liegt da: " + string.Join(" ", k.Geld.Kreditrahmen(ich)) + k.Beziehungen.Tagebuch.LastOrDefault()?.Text.Schluessel); int konto = k.Geld.Konto(ich); k.Antworte("geld/bank", "nicht_unterschreiben"); Ist.Gleich(konto, k.Geld.Konto(ich), "ohne Unterschrift kein Geld"); k.Verteiler.Schritt(() => k.Geld.FragtBank(500, 5)); k.Antworte("geld/bank", "unterschreiben"); Ist.Gleich(500, k.Geld.Konto(ich) - konto, "mit Unterschrift schon"); k.Verteiler.Schritt(() => k.Geld.FragtBank(9999999, 5)); Ist.Wahr(k.Offen("geld/bank") is null && Steht(k, "er_bank_nein_lohn"), "zu viel für den Lohn"); }
        { var (k, ich, _, _) = FamilieFundeTests.Welt(); k.Bestand[ich].Kletterer.Geburtstag = k.Heute.AddYears(-17); k.Verteiler.Schritt(() => k.Geld.FragtBank(500, 5)); Ist.Wahr(Steht(k, "er_bank_nein_jung"), "zu jung"); }
    }

    [Pruefung]
    public static void Geld_fehlt_und_die_Stiftung_antwortet()
    {
        for (int w = 0; w < 3; w++) { var (k, ich, _, mann) = Zweisam(); ((Geldthema)k.Geld).BeginneMit(ich, "ENGINEER", 9000); var f = Plane(k, ich, new[] { ich, mann }, ab: 60); Ohne(k); k.Verteiler.Melde(new GeldFehlt(ich, f, 700)); var q = k.Offen("geld/geld_fehlt")!; Ist.Wahr(q.Text.Werte["betrag"] == "700" && q.Text.Werte["ziel"] == "Nanga Parbat", "wie viel und wofür"); k.Fragen.Beantworte(q.Nr, w); Ist.Gleich(w == 0, k.Offen("geld/bank") is not null || Steht(k, "er_bank_nein_lohn") || Steht(k, "er_bank_nein_garnichts"), "die Bank gefragt"); Ist.Gleich(w == 2, !f.Leute.Contains(ich) || f.Stand != Fahrtstand.Geplant, "abgesagt"); }
        { var (k, ich, _, mann) = Zweisam(); var f = Plane(k, ich, new[] { ich, mann }, ab: 60); string wer = k.Geld.AlleGeber(1963).First(g => g.Art == Geberart.Stiftung).Kennung; k.Verteiler.Melde(new StiftungEntschieden(f.Nr, wer, 900, Stiftungsnein.Keins)); k.Verteiler.Melde(new StiftungEntschieden(f.Nr, wer, 0, Stiftungsnein.ZuWeitWeg)); Ist.Wahr(Steht(k, "er_stiftung_ja") && Steht(k, "er_stiftung_nein_zuweitweg"), "Ja mit Betrag und Nein mit Grund"); Ist.Gleich("900", k.Beziehungen.Tagebuch.First(z => z.Text.Schluessel.EndsWith("er_stiftung_ja")).Text.Werte["betrag"], "wie viel"); }
    }

    [Pruefung]
    public static void Auftritte_und_Schreiben_stehen_im_Kalender()       // P143, P254
    {
        foreach (int w in new[] { 0, 1 }) { var (k, ich, _, _) = MitRuhm(); ((Geldthema)k.Geld).BeginneMit(ich, "ENGINEER", 9000); k.Sag("geld/auftritt", w, 0, 4, "hingehen,sausen_lassen|"); int tage = Enumerable.Range(1, 121).Count(i => k.Kalender.Am(k.Heute.AddDays(i)).Erste.Was == "firma"); Ist.Gleich(w == 0 ? 4 : 0, tage, "Tage für die Firma"); Ist.Wahr(Enumerable.Range(1, 121).All(i => k.Kalender.Am(k.Heute.AddDays(i)).Erste.Was != "firma" || !k.Geld.Arbeitet(ich, k.Heute.AddDays(i))), "nur an freien Tagen"); }
        { var (k, ich, _, _) = MitRuhm(); k.Sag("geld/buch_knapp", 0, 0, 0, "mehr_schreiben,nicht_schreiben|"); Ist.Wahr(Steht(k, "er_schreibt_mehr") && k.Kalender.Woche.Count(t => t.Erste.Was == "schreiben" || t.Zweite?.Was == "schreiben") == 6, "sechs Tage in der Woche"); }
        // Im April geht es um die Hälfte der Tage, im September um alle, die noch fehlen
        foreach (bool letzter in new[] { false, true })
        {
            var (k, ich, _, _) = MitRuhm(); var alle = Innen.Feld<System.Collections.IDictionary>(k.Geld, "_vertraege"); var typ = alle.GetType().GetGenericArguments()[1]; var v = Activator.CreateInstance(typ, true)!; foreach (var (n, x) in new (string, object)[] { ("Nr", 900), ("Wer", ich), ("Geber", "firma_04"), ("Von", k.Heute) }) Innen.Setze(v, n, x); alle.Add(900, v);
            var von = Innen.Feld<System.Collections.IDictionary>(k.Geld, "_vertragVon"); var liste = (System.Collections.IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(typ))!; liste.Add(v); von[ich] = liste; Innen.Tue(k, k.Geld, "StehtAuftrittAn", letzter); var t = k.Offen("geld/auftritt")!.Text.Werte; Ist.Wahr(t["fehlt"] == "10" && t["tage"] == (letzter ? "10" : "5"), $"letzter {letzter}: {t["tage"]} von {t["fehlt"]}");
        }
        // Neue Berge tragen Striche im Namen, die Post kommt trotzdem an
        foreach (bool buch in new[] { true, false }) { var (k, ich, _, _) = FamilieFundeTests.Welt(); string berg = k.Regeln.Berge.Alle.First(b => b.Id.StartsWith("NEU|")).Id; Innen.Tue(k, k.Geld, "Merke", k.Heute.AddDays(1), "geld/post", ich, 0L, berg + "|" + (buch ? "" : "nord")); k.Bis("nie", 2); Ist.Gleich(k.Regeln.Berge[berg].Name, k.Beziehungen.Tagebuch.FirstOrDefault(z => z.Text.Schluessel == "karriere_geld." + (buch ? "buch_berg_da" : "bild_da"))?.Text.Werte["ziel"], "der richtige Berg"); }
        // Was sich still ändert, steht im Tagebuch
        { var (k, ich, _, mann) = FamilieFundeTests.Welt(); foreach (var (m, t) in new (Meldung, string)[] { (new GeldAus(ich), "er_geld_aus"), (new PaketDa(ich, "X"), "er_paket_da"), (new WohnungGewechselt(ich, Wohnung.Gross, Wohnung.Klein, false, true), "er_wohnung_weg"), (new Umgezogen(ich, "München", "Turin"), "er_umgezogen"), (new PostVomBerg(ich, Nanga, "nord", 0), "bild_da"), (new PostVomBerg(ich, Nanga, "nord", mann), "bild_von"), (new PostVomBerg(ich, Nanga, "", 0), "buch_berg_da") }) { k.Verteiler.Melde(m); Ist.Wahr(Steht(k, t), t); } int n = k.Beziehungen.Tagebuch.Count; k.Verteiler.Melde(new GeldAus(mann)); Ist.Gleich(n, k.Beziehungen.Tagebuch.Count, "das Geld der anderen geht ihn nichts an"); }
    }

    // ---- Ruhm und Karriereende ----

    [Pruefung]
    public static void Ein_Freund_tritt_kuerzer_und_kommt_zurueck()       // P289, P296
    {
        foreach (var (w, traut) in new[] { ("verstehen", 75), ("ueberreden", 75), ("ueberreden", 40), ("aufziehen", 75) })
        {
            var (k, ich, f, r) = MitRuhm(); BekannteTests.Befreunde(k, ich, f, traut, 80); Innen.Setze(Name(r, f), "Ruhiger", true); double mag = Mag(k, f, ich); var l = new[] { "verstehen", "ueberreden", "aufziehen" }; k.Sag("ruhm/ruhiger", Array.IndexOf(l, w), f, 0, string.Join(',', l) + "|"); Ist.Gleich(!(w == "ueberreden" && traut == 75), Innen.Feld<bool>(Name(r, f), "Ruhiger"), $"{w}, Vertrauen {traut}"); Ist.Gleich(w == "verstehen" ? 1 : w == "aufziehen" ? -1 : 0, Math.Sign(Mag(k, f, ich) - mag), "wie er es aufnimmt");
        }
        foreach (var (w, traut, da) in new[] { ("zureden", 75, true), ("abraten", 75, false), ("abraten", 40, true), ("mitkommen_wollen", 75, true) })
        {
            var (k, ich, f, r) = MitRuhm(); BekannteTests.Befreunde(k, ich, f, traut, 80); Innen.Tue(k, r, "Wechsle", f, Karrierestand.Halbrente); Innen.Tue(k, r, "WillZurueck", f, Nanga); Ist.Gleich(Karrierestand.Halbrente, k.Ruhm.Stand(f), "er fragt erst"); Ist.Gleich("Nanga Parbat", k.Offen("ruhm/comeback")!.Text.Werte["ziel"], "wegen welchem Berg"); k.Antworte("ruhm/comeback", w); Ist.Gleich(da, k.Ruhm.Stand(f) == Karrierestand.Aktiv, $"{w}, Vertrauen {traut}"); Ist.Gleich(w == "mitkommen_wollen", Steht(k, "nimmt_dich_mit"), "er nimmt ihn mit");
        }
        { var (k, ich, f, r) = MitRuhm(); int fremd = k.Fremde(4).First(x => x != f && x != ich); Innen.Tue(k, r, "Wechsle", fremd, Karrierestand.Halbrente); Innen.Tue(k, r, "WillZurueck", fremd, Nanga); Ist.Wahr(k.Ruhm.Stand(fremd) == Karrierestand.Aktiv && k.Offen("ruhm/comeback") is null, "ein Fremder fragt niemanden"); }
    }

    [Pruefung]
    public static void Warum_jemand_kuerzertritt_steht_in_der_Zeitung()       // P269, P289
    {
        foreach (string grund in new[] { "kind", "toter", "schaden", "alter" }) { var (k, _, f, r) = MitRuhm(); k.Mit(f, "NERVOUS", "CAUTIOUS"); k.Geld.Bekomme(f, 50000, Einnahme.Sonstiges); Innen.Setze(Name(r, f), "ToteFreunde", 9); Innen.Feld<System.Collections.IDictionary>(r, "_zuege").Clear(); k.Bestand[f].Kletterer.Geburtstag = k.Heute.AddYears(-58); Innen.Feld<IDictionary<int, string>>(r, "_warum")[f] = grund; Innen.Tue(k, r, "Wechsle", f, Karrierestand.Halbrente); Ist.Wahr(Zeitung(k, "news_halbrente_" + grund), "news_halbrente_" + grund); }
    }

    [Pruefung]
    public static void Lesungen_halten_oder_ausfallen_lassen()       // P254
    {
        foreach (int w in new[] { 0, 1 })
        {
            var (k, ich, _, r) = MitRuhm(); var l = Innen.Feld<System.Collections.IList>(r, "_lesungen"); var x = Activator.CreateInstance(l.GetType().GetGenericArguments()[0], true)!; foreach (var (n, v) in new (string, object)[] { ("Wer", ich), ("Fahrt", 7), ("Soll", 3), ("Gemacht", 1.0), ("Bis", k.Heute.AddMonths(1)) }) Innen.Setze(x, n, v); l.Add(x);
            var touren = Innen.Feld<System.Collections.IList>(r, "_touren"); touren.Add(new Toureintrag(k.Heute, Nanga, "", ich, new[] { ich }, Array.Empty<int>(), Array.Empty<int>(), Tourausgang.Oben, 0, false, false, false, false, false, 8000, 0, 100)); Innen.Feld<System.Collections.IDictionary>(r, "_stoff")[7] = touren.Count - 1; Innen.Tue(k, r, "LesungStehtAn", 7, false); Ist.Gleich("2", k.Offen("ruhm/lesung")!.Text.Werte["zahl"], "zwei fehlen noch"); k.Antworte("ruhm/lesung", w == 0 ? "lesung_halten" : "lesung_ausfallen");
            Ist.Gleich(w == 0 ? 2 : 0, Enumerable.Range(1, 40).Count(i => k.Kalender.Am(k.Heute.AddDays(i)).Erste.Was == "lesung"), "Tage im Kalender"); Ist.Gleich(w == 0 ? 1 : 0, k.Ruhm.Lesungen(ich).Count, "ausgefallen ist ausgefallen");
        }
    }

    [Pruefung]
    public static void Hall_of_Fame_Rechte_und_Beerdigung()       // P292, P294, P299
    {
        foreach (int w in new[] { 0, 1 }) { var (k, ich, _, r) = MitRuhm(); Innen.Setze(Name(r, ich), "Ruhm", 2000.0); k.Leute.Belastet(ich, 20); double v = k.Leute.Verfassung(ich); int konto = k.Geld.Konto(ich); k.Sag("ruhm/hall_of_fame", w, 0, 0, "freuen,interview_geben|"); Ist.Gleich(w == 0, k.Leute.Verfassung(ich) > v, "freuen tut gut"); Ist.Gleich(w == 1, k.Geld.Konto(ich) > konto, "ein Interview bringt Geld"); }
        foreach (int w in new[] { 0, 1 }) { var (k, ich, f, r) = MitRuhm(); double m = Mag(k, f, ich); Innen.Tue(k, r, "InDieHalle", f); k.Fragen.Beantworte(k.Offen("ruhm/gratulieren")!.Nr, w); Ist.Gleich(w == 0, Mag(k, f, ich) > m, "gratulieren freut ihn"); }
        foreach (int w in new[] { 0, 1 }) { var (k, ich, f, r) = MitRuhm(); k.Geld.Bekomme(ich, 9000, Einnahme.Sonstiges); var t = Plane(k, ich, new[] { ich, f }, Beziehungsprobe.Eiger, 30, 4, Fahrtart.Tour); Ohne(k); int a = k.Geld.Konto(ich), b = k.Geld.Konto(f); k.Verteiler.Melde(new GegenRechteVeroeffentlicht(f, ich, t.Nr, 300)); Ist.Wahr(Zeitung(k, "news_gegen_rechte"), "es steht in der Zeitung"); k.Fragen.Beantworte(k.Offen("ruhm/rechte_geld")!.Nr, w); Ist.Gleich(w == 0 ? 0 : 300, a - k.Geld.Konto(ich), "lassen heißt zurückgeben"); k.Verteiler.Melde(new GegenRechteVeroeffentlicht(f, ich, t.Nr, 100)); Ist.Wahr(k.Offen("ruhm/rechte_geld") is null, "gefragt wird einmal"); Ist.Gleich(w == 0 ? 0 : 400, a - k.Geld.Konto(ich), "danach gilt dasselbe"); }
        // Beerdigung: hingehen, schreiben, nichts tun
        var danach = new List<double>(); for (int w = 0; w < 3; w++) { var (k, ich, f, r) = MitRuhm(); int trauert = k.Fremde(4).First(x => x != f && x != ich); foreach (int x in new[] { ich, f }) { k.Beide(x, trauert, 60, 60); } double vor = Mag(k, trauert, ich); k.Leute.Stirbt(f, Todesart.Alter); for (int i = 0; i < 5 && k.Offen("ruhm/beerdigung") is null; i++) k.Weiter(1); Ist.Gleich(3, k.Offen("ruhm/beerdigung")?.Antworten.Count ?? 0, "noch rechtzeitig"); vor = Mag(k, trauert, ich); k.Fragen.Beantworte(k.Offen("ruhm/beerdigung")!.Nr, w); danach.Add(Mag(k, trauert, ich) - vor); } Ist.Wahr(danach[0] > danach[1] && danach[1] > danach[2] && danach[2] == 0, "bei den Freunden des Toten: " + string.Join(", ", danach));
    }

    [Pruefung]
    public static void Was_neu_in_der_Zeitung_steht()       // P196, P280, P285, P299
    {
        var (k, ich, f, r) = MitRuhm(); int frau = k.Fremde(1, x => x.Frau)[0]; k.Verteiler.Melde(new Zusammengekommen(Math.Min(f, frau), Math.Max(f, frau))); k.Verteiler.Melde(new Zusammengekommen(Math.Max(f, frau), Math.Min(f, frau))); Ist.Wahr(Zeitung(k, "news_paar"), "ein Paar"); Ist.Gleich(1, Innen.Feld<System.Collections.IEnumerable>(r, "_ereignisse").Cast<object>().Count(e => Innen.Feld<TextRef>(e, "Text").Schluessel.EndsWith("news_paar")), "nur einmal"); k.Verteiler.Melde(new Getrennt(Math.Min(f, frau), Math.Max(f, frau))); Ist.Wahr(Zeitung(k, "news_trennung"), "und getrennt");
        k.Leute.Stirbt(ich, Todesart.Alter); Ist.Wahr(k.Beziehungen.Tagebuch.Any(z => z.Text.Schluessel == "karriere_ruhm.eigener_tod_alter" && z.Text.Werte["alter"] == k.Bestand.Alter(ich).ToString()), "der eigene Tod mit Alter");
    }
}
