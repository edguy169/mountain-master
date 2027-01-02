using System.Reflection;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.Leiten;

/// <summary>FIX-13 Teil B, Gruppe 2: was der Spieler in der Expedition darf (Funde 12, 29, 36 und 37).</summary>
public static class Fix13BRechteTests
{
    private const BindingFlags Alles = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
    private static object? Ruf(object o, string was, params object?[] mit) => o.GetType().GetMethods(Alles).First(m => m.Name == was && m.GetParameters().Length == mit.Length).Invoke(o, mit);
    private static void Setze(object o, string was, object wert) => o.GetType().GetProperty(was, Alles)!.SetValue(o, wert);
    private static Koerperregeln Regeln(object o) => (Koerperregeln)(o.GetType().GetProperty("K", Alles)?.GetValue(o) ?? o.GetType().GetField("K", Alles)!.GetValue(o)!);

    /// <summary>36: Nach einem Todesfall wird auch der Spieler gefragt, als Mitglied und als Leiter, und was er sagt, gilt.</summary>
    [Pruefung]
    public static void Fund_36_Nach_einem_Tod_wird_er_gefragt()
    {
        int gefragt = 0, heim = 0, unten = 0, weiter = 0, schluss = 0, los = 0; for (int nr = 1; nr <= 90; nr++)
        {
            var (e, _, _) = ExpeditionTests.Baue(nr, 12, 20, spieler: nr % 3 == 0 ? 1 : 2, gefahr: 3); var ich = e.Leute.First(l => l.M.Spieler); while (e.Stand == Expeditionsstand.Laeuft && e.MitmachFrage is null && ich.Da) e.Tag();
            if (e.MitmachFrage is not { Grund: Mitmachgrund.Todesfall } || !ich.Da || ich.Wo > 0) continue; gefragt++; bool chef = e.Leiter == ich.Nummer; var was = (Mitmachen)(chef ? nr % 2 == 0 ? (int)Mitmachen.MachtMit : (int)Mitmachen.GehtHeim : new[] { (int)Mitmachen.MachtMit, (int)Mitmachen.BleibtUnten, (int)Mitmachen.GehtHeim }[nr / 3 % 3]);
            var o = e.Speichern(_ => new()); Ist.Wahr(o.ToJsonString().Contains("\"mitmachen\"", StringComparison.Ordinal), "die Frage steht im Spielstand"); e.AntworteMitmachen(was); Ist.Wahr(e.MitmachFrage is null, "beantwortet");
            if (was == Mitmachen.MachtMit) { weiter++; Ist.Wahr(ich.Da && !ich.BleibtUnten, "er macht weiter"); }
            else if (chef) { schluss++; Ist.Wahr(e.ZiehtAb || e.Stand != Expeditionsstand.Laeuft, "der Leiter beendet sie"); }
            else if (was == Mitmachen.BleibtUnten) { unten++; Ist.Wahr(ich.BleibtUnten, "er bleibt unten"); for (int i = 0; i < 5 && e.Stand == Expeditionsstand.Laeuft; i++) { e.Tag(); Ist.Gleich(0, ich.Wo, "er geht nicht mehr hinauf"); if (!ich.Da) break; } if (e.KannWiederMit(ich.Nummer)) { e.MachtWiederMit(ich.Nummer); Ist.Wahr(!ich.BleibtUnten, "und kann es sich anders überlegen"); } }
            else { heim++; for (int i = 0; i < 12 && ich.Da && e.Stand == Expeditionsstand.Laeuft; i++) e.Tag(); Ist.Wahr(!ich.Da || e.Stand != Expeditionsstand.Laeuft || e.WartetAufsHeimgehen(ich.Nummer), "er ist auf dem Heimweg oder wartet unten, bis jemand mitgeht"); if (!ich.Da) los++; }
        }
        Console.WriteLine($"       {gefragt} mal gefragt: weiter {weiter}, unten {unten}, heim {heim} (davon {los} gleich), als Leiter Schluss {schluss}"); Ist.Wahr(gefragt >= 8 && weiter > 0 && unten + heim > 0 && schluss > 0 && los > 0, "alle Antworten kommen vor");
    }

