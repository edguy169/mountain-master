using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.Rettung;

/// <summary>RETTUNG Punkt 1, 3 und 7: Wer davon erfährt, wann jemand vermisst wird und wie schnell Hilfe da ist.</summary>
public static class WieSchnellTests
{
    private sealed class Station : INotfallhelfer { public bool HatFunk => true; public IEnumerable<Nothelfer> Helfer(Bergtour tour, Berggruppe g, DateTime jetzt) => Array.Empty<Nothelfer>(); public Mitglied? Finde(int nummer) => null; }
    private static int CampV(Gelaende g, Weg w) { int f = g.Orte.First(o => o.Name.StartsWith("Camp V", StringComparison.Ordinal) && !o.Name.StartsWith("Camp VI", StringComparison.Ordinal)).Feld; return Enumerable.Range(1, w.Stellen.Count - 1).MinBy(i => Math.Abs(g.Z[w.Stellen[i].FeldVon] - g.Z[f])); }

    /// <summary>Nose, Juni 1972: morgens kam der Alarm, am Nachmittag waren die Retter bei dem Verletzten bei Camp V.</summary>
    [Pruefung("test")]
    public static void Verletzter_an_der_Nose_bei_Camp_V()
    {
        var mittel = new Dictionary<int, double>(); foreach (int jahr in new[] { 1964, 1972, 2013 })
        {
            var da = new List<double>(); int lebt = 0; string wie = "";
            for (int s = 0; s < 6; s++)
            {
                using var l = Wand.Stelle(Ort.Yosemite, "The Nose", jahr, 500 + s, 2, true, CampV, uhr: 8, monat: 6, hinunter: "East Ledges"); l.Gruppe.Funk = true; l.Tour.Rettung!.Andere.Add(new Station()); l.Kern.Koerperregeln.Verletze(l.Gruppe.Leute[1].Koerper, Kern.Zustandsart.Beinbruch, Stufe.SehrSchwer);
                l.Laufe(); if (s == 0) wie = l.Kurz; if (l.Tour.Gruppen.SelectMany(g => g.Leute).All(m => m.Lebt)) lebt++; if (l.Tour.Ereignisse.FirstOrDefault(e => e.Kennung is "berg.rettung_da" or "berg.hubschrauber_da") is { } e) da.Add((e.Tag.DayNumber - DateOnly.FromDateTime(l.Gruppe.Beginn).DayNumber) * 24 + e.Uhr);
            }
            mittel[jahr] = da.Average(); Ist.Gleich(6, da.Count, "es kommt immer jemand");
            Console.WriteLine($"       {jahr}: {da.Count} von 6 mal kam jemand, im Mittel um {da.DefaultIfEmpty(0).Average():0.0} Uhr ({string.Join(", ", da.Select(x => $"{x:0.0}"))}), {lebt} mal leben alle. {wie}");
        }
        Ist.Wahr(mittel[1972] is > 12.5 and < 19, "1972 am Nachmittag"); Ist.Wahr(mittel[2013] < 11 && mittel[1964] > mittel[1972], "2013 holt ihn der Hubschrauber am Vormittag, 1964 dauert es länger");
    }

