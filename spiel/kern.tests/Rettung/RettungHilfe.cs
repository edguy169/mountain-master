using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;
using MountainMaster.Tests.Bewegung;
using MountainMaster.Tests.Entscheiden;

namespace MountainMaster.Tests.Rettung;

/// <summary>Stellt eine Gruppe mitten in eine echte Route, so wie es die Vergleichsfälle im Auftrag RETTUNG brauchen.</summary>
internal sealed record Wand(Spielkern Kern, Bergtour Tour, Berggruppe Gruppe) : IDisposable
{
    public void Dispose() => Kern.Dispose();
    public Gelaende G => Kern.Gelaende!;
    public int Hat(string k) => Tour.Ereignisse.Count(e => e.Kennung == k) + Tour.Notmeldungen.Count(e => e.Schluessel == k);
    public string Kurz => string.Join(" | ", Tour.Gruppen.Select(g => $"{g.Stand} {(g.Jetzt - Gruppe.Beginn).TotalHours:0.0} h, {string.Concat(g.Leute.Select(m => m.Lebt ? "o" : "x"))}")) + " :: " + string.Join(" ", Tour.Ereignisse.Select(e => (T: e.Tag.DayNumber * 24 + e.Uhr, K: e.Kennung[5..])).Concat(Tour.Notmeldungen.Select(e => (T: e.Tag.DayNumber * 24 + e.Uhr, K: "*" + e.Schluessel[8..]))).OrderBy(e => e.T).TakeLast(40).Select(e => $"{e.T - (Gruppe.Beginn.Date - DateTime.MinValue).TotalHours:0.0}:{e.K}"));

    /// <param name="wo">Sucht die Stelle, vor der sie stehen.</param>
    /// <param name="uhr">Um diese Zeit stehen sie dort, am ersten schönen Tag ab dem 1. September.</param>
    public static Wand Stelle(string gegend, string route, int jahr, long saat, int leute, bool seil, Func<Gelaende, Weg, int> wo, double uhr = 10, Spielweise weise = Spielweise.Ueberspringen, int koennen = 8, Wesen wesen = Wesen.Keines, bool? bescheid = null, int monat = 9, int schoen = 3, string? hinunter = null)
    {
        var k = KletterHilfe.Neu(saat); Ist.Wahr(k.Betrete(gegend).Ok, "Gegend"); k.BaueWelt(jahr, saat); var g = k.Gelaende!; var r = g.Routen.First(x => x.Name == route || x.Id == route); var auf = Weg.Auf(g, r, k.Unterwegs.Regeln, false, k.Welt!.Jahr.Steht);
        var tag = new DateOnly(jahr, monat, 1).AddDays((int)(saat % 20)); while (!Enumerable.Range(0, schoen).All(i => Wetter.GuterTag(k.Welt.Wetter.Tag(k.Welt.Zone, g.Z[auf.Stellen[^1].FeldBis], tag.AddDays(i))))) tag = tag.AddDays(1);
        var t = k.NeueTour(new Tourverlauf { Gegend = gegend, Beginn = tag, BeginnUhr = 5, Ausgangspunkt = auf.Stellen[0].FeldVon, FreiGeplant = !seil, Geplant = seil ? Expeditionsart.Allein : Expeditionsart.AlleinOhneSeil }); t.Spielweise = weise;
        var gr = new Berggruppe { Auf = auf, Ab = hinunter is null ? Weg.Auf(g, r, k.Unterwegs.Regeln, true, k.Welt.Jahr.Steht) : Ab(g, k, hinunter, auf), Beginn = tag.ToDateTime(TimeOnly.MinValue).AddHours(5), Frei = !seil, Bescheid = bescheid };
        for (int i = 0; i < leute; i++)
        {
            var p = k.NeuerKletterer(new Vorlage(Schwerpunkt.FelsBigWall, (Vorlagenstufe)koennen), jahr).Fertig(k.Kartei, k.Wuerfel); p.Eigenschaften.Clear(); var teile = seil ? new[] { Teil.Seil, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack" } : new[] { Teil.Helm };
            var m = k.Mitglied(p.Nummer, Ausstattung.Neueste(k.Welt.Jahr, teile), seil ? 8 : 0); gr.Leute.Add(new Mitglied(m.Geher, wesen) { Karte = m.Karte, Blick = m.Blick, Ziel = Zielgewicht.Normal, Rationen = seil ? 4 : .5, Spieler = i == 0 && weise != Spielweise.Ueberspringen, Steht = _ => Naehe.Team });
        }
        t.Beginne(gr); int s = wo(g, auf); Setze(gr, "Stelle", s); Setze(gr, "Jetzt", tag.ToDateTime(TimeOnly.MinValue).AddHours(uhr)); Setze(gr, "LosUm", (DateTime?)gr.Beginn); Setze(gr, "NeuEntscheiden", true); t.Ereignisse.Clear(); return new(k, t, gr);
    }

    private static Weg Ab(Gelaende g, Spielkern k, string name, Weg auf) { var f = g.Routen.First(x => x.Name == name).Felder; if (g.Z[f[^1]] > g.Z[f[0]]) f = f.Reverse().ToArray(); return Weg.Ueber(g, f, k.Unterwegs.Regeln, k.Welt!.Jahr.Steht, name); }

    /// <summary>Stellt etwas ein, das sonst nur die Tour selbst ändert.</summary>
    public static void Setze(object o, string name, object? wert) { const System.Reflection.BindingFlags B = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic; if (o.GetType().GetProperty(name, B) is { } p) p.SetValue(o, wert); else o.GetType().GetField(name, B)!.SetValue(o, wert); }

    /// <summary>Lässt laufen und beantwortet jede Frage. Gibt zurück, ob die Tour zu Ende ging.</summary>
    public bool Laufe(Func<Notfallfrage, int>? not = null, Func<Spielerfrage, int>? frage = null, int hoechstens = 6000, Func<bool>? bis = null)
    {
        for (int n = 0; n < hoechstens && !Tour.Fertig; n++)
        {
            if (bis?.Invoke() == true) return false; Tour.Schritt(); if (Tour.Frage is { } f) Tour.Antworte(frage?.Invoke(f) ?? f.Rat.Nr); if (Tour.Notfrage is { } q) Tour.AntworteNotfall(not?.Invoke(q) ?? q.Rat);
        }
        return Tour.Fertig;
    }
}
