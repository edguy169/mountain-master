using System.Text.Json;
using MountainMaster.Kern.Karriere.Geld;

namespace MountainMaster.Kern.Karriere.Beziehungen;

// Partner, Hochzeit, Kinder, Trennung (P195, P196, P198, P201, P202, P255 bis P266, P272, P306, P307)
internal sealed partial class Beziehungsdaten
{
    private static (int, double)[] JeJahr(JsonElement d, string was) => d.GetProperty("jahre").EnumerateArray().Select((j, i) => (j.GetInt32(), d.GetProperty(was)[i].GetDouble())).ToArray();
    private Dictionary<UInt128, double> Mal(JsonElement e) => e.EnumerateObject().ToDictionary(p => Bit(p.Name), p => p.Value.GetDouble());
    private static double[] Zahlen(JsonElement e) => e.EnumerateArray().Select(x => x.GetDouble()).ToArray();
    private static double Alle(Dictionary<UInt128, double> mal, UInt128 z) { double x = 1; foreach (var (b, m) in mal) if ((z & b) != 0) x *= m; return x; }

    /// <summary>Bis zur ersten Stufe über der Grenze 5, bis zur zweiten 15, ab der dritten 30.</summary>
    private static double Darueber(double[] t, int stufen) => stufen <= 0 ? 0 : t[Math.Min(stufen, t.Length) - 1];

    // ---- Der Lebenslauf der anderen (P196) -----------------------------------------------------------------------------------------------------

    private (int, double)[] _heiratMann = null!, _heiratFrau = null!, _nie = null!, _nieAberFest = null!, _vorher = null!, _kinder = null!, _trennt = null!, _wohnt = null!, _wiederArbeit = null!;
    private double _streuung, _erstesNach, _abstand, _mutterBis, _trenntNach, _trenntStreuung, _spaetAb; private int[] _kinderzahl = null!; private double[] _kinderanteil = null!, _trenntMal = null!, _spaet = null!, _sonst = null!;
    private UInt128 _wichtigPlus, _wichtigMinus, _ehrgeizig;
    public double NochEinmal { get; private set; }
    public (double Chance, int Alter, double Sympathie) Kletterpaar { get; private set; }
    public (double Halb, int VollAb) Mutterlohn { get; private set; }
    public double BegleitetLeiter { get; private set; }

    private void LiesFamilie(JsonElement f, JsonElement eigene, JsonElement partner)
    {
        (_heiratMann, _heiratFrau, _nie, _nieAberFest, _vorher, _kinder, _trennt) = (JeJahr(f, "heirat_alter_mann"), JeJahr(f, "heirat_alter_frau"), JeJahr(f, "heiratet_nie"), JeJahr(f, "nie_verheiratet_aber_fest_zusammen"), JeJahr(f, "zusammen_jahre_vor_heirat"), JeJahr(f, "kinder_anteil"), JeJahr(f, "trennung"));
        (_streuung, _erstesNach, _abstand, _mutterBis, _trenntNach, _trenntStreuung, NochEinmal) = (Z(f, "streuung_jahre"), Z(f, "erstes_kind_jahre_nach_heirat"), Z(f, "abstand_kinder_jahre"), Z(f, "mutter_hoechstens"), Z(f, "trennung_nach_jahren"), Z(f, "trennung_streuung"), Z(f, "danach_neu_zusammen"));
        var n = f.GetProperty("anzahl_kinder").EnumerateObject().ToArray(); _kinderzahl = n.Select(p => int.Parse(p.Name, System.Globalization.CultureInfo.InvariantCulture)).ToArray(); _kinderanteil = n.Select(p => p.Value.GetDouble()).ToArray();
        var t = f.GetProperty("trennung_mal"); _trenntMal = new[] { Z(t, "hobby"), Z(t, "sehr_wichtig"), Z(t, "lebensinhalt") };
        var k = f.GetProperty("kletterinnen"); _spaetAb = Z(k, "erstes_kind_spaet_ab"); double[] W(string x) => new[] { Z(k.GetProperty(x), "keine"), Z(k.GetProperty(x), "spaet"), Z(k.GetProperty(x), "normal") }; (_spaet, _sonst) = (W("ehrgeizig_oder_wetteifernd"), W("sonst"));
        _ehrgeizig = Maske("ehrgeizig", "wetteifernd");
        var b = _r.Daten["bedeutung_des_kletterns"].GetProperty("bedeutung"); (_wichtigPlus, _wichtigMinus) = (Maske(b.GetProperty("plus")), Maske(b.GetProperty("minus")));
        k = f.GetProperty("kletterpaar"); Kletterpaar = (Z(k, "chance"), 10, 68);
        var l = f.GetProperty("lohn_partner"); Mutterlohn = (Z(l, "dann_lohn_mal"), G(l, "voller_lohn_wenn_juengstes_kind_ab")); _wiederArbeit = JahrTabelle(l.GetProperty("mutter_arbeitet_wieder"));
        _wohnt = JahrTabelle(eigene.GetProperty("wohnt_zusammen_ohne_trauschein"));
        BegleitetLeiter = Z(partner.GetProperty("mitkommen").GetProperty("npc"), "chance_je_expedition_mit_basislager");
    }

