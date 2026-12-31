using System.Text.Json.Nodes;
using MountainMaster.Kern.Entscheiden;

namespace MountainMaster.Kern.Leiten;

// Rollen im Team: vergeben, wechseln, nachrücken (P171, P120)
public sealed partial class Expedition
{
    private readonly Dictionary<Teamrolle, int> _rollen = new(); private bool _vergeben;

    /// <summary>
    /// Wer gerade welche Rolle hat. Vergeben wird schon beim Planen, der Beste zuerst, einer darf mehrere haben. Unter vier Leuten ist die Liste leer.
    /// ANNAHME: Der Leiter behält das Leiten und gibt die Rollen anderen. Hochträger bekommen keine, und die Verbindung gibt es nur, wenn welche dabei sind.
    /// </summary>
    public IReadOnlyDictionary<Teamrolle, int> Rollen { get { if (!_vergeben) { _vergeben = true; foreach (var r in Leiten.Rollen.Alle) Besetze(r); } return _rollen; } }
    /// <summary>Beim Beginn, sobald feststeht, wer da ist. Sonst stünden sie erst im Spielstand, wenn jemand sie angesehen hat.</summary>
    internal Expedition MitRollen() { _vergeben = false; _ = Rollen; return this; }
    public int? Rolle(Teamrolle r) => Rollen.TryGetValue(r, out int n) ? n : null;
    private bool GibtEsRolle(Teamrolle r) => Leute.Count >= Leiten.Rollen.AbLeuten && (r != Teamrolle.Verbindung || Leute.Any(x => x.Hochtraeger));
    private void Besetze(Teamrolle r) { _rollen.Remove(r); if (GibtEsRolle(r) && Leiten.Rollen.Bester(r, Da.Where(x => !x.Hochtraeger && x.Nummer != Leiter && !x.BleibtUnten || r == Teamrolle.Arzt && !x.Hochtraeger && x.Nummer != Leiter).Select(x => new Rollenanwaerter(x.Nummer, x.M.Wer, Chef.M.Vertraut?.Invoke(x.Nummer) ?? 50, x.ArztVonBeruf, x.M.Koerper)), _eisroute ??= SchwersteIstEis()) is { } n) _rollen[r] = n; }
    private bool? _eisroute;
    /// <summary>„Fels oder Eis“ heißt: was an der schwersten Etappe zählt.</summary>
    private bool SchwersteIstEis() { bool eis = true; double wert = -1; for (int i = 0; i < Lager.Count; i++) if (Berg.Etappe(i, Heute, false) is var b && b.Schwerste > wert) (wert, eis) = (b.Schwerste, b.Eis); return eis; }

    /// <summary>Der Leiter gibt jemandem eine Rolle, das kann er jederzeit. null heißt, der Beste soll es machen. Falsch, wenn es die Rolle hier nicht gibt oder er nicht da ist.</summary>
    public bool GibRolle(Teamrolle r, int? wer)
    {
        _ = Rollen; if (!GibtEsRolle(r)) return false; if (wer is not int n) { Besetze(r); return _rollen.ContainsKey(r); }
        if (n == Leiter && r == Teamrolle.Stellvertreter || Leute.FirstOrDefault(x => x.Nummer == n) is not { Da: true }) return false; _rollen[r] = n; return true;
    }
    /// <summary>Fällt jemand aus, rückt der Nächstbeste nach.</summary>
    private void RueckeNach()
    {
        bool frei = false; foreach (var (r, n) in Rollen.ToArray()) if (!Von(n).Da || n == Leiter && r == Teamrolle.Stellvertreter) { frei |= !Von(n).Da; Besetze(r); }
        if (frei && Da.Any()) Melde("berg.posten_frei", 7, 0);
    }
    /// <summary>Ist der Leiter ausgefallen, übernimmt immer der Stellvertreter, sonst der mit der besten Führung (P178).</summary>
    private void NeuerLeiter() { Leiter = Rolle(Teamrolle.Stellvertreter) is int n && Von(n).Da ? n : Da.OrderBy(x => x.Hochtraeger).ThenByDescending(x => x.M.Koerper.Koennen(Faehigkeit.Fuehrung)).First().Nummer; RueckeNach(); }

    /// <summary>Wen der Leiter fürs Versorgen bestimmt hat (P120). Fällt er aus, rückt der Nächstbeste nach.</summary>
    public int? ArztNummer { get => Rolle(Teamrolle.Arzt); set => GibRolle(Teamrolle.Arzt, value); }

    private JsonNode? SpeichereRollen() => !_vergeben ? null : new JsonArray(_rollen.OrderBy(x => x.Key).Select(x => (JsonNode?)new JsonArray((int)x.Key, x.Value)).ToArray());
    /// <summary>Ältere Spielstände kennen nur den Arzt, dann werden die anderen Rollen neu vergeben.</summary>
    private void LadeRollen(JsonNode? o, int? arzt) { if (o is JsonArray a) { _vergeben = true; foreach (var x in a) _rollen[(Teamrolle)x![0]!.GetValue<int>()] = x[1]!.GetValue<int>(); } else if (arzt is int n && Leute.Any(x => x.Nummer == n && x.Da)) GibRolle(Teamrolle.Arzt, n); }
}
