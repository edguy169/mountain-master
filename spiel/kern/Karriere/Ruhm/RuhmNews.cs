using System.Text.Json;
using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Ruhm;

// Die Zeitung der Szene (P194, P327). Sie entsteht einmal im Monat für den Spieler, denn was darin steht, hängt davon ab, wo er wohnt, was er will und wen er kennt
public sealed partial class Ruhmthema
{
    /// <summary>Etwas, das in der Welt geschehen ist und in die Zeitung kommen könnte.</summary>
    /// <param name="Wert">Wert der Tour, bei Personen das Ansehen.</param>
    /// <param name="Person">Die Hürde für Personen gilt, sonst die für Touren.</param>
    /// <param name="Immer">Neuerungen kommen immer hinein.</param>
    /// <param name="Neu">Ein Rekord, eine neue Route oder eine große Expedition. Alles andere ist nur bei Bekannten und eigenen Zielen eine Meldung.</param>
    private sealed record Ereignis(int Ab, DateOnly Tag, Newsart Art, TextRef Text, string Ziel, int[] Wer, double Wert, bool Person, bool Immer, bool Neu);
    private readonly List<Ereignis> _ereignisse = new(); private readonly List<Zeitungsausgabe> _zeitung = new(), _liegt = new();
    private double[] _huerdeTour = null!, _huerdePerson = null!; private int _gross, _spaetBis; private string[] _schnell = null!;

    private static int Monat(DateOnly t) => t.Year * 12 + t.Month - 1;
    private bool Zeitungsleser => K.SpielerLebt;

