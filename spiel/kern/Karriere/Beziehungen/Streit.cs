using System.Text.Json.Nodes;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Karriere.Beziehungen;

// Streit, Entschuldigung, gebrochenes Wort und Rivalen (P51, P119, P130), dazu das Tagebuch des Spielers
public sealed partial class Beziehungsthema
{
    private void VerbindeStreit()
    {
        Faellig("beziehungen/entschuldigung", v => WillSichEntschuldigen(v.Wer, (int)v.Zahl, v.Angabe));
        K.Fragen.BeiAntwort("beziehungen/entschuldigen", (f, wahl) => { if (wahl == 0 && !Entschuldige(K.Spieler, f.Von)) Schreibe(f.Von, TextRef.Von("karriere_beziehungen.nimmt_nicht_an", ("wer", Name(f.Von)))); });
        K.Fragen.BeiAntwort("beziehungen/annehmen", (f, wahl) => { if (wahl == 0) Versoehnen(f.Von, K.Spieler); });
        Auf<WortGebrochen>(m => HaeltWort(m.Wer, m.Gegen, false, m.FahrtNr, m.Mal));       // erst zugesagt, dann etwas Größeres vorgezogen (P84, P227)
        Auf<GegenRechteVeroeffentlicht>(m => HaeltWort(m.Wer, m.Leiter, false, m.FahrtNr));
        Auf<WarSchonJemandOben>(m =>
        {
            var sieger = m.Erste.Leute.Where(Lebt).ToArray();
            if (sieger.Length == 0) return;
            int gegen = sieger.Contains(m.Erste.Leiter) ? m.Erste.Leiter : sieger[0];
            foreach (int w in m.Fahrt.Leute) if (Lebt(w)) Verloren(w, gegen, m.Fahrt.Ziel);
            _streitAm.Remove(m.Fahrt.Ziel);
        });
        Auf<KonkurrenzAmBerg>(m => { if (!m.Zusammen) _streitAm.Add(m.A.Ziel); });
        Auf<RekordGeschafft>(m => VerlorenerRekord(m.Eintrag));
    }

    private string Name(int wer) => K.Bestand[wer].Name;

    // ---- Entschuldigen (P119) -----------------------------------------------------------------------------------------------------------------------------

    /// <summary>Gab es auf der Tour Streit, meldet sich der andere eine Woche nach der Heimkehr. Stolze tun das nur bei engen Freunden (P297).</summary>
    private void BereutStreit(int wer, int zu, double s) { if (s <= D.Entschuldigung.Streit && Lebt(wer) && Lebt(zu)) Merke(K.Heute.AddDays(D.Entschuldigung.Erste), "beziehungen/entschuldigung", zu, wer, "1"); }

    private const int Versuche = 3;
    private void WillSichEntschuldigen(int wer, int bei, string mal)
    {
        if (!Lebt(bei) || !Kennt(bei, wer) || Sympathie(bei, wer) >= D.Berg.Grundwert) return;
        int n = int.Parse(mal, System.Globalization.CultureInfo.InvariantCulture);
        if (IstSpieler(wer))
        {
            if (n > 1) return;      // danach entscheidet er selbst, wann er es noch einmal versucht
            Fragt("entschuldigen", TextRef.Von("karriere_beziehungen.frage_entschuldigen", ("wer", Name(bei))), new[] { TextRef.Von("karriere_beziehungen.antwort_entschuldigen"), TextRef.Von("karriere_beziehungen.antwort_lassen") },
                Beziehungsregeln.EntschuldigtSich(Wesen(wer), Sympathie(wer, bei)) ? 0 : 1, 1, K.Heute.AddDays(14), bei);
            return;
        }
        if (!Beziehungsregeln.EntschuldigtSich(Wesen(wer), Sympathie(wer, bei))) return;
        if (IstSpieler(bei))
        {
            Fragt("annehmen", TextRef.Von("karriere_beziehungen.frage_annehmen", ("wer", Name(wer))), new[] { TextRef.Von("karriere_beziehungen.antwort_schwamm_drueber"), TextRef.Von("karriere_beziehungen.antwort_nicht_annehmen") },
                Vertrauen(bei, wer) >= D.Entschuldigung.Ab ? 0 : 1, 1, K.Heute.AddDays(14), wer);
            return;
        }
        // ANNAHME: Nach drei Versuchen gibt er auf
        if (!Entschuldige(wer, bei) && n < Versuche) Merke(K.Heute.AddDays(D.Entschuldigung.WiederNach), "beziehungen/entschuldigung", wer, bei, (n + 1).ToString(System.Globalization.CultureInfo.InvariantCulture));
    }

