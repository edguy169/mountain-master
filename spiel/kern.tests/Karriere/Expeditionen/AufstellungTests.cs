using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Tests.Karriere.Fix11;

namespace MountainMaster.Tests.Karriere.Expeditionen;

/// <summary>Stil, Größe, Hochträger, Flaschen und Kosten (P241 bis P243, P163, P164, P149).</summary>
public static class AufstellungTests
{
    internal const string Everest = "OBJ_HIMALAYA_EVEREST_REGION_MOUNT_EVEREST";
    internal static readonly DateOnly Fruehjahr = new(1964, 3, 10);

    [Pruefung]
    public static void So_viele_Leute_wie_in_der_Vorlage()
    {
        var k = Weltprobe.Neu(60, 1); int l = k.Bestand.Lebende.First(p => p.Art == Personenart.Kletterer).Nummer; var x = k.Bestand[l].Kletterer; string everest = k.Regeln.Berge.Alle.First(b => b.Name == "Mount Everest").Id;
        var b = k.Expeditionen.Stelle(Expeditionsart.Belagerung, l, everest, Fruehjahr)!; Ist.Wahr(b.Kletterer is 10 or 12 or 14 && b.Gebraucht == 8 && b.HochtraegerZahl == 20 && b.Posten == 3, $"Belagerung {b.Kletterer} Kletterer, {b.HochtraegerZahl} Hochträger, {b.Posten} unten");
        var u = k.Expeditionen.Stelle(Expeditionsart.Unterstuetzt, l, everest, Fruehjahr)!; Ist.Wahr(u.Kletterer == 4 && u.HochtraegerZahl == 12, $"unterstützt {u.Kletterer} und {u.HochtraegerZahl}"); Ist.Gleich(8, k.Expeditionen.Stelle(Expeditionsart.Unterstuetzt, l, everest, Fruehjahr, 8)!.HochtraegerZahl, "zu acht nur 8"); Ist.Gleich(6, k.Expeditionen.Stelle(Expeditionsart.Selbststaendig, l, everest, Fruehjahr)!.Kletterer, "selbstständig 6");
        string sieben = k.Regeln.Berge.Alle.First(z => z.Hoehe is >= 7000 and < 7900 && z.Id.StartsWith("OBJ_HIMALAYA_", StringComparison.Ordinal)).Id; Ist.Gleich(2, k.Expeditionen.Stelle(Expeditionsart.Unterstuetzt, l, sieben, Fruehjahr)!.HochtraegerZahl, "7.000er zu viert nur 2"); Ist.Wahr(k.Expeditionen.Stelle(Expeditionsart.Unterstuetzt, l, k.Regeln.Berge.Alle.First(z => z.Name == "Denali").Id, Fruehjahr) is null, "in Alaska gibt es keine Hochträger");
        Ist.Wahr(b.Flaschen == 42 && k.Expeditionen.Stelle(Expeditionsart.Alpinstil, l, everest, Fruehjahr)!.Flaschen == 0, $"{b.Flaschen} Flaschen");
    }

    [Pruefung]
    public static void Die_Belagerung_am_Everest_kostet_so_viel_wie_im_Konzept()
    {
        var k = Weltprobe.Neu(60, 1); var wer = k.Bestand.Lebende.First(p => p.Art == Personenart.Kletterer).Kletterer; (wer.Land, wer.Heimat) = ("GERMAN", "München"); string everest = k.Regeln.Berge.Alle.First(b => b.Name == "Mount Everest").Id; var plan = k.Expeditionen.Stelle(Expeditionsart.Belagerung, wer.Nummer, everest, Fruehjahr, 12)!; var ohne = plan with { Posten = 0 }; var c = k.Geld.Kosten(wer.Nummer, everest, Fahrtart.Expedition, 12, Fruehjahr, 70, ohne); int reise = 12 * k.Zeit.Reise(wer.Nummer, everest, Fruehjahr).Kosten;
        Console.WriteLine("  " + string.Join(", ", c.Posten.Select(p => p.Was + " " + p.Betrag)) + $", Reise der zwölf {reise}, zusammen {c.Summe + reise} M"); /* 127.000 M ab Europa, davon rund 40.000 M Flüge für die zwölf */ Ist.Wahr(c.Summe is > 75000 and < 98000, "rund 87.000 M ohne die Flüge"); int mit = k.Geld.Kosten(wer.Nummer, everest, Fahrtart.Expedition, 12, Fruehjahr, 70, plan).Summe - c.Summe; Console.WriteLine($"  drei im Basislager {mit} M"); Ist.Wahr(mit is > 2500 and < 16000, "rund 11.000 M für die drei unten");
    }

    [Pruefung]
    public static void Vier_Jahre_Welt_mit_verschiedenen_Arten()
    {
        var k = Weltprobe.Neu(500, 5); var arten = new SortedDictionary<Expeditionsart, int>(); int geplatzt = 0, los = 0, pro = 0, frei = 0, gipfel = 0; var kopf = new List<double>(); k.Verteiler.Hoere<Ausgemacht>("pruefung", m => { if (m.Was.Geld == Beitragsart.Pro) pro++; if (m.Was.Geld == Beitragsart.Eingeladen) frei++; });
        k.Verteiler.Hoere<FahrtBeginnt>("pruefung", m => { if (m.Fahrt.Art == Fahrtart.Expedition && k.Leute.Startexpedition(m.Fahrt.Nr) is null) { los++; var p = k.Expeditionen.Von(m.Fahrt.Nr)!; arten[p.Art] = arten.GetValueOrDefault(p.Art) + 1; kopf.Add(k.Geld.Kosten(m.Fahrt.Leiter, m.Fahrt.Ziel, m.Fahrt.Art, m.Fahrt.Leute.Count, m.Fahrt.Abreise, 40, p).Summe / (double)m.Fahrt.Leute.Count); gipfel += m.Fahrt.Leute.Count(w => k.Expeditionen.Abgemacht(m.Fahrt.Nr, w)?.Hoehe == Hoehengrenze.Gipfelteam); } }); k.Verteiler.Hoere<FahrtGeplatzt>("pruefung", m => { if (m.Fahrt.Art == Fahrtart.Expedition) { geplatzt++; } });
        Weltprobe.Laufe(k, new DateOnly(1967, 1, 1)); Console.WriteLine($"  {los} Expeditionen, {geplatzt} geplatzt, " + string.Join(", ", arten.Select(a => a.Key + " " + a.Value)) + $", je Kopf im Schnitt {(kopf.Count == 0 ? 0 : kopf.Average()):0} M, Pro {pro}, umsonst {frei}, feste Plätze {gipfel}"); Ist.Wahr(los > 5 && arten.Count >= 2, "es gibt Expeditionen in mehreren Arten"); Ist.Wahr(k.Bestand.Lebende.Any(p => k.Expeditionen.Eingelagertes(p.Nummer).Count > 0) || los < 20, "jemand hat etwas eingelagert");
    }
}
