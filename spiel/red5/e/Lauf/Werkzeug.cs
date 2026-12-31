using System.Reflection;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests;

namespace Red5E;

/// <summary>Kleine Helfer: innere Teile des Kerns aufrufen, ohne am Spiel etwas zu aendern.</summary>
public static class W
{
    public static T Ruf<T>(object o, string name, params object[] a) => (T)o.GetType().GetMethods((BindingFlags)(-1)).First(m => m.Name == name && m.GetParameters().Length == a.Length).Invoke(o, a)!;
    public static void Ruf(object o, string name, params object[] a) => o.GetType().GetMethods((BindingFlags)(-1)).First(m => m.Name == name && m.GetParameters().Length == a.Length).Invoke(o, a);

    public static Spielkern Neu(string karte, int jahr, long saat)
    {
        var k = new Spielkern(Ort.Wurzel(), saat); k.Starte();
        if (!k.Betrete(karte).Ok) throw new Exception("Karte " + karte);
        k.BaueWelt(jahr, saat); return k;
    }

    public static Kletterer[] Leute(Spielkern haupt, Schwerpunkt wer, int stufe, int n, int jahr, Zufall w, int nr)
    {
        var l = new Kletterer[n]; var kartei = new Kartei();
        for (int i = 0; i < n; i++) { l[i] = NeuerKletterer.AusVorlage(haupt.Anlage, kartei, w, new Vorlage(wer, (Vorlagenstufe)stufe), jahr, wieAndere: true).Fertig(kartei, w); l[i].Nummer = 1_000_000 + nr % 100000 * 10 + i; }
        return l;
    }

    /// <summary>Der erste schoene Tag ab dem Datum.</summary>
    public static DateOnly Schoen(Spielkern k, Route r, DateOnly tag)
    {
        double hoch = r.Felder.Max(f => k.Gelaende!.Z[f]);
        for (int i = 0; i < 90 && !Wetter.GuterTag(k.Welt!.Wetter.Tag(k.Welt.Zone, hoch, tag)); i++) tag = tag.AddDays(1);
        return tag;
    }

    /// <summary>Eine Tour wie die der anderen Teams: gepackt nach Packliste, hinunter wie im Spiel. Der erste ist auf Wunsch der Spieler.</summary>
    public static Bergtour Beginne(Spielkern k, IReadOnlyList<Kletterer> leute, Route r, DateOnly tag, Zufall w, bool spieler = false, bool frei = false, bool kennt = false, Zielgewicht ziel = Zielgewicht.Gross)
    {
        Ruf(k, "Frisch"); Ruf(k, "SetzeWuerfel", w); foreach (var x in leute) Ruf(k.Kartei, "Leihe", x);
        foreach (var x in leute) { k.Koerperregeln.BeginneTour(k.Koerper(x.Nummer), w, tag, k.Gelaende!.Z[r.Felder[0]]); }
        var (auf, ab) = Ruf<ValueTuple<Weg, Weg>>(k, "Wege", r);
        var nr = leute.Select(x => x.Nummer).ToArray();
        var g = Ruf<Berggruppe>(k, "Gruppe", (IReadOnlyList<int>)nr, auf, ab, tag, ziel, frei, kennt, (DateTime?)null);
        if (spieler) { var m = g.Leute[0]; g.Leute[0] = new Mitglied(m.Geher, m.Wesen) { Karte = m.Karte, Blick = m.Blick, Gemuet = m.Gemuet, Spieler = true, Ziel = m.Ziel, Rationen = m.Rationen, Vertraut = m.Vertraut, Mag = m.Mag }; }
        int gipfel = k.Gelaende!.OrteAmFeld(auf.Stellen[^1].FeldBis).FirstOrDefault(o => k.Gelaende.Orte[o].Art == "gipfel", -1);
        var t = k.NeueTour(new Tourverlauf { Gegend = k.Gelaende.Ordner, Beginn = tag, BeginnUhr = g.Beginn.TimeOfDay.TotalHours, Ausgangspunkt = auf.Stellen[0].FeldVon, FreiGeplant = frei, Zielgipfel = gipfel < 0 ? null : gipfel, Ziellinie = r.Id });
        t.Spielweise = spieler ? Spielweise.Selbst : Spielweise.Ueberspringen; t.Beginne(g); return t;
    }
}
