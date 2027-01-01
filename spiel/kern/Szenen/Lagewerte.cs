using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using Bergereignis = MountainMaster.Kern.Entscheiden.Bergereignis;

namespace MountainMaster.Kern.Szenen;

/// <summary>
/// Was sich zu jedem Ereignis sagen lässt, ganz gleich welches es ist: wo es geschah, was als Nächstes kommt, wie viele sie sind und wie es dem geht, von dem die Rede ist (TEXTWERTE Punkt 1 und 3).
/// Was das Ereignis selbst schon weiß, bleibt. Teures wird nur gerechnet, wenn ein Text es braucht.
/// </summary>
public static class Lagewerte
{
    /// <summary>Die Werte, die jedes Ereignis bekommt, soweit es sie gibt.</summary>
    public static IEnumerable<string> Namen => Bergangaben.Allgemein;
    /// <summary>Rechnet alles aus, auch wenn noch kein Text danach fragt. Für das Verzeichnis und die Prüfungen.</summary>
    public static bool Alles { get; set; }

    /// <summary>Zählt mit, was vorkommt und mit welchen Werten. Nur für spiel/TEXTWERTE.md, im Spiel ist es leer.</summary>
    public static Action<Bergereignis>? Zaehle { get; set; }

    /// <summary>Auf einer Tour: aus der Gruppe des Spielers.</summary>
    internal static void Fuelle(Bergereignis e, Spielkern k, Bergtour t, Berggruppe g, DateTime? sturmSeit = null)
    {
        var G = k.Gelaende!; var weg = g.Weg; int stelle = Wo(weg, g.Stelle, e.Feld), ziel = (g.Abwaerts ? weg : g.Auf).Stellen[^1].FeldBis; double hoch = (double)G.Z[ziel] - G.Z[e.Feld];
        e.Mit(("leute", g.Lebende.Count()), ("unterwegs", Math.Max(1, (int)Math.Round((e.Tag.ToDateTime(TimeOnly.MinValue).AddHours(e.Uhr) - g.LosAb).TotalHours))), ("tag", Math.Max(1, e.Tag.DayNumber - DateOnly.FromDateTime(g.LosAb).DayNumber + 1)), ("hoehe", (double)G.Z[e.Feld]), (g.Abwaerts ? "meter_hinunter" : "meter_weiter", Math.Abs(hoch)), ("boden", t.Boden(e.Feld)), ("essen_tage", (int)Math.Floor(g.Lebende.Select(l => Math.Max(0, l.Rationen)).DefaultIfEmpty(0).Min())), ("funk", g.Funk), ("zelt", g.Zelt));
        if (g.Leute.FirstOrDefault(l => l.Spieler) is { Geher.LastKg: >= 1 } ich) e.Mit(("deine_last", ich.Geher.LastKg));
        if (g.Umkehrzeit is { } u && !g.Abwaerts && u > g.Jetzt) e.Mit(("bis_umkehrzeit", (int)Math.Floor((u - g.Jetzt).TotalHours))); if (e.Kennung == "berg.sturm_vorbei" && sturmSeit is { } seit) e.Mit(("stunden", Math.Max(1, (int)Math.Round((g.Jetzt - seit).TotalHours))));
        if (e.Beteiligte.Count > 0 && g.Leute.FirstOrDefault(l => l.Nummer == e.Beteiligte[0]) is { } wer) Mensch(e, wer); Orte(e, k, weg, stelle, ziel); int oben = g.Auf.Stellen[^1].FeldBis; foreach (int o in G.OrteAmFeld(oben)) if (k.Welt!.Jahr.Steht(o)) { e.Mit(("ziel_ort", o)); break; }
        // Ist einer weiter unten oder oben als die anderen, weil sie sich geteilt haben, weiß man, wie weit
        foreach (int p in e.Beteiligte) if (g.Leute.All(l => l.Nummer != p) && t.Gruppen.FirstOrDefault(x => x.Leute.Any(l => l.Nummer == p)) is { } andere && andere.Stand is not (Gruppenstand.Unten or Gruppenstand.Gerettet) && Math.Abs((double)G.Z[andere.Feld] - G.Z[g.Feld]) is >= 5 and var da) { e.Mit((G.Z[andere.Feld] > G.Z[g.Feld] ? "meter_ueber_dir" : "meter_unter_dir", da)); break; }
        Zaehle?.Invoke(e);
    }

