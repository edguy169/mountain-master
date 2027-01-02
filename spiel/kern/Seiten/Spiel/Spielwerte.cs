using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Seiten.Spiel;

/// <summary>
/// Die echten Werte hinter allen Seiten (S6.4). Hier steht keine Spielregel: Was man wählt, geht an den Kern, und was der Kern rechnet, wird zu fertigen Zeilen.
/// Aufgeteilt nach Seiten: Ziel, Team, neuer Kletterer, Packen, Tour, Expedition, Bericht.
/// </summary>
public sealed partial class Spielwerte : ISeitenwerte
{
    private readonly Spielkern _kern;
    private readonly Kopfangaben _kopf = new();
    private Reiseziele? _ziele;
    private Zustand _z = new();
    private Tourstand _t = new();

    public Spielwerte(Spielkern kern) => _kern = kern;

    /// <summary>Alle Dateien sind da, und es gibt mindestens ein Gebiet.</summary>
    public bool Bereit => _ziele is { Gebiete.Count: > 0 };

    public void NichtBereit() => _ziele = null;
    public void Bereite()
    {
        _kopf.Bereite(); _ziele = null; _kern.Formate.JahreFrueher = () => JahreFrueher;
        if (_kern.Daten is not { } d || !_kern.Bericht.Ok) return;
        _ziele = new Reiseziele(_kern.Wurzel, d, _kern.Bericht); LiesAbenteuerziele();
        // Einmal mit eigenem Würfel und eigener Kartei durchgespielt, dann steht die erste Tour nach dem Klick sofort da
        if (Bereit) _ = Teams.Gewuerfelt(_kern.Anlage, new Kartei(), new Zufall(1), Anspruch.Aus(6, 4, 3000), 1, 1975);
    }

    // ---- Kleine Helfer ----------------------------------------------------------------------------------------------------

    private Zufall W => _kern.Wuerfel;
    private Formate Fmt => _kern.Formate;
    private string T(string schluessel, params (string, object)[] werte) => _kern.Texte.Hole(schluessel, werte);
    private bool Englisch => _kern.Texte.Sprache == Texte.Grundsprache;
    /// <summary>Mitten im Satz schreibt man auf Englisch klein, auf Deutsch bleibt es, wie es ist.</summary>
    private string ImSatz(string text) => Englisch ? text.ToLowerInvariant() : text;
    /// <summary>Ein Schritt weiter oder zurück. Kommt die Wahl aus der aufgeklappten Liste, steht statt der Richtung die Stelle darin.</summary>
    private static int Kreis(int wert, int richtung, int zahl) => zahl == 0 ? 0 : richtung >= SeitenHilfe.Stelle ? Math.Min(richtung - SeitenHilfe.Stelle, zahl - 1) : ((wert + Math.Sign(richtung)) % zahl + zahl) % zahl;
    private static T Naechstes<T>(IReadOnlyList<T> alle, T jetzt, int richtung) { if (alle.Count == 0) return jetzt; int i = 0; for (; i < alle.Count; i++) if (EqualityComparer<T>.Default.Equals(alle[i], jetzt)) break; return i == alle.Count && richtung < SeitenHilfe.Stelle ? alle[0] : alle[Kreis(i, richtung, alle.Count)]; }
    private int Wurf(int zahl) => (int)W.RandInt(0, zahl - 1);
    private static JsonArray Liste(IEnumerable<JsonNode?> x) => new(x.ToArray());
    private static JsonArray Texteliste(IEnumerable<string> x) => new(x.Select(t => (JsonNode?)JsonValue.Create(t)).ToArray());

