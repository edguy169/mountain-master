using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Ruhm;

// Stellen am Berg, die nach Menschen heißen (Merkliste 54)
public sealed partial class Ruhmthema
{
    /// <summary>Wie eine Stelle seit 1963 heißt, nach Karte und Nummer des Orts: der Nachname, leer, wenn sie nie einen bekommen soll.</summary>
    private readonly SortedDictionary<string, string> _stellen = new(StringComparer.Ordinal); private readonly Dictionary<string, string> _vonFrueher = new(StringComparer.Ordinal);
    private static string Zwei(Ortsname n) => Texte.Zweisprachig(n.De, n.En);
    private static string Key(Stellennamen.Stelle s) => s.Karte + "|" + s.Ort.ToString(CultureInfo.InvariantCulture);
    private string Nachname(int wer) => K.Bestand.Finde(wer)?.Kletterer is not { } k ? "" : k.Nachname.Length > 0 ? k.Nachname : k.Vorname;

    private void VerbindeStellen()
    {
        Auf<RouteEroeffnet>(NachErsterBegehung);
        K.Fragen.BeiAntwort("ruhm/stelle", (q, wahl) =>
        {
            var a = q.Angabe.Split('\n'); if (_stellen.ContainsKey(a[0]) || Stelle(a[0]) is not { } s) return; string name = a[2 + wahl]; if (name.Length == 0) { _stellen[a[0]] = ""; return; } Heisst(s, name, K.Spieler, a[1]);
        });
    }
    private Stellennamen.Stelle? Stelle(string key) { int i = key.LastIndexOf('|'); int nr = int.Parse(key[(i + 1)..], CultureInfo.InvariantCulture); return K.Kern.Stellennamen.Auf(key[..i]).FirstOrDefault(s => s.Ort == nr); }

    /// <summary>
    /// Wer als Erster durch eine Stelle klettert, nach dem heißt sie, nicht nach dem Erstbesteiger des Bergs: wer dort vorstieg, sonst der Leiter. Höchstens eine je neuer Route, die schwerste, meist ist das die Schlüsselstelle.
    /// </summary>
    private void NachErsterBegehung(RouteEroeffnet m)
    {
        string karte = K.Zeit.KarteVon(m.Ziel); if (karte.Length == 0 || m.Leute.Count == 0) return; var frei = K.Kern.Stellennamen.Auf(karte).Where(s => s.Frei && s.Feld >= 0 && !_stellen.ContainsKey(Key(s))).ToArray(); if (frei.Length == 0) return;
        var schon = K.Fern.Begangene(karte).Select(r => r.Route).Where(r => r != m.Route).ToArray(); bool Durch(Stellennamen.Stelle s, string route) => s.Routen.Contains(route, StringComparer.Ordinal) || K.Fern.SchwereAn(karte, route, s.Feld) is not null;
        if (frei.Where(s => Durch(s, m.Route) && !schon.Any(r => Durch(s, r))).OrderByDescending(s => K.Fern.SchwereAn(karte, m.Route, s.Feld) ?? 0).ThenBy(s => s.Ort).FirstOrDefault() is not { } stelle) return; int feld = stelle.Feld;
        int vorn = K.Kern.Gelaende?.Ordner == karte && K.Kern.Bergtour?.Verlauf.Stuecke.FirstOrDefault(x => x.Geschafft && !x.Abwaerts && x.Felder.Contains(feld)) is { Leute.Length: > 0 } da ? da.Leute[0] : 0, leiter = K.Fahrten.Laufende(m.Leute[0])?.Leiter ?? 0;
        int wer = m.Leute.Contains(vorn) ? vorn : m.Leute.Contains(leiter) ? leiter : m.Leute[0]; if (wer == K.Spieler && K.SpielerLebt && K.Seiten.FragtSpieler) { FrageStelle(stelle, m); return; } if (Nachname(wer) is { Length: > 0 } name) Heisst(stelle, name, wer, m.Ziel);
    }
    private void Heisst(Stellennamen.Stelle s, string name, int wer, string ziel)
    {
        _stellen[Key(s)] = name; var n = s.Nach(name); Melden(Newsart.Tour, Ruhmtexte.Von("karriere_ruhm.news_stelle", ("stelle", Zwei(n)), ("ziel", Bergname(ziel)), ("wer", NameVon(wer))), ziel, new[] { wer }, Lebenswerk(wer), false);
    }
    /// <summary>Der Spieler bekommt den Namen vorgeschlagen und kann einen anderen nehmen: seinen, den eines Partners von dieser Tour oder keinen.</summary>
    private void FrageStelle(Stellennamen.Stelle s, RouteEroeffnet m)
    {
        var namen = m.Leute.OrderBy(w => w != K.Spieler).Select(Nachname).Where(n => n.Length > 0).Distinct(StringComparer.Ordinal).Take(3).ToList(); var da = s.NachLage;
        K.Fragen.Stelle("ruhm/stelle", TextRef.Von("karriere_ruhm.frage_stelle", ("ziel", K.Regeln.Berge[m.Ziel].Name), ("stelle", Texte.Zweisprachig(da.De, da.En.Length > 0 ? da.En : K.Kern.Bergnamen.Ort(s.Karte, s.Name, true)))), namen.Select(n => s.Nach(n)).Select(n => TextRef.Von("karriere_ruhm.stellenname", ("stelle", Zwei(n)))).Append(TextRef.Von("karriere_ruhm.stelle_ohne_namen")).ToArray(), 0, 0, K.Heute.AddDays(30), 0, 0, Key(s) + "\n" + m.Ziel + "\n" + string.Join('\n', namen) + "\n", Anhaltegrund.Einladung);
    }

