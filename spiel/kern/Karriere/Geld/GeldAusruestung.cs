using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Karriere.Geld;

// Ausrüstung kaufen, benutzen, flicken und verkaufen, dazu Bilder und Bücher vom Berg (P31, P139, P141, P223)
public sealed partial class Geldthema
{
    private static readonly string[] Seiten = { "nord", "ost", "sued", "west" };

    partial void VerbindeAusruestung()
    {
        Auf<JahrBeginnt>(m => { foreach (var t in R.Ausruestung.Teile) foreach (var x in t.Modelle) if (x.KaufbarAb == m.Jahr) Melde(new NeuesModell(t.Id, x.Id)); });
        Faellig("geld/paket", v => { Bekommt(_geld[v.Wer], v.Angabe, (int)v.Zahl, false, false); Melde(new PaketDa(v.Wer, v.Angabe)); });
        Faellig("geld/post", v =>
        {
            _geld[v.Wer].Bilder.Add(v.Angabe);
            int i = v.Angabe.LastIndexOf('|');      // neue Berge haben selbst Striche im Namen
            Melde(new PostVomBerg(v.Wer, v.Angabe[..i], v.Angabe[(i + 1)..], (int)v.Zahl));
        });
        // Bei einem Raub sind Geld und Ausrüstung weg (P76). Das Geld nimmt Thema 1. Was danach vom Berg zurückkommt, gehört ihm nicht mehr
        Auf<Zwischenfall>(m => { if (m.Art == Zwischenfallart.Raub) foreach (int w in m.Fahrt.Leute) if (_geld.Finde(w) is { } g) { g.Sachen.RemoveAll(s => s.Ort.Length == 0); g.ZurueckVon = m.Fahrt.Nr; } });
        Auf<FahrtVorbei>(m => { foreach (int w in m.Fahrt.Leute) if (_geld.Finde(w) is { } g) NutztAb(w, g, m.Fahrt); });
    }

    // ---- Was jemand hat --------------------------------------------------------------------------------------------------------------

    private bool ZuAlt(Stueck s) => s.Gebraucht || K.Heute.Year - s.Gekauft >= R.Ausruestung.Teil(TeilVon(s)).HaeltJahre;
    private string TeilVon(Stueck s) => s.Teil.Length > 0 ? s.Teil : s.Teil = R.TeilVon(s.Modell);
    /// <summary>Nach seiner Zeit ist ein Teil mindestens angeschlagen.</summary>
    private Geraetezustand Zustand(Stueck s) => s.Zustand == Geraetezustand.Gut && ZuAlt(s) ? Geraetezustand.Angeschlagen : s.Zustand;

    /// <summary>Sein bestes Stück davon: das neueste Modell, bei gleichem Modell das bessere.</summary>
    /// <param name="ort">Was dort eingelagert ist, zählt mit. Was woanders liegt, hat er nicht (Merkliste 58).</param>
    private Stueck? Bestes(Geldstand g, string teil, string ort = "")
    {
        Stueck? b = null;
        foreach (var s in g.Sachen)
            if ((s.Ort.Length == 0 || s.Ort == ort) && TeilVon(s) == teil && s.Zustand != Geraetezustand.Kaputt && (b is null || R.Ausruestung.Modell(s.Modell).KaufbarAb is var x && R.Ausruestung.Modell(b.Modell).KaufbarAb is var y && (x > y || x == y && Zustand(s) < Zustand(b)))) b = s;
        return b;
    }

    public bool Hat(int wer, string teil, string ziel = "") => Bestes(_geld[wer], teil, Ort(ziel)) is not null;
    private string Ort(string ziel) => ziel.Length == 0 ? "" : K.Expeditionen.Startort(ziel);

    // ---- Eigene Teile einlagern (Merkliste 58) -------------------------------------------------------------------------------------------

