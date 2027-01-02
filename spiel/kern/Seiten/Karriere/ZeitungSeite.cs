using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>Mountain News, die Zeitung der Szene mit allen alten Ausgaben (oberflaeche/newspaper.png, P194, P327, Anfrage 45). Namen und Berge lassen sich anklicken.</summary>
public sealed class ZeitungSeite : Lebensseite
{
    private (int Jahr, int Monat) _offen; private int _jahr; private string _suche = "";
    internal ZeitungSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Zeitung, "News, die Zeitung (P194)",
        new Angabe("blatt", Typ.Objekt, "die Ausgabe: name, jahr, monat, gross (die Aufmacher, je titel und teile) und rubriken (je titel und zeilen, je tag und teile). teile sind Stücke eines Satzes, je text, wer oder ziel (wohin ein Klick führt) und ich"))
    {
        Auswahl("leute", "Jemanden in der Zeitung anklicken (Antwort zeige)", d => { A.Zeige(Nr(Zahl(d, "nr"))); return Karriereseitennamen.Leute; }, new Angabe("nr", Typ.Zahl, "Nummer der Person"));
        Auswahl("berg", "Einen Berg in der Zeitung anklicken (Antwort zeige)", d => { string ziel = Text(d, "ziel"); if (K.Regeln.Berge.Finde(ziel) is null) return null; A.Berg = ziel; A.BergVon = Name; return Karriereseitennamen.Berg; }, new Angabe("ziel", Typ.Text, "Kennung des Bergs"));
    }
    protected override string Titel => T("karriere_zeitung.titel");
    protected override string? Zurueck => Karriereseitennamen.Welt;
    protected override string Menuepunkt => Karriereseitennamen.Welt;
    protected override void Suche(string text) => _suche = text;

    /// <summary>In welcher Rubrik eine Meldung steht, in dieser Reihenfolge.</summary>
    private static readonly (string Rubrik, Newsart[] Arten)[] Rubriken =
    {
        ("erste", new[] { Newsart.Rekord, Newsart.Berichtigung, Newsart.Gefunden }), ("expeditionen", new[] { Newsart.Expedition }), ("touren", new[] { Newsart.Tour }), ("unglueck", new[] { Newsart.Vermisst, Newsart.Unglueck, Newsart.Gestorben }),
        ("leute", new[] { Newsart.Aufgehoert, Newsart.Comeback, Newsart.Neuling, Newsart.Ehrung, Newsart.Privat, Newsart.Streit }), ("buecher", new[] { Newsart.Buch }), ("welt", new[] { Newsart.Land, Newsart.Ausruestung, Newsart.Medizin }),
    };
    private Zeitungsausgabe? Ausgabe => K.Ruhm.Zeitung.FirstOrDefault(z => (z.Jahr, z.Monat) == _offen) ?? K.Ruhm.Zeitung.LastOrDefault();
    private int Jahr => _jahr > 0 ? _jahr : Ausgabe?.Jahr ?? K.Heute.Year;
    private bool Dabei(Zeitungsausgabe z) => z.Meldungen.Any(m => m.Wer.Contains(Ich));
    /// <summary>Unter den Rekorden gibt es nicht nur erste Male. Die Überschrift sagt dasselbe wie der Satz darunter.</summary>
    private static string Kopfart(Zeitungsmeldung m) => m.Text.Schluessel switch { "karriere_ruhm.news_schnellste" => "zeit", "karriere_ruhm.news_hoechsterpunkt" => "hoeher", "karriere_ruhm.news_juengster" or "karriere_ruhm.news_aeltester" => "alter", var s when s.StartsWith("karriere_ruhm.news_liste_", StringComparison.Ordinal) => "liste", _ => m.Art.ToString().ToLowerInvariant() };
    private string Kopf(Zeitungsmeldung m) => T("karriere_zeitung.kopf_" + Kopfart(m) + (m.Ziel.Length > 0 ? "_berg" : ""), ("berg", m.Ziel.Length > 0 ? Bergname(m.Ziel) : ""));

    protected override IEnumerable<Block> Bloecke()
    {
        var jahre = K.Ruhm.Zeitung.Select(z => z.Jahr).Distinct().ToArray(); var l = K.Ruhm.Zeitung.Where(z => _suche.Length >= 2 ? z.Meldungen.Any(m => Satz(m.Text).Contains(_suche, StringComparison.OrdinalIgnoreCase)) : z.Jahr == Jahr).Reverse().ToArray(); var offen = Ausgabe; var z = new List<Blattzeile>();
        if (_suche.Length < 2 && jahre.Length > 0) z.Add(new(T("karriere_zeitung.jahr"), Jahr.ToString(System.Globalization.CultureInfo.InvariantCulture)) { Id = "jahr", Pfeile = r => { int i = Array.IndexOf(jahre, Jahr); _jahr = jahre[r >= SeitenHilfe.Stelle ? r - SeitenHilfe.Stelle : Math.Clamp(i + Math.Sign(r), 0, jahre.Length - 1)]; }, Liste = jahre.Select(j => j.ToString(System.Globalization.CultureInfo.InvariantCulture)).ToArray(), Stelle = Array.IndexOf(jahre, Jahr) });
        foreach (var a in l) { var kopf = a.Meldungen.FirstOrDefault(m => _suche.Length >= 2 && Satz(m.Text).Contains(_suche, StringComparison.OrdinalIgnoreCase)) ?? a.Meldungen.FirstOrDefault(); z.Add(new Blattzeile(_suche.Length >= 2 ? F.MonatJahr(a.Monat, a.Jahr) : F.Monat(a.Monat), Dabei(a) ? T("karriere_zeitung.du") : "", "achtung2") { Unten = kopf is null ? "" : Kopf(kopf), Klick = Zeigt($"ausgabe{a.Jahr}_{a.Monat}", "", () => _offen = (a.Jahr, a.Monat), a == offen) }); }
        if (l.Length == 0) z.Add(new(T(_suche.Length >= 2 ? "karriere_zeitung.nichts_gefunden" : "karriere_zeitung.noch_keine"), "")); yield return new Block("ausgaben", T("karriere_zeitung.suchen"), "rechts", false, z) { Suche = _suche };
    }

    /// <summary>Zerlegt einen Satz an den Namen und Bergen, die darin vorkommen.</summary>
    private JsonArray Teile(Zeitungsmeldung m)
    {
        string satz = Satz(m.Text); var ziele = (m.Ziele.Count > 0 ? m.Ziele : new[] { m.Ziel }).Where(z => z.Length > 0); var worte = new List<(string Wort, int Wer, string Ziel)>(); foreach (int w in m.Wer) if (K.Bestand.Finde(w)?.Kletterer is { } k) { worte.Add((k.Name, w, "")); if (k.Nachname.Length > 0) worte.Add((k.Nachname, w, "")); } foreach (string z in ziele) { worte.Add((Bergname(z), 0, z)); worte.Add((Kern.Texte.Name(K.Regeln.Berge[z].Name), 0, z)); }
        var aus = new JsonArray(); int ab = 0; void Rein(string t, int wer, string ziel) { if (t.Length > 0) aus.Add(new JsonObject { ["text"] = t, ["wer"] = wer, ["ziel"] = ziel, ["ich"] = wer == Ich && wer > 0 }); }
        while (ab < satz.Length)
        {
            var (stelle, wort) = (satz.Length, ("", 0, "")); foreach (var w in worte) { int i = w.Wort.Length < 2 ? -1 : satz.IndexOf(w.Wort, ab, StringComparison.Ordinal); if (i >= 0 && (i < stelle || i == stelle && w.Wort.Length > wort.Item1.Length)) (stelle, wort) = (i, w); }
            Rein(satz[ab..stelle], 0, ""); if (stelle == satz.Length) break; Rein(wort.Item1, wort.Item2, wort.Item3); ab = stelle + wort.Item1.Length;
        }
        return aus;
    }

    protected override void Mehr(JsonObject o)
    {
        if (Ausgabe is not { } a) { o["blatt"] = new JsonObject(); return; } var gross = a.Meldungen.Where(m => m.Gross).ToArray(); var klein = a.Meldungen.Where(m => !m.Gross).ToArray();
        o["blatt"] = new JsonObject
        {
            ["name"] = T("karriere_zeitung.name"), ["jahr"] = a.Jahr.ToString(System.Globalization.CultureInfo.InvariantCulture), ["monat"] = F.Monat(a.Monat), ["gross"] = Liste(gross.Select(m => new JsonObject { ["titel"] = Kopf(m), ["teile"] = Teile(m) })),
            ["rubriken"] = Liste(Rubriken.Select(r => (r.Rubrik, M: klein.Where(m => r.Arten.Contains(m.Art)).OrderBy(m => m.Tag).ToArray())).Where(x => x.M.Length > 0).Select(x => new JsonObject { ["titel"] = T("karriere_zeitung.rubrik_" + x.Rubrik), ["zeilen"] = Liste(x.M.Select(m => new JsonObject { ["tag"] = F.TagMonat(m.Tag), ["teile"] = Teile(m) })) })),
        };
    }
}
