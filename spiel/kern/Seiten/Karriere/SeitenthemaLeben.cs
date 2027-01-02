using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>Was im Leben wichtig war (P304, Geschichte im Profil). Die Zahlen stehen im Spielstand und ändern sich nie.</summary>
public enum Momentart : byte { Zusammen = 1, Hochzeit, Kind, Getrennt, Mentor, MentorVorbei, Schuetzling, Verletzt, Schaden, HerzOderSchlag, Ehrung, Halbrente, Aufgehoert, Comeback, Umzug, Beruf, Buch, Film, Tod, Traum }

/// <summary>Eine Zeile aus einem Leben. <paramref name="Wer"/> ist der andere, <paramref name="Was"/> eine Kennung, je nach Art ein Ort, ein Berg oder ein Beruf.</summary>
public sealed record Lebensereignis(DateOnly Tag, Momentart Art, int Wer = 0, int Zahl = 0, string Was = "");

// Der Lebenslauf für die Seite Climbers (WM-SEITEN Teil C). Das Tagebuch hält nur die letzten 80 Zeilen, hier steht, was fürs ganze Leben zählt.
// Vom Spieler alles, von anderen was öffentlich ist, und Privates nur, wenn er es damals als Freund mitbekam
public partial class Seitenthema
{
    private sealed class Lebenslauf
    {
        public readonly List<Lebensereignis> Liste = new();
        public JsonNode Schreibe() => new JsonArray(Liste.Select(e => (JsonNode?)new JsonArray(e.Tag.DayNumber, (int)e.Art, e.Wer, e.Zahl, e.Was)).ToArray());
        public static Lebenslauf Lies(JsonNode n) { var l = new Lebenslauf(); foreach (var e in n.AsArray()) l.Liste.Add(new(DateOnly.FromDayNumber(e![0]!.GetValue<int>()), (Momentart)e[1]!.GetValue<int>(), e[2]!.GetValue<int>(), e[3]!.GetValue<int>(), e[4]!.GetValue<string>())); return l; }
    }
    private Angaben<Lebenslauf> _leben = null!;
    /// <summary>Wer einmal der Spieler war. Von ihm bleibt alles stehen, auch wenn jemand anderes weiterspielt.</summary>
    private readonly SortedSet<int> _gespielt = new();

    /// <summary>Nach dem Tod oder dem Aufhören hat der Spieler Beenden gewählt. Danach spielt in dieser Welt niemand mehr weiter.</summary>
    public bool Beendet { get; private set; }
    /// <summary>Der Tod ist endgültig, und das Spiel speichert von selbst (P22). Gewählt auf der Seite New career.</summary>
    public bool Endgueltig { get; set; }
    private readonly List<(DateOnly? Tag, TextRef Text)> _nachspiel = new();
    /// <summary>„What happened after“: was die anderen nach seinem Tod am Berg erfuhren. Die Seite zeigt es erst, wenn der Spieler das Beenden gewählt hat (Anfrage 98).</summary>
    public IReadOnlyList<(DateOnly? Tag, TextRef Text)> Nachspiel => _nachspiel;
    internal void MerkeNachspiel(IEnumerable<(DateOnly?, TextRef)> l) { _nachspiel.Clear(); _nachspiel.AddRange(l); }
    public void Beende() { if (!K.SpielerLebt || K.Ruhm.Stand(K.Spieler) == Karrierestand.Rente) Beendet = true; }

    /// <summary>Die großen Momente im Leben, das Älteste zuerst.</summary>
    public IReadOnlyList<Lebensereignis> Leben(int wer) => _leben.Finde(wer)?.Liste ?? (IReadOnlyList<Lebensereignis>)Array.Empty<Lebensereignis>();
    public bool WarSpieler(int wer) => wer == K.Spieler || _gespielt.Contains(wer);

    // ---- Was man zuletzt von jemandem weiß, und die eigenen Berichte ------------------------------------------------------------------------------

