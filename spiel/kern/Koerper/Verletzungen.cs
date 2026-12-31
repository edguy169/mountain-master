using System.Text.Json;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

/// <summary>Was man am Berg für jemanden tun kann (P326). Wärme gibt es von selbst im Zelt und im Schlafsack.</summary>
public enum Behandlung : byte { Verbinden, Schienen, Hoehenmedizin }

/// <summary>Ob es geht, wie lange es dauert und wie viele Einheiten Medizin es kostet. Geht es nicht, steht in <paramref name="Grund"/> der Schlüssel des Textes.</summary>
public readonly record struct Versorgung(bool Geht, double Stunden, int Medizin, string? Grund = null);

// Verletzungen aus Sturz und Treffern, Versorgen, Heilen und Sterben (P121, P322, P326)
public sealed partial class Koerperregeln
{
    private double[] _heiltage = null!;
    private double _bruchTage, _rueckfall, _pflege, _merktJePunkt, _arztWie;
    private bool[] _brueche = null!, _klein = null!, _bleibenKann = null!, _armUndBein = null!;
    private int[] _krankenhaus = null!;
    private double[][] _unfallArt = null!;
    private (int Von, int Bis)[] _anzahl = null!;
    private double _kleinJe, _restMal, _leichtLeicht, _schwerSchwer, _helm, _helmAlt;
    private Stufe _kleinBis;
    private double[] _dauerChance = null!;
    private double _dauerErfroren, _dauerGlied, _dauerOhneHaus, _dauerHaus, _dauerHelfer, _dauerAlter, _dauerHoechstens, _herzAnteil;
    private double _verbindenAb, _verbindenStunden, _entzuendetOhne, _entzuendetMit, _schienenAb, _schienenStunden, _medizinHaelt;
    private int _verbindenMedizin, _schienenMedizin, _hoehenMedizin, _hirnAb, _lungeAb;
    private (double BisM, double Tage)[][] _haelt = null!;
    private double _essenBisM;

    private void LiesVerletzungen(JsonElement d, JsonElement v, JsonElement s)
    {
        static double Z(JsonElement o, string n) => o.GetProperty(n).GetDouble();
        var h = d.GetProperty("heilen");
        _heiltage = Jahreswerte.Zahlen(h.GetProperty("tage")); _bruchTage = Z(h, "bruch_schwer_tage"); _brueche = Menge(h.GetProperty("brueche")); _krankenhaus = Jahreswerte.Ganze(h.GetProperty("krankenhaus_tage"));
        _rueckfall = Z(h, "rueckfall_anteil"); _pflege = Z(h, "pflege_schneller_je_punkt"); _merktJePunkt = Z(d, "merkt_je_punkt_und_tag"); _arztWie = Z(d, "arzt_zaehlt_wie");
        var u = d.GetProperty("unfall");
        _unfallArt = new double[5][];
        for (int i = 0; i < 5; i++) _unfallArt[i] = new double[Arten];
        foreach (var p in u.GetProperty("art").EnumerateObject()) for (int i = 0; i < 5; i++) _unfallArt[i][(int)Enum.Parse<Zustandsart>(p.Name)] = p.Value[i].GetDouble();
        var kl = u.GetProperty("kleine");
        _klein = Menge(kl.GetProperty("arten")); _kleinJe = Z(kl, "je"); _restMal = Z(kl, "rest_mal"); _kleinBis = Enum.Parse<Stufe>(kl.GetProperty("bis_stufe").GetString()!);
        _anzahl = u.GetProperty("anzahl").EnumerateArray().Select(x => (x[0].GetInt32(), x[1].GetInt32())).ToArray();
        _leichtLeicht = Z(u, "leicht_ist_leicht"); _schwerSchwer = Z(u, "schwer_ist_schwer"); _helm = Z(u, "helm_neu_ziehen"); _helmAlt = Z(u, "helm_angeschlagen_neu_ziehen");
        var b = d.GetProperty("dauerschaden");
        _dauerChance = Jahreswerte.Zahlen(b.GetProperty("chance")); _dauerErfroren = Z(b, "schwer_erfroren"); _dauerGlied = Z(b, "bein_knie_hand_ab_schwer"); _dauerOhneHaus = Z(b, "ohne_krankenhaus"); _dauerHaus = Z(b, "krankenhaus_ganz_auskuriert");
        _dauerHelfer = Z(b, "je_punkt_ueberleben_des_helfers"); _dauerAlter = Z(b, "je_jahr_ueber_45"); _dauerHoechstens = Z(b, "hoechstens"); _herzAnteil = Z(b, "herzschaden_anteil");
        _bleibenKann = Menge(b.GetProperty("bleiben_kann")); _armUndBein = Menge(b.GetProperty("arm_und_bein"));
        var x1 = v.GetProperty("verbinden");
        _verbindenAb = Z(x1, "ab_ueberleben"); _verbindenStunden = Z(x1, "minuten") / 60; _verbindenMedizin = x1.GetProperty("medizin").GetInt32(); _entzuendetOhne = Z(x1, "entzuendung_ohne"); _entzuendetMit = Z(x1, "entzuendung_mit");
        x1 = v.GetProperty("schienen");
        _schienenAb = Z(x1, "ab_ueberleben"); _schienenStunden = Z(x1, "minuten") / 60; _schienenMedizin = x1.GetProperty("medizin").GetInt32();
        x1 = v.GetProperty("hoehenmedizin");
        _hoehenMedizin = x1.GetProperty("medizin").GetInt32(); _medizinHaelt = Z(x1, "wirkt_stunden"); _hirnAb = x1.GetProperty("hirnoedem_ab_jahr").GetInt32(); _lungeAb = x1.GetProperty("lungenoedem_ab_jahr").GetInt32();
        var t = s.GetProperty("haelt_durch_tage");
        _haelt = new[] { "zelt", "biwak", "nichts" }.Select(n => t.GetProperty(n).EnumerateArray().Select(x => (x[0].GetDouble(), x[1].GetDouble())).ToArray()).ToArray();
        _essenBisM = Z(s, "zelt_zaehlt_essen_bis_m");
    }

