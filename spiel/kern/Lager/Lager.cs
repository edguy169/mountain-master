using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

/// <summary>
/// Ein Lager am Berg: Zelte, Vorräte und wie viel Schnee darauf liegt (P118). Verlassen verändert es sich jeden Tag nach denselben Regeln, bewohnt nur ein Fünftel so stark.
/// </summary>
public sealed class Lager
{
    public int Nr { get; internal init; }
    public int Feld { get; internal init; }
    /// <summary>Wem es gehört, Nummer der Gruppe oder Expedition.</summary>
    public int Besitzer { get; internal init; }
    /// <summary>Läuft die Tour noch? Danach darf sich jeder bedienen.</summary>
    public bool TourLaeuft { get; set; } = true;
    /// <summary>Tag, an dem es zuletzt jemand benutzt hat, seit Weltbeginn.</summary>
    public int ZuletztBenutzt { get; internal set; }
    /// <summary>Bis zu diesem Tag ist gerechnet.</summary>
    public int Stand { get; internal set; }
    /// <summary>Wohnt gerade jemand da? Dann räumt er den Schnee weg und spannt ab. Dazu das beste Überleben.</summary>
    public int Bewohner { get; internal set; }
    public double Ueberleben { get; internal set; }

    /// <summary>Zustand jedes Zelts, jedes für zwei.</summary>
    public IReadOnlyList<Geraetezustand> Zelte => _zelte;
    internal readonly List<Geraetezustand> _zelte = new();
    public bool Flachgelegt { get; internal set; }
    /// <summary>Schnee auf dem Lager in cm, seit zuletzt jemand da war.</summary>
    public double SchneeCm { get; internal set; }
    public Vorraete Vorrat { get; internal init; } = new();
    /// <summary>Tag, seit dem das älteste Essen hier liegt.</summary>
    public int EssenSeit { get; internal set; }
    /// <summary>Mit Steinen oder Schnee abgedeckt, dann weht nur ein Fünftel davon.</summary>
    public bool Abgedeckt { get; set; }
    /// <summary>Eine Stange macht es leichter zu finden.</summary>
    public bool Stange { get; set; }
    /// <summary>Es sind Leute da, aber heute Nacht geht keiner hinaus und spannt nach (P118). Dann bringt es den Zelten nichts, dass sie bewohnt sind.</summary>
    internal bool KeinerSichert { get; set; }
    /// <summary>Lawine, Eisschlag, Wechte oder Gletscher, nichts ist mehr da.</summary>
    public bool Weg { get; internal set; }
    /// <summary>An diesem Tag ging es verloren, 0 in alten Spielständen.</summary>
    public int WegAm { get; internal set; }
    /// <summary>Den Tag, der gerade gerechnet wird, würfelt die laufende Expedition selbst: Nichts kommt doppelt herunter.</summary>
    internal bool Gedeckt { get; set; }
    /// <summary>Wer den Platz kennt: wer da war, davon hörte oder den Bericht gelesen hat.</summary>
    public IReadOnlyCollection<int> KenntPlatz => _kennt;
    internal readonly SortedSet<int> _kennt = new();

    public void Erfaehrt(int kletterer) => _kennt.Add(kletterer);

    /// <summary>Zelte, in denen man noch schlafen kann.</summary>
    public int BrauchbareZelte { get { int n = 0; foreach (var z in _zelte) if (z != Geraetezustand.Kaputt) n++; return n; } }
    public int Schlafplaetze => 2 * BrauchbareZelte;
    public bool Leer => _zelte.Count == 0 && Vorrat.Leer;

    internal JsonObject Speichern()
    {
        var o = new JsonObject { ["nr"] = Nr, ["feld"] = Feld, ["wem"] = Besitzer, ["zuletzt"] = ZuletztBenutzt, ["stand"] = Stand };
        if (!TourLaeuft) o["vorbei"] = true;
        if (Bewohner > 0) { o["leute"] = Bewohner; o["ueberleben"] = Ueberleben; }
        if (_zelte.Count > 0) o["zelte"] = string.Concat(_zelte.Select(z => (char)('0' + (int)z)));
        if (Flachgelegt) o["flach"] = true;
        if (SchneeCm > 0) o["schnee"] = SchneeCm;
        if (!Vorrat.Leer) { o["vorrat"] = Vorrat.Speichern(); o["essen_seit"] = EssenSeit; }
        if (Abgedeckt) o["abgedeckt"] = true;
        if (Stange) o["stange"] = true;
        if (Weg) o["weg"] = true;
        if (WegAm > 0) o["weg_am"] = WegAm;
        if (_kennt.Count > 0) { var l = new JsonArray(); foreach (int k in _kennt) l.Add((JsonNode)k); o["kennt"] = l; }
        return o;
    }

