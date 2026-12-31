using System.Text.Json.Nodes;
using MountainMaster.Kern;
using MountainMaster.Kern.Bewegung;

namespace MountainMaster.Tests;

/// <summary>Feste Leute und feste Lagen für die Prüfungen des Körpers (S3b).</summary>
internal static class KoerperHilfe
{
    public static Koerperregeln Regeln => KletterHilfe.Kern.Koerperregeln;
    public static readonly DateOnly Mai1963 = new(1963, 5, 22);
    public static readonly Rastplatz ImZelt = new(Platzart.Zelt), Draussen = new(Platzart.OhneSchutz);

    public static Kletterer Mensch(int koennen = 5, int? ausdauer = null, int? hoehe = null, int? ueberleben = null, int alter = 30, params string[] eigenschaften)
    {
        var k = new Kletterer { Nummer = 1, Vorname = "A", Nachname = "B", Geburtstag = new DateOnly(1963 - alter, 1, 1) };
        for (int i = 0; i < 10; i++) k[(Faehigkeit)i] = koennen;
        k[Faehigkeit.Ausdauer] = ausdauer ?? koennen; k[Faehigkeit.Hoehe] = hoehe ?? koennen; k[Faehigkeit.Ueberleben] = ueberleben ?? koennen;
        foreach (string c in eigenschaften) k.Eigenschaften.Add(KletterHilfe.Kern.Eigenschaften.Finde(c)!.Nr);
        return k;
    }

    /// <summary>Ein Körper in einer festen Lage, mit denselben Namen wie im Spielstand.</summary>
    public static Koerper Neu(Kletterer wer, params (string Name, double Wert)[] stand)
    {
        var o = new JsonObject();
        foreach (var (n, w) in stand) o[n] = w;
        return Koerper.Laden(o, wer, Regeln);
    }

    public static Koerper Neu(int koennen = 5, params (string Name, double Wert)[] stand) => Neu(Mensch(koennen), stand);

    public static Umgebung Luft(double hoehe, double gefuehlt = 0, DateOnly? tag = null, bool nass = false, double? grad = null) => new(tag ?? Mai1963, hoehe, grad ?? gefuehlt, gefuehlt, nass);

    public static Stueck Gang(double stunden, double hoehe = 3000, Stueckart art = Stueckart.Gehen) =>
        new() { Kletterer = 1, Tag = Mai1963, Uhr = 8, Stunden = stunden, FeldVon = 0, FeldBis = 1, HoeheVon = hoehe, HoeheBis = hoehe, Art = art };

    public static void Nah(double erwartet, double ist, double hoechstens, string text) => Ist.Wahr(Math.Abs(erwartet - ist) <= hoechstens, $"{text} (erwartet {erwartet:0.###}, gefunden {ist:0.###})");
}
