using System.Globalization;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Ruhm;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>All climbers: alle mit Geburtsjahr, Land, größter Tour, was sie gerade machen und Lebenswerk, zum Suchen, Filtern und Sortieren (oberflaeche/all_climbers.png, P304).</summary>
public sealed class AlleSeite : Karriereseite
{
    private const string P = "karriere_alle.";
    private const int JeSeite = 100;
    private static readonly string[] Filter = { "alle", "aktiv", "aufgehoert", "tot", "hall", "bekannt" }, Spalten = { "name", "geboren", "land", "bekannt_fuer", "jetzt", "lebenswerk" };
    private string _nur = "alle", _suche = "", _land = "", _nach = "lebenswerk"; private bool _umgekehrt; private int _ab;

    internal AlleSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Alle, "All climbers, suchen, filtern und sortieren (P304)",
        new Angabe("filter", Typ.Liste, "die Knöpfe oben, je id, name und an"),
        new Angabe("land", Typ.Objekt, "die Wahl des Landes, " + SeitenHilfe.ZeilenText),
        new Angabe("suche", Typ.Text, "wonach gerade gesucht wird"),
        new Angabe("spalten", Typ.Liste, "je id, name, an (danach ist sortiert) und auf (ja, wenn das Kleinste oben steht)"),
        new Angabe("leute", Typ.Liste, "höchstens 100, je platz, id, name, stern (Hall of Fame), geboren, land, bekannt_fuer, jetzt, farbe (ok, leise oder leer), lebenswerk und ich"),
        new Angabe("ich", Typ.Objekt, "die eigene Zeile, steht immer unten, leer wenn sie schon in der Liste steht"),
        new Angabe("zahl", Typ.Text, "welche davon zu sehen sind, fertiger Text, leer wenn es alle sind"),
        new Angabe("vorher", Typ.Wahrheit, "ja, wenn es davor noch welche gibt"),
        new Angabe("nachher", Typ.Wahrheit, "ja, wenn danach noch welche kommen"))
    {
        Auswahl("filtern", "Everyone, Climbing, Retired, Dead, Hall of Fame oder People I know (Antwort werte)", d => { if (Filter.Contains(Text(d, "nur"))) (_nur, _ab) = (Text(d, "nur"), 0); return null; }, new Angabe("nur", Typ.Text, "alle, aktiv, aufgehoert, tot, hall oder bekannt"));
        Auswahl("suchen", "Find a climber (Antwort werte)", d => { (_suche, _ab) = (Text(d, "text").Trim(), 0); return null; }, new Angabe("text", Typ.Text, "was geschrieben steht"));
        Auswahl("sortieren", "Ein Klick auf eine Spalte, noch einmal dreht sie um (Antwort werte)", d => { string s = Text(d, "nach"); if (Spalten.Contains(s)) (_nach, _umgekehrt, _ab) = (s, s == _nach && !_umgekehrt, 0); return null; }, new Angabe("nach", Typ.Text, "id der Spalte"));
        Auswahl("zeile_waehlen", "Ein Land aus der aufgeklappten Liste (Antwort werte)", d => { var l = Laender(); int n = Zahl(d, "nr"); if (n >= 0 && n <= l.Length) (_land, _ab) = (n == 0 ? "" : l[n - 1].Id, 0); return null; }, SeitenHilfe.ZeileWaehlen);
        Auswahl("blaettern", "Die nächsten oder vorigen 100 (Antwort werte)", d => { _ab = Math.Max(0, _ab + Math.Sign(Zahl(d, "richtung")) * JeSeite); return null; }, new Angabe("richtung", Typ.Zahl, "minus 1 oder 1"));
        Auswahl("zurueck", "Zurück zu Climbers (Antwort zeige)", _ => Karriereseitennamen.Leute);
    }

    protected override void VonVorn() => (_nur, _suche, _land, _nach, _umgekehrt, _ab) = ("alle", "", "", "lebenswerk", false, 0);
    protected override string Menuepunkt => Karriereseitennamen.Leute;

    /// <summary>Jemand in der Liste, aus dem Bestand oder von den Toten der Hall of Fame vor 1963.</summary>
    private sealed record Einer(string Id, int Wer, string Name, int Geboren, int? Gestorben, string Land, double Werk, bool Halle, Mensch? P);
    private IEnumerable<Einer> Leute() => K.Bestand.Alle.Where(p => p.Art != Personenart.Angehoeriger).Select(p => new Einer(Nr(p.Nummer), p.Nummer, p.Name, p.Kletterer.Geburtstag.Year, p.Todestag?.Year, p.Kletterer.Land, K.Ruhm.Lebenswerk(p.Nummer), K.Ruhm.Ehrung(p.Nummer) == Ehrenart.HallOfFame, p))
        .Concat(K.Ruhm.HallOfFame.Where(e => e.Nummer == 0).Select(e => new Einer(e.Name, 0, e.Name, e.Geboren, e.Gestorben, e.Land, e.Lebenswerk, true, null)));
    private new string Landname(string land) => Bezeichnungen.Laender.TryGetValue(land, out var t) ? T(t) : "";
    private (string Id, string Name)[] Laender() => K.Bestand.Alle.Select(p => p.Kletterer.Land).Distinct().Select(l => (l, Landname(l))).OrderBy(x => x.Item2, StringComparer.Create(CultureInfo.InvariantCulture, true)).ToArray();

    private bool Zeigen(Einer e) => (_suche.Length == 0 || PersonSeite.Passt(e.Name, _suche)) && (_land.Length == 0 || e.Land == _land) && _nur switch
    {
        "aktiv" => e.P is { Lebt: true } && K.Ruhm.Stand(e.Wer) == Karrierestand.Aktiv, "aufgehoert" => e.P is { Lebt: true } && K.Ruhm.Stand(e.Wer) != Karrierestand.Aktiv, "tot" => e.P is not { Lebt: true }, "hall" => e.Halle,
        "bekannt" => K.SpielerLebt && e.Wer != 0 && e.Wer != K.Spieler && K.Beziehungen.Kennt(K.Spieler, e.Wer), _ => true,
    };
    private (string Text, string Farbe) Jetzt(Einer e) => e.Gestorben is { } t ? (T(P + "gestorben", ("jahr", t.ToString(CultureInfo.InvariantCulture))), "leise") : e.P!.Art switch { Personenart.Organisator => (T(P + "leitet"), ""), Personenart.Gast => (T(P + "gast"), ""), _ => K.Ruhm.Stand(e.Wer) == Karrierestand.Aktiv ? (T(P + "klettert"), "ok") : (T(P + "im_ruhestand"), "") };
    private string Groesste(Einer e, Tournamen n)
    {
        if (e.P is null) { var a = K.Ruhm.Altprofil(e.Name); return a?.Groesste.FirstOrDefault() is { } g ? Mit(n.Leistung(g, a.Geschichte), g.Jahr) : a?.Geschichte.FirstOrDefault() is { } c ? Mit(n.Tour(c.Ziel, c.Art == Chronikart.Erstbesteigung ? "" : c.Route) + ", " + n.Als(c.Art), c.Tag.Year) : ""; }
        return K.Ruhm.Leistungen(e.Wer).FirstOrDefault(l => l.Art is Leistungsart.Tour or Leistungsart.Frueher or Leistungsart.Sammelziel && n.Leistung(l, Array.Empty<Chronikeintrag>()).Length > 0) is { } b ? Mit(n.Leistung(b, K.Ruhm.ChronikVon(e.Wer)), b.Jahr) : "";
    }
    private static string Mit(string name, int jahr) => name + " " + jahr.ToString(CultureInfo.InvariantCulture);

    protected override void Fuelle(JsonObject o)
    {
        var namen = new Tournamen(K); var alle = Leute().Where(Zeigen).ToList(); var vergleich = StringComparer.Create(CultureInfo.InvariantCulture, true);
        // Der Platz ist immer der nach Lebenswerk, auch wenn nach etwas anderem sortiert ist
        var platz = new Dictionary<string, int>(StringComparer.Ordinal); foreach (var e in alle.OrderByDescending(e => e.Werk).ThenBy(e => e.Name, StringComparer.Ordinal)) platz[e.Id] = platz.Count + 1;
        IEnumerable<Einer> Nach<T>(Func<Einer, T> was, IComparer<T>? c = null, bool gross = false) => (gross != _umgekehrt ? alle.OrderByDescending(was, c) : alle.OrderBy(was, c)).ThenBy(e => platz[e.Id]);
        var reihe = (_nach switch { "name" => Nach(e => e.Name, vergleich), "geboren" => Nach(e => e.Geboren), "land" => Nach(e => Landname(e.Land), vergleich), "bekannt_fuer" => Nach(e => Groesste(e, namen) is { Length: > 0 } g ? g : "\uffff", vergleich), "jetzt" => Nach(e => Jetzt(e).Text, vergleich), _ => Nach(e => e.Werk, null, true) }).ToArray();
        if (_ab >= reihe.Length) _ab = 0; var hier = reihe.Skip(_ab).Take(JeSeite).ToArray();
        JsonObject Zeile(Einer e)
        {
            var (jetzt, farbe) = Jetzt(e); return new JsonObject { ["platz"] = platz.TryGetValue(e.Id, out int p) ? F.Zahl(p) : "", ["id"] = e.Id, ["name"] = e.Name, ["stern"] = e.Halle, ["geboren"] = e.Geboren.ToString(CultureInfo.InvariantCulture), ["land"] = Landname(e.Land), ["bekannt_fuer"] = Groesste(e, namen), ["jetzt"] = jetzt, ["farbe"] = farbe, ["lebenswerk"] = F.Zahl(e.Werk), ["ich"] = e.Wer != 0 && e.Wer == K.Spieler };
        }
        o["filter"] = Liste(Filter.Select(f => new JsonObject { ["id"] = f, ["name"] = T(P + "nur_" + f), ["an"] = f == _nur })); o["suche"] = _suche; var laender = Laender(); int i = Array.FindIndex(laender, l => l.Id == _land);
        o["land"] = new JsonObject { ["id"] = "land", ["name"] = T(P + "land"), ["wert"] = i < 0 ? T(P + "jedes_land") : laender[i].Name, ["frei"] = true, ["liste"] = Texte(laender.Select(l => l.Name).Prepend(T(P + "jedes_land"))), ["stelle"] = i + 1 };
        o["spalten"] = Liste(Spalten.Select(s => new JsonObject { ["id"] = s, ["name"] = T(P + "spalte_" + s), ["an"] = s == _nach, ["auf"] = s == "lebenswerk" ? _umgekehrt : !_umgekehrt })); o["leute"] = Liste(hier.Select(Zeile));
        o["ich"] = K.Spieler == 0 || hier.Any(e => e.Wer == K.Spieler) ? new JsonObject() : Zeile(Leute().First(e => e.Wer == K.Spieler)); o["zahl"] = reihe.Length == 0 ? T(P + "niemand") : reihe.Length <= JeSeite ? "" : T(P + "von_bis", ("von", F.Zahl(_ab + 1)), ("bis", F.Zahl(_ab + hier.Length)), ("zahl", F.Zahl(reihe.Length)));
        o["vorher"] = _ab > 0; o["nachher"] = _ab + JeSeite < reihe.Length;
    }
}