    public string Stellenname(string karte, int ort)
    {
        if (K.Kern.Stellennamen.Auf(karte).FirstOrDefault(s => s.Ort == ort) is not { De.Length: > 0 } s) return ""; if (s.Ab == 0 || s.Ab >= Startregeln.ErstesJahr) return _stellen.GetValueOrDefault(Key(s)) ?? "";
        return _vonFrueher.TryGetValue(Key(s), out var schon) ? schon : _vonFrueher[Key(s)] = VonFrueher(s);
    }
    /// <summary>
    /// Vor 1963 benannt: Der Name kommt aus dem Spiel. Steht der, der die Route dort als Erster geklettert ist, in den Erfolgen bis 1962, heißt sie nach ihm. Sonst steht dort ein gewürfelter Name wie in der Berghistorie (P211).
    /// </summary>
    private string VonFrueher(Stellennamen.Stelle s)
    {
        var routen = s.Routen.ToHashSet(StringComparer.Ordinal); string land = "";
        foreach (var l in K.Regeln.Daten["erfolge_bis_1962"].GetProperty("leistungen").EnumerateArray())
        {
            if (!l.TryGetProperty("route_id", out var r) || r.ValueKind != JsonValueKind.String || !routen.Contains(r.GetString()!)) continue; if (l.GetProperty("jahr").GetInt32() != s.Ab || l.GetProperty("rekord").GetString() is not ("Erstbesteigung" or "Neue Route")) continue;
            foreach (var w in l.GetProperty("wer").EnumerateObject()) if (!w.Value.GetString()!.Contains("nicht oben", StringComparison.Ordinal)) return w.Name[(w.Name.LastIndexOf(' ') + 1)..];
        }
        foreach (var b in K.Regeln.Berge.Alle) if (K.Zeit.KarteVon(b.Id) == s.Karte) { land = b.Laender[0]; break; }
        var namen = K.Kern.Anlage.Namen; string code = namen.Laender.FirstOrDefault(l => Karriereland(l) == land) ?? "GERMAN"; long zahl = (long)(Fest("stelle/" + Key(s)) * 1e9); string ort = namen.Orte(code).FirstOrDefault() ?? "";
        for (int i = 0; ; i++) if (namen.Wuerfle(zahl + i, namen.Kultur(zahl, code, ort, s.Ab - 30), false, s.Ab - 30, code).Nachname is { Length: > 0 } n || i > 20 && (n = "Hill").Length > 0) return n;
    }
    private string Karriereland(string code) { try { return K.Regeln.LandDeutsch(code); } catch (KeyNotFoundException) { return ""; } }

    private void SchreibeStellen(JsonObject teil) { if (_stellen.Count > 0) { var o = new JsonObject(); foreach (var (k, v) in _stellen) o[k] = v; teil["stellen"] = o; } }
    private void LiesStellen(JsonObject teil) { _stellen.Clear(); _vonFrueher.Clear(); foreach (var (k, v) in teil["stellen"]?.AsObject() ?? new()) _stellen[k] = v!.GetValue<string>(); }
}
