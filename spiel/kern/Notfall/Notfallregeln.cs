using System.Text.Json;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Notfall;

/// <summary>Wer in dieser Gegend und diesem Jahr von außen kommt (P151).</summary>
public enum Rettungsstufe : byte { Niemand, ZuFuss, Selten, Schnell, Bergrettung }

/// <summary>Die Rettung in einer Gegend in einem Jahr. Ob jemand versichert ist, ändert daran nie etwas.</summary>
public sealed record Rettungsdienst(string Region, Rettungsstufe Stufe, int Jahr, double HubschrauberBisM, double FlugM, double EinsatzM, bool AmSeil)
{
    public bool Hubschrauber => Stufe >= Rettungsstufe.Selten;
    /// <summary>Kommt jemand zu Fuß bis zum Fuß der Route?</summary>
    public bool AmFuss => Stufe is Rettungsstufe.ZuFuss or Rettungsstufe.Bergrettung;
    /// <summary>Steigt ein Trupp auch hinauf?</summary>
    public bool SteigtHoch => Stufe == Rettungsstufe.Bergrettung;
    /// <summary>Was ein Einsatz kostet, auch ein vergeblicher. Bezahlt wird je Einsatz und nicht je Person.</summary>
    public double Kosten(int fluege) => EinsatzM + fluege * FlugM;
}

/// <summary>Von wo die Rettung losfährt (RETTUNG Punkt 3).</summary>
/// <param name="FahrtKm">Straße bis dorthin, wo die Touren losgehen.</param>
/// <param name="FlugKm">So weit fliegt der nächste Hubschrauber bis zum Berg.</param>
/// <param name="AusDerWandAb">Erst ab diesem Jahr holt der Hubschrauber jemanden direkt aus steiler Wand.</param>
/// <param name="VorherStunden">Vor <paramref name="BisJahr"/> dauerte es so viel länger, bis die Leute beisammen waren.</param>
public sealed record Stuetzpunkt(string Name, double FahrtKm, double FlugKm, int BisJahr = 0, double VorherStunden = 0, int AusDerWandAb = 0);

/// <summary>Was es braucht, um jemanden über ein Stück hinunterzubringen.</summary>
public readonly record struct Transport(int Helfer, double Stunden);

/// <summary>
/// Alles, was am Notfall Regel und Zahl ist (P72, P151, P178, P308): tragen und ablassen, wer von außen kommt, suchen. Ohne eigenen Stand, gewürfelt wird hier nichts.
/// Wie lange jemand durchhält und wer suchen geht, steht schon bei <see cref="Krisenregeln"/>, wie viel jemand für einen anderen in Kauf nimmt, bei <see cref="Entscheidung"/>.
/// </summary>
public sealed class Notfallregeln
{
    public Krisenregeln Krise { get; }
    public Entscheidung E { get; }
    public Verschollenregeln Verschollen { get; }
    public Heimwegregeln Heimweg { get; }

    private readonly double _gehen, _flach, _schnee, _steil, _ueber7000, _ueber8000, _einsatz; private readonly int[] _helfer; private readonly int _ueber7000Helfer, _seilAb;
    private readonly int[] _jahre, _flugJahre; private readonly double[] _flug; private readonly Dictionary<string, Rettungsstufe[]> _regionen; private readonly Dictionary<int, string> _nachNummer; private readonly Dictionary<string, string> _nachLand, _angenommen; private readonly Dictionary<int, string> _land = new();
    private readonly JsonElement _jahreswerte; private readonly Tabelle _irrtum;

