// Prüfer 4: dieselbe Figur, dieselbe Saat, einmal als Spieler, einmal als gewöhnlicher Kletterer
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Platzhalter;
using MountainMaster.Tests.Karriere;

public sealed class FragSeiten : SeitenPlatzhalter { public override bool FragtSpieler => true; }

public enum Art { Spieler, Anderer, Gefragt, Ohne }

public static class Gleich
{
    public static (Karrierewelt K, int Ich) Welt(Art art, int leute, long saat, Func<MountainMaster.Kern.Spielkern, int>? figur = null)
    {
        var kern = MountainMaster.Tests.KletterHilfe.Neu(saat);
        int ich = figur is null ? Figur.Neu(kern) : figur(kern);
        var themen = art == Art.Gefragt ? Themenwahl.Echt.Statt("seiten", () => new FragSeiten()) : Themenwahl.Echt;
        var k = kern.BeginneKarriere(new Karriereangaben(leute, ich, saat, themen));
        if (art == Art.Anderer) k.Spieler = 0;
        return (k, ich);
    }

    /// <summary>Einen Monat weiter. Wer gefragt wird, antwortet jeden Morgen mit dem Vorschlag.</summary>
    public static void Bis(Karrierewelt k, DateOnly bis, Dictionary<string, int>? fragen = null)
    {
        while (k.Heute < bis)
        {
            k.BisZu(k.Fragen.Offen.Count > 0 || k.Seiten.FragtSpieler ? k.Heute.AddDays(1) : bis);
            foreach (var f in k.Fragen.Offen.ToArray()) { if (fragen != null) fragen[f.Art] = fragen.GetValueOrDefault(f.Art) + 1; k.Fragen.Beantworte(f.Nr, f.Vorschlag); }
        }
    }

    public static List<(string Feld, string Wert)> Blick(Karrierewelt k, int x)
    {
        var l = new List<(string, string)>();
        void A(string n, Func<object?> f) { try { l.Add((n, f()?.ToString() ?? "-")); } catch (Exception e) { l.Add((n, "FEHLER " + e.GetType().Name)); } }
        var p = k.Bestand[x];
        A("lebt", () => p.Lebt ? "ja" : $"tot {p.Todestag}");
        A("krank bis", () => k.Leute.KrankBis(x));
        A("kann klettern", () => k.Leute.KannKlettern(x));
        A("Beruf", () => k.Geld.Beruf(x));
        A("Lohn", () => k.Geld.Lohn(x));
        A("Konto", () => k.Geld.Konto(x));
        A("Partner", () => k.Beziehungen.PartnerNummer(x));
        A("Kinder", () => k.Beziehungen.Kinder(x));
        A("Mentor", () => k.Beziehungen.Mentor(x));
        A("Bekannte", () => k.Beziehungen.Bekannte(x).Count);
        A("Ansehen", () => Math.Round(k.Ruhm.Ansehen(x), 2));
        A("Ruhm", () => Math.Round(k.Ruhm.Ruhm(x), 2));
        A("Lebenswerk", () => Math.Round(k.Ruhm.Lebenswerk(x), 2));
        A("Karriere", () => k.Ruhm.Stand(x));
        A("Bedeutung", () => k.Planung.Bedeutung(x));
        A("Traum", () => k.Planung.Lebenstraum(x)?.ToString());
        A("Ziele", () => string.Join(";", k.Planung.Ziele(x)));
        A("Wohnland", () => k.Leute.Wohnland(x));
        A("Fahrten", () => string.Join(" ", k.Fahrten.Von(x).Select(f => $"{f.Art.ToString()[0]}:{f.Ziel}:{f.Abreise:yyMM}:{f.Stand}{(f.Leiter == x ? ":L" : "")}")));
        A("Chronik", () => k.Ruhm.ChronikVon(x).Count);
        A("Touren", () => k.Ruhm.TourenVon(x).Count);
        A("Können", () => string.Join(",", Enumerable.Range(0, 10).Select(i => Math.Round(k.Leute.Koennen(x, (MountainMaster.Kern.Faehigkeit)i), 2))));
        return l;
    }
}