    // ---- Verletzt werden ------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Welche Verletzungen ein Sturz oder Treffer bringt. Leicht bringt eine, mittel bis zwei, schwer bis drei, sehr schwer zwei bis vier, jede weitere eine Stufe weniger.
    /// </summary>
    public List<(Zustandsart Art, Stufe Stufe)> ZieheVerletzungen(Bewegung.Unfallursache ursache, Stufe stufe, Zufall r, bool helm = false, bool helmAngeschlagen = false)
    {
        var l = new List<(Zustandsart, Stufe)>(4);
        if (ursache == Bewegung.Unfallursache.Blitz) { l.Add((Zustandsart.Blitz, stufe)); return l; }
        // ANNAHME: Ein Fluss wirft einen gegen Steine wie ein Sturz, Bisse und Hiebe sind offene Wunden (S8.1b)
        if (ursache == Bewegung.Unfallursache.Angriff) { while (!Gibt(Zustandsart.OffeneWunde, stufe) && stufe > Stufe.Leicht) stufe--; l.Add((Zustandsart.OffeneWunde, stufe)); return l; } if (ursache == Bewegung.Unfallursache.Wasser) ursache = Bewegung.Unfallursache.Sturz;
        var (von, bis) = _anzahl[(int)stufe - 1];
        int anzahl = (int)r.RandInt(von, bis);
        Span<double> g = stackalloc double[Arten];
        Span<bool> hat = stackalloc bool[Arten];
        hat.Clear();
        for (int i = 0; i < anzahl && (int)stufe - i >= 1; i++)
        {
            var s = (Stufe)((int)stufe - i);
            double summe = 0;
            for (int a = 0; a < Arten; a++)
            {
                double w = _unfallArt[(int)ursache][a];
                if (s <= _kleinBis) w = w * _restMal + (_klein[a] ? _kleinJe : 0);
                if (hat[a] || !Gibt((Zustandsart)a, s)) w = 0;
                summe += g[a] = w;
            }
            if (summe <= 0) break;
            int z = Ziehe(g, summe, r);
            const int kopf = (int)Zustandsart.Gehirnerschuetterung;
            if (z == kopf && helm && r.Random() < (helmAngeschlagen ? _helmAlt : _helm) && summe - g[kopf] > 0)
            {
                summe -= g[kopf]; g[kopf] = 0;
                z = Ziehe(g, summe, r);
            }
            hat[z] = true;
            l.Add(((Zustandsart)z, s));
        }
        return l;
    }

