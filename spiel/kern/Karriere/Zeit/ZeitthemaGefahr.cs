using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Zeit;

// Unsichere Gegenden und Kriegsgebiete (P76, P131). Die Regeln gelten für den Spieler und alle anderen gleich
public sealed partial class Zeitthema
{
    /// <summary>Fahrten, die der Zwischenfall trifft, bevor sie klettern. Sie rechnet niemand fern, sie warten am Berg auf ihren Tag.</summary>
    private readonly SortedDictionary<int, Zwischenfallart> _trifft = new();
    /// <summary>Und an welchem Tag. Bis dahin klettern sie wie alle anderen, danach ist Schluss (FIX-9).</summary>
    private readonly SortedDictionary<int, DateOnly> _trifftAm = new();
    /// <summary>Entführte mit dem Tag, an dem sie freikommen.</summary>
    private readonly SortedDictionary<int, DateOnly> _entfuehrt = new();
    /// <summary>Bei einem Raub ist weg, was jeder dabeihatte. ANNAHME, höchstens so viel M je Person. Was an Ausrüstung fehlt, regelt das Thema Geld, wenn es <see cref="Zwischenfall"/> hört.</summary>
    private const int RaubHoechstens = 200;

    private void VerbindeGefahr()
    {
        Faellig("zeit/zwischenfall", v => { if (K.Fahrten.Finde((int)v.Zahl) is { Stand: Fahrtstand.AmBerg } f) Trifft(f, Enum.Parse<Zwischenfallart>(v.Angabe)); });
        Faellig("zeit/beben", v => { if (K.Fahrten.Finde((int)v.Zahl) is { Stand: Fahrtstand.AmBerg } f) { K.Expeditionen.BebenBeendet(f); BrichAb(f); } });
        Faellig("zeit/woche", v => { if (K.Fahrten.Finde((int)v.Zahl) is { Stand: Fahrtstand.AmBerg } f) WocheDesSpielers(f); });
        Faellig("zeit/gefangen", v => { if (K.Bestand.Lebt(v.Wer)) K.Leute.Stirbt(v.Wer, Todesart.Unfall); });
        Faellig("zeit/frei", v => { if (K.Fahrten.Finde((int)v.Zahl) is not { } f) return; _entfuehrt.Remove(f.Nr); Melde(new Freigekommen(f, f.Leute.Where(K.Bestand.Lebt).ToArray())); });
        Auf<AmBergAngekommen>(m => { if (Sicherheit(m.Fahrt.Ziel, K.Heute) == Unsicherheit.Schutzgeld) foreach (int w in m.Fahrt.Leute) if (K.Bestand.Lebt(w)) { bool gezahlt = K.Geld.Zahle(w, Z.Gefahren.Schutzgeld, Zahlgrund.Sonstiges); if (gezahlt && w == K.Spieler) K.Beziehungen.Notiere(0, TextRef.Von("karriere_planung.schutzgeld", ("ziel", K.Regeln.Berge[m.Fahrt.Ziel].Name), ("m", Z.Gefahren.Schutzgeld))); } if (SpieltSelbst(m.Fahrt) && K.Expeditionen.FliegtAuf(m.Fahrt) is { } auf) Merke(auf > K.Heute ? auf : K.Heute.AddDays(1), "zeit/zwischenfall", 0, m.Fahrt.Nr, Zwischenfallart.Festgehalten.ToString()); if (SpieltSelbst(m.Fahrt)) Merke(K.Heute.AddDays(1 + (int)Wuerfel.RandRange(7)), "zeit/woche", 0, m.Fahrt.Nr); });
    }

    public override Unsicherheit Sicherheit(string ziel, DateOnly tag) => Z.Sicherheit(ziel, tag);
    public int SchutzgeldDort(string ziel, DateOnly tag) => Sicherheit(ziel, tag) == Unsicherheit.Schutzgeld ? Z.Gefahren.Schutzgeld : 0;
    public override bool Entfuehrt(int fahrtNr) => _entfuehrt.ContainsKey(fahrtNr);

