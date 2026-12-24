using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Tests.Leiten;

public static class TourverlaufTests
{
    /// <summary>Zwei Leute, einer bis zum Gipfel, einer stirbt vorher.</summary>
    public static Tourverlauf Beispiel()
    {
        var tag = new DateOnly(1966, 7, 20);
        var t = new Tourverlauf { Gegend = "massiv_06_eiger", Beginn = tag, BeginnUhr = 3, Ausgangspunkt = 10, Zielgipfel = 4, Ziellinie = "ROUTE_X" };
        t.Teilnehmer.Add(new Tourteilnehmer(1, Tourrolle.Leiter)); t.Teilnehmer.Add(new Tourteilnehmer(2, Tourrolle.Teilnehmer));
        t.Stuecke.Add(new Tourstueck { Leute = new[] { 1, 2 }, Tag = tag, Uhr = 3, Stunden = 2, Felder = new[] { 10, 11, 12 }, Art = Fortbewegung.Frei, Seil = Seilart.Gesichert, Wert = 5, Linie = "ROUTE_X", Haken = 1.5, HoechsterPunkt = 2500 });
        t.Vorfaelle.Add(new Tourvorfall(2, Vorfallart.Tot, 12, tag, 5, Todesursache.Steinschlag));
        t.Stuecke.Add(new Tourstueck { Leute = new[] { 1 }, Tag = tag, Uhr = 6, Stunden = 3, Felder = new[] { 12, 13 }, Art = Fortbewegung.MitHaken, Bohrhaken = 2, MitFlasche = new[] { 1 }, HoechsterPunkt = 2800 });
        t.Gipfel.Add(new Gipfelgang(4, 13, tag, 9, new[] { 1 }, 1));
        t.Rasten.Add(new Tourrast(new[] { 1 }, 10, tag, 20, tag.AddDays(1), 6, true, false));
        t.Ende = (tag, 20);
        return t;
    }

    [Pruefung]
    public static void Nachsehen_und_Laden()
    {
        var t = Beispiel();
        Ist.Gleich(2800, (int)t.HoechsterPunkt(1)!.Value, "höchster Punkt des Ersten"); Ist.Gleich(2500, (int)t.HoechsterPunkt(2)!.Value, "und des Zweiten"); Ist.Wahr(t.HoechsterPunkt(3) is null, "wer nicht dabei war, hat keinen");
        Ist.Folge(new[] { 2 }, t.Tote.ToArray(), "ein Toter"); Ist.Wahr(t.Oben(4).SequenceEqual(new[] { 1 }), "einer oben"); Ist.Gleich(1, t.Leiter!.Value, "der Leiter"); Ist.Gleich(17.0, t.Seit(t.Ende!.Value.Tag, t.Ende.Value.Uhr), "17 Stunden");
        string a = t.Speichern().ToJsonString(); var u = Tourverlauf.Laden(JsonNode.Parse(a)!.AsObject());
        Ist.Gleich(a, u.Speichern().ToJsonString(), "nach dem Laden genau gleich");
    }
}