    public double StundenAmTag { get; }
    /// <summary>So lange packen die anderen, bevor sie das Lager verlassen (P192).</summary>
    public double PackenTage { get; }
    public double SteilMJeStunde => _steil;
    public (double Von, double Bis) SeltenTage { get; }
    /// <summary>ANNAHME: P151 sagt nur "am selben Tag".</summary>
    public (double Von, double Bis) SchnellStunden { get; }
    /// <summary>Ab diesem Jahr hat auf Bergen mit Bergrettung jede Gruppe ein Telefon dabei (Frage 1 in BERICHT_EICHEN_C).</summary>
    public int TelefonAb { get; }
    public int TruppLeute { get; }
    public int[] TruppPunkte { get; }
    public int[] LeiterPunkte { get; }
    /// <summary>ANNAHME: Flacher als das muss es sein, damit ein Hubschrauber landen kann.</summary>
    public double LandenBisGrad { get; }
    /// <summary>ANNAHME: Ab hier wird im Schnee gezogen statt getragen.</summary>
    public double SchneehangAbGrad { get; }
    /// <summary>ANNAHME: So weit hört oder sieht man einander.</summary>
    public double RufweiteM { get; }
    /// <summary>ANNAHME: Mit weniger Energie hilft keiner mehr beim Tragen (P72 sagt nur "genug").</summary>
    public double HelferEnergieAb { get; }
    /// <summary>Er hat mich gerettet, er hat mich zurückgelassen: Vertrauen und Sympathie (P130).</summary>
    public (double Vertrauen, double Sympathie) HatGerettet { get; }
    public (double Vertrauen, double Sympathie) HatZurueckgelassen { get; }
    public double SuchrundeStunden { get; }
    public int RundenAmTag { get; }
    /// <summary>ANNAHME: Höher oben bleibt ein Toter liegen.</summary>
    public double ToterHoechstensM { get; }