    /// <summary>Allein, und niemand weiß davon: Ob und wann man vermisst wird, hängt daran, ob er etwas gesagt hat und wer zuhause ist.</summary>
    [Pruefung("test")]
    public static void Allein_mit_und_ohne_Bescheid()
    {
        var tage = new Dictionary<string, double?>();
        foreach (var (name, bescheid, wer) in new (string, bool, Zuhause?)[] { ("Bescheid", true, null), ("lebt zusammen", false, Zuhause.LebtZusammen), ("Freunde", false, Zuhause.Freunde), ("allein", false, Zuhause.Allein), ("einzelne Tour", false, null) })
        {
            using var l = Wand.Stelle(Ort.Yosemite, "The Nose", 1970, 77, 1, true, CampV, bescheid: bescheid, hinunter: "East Ledges"); l.Tour.Rettung = new Notfalldienst(l.Kern.Notfallregeln, l.Kern.Notfallregeln.Dienst("Yosemite", 1970)) { WerWartet = _ => wer, Karte = 9 }; l.Gruppe.Leute[0].Rationen = 40; l.Kern.Koerperregeln.Verletze(l.Gruppe.Leute[0].Koerper, Kern.Zustandsart.Beinbruch, Stufe.Schwer);
            l.Laufe(bis: () => l.Hat("berg.vermisst") > 0); var e = l.Tour.Ereignisse.FirstOrDefault(x => x.Kennung == "berg.vermisst"); tage[name] = e is null ? null : e.Tag.DayNumber - DateOnly.FromDateTime(l.Gruppe.Beginn).DayNumber + e.Uhr / 24; Console.WriteLine($"       {name}: vermisst nach {(tage[name] is { } t ? $"{t:0.0} Tagen" : "nie")}, {l.Gruppe.Stand}, {l.Gruppe.Leute[0].Koerper.Ursache}");
        }
        Ist.Wahr(tage["Bescheid"] is > 1, "wer Bescheid gesagt hat, wird vermisst"); Ist.Gleich(tage["Bescheid"], tage["lebt zusammen"], "wer mit jemandem zusammenlebt, fehlt nach derselben Zeit"); Ist.Wahr(tage["Freunde"] is not { } fr || fr >= tage["Bescheid"] + 1.9, "Freunde merken es später"); Ist.Wahr(tage["einzelne Tour"] is null, "ohne Bescheid und ohne Zuhause merkt es keiner");
    }

    /// <summary>Wie lange man hofft, hängt daran, was man über ihren Zustand weiß (RED5, Fund 61). Es zählt nur, was gemeldet oder gesehen wurde.</summary>
    [Pruefung("test")]
    public static void Bei_der_Suche_zaehlt_was_man_zuletzt_wusste()
    {
        double Aufgegeben(bool verletzt, bool wusste)
        {
            using var l = Wand.Stelle(Ort.Eiger, "MM_NEU_EIGER_ABSTIEG", 1985, 41, 1, true, (_, w) => w.Stellen.Count / 3, monat: 7); l.Tour.Rettung = new Notfalldienst(l.Kern.Notfallregeln, l.Kern.Notfallregeln.Dienst("Tibet", 1985)); l.Gruppe.Leute[0].Rationen = 40; var sieht = typeof(Bergtour).GetMethod("Gesehen", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)!;
            sieht.Invoke(null, new object[] { l.Gruppe }); if (verletzt) l.Kern.Koerperregeln.Verletze(l.Gruppe.Leute[0].Koerper, Kern.Zustandsart.Beinbruch, Stufe.SehrSchwer); if (wusste) sieht.Invoke(null, new object[] { l.Gruppe }); if (!verletzt) Wand.Setze(l.Gruppe.Leute[0], "Hilflos", true);
            l.Laufe(); var e = l.Tour.Verlauf.Draussen.First(x => x.Kennung is "notfall.fuer_tot_gehalten" or "berg.suche_aufgegeben"); return e.Tag.DayNumber - DateOnly.FromDateTime(l.Gruppe.Beginn).DayNumber + e.Uhr / 24;
        }
        double heimlich = Aufgegeben(true, false), bekannt = Aufgegeben(true, true); Console.WriteLine($"       aufgegeben nach {heimlich:0.0} Tagen, wenn keiner von der Verletzung weiß, nach {bekannt:0.0}, wenn sie gemeldet war"); Ist.Wahr(bekannt < heimlich - .4, "auf Schwerverletzte hofft man kürzer, wenn man davon weiß");
    }

    /// <summary>Wer vor dem Losgehen tagelang auf Wetter wartet, wird nicht vermisst (RED5-A, Fund 42).</summary>
    [Pruefung("test")]
    public static void Warten_vor_dem_Losgehen_zaehlt_nicht()
    {
        using var l = Wand.Stelle(Ort.Eiger, "MM_NEU_EIGER_ABSTIEG", 1966, 12, 1, true, (_, _) => 0); Wand.Setze(l.Gruppe, "LosUm", (DateTime?)null); Wand.Setze(l.Gruppe, "Jetzt", l.Gruppe.Beginn.AddDays(9)); l.Laufe(bis: () => l.Gruppe.Stelle > 8 || l.Gruppe.Abwaerts); Ist.Gleich(0, l.Hat("berg.vermisst") + l.Hat("notfall.rettung_sucht"), "niemand sucht sie: " + l.Kurz); Ist.Wahr(l.Gruppe.LosUm >= l.Gruppe.Beginn.AddDays(9), "gezählt wird ab dem Losgehen");
    }
}
