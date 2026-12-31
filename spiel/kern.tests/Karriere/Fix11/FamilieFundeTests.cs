using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere.Beziehungen;

namespace MountainMaster.Tests.Karriere.Fix11;

/// <summary>Was RED 4 bei Familie, Partner und Tricks gefunden hat.</summary>
public static class FamilieFundeTests
{
    /// <summary>Ein Mann oder eine Frau als Spieler, dazu eine Kletterin und ein Kletterer von anderswo, alle erwachsen und allein.</summary>
    internal static (Karrierewelt K, int Ich, int Frau, int Mann) Welt(bool spielerin = false, long saat = 3)
    {
        var (k, _) = Beziehungsprobe.Welt(240, saat, true, true); int ich = k.Spieler; k.Bestand[ich].Kletterer.Frau = spielerin; int frau = k.Fremde(1, x => x.Frau && x.Alter(k.Heute) is > 21 and < 38)[0], mann = k.Fremde(1, x => !x.Frau && x.Alter(k.Heute) is > 21 and < 38)[0]; k.Mit(ich, "EASYGOING"); k.Mit(frau, "EASYGOING"); k.Mit(mann, "EASYGOING"); k.Allein(ich, frau, mann); k.Geld.Bekomme(ich, 200000, Einnahme.Sonstiges); return (k, ich, frau, mann);
    }

    [Pruefung]
    public static void Auch_ein_Vater_kann_sein_Kind_mitnehmen()       // C-F5
    {
        var (k, ich, frau, _) = Welt(); k.Paar(ich, frau); k.Kind(frau); Ist.Wahr(k.Leute.Kind(ich, 1) is { Alter: 0 }, "sein Kind ist da"); Ist.Wahr(k.Leute.Kind(frau, 1) is null, "und nur einmal"); int gross = 0; var neue = new List<KindKlettert>(); k.Verteiler.Hoere<KindKlettert>("pruefung", neue.Add);
        Ist.Gleich(1, k.Vormerkliste.Fuer(frau).Count(v => v.Art == "leute/kind") + k.Vormerkliste.Fuer(ich).Count(v => v.Art == "leute/kind"), "mit 18 zählt es einmal"); string s = k.Teil(); k = k.Geladen(true); Ist.Gleich(s, k.Teil(), "gespeichert"); Ist.Wahr(k.Leute.Kind(ich, 1) is not null, "auch nach dem Laden");
        // Mit 18 gehört es ihm und ihr. Das Kind ist so abenteuerlustig und so oft dabei gewesen, dass es bestimmt klettert
        var kind = Innen.Feld<System.Collections.IList>(k.Leute, "_kinder").Cast<object>().Single(x => Innen.Feld<int>(x, "Eltern") == ich); foreach (var (n, x) in new (string, object)[] { ("Stufen", 5), ("Weitere", 20), ("Talent", Talentstufe.Gut), ("Eigenschaften", new List<byte> { k.Kern.Eigenschaften.Finde("ADVENTUROUS")!.Nr }) }) Innen.Setze(kind, n, x); Innen.Setze(kind, "Geboren", k.Heute.AddYears(-18).DayNumber);
        neue.Clear(); k.Verteiler.Hoere<KindKlettert>("pruefung", neue.Add); for (int i = 0; i < 1 && gross == 0; i++) { Innen.Tue(k, k.Leute, "Wird18", frau, 1, ich); gross = neue.Count; } Ist.Gleich(1, neue.Count, "es klettert"); Ist.Gleich(ich, neue[0].Elternteil, "gemeldet beim Spieler"); Ist.Gleich(k.Bestand[ich].Kletterer.Nachname, k.Bestand[neue[0].Wer].Kletterer.Nachname, "sein Name"); Ist.Wahr(k.Beziehungen.WieStehen(neue[0].Wer, ich).Familie && k.Beziehungen.WieStehen(neue[0].Wer, frau).Familie, "verwandt mit beiden");
    }