    private JsonObject Zeile(string id, string name, string wert, int moeglich = 2) => new() { ["id"] = id, ["name"] = T(name), ["wert"] = wert, ["frei"] = moeglich > 1 };
    /// <summary>Eine Zeile mit vielen Möglichkeiten: neben den Pfeilen klappt die ganze Liste auf, in derselben Reihenfolge.</summary>
    private JsonObject Zeile(string id, string name, string wert, IEnumerable<string> alle, int stelle)
    {
        var l = alle.ToArray(); var z = Zeile(id, name, wert, l.Length); if (l.Length > 2) { z["liste"] = Texteliste(l); z["stelle"] = stelle; } return z;
    }
    private static int Stelle<T>(IReadOnlyList<T> alle, T jetzt) { for (int i = 0; i < alle.Count; i++) if (EqualityComparer<T>.Default.Equals(alle[i], jetzt)) return i; return -1; }
    private JsonObject Monatszeile() => Zeile("monat", "seite.ziel_monat", Fmt.Monat(_z.Monat), Enumerable.Range(1, 12).Select(Fmt.Monat), _z.Monat - 1);
    private JsonObject Jahreszeile(int ab) => Zeile("jahr", "seite.ziel_jahr", _z.Jahr.ToString(), Enumerable.Range(ab, Weltjahr.Letztes - ab + 1).Select(j => j.ToString()), _z.Jahr - ab);
    private JsonObject Bergzeile(Reiseberg b, IReadOnlyList<Reiseberg> alle) => Zeile("berg", "seite.ziel_berg", Bergname(b), alle.Select(Bergname), Stelle(alle, b));
    private static JsonObject Paar(string name, string wert, string art = "") => new() { ["name"] = name, ["wert"] = wert, ["art"] = art };

    // ---- Leute ------------------------------------------------------------------------------------------------------------

    private Kletterer K(int nummer) => _kern.Kartei[nummer];
    /// <summary>Überall derselbe Weg für Namen: der Vorname, und wenn auf dieser Tour noch jemand so heißt, der ganze (FIX-14, Fund 50).</summary>
    private string Rufname(int nummer)
    {
        if (_kern.Kartei.Finde(nummer) is not { } k) return ""; IEnumerable<int> kreis = _t.Leute; if (_kern.Expedition is { } x) kreis = kreis.Concat(x.Leute.Select(l => l.Nummer)); if (_kern.Bergtour is { } t) kreis = kreis.Concat(t.Gruppen.SelectMany(g => g.Leute).Select(l => l.Nummer)).Concat(t.Verlauf.Teilnehmer.Select(l => l.Kletterer)); if (_kern.Abenteuer is { } a) kreis = kreis.Concat(a.Gruppen.SelectMany(g => g.Leute).Select(l => l.Nummer));
        foreach (int n in kreis) if (n != nummer && _kern.Kartei.Finde(n)?.Vorname == k.Vorname) return k.Name; return k.Vorname;
    }
    private DateOnly Anfang => Kw is { } kw ? kw.Heute : IstAbenteuer && Wahl.Ziel.Length > 0 ? Abenteuerbeginn : new DateOnly(_z.Jahr, _z.Monat, 1).AddDays(_z.Anweg);
    private DateOnly Heute => _t.Laeuft || _t.Bericht is not null ? Tourtag : Anfang;

    /// <summary>In den Daten heißen Städte deutsch. Bergregionen haben überall denselben Namen.</summary>
    private static readonly Dictionary<string, string> Staedte = new(StringComparer.Ordinal)
    {
        ["München"] = "seite.ort_muenchen", ["Köln"] = "seite.ort_koeln", ["Wien"] = "seite.ort_wien", ["Zürich"] = "seite.ort_zuerich", ["Genf"] = "seite.ort_genf", ["Mailand"] = "seite.ort_mailand", ["Turin"] = "seite.ort_turin",
        ["Bozen"] = "seite.ort_bozen", ["Krakau"] = "seite.ort_krakau", ["Warschau"] = "seite.ort_warschau", ["Prag"] = "seite.ort_prag", ["Brünn"] = "seite.ort_bruenn", ["Moskau"] = "seite.ort_moskau", ["Peking"] = "seite.ort_peking",
        ["Tiflis"] = "seite.ort_tiflis", ["Kapstadt"] = "seite.ort_kapstadt", ["Tokio"] = "seite.ort_tokio", ["Frunse"] = "seite.ort_frunse",
    };
    private string Ortsname(string ort) => Ortsname(_kern, ort);
    /// <summary>Ein Wohnort in der Sprache des Spielers.</summary>
    internal static string Ortsname(Spielkern kern, string ort) => Staedte.TryGetValue(ort, out var s) ? kern.Texte.Hole(s) : kern.Anlage.OrtsName(ort);

