using System.Text.Json.Nodes;
using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Leiten;

/// <summary>Was das eigene Team bei der großen Expedition mitbenutzen darf (P235).</summary>
public enum Mitbenutzt : byte { NurBasislager, MitSeilen, Alles }
/// <summary>Wer zuerst zum Gipfel darf (P235). Ist nichts ausgemacht, entscheidet der Leiter der großen Expedition.</summary>
public enum Gipfelvorrang : byte { Offen, GrosseZuerst, TeamZuerst }
/// <summary>Was ein eigenes Team und der Leiter mit der Genehmigung ausgemacht haben (P235).</summary>
/// <param name="Geld">Das Team zahlt seinen Teil der Genehmigung. Seine Selbstkosten zahlt es immer.</param>
/// <param name="HilfeBis">Bis zu diesem Lager legt es mit Seile und trägt Lasten, 0 heißt keine Hilfe.</param>
public sealed record Mitlaufabsprache(bool Geld, int HilfeBis, Mitbenutzt Was, Gipfelvorrang Zuerst)
{
    public int[] Zahlen => new[] { Geld ? 1 : 0, HilfeBis, (int)Was, (int)Zuerst };
    public static Mitlaufabsprache Aus(IReadOnlyList<int> z) => new(z[0] != 0, z[1], (Mitbenutzt)z[2], (Gipfelvorrang)z[3]);
}
/// <summary>Ein Lager der anderen an diesem Tag.</summary>
/// <param name="Plaetze">Freie Schlafplätze dort, unter null, wenn mehr von ihnen dort schlafen, als sie selbst Platz haben.</param>
public readonly record struct Nebenlager(int Feld, bool Steht, bool WegFertig, int Plaetze);
/// <summary>Wie weit die anderen sind.</summary>
/// <param name="Vorbei">Sie ziehen ab oder sind schon fort.</param>
/// <param name="Versucht">Sie waren schon am Gipfel oder auf dem Weg dorthin und gehen gerade nicht hinauf.</param>
/// <param name="Rest">So viele Tage brauchen sie ungefähr noch.</param>
public sealed record Nebenan(Nebenlager[] Lager, bool Vorbei, bool Versucht, double Rest);
/// <summary>Warum sie noch nicht zum Gipfel losgehen dürfen, ohne ihr Wort zu brechen.</summary>
public enum Wortgrund : byte { Keiner, Hilfe, Vorrang }

/// <summary>Zwei Expeditionen auf derselben Genehmigung, von einer Seite gesehen (P235).</summary>
public sealed class Mitlauf
{
    public required Mitlaufabsprache Was { get; init; }
    /// <summary>Ist das hier das eigene Team, das mitläuft, oder die große Expedition?</summary>
    public required bool IstTeam { get; init; }
    /// <summary>Wer das andere Team leitet.</summary>
    public required int Andere { get; init; }
    /// <summary>Besteht der Leiter darauf, dass seine Leute zuerst gehen? Zählt nur, wenn nichts ausgemacht ist.</summary>
    public bool LeiterZuerst { get; init; }
    /// <summary>Die ausgemachte Hilfe ist getan.</summary>
    public bool Erfuellt { get; internal set; }
    public bool Gebrochen { get; internal set; }
    /// <summary>So oft hat jemand aus dem Team am Weg oder mit Lasten geholfen.</summary>
    public int Arbeitstage { get; internal set; }
    public bool AndereVorbei { get; internal set; } public bool AndereVersucht { get; internal set; }
    /// <summary>So viele Tage brauchen die anderen ungefähr noch, bis alles steht.</summary>
    internal int AndereRest; internal int[] Plaetze = Array.Empty<int>();
    /// <summary>War beim Ausmachen schon alles fertig? Dann gibt es nichts zu helfen.</summary>
    private bool _schonFertig, _gesehen;

    public Wortgrund Wartet => AndereVorbei ? Wortgrund.Keiner : IstTeam && Was.HilfeBis > 0 && !Erfuellt ? Wortgrund.Hilfe : !AndereVersucht && (IstTeam ? Was.Zuerst == Gipfelvorrang.GrosseZuerst || Was.Zuerst == Gipfelvorrang.Offen && LeiterZuerst : Was.Zuerst == Gipfelvorrang.TeamZuerst) ? Wortgrund.Vorrang : Wortgrund.Keiner;

