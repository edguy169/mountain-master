using System.Diagnostics;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Seiten;
using MountainMaster.Tests;

namespace Red5;

public sealed class Zwilling : IDisposable
{
    private readonly string _ordner; private readonly Random _r; private SeitenTests.Spieler _s; private readonly TextWriter? _aus;
    public string Seite { get; private set; } = Seitennamen.Start; public string? Drueber { get; private set; } public JsonObject Werte { get; private set; } = new();
    public int Klicks { get; private set; } public int Szenen { get; private set; } public int Geladen { get; private set; } public int Ruhetage { get; private set; }
    public double LaengsteSzene { get; private set; } public double LaengsterKlick { get; private set; } public string LaengsteWas { get; private set; } = ""; public string LaengsterWas { get; private set; } = "";
    public string Weg { get; private set; } = "";

    public Zwilling(int nr, bool laden, TextWriter? aus = null) { _ordner = SeitenTests.NeuerOrdner(); _r = new Random(nr); _l = new Random(nr * 977 + 3); _laden = laden; _s = new SeitenTests.Spieler(_ordner, 1000 + nr); _aus = aus; Hole(); }
    private readonly Random _l; private readonly bool _laden; public readonly List<(string Klick, string Werte, string Stand, string Vorher)> Spur = new(); private bool _imLaden;
    public Spielkern Kern => _s.Kern;

    private string Hier => Drueber ?? Seite;
    private void Hole() { Werte = _s.Werte(Hier); Pruefe(); }
    private void Pruefe()
    {
        string t = Werte.ToJsonString(); if (Halt is { } was && t.Contains(was, StringComparison.Ordinal)) { Kern.Speichere(); throw new Gefunden(); } foreach (string x in new[] { "seite.", "szene.", "berg.", "koerper.", "leiten.", "expedition.", "linie.", "NaN" }) Ist.Wahr(!t.Contains("\"" + x, StringComparison.Ordinal) && !t.Contains("[" + x, StringComparison.Ordinal), $"{Hier}: ein Text fehlt, {t[Math.Max(0, t.IndexOf(x, StringComparison.Ordinal) - 40)..][..Math.Min(120, t.Length - Math.Max(0, t.IndexOf(x, StringComparison.Ordinal) - 40))]}");
        Ist.Wahr(!System.Text.RegularExpressions.Regex.IsMatch(t, "\\{[a-z_]+\\}"), $"{Hier}: eine Lücke ist leer geblieben");
        Ist.Wahr(Hier == Seitennamen.Frage || !t.Contains("\"gesicht\":{}", StringComparison.Ordinal), $"{Hier}: ein Gesicht fehlt");
        // Wer den Tag im Lager verbringt, liest nur, was dort geschah, nicht den Weg der anderen mit „du“
        if (_einTag >= 0 && Hier == Seitennamen.Expedition && Werte["heute"]!.GetValue<string>().Length > 0 && Kern is { Lagerszenen: { } l, Expedition: { } ex } && ex.Leute.First(m => m.Nummer == l.Erzaehler.Spieler) is { Heute: MountainMaster.Kern.Leiten.Tagwerk.Ruhen or MountainMaster.Kern.Leiten.Tagwerk.Frei } ich && l.Tagebuch[^1].Tag == ex.Heute.AddDays(-1))
        { Ruhetage++; foreach (var satz in l.Tagebuch[^1].Jetzt) Ist.Wahr(satz.Feld == ex.Lager[ich.Wo].Feld || satz.Feld == ex.Lager[_einTag].Feld || satz.Wer == ich.Nummer || satz.Wen == ich.Nummer || ex.Lager.Any(o => o.Feld == satz.Feld && !o.Steht), $"„{l.Erzaehler.Text(satz)}“ geschah woanders"); }
    }
    public void Klick(string art, params (string, JsonNode)[] daten)
    {
        var d = new JsonObject(); foreach (var (k, v) in daten) d[k] = v; string von = Hier; Klicks++; if (Environment.GetEnvironmentVariable("ZW_SPUR") is not null) Console.WriteLine($"  {Klicks} {von}/{art} {d.ToJsonString()}"); if (Klicks > 4000) throw new PruefungFehlt("nach 4000 Klicks noch nicht am Ende, zuletzt " + Weg[^Math.Min(300, Weg.Length)..]); Weg = Weg.Length > 4000 ? Weg[^3000..] : Weg; Weg += $" {von}/{art}{(d.Count > 0 ? d.ToJsonString() : "")}"; _einTag = art == "vorspulen" && d["wie"]!.GetValue<string>() == "tag" && Kern is { Lagerszenen: { } sz, Expedition: { } ex } ? ex.Leute.First(m => m.Nummer == sz.Erzaehler.Spieler).Wo : -1; var uhr = Stopwatch.StartNew(); var a = _s.Sende(von, art, d); double t = uhr.Elapsed.TotalSeconds;
        var zeige = _s.Antworten.Where(x => x["art"]!.GetValue<string>() == "zeige").Select(x => x["daten"]!.AsObject()).ToList(); foreach (var z in zeige) { if (z["ueber"]!.GetValue<bool>()) Drueber = z["seite"]!.GetValue<string>(); else { Seite = z["seite"]!.GetValue<string>(); Drueber = null; } }
        if (t > .7) _aus?.WriteLine($"    LANG {t:0.00} s {von}/{art}{d.ToJsonString()}"); bool szene = von is Seitennamen.AmBerg or Seitennamen.Frage || von == Seitennamen.Expedition || art is "los" or "laden"; if (szene) { if (t > LaengsteSzene) (LaengsteSzene, LaengsteWas) = (t, von + "/" + art + d.ToJsonString()); } else if (t > LaengsterKlick) (LaengsterKlick, LaengsterWas) = (t, von + "/" + art);
        if (zeige.Count > 0) Hole(); else if (a.Count > 0) { Werte = a; Pruefe(); }
        if (!_imLaden) Nach?.Invoke(this);
        if (!_imLaden) { Spur.Add((von + "/" + art + d.ToJsonString(), Hier + " " + Werte.ToJsonString(), System.Text.Json.JsonSerializer.Serialize(Kern.Speicherstand()), "")); bool jetzt = _l.Next(9) == 0; if (jetzt && _laden && Kannladen()) { _imLaden = true; try { Lade(); } finally { _imLaden = false; } } }
    }

