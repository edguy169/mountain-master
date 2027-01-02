using System.Diagnostics;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Seiten;

namespace MountainMaster.Tests;

/// <summary>
/// Spielt ganze Touren über die Brücke, so wie die Oberfläche es tut, mit zufälligen Entscheidungen (S6.4). Es schaut nur, was auf den Seiten steht, und klickt nur, was dort zu sehen ist.
/// Findet es keinen Knopf mehr, ist das eine Sackgasse. Zwischendurch wird gespeichert und in einem neuen Kern wieder geladen.
/// </summary>
public sealed class GanzeTour : IDisposable
{
    private readonly string _ordner; private readonly Random _r; private SeitenTests.Spieler _s; private readonly TextWriter? _aus;
    public string Seite { get; private set; } = Seitennamen.Start; public string? Drueber { get; private set; } public JsonObject Werte { get; private set; } = new();
    public int Klicks { get; private set; } public int Szenen { get; private set; } public int Geladen { get; private set; } public int Ruhetage { get; private set; }
    public double LaengsteSzene { get; private set; } public double LaengsterKlick { get; private set; } public string LaengsteWas { get; private set; } = ""; public string LaengsterWas { get; private set; } = "";
    public string Weg { get; private set; } = "";

    public GanzeTour(int nr, TextWriter? aus = null) { _ordner = SeitenTests.NeuerOrdner(); _r = new Random(nr); _s = new SeitenTests.Spieler(_ordner, 1000 + nr); _aus = aus; Hole(); }
    /// <summary>Nach jedem Klick, zum Mitlesen (TEXTE 3).</summary>
    internal Action? Nach { get; set; }
    public Spielkern Kern => _s.Kern; internal string Ordner => _ordner;

