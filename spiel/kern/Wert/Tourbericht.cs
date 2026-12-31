using System.Globalization;
using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.Wert;

/// <summary>Eine Zeile für den Bericht am Ende der Tour (P325).</summary>
/// <param name="Art">Stil, geklettert, stufe, neu, ansehen oder ruhm, damit die Oberfläche sie einordnen kann.</param>
public sealed record Berichtszeile(string Art, TextRef Name, TextRef Wert);

/// <summary>Macht aus dem Wert der Tour die Zeilen für den Bericht: Art der Expedition, frei oder mit Haken, Stufe, was neu ist, Ansehen und Ruhm.</summary>
public static class Tourbericht
{
    private static readonly string[] Stile = { "wert.stil_belagerung", "wert.stil_unterstuetzt", "wert.stil_selbststaendig", "wert.stil_alpin", "wert.stil_allein", "wert.stil_ohne_seil" };

    public static IReadOnlyList<Berichtszeile> Zeilen(Personenwert p, Wertregeln regeln, bool wand = false)
    {
        var z = new List<Berichtszeile>();
        void Neu(string text, params (string, object)[] w) => z.Add(new("neu", TextRef.Von("wert.neues"), TextRef.Von(text, w)));
        static string Zahl(double x) => Math.Round(x, MidpointRounding.AwayFromZero).ToString("0", CultureInfo.InvariantCulture);
        if (p.Leistungen.Count > 0)
        {
            var l = p.Leistungen[0];
            z.Add(new("stil", TextRef.Von("wert.stil"), TextRef.Von(wand && l.Rang == 4 ? "wert.stil_zug" : Stile[l.Rang - 1])));
            z.Add(new("geklettert", TextRef.Von("wert.geklettert"), TextRef.Von(l.Gipfel.All(g => g.Frei) ? "wert.frei" : "wert.mit_haken")));
            z.Add(new("stufe", TextRef.Von("wert.stufe"), TextRef.Von("wert.zahl", ("zahl", l.Stufe))));
            foreach (var x in p.Leistungen)
            {
                foreach (var g in x.Gipfel)
                    foreach (var r in g.Rekorde.Where(r => r.Zaehlt))
                        if (Text(r) is { } t) Neu(t, ("berg", g.Berg.Name));
                if (x.UeberschreitungStufe == Rekordstufe.Erster) Neu("wert.neu_ueberschreitung"); else if (x.UeberschreitungStufe is not null) z.Add(new("neu", TextRef.Von("wert.geklettert"), TextRef.Von("wert.ueberschreitung", ("zahl", x.Gipfel.Count))));
                foreach (var _ in x.Preise) Neu("wert.neu_preis");
            }
        }
        else if (p.HoechsterPunkt) Neu("wert.neu_hoechster_punkt");
        z.Add(new("ansehen", TextRef.Von("wert.ansehen"), TextRef.Von("wert.zahl", ("zahl", Zahl(p.Ansehen)))));
        z.Add(new("ruhm", TextRef.Von("wert.ruhm"), TextRef.Von("wert.zahl", ("zahl", Zahl(p.Ruhm)))));
        return z;
    }

    /// <summary>Was an einem Rekord neu ist, als Satz. Null, wenn er zwar zählt, aber keine Zeile wert ist. Das braucht auch die Planung.</summary>
    public static TextRef? Neues(Rekord r, Bergangabe berg) => r.Zaehlt && Text(r) is { } t ? TextRef.Von(t, ("berg", berg.Name)) : null;

    private static string? Text(Rekord r) => (r.Art, r.Stufe) switch
    {
        (Rekordart.Berg, Rekordstufe.Erster) => "wert.neu_berg",
        (Rekordart.Berg, _) => "wert.neu_berg_wieder",
        (Rekordart.Route, Rekordstufe.Erster) => "wert.neu_route",
        (Rekordart.Route, _) => "wert.neu_route_wieder",
        (Rekordart.WenigeOben, _) => "wert.neu_wenige",
        (Rekordart.OhneSauerstoff, Rekordstufe.Erster) => "wert.neu_ohne_sauerstoff",
        (Rekordart.Winter, Rekordstufe.Erster) => "wert.neu_winter",
        (Rekordart.WinterRoute, Rekordstufe.Erster) => "wert.neu_winter_route",
        (Rekordart.FreiRoute, Rekordstufe.Erster) => "wert.neu_frei_route",
        (Rekordart.FreiBerg, Rekordstufe.Erster) => "wert.neu_frei_berg",
        (Rekordart.RangBerg, Rekordstufe.Erster) => "wert.neu_rang_berg",
        (Rekordart.RangRoute, Rekordstufe.Erster) => "wert.neu_rang_route",
        (Rekordart.Zeit, _) => "wert.neu_zeit",
        (Rekordart.Direttissima, _) => "wert.neu_direttissima",
        (Rekordart.ErsteFrau, _) => "wert.neu_frau",
        _ => null,                                                              // eine Wiederholung im Winter oder frei zählt, ist aber keine Zeile wert
    };
}
