using System.Text.Json.Nodes;

namespace MountainMaster.Kern.Karriere.Geld;

// Wer Leute bezahlt: private Förderer, Ministerien und Firmen, dazu die Kassen der Vereine und Staaten (P146, P148, P150, P153 bis P157, P249, P253)
public sealed partial class Geldthema
{
    /// <summary>Innen kommt zu den Schwerpunkten noch Schnee und Eis dazu, danach schauen die Firmen für Alpinausrüstung (P157).</summary>
    private const Foerderziel SchneeEis = (Foerderziel)128;

    private readonly SortedDictionary<int, Vertrag> _vertraege = new();
    private readonly Dictionary<int, List<Vertrag>> _vertragVon = new();
    private readonly SortedDictionary<string, int> _geberkasse = new(StringComparer.Ordinal);
    private int _naechsterVertrag = 1;

    private System.Text.Json.JsonElement Werte => R.D.GetProperty("annahmen_werte");

    partial void VerbindeGeber()
    {
        // Am ersten Tag kennen sich noch nicht alle Themen, deshalb schauen sich die Geldgeber erst am zweiten um
        Faellig("geld/geberjahr", _ => GeberJahr(true));
        Auf<JahrBeginnt>(_ => GeberJahr(false));
        Auf<Verletzt>(m => { if (m.Schwere >= 2) foreach (var v in VertraegeVon(m.Wer)) v.Verletzt = true; });
        Auf<VomBergZurueck>(m => NachDemBerg(m.Fahrt, m.Ergebnis));
        Auf<Gestorben>(m => { foreach (var v in VertraegeVon(m.Wer).ToArray()) Weg(v); });
        K.Fragen.BeiAntwort("geld/vertrag", (f, wahl) =>
        {
            if (!_vertraege.TryGetValue((int)f.Zahl, out var v)) return;
            if (wahl == 0) Unterschrieben(v); else Weg(v);
        });
        VerbindeStiftung(); VerbindeMedien(); VerbindeRechte(); VerbindeEreignisse();
    }

    protected override void NeueWelt()
    {
        foreach (var g in R.Geber) if (g.Art is "verein" or "staat" && g.Gibt(K.Heute.Year)) _geberkasse[g.Id] = Jahresbudget(g);
        Merke(K.Heute.AddDays(1), "geld/geberjahr");
        MerkeTermin();
    }

    private int Jahresbudget(Geberangabe g) => g.Art == "staat" ? R.D.GetProperty("staat").GetProperty("budget").GetInt32() : R.D.GetProperty("verein").GetProperty(g.Groesse).GetProperty("budget").GetInt32();

    // ---- Fragen ------------------------------------------------------------------------------------------------------------------------

    public IReadOnlyList<Geldgeber> AlleGeber(int jahr) => R.Geber.Where(g => g.Gibt(jahr)).Select(g => new Geldgeber(g.Id, g.Geberart, g.Name, g.Land, g.Groesse == "groß" || g.Art == "staat", g.ZieleIm(jahr))).ToArray();
    public int Jahresgeld(string kennung) => R.Geber.FirstOrDefault(g => g.Id == kennung) is { Art: "verein" or "staat" } g ? Jahresbudget(g) : 0;
    /// <summary>ANNAHME: Er bekommt den üblichen Tageslohn eines Bergführers in diesem Land.</summary>
    public int FuehrerVorOrt(string ziel, DateOnly tag, int tage) => (int)Math.Round(R.Tageslohn(Berufe.Bergfuehrer, K.Regeln.Berge[ziel].Laender[0], tag.Year, 0) * tage);
    public double Fuehrerlohn(int wer) => R.Tageslohn(Berufe.Bergfuehrer, Land(wer), K.Heute.Year, K.Ruhm.Lebenswerk(wer));
    public int Geberkasse(string kennung) => _geberkasse.GetValueOrDefault(kennung);
    private IReadOnlyList<Vertrag> VertraegeVon(int wer) => _vertragVon.TryGetValue(wer, out var l) ? l.Where(v => !v.Angebot).ToArray() : Array.Empty<Vertrag>();
    public IReadOnlyList<Vertragsangabe> Vertraege(int wer) => VertraegeVon(wer).Select(v => { var g = R.Gib(v.Geber); return new Vertragsangabe(v.Nr, v.Geber, g.Name, g.Geberart, v.Fixum, v.Beitrag, v.Rest, v.Von, v.Bis, Firmentage(g), v.Tage); }).ToArray();
    private double FixumImMonat(int wer) => _vertragVon.ContainsKey(wer) ? VertraegeVon(wer).Sum(v => v.Fixum) / 12.0 : 0;
    private int Firmentage(Geberangabe g) => g.Art != "firma" ? 0 : R.D.GetProperty("firma").GetProperty(g.Groesse == "extern" ? "extern" : "szene_tage") is var e && g.Groesse == "extern" ? e.GetProperty("tage").GetInt32() : e.GetInt32();

