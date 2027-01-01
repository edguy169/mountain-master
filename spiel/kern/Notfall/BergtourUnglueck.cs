using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Gefahren;
using MountainMaster.Kern.Notfall;

namespace MountainMaster.Kern.Entscheiden;

public enum Unglueckart : byte { Lawine, Spalte, Absturz }

/// <summary>Einem Partner ist gerade etwas passiert, und noch hat niemand etwas getan (RETTUNG Punkt 5).</summary>
public sealed class Unglueck
{
    public required Unglueckart Art { get; init; }
    /// <summary>Wen es erwischt hat, mit seiner Lage unter dem Schnee und dem, was ihm dabei passierte.</summary>
    internal List<(int Wer, Verschuettung Lage, Unfallfolge Folge, bool Schlaeft)> Opfer { get; } = new();
    public IEnumerable<int> Wen => Opfer.Select(o => o.Wer);
    /// <summary>So tief liegt er in der Spalte oder unter ihnen.</summary>
    public double TiefeM { get; init; }
    internal bool Gehalten; internal Nothandlung? Wahl;
    /// <summary>Er ist tot, und das sieht erst, wer bei ihm ist.</summary>
    internal int? TotErst;

    internal JsonObject Speichern() => new() { ["art"] = (int)Art, ["tiefe"] = TiefeM, ["gehalten"] = Gehalten, ["wahl"] = Wahl is { } w ? (int)w : null, ["tot"] = TotErst, ["opfer"] = new JsonArray(Opfer.Select(o => (JsonNode?)new JsonArray(o.Wer, (int)o.Lage, (int)o.Folge, o.Schlaeft)).ToArray()) };
    internal static Unglueck Laden(JsonObject o)
    {
        var u = new Unglueck { Art = (Unglueckart)o["art"]!.GetValue<int>(), TiefeM = o["tiefe"]!.GetValue<double>(), Gehalten = o["gehalten"]!.GetValue<bool>(), Wahl = (Nothandlung?)o["wahl"]?.GetValue<int>(), TotErst = o["tot"]?.GetValue<int>() }; foreach (var x in o["opfer"]!.AsArray()) u.Opfer.Add((x![0]!.GetValue<int>(), (Verschuettung)x[1]!.GetValue<int>(), (Unfallfolge)x[2]!.GetValue<int>(), x[3]!.GetValue<bool>())); return u;
    }
}

// Nach einer Lawine, einem Sturz in die Spalte oder einem Absturz entscheidet erst einer, was sie tun, dann geschieht es. Der Spieler wird gefragt, alle anderen entscheiden nach P170. Gerechnet wird für alle mit denselben Zahlen (P72).
public sealed partial class Bergtour
{
    /// <summary>Wer noch auf den Beinen ist und etwas tun kann.</summary>
    private static List<Mitglied> KannHelfen(Berggruppe g, Unglueck u) => g.Lebende.Where(l => !u.Wen.Contains(l.Nummer) && !l.Hilflos && l.Koerper.EntscheidetMit && l.Koerper.Gehen.Kann != Kann.GehtNicht && Verletzt(l.Koerper) < 3).ToList();
    /// <summary>Fragt man hier den Spieler? Nur wenn er selbst noch helfen kann.</summary>
    private bool FragtNachUnglueck(Berggruppe g, Mitglied opfer) => Rettung is not null && Fern is null && Regie is null && Spielweise != Spielweise.Ueberspringen && g.Lebende.Any(l => l.Spieler && !ReferenceEquals(l, opfer) && l.Koerper.EntscheidetMit && !l.Hilflos && l.Koerper.Gehen.Kann != Kann.GehtNicht);

    /// <summary>Andere Seilschaften in Rufweite, die beim Graben oder Ziehen helfen können, und wie viele Minuten sie brauchen. ANNAHME: Sie gehen den Weg herüber mit 2 km je Stunde.</summary>
    private List<(Mitglied Wer, double Minuten)> InRufweite(Berggruppe g)
    {
        var r = new List<(Mitglied, double)>(); void Auch(Berggruppe x) { double m = Meter(x.Feld, g.Feld); if (m <= Rettung!.Regeln.RufweiteM && x.Not is null && x.Unglueck is null && Math.Abs((x.Jetzt - g.Jetzt).TotalHours) <= 2) foreach (var l in x.Lebende) if (l.Koerper.Gehen.Kann == Kann.Selbst && l.Koerper.EntscheidetMit && !(l.Spieler && Spielweise != Spielweise.Ueberspringen)) r.Add((l, m / 2000 * 60)); }
        foreach (var x in Gruppen) if (!ReferenceEquals(x, g) && x.Stand == Gruppenstand.Unterwegs) Auch(x); if (Rettung!.Nachbarn is { } n) foreach (var x in n(g)) Auch(x); return r;
    }