    /// <summary>Mitten im Spiel aufhören, in einem neuen Kern weitermachen. Es muss dasselbe dastehen.</summary>
    private bool Kannladen() => Hier is Seitennamen.AmBerg or Seitennamen.Expedition or Seitennamen.Frage or Seitennamen.Abenteuer or Seitennamen.Planung or Seitennamen.Bericht or Seitennamen.Packliste or Seitennamen.Team;
    public readonly List<string> Anders = new();
    private void Lade()
    {
        if (!_imLaden) return;
        if (Environment.GetEnvironmentVariable("ZW_EREIGNISSE") is not null) Console.WriteLine($"    speichern nach Klick {Spur.Count} ({Spur[^1].Klick}) auf {Hier}, Expedition {Kern.Expedition is not null}, Tour {Kern.Bergtour is not null}, Szenen {Kern.Szenen is not null}, Tagebuch {Kern.Szenen?.Tagebuch.Count}, Tourereignisse [{(Kern.Bergtour is null ? "" : string.Join(",", Kern.Bergtour.Ereignisse.Select(e => e.Kennung)))}]");
        string vorher = Werte.ToJsonString(), seite = Hier, wurf = string.Join(",", Kern.Wuerfel.Zustand.Z.Take(3)) + Kern.Wuerfel.Zustand.Pos; bool selbst = Kern.SpeichertVonSelbst; if (selbst) Ist.Wahr(Kern.Beende(), "beendet"); else Ist.Wahr(Kern.Speichere(), "gespeichert"); _s.Dispose(); _s = new SeitenTests.Spieler(_ordner, 5); Drueber = null; Seite = Seitennamen.Start; Hole(); Klick("laden"); Geladen++; if (Kern.Werte.IstAbenteuer) Ist.Gleich(wurf, string.Join(",", Kern.Wuerfel.Zustand.Z.Take(3)) + Kern.Wuerfel.Zustand.Pos, "das Laden würfelt nicht");
        string nachher = Werte.ToJsonString(); if (seite != Hier) Anders.Add($"nach Klick {Spur.Count} ({Spur[^1].Klick}): Seite {seite} wird zu {Hier}"); else if (vorher != nachher) Anders.Add($"nach Klick {Spur.Count} ({Spur[^1].Klick}) Anzeige auf {seite}: {Vergleich.Json(vorher, nachher)}");
        string st = System.Text.Json.JsonSerializer.Serialize(Kern.Speicherstand()); if (Vergleich.Stand(st) != Vergleich.Stand(Spur[^1].Stand)) Anders.Add($"nach Klick {Spur.Count} ({Spur[^1].Klick}) Spielstand: {Vergleich.Json(Vergleich.Stand(Spur[^1].Stand), Vergleich.Stand(st))}");
    }

