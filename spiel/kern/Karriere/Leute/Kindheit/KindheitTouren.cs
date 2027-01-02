namespace MountainMaster.Kern.Karriere.Leute;

/// <summary>Wie man anfängt: die ganze Kindheit, oder gleich mit 18. Dann läuft alles davor von selbst.</summary>
public enum Kindheitsart : byte { Ganz, Gleich18 }

// Die festen Touren wirklich gehen (WM-KIND). Die Geschichte selbst steht in KindheitSzenen
public sealed partial class Kindheit
{
    public Kindheitsart Weg { get; internal set; }
    /// <summary>Die feste Tour, die gerade läuft, sonst nichts.</summary>
    public Lehrtour? Lehrtour { get; internal set; }
    private bool _gegangen; private bool? _geprueft; private bool _freundGeprueft;

    /// <summary>Welche feste Tour zu dieser Szene gehört. Leer, wenn es nur eine Szene ist.</summary>
    private static string Lehrplanname(Szene s, bool gutGenug)
    {
        string id = s.Kennung switch { "tour_7" => "7", "tour_9" => "9", "tour_11" => "11", "wand" => "12", "eis" => "13", "tour_14" => "14", "hoch" => "15", "treffen_16" or "treffen_17" when gutGenug => "16", "gross" => "17", _ => "" };
        return id.Length > 0 && Lehrplan.Hole(id) is not null ? id : "";
    }

    /// <summary>Wer gleich mit 18 anfängt, hat davor eine ganz gewöhnliche Jugend hinter sich. Endet sie böse, war es eben eine andere.</summary>
    internal void BisAchtzehn() { while (Jetzt is { } s && s.Kennung != "ende") { _ruhig = true; Antworte(s.Vorschlag); _ruhig = false; } }
    private bool _ruhig;

    internal void Lerne(string was) => _gelernt.Add(was);

    /// <summary>Wo diese Tour auf unseren Karten liegt. Mit 9 ist es der nächste Klettergarten zum Wohnort.</summary>
    public Kindertour? AufDerKarte(string tour, int teil = 0) => tour == "9" ? _d.GetProperty("klettergaerten").TryGetProperty(Ich.Heimat, out var kg) ? Kindertouren.Lies(kg) : null : Kindertouren.Hole(_d, Region, tour + (teil == 0 ? "" : "b"));

