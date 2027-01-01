using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Seiten.Spiel;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>Die Namen der Seiten im World Mode. Es gibt sie nur, solange eine Karriere läuft.</summary>
public static class Karriereseitennamen
{
    public const string Zuhause = "karriere_zuhause", Vorhaben = "karriere_vorhaben", Welt = "karriere_welt", Leute = "karriere_person", Alle = "karriere_alle", Ende = "karriere_ende", Reise = "karriere_reise", Frage = "karriere_frage", Tour = "karriere_tour", Fahrt = "karriere_fahrt";
    /// <summary>Die vier Punkte im Menü links, in dieser Reihenfolge.</summary>
    public static readonly IReadOnlyList<string> Menue = new[] { Zuhause, Welt, Leute, Vorhaben };
    /// <summary>Gehört die Seite zu einer laufenden Karriere?</summary>
    public static bool Gehoert(string seite) => seite.StartsWith("karriere_", StringComparison.Ordinal);
    /// <summary>Wer unterwegs ist, hat ganz oben seine Reise, damit er von den anderen Seiten wieder dorthin kommt.</summary>
    public static IEnumerable<string> MenueVon(Karrierewelt k) => k.Lage != Lebenslage.Zuhause || k.SpielerAmBerg is not null ? Menue.Prepend(Reise) : Menue;
}

/// <summary>
/// Was alle Seiten im World Mode gemeinsam haben: die Leiste oben mit Datum, Geld und den drei Knöpfen zum Vorspulen, das Menü links und die eigene Figur (Entwürfe in oberflaeche/).
/// Die Schnittstellen stehen, die Oberfläche dazu baut Thema 8. Texte ohne eigene Regel kommen hier als Kennung, ihre Worte gehören in spiel/texte/karriere_zuhause.en.json und so weiter.
/// </summary>
public abstract class Karriereseite : WerteSeite
{
    private protected Karriereablauf A => _ablauf;
    protected Karrierewelt K => Kern.Karrierewelt ?? throw new InvalidOperationException("Es läuft keine Karriere");
    protected Formate F => Kern.Formate;
    /// <summary>Warum das Spiel zuletzt angehalten hat, gilt für alle Seiten.</summary>
    private readonly Karriereablauf _ablauf;

    private protected Karriereseite(Spielkern kern, Karriereablauf ablauf, string name, string text, params Angabe[] angaben) : base(kern, name, text, angaben.Prepend(KopfAngabe).ToArray())
    {
        _ablauf = ablauf;
        MitMenue();
        Auswahl("seite", "Ein Punkt im Menü links (Antwort zeige)", d => Karriereseitennamen.MenueVon(K).Contains(Text(d, "id")) ? Text(d, "id") : null, new Angabe("id", Typ.Text, "Name der Seite"));
        Entscheidung("weiter", "1 day oder 1 week (Antwort werte, nach dem Tod zeige mit dem Rückblick)", d => Vor(Math.Clamp(Zahl(d, "tage"), 1, 366)), new Angabe("tage", Typ.Zahl, "so viele Tage"));
        Entscheidung("bis_etwas_passiert", "Until something happens (Antwort werte, nach dem Tod zeige mit dem Rückblick)", _ => Vor(366));
        Auswahl("fragen", "Das Zeichen mit der Zahl, alles noch einmal ansehen, was offen ist (Antwort zeige)", _ => K.Fragen.Offen.Count > 0 ? Karriereseitennamen.Frage : null);
        Auswahl("person", "Jemanden anklicken, von jeder Seite aus (Antwort zeige mit seinem Profil)", d => { _ablauf.Zeige(Text(d, "id")); return Karriereseitennamen.Leute; }, new Angabe("id", Typ.Text, "Nummer, bei Toten von vor 1963 der Name"));
        Auswahl("ich", "Das eigene Bild unten links (Antwort zeige mit dem eigenen Profil)", _ => { _ablauf.Zeige(K.Spieler.ToString(System.Globalization.CultureInfo.InvariantCulture)); return Karriereseitennamen.Leute; });
        Auswahl("rueckblick", "Zum Rückblick, wenn die Karriere vorbei ist (Antwort zeige)", _ => Vorbei ? Karriereseitennamen.Ende : null);
    }