    /// <summary>Im Lager einer Expedition.</summary>
    internal static void Fuelle(Bergereignis e, Spielkern k, Expedition x)
    {
        int lager = Math.Max(0, x.Lager.FindIndex(l => l.Feld == e.Feld)); var l = x.Lager[lager]; var hier = x.Leute.Where(p => p.Da && p.Wo == lager).ToArray();
        e.Mit(("leute", Math.Max(1, hier.Length)), ("tag", Math.Max(1, e.Tag.DayNumber - x.Beginn.DayNumber + 1)), ("hoehe", l.Hoehe), ("lager", lager), ("essen_tage", lager == 0 ? null : (int)Math.Floor(l.Rationen / Math.Max(1, hier.Length))), ("flaschen", lager == 0 || l.Flaschen < 1 ? null : (int)l.Flaschen), ("funk", x.Funk), ("meter_weiter", Math.Max(0, x.Gipfelhoehe - l.Hoehe)));
        if (e.Beteiligte.Count > 0 && x.Leute.FirstOrDefault(p => p.Nummer == e.Beteiligte[0]) is { } wer) { Mensch(e, wer.M); e.Mit(("hochtraeger", wer.Hochtraeger)); } e.Mit(("letzter_ort", lager > 0 ? -1 - x.Lager[lager - 1].Feld : null), ("naechster_ort", lager + 1 < x.Lager.Count ? -1 - x.Lager[lager + 1].Feld : null), ("ort_hier", -1 - l.Feld), ("ort_lage", "da"));
        if (Gefragt(k, e, "gegenueber")) Gegenueber(e, k, null);
        Zaehle?.Invoke(e);
    }

    private static void Mensch(Bergereignis e, Mitglied wer) => Mensch(wer, e.Mit);
    internal delegate object Gib(params (string, object?)[] werte);
    /// <summary>Wie es dem geht, von dem die Rede ist. Am Berg und auf Abenteuern dasselbe.</summary>
    internal static void Mensch(Mitglied wer, Gib gib)
    {
        var b = wer.Koerper; gib(("lebt", b.Tot ? false : true), ("kann", b.Gehen.Kann), ("helm", wer.Geher.Ausstattung.Hat(Teil.Helm)), ("handschuhe", !b.HandschuhWeg), ("brille", !b.BrilleWeg), ("nass", b.Durchnaesst), ("muede", b.Energie < 25 ? "erschoepft" : b.Energie < 45 ? "muede" : "frisch"), ("verletzt", Koerperregeln.Schlimmste(b)), ("sauerstoff", b.Flasche), ("last", wer.Geher.LastKg >= 1 ? wer.Geher.LastKg : null));
    }
    private static bool Gefragt(Spielkern k, Bergereignis e, string was) => Alles || k.Texte.Berg.Braucht(e.Kennung, was) || was == "gegenueber" && k.Texte.Berg.Braucht(e.Kennung, "gegenueber_richtung");

    /// <summary>An welcher Stelle des Wegs liegt dieses Feld? Zuerst dort, wo sie gerade sind, dann rückwärts.</summary>
    private static int Wo(Weg weg, int stelle, int feld)
    {
        for (int i = Math.Min(stelle, weg.Stellen.Count - 1); i >= 0; i--) if (weg.Stellen[i].FeldVon == feld || weg.Stellen[i].Glieder.Any(x => x.Feld == feld)) return i; return Math.Clamp(stelle, 0, weg.Stellen.Count - 1);
    }

    /// <summary>Wo sie sind, was als Nächstes kommt und woran sie zuletzt vorbeikamen. Genannt wird nur, was es in diesem Jahr gibt.</summary>
    private static void Orte(Bergereignis e, Spielkern k, Weg weg, int stelle, int ziel)
    {
        var G = k.Gelaende!; var w = k.Ortswendungen; var jahr = k.Welt!.Jahr; double z = G.Z[e.Feld]; bool Gilt(int o) => jahr.Steht(o) && w.Kennt(G.Ordner, Bergnamen.Kurz(G.Orte[o].Name)); int? hier = null; foreach (int o in G.OrteAmFeld(e.Feld)) if (Gilt(o)) { hier = o; break; }
        int? vor = null, danach = null, platz = null; double platzhoch = 0, platzweg = 0, lauf = 0; for (int i = stelle; i < weg.Stellen.Count; i++) { var st = weg.Stellen[i]; lauf += st.LaengeM; if (st.Ort < 0 || !jahr.Steht(st.Ort) || G.Orte[st.Ort].Feld == e.Feld) continue; if (platz is null) (platz, platzhoch, platzweg) = (st.Ort, G.Z[st.FeldBis] - z, lauf); if (Gilt(st.Ort)) { danach = st.Ort; break; } }
        for (int i = stelle - 1; i >= 0 && vor is null; i--) if (weg.Stellen[i].Ort is >= 0 and var o && G.Orte[o].Feld != e.Feld && Gilt(o)) vor = o;
        // Dort, oder gleich darüber oder darunter
        string? lage = hier is null ? null : "da"; if (hier is null) foreach (var o in new[] { vor, danach }) if (o is { } n && Math.Abs(G.Z[G.Orte[n].Feld] - z) is >= 5 and var weit && weit <= w.NahM) { (hier, lage) = (n, G.Z[G.Orte[n].Feld] > z ? "darunter" : "darueber"); break; }
        e.Mit(("ort_hier", hier), ("ort_lage", lage), ("ort_stufe", hier is not null ? "name" : w.Gelaendearten.Contains(Baustein(G, e.Feld) ?? "") ? "gelaende" : "hoehe"), ("naechster_ort", danach), ("letzter_ort", vor), ("platz_ort", platz), ("platz_meter", platz is null || Math.Abs(platzhoch) < 1 ? null : Math.Abs(platzhoch)), ("platz_richtung", platz is null ? null : platzhoch >= 0 ? "auf" : "ab"), ("platz_weg", platz is null ? null : platzweg), ("seite", Seite(G, weg, stelle)), ("naechstes_gelaende", NaechstesGelaende(G, weg, stelle, e.Feld)));
        if (Gefragt(k, e, "gegenueber")) Gegenueber(e, k, ziel);
    }
    internal static string? Baustein(Gelaende g, int feld) => feld >= 0 && feld < g.N && g.Bausteine.Count > g.Baustein[feld] ? g.Bausteine[g.Baustein[feld]] : null;
    /// <summary>Was für Gelände als Nächstes kommt, wenn es ein anderes ist.</summary>
    private static string? NaechstesGelaende(Gelaende g, Weg weg, int stelle, int feld) { string? hier = Baustein(g, feld); for (int i = stelle; i < weg.Stellen.Count; i++) foreach (var x in weg.Stellen[i].Glieder) if (Baustein(g, x.Feld) is { } b && b != hier) return b; return null; }

