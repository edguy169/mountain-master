using System.Text.Json;
using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Ruhm;

// Die Geschichte bis Ende 1962 mit den Namen aus dem Spiel (P211), Namen für neue Routen und wer verschwunden ist (P308)
public sealed partial class Ruhmthema
{
    private readonly Dictionary<string, IReadOnlyList<Chronikeintrag>> _geschichte = new(StringComparer.Ordinal);
    private Dictionary<string, int>? _vonDamals;
    /// <summary>Die bekannten Leute von 1963 nach ihrem Namen, soweit sie zur Welt gehören. Einmal nachgesehen.</summary>
    private Dictionary<string, int> VonDamals()
    {
        if (_vonDamals is not null) return _vonDamals; _vonDamals = new(StringComparer.Ordinal);
        foreach (var p in K.Bestand.Alle) if (R.Start.TryGetValue(p.Name, out var s) && s.GetProperty("geboren").GetInt32() == p.Kletterer.Geburtstag.Year) _vonDamals.TryAdd(p.Name, p.Nummer);
        return _vonDamals;
    }

    private Chronikeintrag Alt(int jahr, bool um, Chronikart art, string ziel, string route, IReadOnlyList<string> wer)
    {
        var d = VonDamals(); return new Chronikeintrag(new DateOnly(jahr, 1, 1), art, ziel, route, wer.Where(d.ContainsKey).Select(n => d[n]).ToArray(), string.Join(", ", wer)) { Ungefaehr = um };
    }

    private static Chronikart? Art(string rekord) => rekord switch { "Erstbesteigung" => Chronikart.Erstbesteigung, "Neue Route" => Chronikart.NeueRoute, "Erste im Winter" => Chronikart.ErsteImWinter, "Erste allein" => Chronikart.ErsterAllein, "Direttissima" => Chronikart.Direttissima, "Höchster Punkt" => Chronikart.HoechsterPunkt, _ => null };

    /// <summary>Wer bis Ende 1962 was als Erster gemacht hat. Wo die Liste niemanden kennt, steht ein gewürfelter Name, der zu Land und Zeit passt.</summary>
    private IReadOnlyList<Chronikeintrag> Geschichte(string ziel)
    {
        if (_geschichte.TryGetValue(ziel, out var fertig)) return fertig; if (Karriereregeln.IstAbenteuer(ziel) && K.Kern.Abenteuerregeln.Gibt(ziel) && K.Kern.Abenteuerregeln.Angabe(ziel).Erste is var (wann0, wer0)) return _geschichte[ziel] = new[] { Alt(wann0, false, Chronikart.Erstbesteigung, ziel, "", wer0) }; if (K.Regeln.Berge.Finde(ziel) is not { } berg || R.Abenteuerstufe(ziel) is not null) return _geschichte[ziel] = Array.Empty<Chronikeintrag>();
        var l = new List<Chronikeintrag>(); var routen = R.Altrouten(ziel).Where(r => r.Jahr > 0).ToArray(); var erfolge = R.ErfolgeAm[ziel].Where(e => e.Wer.Count > 0).OrderBy(e => e.Jahr).ToArray();
        if (!R.Unbestiegen(ziel))
        {
            var erster = erfolge.FirstOrDefault(e => e.Rekord == "Erstbesteigung"); int? jahr = erster?.Jahr ?? R.Erstbestiegen(ziel); var ueber = erster is not null ? null : jahr is int j ? routen.FirstOrDefault(r => r.Jahr == j) : routen.MinBy(r => r.Jahr);
            if (erster is not null) l.Add(Alt(erster.Jahr, false, Chronikart.Erstbesteigung, ziel, erster.Route, erster.Wer));
            else if (ueber is not null) l.Add(Alt(ueber.Jahr, ueber.Ungefaehr, Chronikart.Erstbesteigung, ziel, ueber.Id, ueber.Wer));
            else if (R.Altrouten(ziel).Count == 0 || jahr is not null)
            {
                // Ohne Eintrag ist auch das Jahr gewürfelt (ANNAHME: 1840 bis 1935)
                var z = new Zufall(Zahl(ziel)); var jahre = R.D.GetProperty("geschichte").GetProperty("alte_jahre"); int wann = jahr ?? (int)z.RandInt(jahre[0].GetInt32(), jahre[1].GetInt32());
                l.Add(Alt(wann, jahr is null, Chronikart.Erstbesteigung, ziel, "", new[] { AlterName(berg, wann, z) }));
            }
        }
        foreach (var r in routen) if (l.All(e => e.Route != r.Id)) l.Add(Alt(r.Jahr, r.Ungefaehr, Chronikart.NeueRoute, ziel, r.Id, r.Wer));
        foreach (var e in erfolge) if (Art(e.Rekord) is { } a && l.All(x => x.Art != a && !(a == Chronikart.NeueRoute && x.Art == Chronikart.Erstbesteigung) || x.Route != e.Route || a == Chronikart.HoechsterPunkt)) l.Add(Alt(e.Jahr, false, a, ziel, e.Route, e.Wer));
        return _geschichte[ziel] = l.OrderBy(e => e.Tag).ToArray();
    }

