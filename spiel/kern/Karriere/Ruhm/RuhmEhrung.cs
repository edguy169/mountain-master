using System.Text.Json;
using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Ruhm;

// Hall of Fame, Preis für die Lebensleistung und was großer Ruhm verändert (P191, P211, P212, P292)
public sealed partial class Ruhmthema
{
    /// <summary>Wer genug Lebenswerk für eine Ehrung hat, die er noch nicht bekommen hat. Nur die werden im Januar angesehen.</summary>
    private readonly SortedSet<int> _kandidaten = new(); private double _halleAb, _preisAb; private JsonElement Ehren => R.D.GetProperty("ehrungen");
    /// <summary>Was nach Legenden heißt. Es bleibt für immer.</summary>
    private readonly SortedDictionary<int, int> _benannt = new();

    private void VerbindeEhrung()
    {
        (_halleAb, _preisAb) = (Ehren.GetProperty("hall_of_fame_ab").GetDouble(), Ehren.GetProperty("preis_ab").GetDouble());
        Auf<JahrBeginnt>(_ => { foreach (int w in _kandidaten.ToArray()) PruefeEhrung(w); });
        Faellig("ruhm/freude", v => Freude(v.Wer, (int)v.Zahl));
    }

    public Ehrenart Ehrung(int wer) => (Ehrenart)(_name.Finde(wer)?.Ehrung ?? 0);
    private void Kandidat(int wer, Name n) { if (n.Ehrung < (int)Ehrenart.HallOfFame && n.Lebenswerk >= (n.Ehrung == 0 ? _preisAb : _halleAb)) _kandidaten.Add(wer); }

    /// <summary>Geehrt wird, wer genug geleistet hat und tot ist, aufgehört hat oder mindestens 45 ist. Der Spieler hat keine Halbrente.</summary>
    private void PruefeEhrung(int wer)
    {
        if (_name.Finde(wer) is not { } n) { _kandidaten.Remove(wer); return; } bool darf = !K.Bestand.Lebt(wer) || n.Stand != Karrierestand.Aktiv || K.Bestand.Alter(wer) >= Ehren.GetProperty("alter").GetInt32(); if (!darf) return;
        var neu = n.Lebenswerk >= _halleAb ? Ehrenart.HallOfFame : n.Lebenswerk >= _preisAb ? Ehrenart.Preis : Ehrenart.Keine; if ((int)neu <= n.Ehrung) return; string art = neu == Ehrenart.HallOfFame ? "hall_of_fame" : "preis";
        (n.Ehrung, n.EhrungJahr) = ((int)neu, K.Heute.Year); if (neu == Ehrenart.HallOfFame) _kandidaten.Remove(wer);
        // Einmal ein Zehntel vom Lebenswerk. Kam vorher schon der Preis, zählt nur der Unterschied, denn dieselbe Ehrung steht nur einmal in seiner Liste
        if (K.Bestand.Lebt(wer)) Zaehle(wer, "ehrung|hall_of_fame", "", 0, n.Lebenswerk * Ehren.GetProperty("ruhm_anteil").GetDouble(), W.NurSchlagzeile, 0, true);
        Melde(new Geehrt(wer, art)); if (K.Bestand.Lebt(wer)) Freude(wer, Ehren.GetProperty("verfassung").GetProperty(art).GetInt32());
        // Die Fachzeitung ehrt selbst, also steht es immer drin
        if (K.Spieler != 0) _ereignisse.Add(new(Monat(K.Heute), K.Heute, Newsart.Ehrung, Ruhmtexte.Von("karriere_ruhm.news_" + art, ("wer", NameVon(wer))), "", new[] { wer }, n.Lebenswerk, true, true, true));
        if (wer == K.Spieler) Schicke(Postart.Glueckwunsch, Postweg.Brief, 0, wer, "", Ruhmtexte.Von("karriere_ruhm.post_" + art), 0);
    }