    internal static Lager Laden(JsonObject o)
    {
        var l = new Lager
        {
            Nr = o["nr"]!.GetValue<int>(), Feld = o["feld"]!.GetValue<int>(), Besitzer = o["wem"]!.GetValue<int>(), ZuletztBenutzt = o["zuletzt"]!.GetValue<int>(), Stand = o["stand"]!.GetValue<int>(), TourLaeuft = o["vorbei"] is null,
            Bewohner = o["leute"]?.GetValue<int>() ?? 0, Ueberleben = o["ueberleben"]?.GetValue<double>() ?? 0, Flachgelegt = o["flach"] is not null, SchneeCm = o["schnee"]?.GetValue<double>() ?? 0,
            Vorrat = Vorraete.Laden(o["vorrat"] as JsonObject), EssenSeit = o["essen_seit"]?.GetValue<int>() ?? 0, Abgedeckt = o["abgedeckt"] is not null, Stange = o["stange"] is not null, Weg = o["weg"] is not null, WegAm = o["weg_am"]?.GetValue<int>() ?? 0,
        };
        if (o["zelte"] is JsonValue z) foreach (char c in z.GetValue<string>()) l._zelte.Add(c is >= '0' and <= '2' ? (Geraetezustand)(c - '0') : throw new FormatException("zelte"));
        if (o["kennt"] is JsonArray k) foreach (var x in k) l._kennt.Add(x!.GetValue<int>());
        return l;
    }
}

/// <summary>
/// Alle Lager und Depots einer Gegend. Verlassene werden erst gerechnet, wenn jemand hinsieht, und es kommt dasselbe heraus wie Tag für Tag, denn jeder Wurf hängt nur an Lager, Tag und Zelt.
/// </summary>
public sealed class Lagerbuch
{
    private readonly WeltAmBerg _welt;
    private readonly double _seilJeTag;
    private readonly int _bruch, _firn;
    private readonly Dictionary<int, Lager> _alle = new();
    private readonly Dictionary<int, List<int>> _amFeld = new();
    private readonly Dictionary<int, Windschutz> _schutz = new();
    private int _naechste = 1;

    public Lagerregeln Regeln { get; }
    /// <summary>Kam an diesem Tag von selbst eine Lawine, Eis oder eine Wechte über das Feld (FIX-18 B)? Es sind dieselben festen Würfe wie für die Leute dort.</summary>
    public Func<int, DateOnly, bool>? Herunter { get; set; }
    public IReadOnlyCollection<Lager> Alle => _alle.Values;
    /// <summary>Hat der Berg ein leeres Lager bis zu diesem Tag schon geholt? Nur zum Nachsehen für die Anzeige, ändert nichts am Spielstand.</summary>
    public bool SchonGeholt(Lager l, DateOnly tag)
    {
        if (l.Bewohner > 0 || Herunter is null) return false;
        for (int t = l.Stand, bis = Wetter.TagNr(tag); t < bis; t++) if (Herunter(l.Feld, Wetter.Weltbeginn.AddDays(t))) return true;
        return false;
    }
    /// <summary>Wurde hier je ein Lager gebaut? Auch wenn alle wieder weg sind, muss die Zählung in den Spielstand, denn an der Nummer hängen die Würfe.</summary>
    public bool GabEsWelche => _naechste > 1;
    public Lager this[int nr] => _alle[nr];
    public Lager? Finde(int nr) => _alle.GetValueOrDefault(nr);

    /// <param name="fixseilJeWoche">Chance, dass ein Stück Fixseil in einer Woche schlechter wird (P69). Im Lager altert es halb so schnell.</param>
    public Lagerbuch(WeltAmBerg welt, Lagerregeln regeln, double fixseilJeWoche)
    {
        _welt = welt; Regeln = regeln;
        _seilJeTag = 1 - Math.Pow(1 - fixseilJeWoche * regeln.SeilMal, 1.0 / 7);
        _bruch = Stelle(welt.Gelaende.Bausteine, "Gletscherbruch"); _firn = Stelle(welt.Gelaende.Boeden, "Firn");
        static int Stelle(IReadOnlyList<string> l, string was) { for (int i = 0; i < l.Count; i++) if (l[i] == was) return i; return -1; }
    }

