using System.Text.Json.Nodes;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Seiten.Spiel;

// Der eigene Name für eine neue Route (SPIELTEST-2, Punkt 16): ein Arbeitsname beim Planen, nach der Erstbegehung die Frage mit drei Vorschlägen. Was nicht gelingt, bleibt ein Projekt
public sealed partial class Spielwerte
{
    public const int RoutennameHoechstens = 60;
    private static bool WirklichEigen(Planlinie p) => p.Eigene && p.Umgeht.Length == 0 && p.GleichWie.Length == 0;
    public static string SaubererName(string s) => new string(s.Where(c => !char.IsControl(c)).ToArray()).Trim() is var t && t.Length > RoutennameHoechstens ? t[..RoutennameHoechstens].Trim() : t;

    /// <summary>Am Ende der Tour: Eine eigene Linie bleibt unter den gemerkten, und wer sie als Erster ganz geklettert hat, darf ihr einen Namen geben.</summary>
    private void NachEigenerLinie(Tourbericht b)
    {
        _t.Taufhinweis = ""; if (Uebungstour || _t.OhneRoute || b.Linie is not { } l || !WirklichEigen(l) || l.Felder.Length < 2 || _kern.Gelaende is not { } g) return; if (!_z.Linien.Gemerkt.Any(x => SelbeLinie(x, l))) _z.Linien.Gemerkt.Add(l);
        bool lebt = !_kern.Koerper(_t.Ich).Tot, oben = b.Glied >= l.Felder.Length - 1 || Ex is { } x && x.Gipfel.Any(p => p.Leute.Contains(_t.Ich)); if (!lebt || !oben) return; var bekannt = Bekannte(Berg).Select(r => r.Id).ToHashSet(StringComparer.Ordinal); var weg = l.Felder.Skip(l.Zustieg).ToArray();
        b.Erste = Neuheit.Klettert(g, weg) && Neuheit.NeueFelder(g, weg, r => bekannt.Contains(r.Id)) >= _kern.Linienplaner.Regeln.NeuAb; if (b.Erste) WuerfleRoutennamen();
    }
    private static bool SelbeLinie(Planlinie a, Planlinie b) => a.Gegend == b.Gegend && a.Ziel == b.Ziel && a.Route == b.Route && a.Felder.AsSpan().SequenceEqual(b.Felder);

