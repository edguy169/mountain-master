using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Platzhalter;

/// <summary>Platzhalter für Thema 6. Jeder hat einen Beruf und den Lohn seines Landes (P79, P160), ein Sechstel davon bleibt übrig. Urlaub gibt es immer, unbezahlt. Ausrüstung ist da.</summary>
public class GeldPlatzhalter : Thema, IGeld
{
    public override string Kennung => "geld";

    private const double TageImMonat = 365.25 / 12, ArbeitstageImMonat = 21.7;
    private sealed class Geldstand { public string Beruf = "UNEMPLOYED"; public int Stand; public DateOnly Seit; public List<(DateOnly Von, DateOnly Bis)> Frei = new(); }
    private Angaben<Geldstand> _geld = null!;
    private (string[] Beruf, double[] Gewicht) _berufe;
    private int[] _jahre = Array.Empty<int>();

    protected override void Verbinde()
    {
        _geld = NeueAngaben("konto", (Geldstand g) =>
        {
            var a = new JsonArray(g.Beruf, g.Stand, g.Seit.DayNumber);
            foreach (var (von, bis) in g.Frei) { a.Add(von.DayNumber); a.Add(bis.DayNumber); }
            return a;
        }, n =>
        {
            var a = n.AsArray();
            var g = new Geldstand { Beruf = a[0]!.GetValue<string>(), Stand = a[1]!.GetValue<int>(), Seit = DateOnly.FromDayNumber(a[2]!.GetValue<int>()) };
            for (int i = 3; i < a.Count; i += 2) g.Frei.Add((DateOnly.FromDayNumber(a[i]!.GetValue<int>()), DateOnly.FromDayNumber(a[i + 1]!.GetValue<int>())));
            return g;
        });
        var kuerzel = K.Regeln.Daten["kuerzel"].GetProperty("berufe");
        var je = K.Regeln.Daten["bedeutung_des_kletterns"].GetProperty("bedeutung").GetProperty("berufe").GetProperty("je_100").GetProperty("1963").GetProperty("hobby").EnumerateObject()
            .Where(p => kuerzel.TryGetProperty(p.Name, out _)).Select(p => (kuerzel.GetProperty(p.Name).GetString()!, p.Value.GetDouble())).ToArray();
        _berufe = (je.Select(p => p.Item1).ToArray(), je.Select(p => p.Item2).ToArray());
        _jahre = K.Regeln.Daten["lohn_und_leben"].GetProperty("jahre").EnumerateArray().Select(j => j.GetInt32()).ToArray();
        Auf<Gestorben>(m => _geld.Entferne(m.Wer));
        K.Kalender.Biete("arbeit", t => Bekomme(t.Wer, (int)Math.Round(Lohn(t.Wer) / ArbeitstageImMonat * t.Anteil), Einnahme.Lohn));
    }

    protected override void Kommt(Mensch p)
    {
        string beruf = K.Regeln.Figuren.TryGetValue(p.Name, out var f) ? f.GetProperty("job_id").GetString()! : Wuerfel.Choices(_berufe.Beruf, _berufe.Gewicht)[0];
        _geld[p.Nummer] = new Geldstand { Beruf = beruf, Seit = K.Heute };
        _geld[p.Nummer].Stand = Lohn(p.Nummer) * 3;
    }

    public virtual string Beruf(int wer) => _geld[wer].Beruf;

    public virtual bool Arbeitet(int wer, DateOnly tag)
    {
        int frei = K.Regeln.Beruf(Beruf(wer)).FreieTage;
        if (frei >= 7 || tag.DayOfWeek == DayOfWeek.Sunday || frei >= 2 && tag.DayOfWeek == DayOfWeek.Saturday) return false;
        return !(K.Leute.KrankBis(wer) > tag) && !_geld[wer].Frei.Any(u => u.Von <= tag && tag <= u.Bis);
    }

    public virtual int Lohn(int wer)
    {
        var d = K.Regeln.Daten["lohn_und_leben"];
        int stelle = Math.Max(0, Array.FindLastIndex(_jahre, j => j <= K.Heute.Year));
        var stufe = d.GetProperty("stufen").GetProperty(d.GetProperty("laender").GetProperty(K.Regeln.LandDeutsch(K.Bestand[wer].Kletterer.Land))[stelle].GetString()!);
        // Im Staatsland bekommen alle dasselbe. Bergführer zählen hier wie zwölf Tage zu 100 M, Profis, Studenten und Leute ohne Arbeit leben von 300 M
        if (stufe.TryGetProperty("gehalt_m_im_monat", out var fest)) return fest.GetInt32();
        string b = Beruf(wer);
        int m = b == "MOUNTAIN_GUIDE" ? 1200 : K.Regeln.Beruf(b).Lohn is > 0 and var l ? l : 300;
        return (int)Math.Round(m * stufe.GetProperty("lohn").GetDouble());
    }

    public virtual int Ueberschuss(int wer) => Lohn(wer) / 6;
    public virtual int Konto(int wer) { var g = _geld[wer]; return g.Stand + (int)(Ueberschuss(wer) * ((K.Heute.DayNumber - g.Seit.DayNumber) / TageImMonat)); }

    public virtual Urlaubsauskunft Urlaub(int wer, DateOnly von, DateOnly bis)
    {
        int tage = 0;
        for (var t = von; t <= bis; t = t.AddDays(1)) if (Arbeitet(wer, t)) tage++;
        return new Urlaubsauskunft(true, (int)Math.Round(tage * Lohn(wer) / ArbeitstageImMonat), false);
    }

    public virtual bool Hat(int wer, string teil, string ziel = "") => true;
    public virtual int FehlendeAusruestung(int wer, string ziel, Fahrtart art) => 0;

    public virtual bool Zahle(int wer, int betrag, Zahlgrund wofuer)
    {
        if (betrag < 0) throw new ArgumentOutOfRangeException(nameof(betrag));
        int da = Konto(wer);
        if (da < betrag) return false;
        Buche(wer, da - betrag);
        if (da == betrag && betrag > 0) { Melde(new GeldAus(wer)); if (wer == K.Spieler) K.Halte(Anhaltegrund.GeldAus, wer); }
        return true;
    }

    public virtual void Bekomme(int wer, int betrag, Einnahme woher) => Buche(wer, Konto(wer) + betrag);
    private void Buche(int wer, int stand) { var g = _geld[wer]; (g.Stand, g.Seit) = (stand, K.Heute); }

    public virtual bool NimmFrei(int wer, DateOnly von, DateOnly bis)
    {
        var u = Urlaub(wer, von, bis);
        var g = _geld[wer];
        g.Frei.RemoveAll(x => x.Bis < K.Heute);
        g.Frei.Add((von, bis));
        Buche(wer, Konto(wer) - u.VerlorenerLohn);
        return true;
    }
}
