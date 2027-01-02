using System.Text.Json;

namespace MountainMaster.Kern.Karriere.Leute;

// Die Szenen der Reihe nach (P188). Die Texte stehen in spiel/texte/karriere_leute, je Szene ein Satz für die Lage, einer je Antwort und einer je Folge.
public sealed partial class Kindheit
{
    /// <param name="Antworten">0 heißt, die Szene läuft von selbst.</param>
    /// <param name="Uebt">Was man bei jeder Antwort ein bisschen übt, null für nichts.</param>
    /// <param name="Gelernt">Was man danach einmal gemacht hat.</param>
    private sealed record Szene(string Kennung, int Alter, int Antworten = 0, int Vorschlag = 0, Faehigkeit?[]? Uebt = null, string[]? Gelernt = null);

    private static readonly Szene[] Szenen =
    {
        new("baum", 4),
        new("schule", 6),
        new("tour_7", 7, 3, 0, new Faehigkeit?[] { Faehigkeit.Risiko, Faehigkeit.Ausdauer, Faehigkeit.Orientierung }, new[] { "kraefte", "pause", "essen" }),
        new("wald", 8),
        new("tour_9", 9, 2, 0, new Faehigkeit?[] { Faehigkeit.Nerven, Faehigkeit.Risiko }, new[] { "anseilen", "sichern", "abseilen", "sturz" }),
        new("freund", 11, 2),
        new("tour_11", 11, 2, 0, new Faehigkeit?[] { Faehigkeit.Risiko, Faehigkeit.Ausdauer }, new[] { "frueh_los", "wetter", "umkehren" }),
        new("wand", 12, 2, 0, new Faehigkeit?[] { Faehigkeit.Fels, Faehigkeit.Kraft }, new[] { "standplatz", "steinschlag", "rueckzug", "frei_oder_haken" }),
        new("eis", 13, 3, 0, new Faehigkeit?[] { Faehigkeit.Orientierung, Faehigkeit.Risiko, Faehigkeit.Ausdauer }, new[] { "steigeisen", "gletscher", "spalte", "lawinenhang" }),
        new("wochenplan", 13, 3, 1),
        new("tour_14", 14, 3, 1, new Faehigkeit?[] { Faehigkeit.Orientierung, Faehigkeit.Fuehrung, Faehigkeit.Fels }, new[] { "route", "packliste", "vorstieg", "nacht", "nebel" }),
        new("band", 14, 2, 0, new Faehigkeit?[] { Faehigkeit.Orientierung, Faehigkeit.Risiko }, new[] { "route_aendern", "verletzten_versorgen" }),
        new("hoch", 15, 3, 0, new Faehigkeit?[] { Faehigkeit.Hoehe, Faehigkeit.Ausdauer, Faehigkeit.Risiko }, new[] { "langsam_hoch", "tief_schlafen", "trinken", "absteigen" }),
        new("beruf", 15, 3),
        new("wie_oft_15", 15, 3, 1), new("wie_schwer_15", 15, 3, 1), new("mit_wem_15", 15, 2),
        new("treffen_16", 16, 2),
        new("wie_oft_16", 16, 3, 1), new("wie_schwer_16", 16, 3, 1), new("mit_wem_16", 16, 2),
        new("treffen_17", 17, 2),
        new("gross", 17, 2, 0, new Faehigkeit?[] { Faehigkeit.Hoehe, Faehigkeit.Ausdauer }, new[] { "mehrere_tage", "gewoehnen_planen" }),
        new("wie_oft_17", 17, 3, 1), new("wie_schwer_17", 17, 3, 1), new("mit_wem_17", 17, 2),
        new("ende", 18),
    };

    private int _oft, _schwer; private string _folge = "";
    private static string Ohne(string kennung) => kennung.StartsWith("wie_", StringComparison.Ordinal) || kennung.StartsWith("mit_wem", StringComparison.Ordinal) || kennung.StartsWith("treffen", StringComparison.Ordinal) ? kennung[..^3] : kennung;

    /// <summary>Kommt diese Szene in dieser Geschichte vor?</summary>
    private bool Kommt(Szene s) => s.Kennung switch
    {
        "treffen_17" => !PruefungGeschafft,
        "gross" => PruefungGeschafft && _bestandenMit == 16,
        "mit_wem_15" or "mit_wem_16" or "mit_wem_17" => Freund != 0,
        _ => true,
    };
    private int _bestandenMit;

