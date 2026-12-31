using MountainMaster.Kern.Leiten;

namespace MountainMaster.Kern.AndereTeams;

/// <summary>Wo gerade wie viele Leute von Firmen sind (P166). Namen haben sie keine, zu sehen sind sie nur als Menge.</summary>
/// <param name="Felder">Ein Feld im Lager, unterwegs alle Felder, über die sich die Gruppe gerade zieht.</param>
/// <param name="Stau">Ja, wenn an einer Kletterstelle mehr Leute hinaufwollen, als dort zwischen zwei Ankern Platz haben. Dann wartet jemand unten.</param>
public sealed record Firmenort(string Route, int[] Felder, int Leute, bool Unterwegs, bool Stau);

public sealed partial class Gemeinschaft
{
    private readonly record struct Gangstueck(DateTime Von, DateTime Bis, double Stunden, Bewegung.Stelle Stelle, bool Hinauf, bool Stau);

    /// <summary>Die Etappen, die eine Firma heute geht, Stelle für Stelle mit der Uhrzeit. ANNAHME: Sie gehen um sieben los, zum Gipfel um Mitternacht.</summary>
    private IEnumerable<Gangstueck> Gang(Firmenteam f, Expeditionskarte k, DateOnly tag)
    {
        foreach (var (von, hinauf) in f.Heute)
        {
            var uhr = tag.ToDateTime(TimeOnly.MinValue).AddHours(von >= f.Hoehen.Length - 1 ? hinauf ? 0 : 12 : 7); var b = k.Etappe(von, tag, false); double ganz = 0; for (int i = k.Lager[von]; i < k.Lager[von + 1]; i++) ganz += k.Hinauf.Stellen[i].Minuten; double mal = (hinauf ? b.Stunden : b.StundenHinunter) / Math.Max(1, ganz);
            for (int n = 0, zahl = k.Lager[von + 1] - k.Lager[von]; n < zahl; n++)
            {
                var st = k.Hinauf.Stellen[hinauf ? k.Lager[von] + n : k.Lager[von + 1] - 1 - n]; double h = st.Minuten * mal; int stuecke = st.Klettern ? _u.Fixseile.Bedarf(st.LaengeM) : 0;
                yield return new(uhr, uhr.AddHours(st.Klettern ? Firmenteam.Besetzt(h, stuecke, f.Leute) : h), h, st, hinauf, st.Klettern && f.Leute > stuecke); uhr = uhr.AddHours(h);
            }
        }
    }

    /// <summary>Alle Firmen am Berg zu dieser Zeit, wer am selben Platz ist, steht zusammen da.</summary>
    public IReadOnlyList<Firmenort> Firmenorte(DateTime jetzt)
    {
        var tag = DateOnly.FromDateTime(jetzt); var aus = new List<Firmenort>();
        foreach (var f in Firmen)
        {
            if (f.Stand == Firmenstand.Fertig || f.Leute <= 0 || Firmenberg?.Invoke(f) is not Expeditionskarte k) continue; var gang = f.Heute.Count > 0 && Heute == tag ? Gang(f, k, tag).ToArray() : Array.Empty<Gangstueck>();
            var da = gang.Where(x => x.Von <= jetzt && jetzt < x.Bis).ToArray(); if (da.Length > 0) { aus.Add(new(f.Route, da.SelectMany(x => x.Stelle.Glieder).Select(g => g.Feld).Distinct().ToArray(), f.Leute, true, da.Any(x => x.Stau))); continue; }
            // Noch nicht los, zwischen zwei Etappen oder schon da: im Lager
            var letztes = gang.LastOrDefault(x => x.Bis <= jetzt); int lager = f.Lager; if (gang.Length > 0 && letztes.Stelle is null) lager = f.Heute[0].Hinauf ? f.Heute[0].Von : Math.Min(f.Heute[0].Von + 1, k.Lager.Length - 2); aus.Add(new(f.Route, new[] { k.Feld(Math.Min(lager, k.Lager.Length - 2)) }, f.Leute, false, false));
        }
        return aus.GroupBy(o => (o.Route, string.Join(',', o.Felder))).Select(g => g.First() with { Leute = g.Sum(o => o.Leute), Stau = g.Any(o => o.Stau) }).ToArray();
    }
}
