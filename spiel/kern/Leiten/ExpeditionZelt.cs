using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Leiten;

// Der Mittelweg (P242): Wer ohne Flaschen geht, baut nur die Lager bis rund 7.300 m vorher auf. Darüber nimmt die Gipfelgruppe ihr Zelt mit hinauf und wieder hinunter, so fiel 1957 der Broad Peak (EICHEN-C)
public sealed partial class Expedition
{
    /// <summary>
    /// Bis zu diesem Lager steht alles, bevor es zum Gipfel geht. Darüber stellt die Gipfelgruppe ihr eigenes Zelt auf. Mit Flaschen ist es das letzte Lager, denn die Flaschen muss jemand hinauftragen.
    /// ANNAHME: Die Grenze ist die Höhe, über der niemand mehr zum Anpassen schläft. Stürzt schon ein Ausgeruhter auf dem Stück darüber ohne Seile hin und zurück in einem von 400 Fällen, bereiten sie auch das noch mit Seilen vor. Das erste Lager steht immer.
    /// </summary>
    public int Fest => FestIn(Plan);
    /// <summary>Bis hierher hängen Fixseile. Eine richtige Expedition sichert den Weg bis ins oberste Lager, auch wo ohne Flaschen nichts vorausgetragen wird. Nur die kleine Gruppe im Alpinstil hört beim letzten festen auf (EICHEN-D, ANNAHME).</summary>
    private int SeilBis => !Plan.Flaschen && Da.Count() <= Expeditionsplaner.KleinBis && !Da.Any(x => x.Hochtraeger) ? Fest : Letztes;
    private int FestIn(Expeditionsplan p) { int n = p.Hoehen.Length; if (p.Flaschen && !p.MeistOhne || n == 0) return n; int f = 1; for (int i = 1; i <= n; i++) if (p.Hoehen[i - 1] <= P.Hoehe.Hoechstens) f = i; if (f < n) { var b = Berg.Etappe(f, Beginn, false); if ((b.Hin?.Droht[0] ?? 0) + (b.Her?.Droht[0] ?? 0) >= SturzAb) f++; } return f; }
    private const double SturzAb = .0025;

    /// <summary>Was für die Lager darüber gebraucht wird, liegt im letzten festen: ein Zelt für die Gipfelgruppe und Essen für die Tage dort oben und zwei dazu.</summary>
    private Expeditionsplan MitZelten(Expeditionsplan plan)
    {
        plan = plan with { MeistOhne = plan.Flaschen && plan.Ohne.Count > 0 && 2 * plan.Ohne.Count >= Leute.Count(x => !x.Hochtraeger) };
        int f = FestIn(plan); if (f >= plan.Bedarf.Length || plan.Bedarf.Skip(f).All(b => b.Kg <= 0)) return plan;
        var be = plan.Bedarf.ToArray(); double m = plan.Gipfelgruppe * P.Lager.Regeln.SchlafplatzKg, r = plan.Gipfelgruppe * Obentage(be.Length - f);
        // Gehen einige doch mit Flasche, liegen ihre Flaschen auch dort, drei für jeden, und eine zur Not für jeden ohne. Von da nehmen sie sie selbst mit hinauf
        double fl = !plan.Flaschen ? 0 : Math.Min(be[^1].Flaschen, 3 * Leute.Count(x => !x.Hochtraeger && plan.MitFlasche(x.Nummer)) + plan.Ohne.Count), eine = plan.FlascheKg;
        for (int i = f; i < be.Length; i++) be[i] = be[i] with { MaterialKg = 0, Rationen = 0, Flaschen = 0, Kg = 0 };
        be[f - 1] = be[f - 1] with { MaterialKg = be[f - 1].MaterialKg + m, Rationen = be[f - 1].Rationen + r, Flaschen = be[f - 1].Flaschen + fl, Kg = be[f - 1].Kg + m + r * P.Lager.Regeln.RationKg + fl * eine }; return plan with { Bedarf = be };
    }
    /// <summary>Essen für einen von ihnen: jede Nacht über den festen Lagern und zwei Tage dazu, falls das Wetter kippt.</summary>
    private static double Obentage(int lager) => lager + 2;

