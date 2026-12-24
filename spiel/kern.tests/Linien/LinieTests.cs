using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Bewegung;
using MountainMaster.Tests.Welt;
using Linie = MountainMaster.Kern.Linien.Linie;

namespace MountainMaster.Tests.Linien;

/// <summary>Die Linie selbst (S4.3): Kette, Stücke, Weg zum Klettern, Spielstand.</summary>
public static class LinieTests
{
    [Pruefung]
    public static void RouteUndGezeichnetGehenGleich()
    {
        var g = Probenhilfe.Gelaende(Ort.Yosemite);
        var nose = g.Routen.First(r => r.Ziel.Contains("EL_CAPITAN") && r.Name.Contains("Nose") && r.Felder.Length > 40);
        var a = Linie.Aus(nose);
        var b = Linie.Neu(g, "linie|1", Linienart.Gezeichnet, nose.Felder, null, 3);
        Ist.Folge(a.Felder, b.Felder, "dieselben Felder");
        Ist.Gleich(nose.Id, a.Weg(g, BewegungHilfe.Regeln).Stellen[0].Linie, "bei einer Route zählt ihre Kennung");
        Ist.Gleich("linie|1", b.Weg(g, BewegungHilfe.Regeln).Stellen[0].Linie, "bei einer neuen Linie ihre eigene");
        var ab = b.Weg(g, BewegungHilfe.Regeln, abwaerts: true);
        Ist.Gleich(b.Ziel, ab.Stellen[0].FeldVon, "hinunter beginnt sie oben");
        Ist.Gleich(b.Start, ab.Stellen[^1].FeldBis, "und endet unten");
        int m = b.Anzahl / 2, f = b.Felder[m];
        Ist.Gleich(f, b.Ab(b.Platz(f))[0], "ab hier weiter"); Ist.Gleich(b.Start, b.Zurueck(m)[^1], "und zurück zum Einstieg");
    }

    [Pruefung]
    public static void StueckeSagenWasUnbekanntUndErgaenztIst()
    {
        var g = Probenhilfe.Gelaende(Ort.Yosemite);
        var felder = g.Routen.First(r => r.Felder.Length > 40).Felder[..10];
        var l = Linie.Neu(g, "linie|1", Linienart.Gezeichnet, felder, Enumerable.Range(0, 10).Select(i => i is 3 or 4 or 5).ToArray());
        var k = new EigeneKarte(g.Berg, "probe");
        k.Lerne(felder[..5], 1);
        Ist.Folge(new[] { new Linienstueck(0, 2, 0), new Linienstueck(3, 4, Stueckmerkmal.Ergaenzt), new Linienstueck(5, 5, Stueckmerkmal.Ergaenzt | Stueckmerkmal.Unbekannt), new Linienstueck(6, 9, Stueckmerkmal.Unbekannt) },
            l.Stuecke(k), "je Stück das Richtige");
        Ist.Gleich(.5, l.AnteilUnbekannt(k), "die Hälfte ist unbekannt");
        k.Lerne(felder, 1);
        Ist.Gleich(0, l.Unbekannte(k), "danach nichts mehr, ohne dass sich die Linie ändert");
        Ist.Gleich(3, l.Stuecke().Count, "ohne Karte zählt nur das Ergänzte");
        Ist.Wirft<ArgumentException>(() => Linie.Neu(g, "x", Linienart.Gezeichnet, new[] { felder[0], felder[5] }), "eine Kette mit Loch gibt es nicht");
    }

    [Pruefung]
    public static void SpielstandHaeltLinien()
    {
        var g = Probenhilfe.Gelaende(Ort.Yosemite);
        var r = g.Routen.First(x => x.Felder.Length > 40);
        var buch = new Linienbuch(g);
        buch.Merke(Linie.Aus(r));
        var e = Enumerable.Range(0, 20).Select(i => i is 2 or 3 or 9).ToArray();
        var l = buch.Merke(Linie.Neu(g, buch.NeueId(), Linienart.Gesucht, r.Felder[..20], e, 7));
        var neu = new Linienbuch(g);
        neu.Laden(JsonNode.Parse(buch.Speichern().ToJsonString())!.AsObject());
        Ist.Gleich(buch.Speichern().ToJsonString(), neu.Speichern().ToJsonString(), "nach dem Laden gleich");
        var n = neu.Finde(l.Id)!;
        Ist.Folge(l.Felder, n.Felder, "Felder"); Ist.Folge(l.Stuecke(), n.Stuecke(), "Stücke"); Ist.Gleich(7, n.Von, "von wem");
        Ist.Gleich("linie|2", neu.NeueId(), "keine Kennung zweimal");
        Ist.Wahr(ReferenceEquals(r, neu.Finde(r.Id)!.Route), "die Route bleibt die Route");
        neu.Vergiss(l.Id);
        Ist.Gleich(1, neu.Alle.Count, "vergessen");
    }
}
