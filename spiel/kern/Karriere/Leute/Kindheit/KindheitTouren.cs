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
        var plan = Lehrplan.Hole(id) ?? throw new ArgumentException("Diese Tour gibt es nicht: " + id); var alt = Lehrtour; Lehrtour = new Lehrtour(_kern, this, plan, teil); if (alt is not null) foreach (var (n, w) in alt.Gaeste) Lehrtour.Gaeste[n] = w;
        if ((plan.Mit.Contains("opa") || plan.Lektionen.Any(x => x.Wer == "opa")) && !Lehrtour.Gaeste.ContainsKey("opa")) Lehrtour.Gaeste["opa"] = ErschaffeOpa(); return Lehrtour;
    }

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
    private void NachPruefung(int alter)
    {
        PruefungGeschafft = _geprueft == true; FreundGeschafft = Freund != 0 && _freundGeprueft; if (PruefungGeschafft) _bestandenMit = alter; _folge = PruefungGeschafft ? "karriere_leute.folge_treffen_geschafft" : "karriere_leute.folge_treffen_nicht"; if (FreundGeschafft) _was.Add("freund_geschafft");
    }
}