    public bool VereinNimmt(string kennung, int wer, bool himalaya)
    {
        var g = R.Gib(kennung);
        if (g.Art == "staat") return ImKader(wer) && g.Laender.Contains(Land(wer));
        if (g.Art != "verein" || g.Land != Land(wer) || ImKader(wer)) return false;
        var d = R.D.GetProperty("verein").GetProperty(g.Groesse);
        return K.Ruhm.Ansehen(wer) >= d.GetProperty(himalaya && g.Groesse == "groß" ? "himalaya_ab_ansehen" : "ab_ansehen").GetInt32();
    }

    public bool Passt(int wer, Foerderziel ziel) => R.Passt(Wer(wer), ziel, K.Bestand.Alter(wer), K.Heute.Year, _geld[wer].Gemacht, IstSpieler(wer));
    private bool PasstZuEinem(int wer, Foerderziel ziele) { foreach (var z in Enum.GetValues<Foerderziel>()) if (z != 0 && (ziele & z) != 0 && Passt(wer, z)) return true; return false; }

    private bool PasstZurFirma(int wer, Geberangabe g)
    {
        if (g.Groesse == "extern") return true;
        if (g.Groesse == "bigwall") return Passt(wer, Foerderziel.GrosseWaende);
        if ((_geld[wer].Gemacht & SchneeEis) != 0) return true;
        var k = Wer(wer);
        bool M(string z) => R.Hat(k, z);
        return !IstSpieler(wer) && !M("nur fels") && (M("Mag Alpen") || M("Mag Himalaya") || M("Mag Winter") || M("Mag große Höhe") || k.Schwerpunkt is Schwerpunkt.EisMixed or Schwerpunkt.Hoehe);
    }

    public Foerderziel Trifft(string ziel, string route, Fahrtart art, IReadOnlyList<int> leute) => Treffer(ziel, route, leute, K.Heute.Year, !K.Ruhm.SchonGeschafft(ziel), false) & ~SchneeEis;

    /// <summary>
    /// ANNAHME: Eine große Felswand ist eine Route mit mindestens 600 Höhenmetern, die im Fels Stufe 5 oder mehr verlangt und dort schwerer ist als im Eis. Als sauberer Stil gilt, wer allein geht oder zu höchstens viert
    /// auf einen Berg ab 6.000 m, denn mit so wenigen baut niemand eine Belagerung auf.
    /// </summary>
    private Foerderziel Treffer(string ziel, string route, IReadOnlyList<int> leute, int jahr, bool erste, bool neueRoute)
    {
        var b = K.Regeln.Berge[ziel];
        var aus = Foerderziel.Keins;
        if (ziel.StartsWith("OBJ_ALPS", StringComparison.Ordinal)) aus |= Foerderziel.Alpen;
        if (b.Hoehe >= R.D.GetProperty("hoch_ab_m").GetInt32()) aus |= Foerderziel.Hoehe;
        if (erste || neueRoute) aus |= Foerderziel.Neues;
        int eis = b.Hoehe >= 3500 ? 1 : 0;
        if (route.Length > 0)
            foreach (var r in K.Fern.Routen(ziel))
            {
                if (r.Id != route) continue;
                if (!r.Bekannt) aus |= Foerderziel.Neues;
                if (r.Hoehenmeter >= R.D.GetProperty("ganze_wand_ab_m").GetInt32() && r.Fels > r.Eis && r.Fels >= Werte.GetProperty("felswand_ab_stufe").GetInt32()) aus |= Foerderziel.GrosseWaende;
                eis = Math.Max(eis, r.Eis);
            }
        if (eis > 0) aus |= SchneeEis;
        if (leute.Count == 1 || leute.Count <= 4 && b.Hoehe >= 6000) aus |= Foerderziel.SaubererStil;
        var leben = leute.Where(K.Bestand.Lebt).ToArray();
        if (leben.Length > 0)
        {
            var t = K.Regeln.Daten["geld_auftreiben"].GetProperty("stiftungen").GetProperty("talente");
            if (leben.Count(w => K.Bestand.Alter(w) < t.GetProperty("unter_jahren").GetInt32()) >= leben.Length * t.GetProperty("anteil_im_team").GetDouble()) aus |= Foerderziel.Talente;
            if (jahr >= 1980 && leben.All(w => Wer(w).Frau)) aus |= Foerderziel.Frauen;
        }
        return aus;
    }

    /// <summary>Zählt diese Tour für einen Vertrag (P146, P157)?</summary>
    private bool ZaehltFuer(Vertrag v, Foerderziel treffer)
    {
        var g = R.Gib(v.Geber);
        if (g.Art != "firma") return (g.ZieleIm(K.Heute.Year) & treffer) != 0 || (g.ZieleIm(K.Heute.Year) & Foerderziel.Talente) != 0;      // Talente fördert er als Menschen, jede Tour ist recht
        return g.Groesse switch { "extern" => true, "bigwall" => (treffer & Foerderziel.GrosseWaende) != 0, _ => (treffer & SchneeEis) != 0 };
    }

