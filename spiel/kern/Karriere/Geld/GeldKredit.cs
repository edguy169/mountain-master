using MountainMaster.Kern.Notfall;

namespace MountainMaster.Kern.Karriere.Geld;

// Kredit (P138, P220), Alpenverein, Versicherung und die Rechnung nach einer Rettung (P151)
public sealed partial class Geldthema
{
    private double Rest(int wer, Kredit k) => R.Restschuld(k.Betrag, k.Jahre, IstSpieler(wer) ? k.Bezahlt : Monate(k.Seit, K.Heute));
    private static int Monate(DateOnly von, DateOnly bis) => Math.Max(0, (bis.Year - von.Year) * 12 + bis.Month - von.Month - (bis.Day < von.Day ? 1 : 0));

    /// <summary>Was bei der Bank als Monatslohn zählt: alle Einnahmen der letzten zwölf Monate und der Name. Geliehenes, Verkauftes und Expeditionsgeld zählen nicht.</summary>
    private double Banklohn(int wer, Geldstand g)
    {
        double lohn;
        if (IstSpieler(wer))
        {
            var ab = K.Heute.AddMonths(-12);
            lohn = 0;
            foreach (var b in _buchungen) if (b.Tag > ab && b.Was is nameof(Einnahme.Lohn) or nameof(Einnahme.Fuehren) or nameof(Einnahme.Buch) or nameof(Einnahme.Vortrag) or nameof(Einnahme.Film) or nameof(Einnahme.Presse) or nameof(Einnahme.Werbung) or nameof(Einnahme.Firma) or nameof(Einnahme.Foerderer) && b.Tag > ab) lohn += b.Betrag;
            lohn = Math.Max(0, lohn) / 12;
        }
        else lohn = Grundlohn(wer, g) + FixumImMonat(wer) + g.KletterJahr / 12.0;
        return lohn + R.PromiAnteil(K.Ruhm.Ruhm(wer));
    }

    /// <summary>Alle Raten zusammen dürfen höchstens ein Viertel vom Monatslohn sein. Was durch Besitz gedeckt ist, zählt nicht mit.</summary>
    private int LohnTeil(int wer, Geldstand g, int jahre)
    {
        double raten = g.Kredite.Sum(k => k.Betrag == 0 ? 0 : k.Rate * (1 - k.BesitzTeil / (double)k.Betrag));
        return (int)Math.Max(0, (Banklohn(wer, g) * R.RatenAnteil - raten) * R.JeRate(jahre));
    }

    private int BesitzTeil(int wer, Geldstand g, int jahre)
    {
        var b = R.D.GetProperty("kredit").GetProperty("besitz");
        double wohnung = g.Eigen * b.GetProperty("wohnung").GetDouble() - g.Kredite.Where(k => k.Wohnung).Sum(k => Rest(wer, k));
        double auto = jahre > b.GetProperty("fahrzeug_hoechstens_jahre").GetInt32() ? 0 : R.Fahrzeugpreis(g.Fahrzeug) * b.GetProperty("fahrzeug").GetDouble();
        double weg = g.Kredite.Where(k => !k.Wohnung && k.Betrag > 0).Sum(k => Rest(wer, k) * k.BesitzTeil / k.Betrag);
        return (int)Math.Max(0, Math.Max(0, wohnung) + auto - weg);
    }

    public IReadOnlyList<Kreditangebot> Kreditrahmen(int wer)
    {
        var g = _geld[wer];
        if (g.RatenSeit is not null || !IstSpieler(wer) && g.Kredite.Count > 0 && g.SchuldenSeit is not null || K.Bestand.Alter(wer) < 18) return Array.Empty<Kreditangebot>();
        return R.Laufzeiten.Where(j => j <= 5 || g.Eigen > 0).Select(j => new Kreditangebot(j, R.Zins(j), LohnTeil(wer, g, j), BesitzTeil(wer, g, j))).ToArray();
    }

    public int TrautSichKredit(int wer, bool traum)
    {
        // Mit gemeinsamem Konto entscheidet er das nicht allein (P259, Anfrage 38)
        if (K.Beziehungen.GeldGrenze(wer, traum) < (int)Geldstufe.Kredit) return 0;
        var a = Kreditrahmen(wer).FirstOrDefault(x => x.Jahre == 5);
        return a is null ? 0 : (int)(a.Hoechstens * R.TrautSich(Wer(wer), traum));
    }

    public bool NimmKredit(int wer, int betrag, int jahre)
    {
        var g = _geld[wer];
        if (betrag <= 0 || Kreditrahmen(wer).FirstOrDefault(x => x.Jahre == jahre) is not { } a || betrag > a.Hoechstens) return false;
        g.Kredite.Add(new Kredit { Betrag = betrag, Jahre = jahre, Rate = R.Rate(betrag, jahre), Seit = K.Heute, BesitzTeil = Math.Min(betrag, a.BesitzTeil) });
        Merke(K.Heute.AddYears(jahre), "geld/kredit", wer);
        Buche(wer, betrag, nameof(Einnahme.Kredit));
        Rechne(wer, g);
        return true;
    }