    /// <summary>Eine Ehrung tut gut. Ist er gerade krank, freut er sich, sobald er wieder gesund ist.</summary>
    private void Freude(int wer, int punkte)
    {
        if (!K.Bestand.Lebt(wer)) return; if (K.Leute.KrankBis(wer) is { } bis && bis > K.Heute || K.Fahrten.Laufende(wer) is not null) { Merke(K.Heute.AddDays(30), "ruhm/freude", wer, punkte); return; }
        var k = K.Leute.KoerperFuerTour(wer); if (k.Leiden.Count > 0) { Merke(K.Heute.AddDays(30), "ruhm/freude", wer, punkte); return; } double vorher = k.Verfassung; k.Verfassung = Math.Min(100, vorher + punkte); if (k.Verfassung > vorher) K.Leute.VomBerg(wer, k);
    }

    /// <summary>Wie viel die Leute auf ihn hören (P84, P197, P292): mit einer Ehrung mindestens so viel wie auf einen Star, und das Kind einer Legende kennt man auch, bis es 25 ist.</summary>
    public double Gehoer(int wer)
    {
        double a = Ansehen(wer); var g = Ehren.GetProperty("gehoer"); if (Ehrung(wer) is var e and not Ehrenart.Keine) a = Math.Max(a, g.GetProperty(e == Ehrenart.HallOfFame ? "hall_of_fame" : "preis").GetDouble());
        return K.Leute.Eltern(wer) is { Count: > 0 } eltern && K.Bestand.Alter(wer) < Ehren.GetProperty("kind_bis_alter").GetInt32() ? Math.Max(a, eltern.Max(Lebenswerk)) : a;
    }

    // ---- Wer 1963 schon geehrt war -----------------------------------------------------------------------------------------------------------------------------

    private void EhrungVonDamals(Name n, JsonElement s) { if (s.GetProperty("ehrung_1963").GetString() is { } e) (n.Ehrung, n.EhrungJahr) = (e == "Hall of Fame" ? 2 : 1, Ehren.GetProperty("schon_drin_seit").GetInt32()); }

    public IReadOnlyList<Ehrenplatz> HallOfFame
    {
        get
        {
            var l = K.Bestand.Alle.Where(p => _name.Finde(p.Nummer) is { Ehrung: 2 }).Select(p => new Ehrenplatz(p.Nummer, p.Name, p.Kletterer.Geburtstag.Year, p.Todestag?.Year, p.Kletterer.Land, _name[p.Nummer].EhrungJahr, Lebenswerk(p.Nummer))).ToList();
            foreach (var x in K.Regeln.Daten["hall_of_fame_tote"].GetProperty("leute").EnumerateArray()) { string name = x.GetProperty("name").GetString()!; l.Add(new(0, name, x.GetProperty("geboren").GetInt32(), x.GetProperty("gestorben").GetInt32(), Kuerzel(x.GetProperty("land").GetString()!), Ehren.GetProperty("schon_drin_seit").GetInt32(), R.Start.TryGetValue(name, out var s) ? s.GetProperty("lebenswerk").GetDouble() : 0)); }
            return l.OrderByDescending(e => e.Lebenswerk).ThenBy(e => e.Name, StringComparer.Ordinal).ToArray();
        }
    }
    private string Kuerzel(string deutsch) { _kuerzel ??= K.Regeln.Daten["karriere"].GetProperty("laender").EnumerateObject().GroupBy(p => p.Value.GetString()!).ToDictionary(g => g.Key, g => g.First().Name, StringComparer.Ordinal); return deutsch == "Sowjetunion" ? "RUSSIAN" : _kuerzel.GetValueOrDefault(deutsch, ""); }

