using MountainMaster.Kern.AndereTeams;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

// Was das Thema Zeit vom Rechenkern am Berg braucht (WM0.2, WM0.4)
public sealed partial class Spielkern
{
    /// <summary>
    /// Der Spieler ist am Berg seiner Karriere angekommen. Danach stehen Karte, Welt und die anderen Teams bereit, und er kann seine Tour oder Expedition beginnen. Nein, wenn die Karte hier fehlt, dann <see cref="KarriereBergFern"/>.
    /// </summary>
    public bool KarriereBetrittBerg() { bool ja = false; if (Karrierewelt is { } k) k.Verteiler.Schritt(() => ja = k.Zeit.BetrittBerg()); return ja; }

    /// <summary>Die Karte fehlt auf diesem Rechner (P329): Die Fahrt des Spielers läuft wie bei allen anderen, bis er wieder vom Berg herunter ist oder etwas passiert, wobei das Spiel anhält.</summary>
    public void KarriereBergFern()
    {
        if (Karrierewelt is not { SpielerAmBerg: { } f } k) return; k.Verteiler.Schritt(() => { if (!k.Expeditionen.RechneFirma(f)) k.Fern.Rechne(f); k.Zeit.RechneWartende(); }); for (int i = 0; i < 400 && k.SpielerAmBerg is not null; i++) k.FolgeDemBerg(k.Heute.AddDays(1));
    }

    /// <summary>
    /// Was dieser Kletterer in der Karriere wirklich besitzt, mit seinem Zustand, für den Rucksack vor der Tour (Anfrage 36). null, wenn keine Karriere läuft oder er nicht am Berg des Spielers ist. Dann gilt die übliche Grundausstattung.
    /// Nach der Tour trägt das Thema Zeit von selbst ein, was davon angeschlagen, kaputt oder verloren ist.
    /// </summary>
    public Bewegung.Ausstattung? AusstattungAusDerWelt(int wer) => Karrierewelt is { SpielerAmBerg: { } f } k && f.Leute.Contains(wer) && k.Bestand.Lebt(wer) ? k.Geld.FuerDenBerg(wer, f.Leute) : null;

    /// <summary>An welchem Tag jemand auf der Karte des Spielers gestorben ist, null, wenn das niemand aufgeschrieben hat (WM-FUNDE, S F17).</summary>
    internal DateOnly? TodestagAmBerg(int wer) => Expedition?.Leute.FirstOrDefault(l => l.Nummer == wer)?.Tod?.Tag ?? Bergtour?.Verlauf.Vorfaelle.LastOrDefault(v => v.Kletterer == wer && v.Art == Leiten.Vorfallart.Tot)?.Tag ?? Werte.Todestag(wer);

    /// <summary>Was die Leute auf der Expedition des Spielers lernen (FIX-9). Es bleibt auf dem Rückmarsch da und geht erst zuhause an die Welt. Außerhalb der Karriere zählt niemand mit.</summary>
    internal Karriere.Fern.Expeditionslernen? Lernbuch { get; private set; }

    /// <summary>Setzt eine Karte ein, die schon geladen ist.</summary>
    public void Uebernimm(Massiv m, Gelaende g) { if (ReferenceEquals(Gelaende, g)) return; Verlasse(); (Massiv, Gelaende) = (m, g); }

    /// <summary>Alles weg, was zur letzten Tour gehört, auch die Karte. Zuhause braucht sie niemand, und im Spielstand hätte sie nichts verloren.</summary>
    internal void VerlasseBerg() { if (Bergtour is { Fertig: false } || Expedition is { Stand: Leiten.Expeditionsstand.Laeuft } || Abenteuer is not null) return; Lernbuch = null; RaeumeTourAb(); Verlasse(); }

    /// <summary>Stellt ein Team, das schon unterwegs ist, zu den anderen am Berg.</summary>
    internal Team StelleDazu(Bergtour tour, string ziel, string route, Zielart will, double tage) { var x = Gemeinschaft!; Beziehungen.Verbinde(tour.Gruppen.SelectMany(g => g.Leute).ToArray()); return x.Nimm(new Team { Nr = x.NaechsteNr, Art = Teamart.Eigen, Tour = tour, Ziel = ziel, Route = route, Will = will, TageUebrig = tage }); }