    /// <summary>Ein Lebenslauf, alles in Jahren seines Alters, 0 heißt nie.</summary>
    internal sealed record Lebenslauf(double Zusammen, double Heirat, double Getrennt, List<double> Kinder);

    /// <summary>
    /// Wird einmal beim Entstehen gewürfelt und läuft dann mit dem Alter ab (Vorlage familie_probe). Wie wichtig ihm das Klettern ist, steht nach P267 in seinem Charakter.
    /// </summary>
    public Lebenslauf WuerfleLeben(Zufall r, int geboren, bool frau, UInt128 zuege, Talentstufe talent, bool klettert)
    {
        double j = geboren + 25, h = Math.Max(19, r.Gauss(Gleitend(frau ? _heiratFrau : _heiratMann, j), _streuung));
        bool nie = r.Random() < Gleitend(_nie, j);
        var kinder = new List<double>();
        if (nie && r.Random() >= Gleitend(_nieAberFest, j)) return new(0, 0, 0, kinder);
        double zusammen = Math.Max(18, h - Gleitend(_vorher, j)), getrennt = 0;
        if (r.Random() < Gleitend(_kinder, j))
        {
            int n = r.Choices(_kinderzahl, _kinderanteil)[0];
            for (int i = 0; i < n; i++) if (h + _erstesNach + _abstand * i is var a && a <= _mutterBis + (frau ? 0 : 3)) kinder.Add(a);
        }
        if (r.Random() < Gleitend(_trennt, j) * _trenntMal[(int)Wichtig(zuege, talent)]) getrennt = h + Math.Max(2, r.Gauss(_trenntNach, _trenntStreuung));
        if (getrennt > 0) kinder.RemoveAll(k => k >= getrennt);
        // Kletterinnen schieben Kinder oft auf oder lassen es
        if (frau && klettert && kinder.Count > 0)
        {
            int was = r.Choices(new[] { 0, 1, 2 }, (zuege & _ehrgeizig) != 0 ? _spaet : _sonst)[0];
            if (was == 0) kinder.Clear();
            else if (was == 1) { double v = Math.Max(0, _spaetAb + r.Random() * 4 - kinder[0]); kinder = kinder.Select(k => k + v).Where(k => k <= _mutterBis && (getrennt == 0 || k < getrennt)).ToList(); }
        }
        return new(zusammen, nie ? 0 : h, getrennt, kinder);
    }

    private Bedeutung Wichtig(UInt128 z, Talentstufe t)
    {
        int n = Zahl(z, _wichtigPlus) - Zahl(z, _wichtigMinus) + (t == Talentstufe.Aussergewoehnlich ? 2 : t == Talentstufe.Elite ? 1 : 0);
        if (t >= Talentstufe.Elite) n = Math.Max(0, n);
        return n >= 2 ? Bedeutung.Lebensinhalt : n >= 0 ? Bedeutung.SehrWichtig : Bedeutung.Hobby;
    }
    /// <summary>Findet er danach noch jemanden, dann nach so vielen Jahren.</summary>
    public double NeuNach(Zufall r, int jahr) => Math.Max(.5, Gleitend(_vorher, jahr) * (.5 + r.Random()));
    public double WohntZusammen(int jahr) => Gleitend(_wohnt, jahr);
    public double MutterArbeitetWieder(int jahr) => Gleitend(_wiederArbeit, jahr);

