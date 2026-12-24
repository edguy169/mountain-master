using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Bewegung;

/// <summary>Zahlen aus daten/haken.json dazu, wer wann in einer Route Haken stecken ließ (P337).</summary>
public sealed class Steckregeln
{
    public readonly double AbstandM, SeillaengeM, AltHaeltMal, BeliebtAb, SichertUnter;
    public readonly int JeStand, GutBis, AltBis, Koennen;
    private readonly double _jeGruppe, _mindestens;
    private readonly Dictionary<string, double> _wichtig, _gruppen;
    private readonly Stufen _schwere;
    private readonly Welt.Tabelle _jahr;
    private readonly Dictionary<string, (int Jahr, double Bis)[]> _belegt;

    public Steckregeln(JsonElement d, JsonElement wieVielLos)
    {
        static double Z(JsonElement e, string n) => e.GetProperty(n).GetDouble();
        var p = d.GetProperty("plaetze"); AbstandM = Z(p, "abstand_m"); SeillaengeM = Z(p, "seillaenge_m"); JeStand = (int)Z(p, "je_stand");
        p = d.GetProperty("alter"); GutBis = (int)Z(p, "gut_bis"); AltBis = (int)Z(p, "angeschlagen_bis"); AltHaeltMal = Z(p, "angeschlagen_haelt_mal");
        p = d.GetProperty("seilschaften"); Koennen = (int)Z(p, "koennen"); _jeGruppe = Z(p, "je_gruppe"); _mindestens = Z(p, "gruppen_mindestens"); BeliebtAb = Z(p, "beliebt_ab_je_jahr"); SichertUnter = Z(p, "sichert_unter_summe"); _schwere = new Stufen(p.GetProperty("schwere"));
        _wichtig = p.GetProperty("wichtig").EnumerateObject().ToDictionary(x => x.Name, x => x.Value.GetDouble(), StringComparer.Ordinal);
        var j = p.GetProperty("jahr").EnumerateArray().Select(x => (X: x[0].GetDouble(), Y: x[1].GetDouble())).ToArray(); _jahr = new Welt.Tabelle(j.Select(x => x.X).ToArray(), j.Select(x => x.Y).ToArray());
        _belegt = p.GetProperty("belegt").EnumerateObject().Where(x => x.Name != "_").ToDictionary(x => x.Name, x => x.Value.GetProperty("bis").EnumerateArray().Select(y => (y[0].GetInt32(), y[1].GetDouble())).ToArray(), StringComparer.Ordinal);
        // Hobbygruppen je Region, zusammengezählt aus "Wie viel los"
        var stufen = wieVielLos.GetProperty("stufen"); _gruppen = d.GetProperty("regionen").EnumerateArray().ToDictionary(x => x.GetString()!, _ => 0.0, StringComparer.Ordinal);
        foreach (var z in wieVielLos.GetProperty("ziele").EnumerateObject())
            if (Region(z.Name) is string r) _gruppen[r] += Z(stufen.GetProperty((z.Value.ValueKind == JsonValueKind.String ? z.Value : z.Value.EnumerateObject().First().Value).GetString()!), "gruppen_an_einem_schoenen_tag_1963");
    }

    private string? Region(string ziel)
    {
        string? b = null;
        foreach (string r in _gruppen.Keys) if (ziel.Length > r.Length && ziel[r.Length] == '_' && ziel.StartsWith(r, StringComparison.Ordinal) && r.Length > (b?.Length ?? 0)) b = r;
        return b;
    }
    /// <summary>Hobbygruppen an einem schönen Tag von 1963 in der Region dieses Bergs.</summary>
    public double Gruppen(string ziel) => Math.Max(_mindestens, Region(ziel) is string r ? _gruppen[r] : 0);

    /// <summary>ANNAHME: Geschätzte Seilschaften in diesem Jahr, ohne die belegten Zahlen.</summary>
    public double Geschaetzt(Route r, int jahr) => r.Versuch ? 0 : _jeGruppe * Gruppen(r.Ziel) * _wichtig.GetValueOrDefault(r.Wichtig, _wichtig["C"]) * _schwere[Math.Max(r.WertFels, r.WertEis)] * _jahr[jahr];

