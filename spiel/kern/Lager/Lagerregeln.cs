using System.Text.Json;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

/// <summary>Womit man die Nacht verbringt (P123).</summary>
public enum Unterkunft : byte { ImSeil, OhneSchutz, Windmauer, Biwaksack, Haengematte, Portaledge, PortaledgeSturm, Schneehoehle, Zelt, Huette }

/// <summary>Wie der Platz im Wind liegt (P118).</summary>
public enum Windschutz : byte { Geschuetzt, Normal, Ausgesetzt }

/// <summary>Was an einem Feld geht. <paramref name="Stunden"/> gilt für zwei Leute bei gutem Wetter, die Schneehöhle für mittleres Können.</summary>
/// <param name="Stufe">Man muss erst eine Stufe in Schnee, Eis oder Fels graben.</param>
/// <param name="Mehrere">Platz für mehr als ein kleines Zelt.</param>
/// <param name="Bohrhaken">So viele Bohrhaken braucht es, weil keine Haken halten. Sie bleiben stecken.</param>
/// <param name="Liegen">Man kann liegen, sonst sitzt man nur.</param>
public readonly record struct Bauplatz(Unterkunft Was, double Stunden, bool Stufe = false, bool Mehrere = false, int Bohrhaken = 0, bool Liegen = true);

/// <summary>Zahlen und Regeln zu Lagern und Vorräten aus daten/lager.json (S3.6). Ohne eigenen Stand.</summary>
public sealed class Lagerregeln
{
    public double SchlafplatzKg { get; }
    public double RationKg { get; }
    public double MaterialKg { get; }
    private readonly double _zeltFlach, _zeltSchnee, _zeltSteil, _hochSturm, _hochAb, _allein, _wieder, _flachlegen, _hoehleAbCm, _mauer, _matte, _matteAb, _ledge, _ledgeAb, _bohr;
    private readonly int _bohrZahl, _rissBis;
    private readonly Tabelle _hoehle, _hoehleKlappt, _reicht;
    internal readonly double SchutzMeter, SchutzHoehe;
    public Talwind Tal { get; }
    internal readonly double[] SchneeMal, Sturm, Orkan, Weht;
    internal readonly double AndererTag, SchneeStufe, BewohntMal, FlachMal, BesserMal, UeberlebenWeniger, SetztSich, Tauen, Regen, AbgedecktMal, FlascheJahr, SeilMal, BruchTage, FirnTage;
    internal readonly int BesserAb;
    private readonly double _flickenAb, _wandWeniger;
    public double FlickenStunden { get; }
    public double AbdeckenStunden { get; }
    public double StangeKg { get; }
    private readonly double _sichtbar, _stoff, _verloren, _suchen, _suchenMax, _stange, _frei, _freiTief, _freiAllein, _freiHoch, _strecken;
    private readonly (double Ab, double Tage)[] _essen;
    private readonly int _huette, _schachtel, _winterraum;