    /// <summary>Ein Jahresbeitrag gilt für die Fahrten seines Jahres (P142). Für eine Fahrt im nächsten Jahr nimmt man den nächsten, wenn der Vertrag dann noch läuft (RED3-C, B4).</summary>
    private int Frei(Vertrag v, int jahr) => jahr <= K.Heute.Year ? v.Rest : v.Bis is { } b && b.Year < jahr ? 0 : Math.Max(0, v.Beitrag - v.Vorgriff);

    private int VertragsbeitragFuer(int wer, string ziel, int jahr)
    {
        var l = VertraegeVon(wer);
        if (l.Count == 0) return 0;
        var t = Treffer(ziel, "", new[] { wer }, jahr, !K.Ruhm.SchonGeschafft(ziel), false);
        return l.Where(v => ZaehltFuer(v, t)).Sum(v => Frei(v, jahr));
    }

    // ---- Wer unterschreibt (P253), wie in angebote_probe ------------------------------------------------------------------------------------

    public bool Unterschreibt(int wer, Geberart art)
    {
        if (art is not (Geberart.Firma or Geberart.Verlag or Geberart.Sender)) return true;
        return Wer(wer) is var k && R.Zahl(k, R.MagKeineAuftritte) switch { 0 => true, 1 => BrauchtFuerSeinZiel(wer), _ => false };
    }
    private bool Unterschreibt(int wer, bool brauchtGeld) => R.Zahl(Wer(wer), R.MagKeineAuftritte) switch { 0 => true, 1 => brauchtGeld, _ => false };

    /// <summary>Reicht das Geld für sein großes Ziel sonst nicht? ANNAHME: Gerechnet mit vier Leuten in einem Jahr.</summary>
    private bool BrauchtFuerSeinZiel(int wer)
    {
        string ziel = K.Planung.Lebenstraum(wer)?.Berg is { Length: > 0 } t ? t : K.Planung.Ziele(wer).FirstOrDefault(z => z.Berg.Length > 0)?.Berg ?? "";
        if (ziel.Length == 0) return false;
        bool hoch = K.Regeln.IstExpedition(ziel);
        return !KannBezahlen(wer, ziel, hoch ? Fahrtart.Expedition : Fahrtart.Tour, 4, K.Heute.AddYears(1), hoch ? 40 : 7);
    }

    // ---- Einmal im Januar ---------------------------------------------------------------------------------------------------------------------

    /// <summary>ANNAHME: Förderer und Firmen schauen sich nur im Januar um, auch wenn ein Platz früher frei wird. Verträge enden immer am 31. Dezember.</summary>
    private void GeberJahr(bool anfang)
    {
        int jahr = K.Heute.Year;
        if (!anfang)
        {
            foreach (var g in R.Geber)
            {
                if (g.Art is not ("verein" or "staat")) continue;
                // ANNAHME: Mehr als drei Jahresbudgets spart niemand an, länger plant ein Verein nicht voraus (P250)
                if (g.Gibt(jahr)) _geberkasse[g.Id] = Math.Min(Werte.GetProperty("verein_spart_jahre").GetInt32() * Jahresbudget(g), Geberkasse(g.Id) + Jahresbudget(g));
                else _geberkasse.Remove(g.Id);
            }
            foreach (var v in _vertraege.Values.ToArray()) if (!v.Angebot) NeuesJahr(v, jahr);
        }
        var kandidaten = new List<(int Wer, double Ansehen, double Ruhm)>(); var nahm = new Dictionary<string, int>(StringComparer.Ordinal);
        int abAnsehen = R.D.GetProperty("foerderer").GetProperty("talente_ab").GetInt32(), abRuhm = R.D.GetProperty("firma").GetProperty("extern").GetProperty("ab_ruhm").GetInt32();
        foreach (var p in K.Bestand.Lebende)
        {
            double a = K.Ruhm.Ansehen(p.Nummer), r = K.Ruhm.Ruhm(p.Nummer);
            if ((a >= abAnsehen || r >= abRuhm) && K.Ruhm.Stand(p.Nummer) != Karrierestand.Rente && !ImKader(p.Nummer)) kandidaten.Add((p.Nummer, a, r));
        }
        var frei = R.Geber.Where(g => g.FuerLeute && g.Gibt(jahr)).ToDictionary(g => g.Id, g => Plaetze(g));
        foreach (var v in _vertraege.Values) if (!_laeuftAus.ContainsKey(v.Nr)) frei[v.Geber]--;
        // Der mit dem höchsten Ansehen sucht zuerst aus, denn jeder will ihn (P146). Erst die Firmen, dann weiß der Förderer, ob schon zwei ein Fixum zahlen
        foreach (var (wer, _, ruhm) in kandidaten.OrderByDescending(x => x.Ruhm).ThenBy(x => x.Wer)) if (ruhm >= abRuhm) Dran(wer, true);
        foreach (var (wer, ansehen, _) in kandidaten.OrderByDescending(x => x.Ansehen).ThenBy(x => x.Wer)) { if (R.Szenestufe(ansehen) is not null) Dran(wer, false); SuchtFoerderer(wer, ansehen, frei); }
        foreach (int nr in _laeuftAus.Keys.ToArray()) if (_vertraege.TryGetValue(nr, out var v)) Verhandelt(v); _laeuftAus.Clear();

        // Wer schon bei einer Firma ist, bleibt dort, solange noch ein Platz frei ist. Haben ihn andere mit mehr Ansehen genommen, sieht er sich nach einer anderen Firma um
        void Dran(int wer, bool ext)
        {
            if (VertraegeVon(wer).FirstOrDefault(v => _laeuftAus.ContainsKey(v.Nr) && (ext ? Extern(R.Gib(v.Geber)) : Szene(R.Gib(v.Geber)))) is { } alt && Verhandelt(alt)) return;
            int vorher = _naechsterVertrag; SuchtFirma(wer, frei, ext); if (_naechsterVertrag > vorher) nahm[_vertraege[vorher].Geber] = wer;
        }
        bool Verhandelt(Vertrag v)
        {
            _laeuftAus.Remove(v.Nr, out int schon); var g = R.Gib(v.Geber); if (frei.GetValueOrDefault(g.Id) <= 0) { Beende(v, "platz_vergeben", nahm.GetValueOrDefault(g.Id)); return false; }
            frei[g.Id]--; nahm[g.Id] = v.Wer; var alt = (v.Fixum, v.Beitrag); Firmensumme(v, g); v.Rest = Math.Max(0, v.Rest - schon); Biete(v, Laufzeit(v.Wer, g)!.Value, alt); return true;
        }
    }
    /// <summary>Verträge mit Firmen, die gerade auslaufen, und wie viel vom neuen Beitrag schon verplant ist. Nur während der Januar gerechnet wird.</summary>
    private readonly SortedDictionary<int, int> _laeuftAus = new();