    private readonly Dictionary<(int, int), int> _abgelehnt = new();
    public bool Entschuldige(int wer, int bei)
    {
        if (!Lebt(wer) || !Lebt(bei) || !Kennt(bei, wer) || _abgelehnt.TryGetValue((wer, bei), out int am) && Tag - am < D.Entschuldigung.WiederNach) return false;
        if (Vertrauen(bei, wer) < D.Entschuldigung.Ab) { if (IstSpieler(wer)) _abgelehnt[(wer, bei)] = Tag; return false; }
        Versoehnen(wer, bei);
        return true;
    }
    private void Versoehnen(int wer, int bei)
    {
        _abgelehnt.Remove((wer, bei));
        var (v, s, _) = D.Berg.Werte(Folgeart.StreitGeklaert);
        Wirkt(wer, bei, v, s); Wirkt(bei, wer, v, s);
        if (IstSpieler(wer) || IstSpieler(bei)) Schreibe(IstSpieler(wer) ? bei : wer, TextRef.Von("karriere_beziehungen.versoehnt", ("wer", Name(IstSpieler(wer) ? bei : wer))));
        Pruefe(wer, bei);
    }

    // ---- Wort halten oder brechen -----------------------------------------------------------------------------------------------------------------------------

    public void HaeltWort(int wer, int gegen, bool gehalten, int fahrtNr = 0, double mal = 1)
    {
        if (!Lebt(wer) || K.Bestand.Finde(gegen) is null || wer == gegen) return;
        if (gehalten) { if (Lebt(gegen)) Aendere(gegen, wer, D.WortGehalten.V * mal, D.WortGehalten.S * mal); return; }
        var (v, s, _) = D.Berg.Werte(Folgeart.AbspracheGebrochen);
        double m = mal * D.Berg.Mal(Folgeart.AbspracheGebrochen, Wesen(gegen));
        if (Lebt(gegen)) { Aendere(gegen, wer, v * m, s * m); if (IstSpieler(gegen)) Schreibe(wer, TextRef.Von("karriere_beziehungen.wort_gebrochen", ("wer", Name(wer)))); }
        var r = RufVon(wer); r.Bruch = Tag; r.Egoistisch.Add(Tag); Vergesse(r);
        Melde(new AbspracheGebrochen(wer, gegen, fahrtNr));
    }

    // ---- Rivalen (P130) ---------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>Wichtig ist sein Lebenstraum und das Erste auf seiner Liste, alles andere zählt weniger. ANNAHME</summary>
    private bool IstWichtig(int wer, string ziel) => K.Planung.Lebenstraum(wer)?.Berg == ziel || K.Planung.Ziele(wer) is { Count: > 0 } l && l[0].Berg == ziel;
    private bool WillEs(int wer, string ziel) => K.Planung.Lebenstraum(wer)?.Berg == ziel || K.Planung.Ziele(wer).Any(z => z.Berg == ziel);

