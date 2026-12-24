using MountainMaster.Kern;
using MountainMaster.Kern.AndereTeams;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Tests.AndereTeams;

/// <summary>Ein Kern mit einer Gegend, in der mehrere Teams unterwegs sind.</summary>
internal static class TeamHilfe
{
    public const string Westflanke = "ROUTE_EIGER_WEST_FLANK", Nordwand = "ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE", Mittellegi = "ROUTE_EIGER_MITTELLEGI_RIDGE_EIGER_TRAVERSE";

    public static Spielkern Kern(int jahr = 1966, long saat = 9, string gegend = Ort.Eiger) { var k = KletterHilfe.Neu(saat); Ist.Wahr(k.Betrete(gegend).Ok, "Gegend"); k.BaueWelt(jahr, saat); return k; }
    public static DateOnly GuterTag(Spielkern k, DateOnly tag, double hoehe = 3900) { while (!Wetter.GuterTag(k.Welt!.Wetter.Tag(k.Welt.Zone, hoehe, tag))) tag = tag.AddDays(1); return tag; }

    /// <summary>Leute nach der Vorlage, wahlweise mit diesen Eigenschaften und sonst keinen.</summary>
    public static int[] Leute(Spielkern k, int zahl, int stufe, params string[] charakter) => Enumerable.Range(0, zahl).Select(_ =>
    {
        var p = k.NeuerKletterer(new Vorlage(Schwerpunkt.EisMixed, (Vorlagenstufe)stufe), k.Welt!.Jahr.Jahr).Fertig(k.Kartei, k.Wuerfel); if (charakter.Length > 0) { p.Eigenschaften.Clear(); foreach (string c in charakter) if (c.Length > 0) p.Eigenschaften.Add(k.Eigenschaften.Finde(c)!.Nr); } return p.Nummer;
    }).ToArray();
    public static readonly string[] Neutral = { "" };
    public static DateTime Um(DateOnly tag, double uhr) => tag.ToDateTime(TimeOnly.MinValue).AddHours(uhr);

    /// <summary>Die Tour des Spielers, so wie sie das Spiel beginnt.</summary>
    public static Bergtour Spieler(Spielkern k, string route, DateOnly tag, double uhr, int stufe = 7, Spielweise weise = Spielweise.Ueberspringen, params string[] charakter)
    {
        var g = k.Gelaende!; var r = g.Route(route)!; var t = k.NeueTour(new Tourverlauf { Gegend = g.Ordner, Beginn = tag, BeginnUhr = uhr, Ausgangspunkt = r.Felder[0], Ziellinie = route }); t.Spielweise = weise;
        var gr = new Berggruppe { Auf = Weg.Auf(g, r, k.Unterwegs.Regeln, false, k.Welt!.Jahr.Steht), Ab = Weg.Auf(g, g.Route(Westflanke) ?? r, k.Unterwegs.Regeln, true, k.Welt.Jahr.Steht), Beginn = Um(tag, uhr) };
        foreach (int nr in Leute(k, 2, stufe, charakter)) { var m = k.Mitglied(nr, Ausstattung.Neueste(k.Welt.Jahr, Teil.Seil, Teil.Steigeisen, Teil.Pickel, Teil.Eisgeraete, Teil.Helm, Teil.Felssicherung, "biwaksack", "schlafsack"), 7.5); gr.Leute.Add(new Mitglied(m.Geher, m.Wesen) { Karte = m.Karte, Blick = m.Blick, Spieler = gr.Leute.Count == 0, Ziel = Zielgewicht.Gross, Rationen = 4 }); }
        t.Beginne(gr); return t;
    }
    public static void Bis(Spielkern k, DateTime ende, Func<bool>? halt = null, int hoechstens = 200000) { while (hoechstens-- > 0 && !(halt?.Invoke() ?? false) && k.SchrittAmBerg(ende)) { } }
}
