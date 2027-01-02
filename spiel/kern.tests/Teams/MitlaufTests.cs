using MountainMaster.Kern;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.AndereTeams;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Tests.AndereTeams;

/// <summary>Ein eigenes Team auf fremder Genehmigung am Berg (P235), wie Messner und Habeler 1978.</summary>
public static class MitlaufTests
{
    private const string Sued = EverestTeamsTests.Sued;

    private static (Spielkern K, Expedition Grosse, Expedition Team) Lege(Mitlaufabsprache was, long saat, bool leiterZuerst = false)
    {
        var k = EverestTeamsTests.Everest(1978, saat); var g = k.Gelaende!; var tag = new DateOnly(1978, 3, 25); k.BeginneMitAnderen(tag, false); var ihre = EverestTeamsTests.Bergleute(k, 12, 8, tag, TeamHilfe.Neutral);
        var traeger = k.StelleHochtraeger(g.Route(Sued)!.Ziel, Spielkern.Hochtraegerwunsch(25), g.Z[g.Route(Sued)!.Felder[0]], tag, "Nepal"); var a = k.LegeExpeditionAn(ihre[0].Nummer, ihre.Concat(traeger).ToArray(), traeger.Select(t => t.Nummer).ToHashSet(), Sued, tag, 75, true)!.Expedition!;
        var zwei = EverestTeamsTests.Bergleute(k, 4, 8, tag, TeamHilfe.Neutral); var ihreTraeger = k.StelleHochtraeger(g.Route(Sued)!.Ziel, Spielkern.Hochtraegerwunsch(6), g.Z[g.Route(Sued)!.Felder[0]], tag, "Nepal"); var b = k.LegeExpeditionAn(zwei[0].Nummer, zwei.Concat(ihreTraeger).ToArray(), ihreTraeger.Select(t => t.Nummer).ToHashSet(), Sued, tag, 75, true)!.Expedition!;
        k.KoppleMitlauf(a, b, was, leiterZuerst); return (k, a, b);
    }

    /// <summary>Zuerst die Hilfe, dann der eigene Weg. Lager und Seile der großen Expedition gelten auch für das Team, und keiner geht vor dem los, dem der Vortritt versprochen ist.</summary>
    [Pruefung]
    public static void Am_Berg_gilt_was_ausgemacht_ist()
    {
        int geliehen = 0, erfuellt = 0, los = 0, oben = 0;
        foreach (var was in new[] { new Mitlaufabsprache(true, 3, Mitbenutzt.Alles, Gipfelvorrang.TeamZuerst), new Mitlaufabsprache(false, 2, Mitbenutzt.Alles, Gipfelvorrang.GrosseZuerst) }) for (long saat = 3; saat < 7; saat++)
        {
            var (k, a, b) = Lege(was, saat); using var _ = k; Ist.Wahr(a.Lager.Select(l => l.Feld).SequenceEqual(b.Lager.Select(l => l.Feld)), "beide haben ihre Zelte an denselben Plätzen"); var m = b.Mitlauf!; int losA = -1, losB = -1, fertig = -1, tage = 0;
            for (; tage < 75 && (a.Stand == Expeditionsstand.Laeuft || b.Stand == Expeditionsstand.Laeuft); tage++)
            {
                bool warteA = a.MussWarten != Wortgrund.Keiner, warteB = b.MussWarten != Wortgrund.Keiner; k.NeuerTagAmBerg(k.Gemeinschaft!.Heute.AddDays(1)); if (fertig < 0 && m.Erfuellt) fertig = tage;
                if (b.Stand == Expeditionsstand.Laeuft && a.Stand == Expeditionsstand.Laeuft) for (int i = 1; i <= a.Letztes; i++) if (i <= b.Letztes && a.FuerAndere().Lager[i - 1].Steht && a.Lager[i].Feld == b.Lager[i].Feld) Ist.Wahr(b.Lager[i].Steht || b.ZiehtAb || !b.Lager[i - 1].Steht, $"Lager {i} steht auch für das Team, Tag {tage}, {string.Join(" ", a.Lager.Select(l => l.Steht + ":" + l.Feld))} und {string.Join(" ", b.Lager.Select(l => l.Steht + ":" + l.Feld + ":" + l.Weg))}");
                if (b.Da.Any(x => x.Wo > 0 && b.Lager[x.Wo].MaterialKg < 1)) geliehen++;
                if (losB < 0 && b.Angriff is not null) { losB = tage; Ist.Wahr(!warteB || b.MussWarten == Wortgrund.Keiner, "das Team geht erst, wenn die Hilfe getan ist und es dran ist"); }
                if (losA < 0 && a.Angriff is not null) { losA = tage; Ist.Wahr(!warteA || a.MussWarten == Wortgrund.Keiner, "die große Expedition lässt dem Team den Vortritt"); }
            }
            Ist.Wahr(!m.Gebrochen, "keiner bricht sein Wort"); Ist.Wahr(!a.Mitlauf!.Gebrochen, "auch die große Expedition nicht"); if (m.Erfuellt) erfuellt++; if (losB >= 0) los++; oben += b.Oben.Count;
            Console.WriteLine($"       {saat} Hilfe bis {was.HilfeBis}, {was.Zuerst}: {tage} Tage, große {a.Stand} oben {a.Oben.Count} los {losA}, Team {b.Stand} oben {b.Oben.Count} los {losB}, Hilfe getan {fertig}, {m.Arbeitstage} Arbeitstage");
        }
        Console.WriteLine($"       {geliehen} Nächte in ihren Zelten, {erfuellt} von 8 mal geholfen, {los} mal zum Gipfel los, {oben} oben"); Ist.Wahr(geliehen > 0, "das Team schläft auch in ihren Zelten"); Ist.Wahr(erfuellt > 0, "die Hilfe wird fertig"); Ist.Wahr(los > 0, "und danach geht das Team seinen eigenen Weg");
    }

    /// <summary>Wer vorher losgeht, bricht sein Wort, das Team genauso wie die große Expedition.</summary>
    [Pruefung]
    public static void Wer_vorher_losgeht_bricht_sein_Wort()
    {
        foreach (bool team in new[] { true, false })
        {
            bool gab = false; for (long saat = 3; saat < 8 && !gab; saat++)
            {
                var (k, a, b) = Lege(new Mitlaufabsprache(true, 0, Mitbenutzt.Alles, team ? Gipfelvorrang.GrosseZuerst : Gipfelvorrang.TeamZuerst), saat); using var _ = k; var x = team ? b : a;
                for (int i = 0; i < 60 && x.Stand == Expeditionsstand.Laeuft && !gab; i++) { k.NeuerTagAmBerg(k.Gemeinschaft!.Heute.AddDays(1)); if (x.ZiehtAb || x.Angriff is not null || x.NaechstesLager <= x.Letztes || x.MussWarten != Wortgrund.Vorrang) continue; gab = x.SchickeZumGipfel(x.Da.Where(l => !l.Hochtraeger).Take(2).Select(l => l.Nummer).ToArray()); }
                if (gab) { Ist.Wahr(x.Mitlauf!.Gebrochen, "das Wort ist gebrochen"); Ist.Wahr(!(team ? a : b).Mitlauf!.Gebrochen, "das der anderen nicht"); }
            }
            Ist.Wahr(gab, team ? "das Team ging zu früh" : "die große Expedition ging zu früh");
        }
    }
}
