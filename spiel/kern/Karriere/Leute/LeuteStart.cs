using System.Globalization;
using System.Text.Json;

namespace MountainMaster.Kern.Karriere.Leute;

/// <summary>Wer am 1. Januar 1963 in der Welt ist (WM1.1): 139 Vorgefertigte, 22 Legenden, Organisatoren, Gäste mit Geld und lauter Gewürfelte (P152, P161, P204, P209, P295).</summary>
public sealed partial class Leutethema
{
    /// <summary>Nur wahr, solange eine neue Welt gebaut wird.</summary>
    private bool _neu;
    /// <summary>So viele Leute hat diese Welt im Vergleich zu der im Konzept. Danach richtet sich auch der Nachwuchs.</summary>
    private double _groesse = 1;

    public void FuelleWelt(int zahl)
    {
        _neu = true;
        _groesse = zahl / R.LeuteImKonzept;
        NimmAusDerKindheit();
        // Ist die Welt kleiner als alle, die feststehen, wie in manchen Prüfungen, ist mit dem letzten Platz Schluss
        bool Platz() => K.Bestand.AnzahlLebende < zahl;
        foreach (var (name, f) in K.Regeln.Figuren) if (Platz() && f.GetProperty("entry_year").GetInt32() <= K.Heute.Year) NimmFigur(name, f);
        foreach (var x in K.Regeln.Daten["hall_of_fame_lebende"].GetProperty("leute").EnumerateArray()) if (Platz()) NimmLegende(x);
        // Bei einer kleinen Welt, wie in den Prüfungen, sind es entsprechend weniger
        double anteil = Math.Min(1, _groesse);
        foreach (var (land, stelle) in OffeneStellen()) if (Platz() && (anteil >= 1 || Wuerfel.Random() < anteil)) NimmOrganisator(land, stelle, true);
        for (int i = 0; i < (int)Math.Round(Gaeste * anteil) && Platz(); i++) NimmGast(true);
        int fehlt = zahl - K.Bestand.AnzahlLebende;
        while (fehlt > 0)
        {
            var a = Wuerfle(Wuerfel, R.LandAmAnfang(Wuerfel), false);
            Nimm(a, new Person());
            fehlt--;
            if (fehlt > 0 && Wuerfel.Random() < VerwandteJe / 2 && Verwandter(a) is { } b) fehlt--;
        }
    }

    /// <summary>Er bekommt seine Angaben, bevor ihn die anderen Themen sehen.</summary>
    private Kletterer Nimm(Kletterer k, Person p, Personenart art = Personenart.Kletterer)
    {
        p.Gerechnet = Tag;
        _person[k.Nummer] = p;
        K.Bestand.Nimm(k, art);
        return k;
    }

    // ---- Vorgefertigte (P209) --------------------------------------------------------------------------------------------------------------

    private static IEnumerable<string> Codes(JsonElement f, string feld) => f.GetProperty(feld).EnumerateArray().Select(x => x.GetString()!);