    private IEnumerable<Chronikeintrag> GeschichteVon(int wer) => K.Bestand.Finde(wer) is { } p && VonDamals().GetValueOrDefault(p.Name, -1) == wer ? AlteErfolge(p.Name) : Enumerable.Empty<Chronikeintrag>();
    private IEnumerable<Chronikeintrag> AlteErfolge(string name) => R.ErfolgeVon(name).Where(e => Art(e.Rekord) is not null).OrderBy(e => e.Jahr).Select(e => Alt(e.Jahr, false, Art(e.Rekord)!.Value, e.Ziel, e.Route, e.Wer));

    /// <summary>Immer dieselbe Zahl für denselben Berg, in jeder Welt.</summary>
    private static long Zahl(string s) { long h = 1469598103934665603; foreach (char c in s) h = unchecked((h ^ c) * 1099511628211); return h & 0x7FFFFFFFFFFF; }
    private string AlterName(Berginfo b, int jahr, Zufall z)
    {
        _kuerzel ??= K.Regeln.Daten["karriere"].GetProperty("laender").EnumerateObject().GroupBy(p => p.Value.GetString()!).ToDictionary(g => g.Key, g => g.First().Name, StringComparer.Ordinal);
        string land = b.Laender.Select(l => _kuerzel.GetValueOrDefault(l)).OfType<string>().FirstOrDefault() ?? "BRITISH"; var namen = K.Kern.Anlage.Namen; int geboren = jahr - 30;
        var orte = namen.Orte(land).ToArray(); string liste = namen.Kultur((long)(z.Random() * 1e9), land, orte[(int)(z.Random() * orte.Length)], geboren); return namen.Wuerfle((long)(z.Random() * 1e9), liste, false, Math.Max(1900, geboren), land, R.Start.ContainsKey).Ganz;
    }
    private Dictionary<string, string>? _kuerzel;

    // ---- Namen für neue Routen (P211) ------------------------------------------------------------------------------------------------------------------

    private readonly SortedDictionary<string, string> _routennamen = new(StringComparer.Ordinal);
    /// <summary>Wie eine Route in dieser Welt heißt. Ab 1963 so, wie sie der genannt hat, der sie als Erster kletterte.</summary>
    private string Weltname(string ziel, string route) => route.Length > 0 && K.Fern.Routen(ziel).FirstOrDefault(r => r.Id == route) is { Name.Length: > 0 } f && f.Jahr >= Startregeln.ErstesJahr ? f.Name : "";
    /// <summary>Überall derselbe Name (WM-FUNDE 3, S F19 und O F21): zuerst der Name, den sie in dieser Welt bekam, dann der aus dem Tourenbuch, so wie am Berg.</summary>
    public string Routenname(string ziel, string route) => _routennamen.TryGetValue(ziel + "|" + route, out var n) ? n : Weltname(ziel, route) is { Length: > 0 } hier ? hier : R.Altrouten(ziel).FirstOrDefault(r => r.Id == route)?.Name is { } alt ? K.Kern.Werte?.Routenname(route, K.Zeit.KarteVon(ziel)) is { Length: > 0 } buch ? buch : K.Kern.Bergnamen.Buchname(alt, K.Kern.Texte.Sprache == Texte.Grundsprache) : K.Fern.Routen(ziel).FirstOrDefault(r => r.Id == route) is { } f ? f.Jahr < Startregeln.ErstesJahr ? K.Kern.Bergnamen.Buchname(f.Name, K.Kern.Texte.Sprache == Texte.Grundsprache) : f.Name : "";
    public bool DarfBenennen(string ziel, string route) => K.SpielerLebt && (_chronikAm.GetValueOrDefault(ziel) ?? Keine).Any(i => _chronik[i] is { Art: Chronikart.NeueRoute } e && e.Route == route && e.Wer.Contains(K.Spieler));
    public bool NenneRoute(string ziel, string route, string name)
    {
        name = name.Trim(); if (name.Length is 0 or > 60 || !DarfBenennen(ziel, route)) return false; _routennamen[ziel + "|" + route] = name; return true;
    }

