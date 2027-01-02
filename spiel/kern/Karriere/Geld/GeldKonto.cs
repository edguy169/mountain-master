using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Geld;

// Das Konto: nachrechnen, buchen, Schulden (P79, P145)
public sealed partial class Geldthema
{
    private readonly List<Buchung> _buchungen = new();

    private void VerbindeKonto()
    {
        Faellig("geld/leer", v =>
        {
            var g = _geld[v.Wer];
            g.LeerNr = 0;
            if (g.SchuldenSeit is null && Kontostand(g) <= 0) { MeldeLeer(v.Wer); BeiGeldmangel(v.Wer, g); }
            if (_geld.Finde(v.Wer) == g) Rechne(v.Wer, g);
        });
        Faellig("geld/stufe", v =>
        {
            // In diesem Land ändern sich Lohn und Preise, oder der Staat zahlt nicht mehr (P160)
            var g = _geld[v.Wer];
            g.StufeNr = 0;
            MerkeStufe(v.Wer, g);
            if (v.Angabe == "staat" && !R.Staatsland(Land(v.Wer), K.Heute.Year)) StaatIstVorbei(v.Wer, g);
            Rechne(v.Wer, g);
        });
    }

    private void MerkeStufe(int wer, Geldstand g)
    {
        K.Vormerkliste.Streiche(g.StufeNr);
        string land = Land(wer);
        g.StufeNr = R.NaechsteAenderung(land, K.Heute.Year) is { } j ? Merke(new DateOnly(j, 1, 1), "geld/stufe", wer, 0, R.Staatsland(land, K.Heute.Year) ? "staat" : "") : 0;
    }

    // ---- Nachrechnen ---------------------------------------------------------------------------------------------------------------

    private int Kontostand(Geldstand g) => g.Stand + (int)(g.Summe * ((K.Heute.DayNumber - g.Seit.DayNumber) / Geldregeln.TageImMonat));
    public int Konto(int wer) => Kontostand(_geld[wer]);

    /// <summary>Rechnet bis heute ab und bestimmt neu, was ab jetzt im Monat übrig bleibt. Nach allem, was Einnahmen oder Kosten ändert.</summary>
    private void Rechne(int wer, Geldstand g)
    {
        int vorher = Kontostand(g);
        (g.Stand, g.Seit) = (vorher, K.Heute);
        g.Summe = IstSpieler(wer) ? 0 : (int)Math.Round(Ueberschuss(wer, g));
        Schulden(wer, g);
        K.Vormerkliste.Streiche(g.LeerNr);
        g.LeerNr = 0;
        // Wer jeden Monat weniger hat, wird irgendwann blank. Auf diesen Tag kommt eine Vormerkung, dann muss niemand nachsehen
        if (g.Summe < 0 && g.Stand >= 0) g.LeerNr = Merke(K.Heute.AddDays(Math.Min(36500, 1 + (int)Math.Ceiling(g.Stand / (double)-g.Summe * Geldregeln.TageImMonat))), "geld/leer", wer);
        else if (g.Summe > 0 && g.Stand < 0) g.LeerNr = Merke(K.Heute.AddDays(Math.Min(36500, 1 + (int)Math.Ceiling(-g.Stand / (double)g.Summe * Geldregeln.TageImMonat))), "geld/leer", wer);
    }

    private void Buche(int wer, int betrag, string was)
    {
        if (betrag == 0) return;
        var g = _geld[wer];
        int vorher = Kontostand(g);
        (g.Stand, g.Seit) = (vorher + betrag, K.Heute);
        if (IstSpieler(wer)) { _buchungen.Add(new Buchung(K.Heute, was, betrag)); if (!_imMonat) Schulden(wer, g); if (g.Stand <= 0 && vorher > 0) MeldeLeer(wer); return; }
        if (g.Stand <= 0 && vorher > 0) MeldeLeer(wer);
        Rechne(wer, g);
    }

    private void MeldeLeer(int wer) { Melde(new GeldAus(wer)); if (IstSpieler(wer)) K.Halte(Anhaltegrund.GeldAus, wer); }

    /// <summary>Solange der Monat abgerechnet wird, bleibt es dabei, ob er Schulden hat. Sonst löscht der Lohn sie für einen Augenblick, und er isst normal (REDWM 10).</summary>
    private bool _imMonat;
    /// <summary>Beginnt oder beendet die Zeit mit Schulden. Solange sie offen sind, lebt er sparsam.</summary>
    private void Schulden(int wer, Geldstand g)
    {
        if (g.Stand < 0 && g.SchuldenSeit is null)
        {
            g.SchuldenSeit = K.Heute;
            SchuldenBeginnen(wer);
            if (!IstSpieler(wer)) g.Summe = (int)Math.Round(Ueberschuss(wer, g));
        }
        else if (g.Stand >= 0 && g.SchuldenSeit is not null)
        {
            g.SchuldenSeit = null;
            if (!IstSpieler(wer)) g.Summe = (int)Math.Round(Ueberschuss(wer, g));
        }
    }
    partial void SchuldenBeginnen(int wer);

