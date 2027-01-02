namespace MountainMaster.Kern.Karriere.Geld;

// Führen als Bergführer (P89, P90)
public sealed partial class Geldthema
{
    private readonly Dictionary<string, List<Berginfo>[]> _fuehrziele = new(StringComparer.Ordinal);

    private void VerbindeFuehren() =>
        Faellig("geld/fuehrertod", v =>
        {
            if (Beruf(v.Wer) == Berufe.Bergfuehrer && K.Fahrten.Lage(v.Wer) == Lebenslage.Zuhause) K.Leute.Stirbt(v.Wer, Todesart.AmBerg, Fuehrt(v.Wer, K.Heute)?.Ziel ?? "", Todesursache.Sturz);
        });

    /// <summary>
    /// Was und wen er an diesem Tag führt. Es kommt fest aus der Welt, dem Menschen und dem Tag, deshalb sieht der Spieler unterwegs dieselbe Führung wie jeder, der später nachfragt.
    /// </summary>
    public Fuehrung? Fuehrt(int wer, DateOnly tag)
    {
        if (Beruf(wer) != Berufe.Bergfuehrer) return null;
        if (!IstSpieler(wer) && !Arbeitet(wer, tag)) return null;
        var d = R.D.GetProperty("bergfuehrer");
        int lang = d.GetProperty("tage_je_fuehrung").GetInt32();
        var von = DateOnly.FromDayNumber(tag.DayNumber / lang * lang);
        double W(string was) => Fest("fuehrung/" + was, wer, von);
        var k = Wer(wer);
        int monat = ImSueden(wer) ? (tag.Month + 5) % 12 + 1 : tag.Month;
        var kunden = new List<string>();
        var r = new Zufall($"{K.Saat}/geld/kunden/{wer}/{von.DayNumber}");
        int wieViele = d.GetProperty("kunden")[0].GetInt32() + (int)(W("kunden") * (d.GetProperty("kunden")[1].GetInt32() - d.GetProperty("kunden")[0].GetInt32() + 1));
        for (int i = 0; i < wieViele; i++) kunden.Add(K.Kern.Anlage.Namen.Wuerfle(r.RandRange(1L << 31), k.Namensliste, r.Random() < .25, tag.Year - 40, k.Land).Ganz);
        if (d.GetProperty("skikurs_monate").EnumerateArray().Any(m => m.GetInt32() == monat) && W("skikurs") < d.GetProperty("skikurs_anteil").GetDouble()) return new Fuehrung(von, lang, "", 0, kunden, 1);
        double wurf = W("schwer"), lw = K.Ruhm.Lebenswerk(wer), bis = 0;
        int stufe = d.GetProperty("leicht_bis").GetInt32();
        foreach (var s in d.GetProperty("schwer").EnumerateArray().Reverse())
        {
            bis += s.GetProperty("anteil").GetDouble();
            if (lw >= s.GetProperty("ab_lebenswerk").GetInt32() && wurf < bis) { stufe = s.GetProperty("stufe").GetInt32(); break; }
        }
        var ziele = Fuehrziele(k.Heimat);
        // Gibt es in der Nähe nichts so Schweres, wird es etwas Leichtes. Ganz ohne Berg in der Nähe übt man im Gelände
        var l = stufe > d.GetProperty("leicht_bis").GetInt32() && ziele[stufe].Count > 0 ? ziele[stufe] : Enumerable.Range(1, d.GetProperty("leicht_bis").GetInt32()).SelectMany(s => ziele[s]).ToList();
        if (l.Count == 0) return new Fuehrung(von, lang, "", 0, kunden, 1);
        var berg = l[Math.Min(l.Count - 1, (int)(W("ziel") * l.Count))];
        int schwer = Array.FindIndex(ziele, z => z.Contains(berg));
        int weniger = d.GetProperty("kunden_punkte_weniger")[0].GetInt32() + (int)(W("koennen") * 2);
        return new Fuehrung(von, lang, berg.Id, schwer, kunden, Math.Max(1, schwer - weniger));
    }