    private static readonly string[] Faehigkeiten = { "Fels", "Eis", "Ausdauer", "Kraft", "Höhe", "Überleben", "Orientierung", "Einschätzung", "Nerven", "Führung" };
    public Altprofil? Altprofil(string name)
    {
        foreach (var x in K.Regeln.Daten["hall_of_fame_tote"].GetProperty("leute").EnumerateArray())
        {
            if (x.GetProperty("name").GetString() != name) continue; var w = x.GetProperty("werte"); var namen = new[] { "charakter", "koerper", "mag" }.SelectMany(n => x.GetProperty(n).EnumerateArray()).Select(e => e.GetString()!.ToLowerInvariant()).ToHashSet(StringComparer.Ordinal); var t = x.GetProperty("tod");
            var talent = x.GetProperty("talent").GetString() switch { "Außergewöhnlich" => Talentstufe.Aussergewoehnlich, "Elite" => Talentstufe.Elite, "Gut" => Talentstufe.Gut, "Niedrig" => Talentstufe.Niedrig, _ => Talentstufe.Normal };
            var feld = x.GetProperty("schwerpunkt").GetString() switch { "Fels und Big Wall" => Schwerpunkt.FelsBigWall, "Eis und Mixed" => Schwerpunkt.EisMixed, "Höhe" => Schwerpunkt.Hoehe, "Überleben und Entdecken" => Schwerpunkt.UeberlebenEntdecken, _ => Schwerpunkt.Allrounder };
            string ort = t.GetProperty("ort").GetString() ?? "", ursache = Todeswort(t.GetProperty("ursache").GetString()!); bool weg = t.GetProperty("gefunden").ValueKind == JsonValueKind.Null; int jahr = x.GetProperty("gestorben").GetInt32(); var wo = K.Regeln.Berge.Alle.Any(b => ort.Length > 0 && b.Name.StartsWith(ort, StringComparison.Ordinal));
            // Wer inzwischen gefunden wurde, ist nicht mehr vermisst
            weg &= _vermisst.Any(v => v.Wer == 0 && v.Name == name); bool start = R.Start.TryGetValue(name, out var s);
            return new Altprofil(name, x.GetProperty("geboren").GetInt32(), jahr, Kuerzel(x.GetProperty("land").GetString()!), x.GetProperty("heimat").GetString()!, talent, feld, Faehigkeiten.Select(n => w.GetProperty(n).GetInt32()).ToArray(), K.Kern.Eigenschaften.Alle.Where(e => namen.Contains(e.NameInDaten.ToLowerInvariant())).Select(e => e.Code).ToArray(),
                Ruhmtexte.Von(wo ? weg ? "karriere_ruhm.tod_am_berg_vermisst" : "karriere_ruhm.tod_am_berg" : "karriere_ruhm.tod", ("ursache", Ruhmtexte.Schluessel("karriere_ruhm.tod_" + ursache)), ("ziel", ort), ("jahr", jahr)), start ? s.GetProperty("lebenswerk").GetDouble() : 0, start ? s.GetProperty("ruhm_lebenswerk").GetDouble() : 0, AlteErfolge(name).Concat(AlteRouten(name)).OrderBy(e => e.Tag).ToArray(),
                start ? s.GetProperty("touren").EnumerateArray().Select(t => new Leistungseintrag(t.GetProperty("jahr").GetInt32(), BergAus(t.GetProperty("tour").GetString()!), t.GetProperty("tour").GetString()!, t.GetProperty("ansehen").GetDouble(), Rund(t.GetProperty("ruhm_basis").GetDouble() * t.GetProperty("vermarktung").GetDouble()), 0, Leistungsart.Frueher)).OrderByDescending(t => t.Ansehen).Take(10).ToArray() : Array.Empty<Leistungseintrag>());
        }
        return null;
    }
    /// <summary>Was er laut daten/personen_geschichte.json noch als Erster geklettert ist und nicht schon in der Liste der Erfolge steht.</summary>
    private IEnumerable<Chronikeintrag> AlteRouten(string name)
    {
        var schon = R.ErfolgeVon(name).Select(e => e.Route).ToHashSet(StringComparer.Ordinal);
        foreach (var x in K.Regeln.Daten["personen_geschichte"].GetProperty("leute").EnumerateArray())
            if (x.GetProperty("name").GetString() == name)
                foreach (var b in x.GetProperty("erste_begehungen").EnumerateArray())
                    if (b.GetProperty("route_id").GetString() is { } r && schon.Add(r) && R.ZielVon(r) is { } ziel) yield return Alt(b.GetProperty("jahr").GetInt32(), false, Chronikart.NeueRoute, ziel, r, new[] { name });
    }
    private static string Todeswort(string u) => u switch
    {
        "mit einer Wechte abgestürzt" or "abgestürzt" or "allein abgestürzt" => "absturz", "beim Abseilen abgestürzt" => "abseilen", "Seil gerissen" => "seil", "in eine Spalte gestürzt" => "spalte", "Steinschlag" => "steinschlag", "erfroren" => "erfroren", "im Sturm erschöpft" => "sturm", "verschwunden" => "verschwunden",
        "im Krieg gefallen" => "krieg", "Unfall zuhause" => "unfall", "nicht am Berg" => "sonst", "Alter oder Krankheit" => "alter", _ => u.StartsWith("Lawine", StringComparison.Ordinal) ? "lawine" : u.StartsWith("Krankheit", StringComparison.Ordinal) ? "krankheit" : "sonst",
    };