    private void NimmFigur(string name, JsonElement f)
    {
        if (K.Kern.Kartei.Namen.Contains(name)) return;
        var a = K.Kern.Anlage;
        string land = f.GetProperty("modern_origin_id").GetString()!, ort = f.GetProperty("home_subregion_id").GetString()!, id = f.GetProperty("character_id").GetString()!;
        var eig = new[] { "physical_trait_ids", "personality_trait_ids", "hard_aversions_or_constraints", "positive_preference_ids", "region_interest_ids" }.SelectMany(x => Codes(f, x)).ToList();
        var neu = K.Regeln.Daten["figuren_aenderungen"];
        foreach (string was in new[] { "eigenschaft_dazu", "vorliebe_dazu" }) if (neu.GetProperty(was).TryGetProperty(id, out var dazu)) eig.AddRange(dazu.EnumerateArray().Select(x => x.GetString()!));
        bool organisiert = f.TryGetProperty("rolle", out var ro) && ro.GetString() == "Organisator" || Vorgefertigt(name) is not null;
        var k = Baue(name, f.GetProperty("representation_gender_id").GetString() == "WOMAN", DateOnly.ParseExact(f.GetProperty("birth_date").GetString()!, "yyyy-MM-dd", CultureInfo.InvariantCulture), land,
            a.Namen.GibtOrt(land, ort) ? ort : a.Namen.Orte(land).First(), Begriffe.Talent(f.GetProperty("talent_level_id").GetString()!) ?? Talentstufe.Normal,
            Begriffe.SchwerpunktVon(f.GetProperty("talent_template_id").GetString()!) ?? Schwerpunkt.Allrounder, Begriffe.FaehigkeitCodes.Select(c => (byte)f.GetProperty("skills").GetProperty(c).GetInt32()).ToArray(), eig);
        var p = new Person { Rolle = organisiert ? Leuterolle.Organisator : Leuterolle.Kletterer, Stelle = organisiert ? Vorgefertigt(name)?.Stelle ?? "frei" : "", Beruf = f.GetProperty("job_id").GetString()! };
        Nimm(k, p, eig.Contains("NO_CLIMBING") ? Personenart.Organisator : Personenart.Kletterer);
        if (f.TryGetProperty("vorgeschichte", out var v) && v.ValueKind == JsonValueKind.Array)
            foreach (var x in v.EnumerateArray()) if (x.GetProperty("was").GetString() == "Schlaganfall") Krank(k.Nummer).Schlaganfall = true;
    }

    private Kletterer Baue(string name, bool frau, DateOnly geboren, string land, string ort, Talentstufe talent, Schwerpunkt feld, byte[] werte, IEnumerable<string> codes)
    {
        var a = K.Kern.Anlage;
        var n = new NeuerKletterer(a, K.Kern.Kartei, K.Heute.Year) { Frau = frau, Alter = K.Heute.Year - geboren.Year };
        n.SetzeHeimat(land, a.Namen.GibtOrt(land, ort) ? ort : a.Namen.Orte(land).First());
        n.WuerfleAussehen(Wuerfel);
        int trenn = name.IndexOf(' ');
        return Wuerfler.Lege(n, K.Heute.Year, trenn < 0 ? name : name[..trenn], trenn < 0 ? "" : name[(trenn + 1)..], geboren, talent, feld, werte, codes.Select(c => a.Eigenschaften.Finde(c)).OfType<Eigenschaft>().Distinct().Select(e => e.Nr).ToList());
    }

    /// <summary>Zehn der Vorgefertigten kommen erst später dazu, der letzte 1979.</summary>
    private void PlaneSpaetereFiguren()
    {
        int nr = 0;
        foreach (var (name, f) in K.Regeln.Figuren)
        {
            nr++;
            int jahr = f.GetProperty("entry_year").GetInt32();
            if (jahr > K.Heute.Year && !K.Kern.Kartei.Namen.Contains(name)) Merke(new DateOnly(jahr, 1, 2).AddDays((int)(Fest("figur", nr) * 360)), "leute/figur", 0, 0, name);
        }
    }

    // ---- Die Legenden (P295) ----------------------------------------------------------------------------------------------------------------

    private void NimmLegende(JsonElement x)
    {
        string name = x.GetProperty("name").GetString()!;
        if (K.Kern.Kartei.Namen.Contains(name)) return;
        var h = R.D.GetProperty("hall_of_fame");
        string land = R.Laender.First(l => K.Regeln.LandDeutsch(l) == x.GetProperty("land").GetString()), heimat = x.GetProperty("heimat").GetString()!, beruf = x.GetProperty("beruf").GetString()!.Split(" oder ")[0];
        var werte = x.GetProperty("werte").EnumerateObject().Select(w => (byte)w.Value.GetInt32()).ToArray();
        var e = K.Kern.Eigenschaften;
        var codes = new[] { "koerper", "charakter", "mag" }.SelectMany(w => Codes(x, w)).Select(w => e.Alle.First(y => y.NameInDaten == w).Code);
        int geboren = x.GetProperty("geboren").GetInt32();
        var k = Baue(name, false, new DateOnly(geboren, 1, 1).AddDays((int)(Fest("legende", geboren) * 364)), land, h.GetProperty("orte").TryGetProperty(heimat, out var o) ? o.GetString()! : heimat,
            x.GetProperty("talent").GetString() switch { "Gut" => Talentstufe.Gut, "Elite" => Talentstufe.Elite, _ => Talentstufe.Aussergewoehnlich },
            (Schwerpunkt)Array.IndexOf(Begriffe.SchwerpunktInDaten.ToArray(), x.GetProperty("schwerpunkt").GetString()), werte, codes);
        // Sie klettern nichts Großes mehr, beraten und nehmen Schützlinge.
        Nimm(k, new Person { Rolle = Leuterolle.Legende, Stand = x.GetProperty("stand").GetString() == "Rente" ? Karrierestand.Rente : Karrierestand.Halbrente, Beruf = K.Regeln.Daten["kuerzel"].GetProperty("berufe").GetProperty(beruf == "Ohne Arbeit" ? "Keine" : beruf).GetString()! }, Personenart.Legende);
        if (x.GetProperty("vorgeschichte").GetString() is { } v && h.GetProperty("schaeden").TryGetProperty(v, out var s)) Krank(k.Nummer).Dauer.Add(new(Enum.Parse<Zustandsart>(s.GetString()!), Stufe.Mittel));
    }