    // ---- Leute von außerhalb der Szene (P198) ----------------------------------------------------------------------------------------------------

    private double[] _berufF63 = null!, _berufF20 = null!, _berufM63 = null!, _berufM20 = null!; private string[] _berufF = null!, _berufM = null!;
    public double Sportlich { get; private set; }
    public (double Begegnung, int AbAlter, double Gut, double Mittel, double Schlecht, double Schief, double Paar, double Vorbei, int Wochen, int Treffen, double NurFreund, int NachMonaten, double Eigene) Treffen { get; private set; }
    private double _gutPasst, _gutSonst, _gutGegen, _gefaellt, _gefaelltNicht;
    private readonly Dictionary<string, (UInt128 Ja, UInt128 Nein)> _unternehmung = new(StringComparer.Ordinal);
    public IReadOnlyCollection<string> Unternehmungen => _unternehmung.Keys;
    private Dictionary<UInt128, double> _unsportlich = null!; private UInt128 _gibtEsNicht;
    /// <summary>Wen die Berge nicht mehr loslassen, wenn er einmal mit war.</summary>
    public UInt128 Kletterfreudig { get; private set; }
    public int Altersabstand { get; private set; }

    private void LiesTreffen(JsonElement d, JsonElement eigene)
    {
        var s = d.GetProperty("sympathie"); var g = d.GetProperty("treffen_gut");
        Treffen = (Z(d, "begegnung_je_woche_zuhause"), G(d, "ab_alter"), Z(s, "gut"), Z(s, "geht_so"), Z(s, "schlecht"), Z(d, "rest_geht_schief"), Z(d, "paar_ab_sympathie"), Z(d, "vorbei_unter_sympathie"), G(d, "vorbei_nach_wochen_ohne_treffen"), G(d, "hoechstens_treffen"),
            Z(d, "kletterer_sieht_einen_nur_als_freund"), G(d, "nach_absage_wieder_fragen_nach_monaten"), Z(d, "npc_steht_auf_eigenes_oder_beide"));
        (_gutPasst, _gutSonst, _gutGegen, _gefaellt, _gefaelltNicht) = (Z(g, "passt"), Z(g, "weder_noch"), Z(g, "gegensatz"), Z(d, "unternehmung_gefaellt"), Z(d, "unternehmung_gefaellt_nicht"));
        var p = d.GetProperty("person_von_ausserhalb"); Sportlich = Z(p, "sportlich_anteil"); _unsportlich = Mal(p.GetProperty("faktor_unsportlich")); _gibtEsNicht = Maske(p.GetProperty("gibt_es_nicht"));
        double[] T(JsonElement x) => x.EnumerateObject().Select(y => y.Value.GetDouble()).ToArray();
        var f = p.GetProperty("berufe_frauen_je_100"); (_berufF, _berufF63, _berufF20) = (f.GetProperty("1963").EnumerateObject().Select(x => x.Name).ToArray(), T(f.GetProperty("1963")), T(f.GetProperty("2020")));
        // Männer von außerhalb: die Tabelle der Kletterer, denen es sehr wichtig ist, ohne Bergführer und Saisonarbeit. ANNAHME: Hobby, denn sie klettern ja nicht
        var m = _r.Daten["bedeutung_des_kletterns"].GetProperty("bedeutung").GetProperty("berufe").GetProperty("je_100");
        JsonElement H(string jahr) => m.GetProperty(jahr).GetProperty("hobby");
        _berufM = H("1963").EnumerateObject().Select(x => x.Name).ToArray(); (_berufM63, _berufM20) = (T(H("1963")), T(H("2020")));
        for (int i = 0; i < _berufM.Length; i++) if (_berufM[i] is "Bergführer" or "Saisonarbeit") _berufM63[i] = _berufM20[i] = 0;
        foreach (var u in eigene.GetProperty("treffen").EnumerateObject()) if (u.Value.ValueKind == JsonValueKind.Object) _unternehmung[u.Name] = (Maske(u.Value.GetProperty("gefaellt")), Maske(u.Value.GetProperty("gefaellt_nicht")));
        Kletterfreudig = Maske(eigene.GetProperty("begleiter_wird_kletterer"));
        Altersabstand = G(eigene, "alter_unterschied");
    }

