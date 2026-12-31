using System.Text.Json;
using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Leute;

/// <summary>Kinder, die selbst klettern (P197), und wie man ihnen das Klettern beibringt (P200). Dass es sie gibt, sagt Thema 3.</summary>
public sealed partial class Leutethema
{
    /// <summary>Ein Kind des Spielers. Talent und Charakter stehen von Geburt an fest, nur sieht man sie nicht. Bei den anderen reicht ein Wurf mit 18.</summary>
    private sealed class Kindstand
    {
        /// <summary>Ist der Spieler der Vater und klettert die Mutter auch, steht hier ihre Nummer. Dann ist mit 18 bei ihr vorgemerkt.</summary>
        public int Mutter;
        public int Eltern, Nummer, Geboren, Stufen, Weitere, Gezwungen; public double Sympathie = 75; public bool Tochter; public string Name = "";
        public Talentstufe Talent; public Schwerpunkt Feld; public List<byte> Eigenschaften = new();
    }
    private readonly List<Kindstand> _kinder = new();

    private JsonElement Klettern => K.Regeln.Daten["kinder_klettern"];
    private JsonElement Kletterkind => K.Regeln.Daten["familie_npc"].GetProperty("kind_klettert");

    private void VerbindeKinder()
    {
        Auf<KindGeboren>(m => { if (!m.Zweiter) MerkeKind(m.Elternteil, m.Nummer, m.Tag, m.Anderer); else if (m.Elternteil == K.Spieler && K.Spieler != 0) Spielerkind(m.Elternteil, m.Nummer, m.Tag, m.Anderer); });
        Faellig("leute/kind", v => Wird18(v.Wer, (int)v.Zahl, v.Angabe.Length > 0 ? int.Parse(v.Angabe, System.Globalization.CultureInfo.InvariantCulture) : 0));
    }

    public void MerkeKind(int elternteil, int nummer, DateOnly geboren, int anderer = 0)
    {
        var tag = geboren.AddYears(18);
        if (tag < K.Heute || K.Bestand.Finde(elternteil) is null || _kinder.Any(k => k.Eltern == elternteil && k.Nummer == nummer)) return;
        Merke(tag, "leute/kind", elternteil, nummer, anderer > 0 ? anderer.ToString(System.Globalization.CultureInfo.InvariantCulture) : "", true);
        if (elternteil == K.Spieler) Spielerkind(elternteil, nummer, geboren, 0);
    }
    private void Spielerkind(int elternteil, int nummer, DateOnly geboren, int mutter)
    {
        if (_kinder.Any(k => k.Eltern == elternteil && k.Nummer == nummer)) return;
        var a = K.Kern.Anlage; var k = Wer(elternteil); string region = Startregeln.TalentRegion(k.Land, k.Namensliste);
        var kind = new Kindstand { Mutter = mutter, Eltern = elternteil, Nummer = nummer, Geboren = geboren.DayNumber, Tochter = Wuerfel.Random() < .5, Talent = Wuerfel.Choices(Enum.GetValues<Talentstufe>(), new double[] { 40, 30, 20, 9, 1 })[0], Feld = Kindfeld(k, region) };
        kind.Eigenschaften = a.Eigenschaften.Wuerfle(Wuerfel, region, kind.Feld);
        _kinder.Add(kind);
    }

    private Schwerpunkt Kindfeld(Kletterer eltern, string region) => Wuerfel.Random() < Kletterkind.GetProperty("schwerpunkt_wie_eltern").GetDouble() ? eltern.Schwerpunkt : K.Kern.Anlage.Eigenschaften.WuerfleSchwerpunkt(Wuerfel, region);

    // ---- Beibringen (P200) ----------------------------------------------------------------------------------------------------------------------------------

    private Kindstand? Findekind(int elternteil, int nummer) => _kinder.Find(k => k.Eltern == elternteil && k.Nummer == nummer);
    private int[] Stufen => Klettern.GetProperty("stufen").EnumerateArray().Select(s => s.GetProperty("ab").GetInt32()).ToArray();
    private int Alter(Kindstand k) { var g = DateOnly.FromDayNumber(k.Geboren); return K.Heute.Year - g.Year - ((K.Heute.Month, K.Heute.Day).CompareTo((g.Month, g.Day)) < 0 ? 1 : 0); }
    /// <summary>So viele Kinder schafft ein Erwachsener allein. Die Tour richtet sich nach dem Kind, das am wenigsten kann (P200).</summary>
    public int KinderJeErwachsenem(int elternteil, IReadOnlyList<int> nummern)
    {
        var l = nummern.Select(n => Findekind(elternteil, n)).OfType<Kindstand>().ToArray(); var s = Klettern.GetProperty("stufen"); int was = l.Length == 0 ? 0 : l.Min(k => Enumerable.Range(0, s.GetArrayLength()).Where(i => i <= k.Stufen && Alter(k) >= s[i].GetProperty("ab").GetInt32()).DefaultIfEmpty(0).Max());
        return s[was].GetProperty("kinder_je_erwachsenem").GetInt32();
    }
    private bool Hat(Kindstand k, string name) => K.Regeln.Daten["kuerzel"].GetProperty("eigenschaften").TryGetProperty(name.ToLowerInvariant(), out var e) && K.Kern.Eigenschaften.Finde(e.GetProperty("kuerzel").GetString()!) is { } x && k.Eigenschaften.Contains(x.Nr);
    private int Zahl(Kindstand k, JsonElement liste) => liste.EnumerateArray().Count(x => Hat(k, x.GetString()!));

