using System.Collections.Concurrent;
using System.Text.Json.Nodes;
using MountainMaster.Kern.Abenteuer;
using MountainMaster.Kern.Bewegung;
using MountainMaster.Kern.Entscheiden;
using MountainMaster.Kern.Leiten;
using MountainMaster.Kern.Welt;

namespace MountainMaster.Kern;

// Abenteuer in der Karriere (F31, P46): dieselbe Rechnung wie beim Spieler, nur ohne das Gelände zum Ansehen
public sealed partial class Spielkern
{
    private readonly ConcurrentDictionary<string, Abenteuerkarte> _abenteuerwege = new(StringComparer.Ordinal); private readonly ConcurrentDictionary<(string, int, int, bool), (int Tage, int Kamele)> _abenteuerplan = new();

    /// <summary>Der Weg eines Abenteuers, den es immer gibt, auch ohne die große Karte. Auf allen Rechnern ist er derselbe, damit die Welt überall gleich läuft.</summary>
    public Abenteuerkarte Abenteuerweg(string ziel) => _abenteuerwege.GetOrAdd(ziel, z => Kern.Abenteuer.Abenteuerkarte.LadeWeg(Path.Combine(Wurzel, "daten", "etappen", "abenteuer", Abenteuerregeln.Angabe(z).Kurz + ".json.gz"), Abenteuerregeln));

    /// <summary>
    /// So lange dauert es, und so viele Kamele nehmen sie mit. ANNAHME: Gerechnet für Leute, die genau so gut sind, wie das Abenteuer schwer ist, dazu die übliche Reserve (P68).
    /// </summary>
    public (int Tage, int Kamele) Abenteuerplan(string ziel, int jahr, int leute, bool ohneFlug = false)
    {
        leute = Math.Clamp(leute, 1, 8); ohneFlug &= Nachschubfluege(ziel, jahr) > 0; return _abenteuerplan.GetOrAdd((ziel, jahr, leute, ohneFlug), _ =>
        {
            var a = Abenteuerregeln.Angabe(ziel); var karte = Abenteuerweg(ziel); var los = new DateOnly(jahr, a.LosMonat, a.LosTag); var t = new Abenteuer.Abenteuer(karte, Abenteuerumfeld, new(new Wetter(Daten!["wetter"], 1), Wetterzone(ziel)), AbenteuerRettung(karte, jahr), los, false, new Zufall(1));
            var m = Enumerable.Range(1, leute).Select(i => { var k = new Kletterer { Nummer = -i, Geburtstag = new DateOnly(jahr - 30, 1, 1), Koennen = Enumerable.Repeat((byte)a.Stufe, 10).ToArray() }; return new Mitglied(new Geher(k, new Koerper(k, Koerperregeln), new Ausstattung()), Wesen.Keines) { Blick = Blick.Von(k, Eigenschaften) }; }).ToArray();
            var g = t.Packvorschlag(m, -1, Bestelle(ziel, jahr, ohneFlug), null, null, true); double tage = t.TageBis(g, karte.LaengeKm); return ((int)Math.Ceiling(tage * (1 + Lagerplaner.ReserveAnteil(Reserve.Normal))), g.Kamele);
        });
    }

    /// <summary>ANNAHME (NACHSCHUB): Auf dem Eis kommt bestellter Nachschub mit dem Kleinflugzeug. In der Wüste, im Dschungel und in der Schlucht wohnen Leute, dort kauft man unterwegs ein.</summary>
    public bool NachschubFliegt(string ziel) => Abenteuerregeln.Angabe(ziel).Art is Abenteuerart.Pole or Abenteuerart.Gletscher;
    /// <summary>Gibt es unterwegs Dörfer oder Orte, an denen man Essen kauft?</summary>
    public bool KauftUnterwegs(string ziel, int jahr) => Abenteuerregeln.Angabe(ziel).Doerfer != Doerfer.Keine || !NachschubFliegt(ziel) && Bestelle(ziel, jahr, false).Length > 0;
    /// <summary>So viele Flüge braucht es, wenn man an jeden Ort etwas bestellt, je Ort einen.</summary>
    public int Nachschubfluege(string ziel, int jahr) => NachschubFliegt(ziel) ? Kern.Abenteuer.Abenteuer.Bestellbar(Abenteuerweg(ziel), jahr).Count() : 0;
    /// <summary>ANNAHME (NACHSCHUB): Einfliegen lässt nur, wer dadurch früher ankommt. Auf kurzen Wegen passt ohnehin alles auf den Schlitten.</summary>
    public bool NachschubLohnt(string ziel, int jahr, int leute) => Nachschubfluege(ziel, jahr) > 0 && Abenteuerplan(ziel, jahr, leute).Tage < Abenteuerplan(ziel, jahr, leute, true).Tage;
    /// <summary>Wohin man bestellt. Ohne Flüge gibt es nur, was man in bewohnten Gegenden unterwegs bekommt.</summary>
    public int[] Bestelle(string ziel, int jahr, bool ohneFlug) => ohneFlug && NachschubFliegt(ziel) ? Array.Empty<int>() : Kern.Abenteuer.Abenteuer.Bestellbar(Abenteuerweg(ziel), jahr).Select(o => o.Nr).ToArray();

