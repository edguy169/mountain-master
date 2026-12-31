namespace MountainMaster.Kern.Karriere.Leute;

/// <summary>Wen jemand schon kennt, wenn er in die Welt kommt (P204): einen festen Partner, eine kleine Truppe und Bekannte. Vertrauen und Sympathie gehören Thema 3 und gehen über dessen Anschluss.</summary>
public sealed partial class Leutethema
{
    public double Charakterpunkte(int a, int b) => R.Paarpunkte(Wer(a), Wer(b), 1, -2);
    /// <summary>Alle Themen sind so weit, jetzt darf man sie bitten.</summary>
    private void WeltFertig()
    {
        _neu = false;
        foreach (var (a, b, was) in _verwandt) VerbindeVerwandte(a, b, was);
        _verwandt.Clear();
        KenntSichAmAnfang();
        AusDerKindheit();
        ErfolgeEintragen();
        PlaneStartexpeditionen();
    }

    /// <summary>Zwei kennen sich so gut. Wer sich schon besser kennt, bei dem bleibt es.</summary>
    private void Kennen(int a, int b, double vertrauen, double sympathie)
    {
        bool neu = !K.Beziehungen.Kennt(a, b);
        if (neu || !K.Beziehungen.Kennt(b, a)) K.Beziehungen.LerntKennen(a, b, Kennenlernort.VonFrueher);
        foreach (var (x, y) in new[] { (a, b), (b, a) })
        {
            double v = vertrauen - K.Beziehungen.Vertrauen(x, y), s = sympathie - K.Beziehungen.Sympathie(x, y);
            if (!neu) (v, s) = (Math.Max(0, v), Math.Max(0, s));
            if (v != 0 || s != 0) K.Beziehungen.Aendere(x, y, v, s);
        }
    }

    private void Partnerschaft(int a, int b)
    {
        Kennen(a, b, R.Partner.V, R.Partner.S);
        _person[a].Partner = b; _person[b].Partner = a;
        K.Kern.Seilpartner.BeginneFest(a, b);
    }

    private static int Beste(Kletterer k) { int b = 0; foreach (byte w in k.Koennen) if (w > b) b = w; return b; }
    /// <summary>So viele Freunde hat er am Anfang, der Partner zählt mit.</summary>
    private int Truppengroesse(Kletterer k, int alter) => (alter < 20 ? 2 : alter < 24 ? 3 : alter < 27 ? 4 : 5) + (k.Eigenschaften.Contains(R.Gesellig) ? 1 : 0) - (k.Eigenschaften.Contains(R.Verschlossen) ? 1 : 0);
    private double Partnerchance(Kletterer k) => k.Eigenschaften.Contains(R.Unabhaengig) || k.Eigenschaften.Contains(R.Verschlossen) ? R.PartnerEinzelgaenger : R.PartnerNormal;
    private int Block(Kletterer k) => R.Block(k.Land, k.Heimat, K.Heute.Year);

    // ---- Alle auf einmal am 1. Januar 1963 --------------------------------------------------------------------------------------------------------