    private void VerbindeNews()
    {
        var d = R.D.GetProperty("news"); _huerdeTour = d.GetProperty("tour").EnumerateArray().Select(x => x.GetDouble()).ToArray(); _huerdePerson = d.GetProperty("person").EnumerateArray().Select(x => x.GetDouble()).ToArray(); _gross = d.GetProperty("gross").GetInt32(); _spaetBis = d.GetProperty("spaeter_bis").GetInt32(); _schnell = d.GetProperty("schnelle_gebirge").EnumerateArray().Select(x => x.GetString()!).ToArray();
        Auf<NeuesModell>(m => { if (K.Heute.Year > Startregeln.ErstesJahr) Neuerung(K.Heute, Newsart.Ausruestung, Ruhmtexte.Von("karriere_ruhm.news_modell", ("was", Ruhmtexte.Schluessel("welt.geraet_" + m.Modell)))); });
        // Aus den Vereinen: neue Leiter, wer gehen musste, was sie vorhaben und wer im Westen geblieben ist (P147, P187, P276). Wichtig ist es so sehr, wie der bekannt ist, um den es geht
        string Vereinsname(string id) => K.Geld.AlleGeber(K.Heute.Year).FirstOrDefault(g => g.Kennung == id)?.Name ?? "";
        Auf<ImWestenGeblieben>(m => Melden(Newsart.Land, Ruhmtexte.Von("karriere_ruhm.news_im_westen", ("wer", NameVon(m.Wer)), ("alter", K.Bestand.Alter(m.Wer)), ("land", Ruhmtexte.Land(m.Land))), "", new[] { m.Wer }, Lebenswerk(m.Wer), true));
        Auf<NeuerVereinsleiter>(m => { string v = Vereinsname(m.Verein); if (v.Length == 0) return; int wer = m.Wer > 0 ? m.Wer : m.Vorher; if (wer > 0) Melden(Newsart.Expedition, Ruhmtexte.Von(m.Wer > 0 ? "karriere_ruhm.news_vereinsleiter" : m.MussteGehen ? "karriere_ruhm.news_verein_trennt" : "karriere_ruhm.news_verein_abgegeben", ("wer", NameVon(wer)), ("verein", v)), "", new[] { wer }, Lebenswerk(wer), true); });
        // Ein Beben: wo, wie viele dort waren, wer tot ist, und wie viele vermisst sind. Die bekanntesten Namen stehen vorn
        Auf<BebenInDerGegend>(m =>
        {
            if (!m.Stark && m.Tote.Count + m.Vermisste.Count == 0) return; var berge = K.Regeln.Berge.Alle.Where(b => K.Zeit.Wetterlage(b.Id) == m.Lage).ToArray(); if (berge.Length == 0) return;
            var berg = berge.MaxBy(b => b.Hoehe)!; var tote = m.Tote.OrderByDescending(Lebenswerk).ToArray(); var alle = tote.Concat(m.Vermisste).ToArray();
            string art = m.Bergsteiger == 0 ? "_leer" : tote.Length > 0 ? m.Vermisste.Count > 0 ? "_beides" : "_tote" : m.Vermisste.Count > 0 ? "_vermisst" : "";
            Melden(Newsart.Unglueck, Ruhmtexte.Von("karriere_ruhm.news_beben" + art, ("gegend", Ruhmtexte.Gebiet(K.Kern.Texte, berg)), ("zahl", m.Bergsteiger), ("namen", tote.Length > 0 ? Namen(tote) : ""), ("vermisst", m.Vermisste.Count)), berg.Id, alle, alle.Select(Lebenswerk).DefaultIfEmpty(0).Max(), true);
        });
        Auf<HochtraegerAufgestiegen>(m => Melden(Newsart.Neuling, Ruhmtexte.Von("karriere_ruhm.news_hochtraeger", ("wer", NameVon(m.Wer))), "", new[] { m.Wer }, Lebenswerk(m.Wer), true));
        Auf<ExpeditionAngekuendigt>(m => { if (K.Fahrten.Finde(m.FahrtNr) is { } f && Vereinsname(m.Geber) is { Length: > 0 } v) Melden(Newsart.Expedition, Ruhmtexte.Von("karriere_ruhm.news_verein_plant", ("verein", v), ("ziel", K.Regeln.Berge[f.Ziel].Name)), f.Ziel, new[] { f.Leiter }, Lebenswerk(f.Leiter), true); });
        Auf<MonatVorbei>(m => { Weltneuerungen(m.Jahr, m.Monat); Drucke(m.Jahr, m.Monat); });
        Auf<FahrtVorbei>(m => { if (K.Spieler != 0 && m.Fahrt.Leute.Contains(K.Spieler)) Liefere(); });
        Auf<KindKlettert>(m => { int e = K.Leute.Eltern(m.Wer).DefaultIfEmpty(m.Elternteil).MaxBy(Lebenswerk); double w = Lebenswerk(e); if (w > 0) Melden(Newsart.Neuling, Ruhmtexte.Von("karriere_ruhm.news_kind", ("wer", NameVon(m.Wer)), ("eltern", NameVon(e))), "", new[] { m.Wer }, w, true); });
        Auf<Gefunden>(m => { var wer = m.Wer > 0 ? new[] { m.Wer } : Array.Empty<int>(); double w = m.Wer > 0 ? Lebenswerk(m.Wer) : R.Start.TryGetValue(m.Name, out var s) ? s.GetProperty("lebenswerk").GetDouble() : 0; Melden(Newsart.Gefunden, Ruhmtexte.Von(m.WarErster ? "karriere_ruhm.news_gefunden_erster" : m.WarOben ? "karriere_ruhm.news_gefunden_oben" : "karriere_ruhm.news_gefunden", ("wer", m.Name), ("ziel", Bergname(m.Ziel)), ("jahr", m.VermisstSeit.Year), ("finder", NameVon(m.VonWem))), m.Ziel, wer, m.WarErster ? Math.Max(w, _huerdePerson[2]) : w, true); });
        Auf<Gestorben>(m => { if (m.Art is not (Todesart.AmBerg or Todesart.Verschollen)) Melden(Newsart.Gestorben, Ruhmtexte.Von("karriere_ruhm.news_tot_" + (m.Art == Todesart.Unfall ? "unfall" : "alter"), ("wer", NameVon(m.Wer)), ("alter", K.Bestand.Alter(m.Wer)), ("familie", Hinterlaesst(m.Wer))), "", new[] { m.Wer }, AnsehenOderEhrung(m.Wer), true); });
    }