    private const int LetztesGeteiltesJahr = 1990;
    /// <summary>Zur DDR gehören Dresden und die Sächsische Schweiz (Konzept, Lohn und Leben).</summary>
    private string Landname(string land, string ort) => land != "GERMAN" || _z.Jahr > LetztesGeteiltesJahr ? T(Bezeichnungen.Laender[land]) : T(ort == "Dresden" || ort.Contains("SAXON_SWITZERLAND", StringComparison.Ordinal) ? "seite.land_ddr" : "seite.land_brd");

    private JsonObject Gesicht(Kletterer k, Koerper? koerper = null) => _kopf.Kopf(_kern.Bild(k, Heute.AddYears(-JahreFrueher), koerper is null ? null : new Befinden(_t.Laeuft ? Tagestufe(Heute.DayNumber - _t.Beginn.DayNumber) : 0, koerper.Energie >= 60 ? 100 : koerper.Energie >= 30 ? 45 : 15, (int)(koerper.Verfassung / 25) * 25, Koerperregeln.Schlimmste(koerper) >= Stufe.Schwer)), Zustandsbild.Farbe(koerper, koerper is not null && _kern.Verschollene.Verschwunden.Any(v => v.Nummer == k.Nummer)));
    private static readonly int[] Tagestufen = { 0, 2, 5, 10, 18, 30, 45, 60, 80 };
    /// <summary>Ein Gesicht ändert sich in Stufen. Sonst müsste das ganze Team jeden Tag neu gezeichnet werden, ohne dass man etwas davon sieht.</summary>
    private static int Tagestufe(int tage) => Tagestufen.Last(t => t <= Math.Max(0, tage));
    private JsonObject Gesicht(int nummer) => _kern.Kartei.Finde(nummer) is { } k ? Gesicht(k, _t.Laeuft || _t.Bericht is not null ? _kern.Koerper(nummer) : null) : new JsonObject();
    /// <summary>Ein Wert, wie er am Berg zählt. Senkt ihn das Alter, steht gleich der niedrigere da, bei Fels und Eis nur für steile Wände, und nur wenn er so etwas überhaupt klettert.</summary>
    private string Koennenswert(Faehigkeit f, int wert, int alter, IReadOnlyList<Dauerschaden> verschleiss)
    {
        bool steil = f is Faehigkeit.Fels or Faehigkeit.Eis; double noch = Math.Round(_kern.Koerperregeln.MitAlter(wert, f, alter, verschleiss), 1); if (noch >= wert) return wert.ToString(); string kleiner = Fmt.Zahl(noch, 1);
        return steil ? T("seite.talent_wert_steil", ("wert", wert), ("steil", kleiner)) : kleiner;
    }
    /// <summary>Knie und Rücken, leicht oder mittel, in einer Zeile.</summary>
    private string Verschleisstext(IReadOnlyList<Dauerschaden> l) => l.Count == 0 ? T("seite.talent_verschleiss_nichts") : string.Join(", ", l.Select(d => T("seite.verschleiss_" + d.Art.ToString().ToLowerInvariant() + (d.Stufe == Stufe.Leicht ? "_leicht" : "_mittel"))));
    private JsonArray Faehigkeitsliste(Kletterer k) => Liste(Enum.GetValues<Faehigkeit>().Select(f => new JsonObject { ["name"] = T(Bezeichnungen.Schluessel(f)), ["wert"] = Koennenswert(f, k[f], k.Alter(Heute), k.Verschleiss) }));

    // ---- Spielstand -------------------------------------------------------------------------------------------------------

    /// <summary>Erst wer wirklich eine Tour anfängt, bekommt Leute. Beim Start soll nichts gewürfelt werden.</summary>
    private void Sicher() { if (_z.Teams.Count == 0) NeueTour(); }

    public object Gewaehltes() => JsonSerializer.Serialize(_z);
    public void Zurueck(object vorher) { if (!_t.Laeuft && JsonSerializer.Deserialize<Zustand>((string)vorher) is { } z && z.Teams.SelectMany(t => t.Leute.Concat(t.Geparkt)).All(n => _kern.Kartei.Finde(n) is not null)) _z = z; }

