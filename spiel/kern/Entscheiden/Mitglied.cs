using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Entscheiden;

/// <summary>Wann er Sauerstoff nimmt. Das legt jeder vor der Tour fest, gegen den eigenen Plan nimmt er ihn nur, wenn sonst alles zu gefährlich ist (P170).</summary>
public enum Flaschenplan : byte { Nie, NurImNotfall, AmGipfeltag, AbHoehe }

/// <summary>Jemand in einer Gruppe am Berg: sein Körper und seine Ausrüstung, sein Charakter, sein Kopf und was er über den Berg weiß.</summary>
public sealed class Mitglied
{
    public Geher Geher { get; }
    public Wesen Wesen { get; }
    public Gemuet Gemuet { get; init; } = new();
    /// <summary>Wie er auf Berg und Karte schaut. Was Alter und Verschleiß kosten, ist schon abgezogen.</summary>
    public Blick Blick { get => Koerper.Alt > 0 || Wer.Verschleiss.Count > 0 ? _blick.MitAlter(Koerper) : _blick; init => _blick = value with { Fels = value.FelsLeicht, Eis = value.EisLeicht, SteilAb = 0 }; }
    private readonly Blick _blick = new();
    /// <summary>Seine eigene Karte. Ohne Angabe weiß er alles, wie es wirklich ist.</summary>
    public EigeneKarte? Karte { get; init; }
    /// <summary>Wie wichtig ihm dieses Ziel ist. Von Gipfel und Route zählt das höhere (P183).</summary>
    public Zielgewicht Ziel { get; set; } = Zielgewicht.Normal;
    public bool Spieler { get; init; }
    public Flaschenplan Flaschenplan { get; set; }
    /// <summary>Bei <see cref="Flaschenplan.AbHoehe"/>: ab dieser Höhe, also von einem bestimmten Lager an.</summary>
    public double FlascheAbM { get; set; } = 7000;
    /// <summary>Sein Atemgerät ist kaputt und nicht zu flicken (P170). Dann hilft auch eine volle Flasche nicht.</summary>
    public bool GeraetKaputt { get; internal set; }
    /// <summary>An diesem Tag nahm er zuletzt eine Schmerztablette, und an diesem blendete ihn zuletzt der Schnee.</summary>
    internal int SchmerzTag, GeblendetAm;
    /// <summary>Er wäre auf dieser Tour schon einmal fast gestorben, und die anderen haben es erlebt (P54).</summary>
    internal bool FastTot;
    /// <summary>Wem er auf dieser Tour schon beim Klettern geholfen hat, etwa mit Zug am Seil.</summary>
    internal readonly HashSet<int> Zog = new();
    /// <summary>Wer ihm Last abgenommen hat und wie viel (P130).</summary>
    internal (int Wer, double Kg)? Abgegeben;
    /// <summary>So geht er durch einen bestimmten Hang, weil der Spieler es so wollte. Überall sonst gehen sie, wie es vernünftig ist.</summary>
    internal (HashSet<(int Von, int Bis)> Wo, Bewegung.Abstand Wie)? Gang;
    /// <summary>An diesen Stellen steigt er vor, weil der Spieler es so wollte (FIX-15 B).</summary>
    internal HashSet<(int Von, int Bis)>? Voraus;
    internal bool SteigtVoraus(Bewegung.Stelle st) => Voraus?.Contains((st.FeldVon, st.FeldBis)) == true;
    /// <summary>An diesen Stellen sichern sie so, wie der Spieler es wollte (P170, FIX-15 D).</summary>
    internal Dictionary<(int Von, int Bis), Bewegung.Seilart>? Seilwunsch;
    internal Bewegung.Seilart? WunschSeil(Bewegung.Stelle st) => Seilwunsch is { } w && w.TryGetValue((st.FeldVon, st.FeldBis), out var a) ? a : null;
    internal Bewegung.Abstand? Wunschgang(Bewegung.Stelle st) => Gang is { } g && g.Wo.Contains((st.FeldVon, st.FeldBis)) ? g.Wie : null;
    /// <summary>Hat er Sauerstoff, den er auch nehmen kann?</summary>
    public bool HatLuft => !GeraetKaputt && Koerper.Sauerstoff.Summe > 0;
    /// <summary>Tagesrationen, die er noch hat.</summary>
    public double Rationen { get; set; } = 3;
    /// <summary>Mit Familie nimmt er weniger in Kauf, 0,7 bis 1 (P269).</summary>
    public double Familie { get; init; } = 1;
    /// <summary>Kommt er gerade von einer gescheiterten Tour (P297)?</summary>
    public bool NachScheitern { get => _nachScheitern || Koerper.NachScheitern; init => _nachScheitern = value; }
    private readonly bool _nachScheitern;
    public Func<int, double>? Vertraut { get; set; }
    public Func<int, double>? Mag { get; set; }
    /// <summary>Wie nah er jemandem steht. Ohne Angabe sind alle aus der Gruppe das eigene Team.</summary>
    public Func<int, Naehe>? Steht { get; set; }

    public Koerper Koerper => Geher.Koerper;
    public Kletterer Wer => Geher.Wer;
    public int Nummer => Geher.Wer.Nummer;
    public bool Lebt => !Geher.Koerper.Tot;
    public Naehe Naehe(int anderer) => Steht?.Invoke(anderer) ?? Entscheiden.Naehe.Team;

    public Mitglied(Geher geher, Wesen wesen) { Geher = geher; Wesen = wesen; }

    public static Mitglied Von(Geher g, Eigenschaften alle, WeltAmBerg? welt = null) => new(g, Wesenszuege.Von(g.Wer, alle)) { Blick = Blick.Von(g.Wer, alle), Karte = welt?.Karte(g.Wer.Nummer) };

    /// <summary>Wie es ihm in diesem Moment geht, so geht er in die Entscheidung.</summary>
    /// <summary>Auf diesem Weg kennt er schon alles bis vor diese Stelle. Was man weiß, vergisst man auf einer Tour nicht.</summary>
    internal (Weg? Weg, int Bis) Kennt;
    public Person Jetzt(DateTime jetzt) => Person.Von(Koerper, Wesen, Gemuet, Vertraut, Mag, jetzt);

    /// <summary>Er kommt nicht mehr von der Stelle, auch nicht nach einer Pause.</summary>
    public bool Hilflos => Lebt && Koerper.Energie > 0 && (Koerper.Gehen.Kann == Kann.GehtNicht || Koerper.KaumAnsprechbar);
}

/// <summary>Wie sie eine Stelle angehen.</summary>
public enum Technik : byte
{
    /// <summary>Frei, so schnell es ohne spürbares Risiko geht: ohne Seil, gleichzeitig am Seil oder gesichert, je Stelle.</summary>
    Ueblich,
    Schnell,
    /// <summary>Überall gesichert, auch wo sie es sonst lassen würden.</summary>
    Gesichert,
    /// <summary>An den Stellen, die frei höchstens jedes zweite Mal klappen, mit Haken (P126).</summary>
    Haken,
}
