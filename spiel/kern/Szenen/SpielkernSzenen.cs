using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Szenen;

namespace MountainMaster.Kern;

/// <summary>Was der Rechenkern für die Szenen am Berg hält (S5.1).</summary>
public sealed partial class Spielkern
{
    private const string SzenenImStand = "szenen";
    private Szenenregeln? _szenenregeln; private Bergnamen? _bergnamen; private Datenbestand? _szenenAus;
    private void LadeSzenenregeln() { var d = Daten ?? throw new InvalidOperationException("Der Kern ist noch nicht gestartet"); if (ReferenceEquals(d, _szenenAus)) return; (_szenenregeln, _bergnamen, _szenenAus) = (new Szenenregeln(d["szenen"]), new Bergnamen(d["namen_am_berg"]), d); }
    public Szenenregeln Szenenregeln { get { LadeSzenenregeln(); return _szenenregeln!; } }
    public Bergnamen Bergnamen { get { LadeSzenenregeln(); return _bergnamen!; } }

    private Szenenfolge? _szenen;
    /// <summary>Die Szenen der laufenden Tour, null ohne Tour oder wenn sie noch keiner begonnen hat.</summary>
    public Szenenfolge? Szenen { get => _szenen is not null && ReferenceEquals(_szenen.Tour, Bergtour) ? _szenen : null; private set => _szenen = value; }

    /// <summary>Die Tour ist vorbereitet, und die Gruppe ist losgegangen. Ab hier läuft sie in Szenen. Gibt es noch keinen Spieler in der Gruppe, wird aus der Sicht des Ersten erzählt.</summary>
    public Szenenfolge BeginneSzenen(int? spieler = null)
    {
        var t = Bergtour ?? throw new InvalidOperationException("Es läuft keine Tour"); int wer = spieler ?? t.Gruppen.SelectMany(g => g.Leute).FirstOrDefault(l => l.Spieler)?.Nummer ?? t.Gruppen[0].Leute[0].Nummer; return Szenen = new Szenenfolge(this, t, Szenenregeln, Bergnamen, wer);
    }

    /// <summary>So ist die Spielweise eingestellt, bis der Spieler etwas anderes wählt (P36).</summary>
    public Spielweise Voreinstellung(Mitglied spieler, Weg auf, Weg ab, DateTime wann) => Szenenfolge.Voreinstellung(Vorausschau, Szenenregeln, spieler, auf, ab, wann);

    private void SpeichereSzenen(JsonObject stand) { if (Szenen is not null) stand[SzenenImStand] = Szenen.Speichern(); }

    /// <summary>Nach der Tour laden, denn sie gehören zu ihr. Ältere Spielstände haben keine, dann beginnt das Erzählen neu.</summary>
    private void LadeSzenen(JsonObject stand) => Szenen = Bergtour is not null && stand[SzenenImStand] is JsonObject o ? Szenenfolge.Laden(o, this, Bergtour, Szenenregeln, Bergnamen) : null;
}