    public JsonObject Stand() { MerkeEntwurf(); return new() { ["vorher"] = JsonSerializer.SerializeToNode(_z), ["tour"] = JsonSerializer.SerializeToNode(_t), ["karriere_endgueltig"] = KarriereEndgueltig }; }

    /// <summary>Kommt ganz zuletzt, Leute, Welt und Tour hat der Kern dann schon geladen.</summary>
    public void Uebernehme(JsonObject stand)
    {
        var (z, t, n) = (_z, _t, _neu);
        try
        {
            _z = stand["vorher"].Deserialize<Zustand>() ?? throw new FormatException("vorher"); _t = stand["tour"].Deserialize<Tourstand>() ?? new Tourstand(); _neu = null; Lehre?.Haenge(); KarriereEndgueltig = stand["karriere_endgueltig"]?.GetValue<bool>() ?? false; if (FuerKarriere) { if (_z.Neu is { } f) _neu = Entwurf(f); return; }
            if (_z.Teams.Count == 0 && !_t.Laeuft && _t.Bericht is null) return;           // gespeichert, bevor eine Tour angefangen war
            // Solange man die Figur einer Kindheit erst anlegt, ist noch niemand im Team (FIX-14, Punkt 70)
            if (_z.Kindheit.Length > 0 && Kind is null && _z.Neu is { } wird && _z.Teams.All(x => x.Leute.Count == 0)) { _kern.Ansicht.Vergiss(); _neu = Entwurf(wird); Heimat(); Aussehen(); Talent(); Charakter(); return; }
            if (_z.Teams.Count == 0 || _z.Teams[0].Leute.Count == 0 || _z.Teams.SelectMany(x => x.Leute).Any(i => _kern.Kartei.Finde(i) is null)) throw new FormatException("teams");
            if (_z.Gebiet.Length == 0 && InKindheit) { _kern.Ansicht.Vergiss(); if (_z.Neu is { } j) _neu = Entwurf(j); Kindheitsseite(); return; }
            if (!(InKarriere && IstAbenteuer)) _ = Berg; if (IstAbenteuer) { _ = Ziel1; StelleFrageWieder(); if (_t.Laeuft && _kern.Abenteuer is null) throw new FormatException("abenteuer"); } if (_z.Neu is { } e) _neu = Entwurf(e); _kern.Ansicht.Vergiss();
            ZeigeAlles();
        }
        catch { (_z, _t, _neu) = (z, t, n); throw; }
    }

    /// <summary>Rechnet alle Seiten einmal durch. Passt etwas im Spielstand nicht, fällt es hier beim Laden auf und nicht erst beim Klicken.</summary>
    private void ZeigeAlles()
    {
        if (!_z.Kindertour && !(InKarriere && IstAbenteuer)) { Ziel(); Team(); } Profil(); if (_neu is not null) { Heimat(); Aussehen(); Talent(); Charakter(); }
        if (_t.Bericht is not null) Bericht(); if (_t.Abenteuer is not null) { if (_t.Laeuft) Abenteuerseite(); return; } if (IstAbenteuer && !_t.Laeuft) Proviant(); if (!_t.Laeuft) return;
        Expedition(); Planung(); Packliste(); if (_t.Unterwegs) AmBerg();
    }

    public bool TourLaeuft => _t.Laeuft;
    public bool EndgueltigerTod => _z.EndgueltigerTod;

    /// <summary>Die Welt soll beim Ansehen nichts auswürfeln (§ 70). Ihre Startzahl wird deshalb vom Stand des Würfels abgelesen und bleibt dann.</summary>
    private long Saat() { long s = 17; foreach (uint x in W.Zustand.Z.Take(8)) s = (s * 31 + x) % int.MaxValue; return Math.Max(1, s); }

