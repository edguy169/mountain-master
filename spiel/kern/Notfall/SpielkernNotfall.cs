using System.Text.Json.Nodes;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Notfall;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

/// <summary>Was der Rechenkern zum Notfall hält (S4.4): Rettung nach Gegend und Jahr, Einsätze, Verschwundene.</summary>
public sealed partial class Spielkern
{
    private Notfallregeln? _notfallregeln; private Datenbestand? _notfallAus;
    public Notfallregeln Notfallregeln
    {
        get { var d = Daten ?? throw new InvalidOperationException("Der Kern ist noch nicht gestartet"); if (_notfallregeln is null || !ReferenceEquals(d, _notfallAus)) (_notfallregeln, _notfallAus) = (new Notfallregeln(n => d[n], Entscheidung, Leiterregeln.Krise), d); return _notfallregeln; }
    }

    /// <summary>Alle, die am Berg geblieben sind, in allen Gegenden.</summary>
    public Verschollene Verschollene { get; private set; } = new();
    /// <summary>Einsätze der Rettung, die noch niemand bezahlt hat. Wer abrechnet, leert die Liste (P151).</summary>
    public List<Rettungseinsatz> Einsaetze { get; } = new();
    /// <summary>Wer wen gerettet oder zurückgelassen hat. Wer es in die Welt einträgt, leert die Liste.</summary>
    public List<Berganlass> Berganlaesse { get; } = new();
    /// <summary>Lawinen, die jemanden am Berg erfasst haben, mit allem für Schuld und Geschichten (LAWINEN L5 Punkt 8). Wer es in die Welt einträgt, leert die Liste.</summary>
    public List<Leiten.Tourlawine> Berglawinen { get; } = new();
    /// <summary>Von welchem Land aus der Berg angegangen wird, wenn er auf einer Grenze steht, etwa China am Everest. Ohne Angabe gilt das erste der Karte.</summary>
    public string? LandDerSeite { get; set; }

    /// <summary>Wer zuhause auf jemanden wartet und ihn irgendwann vermisst, auch wenn er nichts gesagt hat, null heißt niemand. Setzt die Welt, eine einzelne Tour hat kein Zuhause.</summary>
    public Func<int, Zuhause?>? WerWartetZuhause { get; set; }

    /// <summary>Wer hier und in diesem Jahr von außen kommt.</summary>
    public Rettungsdienst Rettungsdienst => Notfallregeln.Dienst(Notfallregeln.Region(Notfallregeln.Kartennummer(Gelaende!.Ordner), LandDerSeite), Welt!.Jahr.Jahr) switch { var d when KriegHier?.Invoke() == true => d with { Stufe = Rettungsstufe.Niemand }, var d => d };
    /// <summary>Ist hier gerade Krieg? Dann kommt keine Rettung, auch kein Hubschrauber (P76, REDWM 51). Das sagt die Karriere, ohne sie ist nie Krieg.</summary>
    public Func<bool>? KriegHier { get; set; }

    private Notfalldienst Notdienst()
    {
        var n = new Notfalldienst(Notfallregeln, Rettungsdienst) { Bezahlt = Einsaetze.Add, WerWartet = WerWartetZuhause, Merkt = Berganlaesse.Add, Lawine = Berglawinen.Add, Bleibt = t => Verschollene.Dazu(t), Vorbei = KommtVorbei, GehtageBisTelefon = Expedition?.Gehtage ?? 0, Denkt = (wer, zu, vertrauen, sympathie) => Beziehungen.Aendere(wer, zu, vertrauen, sympathie) };
        if (Expedition is not null) n.Andere.Add(new Lagerhelfer(() => Expedition, () => _expeditionskarte)); return n;
    }

    private IReadOnlyList<ToterAmBerg> KommtVorbei(Berggruppe g, IReadOnlyList<int> felder)
    {
        if (Verschollene.Alle.Count == 0) return Array.Empty<ToterAmBerg>(); var tag = DateOnly.FromDateTime(g.Jetzt); double uhr = g.Jetzt.TimeOfDay.TotalHours; var v = Unterwegs.Rechnung.V; var schnee = v.Schnee(tag, uhr);
        var l = Verschollene.Vorbei(Notfallregeln.Verschollen, Gelaende!, felder, g.Lebende.FirstOrDefault()?.Nummer ?? 0, tag, v.Um(felder[0], tag, uhr).SchlechteSicht, f => Welt!.Schnee.Stufe(schnee.Neuschnee(f)) != Schneestufe.Keiner); foreach (var t in l) Verschollene.Gefunden(Notfallregeln.Verschollen, t, tag, Wuerfel); return l;
    }

