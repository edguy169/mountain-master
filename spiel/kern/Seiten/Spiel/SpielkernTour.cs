using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Seiten;
using Linie = MountainMaster.Kern.Linien.Linie;

namespace MountainMaster.Kern;

/// <summary>Was die Seiten brauchen, um aus der Auswahl eine Tour zu bauen (S6.4). Gerechnet wird mit denselben Bausteinen, mit denen auch die anderen Teams losgehen.</summary>
public sealed partial class Spielkern
{
    /// <summary>Alles weg, was zur letzten Tour gehört. Die Gegend bleibt geladen, die Welt entsteht für die nächste Tour neu.</summary>
    internal void RaeumeTourAb()
    {
        Gemeinschaft?.Schluss(); Gemeinschaft = null; if (Expedition is not null) BeendeExpedition(); BeendeMarsch(); BeendeTour(); VergissAbenteuer(); AlleinHeim.Clear(); VergissKoerper(); Welt = null; Ansicht.Vergiss();
    }

    /// <summary>Die Expedition ist vorbei. Wer noch draußen liegt, kommt jetzt allein heim oder nicht, das gehört in den Bericht (P191).</summary>
    internal void SchliesseExpedition() { if (Expedition is { } x) WerNochDraussenIst(x, x.Lager[0].Rationen); }

    /// <summary>Der Weg hinauf und der hinunter. Endet die Linie in der Wand, wird abgeseilt (P340), sonst geht es auf dem leichtesten Weg hinunter, notfalls auf dem eigenen.</summary>
    internal (Weg Auf, Weg Ab) Wege(Linie linie, string ziel, int wer)
    {
        var auf = linie.Weg(Gelaende!, Unterwegs.Regeln, false, Welt!.Jahr.Steht); if (InDerWand(linie.Ziel)) return (auf, auf.Abgeseilt()); var ab = linie.Route is { } r ? Abstieg(r) : Hinueber(linie, ziel, wer); return (auf, AussenHerum(auf, ab, ziel, wer));
    }
    /// <summary>
    /// Der Rückweg endet immer am Ausgangspunkt (SPIELTEST-2, Punkt 24 und 31). Zur Wahl stehen der bisherige Abstieg und jeder leichteste Weg, zu dem man vom Ausstieg zu Fuß hinüberkommt, jeweils mit dem Fußweg zurück.
    /// Genommen wird, was nach seiner Meinung schneller geht: außen herum gehen oder durch die Wand abseilen. Gibt es zu Fuß keinen Weg, bleibt es beim bisherigen.
    /// </summary>
    private Weg AussenHerum(Weg auf, Weg ab, string ziel, int wer)
    {
        var g = Gelaende!; 
        static int[] Felder(Weg w) => w.Stellen.SelectMany(s => s.Glieder).Select(x => x.Feld).Prepend(w.Stellen[0].FeldVon).Aggregate(new List<int>(), (l, f) => { if (l.Count == 0 || l[^1] != f) l.Add(f); return l; }).ToArray();
        var hin = Felder(auf); int start = hin[0], oben = hin[^1];
        bool Steil(int f) => Math.Max(g.Fels[f], g.Eis[f]) >= 3;
        // Gehen nach den Gehzeiten des Bergs, steil hinunter wird abgeseilt. Ohne Last und Pausen, es geht nur um den Vergleich.
        double Zeit(int[] w) { double t = 0, seil = 0; for (int i = 1; i < w.Length; i++) { if (Steil(w[i]) && g.Z[w[i]] < g.Z[w[i - 1]]) { seil += g.Z[w[i - 1]] - g.Z[w[i]]; continue; } for (int n = g.Berg.NachbarVon[w[i - 1]]; n < g.Berg.NachbarVon[w[i - 1] + 1]; n++) if (g.Berg.Nachbar[n] == w[i]) t += g.Berg.Stunden[n]; } return t + Linienplaner.AbseilStunden(seil); }
        int[]? Heim(int[] w) => w[^1] == start ? w : Bewegung.Fussweg.Suche(g, w[^1], start) is { } z ? w.Concat(z.Skip(1)).ToArray() : null;
        var bisher = Felder(ab); if (Heim(bisher) is not { } beste) beste = bisher; double zeit = beste[^1] == start ? Zeit(beste) : double.PositiveInfinity;
        foreach (var r in g.RoutenAmZiel(ziel).Select(n => g.Routen[n]).Where(r => r.LeichtesterWeg && r.Felder.Length > 1))
        {
            if (Bewegung.Fussweg.Suche(g, oben, r.Felder[^1]) is not { } weg) continue;
            int treffer = Array.FindIndex(weg, f => Array.IndexOf(r.Felder, f) >= 0); var herum = weg[..(treffer + 1)].Concat(r.Felder[..Array.IndexOf(r.Felder, weg[treffer])].Reverse()).ToArray();
            if (Heim(herum) is { Length: > 1 } ganz && Zeit(ganz) is var t && t < zeit) (beste, zeit) = (ganz, t);
        }
        return beste.SequenceEqual(bisher) || beste.Length < 2 ? ab : Weg.Ueber(g, beste, Unterwegs.Regeln, Welt!.Jahr.Steht, "abstieg");
    }