    public Notfallregeln(Func<string, JsonElement> daten, Entscheidung e, Krisenregeln krise)
    {
        E = e; Krise = krise; static double Z(JsonElement x, string n) => x.GetProperty(n).GetDouble(); static (double, double) Spanne(JsonElement x, string n) => (x.GetProperty(n)[0].GetDouble(), x.GetProperty(n)[1].GetDouble());
        var d = daten("notfall"); var t = d.GetProperty("tragen"); _gehen = Z(t, "gehen_zeit_mal"); _flach = Z(t, "flach_zeit_mal"); _schnee = Z(t, "schnee_m_je_stunde"); _steil = Z(t, "steil_m_je_stunde"); _ueber7000 = Z(t, "ueber_7000_zeit_mal"); _ueber8000 = Z(t, "ueber_8000_m_je_stunde"); StundenAmTag = Z(t, "stunden_am_tag");
        var r = d.GetProperty("rettung"); SeltenTage = Spanne(r, "selten_tage"); TruppLeute = (int)Z(r, "trupp_leute"); TelefonAb = (int)Z(r, "telefon_ab"); TruppPunkte = Jahreswerte.Ganze(r.GetProperty("trupp_punkte")); LeiterPunkte = Jahreswerte.Ganze(r.GetProperty("leiter_punkte")); _seilAb = (int)Z(r, "bergrettung_am_seil_ab"); _einsatz = Z(r, "einsatz_m"); _flugJahre = Jahreswerte.Ganze(r.GetProperty("jahre")); _flug = Jahreswerte.Zahlen(r.GetProperty("flug_m"));
        var a = d.GetProperty("annahmen"); SchnellStunden = Spanne(a, "schnell_stunden"); LandenBisGrad = Z(a, "landen_bis_grad"); SchneehangAbGrad = Z(a, "schneehang_ab_grad"); RufweiteM = Z(a, "rufweite_m"); HelferEnergieAb = Z(a, "helfer_energie_ab"); SuchrundeStunden = Z(a, "suchrunde_stunden"); RundenAmTag = (int)Z(a, "runden_am_tag"); ToterHoechstensM = Z(a, "toter_hoechstens_m");
        var lo = d.GetProperty("loskommen"); _losJahre = Jahreswerte.Ganze(lo.GetProperty("jahre")); _losTrupp = Jahreswerte.Zahlen(lo.GetProperty("trupp")); _losFrei = Jahreswerte.Zahlen(lo.GetProperty("freiwillige")); _losFlug = Jahreswerte.Zahlen(lo.GetProperty("hubschrauber")); _fahrt = Z(lo, "fahrt_kmh"); UmwegMal = Z(lo, "umweg_mal"); _zustieg = Z(lo, "zustieg_kmh"); _zustiegHoch = Z(lo, "zustieg_m_je_stunde"); _flugKmh = Z(lo, "flug_kmh"); AbsetzenStunden = Z(lo, "absetzen_stunden");
        foreach (var p in d.GetProperty("stuetzpunkte").EnumerateObject()) if (p.Value.ValueKind == JsonValueKind.Object) { var s = new Stuetzpunkt(p.Value.TryGetProperty("name", out var na) ? na.GetString()! : "", Z(p.Value, "fahrt_km"), Z(p.Value, "flug_km"), p.Value.TryGetProperty("bis_jahr", out var bj) ? bj.GetInt32() : 0, p.Value.TryGetProperty("vorher_stunden", out var vs) ? vs.GetDouble() : 0, p.Value.TryGetProperty("aus_der_wand_ab", out var aw) ? aw.GetInt32() : 0); if (int.TryParse(p.Name, out int nr)) _stuetzpunkte[nr] = s; else _sonst = s; }
        var be = d.GetProperty("bemerken"); NahM = Z(be, "nah_m"); ZeichenM = Z(be, "zeichen_m"); var ohne = be.GetProperty("ohne_bescheid_tage"); _ohneBescheid = new[] { Z(ohne, "zusammen"), Z(ohne, "freunde"), Z(ohne, "allein") };
        var fe = d.GetProperty("festsitzen"); _bandStunden = Z(fe, "band_stunden"); _griffeMinuten = Z(fe, "griffe_minuten"); _stehtJePunkt = Z(fe, "je_punkt_mal"); BandBisGrad = Z(fe, "band_bis_grad"); ErstWartenStunden = Z(fe, "erst_warten_minuten") / 60;
        var b = d.GetProperty("beziehung"); HatGerettet = Spanne(b, "gerettet"); HatZurueckgelassen = Spanne(b, "zurueckgelassen");
        var g = d.GetProperty("gegenden"); static Dictionary<string, string> W(JsonElement x) => x.EnumerateObject().ToDictionary(p => p.Name, p => p.Value.GetString()!, StringComparer.Ordinal);
        _nachNummer = W(g.GetProperty("nach_nummer")).ToDictionary(p => int.Parse(p.Key, System.Globalization.CultureInfo.InvariantCulture), p => p.Value); _nachLand = W(g.GetProperty("nach_land")); _angenommen = W(g.GetProperty("angenommen"));
        foreach (var m in daten("massivliste").EnumerateArray()) if (m.TryGetProperty("land", out var l) && l.ValueKind == JsonValueKind.String) _land[m.GetProperty("nr").GetInt32()] = l.GetString()!.Split(';')[0].Trim();
        var re = daten("rettung_regionen"); _jahre = Jahreswerte.Ganze(re.GetProperty("jahre")); _regionen = re.GetProperty("regionen").EnumerateObject().ToDictionary(p => p.Name, p => p.Value.EnumerateArray().Select(x => Stufe(x.GetString()!)).ToArray(), StringComparer.Ordinal);
        PackenTage = Z(daten("leiten").GetProperty("rueckmarsch"), "packen_tage"); var k = daten("wenn_es_schiefgeht"); var h = k.GetProperty("rettung_helfer"); _helfer = new[] { (int)Z(h, "flach"), (int)Z(h, "schnee"), (int)Z(h, "steil") }; _ueber7000Helfer = (int)Z(h, "ueber_7000_mehr"); _irrtum = new Tabelle(k.GetProperty("irrtum_fuehrung")); _jahreswerte = daten("werte_nach_jahr");
        Verschollen = new Verschollenregeln(daten("verschollen")); Heimweg = new Heimwegregeln(k.GetProperty("heimweg_allein"), k.GetProperty("verletzt_heim"));
        foreach (string region in _nachNummer.Values.Concat(_nachLand.Values).Concat(_angenommen.Values)) if (!_regionen.ContainsKey(region)) throw new InvalidDataException("Rettung, Region " + region);
    }
    private static Rettungsstufe Stufe(string s) => s switch { "niemand" => Rettungsstufe.Niemand, "zu_fuss" => Rettungsstufe.ZuFuss, "selten" => Rettungsstufe.Selten, "schnell" => Rettungsstufe.Schnell, "bergrettung" => Rettungsstufe.Bergrettung, _ => throw new InvalidDataException("Rettungsstufe " + s) };

