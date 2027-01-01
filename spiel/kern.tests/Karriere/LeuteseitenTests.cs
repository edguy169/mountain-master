using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Ruhm;
using MountainMaster.Kern.Seiten;
using MountainMaster.Kern.Seiten.Karriere;
using MountainMaster.Tests.Karriere.Beziehungen;
using MountainMaster.Tests.Karriere.Fix11;

namespace MountainMaster.Tests.Karriere;

/// <summary>Die Seiten zu den Leuten (WM-SEITEN Teil C): Climbers, All climbers, das Karriereende und der Weg in die Karriere.</summary>
public static class LeuteseitenTests
{
    private const string Leute = Karriereseitennamen.Leute, Alle = Karriereseitennamen.Alle, Ende = Karriereseitennamen.Ende;

    /// <summary>Klickt wie die Oberfläche. Kommt eine andere Seite, wird sie geöffnet, und es gibt ihre Werte.</summary>
    internal sealed class Klicker
    {
        private readonly Spielkern _kern; private readonly List<JsonNode> _da = new(); public string Seite = ""; public JsonNode Werte = new JsonObject();
        public Klicker(Spielkern kern) { _kern = kern; kern.Bruecke.AnOberflaeche += t => _da.Add(JsonNode.Parse(t)!); }
        public JsonNode Oeffne(string seite) { Seite = seite; return Tu("start_fragen"); }
        public JsonNode Tu(string art, JsonObject? daten = null)
        {
            _da.Clear(); _kern.Bruecke.VonOberflaeche(Bruecke.Nachricht(Seite, art, daten ?? new()));
            foreach (var a in _da.ToArray()) { string n = a["art"]!.GetValue<string>(); Ist.Wahr(n != "fehler", $"{Seite}/{art}: {a["daten"]?["grund"]}"); if (n == "werte" && a["seite"]?.GetValue<string>() == Seite) Werte = a["daten"]!; }
            return _da.FirstOrDefault(a => a["art"]!.GetValue<string>() == "zeige") is { } z ? Oeffne(z["daten"]!["seite"]!.GetValue<string>()) : Werte;
        }
        public JsonNode Person(int wer) { Oeffne(Leute); return Tu("person", new() { ["id"] = wer.ToString() }); }
        public JsonObject Ding(string id) => Werte["reden"]!.AsArray().SelectMany(g => g!["dinge"]!.AsArray()).First(d => d!["id"]!.GetValue<string>() == id)!.AsObject();
    }

    /// <summary>Eine echte Welt nach ein paar Jahren, mit Partnerin, Kind und Freunden.</summary>
    internal static (Karrierewelt K, int Ich, int Sie) Leben(int tage)
    {
        var k = Weltprobe.Neu(120, 3, null, true); int ich = k.Spieler; bool mann = !k.Bestand[ich].Kletterer.Frau; 
        int frau = k.Bestand.Alle.Where(p => p.Lebt && p.Art == Personenart.Kletterer && p.Nummer != ich && p.Kletterer.Frau == mann && k.Bestand.Alter(p.Nummer) is >= 20 and <= 32).Select(p => p.Nummer).First(); k.Allein(ich, frau); k.Paar(ich, frau); Lauf(k, 20); k.Kind(mann ? frau : ich); foreach (int w in k.Bestand.Alle.Where(p => p.Lebt && p.Art == Personenart.Kletterer && p.Nummer != ich && p.Nummer != frau).Take(6).Select(p => p.Nummer)) { k.Beziehungen.LerntKennen(ich, w, Kennenlernort.Tour); k.Beziehungen.Aendere(ich, w, 20, 30); k.Beziehungen.Aendere(w, ich, 20, 30); }
        Lauf(k, tage); return (k, ich, frau);
    }
    private static void Lauf(Karrierewelt k, int tage) { for (var bis = k.Heute.AddDays(tage); k.Heute < bis && k.SpielerLebt;) { k.Weiter(1); foreach (var f in k.Fragen.Offen.ToArray()) k.Fragen.Beantworte(f.Nr, f.OhneAntwort); } }