    private string NameVon(int wer) => K.Bestand.Finde(wer)?.Name ?? "";
    private string Bergname(string ziel) => K.Regeln.Berge.Finde(ziel)?.Name ?? "";
    /// <summary>Höchstens drei Namen, dann eine Zahl. So steht es hinter einem Doppelpunkt in jeder Sprache richtig.</summary>
    private string Namen(IReadOnlyList<int> wer) => wer.Count == 1 ? NameVon(wer[0]) : string.Join(", ", wer.OrderByDescending(Ansehen).ThenBy(w => w).Take(3).Select(w => K.Bestand.Finde(w)?.Kletterer is { } k ? k.Nachname.Length > 0 ? k.Nachname : k.Vorname : "")) + (wer.Count > 3 ? " +" + (wer.Count - 3) : "");
    /// <summary>Wer geehrt ist, bleibt fürs Leben jemand (P292).</summary>
    private double AnsehenOderEhrung(int wer) => Gehoer(wer);

    private void Neuerung(DateOnly tag, Newsart art, TextRef text, string ziel = "") { if (K.Spieler != 0) _ereignisse.Add(new(Monat(tag), tag, art, text, ziel, Array.Empty<int>(), 0, false, true, true)); }

    /// <summary>Etwas ist passiert. Aus fernen Gebirgen ist die Nachricht bis 1989 einen Monat länger unterwegs.</summary>
    private void Melden(Newsart art, TextRef text, string ziel, int[] wer, double wert, bool person, bool neu = true, int spaeter = 0)
    {
        if (K.Spieler == 0) return; bool schnell = ziel.Length == 0 || K.Heute.Year > _spaetBis || _schnell.Any(s => ziel.StartsWith(s, StringComparison.Ordinal)) || K.Regeln.Berge.Finde(ziel)?.Laender.Contains("Japan") == true;
        _ereignisse.Add(new(Monat(K.Heute) + (schnell ? 0 : 1) + spaeter, K.Heute, art, text, ziel, wer, wert, person, false, neu));
    }