    /// <summary>Eine eigene Linie hört selten genau dort auf, wo der Abstieg anfängt. Gesucht wird, was die Figur auf ihrer Karte dorthin findet.</summary>
    private Weg Hinueber(Linie linie, string ziel, int wer)
    {
        var g = Gelaende!; var k = Kartei[wer]; var bild = Linienplaner.Bild.Lies(Welt!.Karte(wer), Plankopf.Von(k, Eigenschaften, Koerperregeln, new DateOnly(Welt.Jahr.Jahr, 7, 1))); bild.SucheAlles(new[] { linie.Ziel }, new Bergbild.Suchart { Darf = f => bild.Drueber(f) <= 0 }); int[]? bester = null;
        foreach (var r in g.RoutenAmZiel(ziel).Select(n => g.Routen[n]).Where(r => r.LeichtesterWeg && r.Felder.Length > 1))
        {
            // Dort, wo er auf den Abstieg trifft, geht er auf ihm weiter
            for (int i = r.Felder.Length - 1; i > 0; i--) if (r.Felder[i] == linie.Ziel || bild.Erreicht(r.Felder[i])) { var w = r.Felder[i] == linie.Ziel ? new[] { linie.Ziel } : bild.WegZu(r.Felder[i])!; var ganz = w.Concat(r.Felder[..i].Reverse()).ToArray(); if (bester is null || ganz.Length < bester.Length) bester = ganz; break; }
        }
        return bester is null || bester.Length < 2 ? linie.Weg(g, Unterwegs.Regeln, true, Welt.Jahr.Steht) : Weg.Ueber(g, bester, Unterwegs.Regeln, Welt.Jahr.Steht, "abstieg");
    }

    /// <summary>
    /// Der Spieler hat den Weg hinunter selbst gewählt (Punkt 8): vom Ausstieg zu Fuß zum oberen Ende der Route und sie hinunter. Endet sie auf der anderen Seite, endet die Tour dort.
    /// Gibt es zu Fuß keinen Weg hinüber, bleibt es beim Vorschlag.
    /// </summary>
    internal Weg GewaehlterAbstieg(Weg auf, Weg ab, string route)
    {
        var g = Gelaende!; if (g.Route(route) is not { Felder.Length: > 1 } r) return ab; int oben = auf.Stellen[^1].Glieder[^1].Feld;
        var hin = oben == r.Felder[^1] ? new[] { oben } : Bewegung.Fussweg.Suche(g, oben, r.Felder[^1]); if (hin is null) return ab;
        int treffer = Array.FindIndex(hin, f => Array.IndexOf(r.Felder, f) >= 0); var felder = hin[..(treffer + 1)].Concat(r.Felder[..Array.IndexOf(r.Felder, hin[treffer])].Reverse()).ToArray();
        return felder.Length < 2 ? ab : Weg.Ueber(g, felder, Unterwegs.Regeln, Welt!.Jahr.Steht, "abstieg");
    }

    /// <summary>Was jemand trägt, wenn er losgeht.</summary>
    internal sealed record Rucksack(int Wer, Ausstattung Ausstattung, double Kg, double Rationen);

    /// <summary>Ein Mitglied mit seinen Sachen. Der Spieler wird am Berg gefragt, alle anderen entscheiden selbst.</summary>
    internal Mitglied MitgliedMit(Rucksack r, bool spieler)
    {
        var m = Mitglied(r.Wer, r.Ausstattung, r.Kg); if (spieler) m = new Mitglied(m.Geher, m.Wesen) { Karte = m.Karte, Blick = m.Blick, Gemuet = m.Gemuet, Spieler = true, Vertraut = m.Vertraut, Mag = m.Mag, Steht = m.Steht }; m.Ziel = Karrierewelt is { SpielerAmBerg: { } f } kw && f.Leute.Contains(r.Wer) && Karriere.Zeit.Zielwert.Von(kw, r.Wer, f.Ziel, f.Route) == Zielgewicht.Traum ? Zielgewicht.Traum : Zielgewicht.Gross; m.Rationen = r.Rationen; return m;
    }

    private const int Flaschen_je_Kopf = 2;