    /// <summary>Beim Vorspulen fragt das Spiel an jedem Tag mit eigenem Aufstieg. Prüfungen, denen das gleich ist, lassen die Figur ohne sich gehen.</summary>
    public bool FragtAmEigenenTag { get; set; }
    internal string Hier => Drueber ?? Seite;
    private void Hole() { Werte = _s.Werte(Hier); Pruefe(); }
    private void Pruefe()
    {
        string t = Werte.ToJsonString(); if (Halt is { } was && t.Contains(was, StringComparison.Ordinal)) { Kern.Speichere(); throw new Gefunden(); } foreach (string x in new[] { "seite.", "szene.", "berg.", "koerper.", "leiten.", "expedition.", "linie.", "NaN" }) Ist.Wahr(!t.Contains("\"" + x, StringComparison.Ordinal) && !t.Contains("[" + x, StringComparison.Ordinal), $"{Hier}: ein Text fehlt, {t[Math.Max(0, t.IndexOf(x, StringComparison.Ordinal) - 40)..][..Math.Min(120, t.Length - Math.Max(0, t.IndexOf(x, StringComparison.Ordinal) - 40))]}");
        Ist.Wahr(!System.Text.RegularExpressions.Regex.IsMatch(t, "\\{[a-z_]+\\}"), $"{Hier}: eine Lücke ist leer geblieben, " + System.Text.RegularExpressions.Regex.Match(t, ".{0,160}\\{[a-z_]+\\}.{0,80}").Value);
        Ist.Wahr(Hier is Seitennamen.Frage or Seitennamen.KarriereFrage || !t.Contains("\"gesicht\":{}", StringComparison.Ordinal), $"{Hier}: ein Gesicht fehlt " + string.Join(", ", (Kern.Expedition is null ? Enumerable.Empty<MountainMaster.Kern.Leiten.Expeditionsteilnehmer>() : Kern.Expedition.Leute).Where(l => Kern.Kartei.Finde(l.Nummer) is null).Select(l => $"{l.Nummer} {l.M.Wer.Name} HT {l.Hochtraeger} wo {l.Wo}")) + (t.IndexOf("\"gesicht\":{}", StringComparison.Ordinal) is var i0 and >= 0 ? t[Math.Max(0, i0 - 300)..Math.Min(t.Length, i0 + 200)] : ""));
        // Wer den Tag im Lager verbringt, liest nur, was dort geschah, nicht den Weg der anderen mit „du“
        if (_einTag >= 0 && Hier == Seitennamen.Expedition && Werte["heute"]!.GetValue<string>().Length > 0 && Kern is { Lagerszenen: { } l, Expedition: { } ex } && ex.Leute.First(m => m.Nummer == l.Erzaehler.Spieler) is { Heute: MountainMaster.Kern.Leiten.Tagwerk.Ruhen or MountainMaster.Kern.Leiten.Tagwerk.Frei } ich && l.Tagebuch[^1].Tag == ex.Heute.AddDays(-1))
        { Ruhetage++; foreach (var satz in l.Tagebuch[^1].Jetzt) Ist.Wahr(satz.Feld == ex.Lager[ich.Wo].Feld || satz.Feld == ex.Lager[_einTag].Feld || satz.Wer == ich.Nummer || satz.Wen == ich.Nummer || ex.Lager.Any(o => o.Feld == satz.Feld && !o.Steht), $"„{l.Erzaehler.Text(satz)}“ geschah woanders"); }
    }
    /// <summary>Schlägt eine Seite auf, ohne den Weg dorthin zu gehen.</summary>
    internal void Zeig(string seite) { Kern.Bruecke.Senden("start", "zeige", new JsonObject { ["seite"] = seite, ["ueber"] = false }); (Seite, Drueber) = (seite, null); Hole(); }
    public void Klick(string art, params (string, JsonNode)[] daten)
    {
        var d = new JsonObject(); foreach (var (k, v) in daten) d[k] = v; string von = Hier; Klicks++; Weg = Weg.Length > 4000 ? Weg[^3000..] : Weg; Weg += $" {von}/{art}{(d.Count > 0 ? d.ToJsonString() : "")}"; _einTag = art == "vorspulen" && d["wie"]!.GetValue<string>() == "tag" && Kern is { Lagerszenen: { } sz, Expedition: { } ex } ? ex.Leute.First(m => m.Nummer == sz.Erzaehler.Spieler).Wo : -1; var uhr = Stopwatch.StartNew(); var a = _s.Sende(von, art, d); double t = uhr.Elapsed.TotalSeconds;
        var zeige = _s.Antworten.Where(x => x["art"]!.GetValue<string>() == "zeige").Select(x => x["daten"]!.AsObject()).ToList(); foreach (var z in zeige) { if (z["ueber"]!.GetValue<bool>()) Drueber = z["seite"]!.GetValue<string>(); else { Seite = z["seite"]!.GetValue<string>(); Drueber = null; } }
        if (t > .7) _aus?.WriteLine($"    LANG {t:0.00} s {von}/{art}{d.ToJsonString()}"); bool szene = von is Seitennamen.AmBerg or Seitennamen.Frage || von == Seitennamen.Expedition || art is "los" or "laden"; if (szene) { if (t > LaengsteSzene) (LaengsteSzene, LaengsteWas) = (t, von + "/" + art + d.ToJsonString()); } else if (t > LaengsterKlick) (LaengsterKlick, LaengsterWas) = (t, von + "/" + art);
        if (zeige.Count > 0) Hole(); else if (a.Count > 0) { Werte = a; Pruefe(); }
        Nach?.Invoke();
        if (!FragtAmEigenenTag && Hier == Seitennamen.Frage && Kern.Werte.FrageNachEigenemTag) Klick("antwort", ("nr", 2));
    }

    /// <summary>Mitten im Spiel aufhören, in einem neuen Kern weitermachen. Es muss dasselbe dastehen.</summary>
    internal void Lade()
    {
        string vorher = Werte.ToJsonString(), seite = Hier, wurf = string.Join(",", Kern.Wuerfel.Zustand.Z.Take(3)) + Kern.Wuerfel.Zustand.Pos; bool selbst = Kern.SpeichertVonSelbst; if (selbst) Ist.Wahr(Kern.Beende(), "beendet"); else Ist.Wahr(Kern.Speichere(), "gespeichert"); _s.Dispose(); _s = new SeitenTests.Spieler(_ordner, 5); Drueber = null; Seite = Seitennamen.Start; Hole(); Klick("laden"); Geladen++; if (Kern.Werte.IstAbenteuer) Ist.Gleich(wurf, string.Join(",", Kern.Wuerfel.Zustand.Z.Take(3)) + Kern.Wuerfel.Zustand.Pos, "das Laden würfelt nicht");
        if (seite is Seitennamen.Route or Seitennamen.Linie) { Ist.Wahr(Hier == Kern.Werte.TourSeite || Hier == seite, $"vom Plan geht es nach dem Laden zur Tour oder wieder dorthin, von {seite} nach {Hier}, Tour {Kern.Werte.TourSeite}, {Werte.ToJsonString()[..Math.Min(500, Werte.ToJsonString().Length)]}, Weg {Weg[^Math.Min(400, Weg.Length)..]}"); return; }        // die 3D-Karte lädt erst, wenn man sie wieder aufmacht
        Ist.Gleich(seite, Hier, "Laden zeigt die Seite von eben" + (seite == Hier ? "" : ", " + string.Join(" ", _s.Antworten.Select(x => x.ToJsonString())))[..Math.Min(1500, seite == Hier ? 0 : ", ".Length + string.Join(" ", _s.Antworten.Select(x => x.ToJsonString())).Length)]); string nachher = Werte.ToJsonString(); if (vorher != nachher) { int i = 0; while (i < Math.Min(vorher.Length, nachher.Length) && vorher[i] == nachher[i]) i++; throw new PruefungFehlt($"nach dem Laden steht auf {seite} etwas anderes: {vorher[Math.Max(0, i - 80)..Math.Min(vorher.Length, i + 80)]} statt {nachher[Math.Max(0, i - 80)..Math.Min(nachher.Length, i + 80)]}"); }
    }