    /// <summary>Was über eine Tour zu berichten ist. Je Tour eine Meldung, das Größte zählt.</summary>
    private void TourInDieNews(Fahrt f, Toureintrag t, IReadOnlyList<Chronikeintrag> neu, int[] geheim)
    {
        if (K.Spieler == 0) return; string ziel = Bergname(t.Ziel), ab = Karriereregeln.IstAbenteuer(t.Ziel) ? "_abenteuer" : "";      // ein Abenteuer ohne Klettern hat eigene Sätze (F31)
        var leute = t.Oben.Count > 0 ? t.Oben.ToArray() : t.Oben.Concat(t.Dabei).ToArray();
        foreach (int w in t.Tote) Melden(Newsart.Gestorben, Ruhmtexte.Von(t.Ausgang == Tourausgang.Verschwunden ? ("karriere_ruhm.news_verschwunden" + ab) : "karriere_ruhm.news_tot_berg" + ab, ("wer", NameVon(w)), ("ziel", ziel), ("familie", Hinterlaesst(w))), t.Ziel, new[] { w }, AnsehenOderEhrung(w), true);
        if (t.Ausgang == Tourausgang.Verschwunden) { Melden(Newsart.Vermisst, Ruhmtexte.Von("karriere_ruhm.news_vermisst" + ab, ("ziel", ziel), ("wer", Namen(leute))), t.Ziel, leute, Math.Max(t.Expedition ? W.AngabeZu(t.Ziel)?.Ruhm * 10 ?? 0 : 0, leute.Max(AnsehenOderEhrung)), true); return; }
        // Das Wichtigste zuerst: Berg vor Route vor Stil
        var e = neu.Where(x => x.Art is not (Chronikart.HoechsterPunkt or Chronikart.Sammelziel)).OrderBy(x => Rangfolge(x.Art)).FirstOrDefault();
        if (e is not null)
        {
            string route = Routenname(e.Ziel, e.Route); string art = "karriere_ruhm.news_" + e.Art.ToString().ToLowerInvariant() + ab;
            if (e.Art == Chronikart.Erstbesteigung && _geteilt.TryGetValue(f.Nr, out int mit)) Melden(Newsart.Rekord, Ruhmtexte.Von("karriere_ruhm.news_geteilt", ("ziel", ziel), ("wer", NameVon(t.Leiter)), ("mit", NameVon(mit))), t.Ziel, leute.Append(mit).Distinct().ToArray(), t.Wert, false);
            else Melden(Newsart.Rekord, Ruhmtexte.Von(e.Art == Chronikart.NeueRoute && route.Length == 0 ? art + "_ohne_namen" : art, ("ziel", Bergname(e.Ziel)), ("route", route), ("wer", Namen(e.Art is Chronikart.ErsteFrau or Chronikart.ErsterAusDemLand or Chronikart.Juengster or Chronikart.Aeltester ? e.Wer : t.Oben)), ("alter", e.Art is Chronikart.Juengster or Chronikart.Aeltester ? AlterAm(e.Wer[0], e.Tag) * 100 / 36525 : 0), ("land", e.Art == Chronikart.ErsterAusDemLand ? Ruhmtexte.Schluessel("kletterer.land_" + Land(e.Wer[0]).ToLowerInvariant()) : "")), e.Ziel, leute, t.Wert, false);
        }
        else if (t.Oben.Count > 0 && t.Art == 4 && (W.AngabeZu(t.Ziel)?.Hoehe ?? 0) >= 8000) Melden(Newsart.Expedition, Ruhmtexte.Von("karriere_ruhm.news_alpinstil", ("ziel", ziel), ("wer", Namen(t.Oben)), ("zahl", t.Oben.Count)), t.Ziel, leute, t.Wert, false);
        else if (t.Oben.Count > 0) { bool gross = ab.Length == 0 && t.Expedition && (W.AngabeZu(t.Ziel)?.Hoehe ?? 0) >= 7000; Melden(gross ? Newsart.Expedition : Newsart.Tour, Ruhmtexte.Von(gross ? "karriere_ruhm.news_expedition" : "karriere_ruhm.news_tour" + ab, ("ziel", ziel), ("wer", Namen(t.Oben))), t.Ziel, leute, t.Wert, false, gross || ab.Length > 0); }
        else if (neu.FirstOrDefault(x => x.Art == Chronikart.HoechsterPunkt) is not null) Melden(Newsart.Rekord, Ruhmtexte.Von("karriere_ruhm.news_hoechsterpunkt", ("ziel", ziel), ("hoehe", (int)t.Hoechster), ("wer", Namen(leute))), t.Ziel, leute, Math.Max(t.Wert, (W.AngabeZu(t.Ziel)?.Szene ?? 0)), false);
        if (t.Drama && t.Tote.Count == 0) Melden(Newsart.Unglueck, Ruhmtexte.Von("karriere_ruhm.news_knapp" + ab, ("ziel", ziel), ("wer", Namen(leute))), t.Ziel, leute, leute.Max(AnsehenOderEhrung), true);
        // Eine Rettung ist auch dann eine Meldung, wenn alle heil davonkamen (P194)
        else if (t.Tote.Count == 0 && t.Gerettet.Count > 0) Melden(Newsart.Unglueck, Ruhmtexte.Von("karriere_ruhm.news_rettung" + ab, ("ziel", ziel), ("wer", Namen(t.Gerettet))), t.Ziel, t.Gerettet.Concat(t.Retter).ToArray(), t.Gerettet.Concat(t.Retter).Max(AnsehenOderEhrung), true);
        foreach (var s in neu.Where(x => x.Art == Chronikart.Sammelziel)) ListeInDieNews(s); _geteilt.Remove(f.Nr);
    }
    /// <summary>Alle hielten ihn für tot, und er kam zurück (P191). Erst steht sein Nachruf in der Zeitung, einen Monat später die Berichtigung.</summary>
    private void Totgeglaubt(int wer)
    {
        string ziel = K.Fahrten.Laufende(wer)?.Ziel ?? ""; Melden(Newsart.Gestorben, Ruhmtexte.Von("karriere_ruhm.news_nachruf", ("wer", NameVon(wer)), ("ziel", Bergname(ziel))), ziel, new[] { wer }, Math.Max(AnsehenOderEhrung(wer), _huerdePerson[0]), true);
        Melden(Newsart.Berichtigung, Ruhmtexte.Von("karriere_ruhm.news_berichtigung", ("wer", NameVon(wer)), ("ziel", Bergname(ziel))), ziel, new[] { wer }, Math.Max(AnsehenOderEhrung(wer), _huerdePerson[0]), true, spaeter: 1);
    }
    private void ListeInDieNews(Chronikeintrag s) => Melden(Newsart.Rekord, Ruhmtexte.Von("karriere_ruhm.news_liste_" + s.Route, ("wer", Namen(s.Wer))), "", s.Wer.ToArray(), _name.Finde(s.Wer[0])?.Taten.FirstOrDefault(t => _id[t.Was] == "liste|" + s.Route)?.Wert ?? 0, false);
    private static int Rangfolge(Chronikart a) => a switch { Chronikart.Erstbesteigung => 0, Chronikart.ErsteOhneFlasche => 1, Chronikart.ErsterAllein => 2, Chronikart.ErsteFrau => 3, Chronikart.ErsteImWinter => 4, Chronikart.Direttissima => 5, Chronikart.Ueberschreitung => 6, Chronikart.NeueRoute => 7, Chronikart.ErsterAlpinstil => 8, Chronikart.ErsterAusDemLand => 9, Chronikart.ErsteFrei => 10, Chronikart.Juengster or Chronikart.Aeltester => 12, _ => 11 };

