using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Seiten.Spiel;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>Die Namen der Seiten im World Mode. Es gibt sie nur, solange eine Karriere läuft.</summary>
public static class Karriereseitennamen
{
    public const string Zuhause = "karriere_zuhause", Vorhaben = "karriere_vorhaben", Welt = "karriere_welt", Archiv = "karriere_archiv";
    /// <summary>Die vier Punkte im Menü links, in dieser Reihenfolge.</summary>
    public static readonly IReadOnlyList<string> Menue = new[] { Zuhause, Welt, Archiv, Vorhaben };
}

/// <summary>
/// Was alle Seiten im World Mode gemeinsam haben: die Leiste oben mit Datum, Geld und den drei Knöpfen zum Vorspulen, das Menü links und die eigene Figur (Entwürfe in oberflaeche/).
/// Die Schnittstellen stehen, die Oberfläche dazu baut Thema 8. Texte ohne eigene Regel kommen hier als Kennung, ihre Worte gehören in spiel/texte/karriere_zuhause.en.json und so weiter.
/// </summary>
public abstract class Karriereseite : WerteSeite
{
    protected Karrierewelt K => Kern.Karrierewelt ?? throw new InvalidOperationException("Es läuft keine Karriere");
    protected Formate F => Kern.Formate;
    /// <summary>Warum das Spiel zuletzt angehalten hat, gilt für alle Seiten.</summary>
    private readonly Karriereablauf _ablauf;

    private protected Karriereseite(Spielkern kern, Karriereablauf ablauf, string name, string text, params Angabe[] angaben) : base(kern, name, text, angaben.Prepend(KopfAngabe).ToArray())
    {
        _ablauf = ablauf;
        MitMenue();
        Auswahl("seite", "Ein Punkt im Menü links (Antwort zeige)", d => Karriereseitennamen.Menue.Contains(Text(d, "id")) ? Text(d, "id") : null, new Angabe("id", Typ.Text, "Name der Seite"));
        Auswahl("weiter", "1 day oder 1 week (Antwort werte)", d => { _ablauf.Zuletzt = K.Weiter(Math.Clamp(Zahl(d, "tage"), 1, 366)); return null; }, new Angabe("tage", Typ.Zahl, "so viele Tage"));
        Auswahl("bis_etwas_passiert", "Until something happens (Antwort werte)", _ => { _ablauf.Zuletzt = K.BisEtwasPassiert(); return null; });
    }

    private static readonly Angabe KopfAngabe = new("kopf", Typ.Objekt,
        "datum, ort, geld, gesund (ja oder nein), lage (zuhause, reise oder berg), seiten (Menü links, je id und an), offen (offene Fragen für das Zeichen am Menü), name und gesicht der eigenen Figur, halte (warum das Spiel angehalten hat, je grund und text)");

    protected sealed override JsonObject Werte()
    {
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
            ["datum"] = F.Tag(K.Heute), ["ort"] = ich is null ? "" : Kern.Anlage.OrtsName(ich.Kletterer.Heimat), ["geld"] = ich is { Lebt: true } ? F.Zahl(K.Geld.Konto(ich.Nummer)) : "",
            ["gesund"] = ich is { Lebt: true } && K.Leute.KrankBis(ich.Nummer) is null, ["lage"] = K.Lage.ToString().ToLowerInvariant(),
            ["seiten"] = Liste(Karriereseitennamen.Menue.Select(s => new JsonObject { ["id"] = s, ["an"] = s == Name })), ["offen"] = K.Fragen.Offen.Count,
            ["name"] = ich?.Name ?? "", ["gesicht"] = ich is null ? new JsonObject() : Gesicht(ich.Nummer),
            ["halte"] = Liste((_ablauf.Zuletzt?.Halte ?? Array.Empty<Halt>()).Select(h => new JsonObject { ["grund"] = h.Grund.ToString().ToLowerInvariant(), ["wer"] = NameVon(h.Wer), ["text"] = h.Text is { } t ? Kern.Texte.Hole(t) : "" })),
        };
    }

    protected static JsonArray Liste(IEnumerable<JsonNode> l) => new(l.Select(x => (JsonNode?)x).ToArray());
    protected static JsonArray Texte(IEnumerable<string> l) => new(l.Select(x => (JsonNode?)x).ToArray());
    /// <summary>Der Name einer Person, leer bei 0.</summary>
    protected string NameVon(int wer) => K.Bestand.Finde(wer)?.Name ?? "";
    protected string Land(Mensch p) => Kern.Texte.Hole(Bezeichnungen.Laender[p.Kletterer.Land]);
    protected JsonObject Gesicht(int wer) { var p = K.Bestand[wer]; return _ablauf.Koepfe(Kern).Kopf(Kern.Bild(p.Kletterer, p.Todestag ?? K.Heute), wer); }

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
    private Kopfangaben? _koepfe;
    public Kopfangaben Koepfe(Spielkern kern) => _koepfe ??= new Kopfangaben();
}

