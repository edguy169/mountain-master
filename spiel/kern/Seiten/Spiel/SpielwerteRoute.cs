using System.Text.Json.Nodes;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Seiten.Spiel;

// Am Ausgangspunkt die Route wechseln und ganz ohne Route anfangen (SPIELTEST-1, Punkt 5 und 4; P323 „Alles, was man von dort aus kann, geht“, P171)
public sealed partial class Spielwerte
{
    private const string KeineLagerHier = "keine_lager_hier";
    /// <summary>Unten am Ausgangspunkt oder im Basislager darf man die Route noch wechseln. Feste Touren der Kindheit und Abenteuer haben ihre Route.</summary>
    public bool KannWechseln => (Ex is null || Ex.Leiter == _t.Ich) && _t.Laeuft && !_t.Unterwegs && !_t.Erkundet && _t.Abenteuer is null && _t.Bericht is null && Kind is null && Lehre is null && !Eigen && (Ex is null ? !_t.Expedition && Gruppe is not null : Ex is { ZiehtAb: false, Angriff: null, LagerFrage: null, Stand: Expeditionsstand.Laeuft } x && x.Leiter == _t.Ich && x.Leute.First(l => l.Nummer == _t.Ich) is { Wo: 0, Da: true });
    private static bool NichtsAmBerg(Expedition x) => x.Da.All(l => l.Wo == 0) && x.Lager.Skip(1).All(l => !l.Steht && l.Weg <= 0 && l.MaterialKg + l.Rationen + l.Flaschen <= 0);
    /// <summary>Sie sind unterwegs, packen aber gerade unten für eine neue Linie.</summary>
    private bool AufTour => _t.Laeuft && !_t.Packt;
    public bool Packt => _t.Packt;
    public bool OhneRoute => _t.Laeuft ? _t.OhneRoute : _z.ErstAnsehen;

    /// <summary>Die Seite mit den bekannten Routen, von dort kann man auch eine Linie malen oder sich eine vorschlagen lassen.</summary>
    public string RouteSuchen() => _kern.Ansicht.Beginne(OhneRoute ? "" : GeplanteRoute) ?? Seitennamen.Planung;
    /// <summary>Die neue Linie steht fest. Bevor sie gilt, wird dafür gepackt.</summary>
    private void PackeFuer(Planlinie linie) { if (_t.PackVorher is null) { _t.PackVorher = Packstand(); _t.PackVorher.OhneLinieVon = _t.LinieVon is null; } _t.LinieVon ??= Tourlinie; _t.NeueLinie = linie; _t.Packt = true; Packe(); }
    public string NachRoute => _t.Packt ? Seitennamen.Packliste : TourSeite;
    public string PackenAbbrechen() { _t.Packt = false; _t.NeueLinie = null; _t.Umbesetzen = false; Verwerfen(); if (_t.PackVorher is { } p) { Hole(p); if (p.OhneLinieVon) _t.LinieVon = null; } _t.PackVorher = null; return Seitennamen.Expedition; }

    /// <summary>Gepackt ist, ab jetzt gilt die neue Linie. Was man vorher gesehen hat und wie es jedem geht, bleibt.</summary>
    public string FertigGepackt()
    {
        if (!_t.Packt || _t.NeueLinie is not { } linie) return TourSeite; var alt = Ex; var tag = Tourtag; if (_t.NeuesZiel) return BeginneNeuesZiel(linie); var vorher = alt is null ? _kern.Bergtour!.Verlauf.Unten(tag) : (_t.TageGewartet, _t.TageErkundet); _t.Zurueck = false;
        // Läuft die Expedition schon, wird immer umgebaut. Die Zeit läuft weiter, und im Basislager liegt, was noch da ist (FIX-13, Fund 45). Nur vor dem ersten Tag wird ganz neu geplant
        if (alt is not null && (!NichtsAmBerg(alt) || MitLagern && alt.Heute > alt.Beginn)) { if (!BaueUm(alt)) return Frage(KeineLagerHier); _kern.PackeUm(alt, Gepackt()); Gilt(linie); return Seitennamen.Expedition; }
        if (MitLagern) { _t.Tagebuch.AddRange(Lagertagebuch()); bool lief = _t.Expedition; _t.Expedition = true; if (!StarteExpedition(tag, alt)) { _t.Expedition = lief; return Frage(KeineLagerHier); } }
        else { if (alt is not null) { WerFehlt(); _t.Tagebuch.AddRange(Lagertagebuch()); _kern.BeendeExpedition(); } _t.Expedition = false; (_t.TageGewartet, _t.TageErkundet) = vorher; }
        Gilt(linie); if (!_t.Expedition) StelleTour(tag, false); return Seitennamen.Expedition;
    }
    private void Gilt(Planlinie linie)
    {
        if (Planlinie is { Umgeht.Length: > 0 } frei) linie = frei;
        _t.Packt = _t.OhneRoute = _z.ErstAnsehen = false; _t.NeueLinie = null; _t.PackVorher = null; _t.Gruende.Clear(); _t.VonHand.Clear(); NimmLinie(linie);
    }
    /// <summary>Steht schon etwas am Berg, wird umgebaut (P171): Lager, die auch auf der neuen Linie liegen, bleiben.</summary>
    private bool BaueUm(Expedition x) => _kern.BaueUm(x, _kern.Ansicht.LinieAus(Planlinie));

    /// <summary>Was man am Ausgangspunkt ohne Route tun kann. Losgehen geht erst mit einer Linie.</summary>
    private Ding ErstAnsehen() => new(T("seite.route_ohne_titel"), Unten().Select(u => u == Los ? (T("seite.route_aussuchen"), (Func<string>)RouteSuchen) : (T(u == Glas ? "leiten.auftrag_fernglas" : Untentexte[u]), () => TuUnten(u))).ToArray()) { Grund = T("seite.route_ohne_grund") };
}