    public IReadOnlyList<Ausruestungsstueck> TeileBei(int wer, string ort) => _geld.Finde(wer) is not { } g || ort.Length == 0 ? Array.Empty<Ausruestungsstueck>() : g.Sachen.Where(s => s.Ort == ort).Select(Als).ToArray();
    public double Teilegewicht(int wer, string ort) { double kg = 0; if (ort.Length > 0 && _geld.Finde(wer) is { } g) foreach (var s in g.Sachen) if (s.Ort == ort) kg += R.Ausruestung.Modell(s.Modell).Kg; return kg; }
    public bool LegeTeilHin(int wer, string modell, string ort)
    {
        if (ort.Length == 0 || _geld.Finde(wer) is not { } g || g.Sachen.Where(s => s.Ort.Length == 0 && s.Modell == modell && s.Zustand != Geraetezustand.Kaputt).OrderByDescending(Zustand).FirstOrDefault() is not { } s0) return false; s0.Ort = ort; return true;
    }
    public void TeileZurueck(int wer, string ort, bool weg) { if (_geld.Finde(wer) is not { } g || ort.Length == 0) return; if (weg) g.Sachen.RemoveAll(s => s.Ort == ort); else foreach (var s in g.Sachen) if (s.Ort == ort) s.Ort = ""; }


    public IReadOnlyList<Ausruestungsstueck> Ausruestung(int wer) =>
        _geld[wer].Sachen.Where(s => s.Ort.Length == 0).Select(Als).ToArray();
    private Ausruestungsstueck Als(Stueck s) => new(TeilVon(s), s.Modell, Zustand(s), s.Gekauft, ZuAlt(s), Verkaufswert(s));
    private int Verkaufswert(Stueck s) => s.Geschenkt || s.Halb || ZuAlt(s) || s.Zustand != Geraetezustand.Gut ? 0 : R.Verkaufswert(s.Bezahlt);

    /// <summary>
    /// Was die Welt am Anfang schon im Schrank hat. ANNAHME: Jeder hat, was er für seine bisherigen Touren gebraucht hat, unterschiedlich alt, aber noch gut. Der Spieler fängt genauso an.
    /// </summary>
    partial void KommtAusruestung(Mensch p, Geldstand g)
    {
        if (p.Art is Personenart.Organisator or Personenart.Gast or Personenart.Legende or Personenart.Angehoeriger) return;
        var k = p.Kletterer;
        int fels = k[Faehigkeit.Fels], eis = k[Faehigkeit.Eis], jahr = K.Heute.Year;
        var teile = R.Braucht(eis >= 3 ? 4000 : 2000, Math.Min(6, fels), Math.Min(5, eis), 600, false, 10, jahr).ToList();
        if (fels >= 6 && (k.Schwerpunkt == Schwerpunkt.FelsBigWall || R.Hat(k, "Mag Bigwall"))) teile.AddRange(new[] { Teil.Trittleitern, Teil.Steigklemmen, Teil.Nachzug, Packliste.Schlafplatz });
        if (eis >= 4) { teile.Add(Packliste.Biwaksack); teile.Add(Packliste.Schlafsack); }
        foreach (string t in teile.Distinct())
        {
            var teil = R.Ausruestung.Teil(t);
            int alt = (int)(Fest("sachen/" + t, p.Nummer) * Math.Min(teil.HaeltJahre, Math.Max(1, k.Alter(K.Heute) - 15)));
            // Vor 1963 kennt das Spiel nichts Älteres als die Modelle von 1963
            var m = teil.Modelle.LastOrDefault(x => x.GibtEs(Math.Max(Startregeln.ErstesJahr, jahr - alt))) ?? teil.Modelle.LastOrDefault(x => x.GibtEs(jahr));
            if (m is not null) g.Sachen.Add(new Stueck { Teil = t, Modell = m.Id, Gekauft = jahr - alt, Bezahlt = (int)m.Preis });
        }
    }

    // ---- Kaufen und verkaufen ---------------------------------------------------------------------------------------------------------

    public IReadOnlyList<Marktangebot> Markt(int wer, string? land = null) => R.Angebote(land ?? Land(wer), K.Heute.Year);
    public IReadOnlyList<Marktangebot> Bestellbar(int wer, bool perSchiff) => R.Bestellbar(K.Heute.Year, perSchiff);

