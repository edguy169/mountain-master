using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Welt;
using MountainMaster.Kern.Wert;

namespace MountainMaster.Kern.Szenen;

// Der Bericht am Ende der Tour und nach dem Überspringen (P36, P325), und die fertigen Texte einer Szene.
public sealed partial class Szenenfolge
{
    /// <summary>Kopf einer Szene, etwa "Around 6 am, the Swallow's Nest".</summary>
    public string Kopf(Szene s) { string ort = Erzaehler.Ortsname(s.Ort); return _k.Texte.Hole("szene.kopf", ("uhr", Erzaehler.Uhr(s.Uhr)), ("ort", ort)); }
    /// <summary>Der Knopf unter einer Szene ohne Auswahl.</summary>
    public string Weiterknopf => _k.Texte.Hole("szene.weiter");
    public string Text(Satz s) => Erzaehler.Text(s);
    /// <summary>Was auf einem Knopf steht: was man tut und wie lange es etwa dauert.</summary>
    public string Text(Szenenwahl w) => w.Dauer is { } d ? _k.Texte.Hole("szene.knopf", ("was", Knopfname(w)), ("dauer", _k.Texte.Hole(d))) : Knopfname(w);
    /// <summary>Was man tut. Bei „mit den anderen“ steht dabei, was sie wollen.</summary>
    /// <remarks>Auf dem Abstieg steht dabei, dass es hinuntergeht. „Weitergehen“ klang dort wie hinauf (RED Prototyp 26).</remarks>
    public string Knopfname(Szenenwahl w) => w.Was == "entscheiden.was_weiter" && w.Eigentlich is null && _t.Gruppen.FirstOrDefault(g => g.Leute.Any(l => l.Nummer == Erzaehler.Spieler)) is { Abwaerts: true } ? _k.Texte.Hole("entscheiden.was_weiter_ab") : w.Eigentlich is { } tat ? _k.Texte.Hole("szene.wahl_tat", ("was", _k.Texte.Hole(w.Was)), ("tat", _k.Texte.Hole(tat))) : _k.Texte.Hole(w.Was);

    /// <summary>Die letzten Szenen von heute mit Uhrzeit, für die Spalte "Heute" (P325). Es ist je Szene der wichtigste Satz.</summary>
    public IReadOnlyList<(string Uhr, string Satz)> Heute(int wieviele = 3)
    {
        if (Tagebuch.Count == 0) return Array.Empty<(string, string)>(); var heute = Tagebuch[^1].Tag; return Tagebuch.Where(s => s.Tag == heute && !ReferenceEquals(s, Offen)).TakeLast(wieviele).Select(s => (Erzaehler.Uhr(s.Uhr), Text(Wichtigster(s)))).ToArray();
    }
    private Satz Wichtigster(Szene s) => s.Saetze.MinBy(x => x.Kennung.Length == 0 ? int.MaxValue : _r.Rang(x.Kennung))!;

    /// <summary>Eine Zeile im Tagebuch: Uhrzeit, Ort, was passiert ist, was man gewählt hat und was daraus geworden ist.</summary>
    public Tagebuchzeile Zeile(int nr)
    {
        var s = Tagebuch[nr]; var danach = nr + 1 < Tagebuch.Count ? Tagebuch[nr + 1] : null; var ergebnis = s.Gewaehlt is null || danach is null ? null : danach.Ergebnis.Concat(danach.Jetzt).FirstOrDefault();
        return new(s.Tag, Erzaehler.Uhr(s.Uhr), Erzaehler.Ortsname(s.Ort), Text(Wichtigster(s)), s.Gewaehlt is { } g ? Knopfname(s.Wahlen[g]) : null, ergebnis is null ? null : Text(ergebnis), s.Uebersprungen);
    }

    /// <summary>Wer unterwegs einem Stück ausweicht, geht trotzdem die Route. Ein anderer Weg ist es erst ab 30 % neuen Feldern (P136), wie bei neuen Linien.</summary>
    private bool BliebAuf(Bewegung.Weg? weg, string? route)
    {
        if (weg is null || route is null || _k.Gelaende?.Route(route) is not { } r) return false;
        var felder = weg.Stellen.SelectMany(s => s.Glieder).Select(x => x.Feld).Distinct().ToArray(); var dort = r.Felder.ToHashSet();
        return felder.Length > 0 && felder.Count(dort.Contains) >= (1 - _k.Linienplaner.Regeln.NeuAb) * felder.Length;
    }

