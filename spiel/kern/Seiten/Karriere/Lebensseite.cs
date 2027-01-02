using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Seiten.Karriere;

/// <summary>Was die Seiten aus WM-SEITEN Teil D gemeinsam haben. Sie hängen an einem der vier Punkte im Menü und haben einen Weg zurück.</summary>
public abstract class Lebensseite : Blattseite
{
    /// <summary>Der Tag, bei dem erst die Folge gezeigt wird. Noch ein Druck nimmt ihn frei.</summary>
    protected DateOnly Urlaubsfrage { get; private set; }
    /// <summary>Was es kostet, an diesem Tag zu fehlen, leer, wenn es nur ein Urlaubstag ist (P79, P218).</summary>
    protected string Urlaubsfolge(DateOnly tag)
    {
        var u = K.Geld.Urlaub(K.Spieler, tag, tag); var l = new List<string>();
        if (u.VerlorenerLohn > 0) l.Add(T("karriere_kalender.folge_lohn", ("m", F.Zahl(u.VerlorenerLohn))));
        if (u.SchuleWieder is { } s) l.Add(T("karriere_kalender.folge_schule", ("tag", F.TagMonat(s))));
        if (u.StudiumWeiter is { } w) l.Add(T("karriere_kalender.folge_studium", ("tag", F.TagMonat(w))));
        if (u.LehrjahrWeg) l.Add(T("karriere_kalender.folge_lehre"));
        return string.Join(" ", l);
    }
    /// <summary>Ob man an diesem Tag etwas umstellen kann: frei nehmen oder doch arbeiten gehen.</summary>
    protected bool Urlaubstag(DateOnly tag) => tag >= K.Heute && (K.Geld.FreierTag(K.Spieler, tag) || K.Geld.Arbeitet(K.Spieler, tag));
    protected void Urlaubsklick(DateOnly tag)
    {
        if (!Urlaubstag(tag)) return;
        if (K.Geld.FreierTag(K.Spieler, tag)) { K.Geld.DochArbeiten(K.Spieler, tag); Urlaubsfrage = default; return; }
        if (Urlaubsfolge(tag).Length > 0 && Urlaubsfrage != tag) { Urlaubsfrage = tag; return; }
        K.Geld.NimmFrei(K.Spieler, tag, tag); Urlaubsfrage = default;
    }

    /// <summary>Alt genug: mit ihm kann man los. Ob es Lust hat, sagt es an dem Tag selbst (P200).</summary>
    protected static bool SoWeit(Kindauskunft k) => k.Stufen > 0 || k.Alter >= k.NaechsteStufeAb;
    /// <summary>Die Kinder, die man allein auf einmal mitnehmen kann (P200), der Reihe nach.</summary>
    protected int[] KinderZusammen()
    {
        var l = Enumerable.Range(1, K.Beziehungen.KinderVon(K.Spieler).Count).Where(i => K.Leute.Kind(K.Spieler, i) is { } k && SoWeit(k)).ToArray();
        return l.Length == 0 ? l : l.Take(Math.Max(1, K.Leute.KinderJeErwachsenem(K.Spieler, l))).ToArray();
    }
    protected string Kindernamen(IEnumerable<int> nummern) => string.Join(", ", nummern.Select(i => K.Leute.Kind(K.Spieler, i)!).Select(k => k.Name.Length > 0 ? k.Name : T(k.Tochter ? "karriere_familie.tochter" : "karriere_familie.sohn")));
    private protected Lebensseite(Spielkern kern, Karriereablauf ablauf, string name, string text, params Angabe[] mehr) : base(kern, ablauf, name, text, mehr) { }

    protected int Ich => K.Spieler;
    protected bool Daheim => K.Lage == Lebenslage.Zuhause && K.SpielerAmBerg is null;
    /// <summary>Nach Hause, oder auf die Reise, solange man unterwegs ist.</summary>
    protected string Heim => Daheim ? Karriereseitennamen.Zuhause : Karriereseitennamen.Reise;
    protected override string? Zurueck => Heim;
    protected override string Menuepunkt => Karriereseitennamen.Zuhause;
    protected Ausruestung Markt => Kern.Lagerplaner.Packliste.Markt;
    protected string Teilname(string teil) => T(Markt.Teil(teil).TextSchluessel);
    protected string Modellname(string teil, string modell) => T(Markt.Teil(teil).Modelle.First(m => m.Id == modell).TextSchluessel);