    [Pruefung]
    public static void Ansehen_aendert_nichts()
    {
        var (k, ich, sie) = Leben(500); var s = new Klicker(k.Kern); string vorher = Weltprobe.Stand(k);
        void Gleich(string wo) => Ist.Wahr(vorher == Weltprobe.Stand(k), wo + " verändert den Spielstand");
        var bekannt = k.Beziehungen.Bekannte(ich).Take(8).Append(ich).Append(sie).Append(k.Bestand.Alle.First(p => p.Lebt && !k.Beziehungen.Kennt(ich, p.Nummer) && p.Nummer != ich).Nummer).Concat(k.Bestand.Alle.Where(p => !p.Lebt).Take(2).Select(p => p.Nummer)).Distinct().ToArray();
        foreach (int wer in bekannt)
        {
            s.Person(wer); foreach (string r in new[] { "geschichte", "reden", "profil" }) { s.Tu("reiter", new() { ["id"] = r }); if (r == "geschichte") { foreach (string f in new[] { "touren", "leben", "tagebuch", "alles" }) s.Tu("filtern", new() { ["nur"] = f }); s.Tu("umdrehen"); foreach (var z in s.Werte["geschichte"]!["zeilen"]!.AsArray().Where(z => z!["nr"]!.GetValue<int>() >= 0).Take(3).ToArray()) s.Tu("lesen", new() { ["nr"] = z!["nr"]!.GetValue<int>() }); } }
            s.Tu("zahlen"); Gleich(k.Bestand[wer].Name);
        }
        s.Oeffne(Leute); s.Tu("suchen", new() { ["text"] = "a" }); s.Oeffne(Alle); foreach (string f in new[] { "aktiv", "aufgehoert", "tot", "hall", "bekannt", "alle" }) s.Tu("filtern", new() { ["nur"] = f }); foreach (string f in new[] { "name", "geboren", "land", "bekannt_fuer", "jetzt", "lebenswerk" }) s.Tu("sortieren", new() { ["nach"] = f }); s.Tu("suchen", new() { ["text"] = "er" }); s.Tu("zeile_waehlen", new() { ["zeile"] = "land", ["nr"] = 2 }); Gleich("All climbers");
        foreach (string x in k.Ruhm.HallOfFame.Where(e => e.Nummer == 0).Select(e => e.Name)) { s.Oeffne(Leute); s.Tu("person", new() { ["id"] = x }); Ist.Gleich(x, s.Werte["person"]!["name"]!.GetValue<string>(), "die Seite eines Toten von früher"); s.Tu("reiter", new() { ["id"] = "geschichte" }); }
        s.Oeffne(Ende); foreach (string x in Karriereseitennamen.Menue) s.Oeffne(x); Gleich("die übrigen Seiten");
    }

    [Pruefung]
    public static void Von_anderen_steht_alles_nur_in_Worten_da()
    {
        var (k, ich, _) = Leben(200); var s = new Klicker(k.Kern);
        foreach (int wer in k.Bestand.Alle.Where(p => p.Lebt && p.Nummer != ich && p.Art != Personenart.Angehoeriger).Take(60).Select(p => p.Nummer))
        {
            s.Person(wer); var f = s.Werte["faehig"]!; Ist.Gleich(10, f["zeilen"]!.AsArray().Count, "zehn Fähigkeiten"); foreach (var z in f["zeilen"]!.AsArray()) { Ist.Gleich(-1, z!["balken"]!.GetValue<int>(), "kein Balken"); Ist.Wahr(!z["wert"]!.GetValue<string>().Any(char.IsDigit), "keine Zahl"); }
            foreach (var x in s.Werte["kaesten"]!.AsArray().SelectMany(x => x!["saetze"]!.AsArray())) Ist.Wahr(!x!.GetValue<string>().Contains('{'), "fertiger Satz: " + x);
        }
        s.Person(ich); Ist.Wahr(s.Werte["faehig"]!["zeilen"]!.AsArray().All(z => z!["balken"]!.GetValue<int>() >= 0), "die eigenen kennt man genau");
    }