    /// <summary>Erfährt man laufend, wie es ihm geht? Von Freunden, von Bekannten aus der eigenen Gegend und von allen, mit denen man gerade unterwegs ist.</summary>
    public bool ErfaehrtZustand(int wer) => K.SpielerLebt && K.Bestand.Lebt(wer) && (ErfaehrtPrivates(wer) || K.Beziehungen.Kennt(K.Spieler, wer) && K.Zeit.WohnenNah(K.Spieler, wer) || K.Fahrten.Laufende(K.Spieler) is { } f && f.Leute.Contains(wer));
    private readonly SortedDictionary<int, Zustandsfarbe> _gesehen = new();
    /// <summary>Der letzte bekannte Stand von jemandem, den man kennt und gerade aus den Augen verloren hat, nach der letzten gemeinsamen Tour oder dem Umzug (P176). Nichts, wenn man nie etwas erfahren hat.</summary>
    public Zustandsfarbe? ZuletztGesehen(int wer) => _gesehen.TryGetValue(wer, out var f) ? f : null;
    /// <summary>Die Farbe für heute. Ist jemand noch verletzt, ohne dass feststeht, was er hat, ist er nicht gesund.</summary>
    public static Zustandsfarbe FarbeHeute(Karrierewelt k, int wer) => !k.Bestand.Lebt(wer) ? Zustandsfarbe.Grau : Zustandsbild.Farbe(k.Leute.KoerperAmBerg(wer)) is var f && f == Zustandsfarbe.Gruen && k.Leute.KrankBis(wer) is not null ? Zustandsfarbe.Gelb : f;
    private void Sieh(int wer) { if (K.SpielerLebt && wer != K.Spieler && K.Bestand.Lebt(wer) && K.Beziehungen.Kennt(K.Spieler, wer)) { var f = FarbeHeute(K, wer); if (f == Zustandsfarbe.Gruen) _gesehen.Remove(wer); else _gesehen[wer] = f; } }

    /// <summary>Der Bericht einer eigenen Tour, so wie er am Ende dastand, dazu das Tagebuch Stunde für Stunde. Er bleibt für immer, in der Sprache, in der er geschrieben ist (Auftraggeber, 01.01.2027).</summary>
    public sealed record Tourbuch(int Wer, string Ziel, int Von, int Bis, string[][] Zeilen, (string Titel, string[][] Zeilen)[] Teile);
    private readonly List<Tourbuch> _berichte = new();
    public IReadOnlyList<Tourbuch> Berichte => _berichte;
    internal void HebeAuf(Tourbuch b) { _berichte.RemoveAll(x => x.Wer == b.Wer && x.Ziel == b.Ziel && x.Von == b.Von); _berichte.Add(b); }
    public Tourbuch? Bericht(int wer, string ziel, DateOnly tag) => _berichte.LastOrDefault(b => b.Wer == wer && b.Ziel == ziel && b.Von <= tag.DayNumber && tag.DayNumber <= b.Bis);

    /// <summary>Bis zu diesem Tag hat man die Antworten in der Post gelesen.</summary>
    internal int PostBis { get; set; }
    /// <summary>Liegt von ihm noch ein Brief ungelesen in der Post?</summary>
    public bool HatGeschrieben(int wer) => K.Fragen.Offen.Any(q => q.Von == wer && Briefe.Art(q).Length > 0 && !Gezeigt.Contains(q.Nr)) || K.Beziehungen.Tagebuch.Any(z => z.Wer == wer && z.Tag.DayNumber > PostBis && Briefe.IstAntwort(z.Text)) || Antworten.Any(z => z.Wer == wer && z.Tag.DayNumber > PostBis);