    /// <summary>Die feste Tour beginnt. Die Leute dafür stehen danach in der Kartei.</summary>
    internal Lehrtour BeginneLehrtour(string id, int teil = 0)
    {
        var plan = Lehrplan.Hole(Plan(id, teil)) ?? throw new ArgumentException("Diese Tour gibt es nicht: " + id); var alt = Lehrtour; Lehrtour = new Lehrtour(_kern, this, plan, teil); if (alt is not null) foreach (var (n, w) in alt.Gaeste) Lehrtour.Gaeste[n] = w;
        if ((plan.Mit.Contains("opa") || plan.Lektionen.Any(x => x.Wer == "opa")) && !Lehrtour.Gaeste.ContainsKey("opa")) Lehrtour.Gaeste["opa"] = ErschaffeOpa(); if (Region == "Kalifornien") Lehrtour.Marke("wand");
        if ((plan.Mit.Contains("zweiter") || id == "18" && PruefungGeschafft) && !Lehrtour.Gaeste.ContainsKey("zweiter")) Lehrtour.Gaeste["zweiter"] = ErschaffeZweiten(); if (id == "16" && FreundKommtMit(id) && Besteht(_freundKoennen, true)) Lehrtour.Marke("freund_geschafft"); return Lehrtour;
    }
    /// <summary>Welcher Lehrplan zu diesem Teil gehört. Wo es keinen leichten hohen Berg davor gibt, geht es gleich zum großen Ziel. Wo es mit 13 zwei Touren gibt, kommt zuerst die mit Haken.</summary>
    internal string Plan(string id, int teil) => id == "17" && (teil == 1 || AufDerKarte(id, 1) is null) ? "17b" : id == "13" && teil == 0 && AufDerKarte(id, 1) is not null ? "13h" : id;
    /// <summary>Zum zweiten Mentor kommt der Freund nur mit, wenn er gut genug ist, und auf die große Tour nur, wenn er die Prüfung geschafft hat (P188).</summary>
    public bool FreundKommtMit(string id) => Freund != 0 && (id switch { "16" => GutGenug(_freundKoennen), "17" or "17b" => FreundGeschafft, "18" => FreundGeschafft || !PruefungGeschafft, _ => true });
    /// <summary>Die erste neue Route mit 18: 0 noch offen, 1 abgelehnt, 2 gegangen oder übersprungen.</summary>
    public int NeueRoute { get; internal set; }
    /// <summary>Wie die erste neue Route ausging: oben, nicht oder tot, leer wenn man sie nicht gegangen ist.</summary>
    public string NeueRouteAusgang { get; internal set; } = "";
    /// <summary>Wände, die sich für eine neue Linie eignen, die beste zuerst: mit dem zweiten Mentor schwer, mit dem ersten leicht (P188).</summary>
    public IReadOnlyList<(string Karte, string Route)> NeueWaende => _d.GetProperty("neue_route").GetProperty(Region).GetProperty(PruefungGeschafft ? "schwer" : "leicht").EnumerateArray().Select(x => (x[0].GetString()!, x[1].GetString()!)).ToArray();
    /// <summary>So schwer ist die schwerste Stelle auf der Route des zweiten Mentors: einen Punkt schwerer als das, was man kann.</summary>
    public int Pruefungsschwere => (int)Math.Max(_koennen[(int)Faehigkeit.Fels], _koennen[(int)Faehigkeit.Eis]) + _d.GetProperty("mentor_2").GetProperty("pruefung").GetProperty("schwerste_stelle_ueber_koennen").GetInt32();
    internal int Hoechstversuche => _e.GetProperty("pruefung").GetProperty("versuche").GetInt32();
    /// <summary>Ein Versuch der Prüfung: ja drüber, nein verletzt oder der letzte vertan, null noch einmal.</summary>
    internal bool? EinVersuch(int nr) { var p = _e.GetProperty("pruefung"); if (_w.Random() < p.GetProperty("chance_je_versuch").GetDouble()) return true; return _w.Random() < p.GetProperty("verletzt_je_sturz").GetDouble() || nr >= Hoechstversuche ? false : null; }
    /// <summary>Den zweiten Mentor gibt es als Figur erst in der Welt. Für seine Touren steht er so lange in der Kartei, mit den Werten, die er dort hat.</summary>
    private int ErschaffeZweiten()
    {
        var f = _kern.Karriereregeln.Figuren[ZweiterMentor]; var geboren = DateOnly.ParseExact(f.GetProperty("birth_date").GetString()!, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture); string land = f.GetProperty("modern_origin_id").GetString()!, ort = f.GetProperty("home_subregion_id").GetString()!;
        var z = new Wuerfler(_kern.Anlage, _kern.Kartei, _r).Wuerfle(new Zufall(ZweiterMentor), Karriereangaben.Beginn, land, false, new Vorgabe(Math.Max(18, Karriereangaben.Beginn.Year - geboren.Year), Ort: _kern.Anlage.Namen.GibtOrt(land, ort) ? ort : null, Werte: Begriffe.FaehigkeitCodes.Select(c => (byte)f.GetProperty("skills").GetProperty(c).GetInt32()).ToArray(), Frau: false));
        int i = ZweiterMentor.IndexOf(' '); (z.Vorname, z.Nachname, z.Geburtstag) = (ZweiterMentor[..i], ZweiterMentor[(i + 1)..], geboren); return z.Nummer;
    }

