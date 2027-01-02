using System.Text.Json.Nodes;
namespace MountainMaster.Kern.Entscheiden;

/// <summary>Wozu ein Ereignis gehört.</summary>
public enum Ereignisgruppe : byte { Weg, Seil, Wetter, Gefahr, Koerper, Kopf, Entscheidung, Lager, Leiten, Andere, Not, Gipfel }

/// <summary>
/// Eine Lage am Berg, die sich gerade geändert hat (P39, P258), so wie sie in der festen Liste steht.
/// </summary>
/// <param name="Kennung">Schlüssel in den Sprachdateien, immer berg. und der Name. Weitere Fassungen legt S5T daneben.</param>
/// <param name="Haeufig">Kommt auf fast jeder Tour vor und braucht viele Fassungen.</param>
/// <param name="Leute">Namen der Lücken für Beteiligte: wer ist, um den es geht oder der etwas tut, wen der andere.</param>
/// <param name="Werte">Lücken für alles andere, siehe <see cref="Bergereignisse.Lueckenwerte"/>.</param>
/// <param name="Anlass">Wann es kommt, für alle, die daran arbeiten. Das ist kein Text für den Spieler.</param>
public sealed record Ereignisart(string Kennung, Ereignisgruppe Gruppe, bool Haeufig, IReadOnlyList<string> Leute, IReadOnlyList<string> Werte, string Anlass);

/// <summary>
/// Ein Ereignis, das wirklich passiert ist. Die Namen setzt erst die Anzeige ein.
/// </summary>
/// <param name="Beteiligte">Nummern in der Kartei, in der Reihenfolge von <see cref="Ereignisart.Leute"/>. Sind an einer Lücke mehrere beteiligt, stehen die weiteren in <paramref name="Dazu"/>.</param>
/// <param name="Werte">In der Reihenfolge von <see cref="Ereignisart.Werte"/>. Zahlen bleiben Zahlen, Orte sind Nummern, Texte sind Schlüssel in den Sprachdateien.</param>
/// <param name="Bemerkt">Wer es mitbekommt. Der Spieler liest nur, was sein Kletterer bemerkt (P39). null heißt, alle in der Gruppe.</param>
public sealed record Bergereignis(Ereignisart Art, DateOnly Tag, double Uhr, int Feld, IReadOnlyList<int> Beteiligte, IReadOnlyList<object> Werte, IReadOnlyList<int>? Dazu = null, IReadOnlyList<int>? Bemerkt = null)
{
    public string Kennung => Art.Kennung;

    /// <summary>Werte, die über die festen Lücken hinausgehen und die nicht jedes Mal da sind: warum, wie viele Meter, welche Verletzung, wer hielt. Welche es gibt, steht in <see cref="Bergangaben"/>. Nur zum Erzählen, gerechnet wird damit nichts (TEXTWERTE Punkt 1).</summary>
    public IReadOnlyDictionary<string, object>? Angaben => _angaben; private Dictionary<string, object>? _angaben;
    /// <summary>Gibt dem Ereignis Werte mit. Was null ist, fehlt einfach. Was schon da ist, bleibt.</summary>
    public Bergereignis Mit(params (string Name, object? Wert)[] werte)
    {
        Trage(ref _angaben, werte); return this;
    }
    internal static void Trage(ref Dictionary<string, object>? angaben, (string Name, object? Wert)[] werte)
    {
        foreach (var (name, wert) in werte) if (wert is not null) (angaben ??= new(StringComparer.Ordinal)).TryAdd(name, wert switch { Enum e => Bergangaben.Wort(e), bool b => b ? "ja" : "nein", string or int => wert, byte b => (int)b, _ => Convert.ToDouble(wert, System.Globalization.CultureInfo.InvariantCulture) });
    }
    /// <summary>Dieselben Werte wie ein anderes Ereignis, aus dem dieses entstand.</summary>
    internal Bergereignis Wie(Bergereignis e) { if (e._angaben is { } a) foreach (var (k, v) in a) (_angaben ??= new(StringComparer.Ordinal)).TryAdd(k, v); return this; }
    internal static JsonObject? Speichern(IReadOnlyDictionary<string, object>? a) => a is not { Count: > 0 } ? null : new(a.OrderBy(x => x.Key, StringComparer.Ordinal).Select(x => KeyValuePair.Create(x.Key, (JsonNode?)(x.Value switch { string s => JsonValue.Create(s), int i => JsonValue.Create(i), _ => new JsonArray(Convert.ToDouble(x.Value, System.Globalization.CultureInfo.InvariantCulture)) }))));
    /// <summary>Nimmt einen Wert wieder weg, damit ihn kein Satz nennt.</summary>
    internal void Ohne(string name) => _angaben?.Remove(name);
    internal static Dictionary<string, object>? LadenAngaben(JsonNode? n) => (n as JsonObject)?.ToDictionary(x => x.Key, x => x.Value is JsonArray k ? k[0]!.GetValue<double>() : x.Value!.GetValueKind() == System.Text.Json.JsonValueKind.String ? (object)x.Value.GetValue<string>() : x.Value.GetValue<int>(), StringComparer.Ordinal);

    private static JsonArray? Liste(IReadOnlyList<int>? x) => x is null ? null : new(x.Select(n => (JsonNode?)n).ToArray());
    private static int[]? Nummern(JsonNode? x) => x?.AsArray().Select(n => n!.GetValue<int>()).ToArray();
    /// <summary>Für den Spielstand, solange es noch keiner erzählt hat. Ganze Zahlen und Kommazahlen bleiben, was sie sind, eine Kommazahl steht dafür in einer eigenen Klammer.</summary>
    public JsonArray Speichern() => new(Kennung, Tag.DayNumber, Uhr, Feld, Liste(Beteiligte), new JsonArray(Werte.Select(w => (JsonNode?)(w switch { string s => JsonValue.Create(s), int i => JsonValue.Create(i), _ => new JsonArray(Convert.ToDouble(w, System.Globalization.CultureInfo.InvariantCulture)) })).ToArray()), Liste(Dazu), Liste(Bemerkt), Speichern(Angaben));
    internal static Bergereignis Laden(JsonNode n) { var e = Neu(n[0]!.GetValue<string>(), DateOnly.FromDayNumber(n[1]!.GetValue<int>()), n[2]!.GetValue<double>(), n[3]!.GetValue<int>(), Nummern(n[4]), n[5]!.AsArray().Select(w => w is JsonArray k ? k[0]!.GetValue<double>() : w!.GetValueKind() == System.Text.Json.JsonValueKind.String ? (object)w.GetValue<string>() : w.GetValue<int>()).ToArray(), Nummern(n[6]), Nummern(n[7])); e._angaben = n.AsArray().Count > 8 ? LadenAngaben(n[8]) : null; return e; }

    /// <summary>Legt ein Ereignis an und prüft, dass Beteiligte und Werte zur Liste passen.</summary>
    public static Bergereignis Neu(string kennung, DateOnly tag, double uhr, int feld, IReadOnlyList<int>? beteiligte = null, IReadOnlyList<object>? werte = null, IReadOnlyList<int>? dazu = null, IReadOnlyList<int>? bemerkt = null)
    {
        var art = Bergereignisse.Hole(kennung); beteiligte ??= Array.Empty<int>(); werte ??= Array.Empty<object>();
        if (beteiligte.Count != art.Leute.Count) throw new ArgumentException($"{kennung} braucht {art.Leute.Count} Beteiligte, nicht {beteiligte.Count}", nameof(beteiligte));
        if (werte.Count != art.Werte.Count) throw new ArgumentException($"{kennung} braucht {art.Werte.Count} Werte, nicht {werte.Count}", nameof(werte));
        return new Bergereignis(art, tag, uhr, feld, beteiligte, werte, dazu, bemerkt);
    }
}

/// <summary>Die feste Liste aller Ereignisse am Berg (Auftrag S4). S5T schreibt die Texte dazu. Neue kommen hinten in ihre Gruppe, Kennungen ändern sich nicht mehr.</summary>
public static class Bergereignisse
{
    private static readonly string[] Keine = Array.Empty<string>();

    /// <summary>Gibt es für ein neues Ereignis noch keinen Text, gilt so lange das alte (TEXTWERTE Punkt 10). null heißt, es bleibt bis dahin still.</summary>
    public static Bergereignis? Solange(Bergereignis e) => e.Kennung == "berg.kommt_wieder_allein" ? Bergereignis.Neu("berg.lager_erreicht", e.Tag, e.Uhr, e.Feld, null, e.Werte, e.Dazu, e.Bemerkt).Wie(e) : null;
    /// <summary>Ereignisse, zu denen TEXTE den Text noch schreibt. Sie melden schon alles, erzählt wird davon nichts.</summary>
    public static readonly IReadOnlySet<string> NochOhneText = new HashSet<string>(StringComparer.Ordinal);