    /// <summary>Beim Spieler jede Rate einzeln. Reicht das Geld nicht, bleibt sie offen und wird zuerst nachgezahlt.</summary>
    private void ZahleRaten(int ich, Geldstand g)
    {
        if (g.RatenOffen > 0 && g.Stand > 0) { int n = Math.Min(g.RatenOffen, g.Stand); Buche(ich, -n, nameof(Zahlgrund.Kreditrate)); if ((g.RatenOffen -= n) == 0) g.RatenSeit = null; }
        foreach (var k in g.Kredite)
        {
            k.Bezahlt++;
            if (g.Stand >= k.Rate) Buche(ich, -k.Rate, nameof(Zahlgrund.Kreditrate));
            else { g.RatenOffen += k.Rate; g.RatenSeit ??= K.Heute; }
        }
        g.Kredite.RemoveAll(k => k.Bezahlt >= 12 * k.Jahre);
        if (g.RatenSeit is not { } seit || seit.AddMonths(R.D.GetProperty("kredit").GetProperty("pfaenden_nach_monaten").GetInt32()) > K.Heute) return;
        // Zwölf Monate am Stück offen: erst das Auto, dann die Wohnung (P138)
        if (g.Fahrzeug != Fahrzeug.Keins) { VerkaufeFahrzeug(ich); Sage("auto_weg"); }
        else if (g.Eigen > 0) { VerkaufeEigenes(ich, g); SetzeWohnung(ich, g, Wohnung.Klein, 0, true); }
        if (g.Stand > 0 && g.RatenOffen > 0) { int n = Math.Min(g.RatenOffen, g.Stand); Buche(ich, -n, nameof(Zahlgrund.Kreditrate)); if ((g.RatenOffen -= n) == 0) g.RatenSeit = null; }
    }

    // ---- Kaufen mit Kredit ------------------------------------------------------------------------------------------------------------

    /// <summary>So viel leiht die Bank für diese Wohnung: höchstens 80 % und was der Lohn trägt. Bei Paaren zählt, was beide verdienen.</summary>
    private int BesterKredit(int wer, Geldstand g, Wohnung w) => g.RatenSeit is not null ? 0 : Math.Min((int)(Preis(wer, w) * R.D.GetProperty("kredit").GetProperty("kauf_hoechstens").GetDouble()), LohnTeil(wer, g, 25));

    public int Kaufpreis(int wer, Wohnung w) => Preis(wer, w);
    public int Kaufkredit(int wer, Wohnung w) => BesterKredit(wer, _geld[wer], w);
    public Wohnung? KannKaufen(int wer)
    {
        var g = _geld[wer];
        if (g.Eigen > 0 || R.Staatsland(Land(wer), K.Heute.Year) || K.Bestand.Alter(wer) < 18) return null;        // ANNAHME: Im Staatsland gibt es nichts zu kaufen
        int umzug = R.UmzugImOrt(g.Wohnung, R.Lebenskosten(Land(wer), K.Heute.Year));
        for (var w = Wohnung.Haus; w >= Max(Wohnung.Klein, R.Mindestens(K.Beziehungen.Kinder(wer))); w--)
        {
            int kredit = BesterKredit(wer, g, w);
            if (Konto(wer) >= Preis(wer, w) - kredit + umzug) return w;
        }
        return null;
    }

    // ---- Absicherung (P151) -------------------------------------------------------------------------------------------------------------

    private bool SichertSichAb(Kletterer k) { foreach (var z in R.D.GetProperty("rettung").GetProperty("andere_mit").EnumerateArray()) if (R.Hat(k, z.GetString()!)) return true; return false; }
    private static bool InDenAlpen(string land) => land is "Deutschland" or "Österreich" or "Schweiz" or "Italien" or "Frankreich" or "Slowenien";

    public void SetzeAlpenverein(int wer, bool mitglied)
    {
        var g = _geld[wer];
        if (g.Alpenverein == mitglied) return;
        g.Alpenverein = mitglied;
        if (mitglied && IstSpieler(wer) && g.VereinBezahlt != K.Heute.Year) { g.VereinBezahlt = K.Heute.Year; Buche(wer, -R.D.GetProperty("rettung").GetProperty("alpenverein_im_jahr").GetInt32(), nameof(Zahlgrund.Versicherung)); }
        Rechne(wer, g);
    }

    private int RettungenZuletzt(Geldstand g) { var ab = K.Heute.AddYears(-R.D.GetProperty("rettung").GetProperty("aufschlag_jahre").GetInt32()); return g.Rettungen.Count(t => t > ab); }