    /// <summary>Die eigene Seilschaft am Ausgangspunkt, fertig zum Losgehen. Wann sie aufbricht, rechnet wie bei allen der, der am besten plant (P177).</summary>
    internal Berggruppe StelleGruppe(IReadOnlyList<Rucksack> leute, int ich, Weg auf, Weg ab, DateOnly tag, bool frei, bool neuland, bool neu, double? uhr = null, bool flaschen = false, bool funk = false, bool radio = false, Entscheiden.Zielgewicht ziel = Entscheiden.Zielgewicht.Normal)
    {
        // Nach einer Erkundung sind sie schon da, dann bleibt jeder, wie es ihm geht
        if (neu) BeginneTour(leute.Select(l => l.Wer), auf.Stellen[0].FeldVon, tag); // Ohne Lager trägt jeder seine Flaschen selbst und setzt sie am Gipfeltag auf (P29, P176). ANNAHME: zwei je Kopf, wie die Gipfelleute einer Expedition
        double kg = flaschen ? Flaschen_je_Kopf * Welt!.Jahr.SauerstoffflascheKg : 0; var m = leute.Select(l => MitgliedMit(l with { Kg = l.Kg + kg + (funk && l.Wer == ich ? Abenteuerumfeld.FunkKg(tag.Year) : 0) }, l.Wer == ich)).ToArray();
        if (flaschen) foreach (var x in m) { while (x.Koerper.Sauerstoff.Teile.Count > 0) x.Koerper.Sauerstoff.Ablegen(0); for (int i = 0; i < Flaschen_je_Kopf; i++) x.Koerper.Sauerstoff.Lade(); x.Flaschenplan = Flaschenplan.AmGipfeltag; }
        foreach (var x in m.Where(x => x.Spieler)) x.Ziel = ziel;
        var g = new Berggruppe { Auf = auf, Ab = ab, Beginn = tag.ToDateTime(TimeOnly.MinValue).AddHours(uhr ?? Aufbruch(m, auf, tag)), Frei = frei, Neuland = neuland, Nachziehen = m.Any(x => x.Geher.Ausstattung.Hat(Teil.Nachzug)), Funk = funk, Radio = radio }; g.Leute.AddRange(m); return g;
    }

    /// <summary>Am Berg wird der Weg geändert (P333). Bis dorthin, wo sie sind, bleibt er gleich. Was schon gegangen ist, zählt weiter.</summary>
    internal bool LenkeUm(Linie neu, string ziel, int wer)
    {
        if (Bergtour is not { } t || t.Gruppen.FirstOrDefault(g => g.Leute.Any(l => l.Nummer == wer)) is not { Abwaerts: false } gr || gr.Stand != Gruppenstand.Unterwegs) return false; var (auf, ab) = Wege(neu, ziel, wer); if (Kindheit?.Lehrtour is not null) ab = auf.Hinunter(); int hier = 0, bisher = 0, stelle = 0; for (int i = 0; i < gr.Stelle; i++) hier += gr.Auf.Stellen[i].Glieder.Length;
        // Der neue Weg ist manchmal anders in Stellen geteilt. Dann fangen sie an der letzten davor wieder an, das sind höchstens 100 m
        for (int i = 0; i < auf.Stellen.Count && bisher <= hier; i++) { stelle = i; bisher += auf.Stellen[i].Glieder.Length; }
        t.PlaneUm(gr, auf, ab, stelle); Szenen?.Umgeplant(); return true;
    }

    /// <summary>
    /// Die eigenen Leute warten unten, dort begegnet man niemandem. Teams mit Namen, Firmen und Expeditionen gehen in dieser Zeit weiter, grob gerechnet wie alles, was weit weg ist (P93).
    /// ANNAHME: Von den Freizeitgruppen dieser Tage bleiben nur die Spuren, genauso wie von denen vor der Tour (P115). Am letzten Morgen sind wieder neue unterwegs.
    /// </summary>
    /// <param name="gruppen">Falsch, solange noch mehr Tage folgen. Wer nur einen Tag da ist, den der Spieler überspringt, muss gar nicht erst aufgestellt werden.</param>
    internal void UntenBis(DateOnly tag, bool gruppen = true)
    {
        if (Gemeinschaft is not { } x || x.Heute >= tag) return; bool hobby = _hobby; int tage = tag.DayNumber - x.Heute.DayNumber; _hobby = false; x.RaeumeAuf(alleHobbys: true); x.WeitWeg = _ => true;
        try { var bis = tag.ToDateTime(TimeOnly.MinValue); for (int i = 0; i < 200_000 && SchrittAmBerg(bis); i++) { } if (x.Heute < tag) NeuerTagAmBerg(tag); } finally { _hobby = hobby; x.WeitWeg = null; }
        if (hobby) { Andrang.LegeSpuren(tag, tage); if (gruppen) HobbysKommen(tag); }
    }
}
