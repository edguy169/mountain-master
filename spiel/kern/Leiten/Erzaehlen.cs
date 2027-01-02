using System.Text.Json;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Leiten;

/// <summary>Wie viel jemand über einen Berg erzählt (P238).</summary>
public enum Erzaehlt : byte
{
    /// <summary>Nicht einmal, was einen umbringen kann.</summary>
    Nichts,
    NurToedliches,
    /// <summary>Nur Tödliches, mehr gibt es im Tausch: Er darf mit oder erfährt etwas über ein anderes Ziel.</summary>
    ToedlichesRestImTausch,
    Alles,
}

/// <summary>Was man sich über einen Berg erzählt und was es an der eigenen Schätzung ändert (P238, Vorlage erzaehlen_probe.py). Ob einer lügt, entscheiden die unfairen Tricks (P240), hier steht nur, wie eine Lüge aussieht und wann sie auffällt.</summary>
public sealed class Erzaehlregeln
{
    private readonly double _sympathie, _enge, _engste, _glaubt, _schwerer, _erkannt; private readonly Wesen _nurEnge;

    public Erzaehlregeln(JsonElement d)
    {
        var a = d.GetProperty("wer_erzaehlt_was"); _sympathie = a.GetProperty("sympathie_ab").GetDouble(); _enge = a.GetProperty("enge_freunde_ab").GetDouble(); _nurEnge = a.GetProperty("nur_enge_freunde").EnumerateArray().Aggregate(Wesen.Keines, (w, y) => w | Wesenszuege.NachName(y.GetString()!));
        a = d.GetProperty("spanne"); _engste = a.GetProperty("engste_vom_hoerensagen").GetDouble(); _glaubt = a.GetProperty("passt_nichts_zusammen").GetProperty("glaubt_ihm_ab_vertrauen").GetDouble();
        a = d.GetProperty("luegen"); _schwerer = a.GetProperty("punkte_schwerer").GetDouble(); _erkannt = a.GetProperty("erkannt_ab_abweichung").GetDouble();
    }

    /// <param name="hatDortSelbstEtwasVor">Er will dort selbst etwas als Erster schaffen.</param>
    /// <param name="imTausch">Man nimmt ihn mit oder erzählt ihm etwas über ein anderes Ziel.</param>
    public Erzaehlt WasErSagt(Person gefragt, double sympathie, bool hatDortSelbstEtwasVor = false, bool imTausch = false) =>
        hatDortSelbstEtwasVor ? imTausch ? Erzaehlt.Alles : gefragt.Wesen.Hat(Wesen.Gefuehlskalt) ? Erzaehlt.Nichts : Erzaehlt.ToedlichesRestImTausch
        : sympathie >= (gefragt.Wesen.Hat(_nurEnge) ? _enge : _sympathie) ? Erzaehlt.Alles : Erzaehlt.NurToedliches;

    /// <summary>Die neue Schätzung: übrig bleibt, was zu beiden passt. Vom Hörensagen wird sie nie enger als eine ziemlich sichere Meinung.</summary>
    /// <param name="eigene">null heißt, er weiß noch gar nichts.</param>
    public (double Von, double Bis) Neu((double Von, double Bis)? eigene, (double Von, double Bis) seine, double vertrauen)
        => eigene is not { } e ? seine : Passt(e, seine, vertrauen >= _glaubt, _engste);

    /// <summary>Passt nichts zusammen, gilt seine nur, wenn man ihm glaubt. Enger als <paramref name="engste"/> wird es nie.</summary>
    internal static (double Von, double Bis) Passt((double Von, double Bis) e, (double Von, double Bis) seine, bool glaubt, double engste)
    {
        double a = Math.Max(e.Von, seine.Von), b = Math.Min(e.Bis, seine.Bis);
        if (a > b) return glaubt ? seine : e;
        if (b - a < engste) { double m = (a + b) / 2; a = m - engste / 2; b = m + engste / 2; }
        return (a, b);
    }

    /// <summary>So klingt die Lüge von einem, der einen fernhalten will: zwei Punkte schwerer, als er glaubt.</summary>
    public (double Von, double Bis) Gelogen((double Von, double Bis) glaubt) => (glaubt.Von + _schwerer, glaubt.Bis + _schwerer);

    /// <summary>War es eine Lüge und kein Irrtum? Nur wenn er selbst dort war und trotzdem zwei Punkte oder mehr danebenlag.</summary>
    /// <param name="wahr">Was man später selbst dort gesehen hat.</param>
    public bool WarGelogen((double Von, double Bis) gesagt, double wahr, bool warSelbstDort) => warSelbstDort && Math.Max(gesagt.Von - wahr, wahr - gesagt.Bis) >= _erkannt;

    /// <summary>Er erzählt, und der andere trägt es in seine eigene Karte ein, alles eine Stufe ungenauer (P168). Vom Rest nennt er nur Felder, die ihm lebensgefährlich vorkommen.</summary>
    /// <param name="toedlich">Hält der Erzähler dieses Feld für lebensgefährlich?</param>
    public static void Weitererzaehlen(EigeneKarte wem, EigeneKarte wer, Erzaehlt wieViel, Func<int, bool> toedlich, double? vertrauen = null)
    {
        if (wieViel == Erzaehlt.Nichts) return;
        if (wieViel == Erzaehlt.Alles) { wem.ErzaehltVon(wer, vertrauen: vertrauen); return; }
        for (int f = 0; f < wer.Berg.N; f++) if ((int)wer.Gefahr(f) > 1 && toedlich(f)) wem.Lerne(new[] { f }, 0, (int)wer.Gefahr(f) - 1, false);
    }
}