    /// <summary>Wie oft so ein Treffen gut läuft (Vorlage kennenlernen_probe).</summary>
    public double Trefferchance(UInt128 ich, UInt128 er, string was)
    {
        double p = Gegensaetze(ich, er) > 0 ? _gutGegen : Passende(ich, er) > 0 ? _gutPasst : _gutSonst;
        if (_unternehmung.TryGetValue(was, out var u)) { int n = Math.Sign(Zahl(er, u.Ja) - Zahl(er, u.Nein)); p += n > 0 ? _gefaellt : n < 0 ? _gefaelltNicht : 0; }
        return Math.Clamp(p, .05, .95);
    }

    /// <summary>Ein Beruf für jemanden von außerhalb, zwischen 1963 und 2020 gleichmäßig (P198).</summary>
    public string Beruf(Zufall r, bool frau, int jahr)
    {
        double t = Math.Clamp((jahr - 1963) / 57.0, 0, 1); var (n, a, b) = frau ? (_berufF, _berufF63, _berufF20) : (_berufM, _berufM63, _berufM20);
        string g = r.Choices(n, a.Select((x, i) => x * (1 - t) + b[i] * t).ToArray())[0];
        return g switch
        {
            "Hilfsarbeit und Fabrik" or "Hilfsarbeit" => r.Random() < .5 ? Berufe.Hilfsarbeit : Berufe.Fabrik, "Teilzeit" => r.Choice(new[] { Berufe.Teilzeit5, Berufe.Teilzeit11, Berufe.Teilzeit16 }),
            "Büro" => Berufe.Buero, "Handwerk" => Berufe.Handwerk, "Lehrer" => Berufe.Lehrer, "Arzt" => Berufe.Arzt, "Ingenieur" => Berufe.Ingenieur, "Anwalt" => Berufe.Anwalt, "Kameramann" => Berufe.Kamera, "Reich" => Berufe.Reich,
            _ => throw new InvalidDataException("Berufsgruppe " + g),
        };
    }

    /// <summary>
    /// Der Charakter von jemandem, der nicht klettert (P198, eigenschaften_aenderungen). Sportliche werden gewürfelt wie Kletterer, bei den anderen gelten die Faktoren. ANNAHME: Statt die Gewichte zu ändern, wird so lange neu gewürfelt, bis es passt, das gibt dieselben Anteile.
    /// </summary>
    public List<byte> Charakter(Zufall r, string region, Schwerpunkt feld, bool sportlich)
    {
        double hoechstens = 1; if (!sportlich) foreach (var (_, m) in _unsportlich) hoechstens *= Math.Max(1, m);
        for (int versuch = 0; ; versuch++)
        {
            var l = _a.Eigenschaften.Wuerfle(r, region, feld); UInt128 z = 0; foreach (byte e in l) z |= UInt128.One << e;
            bool geht = (z & _gibtEsNicht) == 0 && _schliessen.All(p => (z & p.A) == 0 || (z & p.B) == 0);
            double p = 1; if (!sportlich) foreach (var (b, m) in _unsportlich) if ((z & b) != 0) p *= m;
            if (geht && r.Random() * Math.Min(hoechstens, 4) < p || versuch > 200) return l;
        }
    }
    private (UInt128 A, UInt128 B)[] _schliessen = Array.Empty<(UInt128, UInt128)>();
    private void LiesAenderungen(JsonElement d) => _schliessen = d.GetProperty("schliessen_sich_aus_neu").EnumerateArray().Select(x => (Bit(x[0].GetString()!), Bit(x[1].GetString()!))).ToArray();

    // ---- Was der Partner mitmacht (P255, P257, P259) -----------------------------------------------------------------------------------------------------

