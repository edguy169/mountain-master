using System.Diagnostics;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere.Leute;
using MountainMaster.Kern.Seiten;

using MountainMaster.Tests;

namespace Red5F;

/// <summary>Spielt die Kindheit über die Brücke, so wie die Oberfläche es tut (WM-KIND). Er klickt nur, was auf der Seite steht und was der Mentor nicht versteckt.</summary>
public sealed class KindheitLauf : IDisposable
{
    private readonly string _ordner; private readonly Random _r; private Testspieler _s; private readonly TextWriter? _aus; private readonly bool _brav;
    public string Seite { get; private set; } = Seitennamen.Start; public string? Drueber { get; private set; } public JsonObject Werte { get; private set; } = new(); public JsonObject? Lehre { get; private set; }
    public int Klicks { get; private set; } public int Geladen { get; private set; } public double Laengster { get; private set; } public string LaengsterWas { get; private set; } = ""; public string Weg { get; private set; } = ""; public int Touren { get; private set; }
    /// <summary>Alles, was wirklich mit einem Knopf gemacht wurde: Seite, Knopf und was dort stand.</summary>
    public List<string> Gemacht { get; } = new();
    public Spielkern Kern => _s.Kern; private string Hier => Drueber ?? Seite; public string Hier2 => Hier;