    /// <summary>Tot oder aufgehört. Dann vergeht keine Zeit mehr, bis jemand anderes weiterspielt.</summary>
    protected bool Vorbei => !K.SpielerLebt || K.Ruhm.Stand(K.Spieler) == Karrierestand.Rente;
    private string? Vor(int tage) { if (Vorbei) return Karriereseitennamen.Ende; string? hin = Zeitlauf.Weiter(this, _ablauf, K, tage); return Vorbei ? Karriereseitennamen.Ende : hin; }
    /// <summary>Welcher Punkt im Menü leuchtet.</summary>
    protected virtual string Menuepunkt => Name;

    private static readonly Angabe KopfAngabe = new("kopf", Typ.Objekt,
        "zeit (fertige Texte für die Knöpfe tag, woche und bis, und frei, nein, solange am Berg erst etwas zu tun ist), datum, ort, geld, gesund (ja oder nein), zustand (text und art ok oder achtung), lage (zuhause, reise oder berg), seiten (Menü links, je id, name und an), vorbei (ja, wenn er tot ist oder aufgehört hat), offen und fragen (wie viele Fragen offen sind, für das Zeichen oben, und wie es heißt), name und gesicht der eigenen Figur, halte (warum das Spiel angehalten hat, je grund und text, ohne Fragen und Einladungen, die gehen als Blatt auf)");

    private Karrierewelt? _welt;
    /// <summary>Ein anderer Spielstand oder ein anderer Spieler: Was man vorher gesucht und aufgeschlagen hatte, gilt nicht mehr.</summary>
    protected virtual void VonVorn() { }
    protected sealed override JsonObject Werte()
    {
        _ablauf.Gilt(K); if (!ReferenceEquals(_welt, K)) { _welt = K; VonVorn(); }
        var o = new JsonObject { ["kopf"] = Kopf() };
        Fuelle(o);
        return o;
    }

    /// <summary>Alles unter der Leiste.</summary>
    protected abstract void Fuelle(JsonObject o);

    private JsonObject Kopf()
    {
        var ich = K.Bestand.Finde(K.Spieler);
        return new JsonObject
        {
            ["datum"] = F.Tag(K.Heute), ["ort"] = ich is null ? "" : Wo(ich), ["geld"] = ich is { Lebt: true } ? T("karriere_zuhause.geld", ("m", F.Zahl(K.Geld.Konto(ich.Nummer)))) : "",
            ["zeit"] = new JsonObject { ["tag"] = T("karriere_zuhause.ein_tag"), ["woche"] = T("karriere_zuhause.eine_woche"), ["bis"] = T("karriere_zuhause.bis_etwas"), ["frei"] = !Vorbei && K.SpielerAmBerg is null },
            ["gesund"] = ich is { Lebt: true } && K.Leute.KrankBis(ich.Nummer) is null, ["zustand"] = ich is null ? new JsonObject() : Zustand(ich.Nummer), ["lage"] = K.Lage.ToString().ToLowerInvariant(),
            ["fragen"] = T("karriere_zuhause.fragen_offen"), ["seiten"] = Liste(Karriereseitennamen.MenueVon(K).Select(s => new JsonObject { ["id"] = s, ["name"] = T("karriere_zuhause.nav_" + s["karriere_".Length..]), ["an"] = s == Menuepunkt })), ["vorbei"] = Vorbei, ["offen"] = K.Fragen.Offen.Count,
            ["name"] = ich?.Name ?? "", ["gesicht"] = ich is null ? new JsonObject() : Gesicht(ich.Nummer),
            ["halte"] = Liste((_ablauf.Zuletzt?.Halte ?? Array.Empty<Halt>()).Where(h => h.Grund is not (Anhaltegrund.Frage or Anhaltegrund.Einladung)).Select(h => new JsonObject { ["grund"] = h.Grund.ToString().ToLowerInvariant(), ["wer"] = NameVon(h.Wer), ["text"] = h.Text is { } t ? Satz(t) : T("karriere_zuhause.halt_" + h.Grund.ToString().ToLowerInvariant(), ("name", NameVon(h.Wer))) })),
        };
    }