    private void Bekommt(Geldstand g, string modell, int bezahlt, bool geschenkt, bool gebraucht)
    {
        g.Sachen.RemoveAll(s => s.Zustand == Geraetezustand.Kaputt);
        g.Sachen.Add(new Stueck { Modell = modell, Gekauft = K.Heute.Year, Bezahlt = bezahlt, Geschenkt = geschenkt, Gebraucht = gebraucht, Zustand = gebraucht ? Geraetezustand.Angeschlagen : Geraetezustand.Gut });
    }

    public bool Kaufe(int wer, Marktangebot a, bool altesVerkaufen = false)
    {
        var g = _geld[wer];
        // Gekauft wird nur, was es wirklich gibt, und zwar zuhause, im Ort nahe am Berg oder auf Bestellung
        bool bestellt = a.Tage > 0;
        if (bestellt ? !R.Bestellbar(K.Heute.Year, true).Contains(a) && !R.Bestellbar(K.Heute.Year, false).Contains(a) : !Markt(wer).Contains(a) && !(K.Fahrten.Laufende(wer) is { } f && K.Regeln.Berge[f.Ziel].Laender.Any(l => R.Angebote(l, K.Heute.Year).Contains(a)))) return false;
        int altes = altesVerkaufen && Bestes(g, a.Teil) is { } alt ? Verkaufswert(alt) : 0;
        if (Konto(wer) + altes < a.Zusammen) return false;
        if (altes > 0) Verkaufe(wer, a.Teil);
        Buche(wer, -a.Zusammen, nameof(Zahlgrund.Ausruestung));
        if (bestellt) Merke(K.Heute.AddDays(a.Tage), "geld/paket", wer, a.Preis, a.Modell);
        else Bekommt(g, a.Modell, a.Preis, false, a.Gebraucht);
        return true;
    }

    public bool Verkaufe(int wer, string teil)
    {
        var g = _geld[wer];
        var s = g.Sachen.Where(x => x.Ort.Length == 0 && TeilVon(x) == teil).OrderByDescending(Verkaufswert).FirstOrDefault();
        if (s is null || Verkaufswert(s) is var wert && wert == 0) return false;
        g.Sachen.Remove(s);
        Buche(wer, wert, nameof(Einnahme.Verkauf));
        return true;
    }

    /// <summary>ANNAHME: Flicken kostet nichts, das Konzept nennt keinen Preis.</summary>
    public bool Flicke(int wer, string teil)
    {
        var s = _geld[wer].Sachen.FirstOrDefault(x => x.Ort.Length == 0 && TeilVon(x) == teil && x.Zustand == Geraetezustand.Angeschlagen && !ZuAlt(x));
        if (s is null) return false;
        s.Zustand = Geraetezustand.Gut;
        return true;
    }

    /// <summary>Das Angebot, das jemand für ein fehlendes Teil nimmt: das neueste aus dem Laden, sonst bestellt, zur Not gebraucht oder das billigste.</summary>
    private Marktangebot? Angebot(int wer, string teil, int geld, bool billig)
    {
        Marktangebot? neu = null, billigstes = null;
        foreach (var a in Markt(wer))
        {
            if (a.Teil != teil) continue;
            if (!a.Gebraucht) neu ??= a;
            if (billigstes is null || a.Zusammen < billigstes.Zusammen) billigstes = a;
        }
        if (neu is null) { neu = R.Bestellbar(K.Heute.Year, false).FirstOrDefault(a => a.Teil == teil); if (neu is not null && (billigstes is null || neu.Zusammen < billigstes.Zusammen)) billigstes = neu; }
        if (!billig && neu is not null && neu.Zusammen <= geld) return neu;
        return billigstes is not null && billigstes.Zusammen <= geld ? billigstes : null;
    }