    /// <param name="brav">Er macht, worauf der Mentor zeigt. Sonst klickt er irgendetwas.</param>
    public KindheitLauf(int nr, bool brav, TextWriter? aus = null, string sprache = "en") { _ordner = Path.Combine(Path.GetTempPath(), "mm_7f_" + Guid.NewGuid().ToString("N")[..8]); _r = new Random(nr); _s = new Testspieler(_ordner, 1000 + nr); (_brav, _aus) = (brav, aus); if (sprache == "de") Kern.Texte.WaehleSprache("de"); Hole(); }
    private void Hole() { Werte = _s.Werte(Hier); Merke(); Pruefe(); }
    private void Merke() { foreach (var x in _s.Antworten.Where(x => x["seite"]!.GetValue<string>() == Seitennamen.Lehre && x["art"]!.GetValue<string>() == "zeigt")) Lehre = x["daten"]!.AsObject() is { } d && d["aktiv"]!.GetValue<bool>() ? d : null; }
    private void Pruefe()
    {
        string t = Werte.ToJsonString() + Lehre?.ToJsonString(); foreach (string x in new[] { "seite.", "szene.", "berg.", "koerper.", "karriere_", "entscheiden.", "NaN" }) Ist.Wahr(!t.Contains("\"" + x, StringComparison.Ordinal), $"{Hier}: ein Text fehlt, {x} {t[Math.Max(0, t.IndexOf("\"" + x, StringComparison.Ordinal))..][..Math.Min(80, t.Length - Math.Max(0, t.IndexOf("\"" + x, StringComparison.Ordinal)))]}");
        Ist.Wahr(!System.Text.RegularExpressions.Regex.IsMatch(t, "\\{[a-z_]+\\}"), $"{Hier}: eine Lücke ist leer geblieben");
        if (_aus is not null && Hier is Seitennamen.AmBerg or Seitennamen.Kindheit) _aus?.WriteLine($"  [{Hier}] {Werte["titel"]} | {(Hier == Seitennamen.AmBerg ? Werte["leiste"]!["datum"] + " " + Werte["leiste"]!["uhr"] + " " + Werte["leiste"]!["ort"] + " " + Werte["leiste"]!["wetter"] + " | " + Werte["text"] + " " + string.Join(" ", Werte["zitate"]!.AsArray().Select(z => z!["text"])) + " {" + string.Join(", ", Werte["leute"]!.AsArray().Select(l => l!["name"] + " " + l["text"])) + "}" : string.Join(" / ", Werte["text"]!.AsArray().Select(z => z!.GetValue<string>())))}");
    }
    public void Klick(string art, params (string, JsonNode)[] daten) => Klick(Hier, art, daten);
    public Action<Spielkern, string>? Halt; public bool Echt = true;
    public void Klick(string von, string art, params (string, JsonNode)[] daten)
    {
        KlickInnen(von, art, daten); if (Echt && Hier == Seitennamen.AmBerg) _s.Sende(Seitennamen.Berg3D, "offen", new JsonObject { ["seite"] = Seitennamen.AmBerg, ["ordner"] = "", ["stand"] = "" }); Halt?.Invoke(Kern, "kindheit:" + Hier);
    }
    private void KlickInnen(string von, string art, (string, JsonNode)[] daten)
    {
        var d = new JsonObject(); foreach (var (k, v) in daten) d[k] = v; Klicks++; Weg = Weg.Length > 4000 ? Weg[^3000..] : Weg; Weg += $" {von}/{art}{(d.Count > 0 ? d.ToJsonString() : "")}"; var uhr = Stopwatch.StartNew(); _s.Sende(von, art, d); var a = _s.Antworten.LastOrDefault(x => x["art"]!.GetValue<string>() == "werte" && x["seite"]!.GetValue<string>() == Hier)?["daten"]!.AsObject() ?? new JsonObject(); double t = uhr.Elapsed.TotalSeconds; if (t > Laengster) (Laengster, LaengsterWas) = (t, von + "/" + art + d.ToJsonString()); Merke();
        var zeige = _s.Antworten.Where(x => x["art"]!.GetValue<string>() == "zeige").Select(x => x["daten"]!.AsObject()).ToList(); foreach (var z in zeige) { if (z["ueber"]!.GetValue<bool>()) Drueber = z["seite"]!.GetValue<string>(); else { Seite = z["seite"]!.GetValue<string>(); Drueber = null; } }
        if (zeige.Count > 0) Hole(); else if (a.Count > 0) { Werte = a; Pruefe(); }
    }
    private int Zufall(int n) => _r.Next(n);
    private JsonArray L(string n) => Werte[n]!.AsArray();

    private void Lade()
    {
        string vorher = Werte.ToJsonString(), seite = Hier, lehre = Lehre?.ToJsonString() ?? ""; string sprache = Kern.Texte.Sprache; Ist.Wahr(Kern.Speichere(), "gespeichert"); _s.Dispose(); _s = new Testspieler(_ordner, 5); Kern.Texte.WaehleSprache(sprache); Drueber = null; Lehre = null; Seite = Seitennamen.Start; Hole(); Klick("laden"); Geladen++; if (Echt && (Drueber ?? Seite) == Seitennamen.AmBerg) { _s.Sende(Seitennamen.Berg3D, "offen", new JsonObject { ["seite"] = Seitennamen.AmBerg, ["ordner"] = "", ["stand"] = "" }); Hole(); } if (seite == Seitennamen.Linie && !Kern.Werte.TourLaeuft) { Ist.Gleich(seite, Hier, "die neue Linie steht noch da"); return; } if (seite == Seitennamen.Linie) { Ist.Gleich(Seitennamen.AmBerg, Hier, "nach dem Laden steht man wieder am Berg"); return; } if (seite == Seitennamen.Bericht) { Ist.Gleich(Seitennamen.Kindheit, Hier, "nach dem Bericht geht die Geschichte weiter"); return; }
        Ist.Gleich(seite, Hier, "Laden zeigt die Seite von eben, " + Kern.SpielstandProblem); string nachher = Werte.ToJsonString(); int i = 0; while (i < Math.Min(vorher.Length, nachher.Length) && vorher[i] == nachher[i]) i++; Ist.Wahr(vorher == nachher, vorher == nachher ? "" : $"{seite}: nach dem Laden anders, vorher …{vorher[Math.Max(0, i - 60)..Math.Min(vorher.Length, i + 100)]}… nachher …{nachher[Math.Max(0, i - 60)..Math.Min(nachher.Length, i + 100)]}"); Ist.Gleich(lehre, Lehre?.ToJsonString() ?? "", "der Mentor sagt dasselbe");
    }

    /// <summary>Vom Start bis zum Rückblick.</summary>
    /// <param name="laden">So oft unter hundert Klicks wird gespeichert und neu geladen.</param>
    /// <param name="touren">Ja für alle festen Touren, nein überspringt er jede.</param>
    public void Spiele(string region, int laden = 0, bool touren = true, string bis = "", int ort = 0)
    {
        Klick("karriere"); Klick("kindheit"); WaehleRegion(region); for (int i = 0; i < ort; i++) Klick("zeile_aendern", ("zeile", "ort"), ("richtung", 1));
        while (Seite != Seitennamen.Kindheit) { if (Stark && Seite == Seitennamen.Talent) { for (int i = 0; i < 12 && L("zeilen").First(z => z!["id"]!.GetValue<string>() == "talent")!["wert"]!.GetValue<string>() != Kern.Texte.Hole(Bezeichnungen.Schluessel(Talentstufe.Elite)); i++) Klick("zeile_aendern", ("zeile", "talent"), ("richtung", 1)); } if (!Werte["kann_weiter"]!.GetValue<bool>()) { Klick("wuerfeln"); continue; } Klick("weiter"); }
        for (int n = 0; n < 5000; n++)
        {
            if (Seite == Seitennamen.Kindheit && Drueber is null && Werte["art"]!.GetValue<string>() != "szene") { Ist.Wahr(L("zeilen").Count >= 4, "der Rückblick steht da"); return; } if (bis.Length > 0 && Kern.Kindheit?.Jetzt?.Kennung == bis && Kern.Kindheit.Lehrtour is null) return; if (Zufall(100) < laden && Drueber is null) { Lade(); continue; } Mach(touren);
        }
        Ist.Wahr(false, "nach 5000 Klicks nicht fertig");
    }
    /// <summary>Blättert, bis die gesuchte Region wirklich dasteht. Regionen, deren Karten auf diesem Rechner fehlen, bietet das Spiel nicht an. Früher wurde nur gezählt, und dann begann die Kindheit unbemerkt in einer anderen.</summary>
    private void WaehleRegion(string region)
    {
        string soll = Kern.Texte.Hole("karriere_kindheit.region_" + region switch { "Österreich" => "oesterreich", "Französische Alpen" => "frankreich", _ => region.ToLowerInvariant() }); string Steht() => L("zeilen").First(z => z!["id"]!.GetValue<string>() == "region")!["wert"]!.GetValue<string>();
        for (int i = 0; Steht() != soll; i++) { if (i > Kindheit.Regionen(Kern).Count) throw new PruefungFaelltAus($"{region}: Karten dieser Region fehlen auf diesem Rechner (mountain-master-maps), das Spiel bietet sie nicht an"); Klick("zeile_aendern", ("zeile", "region"), ("richtung", 1)); }
    }
    private void Mach(bool touren)
    {
        switch (Hier)
        {
            case Seitennamen.Kindheit: { string gemalt = Werte["bild"]!.GetValue<string>(); Ist.Wahr(File.Exists(Path.Combine(Ort.Wurzel(), "spiel", "oberflaeche", "bild", "kindheit_" + gemalt + ".svg")), "das Bild fehlt: " + gemalt); int zahl = L("antworten").Count; if (_brav && touren && Kern.Kindheit!.Jetzt?.Kennung == "hoch" && Gemacht.Any(x => x == "packliste/los")) Ist.Wahr(Gemacht.Contains("linie/neue Linie"), "mit 14 wurde der Weg wirklich neu gezeichnet"); if (Werte["tour"]!.GetValue<bool>()) { bool geht = touren && (Nur.Length == 0 || (Kern.Kindheit!.Jetzt?.Tour ?? "18") == Nur); if (geht) Touren++; Merk(geht ? "tour" : "ueberspringen"); Klick("antwort", ("nr", geht ? 0 : 1)); } else if (L("plan").Count > 0) Plane(); else if (!_brav && Werte["zum_plan"]!.GetValue<string>().Length > 0 && Zufall(5) == 0) Klick("plan"); else if (Werte["eigene"]!.GetValue<string>().Length > 0 && Eigene < EigeneHoechstens && (_brav || Zufall(2) == 0)) { Eigene++; Merk("eigene"); Klick("eigene"); } else Klick("antwort", ("nr", Stark && Kern.Kindheit!.Jetzt?.Kennung.StartsWith("wie_", StringComparison.Ordinal) == true ? Kern.Kindheit.Jetzt.Kennung.StartsWith("wie_oft", StringComparison.Ordinal) ? 2 : 0 : _brav ? Math.Min(zahl - 1, Kern.Kindheit!.Jetzt?.Vorschlag ?? 0) : Zufall(zahl))); break; }
            case Seitennamen.AmBerg: Berg(); break;
            case Seitennamen.Expedition: { var j = L("jetzt"); Ist.Wahr(j.Count > 0, "nichts zu tun auf der Seite der Tour"); int knopf = _brav && Kern.Kindheit?.Lehrtour is not null ? 0 : _brav ? _wartet++ < 12 ? 0 : j[0]!["knoepfe"]!.AsArray().Count - 1 : Zufall(j[0]!["knoepfe"]!.AsArray().Count); Merk(Kern.Kindheit?.Lehrtour is { Jetzt: { } s } t ? $"{t.Plan.Id}_{s.Id}_{t.Knoepfe[knopf].Id}" : j[0]!["knoepfe"]![knopf]!.GetValue<string>()); Klick("jetzt", ("nr", 0), ("knopf", knopf)); break; }
            case Seitennamen.Ziel: Ziel(); break;
            case Seitennamen.Route: Klick("zurueck"); break;
            case Seitennamen.Linie: Zeichne(); break;
            case Seitennamen.Planung: Klick("zurueck"); break;
            case Seitennamen.Frage: Klick("antwort", ("nr", 0)); break;
            case Seitennamen.Bericht: _wartet = 0; if (_brav && Kern.Kindheit?.Lehrtour is { Plan: { Id: not ("11" or "16"), Frei: false } } fest) Ist.Wahr(!Werte.ToJsonString().Contains(Kern.Texte.Hole("szene.ausgang_umgekehrt").Trim('.'), StringComparison.Ordinal), $"Tour {fest.Plan.Id}: oben und wieder unten, im Bericht steht {Werte["zeilen"]!.ToJsonString()}"); if (Kern.Kindheit?.Lehrtour is null && L("zeilen").Any(z => z!["art"]!.GetValue<string>() == "ok")) EigeneOben++; Klick("neue_tour"); break;
            case Seitennamen.Blatt or Seitennamen.Profil or Seitennamen.Menue: Klick("schliessen"); break;
            case Seitennamen.Packliste when Kern.Werte.TourLaeuft: Klick("zurueck"); break;
            case Seitennamen.Packliste: Packe(); break;
            default: Ist.Wahr(false, "diese Seite kennt der Spieler nicht: " + Hier); break;
        }
    }
    /// <summary>Der Wochenplan: Tage mit den Pfeilen verteilen, bis etwas darin steht.</summary>
    private void Plane()
    {
        int rest = Kern.Kindheit!.FreieTageImMonat - (int)Kern.Kindheit.Training.Sum(); if (rest > (Stark ? 0 : _brav ? 12 : Zufall(19))) { Merk("wochenplan"); Klick("zeile_aendern", ("zeile", new[] { "fels", "eis", "ausdauer", "kraft" }[_brav ? rest % 4 : Zufall(4)]), ("richtung", _brav || Zufall(5) > 0 ? 1 : -1)); return; }
        if (Werte["geht"]!.GetValue<bool>()) Klick("antwort", ("nr", 0));
    }
    /// <summary>So viele eigene Touren plant und geht er selbst.</summary>
    public int EigeneHoechstens { get; set; } public int Eigene { get; private set; } public int EigeneOben { get; private set; }
    private void Eigenziel()
    {
        var zeilen = L("zeilen").Where(z => z!["frei"]!.GetValue<bool>()).Select(z => z!["id"]!.GetValue<string>()).ToList(); if (_gesucht++ < 5 || _brav && _gesucht < 60 && Lehre!["text"]!.GetValue<string>().Length > 0) { Klick("zeile_aendern", ("zeile", zeilen[Zufall(zeilen.Count)]), ("richtung", Zufall(2) * 2 - 1)); return; }
        _gesucht = 0; Merk("eigene geplant"); if (!_brav && Zufall(6) == 0) { Klick("zurueck"); return; } Klick("weiter");
    }
    /// <summary>Welche Auswahl er mit 14 trifft, das wievielte Ziel der Reihe nach. Ohne Angabe würfelt er.</summary>
    public int Wahl { get; set; } = -1;
    /// <summary>Nur diese feste Tour, alle anderen überspringt er.</summary>
    /// <summary>Er will hoch hinaus: Talent, jeden freien Tag trainieren und so oft wie möglich los. Damit kommt er mit 16 zur Prüfung.</summary>
    public bool Stark { get; set; }
    public string Nur { get; set; } = "";
    private int _gesucht, _probe, _wartet;
    /// <summary>Mit 14 sucht man Berg und Route selbst aus, mit den Pfeilen.</summary>
    private void Ziel()
    {
        if (Kern.Kindheit!.Lehrtour is null) { Eigenziel(); return; }
        var zeilen = L("zeilen").Where(z => z!["frei"]!.GetValue<bool>()).Select(z => z!["id"]!.GetValue<string>()).ToList(); int soll = Wahl >= 0 ? Wahl : Zufall(6);
        if (Wahl >= 0) { var alle = Kern.Kindheit!.ZurAuswahl; string route = alle[Wahl % alle.Count].Route, karte = alle[Wahl % alle.Count].Karte; for (int i = 0; i < 60 && Kern.Werte.GeplanteRoute != route; i++) Klick("zeile_aendern", ("zeile", zeilen.Contains("gebiet") && Kern.Werte.Berg3D!.Gegend != karte ? "gebiet" : i % 4 == 3 ? "berg" : "route"), ("richtung", 1)); Ist.Gleich(route, Kern.Werte.GeplanteRoute, "dieses Ziel lässt sich mit den Pfeilen einstellen"); }
        else if (_gesucht++ < 4 && zeilen.Count > 0) { Klick("zeile_aendern", ("zeile", zeilen[Zufall(zeilen.Count)]), ("richtung", Zufall(2) * 2 - 1)); return; }
        _gesucht = 0; Merk("route"); if (!_brav && Zufall(5) == 0) { Klick("zurueck"); return; } Klick("weiter");
    }
    private void Packe()
    {
        var sp = L("spalten"); if (Lehre?["zeigt"]!.GetValue<string>() == "spalten") { int von = Enumerable.Range(0, sp.Count - 1).MaxBy(i => sp[i]!["teile"]!.AsArray().Count); Merk("verschieben"); Klick("verschieben", ("von", von), ("teil", 0), ("nach", (von + 1) % (sp.Count - 1))); return; }
        if (Lehre?["text"]!.GetValue<string>().Length > 0 && Kern.Kindheit!.Lehrtour is null) { Merk("zu lang"); Klick("zurueck"); return; }
        if (!_brav && Zufall(6) == 0) { Klick(Zufall(2) == 0 ? "neu_packen" : "zurueck"); return; } Merk("los"); Klick("los");
    }
    /// <summary>Das Band ist weg: alte Linie weg, selbst ein Feld weiterzeichnen, den Rest fertig machen lassen, nehmen.</summary>
    private void Zeichne()
    {
        if (!_brav && Zufall(8) == 0) { Klick("zurueck"); return; }
        switch (Lehre?["zeigt"]!.GetValue<string>())
        {
            case "loeschen": Merk("loeschen"); Klick("loeschen"); break;
            case "ansicht":
                var q = Kern.Werte.Berg3D!; Ist.Wahr(Kern.Ansicht.Oeffne(q), "die Karte ist offen"); var bild = Kern.Ansicht.Bild(Seitennamen.Linie, q, null); var ringe = bild["ringe"]!.AsArray().Select(x => x!.GetValue<int>()).Where(f => !Kern.Kindheit!.Lehrtour!.Gesperrt.Contains(f)).ToList(); Ist.Wahr(ringe.Count > 0, "kein Feld zum Weiterzeichnen"); int hoch = ringe.OrderBy(f => Math.Max(Kern.Gelaende!.Fels[f], Kern.Gelaende.Eis[f])).ThenByDescending(f => Kern.Gelaende!.Z[f]).ElementAt(_probe++ % ringe.Count);
                Merk("gezeichnet"); Klick(Seitennamen.Berg3D, "feld", ("seite", Seitennamen.Linie), ("feld", (double)(_brav ? hoch : ringe[Zufall(ringe.Count)]))); Hole(); break;
            case "undo": Klick("schritt_zurueck"); break;
            case "fertig": Klick("zu_ende"); break;
            case "planen": Merk(Kern.Kindheit!.Lehrtour!.Plan.Id == "18" ? "erste neue Route" : "neue Linie"); if (Kern.Kindheit.Lehrtour.Plan.Id == "18") _aus?.WriteLine("  [linie] " + Werte["titel"] + " " + Werte["zeilen"]!.ToJsonString() + Werte["wert"]!.ToJsonString() + " Vorschläge " + L("vorschlaege").Count + " " + Werte["meinung"]); Klick("planen"); break;
            default: Klick("zurueck"); break;
        }
    }
    private void Merk(string was) => Gemacht.Add($"{Hier}/{was}");
    private void Berg()
    {
        // Auf jeder festen Tour kommen sie wirklich oben an, wenn sie nicht umkehren, und bis 13 sind sie am selben Tag wieder unten
        if (Kern.Kindheit?.Lehrtour is { Jetzt: { }  lj, Plan.Frei: false } lt && Kern.Bergtour is { } bt) { var g = bt.Gruppen[0]; Ist.Wahr(bt.Gruppen.Count == 1 && g.Lebende.Count() == g.Leute.Count, "alle sind zusammen und leben"); foreach (var mensch in g.Leute) Ist.Wahr(Koerperregeln.Schlimmste(mensch.Koerper) <= Stufe.Leicht, $"Tour {lt.Plan.Id}: höchstens leicht verletzt"); if (lj.Wo == Lektionsort.Oben) Ist.Wahr(g.WarOben, $"Tour {lt.Plan.Id}: oben, aber nicht am Ziel"); if (lt.Plan.Alter < 14) Ist.Gleich(g.Beginn.Date, g.Jetzt.Date, $"Tour {lt.Plan.Id}, {lj.Id}: am selben Tag"); }
        if (Lehre is { } l && l["wartet"]!.GetValue<bool>()) { Ist.Wahr(L("wahl").All(w => !w!["geht"]!.GetValue<bool>()), "erst drehen"); Merk("gedreht"); Klick(Seitennamen.Lehre, "gedreht"); return; }
        if (!_brav) { if (Zufall(60) == 0 && Lehre is not null) { Klick(Seitennamen.Lehre, "ueberspringen"); return; } if (Zufall(12) == 0) { Klick(new[] { "ich", "ganze_tour", "rucksaecke", "menue", "umplanen", "seite" }[Zufall(5)]); return; } }
        var wahl = L("wahl").Where(w => w!["geht"]!.GetValue<bool>()).ToList(); Ist.Wahr(wahl.Count > 0, "kein Knopf auf der Seite, Sackgasse"); var x = _brav ? wahl.FirstOrDefault(w => w!["art"]!.GetValue<string>().Length == 0) ?? wahl[0]! : wahl[Zufall(wahl.Count)]!; Merk(Kern.Kindheit?.Lehrtour is { Jetzt: { } s } t ? $"{t.Plan.Id}_{s.Id}_{t.Knoepfe[x["nr"]!.GetValue<int>()].Id}" : x["name"]!.GetValue<string>()); Klick("wahl", ("nr", x["nr"]!.GetValue<int>()));
    }
    public void Dispose() { _s.Dispose(); try { Directory.Delete(_ordner, true); } catch (IOException) { } }

    /// <summary>Zum Ansehen und für viele Durchgänge.</summary>
    public static int Lauf(int ab, int zahl, string? region, bool brav, int laden, bool zeigen, string bis, TextWriter aus, string nur = "", int wahl = -1, bool stark = false, int eigene = 0)
    {
        int fehler = 0; for (int nr = ab; nr < ab + zahl; nr++)
        {
            GanzeKindheit? g = null; string r = region ?? new[] { "Bayern", "Österreich", "Schweiz", "Norditalien", "Französische Alpen", "Rockies", "Kalifornien" }[nr % 7]; var uhr = Stopwatch.StartNew();
            try { g = new GanzeKindheit(nr, brav, zeigen ? aus : null, nr % 2 == 0 ? "de" : "en") { EigeneHoechstens = eigene, Stark = stark, Nur = nur, Wahl = wahl < 0 ? -1 : wahl + nr - ab }; g.Spiele(r, laden, true, bis, nr / 7 % 2); aus.WriteLine($"ok {nr} {r} {uhr.Elapsed.TotalSeconds:0} s, {g.Klicks} Klicks, {g.Touren} Touren, eigene {g.Eigene} davon oben {g.EigeneOben}, Stand {g.Kern.Kindheit?.Stand}, {g.Geladen} mal geladen, längster {g.Laengster:0.00} s {g.LaengsterWas}"); }
            catch (Exception e) { fehler++; aus.WriteLine($"FEHLER {nr} {r}: {(e is PruefungFehlt ? e.Message[..Math.Min(e.Message.Length, 900)] : e.ToString())}\n   {g?.Weg[Math.Max(0, g.Weg.Length - 250)..]}"); } finally { g?.Dispose(); }
        }
        return fehler;
    }
}