/// <summary>Home: was ansteht, die Woche, Post, Geld, Form und Familie (oberflaeche/home.png).</summary>
public sealed class ZuhauseSeite : Karriereseite
{
    internal ZuhauseSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Zuhause, "Home, was ansteht und wie es zuhause läuft (P77, P304)",
        new Angabe("fragen", Typ.Liste, "What now, offene Fragen, je nr, von, text, bis und antworten (Liste fertiger Texte)"),
        new Angabe("woche", Typ.Liste, "This week, sieben Tage ab Montag, je datum, tag (Kürzel), abstand (Tage ab heute), arbeit (ja oder nein), einzeln (ja, wenn nur dieser Tag anders ist), erste und zweite (je was und angabe, zweite kann leer sein)"),
        new Angabe("angebot", Typ.Liste, "Kennungen, die man in den Wochenplan legen kann"),
        new Angabe("termine", Typ.Liste, "die nächsten Termine, je datum und text"),
        new Angabe("post", Typ.Liste, "Mail, je nr, von, text und datum (Thema 7)"),
        new Angabe("arbeit", Typ.Objekt, "Work and money, beruf (Kennung), lohn, uebrig (im Monat) und konto"),
        new Angabe("form", Typ.Liste, "Shape and health, je id und fehlt (Punkte, die durch fehlende Form weg sind), für die vier Fähigkeiten, die rosten (P62)"),
        new Angabe("krank_bis", Typ.Text, "Datum, leer wenn gesund"),
        new Angabe("familie", Typ.Objekt, "Life at home, partner (ja oder nein) und kinder"),
        new Angabe("halte", Typ.Liste, "Bei was das Spiel anhält, je grund, an und fest (ja, wenn es sich nicht abschalten lässt)"),
        new Angabe("rueckblick", Typ.Liste, "Rückblick am Monatsende, je teil, datum und text"))
    {
        Auswahl("antworten", "Eine Frage beantworten (Antwort werte)", d => { K.Fragen.Beantworte(Zahl(d, "nr"), Zahl(d, "wahl")); return null; }, new Angabe("nr", Typ.Zahl, "Nummer der Frage"), new Angabe("wahl", Typ.Zahl, "Stelle der Antwort ab 0"));
        var tag = new[] { new Angabe("tag", Typ.Zahl, "Abstand in Tagen ab heute"), new Angabe("erste", Typ.Text, "Kennung"), new Angabe("erste_angabe", Typ.Text, "etwa die Fähigkeit, sonst leer"), new Angabe("zweite", Typ.Text, "Kennung, leer für einen ganzen Tag"), new Angabe("zweite_angabe", Typ.Text, "wie bei der ersten") };
        Auswahl("tag_setzen", "Nur diesen Tag anders belegen (Antwort werte)", d => { K.Kalender.SetzeTag(Datum(d), Plan(d)); return null; }, tag);
        Auswahl("wochentag_setzen", "Diesen Wochentag von jetzt an so belegen (Antwort werte)", d => { K.Kalender.SetzeWochentag(Datum(d).DayOfWeek, Plan(d)); return null; }, tag);
        Auswahl("tag_wie_immer", "An diesem Tag gilt wieder der Wochenplan (Antwort werte)", d => { K.Kalender.SetzeTag(Datum(d), null); return null; }, tag[0]);
        Auswahl("halt_setzen", "Bei diesem Grund anhalten oder nicht (Antwort werte)", d =>
        {
            if (Enum.TryParse<Anhaltegrund>(Text(d, "grund"), true, out var g) && !Kalender.Immer.Contains(g)) K.Kalender.SetzeHalt(g, d["an"]!.GetValue<bool>());
            return null;
        }, new Angabe("grund", Typ.Text, "Kennung des Grunds"), new Angabe("an", Typ.Wahrheit, "ja oder nein"));
        Auswahl("rueckblick_gelesen", "Der Rückblick ist gelesen (Antwort werte)", _ => { K.Rueckblick.Gelesen(); return null; });

        DateOnly Datum(JsonObject d) => K.Heute.AddDays(Math.Clamp(Zahl(d, "tag"), 0, 366));
        static Tagesplan Plan(JsonObject d) => new(new Tat(Text(d, "erste"), Text(d, "erste_angabe")), Text(d, "zweite") is { Length: > 0 } z ? new Tat(z, Text(d, "zweite_angabe")) : null);
    }

    private static readonly Faehigkeit[] Rostet = { Faehigkeit.Fels, Faehigkeit.Eis, Faehigkeit.Ausdauer, Faehigkeit.Kraft };

    protected override void Fuelle(JsonObject o)
    {
        int ich = K.Spieler;
        bool lebt = K.SpielerLebt;
        var montag = K.Heute.AddDays(-(((int)K.Heute.DayOfWeek + 6) % 7));
        o["fragen"] = Liste(K.Fragen.Offen.Select(f => new JsonObject { ["nr"] = f.Nr, ["von"] = NameVon(f.Von), ["text"] = Kern.Texte.Hole(f.Text), ["bis"] = F.TagMonat(f.Bis), ["antworten"] = Texte(f.Antworten.Select(Kern.Texte.Hole)) }));
        o["woche"] = Liste(Enumerable.Range(0, lebt ? 7 : 0).Select(i =>
        {
            var t = montag.AddDays(i);
            var b = K.Kalender.Am(t);
            JsonObject Als(Tat? x) => x is null ? new JsonObject() : new JsonObject { ["was"] = x.Was, ["angabe"] = x.Angabe };
            return new JsonObject { ["datum"] = F.TagMonat(t), ["tag"] = F.Wochentag(t), ["abstand"] = t.DayNumber - K.Heute.DayNumber, ["arbeit"] = K.Geld.Arbeitet(ich, t), ["einzeln"] = K.Kalender.Einzeln(t), ["erste"] = Als(b.Erste), ["zweite"] = Als(b.Zweite) };
        }));
        o["angebot"] = Texte(K.Kalender.Angebot.Order(StringComparer.Ordinal));
        o["termine"] = Liste(K.Kalender.Termine.Take(8).Select(t => new JsonObject { ["datum"] = F.TagMonat(t.Tag), ["text"] = Kern.Texte.Hole(t.Text) }));
        o["post"] = new JsonArray();
        o["arbeit"] = lebt ? new JsonObject { ["beruf"] = K.Geld.Beruf(ich), ["lohn"] = F.Zahl(K.Geld.Lohn(ich)), ["uebrig"] = F.Zahl(K.Geld.Ueberschuss(ich)), ["konto"] = F.Zahl(K.Geld.Konto(ich)) } : new JsonObject();
        o["form"] = Liste((lebt ? Rostet : Array.Empty<Faehigkeit>()).Select(f => new JsonObject { ["id"] = f.Code(), ["fehlt"] = Math.Round(K.Leute.FehltForm(ich, f), 2) }));
        o["krank_bis"] = lebt && K.Leute.KrankBis(ich) is { } bis ? F.TagMonat(bis) : "";
        o["familie"] = lebt ? new JsonObject { ["partner"] = K.Beziehungen.HatPartner(ich), ["kinder"] = K.Beziehungen.Kinder(ich) } : new JsonObject();
        o["halte"] = Liste(Enum.GetValues<Anhaltegrund>().Select(g => new JsonObject { ["grund"] = g.ToString().ToLowerInvariant(), ["an"] = K.Kalender.HaeltBei(g), ["fest"] = Kalender.Immer.Contains(g) }));
        o["rueckblick"] = Liste(K.Rueckblick.Zeilen.Select(z => new JsonObject { ["teil"] = z.Teil.ToString().ToLowerInvariant(), ["datum"] = F.TagMonat(z.Tag), ["text"] = Kern.Texte.Hole(z.Text) }));
    }
}