    private string Ersatzname(string name, Func<string, bool> weg) { for (int i = 2; ; i++) if (K.Kern.Texte.HoleIn(true, "karriere_fern.route_nummer", ("name", name), ("nummer", i)) is var n && !weg(n)) return n; }

    /// <summary>Der Spieler war als Erster auf einer Route. Er darf ihr jederzeit selbst einen Namen geben, hier stehen schon einmal ein paar zur Wahl.</summary>
    private void FrageNachName(Chronikeintrag e, int wurf = 0)
    {
        string Nach(int w) => K.Bestand[w].Kletterer.Nachname is { Length: > 0 } n ? n : K.Bestand[w].Kletterer.Vorname; var ich = K.Bestand[K.Spieler].Kletterer; var r = K.Fern.Routen(e.Ziel).FirstOrDefault(x => x.Id == e.Route); var da = K.Fern.Routen(e.Ziel).Where(x => x.Id != e.Route).Select(x => x.Name).Concat(R.Altrouten(e.Ziel).Select(x => x.Name)).Concat(_routennamen.Where(x => x.Key.StartsWith(e.Ziel + "|", StringComparison.Ordinal)).Select(x => x.Value)).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var lage = new Linien.Namenslage(ich.Land, e.Tag.Year, K.Fern.SeiteVon(e.Ziel, e.Route), r is { InDerWand: true } ? "wand" : "route", r is { InDerWand: true }, Nach(K.Spieler), e.Wer.Where(w => w != K.Spieler).Select(Nach).ToArray(), Array.Empty<string>(), "", Eigenschaften: ich.Eigenschaften.Select(x => K.Kern.Eigenschaften[x].Code).ToHashSet());
        var namen = Linien.Routennamen.Vorschlaege(lage, (long)(Fest("routenname/" + e.Route, wurf, e.Tag) * 1e9), 3, da.Contains).Select(n => TextRef.Von("karriere_ruhm.routenname", ("name", n))).ToArray();
        // Sind alle Vorschläge vergeben, bekommt sie denselben Ersatznamen wie bei jedem anderen, und es gibt nichts weiter zur Wahl (REDWM 12)
        namen = namen.Length == 0 ? new[] { TextRef.Von("karriere_ruhm.routenname", ("name", Ersatzname(Nach(K.Spieler), da.Contains))) } : namen.Append(TextRef.Von("karriere_ruhm.routenname_andere")).ToArray();
        K.Fragen.Stelle("ruhm/routenname", TextRef.Von("karriere_ruhm.frage_routenname", ("ziel", K.Regeln.Berge[e.Ziel].Name)), namen, 0, 0, K.Heute.AddDays(30), angabe: e.Ziel + "\n" + e.Route + "\n" + wurf, grund: Anhaltegrund.Einladung);
    }

    // ---- Verschwunden und wiedergefunden (P308) ----------------------------------------------------------------------------------------------------------

    /// <summary>Wo jemand liegt, den niemand gefunden hat. Das weiß nur das Spiel.</summary>
    /// <param name="Wer">0 bei jemandem von vor 1963, dann zählt der Name.</param>
    /// <param name="Ab">Vorher findet ihn niemand, weil ihn Schnee oder Eis begraben hat.</param>
    /// <param name="Tour">Seine letzte Tour in der Chronik, -1 ohne.</param>
    /// <param name="WarOben">Er stand oben, und niemand weiß es.</param>
    private sealed record Vermisst(int Wer, string Name, string Ziel, string Route, DateOnly Seit, DateOnly Ab, bool AufDerRoute, int Tour, bool WarOben);
    private readonly List<Vermisst> _vermisst = new(); private readonly SortedDictionary<int, int> _totAmBerg = new();
    private JsonElement Suche => K.Regeln.Daten["verschollen"].GetProperty("spaeter_gefunden");

    private void VerbindeGeschichte()
    {
        Auf<Gestorben>(m => { if (m.Art is Todesart.AmBerg or Todesart.Verschollen && K.Fahrten.Laufende(m.Wer) is not null) _totAmBerg[m.Wer] = (int)m.Art * 100 + (int)m.Ursache; });
        K.Fragen.BeiAntwort("ruhm/routenname", (f, wahl) => { var a = f.Angabe.Split('\n'); if (f.Antworten[wahl].Werte.TryGetValue("name", out var name)) NenneRoute(a[0], a[1], name); else if (DarfBenennen(a[0], a[1])) FrageNachName(_chronik[_chronikAm[a[0]].First(i => _chronik[i] is { Art: Chronikart.NeueRoute } e && e.Route == a[1] && e.Wer.Contains(K.Spieler))], int.Parse(a[2], System.Globalization.CultureInfo.InvariantCulture) + 1); });
        Auf<RekordGeschafft>(m => { if (m.Eintrag.Art == Chronikart.NeueRoute && K.SpielerLebt && m.Eintrag.Wer.Contains(K.Spieler)) FrageNachName(m.Eintrag); });
    }