    [Pruefung]
    public static void Ein_Kind_kommt_auch_wenn_der_Vater_stirbt_oder_sie_sich_trennen()       // C-F7
    {
        foreach (string was in new[] { "nichts", "tot", "getrennt" })
        {
            var (k, ich, _, mann) = Welt(true); k.Paar(ich, mann); k.Schwanger(ich, 100); if (was == "tot") k.Leute.Stirbt(mann, Todesart.Unfall); if (was == "getrennt") k.Trenne(mann); string s = k.Teil(); k = k.Geladen(true); Ist.Gleich(s, k.Teil(), "gespeichert"); k.Bis("nie", 110);
            Ist.Gleich(1, k.Beziehungen.KinderVon(ich).Count, was + ": das Kind ist da"); Ist.Gleich(1, k.Beziehungen.Kinder(ich), was + ": und bei der Mutter"); if (was == "getrennt") { Ist.Gleich(1, k.Beziehungen.KinderVon(mann).Count, "es ist auch seins"); Ist.Gleich(0, k.Beziehungen.Kinder(mann), "lebt aber nicht bei ihm"); Ist.Gleich(1, Innen.Feld<int>(Geld(k, mann), "UnterhaltKinder"), "er zahlt"); }
        }
    }
    internal static object Geld(Karrierewelt k, int wer) { var a = Innen.Feld<object>(k.Geld, "_geld"); return a.GetType().GetMethod("Finde")!.Invoke(a, new object[] { wer })!; }

    [Pruefung]
    public static void Kinder_mit_der_neuen_Partnerin_leben_bei_ihm()       // C-F9
    {
        var (k, ich, frau, _) = Welt(); int neue = k.Fremde(2, x => !x.Frau && x.Alter(k.Heute) is > 21 and < 38)[1]; k.Bestand[neue].Kletterer.Frau = true; k.Allein(neue); k.Paar(ich, frau); k.Kind(frau); k.Bis("nie", 400); k.Trenne(frau); Ist.Gleich(0, k.Beziehungen.Kinder(ich), "das erste lebt bei der Mutter"); Ist.Gleich(1, k.Beziehungen.Kinder(frau), "bei ihr"); k.Paar(ich, neue); k.Kind(neue);
        Ist.Gleich(2, k.Beziehungen.KinderVon(ich).Count, "zwei Kinder"); Ist.Gleich(1, k.Beziehungen.Kinder(ich), "eins lebt bei ihm"); Ist.Gleich(1, Innen.Feld<int>(Geld(k, ich), "UnterhaltKinder"), "gezahlt wird nur für das andere"); string s = k.Teil(); k = k.Geladen(true); Ist.Gleich(s, k.Teil(), "gespeichert"); Ist.Gleich(1, k.Beziehungen.Kinder(ich), "auch nach dem Laden"); k.Trenne(neue); Ist.Gleich(0, k.Beziehungen.Kinder(ich), "jetzt ist auch das zweite weg"); Ist.Gleich(2, Innen.Feld<int>(Geld(k, ich), "UnterhaltKinder"), "und er zahlt für beide");
    }

    [Pruefung]
    public static void Niemand_hat_Kinder_aus_der_eigenen_Kindheit()       // C-F15
    {
        foreach (long saat in new[] { 2, 4 })
        {
            var (k, _) = Beziehungsprobe.Welt(240, saat); int nr(string n) => k.Bestand.Lebende.First(p => p.Name == n).Nummer; int m = nr("Michel Vaudrin"), y = nr("Yvette Vaudrin");
            void Sieh(string wann) { foreach (var p in k.Bestand.Lebende) foreach (var kind in k.Beziehungen.KinderVon(p.Nummer)) Ist.Wahr(kind >= p.Kletterer.Geburtstag.AddYears(18), $"{wann}: {p.Name}, geboren {p.Kletterer.Geburtstag}, hat ein Kind vom {kind}"); }
            Sieh($"Saat {saat}, 1963"); var l = k.Fremde(1, x => !x.Frau && x.Alter(k.Heute) > 45)[0]; k.Allein(l); var leben = k.Leben(l); Innen.Setze(leben, "Stand", Familienstand.Verheiratet); Innen.Setze(leben, "PartnerFrau", true); foreach (int alter in new[] { 19, 25, 30 }) Innen.Feld<List<int>>(leben, "Kinder").Add(k.Bestand[l].Kletterer.Geburtstag.AddYears(alter).DayNumber);
            // Der Leiter bringt seine Frau mit ins Basislager. Sie kann bis zu zehn Jahre jünger sein
            for (int i = 0; i < 1500 && k.Beziehungen.PartnerNummer(l) == 0; i++) { var f = new Fahrtplan("pruefung", Fahrtart.Expedition, Beziehungsprobe.Everest, "", l, new[] { l }, k.Heute.AddDays(1), 30); var x = k.Fahrten.Plane(f).Fahrt!; Innen.Tue(k, k.Beziehungen, "BringtPartnerMit", x); k.Fahrten.SageAb(x, Platzgrund.Abgesagt); }
            Ist.Wahr(k.Beziehungen.PartnerNummer(l) != 0, "sie kommt mit"); Ist.Gleich(3, k.Beziehungen.KinderVon(l).Count, "seine Kinder bleiben seine"); Sieh("mitgebracht");
        }
    }

