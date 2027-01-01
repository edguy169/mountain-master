using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Platzhalter;
using MountainMaster.Kern.Karriere.Ruhm;

namespace MountainMaster.Tests.Karriere.Ruhm;

/// <summary>Eine Welt für die Prüfungen vom Ruhm: Ruhm und Leute sind echt, niemand plant etwas, und jede Tour geht so aus, wie es die Prüfung sagt.</summary>
internal sealed class Ruhmprobe
{
    public const string Everest = "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST", K2 = "OBJ_KARAKORAM_BALTORO_MUZTAGH_K2", Eiger = "OBJ_ALPS_BERNESE_ALPS_EIGER", Shisha = "OBJ_HIMALAYA_JUGAL_HIMAL_SHISHAPANGMA", Lhotse = "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_LHOTSE";
    public const string Heckmair = "ROUTE_EIGER_NORTH_FACE_HECKMAIR_ROUTE_1938_ROUTE", Suedsattel = "ROUTE_MOUNT_EVEREST_SOUTHEAST_RIDGE_SOUTH_COL";

    private sealed class Ruhe : PlanungPlatzhalter
    {
        private readonly Ruhmprobe _p; public Ruhe(Ruhmprobe p) => _p = p;
        protected override void Verbinde() { }
        protected override void Kommt(Mensch m) { }
        protected override void Lies(System.Text.Json.Nodes.JsonObject teil) { }
        public override void PlaneNeu(int wer) { }
        public override Vorsatz? Lebenstraum(int wer) => _p.Traum.GetValueOrDefault(wer) ?? null;
        public override Bedeutung Bedeutung(int wer) => _p.Wichtig.GetValueOrDefault(wer, Kern.Karriere.Bedeutung.SehrWichtig);
        public override IReadOnlyList<Vorsatz> Ziele(int wer) => Lebenstraum(wer) is { } t ? new[] { t } : Array.Empty<Vorsatz>();
    }
    private sealed class Freunde(Ruhmprobe p) : BeziehungenPlatzhalter, IBeziehungen
    {
        public override double Sympathie(int wer, int zu) => p.Mag.TryGetValue((wer, zu), out double s) ? s : base.Sympathie(wer, zu);
        public override bool Kennt(int wer, int zu) => p.Mag.ContainsKey((wer, zu)) || base.Kennt(wer, zu);
        public override IReadOnlyList<int> Bekannte(int wer) => base.Bekannte(wer).Concat(p.Mag.Keys.Where(k => k.Item1 == wer).Select(k => k.Item2)).Where(K.Bestand.Lebt).Distinct().Order().ToArray();
        public int PartnerNummer(int wer) => p.Partner.GetValueOrDefault(wer);
        public IReadOnlyList<DateOnly> KinderVon(int wer) => p.Kinder.TryGetValue(wer, out var l) ? l : Array.Empty<DateOnly>();
        public IReadOnlyList<int> Rivalen(int wer) => p.Gegner.TryGetValue(wer, out var l) ? l : Array.Empty<int>();
        public override int? Mentor(int wer) => p.Lehrer.TryGetValue(wer, out int m) ? m : null;
    }
    private sealed class Uhr(Ruhmprobe p) : ZeitPlatzhalter
    {
        protected override void Verbinde() { base.Verbinde(); Faellig("zeit/probe", v => { var f = K.Fahrten.Finde((int)v.Zahl)!; if (f.Nr != p._meine) { BeendeBerg(f, Bergergebnis.Umgekehrt); return; } p.VorDemEnde?.Invoke(f); BeendeBerg(f, p.Ausgang(f)); }); }
        public override Reiseweg Reise(int wer, string ziel, DateOnly tag) => new(1, 1, 50, .5);
        public override void RechneBerg(Fahrt f) => Merke(f.BergBis, "zeit/probe", 0, f.Nr);
    }
    private sealed class Seiten : SeitenPlatzhalter { public override int Version => 1; public override bool FragtSpieler => true; }
    public sealed class Ohr : Thema { public override string Kennung => "ohr"; public readonly List<Meldung> Alle = new(); protected override void Verbinde() => Auf<Meldung>(Alle.Add); }