    private int _einTag = -1;                                               // wo die eigene Figur vor dem Tag war, der gerade vergangen ist, sonst -1
    private int Zufall(int n) => _r.Next(n);
    private JsonArray L(string n) => Werte[n]!.AsArray();

    /// <summary>Eine ganze Tour vom Start bis zum Bericht.</summary>
    public void Spiele(int? gebiet = null, string? karte = null)
    {
        Klick("neue_tour"); Ist.Gleich(Seitennamen.Ziel, Seite, "Single climb"); void Pfeil(string z, int n = 1) { for (int i = 0; i < n; i++) Klick("zeile_aendern", ("zeile", z), ("richtung", 1)); }
        if (Zufall(4) > 0) Klick("wuerfeln"); if (gebiet is { } g) while (Kern.Werte.Berg3D!.Gegend != Gebiete[g]) Pfeil("gebiet"); if (karte is not null) { Klick("gegend"); Klick("nehmen", ("gegend", karte), ("berg", "")); Ist.Gleich(karte, Kern.Werte.Berg3D!.Gegend, "die gewählte Gegend"); } if (Zufall(3) == 0) Pfeil("berg", Zufall(4)); if (Zufall(2) == 0) Pfeil("route", Zufall(6)); Pfeil("stil", Zufall(6)); if (Zufall(3) == 0) Pfeil("frei"); if (L("zeilen").Any(z => z!["id"]!.GetValue<string>() == "flaschen") && Zufall(2) == 0) Pfeil("flaschen"); if (Zufall(2) == 0) Pfeil("tod");
        Klick("weiter"); if (Zufall(3) > 0) Klick("team_wuerfeln"); else if (Zufall(2) == 0) Klick("aus_vorlage"); if (Zufall(3) == 0) { Klick("neu"); while (Seite != Seitennamen.Team) { if (Zufall(2) == 0) Klick("wuerfeln"); if (!Werte["kann_weiter"]!.GetValue<bool>()) Klick("wuerfeln"); Klick("weiter"); } }
        if (Zufall(4) == 0) { Klick("team_dazu"); Klick("team_wuerfeln"); if (Zufall(2) == 0) Klick("zeile_aendern", ("zeile", "route"), ("richtung", 1)); }
        Klick("weiter"); bool gleichHin = Seite == Seitennamen.Expedition && Kern.Werte.OhneRoute; if (!gleichHin) Ist.Gleich(Seitennamen.Packliste, Seite, "Packliste"); if (!gleichHin && Zufall(2) == 0) Klick("verschieben", ("von", 0), ("teil", 0), ("nach", L("spalten").Count - 1)); _aus?.WriteLine($"  {Kern.Werte.Ziel()["titel"]}, {Kern.Werte.Ziel()["zeit"]}, {string.Join(", ", Kern.Werte.Ziel()["zeilen"]!.AsArray().Skip(5).Select(z => z!["wert"]))}, {(gleichHin ? "ohne Route" : L("spalten").Count - 1)} Leute");
        if (!gleichHin) Klick("los"); if (Hier == Seitennamen.Frage) Klick("antwort", ("nr", 0)); if (karte is not null) Ist.Gleich(karte, Kern.Gelaende?.Ordner ?? "", "die Karte lädt");
        if (!BisZumBericht()) return;
        Ist.Wahr(L("zeilen").Count >= 4, "der Bericht ist leer"); _aus?.WriteLine("    " + string.Join("; ", L("zeilen").Select(z => $"{z!["name"]}: {z["wert"]}"))); if (Zufall(3) == 0) Lade(); if (Zufall(2) == 0) { Klick("nachlesen"); Klick("schliessen"); } Klick("neue_tour"); Ist.Gleich(Seitennamen.Ziel, Seite, "danach geht es von vorn los");
    }
    /// <summary>Von der ersten Seite am Berg bis zum Bericht, mit zufälligen Klicks. Nein, wenn die Tour vorher zu Ende ist.</summary>
    internal bool BisZumBericht()
    {
        int ruhig = 0; bool ende = Zufall(6) == 0;
        while (Hier != Seitennamen.Bericht)
        {
            Ist.Wahr(Klicks < 6000, "hört nicht auf"); if (Zufall(LadeJe) == 0) Lade();
            switch (Hier)
            {
                case Seitennamen.AmBerg: Szenen++; if (Werte["umplanen"]!.GetValue<bool>() && Zufall(40) == 0) { Klick("umplanen"); break; } if (Zufall(80) == 0) { Klick("spielweise", ("nr", Zufall(2))); break; } if (ende && Zufall(5) == 0) { Klick("spielweise", ("nr", 2)); break; } if (Zufall(40) == 0) { Blaettere(); break; }
                    var w = L("wahl").Where(x => x!["geht"]!.GetValue<bool>()).ToList(); Ist.Wahr(w.Count > 0, "Sackgasse am Berg, keine Wahl geht"); Klick("wahl", ("nr", (w.FirstOrDefault(x => x!["name"]!.GetValue<string>().StartsWith("Take half", StringComparison.Ordinal) && Zufall(4) > 0) ?? w[Zufall(w.Count)])!["nr"]!.DeepClone())); break;     // Last abnehmen ist selten, deshalb meistens ja
                case Seitennamen.Expedition:
                    var j = L("jetzt").SelectMany(x => Enumerable.Range(0, x!["knoepfe"]!.AsArray().Count).Select(k => (Nr: x["nr"]!.GetValue<int>(), k))).ToList(); int wurf = Zufall(20);
                    if (wurf < 10 && j.Count > 0) { var (nr, k) = j[ruhig++ > 4 ? 0 : Zufall(j.Count)]; Klick("jetzt", ("nr", nr), ("knopf", k)); } else if (wurf < 12 && L("gruppen").Count > 0) { Klick("aendern", ("gruppe", Zufall(L("gruppen").Count))); if (Drueber == Seitennamen.Morgen) TeileEin(); } else if (wurf == 12) Blaettere(); else if (Werte["kann_vorspulen"]!.GetValue<bool>()) Klick("vorspulen", ("wie", new[] { "tag", "woche", "ereignis", "ereignis" }[Zufall(4)])); else Klick("seite", ("id", Seitennamen.AmBerg)); break;
                case Seitennamen.Frage: Klick("antwort", ("nr", Zufall(Math.Max(1, L("antworten").Count)))); break;
                case Seitennamen.Morgen: TeileEin(); break;                    // nach einem Nein zur Nachfrage steht die Einteilung noch da
                case Seitennamen.Route or Seitennamen.Linie: AmPlan(); break;
                case Seitennamen.Packliste: Klick(Zufall(5) == 0 ? "zurueck" : "los"); break;     // unten für eine andere Linie gepackt
                case Seitennamen.Team when !Kern.Werte.TourLaeuft: return false;      // zurück zum Team, um neu zu planen
                case Seitennamen.Team: Klick("weiter"); break;                 // am Ausgangspunkt das Team für das nächste Ziel ändern
                case Seitennamen.Planung: Klick("seite", ("id", Seitennamen.Expedition)); break;      // ein Knopf im Lager führt zum Plan
                case Seitennamen.Ziel: return false;                              // abgesagt, bevor es losging
                case MountainMaster.Kern.Seiten.Karriere.Karriereseitennamen.Frage: Klick("antwort", ("nr", L("antworten").Count - 1)); if (Hier == MountainMaster.Kern.Seiten.Karriere.Karriereseitennamen.Frage && L("antworten").Count == 0) Klick("schliessen"); break;      // in der Karriere kommt Post ins Lager
                case var s when s.StartsWith("karriere_", StringComparison.Ordinal): return false;
                default: throw new PruefungFehlt("Unerwartete Seite " + Hier);
            }
        }
        return true;
    }
    /// <summary>Eine Karriere, die schon läuft, in derselben Art zu klicken. Sie beginnt auf Home.</summary>
    internal GanzeTour(int nr, Action<Spielkern> beginne, TextWriter? aus = null) { _ordner = SeitenTests.NeuerOrdner(); _r = new Random(nr); _s = new SeitenTests.Spieler(_ordner, 1000 + nr); _aus = aus; beginne(Kern); Seite = MountainMaster.Kern.Seiten.Karriere.Karriereseitennamen.Zuhause; Hole(); }

