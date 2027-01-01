using System.Text.Json;
using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Entscheiden;
using MountainMaster.Tests.Leiten;

namespace MountainMaster.Tests.Rettung;

/// <summary>RETTUNG Punkt 4 in einer Expedition: Jemand fehlt am Everest, und die Suche dauert Runden und Tage. Der Spieler entscheidet, ob er selbst geht.</summary>
public static class ExpeditionssucheTests
{
    /// <summary>1963 auf der Südseite. Zwei Leute sind zwischen Lager 1 und 2 nicht angekommen und liegen dort. Der Spieler ist in Lager 1.</summary>
    private static (Spielkern K, Expedition X, Expeditionsteilnehmer[] Weg) Fehlen(int nr, Stufe wie = Stufe.Schwer, bool leiter = false, bool alleTot = false, bool schlecht = false)
    {
        var k = EverestKarte.Kern() ?? throw new PruefungFaelltAus("die Karte massiv_01_everest liegt nicht daneben (mountain-master-maps)"); var (x, _, _) = EverestKarte.Beginne(k, nr, 12, 12, schlecht ? 5 : 8, spieler: true); if (leiter) Wand.Setze(x, "Leiter", x.Leute.First(l => l.M.Spieler).Nummer);
        for (int i = 0; i < 30 && x.Stand == Expeditionsstand.Laeuft && x.Da.Count(l => l.Wo is 1 or 2 && !l.M.Spieler) < 8; i++) k.RechneTag();
        for (int i = 0; i < 25 && x.Stand == Expeditionsstand.Laeuft && (schlecht ? x.Berg.Wetter(x.Heute) != Phase.Sturm : x.Berg.Wetter(x.Heute) != Phase.Gut); i++) k.RechneTag();
        var sp = x.Leute.First(l => l.M.Spieler); Wand.Setze(sp, "Wo", 1); if (sp.Hoechstes.Hoehe < x.Lager[1].Hoehe) Wand.Setze(sp, "Hoechstes", (x.Lager[1].Hoehe, x.Lager[1].Feld)); var weg = x.Da.Where(l => l.Wo >= 1 && !l.M.Spieler && l.Nummer != x.Leiter).OrderByDescending(l => l.Wo).Take(2).ToArray(); if (weg.Length < 2) { k.Dispose(); return (k, x, weg); }
        foreach (var l in weg) { k.Koerperregeln.Verletze(l.M.Koerper, Zustandsart.Beinbruch, wie); if (alleTot) typeof(Koerperregeln).GetMethod("Stirbt", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)!.Invoke(null, new object?[] { l.M.Koerper, Todesursache.Kaelte, null }); Wand.Setze(l, "Vermisst", new Vermisst(1, x.TagNr - 1)); } return (k, x, weg);
    }
    private static string Text(Spielkern k) => JsonSerializer.Serialize(k.Speicherstand());

    /// <summary>Niemand findet ihn mit einem einzigen Wurf: Es dauert Runden, oft Tage, und je später, desto seltener lebt er noch.</summary>
    [Pruefung("test")]
    public static void Vermisste_am_Everest_ueber_mehrere_Tage()
    {
        int lebend = 0, tot = 0, nie = 0, mehrere = 0; for (int s = 0; s < 8; s++)
        {
            var (k, x, weg) = Fehlen(s, s % 2 == 0 ? Stufe.Schwer : Stufe.SehrSchwer, schlecht: true); if (weg.Length < 2) continue; using (k)
            {
                int ab = x.Ereignisse.Count, tage = 0, sucht = 0; while (tage < 15 && x.Stand == Expeditionsstand.Laeuft && weg.Any(l => l.Vermisst is { Aufgegeben: false })) { int n = x.Ereignisse.Count; k.RechneTag(); tage++; if (x.Ereignisse.Skip(n).Any(e => e.Kennung == "berg.suche")) sucht++; }
                var e = x.Ereignisse.Skip(ab).Select(y => y.Kennung[5..]).Where(y => y is "vermisst" or "suche" or "suche_nichts" or "gefunden_lebend" or "gefunden_tot" or "versorgt" or "wird_getragen" or "gerettet" or "suche_aufgegeben").ToArray();
                Console.WriteLine($"       {s}: nach {tage} Tagen, an {sucht} gesucht, {string.Join(" ", weg.Select(l => l.Vermisst is { Aufgegeben: true } ? "nie gefunden" : l.M.Lebt ? "unten" : "tot"))}: {string.Join(" ", e)}");
                if (tage > 1) mehrere++; if (e.Contains("gefunden_lebend")) lebend++; else if (e.Contains("gefunden_tot")) tot++; else nie++; Ist.Wahr(weg.All(l => l.Vermisst is null or { Aufgegeben: true }) || tage == 15 || x.Stand != Expeditionsstand.Laeuft, "es geht zu Ende"); Ist.Wahr(!e.Contains("gerettet") || Array.IndexOf(e, "gerettet") > Array.IndexOf(e, "gefunden_lebend"), "erst gefunden, dann unten");
            }
        }
        Console.WriteLine($"       lebend gefunden {lebend}, tot {tot}, nie {nie}, über mehrere Tage {mehrere}"); Ist.Wahr(mehrere >= 3 && lebend > 0, "die Suche dauert");
    }

