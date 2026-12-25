using System.Diagnostics;
using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere.Leute;
using MountainMaster.Kern.Seiten;

namespace MountainMaster.Tests;

/// <summary>Spielt die Kindheit über die Brücke, so wie die Oberfläche es tut (WM-KIND). Er klickt nur, was auf der Seite steht und was der Mentor nicht versteckt.</summary>
public sealed class GanzeKindheit : IDisposable
{
    private readonly string _ordner; private readonly Random _r; private SeitenTests.Spieler _s; private readonly TextWriter? _aus; private readonly bool _brav;
    public string Seite { get; private set; } = Seitennamen.Start; public string? Drueber { get; private set; } public JsonObject Werte { get; private set; } = new(); public JsonObject? Lehre { get; private set; }
    public int Klicks { get; private set; } public int Geladen { get; private set; } public double Laengster { get; private set; } public string LaengsterWas { get; private set; } = ""; public string Weg { get; private set; } = ""; public int Touren { get; private set; }
    /// <summary>Alles, was wirklich mit einem Knopf gemacht wurde: Seite, Knopf und was dort stand.</summary>
    public List<string> Gemacht { get; } = new();
    public Spielkern Kern => _s.Kern; private string Hier => Drueber ?? Seite;

    /// <param name="brav">Er macht, worauf der Mentor zeigt. Sonst klickt er irgendetwas.</param>
    public GanzeKindheit(int nr, bool brav, TextWriter? aus = null, string sprache = "en") { _ordner = SeitenTests.NeuerOrdner(); _r = new Random(nr); _s = new SeitenTests.Spieler(_ordner, 1000 + nr); (_brav, _aus) = (brav, aus); if (sprache == "de") Kern.Texte.WaehleSprache("de"); Hole(); }
    private void Hole() { Werte = _s.Werte(Hier); Merke(); Pruefe(); }
    private void Merke() { foreach (var x in _s.Antworten.Where(x => x["seite"]!.GetValue<string>() == Seitennamen.Lehre && x["art"]!.GetValue<string>() == "zeigt")) Lehre = x["daten"]!.AsObject() is { } d && d["aktiv"]!.GetValue<bool>() ? d : null; }
    private void Pruefe()
    {
        string t = Werte.ToJsonString() + Lehre?.ToJsonString(); foreach (string x in new[] { "seite.", "szene.", "berg.", "koerper.", "karriere_", "entscheiden.", "NaN" }) Ist.Wahr(!t.Contains("\"" + x, StringComparison.Ordinal), $"{Hier}: ein Text fehlt, {x} {t[Math.Max(0, t.IndexOf("\"" + x, StringComparison.Ordinal))..][..Math.Min(80, t.Length - Math.Max(0, t.IndexOf("\"" + x, StringComparison.Ordinal)))]}");
        Ist.Wahr(!System.Text.RegularExpressions.Regex.IsMatch(t, "\\{[a-z_]+\\}"), $"{Hier}: eine Lücke ist leer geblieben");
        if (_aus is not null && Hier is Seitennamen.AmBerg or Seitennamen.Kindheit) _aus?.WriteLine($"  [{Hier}] {Werte["titel"]} | {(Hier == Seitennamen.AmBerg ? Werte["leiste"]!["datum"] + " " + Werte["leiste"]!["uhr"] + " " + Werte["leiste"]!["ort"] + " " + Werte["leiste"]!["wetter"] + " | " + Werte["text"] + " " + string.Join(" ", Werte["zitate"]!.AsArray().Select(z => z!["text"])) + " {" + string.Join(", ", Werte["leute"]!.AsArray().Select(l => l!["name"] + " " + l["text"])) + "}" : string.Join(" / ", Werte["text"]!.AsArray().Select(z => z!.GetValue<string>())))}");
    }
    public void Klick(string art, params (string, JsonNode)[] daten) => Klick(Hier, art, daten);
    public void Klick(string von, string art, params (string, JsonNode)[] daten)
    {
        var d = new JsonObject(); foreach (var (k, v) in daten) d[k] = v; Klicks++; Weg = Weg.Length > 4000 ? Weg[^3000..] : Weg; Weg += $" {von}/{art}{(d.Count > 0 ? d.ToJsonString() : "")}"; var uhr = Stopwatch.StartNew(); _s.Sende(von, art, d); var a = _s.Antworten.LastOrDefault(x => x["art"]!.GetValue<string>() == "werte" && x["seite"]!.GetValue<string>() == Hier)?["daten"]!.AsObject() ?? new JsonObject(); double t = uhr.Elapsed.TotalSeconds; if (t > Laengster) (Laengster, LaengsterWas) = (t, von + "/" + art + d.ToJsonString()); Merke();
        var zeige = _s.Antworten.Where(x => x["art"]!.GetValue<string>() == "zeige").Select(x => x["daten"]!.AsObject()).ToList(); foreach (var z in zeige) { if (z["ueber"]!.GetValue<bool>()) Drueber = z["seite"]!.GetValue<string>(); else { Seite = z["seite"]!.GetValue<string>(); Drueber = null; } }
        if (zeige.Count > 0) Hole(); else if (a.Count > 0) { Werte = a; Pruefe(); }
    }
    private int Zufall(int n) => _r.Next(n);
    private JsonArray L(string n) => Werte[n]!.AsArray();

    private void Lade()
    {
        string vorher = Werte.ToJsonString(), seite = Hier, lehre = Lehre?.ToJsonString() ?? ""; string sprache = Kern.Texte.Sprache; Ist.Wahr(Kern.Speichere(), "gespeichert"); _s.Dispose(); _s = new SeitenTests.Spieler(_ordner, 5); Kern.Texte.WaehleSprache(sprache); Drueber = null; Lehre = null; Seite = Seitennamen.Start; Hole(); Klick("laden"); Geladen++;
        Ist.Gleich(seite, Hier, "Laden zeigt die Seite von eben, " + Kern.SpielstandProblem); string nachher = Werte.ToJsonString(); int i = 0; while (i < Math.Min(vorher.Length, nachher.Length) && vorher[i] == nachher[i]) i++; Ist.Wahr(vorher == nachher, vorher == nachher ? "" : $"{seite}: nach dem Laden anders, vorher …{vorher[Math.Max(0, i - 60)..Math.Min(vorher.Length, i + 100)]}… nachher …{nachher[Math.Max(0, i - 60)..Math.Min(nachher.Length, i + 100)]}"); Ist.Gleich(lehre, Lehre?.ToJsonString() ?? "", "der Mentor sagt dasselbe");
    }

    /// <summary>Vom Start bis zum Rückblick.</summary>
    /// <param name="laden">So oft unter hundert Klicks wird gespeichert und neu geladen.</param>
    /// <param name="touren">Ja für alle festen Touren, nein überspringt er jede.</param>
    public void Spiele(string region, int laden = 0, bool touren = true, string bis = "", int ort = 0)
    {
        Klick("karriere"); Klick("kindheit"); var regionen = Kindheit.Regionen(Kern).Keys.ToList(); for (int i = 0; i < regionen.IndexOf(region); i++) Klick("zeile_aendern", ("zeile", "region"), ("richtung", 1)); for (int i = 0; i < ort; i++) Klick("zeile_aendern", ("zeile", "ort"), ("richtung", 1));
        while (Seite != Seitennamen.Kindheit) { if (!Werte["kann_weiter"]!.GetValue<bool>()) { Klick("wuerfeln"); continue; } Klick("weiter"); }
        for (int n = 0; n < 5000; n++)
        {
            if (Seite == Seitennamen.Kindheit && Drueber is null && Werte["art"]!.GetValue<string>() != "szene") return; if (bis.Length > 0 && Kern.Kindheit?.Jetzt?.Kennung == bis && Kern.Kindheit.Lehrtour is null) return; if (Zufall(100) < laden && Drueber is null) Lade(); Mach(touren);
        }
        Ist.Wahr(false, "nach 5000 Klicks nicht fertig");
    }
    private void Mach(bool touren)
    {
        switch (Hier)
        {
            case Seitennamen.Kindheit: { int zahl = L("antworten").Count; if (Werte["tour"]!.GetValue<bool>()) { if (touren) Touren++; Merk(touren ? "tour" : "ueberspringen"); Klick("antwort", ("nr", touren ? 0 : 1)); } else Klick("antwort", ("nr", _brav ? Math.Min(zahl - 1, Kern.Kindheit!.Jetzt!.Vorschlag) : Zufall(zahl))); break; }
            case Seitennamen.AmBerg: Berg(); break;
            case Seitennamen.Expedition: { var j = L("jetzt"); Ist.Wahr(j.Count > 0, "nichts zu tun auf der Seite der Tour"); int knopf = _brav ? 0 : Zufall(j[0]!["knoepfe"]!.AsArray().Count); Merk(Kern.Kindheit?.Lehrtour is { Jetzt: { } s } t ? $"{t.Plan.Id}_{s.Id}_{t.Knoepfe[knopf].Id}" : j[0]!["knoepfe"]![knopf]!.GetValue<string>()); Klick("jetzt", ("nr", 0), ("knopf", knopf)); break; }
            case Seitennamen.Planung: Klick("zurueck"); break;
            case Seitennamen.Bericht: Klick("neue_tour"); break;
            case Seitennamen.Blatt or Seitennamen.Profil or Seitennamen.Menue: Klick("schliessen"); break;
            case Seitennamen.Packliste when Kern.Werte.TourLaeuft: Klick("zurueck"); break;
            default: Ist.Wahr(false, "diese Seite kennt der Spieler nicht: " + Hier); break;
        }
    }
    private void Merk(string was) => Gemacht.Add($"{Hier}/{was}");
    private void Berg()
    {
        // Auf jeder festen Tour kommen sie wirklich oben an, wenn sie nicht umkehren, und bis 13 sind sie am selben Tag wieder unten
        if (Kern.Kindheit?.Lehrtour is { Jetzt: { } lj } lt && Kern.Bergtour is { } bt) { var g = bt.Gruppen[0]; Ist.Wahr(bt.Gruppen.Count == 1 && g.Lebende.Count() == g.Leute.Count, "alle sind zusammen und leben"); if (lj.Wo == Lektionsort.Oben) Ist.Wahr(g.WarOben, $"Tour {lt.Plan.Id}: oben, aber nicht am Ziel"); if (lt.Plan.Alter < 14) Ist.Gleich(g.Beginn.Date, g.Jetzt.Date, $"Tour {lt.Plan.Id}, {lj.Id}: am selben Tag"); }
        if (Lehre is { } l && l["wartet"]!.GetValue<bool>()) { Ist.Wahr(L("wahl").All(w => !w!["geht"]!.GetValue<bool>()), "erst drehen"); Merk("gedreht"); Klick(Seitennamen.Lehre, "gedreht"); return; }
        if (!_brav) { if (Zufall(60) == 0 && Lehre is not null) { Klick(Seitennamen.Lehre, "ueberspringen"); return; } if (Zufall(12) == 0) { Klick(new[] { "ich", "ganze_tour", "rucksaecke", "menue", "umplanen", "seite" }[Zufall(5)]); return; } }
        var wahl = L("wahl").Where(w => w!["geht"]!.GetValue<bool>()).ToList(); Ist.Wahr(wahl.Count > 0, "kein Knopf auf der Seite, Sackgasse"); var x = wahl[_brav ? 0 : Zufall(wahl.Count)]!; Merk(Kern.Kindheit?.Lehrtour is { Jetzt: { } s } t ? $"{t.Plan.Id}_{s.Id}_{t.Knoepfe[x["nr"]!.GetValue<int>()].Id}" : x["name"]!.GetValue<string>()); Klick("wahl", ("nr", x["nr"]!.GetValue<int>()));
    }
    public void Dispose() { _s.Dispose(); try { Directory.Delete(_ordner, true); } catch (IOException) { } }

    /// <summary>Zum Ansehen und für viele Durchgänge.</summary>
    public static int Lauf(int ab, int zahl, string? region, bool brav, int laden, bool zeigen, string bis, TextWriter aus)
    {
        int fehler = 0; for (int nr = ab; nr < ab + zahl; nr++)
        {
            GanzeKindheit? g = null; string r = region ?? new[] { "Bayern", "Österreich", "Schweiz", "Norditalien", "Französische Alpen", "Rockies", "Kalifornien" }[nr % 7]; var uhr = Stopwatch.StartNew();
            try { g = new GanzeKindheit(nr, brav, zeigen ? aus : null, nr % 2 == 0 ? "de" : "en"); g.Spiele(r, laden, true, bis, nr / 7 % 2); aus.WriteLine($"ok {nr} {r} {uhr.Elapsed.TotalSeconds:0} s, {g.Klicks} Klicks, {g.Touren} Touren, {g.Geladen} mal geladen, längster {g.Laengster:0.00} s {g.LaengsterWas}"); }
            catch (Exception e) { fehler++; aus.WriteLine($"FEHLER {nr} {r}: {(e is PruefungFehlt ? e.Message[..Math.Min(e.Message.Length, 900)] : e.ToString())}\n   {g?.Weg[Math.Max(0, g.Weg.Length - 250)..]}"); } finally { g?.Dispose(); }
        }
        return fehler;
    }
}