    /// <summary>Was die anderen heute stehen haben und wie weit sie sind.</summary>
    internal void Sieh(Nebenan n)
    {
        (AndereVorbei, AndereVersucht, AndereRest) = (n.Vorbei, n.Versucht, (int)Math.Ceiling(Math.Min(999, n.Rest))); if (!IstTeam || Was.HilfeBis <= 0 || Erfuellt) return;
        bool steht = n.Lager.Length == 0 || n.Lager[Math.Min(Was.HilfeBis, n.Lager.Length) - 1].Steht; if (!_gesehen) _schonFertig = steht; _gesehen = true;
        // Getan ist die Hilfe, wenn das Lager mit seinen Seilen steht und das Team dafür auch etwas gearbeitet hat
        Erfuellt = steht && (Arbeitstage > 0 || _schonFertig);
    }

    internal JsonObject Speichern() => new() { ["was"] = Z(Was.Zahlen), ["zahlen"] = Z(new[] { IstTeam ? 1 : 0, Andere, LeiterZuerst ? 1 : 0, Erfuellt ? 1 : 0, Gebrochen ? 1 : 0, _schonFertig ? 1 : 0, Arbeitstage, AndereVorbei ? 1 : 0, AndereVersucht ? 1 : 0, _gesehen ? 1 : 0, AndereRest }), ["plaetze"] = Z(Plaetze) };
    internal static Mitlauf Laden(JsonObject o)
    {
        int[] L(string n) => o[n]!.AsArray().Select(x => x!.GetValue<int>()).ToArray(); var z = L("zahlen");
        return new Mitlauf { Was = Mitlaufabsprache.Aus(L("was")), IstTeam = z[0] != 0, Andere = z[1], LeiterZuerst = z[2] != 0, Erfuellt = z[3] != 0, Gebrochen = z[4] != 0, _schonFertig = z[5] != 0, Arbeitstage = z[6], AndereVorbei = z[7] != 0, AndereVersucht = z[8] != 0, _gesehen = z[9] != 0, AndereRest = z[10], Plaetze = L("plaetze") };
    }
    private static JsonArray Z(IEnumerable<int> x) => new(x.Select(i => (JsonNode?)JsonValue.Create(i)).ToArray());
}

// Ein eigenes Team auf der Genehmigung einer großen Expedition (P235): Seile, die einer gelegt hat, hängen für beide, und in den Lagern schläft, wer Platz findet
public sealed partial class Expedition
{
    /// <summary>Was mit dem anderen Team ausgemacht ist, null bei allen, die allein auf ihrer Genehmigung sind.</summary>
    public Mitlauf? Mitlauf { get; internal set; }
    /// <summary>Nach jedem Tag, damit beide wissen, was der andere geschafft hat.</summary>
    internal Action? NachDemTag { get; set; }

    private int EigenePlaetze(int lager) => (int)(Lager[lager].MaterialKg / P.Lager.Regeln.SchlafplatzKg + 1e-9);
    private int Geliehen(int lager) => Mitlauf is { } m && lager > 0 && lager <= m.Plaetze.Length ? m.Plaetze[lager - 1] : 0;
    /// <summary>Baut die große Expedition das noch, was das Team mitbenutzt? Dann plant das Team nicht, als müsste es alles allein schaffen.</summary>
    private bool SieBauenNoch => Mitlauf is { IstTeam: true, AndereVorbei: false, Was.Was: not Mitbenutzt.NurBasislager };
    /// <summary>Für so viel Zelt ist in diesem Lager schon bei den anderen Platz, das trägt niemand noch einmal hinauf. Steht ihr Lager noch nicht, rechnet das Team fest damit.</summary>
    private double GeliehenKg(int lager) => SieBauenNoch && Mitlauf!.Was.Was == Mitbenutzt.Alles && lager > 0 && !Lager[lager].Steht ? 1e6 : Math.Max(0, Geliehen(lager)) * P.Lager.Regeln.SchlafplatzKg;

