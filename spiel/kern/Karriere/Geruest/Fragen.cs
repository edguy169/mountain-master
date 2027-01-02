using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere;

/// <summary>Etwas, das der Spieler zuhause entscheiden muss.</summary>
/// <param name="Art">Das Thema und ein eigener Name, zum Beispiel planung/mitkommen. Danach richtet sich, wer die Antwort bekommt.</param>
/// <param name="Von">Wer fragt, 0 bei niemand Bestimmtem.</param>
/// <param name="Antworten">Die Möglichkeiten zum Anklicken.</param>
/// <param name="Vorschlag">Was die eigene Figur tun würde.</param>
/// <param name="OhneAntwort">Was gilt, wenn die Frist vorbeigeht.</param>
/// <param name="Bis">Der letzte Tag, an dem man antworten kann.</param>
/// <param name="Zahl">Eine eigene Zahl des Themas, zum Beispiel die Nummer der Fahrt.</param>
public sealed record Karrierefrage(long Nr, string Art, int Von, TextRef Text, IReadOnlyList<TextRef> Antworten, int Vorschlag, int OhneAntwort, DateOnly Bis, long Zahl, string Angabe);

/// <summary>Die offenen Fragen an den Spieler. Sie blockieren nichts: Man darf weiterspielen, bis die Frist da ist.</summary>
public sealed class Fragen
{
    private readonly Karrierewelt _k;
    private readonly SortedDictionary<long, Karrierefrage> _offen = new();
    private readonly Dictionary<string, Action<Karrierefrage, int>> _tun = new(StringComparer.Ordinal);
    private long _naechste = 1;
    internal const string LetzterTagArt = "geruest/letzter_tag", FristVorbeiArt = "geruest/frist_vorbei";

    internal Fragen(Karrierewelt k) => _k = k;

    public IReadOnlyCollection<Karrierefrage> Offen => _offen.Values;
    public Karrierefrage? Finde(long nr) => _offen.GetValueOrDefault(nr);

    /// <summary>Was mit der Antwort passiert. Gehört in <see cref="Thema.Verbinde()"/>.</summary>
    public void BeiAntwort(string art, Action<Karrierefrage, int> tun)
    {
        if (!_tun.TryAdd(art, tun)) throw new InvalidOperationException("Diese Frage gibt es schon: " + art);
    }

    /// <summary>Fragt den Spieler. Das Spiel hält noch heute an. Solange es keine Seite dafür gibt, gilt sofort der Vorschlag.</summary>
    /// <param name="grund">Eine Einladung hält nur an, wenn der Spieler das nicht abgeschaltet hat (P77). Am letzten Tag hält das Spiel immer an.</param>
    public Karrierefrage Stelle(string art, TextRef text, IReadOnlyList<TextRef> antworten, int vorschlag, int ohneAntwort, DateOnly bis, int von = 0, long zahl = 0, string angabe = "", Anhaltegrund grund = Anhaltegrund.Frage)
    {
        if (!_k.SpielerLebt) throw new InvalidOperationException("Es gibt keinen Spieler, den man fragen kann");
        if (!_tun.ContainsKey(art)) throw new ArgumentException("Niemand wartet auf diese Antwort: " + art);
        if (vorschlag < 0 || vorschlag >= antworten.Count || ohneAntwort < 0 || ohneAntwort >= antworten.Count) throw new ArgumentException("Diese Antwort gibt es nicht");
        if (bis < _k.Heute) throw new ArgumentException("Die Frist ist schon vorbei", nameof(bis));
        var f = new Karrierefrage(_naechste++, art, von, text, antworten, vorschlag, ohneAntwort, bis, zahl, angabe);
        _offen[f.Nr] = f;
        if (!_k.Seiten.FragtSpieler) { Beantworte(f.Nr, vorschlag); return f; }
        if (_k.SpielerHoertAuf) { Beantworte(f.Nr, ohneAntwort); return f; }       // wer aufgehört hat, wird nichts mehr gefragt (WM-NACHFIX 3, 5B N7)
        if (bis > _k.Heute) _k.Vormerkliste.Merke(bis, LetzterTagArt, 0, f.Nr);
        _k.Vormerkliste.Merke(bis.AddDays(1), FristVorbeiArt, 0, f.Nr);
        _k.HalteNur(bis == _k.Heute ? Anhaltegrund.Frage : grund, von, text);
        return f;
    }

    /// <summary>Die Antwort des Spielers. Gibt nein, wenn die Frage nicht mehr offen ist.</summary>
    public bool Beantworte(long nr, int wahl)
    {
        if (!_offen.TryGetValue(nr, out var f)) return false;
        if (wahl < 0 || wahl >= f.Antworten.Count) throw new ArgumentException("Diese Antwort gibt es nicht", nameof(wahl));
        _offen.Remove(nr);
        _k.Verteiler.Schritt(() => _tun[f.Art](f, wahl));
        return true;
    }

    /// <summary>Die Frage hat sich erledigt, etwa weil der andere sich verletzt hat. Niemand bekommt eine Antwort.</summary>
    public bool NimmZurueck(long nr) => _offen.Remove(nr);