    protected string T(string schluessel, params (string, object)[] werte) => Kern.Texte.Hole(schluessel, werte);
    protected string Bergname(string ziel) => K.Regeln.Berge.Finde(ziel) is { } b ? K.Zeit.KarteVon(ziel) is { Length: > 0 } karte ? Kern.Bergnamen.Ort(karte, b.Name, Kern.Texte.Sprache == MountainMaster.Kern.Texte.Grundsprache) : b.Name : ziel;
    /// <summary>Wo er gerade steckt: zuhause, unterwegs, am Berg oder dort geblieben.</summary>
    private string Wo(Mensch ich) => K.Fahrten.Laufende(ich.Nummer) is { } f ? T("karriere_reise.ort_" + f.Stand.ToString().ToLowerInvariant(), ("berg", Bergname(f.Ziel))) : K.Zeit.WohntBei(ich.Nummer) is { Length: > 0 } dort ? T("karriere_reise.ort_dort", ("berg", Bergname(dort))) : Ort(ich.Kletterer.Heimat);

    /// <summary>Ein fertiger Satz. Werte, die selbst ein Text sind, und Tage wie 1963-02-10 kommen in der Sprache und Schreibweise des Spielers.</summary>
    protected string Satz(TextRef t) => MountainMaster.Kern.Karriere.Ruhm.Ruhmtexte.Satz(Kern.Texte, t.Werte.Values.Any(IstTag) ? new TextRef(t.Schluessel, t.Werte.ToDictionary(w => w.Key, w => IstTag(w.Value) ? F.TagMonatJahr(DateOnly.ParseExact(w.Value, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)) : w.Value)) : t);
    private static bool IstTag(string w) => w.Length == 10 && w[4] == '-' && w[7] == '-' && DateOnly.TryParseExact(w, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out _);
    protected string Ort(string ort) => Spielwerte.Ortsname(Kern, ort);
    protected static string Nr(int wer) => wer.ToString(System.Globalization.CultureInfo.InvariantCulture);
    /// <summary>Was die Seiten über den Lebenslauf und das Beenden wissen. In Prüfungen mit Platzhaltern gibt es das nicht.</summary>
    internal MountainMaster.Kern.Seiten.Karriere.Seitenthema? Lebenslauf => K.Seiten as Seitenthema;

    protected static JsonArray Liste(IEnumerable<JsonNode> l) => new(l.Select(x => (JsonNode?)x).ToArray());
    protected static JsonArray Texte(IEnumerable<string> l) => new(l.Select(x => (JsonNode?)x).ToArray());
    /// <summary>Der Name einer Person, leer bei 0.</summary>
    protected string NameVon(int wer) => K.Bestand.Finde(wer)?.Name ?? "";
    protected string Land(Mensch p) => Kern.Texte.Hole(Bezeichnungen.Laender[p.Kletterer.Land]);
    /// <summary>Der Kopf einer Person. Der Grund dahinter zeigt, wie es ihr geht (Merkliste 56).</summary>
    protected JsonObject Gesicht(int wer)
    {
        var p = K.Bestand[wer]; var k = p.Lebt ? K.Leute.KoerperAmBerg(wer) : null;
        return _ablauf.Koepfe(Kern).Kopf(Kern.Bild(p.Kletterer, p.Todestag ?? K.Heute, k is null ? null : new Befinden(0, (int)k.Energie, (int)(k.Verfassung / 25) * 25, Koerperregeln.Schlimmste(k) >= Stufe.Schwer)), Zustandsbild.Farbe(k, !p.Lebt));
    }
    /// <summary>Das Wort neben dem Kopf, text und art (ok oder achtung).</summary>
    protected JsonObject Zustand(int wer) => K.Bestand[wer].Lebt ? Zustandstext.Von(Kern.Texte, K.Leute.KoerperAmBerg(wer)) : Zustandstext.Tot(Kern.Texte);

    /// <summary>Eine Fahrt, wie sie auf mehreren Seiten steht.</summary>
    protected JsonObject FahrtWerte(Fahrt f) => new()
    {
        ["nr"] = f.Nr, ["ziel"] = K.Regeln.Berge[f.Ziel].Name, ["art"] = f.Art.ToString().ToLowerInvariant(), ["stand"] = f.Stand.ToString().ToLowerInvariant(), ["von"] = F.TagMonat(f.Abreise), ["bis"] = F.TagMonat(f.Rueckkehr),
        // Für den Zeitstrahl: Tage ab heute
        ["ab_tag"] = f.Abreise.DayNumber - K.Heute.DayNumber, ["bis_tag"] = f.Rueckkehr.DayNumber - K.Heute.DayNumber, ["leiter"] = NameVon(f.Leiter), ["leute"] = Texte(f.Leute.Where(w => w != K.Spieler).Select(NameVon)), ["darf_los"] = K.Expeditionen.DarfLos(f.Nr),
    };
    protected const string FahrtText = "je nr, ziel, art, stand, von, bis, ab_tag und bis_tag (Tage ab heute, für den Zeitstrahl), leiter, leute (die anderen) und darf_los (nein, solange die Genehmigung fehlt)";
}