    /// <summary>
    /// Er kam ins leere Lager zurück und geht allein los, Tag für Tag mit dem echten Körper und dem echten Wetter (P192). Gibt die Tage bis ins erste Dorf, null wenn er es nicht erreicht.
    /// </summary>
    /// <param name="berg">Name des Bergs, danach richten sich die Gehtage bis ins Dorf.</param>
    /// <param name="rationen">Was im Lager liegen blieb.</param>
    public int? GehtAlleinHeim(int nummer, string berg, double rationen, DateOnly tag, double lagerhoehe, double dorfhoehe, bool unbewohnt = false)
    {
        bool winter = Gelaende!.Suedhalbkugel ? tag.Month is >= 6 and <= 8 : tag.Month is 12 or <= 2; var tage = Notfallregeln.Heimweg.Gehe(Koerperregeln, Koerper(nummer), Notfallregeln.Heimweg.DorfGehtage(berg, unbewohnt), rationen, tag, winter, (h, d) => Umgebung.Aus(Welt!.Wetter, Welt.Zone, h, d, 2), a => lagerhoehe + (dorfhoehe - lagerhoehe) * a, Wuerfel);
        if (tage is { } t && Expedition is { } x && Notfallregeln.Heimweg.DorfGehtage(berg, unbewohnt) is { } dorf) SchicktBoten(x, nummer, tag.AddDays(t), dorf); return tage;
    }

    /// <summary>
    /// Er ist im ersten Dorf, und ein Bote läuft der Expedition nach (P192). Holt er sie vor der Straße ein, ist die Trauer vorbei, solange sonst niemand gestorben ist. Sonst erfahren sie es erst zuhause.
    /// ANNAHME: Sie haben zwei Tage gepackt und gehen eine Etappe am Tag. Auf den Tag genau gerechnet wird es nicht, die Trauer endet beim Abrechnen.
    /// </summary>
    private void SchicktBoten(Expedition x, int nummer, DateOnly imDorf, double dorf)
    {
        double gegangen = imDorf.DayNumber - x.Heute.DayNumber - Notfallregeln.PackenTage; if (gegangen >= x.Gehtage || Notfallregeln.Heimweg.BoteErreicht(gegangen - dorf, x.Gehtage - gegangen) is not { } t) return;
        int fort = imDorf.AddDays((int)Math.Ceiling(t)).DayNumber - x.Heute.DayNumber; var da = x.Da.Where(l => l.Nummer != nummer).ToArray(); if (da.Length == 0) return; x.Ereignisse.Add(Bergereignis.Neu("berg.todgeglaubter_zurueck", imDorf.AddDays((int)Math.Ceiling(t)), 12, x.Lager[0].Feld, new[] { nummer }, null, da.Select(l => l.Nummer).ToArray()).Mit(("tage", fort > 0 ? fort : null), ("womit", "bote")));
        if (x.Leute.All(l => l.M.Lebt)) foreach (var l in da) l.M.Gemuet.Trauer = 0;
    }

    private const string NotfallImStand = "notfall";
    private void SpeichereNotfall(JsonObject stand)
    {
        var o = new JsonObject { ["tote"] = Verschollene.Speichern(), ["einsaetze"] = new JsonArray(Einsaetze.Select(e => (JsonNode?)new JsonArray(e.Tag.DayNumber, e.Region, (int)e.Stufe, e.Fluege, e.KostenM, e.Gerettet, e.RetterVerletzt, new JsonArray(e.Fuer.Select(x => (JsonNode?)x).ToArray()))).ToArray()), ["lager"] = SpeichereLagernot() };
        if (Berganlaesse.Count > 0) o["anlaesse"] = new JsonArray(Berganlaesse.SelectMany(a => new JsonNode?[] { a.Wem, a.Von, (int)a.Art }).ToArray());
        if (Berglawinen.Count > 0) o["lawinen"] = System.Text.Json.JsonSerializer.SerializeToNode(Berglawinen);
        if (LandDerSeite is not null) o["seite"] = LandDerSeite; stand[NotfallImStand] = o;
    }
    /// <summary>Ältere Spielstände haben noch keinen Notfall.</summary>
    private void LadeNotfall(JsonObject stand)
    {
        Verschollene = new(); Einsaetze.Clear(); Berganlaesse.Clear(); Berglawinen.Clear(); LandDerSeite = null; _lagernot.Clear(); _getragen.Clear(); if (stand[NotfallImStand] is JsonObject o)
            try
            {
                Verschollene = Verschollene.Laden(o["tote"] as JsonArray); LandDerSeite = o["seite"]?.GetValue<string>(); LadeLagernot(o["lager"] as JsonArray);
                foreach (var a in (o["anlaesse"]?.AsArray() ?? new JsonArray()).Chunk(3)) Berganlaesse.Add(new(a[0]!.GetValue<int>(), a[1]!.GetValue<int>(), (Berganlassart)a[2]!.GetValue<int>()));
                if (o["lawinen"] is { } la) Berglawinen.AddRange(System.Text.Json.JsonSerializer.Deserialize<List<Leiten.Tourlawine>>(la)!);
                foreach (var x in o["einsaetze"]!.AsArray()) Einsaetze.Add(new(DateOnly.FromDayNumber(x![0]!.GetValue<int>()), x[1]!.GetValue<string>(), (Rettungsstufe)x[2]!.GetValue<int>(), x[3]!.GetValue<int>(), x[4]!.GetValue<double>(), x[7]!.AsArray().Select(y => y!.GetValue<int>()).ToArray(), x[5]!.GetValue<bool>(), x[6]!.GetValue<int>()));
            }
            catch (Exception e) when (e is NullReferenceException or InvalidOperationException or FormatException or ArgumentException or IndexOutOfRangeException) { throw new SpielstandException(e, "spielstand.kaputt", ("grund", e.Message)); }
        if (Bergtour is { } t && t.Rettung is null) t.Rettung = Notdienst();
    }
}