    internal void LetzterTag(Vormerkung v) { if (_offen.TryGetValue(v.Zahl, out var f)) _k.Halte(Anhaltegrund.Frage, f.Von, f.Text); }
    internal void FristVorbei(Vormerkung v) { if (_offen.TryGetValue(v.Zahl, out var f)) Beantworte(f.Nr, f.OhneAntwort); }
    internal void SpielerIstTot() => _offen.Clear();

    /// <summary>Worum es bei einer Fahrt oder beim Klettern geht, nach der Art der Frage.</summary>
    private static bool UeberFahrten(string art) => art.StartsWith("planung/", StringComparison.Ordinal) || art.StartsWith("expeditionen/", StringComparison.Ordinal) && art is not ("expeditionen/strafe" or "expeditionen/einlagern")
        || art is "beziehungen/mitbringen" or "beziehungen/mitgenommen" or "beziehungen/wen_mitbringen" or "beziehungen/mitkommen" or "beziehungen/geld_berg" or "beziehungen/vorschlagen" or "geld/geld_fehlt" or "geld/versicherung" or "geld/verlag" or "leute/neue_route";
    /// <summary>Er ist tot oder klettert nicht mehr. Was er gefragt hat, hat sich erledigt (REDWM 35).</summary>
    internal void FragtNichtMehr(int wer, bool nurFahrten = false) { if (wer != 0 && wer != _k.Spieler) foreach (var f in _offen.Values.Where(f => f.Von == wer && (!nurFahrten || UeberFahrten(f.Art))).ToArray()) _offen.Remove(f.Nr); }
    /// <summary>Der Spieler hört auf. Alles, was noch zu Fahrten offen war, gilt als nicht beantwortet, so wie nach Ablauf der Frist (REDWM 34).</summary>
    internal void KlettertNichtMehr() { foreach (var f in _offen.Values.Where(f => UeberFahrten(f.Art)).ToArray()) Beantworte(f.Nr, f.OhneAntwort); _offen.Clear(); /* für ihn vergeht keine Zeit mehr, auch der Rest ist erledigt (WM-NACHFIX 3, 5B N7) */ }
    /// <summary>Dieselbe Frage, aber andere Folgen: Die Antworten werden ausgetauscht, Nummer und Frist bleiben.</summary>
    public void Aendere(long nr, IReadOnlyList<TextRef> antworten, int vorschlag) { if (_offen.TryGetValue(nr, out var f) && antworten.Count == f.Antworten.Count) _offen[nr] = f with { Antworten = antworten, Vorschlag = vorschlag }; }

    /// <summary>Eine geplante Fahrt ist weg, oder der Spieler fährt nicht mehr mit. Was dazu noch offen war, hat sich erledigt.</summary>
    internal void FahrtWeg(int nr) { foreach (var f in _offen.Values.Where(f => f.Zahl == nr && ZurFahrt.Contains(f.Art)).ToArray()) _offen.Remove(f.Nr); }
    private static readonly HashSet<string> ZurFahrt = new(StringComparer.Ordinal) { "expeditionen/staat", "expeditionen/antrag", "expeditionen/leer", "expeditionen/fehlt", "expeditionen/material", "expeditionen/art", "expeditionen/wen", "expeditionen/einladung", "expeditionen/gegenangebot", "expeditionen/anschreiben", "expeditionen/beben", "beziehungen/mitgenommen", "beziehungen/wen_mitbringen" };

    internal JsonObject Speichern() => new()
    {
        ["naechste"] = _naechste,
        ["offen"] = new JsonArray(_offen.Values.Select(f => (JsonNode?)new JsonObject
        {
            ["nr"] = f.Nr, ["art"] = f.Art, ["von"] = f.Von, ["text"] = Textstand.Schreibe(f.Text), ["antworten"] = new JsonArray(f.Antworten.Select(a => (JsonNode?)Textstand.Schreibe(a)).ToArray()),
            ["vorschlag"] = f.Vorschlag, ["ohne"] = f.OhneAntwort, ["bis"] = f.Bis.DayNumber, ["zahl"] = f.Zahl, ["angabe"] = f.Angabe,
        }).ToArray()),
    };

    internal void Laden(JsonObject o)
    {
        _naechste = o["naechste"]!.GetValue<long>();
        foreach (var n in o["offen"]!.AsArray())
        {
            string art = n!["art"]!.GetValue<string>();
            if (!_tun.ContainsKey(art)) continue;       // diese Frage stellt niemand mehr
            var f = new Karrierefrage(n["nr"]!.GetValue<long>(), art, n["von"]!.GetValue<int>(), Textstand.Lies(n["text"]!.AsArray()), n["antworten"]!.AsArray().Select(a => Textstand.Lies(a!.AsArray())).ToArray(),
                n["vorschlag"]!.GetValue<int>(), n["ohne"]!.GetValue<int>(), DateOnly.FromDayNumber(n["bis"]!.GetValue<int>()), n["zahl"]!.GetValue<long>(), n["angabe"]!.GetValue<string>());
            _offen[f.Nr] = f;
        }
    }
}