    /// <summary>Wie voll der Rucksack mit Zelt und Essen ist.</summary>
    private double Zeltlast(IReadOnlyList<Expeditionsteilnehmer> t, int von, int bis)
    {
        double kg = Zeltkg(t, von) + (von > Fest ? Lager[von].Flaschen : Flaschenlast(t, von, bis)) * FlascheKg, traegt = t.Sum(x => P.Aufbau.Traegt(x.M.Koerper.Koennen(Faehigkeit.Kraft), (HoeheVon(von) + HoeheVon(bis)) / 2)); return Math.Clamp(kg / Math.Max(1, traegt), .2, 1);
    }
    /// <summary>Die Gipfelgruppe geht mit ihrem Zelt ein Lager höher. Kommt nur ein Teil an, steht das Zelt trotzdem dort.</summary>
    private void MitDemZelt(List<Expeditionsteilnehmer> t, int von, int bis)
    {
        double last = Zeltlast(t, von, bis); var oben = Gang(t, von, bis, last, false); if (oben.Count == 0) return; Trage(von, bis, oben.Count, Flaschenlast(oben, von, bis)); foreach (var x in oben) x.Wo = bis;
        Melde("berg.lager_steht", An(15), bis, werte: new[] { Ort(bis) }, dazu: Nr(oben)).Mit(("hoehe_lager", Lager[bis].Hoehe), ("zelt_mitgenommen", true), ("letztes", bis == Letztes));
    }
    /// <summary>Wer mit Flasche geht, nimmt aus dem letzten festen Lager zwei mit, aber nicht mehr, als die Gruppe neben Zelt und Essen noch tragen kann, mindestens eine (FIX-18, ANNAHME).</summary>
    private double Flaschenlast(IReadOnlyList<Expeditionsteilnehmer> t, int von, int bis)
    {
        int mit = t.Count(MitFlasche); if (mit == 0 || von > Fest || Lager[von].Flaschen < 1) return 0; double frei = t.Sum(x => P.Aufbau.Traegt(x.M.Koerper.Koennen(Faehigkeit.Kraft), (HoeheVon(von) + HoeheVon(bis)) / 2)) - Zeltkg(t, von);
        return Math.Min(Math.Floor(Lager[von].Flaschen), Math.Clamp(Math.Floor(frei / FlascheKg), mit, 2 * mit));
    }
    private double Zeltkg(IReadOnlyList<Expeditionsteilnehmer> t, int von) => t.Count * P.Lager.Regeln.SchlafplatzKg + Math.Min(Lager[von].Rationen, t.Count * Obentage(Letztes - Math.Max(Fest, von))) * P.Lager.Regeln.RationKg;
    private void Trage(int von, int bis, int leute, double flaschen = 0)
    {
        var a = Lager[von]; var b = Lager[bis]; double m = von > Fest ? a.MaterialKg : Math.Min(a.MaterialKg, leute * P.Lager.Regeln.SchlafplatzKg), r = von > Fest ? a.Rationen : Math.Min(a.Rationen, leute * Obentage(Letztes - Math.Max(Fest, von)));
        a.MaterialKg -= m; a.Rationen -= r; b.MaterialKg += m; b.Rationen += r; a.Flaschen -= flaschen; b.Flaschen += flaschen; if (bis > Fest) { b.Steht = true; b.Weg = 1; } if (von > Fest && Da.All(x => x.Wo != von || x.Heute is Tagwerk.ZumLager or Tagwerk.Hinunter)) { b.Flaschen += a.Flaschen; a.Flaschen = 0; a.Steht = false; a.Weg = 0; Melde("berg.zelt_versetzt", 9, von, werte: new[] { Ort(bis) }).Mit(("richtung", bis > von ? "auf" : "ab"), ("zu_lager", bis), ("leute", leute)); }
    }
    private double _gipfelweg;
    /// <summary>
    /// Reicht die Kraft an einem guten Tag nicht für Gipfel und Rückweg und ist es oben steil, legen sie an diesem Tag Seile, so weit sie kommen, statt im Zelt zu warten. „Liegen die Seile einmal“, kommt die nächste Gruppe schneller hinauf und sicher hinunter (P237, EICHEN-C).
    /// ANNAHME: Es dauert so viele Arbeitstage wie der Weg zu einem Lager, und ein Arbeitstag hat sechs Stunden.
    /// </summary>
    /// <returns>Falsch, wenn es dort nichts zu legen gibt oder alles liegt.</returns>
    private bool LegtGipfelseile(List<Expeditionsteilnehmer> t, Etappenblick b, double los)
    {
        if (b.Hin is null || b.Schwerste < 3 || b.Steil < .2 || _gipfelweg >= GipfelseilTage(b) || !Gipfelwetter) return false; double tempo = t.Max(Tempo), teil = Math.Min(1, 6 / (b.Auf(tempo) * 1.17 + b.Ab(tempo))), uhr = Math.Max(6, los);
        if (t.Any(x => x.M.Koerper.Energie - teil * (Kraft(x, Letztes, Letztes + 1, b.Auf(tempo) * 1.17, .5, b, x.M.Koerper.Flasche) + Kraft(x, Letztes + 1, Letztes, b.Ab(tempo), 0, b, x.M.Koerper.Flasche)) < Basislager.BleibtUebrig)) return false;
        // Schaffen es alle auch so, gehen sie gleich (EICHEN-E). Und was sie nicht fertig bekommen, fangen sie nicht an: Halbe Seile helfen niemandem, und die Tage dafür fehlen ihnen beim Gipfel.
        // Am Lhotse fingen sie vorher fast immer an und wurden nur 3 von 171 Mal fertig
        if (t.All(x => x.M.Koerper.Energie >= 1.2 * (Kraft(x, Letztes, Letztes + 1, b.Auf(tempo), .3, b, x.M.Koerper.Flasche) + Kraft(x, Letztes + 1, Letztes, b.Ab(tempo), .1, b, x.M.Koerper.Flasche)))) return false;
        double tage = Math.Ceiling((GipfelseilTage(b) - _gipfelweg) / (t.Count >= P.Aufbau.Vorne ? 1 : .6) - .05);
        // Zwischen den Tagen schlafen sie oben und holen wieder auf, je höher, desto weniger (EICHEN-F, vorher ohne Nacht gerechnet, darum fingen sie am Manaslu gar nicht an)
        if (t.Any(x => { double tag = teil * (Kraft(x, Letztes, Letztes + 1, b.Auf(tempo) * 1.17, .5, b, x.M.Koerper.Flasche) + Kraft(x, Letztes + 1, Letztes, b.Ab(tempo), 0, b, x.M.Koerper.Flasche)), nacht = K.NachtBringt(x.M.Koerper, 8, new Rastplatz(Platzart.Zelt), Berg.Luft(HoeheVon(Letztes), Heute, 22), x.M.Koerper.Flasche); return x.M.Koerper.Energie - tage * tag + (tage - 1) * Math.Min(tag, nacht) < Basislager.BleibtUebrig; })) return false;
        foreach (var x in t.ToArray()) { Geht(x, Letztes, Letztes + 1, b.Auf(tempo) * 1.17 * teil, uhr, .5, b); if (x.M.Lebt) Geht(x, Letztes + 1, Letztes, b.Ab(tempo) * teil, uhr + 4, 0, b); Trifft(x, b, Letztes, uhr + 3, t, teil); }
        _gipfelweg += t.Count >= P.Aufbau.Vorne ? 1 : .6; if (_gipfelweg >= GipfelseilTage(b)) { Berg.SeileZumGipfel(true); Melde("berg.auftrag_erledigt", 15, Letztes, new[] { t[0].Nummer }).Mit(("arbeit", "gipfelseile")); } return true;
    }
    /// <summary>Über dem letzten Lager kommen Seile nur an die steilen Stellen, nicht über den ganzen Weg (EICHEN-D).</summary>
    private double GipfelseilTage(Etappenblick b) => P.Aufbau.Wegtage(b with { Stunden = b.Stunden * Math.Clamp(b.Steil, 0, 1) });
    /// <summary>Hinunter kommt das Zelt wieder mit. Schlafen sie unterwegs, steht es dort.</summary>
    private void ZeltMitHinunter(IReadOnlyList<Expeditionsteilnehmer> t, int von)
    {
        if (von <= Fest || !Lager[von].Steht || Da.Any(x => x.Wo == von)) return; int wo = t.Where(x => x.M.Lebt).Select(x => x.Wo).DefaultIfEmpty(Fest).Max(); if (wo >= von) return; Trage(von, Math.Max(wo, Fest), t.Count);
    }
}