    /// <summary>Mit 14 sucht man selbst aus: Karte und Route der leichten Ziele in der eigenen Gegend.</summary>
    public IReadOnlyList<(string Karte, string Route)> ZurAuswahl => _d.GetProperty("auswahl_mit_14").GetProperty(Region).EnumerateObject().SelectMany(k => k.Value.EnumerateArray().Select(r => (k.Name, r.GetString()!))).ToArray();
    /// <summary>Er geht vor dem Losgehen zurück in die Geschichte. Die Tour steht danach noch bevor.</summary>
    internal void BrichLehrtourAb() { if (Lehrtour is not { } t) return; t.Loese(); foreach (int n in t.Gaeste.Values) if (_kern.Kartei.Finde(n) is { } g) _kern.Kartei.Entferne(g); Lehrtour = null; }

    /// <summary>Den Opa gibt es nur auf den Touren der Kindheit, in die Welt kommt er nicht mit. Er ist immer derselbe, sein Gesicht und sein Name hängen an der eigenen Figur.</summary>
    private int ErschaffeOpa()
    {
        var ich = Ich; var w = new Zufall($"{ich.Zahl}/opa"); var o = new Wuerfler(_kern.Anlage, _kern.Kartei, _r).Wuerfle(w, Karriereangaben.Beginn, ich.Land, false, new Vorgabe(45, 20, 4, Ort: Heimat(_kern, Region, ich.Heimat).Liste, Nachname: ich.Nachname, Liste: ich.Namensliste, Frau: false));
        (o.Heimat, o.Geburtstag) = (ich.Heimat, new DateOnly(OpaGeboren, 5, 1)); return o.Nummer;
    }
    private const int OpaGeboren = 1887;

    /// <summary>Die Tour ist vorbei oder wird übersprungen. Danach geht die Geschichte weiter.</summary>
    /// <param name="gegangen">Hat man sie wirklich gemacht? Sonst gilt sie wie bisher als gemacht.</param>
    internal void NachLehrtour(bool gegangen)
    {
        if (Lehrtour is { } t) { t.Loese(); foreach (int n in t.Gaeste.Values) if (_kern.Kartei.Finde(n) is { } g) _kern.Kartei.Entferne(g); if (t.Hat("geprueft")) (_geprueft, _freundGeprueft) = (t.Hat("geschafft"), t.Hat("freund_geschafft")); }
        Lehrtour = null; _gegangen = gegangen; try { if (Jetzt is { } j) Antworte(j.Vorschlag); } finally { _gegangen = false; _geprueft = null; }
    }
    /// <summary>So viele Tage war man dieses Jahr schon selbst unterwegs.</summary>
    public double SelbstUnterwegs => _gespielt;
    /// <summary>Eine eigene Tour ist vorbei. Die Geschichte steht noch an derselben Stelle, man kann gleich wieder los.</summary>
    internal void NachEigenerTour(IReadOnlyList<Fern.Lernstoff> gelernt, double tage, int stufe, double wert, bool oben, bool verletzt, bool gestorben, bool freundGestorben)
    {
        _was.Clear(); EigeneTour(gelernt, tage, stufe, wert, gestorben, freundGestorben); if (gestorben) return; if (verletzt) { _verletzt = Math.Max(_verletzt, _e.GetProperty("verletzt_kostet").GetDouble()); _was.Add("verletzt"); } if (freundGestorben) _was.Add("freund_tot");
        _folge = tage <= 0 ? "" : oben ? "karriere_kindheit.eigene_oben" : verletzt || freundGestorben ? "karriere_kindheit.eigene_unfall" : "karriere_kindheit.eigene_nicht"; Ich.Koennen = Ganze(_koennen, Ich.Talent, Ich.Schwerpunkt);
    }
    private void NachPruefung(int alter)
    {
        PruefungGeschafft = _geprueft == true; FreundGeschafft = Freund != 0 && _freundGeprueft; if (PruefungGeschafft) _bestandenMit = alter; _folge = PruefungGeschafft ? "karriere_leute.folge_treffen_geschafft" : "karriere_leute.folge_treffen_nicht"; if (FreundGeschafft) _was.Add("freund_geschafft");
    }
}