    protected override void NeueWelt()
    {
        (_fuerWen, _seit) = (K.Spieler, K.Heute);
        // Vier aus der Hall of Fame liegen seit vor 1963 irgendwo am Berg
        foreach (var x in K.Regeln.Daten["hall_of_fame_tote"].GetProperty("leute").EnumerateArray())
        {
            var t = x.GetProperty("tod"); if (t.GetProperty("gefunden").ValueKind != JsonValueKind.Null || t.GetProperty("ort").GetString() is not { } ort || BergAus(ort) is not { Length: > 0 } ziel) continue;
            string u = t.GetProperty("ursache").GetString()!; int jahr = x.GetProperty("gestorben").GetInt32(); var ursache = u.Contains("Lawine", StringComparison.Ordinal) ? Todesursache.Lawine : u.Contains("abgestürzt", StringComparison.Ordinal) ? Todesursache.Sturz : Todesursache.Kaelte;
            Lege(0, x.GetProperty("name").GetString()!, ziel, "", new DateOnly(jahr, 7, 1), ursache, -1, false);
        }
    }

    private void Lege(int wer, string name, string ziel, string route, DateOnly seit, Todesursache ursache, int tour, bool oben)
    {
        var d = Suche; var liegt = d.GetProperty("weit_weg_liegt_auf_der_route"); bool begraben = ursache is Todesursache.Lawine or Todesursache.Spalte; var g = d.GetProperty("gletscher_jahre");
        double auf = liegt.GetProperty(ursache is Todesursache.Sturz or Todesursache.Steinschlag or Todesursache.Eisschlag ? "abgestürzt" : "erschöpft, erfroren oder krank").GetDouble();
        _vermisst.Add(new(wer, name, ziel, route, seit, begraben ? seit.AddYears((int)Wuerfel.RandInt(g[0].GetInt32(), g[1].GetInt32())) : seit, Wuerfel.Random() < auf, tour, oben));
    }

    public (DateOnly Tag, string Ziel, string Route, double Hoehe)? ZuletztGesehen(int wer) => wer > 0 && _vermisst.FirstOrDefault(v => v.Wer == wer) is { } v ? (v.Seit, v.Ziel, v.Route, v.Tour >= 0 && v.Tour < _touren.Count && _touren[v.Tour] is { Ausgang: not Tourausgang.Oben } t ? t.Hoechster : 0) : null;

    /// <summary>Nach der Tour: Wen niemand gefunden hat, der liegt ab jetzt irgendwo dort.</summary>
    private void Verschwinden(Fahrt f, string route, DateOnly tag, int[] geheim, int[] tote)
    {
        foreach (int w in tote.Union(geheim).Order()) if (_totAmBerg.Remove(w, out int wie) && wie / 100 == (int)Todesart.Verschollen) Lege(w, K.Bestand[w].Name, f.Ziel, route, tag, (Todesursache)(wie % 100), _touren.Count - 1, geheim.Contains(w));
    }

    /// <summary>Wer später auf derselben Route unterwegs ist, kann einen finden.</summary>
    private void Suchen(Fahrt f, string route)
    {
        for (int i = 0; i < _vermisst.Count; i++)
        {
            var v = _vermisst[i]; if (v.Ziel != f.Ziel || v.Route.Length > 0 && v.Route != route || K.Heute < v.Ab || f.Leute.Contains(v.Wer) || f.Leute.FirstOrDefault(K.Bestand.Lebt) is not (> 0 and var finder)) continue;
            // Von den Alten kennt niemand die Route, dann liegt er für diese Gruppe meist daneben
            var d = Suche.GetProperty("gruppen_weit_weg_auf_derselben_route"); double chance = d.GetProperty(v.AufDerRoute && (v.Route.Length > 0 || Wuerfel.Random() < .25) ? "liegt auf der Route" : "liegt daneben").GetDouble();
            // Liegt er auf der Karte des Spielers und ist dort schon gefunden, steht es fest. Sonst entscheidet der Wurf, und die Karte erfährt es (REDWM 53)
            var hier = v.Wer > 0 ? K.Kern.Verschollene.Alle.LastOrDefault(t => t.Nummer == v.Wer) : null; bool schon = hier is { Bekannt: true }; if (!schon && Wuerfel.Random() >= chance) continue;
            _vermisst.RemoveAt(i--); if (hier is not null && !schon) Notfall.Verschollene.Gefunden(K.Kern.Notfallregeln.Verschollen, hier, K.Heute, Wuerfel); bool weit = hier?.WieWeitGeklaert ?? Wuerfel.Random() < K.Regeln.Daten["verschollen"].GetProperty("dann_klaert_sich").GetProperty("wie_weit_er_war").GetDouble();
            bool erster = v.WarOben && weit && Berichtige(v); Melde(new Gefunden(v.Wer, v.Name, v.Ziel, f.Leute.Contains(f.Leiter) && K.Bestand.Lebt(f.Leiter) ? f.Leiter : finder, v.Seit, weit && v.WarOben, erster));
        }
    }