    private Zwischenfallart? Wurf(string ziel, DateOnly tag)
    {
        var u = Z.Sicherheit(ziel, tag); if (!Z.Gefahren.JeWoche.TryGetValue(u, out double p) || Wuerfel.Random() >= p) return null;
        double w = Wuerfel.Random(); var l = Z.Gefahren.Davon[u]; foreach (var (art, anteil) in l) if ((w -= anteil) < 0) return art; return l[^1].Art;
    }

    /// <summary>
    /// Würfelt bei der Ankunft jede Woche, die sie dort sein wollen. Ein Raub nimmt nur Geld, sie klettern weiter. Alles andere beendet die Reise an diesem Tag.
    /// Bis dahin klettern sie, und was sie geschafft haben, gilt. Wer vor diesem Tag schon wieder weg ist, hat Glück gehabt.
    /// </summary>
    /// <returns>Der Tag, an dem Schluss ist, null, wenn nichts die Reise beendet.</returns>
    private DateOnly? GehtSchief(Fahrt f)
    {
        // Ohne Genehmigung kommen vielleicht die Beamten (P282)
        if (K.Expeditionen.FliegtAuf(f) is { } auf) { if (auf > f.BergBis) auf = f.BergBis; Merke(auf, "zeit/zwischenfall", 0, f.Nr, Zwischenfallart.Festgehalten.ToString()); (_trifft[f.Nr], _trifftAm[f.Nr]) = (Zwischenfallart.Festgehalten, auf); return auf; }
        // Nach einem Erdbeben brechen viele ab (AUFTRAG_LAWINEN, Teil 2)
        if (K.Expeditionen.Bebenschluss(f) is { } beben && beben <= f.BergBis) { Merke(beben, "zeit/beben", 0, f.Nr); _trifftAm[f.Nr] = beben; return beben; }
        for (var woche = K.Heute; woche <= f.BergBis; woche = woche.AddDays(7))
        {
            if (!Z.Gefahren.JeWoche.ContainsKey(Z.Sicherheit(f.Ziel, woche))) continue; if (Wurf(f.Ziel, woche) is not { } art) continue;
            var tag = woche.AddDays((int)Wuerfel.RandRange(7)); if (tag > f.BergBis) continue; Merke(tag, "zeit/zwischenfall", 0, f.Nr, art.ToString()); if (art == Zwischenfallart.Raub) continue;
            (_trifft[f.Nr], _trifftAm[f.Nr]) = (art, tag); return tag;
        }
        return null;
    }

    public void BrichAb(Fahrt f) { if (f.Stand == Fahrtstand.AmBerg && !K.Seiten.BringtHeim(f) && !HoltSieWeg(f)) BeendeBerg(f, Bergergebnis.Umgekehrt); }
    private void WocheDesSpielers(Fahrt f) { Merke(K.Heute.AddDays(7), "zeit/woche", 0, f.Nr); if (!_entfuehrt.ContainsKey(f.Nr) && !_trifft.ContainsKey(f.Nr) && Wurf(f.Ziel, K.Heute) is { } art) Trifft(f, art); }