    // ---- Die Seite eines Monats --------------------------------------------------------------------------------------------------------------------------

    /// <summary>Wie nah etwas ist: 0 die eigene Region, 1 das eigene Land oder Leute von dort, 2 der Rest der Welt.</summary>
    private int Wo(Ereignis e)
    {
        int ich = K.Spieler; if (e.Ziel.Length > 0 && K.Zeit.IstHausberg(ich, e.Ziel) || e.Person && e.Ziel.Length == 0 && e.Wer.Any(w => w != ich && K.Zeit.WohnenNah(ich, w)) || e.Person && e.Wer.Contains(ich)) return 0;
        string wohnt = K.Leute.Wohnland(ich) is { Length: > 0 } l ? l : Land(ich); string deutsch = K.Regeln.LandDeutsch(wohnt);
        return e.Ziel.Length > 0 && K.Regeln.Berge.Finde(e.Ziel)?.Laender.Contains(deutsch) == true || e.Wer.Any(w => K.Bestand.Finde(w) is { } p && (p.Kletterer.Land == wohnt || p.Kletterer.Land == Land(ich))) ? 1 : 2;
    }

    /// <summary>Was in die Zeitung kommt (P194). Eigene Ziele zuerst, dann Bekannte, dann der höchste Wert. Eine Obergrenze gibt es nicht.</summary>
    private void Drucke(int jahr, int monat)
    {
        if (K.Spieler == 0) return; if (!Zeitungsleser) { _ereignisse.Clear(); return; }
        int bis = jahr * 12 + monat - 1; var dran = _ereignisse.Where(e => e.Ab <= bis).ToArray(); _ereignisse.RemoveAll(e => e.Ab <= bis); if (dran.Length == 0) return;
        var ziele = K.Planung.Ziele(K.Spieler).Append(K.Planung.Lebenstraum(K.Spieler)).OfType<Vorsatz>().Select(v => v.Berg).Where(b => b.Length > 0).ToHashSet(StringComparer.Ordinal); var seite = new List<(Ereignis E, bool Eigen, bool Bekannt)>();
        foreach (var e in dran)
        {
            bool eigen = e.Ziel.Length > 0 && ziele.Contains(e.Ziel), bekannt = e.Wer.Any(w => w != K.Spieler && K.Beziehungen.Kennt(K.Spieler, w)); double huerde = (e.Person ? _huerdePerson : _huerdeTour)[Wo(e)];
            if (e.Immer || eigen || bekannt || e.Neu && e.Wert >= huerde) seite.Add((e, eigen, bekannt));
        }
        // Von einem Berg steht höchstens eine gewöhnliche Tour und eine Rekordzeit im Monat darin, die wichtigste. Sonst füllt ein Klettergarten, an dem jeden Tag jemand unterwegs ist, die ganze Seite
        static string Gewoehnlich(Ereignis e) => e.Ziel.Length == 0 ? "" : e.Text.Schluessel is "karriere_ruhm.news_tour" or "karriere_ruhm.news_schnellste" ? e.Text.Schluessel + e.Ziel : "";
        var schon = new HashSet<string>(StringComparer.Ordinal); foreach (var x in seite.OrderByDescending(x => x.E.Wer.Contains(K.Spieler)).ThenByDescending(x => x.Bekannt).ThenByDescending(x => x.E.Wert).ThenBy(x => x.E.Tag).ToArray()) if (Gewoehnlich(x.E) is { Length: > 0 } s && !schon.Add(s)) seite.Remove(x);
        if (seite.Count == 0) return; int n = 0;
        var reihe = seite.OrderByDescending(x => x.Eigen).ThenByDescending(x => x.Bekannt).ThenByDescending(x => x.E.Immer).ThenByDescending(x => x.E.Wert).ThenBy(x => x.E.Tag).Select(x => x.E).ToList();
        // Neue Bücher und Filme eines Monats stehen in einer Zeile, dort, wo der wichtigste davon stünde. Nur Bestseller bekommen eine eigene
        var werke = reihe.Where(e => e.Text.Schluessel is "karriere_ruhm.news_buch" or "karriere_ruhm.news_film").ToArray(); bool zusammen = werke.Length > 1;
        var fertig = reihe.Where(e => !zusammen || e == werke[0] || !werke.Contains(e)).Select(e => zusammen && e == werke[0] ? Werke(werke, n++ < _gross) : new Zeitungsmeldung(e.Tag, e.Art, e.Text, e.Ziel, e.Wer, n++ < _gross)).ToArray();
        _liegt.Add(new Zeitungsausgabe(jahr, monat, fertig)); if (K.Lage == Lebenslage.Zuhause) Liefere();
    }
    private Zeitungsmeldung Werke(Ereignis[] l, bool gross)
    {
        bool buch = l.Any(e => e.Text.Schluessel == "karriere_ruhm.news_buch"), film = l.Any(e => e.Text.Schluessel == "karriere_ruhm.news_film");
        return new Zeitungsmeldung(l[0].Tag, Newsart.Buch, Ruhmtexte.Von(buch && film ? "karriere_ruhm.news_neue_buecher_filme" : buch ? "karriere_ruhm.news_neue_buecher" : "karriere_ruhm.news_neue_filme", ("liste", string.Join(", ", l.Select(e => e.Text.Werte["wer"] + " (" + e.Text.Werte["ziel"] + ")").Distinct())), ("zahl", l.Length)), "", l.SelectMany(e => e.Wer).Distinct().ToArray(), gross) { Ziele = l.Select(e => e.Ziel).Distinct().ToArray() };
    }
    /// <summary>Die Zeitung liegt zuhause. Wer unterwegs ist, liest sie erst nach der Rückkehr.</summary>
    private void Liefere() { foreach (var a in _liegt.ToArray()) { _zeitung.Add(a); if (K.SpielerLebt) Melde(new ZeitungDa(a.Jahr, a.Monat)); } _liegt.Clear(); }