    public Windschutz Schutz(int feld)
    {
        if (!_schutz.TryGetValue(feld, out var s)) _schutz[feld] = s = Regeln.Schutz(_welt.Gelaende, feld);
        return s;
    }

    /// <summary>Lager und Depots auf einem Feld, auf den Tag gerechnet.</summary>
    public IReadOnlyList<Lager> An(int feld, DateOnly tag)
    {
        if (!_amFeld.TryGetValue(feld, out var l)) return Array.Empty<Lager>();
        var r = new List<Lager>(l.Count);
        foreach (int nr in l) { HoleNach(_alle[nr], tag); r.Add(_alle[nr]); }
        return r;
    }

    /// <summary>Ein neues Lager. Jedes Zelt ist für zwei und kostet zwei Einheiten Material, die zieht ab, wer baut. Ohne Zelte ist es ein Depot.</summary>
    public Lager Baue(int feld, int besitzer, DateOnly tag, int zelte, IEnumerable<int>? werKenntEs = null)
    {
        if (feld < 0 || feld >= _welt.Gelaende.N) throw new ArgumentOutOfRangeException(nameof(feld));
        int t = Wetter.TagNr(tag);
        var l = new Lager { Nr = _naechste++, Feld = feld, Besitzer = besitzer, ZuletztBenutzt = t, Stand = t };
        for (int i = 0; i < zelte; i++) l._zelte.Add(Geraetezustand.Gut);
        foreach (int k in werKenntEs ?? Array.Empty<int>()) l._kennt.Add(k);
        Trage(l);
        return l;
    }

    private void Trage(Lager l)
    {
        _alle.Add(l.Nr, l);
        if (!_amFeld.TryGetValue(l.Feld, out var a)) _amFeld[l.Feld] = a = new List<int>(1);
        a.Add(l.Nr);
    }

    /// <summary>Weitere Zelte im selben Lager.</summary>
    public void StelleZeltAuf(Lager l, DateOnly tag, int zelte = 1) { HoleNach(l, tag); for (int i = 0; i < zelte; i++) l._zelte.Add(Geraetezustand.Gut); }

    /// <summary>Jemand zieht ein. Der Schnee ist dann weggeräumt, wie lange das dauert, sagt <see cref="Lagerregeln.FreilegenStunden"/>.</summary>
    public void ZiehEin(Lager l, DateOnly tag, IReadOnlyCollection<Koerper> leute)
    {
        HoleNach(l, tag);
        l.Bewohner = leute.Count; l.Ueberleben = leute.Count == 0 ? 0 : leute.Max(k => k.Koennen(Faehigkeit.Ueberleben));
        l.SchneeCm = 0; l.Flachgelegt = false; l.ZuletztBenutzt = Wetter.TagNr(tag);
        foreach (var k in leute) l._kennt.Add(k.Wer.Nummer);
    }

    /// <summary>Alle gehen. Wer länger wegbleibt, legt die Zelte flach.</summary>
    public void ZiehAus(Lager l, DateOnly tag, bool flachlegen = false)
    {
        HoleNach(l, tag);
        l.Bewohner = 0; l.Ueberleben = 0; l.Flachgelegt = flachlegen; l.ZuletztBenutzt = Wetter.TagNr(tag);
    }

    /// <summary>Vorräte ablegen.</summary>
    public void LegeAb(Lager l, Vorraete was, DateOnly tag)
    {
        HoleNach(l, tag);
        if (l.Vorrat.Rationen <= 1e-9) l.EssenSeit = Wetter.TagNr(tag);
        l.Vorrat.Lege(was);
        l.ZuletztBenutzt = Wetter.TagNr(tag);
    }

    /// <summary>
    /// Alle im Lager essen einen Tag lang daraus. Gibt, wie viel jeder bekommt: 1 satt, die Hälfte, wenn es sonst nicht bis einen Tag nach dem Ende reicht (P170), 0 wenn nichts da ist.
    /// Wer Überleben gut kann, teilt es für alle ein.
    /// </summary>
    public double Iss(Lager l, DateOnly tag, IReadOnlyCollection<Koerper> leute, double tageBisEnde)
    {
        HoleNach(l, tag);
        if (leute.Count == 0) return 0;
        double ueberleben = leute.Max(k => k.Koennen(Faehigkeit.Ueberleben)), satt = Regeln.RationJeTag(l.Vorrat.Rationen, leute.Count, tageBisEnde, ueberleben), braucht = Regeln.Verbrauch(leute.Count, 1, satt, ueberleben);
        if (braucht <= 0) return 0;
        double da = l.Vorrat.Nimm(braucht).Rationen;
        l.ZuletztBenutzt = Math.Max(l.ZuletztBenutzt, Wetter.TagNr(tag));
        return satt * da / braucht;
    }