    // ---- Wer von außen kommt (P151) ------------------------------------------------------------------------------------------------------------------

    /// <summary>Die Zeile aus P151, die für diese Karte gilt.</summary>
    /// <param name="nummer">Nummer in der Massivliste.</param>
    /// <param name="landDerSeite">Von welchem Land aus man den Berg angeht, wenn er auf einer Grenze steht. Ohne Angabe das erste der Karte.</param>
    public string Region(int nummer, string? landDerSeite = null)
    {
        if (landDerSeite is null && _nachNummer.TryGetValue(nummer, out var r)) return r; string land = landDerSeite ?? _land.GetValueOrDefault(nummer) ?? "";
        return _nachLand.GetValueOrDefault(land) ?? _angenommen.GetValueOrDefault(land) ?? throw new ArgumentException($"Keine Rettungsregion für Karte {nummer} ({land})");
    }
    /// <summary>Nummer aus dem Namen des Ordners, etwa 6 aus massiv_06_eiger_moench_jungfrau.</summary>
    public static int Kartennummer(string ordner) => ordner.Split('_') is { Length: > 1 } t && int.TryParse(t[1], out int nr) ? nr : 0;

    public Rettungsdienst Dienst(string region, int jahr)
    {
        var s = (Rettungsstufe)(int)Jahreswerte.InStufen(_jahre, _regionen[region].Select(x => (double)x).ToArray(), jahr);
        return new(region, s, jahr, Jahreswerte.InStufen(Jahreswerte.Ganze(_jahreswerte.GetProperty("jahre")), Jahreswerte.Zahlen(_jahreswerte.GetProperty("in_stufen").GetProperty("hubschrauber_rettet_bis_m")), jahr), Jahreswerte.InStufen(_flugJahre, _flug, jahr), _einsatz, s == Rettungsstufe.Schnell || s == Rettungsstufe.Bergrettung && jahr >= _seilAb);
    }

    /// <summary>Hat jede Gruppe hier ein Telefon dabei?</summary>
    public bool Telefon(Rettungsdienst d) => d.Stufe == Rettungsstufe.Bergrettung && d.Jahr >= TelefonAb;
    /// <summary>Kann der Hubschrauber jemanden von hier holen, wenn das Wetter passt?</summary>
    public bool KannHolen(Rettungsdienst d, double hoehe, double grad, int karte = 0) => !(grad >= WandAbGrad && d.Jahr < Stuetzpunkt(karte).AusDerWandAb) && d.Hubschrauber && hoehe <= d.HubschrauberBisM && (d.AmSeil || grad <= LandenBisGrad);
    /// <summary>Er fliegt nur bei Tag und nie bei Sturm, Schneefall oder Nebel. ANNAHME: Regen und Gewitter zählen wie Schneefall.</summary>
    public static bool Fliegt(in Wetterlage w) => !w.Dunkel && !w.Sturm && !w.Niederschlag && !w.Nebel && !w.Gewitter;

    // ---- Wie schnell jemand kommt (RETTUNG Punkt 3) --------------------------------------------------------------------------------------------------

