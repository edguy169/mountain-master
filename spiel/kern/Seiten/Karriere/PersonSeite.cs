using System.Globalization;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Karriere.Ruhm;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>
/// Climbers: links die Leute, die man kennt, rechts eine Person mit Profil und Geschichte, man selbst, ein anderer oder ein Toter (oberflaeche/climbers_you.png, climbers_other.png, climber_dead_profile.png, your_history.png).
/// Von anderen steht hier nur, was die eigene Figur weiß. Können, Vertrauen und Sympathie stehen bei ihnen in Worten (WM-SEITEN Teil C).
/// </summary>
public sealed partial class PersonSeite : Karriereseite
{
    private const string P = "karriere_person.";
    /// <summary>So viele Leute stehen links, die nächsten zuerst. Alle anderen findet die Suche oder die Liste aller Kletterer.</summary>
    private const int Links = 40, Treffer = 30;
    private readonly Karriereablauf _a;
    private string _suche = "", _nur = "alles"; private bool _zahlen, _aeltesteZuerst; private int _tour = -1;

    internal PersonSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Leute, "Climbers, man selbst, andere und Tote mit Profil und Geschichte (P304, P305, P308)",
        new Angabe("suche", Typ.Text, "wonach links gesucht wird"),
        new Angabe("gruppen", Typ.Liste, "links, je titel (kann leer sein) und leute mit id, name, was (wer er für einen ist), neu (was gerade wichtig ist, leer ohne), an und gesicht (fehlt bei Toten von vor 1963)"),
        new Angabe("person", Typ.Objekt, "oben rechts: id, ich, name, stern (Hall of Fame), unter (fertiger Text), werte (je name und wert), gesicht oder anfang (der Buchstabe, wenn es kein Gesicht gibt) und reiter (je id, name und an)"),
        new Angabe("faehig", Typ.Objekt, "Skills, leer ohne: hinweis, erklaert (ja, wenn gerade die Bedeutung der Zahlen dasteht), kann_erklaeren, zeilen (je name, balken von 0 bis 10 oder minus 1 ohne Balken, wert als fertiger Text und achtung) und warnungen"),
        new Angabe("kaesten", Typ.Liste, "rechts davon, je titel, marken (je text und offen), zeilen (je name, wert und art), saetze und touren (je jahr, was und mit)"),
        new Angabe("geschichte", Typ.Objekt, "leer, wenn der Reiter nicht offen ist: nur, filter (je id und name), auf (ja, wenn das Älteste oben steht), leer (Satz, wenn nichts dasteht) und zeilen (je wann, was, mit, wie, art (tour, leben oder tagebuch), farbe (ok, achtung oder leer) und nr, minus 1 wenn es nichts zu lesen gibt)"),
        new Angabe("tour", Typ.Objekt, "die aufgeschlagene Tour, leer ohne: titel, zeit, zeilen (je name und wert), leute (je id, name und was) und teile (das Tagebuch der eigenen Tour, je titel und zeilen mit links und rechts, leer ohne)"),
        new Angabe("reden", Typ.Liste, "was man miteinander klären kann, leer, wenn der Reiter nicht offen ist: je titel, saetze und dinge. Ein Ding ist eine Zeile mit Pfeilen (" + SeitenHilfe.ZeilenText + ", pfeile ist ja) oder ein Knopf (pfeile ist nein, dazu id, name, hilfe, geht und fragt, das heißt, es will noch ein Ja)"),
        new Angabe("antwort", Typ.Liste, "was auf den letzten Knopf hin geschah, fertige Sätze"))
    {
        _a = ablauf;
        Auswahl("suchen", "Find a climber (Antwort werte)", d => { _suche = Text(d, "text").Trim(); return null; }, new Angabe("text", Typ.Text, "was geschrieben steht"));
        Auswahl("reiter", "Profile, History oder der dritte Reiter (Antwort werte)", d => { _a.Reiter = Text(d, "id"); Frisch(); return null; }, new Angabe("id", Typ.Text, "profil, geschichte oder reden"));
        Auswahl("zahlen", "What the numbers mean auf und zu (Antwort werte)", _ => { _zahlen = !_zahlen; return null; });
        Auswahl("filtern", "Everything, Climbs, Life oder Diary (Antwort werte)", d => { _nur = Text(d, "nur"); _tour = -1; return null; }, new Angabe("nur", Typ.Text, "alles, touren, leben oder tagebuch"));
        Auswahl("umdrehen", "Die Geschichte andersherum (Antwort werte)", _ => { _aeltesteZuerst = !_aeltesteZuerst; return null; });
        Auswahl("lesen", "Eine Tour aufschlagen oder wieder zu (Antwort werte)", d => { _tour = Zahl(d, "nr"); return null; }, new Angabe("nr", Typ.Zahl, "Nummer der Zeile, minus 1 schlägt sie zu"));
        Auswahl("alle", "All climbers (Antwort zeige)", _ => Karriereseitennamen.Alle);
        Auswahl("halle", "Hall of Fame (Antwort zeige)", _ => Karriereseitennamen.Halle); Auswahl("mentor", "Mentors (Antwort zeige)", _ => Karriereseitennamen.Mentor);
        Auswahl("zeile_aendern", "Ein Pfeil an einer Zeile (Antwort werte)", d => { RedenZeile(Text(d, "zeile"), Zahl(d, "richtung")); return null; }, SeitenHilfe.ZeileAendern);
        Auswahl("zeile_waehlen", "Ein Eintrag aus der aufgeklappten Liste (Antwort werte)", d => { if (Zahl(d, "nr") is >= 0 and var nr) RedenZeile(Text(d, "zeile"), SeitenHilfe.Stelle + nr); return null; }, SeitenHilfe.ZeileWaehlen);
        Entscheidung("tun", "Ein Knopf im dritten Reiter (Antwort werte, nach dem Aufhören zeige mit dem Rückblick)", d => Tu(Text(d, "id")), new Angabe("id", Typ.Text, "id des Dings"));
        Auswahl("doch_nicht", "Auf die Nachfrage Nein sagen (Antwort werte)", _ => { _sicher = ""; return null; });
    }

    private string _zuletzt = "";
    protected override void Vergiss() => _sicher = "";
    protected override void VonVorn() => (_suche, _zuletzt) = ("", "");
    private void Frisch() { _tour = -1; _antwort = Array.Empty<string>(); _sicher = ""; }

    protected override void Fuelle(JsonObject o)
    {
        var (p, alt) = Finde(_a.Wer); if (p is null && alt is null) p = K.Bestand.Finde(K.Spieler);
        string id = p is null ? alt?.Name ?? "" : Nr(p.Nummer); if (id != _zuletzt) { _zuletzt = id; Frisch(); _nur = "alles"; _aeltesteZuerst = false; _zahlen = false; }
        var reiter = p is null ? new[] { "profil", "geschichte" } : Reiter(p); string offen = reiter.Contains(_a.Reiter) ? _a.Reiter : "profil";
        o["suche"] = _suche; o["gruppen"] = Liste(Gruppen(id));
        o["person"] = p is not null ? Person(p, reiter, offen) : alt is not null ? Alt(alt, offen) : new JsonObject();
        o["faehig"] = offen != "profil" ? new JsonObject() : p is not null ? Faehig(p) : alt is not null ? Faehig(alt) : new JsonObject();
        o["kaesten"] = offen != "profil" ? new JsonArray() : Liste(p is not null ? Kaesten(p) : alt is not null ? Kaesten(alt) : Array.Empty<JsonObject>());
        o["geschichte"] = new JsonObject(); o["tour"] = new JsonObject(); if (offen == "geschichte") Geschichte(o, p, alt);
        o["reden"] = offen == "reden" && p is not null ? Reden(p) : new JsonArray(); o["antwort"] = Texte(_antwort);
    }

    private (Mensch? P, Altprofil? Alt) Finde(string wer) => wer.Length == 0 ? (K.Bestand.Finde(K.Spieler), null) : int.TryParse(wer, NumberStyles.None, CultureInfo.InvariantCulture, out int nr) ? (K.Bestand.Finde(nr), null) : (null, K.Ruhm.Altprofil(wer));
    private bool Ich(int wer) => wer == K.Spieler;
    private string[] Reiter(Mensch p) => !K.SpielerLebt || !Ich(p.Nummer) && (!p.Lebt || !K.Beziehungen.Kennt(K.Spieler, p.Nummer) && p.Art == Personenart.Angehoeriger) || Vorbei ? new[] { "profil", "geschichte" } : new[] { "profil", "geschichte", "reden" };

    // ---- Links ------------------------------------------------------------------------------------------------------------------------------------

    private IEnumerable<JsonNode> Gruppen(string gezeigt)
    {
        JsonObject Zeile(Mensch p, string was, string neu) => new() { ["id"] = Nr(p.Nummer), ["name"] = p.Name, ["was"] = was, ["neu"] = neu, ["an"] = gezeigt == Nr(p.Nummer), ["gesicht"] = Gesicht(p.Nummer) };
        JsonObject Gruppe(string titel, IEnumerable<JsonObject> leute) => new() { ["titel"] = titel, ["leute"] = Liste(leute) };
        if (_suche.Length > 0)
        {
            // Wer so heißt, das größte Lebenswerk zuerst. Auch die Toten von früher, die noch eine Seite haben
            var da = K.Bestand.Alle.Where(p => p.Art != Personenart.Angehoeriger && Passt(p.Name, _suche)).Select(p => (Werk: K.Ruhm.Lebenswerk(p.Nummer), Z: (Func<JsonObject>)(() => Zeile(p, Ich(p.Nummer) ? "" : Beziehungswort(p.Nummer), Neuigkeit(p)))))
                .Concat(K.Ruhm.HallOfFame.Where(e => e.Nummer == 0 && Passt(e.Name, _suche)).Select(e => (e.Lebenswerk, (Func<JsonObject>)(() => new JsonObject { ["id"] = e.Name, ["name"] = e.Name, ["was"] = Lebensjahre(e.Geboren, e.Gestorben), ["neu"] = "", ["an"] = gezeigt == e.Name })))).OrderByDescending(x => x.Item1).Take(Treffer).Select(x => x.Item2()).ToArray();
            yield return Gruppe(da.Length == 0 ? T(P + "niemand") : "", da); yield break;
        }
        int ich = K.Spieler; if (K.Bestand.Finde(ich) is { } i) yield return Gruppe("", new[] { Zeile(i, "", "") }); if (!K.SpielerLebt) yield break;
        var leute = K.Beziehungen.Bekannte(ich).Select(w => (P: K.Bestand[w], V: K.Beziehungen.WieStehen(ich, w))).OrderByDescending(x => Naehe(x.V)).ThenBy(x => x.P.Name, StringComparer.Ordinal).ToArray();
        var seil = leute.Where(x => x.V.FesterSeilpartner).ToArray(); if (seil.Length > 0) yield return Gruppe(T(P + "seilpartner"), seil.Select(x => Zeile(x.P, Wort(x.V, x.P.Nummer), Neuigkeit(x.P))));
        var rest = leute.Where(x => !x.V.FesterSeilpartner).Take(Links).ToArray(); if (rest.Length > 0) yield return Gruppe(T(P + "bekannte"), rest.Select(x => Zeile(x.P, Wort(x.V, x.P.Nummer), Neuigkeit(x.P))));
    }
    internal static bool Passt(string name, string suche) => CultureInfo.InvariantCulture.CompareInfo.IndexOf(name, suche, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;
    private static int Naehe(Verhaeltnis v) => (v.Paar ? 100 : 0) + (v.Familie ? 50 : 0) + (v.Mentor ? 40 : 0) + (v.Schuetzling ? 30 : 0) + 5 * (int)v.Stufe + (v.Rivale ? 12 : 0);
    private string Wort(Verhaeltnis v, int wer) => T(P + "wort_" + (v.Paar ? "paar" : v.Familie ? "familie" : v.Mentor ? "mentor" : v.Schuetzling ? "schuetzling" : v.Rivale && v.Stufe < Freundschaft.EngerFreund ? "rivale" : v.Stufe.ToString().ToLowerInvariant()), Frau(wer));
    private string Beziehungswort(int wer) => K.SpielerLebt && K.Bestand.Lebt(wer) && K.Beziehungen.Kennt(K.Spieler, wer) ? Wort(K.Beziehungen.WieStehen(K.Spieler, wer), wer) : "";
    private string Neuigkeit(Mensch p)
    {
        int w = p.Nummer; if (Ich(w) || !p.Lebt || !K.SpielerLebt) return ""; if (Lebenslauf?.HatGeschrieben(w) == true) return T(P + "hat_geschrieben"); if (!Erfaehrt(w)) return "";
        return K.Leute.KrankBis(w) is { } bis ? T(P + "verletzt_bis", ("tag", F.TagMonat(bis))) : K.Fahrten.Laufende(w) is { } f ? T(P + "unterwegs", ("ziel", Berg(f.Ziel))) : "";
    }

    // ---- Oben ------------------------------------------------------------------------------------------------------------------------------------

    private string Berg(string ziel) => Kern.Texte.Name(K.Regeln.Berge.Finde(ziel)?.Name ?? "");
    internal string Lebensjahre(int von, int? bis) => bis is { } b ? T(P + "von_bis", ("von", Jahr(von)), ("bis", Jahr(b))) : Jahr(von);
    private static string Jahr(int j) => j.ToString(CultureInfo.InvariantCulture);
    private static JsonObject Paar(string name, string wert, string art = "") => new() { ["name"] = name, ["wert"] = wert, ["art"] = art };
    private string Beruf(int wer) { string b; try { b = K.Geld.Beruf(wer); } catch (KeyNotFoundException) { return ""; } return b.Length == 0 ? "" : Mitten(Kern.Texte.Hole(Geldtexte.Beruf(b, K.Bestand.Finde(wer)?.Kletterer.Frau == true))); }
    /// <summary>Mitten im Satz schreibt man auf Englisch klein, auf Deutsch bleibt ein Hauptwort groß.</summary>
    /// <summary>Auf Deutsch bleiben Berufe groß, „Ohne Arbeit“ und „Vom Staat bezahlt“ sind aber keine Hauptwörter.</summary>
    private string Mitten(string s) => s.StartsWith("Ohne ", StringComparison.Ordinal) || s.StartsWith("Vom ", StringComparison.Ordinal) || s.StartsWith("Lebt ", StringComparison.Ordinal) ? char.ToLowerInvariant(s[0]) + s[1..] : Klein(s);
    private string Klein(string s) => Kern.Texte.Sprache == "de" || s.Length == 0 ? s : char.ToLowerInvariant(s[0]) + s[1..];
    private JsonArray Reiterliste(string[] reiter, string offen, Mensch? p) => Liste(reiter.Select(r => new JsonObject { ["id"] = r, ["name"] = T(P + "reiter_" + (r == "reden" && p is not null && Ich(p.Nummer) ? "leben" : r), ("wer", p?.Kletterer.Vorname ?? "")), ["an"] = r == offen }));

    private JsonObject Person(Mensch p, string[] reiter, string offen)
    {
        int w = p.Nummer; var k = p.Kletterer; var werte = new List<JsonObject>(); string ort = Ort(k.Heimat), beruf = p.Art == Personenart.Angehoeriger || !p.Lebt ? "" : Beruf(w), unter;
        if (p.Lebt)
        {
            unter = beruf.Length > 0 ? T(P + "unter_beruf", ("alter", K.Bestand.Alter(w)), ("beruf", beruf), ("ort", ort)) : T(P + "unter", ("alter", K.Bestand.Alter(w)), ("ort", ort));
            if (Ich(w)) unter += " " + T(P + (k.Schwerpunkt == Schwerpunkt.Allrounder ? "unter_talent_allround" : "unter_talent"), ("talent", T(P + "talent_" + k.Talent.ToString().ToLowerInvariant())), ("feld", Klein(T(Bezeichnungen.Schluessel(k.Schwerpunkt))))); else if (Erfaehrt(w) && K.Fahrten.Laufende(w) is { } f) unter += " " + T(P + "gerade_in", ("ziel", Berg(f.Ziel)));
            if (p.Art != Personenart.Angehoeriger)
            {
                werte.Add(Paar(T(P + "in_der_szene"), T(Ruhmtexte.Name(K.Ruhm.InDerSzene(w)).Schluessel))); werte.Add(Paar(T(P + "oeffentlich"), T(Ruhmtexte.Name(K.Ruhm.Bekannt(w)).Schluessel)));
                werte.Add(Paar(T(P + "als_partner"), T(P + (Ich(w) || K.SpielerLebt && K.Beziehungen.KenntRuf(K.Spieler, w) ? "ruf_" + K.Beziehungen.Ruf(w).ToString().ToLowerInvariant() : "ruf_unbekannt"))));
            }
        }
        else
        {
            unter = T(P + "unter_tot", ("jahre", Lebensjahre(k.Geburtstag.Year, p.Todestag!.Value.Year)), ("ort", ort), ("land", Land(p)));
            if (p.Art != Personenart.Angehoeriger) werte.Add(Paar(T(P + "lebenswerk"), F.Zahl(K.Ruhm.Lebenswerk(w)))); werte.Add(Paar(T(P + "tod"), Tod(p)));
            // Wo man einen Verschwundenen zuletzt gesehen hat (P308)
            if (K.Ruhm.ZuletztGesehen(w) is { } z) { string route = z.Route.Length > 0 ? K.Ruhm.Routenname(z.Ziel, z.Route) : ""; werte.Add(Paar(T(P + "zuletzt_gesehen"), string.Join(", ", new[] { F.TagMonatJahr(z.Tag), route.Length > 0 ? route : Berg(z.Ziel), z.Hoehe > 0 ? F.Meter(z.Hoehe) : "" }.Where(x => x.Length > 0)))); }
        }
        return new JsonObject { ["id"] = Nr(w), ["ich"] = Ich(w), ["name"] = p.Name, ["stern"] = K.Ruhm.Ehrung(w) == Ehrenart.HallOfFame, ["unter"] = unter, ["werte"] = Liste(werte), ["gesicht"] = Gesicht(w), ["anfang"] = "", ["reiter"] = Reiterliste(reiter, offen, p) };
    }
    private JsonObject Alt(Altprofil a, string offen) => new()
    {
        ["id"] = a.Name, ["ich"] = false, ["name"] = a.Name, ["stern"] = true, ["unter"] = T(P + "unter_tot", ("jahre", Lebensjahre(a.Geboren, a.Gestorben)), ("ort", Ort(a.Heimat)), ("land", a.Land.Length > 0 && Bezeichnungen.Laender.TryGetValue(a.Land, out var l) ? T(l) : "")),
        ["werte"] = Liste(new[] { Paar(T(P + "lebenswerk"), F.Zahl(a.Lebenswerk)), Paar(T(P + "tod"), Satz(a.Tod)) }), ["gesicht"] = Altgesicht(a), ["anfang"] = a.Name[..1], ["reiter"] = Reiterliste(new[] { "profil", "geschichte" }, offen, null),
    };
    /// <summary>Woran, wo und wann er starb, so wie es die Leute wissen (P308).</summary>
    private string Tod(Mensch p)
    {
        return Lebenslauf?.Leben(p.Nummer).LastOrDefault(e => e.Art == Momentart.Tod) is { } e ? Tod(e) : T(P + "tod_jahr", ("jahr", Jahr(p.Todestag!.Value.Year)));
    }
    private string Tod(Lebensereignis e)
    {
        var werte = new (string, object)[] { ("ziel", Berg(e.Was)), ("jahr", Jahr(e.Tag.Year)), ("ursache", T(Koerpertexte.Schluessel((Todesursache)e.Zahl))) }; bool ort = e.Was.Length > 0;
        return (Todesart)e.Wer switch { Todesart.Verschollen => T(P + (ort ? "tod_verschollen" : "tod_jahr"), werte), Todesart.AmBerg when ort => T(P + ((Todesursache)e.Zahl == Todesursache.Keine ? "tod_berg" : "tod_berg_ursache"), werte), Todesart.Krankheit => T(P + "tod_krankheit", werte), Todesart.Alter => T(P + "tod_alter", werte), Todesart.Unfall => T(P + "tod_unfall", werte), _ => T(P + "tod_jahr", werte) };
    }

    // ---- Können ------------------------------------------------------------------------------------------------------------------------------------

    private static readonly Faehigkeit[] Alle = Enum.GetValues<Faehigkeit>();
    private string Kann(int wert) => T(P + "kann_" + Math.Clamp(wert, 1, 10).ToString(CultureInfo.InvariantCulture));
    private string Kann(Einschaetzung e) => e.Genau ? Kann(e.Von) : T(P + "kann_von_bis", ("von", Kann(e.Von)), ("bis", Kann(e.Bis)));
    private static JsonObject Zeile(string name, int balken, string wert, bool achtung = false) => new() { ["name"] = name, ["balken"] = balken, ["wert"] = wert, ["achtung"] = achtung };
    private JsonObject Faehigkasten(string hinweis, bool kannErklaeren, IEnumerable<JsonObject> zeilen, IEnumerable<string> warnungen) => new() { ["hinweis"] = hinweis, ["erklaert"] = false, ["kann_erklaeren"] = kannErklaeren, ["zeilen"] = Liste(zeilen), ["warnungen"] = Texte(warnungen) };

    private JsonObject Faehig(Mensch p)
    {
        int w = p.Nummer; if (p.Art == Personenart.Angehoeriger) return new JsonObject();
        if (!p.Lebt) return Faehigkasten(T(P + "zuletzt"), false, Alle.Select(f => Zeile(Faehigwort(f), -1, Kann(p.Kletterer[f]))), Array.Empty<string>());
        if (!Ich(w)) { var l = Alle.Select(f => (F: f, E: K.SpielerLebt ? K.Beziehungen.Schaetzt(K.Spieler, w, f) : new Einschaetzung(p.Kletterer[f], p.Kletterer[f]))).ToArray(); return Faehigkasten(T(P + (l.All(x => x.E.Genau) ? "kennst_gut" : "geschaetzt")), false, l.Select(x => Zeile(Faehigwort(x.F), -1, Kann(x.E))), Array.Empty<string>()); }
        if (_zahlen) { var b = Faehigkasten("", true, Enumerable.Range(1, 10).Select(i => Zeile(Jahr(i), -1, Kann(i))), Array.Empty<string>()); b["erklaert"] = true; return b; }
        // Die eigenen Werte kennt man genau, so wie sie heute sind, mit Form, Alter und Verletzungen
        var werte = Alle.Select(f => (F: f, Wert: K.Leute.Koennen(w, f), Form: K.Leute.FehltForm(w, f))).ToArray();
        return Faehigkasten("", true, werte.Select(x => { double v = Math.Round(x.Wert, 1); return Zeile(Faehigwort(x.F), (int)Math.Clamp(Math.Floor(v + 1e-9), 0, 10), F.Zahl(v, v % 1 == 0 ? 0 : 1), x.Form >= .05); }), werte.Where(x => x.Form >= .05).Select(x => T(P + "rostet", ("was", Faehigwort(x.F)))));
    }
    private JsonObject Faehig(Altprofil a) => Faehigkasten(T(P + "beste_jahre"), false, Alle.Select(f => Zeile(Faehigwort(f), -1, Kann(a.Koennen[(int)f]))), Array.Empty<string>());
    private string Faehigwort(Faehigkeit f) => T(Bezeichnungen.Schluessel(f));

    // ---- Die Kästen rechts -----------------------------------------------------------------------------------------------------------------------------

    private static JsonObject Kasten(string titel) => new() { ["titel"] = titel, ["marken"] = new JsonArray(), ["zeilen"] = new JsonArray(), ["saetze"] = new JsonArray(), ["touren"] = new JsonArray() };
    private JsonObject Charakter(IReadOnlyCollection<string> kennt, bool mehr, bool tot)
    {
        var e = kennt.Select(Kern.Eigenschaften.Finde).OfType<Eigenschaft>().ToArray(); var k = Kasten(T(P + "charakter")); var marken = e.Where(x => x.Art is EigenschaftArt.Charakter or EigenschaftArt.Koerper).Select(x => new JsonObject { ["text"] = T(Bezeichnungen.Schluessel(x)), ["offen"] = false }).ToList();
        // „Likes free solo“ steht hier hinter dem Wort Likes, das erste Wort fällt deshalb weg
        if (mehr) marken.Add(new JsonObject { ["text"] = T(P + (e.Length == 0 ? "weiss_nichts" : "weiss_nicht_alles")), ["offen"] = true }); k["marken"] = Liste(marken); var zeilen = new List<JsonObject>(); void Dazu(string name, params EigenschaftArt[] arten) { var l = e.Where(x => arten.Contains(x.Art)).Select(x => T(Bezeichnungen.Schluessel(x))).Select(x => x[(x.IndexOf(' ') + 1)..]).ToArray(); if (l.Length > 0) zeilen.Add(Paar(T(P + name), string.Join(", ", l), "links")); }
        Dazu(tot ? "mochte" : "mag", EigenschaftArt.Mag, EigenschaftArt.Gegend); Dazu("nie", EigenschaftArt.MachtNie); k["zeilen"] = Liste(zeilen); return k;
    }

    private IEnumerable<JsonObject> Kaesten(Mensch p)
    {
        int w = p.Nummer; var alle = p.Kletterer.Eigenschaften.Select(x => Kern.Eigenschaften[x].Code).ToArray(); bool kletterer = p.Art != Personenart.Angehoeriger;
        if (Ich(w) || !p.Lebt || !K.SpielerLebt) { if (alle.Length > 0) yield return Charakter(alle, false, !p.Lebt); } else { var kennt = K.Beziehungen.KenntZuege(K.Spieler, w); yield return Charakter(kennt, kennt.Count < alle.Length, false); }
        if (Ich(w) && p.Lebt) yield return Gesundheit(w);
        else if (p.Lebt && K.SpielerLebt) { var k = Kasten(T(P + "zwischen_euch")); var l = K.Beziehungen.InWorten(K.Spieler, w).Select(Satz).ToArray(); k["saetze"] = Texte(l.Length > 0 ? l : new[] { T(P + "kennt_euch_nicht") }); yield return k; }
        if (!kletterer) yield break; var b = Kasten(T(P + "beste_touren")); var t = Beste(p).ToArray(); b["touren"] = Liste(t); if (t.Length == 0) b["saetze"] = Texte(new[] { T(P + (Ich(w) ? "keine_touren" : "kennst_keine")) }); yield return b;
    }
    private IEnumerable<JsonObject> Kaesten(Altprofil a)
    {
        if (a.Eigenschaften.Count > 0) yield return Charakter(a.Eigenschaften.ToArray(), false, true);
        var b = Kasten(T(P + "beste_touren")); b["touren"] = Liste(a.Groesste.Take(Bestenliste).Select(l => Tourzeile(l, a.Geschichte, ""))); yield return b;
    }
    private const int Bestenliste = 5;

    private JsonObject Gesundheit(int w)
    {
        var k = Kasten(T(P + "gesundheit")); var l = new List<JsonObject>(); var koerper = K.Seiten is Seitenthema ? K.Leute.KoerperFuerTour(w) : null; var leiden = koerper?.Leiden.Where(x => x.Stufe > Stufe.Keine).Select(x => T(Koerpertexte.Schluessel(x.Art))).Distinct().ToArray() ?? Array.Empty<string>();
        l.Add(K.Leute.KrankBis(w) is { } bis ? Paar(T(P + "verletzungen"), leiden.Length > 0 ? T(P + "leiden_bis", ("was", string.Join(", ", leiden)), ("tag", F.TagMonat(bis))) : T(P + "krank_bis", ("tag", F.TagMonat(bis))), "achtung") : Paar(T(P + "verletzungen"), leiden.Length > 0 ? string.Join(", ", leiden) : T(P + "keine"), leiden.Length > 0 ? "achtung" : ""));
        if (K.Leute.Dauerschaeden(w) is { Count: > 0 } d) l.Add(Paar(T(P + "fuer_immer"), string.Join(", ", d.Select(x => T(Koerpertexte.Schluessel(x.Art))).Distinct()), "achtung"));
        // Die Grenzen sind die, ab denen man am Berg zögert und schlechter klettert (P54)
        double v = K.Leute.Verfassung(w), trauer = K.Leute.Trauer(w); var g = Kern.Daten!["koerper"].GetProperty("verfassung"); string wie = v < g.GetProperty("klettert_schlechter_unter").GetDouble() ? "stimmung_schlecht" : v < g.GetProperty("zoegert_unter").GetDouble() ? "stimmung_mittel" : "stimmung_gut";
        l.Add(Paar(T(P + "stimmung"), T(P + (trauer >= 1 && wie == "stimmung_gut" ? "stimmung_trauer" : wie)), wie == "stimmung_gut" && trauer < 1 ? "ok" : "achtung")); k["zeilen"] = Liste(l); return k;
    }

    private IEnumerable<JsonObject> Beste(Mensch p)
    {
        var chronik = K.Ruhm.ChronikVon(p.Nummer); var touren = K.Ruhm.TourenVon(p.Nummer);
        return K.Ruhm.Leistungen(p.Nummer).Where(l => l.Art is Leistungsart.Tour or Leistungsart.Frueher || l.Art == Leistungsart.Sammelziel && Ich(p.Nummer)).Where(l => l.FahrtNr == 0 || touren.FirstOrDefault(t => t.Ziel == l.Ziel && t.Tag.Year == l.Jahr) is not { } t || KenntTour(p.Nummer, t)).Take(Bestenliste)
            .Select(l => Tourzeile(l, chronik, touren.FirstOrDefault(t => t.Ziel == l.Ziel && t.Tag.Year == l.Jahr && l.FahrtNr != 0) is { } t ? Mit(t, p.Nummer) : ""));
    }
    private JsonObject Tourzeile(Leistungseintrag l, IReadOnlyList<Chronikeintrag> chronik, string mit) => new() { ["jahr"] = Jahr(l.Jahr), ["was"] = Leistungsname(l, chronik), ["mit"] = mit };
}