/// <summary>Planning: der Traum, die nächsten zwei Jahre, was geplant ist und Ideen (oberflaeche/planning.png).</summary>
public sealed class VorhabenSeite : Karriereseite
{
    internal VorhabenSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Vorhaben, "Planning, der Traum und die nächsten zwei Jahre (P217, P304)",
        new Angabe("traum", Typ.Objekt, "Your dream, nr (in daten/ziele.json) und berg (Name, kann leer sein), leer ohne Traum"),
        new Angabe("ideen", Typ.Liste, "Ideas, wie der Traum, je nr und berg"),
        new Angabe("fahrten", Typ.Liste, "Geplantes und Laufendes, " + FahrtText))
    {
        Auswahl("absagen", "Eine geplante Fahrt absagen (Antwort werte)", d =>
        {
            if (K.Fahrten.Finde(Zahl(d, "nr")) is { Stand: Fahrtstand.Geplant } f && f.Leute.Contains(K.Spieler))
                if (f.Leiter == K.Spieler) K.Fahrten.SageAb(f, Platzgrund.Abgesagt); else K.Fahrten.Heraus(f, K.Spieler, Ausfallgrund.Abgesagt);
            return null;
        }, new Angabe("nr", Typ.Zahl, "Nummer der Fahrt"));
    }

    protected override void Fuelle(JsonObject o)
    {
        JsonObject Als(Vorsatz? v) => v is null ? new JsonObject() : new JsonObject { ["nr"] = v.Nr, ["berg"] = K.Regeln.Berge.Finde(v.Berg)?.Name ?? "" };
        bool lebt = K.SpielerLebt;
        o["traum"] = Als(lebt ? K.Planung.Lebenstraum(K.Spieler) : null);
        o["ideen"] = Liste((lebt ? K.Planung.Ziele(K.Spieler) : Array.Empty<Vorsatz>()).Select(Als));
        o["fahrten"] = Liste(K.Fahrten.Von(K.Spieler).Select(FahrtWerte));
    }
}