    private void KenntSichAmAnfang()
    {
        var kennt1963 = new HashSet<string>(StringComparer.Ordinal);
        foreach (var p in K.Regeln.Daten["beziehungen_1963"].GetProperty("paare").EnumerateArray()) { kennt1963.Add(p.GetProperty("a").GetString()!); kennt1963.Add(p.GetProperty("b").GetString()!); }
        var nach = new Dictionary<string, int>(StringComparer.Ordinal); foreach (var p in K.Bestand.Lebende) nach.TryAdd(p.Name, p.Nummer);
        // Eine feste Seilschaft unter den Vorgefertigten bleibt eine
        foreach (var p in K.Regeln.Daten["beziehungen_1963"].GetProperty("paare").EnumerateArray())
            if (p.GetProperty("was").GetString()!.Contains("feste Seilschaft", StringComparison.Ordinal) && nach.TryGetValue(p.GetProperty("a").GetString()!, out int x) && nach.TryGetValue(p.GetProperty("b").GetString()!, out int y)) Partnerschaft(x, y);
        bool Vorgefertigte(Kletterer k) => K.Regeln.Figuren.ContainsKey(k.Name);
        var alle = K.Bestand.Lebende.Select(p => p.Kletterer).Where(k => !HatKindheit || k.Nummer != K.Spieler && k.Nummer != _freund).ToArray();
        // Partner und Truppe bekommt, wer selbst klettert. Die Vorgefertigten haben ihre Leute schon, außer sie kennen noch niemanden
        var w = alle.Where(k => K.Bestand[k.Nummer].Art == Personenart.Kletterer && !(Vorgefertigte(k) && kennt1963.Contains(k.Name))).ToArray();
        int n = w.Length;
        var alter = w.Select(k => k.Alter(K.Heute)).ToArray(); var beste = w.Select(Beste).ToArray(); var block = w.Select(Block).ToArray();
        var kand = new List<(bool Weit, double Wert, int I, int J, double Passt)>(n * 40);
        for (int i = 0; i < n; i++)
            for (int j = 0; j < i; j++)
            {
                if (block[i] != block[j] || Math.Abs(beste[i] - beste[j]) > R.KoennenAbstand || Math.Abs(alter[i] - alter[j]) > R.AlterAbstand) continue;
                double km = R.Orte.Km(w[i].Heimat, w[j].Heimat), s = R.Passung(w[i], w[j], km); bool weit = km > R.Umkreis;
                if (s >= R.Mindestens - (weit ? 3 : 0)) kand.Add((weit, -(s + Wuerfel.Random() * .5), i, j, s));
            }
        kand.Sort((x, y) => x.Weit != y.Weit ? x.Weit.CompareTo(y.Weit) : x.Wert != y.Wert ? x.Wert.CompareTo(y.Wert) : x.I != y.I ? x.I.CompareTo(y.I) : x.J.CompareTo(y.J));
        var partner = new int[n]; Array.Fill(partner, -1);
        for (int i = 0; i < n; i++) if (_person[w[i].Nummer].Partner != 0) partner[i] = -2;
        var will = w.Select(k => Wuerfel.Random() < Partnerchance(k)).ToArray();
        foreach (var (_, _, i, j, _) in kand) if (will[i] && will[j] && partner[i] == -1 && partner[j] == -1) (partner[i], partner[j]) = (j, i);
        var truppe = new HashSet<int>[n]; for (int i = 0; i < n; i++) truppe[i] = new();
        var platz = w.Select((k, i) => Truppengroesse(k, alter[i]) - (partner[i] == -1 ? 0 : 1)).ToArray();
        foreach (var (weit, _, i, j, s) in kand)
        {
            if (weit || s < R.Mindestens || partner[i] == j) continue;
            if (truppe[i].Count < platz[i] && truppe[j].Count < platz[j]) { truppe[i].Add(j); truppe[j].Add(i); }
        }
        // Wer in der Gegend nicht genug findet, bekommt Freunde von weiter weg, auch aus anderen Ländern
        foreach (int i in Wuerfel.Sample(Enumerable.Range(0, n).ToArray(), n))
            while (truppe[i].Count + (partner[i] >= 0 ? 1 : 0) < (alter[i] < 24 ? 1 : 2))
            {
                int best = -1; double wert = double.NegativeInfinity;
                for (int j = 0; j < n; j++)
                {
                    if (j == i || partner[i] == j || truppe[i].Contains(j) || block[i] != block[j] || Math.Abs(beste[i] - beste[j]) > R.KoennenAbstand || Math.Abs(alter[i] - alter[j]) > R.AlterAbstand) continue;
                    double s = R.Passung(w[i], w[j], R.Orte.Km(w[i].Heimat, w[j].Heimat)) + Fest("freund", w[i].Nummer * 3001 + w[j].Nummer) * .5;
                    if (s > wert) (best, wert) = (j, s);
                }
                if (best < 0) break;
                truppe[i].Add(best); truppe[best].Add(i);
            }

        // Bekannte, auch aus dem Ausland, Alter und Können sind dabei egal
        var voll = alle.ToDictionary(k => k.Nummer, k => Bekanntenzahl(k)); var hat = alle.ToDictionary(k => k.Nummer, _ => new HashSet<int>());
        for (int i = 0; i < n; i++) { foreach (int j in truppe[i]) hat[w[i].Nummer].Add(w[j].Nummer); if (partner[i] >= 0) hat[w[i].Nummer].Add(w[partner[i]].Nummer); }
        var zahl = alle.ToDictionary(k => k.Nummer, _ => 0); var paare = new List<(int A, int B)>();
        foreach (int i in Wuerfel.Sample(Enumerable.Range(0, alle.Length).ToArray(), alle.Length))
        {
            var a = alle[i];
            for (int v = 0; v < voll[a.Nummer] * 3 && zahl[a.Nummer] < voll[a.Nummer]; v++)
                if (Bekannter(Wuerfel, a, j => zahl.TryGetValue(j, out int z) && z < voll[j] && !hat[a.Nummer].Contains(j)) is { } b) { hat[a.Nummer].Add(b); hat[b].Add(a.Nummer); zahl[a.Nummer]++; zahl[b]++; paare.Add((a.Nummer, b)); }
        }
        // Die engsten zuletzt, dann kennt er sie sicher
        foreach (var (a, b) in paare) Kennen(a, b, R.Bekannte.V, R.Bekannte.S);
        for (int i = 0; i < n; i++) foreach (int j in truppe[i].Order()) if (j < i) Kennen(w[i].Nummer, w[j].Nummer, R.Truppe.V, R.Truppe.S);
        for (int i = 0; i < n; i++) if (partner[i] >= 0 && partner[i] < i) Partnerschaft(w[i].Nummer, w[partner[i]].Nummer);
    }