    /// <summary>Seilschaften in diesem Jahr. Belegte Zahlen gehen vor, im Jahr der ersten Begehung ist es eine.</summary>
    public double Seilschaften(Route r, int jahr)
    {
        if (r.Jahr is not int erst || jahr < erst) return 0;
        if (jahr == erst) return 1;
        if (_belegt.TryGetValue(r.Id, out var b) && jahr <= b[^1].Jahr)
            for (int i = 1; i < b.Length; i++) if (jahr <= b[i].Jahr) return (b[i].Bis - b[i - 1].Bis) / (b[i].Jahr - b[i - 1].Jahr);
        return Geschaetzt(r, jahr);
    }
    public bool Beliebt(Route r, int jahr) => Geschaetzt(r, jahr) >= BeliebtAb;
}

/// <summary>Was in einem Feld steckt.</summary>
/// <param name="Plaetze">So viele Haken passen hinein. Wo mit Haken geklettert wird, einer alle 2 m, wo man frei klettert, nur so viele, wie eine Seilschaft zum Sichern braucht. 0 heißt, hier steckt nie einer.</param>
/// <param name="Gut">Davon stecken gute, man hängt sie ein.</param>
/// <param name="Alt">So viele sind angeschlagen.</param>
/// <param name="HaltGut">Wie oft ein guter im Schnitt hält, in festem Fels.</param>
/// <param name="Staende">Sind die Standplätze in diesem Feld alle gut? Ohne Stand im Feld auch wahr.</param>
/// <param name="AlleZweiMeter">So viele wären es, wenn alle 2 m einer steckte. Erst dann kann man sich überall einhängen.</param>
public readonly record struct Steckfeld(int Plaetze, int Gut, int Alt, double HaltGut, double HaltAlt, bool Bohrhaken, bool Staende, double AlleZweiMeter);

/// <summary>Ein Platz für einen Haken auf einer Linie. Jahr 0 heißt leer.</summary>
/// <param name="Sicherung">Hier wird frei geklettert, der Haken dient nur zum Sichern.</param>
public readonly record struct Hakenplatz(int Feld, bool Glatt, bool Stand, int Jahr, bool Sicherung);

/// <summary>
/// Welche Haken in den Routen einer Gegend schon stecken und wie alt sie sind (S3.7, P337). Nichts davon steht in der Karte: Aus dem Jahr der ersten Begehung und der Zahl der Seilschaften
/// ergibt sich, was stecken blieb, was verrostet ist und was ersetzt wurde. Jeder Platz hat seinen festen Rang, deshalb steckt nach dem Laden dasselbe.
/// Gespeichert wird je Route nur, wie viele Haken seit Spielbeginn in welchem Jahrzehnt dazukamen.
/// </summary>
public sealed class Steckend
{
    private sealed class Linie
    {
        public required string Id; public Route? Route; public List<Glied> Glieder = new();
        public readonly SortedDictionary<int, (double Haken, double Bohrhaken, double Sicherung)> Dazu = new();
        /// <summary>Nur bei neuen Linien: Felder, die frei geklettert wurden.</summary>
        public readonly HashSet<int> Frei = new();
        public Dictionary<int, Steckfeld>? Felder;
    }

    private readonly Gelaende _g;
    private readonly Steckregeln _s;
    private readonly Bewegungsregeln _r;
    private readonly Func<int, int> _risse;
    public Func<int, int> Risse => _risse;
    private readonly (int Ab, double[] Haelt, double Verlust)[] _material;
    private readonly double _minuten;
    private readonly Dictionary<string, Linie> _linien = new(StringComparer.Ordinal);
    private readonly Dictionary<int, List<Linie>> _neueAmFeld = new();
    private readonly object _schloss = new();
    public double AbstandM => _s.AbstandM;
    /// <summary>Das Jahr der laufenden Tour.</summary>
    public int Jahr { get; }
    /// <summary>Bis zu diesem Jahr wird geschätzt, wer da war. Danach zählen nur echte Touren.</summary>
    public int Seit { get; private set; }

