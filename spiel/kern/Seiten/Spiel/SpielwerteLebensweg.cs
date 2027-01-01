using System.Text.Json.Nodes;
using MountainMaster.Kern.Karriere;
using MountainMaster.Kern.Karriere.Geld;
using MountainMaster.Kern.Karriere.Leute;
using MountainMaster.Kern.Karriere.Ruhm;
using MountainMaster.Kern.Seiten.Karriere;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern.Seiten.Spiel;

// Der Weg in die Karriere (WM-SEITEN Teil C Punkt 5 und 6, P22, P186): nach der Kindheit, gleich als Erwachsener, oder in derselben Welt mit jemand Neuem weiter.
// Die eigene Figur baut man auf denselben vier Seiten wie jeden neuen Kletterer
public sealed partial class Spielwerte
{
    private const string NeueKarriere = "neu", InDerselbenWelt = "weiter";
    private bool FuerKarriere => _z.Karriere.Length > 0;
    /// <summary>Was man auf der Seite New career gewählt hat. Es gilt auch, wenn vorher die Kindheit läuft.</summary>
    public bool KarriereEndgueltig { get; set; }

    /// <summary>Man baut seinen Kletterer, 18 bis 23 Jahre alt, aus jedem Land.</summary>
    public string KarriereBeginnen(bool weiter)
    {
        if (!Bereit || weiter && !Weiterspielen.Geht(_kern)) return weiter ? Karriereseitennamen.Ende : Seitennamen.Karriere;
        if (!weiter) { _kern.RaeumeTourAb(); _kern.Kindheit = null; _kern.VergissKarriere(); _kern.Kartei.Leeren(); }
        _t = new Tourstand(); _z = new Zustand { Karriere = weiter ? InDerselbenWelt : NeueKarriere, Jahr = Math.Clamp(weiter ? _kern.Karrierewelt!.Heute.Year : Weltjahr.Erstes, Weltjahr.Erstes, Weltjahr.Letztes), EndgueltigerTod = false };
        _neu = _kern.NeuerKletterer(_z.Jahr); (_neuNummer, _neuStufe, _nameSelbst) = (0, 0, false); (_vorher, _geburtstag, _eigenesGesicht) = ("", null, false); return Seitennamen.Heimat;
    }
    /// <summary>Wohin Back auf der ersten Seite führt.</summary>
    public string NeuAbbrechen()
    {
        if (!FuerKarriere) return InKindheit ? Seitennamen.Karriere : Seitennamen.Team; bool weiter = _z.Karriere == InDerselbenWelt; (_z, _neu) = (new Zustand(), null); return weiter ? Karriereseitennamen.Ende : Seitennamen.Karriere;
    }

    private string LebensbeginnFertig()
    {
        if (_kern.Karrierewelt is { } da) Neu.Stichtag = da.Heute; var k = Neu.Fertig(_kern.Kartei, W); bool weiter = _z.Karriere == InDerselbenWelt; var (beruf, geld) = (_z.Startberuf, _z.Startgeld); (_z, _neu) = (new Zustand(), null);
        if (weiter) Weiterspielen.MitNeuem(_kern, k); else { _kern.SelbstSpielen = true; _kern.BeginneKarriere(new Karriereangaben(Spieler: k.Nummer, Saat: Saat())); } return InDieWelt(beruf, geld);
    }
    /// <summary>Nach der Kindheit entsteht die Welt, mit dem Freund, den Mentoren und allem, was man kann.</summary>
    private string NachDerKindheit() { _kern.RaeumeTourAb(); _t = new Tourstand(); (_z, _neu) = (new Zustand(), null); _kern.SelbstSpielen = true; _kern.KarriereNachKindheit(new Karriereangaben(Saat: Saat())); _kern.Kindheit = null; return InDieWelt("", null); }
    private string InDieWelt(string beruf, int? geld)
    {
        var k = _kern.Karrierewelt!; if (k.Seiten is Seitenthema s) s.Endgueltig = KarriereEndgueltig; int ich = k.Spieler;
        if (beruf.Length > 0 || geld is not null) k.Verteiler.Schritt(() => k.Geld.BeginneMit(ich, beruf.Length > 0 && k.Geld.DarfBeruf(ich, beruf) == Berufshindernis.Keins ? beruf : k.Geld.Beruf(ich), geld ?? Math.Max(0, k.Geld.Konto(ich)))); return Karriereseitennamen.Zuhause;
    }

    // ---- Beruf und Startgeld (P186) ------------------------------------------------------------------------------------------------------------------

    /// <summary>Womit man mit 18 bis 23 anfangen kann. Lehrer, Arzt und die anderen brauchen ein Studium, Bergführer und Profi die nötige Erfahrung.</summary>
    private static readonly string[] Startberufe = { "", Berufe.Arbeitslos, Berufe.Student, Berufe.Hilfsarbeit, Berufe.Fabrik, Berufe.Buero, Berufe.Handwerk, Berufe.Bau, Berufe.Wald, Berufe.Ski };
    private static readonly int?[] Startgelder = { null, 0, 500, 1_000, 2_000, 5_000, 10_000, 20_000 };
    private string[] Berufswahl(NeuerKletterer n) { var g = Karrieregeld; return Startberufe.Where(b => b.Length == 0 || b == Berufe.Arbeitslos || b == Berufe.Student || g.GibtArbeit(n.Heimat, b, _z.Jahr)).ToArray(); }
    private Geldregeln Karrieregeld => _geldregeln ??= new Geldregeln(_kern.Karriereregeln, _kern.Anlage);
    private Geldregeln? _geldregeln;
    private bool ImKader(NeuerKletterer n) => Startregeln.Staatskader(n.Land, _z.Jahr);

    private IEnumerable<JsonNode?> Karrierezeilen(NeuerKletterer n)
    {
        if (ImKader(n)) yield break;         // dort bestimmt der Staat, was man tut, und zahlt dafür
        var b = Berufswahl(n); if (!b.Contains(_z.Startberuf)) _z.Startberuf = ""; string Name(string x) => x.Length == 0 ? T("karriere_start.wie_es_kommt") : _kern.Texte.Hole(Geldtexte.Beruf(x)); yield return Zeile("beruf", "karriere_start.beruf", Name(_z.Startberuf), b.Select(Name), Array.IndexOf(b, _z.Startberuf));
        string Geld(int? g) => g is { } x ? T("karriere_start.betrag", ("betrag", Fmt.Zahl(x))) : T("karriere_start.wie_es_kommt"); yield return Zeile("geld", "karriere_start.geld", Geld(_z.Startgeld), Startgelder.Select(Geld), Array.IndexOf(Startgelder, _z.Startgeld));
    }
    private bool KarrierezeileAendern(string zeile, int richtung)
    {
        if (!FuerKarriere) return false; if (zeile == "beruf") _z.Startberuf = Naechstes(Berufswahl(Neu), _z.Startberuf, richtung); else if (zeile == "geld") _z.Startgeld = Naechstes(Startgelder, _z.Startgeld, richtung); else return false; return true;
    }
}
