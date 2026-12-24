using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Gefahren;

/// <summary>Wie es jemandem nach einer Lawine geht, bevor jemand gräbt.</summary>
public readonly record struct Lawinenfolge(Unfallfolge Folge, Verschuettung Lage);

/// <summary>Was ein Treffer anrichtet (P72, P101 bis P103, P113, P114). Als Chance zum Fragen und als Wurf.</summary>
public sealed class Treffer
{
    public Gefahrenregeln R { get; }
    public Treffer(Gefahrenregeln r) { R = r; }

    /// <summary>Zieht aus einer Verteilung.</summary>
    public static Unfallfolge Wirf(double tot, double schwer, double leicht, Zufall w)
    {
        double u = w.Random();
        return u < tot ? Unfallfolge.Tot : u < tot + schwer ? Unfallfolge.Schwer : u < tot + schwer + leicht ? Unfallfolge.Leicht : Unfallfolge.Heil;
    }

    /// <summary>Eisschlag: in 55 % voll getroffen, sonst am Rand, dort zählt die Steilheit.</summary>
    public (double Tot, double Schwer, double Leicht) Serac(double grad)
    {
        double rand = R.RandTot(grad), tot = R.Voll * R.VollTot + (1 - R.Voll) * rand, rest = 1 - tot;
        // Wer einen vollen Treffer überlebt, ist schwer verletzt
        double voll = R.Voll * (1 - R.VollTot), schwer = voll + (rest - voll) * R.UeberlebtSchwer;
        return (tot, schwer, rest - schwer);
    }
    /// <summary>Eine Wechte fällt auf einen, das ist wie der Rand eines Eisschlags, bei einer mittleren sterben halb so viele.</summary>
    public (double Tot, double Schwer, double Leicht) WechteVonOben(double grad, bool gross) => Rest(R.RandTot(grad) * (gross ? 1 : R.WechteMittelTot));
    public (double Tot, double Schwer, double Leicht) Stein() => Rest(R.SteinTot);
    private (double, double, double) Rest(double tot) => (tot, (1 - tot) * R.UeberlebtSchwer, (1 - tot) * (1 - R.UeberlebtSchwer));

    /// <summary>Tot durch eine Schneelawine, wenn man mitgerissen wird, samt Verschüttung.</summary>
    public double LawineTot(bool ueberWand, int helfer, string? suchgeraet)
    {
        double begraben = R.Verschuettet[2] * (1 - Ueberlebt(Verschuettung.Flach, helfer, suchgeraet)) + R.Verschuettet[3] * (1 - Ueberlebt(Verschuettung.Tief, helfer, suchgeraet));
        double tot = R.Mitgerissen.Tot + (1 - R.Mitgerissen.Tot) * begraben;
        return ueberWand ? R.UeberWandTot + (1 - R.UeberWandTot) * tot : tot;        // wer die Wand überlebt, wurde trotzdem mitgerissen
    }

    /// <summary>Überlebt er die Verschüttung? Ist niemand da, kommt er nur aus flachem Schnee manchmal allein heraus.</summary>
    /// <param name="wegMinuten">So lange brauchen die Helfer, bis sie da sind.</param>
    public double Ueberlebt(Verschuettung lage, int helfer, string? suchgeraet, double wegMinuten = 0, bool wach = true)
    {
        double allein = wach || R.AlleinHeraus[(int)lage] >= 1 ? R.AlleinHeraus[(int)lage] : 0;
        if (allein >= 1 || helfer <= 0) return allein;
        return Math.Max(allein, R.Lebt(wegMinuten + R.Graben(suchgeraet, helfer, lage == Verschuettung.Tief)));
    }

    public Lawinenfolge WirfLawine(bool ueberWand, Zufall w)
    {
        if (ueberWand && w.Random() < R.UeberWandTot) return new(Unfallfolge.Tot, Verschuettung.Obenauf);
        var f = Wirf(R.Mitgerissen.Tot, R.Mitgerissen.Schwer, R.Mitgerissen.Leicht, w);
        double u = w.Random(); int v = 0;
        while (v < 3 && u >= R.Verschuettet[v]) u -= R.Verschuettet[v++];
        return new(f, (Verschuettung)v);
    }

    /// <summary>
    /// Mit welchem Suchgerät ein Verschütteter gesucht wird, null heißt mit Stangen. Beide müssen eins dabeihaben, es zählt das schlechtere. Ein angeschlagenes fällt manchmal aus.
    /// </summary>
    public string? Suchgeraet(Geher verschuettet, IEnumerable<Geher> helfer, Zufall? w)
    {
        if (verschuettet.Ausstattung[Teil.Suchgeraet] is not { } a || Ausstattung.Beste(helfer.ToList(), Teil.Suchgeraet) is not { } b) return null;
        if (w is not null) foreach (var g in new[] { a, b }) if (g.Angeschlagen && w.Random() < R.SuchgeraetFaelltAus) return null;
        return a.Modell.KaufbarAb <= b.Modell.KaufbarAb ? a.Modell.Id : b.Modell.Id;
    }