    private void VerbindeLeben()
    {
        Auf<FahrtVorbei>(m => { if (m.Fahrt.Leute.Contains(K.Spieler)) foreach (int w in m.Fahrt.Leute) Sieh(w); });
        Auf<Umgezogen>(m => { if (m.Wer != K.Spieler) Sieh(m.Wer); else foreach (int w in K.Beziehungen.Bekannte(K.Spieler)) Sieh(w); });
        _leben = NeueAngaben("leben", (Lebenslauf l) => l.Schreibe(), Lebenslauf.Lies);
        Auf<Zusammengekommen>(m => Beide(m.Wer, m.Partner, Momentart.Zusammen)); Auf<Geheiratet>(m => Beide(m.Wer, m.Partner, Momentart.Hochzeit)); Auf<Getrennt>(m => Beide(m.Wer, m.Partner, Momentart.Getrennt));
        Auf<KindGeboren>(m => Privat(m.Elternteil, new(K.Heute, Momentart.Kind, m.Anderer, m.Nummer)));
        Auf<MentorGefunden>(m => { Privat(m.Schueler, new(K.Heute, Momentart.Mentor, m.Mentor)); Privat(m.Mentor, new(K.Heute, Momentart.Schuetzling, m.Schueler)); }); Auf<MentorZuEnde>(m => Privat(m.Schueler, new(K.Heute, Momentart.MentorVorbei, m.Mentor)));
        Auf<Verletzt>(m => { if (m.Schwere >= 3) Privat(m.Wer, new(K.Heute, Momentart.Verletzt, 0, Math.Max(0, m.Bis.DayNumber - K.Heute.DayNumber))); }); Auf<SchadenGeblieben>(m => Privat(m.Wer, new(K.Heute, Momentart.Schaden, 0, (int)m.Art))); Auf<HerzOderSchlag>(m => Privat(m.Wer, new(K.Heute, Momentart.HerzOderSchlag, 0, (int)m.Art)));
        Auf<Umgezogen>(m => Privat(m.Wer, new(K.Heute, Momentart.Umzug, 0, 0, m.Nach))); Auf<BerufGewechselt>(m => Privat(m.Wer, new(K.Heute, Momentart.Beruf, 0, 0, m.Neu))); Auf<TraumErfuellt>(m => Privat(m.Wer, new(K.Heute, Momentart.Traum, 0, m.Traum.Nr, m.Traum.Berg)));
        // Öffentlich: steht in der Zeitung oder im Buchladen
        Auf<Geehrt>(m => Trage(m.Wer, new(K.Heute, Momentart.Ehrung, 0, 0, m.Ehrung))); Auf<BuchErschienen>(m => Trage(m.Wer, new(K.Heute, m.Kennung.StartsWith("film", StringComparison.Ordinal) ? Momentart.Film : Momentart.Buch)));
        Auf<KarriereGeaendert>(m => Trage(m.Wer, new(K.Heute, m.Neu switch { Karrierestand.Aktiv => Momentart.Comeback, Karrierestand.Halbrente => Momentart.Halbrente, _ => Momentart.Aufgehoert })));
        Auf<Gestorben>(m => Trage(m.Wer, new(K.Bestand[m.Wer].Todestag ?? K.Heute, Momentart.Tod, (int)m.Art, (int)m.Ursache, m.Ziel)));
    }

    private void Beide(int a, int b, Momentart art) { Privat(a, new(K.Heute, art, b)); if (b != 0) Privat(b, new(K.Heute, art, a)); }
    private void Privat(int wer, Lebensereignis e) { if (K.Spieler != 0 && (wer == K.Spieler || K.SpielerLebt && ErfaehrtPrivates(wer))) Trage(wer, e); }
    private void Trage(int wer, Lebensereignis e)
    {
        if (wer == 0 || K.Bestand.Finde(wer) is null) return; if (_leben.Finde(wer) is not { } l) _leben[wer] = l = new(); if (!l.Liste.Contains(e)) l.Liste.Add(e);      // bei zwei Kletterern melden es beide
    }

    /// <summary>Von Freunden, der Familie, Mentor und Schützling erfährt man, was in ihrem Leben geschieht (P304).</summary>
    public bool ErfaehrtPrivates(int wer) => K.Spieler != 0 && wer != K.Spieler && K.Bestand.Lebt(wer) && K.Beziehungen.WieStehen(K.Spieler, wer) is var w && (w.Stufe >= Freundschaft.Freund || w.Familie || w.Paar || w.Mentor || w.Schuetzling || w.FesterSeilpartner);