    // ---- Großer Ruhm verändert die Welt (P191) ---------------------------------------------------------------------------------------------------------------------

    public IReadOnlyList<Benanntes> NachIhmBenannt(int wer) => _benannt.TryGetValue(wer, out int b) ? Enum.GetValues<Benanntes>().Where(x => (b & 1 << (int)x) != 0).ToArray() : Array.Empty<Benanntes>();

    /// <summary>Nach jedem neuen Ruhm: Ist er so bekannt wie nie zuvor? Beim ersten Mal passiert auf jeder Stufe etwas.</summary>
    private void PruefeBekanntheit(int wer, Name n)
    {
        var jetzt = R.Bekannt(n.Ruhm); if ((int)jetzt <= n.Stufe) return; n.Stufe = (int)jetzt; Melde(new BekannterGeworden(wer, jetzt));
        if (jetzt == Bekanntheit.Legende)
        {
            // Erst die Schule im Heimatort, dann die Straße, dann eine Hütte. Bei jeder Legende bleibt alles drei
            _benannt[wer] = 7; Melden(Newsart.Ehrung, Ruhmtexte.Von("karriere_ruhm.news_legende", ("wer", NameVon(wer)), ("ort", Ortsnamen.ImSatz(K.Kern, K.Bestand[wer].Kletterer.Heimat))), "", new[] { wer }, Math.Max(_huerdePerson[2], AnsehenOderEhrung(wer)), true);
        }
        if (wer == K.Spieler) Schicke(Postart.Glueckwunsch, Postweg.Brief, 0, wer, "", Ruhmtexte.Von(jetzt switch { Bekanntheit.ImOrt => "karriere_ruhm.post_ruhm_ort", Bekanntheit.ImLand => "karriere_ruhm.post_ruhm_land", Bekanntheit.Weltweit => "karriere_ruhm.post_ruhm_welt", _ => "karriere_ruhm.post_ruhm_legende" }, ("ort", Ortsnamen.ImSatz(K.Kern, K.Bestand[wer].Kletterer.Heimat))), 7);
    }

    private void SchreibeEhrung(JsonObject teil) { teil["kandidaten"] = Zahlen(_kandidaten); teil["benannt"] = Zahlen(_benannt.SelectMany(p => new[] { p.Key, p.Value })); }
    private void LiesEhrung(JsonObject teil) { foreach (int w in Zahlen(teil["kandidaten"])) _kandidaten.Add(w); var b = Zahlen(teil["benannt"]); for (int i = 0; i < b.Length; i += 2) _benannt[b[i]] = b[i + 1]; }
}