    /// <param name="risse">Risse im Feld, 1 gute, 2 dünne, 3 kaum, 4 nur Bohrhaken.</param>
    public Steckend(Gelaende g, Steckregeln regeln, Bewegungsregeln bewegung, Ausruestung ausruestung, Func<int, int> risse, int jahr)
    {
        _g = g; _s = regeln; _r = bewegung; _risse = risse; Jahr = Seit = jahr;
        _material = ausruestung.Teile.First(t => t.Id == Teil.Felssicherung).Modelle.OrderBy(m => m.KaufbarAb).Select(m => { var w = new Geraetewerte(m); return (m.KaufbarAb, w.Haelt, w.HakenVerlust); }).ToArray();
        _minuten = new Geraetewerte(ausruestung.Teile.First(t => t.Id == Teil.Felssicherung).Modelle.OrderBy(m => m.KaufbarAb).First()).Minuten;
    }

    /// <summary>Klettert eine übliche Seilschaft dieses Feld mit Haken (P126)?</summary>
    public bool MitHaken(int feld) => _g.Fels[feld] >= 3 && _r.Klappt(_s.Koennen - _g.Fels[feld]) <= _r.Haken.ErlaubtBis + 1e-9;

    /// <summary>
    /// So viele Haken braucht eine übliche Seilschaft hier je Meter zum Sichern, wenn sie frei klettert (P124): was in die Zeit fürs Sichern passt, dazu die Stände. Wo sie nicht mehr sichern muss, keine.
    /// Wo nur Bohrhaken halten, macht sie den Stand woanders.
    /// </summary>
    public double SicherungJeM(int feld)
    {
        if (_g.Fels[feld] < 3) return 0;
        double s = _s.Koennen - _g.Fels[feld]; var r = _r.Sichern; int riss = _risse(feld);
        if (s >= _s.SichertUnter) return 0;
        double zeit = s >= r.LeichtAb ? r.Leicht : s > r.SchwerBis ? r.Normal : r.Schwer, fels = _g.Eis[feld] == 0 ? 1 : 1 - _g.AnteilEis[feld] / 100.0;
        double teile = Math.Floor(zeit / (riss == 4 ? r.BohrhakenMinuten : _minuten * r.RissDauer(riss)) + 1e-9);
        return (teile + (riss == 4 ? 0 : r.StandTeile)) * fels / _s.SeillaengeM;
    }
    /// <summary>Dient ein Haken in diesem Feld nur zum Sichern, weil man dort frei klettert? Auf einer neuen Linie zählt, wie die Ersten geklettert sind.</summary>
    /// <param name="mitHaken">So wird gerade geklettert, das gilt, wenn das Feld noch zu keiner Linie gehört.</param>
    public bool NurSicherung(string? linie, int feld, bool mitHaken)
    {
        if (linie is null || _g.Route(linie) is not null) return linie is null ? !mitHaken : !MitHaken(feld);
        lock (_schloss) return _linien.TryGetValue(linie, out var l) && l.Glieder.Any(g => g.Feld == feld) ? l.Frei.Contains(feld) && !mitHaken : !mitHaken;
    }
    /// <summary>So viele Haken schlägt eine Seilschaft beim freien Klettern je Meter selbst. Was schon steckt, hängt sie ein.</summary>
    public double SchlaegtJeM(int feld, bool eigene)
    {
        double je = SicherungJeM(feld); if (je <= 0) return 0;
        var x = An(feld); double n = x.Gut + (eigene ? 0 : x.Alt);
        return x.Plaetze == 0 ? je : je * (1 - Math.Min(1, n / Math.Min(x.Plaetze, je * _s.AbstandM * x.AlleZweiMeter)));
    }
    private (double[] Haelt, double Verlust) Material(int jahr) { int i = _material.Length - 1; while (i > 0 && _material[i].Ab > jahr) i--; return (_material[i].Haelt, _material[i].Verlust); }
    /// <summary>Wie oft einer hält, der in diesem Jahr gesetzt wurde, in festem Fels und solange er gut ist. Beim Bohrhaken zählt sein Jahr (P124).</summary>
    public double Haelt(int feld, int gesetzt) => _risse(feld) == 4 ? _r.Sichern.BohrhakenHaelt(gesetzt) : Material(gesetzt).Haelt[_risse(feld) - 1];
    /// <summary>Gut, angeschlagen oder nicht mehr da.</summary>
    public Geraetezustand Zustand(int gesetzt, int jahr) => gesetzt == 0 || jahr - gesetzt > _s.AltBis ? Geraetezustand.Kaputt : jahr - gesetzt > _s.GutBis ? Geraetezustand.Angeschlagen : Geraetezustand.Gut;