    /// <summary>36: Wer zu krank fürs Basislager ist, wird gefragt. Antwortet er nicht, entscheidet seine Figur, und sie geht heim wie jeder andere.</summary>
    [Pruefung]
    public static void Fund_36_Krank_wird_er_gefragt()
    {
        foreach (int antwort in new[] { -1, (int)Mitmachen.MachtMit, (int)Mitmachen.GehtHeim })
        {
            var (e, _, _) = ExpeditionTests.Baue(3, 12, 20, spieler: 2); var ich = e.Leute.First(l => l.M.Spieler); for (int i = 0; i < 4; i++) e.Tag(); while (ich.Wo > 0) e.Tag(); Regeln(e).Verletze(ich.M.Koerper, Zustandsart.Beinbruch, Stufe.Schwer); e.Tag(); while (ich.Wo > 0 && e.MitmachFrage is null) e.Tag();
            Ist.Wahr(e.MitmachFrage is { Grund: Mitmachgrund.Krank, Rat: Mitmachen.GehtHeim }, "er wird gefragt"); if (antwort < 0) { e.Tag(); Ist.Wahr(!ich.Da && ich.Heim, "ungefragt entscheidet seine Figur"); continue; }
            e.AntworteMitmachen((Mitmachen)antwort); if (antwort == (int)Mitmachen.GehtHeim) { Ist.Wahr(ich.Heim, "er geht heim"); continue; } for (int i = 0; i < 3 && e.Stand == Expeditionsstand.Laeuft; i++) { e.Tag(); Ist.Wahr(e.MitmachFrage is not { Grund: Mitmachgrund.Krank }, "dieselbe Frage kommt nicht jeden Tag"); }
        }
    }

    /// <summary>37: Wer selbst einteilt, bekommt keinen Vorschlag mehr, und ohne Auftrag hat jeder frei.</summary>
    [Pruefung]
    public static void Fund_37_Selbst_einteilen()
    {
        var (e, _, _) = ExpeditionTests.Baue(2, 12, 20, spieler: 1); for (int i = 0; i < 6; i++) e.Tag(); Ist.Wahr(e.Vorschlag().Any(a => a.Von != a.Nach), "sonst schlägt die Figur etwas vor"); e.SelbstEinteilen = true; var v = e.Vorschlag(); Ist.Wahr(v.All(a => a.Von == a.Nach), "jetzt nicht mehr"); Ist.Gleich(e.Da.Count(), v.Count, "jeder hat trotzdem etwas");
        int lager = e.Lager.Count(l => l.Steht); var wo = e.Da.Where(x => x.Erkundet is null).ToDictionary(x => x.Nummer, x => x.Wo); for (int i = 0; i < 3; i++) e.Tag(); Ist.Wahr(wo.All(w => e.Von(w.Key).Wo <= w.Value), "keiner steigt von selbst auf"); Ist.Wahr(e.Angriff is null, "und keiner geht von selbst zum Gipfel"); e.SelbstEinteilen = false; Ist.Wahr(e.Vorschlag().Any(a => a.Von != a.Nach), "und wieder zurück");
    }

    /// <summary>12: Findet seine Figur einen Auftrag zu gefährlich, lehnt sie ab wie jede andere, außer er hat ihn sich selbst gegeben. Und ob es zu gefährlich ist, erfährt er vorher.</summary>
    [Pruefung]
    public static void Fund_12_Der_Spieler_hat_dieselbe_Regel()
    {
        int lehnt = 0, geht = 0; for (int nr = 1; nr <= 60; nr++)
        {
            foreach (bool selbst in new[] { false, true })
            {
                var (e, _, _) = ExpeditionTests.Baue(nr, 12, 20, spieler: 2, gefahr: 12); var ich = e.Leute.First(l => l.M.Spieler); e.SelbstGewaehlt = selbst; for (int t = 0; t < 30 && e.Stand == Expeditionsstand.Laeuft && ich.Da; t++)
                {
                    var heute = e.Vorschlag(); bool zuViel = e.IstIhmZuViel(ich.Nummer, heute); int vor = ich.Wo; e.Tag(heute); if (!zuViel) continue; if (selbst) { geht++; break; } lehnt++; Ist.Wahr(ich.Wo <= vor, $"Lauf {nr}: wem es zu gefährlich ist, der geht nicht hinauf"); break;
                }
            }
        }
        Console.WriteLine($"       {lehnt} mal abgelehnt, {geht} mal trotzdem gegangen"); Ist.Wahr(lehnt > 0 && geht > 0, "beides kommt vor");
    }

    /// <summary>29: Trauern oder ruhen die anderen nur ein paar Tage, wird er nicht gefragt, ob er allein weitergeht.</summary>
    [Pruefung]
    public static void Fund_29_Allein_nur_wenn_keiner_mehr_kann()
    {
        int geprueft = 0; for (int nr = 1; nr <= 30 && geprueft < 8; nr++)
        {
            var (e, _, _) = ExpeditionTests.Baue(nr, 12, 20, spieler: 1); int bereit = 0; while (e.Stand == Expeditionsstand.Laeuft && e.Angriff is null && e.TageUebrig > 20 && bereit < 5)
            {
                if (e.NaechstesLager > e.Letztes) { foreach (var x in e.Da.Where(x => x.Nummer != e.Leiter)) Setze(x, "TrauertBis", e.TagNr + 3); for (int i = 1; i <= e.Letztes; i++) { var q = e.Plan.Bedarf[i - 1]; Setze(e.Lager[i], "MaterialKg", q.MaterialKg + 20.0); Setze(e.Lager[i], "Rationen", q.Rationen + 20.0); Setze(e.Lager[i], "Flaschen", q.Flaschen + 5.0); } }
                e.Tag(); if (e.LagerFrage is { } f) e.Waehle(f.Lager, f.Wege[0]); if ((bool)typeof(Expedition).GetProperty("Bereit", Alles)!.GetValue(e)!) bereit++; Ist.Wahr(!e.AlleinFrage, $"Lauf {nr}: die anderen können in drei Tagen wieder"); Ist.Wahr(e.Stand != Expeditionsstand.KeinerMehrFuerDenGipfel, "und Schluss ist auch nicht");
            }
            if (bereit >= 5) geprueft++;
        }
        Console.WriteLine($"       {geprueft} Expeditionen"); Ist.Wahr(geprueft >= 4, "oft genug geprüft");
    }

