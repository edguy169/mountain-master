using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Geld;

/// <summary>
/// Thema 6, Geld (WM5.1 bis WM5.4). Hier steht, wie es sich mit dem Rest der Welt verbindet und wer beim Start was hat. Konto, Beruf, Urlaub, Haushalt, Ausrüstung und Geldgeber haben eigene Dateien.
/// Regeln und Preise sind für alle gleich (P145). Beim Spieler steht jede Buchung einzeln da, bei den anderen eine feste Summe im Monat, und gerechnet wird erst, wenn jemand fragt.
/// </summary>
public sealed partial class Geldthema : Thema, IGeld
{
    public override string Kennung => "geld";
    public override int Version => 1;

    private static readonly ConditionalWeakTable<Karriereregeln, Geldregeln> Fertige = new();
    internal static Geldregeln Regeln(Karriereregeln r, Anlage anlage) => Fertige.GetValue(r, x => new Geldregeln(x, anlage));
    /// <summary>Die Zahlen, einmal gelesen und für alle Welten desselben Kerns gleich.</summary>
    public Geldregeln R { get; private set; } = null!;
    private Angaben<Geldstand> _geld = null!;

    protected override void Verbinde()
    {
        R = Regeln(K.Regeln, K.Kern.Anlage);
        _geld = NeueAngaben("stand", (Geldstand g) => g.Schreibe(), Geldstand.Lies);
        Auf<Geburtstag>(m => { if (_geld.Finde(m.Wer) is not null) Jahresfrage(m.Wer); });
        Auf<MonatVorbei>(m => { if (K.SpielerLebt) SpielerMonat(m.Jahr, m.Monat); });
        VerbindeKonto(); VerbindeBeruf(); VerbindeUrlaub(); VerbindeFuehren(); VerbindeHaushalt(); VerbindeAusruestung(); VerbindeFahrt(); VerbindeGeber();
        VerbindeErbe();
        // Zuletzt, damit alle Teile noch wissen, wem etwas gehörte
        Auf<Gestorben>(m => _geld.Entferne(m.Wer));
    }

    partial void VerbindeHaushalt();
    partial void VerbindeAusruestung();
    partial void VerbindeFahrt();
    partial void VerbindeGeber();
    partial void KommtHaushalt(Mensch p, Geldstand g);
    partial void KommtAusruestung(Mensch p, Geldstand g);

    private Kletterer Wer(int wer) => K.Bestand[wer].Kletterer;
    private string Land(int wer) => R.Land(Wer(wer), K.Heute.Year);
    private bool ImSueden(int wer) => R.ImSueden(Wer(wer).Heimat);
    /// <summary>Beim Spieler wird jeden Monat einzeln gebucht, bei allen anderen nachgerechnet. Der alte und der neue tauschen.</summary>
    protected override void SpielerWechselt(int alt, bool kannteWelt) { _spieltSeit = K.Heute; foreach (var k in _geld.Finde(K.Spieler)?.Kredite ?? new()) k.Bezahlt = Monate(k.Seit, K.Heute); _buchungen.Clear(); _ratNein.Clear(); (_sorgeAm, _arbeitAm) = (0, 0); foreach (int w in new[] { alt, K.Spieler }) if (K.Bestand.Lebt(w)) Rechne(w, _geld[w]); }
    private bool IstSpieler(int wer) => wer == K.Spieler && wer != 0;
    /// <summary>Seit wann jede Buchung einzeln da steht. Davor kennt die Bank nur den heutigen Lohn.</summary>
    private DateOnly _spieltSeit = Karriereangaben.Beginn;

    /// <summary>Womit jemand anfängt, gewürfelt nach dem Beruf. Mit den Jahren hat man mehr gespart, und wo das Leben billig ist, entsprechend weniger (P158, RED3-K, R20).</summary>
    private int Gespart(Kletterer k, string beruf)
    {
        string land = R.Land(k, K.Heute.Year); var (von, bis) = R.Erspartes(R.Staatsland(land, K.Heute.Year) ? Berufe.Staat : beruf);
        return (int)Math.Round((int)Wuerfel.RandInt(von, bis) * R.SparfaktorAlter(k.Alter(K.Heute)) * R.Lebenskosten(land, K.Heute.Year));
    }
    /// <summary>Der Spieler hat sich am Anfang einen Beruf ausgesucht. Das Geld wird dafür gewürfelt wie bei allen anderen.</summary>
    public void BeginneMit(int wer, string beruf) { _ = K.Regeln.Beruf(beruf); BeginneMit(wer, beruf, 0); var g = _geld[wer]; g.Stand = Gespart(Wer(wer), g.Beruf); g.SchuldenSeit = null; Rechne(wer, g); }

    protected override void Kommt(Mensch p)
    {
        var g = new Geldstand { Seit = K.Heute };
        _geld[p.Nummer] = g;
        ErsterBeruf(p, g);
        g.Stand = Gespart(p.Kletterer, g.Beruf);
        foreach (var t in K.Leute.Vorgeschichte(p.Nummer)) g.WarSchwer = Math.Max(g.WarSchwer, t.Stufe);
        KommtHaushalt(p, g);
        KommtAusruestung(p, g);
        MerkeStufe(p.Nummer, g);
        // Was ihm im Monat bleibt, rechnet geld/anfang noch heute, denn Ruhm und Planung kennen ihn erst nach uns
    }
}