    public Lagerregeln(JsonElement d)
    {
        static double Z(JsonElement o, string n) => o.GetProperty(n).GetDouble();
        static double[] JePlatz(JsonElement o) => Enum.GetNames<Windschutz>().Select(n => Z(o, n)).ToArray();
        SchlafplatzKg = Z(d, "schlafplatz_kg"); RationKg = Z(d, "ration_kg"); MaterialKg = Z(d, "material_kg");
        var b = d.GetProperty("bauen"); var z = b.GetProperty("zelt_stunden");
        _zeltFlach = Z(z, "flach"); _zeltSchnee = Z(z, "schnee"); _zeltSteil = Z(z, "eis_oder_fels"); _hochSturm = Z(b, "hoch_oder_sturm_mal"); _hochAb = Z(b, "hoch_ab_m"); _allein = Z(b, "allein_mal"); _wieder = Z(b, "wieder_aufstellen_mal"); _flachlegen = Z(b, "flachlegen_stunden_je_zelt");
        _hoehle = new Tabelle(b.GetProperty("schneehoehle_stunden")); _hoehleKlappt = new Tabelle(b.GetProperty("schneehoehle_klappt")); _hoehleAbCm = Z(b, "schneehoehle_ab_cm"); _mauer = Z(b, "windmauer_stunden");
        _matte = Z(b.GetProperty("haengematte"), "stunden"); _matteAb = Z(b.GetProperty("haengematte"), "ab_grad"); _ledge = Z(b.GetProperty("portaledge"), "stunden"); _ledgeAb = Z(b.GetProperty("portaledge"), "ab_grad"); _wandWeniger = Z(b, "schlafplatz_angeschlagen_weniger");
        _bohrZahl = b.GetProperty("bohrhaken").GetProperty("zahl").GetInt32(); _bohr = Z(b.GetProperty("bohrhaken"), "stunden"); _rissBis = b.GetProperty("haken_halten_bis_riss").GetInt32();
        var h = d.GetProperty("huette"); _huette = h.GetProperty("plaetze").GetInt32(); _schachtel = h.GetProperty("biwakschachtel").GetInt32(); _winterraum = h.GetProperty("winterraum").GetInt32();
        var w = d.GetProperty("windschutz"); SchutzMeter = Z(w, "meter"); SchutzHoehe = Z(w, "hoehe_m"); SchneeMal = JePlatz(w.GetProperty("schnee_mal")); Tal = new Talwind(d);
        var t = d.GetProperty("zelt"); Sturm = JePlatz(t.GetProperty("sturmtag")); Orkan = JePlatz(t.GetProperty("orkantag")); AndererTag = Z(t, "anderer_tag"); SchneeStufe = Z(t, "schnee_je_stufe_cm"); BewohntMal = Z(t, "bewohnt_mal"); FlachMal = Z(t, "flach_mal");
        BesserAb = t.GetProperty("bessere_zelte").GetProperty("ab_jahr").GetInt32(); BesserMal = Z(t.GetProperty("bessere_zelte"), "mal"); UeberlebenWeniger = Z(t, "ueberleben_hoechstens_weniger"); _flickenAb = Z(t.GetProperty("flicken"), "ab_ueberleben"); FlickenStunden = Z(t.GetProperty("flicken"), "stunden");
        var s = d.GetProperty("schnee_auf_lager"); SetztSich = Z(s, "setzt_sich"); Tauen = Z(s, "tauen"); Regen = Z(s, "regen");
        var f = d.GetProperty("finden"); _sichtbar = Z(f, "sichtbar_bis_cm"); _stoff = Z(f, "stoff_bis_cm"); _verloren = Z(f, "verloren_ab_cm"); _suchen = Z(f, "je_punkt_orientierung"); _suchenMax = Z(f, "hoechstens"); _stange = Z(f, "stange_mal"); _frei = Z(f, "freilegen_stunden"); _freiTief = Z(f, "freilegen_tief_stunden"); _freiAllein = Z(f, "allein_mal"); _freiHoch = Z(f, "hoch_mal");
        var v = d.GetProperty("vorraete"); Weht = JePlatz(v.GetProperty("weht_davon")); AbgedecktMal = Z(v, "abgedeckt_mal"); AbdeckenStunden = Z(v, "abdecken_stunden"); StangeKg = Z(v, "stange_kg"); FlascheJahr = Z(v, "flasche_verliert_teile_im_jahr"); SeilMal = Z(v, "seil_schlechter_mal");
        _essen = v.GetProperty("essen_haelt_tage").EnumerateObject().Select(p => (double.Parse(p.Name, System.Globalization.CultureInfo.InvariantCulture), p.Value.GetDouble())).OrderBy(p => p.Item1).ToArray();
        BruchTage = Z(d.GetProperty("gletscher_weg_nach_tagen"), "bruch"); FirnTage = Z(d.GetProperty("gletscher_weg_nach_tagen"), "firn"); _strecken = Z(d, "essen_strecken"); _reicht = new Tabelle(d.GetProperty("essen_reicht_laenger"));
    }

    // ---- Wo man was aufbauen kann (P123) --------------------------------------------------------------------------------------------------

