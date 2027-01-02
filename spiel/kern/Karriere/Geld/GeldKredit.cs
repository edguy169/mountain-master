using System.Text.Json.Nodes;
using MountainMaster.Kern.Notfall;

namespace MountainMaster.Kern.Karriere.Geld;

// Kredit (P138, P220), Alpenverein, Versicherung und die Rechnung nach einer Rettung (P151)
public sealed partial class Geldthema
{
    private double Rest(int wer, Kredit k) => R.Restschuld(k.Betrag, k.Jahre, Abbezahlt(wer, k));
    /// <summary>So viele Raten sind weg. Beim Spieler wird jede gezählt, bei allen anderen läuft der Kredit Monat für Monat ab.</summary>
    private int Abbezahlt(int wer, Kredit k) => IstSpieler(wer) ? k.Bezahlt : Monate(k.Seit, K.Heute);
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
            // Für die Monate, von denen es keine Buchungen gibt, zählt der heutige Lohn, wie bei allen anderen (REDWM 13)
            int fehlen = 12 - Math.Min(12, Monate(_spieltSeit, K.Heute));
            lohn = (Math.Max(0, lohn) + fehlen * Heute()) / 12;
        }
        else lohn = Heute();
        double Heute() => Grundlohn(wer, g) + FixumImMonat(wer) + g.KletterJahr / 12.0;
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

    /// <summary>Warum die Bank nichts leiht (WM-FUNDE S F29): jung, rueckstand, lohn oder raten.</summary>
    public int Nebenjob(int wer) => _geld[wer].Nebenjob;
    public int Kreditmonate(int betrag, int jahre) => R.Laufmonate(betrag, jahre);
    public string Kreditnein(int wer)
    {
        var g = _geld[wer];
        return K.Bestand.Alter(wer) < 18 ? "jung" : g.RatenSeit is not null ? "rueckstand" : g.Kredite.Any(k => k.Betrag > 0) ? "raten" : "lohn";
    }
    public IReadOnlyList<Kreditangebot> Kreditrahmen(int wer)
    {
        var g = _geld[wer];
        if (g.RatenSeit is not null || K.Bestand.Alter(wer) < 18) return Array.Empty<Kreditangebot>();
        return R.Laufzeiten.Where(j => j <= 5 || g.Eigen > 0).Select(j => new Kreditangebot(j, R.Zins(j), LohnTeil(wer, g, j), BesitzTeil(wer, g, j))).ToArray();
    }

    public int TrautSichKredit(int wer, bool traum)
    {
        // Mit gemeinsamem Konto entscheidet er das nicht allein (P259, Anfrage 38)
        if (K.Beziehungen.GeldGrenze(wer, traum) < (int)Geldstufe.Kredit) return 0;
        var a = Kreditrahmen(wer).FirstOrDefault(x => x.Jahre == 5);
        return a is null ? 0 : (int)(a.Hoechstens * R.TrautSich(Wer(wer), traum));
    }

    /// <summary>Lange Laufzeiten und mehr, als der Lohn allein trägt, gibt es nur, weil ihm etwas gehört.</summary>
    private bool HaftetDasHaus(int wer, Geldstand g, Kreditangebot a, int betrag) => g.Eigen > 0 && (a.Jahre > 5 || betrag > a.LohnTeil);
    private bool GehtEsUmDenTraum(int wer) => K.Planung.Lebenstraum(wer) is { Berg.Length: > 0 } t && K.Fahrten.Von(wer).Any(f => f.Ziel == t.Berg && f.Stand == Fahrtstand.Geplant);
    public (bool Haftet, bool PartnerSagtNein) KreditAufsHaus(int wer, int betrag, int jahre)
    {
        var g = _geld[wer];
        if (Kreditrahmen(wer).FirstOrDefault(x => x.Jahre == jahre) is not { } a || !HaftetDasHaus(wer, g, a, betrag)) return (false, false);
        return (true, K.Beziehungen.GeldGrenze(wer, GehtEsUmDenTraum(wer)) < (int)Geldstufe.KreditAufsHaus);
    }

    public bool NimmKredit(int wer, int betrag, int jahre)
    {
        var g = _geld[wer];
        if (betrag <= 0 || Kreditrahmen(wer).FirstOrDefault(x => x.Jahre == jahre) is not { } a || betrag > a.Hoechstens) return false;
        // Ein Kredit aufs Haus geht nie heimlich (P259, WM-LÜCKEN B12). Er zählt wie der Kaufkredit zum Haus und wird beim Verkauf mit abgelöst
        bool haus = IstSpieler(wer) && HaftetDasHaus(wer, g, a, betrag);
        if (haus && !K.Beziehungen.NimmtGemeinsamesGeld(wer, Geldstufe.KreditAufsHaus, GehtEsUmDenTraum(wer))) return false;
        g.Kredite.Add(new Kredit { Betrag = betrag, Jahre = jahre, Rate = R.Rate(betrag, jahre), Seit = K.Heute, BesitzTeil = Math.Min(betrag, a.BesitzTeil), Wohnung = haus });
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
            k.Bezahlt++; int faellig = k.Betrag > 0 ? R.Faellig(k.Betrag, k.Jahre, k.Bezahlt) : k.Rate;     // Aus alten Spielständen steht kein Betrag da
            if (g.Stand >= faellig) { if (faellig > 0) Buche(ich, -faellig, nameof(Zahlgrund.Kreditrate)); }
            else { g.RatenOffen += faellig; g.RatenSeit ??= K.Heute; }
        }
        g.Kredite.RemoveAll(k => k.Bezahlt >= (k.Betrag > 0 ? R.Laufmonate(k.Betrag, k.Jahre) : 12 * k.Jahre));
        if (g.RatenSeit is not { } seit || seit.AddMonths(R.D.GetProperty("kredit").GetProperty("pfaenden_nach_monaten").GetInt32()) > K.Heute) return;
        // Zwölf Monate am Stück offen: erst das Auto, dann die Wohnung (P138)
        if (g.Fahrzeug != Fahrzeug.Keins) { VerkaufeFahrzeug(ich); Sage("auto_weg"); }
        else if (g.Eigen > 0) { VerkaufeEigenes(ich, g); SetzeWohnung(ich, g, Wohnung.Klein, 0, true); }
        if (g.Stand > 0 && g.RatenOffen > 0) { int n = Math.Min(g.RatenOffen, g.Stand); Buche(ich, -n, nameof(Zahlgrund.Kreditrate)); if ((g.RatenOffen -= n) == 0) g.RatenSeit = null; }
    }

    // ---- Kaufen mit Kredit ------------------------------------------------------------------------------------------------------------

    /// <summary>So viel leiht die Bank für diese Wohnung: höchstens 80 % und was der Lohn trägt. Bei Paaren zählt, was beide verdienen.</summary>
    private int BesterKredit(int wer, Geldstand g, Wohnung w) => g.RatenSeit is not null ? 0 : Math.Min((int)(Preis(wer, w) * R.D.GetProperty("kredit").GetProperty("kauf_hoechstens").GetDouble()), LohnTeil(wer, g, KaufJahre));

    public int Kaufpreis(int wer, Wohnung w) => Preis(wer, w);
    public int Kaufkredit(int wer, Wohnung w) => BesterKredit(wer, _geld[wer], w);
    public Wohnung? KannKaufen(int wer) => KannKaufen(wer, 0);
    public Wohnung? KannKaufen(int wer, int dazu)
    {
        var g = _geld[wer];
        if (g.Eigen > 0 || R.Staatsland(Land(wer), K.Heute.Year) || K.Bestand.Alter(wer) < 18) return null;        // ANNAHME: Im Staatsland gibt es nichts zu kaufen
        int umzug = R.UmzugImOrt(g.Wohnung, R.Lebenskosten(Land(wer), K.Heute.Year));
        for (var w = Wohnung.Haus; w >= Max(Wohnung.Klein, R.Mindestens(K.Beziehungen.Kinder(wer))); w--)
        {
            int kredit = BesterKredit(wer, g, w);
            if (Konto(wer) + dazu >= Preis(wer, w) - kredit + umzug) return w;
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

    public (bool Mitglied, int Beitrag) Alpenverein(int wer) => (_geld[wer].Alpenverein, R.D.GetProperty("rettung").GetProperty("alpenverein_im_jahr").GetInt32());

    /// <summary>Vor der ersten Tour in die Alpen fragt ihn jemand, ob er beitritt (P28, WM-LÜCKEN F20). Die anderen entscheiden selbst.</summary>
    private void FragtVorDenAlpen(Fahrt f)
    {
        if (!K.SpielerLebt || f.Art == Fahrtart.Klettergarten || !f.Leute.Contains(K.Spieler) || K.Kern.Notfallregeln.Region(K.Regeln.Berge[f.Ziel].Gebiet) != "Alpen") return;
        var g = _geld[K.Spieler]; if (g.Alpenverein || g.VereinGefragt || ImKader(K.Spieler)) return; g.VereinGefragt = true;
        Frage("alpenverein", new[] { "verein_ja", "verein_nein" }, "verein_nein", "verein_nein", 30, 0, "", ("m", Alpenverein(K.Spieler).Beitrag));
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

    /// <summary>Was bei der Versicherung stand und was sie gekostet hat (P151).</summary>
    internal sealed record Police(int Fahrt, int Stelle, bool Allein, bool Winter, int Bezahlt)
    {
        public JsonArray Schreibe() => new(Fahrt, Stelle, (Allein ? 1 : 0) + (Winter ? 2 : 0), Bezahlt);
        public static Police Lies(JsonNode n) { int Z(int i) => n[i]!.GetValue<int>(); return new(Z(0), Z(1), (Z(2) & 1) != 0, (Z(2) & 2) != 0, Z(3)); }
    }
    /// <summary>Was sie auf dieser Fahrt wirklich machen, so wie es die Versicherung fragt.</summary>
    private (int Stelle, bool Allein, bool Winter, bool OhneSeil) Angaben(Fahrt f)
    {
        // Am eigenen Berg zählt die Linie, auf der sie wirklich sind
        string route = f.Leute.Contains(K.Spieler) && K.SpielerLebt && K.Seiten.SpieltAmBerg && f.Stand == Fahrtstand.AmBerg && K.Kern.Bergtour?.Verlauf.Ziellinie is { Length: > 0 } hier ? hier : f.Route;
        var (fels, eis) = Schwerste(f.Ziel, route); return (Math.Max(fels, eis), f.Leute.Count == 1, K.Regeln.Jahreszeiten.Winterbegehung(K.Regeln.Berge[f.Ziel].Breite, f.BergAb), f.Stil == Kletterstil.OhneSeil);
    }
    private bool Geschwindelt(Fahrt f, Police p) { var (stelle, allein, winter, ohne) = Angaben(f); return stelle > p.Stelle || allein && !p.Allein || winter && !p.Winter || ohne && allein; }
    private int Versicherungspreis(Fahrt f, int imMonat) => imMonat * Math.Max(1, (int)Math.Ceiling((f.Rueckkehr.DayNumber - f.Abreise.DayNumber) / Geldregeln.TageImMonat));
    private bool VersichereEhrlich(int wer, Fahrt f) { var (stelle, allein, winter, ohne) = Angaben(f); return !(ohne && allein) && Versichere(wer, f.Nr, stelle, allein, winter); }
    /// <summary>Solange niemand abgereist ist, gibt es das Geld für die Versicherung zurück (Frage 3 aus BERICHT_REDWM).</summary>
    private void VersicherungZurueck(Fahrt f, int wer)
    {
        if (_geld.Finde(wer) is not { } g || g.Versichert.Find(p => p.Fahrt == f.Nr) is not { } p) return; g.Versichert.Remove(p); if (f.Abreise >= K.Heute && p.Bezahlt > 0) Buche(wer, p.Bezahlt, nameof(Einnahme.Zurueck));
    }
    /// <summary>Hat sich seit dem Abschluss etwas geändert, sagen die anderen es der Versicherung und schließen neu ab. Der Spieler muss selbst daran denken.</summary>
    private void MeldetAenderung(int wer, Fahrt f) { if (!IstSpieler(wer) && _geld.Finde(wer)?.Versichert.Find(p => p.Fahrt == f.Nr) is { } p && Geschwindelt(f, p)) { VersicherungZurueck(f, wer); VersichereEhrlich(wer, f); } }

    /// <summary>Ist die Fahrt bezahlt, fragt sich auch der Spieler, ob er sich versichert, so wie es die anderen für sich entscheiden. Er darf dabei schwindeln (P151).</summary>
    private void FragtNachVersicherung(Fahrt f)
    {
        int ich = K.Spieler; if (!K.SpielerLebt || f.Art != Fahrtart.Expedition || f.AbreiseNach(K.Heute) < 2 || K.Fragen.Offen.Any(q => q.Art == "geld/versicherung" && q.Zahl == f.Nr)) return;
        var (stelle, allein, winter, ohne) = Angaben(f); var wahr = Versicherung(ich, f.Ziel, stelle, allein, winter, f.Abreise, ohne); var (fels, eis) = Schwerste(f.Ziel, ""); int leicht = Math.Min(stelle, Math.Max(fels, eis)); var falsch = Versicherung(ich, f.Ziel, leicht, false, false, f.Abreise);
        bool geht = wahr.Nein == Versicherungsnein.Keins, luege = falsch.Nein == Versicherungsnein.Keins && (!geht || falsch.ImMonat < wahr.ImMonat); if (!geht && !luege) return;
        var l = new List<string>(); if (geht) l.Add("versichern"); if (luege) l.Add("schwindeln"); l.Add("nicht_versichern"); string warum = geht ? "ja" : "nein_" + wahr.Nein.ToString().ToLowerInvariant();
        Frage("versicherung", l.ToArray(), geht && SichertSichAb(Wer(ich)) ? "versichern" : "nicht_versichern", "nicht_versichern", f.AbreiseNach(K.Heute) - 1 is var bis && bis > 14 ? 14 : bis, f.Nr, warum, ("ziel", K.Regeln.Berge[f.Ziel].Name), ("preis", Versicherungspreis(f, wahr.ImMonat)), ("falsch", Versicherungspreis(f, falsch.ImMonat)));
    }
    private void NachVersicherungsfrage(Karrierefrage q, string w)
    {
        if (w == "nicht_versichern" || K.Fahrten.Finde((int)q.Zahl) is not { Stand: Fahrtstand.Geplant } f) return; int ich = K.Spieler; var (fels, eis) = Schwerste(f.Ziel, "");
        if (!(w == "versichern" ? VersichereEhrlich(ich, f) : Versichere(ich, f.Nr, Math.Min(Angaben(f).Stelle, Math.Max(fels, eis)), false, false))) Sage("versicherung_kein_geld");
    }

    public bool Versichere(int wer, int fahrtNr, int schwersteStelle, bool allein, bool winter)
    {
        var g = _geld[wer];
        if (K.Fahrten.Finde(fahrtNr) is not { } f || !f.Leute.Contains(wer) || g.Versichert.Any(p => p.Fahrt == fahrtNr)) return false;
        var a = Versicherung(wer, f.Ziel, schwersteStelle, allein, winter, f.Abreise);
        if (a.Nein != Versicherungsnein.Keins) return false;
        int preis = Versicherungspreis(f, a.ImMonat), vorher = Kontostand(g);
        if (!Zahle(wer, preis, Zahlgrund.Versicherung)) return false;
        g.Versichert.RemoveAll(p => K.Fahrten.Finde(p.Fahrt) is null);
        g.Versichert.Add(new Police(fahrtNr, schwersteStelle, allein, winter, vorher - Kontostand(g)));      // was aus dem Topf kam, geht beim Absagen mit dem Topf zurück
        return true;
    }

    public bool Versichert(int wer, int fahrtNr) => K.Fahrten.Finde(fahrtNr) is { } f && _geld.Finde(wer)?.Versichert.Find(x => x.Fahrt == fahrtNr) is { } p && !Geschwindelt(f, p) && K.Zeit.Sicherheit(f.Ziel, K.Heute) != Unsicherheit.Krieg;
    public bool ZahltZuhause(int wer, string land, bool europa) => land == "USA" ? Beruf(wer) is var b && !Berufe.OhneDienst(b) && !Berufe.Saison(b) && b != Berufe.Student && Berufe.Teilzeittage(b) == 0 : europa || land is "Kanada" or "Australien" or "Neuseeland" or "Japan" || ImKader(wer);
    public void BezahleKrankenhaus(int wer, int kosten, int tage, int flug, bool versichert)
    {
        if (_geld.Finde(wer) is null || kosten + flug <= 0) return; bool ich = IstSpieler(wer) && K.SpielerLebt; if (ich) Sage(versichert ? "krankenhaus_versichert" : flug > 0 ? "krankenhaus" : "krankenhaus_daheim", ("tage", tage), ("betrag", kosten), ("flug", flug)); if (versichert) return;
        if (kosten > 0) Muss(wer, kosten, Zahlgrund.Rettung); if (flug > 0) Muss(wer, flug, Zahlgrund.Reise);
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
            if (alpen && g.Alpenverein && g.AlpenvereinJahr != K.Heute.Year) { g.AlpenvereinJahr = K.Heute.Year; if (IstSpieler(w) && K.SpielerLebt) Sage("rettung_verein", ("betrag", teil)); continue; }      // eine im Jahr, egal was man geklettert ist
            var p = K.Fahrten.Laufende(w) is { } f ? g.Versichert.Find(x => x.Fahrt == f.Nr) : null; bool falsch = geschwindelt || p is not null && Geschwindelt(K.Fahrten.Laufende(w)!, p), ich = IstSpieler(w) && K.SpielerLebt;
            if (p is not null && !falsch && K.Zeit.Sicherheit(ziel, K.Heute) != Unsicherheit.Krieg)
            {
                if (ich) Sage("versicherung_zahlt", ("betrag", teil));
                g.Rettungen.RemoveAll(t => t <= K.Heute.AddYears(-5));
                g.Rettungen.Add(K.Heute);
                continue;
            }
            if (ich && p is not null) Sage(falsch ? "versicherung_geschwindelt" : "versicherung_krieg", ("betrag", teil));
            if (ich) Sage("rettung_rechnung", ("betrag", teil));
            Muss(w, teil, Zahlgrund.Rettung);
        }
    }
}