    private void Trifft(Fahrt f, Zwischenfallart art)
    {
        var tote = new List<int>();
        if (art == Zwischenfallart.Raub) foreach (int w in f.Leute) { if (K.Bestand.Lebt(w) && Math.Min(RaubHoechstens, K.Geld.Konto(w)) is > 0 and var m) K.Geld.Zahle(w, m, Zahlgrund.Sonstiges); }
        else if (art == Zwischenfallart.Ueberfall) foreach (int w in f.Leute) if (K.Bestand.Lebt(w) && Wuerfel.Random() < Z.Gefahren.UeberfallTot) { tote.Add(w); K.Leute.Stirbt(w, Todesart.Unfall, f.Ziel); }
        if (art == Zwischenfallart.Entfuehrt) Entfuehre(f);
        Melde(new Zwischenfall(f, art, tote)); if (art == Zwischenfallart.Raub) return;
        // Spielt der Spieler dort selbst, ruft die Seite Kern.KarriereVomBerg, sobald sie es ihm erzählt hat. Bis dahin steht hier, dass die Reise zu Ende ist
        if (SpieltSelbst(f)) { _trifft[f.Nr] = art; K.Halte(Anhaltegrund.UnfallBeiFreunden, K.Spieler); return; }
        if (!HoltSieWeg(f)) BeendeBerg(f, Bergergebnis.Umgekehrt);
    }

    /// <summary>Jede Woche ein Wurf: frei, tot oder noch eine Woche. Alles steht gleich fest, aber jeder erfährt es erst am richtigen Tag. Frei kommen sie zusammen, sterben kann jeder für sich.</summary>
    private void Entfuehre(Fahrt f)
    {
        int wochen = 0; var da = f.Leute.Where(K.Bestand.Lebt).ToList();
        while (da.Count > 0)
        {
            wochen++; if (Wuerfel.Random() < Z.Gefahren.Frei) break;
            foreach (int w in da.ToArray()) if (Wuerfel.Random() < Z.Gefahren.EntfuehrtTot / (1 - Z.Gefahren.Frei)) { da.Remove(w); Merke(K.Heute.AddDays(7 * wochen), "zeit/gefangen", w, f.Nr); }
        }
        var frei = K.Heute.AddDays(7 * wochen); _entfuehrt[f.Nr] = frei; Merke(frei, "zeit/frei", 0, f.Nr);
    }

    /// <summary>So viele Tage dauert die Heimreise länger, weil sie erst freikommen müssen.</summary>
    private int NochGefangen(Fahrt f) => _entfuehrt.TryGetValue(f.Nr, out var frei) ? Math.Max(0, frei.DayNumber - K.Heute.DayNumber) : 0;

    private void SchreibeGefahr(JsonObject teil)
    {
        if (_trifft.Count > 0) teil["trifft"] = new JsonArray(_trifft.Select(x => (JsonNode?)(_trifftAm.TryGetValue(x.Key, out var am) ? new JsonArray(x.Key, (int)x.Value, am.DayNumber) : new JsonArray(x.Key, (int)x.Value))).ToArray());
        if (_trifftAm.Keys.Any(n => !_trifft.ContainsKey(n))) teil["bebt"] = new JsonArray(_trifftAm.Where(x => !_trifft.ContainsKey(x.Key)).Select(x => (JsonNode?)new JsonArray(x.Key, x.Value.DayNumber)).ToArray());
        if (_entfuehrt.Count > 0) teil["entfuehrt"] = new JsonArray(_entfuehrt.Select(x => (JsonNode?)new JsonArray(x.Key, x.Value.DayNumber)).ToArray());
    }
    private void LiesGefahr(JsonObject teil)
    {
        _trifft.Clear(); _trifftAm.Clear(); foreach (var n in teil["trifft"]?.AsArray() ?? new JsonArray()) { int nr = n![0]!.GetValue<int>(); _trifft[nr] = (Zwischenfallart)n[1]!.GetValue<int>(); if (n.AsArray().Count > 2) _trifftAm[nr] = DateOnly.FromDayNumber(n[2]!.GetValue<int>()); }
        foreach (var n in teil["bebt"]?.AsArray() ?? new JsonArray()) _trifftAm[n![0]!.GetValue<int>()] = DateOnly.FromDayNumber(n[1]!.GetValue<int>());
        _entfuehrt.Clear(); foreach (var n in teil["entfuehrt"]?.AsArray() ?? new JsonArray()) _entfuehrt[n![0]!.GetValue<int>()] = DateOnly.FromDayNumber(n[1]!.GetValue<int>());
    }
}