    private static int Ziehe(ReadOnlySpan<double> g, double summe, Zufall r)
    {
        double x = r.Random() * summe;
        int letzte = 0;
        for (int a = 0; a < g.Length; a++)
        {
            if (g[a] <= 0) continue;
            letzte = a;
            if ((x -= g[a]) < 0) return a;
        }
        return letzte;
    }

    /// <summary>Aus der groben Folge wird eine Stufe. Leicht ist zur Hälfte mittel, schwer zu einem Drittel sehr schwer.</summary>
    public Stufe ZieheStufe(Bewegung.Unfallfolge folge, Zufall r) => folge switch
    {
        Bewegung.Unfallfolge.Leicht => r.Random() < _leichtLeicht ? Stufe.Leicht : Stufe.Mittel,
        Bewegung.Unfallfolge.Schwer => r.Random() < _schwerSchwer ? Stufe.Schwer : Stufe.SehrSchwer,
        _ => Stufe.Keine,
    };

    /// <summary>Ein Sturz oder Treffer aus der Bewegung.</summary>
    public void Verunglueckt(Koerper k, Bewegung.Unfall x, Zufall r, List<Koerpermeldung>? m = null, bool helm = false, bool helmAngeschlagen = false)
    {
        if (k.Tot || x.Folge == Bewegung.Unfallfolge.Heil) return;
        if (x.Folge == Bewegung.Unfallfolge.Tot) { Stirbt(k, x.Ursache switch { Bewegung.Unfallursache.Wasser => Todesursache.Ertrunken, Bewegung.Unfallursache.Angriff => Todesursache.Angriff, _ => (Todesursache)((int)x.Ursache + 1) }, m); return; }
        foreach (var (art, s) in ZieheVerletzungen(x.Ursache, x.Stufe is int fest ? (Stufe)fest : ZieheStufe(x.Folge, r), r, helm, helmAngeschlagen))
        {
            if (art == Zustandsart.Unterkuehlung) k.Unterkuehlung = Math.Max(k.Unterkuehlung, _unterkuehltAb[(int)s - 1]);
            else Verletze(k, art, s);
            m?.Add(new(k.Wer.Nummer, art == Zustandsart.Unterkuehlung ? Koerperereignis.Unterkuehlt : Koerperereignis.Verletzt, art, s));
        }
    }

    /// <summary>Trägt eine Verletzung ein. Ist derselbe Körperteil schon verletzt, gilt die schlimmere Stufe, und die Heilung beginnt von vorn.</summary>
    public void Verletze(Koerper k, Zustandsart art, Stufe stufe)
    {
        if (!Gibt(art, stufe)) throw new ArgumentException($"{art} gibt es nicht in der Stufe {stufe}");
        Setze(k, art, stufe, Heildauer(art, stufe));
    }

    private static void Setze(Koerper k, Zustandsart art, Stufe stufe, double tage)
    {
        var l = Finde(k, art);
        if (l is null) k._leiden.Add(l = new Leiden { Art = art });
        if (stufe < l.Stufe) { stufe = l.Stufe; tage = Math.Max(tage, l.Heiltage); }
        l.Stufe = stufe; l.Heiltage = tage; l.Rest = 1; l.Tage = 0; l.Geschient = l.Verbunden = l.Entzuendet = l.Geprueft = false;
    }

    /// <summary>Heilzeit in Tagen, bei Brüchen ab schwer 115, bei Erfrierungen nach P63.</summary>
    public double Heildauer(Zustandsart art, Stufe s) =>
        art is Zustandsart.ErfroreneFinger or Zustandsart.ErfroreneZehen ? _frostTage[(int)s - 1] : s == Stufe.Schwer && _brueche[(int)art] ? _bruchTage : _heiltage[(int)s - 1];