    /// <summary>Alle Ziele bis 250 km vom Wohnort, nach der Stufe ihres leichtesten Wegs von 1 bis 6. Es zählen nur Wege, die es schon vor 1963 gab, die kennt jeder.</summary>
    private List<Berginfo>[] Fuehrziele(string ort)
    {
        if (_fuehrziele.TryGetValue(ort, out var da)) return da;
        var l = Enumerable.Range(0, 7).Select(_ => new List<Berginfo>()).ToArray();
        double km = R.D.GetProperty("bergfuehrer").GetProperty("ziele_bis_km").GetDouble();
        if (R.Lage(ort) is { } hier)
            foreach (var b in K.Regeln.Berge.Alle)
            {
                if (Math.Abs(b.Breite - hier.Breite) > 3 || Geldregeln.Km(hier, (b.Breite, b.Laenge)) > km) continue;
                int leicht = 99;
                foreach (var w in K.Fern.Routen(b.Id)) if (w.Bekannt && w.Jahr < Startregeln.ErstesJahr && !w.InDerWand && !w.OhneGipfel) leicht = Math.Min(leicht, Math.Max(w.Fels, w.Eis));
                if (leicht <= 6) l[Math.Max(1, leicht)].Add(b);
            }
        return _fuehrziele[ort] = l;
    }

    /// <summary>Der Spieler hat heute geführt, so wie es im Wochenplan steht. Bezahlt wird je Tag, egal ob man oben ankommt.</summary>
    private void SpielerFuehrt(Tagesanteil t)
    {
        if (Beruf(t.Wer) != Berufe.Bergfuehrer) return;
        var g = _geld[t.Wer];
        double anteil = Math.Min(t.Anteil, R.Fuehrertage(t.Tag.Month, ImSueden(t.Wer)) - g.Gefuehrt);
        if (anteil <= 0) return;        // mehr Kunden gibt es in diesem Monat nicht
        g.Gefuehrt += anteil;
        K.Leute.HatGearbeitet(t.Wer, Berufe.Bergfuehrer, anteil);
        Bekomme(t.Wer, (int)Math.Round(anteil * R.Tageslohn(Berufe.Bergfuehrer, Land(t.Wer), t.Tag.Year, K.Ruhm.Lebenswerk(t.Wer))), Einnahme.Fuehren);
        if (Fuehrt(t.Wer, t.Tag) is { } f && t.Tag == f.Von.AddDays(f.Tage - 1)) Melde(new Gefuehrt(t.Wer, f));
    }

    /// <summary>Die Führungstage, die in diesem Monat im Wochenplan stehen, mal Tageslohn (WM-FUNDE O F7). Nur der Spieler hat einen Plan.</summary>
    public int? Fuehrlohn(int wer)
    {
        if (!IstSpieler(wer) || Beruf(wer) != Berufe.Bergfuehrer) return null;
        var erster = new DateOnly(K.Heute.Year, K.Heute.Month, 1); double tage = 0;
        for (var t = erster; t.Month == erster.Month; t = t.AddDays(1))
        {
            var p = K.Kalender.Am(t);
            if (p.Erste.Was == "arbeit") tage += p.Zweite is null ? 1 : .5;
            if (p.Zweite?.Was == "arbeit") tage += .5;
        }
        return (int)Math.Round(Math.Min(tage, R.Fuehrertage(K.Heute.Month, ImSueden(wer))) * R.Tageslohn(Berufe.Bergfuehrer, Land(wer), K.Heute.Year, K.Ruhm.Lebenswerk(wer)));
    }

    /// <summary>Nach einem Todesfall ist für diesen Monat Schluss, dafür gilt dieselbe Grenze wie für volle Tage. ANNAHME</summary>
    public void KeineKunden(int fuehrer) { if (_geld.Finde(fuehrer) is { } g) g.Gefuehrt = Math.Max(g.Gefuehrt, R.Fuehrertage(K.Heute.Month, ImSueden(fuehrer))); }

    /// <summary>Wer weit weg vom Spieler führt, hat 0,3 % Todesrisiko im Jahr (P90). Gewürfelt wird am Geburtstag, sterben kann er an einem Tag im Jahr danach.</summary>
    private void Fuehrerrisiko(int wer)
    {
        if (IstSpieler(wer) || Beruf(wer) != Berufe.Bergfuehrer || Fest("fuehrertod", wer, K.Heute) >= R.D.GetProperty("bergfuehrer").GetProperty("tod_im_jahr").GetDouble()) return;
        Merke(K.Heute.AddDays(1 + (int)(Fest("fuehrertod/tag", wer, K.Heute) * 360)), "geld/fuehrertod", wer);
    }
}