    /// <summary>So viele Seilschaften waren von der ersten Begehung bis Ende dieses Jahres in der Route.</summary>
    public double SeilschaftenBis(Route r, int jahr) { double s = 0; for (int y = r.Jahr ?? int.MaxValue; y <= jahr; y++) s += _s.Seilschaften(r, y); return s; }

    // ---- Rechnen -------------------------------------------------------------------------------------------------------------------------

    /// <summary>Alle Plätze einer Route in diesem Jahr, von unten nach oben. Die Seilschaften des Jahres selbst zählen noch nicht, nur die Erstbegeher.</summary>
    /// <param name="seilschaften">Wie viele in einem Jahr kamen. Ohne Angabe wird geschätzt.</param>
    public IReadOnlyList<Hakenplatz> Plaetze(Route r, int jahr, Func<int, double>? seilschaften = null, Func<int, bool>? beliebt = null)
    {
        lock (_schloss)
        {
            var l = seilschaften is null ? Hole(r) : new Linie { Id = r.Id, Route = r, Glieder = Weg.Glieder(_g, r).ToList() };
            return Rechne(l, jahr, seilschaften is null ? Math.Min(Seit, jahr) : jahr, seilschaften ?? (y => _s.Seilschaften(r, y)), beliebt ?? (y => _s.Beliebt(r, y)));
        }
    }

    private Linie Hole(Route r) => _linien.TryGetValue(r.Id, out var l) ? l : _linien[r.Id] = new Linie { Id = r.Id, Route = r, Glieder = Weg.Glieder(_g, r).ToList() };

