using MountainMaster.Kern;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Karriere.Platzhalter;

namespace MountainMaster.Tests.Karriere.Geld;

/// <summary>Eine Welt für die Prüfungen vom Geld: Das Geld ist echt, alles andere antwortet so, wie es die Prüfung sagt.</summary>
internal sealed class Geldprobe
{
    public const string Everest = "OBJ_HIMALAYA_KHUMBU_MAHALANGUR_HIMAL_MOUNT_EVEREST", Eiger = "OBJ_ALPS_BERNESE_ALPS_EIGER";

    /// <summary>Was die anderen Themen über alle sagen, die hier nachgetragen sind.</summary>
    public readonly Dictionary<int, Bedeutung> Wichtig = new();
    public readonly Dictionary<int, int> Kinder = new();
    public readonly HashSet<int> Partner = new();
    public readonly Dictionary<int, double> Lebenswerk = new(), Ruhm = new(), Ansehen = new();
    public readonly Dictionary<(int, int), double> Sympathie = new();
    /// <summary>Was der Spieler vom Geld erfährt.</summary>
    public readonly List<TextRef> Tagebuch = new();

    public Karrierewelt K { get; private set; } = null!;
    public Geldthema G => (Geldthema)K.Geld;
    public int Ich;

    internal sealed class StillePlanung(Geldprobe p) : PlanungPlatzhalter
    {
        protected override void Verbinde() { }
        protected override void Kommt(Mensch m) { }
        protected override void Lies(System.Text.Json.Nodes.JsonObject teil) { }
        public override void PlaneNeu(int wer) { }
        public override Bedeutung Bedeutung(int wer) => p.Wichtig.GetValueOrDefault(wer, MountainMaster.Kern.Karriere.Bedeutung.Hobby);
        public override Vorsatz? Lebenstraum(int wer) => null;
    }
    private sealed class Familie(Geldprobe p) : BeziehungenPlatzhalter, IBeziehungen
    {
        public override bool HatPartner(int wer) => p.Partner.Contains(wer);
        public override int Kinder(int wer) => p.Kinder.GetValueOrDefault(wer);
        /// <summary>Wie in der Vorlage: ein Partner mit Hilfsarbeit, mit Kindern bleibt er zuhause.</summary>
        Partnerarbeit? IBeziehungen.Partnerarbeit(int wer) => HatPartner(wer) && Kinder(wer) == 0 ? new(MountainMaster.Kern.Karriere.Geld.Berufe.Hilfsarbeit, 1) : null;
        public override double Sympathie(int wer, int zu) => p.Sympathie.GetValueOrDefault((wer, zu), 50);
        public void Notiere(int wer, TextRef text) => p.Tagebuch.Add(text);
    }
    private sealed class Name(Geldprobe p) : RuhmPlatzhalter
    {
        public override double Lebenswerk(int wer) => p.Lebenswerk.GetValueOrDefault(wer);
        public override double Ruhm(int wer) => p.Ruhm.GetValueOrDefault(wer);
        public override double Ansehen(int wer) => p.Ansehen.GetValueOrDefault(wer);
    }
    /// <summary>So viele Tage länger als geplant dauert es am Berg, für die nächste Fahrt.</summary>
    public int Verspaetung;
    private sealed class Uhr(Geldprobe p) : ZeitPlatzhalter
    {
        protected override void Verbinde() { base.Verbinde(); Faellig("zeit/ende", v => { if (K.Fahrten.Finde((int)v.Zahl) is { Stand: Fahrtstand.AmBerg } f) BeendeBerg(f, p.Oben ? new Bergergebnis(f.Leute.Where(K.Bestand.Lebt).ToArray(), K.Heute, f.Route) : Bergergebnis.Umgekehrt); }); }
        public override Reiseweg Reise(int wer, string ziel, DateOnly tag) => p.Weg ?? base.Reise(wer, ziel, tag);
        public override void RechneBerg(Fahrt f) { Merke(f.BergBis.AddDays(p.Verspaetung) is var t && t < K.Heute ? K.Heute : t, "zeit/ende", 0, f.Nr); p.Verspaetung = 0; }
    }
    /// <summary>Ist etwas gesetzt, ist jede Reise so.</summary>
    public Reiseweg? Weg = new(1, 1, 50, .5);
    public bool Oben = false;
    private sealed class Seiten : SeitenPlatzhalter { public override int Version => 1; public override bool FragtSpieler => true; public override bool SpieltAmBerg => false; }

    public static Geldprobe Neu(bool spieler = false, long saat = 1, int leute = 150, string land = "GERMAN", string ort = "München", int alter = 30)
    {
        var p = new Geldprobe();
        var kern = KletterHilfe.Neu(saat);
        int ich = spieler ? Mensch(kern, land, ort, alter).Nummer : 0;
        p.K = kern.BeginneKarriere(new Karriereangaben(leute, ich, saat, p.Wahl()));
        p.Ich = ich;
        return p;
    }

    public Themenwahl Wahl() => Themenwahl.Nur("geld").Statt("planung", () => new StillePlanung(this)).Statt("beziehungen", () => new Familie(this)).Statt("ruhm", () => new Name(this)).Statt("zeit", () => new Uhr(this)).Statt("seiten", () => new Seiten());

    /// <summary>Jemand mit genau diesen Eigenschaften, ohne Talent und mit mittlerem Können.</summary>
    public static Kletterer Mensch(Spielkern kern, string land, string ort, int alter, params string[] zuege)
    {
        var k = kern.NeuerKletterer().Fertig(kern.Kartei, kern.Wuerfel);
        (k.Land, k.Heimat, k.Talent, k.Schwerpunkt) = (land, ort, Talentstufe.Normal, Schwerpunkt.Allrounder);
        var heute = kern.Karrierewelt?.Heute ?? Karriereangaben.Beginn;
        k.Geburtstag = heute.AddYears(-alter).AddDays(-45);
        k.Eigenschaften.Clear();
        foreach (string z in zuege) k.Eigenschaften.Add(kern.Anlage.Eigenschaften.Alle.First(e => e.NameInDaten.Equals(z, StringComparison.OrdinalIgnoreCase)).Nr);
        for (int i = 0; i < 10; i++) k.Koennen[i] = 3;
        return k;
    }

    /// <summary>Nimmt jemanden in die laufende Welt auf, mit diesem Beruf und Geld.</summary>
    public int Dazu(string beruf, int geld = 1000, string land = "GERMAN", string ort = "München", int alter = 30, Bedeutung wichtig = Bedeutung.Hobby, bool partner = false, int kinder = 0, params string[] zuege)
    {
        var k = Mensch(K.Kern, land, ort, alter, zuege);
        Wichtig[k.Nummer] = wichtig;
        if (partner) Partner.Add(k.Nummer);
        if (kinder > 0) Kinder[k.Nummer] = kinder;
        K.Bestand.Nimm(k);
        G.BeginneMit(k.Nummer, beruf, geld);
        return k.Nummer;
    }

    public void Bis(int jahr, int monat, int tag) { var ziel = new DateOnly(jahr, monat, tag); while (K.Heute < ziel) K.BisZu(ziel); }
    public static DateOnly T(int jahr, int monat, int tag) => new(jahr, monat, tag);
    public static void Etwa(double soll, double ist, double anteil, string text) => Ist.Wahr(Math.Abs(ist - soll) <= Math.Abs(soll) * anteil + 1e-6, FormattableString.Invariant($"{text} (soll {soll:0}, ist {ist:0.#})"));
}
