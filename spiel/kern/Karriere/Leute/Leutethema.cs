using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Leute;

/// <summary>
/// Thema 2, Leute (WM1.1 bis WM1.5): wer in der Welt ist, was er kann, wie es ihm geht und wann er stirbt. Die Teile stehen in eigenen Dateien, hier ist, was sie zusammenhält.
/// Niemand wird ständig durchgegangen. Jeder hat seine eigenen Anlässe: den Geburtstag, eine Fahrt, eine Verletzung (P343).
/// </summary>
public sealed partial class Leutethema : Thema, ILeute
{
    public override string Kennung => "leute";
    public override int Version => 1;

    private Leuteregeln R = null!;
    private Koerperregeln Koerperlich => K.Kern.Koerperregeln;
    private Angaben<Person> _person = null!;
    private Angaben<Lernstand> _lern = null!;
    private Angaben<Gesundheit> _krank = null!;
    private int Tag => K.Heute.DayNumber;

    protected override void Verbinde()
    {
        R = Leuteregeln.Von(K.Regeln, K.Kern.Anlage);
        _person = NeueAngaben("person", (Person p) => p.Schreibe(), Person.Lies);
        _lern = NeueAngaben("lernen", (Lernstand l) => l.Schreibe(), Lernstand.Lies);
        _krank = NeueAngaben("gesundheit", (Gesundheit g) => g.Schreibe(), Gesundheit.Lies);
        Auf<WeltSteht>(_ => WeltFertig());
        Auf<Gestorben>(IstTot);
        Auf<Geburtstag>(m => { HoleNach(m.Wer); Verschleisst(m.Wer, m.Alter); Altere(m.Wer, m.Alter); });
        VerbindeNachwuchs();
        VerbindeLernen();
        VerbindeRueckblick();
        VerbindeGesundheit();
        VerbindeUmzug();
        VerbindeKinder();
        VerbindeKindheit();
    }

    protected override void NeueWelt()
    {
        PlaneNeue(K.Heute.Year);
        PlaneSpaetereFiguren();
        if (_neu) Melde(new WeltSteht());
    }

    /// <summary>Wen Thema 2 selbst in die Welt bringt, hat seine Angaben schon. Alle anderen, etwa der Spieler, bekommen sie hier.</summary>
    protected override void Kommt(Mensch p)
    {
        if (_person.Finde(p.Nummer) is null) _person[p.Nummer] = new Person { Rolle = p.Art switch { Personenart.Organisator => Leuterolle.Organisator, Personenart.Gast => Leuterolle.Gast, Personenart.Legende => Leuterolle.Legende, _ => Leuterolle.Kletterer } };
        _person[p.Nummer].Gerechnet = Tag;
        _lern[p.Nummer] = Anfangsform(p.Nummer);
        InsVerzeichnis(p.Kletterer); VerschleissVonFrueher(p.Kletterer);
    }

    protected override void Lies(JsonObject teil)
    {
        LiesKinder(teil); LiesNachwuchs(teil); LiesFahrten(teil); LiesGeuebt(teil); LiesKindheit(teil); LiesAlltag(teil);
        foreach (var p in K.Bestand.Lebende) InsVerzeichnis(p.Kletterer);
    }
    protected override void Schreibe(JsonObject teil) { SchreibeKinder(teil); SchreibeNachwuchs(teil); SchreibeFahrten(teil); SchreibeGeuebt(teil); SchreibeKindheit(teil); SchreibeAlltag(teil); }

    // ---- Wer wo wohnt, zum Nachschlagen ohne alle durchzugehen ------------------------------------------------------------------------

    private readonly Dictionary<string, List<int>> _anOrt = new(StringComparer.Ordinal);
    /// <summary>Alle Lebenden nach Nummer, um jemanden zufällig herauszugreifen.</summary>
    private readonly List<int> _alle = new();

    private void InsVerzeichnis(Kletterer k)
    {
        if (!_anOrt.TryGetValue(k.Heimat, out var l)) _anOrt[k.Heimat] = l = new();
        Hinein(l, k.Nummer); Hinein(_alle, k.Nummer);
    }
    private static void Hinein(List<int> l, int nr) { int i = l.BinarySearch(nr); if (i < 0) l.Insert(~i, nr); }
    private static void Hinaus(List<int> l, int nr) { int i = l.BinarySearch(nr); if (i >= 0) l.RemoveAt(i); }