    /// <summary>Flickt ein angeschlagenes Zelt. Kaputte sind am Berg nicht zu reparieren.</summary>
    public bool Flicke(Lager l, int zelt, double ueberleben)
    {
        if (l._zelte[zelt] != Geraetezustand.Angeschlagen || !Regeln.KannFlicken(ueberleben)) return false;
        l._zelte[zelt] = Geraetezustand.Gut;
        return true;
    }

    /// <summary>Baut alles ab, was noch steht, und gibt das Material zurück. Das Lager verschwindet, wenn nichts mehr darin liegt.</summary>
    public double BaueAb(Lager l, DateOnly tag)
    {
        HoleNach(l, tag);
        double einheiten = 2 * l.BrauchbareZelte;
        l._zelte.Clear();
        if (l.Vorrat.Leer) Vergiss(l);
        return einheiten;
    }

    public void Vergiss(Lager l) { _alle.Remove(l.Nr); if (_amFeld.TryGetValue(l.Feld, out var a) && a.Remove(l.Nr) && a.Count == 0) _amFeld.Remove(l.Feld); }

    /// <summary>Lawine, Eisschlag oder Wechte über diese Felder: Das Lager ist ganz weg. Gibt die getroffenen, damit jemand nach den Leuten darin sieht.</summary>
    public List<Lager> Zerstoere(IEnumerable<int> felder, DateOnly tag)
    {
        var r = new List<Lager>();
        foreach (int f in felder)
            if (_amFeld.TryGetValue(f, out var a))
                foreach (int nr in a) { var l = _alle[nr]; if (l.Weg) continue; HoleNach(l, tag); if (l.Weg) continue; Verliere(l, Wetter.TagNr(tag)); r.Add(l); }
        return r;
    }

    private static void Verliere(Lager l, int am) { l.Weg = true; l.WegAm = am; l._zelte.Clear(); l.Vorrat.Nimm(double.MaxValue, int.MaxValue, double.MaxValue, double.MaxValue, l.Vorrat.Flaschen.Count); l.SchneeCm = 0; }

    // ---- Tag für Tag --------------------------------------------------------------------------------------------------------------------------

    /// <summary>Rechnet alle Lager auf diesen Tag.</summary>
    public void HoleNach(DateOnly tag) { foreach (var l in _alle.Values) HoleNach(l, tag); }

