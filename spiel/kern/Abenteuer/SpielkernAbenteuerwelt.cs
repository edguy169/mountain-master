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
    private readonly ConcurrentDictionary<string, Abenteuerkarte> _abenteuerwege = new(StringComparer.Ordinal); private readonly ConcurrentDictionary<(string, int, int), (int Tage, int Kamele)> _abenteuerplan = new();

    /// <summary>Der Weg eines Abenteuers, den es immer gibt, auch ohne die große Karte. Auf allen Rechnern ist er derselbe, damit die Welt überall gleich läuft.</summary>
    public Abenteuerkarte Abenteuerweg(string ziel) => _abenteuerwege.GetOrAdd(ziel, z => Kern.Abenteuer.Abenteuerkarte.LadeWeg(Path.Combine(Wurzel, "daten", "etappen", "abenteuer", Abenteuerregeln.Angabe(z).Kurz + ".json.gz"), Abenteuerregeln));

    /// <summary>
    /// So lange dauert es, und so viele Kamele nehmen sie mit. ANNAHME: Gerechnet für Leute, die genau so gut sind, wie das Abenteuer schwer ist, dazu die übliche Reserve (P68).
    /// </summary>
    public (int Tage, int Kamele) Abenteuerplan(string ziel, int jahr, int leute)
    {
        leute = Math.Clamp(leute, 1, 8); return _abenteuerplan.GetOrAdd((ziel, jahr, leute), _ =>
        {
            var a = Abenteuerregeln.Angabe(ziel); var karte = Abenteuerweg(ziel); var los = new DateOnly(jahr, a.LosMonat, a.LosTag); var t = new Abenteuer.Abenteuer(karte, Abenteuerumfeld, new(new Wetter(Daten!["wetter"], 1), Wetterzone(ziel)), AbenteuerRettung(karte, jahr), los, false, new Zufall(1));
            var m = Enumerable.Range(1, leute).Select(i => { var k = new Kletterer { Nummer = -i, Geburtstag = new DateOnly(jahr - 30, 1, 1), Koennen = Enumerable.Repeat((byte)a.Stufe, 10).ToArray() }; return new Mitglied(new Geher(k, new Koerper(k, Koerperregeln), new Ausstattung()), Wesen.Keines) { Blick = Blick.Von(k, Eigenschaften) }; }).ToArray();
            var g = t.Packvorschlag(m, -1, Kern.Abenteuer.Abenteuer.Bestellbar(karte, jahr).Select(o => o.Nr), null, null, true); double tage = t.TageBis(g, karte.LaengeKm); return ((int)Math.Ceiling(tage * (1 + Lagerplaner.ReserveAnteil(Reserve.Normal))), g.Kamele);
        });
    }

    /// <summary>Ein Abenteuer weit weg, mit eigenen Würfeln, eigenen Beziehungen und Kopien der Leute. In der Welt ändert es noch nichts.</summary>
    internal Abenteuer.Abenteuer FernesAbenteuer(string ziel, DateOnly los, IReadOnlyList<(Kletterer Wer, JsonObject? Koerper, Zielgewicht Ziel)> leute, int leiter, Beziehungen bez, long weltsaat, string wurf, bool neuland)
    {
        var karte = Abenteuerweg(ziel); var t = new Abenteuer.Abenteuer(karte, Abenteuerumfeld, new(new Wetter(Daten!["wetter"], weltsaat), Wetterzone(ziel)), AbenteuerRettung(karte, los.Year), los, neuland, new Zufall(wurf), bez);
        var m = leute.Select(l => { var k = l.Koerper is { } o ? Kern.Koerper.Laden(o.DeepClone().AsObject(), l.Wer, Koerperregeln) : new Koerper(l.Wer, Koerperregeln); int nr = l.Wer.Nummer; return new Mitglied(new Geher(l.Wer, k, new Ausstattung()).NachCharakter(Blick.Von(l.Wer, Eigenschaften).Zuege, Abenteuerumfeld.Bw), Wesenszuege.Von(l.Wer, Eigenschaften)) { Blick = Blick.Von(l.Wer, Eigenschaften), Ziel = l.Ziel, Vertraut = zu => bez.Vertrauen(nr, zu), Mag = zu => bez.Sympathie(nr, zu) }; }).ToArray();
        t.Beginne(m, leiter, Kern.Abenteuer.Abenteuer.Bestellbar(karte, los.Year).Select(o => o.Nr).ToArray()); return t;
    }

    /// <summary>In der Karriere kaufen sie ihre Kamele vorher (P349). Was geplant war, hat die Kasse der Fahrt schon bezahlt, hier geht es nur noch um den Unterschied. ANNAHME: Alle teilen sich den Preis.</summary>
    internal void KameleKaufen(int mehr, IReadOnlyList<int> wer)
    {
        if (Karrierewelt is not { } k || mehr == 0) return; var da = wer.Where(k.Bestand.Lebt).ToArray(); foreach (int w in da) if (mehr > 0) k.Geld.Muss(w, (int)Math.Ceiling(mehr * Abenteuerregeln.KamelKauf / da.Length), Karriere.Zahlgrund.Sonstiges); else k.Geld.Bekomme(w, (int)(-mehr * Abenteuerregeln.KamelKauf / da.Length), Karriere.Einnahme.Zurueck);
    }
    /// <summary>Für jedes Kamel, das noch lebt, bekommen sie die Hälfte zurück. ANNAHME: Wer geholt wird, lässt seine Kamele zurück.</summary>
    internal void KameleVerkaufen(int zahl, IReadOnlyList<int> wer)
    {
        if (Karrierewelt is not { } k || zahl == 0) return; var da = wer.Where(k.Bestand.Lebt).ToArray(); foreach (int w in da) k.Geld.Bekomme(w, (int)(zahl * Abenteuerregeln.KamelKauf * Abenteuerregeln.KamelZurueck / da.Length), Karriere.Einnahme.Verkauf);
    }
    internal static int KameleUebrig(Abenteuer.Abenteuer t) => t.Gruppen.Where(g => g.Stand is Abenteuerstand.AmZiel or Abenteuerstand.Aufgegeben).Sum(g => g.Kamele);
}
