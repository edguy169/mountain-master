using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Beispiel;

/// <summary>
/// Ein kleines fertiges Thema zum Abschauen, im Spiel ist es nicht dabei: Wer auf einem Gipfel war, schreibt seinen Bekannten. Die Karte kommt zehn Tage später an, und jeder zählt seine Karten.
/// Es zeigt alles, was ein Thema braucht: eine Meldung hören, ein anderes Thema fragen, etwas vormerken, eigene Angaben je Person und den eigenen Teil im Spielstand.
/// </summary>
public sealed class Postkarten : Thema
{
    public override string Kennung => "beispiel";
    /// <summary>In Version 1 stand je Person nur die Zahl, seit 2 auch, wer zuletzt geschrieben hat.</summary>
    public override int Version => 2;

    private sealed class Zaehler { public int Zahl, Zuletzt; }
    private Angaben<Zaehler> _karten = null!;

    protected override void Verbinde()
    {
        _karten = NeueAngaben("karten", (Zaehler z) => new JsonArray(z.Zahl, z.Zuletzt), n => new Zaehler { Zahl = n[0]!.GetValue<int>(), Zuletzt = n[1]!.GetValue<int>() });
        Auf<Gipfel>(m =>
        {
            foreach (int wer in m.Oben)
                foreach (int freund in K.Beziehungen.Bekannte(wer)) Merke(K.Heute.AddDays(10), "beispiel/karte", freund, wer);
        });
        Auf<Gestorben>(m => _karten.Entferne(m.Wer));
        Faellig("beispiel/karte", v => { var z = _karten[v.Wer]; z.Zahl++; z.Zuletzt = (int)v.Zahl; });
    }

    protected override void Kommt(Person p) => _karten[p.Nummer] = new Zaehler();

    protected override JsonObject Hebe(JsonObject teil, int von)
    {
        // Von 1 nach 2: aus der Zahl wird Zahl und Absender, der ist nicht mehr bekannt
        if (von != 1) return base.Hebe(teil, von);
        foreach (var n in teil["angaben"]!["karten"]!.AsArray()) n![1] = new JsonArray(n[1]!.GetValue<int>(), 0);
        return teil;
    }

    /// <summary>Wie viele Karten jemand bekommen hat. Eine reine Frage, sie ändert nichts.</summary>
    public int Karten(int wer) => _karten.Finde(wer)?.Zahl ?? 0;
}