    /// <summary>So viel bringt jede gemeinsame Stufe dafür, dass es mit 18 selbst klettert.</summary>
    private double JeStufe(Kindstand k)
    {
        var c = Klettern.GetProperty("chance_mit_18");
        if (Zahl(k, c.GetProperty("nie")) > 0) return 0;
        if (Hat(k, "Abenteuerlustig")) return c.GetProperty("je_stufe_abenteuerlustig").GetDouble();
        return c.GetProperty("je_stufe").GetDouble() + c.GetProperty("je_stufe_bonus").GetDouble() * Math.Min(c.GetProperty("bonus_hoechstens").GetInt32(), Zahl(k, c.GetProperty("bonus"))) + (Zahl(k, c.GetProperty("abzug")) > 0 ? c.GetProperty("je_stufe_abzug").GetDouble() : 0);
    }

    /// <summary>ANNAHME: Ein ängstliches Kind will nie, sonst hat es in jedem Monat einen eigenen Kopf, je weniger ihm das Klettern liegt, desto öfter keine Lust.</summary>
    private bool Will(Kindstand k) => JeStufe(k) is var s and > 0 && Fest("kind", k.Eltern * 40 + k.Nummer, new DateOnly(K.Heute.Year, K.Heute.Month, 1)) >= (s >= .1 ? .1 : .35);

    public Kindauskunft? Kind(int elternteil, int nummer) =>
        Findekind(elternteil, nummer) is { } k ? new(nummer, Alter(k), k.Stufen, k.Weitere, k.Stufen + k.Weitere > 0 && JeStufe(k) >= .1, Will(k), k.Stufen < Stufen.Length ? Stufen[k.Stufen] : 0) { Name = k.Name, Tochter = k.Tochter } : null;

    /// <summary>Drei Namen aus der Liste der Eltern, die zu Jahr und Geschlecht passen. Fest gewürfelt, damit es immer dieselben sind.</summary>
    public IReadOnlyList<string> Kindernamen(int elternteil, int nummer)
    {
        if (Findekind(elternteil, nummer) is not { } k) return Array.Empty<string>(); var e = Wer(elternteil); var geboren = DateOnly.FromDayNumber(k.Geboren); var l = new List<string>();
        for (int i = 0; i < 40 && l.Count < 3; i++) { string n = K.Kern.Anlage.Namen.Wuerfle((long)(Fest("kindname", elternteil * 40 + nummer, geboren.AddDays(i)) * (1L << 31)), e.Namensliste, k.Tochter, geboren.Year, e.Land, null, e.Nachname).Vorname.Trim(); if (n.Length > 0 && !l.Contains(n)) l.Add(n); }
        return l;
    }
    public void NenneKind(int elternteil, int nummer, string vorname) { if (Findekind(elternteil, nummer) is { } k) k.Name = vorname; }

    public bool KindMitnehmen(int elternteil, int nummer, bool gezwungen = false)
    {
        if (Findekind(elternteil, nummer) is not { } k) return false;
        var ab = Stufen; int alter = Alter(k);
        if (alter < ab[0] || alter >= 18 || !Will(k) && !gezwungen) return false;
        if (!Will(k)) { k.Gezwungen++; k.Sympathie += Klettern.GetProperty("gezwungen_sympathie").GetDouble(); }
        if (k.Stufen < ab.Length && alter >= ab[k.Stufen]) k.Stufen++; else k.Weitere++;
        return true;
    }

    // ---- Mit 18 (P197) ------------------------------------------------------------------------------------------------------------------------------------------