    private int Plaetze(Geberangabe g) => g.Art != "firma" ? R.D.GetProperty("foerderer").GetProperty(g.Groesse).GetProperty("leute").GetInt32()
        : g.Groesse == "extern" ? R.D.GetProperty("firma").GetProperty("extern").GetProperty("leute").GetInt32() : R.D.GetProperty("firma").GetProperty("szene_leute").GetInt32();

    private bool HatArt(int wer, Func<Geberangabe, bool> art) => _vertragVon.TryGetValue(wer, out var l) && l.Any(v => art(R.Gib(v.Geber)));
    private static bool Extern(Geberangabe g) => g.Art == "firma" && g.Groesse == "extern";
    private static bool Szene(Geberangabe g) => g.Art == "firma" && g.Groesse != "extern";

    private void SuchtFirma(int wer, Dictionary<string, int> frei, bool ext)
    {
        if (HatArt(wer, ext ? Extern : Szene)) return;
        Geberangabe? beste = null;
        int lang = 0;
        foreach (var g in R.Geber)
        {
            if (!(ext ? Extern(g) : Szene(g)) || frei.GetValueOrDefault(g.Id) <= 0 || !PasstZurFirma(wer, g)) continue;
            // Alle Firmen einer Art zahlen gleich viel, also entscheidet, wer ihn länger will (P253)
            int j = Laufzeit(wer, g)!.Value;
            if (j > lang) (beste, lang) = (g, j);
        }
        if (beste is null || !IstSpieler(wer) && !Unterschreibt(wer, Geberart.Firma)) return;
        frei[beste.Id]--;
        var v = new Vertrag { Wer = wer, Geber = beste.Id };
        Firmensumme(v, beste);
        Biete(v, lang);
    }

    private int? Laufzeit(int wer, Geberangabe g)
    {
        int von, bis;
        if (g.Groesse == "extern")
        {
            var e = R.D.GetProperty("firma").GetProperty("extern");
            if (K.Ruhm.Ruhm(wer) < e.GetProperty("ab_ruhm").GetInt32()) return null;
            (von, bis) = (e.GetProperty("jahre")[0].GetInt32(), e.GetProperty("jahre")[1].GetInt32());
        }
        else if (R.Szenestufe(K.Ruhm.Ansehen(wer)) is { } s) (von, bis) = (s.VonJahre, s.BisJahre);
        else return null;
        return von + (int)(Fest("vertrag/" + g.Id, wer, new DateOnly(K.Heute.Year, 1, 1)) * (bis - von + 1));
    }

    private void Firmensumme(Vertrag v, Geberangabe g)
    {
        if (g.Groesse == "extern") { int halb = (int)Math.Round(R.D.GetProperty("firma").GetProperty("extern").GetProperty("je_ruhm").GetDouble() * K.Ruhm.Ruhm(v.Wer) / 2); (v.Fixum, v.Beitrag) = (halb, halb); }
        else { var s = R.Szenestufe(K.Ruhm.Ansehen(v.Wer))!.Value; (v.Fixum, v.Beitrag) = (s.Fixum, s.Beitrag); }
        v.Rest = v.Beitrag;
    }