    /// <summary>Drei neue Vorschläge. Sie hängen nur an der Welt, der Linie und daran, wie oft man gewürfelt hat, der Würfel des Spiels läuft dafür nicht weiter.</summary>
    public void WuerfleRoutennamen()
    {
        if (_t.Bericht is not { Erste: true, Linie: { } l } b || _kern.Gelaende is not { } g) return; b.Wurf++; var ich = K(_t.Ich); var weg = l.Felder.Skip(l.Zustieg).ToArray(); var v = _kern.Bergtour?.Verlauf; string Nach(Kletterer k) => k.Nachname.Length > 0 ? k.Nachname : k.Vorname;
        var andere = _t.Leute.Where(n => n != _t.Ich).Select(n => _kern.Kartei.Finde(n)).OfType<Kletterer>().ToArray(); bool sturm = false; if (_kern.Welt is { } w) for (var tag = _t.Beginn; tag <= b.Tag && !sturm; tag = tag.AddDays(1)) sturm = w.WetterAn(weg[^1], tag, 12).Wind >= Windstufe.Sturm;
        var x = new Namenslage(ich.Land, _z.Jahr, new[] { "nord", "ost", "sued", "west" }[weg.Where(f => g.Art[f] == Gelaende.Klettern).DefaultIfEmpty(weg[^1]).GroupBy(f => (g.Richtung[f] * 2 + 45) % 360 / 90).OrderByDescending(s => s.Count()).ThenBy(s => s.Key).First().Key], Routennamen.Form(g, weg), Wandziel, Nach(ich),
            andere.Where(k => !_kern.Koerper(k.Nummer).Tot).Select(Nach).ToArray(), andere.Where(k => _kern.Koerper(k.Nummer).Tot).Select(Nach).ToArray(), Ortsname(ich.Heimat), sturm, v?.Vorfaelle.Any(f => f.Grund != Bewegung.Sturzgrund.Keiner) == true, v?.Rasten.Any(r => r.Biwak) == true, ich.Eigenschaften.Select(n => _kern.Eigenschaften[n].Code).ToHashSet());
        long saat = _z.Weltsaat; foreach (int f in weg) saat = (saat * 31 + f) % int.MaxValue; var alt = b.Vorschlaege.ToHashSet(StringComparer.Ordinal); var neu = Routennamen.Vorschlaege(x, saat + 7919L * b.Wurf, 3, n => alt.Contains(n) || NameVergeben(n, l)); if (neu.Count > 0) b.Vorschlaege = neu.ToList();
    }
    /// <summary>Kein Name zweimal am selben Berg, weder der einer bekannten noch der einer eigenen Route.</summary>
    private bool NameVergeben(string name, Planlinie l)
    {
        bool Gleich(string n) => string.Equals(n, name, StringComparison.OrdinalIgnoreCase); return Berg.Routen.Any(r => Gleich(r.Name) || Gleich(Routenname(r.Id) ?? "")) || _z.Linien.Gemerkt.Any(x => x.Ziel == l.Ziel && !SelbeLinie(x, l) && Gleich(x.Name));
    }
    public void TaufeRoute(string name)
    {
        if (_t.Bericht is not { Erste: true, Linie: { } l }) return; name = SaubererName(name); _t.Taufhinweis = ""; if (name.Length == 0) return; if (NameVergeben(name, l)) { _t.Taufhinweis = Fmt.Fest(() => T("seite.bericht_name_vergeben")); return; }
        l.Name = name; foreach (var x in _z.Linien.Gemerkt.Append(_z.Linien.Gewaehlt).OfType<Planlinie>().Where(x => SelbeLinie(x, l))) x.Name = name; foreach (var z in _t.Zeilen ?? new()) if (z[2] == Eigenart) z[1] = name;
    }
    public string Bergname(string gebiet, string berg) => _ziele?.Gebiete.FirstOrDefault(g => g.Karte == gebiet)?.Berge.FirstOrDefault(b => b.Id == berg) is { } b ? _kern.Bergnamen.Ort(gebiet, b.Name, Englisch) : "";
    public (string Name, string Ort) Standtitel
    {
        get
        {
            if (_kern.Karrierewelt is { } kw && Kind is null) return kw.Bestand.Finde(kw.Spieler) is { } ich ? (ich.Name, Fmt.Tag(kw.Heute)) : ("", ""); if (Kind is { } k) return (_kern.Kartei.Finde(k.Spieler)?.Name ?? "", Ortsname(_kern.Kartei.Finde(k.Spieler)?.Heimat ?? "")); if (_ziele is null || _z.Teams.Count == 0 || _z.Teams[0].Leute.Count == 0) return ("", ""); string name = _kern.Kartei.Finde(_t.Laeuft || _t.Bericht is not null ? _t.Ich : _z.Teams[0].Leute[0])?.Name ?? "";
            return (name, IstAbenteuer ? Abenteuertitel : _ziele.Gebiete.FirstOrDefault(g => g.Karte == _z.Gebiet)?.Berge.FirstOrDefault(b => b.Id == _z.Berg) is { } b ? Bergname(b) : "");
        }
    }
    private JsonObject Taufe() => _t.Bericht is not { Erste: true, Linie: { } l } b ? new JsonObject() : new JsonObject { ["frage"] = T("seite.bericht_name_frage"), ["name"] = l.Name, ["hinweis"] = Fmt.Lies(_t.Taufhinweis), ["vorschlaege"] = Texteliste(b.Vorschlaege) };
}
