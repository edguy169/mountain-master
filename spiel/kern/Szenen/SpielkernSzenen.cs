using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Szenen;

namespace MountainMaster.Kern;

/// <summary>Was der Rechenkern für die Szenen am Berg hält (S5.1).</summary>
public sealed partial class Spielkern
{
    private const string SzenenImStand = "szenen";
    private Szenenregeln? _szenenregeln; private Bergnamen? _bergnamen; private Ortswendungen? _wendungen;
    /// <summary>Wie Orte in den Sätzen am Berg stehen.</summary>
    public Ortswendungen Ortswendungen { get { LadeSzenenregeln(); return _wendungen!; } } private Datenbestand? _szenenAus;
    private void LadeSzenenregeln() { var d = Daten ?? throw new InvalidOperationException("Der Kern ist noch nicht gestartet"); if (ReferenceEquals(d, _szenenAus)) return; (_szenenregeln, _bergnamen, _wendungen, _szenenAus) = (new Szenenregeln(d["szenen"]), new Bergnamen(d["namen_am_berg"]), new Ortswendungen(d["orte_am_berg"]), d); _bergnamen!.Echt = () => Einstellungen.EchteRoutennamen; }
    public Szenenregeln Szenenregeln { get { LadeSzenenregeln(); return _szenenregeln!; } }
    public Bergnamen Bergnamen { get { LadeSzenenregeln(); var b = _bergnamen!; b.Hoehe ??= m => Formate.Meter(m); b.InFuss ??= () => Einstellungen.Einheiten == Einstellungen.EinheitenFuss; return b; } }

    private Szenenfolge? _szenen;
    /// <summary>Die Szenen der laufenden Tour, null ohne Tour oder wenn sie noch keiner begonnen hat.</summary>
    public Szenenfolge? Szenen { get => _szenen is not null && ReferenceEquals(_szenen.Tour, Bergtour) ? _szenen : null; private set => _szenen = value; }

    /// <summary>Was auf der letzten Etappe oder Tour erzählt wurde, aus dem Spielstand. Sonst kämen nach dem Laden andere Sätze (FIX-13, Fund 115).</summary>
    private JsonObject? _zuletztErzaehlt; private const string ZuletztImStand = "szenen_zuletzt";

    /// <summary>Die Tour ist vorbereitet, und die Gruppe ist losgegangen. Ab hier läuft sie in Szenen. Gibt es noch keinen Spieler in der Gruppe, wird aus der Sicht des Ersten erzählt.</summary>
    public Szenenfolge BeginneSzenen(int? spieler = null)
    {
        var t = Bergtour ?? throw new InvalidOperationException("Es läuft keine Tour"); int wer = spieler ?? t.Gruppen.SelectMany(g => g.Leute).FirstOrDefault(l => l.Spieler)?.Nummer ?? t.Gruppen[0].Leute[0].Nummer; var neu = new Szenenfolge(this, t, Szenenregeln, Bergnamen, wer);
        // Auf der nächsten Etappe oder der nächsten Tour weiß er noch, welche Sätze gerade erst dran waren
        if (_szenen?.Erzaehler is { } vorher && vorher.Spieler == wer) { neu.Erzaehler.WieBisher(vorher); } else if (_zuletztErzaehlt is { } z && z["spieler"]!.GetValue<int>() == wer) neu.Erzaehler.WieBisher(z["texte"]!.AsObject());
        // Eine Expedition ist eine einzige Tour: Was im Lager war, wissen sie auf der Etappe noch, und umgekehrt (TEXTWERTE Punkt 4)
        if (t.Verlauf.Expedition && Lagerszenen is { } lager && lager.Erzaehler.Spieler == wer) neu.Erzaehler.Gedaechtnis = lager.Erzaehler.Gedaechtnis; return Szenen = neu;
    }

    /// <summary>So ist die Spielweise eingestellt, bis der Spieler etwas anderes wählt (P36).</summary>
    public Spielweise Voreinstellung(Mitglied spieler, Weg auf, Weg ab, DateTime wann) => Szenenfolge.Voreinstellung(Vorausschau, Szenenregeln, spieler, auf, ab, wann);

    private const string LagerszenenImStand = "szenen_lager"; private Lagerszenen? _lagerszenen;
    /// <summary>Was die Expedition jeden Tag meldet, null ohne Expedition oder wenn es noch keiner lesen will.</summary>
    public Lagerszenen? Lagerszenen => _lagerszenen is not null && ReferenceEquals(_lagerszenen.Expedition, Expedition) ? _lagerszenen : null;
    /// <summary>Ab jetzt wird erzählt, was in der Expedition passiert. Nach jedem Tag gibt <see cref="Lagerszenen.Tag"/> die Szene dazu.</summary>
    public Lagerszenen BeginneLagerszenen(int spieler) => _lagerszenen = new Lagerszenen(this, Expedition ?? throw new InvalidOperationException("Es läuft keine Expedition"), Szenenregeln, Bergnamen, spieler);

    private void SpeichereSzenen(JsonObject stand) { if (Szenen is not null) stand[SzenenImStand] = Szenen.Speichern(); else if (_szenen is { } alt) stand[ZuletztImStand] = new JsonObject { ["spieler"] = alt.Erzaehler.Spieler, ["texte"] = alt.Erzaehler.Speichern() }; else if (_zuletztErzaehlt is { } z) stand[ZuletztImStand] = z.DeepClone(); if (Lagerszenen is not null) stand[LagerszenenImStand] = Lagerszenen.Speichern(); }

    /// <summary>Nach der Tour laden, denn sie gehören zu ihr. Ältere Spielstände haben keine, dann beginnt das Erzählen neu.</summary>
    private void LadeSzenen(JsonObject stand)
    {
        try
        {
            _zuletztErzaehlt = (stand[ZuletztImStand] as JsonObject)?.DeepClone().AsObject(); Szenen = Bergtour is not null && stand[SzenenImStand] is JsonObject o ? Szenenfolge.Laden(o, this, Bergtour, Szenenregeln, Bergnamen) : null;
            _lagerszenen = Expedition is not null && stand[LagerszenenImStand] is JsonObject l ? MountainMaster.Kern.Szenen.Lagerszenen.Laden(l, this, Expedition, Szenenregeln, Bergnamen) : null;
            if (Szenen is { } sz && sz.Tour.Verlauf.Expedition && _lagerszenen is { } ls && ls.Erzaehler.Spieler == sz.Erzaehler.Spieler) sz.Erzaehler.Gedaechtnis = ls.Erzaehler.Gedaechtnis;
        }
        catch (Exception e) when (e is NullReferenceException or InvalidOperationException or FormatException or ArgumentException or KeyNotFoundException or IndexOutOfRangeException) { throw new SpielstandException(e, "spielstand.kaputt", ("grund", e.Message)); }
    }
}
