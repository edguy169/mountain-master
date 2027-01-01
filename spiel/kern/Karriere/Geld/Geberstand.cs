using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Geld;

internal sealed class Vertrag
{
    public int Nr, Wer, Fixum, Beitrag, Rest, Ohne, Vorgriff;
    public string Geber = "";
    /// <summary><c>Vorgriff</c> ist, was vom Beitrag des nächsten Jahres schon für Fahrten im nächsten Jahr verplant ist.</summary>
    public DateOnly Von;
    public DateOnly? Bis;
    /// <summary>In diesem Jahr war etwas dabei, das passt.</summary>
    public bool Passte;
    /// <summary>Er war in diesem Jahr länger verletzt, das entschuldigt alles.</summary>
    public bool Verletzt;
    /// <summary>Der Spieler hat noch nicht geantwortet.</summary>
    public bool Angebot;
    public double Tage;
    public JsonArray Schreibe() => new(Nr, Wer, Geber, Fixum, Beitrag, Rest, Ohne, Von.DayNumber, Bis?.DayNumber ?? 0, (Passte ? 1 : 0) + (Angebot ? 2 : 0) + (Verletzt ? 4 : 0), Tage, Vorgriff);
    public static Vertrag Lies(JsonNode n)
    {
        int Z(int i) => n[i]!.GetValue<int>();
        return new Vertrag { Nr = Z(0), Wer = Z(1), Geber = n[2]!.GetValue<string>(), Fixum = Z(3), Beitrag = Z(4), Rest = Z(5), Ohne = Z(6), Von = DateOnly.FromDayNumber(Z(7)), Bis = Z(8) == 0 ? null : DateOnly.FromDayNumber(Z(8)), Passte = (Z(9) & 1) != 0, Angebot = (Z(9) & 2) != 0, Verletzt = (Z(9) & 4) != 0, Tage = n[10]!.GetValue<double>(), Vorgriff = n.AsArray().Count > 11 ? Z(11) : 0 };
    }
}

/// <summary>Ein Vorschuss, für den noch etwas zu liefern ist (P142).</summary>
internal sealed class Medienvertrag
{
    public int Nr, Wer, Fahrt, Vorschuss, Erwartet, Privat, Zurueck, Wert = -1;
    public Medium Was;
    public Medienvertragsart Art;
    public DateOnly Frist;
    /// <summary><c>Privat</c> ist, was vom Vorschuss schon ihm gehört, <c>Wert</c> der Wert der Tour, wenn sie vorbei ist.</summary>
    /// <remarks>Mit einer Geschichte, also mehr als nur der Name.</remarks>
    public bool MitGeschichte;
    /// <summary>Um den einen Aufschub hat er schon gebeten.</summary>
    public bool Aufschub;
    public JsonArray Schreibe() => new(Nr, Wer, Fahrt, Vorschuss, Erwartet, (int)Was, Frist.DayNumber, (MitGeschichte ? 1 : 0) + (Aufschub ? 2 : 0), Privat, Wert, (int)Art, Zurueck);
    public static Medienvertrag Lies(JsonNode n) { int Z(int i) => n[i]!.GetValue<int>(); return new() { Nr = Z(0), Wer = Z(1), Fahrt = Z(2), Vorschuss = Z(3), Erwartet = Z(4), Was = (Medium)Z(5), Frist = DateOnly.FromDayNumber(Z(6)), MitGeschichte = (Z(7) & 1) != 0, Aufschub = (Z(7) & 2) != 0, Privat = Z(8), Wert = Z(9), Art = (Medienvertragsart)Z(10), Zurueck = n.AsArray().Count > 11 ? Z(11) : 0 }; }
}

/// <summary>Wer eine vergangene Tour vermarkten darf. Steht nur da, solange nicht jeder alles darf.</summary>
internal sealed record Tourrechte(int Fahrt, int Leiter, Rechtestufe Stufe, DateOnly Ende);

/// <summary>Was über den nächsten Vertrag mit einem Verlag entscheidet.</summary>
internal enum Verlagsruf : byte { Neuling, Erfolg, ZweiErfolge, Riesenerfolg, Flop }

internal sealed partial class Geldstand
{
    public Verlagsruf Verlag;
    /// <summary>Welche Schwerpunkte er schon mit Touren getroffen hat.</summary>
    public Foerderziel Gemacht;
    /// <summary>Höchster Punkt und schwerste Stelle aus seinen Touren in dieser Welt, 0 solange es keine gibt.</summary>
    public int WarHoch, WarSchwer;
    /// <summary>Wann er zuletzt eine geförderte Tour ohne guten Grund abgesagt hat (P252).</summary>
    public DateOnly? AbgesagtAm;

    public void SchreibeRuf(JsonObject o)
    {
        if (Verlag != 0) o["verlag"] = (int)Verlag;
        if (Gemacht != 0 || WarHoch != 0 || WarSchwer != 0) o["touren"] = new JsonArray((int)Gemacht, WarHoch, WarSchwer);
        if (AbgesagtAm is { } a) o["abgesagt"] = a.DayNumber;
    }
    public void LiesRuf(JsonObject o)
    {
        Verlag = (Verlagsruf)(o["verlag"]?.GetValue<int>() ?? 0);
        if (o["touren"] is { } t) (Gemacht, WarHoch, WarSchwer) = ((Foerderziel)t[0]!.GetValue<int>(), t[1]!.GetValue<int>(), t[2]!.GetValue<int>());
        if (o["abgesagt"] is { } a) AbgesagtAm = DateOnly.FromDayNumber(a.GetValue<int>());
    }
}