    private double _wegBasis, _wegSympathie, _wegKind; private Dictionary<UInt128, double> _wegMal = null!;
    public double ZuhauseBis { get; private set; }
    private UInt128 _mutig, _bang, _geldPlus, _geldMinus, _kopfPlus, _kopfMinus, _fragtPlus, _fragtMinus, _frueher, _spaeter, _spaeterDoppelt, _umzugPlus, _umzugMinus; private int _ruhig, _ruhigHoechstens, _geldRuhig; private double[] _gefahr = null!, _geld = null!, _hinhalten = null!;
    public (int Touren, int Mehr, int BekanntTouren, int BekanntJahre, int KindMinus, int EinmalInMonaten, int GrosseWand, double Seilfels, double Ruhm) Gefahr { get; private set; }
    private (int, double)[] _latte = null!, _willNach = null!, _latteFrau = null!, _eheTiefer = null!; private double _latteMann, _sagtJaAnteil; private Dictionary<UInt128, double> _heiratMal = null!, _hinhaltenMal = null!; private readonly HashSet<string> _spaeterDran = new(StringComparer.Ordinal);
    public (double Sympathie, int MonateZusammen, double KindSympathie, int KindAnsprechen) Heirat { get; private set; }
    private double _punkt, _gehtJePunkt, _hoechstensGeht, _ohneAb, _ohneJe, _kinderTiefer; public double WiederGut { get; private set; }
    private (double Alter, double Chance)[] _schwanger = null!; public (int Monate, int PauseAb, int PauseBis, int Leicht, int KindBis) Geburt { get; private set; }
    private (int Tage, double S)[] _weg = null!; public (double ImJahr, double Bis, double JeTag, double Kind, int Versprochen) Urlaub { get; private set; }
    public (int Wochen, double Ja, double Nein) Mitkommen { get; private set; }
    private readonly List<HashSet<string>> _sprachen = new();
    private double _toteAb, _weltberuehmt; private readonly Dictionary<string, int> _tote = new(StringComparer.Ordinal); private readonly Dictionary<string, double> _bergwert = new(StringComparer.Ordinal);