    public IReadOnlyList<string> KaufeFehlendes(int wer, IReadOnlyList<string> teile, string ziel = "", bool billig = false)
    {
        var zettel = Einkaufszettel(wer, teile, ziel, billig); var offen = zettel.Offen.ToList();
        foreach (var x in zettel.Kauft) if (!Kaufe(wer, x)) offen.Add(x.Teil);
        return offen;
    }

    /// <summary>
    /// Was "alles kaufen" jetzt wirklich nimmt und kostet. Preis und Kauf kommen aus dieser einen Liste (WM-FUNDE S F3, O F8).
    /// Was schon bestellt ist, wird nicht noch einmal gekauft. Dem Kader stellt der Staat alles (P141).
    /// </summary>
    public Einkauf Einkaufszettel(int wer, IReadOnlyList<string> teile, string ziel = "", bool billig = false)
    {
        var kauft = new List<Marktangebot>(); var offen = new List<string>(); int geld = Math.Max(0, Konto(wer)), summe = 0;
        if (ImKader(wer)) return new(0, kauft, offen);
        foreach (string t in teile.Distinct())
        {
            if (Hat(wer, t, ziel) || Bestellt(wer, t)) continue;
            if (Angebot(wer, t, geld, billig) is not { } a) { offen.Add(t); continue; }
            kauft.Add(a); geld -= a.Zusammen; summe += a.Zusammen;
        }
        return new(summe, kauft, offen);
    }

    public bool Bestellt(int wer, string teil) => K.Vormerkliste.Fuer(wer).Any(v => v.Art == "geld/paket" && R.TeilVon(v.Angabe) == teil);

    // ---- Was eine Route braucht --------------------------------------------------------------------------------------------------------

    public IReadOnlyList<string> Braucht(int wer, string ziel, string route, Fahrtart art)
    {
        // Steht die Route fest, gilt dieselbe Packliste wie am Berg (FIX-9). Eine Expedition packt anders, dort bleibt es bei den Grenzen aus P140
        if (art != Fahrtart.Expedition && K.Fern.Packt(ziel, route, (int)K.Leute.Koennen(wer, Faehigkeit.Fels), (int)K.Leute.Koennen(wer, Faehigkeit.Eis), K.Heute) is { } genau) return genau;
        var (fels, eis) = Schwerste(ziel, route);
        double hm = 0;
        if (route.Length > 0) foreach (var x in K.Fern.Routen(ziel)) if (x.Id == route) hm = x.Hoehenmeter;
        return R.Braucht(K.Regeln.Berge[ziel].Hoehe, fels, eis, hm, art == Fahrtart.Expedition, K.Leute.Koennen(wer, Faehigkeit.Fels), K.Heute.Year);
    }

    public int FehlendeAusruestung(int wer, string ziel, Fahrtart art, string route)
    {
        if (route.Length == 0) return FehlendeAusruestung(wer, ziel, art); var zettel = Einkaufszettel(wer, Braucht(wer, ziel, route, art), ziel); return zettel.Summe + zettel.Offen.Sum(t => Angebot(wer, t, int.MaxValue, false)?.Zusammen ?? 0);
    }
    public int FehlendeAusruestung(int wer, string ziel, Fahrtart art)
    {
        if (ImKader(wer)) return 0;     // für den Kader kauft der Staat (P141)
        int m = 0;
        foreach (string t in Braucht(wer, ziel, "", art)) if (!Hat(wer, t, ziel)) m += Angebot(wer, t, int.MaxValue, false)?.Zusammen ?? 0;
        return m;
    }