    [Pruefung]
    public static void Was_nicht_geht_sagt_vorher_warum()
    {
        // Was der Kern vorher sagt, muss zu dem passen, was er beim Drücken tut
        var (k, ich, sie) = Leben(60); string stand = Weltprobe.Stand(k); int geht = 0, nicht = 0;
        void Vergleiche(string was, Func<Karrierewelt, TextRef?> vorher, Func<Karrierewelt, Privatantwort> tun)
        {
            var w = Karrierewelt.Laden(k.Kern, JsonNode.Parse(stand)!.AsObject(), null); var grund = vorher(w); var a = Privatantwort.Ja; w.Verteiler.Schritt(() => a = tun(w)); Ist.Gleich(grund is null, a != Privatantwort.GehtNicht || grund is null && was.StartsWith("Mentor"), $"{was}: {(grund is { } g ? k.Kern.Texte.Hole(g) : "geht")}, dann {a}"); if (grund is null) geht++; else nicht++;
        }
        // Ob der Mentor einen Tag für die Probetour findet, weiß er erst, wenn man fragt
        foreach (var q in Enum.GetValues<Privatfrage>()) Vergleiche(q.ToString(), w => w.Beziehungen.Hindernis(q), w => w.Beziehungen.Frage(q));
        foreach (int wer in k.Beziehungen.Bekannte(ich).Take(8).Append(k.Bestand.Alle.First(p => p.Lebt && !k.Beziehungen.Kennt(ich, p.Nummer) && p.Nummer != ich).Nummer)) foreach (bool allein in new[] { false, true })
            {
                void Los(Karrierewelt w) { if (allein) w.Trenne(ich); }
                Vergleiche($"Mentor {wer}", w => { Los(w); return w.Beziehungen.Hindernis(Bitte.Mentor, wer); }, w => w.Beziehungen.FragtMentor(wer)); Vergleiche($"Treffen {wer} {allein}", w => { Los(w); return w.Beziehungen.Hindernis(Bitte.Treffen, wer); }, w => w.Beziehungen.FragtNachTreffen(wer));
                if (!allein) Vergleiche($"Entschuldigen {wer}", w => w.Beziehungen.Hindernis(Bitte.Entschuldigen, wer) , w => { bool vor = w.Beziehungen.Hindernis(Bitte.Entschuldigen, wer) is null; return w.Beziehungen.Entschuldige(ich, wer) || vor ? Privatantwort.Ja : Privatantwort.GehtNicht; });
            }
        foreach (int tage in new[] { 1, 7, 30 }) foreach (int ab in new[] { 0, 7, 60 }) Vergleiche($"wegfahren {tage} Tage in {ab}", w => w.Beziehungen.HindernisUrlaub(w.Heute.AddDays(ab), tage, true), w => w.Beziehungen.FahrtZusammenWeg(w.Heute.AddDays(ab), tage, true) ? Privatantwort.Ja : Privatantwort.GehtNicht);
        Console.WriteLine($"  {geht} gingen, {nicht} nicht"); Ist.Wahr(geht > 5 && nicht > 5, "beides kam vor");
    }

    [Pruefung]
    public static void Die_Antwort_steht_gleich_auf_der_Seite()
    {
        var (k, ich, sie) = Leben(60); var s = new Klicker(k.Kern); s.Person(sie); s.Tu("reiter", new() { ["id"] = "reden" }); int vorher = k.Beziehungen.Tagebuch.Count;
        foreach (var d in s.Werte["reden"]!.AsArray().SelectMany(g => g!["dinge"]!.AsArray()).Where(d => !d!["pfeile"]!.GetValue<bool>()).ToArray()) Ist.Wahr(d!["hilfe"]!.GetValue<string>().Length > 0 && d["name"]!.GetValue<string>().Length > 0, "jeder Knopf sagt, was er tut oder warum es nicht geht");
        s.Tu("tun", new() { ["id"] = "frage_trennen" }); Ist.Wahr(s.Ding("frage_trennen")["fragt"]!.GetValue<bool>() && k.Beziehungen.HatPartner(ich), "erst die Nachfrage"); s.Tu("doch_nicht"); Ist.Wahr(k.Beziehungen.HatPartner(ich), "noch zusammen");
        s.Tu("tun", new() { ["id"] = "frage_trennen" }); s.Tu("tun", new() { ["id"] = "frage_trennen" }); Ist.Wahr(!k.Beziehungen.HatPartner(ich), "getrennt"); Ist.Wahr(s.Werte["antwort"]!.AsArray().Count > 0, "und es steht da");
        // Im Lebenslauf bleibt es, auch nach dem Laden
        foreach (var w in new[] { k, Weltprobe.NachDemLaden(k) }) { var l = ((Seitenthema)w.Seiten).Leben(ich); Ist.Wahr(l.Any(e => e.Art == Momentart.Zusammen && e.Wer == sie) && l.Any(e => e.Art == Momentart.Kind) && l.Any(e => e.Art == Momentart.Getrennt), "Paar, Kind und Trennung stehen im Lebenslauf"); }
    }