    // ---- Organisatoren und Gäste (P152, P161) ---------------------------------------------------------------------------------------------------

    private JsonElement Stellen => K.Regeln.Daten["organisatoren_und_gaeste"].GetProperty("organisatoren");
    private int Gaeste => K.Regeln.Daten["organisatoren_und_gaeste"].GetProperty("gaeste").GetProperty("anzahl").GetInt32();

    private (string Stelle, string Land)? Vorgefertigt(string name)
    {
        foreach (var o in Stellen.GetProperty("vorgefertigt").EnumerateArray())
            if (o.GetProperty("name").GetString() == name)
            {
                string s = o.GetProperty("stelle").GetString()!;
                return (s == "Staat" ? "staat" : s == "frei" ? "frei" : s.StartsWith("frei", StringComparison.Ordinal) ? "zusaetzlich" : "verein", o.GetProperty("land").GetString()!);
            }
        return null;
    }

    /// <summary>Einer je Verein, einer frei in jedem Land mit großem Verein, zwei je Staat. Was die Vorgefertigten nicht besetzen, wird gewürfelt.</summary>
    private List<(string Land, string Stelle)> OffeneStellen()
    {
        var offen = new List<(string, string)>();
        string Code(string deutsch) => R.Laender.First(l => K.Regeln.LandDeutsch(l) == deutsch);
        foreach (var v in R.D.GetProperty("organisatoren").GetProperty("vereine_je_land").EnumerateObject()) for (int i = 0; i < v.Value.GetInt32(); i++) offen.Add((v.Name, "verein"));
        foreach (var v in Stellen.GetProperty("freie_je_land").EnumerateObject()) offen.Add((Code(v.Name), "frei"));
        foreach (var v in Stellen.GetProperty("staat").GetProperty("je_land").EnumerateObject()) for (int i = 0; i < v.Value.GetInt32(); i++) offen.Add((v.Name == "Sowjetunion" ? "RUSSIAN" : Code(v.Name), "staat"));
        foreach (var o in Stellen.GetProperty("vorgefertigt").EnumerateArray())
        {
            var (stelle, land) = Vorgefertigt(o.GetProperty("name").GetString()!)!.Value;
            offen.Remove((land == "Sowjetunion" ? "RUSSIAN" : Code(land), stelle));
        }
        return offen;
    }

    private Kletterer NimmOrganisator(string land, string stelle, bool amAnfang)
    {
        var s = Stellen;
        var alter = s.GetProperty(amAnfang ? "alter_start" : "alter_neue");
        var fuehrung = stelle == "staat" ? s.GetProperty("staat").GetProperty("fuehrung") : s.GetProperty("fuehrung");
        var o = R.D.GetProperty("organisatoren");
        var k = Wuerfle(Wuerfel, land, false, new Vorgabe((int)Wuerfel.RandInt(alter[0].GetInt32(), alter[1].GetInt32()), Wuerfel.Choice(o.GetProperty("punkte").EnumerateArray().Select(x => x.GetInt32()).ToArray()),
            Fuehrung: (int)Wuerfel.RandInt(fuehrung[0].GetInt32(), fuehrung[1].GetInt32()), KlettertNicht: true));
        string beruf = stelle == "staat" ? "PROFESSIONAL_CLIMBER" : Wuerfel.Choice(o.GetProperty("berufe").EnumerateArray().Select(x => x.GetString()!).ToArray());
        return Nimm(k, new Person { Rolle = Leuterolle.Organisator, Stelle = stelle, Beruf = beruf, Stand = Karrierestand.Halbrente }, Personenart.Organisator);
    }

