using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Seiten.Spiel;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>Die Namen der Seiten im World Mode. Es gibt sie nur, solange eine Karriere läuft.</summary>
public static class Karriereseitennamen
{
    public const string Zuhause = "karriere_zuhause", Vorhaben = "karriere_vorhaben", Welt = "karriere_welt", Leute = "karriere_person", Alle = "karriere_alle", Ende = "karriere_ende", Reise = "karriere_reise", Frage = "karriere_frage", Tour = "karriere_tour", Fahrt = "karriere_fahrt", Anreise = "karriere_anreise";
    /// <summary>Die Seiten aus WM-SEITEN Teil D. Man kommt von einer der vier oder von einer Fahrt dorthin.</summary>
    public const string Ausruestung = "karriere_ausruestung", Woche = "karriere_woche", Arbeit = "karriere_arbeit", Kredit = "karriere_kredit", Buecher = "karriere_buecher", Wohnung = "karriere_wohnung", Familie = "karriere_familie", Tagebuch = "karriere_tagebuch", Post = "karriere_post",
        Kalender = "karriere_kalender", Zeitung = "karriere_zeitung", Genehmigung = "karriere_genehmigung", Leiten = "karriere_leiten", Verein = "karriere_verein", Halle = "karriere_halle", Mentor = "karriere_mentor", Berg = "karriere_berg";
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
        Entscheidung("weiter_bis", "To a date, bis zum Morgen dieses Tages (Antwort werte, nach dem Tod zeige mit dem Rückblick)", d => DateOnly.TryParseExact(Text(d, "datum"), "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var tag) && tag.DayNumber - K.Heute.DayNumber is > 0 and <= 366 and var n ? Vor(n) : null, new Angabe("datum", Typ.Text, "Jahr-Monat-Tag"));
        Auswahl("fragen", "Das Zeichen mit der Zahl, alles noch einmal ansehen, was offen ist (Antwort zeige)", _ => K.Fragen.Offen.Count > 0 ? Karriereseitennamen.Frage : null);
        Auswahl("person", "Jemanden anklicken, von jeder Seite aus (Antwort zeige mit seinem Profil)", d => { _ablauf.Zeige(Text(d, "id")); return Karriereseitennamen.Leute; }, new Angabe("id", Typ.Text, "Nummer, bei Toten von vor 1963 der Name"));
        Auswahl("ich", "Das eigene Bild unten links (Antwort zeige mit dem eigenen Profil)", _ => { _ablauf.Zeige(K.Spieler.ToString(System.Globalization.CultureInfo.InvariantCulture)); return Karriereseitennamen.Leute; });
        Auswahl("rueckblick", "Zum Rückblick, wenn die Karriere vorbei ist (Antwort zeige)", _ => Vorbei ? Karriereseitennamen.Ende : null);
    }

    /// <summary>Tot oder aufgehört. Dann vergeht keine Zeit mehr, bis jemand anderes weiterspielt.</summary>
    protected bool Vorbei => !K.SpielerLebt || K.Ruhm.Stand(K.Spieler) == Karrierestand.Rente;
    /// <summary>Wie es zu Ende ging, wenn er noch lebt: selbst aufgehört oder aus dem Kader geflogen (WM-NACHFIX 3, 5B N7).</summary>
    protected string Schlusssatz => T(K.Expeditionen.StaatPlant(K.Spieler) && K.Beziehungen.Tagebuch.Any(z => z.Text.Schluessel == "karriere_expeditionen.staat_raus") ? "karriere_ende.rausgeworfen" : "karriere_ende.aufgehoert", ("alter", K.Bestand.Alter(K.Spieler)));
    private static string Iso(DateOnly t) => t.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
    private string? Vor(int tage) { if (Kern.Ablauf.Offen == Karriereseitennamen.Frage) return null; /* darunter läuft keine Zeit, auch nicht nach einem schnellen zweiten Druck */ if (Vorbei) return Karriereseitennamen.Ende; string? hin = Zeitlauf.Weiter(this, _ablauf, K, tage); return Vorbei ? Karriereseitennamen.Ende : hin; }
    /// <summary>Welcher Punkt im Menü leuchtet.</summary>
    protected virtual string Menuepunkt => Name;

    private static readonly Angabe KopfAngabe = new("kopf", Typ.Objekt,
        "zeit (fertige Texte für die Knöpfe tag, woche, monat, datum und bis, monat_tage, ab und hoechstens für das Datumsfeld, frei, nein, solange am Berg erst etwas zu tun ist, und grund, warum nicht), datum, ort, geld, gesund (ja oder nein), zustand (text und art ok oder achtung), lage (zuhause, reise oder berg), seiten (Menü links, je id, name und an), vorbei (ja, wenn er tot ist oder aufgehört hat), offen und fragen (wie viele Fragen offen sind, für das Zeichen oben, und wie es heißt), name und gesicht der eigenen Figur, halte (warum das Spiel angehalten hat, je grund und text, ohne Fragen und Einladungen, die gehen als Blatt auf)");

    private Karrierewelt? _welt; private (int, DateOnly) _besuch;
    /// <summary>Wer weggeht oder Zeit vergehen lässt, hat auf eine Nachfrage Nein gesagt, und was nur angezeigt umgestellt war, gilt nicht (WM-FUNDE 2, O F6 und F36).</summary>
    protected virtual void Vergiss() { }
    /// <summary>Ein anderer Spielstand oder ein anderer Spieler: Was man vorher gesucht und aufgeschlagen hatte, gilt nicht mehr.</summary>
    protected virtual void VonVorn() { }
    protected sealed override JsonObject Werte()
    {
        _ablauf.Gilt(K); if (!ReferenceEquals(_welt, K)) { _welt = K; VonVorn(); }
        if (_besuch != (Kern.Ablauf.Wechsel, K.Heute)) { _besuch = (Kern.Ablauf.Wechsel, K.Heute); Vergiss(); }
        var o = new JsonObject { ["kopf"] = Kopf() };
        Fuelle(o);
        return o;
    }

    /// <summary>Alles unter der Leiste.</summary>
    protected abstract void Fuelle(JsonObject o);


    /// <summary>„Du bist am Berg“ steht nur da, solange es stimmt, nicht auf dem Heimweg und nicht nach dem Tod (WM-FUNDE, S F25).</summary>
    private bool Gilt(Halt h) => h.Grund is not (Anhaltegrund.Frage or Anhaltegrund.Einladung) && (h.Grund != Anhaltegrund.AmBerg || K.SpielerLebt && K.SpielerAmBerg is not null) && (K.SpielerLebt || h.Wer != K.Spieler);
    private JsonObject Kopf()
    {
        var ich = K.Bestand.Finde(K.Spieler);
        return new JsonObject
        {
            ["datum"] = F.Tag(K.Heute), ["ort"] = ich is null ? "" : Wo(ich), ["geld"] = ich is { Lebt: true } ? T("karriere_zuhause.geld", ("m", F.Zahl(K.Geld.Konto(ich.Nummer)))) : "",
            ["zeit"] = new JsonObject { ["tag"] = T("karriere_zuhause.ein_tag"), ["woche"] = T("karriere_zuhause.eine_woche"), ["bis"] = T("karriere_zuhause.bis_etwas"), ["monat"] = T("karriere_zuhause.ein_monat"), ["monat_tage"] = K.Heute.AddMonths(1).DayNumber - K.Heute.DayNumber, ["datum"] = T("karriere_zuhause.bis_datum"), ["ab"] = Iso(K.Heute.AddDays(1)), ["hoechstens"] = Iso(K.Heute.AddDays(366)), ["frei"] = !Vorbei && K.SpielerAmBerg is null, ["grund"] = !Vorbei && K.SpielerAmBerg is { } amBerg ? T(Karriereregeln.IstAbenteuer(amBerg.Ziel) ? "karriere_zuhause.erst_am_ziel" : "karriere_zuhause.erst_am_berg") : "" },
            ["gesund"] = ich is { Lebt: true } && K.Leute.KrankBis(ich.Nummer) is null, ["zustand"] = ich is null ? new JsonObject() : Zustand(ich.Nummer), ["lage"] = K.Lage.ToString().ToLowerInvariant(),
            ["fragen"] = T("karriere_zuhause.fragen_offen"), ["seiten"] = Liste(Karriereseitennamen.MenueVon(K).Select(s => new JsonObject { ["id"] = s, ["name"] = T("karriere_zuhause.nav_" + s["karriere_".Length..]), ["an"] = s == Menuepunkt })), ["vorbei"] = Vorbei, ["offen"] = K.Fragen.Offen.Count,
            ["name"] = ich?.Name ?? "", ["gesicht"] = ich is null ? new JsonObject() : Gesicht(ich.Nummer),
            ["halte"] = Liste((_ablauf.Zuletzt?.Halte ?? Array.Empty<Halt>()).Where(Gilt).Select(h => new JsonObject { ["grund"] = h.Grund.ToString().ToLowerInvariant(), ["wer"] = NameVon(h.Wer), ["id"] = h.Wer != 0 && h.Wer != K.Spieler && K.Bestand.Finde(h.Wer) is not null ? Nr(h.Wer) : "", ["text"] = Satz(h.Text ?? K.Haltsatz(h.Grund, h.Wer)) })),
        };
    }

    protected string T(string schluessel, params (string, object)[] werte) => Kern.Texte.Hole(schluessel, werte);
    protected string Bergname(string ziel) => K.Regeln.Berge.Finde(ziel) is { } b ? Karriereregeln.IstAbenteuer(ziel) ? Kern.Texte.Name(b.Name) : K.Zeit.KarteVon(ziel) is { Length: > 0 } karte ? Kern.Texte.Name(Kern.Bergnamen.Ort(karte, b.Name, Kern.Texte.Sprache == MountainMaster.Kern.Texte.Grundsprache)) : Kern.Texte.Name(b.Name) : ziel;
    /// <summary>Wo er gerade steckt: zuhause, unterwegs, am Berg oder dort geblieben.</summary>
    private string Wo(Mensch ich) => !ich.Lebt ? "" : K.Fahrten.Laufende(ich.Nummer) is { } f ? T("karriere_reise.ort_" + f.Stand.ToString().ToLowerInvariant(), ("berg", Bergname(f.Ziel))) : K.Zeit.ImKrankenhaus(ich.Nummer) is not null ? T("karriere_zuhause.ort_krankenhaus") : K.Zeit.HeimAm(ich.Nummer) is not null ? T("karriere_reise.ort_rueckreise") : K.Zeit.WohntBei(ich.Nummer) is { Length: > 0 } dort ? T("karriere_reise.ort_dort", ("berg", Bergname(dort))) : Ort(ich.Kletterer.Heimat);

    /// <summary>Ein fertiger Satz. Werte, die selbst ein Text sind, und Tage wie 1963-02-10 kommen in der Sprache und Schreibweise des Spielers.</summary>
    protected string Satz(TextRef t) => MountainMaster.Kern.Karriere.Ruhm.Ruhmtexte.Satz(Kern.Texte, t);
    protected string Ort(string ort) => Spielwerte.Ortsname(Kern, ort);
    protected static string Nr(int wer) => wer.ToString(System.Globalization.CultureInfo.InvariantCulture);
    /// <summary>Was die Seiten über den Lebenslauf und das Beenden wissen. In Prüfungen mit Platzhaltern gibt es das nicht.</summary>
    internal MountainMaster.Kern.Seiten.Karriere.Seitenthema? Lebenslauf => K.Seiten as Seitenthema;

    protected static JsonArray Liste(IEnumerable<JsonNode> l) => new(l.Select(x => (JsonNode?)x).ToArray());
    protected static JsonArray Texte(IEnumerable<string> l) => new(l.Select(x => (JsonNode?)x).ToArray());
    /// <summary>Der Name einer Person, leer bei 0.</summary>
    /// <summary>Für Texte, die für Frauen und Männer verschieden sind, etwa Leiterin und Leiter (TEXTE 3).</summary>
    protected (string, object) Frau(int wer) => ("frau", K.Bestand.Finde(wer)?.Kletterer.Frau == true ? 1 : 0);
    /// <summary>Eine Gegend in der Sprache des Spiels. In den Daten steht sie deutsch.</summary>
    protected string Gebietsname(Berginfo b) { string g = MountainMaster.Kern.Karriere.Ruhm.Ruhmtexte.Gebiet(Kern.Texte, b); return g.StartsWith('@') ? T(g[1..]) : g; }
    protected string NameVon(int wer) => K.Bestand.Finde(wer)?.Name ?? "";
    /// <summary>Das Land zu einem deutschen Namen, wie ihn Genehmigungen und Geldgeber führen.</summary>
    protected string Landname(string deutsch)
    {
        if (deutsch.Length == 0) return ""; if (Bezeichnungen.Laender.Keys.FirstOrDefault(k => K.Regeln.LandDeutsch(k) == deutsch) is { } code) return T(Bezeichnungen.Laender[code]);
        string s = MountainMaster.Kern.Karriere.Ruhm.Ruhmtexte.Land(deutsch)[1..]; return Kern.Texte.Gibt(s) ? T("karriere_genehmigung.landname", ("land", "@" + s)) : deutsch;
    }
    protected string Land(Mensch p) => Kern.Texte.Hole(Bezeichnungen.Laender[p.Kletterer.Land]);
    /// <summary>Der Kopf einer Person. Der Grund dahinter zeigt, wie es ihr geht (Merkliste 56).</summary>
    protected JsonObject Gesicht(int wer)
    {
        // Wie es jemandem geht, sieht man nur bei Leuten, die man kennt, und nur so, wie man es zuletzt erfahren hat. Fremde haben die normale Farbe (Auftraggeber, 01.01.2027)
        var p = K.Bestand[wer]; var k = p.Lebt && Erfaehrt(wer) ? K.Leute.KoerperAmBerg(wer) : null; var farbe = !p.Lebt ? Zustandsfarbe.Grau : Erfaehrt(wer) ? Seitenthema.FarbeHeute(K, wer) : K.SpielerLebt && K.Beziehungen.Kennt(K.Spieler, wer) ? (K.Seiten as Seitenthema)?.ZuletztGesehen(wer) ?? Zustandsfarbe.Gruen : Zustandsfarbe.Gruen;
        return _ablauf.Koepfe(Kern).Kopf(Kern.Bild(p.Kletterer, p.Todestag ?? K.Heute, k is null ? null : new Befinden(0, (int)k.Energie, (int)(k.Verfassung / 25) * 25, Koerperregeln.Schlimmste(k) >= Stufe.Schwer)), farbe);
    }
    /// <summary>Erfährt man gerade, was er macht und wie es ihm geht? Von sich selbst, von Freunden, von Bekannten aus der eigenen Gegend und von allen, mit denen man unterwegs ist.</summary>
    protected bool Erfaehrt(int wer) => K.Spieler != 0 && (wer == K.Spieler || (K.Seiten as Seitenthema)?.ErfaehrtZustand(wer) == true);
    /// <summary>Von den Toten früherer Zeiten gibt es keinen Kletterer, aber ein Bild: gewürfelt aus dem Namen, also immer dasselbe.</summary>
    protected JsonObject Altgesicht(MountainMaster.Kern.Karriere.Altprofil a)
    {
        long zahl = a.Name.Aggregate(7L, (h, c) => (h * 131 + c) % 1_000_003); string vor = a.Name.Split(' ')[0]; var namen = Kern.Anlage.Namen; var k = new Kletterer { Vorname = vor, Frau = namen.NurFrauen(vor), Geburtstag = new DateOnly(a.Geboren, 7, 1), Land = a.Land, Heimat = a.Heimat, Zahl = zahl, Entstanden = 1, Namensliste = namen.Laender.Contains(a.Land) ? namen.Kultur(zahl, a.Land, namen.Orte(a.Land).First(), a.Geboren) : namen.Listen.First() };
        // Bilder gibt es ab 1960, so alt wie bei seinem Tod
        int heute = Startregeln.ErstesJahr; k.Geburtstag = new DateOnly(heute - Math.Max(18, a.Gestorben - a.Geboren), 7, 1); k.Entstanden = heute; return _ablauf.Koepfe(Kern).Kopf(Kern.Bild(k, new DateOnly(heute, 12, 31)), Zustandsfarbe.Grau);
    }
    /// <summary>Das Wort neben dem Kopf, text und art (ok oder achtung).</summary>
    protected JsonObject Zustand(int wer) => K.Bestand[wer].Lebt ? Zustandstext.Von(Kern.Texte, K.Leute.KoerperAmBerg(wer)) : Zustandstext.Tot(Kern.Texte);

    /// <summary>Wer bei den Kindern bleibt (P263), mit Namen und nur, was gerade geht: Wer zuhause ist, kann wieder arbeiten. Arbeiten beide, kann einer zuhause bleiben.</summary>
    protected IEnumerable<(Privatfrage Was, string Text)> WerBleibt()
    {
        var b = K.Beziehungen; if (!K.SpielerLebt || b.Partner is not { } x || b.Kinder(K.Spieler) == 0 || b.Hindernis(Privatfrage.MutterBleibtZuhause) is not null) yield break;
        bool ichMutter = K.Bestand[K.Spieler].Kletterer.Frau; int mutter = ichMutter ? K.Spieler : x.Nummer, vater = ichMutter ? x.Nummer : K.Spieler; string Satz(string du, string was, int wer) => wer == K.Spieler ? T(du) : T(was, ("name", K.Bestand[wer].Kletterer.Vorname));
        if (b.BleibtZuhause(mutter)) yield return (Privatfrage.MutterArbeitetWieder, Satz("karriere_familie.arbeitet_wieder_du", "karriere_familie.arbeitet_wieder", mutter)); else if (b.BleibtZuhause(vater)) yield return (Privatfrage.MutterArbeitetWieder, Satz("karriere_familie.arbeitet_wieder_du", "karriere_familie.arbeitet_wieder", vater));
        else { yield return (Privatfrage.MutterBleibtZuhause, Satz("karriere_familie.bleibt_zuhause_du", "karriere_familie.bleibt_zuhause", mutter)); yield return (Privatfrage.VaterBleibtZuhause, Satz("karriere_familie.bleibt_zuhause_du", "karriere_familie.bleibt_zuhause", vater)); }
    }

    /// <summary>Eine Fahrt, wie sie auf mehreren Seiten steht.</summary>
    protected JsonObject FahrtWerte(Fahrt f) => new()
    {
        ["nr"] = f.Nr, ["ziel"] = Kern.Texte.Name(K.Regeln.Berge[f.Ziel].Name), ["art"] = f.Art.ToString().ToLowerInvariant(), ["stand"] = f.Stand.ToString().ToLowerInvariant(), ["von"] = F.TagMonat(f.Abreise), ["bis"] = F.TagMonat(f.Rueckkehr),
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
    public void Gilt(Karrierewelt k) { if (ReferenceEquals(_welt, k)) return; if (_welt is not null) { (Zuletzt, Plan, Fahrt, Frage, Meldung, Absagen, NeuerTraum, Uebersprungen) = (null, new(), 0, 0, "", 0, false, default); (Berg, BergVon) = ("", ""); Anreise = 0; Eingeladen.Clear(); (AngebotFuer, Angebot) = (default, null); AlleTraeume = false; Zeige(""); } _welt = k; }
    /// <summary>Die Tour, die gerade geplant wird, und die geplante Fahrt, die gerade zu sehen ist.</summary>
    public Tourplan Plan = new(); public int Fahrt; public long Frage;
    /// <summary>Für welche Fahrt man gerade aussucht, womit man fährt: 0 für den Plan, unter 0 für den Heimweg, wenn man dort geblieben ist.</summary>
    public int Anreise;
    /// <summary>Was gerade passiert ist, zum Beispiel wer abgesagt hat, welche Fahrt man gerade absagen will und wen man schon eingeladen hat.</summary>
    public string Meldung = ""; public int Absagen; public (int Fahrt, DateOnly Tag) Verschieben; public bool NeuerTraum, AlleTraeume; public int Traumgruppe; public string Traumsuche = ""; public readonly HashSet<(int Fahrt, int Wer)> Eingeladen = new();
    /// <summary>Wem man auf der Seite Leiten gerade ein Angebot macht und was darin steht (P234).</summary>
    public (int Fahrt, int Wer) AngebotFuer; public Absprache? Angebot;
    /// <summary>Die Führung, die heute beginnt und übersprungen ist, nach ihrem ersten Tag.</summary>
    public DateOnly Uebersprungen;
    /// <summary>Welcher Berg auf den Seiten Berg und Genehmigung aufgeschlagen ist und von welcher Seite man kam.</summary>
    public string Berg = "", BergVon = "";
    private Kopfangaben? _koepfe;
    public Kopfangaben Koepfe(Spielkern kern) => _koepfe ??= new Kopfangaben();
}

/// <summary>Alle Seiten im World Mode. Eine neue kommt nur hier dazu.</summary>
public static class Karriereseiten
{
    public static IEnumerable<Seite> Alle(Spielkern k) { var a = new Karriereablauf(); return new Seite[] { new ZuhauseSeite(k, a), new VorhabenSeite(k, a), new WeltSeite(k, a), new PersonSeite(k, a), new AlleSeite(k, a), new EndeSeite(k, a), new FragenSeite(k, a), new PlanenSeite(k, a), new FahrtSeite(k, a), new AnreiseSeite(k, a), new ReiseSeite(k, a), new AusruestungSeite(k, a), new WocheSeite(k, a), new ArbeitSeite(k, a), new KreditBlatt(k, a), new BuecherBlatt(k, a), new WohnungSeite(k, a), new FamilieSeite(k, a), new TagebuchSeite(k, a), new PostSeite(k, a), new KalenderSeite(k, a), new ZeitungSeite(k, a), new GenehmigungSeite(k, a), new LeitenSeite(k, a), new VereinSeite(k, a), new HalleSeite(k, a), new MentorSeite(k, a), new BergSeite(k, a) }; }

    /// <summary>Meldet die Seiten an, sobald zum ersten Mal eine Karriere läuft. Der Prototyp merkt davon nichts.</summary>
    internal static void MeldeAn(Spielkern k)
    {
        if (k.Bruecke.Seiten.Any(s => s.Name == Karriereseitennamen.Zuhause)) return;
        foreach (var s in Alle(k)) k.Bruecke.Registriere(s);
    }
}