    private int _einTag = -1;                                               // wo die eigene Figur vor dem Tag war, der gerade vergangen ist, sonst -1
    private int Zufall(int n) => _r.Next(n);
    private JsonArray L(string n) => Werte[n]!.AsArray();

    /// <summary>Eine ganze Tour vom Start bis zum Bericht.</summary>
    public bool OhneNeu; public Action<Zwilling> Nach; public Action Aufbau; public System.Text.Json.Nodes.JsonObject Zustand => System.Text.Json.Nodes.JsonNode.Parse(System.Text.Json.JsonSerializer.Serialize(Kern.Speicherstand()))["stand"]["werte"]["vorher"].AsObject(); public string Seitenname => Hier;
    public void Spiele(int? gebiet = null, string? karte = null)
    {
        if (!OhneNeu) Klick("neue_tour"); Ist.Gleich(Seitennamen.Ziel, Seite, "Single climb"); void Pfeil(string z, int n = 1) { for (int i = 0; i < n; i++) Klick("zeile_aendern", ("zeile", z), ("richtung", 1)); }
        if (Aufbau is not null) Aufbau(); else {
        if (Zufall(4) > 0) Klick("wuerfeln"); if (gebiet is { } g) while (Kern.Werte.Berg3D!.Gegend != Gebiete[g]) Pfeil("gebiet"); if (karte is not null) { Klick("gegend"); Klick("nehmen", ("gegend", karte), ("berg", "")); Ist.Gleich(karte, Kern.Werte.Berg3D!.Gegend, "die gewählte Gegend"); } if (Zufall(3) == 0) Pfeil("berg", Zufall(4)); if (Zufall(2) == 0) Pfeil("route", Zufall(6)); Pfeil("stil", Zufall(6)); if (Zufall(3) == 0) Pfeil("frei"); if (L("zeilen").Any(z => z!["id"]!.GetValue<string>() == "flaschen") && Zufall(2) == 0) Pfeil("flaschen"); if (Zufall(2) == 0) Pfeil("tod");
        Klick("weiter"); if (Zufall(3) > 0) Klick("team_wuerfeln"); else if (Zufall(2) == 0) Klick("aus_vorlage"); if (Zufall(3) == 0) { Klick("neu"); while (Seite != Seitennamen.Team) { if (Zufall(2) == 0) Klick("wuerfeln"); if (!Werte["kann_weiter"]!.GetValue<bool>()) Klick("wuerfeln"); Klick("weiter"); } }
        if (Zufall(4) == 0) { Klick("team_dazu"); Klick("team_wuerfeln"); if (Zufall(2) == 0) Klick("zeile_aendern", ("zeile", "route"), ("richtung", 1)); }
        }
        Klick("weiter"); if (Seite == Seitennamen.Packliste) { if (Zufall(2) == 0) Klick("verschieben", ("von", 0), ("teil", 0), ("nach", L("spalten").Count - 1)); Klick("los"); }
        if (Hier == Seitennamen.Frage) Klick("antwort", ("nr", 0)); if (karte is not null) Ist.Gleich(karte, Kern.Gelaende?.Ordner ?? "", "die Karte lädt"); int ruhig = 0; bool ende = Zufall(6) == 0;
        while (Hier != Seitennamen.Bericht)
        {
            Ist.Wahr(Klicks < 6000, "hört nicht auf"); if (Zufall(60) == 0) Lade();
            switch (Hier)
            {
                case Seitennamen.AmBerg: Szenen++; if (Zufall(80) == 0) { Klick("spielweise", ("nr", Zufall(2))); break; } if (ende && Zufall(5) == 0) { Klick("spielweise", ("nr", 2)); break; } if (Zufall(40) == 0) { Blaettere(); break; }
                    var w = L("wahl").Where(x => x!["geht"]!.GetValue<bool>()).ToList(); Ist.Wahr(w.Count > 0, "Sackgasse am Berg, keine Wahl geht"); Klick("wahl", ("nr", w[Zufall(w.Count)]!["nr"]!.DeepClone())); break;
                case Seitennamen.Expedition:
                    var j = L("jetzt").SelectMany(x => Enumerable.Range(0, x!["knoepfe"]!.AsArray().Count).Select(k => (Nr: x["nr"]!.GetValue<int>(), k))).ToList(); int wurf = Zufall(20);
                    if (wurf < 10 && j.Count > 0) { var (nr, k) = j[ruhig++ > 4 ? 0 : Zufall(j.Count)]; Klick("jetzt", ("nr", nr), ("knopf", k)); } else if (wurf < 12 && L("gruppen").Count > 0) { Klick("aendern", ("gruppe", Zufall(L("gruppen").Count))); if (Drueber == Seitennamen.Morgen) TeileEin(); } else if (wurf == 12) Blaettere(); else if (Werte["kann_vorspulen"]!.GetValue<bool>()) Klick("vorspulen", ("wie", new[] { "tag", "woche", "ereignis", "ereignis" }[Zufall(4)])); else Klick("seite", ("id", Seitennamen.AmBerg)); break;
                case Seitennamen.Frage: Klick("antwort", ("nr", Zufall(Math.Max(1, L("antworten").Count)))); break;
                case Seitennamen.Ziel: return;                              // abgesagt, bevor es losging
                case Seitennamen.Route: case Seitennamen.Linie: Klick("zurueck"); break;
                default: throw new PruefungFehlt("Unerwartete Seite " + Hier);
            }
        }
        Ist.Wahr(L("zeilen").Count >= 4, "der Bericht ist leer"); _aus?.WriteLine("    " + string.Join("; ", L("zeilen").Select(z => $"{z!["name"]}: {z["wert"]}"))); if (Zufall(3) == 0) Lade(); if (Zufall(2) == 0) { Klick("nachlesen"); Klick("schliessen"); } Klick("neue_tour"); Ist.Gleich(Seitennamen.Ziel, Seite, "danach geht es von vorn los");
    }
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

    private void TeileEin()
    {
        var leute = L("leute"); if (leute.Count > 1 && Zufall(2) == 0) Klick("person", ("id", leute[Zufall(leute.Count)]!["id"]!.DeepClone())); var auf = L("am_berg").Concat(L("im_lager")).ToList(); if (auf.Count > 0) Klick("aufgabe", ("id", auf[Zufall(auf.Count)]!["id"]!.DeepClone())); if (Zufall(4) == 0) Klick("ruhig"); Klick(Zufall(5) == 0 ? "schliessen" : "fertig");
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
    private sealed class Gefunden : Exception { }
    public static readonly string[] Gebiete = { "massiv_09_yosemite", "massiv_06_eiger_moench_jungfrau", "massiv_01_everest" };
    public void Dispose() { _s.Dispose(); Ort.Aufraeumen(_ordner); }

    }