    /// <summary>
    /// Vor der Abreise kauft jeder nach denselben Regeln, was fehlt, kaputt oder zu alt ist (P139). Was einer für alle mitbringt, kauft nur der Leiter, und nur wenn es keiner hat.
    /// Ein besseres Modell gibt es, wenn es höchstens ein Viertel vom Ersparten kostet, sonst das billigste.
    /// </summary>
    private void Ruestet(int wer, Geldstand g, Fahrt f)
    {
        string ort = Ort(f.Ziel); foreach (string t in Braucht(wer, f.Ziel, f.Route, f.Art))
        {
            bool alle = Geldregeln.FuerAlle.Contains(t);
            if (alle && (wer != f.Leiter || f.Leute.Any(w => w != wer && _geld.Finde(w) is { } x && Bestes(x, t, ort) is { } y && !ZuAlt(y)))) continue;
            var da = Bestes(g, t, ort);
            double viertel = Konto(wer) * R.D.GetProperty("markt").GetProperty("besser_hoechstens_anteil").GetDouble();
            if (ImKader(wer)) { if (da is null || ZuAlt(da)) Bekommt(g, R.Ausruestung.Teil(t).Modelle.Last(m => m.GibtEs(K.Heute.Year)).Id, 0, true, false); continue; }
            var neu = Angebot(wer, t, int.MaxValue, false);
            bool besser = da is not null && neu is not null && R.Ausruestung.Modell(neu.Modell).KaufbarAb > R.Ausruestung.Modell(da.Modell).KaufbarAb && neu.Zusammen <= viertel;
            if (da is not null && !ZuAlt(da) && !besser) continue;
            if (Angebot(wer, t, Math.Max(0, Konto(wer)), neu is null || neu.Zusammen > viertel) is not { } a) continue;
            // Es kommt rechtzeitig an, deshalb hat er es gleich in der Hand
            if (da is { Ort.Length: 0 } && Verkaufswert(da) > 0) Verkaufe(wer, t);
            Buche(wer, -a.Zusammen, nameof(Zahlgrund.Ausruestung));
            g.Sachen.RemoveAll(s => s.Ort.Length == 0 && TeilVon(s) == t);
            Bekommt(g, a.Modell, a.Preis, false, a.Gebraucht);
        }
    }

    // ---- An den Berg und zurück (Anfrage 6) -------------------------------------------------------------------------------------------------

    public Ausstattung FuerDenBerg(int wer, IReadOnlyList<int>? team = null)
    {
        var a = new Ausstattung();
        var g = _geld[wer];
        foreach (var t in R.Ausruestung.Teile)
        {
            var s = Bestes(g, t.Id);
            // Wem etwas fehlt, der bekommt ein altes Teil von jemandem im Team, der zwei hat (P139)
            if (s is null && team is not null && !Geldregeln.FuerAlle.Contains(t.Id))
                s = Uebrig(wer, t.Id, team)?.Was;
            if (s is not null) a[t.Id] = new Geraet(R.Ausruestung.Modell(s.Modell), Zustand(s)) { Gekauft = s.Gebraucht ? K.Heute.Year - t.HaeltJahre : s.Gekauft, Halb = s.Halb };
        }
        return a;
    }

    /// <summary>Wer im Team zwei davon hat, leiht das schlechtere her.</summary>
    private (Geldstand Von, Stueck Was)? Uebrig(int wer, string teil, IReadOnlyList<int> team)
    {
        foreach (int w in team) if (w != wer && _geld.Finde(w) is { } x && Bestes(x, teil) is { } gut && x.Sachen.Find(y => y.Ort.Length == 0 && TeilVon(y) == teil && y.Zustand != Geraetezustand.Kaputt && y != gut) is { } s) return (x, s);
        return null;
    }