    public IReadOnlyList<Zeitungsausgabe> Zeitung => _zeitung;
    public IReadOnlyList<Zeitungsmeldung> NewsUeber(string ziel) => _zeitung.SelectMany(a => a.Meldungen).Where(m => m.Ziel == ziel || m.Ziele.Contains(ziel)).ToArray();

    // ---- Neuerungen in der Welt (P327) -------------------------------------------------------------------------------------------------------------------

    /// <summary>Länder, die ihre Berge öffnen oder schließen, und neue Medizin. Woher sie kommen, steht in daten/neuerungen_news.json, neue Ausrüstung meldet das Thema Geld.</summary>
    private void Weltneuerungen(int jahr, int monat)
    {
        _neuerungen ??= Ruhmregeln.Neuerungen(K.Regeln.Daten);
        foreach (var n in _neuerungen[jahr * 12 + monat - 1])
        {
            // Wessen alter Traumberg jetzt frei wird, den packt es vielleicht noch einmal (P296)
            if (n.Text == "karriere_ruhm.news_land_auf") TraumbergFrei(z => K.Regeln.Berge.Finde(z)?.Laender.Contains(n.Land) == true); else if (n.Text == "karriere_ruhm.news_berg_auf") TraumbergFrei(z => z == n.Ziel);
            Neuerung(new DateOnly(jahr, monat, 1), n.Art, n.Text is "karriere_ruhm.news_land_zu" or "karriere_ruhm.news_berg_zu" && K.SpielerLebt && K.Planung.Lebenstraum(K.Spieler)?.Berg is { Length: > 0 } traum && (n.Ziel == traum || n.Land.Length > 0 && K.Regeln.Berge.Finde(traum)?.Laender.Contains(n.Land) == true) ? Ruhmtexte.Von("karriere_ruhm.news_traum_gesperrt", ("ziel", Bergname(traum)), ("land", n.Land.Length > 0 ? Ruhmtexte.Land(n.Land) : ""))
                : n.Land.Length > 0 ? Ruhmtexte.Von(n.Text, ("land", Ruhmtexte.Land(n.Land))) : n.Ziel.Length > 0 ? Ruhmtexte.Von(n.Text, ("ziel", Bergname(n.Ziel))) : Ruhmtexte.Von(n.Text), n.Ziel);
        }
    }
    private ILookup<int, Neuerungsangabe>? _neuerungen;