    [Pruefung]
    public static void Nach_dem_Tod_kommt_der_Rueckblick_und_was_danach_geschah_erst_nach_dem_Beenden()
    {
        var (k, ich, _) = Leben(400); var s = new Klicker(k.Kern); Innen.Rufe(k.Seiten, "MerkeNachspiel", (object)new List<(DateOnly?, TextRef)> { (k.Heute, TextRef.Von("karriere_ende.aufgehoert", ("alter", 30))) }); k.Leute.Stirbt(ich, Todesart.Unfall); string vorher = Weltprobe.Stand(k);
        s.Oeffne(Karriereseitennamen.Zuhause); s.Tu("weiter", new() { ["tage"] = 7 }); Ist.Gleich(Ende, s.Seite, "statt vorzuspulen kommt der Rückblick"); Ist.Wahr(s.Werte["zahlen"]!.AsArray().Count == 6 && s.Werte["wer"]!["schluss"]!.GetValue<string>().Length > 0, "mit Zahlen und wie es zu Ende ging");
        s.Tu("danach"); Ist.Wahr(!s.Werte["danach"]!["geht"]!.GetValue<bool>() && s.Werte["danach"]!["zeilen"]!.AsArray().Count == 0, "noch nicht, es könnte jemand weiterspielen"); Ist.Gleich(vorher, Weltprobe.Stand(k), "bis hier hat sich nichts geändert");
        s.Tu("beenden"); Ist.Wahr(s.Werte["weiter"]!["fragt"]!.GetValue<bool>(), "fragt nach"); s.Tu("doch_nicht"); s.Tu("beenden"); s.Tu("beenden"); Ist.Wahr(s.Werte["weiter"]!["beendet"]!.GetValue<bool>() && s.Werte["danach"]!["geht"]!.GetValue<bool>(), "beendet"); s.Tu("danach"); Ist.Gleich(1, s.Werte["danach"]!["zeilen"]!.AsArray().Count, "jetzt steht es da");
        var w = Weltprobe.NachDemLaden(k); Ist.Wahr(((Seitenthema)w.Seiten) is { Beendet: true, Nachspiel.Count: 1 }, "gespeichert"); var n = new Klicker(k.Kern) { Seite = Ende }; n.Tu("neu"); Ist.Gleich(Ende, n.Seite, "wer beendet hat, spielt hier nicht weiter");
    }

    [Pruefung]
    public static void Nach_dem_Tod_geht_es_in_derselben_Welt_weiter()
    {
        var (k, ich, _) = Leben(200); var kern = k.Kern; var s = new Klicker(kern); k.Leute.Stirbt(ich, Todesart.Unfall); var tag = k.Heute; int leute = k.Bestand.Alle.Count(); s.Oeffne(Ende); s.Tu("neu"); Ist.Gleich(Seitennamen.Heimat, s.Seite, "man baut jemanden");
        s.Tu("zurueck"); Ist.Gleich(Ende, s.Seite, "und kann zurück"); s.Tu("neu"); Baue(s); Ist.Gleich(Karriereseitennamen.Zuhause, s.Seite, "in der Welt"); var w = kern.Karrierewelt!; Ist.Wahr(w.Spieler != ich && w.SpielerLebt && w.Heute == tag && w.Bestand.Alle.Count() == leute + 1, "dieselbe Welt, ein Mensch mehr");
        int alter = w.Bestand.Alter(w.Spieler); Ist.Wahr(alter is >= 18 and <= 23, "18 bis 23, ist " + alter); s.Person(ich); Ist.Wahr(s.Werte["person"]!["ich"]!.GetValue<bool>() == false && s.Werte["person"]!["name"]!.GetValue<string>() == w.Bestand[ich].Name, "der Alte hat seine Seite"); s.Tu("reiter", new() { ["id"] = "geschichte" }); Ist.Wahr(s.Werte["geschichte"]!["zeilen"]!.AsArray().Count > 0, "und seine Geschichte");
    }
    private static void Baue(Klicker s) { foreach (string x in new[] { Seitennamen.Heimat, Seitennamen.Aussehen, Seitennamen.Talent, Seitennamen.Charakter }) { Ist.Gleich(x, s.Seite, "der Reihe nach"); s.Tu("weiter"); } }