    /// <summary>So sehen die anderen diese Expedition heute Abend.</summary>
    public Nebenan FuerAndere()
    {
        var l = new Nebenlager[Letztes]; for (int i = 1; i <= Letztes; i++) l[i - 1] = new(Lager[i].Feld, Lager[i].Steht && (EigenePlaetze(i) > 0 || Lager[i].Rationen > 0 || Da.Any(x => x.Wo == i)) /* ein geliehenes Lager verleiht niemand weiter */, Lager[i].Steht || Lager[i].Weg >= P.Aufbau.Wegtage(Berg.Etappe(i - 1, Heute, false)) - 1e-9, (Lager[i].Steht ? EigenePlaetze(i) : 0) - Da.Count(x => x.Wo == i));
        return new(l, Stand != Expeditionsstand.Laeuft || ZiehtAb, Gipfel.Count > 0 || Umgekehrt.Count > 0 && Angriff is null, Stand == Expeditionsstand.Laeuft ? RestTage() : 0);
    }

    /// <summary>Wer heute am Weg gearbeitet oder Lasten getragen hat, hat geholfen.</summary>
    internal void ZaehleHilfe() { if (Mitlauf is { IstTeam: true } m) foreach (var x in Da) if (x.Heute is Tagwerk.WegVorbereiten or Tagwerk.LastenTragen or Tagwerk.SeilePruefen) m.Arbeitstage++; }

    /// <summary>
    /// Was die anderen gebaut haben, gilt auch hier, so weit es ausgemacht ist. ANNAHMEN: Es gilt in beide Richtungen, denn auch ihre Seile hängen am selben Weg. Lager zählen nur, wo beide ihre Zelte am selben Platz haben. Essen trägt sich jedes Team selbst hinauf.
    /// </summary>
    internal void Uebernimm(Nebenan n)
    {
        if (Mitlauf is not { } m || Stand != Expeditionsstand.Laeuft) return; m.Sieh(n); m.Plaetze = new int[Letztes]; if (m.Was.Was == Mitbenutzt.NurBasislager) return;
        for (int i = 1; i <= Letztes; i++)
        {
            int nr = Array.FindIndex(n.Lager, l => l.Feld == Lager[i].Feld); if (nr < 0) continue; var o = n.Lager[nr]; bool zelte = m.Was.Was == Mitbenutzt.Alles; if (zelte && o.Steht) m.Plaetze[i - 1] = o.Plaetze;
            if (Lager[i].Steht)
            {
                // Dort stand nur ihr Zelt, und das ist weg
                if (zelte && !o.Steht && EigenePlaetze(i) == 0 && Lager[i].Rationen <= 0 && Da.All(x => x.Wo != i)) { Lager[i].Steht = false; } continue;
            }
            if (!o.WegFertig) continue; double tage = P.Aufbau.Wegtage(Berg.Etappe(i - 1, Heute, false)); if (i <= SeilBis) Berg.Vorbereitet(i, Heute);
            // Ohne ihr Zelt fehlt noch der Tag, an dem das eigene hinaufkommt
            bool da = zelte && o.Steht && (i == 1 || Lager[i - 1].Steht); Lager[i].Weg = Math.Max(Lager[i].Weg, da ? tage : tage - .05); if (da) (Lager[i].Steht, Lager[i].WegVorher) = (true, 0);
        }
    }

    /// <summary>Warum jetzt noch niemand zum Gipfel losgehen sollte. Läuft die Zeit ab, ist das ein guter Grund, doch zu gehen, und auf jemanden, der vorher gar nicht mehr fertig wird, wartet keiner (ANNAHME).</summary>
    public Wortgrund MussWarten => Mitlauf is { Gebrochen: false } m && TageUebrig - GipfelWeg.Length - 7 is >= 0 and var luft && m.Wartet is var warum && (warum != Wortgrund.Vorrang || m.AndereRest <= luft) ? warum : Wortgrund.Keiner;
    /// <summary>ANNAHME: Wer egoistisch ist, hält sich nicht daran und geht, sobald er selbst so weit ist.</summary>
    private bool HaeltSichDaran => MussWarten != Wortgrund.Keiner && (Chef.M.Spieler || !Chef.M.Wesen.Hat(Wesen.Egoistisch));
}