    /// <summary>
    /// Jemand war als Erster oben oder hat eine Zeit unterboten. Wer das selbst wollte und ihn kennt, hat gegen ihn verloren. Einfach schneller zu sein ist in Ordnung (P51), deshalb mag er ihn nicht weniger.
    /// </summary>
    private void VerlorenerRekord(Chronikeintrag e)
    {
        if (e.Art is Chronikart.Juengster or Chronikart.Aeltester) return; var sieger = e.Wer.Where(Lebt).ToArray();
        foreach (int s in sieger)
        {
            if (_kennt.Finde(s) is not { } b) continue;
            foreach (int w in b.Leute.Select(k => k.Wer).ToArray())
            {
                if (e.Wer.Contains(w) || !Lebt(w) || e.Art == Chronikart.ErsteFrau && !Wer(w).Frau || e.Art == Chronikart.ErsterAusDemLand && Wer(w).Land != Wer(s).Land || !WillEs(w, e.Ziel)) continue;
                Verloren(w, s, e.Ziel);
            }
        }
    }

    /// <summary>Dieselbe Geschichte kann doppelt ankommen, vom Berg und aus der Chronik. Sie zählt nur einmal.</summary>
    private void Verloren(int wer, int gegen, string ziel) { if (_verlor.Finde(wer) is not { } da || !da.Liste.Any(x => x.Gegen == gegen && x.Am > Tag - 60)) VerliertGegen(wer, gegen, WieGewonnen(wer, gegen, ziel), IstWichtig(wer, ziel)); }

    public void VerliertGegen(int wer, int gegen, Verlorenart wie, bool wichtig = true) => Verliert(wer, gegen, wie, wichtig, false);
    /// <param name="gezaehlt">Was er danach vom anderen hält, hat der Berg schon eingetragen.</param>
    private void Verliert(int wer, int gegen, Verlorenart wie, bool wichtig, bool gezaehlt)
    {
        if (wer == gegen || !Lebt(wer) || !Lebt(gegen)) return;
        bool vorher = IstRivale(wer, gegen);
        Verlust(wer, gegen, (wie == Verlorenart.Fair ? D.Rivale.Fair : wie == Verlorenart.Umstritten ? D.Rivale.Umstritten : D.Rivale.Unfair) * (wichtig ? 1 : D.Rivale.Weniger));
        // Wer unfair gewonnen hat, den mag man danach auch weniger (P51)
        if (wie == Verlorenart.Unfair && !gezaehlt) { var (v, s, _) = D.Berg.Werte(Folgeart.EgoistischGehandelt); Aendere(wer, gegen, v, s); }
        if (vorher || !IstRivale(wer, gegen)) return;
        if (IstSpieler(wer) || IstSpieler(gegen)) Schreibe(IstSpieler(wer) ? gegen : wer, TextRef.Von(IstSpieler(wer) ? "karriere_beziehungen.dein_rivale" : "karriere_beziehungen.sieht_dich_als_rivalen", ("wer", Name(IstSpieler(wer) ? gegen : wer))));
        Melde(new RivaleGeworden(wer, gegen));
    }

    private void Verlust(int wer, int gegen, double punkte)
    {
        if (_verlor.Finde(wer) is not { } n) _verlor[wer] = n = new();
        double alt = 0; int i = n.Liste.FindIndex(x => x.Gegen == gegen);
        if (i >= 0) { alt = n.Liste[i].Am >= K.Heute.AddYears(-D.Rivale.Jahre).DayNumber ? n.Liste[i].Punkte : 0; n.Liste.RemoveAt(i); }
        else if (n.Liste.Count >= D.Rivale.Hoechstens) n.Liste.RemoveAt(0);
        n.Liste.Add((gegen, Math.Round(alt + punkte, 2), Tag));
    }

    private bool IstRivale(int wer, int gegen) => _verlor.Finde(wer) is { } n && n.Liste.Any(x => x.Gegen == gegen && Gilt(x));
    private bool Gilt((int Gegen, double Punkte, int Am) x) => x.Punkte >= D.Rivale.Ab && x.Am >= K.Heute.AddYears(-D.Rivale.Jahre).DayNumber && Lebt(x.Gegen);
    public IReadOnlyList<int> Rivalen(int wer) => _verlor.Finde(wer) is { } n ? n.Liste.Where(Gilt).Select(x => x.Gegen).Order().ToArray() : Array.Empty<int>();