    /// <summary>Was gerade dran ist, null wenn die Kindheit vorbei ist. Fragen ändert nichts.</summary>
    public Kindheitsszene? Jetzt
    {
        get
        {
            if (Stand != Kindheitsstand.Laeuft) return null;
            var s = Szenen[_szene]; string k = Ohne(s.Kennung), ziel = Ziel(s);
            var werte = new List<(string, object)> { ("mentor", _kern.Kartei[Mentor].Vorname), ("freund", DerFreund?.Vorname ?? ""), ("zweiter", ZweiterMentor), ("ziel", ziel), ("ort", Ich.Heimat) };
            TextRef T(string schluessel) => TextRef.Von(schluessel, werte.Where(w => _kern.Texte.HoleIn(true, schluessel) is var satz && (satz.Contains("{" + w.Item1 + "}", StringComparison.Ordinal) || satz.Contains("{" + w.Item1 + "!", StringComparison.Ordinal))).ToArray());
            var text = new List<TextRef>();
            if (_folge.Length > 0) text.Add(T(_folge));
            foreach (string was in _was) text.Add(T("karriere_leute.jugend_" + was));
            bool gut = GutGenug(_koennen), antwortet = s.Antworten > 0 && (k != "treffen" || gut);
            string lage = "karriere_leute.szene_" + k + (k == "treffen" && !gut ? "_zu_schwach" : Region == "Kalifornien" && (k == "eis" || k == "tour_14") ? "_wand" : "");
            // Wer schon etwas Großes gemacht hat, überrascht ihn damit, und er sagt es (FIX-15, F08)
            if (k == "treffen" && Spektakulaer) text.Add(T("karriere_leute.treffen_staunt"));
            text.Add(T(lage));
            var antworten = antwortet ? Enumerable.Range(1, s.Antworten).Select(i => T("karriere_leute.antwort_" + k + "_" + i)).ToArray() : new[] { T("karriere_leute.weiter") };
            return new Kindheitsszene(s.Kennung, s.Alter, new DateOnly(Geboren.Year + s.Alter, s.Kennung is "hoch" ? 5 : s.Kennung is "ende" ? 1 : 7, 1), ziel, text, antworten, antwortet ? s.Vorschlag : 0) { Tour = Lehrplanname(s, antwortet) };
        }
    }

    /// <summary>Wohin es geht, in der gewählten Sprache, für jede Region fest (P188). Mit 9 ist es der nächste Klettergarten, mit 14 sucht man selbst aus.</summary>
    private string Ziel(Szene s)
    {
        string? alter = s.Kennung switch { "tour_7" => "7", "tour_9" => "9", "tour_11" => "11", "wand" => "12", "eis" => "13", "hoch" => "15", "treffen_16" or "treffen_17" => "16", "gross" => "17", "tour_14" => "14", _ => null };
        if (alter == "9") return _d.GetProperty("klettergaerten").TryGetProperty(Ich.Heimat, out var kg) ? kg.GetProperty("im_text")[_kern.Texte.Sprache == "de" ? 1 : 0].GetString()! : "";
        return alter is not null && _d.GetProperty("ziele").GetProperty(Region).TryGetProperty(alter, out var z) ? _e.GetProperty("ziele_im_text").GetProperty(z.GetString()!)[_kern.Texte.Sprache == "de" ? 1 : 0].GetString()! : "";
    }