    /// <summary>
    /// Der Bericht (P325): Ausgang, gegangene Linie, Dauer, Gipfel, Verletzungen und Tote, was neu ist, und bei übersprungenen Teilen, warum er so entschieden hat. Die Felder der Linie stehen im <see cref="Tourverlauf"/>.
    /// </summary>
    public IReadOnlyList<Berichtszeile> Bericht()
    {
        var z = new List<Berichtszeile>(); var v = _t.Verlauf; int ich = Erzaehler.Spieler; var f = new Formate(_k); var T = _k.Texte; void Neu(string art, string name, string wert, params (string, object)[] w) => z.Add(new(art, TextRef.Von(name), TextRef.Von(wert, w)));
        string Wer(int nr) => nr == ich ? T.Hole("szene.du") : Erzaehler.Name(nr); var g = _b.Gruppe; bool gipfel = v.Gipfel.Any(x => x.Leute.Contains(ich)), oben = gipfel || g?.ObenUm is not null, tot = v.Tote.Contains(ich) || Koerper(ich) is { Tot: true }, einerTot = v.Tote.Any() || v.Teilnehmer.Any(t => Koerper(t.Kletterer) is { Tot: true }), gerettet = v.Vorfaelle.Any(x => x.Kletterer == ich && x.Art == Vorfallart.Gerettet), verunglueckt = v.Vorfaelle.Any(x => x.Kletterer == ich && x.Art is >= Vorfallart.Mittel and <= Vorfallart.SehrSchwer);
        bool solo = g?.Lebende.Count() == 1; Neu("ausgang", "szene.bericht_ausgang", tot ? "szene.ausgang_tot" : v.Stuecke.Count == 0 && v.Vorfaelle.Count == 0 ? "szene.ausgang_nicht_los" : g?.Stand switch { Gruppenstand.BrauchtHilfe => T.Fuer("szene.ausgang_hilfe", solo), Gruppenstand.SitztFest => T.Fuer("szene.ausgang_fest", solo), Gruppenstand.Gerettet => gipfel ? "szene.ausgang_oben_gerettet" : "szene.ausgang_gerettet", Gruppenstand.AmZiel => "szene.ausgang_am_ziel", _ => oben && !gipfel ? einerTot ? "szene.ausgang_route_ohne" : "szene.ausgang_route" : oben ? einerTot ? "szene.ausgang_oben_ohne" : "szene.ausgang_oben" : einerTot ? "szene.ausgang_umgekehrt_ohne" : gerettet ? "szene.ausgang_gerettet" : verunglueckt ? "szene.ausgang_umgekehrt_verletzt" : "szene.ausgang_umgekehrt" });
        string linie = Erzaehler.Linientitel(g?.Auf.Route?.Id ?? (!oben || BliebAuf(g?.Auf, v.Ziellinie) ? v.Ziellinie ?? "" : "")); if (oben && g?.Ab.Route is { } a) Neu("linie", "szene.bericht_linie", "szene.linie_auf_ab", ("auf", linie), ("ab", Erzaehler.Linientitel(a.Id))); else Neu("linie", "szene.bericht_linie", "szene.linie_nur", ("auf", linie));
        var ende = tot ? v.Vorfaelle.Where(x => x.Art == Vorfallart.Tot && x.Kletterer == ich).Select(x => (x.Tag, x.Uhr)).DefaultIfEmpty(g is null ? v.Ende ?? (v.Beginn, v.BeginnUhr) : Vorausschau.Zeit(g.Jetzt)).First() : g is null ? v.Ende ?? (v.Beginn, v.BeginnUhr) : Vorausschau.Zeit(g.Jetzt);
        // Ist er selbst tot, steht von den anderen nur da, was bis dahin war. Den Rest erfährt niemand vor dem Tag, an dem es geschieht (WM-FUNDE, S F16)
        bool Schon(Leiten.Tourvorfall x) => !tot || x.Kletterer == ich || x.Tag < ende.Item1 || x.Tag == ende.Item1 && x.Uhr <= ende.Item2;
        // Gezählt wird ab dem Losgehen. Was sie vorher unten gewartet oder erkundet haben, steht für sich
        int stunden = v.Los is { } los ? Math.Max(0, (int)Math.Round(v.Seit(ende.Item1, ende.Item2) - v.Seit(los.Tag, los.Uhr))) : 0, tage = stunden / 24, rest = stunden % 24; string St(int n) => T.Hole(n == 1 ? "szene.stunde" : "szene.stunden", ("zahl", n)); string Ta(int n) => T.Hole(n == 1 ? "szene.tag" : "szene.tage", ("zahl", n));
        Neu("dauer", "szene.bericht_dauer", "szene.wert", ("wert", stunden == 0 ? T.Hole("szene.keine_stunde") : tage == 0 ? St(stunden) : rest == 0 ? Ta(tage) : T.Hole("szene.dauer_und", ("tage", Ta(tage)), ("stunden", St(rest)))));
        var (gewartet, erkundet) = v.Unten(ende.Item1); if (gewartet + erkundet > 0) Neu("unten", "szene.bericht_unten", "szene.wert", ("wert", string.Join(", ", new[] { gewartet > 0 ? T.Hole("szene.unten_gewartet", ("tage", Ta(gewartet))) : "", erkundet > 0 ? T.Hole("szene.unten_erkundet", ("tage", Ta(erkundet))) : "" }.Where(x => x.Length > 0))));
        foreach (var x in v.Gipfel.Where(x => x.Leute.Contains(ich))) Neu("gipfel", "szene.bericht_gipfel", "szene.gipfel_um", ("ort", Erzaehler.Ortsname(x.Ort)), ("tag", f.TagMonat(Formate.Gerundet(x.Tag, x.Uhr).Tag)), ("uhr", Erzaehler.Uhr(x.Uhr))); if (!gipfel && g?.ObenUm is { } um) Neu("gipfel", "szene.bericht_linie_oben", "szene.gipfel_um", ("ort", Erzaehler.Ortsname(OrtAn(g.Auf.Stellen[^1].FeldBis))), ("tag", f.TagMonat(Formate.Gerundet(DateOnly.FromDateTime(um), um.TimeOfDay.TotalHours).Tag)), ("uhr", Erzaehler.Uhr(um.TimeOfDay.TotalHours))); if (!oben) Neu("hoechster", "szene.bericht_hoechster", "szene.wert", ("wert", f.Meter(Hoechstes(ich))));
        var verletzt = new List<string>(); foreach (var t in v.Teilnehmer) if (Koerper(t.Kletterer) is { } k && (!tot || t.Kletterer == ich || v.Vorfaelle.Any(x => x.Kletterer == t.Kletterer && x.Art is >= Vorfallart.Mittel and <= Vorfallart.SehrSchwer && Schon(x)))) { var was = k.Leiden.Where(l => StehtImBericht(l.Art)).Select(l => T.Hole(Koerpertexte.Schluessel(l.Art))).Distinct().ToArray(); if (was.Length > 0) verletzt.Add(T.Hole("szene.wer_was", ("wer", Wer(t.Kletterer)), ("was", string.Join(", ", was)))); }
        Neu("verletzt", "szene.bericht_verletzt", verletzt.Count == 0 ? "szene.niemand" : "szene.wert", ("wert", string.Join("; ", verletzt)));
        // Was unterwegs geschah, je eine Zeile: Unfall, Rettung, Tod (FIX-14, Punkt 6). Lawinen stehen auf der Seite am Ende
        foreach (var x in v.Vorfaelle.Where(x => x.Art is >= Vorfallart.Mittel and <= Vorfallart.SehrSchwer && Schon(x))) Neu("unfall", "szene.bericht_unfall", "szene.wer_was", ("wer", Wer(x.Kletterer)), ("was", f.Unfallhergang(x)));
        foreach (var x in v.Vorfaelle.Where(x => x.Art == Vorfallart.Gerettet && Schon(x)).DistinctBy(x => x.Kletterer)) Neu("gerettet", "szene.bericht_gerettet", "szene.wer_was", ("wer", Wer(x.Kletterer)), ("was", f.TagMonat(Formate.Gerundet(x.Tag, x.Uhr).Tag)));
        if (v.Geholfen.Contains(ich)) Neu("geholfen", "szene.bericht_gerettet", "szene.anderen_geholfen");
        // Alle Toten in einer Zeile, sonst steht „Tote“ zweimal untereinander (FIX-14, Fund 47)
        var tote = v.Vorfaelle.Where(x => x.Art == Vorfallart.Tot && Schon(x)).Select(x => T.Hole("szene.wer_was", ("wer", Wer(x.Kletterer)), ("was", f.Todeshergang(x)))).Concat(v.Teilnehmer.Where(t => (!tot || t.Kletterer == ich) && !v.Tote.Contains(t.Kletterer) && Koerper(t.Kletterer) is { Tot: true }).Select(t => T.Hole("szene.wer_was", ("wer", Wer(t.Kletterer)), ("was", T.Hole(Koerpertexte.Schluessel(Koerper(t.Kletterer)!.Ursache)))))).ToArray();
        if (tote.Length > 0) Neu("tot", "szene.bericht_tot", "szene.wert", ("wert", string.Join("; ", tote)));
        _k.TrageAndereEin(v);
        if (!_k.Werte.Uebungstour && v.Stuecke.Count > 0 && _k.TourwertungFuer(n => _k.Kartei[n].Frau).Rechne(v).Von(ich) is { } w) z.AddRange(Tourbericht.Zeilen(w, _k.Wertregeln, _k.Gelaende is { } gw && Wandlinie.Ist(gw, v.Stuecke.SelectMany(s => s.Felder).ToArray())));
        foreach (var x in WichtigeGruende()) Neu("warum", "szene.bericht_warum", "szene.warum_satz", ("uhr", Erzaehler.Uhr(x.Uhr)), ("was", T.Hole(Entscheidungstexte.Schluessel(x.Was))), ("grund", T.Hole(x.Grund))); return z;
    }