    // ---- Das Tagebuch des Spielers ------------------------------------------------------------------------------------------------------------------------------------

    private const int Zeilen = 80;
    private readonly List<Tagebuchzeile> _tagebuch = new();
    public IReadOnlyList<Tagebuchzeile> Tagebuch => _tagebuch;
    private void Schreibe(int wer, TextRef text, DateOnly? am = null) { if (!K.SpielerLebt && (wer == 0 || wer != K.Spieler)) return;      // die letzte Zeile ist sein eigener Tod
         if (_tagebuch.Count >= Zeilen) _tagebuch.RemoveAt(0); _tagebuch.Add(new Tagebuchzeile(am is { } tag && tag < K.Heute ? tag : K.Heute, wer, MitNaehe(text, wer))); }

    private void SchreibeKennenlernen(int a, int b, Kennenlernort wo)
    {
        if (wo == Kennenlernort.VonFrueher || !IstSpieler(a) && !IstSpieler(b)) return;
        int w = IstSpieler(a) ? b : a;
        if (wo == Kennenlernort.Huette && _tagebuch.FindLastIndex(z => z.Tag == K.Heute && z.Text.Schluessel.StartsWith(InDerHuette, StringComparison.Ordinal)) is int i && i >= 0)
        {
            // Wer an einem Tag mehrere in Hütten kennenlernt, liest eine Zeile mit allen Namen (WM-NACHFIX 2)
            var z = _tagebuch[i]; var werte = new Dictionary<string, string>(z.Text.Werte) { ["wer"] = z.Text.Werte["wer"] + ", " + Name(w) }; werte.Remove("naehe");
            _tagebuch[i] = z with { Text = new TextRef(InDerHuette + "_mehrere", werte) }; return;
        }
        Schreibe(w, TextRef.Von("karriere_beziehungen.getroffen_" + wo.ToString().ToLowerInvariant(), ("wer", Name(w))));
    }
    private const string InDerHuette = "karriere_beziehungen.getroffen_huette";
    private void SchreibeStreit(int wer, int zu) { if (Liiert(wer, zu)) return; if (IstSpieler(zu)) Schreibe(wer, TextRef.Von("karriere_beziehungen.kann_dich_nicht_leiden", ("wer", Name(wer)))); else if (IstSpieler(wer)) Schreibe(zu, TextRef.Von("karriere_beziehungen.kannst_ihn_nicht_leiden", ("wer", Name(zu)))); }
    private void SchreibeFreundschaft(int a, int b, Freundschaft alt, Freundschaft neu)
    {
        if (!IstSpieler(a) && !IstSpieler(b) || neu > alt && Liiert(a, b)) return;      // wer zusammen oder verheiratet ist, dem sagt niemand, sie seien jetzt befreundet
        int w = IstSpieler(a) ? b : a;
        Schreibe(w, neu > alt ? TextRef.Von("karriere_beziehungen.wird_" + neu.ToString().ToLowerInvariant(), ("wer", Name(w))) : TextRef.Von(neu == Freundschaft.Bekannter ? "karriere_beziehungen.freundschaft_vorbei" : "karriere_beziehungen.freundschaft_kuehler", ("wer", Name(w))));
    }
    private void SchreibeGehoert(int wer, int ueber, bool gut) => Schreibe(ueber, TextRef.Von(gut ? "karriere_beziehungen.gehoert_gutes" : "karriere_beziehungen.gehoert_schlechtes", ("wer", Name(wer)), ("ueber", Name(ueber))));

