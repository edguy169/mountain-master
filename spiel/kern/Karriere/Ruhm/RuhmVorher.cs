using MountainMaster.Kern.Wert;

namespace MountainMaster.Kern.Karriere.Ruhm;

// Beim Planen steht dabei, was die Tour ungefähr wert ist (P193, P316). Gerechnet wird genau wie danach, nur weiß man noch nicht, ob es gelingt
public sealed partial class Ruhmthema
{
    public Tourwert? WasWaereEsWert(int wer, Tourfrage t)
    {
        if (!K.Bestand.Lebt(wer) || W.AngabeZu(t.Ziel) is not { } berg) return null; bool neu = t.NeueLinie || t.Route.Length > 0 && !RouteBekannt(t.Ziel, t.Route), gipfel = t.NeueLinie || !EndetInDerWand(t.Ziel, t.Route); int fels = K.Fern.Routen(t.Ziel).FirstOrDefault(r => r.Id == t.Route)?.Fels ?? t.Fels;
        // ANNAHME: Frei geht es, wenn er so schwer klettert oder es sich vornimmt
        bool frei = t.Stil != Kletterstil.Ueblich || K.Leute.Koennen(wer, Faehigkeit.Fels, fels) >= fels; int rang = t.Leute == 1 ? t.Stil == Kletterstil.OhneSeil ? 6 : 5 : !t.Expedition || t.Leute <= 2 && t.Hochtraeger == 0 ? 4 : t.Hochtraeger >= W.BelagerungAb ? 1 : t.Hochtraeger > 0 ? 2 : 3;
        var stil = new Tourstil(frei, t.Stil == Kletterstil.OhneSeil, 0, t.Weitere ?? Array.Empty<string>(), 0, false, t.Gerade); if (Schaetze(new Tourangaben(t.Ziel, t.Route, gipfel, neu, t.Gipfeltag, W.IstWinter(t.Gipfeltag, berg.Breite), t.Flaschen, rang, frei, 0, stil, t.Fels, t.Eis, t.Hoehenmeter), wer) is not { } l) return null;
        double anteil = t.Expedition ? W.LeiterUndChef : W.OhneChef; var erste = l.Gipfel.SelectMany(g => g.Rekorde).Where(r => r.Zaehlt && r.Stufe == Rekordstufe.Erster).Select(r => r.Art switch { Rekordart.Berg => Chronikart.Erstbesteigung, Rekordart.Route => Chronikart.NeueRoute, Rekordart.Winter or Rekordart.WinterRoute => Chronikart.ErsteImWinter, Rekordart.OhneSauerstoff => Chronikart.ErsteOhneFlasche, Rekordart.ErsteFrau => Chronikart.ErsteFrau, Rekordart.FreiBerg or Rekordart.FreiRoute => Chronikart.ErsteFrei, Rekordart.Direttissima => Chronikart.Direttissima, Rekordart.RangBerg or Rekordart.RangRoute => rang >= 5 ? Chronikart.ErsterAllein : Chronikart.ErsterAlpinstil, _ => (Chronikart?)null }).OfType<Chronikart>();
        if (l.UeberschreitungStufe == Rekordstufe.Erster) erste = erste.Append(Chronikart.Ueberschreitung);
        return new Tourwert(l.Wert(W) * anteil, l.RuhmPunkte(W) * W.NurSchlagzeile * anteil, erste.Distinct().Order().ToArray(), t.Route.Length > 0 && !t.NeueLinie && HatGemacht(wer, t.Ziel, t.Route), K.Fern.Wandhoehe(t.Ziel, t.Route) >= K.Fern.DirektAb && !SchonGerade(t.Ziel, t.Route));
    }
    /// <summary>Führt durch diese Wand schon eine gerade Linie, seit 1963 oder von früher?</summary>
    private bool SchonGerade(string ziel, string route) { if (_gerade.Contains(Wand(ziel, route))) return true; string seite = K.Fern.SeiteVon(ziel, route); return R.ErfolgeAm[ziel].Any(e => e.Rekord == "Direttissima" && (K.Fern.SeiteVon(ziel, e.Route) is var s && (s.Length == 0 || s == seite))); }
}