    /// <summary>So viele Tage gehört er damit ins Krankenhaus.</summary>
    public int Krankenhaus(Stufe s) => s == Stufe.Keine ? 0 : _krankenhaus[(int)s - 1];

    // ---- Versorgen ------------------------------------------------------------------------------------------------------------------------

    /// <summary>Mit welchem Überleben jemand behandelt. Ein Arzt zählt wie 9 (P120).</summary>
    public double Heilkunst(Koerper helfer, bool arzt) => arzt ? Math.Max(_arztWie, helfer.Koennen(Faehigkeit.Ueberleben)) : helfer.Koennen(Faehigkeit.Ueberleben);

    /// <summary>Geht diese Behandlung, mit diesem Helfer, in diesem Jahr? Ändert nichts. <paramref name="medizin"/> ist, was an Einheiten da ist.</summary>
    public Versorgung Pruefe(Behandlung was, Koerper helfer, Koerper patient, int jahr, int medizin, bool arzt = false)
    {
        static Versorgung Nein(string grund) => new(false, 0, 0, grund);
        if (patient.Tot || !helfer.EntscheidetMit) return Nein("koerper.geht_nicht_helfer");
        switch (was)
        {
            case Behandlung.Verbinden:
                if (!patient._leiden.Any(l => l.Art == Zustandsart.OffeneWunde && !l.Verbunden)) return Nein("koerper.geht_nicht_nichts_da");
                if (Heilkunst(helfer, arzt) < _verbindenAb) return Nein("koerper.geht_nicht_koennen");
                return medizin < _verbindenMedizin ? Nein("koerper.geht_nicht_medizin") : new(true, _verbindenStunden, _verbindenMedizin);
            case Behandlung.Schienen:
                if (!patient._leiden.Any(l => _schienbar[(int)l.Art] && !l.Geschient)) return Nein("koerper.geht_nicht_nichts_da");
                if (Heilkunst(helfer, arzt) < _schienenAb) return Nein("koerper.geht_nicht_koennen");
                return medizin < _schienenMedizin ? Nein("koerper.geht_nicht_medizin") : new(true, _schienenStunden, _schienenMedizin);
            default:
                if (!HatOedem(patient)) return Nein("koerper.geht_nicht_nichts_da");
                if (jahr < (Hat(patient, Zustandsart.Hirnoedem) ? _hirnAb : _lungeAb)) return Nein("koerper.geht_nicht_jahr");
                return medizin < _hoehenMedizin ? Nein("koerper.geht_nicht_medizin") : new(true, 0, _hoehenMedizin);
        }
    }

    /// <summary>Behandelt, wenn es geht. Schienen nimmt sich je Mal die schlimmste Stelle vor. Zeit und Medizin zieht ab, wer es aufruft.</summary>
    public Versorgung Versorge(Behandlung was, Koerper helfer, Koerper patient, int jahr, int medizin, bool arzt = false)
    {
        var v = Pruefe(was, helfer, patient, jahr, medizin, arzt);
        if (!v.Geht) return v;
        if (was == Behandlung.Hoehenmedizin) { patient.OedemAufgehalten += _medizinHaelt; return v; }
        var l = was == Behandlung.Verbinden ? patient._leiden.First(x => x.Art == Zustandsart.OffeneWunde)
            : patient._leiden.Where(x => _schienbar[(int)x.Art] && !x.Geschient).OrderByDescending(x => x.Stufe).First();
        if (was == Behandlung.Verbinden) { l.Verbunden = true; l.Entzuendet = false; } else l.Geschient = true;
        l.Behandler = Math.Max(l.Behandler, Heilkunst(helfer, arzt));
        return v;
    }

    // ---- Wie lange jemand durchhält --------------------------------------------------------------------------------------------------------