    private Kletterer NimmGast(bool amAnfang)
    {
        var g = K.Regeln.Daten["organisatoren_und_gaeste"].GetProperty("gaeste");
        var alter = g.GetProperty(amAnfang ? "alter_start" : "alter_neue");
        int jahr = K.Heute.Year;
        var teile = g.GetProperty("anteile_von_30").GetProperty(jahr >= 1990 ? "1990" : "1963").EnumerateObject().ToArray();
        string was = Wuerfel.Choices(teile.Select(t => t.Name).ToArray(), teile.Select(t => t.Value.GetDouble()).ToArray())[0], land;
        if (was == "übrige") do land = R.LandDanach(Wuerfel, jahr); while (jahr <= g.GetProperty("nicht_aus").GetProperty("bis").GetInt32() && (R.IstOst(land) || land == "CHINESE"));
        else if (was.StartsWith("Australien", StringComparison.Ordinal)) land = Wuerfel.Choice(new[] { "AUSTRALIAN", "NEW_ZEALANDER" });
        else land = R.Laender.First(l => K.Regeln.LandDeutsch(l) == was);
        var k = Wuerfle(Wuerfel, land, false, new Vorgabe((int)Wuerfel.RandInt(alter[0].GetInt32(), alter[1].GetInt32()), Wuerfel.Choice(new[] { 14, 20 }), Hoechstens: g.GetProperty("klettern")[1].GetInt32()));
        return Nimm(k, new Person { Rolle = Leuterolle.Gast, Beruf = "WEALTHY", Stand = Karrierestand.Halbrente }, Personenart.Gast);
    }

    public void GibStelle(int wer, string stelle)
    {
        if (_person.Finde(wer) is not { } p || !K.Bestand.Lebt(wer) || p.Stelle == stelle) return; if (p is { Rolle: Leuterolle.Organisator, Stelle: "frei" } && stelle == "verein") StelleIstFrei(p, Wer(wer).Land);
        if (wer != K.Spieler) p.Rolle = Leuterolle.Organisator; p.Stelle = stelle;
    }
    public int NeuerOrganisator(string land, string stelle) => NimmOrganisator(land, stelle, false).Nummer;

    /// <summary>
    /// Hört ein freier, einer vom Staat oder ein Gast auf, kommt ein neuer (P161). Wer einen Verein hatte, wird von dort ersetzt, das macht Thema 5.
    /// </summary>
    private void StelleIstFrei(Person p, string land)
    {
        if (p.Rolle == Leuterolle.Gast) Merke(K.Heute.AddDays(1 + (int)Wuerfel.RandRange(365)), "leute/gast");
        else if (p is { Rolle: Leuterolle.Organisator, Stelle: "frei" or "staat" })
        {
            // Mit der Sowjetunion ist 1990 Schluss, Russland hat danach immer einen freien
            bool ausgesorgt = p.Stelle == "staat" && land != "CHINESE" && K.Heute.Year >= 1990;
            Merke(K.Heute.AddDays(p.Stelle == "staat" ? 1 : 1 + (int)Wuerfel.RandRange(365)), "leute/stelle", 0, 0, land + "|" + (ausgesorgt ? "frei" : p.Stelle));
        }
        p.Stelle = "";
    }

    /// <summary>Jemand Gewürfeltes, der heute in die Welt kommt.</summary>
    private Kletterer Wuerfle(Zufall r, string land, bool nachwuchs, Vorgabe? v = null) => Wuerfler.Wuerfle(r, K.Heute, land, nachwuchs, v);
    private Wuerfler Wuerfler => _wuerfler ??= new Wuerfler(K.Kern.Anlage, K.Kern.Kartei, R);
    private Wuerfler? _wuerfler;