    /// <summary>Entscheidet und tut, was zu tun ist. Wahr, solange der Spieler überlegt.</summary>
    private bool Loese(Berggruppe g)
    {
        var u = g.Unglueck!; var frei = KannHelfen(g, u); var opfer = g.Leute.FirstOrDefault(l => l.Nummer == u.Opfer[0].Wer); if (opfer is null || !g.Lebende.Any()) { g.Unglueck = null; if (opfer is not null && u.TotErst is not null) Melde(g, "berg.tot", new[] { opfer.Nummer }, new object[] { opfer.Koerper.Ursache }); return false; }
        var ich = frei.FirstOrDefault(l => l.Spieler); bool fragt = ich is not null && Spielweise != Spielweise.Ueberspringen; if (fragt && u.Wahl is null) { FrageUnglueck(g, u, ich!, opfer, frei); return true; }
        g.Unglueck = null; var wahl = u.Wahl ?? (u.Art == Unglueckart.Lawine ? Nothandlung.Graben : Nothandlung.Herausziehen);
        // Jeder andere entscheidet selbst, ob er es sich hier traut
        var aussicht = Chance(u, frei.Count) is var c && c >= .5 ? HilfeAussicht.Gut : c >= .1 ? HilfeAussicht.Gering : HilfeAussicht.Keine; double h = Math.Max(.1, Dauert(u, frei.Count) / 60);
        var droht = frei.Count > 0 ? V.Bleiben(frei, g.Feld, g.Jetzt, h) : Array.Empty<double>(); var machen = new List<Mitglied>(); for (int i = 0; i < frei.Count; i++) if (fragt && frei[i] == ich ? wahl != Nothandlung.InSicherheit : E.Gefahr(frei[i].Jetzt(g.Jetzt), Dabei(g, droht[i])) <= E.GrenzeRettung(frei[i].Jetzt(g.Jetzt), frei[i].Naehe(opfer.Nummer), frei[i].Ziel, aussicht == HilfeAussicht.Keine ? HilfeAussicht.Gering : aussicht)) machen.Add(frei[i]);
        bool ruft = fragt ? wahl == Nothandlung.HilfeRufen : machen.Count >= 3 || machen.Count == 1 && u.Art == Unglueckart.Spalte; var nahe = ruft ? InRufweite(g) : new(); double erst = wahl == Nothandlung.ErstSchauen || ruft && machen.Count == 1 ? Rettung!.Regeln.ErstWartenStunden * 60 : 0;
        if (ruft) Melde(g, nahe.Count > 0 ? "berg.rufen_gehoert" : "berg.rufen_ohne_antwort").Mit(("leute", nahe.Count > 0 ? nahe.Count : null), ("minuten", nahe.Count > 0 ? (int)Math.Ceiling(nahe.Min(n => n.Minuten)) : null));
        if (u.Art == Unglueckart.Lawine) GrabeAus(g, u, machen, nahe, erst);
        else if (u.Art == Unglueckart.Spalte) { if (erst > 0) Vor(g, erst / 60); if (machen.Count == 0) Geht(); if (opfer.Lebt) AusDerSpalte(g, opfer, new Unfall(Unfallursache.Spalte, u.Opfer[0].Folge, u.TiefeM, u.Gehalten, InDerSpalte: true), machen.Concat(nahe.Select(x => x.Wer)).ToArray()); }
        else Hinunter(g, u, opfer, machen, erst, wahl);
        if (fragt && wahl == Nothandlung.InSicherheit && opfer.Lebt && u.Art != Unglueckart.Lawine && g.Not is { } n) { n.Wahl = Nothandlung.Weggehen; n.Entschieden = false; }
        g.NeuEntscheiden = true; g.Anlass = Lagenart.Not; return false;
        void Geht() => Melde(g, "berg.laesst_ihn", new[] { (ich ?? frei.FirstOrDefault() ?? g.Lebende.First()).Nummer, opfer.Nummer });
    }
    private Moeglichkeit Dabei(Berggruppe g, double droht) => new(Was.Bleiben) { ZumZiel = false, Chance = droht, Wetter = Vorausschau.Grob(V.Lage(g.Feld, g.Jetzt)), Rueckweg = 9 };
    /// <summary>Wie gut es für ihn steht, wenn sie sofort anfangen, so wie es die Tabellen sagen.</summary>
    private double Chance(Unglueck u, int helfer) => u.Art == Unglueckart.Lawine ? u.Opfer.Max(o => _u.Treffer.Ueberlebt(o.Lage, helfer, null)) : u.Art == Unglueckart.Spalte ? helfer > 0 ? .9 : .3 : .3;
    /// <summary>Minuten, die sie ungefähr brauchen.</summary>
    private double Dauert(Unglueck u, int helfer) => u.Art switch { Unglueckart.Lawine => u.Opfer.Sum(o => _u.Gefahren.R.Graben(null, Math.Max(1, helfer), o.Lage == Verschuettung.Tief)), Unglueckart.Spalte => 60, _ => Math.Max(5, u.TiefeM / Rettung!.Regeln.SteilMJeStunde * 60) };