/// <summary>World: die Karte, die gewählte Gegend, wer wo ist und die News (oberflaeche/world.png).</summary>
public sealed class WeltSeite : Karriereseite
{
    private int _gebiet;
    private string _suche = "";

    internal WeltSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Welt, "World, die Karte mit allen Gegenden (P304)",
        new Angabe("gegenden", Typ.Liste, "die Punkte der Karte, je nr, name, breite, laenge, ziele (Zahl der Berge), gute_zeit (ja, wenn der Monat gerade passt) und leute (so viele Teams sind dort, die man kennt)"),
        new Angabe("gegend", Typ.Objekt, "die gewählte, nr, name, monate (die guten, 1 bis 12) und berge (je id, name, hoehe, routen und geschafft), leer ohne Wahl"),
        new Angabe("suche", Typ.Text, "wonach gerade gesucht wird"),
        new Angabe("gefunden", Typ.Liste, "Berge zur Suche, je id, name und gegend, höchstens 20"),
        new Angabe("wer_ist_wo", Typ.Liste, "Who is where, Fahrten von Leuten, die man kennt, " + FahrtText),
        new Angabe("news", Typ.Liste, "Mountain News, je text und datum (Thema 7)"))
    {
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
        o["news"] = new JsonArray();
    }
}

/// <summary>Climbers: alle Kletterer, das Profil mit seiner Geschichte und die Geschichte eines Bergs (oberflaeche/all_climbers.png, your_history.png, mountain_history.png).</summary>
public sealed class ArchivSeite : Karriereseite
{
    private int _wer;
    private string _berg = "", _suche = "", _nur = "alle";
    private static readonly string[] Filter = { "alle", "aktiv", "aufgehoert", "tot", "bekannt" };
    /// <summary>So viele Zeilen zeigt die Liste, die mit dem größten Lebenswerk zuerst.</summary>
    private const int Zeilen = 100;

    internal ArchivSeite(Spielkern kern, Karriereablauf ablauf) : base(kern, ablauf, Karriereseitennamen.Archiv, "Climbers, alle Kletterer und ihre Geschichte (P211, P304)",
        new Angabe("filter", Typ.Text, "alle, aktiv, aufgehoert, tot oder bekannt"),
        new Angabe("suche", Typ.Text, "wonach gerade gesucht wird"),
        new Angabe("leute", Typ.Liste, "All climbers nach Lebenswerk, höchstens 100, je nr, name, geboren (Jahr), land, stand (aktiv, halbrente, rente oder tot), gestorben (Jahr oder leer), lebenswerk und ich"),
        new Angabe("person", Typ.Objekt, "das gewählte Profil, nr, name, alter, land, ort, ansehen, ruhm, kennt_mich, gesicht und geschichte (je datum, art, ziel, route), leer ohne Wahl"),
        new Angabe("berg", Typ.Objekt, "die Geschichte eines Bergs, id, name, hoehe und geschichte (je datum, art, route, wer), leer ohne Wahl"))
    {
        Auswahl("person", "Jemanden anklicken (Antwort werte)", d => { _wer = Zahl(d, "nr"); return null; }, new Angabe("nr", Typ.Zahl, "Nummer, 0 für niemanden"));
        Auswahl("berg", "Die Geschichte eines Bergs (Antwort werte)", d => { _berg = Text(d, "id"); return null; }, new Angabe("id", Typ.Text, "Kennung des Bergs, leer für keinen"));
        Auswahl("filtern", "Everyone, Climbing, Retired, Dead oder People I know (Antwort werte)", d => { if (Filter.Contains(Text(d, "nur"))) _nur = Text(d, "nur"); return null; }, new Angabe("nur", Typ.Text, "alle, aktiv, aufgehoert, tot oder bekannt"));
        Auswahl("suchen", "Find a climber (Antwort werte)", d => { _suche = Text(d, "text").Trim(); return null; }, new Angabe("text", Typ.Text, "was geschrieben steht"));
    }