    // ---- Spielstand --------------------------------------------------------------------------------------------------------------------------------------

    private static JsonArray Ausgaben(IEnumerable<Zeitungsausgabe> l) => new(l.Select(a => (JsonNode?)new JsonArray(a.Jahr, a.Monat, new JsonArray(a.Meldungen.Select(m => (JsonNode?)new JsonArray(m.Tag.DayNumber, (int)m.Art, Textstand.Schreibe(m.Text), m.Ziel, Zahlen(m.Wer), m.Gross, new JsonArray(m.Ziele.Select(z => (JsonNode?)z).ToArray()))).ToArray()))).ToArray());
    private static IEnumerable<Zeitungsausgabe> Ausgaben(JsonNode? l) => l!.AsArray().Select(a => new Zeitungsausgabe(a![0]!.GetValue<int>(), a[1]!.GetValue<int>(), a[2]!.AsArray().Select(m => new Zeitungsmeldung(DateOnly.FromDayNumber(m![0]!.GetValue<int>()), (Newsart)m[1]!.GetValue<int>(), Textstand.Lies(m[2]!.AsArray()), m[3]!.GetValue<string>(), Zahlen(m[4]), m[5]!.GetValue<bool>()) { Ziele = m.AsArray().Count > 6 ? m[6]!.AsArray().Select(z => z!.GetValue<string>()).ToArray() : Array.Empty<string>() }).ToArray()));
    private void SchreibeNews(JsonObject teil)
    {
        teil["zeitung"] = Ausgaben(_zeitung); teil["liegt"] = Ausgaben(_liegt);
        teil["ereignisse"] = new JsonArray(_ereignisse.Select(e => (JsonNode?)new JsonArray(e.Ab, e.Tag.DayNumber, (int)e.Art, Textstand.Schreibe(e.Text), e.Ziel, Zahlen(e.Wer), e.Wert, (e.Person ? 1 : 0) | (e.Immer ? 2 : 0) | (e.Neu ? 4 : 0))).ToArray());
    }
    private void LiesNews(JsonObject teil)
    {
        _zeitung.AddRange(Ausgaben(teil["zeitung"])); _liegt.AddRange(Ausgaben(teil["liegt"]));
        foreach (var n in teil["ereignisse"]!.AsArray()) { int was = n![7]!.GetValue<int>(); _ereignisse.Add(new(n[0]!.GetValue<int>(), DateOnly.FromDayNumber(n[1]!.GetValue<int>()), (Newsart)n[2]!.GetValue<int>(), Textstand.Lies(n[3]!.AsArray()), n[4]!.GetValue<string>(), Zahlen(n[5]), n[6]!.GetValue<double>(), (was & 1) != 0, (was & 2) != 0, (was & 4) != 0)); }
    }
}

