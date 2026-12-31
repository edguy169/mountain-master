using System.Text.Json;

namespace MountainMaster.Kern.Linien;

/// <summary>Was man über eine neue Route und die Leute darauf weiß, bevor sie einen Namen bekommt.</summary>
/// <param name="Land">Land des Ersten, danach geht die Sprache.</param>
/// <param name="Seite">nord, ost, sued oder west, leer wenn man es nicht weiß.</param>
/// <param name="Form">Eine der Formen aus routennamen.json, sonst route.</param>
/// <param name="BigWall">Eine steile Felswand. Dort heißen Routen schon früh so, wie es einem einfällt.</param>
public sealed record Namenslage(string Land, int Jahr, string Seite, string Form, bool BigWall, string Ich, IReadOnlyList<string> Partner, IReadOnlyList<string> Tote, string Heimat, bool Sturm = false, bool Sturz = false, bool Biwak = false, IReadOnlyCollection<string>? Eigenschaften = null);

/// <summary>
/// Wie neue Routen heißen (SPIELTEST-2, Punkt 16), dasselbe für den Spieler und für alle anderen: nach der Lage, nach einer Person, nach der Heimat, nach dem, was unterwegs war, oder frei erfunden.
/// Am Berg gibt es bis 1979 nur Lage und Person, an steilen Felswänden und ab 1980 alles. Wer gelassen ist, nimmt gern einen freien Namen, wer ehrgeizig oder stolz ist, den eigenen, wer zurückhaltend oder bescheiden ist, die Lage.
/// </summary>
public static class Routennamen
{
    private const int UeberallFreiAb = 1980;
    private sealed record Sprache(string Lage, IReadOnlyDictionary<string, string> Seite, IReadOnlyDictionary<string, string> Form, string Person, string Zwei, string Gedenken, string Heimat, string[] Sturm, string[] Sturz, string[] Biwak, string[] Frei);
    private static readonly Lazy<(IReadOnlyDictionary<string, string> Laender, IReadOnlyDictionary<string, Sprache> Sprachen)> Daten = new(Lies);

    private static (IReadOnlyDictionary<string, string>, IReadOnlyDictionary<string, Sprache>) Lies()
    {
        var asm = typeof(Routennamen).Assembly; using var s = asm.GetManifestResourceStream(asm.GetManifestResourceNames().Single(n => n.EndsWith(".routennamen.json", StringComparison.Ordinal)))!; using var d = JsonDocument.Parse(s);
        static Dictionary<string, string> D(JsonElement e) => e.EnumerateObject().ToDictionary(x => x.Name, x => x.Value.GetString()!, StringComparer.Ordinal);
        return (D(d.RootElement.GetProperty("laender")), d.RootElement.GetProperty("sprachen").EnumerateObject().ToDictionary(x => x.Name, x =>
        {
            string T(string n) => x.Value.GetProperty(n).GetString()!; string[] L(string n) => x.Value.GetProperty(n).EnumerateArray().Select(y => y.GetString()!).ToArray();
            return new Sprache(T("lage"), D(x.Value.GetProperty("seite")), D(x.Value.GetProperty("form")), T("person"), T("zwei"), T("gedenken"), T("heimat"), L("sturm"), L("sturz"), L("biwak"), L("frei"));
        }, StringComparer.Ordinal));
    }

    /// <summary>Welche Form zu den Bausteinen einer Linie passt: die häufigste besondere, sonst Wand oder einfach Route.</summary>
    public static string Form(Welt.Gelaende g, IEnumerable<int> felder)
    {
        var klettern = felder.Where(f => g.Art[f] == Welt.Gelaende.Klettern).ToArray(); if (klettern.Length == 0) return "route";
        return klettern.Select(f => g.Bausteine[g.Baustein[f]] switch { "Felsgrat" or "Firngrat" => "grat", "Riss" => "riss", "Kamin" => "kamin", "Verschneidung" => "verschneidung", "Dach und Überhang" => "dach", "Rinne" => "rinne", "Eiswand" => "eis", "Platte" => "platte", "Steile Wand" => "wand", _ => "" })
            .Where(x => x.Length > 0).GroupBy(x => x).OrderByDescending(x => x.Count()).ThenBy(x => x.Key, StringComparer.Ordinal).FirstOrDefault()?.Key ?? "route";
    }

