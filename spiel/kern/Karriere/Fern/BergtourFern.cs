using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Karriere.Fern;

namespace MountainMaster.Kern.Entscheiden;

// Abkürzungen für ferne Touren (WM-E). Sie gelten nur, wenn an der Vorausschau der schnelle Blick hängt, beim Spieler also nie. Was herauskommt, ist dasselbe wie mit der ganzen Beratung.
public sealed partial class Bergtour
{
    private Fernblick? Fern => V.Schnell;

    /// <summary>Sicher ist auf diesem Stück keine Stelle, an der sie mit Haken klettern dürften: Die Punkte des Vorsteigers liegen höchstens zwei unter denen, die im Blick stehen (Seil von oben, Ziehen).</summary>
    private bool OhneHaken(Stueckblick[]? ueblich)
    {
        if (Fern is null || (Fernblick.Test & 4) != 0 || ueblich is null) return false;
        foreach (var x in ueblich) { double beste = double.NegativeInfinity; bool klettert = false; foreach (var s in x.Summe) if (s is double p) { klettert = true; beste = Math.Max(beste, p); } if (klettert && _u.Regeln.Klappt(beste - (x.Summe.Length > 1 ? 2 : 0)) <= _u.Regeln.Haken.ErlaubtBis) return false; }
        return true;
    }

    /// <summary>
    /// Fühlt sich jeder mit demselben wohl und wäre er mit Rasten oder Biwakieren nicht früher am Ziel, steht das Ergebnis der Beratung schon fest, und Umkehren will dann keiner (P170).
    /// Früher am Ziel kann er damit nur sein, wenn er dadurch eine der Nächte spart, die er sonst noch braucht.
    /// </summary>
    private bool IstKlar(Lagebild b, double[] energie, bool schlecht, bool bleiben)
    {
        if (Fern is null || (Fernblick.Test & 1) != 0 || schlecht || b.Wahlen.Count == 0 || b.Lage == Lagenart.Umkehrzeit || b.Wahlen[0].Was is not (Was.Weiter or Was.Abstieg or Was.Suchen)) return false; int n = b.Leute.Count, wahl = -1;
        foreach (var l in b.Leute) if (l.Spieler || !l.Koerper.EntscheidetMit || l.HatLuft && !l.Koerper.Flasche) return false;
        for (int i = 0; i < n; i++)
        {
            var ms = new Moeglichkeit[b.Je.Count]; for (int w = 0; w < ms.Length; w++) ms[w] = b.Je[w][i]; var will = E.Will(b.Personen[i], ms, b.Grenzen[i], b.Personen, b.G.Abwaerts); if (will.Art != Wunschart.Gern || wahl >= 0 && will.Nr != wahl) return false; wahl = will.Nr;
            if (!b.G.Abwaerts && E.Verboten(b.Personen[i], ms[wahl])) return false;
        }
        if (bleiben && Naechte(b.G, b.Leute, energie, b.Braucht!) is > 0 and var ohne)
        {
            var g = b.G; var kraft = new double[n]; var braucht = Array.ConvertAll(b.Braucht!, x => x * Ausgeruht); double Danach(Func<int, double> dazu) { for (int i = 0; i < n; i++) kraft[i] = Math.Min(b.Leute[i].Koerper.Obergrenze, energie[i] + dazu(i)); return Naechte(g, b.Leute, kraft, braucht); }
            var hell = V.Hell(g.Jetzt.Hour >= 12 ? g.Jetzt.AddDays(1) : g.Jetzt).Von; if (hell <= g.Jetzt) hell = V.Hell(g.Jetzt.AddDays(1)).Von; double h = Math.Max(1, (hell - g.Jetzt).TotalHours); if (h + Danach(i => NachtBringt(g, b.Leute, i) * Math.Min(1, h / 8)) > ohne) b.OhneBiwak = true;
            var u = Um(g.Feld, g.Jetzt); if (1 + Danach(i => _k.PauseBringt(b.Leute[i].Koerper, 1, u, b.Leute[i].Koerper.Flasche)) > ohne) b.OhnePause = true; if (!b.OhneBiwak || !b.OhnePause) return false;
        }
        if ((Fernblick.Test & 32) != 0) { KlarTest = (b, wahl); return false; }
        b.Klar = wahl; return true;
    }

    /// <summary>Wollen alle dasselbe und nicht nur als Notlösung, ändert auch die Möglichkeit umzukehren daran nichts mehr.</summary>
    private bool SindEinig(Lagebild b)
    {
        if (Fern is null || (Fernblick.Test & 2) != 0 || b.Wahlen.Count == 0 || b.G.Abwaerts || b.Lage == Lagenart.Umkehrzeit) return false; int wahl = -1;
        foreach (var l in b.Leute) if (l.Spieler || !l.Koerper.EntscheidetMit) return false;
        for (int i = 0; i < b.Leute.Count; i++)
        {
            var ms = new Moeglichkeit[b.Je.Count]; for (int w = 0; w < ms.Length; w++) ms[w] = b.Je[w][i]; var will = E.Will(b.Personen[i], ms, b.Grenzen[i], b.Personen);
            if (will.Art is not (Wunschart.Gern or Wunschart.MitBedenken or Wunschart.Wartet) || wahl >= 0 && will.Nr != wahl || !ms[will.Nr].ZumZiel || E.Verboten(b.Personen[i], ms[will.Nr])) return false; wahl = will.Nr;
        }
        b.Klar = wahl; return true;
    }