    private void SuchtFoerderer(int wer, double ansehen, Dictionary<string, int> frei)
    {
        if (HatArt(wer, g => g.Art != "firma")) return;
        var d = R.D.GetProperty("foerderer");
        Geberangabe? bester = null;
        int viel = 0;
        foreach (var g in R.Geber)
        {
            if (g.Art is not ("foerderer" or "ministerium") || frei.GetValueOrDefault(g.Id) <= 0) continue;
            if (g.Art == "ministerium" && !g.Laender.Contains(Land(wer))) continue;
            var ziele = g.ZieleIm(K.Heute.Year);
            if (ansehen < d.GetProperty((ziele & Foerderziel.Talente) != 0 ? "talente_ab" : "ab_ansehen").GetInt32() || !PasstZuEinem(wer, ziele)) continue;
            int m = Foerdersumme(g, ansehen);
            if (m > viel) (bester, viel) = (g, m);
        }
        if (bester is null) return;
        frei[bester.Id]--;
        var v = new Vertrag { Wer = wer, Geber = bester.Id };
        Teile(v, bester);
        Biete(v, 0);
    }

    /// <summary>ANNAHME: Ein kleiner Förderer gibt 3.000 M, und mit wachsendem Ansehen bis 1.200 gleichmäßig mehr bis 5.000 M.</summary>
    private int Foerdersumme(Geberangabe g, double ansehen)
    {
        var j = R.D.GetProperty("foerderer").GetProperty(g.Groesse).GetProperty("je_person");
        int von = j[0].GetInt32(), bis = j[1].GetInt32();
        return (int)Math.Round((von + (bis - von) * Math.Clamp((ansehen - 300) / 900, 0, 1)) / 100) * 100;
    }

    /// <summary>Wie er das Geld aufteilt (P148): Talente alles als Fixum, Stars die Hälfte, alle anderen nur als Beitrag. Mit zwei Fixums von Firmen gibt es keins mehr dazu (P157). Das Ministerium zahlt nur Beitrag (P153).</summary>
    private void Teile(Vertrag v, Geberangabe g)
    {
        double a = K.Ruhm.Ansehen(v.Wer);
        int m = Foerdersumme(g, a);
        bool keins = g.Art == "ministerium" || VertraegeVon(v.Wer).Count(x => x.Fixum > 0 && R.Gib(x.Geber).Art == "firma") >= 2;
        v.Fixum = keins ? 0 : (g.ZieleIm(K.Heute.Year) & Foerderziel.Talente) != 0 ? m : a >= R.D.GetProperty("foerderer").GetProperty("star_ab").GetInt32() ? m / 2 : 0;
        v.Beitrag = v.Rest = m - v.Fixum;
    }

    // ---- Vom Angebot zum Vertrag ------------------------------------------------------------------------------------------------------------------

    /// <param name="vorher">Was der alte Vertrag brachte, wenn er nur verlängert wird.</param>
    private void Biete(Vertrag v, int jahre, (int Fixum, int Beitrag)? vorher = null)
    {
        var g = R.Gib(v.Geber);
        if (v.Nr == 0)
        {
            v.Nr = _naechsterVertrag++;
            _vertraege.Add(v.Nr, v);
            if (!_vertragVon.TryGetValue(v.Wer, out var l)) _vertragVon[v.Wer] = l = new();
            l.Add(v);
        }
        v.Von = K.Heute;
        v.Bis = jahre > 0 ? new DateOnly(K.Heute.Year + jahre - 1, 12, 31) : null;
        if (!IstSpieler(v.Wer)) { Unterschrieben(v); return; }
        v.Angebot = true; if (vorher is var (fixum, beitrag)) { FragtNachVerlaengerung(v, g, fixum, beitrag); return; }
        K.Fragen.Stelle("geld/vertrag", Geldtexte.Angebot(g, v, Firmentage(g)), new[] { Geldtexte.Ja, Geldtexte.Nein }, 0, 1, K.Heute.AddDays(30), zahl: v.Nr);
    }

    private void Unterschrieben(Vertrag v)
    {
        var g = R.Gib(v.Geber);
        v.Angebot = false;
        v.Tage = 0; if (IstSpieler(v.Wer) && Firmentage(g) > 0) MerkeAuftritte(K.Heute.Year);
        Melde(new VertragGeschlossen(v.Wer, g.Geberart, g.Name, v.Fixum + v.Beitrag, 0));
        Stellt(v);
        Rechne(v.Wer, _geld[v.Wer]);
    }

    /// <summary>Firmen aus der Szene stellen die Ausrüstung (P157): jedes Jahr neu, was fehlt oder zu alt ist.</summary>
    private void Stellt(Vertrag v)
    {
        if (!Szene(R.Gib(v.Geber))) return;
        var g = _geld[v.Wer];
        foreach (var t in R.D.GetProperty("firma").GetProperty("stellt").GetProperty(R.Gib(v.Geber).Groesse).EnumerateArray())
        {
            string teil = t.GetString()!;
            if (Bestes(g, teil) is { } da && !ZuAlt(da) || R.Ausruestung.Teil(teil).Modelle.LastOrDefault(m => m.GibtEs(K.Heute.Year)) is not { } neu) continue;
            Bekommt(g, neu.Id, 0, true, false);
        }
    }