    /// <summary>Alles, was an diesem Platz geht, das Beste zuerst. Ausrüstung und Jahr prüft, wer fragt.</summary>
    /// <param name="lager">Lagerwert des Felds, 0 Sitzbiwak bis 3 guter Platz.</param>
    /// <param name="risse">Wie gut Haken halten, 1 gute, 2 dünne, 3 kaum Risse, 4 keine.</param>
    /// <param name="schneeCm">Lockerer Schnee. Auf Firn und Gletscher ist immer genug.</param>
    /// <param name="bohrhaken">Steckt hier schon ein Stand mit Bohrhaken?</param>
    public List<Bauplatz> Moeglich(int lager, double steil, bool firn, bool eis, bool fels, int risse, double schneeCm, bool bohrhaken = false)
    {
        var l = new List<Bauplatz>(6);
        bool schnee = firn || schneeCm >= _hoehleAbCm;
        if (lager >= 2) l.Add(new(Unterkunft.Zelt, _zeltFlach, Mehrere: lager >= 3));
        else if (firn || eis || schnee) l.Add(new(Unterkunft.Zelt, eis && !schnee ? _zeltSteil : _zeltSchnee, Stufe: true));
        if (schnee) l.Add(new(Unterkunft.Schneehoehle, _hoehle[5]));
        int bohr = risse <= _rissBis || bohrhaken ? 0 : _bohrZahl;
        if (fels && steil >= _ledgeAb) { l.Add(new(Unterkunft.PortaledgeSturm, _ledge + bohr * _bohr, Bohrhaken: bohr)); l.Add(new(Unterkunft.Portaledge, _ledge + bohr * _bohr, Bohrhaken: bohr)); }
        if (fels && steil >= _matteAb) l.Add(new(Unterkunft.Haengematte, _matte + bohr * _bohr, Bohrhaken: bohr));
        if (schneeCm >= SchneeFuerMauer || firn) l.Add(new(Unterkunft.Windmauer, _mauer));
        l.Add(new(Unterkunft.Biwaksack, 0, Liegen: lager >= 1));
        if (fels && steil >= _matteAb) l.Add(new(Unterkunft.ImSeil, 0, Liegen: false));
        return l;
    }
    private double SchneeFuerMauer => _sichtbar;

    /// <summary>Dasselbe für ein Feld im Gelände.</summary>
    public List<Bauplatz> Moeglich(Stellenrechnung s, int feld, double schneeCm, bool bohrhaken = false)
    {
        var g = s.G;
        return Moeglich(g.Lager[feld], g.Steil[feld], s.IstFirn(feld), s.IstEis(feld), g.Fels[feld] > 0 && !s.IstFirn(feld) && !s.IstEis(feld), s.Risse(feld), schneeCm, bohrhaken);
    }

    /// <summary>Wie lange das Bauen wirklich dauert. Über 7.000 m oder im Sturm anderthalbmal so lang, allein doppelt so lang.</summary>
    public double Baustunden(Bauplatz p, int leute, double hoehe, bool sturm, double ueberleben = 5, bool schonGestanden = false)
    {
        if (p.Stunden <= 0) return 0;
        double t = p.Was == Unterkunft.Schneehoehle ? _hoehle[ueberleben] : p.Stunden;
        if (schonGestanden && p.Was == Unterkunft.Zelt) t *= _wieder;
        if (hoehe > _hochAb || sturm) t *= _hochSturm;
        return leute < 2 && (p.Was is Unterkunft.Zelt or Unterkunft.Portaledge or Unterkunft.PortaledgeSturm) ? t * _allein : t;
    }

    /// <summary>Chance, dass die Schneehöhle etwas wird, zum Fragen vor dem Graben. Mit Überleben 2 sind es 60 %, mit 5 sind es 85 %, ab 8 klappt es immer.</summary>
    public double SchneehoehleKlappt(double ueberleben) => _hoehleKlappt[ueberleben];

    /// <summary>
    /// Baut auf und sagt, wie lange es gedauert hat und ob es steht. Nur eine Schneehöhle kann misslingen, die Zeit ist dann trotzdem weg. Gewürfelt wird nur, wenn sie misslingen kann.
    /// Den Körpern gibt die Stunden danach <see cref="Koerperregeln.Arbeite"/>.
    /// </summary>
    /// <param name="ueberleben">Von dem, der es am besten kann.</param>
    public (double Stunden, bool Steht) Baue(Bauplatz p, int leute, double hoehe, bool sturm, double ueberleben, Zufall r, bool schonGestanden = false)
    {
        double chance = p.Was == Unterkunft.Schneehoehle ? SchneehoehleKlappt(ueberleben) : 1;
        return (Baustunden(p, leute, hoehe, sturm, ueberleben, schonGestanden), chance >= 1 || r.Random() < chance);
    }