    protected override void Fuelle(JsonObject o)
    {
        bool Zeigen(Mensch p) => (_suche.Length == 0 || p.Name.Contains(_suche, StringComparison.OrdinalIgnoreCase)) && _nur switch
        {
            "aktiv" => p.Lebt && K.Ruhm.Stand(p.Nummer) == Karrierestand.Aktiv, "aufgehoert" => p.Lebt && K.Ruhm.Stand(p.Nummer) != Karrierestand.Aktiv, "tot" => !p.Lebt,
            "bekannt" => K.Spieler != 0 && K.Beziehungen.Kennt(K.Spieler, p.Nummer), _ => true,
        };
        JsonObject Eintrag(Chronikeintrag e) => new() { ["datum"] = F.Tag(e.Tag), ["art"] = e.Art.ToString().ToLowerInvariant(), ["ziel"] = K.Regeln.Berge.Finde(e.Ziel)?.Name ?? "", ["route"] = e.Route, ["wer"] = Texte(e.Wer.Count == 0 ? new[] { e.Name } : e.Wer.Select(NameVon)) };
        o["filter"] = _nur;
        o["suche"] = _suche;
        o["leute"] = Liste(K.Bestand.Alle.Where(p => p.Art != Personenart.Angehoeriger && Zeigen(p)).Select(p => (P: p, Werk: K.Ruhm.Lebenswerk(p.Nummer))).OrderByDescending(x => x.Werk).ThenBy(x => x.P.Nummer).Take(Zeilen).Select(x => new JsonObject
        {
            ["nr"] = x.P.Nummer, ["name"] = x.P.Name, ["geboren"] = x.P.Kletterer.Geburtstag.Year, ["land"] = Land(x.P), ["stand"] = x.P.Lebt ? K.Ruhm.Stand(x.P.Nummer).ToString().ToLowerInvariant() : "tot",
            ["gestorben"] = x.P.Todestag is { } t ? t.Year.ToString(System.Globalization.CultureInfo.InvariantCulture) : "", ["lebenswerk"] = F.Zahl(x.Werk), ["ich"] = x.P.Nummer == K.Spieler,
        }));
        o["person"] = K.Bestand.Finde(_wer) is not { } m ? new JsonObject() : new JsonObject
        {
            ["nr"] = m.Nummer, ["name"] = m.Name, ["alter"] = K.Bestand.Alter(m.Nummer), ["land"] = Land(m), ["ort"] = Kern.Anlage.OrtsName(m.Kletterer.Heimat), ["ansehen"] = F.Zahl(K.Ruhm.Ansehen(m.Nummer)), ["ruhm"] = F.Zahl(K.Ruhm.Ruhm(m.Nummer)),
            ["kennt_mich"] = K.Spieler != 0 && K.Beziehungen.Kennt(m.Nummer, K.Spieler), ["gesicht"] = Gesicht(m.Nummer), ["geschichte"] = Liste(K.Ruhm.ChronikVon(m.Nummer).Select(Eintrag)),
        };
        o["berg"] = K.Regeln.Berge.Finde(_berg) is not { } b ? new JsonObject() : new JsonObject { ["id"] = b.Id, ["name"] = b.Name, ["hoehe"] = F.Meter(b.Hoehe), ["geschichte"] = Liste(K.Ruhm.ChronikAm(b.Id).Select(Eintrag)) };
    }
}

/// <summary>Alle Seiten im World Mode. Eine neue kommt nur hier dazu.</summary>
public static class Karriereseiten
{
    public static IEnumerable<Seite> Alle(Spielkern k) { var a = new Karriereablauf(); return new Seite[] { new ZuhauseSeite(k, a), new VorhabenSeite(k, a), new WeltSeite(k, a), new ArchivSeite(k, a) }; }

    /// <summary>Meldet die Seiten an, sobald zum ersten Mal eine Karriere läuft. Der Prototyp merkt davon nichts.</summary>
    internal static void MeldeAn(Spielkern k)
    {
        if (k.Bruecke.Seiten.Any(s => s.Name == Karriereseitennamen.Zuhause)) return;
        foreach (var s in Alle(k)) k.Bruecke.Registriere(s);
    }
}