    private Hakenplatz[] Rechne(Linie l, int jahr, int bis, Func<int, double> seilschaften, Func<int, bool> beliebt)
    {
        // Alle zwei Meter ein Platz, wo mit Haken geklettert wird, und alle 50 m ein Stand. Wo man frei klettert, nur so viele, wie man zum Sichern braucht
        var feld = new List<int>(); var stand = new List<bool>(); var sicher = new List<bool>(); double weit = 0, naechster = _s.AbstandM / 2, frei = 0, zwischen = .5; int k = 0, jeSeil = (int)Math.Round(_s.SeillaengeM / _s.AbstandM); double naechsterStand = _s.SeillaengeM / 2;
        foreach (var x in l.Glieder)
        {
            if (l.Route is null ? l.Frei.Contains(x.Feld) : !MitHaken(x.Feld))
            {
                weit = 0; naechster = _s.AbstandM / 2; k = 0;
                double je = SicherungJeM(x.Feld); if (je <= 0) continue;
                bool ohneStand = _risse(x.Feld) == 4; double staende = ohneStand ? 0 : _s.JeStand / _s.SeillaengeM * (_g.Eis[x.Feld] == 0 ? 1 : 1 - _g.AnteilEis[x.Feld] / 100.0);
                for (zwischen += (je - staende) * x.LaengeM; zwischen >= 1; zwischen--) { feld.Add(x.Feld); stand.Add(false); sicher.Add(true); }
                if (!ohneStand) for (frei += x.LaengeM * staende * _s.SeillaengeM / _s.JeStand; frei >= naechsterStand; naechsterStand += _s.SeillaengeM) for (int i = 0; i < _s.JeStand; i++) { feld.Add(x.Feld); stand.Add(true); sicher.Add(true); }
                continue;
            }
            for (weit += x.LaengeM; naechster <= weit; naechster += _s.AbstandM) { feld.Add(x.Feld); stand.Add(k++ % jeSeil < _s.JeStand); sicher.Add(false); }
        }
        int n = feld.Count; var steckt = new int[n]; var glatt = feld.Select(f => _risse(f) == 4).ToArray(); var wurf = new FesterWurf("haken|" + l.Id);
        var rang = Enumerable.Range(0, n).OrderBy(i => glatt[i] ? 0 : stand[i] ? 1 : 2).ThenByDescending(i => _r.Haken.Wert(_risse(feld[i]))).ThenByDescending(i => _g.Fels[feld[i]]).ThenBy(i => wurf[i]).ToArray();
        // Haken zum Hochziehen und Haken nur zum Sichern zählen getrennt, sonst nähme die eine Strecke der anderen etwas weg
        var rest = new double[2]; double warten = 0;

        if (l.Route?.Jahr is int erst && erst <= jahr)
            for (int y = erst; y <= Math.Max(erst, bis - 1); y++)
            {
                double s = seilschaften(y);
                // Glatte Stellen bohrt die erste Seilschaft, die nichts Brauchbares findet. Auf beliebten Routen ersetzt sie jemand, sobald sie alt sind
                Ersetze(y, beliebt);
                if (rang.Any(i => glatt[i] && Zustand(steckt[i], y) == Geraetezustand.Kaputt) && (warten += s) >= 1 - 1e-9) { warten = 0; Setze(y, n, true, false); Setze(y, n, true, true); }
                // In Rissen schlägt jeder selbst, wo nichts Gutes steckt, und verliert einen Teil davon
                foreach (bool art in new[] { false, true })
                {
                    int leer = rang.Count(i => sicher[i] == art && !glatt[i] && Zustand(steckt[i], y) != Geraetezustand.Gut), a = art ? 1 : 0;
                    rest[a] += leer * (1 - Math.Pow(1 - Material(y).Verlust * _s.AbstandM / 100, s));
                    int neu = (int)(rest[a] + 1e-9); rest[a] -= neu; Setze(y, neu, false, art);
                }
            }
        // Seit Spielbeginn zählen die echten Touren
        int stehen = bis; foreach (var (zehn, d) in l.Dazu)
        {
            int y = Math.Clamp(zehn + 5, bis, Math.Max(bis, jahr));
            for (; stehen < y; stehen++) Ersetze(stehen, beliebt);
            int bohr = Setze(y, (int)(d.Bohrhaken + 1e-6), true, false); Setze(y, bohr, true, true); Setze(y, (int)(d.Haken + 1e-6), false, false); Setze(y, (int)(d.Sicherung + 1e-6), false, true);
        }
        for (; stehen <= jahr; stehen++) if (l.Route?.Jahr <= stehen) Ersetze(stehen, beliebt);
        return Enumerable.Range(0, n).Select(i => new Hakenplatz(feld[i], glatt[i], stand[i], Zustand(steckt[i], jahr) == Geraetezustand.Kaputt ? 0 : steckt[i], sicher[i])).ToArray();

        int Setze(int y, int zahl, bool bohrhaken, bool art) { foreach (int i in rang) { if (zahl <= 0) return 0; if (sicher[i] == art && glatt[i] == bohrhaken && Zustand(steckt[i], y) != Geraetezustand.Gut) { steckt[i] = y; zahl--; } } return zahl; }
        void Ersetze(int y, Func<int, bool> voll) { if (l.Route is null || !rang.Any(i => glatt[i] && Zustand(steckt[i], y) == Geraetezustand.Angeschlagen) || !voll(y)) return; foreach (int i in rang) if (glatt[i] && Zustand(steckt[i], y) == Geraetezustand.Angeschlagen) steckt[i] = y; }
    }

    // ---- Nachschlagen --------------------------------------------------------------------------------------------------------------------