    public readonly Dictionary<int, Vorsatz?> Traum = new(); public readonly Dictionary<int, Bedeutung> Wichtig = new(); public readonly Dictionary<(int, int), double> Mag = new(); public readonly Dictionary<int, int> Lehrer = new(), Partner = new(); public readonly Dictionary<int, DateOnly[]> Kinder = new(); public readonly Dictionary<int, int[]> Gegner = new();
    public Func<Fahrt, Bergergebnis> Ausgang = _ => Bergergebnis.Umgekehrt; public Action<Fahrt>? VorDemEnde;
    public Karrierewelt K { get; private set; } = null!; public Ohr O { get; private set; } = null!;
    public Ruhmthema R => (Ruhmthema)K.Ruhm;
    public Themenwahl Themen => (MitGeld ? Themenwahl.Nur("ruhm", "leute", "geld") : Themenwahl.Nur("ruhm", "leute")).Statt("planung", () => new Ruhe(this)).Statt("beziehungen", () => new Freunde(this)).Statt("zeit", () => new Uhr(this)).Statt("seiten", () => new Seiten()).Und(() => O = new Ohr());

    /// <summary>Mit echtem Geld fährt nicht mit, wer es nicht bezahlen kann.</summary>
    public bool MitGeld;
    public static Ruhmprobe Neu(bool spieler = false, int leute = 250, long saat = 1, bool geld = false) { var p = new Ruhmprobe { MitGeld = geld }; p.K = Weltprobe.Neu(leute, saat, p.Themen, spieler); return p; }
    public void Lade() => K = Weltprobe.NeuGeladen(K, Themen);

    public int Wer(string name) => K.Bestand.Alle.First(m => m.Name == name).Nummer;
    /// <summary>Gewöhnliche Leute ohne großen Namen.</summary>
    public int[] Leute(int zahl, bool? frau = false) { var l = Gewoehnlich(frau).Where(w => !_schon.Contains(w)).Take(zahl).ToArray(); _schon.UnionWith(l); return l; }
    /// <summary>Die Expeditionen, die 1963 schon unterwegs waren, kehren hier alle um.</summary>
    private int _meine; private readonly HashSet<int> _schon = new();
    private IEnumerable<int> Gewoehnlich(bool? frau) => K.Bestand.Lebende.Where(m => m.Art == Personenart.Kletterer && m.Nummer != K.Spieler && K.Ruhm.Lebenswerk(m.Nummer) < 1000 && K.Leute.KannKlettern(m.Nummer) && (frau is null || m.Kletterer.Frau == frau) && K.Fahrten.Von(m.Nummer).Count == 0 && K.Bestand.Alter(m.Nummer) < 40).Select(m => m.Nummer);

    /// <summary>Schickt diese Leute los und lässt die Welt laufen, bis sie wieder da sind.</summary>
    public Fahrt Tour(string ziel, string route, int[] leute, Func<Fahrt, Bergergebnis> ausgang, Fahrtart art = Fahrtart.Tour, int tage = 5, DateOnly? ab = null)
    {
        Ausgang = ausgang; var plan = K.Fahrten.Plane(new Fahrtplan("planung", art, ziel, route, leute[0], leute, ab ?? K.Heute.AddDays(1), tage)); var f = plan.Fahrt ?? throw new PruefungFehlt("konnten nicht: " + string.Join(", ", plan.Verhindert));
        _meine = f.Nr;
        while (K.Fahrten.Finde(f.Nr) is not null) { K.Weiter(1); if (f.Stand == Fahrtstand.Hinreise && f.Leute.Count < leute.Length || O.Alle.OfType<NichtDabei>().FirstOrDefault(m => m.Fahrt.Nr == f.Nr) is not null) throw new PruefungFehlt("fährt nicht mit: " + string.Join(", ", O.Alle.OfType<NichtDabei>().Select(n => $"{n.Wer} {n.Grund}"))); } return f;
    }
    public static Func<Fahrt, Bergergebnis> Oben(DateOnly? am = null, bool neu = false, bool flaschen = false, params int[] wer) => f => new Bergergebnis(wer.Length > 0 ? wer : f.Leute.ToArray(), am ?? f.BergBis, f.Route, neu, flaschen);
}
