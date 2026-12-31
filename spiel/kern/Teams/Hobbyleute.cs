namespace MountainMaster.Kern.AndereTeams;

/// <summary>Freizeitgruppen am Berg (P91). Es gibt sie nur für diese eine Tour, sie haben kein Talent und gehen nur bekannte Routen, die zu ihrem Können passen.</summary>
public static class Hobbyleute
{
    /// <summary>Was einer kann: ein Grundniveau, jede Fähigkeit zur Hälfte genau darauf, sonst eins daneben, dazu selten eine Stärke.</summary>
    public static byte[] Koennen(Teamregeln r, Zufall w)
    {
        int n = w.Choices(r.Niveau, r.NiveauAnteil)[0]; var k = new byte[Begriffe.AnzahlFaehigkeiten];
        for (int i = 0; i < k.Length; i++) { double u = w.Random(); k[i] = (byte)Math.Clamp(u < r.Genau ? n : u < r.Genau + r.Darunter ? n - 1 : n + 1, 1, r.Hoechstens); }
        if (n < r.StaerkeAb) return k;
        double s = w.Random(); int zahl = s < r.EineFuenf ? 1 : s < r.EineFuenf + r.ZweiFuenf ? 2 : 0; bool sechs = zahl == 0 && s < r.EineFuenf + r.ZweiFuenf + r.EineSechs; if (sechs) zahl = 1;
        if (zahl > 0) foreach (int i in w.Sample(Enumerable.Range(0, k.Length).ToArray(), zahl)) k[i] = (byte)(sechs ? 6 : 5);
        return k;
    }

    /// <summary>Passt die Route zu ihm? Wer vorgeht, ist der schwersten Stelle gewachsen, die anderen sind höchstens einen Punkt darunter. ANNAHME, das Konzept sagt nur, dass die Route zu ihrem Können passt. Der eine Punkt ist der, den man am Seil von oben mehr hat.</summary>
    public static bool Passt(byte[] koennen, int fels, int eis, bool vorn) { int d = vorn ? 0 : Teamwahl.HoechstensDarunter; return koennen[(int)Faehigkeit.Fels] >= fels - d && koennen[(int)Faehigkeit.Eis] >= eis - d; }

    /// <summary>Eine Gruppe für diese Route, der Erste geht vor. Jeder wird gewürfelt, bis die Route zu ihm passt. null, wenn es solche Hobbyleute nicht gibt.</summary>
    public static List<byte[]>? Gruppe(Teamregeln r, Zufall w, int fels, int eis)
    {
        int leute = (int)w.RandInt(r.LeuteVon, r.LeuteBis); var g = new List<byte[]>(leute);
        for (int i = 0; i < leute; i++) { byte[]? k = null; for (int versuch = 0; versuch < 20000 && k is null; versuch++) if (Koennen(r, w) is var x && Passt(x, fels, eis, i == 0)) k = x; if (k is null) return null; g.Add(k); }
        return g;
    }

    /// <summary>Jemand mit Namen und Charakter wie alle, aber mit diesem Können und ohne Talent.</summary>
    public static Kletterer Person(Anlage anlage, Kartei kartei, Zufall w, byte[] koennen, int jahr)
    {
        var n = NeuerKletterer.Gewuerfelt(anlage, kartei, w, jahr, wieAndere: true); if (w.Random() < Kern.Teams.Frauenanteil(jahr)) { n.Frau = true; if (!n.WuerfleName(w)) n.Frau = false; n.WuerfleAussehen(w); }
        var k = Kern.Teams.MitEigenemGesicht(anlage, n.Fertig(kartei, w), w); k.Koennen = koennen; k.Talent = Talentstufe.Niedrig; return k;
    }
}