    /// <summary>Alles auf Anfang. Wer von der letzten Tour noch lebt, bleibt im Team, ausgeruht und gesund (Annahme, im Bericht S6).</summary>
    public void NeueTour()
    {
        if (!Bereit || InKarriere) return; if (Kind is not null) { _kern.Kindheit = null; _kern.Kartei.Leeren(); _z = new Zustand(); _t = new Tourstand(); } var alt = _z; bool gemacht = alt.ExpeditionGemacht || _t.Expedition && _t.Bericht is not null; bool danach = _t.Bericht is not null; var bleiben = danach ? _t.Leute.Where(n => _kern.Kartei.Finde(n) is not null && !_kern.Koerper(n).Tot).ToList() : new List<int>(); int ich = _t.Ich;
        int kind = alt.Kindkletterer; bool mitKind = kind != 0 && _kern.Kartei.Finde(kind) is not null && !_kern.Koerper(kind).Tot; if (!danach && mitKind) bleiben.Add(kind);
        _kern.RaeumeTourAb(); _kern.NeueWelt(bleiben); _t = new Tourstand(); _neu = null; if (alt.Abenteuer is { } da) da.Essen = da.Kamele = null;
        if (danach && bleiben.Contains(ich))
        {
            foreach (var k in _kern.Kartei.Alle.Where(k => !bleiben.Contains(k.Nummer)).ToArray()) _kern.Kartei.Entferne(k);
            bleiben.Remove(ich); bleiben.Insert(0, ich); _z = new Zustand { ExpeditionGemacht = gemacht, Bewaehrt = true, Kindkletterer = mitKind ? kind : 0, Art = alt.Art, Abenteuer = alt.Abenteuer, Gebiet = alt.Gebiet, Berg = alt.Berg, Route = alt.Route, Jahr = alt.Jahr, Monat = alt.Monat, Stil = alt.Stil, Frei = alt.Frei, AufZeit = alt.AufZeit, Hochtraeger = alt.Hochtraeger, Flaschen = alt.Flaschen, Flaschenpflicht = alt.Flaschenpflicht, Flaschenplan = alt.Flaschenplan, Losgehzeit = alt.Losgehzeit, EndgueltigerTod = alt.EndgueltigerTod, Weltsaat = Saat(), Bestzeiten = alt.Bestzeiten, Linien = new Linienvorrat { Gemerkt = alt.Linien.Gemerkt }, Teams = { new TeamStand { Leute = bleiben } }, Woher = alt.Woher.Where(x => bleiben.Contains(x.Key)).ToDictionary(x => x.Key, x => x.Value) };
            return;
        }
        if (mitKind) foreach (var k in _kern.Kartei.Alle.Where(k => k.Nummer != kind).ToArray()) _kern.Kartei.Entferne(k); else _kern.Kartei.Leeren();
        _z = new Zustand { ExpeditionGemacht = gemacht, Weltsaat = Saat(), Jahr = mitKind ? alt.Jahr : 1975, Kindkletterer = mitKind ? kind : 0, Monat = 6, EndgueltigerTod = danach ? alt.EndgueltigerTod : true, Bestzeiten = alt.Bestzeiten, Linien = new Linienvorrat { Gemerkt = alt.Linien.Gemerkt }, Teams = { new TeamStand() } };
        var g = _ziele!.Gebiete[0]; _z.Gebiet = g.Karte; NimmBerg(g.Berge[0]);
        if (mitKind) Nimm(_z.Teams[0], _kern.Kartei.Finde(kind)!, 0);
        for (int i = _z.Teams[0].Leute.Count; i < 2; i++) Dazu(_z.Teams[0], gewuerfelt: true);
    }

    public bool IchBinFrau => _t.Laeuft || _t.Bericht is not null ? _kern.Kartei.Finde(_t.Ich)?.Frau == true : _z.Teams.Count > 0 && _z.Teams[0].Leute.Count > 0 && _kern.Kartei.Finde(_z.Teams[0].Leute[0])?.Frau == true;
    public JsonObject EigenerKopf() => _t.Laeuft || _t.Bericht is not null ? Gesicht(_t.Ich) : _z.Teams.Count > 0 && _z.Teams[0].Leute.Count > 0 ? Gesicht(_z.Teams[0].Leute[0]) : new JsonObject();
}