    /// <summary>Was in diesem Feld steckt. Führen mehrere Routen hindurch, zählt die, in der am meisten steckt. Eine Route, die es offiziell erst später gibt, zählt, sobald im Spiel jemand dort war.</summary>
    public Steckfeld An(int feld)
    {
        lock (_schloss)
        {
            Steckfeld b = default;
            foreach (int nr in _g.RoutenAmFeld(feld)) if (_g.Routen[nr] is { GleichWie: null, OhneLinie: false } r && r.Felder.Length > 1 && (r.Jahr <= Jahr || _linien.TryGetValue(r.Id, out var eigen) && eigen.Dazu.Count > 0)) Besser(Felder(Hole(r)));
            if (_neueAmFeld.TryGetValue(feld, out var neue)) foreach (var l in neue) Besser(Felder(l));
            return b;
            void Besser(Dictionary<int, Steckfeld> d) { if (d.TryGetValue(feld, out var x) && (b.Plaetze == 0 || (double)x.Gut / x.Plaetze > (double)b.Gut / b.Plaetze || x.Gut * b.Plaetze == b.Gut * x.Plaetze && x.Alt * b.Plaetze > b.Alt * x.Plaetze)) b = x; }
        }
    }

    private Dictionary<int, Steckfeld> Felder(Linie l) => l.Felder ??= Rechne(l, Jahr, Math.Min(Seit, Jahr), y => l.Route is null ? 0 : _s.Seilschaften(l.Route, y), y => l.Route is not null && _s.Beliebt(l.Route, y)).GroupBy(p => p.Feld).ToDictionary(p => p.Key, p =>
    {
        var gut = p.Where(x => Zustand(x.Jahr, Jahr) == Geraetezustand.Gut).ToArray(); var alt = p.Where(x => Zustand(x.Jahr, Jahr) == Geraetezustand.Angeschlagen).ToArray();
        return new Steckfeld(p.Count(), gut.Length, alt.Length, gut.Length == 0 ? 0 : gut.Average(x => Haelt(x.Feld, x.Jahr)), alt.Length == 0 ? 0 : alt.Average(x => Haelt(x.Feld, x.Jahr)) * _s.AltHaeltMal, p.First().Glatt, p.Where(x => x.Stand).All(x => Zustand(x.Jahr, Jahr) == Geraetezustand.Gut),
            p.First().Sicherung ? Math.Max(p.Count(), l.Glieder.Where(x => x.Feld == p.Key).Sum(x => x.LaengeM) / _s.AbstandM) : p.Count());
    });

    /// <summary>Welcher Teil des Felds schon steckt, gemessen an einem Haken alle 2 m, und wie gut es hält. Wer Haken dabeihat, nutzt angeschlagene nicht, sondern schlägt neue. Alte Bohrhaken nutzt jeder, der nicht neu bohrt.</summary>
    public (double Anteil, double Haelt) Brauchbar(int feld, bool eigene, bool neuBohren = false)
    {
        var x = An(feld);
        if (x.Plaetze == 0) return (0, 0);
        int alt = x.Bohrhaken ? neuBohren ? 0 : x.Alt : eigene ? 0 : x.Alt, n = x.Gut + alt;
        return n == 0 ? (0, 0) : (n / x.AlleZweiMeter, (x.Gut * x.HaltGut + alt * x.HaltAlt) / n);
    }

    /// <summary>Stecken an dieser Stelle alle Stände? Dann kostet das Abseilen keinen Haken.</summary>
    public bool StandSteckt(Stelle st) { foreach (var g in st.Glieder) { var x = An(g.Feld); if (x.Plaetze == 0 || !x.Staende) return false; } return true; }

