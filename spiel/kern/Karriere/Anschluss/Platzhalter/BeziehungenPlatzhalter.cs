using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Platzhalter;

/// <summary>Platzhalter für Thema 3. Die Paare von 1963 (P203) und wer zusammen auf Fahrt war, sonst überall der Grundwert 50. Partner und Kinder sind fest ausgelost.</summary>
public class BeziehungenPlatzhalter : Thema, IBeziehungen
{
    public override string Kennung => "beziehungen";

    /// <summary>So viele kennt hier jeder höchstens, die ältesten fallen heraus. Die echte Grenze gehört zu WM2.2.</summary>
    private const int Hoechstens = 30;
    private const double Grundwert = 50, FesterPartnerAb = 70;

    private sealed class Bekannter { public int Wer; public double Vertrauen = Grundwert, Sympathie = Grundwert; }
    private Angaben<List<Bekannter>> _kennt = null!;

    protected override void Verbinde()
    {
        _kennt = NeueAngaben("kennt", (List<Bekannter> l) => new JsonArray(l.SelectMany(b => new JsonNode?[] { b.Wer, b.Vertrauen, b.Sympathie }).ToArray()),
            n => n.AsArray().Chunk(3).Select(t => new Bekannter { Wer = t[0]!.GetValue<int>(), Vertrauen = t[1]!.GetValue<double>(), Sympathie = t[2]!.GetValue<double>() }).ToList());
        Auf<VomBergZurueck>(m =>
        {
            var l = m.Fahrt.Leute.Where(K.Bestand.Lebt).ToArray();
            for (int i = 0; i < l.Length; i++) for (int j = i + 1; j < l.Length; j++) LerntKennen(l[i], l[j], Kennenlernort.Tour);
        });
        Auf<Gestorben>(m => _kennt.Entferne(m.Wer));
        K.Kalender.Biete("familie", t => ZeitZusammen(t.Wer, t.Anteil));
        K.Kalender.Biete("freunde", t => ZeitZusammen(t.Wer, t.Anteil));
    }

    protected override void NeueWelt()
    {
        var nr = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var p in K.Bestand.Lebende) nr.TryAdd(p.Name, p.Nummer);
        foreach (var p in K.Regeln.Daten["beziehungen_1963"].GetProperty("paare").EnumerateArray())
        {
            if (!nr.TryGetValue(p.GetProperty("a").GetString()!, out int a) || !nr.TryGetValue(p.GetProperty("b").GetString()!, out int b)) continue;
            Setze(a, b, p.GetProperty("a_zu_b")[0].GetDouble(), p.GetProperty("a_zu_b")[1].GetDouble());
            Setze(b, a, p.GetProperty("b_zu_a")[0].GetDouble(), p.GetProperty("b_zu_a")[1].GetDouble());
            // ANNAHME: Wer 1963 beiderseits eng befreundet ist (Vertrauen und Sympathie ab 70, wie ein fester Partner nach P204), gilt gleich als fester Seilpartner
            if (Math.Min(Math.Min(Vertrauen(a, b), Sympathie(a, b)), Math.Min(Vertrauen(b, a), Sympathie(b, a))) >= FesterPartnerAb) K.Kern.Seilpartner.BeginneFest(a, b);
        }
    }

    private Bekannter? Suche(int wer, int zu) { if (_kennt.Finde(wer) is { } l) foreach (var b in l) if (b.Wer == zu) return b; return null; }

    private void Setze(int wer, int zu, double vertrauen, double sympathie)
    {
        if (_kennt.Finde(wer) is not { } l) _kennt[wer] = l = new();
        if (Suche(wer, zu) is not { } b) { if (l.Count >= Hoechstens) l.RemoveAt(0); l.Add(b = new Bekannter { Wer = zu }); }
        (b.Vertrauen, b.Sympathie) = (Math.Clamp(vertrauen, 0, 100), Math.Clamp(sympathie, 0, 100));
    }

    public virtual double Vertrauen(int wer, int zu) => Suche(wer, zu)?.Vertrauen ?? Grundwert;
    public virtual double Sympathie(int wer, int zu) => Suche(wer, zu)?.Sympathie ?? Grundwert;
    public virtual bool Kennt(int wer, int zu) => Suche(wer, zu) is not null;
    public virtual IReadOnlyList<int> Bekannte(int wer) => _kennt.Finde(wer) is { } l ? l.Select(b => b.Wer).Where(K.Bestand.Lebt).Order().ToArray() : Array.Empty<int>();
    public virtual bool HatPartner(int wer) => K.Bestand.Alter(wer) >= 25 && Fest("partner", wer) < .7;
    public virtual int Kinder(int wer) => HatPartner(wer) && K.Bestand.Alter(wer) is >= 28 and <= 50 ? (int)(Fest("kinder", wer) * 4) : 0;
    public virtual Familienantwort WasSagtDieFamilie(int wer, string ziel, DateOnly von, DateOnly bis) =>
        !HatPartner(wer) ? Familienantwort.KeinPartner : bis.DayNumber - von.DayNumber > 60 && Fest("familie", wer, von) < .3 ? Familienantwort.Ungern : Familienantwort.Einverstanden;
    public virtual int? Mentor(int wer) => null;

    public virtual void LerntKennen(int a, int b, Kennenlernort wo)
    {
        if (a == b || Kennt(a, b) && Kennt(b, a)) return;
        if (!Kennt(a, b)) Setze(a, b, Grundwert, Grundwert);
        if (!Kennt(b, a)) Setze(b, a, Grundwert, Grundwert);
        Melde(new Kennengelernt(a, b, wo));
    }

    public virtual void Aendere(int wer, int zu, double vertrauen, double sympathie) => Setze(wer, zu, Vertrauen(wer, zu) + vertrauen, Sympathie(wer, zu) + sympathie);
    public virtual void ZeitZusammen(int wer, double tage) { }
}