    /// <summary>Den Rückweg derselben Route plant eine ferne Gruppe erst, wenn sie ihn braucht, aber so, wie sie es beim Losgehen getan hätte: ausgeruht wie damals.</summary>
    private void PlaneSpaeter(Berggruppe g, DateTime gut)
    {
        var auf = g.Auf; var leute = g.Leute.ToArray(); var kraft = leute.Select(l => l.Koerper.Energie).ToArray();
        g.ZurueckSpaeter = () => { var jetzt = leute.Select(l => l.Koerper.Energie).ToArray(); for (int i = 0; i < jetzt.Length; i++) leute[i].Koerper.Energie = kraft[i]; try { return PlanHinunter(g, auf.Zurueck(), gut); } finally { for (int i = 0; i < jetzt.Length; i++) leute[i].Koerper.Energie = jetzt[i]; } };
    }

    // Gab es ab hier schon keinen Umweg, gibt es weiter oben auf derselben Linie am selben Tag auch keinen
    private (Weg?, DateTime) _ohneUmweg;
    private bool KeinUmweg(Berggruppe g) => (Fernblick.Test & 64) != 0 || Fern is not null && ReferenceEquals(_ohneUmweg.Item1, g.Auf) && _ohneUmweg.Item2 == g.Jetzt.Date;
    private (Weg Weg, int Stelle)? SucheUmweg(Berggruppe g) { var u = Umweg!(g); if (u is null && Fern is not null) _ohneUmweg = (g.Auf, g.Jetzt.Date); return u; }

    /// <summary>So viel weniger Kraft könnte der Rest des Wegs höchstens kosten, wenn sie ausgeruht sind.</summary>
    private const double Ausgeruht = .7;
    private (Lagebild, int) KlarTest; private void PruefeKlar(Lagebild b, int plan) { if (!ReferenceEquals(KlarTest.Item1, b) || KlarTest.Item2 == plan) return; Console.WriteLine($"KLAR {(b.G.Abwaerts ? "ab" : "auf")} {b.Lage} {b.G.Jetzt:HH:mm} klar {b.Wahlen[KlarTest.Item2].Was} wirklich {b.Wahlen[plan].Was}: " + string.Join("; ", Enumerable.Range(0, b.Wahlen.Count).Select(w => $"{b.Wahlen[w].Was} {b.Wahlen[w].Stunden:0.0}h " + string.Join("/", Enumerable.Range(0, b.Leute.Count).Select(i => $"{b.Je[w][i].Stunden:0.00}h {E.Gefahr(b.Personen[i], b.Je[w][i], b.Personen):0.0}<{b.Grenzen[i] - E.Abstand(b.Personen[i]):0}")))) + $" E {string.Join("/", b.Leute.Select(l => l.Koerper.Energie.ToString("0")))}"); }
    private readonly List<(string Teil, Geraet Geraet)> _imEinsatz = new();
    /// <summary>Was ein Stück Weg mit einem macht, wie in <see cref="Trage"/>. Nur wer etwas benutzt, nutzt es ab.</summary>
    private void TrageFern(Berggruppe g, Mitglied m, IReadOnlyList<Mitglied> leute, Stueck s, DateOnly tag, double uhr, Geraet? helm)
    {
        _k.Bewege(m.Koerper, s, Umgebung.Aus(_welt.Wetter, _welt.Zone, (s.HoeheVon + s.HoeheBis) / 2, tag, uhr), _w, Meldungen, helm is not null, helm?.Angeschlagen ?? false); Blendet(g, m, s);
        if (NutztFern is { } nutzt)
        {
            _imEinsatz.Clear(); Fern!.ImEinsatz(m.Geher, leute, s, _imEinsatz);
            foreach (var (teil, x) in _imEinsatz) { bool ganz = x.Zustand != Geraetezustand.Kaputt && ReferenceEquals(m.Geher.Ausstattung[teil], x); nutzt.Benutze(teil, x, s.Tag, _w); if (ganz && x.Zustand == Geraetezustand.Kaputt) GehtKaputt(g, m, teil); }
        }
        if (s.Verloren is { } weg) { Melde(g, "berg.teil_verloren", new[] { m.Nummer }, new object[] { weg }); g.NeuEntscheiden = true; g.Anlass = Lagenart.Ausruestung; }
    }
    internal Abnutzung? NutztFern { get; set; }
}
