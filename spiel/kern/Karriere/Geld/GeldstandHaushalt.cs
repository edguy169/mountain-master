using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Geld;

/// <summary>Ein laufender Kredit (P138).</summary>
internal sealed class Kredit
{
    public int Betrag, Jahre, Rate;
    public DateOnly Seit;
    /// <summary>Dieser Teil ist durch Besitz gedeckt, seine Rate zählt beim nächsten Kredit nicht mit.</summary>
    public int BesitzTeil;
    /// <summary>So viele Raten sind bezahlt. Bei anderen zählen einfach die Monate.</summary>
    public int Bezahlt;
    /// <summary>Gehört zur eigenen Wohnung und wird mit ihr abgelöst.</summary>
    public bool Wohnung;
    public JsonArray Schreibe() => new(Betrag, Jahre, Rate, Seit.DayNumber, BesitzTeil, Bezahlt, Wohnung ? 1 : 0);
    public static Kredit Lies(JsonNode n) => new() { Betrag = Z(n, 0), Jahre = Z(n, 1), Rate = Z(n, 2), Seit = DateOnly.FromDayNumber(Z(n, 3)), BesitzTeil = Z(n, 4), Bezahlt = Z(n, 5), Wohnung = Z(n, 6) == 1 };
    private static int Z(JsonNode n, int i) => n[i]!.GetValue<int>();
}

internal sealed partial class Geldstand
{
    public Wohnung Wohnung = Wohnung.Klein;
    /// <summary>Was die eigene Wohnung gekostet hat, 0 zur Miete.</summary>
    public int Eigen;
    public Lebensart Lebensart = Lebensart.Normal;
    /// <summary>So lebt der Spieler ab dem nächsten Monat.</summary>
    public Lebensart? LebensartNeu;
    public Fahrzeug Fahrzeug;
    public List<Kredit> Kredite = new();
    /// <summary>Raten, die offen blieben, und seit wann. Bis alles nachgezahlt ist, gibt es keinen neuen Kredit.</summary>
    public int RatenOffen;
    public DateOnly? RatenSeit;
    public int UnterhaltKinder;
    public DateOnly UnterhaltBis;
    public bool Alpenverein;
    /// <summary>Der Spieler ist schon einmal gefragt worden, ob er beitritt.</summary>
    public bool VereinGefragt;
    /// <summary>In diesem Jahr hat der Alpenverein schon einmal bezahlt.</summary>
    public int AlpenvereinJahr;
    /// <summary>Für dieses Jahr hat der Spieler seinen Beitrag schon beim Eintritt bezahlt.</summary>
    public int VereinBezahlt;
    /// <summary>Fahrt, für die er versichert ist, und Tage bezahlter Rettungen.</summary>
    public List<Geldthema.Police> Versichert = new();
    public List<DateOnly> Rettungen = new();
    /// <summary>Nur beim Spieler: wann er unterwegs war, solange es für Food and Lifestyle noch zählt.</summary>
    public List<(DateOnly Von, DateOnly? Bis)> Unterwegs = new();

    partial void SchreibeHaushalt(JsonObject o)
    {
        if (Wohnung != Wohnung.Klein || Eigen != 0) o["wohnt"] = new JsonArray((int)Wohnung, Eigen);
        if (Lebensart != Lebensart.Normal) o["lebt"] = (int)Lebensart;
        if (LebensartNeu is { } ln) o["lebt_bald"] = (int)ln;
        if (VereinBezahlt != 0) o["verein_bezahlt"] = VereinBezahlt;
        if (Fahrzeug != Fahrzeug.Keins) o["faehrt"] = (int)Fahrzeug;
        if (Kredite.Count > 0) o["kredit"] = new JsonArray(Kredite.Select(k => (JsonNode?)k.Schreibe()).ToArray());
        if (RatenSeit is { } r) o["raten"] = new JsonArray(RatenOffen, r.DayNumber);
        if (UnterhaltKinder > 0) o["unterhalt"] = new JsonArray(UnterhaltKinder, UnterhaltBis.DayNumber);
        if (Alpenverein) o["verein"] = AlpenvereinJahr;
        if (VereinGefragt) o["verein_gefragt"] = true;
        if (Versichert.Count > 0) o["policen"] = new JsonArray(Versichert.Select(v => (JsonNode?)v.Schreibe()).ToArray());
        if (Rettungen.Count > 0) o["rettungen"] = new JsonArray(Rettungen.Select(v => (JsonNode?)v.DayNumber).ToArray());
        if (Unterwegs.Count > 0) o["weg"] = new JsonArray(Unterwegs.SelectMany(u => new JsonNode?[] { u.Von.DayNumber, u.Bis?.DayNumber ?? 0 }).ToArray());
    }

    partial void LiesHaushalt(JsonObject o)
    {
        if (o["wohnt"] is { } w) (Wohnung, Eigen) = ((Wohnung)w[0]!.GetValue<int>(), w[1]!.GetValue<int>());
        if (o["lebt"] is { } l) Lebensart = (Lebensart)l.GetValue<int>();
        if (o["lebt_bald"] is { } ln) LebensartNeu = (Lebensart)ln.GetValue<int>();
        VereinBezahlt = o["verein_bezahlt"]?.GetValue<int>() ?? 0;
        if (o["faehrt"] is { } f) Fahrzeug = (Fahrzeug)f.GetValue<int>();
        foreach (var k in o["kredit"]?.AsArray() ?? new JsonArray()) Kredite.Add(Kredit.Lies(k!));
        if (o["raten"] is { } r) (RatenOffen, RatenSeit) = (r[0]!.GetValue<int>(), DateOnly.FromDayNumber(r[1]!.GetValue<int>()));
        if (o["unterhalt"] is { } u) (UnterhaltKinder, UnterhaltBis) = (u[0]!.GetValue<int>(), DateOnly.FromDayNumber(u[1]!.GetValue<int>()));
        if (o["verein"] is { } v) (Alpenverein, AlpenvereinJahr) = (true, v.GetValue<int>());
        VereinGefragt = o["verein_gefragt"]?.GetValue<bool>() ?? false;
        foreach (var n in o["policen"]?.AsArray() ?? new JsonArray()) Versichert.Add(Geldthema.Police.Lies(n!));
        foreach (var n in o["versichert"]?.AsArray() ?? new JsonArray()) Versichert.Add(new Geldthema.Police(n!.GetValue<int>(), 99, true, true, 0));      // ältere Spielstände wissen nicht, was angegeben war
        foreach (var x in o["rettungen"]?.AsArray() ?? new JsonArray()) Rettungen.Add(DateOnly.FromDayNumber(x!.GetValue<int>()));
        if (o["weg"] is JsonArray a) for (int i = 0; i < a.Count; i += 2) Unterwegs.Add((DateOnly.FromDayNumber(a[i]!.GetValue<int>()), a[i + 1]!.GetValue<int>() is > 0 and var b ? DateOnly.FromDayNumber(b) : null));
    }
}
