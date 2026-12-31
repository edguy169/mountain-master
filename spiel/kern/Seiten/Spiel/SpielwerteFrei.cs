using MountainMaster.Kern.Linien;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Seiten.Spiel;

// Frei klettern heißt auch, nicht zu pendeln (SPIELTEST-1, Punkt 6)
public sealed partial class Spielwerte
{
    private readonly Dictionary<string, Planlinie?> _freieLinien = new(StringComparer.Ordinal);
    /// <summary>Die Route ohne ihre Pendel, null, wenn sie keine hat, wenn es nicht außen herum geht oder die Karte noch nicht da ist.</summary>
    private Planlinie? FreieLinie(string route)
    {
        if (_kern.Gelaende is not { } g || g.Ordner != _z.Gebiet || g.Route(route) is not { Pendel.Length: > 0 } r) return null; string k = $"{g.Ordner}|{route}|{_z.Jahr}"; if (_freieLinien.TryGetValue(k, out var da)) return da;
        var kennt = g.Routen.Where(x => x.Ziel == r.Ziel && !x.OhneLinie && x.Felder.Length > 1 && (x.Jahr ?? 0) <= _z.Jahr); if (Umgehung.Suche(g, r.Felder, r.Pendel.Select(p => p.Glied).ToArray(), kennt) is not { } f) return _freieLinien[k] = null;
        double hoch = 0; for (int i = 1; i < f.Length; i++) hoch += Math.Max(0, g.Z[f[i]] - g.Z[f[i - 1]]); return _freieLinien[k] = new Planlinie { Felder = f, Umgeht = route, Name = r.Name, Gegend = _z.Gebiet, Ziel = _z.Berg, Hoehenmeter = hoch };
    }
    /// <summary>Will man eine Route mit Pendeln frei klettern? Dann muss die Karte da sein, um zu sagen, ob es geht.</summary>
    public bool PrueftFrei => !_t.Laeuft && _z.Frei && !_z.ErstAnsehen && !IstAbenteuer && !Kinderplanung && !Eigen && Bereit && _z.Linien.Gewaehlt is null && Zielroute is { Pendel.Length: > 0 } && (_kern.Gelaende?.Ordner != _z.Gebiet || _kern.Welt is null);
    /// <summary>Die Karte holen, wenn sie dafür fehlt. Falsch, wenn sich nichts geändert hat.</summary>
    public bool PruefeFrei() => PrueftFrei && Betritt();

    /// <summary>Was „frei“ auf dieser Route heißt: an den Pendeln außen herum oder gar nicht. Leer, wenn sie kein Pendel hat oder nicht frei geklettert wird.</summary>
    public string Freihinweis(string route)
    {
        if (!_z.Frei || _kern.Gelaende is not { } g || g.Ordner != _z.Gebiet || g.Route(route) is not { Pendel.Length: > 0 and var n }) return ""; if (FreieLinie(route) is not { } l) return T(n == 1 ? "seite.frei_geht_nicht_eins" : "seite.frei_geht_nicht", ("zahl", n)); return T(n == 1 ? "seite.frei_aussen_eins" : "seite.frei_aussen", ("zahl", n), ("wert", l.Felder.Max(f => (int)Math.Max(g.Fels[f], g.Eis[f]))));
    }
    public bool GehtFrei(string route) => FreieLinie(route) is not null;
    /// <summary>Beim Losgehen steht fest, wo es langgeht, auch wenn sie unterwegs doch Haken nehmen.</summary>
    private void HalteFreieLinie() { if (Planlinie is { Umgeht.Length: > 0 } l) _z.Linien.Gewaehlt = l; }
    /// <summary>Nach der Tour steht auf der Seite Wo und wann wieder die Route selbst. Solange der Bericht offen ist, gilt noch die gegangene Linie, sonst heißt sie nach dem Laden anders.</summary>
    private void VergissFreieLinie() { if (!_t.Laeuft && _t.Bericht is null && _z.Linien.Gewaehlt is { Umgeht.Length: > 0 } l) { _z.Route = l.Umgeht; _z.Linien.Gewaehlt = null; } }
}