    public void NachDerTour(int wer, Ausstattung a)
    {
        var weg2 = new List<string>(); var team = K.Fahrten.Laufende(wer)?.Leute ?? Array.Empty<int>();
        if (_geld.Finde(wer) is not { } g) return;
        g.ZurueckVon = K.Fahrten.Laufende(wer)?.Nr ?? 0;
        foreach (string t in a.Verloren) if (Bestes(g, t) is { } weg) { g.Sachen.Remove(weg); weg2.Add(t); } else if (Uebrig(wer, t, team) is { } u) u.Von.Sachen.Remove(u.Was);      // geliehen, dann fehlt es dem, der es hergegeben hat (REDWM 43)
        foreach (var (t, x) in a.Alle)
        {
            if (Bestes(g, t) is not { } s) { if (Uebrig(wer, t, team) is { } u && u.Was.Modell == x.Modell.Id) { if (x.Zustand == Geraetezustand.Kaputt) u.Von.Sachen.Remove(u.Was); else if (x.Zustand > u.Was.Zustand) u.Was.Zustand = x.Zustand; } continue; }
            if (s.Modell != x.Modell.Id) continue;
            if (x.Zustand == Geraetezustand.Kaputt) { g.Sachen.Remove(s); weg2.Add(t); continue; }
            if (x.Zustand > s.Zustand && !ZuAlt(s)) s.Zustand = x.Zustand;
            s.Halb = x.Halb;
        }
        SagtWasWegIst(wer, weg2);
    }
    /// <summary>Der Spieler erfährt, was verloren oder kaputt ist (REDWM 28).</summary>
    private void SagtWasWegIst(int wer, List<string> teile) { if (IstSpieler(wer) && K.SpielerLebt && teile.Count > 0) Sage("sachen_weg", ("zahl", teile.Count), ("was", string.Join('\n', teile.Distinct().Select(t => "@" + R.Ausruestung.Teil(t).TextSchluessel)))); }

    /// <summary>
    /// Nach einer fernen Tour, bei der niemand Stück für Stück mitgezählt hat: An jedem Tag im Einsatz wird ein Teil mit seiner kleinen Chance schlechter.
    /// ANNAHME: Auf einer Expedition ist es am halben Teil der Tage im Einsatz. Danach flicken sie, was sich flicken lässt.
    /// </summary>
    private void NutztAb(int wer, Geldstand g, Fahrt f)
    {
        bool schon = g.ZurueckVon == f.Nr;
        g.ZurueckVon = 0;
        if (IstSpieler(wer) && K.Seiten.SpieltAmBerg) return;
        if (!schon)
        {
            var weg = new List<string>(); double tage = Math.Max(1, f.BergBis.DayNumber - f.BergAb.DayNumber + 1) * (f.Art == Fahrtart.Expedition ? .5 : 1);
            foreach (string t in Braucht(wer, f.Ziel, f.Route, f.Art))
            {
                if (Bestes(g, t) is not { } s) continue;
                double p = 1 - Math.Pow(1 - K.Kern.Abnutzung.JeEinsatztag(t), tage);
                if (Wuerfel.Random() >= p) continue;
                if (s.Zustand == Geraetezustand.Gut && !ZuAlt(s)) s.Zustand = Geraetezustand.Angeschlagen; else { g.Sachen.Remove(s); weg.Add(t); }
            }
            SagtWasWegIst(wer, weg);
        }
        if (!IstSpieler(wer)) foreach (var s in g.Sachen) if (s.Ort.Length == 0 && s.Zustand == Geraetezustand.Angeschlagen && !ZuAlt(s)) s.Zustand = Geraetezustand.Gut;
    }

    // ---- Bilder und Bücher vom Berg (P223) ---------------------------------------------------------------------------------------------------

    private Bildzahlen Bild => new(R);
    private readonly record struct Bildzahlen(Geldregeln R)
    {
        public int Preis => R.D.GetProperty("bilder").GetProperty("preis").GetInt32();
        public int Buchpreis => R.D.GetProperty("bilder").GetProperty("buchpreis").GetInt32();
        public int Tage => R.D.GetProperty("bilder").GetProperty("tage").GetInt32();
        public double Mindestens => R.D.GetProperty("bilder").GetProperty("mindest_sympathie").GetDouble();
        public double Eng => R.D.GetProperty("bilder").GetProperty("enge_freunde").GetDouble();
    }