    /// <summary>Einige verschiedene Namen, der passendste zuerst. Keiner davon gehört schon einer anderen Route am Berg.</summary>
    /// <param name="saat">Dieselbe Zahl gibt dieselben Namen.</param>
    public static IReadOnlyList<string> Vorschlaege(Namenslage x, long saat, int zahl, Func<string, bool> vergeben)
    {
        var (laender, sprachen) = Daten.Value; var s = sprachen[laender.GetValueOrDefault(x.Land, "en")]; var z = new Zufall(saat); bool Ist(params string[] codes) => x.Eigenschaften is { } e && codes.Any(e.Contains);
        T Eins<T>(IReadOnlyList<T> l) => l[(int)z.RandInt(0, l.Count - 1)]; List<T> Gemischt<T>(IEnumerable<T> l) { var a = l.ToList(); for (int i = a.Count - 1; i > 0; i--) { int j = (int)z.RandInt(0, i); (a[i], a[j]) = (a[j], a[i]); } return a; }
        string form = s.Form.GetValueOrDefault(x.Form, s.Form["route"]); bool vorn = s.Lage.StartsWith("{seite}", StringComparison.Ordinal);
        var lage = new List<string>(); foreach (string f in new[] { form, s.Form["route"] }.Distinct()) if (s.Seite.TryGetValue(x.Seite, out var seite)) lage.Add(s.Lage.Replace("{seite}", seite).Replace("{form}", f)); if (x.Form != "route" && !(vorn && !s.Lage.Contains(' '))) lage.Add(form);
        var ich = x.Ich.Length > 0 ? new List<string> { s.Person.Replace("{name}", x.Ich) } : new(); var andere = x.Partner.Where(p => p.Length > 0 && p != x.Ich).Distinct().ToArray();
        var person = x.Tote.Where(t => t.Length > 0).Distinct().Select(t => s.Gedenken.Replace("{name}", t)).ToList(); if (andere.Length > 0) { person.Add(s.Person.Replace("{name}", Eins(andere))); if (x.Ich.Length > 0) person.Add(s.Zwei.Replace("{eins}", x.Ich).Replace("{zwei}", Eins(andere))); } if (person.Count == 0) person.AddRange(ich);
        var arten = new List<List<string>> { lage, person };
        if (x.BigWall || x.Jahr >= UeberallFreiAb)
        {
            arten.Add(Gemischt(s.Frei)); if (x.Heimat.Length > 0) arten.Add(new() { s.Heimat.Replace("{ort}", x.Heimat) });
            var war = new List<string>(); if (x.Sturm) war.AddRange(s.Sturm); if (x.Sturz) war.AddRange(s.Sturz); if (x.Biwak) war.AddRange(s.Biwak); if (war.Count > 0) arten.Add(Gemischt(war));
        }
        // Der Charakter sagt, was zuerst kommt, danach geht es reihum durch alle Arten
        List<string>? zuerst = Ist("AMBITIOUS", "PROUD") ? ich : Ist("RESERVED", "HUMBLE") ? lage : Ist("EASYGOING") && (x.BigWall || x.Jahr >= UeberallFreiAb) ? arten[2] : null;
        arten = Gemischt(arten); if (zuerst is not null) { arten.Remove(zuerst); arten.Insert(0, zuerst); } if (!arten.Contains(ich)) arten.Add(ich); if (!arten.Contains(lage)) arten.Add(lage);
        var aus = new List<string>(); for (int i = 0; aus.Count < zahl && arten.Any(a => a.Count > i); i++) foreach (var a in arten) if (i < a.Count && aus.Count < zahl && !aus.Contains(a[i]) && !vergeben(a[i])) aus.Add(a[i]);
        return aus;
    }
}