    private void Weg(Vertrag v)
    {
        _vertraege.Remove(v.Nr);
        if (_vertragVon.TryGetValue(v.Wer, out var l)) { l.Remove(v); if (l.Count == 0) _vertragVon.Remove(v.Wer); }
    }

    private void Beende(Vertrag v, string grund, int wer = 0)
    {
        var g = R.Gib(v.Geber); if (IstSpieler(v.Wer) && K.SpielerLebt) VertragVorbei(g, grund, wer);
        Weg(v);
        Melde(new VertragBeendet(v.Wer, g.Geberart, g.Name));
        if (_geld.Finde(v.Wer) is { } s) Rechne(v.Wer, s);
    }

    public void KuendigeVertrag(int nr) { if (_vertraege.TryGetValue(nr, out var v) && !v.Angebot) Beende(v, "selbst"); }

    public void FuerDieFirma(int wer, double tage)
    {
        foreach (var v in VertraegeVon(wer).OrderByDescending(v => Firmentage(R.Gib(v.Geber)) - v.Tage))
        {
            double n = Math.Min(tage, Firmentage(R.Gib(v.Geber)) - v.Tage);
            if (n <= 0) continue;
            v.Tage += n; tage -= n;
        }
    }

    /// <summary>Was im Januar aus einem laufenden Vertrag wird (P146, P157, P253).</summary>
    private void NeuesJahr(Vertrag v, int jahr)
    {
        var g = R.Gib(v.Geber);
        bool verletzt = v.Verletzt;
        // Eine Verletzung entschuldigt, dann zählt das Jahr gar nicht
        if (v.Passte) v.Ohne = 0; else if (!verletzt && v.Von < new DateOnly(jahr - 1, 7, 1)) v.Ohne++;
        // ANNAHME: Ob jemand seine Firmentage macht, zählt nur beim Spieler mit, alle anderen machen sie
        bool faul = IstSpieler(v.Wer) && !verletzt && v.Von <= new DateOnly(jahr - 1, 2, 28) && v.Tage < Firmentage(g);
        int schon = v.Vorgriff;
        (v.Passte, v.Verletzt, v.Tage, v.Rest, v.Vorgriff) = (false, false, 0, Math.Max(0, v.Beitrag - schon), 0);
        bool lange = v.Ohne >= R.D.GetProperty("foerderer").GetProperty("jahre_ohne").GetInt32();
        if (!g.Gibt(jahr) || faul || ImKader(v.Wer) || K.Ruhm.Stand(v.Wer) == Karrierestand.Rente) { Beende(v, !g.Gibt(jahr) ? "geber_weg" : faul ? "tage_fehlen" : ImKader(v.Wer) ? "kader" : "aufgehoert"); return; }
        if (g.Art != "firma")
        {
            bool talente = (g.ZieleIm(jahr) & Foerderziel.Talente) != 0;
            if (lange || talente && K.Bestand.Alter(v.Wer) >= R.D.GetProperty("foerderer").GetProperty("talente_schluss").GetInt32()) { Beende(v, lange ? "nichts_passendes" : "zu_alt"); return; }
            Teile(v, g);
            v.Rest = Math.Max(0, v.Rest - schon);
        }
        else if (v.Bis is { } bis && bis < K.Heute)
        {
            // Danach wird neu verhandelt, mit dem Ansehen oder Ruhm von heute, oder es ist Schluss
            if (lange || Laufzeit(v.Wer, g) is null || !IstSpieler(v.Wer) && !Unterschreibt(v.Wer, Geberart.Firma)) { Beende(v, lange ? "nichts_passendes" : "zu_unbekannt"); return; }
            _laeuftAus[v.Nr] = schon; return;      // den Platz bekommt, wer jetzt am meisten Ansehen hat, siehe GeberJahr
        }
        Stellt(v);
        Rechne(v.Wer, _geld[v.Wer]);
    }

    public double AnteilDerGeber(int fahrtNr) { if (!_kassen.TryGetValue(fahrtNr, out var k) || K.Fahrten.Finde(fahrtNr) is not { } f) return 0; double von = k.Topf.Where(z => !z.Geber.StartsWith("person_", StringComparison.Ordinal)).Sum(z => (double)z.Betrag); return von <= 0 ? 0 : Math.Min(1, von / Math.Max(1, Kosten(f, k).Summe)); }

    // ---- Der Topf einer Fahrt ------------------------------------------------------------------------------------------------------------------------