/// <summary>Was die Seiten im World Mode sich gemeinsam merken, solange das Spiel offen ist. Nichts davon gehört in den Spielstand.</summary>
internal sealed class Karriereablauf
{
    public Vorlauf? Zuletzt;
    /// <summary>Wen die Seite Climbers zeigt: seine Nummer, bei Toten von vor 1963 der Name. Leer heißt die eigene Figur.</summary>
    public string Wer = "", Reiter = "profil";
    public void Zeige(string wer) => (Wer, Reiter) = (wer, "profil");
    private Karrierewelt? _welt;
    /// <summary>Ein anderer Spielstand oder ein anderer Spieler, dann ist nichts mehr aufgeschlagen.</summary>
    public void Gilt(Karrierewelt k) { if (ReferenceEquals(_welt, k)) return; if (_welt is not null) { (Zuletzt, Plan, Fahrt, Frage, Meldung, Absagen, NeuerTraum, Uebersprungen) = (null, new(), 0, 0, "", 0, false, default); Eingeladen.Clear(); Zeige(""); } _welt = k; }
    /// <summary>Die Tour, die gerade geplant wird, und die geplante Fahrt, die gerade zu sehen ist.</summary>
    public Tourplan Plan = new(); public int Fahrt; public long Frage;
    /// <summary>Was gerade passiert ist, zum Beispiel wer abgesagt hat, welche Fahrt man gerade absagen will und wen man schon eingeladen hat.</summary>
    public string Meldung = ""; public int Absagen; public bool NeuerTraum; public readonly HashSet<(int Fahrt, int Wer)> Eingeladen = new();
    /// <summary>Die Führung, die heute beginnt und übersprungen ist, nach ihrem ersten Tag.</summary>
    public DateOnly Uebersprungen;
    private Kopfangaben? _koepfe;
    public Kopfangaben Koepfe(Spielkern kern) => _koepfe ??= new Kopfangaben();
}

/// <summary>World: die Karte, die gewählte Gegend, wer wo ist und die News (oberflaeche/world.png).</summary>
public sealed class WeltSeite : Karriereseite
{
    private int _gebiet;
    private string _suche = "", _berg = "";

