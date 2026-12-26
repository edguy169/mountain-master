namespace MountainMaster.Kern.Karriere.Planung;

/// <summary>Was einer überhaupt klettert (P350). Alpin gehört zu jedem, die beiden anderen Arten nicht.</summary>
[Flags] public enum Kletterart : byte { Alpin = 0, Hoehe = 1, Wand = 2, NurFels = 4 }

public sealed partial class Planungsregeln
{
    public double HoheAb { get; private set; } public double MalFremd { get; private set; } public double MalEineVonBeiden { get; private set; } private UInt128 _artHoehe, _artWand, _nurFels;
    private void LiesArt() { var a = D.GetProperty("art"); (HoheAb, MalFremd, MalEineVonBeiden) = (Z(a, "hoehe_ab"), Z(a, "mal_fremd"), Z(a, "mal_eine_von_beiden")); _artHoehe = Woerter(a.GetProperty("hoehe")); _artWand = Woerter(a.GetProperty("wand")); _nurFels = Wort("nur fels"); }

    /// <summary>Welche Arten zu ihm passen, nach dem, was er mag, was er ist und wofür er Talent hat. Ein Merkmal genügt.</summary>
    public Kletterart Art(UInt128 wesen, Schwerpunkt talent) => ((wesen & _artHoehe) != 0 || talent == Schwerpunkt.Hoehe ? Kletterart.Hoehe : 0) | ((wesen & _artWand) != 0 || talent == Schwerpunkt.FelsBigWall ? Kletterart.Wand : 0) | ((wesen & _nurFels) != 0 ? Kletterart.NurFels : 0);

    /// <summary>Passt ein Ziel zu seiner Art? 0 heißt fremd, 1 ganz seins. Eine große Wand in großer Höhe ist beides, liegt ihm nur eins davon, gefällt sie ihm halb so gut. Ob er es kann, steht woanders.</summary>
    public double PasstZu(Kletterart er, double hoehe, bool grosseWand, bool mitEis)
    {
        bool hoch = hoehe >= HoheAb, h = (er & Kletterart.Hoehe) != 0, w = (er & Kletterart.Wand) != 0;
        return hoch && grosseWand ? h && w ? 1 : h || w ? MalEineVonBeiden : 0 : hoch ? h ? 1 : 0 : grosseWand ? w ? 1 : 0 : mitEis && (er & Kletterart.NurFels) != 0 ? 0 : 1;
    }
}

// Die eine Abfrage, die überall gilt, wo sich jemand ein Ziel aussucht oder auf eine Einladung antwortet (P350)
public sealed partial class Planungsthema
{
    /// <summary>Beim Spieler zählt neben dem Talent auch, was er schon gemacht hat. Verboten wird ihm nichts, danach richten sich nur die Vorschläge seiner Figur. Hochträger sind beruflich dort, für sie passt alles.</summary>
    private Kletterart Arten(int wer, Denkstand k)
    {
        var p = K.Bestand[wer]; if (p.Art == Personenart.Hochtraeger) return Kletterart.Hoehe | Kletterart.Wand; var a = R.Art(Planungsregeln.Wesen(p.Kletterer), p.Kletterer.Schwerpunkt);
        if (wer == K.Spieler) { if (k.Oben.Any(o => R.Finde(o) is { } b && b.Hoehe >= R.HoheAb)) a |= Kletterart.Hoehe; if ((k.Kennt & Erstmal.Bigwall) != 0) a |= Kletterart.Wand; } return a;
    }
    /// <summary>0 fremd, 1 seins, dazwischen halb. Sein Lebenstraum geht vor, an diesem Berg oder dieser Route passt es immer.</summary>
    private double PasstZuIhm(Denkstand k, Kletterart er, Bergblick b, Routenblick? r) => k.Traum is { } t && t.Berg == b.Id && (t.Route.Length == 0 || r is null || r.Route.Id == t.Route) ? 1 : R.PasstZu(er, b.Hoehe, r is { Bigwall: true }, r is { Route.Eis: > 0 });
    private double PasstZuIhm(int wer, Denkstand k, Bergblick b, Routenblick? r) => PasstZuIhm(k, Arten(wer, k), b, r);
    /// <summary>Gibt es an diesem Berg etwas für ihn, das auch zu diesem Ziel gehört?</summary>
    private bool BergFuerIhn(Kletterart er, Bergblick b, Zielsuche s) => b.Abenteuer || Routen(b.Id).Any(r => r.Stufe >= s.StufeAb && r.Route.Fels >= s.FelsAb && r.Route.Hoehenmeter >= s.HmAb && ((s.Wie & Zielart.Neu) == 0 || !r.Route.Bekannt) && R.PasstZu(er, b.Hoehe, r.Bigwall, r.Route.Eis > 0) > 0);

    /// <summary>Führt sein Lebenstraum in eine fremde Art, gehört auch der Weg dorthin dazu, also etwa ein Siebentausender vor dem Everest. ANNAHME</summary>
    private Kletterart Traumart(Denkstand k)
    {
        if (k.Traum is not { } t || !R.GibtZiel(t.Nr)) return 0; var z = R.Ziel(t.Nr); var s = z.Suche; if (!s.AmBerg || s.Abenteuer.Length > 0) return 0;
        return ((t.Berg.Length > 0 ? R.Berg(t.Berg).Hoehe : Math.Max(s.HoeheAb, z.Hoehe)) >= R.HoheAb ? Kletterart.Hoehe : 0) | ((z.ErsteMale & Erstmal.Bigwall) != 0 || s.FelsAb >= 6 && s.HmAb >= 500 ? Kletterart.Wand : 0);
    }
}