    /// <summary>29: Kommt einer ausgeruht nicht mehr bis ins nächste Lager, bleibt er nach drei guten Tagen zurück, und die anderen gehen weiter. Vorher saß das ganze Gipfelteam bis zum Ende der Zeit fest.</summary>
    [Pruefung]
    public static void Fund_29_Kein_Gipfelteam_sitzt_fest()
    {
        int geprueft = 0, ohneIhn = 0, laengste = 0; for (int nr = 1; nr <= 30 && geprueft < 12; nr++)
        {
            var (e, berg, _) = ExpeditionTests.Baue(nr, 12, 20, spieler: 1); while (e.Stand == Expeditionsstand.Laeuft && !(e.Angriff is { Zurueck: false } a && a.Leute.All(n => e.Von(n).Da && e.Von(n).Wo is > 0 && e.Von(n).Wo < e.Letztes))) e.Tag(); if (e.Stand != Expeditionsstand.Laeuft) continue;
            geprueft++; var an = e.Angriff!; var schwach = e.Von(an.Leute[^1]); int gut = 0; while (e.Stand == Expeditionsstand.Laeuft && e.Angriff == an && !an.Zurueck && an.Leute.Contains(schwach.Nummer) && schwach.Da && gut < 30) { Setze(schwach.M.Koerper, "Obergrenze", 40.0); Setze(schwach.M.Koerper, "Energie", 40.0); if (berg.Wetter(e.Heute) == Phase.Gut && !an.WartetHeute) gut++;          /* FIX-17: Wer auf ein Wetterfenster wartet, sitzt nicht fest */ e.Tag(); }
            laengste = Math.Max(laengste, gut); if (e.Angriff == an && !an.Zurueck && !an.Leute.Contains(schwach.Nummer)) ohneIhn++;
        }
        Console.WriteLine($"       {geprueft} Gipfelteams, {ohneIhn} mal gehen die anderen weiter, am längsten {laengste} gute Tage"); Ist.Wahr(geprueft >= 5, "oft genug geprüft"); Ist.Wahr(laengste <= 8, "keines sitzt fest");
    }

    /// <summary>Hoch oben zehrt jeder Tag im Zelt (P61). Trotzdem verdurstet keiner, weil jeder hinuntergeht, solange die Kraft dafür noch reicht. Vorher blieben sie sitzen, bis sie nicht mehr gehen konnten.</summary>
    [Pruefung]
    public static void Niemand_sitzt_oben_bis_er_verdurstet()
    {
        int durst = 0, liegt = 0, tage = 0, leute = 0, zehrt = 0; for (int nr = 1; nr <= 60; nr++)
        {
            var (e, _, _) = ExpeditionTests.Baue(nr, 12, 20); double ab = Regeln(e).FestsitzenAb; var vor = new Dictionary<int, double>(); while (e.Stand == Expeditionsstand.Laeuft)
            {
                foreach (var x in e.Da) vor[x.Nummer] = x.M.Koerper.Energie; var wo = e.Da.ToDictionary(x => x.Nummer, x => x.Wo); e.Tag();
                foreach (var x in e.Da.Where(x => x.Wo > 0 && wo.GetValueOrDefault(x.Nummer) == x.Wo && e.Lager[Math.Min(x.Wo, e.Letztes)].Hoehe >= ab && x.Heute is Tagwerk.Ruhen or Tagwerk.Frei)) { if (x.Wo == 0) continue; tage++; if (x.M.Koerper.Energie < vor[x.Nummer]) zehrt++; if (x.M.Koerper.Energie <= 0) liegt++; }
            }
            leute += e.Leute.Count; durst += e.Leute.Count(x => x.M.Koerper.Ursache == Todesursache.Durst);
        }
        Console.WriteLine($"       {leute} Leute, {tage} Ruhetage ab 7.000 m, {zehrt} davon zehrten, {liegt} ganz ohne Kraft, {durst} verdurstet"); Ist.Gleich(0, durst, "keiner verdurstet"); Ist.Wahr(tage > 50 && zehrt > tage / 2, "oben zu sitzen kostet Kraft"); Ist.Wahr(liegt <= tage / 20, "kaum einer wartet, bis er nicht mehr kann");
    }
}