    protected override void SpielerWechselt(int alt, bool kannteWelt)
    {
        // Was der alte von seinen Freunden wusste, weiß der neue nicht
        _gespielt.Add(alt); Beendet = false; _gesehen.Clear(); PostBis = 0; _nachspiel.Clear(); foreach (var p in K.Bestand.Alle) if (!_gespielt.Contains(p.Nummer) && _leben.Finde(p.Nummer) is { } l && l.Liste.RemoveAll(e => e.Art is not (Momentart.Ehrung or Momentart.Halbrente or Momentart.Aufgehoert or Momentart.Comeback or Momentart.Buch or Momentart.Film or Momentart.Tod)) > 0 && l.Liste.Count == 0) _leben.Entferne(p.Nummer);
    }
    private static JsonArray Paare(string[][] l) => new(l.Select(z => (JsonNode?)new JsonArray(z.Select(x => (JsonNode?)x).ToArray())).ToArray());
    private static string[][] Paare(JsonNode? n) => n!.AsArray().Select(z => z!.AsArray().Select(x => x!.GetValue<string>()).ToArray()).ToArray();
    private void SchreibeLeben(JsonObject teil) { if (PostBis > 0) teil["post_bis"] = PostBis; if (_gesehen.Count > 0) teil["gesehen"] = new JsonArray(_gesehen.SelectMany(x => new JsonNode?[] { x.Key, (int)x.Value }).ToArray()); if (_berichte.Count > 0) teil["berichte"] = new JsonArray(_berichte.Select(b => (JsonNode?)new JsonObject { ["w"] = b.Wer, ["z"] = b.Ziel, ["v"] = b.Von, ["b"] = b.Bis, ["e"] = Paare(b.Zeilen), ["t"] = new JsonArray(b.Teile.Select(t => (JsonNode?)new JsonArray(t.Titel, Paare(t.Zeilen))).ToArray()) }).ToArray()); if (_gespielt.Count > 0) teil["gespielt"] = new JsonArray(_gespielt.Select(x => (JsonNode?)x).ToArray()); if (Beendet) teil["beendet"] = true; if (Endgueltig) teil["endgueltig"] = true; if (_nachspiel.Count > 0) teil["nachspiel"] = new JsonArray(_nachspiel.Select(z => (JsonNode?)new JsonArray(z.Tag?.DayNumber ?? 0, Textstand.Schreibe(z.Text))).ToArray()); }
    private void LiesLeben(JsonObject teil)
    {
        PostBis = teil["post_bis"]?.GetValue<int>() ?? 0; _gesehen.Clear(); if (teil["gesehen"] is JsonArray g) for (int i = 0; i < g.Count; i += 2) _gesehen[g[i]!.GetValue<int>()] = (Zustandsfarbe)g[i + 1]!.GetValue<int>();
        _berichte.Clear(); foreach (var n in teil["berichte"]?.AsArray() ?? new JsonArray()) _berichte.Add(new(n!["w"]!.GetValue<int>(), n["z"]!.GetValue<string>(), n["v"]!.GetValue<int>(), n["b"]!.GetValue<int>(), Paare(n["e"]), n["t"]!.AsArray().Select(t => (t![0]!.GetValue<string>(), Paare(t[1]))).ToArray()));
        foreach (var n in teil["gespielt"]?.AsArray() ?? new JsonArray()) _gespielt.Add(n!.GetValue<int>()); Beendet = teil["beendet"]?.GetValue<bool>() ?? false; Endgueltig = teil["endgueltig"]?.GetValue<bool>() ?? false; foreach (var n in teil["nachspiel"]?.AsArray() ?? new JsonArray()) _nachspiel.Add((n![0]!.GetValue<int>() is > 0 and var t ? DateOnly.FromDayNumber(t) : null, Textstand.Lies(n[1]!.AsArray()))); }
}
