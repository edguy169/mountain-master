using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;

using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Seiten.Spiel;

/// <summary>Die beste eigene Zeit auf einer Route.</summary>
public sealed class Eigenzeit { public double Stunden { get; set; } public int Jahr { get; set; } public string Wer { get; set; } = ""; }

// Tour auf Zeit (SPIELTEST-2, Punkt 18, Codingplan S7.4): leicht packen, schnell gehen, und die Uhr läuft sichtbar mit
public sealed partial class Spielwerte
{
    /// <summary>Gegen die Uhr geht es nur in einem Zug, also ohne Lager.</summary>
    private bool KannAufZeit => Weise(_z.Stil) == Expeditionsart.Alpinstil && !IstAbenteuer && Kind is null;
    private bool AufZeit => _z.AufZeit && KannAufZeit && !OhneRoute;

    private static readonly Lazy<IReadOnlyDictionary<string, (int Jahr, double Stunden)[]>> EchteZeiten = new(() =>
    {
        var asm = typeof(Spielwerte).Assembly; using var s = asm.GetManifestResourceStream(asm.GetManifestResourceNames().Single(n => n.EndsWith(".bestzeiten.json", StringComparison.Ordinal)))!; using var d = JsonDocument.Parse(s);
        return d.RootElement.GetProperty("routen").EnumerateObject().ToDictionary(r => r.Name, r => r.Value.EnumerateArray().Select(x => (x[0].GetInt32(), x[1].GetDouble())).ToArray(), StringComparer.Ordinal);
    });
    private string Zeitroute => Gewaehlte is var l && !l.Eigene ? l.Route : l.Umgeht.Length > 0 ? l.Umgeht : l.GleichWie.Length > 0 ? l.GleichWie : _z.Gebiet + "|" + string.Join(',', l.Felder);
    /// <summary>Die beste Zeit, die man in diesem Jahr kennt, eine echte oder eine eigene von früher. Nichts, wenn noch niemand auf die Uhr gesehen hat.</summary>
    private (double Stunden, int Jahr, string Wer)? Bestzeit
    {
        get
        {
            (double, int, string)? b = EchteZeiten.Value.TryGetValue(Zeitroute, out var l) && l.Where(x => x.Jahr <= _z.Jahr).OrderBy(x => x.Stunden).FirstOrDefault() is { Jahr: > 0 } e ? (e.Stunden, e.Jahr, "") : null;
            return _z.Bestzeiten.TryGetValue(Zeitroute, out var m) && (b is null || m.Stunden < b.Value.Item1) ? (m.Stunden, m.Jahr, m.Wer) : b;
        }
    }
    /// <summary>Stunden und Minuten, so wie man eine Zeit liest: 2:22.</summary>
    private string Laufzeit(double stunden) { int m = (int)Math.Round(Math.Abs(stunden) * 60); return T("seite.zeit_format", ("stunden", m / 60), ("minuten", (m % 60).ToString("00", System.Globalization.CultureInfo.InvariantCulture))); }
    private string Bestwort => Bestzeit is not { } b ? T("seite.zeit_keine") : T("seite.zeit_beste", ("zeit", Laufzeit(b.Stunden)), ("jahr", b.Jahr.ToString(System.Globalization.CultureInfo.InvariantCulture)));

    // ---- Leicht packen ----------------------------------------------------------------------------------------------------------------

    private bool _leicht;
    private static readonly string[] OhneEile = { Kern.Packliste.Schlafsack, Kern.Packliste.Biwaksack, Kern.Packliste.Schlafplatz, Teil.Nachzug, Teil.Trittleitern };
    /// <summary>
    /// Wer schnell in weniger als einem Tag hinauf und wieder herunter kommt, lässt Leitern und alles für die Nacht zu Hause und nimmt Essen für einen Tag mit. Sonst wird gepackt wie immer.
    /// Wie lange es schnell dauert, rechnet <see cref="Schnellgang"/> mit den echten Leuten.
    /// </summary>
    private Packergebnis? Leicht(Packergebnis p, Weg auf, Weg ab)
    {
        var leicht = p with { Zeilen = p.Zeilen.Where(z => !OhneEile.Contains(z.Teil)).ToArray(), Naechte = 0 };
        var leute = _z.Teams[0].Leute.Select(n =>
        {
            var a = new Ausstattung(); foreach (var z in leicht.Zeilen.Where(z => z.Modell is not null && !z.FuerHochtraeger)) a[z.Teil] = new Geraet(z.Modell!) { Gekauft = _z.Jahr }; return _kern.Mitglied(n, a, 1);
        }).ToArray();
        return Schnellgang.Schaetze(_kern.Vorausschau, leute, auf.Stellen, ab.Stellen, Anfang.ToDateTime(new TimeOnly(5, 0))) is { } zug && zug.Hinauf + zug.Hinunter <= 24 ? leicht : null;
    }

    // ---- Unterwegs ----------------------------------------------------------------------------------------------------------------------

