using System.Text.Json.Nodes;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Bewegung;

/// <summary>Ein Stück Fixseil von rund 50 m mit seinen Ankern (P69, P99).</summary>
public sealed class Fixseilstueck
{
    public int Nr { get; internal init; }
    /// <summary>Das Feld, in dem es beginnt.</summary>
    public int Feld { get; internal init; }
    /// <summary>Tag, an dem es gelegt wurde, seit Weltbeginn.</summary>
    public int Gelegt { get; internal init; }
    public Geraetezustand Zustand { get; internal set; }
    /// <summary>Sieht man den Schaden, oder steckt er unter Schnee oder innen im Kern? Einmal gewürfelt, wenn er entsteht.</summary>
    public bool SchadenSichtbar { get; internal set; }
    /// <summary>Bis zu dieser Woche nach dem Legen ist gerechnet, wie es gealtert ist.</summary>
    internal int Woche { get; set; }
    /// <summary>In dieser Woche ist zuletzt etwas mit ihm passiert. Nur sie steht im Spielstand, denn wie oft jemand nachgesehen hat, ändert am Seil nichts.</summary>
    internal int Fest { get; set; }
    /// <summary>Minute seit Weltbeginn, zu der es jemand aus dem Schnee gegraben hat, 0 wenn nie.</summary>
    internal int Frei { get; set; }
    /// <summary>Wie oft es sein Gewicht nicht hält, wenn sich jemand dranhängt.</summary>
    public double Reisst(Fixseilregeln r) => Zustand switch { Geraetezustand.Gut => 0, Geraetezustand.Angeschlagen => r.Reisst, _ => 1 };
}

/// <summary>
/// Die Fixseile einer Gegend. Sie gehören zum Berg und stehen im Spielstand. Wie schnell sie altern, hängt am Jahr und am Platz. Jede Woche hat für jedes Stück ihren festen Wurf,
/// deshalb kommt dasselbe heraus, egal wann jemand nachsieht.
/// </summary>
public sealed class Fixseile
{
    private readonly WeltAmBerg _welt;
    private readonly Bewegungsregeln _regeln;
    private Fixseilregeln R => _regeln.Fixseil;
    private readonly SortedDictionary<int, Fixseilstueck> _stuecke = new();
    private readonly Dictionary<int, int[]> _amFeld = new();
    private readonly FesterWurf _altern, _sichtbar;
    private int _naechste;
    private readonly bool[] _bruch;

    public Fixseile(WeltAmBerg welt, Bewegungsregeln regeln)
    {
        _welt = welt; _regeln = regeln; _altern = new FesterWurf($"{welt.Wetter.Saat}|fixseil"); _sichtbar = new FesterWurf($"{welt.Wetter.Saat}|fixseil|schaden");
        _bruch = welt.Gelaende.Bausteine.Select(b => b == "Gletscherbruch").ToArray();
    }

    public int Anzahl => _stuecke.Count;
    /// <summary>Die Nummer des nächsten Stücks. Was später gelegt wird, hat diese oder eine höhere.</summary>
    internal int Naechste => _naechste;
    /// <summary>Bis zu diesem Morgen ist gerechnet, was auf die Seile heruntergekommen ist. 0: noch nie, etwa in einem alten Spielstand.</summary>
    internal int Bis { get; set; }
    public IReadOnlyCollection<Fixseilstueck> Stuecke => _stuecke.Values;

    /// <summary>So viele Stück braucht ein Weg, jedes 50 m.</summary>
    public int Bedarf(double meter) => (int)Math.Ceiling(meter / R.StueckM - 1e-9);
    /// <summary>Gewicht eines Stücks in diesem Jahr.</summary>
    public double KgJeStueck => R.Kg[_welt.Jahr.Jahr];

    /// <summary>Hängt an jedem Kletterfeld der Stelle ein Seil?</summary>
    public bool Liegt(Stelle st) { foreach (var g in st.Glieder) if (!_amFeld.ContainsKey(g.Feld) && !_welt.Gelaende.FestesSeil(g.Feld)) return false; return true; }

    /// <summary>Legt neue Seile an der Stelle, alte dort sind damit ersetzt. Gibt die Zahl der Stücke.</summary>
    public int Lege(Stelle st, DateOnly tag)
    {
        int nr = Wetter.TagNr(tag); if (_stuecke.Count == 0) Bis = nr;
        Loesche(st.Glieder.Select(g => g.Feld));
         double frei = 0; var letzte = -1; int n = 0;
        foreach (var g in st.Glieder)
        {
            var hier = new List<int>();
            if (frei > 0) hier.Add(letzte);
            double rest = g.LaengeM - frei;
            while (rest > 0 || hier.Count == 0)
            {
                letzte = _naechste++; n++; hier.Add(letzte);
                _stuecke[letzte] = new Fixseilstueck { Nr = letzte, Feld = g.Feld, Gelegt = nr };
                rest -= R.StueckM;
            }
            frei = -rest;
            _amFeld[g.Feld] = hier.ToArray();
        }
        return n;
    }

