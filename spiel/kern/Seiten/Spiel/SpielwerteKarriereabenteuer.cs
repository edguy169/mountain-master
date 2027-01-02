using MountainMaster.Kern.Abenteuer;
using MountainMaster.Kern.Karriere;

namespace MountainMaster.Kern.Seiten.Spiel;

// Ein Abenteuer ohne Klettern in der Karriere (F31): dieselben Seiten wie im einzelnen Abenteuer, nur stehen Ziel, Leute und Tag schon fest
public sealed partial class Spielwerte
{
    private string NimmAbenteuerfahrt(Karrierewelt k, Fahrt f)
    {
        var leute = f.Leute.Where(w => k.Bestand.Lebt(w) && !f.Geblieben.Contains(w)).OrderBy(w => w == k.Spieler ? 0 : 1).ToList(); _t = new Tourstand(); _gegend = null; _gegendVon = null;
        _z = new Zustand { Fahrt = f.Nr, Weltsaat = k.Saat, Art = ArtAbenteuer, Abenteuer = new() { Ziel = f.Ziel }, Berg = f.Ziel, Jahr = Spieljahr(k), Monat = k.Heute.Month, EndgueltigerTod = false, Bewaehrt = true, TeamGesehen = true, Leitet = leute.Contains(f.Leiter) ? f.Leiter : 0, Teams = { new TeamStand { Leute = leute } } }; return Seitennamen.Proviant;
    }

    /// <summary>Der Bericht ist gelesen: Die Welt zieht bis zum letzten Tag nach, und was geschah, steht im Lebenslauf.</summary>
    private string NachAbenteuer()
    {
        HebeAbenteuerAuf(); if (MeineFahrt is null) return KarriereAbgebrochen(); var tag = _t.Bericht!.Tag; if (Kw!.Heute < tag) Kw.FolgeDemBerg(tag); if (MeineFahrt is null) return KarriereAbgebrochen(); return KarriereZurueck();
    }
    private void HebeAbenteuerAuf()
    {
        if (_t.Bericht is not { } b || _t.Abenteuer is not { Bericht: not null } || Th is not { } th) return; var k = Karte;
        th.HebeAuf(new(_t.Ich, _z.Berg, _t.Beginn.DayNumber, Math.Max(b.Tag.DayNumber, _t.Beginn.DayNumber), Fmt.Fest(() => Abenteuerzeilen(k).Select(x => new[] { x!["name"]!.GetValue<string>(), x["wert"]!.GetValue<string>() })).ToArray(), As.Tagebuch.GroupBy(s => s.Tag).Select(g => (Fmt.Fest(() => Fmt.Tag(g.Key)), g.Select(s => new[] { Fmt.Fest(() => Fmt.Uhr((int)s.Uhr % 24)), Fmt.Fest(() => Abenteuererzaehler.Lies(_kern, k, s)) }).ToArray())).ToArray()));
    }
}