    /// <summary>Was von den Leiden unter „Verletzungen und Erfrierungen“ steht, in jedem Bericht dasselbe. Auch bei den Toten, sonst stünde dort keine, obwohl einer verletzt war (FIX-14, Punkt 7).</summary>
    public static bool StehtImBericht(Zustandsart a) => Koerperregeln.IstVerletzung(a) || a is Zustandsart.ErfroreneFinger or Zustandsart.ErfroreneZehen or Zustandsart.Unterkuehlung or Zustandsart.Lungenoedem or Zustandsart.Hirnoedem or Zustandsart.Schneeblindheit;

    /// <summary>Der höchste Punkt zählt mit, wo sie rasteten, schliefen und starben, nicht nur die fertig gegangenen Stücke (FIX-13, Fund 98).</summary>
    private double Hoechstes(int wer)
    {
        var g = _k.Gelaende!; var v = _t.Verlauf; double h = Math.Max(v.HoechsterPunkt(wer) ?? 0, Genannt(v.Ausgangspunkt));      // auch der Ausgangspunkt zählt (WM-FUNDE, S F26)
        foreach (var r in v.Rasten) if (!r.AmAusgangspunkt && Array.IndexOf(r.Leute, wer) >= 0) h = Math.Max(h, Genannt(r.Feld)); foreach (var x in v.Vorfaelle) if (x.Kletterer == wer && x.Feld >= 0) h = Math.Max(h, Genannt(x.Feld));
        foreach (var s in Tagebuch) if (s.Feld >= 0 && !v.NachBebenHeim) h = Math.Max(h, Genannt(s.Feld)); return h;
    }
    /// <summary>Die Höhe, die der Spieler dort gelesen hat. Ein Platz mit Namen hat seine wirkliche, das Feld darunter liegt im Modell ein paar Meter anders (WM-NACHFIX, S F26).</summary>
    private double Genannt(int feld) { var g = _k.Gelaende!; double h = g.Hoehenangabe(feld); foreach (int i in g.OrteAmFeld(feld)) if (g.Orte[i] is { Art: "huette" or "lager", Z: > 0 and var z }) h = Math.Max(h, z); return h; }
    private int OrtAn(int feld) { var o = _k.Gelaende!.OrteAmFeld(feld); return o.Count > 0 ? o[0] : -1 - feld; }
    private Koerper? Koerper(int wer) { foreach (var g in _t.Gruppen) foreach (var l in g.Leute) if (l.Nummer == wer) return l.Koerper; return null; }