    // ---- Echte Touren --------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Eine echte Seilschaft hat diese Stelle geklettert und etwas stecken lassen. Auf einer Linie, die noch keine Route ist, wird die Stelle dabei angelegt.
    /// </summary>
    /// <param name="sicherung">Haken auf Strecken, die man frei klettert.</param>
    /// <param name="mitHaken">Haben sie sich an den Haken hochgezogen?</param>
    public void Setzt(Stelle st, double haken, double bohrhaken, double sicherung = 0, bool mitHaken = true)
    {
        if (st.Linie is not string id) return;
        lock (_schloss)
        {
            Linie l;
            if ((_g.Route(id) is { GleichWie: { } wie } ? _g.Route(wie) ?? _g.Route(id) : _g.Route(id)) is { } r) { if (haken + bohrhaken + sicherung <= 0) return; l = Hole(r); }
            else
            {
                if (!_linien.TryGetValue(id, out l!)) l = _linien[id] = new Linie { Id = id };
                foreach (var g in st.Glieder)
                {
                    if (_g.Fels[g.Feld] < 3) continue;
                    if (l.Glieder.All(x => x.Feld != g.Feld)) { Neu(l, g); if (!mitHaken) l.Frei.Add(g.Feld); }
                    else if (mitHaken) l.Frei.Remove(g.Feld);
                }
            }
            var d = l.Dazu.GetValueOrDefault(Jahr / 10 * 10); var n = (Haken: d.Haken + haken, Bohrhaken: d.Bohrhaken + bohrhaken, Sicherung: d.Sicherung + sicherung); l.Dazu[Jahr / 10 * 10] = n;
            // Neu gerechnet wird erst, wenn wieder ein ganzer Haken dazukam
            static int Ganz(double x) => (int)(x + 1e-6);
            if (l.Route is null || Ganz(n.Haken) != Ganz(d.Haken) || Ganz(n.Bohrhaken) != Ganz(d.Bohrhaken) || Ganz(n.Sicherung) != Ganz(d.Sicherung)) l.Felder = null;
        }
    }
    private void Neu(Linie l, Glied g) { l.Glieder.Add(g); if (!_neueAmFeld.TryGetValue(g.Feld, out var a)) _neueAmFeld[g.Feld] = a = new(); a.Add(l); }

    // ---- Spielstand ----------------------------------------------------------------------------------------------------------------------

    // Nichts wird gerundet, sonst zählt nach dem Laden ein Haken mehr oder weniger
    public JsonObject Speichern()
    {
        lock (_schloss)
        {
            var linien = new JsonObject(); var neu = new JsonObject();
            foreach (var l in _linien.Values.OrderBy(l => l.Id, StringComparer.Ordinal))
            {
                if (l.Dazu.Count == 0) continue;
                linien[l.Id] = new JsonArray(l.Dazu.Select(d => (JsonNode?)(d.Value.Sicherung > 0 ? new JsonArray(d.Key, d.Value.Haken, d.Value.Bohrhaken, d.Value.Sicherung) : new JsonArray(d.Key, d.Value.Haken, d.Value.Bohrhaken))).ToArray());
                if (l.Route is null) neu[l.Id] = new JsonArray(l.Glieder.Select(g => (JsonNode?)(l.Frei.Contains(g.Feld) ? new JsonArray(g.Feld, g.LaengeM, 1) : new JsonArray(g.Feld, g.LaengeM))).ToArray());
            }
            return new JsonObject { ["seit"] = Seit, ["linien"] = linien, ["neu"] = neu };
        }
    }
    /// <summary>Haken auf Linien, die keine Route sind, fallen weg. Ferne Touren lassen nur an Routen etwas zurück (WM-E).</summary>
    internal void VergissEigene() { lock (_schloss) { if (_neueAmFeld.Count == 0) return; _neueAmFeld.Clear(); foreach (string id in _linien.Where(l => l.Value.Route is null).Select(l => l.Key).ToArray()) _linien.Remove(id); } }

    public void Laden(JsonObject o)
    {
        lock (_schloss)
        {
            _linien.Clear(); _neueAmFeld.Clear(); Seit = o["seit"]!.GetValue<int>();
            foreach (var (id, a) in o["linien"]!.AsObject())
            {
                Linie l;
                if (_g.Route(id) is { } r) l = Hole(r);
                else
                {
                    l = _linien[id] = new Linie { Id = id };
                    foreach (var g in o["neu"]![id]!.AsArray()) { int f = g![0]!.GetValue<int>(); if (f < 0 || f >= _g.N) throw new InvalidDataException("Haken auf einem Feld, das es nicht gibt"); Neu(l, new Glied(f, g[1]!.GetValue<double>(), 0)); if (g.AsArray().Count > 2) l.Frei.Add(f); }
                }
                foreach (var d in a!.AsArray()) l.Dazu[d![0]!.GetValue<int>()] = (d[1]!.GetValue<double>(), d[2]!.GetValue<double>(), d.AsArray().Count > 3 ? d[3]!.GetValue<double>() : 0);
            }
        }
    }
}