    /// <summary>Beim Losgehen: schnelles Tempo, und was die Figur glaubt, wie lange sie hinauf braucht.</summary>
    private void StarteUhr()
    {
        if (!AufZeit || Gruppe is not { } g) return; g.AufZeit = true; g.Technik = Technik.Schnell;
        _t.ZeitErwartet = Schnellgang.Schaetze(_kern.Vorausschau, g.Lebende.ToArray(), g.Auf.Stellen, g.Ab.Stellen, g.Jetzt)?.Hinauf ?? 0;
    }
    /// <summary>Wie lange sie seit dem letzten Losgehen am Ausgangspunkt unterwegs sind, und ob sie schon oben waren. Dann steht die Uhr.</summary>
    private (double Stunden, bool Oben)? Gelaufen()
    {
        if (_kern.Bergtour?.Verlauf is not { } v || Gruppe is not { } g) return null; var unten = v.Rasten.Where(r => r.AmAusgangspunkt && r.Leute.Contains(_t.Ich)).Select(r => v.Seit(r.Bis, r.BisUhr)).DefaultIfEmpty(double.MinValue).Max();
        var meine = v.Von(_t.Ich).Where(s => v.Seit(s.Tag, s.Uhr) >= unten - 1e-6).ToArray(); if (meine.Length == 0) return (0, false); double ab = meine.Min(s => v.Seit(s.Tag, s.Uhr));
        if (v.Gipfel.Where(x => x.Leute.Contains(_t.Ich)).Select(x => (double?)v.Seit(x.Tag, x.Uhr)).FirstOrDefault(t => t >= ab) is { } oben) return (oben - ab, true);
        if (g.Abwaerts) return ((meine.FirstOrDefault(s => s.Abwaerts) is { } r ? v.Seit(r.Tag, r.Uhr) : v.Seit(DateOnly.FromDateTime(g.Jetzt), g.Jetzt.TimeOfDay.TotalHours)) - ab, true); return (v.Seit(DateOnly.FromDateTime(g.Jetzt), g.Jetzt.TimeOfDay.TotalHours) - ab, false);
    }
    /// <summary>Die Uhr über dem Bild vom Berg, leer wenn es nicht gegen die Zeit geht.</summary>
    public JsonObject Zeituhr
    {
        get
        {
            if (!_t.Laeuft || !AufZeit || !_t.Unterwegs || Gelaufen() is not var (h, oben) || Gruppe is not { } g) return new JsonObject(); string stand = "", art = "";
            if (g.Umgekehrt) stand = T("seite.zeit_umgekehrt");
            else if (Bestzeit is { } b)
            {
                // So weit wären sie jetzt bei der besten Zeit: gleich verteilt nach dem, was die Stellen sonst dauern
                var st = g.Auf.Stellen; double ganz = st.Sum(s => s.Minuten), bis = oben || g.Abwaerts ? ganz : st.Take(g.Stelle).Sum(s => s.Minuten), hinter = h - b.Stunden * (ganz > 0 ? bis / ganz : 1); if (Math.Abs(hinter) * 60 >= 1) (stand, art) = (T(hinter > 0 ? "seite.zeit_hinter" : "seite.zeit_vor", ("zeit", Laufzeit(hinter))), hinter > 0 ? "achtung" : "ok");
            }
            else if (_t.ZeitErwartet > 0 && !oben) stand = T("seite.zeit_erwartet", ("zeit", Laufzeit(_t.ZeitErwartet))); return new JsonObject { ["zeit"] = Laufzeit(h), ["best"] = Bestwort, ["stand"] = stand, ["art"] = art, ["steht"] = oben };
        }
    }

    // ---- Danach ---------------------------------------------------------------------------------------------------------------------------

    /// <summary>Die Zeit vom Losgehen bis oben, so wie sie der Kern wertet. Ist sie besser als alle, die man kennt, merkt sie sich das Spiel für die nächsten Touren.</summary>
    private void NachDerUhr(Tourbericht b)
    {
        if (!AufZeit || _t.Expedition || _kern.Bergtour?.Verlauf is not { Stuecke.Count: > 0 } v || _kern.TourwertungFuer(n => K(n).Frau).Rechne(v).Von(_t.Ich) is not { Leistungen.Count: > 0 } w || w.Leistungen[0].Stunden is not (> 0 and var h)) return;
        b.Zeit = h; b.BesteVorher = Bestzeit?.Stunden ?? 0; if (b.BesteVorher <= 0 || h < b.BesteVorher) _z.Bestzeiten[Zeitroute] = new Eigenzeit { Stunden = h, Jahr = _z.Jahr, Wer = K(_t.Ich).Name };
    }
    private IEnumerable<JsonObject> Zeitzeilen()
    {
        if (_t.Bericht is not { Zeit: > 0 } b) yield break; bool neu = b.BesteVorher <= 0 || b.Zeit < b.BesteVorher;
        yield return Paar(T("seite.zeit_oben"), neu ? T(b.BesteVorher > 0 ? "seite.zeit_neu" : "seite.zeit_erste", ("zeit", Laufzeit(b.Zeit)), ("alt", Laufzeit(b.BesteVorher))) : T("seite.zeit_nicht", ("zeit", Laufzeit(b.Zeit)), ("alt", Laufzeit(b.BesteVorher))), neu ? "ok" : "");
    }
    /// <summary>Für die Wertung einer Tour auf Zeit kennt das Rekordbuch die beste Zeit auf dieser Route. Ohne die Wahl zählt die Uhr nicht, und alles bleibt wie bisher.</summary>
    private void StelleRekordbuch() { if (AufZeit && Bestzeit is { } b && _t.Bericht is null) { string r = Zeitroute; double h = b.Stunden; _kern.Tourwertung.Buch.Zeiten = id => id == r ? h : null; } }
}