    private void FrageUnglueck(Berggruppe g, Unglueck u, Mitglied ich, Mitglied opfer, List<Mitglied> frei)
    {
        V.Vergiss(); var p = ich.Jetzt(g.Jetzt); double c = Chance(u, frei.Count), min = Dauert(u, frei.Count), erst = Rettung!.Regeln.ErstWartenStunden * 60; var aussicht = c >= .5 ? HilfeAussicht.Gut : c >= .1 ? HilfeAussicht.Gering : HilfeAussicht.Keine; double grenze = E.GrenzeRettung(p, ich.Naehe(opfer.Nummer), ich.Ziel, aussicht == HilfeAussicht.Keine ? HilfeAussicht.Gering : aussicht);
        double G(double stunden) => E.Gefahr(p, Dabei(g, V.Bleiben(new[] { ich }, g.Feld, g.Jetzt, Math.Max(.1, stunden))[0])); var m = new List<Notwahl> { new(u.Art switch { Unglueckart.Lawine => Nothandlung.Graben, Unglueckart.Spalte => Nothandlung.Herausziehen, _ => Nothandlung.ZuIhm }, G(min / 60), grenze, min / 60, 0) };
        if (u.Art == Unglueckart.Lawine) m.Add(new(Nothandlung.ErstSchauen, G(min / 60), grenze, (min + erst) / 60, 0)); m.Add(new(Nothandlung.HilfeRufen, G((min + erst) / 60), grenze, (frei.Count > 1 ? min : min + erst) / 60, 0)); m.Add(new(Nothandlung.InSicherheit, 0, grenze, 0, 0));
        int rat = m[0].Gefahr > grenze ? m.Count - 1 : frei.Count >= 3 ? m.FindIndex(x => x.Was == Nothandlung.HilfeRufen) : 0; _notOffen = (g, m); Notfrage = new Notfallfrage(g, ich, opfer, aussicht, m, rat);
    }

    /// <summary>Während sie arbeiten, droht ihnen dort dasselbe wie jedem, der so lange bleibt. Was in der ersten Zeit herunterkommt, sieht nur, wer noch zur Seite steht.</summary>
    private void Droht(Berggruppe g, IReadOnlyList<Mitglied> wer, double stunden, List<Action> danach)
    {
        if (wer.Count == 0 || stunden <= 0) return; var (tag, uhr) = Vorausschau.Zeit(g.Jetzt); bool offen = _u.GrabenOffen; _u.GrabenOffen = false; var e = _u.Warte(wer.Select(l => l.Geher).ToArray(), g.Feld, tag, uhr, stunden, _w); _u.GrabenOffen = offen; MerkeLawine(g, e);
        for (int i = 0; i < wer.Count; i++) { int vorher = Verletzt(wer[i].Koerper); foreach (var x in e.Stuecke[i].Unfaelle) _k.Verunglueckt(wer[i].Koerper, x, _w, Meldungen, wer[i].Geher.Ausstattung.Hat(Teil.Helm)); Unfaelle(g, wer[i], e.Stuecke[i].Unfaelle, vorher, danach); }
    }