    /// <summary>Die Beiträge aus den Verträgen aller, die mitfahren, wenn die Tour dazu passt (P148).</summary>
    private void FuelleVertraege(Fahrt f, Fahrtkasse k)
    {
        Foerderziel? t = null;
        foreach (int w in f.Leute)
        {
            if (!_vertragVon.ContainsKey(w) || k.Gezahlt.ContainsKey(w)) continue;
            foreach (var v in VertraegeVon(w))
            {
                string id = "v" + v.Nr;
                int da = (int)(Frei(v, f.Abreise.Year) * (w == f.Leiter ? K.Expeditionen.Zutrauen(w) : 1));      // nach schlechten Touren nur die Hälfte oder nichts (P278)
                if (da <= 0 || k.Topf.Any(z => z.Geber == id)) continue;
                t ??= Treffer(f.Ziel, f.Route, f.Leute, f.Abreise.Year, !K.Ruhm.SchonGeschafft(f.Ziel), false);
                if (!ZaehltFuer(v, t.Value)) continue;
                k.Topf.Add(new Zuschuss { Geber = id, Betrag = da, Rest = da, Wer = w, Jahr = Math.Max(f.Abreise.Year, K.Heute.Year) });
                if (f.Abreise.Year > K.Heute.Year) v.Vorgriff += da; else v.Rest = Math.Max(0, v.Rest - da);
            }
        }
    }

    /// <summary>
    /// Ein Jahresbeitrag gilt für die Fahrten seines Jahres. Wandert die Fahrt ins nächste, nimmt sie dessen Beitrag, und der von diesem Jahr ist wieder frei (REDWM 5). Reicht der neue nicht, bleibt es beim alten.
    /// </summary>
    private void FoerderungZiehtMit(Fahrt f, Fahrtkasse k)
    {
        foreach (var z in k.Topf)
        {
            if (z.Geber[0] != 'v' || !int.TryParse(z.Geber.AsSpan(1), out int nr) || !_vertraege.TryGetValue(nr, out var v) || z.Jahr == 0) continue; int neu = Math.Max(f.Abreise.Year, K.Heute.Year); if (neu == z.Jahr || Frei(v, neu) < z.Betrag) continue;
            if (z.Jahr > K.Heute.Year) v.Vorgriff = Math.Max(0, v.Vorgriff - z.Betrag); else if (z.Jahr == K.Heute.Year) v.Rest = Math.Min(v.Beitrag, v.Rest + z.Betrag);
            if (neu > K.Heute.Year) v.Vorgriff += z.Betrag; else v.Rest = Math.Max(0, v.Rest - z.Betrag); z.Jahr = neu;
        }
    }

    public bool GeberZahlt(string kennung, int fahrtNr, int betrag)
    {
        if (betrag < 0) throw new ArgumentOutOfRangeException(nameof(betrag));
        if (K.Fahrten.Finde(fahrtNr) is null || Kasse(fahrtNr) is not { Bezahlt: false } k || !_geberkasse.TryGetValue(kennung, out int da) || da < betrag) return false;
        _geberkasse[kennung] = da - betrag;
        k.Topf.Add(new Zuschuss { Geber = kennung, Betrag = betrag, Rest = betrag });
        k.Antrag = "";      // dann fördert keine Stiftung mehr (P252)
        return true;
    }

    public bool GeberGibt(string kennung, int betrag) { if (betrag < 0 || !_geberkasse.TryGetValue(kennung, out int da) || da < betrag) return false; _geberkasse[kennung] = da - betrag; return true; }
    public bool GibtDazu(int fahrtNr, int wer, int betrag)
    {
        if (betrag <= 0 || K.Fahrten.Finde(fahrtNr) is not { Stand: Fahrtstand.Geplant } || Kasse(fahrtNr) is not { Bezahlt: false } k || !Zahle(wer, betrag, Zahlgrund.Reise)) return false;
        k.Topf.Add(new Zuschuss { Geber = "person_" + wer.ToString(System.Globalization.CultureInfo.InvariantCulture), Betrag = betrag, Rest = betrag }); return true;
    }

    /// <summary>Was übrig bleibt, geht zurück. Ein Jahresbeitrag gilt bis zum Jahresende auch für die nächste Tour (P142).</summary>
    partial void TopfZurueck(Fahrt f, Fahrtkasse k, Platzgrund? geplatzt)
    {
        foreach (var z in k.Topf)
        {
            if (z.Geber[0] == 'v' && int.TryParse(z.Geber.AsSpan(1), out int nr)) { if (_vertraege.TryGetValue(nr, out var v)) { int jahr = z.Jahr > 0 ? z.Jahr : f.Abreise.Year; if (jahr > K.Heute.Year) v.Vorgriff = Math.Max(0, v.Vorgriff - z.Rest); else if (jahr == K.Heute.Year) v.Rest = Math.Min(v.Beitrag, v.Rest + z.Rest); } }
            else if (z.Geber[0] == 'm' && int.TryParse(z.Geber.AsSpan(1), out int m)) MedienZurueck(m, z, geplatzt is not null);
            else if (_geberkasse.ContainsKey(z.Geber)) _geberkasse[z.Geber] += z.Rest;
            else if (z.Geber.StartsWith("person_", StringComparison.Ordinal)) { if (z.Rest > 0 && int.Parse(z.Geber.AsSpan(7), System.Globalization.CultureInfo.InvariantCulture) is var p && K.Bestand.Lebt(p)) Bekomme(p, z.Rest, Einnahme.Zurueck); }
            // ANNAHME: Kein guter Grund ist, wenn der Leiter absagt oder das Geld nicht reicht (P84)
            else if (z.Geber.StartsWith("stiftung", StringComparison.Ordinal) && geplatzt is Platzgrund.Abgesagt or Platzgrund.KeinGeld && _geld.Finde(f.Leiter) is { } g) g.AbgesagtAm = K.Heute;
        }
        if (geplatzt is null) NotiereRechte(f, k);
        else if (k.Verkauft) foreach (var m in _medien.Values.Where(m => m.Fahrt == f.Nr).ToArray()) MedienGeplatzt(m);
    }