    /// <summary>Das Umkehren zuerst, dann der Reihe nach, was sich unterscheidet.</summary>
    private IEnumerable<Alleingang> WichtigeGruende() => Alleingaenge.Where(a => a.Grund != "szene.grund_kein_weg").GroupBy(a => (a.Was, a.Grund)).Select(x => x.First()).OrderBy(a => a.Was == Was.Umkehren ? 0 : a.Was == Was.Umweg ? 1 : 2).Take(_r.GruendeHoechstens).OrderBy(a => a.Tag).ThenBy(a => a.Uhr);

    /// <summary>Was seit der letzten Szene ohne den Spieler war, für "Frag mich, wenn es gefährlich wird".</summary>
    public IReadOnlyList<Szene> SeitDerLetzten() { int i = Tagebuch.Count - (Offen is null ? 1 : 2); var l = new List<Szene>(); for (; i >= 0 && Tagebuch[i].Uebersprungen; i--) l.Insert(0, Tagebuch[i]); return l; }
}

/// <summary>Eine Zeile im Tagebuch, fertig in der eingestellten Sprache.</summary>
/// <param name="Wahl">Was der Spieler gewählt hat, null wenn es nichts zu wählen gab oder der Kletterer allein entschied.</param>
/// <param name="Ergebnis">Was daraus geworden ist.</param>
public sealed record Tagebuchzeile(DateOnly Tag, string Uhr, string Ort, string Satz, string? Wahl, string? Ergebnis, bool Uebersprungen);