    private readonly int[] _losJahre; private readonly double[] _losTrupp, _losFrei, _losFlug, _ohneBescheid; private readonly double _fahrt, _zustieg, _zustiegHoch, _flugKmh, _bandStunden, _griffeMinuten, _stehtJePunkt; private readonly Dictionary<int, Stuetzpunkt> _stuetzpunkte = new(); private readonly Stuetzpunkt _sonst = new("", 15, 40);
    /// <summary>Um so viel länger ist ein Weg als die Luftlinie.</summary>
    public double UmwegMal { get; }
    /// <summary>So lange braucht es, Leute oder eine Last vom Hubschrauber abzusetzen.</summary>
    public double AbsetzenStunden { get; }
    /// <summary>Bis so weit erkennt man von selbst, dass einer in Not ist, und so weit Zeichen mit bloßem Auge. Mit dem Fernglas reicht es bis zur Sichtgrenze der Karte.</summary>
    public double NahM { get; } public double ZeichenM { get; }
    /// <summary>Bis zu dieser Steilheit steht man wie auf einem Band, darüber an kleinen Griffen.</summary>
    public double BandBisGrad { get; }
    /// <summary>So lange wartet, wer nach einer Lawine erst nachsieht, ob noch etwas kommt.</summary>
    public double ErstWartenStunden { get; }

    public Stuetzpunkt Stuetzpunkt(int karte) => _stuetzpunkte.GetValueOrDefault(karte) ?? _sonst;
    /// <summary>Steht in den Daten, von wo die Rettung hier kommt? Sonst zählt noch der Fußweg vom nächsten Ort.</summary>
    public bool KenntStuetzpunkt(int karte) => _stuetzpunkte.ContainsKey(karte);
    /// <summary>Stunden vom Anruf, bis die Leute dort sind, wo die Touren losgehen.</summary>
    /// <param name="fussM">So weit und so hoch ist es zu Fuß vom nächsten Ort, wenn dort keine Straße hinführt.</param>
    public double BisZumAusgangspunkt(Rettungsdienst d, int karte, double fussM = 0, double hochM = 0)
    {
        var s = Stuetzpunkt(karte); double los = Jahreswerte.InStufen(_losJahre, d.Stufe == Rettungsstufe.ZuFuss ? _losFrei : _losTrupp, d.Jahr) + (d.Jahr < s.BisJahr ? s.VorherStunden : 0); return los + s.FahrtKm / _fahrt + fussM / 1000 / _zustieg + Math.Max(0, hochM) / _zustiegHoch;
    }
    /// <summary>Stunden vom Anruf, bis ein Hubschrauber hier sein kann, wenn er gleich fliegen darf.</summary>
    public double BisZumFlug(Rettungsdienst d, int karte) => (d.Stufe == Rettungsstufe.Schnell ? SchnellStunden.Von : 0) + Jahreswerte.InStufen(_losJahre, _losFlug, d.Jahr) + Stuetzpunkt(karte).FlugKm / _flugKmh;

    private const double WandAbGrad = 60;

    // ---- Vermisst werden, ohne dass jemand Bescheid weiß (RETTUNG Punkt 1) ---------------------------------------------------------------------------

    /// <summary>So viele Tage nach der üblichen Rückkehr merkt es zuhause jemand, dem man nichts gesagt hat.</summary>
    public double OhneBescheidTage(Zuhause wer) => _ohneBescheid[(int)wer];

    // ---- Festsitzen (RETTUNG Punkt 2) ----------------------------------------------------------------------------------------------------------------

    /// <summary>So viele Stunden kann einer hier noch stehen, ohne Seil, je nach Platz, Kraft und Nerven.</summary>
    public double StehtStunden(bool band, double kraft, double nerven, double energie) => (band ? _bandStunden : _griffeMinuten / 60) * Math.Clamp(Math.Pow(_stehtJePunkt, kraft + nerven - 10), .5, 2) * Math.Clamp(energie / 100, .1, 1);

    // ---- Hinunterbringen (P72) -----------------------------------------------------------------------------------------------------------------------