    // ---- Einfache Fragen ------------------------------------------------------------------------------------------------------------------

    private Kletterer Wer(int nr) => K.Bestand[nr].Kletterer;
    private bool Hat(Kletterer k, string code) => K.Kern.Eigenschaften.Finde(code) is { } e && k.Hat(e);

    public Leuterolle Rolle(int wer) => _person.Finde(wer)?.Rolle ?? Leuterolle.Kletterer;
    public string Stelle(int wer) => _person.Finde(wer)?.Stelle ?? "";
    public string Berufsvorgabe(int wer) => _person.Finde(wer)?.Beruf ?? "";
    public Karrierestand StandAmAnfang(int wer) => _person.Finde(wer)?.Stand ?? Karrierestand.Aktiv;
    public int PartnerAmAnfang(int wer) => _person.Finde(wer)?.Partner ?? 0;
    public int Elternteil(int wer) => _person.Finde(wer)?.Eltern ?? 0;
    public IReadOnlyList<int> Eltern(int wer) => _person.Finde(wer) is { Eltern: > 0 } p ? p.Eltern2 > 0 ? new[] { p.Eltern, p.Eltern2 } : new[] { p.Eltern } : Array.Empty<int>();
    public void IstKindVon(int wer, int elternteil) { if (_person.Finde(wer) is { } p) p.Eltern = elternteil; }
    public void VergissKinder(int wer) { K.Vormerkliste.StreicheAlle("leute/kind", wer); _kinder.RemoveAll(k => k.Eltern == wer); }
    /// <summary>Die Freunde und Mentoren aus der Kindheit gehörten zum alten Spieler.</summary>
    protected override void SpielerWechselt(int alt, bool kannteWelt) => (_freund, _mentor, _mentor2) = (0, 0, 0);

    /// <summary>Klettert er überhaupt noch selbst? Gesund muss er dafür nicht sein.</summary>
    private bool Klettert(int wer) => K.Bestand.Finde(wer) is { Lebt: true, Art: Personenart.Kletterer or Personenart.Hochtraeger } && Rolle(wer) is Leuterolle.Kletterer or Leuterolle.Organisator && K.Ruhm.Stand(wer) != Karrierestand.Rente;

    public bool KannLos(int wer, DateOnly tag) => KannKlettern(wer) || KrankBis(wer) is { } bis && (bis <= tag || wer == K.Spieler && DarfTrotzdem(wer, tag.DayNumber));
    public bool KannKlettern(int wer) => K.Bestand.Finde(wer) is { Lebt: true } && Klettert(wer) && K.Bestand.Alter(wer) >= 14 && K.Beziehungen.Babypause(wer) is null && (KrankBis(wer) is null || wer == K.Spieler && DarfTrotzdem(wer));

    // ---- Tod --------------------------------------------------------------------------------------------------------------------------------

    public void Stirbt(int wer, Todesart art, string ziel = "", Todesursache ursache = Todesursache.Keine, DateOnly? am = null)
    {
        if (!K.Bestand.IstGestorben(wer, am)) return;
        Melde(new Gestorben(wer, art, ziel, ursache));
        if (K.SpielerLebt && K.Beziehungen.Kennt(K.Spieler, wer)) K.Halte(Anhaltegrund.UnfallBeiFreunden, wer);
    }

    private void IstTot(Gestorben m)
    {
        var k = Wer(m.Wer);
        if (_anOrt.TryGetValue(k.Heimat, out var l)) Hinaus(l, m.Wer);
        Hinaus(_alle, m.Wer);
        Trauern(m);
        var p = _person.Finde(m.Wer);
        if (p is { Partner: > 0 and var x } && _person.Finde(x) is { } y && y.Partner == m.Wer) y.Partner = 0;
        if (p is not null) StelleIstFrei(p, k.Land);
        _lern.Entferne(m.Wer); _krank.Entferne(m.Wer); _geuebt.Remove(m.Wer);
        // Wessen Kind er war, bleibt stehen, denn danach fragt noch die Geschichte. Alles andere braucht niemand mehr
        if (p is not { Eltern: > 0 }) _person.Entferne(m.Wer);
    }
}