    /// <summary>Ein Abenteuer weit weg, mit eigenen Würfeln, eigenen Beziehungen und Kopien der Leute. In der Welt ändert es noch nichts.</summary>
    internal Abenteuer.Abenteuer FernesAbenteuer(string ziel, DateOnly los, IReadOnlyList<(Kletterer Wer, JsonObject? Koerper, Zielgewicht Ziel)> leute, int leiter, Beziehungen bez, long weltsaat, string wurf, bool neuland, bool ohneFlug)
    {
        var karte = Abenteuerweg(ziel); var t = new Abenteuer.Abenteuer(karte, Abenteuerumfeld, new(new Wetter(Daten!["wetter"], weltsaat), Wetterzone(ziel)), AbenteuerRettung(karte, los.Year), los, neuland, new Zufall(wurf), bez);
        var m = leute.Select(l => { var k = l.Koerper is { } o ? Kern.Koerper.Laden(o.DeepClone().AsObject(), l.Wer, Koerperregeln) : new Koerper(l.Wer, Koerperregeln); int nr = l.Wer.Nummer; return new Mitglied(new Geher(l.Wer, k, new Ausstattung()).NachCharakter(Blick.Von(l.Wer, Eigenschaften).Zuege, Abenteuerumfeld.Bw), Wesenszuege.Von(l.Wer, Eigenschaften)) { Blick = Blick.Von(l.Wer, Eigenschaften), Ziel = l.Ziel, Vertraut = zu => bez.Vertrauen(nr, zu), Mag = zu => bez.Sympathie(nr, zu) }; }).ToArray();
        t.Beginne(m, leiter, Bestelle(ziel, los.Year, ohneFlug)); return t;
    }

    /// <summary>In der Karriere kaufen sie ihre Kamele vorher (P349). Was geplant war, hat die Kasse der Fahrt schon bezahlt, hier geht es nur noch um den Unterschied. ANNAHME: Alle teilen sich den Preis.</summary>
    internal void KameleKaufen(int mehr, IReadOnlyList<int> wer) => Karrierewelt?.Geld.TeileUnterwegs(wer, mehr * Abenteuerregeln.KamelKauf, Karriere.Zahlgrund.Sonstiges, Karriere.Einnahme.Zurueck);
    /// <summary>Für jedes Kamel, das noch lebt, bekommen sie die Hälfte zurück. ANNAHME: Wer geholt wird, lässt seine Kamele zurück.</summary>
    internal void KameleVerkaufen(int zahl, IReadOnlyList<int> wer) => Karrierewelt?.Geld.TeileUnterwegs(wer, -zahl * Abenteuerregeln.KamelKauf * Abenteuerregeln.KamelZurueck, Karriere.Zahlgrund.Sonstiges, Karriere.Einnahme.Verkauf);
    /// <summary>
    /// Nach dem Abenteuer wird das Essen abgerechnet: Was sie über das Geplante hinaus gekauft haben, zahlen sie nach (NACHSCHUB). Wo man unterwegs in Dörfern einkauft, gibt es für nicht gekaufte Tage das Geld zurück. Sonst ist alles schon vorher gekauft.
    /// </summary>
    internal void EssenAbrechnen(string ziel, double mehr, IReadOnlyList<int> wer) { if (Karrierewelt is { } k && (mehr > 0 || KauftUnterwegs(ziel, k.Heute.Year))) k.Geld.TeileUnterwegs(wer, mehr * k.Geld.EssenAmTag, Karriere.Zahlgrund.Essen, Karriere.Einnahme.Zurueck); }
    internal static int KameleUebrig(Abenteuer.Abenteuer t) => t.Gruppen.Where(g => g.Stand is Abenteuerstand.AmZiel or Abenteuerstand.Aufgegeben).Sum(g => g.Kamele);
}