    /// <summary>Wie viele es für dieses Stück braucht und wie lange es dauert.</summary>
    /// <param name="hoehenmeter">Unter 0 geht es hinunter. ANNAHME: Muss man ihn ein Stück hinaufbringen, dauert es gleich lang.</param>
    /// <param name="sonstStunden">So lange brauchen sie hier ohne ihn.</param>
    /// <param name="hilftMit">Nur über 8.000 m wichtig.</param>
    /// <returns>null, wenn es so nicht geht.</returns>
    public Transport? Bringe(Bergegelaende wo, double hoehe, double hoehenmeter, double sonstStunden, bool hilftMit)
    {
        if (hoehe > 8000 && !hilftMit) return null; double m = Math.Abs(hoehenmeter);
        double h = wo switch { Bergegelaende.Flach => sonstStunden * _flach, Bergegelaende.Schnee => m / _schnee, _ => m / _steil }; if (hoehe > 7000) h *= _ueber7000; if (hoehe > 8000) h = Math.Max(h, m / _ueber8000);
        return new(_helfer[(int)wo] + (hoehe > 7000 ? _ueber7000Helfer : 0), Math.Max(h, sonstStunden));
    }
    /// <summary>Tragen, ziehen oder ablassen? Wo geklettert oder abgeseilt wird, geht es am Seil. ANNAHME: Unter 25 Grad wird getragen, darüber in Schnee und auf dem Gletscher gezogen und im Fels abgelassen.</summary>
    public Bergegelaende Gelaendeart(Unterwegs u, Stelle st, DateOnly tag)
    {
        if (st.Klettern || st.Abseilen) return Bergegelaende.Steil; var g = u.Rechnung.G; int f = st.FeldVon; foreach (var x in st.Glieder) if (g.Steil[x.Feld] > g.Steil[f]) f = x.Feld;
        return g.Steil[f] < SchneehangAbGrad ? Bergegelaende.Flach : g.Gletscher[f] == 0 && u.Rechnung.V.Schnee(tag, 12).Stufe(f) == Schneestufe.Keiner ? Bergegelaende.Steil : Bergegelaende.Schnee;
    }
    /// <summary>Wer mit einem oder zwei Helfern noch geht, braucht doppelt so lang.</summary>
    public double GehtMit(double sonstStunden) => sonstStunden * _gehen;

    /// <summary>Wie gut jemand schätzt, wie lange ein anderer durchhält (P170). Der Irrtum ist so groß wie beim Leiter, hier zählt das Überleben.</summary>
    /// <param name="zufall">Eine Zahl aus der Normalverteilung, einmal je Notfall gezogen.</param>
    public double Schaetzt(double tage, double ueberleben, double zufall) => tage * Math.Exp(zufall * _irrtum[ueberleben]);

    // ---- Suchen (P170, P179) -------------------------------------------------------------------------------------------------------------------------

    private static string Sicht(Bergwetter w) => w switch { Bergwetter.Wind => "wind", Bergwetter.WindSchnee => "wind_schnee", Bergwetter.Schnee => "schnee", Bergwetter.Nebel or Bergwetter.WindNebel => "nebel", Bergwetter.Sturm or Bergwetter.Gewitter => "sturm", _ => "gut" };
    /// <summary>Chance, jemanden in so vielen Stunden zu finden.</summary>
    /// <param name="ort">1 heute gesehen, 0,7 Plan bekannt, 0,3 nur die Richtung, 0 gar nichts.</param>
    /// <param name="felder">Auf so vielen Feldern kann er sein. Sind es mehr, als sie schaffen, gilt nur der Anteil.</param>
    public double Findet(Wissensregeln wissen, double orientierung, double ueberleben, double ort, double stunden, Bergwetter wetter, double felder) =>
        E.R.FindetVermissten(orientierung, ueberleben, ort, stunden, wetter) * Math.Min(1, Math.Floor(wissen.SucheFelderJeStunde * wissen.SucheSicht(Sicht(wetter)) * stunden) / Math.Max(1, felder));
}
