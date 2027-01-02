using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Beziehungen;

/// <summary>Was einer von einem anderen hält. Gerechnet in Hundertsteln, damit eine geladene Welt genauso weitergeht.</summary>
internal sealed class Kontakt
{
    public int Wer;
    public double Vertrauen = 50, Sympathie = 50;
    /// <summary>So viel der Sympathie kommt nie zurück, weil durch ihn jemand gestorben ist.</summary>
    public double Immer;
    /// <summary>Der Tag, an dem die Sympathie so war. Darunter steigt sie seitdem von selbst wieder.</summary>
    public int Am;
}

/// <summary>Was jemand über andere im Kopf hat, nach Nummer sortiert.</summary>
internal sealed class Adressbuch
{
    public readonly List<Kontakt> Leute = new();

    private int Stelle(int wer)
    {
        int a = 0, b = Leute.Count - 1;
        while (a <= b) { int m = (a + b) >> 1, w = Leute[m].Wer; if (w == wer) return m; if (w < wer) a = m + 1; else b = m - 1; }
        return ~a;
    }
    public Kontakt? Finde(int wer) { int i = Stelle(wer); return i < 0 ? null : Leute[i]; }
    public Kontakt Nimm(int wer) { int i = Stelle(wer); if (i >= 0) return Leute[i]; var k = new Kontakt { Wer = wer }; Leute.Insert(~i, k); return k; }
    public void Vergiss(int wer) { int i = Stelle(wer); if (i >= 0) Leute.RemoveAt(i); }

    private const long Mal = 20000;
    public JsonNode Schreibe()
    {
        var a = new JsonArray();
        foreach (var k in Leute)
        {
            a.Add((JsonNode)k.Wer); a.Add((JsonNode)((long)Math.Round(k.Vertrauen * 100) * Mal + (long)Math.Round(k.Sympathie * 100)));
            if (k.Sympathie < 50 || k.Immer > 0) a.Add((JsonNode)new JsonArray(k.Am, k.Immer));
        }
        return a;
    }
    public static Adressbuch Lies(JsonNode n)
    {
        var b = new Adressbuch(); var a = n.AsArray();
        for (int i = 0; i < a.Count; i++)
        {
            var k = new Kontakt { Wer = a[i]!.GetValue<int>() }; long w = a[++i]!.GetValue<long>();
            (k.Vertrauen, k.Sympathie) = (w / Mal / 100.0, w % Mal / 100.0);
            if (i + 1 < a.Count && a[i + 1] is JsonArray x) { (k.Am, k.Immer) = (x[0]!.GetValue<int>(), x[1]!.GetValue<double>()); i++; }
            b.Leute.Add(k);
        }
        return b;
    }
}

/// <summary>Was zwei zusammen erlebt haben. Gibt es erst, wenn mehr war als sich zu kennen.</summary>
/// <summary>Was Wer über Zu gehört hat.</summary>
internal sealed record Gehoert(int Fahrt, int Wer, int Zu, int Von, double V, double S, int Am, int[] Anders)
{
    public JsonNode Schreibe() => new JsonArray(new JsonNode?[] { Fahrt, Wer, Zu, Von, V, S, Am }.Concat(Anders.Select(x => (JsonNode?)x)).ToArray());
    public static Gehoert Lies(JsonArray n) { int Z(int i) => n[i]!.GetValue<int>(); return new(Z(0), Z(1), Z(2), Z(3), n[4]!.GetValue<double>(), n[5]!.GetValue<double>(), Z(6), n.Skip(7).Select(x => x!.GetValue<int>()).ToArray()); }
}

internal sealed class Paar
{
    public Freundschaft Stufe = Freundschaft.Bekannter;
    /// <summary>Touren zusammen, und wie viele davon am selben Seil.</summary>
    public int Touren, AmSeil;
    /// <summary>Gute Anlässe in halben, denn jeder der beiden sieht ihn für sich.</summary>
    public int Halbe;
    /// <summary>Tag der ersten und der letzten Tour.</summary>
    public int Erste, Letzte;
    /// <summary>Verwandt (P203).</summary>
    public bool Familie;
    /// <summary>Auf so vielen Touren kam die Fähigkeit vor, je zwei Bit und höchstens drei (P305).</summary>
    public int Kam;
    /// <summary>Was der mit der kleineren Nummer am anderen gemerkt hat, und umgekehrt (P305).</summary>
    public List<byte> MerktA = new(), MerktB = new();
    public int Gute => Halbe / 2;
    public int Erlebt => Touren + Gute;

