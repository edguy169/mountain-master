using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Entscheiden;

// Was die Ereignisse zum Erzählen mitbekommen (TEXTWERTE Punkt 1). Hier wird nichts entschieden und nicht gewürfelt: Jeder Wert ist der, mit dem die Tour an dieser Stelle selbst rechnet.
public sealed partial class Bergtour
{
    /// <summary>Worauf man hier steht oder klettert.</summary>
    internal string Boden(int feld)
    {
        if (feld < 0 || feld >= _g.N) return "geroell"; var r = _u.Rechnung; if (_g.Eis[feld] >= 3 || r.IstEis(feld)) return "eis"; if (r.IstFirn(feld)) return "schnee"; return _g.Fels[feld] >= 2 ? "fels" : "geroell";
    }
    private static string Seilwort(Vorgehen wie, bool abseilen) => abseilen ? "abgeseilt" : wie.AmFixseil ? "fixseil" : Seilwort(wie.Seil);
    internal static string Seilwort(Seilart? s) => s switch { Seilart.Gesichert => "gesichert", Seilart.Gleichzeitig => "zusammen", _ => "ohne" };
    private string Seilwort(Berggruppe g, Mitglied m) { foreach (var (l, st, wie, _) in _gehen) if (l.Contains(m)) return Seilwort(wie, false); return Seilwort(m.Geher.Zuletzt); }
    private static int? Lauf(Berggruppe g, int wer) { foreach (var s in g.Seile) if (s.Leute.Any(l => l.Nummer == wer)) return Math.Max(1, s.Lauf.Versuche); return null; }
    private static int Esstage(IEnumerable<Mitglied> leute) => (int)Math.Floor(leute.Where(l => l.Lebt).Select(l => Math.Max(0, l.Rationen)).DefaultIfEmpty(0).Min());
    internal static string? Oedem(Mitglied m) { foreach (var l in m.Koerper.Leiden) if (l.Art is Zustandsart.Lungenoedem or Zustandsart.Hirnoedem) return Bergangaben.Zustand(l.Art); return null; }
    private static string Steilwort(Stelle st) => Math.Abs(st.Hoehenmeter) >= st.LaengeM * .95 ? "senkrecht" : Math.Abs(st.Hoehenmeter) >= st.LaengeM * .7 ? "steil" : "flach";
    private static string? Linienkennung(Weg w) => w.Route?.Id;
    private int? Irrzeit(Berggruppe g) { int? h = g.VerirrtSeit is { } seit ? Math.Max(1, (int)Math.Round((g.Jetzt - seit).TotalHours)) : null; g.VerirrtSeit = null; return h; }

    /// <summary>Warum es hier am Fels oder Eis nicht geht: wegen der Nässe, dem Eis, dem brüchigen Fels, oder weil es einfach zu schwer ist.</summary>
    private string Felsgrund(Berggruppe g, Stelle st)
    {
        int f = st.Glieder[st.Glieder.Length / 2].Feld; var w = V.Lage(st.FeldVon, g.Jetzt); bool fels = _g.Fels[f] >= 2 && _g.Eis[f] == 0; var (tag, _) = Vorausschau.Zeit(g.Jetzt);
        return fels && w.Vereist && w.Nass > 0 ? "vereist" : fels && w.Nass > 0 ? "nass" : fels && _u.Rechnung.Festigkeit(f, tag) >= 3 ? "bruechig" : w.Dunkel ? "dunkel" : "zu_schwer";
    }
    private string Scheitergrund(Berggruppe g, Stelle st, Mitglied[] l, Stellenblick b, Ergebnis e, int wer)
    {
        if (e.Griffe.Contains(wer)) return "griff_bricht"; var m = Array.Find(l, x => x.Nummer == wer); if (e.Stuecke.FirstOrDefault(s => s.Kletterer == wer)?.Unfaelle.FirstOrDefault(u => u.Ursache == Unfallursache.Sturz) is { Grund: Sturzgrund.GriffBricht or Sturzgrund.Ausgerutscht } u) return Bergangaben.Wort(u.Grund);
        if (m is { Koerper.Energie: < 25 }) return "kraft"; if (e.Hindernis is Hindernis.KeineHaken or Hindernis.KeineSicherung) return "keine_haken"; string f = Felsgrund(g, st); return f;
    }

