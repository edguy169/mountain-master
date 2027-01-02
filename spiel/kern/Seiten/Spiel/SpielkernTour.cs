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
        Gemeinschaft?.Schluss(); Gemeinschaft = null; if (Expedition is not null) BeendeExpedition(); BeendeMarsch(); BeendeTour(); VergissAbenteuer(); AlleinHeim.Clear(); VergissKoerper(); VergissRekorde(); Welt = null; Ansicht.Vergiss();
    }

    /// <summary>Jede einzelne Tour ist eine neue Welt (FIX-13, Fund 44): Tote, Verschollene, Einsätze, Linien und Lager der alten gibt es nicht mehr. Nur wer überlebt hat und mitkommt, kennt die anderen noch, die mitkommen.</summary>
    internal void NeueWelt(IReadOnlyCollection<int> bleiben) { if (Karrierewelt is not null) return; var alt = _beziehungen; VergissAlles(); if (alt is not null && bleiben.Count > 1) { alt.Behalte(bleiben); _beziehungen = alt; } }

    /// <summary>Die Expedition ist vorbei. Wer noch draußen liegt, kommt jetzt allein heim oder nicht, das gehört in den Bericht (P191).</summary>
    internal void SchliesseExpedition() { if (Expedition is { } x) WerNochDraussenIst(x, x.Lager[0].Rationen); }

    /// <summary>Der Weg hinauf und der hinunter. Endet die Linie in der Wand, wird auf ihr abgeseilt (P340), sonst rechnet <see cref="Abstiegssuche"/> für bekannte, eigene und gekürzte Linien dasselbe.</summary>
    internal (Weg Auf, Weg Ab) Wege(Linie linie, bool seil = true)
    {
        var auf = BisOben(linie.Weg(Gelaende!, Unterwegs.Regeln, false, Welt!.Jahr.Steht)); return (auf, InDerWand(linie.Ziel) ? auf.Abgeseilt() : Hinunter(auf, () => auf.Dazu.Length > 0 || auf.Route is not null ? EigenHinunter(auf, () => linie.Weg(Gelaende!, Unterwegs.Regeln, true, Welt!.Jahr.Steht)) : auf.Hinunter(linie.Id), seil));
    }

    /// <summary>
    /// Von welchem Land aus man einen Grenzberg angeht (P165): Wer am Everest von Norden kommt, ist in China und nicht in Nepal. Danach richten sich Hochträger und Rettung (FIX-13, Fund 103). null heißt, die Karte sagt es.
    /// </summary>
    internal string? Seitenland(string ziel, int start, int ende) => ende >= 0 && Hochtraegerregeln.LandAm(ziel) == "Nepal" && Gelaende!.Y[start] > Gelaende.Y[ende] ? "China" : null;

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

    /// <summary>Für eine andere Route ist neu gepackt: Wer im Basislager ist, hat ab jetzt diese Ausrüstung.</summary>
    internal void PackeUm(Leiten.Expedition x, IReadOnlyList<Rucksack> packs)
    {
        foreach (var r in packs) if (x.Da.FirstOrDefault(l => l.Nummer == r.Wer && l.Wo == 0) is { } l) { var hat = l.M.Geher.Ausstattung; foreach (var (teil, _) in hat.Alle.ToArray()) hat[teil] = null; foreach (var (teil, geraet) in r.Ausstattung.Alle) hat[teil] = geraet; }
    }

    private const int Flaschen_je_Kopf = 2;

    /// <summary>Die eigene Seilschaft am Ausgangspunkt, fertig zum Losgehen. Wann sie aufbricht, rechnet wie bei allen der, der am besten plant (P177).</summary>
    internal Berggruppe StelleGruppe(IReadOnlyList<Rucksack> leute, int ich, Weg auf, Weg ab, DateOnly tag, bool frei, bool neuland, bool neu, double? uhr = null, bool flaschen = false, bool funk = false, bool radio = false, Entscheiden.Zielgewicht ziel = Entscheiden.Zielgewicht.Normal, bool ohneSeil = false, Flaschenplan flaschenplan = Flaschenplan.AmGipfeltag, IReadOnlyCollection<int>? ohneFlasche = null)
    {
        // Nach einer Erkundung sind sie schon da, dann bleibt jeder, wie es ihm geht
        if (neu) BeginneTour(leute.Select(l => l.Wer), auf.Stellen[0].FeldVon, tag); // Ohne Lager trägt jeder seine Flaschen selbst und setzt sie am Gipfeltag auf (P29, P176). ANNAHME: zwei je Kopf, wie die Gipfelleute einer Expedition
        bool Mit(int n) => flaschen && ohneFlasche?.Contains(n) != true; double kg = flaschen ? Flaschen_je_Kopf * Welt!.Jahr.SauerstoffflascheKg : 0; var m = leute.Select(l => MitgliedMit(l with { Kg = l.Kg + (Mit(l.Wer) ? kg : 0) + (funk && l.Wer == ich ? Abenteuerumfeld.FunkKg(tag.Year) : 0) }, l.Wer == ich)).ToArray();
        if (flaschen) foreach (var x in m) if (!Mit(x.Nummer)) x.Flaschenplan = Flaschenplan.NurImNotfall; else { while (x.Koerper.Sauerstoff.Teile.Count > 0) x.Koerper.Sauerstoff.Ablegen(0); for (int i = 0; i < Flaschen_je_Kopf; i++) x.Koerper.Sauerstoff.Lade(); x.Flaschenplan = flaschenplan; x.FlascheAbM = Basislagerregeln.FlascheAb; }
        foreach (var x in m.Where(x => x.Spieler)) x.Ziel = ziel;
        var g = new Berggruppe { Auf = auf, Ab = ab, Beginn = tag.ToDateTime(TimeOnly.MinValue).AddHours(uhr ?? Aufbruch(m, auf, tag, ohneSeil)), Frei = frei, Neuland = neuland, Nachziehen = m.Any(x => x.Geher.Ausstattung.Hat(Teil.Nachzug)), Funk = funk, Radio = radio, Ortsfuehrer = Fuehrerpflicht(tag) }; g.Leute.AddRange(m); return g;
    }

    /// <summary>Am Berg wird der Weg geändert (P333). Bis dorthin, wo sie sind, bleibt er gleich. Was schon gegangen ist, zählt weiter.</summary>
    internal bool LenkeUm(Linie neu, string ziel, int wer)
    {
        if (Bergtour is not { } t || t.Gruppen.FirstOrDefault(g => g.Leute.Any(l => l.Nummer == wer)) is not { Abwaerts: false } gr || gr.Stand != Gruppenstand.Unterwegs) return false; var (auf, ab) = Wege(neu, gr.Lebende.Any(l => l.Geher.Ausstattung.Hat(Teil.Seil))); if (Kindheit?.Lehrtour is not null) ab = auf.Hinunter(); int hier = 0, bisher = 0, stelle = 0; for (int i = 0; i < gr.Stelle; i++) hier += gr.Auf.Stellen[i].Glieder.Length;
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