    /// <summary>
    /// So viele Tage hält jemand hier noch durch, wenn er festsitzt (Tabelle bei P178). So schätzen es auch die anderen. Bis 7.000 m kommt im Zelt das Essen dazu.
    /// </summary>
    public double HaeltNochTage(Koerper k, double hoehe, Kaelteort ort, double essenTage = 0)
    {
        if (k.Tot) return 0;
        int spalte = Spalte(k, ort);
        double t = Haelt(spalte, hoehe) * (1 - Math.Min(1, k.Durchgehalten)) + (spalte == 0 && hoehe <= _essenBisM ? essenTage : 0);
        return HatOedem(k) && !k.Flasche ? Math.Min(2, t) : t;
    }

    private double Haelt(int spalte, double hoehe)
    {
        var l = _haelt[spalte];
        foreach (var (bis, tage) in l) if (hoehe <= bis) return tage;
        return l[^1].Tage;
    }

    /// <summary>0 im Zelt, 1 mit Biwakzeug, 2 ohne alles. Schwer Verletzte höchstens 1, sehr schwer Verletzte immer 2, versorgt und warm eine besser.</summary>
    private static int Spalte(Koerper k, Kaelteort ort)
    {
        int s = ort switch { Kaelteort.Zelt or Kaelteort.Warm => 0, Kaelteort.Biwaksack => 1, _ => 2 };
        bool warm = s < 2;
        var schlimm = Schlimmste(k);
        if (schlimm < Stufe.Schwer) return s;
        s = schlimm == Stufe.SehrSchwer ? 2 : Math.Max(1, s);
        foreach (var l in k._leiden) if (l.Verbunden || l.Geschient) return warm ? s - 1 : s;
        return s;
    }

    /// <summary>Die schlimmste Verletzung. Schlaganfall und Herzinfarkt zählen wie sehr schwer verletzt.</summary>
    public static Stufe Schlimmste(Koerper k)
    {
        var s = Stufe.Keine;
        foreach (var l in k._leiden) if ((IstVerletzung(l.Art) || l.Art is Zustandsart.Schlaganfall or Zustandsart.Herzinfarkt) && l.Stufe > s) s = l.Stufe;
        return s;
    }

    /// <summary>
    /// Die Uhr eines schwer Verletzten. Sie läuft bei sehr schwer Verletzten immer und bei schwer Verletzten, solange sie nicht selbst gehen können und nicht in der Wärme sind.
    /// Gesunde sterben hier nicht nach der Tabelle, sondern an Kälte, Hunger und Durst.
    /// </summary>
    private void HaeltDurch(Koerper k, double stunden, double hoehe, Kaelteort ort, bool ruht, List<Koerpermeldung>? m)
    {
        if (k.Tot) return;
        var s = Schlimmste(k);
        if (s < Stufe.Schwer) { k.Durchgehalten = 0; return; }
        if (s == Stufe.Schwer && (ort == Kaelteort.Warm || Fortkommen(k, false).Kann == Kann.Selbst)) return;
        int spalte = Spalte(k, ort);
        if (spalte == 0 && ruht && hoehe <= _essenBisM && !k.OhneEssen) return;      // Im Zelt zählt bis 7.000 m erst das Essen
        k.Durchgehalten += stunden / 24 / Haelt(spalte, hoehe);
        if (k.Durchgehalten >= 1 - 1e-9) Stirbt(k, Todesursache.Verletzung, m);
    }

    // ---- Heilen ---------------------------------------------------------------------------------------------------------------------------

    /// <summary>Chance auf einen Rückfall an einem Bergtag, ein Zehntel von dem, was noch fehlt (P121).</summary>
    public double RueckfallChance(Koerper k, Leiden l) => IstVerletzung(l.Art) ? l.Rest * _rueckfall * k.Merkmale.Rueckfall : 0;