    /// <summary>Er geht selbst: Feld für Feld, er weiß nicht, wo sie liegen, und nachher stimmt die Expedition.</summary>
    [Pruefung("test")]
    public static void Der_Spieler_geht_selbst_suchen()
    {
        int gefunden = 0, unten = 0, n = 0; for (int s = 0; s < 6; s++)
        {
            var (k, x, weg) = Fehlen(s, alleTot: s == 5); if (weg.Length < 2) continue; using (k)
            {
                int alle = x.Leute.Count; for (int tag = 0; tag < 4 && x.Stand == Expeditionsstand.Laeuft && weg.Any(l => l.Vermisst is { Aufgegeben: false }); tag++)
                {
                    if (x.Suchfrage is not { } f || !f.Antworten.Contains(Suchantwort.SelbstGehen)) { if (x.Suchfrage is not null) x.AntworteSuche(Suchantwort.AndereSuchen); k.RechneTag(); continue; }
                    Ist.Wahr(!f.Antworten.Contains(Suchantwort.Aufhoeren), "aufhören bestimmt nur der Leiter"); var t = k.BeginneSuche(); Ist.Wahr(t is not null, "die Suche beginnt"); n++; t!.Spielweise = Spielweise.Ueberspringen; int runde = 0;
                    while (!t.Fertig) { t.Laufe(100); if (++runde == 1) { string a = Text(k); using var b = EverestKarte.Kern()!; b.Uebernehme(JsonSerializer.Deserialize<Spielstand>(a)!); Ist.Gleich(a, Text(b), "geladen und wieder gespeichert ist dasselbe"); } Ist.Wahr(runde < 100, "hört auf: " + string.Join(" ", t.Gruppen.Select(g => g.Stand))); }
                    Console.WriteLine($"       {s}, Tag {tag}: {string.Join(" ", t.Gruppen.Select(g => g.Leute.Count + " " + g.Stand))}: " + string.Join(" ", t.Ereignisse.Where(e => e.Art.Gruppe == Ereignisgruppe.Not).Select(e => e.Kennung[5..]))); var da = t.GefundenVonUns.ToArray(); if (da.Length > 0) gefunden++; k.RechneTag(k.Suchauftraege);
                    foreach (var l in weg) Ist.Wahr(da.Contains(l.Nummer) ? l.Vermisst is null : l.Vermisst is not null || !l.M.Lebt || l.Wo <= 2, "wen sie fanden, der gilt nicht mehr als vermisst"); if (da.Length > 0 && weg.Any(l => l.M.Lebt)) unten++;
                }
                Ist.Gleich(alle, x.Leute.Count, "niemand geht verloren");
            }
        }
        Console.WriteLine($"       {n} mal selbst gesucht, {gefunden} mal gefunden, {unten} mal einen lebend hinuntergebracht"); Ist.Wahr(n >= 4 && gefunden >= 2, "man findet sie auch");
    }

    /// <summary>Als Leiter kann er warten oder aufhören, und dann sucht wirklich niemand.</summary>
    [Pruefung("test")]
    public static void Der_Leiter_wartet_oder_hoert_auf()
    {
        var (k, x, weg) = Fehlen(0, leiter: true); using (k)
        {
            for (int i = 0; i < 4 && x.Suchfrage is null; i++) k.RechneTag(); var f = x.Suchfrage ?? throw new PruefungFehlt("keine Frage"); Ist.Wahr(f.Antworten.Contains(Suchantwort.HeuteNicht) && f.Antworten.Contains(Suchantwort.Aufhoeren), "der Leiter bestimmt"); Ist.Gleich(2, f.Wer.Count, "beide fehlen");
            x.AntworteSuche(Suchantwort.HeuteNicht); Ist.Wahr(x.Suchfrage is null, "einmal am Tag"); int n = x.Ereignisse.Count; k.RechneTag(); Ist.Wahr(x.Ereignisse.Skip(n).All(e => e.Kennung != "berg.suche"), "heute sucht niemand");
            if (x.Suchfrage is null) return; x.AntworteSuche(Suchantwort.Aufhoeren); Ist.Wahr(weg.Where(l => l.Vermisst is not null).All(l => l.Vermisst!.Aufgegeben), "die Suche ist zu Ende"); n = x.Ereignisse.Count; k.RechneTag(); Ist.Wahr(x.Ereignisse.Skip(n).All(e => e.Kennung != "berg.suche"), "niemand sucht mehr");
        }
    }

    /// <summary>Stirbt der Spieler, rechnet „What happened after“ die Expedition zu Ende und sagt, was sie von ihm wissen.</summary>
    [Pruefung("test")]
    public static void Danach_am_Everest()
    {
        for (int s = 0; s < 3; s++)
        {
            var (k, x, _) = Fehlen(s); using (k)
            {
                foreach (var l in x.Leute.Where(l => l.Vermisst is not null)) Wand.Setze(l, "Vermisst", null); var ich = x.Leute.First(l => l.M.Spieler); DanachTests.Stirbt(ich.M.Koerper); if (s < 2) { ((HashSet<int>)typeof(Expedition).GetField("_stumm", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(x)!).Add(ich.Nummer); Wand.Setze(ich, "Vermisst", new Vermisst(1, x.TagNr)); }
                var z = k.Danach(ich.Nummer); var w = z.Select(y => y.Schluessel[7..]).ToArray(); Console.WriteLine($"       {s}: " + string.Join(" ", z.Select(y => (y.Tag is { } t ? t.ToString("dd.MM.") : "") + y.Schluessel[7..] + (y.Zahl > 0 ? "=" + y.Zahl : "")))); Ist.Wahr(x.Stand != Expeditionsstand.Laeuft, "die Expedition ist zu Ende"); Ist.Wahr(w.Contains("exp_heim"), "die anderen gehen heim"); if (s < 2) Ist.Wahr(w[0] == "vermisst_lager" && (w.Contains("suche_leute") || w.Contains("aufgegeben")), "erst vermisst, dann gesucht"); else Ist.Gleich("dabei", w[0], "sie wissen es");
            }
        }
    }
}
