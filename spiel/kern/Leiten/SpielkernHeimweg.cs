using System.Text.Json.Nodes;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;

namespace MountainMaster.Kern
{
    // Für tot gehalten und doch zurück: Vielleicht sind sie noch da, sonst ist das Lager leer und er geht allein ins erste Dorf (P191, P192)
    public sealed partial class Spielkern
    {
        private const string HeimkehrImStand = "heimkehr";
        /// <summary>Wer allein aus dem leeren Lager heimging, zuletzt der Neueste.</summary>
        public List<Heimkehr> AlleinHeim { get; } = new();

        /// <summary>Wen die anderen bei der Etappe des Spielers für tot hielten und wer doch herunterkam. Bis dahin trauert die Expedition und plant ohne ihn.</summary>
        private Dictionary<int, DateOnly> Totgeglaubte(Bergtour? t)
        {
            var r = new Dictionary<int, DateOnly>(); if (t is null) return r; var lebt = t.Gruppen.SelectMany(g => g.Lebende).Select(m => m.Nummer).ToHashSet(); foreach (var v in t.Verlauf.Vorfaelle) if (v.Art == Vorfallart.Vermisst && lebt.Contains(v.Kletterer)) r[v.Kletterer] = v.Tag; return r;
        }

        /// <summary>Die anderen sind weg. Wer noch draußen liegt und sich aufrappelt, kommt ins leere Lager und geht allein los. ANNAHME: Höchstens 30 Tage lang.</summary>
        private void WerNochDraussenIst(Expedition x, double reste)
        {
            foreach (var l in x.Leute.Where(l => l.Vermisst is not null && l.M.Lebt && !l.Heim).ToArray()) if (x.SchlepptSich(l, 30) is { } tage) GehtAusDemLeerenLager(x, l.Nummer, x.Heute.AddDays(tage), ref reste);
        }

        /// <summary>
        /// Er steht im leeren Lager. ANNAHME: Der Weg fällt bis zum ersten Dorf um 300 m je Gehtag, in der Antarktis gibt es keines.
        /// </summary>
        private void GehtAusDemLeerenLager(Expedition x, int nummer, DateOnly tag, ref double reste)
        {
            string berg = Bergname(_expeditionslinie!.Ziel); bool unbewohnt = Rettungsdienst.Region.StartsWith("antarktis", StringComparison.OrdinalIgnoreCase); double hoehe = x.Lager[0].Hoehe, dorf = Notfallregeln.Heimweg.DorfGehtage(berg, unbewohnt) is { } g ? Math.Max(0, hoehe - 300 * g) : hoehe; var tage = GehtAlleinHeim(nummer, berg, reste, tag, hoehe, dorf, unbewohnt); reste = Math.Max(0, reste - (tage ?? 60)); AlleinHeim.Add(new(nummer, tag, tage)); x.Von(nummer).Heim = true;
        }
        /// <summary>Der Gipfel, zu dem die Linie führt.</summary>
        private string Bergname(int feld) { var g = Gelaende!; foreach (int nr in g.OrteInDerNaehe(g.X[feld], g.Y[feld], 1000)) if (g.Orte[nr] is { Art: "gipfel" } o) return o.NebengipfelVon ?? o.Name; return ""; }

        private void SpeichereHeimkehr(JsonObject stand) { if (AlleinHeim.Count > 0) stand[HeimkehrImStand] = new JsonObject { ["wer"] = new JsonArray(AlleinHeim.Select(h => (JsonNode?)new JsonArray(h.Nummer, h.Los.DayNumber, h.Tage ?? -1)).ToArray()) }; }
        private void LadeHeimkehr(JsonObject stand) { AlleinHeim.Clear(); if (stand[HeimkehrImStand]?["wer"] is JsonArray a) foreach (var x in a) { var z = x!.AsArray().Select(y => y!.GetValue<int>()).ToArray(); AlleinHeim.Add(new(z[0], DateOnly.FromDayNumber(z[1]), z[2] < 0 ? null : z[2])); } }
    }
}
namespace MountainMaster.Kern.Leiten
{
    /// <summary>Einer, den alle für tot hielten, geht allein vom leeren Lager ins erste Dorf (P192).</summary>
    /// <param name="Tage">Bis ins Dorf, null, wenn er es nicht erreichte.</param>
    public sealed record Heimkehr(int Nummer, DateOnly Los, int? Tage);
}