    /// <summary>
    /// Zuerst gibt es Bilder von Seiten, die man von vielen bekannten Routen gut sieht, versteckte und abgelegene kommen zuletzt. Was es einmal gibt, gibt es immer.
    /// Welche Seite eines Bergs man am besten sieht, kommt aus der Karte (FIX-9). ANNAHME: Berge mit fünf und mehr Routen sind früher dran, Berge ohne Route später.
    /// </summary>
    public bool GibtBild(string ziel, string seite)
    {
        if (!Seiten.Contains(seite)) throw new ArgumentException("Eine Bergseite ist nord, ost, sued oder west, nicht " + seite);
        var b = K.Regeln.Berge[ziel];
        // Jeder Berg zieht vier Plätze, und den vordersten bekommt die Seite, die man am besten sieht
        double rang = K.Fern.SeitenNachSicht(ziel) is { Count: 4 } sicht ? Seiten.Select(s => Fest("bild/" + ziel + "/" + s)).Order().ElementAt(sicht.ToList().IndexOf(seite)) : Fest("bild/" + ziel + "/" + seite);
        if (b.Routen >= 5) rang *= .85; else if (b.Routen == 0) rang = Math.Min(.9999, rang * 1.05);
        return rang < R.Bilderanteil(b, K.Heute.Year);
    }

    public bool HatBild(int wer, string ziel, string seite) => _geld[wer].Bilder.Contains(ziel + "|" + seite);
    public bool HatBuch(int wer, string ziel) => _geld[wer].Bilder.Contains(ziel + "|");
    public (int Bild, int Buch, int Tage) Bildpreise => (Bild.Preis, Bild.Buchpreis, Bild.Tage);
    public bool BildUnterwegs(int wer, string ziel, string seite) => K.Vormerkliste.Fuer(wer).Any(v => v.Art == "geld/post" && v.Angabe == ziel + "|" + seite);

    /// <summary>ANNAHME: Ein Bild kostet 10 M, das Konzept nennt keinen Preis.</summary>
    public bool BestelleBild(int wer, string ziel, string seite) => GibtBild(ziel, seite) && !HatBild(wer, ziel, seite) && Bestelle(wer, Bild.Preis, ziel + "|" + seite);

    /// <summary>ANNAHME: Über jeden Berg, auf dem schon jemand oben war, gibt es ein Buch für 15 M. Was darin steht, entscheidet Thema 4 (Bücher bringen Wissen, aber keine Erfahrung).</summary>
    public bool BestelleBuch(int wer, string ziel) => K.Ruhm.SchonGeschafft(ziel) && !HatBuch(wer, ziel) && Bestelle(wer, Bild.Buchpreis, ziel + "|");

    private bool Bestelle(int wer, int preis, string was)
    {
        if (!Zahle(wer, preis, Zahlgrund.Sonstiges)) return false;
        Merke(K.Heute.AddDays(Bild.Tage), "geld/post", wer, 0, was);
        return true;
    }

    public Bildantwort FragtNachBild(int wer, int gefragt, string ziel, string seite)
    {
        // Ein Bild hat, wer eins gekauft hat oder auf einer Route war, von der man die Seite sieht. ANNAHME: Weiß man die Route nicht, zählt es
        if (!HatBild(gefragt, ziel, seite) && !K.Ruhm.ChronikVon(gefragt).Any(e => e.Ziel == ziel && K.Fern.SiehtSeite(ziel, e.Route, seite) != false)) return Bildantwort.HatKeins;
        if (K.Planung.Lebenstraum(gefragt)?.Berg == ziel || K.Planung.Ziele(gefragt).Any(z => z.Berg == ziel)) return Bildantwort.HatSelbstEtwasVor;
        var k = Wer(gefragt);
        bool nurEnge = R.Hat(k, "wetteifernd") || R.Hat(k, "egoistisch");
        return K.Beziehungen.Sympathie(gefragt, wer) >= (nurEnge ? Bild.Eng : Bild.Mindestens) ? Bildantwort.Ja : Bildantwort.MagNicht;
    }

    public Bildantwort BitteUmBild(int wer, int gefragt, string ziel, string seite)
    {
        K.Beziehungen.VerraetPlan(gefragt, wer, ziel); var a = FragtNachBild(wer, gefragt, ziel, seite);
        if (a == Bildantwort.Ja && !HatBild(wer, ziel, seite)) Merke(K.Heute.AddDays(Bild.Tage), "geld/post", wer, gefragt, ziel + "|" + seite);
        return a;
    }
}