    /// <summary>
    /// Rechnet ein Lager bis zu diesem Tag (morgens). Reihenfolge je Tag: Schnee, Schneelast, Sturm oder normaler Tag, Vorräte. Lawine, Eisschlag und Wechte kommen vorher über <see cref="Zerstoere"/>.
    /// </summary>
    public void HoleNach(Lager l, DateOnly tag)
    {
        int bis = Wetter.TagNr(tag);
        if (l.Stand >= bis) return;
        if (l.Weg || l.Leer) { l.Stand = bis; return; }
        var g = _welt.Gelaende;
        var schutz = Schutz(l.Feld); double wieviel = _welt.Talwind.Mal(g, l.Feld);
        var klasse = _welt.Schnee.Klasse(l.Feld);
        double hoehe = g.Z[l.Feld], mitte = _welt.Schnee.Mitte(klasse.Hoehenstufe);
        double gletscherWeg = _bruch >= 0 && g.Baustein[l.Feld] == _bruch ? Regeln.BruchTage : g.Gletscher[l.Feld] != 0 && g.Boden[l.Feld] == _firn ? Regeln.FirnTage : double.PositiveInfinity;
        var wurf = new FesterWurf($"{_welt.Wetter.Saat}|lager|{l.Nr}");
        for (int t = l.Stand; t < bis; t++)
        {
            bool bewohnt = l.Bewohner > 0;
            if (bewohnt) l.ZuletztBenutzt = t;
            if (t - l.ZuletztBenutzt >= gletscherWeg) { Verliere(l, t); break; }
            var d = Wetter.Weltbeginn.AddDays(t);
            // Zuerst Lawine, Eisschlag und Wechte. Ein leeres Lager trifft es wie eines mit Leuten, auch wenn niemand in der Nähe ist. Wer dort wohnt, den trifft es mit den Würfen für die Leute.
            if (!bewohnt && !l.Gedeckt && Herunter?.Invoke(l.Feld, d) == true) { Verliere(l, t); break; }
            var w = _welt.Wetter.Tag(_welt.Zone, mitte, d);
            if (wieviel != 1) for (int i = 0; i < w.Length; i++) w[i] = _welt.Wetter.Weniger(w[i], wieviel);
            var wind = (Windstufe)Math.Max((int)w[0].Wind, Math.Max((int)w[1].Wind, (int)w[2].Wind));

            // Schnee: Neuschnee und Triebschnee mal Platz, davon die Hälfte
            double vor = l.SchneeCm;
            if (bewohnt) l.SchneeCm = 0;
            else
            {
                double neu = 0;
                for (int s = 0; s < 3; s++) neu += _welt.Schnee.InDieSpur(klasse, (t * 3 + s) * 480, (t * 3 + s + 1) * 480);
                l.SchneeCm += neu * Regeln.SchneeMal[(int)schutz] * Regeln.SetztSich;
                bool regen = w[0].RegenMm + w[1].RegenMm + w[2].RegenMm > 0;
                if (regen || w[1].Grad > 0) l.SchneeCm = Math.Max(0, l.SchneeCm - (regen ? Regeln.Regen : Regeln.Tauen));
            }
            // Je 50 cm Last bricht jedes Zelt um eine Stufe ein, flachgelegt nicht
            int last = l.Flachgelegt || bewohnt ? 0 : (int)Math.Floor(l.SchneeCm / Regeln.SchneeStufe) - (int)Math.Floor(vor / Regeln.SchneeStufe);
            double p = Regeln.ZeltSchlechter(schutz, wind, _welt.Jahr.Jahr, l.Flachgelegt, bewohnt && !l.KeinerSichert, l.Ueberleben);
            for (int z = 0; z < l._zelte.Count; z++)
            {
                if (last > 0) l._zelte[z] = (Geraetezustand)Math.Min(2, (int)l._zelte[z] + last);
                if (l._zelte[z] != Geraetezustand.Kaputt && wurf[t * 1000L + z] < p) l._zelte[z]++;
            }
            RechneVorraete(l, t, hoehe, schutz, wind, bewohnt, wurf);
        }
        l.Stand = bis;
    }

    private void RechneVorraete(Lager l, int t, double hoehe, Windschutz schutz, Windstufe wind, bool bewohnt, FesterWurf wurf)
    {
        var v = l.Vorrat;
        if (v.Leer) return;
        if (v.Rationen > 0 && t - l.EssenSeit >= Regeln.EssenHaelt(hoehe)) v.Rationen = 0;
        // Es weht nur davon, wenn kein heiles Zelt darüber steht und wenig Schnee liegt
        if (!bewohnt && wind >= Windstufe.Sturm && l.BrauchbareZelte == 0 && l.SchneeCm < Regeln.SchneeStufe)
        {
            double bleibt = 1 - Regeln.Weht[(int)schutz] * (l.Abgedeckt ? Regeln.AbgedecktMal : 1);
            v.Rationen *= bleibt; v.Material *= bleibt; v.Fixseile *= bleibt; v.FixseileAngeschlagen *= bleibt;
        }
        int gute = (int)Math.Floor(v.Fixseile - v.FixseileAngeschlagen + 1e-9);
        for (int i = 0; i < gute; i++) if (wurf[t * 1000L + 500 + i] < _seilJeTag) v.FixseileAngeschlagen++;
        for (int i = 0; i < v.Flaschen.Count; i++) v.Flaschen[i] = Math.Max(0, v.Flaschen[i] - Regeln.FlascheJahr / 365);
    }

    // ---- Spielstand ----------------------------------------------------------------------------------------------------------------------------

    public JsonObject Speichern()
    {
        var l = new JsonArray();
        foreach (var x in _alle.Values.OrderBy(x => x.Nr)) l.Add((JsonNode)x.Speichern());
        return new JsonObject { ["naechste"] = _naechste, ["liste"] = l };
    }

    public void Laden(JsonObject o)
    {
        _alle.Clear(); _amFeld.Clear();
        foreach (var x in o["liste"]!.AsArray())
        {
            var l = Lager.Laden(x!.AsObject());
            if (l.Feld < 0 || l.Feld >= _welt.Gelaende.N) throw new FormatException("feld");
            Trage(l);
        }
        _naechste = o["naechste"]!.GetValue<int>();
    }
}