    /// <summary>Beantwortet die Szene und geht zur nächsten. Bei Szenen ohne Frage ist die Antwort 0.</summary>
    public void Antworte(int wahl)
    {
        if (Jetzt is not { } jetzt) throw new InvalidOperationException("Die Kindheit ist vorbei");
        if (wahl < 0 || wahl >= jetzt.Antworten.Count) throw new ArgumentException("Diese Antwort gibt es nicht", nameof(wahl));
        var s = Szenen[_szene]; string k = Ohne(s.Kennung); bool fragt = jetzt.Antworten.Count > 1;
        _was.Clear(); _folge = fragt && _kern.Texte.Gibt("karriere_leute.folge_" + k + "_" + (wahl + 1)) ? "karriere_leute.folge_" + k + "_" + (wahl + 1) : "";
        if (s.Uebt is { } uebt && uebt[Math.Min(wahl, uebt.Length - 1)] is { } f) Uebe(f);
        if (_gegangen) _folge = ""; foreach (string g in s.Gelernt ?? Array.Empty<string>()) _gelernt.Add(g);
        switch (k)
        {
            case "tour_14" when Region == "Kalifornien": _gelernt.Add("saecke"); break;
            case "wochenplan":
                // Wer seine Tage selbst verteilt hat, behält sie, sie gelten schon für das kommende Jahr (FIX-15, F04)
                if (_training.Sum() == 0) { var (tage, _, _) = _jugend.Spalte(wahl == 0 ? "wenig" : wahl == 1 ? "normal" : "alles"); var t = _jugend.Aufgeteilt(tage); SetzeTraining(t[0], t[1], t[2], t[3]); }
                _gelernt.Add("wochenplan"); break;
            case "band": SeilGeschenkt = true; break;
            case "beruf": Beruf = wahl switch { 0 => "", 1 => "OFFICE_ADMIN", _ => "TRADESPERSON" }; break;
            case "wie_oft": _oft = wahl; break;
            case "wie_schwer": _schwer = wahl; if (Freund == 0) PlaneEigene(_oft, _schwer, true); break;
            case "mit_wem": PlaneEigene(_oft, _schwer, wahl == 1); break;
            case "treffen": if (_geprueft is null) Treffen(s.Alter, fragt, wahl == 0); else NachPruefung(s.Alter); break;
        }
        if (Stand == Kindheitsstand.Gestorben) return;
        // Wer die Tour mit 14 wirklich gegangen ist, hat das Band und die verletzte Hand schon erlebt
        if (_gegangen && k == "tour_14") { foreach (string g in Szenen[_szene + 1].Gelernt!) _gelernt.Add(g); SeilGeschenkt = true; _szene++; }
        do _szene++; while (_szene < Szenen.Length && !Kommt(Szenen[_szene]));
        if (k == "ende") { _szene = Szenen.Length - 1; Beende(); return; }
        while (Alter < Szenen[_szene].Alter) EinJahr();
    }

    /// <summary>Führt diese Antwort zu jedem freien Tag, dem Schwersten und allein? Dann warnt der Mentor vorher und fragt noch einmal (FIX-15, F05).</summary>
    public bool VorherWarnen(int wahl) => Jetzt is { } s && Ohne(s.Kennung) switch { "mit_wem" => wahl == 1 && _oft == 2 && _schwer == 2, "wie_schwer" => wahl == 2 && _oft == 2 && Freund == 0, _ => false };
    /// <summary>Nach der Warnung überlegt man neu, ab der Frage, wie oft.</summary>
    public void NochmalUeberlegen()
    {
        int i = _szene; while (i > 0 && Ohne(Szenen[i].Kennung) != "wie_oft") i--; if (Ohne(Szenen[i].Kennung) == "wie_oft" && Szenen[i].Alter == Alter) (_szene, _folge) = (i, "");
    }

    private void Uebe(Faehigkeit f)
    {
        var ich = Ich; double p = _e.GetProperty("kleine_punkte").GetDouble();
        _koennen[(int)f] = _r.Lerne(_koennen[(int)f], p, null, Hoechstwerte.Fuer(ich.Talent, ich.Schwerpunkt, f), ich.Talent, ich.Schwerpunkt, f);
    }

    private void Treffen(int alter, bool gutGenug, bool versucht)
    {
        PruefungGeschafft = gutGenug && Besteht(_koennen, versucht);
        // Der Freund ist dabei und wird für sich geprüft, mit denselben Regeln
        FreundGeschafft = Freund != 0 && Besteht(_freundKoennen, true);
        if (PruefungGeschafft) _bestandenMit = alter;
        _folge = PruefungGeschafft ? "karriere_leute.folge_treffen_geschafft" : gutGenug ? "karriere_leute.folge_treffen_nicht" : "";
        if (FreundGeschafft) _was.Add("freund_geschafft");
    }

    /// <summary>Man ist 18, es ist der 1. Januar 1963.</summary>
    private void Beende()
    {
        Ich.Koennen = Ganze(_koennen, Ich.Talent, Ich.Schwerpunkt);
        if (DerFreund is { } f) f.Koennen = Ganze(_freundKoennen, f.Talent, f.Schwerpunkt);
        Stand = Kindheitsstand.Fertig;
    }

    internal double Rest(int f, bool freund) { double v = (freund ? _freundKoennen : _koennen)[f]; return Math.Clamp(Math.Round(v - (int)(v + 1e-9), 5), 0, .99999); }
}