internal sealed class Testspieler : IDisposable
{
    public readonly Spielkern Kern;
    public readonly List<JsonObject> Antworten = new();
    public Testspieler(string? ordner = null, long start = 1, string? wurzel = null)
    {
        Kern = new Spielkern(wurzel ?? Ort.Wurzel(), start, null, ordner);
        Kern.Starte();
        Kern.Bruecke.AnOberflaeche += t => Antworten.Add(JsonNode.Parse(t)!.AsObject());
    }
    public JsonObject Sende(string seite, string art, JsonObject? daten = null)
    {
        Antworten.Clear();
        Kern.Bruecke.VonOberflaeche(Bruecke.Nachricht(seite, art, daten ?? new JsonObject()));
        var f = Antworten.FirstOrDefault(a => a["seite"]!.GetValue<string>() == Bruecke.FehlerSeite);
        Ist.Wahr(f is null, $"{seite}/{art} {daten?.ToJsonString()} geht nicht: {f?["daten"]?["grund"]}");
        return (Antworten.LastOrDefault(a => a["seite"]!.GetValue<string>() == seite && seite != Seitennamen.Berg3D) ?? Antworten.LastOrDefault())?["daten"]!.AsObject() ?? new JsonObject();
    }
    public JsonObject Werte(string seite) => Sende(seite, "start_fragen");
    public void Dispose() => Kern.Dispose();
}