    /// <summary>Die Stücke, an die man sich an dieser Stelle hängt, auf dem Stand dieses Tages.</summary>
    public IReadOnlyList<Fixseilstueck> An(Stelle st, DateOnly tag)
    {
        var l = new List<Fixseilstueck>();
        foreach (var g in st.Glieder)
            if (_amFeld.TryGetValue(g.Feld, out var s)) foreach (int i in s) if (_stuecke[i] is var x && !l.Contains(x)) { Altere(x, Wetter.TagNr(tag)); l.Add(x); }
        return l;
    }

    private void Altere(Fixseilstueck s, int heute)
    {
        int bis = (heute - s.Gelegt) / 7; var g = _welt.Gelaende;
        double p = R.JeWoche[_welt.Jahr.Jahr] * (_bruch[g.Baustein[s.Feld]] ? R.EisbruchMal : Geschuetzt(s.Feld) ? R.GeschuetztMal : 1);
        while (s.Woche < bis && s.Zustand != Geraetezustand.Kaputt)
        {
            long stelle = (long)s.Nr << 20 | (uint)++s.Woche;
            if (_altern[stelle] < p) { s.Zustand++; s.SchadenSichtbar = _sichtbar[stelle] >= R.Versteckt; s.Fest = s.Woche; }
        }
        s.Woche = Math.Max(s.Woche, bis);
    }

    /// <summary>ANNAHME: Trocken und geschützt ist eine Felswand ab 70 Grad ohne Eis, dort bleibt kein Schnee liegen.</summary>
    private bool Geschuetzt(int f) => _welt.Gelaende.Eis[f] == 0 && _welt.Gelaende.Fels[f] > 0 && _welt.Gelaende.Steil[f] >= _regeln.BigwallAb;

    /// <summary>
    /// Liegt es unter Neuschnee (P69)? Seit es gelegt oder zuletzt ausgegraben wurde, muss genug gefallen oder dorthin geweht sein, und es muss noch so viel liegen. Im steilen Fels bleibt kein Schnee liegen.
    /// </summary>
    public bool Begraben(Fixseilstueck s, DateOnly tag, double uhr)
    {
        (tag, uhr) = Verhaeltnisse.Zeit(tag, uhr); var g = _welt.Gelaende; int jetzt = Welt.Schnee.Minute(tag, uhr);
        if (g.Fels[s.Feld] >= 3 && g.Eis[s.Feld] == 0 || _welt.Schnee.Lage(tag, Math.Floor(uhr)).Cm(s.Feld) < R.BegrabenAb) return false;
        return _welt.Schnee.InDieSpur(_welt.Schnee.Klasse(s.Feld), Math.Max(Math.Max(s.Gelegt * 1440, s.Frei), jetzt - Rueckblick), jetzt, R.BegrabenAb) >= R.BegrabenAb;
    }
    private const int Rueckblick = 60 * 1440;               // Schnee von vor zwei Monaten hat sich längst gesetzt
    public void GrabeAus(Fixseilstueck s, DateOnly tag, double uhr) { (tag, uhr) = Verhaeltnisse.Zeit(tag, uhr); s.Frei = Welt.Schnee.Minute(tag, uhr); }

    /// <summary>Die Felder, in denen gerade Seile hängen.</summary>
    public IReadOnlyCollection<int> Felder => _amFeld.Keys;
    /// <summary>Ein Stein trifft in diesem Feld ein Seil und reißt es ab (P69). Hängen dort mehrere Stücke, trifft es das erste.</summary>
    public bool Steinschlag(int feld) { if (!_amFeld.TryGetValue(feld, out var s)) return false; Entferne(s[0]); return true; }

    /// <summary>Ein Schaden, etwa durch einen Stein.</summary>
    public void Beschaedige(Fixseilstueck s, bool sichtbar) { if (s.Zustand < Geraetezustand.Kaputt) s.Zustand++; s.SchadenSichtbar = sichtbar; s.Fest = s.Woche; }
    /// <summary>Ausgebessert ist es an diesem Tag wieder gut. Die Wochen bis dahin sind damit abgegolten und werden nicht später nachgeholt.</summary>
    public void BessereAus(Stelle st, DateOnly tag) { foreach (var s in An(st, tag)) BessereAus(s, tag); }
    public void BessereAus(Fixseilstueck s, DateOnly tag) { s.Zustand = Geraetezustand.Gut; s.SchadenSichtbar = false; s.Fest = s.Woche; s.Frei = Welt.Schnee.Minute(tag, 24); }