    /// <summary>Suchen und graben (P72). Die flach Liegenden zuerst, einer nach dem anderen, und wer später dazukommt, hilft ab dann mit.</summary>
    private void GrabeAus(Berggruppe g, Unglueck u, List<Mitglied> wer, List<(Mitglied Wer, double Minuten)> nahe, double erst)
    {
        double minuten = erst; if (wer.Count + nahe.Count > 0) Melde(g, "berg.graben").Mit(("leute", wer.Count + nahe.Count), ("verschuettete", u.Opfer.Count)); var aus = new List<(Mitglied M, Unfallfolge Folge, int? Retter)>(); var dauer = new List<double>(); var lag = new List<Verschuettung>();
        foreach (var o in u.Opfer.OrderBy(o => o.Lage)) { var m = g.Leute.First(l => l.Nummer == o.Wer); if (!m.Lebt) continue; var da = wer.Concat(nahe.Where(n => n.Minuten <= minuten + 1e-9 || wer.Count == 0).Select(n => n.Wer)).ToList(); if (wer.Count == 0 && nahe.Count > 0) minuten = Math.Max(minuten, nahe.Min(n => n.Minuten)); var (f, r) = _u.Grabe(m.Geher, o.Lage, o.Folge, da.Select(l => l.Geher).ToList(), _w, ref minuten, !o.Schlaeft); aus.Add((m, f, r)); dauer.Add(minuten); lag.Add(o.Lage); }
        var danach = new List<Action>(); if (erst > 0) Vor(g, erst / 60); Droht(g, wer.Where(l => l.Lebt).ToArray(), (minuten - erst) / 60, danach); Vor(g, (minuten - erst) / 60);
        foreach (var (m, f, r) in aus)
        {
            if (!m.Lebt) continue; if (f == Unfallfolge.Tot) { int vorher = Verletzt(m.Koerper); var x = new Unfall(Unfallursache.Lawine, f, 0, false); _k.Verunglueckt(m.Koerper, x, _w, Meldungen, m.Geher.Ausstattung.Hat(Teil.Helm)); Pruefe(g, m, vorher, danach); }
            else { int nr = aus.FindIndex(x => x.M == m); var wie = new (string, object?)[] { ("minuten", Math.Max(1, (int)Math.Round(dauer[nr]))), ("lage", lag[nr]), ("folge", f), ("leute", wer.Count + nahe.Count) }; if (r is { } retter) Melde(g, "berg.ausgegraben", new[] { retter, m.Nummer }).Mit(wie); else Melde(g, "berg.lawine_obenauf", new[] { m.Nummer }).Mit(wie); }
        }
        foreach (var d in danach) d(); if (wer.Count == 0 && KannHelfen(g, u) is { Count: > 0 } sahen) foreach (var l in sahen) if (nahe.Count == 0) { var (m, _, _) = aus[0]; Melde(g, "berg.zurueckgelassen", new[] { l.Nummer, m.Nummer }).Mit(("lebt", m.Lebt), ("hoffnung", m.Lebt)); Erlebe(g, l, Erlebnis.Zurueckgelassen, 0, m); var z = Rettung!.Regeln.HatZurueckgelassen; if (m.Lebt) { Rettung.Denkt?.Invoke(m.Nummer, l.Nummer, z.Vertrauen, z.Sympathie); Rettung.Merkt?.Invoke(new(m.Nummer, l.Nummer, Berganlassart.Zurueckgelassen)); } }
    }

    /// <summary>Er ist aus ihrem Blick gestürzt. Was mit ihm ist, sehen sie erst, wenn sie bei ihm sind. ANNAHME: Hinunter geht es so schnell wie beim Ablassen (P72).</summary>
    private void Hinunter(Berggruppe g, Unglueck u, Mitglied opfer, List<Mitglied> wer, double erst, Nothandlung wahl)
    {
        var danach = new List<Action>(); if (erst > 0) Vor(g, erst / 60); if (wer.Count > 0) { double h = Dauert(u, wer.Count) / 60; Droht(g, wer.Where(l => l.Lebt).ToArray(), h, danach); Vor(g, h); Melde(g, "berg.bei_ihm", new[] { wer.FirstOrDefault(l => l.Lebt)?.Nummer ?? wer[0].Nummer, opfer.Nummer }).Mit(("meter", u.TiefeM), ("minuten", Math.Max(1, (int)Math.Round(h * 60))), ("lebt", opfer.Lebt), ("kann", opfer.Lebt ? opfer.Koerper.Gehen.Kann : null)); }
        if (u.TotErst is not null) Melde(g, "berg.tot", new[] { opfer.Nummer }, new object[] { opfer.Koerper.Ursache }).Mit(("meter", u.TiefeM), ("sofort", false)); foreach (var d in danach) d();
        if (opfer.Lebt && wer.Count == 0 && g.Not is null) Hilfe(g, opfer);
    }
}