    /// <summary>
    /// Wo man dann liegt und ob man dabei völlig durchnässt wird. In der Hängematte und im Portaledge ohne Sturmzelt passiert das bei Regen und Sturm.
    /// </summary>
    /// <param name="kunstfaser">Einem Schlafsack aus Kunstfaser macht Nässe nichts aus. Nass wird man darin trotzdem und ist es am Morgen noch.</param>
    /// <param name="zustand">Zustand von Zelt, Biwaksack oder Schlafplatz in der Wand.</param>
    public (Rastplatz Platz, bool Nass) Nacht(Unterkunft was, bool biwaksack, Schlafsack schlafsack, bool sturm, bool regen, Geraetezustand zustand = Geraetezustand.Gut, bool huetteVoll = false, bool kunstfaser = false)
    {
        // Ein angeschlagener Biwaksack hilft im Sturm nicht mehr, ein kaputter nie
        bool sack = (biwaksack || was == Unterkunft.Biwaksack) && !(was == Unterkunft.Biwaksack && (zustand == Geraetezustand.Kaputt || zustand == Geraetezustand.Angeschlagen && sturm));
        double weniger = zustand == Geraetezustand.Angeschlagen && (was is Unterkunft.Haengematte or Unterkunft.Portaledge or Unterkunft.PortaledgeSturm) ? _wandWeniger : 0;
        var art = was switch
        {
            Unterkunft.ImSeil => Platzart.ImSeil,
            Unterkunft.Windmauer => Platzart.Windmauer,
            Unterkunft.Haengematte => Platzart.Haengematte,
            Unterkunft.Portaledge => Platzart.Portaledge,
            Unterkunft.PortaledgeSturm => Platzart.PortaledgeSturm,
            Unterkunft.Schneehoehle => Platzart.Schneehoehle,
            Unterkunft.Zelt => zustand == Geraetezustand.Kaputt ? Platzart.Windmauer : Platzart.Zelt,       // Reste zählen wie eine Windmauer und gegen Kälte wie ein Biwaksack
            Unterkunft.Huette => huetteVoll ? Platzart.Basislager : Platzart.Huette,                          // Auf dem Boden erholt man sich wie im Zelt, warm ist es trotzdem
            _ => Platzart.OhneSchutz,
        };
        return (new Rastplatz(art, sack, schlafsack, weniger, kunstfaser && schlafsack != Schlafsack.Keiner), (sturm || regen) && (was is Unterkunft.Haengematte or Unterkunft.Portaledge));
    }

    /// <summary>Plätze einer Hütte (P169). Ohne bekannte Zahl 40, eine Biwakschachtel 10, im Winter ist nur ein Raum mit 10 offen.</summary>
    public int Huettenplaetze(int? bekannt, bool schachtel, bool winter)
    {
        int n = bekannt ?? (schachtel ? _schachtel : _huette);
        return winter ? Math.Min(n, _winterraum) : n;
    }

    // ---- Zelte und Vorräte liegen lassen (P118) ---------------------------------------------------------------------------------------------

    /// <summary>Wie geschützt ein Feld liegt, aus dem Gelände bis 200 m gegen den Hauptwind.</summary>
    public Windschutz Schutz(Gelaende g, int feld)
    {
        if (g.Grat[feld] != 0 || Sattel(g, feld)) return Windschutz.Ausgesetzt;
        if (g.Schutz is { } fertig) return (Windschutz)(fertig[feld] & ~(Gelaende.TalImBlatt | Gelaende.TalortImBlatt));
        return g.Hoehen is { } h ? Schutz(h, g.HauptwindGrad, g.X[feld], g.Y[feld]) : Windschutz.Normal;
    }

    /// <summary>Nur nach den Höhen gegen den Wind. <paramref name="windGrad"/> ist, woher er kommt, 0 heißt Norden. In der Karte läuft y nach Süden.</summary>
    public Windschutz Schutz(Hoehengitter h, double windGrad, double feldX, double feldY)
    {
        double a = windGrad * Math.PI / 180, dx = Math.Sin(a), dy = -Math.Cos(a), z = h.An(feldX, feldY), hoch = 0, tief = 0;
        for (double m = Math.Max(h.Res, 25); m <= SchutzMeter + 1e-9; m += Math.Max(h.Res, 25))
        {
            double x = feldX + dx * m, y = feldY + dy * m;
            if (x < 0 || y < 0 || x > (h.Nx - 1) * h.Res || y > (h.Ny - 1) * h.Res) break;
            double d = h.An(x, y) - z;
            hoch = Math.Max(hoch, d); tief = Math.Min(tief, d);
        }
        return hoch > SchutzHoehe ? Windschutz.Geschuetzt : tief < -SchutzHoehe ? Windschutz.Ausgesetzt : Windschutz.Normal;
    }

