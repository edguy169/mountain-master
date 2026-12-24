using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere;

public enum Rueckblickteil : byte { Geld, Arbeit, Training, Gesundheit, Reisen }

/// <summary>
/// Der Rückblick am Monatsende (P77). Jedes Thema legt seine Zeilen dazu. Wer mehrere Monate vorspult, bekommt einen gemeinsamen, deshalb sammelt er, bis die Seite ihn holt.
/// </summary>
public sealed class Rueckblick
{
    private readonly Karrierewelt _k;
    private readonly List<(DateOnly Tag, Rueckblickteil Teil, TextRef Text)> _zeilen = new();

    internal Rueckblick(Karrierewelt k) => _k = k;

    public IReadOnlyList<(DateOnly Tag, Rueckblickteil Teil, TextRef Text)> Zeilen => _zeilen;

    /// <summary>Eine Zeile über den Spieler. Ohne Spieler oder ohne Seite, die sie zeigt, passiert nichts.</summary>
    public void Trage(Rueckblickteil teil, TextRef text) { if (_k.SpielerLebt && _k.Seiten.FragtSpieler) _zeilen.Add((_k.Heute, teil, text)); }

    /// <summary>Die Seite hat ihn gezeigt, ab jetzt sammelt er neu.</summary>
    public void Gelesen() => _zeilen.Clear();

    internal JsonArray Speichern() => new(_zeilen.Select(z => (JsonNode?)new JsonArray(z.Tag.DayNumber, (int)z.Teil, Textstand.Schreibe(z.Text))).ToArray());
    internal void Laden(JsonArray l) { foreach (var n in l) _zeilen.Add((DateOnly.FromDayNumber(n![0]!.GetValue<int>()), (Rueckblickteil)n[1]!.GetValue<int>(), Textstand.Lies(n[2]!.AsArray()))); }
}