    /// <summary>Ein ganzes Abenteuer ohne Klettern (S8.2). Jedes zweite wird mittendrin zugemacht und neu geladen, am liebsten, wenn gerade eine Frage offen ist.</summary>
    /// <param name="ziel">Kennung, ohne Angabe wird gewürfelt.</param>
    /// <param name="bisZumEnde">Gibt nie von selbst auf, damit jedes Abenteuer einmal ganz drankommt.</param>
    public string SpieleAbenteuer(string? ziel, bool bisZumEnde, bool laden)
    {
        void Pfeil(string z) => Klick("zeile_aendern", ("zeile", z), ("richtung", Zufall(2) * 2 - 1)); Klick("neue_tour"); Pfeil("art"); if (ziel is null) Klick("wuerfeln"); else { Klick("gegend"); Klick("nehmen", ("gegend", ziel), ("berg", "")); } if (!bisZumEnde) foreach (string z in new[] { "monat", "jahr", "tod" }) if (Zufall(3) == 0) Pfeil(z);
        string titel = Werte["titel"]!.GetValue<string>() + ", " + Werte["zeit"]!.GetValue<string>(); Klick("weiter"); Klick("team_wuerfeln"); if (Zufall(4) == 0 && !bisZumEnde) Klick("aus_vorlage"); if (Zufall(5) == 0) Lade(); Klick("weiter"); Ist.Gleich(Seitennamen.Proviant, Seite, "Vorräte");
        if (!bisZumEnde) { foreach (var z in L("zeilen").ToArray()) if (Zufall(3) == 0) Pfeil(z!["id"]!.GetValue<string>()); foreach (var o in L("nachschub").ToArray()) if (Zufall(3) == 0) Klick("nachschub", ("nr", o!["nr"]!.DeepClone())); if (Zufall(4) == 0) Klick("neu_packen"); if (Zufall(6) == 0) { Klick("zurueck"); Klick("weiter"); } }
        if (Zufall(4) == 0) Lade(); Klick("los"); Ist.Gleich(Seitennamen.Abenteuer, Seite, "unterwegs"); int ladeBei = laden ? Zufall(25) : int.MaxValue, vorher = Geladen;
        while (Hier != Seitennamen.Bericht)
        {
            Ist.Wahr(Klicks < 8000, "hört nicht auf"); if (Hier == Seitennamen.Frage) { if (Zufall(3) == 0) Lade(); Klick("antwort", ("nr", Zufall(2))); continue; } Ist.Gleich(Seitennamen.Abenteuer, Hier, "unerwartete Seite"); Szenen++; var wahl = L("wahl"); bool ende = Werte["ende"]!.GetValue<bool>();
            if (Szenen >= ladeBei && (wahl.Count > 0 || Szenen >= ladeBei + 15 || ende)) { Lade(); ladeBei = Szenen + 40 + Zufall(80); continue; }
            Ist.Wahr(wahl.Count > 0 || Werte["kann_weiter"]!.GetValue<bool>() || ende, "Sackgasse, nichts zu drücken"); Ist.Wahr(L("text").Count + L("zitate").Count > 0 || wahl.Count > 0, "die Szene ist leer"); if (ende && vorher == Geladen && laden) Lade();
            if (wahl.Count > 0) { var geht = wahl.Where(w => !bisZumEnde || w!["art"]!.GetValue<string>().Length == 0).ToList(); if (geht.Count == 0) geht = wahl.ToList(); Klick("wahl", ("nr", (bisZumEnde ? geht[0] : geht[Zufall(geht.Count)])!["nr"]!.DeepClone())); continue; }
            int wurf = Zufall(bisZumEnde ? 20 : 60); if (ende || wurf < 14) Klick("weiter", ("wie", "ereignis")); else if (wurf < 17) Klick("weiter", ("wie", "tag")); else if (wurf == 17) { Klick("karte", ("nah", Zufall(2) == 0)); Bild(); } else if (wurf == 18) { Klick("ganze_tour"); Klick("schliessen"); Klick("ich"); Klick("schliessen"); } else if (wurf == 19) Pfeil(L("zeilen")[Zufall(L("zeilen").Count)]!["id"]!.GetValue<string>()); else if (wurf < 24 && L("sonst") is { Count: > 0 } so) Klick("sonst", ("id", so[Zufall(so.Count)]!["id"]!.DeepClone())); else Klick("weiter", ("wie", "ereignis"));
        }
        Ist.Wahr(L("zeilen").Count >= 4, "der Bericht ist leer"); if (Zufall(3) == 0) Lade(); string aus = string.Join("; ", L("zeilen").Select(z => $"{z!["name"]}: {z["wert"]}")); Klick("nachlesen"); Klick("schliessen"); Klick("neue_tour"); Ist.Gleich(Seitennamen.Ziel, Seite, "danach geht es von vorn los"); return titel + " | " + aus;
    }
    /// <summary>Zu jeder Karte gibt es ein Bild.</summary>
    private void Bild() => Ist.Wahr(Kern.Werte.Reliefdaten(Werte["relief"]!["bild"]!.GetValue<string>()).Bild.StartsWith("data:image/png;base64,iVBOR", StringComparison.Ordinal), "das Bild der Karte fehlt");