    /// <summary>Wie tief er in die Spalte fällt. Am Seil hält ihn die Gruppe nach wenigen Metern.</summary>
    public (double Meter, bool Gehalten, bool PartnerMit) WirfSpalte(int leuteAmSeil, Zufall w)
    {
        if (leuteAmSeil >= 2 && w.Random() < R.SeilHaelt(leuteAmSeil)) return (R.SeilTiefe, true, false);
        bool mit = leuteAmSeil == 2 && w.Random() < R.PartnerMit;
        double u = w.Random();
        foreach (var (m, a) in R.Tiefen) { if (u < a) return (m, false, mit); u -= a; }
        return (R.Tiefen[^1].Meter, false, mit);
    }

    /// <summary>Tot oder schwer verletzt durch einen Spaltensturz, wenn man vorn geht.</summary>
    public (double Tot, double Schwer) Spalte(int leuteAmSeil)
    {
        double h = R.SeilHaelt(leuteAmSeil); var s = R.Spaltensturz(R.SeilTiefe); double tot = h * s.Tot, schwer = h * s.Schwer;
        foreach (var (m, a) in R.Tiefen) { var t = R.Spaltensturz(m); tot += (1 - h) * a * t.Tot; schwer += (1 - h) * a * t.Schwer; }
        return (tot, schwer);
    }

    /// <summary>Tot oder schwer verletzt, weil einen der Vordere mit in die Spalte reißt. Das gibt es nur zu zweit.</summary>
    public (double Tot, double Schwer) SpaltePartner(int leuteAmSeil)
    {
        if (leuteAmSeil != 2) return (0, 0);
        double p = (1 - R.SeilHaelt(2)) * R.PartnerMit, tot = 0, schwer = 0;
        foreach (var (m, a) in R.Tiefen) { var t = R.Spaltensturz(m); tot += p * a * t.Tot; schwer += p * a * t.Schwer; }
        return (tot, schwer);
    }
}

/// <summary>Wie jemand aus der Spalte kommt (P113).</summary>
public enum Spaltenweg : byte { MehrereZiehen, PartnerZieht, SelbstAmSeil, Ausgang, Hinausklettern }

/// <summary>Aus der Spalte kommen. Welchen Weg er nimmt, entscheidet S4, hier stehen Chance, Dauer und Wurf je Versuch.</summary>
public sealed class Spaltenbergung
{
    private readonly Spaltenrettung _r; private readonly Bewegungsregeln _b; private readonly Gefahrenregeln _g;
    public Spaltenbergung(Gefahrenregeln g, Bewegungsregeln b) { _g = g; _r = g.Rettung; _b = b; }

    /// <summary>Welche Wand er unten vor sich hat: eng 4, steil 6, überhängend 8. Das entscheidet die Spalte.</summary>
    public int WirfWand(Zufall w) { double u = w.Random(); foreach (var (wert, a) in _r.Waende) { if (u < a) return wert; u -= a; } return _r.Waende[^1].Wert; }

    /// <summary>Chance und Dauer für einen Versuch, null wenn es nicht geht.</summary>
    /// <param name="verletzt">Heil, leicht oder schwer verletzt.</param>
    /// <param name="versuch">Der wievielte Versuch hinauszuklettern, ab 0. Nach vier ist Schluss.</param>
    public (double Chance, double Stunden)? Aussicht(Spaltenweg weg, Geher drin, Geher? partner, double tiefe, Unfallfolge verletzt, int wand = 6, int versuch = 0)
    {
        double K(Geher g, Faehigkeit f) => g.Koennen(f);
        switch (weg)
        {
            case Spaltenweg.MehrereZiehen: return (1, _r.MehrereStunden);
            case Spaltenweg.PartnerZieht: return partner is null ? null : (_b.Klappt(_r.PartnerUeberleben * K(partner, Faehigkeit.Ueberleben) + _r.PartnerKraft * K(partner, Faehigkeit.Kraft) - _r.PartnerWert), _r.PartnerStunden);
            case Spaltenweg.SelbstAmSeil: return verletzt >= Unfallfolge.Schwer ? null : (_b.Klappt(_r.SeilUeberleben * K(drin, Faehigkeit.Ueberleben) + _r.SeilKraft * K(drin, Faehigkeit.Kraft) - _r.SeilWert), _r.SeilStunden);
            case Spaltenweg.Ausgang: return (Math.Min(_r.AusgangHoechstens, _r.AusgangJePunkt * K(drin, Faehigkeit.Ueberleben)) * (verletzt == Unfallfolge.Leicht ? _r.AusgangLeicht : verletzt >= Unfallfolge.Schwer ? _r.AusgangSchwer : 1), _r.AusgangStunden);
            default:
                if (versuch >= _r.Versuche) return null;
                double pickel = wand < _b.EisgeraeteAb ? 0 : drin.Ausstattung[Teil.Eisgeraete]?.Werte.EisAbzug(wand) ?? _b.Punkte.EisOhneGeraete(wand);
                return (_b.Klappt(_r.KletternEis * K(drin, Faehigkeit.Eis) + _r.KletternKraft * K(drin, Faehigkeit.Kraft) - wand + pickel + _r.Dunkel(tiefe) + _r.KletternJeVersuch * versuch), _r.KletternStunden);
        }
    }

    /// <summary>Rutscht er beim Hinausklettern ab, fällt er zurück, je höher er war, desto schlimmer.</summary>
    public Unfallfolge WirfZurueck(double tiefe, Zufall w) { var s = _g.Spaltensturz(Math.Max(_g.SeilTiefe, tiefe * w.Random())); return Treffer.Wirf(s.Tot, s.Schwer, s.Leicht, w); }
}