    // ---- Nach der Tour ----------------------------------------------------------------------------------------------------------------------------------

    /// <summary>War diese Gruppe als Erste auf dem Berg?</summary>
    private bool WarenDieErsten(Fahrt f, Bergergebnis e)
    {
        if (e.Oben.Count == 0) return false;
        var c = K.Ruhm.ChronikAm(f.Ziel).FirstOrDefault(x => x.Art == Chronikart.Erstbesteigung);
        return c is null ? !K.Ruhm.SchonGeschafft(f.Ziel) : c.Tag >= f.BergAb && c.Wer.Any(e.Oben.Contains);
    }

    private void NachDemBerg(Fahrt f, Bergergebnis e)
    {
        string route = e.Route.Length > 0 ? e.Route : f.Route;
        bool erste = WarenDieErsten(f, e);
        var t = Treffer(f.Ziel, route, f.Leute, K.Heute.Year, erste, e.NeueRoute);
        int hoch = (int)K.Regeln.Berge[f.Ziel].Hoehe, schwer = 0;
        foreach (int w in f.Leute)
        {
            if (_geld.Finde(w) is not { } g) continue;
            foreach (var v in VertraegeVon(w)) v.Passte |= ZaehltFuer(v, t);
            if (!e.Oben.Contains(w)) continue;
            if (schwer == 0) { var (fels, eis) = Schwerste(f.Ziel, route); schwer = Math.Max(fels, eis); }
            g.Gemacht |= t & ~(Foerderziel.Talente | Foerderziel.Frauen);
            (g.WarHoch, g.WarSchwer) = (Math.Max(g.WarHoch, hoch), Math.Max(g.WarSchwer, schwer));
        }
        MedienNachDemBerg(f, e, erste);
    }

    // ---- Speichern -----------------------------------------------------------------------------------------------------------------------------------------

    partial void SchreibeGeber(JsonObject teil)
    {
        if (_vertraege.Count > 0) teil["vertraege"] = new JsonArray(_vertraege.Values.Select(v => (JsonNode?)v.Schreibe()).ToArray());
        if (_geberkasse.Count > 0) teil["geberkassen"] = new JsonArray(_geberkasse.SelectMany(x => new JsonNode?[] { x.Key, x.Value }).ToArray());
        teil["naechster"] = _naechsterVertrag;
        if (_medien.Count > 0) teil["medien"] = new JsonArray(_medien.Values.Select(v => (JsonNode?)v.Schreibe()).ToArray());
        if (_rechte.Count > 0) teil["rechte"] = new JsonArray(_rechte.Values.SelectMany(r => new JsonNode?[] { r.Fahrt, r.Leiter, (int)r.Stufe, r.Ende.DayNumber }).ToArray());
    }

    partial void LiesGeber(JsonObject teil)
    {
        _vertraege.Clear(); _vertragVon.Clear(); _geberkasse.Clear(); _medien.Clear(); _rechte.Clear();
        foreach (var n in teil["vertraege"]?.AsArray() ?? new JsonArray())
        {
            var v = Vertrag.Lies(n!);
            _vertraege.Add(v.Nr, v);
            if (!_vertragVon.TryGetValue(v.Wer, out var l)) _vertragVon[v.Wer] = l = new();
            l.Add(v);
        }
        if (teil["geberkassen"] is JsonArray g) for (int i = 0; i < g.Count; i += 2) _geberkasse[g[i]!.GetValue<string>()] = g[i + 1]!.GetValue<int>();
        _naechsterVertrag = teil["naechster"]?.GetValue<int>() ?? 1;
        foreach (var n in teil["medien"]?.AsArray() ?? new JsonArray()) { var m = Medienvertrag.Lies(n!); _medien.Add(m.Nr, m); }
        if (teil["rechte"] is JsonArray r) for (int i = 0; i < r.Count; i += 4) { int Z(int j) => r[i + j]!.GetValue<int>(); _rechte[Z(0)] = new Tourrechte(Z(0), Z(1), (Rechtestufe)Z(2), DateOnly.FromDayNumber(Z(3))); }
    }
}