    [Pruefung]
    public static void Wer_spaeter_dazukommt_sagt_es_seinem_Partner()       // C-F8
    {
        var (k, ich, frau, mann) = Welt(); k.Paar(ich, frau); int andere = k.Fremde(3, x => !x.Frau).First(w => w != mann); k.Bestand.Wechsle(frau, Personenart.Angehoeriger); foreach (int w in new[] { mann, andere }) k.Geld.Bekomme(w, 200000, Einnahme.Sonstiges);
        var f = k.Fahrten.Plane(new Fahrtplan("pruefung", Fahrtart.Expedition, "OBJ_HIMALAYA_OUTSIDE_NEPAL_WESTERN_HIMALAYA_NANGA_PARBAT", "", mann, new[] { mann, andere }, k.Heute.AddDays(40), 40)).Fahrt!; Ist.Wahr(k.Fahrten.Dazu(f, ich), "er kommt dazu"); k.Weiter(1); Ist.Wahr(k.Offen("beziehungen/gefahr") is not null, "sie erfährt davon");
    }

    [Pruefung]
    public static void Wird_abgesagt_kommt_das_Geld_fuer_den_Partner_zurueck()       // C-F18
    {
        foreach (bool faehrt in new[] { false, true })
        {
            var (k, ich, frau, _) = Welt(); k.Paar(ich, frau); k.Bestand.Wechsle(frau, Personenart.Angehoeriger); for (int i = 0; i < 10; i++) k.Bestand[frau].Kletterer.Koennen[i] = 1; k.Mit(frau, "ADVENTUROUS", "NO_CLIMBING"); k.Weiter(1); var f = k.Fahrten.Plane(new Fahrtplan("pruefung", Fahrtart.Expedition, "OBJ_HIMALAYA_OUTSIDE_NEPAL_WESTERN_HIMALAYA_NANGA_PARBAT", "", ich, new[] { ich }, k.Heute.AddDays(40), 40)).Fahrt!; Innen.Tue(k, k.Beziehungen, "ErfaehrtPlan", f);
            int vor = k.Geld.Konto(ich); Innen.Tue(k, k.Beziehungen, "NimmtPartnerMit", f.Nr, "ins_basislager"); int bezahlt = vor - k.Geld.Konto(ich); Ist.Wahr(bezahlt > 100, $"sie kostet {bezahlt}"); string s = k.Teil(); k = k.Geladen(true); Ist.Gleich(s, k.Teil(), "gespeichert"); f = k.Fahrten.Finde(f.Nr)!;
            if (faehrt) { k.Bis("nie", 45); Ist.Wahr(f.Laeuft, "unterwegs"); Ist.Wahr(!k.Geld.Buchungen(ich).Any(b => b.Was == nameof(Einnahme.Zurueck)), "dann ist es ausgegeben"); continue; }
            vor = k.Geld.Konto(ich); int schon = k.Geld.Buchungen(ich).Where(b => b.Was == nameof(Einnahme.Zurueck)).Sum(b => b.Betrag); k.Fahrten.SageAb(f, Platzgrund.Abgesagt); Ist.Wahr(k.Geld.Buchungen(ich).Any(b => b.Was == nameof(Einnahme.Zurueck) && b.Betrag == bezahlt), $"{bezahlt} kommen zurück");
        }
    }