    /// <summary>Was bei einem Sturz oder Treffer geschah, so wie es die Tour gerechnet hat.</summary>
    private (string, object?)[] Unfallwerte(Berggruppe g, Mitglied m, Unfall u, int vorher)
    {
        var helm = m.Geher.Ausstattung[Bewegung.Teil.Helm]; var art = Verletzt(m.Koerper) > vorher ? m.Koerper.Leiden.Where(l => Koerperregeln.IstVerletzung(l.Art)).MaxBy(l => l.Stufe) : null; bool lawine = u.Ursache == Unfallursache.Lawine; var l0 = lawine && Verlauf.Lawinen.Count > 0 ? Verlauf.Lawinen[^1].Was : null; if (l0 is not null && !l0.Erfasst.Contains(m.Nummer)) l0 = null;
        int? haelt = null; if (u is { Ursache: Unfallursache.Sturz or Unfallursache.Spalte, Gehalten: true }) foreach (var s in g.Seile) if (s.Leute.Contains(m)) haelt = s.Leute.FirstOrDefault(x => x != m && x.Lebt)?.Nummer;
        return new (string, object?)[]
        {
            ("grund", u.Grund == Sturzgrund.Keiner ? null : u.Grund), ("halt", u.Halt == Sturzhalt.Keiner ? null : u.Halt), ("meter", u.HoeheM >= 1 ? u.HoeheM : null), ("folge", u.Folge), ("gehalten", u.Ursache is Unfallursache.Sturz or Unfallursache.Spalte ? u.Gehalten : null), ("seil", Seilwort(g, m)), ("boden", Boden(g.Feld)), ("helm", helm is not null),
            ("verletzung", art is null ? null : Bergangaben.Zustand(art.Art)), ("stufe", art?.Stufe ?? (u.Stufe is > 0 and var st ? (Stufe)st : null)), ("helfer", haelt ?? u.Retter), ("von", u.Von), ("losgetreten", u.Ursache == Unfallursache.Steinschlag ? u.Von is not null : null), ("lage", u.Lage), ("leute", l0?.Erfasst.Length), ("groesse", lawine ? u.Klein ? "klein" : l0 is null ? "gross" : l0.Stufe : null), ("ausgeloest", l0 is null ? null : l0.Ausgeloest > 0 ? "selbst" : "von_oben"), ("vorn", l0 is { Vorn: > 0 } ? l0.Vorn : null),
            ("klettern", g.Stelle < g.Weg.Stellen.Count && g.Naechste.Klettern), ("versuch", u.Ursache == Unfallursache.Sturz && g.Stelle < g.Weg.Stellen.Count && g.Naechste.Klettern ? Lauf(g, m.Nummer) : null),
        };
    }
    /// <summary>Woran und wie jemand starb. Kam er gleich bei einem Sturz um, stehen Höhe und Grund dabei.</summary>
    private (string, object?)[] Sterben(Berggruppe g, Mitglied m, Unfall? sturz) => new (string, object?)[] { ("sofort", sturz is not null || m.Koerper.Ursache is Todesursache.Lawine or Todesursache.Steinschlag or Todesursache.Eisschlag or Todesursache.Blitz), ("grund", sturz is null || sturz.Grund == Sturzgrund.Keiner ? null : sturz.Grund), ("halt", sturz is null || sturz.Halt == Sturzhalt.Keiner ? null : sturz.Halt), ("meter", sturz is { HoeheM: >= 1 } ? sturz.HoeheM : null), ("seil", Seilwort(g, m)), ("boden", Boden(g.Feld)) };
    private (string, object?)[] Verletzen(Berggruppe g, Mitglied m, int stufe, Unfall? sturz) => new (string, object?)[] { ("stufe", (Stufe)stufe), ("kann", m.Koerper.Gehen.Kann), ("grund", sturz is null || sturz.Grund == Sturzgrund.Keiner ? null : sturz.Grund), ("meter", sturz is { HoeheM: >= 1 } ? sturz.HoeheM : null), ("seil", Seilwort(g, m)), ("helm", m.Geher.Ausstattung.Hat(Bewegung.Teil.Helm)) };
    /// <summary>Wie die Tour endet.</summary>
    private (string, object?)[] Ende(Berggruppe g) => new (string, object?)[] { ("oben", g.WarOben), ("alle_gesund", g.Leute.All(l => l.Lebt && Koerperregeln.Schlimmste(l.Koerper) < Stufe.Mittel)), ("tage", Math.Max(1, (int)Math.Ceiling((g.Jetzt - g.LosAb).TotalDays))), ("leute", g.Lebende.Count()) };

    /// <summary>Warum sie nicht weitergehen: was dem, der führt, an der ungefährlichsten Möglichkeit weiterzugehen am meisten Sorgen macht.</summary>
    private string Umkehrwort(Lagebild b) => Umkehrwort(b, b.Personen[Math.Max(0, b.Leute.FindIndex(l => ReferenceEquals(l, b.G.Fuehrer)))], b.Je.Select(x => x[Math.Max(0, b.Leute.FindIndex(l => ReferenceEquals(l, b.G.Fuehrer)))]).ToArray(), b.Personen);
    private string Umkehrwort(Lagebild b, Person p, IReadOnlyList<Moeglichkeit> ms, IReadOnlyList<Person> alle)
    {
        if (b.Lage == Lagenart.Umkehrzeit) return "umkehrzeit"; if (b.Lage == Lagenart.Beben) return "beben"; if (b.G.WeissVerirrt) return "verirrt"; Moeglichkeit? weiter = null; double wie = double.MaxValue;
        foreach (var m in ms) if (m.ZumZiel && m.Art is Was.Weiter or Was.Schnell or Was.Haken or Was.Allein or Was.Abstieg or Was.Abseilen && E.Gefahr(p, m, alle) is var x && x < wie) (weiter, wie) = (m, x); return weiter is null ? "kein_weg" : E.Sorge(p, weiter, alle);
    }
    private string Sorge(Person p, Moeglichkeit m, IReadOnlyList<Person> alle) => E.Sorge(p, m, alle);

