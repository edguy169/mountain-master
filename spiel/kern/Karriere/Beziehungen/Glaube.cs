using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Beziehungen;

// Was Kletterer für unmöglich halten (P195, P242)
public sealed partial class Beziehungsthema
{
    /// <summary>Was in dieser Welt schon jemand geschafft hat, und in welchem Jahr. Gehört davon hat man ab dem Jahr danach, bis dahin gilt, was vorher war.</summary>
    private readonly (double Alt, double Neu, int Jahr)[] _geschafft = new (double, double, int)[4];

    private void VerbindeGlaube()
    {
        Auf<RekordGeschafft>(m =>
        {
            if (m.Eintrag.Tag.Year < Startregeln.ErstesJahr || K.Regeln.Berge.Finde(m.Eintrag.Ziel) is not { } b) return;
            if (m.Eintrag.Art == Chronikart.ErsterAlpinstil) Schafft(Wagnis.Alpinstil, b.Hoehe);
            else if (m.Eintrag.Art == Chronikart.ErsteFrei && K.Fern.Routen(b.Id).FirstOrDefault(r => r.Id == m.Eintrag.Route) is { } r2) Schafft(Wagnis.FreiKlettern, r2.Fels);
        });
        var v = D.Vor1963;
        _geschafft[(int)Wagnis.OhneFlasche] = (v.OhneFlasche, v.OhneFlasche, 0); _geschafft[(int)Wagnis.Alpinstil] = (v.Alpinstil, v.Alpinstil, 0); _geschafft[(int)Wagnis.FreiKlettern] = (v.Frei, v.Frei, 0); _geschafft[(int)Wagnis.AchttausenderImWinter] = (0, 0, 0);
    }

    private void Schafft(Wagnis was, double wert)
    {
        var (alt, neu, jahr) = _geschafft[(int)was]; if (wert <= neu) return;
        _geschafft[(int)was] = (jahr < K.Heute.Year ? neu : alt, wert, K.Heute.Year);
    }
    private double Weiss(Wagnis was) => _geschafft[(int)was] is var (alt, neu, jahr) && jahr < K.Heute.Year ? neu : alt;

    /// <summary>Ohne Flaschen und im Winter sagt es die Tour selbst, was im Alpinstil und frei geschafft ist, die Chronik.</summary>
    private void NachTourGlaube(Fahrt f, Bergergebnis e, int[] da)
    {
        if (e.Oben.Count == 0 || !e.Oben.Any(Lebt)) return;
        var b = K.Regeln.Berge[f.Ziel];
        if (!e.Flaschen) Schafft(Wagnis.OhneFlasche, b.Hoehe);
        if (b.Achttausender && K.Regeln.Jahreszeiten.Winterbegehung(b.Breite, e.Gipfeltag ?? K.Heute)) Schafft(Wagnis.AchttausenderImWinter, 1);
    }

    /// <summary>Einen Schritt weiter als das, wovon man gehört hat, kann jeder denken. Darüber hinaus nur, wenn der Leiter visionär ist, und mit kommt, wer ihm vertraut. Der Spieler zählt immer als visionär.</summary>
    public bool HaeltFuerMoeglich(int wer, int leiter, Wagnis was, double wert)
    {
        bool denkbar = was switch { Wagnis.OhneFlasche or Wagnis.Alpinstil => wert <= Weiss(was) + D.SchrittM, Wagnis.FreiKlettern => wert <= Weiss(was) + D.SchrittWert, _ => Weiss(was) > 0 };
        if (denkbar) return true;
        return (IstSpieler(leiter) || (Wesen(leiter) & Entscheiden.Wesen.Visionaer) != 0) && (wer == leiter || IstSpieler(wer) || Vertrauen(wer, leiter) >= D.GlaubtAb);
    }

    private void SchreibeGlaube(JsonObject teil) => teil["geschafft"] = new JsonArray(_geschafft.SelectMany(x => new JsonNode?[] { x.Alt, x.Neu, x.Jahr }).ToArray());
    private void LiesGlaube(JsonObject teil) { int i = 0; foreach (var x in (teil["geschafft"]?.AsArray() ?? new JsonArray()).Chunk(3)) _geschafft[i++] = (x[0]!.GetValue<double>(), x[1]!.GetValue<double>(), x[2]!.GetValue<int>()); }
}