/// <summary>Eine Neuerung in der Welt mit festem Datum.</summary>
public sealed record Neuerungsangabe(int Monat, Newsart Art, string Text, string Land, string Ziel);

public sealed partial class Ruhmregeln
{
    /// <summary>Alles, was laut daten/neuerungen_news.json in die News gehört und dessen Datum feststeht, nach Monat seit Christi Geburt.</summary>
    public static ILookup<int, Neuerungsangabe> Neuerungen(Datenbestand daten)
    {
        var l = new List<Neuerungsangabe>();
        foreach (var q in daten["neuerungen_news"].GetProperty("quellen").EnumerateArray())
            switch (q.GetProperty("datei").GetString())
            {
                case "genehmigungen.json":
                    var g = daten["genehmigungen"]; var laender = g.GetProperty("laender").EnumerateArray().Select(x => (Land: x.GetProperty("land").GetString()!, Von: x.GetProperty("von").GetInt32(), Zu: x.GetProperty("art").GetString() == "zu")).ToArray();
                    foreach (var land in laender.GroupBy(x => x.Land)) foreach (var (a, b) in land.OrderBy(x => x.Von).Zip(land.OrderBy(x => x.Von).Skip(1))) if (a.Zu != b.Zu) l.Add(new(b.Von * 12, Newsart.Land, b.Zu ? "karriere_ruhm.news_land_zu" : "karriere_ruhm.news_land_auf", land.Key, ""));
                    foreach (var x in g.GetProperty("gesperrte_berge").EnumerateArray())
                    {
                        string ziel = x.GetProperty("ziele")[0].GetString()!; int von = x.GetProperty("von").GetInt32(), bis = x.GetProperty("bis").GetInt32();
                        if (von > Startregeln.ErstesJahr) l.Add(new(von * 12, Newsart.Land, "karriere_ruhm.news_berg_zu", "", ziel)); if (bis < 9999) l.Add(new((bis + 1) * 12, Newsart.Land, "karriere_ruhm.news_berg_auf", "", ziel));
                    }
                    break;
                case "versorgen_am_berg.json":
                    foreach (var x in Suche(daten["versorgen_am_berg"], "news")) foreach (var n in x.EnumerateArray()) { int jahr = n.GetProperty("jahr").GetInt32(); l.Add(new(jahr * 12 + n.GetProperty("monat").GetInt32() - 1, Newsart.Medizin, "karriere_ruhm.news_medizin_" + jahr, "", "")); }
                    break;
                case "ausruestung.json": break;     // meldet das Thema Geld im Januar (NeuesModell)
                default: throw new InvalidOperationException("Diese Quelle für Neuerungen kennt niemand");
            }
        return l.ToLookup(n => n.Monat);
    }
    private static IEnumerable<JsonElement> Suche(JsonElement e, string name)
    {
        if (e.ValueKind == JsonValueKind.Object) foreach (var p in e.EnumerateObject()) { if (p.Name == name && p.Value.ValueKind == JsonValueKind.Array) yield return p.Value; foreach (var x in Suche(p.Value, name)) yield return x; }
    }
}