    // ---- Zahlen und bekommen ---------------------------------------------------------------------------------------------------------

    public bool Zahle(int wer, int betrag, Zahlgrund wofuer)
    {
        if (betrag < 0) throw new ArgumentOutOfRangeException(nameof(betrag));
        // Auf einer Fahrt zahlt zuerst der Expeditionstopf. Reicht das Geld nicht, bleibt alles, wie es war
        var topf = AusTopfErlaubt(wofuer) && K.Fahrten.Laufende(wer) is { } f ? _kassen.GetValueOrDefault(f.Nr) : null;
        int davon = topf is null ? 0 : Math.Min(betrag, topf.TopfFuer(wer));
        if (Konto(wer) < betrag - davon && betrag > davon) return false;
        if (davon > 0) topf!.Nimm(wer, davon);
        Buche(wer, davon - betrag, wofuer.ToString());
        return true;
    }

    public void Muss(int wer, int betrag, Zahlgrund wofuer)
    {
        if (betrag < 0) throw new ArgumentOutOfRangeException(nameof(betrag));
        Buche(wer, -betrag, wofuer.ToString());
    }

    public void Bekomme(int wer, int betrag, Einnahme woher)
    {
        if (betrag < 0) throw new ArgumentOutOfRangeException(nameof(betrag));
        if (woher is Einnahme.Buch or Einnahme.Vortrag or Einnahme.Film or Einnahme.Presse or Einnahme.Werbung or Einnahme.Firma or Einnahme.Foerderer) _geld[wer].KletterNeu += betrag;
        Buche(wer, betrag, woher.ToString());
    }

    public IReadOnlyList<Buchung> Buchungen(int wer) => IstSpieler(wer) ? _buchungen : Array.Empty<Buchung>();

    /// <summary>Der Monat des Spielers: Lohn und alle laufenden Kosten, jede einzeln (P145).</summary>
    private void SpielerMonat(int jahr, int monat)
    {
        int ich = K.Spieler;
        var g = _geld[ich];
        _buchungen.RemoveAll(b => b.Tag < K.Heute.AddYears(-2));
        _imMonat = true;
        Buche(ich, (int)Math.Round(LohnFuer(ich, g, jahr, monat) + g.LohnVor), nameof(Einnahme.Lohn));
        (g.LohnVor, g.LohnBis) = (0, new DateOnly(jahr, monat, 1).AddMonths(1).AddDays(-1));
        g.Gefuehrt = 0;
        SpielerKosten(ich, g, jahr, monat);
        _imMonat = false; Schulden(ich, g);
        // Der Monat in zwei Zahlen (P77). Gezählt wird, was seit dem letzten Monatsanfang gebucht wurde
        var seit = K.Heute.AddMonths(-1); int ein = 0, aus = 0, stand = Kontostand(g);
        foreach (var b in _buchungen) if (b.Tag > seit) { if (b.Betrag > 0) ein += b.Betrag; else aus -= b.Betrag; }
        K.Rueckblick.Trage(Rueckblickteil.Geld, TextRef.Von(stand < 0 ? "karriere_rueckblick.schulden" : "karriere_rueckblick.geld", ("ein", ein), ("aus", aus), ("stand", Math.Abs(stand))));
        SorgenDesSpielers(ich, g);
    }
    partial void SpielerKosten(int ich, Geldstand g, int jahr, int monat);

    protected override void Schreibe(JsonObject teil)
    {
        if (_spieltSeit != Karriereangaben.Beginn) teil["spielt_seit"] = _spieltSeit.DayNumber;
        if (_buchungen.Count > 0) teil["buchungen"] = new JsonArray(_buchungen.SelectMany(b => new JsonNode?[] { b.Tag.DayNumber, b.Was, b.Betrag }).ToArray());
        if (_kassen.Count > 0) teil["kassen"] = new JsonArray(_kassen.Values.Select(k => (JsonNode?)k.Schreibe()).ToArray());
        SchreibeGeber(teil); SchreibeEreignisse(teil); SchreibeErbe(teil);
    }

    protected override void Lies(JsonObject teil)
    {
        _spieltSeit = teil["spielt_seit"] is { } sp ? DateOnly.FromDayNumber(sp.GetValue<int>()) : Karriereangaben.Beginn;
        _buchungen.Clear();
        if (teil["buchungen"] is JsonArray a) for (int i = 0; i < a.Count; i += 3) _buchungen.Add(new Buchung(DateOnly.FromDayNumber(a[i]!.GetValue<int>()), a[i + 1]!.GetValue<string>(), a[i + 2]!.GetValue<int>()));
        _kassen.Clear();
        foreach (var n in teil["kassen"]?.AsArray() ?? new JsonArray()) { var k = Fahrtkasse.Lies(n!); _kassen.Add(k.Nr, k); }
        LiesGeber(teil); LiesEreignisse(teil); LiesErbe(teil);
    }
    partial void SchreibeEreignisse(JsonObject teil); partial void LiesEreignisse(JsonObject teil);
    partial void SchreibeGeber(JsonObject teil);
    partial void LiesGeber(JsonObject teil);
}