    /// <summary>Ein Knopf, der in der Welt etwas ändert und auf der Seite bleibt.</summary>
    protected Knopf Tut(string id, string text, Action tun, string grund = "", bool haupt = false) => new(id, text, () => { K.Verteiler.Schritt(tun); return null; }, grund, haupt);
    /// <summary>Ein Knopf, der nur auf der Seite etwas umstellt.</summary>
    protected static Knopf Zeigt(string id, string text, Action tun, bool an = false, string ton = "") => new(id, text, () => { tun(); return null; }) { An = an, Ton = ton, NurAnsehen = true };
    private string _sicher = "";
    protected override void VonVorn() => (_sicher, Antwort, Urlaubsfrage) = ("", "", default);
    protected override void Vergiss() => (_sicher, Urlaubsfrage) = ("", default);
    /// <summary>Was sich nicht so leicht zurücknehmen lässt, wird beim ersten Druck gefragt und beim zweiten getan.</summary>
    protected Knopf Sicher(string id, string text, Action tun, string grund = "") => _sicher == id ? Tut(id, T("karriere_arbeit.wirklich"), () => { _sicher = ""; tun(); }, grund) with { Ton = "warn" } : Zeigt(id, text, () => _sicher = id) with { Grund = grund, NurAnsehen = false };      // die erste Frage gehört zur Tat, nach dem Aufhören fehlt sie mit
    /// <summary>Ob dieser Knopf gerade nachfragt. Dann steht die Folge dabei, vor dem Ja (WM-FUNDE S F13).</summary>
    protected bool Gefragt(string id) => _sicher == id;
    /// <summary>Was die letzte Bitte gebracht hat. Die Antwort steht im Tagebuch (Anfrage 78).</summary>
    protected string Antwort { get; private set; } = "";
    /// <summary>Ein Knopf für eine Bitte, deren Antwort im Tagebuch steht. Sie wird gleich gezeigt.</summary>
    protected Knopf Bittet(string id, string text, Action tun, string grund = "", bool haupt = false) => new(id, text, () => { Bitte(tun); return null; }, grund, haupt);
    protected void Bitte(Action tun) { var vorher = K.Beziehungen.Tagebuch.LastOrDefault(); K.Verteiler.Schritt(tun); var z = K.Beziehungen.Tagebuch.LastOrDefault(); Antwort = z is not null && !ReferenceEquals(z, vorher) ? Satz(z.Text) : ""; }
    protected IReadOnlyList<string> Antworten => Antwort.Length > 0 ? new[] { Antwort } : Array.Empty<string>();
    /// <summary>Die Seite eines Bergs mit seiner Geschichte.</summary>
    protected Knopf ZumBerg(string id, string ziel, string? text = null) => Zu(id, text ?? Bergname(ziel), Karriereseitennamen.Berg, () => { A.Berg = ziel; A.BergVon = Name; });
    /// <summary>Eine offene Frage aufschlagen.</summary>
    protected Knopf ZurFrage(Karrierefrage q, bool haupt = false) => new("frage" + q.Nr, T("karriere_zuhause.antworten"), () => { A.Frage = q.Nr; return Karriereseitennamen.Frage; }, "", haupt);
    protected static Blattzeile Zwischen(string text, string klein = "") => new(text, klein) { Kopf = true };
    /// <summary>Ist die eigene Figur tot, gibt es hier nichts mehr zu tun.</summary>
    protected Block Ende => EndeBlock;

    /// <summary>Ein Punkt auf der Weltkarte, x und y von 0 bis 1 auf bild/welt.png (gezeichnet von oberflaeche/karte.py).</summary>
    protected static JsonObject Kartenpunkt(double breite, double laenge, string name)
    {
        static double M(double a) => 1.25 * Math.Log(Math.Tan(Math.PI / 4 + .4 * a * Math.PI / 180)) * 180 / Math.PI;
        return new JsonObject { ["x"] = Math.Round(((laenge + 172) % 360 + 360) % 360 / 352, 5), ["y"] = Math.Round((M(79) - M(breite)) * 1332 / 352 * .765 / 484, 5), ["name"] = name };
    }
}

/// <summary>Ein Blatt über der Seite, von der man kommt. Schließen führt dorthin zurück.</summary>
public abstract class Lebensblatt : Lebensseite
{
    private protected Lebensblatt(Spielkern kern, Karriereablauf ablauf, string name, string text, params Angabe[] mehr) : base(kern, ablauf, name, text, mehr) { }
    protected override string? Zurueck => Kern.Ablauf.Seite;
}