    public int KamVor(int f) => Kam >> 2 * f & 3;
    public void KommtVor(int f, int mal = 1) { int n = Math.Min(3, KamVor(f) + mal); Kam = Kam & ~(3 << 2 * f) | n << 2 * f; }

    public JsonNode Schreibe(int a, int b)
    {
        var n = new JsonArray(a, b, (int)Stufe + (Familie ? 8 : 0), Touren, AmSeil, Halbe, Erste, Letzte, Kam); static JsonArray L(List<byte> l) => new(l.Select(x => (JsonNode?)(int)x).ToArray()); if (MerktA.Count + MerktB.Count > 0) { n.Add((JsonNode?)L(MerktA)); n.Add((JsonNode?)L(MerktB)); } return n;
    }
    public static (int, int, Paar) Lies(JsonNode n)
    {
        int Z(int i) => n[i]!.GetValue<int>();
        List<byte> L(int i) => n.AsArray().Count > i ? n[i]!.AsArray().Select(x => (byte)x!.GetValue<int>()).ToList() : new(); return (Z(0), Z(1), new Paar { MerktA = L(9), MerktB = L(10), Stufe = (Freundschaft)(Z(2) & 7), Familie = (Z(2) & 8) != 0, Touren = Z(3), AmSeil = Z(4), Halbe = Z(5), Erste = Z(6), Letzte = Z(7), Kam = Z(8) });
    }
}

/// <summary>Gegen wen jemand schon verloren hat (P130).</summary>
internal sealed class Niederlagen
{
    public readonly List<(int Gegen, double Punkte, int Am)> Liste = new();
    public JsonNode Schreibe() => new JsonArray(Liste.SelectMany(x => new JsonNode?[] { x.Gegen, x.Punkte, x.Am }).ToArray());
    public static Niederlagen Lies(JsonNode n)
    {
        var l = new Niederlagen(); foreach (var t in n.AsArray().Chunk(3)) l.Liste.Add((t[0]!.GetValue<int>(), t[1]!.GetValue<double>(), t[2]!.GetValue<int>())); return l;
    }
}

/// <summary>Woraus sein Ruf als Partner entsteht (P130).</summary>
internal sealed class Rufstand
{
    public int GuteTouren, Geleitet, Zurueckgelassen;
    /// <summary>Tag, seit dem er kein Wort gebrochen hat, 0 nie eines gebrochen.</summary>
    public int Bruch;
    /// <summary>Tag, seit dem er seine Touren ohne eigene Schuld leitet, danach zählen sie neu.</summary>
    public readonly List<int> Ruecksichtslos = new(), Egoistisch = new();

    public JsonNode Schreibe()
    {
        var a = new JsonArray(GuteTouren, Geleitet);
        if (Zurueckgelassen + Bruch + Ruecksichtslos.Count + Egoistisch.Count > 0) { a.Add((JsonNode)Zurueckgelassen); a.Add((JsonNode)Bruch); a.Add((JsonNode)new JsonArray(Ruecksichtslos.Select(x => (JsonNode?)x).ToArray())); a.Add((JsonNode)new JsonArray(Egoistisch.Select(x => (JsonNode?)x).ToArray())); }
        return a;
    }
    public static Rufstand Lies(JsonNode n)
    {
        var r = new Rufstand { GuteTouren = n[0]!.GetValue<int>(), Geleitet = n[1]!.GetValue<int>() };
        if (n.AsArray().Count > 2) { (r.Zurueckgelassen, r.Bruch) = (n[2]!.GetValue<int>(), n[3]!.GetValue<int>()); foreach (var x in n[4]!.AsArray()) r.Ruecksichtslos.Add(x!.GetValue<int>()); foreach (var x in n[5]!.AsArray()) r.Egoistisch.Add(x!.GetValue<int>()); }
        return r;
    }
}