    private void LiesPartner(JsonElement d, JsonElement k, JsonElement eigene)
    {
        var w = d.GetProperty("wegsein"); (_wegBasis, _wegSympathie, _wegKind, ZuhauseBis) = (Z(w, "monate_im_jahr"), Z(w, "mal_sympathie_ab_80"), Z(w, "mal_kind_unter_6"), Z(w, "zuhause_bis")); _wegMal = Mal(w.GetProperty("mal"));
        var m = d.GetProperty("mitkommen"); Mitkommen = (G(m, "frage_ab_wochen_weg"), Z(m, "ja"), Z(m, "nein"));
        var g = d.GetProperty("gefahr"); (_ruhig, _mutig, _bang, _gefahr) = (G(g, "ruhig_bis"), Maske(g.GetProperty("plus")), Maske(g.GetProperty("minus")), Zahlen(g.GetProperty("darueber_sympathie")));
        var v = g.GetProperty("vertrauen"); var b = v.GetProperty("bekannt_als"); var o = g.GetProperty("ohne_seil"); _ruhigHoechstens = G(v.GetProperty("hoechstens"), "normal");
        Gefahr = (G(v, "je_touren"), G(v, "dann_mehr"), G(b, "touren_mindestens"), G(b, "in_jahren"), G(g, "minus_kind_unter_6"), G(g, "dieselbe_stufe_hoechstens_einmal_in_monaten"), G(o, "gross_ab_m"), Z(o, "gilt_ab_fels"), Z(g, "ruhm_ganzes_land"));
        g = d.GetProperty("geld"); (_geldRuhig, _geldPlus, _geldMinus, _geld) = (G(g, "ruhig_bis"), Maske(g.GetProperty("plus")), Maske(g.GetProperty("minus")), Zahlen(g.GetProperty("darueber_sympathie")));
        var z = d.GetProperty("zusammenziehen"); (_kopfPlus, _kopfMinus, _latte) = (Maske(z.GetProperty("eigener_kopf_plus")), Maske(z.GetProperty("eigener_kopf_minus")), JahrTabelle(z.GetProperty("latte")));
        foreach (var l in z.GetProperty("spaeter_um_jahre").GetProperty("10").EnumerateArray()) if (eigene.GetProperty("spaeter_laender").TryGetProperty(l.GetString()!, out var viele)) foreach (var x in viele.EnumerateArray()) _spaeterDran.Add(x.GetString()!); else _spaeterDran.Add(l.GetString()!);
        var h = d.GetProperty("heirat"); (_willNach, _heiratMal, _fragtPlus, _fragtMinus, _latteFrau, _latteMann, _hinhalten, _hinhaltenMal, _sagtJaAnteil) = (JahrTabelle(h.GetProperty("will_selbst_nach_jahren")), Mal(h.GetProperty("mal")), Maske(h.GetProperty("fragt_plus")), Maske(h.GetProperty("fragt_minus")),
            JahrTabelle(h.GetProperty("latte_frau")), Z(h, "latte_mann"), Zahlen(h.GetProperty("hinhalten_je_jahr")), Mal(h.GetProperty("hinhalten_mal")), Z(h, "sagt_ja_ab_anteil"));
        var kd = d.GetProperty("kinder"); Heirat = (Z(h, "sympathie_ab"), G(z.GetProperty("mindestens"), "monate_zusammen"), Z(kd, "partner_ja_ab_sympathie"), G(kd, "partner_spricht_es_an_jahre_nach_hochzeit"));
        var t = d.GetProperty("trennung"); (_punkt, _frueher, _spaeter, _spaeterDoppelt, _eheTiefer, _kinderTiefer) = (Z(t, "punkt"), Maske(t.GetProperty("frueher_je_5")), Maske(t.GetProperty("spaeter_je_5")), Maske(t.GetProperty("spaeter_10")), JahrTabelle(t.GetProperty("ehe_tiefer")), Z(t, "kinder_unter_18_tiefer"));
        (_gehtJePunkt, _hoechstensGeht, _ohneAb, _ohneJe, WiederGut) = (Z(t, "chance_je_punkt_bei_anlass"), Z(t, "hoechstens"), Z(t, "ohne_anlass_ab_mehr_als"), Z(t, "ohne_anlass_je_punkt_im_monat"), Z(t, "gewarnt_bis_ueber_punkt"));
        var u = d.GetProperty("umziehen"); (_umzugPlus, _umzugMinus) = (Maske(u.GetProperty("plus")), Maske(u.GetProperty("minus"))); var br = u.GetProperty("braucht"); Umzug = (G(br, "selbes Land"), G(br, "Ausland, gleiche Sprache"), G(br, "Ausland, andere Sprache"));
        _schwanger = k.GetProperty("chance_je_monat_nach_alter_der_mutter").EnumerateArray().Select(x => (x[0].GetDouble(), x[1].GetDouble())).ToArray(); var p = k.GetProperty("pause_mutter"); Geburt = (G(k, "schwangerschaft_monate"), G(p, "ab_monat"), G(p, "bis_monate_nach_geburt"), G(p, "leichtes_zuhause_ab_monate_nach_geburt"), G(k.GetProperty("kosten"), "kind_bis"));
        ZielGewinn = Zahlen(_r.Daten["verfassung"].GetProperty("gewinn").GetProperty("ziel_geschafft"));
        var ls = _r.Daten["lebensstandard"]; (LebtLieber, FreiGut) = (Maske(ls.GetProperty("lebt_lieber")), Z(ls.GetProperty("food_und_lifestyle").GetProperty("gut"), "verfassung_frei"));
        var r = d.GetProperty("zusammen_weg"); _weg = r.GetProperty("sympathie").EnumerateObject().Select(x => (int.Parse(x.Name, System.Globalization.CultureInfo.InvariantCulture), x.Value.GetDouble())).ToArray(); Urlaub = (Z(r, "hoechstens_in_12_monaten"), Z(r, "bis"), Z(r, "kosten_je_person_und_tag_m"), Z(r, "kinder_anteil"), G(r, "versprochene_reise_mindestens_tage"));
        foreach (var s in eigene.GetProperty("sprachen").EnumerateObject()) if (s.Value.ValueKind == JsonValueKind.Array) _sprachen.Add(s.Value.EnumerateArray().Select(x => x.GetString()!).ToHashSet(StringComparer.Ordinal));
        (_toteAb, _weltberuehmt) = (Z(eigene, "tote_gefaehrlich_ab"), Z(eigene, "bergwert_weltberuehmt"));
        foreach (var x in _r.Daten["tote_bis_1962"].GetProperty("liste").EnumerateArray()) { string ziel = x.GetProperty("ziel").GetString()!; _tote[ziel] = Math.Max(_tote.GetValueOrDefault(ziel), G(x, "tote_bis_1962")); }
        foreach (var x in _r.Daten["bergwerte"].GetProperty("ziele").EnumerateArray()) _bergwert[x.GetProperty("ziel").GetString()!] = Z(x, "bergwert");
    }