    /// <summary>Biegt der Weg hier nach links oder rechts ab? Geradeaus gibt es kein Wort.</summary>
    private static string? Seite(Gelaende g, Weg weg, int stelle)
    {
        if (stelle + 1 >= weg.Stellen.Count) return null; var a = weg.Stellen[stelle]; var b = weg.Stellen[stelle + 1]; double ax = (double)g.X[a.FeldBis] - g.X[a.FeldVon], ay = (double)g.Y[a.FeldBis] - g.Y[a.FeldVon], bx = (double)g.X[b.FeldBis] - g.X[b.FeldVon], by = (double)g.Y[b.FeldBis] - g.Y[b.FeldVon]; double la = Math.Sqrt(ax * ax + ay * ay), lb = Math.Sqrt(bx * bx + by * by); if (la < 1 || lb < 1) return null;
        double kreuz = (ax * by - ay * bx) / (la * lb); return Math.Abs(kreuz) < .35 ? null : kreuz > 0 ? "rechts" : "links";          // die y-Achse der Karte zeigt nach Süden. ANNAHME: ab rund 20 Grad
    }

    private static readonly string[] Himmel = { "ost", "nordost", "nord", "nordwest", "west", "suedwest", "sued", "suedost" };
    /// <summary>Der auffälligste Gipfel gegenüber, den man von hier sieht, und in welcher Richtung er steht. Bei Nacht, Nebel und Wolken gibt es keinen.</summary>
    private static void Gegenueber(Bergereignis e, Spielkern k, int? ziel)
    {
        var G = k.Gelaende!; var welt = k.Welt!; if (welt.Wetter.Hell(welt.Zone, e.Tag) is var (von, bis) && (e.Uhr < von || e.Uhr > bis) || !welt.Wetter.FreieSicht(welt.Zone, G.Z[e.Feld], e.Tag, e.Uhr)) return; double x = G.X[e.Feld], y = G.Y[e.Feld], z = G.Z[e.Feld]; (int Ort, double Wert, double Dx, double Dy)? best = null; var augen = welt.Sicht.AugenAuf(e.Feld);
        foreach (var o in G.Orte.Select((o, i) => (o, i)).Where(o => o.o.Art == "gipfel" && o.o.Feld >= 0 && !o.o.Name.Any(char.IsDigit) && o.o.Feld != ziel).Select(o => { double dx = o.o.X - x, dy = o.o.Y - y, d = Math.Sqrt(dx * dx + dy * dy); return (Ort: o.i, Dx: dx, Dy: dy, D: d, Wert: (G.Z[o.o.Feld] - z + 1500) / Math.Max(1000, d)); }).Where(o => o.D is > 1500 and < 15000 && o.Wert > 0).OrderByDescending(o => o.Wert).Take(8))
            if (welt.Sicht.Entfernung(augen, G.Orte[o.Ort].Feld) >= 0) { best = (o.Ort, o.Wert, o.Dx, o.Dy); break; }
        if (best is not { } b) return; double winkel = Math.Atan2(-b.Dy, b.Dx); e.Mit(("gegenueber", b.Ort), ("gegenueber_richtung", Himmel[((int)Math.Round(winkel / (Math.PI / 4)) + 8) % 8]));
    }
}