    [Pruefung]
    public static void Aufhoeren_geht_auf_der_eigenen_Seite()
    {
        var (k, ich, _) = Leben(40); var s = new Klicker(k.Kern); s.Person(ich); s.Tu("reiter", new() { ["id"] = "reden" }); for (int i = 0; i < 90 && !s.Ding("aufhoeren")["geht"]!.GetValue<bool>(); i++) { Lauf(k, 1); s.Person(ich); s.Tu("reiter", new() { ["id"] = "reden" }); }
        s.Tu("tun", new() { ["id"] = "aufhoeren" }); Ist.Wahr(k.Ruhm.Stand(ich) != Karrierestand.Rente, "erst die Nachfrage"); s.Tu("tun", new() { ["id"] = "aufhoeren" }); Ist.Gleich(Ende, s.Seite, "dann der Rückblick"); Ist.Wahr(k.SpielerLebt, "er lebt");
    }

    [Pruefung]
    public static void Als_Erwachsener_anfangen_mit_Beruf_Geld_und_endgueltigem_Tod()
    {
        var kern = KletterHilfe.Neu(5); var s = new Klicker(kern); s.Oeffne(Seitennamen.Karriere); s.Tu("tod", new() { ["endgueltig"] = true }); Ist.Wahr(s.Werte["endgueltig"]!.GetValue<bool>(), "gewählt"); s.Tu("erwachsen");
        s.Tu("zurueck"); Ist.Gleich(Seitennamen.Karriere, s.Seite, "zurück zur Wahl"); s.Tu("erwachsen"); JsonNode Zeile(string id) => s.Werte["zeilen"]!.AsArray().First(z => z!["id"]!.GetValue<string>() == id)!;
        var alter = new HashSet<string>(); for (int i = 0; i < 12; i++) { alter.Add(Zeile("alter")["wert"]!.GetValue<string>()); s.Tu("zeile_aendern", new() { ["zeile"] = "alter", ["richtung"] = 1 }); } Ist.Gleich("18,19,20,21,22,23", string.Join(",", alter.Order()), "18 bis 23"); Ist.Wahr(s.Werte["zeilen"]!.AsArray().Any(z => z!["id"]!.GetValue<string>() == "beruf"), "Beruf");
        for (int i = 0; i < 4; i++) s.Tu("zeile_aendern", new() { ["zeile"] = "geld", ["richtung"] = 1 }); string geld = Zeile("geld")["wert"]!.GetValue<string>(); Ist.Wahr(geld.Contains('2'), geld); Baue(s); var k = kern.Karrierewelt!; Ist.Gleich(Karriereseitennamen.Zuhause, s.Seite, "zuhause"); Ist.Gleich(2000, k.Geld.Konto(k.Spieler), "Startgeld");
        s.Tu("weiter", new() { ["tage"] = 7 }); s.Oeffne(Seitennamen.Start); s.Tu("einstellungen"); Ist.Gleich(Seitennamen.Einstellungen, s.Seite, "die Einstellungen gehen auf");
        Ist.Wahr(kern.SpeichertVonSelbst && !kern.Lade(), "gespeichert wird von selbst, laden geht nicht"); Ist.Wahr(((Seitenthema)Weltprobe.NachDemLaden(k).Seiten).Endgueltig, "und das steht im Spielstand");
    }

    [Pruefung]
    public static void Aus_der_Kindheit_geht_es_in_die_Welt()
    {
        var kern = KletterHilfe.Neu(7); var s = new Klicker(kern); s.Oeffne(Seitennamen.Karriere); s.Tu("achtzehn"); Baue(s); for (int i = 0; i < 400 && s.Seite == Seitennamen.Kindheit; i++) { var a = s.Werte["antworten"]!.AsArray(); s.Tu("antwort", new() { ["nr"] = s.Werte["tour"]?.GetValue<bool>() == true ? a.Count - 1 : 0 }); }
        Ist.Gleich(Karriereseitennamen.Zuhause, s.Seite, "nach dem letzten Blatt ist man in der Welt"); Ist.Wahr(kern.Karrierewelt!.SpielerLebt && kern.Kindheit is null, "und die Kindheit ist vorbei"); s.Person(kern.Karrierewelt.Spieler); Ist.Gleich(kern.Karrierewelt.Bestand[kern.Karrierewelt.Spieler].Name, s.Werte["person"]!["name"]!.GetValue<string>(), "das bin ich");
    }
}