    /// <summary>Der Spieler sieht nie Zahlen (P48): was der andere von ihm hält, ob man sich auf ihn verlässt, und was sie füreinander sind.</summary>
    public IReadOnlyList<TextRef> InWorten(int wer, int zu)
    {
        var l = new List<TextRef>(); string name = Name(zu);
        if (!Kennt(wer, zu)) { if (KenntRuf(wer, zu) && Ruf(zu) is var r && r != Partnerruf.Keiner) l.Add(TextRef.Von("karriere_beziehungen.ruf_" + r.ToString().ToLowerInvariant(), ("wer", name))); return l; }
        var w = WieStehen(wer, zu);
        if (w.Paar) l.Add(TextRef.Von("karriere_beziehungen.ist_paar"));
        if (w.Familie) l.Add(TextRef.Von("karriere_beziehungen.ist_familie"));
        l.Add(TextRef.Von("karriere_beziehungen.ist_" + w.Stufe.ToString().ToLowerInvariant()));
        if (w.FesterSeilpartner) l.Add(TextRef.Von("karriere_beziehungen.ist_seilpartner"));
        if (w.Teamkollege) l.Add(TextRef.Von("karriere_beziehungen.ist_teamkollege"));
        if (w.Rivale) l.Add(TextRef.Von("karriere_beziehungen.ist_rivale"));
        if (w.Mentor) l.Add(TextRef.Von("karriere_beziehungen.ist_mentor"));
        if (w.Schuetzling) l.Add(TextRef.Von("karriere_beziehungen.ist_schuetzling"));
        static string Stufe(double x) => x < 25 ? "0" : x < 42 ? "1" : x < 58 ? "2" : x < 75 ? "3" : "4";
        l.Add(TextRef.Von("karriere_beziehungen.mag_" + Stufe(Sympathie(zu, wer)), ("wer", name)));
        l.Add(TextRef.Von("karriere_beziehungen.traut_" + Stufe(Vertrauen(zu, wer)), ("wer", name)));
        if (KenntRuf(wer, zu) && Ruf(zu) is var ruf && ruf != Partnerruf.Keiner) l.Add(TextRef.Von("karriere_beziehungen.ruf_" + ruf.ToString().ToLowerInvariant(), ("wer", name)));
        return l;
    }

    private void SchreibeTagebuch(JsonObject teil)
    {
        if (_tagebuch.Count > 0) teil["tagebuch"] = new JsonArray(_tagebuch.Select(z => (JsonNode?)new JsonArray(z.Tag.DayNumber, z.Wer, Textstand.Schreibe(z.Text))).ToArray());
        if (_abgelehnt.Count > 0) teil["abgelehnt"] = new JsonArray(_abgelehnt.OrderBy(x => x.Key).SelectMany(x => new JsonNode?[] { x.Key.Item1, x.Key.Item2, x.Value }).ToArray());
    }
    /// <summary>Bis Januar 2027 stand bei einer verschobenen Fahrt nur das Jahr, ganz am Anfang nicht einmal das Ziel. Solche Zeilen behalten ihren alten Satz (WM-NACHFIX, 5I N14).</summary>
    private static TextRef Umgebaut(TextRef t) => t.Schluessel != "karriere_planung.verschoben" || t.Werte.ContainsKey("tag") ? t : t with { Schluessel = t.Werte.ContainsKey("ziel") ? "karriere_planung.verschoben_jahr" : "karriere_planung.verschoben_ohne" };
    private void LiesTagebuch(JsonObject teil)
    {
        foreach (var z in teil["tagebuch"]?.AsArray() ?? new JsonArray()) _tagebuch.Add(new Tagebuchzeile(DateOnly.FromDayNumber(z![0]!.GetValue<int>()), z[1]!.GetValue<int>(), Umgebaut(Textstand.Lies(z[2]!.AsArray()))));
        foreach (var x in (teil["abgelehnt"]?.AsArray() ?? new JsonArray()).Chunk(3)) _abgelehnt[(x[0]!.GetValue<int>(), x[1]!.GetValue<int>())] = x[2]!.GetValue<int>();
    }
}