    /// <summary>Für die Konsole: zuerst jedes Abenteuer einmal ganz, danach zufällige.</summary>
    public static int Abenteuer(int ab, int zahl, string? nur, TextWriter aus)
    {
        string[] ziele; using (var s = new SeitenTests.Spieler()) ziele = s.Kern.Abenteuerliste.Select(x => x.Ziel).Where(x => nur is null || x.Contains(nur, StringComparison.OrdinalIgnoreCase)).ToArray(); int rot = 0, geladen = 0; double lang = 0, klick = 0; string lw = "", kw = "";
        for (int i = ab; i < ab + zahl; i++)
        {
            var uhr = Stopwatch.StartNew(); GanzeTour? t = null; bool fest = i < ziele.Length || nur is not null;
            try { t = new GanzeTour(i); string was = t.SpieleAbenteuer(fest ? ziele[i % ziele.Length] : null, i < ziele.Length, i % 2 == 1); aus.WriteLine($"ok {i} {was} | {t.Klicks} Klicks, {t.Geladen} mal geladen, {uhr.Elapsed.TotalSeconds:0.0} s"); }
            catch (Exception e) { rot++; aus.WriteLine($"ROT {i} {(fest ? ziele[i % ziele.Length] : "")}: {(e is PruefungFehlt ? e.Message[..Math.Min(1800, e.Message.Length)] : e.ToString())}\n     Weg:{(t?.Weg is { } w ? w[Math.Max(0, w.Length - 700)..] : "")}"); }
            if (t is not null) { geladen += t.Geladen; if (t.LaengsteSzene > lang) (lang, lw) = (t.LaengsteSzene, $"{i} {t.LaengsteWas}"); if (t.LaengsterKlick > klick) (klick, kw) = (t.LaengsterKlick, $"{i} {t.LaengsterWas}"); t.Dispose(); } aus.Flush();
        }
        aus.WriteLine($"{zahl} Abenteuer, {rot} rot, {geladen} mal geladen, längster Schritt {lang:0.00} s ({lw}), längster Klick sonst {klick:0.00} s ({kw})"); return rot;
    }
    /// <summary>Die Seiten Route und Linie (FIX-12): eine bekannte Route nehmen, eine vorschlagen lassen oder selbst ziehen. Meistens wird sie geplant, manchmal geht es zurück.</summary>
    private void AmPlan()
    {
        if (Werte["laedt"]!.GetValue<bool>()) Berg("offen", ("ordner", ""), ("stand", "")); Ist.Wahr(!Werte["laedt"]!.GetValue<bool>() && !Werte["kaputt"]!.GetValue<bool>(), "die Karte ist offen");
        if (Hier == Seitennamen.Route)
        {
            Routenseiten++; int wurf = Zufall(10); var gemerkt = L("gemerkt");
            if (wurf == 0) Klick("zurueck"); else if (wurf < 4) Klick("vorschlagen"); else if (wurf < 6) Klick("zeichnen"); else if (wurf == 6 && gemerkt.Count > 0) Klick("weiter", ("nr", gemerkt[Zufall(gemerkt.Count)]!["nr"]!.DeepClone()));
            else if (Werte["planen"]!.GetValue<string>().Length > 0 && Zufall(3) > 0) Klick("planen"); else if (L("routen") is { Count: > 0 } r) Klick("waehlen", ("id", r[Zufall(r.Count)]!["id"]!.DeepClone())); else Klick("vorschlagen");
            return;
        }
        Linienseiten++; for (int i = 0; i < 12 && Hier == Seitennamen.Linie; i++)
        {
            var vor = L("vorschlaege"); var umwege = Werte["stelle"] is JsonObject { Count: > 0 } s ? s["umwege"]!.AsArray() : new JsonArray(); bool gut = Werte["oben"]!.GetValue<bool>() && Werte["grund"]!.GetValue<string>().Length == 0; int wurf = Zufall(12);
            if (gut && wurf < 5) { Klick("planen"); continue; } if (umwege.Count > 0 && wurf < 7) { Klick("umweg", ("nr", Zufall(umwege.Count))); continue; }
            switch (wurf)
            {
                case 5: Berg("marke", ("nr", Zufall(3))); break;
                case 6 when vor.Count > 0: Klick("vorschlag", ("nr", Zufall(vor.Count))); break;
                case 7 when Werte["kann_zurueck"]!.GetValue<bool>(): Klick("schritt_zurueck"); break;
                case 8 when Zufall(4) == 0: Klick("loeschen"); break;
                case 9 when Zufall(3) == 0: Klick("merken"); break;
                case 10 when Zufall(3) == 0: Klick("zurueck"); break;
                default:
                    if (Werte["kann_fertig"]!.GetValue<bool>() && Zufall(2) == 0) { Klick("zu_ende"); break; }
                    var ringe = Kern.Ansicht.Bild(Seitennamen.Linie, Kern.Werte.Berg3D!, null)["ringe"]!.AsArray(); if (ringe.Count > 0) Berg("feld", ("feld", (double)ringe[Zufall(ringe.Count)]!.GetValue<int>())); break;
            }
        }
        if (Hier == Seitennamen.Linie) Klick("zurueck");
    }
    /// <summary>Ein Klick in die 3D-Ansicht. Die Antwort ist die neu gerechnete Seite.</summary>
    internal void Berg(string art, params (string, JsonNode)[] daten)
    {
        var d = new JsonObject { ["seite"] = Hier }; foreach (var (k, v) in daten) d[k] = v; Klicks++; Weg += $" berg3d/{art}{d.ToJsonString()}"; _s.Sende(Seitennamen.Berg3D, art, d); Hole();
    }
    public int Routenseiten { get; private set; } public int Linienseiten { get; private set; }
    private void TeileEin()
    {
        var leute = L("leute"); if (leute.Count > 1 && Zufall(2) == 0) Klick("person", ("id", leute[Zufall(leute.Count)]!["id"]!.DeepClone())); var auf = L("am_berg").Concat(L("im_lager")).ToList(); if (auf.Count > 0) Klick("aufgabe", ("id", auf[Zufall(auf.Count)]!["id"]!.DeepClone())); if (Zufall(4) == 0) Klick("ruhig"); Klick(Zufall(5) == 0 ? "schliessen" : "fertig"); if (Drueber == Seitennamen.Morgen) Klick("schliessen");      // OK geht nicht, solange die Aufgabe gesperrt ist (FIX-15)
    }
    /// <summary>Alles, was man nur ansieht. Danach steht man wieder da, wo man war.</summary>
    private void Blaettere()
    {
        string seite = Seite; if (Zufall(2) == 0) { Klick("ich"); Klick("schliessen"); } Klick("seite", ("id", Seitennamen.Planung)); if (Zufall(2) == 0) { Klick("aendern", ("id", "ausruestung")); Klick("verschieben", ("von", 0), ("teil", 0), ("nach", 1)); Klick("zurueck"); Klick("seite", ("id", Seitennamen.Planung)); }
        if (Werte["kann_absagen"]!.GetValue<bool>()) { Klick("absagen"); Klick("antwort", ("nr", Zufall(12) == 0 ? 0 : 1)); if (Hier != Seitennamen.Planung) return; } Klick("zurueck"); if (Seite != seite) Klick("seite", ("id", seite));
        if (Seite == Seitennamen.AmBerg) { Klick("ganze_tour"); Klick("schliessen"); Klick("rucksaecke"); Klick("zurueck"); } else { Klick("vorraete"); Klick("schliessen"); }
    }
    /// <summary>Steht dieser Text auf einer Seite, wird gespeichert und aufgehört. So kommen die Bildschirmfotos an Stellen, die selten sind.</summary>
    public static string? Halt { get; set; }
    /// <summary>So selten wird mittendrin neu geladen, im Mittel nach so vielen Klicks. Weniger heißt, mehr Fehler beim Laden finden.</summary>
    public static int LadeJe { get; set; } = 60;
    private sealed class Gefunden : Exception { }
    public static readonly string[] Gebiete = { "massiv_09_yosemite", "massiv_06_eiger_moench_jungfrau", "massiv_01_everest" };
    public void Dispose() { _s.Dispose(); Ort.Aufraeumen(_ordner); }