    /// <summary>Einer je Jahr seit dem 18. Geburtstag, höchstens 15.</summary>
    private int Bekanntenzahl(Kletterer k) => Math.Clamp(k.Alter(K.Heute) - 18, 1, R.BekannteHoechstens);

    /// <summary>Halb aus der Gegend, viele von Touren bis 2.000 km weit weg und jeder Zehnte aus der ganzen Welt. null, wenn sich gerade niemand findet.</summary>
    private int? Bekannter(Zufall r, Kletterer a, Func<int, bool> geht)
    {
        int woher = r.Choices(new[] { 0, 1, 2 }, R.Herkunft)[0], block = Block(a);
        if (woher == 0)
        {
            var nah = Nachbarn(a.Heimat);
            for (int i = 0; i < 12 && nah.Count > 0; i++) { int j = r.Choice(nah); if (j != a.Nummer && Block(Wer(j)) == block && geht(j)) return j; }
            return null;
        }
        for (int i = 0; i < 60 && _alle.Count > 0; i++)
        {
            int j = r.Choice(_alle);
            if (j != a.Nummer && Block(Wer(j)) == block && (woher == 2 || R.Orte.Km(a.Heimat, Wer(j).Heimat) <= 2000) && geht(j)) return j;
        }
        return null;
    }

    private List<int> Nachbarn(string ort)
    {
        var l = new List<int>();
        foreach (string o in R.Orte.Nahe(ort)) if (_anOrt.TryGetValue(o, out var x)) l.AddRange(x);
        return l;
    }

    // ---- Einer, der später dazukommt ----------------------------------------------------------------------------------------------------------------

    /// <summary>Jeder Neue ab 1963 bekommt Partner, Truppe und Bekannte nach denselben Regeln, nur aus denen, die es schon gibt.</summary>
    private void ErsteKontakte(Kletterer k)
    {
        int alter = k.Alter(K.Heute), beste = Beste(k), block = Block(k), platz = Truppengroesse(k, alter);
        var nah = new List<(double Wert, int Wer)>(); var weit = new List<(double, int)>();
        void Pruefe(int j, List<(double, int)> l)
        {
            if (j == k.Nummer || K.Bestand[j].Art != Personenart.Kletterer) return;
            var b = Wer(j);
            if (Block(b) != block || Math.Abs(Beste(b) - beste) > R.KoennenAbstand || Math.Abs(b.Alter(K.Heute) - alter) > R.AlterAbstand) return;
            double s = R.Passung(k, b, R.Orte.Km(k.Heimat, b.Heimat));
            if (s >= R.Mindestens - (ReferenceEquals(l, weit) ? 3 : 0)) l.Add((-(s + Wuerfel.Random() * .5), j));
        }
        foreach (int j in Nachbarn(k.Heimat)) Pruefe(j, nah);
        // Von weiter weg schaut er sich nur ein paar an, nie die ganze Welt
        for (int i = 0; i < 80 && _alle.Count > 1; i++) { int j = Wuerfel.Choice(_alle); if (weit.All(x => x.Item2 != j) && nah.All(x => x.Wer != j)) Pruefe(j, weit); }
        nah.Sort(); weit.Sort();
        int partner = 0;
        if (_person[k.Nummer].Partner == 0 && Wuerfel.Random() < Partnerchance(k))
            foreach (var (_, j) in nah.Concat(weit)) if (_person.Finde(j) is { Partner: 0 } && !K.Regeln.Figuren.ContainsKey(Wer(j).Name)) { partner = j; break; }
        for (int i = 0, z = 0; i < Bekanntenzahl(k) * 3 && z < Bekanntenzahl(k); i++) if (Bekannter(Wuerfel, k, j => !K.Beziehungen.Kennt(k.Nummer, j)) is { } b) { Kennen(k.Nummer, b, R.Bekannte.V, R.Bekannte.S); z++; }
        int freunde = partner != 0 ? 1 : 0;
        foreach (var (_, j) in nah) if (freunde < platz && j != partner) { Kennen(k.Nummer, j, R.Truppe.V, R.Truppe.S); freunde++; }
        foreach (var (_, j) in weit) if (freunde < (alter < 24 ? 1 : 2) && j != partner) { Kennen(k.Nummer, j, R.Truppe.V, R.Truppe.S); freunde++; }
        if (partner != 0) Partnerschaft(k.Nummer, partner);
    }
}