    /// <summary>Wem Leben wichtiger ist als ein eigenes Haus (P264), und wie gut man sich an einem freien Tag auf der Stufe Gut erholt.</summary>
    /// <summary>Was ein geschafftes Ziel dem Kopf bringt: Training, normale Tour, großes Projekt, Lebenstraum (P54).</summary>
    public double[] ZielGewinn { get; private set; } = Array.Empty<double>();
    public UInt128 LebtLieber { get; private set; }
    public double FreiGut { get; private set; }
    public (int SelbesLand, int Sprache, int Fremd) Umzug { get; private set; }

    /// <summary>So viele Monate im Jahr darf man weg sein (P255).</summary>
    public double Wegbleiben(UInt128 z, double sympathie, bool kleinesKind) => _wegBasis * Alle(_wegMal, z) * (sympathie >= 80 ? _wegSympathie : 1) * (kleinesKind ? _wegKind : 1);
    /// <summary>Was so viele Monate über der Grenze kosten: der erste 5, der zweite 10, der dritte 15.</summary>
    public static double ZuLangeWeg(double monate) { if (monate <= 0) return 0; int g = (int)monate; double s = 0; for (int i = 1; i <= g; i++) s += 5 * i; return s + (monate - g) * 5 * (g + 1); }

    public int RuhigBis(UInt128 z) => _ruhig + Zahl(z, _mutig) - Zahl(z, _bang);
    public int RuhigHoechstens(UInt128 z) => Math.Min(4, _ruhigHoechstens + RuhigBis(z) - _ruhig);
    public double ZuGefaehrlich(int stufen) => Darueber(_gefahr, stufen);
    public double ZuTeuer(int stufen) => Darueber(_geld, stufen);
    public int GeldBis(UInt128 z, double sympathie, bool traum, bool kinder) => _geldRuhig + Zahl(z, _geldPlus) - Zahl(z, _geldMinus) + (sympathie >= 80 ? 1 : 0) + (traum ? 1 : 0) - (kinder ? 1 : 0);

    /// <summary>Wie gefährlich eine Tour klingt, 1 normal bis 4 Wahnsinn (P257, Vorlage partner_gefahr).</summary>
    public int Klingt(double hoehe, double wochen, bool grosseWand, bool vieleTote, bool winter, bool allein, bool ohneSeil = false, double wand = 0, double fels = 0)
    {
        bool gross = hoehe >= 6000 || wochen > 4 || grosseWand, arg = hoehe >= 8000 || vieleTote || gross && (winter || allein);
        int x = (hoehe >= 8000 || vieleTote) && (winter || allein) ? 4 : arg ? 3 : gross ? 2 : 1;
        return ohneSeil && fels >= Gefahr.Seilfels ? wand >= Gefahr.GrosseWand ? 4 : Math.Min(4, x + 1) : x;
    }
    /// <param name="inDerChronik">Alle Toten an diesem Berg nach der Chronik, 0 wenn man es dort nicht weiß.</param>
    public bool VieleTote(string ziel, int inDerChronik) => Math.Max(_tote.GetValueOrDefault(ziel), inDerChronik) >= _toteAb;
    public bool Weltberuehmt(string ziel) => _bergwert.GetValueOrDefault(ziel) >= _weltberuehmt;
    public double Bergwert(string ziel) => _bergwert.GetValueOrDefault(ziel);

    // ---- Zusammenziehen, heiraten, Kinder (P260, P261, P263) ------------------------------------------------------------------------------------------------------