    /// <summary>Chance, dass etwas bleibt, wenn die Heilung zu Ende ist.</summary>
    public double DauerschadenChance(Koerper k, Leiden l, DateOnly tag)
    {
        if (l.Art == Zustandsart.Herzinfarkt || l.Art == Zustandsart.Schlaganfall) return _herzAnteil;
        if (!_bleibenKann[(int)l.Art] || l.Stufe == Stufe.Leicht) return 0;
        double p = _dauerChance[(int)l.Stufe - 1];
        if (l.Stufe >= Stufe.Schwer)
        {
            if (l.Art is Zustandsart.ErfroreneFinger or Zustandsart.ErfroreneZehen) p += _dauerErfroren;
            if (_armUndBein[(int)l.Art]) p += _dauerGlied;
            p += l.Krankenhaustage >= Krankenhaus(l.Stufe) ? _dauerHaus : _dauerOhneHaus;
        }
        p += _dauerHelfer * l.Behandler + _dauerAlter * Math.Max(0, k.Wer.Alter(tag) - 45);
        return Math.Clamp(p * k.Merkmale.Dauerschaden, 0, _dauerHoechstens);
    }

    private void Heile(Koerper k, in Tageslage t, Zufall r, List<Koerpermeldung>? m)
    {
        for (int i = k._leiden.Count - 1; i >= 0; i--)
        {
            var l = k._leiden[i];
            l.Tage++;
            if (l.Art == Zustandsart.Hoehenhusten || (HatOedem(k) && l.Art is Zustandsart.Lungenoedem or Zustandsart.Hirnoedem)) continue;
            if (l.Art == Zustandsart.Lungenentzuendung && t.Schlafhoehe >= _lungeOben) continue;
            if (t.Pflege > 0) l.Behandler = Math.Max(l.Behandler, t.Pflege);

            if (l.Art == Zustandsart.OffeneWunde)
            {
                if (!l.Geprueft) { l.Geprueft = true; l.Entzuendet = r.Random() < (l.Verbunden ? _entzuendetMit : _entzuendetOhne); if (l.Entzuendet) m?.Add(new(k.Wer.Nummer, Koerperereignis.Schlimmer, l.Art, l.Stufe)); }
                if (l.Entzuendet && !l.Verbunden && t.Pflege <= 0)
                {
                    if (l.Tage >= _wundeWoche) { l.Tage = 0; Schlimmer(k, l, m); }
                    continue;
                }
            }
            if (t.Bergtag && r.Random() < RueckfallChance(k, l)) { Schlimmer(k, l, m); continue; }

            l.Rest -= (1 + t.Pflege * _pflege) / l.Heiltage;
            if (l.Rest > 1e-9) continue;
            k._leiden.RemoveAt(i);
            m?.Add(new(k.Wer.Nummer, Koerperereignis.Geheilt, l.Art, l.Stufe));
            double p = DauerschadenChance(k, l, t.Tag);
            if (p <= 0 || r.Random() >= p) continue;
            if (l.Art == Zustandsart.Herzinfarkt) k.Herzschaden = true;
            else if (l.Art == Zustandsart.Schlaganfall) k._dauer.Add(new(Zustandsart.Gehirnerschuetterung, Stufe.Mittel));
            else k._dauer.Add(new(l.Art, WasBleibt(l.Art, l.Stufe)));
            m?.Add(new(k.Wer.Nummer, Koerperereignis.Dauerschaden, l.Art, l.Stufe));
        }
    }

    /// <summary>Was für immer bleibt: eine Stufe unter der Verletzung, höchstens mittel. Gibt es die nicht, dann mittel.</summary>
    public Stufe WasBleibt(Zustandsart art, Stufe s)
    {
        var b = (Stufe)Math.Min((int)Stufe.Mittel, (int)s - 1);
        return Gibt(art, b) ? b : Stufe.Mittel;
    }

    /// <summary>Eine Stufe schlimmer, die Heilung beginnt von vorn. Schlimmer als die schlimmste geht nicht.</summary>
    private void Schlimmer(Koerper k, Leiden l, List<Koerpermeldung>? m)
    {
        var s = (Stufe)Math.Min(4, (int)l.Stufe + 1);
        if (Gibt(l.Art, s)) l.Stufe = s;
        l.Rest = 1;
        l.Heiltage = Heildauer(l.Art, l.Stufe);
        m?.Add(new(k.Wer.Nummer, Koerperereignis.Schlimmer, l.Art, l.Stufe));
    }
}