    [Pruefung]
    public static void Wieder_am_selben_Ort_leben_sie_wieder_zusammen()       // C-F13
    {
        var (k, ich, frau, _) = Welt(); k.Paar(ich, frau); string daheim = k.Bestand[ich].Kletterer.Heimat; k.Leute.ZiehtUm(frau, daheim); Innen.Setze(Innen.Feld<object>(k.Beziehungen, "Z"), "AlleinSeit", 0); k.Setze(frau, ich, 60, 45); k.Leute.ZiehtUm(ich, k.Bestand[ich].Kletterer.Land == "GERMAN" ? "Kiel" : k.Kern.Anlage.Namen.Orte(k.Bestand[ich].Kletterer.Land).First(o => o != daheim)); k.Bestand[frau].Kletterer.Heimat = daheim; Innen.Setze(Innen.Feld<object>(k.Beziehungen, "Z"), "AlleinSeit", k.Heute.DayNumber); Ist.Wahr(k.Beziehungen.Partner is { WohntMit: false }, "jeder wohnt für sich"); k.Leute.ZiehtUm(ich, daheim); Ist.Wahr(k.Beziehungen.Partner is { WohntMit: true }, "er ist zurück");
    }

    [Pruefung]
    public static void Der_Partner_fragt_selbst_ob_man_zusammenzieht()       // K-F16
    {
        var (k, er) = PrivatlebenTests.Verliebt("ADVENTUROUS"); int ich = k.Spieler; k.Setze(er, ich, 80, 85); var f = k.Bis("beziehungen/zusammenziehen", 260); Ist.Wahr(f is not null && f.Von == er, "nach einem halben Jahr fragt sie"); Ist.Wahr(!k.Kern.Texte.Hole(f!.Text).Contains('{') && f.Antworten.All(a => !k.Kern.Texte.Hole(a).Contains('.')), "mit Text"); k.Fragen.Beantworte(f.Nr, 0); Ist.Wahr(k.Beziehungen.HatPartner(ich), "ja heißt, sie wohnen zusammen"); k.Bis("nie", 5);
    }

    [Pruefung]
    public static void Wie_viele_Kinder_mitkommen_haengt_von_der_Tour_ab()       // K-F17
    {
        var (k, ich, _, _) = Welt(true); var alle = Innen.Feld<System.Collections.IList>(k.Leute, "_kinder"); for (int i = 1; i <= 3; i++) k.Verteiler.Melde(new KindGeboren(ich, i)); foreach (object x in alle) { Innen.Setze(x, "Geboren", k.Heute.AddYears(-13).DayNumber); Innen.Setze(x, "Eigenschaften", new List<byte> { k.Kern.Eigenschaften.Finde("ADVENTUROUS")!.Nr }); }
        int Mit(int stufen) { foreach (object x in alle) { Innen.Setze(x, "Stufen", stufen); Innen.Setze(x, "Weitere", 0); } int vor = alle.Cast<object>().Sum(x => Innen.Feld<int>(x, "Stufen")); for (int tag = 0; tag < 40 && alle.Cast<object>().Any(x => !k.Leute.Kind(ich, Innen.Feld<int>(x, "Nummer"))!.Will); tag += 10) k.Bis("nie", 10); Innen.Tue(k, k.Beziehungen, "MitDemKind", "1,2,3", 1.0); return alle.Cast<object>().Sum(x => Innen.Feld<int>(x, "Stufen")) - vor; }
        Ist.Gleich(3, Mit(0), "zum Wandern drei"); Ist.Gleich(3, Mit(1), "in den Klettergarten drei"); Ist.Gleich(2, Mit(2), "in die Wand zwei"); Ist.Gleich(2, Mit(3), "ins Eis zwei");
    }
}