    /// <summary>Alle Lücken für Werte und was darin steht.</summary>
    public static readonly IReadOnlyDictionary<string, string> Lueckenwerte = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["ort"] = "Name eines Orts aus der Karte oder eines Lagers",
        ["linie"] = "Name der Route oder der eigenen Linie",
        ["uhr"] = "Uhrzeit",
        ["teil"] = "Name eines Teils der Ausrüstung",
        ["verletzung"] = "Name der Verletzung, Schlüssel koerper.zustand_",
        ["ursache"] = "Woran er starb, Schlüssel koerper.tod_",
        ["tage"] = "Zahl der Tage",
    };

    public static readonly IReadOnlyList<Ereignisart> Alle = new Ereignisart[]
    {
        // Weg
        new("berg.aufbruch", Ereignisgruppe.Weg, true, Keine, new[] { "ort", "uhr" }, "Die Gruppe geht vom Ausgangspunkt oder vom Lager los"),
        new("berg.einstieg", Ereignisgruppe.Weg, true, Keine, new[] { "linie" }, "Sie stehen am Fuß der Kletterei"),
        new("berg.wird_steiler", Ereignisgruppe.Weg, true, Keine, Keine, "Vom Gehen wird es zum Klettern"),
        new("berg.wird_leichter", Ereignisgruppe.Weg, true, Keine, Keine, "Die Kletterei hört auf, es wird Gehgelände"),
        new("berg.neue_stelle", Ereignisgruppe.Weg, true, new[] { "wer" }, Keine, "Es wird schwerer, und er ist weniger als drei Punkte besser (P170)"),
        new("berg.stelle_geschafft", Ereignisgruppe.Weg, true, new[] { "wer" }, Keine, "Eine Stelle, die ihm schwerfiel, liegt hinter ihnen"),
        new("berg.gescheitert", Ereignisgruppe.Weg, true, new[] { "wer" }, Keine, "Fehlversuch, er steht wieder am Anfang der Stelle"),
        new("berg.griff_bricht", Ereignisgruppe.Weg, false, new[] { "wer" }, Keine, "Ein Griff bricht aus, er hält sich"),
        new("berg.fuss_rutscht", Ereignisgruppe.Weg, false, new[] { "wer" }, Keine, "Ein Fuß oder eine Hand rutscht ab, er hält sich oder hängt kurz im Seil (Merkliste 38, ausgeschaltet)"),
        new("berg.haken_stecken", Ereignisgruppe.Weg, false, Keine, Keine, "Hier stecken Haken von früher"),
        new("berg.alte_haken", Ereignisgruppe.Weg, false, Keine, Keine, "Die Haken hier sind alt und verrostet"),
        new("berg.spuren", Ereignisgruppe.Weg, true, new[] { "wer" }, Keine, "Tiefer Schnee, sie müssen spuren"),
        new("berg.fremde_spur", Ereignisgruppe.Weg, false, Keine, Keine, "Sie finden eine Spur von anderen"),
        new("berg.schnee_weich", Ereignisgruppe.Weg, false, Keine, Keine, "Der Firn wird in der Sonne weich"),
        new("berg.bruchharsch", Ereignisgruppe.Weg, false, Keine, Keine, "Der Harsch bricht bei jedem Schritt"),
        new("berg.markante_stelle", Ereignisgruppe.Weg, false, Keine, new[] { "ort" }, "Eine Stelle, die in der Karte einen Namen hat"),
        new("berg.platz_erreicht", Ereignisgruppe.Weg, true, Keine, new[] { "ort", "uhr" }, "Sattel, Biwakplatz oder Absatz erreicht"),
        new("berg.verirrt", Ereignisgruppe.Weg, false, new[] { "wer" }, Keine, "Er merkt, dass sie nicht mehr auf der Linie sind (P286)"),
        new("berg.weg_gefunden", Ereignisgruppe.Weg, false, new[] { "wer" }, Keine, "Der Weg ist wieder da"),
        new("berg.umweg", Ereignisgruppe.Weg, false, new[] { "wer" }, Keine, "Sie nehmen einen anderen Weg um die Stelle"),
        new("berg.gelaende_neu", Ereignisgruppe.Weg, true, Keine, Keine, "Das Gelände wird anders, ein neuer Geländebaustein beginnt"),
        new("berg.leicht_voran", Ereignisgruppe.Weg, true, Keine, Keine, "Ein leichtes Stück läuft von selbst und wird in einem Satz erzählt"),
        new("berg.gescheitert_wieder", Ereignisgruppe.Weg, false, new[] { "wer" }, Keine, "Derselbe Versuch scheitert schon zum dritten Mal oder öfter"),
        new("berg.firn_gefangen", Ereignisgruppe.Weg, false, new[] { "wer" }, Keine, "Jemand rutscht im Schnee ab und fängt sich noch"),
        new("berg.neue_linie", Ereignisgruppe.Weg, false, Keine, Keine, "Man klettert dort, wo noch niemand war"),
        new("berg.ans_seil", Ereignisgruppe.Weg, false, Keine, Keine, "Man legt das Seil an"),
        new("berg.ohne_seil", Ereignisgruppe.Weg, false, new[] { "wer" }, Keine, "Man klettert ohne Seil in Gelände, wo ein Sturz tödlich wäre"),
        new("berg.rast", Ereignisgruppe.Weg, true, Keine, Keine, "Man macht Pause"),
        new("berg.schnell", Ereignisgruppe.Weg, false, Keine, Keine, "Man geht absichtlich schnell"),
        new("berg.weg_nicht_gefunden", Ereignisgruppe.Weg, false, Keine, Keine, "Man hat den Weg gesucht und nicht gefunden"),
        new("berg.heiterer_moment", Ereignisgruppe.Weg, false, new[] { "wer" }, Keine, "Jemand macht einen Witz oder sagt etwas Albernes, ändert nichts"),
        new("berg.zustieg", Ereignisgruppe.Weg, false, Keine, Keine, "Man geht vom Ausgangspunkt zum Fuß des Bergs"),
        new("berg.verstiegen", Ereignisgruppe.Weg, false, new[] { "wer" }, Keine, "Man hat die leichteste Linie verfehlt und steht an einer schwereren Stelle"),
        new("berg.beide_in_der_spalte", Ereignisgruppe.Weg, false, new[] { "wer" }, Keine, "Der Partner wird beim Spaltensturz mit hineingerissen"),
        new("berg.kaum_sicherung", Ereignisgruppe.Weg, true, new[] { "wer" }, Keine, "Der Vorsteiger erkennt, dass er kaum etwas zum Sichern hineinbekommt"),
        new("berg.last_zu_schwer", Ereignisgruppe.Weg, false, new[] { "wer" }, Keine, "Jemand trägt mehr, als ihm guttut"),
        new("berg.spuren_wechsel", Ereignisgruppe.Weg, false, new[] { "wer" }, Keine, "Beim Spuren wird gewechselt"),
        new("berg.firn_hart", Ereignisgruppe.Weg, true, Keine, Keine, "Der Firn ist hart gefroren und trägt"),
        new("berg.blankeis", Ereignisgruppe.Weg, false, Keine, Keine, "Wo sonst Firn liegt, ist blankes Eis"),
        new("berg.fels_nass", Ereignisgruppe.Weg, true, Keine, Keine, "Der Fels ist nass"),
        new("berg.fels_vereist", Ereignisgruppe.Weg, false, Keine, Keine, "Der Fels ist mit Eis überzogen"),
        new("berg.eis_weich", Ereignisgruppe.Weg, false, Keine, Keine, "Das Eis ist zu warm und hält schlecht"),
        new("berg.fels_bruechig", Ereignisgruppe.Weg, false, Keine, Keine, "Der Fels ist brüchig"),
        new("berg.eis_hart", Ereignisgruppe.Weg, false, Keine, Keine, "Das Eis ist sehr kalt und splittert"),
        new("berg.stelle_schwerer_als_gedacht", Ereignisgruppe.Weg, true, Keine, Keine, "Vor Ort zeigt sich, dass die Stelle schwerer ist, als man dachte"),
        new("berg.stelle_leichter_als_gedacht", Ereignisgruppe.Weg, false, Keine, Keine, "Vor Ort zeigt sich, dass die Stelle leichter ist, als man dachte"),
        new("berg.andere_steigt_vor", Ereignisgruppe.Weg, false, new[] { "wer" }, Keine, "Ein anderer übernimmt den Vorstieg"),
        new("berg.ziehen", Ereignisgruppe.Weg, false, new[] { "wer", "wen" }, Keine, "Einer zieht den anderen am Seil über eine Stelle"),
        new("berg.bohrhaken", Ereignisgruppe.Weg, false, Keine, Keine, "Man setzt einen Bohrhaken, weil sonst nichts hält"),
        new("berg.kein_zurueck", Ereignisgruppe.Weg, false, Keine, Keine, "Hinter einem liegt ein Stück, über das man kaum wieder zurückkommt"),
        new("berg.sackgasse", Ereignisgruppe.Weg, false, Keine, Keine, "Die gedachte Linie geht hier nicht weiter"),
        new("berg.spur_weg", Ereignisgruppe.Weg, false, Keine, Keine, "Die Spur ist zugeschneit oder verweht"),
        new("berg.ueberschreitung", Ereignisgruppe.Weg, false, Keine, new[] { "ort" }, "Man geht vom einen Gipfel weiter zum nächsten"),
        new("berg.rueckweg", Ereignisgruppe.Weg, false, Keine, new[] { "ort" }, "Am Fuß des Abstiegs. Sie gehen unten herum dorthin zurück, wo sie losgingen (P323)"),

        // Seil
        new("berg.sturz_gehalten", Ereignisgruppe.Seil, false, new[] { "wer", "wen" }, Keine, "Er stürzt, das Seil oder der Partner hält. wen ist, wer sichert"),
        new("berg.sturz", Ereignisgruppe.Seil, false, new[] { "wer" }, Keine, "Er stürzt und ist verletzt"),
        new("berg.absturz", Ereignisgruppe.Seil, false, new[] { "wer" }, Keine, "Nichts hält, er stürzt ab"),
        new("berg.absturz_seilschaft", Ereignisgruppe.Seil, false, new[] { "wer" }, Keine, "Er reißt die ganze Seilschaft mit"),
        new("berg.altes_fixseil", Ereignisgruppe.Seil, false, new[] { "wer" }, Keine, "Er merkt, dass das Fixseil nicht mehr gut ist (P99)"),
        new("berg.fixseil_reisst", Ereignisgruppe.Seil, false, new[] { "wer" }, Keine, "Das Fixseil reißt"),
        new("berg.fixseil_liegt", Ereignisgruppe.Seil, false, Keine, Keine, "Ein Stück Fixseil ist gelegt"),
        new("berg.abseilen", Ereignisgruppe.Seil, true, Keine, Keine, "Sie seilen ab"),
        new("berg.seil_klemmt", Ereignisgruppe.Seil, false, Keine, Keine, "Das Seil lässt sich nicht abziehen (P125)"),
        new("berg.teil_verloren", Ereignisgruppe.Seil, false, new[] { "wer" }, new[] { "teil" }, "Ihm fällt etwas hinunter (P125)"),
        new("berg.teil_kaputt", Ereignisgruppe.Seil, false, new[] { "wer" }, new[] { "teil" }, "Ein Teil der Ausrüstung ist kaputt"),
        new("berg.teil_geflickt", Ereignisgruppe.Seil, false, new[] { "wer" }, new[] { "teil" }, "Er hat es geflickt"),
        new("berg.abklettern", Ereignisgruppe.Seil, false, Keine, Keine, "Man klettert eine schwere Stelle hinunter"),
        new("berg.teil_alt", Ereignisgruppe.Seil, false, new[] { "wer" }, Keine, "Ein Teil ist angeschlagen, hält aber noch"),
        new("berg.haken_reisst", Ereignisgruppe.Seil, false, new[] { "wer" }, Keine, "Beim Sturz reißen ein oder mehrere Haken aus, der nächste hält"),
        new("berg.seil_kuerzer", Ereignisgruppe.Seil, false, Keine, Keine, "Man musste das Seil abschneiden und hat nur noch einen Teil davon"),
        new("berg.flicken_misslingt", Ereignisgruppe.Seil, false, new[] { "wer" }, Keine, "Das Flicken klappt nicht"),
        new("berg.pendel", Ereignisgruppe.Seil, false, Keine, Keine, "Die Linie führt nur mit einem Pendel weiter, drüben liegt tiefer ein Riss oder Absatz (P346)"),
        new("berg.pendel_klappt", Ereignisgruppe.Seil, false, new[] { "wer" }, Keine, "Er pendelt hinüber und hält sich fest (P346)"),
        new("berg.king_swing", Ereignisgruppe.Seil, false, new[] { "wer" }, Keine, "Er schafft den King Swing an der Nose (P346)"),
        new("berg.pendel_daneben", Ereignisgruppe.Seil, false, new[] { "wer" }, Keine, "Er greift beim Pendeln daneben und schwingt zurück (P346)"),
        new("berg.pendel_angeschlagen", Ereignisgruppe.Seil, false, new[] { "wer" }, Keine, "Er verfehlt beim Pendeln das Ziel und schlägt an die Wand (P346)"),
        new("berg.pendel_hinueber", Ereignisgruppe.Seil, false, Keine, Keine, "Einer ist drüben, die anderen lassen sich am Seil hinüber (P346)"),

        // Wetter
        new("berg.wetter_kippt", Ereignisgruppe.Wetter, true, new[] { "wer" }, Keine, "Er merkt, dass das Wetter umschlägt"),
        new("berg.schneefall", Ereignisgruppe.Wetter, true, Keine, Keine, "Es beginnt zu schneien"),
        new("berg.regen", Ereignisgruppe.Wetter, false, Keine, Keine, "Es beginnt zu regnen"),
        new("berg.wind", Ereignisgruppe.Wetter, true, Keine, Keine, "Der Wind frischt auf"),
        new("berg.nebel", Ereignisgruppe.Wetter, true, Keine, Keine, "Nebel zieht auf, man sieht nicht mehr weit"),
        new("berg.sturm", Ereignisgruppe.Wetter, false, Keine, Keine, "Der Sturm ist da"),
        new("berg.gewitter", Ereignisgruppe.Wetter, false, Keine, Keine, "Gewitter"),
        new("berg.wetter_besser", Ereignisgruppe.Wetter, true, Keine, Keine, "Es klart auf"),
        new("berg.wird_dunkel", Ereignisgruppe.Wetter, true, Keine, new[] { "uhr" }, "Es wird dunkel, bevor sie am Platz sind"),
        new("berg.wird_hell", Ereignisgruppe.Wetter, true, Keine, new[] { "uhr" }, "Es wird hell"),
        new("berg.ruhiger_moment", Ereignisgruppe.Wetter, true, Keine, new[] { "ort" }, "Ein schöner oder stiller Moment, ändert nichts"),
        new("berg.sicht_frei", Ereignisgruppe.Wetter, false, Keine, Keine, "Der Nebel reißt auf, und man sieht wieder"),
        new("berg.sturm_vorbei", Ereignisgruppe.Wetter, false, Keine, Keine, "Der Sturm lässt nach"),
        new("berg.grosse_kaelte", Ereignisgruppe.Wetter, true, Keine, Keine, "Es wird sehr kalt"),
        new("berg.hitze", Ereignisgruppe.Wetter, false, Keine, Keine, "Es ist sehr heiß"),
        new("berg.sonne_auf_schnee", Ereignisgruppe.Wetter, false, Keine, Keine, "Die Sonne steht auf dem Schnee, und man hat keine Brille"),
        new("berg.dunkel_weiter", Ereignisgruppe.Wetter, false, Keine, Keine, "Man geht oder klettert im Dunkeln weiter"),
        new("berg.vorhersage_falsch", Ereignisgruppe.Wetter, false, Keine, Keine, "Das Wetter ist anders, als es vorhergesagt war"),
        new("berg.vorhersage_schlecht", Ereignisgruppe.Wetter, false, Keine, Keine, "Die Vorhersage kündigt schlechtes Wetter an"),
        new("berg.blitz_nah", Ereignisgruppe.Wetter, false, Keine, Keine, "Auf dem Grat oder Gipfel schlägt der Blitz ganz in der Nähe ein"),

        // Gefahr
        new("berg.steinschlag_voraus", Ereignisgruppe.Gefahr, false, new[] { "wer" }, Keine, "Er erkennt Steinschlag auf dem Weg vor ihnen"),
        new("berg.steinschlag", Ereignisgruppe.Gefahr, true, Keine, Keine, "Steine kommen herunter und treffen niemanden"),
        new("berg.stein_trifft", Ereignisgruppe.Gefahr, false, new[] { "wer" }, Keine, "Ein Stein trifft ihn"),
        new("berg.lawinenhang_voraus", Ereignisgruppe.Gefahr, false, new[] { "wer" }, Keine, "Er traut dem Hang nicht"),
        new("berg.kleine_lawine_trifft", Ereignisgruppe.Gefahr, false, new[] { "wer" }, Keine, "Eine kleine Lawine geht über ihn hinweg und begräbt ihn nicht (P101)"),
        new("berg.kleine_lawine_gesehen", Ereignisgruppe.Gefahr, false, Keine, Keine, "In Sichtweite rutscht eine kleine Lawine den Hang hinunter (P101)"),
        new("berg.kleine_lawine_gehoert", Ereignisgruppe.Gefahr, false, Keine, Keine, "Ganz in der Nähe rutscht eine kleine Lawine ab, zu hören und nicht zu sehen (P101)"),
        new("berg.beben", Ereignisgruppe.Gefahr, false, Keine, Keine, "Ein mittleres Erdbeben, alle am Berg spüren es"),
        new("berg.beben_stark", Ereignisgruppe.Gefahr, false, Keine, Keine, "Ein starkes Erdbeben, alle am Berg spüren es"),
        new("berg.beben_ringsum", Ereignisgruppe.Gefahr, false, Keine, Keine, "Das Erdbeben löst ringsum Lawinen aus"),
        new("berg.schleppt_sich", Ereignisgruppe.Not, false, new[] { "wer" }, Keine, "Er kann noch auf die Beine, und niemand kommt. Er schleppt sich allein hinunter."),
        new("berg.sitzt_fest", Ereignisgruppe.Not, false, Keine, Keine, "Es geht weder hinauf noch zurück, ohne dass sie fast sicher stürzen"),
        new("berg.haelt_kaum_noch", Ereignisgruppe.Not, false, new[] { "wer" }, Keine, "Ohne Seil in der Wand geht die Kraft zu Ende"),
        new("berg.rufen_gehoert", Ereignisgruppe.Not, false, Keine, Keine, "Auf ihr Rufen kommen andere Seilschaften aus der Nähe"),
        new("berg.rufen_ohne_antwort", Ereignisgruppe.Not, false, Keine, Keine, "Sie rufen um Hilfe, und niemand ist in Rufweite"),
        new("berg.laesst_ihn", Ereignisgruppe.Not, false, new[] { "wer", "wen" }, Keine, "wer bringt sich in Sicherheit und hilft wen nicht"),
        new("berg.bei_ihm", Ereignisgruppe.Not, false, new[] { "wer", "wen" }, Keine, "wer ist zu dem Abgestürzten hinuntergestiegen"),
        new("berg.einsatz_beginnt", Ereignisgruppe.Not, false, new[] { "wer", "wen" }, Keine, "Sie lassen ihren Plan sein und gehen zu wen"),
        new("berg.einsatz_vorbei", Ereignisgruppe.Not, false, Keine, Keine, "Sie werden dort nicht mehr gebraucht"),
        new("berg.einsatz_abgebrochen", Ereignisgruppe.Not, false, new[] { "wer", "wen" }, Keine, "wer hilft wen nicht weiter"),
        new("berg.kein_weg_hin", Ereignisgruppe.Not, false, Keine, Keine, "Von hier kommen sie nicht zu ihnen"),
        new("berg.hoert_not", Ereignisgruppe.Not, false, new[] { "wen" }, Keine, "wen aus der eigenen Tour braucht Hilfe"),
        new("berg.lawine", Ereignisgruppe.Gefahr, false, Keine, Keine, "Eine Lawine geht nahe bei ihnen ab"),
        new("berg.lawine_trifft", Ereignisgruppe.Gefahr, false, new[] { "wer" }, Keine, "Die Lawine erfasst ihn"),
        new("berg.verschuettet", Ereignisgruppe.Gefahr, false, new[] { "wer" }, Keine, "Er liegt unter dem Schnee"),
        new("berg.ausgegraben", Ereignisgruppe.Gefahr, false, new[] { "wer", "wen" }, Keine, "wer gräbt wen lebend aus"),
        new("berg.serac_voraus", Ereignisgruppe.Gefahr, false, new[] { "wer" }, Keine, "Er sieht einen Eisabbruch über dem Weg"),
        new("berg.eisschlag", Ereignisgruppe.Gefahr, false, Keine, Keine, "Eis bricht ab und trifft niemanden"),
        new("berg.eis_trifft", Ereignisgruppe.Gefahr, false, new[] { "wer" }, Keine, "Eis trifft ihn"),
        new("berg.spalten_voraus", Ereignisgruppe.Gefahr, false, new[] { "wer" }, Keine, "Er erkennt Spalten auf dem Weg"),
        new("berg.in_der_spalte", Ereignisgruppe.Gefahr, false, new[] { "wer" }, Keine, "Er ist in eine Spalte gefallen"),
        new("berg.aus_der_spalte", Ereignisgruppe.Gefahr, false, new[] { "wer" }, Keine, "Er ist wieder draußen"),
        new("berg.wechte_voraus", Ereignisgruppe.Gefahr, false, new[] { "wer" }, Keine, "Er erkennt eine Wechte"),
        new("berg.wechte_bricht", Ereignisgruppe.Gefahr, false, new[] { "wer" }, Keine, "Die Wechte bricht unter ihm, das Seil hält"),
        new("berg.blitz", Ereignisgruppe.Gefahr, false, new[] { "wer" }, Keine, "Der Blitz schlägt bei ihnen ein und trifft ihn"),
        new("berg.beinahe", Ereignisgruppe.Gefahr, true, new[] { "wer" }, Keine, "Etwas ging gerade noch gut (P170)"),
        new("berg.spalte_gehalten", Ereignisgruppe.Gefahr, false, new[] { "wer" }, Keine, "Jemand bricht in eine Spalte ein, und die anderen halten ihn"),
        new("berg.spalte_fest", Ereignisgruppe.Gefahr, false, new[] { "wer" }, Keine, "Ein Versuch, aus der Spalte zu kommen, scheitert"),
        new("berg.randkluft", Ereignisgruppe.Gefahr, false, Keine, Keine, "Man geht über die Randkluft"),
        new("berg.schneebruecke", Ereignisgruppe.Gefahr, false, Keine, Keine, "Man geht über eine Schneebrücke"),
        new("berg.rinne_ruhig", Ereignisgruppe.Gefahr, false, Keine, Keine, "Es ist gefroren, und wo sonst Steine fallen, ist es still"),

        // Koerper
        new("berg.muede", Ereignisgruppe.Koerper, true, new[] { "wer" }, Keine, "Energie unter 45"),
        new("berg.erschoepft", Ereignisgruppe.Koerper, false, new[] { "wer" }, Keine, "Energie unter 25"),
        new("berg.leer", Ereignisgruppe.Koerper, false, new[] { "wer" }, Keine, "Er kann nicht mehr weiter"),
        new("berg.kalt", Ereignisgruppe.Koerper, false, new[] { "wer" }, Keine, "Finger oder Zehen werden taub"),
        new("berg.erfroren", Ereignisgruppe.Koerper, false, new[] { "wer" }, Keine, "Er hat Erfrierungen"),
        new("berg.unterkuehlt", Ereignisgruppe.Koerper, false, new[] { "wer" }, Keine, "Er kühlt aus"),
        new("berg.durchnaesst", Ereignisgruppe.Koerper, false, new[] { "wer" }, Keine, "Er ist völlig durchnässt"),
        new("berg.hunger", Ereignisgruppe.Koerper, false, new[] { "wer" }, Keine, "Ihm fehlt Essen"),
        new("berg.durst", Ereignisgruppe.Koerper, false, new[] { "wer" }, Keine, "Es gibt nichts mehr zu trinken"),
        new("berg.kopfweh", Ereignisgruppe.Koerper, false, new[] { "wer" }, Keine, "Leicht höhenkrank"),
        new("berg.hoehenkrank", Ereignisgruppe.Koerper, false, new[] { "wer" }, Keine, "Mittel oder schwer höhenkrank"),
        new("berg.oedem", Ereignisgruppe.Koerper, false, new[] { "wer" }, Keine, "Lungen- oder Hirnödem, er muss sofort hinunter"),
        new("berg.krank", Ereignisgruppe.Koerper, false, new[] { "wer" }, Keine, "Durchfall, Husten oder eine andere Krankheit"),
        new("berg.schneeblind", Ereignisgruppe.Koerper, false, new[] { "wer" }, Keine, "Er sieht nichts mehr"),
        new("berg.verletzt_leicht", Ereignisgruppe.Koerper, false, new[] { "wer" }, new[] { "verletzung" }, "Leicht verletzt"),
        new("berg.verletzt_schwer", Ereignisgruppe.Koerper, false, new[] { "wer" }, new[] { "verletzung" }, "Mittel, schwer oder sehr schwer verletzt"),
        new("berg.versorgt", Ereignisgruppe.Koerper, false, new[] { "wer", "wen" }, Keine, "wer versorgt wen"),
        new("berg.besser", Ereignisgruppe.Koerper, false, new[] { "wer" }, Keine, "Es geht ihm wieder besser"),
        new("berg.flasche_an", Ereignisgruppe.Koerper, false, new[] { "wer" }, Keine, "Er nimmt die Flasche"),
        new("berg.flasche_leer", Ereignisgruppe.Koerper, false, new[] { "wer" }, Keine, "Seine Flasche ist leer"),
        new("berg.flasche_kaputt", Ereignisgruppe.Koerper, false, new[] { "wer" }, Keine, "Das Atemgerät geht nicht mehr"),
        new("berg.verschweigt", Ereignisgruppe.Koerper, false, new[] { "wer" }, Keine, "Dem Spieler geht es schlecht, und die anderen wissen es nicht (P175)"),
        new("berg.fliegt_auf", Ereignisgruppe.Koerper, false, new[] { "wer", "wen" }, Keine, "wer merkt, dass wen etwas verschwiegen hat"),
        new("berg.angepasst", Ereignisgruppe.Koerper, false, new[] { "wer" }, Keine, "Jemand kommt mit der Höhe gut zurecht"),
        new("berg.hitze_krank", Ereignisgruppe.Koerper, false, new[] { "wer" }, Keine, "Die Hitze macht jemandem zu schaffen"),
        new("berg.rippe_vom_husten", Ereignisgruppe.Koerper, false, new[] { "wer" }, Keine, "Beim Husten bricht eine Rippe"),
        new("berg.wunde_entzuendet", Ereignisgruppe.Koerper, false, new[] { "wer" }, Keine, "Eine offene Wunde hat sich entzündet"),
        new("berg.tiefer_besser", Ereignisgruppe.Koerper, false, new[] { "wer" }, Keine, "Weiter unten lässt die Höhenkrankheit oder das Ödem nach"),
        new("berg.wird_schlimmer", Ereignisgruppe.Koerper, false, new[] { "wer" }, Keine, "Eine Verletzung oder Krankheit wird schlimmer"),
        new("berg.tabletten", Ereignisgruppe.Koerper, false, new[] { "wer" }, Keine, "Er nimmt eine Schmerztablette oder ein Aufputschmittel (P121)"),
        new("berg.tabletten_zu_viel", Ereignisgruppe.Koerper, false, new[] { "wer" }, Keine, "Es war eine zu viel, sie vergiftet ihn"),
        new("berg.medizin", Ereignisgruppe.Koerper, false, new[] { "wer" }, Keine, "Jemand bekommt Medizin gegen ein Ödem"),
        new("berg.fuesse_waermen", Ereignisgruppe.Koerper, false, new[] { "wer", "wen" }, Keine, "Einer wärmt dem anderen die Füße oder Hände"),
        new("berg.alte_verletzung", Ereignisgruppe.Koerper, false, new[] { "wer" }, Keine, "Eine alte Verletzung bricht wieder auf"),

        // Kopf
        new("berg.schreck", Ereignisgruppe.Kopf, false, new[] { "wer" }, Keine, "Er erschrickt und muss sich sammeln (P129)"),
        new("berg.schock", Ereignisgruppe.Kopf, false, new[] { "wer" }, Keine, "Er sitzt nur noch da (P129)"),
        new("berg.panik", Ereignisgruppe.Kopf, false, new[] { "wer" }, Keine, "Er klammert sich fest (P129)"),
        new("berg.panik_rennt", Ereignisgruppe.Kopf, false, new[] { "wer" }, Keine, "Er rennt ungesichert los (P129)"),
        new("berg.panik_vorbei", Ereignisgruppe.Kopf, false, new[] { "wer" }, Keine, "Er hat sich gefangen"),
        new("berg.beruhigt", Ereignisgruppe.Kopf, false, new[] { "wer", "wen" }, Keine, "wer beruhigt wen"),
        new("berg.zoegert", Ereignisgruppe.Kopf, false, new[] { "wer" }, Keine, "Verfassung unter 40"),
        new("berg.will_nur_runter", Ereignisgruppe.Kopf, false, new[] { "wer" }, Keine, "Verfassung unter 10"),
        new("berg.trauert", Ereignisgruppe.Kopf, false, new[] { "wer", "wen" }, Keine, "wer trauert um wen"),
        new("berg.mut_gemacht", Ereignisgruppe.Kopf, false, new[] { "wer", "wen" }, Keine, "Jemand macht einem anderen Mut"),
        new("berg.kopf_muede", Ereignisgruppe.Kopf, false, new[] { "wer" }, Keine, "Die Verfassung ist schlecht, man klettert deshalb schlechter"),
        new("berg.allein", Ereignisgruppe.Kopf, false, new[] { "wer" }, Keine, "Man ist länger allein am Berg"),

        // Entscheidung
        new("berg.will_weiter", Ereignisgruppe.Entscheidung, true, new[] { "wer" }, Keine, "Er will weiter"),
        new("berg.will_umkehren", Ereignisgruppe.Entscheidung, true, new[] { "wer" }, Keine, "Er will umkehren"),
        new("berg.will_warten", Ereignisgruppe.Entscheidung, false, new[] { "wer" }, Keine, "Er will warten"),
        new("berg.will_biwakieren", Ereignisgruppe.Entscheidung, false, new[] { "wer" }, Keine, "Er will biwakieren"),
        new("berg.will_umweg", Ereignisgruppe.Entscheidung, false, new[] { "wer" }, Keine, "Er will außen herum"),
        new("berg.will_haken", Ereignisgruppe.Entscheidung, false, new[] { "wer" }, Keine, "Er will Haken nehmen"),
        new("berg.wird_zu_heiss", Ereignisgruppe.Entscheidung, false, new[] { "wer" }, Keine, "Es wird ihm zu heiß, er geht aber noch mit (P170)"),
        new("berg.uneinig", Ereignisgruppe.Entscheidung, false, new[] { "wer", "wen" }, Keine, "Sie sind sich nicht einig"),
        new("berg.murrt", Ereignisgruppe.Entscheidung, false, new[] { "wer" }, Keine, "Er geht mit und murrt"),
        new("berg.widerspricht", Ereignisgruppe.Entscheidung, false, new[] { "wer" }, Keine, "Er widerspricht laut, geht aber mit"),
        new("berg.weigert_sich", Ereignisgruppe.Entscheidung, false, new[] { "wer" }, Keine, "Er weigert sich"),
        new("berg.fuehrer_entscheidet", Ereignisgruppe.Entscheidung, false, new[] { "wer" }, Keine, "Der Führer hat das letzte Wort"),
        new("berg.fuehrer_umgestimmt", Ereignisgruppe.Entscheidung, false, new[] { "wer", "wen" }, Keine, "wen stimmt den Führer um"),
        new("berg.umkehr", Ereignisgruppe.Entscheidung, true, Keine, new[] { "ort" }, "Die Gruppe kehrt um"),
        new("berg.umkehrzeit", Ereignisgruppe.Entscheidung, false, new[] { "wer" }, new[] { "uhr" }, "Die ausgemachte Uhrzeit ist erreicht (P177)"),
        new("berg.umkehrzeit_gebrochen", Ereignisgruppe.Entscheidung, false, new[] { "wer" }, new[] { "uhr" }, "Er geht trotzdem weiter"),
        new("berg.zu_langsam", Ereignisgruppe.Entscheidung, false, new[] { "wer" }, Keine, "Sie sind viel langsamer als geplant, der Vorrat reicht so nicht mehr (EICHEN-L)"),
        new("berg.wetter_angesagt", Ereignisgruppe.Entscheidung, false, new[] { "wer" }, Keine, "Der Wetterbericht meldet schlechtes Wetter, bevor sie wieder unten wären (EICHEN-L)"),
        new("berg.umgestellt_auf_haken", Ereignisgruppe.Entscheidung, false, new[] { "wer" }, Keine, "Es geht nicht mehr frei, er zieht sich hoch (P126)"),
        new("berg.teilt_sich", Ereignisgruppe.Entscheidung, false, new[] { "wer", "wen" }, Keine, "Die Gruppe teilt sich, wer geht hinauf, wen geht hinunter"),
        new("berg.allein_weiter", Ereignisgruppe.Entscheidung, false, new[] { "wer" }, Keine, "Er geht allein weiter"),
        new("berg.vertragen", Ereignisgruppe.Entscheidung, false, new[] { "wer", "wen" }, Keine, "Der Streit ist vorbei"),
        new("berg.streit", Ereignisgruppe.Entscheidung, false, new[] { "wer", "wen" }, Keine, "Es kracht zwischen zweien"),
        new("berg.umkehrzeit_ausgemacht", Ereignisgruppe.Entscheidung, false, Keine, new[] { "uhr" }, "Man macht vor dem Gipfeltag eine Uhrzeit zum Umkehren aus"),
        new("berg.einig", Ereignisgruppe.Entscheidung, false, Keine, Keine, "Nach verschiedenen Meinungen ist man sich einig"),
        new("berg.will_seil", Ereignisgruppe.Entscheidung, false, new[] { "wer" }, Keine, "Jemand will ans Seil"),

        // Lager
        new("berg.lager_steht", Ereignisgruppe.Lager, true, Keine, new[] { "ort" }, "Ein Lager ist aufgebaut"),
        new("berg.lager_erreicht", Ereignisgruppe.Lager, true, Keine, new[] { "ort", "uhr" }, "Sie kommen im Lager an"),
        new("berg.biwak", Ereignisgruppe.Lager, true, Keine, new[] { "ort" }, "Sie biwakieren"),
        new("berg.biwak_im_seil", Ereignisgruppe.Lager, false, Keine, Keine, "Sie schlafen im Seil oder in der Hängematte"),
        new("berg.schneehoehle", Ereignisgruppe.Lager, false, new[] { "wer" }, Keine, "Die Schneehöhle ist fertig"),
        new("berg.schneehoehle_misslingt", Ereignisgruppe.Lager, false, new[] { "wer" }, Keine, "Die Schneehöhle ist eingefallen"),
        new("berg.sitzen_fest", Ereignisgruppe.Lager, false, Keine, new[] { "tage" }, "Der Sturm hält sie im Lager fest"),
        new("berg.zelt_kaputt", Ereignisgruppe.Lager, false, Keine, new[] { "ort" }, "Der Sturm hat ein Zelt zerstört"),
        new("berg.lager_weg", Ereignisgruppe.Lager, false, Keine, new[] { "ort" }, "Das Lager ist weg"),
        new("berg.zelt_gesichert", Ereignisgruppe.Lager, false, new[] { "wer" }, Keine, "Er geht hinaus und sichert das Zelt"),
        new("berg.vorrat_knapp", Ereignisgruppe.Lager, false, Keine, Keine, "Essen oder Gas reicht keinen Tag mehr"),
        new("berg.halbe_rationen", Ereignisgruppe.Lager, false, Keine, Keine, "Ab jetzt gibt es halbe Rationen"),
        new("berg.depot", Ereignisgruppe.Lager, false, Keine, new[] { "ort" }, "Sie legen ihre Last ab"),
        new("berg.ruhetag", Ereignisgruppe.Lager, true, Keine, Keine, "Ein ruhiger Tag im Basislager, in der Hütte oder auf dem Zeltplatz"),
        new("berg.ausruestung_geflickt", Ereignisgruppe.Lager, false, Keine, Keine, "Im Lager wird Ausrüstung geflickt"),
        new("berg.nacht", Ereignisgruppe.Lager, true, Keine, Keine, "Eine Nacht am Berg vergeht"),
        new("berg.morgen", Ereignisgruppe.Lager, true, Keine, Keine, "Der Morgen nach einer Nacht am Berg"),
        new("berg.vorrat_leer", Ereignisgruppe.Lager, false, Keine, Keine, "Es ist nichts mehr zu essen da"),
        new("berg.windmauer", Ereignisgruppe.Lager, false, Keine, Keine, "Man baut eine Mauer aus Schnee gegen den Wind"),
        new("berg.winterraum", Ereignisgruppe.Lager, false, Keine, Keine, "Die Hütte ist zu, nur der Winterraum ist offen"),

        // Leiten
        new("berg.plan_steht", Ereignisgruppe.Leiten, false, new[] { "wer" }, Keine, "Der Leiter sagt, wie es weitergeht"),
        new("berg.plan_geaendert", Ereignisgruppe.Leiten, false, new[] { "wer" }, Keine, "Der Leiter ändert den Plan (P178)"),
        new("berg.auftrag", Ereignisgruppe.Leiten, true, new[] { "wer", "wen" }, new[] { "ort" }, "Der Leiter gibt jemandem einen Auftrag (P67)"),
        new("berg.auftrag_abgelehnt", Ereignisgruppe.Leiten, false, new[] { "wer", "wen" }, Keine, "wer lehnt ab, wen ist der Leiter"),
        new("berg.gutes_wetter_kommt", Ereignisgruppe.Leiten, false, new[] { "wer" }, Keine, "Es soll gut werden, sie gehen los"),
        new("berg.gipfelteam", Ereignisgruppe.Leiten, false, new[] { "wer" }, Keine, "Das Gipfelteam wird bestimmt (P236)"),
        new("berg.nicht_im_gipfelteam", Ereignisgruppe.Leiten, false, new[] { "wer" }, Keine, "Er ist nicht dabei"),
        new("berg.auf_eigene_faust", Ereignisgruppe.Leiten, false, new[] { "wer" }, Keine, "Er geht ohne Auftrag los (P178)"),
        new("berg.hochtraeger_weigern_sich", Ereignisgruppe.Leiten, false, Keine, Keine, "Die Hochträger gehen heute nicht (P176)"),
        new("berg.freie_hand", Ereignisgruppe.Leiten, false, new[] { "wer" }, Keine, "Der Leiter lässt sie oben selbst entscheiden"),
        new("berg.leiter_sagt_nein", Ereignisgruppe.Leiten, false, new[] { "wer" }, Keine, "Über Funk kommt ein Nein"),
        new("berg.funk_stumm", Ereignisgruppe.Leiten, false, Keine, Keine, "Der Funk bleibt stumm"),
        new("berg.abbruch", Ereignisgruppe.Leiten, false, new[] { "wer" }, Keine, "Der Leiter bricht ab (P181)"),
        new("berg.abbau", Ereignisgruppe.Leiten, false, Keine, new[] { "ort" }, "Ein Lager wird abgebaut"),
        new("berg.anderes_ziel", Ereignisgruppe.Leiten, false, Keine, new[] { "ort" }, "Das Ziel geht nicht mehr, und jeder überlegt, was er jetzt macht"),
        new("berg.arzt_rat", Ereignisgruppe.Leiten, false, new[] { "wer" }, Keine, "Der Arzt sagt, dass jemand hinunter muss"),
        new("berg.posten_frei", Ereignisgruppe.Lager, false, Keine, Keine, "Posten fällt aus (P243)"),
        new("berg.warnung_funk", Ereignisgruppe.Gefahr, false, new[] { "wer" }, Keine, "Beobachter sieht eine Gefahr (P243)"),
        new("berg.erzaehlt_vom_berg", Ereignisgruppe.Lager, false, new[] { "wer" }, Keine, "Jemand erzählt, was er über einen Berg weiß (P238)"),
        new("berg.versprechen_gebrochen", Ereignisgruppe.Leiten, false, new[] { "wer" }, Keine, "Versprechen auf den Gipfelplatz wird gebrochen (P234)"),
        new("berg.partner_faellt_aus", Ereignisgruppe.Lager, false, new[] { "wer", "wen" }, Keine, "Einer aus der Seilschaft fällt aus (P309)"),
        new("berg.funk_meldung", Ereignisgruppe.Leiten, true, Keine, Keine, "Die Funkmeldung zur festen Zeit klappt (P176, P167)"),
        new("berg.funk_nichts_von_ihnen", Ereignisgruppe.Leiten, false, Keine, Keine, "Von einer anderen Gruppe kommt zum zweiten Mal keine Meldung (P176, P178)"),
        new("berg.melden_ja", Ereignisgruppe.Leiten, false, new[] { "wer" }, Keine, "Der Leiter sagt Ja, wenn man sich für eine Gruppe oder den Gipfel meldet (P78, P119, P181)"),
        new("berg.melden_nein", Ereignisgruppe.Leiten, false, new[] { "wer" }, Keine, "Der Leiter lehnt ab, wenn man sich meldet, und sagt warum (P78, P119, P181)"),
        new("berg.hinterher", Ereignisgruppe.Leiten, false, new[] { "wer" }, Keine, "Jemand steigt einem, der vorne geht, ohne Auftrag nach (P178)"),
        new("berg.leiter_sagt_ja", Ereignisgruppe.Leiten, false, new[] { "wer" }, Keine, "Man fragt über Funk, und der Leiter ist einverstanden (P177)"),
        new("berg.zelt_eng", Ereignisgruppe.Lager, false, new[] { "wer" }, Keine, "Zwei sitzen lange im selben Zelt und gehen sich auf die Nerven (P49, P54)"),
        new("berg.zelt_freunde", Ereignisgruppe.Lager, false, new[] { "wer" }, Keine, "Zwei sitzen lange im selben Zelt und verstehen sich gut (P49, P54)"),
        new("berg.zelt_beschaedigt", Ereignisgruppe.Lager, false, Keine, Keine, "Ein Zelt ist angeschlagen, steht aber noch (P118)"),
        new("berg.lager_verschneit", Ereignisgruppe.Lager, false, Keine, new[] { "ort" }, "Das Lager liegt unter Schnee (P118)"),
        new("berg.depot_gefunden", Ereignisgruppe.Lager, false, Keine, Keine, "Man findet das Depot wieder (P118)"),
        new("berg.vorrat_verweht", Ereignisgruppe.Lager, false, Keine, new[] { "ort" }, "Der Wind hat aus einem Lager Vorräte geholt (P118)"),
        new("berg.essen_verdorben", Ereignisgruppe.Lager, false, Keine, new[] { "ort" }, "Essen in einem Lager ist verdorben (P118)"),
        new("berg.depot_weg", Ereignisgruppe.Lager, false, Keine, Keine, "Das Depot ist nicht zu finden oder weggeweht (P118)"),
        new("berg.fixseile_weg", Ereignisgruppe.Gefahr, false, Keine, Keine, "Fixseile sind weg oder begraben (P99, P69, P102)"),
        new("berg.zelte_flachgelegt", Ereignisgruppe.Lager, false, Keine, new[] { "ort" }, "Man legt die Zelte flach, bevor man das Lager verlässt oder ein Sturm kommt (P118)"),
        new("berg.entschuldigung_abgelehnt", Ereignisgruppe.Entscheidung, false, new[] { "wer", "wen" }, Keine, "Jemand entschuldigt sich, und der andere nimmt es nicht an (P119)"),
        new("berg.steine_losgetreten", Ereignisgruppe.Entscheidung, false, new[] { "wer" }, Keine, "Jemand hat Steine losgetreten und gibt es zu (P49)"),
        new("berg.ausrede", Ereignisgruppe.Entscheidung, false, new[] { "wer" }, Keine, "Jemand hat Steine losgetreten und redet sich heraus (P49)"),
        new("berg.dank", Ereignisgruppe.Entscheidung, false, new[] { "wer" }, Keine, "Jemand bedankt sich, weil man ihm geholfen hat (P49)"),
        new("berg.last_abgenommen", Ereignisgruppe.Entscheidung, false, new[] { "wer", "wen" }, Keine, "Er nimmt einem Erschöpften die halbe Last ab (P130)"),
        new("berg.treffpunkt", Ereignisgruppe.Entscheidung, false, Keine, Keine, "Man macht Treffpunkt und Uhrzeit aus (P170)"),
        new("berg.erkundung_zurueck", Ereignisgruppe.Leiten, false, Keine, Keine, "Die Erkundungstour ist zurück und erzählt, was sie gesehen hat (P171)"),
        new("berg.fernglas", Ereignisgruppe.Leiten, false, Keine, Keine, "Man hat den Berg lange mit dem Fernglas angesehen"),
        new("berg.lasten_oben", Ereignisgruppe.Leiten, false, Keine, new[] { "ort" }, "Die Lasten sind im oberen Lager"),
        new("berg.pause_nach_tod", Ereignisgruppe.Leiten, false, Keine, Keine, "Nach einem Todesfall ist ein paar Tage Pause"),
        new("berg.wer_macht_weiter", Ereignisgruppe.Leiten, false, new[] { "wer" }, Keine, "Nach einem Todesfall wird jeder gefragt, ob er weitermacht"),
        new("berg.heimgehen", Ereignisgruppe.Leiten, false, new[] { "wer" }, Keine, "Jemand verlässt die Tour und geht heim"),
        new("berg.ein_hochtraeger_bleibt", Ereignisgruppe.Leiten, false, new[] { "wer" }, Keine, "Einer der Hochträger bleibt unten, die anderen gehen"),
        new("berg.fixseil_ausgebessert", Ereignisgruppe.Leiten, false, Keine, Keine, "Ein schlechtes Stück Fixseil ist ausgebessert"),
        new("berg.auftrag_erledigt", Ereignisgruppe.Leiten, false, new[] { "wer" }, Keine, "Eine Aufgabe ist gut erledigt"),
        new("berg.aufgabe_verpatzt", Ereignisgruppe.Leiten, false, new[] { "wer", "wen" }, new[] { "ort" }, "Die Last kommt nicht oben an, wer ist der Träger, wen der Leiter (FIX-18 B)"),
        new("berg.redet_rein", Ereignisgruppe.Leiten, false, new[] { "wer", "wen" }, Keine, "Der Leiter redet jemandem in seine Aufgabe, sie bleibt liegen (FIX-18 B)"),
        new("berg.unglueck_verhindert", Ereignisgruppe.Leiten, false, new[] { "wer", "wen" }, new[] { "ort" }, "Das Lager, aus dem der Leiter sie herausgehalten hat, ist weg (FIX-18 B)"),
        new("berg.gescheitert_fehler", Ereignisgruppe.Leiten, false, new[] { "wer" }, Keine, "Keiner war oben, und am Wetter lag es nicht (FIX-18 B)"),

        // Andere
        new("berg.andere_gruppe", Ereignisgruppe.Andere, false, Keine, Keine, "Sie treffen eine andere Gruppe"),
        new("berg.andere_ueber_ihnen", Ereignisgruppe.Andere, false, Keine, Keine, "Über ihnen klettert jemand und tritt Steine los"),
        new("berg.zusammengeschlossen", Ereignisgruppe.Andere, false, Keine, Keine, "Beide Gruppen gehen zusammen weiter"),
        new("berg.getrennt_weiter", Ereignisgruppe.Andere, false, Keine, Keine, "Jede geht für sich"),
        new("berg.vorbeigelassen", Ereignisgruppe.Andere, false, Keine, Keine, "Sie lassen die Schnelleren vorbei"),
        new("berg.konkurrenten", Ereignisgruppe.Andere, false, Keine, Keine, "Eine andere Gruppe will auch als Erste hinauf (P285)"),
        new("berg.andere_gesehen", Ereignisgruppe.Andere, false, Keine, Keine, "Man sieht andere Leute am Berg"),
        new("berg.andere_kommen_herunter", Ereignisgruppe.Andere, false, new[] { "wer" }, Keine, "Eine Gruppe kommt von oben und erzählt, wie es dort ist"),
        new("berg.andere_waren_zuerst", Ereignisgruppe.Andere, false, Keine, Keine, "Eine andere Gruppe war zuerst oben"),
        new("berg.huette_voll", Ereignisgruppe.Lager, false, Keine, Keine, "Die Hütte ist voll, sie schlafen auf dem Boden (P169)"),
        new("berg.lager_verlassen", Ereignisgruppe.Lager, false, Keine, Keine, "Sie finden ein altes Lager von anderen (P118)"),
        new("berg.engstelle", Ereignisgruppe.Andere, false, Keine, Keine, "An einer Engstelle muss man auf eine andere Gruppe warten"),
        new("berg.teilen_abgelehnt", Ereignisgruppe.Andere, false, Keine, Keine, "Eine andere Gruppe erlaubt nicht, dass man ihre Seile oder ihr Lager benutzt"),
        new("berg.teilen_erlaubt", Ereignisgruppe.Andere, false, Keine, Keine, "Man darf Seile, Spur oder Lager einer anderen Gruppe benutzen"),
        new("berg.ueberholt", Ereignisgruppe.Andere, false, Keine, Keine, "Man geht an einer langsameren Gruppe vorbei"),
        new("berg.warnung_rufen", Ereignisgruppe.Gefahr, false, new[] { "wer" }, Keine, "Leute aus einem anderen Team warnen vor etwas weiter oben"),
        new("berg.lawine_obenauf", Ereignisgruppe.Gefahr, false, new[] { "wer" }, Keine, "Die Lawine steht, und derjenige liegt obenauf oder schaut noch heraus"),
        new("berg.graben", Ereignisgruppe.Gefahr, false, Keine, Keine, "Man sucht und gräbt nach einem Verschütteten"),
        new("berg.zusammen_frage", Ereignisgruppe.Andere, false, new[] { "wer" }, Keine, "Eine andere Gruppe fragt, ob man zusammen weitergeht"),
        new("berg.toter_gefunden", Ereignisgruppe.Andere, false, Keine, Keine, "Man findet jemanden, der vor Jahren verschwunden ist"),

        // Not
        new("berg.braucht_hilfe", Ereignisgruppe.Not, false, new[] { "wer" }, Keine, "Er kommt nicht mehr allein hinunter"),
        new("berg.fremder_in_not", Ereignisgruppe.Not, false, Keine, Keine, "Jemand aus einer anderen Gruppe braucht Hilfe"),
        new("berg.wird_begleitet", Ereignisgruppe.Not, false, new[] { "wer", "wen" }, Keine, "wer bringt wen hinunter"),
        new("berg.wird_getragen", Ereignisgruppe.Not, false, new[] { "wen" }, Keine, "Sie tragen ihn"),
        new("berg.ruft_an", Ereignisgruppe.Not, false, new[] { "wer" }, Keine, "Sie rufen die Bergrettung an, mit dem Telefon oder von einer Hütte"),
        new("berg.hilfe_gerufen", Ereignisgruppe.Not, false, new[] { "wer" }, Keine, "Hilfe ist gerufen"),
        new("berg.rettung_da", Ereignisgruppe.Not, false, Keine, Keine, "Die Rettung ist da"),
        new("berg.rettung_gescheitert", Ereignisgruppe.Not, false, new[] { "wen" }, Keine, "Sie konnten ihm nicht mehr helfen"),
        new("berg.gerettet", Ereignisgruppe.Not, false, new[] { "wen" }, Keine, "Er ist in Sicherheit"),
        new("berg.vermisst", Ereignisgruppe.Not, false, new[] { "wen" }, Keine, "Er ist überfällig"),
        new("berg.suche", Ereignisgruppe.Not, false, new[] { "wer", "wen" }, Keine, "Sie suchen ihn"),
        new("berg.gefunden_lebend", Ereignisgruppe.Not, false, new[] { "wer", "wen" }, Keine, "Sie finden ihn lebend"),
        new("berg.gefunden_tot", Ereignisgruppe.Not, false, new[] { "wer", "wen" }, Keine, "Sie finden ihn tot"),
        new("berg.zurueckgelassen", Ereignisgruppe.Not, false, new[] { "wer", "wen" }, Keine, "wer lässt wen zurück (P130)"),
        new("berg.bleibt_bei_ihm", Ereignisgruppe.Not, false, new[] { "wer", "wen" }, Keine, "wer bleibt bei wen, bis er stirbt"),
        new("berg.tot", Ereignisgruppe.Not, false, new[] { "wer" }, new[] { "ursache" }, "Er ist tot"),
        new("berg.seilschaft_tot", Ereignisgruppe.Not, false, Keine, Keine, "Eine ganze Seilschaft kommt nicht zurück oder stirbt zusammen"),
        new("berg.abschied", Ereignisgruppe.Not, false, new[] { "wer", "wen" }, Keine, "Man nimmt Abschied von einem Toten"),
        new("berg.notruf_gehoert", Ereignisgruppe.Not, false, Keine, Keine, "Man hört Rufe oder sieht ein Notsignal"),
        new("berg.hilfe_angeboten", Ereignisgruppe.Not, false, new[] { "wer" }, Keine, "Jemand meldet sich, um einen Verletzten hinunterzubringen oder zu suchen"),
        new("berg.hilfe_verweigert", Ereignisgruppe.Not, false, new[] { "wer" }, Keine, "Jemand traut sich nicht zu helfen"),
        new("berg.keine_hilfe", Ereignisgruppe.Not, false, Keine, Keine, "Von außen kann oder wird niemand kommen"),
        new("berg.hubschrauber_wartet", Ereignisgruppe.Not, false, Keine, Keine, "Der Hubschrauber kann bei diesem Wetter oder bei Nacht nicht fliegen"),
        new("berg.hubschrauber_da", Ereignisgruppe.Not, false, Keine, Keine, "Der Hubschrauber kommt"),
        new("berg.suche_nichts", Ereignisgruppe.Not, false, new[] { "wen" }, Keine, "Die Suche hat nichts gebracht"),
        new("berg.suche_aufgegeben", Ereignisgruppe.Not, false, new[] { "wen" }, Keine, "Die Suche wird aufgegeben, der Gesuchte gilt als verschwunden"),
        new("berg.haelt_durch", Ereignisgruppe.Not, false, new[] { "wer" }, Keine, "Ein Verletzter oder Kranker hält noch durch"),
        new("berg.leeres_lager", Ereignisgruppe.Not, false, new[] { "wer" }, Keine, "Man kommt allein zurück, und die anderen sind schon fort"),
        new("berg.noch_jemand_da", Ereignisgruppe.Not, false, new[] { "wer" }, Keine, "Man kommt nach langem Fehlen zurück, und die anderen sind noch da"),
        new("berg.todgeglaubter_zurueck", Ereignisgruppe.Not, false, new[] { "wer" }, Keine, "Jemand, den alle für tot hielten, kommt zurück"),
        new("berg.unfall_gehoert", Ereignisgruppe.Not, false, Keine, Keine, "Man erfährt über Funk oder von anderen, dass am Berg etwas passiert ist"),

        // Was die Regeln rechnen und bisher niemand erzählte (TEXTLISTE Teil C). Die Texte dazu schreibt TEXTE, bis dahin bleiben sie still
        new("berg.arbeit_am_weg", Ereignisgruppe.Leiten, false, Keine, new[] { "ort" }, "Ein Tag Arbeit am Weg zum nächsten Lager, fertig ist er noch nicht"),
        new("berg.zelt_versetzt", Ereignisgruppe.Lager, false, Keine, new[] { "ort" }, "Sie nehmen ihr Zelt mit in ein anderes Lager"),
        new("berg.flaschen_abgelegt", Ereignisgruppe.Lager, false, new[] { "wer" }, new[] { "ort" }, "Er lässt volle Flaschen im Lager"),
        new("berg.neuer_leiter", Ereignisgruppe.Leiten, false, new[] { "wer" }, Keine, "Der Leiter ist ausgefallen, ab jetzt führt ein anderer"),
        new("berg.gipfelgang_abgesagt", Ereignisgruppe.Leiten, false, new[] { "wer" }, Keine, "Der Gang zum Gipfel fällt aus, bevor jemand oben umkehren musste"),
        new("berg.wartet_auf_wetter", Ereignisgruppe.Lager, false, new[] { "wer" }, Keine, "Er hat heute nichts zu tun, und der Plan weiß warum"),
        new("berg.kommt_wieder_allein", Ereignisgruppe.Not, false, new[] { "wer" }, new[] { "ort", "uhr" }, "Ein Vermisster schafft es selbst zurück"),
        new("berg.schmelze_beginnt", Ereignisgruppe.Gefahr, false, Keine, Keine, "Die Sonne kommt in die Wand, die ersten Steine und das Wasser kommen"),
        new("berg.recht_behalten", Ereignisgruppe.Entscheidung, false, new[] { "wer" }, Keine, "Jemand wollte nicht weiter, man ging doch, und später kehren sie um"),
        new("berg.warnung_uebergangen", Ereignisgruppe.Entscheidung, false, Keine, Keine, "Man ging trotz Bedenken weiter, und es ging gut oder nicht"),
        new("berg.umkehr_war_richtig", Ereignisgruppe.Entscheidung, false, Keine, Keine, "Nach dem Umkehren kommt das schlechte Wetter"),

        // Gipfel
        new("berg.gipfel_nah", Ereignisgruppe.Gipfel, false, Keine, new[] { "ort" }, "Es fehlt nicht mehr viel"),
        new("berg.gipfel", Ereignisgruppe.Gipfel, true, Keine, new[] { "ort", "uhr" }, "Sie stehen oben"),
        new("berg.route_zu_ende", Ereignisgruppe.Gipfel, false, Keine, new[] { "ort", "uhr" }, "Die Route ist mitten in der Wand zu Ende, einen Gipfel gibt es nicht (P340)"),
        new("berg.route_fertig", Ereignisgruppe.Gipfel, false, Keine, new[] { "ort", "uhr" }, "Die Route ist weit unter dem Gipfel zu Ende, von dort gehen sie zu Fuß hinunter (FIX-13)"),
        new("berg.erste_oben", Ereignisgruppe.Gipfel, false, Keine, new[] { "ort" }, "Vor ihnen war noch nie jemand hier"),
        new("berg.vorgipfel", Ereignisgruppe.Gipfel, false, Keine, new[] { "ort" }, "Es ist nur der Vorgipfel, oder die Kraft reicht nicht weiter"),
        new("berg.abstieg_beginnt", Ereignisgruppe.Gipfel, true, Keine, new[] { "ort", "uhr" }, "Sie gehen hinunter"),
        new("berg.falsch_abgestiegen", Ereignisgruppe.Gipfel, false, new[] { "wer" }, Keine, "Der Abstieg ist nicht der, den sie wollten"),
        new("berg.zurueck", Ereignisgruppe.Gipfel, true, Keine, new[] { "ort" }, "Alle sind wieder am Ausgangspunkt"),
        new("berg.unten_im_tal", Ereignisgruppe.Gipfel, false, Keine, Keine, "Der Abstieg endet in einem anderen Tal, an Straße oder Bahn, die Heimfahrt ist ein Satz (P323, FIX-13)"),
        new("berg.tour_zu_ende", Ereignisgruppe.Gipfel, false, Keine, Keine, "Die Tour ist vorbei"),
        new("berg.arbeit_getan", Ereignisgruppe.Gipfel, false, Keine, Keine, "Am Ziel einer Etappe ist die Arbeit dorthin getan (SPIELTEST-2, Punkt 14)"),
        new("berg.tag_zu_ende", Ereignisgruppe.Gipfel, false, Keine, Keine, "Nach der Arbeit sind sie wieder im Lager"),
        new("berg.gipfel_worte", Ereignisgruppe.Gipfel, true, new[] { "wer" }, Keine, "Jemand sagt oben etwas"),
        new("berg.andere_waren_hier", Ereignisgruppe.Gipfel, false, Keine, Keine, "Oben findet man Zeichen, dass schon andere hier waren"),
        new("berg.abstieg_lang", Ereignisgruppe.Gipfel, true, Keine, Keine, "Der Abstieg zieht sich"),
        new("berg.zurueck_ohne", Ereignisgruppe.Gipfel, false, Keine, new[] { "ort" }, "Man kommt zurück, und nicht alle sind dabei"),
        new("berg.anderer_abstieg", Ereignisgruppe.Gipfel, false, Keine, Keine, "Man nimmt einen anderen Weg hinunter als geplant"),
    };

    private static readonly Dictionary<string, Ereignisart> NachKennung = Alle.ToDictionary(e => e.Kennung, StringComparer.Ordinal);
    public static bool Gibt(string kennung) => NachKennung.ContainsKey(kennung);
    public static Ereignisart Hole(string kennung) => NachKennung.TryGetValue(kennung, out var e) ? e : throw new ArgumentException("Dieses Ereignis steht nicht in der Liste: " + kennung, nameof(kennung));
}