    private static bool Sattel(Gelaende g, int feld)
    {
        foreach (int o in g.OrteAmFeld(feld)) if (g.Orte[o].Art == "scharte") return true;
        return false;
    }

    /// <summary>Chance, dass ein Zelt an diesem Tag eine Stufe schlechter wird. Der Schnee darauf zählt extra.</summary>
    public double ZeltSchlechter(Windschutz schutz, Windstufe wind, int jahr, bool flach, bool bewohnt, double ueberleben = 0)
    {
        double p = AndererTag;
        if (wind >= Windstufe.Sturm)
        {
            p = (wind >= Windstufe.Orkan ? Orkan : Sturm)[(int)schutz] * (jahr >= BesserAb ? BesserMal : 1);
            if (bewohnt) p *= 1 - UeberlebenWeniger * Math.Clamp(ueberleben / 10, 0, 1);
        }
        if (bewohnt) p *= BewohntMal; else if (flach) p *= FlachMal;
        return p;
    }

    /// <summary>So lange hält Essen in dieser Höhe, in Tagen. Über 5.000 m verdirbt es nie.</summary>
    public double EssenHaelt(double hoehe) { int i = _essen.Length - 1; while (i > 0 && hoehe < _essen[i].Ab) i--; return _essen[i].Tage; }

    public bool KannFlicken(double ueberleben) => ueberleben >= _flickenAb;
    public double FlachlegenStunden(int zelte) => zelte * _flachlegen;

    /// <summary>Findet man es in einer Stunde Suchen? 1 heißt, man sieht es, 0 heißt nie. Unter mehr als 1,5 m Schnee sucht nur, wer den Platz kennt.</summary>
    public double FindenJeStunde(double schneeCm, double orientierung, bool kenntPlatz, bool stange)
    {
        if (schneeCm <= _stoff) return 1;
        if (schneeCm > _verloren || !kenntPlatz) return 0;
        return Math.Min(1, Math.Min(_suchenMax, _suchen * orientierung) * (stange ? _stange : 1));
    }

    /// <summary>Stunden zum Freilegen, unendlich wenn es verloren ist.</summary>
    public double FreilegenStunden(double schneeCm, int zelteOderDepots, int leute, double hoehe)
    {
        if (schneeCm > _verloren) return double.PositiveInfinity;
        double t = schneeCm <= _sichtbar ? _frei * zelteOderDepots : schneeCm <= _stoff ? _freiTief : _freiTief * schneeCm / 100;
        return t * (leute < 2 ? _freiAllein : 1) * (hoehe > _hochAb ? _freiHoch : 1);
    }

    /// <summary>Reicht das Essen nicht bis einen Tag nach dem geplanten Ende, gibt es halbe Rationen (P170).</summary>
    /// <param name="ueberleben">Von dem, der es im Lager am besten kann. Mit ihm reicht dasselbe länger, siehe <see cref="ReichtMal"/>.</param>
    public double RationJeTag(double rationen, int leute, double tageBisEnde, double ueberleben = 0) => rationen <= 0 ? 0 : rationen * ReichtMal(ueberleben) >= leute * (tageBisEnde + 1) - 1e-9 ? 1 : _strecken;

    /// <summary>Wievielmal so lange Essen und Gas reichen, wenn jemand mit so viel Überleben sie einteilt: bis 2 gar nicht länger, mit 5 um 10 % und ab 8 um 20 %.</summary>
    public double ReichtMal(double ueberleben) => _reicht[ueberleben];

    /// <summary>So viele Tagesrationen gehen dabei wirklich weg.</summary>
    /// <param name="satt">Wie viel jeder bekommt, 1 ist satt.</param>
    public double Verbrauch(int leute, double tage, double satt, double ueberleben) => leute * tage * satt / ReichtMal(ueberleben);
}