    internal WeltSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Welt, "World, die Karte mit allen Gegenden (P304)",
        new Angabe("gegenden", Typ.Liste, "die Punkte der Karte, je nr, name, breite, laenge, ziele (Zahl der Berge), gute_zeit (ja, wenn der Monat gerade passt) und leute (so viele Teams sind dort, die man kennt)"),
        new Angabe("gegend", Typ.Objekt, "die gewählte, nr, name, monate (die guten, 1 bis 12) und berge (je id, name, hoehe, routen und geschafft), leer ohne Wahl"),
        new Angabe("suche", Typ.Text, "wonach gerade gesucht wird"),
        new Angabe("gefunden", Typ.Liste, "Berge zur Suche, je id, name und gegend, höchstens 20"),
        new Angabe("wer_ist_wo", Typ.Liste, "Who is where, Fahrten von Leuten, die man kennt, " + FahrtText),
        new Angabe("berg", Typ.Objekt, "die Geschichte eines Bergs, id, name, hoehe und geschichte (je datum, art, route, wer), leer ohne Wahl"),
        new Angabe("news", Typ.Liste, "Mountain News, je text und datum (Thema 7)"))
    {
        Auswahl("berg", "Die Geschichte eines Bergs (Antwort werte)", d => { _berg = Text(d, "id"); return null; }, new Angabe("id", Typ.Text, "Kennung des Bergs, leer für keinen"));
        Auswahl("gegend", "Eine Gegend auf der Karte (Antwort werte)", d => { _gebiet = Zahl(d, "nr"); return null; }, new Angabe("nr", Typ.Zahl, "Nummer der Gegend, 0 für keine"));
        Auswahl("suchen", "Find a mountain or route (Antwort werte)", d => { _suche = Text(d, "text").Trim(); return null; }, new Angabe("text", Typ.Text, "was geschrieben steht"));
    }

    private ILookup<int, Berginfo>? _nachGebiet;
    protected override void Fuelle(JsonObject o)
    {
        _nachGebiet ??= K.Regeln.Berge.Alle.ToLookup(b => b.Gebiet);
        var bekannt = K.SpielerLebt ? K.Beziehungen.Bekannte(K.Spieler) : Array.Empty<int>();
        var fahrten = bekannt.SelectMany(K.Fahrten.Von).Where(f => f.Laeuft).DistinctBy(f => f.Nr).OrderBy(f => f.Nr).ToList();
        o["gegenden"] = Liste(_nachGebiet.Select(g => new JsonObject
        {
            ["nr"] = g.Key, ["name"] = g.First().Gebietsname, ["breite"] = Math.Round(g.Average(b => b.Breite), 2), ["laenge"] = Math.Round(g.Average(b => b.Laenge), 2), ["ziele"] = g.Count(),
            ["gute_zeit"] = K.Zeit.GuteMonate(g.First().Id).Contains(K.Heute.Month), ["leute"] = fahrten.Count(f => K.Regeln.Berge[f.Ziel].Gebiet == g.Key),
        }));
        o["gegend"] = !_nachGebiet.Contains(_gebiet) ? new JsonObject() : new JsonObject
        {
            ["nr"] = _gebiet, ["name"] = _nachGebiet[_gebiet].First().Gebietsname, ["monate"] = new JsonArray(K.Zeit.GuteMonate(_nachGebiet[_gebiet].First().Id).Select(m => (JsonNode?)m).ToArray()),
            ["berge"] = Liste(_nachGebiet[_gebiet].OrderByDescending(b => b.Routen).ThenBy(b => b.Name, StringComparer.Ordinal).Select(b => new JsonObject { ["id"] = b.Id, ["name"] = b.Name, ["hoehe"] = F.Meter(b.Hoehe), ["routen"] = b.Routen, ["geschafft"] = K.Ruhm.SchonGeschafft(b.Id) })),
        };
        o["suche"] = _suche;
        o["gefunden"] = Liste(_suche.Length < 2 ? Array.Empty<JsonObject>() : K.Regeln.Berge.Alle.Where(b => b.Name.Contains(_suche, StringComparison.OrdinalIgnoreCase)).Take(20).Select(b => new JsonObject { ["id"] = b.Id, ["name"] = b.Name, ["gegend"] = b.Gebiet }));
        o["wer_ist_wo"] = Liste(fahrten.Select(FahrtWerte));
        o["berg"] = K.Regeln.Berge.Finde(_berg) is not { } b ? new JsonObject() : new JsonObject { ["id"] = b.Id, ["name"] = b.Name, ["hoehe"] = F.Meter(b.Hoehe), ["geschichte"] = Liste(K.Ruhm.ChronikAm(b.Id).Select(e => new JsonObject { ["datum"] = F.Tag(e.Tag), ["art"] = e.Art.ToString().ToLowerInvariant(), ["route"] = e.Route, ["wer"] = Texte(e.Wer.Count == 0 ? new[] { e.Name } : e.Wer.Select(NameVon)) })) };
        o["news"] = new JsonArray();
    }
}

/// <summary>Alle Seiten im World Mode. Eine neue kommt nur hier dazu.</summary>
public static class Karriereseiten
{
    public static IEnumerable<Seite> Alle(Spielkern k) { var a = new Karriereablauf(); return new Seite[] { new ZuhauseSeite(k, a), new VorhabenSeite(k, a), new WeltSeite(k, a), new PersonSeite(k, a), new AlleSeite(k, a), new EndeSeite(k, a), new FragenSeite(k, a), new PlanenSeite(k, a), new FahrtSeite(k, a), new ReiseSeite(k, a) }; }

    /// <summary>Meldet die Seiten an, sobald zum ersten Mal eine Karriere läuft. Der Prototyp merkt davon nichts.</summary>
    internal static void MeldeAn(Spielkern k)
    {
        if (k.Bruecke.Seiten.Any(s => s.Name == Karriereseitennamen.Zuhause)) return;
        foreach (var s in Alle(k)) k.Bruecke.Registriere(s);
    }
}