    /// <summary>Für die Konsole: auf jeder Karte eine ganze Tour. Was an einer Karte nicht stimmt, steht dabei.</summary>
    public static int AlleKarten(int ab, int zahl, string? nur, TextWriter aus)
    {
        string[] karten; using (var s = new SeitenTests.Spieler()) karten = new MountainMaster.Kern.Seiten.Spiel.Reiseziele(Ort.Wurzel(), s.Kern.Daten!).Gebiete.Select(g => g.Karte).Where(k => nur is null || nur.Split(',').Any(n => k.Contains(n, StringComparison.Ordinal))).ToArray();
        int rot = 0; foreach (string karte in karten.Skip(ab).Take(zahl))
        {
            var uhr = Stopwatch.StartNew(); GanzeTour? t = null; aus.WriteLine(karte); try { t = new GanzeTour(ab + 7, aus); t.Spiele(null, karte); aus.WriteLine($"    ok, {t.Klicks} Klicks, {uhr.Elapsed.TotalSeconds:0.0} s, längste Szene oder Laden {t.LaengsteSzene:0.00} s ({t.LaengsteWas}), längster Klick sonst {t.LaengsterKlick:0.00} s ({t.LaengsterWas})"); }
            catch (Exception e) { rot++; aus.WriteLine($"ROT  {karte}: {(e is PruefungFehlt ? e.Message : e.ToString())}\n     Weg:{(t?.Weg is { } w ? w[Math.Max(0, w.Length - 1500)..] : "")}"); var b = new LadeBericht(); DatenLader.LadeMassiv(Ort.Wurzel(), karte, b); foreach (var m in b.Meldungen.Take(5)) aus.WriteLine("     Karte: " + m); }
            t?.Dispose(); aus.Flush(); GC.Collect();
        }
        aus.WriteLine($"{Math.Min(zahl, karten.Length - ab)} Karten, {rot} rot"); return rot;
    }