    /// <summary>In so vielen Tagen soll der Sturm kommen, den ihr Bericht meldet.</summary>
    private int? SturmIn(Berggruppe g, List<Mitglied> leute)
    {
        var tag = DateOnly.FromDateTime(g.Jetzt); var q = Quelle(g); double risiko = leute.Max(l => l.Koerper.Koennen(Faehigkeit.Risiko)); int weit = _welt.Vorhersage.Reichweite(_welt.Zone, tag.Year, q, risiko); if (weit <= 0) return null;
        var x = _welt.Vorhersage.Fuer(_welt.Zone, tag, weit, q, risiko); for (int d = 1; d < x.Length; d++) if (x[d] == Phase.Sturm) return d; return null;
    }

    /// <summary>Das Schlimmste, was ihm fehlt, null wenn nichts.</summary>
    internal static string? Schlimmstes(Mitglied m) => m.Koerper.Leiden.Where(l => l.Art != Zustandsart.Panik).MaxBy(l => l.Stufe) is { } x ? Bergangaben.Zustand(x.Art) : m.Koerper.Hoehenkrankheit >= 46 ? Bergangaben.Zustand(Zustandsart.Hoehenkrankheit) : null;
    /// <summary>Wie es um den steht, der Hilfe braucht.</summary>
    private (string, object?)[] Not(Berggruppe g, Kern.Notfall.Notlage? n, Mitglied m, Kern.Notfall.Notart? art = null) => new (string, object?)[] { ("lage", art ?? n?.Art), ("kann", m.Koerper.Gehen.Kann), ("verletzung", Schlimmstes(m)), ("stunden", n is null ? null : Math.Max(1, (int)Math.Round((g.Jetzt - n.Seit).TotalHours))), ("meter_hinunter", Math.Max(0, (double)_g.Z[g.Feld] - _g.Z[(g.Abwaerts ? g.Weg : g.Ab).Stellen[^1].FeldBis])), ("gerufen", n is null ? null : n.Gemeldet is not null) };
    /// <summary>Wer in dieser Gegend und diesem Jahr kommt, wenn man Hilfe ruft.</summary>
    private string Werkommt(Berggruppe g) => Rettung!.Dienst.Stufe switch { Kern.Notfall.Rettungsstufe.Niemand => "niemand", Kern.Notfall.Rettungsstufe.ZuFuss => "freiwillige", Kern.Notfall.Rettungsstufe.Bergrettung => "bergrettung", _ => KannHolen(g.Feld) ? "hubschrauber" : "niemand_bis_hier" };

    // ---- Was ein Text wegnimmt, nimmt das Spiel auch weg (TEXTWERTE Punkt 6, Textregeln Abschnitt 10) ----------------------------------------------

    /// <summary>Was ein Text verlieren lassen darf. Es geht genau so verloren, wie wenn es einem beim Klettern herunterfällt (P125), und Essen wird weniger wie beim Essen.</summary>
    public static readonly string[] Verluste = { Bewegung.Teil.Hammer, Bewegung.Teil.Handschuh, Bewegung.Teil.Brille, Bewegung.Teil.Pickel, "essen" };
    /// <summary>ANNAHME (ZAHLEN_OFFEN, Texte): Verschütteter Tee, ein Topf Suppe oder ein Stück Brot sind ein Viertel der Tagesration, Brennstoff steckt im Spiel in der Ration.</summary>
    internal const double Mahlzeit = .25;
    internal bool KannVerlieren(Berggruppe g, int wer, string was)
    {
        return g.Leute.FirstOrDefault(l => l.Nummer == wer) is { Lebt: true } m && (was == "essen" ? m.Rationen > 2 * Mahlzeit : HatNoch(m, was, _u.Regeln.HammerBis));
    }
    internal static bool HatNoch(Mitglied m, string was, int hammerBis)
    {
        var a = m.Geher.Ausstattung; return was == Bewegung.Teil.Handschuh ? !m.Koerper.HandschuhWeg : was == Bewegung.Teil.Brille ? !m.Koerper.BrilleWeg : was == Bewegung.Teil.Hammer ? a[Bewegung.Teil.Felssicherung] is { } fs && fs.Modell.KaufbarAb <= hammerBis : was == Bewegung.Teil.Pickel && a.Hat(Bewegung.Teil.Pickel);
    }
    /// <summary>Der Spieler hat gelesen, dass es weg ist. Fehlt danach Ausrüstung, reden sie neu, wie bei jedem anderen Verlust.</summary>
    internal bool Verliert(Berggruppe g, int wer, string was)
    {
        if (!KannVerlieren(g, wer, was)) return false; var m = g.Leute.First(l => l.Nummer == wer); if (was == "essen") { m.Rationen -= Mahlzeit; return true; } Kleinkram.Nimm(m.Geher, was); V.Vergiss(); return true;
    }
}