    private void Wird18(int elternteil, int nummer, int anderer)
    {
        var kind = Findekind(elternteil, nummer) ?? _kinder.Find(k => k.Mutter == elternteil && DateOnly.FromDayNumber(k.Geboren).AddYears(18) == K.Heute);
        if (kind is not null) { _kinder.Remove(kind); if (kind.Eltern != elternteil) (elternteil, anderer) = (kind.Eltern, elternteil); }
        double chance = Kletterkind.GetProperty("chance_mit_18").GetDouble();
        if (kind is not null)
        {
            var c = Klettern.GetProperty("chance_mit_18");
            chance = JeStufe(kind) == 0 ? 0 : kind.Stufen == 0 ? c.GetProperty("nie_mitgenommen").GetDouble() : JeStufe(kind) * kind.Stufen + c.GetProperty("gezwungen_je_tour").GetDouble() * kind.Gezwungen;
        }
        // Mit niedrigem Talent klettert es höchstens als Hobby und wird keine feste Figur
        if (Wuerfel.Random() >= chance || kind is { Talent: Talentstufe.Niedrig }) return;
        var e = Wer(elternteil);
        if (!Startregeln.Aufnahme(e.Land, K.Heute.Year)) return;
        string region = Startregeln.TalentRegion(e.Land, e.Namensliste), ort = K.Kern.Anlage.Namen.GibtOrt(e.Land, e.Heimat) ? e.Heimat : K.Kern.Anlage.Namen.Orte(e.Land).First();
        byte[]? werte = null;
        if (kind is { Stufen: > 0 })
        {
            string art = kind.Stufen < 3 ? "wenig" : kind.Stufen >= Stufen.Length && kind.Weitere >= 15 ? "alles" : "normal";
            werte = new Jugend(K.Regeln.Daten["kindheit"], R).Beispiel(art, kind.Talent, kind.Feld);
        }
        var k = Wuerfle(Wuerfel, e.Land, true, new Vorgabe(18, Ort: ort, Nachname: e.Nachname.Length > 0 ? e.Nachname : null, Liste: e.Namensliste, Feld: kind?.Feld ?? Kindfeld(e, region), Talent: kind?.Talent, Werte: werte, Frau: kind?.Tochter, Vorname: kind?.Name));
        if (kind is not null) k.Eigenschaften = kind.Eigenschaften;
        k.Heimat = e.Heimat;
        Nimm(k, new Person { Eltern = elternteil, Eltern2 = anderer });
        Ersetzt(e.Land);
        // Freunde der Eltern sind von Anfang an Bekannte
        if (K.Bestand.Lebt(elternteil))
        {
            foreach (int f in K.Beziehungen.Bekannte(elternteil).Where(f => f != k.Nummer && K.Beziehungen.Sympathie(elternteil, f) >= R.TrauertAb).Take(R.BekannteHoechstens)) Kennen(k.Nummer, f, R.Bekannte.V, R.Bekannte.S);
            double um = R.Paarpunkte(k, e, Verwandte.GetProperty("passendes_paar").GetDouble(), Verwandte.GetProperty("gegensatz").GetDouble()); var w = Verwandte.GetProperty("beziehung").GetProperty("Eltern und Kind");
            Kennen(k.Nummer, elternteil, w[0].GetDouble() + um, (kind?.Sympathie ?? w[1].GetDouble()) + um);
        }
        ErsteKontakte(k);
        Melde(new KindKlettert(k.Nummer, elternteil));
    }

    private void SchreibeKinder(JsonObject teil)
    {
        if (_kinder.Count > 0) teil["kinder"] = new JsonArray(_kinder.Select(k => (JsonNode?)new JsonArray(k.Eltern, k.Nummer, k.Geboren, k.Stufen, k.Weitere, k.Gezwungen, k.Sympathie, k.Tochter ? 1 : 0, (int)k.Talent, (int)k.Feld,
            new JsonArray(k.Eigenschaften.Select(e => (JsonNode?)K.Kern.Eigenschaften[e].Code).ToArray()), k.Mutter, k.Name)).ToArray());
    }
    private void LiesKinder(JsonObject teil)
    {
        foreach (var n in teil["kinder"]?.AsArray() ?? new JsonArray())
        {
            int Z(int i) => n![i]!.GetValue<int>();
            _kinder.Add(new Kindstand { Name = n!.AsArray().Count > 12 ? n[12]!.GetValue<string>() : "", Mutter = n!.AsArray().Count > 11 ? Z(11) : 0, Eltern = Z(0), Nummer = Z(1), Geboren = Z(2), Stufen = Z(3), Weitere = Z(4), Gezwungen = Z(5), Sympathie = n![6]!.GetValue<double>(), Tochter = Z(7) != 0, Talent = (Talentstufe)Z(8), Feld = (Schwerpunkt)Z(9), Eigenschaften = n[10]!.AsArray().Select(e => K.Kern.Eigenschaften.Finde(e!.GetValue<string>())!.Nr).ToList() });
        }
    }
}