    /// <summary>Eine Tour, die auf dieser Karte schon fertig ist, deren Folgen die Welt aber erst morgen erfährt.</summary>
    internal Bergtour LadeNahe(System.Text.Json.Nodes.JsonObject t) { var x = Entscheiden.Bergtour.Laden(t, Vorausschau, Entscheidung, Gemuetsregeln, Leiterregeln, Wuerfel, (nr, a) => Geher(nr, a), Eigenschaften); (x.InDerWand, x.Eintragen, x.Nutzt, x.NutztNachts, x.Rettung, x.SteinVon) = (InDerWand, TrageLinieEin, NutzeAb, NutzeNachts, Teamdienst(), SteinVon); return x; }

    /// <summary>Solange der Spieler noch nicht unterwegs ist, läuft die Uhr der anderen mit dem Kalender. Danach treibt seine Tour sie an.</summary>
    /// <summary>Eine fremde Expedition auf der Karte ist zu Ende: Ihre Hochträger gibt es danach nicht mehr (P164).</summary>
    internal void RaeumeExpedition(Leiten.Expedition x) { Entlasse(x); x.Leute.RemoveAll(l => Kartei.Finde(l.Nummer) is null); /* ihre Zelte stehen noch bei den anderen, und im Spielstand darf niemand stehen, den es nicht mehr gibt */ }
    /// <summary>Stellt eine fremde Expedition wieder zu den anderen, wenn die Seite die Gemeinschaft neu begonnen hat.</summary>
    internal AndereTeams.Team StelleDazu(AndereTeams.Team t) { var x = Gemeinschaft!; return x.Nimm(new AndereTeams.Team { Nr = x.NaechsteNr, Art = t.Art, Expedition = t.Expedition, Karte = t.Karte, Linie = t.Linie, Ziel = t.Ziel, Route = t.Route, Will = t.Will, TageUebrig = t.TageUebrig }); }
    internal void AndereBis(DateOnly tag) { if (Gemeinschaft is { } x && x.Heute < tag && Bergtour is null or { Fertig: true } && Expedition is null) UntenBis(tag); }

    /// <summary>
    /// Was von selbst herunterkam, seit zuletzt jemand hingesehen hat (P115): Lawinen, Eis und Wechten nehmen Lager und Seile mit, Steine einzelne Seile. Es sind dieselben festen Würfe wie bei allen, die dort gestanden hätten.
    /// ANNAHME: Gerechnet wird je Feld, auf dem etwas hängt oder steht. Eine Lawine, die ein Lager streift, trifft das Seil daneben nur, wenn sie auch über dessen Feld geht.
    /// </summary>
    /// <param name="seileVon">Für die Seile ist bis zu diesem Tag schon nachgeholt. Ein Lager weiß selbst, bis wann.</param>
    internal (int Lager, int Seile) HoleBergNach(DateOnly von, DateOnly bis, DateOnly seileVon)
    {
        var u = Unterwegs; int lager = 0, seile = 0; var l = new List<(double Nach, Gefahren.Einschlag Was, int Wen)>(); var wem = new[] { Gefahren.Gefahrenlage.Seil }; int abNr = Wetter.TagNr(von);
        var seit = new SortedDictionary<int, int>(); foreach (var s in u.Fixseile.Stuecke) seit[s.Feld] = Math.Min(seit.GetValueOrDefault(s.Feld, int.MaxValue), Math.Max(s.Gelegt, Wetter.TagNr(seileVon))); foreach (var x in Lagerbuch.Alle) if (!x.Weg && !x.Leer) seit[x.Feld] = Math.Min(seit.GetValueOrDefault(x.Feld, int.MaxValue), x.Stand);
        foreach (var (feld, stand) in seit)
        {
            int ab = Math.Max(abNr, stand), tage = Wetter.TagNr(bis) - ab; if (tage <= 0) continue; l.Clear(); var beginn = Wetter.Weltbeginn.AddDays(ab); u.Gefahren.Einschlaege(feld, beginn, 0, tage * 24, wem, l); bool hin = false;
            foreach (var (nach, was, _) in l)
            {
                if (was == Gefahren.Einschlag.Blitz || hin) continue; bool neu = ab + (int)(nach / 24) >= Wetter.TagNr(seileVon); if (was == Gefahren.Einschlag.Stein) { if (neu && u.Fixseile.Steinschlag(feld)) seile++; continue; }
                if (neu) { int vorher = u.Fixseile.Anzahl; u.Fixseile.Loesche(new[] { feld }); seile += vorher - u.Fixseile.Anzahl; } lager += Lagerbuch.Zerstoere(new[] { feld }, beginn.AddDays((int)(nach / 24))).Count; hin = neu;
            }
        }
        u.Fixseile.Bis = Math.Max(u.Fixseile.Bis, Wetter.TagNr(bis)); Lagerbuch.HoleNach(bis); return (lager, seile);
    }
}