    public Versicherungsauskunft Versicherung(int wer, string ziel, int schwersteStelle, bool allein, bool winter, DateOnly tag, bool ohneSeil = false)
    {
        var v = K.Regeln.Daten["rettung_regionen"].GetProperty("versicherung");
        var b = K.Regeln.Berge[ziel];
        var g = _geld[wer];
        double h = b.Hoehe <= 5000 ? v.GetProperty("hoehe").GetProperty("bis_5000").GetDouble() : b.Hoehe <= 7000 ? v.GetProperty("hoehe").GetProperty("bis_7000").GetDouble() : v.GetProperty("hoehe").GetProperty("darueber").GetDouble();
        var st = v.GetProperty("schwerste_stelle");
        double s = st.GetProperty(schwersteStelle <= 5 ? "bis_5" : schwersteStelle == 6 ? "6" : schwersteStelle == 7 ? "7" : "ab_8").GetDouble();
        double risiko = h * s * (allein ? v.GetProperty("allein").GetDouble() : 1) * (winter ? v.GetProperty("winter").GetDouble() : 1);
        Versicherungsauskunft Nein(Versicherungsnein n) => new(n, 0, risiko);
        int rettungen = RettungenZuletzt(g);
        if (ohneSeil && allein) return Nein(Versicherungsnein.OhneSeil);
        if (rettungen >= R.D.GetProperty("rettung").GetProperty("schluss_nach").GetInt32()) return Nein(Versicherungsnein.ZuVieleRettungen);
        if (K.Zeit.Sicherheit(ziel, tag) == Unsicherheit.Krieg) return Nein(Versicherungsnein.Kriegsgebiet);      // Anfrage 20
        if (Hilfe(b, tag.Year) == Rettungsstufe.Niemand) return Nein(Versicherungsnein.NiemandKommt);
        if (risiko > v.GetProperty("grenze_risiko").GetDouble()) return Nein(Versicherungsnein.ZuGefaehrlich);
        double preis = v.GetProperty("grundpreis_m_je_person_und_monat").GetDouble() * risiko * R.Ortsfaktor(b.Gebiet) * Math.Pow(1 + R.D.GetProperty("rettung").GetProperty("aufschlag_je_rettung").GetDouble(), rettungen);
        return new Versicherungsauskunft(Versicherungsnein.Keins, (int)Math.Round(preis, MidpointRounding.AwayFromZero), risiko);
    }

    private Rettungsstufe Hilfe(Berginfo b, int jahr) { var n = K.Kern.Notfallregeln; return n.Dienst(n.Region(b.Gebiet), jahr).Stufe; }

    public bool Versichere(int wer, int fahrtNr, int schwersteStelle, bool allein, bool winter)
    {
        var g = _geld[wer];
        if (K.Fahrten.Finde(fahrtNr) is not { } f || !f.Leute.Contains(wer) || g.Versichert.Contains(fahrtNr)) return false;
        var a = Versicherung(wer, f.Ziel, schwersteStelle, allein, winter, f.Abreise);
        if (a.Nein != Versicherungsnein.Keins) return false;
        int monate = Math.Max(1, (int)Math.Ceiling((f.Rueckkehr.DayNumber - f.Abreise.DayNumber) / Geldregeln.TageImMonat));
        if (!Zahle(wer, a.ImMonat * monate, Zahlgrund.Versicherung)) return false;
        g.Versichert.RemoveAll(n => K.Fahrten.Finde(n) is null);
        g.Versichert.Add(fahrtNr);
        return true;
    }

    public void BezahleRettung(IReadOnlyList<int> gerettet, string ziel, int kosten, bool geschwindelt = false)
    {
        var b = K.Regeln.Berge[ziel];
        bool alpen = K.Kern.Notfallregeln.Region(b.Gebiet) == "Alpen";
        var leute = gerettet.Where(w => _geld.Finde(w) is not null).ToArray();
        foreach (int w in leute)
        {
            var g = _geld[w];
            int teil = (int)Math.Round(kosten / (double)leute.Length);
            if (alpen && g.Alpenverein && g.AlpenvereinJahr != K.Heute.Year) { g.AlpenvereinJahr = K.Heute.Year; continue; }      // eine im Jahr, egal was man geklettert ist
            if (!geschwindelt && K.Zeit.Sicherheit(ziel, K.Heute) != Unsicherheit.Krieg && K.Fahrten.Laufende(w) is { } f && g.Versichert.Contains(f.Nr))
            {
                g.Rettungen.RemoveAll(t => t <= K.Heute.AddYears(-5));
                g.Rettungen.Add(K.Heute);
                continue;
            }
            Muss(w, teil, Zahlgrund.Rettung);
        }
    }
}