    /// <summary>Für die Konsole: so viele Touren ohne Oberfläche, mit Zeiten.</summary>
    public static int Lauf(int ab, int zahl, int? gebiet, TextWriter aus, string? nach = null)
    {
        int rot = 0, ruhe = 0; double szene = 0, klick = 0; string sw = "", kw = ""; var uhr = Stopwatch.StartNew(); long klicks = 0; int geladen = 0, route = 0, linie = 0;
        for (int i = ab; i < ab + zahl; i++)
        {
            GanzeTour? t = null; try { aus.WriteLine($"Tour {i}"); t = new GanzeTour(i, aus); t.Spiele(gebiet); } catch (Gefunden) { File.Copy(SpielstandDatei.Pfad(t!._ordner, SpielstandDatei.Erste), nach!, true); aus.WriteLine($"gefunden in Tour {i} nach {t.Klicks} Klicks"); t.Dispose(); return 0; } catch (Exception e) { rot++; aus.WriteLine($"ROT  Tour {i}: {(e is PruefungFehlt ? e.Message : e.ToString())}\n     Weg:{(t?.Weg is { } w ? w[Math.Max(0, w.Length - 2600)..] : "")}"); }
            if (t is null) continue; klicks += t.Klicks; geladen += t.Geladen; ruhe += t.Ruhetage; route += t.Routenseiten; linie += t.Linienseiten; if (t.LaengsteSzene > szene) (szene, sw) = (t.LaengsteSzene, $"Tour {i} {t.LaengsteWas}"); if (t.LaengsterKlick > klick) (klick, kw) = (t.LaengsterKlick, $"Tour {i} {t.LaengsterWas}"); t.Dispose();
        }
        aus.WriteLine($"{zahl} Touren, {rot} rot, {klicks} Klicks, {geladen} mal geladen, {ruhe} Ruhetage im Lager geprüft, {route} mal die Seite Route und {linie} mal die Seite Linie, {uhr.Elapsed.TotalSeconds:0} s. Längste Szene oder längster Tag {szene:0.00} s ({sw}), längster Klick sonst {klick:0.00} s ({kw})"); return rot;
    }
}
