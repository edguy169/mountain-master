using System.Text.Json.Nodes;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Gefahren;

/// <summary>
/// Wo gerade eine Wechte hängt und wie fest sie ist (P114). Wo eine entsteht und wie groß sie wird, steht in der Karte. Ob sie noch da ist, ergibt sich aus dem Wetter seit dem letzten Sturm
/// und einem festen Wurf je Feld und Tag. Gespeichert wird nur, wenn jemand eine losgetreten hat.
/// </summary>
public sealed class Wechten
{
    private readonly Verhaeltnisse _v;
    private readonly Gefahrenregeln _r;
    private readonly FesterWurf _wurf;
    private readonly Dictionary<(int Stufe, int Tag), (bool Sturm, Wechtenzustand Zustand)> _tage = new();
    private readonly Dictionary<(int Stufe, int Tag), double[]> _noch = new();
    private readonly SortedDictionary<int, int> _losgetreten = new();      // Feld -> Tag
    private readonly object _schloss = new();

    public Wechten(Verhaeltnisse v, Gefahrenregeln r) { _v = v; _r = r; _wurf = new FesterWurf($"{v.Welt.Wetter.Saat}|wechte"); }

    /// <summary>Durchgeweicht nach mehreren warmen Tagen oder Regen, frisch im Sturm und am Tag danach, weich über null Grad, sonst fest. Morgens nach Frost ist jede fest, außer nach einem Sturm.</summary>
    public Wechtenzustand Zustand(int feld, DateOnly tag, double uhr)
    {
        (tag, uhr) = Verhaeltnisse.Zeit(tag, uhr);
        return Um(_v.Welt.Schnee.Hoehenstufe(_v.Welt.Gelaende.Z[feld]), Wetter.TagNr(tag) * 3 + (uhr < 8 ? 0 : uhr < 16 ? 1 : 2));
    }

    private Wechtenzustand Um(int stufe, int schritt)
    {
        for (int s = schritt; s > schritt - 4; s--) if (_v.Schritt(stufe, s).Wind >= Windstufe.Sturm) return Wechtenzustand.Frisch;      // im Sturm und noch einen Tag danach
        var w = _v.Schritt(stufe, schritt);
        if (w.Grad < 0) return Wechtenzustand.Fest;
        if (w.RegenMm > 0) return Wechtenzustand.Durchgeweicht;
        int tag = schritt >= 0 ? schritt / 3 : (schritt - 2) / 3;
        for (int t = 0; t < _r.WarmeTage; t++) if (_v.Schritt(stufe, (tag - t) * 3 + 1).Grad <= 0) return Wechtenzustand.Weich;
        return Wechtenzustand.Durchgeweicht;
    }

    /// <summary>Ein ganzer Tag: war Sturm, und in welchem Zustand war sie am schlechtesten?</summary>
    private (bool Sturm, Wechtenzustand Zustand) Tag(int stufe, int tag)
    {
        if (_tage.TryGetValue((stufe, tag), out var x)) return x;
        if (_tage.Count > 20000) _tage.Clear();
        // Neu aufbauen kann sie nur ein Sturm mit Frost und frischem Schnee. Vorher baute sie auch ein warmer Sommersturm wieder auf (EICHEN-Q)
        bool sturm = false, schnee = false; var z = Wechtenzustand.Fest; for (int s = 0; s < 3; s++) schnee |= _v.Schritt(stufe, tag * 3 + s).SchneeCm > 0;
        for (int s = 0; s < 3; s++) { var w = _v.Schritt(stufe, tag * 3 + s); sturm |= schnee && w.Wind >= Windstufe.Sturm && w.Grad < 0; var u = Um(stufe, tag * 3 + s); if (_r.WechteBricht(3, u) > _r.WechteBricht(3, z)) z = u; }
        return _tage[(stufe, tag)] = (sturm, z);
    }

    /// <summary>Größe der Wechte, die an diesem Tag hier hängt, 0 wenn keine da ist.</summary>
    public int Haengt(int feld, DateOnly tag)
    {
        var g = _v.Welt.Gelaende; int groesse = g.Wechte[feld], heute = Wetter.TagNr(tag);
        if (groesse == 0) return 0;
        int stufe = _v.Welt.Schnee.Hoehenstufe(g.Z[feld]);
        lock (_schloss)
        {
            int weg = _losgetreten.TryGetValue(feld, out int l) && l <= heute ? l : int.MinValue;
            for (int t = heute; t > heute - _r.WechteRueckblick; t--)
            {
                var (sturm, z) = Tag(stufe, t);
                if (t <= weg) return 0;                                                    // seitdem war kein Sturm
                if (_wurf[(long)g.WurfNr(feld) * 40000 + t] < _r.WechteBricht(groesse, z)) return 0;
                if (sturm) return groesse;
            }
        }
        return groesse;
    }

    /// <summary>Wie viele mittlere und große Wechten in dieser Höhe im Schnitt noch hängen, und wie oft je Tag eine davon bricht und genau hier herunterkommt. Für alles, was unter ihnen liegt.</summary>
    public (double Mittel, double Gross) BrichtJeTag(int feld, DateOnly tag, double uhr)
    {
        (tag, uhr) = Verhaeltnisse.Zeit(tag, uhr);
        int stufe = _v.Welt.Schnee.Hoehenstufe(_v.Welt.Gelaende.Z[feld]), heute = Wetter.TagNr(tag);
        lock (_schloss)
        {
            if (!_noch.TryGetValue((stufe, heute), out var n))
            {
                n = new[] { 1.0, 1.0 };
                for (int t = heute - 1; t > heute - _r.WechteRueckblick; t--)
                {
                    var (sturm, z) = Tag(stufe, t);
                    n[0] *= 1 - _r.WechteBricht(2, z); n[1] *= 1 - _r.WechteBricht(3, z);
                    if (sturm) break;
                }
                if (_noch.Count > 4096) _noch.Clear();
                _noch[(stufe, heute)] = n;
            }
            var jetzt = Zustand(feld, tag, uhr);
            return (n[0] * _r.WechteBricht(2, jetzt) * _r.WechteBreite.Mittel, n[1] * _r.WechteBricht(3, jetzt) * _r.WechteBreite.Gross);
        }
    }

    /// <summary>Jemand hat sie losgetreten. Sie ist weg, bis der nächste Sturm eine neue aufbaut.</summary>
    public void Losgetreten(int feld, DateOnly tag) { lock (_schloss) _losgetreten[feld] = Wetter.TagNr(tag); }

    /// <summary>Was länger her ist als der Rückblick, spielt keine Rolle mehr.</summary>
    public void RaeumeAuf(DateOnly heute)
    {
        lock (_schloss) foreach (int f in _losgetreten.Where(p => Wetter.TagNr(heute) - p.Value > _r.WechteRueckblick).Select(p => p.Key).ToArray()) _losgetreten.Remove(f);
    }
    public JsonArray Speichern() { lock (_schloss) return new JsonArray(_losgetreten.Select(p => (JsonNode?)new JsonArray(p.Key, p.Value)).ToArray()); }
    public void Laden(JsonArray a)
    {
        _losgetreten.Clear();
        foreach (var e in a)
        {
            int f = e![0]!.GetValue<int>();
            if (f < 0 || f >= _v.Welt.Gelaende.N) throw new InvalidDataException("Wechte auf einem Feld, das es nicht gibt");
            _losgetreten[f] = e[1]!.GetValue<int>();
        }
    }
}