    public int EigenerKopf(UInt128 z) => Zahl(z, _kopfPlus) - Zahl(z, _kopfMinus);
    /// <summary>So viel eigenen Kopf braucht es in diesem Jahr, um ohne Trauschein zusammenzuziehen. In manchen Ländern ist alles zehn Jahre später dran.</summary>
    public int Latte(string land, int jahr) => (int)Stufig(_latte, jahr - (_spaeterDran.Contains(land) ? 10 : 0));
    public double HeiratetNach(UInt128 z, double jahr) => Gleitend(_willNach, jahr) * Alle(_heiratMal, z);
    public double SagtJaNach(UInt128 z, double jahr) => HeiratetNach(z, jahr) * _sagtJaAnteil;
    public bool FragtSelbst(UInt128 z, bool frau, int jahr) => Zahl(z, _fragtPlus) - Zahl(z, _fragtMinus) >= (frau ? Stufig(_latteFrau, jahr) : _latteMann);
    public bool BrauchtKeineHochzeit(UInt128 z, int jahr) => EigenerKopf(z) >= (jahr >= 2000 ? 1 : 2);
    /// <summary>Was ein weiteres Jahr Hinhalten kostet.</summary>
    public double Hinhalten(UInt128 z, int jahr) => _hinhalten[Math.Min(jahr, _hinhalten.Length) - 1] * Alle(_hinhaltenMal, z);
    public double SchwangerImMonat(int alter) { foreach (var (bis, p) in _schwanger) if (alter <= bis) return p; return 0; }
    public double WillKind(int jahr) => Gleitend(_kinder, jahr);

    // ---- Trennung und Umzug (P265, P266) -----------------------------------------------------------------------------------------------------------------------------

    /// <summary>Darunter denkt er ans Gehen.</summary>
    public double Punkt(UInt128 z, int? verheiratet, bool kinder) => _punkt + 5 * Zahl(z, _frueher) - 5 * Zahl(z, _spaeter) - 10 * Zahl(z, _spaeterDoppelt) - (verheiratet is { } j ? Gleitend(_eheTiefer, j) : 0) - (kinder ? _kinderTiefer : 0);
    public double Geht(double unter, bool anlass) => unter <= 0 ? 0 : anlass ? Math.Min(_hoechstensGeht, _gehtJePunkt * unter) : Math.Max(0, unter - _ohneAb) * _ohneJe;
    public int Umzugspunkte(UInt128 z) => Zahl(z, _umzugPlus) - Zahl(z, _umzugMinus);
    public bool SelbeSprache(string a, string b) => _sprachen.Any(s => s.Contains(a) && s.Contains(b));

    /// <summary>Was eine gemeinsame Reise bringt (P306).</summary>
    public double Reise(int tage) { double s = 0; foreach (var (t, x) in _weg) if (tage >= t) s = x; return s; }

    // ---- Was man für möglich hält (P195, P242) -------------------------------------------------------------------------------------------------------------------------

    private (int, double)[] _ohneFlasche = null!, _alpinstil = null!, _frei = null!; private double _schrittM, _schrittWert, _glaubtAb; private int _winter8000;
    private void LiesGlaube(JsonElement d)
    {
        static (int, double)[] T(JsonElement e) => e.EnumerateArray().Select(x => (x[0].GetInt32(), x[1].GetDouble())).ToArray();
        (_ohneFlasche, _alpinstil, _frei, _schrittM, _schrittWert, _glaubtAb, _winter8000) = (T(d.GetProperty("ohne_flasche_m")), T(d.GetProperty("alpinstil_m")), T(d.GetProperty("frei_wert")), Z(d, "schritt_m"), Z(d, "schritt_wert"), Z(d, "vertrauen_ab"), G(d, "achttausender_im_winter"));
    }
    public double GlaubtAb => _glaubtAb;
    /// <summary>Was bis 1962 schon jemand geschafft hatte.</summary>
    public (double OhneFlasche, double Alpinstil, double Frei) Vor1963 => (Stufig(_ohneFlasche, 1962), Stufig(_alpinstil, 1962), Stufig(_frei, 1962));
    public double SchrittM => _schrittM;
    public double SchrittWert => _schrittWert;
}
