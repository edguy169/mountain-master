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
    public Spielkern Kern => _s.Kern;

    private string Hier => Drueber ?? Seite;
    private void Hole() { Werte = _s.Werte(Hier); Pruefe(); }
    private void Pruefe()
    {
        string t = Werte.ToJsonString(); foreach (string x in new[] { "seite.", "szene.", "berg.", "koerper.", "leiten.", "expedition.", "linie.", "NaN" }) Ist.Wahr(!t.Contains("\"" + x, StringComparison.Ordinal) && !t.Contains("[" + x, StringComparison.Ordinal), $"{Hier}: ein Text fehlt, {t[Math.Max(0, t.IndexOf(x, StringComparison.Ordinal) - 40)..][..Math.Min(120, t.Length - Math.Max(0, t.IndexOf(x, StringComparison.Ordinal) - 40))]}");
        Ist.Wahr(!System.Text.RegularExpressions.Regex.IsMatch(t, "\\{[a-z_]+\\}"), $"{Hier}: eine Lücke ist leer geblieben");
        Ist.Wahr(Hier == Seitennamen.Frage || !t.Contains("\"gesicht\":{}", StringComparison.Ordinal), $"{Hier}: ein Gesicht fehlt");
        // Wer den Tag im Lager verbringt, liest nur, was dort geschah, nicht den Weg der anderen mit „du“
        if (_einTag >= 0 && Hier == Seitennamen.Expedition && Werte["heute"]!.GetValue<string>().Length > 0 && Kern is { Lagerszenen: { } l, Expedition: { } ex } && ex.Leute.First(m => m.Nummer == l.Erzaehler.Spieler) is { Heute: MountainMaster.Kern.Leiten.Tagwerk.Ruhen or MountainMaster.Kern.Leiten.Tagwerk.Frei } ich && l.Tagebuch[^1].Tag == ex.Heute.AddDays(-1))
        { Ruhetage++; foreach (var satz in l.Tagebuch[^1].Jetzt) Ist.Wahr(satz.Feld == ex.Lager[ich.Wo].Feld || satz.Feld == ex.Lager[_einTag].Feld || satz.Wer == ich.Nummer || satz.Wen == ich.Nummer || ex.Lager.Any(o => o.Feld == satz.Feld && !o.Steht), $"„{l.Erzaehler.Text(satz)}“ geschah woanders"); }
    }
    public void Klick(string art, params (string, JsonNode)[] daten)
    {
        var d = new JsonObject(); foreach (var (k, v) in daten) d[k] = v; string von = Hier; Klicks++; Weg = Weg.Length > 4000 ? Weg[^3000..] : Weg; Weg += $" {von}/{art}{(d.Count > 0 ? d.ToJsonString() : "")}"; _einTag = art == "vorspulen" && d["wie"]!.GetValue<string>() == "tag" && Kern is { Lagerszenen: { } sz, Expedition: { } ex } ? ex.Leute.First(m => m.Nummer == sz.Erzaehler.Spieler).Wo : -1; var uhr = Stopwatch.StartNew(); var a = _s.Sende(von, art, d); double t = uhr.Elapsed.TotalSeconds;
        var zeige = _s.Antworten.Where(x => x["art"]!.GetValue<string>() == "zeige").Select(x => x["daten"]!.AsObject()).ToList(); foreach (var z in zeige) { if (z["ueber"]!.GetValue<bool>()) Drueber = z["seite"]!.GetValue<string>(); else { Seite = z["seite"]!.GetValue<string>(); Drueber = null; } }
        if (t > .7) _aus?.WriteLine($"    LANG {t:0.00} s {von}/{art}{d.ToJsonString()}"); bool szene = von is Seitennamen.AmBerg or Seitennamen.Frage || von == Seitennamen.Expedition || art is "los" or "laden"; if (szene) { if (t > LaengsteSzene) (LaengsteSzene, LaengsteWas) = (t, von + "/" + art + d.ToJsonString()); } else if (t > LaengsterKlick) (LaengsterKlick, LaengsterWas) = (t, von + "/" + art);
        if (zeige.Count > 0) Hole(); else if (a.Count > 0) { Werte = a; Pruefe(); }
    }

    /// <summary>Mitten im Spiel aufhören, in einem neuen Kern weitermachen. Es muss dasselbe dastehen.</summary>
    private void Lade()
    {
        string vorher = Werte.ToJsonString(), seite = Hier; bool selbst = Kern.SpeichertVonSelbst; if (selbst) Ist.Wahr(Kern.Beende(), "beendet"); else Ist.Wahr(Kern.Speichere(), "gespeichert"); _s.Dispose(); _s = new SeitenTests.Spieler(_ordner, 5); Drueber = null; Seite = Seitennamen.Start; Hole(); Klick("laden"); Geladen++;
        Ist.Gleich(seite, Hier, "Laden zeigt die Seite von eben" + (seite == Hier ? "" : ", " + string.Join(" ", _s.Antworten.Select(x => x.ToJsonString())))[..Math.Min(1500, seite == Hier ? 0 : ", ".Length + string.Join(" ", _s.Antworten.Select(x => x.ToJsonString())).Length)]); string nachher = Werte.ToJsonString(); if (vorher != nachher) { int i = 0; while (i < Math.Min(vorher.Length, nachher.Length) && vorher[i] == nachher[i]) i++; throw new PruefungFehlt($"nach dem Laden steht auf {seite} etwas anderes: {vorher[Math.Max(0, i - 80)..Math.Min(vorher.Length, i + 80)]} statt {nachher[Math.Max(0, i - 80)..Math.Min(nachher.Length, i + 80)]}"); }
    }

    private int _einTag = -1;                                               // wo die eigene Figur vor dem Tag war, der gerade vergangen ist, sonst -1
    private int Zufall(int n) => _r.Next(n);
    private JsonArray L(string n) => Werte[n]!.AsArray();

    /// <summary>Eine ganze Tour vom Start bis zum Bericht.</summary>
    public void Spiele(int? gebiet = null)
    {
        Klick("neue_tour"); Ist.Gleich(Seitennamen.Ziel, Seite, "Single climb"); void Pfeil(string z, int n = 1) { for (int i = 0; i < n; i++) Klick("zeile_aendern", ("zeile", z), ("richtung", 1)); }
        if (Zufall(4) > 0) Klick("wuerfeln"); if (gebiet is { } g) while (Kern.Werte.Berg3D!.Gegend != Gebiete[g]) Pfeil("gebiet"); if (Zufall(3) == 0) Pfeil("berg", Zufall(4)); if (Zufall(2) == 0) Pfeil("route", Zufall(6)); Pfeil("stil", Zufall(6)); if (Zufall(3) == 0) Pfeil("frei"); if (L("zeilen").Any(z => z!["id"]!.GetValue<string>() == "flaschen") && Zufall(2) == 0) Pfeil("flaschen"); if (Zufall(2) == 0) Pfeil("tod");
        Klick("weiter"); if (Zufall(3) > 0) Klick("team_wuerfeln"); else if (Zufall(2) == 0) Klick("aus_vorlage"); if (Zufall(3) == 0) { Klick("neu"); while (Seite != Seitennamen.Team) { if (Zufall(2) == 0) Klick("wuerfeln"); if (!Werte["kann_weiter"]!.GetValue<bool>()) Klick("wuerfeln"); Klick("weiter"); } }
        if (Zufall(4) == 0) { Klick("team_dazu"); Klick("team_wuerfeln"); if (Zufall(2) == 0) Klick("zeile_aendern", ("zeile", "route"), ("richtung", 1)); }
        Klick("weiter"); Ist.Gleich(Seitennamen.Packliste, Seite, "Packliste"); if (Zufall(2) == 0) Klick("verschieben", ("von", 0), ("teil", 0), ("nach", L("spalten").Count - 1)); _aus?.WriteLine($"  {Kern.Werte.Ziel()["titel"]}, {Kern.Werte.Ziel()["zeit"]}, {string.Join(", ", Kern.Werte.Ziel()["zeilen"]!.AsArray().Skip(5).Select(z => z!["wert"]))}, {L("spalten").Count - 1} Leute");
        Klick("los"); if (Hier == Seitennamen.Frage) Klick("antwort", ("nr", 0)); int ruhig = 0; bool ende = Zufall(6) == 0;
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
                default: throw new PruefungFehlt("Unerwartete Seite " + Hier);
            }
        }
        Ist.Wahr(L("zeilen").Count >= 4, "der Bericht ist leer"); _aus?.WriteLine("    " + string.Join("; ", L("zeilen").Select(z => $"{z!["name"]}: {z["wert"]}"))); if (Zufall(3) == 0) Lade(); if (Zufall(2) == 0) { Klick("nachlesen"); Klick("schliessen"); } Klick("neue_tour"); Ist.Gleich(Seitennamen.Ziel, Seite, "danach geht es von vorn los");
    }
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
    public static readonly string[] Gebiete = { "massiv_09_yosemite", "massiv_06_eiger_moench_jungfrau", "massiv_01_everest" };
    public void Dispose() { _s.Dispose(); Ort.Aufraeumen(_ordner); }

    /// <summary>Für die Konsole: so viele Touren ohne Oberfläche, mit Zeiten.</summary>
    public static int Lauf(int ab, int zahl, int? gebiet, TextWriter aus)
    {
        int rot = 0, ruhe = 0; double szene = 0, klick = 0; string sw = "", kw = ""; var uhr = Stopwatch.StartNew(); long klicks = 0; int geladen = 0;
        for (int i = ab; i < ab + zahl; i++)
        {
            GanzeTour? t = null; try { aus.WriteLine($"Tour {i}"); t = new GanzeTour(i, aus); t.Spiele(gebiet); } catch (Exception e) { rot++; aus.WriteLine($"ROT  Tour {i}: {(e is PruefungFehlt ? e.Message : e.ToString())}\n     Weg:{(t?.Weg is { } w ? w[Math.Max(0, w.Length - 2600)..] : "")}"); }
            if (t is null) continue; klicks += t.Klicks; geladen += t.Geladen; ruhe += t.Ruhetage; if (t.LaengsteSzene > szene) (szene, sw) = (t.LaengsteSzene, $"Tour {i} {t.LaengsteWas}"); if (t.LaengsterKlick > klick) (klick, kw) = (t.LaengsterKlick, $"Tour {i} {t.LaengsterWas}"); t.Dispose();
        }
        aus.WriteLine($"{zahl} Touren, {rot} rot, {klicks} Klicks, {geladen} mal geladen, {ruhe} Ruhetage im Lager geprüft, {uhr.Elapsed.TotalSeconds:0} s. Längste Szene oder längster Tag {szene:0.00} s ({sw}), längster Klick sonst {klick:0.00} s ({kw})"); return rot;
    }
}