    /// <summary>Er war doch oben. Die Chronik wird berichtigt, wer bis dahin als Erster galt, behält Ansehen und Ruhm.</summary>
    /// <returns>Ja, wenn er damit der Erste war.</returns>
    private bool Berichtige(Vermisst v)
    {
        var t = _touren[v.Tour]; var oben = t.Dabei.Where(w => w == v.Wer || t.Tote.Contains(w) && _vermisst.Any(x => x.Tour == v.Tour && x.Wer == w && x.WarOben)).ToArray(); if (oben.Length == 0) return false;
        bool gipfel = !EndetInDerWand(t.Ziel, t.Route); _touren[v.Tour] = t with { Ausgang = Tourausgang.Oben, Oben = oben, Dabei = t.Dabei.Except(oben).ToArray(), Hoechster = gipfel ? Math.Round(K.Regeln.Berge[t.Ziel].Hoehe) : t.Hoechster };
        bool erster = false;
        foreach (var art in new[] { Chronikart.Erstbesteigung, Chronikart.NeueRoute })
        {
            if (art == Chronikart.Erstbesteigung && (!gipfel || !R.Unbestiegen(t.Ziel)) || art == Chronikart.NeueRoute && R.Altrouten(t.Ziel).Any(r => r.Id == t.Route)) continue;
            int i = _chronik.FindIndex(e => e.Art == art && e.Ziel == t.Ziel && (art == Chronikart.Erstbesteigung || e.Route == t.Route)); if (i >= 0 && _chronik[i].Tag <= t.Tag) continue;
            if (i >= 0) _chronik.RemoveAt(i); _chronik.Add(new Chronikeintrag(t.Tag, art, t.Ziel, t.Route, oben)); erster = true;
        }
        Neubau(); return erster;
    }
    /// <summary>Baut alles, was sich aus den Touren ergibt, noch einmal auf, genau wie beim Laden.</summary>
    private void Neubau()
    {
        var touren = _touren.ToArray(); var chronik = _chronik.ToArray(); var neben = _nebenbei.ToArray();
        _touren.Clear(); _chronik.Clear(); _nebenbei.Clear(); _tourenAm.Clear(); _tourenVon.Clear(); _chronikAm.Clear(); _chronikVon.Clear(); _berg.Clear(); _route.Clear(); _frauOben.Clear(); _everestLaender.Clear(); _freieWeltweit = 0;
        foreach (var t in touren) MerkeTour(t); foreach (var n in neben) MerkeNebenbei(n.Ziel, n.Frei, n.Winter, n.Flaschen, n.Rang, n.Leute); foreach (var e in chronik) MerkeEintrag(e);
    }

    private void SchreibeVermisste(JsonObject teil)
    {
        teil["vermisst"] = new JsonArray(_vermisst.Select(v => (JsonNode?)new JsonArray(v.Wer, v.Name, v.Ziel, v.Route, v.Seit.DayNumber, v.Ab.DayNumber, v.AufDerRoute, v.Tour, v.WarOben)).ToArray());
        teil["tot"] = Zahlen(_totAmBerg.SelectMany(p => new[] { p.Key, p.Value }));
    }
    private void LiesVermisste(JsonObject teil)
    {
        foreach (var n in teil["vermisst"]!.AsArray()) _vermisst.Add(new(n![0]!.GetValue<int>(), n[1]!.GetValue<string>(), n[2]!.GetValue<string>(), n[3]!.GetValue<string>(), DateOnly.FromDayNumber(n[4]!.GetValue<int>()), DateOnly.FromDayNumber(n[5]!.GetValue<int>()), n[6]!.GetValue<bool>(), n[7]!.GetValue<int>(), n[8]!.GetValue<bool>()));
        var z = Zahlen(teil["tot"]); for (int i = 0; i < z.Length; i += 2) _totAmBerg[z[i]] = z[i + 1];
    }
}