    /// <summary>
    /// Bemerkt er den Schaden (P99)? Sichtbares sieht jeder, der daran geht, je nach Risikoeinschätzung. Versteckte Schäden findet nur, wer gezielt prüft. Einmal je Kletterer, Stück und Tag.
    /// </summary>
    public bool Bemerkt(Fixseilstueck s, Geher wer, DateOnly tag, bool gezielt, bool schlechteSicht)
    {
        if (s.Zustand == Geraetezustand.Gut) return false;
        return new FesterWurf($"{_welt.Wetter.Saat}|seil sehen|{wer.Wer.Nummer}|{Wetter.TagNr(tag)}")[s.Nr] < BemerktChance(s.SchadenSichtbar, wer.Koennen(Faehigkeit.Risiko), gezielt, schlechteSicht);
    }
    public double BemerktChance(bool sichtbar, double risiko, bool gezielt, bool schlechteSicht) =>
        (sichtbar ? _welt.Regeln.Erkennt(risiko) : gezielt ? R.FindetVersteckte[risiko] : 0) * (schlechteSicht ? R.SchlechteSicht : 1);

    /// <summary>Wie ein Riss ausgeht: Er fällt bis zum nächsten Anker unter sich. Hält der nicht, stürzt er ab, im Firn kann er sich noch fangen, im Flachen passiert nichts.</summary>
    public Sturzausgang Riss(Geher wer, int feld, Sicherung sicherung, Stellenrechnung s, DateOnly tag, double uhr)
    {
        if (s.Schwerster(feld) < 3 && _welt.Gelaende.Steil[feld] < R.SturzAb) return Sturzausgang.Nichts;
        double anker = R.Anker[_welt.Jahr.Jahr], faengt = sicherung.FaengtSich(wer, feld, tag, uhr); var a = R.AnkerFolge;
        return new Sturzausgang(a[0], a[1], a[2], a[3], 0).Mal(anker).Und(Sturzausgang.Nichts.Mal((1 - anker) * faengt)).Und(Sturzausgang.NurAbsturz.Mal((1 - anker) * (1 - faengt)));
    }

    /// <summary>Diese Seile sind weg, gerissen oder von Lawine, Eis oder Steinen mitgenommen.</summary>
    public void Loesche(IEnumerable<int> felder) { foreach (int f in felder) if (_amFeld.TryGetValue(f, out var s)) foreach (int i in s.ToArray()) Entferne(i); }
    public void Entferne(int nr)
    {
        if (!_stuecke.Remove(nr)) return;
        foreach (int f in _amFeld.Where(p => p.Value.Contains(nr)).Select(p => p.Key).ToArray()) if (_amFeld[f].Where(i => i != nr).ToArray() is { Length: > 0 } rest) _amFeld[f] = rest; else _amFeld.Remove(f);
    }

    // ---- Spielstand -----------------------------------------------------------------------------------------------------------------------

    public JsonObject Speichern() => new()
    {
        ["naechste"] = _naechste, ["bis"] = Bis,
        ["stuecke"] = new JsonArray(_stuecke.Values.Select(s => (JsonNode?)new JsonArray(s.Nr, s.Feld, s.Gelegt, (int)s.Zustand, s.SchadenSichtbar ? 1 : 0, s.Fest, s.Frei)).ToArray()),
        ["felder"] = new JsonArray(_amFeld.OrderBy(p => p.Key).Select(p => (JsonNode?)new JsonArray(p.Value.Prepend(p.Key).Select(i => (JsonNode?)i).ToArray())).ToArray()),
    };
    public void Laden(JsonObject o)
    {
        _stuecke.Clear(); _amFeld.Clear(); _naechste = o["naechste"]!.GetValue<int>(); Bis = o["bis"]?.GetValue<int>() ?? 0;
        foreach (var e in o["stuecke"]!.AsArray())
        {
            int Z(int i) => e![i]!.GetValue<int>();
            if (Z(1) < 0 || Z(1) >= _welt.Gelaende.N) throw new InvalidDataException("Seil auf einem Feld, das es nicht gibt");
            _stuecke[Z(0)] = new Fixseilstueck { Nr = Z(0), Feld = Z(1), Gelegt = Z(2), Zustand = (Geraetezustand)Z(3), SchadenSichtbar = Z(4) != 0, Woche = Z(5), Fest = Z(5), Frei = e!.AsArray().Count > 6 ? Z(6) : 0 };        // ältere Spielstände kennen das Ausgraben noch nicht
        }
        foreach (var e in o["felder"]!.AsArray())
        {
            var z = e!.AsArray().Select(x => x!.GetValue<int>()).ToArray();
            if (z.Skip(1).Any(i => !_stuecke.ContainsKey(i))) throw new InvalidDataException("Seil, das es nicht gibt");
            _amFeld[z[0]] = z[1..];
        }
    }
}
