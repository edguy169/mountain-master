using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Fern;

// Was jemand von den möglichen Linien weiß (P222): je Kletterer nur, auf welchen Routen er bei freier Sicht war und wie oft
public sealed partial class Fernthema
{
    private Angaben<List<(int Route, int Male)>> _koepfe = null!; private readonly List<string> _namen = new(); private readonly Dictionary<string, int> _nummer = new(StringComparer.Ordinal);
    private int Nummer(string route) => _nummer.GetValueOrDefault(route, -1);

    private void Sah(int wer, string route)
    {
        if (!_nummer.TryGetValue(route, out int nr)) { _nummer[route] = nr = _namen.Count; _namen.Add(route); } var l = _koepfe.Finde(wer) ?? (_koepfe[wer] = new()); int i = l.FindIndex(x => x.Route == nr); int male = i < 0 ? 1 : l[i].Male + 1; if (i >= 0) l.RemoveAt(i); l.Add((nr, male)); if (l.Count > R.TourenImKopf) l.RemoveAt(0);
    }

    public override double Unbekannt(int wer, string ziel, string route, double amAnfang = 1)
    {
        if (!HatBlatt(ziel)) return base.Unbekannt(wer, ziel, route, amAnfang); string karte = _regal.KarteVon(ziel)!; var b = Blatt(karte); if (b.Gelaende.Route(route) is not { } r) return 1; if (VonFrueher(r) || Begangen(karte, route) is { } e && (e.Tag.Year < K.Heute.Year || e.Leute.Contains(wer))) return 0;
        if (_koepfe.Finde(wer) is not { Count: > 0 } kopf) return amAnfang; _wissen ??= new Wissensregeln(K.Regeln.Daten["wissen_und_wege"], K.Regeln.Daten["wissen_lernen"]); double stufe = _wissen.Nebenbei(Blick.Von(K.Bestand[wer].Kletterer, K.Kern.Eigenschaften).Neugier), offen = amAnfang; int hier = b.Routen.Length - b.Linien.Length, was = r.Nr >= hier ? r.Nr - hier : b.Linien.Length + r.Nr;
        foreach (var x in b.Blicke(was)) { int nr = Nummer(b.Routen[x.Route].Id); if (nr < 0) continue; foreach (var (k, male) in kopf) if (k == nr) { offen *= Math.Max(0, 1 - x.Direkt - x.Sichtbar * (1 - Math.Pow(1 - stufe, male))); break; } } return offen;
    }
}