    // ---- Verwandte (P203) ----------------------------------------------------------------------------------------------------------------------

    private JsonElement Verwandte => K.Regeln.Daten["beziehungen_1963"].GetProperty("verwandte");
    private double VerwandteJe => Verwandte.GetProperty("anteil_mit_verwandtem").GetDouble();
    private readonly List<(int A, int B, string Was)> _verwandt = new();

    /// <summary>Bruder, Schwester, Zwilling oder Cousin. Ein Paar sind zwei von hundert, deshalb würfelt man es nur bei jedem zweiten.</summary>
    private Kletterer? Verwandter(Kletterer a)
    {
        var d = Verwandte;
        var teile = d.GetProperty("davon").EnumerateObject().ToArray();
        string was = Wuerfel.Choices(teile.Select(t => t.Name).ToArray(), teile.Select(t => t.Value.GetDouble()).ToArray())[0];
        bool cousin = was == "Cousins";
        int alter = a.Alter(K.Heute);
        if (was != "Zwillinge")
        {
            var ab = d.GetProperty(cousin ? "abstand_cousins_jahre" : "abstand_geschwister_jahre");
            int um = (int)Wuerfel.RandInt(ab[0].GetInt32(), ab[1].GetInt32());
            alter = alter - um >= 18 && Wuerfel.Random() < .5 || alter + um > 60 ? alter - um : alter + um;
        }
        if (alter < (Startregeln.Staatskader(a.Land, K.Heute.Year) ? 20 : 18)) return null;
        var feld = !cousin && Wuerfel.Random() < d.GetProperty("schwerpunkt_gleich_geschwister").GetDouble() ? a.Schwerpunkt : (Schwerpunkt?)null;
        var b = Wuerfle(Wuerfel, a.Land, false, new Vorgabe(alter, Ort: cousin ? null : a.Heimat, Nachname: cousin || a.Nachname.Length == 0 ? null : a.Nachname, Liste: a.Namensliste, Feld: feld));
        if (was == "Zwillinge") b.Geburtstag = a.Geburtstag;
        Nimm(b, new Person());
        _verwandt.Add((a.Nummer, b.Nummer, was));
        return b;
    }

    /// <summary>Verwandte vertrauen sich von Anfang an, wie gut sie sich verstehen, hängt am Charakter.</summary>
    private void VerbindeVerwandte(int a, int b, string was)
    {
        var d = Verwandte;
        var w = d.GetProperty("beziehung").GetProperty(was == "Zwillinge" ? "Geschwister" : was);
        K.Beziehungen.SindVerwandt(a, b);
        double um = R.Paarpunkte(Wer(a), Wer(b), d.GetProperty("passendes_paar").GetDouble(), d.GetProperty("gegensatz").GetDouble());
        Kennen(a, b, w[0].GetDouble() + um, w[1].GetDouble() + um);
    }

    // ---- Was vorher war (P212) -----------------------------------------------------------------------------------------------------------------

    public IReadOnlyList<FruehereTour> Vorgeschichte(int wer)
    {
        var k = Wer(wer);
        int stufe = Math.Max(k[Faehigkeit.Fels], k[Faehigkeit.Eis]), ab = k.Geburtstag.Year + 18, zahl = 0;
        if (Rolle(wer) == Leuterolle.Gast) return Array.Empty<FruehereTour>();
        // Aus der Kindheit weiß man es genau, auch bevor sie in die Welt übernommen ist
        if (wer == K.Spieler && _mentor != 0) return HatKindheit ? K.Kern.Kindheit!.Touren.ToArray() : _fruehereTouren;
        var l = new List<FruehereTour>();
        // Zwei verschiedene Touren im Jahr, höchstens dreißig. Jede dritte liegt eine Stufe unter seinem Können, höchstens auf 7, die anderen zwei darunter, höchstens auf 6
        for (int jahr = ab; jahr < K.Heute.Year && zahl < 30; jahr++)
            for (int i = 0; i < 2 && zahl < 30; i++, zahl++) l.Add(new(jahr, Math.Max(1, zahl % 3 == 0 ? Math.Min(7, stufe - 1) : Math.Min(6, stufe - 2))));
        return l;
    }
}
